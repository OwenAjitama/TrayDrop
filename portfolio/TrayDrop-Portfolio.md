# TrayDrop 暂寄
**Windows 文件暂存工具｜双语项目概设与工程案例**
**A Windows file staging utility | Bilingual design and engineering case study**

![图 1：从多处收集到多次投递 / Figure 1. Collect across sources and reuse across destinations](figures/workflow.png)

同一组附件要发送给多个人时，最耗费注意力的步骤往往发生在发送之前：在聊天窗口、协作软件和本地文件夹之间找齐文件。TrayDrop 把这组文件暂存在 Windows 屏幕边缘，让用户在不同窗口里按需取用。

When several people need the same attachments, much of the effort comes before sending: finding the files across chats, collaboration tools, and local folders. TrayDrop stages the set at the edge of the Windows desktop so it can be reused in different windows.

**个人项目 · 单人开发，使用 AI 辅助 / Solo project developed with AI assistance**

技术快照 / Source snapshot: `1ab31e2`（2026-10-02）  
文档日期 / Report date: 2026-12-01  
[Microsoft Store 产品页 / Product listing](https://apps.microsoft.com/detail/9nv3dfq8d914?hl=zh-CN&gl=CN)

<!-- page -->

## 1. 想法来源与需求 / Origin and requirements

项目作者描述的典型场景是从 A 的聊天框找两份 Word、从 B 的聊天框找 PDF，再从企业微信、飞书和本地目录补齐文件。材料可能先发给领导，稍后又要发给同事或客户群。每换一个接收方就重找一遍，既耗时，也可能漏掉其中一份。这个场景来自作者的工作流观察。下述场景使用泛化角色，作为个人项目的需求输入。

The author described collecting two Word files from one chat, a PDF from another, and additional files from WeCom, Feishu, and local folders. The same set may go to a manager first, then to a colleague or a client group. Reassembling it for each destination takes time and creates opportunities for omissions. This is the author's workflow observation, illustrated with generic roles.

早期开发计划把 OPPO、华为的移动文件中转站列为交互参考，把 Windows 11 Snap Layouts 的浮层列为视觉参考。前者启发了跨窗口取用的操作，后者帮助形成边缘浮出、收起后让出工作区的设计。 [开发计划 / Development plan](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/DEVELOPMENT_PLAN.md)

The early development plan cites OPPO and Huawei's mobile file transfer stations as interaction references and the Windows 11 Snap Layouts flyout as a visual reference. One informed reuse across windows; the other informed an edge surface that leaves the workspace clear when collapsed.

| 需求 / Requirement | 可观察的完成条件 / Acceptance criterion |
| --- | --- |
| R1 多来源收集 / Collect from multiple sources | 将可访问的文件或文件夹依次加入同一个托盘。同一源路径只留下一个条目。 / Add accessible files or folders to one tray. The same source path produces one entry. |
| R2 重复投递 / Reuse a batch | 把有效托盘项复制为 Windows 文件剪贴板数据，并由支持文件粘贴的目标接收。 / Copy valid tray items as Windows file clipboard data for a compatible destination. |
| R3 保留暂存状态 / Restore staging state | 重启后恢复顺序与固定状态。源路径失效时保留可识别的缺失状态。 / Restore order and pin state after restart. Keep missing sources identifiable. |
| R4 减少界面占用 / Keep the workspace clear | 能通过边缘浮标展开和收起，移动到另一显示器时按所选策略定位。 / Expand or collapse via the edge handle and position the panel according to the display strategy. |

“组合”指同一托盘内的一组条目。接收应用自行决定能否粘贴文件，当前实现也依赖各来源提供系统可取用的本地文件，可先下载云端附件再收集。

A batch is a set of entries in one tray. The destination decides whether it accepts file paste, and the current implementation depends on accessible local files. Cloud attachments may need to be downloaded before staging.

<!-- page -->

## 2. 从原型到发布 / Development and release

日期和短哈希来自仓库提交。表格按可追溯的交付阶段整理，原型试错与提交内的验证提示仍可从历史查看。 [提交历史 / Commit history](https://github.com/Owenbigmilk/TrayDrop/commits/1ab31e25c478c14f9301dac52003fc5d9fc63691/)

Dates and short hashes come from Git. The milestones summarize traceable increments; the history preserves smaller experiments and checks recorded in commit messages.

| 阶段 / Stage | 过程与产出 / Process and outcome |
| --- | --- |
| 1 · 07-12 至 07-13 / Jul 12–13 | 创建工程和开发计划，先构建静态展开面板，确定卡片、空态与工具入口。 / Created the project and plan, then used a static panel to establish cards, the empty state, and controls. `7f84dbc` `047492f` |
| 2 · 07-13 / Jul 13 | 将定位改为后台常驻工具，接入通知区图标、边缘浮标和悬停展开，再统一浮标与面板的变形表面。 / Reframed the app as a resident utility, added the notification icon, handle and hover expansion, then unified the morphing surface. `69f6e0b` `193a0ce` `6b00a5d` |
| 3 · 07-13 / Jul 13 | 接入拖入、去重、排序和持久化，处理缺失源文件，随后实现拖出与首次运行引导。 / Added intake, deduplication, sorting and persistence, handled missing sources, then implemented drag-out and onboarding. `adc17c4` `c4c817d` `7262c84` `193c3f7` |
| 4 · 07-13 至 07-19 / Jul 13–19 | 准备 Store 素材和打包，修复 Beta 签名，改进主题与动画，并修复缩放时窗口裁剪不同步。 / Prepared Store materials and packaging, fixed beta signing, refined theming and animation, and synchronized clipping during resize. `a398a86` `4197d38` `78791c1` |
| 5 · 07-19 至 07-21 / Jul 19–21 | 加入批量复制与导出、调整删除交互和分类，继续解决多屏定位、快捷键冲突及重复进程。 / Added batch copy and export, revised removal and categorization, and improved multi-monitor placement, hotkey handling and single-instance behavior. `ba41c71` `542cd3b` `4f271f5` `6b6e0ed` |
| 6 · 07-21 至 10-02 / Jul 21–Oct 2 | 新增可选的局域网只读访问并独立成设置页。后续用排序优先级、图标和主题底色区分固定项。 / Added optional read-only LAN access and its own settings page. Later, ordering, an icon and themed fill distinguished pinned items. `d313146` `36b1c9a` `a28c4cb` `1ab31e2` |

值得保留的迭代证据是 `f93203f` 与 `78791c1`：前一个处理展开时目标屏幕变化和自定义尺寸保存，后一个处理视觉层与外层窗口裁剪不一致。两个问题表面上都像界面抖动或割裂，修复点分别在状态选择与窗口几何。

Two revealing iterations are `f93203f` and `78791c1`. The former fixed display selection during expansion and preserved custom sizing. The latter synchronized the visible surface with the outer window region. Similar-looking glitches required changes in different layers: state selection and window geometry.

<!-- page -->

## 3. 系统概设 / System design

![图 2：窗口、状态与系统接口 / Figure 2. Windows, state and operating-system interfaces](figures/architecture.png)

| 代码入口 / Entry point | 责任 / Responsibility |
| --- | --- |
| `App.xaml.cs` | 单实例启动，协调通知区图标、设置窗口、浮标和交互期间的收起行为。 / Enforces a single instance and coordinates the notification icon, settings, edge surface and collapse behavior. |
| `Views/EdgeTrayWindow.xaml(.cs)` | WinUI 3 面板与状态变换，处理拖放、剪贴板、筛选、排序、批量导出及窗口边缘计算。 / Hosts the WinUI 3 panel and transitions, drag-and-drop, clipboard, filtering, sorting, export and edge geometry. |
| `Models/TrayItem.cs` 与 / and `Services/TrayItemPersistenceService.cs` | 文件元数据、固定与缺失状态，以及本地 JSON 保存和恢复。 / Tracks file metadata, pin and missing states, and local JSON save and restore. |
| `Services/AppSettingsService.cs` 与 / and `Views/SettingsWindow.xaml(.cs)` | 保存和校验外观、快捷键等配置，向窗口传递设置变化。 / Validates and persists settings such as appearance and hotkeys and propagates changes to the window. |
| `Services/LanWebDavService.cs` | 受设置控制的同网访问入口，提供带访问验证的只读浏览与下载。 / Exposes an optional, authenticated, read-only browsing and download surface on the local network. |

技术栈为 C#、.NET 8、WinUI 3 / Windows App SDK 与 Win32 窗口接口。源路径、显示顺序和固定状态跨重启保存。文件正文在原路径，使用文件夹或 ZIP 导出时才产生单独的交付副本。

The implementation uses C#, .NET 8, WinUI 3 / Windows App SDK and Win32 window APIs. Paths, display order and pins survive restarts. File contents remain at their source paths; folder and ZIP exports produce separate copies for delivery.

<!-- page -->

## 界面走读 / Interface exhibit

![图 3：TrayDrop 外观设置实拍 / Figure 3. TrayDrop appearance settings](figures/appearance.jpg)

图中显示了作者提供的 TrayDrop 设置窗口。外观页可以调整浮标边缘、偏移、显示器策略和面板大小。左侧把快捷键、局域网访问、自启动与关于页分开，设置入口与日常暂存面板各有独立工作区。截图记录的是设置界面，批量收集和投递路径见图 1 及第 4 章。

The author's screenshot shows TrayDrop's settings window. Appearance controls the handle edge, offset, monitor policy and panel size. Separate navigation entries cover hotkeys, LAN access, startup and About, leaving the staging panel focused on handling files. The batch workflow is documented in Figure 1 and Section 4.

<!-- page -->

## 4. 代码走读 / Code walkthrough

### 4.1 收集与重复使用 / Intake and reuse

`AddDroppedItemsAsync` 从拖放数据包获取 `IStorageItem`，再交给 `AddStorageItemsToTrayAsync`。该方法按不区分大小写的路径匹配去重，添加文件类型、时间和顺序信息，刷新托盘后保存。为便于阅读，下列 C# 是从同一个方法摘出的完整去重条件。

`AddDroppedItemsAsync` reads `IStorageItem` values from the drop data and passes them to `AddStorageItemsToTrayAsync`. That method deduplicates paths case-insensitively, records type, time and order, refreshes the tray and saves. The C# excerpt shows the deduplication condition.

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

这条规则能挡住同一路径的重复拖入。同名异路径文件可以同时加入；同一个文件经不同路径找到时也可能产生独立条目。对于每批 m 个输入和 n 个已有条目，逐项扫描的路径比较最坏为 O(mn + m²)。可用带相同比较器的路径索引降低大批量加入的扫描开销，同时保留顺序列表。 [接收路径 / Intake path](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Views/EdgeTrayWindow.xaml.cs#L1861-L1928)

This rule catches repeated drops from the same path. Identical names in different directories remain valid; aliases can produce separate entries. For m inputs and n existing entries, the scan performs O(mn + m²) comparisons in the worst case. A path index using the same comparer could reduce the scan cost while preserving the ordered list.

`CopyAllItemsToClipboardAsync` 将有效路径解析回系统存储对象，写入 `DataPackage.SetStorageItems`，再用 `Clipboard.SetContent` 和 `Clipboard.Flush` 发布给接收应用。托盘仍保留这组引用，用户可以重新复制。手动收集可使用拖放或收集快捷键；启用文件剪贴板监听时也可从系统剪贴板接收。应用标记自己写入的文件路径，避免监听将自己的批量复制再次作为新输入。 [批量复制 / Batch copy](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Views/EdgeTrayWindow.xaml.cs#L3053-L3097)

`CopyAllItemsToClipboardAsync` resolves valid paths back to storage objects, puts them in a `DataPackage`, and publishes them using `Clipboard.SetContent` and `Clipboard.Flush`. The tray keeps the references for reuse. Intake can use drag-and-drop or a capture shortcut, with file clipboard monitoring available as an option. The app marks its own clipboard writes so monitoring can ignore the batch it just published.

<!-- page -->

## 5. 状态、恢复与边界 / State, recovery and boundaries

### 5.1 JSON 写入与恢复 / Saving and restoring JSON

`TrayItemPersistenceService.SaveAsync` 先拍摄元数据快照，再通过 `SemaphoreSlim` 串行写入。临时文件写完后覆盖目标文件，降低半写 JSON 覆盖旧列表的机会。异常处理优先保留运行中的托盘体验；保存异常会被捕获，界面状态可能领先于磁盘。恢复时按自定义顺序读取、剔除重复路径、重新检查文件存在性，并报告解析或恢复问题。 [持久化代码 / Persistence source](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Services/TrayItemPersistenceService.cs#L32-L161)

`TrayItemPersistenceService.SaveAsync` snapshots metadata, then serializes writes using a `SemaphoreSlim`. It completes a temporary file before replacing the target, reducing the chance that a partial write replaces valid JSON. Save errors are caught so that the running tray stays usable; the visible state can therefore be newer than disk. Restore sorts by custom order, discards duplicate paths, rechecks file existence and reports parsing or recovery issues.

### 5.2 浮标与面板 / Edge handle and panel

`App` 协调鼠标离开后延迟收起，同时考虑拖放、搜索和弹出菜单。窗口负责展开与收起动画、物理工作区坐标和裁剪。在鼠标所在显示器策略下，展开时锁定目标显示器，避免动画一半换屏。多屏验证要包含混合 DPI 和位置在主屏左侧的副屏。 [窗口状态 / Window states](https://github.com/Owenbigmilk/TrayDrop/blob/1ab31e25c478c14f9301dac52003fc5d9fc63691/Views/EdgeTrayWindow.xaml.cs#L397-L461)

`App` coordinates delayed collapse after pointer exit and accounts for drag-and-drop, search and flyouts. The window owns transition animation, physical work-area coordinates and clipping. In cursor-display mode it locks the target display during expansion, preventing a mid-transition jump. Multi-monitor verification should include mixed DPI and a secondary display left of the primary.

### 5.3 本地与局域网 / Local and LAN access

托盘元数据存放在应用本地目录。局域网功能作为独立的设置项，使用密码控制读取，传输使用 HTTP。这个设计让同网设备访问暂存内容，也让网络传输保密性依赖使用环境。默认本地工作流仍通过 Windows 拖放、粘贴或导出完成。

Tray metadata is kept in app-local storage. LAN access is a dedicated setting, uses a password for read access and transmits over HTTP. This design lets another device on the same network retrieve staged content; confidentiality in transit depends on the environment. The local workflow uses Windows drag-and-drop, paste or export.

<!-- page -->

## 6. 验证与交付 / Verification and delivery

**现有证据 / Recorded evidence.** `78791c1` 与 `6b6e0ed` 的提交说明记录了 x64 构建通过；`c4c817d` 列出了重启恢复、缺失提示和多选等检查点。Microsoft Store 有公开产品页。下表是供复核的手工验收方案，本报告没有把历史提交说明扩写成当次功能测试结果，也没有可报告的用户规模或提效测量。

The `78791c1` and `6b6e0ed` commit messages record passing x64 builds; `c4c817d` records checks around restore, missing sources and selection. Microsoft Store hosts a public product page. The following manual acceptance scenarios are provided for verification. Commit notes are historical evidence, and user counts and time savings were not measured for this report.

| 验证 / Check | 操作与预期 / Procedure and expected result |
| --- | --- |
| T1 · R1 | 拖入两个测试 Word 和一个 PDF，再拖入其中一个文件。仍是三项；同名但不同路径的测试文件可额外加入。 / Drop two test Word files and a PDF. Drop one again and expect three entries. A same-named file from another path can be added. |
| T2 · R2 | 批量复制后，分别向两个空目录粘贴；再用支持文件粘贴的目标应用做一次兼容性检查。 / Paste the batch into two empty folders, then check a target application that accepts file paste. |
| T3 · R3 | 固定一项并重启。随后用测试副本模拟源文件移走，再检查缺失状态与复制有效项。 / Pin an item and restart. Move a disposable source file and check its missing state and the copying of remaining valid entries. |
| T4 · R4 | 在主屏和左侧不同 DPI 的副屏间移动指针，反复展开、拖放并收起，观察定位、裁剪和意外收起。 / Move the pointer between the primary and a mixed-DPI screen on its left. Expand, drag and collapse repeatedly, observing position, clipping and unexpected collapse. |
| T5 · 可选 / Optional | 执行 ZIP 和文件夹导出，核对产物与原文件；在测试网络中验证只读访问及关闭后停止服务。 / Export to ZIP and a folder and compare output to sources. On a test network, confirm read-only access and shutdown when disabled. |

**安装与复核 / Installation and review.** 从 Microsoft Store 安装并运行 TrayDrop，然后定位屏幕边缘浮标。源码复核环境为 Windows，使用支持 WinUI 3/MSIX 的 Visual Studio 工具链，打开 `TrayDrop.slnx`，从 x64 开始构建。打包部署使用自己的有效签名或对应的 Store 流程。 [商店入口 / Store entry](https://apps.microsoft.com/detail/9nv3dfq8d914?hl=zh-CN&gl=CN)

Install TrayDrop from Microsoft Store and locate the edge handle. For source review, use Windows and a Visual Studio toolchain with WinUI 3/MSIX support, open `TrayDrop.slnx` and start with an x64 build. Packaged deployment uses a valid signature or the corresponding Store workflow.

<!-- page -->

## 7. 设计取舍与发散方向 / Trade-offs and next explorations

| 设计问题 / Design question | 当前取舍与下一步验证 / Current trade-off and next experiment |
| --- | --- |
| 引用还是快照？ / References or snapshots? | 路径引用保留原文件和修改后的内容，源文件移动时会失效。可试验按需冻结快照，比较导出耗时、磁盘开销和版本错误。 / References preserve the original and pick up edits, but break if the source moves. Test opt-in snapshots against export time, disk use and version errors. |
| 单托盘还是命名组合？ / One tray or named batches? | 单托盘建立组合很快，并行处理两类收件人时可能混入额外附件。可试验命名组合和发送前预览，统计错项、漏项和首次操作时间。 / One tray is quick to assemble; parallel recipient groups may mix files. Test named batches and a pre-paste preview, measuring wrong items, omissions and first-use time. |
| 自动捕获还是明确收集？ / Automatic or explicit capture? | 监听减少一次主动操作，但共享场景中容易纳入意外内容；主动收集更易理解。可比较两种模式的操作步数与误收集率。 / Monitoring removes a deliberate action but may collect unintended content; explicit capture makes intent clearer. Compare action count and accidental captures. |
| 边缘浮标还是系统热键？ / Edge handle or hotkey? | 浮标可发现，热键可减少鼠标移动，多屏条件会改变浮标位置。可验证键盘完成核心任务的路径、焦点恢复和 DPI 兼容。 / A handle is discoverable and a hotkey reduces pointer travel. Multiple monitors change handle placement. Verify keyboard completion, focus restoration and DPI behavior. |

适合下一轮的对照任务是让参与者从三个来源收集相同的五个合成文件，再交付给三个指定目标。分别用资源管理器与 TrayDrop 完成，交叉安排先后顺序。记录总时长、来源窗口切换次数、漏发误发和恢复时间，同时标记接收端不支持文件粘贴的情况。该实验关注跨来源收集与重复使用，以及为减少返工所引入的额外步骤。

For a follow-up study, ask participants to collect five synthetic files from three sources and deliver them to three destinations. Counterbalance whether they use File Explorer or TrayDrop first. Record total time, source-window switches, omissions, wrong attachments and recovery time, and identify any destination that does not accept file paste. This measures both reuse and the setup cost introduced to reduce rework.

这个个人项目由作者一人完成，过程中使用 AI 辅助。个人贡献体现在问题定义、可运行产物及提交所呈现的取舍上。报告采用吉利导师也便于查阅的概设结构，项目证据来自个人工作流说明、仓库和公开商店页面。

The author is the sole human contributor and used AI assistance. The problem definition, working product and recorded design decisions provide evidence of that contribution. The design-report structure is also intended for a mentor audience, with evidence from the author's workflow, repository and public Store listing.

<!-- page -->

## 8. 高校与社区参考 / Academic and community sources

**美国高校课程 / US coursework.** NC State CSC 490 写明问题、需求、高层与详细设计、实现、单元和系统测试及安装。Stanford CS106B 的个人项目写作示例把问题、实现、测试策略和反思纳入报告。TrayDrop 因此保留需求编号、关键代码路径和逐项验收方案。 [NC State CSC 490](https://csc.ncsu.edu/academics/undergrad/undergraduate-research-or-independent-study/) · [Stanford CS106B](https://web.stanford.edu/class/archive/cs/cs106b/cs106b.1228/assessments/final/)

NC State CSC 490 calls for a problem statement, requirements, high- and low-level design, implementation, unit and system testing, and setup. Stanford CS106B's personal project write-up covers the problem, implementation, test strategy and reflection. These inform the requirement IDs, selected code paths and mapped acceptance checks in this report.

**英国毕业项目 / UK final-year project.** University of Sussex 指南要求面向目标用户分析需求，解释程序结构与模块如何交互，并讨论实现、测试和项目日志。这里用开发里程碑和架构图串起这些内容。 [University of Sussex](https://www.sussex.ac.uk/ei/internal/forstudents/informatics/undergraduate/finalyearprojects/informationforstudents)

The University of Sussex guide calls for requirements analysis grounded in target users, explanation of program structure and module interactions, and discussion of implementation, testing and project logs. The milestones and architecture figure connect those concerns here.

**申请补充材料 / Admissions supplements.** MIT 的可选 Maker Portfolio 重视制作过程证据，代码项目还需提供代码库与可运行演示。本文记录过程和商店入口；如用于某个项目的正式申请，应按其当年要求提交可访问的代码和演示。 [MIT Admissions Maker Portfolio](https://mitadmissions.org/apply/firstyear/portfolios-additional-material/#maker-portfolio)

MIT's optional Maker Portfolio emphasizes evidence of the build process and asks for a codebase and working demonstration for code projects. This report provides process evidence and a Store entry; a formal submission should follow its target program's current rules for accessible code and demos.

**Reddit 与 GitHub / Reddit and GitHub.** r/cscareerquestions 的桌面项目讨论中有回复建议说明用途、技术、运行和使用方式；另一帖建议用截图或动图让读者快速理解。GitHub 的 README 指南支持先写用途和使用入口，CSCI 3508 的公开小组模板展示了如何让论述引用需求、设计、实现或测试证据。 [Reddit 桌面项目讨论 / Desktop project thread](https://www.reddit.com/r/cscareerquestions/comments/sq0n9u/) · [Reddit 作品展示 / Portfolio thread](https://www.reddit.com/r/cscareerquestions/comments/hrj1ob/) · [GitHub Docs](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/about-readmes) · [CSCI 3508 模板 / Template](https://github.com/University-of-Colorado-Anschutz-Denver/CSCI-3508-Group-6/blob/main/documentation/05-final-report-template.md)

A desktop project thread on r/cscareerquestions suggests covering purpose, technology, setup and usage; another suggests screenshots or GIFs for a quick read. GitHub's README guide foregrounds purpose and getting started. A public CSCI 3508 team template illustrates connecting claims to requirements, design, implementation or test evidence.

**X / X.** 公开搜索未找到能核实且直接讨论学生软件报告的 X 帖子。X Engineering 的工程文章提供了技术叙述方式的实例，从原系统问题写到改造范围和测试证据。 [X Engineering](https://blog.x.com/en/engineering/rebuilding-the-global-town-square-from-scratch)

The public search did not surface a verifiable X post directly about student software reports. X Engineering's public write-up provides an example of technical storytelling that connects the original problem, redesign scope and test evidence.
