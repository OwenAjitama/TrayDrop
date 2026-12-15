using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using System;
using System.Runtime.InteropServices;
using Windows.Graphics;

namespace TrayDrop.Views
{
    public sealed partial class EdgeTrayWindow
    {
        private const double ResizeEdgeThickness = 8;
        private const double ResizeCornerSize = ExpandedCornerExtent;
        private const int ArrowCursor = 32512;
        private const int DiagonalDownCursor = 32642;
        private const int DiagonalUpCursor = 32643;
        private const int HorizontalResizeCursor = 32644;
        private const int VerticalResizeCursor = 32645;
        private NativePoint _resizeStartPointer;
        private RectInt32 _resizeStartBounds;
        private uint _resizePointerId;

        private void AddResizeGrips()
        {
            AddGrip(-1, 0, HorizontalResizeCursor, InputSystemCursorShape.SizeWestEast);
            AddGrip(1, 0, HorizontalResizeCursor, InputSystemCursorShape.SizeWestEast);
            AddGrip(0, -1, VerticalResizeCursor, InputSystemCursorShape.SizeNorthSouth);
            AddGrip(0, 1, VerticalResizeCursor, InputSystemCursorShape.SizeNorthSouth);
            AddGrip(-1, -1, DiagonalDownCursor, InputSystemCursorShape.SizeNorthwestSoutheast);
            AddGrip(1, -1, DiagonalUpCursor, InputSystemCursorShape.SizeNortheastSouthwest);
            AddGrip(-1, 1, DiagonalUpCursor, InputSystemCursorShape.SizeNortheastSouthwest);
            AddGrip(1, 1, DiagonalDownCursor, InputSystemCursorShape.SizeNorthwestSoutheast);
        }

        private void AddGrip(int horizontal, int vertical, int cursor, InputSystemCursorShape shape)
        {
            var grip = new ResizeGrip(horizontal, vertical, cursor, shape);
            grip.PointerEntered += ShowResizeCursor;
            grip.PointerExited += (_, e) =>
            {
                if (!_isUserResizing && e.Pointer.PointerDeviceType == PointerDeviceType.Mouse)
                {
                    SetCursor(LoadCursor(0, ArrowCursor));
                }
            };
            grip.PointerPressed += StartResize;
            grip.PointerMoved += UpdateResize;
            grip.PointerReleased += EndResize;
            grip.PointerCanceled += EndResize;
            grip.PointerCaptureLost += EndResize;
            ResizeGrips.Children.Add(grip);
        }

        private void ShowResizeCursor(object sender, PointerRoutedEventArgs e)
        {
            if (!_isDockDragging && e.Pointer.PointerDeviceType == PointerDeviceType.Mouse)
            {
                SetCursor(((ResizeGrip)sender).Cursor);
            }
        }

        private void StartResize(object sender, PointerRoutedEventArgs e)
        {
            var grip = (ResizeGrip)sender;
            if (!_isExpanded || IsMorphing || _isUserResizing || _isDockDragging ||
                _isExternalDragActive || _isInternalReorderInProgress || _isDraggingItemsOut ||
                !e.GetCurrentPoint(grip).Properties.IsLeftButtonPressed ||
                !GetCursorPos(out _resizeStartPointer) || !grip.CapturePointer(e.Pointer))
            {
                return;
            }

            CancelBoundsAnimation();
            _resizeStartBounds = new RectInt32(_appWindow.Position.X, _appWindow.Position.Y,
                _appWindow.Size.Width, _appWindow.Size.Height);
            _resizePointerId = e.Pointer.PointerId;
            _isUserResizing = true;
            _surfaceState = SurfaceState.UserResizing;
            e.Handled = true;
        }

