using System.Runtime.InteropServices;
using WindowManager.Interop;

namespace WindowManager.Windowing;

internal static class MonitorService
{
    public static PixelRect GetWorkArea(nint window)
    {
        var monitor = NativeMethods.MonitorFromWindow(window, NativeMethods.MonitorDefaultToNearest);
        if (monitor == 0)
        {
            throw new InvalidOperationException("The window is not associated with a monitor.");
        }

        return GetMonitorWorkArea(monitor);
    }

    public static PixelRect GetAdjacentWorkArea(nint window, int direction)
    {
        var current = NativeMethods.MonitorFromWindow(window, NativeMethods.MonitorDefaultToNearest);
        var monitors = EnumerateMonitors();
        var index = monitors.FindIndex(item => item.Handle == current);
        if (index < 0 || monitors.Count < 2)
        {
            return GetMonitorWorkArea(current);
        }

        var targetIndex = (index + Math.Sign(direction) + monitors.Count) % monitors.Count;
        return monitors[targetIndex].WorkArea;
    }

    private static List<MonitorEntry> EnumerateMonitors()
    {
        List<MonitorEntry> monitors = [];
        NativeMethods.MonitorEnumProc callback = (handle, _, _, _) =>
        {
            monitors.Add(new MonitorEntry(handle, GetMonitorWorkArea(handle)));
            return true;
        };

        if (!NativeMethods.EnumDisplayMonitors(0, 0, callback, 0))
        {
            throw new InvalidOperationException("Unable to enumerate displays.");
        }

        return monitors
            .OrderBy(item => item.WorkArea.Left)
            .ThenBy(item => item.WorkArea.Top)
            .ToList();
    }

    private static PixelRect GetMonitorWorkArea(nint monitor)
    {
        var info = new MonitorInfo { Size = (uint)Marshal.SizeOf<MonitorInfo>() };
        if (!NativeMethods.GetMonitorInfo(monitor, ref info))
        {
            throw new InvalidOperationException("Unable to read display work area.");
        }

        return new PixelRect(info.Work.Left, info.Work.Top, info.Work.Right - info.Work.Left, info.Work.Bottom - info.Work.Top);
    }

    private sealed record MonitorEntry(nint Handle, PixelRect WorkArea);
}
