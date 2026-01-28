namespace SpirEngine;

public static class ProgramSettings
{
    public static int MeshesCapacity { get; set; } = 64;

    public static uint VerticesBufferCapacity { get; set; } = 4096;
    public static uint IndicesBufferCapacity { get; set; } = 16384;
    public static uint NodesBufferCapacity { get; set; } = 2048;

    public static int MeshObjectsCapacity { get; set; } = 256;
}
