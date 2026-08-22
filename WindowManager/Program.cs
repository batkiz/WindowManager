using Microsoft.CommandPalette.Extensions;
using Shmuelie.WinRTServer;
using Shmuelie.WinRTServer.CsWinRT;

namespace WindowManager;

internal static class Program
{
    [MTAThread]
    public static void Main(string[] args)
    {
        if (args.Length == 0 || !string.Equals(args[0], "-RegisterProcessAsComServer", StringComparison.Ordinal))
        {
            return;
        }

        using ManualResetEvent disposed = new(false);
        var server = new ComServer();
        var extension = new WindowManagerExtension(disposed);
        server.RegisterClass<WindowManagerExtension, IExtension>(() => extension);
        server.Start();
        disposed.WaitOne();
        server.Stop();
        server.UnsafeDispose();
    }
}
