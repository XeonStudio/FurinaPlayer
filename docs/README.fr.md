<div align="center">

<img src="media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

[简体中文](../README.md) | [繁體中文](README.zh-TW.md) | [English](README.en.md) | Français | [Русский](README.ru.md) | [Español](README.es.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

Lecteur audio lossless pour Windows développé avec WinUI 3 et .NET 8, réunissant lecture locale et streaming, traitement DSP en temps réel, édition audio, conversion de formats chiffrés et mascottes de bureau.

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.36.01.0002.1215-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](../LICENSE)

</div>

---

## Nouveautés (v1.36.01.0002.1215 · 15-12-2026)

- Remplacement des animations GIF à fond transparent pour plusieurs personnages de la mascotte de bureau : rythme de Cyrene (`furina_pet_groove_v5.gif`), interaction au clic de Columbina (`furina_pet_click_v3.gif`) et les trois états de Hyacine (`v6`), en 360x320, 16 images et 200 ms par image.
- Mise à jour de la section À propos dans les paramètres et ajout de présentations localisées en 8 langues pour le dépôt GitHub.

### Versions précédentes (v1.34 - v1.35)

- Passage à 6 personnages de mascotte (Furina Dynamique, Furina Classique, Columbina, Firefly, Cyrene et Hyacine), réglages de police, couleur et dégradé des paroles, et panneau unifié de test des trois états.
- Navigation latérale par catégorie dans les paramètres : chaque clic affiche uniquement la carte sélectionnée, avec des marges et une largeur harmonisées sur les 8 sections.
- Localisation complète en 8 langues, rack VST3 multi-instance simultané, persistance correcte de l'historique de recherche streaming et conversion par lot sans blocage de l'interface.

---

## Mascottes de bureau

<div align="center">

| Furina (Dynamique) | Furina (Classique) | Columbina | Firefly | Cyrene | Hyacine |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="media/furina_pet_idle.gif" width="120" alt="Furina Dynamique" /> | <img src="media/pet_furina_classic.gif" width="120" alt="Furina Classique" /> | <img src="media/pet_columbina.gif" width="120" alt="Columbina" /> | <img src="media/pet_firefly.gif" width="120" alt="Firefly" /> | <img src="media/pet_cyrene.gif" width="120" alt="Cyrene" /> | <img src="media/pet_hyacine.gif" width="120" alt="Hyacine" /> |

</div>

---

## Aperçu de l'interface

<div align="center">

| Paramètres de la mascotte | Paramètres système par catégorie |
| :---: | :---: |
| <img src="media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="media/screen_settings_system.png" width="460" alt="System Settings" /> |
| Bibliothèque et carte d'écoute | Lecture en cours et thèmes de paroles |
| <img src="media/screen_home.png" width="460" alt="Home View" /> | <img src="media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |

</div>

---

## Téléchargement et compilation

1. Téléchargez `FurinaPlayer-v1.36.01.0002.1215-win-x64.zip` depuis [Releases](https://github.com/XeonStudio/FurinaPlayer/releases).
2. Extrayez l'archive et lancez `FurinaPlayer.exe` (le runtime .NET 8 autonome et LibVLC sont inclus).
3. Configuration requise : Windows 10 1809 (Build 17763) ou Windows 11, 64 bits (x64).

```powershell
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```
