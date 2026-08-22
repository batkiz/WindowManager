using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace WindowManager.Commands;

internal sealed partial class WindowCommand : InvokableCommand
{
    private readonly Func<bool> _action;

    public WindowCommand(string id, string name, string glyph, Func<bool> action)
    {
        Id = $"com.batkiz.windowmanager.{id}";
        Name = name;
        Icon = new IconInfo(glyph);
        _action = action;
    }

    public override ICommandResult Invoke()
    {
        try
        {
            return _action()
                ? CommandResult.Dismiss()
                : CommandResult.ShowToast("No eligible window was found, or Windows rejected the move.");
        }
        catch (Exception exception)
        {
            return CommandResult.ShowToast($"Window Manager could not complete the action: {exception.Message}");
        }
    }
}
