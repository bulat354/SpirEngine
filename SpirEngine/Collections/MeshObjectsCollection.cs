using SpirEngine.Components;
using System.Numerics;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal class MeshObjectsCollection
    : ObjectsCollection<MeshComponent, MeshObjectStruct, MeshObjectsContext>
{
    public MeshObjectsCollection(GraphicsDevice device, int initialCapacity = 256)
        : base(device, initialCapacity)
    {
    }

    protected override MeshObjectStruct ConvertToStruct(MeshComponent value, MeshObjectsContext ctx) => new MeshObjectStruct
    {
        WorldToObject = value.GameObject.Transform.WorldToObjectMatrix,
        ObjectToWorld = value.GameObject.Transform.ObjectToWorldMatrix,
        MeshIndex = ctx.Meshes.GetMeshOffset(value.Mesh),
    };
}

[StructLayout(LayoutKind.Sequential)]
internal struct MeshObjectStruct
{
    public Matrix4x4 WorldToObject;
    public Matrix4x4 ObjectToWorld;
    public uint MeshIndex;
    public Vector3 _pad0;
}

internal class MeshObjectsContext(MeshesCollection meshes)
{
    public MeshesCollection Meshes { get; set; } = meshes;
}
