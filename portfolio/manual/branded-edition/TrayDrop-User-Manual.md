![TrayDrop 暂寄应用图标 / TrayDrop app icon](figures/traydrop-brand.png)

# TrayDrop 暂寄
**用户操作手册与工程设计说明 / User Manual and Engineering Design**

**适用版本 / Observed application version: 0.2.1.0**

**源码基线 / Source baseline: 1ab31e2 · 2026-10-02**

**编制日期 / Edition: 2026-12-01**

## 产品简介 / Product overview

TrayDrop 暂寄是一款 Windows 文件暂存工具。你可以把来自聊天和本地文件夹的附件集中到屏幕边缘的托盘，随时复制或拖出。需要把文件留存下来时，可以把整组文件导出到指定位置，例如桌面下的新文件夹，也可以保存为 ZIP。

TrayDrop is a Windows utility for staging files. Collect attachments from chats and local folders in a tray at the edge of your screen, then copy or drag them out when needed. To keep a separate copy of the batch, export it to a destination such as a new folder on your desktop, or save it as a ZIP archive.

![图 1　文件如何从来源进入托盘并被取用 / Figure 1. How files are staged and reused](figures/workflow.png)

[在 Microsoft Store 下载 TrayDrop / Download TrayDrop from Microsoft Store](https://apps.microsoft.com/detail/9nv3dfq8d914?hl=zh-CN&gl=SK)

<!-- page -->

## 阅读路线 / How to use this manual

| **任务**<br>**Task** | 对应章节<br>Where to go |
| --- | --- |
| **第一次使用**<br>**First use** | 1 安装、启动与退出；2 边缘浮标和展开面板。<br>Install and start; locate the edge and panel. |
| **收集、取用和留存文件**<br>**Collect, reuse, and save files** | 3 收集附件；4 重复取用或另存一组文件。<br>Stage attachments, then reuse them or save a copy. |
| **在侧栏逐项查按钮**<br>**Look up a panel command** | 5 搜索；6 排序与筛选；7 文件卡片与预览；8 选择、固定和重排；9 更多操作与导出。<br>Search, sort and filter, item cards, selection and pinning, then exports. |
| **查设置页**<br>**Configure the utility** | 10 设置导航与外观；11 快捷键；12 局域网访问；13 自启动、关于与版本。<br>Navigation and appearance, hotkeys, LAN, startup and About. |
| **解决异常**<br>**Diagnose a problem** | 14 故障排查；15 实测和证据。<br>Troubleshooting and verification evidence. |
| **查看项目如何实现**<br>**Understand the engineering** | 16–20 需求、架构、代码与开发迭代。<br>Requirements, architecture, code, and development milestones. |

中文标签按实际安装版记录，英文为对应说明。比如“浮标”是贴在显示器边缘的小把手，“展开托盘”是暂存附件的工作面板，“通知区图标”是 Windows 任务栏右侧的后台入口。三个入口承担的动作不同。

Chinese labels follow the installed build, with English equivalents in the text. The **edge handle** is the small tab on the display edge, the **expanded tray** is the workspace for staged attachments, and the **notification-area icon** is the background entry point in the Windows taskbar. Each has its own controls.

#### 最重要的文件规则 / File behavior to know first

暂存时记录源文件位置。源文件改动会影响下次查看和取用，源文件移走或删除会导致旧条目失效。复制、拖出、导出、移除是不同动作，具体见第 4、7、9 章。

Staging records the source location. Changes at that location affect subsequent access, and a moved or deleted file makes its old entry stale. Copying, dragging out, exporting and removing are different actions described in Sections 4, 7 and 9.

<!-- page -->

## 1. 安装、启动与退出 / Install, start and exit

### 安装并找到入口 / Install and find the entry points

[![TrayDrop](figures/traydrop-mark.png) **在 Microsoft Store 下载 TrayDrop / Download TrayDrop from Microsoft Store**](https://apps.microsoft.com/detail/9nv3dfq8d914?hl=zh-CN&gl=SK)

#### 前提 / Prerequisites

使用可安装商店版本的 Windows 电脑。准备一个资源管理器窗口和两三个可以反复操作的文件。

Use a Windows PC that can install the Store build. Prepare an Explorer window and two or three disposable files.

**简体中文**

1. 在 Microsoft Store 搜索 **TrayDrop 暂寄**，安装并打开。也可在 Windows 开始菜单中搜索同名应用。
2. 在屏幕边缘找带箭头的小浮标。默认位于主显示器右侧、靠近可用高度中点。
3. 在 Windows 通知区找 TrayDrop 图标。图标可能在隐藏图标面板里。双击图标可调出托盘，右键打开命令菜单。

**English**

1. Install and open **TrayDrop 暂寄** from Microsoft Store, or start an existing installation from Start.
2. Find the small arrow handle at the display edge. By default, it sits near the midpoint of the primary display's right work-area edge.
3. Locate the icon in the Windows notification area, including the overflow panel. Double-click to show the tray, or right-click for commands.

![图 2　系统通知区的 TrayDrop 菜单 / Figure 2. TrayDrop notification-area menu](figures/notification-menu.png)

| **通知区命令**<br>**Taskbar command** | 结果<br>Result |
| --- | --- |
| **显示 TrayDrop**<br>**Show TrayDrop** | 显示并展开托盘，便于重新找到工作面板。<br>Shows and expands the tray. |
| **隐藏 TrayDrop**<br>**Hide TrayDrop** | 收起已展开的面板，保留边缘浮标和后台应用。完全隐藏浮标请用显示或隐藏快捷键。<br>Collapses the expanded panel while retaining the edge handle. Use the visibility shortcut to hide the handle as well. |
| **设置**<br>**Settings** | 打开独立设置窗口。可从面板齿轮进入同一个窗口。<br>Opens the settings window, also available through the tray gear. |
| **退出**<br>**Exit** | 结束后台应用，通知图标、浮标与全局快捷键随之关闭。下次在开始菜单重新启动。<br>Ends the background process and removes its icon, handle and global hotkeys. Restart from Start. |

#### 结果 / Result

正常启动后的主要入口是任务栏图标和边缘浮标。关闭设置窗口只关闭设置；隐藏、关闭设置和退出分别对应三种状态。

The normal entry points are the notification icon and edge handle. Closing Settings, hiding the tray and exiting the app are distinct states.

<!-- page -->

## 2. 展开侧栏并识别控件 / Expand the edge panel

#### 操作 / Procedure

把指针移到边缘浮标，等托盘展开。展开后把指针移进面板，避免它因指针离开而收起。在设置窗口打开时也可操作浮标。如果目前只想触发一次显示，可用通知区的**显示 TrayDrop**。

Move the pointer onto the edge handle and wait for the panel to expand. Move into the panel to keep it visible. The handle remains available with Settings open. Use **Show TrayDrop** in the notification area to bring it up directly.

![图 3　侧栏控件，从短把手到搜索、排序、更多、设置 / Figure 3. Edge controls: dock grip, Search, Sort, More and Settings](figures/tray-toolbar.png)

| **位置**<br>**Location** | 控件与作用<br>Control and purpose |
| --- | --- |
| **[1] 顶部短把手**<br>**Top grip** | 拖动整个面板。靠近支持的屏幕边缘时会出现停靠预览，松手确认。<br>Drag the panel. A docking preview appears near a supported edge; release to commit. |
| **[2] 工具栏左一**<br>**First from left** | 放大镜“搜索”。把普通工具栏切换成搜索输入。<br>**Search** replaces the normal toolbar with a search field. |
| **[3] 工具栏左二**<br>**Second from left** | **筛选和排序**。同一个菜单包含排序模式和文件类型筛选子菜单。<br>**Filter and sort** contains ordering commands and a file type submenu. |
| **[4] 工具栏右二**<br>**Second from right** | **更多操作**。进入删除所选、复制全部、导出 ZIP 或文件夹。<br>**More actions** contains remove selection, copy all, and ZIP or folder export. |
| **[5] 工具栏右一**<br>**Rightmost** | 齿轮“设置”。打开外观、快捷键、局域网访问、自启动及关于。<br>**Settings** opens Appearance, Keyboard shortcuts, LAN access, Startup and About. |
| **列表及状态提示**<br>**List and status chips** | 中部显示卡片和分组。选中、筛选或搜索时出现独立状态条与对应清除命令。<br>The center shows cards or groups, and active selection, filter and search expose their own status and clear controls. |

<!-- page -->

## 3. 收集一批附件 / Assemble a batch

![图 4　真实空面板与暂存合成文件后的面板 / Figure 4. Live empty panel and panel with synthetic attachments](figures/tray-states.png)

### 3.1 从资源管理器拖入 / Drag from Explorer

#### 前提 / Prerequisites

附件已下载到本机，并能在资源管理器中访问。可用两份 DOCX、一份 PDF、一张 PNG 和一个文件夹练习。

Make the attachments available on disk in Explorer. Practice with two DOCX files, a PDF, a PNG and a folder.

**简体中文**

1. 在资源管理器选中文件。拖向屏幕边缘的 TrayDrop 浮标，等面板展开。
2. 继续把指针移进面板的放置区域，在出现接收反馈后松开鼠标。
3. 核对卡片名称及数量。从另一文件夹重复拖入，已有卡片会与新增卡片同存。
4. 再拖一次刚才的同一个文件。相同路径保持一个条目。同名文件在不同目录时可以各保留一个条目。

**English**

1. Select files in Explorer. Drag them toward the TrayDrop edge handle and wait for the panel to expand.
2. Continue into the drop area and release when the intake feedback appears.
3. Check card names and counts. Repeat from a second folder to append to the same set.
4. Drop one of the same files again. The same path has one entry; equal names at distinct paths can coexist.

### 3.2 用快捷键或系统剪贴板 / Capture by shortcut or clipboard

**简体中文**

- **主动收集** 关闭剪贴板监听。在资源管理器让目标窗口处于前台，选中文件，按设置里**将文件资源管理器中的选中项目存入托盘**的组合键，默认 **Ctrl+Alt+S**。核对暂存提示。
- **自动收集** 在“设置 → 快捷键”开启**自动将复制到系统剪贴板的文件加入托盘**。在资源管理器选中文件并按 **Ctrl+C**。启用监听后主动收集快捷键暂停。
- **聊天附件** 客户端如果只复制链接或文本，先使用其下载或另存为功能。然后从本地位置拖入，或按上述方法收集。

**English**

- **Explicit capture** With monitoring off, foreground Explorer, select the files and use the configured capture shortcut, normally **Ctrl+Alt+S**. Check the staging notification.
- **Automatic intake** Turn on file clipboard monitoring under **Settings → Keyboard shortcuts**. Select files in Explorer and press **Ctrl+C**. The explicit capture shortcut is suspended while monitoring is on.
- **Chat attachments** If a client copies only text or a link, download the attachment first, then stage it from its local location.

#### 结果 / Result

组合已经准备好，源文件位置保持原样。当前桌面客户端能否直接提供可复用的系统文件数据，取决于该客户端。

The batch is ready and its source locations are unchanged. Direct capture from a chat client depends on the system file data it exposes.

<!-- page -->

## 4. 取用和留存整组文件 / Reuse or save a batch

### 4.1 将整组文件复制到另一个窗口 / Copy the batch to another window

**简体中文**

1. 展开托盘，核对文件名称和数量。
2. 选择 **更多操作 → 复制托盘全部内容**。也可按已配置的组合键，默认是 **Ctrl+Alt+C**。
3. 切换到支持文件粘贴的目标窗口，按 **Ctrl+V**。例如，你可以在资源管理器的新文件夹中粘贴文件，也可以在聊天窗口中粘贴附件。
4. 要再次取用同一组文件，在下一个目标重复粘贴。如果剪贴板已被覆盖，先回到托盘重新复制。

**English**

1. Expand the tray and check the file names and count.
2. Select **More actions → Copy all tray items**. You can also press the assigned shortcut, which defaults to **Ctrl+Alt+C**.
3. Switch to a window that accepts file paste and press **Ctrl+V**. For example, paste into a new File Explorer folder or attach the files in a chat.
4. To reuse the batch, paste it into the next destination. If the clipboard changed, copy the batch from the tray again first.

#### 范围 / Scope

**复制托盘全部内容**会读取托盘中的有效文件。搜索、筛选或勾选仅影响相关列表操作。详见第 9.1 节。

**Copy all tray items** reads the available files in the tray. Search, filters, and checkboxes only affect their associated list operations. See Section 9.1.

### 4.2 将整组文件另存到桌面 / Save a copy of the batch to your desktop

**简体中文**

1. 展开托盘，选择 **更多操作 → 导出到文件夹**。
2. 在选择器中选择 **桌面**。也可以选择其他目标位置。
3. 打开桌面上新建的带时间戳的 TrayDrop 导出文件夹，核对文件和子文件夹。

**English**

1. Expand the tray and select **More actions → Export to folder**.
2. In the picker, select **Desktop**, or choose another destination.
3. Open the new timestamped TrayDrop export folder on your desktop and check its files and subfolders.

#### 结果 / Result

TrayDrop 在目标位置新建导出文件夹，并将可用文件复制进去。原文件仍在原来的位置。若想保存为单个文件，可以用 **导出为 ZIP 压缩包**。

TrayDrop creates an export folder in the selected location and copies available files into it. The originals stay in their original locations. To save the batch as one file, use **Export as ZIP**.

### 4.3 将选定文件拖到目标位置 / Drag selected files out

从卡片主体拖到资源管理器目录，或拖到支持文件拖放的窗口。要拖出多项，先勾选需要的可见条目，再从其中一张已勾选的卡片开始拖动。

Drag the body of a card into a File Explorer folder or another window that accepts file drops. To drag out several items, select the visible items you need, then begin the drag on one of the checked cards.

<!-- page -->

## 5. 搜索文件 / Search the tray

![图 5　搜索条件、PDF 筛选与合成文件结果 / Figure 5. Search, PDF filter and matching synthetic file](figures/search.png)

#### 适用场景 / When to use it

已加入的文件数量较多，知道名称片段、扩展名、来源目录或类型文字。

Use search when you know part of a name, an extension, a source folder or a type label.

**简体中文**

1. 在工具栏点击放大镜。搜索框会替换普通工具栏并接受输入。
2. 输入 `Specification` 或 `.pdf`。列表实时更新。匹配字段包括文件名、源路径、类型显示文字和扩展名，忽略大小写与字符宽度。
3. 如同时启用了筛选，检查“当前筛选”和搜索条件。结果必须同时满足两个条件。
4. 点击搜索行的叉号退出输入模式并保留查询。输入框内按 **Esc** 则退出并清空查询。也可点击 **清除搜索** 单独清空。

**English**

1. Click the magnifier. A search field replaces the normal toolbar and accepts input.
2. Enter `Specification` or `.pdf`. Results update live. Matching checks the name, path, type label and extension, ignoring case and character width.
3. If a type filter is active, check both status chips. A result must satisfy both conditions.
4. The search X restores the toolbar and preserves the query. Press **Esc** while the input has focus to close and clear it, or use **Clear search** to clear it separately.

| **面板反馈**<br>**Panel feedback** | 下一步<br>Next action |
| --- | --- |
| **未找到匹配内容**<br>**No matching results** | 尝试文件名中更短的片段，或清除搜索后再查。<br>Try a shorter fragment or clear the query. |
| **当前筛选和搜索没有交集**<br>**No intersection** | 清除其中一个条件，查看是哪一项缩小了结果。<br>Clear one condition to see which is limiting the results. |
| **关闭输入后仍只显示少量文件**<br>**Still seeing a subset** | 看列表顶部的条件条，必要时清除搜索和筛选。<br>Check the condition chips and clear the remaining constraints. |

<!-- page -->

## 6. 排序、分组和筛选 / Sort, group and filter

![图 6　排序命令与文件类型筛选菜单 / Figure 6. Sort commands and file type filter menu](figures/sort.png)

| **筛选和排序**命令<br>**Command** | 用法和结果<br>Use and result |
| --- | --- |
| **自定义顺序**<br>**Custom order** | 恢复手工次序。要拖动重排，先清掉搜索与类型筛选。固定项仍保持置顶。<br>Restores manual order. Clear search and filters to reorder. Pins remain at the top. |
| **最新在前**<br>**Newest first** | 按加入托盘的时间降序，适合找刚收集的文件。<br>Orders by staging time descending to find recent additions. |
| **最早在前**<br>**Oldest first** | 按加入托盘的时间升序，适合回看最初收集的文件。<br>Orders by staging time ascending. |
| **A 到 Z**<br>**A to Z** | 按文件名排序，使用简体中文区域排序规则，忽略大小写与字符宽度，数字开头的名称排在其他名称后。<br>Uses zh-CN name collation, ignoring case and width, and places names beginning with a number after the others. |
| **按文件类型分组**<br>**Group by file type** | 固定项先显示，其他项按类型分组。点击组标题折叠或展开，同组条目仍属于托盘。<br>Pins come first; remaining entries are grouped. Click a group header to collapse or reopen it. |
| **筛选文件类型**<br>**Filter by file type** | 选择 **全部文件、图片、PDF、文档、音频、视频、文件夹、其他**；条件条中可点**清除筛选**。<br>Choose **All, Images, PDF, Documents, Audio, Video, Folders or Other**. Use **Clear filter** on the status chip. |

#### 分组与过滤的差别 / Grouping versus filtering

分组能显示更多类型，例如表格、演示文稿、压缩包与代码文件。当前“其他”筛选匹配未识别扩展名和无扩展名，已识别的表格或压缩包可在“全部文件”下按类型分组找到。

Grouping exposes additional categories such as spreadsheets, presentations, archives and code. The current **Other** filter matches unknown extensions and extensionless files. Find known spreadsheets or archives with **All files** and **Group by file type**.

<!-- page -->

## 7. 文件卡片与预览 / File cards and preview

![图 7　合成文件的卡片右键菜单 / Figure 7. Context menu for a synthetic file](figures/card.png)

单击卡片打开预览。文件名旁的图标优先采用 Windows 关联图标。复选框用于选择，卡片主体供打开预览与拖出。按右键打开当前卡片的菜单。

Click a card to open its preview. The file icon normally reflects the Windows association. The checkbox is for selection and the card body is for preview or drag-out. Right-click the card for its context menu.

| **命令**<br>**Command** | 操作结果<br>Result |
| --- | --- |
| **预览**<br>**Preview** | 现场查看名称、类型、路径、加入时间和状态。图片显示图像，常见纯文本显示最多约 12,000 个字符。文件夹显示信息。<br>Shows name, type, path, time and status. Supported images render visually, common text formats show up to about 12,000 characters, and folders display metadata. |
| **打开**<br>**Open** | 请求 Windows 用默认关联打开文件，文件夹交给资源管理器。PDF、DOCX 等可用此命令交给外部程序。<br>Asks Windows to open the file in its default app or the folder in Explorer. Use this for PDFs and Word documents. |
| **打开所在位置**<br>**Open file location** | 文件有效时在资源管理器中定位并选中文件；文件夹有效时打开文件夹。源不可用时会尝试最近的现存父目录。<br>Selects an available file in Explorer or opens an available folder. For stale paths it tries the nearest existing parent. |
| **固定／取消固定**<br>**Pin or unpin** | 切换置顶状态，见第 8 章。<br>Toggles placement in the pinned section. |
| **选择／取消选择**<br>**Select or deselect** | 切换当前卡片的勾选状态，与固定独立。<br>Toggles selection independently of pin status. |
| **复制路径**<br>**Copy path** | 复制源路径文本，适合粘贴到资源管理器地址栏或记录。<br>Copies source-path text for Explorer's address bar or notes. |

预览的右上角关闭按钮返回列表。支持的图片包括 PNG、JPEG、BMP、GIF、WebP。纯文本支持 TXT、MD、CSV、JSON、XML、LOG、CS、XAML。界面显示“暂不支持预览此类型”时，可用“打开”继续操作。

Use the close control in the preview to return to the list. Image support includes PNG, JPEG, BMP, GIF and WebP. Plain text support includes TXT, MD, CSV, JSON, XML, LOG, CS and XAML. Choose **Open** if the preview reports that a format is unsupported.

<!-- page -->

## 8. 多选、固定和手工重排 / Select, pin and reorder

![图 8　已选数量、全选、取消选择与固定标识 / Figure 8. Selected count, Select all, Clear selection and pin indicator](figures/tray-selected.png)

### 8.1 选择多个条目 / Select multiple entries

**简体中文**

1. 勾选卡片的选择框，或右键选择“选择”。面板会显示“已选择 N 项”及**全选**和**取消选择**。
2. 点击 **全选** 选中当前可见列表所对应的条目。此前已选而被搜索或筛选遮住的条目可能仍是选中状态。
3. 处理子集前先点击 **取消选择** 清除整个托盘的勾选，再重新勾选目标项。准备删除前，清除搜索和类型筛选、核对选中总数和名称。
4. 需要拖出选中项时，从其中一张已勾选卡片的主体开始拖动。

**English**

1. Check a card or choose **Select** from its context menu. The selection chip provides a count and **Select all** / **Clear selection**.
2. **Select all** selects items in the current visible-list model. Earlier selections hidden by search or filtering can remain selected.
3. Before acting on a subset, use **Clear selection**, then reselect just the intended items. Clear conditions and review the count and names before removing.
4. To drag the selection out, begin dragging on one of its checked cards.

### 8.2 固定高频文件 / Pin a frequently used file

右键目标卡片，点 **固定**。已固定项目排到顶部，使用大头针图标和强调背景提示。再次右键点 **取消固定**，恢复其普通排序位置。固定状态会随托盘保存；用户明确勾选固定项后，仍可通过**删除所选项目**移除其引用。

Right-click the card and choose **Pin**. The item moves to the top with a pin icon and accent background. Choose **Unpin** to return it to normal ordering. Pins persist with the tray. A deliberately selected pin can still be removed from the tray by the remove command.

### 8.3 手工调整顺序 / Set the manual order

**简体中文**

1. 选 **筛选和排序 → 自定义顺序**。删除查询并选 **全部文件**。
2. 使用卡片上专用于重排的窄拖动把手，在列表中上下拖动。卡片主体用于拖出文件。
3. 松手，核对相邻项目位置。固定区优先级依旧有效。

**English**

1. Select **Filter and sort → Custom order**. Clear the query and select **All files**.
2. Use the narrow reorder grip on the card to drag within the list. The card body initiates drag-out.
3. Release and check neighboring positions. Pin priority still applies.

<!-- page -->

## 9. 更多操作：复制与导出 / Copy, remove and export

![图 9　更多操作菜单的四个命令 / Figure 9. Four commands in More actions](figures/tray-more.png)

| **菜单项**<br>**Command** | 操作步骤与结果<br>Procedure and result |
| --- | --- |
| **删除所选项目**<br>**Delete selected items** | 勾选后打开菜单执行。未选时显示“请先勾选要删除的项目”。处理范围是全部已勾选条目，包括条件下隐藏的勾选。只从托盘移除引用，原路径文件仍在。<br>Check the cards first. With no selection the app prompts you to select. All checked items are affected, including hidden selections. The source files remain on disk. |
| **复制托盘全部内容**<br>**Copy all tray items** | 点击后查看“已复制 N 个项目”，到支持文件粘贴的目标按 Ctrl+V。当前搜索、筛选和勾选不改变复制范围。<br>Check the copied count, then press Ctrl+V at a compatible target. Search, filter and selection do not limit the scope. |
| **导出为 ZIP 压缩包**<br>**Export as ZIP** | 选择保存目录和文件名，默认建议名带时间戳。生成包含有效源项目的压缩包。取消保存返回托盘。<br>Choose a folder and name for a ZIP; the suggested name contains a timestamp. Available files and folders are packaged. Cancel returns to the tray. |
| **导出到文件夹**<br>**Export to folder** | 选择一个父目录。应用在其中创建带时间戳的 TrayDrop 导出子目录，将有效源项目复制进去。<br>Pick a parent folder. TrayDrop creates a timestamped export subfolder and copies the available sources into it. |

#### 导出后检查 / Verify exports

打开产物核对文件名、数量和子目录。应用为同名条目生成可区分的目标名。对多位收件人交付同一版文件时，可以把经过核对的 ZIP 作为固定交付产物。选择目标目录时留意磁盘空间和访问权限。

Open the result and verify names, counts and subdirectories. The app disambiguates conflicting output names. A reviewed ZIP can serve as a stable delivery set for multiple recipients. Check available disk space and write permission at the destination.

<!-- page -->

## 9.1 命令作用范围速查 / Command scope at a glance

在含 5 项的托盘中，假设搜索只显示第 3 项，且之前勾选了第 1 项。这个例子能说明为什么有些命令仍会作用于看不见的条目。

Suppose a five-item tray is searched down to item 3, and item 1 was checked earlier. This example shows how different commands handle entries outside the current view.

| **命令**<br>**Command** | 读取范围<br>Scope | 当前例子<br>Example |
| --- | --- | --- |
| **复制托盘全部内容**<br>**Copy all tray items** | 主列表中的有效源。<br>Available sources in the master collection. | 五项源文件均有效时，写入五项。<br>Publishes five if all sources are available. |
| **第 1 项序号复制**<br>**Copy index 1** | 搜索筛选后的有序列表。<br>Filtered and sorted item list. | 第 3 项在当前列表排第一，复制它。<br>Copies item 3, first in the current list. |
| **全选**<br>**Select all** | 给当前列表条目追加勾选。<br>Adds checks to the current filtered list. | 第 1 项和第 3 项都可能处于勾选。<br>Items 1 and 3 can both be checked. |
| **拖出已勾选的当前卡片**<br>**Drag a checked visible card** | 当前列表中选中且有效的条目。<br>Checked, valid entries in the filtered item list. | 从已勾选的第 3 项拖出时，第 1 项仍不可见，因此不参与。<br>Dragging checked item 3 does not include hidden item 1. |
| **删除所选项目**<br>**Delete selected items** | 托盘中全部已勾选条目。<br>All checked entries in the master collection. | 若第 1、3 项均被勾选，两条托盘引用都被移除。<br>Removes both tray references if both are checked. |
| **导出 ZIP 或文件夹**<br>**ZIP or folder export** | 主列表中的有效源。<br>Available sources in the master collection. | 源文件均有效时，导出包含五项。<br>Exports all five when sources are available. |

#### 操作建议 / Procedure tip

如果只想交付一份已筛出的附件，用序号复制或卡片拖出。若要批量移除，先清除搜索和筛选，取消原勾选，再选中确认要移除的卡片。

To deliver one visible attachment, use indexed copy or drag its card out. To remove a subset, clear filters and search, clear existing checks, then select the exact cards to remove.

<!-- page -->

## 10. 设置导航与外观 / Settings and appearance

![图 10　外观页与五个设置入口 / Figure 10. Appearance and the five Settings pages](figures/settings-appearance.png)

#### 打开 / Open

点击展开面板齿轮，或用通知区右键“设置”。按 [1] 左上角三横线可在带标签与仅图标之间切换。[2] 左栏各页独立切换，右侧内容随当前页变化。

Use the gear on the tray or right-click its notification icon and choose **Settings**. [1] The hamburger button toggles labels and icons-only mode. [2] Each navigation item changes the page on the right.

| **外观控件**<br>**Appearance control** | 用法和反馈<br>Use and feedback |
| --- | --- |
| **[3] 浮标位置**<br>**Handle position** | **右侧、左侧、顶部**。选择后浮标移到对应边缘；工具栏上方的短把手也可拖动停靠。<br>**Right, Left, Top**. The handle moves to that edge. You can also drag the panel's top grip to dock. |
| **[4] 位置偏移**<br>**Position offset** | 调整浮标沿边缘的位置。左、右侧从上向下，顶部从左向右。0.50 是中点附近。<br>Moves along that edge: top to bottom on a side, left to right on top. 0.50 is near the midpoint. |
| **[5] 显示位置策略**<br>**Display location** | **主显示器**固定目标为主屏；**鼠标所在显示器**让收起的浮标跟随指针所在屏幕，展开时使用已选工作区。<br>**Primary display** targets the main screen. **Display containing the pointer** follows the pointer while collapsed and holds its selected work area during expansion. |
| **[6] 展开面板大小**<br>**Expanded tray size** | **紧凑 300×480、标准 320×560、宽松 360×640**，为应用的预设尺寸参数。手工拖动可调整展开面板，保存为自定义；实际可见尺寸受缩放和工作区限制。<br>The **Compact 300×480, Standard 320×560, Relaxed 360×640** presets are application dimensions. Drag to resize and save Custom. Visible size depends on scaling and work area. |
| **[7] 恢复默认设置**<br>**Restore defaults** | 重置应用设置，包括快捷键、剪贴板监听、局域网配置和外观，保留设置窗口位置和首次引导标志。执行前记录自定义设置。<br>Resets application settings including hotkeys, monitoring, LAN and appearance. It retains Settings-window bounds and onboarding state. Record any custom values first. |

<!-- page -->

## 11. 快捷键与自动收集 / Keyboard shortcuts and capture

![图 11　快捷键输入与文件剪贴板监听 / Figure 11. Shortcut fields and file clipboard monitoring](figures/settings-hotkeys.png)

| **控件**<br>**Control** | 默认动作或状态<br>Default and effect |
| --- | --- |
| **显示或隐藏托盘与浮标**<br>**Show or hide the tray and handle** | **Ctrl+Alt+T**。在应用运行时全局切换可见性。<br>Toggles visibility globally while TrayDrop is running. |
| **复制托盘全部内容**<br>**Copy all tray items** | **Ctrl+Alt+C**。将有效文件写入系统剪贴板。若截图中的机器使用其他组合，以本机配置为准。<br>Publishes available files to the clipboard. Existing configurations may differ from defaults. |
| **自动将复制到系统剪贴板的文件加入托盘**<br>**Automatically add files copied to the system clipboard** | 默认关闭。打开后监听 Windows 文件数据，忽略纯文本和 TrayDrop 自己写回的文件。<br>Off by default. When enabled, captures Windows file data and ignores plain text and the app's own writes. |
| **将文件资源管理器中的选中项目存入托盘**<br>**Add selected File Explorer items to the tray** | **Ctrl+Alt+S**，监听开启时暂停。需有一个有效的资源管理器文件选择。<br>Requires an active Explorer file selection and is suspended during monitoring. |
| **按托盘顺序复制第 1–9 个项目**<br>**Copy tray items 1–9 by position** | **Ctrl+Alt+1…9**。按当前搜索、筛选和排序后的列表计算位置，分组标题不占编号。组折叠时列表模型中的条目仍可能计入。<br>Uses the filtered and sorted list. Group headers do not count, though collapsed groups can still contribute underlying entries. |
| **快捷键状态条**<br>**Hotkey status** | 确认注册状态。组合被系统或别的软件占用时，可显示冲突及回退状态。<br>Reports registration, conflicts and fallback status. |

#### 改键 / Rebind

点击相应输入框，按修饰键与字母或数字。序号键一栏用修饰键加数字 **1** 设置同组前缀。应用内重复组合会被拒绝。Windows 键组合不可配置，左、右 Alt 由 Windows 作为同一类修饰键处理。完成后看状态条，回到资源管理器用合成附件确认动作。

Focus the field and press a modifier plus a letter or digit. For index copy, a modifier plus **1** changes the shared prefix. Duplicate app shortcuts are rejected. Windows-key shortcuts cannot be configured, and left and right Alt share the same Windows modifier. Confirm the status and test against a disposable file in Explorer.

<!-- page -->

## 12. 局域网访问 / Access from the local network

![图 12　局域网开关、端口和密码输入，实际密码已遮盖 / Figure 12. LAN switch and inputs, password value masked](figures/settings-lan.png)

#### 前提 / Prerequisites

电脑上的 TrayDrop 正在运行。电脑与接收设备位于允许互访的同一网络。先用合成文件确认地址和返回结果，再决定是否使用真实附件。

Keep TrayDrop running on the PC. The receiving device needs a network path to the PC. Verify with a synthetic attachment first.

**简体中文**

1. 进入 **设置 → 局域网访问**，打开**允许局域网通过浏览器或 WebDAV 访问暂存文件**。关闭时端口和密码输入不可用。
2. 核对端口，默认 **17880**。保留或输入访问密码。截图对实际密码做了遮盖。
3. 在接收设备浏览器输入 `http://电脑的局域网IP:端口/tray/`。若浏览器要求登录，填写任意用户名，并填入设置页所示密码。使用 WebDAV 文件管理器时同样填写地址与凭据。
4. 浏览列表，下载所需文件。结束使用后关闭开关，或退出 TrayDrop。

**English**

1. Open **Settings → LAN access** and enable the switch. Port and password inputs are disabled when the feature is off.
2. Check the port, normally **17880**, and keep or enter the access password. The screenshot masks the actual value.
3. On the receiving device open `http://PC-LAN-IP:port/tray/`. If prompted, enter any username and the configured password. Use those values in a WebDAV file manager as well.
4. Browse and download the desired files. Turn off access or exit TrayDrop when done.

#### 行为边界 / Boundaries

此功能为只读。运行时启用 HTTP 服务，密码验证并不为连接加密。用于可信局域网，勿在公网转发端口。同网设备访问失败时，按第 14 章核对地址、网络隔离、端口及防火墙状态。

The feature is read-only. It serves HTTP, and password authentication does not encrypt traffic. Use it on a trusted LAN and avoid public port forwarding. See Section 14 for connection checks.

<!-- page -->

## 13. 自启动、关于和更新 / Startup, About and updates

![图 13　自启动状态与关于页版本信息 / Figure 13. Startup status and installed version on About](figures/lifecycle.png)

### 自启动 / Startup

**简体中文**

1. 打开 **设置 → 自启动**，查看**开机时自动启动 TrayDrop**及其下方状态。
2. 打开开关时，应用请求 Windows 启用其启动任务。关闭时禁用下一次登录自动启动。当前会话中的应用继续运行。

**English**

1. Open **Settings → Startup** and inspect the switch and status.
2. Turning it on requests Windows to enable the startup task. Turning it off disables future automatic launching without stopping the current session.

### 关于 / About

“关于”页显示产品名和安装版本。测试电脑实际显示 **0.2.1.0**。点击 [**去 Microsoft Store 更新**](https://apps.microsoft.com/detail/9nv3dfq8d914?hl=zh-CN&gl=SK) 打开产品页，获取进度及安装由 Microsoft Store 管理。打开更新页与完成更新是两个不同步骤。

**About** shows the product name and installed version. The test machine reported **0.2.1.0**. [**Update in Microsoft Store**](https://apps.microsoft.com/detail/9nv3dfq8d914?hl=zh-CN&gl=SK) opens the product listing; package installation and progress are managed by the Store.

<!-- page -->

## 14. 故障排查 / Troubleshooting

| **症状**<br>**Symptom** | 按顺序检查<br>Check in order |
| --- | --- |
| **找不到浮标**<br>**Handle missing** | 查通知区隐藏图标；点击**显示 TrayDrop**；检查主屏及其他显示器边缘；确认应用正在运行。<br>Check overflow, use **Show TrayDrop**, look along all relevant display edges, and verify the process is running. |
| **指针一离开侧栏就收起**<br>**Panel collapses** | 浮标按需显示。展开后把鼠标停在面板内；需要查看时重新展开。搜索、菜单和拖动有单独的交互状态。<br>Keep the pointer inside while reading, or reopen the panel. Search, flyouts and dragging have their own interaction states. |
| **拖入没出现新卡片**<br>**No new card after drop** | 确认可访问的本地文件，检查是否已按相同路径暂存，再清除搜索与筛选。<br>Confirm a local accessible file, test a new source path, and clear search and filters. |
| **按 Ctrl+V 只有文字或无法附加**<br>**Paste fails or pastes text** | 确认使用**复制托盘全部内容**或序号复制，未被其他软件或复制路径覆盖；先在空目录粘贴验证，再试目标客户端。<br>Verify a file-copy command was used and the clipboard was not replaced. Paste into an empty Explorer folder before trying the client. |
| **源文件已移动或删除**<br>**Source moved or deleted** | 找到新位置并重新暂存，移除旧条目。若原路径恢复，可再次打开或复制验证。<br>Stage the new location and remove the stale reference. If restored to the old path, retry opening or copying. |
| **快捷键没响应**<br>**Hotkey does not fire** | 看快捷键状态条；检查组合冲突，主动捕获时关闭监听并在前台资源管理器选中文件。<br>Check registration, conflicts, and whether monitoring suspends explicit Explorer capture. Keep the Explorer selection active. |
| **局域网打不开**<br>**LAN access fails** | 确认同网并使用主机局域网 IP、实际端口、正确密码。主机可测试同端口服务，接收端再排查访客网隔离或 Windows 防火墙。<br>Verify network reachability, host IP, port and password. Check local service first, then isolation and firewall. |
| **找不到导出结果**<br>**Export not found** | ZIP 看保存选择器指定的位置；文件夹导出看所选父目录及时间戳子目录。核对目标可写、源有效。<br>Check the explicit ZIP path or timestamped folder beneath the selected parent. Verify output permission and source availability. |

<!-- page -->

## 15. 操作实测与证据 / Live checks and evidence

| **编号与范围**<br>**ID and scope** | 结果<br>Outcome |
| --- | --- |
| **A　设置导航、五页、侧栏与空托盘**<br>**Settings navigation, five pages, edge and empty tray** | 实测打开五页，关于显示 0.2.1.0；通知区显示、收起、设置和退出均已触发。<br>Opened five pages; About showed 0.2.1.0. Show, collapse, Settings and Exit worked from the notification area. |
| **B　无勾选时执行删除**<br>**Remove with no selection** | 出现“请先勾选要删除的项目”。<br>A selection prompt appeared. |
| **C　监听与重复路径**<br>**Monitoring and duplicate paths** | 文件剪贴板写入 5 个合成项目；同路径重复输入后仍为 5 项。<br>Five synthetic entries captured; duplicate input left five. |
| **D　搜索、排序及筛选**<br>**Search, sorting and filtering** | 实测关键词和 PDF 筛选共同保留合成 PDF。逐项打开排序命令，未比较每种排序的完整结果。<br>The sample PDF survived both search and filter. Sort controls were exercised without comparing every resulting order. |
| **E　预览、固定与复制路径**<br>**Preview, pin and copy path** | 固定状态成功写入，复制路径返回合成文件路径。预览和取消固定未完成稳定复测。<br>Pinning wrote the expected state and Copy path returned the sample path. Preview and unpin were not consistently verified. |
| **F　批量与序号复制**<br>**Batch and indexed copy** | 系统文件剪贴板分别读到 5 个和 1 个条目。<br>The system clipboard exposed five and one file-drop entries, respectively. |
| **G　ZIP 与文件夹导出**<br>**ZIP and folder export** | ZIP 选择器实测生成压缩包，核对 5 个顶层项目。已打开文件夹选择器；本轮未确认目标子目录。<br>The ZIP picker produced an archive with five top-level items. The folder picker opened; the expected output folder was not verified. |
| **H　删除引用保留文件**<br>**Remove a reference, retain the source** | 合成文件仍为 5 个，暂存剩 4 个。<br>All five source fixtures remained and four entries stayed staged. |
| **I　版本、外观与局域网**<br>**Version, appearance and LAN** | 三个浮标位置、三个尺寸预设、两个显示策略、偏移和恢复默认均写入预期配置。本机 WebDAV 对合成列表返回 HTTP 200，测试后关闭。<br>The position, size, monitor policy, offset and defaults changes persisted as expected. WebDAV returned HTTP 200 for the synthetic list on loopback and was disabled afterward. |
| **J　更新按钮与启动状态**<br>**Store command and startup status** | 打开了关于与自启动页，并点了商店跳转。没有执行更新或模拟系统登录。<br>Opened About and Startup and clicked the Store link. Update installation and sign-in were outside this check. |
| **K　双屏、接收端与系统策略**<br>**Displays, receiving clients and OS policy** | 拖入拖出、重排、快捷键改绑、混合 DPI、跨设备 LAN、实际聊天发送和登录自启仍待完整验收。<br>Drag/drop, reorder, remapping, mixed DPI, cross-device LAN, chat delivery and startup on sign-in need further validation. |

#### 覆盖口径 / Coverage

截图和实测使用 Windows 桌面上的已安装版本与合成附件。对每项只记录验证到的结果。代码解释以源码基线为准；不同机器上的第三方聊天接收、双屏 DPI 和系统策略仍需按各自环境复核。

Screenshots and live checks used the installed Windows build and synthetic attachments. Each entry reports only the outcome observed. Engineering notes use the source baseline. Third-party chat clients, mixed-DPI monitors and Windows policy should be verified in their own environments.

<!-- page -->

## 16. 需求来源与验收矩阵 / Origins and acceptance matrix

作者的需求来自一种重复出现的办公动作：在多个来源收齐文件，向多个接收方发送相同组合。优先要解决的是重复寻找和材料漏项。早期开发计划以 OPPO、华为的移动文件中转站作为交互参考，以 Windows 11 的 Snap Layouts 作为边缘浮层的视觉参考。

The underlying need is a repeated office task: collect files across several sources and reuse the same set for multiple recipients. The initial target is duplicate searching and missed attachments. Early design notes reference OPPO and Huawei mobile transfer stations and the Windows 11 Snap Layouts flyout.

| **需求**<br>**Requirement** | 工程落点<br>Implementation | 验收条件<br>Acceptance |
| --- | --- | --- |
| **R1 多来源收集**<br>**Multi-source staging** | 拖放、资源管理器捕获和可选文件剪贴板监听。<br>Drag/drop, Explorer capture and optional monitoring. | 从不同目录加入三个文件，同路径重复加入后仍为三项。<br>Add three paths from multiple folders and repeat one; still three entries. |
| **R2 重复投递**<br>**Reuse a batch** | Windows 文件剪贴板、拖出和独立导出。<br>Windows file clipboard, drag-out and export. | 把同一批合成文件投递到两个空目标，件数与内容一致。<br>Deliver the batch to two empty destinations and compare count and content. |
| **R3 持续暂存**<br>**Persistent staging** | 元数据 JSON、排序索引、固定状态及缺失检查。<br>JSON metadata, order, pins and missing-source checks. | 重启后恢复顺序与固定项；移动一个源后有缺失提示。<br>Restore order and pins on restart and show that a moved source is missing. |
| **R4 低打扰入口**<br>**Low-disruption access** | 后台常驻、浮标、通知区和全局热键。<br>Resident app, handle, notification icon and global hotkeys. | 在不同交互状态中可调出、收起并继续此前任务。<br>Reopen or collapse the tray and resume the previous task. |
| **R5 选用局域网读取**<br>**Optional LAN read access** | 单独开关、访问验证、只读请求。<br>Dedicated switch, authentication and read-only operations. | 在测试网络上验证可浏览和下载，关闭后无法连接。<br>Verify browse/download on a test network and no connection after disabling. |

[TrayDrop 开发计划 / Development plan](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/DEVELOPMENT_PLAN.md)

<!-- page -->

## 17. 系统概设与模块职责 / Architecture and module responsibilities

![图 14　TrayDrop 组件和文件数据流 / Figure 14. TrayDrop modules and file flow](figures/architecture.png)

| **模块**<br>**Module** | 输入、职责与输出<br>Inputs, responsibility and outputs |
| --- | --- |
| **App.xaml.cs 和 TrayIconService** | 应用激活、单实例与通知区命令，协调设置和侧栏生命周期。<br>App activation, single-instance policy, notification commands and window lifetime. |
| **EdgeTrayWindow 与 EdgeIndicatorService** | 浮标与展开使用同一个交互表面。处理动画、裁剪、显示器工作区及拖放、菜单、列表和剪贴板。<br>One interactive surface changes between handle and panel. Owns geometry, animation, input and tray presentation. |
| **TrayItem 与 TrayItemPersistenceService** | 源路径、显示名、类型、时间、顺序和固定；从本地 JSON 恢复并重新判断源是否存在。<br>Stores path, display name, type, timestamp, order and pin status; restores and rechecks availability. |
| **SettingsWindow 与 AppSettingsService** | 编辑并校验配置，保存到应用本地目录，通知已运行窗口与服务更新行为。<br>Edits, validates and persists local preferences, then updates running components. |
| **LanWebDavService** | 按开关启动可选 HTTP 服务，读取有效托盘内容用于浏览和下载。<br>Starts an optional HTTP service according to settings and serves available staged content. |

技术基础为 C#、WinUI 3、.NET 8、Windows App SDK 和 Win32 接口。核心状态分为托盘主列表、搜索筛选后的可见项、带类型标题的显示行。它们服务不同命令，解释了为什么**全选**与“复制全部”会得到不同范围。

The implementation uses C#, WinUI 3, .NET 8, Windows App SDK and Win32 APIs. Its master collection, filtered item collection and grouped display rows serve different operations. This explains the difference between **Select all** and **Copy all tray items**.

<!-- page -->

## 18. 代码走读：采集、查找和投递 / Code walkthrough: intake, find and deliver

### 18.1 输入改成统一模型 / Normalize inputs into one model

`AddDroppedItemsAsync` 从数据包读取 `IStorageItem`，拖放、资源管理器捕获和文件剪贴板入口汇入 `AddStorageItemsToTrayAsync`。该方法校验路径，用不区分大小写的比较跳过重复，为新项目生成时间、类型和顺序，再刷新显示并请求保存。

`AddDroppedItemsAsync` reads `IStorageItem` values from the data package. Drag/drop, Explorer capture and clipboard monitoring converge on `AddStorageItemsToTrayAsync`. It validates paths, skips case-insensitive duplicates, assigns time, type and order, redraws and requests persistence.

```csharp
var sourcePath = storageItem.Path;
if (string.IsNullOrWhiteSpace(sourcePath) ||
    _trayItems.Any(item => string.Equals(
        item.SourcePath, sourcePath,
        StringComparison.OrdinalIgnoreCase)))
{
    continue;
}
```

现有 n 项，加一批 m 项，路径比较最坏为 O(mn + m²)。路径别名、硬链接或不同路径的同名文件不会由此规则合并。可通过同一比较器的路径索引减少大型列表的扫描成本；保留主列表作为顺序来源。 [接收源码 / Intake source](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Views/EdgeTrayWindow.xaml.cs#L1861-L1928)

For n existing and m incoming items, path checks take O(mn + m²) comparisons in the worst case. Aliases, hard links or equal names at different paths are not merged. A path index using the same comparer could speed intake while preserving the ordered master collection.

### 18.2 从列表得到文件剪贴板数据 / Publish file clipboard data

`CopyAllItemsToClipboardAsync` 读取主列表的有效路径，以 Windows 存储对象写入 `DataPackage.SetStorageItems`，再调用 `Clipboard.SetContent` 与 `Flush`。序号复制从 `_visibleTrayItems` 取一项。程序标记自己的系统剪贴板写入，监听时可跳过这些条目，避免把输出重新当作输入。 [批量复制源码 / Copy-all source](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Views/EdgeTrayWindow.xaml.cs#L3053-L3091)

`CopyAllItemsToClipboardAsync` resolves available paths from the master collection, publishes storage objects through `DataPackage.SetStorageItems`, then calls `Clipboard.SetContent` and `Flush`. Indexed copy takes one entry from `_visibleTrayItems`. Self-marked clipboard writes are ignored by the listener, preventing the app's output from becoming a new input.

<!-- page -->

## 19. 代码走读：恢复、界面与交付 / Code walkthrough: recovery, UI and delivery

#### 恢复 / Restore

`TrayItemPersistenceService` 保存元数据快照，用 `SemaphoreSlim` 让写入串行，临时文件写好后替换 JSON。加载时重新验证路径、去重并按自定义顺序恢复。源不存在时留下可解释的缺失状态。保存失败被捕获，磁盘数据可能比当前界面旧。 [持久化源码 / Persistence source](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Services/TrayItemPersistenceService.cs#L32-L161)

`TrayItemPersistenceService` snapshots metadata, serializes writes with `SemaphoreSlim`, and replaces JSON after completing a temporary file. Loading sorts and deduplicates entries and rechecks their paths. Missing entries remain intelligible. Caught save errors can leave disk data older than what the UI shows.

#### 视觉状态 / UI states

收起与展开由窗口维护，`App` 负责延时收起和不同交互场景之间的协调。悬停、拖放、搜索、右键菜单与重排等场景分别控制收起时机。窗口根据工作区计算位置，展开期间锁定显示器，动画同步原生裁剪和可见面板。 [窗口源码 / Window source](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Views/EdgeTrayWindow.xaml.cs#L397-L461)

The window owns the collapsed and expanded states, and `App` coordinates delayed collapse and interaction-specific guards. Hover, file drag, search, flyouts and reorder affect collapse timing. Geometry uses the display work area, locks the display through expansion, and keeps native clipping aligned with the surface.

#### 交付副本 / Exported copies

ZIP 和文件夹导出先通过 Windows 选择器得到目标，再枚举有效源项目，分配不冲突的根名称，递归写入文件和文件夹。导出是额外磁盘输出，完成后应检查文件齐全。写入失败时会反馈错误，目标处可能已产生部分产物。

ZIP and folder exports resolve a destination with Windows pickers, enumerate available sources, assign unique root names and write files and folders recursively. These are separate disk outputs. Check completeness after export; a reported write failure can leave partial output.

#### 开发复核 / Developer setup

使用 Windows、Visual Studio 的 WinUI/MSIX 工具链及 .NET 8。打开 `TrayDrop.slnx` 选择 x64 构建。部署打包版本需要 Windows 可接受的签名与相应运行时。该仓库包含商店打包准备与发布检查清单。

Use Windows, a Visual Studio WinUI/MSIX toolchain and .NET 8. Open `TrayDrop.slnx` and build x64 first. Packaged deployment requires an accepted signature and the relevant runtime. The repository contains Store preparation and release checklists.

<!-- page -->

## 20. 从静态原型到可交付产品 / Development milestones and decisions

| **时间和提交**<br>**Milestone and revisions** | 过程、问题和交付<br>Process, issue and outcome |
| --- | --- |
| **2026-07-12–13 · 7f84dbc, 047492f, 69f6e0b** | 建立工程、开发计划与静态展开页，随后把入口改为后台常驻浮标。<br>Set up the project and static panel, then reframed it as a resident edge utility. |
| **2026-07-13 · 193a0ce, 6b00a5d, adc17c4** | 从悬停预览到统一窗口表面，再接上真实数据输入，静态卡片成为可操作文件条目。<br>Connected hover, a unified panel surface and real file intake. |
| **2026-07-13 · c4c817d, 7262c84, 193c3f7** | 加入重启恢复、缺失处理、拖出和首次使用引导，补上从收集到再使用的路径。<br>Added recovery, stale-source handling, drag-out and first-run guidance. |
| **2026-07-13–19 · a398a86, 4197d38, f93203f, 78791c1** | 做商店打包，修签名、动画和尺寸保存。多屏目标锁定和原生窗口裁剪分别解决两类视觉错误。<br>Prepared packaging and fixed signing, animation, sizing and two distinct display geometry problems. |
| **2026-07-19–21 · ba41c71, 542cd3b, 4f271f5, 6b6e0ed** | 加入复制和导出，改为勾选后集中移除，扩展文件分类和图标，增强全局快捷键、多屏和单实例。<br>Added delivery commands, centralized removal, expanded type handling and improved hotkeys, display handling and single-instance behavior. |
| **2026-07-21 至 10-02 · d313146, 36b1c9a, a28c4cb, 1ab31e2** | 可选只读访问成为独立设置页。高频文件可固定，使用排序、图标和强调色共同提示。<br>Gave read-only LAN access its own Settings page and distinguished pins through order, icon and fill. |

#### 一条设计判断 / A design decision

动画最先暴露的问题看起来都像“面板跳了一下”，定位后分别修在目标显示器选择与窗口区域同步。把界面现象拆成可观察的状态后，就能分别回归测试指针跨屏、面板缩放和窗口裁剪。

Several early animation bugs looked like a panel jumping. Diagnosis separated display selection from synchronization of the native window region. That separation made it possible to test crossing a display, resizing and clipping independently.

TrayDrop 由作者独立开发，过程中使用 AI 辅助。

The author developed TrayDrop independently with AI assistance.

[源码提交历史 / Revision history](https://github.com/Owenbigmilk/TrayDrop/commits/1ab31e25c478c14f9301dac52003fc5d9fc63691/)
