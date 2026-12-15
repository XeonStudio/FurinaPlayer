<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | Русский | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

Lossless аудиоплеер для Windows на базе WinUI 3 и .NET 8 с локальной медиатекой, стримингом, DSP-обработкой в реальном времени, аудиоредактором, конвертером зашифрованных форматов и настольными питомцами.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## Изменения (v1.36.01.0002.1215 · 2026-12-15)

- Обновлены прозрачные GIF-анимации для настольных питомцев: ритм Кирены (`furina_pet_groove_v5.gif`), реакция по клику Коломбины (`furina_pet_click_v3.gif`) и все три состояния Гиацины (`v6`) в едином формате 360x320, 16 кадров, 200 мс на кадр.
- Обновлена информация о версии на странице «О программе» и добавлены описания проекта на 8 языках.

### Предыдущие обновления (v1.34 - v1.35)

- Количество персонажей настольного питомца увеличено до 6 (Фурина динамическая, Фурина классическая, Коломбина, Светлячок, Кирена, Гиацина); добавлены настройки шрифта, прозрачности, цвета и градиента текста песен, а также проверка всех трёх состояний.
- Боковая панель настроек теперь работает как фильтр по категориям: при выборе раздела отображается только его карточка с единой шириной и отступами.
- Завершена полная локализация интерфейса на 8 языков, добавлена одновременная работа нескольких VST3-плагинов, исправлено сохранение истории поиска в стриминге и ускорен массовый импорт в конвертере.

---

## Персонажи настольного питомца

<div align="center">

| Фурина (динам.) | Фурина (класс.) | Коломбина | Светлячок | Кирена | Гиацина |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="120" alt="Фурина динам." /> | <img src="media/pet_furina_classic.gif" width="120" alt="Фурина класс." /> | <img src="media/pet_columbina.gif" width="120" alt="Коломбина" /> | <img src="media/pet_firefly.gif" width="120" alt="Светлячок" /> | <img src="media/pet_cyrene.gif" width="120" alt="Кирена" /> | <img src="media/pet_hyacine.gif" width="120" alt="Гиацина" /> |

</div>

---

## Скриншоты

<div align="center">

| Настройки питомца | Постраничные настройки |
| :---: | :---: |
| <img src="media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="media/screen_settings_system.png" width="460" alt="System Settings" /> |
| Главная и тепловая карта | Экран воспроизведения и темы |
| <img src="media/screen_home.png" width="460" alt="Home View" /> | <img src="media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |

</div>

---

## Загрузка и сборка

1. Скачайте `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip` со страницы [Releases](https://github.com/XeonStudio/FurinaPlayer/releases).
2. Распакуйте архив и запустите `FurinaPlayer.exe` (среда выполнения .NET 8 и библиотеки LibVLC уже включены в комплект).
3. Системные требования: Windows 10 1809 (Build 17763) или Windows 11, 64-bit (x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
