# TrayDrop — Microsoft Store Listing Draft

> Draft for Partner Center. Verify character limits, reserved name, pricing, markets, age rating, support contact, and privacy-policy URL before submission.

## App name

| Intended audience | Store listing locale | Product name |
| --- | --- | --- |
| 中国大陆 | `zh-CN` or `zh-Hans-CN` | **TrayDrop 暂寄** |
| 台湾 | `zh-TW` or `zh-Hant-TW` | **TrayDrop** |
| 香港 | `zh-HK` or `zh-Hant-HK` | **TrayDrop** |
| 澳门 | `zh-MO` or `zh-Hant-MO` | **TrayDrop** |
| 新加坡 | `zh-SG` or `zh-Hans-SG`, and `en-SG` | **TrayDrop** |
| Worldwide default and all other listings, including generic Chinese and French | `en-US` default, `zh-Hans`, `zh-Hant`, `fr-FR`, and all others | **TrayDrop** |

In Partner Center, verify that both names are reserved under the same product. Select the matching **Product name** for each listing. Keep the worldwide default and generic Chinese listings at **TrayDrop**. Store listing names are selected by listing locale, and the list of markets controls availability. Preview the Chinese mainland, Taiwan, Hong Kong, Macau, and Singapore storefronts before publishing. If a shared listing can appear outside mainland China, select **TrayDrop** for that listing. The installed MSIX resolves its name using the Windows country or region.

[Store listing names](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/add-and-edit-store-listing-info)

## Short Chinese description

把文件临时放在屏幕边缘，随时搜索、预览并拖出到需要的位置。

## Long Chinese description

TrayDrop 是一款轻量的 Windows 文件暂存与拖放中转工具。

把文件或文件夹拖到屏幕边缘的浮标，即可把它们作为本地引用临时收进 TrayDrop。需要使用时，悬停展开托盘，搜索、筛选或预览项目，再将一个或多个文件拖出到桌面、文件资源管理器或支持标准文件拖放的应用。

TrayDrop 不会把文件上传到云端，也不会移动或删除原文件。移除卡片只会从 TrayDrop 列表中移除该引用。列表和设置保存在当前设备的应用本地数据中；如果原文件被移动或删除，TrayDrop 会保留卡片并提示源文件不可用。

应用以安静的边缘浮标和通知区域图标运行，可停靠在屏幕左侧、右侧或顶部，并提供主显示器或鼠标所在显示器的基础显示策略。可选的开机启动功能使用 Windows 启动任务机制，并始终以系统报告的实际状态为准。

适合需要在文件资源管理器、浏览器上传区、聊天工具和工作应用之间频繁中转文件的用户。

## Short English description

A lightweight Windows edge tray for temporarily holding, finding, previewing, and dragging local files.

## Long English description

TrayDrop is a lightweight local file transfer tray for Windows.

Drag files or folders to the floating handle at the edge of your screen to keep temporary references in one convenient place. When you need them, hover to open TrayDrop, search, filter, or preview your items, then drag one or several files to the Desktop, File Explorer, or another app that accepts standard Windows file drops.

TrayDrop does not upload your files, move them, or delete the originals. Removing a card only removes its reference from TrayDrop. Your tray list and settings are stored locally in the app's data on your device. If a source file is moved or deleted, TrayDrop keeps the card and clearly marks the source as unavailable.

TrayDrop runs quietly as an edge handle and notification-area utility. It supports left, right, and top docking, plus a basic choice between the primary display and the display under the mouse pointer. Optional startup-on-login uses the Windows StartupTask mechanism and reports the real status provided by Windows.

TrayDrop is designed for people who frequently move files between File Explorer, browser upload areas, chat tools, and work apps.

## Feature bullet list

- Temporarily hold local file and folder references without copying the original data
- Persistent tray list with missing-source detection
- Search, type filtering, and sorting
- Image and text preview, plus metadata for other file types
- Multi-selection with select-all and clear-selection actions
- Copy-based drag-out using standard Windows storage items
- Automatic tray collapse during drag-out
- Left, right, and top edge docking
- Notification-area menu and optional startup on login
- Basic primary-display and pointer-display strategies
- Local-only operation with no account, cloud sync, analytics, or advertising

## Suggested keywords

### Chinese

`文件暂存`, `文件中转`, `拖拽`, `效率工具`, `文件托盘`, `临时文件`, `多选`, `文件管理`, `TrayDrop`, `暂寄`

### English

`file tray`, `drag and drop`, `file transfer`, `temporary files`, `productivity`, `edge tray`, `file staging`, `multi-select`, `local files`, `TrayDrop`

## Suggested screenshots list

### Version 0.3.0 screenshot routing

