using WindowManager.Interop;

namespace WindowManager.Windowing;

internal sealed class WindowService
{
    private const uint PositionFlags = NativeMethods.SwpNoActivate | NativeMethods.SwpNoOwnerZOrder | NativeMethods.SwpNoZOrder;

    private readonly WindowTargetFinder _targetFinder = new();
    private readonly Dictionary<nint, PixelRect> _previousBounds = [];
    private readonly Func<bool> _rememberPreviousBounds;

    public WindowService(Func<bool> rememberPreviousBounds)
    {
        _rememberPreviousBounds = rememberPreviousBounds;
    }

    public bool MoveForeground(LayoutRect layout) => Transform((_, workArea) => layout.Calculate(workArea));

    public bool MoveForegroundAlmostMax(int margin) => Transform((_, workArea) => WindowLayouts.AlmostMax(workArea, margin));

    public bool CenterForeground() => Transform(WindowLayouts.Center);

    public bool ResizeForeground(int percentage) => Transform((_, workArea) => WindowLayouts.Size(workArea, percentage));

    public bool MoveForegroundToAdjacentMonitor(int direction)
    {
        var window = PrepareTarget();
        if (window == 0 || !TryGetBounds(window, out var bounds))
        {
            return false;
        }

        var source = MonitorService.GetWorkArea(window);
        var target = MonitorService.GetAdjacentWorkArea(window, direction);
        if (source == target)
        {
            return false;
        }

        Remember(window, bounds);
        return Move(window, WindowLayouts.MapToMonitor(bounds, source, target));
    }

    public bool RestorePreviousBounds()
    {
        var window = PrepareTarget();
        if (window == 0 || !_previousBounds.TryGetValue(window, out var previous) || !TryGetBounds(window, out var current))
        {
            return false;
        }

        if (!Move(window, previous))
        {
            return false;
        }

        _previousBounds[window] = current;
        return true;
    }

    private bool Transform(Func<PixelRect, PixelRect, PixelRect> calculate)
    {
        var window = PrepareTarget();
        if (window == 0 || !TryGetBounds(window, out var bounds))
        {
            return false;
        }

        var workArea = MonitorService.GetWorkArea(window);
        var target = calculate(bounds, workArea);
        Remember(window, bounds);
        return Move(window, target);
    }

    private nint PrepareTarget()
    {
        var window = _targetFinder.FindTarget();
        if (window != 0 && NativeMethods.IsZoomed(window))
        {
            _ = NativeMethods.ShowWindow(window, NativeMethods.SwRestore);
        }

        return window;
    }

    private void Remember(nint window, PixelRect bounds)
    {
        if (_rememberPreviousBounds())
        {
            _previousBounds[window] = bounds;
        }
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
