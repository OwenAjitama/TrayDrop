using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using TrayDrop.Models;
using TrayDrop.Services;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.System;
using WinRT.Interop;

namespace TrayDrop.Views
{
    public sealed partial class EdgeTrayWindow
    {
        private bool _isNavigatingWithKeyboard;
        private bool _isChoosingFiles;
        private bool _isExporting;
        private bool _isShowingDropHint;
        private Func<Task>? _operationAction;
        private string? _exportLocation;

        internal bool KeepsTrayOpen => _isChoosingFiles || _isExporting || _isUserResizing ||
            (_isNavigatingWithKeyboard && _isExpanded && GetForegroundWindow() == _windowHandle &&
                SurfaceRoot.XamlRoot is { } root && FocusManager.GetFocusedElement(root) is not null);

        private IEnumerable<TrayItem> VisibleFileRows() => _visibleTrayRows.OfType<TrayItem>();

        private IEnumerable<TrayItem> GetExportScope() => _trayItems.Any(item => item.IsSelected)
            ? VisibleFileRows().Where(item => item.IsSelected)
            : VisibleFileRows();

        private void OnBatchMenuOpening(object sender, object e)
        {
            var selectedCount = VisibleFileRows().Count(item => item.IsSelected);
            var exportCount = GetExportScope().Count();
            RemoveSelectedCommand.Text = LocalizationService.F("从托盘移除所选项目（{0}）", selectedCount);
            RemoveSelectedCommand.IsEnabled = selectedCount > 0;
            ExportZipCommand.Text = LocalizationService.F("导出为 ZIP（{0} 项）", exportCount);
            ExportFolderCommand.Text = LocalizationService.F("导出到文件夹（{0} 项）", exportCount);
            ExportZipCommand.IsEnabled = ExportFolderCommand.IsEnabled = !_isExporting && exportCount > 0;
        }

        private void SetStatus(string text)
        {
            ExportLocationButton.Visibility = Visibility.Collapsed;
            OperationStatusText.Text = text;
            OperationStatusText.Visibility = Visibility.Visible;
            ToolTipService.SetToolTip(OperationStatusText, text);
        }

        private void ClearStatus()
        {
            _isShowingDropHint = false;
            ExportLocationButton.Visibility = Visibility.Collapsed;
            OperationStatusText.Text = string.Empty;
            OperationStatusText.Visibility = Visibility.Collapsed;
        }

        private void ShowUserMessage(string message, InfoBarSeverity severity)
        {
            if (severity is InfoBarSeverity.Success or InfoBarSeverity.Informational)
            {
                SetStatus(LocalizationService.T(message));
                return;
            }

            ShowOperationMessage(message, severity);
        }

        private void ShowOperationMessage(string message, InfoBarSeverity severity,
            string? actionText = null, Func<Task>? action = null)
        {
            _operationAction = action;
            OperationActionButton.Content = actionText;
            OperationActionButton.Visibility = action is null ? Visibility.Collapsed : Visibility.Visible;
            OperationInfoBar.Message = LocalizationService.T(message);
            OperationInfoBar.Severity = severity;
            OperationInfoBar.IsOpen = true;
        }

        private async void OnOperationActionClicked(object sender, RoutedEventArgs e)
        {
            var action = _operationAction;
            if (action is null) return;
            _operationAction = null;
            OperationInfoBar.IsOpen = false;
            await action();
        }

        private async void OnDeleteSelectedItemsClicked(object sender, RoutedEventArgs e)
        {
            var selected = VisibleFileRows().Where(item => item.IsSelected).ToHashSet();
            if (selected.Count == 0) return;

            var removed = _trayItems
                .Select((item, index) => (Item: item, Index: index))
                .Where(entry => selected.Contains(entry.Item))
                .ToList();
            foreach (var (item, _) in removed)
            {
                item.PropertyChanged -= OnTrayItemPropertyChanged;
                item.IsSelected = false;
                _trayItems.Remove(item);
            }

            if (selected.Any(item => item.Id == _previewItemId)) ClosePreview();
            NormalizeCustomOrder();
            UpdateItemsView();
            ShowOperationMessage(LocalizationService.F("已从托盘移除 {0} 项", removed.Count),
                InfoBarSeverity.Success, LocalizationService.T("撤销移除"), () => UndoRemovalAsync(removed));
            await SaveTrayItemsAsync();
        }

