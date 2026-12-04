# RDPDesk 开发约定

Windows .NET 10 WPF 项目，仅维护 RDP 功能。保留上游版权、CONTRIBUTORS.md、LICENSE 和第三方声明。

## 结构与构建

- `Source/RDPDesk.sln`：应用、共享库和测试；第一方项目及命名空间使用 RDPDesk。
- `Source/RDPDesk.Setup`、`Scripts`：双架构发布、WiX MSI、ZIP、校验文件和 Release 说明。
- `Source/3rdparty/Dragablz`：修改版第三方源码；保留 LICENSE、NOTICE，避免无关格式化。
- `Source/RDPDesk.Documentation`：关于页的组件署名和许可证，不提供帮助文档。

使用 `Source/global.json` 选定的 SDK、Windows SDK 10.0.22621.0 和 .NET Framework 的 aximp/ildasm/ilasm。

```powershell
Set-Location Source
dotnet build RDPDesk.sln -c Release
dotnet test --project RDPDesk.Tests/RDPDesk.Tests.csproj -c Release
```

完整打包从仓库根目录运行 `./Scripts/Build-Release.ps1`。版本由 `Source/GlobalAssemblyInfo.cs` 控制，两处程序集版本保持一致，并同步 README、CHANGELOG 和发布标签。MSI UpgradeCode 与 ProductCode 派生规则保持稳定。

## 实现要求

- 遵循 MVVM，复用 MahApps 样式、动态主题资源，不向视图代码添加业务逻辑或引入 DI 容器。
- LucideIcons.cs 由 `Scripts/Create-LucideIcons.ps1` 生成，禁止直接编辑。原生 RDP 窗口不得置于逐像素透明、裁剪或动画容器。
- 界面文字使用英文 Strings.resx 和同步的生成访问器；保留现有翻译，批量删除须同步所有语言并检查动态枚举键。
- 保持应用和设置枚举数值、旧 JSON 兼容、主机/组/全局继承顺序，以及凭据、网关和重定向行为。
- Archive/MSI 默认设置与设备配置位于 `%USERPROFILE%\.vust\RDPDesk`，Portable 位于程序旁；本地偏好和日志保留在 `%LocalAppData%\RDPDesk`。策略与自定义路径优先级不变。
- 不操作现有用户数据或凭据，不记录密码，不自动迁移数据。使用 rg 搜索，遵循 Source/.editorconfig 和 .gitattributes。
- 开发输出保持标准 .NET 布局；发行包由原生 apphost 加载 `lib/RDPDesk.dll`，不使用启动钩子或重定位加载器。不得分发系统 mstscax.dll。
- 发行格式为 x64/ARM64 的 Archive ZIP、Portable ZIP、MSI；保留 Licenses，不打包帮助文档。不要重新引入其他协议、诊断工具及其依赖。
- 运行相关构建和回归测试；不自动启动 RDPDesk。用户手动验证界面、真实 RDP 会话和 MSI 安装/升级/卸载，ARM64 需在原生设备验证。
