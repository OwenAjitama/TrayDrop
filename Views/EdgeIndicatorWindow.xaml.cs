using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
using System;
using System.Runtime.InteropServices;
using TrayDrop.Models;
using TrayDrop.Services;
using Windows.ApplicationModel.DataTransfer;
using WinRT.Interop;

namespace TrayDrop.Views
{
    public sealed partial class EdgeIndicatorWindow : Window
    {
        private const int CornerRadius = 12;
        private readonly nint _windowHandle;
        private readonly AppWindow _appWindow;
        private readonly SubclassProc _subclass;
        private readonly CompositionPathGeometry _materialClip;
        private TrayDisplay? _display;
        private string? _side;
        private string? _material;
        private double _offset;
        private bool _shown;
        private bool _activated;
        private readonly Func<bool> _canAcceptFiles;

        internal event Action<bool>? OpenRequested;
        internal event EventHandler<DragEventArgs>? FileDropped;

        internal EdgeIndicatorWindow(Func<bool> canAcceptFiles)
        {
            _canAcceptFiles = canAcceptFiles;
            InitializeComponent();

            Title = LocalizationService.T("显示 TrayDrop");
            Root.Language = LocalizationService.LanguageTag;
            AutomationProperties.SetName(Root, Title);
            _windowHandle = WindowNative.GetWindowHandle(this);
            _appWindow = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(_windowHandle));
            _appWindow.IsShownInSwitchers = false;
            if (_appWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.SetBorderAndTitleBar(false, false);
                presenter.IsResizable = false;
                presenter.IsMinimizable = false;
                presenter.IsMaximizable = false;
                presenter.IsAlwaysOnTop = true;
            }

            SystemBackdrop = new TransparentWindowBackdrop();
            EdgeTrayWindow.MakePassiveToolWindow(_windowHandle);
            EdgeTrayWindow.ApplyBorderlessChrome(_windowHandle);
            _subclass = Subclass;
            SetWindowSubclass(_windowHandle, _subclass, 1, 0);
            Closed += (_, _) => RemoveWindowSubclass(_windowHandle, _subclass, 1);

            var visual = ElementCompositionPreview.GetElementVisual(BackdropClip);
            _materialClip = visual.Compositor.CreatePathGeometry();
            visual.Clip = visual.Compositor.CreateGeometricClip(_materialClip);
            visual.BorderMode = CompositionBorderMode.Soft;

            Root.ActualThemeChanged += (_, _) => UpdateColors();
            Pill.SizeChanged += (_, _) => UpdatePillGeometry();
            Root.SizeChanged += (_, _) => UpdatePillGeometry();
            Root.PointerEntered += (_, e) =>
            {
                if (e.Pointer.PointerDeviceType == Microsoft.UI.Input.PointerDeviceType.Mouse)
                {
                    OpenRequested?.Invoke(false);
                }
            };
            Root.Tapped += (_, _) => OpenRequested?.Invoke(false);
            Root.DragEnter += OnDragEnter;
            Root.DragOver += (_, e) => OfferDrop(e);
            Root.Drop += (_, e) => FileDropped?.Invoke(this, e);
            UpdateColors();
        }

        internal bool IsShown => _shown;
        internal bool IsPointerWithinHandle => GetCursorPos(out var point) &&
            GetClientRect(_windowHandle, out var client) && ScreenToClient(_windowHandle, ref point) &&
            point.X >= client.Left && point.X < client.Right && point.Y >= client.Top && point.Y < client.Bottom;

        internal void Update(TrayDisplay display, AppSettings settings, bool show)
        {
            if (!show && _shown)
            {
                _appWindow.Hide();
                _shown = false;
            }

            if (display != _display || _side != settings.IndicatorSide || _offset != settings.IndicatorOffset)
            {
                _display = display;
                _side = settings.IndicatorSide;
                _offset = settings.IndicatorOffset;
                var top = _side == "Top";
                Pill.Width = top ? TrayDisplay.HandleLength : TrayDisplay.HandleThickness;
                Pill.Height = top ? TrayDisplay.HandleThickness : TrayDisplay.HandleLength;
                Glyph.Glyph = _side switch { "Left" => "\uE76C", "Top" => "\uE70D", _ => "\uE76B" };
                var bounds = display.GetHandleBounds(_side, _offset);
                EdgeTrayWindow.MoveTransparentWindow(_windowHandle, _appWindow, bounds);
                EdgeTrayWindow.ApplyCollapsedWindowRegion(_windowHandle, _appWindow.Size, 2 * display.ToPixels(CornerRadius));
                UpdatePillGeometry();
            }

            if (_material != settings.TrayMaterial)
            {
                _material = settings.TrayMaterial;
                Backdrop.SystemBackdrop = TrayMaterialBackdrop.Create(_material);
                var materialVisible = Backdrop.SystemBackdrop is not null;
                BackdropClip.Visibility = Rim.Visibility = materialVisible ? Visibility.Visible : Visibility.Collapsed;
                UpdateColors();
            }

            if (show && !_shown)
            {
                _shown = true;
                if (_activated)
                {
                    _appWindow.Show(activateWindow: false);
                }
                else
                {
                    // Initialize the WinUI window's renderer on first show. The
                    // floating handle should leave input focus with the working app.
                    var foreground = GetForegroundWindow();
                    _activated = true;
                    Activate();
                    if (foreground != 0 && foreground != _windowHandle && GetForegroundWindow() == _windowHandle)
                    {
                        SetForegroundWindow(foreground);
                    }
                }
            }
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            if (OfferDrop(e))
            {
                OpenRequested?.Invoke(true);
            }
        }

