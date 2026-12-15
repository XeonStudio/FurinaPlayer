<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | 繁體中文 | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

基於 WinUI 3 與 .NET 8 開發的 Windows 本機及串流無損音樂播放器，整合即時 DSP 處理、音訊編輯、加密格式轉換與多角色桌面寵物。

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## 更新說明（v1.36.01.0002.1215 · 2026-12-15）

- 更新並替換桌面寵物部分角色的透明底動畫素材：重製昔漣律動（`furina_pet_groove_v5.gif`）、哥倫比婭點擊互動（`furina_pet_click_v3.gif`）以及風堇的待機/律動/點擊三態 GIF（`v6`），統一為 360x320、16 幀、200 ms/幀。
- 更新設定頁「關於」版本資訊，並為倉庫補齊 8 種語言的地區化專案說明文件。

### 先前主要版本紀錄（v1.34 - v1.35）

- 桌面寵物擴展至 6 套角色形象（芙寧娜靈動版、芙寧娜經典版、哥倫比婭、流螢、昔漣、風堇），支援歌詞外觀樣式調整（系統與自訂 `.ttf` / `.otf` 字體、透明度、文字與漸層色、目前句高亮）以及三態動畫預覽與自訂 GIF 校驗。
- 將設定頁調整為左側分頁篩選檢視，點選任一側邊欄項目時右側僅顯示對應設定卡片，統一全部 8 個卡片的玻璃邊框、內邊距與顯示寬度。
- 補全 8 種語言介面在地化，取消 VST3 效果器機架的單外掛啟用限制，修復串流搜尋紀錄清空後重啟再現的問題，並改善批次格式轉換時的介面回應。

---

## 桌面寵物與多角色展示

桌面寵物懸浮於螢幕角落，會隨音樂播放狀態在待機（`Idle`）與律動（`Groove`）間切換，點擊角色時播放互動動畫（`Click`）。

<div align="center">

| 芙寧娜 · 靈動版 | 芙寧娜 · 經典版 | 哥倫比婭 | 流螢 | 昔漣 | 風堇 |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="120" alt="芙寧娜靈動版" /> | <img src="media/pet_furina_classic.gif" width="120" alt="芙寧娜經典版" /> | <img src="media/pet_columbina.gif" width="120" alt="哥倫比婭" /> | <img src="media/pet_firefly.gif" width="120" alt="流螢" /> | <img src="media/pet_cyrene.gif" width="120" alt="昔漣" /> | <img src="media/pet_hyacine.gif" width="120" alt="風堇" /> |

<br/>

| 音樂暫停 / 待機 (`Idle`) | 音樂播放律動 (`Groove`) | 桌寵點擊互動 (`Click`) |
| :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="150" alt="Idle" /> | <img src="media/furina_pet_groove.gif" width="150" alt="Groove" /> | <img src="media/furina_pet_click.gif" width="150" alt="Click" /> |

</div>

---

## 介面展示

<div align="center">

| 桌面寵物設定與三態校驗 | 分頁式設定中心（系統與視窗設定） |
| :---: | :---: |
| <img src="media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="media/screen_settings_system.png" width="460" alt="System Settings" /> |
| 曲庫首頁與聽歌熱力圖 | 正在播放與簡報風格歌詞主題 |
| <img src="media/screen_home.png" width="460" alt="Home View" /> | <img src="media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |
| 效果器機架與 OPRA 校準 | 純音聽力檢測與 EQ 補償連動 |
| <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |

</div>

---

## 功能概覽

| 模組 | 說明 |
| :--- | :--- |
| 播放引擎 | 基於 LibVLC 與 NAudio（支援 WASAPI 共用/獨佔與 ASIO），可播放 FLAC、APE、WAV、DSD、ALAC、AAC、MP3、OGG 等格式，支援播放進度記憶、無縫切換與輸出狀態排查。 |
| DSP 與效果器 | 提供 10 段參數等化器、Mix Assistant V2、OPRA 耳機校準（700+ 廠商 / 6,000+ 型號）、空間聲場工作台、32 種即時音效、壓限器、多階重取樣、PCM 轉 DSD 以及多實例並發 VST3 機架。 |
| 音訊編輯與分析 | 支援波形裁剪、淡入淡出與響度標準化，內建 8192 點頻譜與相位分析，以及 WSOLA 即時變速變調試聽。 |
| 工具箱 | 支援 NCM、MGG、KGM 等加密音訊解密與批次無損轉檔，提供批次標籤整理，以及可連動產生 EQ 補償曲線的純音聽力檢測。 |
| 曲庫與桌面寵物 | 基於 SQLite / EF Core 管理本機曲庫與自訂排序收藏，支援多執行緒中繼資料補全、動態桌布、全螢幕歌詞主題以及 6 套可自訂字體與歌詞氣泡樣式的桌面寵物。 |

---

## 下載與執行

1. 從 [Releases](https://github.com/XeonStudio/FurinaPlayer/releases) 下載 `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip`。
2. 解壓縮後直接執行 `FurinaPlayer.exe`（已封裝自包含 .NET 8 執行階段與 LibVLC 相依元件，無需額外安裝環境）。
3. 系統需求：Windows 10 1809（Build 17763）或 Windows 11，64 位元（x64）。

### 從原始碼建置

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
