# Azure Deployment Plan

> **Status:** Deployed

Generated: 2026-10-20

## 1. Project Overview

Upgrade and redeploy the existing Blazor Server speech transcription,
diarization, and summarization demo on .NET 10 LTS. Preserve the existing
application behavior and shared Azure resources.

Mode: MODIFY.

### Current Operation: Desktop Viewport Fit (Eliminate Outer Page Scrollbar)

Requested on 2026-12-02 after reviewing the full-screen 3-column UI during recording.

- Replace fixed `calc(100dvh - 285px)` feed height on desktop (`min-width: 1024px` and
  `min-height: 620px`) with a `100dvh` flex/grid viewport shell so `.transcription-grid`
  and each panel's `.transcription-feed` dynamically fill exact remaining height
  with `min-height: 0` and zero outer page scrollbar — both when idle and when
  recording (`.note-editor` visible).
- Tighten vertical spacing slightly on desktop header, toolbar, note editor, and
  footer so the three columns retain generous vertical space while fitting strictly
  within `100dvh`.
- Preserve normal vertical page scrolling on tablet/mobile or very short windows
  (`< 620px` height).
- Subscription: `ME-M365CPI78642153-tkanazawa-1`
  (`ce828cdb-bff1-4dd6-9610-1622864075a4`), Location: `swedencentral`,
  Target app: `rg-20261020-tts0/app-20261020-tts0`.
- Keep current package `20261202063148.zip` available for rollback; keep
  GitHub noreply privacy and audio Git exclusion unchanged.
- Scope and release approval: user approved GitHub noreply commit/push and
  redeployment to `app-20261020-tts0`.

### Previous Operation: Header Sample Link & Three-Column Workspace Layout

Requested on 2026-12-02 after the refined SVG interface deployment.

- Move the sample audio download from a standalone horizontal strip into the
  header action bar to the left of `利用上の注意` (`[サンプル音声] [利用上の注意] [GitHub]`),
  keeping WAV/size/duration details in the tooltip (`title`) and removing the
  standalone `.sample-strip` card.
- Arrange `リアルタイム文字起こし`, `話者分離結果`, and `AI要約` side-by-side in a
  three-column grid on desktop screens, with clean responsive fallback to
  two-column / single-column layouts on narrower viewports and aligned panel
  headers and heights.
- Update directly related descriptions in `README.md`.
- Preserve .NET 10 LTS, circuit isolation, fingerprinted static assets,
  `proj-tts0`, managed identity, scoped roles, and all Azure resources.
- Subscription: `ME-M365CPI78642153-tkanazawa-1`
  (`ce828cdb-bff1-4dd6-9610-1622864075a4`), Location: `swedencentral`,
  Target app: `rg-20261020-tts0/app-20261020-tts0`.
- Keep current package `20261202051928.zip` available for rollback; keep
  GitHub noreply email privacy and audio Git exclusion unchanged.
- Scope and release approval: user approved implementation, verification,
  GitHub noreply commit/push, and redeployment to `app-20261020-tts0`.

### Previous Operation: Refined, Emoji-Free Interface

Requested on 2026-12-02 after the .NET 10 deployment.

- Replace all decorative emoji in the rendered application with a small,
  type-safe inline SVG icon component; add no external icon/font dependencies.
- Keep the existing Bootstrap foundation but replace saturated panel headers
  with a restrained slate/blue palette, consistent buttons, spacing, typography,
  and clear empty/recording/processing states.
- Preserve the two-column transcription workspace, full-width summary,
  privacy consent, notes, retry/copy controls, and sample download.
- Correct the current narrow-screen horizontal overflow. Validate at narrow
  mobile and desktop sizes and preserve keyboard-visible focus.
- Preserve escaped text rendering for transcript/summary content and make
  existing error states visible in the redesigned summary panel.
- Keep .NET 10, existing Speech/Foundry APIs, proj-tts0, identity/roles, public
  access, and all shared resources unchanged.
- Validate the actual browser UI and existing regression tests before release.
- Deployment, if approved, changes only the application ZIP on the same
  Sweden Central app in subscription
  `ce828cdb-bff1-4dd6-9610-1622864075a4`.
- Keep current .NET 10 package `20261202042109.zip` available for rollback.
- Public email protection and audio Git exclusion remain unchanged.
- User approved implementation, browser verification, GitHub noreply
  commit/push, and release to the existing app in the same subscription/region.
- Live verification found a cached pre-redesign `app.css` in an existing
  browser despite the correct new package being active. Use .NET 10's standard
  `MapStaticAssets` and `Assets` fingerprinted stylesheet URL to invalidate
  stale styles reliably; revalidate before releasing the correction.
- Added an actual-host regression test that requires a fingerprinted
  stylesheet reference and verifies its response exactly matches current CSS.
- Cache-correction validation: 4 .NET tests passed and 5 production-mode local
  asset/download checks passed. The stylesheet bytes and reviewed responsive
  design are unchanged; no cache-bypass workaround is required for end users.
- Final cache-safe UI deployment and real browser verification completed;
  see Section 12.

### Previous Operation: .NET 10 LTS Upgrade

- Validated source commit: `4b0b60a83aa2d943182150487f7aaa2e3d912c6f`,
  pushed to GitHub with verified noreply author/committer metadata.
- Re-ran tests after committing: 3 passed, then republished that exact source.
- Final ZIP SHA256:
  `5afbc0d30eb25a33d01139df33b1b50c7fef7b0f50cb2f91a3c5fecff2823de6`.
- Final application DLL SHA256:
  `bbe90a9d46b17bb6594b796d9980fe0386c7decddcef5ad275f4b993d5be035e`.

Requested on 2026-12-02 after the security-fix redeployment.

- Upgrade the web application and regression tests from `net8.0` to `net10.0`.
- Upgrade the ASP.NET Core test-host package to the matching .NET 10 release.
  Keep the existing Speech and Foundry SDKs unless validation requires a
  directly related compatibility or vulnerability fix.
