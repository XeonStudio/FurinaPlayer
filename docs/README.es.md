<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md) | Español | [日本語](README.ja.md) | [한국어](README.ko.md)

Reproductor de música lossless para Windows desarrollado con WinUI 3 y .NET 8, con biblioteca local y streaming, DSP en tiempo real, edición de audio, conversión de formatos cifrados y mascotas de escritorio.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## Novedades (v1.36.01.0002.1215 · 2026-12-15)

- Se actualizaron los GIF transparentes de varios personajes de la mascota de escritorio: ritmo de Cyrene (`furina_pet_groove_v5.gif`), clic de Columbina (`furina_pet_click_v3.gif`) y los tres estados de Hyacine (`v6`) en formato unificado de 360x320, 16 fotogramas y 200 ms por fotograma.
- Se actualizó la versión en la sección Acerca de y se añadieron presentaciones del proyecto en los 8 idiomas compatibles.

### Cambios anteriores (v1.34 - v1.35)

- Se amplió la colección a 6 personajes de mascota (Furina Dinámica, Furina Clásica, Columbina, Firefly, Cyrene y Hyacine) con control de fuente, opacidad, color y degradado para las letras, además de verificación de los tres estados.
- La barra lateral de configuración ahora filtra por categoría para mostrar únicamente la tarjeta seleccionada, con márgenes y ancho uniformes en las 8 secciones.
- Se completó la localización en 8 idiomas, el soporte concurrente para múltiples plugins VST3, la persistencia del historial de búsqueda en streaming y la importación fluida en conversiones por lotes.

---

## Personajes de mascota de escritorio

<div align="center">

| Furina (Dinámica) | Furina (Clásica) | Columbina | Firefly | Cyrene | Hyacine |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="120" alt="Furina Dinámica" /> | <img src="media/pet_furina_classic.gif" width="120" alt="Furina Clásica" /> | <img src="media/pet_columbina.gif" width="120" alt="Columbina" /> | <img src="media/pet_firefly.gif" width="120" alt="Firefly" /> | <img src="media/pet_cyrene.gif" width="120" alt="Cyrene" /> | <img src="media/pet_hyacine.gif" width="120" alt="Hyacine" /> |

</div>

---

## Capturas

<div align="center">

| Configuración de mascota | Ajustes del sistema por sección |
| :---: | :---: |
| <img src="media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="media/screen_settings_system.png" width="460" alt="System Settings" /> |
| Inicio y mapa de actividad | Reproducción y temas de letras |
| <img src="media/screen_home.png" width="460" alt="Home View" /> | <img src="media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |

</div>

---

## Descarga y compilación

1. Descarga `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip` desde [Releases](https://github.com/XeonStudio/FurinaPlayer/releases).
2. Descomprime el archivo y ejecuta `FurinaPlayer.exe` (incluye el runtime .NET 8 autónomo y las librerías LibVLC).
3. Requisitos: Windows 10 1809 (Build 17763) o Windows 11, 64 bits (x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
