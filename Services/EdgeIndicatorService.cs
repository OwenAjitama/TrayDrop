using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using Windows.ApplicationModel.DataTransfer;
using TrayDrop.Views;

namespace TrayDrop.Services
{
    public sealed class EdgeIndicatorService : IDisposable
    {
        private readonly AppSettingsService _settingsService;
        private EdgeTrayWindow? _edgeTrayWindow;
        private DisplayAreaWatcher? _displayWatcher;
        private int _displayRefreshQueued;
        private bool _indicatorRefreshQueued;
        private readonly Dictionary<string, EdgeIndicatorWindow> _indicators = new(StringComparer.OrdinalIgnoreCase);
        private bool _disposed;

        public EdgeIndicatorService(AppSettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public event EventHandler? SurfaceExpanded;
        public event EventHandler? SurfacePointerEntered;
        public event EventHandler? SurfacePointerExited;
        public event EventHandler? TrayFlyoutOpened;
        public event EventHandler? TrayFlyoutClosed;
        public event EventHandler? ExternalDragStarted;
        public event EventHandler? ExternalDragEnded;
        public event EventHandler? InternalReorderStarted;
        public event EventHandler? InternalReorderEnded;
        public event EventHandler? ItemsDragOutStarted;
        public event EventHandler? ItemsDragOutEnded;
        public event EventHandler? DockDragStarted;
        public event EventHandler? DockDragEnded;
        public event EventHandler? SearchStarted;
        public event EventHandler? SearchEnded;
        public event EventHandler? SettingsRequested;

        public void Show()
        {
            if (_disposed)
            {
                return;
            }

            if (_edgeTrayWindow is null)
            {
                _edgeTrayWindow = new EdgeTrayWindow(_settingsService);
                _edgeTrayWindow.SurfaceExpanded += (_, _) =>
                    SurfaceExpanded?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.SurfacePointerEntered += (_, _) =>
                    SurfacePointerEntered?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.SurfacePointerExited += (_, _) =>
                    SurfacePointerExited?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.TrayFlyoutOpened += (_, _) =>
                    TrayFlyoutOpened?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.TrayFlyoutClosed += (_, _) =>
                    TrayFlyoutClosed?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.ExternalDragStarted += (_, _) =>
                    ExternalDragStarted?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.ExternalDragEnded += (_, _) =>
                    ExternalDragEnded?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.InternalReorderStarted += (_, _) =>
                    InternalReorderStarted?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.InternalReorderEnded += (_, _) =>
                    InternalReorderEnded?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.ItemsDragOutStarted += (_, _) =>
                    ItemsDragOutStarted?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.ItemsDragOutEnded += (_, _) =>
                    ItemsDragOutEnded?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.DockDragStarted += (_, _) =>
                    DockDragStarted?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.DockDragEnded += (_, _) =>
                    DockDragEnded?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.SearchStarted += (_, _) =>
                    SearchStarted?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.SearchEnded += (_, _) =>
                    SearchEnded?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.SettingsRequested += (_, _) =>
                    SettingsRequested?.Invoke(this, EventArgs.Empty);
                _edgeTrayWindow.DisplayPlacementChanged += OnDisplayPlacementChanged;
                _settingsService.SettingsChanged += OnTraySettingsChanged;
                _displayWatcher = DisplayArea.CreateWatcher();
                _displayWatcher.Added += (_, _) => QueueDisplayRefresh();
                _displayWatcher.Removed += (_, _) => QueueDisplayRefresh();
                _displayWatcher.Updated += (_, _) => QueueDisplayRefresh();
                _displayWatcher.Start();
            }

            _edgeTrayWindow.ShowSurface();
            QueueIndicatorRefresh();
        }

        private void QueueDisplayRefresh()
        {
            if (_edgeTrayWindow is not { } window || Interlocked.Exchange(ref _displayRefreshQueued, 1) != 0)
            {
                return;
            }

            if (!window.DispatcherQueue.TryEnqueue(() =>
            {
                Interlocked.Exchange(ref _displayRefreshQueued, 0);
                if (!_disposed)
                {
                    window.UpdateDisplays(TrayDisplayLayout.Read());
                    QueueIndicatorRefresh();
                }
            }))
            {
                Interlocked.Exchange(ref _displayRefreshQueued, 0);
            }
        }

        private void OnDisplayPlacementChanged(object? sender, EventArgs e) => QueueIndicatorRefresh();

        private void OnTraySettingsChanged(object? sender, Models.AppSettings settings) => QueueIndicatorRefresh();

        private void QueueIndicatorRefresh()
        {
            if (_disposed || _indicatorRefreshQueued || _edgeTrayWindow is not { } panel)
            {
                return;
            }

            _indicatorRefreshQueued = panel.DispatcherQueue.TryEnqueue(() =>
            {
                _indicatorRefreshQueued = false;
                if (!_disposed)
                {
                    RefreshIndicators(panel);
                }
            });
        }

        private void RefreshIndicators(EdgeTrayWindow panel)
        {
            var settings = _settingsService.Current;
            if (!settings.ShowTrayOnAllDisplays)
            {
                CloseIndicators();
                return;
            }

            var displays = panel.Displays;
            var displayIds = displays.Select(display => display.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var id in _indicators.Keys.Where(id => !displayIds.Contains(id)).ToArray())
            {
                var indicator = _indicators[id];
                _indicators.Remove(id);
                indicator.Close();
            }

            foreach (var display in displays)
            {
                var show = !panel.IsSurfaceHidden && !StringComparer.OrdinalIgnoreCase.Equals(display.Id, panel.ActiveDisplayId);
                if (!_indicators.TryGetValue(display.Id, out var indicator))
                {
                    if (!show)
                    {
                        continue;
                    }

                    indicator = new EdgeIndicatorWindow(() => panel.CanAcceptExternalFiles);
                    var id = display.Id;
                    indicator.OpenRequested += duringDrag => QueueOpenIndicator(panel, id, duringDrag);
                    indicator.FileDropped += async (_, e) =>
                    {
                        var deferral = e.GetDeferral();
                        e.Handled = true;
                        try
                        {
                            if (_disposed)
                            {
                                e.AcceptedOperation = DataPackageOperation.None;
                            }
                            else
                            {
                                await panel.DropFromIndicatorAsync(id, e);
                            }
                        }
                        finally
                        {
                            deferral.Complete();
                        }
                    };
                    _indicators.Add(id, indicator);
                }

                indicator.Update(display, settings, show);
            }
        }

        private void QueueOpenIndicator(EdgeTrayWindow panel, string id, bool duringDrag)
        {
            // Leave the indicator's input callback before the shared panel replaces it.
            panel.DispatcherQueue.TryEnqueue(() =>
            {
                if (!_disposed && _indicators.TryGetValue(id, out var indicator) &&
                    indicator.IsShown && indicator.IsPointerWithinHandle)
                {
                    panel.OpenFromIndicator(id, duringDrag);
                }
            });
        }

        private void CloseIndicators()
        {
            var indicators = _indicators.Values.ToArray();
            _indicators.Clear();
            foreach (var indicator in indicators)
            {
                indicator.Close();
            }
        }

        internal bool IsOpenForAutoCollapse => _edgeTrayWindow?.IsOpenForAutoCollapse == true;
        internal bool IsPointerWithinSurface => _edgeTrayWindow?.IsPointerWithinSurface == true;
        internal bool KeepsTrayOpen => _edgeTrayWindow?.KeepsTrayOpen == true;

        public void Expand()
        {
            if (_edgeTrayWindow is { } panel)
            {
                if (panel.IsSurfaceHidden)
                {
                    panel.ShowSurface();
                }
                panel.Expand();
            }
        }

        internal void ExpandOnHover()
        {
            _edgeTrayWindow?.ExpandOnHover();
        }

        public void Collapse(bool manuallyRequested = false)
        {
            _edgeTrayWindow?.Collapse(manuallyRequested);
        }

        public void CollapseImmediately()
        {
            _edgeTrayWindow?.CollapseImmediately();
        }

        public void SetSettingsOpen(bool isOpen)
        {
            _edgeTrayWindow?.SetSettingsOpen(isOpen);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            if (_displayWatcher is { Status: DisplayAreaWatcherStatus.Started or DisplayAreaWatcherStatus.EnumerationCompleted } watcher)
            {
                watcher.Stop();
            }
            _displayWatcher = null;
            _settingsService.SettingsChanged -= OnTraySettingsChanged;
            CloseIndicators();
            _edgeTrayWindow?.Close();
            _edgeTrayWindow = null;
        }
    }
}
