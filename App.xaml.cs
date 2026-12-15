using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using System;
using System.Threading;
using TrayDrop.Models;
using TrayDrop.Services;
using TrayDrop.Views;

namespace TrayDrop
{
    public partial class App : Application
    {
        // A tray utility must have exactly one owner for its edge surface, global
        // hotkeys, and notification icon. A named mutex also covers launches that
        // originate outside the packaged activation pipeline.
        private static Mutex? s_singleInstanceMutex;
        private TrayIconService? _trayIconService;
        private EdgeIndicatorService? _edgeIndicatorService;
        private LanWebDavService? _lanWebDavService;
        private SettingsWindow? _settingsWindow;
        private WelcomeWindow? _welcomeWindow;
        private readonly AppSettingsService _settingsService;
        private readonly DispatcherTimer _collapseTimer;
        private (bool Enabled, int Seconds) _autoCollapse;
        private bool _waitingForTrayOperation;
        private bool _isTrayFlyoutOpen;
        private bool _isExternalDragActive;
        private bool _isInternalReorderActive;
        private bool _isDraggingItemsOut;
        private bool _isDockDragActive;
        private bool _isSearchActive;
        private readonly bool _isPrimaryInstance;

        public App()
        {
            InitializeComponent();
            _isPrimaryInstance = TryAcquireSingleInstance();
            _settingsService = new AppSettingsService();

            _autoCollapse = (_settingsService.Current.AutoCollapseEnabled, _settingsService.Current.AutoCollapseDelaySeconds);
            _collapseTimer = new DispatcherTimer();
            _collapseTimer.Tick += (_, _) => CollapseIfPointerIsAway();
            _settingsService.SettingsChanged += OnAutoCollapseSettingsChanged;
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            if (!_isPrimaryInstance)
            {
                // Do not create a second, independent tray icon/window when the
                // executable is launched again (for example by a shell shortcut).
                Exit();
                return;
            }

            LocalizationService.Initialize(_settingsService.Current.DisplayLanguage);

            _lanWebDavService ??= new LanWebDavService(_settingsService);

            _trayIconService ??= new TrayIconService(
                DispatcherQueue.GetForCurrentThread(),
                ShowTrayPreview,
                HideTrayPreview,
                ShowSettings,
                ExitApplication);

            if (_edgeIndicatorService is null)
            {
                _edgeIndicatorService = new EdgeIndicatorService(_settingsService);
                _edgeIndicatorService.SurfaceExpanded += OnSurfaceExpanded;
                _edgeIndicatorService.SurfacePointerEntered += OnSurfacePointerEntered;
                _edgeIndicatorService.SurfacePointerExited += OnSurfacePointerExited;
                _edgeIndicatorService.TrayFlyoutOpened += OnTrayFlyoutOpened;
                _edgeIndicatorService.TrayFlyoutClosed += OnTrayFlyoutClosed;
                _edgeIndicatorService.ExternalDragStarted += OnExternalDragStarted;
                _edgeIndicatorService.ExternalDragEnded += OnExternalDragEnded;
                _edgeIndicatorService.InternalReorderStarted += OnInternalReorderStarted;
                _edgeIndicatorService.InternalReorderEnded += OnInternalReorderEnded;
                _edgeIndicatorService.ItemsDragOutStarted += OnItemsDragOutStarted;
                _edgeIndicatorService.ItemsDragOutEnded += OnItemsDragOutEnded;
                _edgeIndicatorService.DockDragStarted += OnDockDragStarted;
                _edgeIndicatorService.DockDragEnded += OnDockDragEnded;
                _edgeIndicatorService.SearchStarted += OnSearchStarted;
                _edgeIndicatorService.SearchEnded += OnSearchEnded;
                _edgeIndicatorService.SettingsRequested += OnSettingsRequested;
            }

            _edgeIndicatorService.Show();
            ShowFirstRunGuideIfNeeded();
        }

