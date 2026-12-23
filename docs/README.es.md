<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | Español | [日本語](README.ja.md) | [한국어](README.ko.md)

Reproductor de audio lossless para Windows desarrollado con WinUI 3 y .NET 8, equipado con una cadena DSP en tiempo real de 14 etapas, análisis espectral y de sonoridad estilo Insight Pro, host VST3 concurrente multi-instancia, editor de ondas y descifrado de formatos protegidos.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.37.04.0012.1223-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## Algoritmos de medición y análisis de audio

- **Analizador Insight Pro (`InsightProAnalyzer`)**: FFT Blackman-Harris de 8192 puntos en 128 bandas logarítmicas con retención de picos y espectrograma 3D 64x64; sonoridad ITU-R BS.1770-4 con ponderación K (Momentary 400 ms, Short-Term 3 s, Integrated con doble puerta y LRA EBU Tech 3342 sobre 240 muestras de historial); True Peak sobremuestreado 4x (dBTP) y vectorscopio Polar / Lissajous.
- **Escáner ReplayGain (`ReplayGainScannerService`)**: filtros BS.1770-4 con ventanas de 400 ms y solapamiento del 75% hacia un objetivo de -18 LUFS.
- **Vista Audition DAW**: envolvente estéreo de alta densidad y espectrograma STFT 768x80 aplicables también a flujos en caché (`StreamAudioCache`).

## Algoritmos de procesamiento DSP

`FurinaPlayerDspChain` conecta 14 procesadores sobre WASAPI compartido/exclusivo y ASIO:
- **EQ paramétrico de 10 bandas y calibración OPRA 600**: filtros biquad RBJ junto a una etapa independiente para auriculares (714 fabricantes, 6.230 modelos y 12.594 perfiles AutoEQ) con Mix Assistant V2 y control de headroom.
- **Remuestreo polifásico Sinc / fase mínima (`FurinaPlayerPcmResampler`)**: sobremuestreo hasta 384 kHz (filtros Kaiser, Gaussian, Blackman-Harris, Hann, Steep y FIR cepstral por FFT) acelerado con SIMD AVX2 y dithering psicoacústico de 5.º y 9.º orden.
- **Modulador Delta-Sigma PCM a DSD (`FurinaPlayerSdmModulator`)**: conformado de ruido de orden 3/5/7 (-216,9 dB a 1 kHz), DSD64 - DSD512 y encapsulado DoP `0x05` / `0xFA`.
- **WSOLA coherente en fase (`FurinaRadiusTimePitchProcessor`)**: alineación por correlación cruzada normalizada (NCC), ventana de Hann al 50% e interpolación cúbica de Catmull-Rom de 4 puntos (velocidad 0,50x - 2,00x, tono +/-12 semitonos).
- **Host VST3 nativo multi-instancia y audiometría**: carga simultánea de varios plugins `.vst3` vía COM, prueba auditiva con límite de -10 dBFS vinculada al EQ y asistente de diagnóstico de salida en 6 etapas.

## Capturas de funciones destacadas

<div align="center">

| Analizador Insight Pro | Cadena DSP de 14 etapas y EQ |
| :---: | :---: |
| <img src="media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Onda y espectrograma Audition DAW | Prueba auditiva y compensación EQ |
| <img src="media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| Descifrado y conversión por lotes | Diagnóstico de salida en 6 etapas |
| <img src="media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

## Mascota de escritorio, descarga y compilación

Incluye además una mascota de escritorio discreta (6 personajes transparentes 360x320 con personalización de fuente para letras) e interfaz en 8 idiomas.

1. Descarga `FurinaPlayer-v1.37.04.0012.1223-win-x64.zip` desde [Releases](https://github.com/XeonStudio/FurinaPlayer/releases), descomprime y ejecuta `FurinaPlayer.exe` (incluye el runtime .NET 8 y LibVLC).
2. Requisitos: Windows 10 1809 (Build 17763) o Windows 11, 64 bits (x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
