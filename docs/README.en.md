<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | English | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

A Windows lossless music player built with WinUI 3 and .NET 8 for local libraries and streaming playback, with real-time DSP, audio editing, encrypted format conversion, and desktop pet characters.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## What Changed (v1.36.01.0002.1215 · 2026-12-15)

- Updated transparent-background GIF animations for several desktop pet characters: Cyrene groove (`furina_pet_groove_v5.gif`), Columbina click (`furina_pet_click_v3.gif`), and all three states for Hyacine (`v6`), standardized at 360x320, 16 frames, 200 ms per frame.
- Updated the About section version stamp and added localized README introductions for all 8 supported UI languages.

### Previous Highlights (v1.34 - v1.35)

- Expanded the desktop pet roster to 6 characters (Furina Dynamic, Furina Classic, Columbina, Firefly, Cyrene, and Hyacine), added lyric bubble font/color/gradient controls, and unified the 3-state preview and custom GIF verification panel.
- Switched the Settings page to single-category sidebar navigation so selecting a category displays only its card, with consistent margins, padding, and glass borders across all 8 sections.
- Completed 8-language localization across the app, added concurrent multi-instance VST3 plugin hosting, fixed streaming search history persistence, and eliminated UI stalls during large batch conversions.

---

## Desktop Pet Roster

The desktop pet sits on your screen corner, switching between `Idle` when paused and `Groove` during playback, and plays a `Click` reaction when clicked.

<div align="center">

| Furina (Dynamic) | Furina (Classic) | Columbina | Firefly | Cyrene | Hyacine |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="120" alt="Furina Dynamic" /> | <img src="media/pet_furina_classic.gif" width="120" alt="Furina Classic" /> | <img src="media/pet_columbina.gif" width="120" alt="Columbina" /> | <img src="media/pet_firefly.gif" width="120" alt="Firefly" /> | <img src="media/pet_cyrene.gif" width="120" alt="Cyrene" /> | <img src="media/pet_hyacine.gif" width="120" alt="Hyacine" /> |

<br/>

| Paused / Idle (`Idle`) | Playing / Groove (`Groove`) | Interaction (`Click`) |
| :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="150" alt="Idle" /> | <img src="media/furina_pet_groove.gif" width="150" alt="Groove" /> | <img src="media/furina_pet_click.gif" width="150" alt="Click" /> |

</div>

---

## Screenshots

<div align="center">

| Desktop Pet & State Verification | Paginated Settings (System & Window) |
| :---: | :---: |
| <img src="media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="media/screen_settings_system.png" width="460" alt="System Settings" /> |
| Library Home & Listening Heatmap | Now Playing & Presentation Lyric Themes |
| <img src="media/screen_home.png" width="460" alt="Home View" /> | <img src="media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |
| DSP Rack & OPRA Calibration | Pure-Tone Hearing Test & EQ Compensation |
| <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |

</div>

---

## Features Overview

| Area | Details |
| :--- | :--- |
| Playback Engine | Built on LibVLC and NAudio (WASAPI shared/exclusive and ASIO) for FLAC, APE, WAV, DSD, ALAC, AAC, MP3, and OGG, with playback position memory, gapless transitions, and output diagnostics. |
| DSP & Effects | 10-band parametric EQ, Mix Assistant V2, OPRA headphone calibration (700+ vendors / 6,000+ models), spatial soundstage studio, 32 real-time effects, limiter, multi-stage resampler, PCM-to-DSD, and concurrent multi-instance VST3 hosting. |
| Audio Editor & Analysis | Waveform trimming, fades, loudness normalization, 8192-point FFT spectrum and phase metering, and WSOLA real-time speed/pitch preview. |
| Toolbox | Decrypts NCM, MGG, and KGM files, runs batch lossless transcoding via FFmpeg, edits batch metadata tags, and includes a pure-tone hearing test linked to EQ compensation. |
| Library & Desktop Pet | SQLite / EF Core local library, custom playlist ordering, multi-threaded metadata lookup, live wallpaper support, fullscreen lyric themes, and 6 desktop pet characters with custom font and bubble styling. |

---

## Download & Run

1. Download `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip` from [Releases](https://github.com/XeonStudio/FurinaPlayer/releases).
2. Extract the archive and run `FurinaPlayer.exe` (self-contained .NET 8 runtime and LibVLC dependencies are included).
3. Requirements: Windows 10 1809 (Build 17763) or Windows 11, 64-bit (x64).

### Build from Source

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
