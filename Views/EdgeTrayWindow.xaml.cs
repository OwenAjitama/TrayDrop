using Microsoft.UI.Windowing;
using Microsoft.UI.Composition;
using Microsoft.UI.Input;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Numerics;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;
using Windows.Storage;
using Windows.Storage.FileProperties;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI.ViewManagement;
using WinRT.Interop;
using TrayDrop.Models;
using TrayDrop.Services;

namespace TrayDrop.Views
{
    public sealed partial class EdgeTrayWindow : Window
    {
        private const int DefaultExpandedWidth = 320;
        private const int DefaultExpandedHeight = 560;
        private const int MinExpandedWidth = 260;
        private const int MinExpandedHeight = 360;
        private const int DefaultCollapsedHandleLength = TrayDisplay.HandleLength;
        private const int DefaultCollapsedHandleThickness = TrayDisplay.HandleThickness;
        private const int CollapsedHandleCornerRadius = 12;
        private const float ExpandedCornerExtent = 32;
        private const double DefaultCollapsedHandleOpacity = 1;
        private const int ExpandDurationMs = 260;
        private const int CollapseDurationMs = 240;
        private const int DockSnapDurationMs = 200;
        private const int MaxExpandedHeight = 900;
        private const int DwmwaNcRenderingPolicy = 2;
        private const int DwmwaWindowCornerPreference = 33;
        private const int DwmwaBorderColor = 34;
        private const int DwmwcpDoNotRound = 1;
        private const int DwmncrpDisabled = 1;
        private const uint DwmBbEnable = 0x00000001;
        private const uint DwmBbBlurRegion = 0x00000002;
        private const int DwmColorNone = unchecked((int)0xFFFFFFFE);
        private const int DockTargetThreshold = 72;
        private const uint ShgfiIcon = 0x000000100;
        private const uint ShgfiSmallIcon = 0x000000001;
        private const uint ShgfiUseFileAttributes = 0x000000010;

        private const int GwlStyle = -16;
        private const int GwlExStyle = -20;
        private const int WmEraseBackground = 0x0014;
        private const int GdiBlackBrush = 4;
        private const int WmDwmCompositionChanged = 0x031E;
        private const int WmNcCalcSize = 0x0083;
        private const int WmNcHitTest = 0x0084;
        private const int WmNcPaint = 0x0085;
        private const int WmNcActivate = 0x0086;
        private const int WmGetMinMaxInfo = 0x0024;
        private const int WmHotkey = 0x0312;
        private const int WmClipboardUpdate = 0x031D;
        private const int ToggleHotkeyId = 0x5101;
        private const int CopyAllHotkeyId = 0x5102;
        private const int CaptureSelectionHotkeyId = 0x5103;
        private const int CopyByIndexHotkeyBaseId = 0x5110;
        private const uint ModAlt = 0x0001;
        private const uint ModControl = 0x0002;
        private const uint ModShift = 0x0004;
        private const uint ModNoRepeat = 0x4000;
        private const int ShowWindowHide = 0;
        private const int ShowWindowNoActivate = 4;
        private const int HtClient = 1;
        private const int SwpNoMove = 0x0002;
        private const int SwpNoSize = 0x0001;
        private const int SwpNoZOrder = 0x0004;
        private const int SwpNoCopyBits = 0x0100;
        private const int SwpNoActivate = 0x0010;
        private const int SwpShowWindow = 0x0040;
        private const int SwpFrameChanged = 0x0020;
        private const int WsThickFrame = 0x00040000;
        private const int WsCaption = 0x00C00000;
        private const int WsExWindowEdge = 0x00000100;
        private const int WsExToolWindow = 0x00000080;
        private const int WsExAppWindow = 0x00040000;
        private const int WsExNoActivate = 0x08000000;
        private const long HwndTopmostValue = -1;

        private static readonly nint HwndTopmost = new(HwndTopmostValue);
        private static readonly nuint ResizeSubclassId = 2;

        private readonly AppWindow _appWindow;
        private readonly AppSettingsService _settingsService;
        private readonly TrayItemPersistenceService _itemPersistenceService = new();
        private readonly ObservableCollection<TrayItem> _trayItems = new();
        private readonly ObservableCollection<TrayItem> _visibleTrayItems = new();
        private readonly ObservableCollection<object> _visibleTrayRows = new();
        private readonly HashSet<string> _collapsedTypeGroups = new(StringComparer.Ordinal);
        private readonly nint _windowHandle;
        private readonly DispatcherTimer _dragLeaveTimer;
        private readonly DispatcherTimer _dropConfirmationTimer;
        private DispatcherTimer? _pointerMonitorTimer;
        private readonly SubclassProc _subclassProc;
        private readonly Visual _traySurfaceVisual;
        private readonly CompositionPathGeometry _trayOutline;
        private readonly Visual _trayContentVisual;
        private readonly Visual _collapsedHandleVisual;
        private readonly UISettings _uiSettings = new();
        private readonly SolidColorBrush _trayFill = new();
        private string? _appliedTrayMaterial;
        private readonly CompositionPathGeometry _materialInnerOutline;
        private readonly CompositionPath _offscreenMaterialOutline;
        private EventHandler<object>? _morphFrameHandler;
        private bool _hasMorphEntryRegion;
        private bool IsMorphing => _surfaceState is SurfaceState.Expanding or SurfaceState.Collapsing;
        private bool _isDarkTheme;
        private bool _isExpanded;
        private bool _hasAppliedPostActivationBounds;
        private bool _isExternalDragActive;
        private bool _isDockDragging;
        private bool _isInternalReorderInProgress;
        private bool _isReorderArmed;
        private bool _canUseInternalReorder;
        private bool _isDraggingItemsOut;
        private bool _isUserResizing;
        private bool _isApplyingResizeSettings;
        private bool _isSearchActive;
        private bool _itemsLoadStarted;
        private Task? _itemsLoadTask;
        private bool _isSurfaceHidden;
        private bool _clipboardListenerRegistered;
        private bool _isProcessingClipboardUpdate;
        private bool _clipboardUpdatePending;
        private DateTimeOffset _ignoreClipboardUntil;
        private HashSet<string>? _lastAppClipboardPaths;
        private string _dockDragStartSide = "Right";
        private double _dockDragStartOffset;
        private string? _dockDragStartDisplayId;
        private uint _dockDragStartDpi;
        private NativePoint _dockDragStartPointer;
        private NativePoint _dockDragGrabOffsetInWindow;
        private PointInt32? _lastDockDragPoint;
        private uint? _dockDragPointerId;
        private int _dockDragMouseButton;
        private readonly DispatcherTimer _dockDragMouseTimer = new() { Interval = TimeSpan.FromMilliseconds(16) };
        private int _boundsAnimationVersion;
        private EventHandler<object>? _boundsAnimationHandler;
        private NativePoint? _manualCollapsePointer;
        private bool _collapseAfterExpand;
        private bool _expandAfterCollapse;
        private RectInt32 _morphCollapsedBounds;
        private RectInt32 _morphExpandedBounds;
        private SurfaceState _surfaceState = SurfaceState.Collapsed;
        private string _sortMode = "Custom";
        private string _filterMode = "All";
        private string _searchQuery = string.Empty;
        private string? _previewItemId;
        private int _expandedWidth = DefaultExpandedWidth;
        private int _expandedHeight = DefaultExpandedHeight;
        private AppSettings _settings;
        private TrayDisplayLayout _displayLayout = TrayDisplayLayout.Read();
        private string? _targetDisplayId;
        private bool _displayRefreshPending;

        internal event EventHandler? DisplayPlacementChanged;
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

        public EdgeTrayWindow(AppSettingsService settingsService)
        {
            InitializeComponent();
            AddResizeGrips();
            SurfaceRoot.Language = LocalizationService.LanguageTag;
            if (LocalizationService.IsRightToLeft)
            {
                // Mirror the contents without reversing the physically docked arrows.
                TrayContentRoot.FlowDirection = FlowDirection.RightToLeft;
            }
            Title = LocalizationService.AppDisplayName;
            AutomationProperties.SetName(StateLogoImage, Title);
            _traySurfaceVisual = ElementCompositionPreview.GetElementVisual(TraySurface);
            _trayContentVisual = ElementCompositionPreview.GetElementVisual(TrayContentRoot);
            _collapsedHandleVisual = ElementCompositionPreview.GetElementVisual(CollapsedHandlePill);
            var compositor = _traySurfaceVisual.Compositor;
            _trayOutline = compositor.CreatePathGeometry();
            _traySurfaceVisual.Clip = compositor.CreateGeometricClip(_trayOutline);
            _traySurfaceVisual.BorderMode = CompositionBorderMode.Soft;

            var materialVisual = ElementCompositionPreview.GetElementVisual(TrayBackdropClip);
            _materialInnerOutline = compositor.CreatePathGeometry();
            _offscreenMaterialOutline = new CompositionPath(CanvasGeometry.CreateRectangle(null, -2, -2, 1, 1));
            materialVisual.Clip = compositor.CreateGeometricClip(_materialInnerOutline);
            materialVisual.BorderMode = CompositionBorderMode.Soft;

            TraySurface.SizeChanged += OnTraySurfaceSizeChanged;
            CollapsedHandlePill.SizeChanged += (_, _) => UpdateCollapsedMaterialEdge();
            _settingsService = settingsService;
            _settings = _settingsService.Current.Clone();
            SelectPreferredDisplay();
            _expandedWidth = _settings.PanelWidth;
            _expandedHeight = _settings.PanelHeight;
            TrayItemsList.ItemsSource = _visibleTrayRows;

            _windowHandle = WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(_windowHandle);
            _appWindow = AppWindow.GetFromWindowId(windowId);
            SystemBackdrop = new TransparentWindowBackdrop();
            ConfigureTrayMaterial();
            WindowIconService.Apply(_appWindow);
            ApplySystemTheme();
            _uiSettings.ColorValuesChanged += OnSystemColorValuesChanged;

            ConfigurePresenter();
            ApplyBorderlessChrome(_windowHandle);
            HideFromTaskbar();
            ApplyCollapsedStateImmediately();
            SetAlwaysOnTop();

            _subclassProc = WindowSubclassProc;
            SetWindowSubclass(_windowHandle, _subclassProc, ResizeSubclassId, 0);
            RegisterConfiguredHotkeys();
            Closed += (_, _) =>
            {
                CancelBoundsAnimation();
                _dockDragMouseTimer.Stop();
                _pointerMonitorTimer?.Stop();
                UnregisterHotKey(_windowHandle, ToggleHotkeyId);
                UnregisterHotKey(_windowHandle, CopyAllHotkeyId);
                UnregisterConfiguredActionHotkeys();
                UpdateClipboardListener(enable: false);
                _uiSettings.ColorValuesChanged -= OnSystemColorValuesChanged;
                _settingsService.SettingsChanged -= OnSettingsChanged;
                RemoveWindowSubclass(_windowHandle, _subclassProc, ResizeSubclassId);
            };

            SurfaceRoot.AddHandler(UIElement.KeyDownEvent,
                new KeyEventHandler((_, _) => _isNavigatingWithKeyboard = true), handledEventsToo: true);
            SurfaceRoot.AddHandler(UIElement.PointerPressedEvent,
                new PointerEventHandler((_, _) => _isNavigatingWithKeyboard = false), handledEventsToo: true);
            SurfaceRoot.PointerEntered += (_, _) => SurfacePointerEntered?.Invoke(this, EventArgs.Empty);
            SurfaceRoot.PointerExited += (_, _) =>
            {
                if (_surfaceState != SurfaceState.Collapsing &&
                    _manualCollapsePointer is { } start && GetCursorPos(out var cursor) &&
                    (cursor.X != start.X || cursor.Y != start.Y))
                {
                    _manualCollapsePointer = null;
                }
                SurfacePointerExited?.Invoke(this, EventArgs.Empty);
            };
            SurfaceRoot.DragEnter += OnExternalDragEnter;
            SurfaceRoot.DragOver += OnExternalDragOver;
            SurfaceRoot.DragLeave += OnExternalDragLeave;
            SurfaceRoot.Drop += OnExternalDrop;
            TopDockHandle.PointerPressed += OnPositionHandlePointerPressed;
            TopDockHandle.PointerMoved += OnPositionHandlePointerMoved;
            TopDockHandle.PointerReleased += OnPositionHandlePointerReleased;
            TopDockHandle.PointerCanceled += OnPositionHandlePointerCanceled;
            TopDockHandle.PointerCaptureLost += OnPositionHandlePointerCaptureLost;
            _dockDragMouseTimer.Tick += OnDockDragMouseTick;
            _settingsService.SettingsChanged += OnSettingsChanged;

            _dragLeaveTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(250)
            };
            _dragLeaveTimer.Tick += (_, _) => CompleteExternalDrag();

            _dropConfirmationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(1300)
            };
            _dropConfirmationTimer.Tick += (_, _) =>
            {
                _dropConfirmationTimer.Stop();
                if (OperationStatusText.Text == LocalizationService.T("已暂存到 TrayDrop")) ClearStatus();
            };

