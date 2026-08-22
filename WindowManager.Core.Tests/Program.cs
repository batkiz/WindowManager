using WindowManager.Windowing;

var tests = new (string Name, Action Run)[]
{
    ("normalized layout uses monitor origin", NormalizedLayoutUsesMonitorOrigin),
    ("adjacent halves share an exact edge", AdjacentHalvesShareEdge),
    ("almost max applies margin", AlmostMaxAppliesMargin),
    ("almost max clamps excessive margin", AlmostMaxClampsExcessiveMargin),
    ("center preserves window size", CenterPreservesWindowSize),
    ("percentage size uses both work-area dimensions", PercentageSizeUsesBothWorkAreaDimensions),
    ("monitor mapping preserves relative geometry", MonitorMappingPreservesRelativeGeometry),
    ("monitor mapping clamps off-screen windows", MonitorMappingClampsOffScreenWindows),
};

foreach (var test in tests)
{
    test.Run();
    Console.WriteLine($"PASS {test.Name}");
}

static void NormalizedLayoutUsesMonitorOrigin()
{
    Equal(new PixelRect(-1920, 0, 960, 1040), WindowLayouts.LeftHalf.Calculate(new PixelRect(-1920, 0, 1920, 1040)));
}

static void AdjacentHalvesShareEdge()
{
    var work = new PixelRect(0, 0, 1919, 1080);
    var left = WindowLayouts.LeftHalf.Calculate(work);
    var right = WindowLayouts.RightHalf.Calculate(work);
    Equal(work.Width, left.Width + right.Width);
    Equal(left.Right, right.Left);
}

static void AlmostMaxAppliesMargin()
{
    Equal(new PixelRect(32, 32, 1856, 1016), WindowLayouts.AlmostMax(new PixelRect(0, 0, 1920, 1080), 32));
}

static void AlmostMaxClampsExcessiveMargin()
{
    Equal(new PixelRect(49, 49, 2, 2), WindowLayouts.AlmostMax(new PixelRect(0, 0, 100, 100), 500));
}

static void CenterPreservesWindowSize()
{
    Equal(new PixelRect(-1060, 320, 200, 400), WindowLayouts.Center(new PixelRect(0, 0, 200, 400), new PixelRect(-1920, 0, 1920, 1040)));
}

static void PercentageSizeUsesBothWorkAreaDimensions()
{
    var workArea = new PixelRect(-1920, 0, 1920, 1040);
    Equal(new PixelRect(-1728, 104, 1536, 832), WindowLayouts.Size(workArea, 80));
    Equal(new PixelRect(-1536, 208, 1152, 624), WindowLayouts.Size(workArea, 60));
}

static void MonitorMappingPreservesRelativeGeometry()
{
    var source = new PixelRect(0, 0, 1920, 1080);
    var target = new PixelRect(1920, 0, 2560, 1440);
    var bounds = new PixelRect(0, 0, 960, 1080);
    Equal(new PixelRect(1920, 0, 1280, 1440), WindowLayouts.MapToMonitor(bounds, source, target));
}

static void MonitorMappingClampsOffScreenWindows()
{
    var source = new PixelRect(0, 0, 1000, 1000);
    var target = new PixelRect(1000, 0, 500, 500);
    var bounds = new PixelRect(-100, -100, 1200, 1200);
    Equal(target, WindowLayouts.MapToMonitor(bounds, source, target));
}

static void Equal<T>(T expected, T actual)
    where T : IEquatable<T>
{
    if (!expected.Equals(actual))
    {
        throw new InvalidOperationException($"Expected {expected}, got {actual}");
    }
}
