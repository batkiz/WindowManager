namespace WindowManager.Windowing;

internal static class WindowLayouts
{
    public static readonly LayoutRect LeftHalf = new(0, 0, 0.5, 1);
    public static readonly LayoutRect RightHalf = new(0.5, 0, 0.5, 1);
    public static readonly LayoutRect TopHalf = new(0, 0, 1, 0.5);
    public static readonly LayoutRect BottomHalf = new(0, 0.5, 1, 0.5);
    public static readonly LayoutRect TopLeft = new(0, 0, 0.5, 0.5);
    public static readonly LayoutRect TopRight = new(0.5, 0, 0.5, 0.5);
    public static readonly LayoutRect BottomLeft = new(0, 0.5, 0.5, 0.5);
    public static readonly LayoutRect BottomRight = new(0.5, 0.5, 0.5, 0.5);

    public static PixelRect AlmostMax(PixelRect workArea, string setting)
    {
        var value = setting.Trim();
        if (value.EndsWith('%') && int.TryParse(value.AsSpan(0, value.Length - 1), out var percentage))
        {
            return Size(workArea, percentage);
        }

        return int.TryParse(value, out var margin)
            ? AlmostMax(workArea, Math.Clamp(margin, 0, 500))
            : Size(workArea, 90);
    }

    public static PixelRect ReasonableSize(PixelRect workArea, int percentage, uint dpi)
    {
        var size = Size(workArea, percentage);
        var scale = dpi / 96d;
        var width = Math.Min(size.Width, (int)Math.Round(1025 * scale));
        var height = Math.Min(size.Height, (int)Math.Round(900 * scale));
        return Center(new PixelRect(0, 0, width, height), workArea);
    }

    public static PixelRect AlmostMax(PixelRect workArea, int margin)
    {
        var safeMargin = Math.Clamp(margin, 0, Math.Max(0, Math.Min(workArea.Width, workArea.Height) / 2 - 1));
        return new PixelRect(
            workArea.Left + safeMargin,
            workArea.Top + safeMargin,
            Math.Max(1, workArea.Width - (safeMargin * 2)),
            Math.Max(1, workArea.Height - (safeMargin * 2)));
    }

    public static PixelRect Center(PixelRect bounds, PixelRect workArea)
    {
        var width = Math.Min(Math.Max(1, bounds.Width), workArea.Width);
        var height = Math.Min(Math.Max(1, bounds.Height), workArea.Height);
        return new PixelRect(
            workArea.Left + ((workArea.Width - width) / 2),
            workArea.Top + ((workArea.Height - height) / 2),
            width,
            height);
    }

    public static PixelRect Size(PixelRect workArea, int percentage)
    {
        var scale = Math.Clamp(percentage, 1, 100) / 100d;
        var offset = (1d - scale) / 2d;
        return new LayoutRect(offset, offset, scale, scale).Calculate(workArea);
    }

    public static PixelRect MapToMonitor(PixelRect bounds, PixelRect sourceWorkArea, PixelRect targetWorkArea)
    {
        var mapped = LayoutRect.FromPixels(bounds, sourceWorkArea).Calculate(targetWorkArea);
        return ClampTo(mapped, targetWorkArea);
    }

    internal static PixelRect ClampTo(PixelRect bounds, PixelRect area)
    {
        var width = Math.Min(Math.Max(1, bounds.Width), area.Width);
        var height = Math.Min(Math.Max(1, bounds.Height), area.Height);
        var left = Math.Clamp(bounds.Left, area.Left, area.Right - width);
        var top = Math.Clamp(bounds.Top, area.Top, area.Bottom - height);
        return new PixelRect(left, top, width, height);
    }
}
