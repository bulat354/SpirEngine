using System.Diagnostics;
using System.Text;

namespace SpirEngine;

public interface ISystem
{
    void Initialize();
    void Update();
    void Render();
}

public static class System
{
    private static List<ISystem> _systems = new();
    private static bool _initialized = false;

    public static void Use(ISystem system)
    {
        if (_initialized)
            throw new InvalidOperationException("Cant add system after app started");

        _systems.Add(system);
    }

    private static bool _debugMode = false;
    private static Stopwatch _stopwatch;
    private static double _previousTimeForFrame;
    private static double _previousTime;
    private static int _frame = 0;
    private static double[] _sumTime;

    internal static void Initialize(bool debugMode)
    {
        if (_initialized)
            throw new InvalidOperationException("Systems already initialized");

        _debugMode = debugMode;
        if (debugMode)
        {
            _stopwatch = Stopwatch.StartNew();
            _previousTime = _stopwatch.Elapsed.TotalMilliseconds;
            _sumTime = new double[_systems.Count];
        }

        foreach (var system in _systems)
        {
            system.Initialize();
        }
        _initialized = true;
    }

    internal static void Update()
    {
        UpdateTime();

        for (int i = 0; i < _systems.Count; i++)
        {
            _systems[i].Update();
            UpdateTime(i);
        }
    }

    internal static void Render()
    {
        foreach (var system in _systems)
            system.Render();
    }

    private static void UpdateTime()
    {
        if (!_debugMode) return;

        var currentTime = _stopwatch.Elapsed.TotalMilliseconds;
        if (currentTime - _previousTime >= 1)
        {
            _frame = 0;
            Console.WriteLine();
            Console.WriteLine("[DEBUG]\t[SYSTEM]\tFrame time for each system:");
            var namesLine = new StringBuilder("//  ");
            var timesLine = new StringBuilder("//  ");
            for (int i = 0; i < _sumTime.Length; i++)
            {
                var name = _systems[i].GetType().Name;
                var time = (_sumTime[i] / _frame).ToString("D2");
                var requiredLength = int.Max(name.Length, time.Length) + 2;

                namesLine.Append(name);
                namesLine.Append(new string('-', requiredLength - name.Length));
                namesLine.Append("//  ");

                timesLine.Append(time);
                timesLine.Append(new string('-', requiredLength - time.Length));
                timesLine.Append("//  ");

                _sumTime[i] = 0;
            }
            Console.WriteLine(namesLine);
            Console.WriteLine(timesLine);
            Console.WriteLine();
            _previousTime = currentTime;
        }
        _previousTimeForFrame = currentTime;
        _frame++;
    }

    private static void UpdateTime(int systemIndex)
    {
        if (!_debugMode) return;

        var currentTime = _stopwatch.Elapsed.TotalMilliseconds;
        var deltaTime = currentTime - _previousTimeForFrame;
        _sumTime[systemIndex] += deltaTime;
        _previousTimeForFrame = currentTime;
    }

    internal static void Dispose()
    {
        foreach (var system in _systems)
        {
            if (system is IDisposable disposable)
                disposable.Dispose();
        }
    }
}
