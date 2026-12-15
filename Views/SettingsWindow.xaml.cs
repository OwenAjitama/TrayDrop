using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Composition;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Reflection;
using TrayDrop.Models;
using TrayDrop.Services;
using Windows.ApplicationModel;
using Windows.Graphics;
using Windows.System;
using WinRT.Interop;

namespace TrayDrop.Views
{
    public sealed partial class SettingsWindow : Window
    {
        private readonly AppSettingsService _settingsService;
        private readonly LanWebDavService? _lanWebDavService;
        private Button? _hotkeyCaptureButton;
        private bool _isLoading;
        private bool _isInitialized;
        private readonly AppWindow _appWindow;
        private readonly nint _windowHandle;
        private readonly SubclassProc _subclassProc;
        private bool _entranceAnimationPlayed;
        private bool _isUpdatingStartup;

        private const int MinimumWindowWidth = 460;
        private const int MinimumWindowHeight = 420;
        private const int WmGetMinMaxInfo = 0x0024;
        private static readonly nuint SettingsSubclassId = 3;

        public SettingsWindow(AppSettingsService settingsService, LanWebDavService? lanWebDavService = null)
        {
            _settingsService = settingsService;
            _lanWebDavService = lanWebDavService;
            _isLoading = true;
            InitializeComponent();
            SettingsContent.Language = LocalizationService.LanguageTag;
            if (LocalizationService.IsRightToLeft)
            {
                SettingsContent.FlowDirection = FlowDirection.RightToLeft;
            }
            foreach (var (tag, name) in LocalizationService.Languages)
            {
                LanguageComboBox.Items.Add(new ComboBoxItem
                {
                    Tag = tag,
                    Content = tag == LocalizationService.SystemLanguage ? LocalizationService.T(name) : name
                });
            }
            AutoCollapseDelayBox.Maximum = AppSettings.MaximumAutoCollapseDelaySeconds;
            _isInitialized = true;
            AboutAppName.Text = LocalizationService.AppDisplayName;
            Title = LocalizationService.F("{0} 设置", LocalizationService.AppDisplayName);
            _windowHandle = WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(_windowHandle);
            _appWindow = AppWindow.GetFromWindowId(windowId);
            WindowIconService.Apply(_appWindow);
            _subclassProc = WindowSubclassProc;
            SetWindowSubclass(_windowHandle, _subclassProc, SettingsSubclassId, 0);
            RestoreWindowBounds(_settingsService.Current);
            LoadSettings(_settingsService.Current);
            AppVersionText.Text = GetAppVersionText();
            if (_lanWebDavService is not null) _lanWebDavService.ListenerStatusChanged += OnLanStatusChanged;
            Closed += (_, _) =>
            {
                if (_lanWebDavService is not null) _lanWebDavService.ListenerStatusChanged -= OnLanStatusChanged;
                RemoveWindowSubclass(_windowHandle, _subclassProc, SettingsSubclassId);
                SaveWindowBounds();
            };
        }

        private void LoadSettings(AppSettings settings)
        {
            _isLoading = true;

            foreach (ComboBoxItem language in LanguageComboBox.Items)
            {
                if (language.Tag is string tag && tag == settings.DisplayLanguage)
                {
                    LanguageComboBox.SelectedItem = language;
                    break;
                }
            }

            UpdateLanguageRestartHint(settings.DisplayLanguage);
            SelectTrayMaterial(settings.TrayMaterial);

            SelectSide(settings.DockEdge);
            OffsetSlider.Value = settings.IndicatorOffset;
            SelectPanelSizePreset(settings.PanelSizePreset);
            SelectDisplayStrategy(settings.DisplayStrategy);
            ShowTrayOnAllDisplaysCheckBox.IsChecked = settings.ShowTrayOnAllDisplays;
            DisplayStrategyComboBox.IsEnabled = !settings.ShowTrayOnAllDisplays;
            AutoCollapseToggle.IsOn = settings.AutoCollapseEnabled;
            AutoCollapseDelayBox.Value = settings.AutoCollapseDelaySeconds;
            UpdateAutoCollapseUi();
            ToggleHotkeyButton.Content = FormatGesture(settings.ToggleHotkeyModifiers, settings.ToggleHotkeyKey);
            CopyAllHotkeyButton.Content = FormatGesture(settings.CopyAllHotkeyModifiers, settings.CopyAllHotkeyKey);
            MonitorFileClipboardToggle.IsOn = settings.MonitorFileClipboard;
            CaptureHotkeyButton.Content = FormatGesture(settings.CaptureSelectionHotkeyModifiers, settings.CaptureSelectionHotkeyKey);
            CopyByIndexHotkeyButton.Content = FormatGesture(settings.CopyByIndexHotkeyModifiers, "1");
            LanWebDavToggle.IsOn = settings.EnableLanWebDav;
            LanWebDavPortTextBox.Text = settings.LanWebDavPort.ToString();
            LanWebDavPasswordBox.Password = settings.LanWebDavPassword;
            UpdateLanWebDavUi();
            UpdateLanStatus();
            UpdateClipboardMonitorUi();
            UpdateIndexHotkeyPreview(settings);
            UpdateHotkeyStatus();

            _isLoading = false;
            _ = RefreshStartupStatusAsync();
        }

