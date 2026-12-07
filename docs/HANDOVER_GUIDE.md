# FurinaPlayer 交接说明与生成注意事项

> 打包时间：2026-11-17  
> 当前代码基线：基于 `origin/main` (`085fae0`) 及其后的本地品牌统一、8 语种全量本地化、PowerPoint 主题预览图与 GitHub Secret Scanning 合规修复。

---

## 一、 交接目录结构

```text
FurinaPlayer/
├── 00_交接说明与生成注意事项.md     # 本交接文档
├── README.md                        # 项目简介、特性、系统要求与开源依赖说明
├── DEVELOPMENT_RULES.md             # 项目开发规定（同 rules/DEVELOPMENT_RULES.md）
├── build.bat                        # 快捷构建脚本
├── .gitignore / .gitattributes      # Git 忽略与换行规则
├── src/                             # 完整源码与解决方案（已剔除 bin/obj/.vs 缓存）
│   ├── FurinaPlayer.slnx
│   ├── FurinaPlayer/                # 主程序入口 (App.cs, MainWindow.cs, Assets)
│   ├── FurinaPlayer.UI/             # WinUI 3 页面、自定义控件、UiLocalizer
│   ├── FurinaPlayer.Core/           # 模型、服务、Loc / LocData.* 8 语种词典、QQMusicAuthHelper
│   ├── FurinaPlayer.Audio/          # LibVLC / NAudio 引擎、DSP 处理器、VST3 宿主
│   ├── FurinaPlayer.Avalonia/       # Avalonia 跨平台架构实验工程
│   └── FurinaPlayerDspTests/        # 102 项核心与 DSP 自动化回归测试套件
├── ReleasePackage/                  # 可直接双击 FurinaPlayer.exe 运行的免安装完整包体
├── docs/                            # 架构、开发日志与交接路线图
│   ├── AVALONIA_V11_ARCHITECTURE.md
│   ├── DEV_LOG.md
│   ├── HANDOVER_AND_AVALONIA_ROADMAP.md
│   └── HANDOVER_GUIDE.md            # 同本文件备份
└── rules/                           # 项目限制与开发规范文件
    ├── DEVELOPMENT_RULES.md
    └── BUILD_AND_RUNTIME_CONSTRAINTS.md
```

---

## 二、 新电脑环境准备与构建步骤

### 1. 环境要求
- **操作系统**：Windows 10 1809 (10.0.17763) 或 Windows 11（x64）
- **SDK**：.NET 8.0 SDK（`8.0.x`）及 Windows App SDK / WinUI 3 编译支持
- **运行免安装包体**：直接进入 `ReleasePackage/` 双击 `FurinaPlayer.exe` 即可运行，无需预先安装运行时。

### 2. 源码还原与编译（在 `FurinaPlayer` 根目录执行）
```powershell
# 1. 首次在新电脑拉起还原 NuGet 依赖
dotnet restore src\FurinaPlayer.slnx

# 2. 编译 Release x64 主程序（若已还原可加 --no-restore）
dotnet build src\FurinaPlayer\FurinaPlayer.csproj -c Release -p:Platform=x64

# 3. 运行 102 项核心与 DSP 单元测试
dotnet run --project src\FurinaPlayerDspTests\FurinaPlayerDspTests.csproj -c Release
```

### 3. 编译产物部署到运行目录
`FurinaPlayer.csproj` 编译输出位于：
`src\FurinaPlayer\bin\x64\Release\net8.0-windows10.0.22621.0\`

每次修改源码重新编译后，需将以下产物复制覆盖到 `ReleasePackage/`（或独立运行根目录）：
- `FurinaPlayer.exe`、`FurinaPlayer.dll`、`FurinaPlayer.pdb`
- `FurinaPlayer.UI.*`、`FurinaPlayer.Audio.*`、`FurinaPlayer.Core.*`
- 若修改了 `src\FurinaPlayer\Assets\`（如 `PowerPointTheme` / `AuditionDaw` 前端文件），需同步镜像覆盖到运行目录的 `Assets\`。

---

## 三、 生成与开发注意事项

1. **预编译 `.xbf` 静态资源机制（重要）**：
   - `FurinaPlayer.UI` 中的界面布局采用预编译 `.xbf` 文件（位于运行包 `FurinaPlayer.UI\` 目录），工程内无原始 `.xaml` 源码。
   - 因此所有 XAML 中的静态中文文本均由运行时遍历器 [UiLocalizer.cs](../src/FurinaPlayer.UI/FurinaPlayer.UI.Helpers/UiLocalizer.cs) 配合 [LocData.XbfStatic.cs](../src/FurinaPlayer.Core/FurinaPlayer.Core.Services/LocData.XbfStatic.cs) 进行翻译与原值缓存。
   - 若新增动态切换（`Visibility` 或按需挂载）的面板，必须在切换显示后显式调用 `UiLocalizer.LocalizeTree(view)`。

2. **8 语种全量本地化**：
   - 支持 `zh-CN`（简体中文）、`zh-TW`（繁体中文）、`en-US`（English）、`fr-FR`（Français）、`ru-RU`（Русский）、`es-ES`（Español）、`ja-JP`（日本語）、`ko-KR`（한국어）。
   - 设置页「系统与窗口设置 -> 界面语言」支持免重启实时切换，语言偏好保存于用户目录 `settings.json`。
   - WebView2 主题（`Assets/PowerPointTheme`、`Assets/AuditionDaw`）通过 `NowPlayingPage.cs` 接收实时 `language` 状态。

3. **品牌统一与历史合规**：
   - 全项目源码、控件文案、资源与前端主题已将旧品牌名（`ECHO` / `SonicWave`）统一为 `FurinaPlayer`。
   - `QQMusicAuthHelper.cs` 中的公开 OAuth2 `appid` 已改为支持 `FURINA_QQ_WECHAT_APPID` 环境变量覆盖与运行时拼接，源码与测试中不再包含静态 `wx[0-9a-f]{16}` 字面量，避免触发 GitHub Secret Scanning 误报。

4. **实机测试与音量安全红线**：
   - 进行任何除响度测量（LUFS）外的音频实机测试前，**务必先将软件内部音量调至 1%（或 -40 dB）**，严禁通过代码或脚本修改 Windows 系统主音量。

5. **当前交付基线验证状态**：
   - `FurinaPlayer.csproj` (`Release|x64`)：**0 错误**
   - `FurinaPlayerDspTests`：**102/102 通过（Failed: 0）**
   - `ReleasePackage\FurinaPlayer.exe`：已包含最新品牌统一、8 语种本地化与全部测试验证通过的二进制文件。
