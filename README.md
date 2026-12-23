<div align="center">

<img src="docs/media/app_logo.png" width="128" height="128" alt="FurinaPlayer Logo" />

# FurinaPlayer

简体中文 | [繁體中文](docs/README.zh-TW.md) | [English](docs/README.en.md) | [Français](docs/README.fr.md) | [Русский](docs/README.ru.md) | [Español](docs/README.es.md) | [日本語](docs/README.ja.md) | [한국어](docs/README.ko.md)

基于 WinUI 3 和 .NET 8 开发的 Windows 本地及流媒体无损音乐播放器，集成 14 级实时 DSP 处理管线、Insight Pro 级别音频监测分析、多实例并发 VST3 插件宿主、离线波形编辑、加密格式解密转码与纯音听力补偿。

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D4?style=flat-square&logo=windows)](https://github.com/XeonStudio/FurinaPlayer)
[![Framework](https://img.shields.io/badge/.NET-8.0%20%7C%20WinUI%203-512BD4?style=flat-square&logo=dotnet)](https://github.com/XeonStudio/FurinaPlayer)
[![Version](https://img.shields.io/badge/Release-v1.37.04.0012.1223-38BDF8?style=flat-square)](https://github.com/XeonStudio/FurinaPlayer/releases)
[![License](https://img.shields.io/badge/License-Apache--2.0-22C55E?style=flat-square)](LICENSE)

</div>

---

## 音频监测与分析算法

FurinaPlayer 内置两套独立的音频测量与可视化管线，既可在播放时实时喂入 PCM 采样，也可在音频编辑器中针对选区做离线分析：

- **Insight Pro 监测分析器（`InsightProAnalyzer`）**
  - **频谱与 3D 语谱图**：采用 8192 点 Blackman-Harris 窗 FFT 计算 20 Hz - 20 kHz 频域能量，输出 128 频段对数频谱（带峰值保持）及 64x64 三维语谱图切片。
  - **ITU-R BS.1770-4 双门限响度与 LRA**：使用双级 K 加权滤波器实时计算瞬时响度（Momentary, 400 ms）、短期响度（Short-Term, 3 s）、双门限积分响度（Integrated, -70 LKFS 绝对门限 + -10 LU 相对门限）和 EBU Tech 3342 响度范围（LRA），并记录 240 点历史曲线对比目标电平（Streaming -14、Apple -16、EBU R128 -23、ATSC A/85 -24、CD -9）。
  - **4x 多相过采样真峰值（True Peak）**：通过 4 倍过采样检测采样点间过冲（dBTP），提示潜在 DAC 削波风险。
  - **声场相位与矢量示波**：基于最多 512 / 2048 点立体声采样计算声道相关度（Correlation）、相位差角度、立体声平衡与 Polar / Lissajous 矢量分布。
- **ReplayGain 后台响度扫描（`ReplayGainScannerService`）**
  - 按 ITU-R BS.1770-4（High-Shelf + High-Pass K 加权）以 400 ms 窗长、75% 重叠（100 ms 步进）统计全曲积分响度与真峰值，并以 -18 LUFS Hi-Fi 目标输出回放增益建议。
- **Audition DAW 双轨波形与 STFT 频谱视图**
  - 播放时同步绘制高密度立体声包络波形与 768x80 STFT 时频热图，支持流式缓存解码（`StreamAudioCache`）直接提取在线曲目的波形与频谱。

---

## 核心音频处理（DSP）算法

播放引擎支持 LibVLC 与 NAudio（WASAPI 共享/独占、ASIO），实时信号链 `FurinaPlayerDspChain` 包含 14 个串联处理节点：

- **双级参量均衡与 OPRA 600 耳机校准（`FurinaPlayerEqProcessor` / `OpraDatabaseService`）**：基于 RBJ 双二阶（Biquad）滤波器实现 10 段参量 EQ，并独立串联耳机校准级；内置 714 个厂商、6,230 款耳机型号与 12,594 条 AutoEQ 曲线，Mix Assistant V2 可结合频谱分布与防削波安全余量自动生成补偿曲线。
- **多相 Sinc / 最小相位重采样与噪声整形（`FurinaPlayerPcmResampler`）**：支持同族锁频升频至最高 384 kHz（44.1k -> 176.4k -> 352.8k；48k -> 192k -> 384k），提供 Kaiser、Gaussian Long/Short、Blackman-Harris、Hann、Steep 以及 FFT 倒谱最小相位（Minimum-Phase）FIR 滤波器，辅以 AVX2/`Vector<float>` SIMD 加速和 TPDF / 5 阶 / 9 阶心理声学噪声整形抖动。
- **Δ-Σ PCM 转 DSD 调制与 DoP 直通（`FurinaPlayerSdmModulator`）**：实现 3/5/7 阶实时噪声整形调制器（1 kHz 基带内噪声传递函数抑制达 -216.9 dB），支持 DSD64 - DSD512 目标速率及 `0x05` / `0xFA` DoP 封装直通。
- **相位一致 WSOLA 变速变调（`FurinaRadiusTimePitchProcessor`）**：在 0.50x - 2.00x 变速与 ±12 半音变调下采用立体声联动归一化互相关（NCC）波形对齐、50% 严格归一 Hann 窗叠加与 4 点 Catmull-Rom 三次插值重采样，避免固定步长 OLA 的相位抵消。
- **多实例并发 VST3 插件宿主（`Vst3NativeHost` / `Vst3Manager`）**：通过原生 COM 接口（`IComponent` / `IAudioProcessor` / `IEditController` / `IConnectionPoint`）同时挂载多个真实 `.vst3` 插件串联处理并持久化状态。
- **空间声场、纯音测听与链路诊断**：集成 BS2B/ITD 空间交叉馈送与声道矩阵工具、真峰值安全限幅器、基于 -10 dBFS 安全限幅的纯音听力检测与 10 段 EQ 联动补偿（`HearingTestService`），以及 6 段音频输出链路排障工具（检查与修复）。

---

## 特色功能实机展示

<div align="center">

| Insight Pro 监测分析（频谱 / LUFS / 声场 / 3D 语谱） | 14 级实时 DSP 与 10 段参量均衡器 |
| :---: | :---: |
| <img src="docs/media/screen_insight_pro.png" width="460" alt="Insight Pro Analyzer" /> | <img src="docs/media/screen_dsp.png" width="460" alt="DSP Rack" /> |
| Audition DAW 双轨波形与 STFT 时频图 | 纯音听力检测与 EQ 补偿联动 |
| <img src="docs/media/screen_nowplaying_daw.png" width="460" alt="Audition DAW View" /> | <img src="docs/media/screen_toolbox_hearing.png" width="460" alt="Hearing Test" /> |
| 加密音频解密与批量无损转码工具箱 | 6 段音频输出链路诊断与修复助手 |
| <img src="docs/media/screen_toolbox_converter.png" width="460" alt="Toolbox Converter" /> | <img src="docs/media/screen_check_repair.png" width="460" alt="Audio Check and Repair" /> |

</div>

---

## 桌面宠物与界面扩展

播放器附带轻量化桌面宠物，随播放状态在待机（`Idle`）、律动（`Groove`）与点击互动（`Click`）间切换，内置芙宁娜（灵动版 / 经典版）、哥伦比娅、流萤、昔涟、风堇 6 套 360x320 透明底角色（16/32 帧，200 ms/帧），并支持自定义 GIF 校验、歌词气泡样式与 `.ttf`/`.otf` 字体导入；同时提供 8 种语言完整界面本地化与分页式液态玻璃设置中心。

<div align="center">

| 芙宁娜 · 灵动版 | 芙宁娜 · 经典版 | 哥伦比娅 | 流萤 | 昔涟 | 风堇 |
| :---: | :---: | :---: | :---: | :---: | :---: |
| <img src="docs/media/furina_pet_idle.gif" width="92" alt="芙宁娜灵动版" /> | <img src="docs/media/pet_furina_classic.gif" width="92" alt="芙宁娜经典版" /> | <img src="docs/media/pet_columbina.gif" width="92" alt="哥伦比娅" /> | <img src="docs/media/pet_firefly.gif" width="92" alt="流萤" /> | <img src="docs/media/pet_cyrene.gif" width="92" alt="昔涟" /> | <img src="docs/media/pet_hyacine.gif" width="92" alt="风堇" /> |

</div>

---

## 更新说明（v1.37.04.0012.1223 · 2026-12-23）

新增功能：
- 流媒体自建歌单与链接读取：流媒体页面左侧「流媒体平台」下方新增歌单工具区，支持按账号凭据拉取自建歌单，也可直接粘贴网易云、QQ 音乐或 Spotify 的歌单链接（含短链与分享文案）。读取后可整单设为播放队列、导入本地离线浏览（同步在「音乐收藏」页展示），或在歌单内仅播放单曲。
- PowerPoint 歌词预设扩展：重做多款内置歌词样式并接入 CatBot:3、Spectrum Tide 和 Terminal Code 三套预设，优化 CatBot:3 频谱渲染帧率，修正全屏放映与编辑浏览模式下的四周留白，并将导入界面内的旧品牌文案统一替换为 FurinaPlayer。
- 彩色单线矢量图标重绘：主导航侧栏、设置页分类侧栏、首页统计卡片、收藏页头卡以及音频编辑器工具栏和预览条统一改用彩色单线矢量描边图标。
- 单实例运行限制：通过命名互斥体禁止多开；再次启动时会自动恢复并置顶已有窗口。

问题修复：
- 修复流媒体切歌后音频正常播放，但进度条和歌词卡在上一首结束时间无法恢复的问题（`PlaybackClock` 增加线程同步与连续回退自动重基准，`AudioSession` 与解码后端在停止及切歌缓冲期间不再泄露旧时间戳）。
- 修复网易云旧搜索接口触发 `-462` 风控后搜索只返回 1 条占位结果以及在线歌词检索失效的问题，改为调用 `/api/v1/search/get` 并补充 `lrclib.net/api/search` 兜底；同时修复 `LyricsPanel` 重复订阅和挂载后高亮未同步。
- 修复静音（`Volume = 0`）被强制重置为 80% 的问题；消除 `PreviewPlayer` 和 `AudioSession.OnVlcFailed` 的线程死锁风险。
- 修复 `DspSampleProvider` 重复叠加 10 段均衡、`Equalizer` 声道串扰、De-Esser 带通滤波器延迟状态错误、参量 EQ 更新硬编码 48 kHz 以及 EQ/卷积并发替换时的音频线程越界风险。
- 修复 `FlacSanitizingStream` 剥离尾部大封面后缺少结束位及句柄泄漏、`FormatConverterService` 转码路径反斜杠未转义、`HearingTestService` 异常泄漏以及 VST3 参数队列与 `GCHandle` 泄漏。
- 修复 `LibraryService` 并发读写 `DbContext` 冲突、`MetadataService` 封面缓存并发写入冲突、QMC 解码整数溢出、旧版 NCM 封面偏移回退及 `AudioFormatDetector` 误判 Opus/M4A 的问题。
- 修复设置备份导入后反被恢复为默认值、打开设置页覆盖液态玻璃/亚克力模式、收藏与专辑页播放全部/随机播放覆盖自定义队列、多目录扫描漏扫、切换语言后设置页事件解绑与侧边栏图标丢失、动态 GIF 壁纸残影以及 `FurinaPetWindow` SkiaSharp 资源泄漏等问题。

---

## 下载与构建

1. 从 [Releases](https://github.com/XeonStudio/FurinaPlayer/releases) 下载 `FurinaPlayer-v1.37.04.0012.1223-win-x64.zip`。
2. 解压后直接运行 `FurinaPlayer.exe`（已打包自包含 .NET 8 运行时与 LibVLC 依赖）。
3. 系统要求：Windows 10 1809（Build 17763）或 Windows 11，64 位（x64）。

```powershell
# 编译 Release x64 主程序
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64

# 运行 DSP 与核心功能单元测试（303 项）
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```

## 工程结构

- `src/FurinaPlayer`：WinUI 3 主程序入口、窗口管理、系统托盘与桌面宠物（`FurinaPetWindow`）
- `src/FurinaPlayer.UI`：界面页面（首页、曲库、正在播放、音频编辑、DSP 机架、工具箱、设置）与 ViewModel
- `src/FurinaPlayer.Core`：曲库管理、元数据/封面/歌词服务、8 语言本地化词库与设置持久化
- `src/FurinaPlayer.Audio`：NAudio / LibVLC 音频引擎、Insight Pro 分析器、VST3 多实例宿主及 14 级 DSP 处理器
- `src/FurinaPlayerDspTests`：DSP 与核心功能自动化测试套件（303 / 303 通过）

## 开源组件与接口致谢

| 组件 / 接口 | 用途 | 仓库 / 主页 |
| :--- | :--- | :--- |
| Windows App SDK / WinUI 3 | 桌面 UI 框架与系统集成 | [microsoft/WindowsAppSDK](https://github.com/microsoft/WindowsAppSDK) |
| .NET 8 / EF Core (SQLite) | 运行时与曲库持久化 | [dotnet/dotnet](https://github.com/dotnet/dotnet) |
| CommunityToolkit.Mvvm & WinUI | MVVM 与界面扩展控件 | [CommunityToolkit/dotnet](https://github.com/CommunityToolkit/dotnet) |
| LibVLC & LibVLCSharp | 全格式解码与播放 | [videolan/libvlcsharp](https://github.com/videolan/libvlcsharp) |
| NAudio | WASAPI / ASIO 低延迟输出 | [naudio/NAudio](https://github.com/naudio/NAudio) |
| ATL (Audio Tools Library) | 音频标签、封面与内嵌歌词读写 | [mabdelouahab/atldotnet](https://github.com/mabdelouahab/atldotnet) |
| SkiaSharp | 音频仪表绘制与透明图层渲染 | [mono/SkiaSharp](https://github.com/mono/SkiaSharp) |
| MathNet.Numerics & LiveChartsCore | 信号分析与频谱波形图表 | [mathnet/mathnet-numerics](https://github.com/mathnet/mathnet-numerics) |
| FFmpeg | 批量音频格式转换与动态壁纸解码 | [ffmpeg.org](https://ffmpeg.org/) |
| LRCLIB / 网易云 / QQ 音乐 / Apple Music | 在线歌词、元数据与高清封面检索 | [lrclib.net](https://lrclib.net/) |
