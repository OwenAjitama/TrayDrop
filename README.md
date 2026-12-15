<p align="center"><img src="docs/images/traydrop-logo.png" width="120" alt="TrayDrop logo"></p>
<h1 align="center">TrayDrop</h1>
<p align="center">拖进屏幕边缘，随时取用。为跨窗口拖放准备的 Windows 文件暂存栏。</p>
<p align="center">
  <a href="https://github.com/OwenAjitama/TrayDrop/releases/latest"><strong>下载 Windows 版</strong></a> ·
  <a href="https://apps.microsoft.com/detail/9nv3dfq8d914">Microsoft Store</a> ·
  <a href="docs/README.en.md">English</a> ·
  <a href="LICENSE">MIT</a>
</p>

**接手维护或修改代码？** 直接看 [开发与 Agent 交接](#agent-handoff)，按任务定位源码和验证步骤。

## 截图

<p align="center"><img src="docs/images/tray-states.png" width="760" alt="TrayDrop 界面截图，左侧为空托盘，右侧已暂存文件"></p>

[查看外观设置截图](docs/images/settings-appearance.png) · [查看文件暂存流程图](docs/images/workflow.png)

## 安装

支持 Windows 10 1809（内部版本 17763）及更新版本，包括 Windows 11。在 **设置 → 系统 → 关于 → 系统类型** 中查看处理器架构，再到 [GitHub Releases](https://github.com/OwenAjitama/TrayDrop/releases/latest) 选取相应文件。

| 架构 | 适用电脑 | 下载文件 |
| --- | --- | --- |
| x64 | 常见的 64 位 Intel / AMD 电脑 | `windows-x64-setup.exe` 或 `windows-x64-zip.zip` |
| ARM64 | Windows on Arm 电脑 | `windows-arm64-setup.exe` 或 `windows-arm64-zip.zip` |
| x86 | 32 位 Windows | `windows-x86-setup.exe` 或 `windows-x86-zip.zip` |

双击 **EXE** 安装。安装器会添加开始菜单快捷方式，可从 Windows 的已安装应用列表卸载。**ZIP** 版需要完整解压，再运行目录中的 `TrayDrop.exe`。两种 GitHub 发行包都内置 .NET 和 Windows App SDK 运行时。

EXE 安装器提供 21 种语言，默认匹配 Windows 显示语言，也可以在安装时手动选择。应用和 MSIX 的 Windows 显示名称按系统的「国家或地区」选择，中国大陆为 **TrayDrop 暂寄**，其他地区为 **TrayDrop**。

GitHub 安装包尚未做 Authenticode 签名，Windows 可能显示 SmartScreen 提示。Release 附有 `SHA256SUMS.txt`，可用 PowerShell 的 `Get-FileHash` 核对完整性。需要应用内自启动开关时，请使用 Microsoft Store 版。

## 使用

1. 点击屏幕边缘的浮标，或按 **Ctrl + Alt + T** 打开托盘。
2. 将文件或文件夹拖入托盘，或在文件资源管理器中选中后按 **Ctrl + Alt + S**。开启剪贴板监控后，也可在资源管理器复制文件来暂存。暂存记录引用原始路径，移除记录时原文件仍留在原位。
3. 把文件拖进其他窗口，或按 **Ctrl + Alt + C** 将有效项目复制到剪贴板。需要另存整批文件时，可以导出到文件夹或 ZIP。

- **固定与检索**。将常用文件固定在列表顶部。支持搜索、筛选、多选、分组和排序。
- **适配桌面**。可调整浮标边缘、展开尺寸、快捷键和多显示器定位，支持浅色和深色外观。在「设置 → 外观 → 显示语言」可跟随 Windows，或选择简体中文、繁体中文、英语、德语、法语、西班牙语、俄语、乌克兰语、韩语、日语、葡萄牙语（巴西）、意大利语、荷兰语、波兰语、土耳其语、印度尼西亚语、越南语、泰语、阿拉伯语、印地语和孟加拉语。重启 TrayDrop 后生效。
- **在局域网取用**。可手动开启只读 WebDAV，以密码从同一网络的浏览器或文件管理器访问暂存项。服务默认关闭，使用 HTTP，请仅在信任的局域网启用。

<a name="agent-handoff"></a>

## 开发与 Agent 交接

**接手时先读这段，再按任务读表中对应的文件和方法。** TrayDrop 是常驻 Windows 的跨窗口文件中转栏。用户把文件或文件夹暂放到屏幕边缘，切换窗口后再拖出、复制或导出。常驻入口是边缘浮标和通知区域图标，首次启动会显示欢迎引导。项目使用 C#、.NET 8、WinUI 3/XAML 和 Win32 互操作。源码版本为 `0.3.0`，MSIX 清单版本为 `0.3.0.0`。[查看本次更新](docs/release-v0.3.0.md)。

### 按任务找代码

| 要改什么 | 从哪里开始 |
| --- | --- |
| 启动、单实例、欢迎引导、自动收起、退出 | [App.xaml.cs](App.xaml.cs) 的 `OnLaunched`、`CollapseIfPointerIsAway`、`ExitApplication`。通知区域图标及菜单看 [TrayIconService.cs](Services/TrayIconService.cs)，引导界面看 [WelcomeWindow.xaml](Views/WelcomeWindow.xaml)。 |
| 浮标、动画、停靠、多屏、缩放 | [EdgeTrayWindow.xaml.cs](Views/EdgeTrayWindow.xaml.cs) 的 `Expand`、`Collapse` 和 `FinishDockDragAt`。[TrayDisplayLayout.cs](Services/TrayDisplayLayout.cs) 计算各显示器上的窗口位置，[EdgeIndicatorService.cs](Services/EdgeIndicatorService.cs) 管理多屏浮标。 |
| 拖入、拖出、图标和预览 | 在 `EdgeTrayWindow.xaml.cs` 搜 `AddStorageItemsToTrayAsync`、`OnTrayItemDragOutStarting`、`LoadThumbnailAsync`、`ShowPreviewAsync`。模型见 [TrayItem.cs](Models/TrayItem.cs)。 |
| 搜索、排序、分组、多选、固定、删除和导出 | 在 `EdgeTrayWindow.xaml.cs` 搜 `RefreshVisibleItems`、`ApplyCurrentSort`、`OnTogglePinClicked`、`OnDeleteSelectedItemsClicked`、`OnExportZipClicked`、`OnExportFolderClicked`。`_trayItems` 是主列表，`_visibleTrayItems` 和 `_visibleTrayRows` 用于显示。 |
| 全局快捷键、资源管理器选区、剪贴板 | 在 `EdgeTrayWindow.xaml.cs` 搜 `RegisterConfiguredHotkeys`、`CaptureExplorerSelectionAsync`、`ProcessClipboardFilesAsync`、`CopyTrayItemByIndexAsync`。设置界面在 [SettingsWindow.xaml](Views/SettingsWindow.xaml) 及其 [代码后置](Views/SettingsWindow.xaml.cs)。 |
| 设置、旧数据兼容、语言、列表恢复 | [AppSettings.cs](Models/AppSettings.cs) 定义默认值和 `Clone`，[AppSettingsService.cs](Services/AppSettingsService.cs) 负责 `Sanitize`、保存与通知，[TrayItemPersistenceService.cs](Services/TrayItemPersistenceService.cs) 负责列表 JSON，[LocalizationService.cs](Services/LocalizationService.cs) 负责按语言读取嵌入式文案；维护翻译时同步更新 Localization 目录。 |
| 局域网访问 | [LanWebDavService.cs](Services/LanWebDavService.cs) 管理监听、身份验证和只读访问，从持久化列表读取可用条目。配置在「局域网访问」设置页。 |
| 打包、版本、自启动 | [TrayDrop.csproj](TrayDrop.csproj)、[Package.appxmanifest](Package.appxmanifest)、[Build-Release.ps1](scripts/Build-Release.ps1)、[TrayDrop.iss](scripts/TrayDrop.iss) 和 [launchSettings.json](Properties/launchSettings.json)。 |

### 修改时需要保留的行为

- **原文件与列表**。暂存原始路径，按不区分大小写的路径去重。删除卡片只变更列表。源文件移动或删除后保留缺失记录，拖出与复制时检查来源。固定状态随列表保存，固定项排在顶部。
- **本地数据**。非打包版使用 `%LOCALAPPDATA%\TrayDrop`，MSIX 版使用 `ApplicationData.Current.LocalFolder`。`settings.json` 保存偏好，`tray-items.json` 保存路径、固定状态和手动顺序等。两者使用临时文件再替换，改字段时检查旧 JSON 的默认值与迁移逻辑。[AppDataDirectory.cs](Services/AppDataDirectory.cs)
- **与其他工具交换文件**。本机使用 Windows 文件拖放或剪贴板文件项。默认 `Ctrl+Alt+T` 切换托盘显示，`Ctrl+Alt+C` 复制有效项目，`Ctrl+Alt+S` 暂存资源管理器选中项，`Ctrl+Alt+1` 到 `Ctrl+Alt+9` 复制当前可见列表的对应项。开启文件剪贴板监控后，由剪贴板变化触发暂存，选区快捷键停用。
- **浮标与面板**。多屏浮标模式为其他显示器提供入口，共用一个面板和暂存列表。搜索、菜单和拖放期间有自动收起保护。改窗口几何时检查各屏 DPI、工作区和负坐标。改 Win32 调用时考虑 x86，`46628a9` 修复过窗口样式读写在 32 位 Windows 上的问题。
- **局域网访问**。默认关闭，开启后随应用运行提供 HTTP 只读访问。默认端口 `17880`，浏览器入口为 `/`，WebDAV 客户端入口为 `/tray/`。使用设置页密码认证，用户名任意。已认证客户端可浏览已暂存文件夹的内容。

### 本地构建和验证

在 Windows 仓库根目录使用 .NET 8 或更新版本的 SDK。目标框架为 `net8.0-windows10.0.19041.0`，声明的最低系统版本为 Windows 10 1809。首次构建可先克隆仓库，再编译 x64 非打包版。

```powershell
git clone https://github.com/OwenAjitama/TrayDrop.git
cd TrayDrop
dotnet build .\TrayDrop.csproj -c Debug -r win-x64 -p:Platform=x64 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true -p:PublishProfile= --nologo
```

生成 `bin/x64/Debug/net8.0-windows10.0.19041.0/win-x64/TrayDrop.exe`，运行此 Debug 产物需要本机 .NET 8 Desktop Runtime。若已有 TrayDrop 在运行，先从通知区域菜单退出，单实例机制会让第二个进程退出。此命令已成功构建，首次构建出现过 `PRI257` 默认资源语言警告（`zh-Hans`）。

当前以手动回归为主，按改动选择验证项：

- **托盘和文件**。重复拖入同一路径，固定并搜索一项，拖出或复制文件，重启后核对列表。移动测试文件后重启检查缺失状态，移除卡片后确认原件仍在。
- **浮标和设置**。检查左、右、顶部的展开、收起和停靠；多屏改动同时检查主屏、指针所在屏幕及不同 DPI。修改设置后重启确认值恢复并生效。
- **局域网和打包**。用测试条目验证默认关闭、开启后可经认证浏览和下载、关闭后停止监听。改动原生窗口调用时覆盖 x86，改动自启动或包标识时使用 MSIX 验证。

### 发布与历史

GitHub 发行包自带运行时。发布脚本使用 PowerShell 7，生成安装器还需要 [Inno Setup 6.5+](https://jrsoftware.org/isinfo.php)。

```powershell
# 生成 x64 ZIP
.\scripts\Build-Release.ps1 -Architecture x64 -ZipOnly

# 生成 x64 安装器和 ZIP
.\scripts\Build-Release.ps1 -Architecture x64 -InnoCompiler 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
```

发行文件和 `SHA256SUMS.txt` 位于 `artifacts/github/<版本>/`。省略 `-Architecture` 会处理 x64、ARM64、x86。Microsoft Store 使用 MSIX，应用内自启动依赖清单的 `StartupTask`。发版时核对项目版本与 MSIX 四段版本，保留包身份和对应渠道配置。

- **核心功能**。`6b00a5d` 合并浮标与展开界面，`c4c817d` 加入列表恢复和缺失状态，`7262c84` 完成拖出。
- **后续改动**。`6b6e0ed` 涉及多屏、单实例和快捷键，`d313146` 加入只读 WebDAV，`a28c4cb` 与 `1ab31e2` 加入固定及视觉状态，`fe222eb` 准备开源发布，`46628a9` 修复 x86 窗口样式调用。
- **附加资料**。[v0.2.1 发布说明](docs/release-v0.2.1.md) 可查发行文件。[开发计划](DEVELOPMENT_PLAN.md) 与 [Store 检查清单](STORE_RELEASE_CHECKLIST.md) 含早期阶段和版本设想，当前行为以源码与清单为准。`bin/`、`obj/`、`artifacts/` 和 `AppPackages/` 是构建或打包产物，`portfolio/` 是独立展示资料。

## 反馈

可通过 [GitHub Issues](https://github.com/OwenAjitama/TrayDrop/issues) 报告问题。请附上 Windows 版本、TrayDrop 版本、安装类型和复现步骤，提交截图前请检查文件名和路径。

TrayDrop 由 Owen Junwei Wen 开发，采用 [MIT 许可证](LICENSE)。
