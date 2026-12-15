<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | 日本語 | [한국어](README.ko.md)

WinUI 3 と .NET 8 で構築された Windows 向けのローカル・ストリーミング対応ロスレス音楽プレーヤーです。リアルタイム DSP、オーディオ編集、暗号化音声の変換、デスクトップペット機能を備えています。

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## 更新内容（v1.36.01.0002.1215 · 2026-12-15）

- デスクトップペットの一部キャラクターについて透過 GIF アニメーションを更新しました。キュレネのリズム（`furina_pet_groove_v5.gif`）、コロンビーナのクリック反応（`furina_pet_click_v3.gif`）、ヒアンシーの待機・リズム・クリック 3 状態（`v6`）を 360x320、16 フレーム、200 ms/フレームで統一しています。
- 設定画面のバージョン情報表示を更新し、8 言語分のリポジトリ紹介ドキュメントを追加しました。

### これまでの主な更新（v1.34 - v1.35）

- デスクトップペットを 6 キャラクター（フリーナ・躍動版、フリーナ・クラシック版、コロンビーナ、ホタル、キュレネ、ヒアンシー）に拡張し、歌詞フォント・透明度・グラデーション設定および 3 状態プレビューを刷新しました。
- 設定画面のサイドバーを選択項目のみの単一カード表示に切り替え、8 つすべての設定カードの枠線、余白、横幅を統一しました。
- 8 言語の UI ローカライズ補完、複数 VST3 プラグインの同時動作対応、ストリーミング検索履歴のクリア保持修正、大量ファイル変換時の UI フリーズ解消を行いました。

---

## デスクトップペット一覧

<div align="center">

| フリーナ（躍動版） | フリーナ（クラシック版） | コロンビーナ | ホタル | キュレネ | ヒアンシー |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="120" alt="フリーナ躍動版" /> | <img src="media/pet_furina_classic.gif" width="120" alt="フリーナクラシック版" /> | <img src="media/pet_columbina.gif" width="120" alt="コロンビーナ" /> | <img src="media/pet_firefly.gif" width="120" alt="ホタル" /> | <img src="media/pet_cyrene.gif" width="120" alt="キュレネ" /> | <img src="media/pet_hyacine.gif" width="120" alt="ヒアンシー" /> |

</div>

---

## スクリーンショット

<div align="center">

| デスクトップペット設定 | カテゴリ別設定画面 |
| :---: | :---: |
| <img src="media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="media/screen_settings_system.png" width="460" alt="System Settings" /> |
| ホームと再生ヒートマップ | 再生画面とプレゼン風歌詞テーマ |
| <img src="media/screen_home.png" width="460" alt="Home View" /> | <img src="media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |

</div>

---

## ダウンロードとビルド

1. [Releases](https://github.com/XeonStudio/FurinaPlayer/releases) から `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip` をダウンロードします。
2. 解凍後、そのまま `FurinaPlayer.exe` を起動できます（.NET 8 自己完結ランタイムと LibVLC が同梱されています）。
3. 動作要件：Windows 10 1809（Build 17763）または Windows 11、64 ビット（x64）。

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
