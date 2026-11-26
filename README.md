# 最高到達点（スクリプト）

3本の線路を左右に移動して、向かってくる電車をよけ続けるエンドレスのカジュアルアクションゲーム「最高到達点」のC#スクリプトです。

- プレイ（Web版）: https://sawae-m.itch.io/highestpoint
- Unity 6000.3.10f1

このリポジトリには **スクリプトだけ** が入っています。3Dモデル・フォント・音などの素材や、シーン・プレハブは入っていないため、このままでは動かせません。

## スクリプト

| ファイル | 役割 |
| --- | --- |
| GameFlow.cs | UniTaskでゲーム全体の進行（タイトル → プレイ → リザルト）を管理 |
| GameManager.cs | 速度・進んだ距離・プレイ状態の管理 |
| PlayerController.cs | レーン移動の操作（画面の左右タップ／キーボード）と爆弾 |
| TrainSpawner.cs / TrainMover.cs | 電車の生成と移動 |
| BackgroundSpawner.cs | 背景をつないで流す |
| UIManager.cs | タイトル・HUD・リザルト画面の表示 |
| RankingManager.cs / RankingView.cs | Unity Gaming Services Leaderboards を使った世界ランキング |
| BGMPlayer.cs / MuteButton.cs | BGMの再生とミュート |

## 使っているもの

- [UniTask](https://github.com/Cysharp/UniTask)
- Unity Gaming Services（Authentication / Leaderboards）
- Input System
