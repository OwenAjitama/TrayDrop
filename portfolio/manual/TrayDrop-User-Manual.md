# TrayDrop 暂寄
**用户操作手册与工程设计说明 / User Manual and Engineering Design**

**适用版本 / Observed application version: 0.2.1.0**

**源码基线 / Source baseline: 1ab31e2 · 2026-10-02**

**编制日期 / Edition: 2026-12-01**

![图 1　从多来源收集到重复投递 / Figure 1. Collect across sources and reuse across destinations](figures/workflow.png)

下午要给负责人先发一套材料，晚一点又要发给项目群。一份 Word 在私聊里，另一份在企业微信，PDF 在飞书，最后一份附件存放在电脑上。第一次当然得把它们找出来。第二次发同一组材料时，真正浪费时间的是再走一遍同样的寻找路径。TrayDrop 把“凑齐这套附件”变成一次操作，然后让这套附件留在桌面边缘等候下次取用。

A manager needs a set of attachments this afternoon, and the project group needs it later. One Word file is in a chat, another in WeCom, a PDF in Feishu, and the last attachment on disk. The first delivery requires finding them. Repeating the same search for the second delivery is the avoidable work. TrayDrop keeps the assembled set at the desktop edge, ready for reuse.

这是一项由一名开发者独立推进、使用 AI 辅助的个人软件项目。实例使用合成文件和通用收件人，适合学校作品集、个人网站及工程导师评阅。

This is a personal software project with one human developer and AI assistance. The example uses synthetic files and generic recipients for portfolio, website and mentor review.