- Update the App Service runtime and checked-in Bicep to
  `DOTNETCORE|10.0`; .NET 10 LTS is listed as Active through 2028-11-14.
- The local .NET 10 SDK and runtime are already installed.
- Target remains the existing `rg-20261020-tts0/app-20261020-tts0` app in
  subscription `ce828cdb-bff1-4dd6-9610-1622864075a4`, Sweden Central.
- Preserve `proj-tts0`, model/agent settings, managed identity, scoped roles,
  public-demo behavior, and the sample download. No new resources or workers.
- Validate the .NET 10 build, tests, package vulnerabilities, Linux package,
  download behavior, actual native Speech operation, and Foundry summary.
- Retain the current security-fixed .NET 8 package `20261202034715.zip` and
  its runtime setting for rollback if the runtime cutover fails.
- Runtime cutover may briefly interrupt connections. Do not modify the shared
  App Service plan, shared Foundry resources, or unrelated settings.
- User approved the .NET 10 upgrade, matching test/deployment documentation,
  GitHub noreply commit/push, and production cutover in the same subscription
  and region. Audio must remain excluded from Git.
- Read-only assessment: two net8.0 projects; only the ASP.NET Core test-host
  package needs a matching framework-major update. Current SDK 10.0.404 and
  local runtime 10.0.15 are available; test-host 10.0.15 is available.
- Applicable migration references:
  https://learn.microsoft.com/aspnet/core/migration/80-to-90
  and https://learn.microsoft.com/aspnet/core/migration/90-to-100.
  The application is interactive-server Blazor, not standalone WebAssembly;
  WebAssembly-only boot/environment changes do not apply.
- Runtime cutover and real Speech/Foundry verification completed successfully;
  see Section 11.

### Previous Operation: Code-Only Security Redeployment

Requested on 2026-12-02 after commit and push.

- Source: `ac518281586a696be77e883169d28f113a5edc52`.
- Target: the existing `rg-20261020-tts0/app-20261020-tts0` web app in
  subscription `ce828cdb-bff1-4dd6-9610-1622864075a4`, Sweden Central.
- Replace only the application ZIP and restart this app if needed. No shared
  plan, infrastructure, role assignment, Foundry project/agent/model, Speech
  account, or app setting will be changed.
- Preserve `proj-tts0`, the existing agent, managed identity, public access,
  and the approved downloadable sample. Audio remains excluded from Git.
- No new resources, workers, or quotas are requested.
- Re-run circuit-isolation tests and Linux publish, audit package contents,
  and complete azure-validate before deployment.
- Verify the active Azure package against local hashes, application readiness,
  download behavior, and separate browser-circuit behavior.
- Runtime remains .NET 8; its separate lifecycle upgrade is not part of this
  security-fix redeployment.
- Keep the previous active package available for rollback. Existing browser
  circuits may disconnect during the app restart.
- User confirmed the exact subscription, region, existing app, and code-only
  update/restart through the deployment confirmation form.
- Previous active package: `20261020062219.zip`, retained for rollback.
- Deployment and live verification completed successfully; see Section 10.

### Security Revision: 2026-12-02

- Corrected the shared Speech service lifetime to a Blazor circuit scope,
  isolated recording filenames, and added asynchronous resource cleanup.
- Three actual-host regression tests cover cross-circuit event isolation,
  concurrent recording separation, and scope disposal without Azure calls.
- Release tests and the Linux publish passed. Both NuGet's transitive advisory
  audit and an independent 63-package advisory scan found no known remaining
  dependency CVEs.
- At this security-only revision the runtime remained .NET 8. Its subsequent
  completed upgrade to .NET 10 LTS is recorded in Section 11.
- The revision was first committed to Git only, then redeployed with explicit
  user approval. The deployed security-fix verification is recorded in
  Section 10.

### Revision: Sample Audio and Foundry Project Correction

Requested on 2026-10-20:

- Publish the user-supplied WAV as an explicitly downloadable test sample in
  the existing application, using an ASCII filename.
- Replace the application project's `proj-default` reference with the user's
  requested existing `proj-tts0` project.
- Keep the same subscription, Sweden Central location, web app, Speech account,
  shared hosting plan, and existing GPT-4o model deployment.
- Existing `proj-tts0` is Succeeded and its project endpoint is
  `https://foundry-shared-swd.services.ai.azure.com/api/projects/proj-tts0`.
  Its agent list is empty; create `agent-20261020-tts0` there with the existing
  `gpt-4o` model deployment and the current repository instructions.
- One supplied WAV: 17,854,162 bytes, approximately 93 seconds, 48 kHz,
  16-bit stereo. Publish it as `emergency-conversation.wav` without
  transcoding, preserving SHA256
  `7f6b46519396d947c17ee42e6feac3de18bf1af1155c5702f64dd310fa98e9aa`.
- Add a visible download link below the main header and a fixed download route
  that serves the approved file as `audio/wav`, with Content-Disposition
  attachment and HTTP byte-range support. Do not add arbitrary file access or
  an upload feature.
- Package only this approved sample, not the audio inbox. The user explicitly
  confirmed this is their own voice and fictional test content, approved public
  redistribution, and approved deleting the obsolete application-specific
  agent and role from `proj-default` after successful migration.
- Updated on 2026-12-02: exclude the sample from Git while retaining the local
  file, publish asset, and deployed download. New checkouts must obtain the
  approved sample separately before building or publishing, as documented in
  README. No Azure redeployment is required for this Git-only change.
- Validate the download's headers, byte length, SHA256, browser link, and
  published package contents, then verify summarization against `proj-tts0`.
- Confirm public redistribution of the supplied audio and whether to remove
  this application's obsolete role assignment and agent from `proj-default`.
- Preserve the previous deployment results below as historical evidence until
  the updated deployment has passed validation.
- Capacity delta: zero new resource groups, web apps, workers, Speech accounts,
  Foundry projects, or model deployments. One new project-scoped role is needed;
  remove the former project-scoped role only with approval. Existing hosting
  and regional quotas are unchanged.

