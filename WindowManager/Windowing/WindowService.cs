using WindowManager.Interop;

namespace WindowManager.Windowing;

internal sealed class WindowService
{
    private const uint PositionFlags = NativeMethods.SwpNoActivate | NativeMethods.SwpNoOwnerZOrder | NativeMethods.SwpNoZOrder;

    private readonly WindowTargetFinder _targetFinder = new();
    private readonly Dictionary<nint, (uint ProcessId, PixelRect Bounds)> _previousBounds = [];
    private readonly Queue<nint> _historyOrder = new();
    private readonly Func<bool> _rememberPreviousBounds;

    public WindowService(Func<bool> rememberPreviousBounds)
    {
        _rememberPreviousBounds = rememberPreviousBounds;
    }

    public bool MoveForeground(LayoutRect layout) => Transform((_, workArea) => layout.Calculate(workArea));

    public bool MoveForegroundAlmostMax(string margin) => Transform((_, workArea) => WindowLayouts.AlmostMax(workArea, margin));

    public bool ReasonableSize(int percentage)
    {
        var window = _targetFinder.FindTarget();
        if (window == 0)
        {
            return false;
        }

        var workArea = MonitorService.GetWorkArea(window);
        var monitor = NativeMethods.MonitorFromWindow(window, NativeMethods.MonitorDefaultToNearest);
        if (NativeMethods.GetDpiForMonitor(monitor, 0, out var dpi, out _) != 0)
        {
            return false;
        }

        return Apply(window, _ => WindowLayouts.ReasonableSize(workArea, percentage, dpi));
    }

    public bool CenterForeground() => Transform(WindowLayouts.Center);

    public bool ResizeForeground(int percentage) => Transform((_, workArea) => WindowLayouts.Size(workArea, percentage));

    public bool MoveForegroundToAdjacentMonitor(int direction)
    {
        var window = _targetFinder.FindTarget();
        if (window == 0)
        {
            return false;
        }

        var source = MonitorService.GetWorkArea(window);
        var target = MonitorService.GetAdjacentWorkArea(window, direction);
        if (source == target)
        {
            return false;
        }

        return Apply(window, bounds => WindowLayouts.MapToMonitor(bounds, source, target));
    }

    public bool RestorePreviousBounds()
    {
        if (!_rememberPreviousBounds())
        {
            return false;
        }

        var window = _targetFinder.FindTarget();
        if (!_previousBounds.TryGetValue(window, out var previous))
        {
            return false;
        }

        NativeMethods.GetWindowThreadProcessId(window, out var processId);
        return previous.ProcessId == processId && Apply(window, _ => previous.Bounds);
    }

    private bool Transform(Func<PixelRect, PixelRect, PixelRect> calculate)
    {
        var window = _targetFinder.FindTarget();
        if (window == 0)
        {
            return false;
        }

        var workArea = MonitorService.GetWorkArea(window);
        return Apply(window, bounds => calculate(bounds, workArea));
    }

    private bool Apply(nint window, Func<PixelRect, PixelRect> calculate)
    {
        var wasMaximized = NativeMethods.IsZoomed(window);
        if (wasMaximized)
        {
            NativeMethods.ShowWindow(window, NativeMethods.SwRestore);
        }

        if (!TryGetBounds(window, out var before) || !Move(window, calculate(before)))
        {
            if (wasMaximized)
            {
                NativeMethods.ShowWindow(window, NativeMethods.SwMaximize);
            }

            return false;
        }

        if (_rememberPreviousBounds() && TryGetBounds(window, out var after) && after != before)
        {
            NativeMethods.GetWindowThreadProcessId(window, out var processId);
            if (processId != 0)
            {
                if (!_previousBounds.ContainsKey(window))
                {
                    if (_historyOrder.Count == 64)
                    {
                        _previousBounds.Remove(_historyOrder.Dequeue());
                    }

                    _historyOrder.Enqueue(window);
                }

                _previousBounds[window] = (processId, before);
            }
        }

        return true;
    }

    private static bool TryGetBounds(nint window, out PixelRect bounds)
    {
        if (!NativeMethods.GetWindowRect(window, out var rect))
        {
            bounds = default;
            return false;
        }

        bounds = new PixelRect(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
        return bounds.Width > 0 && bounds.Height > 0;
    }

    private static bool Move(nint window, PixelRect target) => NativeMethods.SetWindowPos(
        window,
        0,
        target.Left,
        target.Top,
        target.Width,
        target.Height,
        PositionFlags);
}
