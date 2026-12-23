<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | Русский | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

Lossless аудиоплеер для Windows на базе WinUI 3 и .NET 8 с 14-ступенчатым конвейером DSP, анализатором уровня Insight Pro, многоэкземплярным хостом VST3, автономным редактором волновых форм и расшифровкой защищённых форматов.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.37.04.0012.1223-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## Алгоритмы мониторинга и анализа звука

- **Анализатор Insight Pro (`InsightProAnalyzer`)**: 8192-точечное БПФ с окном Блэкмана-Харриса по 128 логарифмическим полосам с удержанием пиков и 3D-спектрограмма 64x64; расчёт громкости ITU-R BS.1770-4 с K-взвешиванием (Momentary 400 мс, Short-Term 3 с, Integrated с двумя порогами и LRA EBU Tech 3342 по 240 точкам истории); 4-кратная передискретизация True Peak (dBTP) и векторный осциллограф Polar / Lissajous.
- **Фоновый сканер ReplayGain (`ReplayGainScannerService`)**: фильтр BS.1770-4 с окном 400 мс и перекрытием 75% (шаг 100 мс) для расчёта усиления к целевому уровню -18 LUFS.
- **Режим Audition DAW**: стереоогибающая волны и STFT-спектрограмма 768x80, работающие как с локальными файлами, так и с потоковым кэшем (`StreamAudioCache`).

## Алгоритмы цифровой обработки (DSP)

Конвейер `FurinaPlayerDspChain` объединяет 14 модулей поверх WASAPI и ASIO:
- **Двухступенчатый параметрический EQ и OPRA 600**: 10-полосный биквадратный EQ RBJ и независимая калибровка наушников (714 брендов, 6 230 моделей, 12 594 профиля AutoEQ) с автоподбором Mix Assistant V2 и защитой от клиппинга.
- **Полифазный Sinc и минимально-фазовый ресемплер (`FurinaPlayerPcmResampler`)**: апсемплинг до 384 кГц с фильтрами Kaiser, Gaussian, Blackman-Harris, Hann, Steep и кепстральным минимально-фазовым FIR на базе SIMD AVX2/`Vector<float>` и дизерингом TPDF / 5-го / 9-го порядка.
- **Δ-Σ модулятор PCM в DSD (`FurinaPlayerSdmModulator`)**: формирование шума 3/5/7-го порядка (подавление -216,9 дБ на 1 кГц), DSD64 - DSD512 и упаковка DoP `0x05` / `0xFA`.
- **Фазосогласованный WSOLA (`FurinaRadiusTimePitchProcessor`)**: выравнивание по нормализованной кросс-корреляции (NCC), окно Ханна 50% и 4-точечная кубическая интерполяция Catmull-Rom (скорость 0,50x - 2,00x, тон +/-12 полутонов).
- **Нативный многоэкземплярный хост VST3 и аудиометрия**: одновременное подключение нескольких плагинов `.vst3` через COM, тональный тест слуха с ограничением -10 dBFS и автогенерацией EQ, а также 6-этапная диагностика вывода звука.

## Скриншоты ключевых модулей

<div align="center">

| Анализатор Insight Pro | 14-ступенчатый DSP и 10-полосный EQ |
| :---: | :---: |
| <img src="media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Волновая форма и STFT в Audition DAW | Тональный тест слуха и коррекция EQ |
| <img src="media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| Расшифровка и пакетный конвертер | Диагностика и восстановление вывода звука |
| <img src="media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

## Настольный питомец, загрузка и сборка

В плеере также предусмотрен компактный настольный питомец (6 прозрачных персонажей 360x320 с выбором шрифта и пузырями текста песен) и полная локализация на 8 языков.

1. Скачайте `FurinaPlayer-v1.37.04.0012.1223-win-x64.zip` со страницы [Releases](https://github.com/XeonStudio/FurinaPlayer/releases), распакуйте и запустите `FurinaPlayer.exe` (среда .NET 8 и LibVLC уже включены).
2. Системные требования: Windows 10 1809 (Build 17763) или Windows 11, x64.

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
