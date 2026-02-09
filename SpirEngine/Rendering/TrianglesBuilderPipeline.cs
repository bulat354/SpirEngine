using Vortice.Mathematics;

namespace SpirEngine.Rendering;

internal class TrianglesBuilderPipeline : ComputeShaderPipeline
{
    private const uint groupSize = 256;

    public TrianglesBuilderPipeline()
        : base("Assets/Shaders/triangles.spv", new UInt3(groupSize, 1, 1))
    {
    }

    protected override UInt3 GroupSize => new UInt3(triangleGroupsCount, 1, 1);

    private uint trianglesCount = 0;
    private uint triangleGroupsCount = 1;

    public uint TrianglesCount
    {
        get => trianglesCount;
        set
        {
            trianglesCount = value;
            triangleGroupsCount = (value + groupSize - 1) / groupSize;
        }
    }
}
