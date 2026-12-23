<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | 繁體中文 | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

基於 WinUI 3 與 .NET 8 開發的 Windows 本機及串流無損音樂播放器，整合 14 級即時 DSP 處理管線、Insight Pro 等級音訊監測分析、多實例並發 VST3 外掛宿主、離線波形編輯、加密格式解密轉檔與純音聽力補償。

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.37.04.0012.1223-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## 音訊監測與分析演算法

- **Insight Pro 監測分析器（`InsightProAnalyzer`）**：採用 8192 點 Blackman-Harris 窗 FFT 計算 20 Hz - 20 kHz 頻譜（128 頻段對數映射與峰值保持）及 64x64 3D 語譜圖切片；內建 ITU-R BS.1770-4 雙級 K 加權響度計量（Momentary 400 ms、Short-Term 3 s、雙門限 Integrated LUFS 與 EBU Tech 3342 LRA，含 240 點歷史曲線）、4 倍多相過取樣真峰值（dBTP）以及 Polar / Lissajous 聲場相位分析。
- **ReplayGain 背景掃描（`ReplayGainScannerService`）**：依 BS.1770-4 濾波器以 400 ms 窗長與 75% 重疊統計全曲響度，預設以 -18 LUFS 計算回放增益建議。
- **Audition DAW 雙軌波形與 STFT 檢視**：支援高密度立體聲波形包絡與 768x80 STFT 時頻熱圖，並可透過 `StreamAudioCache` 直接對串流曲目即時分析。

## 核心音訊處理（DSP）演算法

`FurinaPlayerDspChain` 包含 14 級串聯處理器：
- **雙級參數等化器與 OPRA 600 耳機校準**：10 段 RBJ 雙二階（Biquad）參數 EQ 搭配獨立耳機校準級，內建 714 家廠商 / 6,230 款型號 / 12,594 條 AutoEQ 曲線，並由 Mix Assistant V2 依頻譜分布與安全餘量自動產生補償曲線。
- **多相 Sinc / 最小相位重取樣（`FurinaPlayerPcmResampler`）**：最高同族升頻至 384 kHz，支援 Kaiser、Gaussian Long/Short、Blackman-Harris、Hann、Steep 與 FFT 倒譜最小相位 FIR 濾波器，結合 AVX2/`Vector<float>` SIMD 加速與 TPDF / 5 階 / 9 階噪聲整形抖動。
- **Δ-Σ PCM 轉 DSD 調變器（`FurinaPlayerSdmModulator`）**：支援 3/5/7 階即時噪聲整形（1 kHz 頻帶內抑制達 -216.9 dB）、DSD64 - DSD512 與 `0x05` / `0xFA` DoP 封裝直通。
- **相位一致 WSOLA 變速變調（`FurinaRadiusTimePitchProcessor`）**：於 0.50x - 2.00x 變速與 ±12 半音變調間採用立體聲連動 NCC 波形對齊、50% 歸一 Hann 窗疊加與 4 點 Catmull-Rom 三次插值。
- **多實例並發 VST3 宿主與聽力補償**：透過原生 COM 介面同時掛載多個真實 `.vst3` 外掛串聯處理；內建 -10 dBFS 安全限幅純音聽力檢測並可一鍵寫入 10 段 EQ 補償曲線，另有 6 段輸出鏈路排障助手。

## 特色功能實機展示

<div align="center">

| Insight Pro 監測分析（頻譜 / LUFS / 聲場 / 3D 語譜） | 14 級即時 DSP 與 10 段參數等化器 |
| :---: | :---: |
| <img src="media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Audition DAW 雙軌波形與 STFT 時頻圖 | 純音聽力檢測與 EQ 補償連動 |
| <img src="media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| 加密音訊解密與批次無損轉檔工具箱 | 6 段音訊輸出鏈路診斷與修復助手 |
| <img src="media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

## 桌面寵物與下載建置

播放器另附輕量化桌面寵物（內建芙寧娜靈動版、芙寧娜經典版、哥倫比婭、流螢、昔漣、風堇 6 套 360x320 透明底角色與自訂 GIF / 歌詞氣泡字體設定）。

1. 從 [Releases](https://github.com/XeonStudio/FurinaPlayer/releases) 下載 `FurinaPlayer-v1.37.04.0012.1223-win-x64.zip`，解壓後直接執行 `FurinaPlayer.exe`（已包含 .NET 8 執行階段與 LibVLC）。
2. 系統需求：Windows 10 1809（Build 17763）或 Windows 11，64 位元（x64）。

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
