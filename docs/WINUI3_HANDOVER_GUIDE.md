# FurinaPlayer WinUI 3 开发交接文档

> **文档生成日期**：2026-12-06  
> **目标交付目录**：`D:\FurinaPlayer\`（含整理后的工作目录 `Workspace\`、纯净运行输出目录 `ReleasePackage\` 与打包压缩包 `Packages\`）  
> **技术栈**：.NET 8.0 · Windows App SDK / WinUI 3 (`net8.0-windows10.0.22621.0`, x64) · SkiaSharp · NAudio · LibVLCSharp · EF Core (SQLite) · CommunityToolkit.Mvvm

---

## 1. 交付包目录结构说明

`D:\FurinaPlayer\` 下的完整交付结构如下：

```text
D:\FurinaPlayer\
├── 00_FurinaPlayer_WinUI3_开发交接文档.md          # 本文档（开发交接主入口）
├── Workspace\                                     # 整理后的完整 WinUI 3 开发工作目录（可直接编译与测试）
│   ├── src\
│   │   ├── FurinaPlayer.slnx                      # 轻量解决方案（推荐日常构建使用）
│   │   ├── FurinaPlayer.sln                       # 完整解决方案
│   │   ├── FurinaPlayer\                          # WinUI 3 主程序入口、窗口、桌面宠物、前端资源 Assets
│   │   ├── FurinaPlayer.UI\                       # 页面、自绘控件、ViewModel、Liquid Glass 引擎、本地化器
│   │   ├── FurinaPlayer.Core\                     # 数据模型、EF Core 曲库、服务、8 语种词典
│   │   ├── FurinaPlayer.Audio\                    # 音频播放/预览引擎、全套自研 DSP、VST3 原生宿主
│   │   ├── FurinaPlayerDspTests\                  # 256 项 DSP 与核心功能自动化测试套件
│   │   └── FurinaPlayer.Avalonia\                 # Avalonia 跨平台实验工程（非 WinUI 3 主线）
│   ├── *.dll (337 个编译期引用程序集)             # 【重要】各 .csproj 通过 HintPath=..\..\*.dll 引用，不可删除
│   ├── docs\                                      # 架构文档、开发日志与本交接文档副本
│   ├── rules\                                     # 开发规范与构建运行红线
│   ├── README.md / DEVELOPMENT_RULES.md / build.bat / .gitignore / .gitattributes
├── ReleasePackage\                                # 纯净的 WinUI 3 Release x64 运行输出目录（可直接双击运行）
│   ├── FurinaPlayer.exe                           # 主程序可执行文件 (Release x64)
│   ├── FurinaPlayer.UI\                           # 预编译 .xbf 界面二进制资源（切勿删除）
│   ├── Assets\                                    # PowerPointTheme / AuditionDaw / Pet / AppIcon 等资源
│   ├── libvlc\ / Microsoft.UI.Xaml\ / runtimes\   # 原生解码与 WinUI 运行时依赖
│   └── en-GB / en-us / zh-CN / zh-Hans / zh-Hant / zh-TW\
└── Packages\                                      # 整理打包后的归档压缩包
    ├── FurinaPlayer-WinUI3-Workspace-20261206.zip
    └── FurinaPlayer-WinUI3-ReleasePackage-x64-20261206.zip