        private async Task UndoRemovalAsync(IReadOnlyList<(TrayItem Item, int Index)> removed)
        {
            var restored = 0;
            foreach (var (item, index) in removed)
            {
                if (_trayItems.Any(existing => string.Equals(existing.SourcePath, item.SourcePath,
                    StringComparison.OrdinalIgnoreCase))) continue;
                item.PropertyChanged += OnTrayItemPropertyChanged;
                _trayItems.Insert(Math.Min(index, _trayItems.Count), item);
                restored++;
            }

            NormalizeCustomOrder();
            UpdateItemsView();
            await SaveTrayItemsAsync();
            SetStatus(LocalizationService.F("已恢复 {0} 项", restored));
        }

        private async void OnAddFilesClicked(object sender, RoutedEventArgs e)
        {
            if (_isChoosingFiles) return;
            _isChoosingFiles = true;
            AddFilesButton.IsEnabled = false;
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add("*");
                InitializeWithWindow.Initialize(picker, _windowHandle);
                var files = await picker.PickMultipleFilesAsync();
                if (files.Count > 0)
                {
                    var added = await AddStorageItemsToTrayAsync(files);
                    if (added > 0) SetStatus(LocalizationService.T("已暂存到 TrayDrop"));
                }
            }
            catch
            {
                ShowUserMessage("无法暂存这些项目", InfoBarSeverity.Error);
            }
            finally
            {
                _isChoosingFiles = false;
                AddFilesButton.IsEnabled = true;
            }
        }

        private async void OnExportZipClicked(object sender, RoutedEventArgs e) => await ExportAsync(zip: true);

        private async void OnExportFolderClicked(object sender, RoutedEventArgs e) => await ExportAsync(zip: false);