## 2. Requirements and Approval

- Subscription: ME-M365CPI78642153-tkanazawa-1
  (`ce828cdb-bff1-4dd6-9610-1622864075a4`).
- Location: `swedencentral`.
- New resource group: `rg-20261020-tts0`.
- Classification: small, cost-conscious demonstration environment.
- Access: publicly accessible without authentication, explicitly selected by
  the user. Keep the application's privacy notice and demo-only restrictions.
- Authentication to Azure dependencies: system-assigned managed identity.
- Existing resources must not be deleted, resized, or have existing agents or
  model deployments overwritten, except the specifically approved obsolete
  application agent and its role assignment during the proj-tts0 correction.
- User approved this subscription, location, resource scope, project/model
  reuse, scoped role assignments, and repository deployment documentation
  through the confirmation form on 2026-10-20.

## 3. Components Detected

| Component | Technology | Source |
|-----------|------------|--------|
| Web UI and server | .NET 10 LTS, Blazor Server | `Program.cs`, `Components/` |
| Transcription and diarization | Speech SDK 1.47.0, Fast Transcription API | `Services/SpeechRecognitionService.cs` |
| Summarization | Azure.AI.Projects 1.2.0-beta.4, Foundry agent | `Services/SummarizationService.cs` |

## 4. Recipe Selection

Selected: AZCLI.

Use explicitly scoped CLI operations and subscription-scoped Bicep templates
to reuse an existing cross-resource-group App Service plan and Foundry project.
Publish for Linux rather than following the old Windows deployment diagram.
Do not introduce a new hosting plan, container registry, or model.

## 5. Architecture

| Component | Resource | Action |
|-----------|----------|--------|
| App Service plan | `rg-shared/plan-shared-swd`, Linux P1v4 | Reuse unchanged |
| Web app | `rg-20261020-tts0/app-20261020-tts0` | Create after name and capacity checks |
| Speech | `rg-20261020-tts0/speech-20261020-tts0`, S0 | Create with custom endpoint and identity authentication |
| Foundry account | `rg-foundry/foundry-shared-swd` | Reuse unchanged |
| Foundry project | `proj-tts0` | Reuse, replacing the former proj-default reference |
| Summary agent | Dedicated new agent for this application | Create without modifying other agents |
| Summary model | Existing `gpt-4o`, version `2024-11-20` | Reuse deployment unchanged |

Foundry account endpoint:
`https://foundry-shared-swd.services.ai.azure.com/`.

The app requires the project endpoint, not only the account endpoint.
Resolve and validate the project endpoint before deployment.

## 6. Provisioning Limit Checklist

| Resource type | New quantity | Total after deployment | Limit/capacity evidence |
|---------------|--------------|------------------------|-------------------------|
| Microsoft.Resources/resourceGroups | 1 | 25 | 980 per subscription; CLI inventory + official service limits |
| Microsoft.Web/sites on shared plan | 1 | 6 on this plan | Premium has no fixed app-count limit; existing 2 workers are reused, no new workers requested |
| Microsoft.CognitiveServices/accounts in Sweden Central | 1 | 5 | `az cognitiveservices usage list`: 4 used / 200 allowed |
| Foundry model deployments | 0 | Unchanged | Existing GPT-4o deployment is Succeeded |
| Foundry projects | 0 | Unchanged | Existing proj-default is Succeeded |
| Scoped role assignments | 2 | 124 subscription-wide | CLI inventory: 122; 4,000 per subscription documented limit |

- Invoked azure-quotas. Microsoft.Web quota API reports
  `isQuotaApplicable: false`; no compute scale-out is requested.
- Microsoft.CognitiveServices quota API returns BadRequest, so the supported
  Cognitive Services regional usage API supplied actual account usage/limit.
- App and Speech custom-subdomain availability checks both succeeded.
- The operator has Owner on the subscription and can assign scoped roles.
- Existing subscription policy assignments cover databases; no applicable
  region, tag, SKU, or public-access deny policy was found.
- The plan is Linux P1v4, Ready, with 5 sites and 2 workers.
- App Service explicitly lists `DOTNETCORE|8.0` as supported until 2026-11-10.
- Sources: Azure CLI live resource/usage/permission queries, plus
  https://learn.microsoft.com/azure/azure-resource-manager/management/azure-subscription-service-limits

### Tooling and Runtime Checks

- Baseline `dotnet build --no-restore --configuration Release --nologo` passed
  with zero warnings/errors.
- Local PowerShell execution policy prevented running the Foundry setup
  script; no execution policy was changed. The deployment uses direct CLI
  commands and Bicep rather than executing local scripts.
- Foundry MCP failed to initialize its credentials. Use the authenticated Azure
  CLI / supported Foundry REST API as the documented fallback.
- Speech SDK Linux dependencies include OpenSSL and ALSA. Verify the live
  worker's native-library loading and actual transcription after deployment.

## Execution Checklist

- [x] Inspect repository and existing Azure resources.
- [x] Confirm subscription, region, public access, and deployment scope.
- [x] Complete quota, policy, naming, runtime, and permission checks.
- [x] Prepare reproducible deployment artifacts.
- [x] Verify Linux native Speech SDK dependencies and publish contents.
- [x] Build and perform local functional checks.
- [x] Invoke azure-validate and record actual validation proof.
- [x] All validation checks pass
  - [x] Core validation: CLI, authentication, Bicep build, ARM validate, what-if.
  - [x] Docker build: not applicable; managed .NET App Service runtime.
  - [x] Azure Policy validation.
- [x] Create approved resources and scoped role assignments.
- [x] Create a dedicated summary agent using existing GPT-4o.
- [x] Deploy and verify HTTPS, UI, Speech, Foundry, and RBAC.
- [x] Update directly related README instructions and deployment results.

## 7. Validation Proof

### Current Operation: Desktop Viewport Fit (Eliminate Outer Page Scrollbar)

