namespace WindowManager.Windowing;

internal readonly record struct LayoutRect(double X, double Y, double Width, double Height)
{
    public PixelRect Calculate(PixelRect workArea)
    {
        Validate();

        var left = workArea.Left + Round(workArea.Width * X);
        var top = workArea.Top + Round(workArea.Height * Y);
        var right = workArea.Left + Round(workArea.Width * (X + Width));
        var bottom = workArea.Top + Round(workArea.Height * (Y + Height));

        return new PixelRect(left, top, Math.Max(1, right - left), Math.Max(1, bottom - top));
    }

    public static LayoutRect FromPixels(PixelRect bounds, PixelRect workArea)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(workArea.Width, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(workArea.Height, 0);

        return new LayoutRect(
            (double)(bounds.Left - workArea.Left) / workArea.Width,
            (double)(bounds.Top - workArea.Top) / workArea.Height,
            (double)bounds.Width / workArea.Width,
            (double)bounds.Height / workArea.Height);
    }

    private static int Round(double value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);

    private void Validate()
    {
        if (!double.IsFinite(X) || !double.IsFinite(Y) ||
            !double.IsFinite(Width) || !double.IsFinite(Height) ||
            Width <= 0 || Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(LayoutRect));
        }
    }
}
