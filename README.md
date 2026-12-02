# リアルタイム音声文字起こしシステム

Azure Speech ServiceとMicrosoft Foundryを使用したリアルタイム音声文字起こし、話者分離、AI要約のデモアプリケーションです。

## ⚠️ 重要な注意事項・免責事項

**このシステムはデモンストレーション目的のみです。以下の点にご注意ください：**

### 🔒 データとプライバシー
- **音声データは一時的にサーバーに保存されます**
- 文字起こし結果と要約は**クラウドサービスに送信**されます
- **会話履歴はサービス側に保存**されます
- データは暗号化された通信で送信されますが、**完全な秘匿性は保証されません**

### 🚫 絶対に入力してはいけない情報
- **実名、住所、電話番号**などの個人を特定できる情報（PII）
- **証明書番号、ID番号、マイナンバー**
- その他の**機密情報や個人情報**

### ⚠️ 免責事項
- 音声認識と話者分離の精度は**保証されません**
- AI要約の内容の正確性は**保証されません**
- このシステムの使用による**いかなる損害についても責任を負いません**

### 🌍 個人情報の取り扱い
- **このアプリはデモ・検証目的です**
- **実在の個人情報は入力しないでください**
- 本番環境での使用には法的審査が必要です

### 💡 推奨される使い方
架空のシナリオでのデモンストレーションにご利用ください。テストデータには「サンプルA」「テストケース1」などをお使いください。

## アーキテクチャ

### システム構成図

```
┌─────────────────────────────────────────────────────────────────┐
│                         ユーザー（ブラウザ）                          │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              Web Audio API (マイク入力)                   │  │
│  │         PCM 16kHz 16-bit mono → WebSocket送信             │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────┬───────────────────────────────────────┘
                          │ HTTPS / WebSocket
                          ▼
┌─────────────────────────────────────────────────────────────────┐
│              Azure App Service (Sweden Central)                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │         .NET 10.0 Blazor Server (linux-x64)              │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  Home.razor (UI)                                   │  │  │
│  │  │  ├─ リアルタイム文字起こし表示                      │  │  │
│  │  │  ├─ 話者分離結果表示                               │  │  │
│  │  │  └─ AI要約生成                                     │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  SpeechRecognitionService.cs                       │  │  │
│  │  │  ├─ リアルタイム文字起こし (ConversationTranscriber)│  │  │
│  │  │  ├─ 音声バッファリング → WAV保存                    │  │  │
│  │  │  └─ 話者分離 (Fast Transcription API)              │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  SummarizationService.cs                           │  │  │
│  │  │  └─ AI要約生成 (Azure AI Agent)                    │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  │                                                            │  │
│  │  Managed Identity (System-assigned)                       │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────┬───────────────────────┬───────────────────────────┘
              │                       │
              ▼                       ▼
┌─────────────────────────┐  ┌──────────────────────────────────┐
│  Azure Speech Service   │  │  Microsoft Foundry               │
│  (Sweden Central)       │  │  (Sweden Central)                │
│  ┌───────────────────┐  │  │  ┌────────────────────────────┐ │
│  │ Real-time STT     │  │  │  │  AI Agent (GPT-4o)         │ │
│  │ Conversation      │  │  │  │  ├─ スレッド管理           │ │
│  │ Transcriber       │  │  │  │  ├─ 会話履歴保存           │ │
│  └───────────────────┘  │  │  │  └─ 要約生成              │ │
│  ┌───────────────────┐  │  │  └────────────────────────────┘ │
│  │ Fast Transcription│  │  │                                  │
│  │ API (2024-11-15)  │  │  │  認証: Azure AI User ロール     │
│  │ ├─ 話者分離       │  │  └──────────────────────────────────┘
│  │ └─ WAV入力        │  │
│  └───────────────────┘  │
│                         │
│  認証: Cognitive Services│
│        User ロール      │
└─────────────────────────┘
```

### データフロー

1. **リアルタイム文字起こし**
   - ブラウザ → Web Audio API → PCM音声データ
   - App Service → Azure Speech (ConversationTranscriber)
   - リアルタイム結果 → Blazor UI更新

2. **話者分離処理**
   - 録音停止 → サーバー側で音声バッファ → WAV保存
   - WAV → Azure Speech Fast Transcription API
   - 話者分離結果 → UI表示

3. **AI要約生成**
   - 文字起こしテキスト → Microsoft Foundry Agent
   - GPT-4oで要約処理 → スレッド保存
   - 要約結果 → UI表示

### 認証方式

- **開発環境**: API Key (appsettings.Development.json)
- **本番環境**: Managed Identity (System-assigned)
  - Azure AI User (Microsoft Foundry)
  - Cognitive Services User (Speech Service)

