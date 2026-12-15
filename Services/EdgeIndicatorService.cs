using System;
using TrayDrop.Views;

namespace TrayDrop.Services
{
    public sealed class EdgeIndicatorService : IDisposable
    {
        private readonly AppSettingsService _settingsService;
        private EdgeTrayWindow? _edgeTrayWindow;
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
            }

            _edgeTrayWindow.ShowSurface();
        }

        internal bool IsOpenForAutoCollapse => _edgeTrayWindow?.IsOpenForAutoCollapse == true;
        internal bool IsPointerWithinSurface => _edgeTrayWindow?.IsPointerWithinSurface == true;
        internal bool KeepsTrayOpen => _edgeTrayWindow?.KeepsTrayOpen == true;

        public void Expand()
        {
            _edgeTrayWindow?.Expand();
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

            _edgeTrayWindow?.Close();
            _edgeTrayWindow = null;
            _disposed = true;
        }
    }
}
