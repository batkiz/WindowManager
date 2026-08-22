using System.Diagnostics;
using System.ComponentModel;
using WindowManager.Interop;

namespace WindowManager.Windowing;

internal sealed class WindowTargetFinder
{
    private static readonly HashSet<string> IgnoredClasses = new(StringComparer.Ordinal)
    {
        "Progman",
        "WorkerW",
        "Shell_TrayWnd",
        "Shell_SecondaryTrayWnd",
    };

    private readonly uint _ownProcessId = (uint)Environment.ProcessId;

    public nint FindTarget()
    {
        var foreground = NativeMethods.GetForegroundWindow();
        if (IsCandidate(foreground))
        {
            return foreground;
        }

        for (var window = NativeMethods.GetWindow(foreground, NativeMethods.GwHwndNext);
             window != 0;
             window = NativeMethods.GetWindow(window, NativeMethods.GwHwndNext))
        {
            if (IsCandidate(window))
            {
                return window;
            }
        }

        for (var window = NativeMethods.GetTopWindow(0);
             window != 0;
             window = NativeMethods.GetWindow(window, NativeMethods.GwHwndNext))
        {
            if (IsCandidate(window))
            {
                return window;
            }
        }

        return 0;
    }

    private bool IsCandidate(nint window)
    {
        if (window == 0 || !NativeMethods.IsWindowVisible(window) || NativeMethods.IsIconic(window))
        {
            return false;
        }

        if ((NativeMethods.GetWindowLongPtr(window, NativeMethods.GwlExStyle).ToInt64() & NativeMethods.WsExToolWindow) != 0)
        {
            return false;
        }

        if (NativeMethods.DwmGetWindowAttribute(window, NativeMethods.DwmwaCloaked, out var cloaked, sizeof(int)) == 0 && cloaked != 0)
        {
            return false;
        }

        _ = NativeMethods.GetWindowThreadProcessId(window, out var processId);
        if (processId == 0 || processId == _ownProcessId || IsCommandPaletteProcess(processId))
        {
            return false;
        }

        var buffer = new char[128];
        var length = NativeMethods.GetClassName(window, buffer, buffer.Length);
        return length <= 0 || !IgnoredClasses.Contains(new string(buffer, 0, length));
    }

    private static bool IsCommandPaletteProcess(uint processId)
    {
        try
        {
            using var process = Process.GetProcessById((int)processId);
            var name = process.ProcessName;
            return name.Contains("CommandPalette", StringComparison.OrdinalIgnoreCase) ||
                   name.Contains("CmdPal", StringComparison.OrdinalIgnoreCase);
        }
        catch (ArgumentException)
        {
            return true;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
        catch (Win32Exception)
        {
            return true;
        }
    }
}
