<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | 한국어

WinUI 3와 .NET 8 기반 Windows용 로컬 및 스트리밍 무손실 음악 플레이어입니다. 14단계 실시간 DSP 파이프라인, Insight Pro급 오디오 계측·스펙트럼 분석, 다중 인스턴스 VST3 호스트, 파형 편집, 암호화 포맷 복호화 및 순음 청력 보정을 통합했습니다.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## 오디오 모니터링 및 분석 알고리즘

- **Insight Pro 분석기 (`InsightProAnalyzer`)**: 8192포인트 Blackman-Harris 창 FFT를 128개 로그 대역으로 매핑(피크 홀드 지원)하고 64x64 3D 스펙트로그램을 생성합니다. ITU-R BS.1770-4 K-가중치 필터로 Momentary(400 ms), Short-Term(3 s), 이중 게이트 Integrated LUFS 및 EBU Tech 3342 LRA(240포인트 이력)를 측정하며, 4배 다상 오버샘플링 True Peak(dBTP)와 Polar / Lissajous 위상 벡터스코프를 제공합니다.
- **ReplayGain 스캐너 (`ReplayGainScannerService`)**: 400 ms 창, 75% 중첩(100 ms 간격)의 BS.1770-4 필터로 -18 LUFS 기준 재생 게인을 산출합니다.
- **Audition DAW 파형 및 STFT 뷰**: 고밀도 스테레오 파형 엔벨로프와 768x80 STFT 스펙트로그램을 실시간 및 스트리밍 캐시(`StreamAudioCache`) 데이터에서 직접 렌더링합니다.

## 실시간 DSP 처리 알고리즘

WASAPI(공유/단독) 및 ASIO 출력 위에서 `FurinaPlayerDspChain`이 14개 프로세서를 직렬 구동합니다:
- **이중 스테이지 파라메트릭 EQ & OPRA 600 보정**: 10밴드 RBJ 바이쿼드 EQ와 독립 헤드폰 보정단(714개 브랜드 / 6,230개 모델 / 12,594개 AutoEQ 프로필)을 결합하고 Mix Assistant V2로 클리핑 방지 커브를 생성합니다.
- **다상 Sinc / 최소 위상 리샘플러 (`FurinaPlayerPcmResampler`)**: 최대 384 kHz 동기 업샘플링, Kaiser / Gaussian / Blackman-Harris / Hann / Steep / FFT 켑스트럼 최소 위상 FIR 필터, AVX2/`Vector<float>` SIMD 가속 및 TPDF / 5차·9차 노이즈 셰이핑 디더를 지원합니다.
- **Δ-Σ PCM-to-DSD 변조기 (`FurinaPlayerSdmModulator`)**: 3/5/7차 노이즈 셰이핑(1 kHz 대역 내 -216.9 dB 억제), DSD64 - DSD512 및 `0x05` / `0xFA` DoP 전송을 구현했습니다.
- **위상 정합 WSOLA 속도·음정 변환 (`FurinaRadiusTimePitchProcessor`)**: 스테레오 연동 NCC 파형 정렬, 50% 정규화 Hann 창 중첩 및 4포인트 Catmull-Rom 3차 보간으로 0.50x - 2.00x 배속 및 ±12반음 조절을 처리합니다.
- **네이티브 다중 VST3 호스트 및 청력 보정**: COM 기반 다중 `.vst3` 플러그인 직렬 구동, -10 dBFS 안전 제한 순음 청력 테스트(10밴드 EQ 연동) 및 6단계 출력 경로 진단 도구를 포함합니다.

## 주요 기능 스크린샷

<div align="center">

| Insight Pro 계측 및 스펙트럼 분석 | 14단계 실시간 DSP 및 10밴드 EQ |
| :---: | :---: |
| <img src="media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Audition DAW 파형 및 STFT 분석 | 순음 청력 테스트 및 EQ 보정 연동 |
| <img src="media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| 암호화 음원 복호화 및 일괄 변환 | 6단계 오디오 출력 진단 및 복구 |
| <img src="media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

## 데스크톱 펫, 다운로드 및 빌드

투명 배경 360x320 캐릭터 6종(글꼴 및 가사 말풍선 설정 지원)으로 구성된 경량 데스크톱 펫과 8개 언어 UI를 함께 제공합니다.

1. [Releases](https://github.com/XeonStudio/FurinaPlayer/releases)에서 `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip`을 내려받아 압축을 푼 뒤 `FurinaPlayer.exe`를 실행합니다(.NET 8 런타임 및 LibVLC 포함).
2. 시스템 요구 사항: Windows 10 1809(Build 17763) 또는 Windows 11, 64비트(x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
