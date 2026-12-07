# FurinaPlayer 开发限制与运行规范汇总

本文件汇总 FurinaPlayer 项目的核心开发规范、测试安全红线与构建发布约束，供接手开发与自动化辅助工具严格遵守。

## 1. 音频测试音量安全红线（来自 `DEVELOPMENT_RULES.md`）
- **强制低音量测试**：除“响度（LUFS）”测量类测试外，凡涉及音频播放、预览或自动化回归，**必须先将软件内部播放音量降至 1%（或 -40 dB）**。
- **严禁修改系统音量**：任何脚本、测试或代码**严禁修改 Windows 系统主音量或声卡硬件音量**，仅允许在播放器应用内部或解码器内部进行安全衰减。

## 2. GitHub 同步与发布限制
- **未授权禁止推送**：未经明确指令，严禁擅自向 GitHub 执行 `git push` 或打包发布 Release。
- **秘密扫描合规**：禁止在源码、注释、测试或配置文件中直接写入匹配密钥正则的字面量（如 `wx[0-9a-f]{16}`）；OAuth 公开参数或凭证应通过环境变量或运行时组装方式处理。
- **哈希与产物一致性**：修改源码并构建后，需同步更新运行目录的二进制文件（`.exe`、`.dll`、`.pdb`）及 `Assets/` 静态资源，确保运行包体与源码一致。
- **部署前自动清理残留进程**：每次向 `ReleasePackage` 部署 FurinaPlayer 编译产物前，需自动检测并关闭后台残留的 `FurinaPlayer` 进程（`Get-Process -Name "FurinaPlayer" -ErrorAction SilentlyContinue | Stop-Process -Force`），防止文件占用导致覆盖失败。

## 3. 多子智能体与后台任务约束（开发工作流参考）
- **Shell 环境**：Windows 下优先使用 PowerShell 7（`pwsh`）执行构建与自动化脚本。
- **并发上限**：并行拆分子智能体协同开发时，同时活跃的子智能体数量上限为 **10 个**。
- **后台任务超时控制**：常规后台任务建议设置 **5 分钟**超时监控；编译构建、依赖下载与大批量文件同步等长耗时任务豁免截断。

## 4. 工程结构与 `.xbf` 修改限制
- `FurinaPlayer.UI` 依赖运行目录下的预编译 `.xbf` 文件加载页面结构，**切勿删除 `ReleasePackage/FurinaPlayer.UI/` 中的 `.xbf` 资源文件**。
- 修改任何 UI 文本时，需同步维护 `FurinaPlayer.Core.Services.LocData.*` 中的 8 语种词条（`zh-CN`, `zh-TW`, `en-US`, `fr-FR`, `ru-RU`, `es-ES`, `ja-JP`, `ko-KR`）。
