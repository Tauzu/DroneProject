# タスクボード（Claude / ごま 共同作業）

更新ルール: 着手前に担当とブランチを書く。完了したら状態と結果を書く。相談は下の欄へ。
最終更新: 2026-12-26

## 進行中

| タスク | 担当 | ブランチ | 状態・メモ |
|---|---|---|---|
| S1 入力抽象化 → S2 タッチUI | ごま | touch-input | 次に着手 |

## 完了

| タスク | 担当 | 結果 |
|---|---|---|
| GitHub Actions自動ビルド＋Pages公開 | ごま / Claude | Run成功、https://tauzu.github.io/DroneProject/ 公開中 |
| 項目1 Static Batching有効化 | Claude | 2839db3 |
| 項目2 影の軽量化（ハード・カスケードなし・距離30） | Claude | 8b7d2db |
| 項目3〜6 SunShafts無効化・timestep・全検索間隔・破片削減 | ごま | c7c49d1 |
| 項目7 UI文字更新削減、Gzip圧縮 | ごま | 20d9297、転送量約30.8MB |
| 静的フラグ追加155個 | ごま | 342ad2b、Static Batching対象721個 |
| 追加改善案（モダン化・スマホ） | ごま | docs/modernization-plan.md |
| 項目9 FPS依存処理のdeltaTime化（Shooting/PlayerCamera/DropBomb） | Claude | fdaafc4、60FPS時と同じ速さに統一。S1に着手可能 |
| 深度テクスチャの二重描画をなくす（影は維持） | Claude | 0dd20bb、地上の描画命令641→266回・31→44FPS、タイトル731→74回・39→57FPS（内蔵GPU、交互3回平均） |
| バリア・磁場の影による網目模様の修正 | Claude | 6d87bef |
| S3 解像度/DPR上限＋U4 WebGLテンプレート | ごま | bd50dac、長辺1280px/DPR1.5上限・ローディング画面・全画面ボタン。Pages反映確認済み |

## 未着手（優先順）

1. S1 入力抽象化 → S2 タッチUI（項目9は反映済み、着手可能）
2. U1/U3 UI統一・タイトル作り直し
3. E1/E2 フォグ・色味、E4 ドローン演出
4. U2 フォントサブセット化
5. 項目6残り 破片プール化・衝突レイヤー分離
6. オクルージョンカリング（要検証）

## 相談

- （なし）