```

> **隐私与缓存清理说明**：打包至 `D:\FurinaPlayer\` 时，已自动剔除 `src\**/bin\`、`src\**/obj\`、`*.WebView2\`、`Screenshots\`、`*.log`、`settings.json`、`*.sqlite`、`*.db`、`*.cookie`、`*.token` 等编译缓存与用户运行期数据。

---

## 2. 开发环境要求与构建、测试、部署流程

### 2.1 环境要求
- **操作系统**：Windows 10 1809 (`10.0.17763.0`) 或 Windows 11，x64 架构。
- **SDK 与工具**：
  - `.NET 8.0 SDK`（支持 `net8.0-windows10.0.22621.0`）
  - Windows App SDK / WinUI 3 运行与编译环境
  - PowerShell 5.1 / 7+（注意：Windows PowerShell 5.1 不支持 `&&`，请使用 `;` 并检查 `$LASTEXITCODE`）

### 2.2 关键依赖机制：`..\..\*.dll` HintPath
`FurinaPlayer.csproj`、`FurinaPlayer.UI.csproj`、`FurinaPlayer.Audio.csproj`、`FurinaPlayer.Core.csproj` 与 `FurinaPlayerDspTests.csproj` 均通过相对路径 `<HintPath>..\..\*.dll</HintPath>` 引用工作目录根目录下的 **337 个** `.dll` 程序集（例如 `Microsoft.WinUI.dll`、`WinRT.Runtime.dll`、`SkiaSharp.dll`、`NAudio*.dll`、`LibVLCSharp.dll`、`ATL.dll`、`MathNet.Numerics.dll`、`LiveChartsCore.SkiaSharpView.WinUI.dll`、`Microsoft.EntityFrameworkCore*.dll`）。
- **接手注意**：**切勿删除工作目录根目录下的 `.dll` 文件**，否则 `dotnet build` 会报缺失程序集引用。

### 2.3 编译与单元测试命令（在 `Workspace\` 根目录执行）

```powershell
# 1. 运行全部 DSP 与核心单元测试（当前基线：256/256 通过）
dotnet run --project "src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj" -c Release -p:Platform=x64

# 2. 编译 WinUI 3 主程序（Release x64）
dotnet build "src\FurinaPlayer\FurinaPlayer.csproj" -c Release -p:Platform=x64
```

主程序编译输出路径为：
`src\FurinaPlayer\bin\x64\Release\net8.0-windows10.0.22621.0\`

### 2.4 安全部署到 `ReleasePackage\`

> **注意**：`ReleasePackage\` 中包含运行所需的 `.xbf`（`FurinaPlayer.UI\`）、`libvlc\`、`Microsoft.UI.Xaml\` 等运行时目录，**严禁使用 `robocopy /MIR`**，否则会误删运行目录必需文件；应先终止残留进程再使用 `/E` 增量覆盖：

```powershell
Get-Process "FurinaPlayer*" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
robocopy "src\FurinaPlayer\bin\x64\Release\net8.0-windows10.0.22621.0" "ReleasePackage" /E /NFL /NDL /NJH /NJS
if ($LASTEXITCODE -ge 8) { throw "robocopy failed with code $LASTEXITCODE" }
```

### 2.5 自动化实机截图回归（`--capture-pages`）
`App.cs` 内置了 `--capture-pages` 自动化 UI 截图模式，可依次导航并渲染输出页面到 `%LOCALAPPDATA%\FurinaPlayer\screenshots\`：
- `screen_home.png`
- `screen_dsp.png`、`screen_dsp_sfx.png`、`screen_dsp_deesser.png`、`screen_dsp_neoverb_collapsed.png`、`screen_dsp_neoverb_advanced.png`
- `screen_editor.png`、`screen_editor_neoverb_collapsed.png`、`screen_editor_neoverb_advanced.png`
- `screen_toolbox_hearing.png`
- `screen_nowplaying_daw.png`、`screen_nowplaying_ppt.png`

**音量安全红线**：运行 `--capture-pages` 或任何音频播放测试前，必须先备份 `%LOCALAPPDATA%\FurinaPlayer\settings.json`，将 `"Volume"` 设为 `1`（1%），测试结束后在 `finally` 中恢复原配置；**严禁修改 Windows 系统主音量**。

---

## 3. 工程与模块架构详解

### 3.1 工程依赖拓扑

```text
FurinaPlayer (WinExe, net8.0-windows10.0.22621.0)
 ├── FurinaPlayer.UI (WinUI 3 Pages / Controls / ViewModels)
 │    ├── FurinaPlayer.Audio (Playback, Preview, DSP, VST3)
 │    │    └── FurinaPlayer.Core (Models, SQLite, Loc, Services)
 │    └── FurinaPlayer.Core
 └── FurinaPlayer.Core

FurinaPlayerDspTests (Exe, 独立自动化测试套件)
 ├── FurinaPlayer.Audio
 └── FurinaPlayer.Core