- `.NET 10` build and regression tests: exit code 0; 4 passed, 0 failed.
- Playwright viewport verification across `1920x950`, `1440x900`, `1280x720`, and `1024x768`:
  - Idle state: `documentElement.scrollHeight === clientHeight` at every resolution, with footer completely visible (`14px` bottom padding).
  - Recording state (with `.note-editor` and 15 transcript items): `documentElement.scrollHeight === clientHeight` at every resolution, zero outer scrollbar, and internal `#realtimeArea` scrolling verified.
- Azure CLI / Bicep / ARM / what-if preflight (`validate-deployment.sh`): `OVERALL: PASS`, executed `2026-12-02T15:55:26+09:00` to `2026-12-02T15:56:31+09:00`.

### Previous Operation: Header Sample Link & Three-Column Workspace Layout

- `.NET 10` build and regression tests (`dotnet test .\20251204-speech2text.sln --no-restore --configuration Release`): exit code 0; 4 passed, 0 failed.
- Local published-app static asset & sample download tests: exit code 0; 5 passed.
- Playwright browser layout verification across 286, 320, 768, 852, 1024, 1280, and 1440px widths:
  - Header action order verified: `[サンプル音声] [利用上の注意] [GitHub]`, with tooltip and `download="emergency-conversation.wav"` preserved; standalone `.sample-strip` removed.
  - Three-column side-by-side workspace verified at `>= 1024px`, two-column + full-width summary at `821–1023px`, and single-column stack at `<= 820px`, with zero horizontal overflow and zero decorative emoji.
- Azure CLI / Bicep / ARM / what-if preflight (`validate-deployment.sh`): `OVERALL: PASS`, executed `2026-12-02T15:23:49+09:00` to `2026-12-02T15:25:19+09:00`.
- Static role & runtime check: unchanged (`DOTNETCORE|10.0`, `proj-tts0`, existing scoped identity roles).

### Previous Operation: Refined, Emoji-Free Interface

- Post-deployment cache correction: existing browser CSS was confirmed stale
  by computed `white-space: normal`, absent new selectors, and old background,
  while an uncached request matched the new CSS hash. The root document now
  references the .NET 10 fingerprinted asset and static asset endpoints.
- New regression and existing security tests: exit code 0; 4 passed.
- Actual production-mode publish asset/download checks: exit code 0; 5 passed,
  including fingerprinted CSS equality and private file-path isolation.
- Razor build and existing security regressions: exit code 0; 3 passed.
- Fresh .NET 10 Linux UI publish: passed; package contains the approved sample
  and excludes tests, environment settings, and infrastructure metadata.
- Local published-app download regressions: exit code 0; 4 passed.
- Inspected actual desktop screenshots, then reduced excess header/toolbar
  spacing before repeating validation.
- Actual browser dialog and dashboard checks passed at 286x493, 320x740,
  768x1024, 1024x768, and 1440x1000.
- No horizontal page overflow at any tested size. Dialog remains within the
  viewport; panels stack on mobile/tablet and align side-by-side on desktop.
- Desktop workspace begins within 330px of the top at 1024/1440 widths.
- Rendered UI has no emoji icon characters and uses inline SVGs.
- Keyboard navigation exposes a 3px focus outline. Measured secondary text
  contrast ratios are 4.72:1 or greater.
- Consent keeps the background inert, and initial copy/retry/summary controls
  retain their disabled state until data is available.
- Summary content is rendered as escaped text with CSS-preserved newlines,
  not raw HTML. Existing summary errors are shown before the empty state.
- No application dependencies, service APIs, runtime, identity, roles, or Azure
  topology changes are required.
- CLI/Bicep/ARM/what-if preflight: `OVERALL: PASS`,
  from `2026-12-02T13:53:49+09:00` through `2026-12-02T13:54:56+09:00`.
- The local preview helper was stopped after verification.

#### All UI validation checks pass

- [x] Build and existing security tests.
- [x] Published package and local HTTP/download tests.
- [x] Real responsive layout, consent, keyboard focus, and contrast checks.
- [x] Emoji-free UI source and rendered-state checks.
- [x] Azure authentication, template/policy validation, and what-if.
- [x] Docker/quota changes: not applicable; application ZIP only.
- [x] Existing scoped roles and .NET 10 runtime preserved.

### Current Operation: .NET 10 LTS Upgrade

- Both application and test projects target `net10.0`.
- ASP.NET Core test-host package: `10.0.15`; remaining application SDK package
  versions are unchanged.
- .NET 10 Release build and security regressions: exit code 0; 3 passed.
- Fresh Linux publish to `publish_out/net10-20261202`: passed.
- Published-app local HTTP tests: exit code 0; 4 passed, covering HEAD,
  attachment/MIME/length, full sample SHA256, 206 and 416 ranges, and private
  file-path isolation. Temporary test process was stopped.
- ZIP audit: 51 entries, `net10.0`, Microsoft.NETCore.App and
  Microsoft.AspNetCore.App version 10.0.0 minimum; no tests, private environment
  configuration, infrastructure metadata, or Windows ZIP separators.
- The packaged audio exactly matches the approved original.
- NuGet direct/transitive vulnerability audit: completed successfully with no
  known vulnerable packages in either project.
- CLI/authentication/Bicep/ARM validate/what-if helper: `OVERALL: PASS`,
  from `2026-12-02T13:14:45+09:00` through `2026-12-02T13:15:44+09:00`.
- The existing App Service lists .NET 10 LTS as Active. SDK/runtime are already
  installed locally, so no SDK installation or shared-machine changes.
- No complete ARM deployment will be applied; cutover changes only the
  application's ZIP and `linuxFxVersion` property, preserving existing roles.
- Before cutover, the active rollback package was confirmed as
  `20261202034715.zip` with runtime `DOTNETCORE|8.0`.

#### All .NET 10 validation checks pass

- [x] Matching framework targets and ASP.NET Core package.
- [x] Security regression tests and .NET 10 build.
- [x] Local published-app HTTP/download tests.
- [x] Package/advisory audits.
- [x] Azure CLI, ARM, what-if, and policy preflight.
- [x] Existing scoped identity roles preserved; no assignments to add.
- [x] Docker and provisioning quotas: not applicable; no new resources.

