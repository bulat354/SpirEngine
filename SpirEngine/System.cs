using SpirEngine.Profiling;
using System.Diagnostics;
using System.Text;

namespace SpirEngine;

public interface ISystem
{
    /// <summary>
    /// Executes when graphics pipeline initializing. Dont use or reference any other systems at this point
    /// </summary>
    void Initialize();

    /// <summary>
    /// Executes every frame before frame render
    /// </summary>
    void Update();
    
    /// <summary>
    /// Executes on render main graphics pipeline and before draw call
    /// </summary>
    void Render();
}

public interface IExternalSystem : ISystem
{
    /// <summary>
    /// Executes after all initializations completed and before first frame
    /// </summary>
    void Start();
}

internal static class System
{
    private static List<ISystem> _systems = new();
    private static bool _initialized = false;

    public static void Use(ISystem system)
    {
        if (_initialized)
            throw new InvalidOperationException("Cant add system after app started");

        _systems.Add(system);
    }

    public static void Initialize(bool debugMode)
    {
        if (_initialized)
            throw new InvalidOperationException("Systems already initialized");

        foreach (var system in _systems)
        {
            system.Initialize();
        }
        _initialized = true;
    }

    public static void Start()
    {
        foreach (var system in _systems)
            if (system is IExternalSystem externalSystem)
                externalSystem.Start();
    }

    public static void Update()
    {
        foreach (var system in _systems)
        {
            var name = system.GetType().Name + ".Update";
            Profiler.Begin(name);
            system.Update();
            Profiler.End(name);
        }
    }

    public static void Render()
    {
        foreach (var system in _systems)
        {
            var name = system.GetType().Name + ".Render";
            Profiler.Begin(name);
            system.Render();
            Profiler.End(name);
        }
    }

    public static void Dispose()
    {
        foreach (var system in _systems)
        {
            if (system is IDisposable disposable)
                disposable.Dispose();
        }
    }
}
