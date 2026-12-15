using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Windows.Graphics;

namespace TrayDrop.Services
{
    internal sealed record TrayDisplay(string Id, RectInt32 Bounds, RectInt32 WorkArea, uint Dpi, bool IsPrimary)
    {
        public const int HandleLength = 128;
        public const int HandleThickness = 24;
        private const int EdgeInset = 10;
        private const int MaximumPanelHeight = 900;

        public int ToPixels(double dips) => Math.Max(1, (int)Math.Round(dips * Dpi / 96));

        public RectInt32 GetHandleBounds(string edge, double offset)
        {
            var length = ToPixels(HandleLength) + 2;
            var thickness = ToPixels(HandleThickness) + 2;
            return Place(edge, offset, edge == "Top" ? length : thickness, edge == "Top" ? thickness : length);
        }

        public RectInt32 GetPanelBounds(string edge, double offset, int width, int height)
        {
            int Fit(int requested, int minimum, int available)
            {
                var limit = Math.Max(1, available);
                return Math.Clamp(ToPixels(requested), Math.Min(ToPixels(minimum), limit), limit);
            }

            var inset = 2 * ToPixels(EdgeInset);
            var maxWidth = Math.Max(ToPixels(260), WorkArea.Width - inset);
            var maxHeight = Math.Max(ToPixels(360), Math.Min(ToPixels(MaximumPanelHeight), WorkArea.Height - inset));
            width = Math.Min(Fit(width, 260, maxWidth), WorkArea.Width);
            height = Math.Min(Fit(height, 360, maxHeight), WorkArea.Height);
            var handle = GetHandleBounds(edge, offset);
            var x = edge switch
            {
                "Left" => WorkArea.X,
                "Top" => AlongEdge(handle.X, handle.Width, width, WorkArea.X, WorkArea.Width),
                _ => WorkArea.X + WorkArea.Width - width
            };
            var y = edge == "Top" ? WorkArea.Y :
                AlongEdge(handle.Y, handle.Height, height, WorkArea.Y, WorkArea.Height);
            return new RectInt32(x, y, width, height);
        }

        private static int AlongEdge(int handleStart, int handleLength, int panelLength, int start, int length) =>
            Math.Clamp(handleStart + (int)Math.Round((handleLength - panelLength) / 2.0),
                start, start + length - panelLength);

        private RectInt32 Place(string edge, double offset, int width, int height)
        {
            var area = WorkArea;
            width = Math.Min(width, area.Width);
            height = Math.Min(height, area.Height);
            var x = edge switch
            {
                "Left" => area.X,
                "Top" => area.X + (int)Math.Round((area.Width - width) * offset),
                _ => area.X + area.Width - width
            };
            var y = edge == "Top" ? area.Y : area.Y + (int)Math.Round((area.Height - height) * offset);
            return new RectInt32(x, y, width, height);
        }

        public double OffsetAt(string edge, RectInt32 panel)
        {
            var firstHandle = GetHandleBounds(edge, 0);
            var lastHandle = GetHandleBounds(edge, 1);
            var offset = edge == "Top"
                ? (panel.X - firstHandle.X + (panel.Width - firstHandle.Width) / 2.0) /
                    Math.Max(1, lastHandle.X - firstHandle.X)
                : (panel.Y - firstHandle.Y + (panel.Height - firstHandle.Height) / 2.0) /
                    Math.Max(1, lastHandle.Y - firstHandle.Y);
            return Math.Clamp(offset, 0, 1);
        }

        public (string? Edge, int Distance) NearestDockEdge(PointInt32 point, int threshold)
        {
            // Also accept the physical edge if a taskbar reserves a strip along this display.
            var left = Math.Min(Math.Abs(point.X - WorkArea.X), Math.Abs(point.X - Bounds.X));
            var right = Math.Min(Math.Abs(point.X - (WorkArea.X + WorkArea.Width - 1)),
                Math.Abs(point.X - (Bounds.X + Bounds.Width - 1)));
            var top = Math.Min(Math.Abs(point.Y - WorkArea.Y), Math.Abs(point.Y - Bounds.Y));
            var distance = Math.Min(top, Math.Min(left, right));
            return (distance > ToPixels(threshold) ? null : distance == top ? "Top" : distance == left ? "Left" : "Right", distance);
        }
    }