            // The collapsed edge handle is the entry point on each display. Keep
            // it on the monitor currently under the pointer, including monitors
            // with negative coordinates or a different DPI scale.
            _pointerMonitorTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(120)
            };
            _pointerMonitorTimer.Tick += (_, _) => SyncPointerDisplayWhileCollapsed();
        }

        private void OnSystemColorValuesChanged(UISettings sender, object args)
        {
            DispatcherQueue.TryEnqueue(ApplySystemTheme);
        }

        private void OnTraySurfaceSizeChanged(object sender, SizeChangedEventArgs args)
        {
            if (!IsMorphing)
            {
                UpdateTrayOutline(new Vector4(0, 0, (float)args.NewSize.Width, (float)args.NewSize.Height),
                    ExpandedCornerExtent);
            }
        }

        private void UpdateTrayOutline(Vector4 bounds, float cornerExtent)
        {
            var left = bounds.X;
            var top = bounds.Y;
            var width = bounds.Z;
            var height = bounds.W;
            var right = left + width;
            var bottom = top + height;
            var extent = Math.Min(cornerExtent, Math.Min(width, height) / 2);
            if (extent <= 0)
            {
                return;
            }

            _trayOutline.Path = new CompositionPath(CreateContinuousOutline(left, top, right, bottom, extent));
            if (!IsMorphing && _isExpanded)
            {
                // The native material ends one physical pixel inside the vector edge.
                var inset = ToEffectiveOffset(1);
                var innerExtent = Math.Max(0.1f, extent - inset);
                var innerLeft = left + inset;
                var innerTop = top + inset;
                var innerRight = right - inset;
                var innerBottom = bottom - inset;
                _materialInnerOutline.Path = new CompositionPath(CreateContinuousOutline(
                    innerLeft, innerTop, innerRight, innerBottom, innerExtent));

                var rim = new PathGeometry { FillRule = FillRule.EvenOdd };
                rim.Figures.Add(CreateRimFigure(left, top, right, bottom, extent));
                rim.Figures.Add(CreateRimFigure(innerLeft, innerTop, innerRight, innerBottom, innerExtent));
                TrayEdge.Data = rim;
            }
        }

        private static CanvasGeometry CreateContinuousOutline(float left, float top, float right,
            float bottom, float extent)
        {
            using var path = new CanvasPathBuilder(null);
            path.BeginFigure(left + extent, top);
            AddContinuousCorners(left, top, right, bottom, extent, path.AddLine, path.AddCubicBezier);
            path.EndFigure(CanvasFigureLoop.Closed);
            return CanvasGeometry.CreatePath(path);
        }

        private static PathFigure CreateRimFigure(float left, float top, float right, float bottom, float extent)
        {
            var figure = new PathFigure
            {
                StartPoint = new Windows.Foundation.Point(left + extent, top),
                IsClosed = true
            };
            Windows.Foundation.Point AsPoint(Vector2 value) => new(value.X, value.Y);
            AddContinuousCorners(left, top, right, bottom, extent,
                end => figure.Segments.Add(new LineSegment { Point = AsPoint(end) }),
                (first, second, end) => figure.Segments.Add(new BezierSegment
                {
                    Point1 = AsPoint(first),
                    Point2 = AsPoint(second),
                    Point3 = AsPoint(end)
                }));
            return figure;
        }

        private static void AddContinuousCorners(float left, float top, float right, float bottom, float extent,
            Action<Vector2> addLine, Action<Vector2, Vector2, Vector2> addBezier)
        {
            AddCorner(new Vector2(right - extent, top), Vector2.UnitX, Vector2.UnitY);
            AddCorner(new Vector2(right, bottom - extent), Vector2.UnitY, -Vector2.UnitX);
            AddCorner(new Vector2(left + extent, bottom), -Vector2.UnitX, -Vector2.UnitY);
            AddCorner(new Vector2(left, top + extent), -Vector2.UnitY, Vector2.UnitX);

            void AddCorner(Vector2 start, Vector2 forward, Vector2 inward)
            {
                Vector2 Point(float x, float y) => start + extent * (x * forward + y * inward);

                // Collinear controls ease the curve into each straight edge.
                addLine(start);
                addBezier(Point(0.32f, 0), Point(0.50f, 0), Point(0.75f, 0.25f));
                addBezier(Point(1, 0.50f), Point(1, 0.68f), Point(1, 1));
            }
        }

        private void ApplySystemTheme()
        {
            var background = _uiSettings.GetColorValue(UIColorType.Background);
            _isDarkTheme = background.R < 128 && background.G < 128 && background.B < 128;
            SurfaceRoot.RequestedTheme = _isDarkTheme ? ElementTheme.Dark : ElementTheme.Light;
            _trayFill.Color = GetExpandedSurfaceColor();
            var edgeBrush = new SolidColorBrush(_isDarkTheme
                ? ColorHelper.FromArgb(112, 89, 92, 98)
                : ColorHelper.FromArgb(160, 242, 246, 250));
            TrayEdge.Fill = edgeBrush;
            CollapsedHandleEdge.Fill = edgeBrush;
            CollapsedHandleFill.Fill = new SolidColorBrush(GetCollapsedHandleColor());
            CollapsedHandleIcon.Foreground = new SolidColorBrush(GetCollapsedHandleGlyphColor());
        }

        private void ConfigureTrayMaterial()
        {
            var material = _settings.TrayMaterial;
            if (_appliedTrayMaterial == material)
            {
                return;
            }

            _appliedTrayMaterial = material;
            TrayBackdrop.SystemBackdrop = TrayMaterialBackdrop.Create(material);
            UpdateTrayMaterialVisibility();
        }

        private void UpdateTrayMaterialVisibility()
        {
            // Keep one native backdrop connected across the morph. Its clip moves offscreen
            // while the animated fill owns the surface.
            var hasMaterial = TrayBackdrop.SystemBackdrop is not null;
            var showExpandedMaterial = _isExpanded && !IsMorphing && hasMaterial;
            var showPillMaterial = _surfaceState == SurfaceState.Collapsed && hasMaterial;
            if (IsMorphing)
            {
                _materialInnerOutline.Path = _offscreenMaterialOutline;
            }
            if (!showPillMaterial)
            {
                TrayBackdrop.Margin = new Thickness(0);
                TrayBackdrop.CornerRadius = new CornerRadius(24);
            }
            TrayBackdropClip.Visibility = hasMaterial ? Visibility.Visible : Visibility.Collapsed;
            TrayEdge.Visibility = showExpandedMaterial ? Visibility.Visible : Visibility.Collapsed;
            TraySurface.Background = showExpandedMaterial ? null : _trayFill;
            CollapsedHandleEdge.Visibility = showPillMaterial ? Visibility.Visible : Visibility.Collapsed;
            CollapsedHandleFill.Visibility = showPillMaterial ? Visibility.Collapsed : Visibility.Visible;
        }

        public void ShowSurface()
        {
            _isSurfaceHidden = false;
            _pointerMonitorTimer?.Start();
            Activate();
            SetAlwaysOnTop();
            if (!_itemsLoadStarted)
            {
                _itemsLoadStarted = true;
                _itemsLoadTask = RestoreTrayItemsAsync();
            }
            if (!_hasAppliedPostActivationBounds)
            {
                _hasAppliedPostActivationBounds = true;
                DispatcherQueue.TryEnqueue(() =>
                {
                    if (_isExpanded)
                    {
                        ApplyExpandedStateImmediately();
                    }
                    else
                    {
                        ApplyCollapsedStateImmediately();
                    }

                    SetAlwaysOnTop();
                });
            }
        }

        private async Task RestoreTrayItemsAsync()
        {
            var restoredItems = await _itemPersistenceService.LoadAsync();
            foreach (var item in restoredItems)
            {
                item.ItemTypeText = GetTypeGroupDisplayName(GetItemCategory(item));
                item.PropertyChanged += OnTrayItemPropertyChanged;
                _trayItems.Add(item);
                _ = LoadThumbnailAsync(item);
            }

            NormalizeCustomOrder();
            UpdateItemsView();
            await SaveTrayItemsAsync();
            if (!string.IsNullOrWhiteSpace(_itemPersistenceService.LastLoadMessage))
            {
                ShowUserMessage(_itemPersistenceService.LastLoadMessage, InfoBarSeverity.Warning);
            }
        }

        public void Expand()
        {
            if (_isDockDragging)
            {
                return;
            }

            if (_surfaceState == SurfaceState.Collapsing)
            {
                _expandAfterCollapse = true;
                _collapseAfterExpand = false;
                return;
            }

            if (_surfaceState == SurfaceState.Expanding)
            {
                _collapseAfterExpand = false;
                return;
            }

            if (_surfaceState is SurfaceState.Expanded or
                SurfaceState.UserResizing or SurfaceState.DockDragging or
                SurfaceState.InternalReordering or SurfaceState.SearchActive)
            {
                return;
            }

            // The visible handle already owns a display. Use it even if the pointer
            // is crossing a shared screen boundary as the animation starts.
            BeginExpandAnimation();
        }

        internal IReadOnlyList<TrayDisplay> Displays => _displayLayout.Displays;
        internal string ActiveDisplayId => GetTargetDisplay().Id;
        internal bool IsSurfaceHidden => _isSurfaceHidden;
        internal bool CanAcceptExternalFiles => !_isDraggingItemsOut && !_isInternalReorderInProgress &&
            !_isDockDragging && !_isUserResizing && !_isChoosingFiles && !_isExporting &&
            _surfaceState != SurfaceState.NativeFlyoutOpen;

        internal bool OpenFromIndicator(string displayId, bool duringDrag)
        {
            if (_isSurfaceHidden || !_settings.ShowTrayOnAllDisplays ||
                _displayLayout.Find(displayId) is not { } display || !CanAcceptExternalFiles ||
                (_isExternalDragActive && !duringDrag))
            {
                return false;
            }

            if (display.Id != ActiveDisplayId)
            {
                _targetDisplayId = display.Id;
                _manualCollapsePointer = null;
                // Move the same panel to the new handle. Its list and selection remain intact.
                ApplyCollapsedStateImmediately();
                SetAlwaysOnTop();
            }

            ExpandOnHover();
            return true;
        }

        internal async Task DropFromIndicatorAsync(string displayId, DragEventArgs e)
        {
            if (!HasStorageItems(e) || !OpenFromIndicator(displayId, duringDrag: true))
            {
                e.AcceptedOperation = DataPackageOperation.None;
                return;
            }
            e.AcceptedOperation = DataPackageOperation.Copy;
            BeginExternalFileDrag();
            await AddDroppedItemsAsync(e);
            EndExternalDrag();
        }

        internal bool IsOpenForAutoCollapse => _isExpanded && !IsMorphing && !_isSurfaceHidden;

        internal bool IsPointerWithinSurface => GetCursorPos(out var cursor) &&
            GetWindowRect(_windowHandle, out var bounds) &&
            cursor.X >= bounds.Left && cursor.X < bounds.Right &&
            cursor.Y >= bounds.Top && cursor.Y < bounds.Bottom;

        internal void ExpandOnHover()
        {
            if (_manualCollapsePointer is { } start &&
                (_surfaceState == SurfaceState.Collapsing ||
                    (GetCursorPos(out var cursor) && cursor.X == start.X && cursor.Y == start.Y)))
            {
                return;
            }

            _manualCollapsePointer = null;
            Expand();
        }

        private void OnMinimizeTrayClicked(object sender, RoutedEventArgs e)
        {
            // Let XAML complete the button's input handling before changing the window chrome.
            DispatcherQueue.TryEnqueue(() => Collapse(manuallyRequested: true));
        }

        public void Collapse(bool manuallyRequested = false)
        {
            if (_surfaceState == SurfaceState.Expanding)
            {
                _collapseAfterExpand = true;
                _expandAfterCollapse = false;
                return;
            }

            if (_surfaceState == SurfaceState.Collapsing)
            {
                _expandAfterCollapse = false;
                return;
            }

            if (_surfaceState is SurfaceState.Collapsed ||
                _isInternalReorderInProgress || _isDockDragging ||
                _isUserResizing || _isDraggingItemsOut || _isExternalDragActive ||
                (!manuallyRequested && _isSearchActive))
            {
                return;
            }

            if (_isExpanded && !_isInternalReorderInProgress && !_isDockDragging)
            {
                _expandedWidth = Math.Max(MinExpandedWidth, ToEffectivePixels(_appWindow.Size.Width));
                _expandedHeight = Math.Max(MinExpandedHeight, ToEffectivePixels(_appWindow.Size.Height));
            }

            if (manuallyRequested && GetCursorPos(out var cursor))
            {
                _manualCollapsePointer = cursor;
            }
            BeginCollapseAnimation();
        }

        public void CollapseImmediately()
        {
            CancelDockDrag(restoreOriginalDock: true);
            CancelActiveMorphAnimation();
            ApplyCollapsedStateImmediately();
        }

        public void SetSettingsOpen(bool isOpen)
        {
            // Settings is intentionally non-modal: the edge tray remains usable
            // while the settings window is open.
        }

        private void BeginExpandAnimation()
        {
            CancelActiveMorphAnimation();
            CancelBoundsAnimation();
            _surfaceState = SurfaceState.Expanding;
            _collapseAfterExpand = false;
            _expandAfterCollapse = false;
            _morphCollapsedBounds = CalculateCollapsedWindowBounds(_settings.IndicatorSide, _settings.IndicatorOffset);
            _morphExpandedBounds = GetExpandedBounds();
            _isExpanded = true;
            UpdateTrayMaterialVisibility();
            PrepareMorphSurface();
            // Keep the native visible region at the floating handle's screen position
            // while WinUI arranges the larger window and submits its first frame.
            var clipOrigin = new PointInt32(_morphCollapsedBounds.X - _morphExpandedBounds.X,
                _morphCollapsedBounds.Y - _morphExpandedBounds.Y);
            _hasMorphEntryRegion = ApplyCollapsedWindowRegion(_windowHandle,
                new SizeInt32(_morphCollapsedBounds.Width, _morphCollapsedBounds.Height),
                2 * GetTargetDisplay().ToPixels(CollapsedHandleCornerRadius), clipOrigin);
            if (!_hasMorphEntryRegion)
            {
                SetWindowRgn(_windowHandle, 0, true);
            }
            MoveSurfaceBounds(_morphExpandedBounds);
            StartPanelMorphAnimation(expanding: true, ExpandDurationMs, FinishExpandAnimation);
        }

        private void BeginCollapseAnimation()
        {
            CancelActiveMorphAnimation();
            CancelBoundsAnimation();
            _surfaceState = SurfaceState.Collapsing;
            _expandAfterCollapse = false;
            _collapseAfterExpand = false;
            _morphExpandedBounds = new RectInt32(
                _appWindow.Position.X, _appWindow.Position.Y, _appWindow.Size.Width, _appWindow.Size.Height);
            _morphCollapsedBounds = CalculateCollapsedWindowBounds(_settings.IndicatorSide, _settings.IndicatorOffset);
            UpdateTrayMaterialVisibility();
            PrepareMorphSurface();
            StartPanelMorphAnimation(expanding: false, CollapseDurationMs, FinishCollapseAnimation);
        }

        private void PrepareMorphSurface()
        {
            ResizeGrips.Visibility = Visibility.Collapsed;
            MinimizeTrayButton.IsHitTestVisible = false;
            ConfigureCollapsedHandleForMorph(_morphCollapsedBounds, _morphExpandedBounds);
            TraySurface.Visibility = Visibility.Visible;
            TraySurface.Opacity = 1;
            CollapsedHandleRoot.Visibility = Visibility.Visible;
            CollapsedHandlePill.Visibility = Visibility.Visible;
            CollapsedHandlePill.Opacity = DefaultCollapsedHandleOpacity;
        }

        private void FinishExpandAnimation()
        {
            ApplyExpandedStateImmediately(applyBounds: false);
            if (_collapseAfterExpand)
            {
                _collapseAfterExpand = false;
                BeginCollapseAnimation();
                return;
            }
            SurfaceExpanded?.Invoke(this, EventArgs.Empty);
        }

        private void FinishCollapseAnimation()
        {
            var expandAfterCollapse = _expandAfterCollapse;
            _expandAfterCollapse = false;
            ApplyCollapsedStateImmediately();
            if (!IsPointerWithinSurface)
            {
                _manualCollapsePointer = null;
            }
            if (expandAfterCollapse)
            {
                BeginExpandAnimation();
            }
        }

        private void StartPanelMorphAnimation(bool expanding, int durationMilliseconds, Action completed)
        {
            if (!_uiSettings.AnimationsEnabled)
            {
                completed();
                return;
            }

            var compact = new Vector4(
                ToEffectiveOffset(_morphCollapsedBounds.X - _morphExpandedBounds.X),
                ToEffectiveOffset(_morphCollapsedBounds.Y - _morphExpandedBounds.Y),
                ToEffectiveOffset(_morphCollapsedBounds.Width),
                ToEffectiveOffset(_morphCollapsedBounds.Height));
            var expanded = new Vector4(0, 0,
                ToEffectiveOffset(_morphExpandedBounds.Width), ToEffectiveOffset(_morphExpandedBounds.Height));

            void DrawFrame(float progress)
            {
                var openness = expanding ? progress : 1 - progress;
                var eased = openness * openness * (3 - 2 * openness);
                UpdateTrayOutline(Vector4.Lerp(compact, expanded, eased),
                    CollapsedHandleCornerRadius + (ExpandedCornerExtent - CollapsedHandleCornerRadius) * eased);
                _trayContentVisual.Opacity = Math.Clamp((eased - 0.32f) / 0.59f, 0, 1);
                MinimizeTrayButton.Opacity = _trayContentVisual.Opacity;
                _collapsedHandleVisual.Opacity = 1 - Math.Clamp((eased - 0.10f) / 0.34f, 0, 1);
            }

            DrawFrame(0);
            // Start timing once the first frame can actually render. Layout and
            // the HWND resize are both asynchronous at the start of expansion.
            long? firstFrame = null;
            var firstFrameDrawn = false;
            _morphFrameHandler = (_, _) =>
            {
                firstFrame ??= System.Diagnostics.Stopwatch.GetTimestamp();
                if (_hasMorphEntryRegion)
                {
                    if (firstFrameDrawn)
                    {
                        ClearMorphEntryRegion();
                        firstFrame = System.Diagnostics.Stopwatch.GetTimestamp();
                    }
                    firstFrameDrawn = true;
                    return;
                }
                var elapsed = System.Diagnostics.Stopwatch.GetElapsedTime(firstFrame.Value).TotalMilliseconds;
                var progress = Math.Min(1, (float)(elapsed / durationMilliseconds));
                DrawFrame(progress);
                if (progress >= 1)
                {
                    CancelActiveMorphAnimation();
                    completed();
                }
            };
            CompositionTarget.Rendering += _morphFrameHandler;
        }

        private void ClearMorphEntryRegion()
        {
            if (_hasMorphEntryRegion)
            {
                _hasMorphEntryRegion = false;
                SetWindowRgn(_windowHandle, 0, true);
            }
        }

        private void CancelActiveMorphAnimation()
        {
            if (_morphFrameHandler is not null)
            {
                CompositionTarget.Rendering -= _morphFrameHandler;
                _morphFrameHandler = null;
            }
        }

        private void ConfigureCollapsedHandleForMorph(
            RectInt32 collapsedBounds,
            RectInt32 expandedBounds)
        {
            CollapsedHandlePill.Width = ToEffectivePixels(collapsedBounds.Width);
            CollapsedHandlePill.Height = ToEffectivePixels(collapsedBounds.Height);
            CollapsedHandlePill.HorizontalAlignment = HorizontalAlignment.Left;
            CollapsedHandlePill.VerticalAlignment = VerticalAlignment.Top;
            CollapsedHandlePill.Margin = new Thickness(
                ToEffectiveOffset(collapsedBounds.X - expandedBounds.X),
                ToEffectiveOffset(collapsedBounds.Y - expandedBounds.Y),
                0,
                0);
        }

        private RectInt32 GetExpandedBounds()
        {
            return CalculateExpandedWindowBounds(_settings.IndicatorSide, _settings.IndicatorOffset);
        }

        private RectInt32 CalculateExpandedWindowBounds(string side, double offset) =>
            GetTargetDisplay().GetPanelBounds(side, offset, _expandedWidth, _expandedHeight);

        private RectInt32 CalculateCollapsedWindowBounds(string side, double offset) =>
            GetTargetDisplay().GetHandleBounds(side, offset);

        private static int GetCollapsedVisibleLength()
        {
            return DefaultCollapsedHandleLength;
        }

        private static int GetCollapsedVisibleThickness()
        {
            return DefaultCollapsedHandleThickness;
        }

        private static int GetCollapsedPillLength()
        {
            return GetCollapsedVisibleLength();
        }

        private int GetCollapsedPillThickness()
        {
            return GetCollapsedVisibleThickness();
        }

        private Windows.UI.Color GetExpandedSurfaceColor()
        {
            return _isDarkTheme
                ? ColorHelper.FromArgb(255, 36, 36, 36)
                : ColorHelper.FromArgb(255, 247, 247, 247);
        }

        private Windows.UI.Color GetCollapsedHandleColor()
        {
            return _isDarkTheme
                ? ColorHelper.FromArgb(255, 44, 44, 46)
                : ColorHelper.FromArgb(255, 247, 248, 250);
        }

        private Windows.UI.Color GetCollapsedHandleGlyphColor()
        {
            return _isDarkTheme
                ? ColorHelper.FromArgb(255, 242, 242, 243)
                : ColorHelper.FromArgb(255, 74, 85, 99);
        }

        private void ApplyHandleVisualSettings()
        {
            _expandedWidth = _settings.PanelWidth;
            _expandedHeight = _settings.PanelHeight;

            CollapsedHandlePill.Width = _settings.IndicatorSide == "Top"
                ? GetCollapsedPillLength()
                : GetCollapsedPillThickness();
            CollapsedHandlePill.Height = _settings.IndicatorSide == "Top"
                ? GetCollapsedPillThickness()
                : GetCollapsedPillLength();
            CollapsedHandlePill.Opacity = DefaultCollapsedHandleOpacity;
            CollapsedHandlePill.HorizontalAlignment = HorizontalAlignment.Center;
            CollapsedHandlePill.VerticalAlignment = VerticalAlignment.Center;
            CollapsedHandlePill.Margin = new Thickness(0);
            CollapsedHandleIcon.Glyph = _settings.IndicatorSide switch
            {
                "Left" => "\uE76C",
                "Top" => "\uE70D",
                _ => "\uE76B"
            };
            var side = _settings.IndicatorSide;
            var top = side == "Top";
            MinimizeTrayIcon.Glyph = side switch
            {
                "Left" => "\uE76B",
                "Top" => "\uE70E",
                _ => "\uE76C"
            };
            MinimizeTrayButton.Width = top ? 44 : 32;
            MinimizeTrayButton.Height = top ? 32 : 44;
            MinimizeTrayButton.HorizontalAlignment = side switch
            {
                "Left" => HorizontalAlignment.Left,
                "Top" => HorizontalAlignment.Center,
                _ => HorizontalAlignment.Right
            };
            MinimizeTrayButton.VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Center;
            MinimizeTrayButton.Margin = new Thickness(9);
            TrayContentRoot.Margin = new Thickness(12, top ? 44 : 10, 12, 14);
        }

        private void UpdateMinimizeTrayPosition(RectInt32 panel)
        {
            var display = GetTargetDisplay();
            var side = _settings.IndicatorSide;
            var handle = display.GetHandleBounds(side, _settings.IndicatorOffset);
            var dipPerPixel = 96.0 / display.Dpi;
            MinimizeTrayOffset.X = side == "Top"
                ? (handle.X - panel.X + (handle.Width - panel.Width) / 2.0) * dipPerPixel : 0;
            MinimizeTrayOffset.Y = side != "Top"
                ? (handle.Y - panel.Y + (handle.Height - panel.Height) / 2.0) * dipPerPixel : 0;
        }

        private void UpdateCollapsedMaterialEdge()
        {
            // Keep the same rounded pill, with its painted edge inside the integer window region.
            var pixel = ToEffectiveOffset(1);
            CollapsedHandleFill.Margin = new Thickness(pixel);
            if (CollapsedHandlePill.ActualWidth <= 4 * pixel || CollapsedHandlePill.ActualHeight <= 4 * pixel)
            {
                return;
            }

            var width = CollapsedHandlePill.ActualWidth;
            var height = CollapsedHandlePill.ActualHeight;
            var radius = Math.Min(CollapsedHandleCornerRadius, (Math.Min(width, height) / 2) - pixel);
            var edge = new PathGeometry { FillRule = FillRule.EvenOdd };
            edge.Figures.Add(CreatePillOutline(pixel, width - pixel, height - pixel, radius));
            edge.Figures.Add(CreatePillOutline(2 * pixel, width - 2 * pixel, height - 2 * pixel, radius - pixel));
            CollapsedHandleEdge.Data = edge;
            if (_surfaceState == SurfaceState.Collapsed)
            {
                var clientWidth = ToEffectiveOffset(_appWindow.Size.Width);
                var clientHeight = ToEffectiveOffset(_appWindow.Size.Height);
                var inset = 2 * pixel;
                var left = Math.Max(0, (clientWidth - width) / 2) + inset;
                var top = Math.Max(0, (clientHeight - height) / 2) + inset;
                // Give the native material the same centered bounds and radius as the inner rim.
                TrayBackdrop.Margin = new Thickness(left, top, left, top);
                TrayBackdrop.CornerRadius = new CornerRadius(radius - pixel);
                _materialInnerOutline.Path = new CompositionPath(CanvasGeometry.CreateRoundedRectangle(
                    null, (float)left, (float)top,
                    (float)(width - 2 * inset), (float)(height - 2 * inset),
                    (float)(radius - pixel), (float)(radius - pixel)));
            }
        }

        internal static PathFigure CreatePillOutline(double inset, double right, double bottom, double radius)
        {
            var figure = new PathFigure
            {
                StartPoint = new Windows.Foundation.Point(inset + radius, inset),
                IsClosed = true
            };
            void AddCorner(double lineX, double lineY, double arcX, double arcY)
            {
                figure.Segments.Add(new LineSegment { Point = new Windows.Foundation.Point(lineX, lineY) });
                figure.Segments.Add(new ArcSegment
                {
                    Point = new Windows.Foundation.Point(arcX, arcY),
                    Size = new Windows.Foundation.Size(radius, radius),
                    SweepDirection = SweepDirection.Clockwise
                });
            }
            AddCorner(right - radius, inset, right, inset + radius);
            AddCorner(right, bottom - radius, right - radius, bottom);
            AddCorner(inset + radius, bottom, inset, bottom - radius);
            AddCorner(inset, inset + radius, inset + radius, inset);
            return figure;
        }

        private void ApplyCollapsedStateImmediately()
        {
            CancelActiveMorphAnimation();
            CancelBoundsAnimation();
            _hasMorphEntryRegion = false;
            if (_isExternalDragActive)
            {
                _isExternalDragActive = false;
                ExternalDragEnded?.Invoke(this, EventArgs.Empty);
            }
            _surfaceState = SurfaceState.Collapsed;
            _isExpanded = false;
            ApplyHandleVisualSettings();
            ResetExpandedContentVisualState();

            SurfaceRoot.Background = new SolidColorBrush(Colors.Transparent);
            SurfaceRoot.Opacity = 1;
            TraySurface.Opacity = 0;
            TraySurface.Visibility = Visibility.Collapsed;
            _trayContentVisual.Opacity = 1;
            DockPreviewOverlay.Opacity = 0;
            DropStateTint.Opacity = 0;
            CollapsedHandleRoot.Visibility = Visibility.Visible;
            CollapsedHandleRoot.Opacity = 1;
            CollapsedHandlePill.Visibility = Visibility.Visible;
            CollapsedHandlePill.Opacity = DefaultCollapsedHandleOpacity;

            MoveSurfaceBounds(CalculateCollapsedWindowBounds(
                _settings.IndicatorSide,
                _settings.IndicatorOffset));
            ApplyCollapsedWindowRegion();
            UpdateCollapsedMaterialEdge();
            UpdateTrayMaterialVisibility();
            ShowNormalState();
            DisplayPlacementChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ApplyExpandedStateImmediately(bool applyBounds = true)
        {
            CancelActiveMorphAnimation();
            _surfaceState = _isSearchActive ? SurfaceState.SearchActive : SurfaceState.Expanded;
            _isExpanded = true;
            ResizeGrips.Visibility = Visibility.Visible;
            MinimizeTrayButton.IsHitTestVisible = true;
            var panel = GetExpandedBounds();
            UpdateMinimizeTrayPosition(panel);
            if (applyBounds)
            {
                MoveSurfaceBounds(panel);
            }
            ClearMorphEntryRegion();
            ResetExpandedContentVisualState();
            SurfaceRoot.Background = new SolidColorBrush(Colors.Transparent);
            SurfaceRoot.Opacity = 1;
            TraySurface.Visibility = Visibility.Visible;
            TraySurface.Opacity = 1;
            // Match the arranged surface. Native size changes can coalesce before
            // XAML lays out, so reading the HWND here can leave an oversized clip.
            var arrangedWidth = (float)TraySurface.ActualWidth;
            var arrangedHeight = (float)TraySurface.ActualHeight;
            UpdateTrayOutline(new Vector4(0, 0,
                arrangedWidth > 0 ? arrangedWidth : ToEffectiveOffset(_appWindow.Size.Width),
                arrangedHeight > 0 ? arrangedHeight : ToEffectiveOffset(_appWindow.Size.Height)),
                ExpandedCornerExtent);
            UpdateTrayMaterialVisibility();
            _trayContentVisual.Opacity = 1;
            DockPreviewOverlay.Opacity = 0;
            CollapsedHandleRoot.Visibility = Visibility.Collapsed;
            CollapsedHandlePill.Opacity = 0;
            UpdateItemsView();
            DisplayPlacementChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ResetExpandedContentVisualState()
        {
            _trayContentVisual.Opacity = 1;
            MinimizeTrayButton.Opacity = 1;
            _collapsedHandleVisual.Opacity = 1;
            SurfaceRoot.Opacity = 1;
        }

        private void OnSettingsChanged(object? sender, AppSettings settings)
        {
            var placementChanged = _settings.DisplayStrategy != settings.DisplayStrategy ||
                _settings.DockedDisplayId != settings.DockedDisplayId ||
                (_settings.ShowTrayOnAllDisplays && !settings.ShowTrayOnAllDisplays);
            _settings = settings.Clone();
            ConfigureTrayMaterial();

            RegisterConfiguredHotkeys();
            if (_isUserResizing || _isApplyingResizeSettings)
            {
                return;
            }

            if (placementChanged)
            {
                SelectPreferredDisplay();
            }

            ApplyDockEdge(
                _settings.DockEdge,
                _settings.IndicatorOffset,
                save: false,
                applyBounds: false);

            if (_surfaceState == SurfaceState.Collapsed)
            {
                ApplyCollapsedStateImmediately();
            }
            else if (_surfaceState is SurfaceState.Expanded or SurfaceState.SearchActive)
            {
                ApplyExpandedStateImmediately();
            }
        }

        private static int Lerp(int from, int to, double progress)
        {
            return (int)Math.Round(from + ((to - from) * progress));
        }

        private void ConfigurePresenter()
        {
            if (_appWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.SetBorderAndTitleBar(false, false);
                presenter.IsMaximizable = false;
                presenter.IsMinimizable = false;
                presenter.IsResizable = false;
            }
        }

        internal static void ApplyBorderlessChrome(nint windowHandle)
        {
            ApplyBorderlessFrameStyle(windowHandle);
            // The compositor owns the visible contour. Suppress the second border
            // and corner shape that DWM can otherwise paint behind transparent pixels.
            var nonClientRenderingPolicy = DwmncrpDisabled;
            DwmSetWindowAttribute(
                windowHandle,
                DwmwaNcRenderingPolicy,
                ref nonClientRenderingPolicy,
                Marshal.SizeOf<int>());
            var cornerPreference = DwmwcpDoNotRound;
            DwmSetWindowAttribute(
                windowHandle,
                DwmwaWindowCornerPreference,
                ref cornerPreference,
                Marshal.SizeOf<int>());
            var borderColor = DwmColorNone;
            DwmSetWindowAttribute(
                windowHandle,
                DwmwaBorderColor,
                ref borderColor,
                Marshal.SizeOf<int>());
            EnableTransparentClientArea(windowHandle);
        }

        internal static void MakePassiveToolWindow(nint windowHandle)
        {
            var style = GetWindowLong(windowHandle, GwlExStyle);
            SetWindowLong(windowHandle, GwlExStyle, (style | WsExToolWindow | WsExNoActivate) & ~WsExAppWindow);
        }

        private void ApplyCollapsedWindowRegion() =>
            ApplyCollapsedWindowRegion(_windowHandle, _appWindow.Size, 2 * ToPhysicalPixels(CollapsedHandleCornerRadius));

        internal static bool ApplyCollapsedWindowRegion(nint windowHandle, SizeInt32 size, int cornerDiameter,
            PointInt32 origin = default)
        {
            var width = Math.Max(1, size.Width);
            var height = Math.Max(1, size.Height);
            // The HWND region only handles input. Keep it just beyond the antialiased fill.
            const int pixelPadding = 1;
            var region = CreateRoundRectRgn(
                origin.X - pixelPadding,
                origin.Y - pixelPadding,
                origin.X + width + pixelPadding,
                origin.Y + height + pixelPadding,
                cornerDiameter,
                cornerDiameter);
            if (region == 0)
            {
                return false;
            }

            if (SetWindowRgn(windowHandle, region, true) != 0)
            {
                return true;
            }
            DeleteObject(region);
            return false;
        }

        private static void ApplyBorderlessFrameStyle(nint windowHandle)
        {
            var style = GetWindowLong(windowHandle, GwlStyle);
            var updatedStyle = style & ~(WsThickFrame | WsCaption);
            var extendedStyle = GetWindowLong(windowHandle, GwlExStyle);
            var updatedExtendedStyle = extendedStyle & ~WsExWindowEdge;
            if (updatedStyle == style && updatedExtendedStyle == extendedStyle)
            {
                return;
            }

            if (updatedStyle != style)
            {
                SetWindowLong(windowHandle, GwlStyle, updatedStyle);
            }

            if (updatedExtendedStyle != extendedStyle)
            {
                SetWindowLong(windowHandle, GwlExStyle, updatedExtendedStyle);
            }
            SetWindowPos(
                windowHandle,
                0,
                0,
                0,
                0,
                0,
                SwpNoMove | SwpNoSize | SwpNoActivate | SwpFrameChanged);
        }

        internal static void EnableTransparentClientArea(nint windowHandle)
        {
            // Extend DWM alpha composition across the entire client area.
            // The off-window blur region keeps the HWND itself free of material.
            var margins = new FrameMargins { Left = -1, Right = -1, Top = -1, Bottom = -1 };
            DwmExtendFrameIntoClientArea(windowHandle, ref margins);
            var region = CreateRectRgn(-2, -2, -1, -1);
            if (region == 0)
            {
                return;
            }

            try
            {
                var settings = new DwmBlurBehind
                {
                    Flags = DwmBbEnable | DwmBbBlurRegion,
                    Enable = 1,
                    BlurRegion = region
                };
                DwmEnableBlurBehindWindow(windowHandle, ref settings);
            }
            finally
            {
                DeleteObject(region);
            }
        }

        private void MoveSurfaceBounds(RectInt32 bounds)
        {
            var dpi = GetDpiForWindow(_windowHandle);
            MoveTransparentWindow(_windowHandle, _appWindow, bounds);
            if (GetDpiForWindow(_windowHandle) != dpi && GetWindowRect(_windowHandle, out var actual) &&
                (actual.Left != bounds.X || actual.Top != bounds.Y ||
                 actual.Right - actual.Left != bounds.Width || actual.Bottom - actual.Top != bounds.Height))
            {
                // WinUI can apply the DPI-change suggestion during the move even
                // though the requested bounds are already in destination pixels.
                MoveTransparentWindow(_windowHandle, _appWindow, bounds);
            }
        }

        internal static void MoveTransparentWindow(nint windowHandle, AppWindow appWindow, RectInt32 bounds)
        {
            // A transparent HWND must not reuse an opaque backing rectangle
            // from its previous position or size.
            if (!SetWindowPos(windowHandle, 0, bounds.X, bounds.Y, bounds.Width, bounds.Height,
                SwpNoZOrder | SwpNoActivate | SwpNoCopyBits))
            {
                appWindow.MoveAndResize(bounds);
            }
        }

        private void SetAlwaysOnTop()
        {
            SetWindowPos(
                _windowHandle,
                HwndTopmost,
                0,
                0,
                0,
                0,
                SwpNoMove | SwpNoSize | SwpNoActivate | SwpShowWindow);
        }

        private void HideFromTaskbar()
        {
            var extendedStyle = GetWindowLong(_windowHandle, GwlExStyle);
            extendedStyle &= ~WsExAppWindow;
            extendedStyle |= WsExToolWindow;
            SetWindowLong(_windowHandle, GwlExStyle, extendedStyle);
        }

        private void OnTrayFlyoutOpened(object sender, object e)
        {
            if (_isExpanded && _surfaceState == SurfaceState.Expanded)
            {
                _surfaceState = SurfaceState.NativeFlyoutOpen;
            }

            TrayFlyoutOpened?.Invoke(this, EventArgs.Empty);
        }

        private void OnTrayFlyoutClosed(object sender, object e)
        {
            if (_surfaceState == SurfaceState.NativeFlyoutOpen)
            {
                _surfaceState = SurfaceState.Expanded;
            }

            TrayFlyoutClosed?.Invoke(this, EventArgs.Empty);
        }

        private void OnPositionHandlePointerPressed(object sender, PointerRoutedEventArgs e)
        {
            var pointer = e.GetCurrentPoint(TopDockHandle);
            var mouse = e.Pointer.PointerDeviceType == PointerDeviceType.Mouse;
            if (!_isExpanded || IsMorphing || _isDockDragging || _isUserResizing || _isInternalReorderInProgress ||
                _isExternalDragActive || _isDraggingItemsOut || (mouse && !pointer.Properties.IsLeftButtonPressed) ||
                !GetDockDragPoint(e, out var start) || (!TopDockHandle.CapturePointer(e.Pointer) && !mouse))
            {
                return;
            }

            _isDockDragging = true;
            _dockDragPointerId = e.Pointer.PointerId;
            _dockDragStartPointer = new NativePoint { X = start.X, Y = start.Y };
            _lastDockDragPoint = null;
            _dockDragStartSide = _settings.IndicatorSide;
            _dockDragStartOffset = _settings.IndicatorOffset;
            _dockDragStartDisplayId = GetTargetDisplay().Id;
            _dockDragStartDpi = Math.Max(1, GetDpiForWindow(_windowHandle));
            _dockDragGrabOffsetInWindow = new NativePoint
            {
                X = start.X - _appWindow.Position.X,
                Y = start.Y - _appWindow.Position.Y
            };
            CancelBoundsAnimation();
            _surfaceState = SurfaceState.DockDragging;
            DockDragStarted?.Invoke(this, EventArgs.Empty);
            if (mouse)
            {
                _dockDragMouseButton = GetSystemMetrics(23) != 0 ? 2 : 1; // SM_SWAPBUTTON
                _dockDragMouseTimer.Start();
            }
            e.Handled = true;
        }

        private bool GetDockDragPoint(PointerRoutedEventArgs e, out PointInt32 point)
        {
            if (e.Pointer.PointerDeviceType == PointerDeviceType.Mouse)
            {
                var found = GetCursorPos(out var cursor);
                point = new PointInt32(cursor.X, cursor.Y);
                return found;
            }

            var local = e.GetCurrentPoint(SurfaceRoot).Position;
            var scale = GetDpiForWindow(_windowHandle) / 96.0;
            point = new PointInt32(_appWindow.Position.X + (int)Math.Round(local.X * scale),
                _appWindow.Position.Y + (int)Math.Round(local.Y * scale));
            return true;
        }

        private void OnDockDragMouseTick(object? sender, object e)
        {
            if (_dockDragPointerId is null)
            {
                return;
            }

            var found = GetCursorPos(out var cursor);
            var point = new PointInt32(cursor.X, cursor.Y);
            if (GetAsyncKeyState(_dockDragMouseButton) >= 0)
            {
                EndDockDragInput(found ? point : _lastDockDragPoint);
            }
            else if (found)
            {
                MoveDockDrag(point);
            }
        }

        private void OnPositionHandlePointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (_dockDragPointerId == e.Pointer.PointerId && GetDockDragPoint(e, out var point))
            {
                MoveDockDrag(point);
                e.Handled = true;
            }
        }

        private bool HasDockDragMovement(PointInt32 point) =>
            _lastDockDragPoint.HasValue || Math.Max(Math.Abs(point.X - _dockDragStartPointer.X),
                Math.Abs(point.Y - _dockDragStartPointer.Y)) >= GetDockStartDisplay().ToPixels(4);

        private void MoveDockDrag(PointInt32 point)
        {
            if (_lastDockDragPoint == point || !HasDockDragMovement(point))
            {
                return;
            }
            _lastDockDragPoint = point;
            var display = _displayLayout.Nearest(point);
            var anchored = CalculatePointerAnchoredDockDragBounds(point, display);
            var (side, distance) = GetDragDockTarget(point, display, anchored);
            var offset = display.OffsetAt(side, anchored);
            var docked = display.GetPanelBounds(side, offset, _expandedWidth, _expandedHeight);
            var proximity = 1 - Math.Clamp(distance / (double)display.ToPixels(DockTargetThreshold), 0, 1);
            // Keep the pointer anchored while previewing the edge. Release performs the exact snap.
            var strength = 0.6 * proximity * proximity * proximity;
            MoveSurfaceBounds(BlendBounds(anchored, docked, strength));
            ShowDockPreview(side);
        }

        private (string Side, int Distance) GetDragDockTarget(PointInt32 point, TrayDisplay display, RectInt32 panel)
        {
            var (edge, distance) = display.NearestDockEdge(point, DockTargetThreshold);
            if (edge is not null)
            {
                return (edge, distance);
            }

            // The grip can be well inside the panel even when its edge has reached the screen edge.
            var work = display.WorkArea;
            var left = Math.Max(0, panel.X - work.X);
            var right = Math.Max(0, work.X + work.Width - panel.X - panel.Width);
            var top = Math.Max(0, panel.Y - work.Y);
            var nearest = Math.Min(top, Math.Min(left, right));
            var side = _dockDragStartSide switch
            {
                "Left" when left == nearest => "Left",
                "Right" when right == nearest => "Right",
                "Top" when top == nearest => "Top",
                _ => nearest == left ? "Left" : nearest == right ? "Right" : "Top"
            };
            return (side, nearest);
        }

        private void OnPositionHandlePointerReleased(object sender, PointerRoutedEventArgs e)
        {
            if (_dockDragPointerId == e.Pointer.PointerId)
            {
                EndDockDragInput(GetDockDragPoint(e, out var position) ? position : _lastDockDragPoint);
                e.Handled = true;
            }
        }

        private void EndDockDragInput(PointInt32? position)
        {
            ClearDockDragInput();
            HideDockPreview();
            FinishDockDragAt(position);
        }

        private void ClearDockDragInput()
        {
            _dockDragPointerId = null;
            _dockDragMouseTimer.Stop();
            TopDockHandle.ReleasePointerCaptures();
        }

        private void FinishDockDragAt(PointInt32? position)
        {
            if (position is { } point && HasDockDragMovement(point))
            {
                var display = _displayLayout.Nearest(point);
                var anchored = CalculatePointerAnchoredDockDragBounds(point, display);
                var (side, _) = GetDragDockTarget(point, display, anchored);
                FinishDockDrag(display, side, display.OffsetAt(side, anchored), save: true);
                return;
            }
            if (_lastDockDragPoint.HasValue)
            {
                FinishDockDrag(GetDockStartDisplay(), _dockDragStartSide, _dockDragStartOffset, save: false);
            }
            else
            {
                CancelDockDrag(restoreOriginalDock: false);
            }
        }

        private void OnPositionHandlePointerCanceled(object sender, PointerRoutedEventArgs e)
        {
            if (_dockDragPointerId == e.Pointer.PointerId)
            {
                EndDockDragInput(null);
                e.Handled = true;
            }
        }

        private void OnPositionHandlePointerCaptureLost(object sender, PointerRoutedEventArgs e)
        {
            // A native move or DPI change can interrupt XAML capture. For a mouse
            // drag the timer still monitors the cursor and the physical release.
            if (e.Pointer.PointerDeviceType != PointerDeviceType.Mouse)
            {
                OnPositionHandlePointerCanceled(sender, e);
            }
        }

        private TrayDisplay GetDockStartDisplay() => _displayLayout.Find(_dockDragStartDisplayId) ?? GetTargetDisplay();

        private RectInt32 CalculatePointerAnchoredDockDragBounds(PointInt32 cursor, TrayDisplay display)
        {
            var panel = display.GetPanelBounds(_dockDragStartSide, 0, _expandedWidth, _expandedHeight);
            var work = display.WorkArea;
            var scale = display.Dpi / (double)_dockDragStartDpi;
            var x = cursor.X - (int)Math.Round(_dockDragGrabOffsetInWindow.X * scale);
            var y = cursor.Y - (int)Math.Round(_dockDragGrabOffsetInWindow.Y * scale);
            var visible = Math.Min(display.ToPixels(32), Math.Min(work.Width, work.Height));
            x = Math.Clamp(x, work.X - panel.Width + Math.Min(panel.Width, visible), work.X + work.Width - visible);
            y = Math.Clamp(y, work.Y, work.Y + work.Height - visible);
            return new RectInt32(x, y, panel.Width, panel.Height);
        }

        private double GetOffsetForDockTarget(string side, RectInt32 bounds) => GetTargetDisplay().OffsetAt(side, bounds);

        private static RectInt32 BlendBounds(RectInt32 from, RectInt32 to, double progress)
        {
            return new RectInt32(
                Lerp(from.X, to.X, progress),
                Lerp(from.Y, to.Y, progress),
                Lerp(from.Width, to.Width, progress),
                Lerp(from.Height, to.Height, progress));
        }

        private void AnimateWindowBounds(RectInt32 target, int durationMilliseconds, Action? completed = null)
        {
            CancelBoundsAnimation();
            if (!_uiSettings.AnimationsEnabled)
            {
                MoveSurfaceBounds(target);
                completed?.Invoke();
                return;
            }

            var version = ++_boundsAnimationVersion;
            var start = new RectInt32(
                _appWindow.Position.X,
                _appWindow.Position.Y,
                _appWindow.Size.Width,
                _appWindow.Size.Height);
            var startedAt = DateTimeOffset.UtcNow;
            EventHandler<object>? handler = null;
            handler = (_, _) =>
            {
                if (version != _boundsAnimationVersion)
                {
                    return;
                }

                var elapsed = (DateTimeOffset.UtcNow - startedAt).TotalMilliseconds;
                var progress = Math.Clamp(elapsed / Math.Max(1, durationMilliseconds), 0, 1);
                var eased = 1 - Math.Pow(1 - progress, 3);
                MoveSurfaceBounds(new RectInt32(
                    Lerp(start.X, target.X, eased),
                    Lerp(start.Y, target.Y, eased),
                    Lerp(start.Width, target.Width, eased),
                    Lerp(start.Height, target.Height, eased)));

                if (progress < 1)
                {
                    return;
                }

                CompositionTarget.Rendering -= handler;
                if (ReferenceEquals(_boundsAnimationHandler, handler))
                {
                    _boundsAnimationHandler = null;
                }

                MoveSurfaceBounds(target);
                completed?.Invoke();
            };
            _boundsAnimationHandler = handler;
            CompositionTarget.Rendering += handler;
        }

        private void CancelBoundsAnimation()
        {
            _boundsAnimationVersion++;
            if (_boundsAnimationHandler is not null)
            {
                CompositionTarget.Rendering -= _boundsAnimationHandler;
                _boundsAnimationHandler = null;
            }
        }

        private void FinishDockDrag(TrayDisplay display, string side, double offset, bool save)
        {
            var target = display.GetPanelBounds(side, offset, _expandedWidth, _expandedHeight);
            AnimateWindowBounds(target, DockSnapDurationMs, () =>
            {
                _isDockDragging = false;
                _targetDisplayId = display.Id;
                ApplyDockEdge(side, offset, save: false, applyBounds: false);
                ApplyExpandedStateImmediately(applyBounds: false);
                if (save)
                {
                    _settings.DockedDisplayId = display.Id;
                    _settingsService.Save(_settings);
                }

                DockDragEnded?.Invoke(this, EventArgs.Empty);
            });
        }

        private void ApplyDockEdge(string side, double offset, bool save, bool applyBounds)
        {
            side = side is "Left" or "Right" or "Top" ? side : "Right";
            var updated = _settings.Clone();
            updated.IndicatorSide = side;
            updated.DockEdge = side;
            updated.IndicatorOffset = Math.Clamp(offset, 0, 1);
            _settings = updated;
            ApplyHandleVisualSettings();
            if (applyBounds)
            {
                _appWindow.MoveAndResize(_isExpanded
                    ? CalculateExpandedWindowBounds(side, updated.IndicatorOffset)
                    : CalculateCollapsedWindowBounds(side, updated.IndicatorOffset));
            }

            if (save)
            {
                _settingsService.Save(updated);
            }
        }

        private void CancelDockDrag(bool restoreOriginalDock)
        {
            if (!_isDockDragging)
            {
                return;
            }

            _isDockDragging = false;
            ClearDockDragInput();
            HideDockPreview();
            CancelBoundsAnimation();
            if (restoreOriginalDock)
            {
                _targetDisplayId = GetDockStartDisplay().Id;
                ApplyDockEdge(
                    _dockDragStartSide,
                    _dockDragStartOffset,
                    save: false,
                    applyBounds: true);
            }

            if (_isExpanded)
            {
                ApplyExpandedStateImmediately(applyBounds: false);
            }
            DockDragEnded?.Invoke(this, EventArgs.Empty);
        }

        private void ShowDockPreview(string side)
        {
            var top = side == "Top";
            DockPreviewOverlay.Width = top ? 48 : 3;
            DockPreviewOverlay.Height = top ? 3 : 48;
            DockPreviewOverlay.VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Center;
            DockPreviewOverlay.HorizontalAlignment = side switch
            {
                "Left" => HorizontalAlignment.Left,
                "Right" => HorizontalAlignment.Right,
                _ => HorizontalAlignment.Center
            };
            DockPreviewOverlay.Opacity = 0.65;
        }

        private void HideDockPreview()
        {
            DockPreviewOverlay.Opacity = 0;
        }

        private void OnExternalDragEnter(object sender, DragEventArgs e)
        {
            if (_isDraggingItemsOut || _isInternalReorderInProgress || _isDockDragging)
            {
                e.AcceptedOperation = DataPackageOperation.None;
                e.Handled = true;
                return;
            }

            if (!HasStorageItems(e))
            {
                e.AcceptedOperation = DataPackageOperation.None;
                return;
            }

            e.AcceptedOperation = DataPackageOperation.Copy;
            BeginExternalFileDrag();
            Expand();
            ShowDragOverState();
        }

        private void BeginExternalFileDrag()
        {
            _dragLeaveTimer.Stop();
            _dropConfirmationTimer.Stop();
            if (!_isExternalDragActive)
            {
                _isExternalDragActive = true;
                if (_isExpanded && !IsMorphing)
                {
                    _surfaceState = SurfaceState.ExternalDragOver;
                }
                ExternalDragStarted?.Invoke(this, EventArgs.Empty);
            }
        }

        private void OnExternalDragOver(object sender, DragEventArgs e)
        {
            if (_isDraggingItemsOut || _isInternalReorderInProgress || _isDockDragging)
            {
                e.AcceptedOperation = DataPackageOperation.None;
                e.Handled = true;
                return;
            }

            if (!HasStorageItems(e))
            {
                e.AcceptedOperation = DataPackageOperation.None;
                return;
            }

            e.AcceptedOperation = DataPackageOperation.Copy;
            _dragLeaveTimer.Stop();
            ShowDragOverState();
        }

        private void OnExternalDragLeave(object sender, DragEventArgs e)
        {
            if (_isDraggingItemsOut || _isInternalReorderInProgress || _isDockDragging)
            {
                e.Handled = true;
                return;
            }

            _dragLeaveTimer.Stop();
            _dragLeaveTimer.Start();
        }

        private async void OnExternalDrop(object sender, DragEventArgs e)
        {
            if (_isDraggingItemsOut || _isInternalReorderInProgress || _isDockDragging)
            {
                e.AcceptedOperation = DataPackageOperation.None;
                e.Handled = true;
                return;
            }

            _dragLeaveTimer.Stop();

            if (HasStorageItems(e))
            {
                e.AcceptedOperation = DataPackageOperation.Copy;
                await AddDroppedItemsAsync(e);
            }
            else
            {
                e.AcceptedOperation = DataPackageOperation.None;
                ShowNormalState();
            }

            EndExternalDrag();
        }

        private async Task AddDroppedItemsAsync(DragEventArgs e)
        {
            try
            {
                var storageItems = await e.DataView.GetStorageItemsAsync();
                var addedCount = await AddStorageItemsToTrayAsync(storageItems);

                if (addedCount > 0)
                {
                    ShowDropReceivedState();
                }
                else
                {
                    ShowNormalState();
                }
            }
            catch
            {
                ShowNormalState();
                ShowUserMessage("无法暂存这些项目", InfoBarSeverity.Error);
            }
        }

        private async Task<int> AddStorageItemsToTrayAsync(IEnumerable<IStorageItem> storageItems)
        {
            var addedCount = 0;
            foreach (var storageItem in storageItems)
            {
                var sourcePath = storageItem.Path;
                if (string.IsNullOrWhiteSpace(sourcePath) ||
                    _trayItems.Any(item => string.Equals(
                        item.SourcePath,
                        sourcePath,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                var isFolder = storageItem is StorageFolder;
                var trayItem = new TrayItem
                {
                    DisplayName = storageItem.Name,
                    SourcePath = sourcePath,
                    IsFolder = isFolder,
                    ItemTypeText = GetTypeGroupDisplayName(GetFileCategory(sourcePath, isFolder)),
                    IconGlyph = isFolder ? "\uE8B7" : GetFileGlyph(sourcePath),
                    AddedAt = DateTimeOffset.Now,
                    CustomOrderIndex = _trayItems.Count,
                    IsMissing = false
                };
                trayItem.PropertyChanged += OnTrayItemPropertyChanged;
                _trayItems.Add(trayItem);
                _ = LoadThumbnailAsync(trayItem);
                addedCount++;
            }

            if (addedCount > 0)
            {
                UpdateItemsView();
                await SaveTrayItemsAsync();
            }

            return addedCount;
        }

        private static string GetFileGlyph(string path)
        {
            return GetFileCategory(path, isFolder: false) switch
            {
                "Image" => "\uEB9F",
                "Audio" => "\uEC4F",
                "Video" => "\uE714",
                "Archive" => "\uF012",
                "DiskImage" => "\uE958",
                "Application" or "MobileApp" => "\uE8FC",
                "Code" => "\uE943",
                "Database" => "\uE74C",
                "Font" => "\uE8D2",
                _ => "\uE8A5"
            };
        }

        private static bool HasStorageItems(DragEventArgs e)
        {
            return e.DataView.Contains(StandardDataFormats.StorageItems);
        }

        private void CompleteExternalDrag()
        {
            _dragLeaveTimer.Stop();
            ShowNormalState();
            EndExternalDrag();
            if (!_isExpanded)
            {
                ApplyCollapsedStateImmediately();
            }
        }

        private void EndExternalDrag()
        {
            if (!_isExternalDragActive)
            {
                return;
            }

            _isExternalDragActive = false;
            if (_isExpanded && _surfaceState is SurfaceState.Expanded or SurfaceState.ExternalDragOver)
            {
                _surfaceState = SurfaceState.Expanded;
            }
            ExternalDragEnded?.Invoke(this, EventArgs.Empty);
        }

        private void ShowNormalState()
        {
            DropStateTint.Opacity = 0;
            StateIconSurface.Opacity = 1;
            if (_isShowingDropHint) ClearStatus();
            UpdateItemsView();
        }

        private void ShowDragOverState()
        {
            DropStateTint.Opacity = 0.04;
            _isShowingDropHint = true;
            SetStatus(LocalizationService.T("松开放入 TrayDrop"));
            AddFilesButton.Visibility = Visibility.Collapsed;
        }

        private void ShowDropReceivedState()
        {
            DropStateTint.Opacity = 0;
            _isShowingDropHint = false;
            SetStatus(LocalizationService.T("已暂存到 TrayDrop"));
            _dropConfirmationTimer.Stop();
            _dropConfirmationTimer.Start();
        }

        private void UpdateItemsView()
        {
            RefreshVisibleItems();
            var hasItems = _trayItems.Count > 0;
            var hasVisibleItems = _visibleTrayItems.Count > 0;
            var hasSearch = HasSearchQuery();
            var hasFilter = _filterMode != "All";
            AddFilesButton.Visibility = !hasItems && !hasSearch && !hasFilter && !_isShowingDropHint
                ? Visibility.Visible : Visibility.Collapsed;
            var canReorder = _sortMode == "Custom" && !hasFilter && !hasSearch;

            _canUseInternalReorder = canReorder;
            ApplyInternalReorderAvailability(canReorder && _isReorderArmed);
            ToolTipService.SetToolTip(
                TrayItemsList,
                canReorder ? null : LocalizationService.T("筛选或搜索时暂不支持拖拽排序"));

            EmptyStateContainer.Visibility = hasVisibleItems ? Visibility.Collapsed : Visibility.Visible;
            ItemsContainer.Visibility = hasVisibleItems ? Visibility.Visible : Visibility.Collapsed;

            FilterStatusChip.Visibility = hasFilter ? Visibility.Visible : Visibility.Collapsed;
            UpdateSelectionStatus();
            UpdateFilterStatus();

            if (!hasVisibleItems && hasSearch)
            {
                StateTitle.Text = LocalizationService.T("未找到匹配内容");
                StateSubtitle.Text = hasFilter ? LocalizationService.T("当前筛选和搜索没有交集") : LocalizationService.T("换个关键词试试");
                StateLogoImage.Visibility = Visibility.Collapsed;
                StateIcon.Visibility = Visibility.Visible;
                StateIcon.Glyph = "\uE721";
                return;
            }

            if (!hasVisibleItems && hasFilter)
            {
                StateTitle.Text = LocalizationService.T("当前筛选无内容");
                StateSubtitle.Text = LocalizationService.T("清除筛选可查看全部文件");
                StateLogoImage.Visibility = Visibility.Collapsed;
                StateIcon.Visibility = Visibility.Visible;
                StateIcon.Glyph = "\uE71C";
                return;
            }

            if (!hasItems)
            {
                StateTitle.Text = LocalizationService.T("无内容");
                StateSubtitle.Text = LocalizationService.T("将文件拖拽至此处以暂存至 TrayDrop");
                StateLogoImage.Visibility = Visibility.Visible;
                StateIcon.Visibility = Visibility.Collapsed;
            }
        }

        private async void OnTogglePinClicked(object sender, RoutedEventArgs e)
        {
            var item = GetItemFromSender(sender);
            if (item is null)
            {
                return;
            }

            item.IsPinned = !item.IsPinned;
            UpdateItemsView();
            await SaveTrayItemsAsync();
            ShowUserMessage(
                item.IsPinned ? LocalizationService.T("已固定到顶部") : LocalizationService.T("已取消固定"),
                InfoBarSeverity.Success);
        }

        private async void OnPreviewItemClicked(object sender, RoutedEventArgs e)
        {
            var item = GetItemFromSender(sender);
            if (item is not null)
            {
                await ShowPreviewAsync(item);
            }
        }

        private void OnCopyPathClicked(object sender, RoutedEventArgs e)
        {
            var item = GetItemFromSender(sender);
            if (item is null || string.IsNullOrWhiteSpace(item.SourcePath))
            {
                return;
            }

            try
            {
                var dataPackage = new DataPackage();
                dataPackage.SetText(item.SourcePath);
                Clipboard.SetContent(dataPackage);
                Clipboard.Flush();
            }
            catch
            {
                ShowUserMessage("无法复制路径", InfoBarSeverity.Error);
            }
        }

        private async void OnOpenItemClicked(object sender, RoutedEventArgs e)
        {
            var item = GetItemFromSender(sender);
            if (item is null)
            {
                return;
            }

            if (!SourceExists(item))
            {
                item.IsMissing = true;
                await ShowPreviewAsync(item);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(item.SourcePath) { UseShellExecute = true });
            }
            catch
            {
            await ShowPreviewAsync(item, LocalizationService.T("无法打开此文件"));
            }
        }

        private async void OnOpenLocationClicked(object sender, RoutedEventArgs e)
        {
            var item = GetItemFromSender(sender);
            if (item is null)
            {
                return;
            }

            try
            {
                if (item.IsFolder && Directory.Exists(item.SourcePath))
                {
                    Process.Start(new ProcessStartInfo(item.SourcePath) { UseShellExecute = true });
                    item.IsMissing = false;
                    return;
                }

                if (!item.IsFolder && File.Exists(item.SourcePath))
                {
                    Process.Start(new ProcessStartInfo("explorer.exe")
                    {
                        Arguments = $"/select,\"{item.SourcePath}\"",
                        UseShellExecute = true
                    });
                    item.IsMissing = false;
                    return;
                }

                item.IsMissing = true;
                var existingParent = FindNearestExistingParent(item.SourcePath, item.IsFolder);
                if (existingParent is not null)
                {
                    Process.Start(new ProcessStartInfo(existingParent) { UseShellExecute = true });
            await ShowPreviewAsync(item, LocalizationService.T("源项目不可用，已打开最近的现有文件夹"));
                }
                else
                {
                    await ShowPreviewAsync(item);
                }
            }
            catch
            {
            await ShowPreviewAsync(item, LocalizationService.T("无法打开所在位置"));
            }
        }

        private async void OnTrayItemClicked(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is TrayItem item)
            {
                await ShowPreviewAsync(item);
            }
        }

        private void OnClosePreviewClicked(object sender, RoutedEventArgs e)
        {
            ClosePreview();
        }

        private async Task ShowPreviewAsync(TrayItem item, string? statusOverride = null)
        {
            _previewItemId = item.Id;
            PreviewPanel.Visibility = Visibility.Visible;
            PreviewTitle.Text = item.DisplayName;
            PreviewTypeText.Text = LocalizationService.F("类型：{0}", item.IsFolder ? LocalizationService.T("文件夹") : item.ItemTypeText);
            PreviewPathText.Text = LocalizationService.F("路径：{0}", item.SourcePath);
            PreviewAddedText.Text = LocalizationService.F("加入时间：{0}", LocalizationService.FormatLocalDateTime(item.AddedAt));
            PreviewImage.Source = null;
            PreviewImage.Visibility = Visibility.Collapsed;
            PreviewTextContent.Text = string.Empty;
            PreviewTextContent.Visibility = Visibility.Collapsed;

            item.IsMissing = !SourceExists(item);
            if (item.IsMissing)
            {
            PreviewStatusText.Text = statusOverride ?? LocalizationService.T("源文件已移动或删除");
                return;
            }

            if (!string.IsNullOrWhiteSpace(statusOverride))
            {
                PreviewStatusText.Text = statusOverride;
                return;
            }

            if (item.IsFolder)
            {
            PreviewStatusText.Text = LocalizationService.T("文件夹");
                return;
            }

            var extension = Path.GetExtension(item.SourcePath).ToLowerInvariant();
            if (extension is ".png" or ".jpg" or ".jpeg" or ".bmp" or ".gif" or ".webp")
            {
                try
                {
                    var file = await StorageFile.GetFileFromPathAsync(item.SourcePath);
                    using var stream = await file.OpenReadAsync();
                    var bitmap = new BitmapImage();
                    await bitmap.SetSourceAsync(stream);
                    if (_previewItemId != item.Id)
                    {
                        return;
                    }

                    PreviewImage.Source = bitmap;
                    PreviewImage.Visibility = Visibility.Visible;
            PreviewStatusText.Text = LocalizationService.T("图像预览");
                }
                catch
                {
            PreviewStatusText.Text = LocalizationService.T("无法预览此文件");
                }

                return;
            }

            if (extension is ".txt" or ".md" or ".csv" or ".json" or ".xml" or ".log" or ".cs" or ".xaml")
            {
                try
                {
                    var (content, truncated) = await ReadTextPreviewAsync(item.SourcePath);
                    if (_previewItemId != item.Id)
                    {
                        return;
                    }

            PreviewTextContent.Text = truncated ? content + "\n\n" + LocalizationService.T("…内容已截断") : content;
                    PreviewTextContent.Visibility = Visibility.Visible;
            PreviewStatusText.Text = LocalizationService.T("文本预览");
                }
                catch
                {
            PreviewStatusText.Text = LocalizationService.T("无法预览此文件");
                }

                return;
            }

            PreviewStatusText.Text = LocalizationService.T("暂不支持预览此类型");
        }

        private static async Task<(string Content, bool Truncated)> ReadTextPreviewAsync(string path)
        {
            const int maximumCharacters = 12000;
            await using var stream = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete,
                bufferSize: 4096,
                useAsync: true);
            using var reader = new StreamReader(stream, detectEncodingFromByteOrderMarks: true);
            var buffer = new char[maximumCharacters];
            var count = await reader.ReadBlockAsync(buffer, 0, buffer.Length);
            var trailingCharacter = new char[1];
            var truncated = count == buffer.Length && await reader.ReadAsync(trailingCharacter, 0, 1) > 0;
            return (new string(buffer, 0, count), truncated);
        }

        private void ClosePreview()
        {
            _previewItemId = null;
            PreviewImage.Source = null;
            PreviewImage.Visibility = Visibility.Collapsed;
            PreviewTextContent.Text = string.Empty;
            PreviewTextContent.Visibility = Visibility.Collapsed;
            PreviewPanel.Visibility = Visibility.Collapsed;
        }

        private static bool SourceExists(TrayItem item)
        {
            return item.IsFolder ? Directory.Exists(item.SourcePath) : File.Exists(item.SourcePath);
        }

        private static string? FindNearestExistingParent(string path, bool isFolder)
        {
            try
            {
                var candidate = isFolder ? Directory.GetParent(path)?.FullName : Path.GetDirectoryName(path);
                while (!string.IsNullOrWhiteSpace(candidate))
                {
                    if (Directory.Exists(candidate))
                    {
                        return candidate;
                    }

                    candidate = Directory.GetParent(candidate)?.FullName;
                }
            }
            catch
            {
                // Invalid or unavailable paths simply have no usable parent.
            }

            return null;
        }

        private void OnTrayItemsDragStarting(object sender, DragItemsStartingEventArgs e)
        {
            if (!_isReorderArmed || _isDraggingItemsOut || _sortMode != "Custom" ||
                _filterMode != "All" || HasSearchQuery())
            {
                e.Cancel = true;
                DisarmInternalReorder();
                return;
            }

            _sortMode = "Custom";
            _isInternalReorderInProgress = true;
            _surfaceState = SurfaceState.InternalReordering;
            _dragLeaveTimer.Stop();
            EndExternalDrag();
            ShowNormalState();
            InternalReorderStarted?.Invoke(this, EventArgs.Empty);
        }

        private async void OnTrayItemsDragCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
        {
            CommitVisibleOrderToMaster();
            UpdateItemsView();
            NormalizeCustomOrder();
            _isInternalReorderInProgress = false;
            DisarmInternalReorder();
            _surfaceState = SurfaceState.Expanded;
            ApplyExpandedStateImmediately(applyBounds: false);
            InternalReorderEnded?.Invoke(this, EventArgs.Empty);
            await SaveTrayItemsAsync();
        }

        private async void OnTrayItemDragOutStarting(UIElement sender, DragStartingEventArgs args)
        {
            if (_isInternalReorderInProgress || _isDockDragging ||
                sender is not FrameworkElement { DataContext: TrayItem draggedItem })
            {
                args.Cancel = true;
                return;
            }

            var candidates = draggedItem.IsSelected
                ? VisibleFileRows().Where(item => item.IsSelected).ToList()
                : new List<TrayItem> { draggedItem };
            if (candidates.Count == 0)
            {
                candidates.Add(draggedItem);
            }

            var deferral = args.GetDeferral();
            try
            {
                var storageItems = new List<IStorageItem>();
                foreach (var item in candidates)
                {
                    var storageItem = await TryGetStorageItemAsync(item);
                    if (storageItem is not null)
                    {
                        storageItems.Add(storageItem);
                    }
                }

                if (storageItems.Count == 0)
                {
                    args.Cancel = true;
                    ShowUserMessage("拖出失败，请确认源文件仍然存在", InfoBarSeverity.Warning);
                    return;
                }

                args.Data.SetStorageItems(storageItems);
                args.Data.RequestedOperation = DataPackageOperation.Copy;
                args.AllowedOperations = DataPackageOperation.Copy;
                _isDraggingItemsOut = true;
                _surfaceState = SurfaceState.DraggingItemsOut;
                ItemsDragOutStarted?.Invoke(this, EventArgs.Empty);
                _dragLeaveTimer.Stop();
                EndExternalDrag();
                ShowNormalState();
            }
            catch
            {
                args.Cancel = true;
                ShowUserMessage("拖出失败，请确认源文件仍然存在", InfoBarSeverity.Error);
            }
            finally
            {
                deferral.Complete();
            }
        }

        private void OnTrayItemDragOutCompleted(UIElement sender, DropCompletedEventArgs args)
        {
            var wasDraggingItemsOut = _isDraggingItemsOut;
            _isDraggingItemsOut = false;
            if (_isExpanded)
            {
                _surfaceState = _isSearchActive ? SurfaceState.SearchActive : SurfaceState.Expanded;
            }

            if (wasDraggingItemsOut)
            {
                ItemsDragOutEnded?.Invoke(this, EventArgs.Empty);
            }
        }

        private static async Task<IStorageItem?> TryGetStorageItemAsync(TrayItem item)
        {
            try
            {
                if (item.IsFolder && Directory.Exists(item.SourcePath))
                {
                    var folder = await StorageFolder.GetFolderFromPathAsync(item.SourcePath);
                    item.IsMissing = false;
                    return folder;
                }

                if (!item.IsFolder && File.Exists(item.SourcePath))
                {
                    var file = await StorageFile.GetFileFromPathAsync(item.SourcePath);
                    item.IsMissing = false;
                    return file;
                }
            }
            catch
            {
                // An inaccessible or deleted source is skipped without affecting other drag items.
            }

            item.IsMissing = true;
            return null;
        }

        private async Task LoadThumbnailAsync(TrayItem item)
        {
            item.ThumbnailSource = null;
            var iconBytes = await Task.Run(() => GetSystemFileIconPng(item.SourcePath, item.IsFolder));
            if (iconBytes is { Length: > 0 })
            {
                var icon = new BitmapImage();
                using var iconStream = new MemoryStream(iconBytes);
                await icon.SetSourceAsync(iconStream.AsRandomAccessStream());
                item.ThumbnailSource = icon;
                return;
            }

            if (item.IsFolder || item.IsMissing || GetItemCategory(item) != "Image") return;

            try
            {
                var file = await StorageFile.GetFileFromPathAsync(item.SourcePath);
                using var thumbnail = await file.GetThumbnailAsync(
                    ThumbnailMode.SingleItem,
                    96,
                    ThumbnailOptions.UseCurrentScale);
                if (thumbnail.Size == 0)
                {
                    return;
                }

                var bitmap = new BitmapImage();
                await bitmap.SetSourceAsync(thumbnail);
                item.ThumbnailSource = bitmap;
            }
            catch
            {
                // The stable file-type glyph remains visible when no thumbnail is available.
            }
        }

        private static byte[]? GetSystemFileIconPng(string path, bool isFolder)
        {
            var iconPath = path;
            var attributes = isFolder ? 0x00000010u : 0x00000080u;
            var flags = ShgfiIcon | ShgfiSmallIcon;
            if (!File.Exists(path) && !Directory.Exists(path))
            {
                iconPath = isFolder ? "folder" : Path.GetExtension(path);
                flags |= ShgfiUseFileAttributes;
            }

            var result = SHGetFileInfo(iconPath, attributes, out var fileInfo, (uint)Marshal.SizeOf<ShFileInfo>(), flags);
            if (result == nint.Zero || fileInfo.IconHandle == nint.Zero) return null;

            try
            {
                using var icon = System.Drawing.Icon.FromHandle(fileInfo.IconHandle);
                using var bitmap = icon.ToBitmap();
                using var stream = new MemoryStream();
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
            catch
            {
                return null;
            }
            finally
            {
                DestroyIcon(fileInfo.IconHandle);
            }
        }

        private void OnReorderHandlePointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (!_canUseInternalReorder || _isDraggingItemsOut || _isExternalDragActive ||
                _isDockDragging)
            {
                return;
            }

            _isReorderArmed = true;
            ApplyInternalReorderAvailability(enabled: true);
        }

        private void OnReorderHandlePointerReleased(object sender, PointerRoutedEventArgs e)
        {
            if (!_isInternalReorderInProgress)
            {
                DisarmInternalReorder();
            }
        }

        private void DisarmInternalReorder()
        {
            _isReorderArmed = false;
            ApplyInternalReorderAvailability(enabled: false);
        }

        private void ApplyInternalReorderAvailability(bool enabled)
        {
            TrayItemsList.CanDragItems = enabled;
            TrayItemsList.CanReorderItems = enabled;
            TrayItemsList.ReorderMode = enabled
                ? ListViewReorderMode.Enabled
                : ListViewReorderMode.Disabled;
        }

        private void OnTrayItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TrayItem.IsSelected))
            {
                UpdateSelectionStatus();
            }
        }

        private void UpdateSelectionStatus()
        {
            var selectedCount = _trayItems.Count(item => item.IsSelected);
            var visibleSelectedCount = VisibleFileRows().Count(item => item.IsSelected);
            SelectionStatusText.Text = selectedCount > visibleSelectedCount
                ? LocalizationService.F("已选择 {0} 项，其中 {1} 项当前可见", selectedCount, visibleSelectedCount)
                : LocalizationService.F("已选择 {0} 项", selectedCount);
            SelectionStatusChip.Visibility = selectedCount > 0 ? Visibility.Visible : Visibility.Collapsed;

            var hasFilter = _filterMode != "All";
            StatusChipsPanel.Visibility = selectedCount > 0 || hasFilter
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void OnSelectAllClicked(object sender, RoutedEventArgs e)
        {
            foreach (var item in VisibleFileRows())
            {
                item.IsSelected = true;
            }

            UpdateSelectionStatus();
        }

        private void OnClearSelectionClicked(object sender, RoutedEventArgs e)
        {
            foreach (var item in _trayItems)
            {
                item.IsSelected = false;
            }

            UpdateSelectionStatus();
        }

        private void OnToggleSelectionClicked(object sender, RoutedEventArgs e)
        {
            var item = GetItemFromSender(sender);
            if (item is not null)
            {
                item.IsSelected = !item.IsSelected;
            }
        }

        private TrayItem? GetItemFromSender(object sender)
        {
            if (sender is not FrameworkElement { Tag: string id })
            {
                return null;
            }

            return _trayItems.FirstOrDefault(candidate => candidate.Id == id);
        }

        private void OnCustomOrderClicked(object sender, RoutedEventArgs e)
        {
            _sortMode = "Custom";
            UpdateItemsView();
        }

        private void OnNewestFirstClicked(object sender, RoutedEventArgs e)
        {
            _sortMode = "Newest";
            UpdateItemsView();
        }

        private void OnOldestFirstClicked(object sender, RoutedEventArgs e)
        {
            _sortMode = "Oldest";
            UpdateItemsView();
        }

        private void OnAlphabeticalClicked(object sender, RoutedEventArgs e)
        {
            _sortMode = "Alphabetical";
            UpdateItemsView();
        }

        private void OnGroupByTypeClicked(object sender, RoutedEventArgs e)
        {
            _sortMode = "Type";
            UpdateItemsView();
        }

        private void OnTypeGroupHeaderClicked(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { Tag: string groupKey })
            {
                return;
            }

            if (!_collapsedTypeGroups.Add(groupKey))
            {
                _collapsedTypeGroups.Remove(groupKey);
            }

            UpdateItemsView();
        }

        private void OnFilterClicked(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: string filter })
            {
                _filterMode = filter;
                UpdateFilterStatus();
                UpdateItemsView();
            }
        }

        private void OnClearFilterClicked(object sender, RoutedEventArgs e)
        {
            _filterMode = "All";
            UpdateFilterStatus();
            UpdateItemsView();
        }

        private void OnFindAcceleratorInvoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            if (!_isExpanded)
            {
                return;
            }

            OpenSearchMode();
            args.Handled = true;
        }

        private void OnSearchClicked(object sender, RoutedEventArgs e)
        {
            OpenSearchMode();
        }

        private void OpenSearchMode()
        {
            if (_isSearchActive)
            {
                SearchBox.Focus(FocusState.Programmatic);
                return;
            }

            _isSearchActive = true;
            _surfaceState = SurfaceState.SearchActive;
            SearchPanel.Visibility = Visibility.Visible;
            SearchStarted?.Invoke(this, EventArgs.Empty);
            SearchBox.Focus(FocusState.Programmatic);
        }

        private void CloseSearchMode(bool clearQuery)
        {
            if (clearQuery)
            {
                _searchQuery = string.Empty;
                SearchBox.Text = string.Empty;
            }

            if (_isSearchActive)
            {
                _isSearchActive = false;
                SearchPanel.Visibility = Visibility.Collapsed;
                _surfaceState = _isExpanded ? SurfaceState.Expanded : SurfaceState.Collapsed;
                SearchEnded?.Invoke(this, EventArgs.Empty);
            }

            UpdateItemsView();
        }

        private void OnCloseSearchClicked(object sender, RoutedEventArgs e)
        {
            CloseSearchMode(clearQuery: true);
            SearchButton.Focus(FocusState.Programmatic);
        }

        private void OnClearSearchClicked(object sender, RoutedEventArgs e)
        {
            _searchQuery = string.Empty;
            SearchBox.Text = string.Empty;
            UpdateItemsView();
        }

        private void OnSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            _searchQuery = sender.Text.Trim();
            UpdateItemsView();
        }

        private void OnSearchBoxKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Escape)
            {
                CloseSearchMode(clearQuery: true);
                SearchButton.Focus(FocusState.Programmatic);
                e.Handled = true;
            }
        }

        private void UpdateFilterStatus()
        {
            FilterStatusText.Text = LocalizationService.F("当前筛选：{0}", GetFilterDisplayName(_filterMode));
        }

        private void RefreshVisibleItems()
        {
            var visible = ApplyCurrentSort(_trayItems
                .Where(MatchesCurrentFilter)
                .Where(MatchesCurrentSearch));
            if (!_visibleTrayItems.SequenceEqual(visible))
            {
                _visibleTrayItems.Clear();
                foreach (var item in visible)
                {
                    _visibleTrayItems.Add(item);
                }
            }

            var rows = new List<object>();
            if (_sortMode == "Type")
            {
                rows.AddRange(visible.Where(item => item.IsPinned));
                foreach (var group in visible
                    .Where(item => !item.IsPinned)
                    .GroupBy(GetItemCategory)
                    .OrderBy(group => GetTypeGroupDisplayName(group.Key), StringComparer.CurrentCulture))
                {
                    var isExpanded = !_collapsedTypeGroups.Contains(group.Key);
                    rows.Add(new TrayItemGroupHeader(
                        group.Key,
                        GetTypeGroupDisplayName(group.Key),
                        group.Count(),
                        isExpanded));
                    if (isExpanded)
                    {
                        rows.AddRange(group);
                    }
                }
            }
            else
            {
                rows.AddRange(visible);
            }

            if (_visibleTrayRows.SequenceEqual(rows))
            {
                return;
            }

            _visibleTrayRows.Clear();
            foreach (var row in rows)
            {
                _visibleTrayRows.Add(row);
            }
        }

        private bool MatchesCurrentFilter(TrayItem item)
        {
            if (_filterMode == "All") return true;

            var category = GetItemCategory(item);
            return _filterMode == "Other"
                ? category.StartsWith("Extension:", StringComparison.Ordinal) || category == "NoExtension"
                : category == _filterMode;
        }

        private bool MatchesCurrentSearch(TrayItem item)
        {
            if (!HasSearchQuery())
            {
                return true;
            }

            var extension = Path.GetExtension(item.SourcePath);
            return ContainsSearchText(item.DisplayName) ||
                   ContainsSearchText(item.SourcePath) ||
                   ContainsSearchText(item.ItemTypeText) ||
                   ContainsSearchText(extension);
        }

        private bool ContainsSearchText(string? value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   CultureInfo.CurrentCulture.CompareInfo.IndexOf(
                       value,
                       _searchQuery,
                       CompareOptions.IgnoreCase | CompareOptions.IgnoreWidth) >= 0;
        }

        private bool HasSearchQuery()
        {
            return !string.IsNullOrWhiteSpace(_searchQuery);
        }

        private List<TrayItem> ApplyCurrentSort(IEnumerable<TrayItem> items)
        {
            var sorted = _sortMode switch
            {
                "Newest" => items.OrderByDescending(item => item.AddedAt).ToList(),
                "Oldest" => items.OrderBy(item => item.AddedAt).ToList(),
                "Type" => items
                    .OrderBy(item => item.ItemTypeText, StringComparer.CurrentCulture)
                    .ThenByDescending(item => item.AddedAt)
                    .ToList(),
                "Alphabetical" => items.OrderBy(item => item, TrayItemNameComparer.Instance).ToList(),
                _ => items.ToList()
            };

            return sorted.OrderByDescending(item => item.IsPinned).ToList();
        }

        private static string GetItemCategory(TrayItem item)
        {
            return GetFileCategory(item.SourcePath, item.IsFolder);
        }

        private static string GetFileCategory(string path, bool isFolder)
        {
            if (isFolder) return "Folder";

            var extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension is ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp" or ".heic" or ".tif" or ".tiff" or ".ico" or ".avif" or ".svg" or ".raw" or ".cr2" or ".nef" or ".dng") return "Image";
            if (extension == ".pdf") return "Pdf";
            if (extension is ".doc" or ".docx" or ".docm" or ".dotx" or ".odt" or ".pages" or ".rtf" or ".wps" or ".txt" or ".md" or ".log" or ".tex") return "Document";
            if (extension is ".xls" or ".xlsx" or ".xlsm" or ".xlsb" or ".ods" or ".csv" or ".tsv" or ".numbers") return "Spreadsheet";
            if (extension is ".ppt" or ".pptx" or ".pptm" or ".odp" or ".key") return "Presentation";
            if (extension is ".zip" or ".rar" or ".7z" or ".tar" or ".gz" or ".bz2" or ".xz" or ".zst" or ".cab" or ".arj" or ".lzh" or ".isozip") return "Archive";
            if (extension is ".iso" or ".img" or ".vhd" or ".vhdx" or ".dmg" or ".nrg" or ".mdf" or ".mds" or ".bin" or ".cue" or ".toast") return "DiskImage";
            if (extension is ".exe" or ".msi" or ".msix" or ".msixbundle" or ".appx" or ".appxbundle" or ".bat" or ".cmd" or ".com" or ".scr" or ".jar" or ".appimage") return "Application";
            if (extension is ".apk" or ".aab" or ".xapk" or ".ipa") return "MobileApp";
            if (extension is ".c" or ".h" or ".cpp" or ".cxx" or ".cs" or ".java" or ".kt" or ".kts" or ".py" or ".js" or ".jsx" or ".ts" or ".tsx" or ".go" or ".rs" or ".php" or ".rb" or ".swift" or ".m" or ".mm" or ".scala" or ".sh" or ".ps1" or ".html" or ".htm" or ".css" or ".scss" or ".less" or ".json" or ".xml" or ".yaml" or ".yml" or ".toml" or ".sql" or ".vb" or ".fs" or ".r" or ".lua" or ".dart" or ".vue") return "Code";
            if (extension is ".db" or ".sqlite" or ".sqlite3" or ".mdb" or ".accdb" or ".dbf" or ".bak") return "Database";
            if (extension is ".ttf" or ".otf" or ".woff" or ".woff2" or ".fon") return "Font";
            if (extension is ".psd" or ".ai" or ".eps" or ".indd" or ".xd" or ".fig" or ".sketch" or ".blend" or ".fbx" or ".obj" or ".stl" or ".dwg" or ".dxf") return "Design";
            if (extension is ".epub" or ".mobi" or ".azw" or ".azw3" or ".cbz" or ".cbr") return "Ebook";
            if (extension is ".mp3" or ".wav" or ".flac" or ".aac" or ".m4a" or ".ogg" or ".wma" or ".aiff" or ".opus") return "Audio";
            if (extension is ".mp4" or ".mkv" or ".avi" or ".mov" or ".wmv" or ".webm" or ".flv" or ".m4v" or ".mpeg" or ".mpg" or ".3gp") return "Video";
            return string.IsNullOrWhiteSpace(extension) ? "NoExtension" : $"Extension:{extension}";
        }

        private static string GetFilterDisplayName(string filter)
        {
            return filter switch
            {
                "Image" => LocalizationService.T("图片"),
                "Pdf" => "PDF",
                "Document" => LocalizationService.T("文档"),
                "Audio" => LocalizationService.T("音频"),
                "Video" => LocalizationService.T("视频"),
                "Folder" => LocalizationService.T("文件夹"),
                "Other" => LocalizationService.T("其他"),
                _ => LocalizationService.T("全部文件")
            };
        }

        private static string GetTypeGroupDisplayName(string category)
        {
            if (category.StartsWith("Extension:", StringComparison.Ordinal))
            {
                return LocalizationService.F("{0} 文件", category["Extension:".Length..].TrimStart('.').ToUpperInvariant());
            }

            return category switch
            {
                "Image" => LocalizationService.T("图片类"), "Pdf" => LocalizationService.T("PDF 文档"), "Document" => LocalizationService.T("文档类"), "Spreadsheet" => LocalizationService.T("表格类"), "Presentation" => LocalizationService.T("演示文稿"), "Archive" => LocalizationService.T("压缩包"), "DiskImage" => LocalizationService.T("镜像文件"), "Application" => LocalizationService.T("Windows 应用程序"), "MobileApp" => LocalizationService.T("移动应用安装包"), "Code" => LocalizationService.T("代码与配置文件"), "Database" => LocalizationService.T("数据库文件"), "Font" => LocalizationService.T("字体文件"), "Design" => LocalizationService.T("设计与三维文件"), "Ebook" => LocalizationService.T("电子书"), "Audio" => LocalizationService.T("音频类"), "Video" => LocalizationService.T("视频类"), "Folder" => LocalizationService.T("文件夹"), "NoExtension" => LocalizationService.T("无扩展名文件"), _ => LocalizationService.T("其他文件")
            };
        }

        private void CommitVisibleOrderToMaster()
        {
            if (_sortMode == "Custom" && _filterMode == "All" && !HasSearchQuery())
            {
                var ordered = _visibleTrayItems.ToList();
                _trayItems.Clear();
                foreach (var item in ordered.OrderByDescending(item => item.IsPinned))
                {
                    _trayItems.Add(item);
                }
                return;
            }
        }

        private void NormalizeCustomOrder()
        {
            for (var index = 0; index < _trayItems.Count; index++)
            {
                _trayItems[index].CustomOrderIndex = index;
            }
        }

        private Task SaveTrayItemsAsync()
        {
            NormalizeCustomOrder();
            return _itemPersistenceService.SaveAsync(_trayItems);
        }

        private void OnSettingsClicked(object sender, RoutedEventArgs e)
        {
            SettingsRequested?.Invoke(this, EventArgs.Empty);
        }

        private async void OnCopyAllClicked(object sender, RoutedEventArgs e)
        {
            await CopyAllItemsToClipboardAsync();
        }

        private async Task CopyAllItemsToClipboardAsync()
        {
            if (_itemsLoadTask is not null) await _itemsLoadTask;
            var storageItems = new List<IStorageItem>();
            foreach (var item in _trayItems.Where(SourceExists))
            {
                try
                {
                    storageItems.Add(item.IsFolder
                        ? await StorageFolder.GetFolderFromPathAsync(item.SourcePath)
                        : await StorageFile.GetFileFromPathAsync(item.SourcePath));
                }
                catch
                {
                    // Continue copying the remaining available items.
                }
            }

            if (storageItems.Count == 0)
            {
                ShowUserMessage("托盘中没有可复制的内容", InfoBarSeverity.Warning);
                return;
            }

            try
            {
                var dataPackage = new DataPackage();
                dataPackage.SetStorageItems(storageItems, readOnly: false);
                dataPackage.RequestedOperation = DataPackageOperation.Copy;
                MarkAppClipboardWrite(storageItems.Select(item => item.Path));
                Clipboard.SetContent(dataPackage);
                Clipboard.Flush();
            ShowUserMessage(LocalizationService.F("已复制 {0} 个项目", storageItems.Count), InfoBarSeverity.Success);
            }
            catch
            {
                ShowUserMessage("无法复制托盘内容", InfoBarSeverity.Error);
            }
        }

        private sealed class TrayItemNameComparer : IComparer<TrayItem>
        {
            private static readonly CompareInfo ChineseCompareInfo =
                CultureInfo.GetCultureInfo("zh-CN").CompareInfo;

            public static TrayItemNameComparer Instance { get; } = new();

            public int Compare(TrayItem? x, TrayItem? y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (x is null) return -1;
                if (y is null) return 1;

                var xStartsWithNumber = StartsWithNumber(x.DisplayName);
                var yStartsWithNumber = StartsWithNumber(y.DisplayName);
                if (xStartsWithNumber != yStartsWithNumber)
                {
                    return xStartsWithNumber ? 1 : -1;
                }

                return ChineseCompareInfo.Compare(
                    x.DisplayName,
                    y.DisplayName,
                    CompareOptions.IgnoreCase | CompareOptions.IgnoreWidth);
            }

            private static bool StartsWithNumber(string value)
            {
                return !string.IsNullOrWhiteSpace(value) && char.IsDigit(value.TrimStart()[0]);
            }
        }

        private nint WindowSubclassProc(
            nint hWnd,
            uint message,
            nuint wParam,
            nint lParam,
            nuint subclassId,
            nuint refData)
        {
            if (message == WmHotkey)
            {
                if ((int)wParam == ToggleHotkeyId)
                {
                    DispatcherQueue.TryEnqueue(ToggleSurfaceVisibility);
                    return 0;
                }

                if ((int)wParam == CopyAllHotkeyId)
                {
                    DispatcherQueue.TryEnqueue(async () => await CopyAllItemsToClipboardAsync());
                    return 0;
                }

                if ((int)wParam == CaptureSelectionHotkeyId)
                {
                    DispatcherQueue.TryEnqueue(async () => await CaptureExplorerSelectionAsync());
                    return 0;
                }

                var itemIndex = (int)wParam - CopyByIndexHotkeyBaseId;
                if (itemIndex is >= 0 and < 9)
                {
                    DispatcherQueue.TryEnqueue(async () => await CopyTrayItemByIndexAsync(itemIndex));
                    return 0;
                }
            }

            if (message == WmClipboardUpdate && _settings.MonitorFileClipboard)
            {
                DispatcherQueue.TryEnqueue(async () => await ProcessClipboardFilesAsync());
                return 0;
            }

            if (message == WmDwmCompositionChanged)
            {
                EnableTransparentClientArea(hWnd);
            }

            if (message == WmEraseBackground && GetClientRect(hWnd, out var clientRect))
            {
                // Black clears the redirection surface to transparent before XAML composes the tray.
                return FillRect((nint)wParam, ref clientRect, GetStockObject(GdiBlackBrush));
            }

            if (message == WmNcActivate)
            {
                // Keep the activation change without letting Windows repaint a frame
                // when the user grabs the tray's dock handle.
                return DefSubclassProc(hWnd, message, wParam, -1);
            }

            if (message == WmNcPaint)
            {
                return 0;
            }

            if (message == WmNcCalcSize)
            {
                // Fill the window with XAML, including the area Windows would reserve
                // for the native resize frame when the tray moves or changes size.
                return 0;
            }

            if (message == WmNcHitTest)
            {
                // The XAML input surface owns both the resize grips and the dock handle.
                return HtClient;
            }

            if (message == WmGetMinMaxInfo)
            {
                ApplyMinimumTrackSize(lParam);
            }

            return DefSubclassProc(hWnd, message, wParam, lParam);
        }

        private void RegisterConfiguredHotkeys()
        {
            UnregisterHotKey(_windowHandle, ToggleHotkeyId);
            UnregisterHotKey(_windowHandle, CopyAllHotkeyId);
            UnregisterConfiguredActionHotkeys();
            UpdateClipboardListener(_settings.MonitorFileClipboard);

            var toggleRegistered = TryRegisterHotkey(
                ToggleHotkeyId,
                _settings.ToggleHotkeyModifiers,
                _settings.ToggleHotkeyKey);
            var copyRegistered = TryRegisterHotkey(
                CopyAllHotkeyId,
                _settings.CopyAllHotkeyModifiers,
                _settings.CopyAllHotkeyKey);
            var captureRegistered = _settings.MonitorFileClipboard || TryRegisterHotkey(
                CaptureSelectionHotkeyId,
                _settings.CaptureSelectionHotkeyModifiers,
                _settings.CaptureSelectionHotkeyKey);
            var indexRegistered = true;
            for (var index = 1; index <= 9; index++)
            {
                indexRegistered &= TryRegisterHotkey(
                    CopyByIndexHotkeyBaseId + index - 1,
                    _settings.CopyByIndexHotkeyModifiers,
                    index.ToString(CultureInfo.InvariantCulture));
            }

            var clipboardListenerReady = !_settings.MonitorFileClipboard || _clipboardListenerRegistered;
            if (toggleRegistered && copyRegistered && captureRegistered && indexRegistered && clipboardListenerReady)
            {
            _settingsService.ReportHotkeyStatus(LocalizationService.T("快捷键已启用"));
                return;
            }

            UnregisterHotKey(_windowHandle, ToggleHotkeyId);
            UnregisterHotKey(_windowHandle, CopyAllHotkeyId);
            UnregisterConfiguredActionHotkeys();
            var fallbackToggle = TryRegisterHotkey(ToggleHotkeyId, "Ctrl+Alt", "T");
            var fallbackCopy = TryRegisterHotkey(CopyAllHotkeyId, "Ctrl+Alt", "C");
            var fallbackCapture = _settings.MonitorFileClipboard ||
                                  TryRegisterHotkey(CaptureSelectionHotkeyId, "Ctrl+Alt", "S");
            var fallbackIndex = true;
            for (var index = 1; index <= 9; index++)
            {
                fallbackIndex &= TryRegisterHotkey(
                    CopyByIndexHotkeyBaseId + index - 1,
                    "Ctrl+Alt",
                    index.ToString(CultureInfo.InvariantCulture));
            }
            _settingsService.ReportHotkeyStatus(
                fallbackToggle && fallbackCopy && fallbackCapture && fallbackIndex && clipboardListenerReady
                ? LocalizationService.T("所选快捷键被其他程序占用，当前使用默认快捷键")
                : LocalizationService.T("快捷键被其他程序占用，暂时无法启用"));
        }

        private bool TryRegisterHotkey(int id, string modifiers, string key)
        {
            var modifierFlags = ModNoRepeat;
            if (modifiers.Contains("Ctrl", StringComparison.Ordinal)) modifierFlags |= ModControl;
            if (modifiers.Contains("Alt", StringComparison.Ordinal)) modifierFlags |= ModAlt;
            if (modifiers.Contains("Shift", StringComparison.Ordinal)) modifierFlags |= ModShift;

            uint virtualKey;
            if (key.Length == 1 && key[0] is >= 'A' and <= 'Z')
            {
                virtualKey = key[0];
            }
            else if (key.Length == 1 && key[0] is >= '0' and <= '9')
            {
                virtualKey = key[0];
            }
            else if (key.StartsWith('F') && int.TryParse(key[1..], out var functionKey) &&
                     functionKey is >= 1 and <= 12)
            {
                virtualKey = (uint)(0x70 + functionKey - 1);
            }
            else if (Enum.TryParse<VirtualKey>(key, true, out var parsedKey) &&
                     parsedKey is not VirtualKey.Control and not VirtualKey.Shift and not VirtualKey.Menu and
                     not VirtualKey.LeftWindows and not VirtualKey.RightWindows)
            {
                virtualKey = (uint)parsedKey;
            }
            else
            {
                return false;
            }

            return RegisterHotKey(_windowHandle, id, modifierFlags, virtualKey);
        }

        private void UnregisterConfiguredActionHotkeys()
        {
            UnregisterHotKey(_windowHandle, CaptureSelectionHotkeyId);
            for (var index = 0; index < 9; index++)
            {
                UnregisterHotKey(_windowHandle, CopyByIndexHotkeyBaseId + index);
            }
        }

        private void UpdateClipboardListener(bool enable)
        {
            if (enable && !_clipboardListenerRegistered)
            {
                _clipboardListenerRegistered = AddClipboardFormatListener(_windowHandle);
            }
            else if (!enable && _clipboardListenerRegistered)
            {
                RemoveClipboardFormatListener(_windowHandle);
                _clipboardListenerRegistered = false;
            }
        }

        private void ToggleSurfaceVisibility()
        {
            if (_isSurfaceHidden)
            {
                _isSurfaceHidden = false;
                SelectPreferredDisplay();
                ApplyCollapsedStateImmediately();
                ShowWindow(_windowHandle, ShowWindowNoActivate);
                SetAlwaysOnTop();
                return;
            }

            CancelDockDrag(restoreOriginalDock: true);
            _isSurfaceHidden = true;
            ApplyCollapsedStateImmediately();
            ShowWindow(_windowHandle, ShowWindowHide);
        }

        private async Task ProcessClipboardFilesAsync()
        {
            if (_isProcessingClipboardUpdate)
            {
                _clipboardUpdatePending = true;
                return;
            }

            _isProcessingClipboardUpdate = true;
            try
            {
                if (_itemsLoadTask is not null) await _itemsLoadTask;
                var content = Clipboard.GetContent();
                if (!content.Contains(StandardDataFormats.StorageItems))
                {
                    return;
                }

                var items = await content.GetStorageItemsAsync();
                var paths = items
                    .Select(item => item.Path)
                    .Where(path => !string.IsNullOrWhiteSpace(path))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (ShouldIgnoreClipboardPaths(paths))
                {
                    return;
                }

                var addedCount = await AddStorageItemsToTrayAsync(items);
                if (addedCount > 0 && !_isSurfaceHidden)
                {
            ShowUserMessage(LocalizationService.F("已从剪贴板暂存 {0} 个项目", addedCount), InfoBarSeverity.Success);
                }
            }
            catch
            {
                // Clipboard ownership can change while it is being read. The next
                // clipboard notification will retry naturally.
            }
            finally
            {
                _isProcessingClipboardUpdate = false;
                if (_clipboardUpdatePending)
                {
                    _clipboardUpdatePending = false;
                    DispatcherQueue.TryEnqueue(async () => await ProcessClipboardFilesAsync());
                }
            }
        }

        private void MarkAppClipboardWrite(IEnumerable<string> paths)
        {
            _lastAppClipboardPaths = paths
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            _ignoreClipboardUntil = DateTimeOffset.UtcNow.AddSeconds(2);
        }

        private bool ShouldIgnoreClipboardPaths(ISet<string> paths)
        {
            if (_lastAppClipboardPaths is null || DateTimeOffset.UtcNow > _ignoreClipboardUntil)
            {
                _lastAppClipboardPaths = null;
                return false;
            }

            var matchesAppWrite = _lastAppClipboardPaths.SetEquals(paths);
            if (matchesAppWrite)
            {
                _lastAppClipboardPaths = null;
            }

            return matchesAppWrite;
        }

        private async Task CaptureExplorerSelectionAsync()
        {
            if (_itemsLoadTask is not null) await _itemsLoadTask;
            var selectedPaths = GetSelectedExplorerPaths();
            if (selectedPaths.Count == 0)
            {
                ShowUserMessage("未找到文件资源管理器中的选中文件", InfoBarSeverity.Warning);
                return;
            }

            var storageItems = new List<IStorageItem>();
            foreach (var path in selectedPaths)
            {
                try
                {
                    storageItems.Add(Directory.Exists(path)
                        ? await StorageFolder.GetFolderFromPathAsync(path)
                        : await StorageFile.GetFileFromPathAsync(path));
                }
                catch
                {
                    // Continue with the remaining Explorer selection.
                }
            }

            var addedCount = await AddStorageItemsToTrayAsync(storageItems);
            ShowUserMessage(
                addedCount > 0 ? LocalizationService.F("已暂存 {0} 个选中项目", addedCount) : LocalizationService.T("选中项目已在托盘中"),
                addedCount > 0 ? InfoBarSeverity.Success : InfoBarSeverity.Informational);
        }

        private static IReadOnlyList<string> GetSelectedExplorerPaths()
        {
            var result = new List<string>();
            object? shell = null;
            object? windows = null;
            try
            {
                var shellType = Type.GetTypeFromProgID("Shell.Application");
                if (shellType is null || Activator.CreateInstance(shellType) is not object shellInstance)
                {
                    return result;
                }

                shell = shellInstance;
                windows = ((dynamic)shell).Windows();
                var foregroundWindow = GetForegroundWindow();
                var count = (int)((dynamic)windows).Count;
                for (var index = 0; index < count; index++)
                {
                    object? shellWindow = null;
                    object? selectedItems = null;
                    try
                    {
                        shellWindow = ((dynamic)windows).Item(index);
                        if (shellWindow is null ||
                            new nint(Convert.ToInt64(((dynamic)shellWindow).HWND)) != foregroundWindow)
                        {
                            continue;
                        }

                        selectedItems = ((dynamic)shellWindow).Document.SelectedItems();
                        var selectedCount = (int)((dynamic)selectedItems).Count;
                        for (var selectedIndex = 0; selectedIndex < selectedCount; selectedIndex++)
                        {
                            object? selectedItem = null;
                            try
                            {
                                selectedItem = ((dynamic)selectedItems).Item(selectedIndex);
                                var path = Convert.ToString(((dynamic)selectedItem).Path);
                                if (!string.IsNullOrWhiteSpace(path)) result.Add(path);
                            }
                            finally
                            {
                                ReleaseComObject(selectedItem);
                            }
                        }

                        break;
                    }
                    catch
                    {
                        // Some shell windows do not expose a file selection document.
                    }
                    finally
                    {
                        ReleaseComObject(selectedItems);
                        ReleaseComObject(shellWindow);
                    }
                }
            }
            catch
            {
                // The foreground application is not an Explorer window.
            }
            finally
            {
                ReleaseComObject(windows);
                ReleaseComObject(shell);
            }

            return result;
        }

        private static void ReleaseComObject(object? value)
        {
            if (value is not null && Marshal.IsComObject(value))
            {
                Marshal.FinalReleaseComObject(value);
            }
        }

        private async Task CopyTrayItemByIndexAsync(int index)
        {
            if (_itemsLoadTask is not null) await _itemsLoadTask;
            if (index < 0 || index >= _visibleTrayItems.Count)
            {
                return;
            }

            var trayItem = _visibleTrayItems[index];
            var storageItem = await TryGetStorageItemAsync(trayItem);
            if (storageItem is null)
            {
            ShowUserMessage(LocalizationService.F("第 {0} 个项目已不可用", index + 1), InfoBarSeverity.Warning);
                return;
            }

            try
            {
                var dataPackage = new DataPackage();
                dataPackage.SetStorageItems(new[] { storageItem }, readOnly: false);
                dataPackage.RequestedOperation = DataPackageOperation.Copy;
                MarkAppClipboardWrite(new[] { storageItem.Path });
                Clipboard.SetContent(dataPackage);
                Clipboard.Flush();
            ShowUserMessage(LocalizationService.F("已复制第 {0} 个项目", index + 1), InfoBarSeverity.Success);
            }
            catch
            {
                ShowUserMessage("无法复制该项目", InfoBarSeverity.Error);
            }
        }

        private void ApplyMinimumTrackSize(nint lParam)
        {
            var minMaxInfo = Marshal.PtrToStructure<MinMaxInfo>(lParam);
            var display = GetTargetDisplay();
            var work = display.WorkArea;
            minMaxInfo.MinimumTrackSize.X = _isExpanded ? Math.Min(work.Width, display.ToPixels(MinExpandedWidth)) : 1;
            minMaxInfo.MinimumTrackSize.Y = _isExpanded ? Math.Min(work.Height, display.ToPixels(MinExpandedHeight)) : 1;
            minMaxInfo.MaximumTrackSize.X = work.Width;
            minMaxInfo.MaximumTrackSize.Y = _isExpanded ? Math.Min(work.Height, display.ToPixels(MaxExpandedHeight)) : work.Height;
            Marshal.StructureToPtr(minMaxInfo, lParam, false);
        }

        private int ToPhysicalPixels(double effectivePixels)
        {
            return Math.Max(1, (int)Math.Round(effectivePixels * GetDpiForWindow(_windowHandle) / 96.0));
        }

        private int ToEffectivePixels(int physicalPixels)
        {
            return Math.Max(1, (int)Math.Round(physicalPixels * 96.0 / GetDpiForWindow(_windowHandle)));
        }

        private float ToEffectiveOffset(int physicalPixels)
        {
            return (float)(physicalPixels * 96.0 / GetDpiForWindow(_windowHandle));
        }

        private TrayDisplay GetTargetDisplay() =>
            _displayLayout.Find(_targetDisplayId) ?? _displayLayout.Find(_settings.DockedDisplayId) ?? _displayLayout.Primary;

        private NativeRect GetTargetWorkArea()
        {
            var area = GetTargetDisplay().WorkArea;
            return new NativeRect { Left = area.X, Top = area.Y, Right = area.X + area.Width, Bottom = area.Y + area.Height };
        }

        private void SelectPreferredDisplay()
        {
            var display = !_settings.ShowTrayOnAllDisplays && _settings.DisplayStrategy == "Pointer" &&
                GetCursorPos(out var cursor)
                ? _displayLayout.Nearest(new PointInt32(cursor.X, cursor.Y))
                : _displayLayout.Find(_settings.DockedDisplayId) ?? _displayLayout.Primary;
            _targetDisplayId = display.Id;
        }

        internal void UpdateDisplays(TrayDisplayLayout layout)
        {
            var before = GetTargetDisplay();
            _displayLayout = layout;
            _displayRefreshPending |= before != GetTargetDisplay();
            SyncPointerDisplayWhileCollapsed();
        }

        private void SyncPointerDisplayWhileCollapsed()
        {
            if (_isSurfaceHidden || IsMorphing || _isDockDragging || _isUserResizing ||
                _isExternalDragActive || _isDraggingItemsOut || _isInternalReorderInProgress ||
                (_surfaceState != SurfaceState.Collapsed && _surfaceState != SurfaceState.Expanded &&
                 _surfaceState != SurfaceState.SearchActive))
            {
                return;
            }

            var redisplay = _displayRefreshPending;
            _displayRefreshPending = false;
            if (!_settings.ShowTrayOnAllDisplays && _settings.DisplayStrategy == "Pointer" &&
                _surfaceState == SurfaceState.Collapsed &&
                GetCursorPos(out var cursor))
            {
                var destination = _displayLayout.Nearest(new PointInt32(cursor.X, cursor.Y));
                if (destination.Id != GetTargetDisplay().Id)
                {
                    _targetDisplayId = destination.Id;
                    redisplay = true;
                }
            }

            if (!redisplay)
            {
                return;
            }

            if (_isExpanded)
            {
                ApplyExpandedStateImmediately();
            }
            else
            {
                ApplyCollapsedStateImmediately();
            }
            SetAlwaysOnTop();
        }

        private delegate nint SubclassProc(
            nint hWnd,
            uint message,
            nuint wParam,
            nint lParam,
            nuint subclassId,
            nuint refData);

        private enum SurfaceState
        {
            Collapsed,
            Expanding,
            Expanded,
            Collapsing,
            UserResizing,
            DockDragging,
            ExternalDragOver,
            InternalReordering,
            SearchActive,
            NativeFlyoutOpen,
            SettingsOpen,
            DraggingItemsOut
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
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

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct ShFileInfo
        {
            public nint IconHandle;
            public int IconIndex;
            public uint Attributes;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string DisplayName;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string TypeName;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct FrameMargins
        {
            public int Left;
            public int Right;
            public int Top;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DwmBlurBehind
        {
            public uint Flags;
            public int Enable;
            public nint BlurRegion;
            public int TransitionOnMaximized;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern nint SHGetFileInfo(
            string path,
            uint fileAttributes,
            out ShFileInfo fileInfo,
            uint fileInfoSize,
            uint flags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(nint iconHandle);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(nint hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern nint GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool AddClipboardFormatListener(nint hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RemoveClipboardFormatListener(nint hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(
            nint hWnd,
            int id,
            uint fsModifiers,
            uint virtualKey);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(nint hWnd, int id);

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(nint hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
            nint hWnd,
            nint hWndInsertAfter,
            int x,
            int y,
            int cx,
            int cy,
            uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SetWindowRgn(nint hWnd, nint hRgn, bool redraw);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetWindowRect(nint hWnd, out Rect lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetCursorPos(out NativePoint lpPoint);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int virtualKey);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int index);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
        private static extern int GetWindowLong(nint hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
        private static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);

        [DllImport("dwmapi.dll", SetLastError = true)]
        private static extern int DwmSetWindowAttribute(
            nint hwnd,
            int dwAttribute,
            ref int pvAttribute,
            int cbAttribute);

        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(nint hWnd, ref FrameMargins margins);

        [DllImport("dwmapi.dll", SetLastError = true)]
        private static extern int DwmEnableBlurBehindWindow(
            nint hwnd,
            ref DwmBlurBehind blurBehind);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern nint CreateRectRgn(int left, int top, int right, int bottom);

        [DllImport("user32.dll")]
        private static extern bool GetClientRect(nint hWnd, out Rect rect);

        [DllImport("user32.dll")]
        private static extern int FillRect(nint hdc, ref Rect rect, nint brush);

        [DllImport("gdi32.dll")]
        private static extern nint GetStockObject(int objectIndex);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern nint CreateRoundRectRgn(
            int left,
            int top,
            int right,
            int bottom,
            int widthEllipse,
            int heightEllipse);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern bool DeleteObject(nint objectHandle);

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
