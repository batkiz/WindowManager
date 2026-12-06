using WindowManager.Windowing;

namespace WindowManager.Windowing
{
    internal sealed class WindowTargetFinder
    {
        private readonly nint _target = 1;
        public nint FindTarget() => _target;
    }

    internal static class MonitorService
    {
        public static PixelRect GetWorkArea(nint window) => new(0, 0, 1920, 1080);
        public static PixelRect GetAdjacentWorkArea(nint window, int direction) => GetWorkArea(window);
    }
}

namespace WindowManager.Interop
{
    internal static class NativeMethods
    {
        public const uint SwpNoActivate = 16, SwpNoOwnerZOrder = 512, SwpNoZOrder = 4;
        public const uint SwRestore = 9, SwMaximize = 3, MonitorDefaultToNearest = 2;
        public static PixelRect Bounds = new(20, 40, 800, 600);
        public static bool Maximized = true;
        public static bool RejectMove;

        public static bool IsZoomed(nint window) => Maximized;
        public static void ShowWindow(nint window, uint command) => Maximized = command == SwMaximize;
        public static void GetWindowThreadProcessId(nint window, out uint pid) => pid = 42;
        public static nint MonitorFromWindow(nint window, uint flags) => 1;

        public static int GetDpiForMonitor(nint monitor, int type, out uint x, out uint y)
        {
            x = y = 96;
            return 0;
        }

        public static bool GetWindowRect(nint window, out (int Left, int Top, int Right, int Bottom) rect)
        {
            rect = (Bounds.Left, Bounds.Top, Bounds.Right, Bounds.Bottom);
            return true;
        }

        public static bool SetWindowPos(nint window, nint after, int x, int y, int width, int height, uint flags)
        {
            if (RejectMove)
            {
                return false;
            }

            Bounds = new(x, y, width, height);
            return true;
        }
    }
}
