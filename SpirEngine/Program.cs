using SpirEngine.Scene;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.SPIRV;
using Veldrid.StartupUtilities;

namespace SpirEngine;

internal class Program
{
    private static Sdl2Window _window;
    private static GraphicsDevice _graphicsDevice;
    private static CommandList _commandList;
    private static Shader[] _shaders;
    private static Pipeline _pipeline;

    private static DeviceBuffer _vertexBuffer;
    private static DeviceBuffer _indexBuffer;

    private static bool _running;

    public static void Close()
    {
        _running = false;
    }

    private static void CreateResources()
    {
        // Factory to create resources
        ResourceFactory factory = _graphicsDevice.ResourceFactory;

        // Screen
        Vector2[] quadVertices =
        [
            new Vector2(-1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-1f, -1f),
            new Vector2(1f, -1f),
        ];
        ushort[] quadIndices = { 0, 1, 2, 3 };

        // Creating buffers
        _vertexBuffer = factory.CreateBuffer(new BufferDescription(4 * sizeof(float) * 2, BufferUsage.VertexBuffer));
        _indexBuffer = factory.CreateBuffer(new BufferDescription(4 * sizeof(ushort), BufferUsage.IndexBuffer));

        // Updating buffers
        _graphicsDevice.UpdateBuffer(_vertexBuffer, 0, quadVertices);
        _graphicsDevice.UpdateBuffer(_indexBuffer, 0, quadIndices);

        // Create the VertexLayoutDescription to use later in pipeline
        VertexLayoutDescription vertexLayout = new VertexLayoutDescription(
            new VertexElementDescription("Position", VertexElementSemantic.TextureCoordinate, VertexElementFormat.Float2)
        );

        // Load shaders
        var vertBytes = File.ReadAllBytes("Assets/Shaders/vert.spv");
        var fragBytes = File.ReadAllBytes("Assets/Shaders/frag.spv");
        ShaderDescription vertexShaderDesc = new ShaderDescription(
            ShaderStages.Vertex,
            vertBytes,
            "main");
        ShaderDescription fragmentShaderDesc = new ShaderDescription(
            ShaderStages.Fragment,
            fragBytes,
            "main");
        _shaders = factory.CreateFromSpirv(vertexShaderDesc, fragmentShaderDesc);

        // Initializing scene manager
        SceneManager.Initialize(_graphicsDevice, SceneData.GetDefaultScene());

        // Create pipeline
        GraphicsPipelineDescription pipelineDescription = new GraphicsPipelineDescription();

        // We only have single output texture, so new results completely overwrites the existing data
        pipelineDescription.BlendState = BlendStateDescription.SingleOverrideBlend;

        // Depth settings
        pipelineDescription.DepthStencilState = new DepthStencilStateDescription(
            depthTestEnabled: true,
            depthWriteEnabled: true,
            comparisonKind: ComparisonKind.LessEqual);

        // Rasterizer settings
        pipelineDescription.RasterizerState = new RasterizerStateDescription(
            cullMode: FaceCullMode.Back,
            fillMode: PolygonFillMode.Solid,
            frontFace: FrontFace.Clockwise,
            depthClipEnabled: true,
            scissorTestEnabled: false);
        pipelineDescription.PrimitiveTopology = PrimitiveTopology.TriangleStrip;
        pipelineDescription.ResourceLayouts = SceneManager.GetLayouts();
        pipelineDescription.ShaderSet = new ShaderSetDescription(
            vertexLayouts: [vertexLayout],
            shaders: _shaders);
        pipelineDescription.Outputs = _graphicsDevice.SwapchainFramebuffer.OutputDescription;

        _pipeline = factory.CreateGraphicsPipeline(pipelineDescription);

        // Create command list so we can execute graphic commands
        _commandList = factory.CreateCommandList();
        _running = true;
    }

    private static void Update()
    {
        SceneManager.OnUpdate(_window.Bounds.Height / _window.Bounds.Width);
    }

    private static void Draw()
    {
        // Draw quad
        _commandList.SetVertexBuffer(0, _vertexBuffer);
        _commandList.SetIndexBuffer(_indexBuffer, IndexFormat.UInt16);
        _commandList.SetPipeline(_pipeline);

        SceneManager.OnDraw();

        _commandList.DrawIndexed(
            indexCount: 4,
            instanceCount: 1,
            indexStart: 0,
            vertexOffset: 0,
            instanceStart: 0);
    }

    static void Main(string[] args)
    {
        WindowCreateInfo windowCI = new WindowCreateInfo()
        {
            X = 100,
            Y = 100,
            WindowWidth = 960,
            WindowHeight = 540,
            WindowTitle = "Veldrid Tutorial"
        };
        _window = VeldridStartup.CreateWindow(ref windowCI);

        GraphicsDeviceOptions options = new GraphicsDeviceOptions
        {
            PreferStandardClipSpaceYDirection = true,
            PreferDepthRangeZeroToOne = true
        };
        _graphicsDevice = VeldridStartup.CreateGraphicsDevice(_window, options);

        CreateResources();
        while (_running)
        {
            var input = _window.PumpEvents();
            if (!_window.Exists)
            {
                _running = false;
                break;
            }

            // Update frame
            Time.Update();
            Input.Update(input);
            Update();

            // Draw frame
            _commandList.Begin();
            _commandList.SetFramebuffer(_graphicsDevice.SwapchainFramebuffer);
            _commandList.ClearColorTarget(0, RgbaFloat.Black);

            Draw();

            _commandList.End();
            _graphicsDevice.SubmitCommands(_commandList);
            _graphicsDevice.SwapBuffers();
        }

        DisposeResources();
    }

    private static void DisposeResources()
    {
        SceneManager.Dispose();
        _pipeline.Dispose();
        foreach (var shader in _shaders)
        {
            shader.Dispose();
        }
        _commandList.Dispose();
        _vertexBuffer.Dispose();
        _indexBuffer.Dispose();
        _graphicsDevice.Dispose();
    }
}
