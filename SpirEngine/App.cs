using SpirEngine.Mesh;
using SpirEngine.Rendering;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.SPIRV;
using Veldrid.StartupUtilities;

namespace SpirEngine;

public static partial class App
{
    private static Sdl2Window _window;
    private static GraphicsDevice _graphicsDevice;
    private static CommandList _commandList;
    private static Shader[] _shaders;
    private static Pipeline _pipeline;
    private static ResourceFactory _factory;

    private static DeviceBuffer _vertexBuffer;
    private static DeviceBuffer _indexBuffer;
    private static VertexLayoutDescription _vertexLayout;

    internal static GraphicsDevice GraphicsDevice => _graphicsDevice;
    internal static CommandList CommandList => _commandList;

    internal static InputSnapshot InputSnapshot { get; private set; }

    private static bool _running;
    private static double _minFrameTime = 0;

    public static void Close()
    {
        _running = false;
    }

    public static void Run(AppSettings settings)
    {
        if (_running)
        {
            Console.WriteLine("[WARNING]\tApp is already running");
            return;
        }

        try
        {
            RunInternal(settings);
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

    private static void RunInternal(AppSettings settings, params ISystem[] systems)
    {
        _running = true;

        var windowCI = settings.GetWindowCreateInfo();
        _window = VeldridStartup.CreateWindow(windowCI);

        var options = settings.GetGraphicsDeviceOptions();
        _graphicsDevice = VeldridStartup.CreateGraphicsDevice(_window, options);

        // First update time
        System.Use(new Time());

        // Then time/input related data
        System.Use(new FpsCounter());
        System.Use(new Input());

        // Then transform, gameobjects, custom systems
        System.Use(new TransformUndirtySystem());
        System.Use(new GameObjectsSystem());
        foreach (var system in systems)
            System.Use(system);

        // Then meshes and meshed objects
        System.Use(new Meshes());
        System.Use(new MeshObjects());

        // Last update buffers
        System.Use(new BufferSystem());

        CreateResources(settings);
        while (_running)
        {
            InputSnapshot = _window.PumpEvents();
            if (!_window.Exists)
            {
                _running = false;
                break;
            }

            System.Update();
            SetTitle($"Main Window (FPS: {FpsCounter.FPS})");

            _commandList.Begin();
            _commandList.SetFramebuffer(_graphicsDevice.SwapchainFramebuffer);
            _commandList.ClearColorTarget(0, RgbaFloat.Black);

            _commandList.SetVertexBuffer(0, _vertexBuffer);
            _commandList.SetIndexBuffer(_indexBuffer, IndexFormat.UInt16);
            _commandList.SetPipeline(_pipeline);

            System.Render();

            _commandList.DrawIndexed(
                indexCount: 4,
                instanceCount: 1,
                indexStart: 0,
                vertexOffset: 0,
                instanceStart: 0);

            _commandList.End();
            _graphicsDevice.SubmitCommands(_commandList);
            _graphicsDevice.SwapBuffers();

            if (_minFrameTime <= 0) continue;

            var frameTime = Time.CurrentFrameTime;
            if (frameTime > _minFrameTime)
                Thread.Sleep((int)(_minFrameTime - frameTime) * 1000);
        }
    }

    private static void CreateResources(AppSettings settings)
    {
        _factory = _graphicsDevice.ResourceFactory;

        CreateVertexBuffers();
        LoadShaders();

        System.Initialize(settings.DebugMode);

        CreatePipeline(settings);

        _commandList = _factory.CreateCommandList();
    }

    private static void CreateVertexBuffers()
    {
        Vector2[] quadVertices =
        [
            new Vector2(-1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-1f, -1f),
            new Vector2(1f, -1f),
        ];
        ushort[] quadIndices = { 0, 1, 2, 3 };

        _vertexBuffer = _factory.CreateBuffer(new BufferDescription(4 * sizeof(float) * 2, BufferUsage.VertexBuffer));
        _indexBuffer = _factory.CreateBuffer(new BufferDescription(4 * sizeof(ushort), BufferUsage.IndexBuffer));

        _graphicsDevice.UpdateBuffer(_vertexBuffer, 0, quadVertices);
        _graphicsDevice.UpdateBuffer(_indexBuffer, 0, quadIndices);

        _vertexLayout = new VertexLayoutDescription(
            new VertexElementDescription("Position", VertexElementSemantic.TextureCoordinate, VertexElementFormat.Float2)
        );
    }

    private static void LoadShaders()
    {
        var vertBytes = File.ReadAllBytes("Assets/Shaders/vert.spv");
        var fragBytes = File.ReadAllBytes("Assets/Shaders/frag.spv");
        var vertexShaderDesc = new ShaderDescription(
            ShaderStages.Vertex,
            vertBytes,
            "main");
        var fragmentShaderDesc = new ShaderDescription(
            ShaderStages.Fragment,
            fragBytes,
            "main");
        _shaders = _factory.CreateFromSpirv(vertexShaderDesc, fragmentShaderDesc);
    }

    private static void CreatePipeline(AppSettings settings)
    {
        var pipelineDescription = new GraphicsPipelineDescription();

        pipelineDescription.DepthStencilState = new DepthStencilStateDescription(
            depthTestEnabled: false,
            depthWriteEnabled: false,
            comparisonKind: ComparisonKind.LessEqual);
        
        pipelineDescription.RasterizerState = new RasterizerStateDescription(
            cullMode: FaceCullMode.Back,
            fillMode: PolygonFillMode.Solid,
            frontFace: FrontFace.Clockwise,
            depthClipEnabled: true,
            scissorTestEnabled: false);
        pipelineDescription.PrimitiveTopology = PrimitiveTopology.TriangleStrip;
        pipelineDescription.ResourceLayouts = Rendering.ShaderBuffer.ResourceLayouts;
        pipelineDescription.ShaderSet = new ShaderSetDescription(
            vertexLayouts: [_vertexLayout],
            shaders: _shaders);
        pipelineDescription.Outputs = _graphicsDevice.SwapchainFramebuffer.OutputDescription;

        _pipeline = _factory.CreateGraphicsPipeline(pipelineDescription);
    }

    private static void Dispose()
    {
        System.Dispose();
        _pipeline?.Dispose();
        if (_shaders != null)
            foreach (var shader in _shaders)
                shader.Dispose();
        _commandList?.Dispose();
        _vertexBuffer?.Dispose();
        _indexBuffer?.Dispose();
        _graphicsDevice?.Dispose();
    }
}