    internal sealed class TrayDisplayLayout
    {
        public IReadOnlyList<TrayDisplay> Displays { get; }
        public TrayDisplay Primary { get; }

        public TrayDisplayLayout(IReadOnlyList<TrayDisplay> displays)
        {
            Displays = displays;
            Primary = displays.FirstOrDefault(display => display.IsPrimary) ?? displays[0];
        }

        public TrayDisplay? Find(string? id) =>
            Displays.FirstOrDefault(display => string.Equals(display.Id, id, StringComparison.OrdinalIgnoreCase));

        public TrayDisplay Nearest(PointInt32 point) => Displays.MinBy(display => DistanceSquared(point, display.Bounds))!;

        private static double DistanceSquared(PointInt32 point, RectInt32 bounds)
        {
            var dx = (double)point.X - Math.Clamp(point.X, bounds.X, bounds.X + bounds.Width - 1);
            var dy = (double)point.Y - Math.Clamp(point.Y, bounds.Y, bounds.Y + bounds.Height - 1);
            return dx * dx + dy * dy;
        }

        public static TrayDisplayLayout Read()
        {
            var displays = new List<TrayDisplay>();
            EnumDisplayMonitors(0, 0, (monitor, _, _, _) =>
            {
                var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
                if (GetMonitorInfo(monitor, ref info) &&
                    info.Bounds.Right > info.Bounds.Left && info.Bounds.Bottom > info.Bounds.Top)
                {
                    var bounds = info.Bounds.ToRect();
                    var work = info.WorkArea.ToRect();
                    if (GetDpiForMonitor(monitor, 0, out var dpi, out _) != 0 || dpi == 0)
                    {
                        dpi = 96;
                    }

                    // The monitor device path survives a primary-display or source-name change.
                    var device = new DisplayDevice { Size = Marshal.SizeOf<DisplayDevice>() };
                    var id = EnumDisplayDevices(info.Device, 0, ref device, 1) && !string.IsNullOrEmpty(device.DeviceId)
                        ? device.DeviceId : info.Device;
                    if (displays.Exists(display => string.Equals(display.Id, id, StringComparison.OrdinalIgnoreCase)))
                    {
                        id = info.Device;
                    }
                    if (!displays.Exists(display => display.Bounds == bounds))
                    {
                        displays.Add(new TrayDisplay(id, bounds, work.Width > 0 && work.Height > 0 ? work : bounds,
                            dpi, (info.Flags & 1) != 0));
                    }
                }
                return true;
            }, 0);

            if (displays.Count == 0)
            {
                var rect = new RectInt32(0, 0, Math.Max(1, GetSystemMetrics(0)), Math.Max(1, GetSystemMetrics(1)));
                displays.Add(new TrayDisplay(string.Empty, rect, rect, 96, true));
            }
            return new TrayDisplayLayout(displays);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect
        {
            public int Left, Top, Right, Bottom;
            public RectInt32 ToRect() => new(Left, Top, Right - Left, Bottom - Top);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct MonitorInfo
        {
            public int Size;
            public NativeRect Bounds, WorkArea;
            public uint Flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string Device;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DisplayDevice
        {
            public int Size;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceString;
            public uint StateFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceId;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceKey;
        }

        private delegate bool MonitorCallback(nint monitor, nint hdc, nint bounds, nint data);

        [DllImport("user32.dll")]
        private static extern bool EnumDisplayMonitors(nint hdc, nint rect, MonitorCallback callback, nint data);
        [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW", CharSet = CharSet.Unicode)]
        private static extern bool GetMonitorInfo(nint monitor, ref MonitorInfo info);
        [DllImport("user32.dll", EntryPoint = "EnumDisplayDevicesW", CharSet = CharSet.Unicode)]
        private static extern bool EnumDisplayDevices(string device, uint index, ref DisplayDevice info, uint flags);
        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(nint monitor, int type, out uint dpiX, out uint dpiY);
        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int index);
    }
}