```

### 3.2 `src\FurinaPlayer\` — 应用宿主与桌面看板娘
- `FurinaPlayer.App\App.cs`：应用生命周期入口、`--capture-pages` 自动化截屏管线、壁纸初始化与异常日志处理。
- `FurinaPlayer.App\MainWindow.cs`：主窗口框架、导航路由（`home` / `albums` / `songs` / `favorites` / `streaming` / `playing` / `editor` / `dsp` / `converter` / `settings`）、`ThemeShadow`（`LiquidGlassOverlay`）、壁纸渲染（`UpdateWallpaperVisuals`）与窗口材质切换（`ApplyWindowBackdrop`：Mica / Acrylic / Liquid Glass）。
- `FurinaPlayer.App\FurinaPetWindow.cs`：基于 SkiaSharp 的透明置顶芙宁娜桌面宠物，支持 `Idle` / `Groove` / `Click` 动画、三行自适应歌词气泡与系统/自定义字体。
- `FurinaPlayer.App\DwmGlass.cs`：DWM 毛玻璃与窗口透明底层互操作。
- `Assets\`：
  - `PowerPointTheme\`：26+ 种 PowerPoint 全屏歌词样式及其预览图。
  - `AuditionDaw\`：Audition DAW 模式前端页面资源。
  - `Pet\`：看板娘 GIF 动画与气泡九宫格贴图。

### 3.3 `src\FurinaPlayer.UI\` — WinUI 3 界面、自绘控件与 Liquid Glass

#### 页面层（`FurinaPlayer.UI.Pages`）
| 页面类 | 职责与近期关键架构说明 |
| :--- | :--- |
| `HomePage.cs` / `LibraryBrowsePage.cs` | 首页、专辑、歌曲与可拖拽排序的音乐收藏视图。 |
| `NowPlayingPage.cs` | 正在播放页：支持标准歌词、Audition DAW 与 PowerPoint 模式（WebView2 实时同步封面、歌词与系统字体）。 |
| `DspPage.cs` + 15 个分布类 | 效果器与 DSP 设置工作台，左侧分组导航 + 右侧动态视图缓存。包含 `SoundEffects`（32 种音效）、`VirtualStage`（Neoverb Pro）、`DeEsser`、`Compressor`、`Crossfeed`、`SdmDsd`、`ChannelMatrix`、`ChannelTool`、`HeadphoneCorrection`、`RoomCorrection`、`Limiter`、`Multiband`、`SrcUpsampling`、`StereoField`、`VolumeEqualization`、`Vst3Rack`。 |
| `EditorPage.cs` | 音频编辑器工作台（`waveform` / `insight` / `eq` / `effects` / `vst`）。其中 `effects` 托管 `NeoverbWorkbenchControl` 与 **独立变速与变调工作台（高保真 WSOLA）**。 |
| `ConverterPage.cs` (+ `.HearingTest.cs`, `.Workbench.cs`) | 工具箱工作台：格式转换与加密音频解密（NCM/MGG/KGM）、批量标签整理、纯音听力检测与 EQ 补偿联动。 |
| `SettingsPage.cs` (+ `.CheckRepair.cs`) | 音频输出（WASAPI 共享/独占、ASIO）、检查与修复助手、外观与壁纸、桌宠设置、音乐库、备份与重置。 |
| `StreamingPage.cs` | 在线流媒体检索与播放页。 |

#### 控件与渲染层（`FurinaPlayer.UI.Controls`）
- **Liquid Glass 渲染引擎**：`LiquidGlassEngine.cs`、`LiquidGlassBorder.cs`
  - 提供半透明背景画刷（`CreateBackdropGlassBrush`、`CreateSurfaceBrush`）、5 段色散菲涅尔高光边框（`CreateSpecularRimBrush`）、`ThemeShadow` 悬浮投影及 Composition 内部高光层。
  - **关键机制**：深色专业工作室控件（`NeoverbWorkbenchControl`、`ParametricEqWorkbenchControl`、`InsightProWorkbenchControl`）已在 `LiquidGlassEngine.cs`、`DspPage.cs`（`RefreshWorkbenchTextContrast`）和 `EditorPage.cs`（`IsIsolatedWorkbenchView` / `ApplyEditorContrastToSubtree`）中设置显式跳过保护，确保在浅色模式或亚克力主题下不会被全局对比度遍历洗白。
- **Neoverb Pro 空间混响工作室控件**：`NeoverbWorkbenchControl.cs` / `.Rendering.cs` / `.Overlays.cs`
  - 参考 iZotope Neoverb Pro 设计的全自绘 SkiaSharp + WinUI 3 控件：
    - 顶部工作室栏（轨道图标、可编辑实例名、旁路、`Reverb Assistant`、`Presets` 预设浏览与 `< >` 切换、`*` 脏标记、Undo 历史、Options、Help）。
    - 可折叠三角 Blend Pad（Reflections / Plate / Hall 实时混合）↔ 三行扩展高级矩阵（Early / Tail1 / Tail2 + Tempo Sync + Tone Lowpass/Crossover/Damping）。
    - 右侧调制与输出栏（Mod XY 面板、Pre-Delay、Smooth、垂直 Dry/Wet 与 Level 推子）。
    - 底部独立双 EQ（`Pre EQ` / `Reverb EQ`）、`Masking:` 遮蔽对比、`Auto Cut` / `Unmask` 智能修剪与 3 段交互式 EQ 画布。
    - 5 个二级弹窗/抽屉：`Reverb Assistant` 三步向导、`Presets`（含用户预设持久化 `%LOCALAPPDATA%\FurinaPlayer\neoverb_user_presets.json`）、`Undo History`、`Options`、`Help`。
- **其他专业自绘控件**：`InsightProWorkbenchControl.cs`（8192 点频谱/响度/相位）、`ParametricEqWorkbenchControl.cs` & `ParametricEqCurveControl.cs`、`SdmNtfCurveControl.cs`、`EqualizerControl.cs`、`SpectrumAnalyzer.cs`、`PhaseAnalyzerControl.cs`、`WaveformControl.cs`、`MiniPlayer.cs`、`LyricsPanel.cs`、`FluentIconFactory.cs`。

#### ViewModel 与辅助（`FurinaPlayer.UI.ViewModels` / `Helpers`）
- `EditorViewModel.cs`：音频加载与 64 KB SOH 分块读写、256 MB 撤回栈上限控制、实时预览联动（`SyncNeoverbMirror` 防止与旧版 `SpatialAudioEffect` 双重混响）、离线渲染 `ApplyDspAsync()`（调用 `FurinaNeoverbProcessor` 快照克隆 + `FurinaRadiusTimePitchProcessor.RenderOffline` + `Vst3SimulatedProcessor`）。
- `DspViewModel.cs` / `HomeViewModel.cs` / `NowPlayingViewModel.cs` / `ConverterViewModel.cs`。
- `UiLocalizer.cs`：运行时 `.xbf` 可视化树遍历翻译器。

### 3.4 `src\FurinaPlayer.Audio\` — 音频引擎与全套自研 DSP
- **播放与预览引擎**：`AudioEngine.cs`、`AudioSession.cs`、`PreviewPlayer.cs`（内部 `LiveEffectsSampleProvider` 实时串联 `LiveRadius` → `LiveNeoverb`）、`OfflineEffectRenderer.cs`、NAudio/LibVLC 后端。
- **核心 DSP 处理器**（`FurinaPlayer.Audio.Dsp`）：
  - `FurinaNeoverbProcessor.cs`：三引擎空间混响（Early Reflections + Plate/Room/M.Chamber + Hall/L.Chamber）、Pre EQ / Reverb EQ、Auto Cut / Unmask 分析、20 个分类工厂预设、`NeoverbStateSnapshot` 快照与 `.preset` JSON 解析器。
  - `FurinaRadiusTimePitchProcessor.cs`：高保真 WSOLA 保调变速与保速移调（支持实时流式拉取与离线渲染）。
  - `FurinaPlayerEqProcessor.cs` + `MixAssistantEngine.cs` + `OpraDatabaseService.cs`（700+ 厂商 / 6,000+ 耳机校准库）。
  - `InsightProAnalyzer.cs`（8192 点 Blackman-Harris FFT）、`FurinaSoundEffectsProcessor.cs`（32 种实时音效）、`FurinaPlayerDeEsserProcessor.cs`、`FurinaPlayerCompressorProcessor.cs`、`FurinaPlayerLimiterProcessor.cs`、`FurinaPlayerMultibandProcessor.cs`、`FurinaPlayerSdmModulator.cs`（PCM→DSD 调制与 DoP）、`FurinaPlayerPcmResampler.cs`、`FurinaPlayerConvolutionProcessor.cs`、`ReplayGainScannerService.cs`。
- **VST3 原生宿主**（`FurinaPlayer.Audio.Vst3`）：`Vst3NativeHost.cs`、`Vst3Scanner.cs`、`Vst3Manager.cs` 及完整 VST3 COM 接口封装。

### 3.5 `src\FurinaPlayer.Core\` — 模型、数据库与本地化
- `LibraryDbContext.cs`（EF Core + SQLite）、`LibraryService.cs`、`LibraryIntegrityService.cs`。
- `SettingsService.cs`、`MetadataService.cs`、`AlbumArtService.cs`、`LyricService.cs`、`WallpaperService.cs`、`StreamingService.cs`、`QQMusicAuthHelper.cs`、`CrashReporter.cs`。
- `Loc.cs` + 11 个 `LocData.*.cs` 分块词典：覆盖 **8 语种**（`zh-CN`、`zh-TW`、`en-US`、`fr-FR`、`ru-RU`、`es-ES`、`ja-JP`、`ko-KR`）。

---

## 4. 关键开发注意事项与避坑指南

1. **预编译 `.xbf` 静态资源机制**
   - `FurinaPlayer.UI` 使用编译后的 `.xbf` 二进制界面文件（位于 `ReleasePackage\FurinaPlayer.UI\`），**源码中无独立可编辑 `.xaml` 源文件**。
   - **因此所有界面布局改造、新增控件与样式调整均应在 C# 代码后置（Code-Behind）与自绘控件中完成**；若新增按需挂载的动态子树，切换挂载后务必调用 `UiLocalizer.LocalizeTree(view)`。
   - 切勿删除或覆盖丢失 `ReleasePackage\FurinaPlayer.UI\` 中的 `.xbf` 文件。
2. **WinUI 3 `ScrollViewer` + `MaxWidth` 居中对齐陷阱**
   - 在 `DspPage` 或 `EditorPage` 的子工作台 `ScrollViewer` 中，如果内层容器设置了 `MaxWidth` 且未显式设置 `HorizontalContentAlignment = HorizontalAlignment.Stretch`（或内层 `HorizontalAlignment = HorizontalAlignment.Center`），控件会在宽屏下整体右偏。所有 `DspPage` 子页与 `EditorPage` 的 `"effects"` 页均已修复，后续新增工作台请保持统一规范。
3. **深色专业控件的主题保护**
   - 修改 `LiquidGlassEngine`、`DspPage.RefreshWorkbenchTextContrast` 或 `EditorPage.ApplyEditorContrastToSubtree` 时，必须保持对 `NeoverbWorkbenchControl`、`ParametricEqWorkbenchControl`、`InsightProWorkbenchControl` 的子树跳过逻辑，避免浅色模式下字体/按钮背景被强制改写。
4. **编辑器 WSOLA 与主播放器状态解耦**
   - `EditorPage` 中「独立变速与变调工作台」仅作用于 `EditorViewModel.SpeedRatio` / `PitchSemitones` 与 `Preview.LiveRadius`，禁止回调 `AudioEngine.Instance.SetPlaybackSpeed` 等主播放器接口。
5. **合规与安全红线**
   - 严禁在源码、测试或配置文件中硬编码敏感凭据或匹配 `wx[0-9a-f]{16}` 格式的静态字面量。
   - 音频测试音量必须限制在内部 `1%`（`-40 dB`），严禁修改系统主音量。
   - 未经用户明确指令，严禁擅自向 GitHub 执行 `git push` 或发布 Release。

---

## 5. 近期交付验证基线（2026-12-06）

- **`FurinaPlayerDspTests` (`Release|x64`)**：**256 / 256 通过（Failed: 0）**
- **`FurinaPlayer.csproj` (`Release|x64`)**：**0 错误**
- **`ReleasePackage\FurinaPlayer.exe --capture-pages`**：退出码 `0`，实机验证涵盖首页、DSP 音效/去齿音/Neoverb 收起与展开态、音频编辑器与 Neoverb 空间声场工作台（收起与展开态）、工具箱听力检测、正在播放 Audition DAW 与 PowerPoint 模式。
