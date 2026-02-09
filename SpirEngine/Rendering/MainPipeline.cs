using SpirEngine.Extensions;
using System.Numerics;
using Veldrid;
using Veldrid.SPIRV;

namespace SpirEngine.Rendering;

internal class MainPipeline : ShaderPipeline
{
    private DeviceBuffer _vertexBuffer;
    private DeviceBuffer _indexBuffer;

    protected override ShaderStages Stages => ShaderStages.Fragment;

    protected override Shader[] LoadShaders() => App.Factory.CreateFromSpirv(
        LoadShader("Assets/Shaders/vert.spv", ShaderStages.Vertex),
        LoadShader("Assets/Shaders/frag.spv", ShaderStages.Fragment));

    protected override Pipeline CreatePipeline()
    {
        Vector2[] quadVertices =
        [
            new Vector2(-1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-1f, -1f),
            new Vector2(1f, -1f),
        ];
        ushort[] quadIndices = { 0, 1, 2, 3 };

        _vertexBuffer = App.GraphicsDevice.CreateBuffer((uint)quadVertices.Length * sizeof(float) * 2, BufferUsage.VertexBuffer);
        _indexBuffer = App.GraphicsDevice.CreateBuffer((uint)quadIndices.Length * sizeof(ushort), BufferUsage.IndexBuffer);

        App.GraphicsDevice.UpdateBuffer(_vertexBuffer, 0, quadVertices);
        App.GraphicsDevice.UpdateBuffer(_indexBuffer, 0, quadIndices);

        var vertexLayout = new VertexLayoutDescription(
            new VertexElementDescription("Position", VertexElementSemantic.TextureCoordinate, VertexElementFormat.Float2)
        );

        var pipelineDescription = new GraphicsPipelineDescription();
        pipelineDescription.BlendState = BlendStateDescription.SingleOverrideBlend;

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
        pipelineDescription.ResourceLayouts = resourceLayouts;
        pipelineDescription.ShaderSet = new ShaderSetDescription(
            vertexLayouts: [vertexLayout],
            shaders: shaders);
        pipelineDescription.Outputs = App.GraphicsDevice.SwapchainFramebuffer.OutputDescription;

        return App.Factory.CreateGraphicsPipeline(pipelineDescription);
    }

    public override void Render()
    {
        App.CommandList.Begin();
        App.CommandList.SetFramebuffer(App.GraphicsDevice.SwapchainFramebuffer);
        App.CommandList.ClearColorTarget(0, RgbaFloat.Black);

        App.CommandList.SetVertexBuffer(0, _vertexBuffer);
        App.CommandList.SetIndexBuffer(_indexBuffer, IndexFormat.UInt16);
        App.CommandList.SetPipeline(pipeline);

        SetResources();

        App.CommandList.DrawIndexed(4, 1, 0, 0, 0);
        App.CommandList.End();
        App.GraphicsDevice.SubmitCommands(App.CommandList);
        App.GraphicsDevice.SwapBuffers();
    }

    protected override void SetResourceSet(uint slot, ResourceSet rs) => App.CommandList.SetGraphicsResourceSet(slot, rs);

    public override void Dispose()
    {
        _vertexBuffer?.Dispose();
        _indexBuffer?.Dispose();

        base.Dispose();
    }
}
