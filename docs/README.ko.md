<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | 한국어

WinUI 3와 .NET 8 기반으로 제작된 Windows 로컬 및 스트리밍 무손실 음악 플레이어입니다. 실시간 DSP 처리, 오디오 편집, 암호화 포맷 변환 및 데스크톱 펫 기능을 제공합니다.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## 업데이트 내역 (v1.36.01.0002.1215 · 2026-12-15)

- 일부 데스크톱 펫 캐릭터의 투명 배경 GIF 애니메이션을 교체했습니다. 키레네 리듬(`furina_pet_groove_v5.gif`), 콜롬비나 클릭(`furina_pet_click_v3.gif`), 히아신 대기/리듬/클릭 3종(`v6`)을 360x320, 16프레임, 200 ms/프레임 규격으로 통일했습니다.
- 설정의 정보 페이지 버전 표기를 갱신하고 8개 언어별 저장소 안내 문서를 추가했습니다.

### 이전 주요 변경 사항 (v1.34 - v1.35)

- 데스크톱 펫을 6종 캐릭터(푸리나 생동감 버전, 푸리나 클래식 버전, 콜롬비나, 반디, 키레네, 히아신)로 확장하고 가사 글꼴, 투명도, 그라데이션 및 3상태 미리보기 UI를 개편했습니다.
- 설정 화면 좌측 사이드바를 선택한 항목만 표시하는 단일 카드 보기로 전환하고, 8개 설정 카드의 여백과 너비를 통일했습니다.
- 8개 언어 현지화 보완, 다중 VST3 플러그인 동시 구동 지원, 스트리밍 검색 기록 삭제 유지 수정 및 대량 포맷 변환 시 UI 멈춤 현상을 개선했습니다.

---

## 데스크톱 펫 캐릭터

<div align="center">

| 푸리나 (생동감) | 푸리나 (클래식) | 콜롬비나 | 반디 | 키레네 | 히아신 |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="120" alt="푸리나 생동감" /> | <img src="media/pet_furina_classic.gif" width="120" alt="푸리나 클래식" /> | <img src="media/pet_columbina.gif" width="120" alt="콜롬비나" /> | <img src="media/pet_firefly.gif" width="120" alt="반디" /> | <img src="media/pet_cyrene.gif" width="120" alt="키레네" /> | <img src="media/pet_hyacine.gif" width="120" alt="히아신" /> |

</div>

---

## 화면 미리보기

<div align="center">

| 데스크톱 펫 설정 | 카테고리별 설정 화면 |
| :---: | :---: |
| <img src="media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="media/screen_settings_system.png" width="460" alt="System Settings" /> |
| 홈 및 감상 히트맵 | 재생 화면 및 프레젠테이션 가사 |
| <img src="media/screen_home.png" width="460" alt="Home View" /> | <img src="media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |

</div>

---

## 다운로드 및 빌드

1. [Releases](https://github.com/XeonStudio/FurinaPlayer/releases)에서 `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip`을 다운로드합니다.
2. 압축을 푼 뒤 `FurinaPlayer.exe`를 바로 실행할 수 있습니다(.NET 8 자체 포함 런타임 및 LibVLC 포함).
3. 시스템 요구 사항: Windows 10 1809(Build 17763) 또는 Windows 11, 64비트(x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
