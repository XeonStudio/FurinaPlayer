<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | Français | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

Lecteur audio lossless pour Windows développé avec WinUI 3 et .NET 8, intégrant une chaîne DSP temps réel à 14 étages, une analyse spectrale et sonore de type Insight Pro, un hôte VST3 multi-instance simultané, un éditeur audio hors ligne et un déchiffreur de formats protégés.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.37.04.0012.1223-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## Algorithmes d'analyse et de mesure audio

- **Analyseur Insight Pro (`InsightProAnalyzer`)** : FFT Blackman-Harris à 8192 points sur 128 bandes logarithmiques avec maintien de crête et spectrogramme 3D 64x64 ; sonie ITU-R BS.1770-4 à pondération K (Momentary 400 ms, Short-Term 3 s, Integrated à double porte et LRA EBU Tech 3342 sur 240 points d'historique) ; crête réelle suréchantillonnée 4x (dBTP) et vectorscope Polar / Lissajous.
- **Scanner ReplayGain (`ReplayGainScannerService`)** : fenêtres BS.1770-4 de 400 ms avec chevauchement de 75 % visant une référence Hi-Fi de -18 LUFS.
- **Vue Audition DAW** : enveloppe stéréo haute densité et spectrogramme STFT 768x80, compatibles avec les flux en cache (`StreamAudioCache`).

## Algorithmes de traitement DSP

`FurinaPlayerDspChain` enchaîne 14 processeurs modulaires sur WASAPI partagé/exclusif et ASIO :
- **EQ paramétrique 10 bandes RBJ et calibration OPRA 600** : 714 fabricants, 6 230 casques et 12 594 profils AutoEQ, complétés par Mix Assistant V2 avec limitation anti-écrêtage.
- **Rééchantillonnage polyphase Sinc / phase minimale (`FurinaPlayerPcmResampler`)** : suréchantillonnage jusqu'à 384 kHz (filtres Kaiser, Gaussian, Blackman-Harris, Hann, Steep et phase minimale cepstrale par FFT) avec accélération SIMD AVX2 et tramage psychoacoustique d'ordre 5 et 9.
- **Modulateur Delta-Sigma PCM vers DSD (`FurinaPlayerSdmModulator`)** : mise en forme du bruit d'ordre 3/5/7 (-216,9 dB à 1 kHz), DSD64 à DSD512 et encapsulation DoP `0x05` / `0xFA`.
- **WSOLA cohérent en phase (`FurinaRadiusTimePitchProcessor`)** : alignement par corrélation croisée normalisée (NCC), fenêtre de Hann à 50 % et interpolation cubique de Catmull-Rom à 4 points (vitesse 0,50x - 2,00x, hauteur +/-12 demi-tons).
- **Hôte VST3 natif multi-instance et audiométrie** : chargement simultané de plusieurs plugins `.vst3` via COM natif, test auditif par sons purs plafonné à -10 dBFS lié à l'égaliseur et diagnostic audio en 6 étapes.

## Aperçu des fonctionnalités

<div align="center">

| Analyseur Insight Pro | Chaîne DSP 14 étages et EQ 10 bandes |
| :---: | :---: |
| <img src="media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Vue forme d'onde et STFT Audition DAW | Test auditif et compensation EQ |
| <img src="media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| Déchiffrement et conversion par lot | Diagnostic et réparation audio en 6 étapes |
| <img src="media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

## Mascotte, téléchargement et compilation

Une mascotte de bureau discrète (6 personnages en 360x320 transparent avec réglage de police et bulles de paroles) et une interface localisée en 8 langues complètent l'application.

1. Téléchargez `FurinaPlayer-v1.37.04.0012.1223-win-x64.zip` depuis [Releases](https://github.com/XeonStudio/FurinaPlayer/releases), extrayez l'archive et lancez `FurinaPlayer.exe` (runtime .NET 8 et LibVLC inclus).
2. Configuration requise : Windows 10 1809 (Build 17763) ou Windows 11, 64 bits (x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