### Current Operation: Code-Only Security Redeployment

- Source commit: `ac518281586a696be77e883169d28f113a5edc52`.
- No application source changes after that commit.
- `dotnet test .\20251204-speech2text.sln --no-restore --configuration
  Release`: exit code 0; 3 passed, 0 failed, 0 skipped.
- Linux publish with `--no-restore --runtime linux-x64 --self-contained false`:
  passed.
- Package inventory: 38 entries; no test artifacts, environment-specific
  settings, infrastructure files, or Windows ZIP entry separators.
- Approved sample length and SHA256: preserved exactly.
- ZIP SHA256:
  `0DD92C2BED09CB9C31470AAFCEF430F8611C6C18A41D023D28D1B8B11B83D034`.
- Application DLL SHA256:
  `64CB3F5FFBA5EE3D85E2B3366E9727609ECE7E23075114C31196DF0AC8B7B600`.
- Core validation helper executed from `2026-12-02T12:44:21+09:00`
  through `2026-12-02T12:45:25+09:00`: CLI, authentication, Bicep compilation,
  ARM validate, and what-if all passed, `OVERALL: PASS`.
- The existing template dry-run is preparation evidence only; no ARM deployment
  will be executed. Its nested property-change counts do not authorize any
  infrastructure update.
- Existing project endpoint is `proj-tts0`; application identity is unchanged.
- No RBAC changes are needed. Verify existing live resource-scoped roles after
  deployment.

#### All validation checks pass

- [x] Core CLI, authentication, Bicep build, ARM validation, and what-if.
- [x] Application build and circuit-isolation tests.
- [x] Deployment package and sample integrity audit.
- [x] Docker build: not applicable.
- [x] Azure Policy preflight: ARM validation passed; no resource changes planned.
- [x] Static role verification: no changes from the reviewed scoped roles.

### Current Revision: Sample Download and proj-tts0

- User approved public distribution of their own fictional test audio and
  removal of only the obsolete application-specific agent and role.
- Linux publish: PASS; 38 ZIP entries with correct path separators.
- Packaged sample: 17,854,162 bytes; SHA256 matches the approved source.
- No environment-specific configuration or inbox files are packaged.
- Local published-app integration tests: 4 passed, 0 failed, exit code 0.
  Covered HEAD/attachment/MIME, full-download SHA256, 206 byte ranges,
  416 invalid ranges, and 404 for unlisted/private file paths.
- Temporary local test process was stopped after testing.
- Bicep compilation with `proj-tts0` parameters: PASS.
- Formal ARM validation and what-if: PASS, run between
  `2026-10-20T15:17:01+09:00` and `2026-10-20T15:19:44+09:00`.
- The complete template validates. Its helper reports nested property-level
  changes as create/delete counts; structured review confirms zero resource
  deletes. To avoid reapplying unrelated Speech and app defaults, execute only
  the existing `foundry-access.bicep` module for `proj-tts0`, then update the
  existing app's Foundry endpoint and deploy the package.
- Targeted role-module ARM validation: Succeeded. Targeted what-if creates
  exactly one project-scoped role assignment and modifies/deletes no resources.
- The targeted role has Foundry User data access only on `proj-tts0`. The
  existing Speech account, hosting plan, model deployment, and Speech role are
  not deployment targets for this revision.
- Deployment and obsolete-artifact cleanup: completed; see Section 9.

#### Revision Validation Checklist

- [x] All revision validation checks pass
  - [x] Core CLI/authentication/Bicep/ARM validate/what-if checks.
  - [x] Application build and exact packaged-audio checks.
  - [x] Docker: not applicable; existing managed App Service runtime.
  - [x] Static roles: Foundry User on proj-tts0, Speech User unchanged.
  - [x] Azure Policy preflight.

### Initial Deployment Validation History

Pre-validation preparation checks completed on 2026-10-20:

- `dotnet publish .\20251204-speech2text.csproj --configuration Release
  --runtime linux-x64 --self-contained false --output .\publish --nologo`:
  passed.
- `az bicep build --file .\infra\main.bicep --outfile .\obj\deployment.json`:
  passed after correcting a Bicep symbol/function name collision.
- Publish inventory assertions: no environment-specific appsettings files or
  infra directory; `agent-instructions.md` and the Linux Speech native library
  are present.
- Local published app `/health` in public mode: HTTP 200, body `Healthy`.
  The temporary process was stopped after the check.
- Foundry REST `GET /agents?api-version=v1` using the Azure CLI identity:
  passed; dedicated agent name is not already present.
- Linux deployment ZIP prepared and audited; final packaging uses MSBuild's
  cross-platform ZipDirectory task.

Formal azure-validate checks:

