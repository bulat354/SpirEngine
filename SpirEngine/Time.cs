using System.Diagnostics;

namespace SpirEngine;

public static class Time
{
    public static float DeltaTime { get; private set; }
    public static float TimeScale { get; set; } = 1;

    private static Stopwatch _stopwatch;
    private static double _previousTime;

    static Time()
    {
        _stopwatch = Stopwatch.StartNew();
        _previousTime = _stopwatch.Elapsed.TotalMilliseconds;
    }

    internal static void Update()
    {
        var currentTime = _stopwatch.Elapsed.TotalMilliseconds;
        DeltaTime = (float)(currentTime - _previousTime) * TimeScale;
        _previousTime = currentTime;
    }
}
