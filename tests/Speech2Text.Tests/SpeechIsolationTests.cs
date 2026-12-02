using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Speech2Text.Services;

namespace Speech2Text.Tests;

public sealed class SpeechIsolationTests(SpeechApplicationFactory application)
    : IClassFixture<SpeechApplicationFactory>
{
    [Fact]
    public async Task TranscriptionEventsDoNotCrossCircuitScopes()
    {
        await using var firstScope = application.Services.CreateAsyncScope();
        await using var secondScope = application.Services.CreateAsyncScope();
        var first = firstScope.ServiceProvider.GetRequiredService<SpeechRecognitionService>();
        var second = secondScope.ServiceProvider.GetRequiredService<SpeechRecognitionService>();
        var firstMessages = new List<string>();
        var secondMessages = new List<string>();
        first.OnTranscribing += (text, _) => firstMessages.Add(text);
        first.OnTranscriptionReceived += (text, _) => firstMessages.Add(text);
        second.OnTranscribing += (text, _) => secondMessages.Add(text);
        second.OnTranscriptionReceived += (text, _) => secondMessages.Add(text);

        RaiseEvent(first, nameof(SpeechRecognitionService.OnTranscribing), "first-partial");
        RaiseEvent(first, nameof(SpeechRecognitionService.OnTranscriptionReceived), "first-final");
        Assert.Equal(["first-partial", "first-final"], firstMessages);
        Assert.Empty(secondMessages);

        RaiseEvent(second, nameof(SpeechRecognitionService.OnTranscribing), "second-partial");
        RaiseEvent(second, nameof(SpeechRecognitionService.OnTranscriptionReceived), "second-final");
        Assert.Equal(["second-partial", "second-final"], secondMessages);
        Assert.Equal(["first-partial", "first-final"], firstMessages);
    }

    [Fact]
    public async Task ConcurrentRecordingsUseSeparateFilesAndAudioBuffers()
    {
        await using var firstScope = application.Services.CreateAsyncScope();
        await using var secondScope = application.Services.CreateAsyncScope();
        var first = firstScope.ServiceProvider.GetRequiredService<SpeechRecognitionService>();
        var second = secondScope.ServiceProvider.GetRequiredService<SpeechRecognitionService>();
        byte[] firstAudio = [1, 2, 3, 4];
        byte[] secondAudio = [5, 6, 7, 8];
        GetField<ConcurrentQueue<byte[]>>(first, "_audioBuffer")!.Enqueue(firstAudio);
        GetField<ConcurrentQueue<byte[]>>(second, "_audioBuffer")!.Enqueue(secondAudio);
        string?[] paths = [];

        try
        {
            paths = await Task.WhenAll(first.SaveRecordingToFileAsync(), second.SaveRecordingToFileAsync());
            var firstPath = Assert.IsType<string>(paths[0]);
            var secondPath = Assert.IsType<string>(paths[1]);
            Assert.NotEqual(firstPath, secondPath);
            var firstFile = await File.ReadAllBytesAsync(firstPath);
            var secondFile = await File.ReadAllBytesAsync(secondPath);
            Assert.Equal(firstAudio, firstFile[^firstAudio.Length..]);
            Assert.Equal(secondAudio, secondFile[^secondAudio.Length..]);
        }
        finally
        {
            foreach (var path in paths.OfType<string>().Distinct())
                File.Delete(path);
        }
    }

    [Fact]
    public async Task CircuitDisposalClearsItsStateWithoutAffectingOtherCircuits()
    {
        var firstScope = application.Services.CreateAsyncScope();
        await using var secondScope = application.Services.CreateAsyncScope();
        var first = firstScope.ServiceProvider.GetRequiredService<SpeechRecognitionService>();
        var second = secondScope.ServiceProvider.GetRequiredService<SpeechRecognitionService>();
        var firstMessages = new List<string>();
        var secondMessages = new List<string>();
        first.OnTranscriptionReceived += (text, _) => firstMessages.Add(text);
        second.OnTranscriptionReceived += (text, _) => secondMessages.Add(text);
        var firstBuffer = GetField<ConcurrentQueue<byte[]>>(first, "_audioBuffer")!;
        firstBuffer.Enqueue([1, 2]);

        await firstScope.DisposeAsync();
        RaiseEvent(first, nameof(SpeechRecognitionService.OnTranscriptionReceived), "discarded");
        RaiseEvent(second, nameof(SpeechRecognitionService.OnTranscriptionReceived), "still-active");

        Assert.Empty(firstBuffer);
        Assert.Empty(firstMessages);
        Assert.Equal(["still-active"], secondMessages);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => first.StartRecognitionAsync());
        await Assert.ThrowsAsync<ObjectDisposedException>(() => first.ProcessAudioDataAsync([1, 2]));
        await Assert.ThrowsAsync<ObjectDisposedException>(() => first.SaveRecordingToFileAsync());
        await first.DisposeAsync();
    }

    [Fact]
    public async Task PageReferencesFingerprintedCurrentStylesheet()
    {
        var origin = new Uri("https://localhost");
        using var client = application.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = origin });
        var html = await client.GetStringAsync("/");
        var stylesheets = Regex.Matches(html, "<link\\b[^>]*href=\"([^\"]+)\"")
            .Select(match => match.Groups[1].Value)
            .Where(url => Path.GetFileName(new Uri(origin, url).AbsolutePath).StartsWith("app.", StringComparison.Ordinal));
        var stylesheet = Assert.Single(stylesheets);
        Assert.NotEqual("app.css", Path.GetFileName(new Uri(origin, stylesheet).AbsolutePath));
        var actual = await client.GetStringAsync(stylesheet);
        var environment = application.Services.GetRequiredService<IWebHostEnvironment>();
        var expected = await File.ReadAllTextAsync(Path.Combine(environment.WebRootPath, "app.css"));
        Assert.Equal(expected, actual);
    }

    // Simulate SDK callbacks without contacting Azure or recording a microphone.
    private static void RaiseEvent(SpeechRecognitionService service, string eventName, string text)
        => GetField<Action<string, string>>(service, eventName)?.Invoke(text, "test-speaker");

    private static T? GetField<T>(SpeechRecognitionService service, string name) where T : class
        => (T?)(typeof(SpeechRecognitionService)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new MissingFieldException(name)).GetValue(service);
}

public sealed class SpeechApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string? _originalTemp = Environment.GetEnvironmentVariable("TEMP");
    private readonly string? _originalTmp = Environment.GetEnvironmentVariable("TMP");
    private readonly string? _originalTmpDir = Environment.GetEnvironmentVariable("TMPDIR");
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"speech-isolation-tests-{Guid.NewGuid():N}");
    private bool _tempDisposed;

    public SpeechApplicationFactory()
    {
        // Keep the application's startup cleanup away from unrelated recordings.
        Directory.CreateDirectory(_directory);
        Environment.SetEnvironmentVariable("TEMP", _directory);
        Environment.SetEnvironmentVariable("TMP", _directory);
        Environment.SetEnvironmentVariable("TMPDIR", _directory);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
        => builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.Sources.Clear();
            configuration.AddInMemoryCollection();
        });

    protected override void Dispose(bool disposing)
    {
        try
        {
            base.Dispose(disposing);
        }
        finally
        {
            if (disposing && !_tempDisposed)
            {
                _tempDisposed = true;
                Environment.SetEnvironmentVariable("TEMP", _originalTemp);
                Environment.SetEnvironmentVariable("TMP", _originalTmp);
                Environment.SetEnvironmentVariable("TMPDIR", _originalTmpDir);
                Directory.Delete(_directory);
            }
        }
    }
}
