using Microsoft.CommandPalette.Extensions.Toolkit;

namespace WindowManager.Settings;

internal sealed partial class SettingsManager : JsonSettingsManager
{
    private const string Namespace = "WindowManager";

    private readonly TextSetting _almostMaxMargin = new(
        Namespaced(nameof(AlmostMaxMargin)),
        "Almost Max margin",
        "Margin in physical pixels on every side (0-500).",
        "32");

    private readonly ToggleSetting _rememberPreviousBounds = new(
        Namespaced(nameof(RememberPreviousBounds)),
        "Remember previous bounds",
        "Allows Restore Previous Bounds and makes it toggle between the last two sizes.",
        true);

    public int AlmostMaxMargin => int.TryParse(_almostMaxMargin.Value, out var value) ? Math.Clamp(value, 0, 500) : 32;

    public bool RememberPreviousBounds => _rememberPreviousBounds.Value;

    public SettingsManager()
    {
        FilePath = SettingsJsonPath();
        Settings.Add(_almostMaxMargin);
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
