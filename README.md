<div align="center">

<img src="docs/media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

基于 WinUI 3 和 .NET 8 开发的 Windows 本地及流媒体无损音乐播放器，集成实时 DSP 处理、音频编辑、加密格式转换以及桌面看板娘。

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.34.02.0004.1207-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](LICENSE)

</div>

---

## 更新说明（v1.34.02.0004.1207 · 2026-12-07）

- 补全了 8 种语言（简体中文、繁体中文、English、Français、Русский、Español、日本語、한국어）的界面本地化，覆盖主页面、DSP 二级工作台、主题预设说明、32 种音效和 SRC 滤波器描述、听力检测评估结论、流媒体二级菜单以及各类报错提示，并更新了设置中的关于页内容。
- 移除了 VST3 效果器机架的单插件启用限制，现在可以同时挂载并串联运行多个 VST3 插件。
- 修复了流媒体模块点击「清空」历史搜索后，重启软件时历史记录重新出现的问题。
- 优化了工具箱批量格式转换的文件导入与任务调度逻辑，避免一次性导入大量文件时界面卡死。
- 修复了「听力检测与黄金听感」中拖动 50-85 dB HL 听阈滑块时页面跟随平移的问题。

### 此前主要版本记录（v1.31 - v1.33）

- 修复音频编辑器点击「VST3 效果架」侧栏页签时的路由回落问题，并将 `AudioEditService.LoadWav/ExportWav` 改为 64 KB 分块读写以降低大文件解码时的内存峰值。
- 接入 OPRA 600 耳机数据库与 Mix Assistant V2，按佩戴方式、单元类型与调音风格收录耳机校准参数，用于自动匹配和防削波平衡。
- 将首页拆分为独立的「首页 / 专辑 / 歌曲 / 音乐收藏」视图，支持听歌热力图、艺人排行与收藏拖拽排序。
- 使用 WSOLA 替代原有倍速算法来减少变速和变调失真；并将频谱分析升级为 8192 点 Blackman-Harris FFT。
- 将格式转换页整合为「工具箱」，加入批量标签整理与纯音测听「听力检测与黄金听感」，同时在设置中提供「检查与修复」排障工具。

---

## 桌面看板娘与歌词气泡

<div align="center">

| 音乐暂停 / 待机 (`Idle`) | 音乐播放律动 (`Groove`) | 桌宠点击互动 (`Click`) |
| :---: | :---: | :---: |
| <img src="docs/media/furina_pet_idle.gif" width="160" alt="Idle" /> | <img src="docs/media/furina_pet_groove.gif" width="160" alt="Groove" /> | <img src="docs/media/furina_pet_click.gif" width="160" alt="Click" /> |

<br/>

**三行自适应歌词对话气泡效果**

<img src="docs/media/pet_bubble_preview.png" width="440" alt="Lyric Bubble Preview" />

</div>

---

## 功能概览

| 模块 | 说明 |
| :--- | :--- |
| 播放引擎 | 基于 LibVLC 与 NAudio（支持 WASAPI 共享/独占与 ASIO），可播放 FLAC、APE、WAV、DSD、ALAC、AAC、MP3、OGG 等格式，保留播放进度、无缝切换与播放模式记忆。 |
| DSP 与效果器 | 提供 10 段参量均衡器、Mix Assistant V2、OPRA 耳机校准（700+ 厂商 / 6,000+ 型号）、空间声场工作台、32 种实时音效、压限器、多阶重采样、PCM 转 DSD 以及多实例并发 VST3 机架。 |
| 音频编辑与分析 | 支持波形裁剪、淡入淡出与响度标准化，内置 8192 点频谱与相位分析，以及 WSOLA 实时变速变调试听。 |
| 工具箱 | 支持 NCM、MGG、KGM 等私有加密音频解密与批量无损转码，提供批量标签整理，以及可联动生成 EQ 补偿曲线的纯音听力检测。 |
| 曲库、流媒体与桌面宠物 | 基于 SQLite / EF Core 管理本地曲库与自定义排序收藏，支持多线程元数据补全、动态壁纸、全屏歌词主题以及可自定义字体的芙宁娜桌面宠物。 |

---

## 下载与运行

1. 从 [Releases](https://github.com/XeonStudio/FurinaPlayer/releases) 下载 `FurinaPlayer-v1.34.02.0004.1207-win-x64.zip`。
2. 解压后直接运行 `FurinaPlayer.exe`（已打包自包含运行时，无需额外安装 .NET 环境）。
3. 系统要求：Windows 10 1809（Build 17763）或 Windows 11，64 位（x64）。

### 从源码构建

```powershell
# 编译 Release x64 主程序
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64

# 运行单元测试（270 项）
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release -p:Platform=x64
```

---

## 工程结构

- `src/FurinaPlayer`：WinUI 3 主程序入口、窗口管理、系统托盘与桌面宠物（`FurinaPetWindow`）
- `src/FurinaPlayer.UI`：界面页面（首页、曲库、正在播放、音频编辑、DSP 机架、工具箱、设置）与 ViewModel
- `src/FurinaPlayer.Core`：曲库管理、元数据/封面/歌词服务、8 语言本地化词库与设置持久化
- `src/FurinaPlayer.Audio`：NAudio / LibVLC 音频引擎、VST3 宿主及全套 DSP 处理器
- `src/FurinaPlayerDspTests`：DSP 与核心功能自动化测试套件（270 / 270 通过）

---

## 开源组件与接口致谢

| 组件 / 接口 | 用途 | 仓库 / 主页 |
| :--- | :--- | :--- |
| Windows App SDK / WinUI 3 | 桌面 UI 框架与系统集成 | [microsoft/WindowsAppSDK](https://github.com/microsoft/WindowsAppSDK) |
| .NET 8 / EF Core (SQLite) | 运行时与曲库持久化 | [dotnet/dotnet](https://github.com/dotnet/dotnet) |
| CommunityToolkit.Mvvm & WinUI | MVVM 与界面扩展控件 | [CommunityToolkit/dotnet](https://github.com/CommunityToolkit/dotnet) |
| LibVLC & LibVLCSharp | 全格式解码与播放 | [videolan/libvlcsharp](https://github.com/videolan/libvlcsharp) |
| NAudio | WASAPI / ASIO 低延迟输出 | [naudio/NAudio](https://github.com/naudio/NAudio) |
| ATL (Audio Tools Library) | 音频标签、封面与内嵌歌词读写 | [mabdelouahab/atldotnet](https://github.com/mabdelouahab/atldotnet) |
| SkiaSharp | 桌面宠物透明渲染、歌词气泡与音频仪表绘制 | [mono/SkiaSharp](https://github.com/mono/SkiaSharp) |
| MathNet.Numerics & LiveChartsCore | 信号分析与频谱波形图表 | [mathnet/mathnet-numerics](https://github.com/mathnet/mathnet-numerics) |
| FFmpeg | 批量音频格式转换与动态壁纸解码 | [ffmpeg.org](https://ffmpeg.org/) |
| LRCLIB / 网易云 / QQ 音乐 / Apple Music | 在线歌词、元数据与高清封面检索 | [lrclib.net](https://lrclib.net/) |