        private bool OfferDrop(DragEventArgs e)
        {
            var isFile = _canAcceptFiles() && e.DataView.Contains(StandardDataFormats.StorageItems);
            e.AcceptedOperation = isFile ? DataPackageOperation.Copy : DataPackageOperation.None;
            return isFile;
        }

        private void UpdateColors()
        {
            var dark = Root.ActualTheme == ElementTheme.Dark;
            // The backdrop itself does not participate in hit testing. Keep a nearly
            // transparent pill above it so the whole visible area accepts input.
            SolidFill.Fill = new SolidColorBrush(Backdrop.SystemBackdrop is not null
                ? ColorHelper.FromArgb(1, 0, 0, 0)
                : dark ? ColorHelper.FromArgb(255, 44, 44, 46) : ColorHelper.FromArgb(255, 247, 248, 250));
            Glyph.Foreground = new SolidColorBrush(dark ? ColorHelper.FromArgb(255, 242, 242, 243) :
                ColorHelper.FromArgb(255, 74, 85, 99));
            Rim.Fill = new SolidColorBrush(dark ? ColorHelper.FromArgb(112, 89, 92, 98) :
                ColorHelper.FromArgb(160, 242, 246, 250));
        }

        private void UpdatePillGeometry()
        {
            var dpi = _display?.Dpi ?? 96;
            var pixel = 96.0 / dpi;
            var width = Pill.ActualWidth;
            var height = Pill.ActualHeight;
            var inset = 2 * pixel;
            SolidFill.Margin = new Thickness(pixel);
            if (width <= 2 * inset || height <= 2 * inset)
            {
                return;
            }

            var radius = Math.Min(CornerRadius, Math.Min(width, height) / 2 - pixel);
            var edge = new PathGeometry { FillRule = FillRule.EvenOdd };
            edge.Figures.Add(EdgeTrayWindow.CreatePillOutline(pixel, width - pixel, height - pixel, radius));
            edge.Figures.Add(EdgeTrayWindow.CreatePillOutline(inset, width - inset, height - inset, radius - pixel));
            Rim.Data = edge;

            var left = Math.Max(0, (Root.ActualWidth - width) / 2) + inset;
            var top = Math.Max(0, (Root.ActualHeight - height) / 2) + inset;
            Backdrop.Margin = new Thickness(left, top, left, top);
            Backdrop.CornerRadius = new CornerRadius(radius - pixel);
            _materialClip.Path = new CompositionPath(CanvasGeometry.CreateRoundedRectangle(null,
                (float)left, (float)top, (float)(width - 2 * inset), (float)(height - 2 * inset),
                (float)(radius - pixel), (float)(radius - pixel)));
        }

        private nint Subclass(nint hwnd, uint message, nuint wParam, nint lParam, nuint id, nuint data)
        {
            switch (message)
            {
                case 0x0014 when GetClientRect(hwnd, out var rect): // WM_ERASEBKGND
                    return FillRect((nint)wParam, ref rect, GetStockObject(4));
                case 0x0083: // WM_NCCALCSIZE
                case 0x0085: // WM_NCPAINT
                    return 0;
                case 0x0086: // WM_NCACTIVATE
                    return DefSubclassProc(hwnd, message, wParam, -1);
                case 0x031E: // WM_DWMCOMPOSITIONCHANGED
                    EdgeTrayWindow.EnableTransparentClientArea(hwnd);
                    break;
            }
            return DefSubclassProc(hwnd, message, wParam, lParam);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Point
        {
            public int X, Y;
        }

        private delegate nint SubclassProc(nint hwnd, uint message, nuint wParam, nint lParam, nuint id, nuint data);
        [DllImport("comctl32.dll")]
        private static extern bool SetWindowSubclass(nint hwnd, SubclassProc callback, nuint id, nuint data);
        [DllImport("comctl32.dll")]
        private static extern bool RemoveWindowSubclass(nint hwnd, SubclassProc callback, nuint id);
        [DllImport("comctl32.dll")]
        private static extern nint DefSubclassProc(nint hwnd, uint message, nuint wParam, nint lParam);
        [DllImport("user32.dll")]
        private static extern bool GetClientRect(nint hwnd, out Rect rect);
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point point);
        [DllImport("user32.dll")]
        private static extern bool ScreenToClient(nint hwnd, ref Point point);
        [DllImport("user32.dll")]
        private static extern nint GetForegroundWindow();
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(nint hwnd);
        [DllImport("user32.dll")]
        private static extern int FillRect(nint hdc, ref Rect rect, nint brush);
        [DllImport("gdi32.dll")]
        private static extern nint GetStockObject(int objectIndex);
    }
}