        private void ShowFirstRunGuideIfNeeded()
        {
            if (_settingsService.Current.HasSeenFirstRunGuide || _welcomeWindow is not null)
            {
                return;
            }

            _welcomeWindow = new WelcomeWindow();
            _welcomeWindow.Closed += (_, _) =>
            {
                _welcomeWindow = null;
                var updated = _settingsService.Current.Clone();
                updated.HasSeenFirstRunGuide = true;
                _settingsService.Save(updated);
            };
            _welcomeWindow.Activate();
        }

        private void ShowTrayPreview()
        {
            _collapseTimer.Stop();
            _edgeIndicatorService?.Expand();
        }

        private void HideTrayPreview()
        {
            _collapseTimer.Stop();
            _edgeIndicatorService?.Collapse(manuallyRequested: true);
        }

        private void ShowSettings()
        {
            if (_settingsWindow is null)
            {
                _settingsWindow = new SettingsWindow(_settingsService, _lanWebDavService);
                _settingsWindow.Closed += (_, _) =>
                {
                    _settingsWindow = null;
                };
            }

            _settingsWindow.Activate();
        }

        private void OnSettingsRequested(object? sender, EventArgs e)
        {
            ShowSettings();
        }

        private void OnInternalReorderStarted(object? sender, EventArgs e)
        {
            _isInternalReorderActive = true;
            _collapseTimer.Stop();
        }

        private void OnInternalReorderEnded(object? sender, EventArgs e)
        {
            _isInternalReorderActive = false;
            ScheduleCollapse();
        }

        private void OnItemsDragOutStarted(object? sender, EventArgs e)
        {
            _isDraggingItemsOut = true;
            _collapseTimer.Stop();
        }

        private void OnItemsDragOutEnded(object? sender, EventArgs e)
        {
            _isDraggingItemsOut = false;
            ScheduleCollapse();
        }

        private void OnDockDragStarted(object? sender, EventArgs e)
        {
            _isDockDragActive = true;
            _collapseTimer.Stop();
        }

        private void OnDockDragEnded(object? sender, EventArgs e)
        {
            _isDockDragActive = false;
            ScheduleCollapse();
        }

        private void OnSearchStarted(object? sender, EventArgs e)
        {
            _isSearchActive = true;
            _collapseTimer.Stop();
        }

        private void OnSearchEnded(object? sender, EventArgs e)
        {
            _isSearchActive = false;
            ScheduleCollapse();
        }

        private void OnSurfaceExpanded(object? sender, EventArgs e) => ScheduleCollapse();

        private void OnSurfacePointerEntered(object? sender, EventArgs e)
        {
            _collapseTimer.Stop();
            if (!_isDraggingItemsOut)
            {
                _edgeIndicatorService?.ExpandOnHover();
            }
        }

        private void OnSurfacePointerExited(object? sender, EventArgs e)
        {
            ScheduleCollapse();
        }

        private void OnTrayFlyoutOpened(object? sender, EventArgs e)
        {
            _isTrayFlyoutOpen = true;
            _collapseTimer.Stop();
        }

        private void OnTrayFlyoutClosed(object? sender, EventArgs e)
        {
            _isTrayFlyoutOpen = false;
            ScheduleCollapse();
        }

        private void OnExternalDragStarted(object? sender, EventArgs e)
        {
            _isExternalDragActive = true;
            _collapseTimer.Stop();
            _edgeIndicatorService?.Expand();
        }

        private void OnExternalDragEnded(object? sender, EventArgs e)
        {
            _isExternalDragActive = false;
            ScheduleCollapse();
        }

        private void OnAutoCollapseSettingsChanged(object? sender, AppSettings settings)
        {
            var updated = (settings.AutoCollapseEnabled, settings.AutoCollapseDelaySeconds);
            if (_autoCollapse == updated)
            {
                return;
            }
            _autoCollapse = updated;
            ScheduleCollapse();
        }

        private bool CanScheduleCollapse => _autoCollapse.Enabled &&
            _edgeIndicatorService is { IsOpenForAutoCollapse: true, IsPointerWithinSurface: false } &&
            !_isTrayFlyoutOpen && !_isExternalDragActive && !_isInternalReorderActive &&
            !_isDraggingItemsOut && !_isDockDragActive && !_isSearchActive;

