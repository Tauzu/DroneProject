# GitHub Actions で WebGL 自動ビルドする手順

`master` への push（Assets / Packages / ProjectSettings の変更時）と、手動実行（Actions タブ → WebGL Build → Run workflow）で、Unity 2020.3.14f1 の WebGL ビルドが走り、`Drothy-WebGL.zip`（index.html がルートにある、itch.io にそのまま上げられる形。unityroom 向けは5を参照）が Artifacts に出ます。

初回だけ、Unity ライセンスを GitHub Secrets に登録する必要があります。未登録の間はワークフローが自動でスキップされます。

## 1. Unity Personal ライセンスファイル（.ulf）を用意する

1. 自分の PC で Unity Hub を開き、Unity アカウントでログインする
2. Preferences（歯車）→ Licenses → Add → **Get a free personal license** を選ぶ
   - Hub にライセンスが表示されていても、.ulf ファイルが作られていないことがあります。必ず Add の手順を踏んでください
3. .ulf ファイルを開く（テキストエディタで開けます）
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`

## 2. GitHub Secrets に3つ登録する

リポジトリの Settings → Secrets and variables → Actions → New repository secret で、以下を1つずつ登録します。

| Secret 名 | 値 |
|---|---|
| `UNITY_LICENSE` | .ulf ファイルの中身すべて |
| `UNITY_EMAIL` | Unity アカウントのメールアドレス |
| `UNITY_PASSWORD` | Unity アカウントのパスワード |

注意: パスワードに特殊文字が含まれるとアクティベーションに失敗する事例が報告されています。その場合は英数字のみのパスワードへの変更を検討してください。

## 3. ビルドを実行する

Actions タブ → WebGL Build → Run workflow。初回は Library キャッシュがないため時間がかかります（目安20〜40分）。成功すると Artifacts に `Drothy-WebGL` が出ます。

以降は master に push するたびに自動でビルドされます。

## 4. ブラウザで動作確認する

master のビルドが成功すると、GitHub Pages に自動で公開されます（常に最新版に置き換わります）。

https://tauzu.github.io/DroneProject/

URL を知っていれば誰でも開けます。過去のビルドを試したいときは、Artifacts の zip を使ってください。

参考: https://game.ci/docs/github/builder/ / https://game.ci/docs/github/activation/

## 5. unityroom 向けに作る

unityroom は Build フォルダの4ファイルだけを受け付けるため、専用の設定で作ります（ファイル名の固定、Gzip、BGMを本体に内蔵）。Pages には公開されません。

1. Actions タブ → WebGL Build → Run workflow で「unityroom向けに作る」にチェックを入れて実行する
   - コマンドなら `gh workflow run webgl-build.yml --ref master -f unityroom=true`
2. 成果物 `Drothy-unityroom` を展開し、4ファイルを unityroom にアップロードする（`.gz` は展開しない）

## 6. Windows版（ふりーむ！向け）を作る

1. Actions タブ → WebGL Build → Run workflow で「ふりーむ！向けのWindows版を作る」にチェックを入れて実行する
   - コマンドなら `gh workflow run webgl-build.yml --ref master -f windows=true`
2. 成果物 `Drothy-Windows` に `Drothy-Windows.zip` が入っている。`Drothy.exe` と `readme.txt` がzipの直下にある

`readme.txt` の中身は `docs/windows-readme-draft.md` の `---` より下です。文面を直すときはそこを編集してください。