        private void UpdateResize(object sender, PointerRoutedEventArgs e)
        {
            var grip = (ResizeGrip)sender;
            ShowResizeCursor(sender, e);
            if (!_isUserResizing || _resizePointerId != e.Pointer.PointerId || !GetCursorPos(out var cursor))
            {
                return;
            }

            var start = _resizeStartBounds;
            var area = GetTargetWorkArea();
            var (x, width) = ResizeAxis(start.X, start.Width, cursor.X - _resizeStartPointer.X,
                grip.Horizontal, area.Left, area.Right, ToPhysicalPixels(MinExpandedWidth), area.Width);
            var (y, height) = ResizeAxis(start.Y, start.Height, cursor.Y - _resizeStartPointer.Y,
                grip.Vertical, area.Top, area.Bottom, ToPhysicalPixels(MinExpandedHeight),
                ToPhysicalPixels(MaxExpandedHeight));
            MoveSurfaceBounds(new RectInt32(x, y, width, height));
            e.Handled = true;
        }

        private static (int Position, int Length) ResizeAxis(int position, int length, int delta,
            int direction, int areaStart, int areaEnd, int minimum, int maximum)
        {
            if (direction == 0)
            {
                return (position, length);
            }

            var available = direction < 0 ? position + length - areaStart : areaEnd - position;
            var limit = Math.Max(minimum, Math.Min(available, maximum));
            var newLength = Math.Clamp(length + (direction * delta), minimum, limit);
            return (direction < 0 ? position + length - newLength : position, newLength);
        }

        private void EndResize(object sender, PointerRoutedEventArgs e)
        {
            if (!_isUserResizing || _resizePointerId != e.Pointer.PointerId)
            {
                return;
            }

            var grip = (ResizeGrip)sender;
            _isUserResizing = false;
            grip.ReleasePointerCapture(e.Pointer);
            var bounds = new RectInt32(_appWindow.Position.X, _appWindow.Position.Y,
                _appWindow.Size.Width, _appWindow.Size.Height);
            _surfaceState = _isSearchActive ? SurfaceState.SearchActive : SurfaceState.Expanded;
            if (bounds != _resizeStartBounds)
            {
                SaveResizedBounds(bounds);
            }
            e.Handled = true;
        }

        private void SaveResizedBounds(RectInt32 bounds)
        {
            var updated = _settings.Clone();
            updated.PanelWidth = _expandedWidth = Math.Max(MinExpandedWidth, ToEffectivePixels(bounds.Width));
            updated.PanelHeight = _expandedHeight = Math.Max(MinExpandedHeight, ToEffectivePixels(bounds.Height));
            updated.PanelSizePreset = "Custom";
            var anchored = GetExpandedBounds();
            var movedAlongEdge = updated.IndicatorSide == "Top" ? anchored.X != bounds.X : anchored.Y != bounds.Y;
            if (movedAlongEdge)
            {
                updated.IndicatorOffset = GetOffsetForDockTarget(updated.IndicatorSide, bounds);
            }
            _isApplyingResizeSettings = true;
            try
            {
                _settingsService.Save(updated);
                UpdateMinimizeTrayPosition(bounds);
            }
            finally
            {
                _isApplyingResizeSettings = false;
            }
        }

        private sealed class ResizeGrip : Grid
        {
            public int Horizontal { get; }
            public int Vertical { get; }
            public nint Cursor { get; }

            public ResizeGrip(int horizontal, int vertical, int cursor, InputSystemCursorShape shape)
            {
                Horizontal = horizontal;
                Vertical = vertical;
                Cursor = LoadCursor(0, cursor);
                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
                Loaded += (_, _) => ProtectedCursor ??= InputSystemCursor.Create(shape);
                if (horizontal != 0)
                {
                    HorizontalAlignment = horizontal < 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right;
                    Width = vertical == 0 ? ResizeEdgeThickness : ResizeCornerSize;
                }
                if (vertical != 0)
                {
                    VerticalAlignment = vertical < 0 ? VerticalAlignment.Top : VerticalAlignment.Bottom;
                    Height = horizontal == 0 ? ResizeEdgeThickness : ResizeCornerSize;
                }
            }
        }

        [DllImport("user32.dll", EntryPoint = "LoadCursorW")]
        private static extern nint LoadCursor(nint instance, nint resource);

        [DllImport("user32.dll")]
        private static extern nint SetCursor(nint cursor);
    }
}
