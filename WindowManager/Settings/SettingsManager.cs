using Microsoft.CommandPalette.Extensions.Toolkit;

namespace WindowManager.Settings;

internal sealed partial class SettingsManager : JsonSettingsManager
{
    private const string Namespace = "WindowManager";

    private readonly TextSetting _almostMaxMargin = new(
        Namespaced(nameof(AlmostMaxMargin)),
        "Almost Max size",
        "Width and height as a percentage (1%-100%), or a margin in physical pixels (0-500).",
        "90%");

    private readonly TextSetting _reasonablePercentage = new(
        Namespaced(nameof(ReasonablePercentage)),
        "Reasonable Size percentage",
        "Percentage of each work-area dimension (1-100), capped at 1025 × 900 DIPs.",
        "60");

    private readonly ToggleSetting _rememberPreviousBounds = new(
        Namespaced(nameof(RememberPreviousBounds)),
        "Remember previous bounds",
        "Allows Restore Previous Bounds and makes it toggle between the last two sizes.",
        true);

    public string AlmostMaxMargin => _almostMaxMargin.Value ?? "90%";

    public int ReasonablePercentage => int.TryParse(_reasonablePercentage.Value?.Trim().TrimEnd('%'), out var value)
        ? Math.Clamp(value, 1, 100) : 60;

    public bool RememberPreviousBounds => _rememberPreviousBounds.Value;

    public SettingsManager()
    {
        FilePath = SettingsJsonPath();
        Settings.Add(_almostMaxMargin);
        Settings.Add(_reasonablePercentage);
        Settings.Add(_rememberPreviousBounds);
        LoadSettings();
        Settings.SettingsChanged += (_, _) => SaveSettings();
    }

    private static string Namespaced(string propertyName) => $"{Namespace}.{propertyName}";

    private static string SettingsJsonPath()
    {
        var directory = Utilities.BaseSettingsPath(Namespace);
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, "settings.json");
    }
}
