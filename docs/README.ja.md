<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | 日本語 | [한국어](README.ko.md)

WinUI 3 と .NET 8 で構築された Windows 向けロスレス音楽プレーヤーです。14 段構成のリアルタイム DSP パイプライン、Insight Pro スタイルの音声解析・ラウドネス計測、マルチインスタンス VST3 ホスト、波形編集、暗号化フォーマット変換、純音聴力補正を備えています。

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.37.04.0012.1223-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## オーディオ計測・解析アルゴリズム

- **Insight Pro アナライザー (`InsightProAnalyzer`)**：8192 点 Blackman-Harris 窓 FFT による 128 バンド対数スペクトラム（ピークホールド付き）と 64x64 3D スペクトログラムを描画します。また ITU-R BS.1770-4 の 2 段 K 重み付けフィルタにより Momentary (400 ms)、Short-Term (3 s)、2 重ゲート Integrated LUFS、EBU Tech 3342 LRA（240 点履歴）を算出し、4 倍ポリフェーズオーバーサンプリング True Peak (dBTP) と Polar / Lissajous 位相ベクトルを表示します。
- **ReplayGain スキャナ (`ReplayGainScannerService`)**：400 ms 窓・75% オーバーラップ（100 ms ホップ）で BS.1770-4 積算ラウドネスを計算し、-18 LUFS を基準にゲインを算出します。
- **Audition DAW 波形・STFT ビュー**：高密度ステレオエンベロープと 768x80 STFT スペクトログラムを描画し、ストリーミングキャッシュ (`StreamAudioCache`) からの直接解析にも対応します。

## リアルタイム DSP 処理アルゴリズム

WASAPI（共有/排他）および ASIO 上で動作する `FurinaPlayerDspChain` は 14 段のモジュールで構成されます：
- **2 段パラメトリック EQ と OPRA 600 ヘッドホン補正**：10 バンド RBJ バイクワッド EQ と独立したヘッドホン補正段（714 メーカー / 6,230 機種 / 12,594 AutoEQ カーブ）を搭載し、Mix Assistant V2 がクリップ防止マージンを保ったまま補正カーブを生成します。
- **ポリフェーズ Sinc / 最小位相リサンプラー (`FurinaPlayerPcmResampler`)**：最大 384 kHz までの同族アップサンプリング、Kaiser / Gaussian / Blackman-Harris / Hann / Steep / FFT ケプストラム最小位相 FIR フィルタ、AVX2/`Vector<float>` SIMD 高速化、TPDF および 5 次・9 次ノイズシェイピングディザを実装しています。
- **Δ-Σ PCM-to-DSD 変調器 (`FurinaPlayerSdmModulator`)**：3/5/7 次ノイズシェイピング（1 kHz 帯域内抑圧 -216.9 dB）、DSD64 - DSD512 および `0x05`/`0xFA` DoP パススルーに対応します。
- **位相同期 WSOLA 速度・ピッチ変換 (`FurinaRadiusTimePitchProcessor`)**：ステレオ連動 NCC 波形整列、50% 正規化 Hann 窓重畳、4 点 Catmull-Rom 補間により 0.50x - 2.00x 速度変更と ±12 半音シフトを行います。
- **ネイティブマルチインスタンス VST3 ホストと聴力テスト**：COM 経由で複数の `.vst3` プラグインを同時連結し、-10 dBFS 上限の純音聴力テスト（EQ 補正連動）と 6 段階オーディオ出力診断・修復アシスタントを提供します。

## 機能スクリーンショット

<div align="center">

| Insight Pro アナライザー | 14 段リアルタイム DSP と 10 バンド EQ |
| :---: | :---: |
| <img src="media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Audition DAW 波形・STFT 解析 | 純音聴力テストと EQ 補正連動 |
| <img src="media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| 暗号化音声変換ツールボックス | 6 段階オーディオ出力診断・修復 |
| <img src="media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

## デスクトップペット・ダウンロードとビルド

画面隅に常駐する軽量デスクトップペット（透過 360x320 の 6 キャラクター、歌詞フォント・バブル設定対応）と 8 言語ローカライズも備えています。

1. [Releases](https://github.com/XeonStudio/FurinaPlayer/releases) から `FurinaPlayer-v1.37.04.0012.1223-win-x64.zip` をダウンロードし、解凍して `FurinaPlayer.exe` を起動します（.NET 8 ランタイムと LibVLC 同梱）。
2. 動作要件：Windows 10 1809（Build 17763）または Windows 11、64 ビット（x64）。

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