        private void ScheduleCollapse()
        {
            _collapseTimer.Stop();
            if (!CanScheduleCollapse)
            {
                return;
            }

            _waitingForTrayOperation = _edgeIndicatorService?.KeepsTrayOpen == true;
            _collapseTimer.Interval = _waitingForTrayOperation
                ? TimeSpan.FromMilliseconds(150)
                : TimeSpan.FromSeconds(_autoCollapse.Seconds);
            _collapseTimer.Start();
        }

        private void CollapseIfPointerIsAway()
        {
            _collapseTimer.Stop();
            if (!CanScheduleCollapse)
            {
                return;
            }

            // Give a completed operation the full idle delay.
            if (_waitingForTrayOperation || _edgeIndicatorService?.KeepsTrayOpen == true)
            {
                ScheduleCollapse();
                return;
            }

            _edgeIndicatorService?.Collapse();
        }

        private void ExitApplication()
        {
            _collapseTimer.Stop();
            _settingsService.SettingsChanged -= OnAutoCollapseSettingsChanged;

            if (_edgeIndicatorService is not null)
            {
                _edgeIndicatorService.SurfaceExpanded -= OnSurfaceExpanded;
                _edgeIndicatorService.SurfacePointerEntered -= OnSurfacePointerEntered;
                _edgeIndicatorService.SurfacePointerExited -= OnSurfacePointerExited;
                _edgeIndicatorService.TrayFlyoutOpened -= OnTrayFlyoutOpened;
                _edgeIndicatorService.TrayFlyoutClosed -= OnTrayFlyoutClosed;
                _edgeIndicatorService.ExternalDragStarted -= OnExternalDragStarted;
                _edgeIndicatorService.ExternalDragEnded -= OnExternalDragEnded;
                _edgeIndicatorService.InternalReorderStarted -= OnInternalReorderStarted;
                _edgeIndicatorService.InternalReorderEnded -= OnInternalReorderEnded;
                _edgeIndicatorService.ItemsDragOutStarted -= OnItemsDragOutStarted;
                _edgeIndicatorService.ItemsDragOutEnded -= OnItemsDragOutEnded;
                _edgeIndicatorService.DockDragStarted -= OnDockDragStarted;
                _edgeIndicatorService.DockDragEnded -= OnDockDragEnded;
                _edgeIndicatorService.SearchStarted -= OnSearchStarted;
                _edgeIndicatorService.SearchEnded -= OnSearchEnded;
                _edgeIndicatorService.SettingsRequested -= OnSettingsRequested;
            }

            _welcomeWindow?.Close();
            _welcomeWindow = null;
            _edgeIndicatorService?.Dispose();
            _edgeIndicatorService = null;
            _settingsWindow?.Close();
            _settingsWindow = null;
            _trayIconService?.Dispose();
            _trayIconService = null;
            _lanWebDavService?.Dispose();
            _lanWebDavService = null;
            ReleaseSingleInstance();
            Exit();
        }

        private static bool TryAcquireSingleInstance()
        {
            try
            {
                s_singleInstanceMutex = new Mutex(
                    initiallyOwned: true,
                    name: @"Local\TrayDrop.EdgeSurface.Singleton",
                    createdNew: out var createdNew);
                return createdNew;
            }
            catch
            {
                // If the OS cannot create the mutex, retain the existing startup
                // behaviour rather than preventing the application from opening.
                return true;
            }
        }

        private static void ReleaseSingleInstance()
        {
            if (s_singleInstanceMutex is null)
            {
                return;
            }

            try
            {
                s_singleInstanceMutex.ReleaseMutex();
            }
            catch (ApplicationException)
            {
                // The process did not own the mutex.
            }
            finally
            {
                s_singleInstanceMutex.Dispose();
                s_singleInstanceMutex = null;
            }
        }
    }
}
