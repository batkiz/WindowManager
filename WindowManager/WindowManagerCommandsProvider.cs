using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using WindowManager.Commands;
using WindowManager.Settings;
using WindowManager.Windowing;

namespace WindowManager;

public sealed partial class WindowManagerCommandsProvider : CommandProvider
{
    private const string WindowGlyph = "\uE8A7";
    private const string MonitorGlyph = "\uE7F4";
    private readonly ICommandItem[] _commands;
    private readonly SettingsManager _settings = new();

    public WindowManagerCommandsProvider()
    {
        Id = "com.batkiz.windowmanager";
        DisplayName = "Window Manager";
        Icon = new IconInfo(WindowGlyph);

        var windows = new WindowService(() => _settings.RememberPreviousBounds);
        _commands =
        [
            Item("almost-max", "Almost Max", "Center with a configurable size or margin", WindowGlyph, () => windows.MoveForegroundAlmostMax(_settings.AlmostMaxMargin), true),
            Item("reasonable-size", "Reasonable Size", "Center at a configurable size capped at 1025 × 900 DIPs", WindowGlyph, () => windows.ReasonableSize(_settings.ReasonablePercentage), true),
            Item("center", "Center Window", "Center without changing the window size", WindowGlyph, windows.CenterForeground),
            Item("size-80", "Size 80", "Set width and height to 80% of the work area", WindowGlyph, () => windows.ResizeForeground(80)),
            Item("size-60", "Size 60", "Set width and height to 60% of the work area", WindowGlyph, () => windows.ResizeForeground(60)),
            Item("left-half", "Left Half", "Move to the left half of the current display", "\uE76B", () => windows.MoveForeground(WindowLayouts.LeftHalf)),
            Item("right-half", "Right Half", "Move to the right half of the current display", "\uE76C", () => windows.MoveForeground(WindowLayouts.RightHalf)),
            Item("top-half", "Top Half", "Move to the top half of the current display", "\uE74A", () => windows.MoveForeground(WindowLayouts.TopHalf)),
            Item("bottom-half", "Bottom Half", "Move to the bottom half of the current display", "\uE74B", () => windows.MoveForeground(WindowLayouts.BottomHalf)),
            Item("top-left", "Top Left", "Move to the top-left quarter", WindowGlyph, () => windows.MoveForeground(WindowLayouts.TopLeft)),
            Item("top-right", "Top Right", "Move to the top-right quarter", WindowGlyph, () => windows.MoveForeground(WindowLayouts.TopRight)),
            Item("bottom-left", "Bottom Left", "Move to the bottom-left quarter", WindowGlyph, () => windows.MoveForeground(WindowLayouts.BottomLeft)),
            Item("bottom-right", "Bottom Right", "Move to the bottom-right quarter", WindowGlyph, () => windows.MoveForeground(WindowLayouts.BottomRight)),
            Item("next-display", "Move to Next Display", "Preserve relative size and position", MonitorGlyph, () => windows.MoveForegroundToAdjacentMonitor(1)),
            Item("previous-display", "Move to Previous Display", "Preserve relative size and position", MonitorGlyph, () => windows.MoveForegroundToAdjacentMonitor(-1)),
            Item("restore-bounds", "Restore Previous Bounds", "Toggle the focused window between its last two bounds", "\uE777", windows.RestorePreviousBounds),
        ];

        Settings = _settings.Settings;
    }

    public override ICommandItem[] TopLevelCommands() => _commands;

    private CommandItem Item(string id, string title, string subtitle, string glyph, Func<bool> action, bool showSettings = false)
    {
        var item = new CommandItem(new WindowCommand(id, title, glyph, action))
        {
            Title = title,
            Subtitle = subtitle,
        };

        if (showSettings)
        {
            item.MoreCommands = [new CommandContextItem(_settings.Settings.SettingsPage)];
        }

        return item;
    }
}
