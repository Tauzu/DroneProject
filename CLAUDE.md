# DroneProject 作業ルール

Unity 2020.3.14f1 製ドローンシミュレーター「Drothy」。WebGL版をブラウザ公開中（https://tauzu.github.io/DroneProject/）。

## 最優先事項

**ブラウザ動作の軽量化が最優先。** UI・エフェクトのモダン化とスマホ対応は、負荷を増やさない範囲で進める。全画面ポストエフェクトは増やさない。

**PC版が主、スマホ対応は従。** スマホ対応のせいでPC版の画質・操作・表示が損なわれることはあってはならない（井田さん指示、2026-12-26）。解像度上限やUI変更はタッチ端末にだけ効く形にし、PCでは従来通りかそれ以上を保つ。

## 共同作業の進め方（Claude / ごま 共通）

このリポジトリは、井田さんのPCのClaudeと、Muse（ごま）が同時に作業しています。衝突を避けるため:

1. 作業前に必ず `git pull` し、[docs/coordination.md](docs/coordination.md) のタスクボードを確認する。
2. 着手するタスクはボードに担当者名とブランチ名を書いて宣言する。他者が担当中のファイルには触らない。
3. 変更は小さく分け、1項目ごとにコミットする。コミットメッセージは `perf:` / `feat:` / `docs:` / `ci:` で始める。
4. masterへpushするとGitHub ActionsでWebGLビルドとPages公開が自動実行される。push後はActionsの成功を確認する。
5. 完了したらボードの状態を更新し、結果（FPS・サイズ等の実測があれば）を短く書く。
6. 方針判断が要るものはボードの「相談」欄に書き、井田さんの判断を待つ。

## 参照ドキュメント

- @docs/webgl-performance.md — 軽量化の方針と実施状況
- @docs/modernization-plan.md — UI・エフェクトのモダン化とスマホ対応の改善案
- @docs/coordination.md — タスクボード（担当・進捗・相談）
- @docs/ci-setup.md — GitHub Actions自動ビルドのセットアップ

## 注意

- シーンは `Assets/MyAsset/Scenes/town.unity` 1つ。シーンYAMLの手編集は、対象を機械的に特定できる場合のみ行い、ビルド成功で検証する。
- Unityバージョンは当面2020.3.14f1のまま。アップグレードは別途検証してから。
- Secrets（Unityライセンス等）はリポジトリに書かない。
