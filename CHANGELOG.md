# Changelog

## Unreleased

## 2026.12.30.0

- 修复通过 MSI 升级后，任务栏上的 RDPDesk 图标可能变成空白文件图标的问题（[#7](https://github.com/guowenju/RDPDesk/issues/7)）。如果此前已将旧版快捷方式固定到任务栏，请在升级后取消固定，再从开始菜单重新固定一次。

## 2026.12.26.0

- 修复关闭 RDP 标签页时的内存泄漏，避免反复连接后内存占用持续增长（[#6](https://github.com/guowenju/RDPDesk/issues/6)）。

## 2026.12.4.1

- 修复连接中配置编辑、复制等弹窗被远程画面遮挡的问题。

## 2026.12.4.0

- 首个正式版本，提供 Windows x64 和 ARM64 的 RDP 远程桌面工作区。
- 支持多标签会话、主机与分组管理、配置继承和凭据加密。
- 支持网关、显示、音频、剪贴板及设备重定向配置。
- 提供主题、多语言、运行命令和 GitHub Releases 更新检查。
- 提供 Archive ZIP、Portable ZIP、MSI 及 SHA256 校验文件，MSI 可选择创建桌面快捷方式。
- Archive/MSI 使用用户目录下的 `.vust\RDPDesk` 保存设置与设备配置；Portable 使用程序旁目录，本地偏好和日志使用 LocalAppData。