## 機能

- 🎤 **リアルタイム音声文字起こし**: ブラウザマイクからの音声をリアルタイムで文字起こし
- 👥 **話者分離**: 停止後に高精度な話者分離を実行（Azure Speech Fast Transcription API使用）
- 🤖 **AI要約生成**: Microsoft Foundry Agentによる内容要約
- 📝 **速記者メモ**: 文字起こし中にメモを挿入可能
- 💾 **音声保存**: サーバー側でWAV形式で一時保存（再実行ボタン用に保持）
- 🔄 **再実行機能**: 話者分離が失敗した場合、再実行ボタンで再試行可能
- 🎨 **3カラムUI**: リアルタイム文字起こし・話者分離結果・AI要約を横並びで一覧表示

## 必要な環境

- .NET 10.0 SDK
- Azure Speech Serviceサブスクリプション
- Microsoft Foundryプロジェクトとエージェント
- モダンブラウザ(Chrome, Edge推奨)

## セットアップ

### 1. リポジトリのクローン

```bash
git clone <repository-url>
cd 20251204-speech2text
```

### 2. Azure Speech Serviceの設定

1. [Azure Portal](https://portal.azure.com)でSpeech Serviceリソースを作成
2. カスタムドメインのエンドポイントとリソースIDを取得し、実行するIDに **Cognitive Services Speech User** ロールを割り当て
3. 開発環境用の設定ファイルを作成:

```bash
cp appsettings.json appsettings.Development.json
```

4. `appsettings.Development.json`に実際の値を設定:

```json
{
  "AzureSpeech": {
    "Endpoint": "https://YOUR_SPEECH_RESOURCE.cognitiveservices.azure.com/",
    "ResourceId": "/subscriptions/YOUR_SUBSCRIPTION_ID/resourceGroups/YOUR_RESOURCE_GROUP/providers/Microsoft.CognitiveServices/accounts/YOUR_SPEECH_RESOURCE"
  },
  "AzureAI": {
    "ProjectEndpoint": "https://YOUR_AI_FOUNDRY_RESOURCE.services.ai.azure.com/api/projects/YOUR_PROJECT",
    "AgentName": "YOUR_AGENT_NAME"
  },
  "Recognition": {
    "Language": "ja-JP"
  }
}
```

**⚠️ セキュリティ警告**: 
- `appsettings.Development.json`は`.gitignore`に含まれています
- `appsettings.json`は本番用のプレースホルダー値のみでGitにコミット可能です
- APIキーを含むファイルをコミットしないでください
- Azureへの接続はAPIキーではなく `DefaultAzureCredential` を使用します。ローカルでは `az login` でサインインし、Foundryプロジェクトにも **Foundry User** ロールを割り当ててください
- 環境別の `appsettings.*.json` は発行物に含めません。App Serviceの設定は環境変数で渡します

### 3. アプリケーションの実行

新しいチェックアウトでは、ビルド前に[テスト音声の準備](#テスト音声のダウンロード)を済ませてください。

```bash
dotnet build
dotnet run
```

ブラウザで `https://localhost:5001` を開きます。

### 接続ごとの音声分離とテスト

音声認識サービスはBlazorの接続（circuit）単位で管理します。音声バッファと文字起こしイベントを別の接続と共有せず、録音ごとに重複しない一時ファイルを使用します。接続のスコープが破棄されると、認識処理・音声ストリーム・イベント購読・メモリ上の音声バッファを解放します。

```powershell
dotnet test .\20251204-speech2text.sln --configuration Release
```

回帰テストでは、異なる接続スコープ間のイベント分離、同時録音ファイルの独立性、スコープ破棄時の状態解放を、Azureへの接続やマイク入力なしで確認します。

## 使い方

### テスト音声のダウンロード

画面右上ヘッダーの「サンプル音声」から、救急会話サンプルを取得できます。

- ダウンロードURL: https://app-20261020-tts0.azurewebsites.net/samples/emergency-conversation.wav
- ローカルの配置先: `SampleAudio/emergency-conversation.wav`（Gitには含めません）
- 形式: WAV、48kHz、16bit、ステレオ、約93秒、17,854,162バイト
- SHA256: `7f6b46519396d947c17ee42e6feac3de18bf1af1155c5702f64dd310fa98e9aa`
- 提供者本人の声によるテスト用会話で、一般公開の許可を得ています。音声内容は変換していません。

ダウンロードはファイル保存用のヘッダーとHTTP Rangeに対応しています。音声ファイルのアップロード・直接文字起こし機能ではありません。

音声ファイルはGitの管理対象から除外します。ローカルに配置したサンプルはビルド・発行物に含まれるため、アプリのダウンロード機能は引き続き利用できます。

新しいチェックアウトでは、ビルド・発行前に公開サンプルを取得して配置してください。

```powershell
New-Item -ItemType Directory -Path .\SampleAudio -Force | Out-Null
Invoke-WebRequest -Uri 'https://app-20261020-tts0.azurewebsites.net/samples/emergency-conversation.wav' -OutFile .\SampleAudio\emergency-conversation.wav
```

### 文字起こしと要約

1. 初回アクセス時に**プライバシーポリシーと利用規約**を確認し、同意する
2. **マイクON**ボタンをクリックして録音開始
3. 音声が自動的にリアルタイムで文字起こしされます（左カラム）
4. **速記者メモ**欄にメモを入力してEnterで追加
5. **停止ボタン**をクリックすると話者分離が実行されます（中央カラム）
6. 話者分離が失敗した場合は**再実行ボタン**で再試行できます
7. **要約生成**ボタンで内容を要約し、右カラムに表示します（Microsoft Foundry Agent使用）
8. 音声データはサーバー側で一時保存されます（再実行用）

## 技術スタック

- **バックエンド**: .NET 10.0 Blazor Server（LTS）
- **Azure Speech SDK**: 1.47.0
- **Fast Transcription API**: 2024-11-15
- **Microsoft Foundry**: Azure.AI.Projects 1.2.0-beta.4
- **認証**: Azure.Identity (DefaultAzureCredential / Managed Identity)
- **フロントエンド**: Bootstrap 5.3.0
- **UI**: インラインSVGアイコン、落ち着いた配色、狭い画面にも対応した3カラムレイアウト。装飾用の絵文字や外部アイコンフォントは使用しません
- **静的ファイル**: .NET 10の `MapStaticAssets` と `Assets` でUIスタイルシートをフィンガープリント付きURLから配信し、更新後の旧CSSキャッシュ混在を防止します
- **音声処理**: Web Audio API (ScriptProcessorNode)

## プロジェクト構造

```
├── Components/
│   └── Pages/
│       └── Home.razor          # メインUI（プライバシー通知含む）
├── Services/
│   ├── SpeechRecognitionService.cs  # Azure Speech統合
│   └── SummarizationService.cs      # Microsoft Foundry統合
├── wwwroot/
│   └── js/
│       └── audioRecorder.js    # ブラウザ音声キャプチャ
├── appsettings.json            # 設定ファイルのテンプレート
└── Program.cs                  # アプリケーションエントリポイント
```

## Azure App Serviceへのデプロイ

再現可能なインフラ構成は [infra/main.bicep](./infra/main.bicep)、環境固有の値は [infra/main.parameters.json](./infra/main.parameters.json) にあります。

### 新環境の構成

公開URL: **https://app-20261020-tts0.azurewebsites.net/**

| 項目 | 設定 |
|------|------|
| リソースグループ | `rg-20261020-tts0` |
| リージョン | `swedencentral` |
| Webアプリ | `app-20261020-tts0` |
| App Service Plan | 既存の `rg-shared/plan-shared-swd`（Linux / P1v4、変更しない） |
| Speech | 新規の `speech-20261020-tts0`（S0、APIキー認証は無効） |
| Foundry | 既存の `foundry-shared-swd` / `proj-tts0` |
| 要約エージェント | 本アプリ専用の `agent-20261020-tts0` |
| 要約モデル | 既存デプロイの `gpt-4o`（`2024-11-20`） |
| アクセス保護 | 利用者の選択により認証なしで公開。デモ用の架空データのみ使用すること |

インフラはAzure CLIでサブスクリプションスコープにデプロイします。共有プラン・Foundryプロジェクト自体は既存参照とし、Foundry側にはアプリのID用ロール割り当てだけを追加します。

```powershell
az deployment sub what-if --location swedencentral --template-file .\infra\main.bicep --parameters '@infra\main.parameters.json'
az deployment sub create --name speech-20261020-tts0 --location swedencentral --template-file .\infra\main.bicep --parameters '@infra\main.parameters.json'
```

実行前に `az account show` で対象サブスクリプションを確認してください。要約エージェントは既存モデル `gpt-4o` と [agent-instructions.md](./agent-instructions.md) を使って作成し、既存エージェントは上書きしません。

プロジェクトのエンドポイントは `https://foundry-shared-swd.services.ai.azure.com/api/projects/proj-tts0` です。アカウントのURLだけではなく、`proj-tts0` まで含むURLを設定してください。

アプリはLinux向けに発行してZIPデプロイします。発行先には秘密情報を含む環境別設定やインフラ定義を含めず、要約指示書を含めます。Linux向け発行時にはMSBuildの `ZipDirectory` タスクで `deploy.zip` も生成します。Windows PowerShellの `Compress-Archive` はZIP内の区切りをバックスラッシュにしてLinuxで静的ファイルが見つからなくなるため、使用しないでください。

```powershell
dotnet publish .\20251204-speech2text.csproj --configuration Release --runtime linux-x64 --self-contained false --output .\publish
az webapp deploy --resource-group rg-20261020-tts0 --name app-20261020-tts0 --src-path .\deploy.zip --type zip --async true --track-status false --restart false
az webapp config set --resource-group rg-20261020-tts0 --name app-20261020-tts0 --linux-fx-version 'DOTNETCORE|10.0'
az webapp restart --resource-group rg-20261020-tts0 --name app-20261020-tts0
```

デプロイ後は `/health` のHTTP 200だけでなく、ブラウザで録音開始 → 文字起こし → 停止 → 話者分離 → 要約生成まで確認してください。この新環境では架空の日本語合成音声と速記メモで一連の処理を確認済みです。

App ServiceはHTTPS限定、WebSocket・ARR affinity・Always Onを有効にし、`/health` をヘルスチェックに使用します。アプリの公開設定と、Azure依存サービスへのマネージドID認証は別です。認証なしでもSpeechやFoundryのキーをブラウザに公開することはありません。

アプリ・テスト・App Serviceのランタイムは **.NET 10 LTS** に合わせています。サポート期限は **2028-11-14** です。既存環境の更新では、ZIPの反映に加えて `linuxFxVersion` を `DOTNETCORE|10.0` に切り替えてから再起動してください。共有のApp Service PlanやFoundryリソースを作り直す必要はありません。

### Managed Identityの設定

本番環境ではManaged Identityを使用して認証します：

1. App ServiceでSystem-assigned Managed Identityを有効化
2. 以下のロールを割り当て：
   - **Foundry User** (対象のMicrosoft Foundryプロジェクトに対して。旧名称 Azure AI User)
   - **Cognitive Services Speech User** (対象のSpeech Serviceに対して)

## セキュリティとプライバシー

### 開発環境
- APIキーは環境変数または安全なシークレット管理サービスに保存してください
- `appsettings.Development.json`、`appsettings.Production.json`をGitにコミットしないでください（.gitignoreで除外済み）
- HTTPS接続を使用してください

### 本番環境
- **本番環境では適切な認証・認可を実装してください**
- Managed Identityを使用してAPIキーをコード内に含めないようにしてください
- **実運用には適切な法的審査とコンプライアンス対応が必要です**
- 個人情報を扱う場合は、適用される法規制（GDPR、HIPAA、個人情報保護法など）への準拠を確認してください

### データ保護
- 音声データはサーバー側で一時的に保存されます
- 再実行機能のため、音声ファイルはセッション中保持されます
- ログに個人情報が含まれないように注意してください
- 本番環境では適切なデータ保持ポリシーを実装してください

## 免責事項

このアプリケーションはデモンストレーション目的のみです：
- 音声認識と話者分離の精度は保証されません
- AI要約の内容の正確性は保証されません
- このシステムの使用によるいかなる損害についても責任を負いません
- **実在の個人情報や機密情報は使用しないでください**

## ライセンス

このプロジェクトはデモンストレーション目的で作成されています。

## トラブルシューティング

### マイクアクセスエラー
- ブラウザのマイク許可設定を確認してください
- HTTPSで接続していることを確認してください

### 音声認識が動作しない
- Azure Speech Serviceのリージョンが正しいか確認してください
- エンドポイントがカスタムドメインであり、設定したリソースIDと一致しているか確認してください
- 実行IDに **Cognitive Services Speech User** ロールが付与され、権限が反映されているか確認してください
- ブラウザコンソールでエラーを確認してください

### 話者分離が実行されない
- 停止ボタンをクリックした後、処理に時間がかかる場合があります（通常10-30秒程度）
- 話者分離結果の「🔄 再実行」ボタンをクリックして再試行してください
- ブラウザコンソールでエラーメッセージを確認してください
- Fast Transcription APIがリージョンでサポートされているか確認してください（Sweden Centralで確認済み）

## 参考資料

- [リアルタイム音声認識](https://learn.microsoft.com/ja-jp/azure/ai-services/speech-service/how-to-recognize-speech?pivots=programming-language-csharp)
- [話者分離](https://learn.microsoft.com/ja-jp/azure/ai-services/speech-service/fast-transcription-create?tabs=diarization-on)
- [Microsoft Foundry](https://learn.microsoft.com/ja-jp/azure/ai-foundry/agents/overview?view=foundry)
