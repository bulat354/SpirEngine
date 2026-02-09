using System.Runtime.InteropServices;
using System.Text;

namespace SpirEngine.Profiling;

internal record ProfileStats(double Avg, double Min, double Max, int Count);

internal class ProfileSection
{
    private double _sum = 0;
    private double _min = double.PositiveInfinity;
    private double _max = 0;
    private int _count = 0;
    private double _startTime = 0;

    public readonly string Name;
    public bool PaddingAfter;

    public ProfileSection(string name)
    {
        Name = name;
    }

    public void Start()
    {
        _startTime = Time.CurrentFrameTime;
    }

    public void Stop()
    {
        var elapsed = Time.CurrentFrameTime - _startTime;
        _sum += elapsed;
        _min = double.Min(elapsed, _min);
        _max = double.Max(elapsed, _max);
        _count++;
    }

    public void AddElapsed(double elapsed)
    {
        _sum += elapsed;
        _min = double.Min(elapsed, _min);
        _max = double.Max(elapsed, _max);
        _count++;
    }

    public ProfileStats GetStats()
    {
        if (_count == 0)
            return new ProfileStats(0, 0, 0, 0);

        return new ProfileStats(
            Avg: _sum * 1000 / _count,
            Min: _min * 1000,
            Max: _max * 1000,
            Count: _count
        );
    }

    public void Clear()
    {
        _sum = 0;
        _min = double.PositiveInfinity;
        _max = 0;
        _count = 0;
        PaddingAfter = false;
    }
}

public static class Profiler
{
    private static readonly List<ProfileSection> _currentFrameSections = new();
    private static readonly Dictionary<string, ProfileSection> _sections = new();
    private static readonly object _lock = new object();
    private static readonly double _printIntervalSeconds = 5.0;

    private static bool _enabled = false;
    private static int _frameCount = 0;
    private static double _totalTime = 0;

    private static ProfileSection GetSection(string name)
    {
        if (_sections.TryGetValue(name, out var value))
            return value;

        var section = new ProfileSection(name);
        _sections.Add(name, section);
        return section;
    }

    /// <summary>
    /// Start section profiling
    /// </summary>
    public static void Begin(string name)
    {
        if (!_enabled) return;

        lock (_lock)
        {
            var section = GetSection(name);
            section.Start();
            _currentFrameSections.Add(section);
        }
    }

    /// <summary>
    /// Stops section profiling
    /// </summary>
    public static void End(string name)
    {
        if (!_enabled) return;

        lock (_lock)
        {
            GetSection(name).Stop();
        }
    }

    /// <summary>
    /// Adds profile section time
    /// </summary>
    public static void AddManual(string name, double elapsed)
    {
        if (!_enabled) return;

        lock (_lock)
        {
            GetSection(name).AddElapsed(elapsed);
        }
    }

    /// <summary>
    /// Prints gap after last started section
    /// </summary>
    public static void AddPadding()
    {
        if (!_enabled) return;

        lock (_lock)
        {
            if (_currentFrameSections.Count == 0)
                return;

            _currentFrameSections[^1].PaddingAfter = true;
        }
    }

    /// <summary>
    /// Вызывать в конце каждого кадра
    /// </summary>
    public static void MarkFrame()
    {
        if (!_enabled) return;

        _frameCount++;

        _totalTime += Time.UnscaledDeltaTime;
        if (_totalTime >= _printIntervalSeconds)
        {
            PrintStats();
            ClearStats();
            _frameCount = 0;
            _totalTime = 0;
        }
    }

    private static void PrintStats()
    {
        lock (_lock)
        {
            double fps = _frameCount / _totalTime;

            var sb = new StringBuilder();
            sb.AppendLine();
            sb.AppendLine(new string('═', 79));
            sb.AppendLine($"  PIPELINE PROFILER | {_frameCount} frames | {fps:F1} FPS");
            sb.AppendLine(new string('─', 79));
            sb.AppendLine($"{"Section",-35} {"Avg",10} {"Min",10} {"Max",10} {"Count",7}");
            sb.AppendLine(new string('─', 79));

            foreach (var section in _sections.Values)
            {
                var stats = section.GetStats();
                sb.AppendLine($"{section.Name,-35} {stats.Avg,9:F2}ms {stats.Min,9:F2}ms " +
                              $"{stats.Max,9:F2}ms {stats.Count,7}");
                if (section.PaddingAfter)
                    sb.AppendLine();
            }

            sb.AppendLine(new string('═', 79));

            var linesCount = _sections.Count + 20;
            //if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && linesCount > Console.BufferHeight)
            //{
            //    Console.SetBufferSize(Console.BufferWidth, int.Max(Console.BufferHeight, linesCount));
            //}
            Console.WriteLine(sb.ToString());
        }
    }

    private static void ClearStats()
    {
        lock (_lock)
        {
            foreach (var section in _sections.Values)
            {
                section.Clear();
            }
            _currentFrameSections.Clear();
        }
    }

    internal static void Enable() => _enabled = true;
    internal static void Disable() => _enabled = false;
}
