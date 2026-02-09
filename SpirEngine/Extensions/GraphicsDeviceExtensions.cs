using Veldrid;
using Vortice.Mathematics;

namespace SpirEngine.Extensions;

public static class GraphicsDeviceExtensions
{
    public static DeviceBuffer CreateBuffer(this GraphicsDevice device, uint sizeInBytes, BufferUsage usage)
        => device.ResourceFactory.CreateBuffer(new BufferDescription(sizeInBytes, usage));
    public static DeviceBuffer CreateBuffer(this GraphicsDevice device, uint sizeInBytes, BufferUsage usage, uint structureByteStride)
        => device.ResourceFactory.CreateBuffer(new BufferDescription(sizeInBytes, usage, structureByteStride));
    public static DeviceBuffer CreateBuffer(this GraphicsDevice device, uint sizeInBytes, BufferUsage usage, uint structureByteStride, bool rawBuffer)
        => device.ResourceFactory.CreateBuffer(new BufferDescription(sizeInBytes, usage, structureByteStride, rawBuffer));

    public static ResourceLayout CreateResourceLayout(this GraphicsDevice device, params ResourceLayoutElementDescription[] elements)
        => device.ResourceFactory.CreateResourceLayout(new ResourceLayoutDescription(elements));
    public static ResourceSet CreateResourceSet(this GraphicsDevice device, ResourceLayout layout, params BindableResource[] resources)
        => device.ResourceFactory.CreateResourceSet(new ResourceSetDescription(layout, resources));

    public static Pipeline CreateComputePipeline(this GraphicsDevice device, Shader computeShader, ResourceLayout resourceLayout, UInt3 threadGroupSize)
        => device.ResourceFactory.CreateComputePipeline(new ComputePipelineDescription(computeShader, resourceLayout, threadGroupSize.X, threadGroupSize.Y, threadGroupSize.Z));
    public static Pipeline CreateComputePipeline(this GraphicsDevice device, Shader computeShader, ResourceLayout[] resourceLayouts, UInt3 threadGroupSize)
        => device.ResourceFactory.CreateComputePipeline(new ComputePipelineDescription(computeShader, resourceLayouts, threadGroupSize.X, threadGroupSize.Y, threadGroupSize.Z));

    public static Pipeline CreateComputePipeline(this GraphicsDevice device, Shader computeShader, ResourceLayout resourceLayout, uint threadGroupSizeX, uint threadGroupSizeY, uint threadGroupSizeZ)
        => device.ResourceFactory.CreateComputePipeline(new ComputePipelineDescription(computeShader, resourceLayout, threadGroupSizeX, threadGroupSizeY, threadGroupSizeZ));
    public static Pipeline CreateComputePipeline(this GraphicsDevice device, Shader computeShader, ResourceLayout[] resourceLayouts, uint threadGroupSizeX, uint threadGroupSizeY, uint threadGroupSizeZ)
        => device.ResourceFactory.CreateComputePipeline(new ComputePipelineDescription(computeShader, resourceLayouts, threadGroupSizeX, threadGroupSizeY, threadGroupSizeZ));
}