Retain the existing desktop screenshots and their order. The previous upload sets are [Simplified Chinese](portfolio/Store-Minimal/zh-CN/Upload) and [English](portfolio/Store-Minimal/en-US/Upload). Use the Simplified Chinese set only on the mainland China listing. Reuse the English set for Taiwan, Hong Kong, Macau, Singapore, French and other listings, including the worldwide fallback and any Chinese listing shared across markets.

### Version 0.3.0 update notes

#### 简体中文

- 修复多屏停靠。托盘记住所在显示器，自适应上下、左右、错位排列和不同缩放。可开启「在所有屏幕上同时显示托盘」，从任一屏幕的浮标访问同一份暂存文件。
- 收起箭头沿停靠边缘对准浮标。展开和收起从浮标原位过渡，修复首帧闪现、拖动矩形外框和浮标圆角不对称。改进跨屏拖动、四边和四角缩放，并可选择延时收起或仅手动收起。
- 默认采用云母 Alt，也可选择云母、亚克力、薄亚克力或纯色。展开、失焦和收起时均应用选定材质，必要时跟随系统主题回退到纯色。
- 优化搜索、筛选、多选、文件暂存和 ZIP／文件夹导出。增加导出反馈和位置入口，可撤销从托盘移除的操作。改进快捷键录制、冲突提示、键盘导航和局域网设置。
- 应用和 EXE 安装器支持 21 种语言，包含繁体中文。新增巴西葡萄牙语、意大利语、荷兰语、波兰语、土耳其语、印尼语、越南语、泰语、阿拉伯语、印地语和孟加拉语。阿拉伯语支持从右向左布局。
- 文件预览日期和局域网提示跟随应用语言，统一法语托盘术语。Windows 显示名称按地区选择，中国大陆显示「TrayDrop 暂寄」，其他地区显示「TrayDrop」。

#### English

- Docking remembers the correct display across mixed DPI, rearranged screens and monitor changes. An optional handle on each display opens the same shared tray and file list.
- The collapse arrow now aligns with the handle. Fixed the first-frame flash, unwanted drag outline and uneven handle corners. Improved cross-screen dragging, eight-way resizing and delayed or manual collapse.
- Mica Alt is the default. Choose Mica, Acrylic, Thin Acrylic or Solid. The selected material also applies when the tray is inactive or collapsed, with a theme-aware solid fallback.
- Improved search, filters, selection, file capture and ZIP/folder export. Exports provide progress and a link to the destination. You can undo removing staged items. Shortcut recording, conflict feedback, keyboard navigation and LAN settings are clearer.
- The app and EXE installer support 21 languages. Newly covered: Brazilian Portuguese, Italian, Dutch, Polish, Turkish, Indonesian, Vietnamese, Thai, Arabic, Hindi and Bengali. Arabic supports right-to-left layout.
- Preview dates and LAN messages respect your selected language. French tray terminology is consistent. Windows uses the regional name in mainland China and TrayDrop everywhere else.

### Existing screenshot coverage

1. First-run welcome window with TrayDrop branding.
2. Empty expanded edge tray with the product logo.
3. Tray containing image, document, PDF, audio, text, and folder cards.
4. Multi-selection state with selected count and actions.
5. Search and type-filter experience.
6. Image or text preview panel.
7. Dragging selected files toward File Explorer, with copy behavior explained in the caption.
8. Settings page showing docking, size, display strategy, startup, and help.
9. A composed left/right/top docking overview using real screenshots only.

## Suggested category

**Productivity**  
Alternative if Partner Center taxonomy differs: **Utilities & tools**.

## Notes for certification reviewers

- TrayDrop is a packaged WinUI 3 desktop utility and declares `runFullTrust` for its desktop process.
- On launch, the app normally appears as a narrow handle at the selected screen edge and as a notification-area icon; this is expected behavior, not a failed launch.
- Hover over the edge handle or choose **显示 TrayDrop** from the notification-area menu to open the tray.
- Use the notification-area menu item **退出** to terminate the app completely.
- The optional startup task is disabled by default. Its internal TaskId is retained for upgrade compatibility. Windows displays `TrayDrop 暂寄` for region `CN` and `TrayDrop` elsewhere.
- Drag-in and drag-out tests require accessible local test files. Drag-out requests **Copy**, never Move, and does not remove cards.
- TrayDrop accesses file contents locally only when the user requests preview or participates in drag/drop operations.
- No account, network service, telemetry, advertising SDK, or third-party tracking is included.
- Advanced PDF/Office rendering, cloud sync, and one-handle-per-monitor behavior are not claimed for version 1.0.

## Partner Center fields still required

- Support contact email: **TBD**
- Support URL: **TBD**
- Public privacy-policy URL: **TBD — publish `PRIVACY_POLICY_DRAFT.md` on a stable HTTPS page**
- Pricing and availability markets: **TBD**
- Age rating questionnaire: **TBD**
- Copyright/trademark declaration: **TBD**