        private async Task ExportAsync(bool zip)
        {
            if (_isExporting) return;
            var paths = GetExportScope().Select(item => item.SourcePath).ToArray();
            if (paths.Length == 0) return;

            _isExporting = true;
            try
            {
                string? target;
                if (zip)
                {
                    var picker = new FileSavePicker { SuggestedFileName = $"TrayDrop-{DateTime.Now:yyyyMMdd-HHmmss}" };
                    picker.FileTypeChoices.Add(LocalizationService.T("ZIP 压缩包"), new List<string> { ".zip" });
                    InitializeWithWindow.Initialize(picker, _windowHandle);
                    target = (await picker.PickSaveFileAsync())?.Path;
                }
                else
                {
                    var picker = new FolderPicker();
                    picker.FileTypeFilter.Add("*");
                    InitializeWithWindow.Initialize(picker, _windowHandle);
                    target = (await picker.PickSingleFolderAsync())?.Path;
                }

                if (string.IsNullOrWhiteSpace(target)) return;
                SetStatus(LocalizationService.T("正在导出…"));
                var folderName = LocalizationService.F("TrayDrop 导出 {0}",
                    DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));

                var (destination, count) = await Task.Run(() =>
                {
                    var available = paths.Where(path => File.Exists(path) || Directory.Exists(path)).ToArray();
                    if (available.Length == 0) return (string.Empty, 0);
                    var output = zip ? target : GetUniqueDirectoryPath(target, folderName);
                    if (zip) WriteZip(available, output);
                    else WriteFolder(available, output);
                    return (output, available.Length);
                });

                if (count == 0)
                {
                    ClearStatus();
                    ShowUserMessage("没有可导出的项目", InfoBarSeverity.Warning);
                    return;
                }

                var completion = count < paths.Length
                    ? LocalizationService.F("已导出 {0} 项，跳过 {1} 项不可用的文件。", count, paths.Length - count)
                    : LocalizationService.F("已导出到 {0}", destination);
                SetStatus(completion);
                _exportLocation = zip ? Path.GetDirectoryName(destination) : destination;
                ExportLocationButton.Visibility = Visibility.Visible;
            }
            catch
            {
                ClearStatus();
                ShowUserMessage(zip ? "创建 ZIP 压缩包失败" : "导出到文件夹失败", InfoBarSeverity.Error);
            }
            finally
            {
                _isExporting = false;
            }
        }

        private async void OnOpenExportLocationClicked(object sender, RoutedEventArgs e)
        {
            var path = _exportLocation;
            if (path is null) return;
            try
            {
                if (await Launcher.LaunchFolderAsync(await StorageFolder.GetFolderFromPathAsync(path))) return;
            }
            catch
            {
                // The folder can be moved or deleted after export.
            }

            ShowUserMessage("无法打开所在位置", InfoBarSeverity.Warning);
        }

        private static void WriteZip(IEnumerable<string> paths, string destination)
        {
            var temporaryPath = Path.Combine(Path.GetDirectoryName(destination)!, $".TrayDrop-{Guid.NewGuid():N}.tmp");
            var created = false;
            try
            {
                using (var output = new FileStream(temporaryPath, FileMode.CreateNew))
                {
                    created = true;
                    using var archive = new ZipArchive(output, ZipArchiveMode.Create);
                    var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var path in paths)
                    {
                        var name = GetUniqueExportName(Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar)), names);
                        AddPathToArchive(archive, path, name, destination, temporaryPath);
                    }
                }
                File.Move(temporaryPath, destination, overwrite: true);
                created = false;
            }
            finally
            {
                if (created) File.Delete(temporaryPath);
            }
        }

        private static void WriteFolder(IEnumerable<string> paths, string destination)
        {
            var temporaryPath = Path.Combine(Path.GetDirectoryName(destination)!, $".TrayDrop-{Guid.NewGuid():N}.tmp");
            Directory.CreateDirectory(temporaryPath);
            try
            {
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var path in paths)
                {
                    var name = GetUniqueExportName(Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar)), names);
                    CopyPathToDirectory(path, Path.Combine(temporaryPath, name), temporaryPath);
                }
                Directory.Move(temporaryPath, destination);
            }
            finally
            {
                if (Directory.Exists(temporaryPath)) Directory.Delete(temporaryPath, recursive: true);
            }
        }

        private static string GetUniqueExportName(string requestedName, ISet<string> usedNames)
        {
            var name = string.IsNullOrWhiteSpace(requestedName) ? LocalizationService.T("项目") : requestedName;
            var candidate = name;
            var suffix = 2;
            while (!usedNames.Add(candidate))
            {
                var extension = Path.GetExtension(name);
                var stem = Path.GetFileNameWithoutExtension(name);
                candidate = $"{stem} ({suffix++}){extension}";
            }

            return candidate;
        }

        private static string GetUniqueDirectoryPath(string parent, string name)
        {
            var candidate = Path.Combine(parent, name);
            var suffix = 2;
            while (Directory.Exists(candidate) || File.Exists(candidate))
            {
                candidate = Path.Combine(parent, $"{name} ({suffix++})");
            }

            return candidate;
        }

        private static void AddPathToArchive(
            ZipArchive archive,
            string sourcePath,
            string entryName,
            string outputPath,
            string temporaryPath)
        {
            if (File.Exists(sourcePath))
            {
                if (!string.Equals(sourcePath, outputPath, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(sourcePath, temporaryPath, StringComparison.OrdinalIgnoreCase))
                {
                    archive.CreateEntryFromFile(sourcePath, entryName, CompressionLevel.Optimal);
                }
                return;
            }

            archive.CreateEntry(entryName.TrimEnd('/') + "/");
            foreach (var file in Directory.EnumerateFiles(sourcePath))
            {
                AddPathToArchive(
                    archive,
                    file,
                    entryName + "/" + Path.GetFileName(file),
                    outputPath,
                    temporaryPath);
            }

            foreach (var directory in Directory.EnumerateDirectories(sourcePath))
            {
                if ((File.GetAttributes(directory) & System.IO.FileAttributes.ReparsePoint) != 0)
                {
                    continue;
                }
                AddPathToArchive(
                    archive,
                    directory,
                    entryName + "/" + Path.GetFileName(directory),
                    outputPath,
                    temporaryPath);
            }
        }

        private static void CopyPathToDirectory(string sourcePath, string destinationPath, string exportRoot)
        {
            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, destinationPath, overwrite: false);
                return;
            }

            Directory.CreateDirectory(destinationPath);
            foreach (var file in Directory.EnumerateFiles(sourcePath))
            {
                File.Copy(file, Path.Combine(destinationPath, Path.GetFileName(file)), overwrite: false);
            }

            foreach (var directory in Directory.EnumerateDirectories(sourcePath))
            {
                if (string.Equals(directory, exportRoot, StringComparison.OrdinalIgnoreCase) ||
                    (File.GetAttributes(directory) & System.IO.FileAttributes.ReparsePoint) != 0)
                {
                    continue;
                }
                CopyPathToDirectory(
                    directory,
                    Path.Combine(destinationPath, Path.GetFileName(directory)),
                    exportRoot);
            }
        }

    }
}