[Microsoft Store 产品页 / Product listing](https://apps.microsoft.com/detail/9nv3dfq8d914?hl=zh-CN&gl=CN)

<!-- page -->

## 阅读路线 / How to use this manual

| 任务 / Task | 对应章节 / Where to go |
| --- | --- |
| 第一次使用 / First use | 1 安装、启动与退出；2 边缘浮标和展开面板。 / Install and start; locate the edge and panel. |
| 做完一次附件投递 / Complete a delivery | 3 从三个来源收集；4 再向第二个目标投递。 / Collect across sources; deliver the same set again. |
| 在侧栏逐项查按钮 / Look up a panel command | 5 搜索；6 排序与筛选；7 文件卡片与预览；8 选择、固定和重排；9 更多操作与导出。 / Search, sort and filter, item cards, selection and pinning, then exports. |
| 查设置页 / Configure the utility | 10 设置导航与外观；11 快捷键；12 局域网访问；13 自启动、关于与版本。 / Navigation and appearance, hotkeys, LAN, startup and About. |
| 解决异常 / Diagnose a problem | 14 故障排查；15 实测和证据。 / Troubleshooting and verification evidence. |
| 查看项目如何实现 / Understand the engineering | 16–21 需求、架构、代码、迭代、设计取舍与参考。 / Requirements, architecture, code, iterations, trade-offs and references. |

中文标签按实际安装版记录，英文为对应说明。比如“浮标”是贴在显示器边缘的小把手，“展开托盘”是暂存附件的工作面板，“通知区图标”是 Windows 任务栏右侧的后台入口。三个入口承担的动作不同。

Chinese labels follow the installed build, with English equivalents in the text. The **edge handle** is the small tab on the display edge, the **expanded tray** is the workspace for staged attachments, and the **notification-area icon** is the background entry point in the Windows taskbar. Each has its own controls.

**最重要的文件规则 / File behavior to know first**

暂存时记录源文件位置。源文件改动会影响下次查看和取用，源文件移走或删除会导致旧条目失效。复制、拖出、导出、移除是不同动作，具体见第 4、7、9 章。

Staging records the source location. Changes at that location affect subsequent access, and a moved or deleted file makes its old entry stale. Copying, dragging out, exporting and removing are different actions described in Sections 4, 7 and 9.

<!-- page -->

## 1. 安装、启动与退出 / Install, start and exit

### 安装并找到入口 / Install and find the entry points

**前提 / Prerequisites**  使用可安装商店版本的 Windows 电脑。准备一个资源管理器窗口和两三个可以反复操作的文件。 / Use a Windows PC that can install the Store build. Prepare an Explorer window and two or three disposable files.

1. 在 Microsoft Store 搜索 **TrayDrop 暂寄**，安装并打开。也可在 Windows 开始菜单中搜索同名应用。 / Install and open **TrayDrop 暂寄** from Microsoft Store, or start an existing installation from Start.
2. 在屏幕边缘找带箭头的小浮标。默认位于主显示器右侧、靠近可用高度中点。 / Find the small arrow handle at the display edge. By default, it sits near the midpoint of the primary display's right work-area edge.
3. 在 Windows 通知区找 TrayDrop 图标。图标可能在隐藏图标面板里。双击图标可调出托盘，右键打开命令菜单。 / Locate the icon in the Windows notification area, including the overflow panel. Double-click to show the tray, or right-click for commands.

![图 2　系统通知区的 TrayDrop 菜单 / Figure 2. TrayDrop notification-area menu](figures/notification-menu.png)

| 通知区命令 / Taskbar command | 结果 / Result |
| --- | --- |
| 显示 TrayDrop / Show TrayDrop | 显示并展开托盘，便于重新找到工作面板。 / Shows and expands the tray. |
| 隐藏 TrayDrop / Hide TrayDrop | 收起已展开的面板，保留边缘浮标和后台应用。完全隐藏浮标请用显示或隐藏快捷键。 / Collapses the expanded panel while retaining the edge handle. Use the visibility shortcut to hide the handle as well. |
| 设置 / Settings | 打开独立设置窗口。可从面板齿轮进入同一个窗口。 / Opens the settings window, also available through the tray gear. |
| 退出 / Exit | 结束后台应用，通知图标、浮标与全局快捷键随之关闭。下次在开始菜单重新启动。 / Ends the background process and removes its icon, handle and global hotkeys. Restart from Start. |

**结果 / Result**  正常启动后的主要入口是任务栏图标和边缘浮标。关闭设置窗口只关闭设置；隐藏、关闭设置和退出分别对应三种状态。 / The normal entry points are the notification icon and edge handle. Closing Settings, hiding the tray and exiting the app are distinct states.

<!-- page -->

## 2. 展开侧栏并识别控件 / Expand the edge panel

**操作 / Procedure**  把指针移到边缘浮标，等托盘展开。展开后把指针移进面板，避免它因指针离开而收起。在设置窗口打开时也可操作浮标。如果目前只想触发一次显示，可用通知区的“显示 TrayDrop”。

Move the pointer onto the edge handle and wait for the panel to expand. Move into the panel to keep it visible. The handle remains available with Settings open. Use **Show TrayDrop** in the notification area to bring it up directly.

![图 3　侧栏控件，从短把手到搜索、排序、更多、设置 / Figure 3. Edge controls: dock grip, Search, Sort, More and Settings](figures/tray-toolbar.png)

| 位置 / Location | 控件与作用 / Control and purpose |
| --- | --- |
| ① 顶部短把手 / Top grip | 拖动整个面板。靠近支持的屏幕边缘时会出现停靠预览，松手确认。 / Drag the panel. A docking preview appears near a supported edge; release to commit. |
| ② 工具栏左一 / First from left | 放大镜“搜索”。把普通工具栏切换成搜索输入。 / **Search** replaces the normal toolbar with a search field. |
| ③ 工具栏左二 / Second from left | “筛选和排序”。同一个菜单包含排序模式和文件类型筛选子菜单。 / **Filter and sort** contains ordering commands and a file type submenu. |
| ④ 工具栏右二 / Second from right | “更多操作”。进入删除所选、复制全部、导出 ZIP 或文件夹。 / **More actions** contains remove selection, copy all, and ZIP or folder export. |
| ⑤ 工具栏右一 / Rightmost | 齿轮“设置”。打开外观、快捷键、局域网访问、自启动及关于。 / **Settings** opens Appearance, Hotkeys, LAN access, Startup and About. |
| 列表及状态提示 / List and status chips | 中部显示卡片和分组。选中、筛选或搜索时出现独立状态条与对应清除命令。 / The center shows cards or groups, and active selection, filter and search expose their own status and clear controls. |

<!-- page -->

## 3. 收集一批附件 / Assemble a batch

![图 4　真实空面板与暂存合成文件后的面板 / Figure 4. Live empty panel and panel with synthetic attachments](figures/tray-states.png)

### 3.1 从资源管理器拖入 / Drag from Explorer

**前提 / Prerequisite**  附件已下载到本机，并能在资源管理器中访问。可用两份 DOCX、一份 PDF、一张 PNG 和一个文件夹练习。 / Make the attachments available on disk in Explorer. Practice with two DOCX files, a PDF, a PNG and a folder.

1. 在资源管理器选中文件。拖向屏幕边缘的 TrayDrop 浮标，等面板展开。 / Select files in Explorer. Drag them toward the TrayDrop edge handle and wait for the panel to expand.
2. 继续把指针移进面板的放置区域，在出现接收反馈后松开鼠标。 / Continue into the drop area and release when the intake feedback appears.
3. 核对卡片名称及数量。从另一文件夹重复拖入，已有卡片会与新增卡片同存。 / Check card names and counts. Repeat from a second folder to append to the same set.
4. 再拖一次刚才的同一个文件。相同路径保持一个条目。同名文件在不同目录时可以各保留一个条目。 / Drop one of the same files again. The same path has one entry; equal names at distinct paths can coexist.

### 3.2 用快捷键或系统剪贴板 / Capture by shortcut or clipboard

- **主动收集 / Explicit capture**  关闭剪贴板监听。在资源管理器让目标窗口处于前台，选中文件，按设置里“将文件资源管理器中的选中项目存入托盘”的组合键，默认 **Ctrl+Alt+S**。核对暂存提示。 / With monitoring off, foreground Explorer, select the files and use the configured capture shortcut, normally **Ctrl+Alt+S**. Check the staging notification.
- **自动收集 / Automatic intake**  在“设置 → 快捷键”开启“自动将复制到系统剪贴板的文件加入托盘”。在资源管理器选中文件并按 **Ctrl+C**。启用监听后主动收集快捷键暂停。 / Turn on file clipboard monitoring under **Settings → Hotkeys**. Select files in Explorer and press **Ctrl+C**. The explicit capture shortcut is suspended while monitoring is on.
- **聊天附件 / Chat attachments**  客户端如果只复制链接或文本，先使用其下载或另存为功能。然后从本地位置拖入，或按上述方法收集。 / If a client copies only text or a link, download the attachment first, then stage it from its local location.

**结果 / Result**  组合已经准备好，源文件位置保持原样。当前桌面客户端能否直接提供可复用的系统文件数据，取决于该客户端。 / The batch is ready and its source locations are unchanged. Direct capture from a chat client depends on the system file data it exposes.

<!-- page -->

## 4. 重复投递同一组附件 / Reuse the same batch

### 4.1 先交第一份，再交第二份 / Deliver to two destinations

1. 展开托盘，核对这次要发送的附件。为练习准备两个空文件夹，分别代表“负责人”和“项目群”。 / Expand the tray and review the expected attachment set. For practice, create two empty destination folders as stand-ins for the manager and group.
2. 选择 **更多操作 → 复制托盘全部内容**，或按已配置快捷键，默认 **Ctrl+Alt+C**。看到“已复制 N 个项目”时核对数量。 / Choose **More actions → Copy all tray contents** or press the assigned shortcut, normally **Ctrl+Alt+C**. Compare the count in the copied notification.
3. 切换到第一个目标，按 **Ctrl+V**。在资源管理器核对粘贴的文件，在聊天应用核对附件列表，再由你决定是否发送。 / Switch to the first destination and press **Ctrl+V**. Verify the pasted files in Explorer or the pending attachments in the chat, then send when ready.
4. 切换到第二个目标再粘贴。若中途剪贴板被替换，从 TrayDrop 重新复制全部，再粘贴到第二个目标。 / Repeat at the second destination. If another operation replaced the clipboard, copy the batch from TrayDrop again.

**范围 / Scope**  “复制托盘全部内容”会遍历整个托盘中的有效条目，搜索、文件类型筛选与勾选均不缩小该命令范围。源文件不存在或 Windows 无法打开时，复制会跳过该条目。需要精确子集时，改用勾选后拖出、按序号复制，或先在资源管理器准备交付副本。

**Copy all tray contents** iterates all available tray entries. Search, type filters and checkboxes do not limit it. Unavailable or inaccessible files are skipped. For a precise subset, drag selected cards out, copy one item by index, or assemble delivery copies in Explorer.

### 4.2 用拖出交付一个条目或一个子集 / Drag one item or a subset out

按住卡片主体拖到资源管理器目录，或拖到支持接收文件的窗口。拖未勾选卡片时，以该卡片作为拖出对象；拖已勾选卡片时，托盘会以当前可见列表中的已选条目作为候选。接收窗口决定是否接受此次拖放。复制路径则只把一段文本放入剪贴板，不能作为文件附件粘贴。

Drag the body of a card to an Explorer folder or another file-drop target. An unchecked card starts a single-item drag. Dragging a checked card uses selected entries in the filtered list as candidates. The target decides whether it accepts the drop. **Copy path** handles plain text and does not put a file attachment on the clipboard.

<!-- page -->

## 5. 搜索文件 / Search the tray

![图 5　搜索条件、PDF 筛选与合成文件结果 / Figure 5. Search, PDF filter and matching synthetic file](figures/search.png)

**适用场景 / When to use it**  已加入的文件数量较多，知道名称片段、扩展名、来源目录或类型文字。 / Use search when you know part of a name, an extension, a source folder or a type label.

1. 在工具栏点击放大镜。搜索框会替换普通工具栏并接受输入。 / Click the magnifier. A search field replaces the normal toolbar and accepts input.
2. 输入 `Specification` 或 `.pdf`。列表实时更新。匹配字段包括文件名、源路径、类型显示文字和扩展名，忽略大小写与字符宽度。 / Enter `Specification` or `.pdf`. Results update live. Matching checks the name, path, type label and extension, ignoring case and character width.
3. 如同时启用了筛选，检查“当前筛选”和搜索条件。结果必须同时满足两个条件。 / If a type filter is active, check both status chips. A result must satisfy both conditions.
4. 点击搜索行的叉号退出输入模式并保留查询。输入框内按 **Esc** 则退出并清空查询。也可点击 **清除搜索** 单独清空。 / The search X restores the toolbar and preserves the query. Press **Esc** while the input has focus to close and clear it, or use **Clear search** to clear it separately.

| 面板反馈 / Panel feedback | 下一步 / Next action |
| --- | --- |
| 未找到匹配内容 / No matching results | 尝试文件名中更短的片段，或清除搜索后再查。 / Try a shorter fragment or clear the query. |
| 当前筛选和搜索没有交集 / No intersection | 清除其中一个条件，查看是哪一项缩小了结果。 / Clear one condition to see which is limiting the results. |
| 关闭输入后仍只显示少量文件 / Still seeing a subset | 看列表顶部的条件条，必要时清除搜索和筛选。 / Check the condition chips and clear the remaining constraints. |

<!-- page -->

## 6. 排序、分组和筛选 / Sort, group and filter

![图 6　排序命令与文件类型筛选菜单 / Figure 6. Sort commands and file type filter menu](figures/sort.png)

| “筛选和排序”命令 / Command | 用法和结果 / Use and result |
| --- | --- |
| 自定义顺序 / Custom order | 恢复手工次序。要拖动重排，先清掉搜索与类型筛选。固定项仍保持置顶。 / Restores manual order. Clear search and filters to reorder. Pins remain at the top. |
| 最新在前 / Newest first | 按加入托盘的时间降序，适合找刚收集的文件。 / Orders by staging time descending to find recent additions. |
| 最早在前 / Oldest first | 按加入托盘的时间升序，适合回看最初收集的文件。 / Orders by staging time ascending. |
| A 到 Z / A to Z | 按文件名排序，使用简体中文区域排序规则，忽略大小写与字符宽度，数字开头的名称排在其他名称后。 / Uses zh-CN name collation, ignoring case and width, and places names beginning with a number after the others. |
| 按文件类型分组 / Group by type | 固定项先显示，其他项按类型分组。点击组标题折叠或展开，同组条目仍属于托盘。 / Pins come first; remaining entries are grouped. Click a group header to collapse or reopen it. |
| 筛选文件类型 / Filter by file type | 选择 **全部文件、图片、PDF、文档、音频、视频、文件夹、其他**；条件条中可点“清除筛选”。 / Choose **All, Images, PDF, Documents, Audio, Video, Folders or Other**. Use **Clear filter** on the status chip. |

**分组与过滤的差别 / Grouping versus filtering.** 分组能显示更多类型，例如表格、演示文稿、压缩包与代码文件。当前“其他”筛选匹配未识别扩展名和无扩展名，已识别的表格或压缩包可在“全部文件”下按类型分组找到。

Grouping exposes additional categories such as spreadsheets, presentations, archives and code. The current **Other** filter matches unknown extensions and extensionless files. Find known spreadsheets or archives with **All files** and **Group by type**.

<!-- page -->

## 7. 文件卡片与预览 / File cards and preview

![图 7　合成文件的卡片右键菜单 / Figure 7. Context menu for a synthetic file](figures/card.png)

单击卡片打开预览。文件名旁的图标优先采用 Windows 关联图标。复选框用于选择，卡片主体供打开预览与拖出。按右键打开当前卡片的菜单。

Click a card to open its preview. The file icon normally reflects the Windows association. The checkbox is for selection and the card body is for preview or drag-out. Right-click the card for its context menu.

| 命令 / Command | 操作结果 / Result |
| --- | --- |
| 预览 / Preview | 现场查看名称、类型、路径、加入时间和状态。图片显示图像，常见纯文本显示最多约 12,000 个字符。文件夹显示信息。 / Shows name, type, path, time and status. Supported images render visually, common text formats show up to about 12,000 characters, and folders display metadata. |
| 打开 / Open | 请求 Windows 用默认关联打开文件，文件夹交给资源管理器。PDF、DOCX 等可用此命令交给外部程序。 / Asks Windows to open the file in its default app or the folder in Explorer. Use this for PDFs and Word documents. |
| 打开所在位置 / Open file location | 文件有效时在资源管理器中定位并选中文件；文件夹有效时打开文件夹。源不可用时会尝试最近的现存父目录。 / Selects an available file in Explorer or opens an available folder. For stale paths it tries the nearest existing parent. |
| 固定／取消固定 / Pin or unpin | 切换置顶状态，见第 8 章。 / Toggles placement in the pinned section. |
| 选择／取消选择 / Select or deselect | 切换当前卡片的勾选状态，与固定独立。 / Toggles selection independently of pin status. |
| 复制路径 / Copy path | 复制源路径文本，适合粘贴到资源管理器地址栏或记录。 / Copies source-path text for Explorer's address bar or notes. |

预览的右上角关闭按钮返回列表。支持的图片包括 PNG、JPEG、BMP、GIF、WebP。纯文本支持 TXT、MD、CSV、JSON、XML、LOG、CS、XAML。界面显示“暂不支持预览此类型”时，可用“打开”继续操作。

Use the close control in the preview to return to the list. Image support includes PNG, JPEG, BMP, GIF and WebP. Plain text support includes TXT, MD, CSV, JSON, XML, LOG, CS and XAML. Choose **Open** if the preview reports that a format is unsupported.

<!-- page -->

## 8. 多选、固定和手工重排 / Select, pin and reorder

![图 8　已选数量、全选、取消选择与固定标识 / Figure 8. Selected count, Select all, Clear selection and pin indicator](figures/tray-selected.png)

### 8.1 选择多个条目 / Select multiple entries

1. 勾选卡片的选择框，或右键选择“选择”。面板会显示“已选择 N 项”及“全选”“取消选择”。 / Check a card or choose **Select** from its context menu. The selection chip provides a count and **Select all** / **Clear selection**.
2. 点击 **全选** 选中当前可见列表所对应的条目。此前已选而被搜索或筛选遮住的条目可能仍是选中状态。 / **Select all** selects items in the current visible-list model. Earlier selections hidden by search or filtering can remain selected.
3. 处理子集前先点击 **取消选择** 清除整个托盘的勾选，再重新勾选目标项。准备删除前，清除搜索和类型筛选、核对选中总数和名称。 / Before acting on a subset, use **Clear selection**, then reselect just the intended items. Clear conditions and review the count and names before removing.
4. 需要拖出选中项时，从其中一张已勾选卡片的主体开始拖动。 / To drag the selection out, begin dragging on one of its checked cards.

### 8.2 固定高频文件 / Pin a frequently used file

右键目标卡片，点 **固定**。已固定项目排到顶部，使用大头针图标和强调背景提示。再次右键点 **取消固定**，恢复其普通排序位置。固定状态会随托盘保存；用户明确勾选固定项后，仍可通过“删除所选项目”移除其引用。

Right-click the card and choose **Pin**. The item moves to the top with a pin icon and accent background. Choose **Unpin** to return it to normal ordering. Pins persist with the tray. A deliberately selected pin can still be removed from the tray by the remove command.

### 8.3 手工调整顺序 / Set the manual order

1. 选 **筛选和排序 → 自定义顺序**。删除查询并选 **全部文件**。 / Select **Filter and sort → Custom order**. Clear the query and select **All files**.
2. 使用卡片上专用于重排的窄拖动把手，在列表中上下拖动。卡片主体用于拖出文件。 / Use the narrow reorder grip on the card to drag within the list. The card body initiates drag-out.
3. 松手，核对相邻项目位置。固定区优先级依旧有效。 / Release and check neighboring positions. Pin priority still applies.

<!-- page -->

## 9. 更多操作：复制与导出 / Copy, remove and export

![图 9　更多操作菜单的四个命令 / Figure 9. Four commands in More actions](figures/tray-more.png)

| 菜单项 / Command | 操作步骤与结果 / Procedure and result |
| --- | --- |
| 删除所选项目 / Remove selected items | 勾选后打开菜单执行。未选时显示“请先勾选要删除的项目”。处理范围是全部已勾选条目，包括条件下隐藏的勾选。只从托盘移除引用，原路径文件仍在。 / Check the cards first. With no selection the app prompts you to select. All checked items are affected, including hidden selections. The source files remain on disk. |
| 复制托盘全部内容 / Copy all tray contents | 点击后查看“已复制 N 个项目”，到支持文件粘贴的目标按 Ctrl+V。当前搜索、筛选和勾选不改变复制范围。 / Check the copied count, then press Ctrl+V at a compatible target. Search, filter and selection do not limit the scope. |
| 导出为 ZIP 压缩包 / Export as ZIP | 选择保存目录和文件名，默认建议名带时间戳。生成包含有效源项目的压缩包。取消保存返回托盘。 / Choose a folder and name for a ZIP; the suggested name contains a timestamp. Available files and folders are packaged. Cancel returns to the tray. |
| 导出到文件夹 / Export to folder | 选择一个父目录。应用在其中创建带时间戳的 TrayDrop 导出子目录，将有效源项目复制进去。 / Pick a parent folder. TrayDrop creates a timestamped export subfolder and copies the available sources into it. |

**导出后检查 / Verify exports.** 打开产物核对文件名、数量和子目录。应用为同名条目生成可区分的目标名。对多位收件人交付同一版文件时，可以把经过核对的 ZIP 作为固定交付产物。选择目标目录时留意磁盘空间和访问权限。

Open the result and verify names, counts and subdirectories. The app disambiguates conflicting output names. A reviewed ZIP can serve as a stable delivery set for multiple recipients. Check available disk space and write permission at the destination.

<!-- page -->

## 9.1 命令作用范围速查 / Command scope at a glance

在含 5 项的托盘中，假设搜索只显示第 3 项，且之前勾选了第 1 项。这个例子能说明为什么有些命令仍会作用于看不见的条目。

Suppose a five-item tray is searched down to item 3, and item 1 was checked earlier. This example shows how different commands handle entries outside the current view.

| 命令 / Command | 读取范围 / Scope | 当前例子 / Example |
| --- | --- | --- |
| 复制托盘全部内容 / Copy all | 主列表中的有效源。 / Available sources in the master collection. | 五项源文件均有效时，写入五项。 / Publishes five if all sources are available. |
| 第 1 项序号复制 / Copy index 1 | 搜索筛选后的有序列表。 / Filtered and sorted item list. | 第 3 项在当前列表排第一，复制它。 / Copies item 3, first in the current list. |
| 全选 / Select all | 给当前列表条目追加勾选。 / Adds checks to the current filtered list. | 第 1 项和第 3 项都可能处于勾选。 / Items 1 and 3 can both be checked. |
| 拖出已勾选的当前卡片 / Drag a checked visible card | 当前列表中选中且有效的条目。 / Checked, valid entries in the filtered item list. | 从已勾选的第 3 项拖出时，第 1 项仍不可见，因此不参与。 / Dragging checked item 3 does not include hidden item 1. |
| 删除所选项目 / Remove selected | 托盘中全部已勾选条目。 / All checked entries in the master collection. | 若第 1、3 项均被勾选，两条托盘引用都被移除。 / Removes both tray references if both are checked. |
| 导出 ZIP 或文件夹 / ZIP or folder export | 主列表中的有效源。 / Available sources in the master collection. | 源文件均有效时，导出包含五项。 / Exports all five when sources are available. |

**操作建议 / Procedure tip**  如果只想交付一份已筛出的附件，用序号复制或卡片拖出。若要批量移除，先清除搜索和筛选，取消原勾选，再选中确认要移除的卡片。

To deliver one visible attachment, use indexed copy or drag its card out. To remove a subset, clear filters and search, clear existing checks, then select the exact cards to remove.

<!-- page -->

## 10. 设置导航与外观 / Settings and appearance

![图 10　外观页与五个设置入口 / Figure 10. Appearance and the five Settings pages](figures/settings-appearance.png)

**打开 / Open**  点击展开面板齿轮，或用通知区右键“设置”。按 ① 左上角三横线可在带标签与仅图标之间切换。② 左栏各页独立切换，右侧内容随当前页变化。

Use the gear on the tray or right-click its notification icon and choose **Settings**. ① The hamburger button toggles labels and icons-only mode. ② Each navigation item changes the page on the right.

| 外观控件 / Appearance control | 用法和反馈 / Use and feedback |
| --- | --- |
| ③ 浮标位置 / Handle position | **右侧、左侧、顶部**。选择后浮标移到对应边缘；工具栏上方的短把手也可拖动停靠。 / **Right, Left, Top**. The handle moves to that edge. You can also drag the panel's top grip to dock. |
| ④ 位置偏移 / Position offset | 调整浮标沿边缘的位置。左、右侧从上向下，顶部从左向右。0.50 是中点附近。 / Moves along that edge: top to bottom on a side, left to right on top. 0.50 is near the midpoint. |
| ⑤ 显示位置策略 / Display strategy | **主显示器**固定目标为主屏；**鼠标所在显示器**让收起的浮标跟随指针所在屏幕，展开时使用已选工作区。 / **Primary display** targets the main screen. **Display under pointer** follows the pointer while collapsed and holds its selected work area during expansion. |
| ⑥ 展开面板大小 / Expanded size | **紧凑 300×480、标准 320×560、宽松 360×640**，为应用的预设尺寸参数。手工拖动可调整展开面板，保存为自定义；实际可见尺寸受缩放和工作区限制。 / The **Compact 300×480, Standard 320×560, Relaxed 360×640** presets are application dimensions. Drag to resize and save Custom. Visible size depends on scaling and work area. |
| ⑦ 恢复默认设置 / Restore defaults | 重置应用设置，包括快捷键、剪贴板监听、局域网配置和外观，保留设置窗口位置和首次引导标志。执行前记录自定义设置。 / Resets application settings including hotkeys, monitoring, LAN and appearance. It retains Settings-window bounds and onboarding state. Record any custom values first. |

<!-- page -->

## 11. 快捷键与自动收集 / Hotkeys and capture

![图 11　快捷键输入、文件剪贴板监听与注册状态 / Figure 11. Shortcut fields, file clipboard monitoring and registration status](figures/settings-hotkeys.png)

| 控件 / Control | 默认动作或状态 / Default and effect |
| --- | --- |
| 显示或隐藏托盘与浮标 / Show or hide tray and handle | **Ctrl+Alt+T**。在应用运行时全局切换可见性。 / Toggles visibility globally while TrayDrop is running. |
| 复制托盘全部内容 / Copy entire tray | **Ctrl+Alt+C**。将有效文件写入系统剪贴板。若截图中的机器使用其他组合，以本机配置为准。 / Publishes available files to the clipboard. Existing configurations may differ from defaults. |
| 自动将复制到系统剪贴板的文件加入托盘 / Monitor file clipboard | 默认关闭。打开后监听 Windows 文件数据，忽略纯文本和 TrayDrop 自己写回的文件。 / Off by default. When enabled, captures Windows file data and ignores plain text and the app's own writes. |
| 将资源管理器选中项目存入托盘 / Capture Explorer selection | **Ctrl+Alt+S**，监听开启时暂停。需有一个有效的资源管理器文件选择。 / Requires an active Explorer file selection and is suspended during monitoring. |
| 按托盘顺序复制第 1–9 项 / Copy by index | **Ctrl+Alt+1…9**。按当前搜索、筛选和排序后的列表计算位置，分组标题不占编号。组折叠时列表模型中的条目仍可能计入。 / Uses the filtered and sorted list. Group headers do not count, though collapsed groups can still contribute underlying entries. |
| 快捷键状态条 / Hotkey status | 确认注册状态。组合被系统或别的软件占用时，可显示冲突及回退状态。 / Reports registration, conflicts and fallback status. |

**改键 / Rebind.** 点击相应输入框，按修饰键与字母或数字。序号键一栏用修饰键加数字 **1** 设置同组前缀。应用内重复组合会被拒绝。Windows 键组合不可配置，左、右 Alt 由 Windows 作为同一类修饰键处理。完成后看状态条，回到资源管理器用合成附件确认动作。

Focus the field and press a modifier plus a letter or digit. For index copy, a modifier plus **1** changes the shared prefix. Duplicate app shortcuts are rejected. Windows-key shortcuts cannot be configured, and left and right Alt share the same Windows modifier. Confirm the status and test against a disposable file in Explorer.

<!-- page -->

## 12. 局域网访问 / Access from the local network

![图 12　局域网开关、端口和密码输入，实际密码已遮盖 / Figure 12. LAN switch and inputs, password value masked](figures/settings-lan.png)

**前提 / Prerequisites**  电脑上的 TrayDrop 正在运行。电脑与接收设备位于允许互访的同一网络。先用合成文件确认地址和返回结果，再决定是否使用真实附件。 / Keep TrayDrop running on the PC. The receiving device needs a network path to the PC. Verify with a synthetic attachment first.

1. 进入 **设置 → 局域网访问**，打开“允许局域网通过浏览器或 WebDAV 访问暂存文件”。关闭时端口和密码输入不可用。 / Open **Settings → LAN access** and enable the switch. Port and password inputs are disabled when the feature is off.
2. 核对端口，默认 **17880**。保留或输入访问密码。截图对实际密码做了遮盖。 / Check the port, normally **17880**, and keep or enter the access password. The screenshot masks the actual value.
3. 在接收设备浏览器输入 `http://电脑的局域网IP:端口/tray/`。若浏览器要求登录，填写任意用户名，并填入设置页所示密码。使用 WebDAV 文件管理器时同样填写地址与凭据。 / On the receiving device open `http://PC-LAN-IP:port/tray/`. If prompted, enter any username and the configured password. Use those values in a WebDAV file manager as well.
4. 浏览列表，下载所需文件。结束使用后关闭开关，或退出 TrayDrop。 / Browse and download the desired files. Turn off access or exit TrayDrop when done.

**行为边界 / Boundaries**  此功能为只读。运行时启用 HTTP 服务，密码验证并不为连接加密。用于可信局域网，勿在公网转发端口。同网设备访问失败时，按第 14 章核对地址、网络隔离、端口及防火墙状态。 / The feature is read-only. It serves HTTP, and password authentication does not encrypt traffic. Use it on a trusted LAN and avoid public port forwarding. See Section 14 for connection checks.

<!-- page -->

## 13. 自启动、关于和更新 / Startup, About and updates

![图 13　自启动状态与关于页版本信息 / Figure 13. Startup status and installed version on About](figures/lifecycle.png)

### 自启动 / Startup

1. 打开 **设置 → 自启动**，查看“开机时自动启动 TrayDrop”及其下方状态。 / Open **Settings → Startup** and inspect the switch and status.
2. 打开开关时，应用请求 Windows 启用其启动任务。关闭时禁用下一次登录自动启动。当前会话中的应用继续运行。 / Turning it on requests Windows to enable the startup task. Turning it off disables future automatic launching without stopping the current session.
3. 核对状态。若显示“开机启动未被系统允许”或“当前系统不支持此方式”，在 Windows 的启动应用管理中核对限制。 / Confirm the result. If the app reports that startup is not allowed or not supported, inspect Windows Startup Apps and relevant policy.

### 关于 / About

“关于”页显示产品名和安装版本。测试电脑实际显示 **0.2.1.0**。点击 **去 Microsoft Store 更新** 打开产品页，获取进度及安装由 Microsoft Store 管理。打开更新页与完成更新是两个不同步骤。

**About** shows the product name and installed version. The test machine reported **0.2.1.0**. **Go to Microsoft Store to update** opens the product listing; package installation and progress are managed by the Store.

<!-- page -->

## 14. 故障排查 / Troubleshooting

| 症状 / Symptom | 按顺序检查 / Check in order |
| --- | --- |
| 找不到浮标 / Handle missing | 查通知区隐藏图标；点击“显示 TrayDrop”；检查主屏及其他显示器边缘；确认应用正在运行。 / Check overflow, use **Show TrayDrop**, look along all relevant display edges, and verify the process is running. |
| 指针一离开侧栏就收起 / Panel collapses | 浮标按需显示。展开后把鼠标停在面板内；需要查看时重新展开。搜索、菜单和拖动有单独的交互状态。 / Keep the pointer inside while reading, or reopen the panel. Search, flyouts and dragging have their own interaction states. |
| 拖入没出现新卡片 / No new card after drop | 确认可访问的本地文件，检查是否已按相同路径暂存，再清除搜索与筛选。 / Confirm a local accessible file, test a new source path, and clear search and filters. |
| 按 Ctrl+V 只有文字或无法附加 / Paste fails or pastes text | 确认使用“复制托盘全部内容”或序号复制，未被其他软件或复制路径覆盖；先在空目录粘贴验证，再试目标客户端。 / Verify a file-copy command was used and the clipboard was not replaced. Paste into an empty Explorer folder before trying the client. |
| 源文件已移动或删除 / Source moved or deleted | 找到新位置并重新暂存，移除旧条目。若原路径恢复，可再次打开或复制验证。 / Stage the new location and remove the stale reference. If restored to the old path, retry opening or copying. |
| 快捷键没响应 / Hotkey does not fire | 看快捷键状态条；检查组合冲突，主动捕获时关闭监听并在前台资源管理器选中文件。 / Check registration, conflicts, and whether monitoring suspends explicit Explorer capture. Keep the Explorer selection active. |
| 局域网打不开 / LAN access fails | 确认同网并使用主机局域网 IP、实际端口、正确密码。主机可测试同端口服务，接收端再排查访客网隔离或 Windows 防火墙。 / Verify network reachability, host IP, port and password. Check local service first, then isolation and firewall. |
| 找不到导出结果 / Export not found | ZIP 看保存选择器指定的位置；文件夹导出看所选父目录及时间戳子目录。核对目标可写、源有效。 / Check the explicit ZIP path or timestamped folder beneath the selected parent. Verify output permission and source availability. |

<!-- page -->

## 15. 操作实测与证据 / Live checks and evidence

| 编号与范围 / ID and scope | 结果 / Outcome |
| --- | --- |
| A　设置导航、五页、侧栏与空托盘 / Settings navigation, five pages, edge and empty tray | 实测打开五页，关于显示 0.2.1.0；通知区显示、收起、设置和退出均已触发。 / Opened five pages; About showed 0.2.1.0. Show, collapse, Settings and Exit worked from the notification area. |
| B　无勾选时执行删除 / Remove with no selection | 出现“请先勾选要删除的项目”。 / A selection prompt appeared. |
| C　监听与重复路径 / Monitoring and duplicate paths | 文件剪贴板写入 5 个合成项目；同路径重复输入后仍为 5 项。 / Five synthetic entries captured; duplicate input left five. |
| D　搜索、排序及筛选 / Search, sorting and filtering | 实测关键词和 PDF 筛选共同保留合成 PDF。逐项打开排序命令，未比较每种排序的完整结果。 / The sample PDF survived both search and filter. Sort controls were exercised without comparing every resulting order. |
| E　预览、固定与复制路径 / Preview, pin and copy path | 固定状态成功写入，复制路径返回合成文件路径。预览和取消固定未完成稳定复测。 / Pinning wrote the expected state and Copy path returned the sample path. Preview and unpin were not consistently verified. |
| F　批量与序号复制 / Batch and indexed copy | 系统文件剪贴板分别读到 5 个和 1 个条目。 / The system clipboard exposed five and one file-drop entries, respectively. |
| G　ZIP 与文件夹导出 / ZIP and folder export | ZIP 选择器实测生成压缩包，核对 5 个顶层项目。已打开文件夹选择器；本轮未确认目标子目录。 / The ZIP picker produced an archive with five top-level items. The folder picker opened; the expected output folder was not verified. |
| H　删除引用保留文件 / Remove a reference, retain the source | 合成文件仍为 5 个，暂存剩 4 个。 / All five source fixtures remained and four entries stayed staged. |
| I　版本、外观与局域网 / Version, appearance and LAN | 三个浮标位置、三个尺寸预设、两个显示策略、偏移和恢复默认均写入预期配置。本机 WebDAV 对合成列表返回 HTTP 200，测试后关闭。 / The position, size, monitor policy, offset and defaults changes persisted as expected. WebDAV returned HTTP 200 for the synthetic list on loopback and was disabled afterward. |
| J　更新按钮与启动状态 / Store command and startup status | 打开了关于与自启动页，并点了商店跳转。没有执行更新或模拟系统登录。 / Opened About and Startup and clicked the Store link. Update installation and sign-in were outside this check. |
| K　双屏、接收端与系统策略 / Displays, receiving clients and OS policy | 拖入拖出、重排、快捷键改绑、混合 DPI、跨设备 LAN、实际聊天发送和登录自启仍待完整验收。 / Drag/drop, reorder, remapping, mixed DPI, cross-device LAN, chat delivery and startup on sign-in need further validation. |

**覆盖口径 / Coverage.** 截图和实测使用 Windows 桌面上的已安装版本与合成附件。对每项只记录验证到的结果。代码解释以源码基线为准；不同机器上的第三方聊天接收、双屏 DPI 和系统策略仍需按各自环境复核。

Screenshots and live checks used the installed Windows build and synthetic attachments. Each entry reports only the outcome observed. Engineering notes use the source baseline. Third-party chat clients, mixed-DPI monitors and Windows policy should be verified in their own environments.

<!-- page -->

## 16. 需求来源与验收矩阵 / Origins and acceptance matrix

作者的需求来自一种重复出现的办公动作：在多个来源收齐文件，向多个接收方发送相同组合。优先要解决的是重复寻找和材料漏项。早期开发计划以 OPPO、华为的移动文件中转站作为交互参考，以 Windows 11 的 Snap Layouts 作为边缘浮层的视觉参考。

The underlying need is a repeated office task: collect files across several sources and reuse the same set for multiple recipients. The initial target is duplicate searching and missed attachments. Early design notes reference OPPO and Huawei mobile transfer stations and the Windows 11 Snap Layouts flyout.

| 需求 / Requirement | 工程落点 / Implementation | 验收条件 / Acceptance |
| --- | --- | --- |
| R1 多来源收集 / Multi-source staging | 拖放、资源管理器捕获和可选文件剪贴板监听。 / Drag/drop, Explorer capture and optional monitoring. | 从不同目录加入三个文件，同路径重复加入后仍为三项。 / Add three paths from multiple folders and repeat one; still three entries. |
| R2 重复投递 / Reuse a batch | Windows 文件剪贴板、拖出和独立导出。 / Windows file clipboard, drag-out and export. | 把同一批合成文件投递到两个空目标，件数与内容一致。 / Deliver the batch to two empty destinations and compare count and content. |
| R3 持续暂存 / Persistent staging | 元数据 JSON、排序索引、固定状态及缺失检查。 / JSON metadata, order, pins and missing-source checks. | 重启后恢复顺序与固定项；移动一个源后有缺失提示。 / Restore order and pins on restart and show that a moved source is missing. |
| R4 低打扰入口 / Low-disruption access | 后台常驻、浮标、通知区和全局热键。 / Resident app, handle, notification icon and global hotkeys. | 在不同交互状态中可调出、收起并继续此前任务。 / Reopen or collapse the tray and resume the previous task. |
| R5 选用局域网读取 / Optional LAN read access | 单独开关、访问验证、只读请求。 / Dedicated switch, authentication and read-only operations. | 在测试网络上验证可浏览和下载，关闭后无法连接。 / Verify browse/download on a test network and no connection after disabling. |

[TrayDrop 开发计划 / Development plan](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/DEVELOPMENT_PLAN.md)

<!-- page -->

## 17. 系统概设与模块职责 / Architecture and module responsibilities

![图 14　TrayDrop 组件和文件数据流 / Figure 14. TrayDrop modules and file flow](figures/architecture.png)

| 模块 / Module | 输入、职责与输出 / Inputs, responsibility and outputs |
| --- | --- |
| App.xaml.cs 和 TrayIconService | 应用激活、单实例与通知区命令，协调设置和侧栏生命周期。 / App activation, single-instance policy, notification commands and window lifetime. |
| EdgeTrayWindow 与 EdgeIndicatorService | 浮标与展开使用同一个交互表面。处理动画、裁剪、显示器工作区及拖放、菜单、列表和剪贴板。 / One interactive surface changes between handle and panel. Owns geometry, animation, input and tray presentation. |
| TrayItem 与 TrayItemPersistenceService | 源路径、显示名、类型、时间、顺序和固定；从本地 JSON 恢复并重新判断源是否存在。 / Stores path, display name, type, timestamp, order and pin status; restores and rechecks availability. |
| SettingsWindow 与 AppSettingsService | 编辑并校验配置，保存到应用本地目录，通知已运行窗口与服务更新行为。 / Edits, validates and persists local preferences, then updates running components. |
| LanWebDavService | 按开关启动可选 HTTP 服务，读取有效托盘内容用于浏览和下载。 / Starts an optional HTTP service according to settings and serves available staged content. |

技术基础为 C#、WinUI 3、.NET 8、Windows App SDK 和 Win32 接口。核心状态分为托盘主列表、搜索筛选后的可见项、带类型标题的显示行。它们服务不同命令，解释了为什么“全选”与“复制全部”会得到不同范围。

The implementation uses C#, WinUI 3, .NET 8, Windows App SDK and Win32 APIs. Its master collection, filtered item collection and grouped display rows serve different operations. This explains the difference between **Select all** and **Copy all**.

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

**恢复 / Restore.** `TrayItemPersistenceService` 保存元数据快照，用 `SemaphoreSlim` 让写入串行，临时文件写好后替换 JSON。加载时重新验证路径、去重并按自定义顺序恢复。源不存在时留下可解释的缺失状态。保存失败被捕获，磁盘数据可能比当前界面旧。 [持久化源码 / Persistence source](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Services/TrayItemPersistenceService.cs#L32-L161)

`TrayItemPersistenceService` snapshots metadata, serializes writes with `SemaphoreSlim`, and replaces JSON after completing a temporary file. Loading sorts and deduplicates entries and rechecks their paths. Missing entries remain intelligible. Caught save errors can leave disk data older than what the UI shows.

**视觉状态 / UI states.**  收起与展开由窗口维护，`App` 负责延时收起和不同交互场景之间的协调。悬停、拖放、搜索、右键菜单与重排等场景分别控制收起时机。窗口根据工作区计算位置，展开期间锁定显示器，动画同步原生裁剪和可见面板。 [窗口源码 / Window source](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Views/EdgeTrayWindow.xaml.cs#L397-L461)

The window owns the collapsed and expanded states, and `App` coordinates delayed collapse and interaction-specific guards. Hover, file drag, search, flyouts and reorder affect collapse timing. Geometry uses the display work area, locks the display through expansion, and keeps native clipping aligned with the surface.

**交付副本 / Exported copies.**  ZIP 和文件夹导出先通过 Windows 选择器得到目标，再枚举有效源项目，分配不冲突的根名称，递归写入文件和文件夹。导出是额外磁盘输出，完成后应检查文件齐全。写入失败时会反馈错误，目标处可能已产生部分产物。

ZIP and folder exports resolve a destination with Windows pickers, enumerate available sources, assign unique root names and write files and folders recursively. These are separate disk outputs. Check completeness after export; a reported write failure can leave partial output.

**开发复核 / Developer setup.** 使用 Windows、Visual Studio 的 WinUI/MSIX 工具链及 .NET 8。打开 `TrayDrop.slnx` 选择 x64 构建。部署打包版本需要 Windows 可接受的签名与相应运行时。该仓库包含商店打包准备与发布检查清单。

Use Windows, a Visual Studio WinUI/MSIX toolchain and .NET 8. Open `TrayDrop.slnx` and build x64 first. Packaged deployment requires an accepted signature and the relevant runtime. The repository contains Store preparation and release checklists.

<!-- page -->

## 20. 从静态原型到可交付产品 / Development milestones and decisions

| 时间和提交 / Milestone and revisions | 过程、问题和交付 / Process, issue and outcome |
| --- | --- |
| 2026-07-12–13 · 7f84dbc, 047492f, 69f6e0b | 建立工程、开发计划与静态展开页，随后把入口改为后台常驻浮标。 / Set up the project and static panel, then reframed it as a resident edge utility. |
| 2026-07-13 · 193a0ce, 6b00a5d, adc17c4 | 从悬停预览到统一窗口表面，再接上真实数据输入，静态卡片成为可操作文件条目。 / Connected hover, a unified panel surface and real file intake. |
| 2026-07-13 · c4c817d, 7262c84, 193c3f7 | 加入重启恢复、缺失处理、拖出和首次使用引导，补上从收集到再使用的路径。 / Added recovery, stale-source handling, drag-out and first-run guidance. |
| 2026-07-13–19 · a398a86, 4197d38, f93203f, 78791c1 | 做商店打包，修签名、动画和尺寸保存。多屏目标锁定和原生窗口裁剪分别解决两类视觉错误。 / Prepared packaging and fixed signing, animation, sizing and two distinct display geometry problems. |
| 2026-07-19–21 · ba41c71, 542cd3b, 4f271f5, 6b6e0ed | 加入复制和导出，改为勾选后集中移除，扩展文件分类和图标，增强全局快捷键、多屏和单实例。 / Added delivery commands, centralized removal, expanded type handling and improved hotkeys, display handling and single-instance behavior. |
| 2026-07-21 至 10-02 · d313146, 36b1c9a, a28c4cb, 1ab31e2 | 可选只读访问成为独立设置页。高频文件可固定，使用排序、图标和强调色共同提示。 / Gave read-only LAN access its own Settings page and distinguished pins through order, icon and fill. |

**一条设计判断 / A design decision.** 动画最先暴露的问题看起来都像“面板跳了一下”，定位后分别修在目标显示器选择与窗口区域同步。把界面现象拆成可观察的状态后，就能分别回归测试指针跨屏、面板缩放和窗口裁剪。

Several early animation bugs looked like a panel jumping. Diagnosis separated display selection from synchronization of the native window region. That separation made it possible to test crossing a display, resizing and clipping independently.

[源码提交历史 / Revision history](https://github.com/Owenbigmilk/TrayDrop/commits/1ab31e25c478c14f9301dac52003fc5d9fc63691/)

<!-- page -->

## 21. 后续方向与参考 / Future work and references

| 下一步问题 / Question | 可验证的改进 / Measurable next step |
| --- | --- |
| 一套附件还是多套组合？ / One batch or several? | 试验命名组合和投递前卡片预览，记录误发、漏发及重新寻找的次数。 / Prototype named batches and a pre-delivery review; measure wrong files, omissions and repeat searches. |
| 引用还是发送版本快照？ / Reference or snapshot? | 试验可选快照，比较磁盘成本、耗时和使用旧版本的概率。 / Test opt-in snapshots with disk, time and version-error metrics. |
| 自动收集是否减少返工？ / Does monitoring reduce repeat work? | 用三处来源、五个合成附件、三个收件目标，对比资源管理器和 TrayDrop，交换试验顺序。记录耗时、窗口切换和误收集。 / Counterbalance Explorer and TrayDrop across three sources, five synthetic inputs and three destinations. Track time, context switches and unintended capture. |

**操作手册范式 / Manual structure.** Siemens TIA Portal 的官方说明用界面区域、操作前提、步骤、结果和关联任务串起复杂软件。本手册按这种读者路径编排，截图与编号解释来自 TrayDrop。 [Siemens TIA Portal](https://docs.tia.siemens.cloud/r/en-us/v20/introduction-to-the-tia-portal/help-on-the-information-system/general-remarks-on-the-information-system)

Siemens' official TIA Portal documentation combines interface areas, prerequisites, procedures, results and related tasks. This manual uses that reading pattern for TrayDrop's own interface.

**课程与申请 / Coursework and admissions.** NC State CSC 490 要求问题、需求、设计、实现、测试与安装；Stanford CS106B 强调问题与实现并列测试及反思；Sussex 要求说明模块及验证。MIT 的可选 Maker Portfolio 对代码项目还要求可访问代码库与可运行演示。 [NC State](https://csc.ncsu.edu/academics/undergrad/undergraduate-research-or-independent-study/) · [Stanford](https://web.stanford.edu/class/archive/cs/cs106b/cs106b.1228/assessments/final/) · [Sussex](https://www.sussex.ac.uk/ei/internal/forstudents/informatics/undergraduate/finalyearprojects/informationforstudents) · [MIT Admissions](https://mitadmissions.org/apply/firstyear/portfolios-additional-material/#maker-portfolio)

NC State lists problem, requirements, design, implementation, testing and setup. Stanford includes testing and reflection; Sussex asks for module and verification explanations. MIT's optional Maker Portfolio asks code projects for an accessible codebase and working demonstration.

**社区与工程写作 / Community and engineering writing.** Reddit 的桌面作品讨论建议解释用途、运行方式和技术栈，并让读者一眼看到软件；GitHub README 指南与公开课程模板分别提供快速入口和报告证据组织的实例。X 搜索没有找到直接相关且可核实的学生报告帖，X Engineering 的文章示范了按问题、改造和验证组织工程故事。 [Reddit](https://www.reddit.com/r/cscareerquestions/comments/sq0n9u/) · [GitHub Docs](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/about-readmes) · [GitHub 课程模板 / Course example](https://github.com/University-of-Colorado-Anschutz-Denver/CSCI-3508-Group-6/blob/main/documentation/05-final-report-template.md) · [X Engineering](https://blog.x.com/en/engineering/rebuilding-the-global-town-square-from-scratch)

Reddit's desktop-project discussion favors a visible example and an explanation of what the app does and how to run it. GitHub's README guidance and a public course template model quick entry points and evidence. No directly relevant student-report post on X was verified; the X Engineering example illustrates problem, intervention and verification.
