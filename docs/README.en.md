<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | English | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

A Windows lossless music player built with WinUI 3 and .NET 8 for local libraries and streaming playback, combining a 14-stage real-time DSP chain, Insight Pro style metering and spectral analysis, concurrent multi-instance VST3 plugin hosting, offline waveform editing, encrypted audio decryption, and pure-tone hearing compensation.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.37.04.0012.1223-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## Audio Metering & Analysis Algorithms

FurinaPlayer includes two dedicated metering and visualization pipelines that run on real-time playback PCM buffers as well as offline editor selections:

- **Insight Pro Analyzer (`InsightProAnalyzer`)**
  - **8192-Point Blackman-Harris FFT & 3D Spectrogram**: Computes 20 Hz - 20 kHz spectral energy mapped to 128 logarithmic bands with peak-hold alongside 64x64 3D spectrogram slices.
  - **ITU-R BS.1770-4 Dual-Gated Loudness & LRA**: Applies two-stage K-weighting filters to measure Momentary (400 ms), Short-Term (3 s), and dual-gated Integrated loudness (-70 LKFS absolute gate + -10 LU relative gate) plus EBU Tech 3342 LRA with a 240-point history graph against Streaming (-14), Apple (-16), EBU R128 (-23), ATSC A/85 (-24), and CD (-9) targets.
  - **4x Polyphase Oversampled True Peak (dBTP)**: Detects inter-sample peaks prior to DAC reconstruction.
  - **Stereo Field & Phase Vectorscope**: Computes stereo correlation, phase difference angle, channel balance, and up to 512 / 2048-point Polar and Lissajous vector plots.
- **ReplayGain Loudness Scanner (`ReplayGainScannerService`)**
  - Uses BS.1770-4 K-weighting with 400 ms windows at 75% overlap (100 ms hop) to compute integrated LUFS, true peak, and suggested replay gain targeting -18 LUFS.
- **Audition DAW Dual-Track Waveform & STFT Spectrogram**
  - Renders high-density stereo waveform envelopes and 768x80 STFT spectrograms for both local tracks and buffered online streams (`StreamAudioCache`).

---

## Real-Time DSP Processing Pipeline

Running over LibVLC and NAudio (WASAPI shared/exclusive and ASIO), `FurinaPlayerDspChain` chains 14 modular processors:

- **Dual-Stage Parametric EQ & OPRA 600 Calibration (`FurinaPlayerEqProcessor`, `OpraDatabaseService`)**: 10-band RBJ biquad parametric EQ paired with an independent headphone calibration stage backed by 714 vendors, 6,230 headphone models, and 12,594 AutoEQ profiles. Mix Assistant V2 generates target-matched curves with anti-clipping headroom bounds.
- **Polyphase Sinc / Minimum-Phase SRC & Noise Shaping (`FurinaPlayerPcmResampler`)**: Supports family-locked upsampling up to 384 kHz (44.1k -> 176.4k -> 352.8k; 48k -> 192k -> 384k) with Kaiser, Gaussian Long/Short, Blackman-Harris, Hann, Steep, and FFT-cepstral minimum-phase FIR filters, AVX2/`Vector<float>` SIMD acceleration, and TPDF / 5th-order / 9th-order psychoacoustic noise-shaped dithering.
- **Delta-Sigma PCM-to-DSD Modulator & DoP (`FurinaPlayerSdmModulator`)**: 3rd/5th/7th-order real-time noise shaping (-216.9 dB in-band NTF suppression at 1 kHz) supporting DSD64 - DSD512 and `0x05` / `0xFA` DoP framing.
- **Phase-Coherent WSOLA Time & Pitch (`FurinaRadiusTimePitchProcessor`)**: Combines stereo-linked normalized cross-correlation (NCC) alignment, 50% normalized Hann overlap-add, and 4-point Catmull-Rom cubic interpolation across 0.50x - 2.00x speed and +/-12 semitones.
- **Concurrent Multi-Instance VST3 Host (`Vst3NativeHost`, `Vst3Manager`)**: Hosts multiple real `.vst3` plugins simultaneously via native COM (`IComponent`, `IAudioProcessor`, `IEditController`, `IConnectionPoint`) with state persistence.
- **Spatial Studio, Pure-Tone Audiometry & Diagnostics**: Includes BS2B/ITD crossfeed and channel matrix tools, true-peak safety limiting, a -10 dBFS safety-capped pure-tone hearing test linked to 10-band EQ compensation (`HearingTestService`), and a 6-stage audio output diagnostic and repair assistant.

---

## Live Feature Screenshots

<div align="center">

| Insight Pro Analyzer (Spectrum / LUFS / Sound Field / 3D) | 14-Stage DSP & 10-Band Parametric EQ |
| :---: | :---: |
| <img src="media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Audition DAW Waveform & STFT View | Pure-Tone Hearing Test & EQ Compensation |
| <img src="media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| Encrypted Audio Decryption & Batch Converter | 6-Stage Audio Output Check & Repair |
| <img src="media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

---

## Desktop Pet & Download

FurinaPlayer also includes a lightweight corner desktop pet (`Idle`, `Groove`, `Click`) with 6 transparent 360x320 character presets (Furina Dynamic/Classic, Columbina, Firefly, Cyrene, Hyacine), custom GIF validation, and lyric bubble font styling, alongside full 8-language localization.

1. Download `FurinaPlayer-v1.37.04.0012.1223-win-x64.zip` from [Releases](https://github.com/XeonStudio/FurinaPlayer/releases).
2. Extract the archive and run `FurinaPlayer.exe` (self-contained .NET 8 runtime and LibVLC are included).
3. Requirements: Windows 10 1809 (Build 17763) or Windows 11, 64-bit (x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
