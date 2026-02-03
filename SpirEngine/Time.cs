using System.Diagnostics;

namespace SpirEngine;

public class Time : ISystem
{
    /// <summary>
    /// Unscaled time in seconds since the last frame
    /// </summary>
    public static float UnscaledDeltaTime { get; private set; }
    /// <summary>
    /// Scaled by <see cref="TimeScale"/> time in seconds since the last frame
    /// </summary>
    public static float DeltaTime { get; private set; }
    /// <summary>
    /// Scale of time. Affects <see cref="DeltaTime"/>
    /// </summary>
    public static float TimeScale { get; set; } = 1;

    internal static double CurrentFrameTime => _stopwatch.Elapsed.TotalSeconds - _previousTime;

    private static Stopwatch _stopwatch;
    private static double _previousTime;

    static Time()
    {
        _stopwatch = Stopwatch.StartNew();
        _previousTime = _stopwatch.Elapsed.TotalSeconds;
    }

    public void Update()
    {
        var currentTime = _stopwatch.Elapsed.TotalSeconds;
        UnscaledDeltaTime = (float)(currentTime - _previousTime);
        DeltaTime = UnscaledDeltaTime * TimeScale;
        _previousTime = currentTime;
    }

    public void Initialize() { }
    public void Render() { }
}
