<div align="center">

<img src="docs/media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

基于 WinUI 3 和 .NET 8 开发的 Windows 本地及流媒体无损音乐播放器，集成实时 DSP 处理、音频编辑、加密格式转换以及多角色桌面宠物。

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.35.03.0004.1214-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](LICENSE)

</div>

---

## 更新说明（v1.35.03.0004.1214 · 2026-12-14）

- 桌面宠物新增至 6 套角色形象：芙宁娜（灵动版）、芙宁娜（经典版）、哥伦比娅、流萤、昔涟与风堇，每套均包含透明底待机、音乐律动和点击互动三态 GIF，并支持在设置中一键切换。
- 重做桌面宠物设置页，补齐歌词外观样式控制（系统/自定义 `.ttf` / `.otf` 字体、透明度、文字与渐变色、当前句高亮色）以及三态动画预览和自定义 GIF 校验区，同时修正了字体说明文本及动作测试按钮与下方控件的对齐偏差。
- 将设置页改为左侧分页筛选视图，点击任意侧边栏栏目时右侧仅显示对应设置卡片；统一了全部 8 个卡片的玻璃边框、内边距与显示宽度，并将系统与窗口设置、备份与重置调整为等宽设置行。
- 修正设置页「关于」区域未在视觉树加载后刷新的问题，同步更新了版本号、多实例 VST3 宿主说明以及 8 种语言的设置词条。

### 此前主要版本记录（v1.31 - v1.34）

- 补全 8 种语言（简体中文、繁体中文、English、Français、Русский、Español、日本語、한국어）的界面本地化，覆盖主页面、DSP 二级工作台、主题预设说明、32 种音效和 SRC 滤波器描述与各类报错提示。
- 取消 VST3 效果器机架的单插件启用限制，支持同时挂载多个真实 VST3 插件；修复流媒体模块清空历史搜索后重启重新出现的问题，并优化了工具箱批量转码时的界面响应。
- 修复音频编辑器点击「VST3 效果架」侧栏页签时的路由回落问题，`AudioEditService.LoadWav/ExportWav` 改用 64 KB 分块读写以降低内存峰值。
- 接入 OPRA 600 耳机数据库与 Mix Assistant V2；将首页拆分为「首页 / 专辑 / 歌曲 / 音乐收藏」独立视图；采用 WSOLA 算法处理变速变调并将频谱分析升级为 8192 点 Blackman-Harris FFT。

---

## 桌面宠物与多角色展示

桌面宠物悬浮在屏幕角落，会随音乐播放状态在待机（`Idle`）和律动（`Groove`）间切换，点击角色时触发互动动画（`Click`）。下表展示内置的 6 套角色及芙宁娜三态互动效果：

<div align="center">

| 芙宁娜 · 灵动版 | 芙宁娜 · 经典版 | 哥伦比娅 | 流萤 | 昔涟 | 风堇 |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="docs/media/furina_pet_idle.gif" width="120" alt="芙宁娜灵动版" /> | <img src="docs/media/pet_furina_classic.gif" width="120" alt="芙宁娜经典版" /> | <img src="docs/media/pet_columbina.gif" width="120" alt="哥伦比娅" /> | <img src="docs/media/pet_firefly.gif" width="120" alt="流萤" /> | <img src="docs/media/pet_cyrene.gif" width="120" alt="昔涟" /> | <img src="docs/media/pet_hyacine.gif" width="120" alt="风堇" /> |

<br/>

| 音乐暂停 / 待机 (`Idle`) | 音乐播放律动 (`Groove`) | 桌宠点击互动 (`Click`) |
| :---: | :---: | :---: |
| <img src="docs/media/furina_pet_idle.gif" width="150" alt="Idle" /> | <img src="docs/media/furina_pet_groove.gif" width="150" alt="Groove" /> | <img src="docs/media/furina_pet_click.gif" width="150" alt="Click" /> |

<br/>

三行自适应歌词对话气泡

<img src="docs/media/pet_bubble_preview.png" width="440" alt="Lyric Bubble Preview" />

</div>

---

## 界面展示

<div align="center">

| 桌面宠物设置与三态校验 | 分页式设置中心（系统与窗口设置） |
| :---: | :---: |
| <img src="docs/media/screen_settings_pet.png" width="460" alt="Desktop Pet Settings" /> | <img src="docs/media/screen_settings_system.png" width="460" alt="System Settings" /> |
| 曲库首页与听歌热力图 | 正在播放与演示风格歌词主题 |
| <img src="docs/media/screen_home.png" width="460" alt="Home View" /> | <img src="docs/media/screen_nowplaying_ppt.png" width="460" alt="Now Playing PPT Theme" /> |
| 效果器机架与 OPRA 校准 | 纯音听力检测与 EQ 补偿联动 |
| <img src="docs/media/screen_dsp.png" width="460" alt="DSP Rack" /> | <img src="docs/media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |

</div>

---

## 功能概览

| 模块 | 说明 |
| :--- | :--- |
| 播放引擎 | 基于 LibVLC 与 NAudio（支持 WASAPI 共享/独占与 ASIO），可播放 FLAC、APE、WAV、DSD、ALAC、AAC、MP3、OGG 等格式，支持播放进度记忆、无缝切换与输出状态排查。 |
| DSP 与效果器 | 提供 10 段参量均衡器、Mix Assistant V2、OPRA 耳机校准（700+ 厂商 / 6,000+ 型号）、空间声场工作台、32 种实时音效、压限器、多阶重采样、PCM 转 DSD 以及多实例并发 VST3 机架。 |
| 音频编辑与分析 | 支持波形裁剪、淡入淡出与响度标准化，内置 8192 点频谱与相位分析，以及 WSOLA 实时变速变调试听。 |
| 工具箱 | 支持 NCM、MGG、KGM 等加密音频解密与批量无损转码，提供批量标签整理，以及可联动生成 EQ 补偿曲线的纯音听力检测。 |
| 曲库与桌面宠物 | 基于 SQLite / EF Core 管理本地曲库与自定义排序收藏，支持多线程元数据补全、动态壁纸、全屏歌词主题以及 6 套可自定义字体与歌词气泡样式的桌面宠物。 |

---

## 下载与运行

1. 从 [Releases](https://github.com/XeonStudio/FurinaPlayer/releases) 下载 `FurinaPlayer-v1.35.03.0004.1214-win-x64.zip`。
2. 解压后直接运行 `FurinaPlayer.exe`（已打包自包含 .NET 8 运行时与 LibVLC 依赖，无需单独配置运行环境）。
3. 系统要求：Windows 10 1809（Build 17763）或 Windows 11，64 位（x64）。

### 从源码构建

```powershell
# 编译 Release x64 主程序
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64

# 运行单元测试（270 项）
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```

---

## 工程结构

- `src/FurinaPlayer`：WinUI 3 主程序入口、窗口管理、系统托盘与桌面宠物（`FurinaPetWindow`）
- `src/FurinaPlayer.UI`：界面页面（首页、曲库、正在播放、音频编辑、DSP 机架、工具箱、设置）与 ViewModel
- `src/FurinaPlayer.Core`：曲库管理、元数据/封面/歌词服务、8 语言本地化词库与设置持久化
- `src/FurinaPlayer.Audio`：NAudio / LibVLC 音频引擎、VST3 多实例宿主及 DSP 处理器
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