- Started: `2026-10-20T11:58:47+09:00`.
- Completed: `2026-10-20T11:59:46+09:00`.
- Command: the skill's `validate-deployment.sh --scope sub --location
  swedencentral --subscription ce828cdb-bff1-4dd6-9610-1622864075a4`,
  executed with Git Bash.
- Azure CLI available: PASS.
- Authentication and confirmed subscription: PASS.
- Bicep compilation: PASS.
- `az deployment sub validate`: PASS.
- `az deployment sub what-if`: PASS, 8 creates, 0 modifies, 0 deletes.
- Existing shared resources are references, not update targets.
- Applicable policy validation: PASS through ARM preflight.
- Docker build: not applicable.
- Static role verification: PASS.
- ZIP inventory: 37 entries, correct root, no environment-specific settings.
- ZIP SHA256:
  `338BEFDC9F39283E108BA679486AAEA1500E9F330DA732D2EDC675137EC3AFA4`.
- Core validation helper verdict: `OVERALL: PASS`.

### Role Assignment Verification

- Application system-assigned identity receives Cognitive Services Speech User
  (`f2dc8367-1007-4938-bd23-fe263f013447`) only on its Speech account. This
  includes realtime frontend and transcription data operations without key
  management permissions.
- The same identity receives Foundry User
  (`53ca6127-db72-4b80-b1b0-d745d6d5456d`) only on `proj-default`. The existing
  SDK reads agent definitions and invokes Responses; the interaction-only
  Foundry Agent Consumer role is insufficient for the definition lookup.
- No application identity receives resource-group or subscription-wide roles.
- Static role review: passed.
- PowerShell Core is not installed. The provided Bash validation workflow runs
  successfully through installed Git Bash without changing execution policies.

## 8. Initial Deployment Results (History)

- Application: https://app-20261020-tts0.azurewebsites.net/
- Health: https://app-20261020-tts0.azurewebsites.net/health
- Infrastructure deployment: `speech-20261020-tts0`, Succeeded.
- Application package deployment:
  `bae6cab3-ccb9-4c52-a9d2-a8cadff7b84a`, status 4, complete and active,
  completed `2026-10-20T03:12:44Z`.
- Dedicated Foundry agent: `agent-20261020-tts0`, version `1`, model `gpt-4o`.
- Application identity: `de3f514c-5ef7-40f4-a125-dcaeca98e28c`.
- Access: public without Basic or Entra authentication, as approved.
- No shared hosting-plan settings, existing model deployments, or existing
  agents were overwritten.

### Deployment Fixes Verified

- Windows PowerShell Compress-Archive generated backslash-separated ZIP
  entries, causing Linux static assets to return 404. The project now packages
  Linux publishes with MSBuild ZipDirectory. The final archive was checked
  for forward-slash entry names, correct root layout, included browser assets,
  and excluded environment-specific settings.
- Both app workers were restarted to mount the corrected package. The existing
  shared plan was not restarted or resized.
- The CLI's initial startup-status tracking did not finish after SCM had
  confirmed deployment success. Only the local tracking process was stopped.
  Subsequent deployment used asynchronous submission without status tracking;
  actual SCM completion, HTTP readiness, and browser workflows were verified
  separately.
- Agent creation initially rejected PowerShell's decorated Get-Content value.
  Reading the instruction text as a plain string and asserting the serialized
  JSON type resolved the request. No existing agent was changed.

### Live Role Verification

Passed: the application identity has exactly two assignments:

1. Cognitive Services Speech User on `speech-20261020-tts0`.
2. Foundry User on `foundry-shared-swd/projects/proj-default`.

There are no resource-group or subscription-wide application roles.

### Runtime Validation Evidence

Strategy: exercise the actual Azure deployment, not mocked service responses.
Use dependency-free Node HTTP/RBAC checks and the integrated Playwright browser
against the production URL. Use only locally synthesized fictional Japanese
speech and a fictional correction note. No real microphone or personal data
is used.

- Node: v24.16.0.
- Docker: unavailable and not required; the infrastructure tier is actual Azure.
- Browser: integrated Playwright MCP; no new browser packages were installed.
- Three runnable Node test files: public access/HTTPS/health, HTML/static
  assets, and exact resource-scoped identity roles.
- `node --test` across all three files: exit code 0, 3 passed, 0 failed,
  0 skipped.
- Browser flow: privacy consent -> synthetic microphone stream -> realtime
  transcription -> correction note -> stop recording -> Fast Transcription
  diarization -> GPT-4o summary: PASS. Browser MCP reports call success rather
  than a process exit code.
- Actual Japanese realtime text and a labeled diarized transcript were
  displayed. The final summary contained the expected sections, fictional
  symptom, temperature, and follow-up interval.
- Native Speech SDK execution and both Speech APIs succeeded on Linux; no
  additional native-library installation was needed.
- HTTP redirects to HTTPS, `/health` returns 200/Healthy without credentials,
  and all three local CSS/JS assets return 200.
- Scope limitation: a single synthesized voice was used. Physical microphone
  permissions, multi-speaker accuracy, sustained load, and production security
  were not certified.
- Synthetic microphone injection was removed and the browser returned to the
  normal public application. Both loopback-only audio helpers were stopped.

## 9. Current Deployment Results: Sample Audio and proj-tts0

Completed: `2026-10-20T15:29:30+09:00`.

- Application: https://app-20261020-tts0.azurewebsites.net/
- Download:
  https://app-20261020-tts0.azurewebsites.net/samples/emergency-conversation.wav
- Package deployment: `4bd0c22c-71da-45af-8332-2d2a53fee418`, status 4,
  complete and active, completed `2026-10-20T06:22:27Z`.
- Package SHA256:
  `38EE202D255B650C95CEBA7644E0DBAF4D8D0DF58D82CA3880705DF99E6D7445`.
- The sample's full public download is byte-identical to the approved inbox
  file; length 17,854,162 bytes and SHA256
  `7f6b46519396d947c17ee42e6feac3de18bf1af1155c5702f64dd310fa98e9aa`.
- Download uses `audio/wav`, Content-Disposition attachment, GET/HEAD, and
  byte-range processing. Unknown sample paths and the private asset directory
  are not publicly served.
- Corrected project endpoint:
  `https://foundry-shared-swd.services.ai.azure.com/api/projects/proj-tts0`.
- Dedicated agent in proj-tts0: `agent-20261020-tts0`, version 1, active,
  model `gpt-4o`. Its instruction text was round-trip verified against the
  UTF-8 repository source.
- Live identity roles verified: exactly Cognitive Services Speech User on
  the existing Speech account and Foundry User on proj-tts0.
- The old role assignment
  `c9438649-bbe2-58fa-91ab-7f9f81784499` was removed only after successful
  summarization in the corrected environment.
- The old dedicated proj-default agent was deleted with approval; its GET
  returns 404. The new proj-tts0 agent remains active. No project, shared model,
  hosting-plan settings, or other agent was deleted or overwritten.

### Current Runtime Validation

- Local published-app suite: exit code 0, 4 passed, 0 failed.
- Final live Node suite: exit code 0, 7 passed, 0 failed, 0 skipped, across four
  runnable test files.
