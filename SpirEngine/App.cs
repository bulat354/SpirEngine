using SpirEngine.Mesh;
using SpirEngine.Profiling;
using SpirEngine.Rendering;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.StartupUtilities;

namespace SpirEngine;

public static partial class App
{
    private static MainPipeline _pipeline;

    internal static GraphicsDevice GraphicsDevice { get; private set; }
    internal static ResourceFactory Factory { get; private set; }
    internal static CommandList CommandList { get; private set; }
    internal static Sdl2Window Window { get; private set; }
    internal static AppSettings Settings { get; private set; }

    internal static InputSnapshot InputSnapshot { get; private set; }

    private static bool _running;
    private static double _minFrameTime = 0;

    public static void Close()
    {
        _running = false;
    }

    public static void CapFPS(int fps)
    {
        if (fps <= 0) _minFrameTime = 0;
        else _minFrameTime = 1.0 / fps;
    }

    public static void Run(AppSettings settings, params ISystem[] systems)
    {
        if (_running)
        {
            Console.WriteLine("[WARNING]\tApp is already running");
            return;
        }

        try
        {
            RunInternal(settings, systems);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
        }
        finally
        {
            _running = false;
            Dispose();
        }
    }

    private static void RunInternal(AppSettings settings, ISystem[] systems)
    {
        Settings = settings;
        _running = true;

        var windowCI = settings.GetWindowCreateInfo();
        Window = VeldridStartup.CreateWindow(windowCI);
        Window.KeyDown += InvokeKeyEvents;

        var options = settings.GetGraphicsDeviceOptions();
        GraphicsDevice = VeldridStartup.CreateVulkanGraphicsDevice(options, Window);

        // Time/input related data
        System.Use(new Input());
        System.Use(new Window());

        // Then transform, gameobjects, custom systems
        System.Use(new TransformUndirtySystem());
        System.Use(new GameObjectsSystem());
        foreach (var system in systems)
            System.Use(system);

        // Then meshes and meshed objects
        System.Use(new CameraSystem());
        System.Use(new Meshes());
        System.Use(new MeshObjects());

        CreateResources();

        // Some preparations before frames execution
        Time.Update();
        if (settings.DebugMode)
            Profiler.Enable();
        System.Start();

        while (_running)
        {
            Time.Update();
            Profiler.MarkFrame();

            Profiler.Begin("Total");
            Profiler.AddPadding();

            Profiler.Begin("WindowEvents");
            InputSnapshot = Window.PumpEvents();
            if (!Window.Exists)
            {
                _running = false;
                break;
            }
            Profiler.End("WindowEvents");
            Profiler.AddPadding();

            Profiler.Begin("Total.Update");
            System.Update();
            _pipeline.Update();
            Profiler.End("Total.Update");
            Profiler.AddPadding();

            Profiler.Begin("Total.Render");
            System.Render();
            _pipeline.Render();
            Profiler.End("Total.Render");
            Profiler.AddPadding();

            Profiler.Begin("FPS Cap");
            if (_minFrameTime > 0)
                WaitMinFrameTime();
            Profiler.End("FPS Cap");

            Profiler.End("Total");
        }
    }

    private static void WaitMinFrameTime()
    {
        var elapsed = Time.CurrentFrameTime;
        while (elapsed < _minFrameTime)
        {
            if (_minFrameTime - elapsed > 0.002)
                Thread.Sleep(1);
            else
                Thread.SpinWait(10);
            elapsed = Time.CurrentFrameTime;
        }
    }

    private static void InvokeKeyEvents(KeyEvent e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                Close();
                break;
        }
    }

    private static void CreateResources()
    {
        Factory = GraphicsDevice.ResourceFactory;

        _pipeline = new MainPipeline();

        System.Initialize(Settings.DebugMode);
        _pipeline.Initialize();

        CommandList = Factory.CreateCommandList();
    }

    public static void AddBuffer(ShaderBuffer buffer, int set, int binding)
        => _pipeline.AddBuffer(buffer, set, binding);

    public static BufferProperty<T> AddFrameDataProperty<T>() where T : unmanaged
        => _pipeline.AddFrameDataProperty<T>();

    private static void Dispose()
    {
        if (Window.Exists)
            Window?.Close();
        System.Dispose();

        _pipeline?.Dispose();

        CommandList?.Dispose();
        GraphicsDevice?.Dispose();
    }
}