        private void SelectTrayMaterial(string material)
        {
            foreach (ComboBoxItem item in TrayMaterialComboBox.Items)
            {
                if (item.Tag is string tag && tag == material)
                {
                    TrayMaterialComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void OnTrayMaterialChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isLoading || TrayMaterialComboBox.SelectedItem is not ComboBoxItem { Tag: string material })
            {
                return;
            }

            var updated = _settingsService.Current.Clone();
            updated.TrayMaterial = material;
            _settingsService.Save(updated);
        }

        private void OnLanguageSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isLoading || LanguageComboBox.SelectedItem is not ComboBoxItem { Tag: string tag })
            {
                return;
            }

            var updated = _settingsService.Current.Clone();
            updated.DisplayLanguage = tag;
            _settingsService.Save(updated);
            UpdateLanguageRestartHint(tag);
        }

        private void UpdateLanguageRestartHint(string tag)
        {
            LanguageRestartHint.Visibility = tag == LocalizationService.Preference
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void OnSettingChanged(object sender, object e)
        {
            if (!_isInitialized || _isLoading)
            {
                return;
            }

            SaveCurrentSettings();
        }

        private void OnAutoCollapseToggled(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized || _isLoading) return;

            var updated = _settingsService.Current.Clone();
            updated.AutoCollapseEnabled = AutoCollapseToggle.IsOn;
            _settingsService.Save(updated);
            UpdateAutoCollapseUi();
        }

        private void OnAutoCollapseDelayChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            if (!_isInitialized || _isLoading || !double.IsFinite(args.NewValue))
            {
                return;
            }
            var seconds = (int)Math.Clamp(Math.Round(args.NewValue, MidpointRounding.AwayFromZero),
                1, AppSettings.MaximumAutoCollapseDelaySeconds);
            if (_settingsService.Current.AutoCollapseDelaySeconds != seconds)
            {
                var updated = _settingsService.Current.Clone();
                updated.AutoCollapseDelaySeconds = seconds;
                _settingsService.Save(updated);
            }
        }

        private void OnAutoCollapseDelayLostFocus(object sender, RoutedEventArgs e)
        {
            AutoCollapseDelayBox.Value = _settingsService.Current.AutoCollapseDelaySeconds;
        }

        private void UpdateAutoCollapseUi()
        {
            AutoCollapseDelayBox.Visibility = AutoCollapseToggle.IsOn ? Visibility.Visible : Visibility.Collapsed;
        }

        private void OnResetClicked(object sender, RoutedEventArgs e)
        {
            var updated = _settingsService.Current.Clone();
            updated.TrayMaterial = AppSettings.DefaultTrayMaterial;
            _settingsService.Save(updated);

            _isLoading = true;
            SelectTrayMaterial(updated.TrayMaterial);
            _isLoading = false;
        }

        private void OnResetTrayLayoutClicked(object sender, RoutedEventArgs e)
        {
            var defaults = new AppSettings();
            var updated = _settingsService.Current.Clone();
            updated.IndicatorSide = defaults.IndicatorSide;
            updated.DockEdge = defaults.IndicatorSide;
            updated.DockedDisplayId = defaults.DockedDisplayId;
            updated.IndicatorOffset = defaults.IndicatorOffset;
            updated.PanelWidth = defaults.PanelWidth;
            updated.PanelHeight = defaults.PanelHeight;
            updated.PanelSizePreset = defaults.PanelSizePreset;
            updated.DisplayStrategy = defaults.DisplayStrategy;
            _settingsService.Save(updated);

            _isLoading = true;
            SelectSide(updated.DockEdge);
            OffsetSlider.Value = updated.IndicatorOffset;
            SelectPanelSizePreset(updated.PanelSizePreset);
            SelectDisplayStrategy(updated.DisplayStrategy);
            _isLoading = false;
        }

        private void SaveCurrentSettings()
        {
            if (SideComboBox is null ||
                OffsetSlider is null ||
                PanelSizeComboBox is null ||
                DisplayStrategyComboBox is null)
            {
                return;
            }

            var panelSizePreset = GetSelectedPanelSizePreset();
            // A manual tray resize must survive unrelated settings changes.
            // Only a named preset is allowed to replace its saved dimensions.
            var panelSize = panelSizePreset == "Custom"
                ? (Width: _settingsService.Current.PanelWidth, Height: _settingsService.Current.PanelHeight)
                : GetPanelSize(panelSizePreset);

            var updated = _settingsService.Current.Clone();
            updated.IndicatorSide = GetSelectedSide();
            updated.DockEdge = updated.IndicatorSide;
            updated.IndicatorOffset = OffsetSlider.Value;
            updated.PanelWidth = panelSize.Width;
            updated.PanelHeight = panelSize.Height;
            updated.PanelSizePreset = panelSizePreset;
            updated.DisplayStrategy = GetSelectedDisplayStrategy();
            _settingsService.Save(updated);
        }

        private void OnShowTrayOnAllDisplaysChanged(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized || _isLoading)
            {
                return;
            }

            var updated = _settingsService.Current.Clone();
            updated.ShowTrayOnAllDisplays = ShowTrayOnAllDisplaysCheckBox.IsChecked == true;
            DisplayStrategyComboBox.IsEnabled = !updated.ShowTrayOnAllDisplays;
            _settingsService.Save(updated);
        }

        private void OnLanWebDavToggled(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized || _isLoading) return;

            var updated = _settingsService.Current.Clone();
            updated.EnableLanWebDav = LanWebDavToggle.IsOn;
            _settingsService.Save(updated);
            UpdateLanWebDavUi();
            UpdateLanStatus();
        }

        private void OnLanPortTextChanged(object sender, TextChangedEventArgs e) => UpdateLanPortValidation();

        private void UpdateLanPortValidation()
        {
            if (LanPortError is null || ApplyLanSettingsButton is null) return;

            var valid = int.TryParse(LanWebDavPortTextBox.Text, out var port) && port is >= 1024 and <= 65535;
            var showError = !_isLoading && LanWebDavToggle.IsOn && !valid;
            LanPortError.Visibility = showError ? Visibility.Visible : Visibility.Collapsed;
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetHelpText(
                LanWebDavPortTextBox, showError ? LanPortError.Text : string.Empty);
            ApplyLanSettingsButton.IsEnabled = LanWebDavToggle.IsOn && valid;
        }

        private void OnApplyLanSettingsClicked(object sender, RoutedEventArgs e)
        {
            if (!LanWebDavToggle.IsOn || !int.TryParse(LanWebDavPortTextBox.Text, out var port) ||
                port is < 1024 or > 65535)
            {
                LanWebDavPortTextBox.Focus(FocusState.Programmatic);
                return;
            }

            var updated = _settingsService.Current.Clone();
            updated.LanWebDavPort = port;
            updated.LanWebDavPassword = LanWebDavPasswordBox.Password;
            _settingsService.Save(updated);
            LanWebDavPasswordBox.Password = _settingsService.Current.LanWebDavPassword;
            UpdateLanStatus();
        }

        private void UpdateLanWebDavUi()
        {
            var enabled = LanWebDavToggle.IsOn;
            LanWebDavPortTextBox.IsEnabled = enabled;
            LanWebDavPasswordBox.IsEnabled = enabled;
            LanWebDavHintText.Opacity = enabled ? 1 : 0.55;
            UpdateLanPortValidation();
        }

        private void OnLanStatusChanged(object? sender, EventArgs e) =>
            DispatcherQueue.TryEnqueue(UpdateLanStatus);

        private void UpdateLanStatus()
        {
            var settings = _settingsService.Current;
            var listening = _lanWebDavService?.IsListeningOn(settings.LanWebDavPort) == true;
            LanStatus.Severity = listening ? InfoBarSeverity.Success :
                settings.EnableLanWebDav ? InfoBarSeverity.Warning : InfoBarSeverity.Informational;
            LanStatus.Message = listening
                ? LocalizationService.F("正在端口 {0} 监听。", settings.LanWebDavPort)
                : LocalizationService.T(settings.EnableLanWebDav ? "服务未监听。请检查端口，或应用另一个端口。" : "局域网访问已关闭。");
        }

        private void OnHotkeyCaptureClicked(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button) return;
            _hotkeyCaptureButton = button;
            HotkeyStatusInfoBar.Severity = InfoBarSeverity.Informational;
            HotkeyStatusInfoBar.Message = LocalizationService.T("请直接按下想使用的组合键。");
        }

        private void OnHotkeyCaptureLostFocus(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(sender, _hotkeyCaptureButton)) return;
            _hotkeyCaptureButton = null;
            UpdateHotkeyStatus();
        }

        private void OnHotkeyCaptureKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (!_isInitialized || _isLoading || sender is not Button button || button != _hotkeyCaptureButton ||
                e.Key == VirtualKey.Tab)
            {
                return;
            }

            e.Handled = true;
            if (e.Key == VirtualKey.Escape)
            {
                _hotkeyCaptureButton = null;
                UpdateHotkeyStatus();
                return;
            }

            if (IsModifierKey(e.Key))
            {
                return;
            }

            if (IsWindowsKeyDown())
            {
                HotkeyStatusInfoBar.Severity = InfoBarSeverity.Error;
                HotkeyStatusInfoBar.Message = LocalizationService.T("不支持 Windows 键组合，以免与系统快捷键冲突。");
                return;
            }

            var modifiers = GetPressedModifiers();
            if (string.IsNullOrEmpty(modifiers))
            {
                HotkeyStatusInfoBar.Severity = InfoBarSeverity.Error;
                HotkeyStatusInfoBar.Message = LocalizationService.T("请按住一个修饰键（Ctrl、Alt 或 Shift）后，再按字母或数字。");
                return;
            }

            if (button == CopyByIndexHotkeyButton && !TryGetIndexDigit(e.Key, out _))
            {
                HotkeyStatusInfoBar.Severity = InfoBarSeverity.Error;
                HotkeyStatusInfoBar.Message = LocalizationService.T("“按顺序复制”请按住修饰键后，再按数字 1 到 9。");
                return;
            }

            ApplyCapturedHotkey(button, modifiers, button == CopyByIndexHotkeyButton ? "1" : e.Key.ToString());
        }

        private void OnClipboardMonitorToggled(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized || _isLoading)
            {
                return;
            }

            UpdateClipboardMonitorUi();
            var updated = _settingsService.Current.Clone();
            updated.MonitorFileClipboard = MonitorFileClipboardToggle.IsOn;
            _settingsService.Save(updated);
            UpdateHotkeyStatus();
        }

        private void ApplyCapturedHotkey(Button button, string modifiers, string key)
        {
            var updated = _settingsService.Current.Clone();
            if (button == ToggleHotkeyButton)
            {
                updated.ToggleHotkeyModifiers = modifiers;
                updated.ToggleHotkeyKey = key;
            }
            else if (button == CopyAllHotkeyButton)
            {
                updated.CopyAllHotkeyModifiers = modifiers;
                updated.CopyAllHotkeyKey = key;
            }
            else if (button == CaptureHotkeyButton)
            {
                updated.CaptureSelectionHotkeyModifiers = modifiers;
                updated.CaptureSelectionHotkeyKey = key;
            }
            else if (button == CopyByIndexHotkeyButton)
            {
                updated.CopyByIndexHotkeyModifiers = modifiers;
            }

            if (!ValidateHotkeyRules(updated, out var validationMessage))
            {
                HotkeyStatusInfoBar.Severity = InfoBarSeverity.Error;
                HotkeyStatusInfoBar.Message = validationMessage;
                return;
            }

            _settingsService.Save(updated);
            _hotkeyCaptureButton = null;
            LoadHotkeyCaptureFields(updated);
            UpdateIndexHotkeyPreview();
            UpdateHotkeyStatus();
        }

        private static bool ValidateHotkeyRules(AppSettings settings, out string message)
        {
            var gestures = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var configuredGestures = new List<(string Name, string Gesture)>
            {
                (LocalizationService.T("显示或隐藏"), FormatGesture(settings.ToggleHotkeyModifiers, settings.ToggleHotkeyKey)),
                (LocalizationService.T("复制全部"), FormatGesture(settings.CopyAllHotkeyModifiers, settings.CopyAllHotkeyKey)),
                (LocalizationService.T("暂存选中项目"), FormatGesture(settings.CaptureSelectionHotkeyModifiers, settings.CaptureSelectionHotkeyKey))
            };

            for (var index = 1; index <= 9; index++)
            {
                configuredGestures.Add((
                    LocalizationService.F("复制第 {0} 项", index),
                    FormatGesture(settings.CopyByIndexHotkeyModifiers, index.ToString())));
            }

            foreach (var (name, gesture) in configuredGestures)
            {
                if (!gestures.Add(gesture))
                {
                    message = LocalizationService.F("“{0}”与另一项使用了相同的快捷键 {1}", name, gesture);
                    return false;
                }
            }

            message = string.Empty;
            return true;
        }

        private void UpdateClipboardMonitorUi()
        {
            if (CaptureSelectionHotkeyPanel is not null)
            {
                CaptureHotkeyButton.IsEnabled = !MonitorFileClipboardToggle.IsOn;
                CaptureSelectionHotkeyPanel.Opacity = MonitorFileClipboardToggle.IsOn ? 0.55 : 1;
            }
        }

        private void UpdateIndexHotkeyPreview(AppSettings? settings = null)
        {
            if (CopyByIndexPreviewText is null)
            {
                return;
            }

            var modifiers = (settings ?? _settingsService.Current).CopyByIndexHotkeyModifiers;
            CopyByIndexPreviewText.Text = LocalizationService.F("使用 {0}+1 到 {0}+9，复制当前托盘顺序中对应的项目。", modifiers);
        }

        private void UpdateHotkeyStatus()
        {
            if (HotkeyStatusInfoBar is null)
            {
                return;
            }

            var message = _settingsService.HotkeyStatusMessage;
            HotkeyStatusInfoBar.Message = message;
            HotkeyStatusInfoBar.Severity = message == LocalizationService.T("快捷键已启用")
                ? InfoBarSeverity.Success
                : InfoBarSeverity.Warning;
        }

        private void LoadHotkeyCaptureFields(AppSettings settings)
        {
            ToggleHotkeyButton.Content = FormatGesture(settings.ToggleHotkeyModifiers, settings.ToggleHotkeyKey);
            CopyAllHotkeyButton.Content = FormatGesture(settings.CopyAllHotkeyModifiers, settings.CopyAllHotkeyKey);
            CaptureHotkeyButton.Content = FormatGesture(settings.CaptureSelectionHotkeyModifiers, settings.CaptureSelectionHotkeyKey);
            CopyByIndexHotkeyButton.Content = FormatGesture(settings.CopyByIndexHotkeyModifiers, "1");
        }

        private static string FormatGesture(string modifiers, string key)
        {
            return $"{modifiers}+{FormatKey(key)}";
        }

        private static string FormatKey(string key)
        {
            return key switch
            {
                "Number0" => "0", "Number1" => "1", "Number2" => "2", "Number3" => "3", "Number4" => "4",
                "Number5" => "5", "Number6" => "6", "Number7" => "7", "Number8" => "8", "Number9" => "9",
                "OemPlus" => "+", "OemMinus" => "-", "Space" => LocalizationService.T("空格"), "Escape" => "Esc",
                _ => key
            };
        }

        private static bool IsModifierKey(VirtualKey key)
        {
            return key is VirtualKey.Control or VirtualKey.Shift or VirtualKey.Menu or VirtualKey.LeftWindows or VirtualKey.RightWindows;
        }

        private static string GetPressedModifiers()
        {
            var modifiers = new List<string>();
            if (IsKeyDown(0x11)) modifiers.Add("Ctrl");
            if (IsKeyDown(0x12)) modifiers.Add("Alt");
            if (IsKeyDown(0x10)) modifiers.Add("Shift");
            return string.Join('+', modifiers);
        }

        private static bool IsWindowsKeyDown() => IsKeyDown(0x5B) || IsKeyDown(0x5C);

        private static bool IsKeyDown(int virtualKey) => (GetKeyState(virtualKey) & 0x8000) != 0;

        private static bool TryGetIndexDigit(VirtualKey key, out int digit)
        {
            var value = (uint)key;
            if (value is >= 0x31 and <= 0x39)
            {
                digit = (int)(value - 0x30);
                return true;
            }

            digit = 0;
            return false;
        }

        private void OnNavigationSelectionChanged(
            NavigationView sender,
            NavigationViewSelectionChangedEventArgs args)
        {
            if (TrayPage is null || AboutPage is null || args.SelectedItemContainer?.Tag is not string page)
            {
                return;
            }

            TrayPage.Visibility = page == "Tray" ? Visibility.Visible : Visibility.Collapsed;
            AppearancePage.Visibility = page == "Appearance" ? Visibility.Visible : Visibility.Collapsed;
            HotkeysPage.Visibility = page == "Hotkeys" ? Visibility.Visible : Visibility.Collapsed;
            LanAccessPage.Visibility = page == "LanAccess" ? Visibility.Visible : Visibility.Collapsed;
            StartupPage.Visibility = page == "Startup" ? Visibility.Visible : Visibility.Collapsed;
            AboutPage.Visibility = page == "About" ? Visibility.Visible : Visibility.Collapsed;
            if (page == "Hotkeys") UpdateHotkeyStatus();
        }

        private async void OnOpenStoreClicked(object sender, RoutedEventArgs e)
        {
            await Launcher.LaunchUriAsync(
                new Uri("ms-windows-store://pdp/?ProductId=9NV3DFQ8D914"));
        }

        private static string GetAppVersionText()
        {
            try
            {
                var version = Package.Current.Id.Version;
            return LocalizationService.F("版本 {0}.{1}.{2}.{3}", version.Major, version.Minor, version.Build, version.Revision);
            }
            catch
            {
                var version = Assembly.GetExecutingAssembly().GetName().Version;
            return version is null ? LocalizationService.T("版本未知") : LocalizationService.F("版本 {0}", version);
            }
        }

        private string GetSelectedDisplayStrategy()
        {
            return DisplayStrategyComboBox.SelectedItem is ComboBoxItem { Tag: string strategy }
                ? strategy
                : "Primary";
        }

        private void SelectDisplayStrategy(string strategy)
        {
            for (var index = 0; index < DisplayStrategyComboBox.Items.Count; index++)
            {
                if (DisplayStrategyComboBox.Items[index] is ComboBoxItem { Tag: string tag } && tag == strategy)
                {
                    DisplayStrategyComboBox.SelectedIndex = index;
                    return;
                }
            }

            DisplayStrategyComboBox.SelectedIndex = 0;
        }

        private async void OnStartupToggled(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized || _isLoading || _isUpdatingStartup)
            {
                return;
            }

            _isUpdatingStartup = true;
            try
            {
                var startupTask = await StartupTask.GetAsync("FileTrayStartup");
                if (StartupToggle.IsOn)
                {
                    if (startupTask.State == StartupTaskState.Disabled)
                    {
                        await startupTask.RequestEnableAsync();
                    }
                }
                else if (startupTask.State == StartupTaskState.Enabled)
                {
                    startupTask.Disable();
                }
            }
            catch
            {
                // The status refresh below reports unsupported configurations honestly.
            }
            finally
            {
                _isUpdatingStartup = false;
                await RefreshStartupStatusAsync();
            }
        }

        private async System.Threading.Tasks.Task RefreshStartupStatusAsync()
        {
            _isUpdatingStartup = true;
            try
            {
                var startupTask = await StartupTask.GetAsync("FileTrayStartup");
                StartupToggle.IsOn = startupTask.State == StartupTaskState.Enabled;
                StartupStatusText.Text = startupTask.State switch
                {
                StartupTaskState.Enabled => LocalizationService.T("已启用"),
                StartupTaskState.Disabled => LocalizationService.T("已关闭"),
                StartupTaskState.DisabledByUser => LocalizationService.T("开机启动未被系统允许"),
                StartupTaskState.DisabledByPolicy => LocalizationService.T("开机启动未被系统允许"),
                _ => LocalizationService.T("当前系统不支持此方式")
                };
                StartupToggle.IsEnabled = startupTask.State is StartupTaskState.Enabled or StartupTaskState.Disabled;
            }
            catch
            {
                StartupToggle.IsOn = false;
                StartupToggle.IsEnabled = false;
                StartupStatusText.Text = LocalizationService.T("当前系统不支持此方式");
            }
            finally
            {
                _isUpdatingStartup = false;
            }
        }

        private string GetSelectedSide()
        {
            if (SideComboBox.SelectedItem is ComboBoxItem item &&
                item.Tag is string side)
            {
                return side;
            }

            return "Right";
        }

        private void SelectSide(string side)
        {
            for (var index = 0; index < SideComboBox.Items.Count; index++)
            {
                if (SideComboBox.Items[index] is ComboBoxItem item &&
                    item.Tag is string tag &&
                    tag == side)
                {
                    SideComboBox.SelectedIndex = index;
                    return;
                }
            }

            SideComboBox.SelectedIndex = 0;
        }

        private string GetSelectedPanelSizePreset()
        {
            if (PanelSizeComboBox.SelectedItem is ComboBoxItem item &&
                item.Tag is string preset)
            {
                return preset;
            }

            return "Standard";
        }

        private void SelectPanelSizePreset(string preset)
        {
            for (var index = 0; index < PanelSizeComboBox.Items.Count; index++)
            {
                if (PanelSizeComboBox.Items[index] is ComboBoxItem item &&
                    item.Tag is string tag &&
                    tag == preset)
                {
                    PanelSizeComboBox.SelectedIndex = index;
                    return;
                }
            }

            PanelSizeComboBox.SelectedIndex = 1;
        }

        private static (int Width, int Height) GetPanelSize(string preset)
        {
            return preset switch
            {
                "Compact" => (300, 480),
                "Relaxed" => (360, 640),
                _ => (320, 560)
            };
        }

        private void RestoreWindowBounds(AppSettings settings)
        {
            var display = DisplayArea.GetFromPoint(
                new PointInt32(settings.SettingsWindowLeft, settings.SettingsWindowTop), DisplayAreaFallback.Primary)
                ?? DisplayArea.Primary;
            var area = display.WorkArea;
            var workArea = new NativeRect { Left = area.X, Top = area.Y, Right = area.X + area.Width, Bottom = area.Y + area.Height };
            var minimumWidth = GetMinimumWindowWidthInPhysicalPixels();
            var minimumHeight = GetMinimumWindowHeightInPhysicalPixels();
            var width = Math.Clamp(settings.SettingsWindowWidth, Math.Min(minimumWidth, workArea.Width), workArea.Width);
            var height = Math.Clamp(settings.SettingsWindowHeight, Math.Min(minimumHeight, workArea.Height), workArea.Height);
            var defaultLeft = workArea.Left + Math.Max(0, (workArea.Width - width) / 2);
            var defaultTop = workArea.Top + Math.Max(0, (workArea.Height - height) / 2);
            var left = ClampRestoredOrigin(
                settings.SettingsWindowLeft,
                defaultLeft,
                workArea.Left,
                workArea.Right,
                width);
            var top = ClampRestoredOrigin(
                settings.SettingsWindowTop,
                defaultTop,
                workArea.Top,
                workArea.Bottom,
                height);

            _appWindow.MoveAndResize(new RectInt32(left, top, width, height));
            if (settings.SettingsWindowLeft != left ||
                settings.SettingsWindowTop != top ||
                settings.SettingsWindowWidth != width ||
                settings.SettingsWindowHeight != height)
            {
                SaveWindowBounds(left, top, width, height);
            }
        }

        private void SaveWindowBounds()
        {
            SaveWindowBounds(
                _appWindow.Position.X,
                _appWindow.Position.Y,
                Math.Max(GetMinimumWindowWidthInPhysicalPixels(), _appWindow.Size.Width),
                Math.Max(GetMinimumWindowHeightInPhysicalPixels(), _appWindow.Size.Height));
        }

        private void SaveWindowBounds(int left, int top, int width, int height)
        {
            var minimumWidth = GetMinimumWindowWidthInPhysicalPixels();
            var minimumHeight = GetMinimumWindowHeightInPhysicalPixels();
            var updated = _settingsService.Current.Clone();
            updated.SettingsWindowLeft = left;
            updated.SettingsWindowTop = top;
            updated.SettingsWindowWidth = Math.Max(minimumWidth, width);
            updated.SettingsWindowHeight = Math.Max(minimumHeight, height);
            _settingsService.Save(updated);
        }

        private void OnSettingsContentLoaded(object sender, RoutedEventArgs e)
        {
            if (_entranceAnimationPlayed || !new Windows.UI.ViewManagement.UISettings().AnimationsEnabled)
            {
                return;
            }

            _entranceAnimationPlayed = true;
            var visual = ElementCompositionPreview.GetElementVisual(SettingsContent);
            var compositor = visual.Compositor;
            visual.CenterPoint = new Vector3(
                (float)(SettingsContent.ActualWidth / 2),
                (float)(SettingsContent.ActualHeight / 2),
                0);
            visual.Opacity = 0;
            visual.Scale = new Vector3(0.98f, 0.98f, 1);

            var easing = compositor.CreateCubicBezierEasingFunction(
                new Vector2(0.1f, 0.9f),
                new Vector2(0.2f, 1.0f));
            var opacity = compositor.CreateScalarKeyFrameAnimation();
            opacity.InsertKeyFrame(1, 1, easing);
            opacity.Duration = TimeSpan.FromMilliseconds(180);
            var scale = compositor.CreateVector3KeyFrameAnimation();
            scale.InsertKeyFrame(1, Vector3.One, easing);
            scale.Duration = TimeSpan.FromMilliseconds(180);

            var batch = compositor.CreateScopedBatch(CompositionBatchTypes.Animation);
            visual.StartAnimation(nameof(visual.Opacity), opacity);
            visual.StartAnimation(nameof(visual.Scale), scale);
            batch.End();
            batch.Completed += (_, _) =>
            {
                visual.StopAnimation(nameof(visual.Opacity));
                visual.StopAnimation(nameof(visual.Scale));
                visual.Opacity = 1;
                visual.Scale = Vector3.One;
            };
        }

        private nint WindowSubclassProc(
            nint hWnd,
            uint message,
            nuint wParam,
            nint lParam,
            nuint subclassId,
            nuint refData)
        {
            if (message == WmGetMinMaxInfo)
            {
                ApplyMinimumTrackSize(lParam);
                return 0;
            }

            return DefSubclassProc(hWnd, message, wParam, lParam);
        }

        private void ApplyMinimumTrackSize(nint lParam)
        {
            var minMaxInfo = Marshal.PtrToStructure<MinMaxInfo>(lParam);
            minMaxInfo.MinimumTrackSize.X = GetMinimumWindowWidthInPhysicalPixels();
            minMaxInfo.MinimumTrackSize.Y = GetMinimumWindowHeightInPhysicalPixels();
            Marshal.StructureToPtr(minMaxInfo, lParam, false);
        }

        private int GetMinimumWindowWidthInPhysicalPixels()
        {
            return Math.Min(EffectivePixelsToPhysicalPixels(MinimumWindowWidth), GetCurrentWorkArea().Width);
        }

        private int GetMinimumWindowHeightInPhysicalPixels()
        {
            return Math.Min(EffectivePixelsToPhysicalPixels(MinimumWindowHeight), GetCurrentWorkArea().Height);
        }

        private RectInt32 GetCurrentWorkArea() =>
            (DisplayArea.GetFromWindowId(_appWindow.Id, DisplayAreaFallback.Nearest) ?? DisplayArea.Primary).WorkArea;

        private int EffectivePixelsToPhysicalPixels(int effectivePixels)
        {
            var dpi = Math.Max(96, GetDpiForWindow(_windowHandle));
            return (int)Math.Ceiling(effectivePixels * (dpi / 96.0));
        }

        private static int ClampRestoredOrigin(
            int restoredOrigin,
            int defaultOrigin,
            int workAreaStart,
            int workAreaEnd,
            int size)
        {
            var maxOrigin = workAreaEnd - size;
            if (maxOrigin < workAreaStart)
            {
                return workAreaStart;
            }

            if (restoredOrigin < workAreaStart || restoredOrigin > maxOrigin)
            {
                return Math.Clamp(defaultOrigin, workAreaStart, maxOrigin);
            }

            return restoredOrigin;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public int Width => Right - Left;
            public int Height => Bottom - Top;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MinMaxInfo
        {
            public NativePoint Reserved;
            public NativePoint MaxSize;
            public NativePoint MaxPosition;
            public NativePoint MinimumTrackSize;
            public NativePoint MaximumTrackSize;
        }

        private delegate nint SubclassProc(
            nint hWnd,
            uint message,
            nuint wParam,
            nint lParam,
            nuint subclassId,
            nuint refData);

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(nint hWnd);

        [DllImport("user32.dll")]
        private static extern short GetKeyState(int nVirtKey);

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern bool SetWindowSubclass(
            nint hWnd,
            SubclassProc pfnSubclass,
            nuint uIdSubclass,
            nuint dwRefData);

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern bool RemoveWindowSubclass(
            nint hWnd,
            SubclassProc pfnSubclass,
            nuint uIdSubclass);

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern nint DefSubclassProc(
            nint hWnd,
            uint uMsg,
            nuint wParam,
            nint lParam);
    }
}