- Coverage: public HTTPS/health, unchanged browser assets, exact role scopes,
  attachment headers, full audio SHA256, valid and invalid ranges, and private
  file-path isolation.
- Browser MCP verified the visible sample card, exact link target and download
  filename, then replayed all 92.99 seconds of the publicly approved sample
  through a synthetic microphone stream.
- Realtime transcription, labeled diarization, and the expected GPT-4o summary
  sections completed successfully through the deployed application.
- The browser was hidden, so event dispatch and timer-based waits were used
  instead of visibility-dependent animation-frame waits.
- The first live download probe ran before all workers had finished refreshing
  and returned 404. After checking the actual new route's readiness, all four
  download tests and the final seven-test suite passed without code fallbacks.
- Node v24.16.0 and integrated Playwright were used against real Azure.
  Docker is unavailable and was not needed; no mock cloud services were used.
- No physical microphone was accessed. The injected stream was removed, its
  AudioContext closed, and the browser restored to the normal application.
- Known gaps: physical device permissions, audio-recognition accuracy against
  a manually labeled reference, and sustained/concurrent load were not tested.

## 10. Deployed Security Fix: 2026-12-02

- Source commit: `ac518281586a696be77e883169d28f113a5edc52`.
- URL: https://app-20261020-tts0.azurewebsites.net/
- Deployment ID: `08b8045a-a868-4359-b1ae-ad757653a6c5`.
- Deployment completed: `2026-12-02T03:47:22Z`, status 4, complete and active.
- Active package: `20261202034715.zip`.
- Previous package `20261020062219.zip` remains available for rollback.
- Downloaded the actual active Azure package with authenticated SCM access.
  Its ZIP SHA256 and application DLL SHA256 both exactly match the locally
  validated security-fixed build recorded in Section 7.
- Restarted only this application. No shared plan, resources, app settings,
  model deployments, agents, or role assignments were changed.
- Existing `proj-tts0` endpoint, agent name, managed identity, public access,
  and approved audio download are unchanged.

### Post-Deployment Verification

- Application health: HTTP 200 after normal restart warmup.
- Live Node tests: exit code 0; 7 passed, 0 failed, 0 skipped.
  Verified public HTTPS/health, static assets, exactly two intended scoped
  roles, attachment headers, full audio hash, valid/invalid ranges, and
  isolation of private file paths.
- Local actual-host security regressions: exit code 0; 3 passed.
- Opened two separate browser tabs/circuits. Verified matching ARR affinity
  cookie hashes without displaying cookie values, then reloaded both circuits.
- Replayed only the first 20 seconds of the already-public approved sample as
  a synthetic microphone stream in the speaker circuit. No physical microphone
  was accessed.
- Speaker circuit received realtime transcription. The non-recording observer
  circuit retained its empty-transcript placeholder and disabled copy button;
  no speaker transcript appeared there.
- Speaker stop -> Fast Transcription diarization -> Foundry GPT-4o summary
  succeeded. Expected summary sections were present. The observer retained
  empty transcription/diarization and a disabled summary button.
- Removed the synthetic stream override, closed its AudioContext, and restored
  the primary browser tab to the normal public application.
- Final live settings check completed at `2026-12-02T12:53:25+09:00`.
- No runtime upgrade was performed in that security-only deployment. The
  subsequent .NET 10 LTS cutover is recorded below.

## 11. Verified .NET 10 LTS Deployment

Completed verification: `2026-12-02T13:26:31+09:00`.

- Source commit: `4b0b60a83aa2d943182150487f7aaa2e3d912c6f`.
- URL: https://app-20261020-tts0.azurewebsites.net/
- Deployment ID: `da77a1ba-8777-4e58-9dc3-c3ea5a066d70`.
- Package upload completed `2026-12-02T04:21:16Z`, status 4, complete and active.
- Active package: `20261202042109.zip`.
- Azure runtime setting is now `DOTNETCORE|10.0`; Always On and WebSockets
  remain enabled. The active runtime configuration requires both
  Microsoft.NETCore.App and Microsoft.AspNetCore.App 10.0, with no configured
  major-version roll-forward override.
- Downloaded and inspected the actual active Azure ZIP. Its complete ZIP and
  application DLL hashes match the final committed build recorded above.
- The new package was uploaded without restarting first, then only this app's
  runtime was changed to .NET 10 and the app restarted.
- Existing `proj-tts0`, agent/model, managed identity, two resource-scoped
  roles, public access, approved sample bytes, and shared plan are unchanged.
- The previous security-fixed .NET 8 package `20261202034715.zip` remains
  available for rollback; no rollback was needed.

### .NET 10 Verification Results

- Release build/security regressions: exit code 0; 3 passed.
- Local published .NET 10 HTTP/download tests: exit code 0; 4 passed.
- Production HTTP/assets/download/RBAC tests: exit code 0; 7 passed.
- NuGet direct/transitive audit and focused direct-package advisory scan found
  no known vulnerable packages.
- Verified native Speech SDK realtime recognition on the actual .NET 10
  worker using the first 20 seconds of the already-public test sample.
- Fast Transcription diarization and the existing Foundry GPT-4o summary
  completed successfully with the expected summary sections.
- A second browser circuit with matching ARR affinity remained empty while
  the speaker circuit received transcription; its copy and summary controls
  stayed disabled. The prior circuit-isolation security fix is preserved.
- No physical microphone was accessed. The synthetic stream was removed,
  AudioContext closed, observer navigated away, and the primary tab restored
  to the normal public application.
- Native SDK/package upgrades beyond the matching ASP.NET Core test host were
  not needed. No machine-wide SDK/runtime installation or removal was done.
- Known gaps: physical-device permissions, manually labeled recognition
  accuracy, and sustained/concurrent load remain outside this validation.

## 12. Verified Refined Interface Deployment

Completed verification: `2026-12-02T14:25:39+09:00`.

