using SpirEngine.Extensions;
using Veldrid;
using Veldrid.SPIRV;
using Vortice.Mathematics;

namespace SpirEngine.Rendering;

public abstract class ComputeShaderPipeline : ShaderPipeline
{
    private readonly string _shaderPath;
    private readonly UInt3 _threadGroupSize;

    public ComputeShaderPipeline(string shaderPath, UInt3 threadGroupSize)
    {
        _shaderPath = shaderPath;
        _threadGroupSize = threadGroupSize;
    }

    protected override ShaderStages Stages => ShaderStages.Compute;

    protected override Shader[] LoadShaders()
        => [App.Factory.CreateFromSpirv(LoadShader(_shaderPath, Stages))];

    protected override Pipeline CreatePipeline()
        => App.GraphicsDevice.CreateComputePipeline(shaders[0], resourceLayouts, _threadGroupSize);

    protected abstract UInt3 GroupSize { get; }

    public override void Render()
    {
        App.CommandList.Begin();
        App.CommandList.SetPipeline(pipeline);
        SetResources();
        App.CommandList.Dispatch(GroupSize.X, GroupSize.Y, GroupSize.Z);
        App.CommandList.End();
        App.GraphicsDevice.SubmitCommands(App.CommandList, fence);
        App.GraphicsDevice.WaitForFence(fence);
        fence.Reset();
    }

    protected override void SetResourceSet(uint slot, ResourceSet rs) => App.CommandList.SetComputeResourceSet(slot, rs);
}
