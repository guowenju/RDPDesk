# RDPDesk

![RDPDesk](Images/RDPDesk_128x128.png)

**2026.12.26.0** · [下载](https://github.com/guowenju/RDPDesk/releases) · [反馈](https://github.com/guowenju/RDPDesk/issues)

RDPDesk 基于 BornToBeRoot 和贡献者开发的 [NETworkManager](https://github.com/BornToBeRoot/NETworkManager) 裁剪而来，仅专注 Windows RDP 远程桌面。支持多标签会话、主机与分组管理、配置继承、凭据加密、主题和多语言。

## 运行与数据

需要对应架构的 [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)。提供 Windows x64、ARM64 的三种发行格式：

| 格式 | 使用方式 | 默认设置与设备配置目录 |
| --- | --- | --- |
| MSI | 安装，桌面快捷方式可选，默认勾选 | `%USERPROFILE%\.vust\RDPDesk\` |
| Archive ZIP | 解压运行 | `%USERPROFILE%\.vust\RDPDesk\` |
| Portable ZIP | 解压到可写目录运行 | 程序旁的 `RDPDesk\` |

设置和设备配置分别位于 `Settings`、`Profiles` 子目录。本地路径偏好与日志保存于 `%LocalAppData%\RDPDesk`。支持管理员策略和非便携模式的自定义路径；不自动迁移上游配置。

关于页可检查 GitHub Releases 更新，设置中可启用启动检查和预发布版本检查。更新需要手动下载、安装。

## 构建与发布

Windows 开发环境：`Source/global.json` 指定的 .NET SDK、Windows SDK 10.0.22621.0，以及 .NET Framework 工具 `aximp`、`ildasm`、`ilasm`。

在项目根目录运行：

```powershell
.\Scripts\Build-Release.ps1
```

脚本完成构建、测试、双架构 ZIP/MSI 打包和 SHA256 校验，结果位于 `artifacts/rdpdesk-版本-时间-编号/release/`。GitHub Actions 支持手动构建；推送与程序集版本一致的标签（如 `v2026.12.26.0`）可发布 Release。

## 开源许可

本项目采用 [GPL v3](LICENSE)，保留上游版权及[贡献者署名](CONTRIBUTORS.md)。RDPDesk 修改版发布日期为 **2026-12-26**，由本仓库独立维护。第三方组件许可保存在 `Source/RDPDesk.Documentation/Licenses`，随程序分发于 `Licenses`，可从关于页查看。Dragablz 的来源与修改声明见其 [NOTICE](Source/3rdparty/Dragablz/NOTICE)。