- Design source: `1da0014b1cdbe3eba30d81eaafb74d7f53a22583`.
- Final cache-safe source: `5f715a8a4cf3f8ffe27c6879c6036986563833ad`.
- URL: https://app-20261020-tts0.azurewebsites.net/
- Final deployment: `96ee4eef-082e-4e25-a8e0-69b14ee833da`, status 4,
  complete and active, uploaded `2026-12-02T05:19:36Z`.
- Active package: `20261202051928.zip`.
- ZIP SHA256:
  `b59989bb9be59c02142636cb5acedb8371ef6353b106b4e7c8fc2a53fa63b3b2`.
- Application DLL SHA256:
  `1a57ecb4e4a8783e6e8ccbeecf43736ccc116c5f695099926e84439983868e66`.
- Reviewed stylesheet SHA256:
  `494445e0b23e33f525a676377bc74b52bd038471ba4c49b16703ffe550fa8817`.
- Downloaded and inspected the actual active Azure ZIP: all three hashes
  match the reviewed final build.
- The final root references `app.51mbk34xiy.css` via .NET 10 asset
  fingerprinting. An existing browser with the old CSS cached loaded the
  new theme through ordinary navigation, without clearing/bypassing its cache.

### Appearance and Accessibility

- Decorative emoji replaced with typed inline SVG icons throughout the
  header, recording controls, sample link, note editor, panels, and consent UI.
- Restrained slate/blue styling, consistent controls, muted speaker tones,
  compact desktop spacing, and clear empty/processing states.
- Actual dialog and dashboard layout passed at 286x493, 320x740, 768x1024,
  1024x768, and 1440x1000 with no horizontal overflow.
- Desktop panels align side-by-side; narrow layouts stack. Dialog content
  scrolls within the viewport while consent controls stay accessible.
- Secondary text contrast measured at least 4.72:1; keyboard focus is visible
  with a 3px outline. Consent makes background controls inert.

### Functional Verification

- .NET tests: exit code 0; 4 passed, including the new fingerprinted/current
  stylesheet HTTP regression and existing circuit-isolation tests.
- Production-mode local asset/download tests: exit code 0; 5 passed.
- Final production HTTP/assets/download/RBAC tests: exit code 0; 7 passed.
- Actual native Speech recognition, Enter-to-add note, realtime copy including
  the note, stop/diarization, diarization copy, retry/processing state, Foundry
  summary, and summary copy were exercised using only the public test sample.
- Final summary output is text-only with no child HTML elements; its actual
  computed whitespace is `pre-wrap`, preserving newlines safely.
- A second circuit with matching ARR affinity remained empty, preserving
  the security fix. No physical microphone or system clipboard was used.
- Synthetic microphone/clipboard overrides were removed, AudioContext closed,
  test data cleared, and the primary tab returned to the normal application.
- Initial UI deployment `01e3a7af-1b94-4de5-8913-482b70369f95` exposed a stale
  browser CSS cache during live testing. The fingerprinting correction was
  validated and deployed before final sign-off.
- .NET 10, Always On, WebSockets, proj-tts0, agent/model, identity/scoped roles,
  public-demo behavior, and approved sample bytes remain unchanged.
- No icon/font packages, other dependencies, shared resources or app settings
  were added/changed. Audio and private environment files remain outside Git.
- Known gaps: physical-device permissions, manually labeled speech accuracy,
  and sustained/concurrent load were not certified.

## 13. Verified Header Sample Link & Three-Column Layout Deployment

Completed verification: `2026-12-02T15:33:00+09:00`.

- UI layout source commit: `d7401277b9b291fe6f8fb3f11d673e99d14598aa`.
- URL: https://app-20261020-tts0.azurewebsites.net/
- Final deployment: `0afef8fe-d3b0-415f-bc09-9cfbad8008ce`, status 4,
  complete and active, uploaded `2026-12-02T06:31:55Z`.
- Active package: `20261202063148.zip` (47 entries; added
  `<Content Remove="publish\**;publish_out\**" />` in `.csproj` so nested
  local publish folders are excluded).
- ZIP SHA256: `bda3d04fd8d5cfe7d8713a6cd1e8b64ae62f367764afbb50438ebe6e4a6302b9`.
- Application DLL SHA256: `45635e4675a916c462219efb0980fb55f0655b18097b5c830d31cd8e081cd4a0`.
- Stylesheet SHA256: `b312a0ec5a78466551d696a00a947e57370ac0e6c527affd4a6e835608e95d11`
  (served via fingerprinted `app.n3jgegobxj.css`).
- Live browser check confirmed header actions `[サンプル音声] [利用上の注意] [GitHub]`,
  removal of standalone `.sample-strip`, and pixel-aligned 3-column panels
  (`tops: [235, 235, 235]`, `bottoms: [911, 911, 911]`, `headerHeights: [74, 74, 74]`).
- All 4 .NET tests and all 7 live HTTP/static/download/RBAC checks passed.

## 14. Verified Desktop Viewport-Fit Deployment

Completed verification: `2026-12-02T16:01:00+09:00`.

- Viewport-fit source commit: `5bbd514`.
- URL: https://app-20261020-tts0.azurewebsites.net/
- Final deployment: `335b7979-3406-4f96-a884-6f05d83065fb`, status 4,
  complete and active, uploaded `2026-12-02T07:00:06Z`.
- Active package: `20261202065959.zip` (47 entries).
- ZIP SHA256: `0f481eed775f7365ce22d098357c00bd83b590657ab5d10af947aca7b08f644e`.
- Stylesheet SHA256: `2efe3331a27c638ff85984776d1d932b1166ee163bcb2a1ec1509344bb0177d3`
  (served via fingerprinted `app.amfbe0p6v4.css`).
- Live browser check at `1920x950` confirmed `docScrollH === docClientH` (`950px`),
  `footerBottom: 936px`, and zero outer page scrollbar both idle and with the
  recording note bar + transcript entries visible.
- All 4 .NET tests and all 7 live HTTP/static/download/RBAC checks passed.
