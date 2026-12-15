# TrayDrop 0.3.0

这次更新集中改进多屏停靠、浮标和面板之间的切换、文件操作和本地化。已有的暂存文件和设置会随原安装保留。

## 中文

### 多屏与托盘交互

- 托盘记住停靠的显示器。跨屏拖动后，展开和收起都留在对应屏幕。定位支持左右、上下、错位排列和各屏不同缩放比例，显示器拔插或布局变化时也会更新可用位置。
- 设置新增「在所有屏幕上同时显示托盘」。每块屏幕都能显示浮标。点击任意浮标，或将文件拖到上面，都会在该屏幕打开同一个托盘，使用同一份暂存列表。
- 收起按钮移到托盘的停靠边缘，箭头朝向浮标。面板以浮标中心展开。靠近工作区角落时，收起箭头沿边对准浮标，工具栏、拖动把手和空状态内容保持居中。
- 扩大顶部拖动区域，改进拖动时的贴边判断和跨屏时的鼠标捕获恢复。面板四边和四角均可调整尺寸。
- 修复展开首帧浮标跳到面板左上角、拖动时出现矩形外框，以及侧边浮标圆角左右不对称的问题。
- 可设置离开托盘且当前操作结束后延时收起，或只在手动点击时收起。

### 外观、操作与设置

- 支持纯色、亚克力、薄亚克力、云母和云母 Alt。默认采用云母 Alt，设置中仍可切换。展开、失焦及收起时沿用所选材质，系统无法使用该材质时会跟随系统主题使用纯色。
- 优化空状态和添加文件入口、搜索与类型筛选、批量选择和导出。导出支持 ZIP 或文件夹，并提供进度、结果和打开所在位置的入口。从暂存列表移除文件后可撤销。
- 优化键盘导航和快捷键录制，改善快捷键冲突提示。外观、托盘位置和尺寸可以分别恢复默认，局域网端口设置也增加了校验与状态反馈。

### 语言与区域

- 应用和 EXE 安装器支持 21 种语言。除了简体中文、繁体中文、英语、德语、法语、西班牙语、俄语、乌克兰语、韩语和日语，本版支持葡萄牙语（巴西）、意大利语、荷兰语、波兰语、土耳其语、印度尼西亚语、越南语、泰语、阿拉伯语、印地语和孟加拉语。
- 阿拉伯语支持从右往左的界面布局。安装器默认匹配 Windows 显示语言，也可手动选择。应用内语言在「设置 → 外观 → 显示语言」切换，重启后生效。
- 文件预览日期随应用所选语言格式显示。选择「跟随 Windows」时使用 Windows 区域格式。局域网页面和错误提示随应用语言切换，并统一了法语的托盘术语。
- 应用和 MSIX 的系统显示名称按 Windows 地区设置决定。中国大陆显示「TrayDrop 暂寄」，台湾、香港、澳门、新加坡和其他地区显示「TrayDrop」。

## English

### Multi-monitor docking and tray controls

- The tray remembers its docked monitor and opens or collapses on the correct screen after a move. Placement adapts to displays arranged above, below, beside or offset from one another, to mixed DPI, and to monitor layout changes.
- The optional **Show the tray on all displays** setting adds a handle on every screen. Open or drop files onto any handle to use the same tray and staged file list on that screen.
- The collapse arrow now sits on the docked edge and points toward its handle. The panel opens around the handle, and the arrow tracks it near a screen corner while the toolbar, grip and empty state remain centered.
- The wider drag grip, improved docking preview and pointer capture recovery make moving the tray more reliable. Resize the tray from any edge or corner.
- Fixed an opening-frame flash that drew the handle at the panel’s top left, an unwanted rectangular outline during movement, and asymmetric handle corners.
- Set an auto-collapse delay once the pointer leaves and the current operation is finished, or choose manual collapse.

### Appearance and file workflows

- Choose Solid, Acrylic, Thin Acrylic, Mica or Mica Alt. Mica Alt is the default. The chosen material applies to the open, inactive and collapsed tray, with a theme-aware solid fallback when needed.
- Improved the empty state, Add files action, search, file-type filters, multi-selection and ZIP/folder export. Exports report progress and results and offer a way to open their destination. Removing a staged entry can be undone.
- Improved keyboard navigation, shortcut recording and conflict feedback, appearance and placement resets, and LAN settings validation and status.

### Languages and regional display

- The app and EXE installer support 21 languages, including Simplified and Traditional Chinese. The expanded set adds Brazilian Portuguese, Italian, Dutch, Polish, Turkish, Indonesian, Vietnamese, Thai, Arabic, Hindi and Bengali.
- Arabic supports right-to-left layout. The installer detects the Windows display language and offers a language picker. App language changes take effect after restarting TrayDrop.
- File preview timestamps follow the selected app locale, or the Windows regional format in **Follow Windows** mode. LAN pages and error messages are localized, and French tray terminology is consistent.
- The installed display name is **TrayDrop 暂寄** in mainland China and **TrayDrop** elsewhere, including Taiwan, Hong Kong, Macau and Singapore.

## Downloads

| Architecture | Installer | Standalone ZIP |
| --- | --- | --- |
| x64 | `TrayDrop-0.3.0-windows-x64-setup.exe` | `TrayDrop-0.3.0-windows-x64-zip.zip` |
| ARM64 | `TrayDrop-0.3.0-windows-arm64-setup.exe` | `TrayDrop-0.3.0-windows-arm64-zip.zip` |
| x86 | `TrayDrop-0.3.0-windows-x86-setup.exe` | `TrayDrop-0.3.0-windows-x86-zip.zip` |

需要 Windows 10 1809 或更新版本。可运行 EXE 安装，或完整解压 ZIP 后运行 `TrayDrop.exe`。GitHub 下载附有 `SHA256SUMS.txt`。应用内开机启动开关适用于 Microsoft Store 版。

Requires Windows 10 version 1809 or later. Run the installer or extract the entire ZIP and start `TrayDrop.exe`. GitHub downloads include a `SHA256SUMS.txt` file. The in-app startup switch is available in the Microsoft Store edition.
