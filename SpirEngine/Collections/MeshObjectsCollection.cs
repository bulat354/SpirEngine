using Newtonsoft.Json.Linq;
using SpirEngine.Components;
using System.Numerics;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal class MeshObjectsCollection
    : ObjectsCollection<MeshComponent, MeshObjectStruct>
{
    private readonly Dictionary<Guid, int> _usedMeshes;
    private readonly MeshesCollection _meshesCollection;

    internal MeshesCollection MeshesCollection => _meshesCollection;

    public MeshObjectsCollection(GraphicsDevice device)
        : base(device, "MeshObjectsBuffer", ProgramSettings.MeshObjectsCapacity)
    {
        _usedMeshes = new Dictionary<Guid, int>(ProgramSettings.MeshesCapacity);
        _meshesCollection = new MeshesCollection(device);
    }

    protected override MeshObjectStruct ConvertToStruct(MeshComponent value) => new MeshObjectStruct
    {
        WorldToObject = value.GameObject.Transform.WorldToObjectMatrix,
        ObjectToWorld = value.GameObject.Transform.ObjectToWorldMatrix,
        MeshIndex = _meshesCollection.GetMeshOffset(value.Mesh),
    };

    public override void Add(MeshComponent value)
    {
        base.Add(value);
        if (_usedMeshes.TryGetValue(value.Mesh.InstanceId, out var count))
        {
            _usedMeshes[value.Mesh.InstanceId] = count + 1;
        }
        else
        {
            _usedMeshes[value.Mesh.InstanceId] = 1;
            _meshesCollection.Add(value.Mesh);
        }
    }

    public override MeshComponent Remove(Guid id)
    {
        var value = base.Remove(id);
        if (!_usedMeshes.TryGetValue(value.Mesh.InstanceId, out var count)) return value;
        if (count == 0)
        {
            _usedMeshes.Remove(value.Mesh.InstanceId);
            _meshesCollection.Remove(value.Mesh);
        }
        else
        {
            _usedMeshes[value.Mesh.InstanceId] = count - 1;
        }
        return value;
    }

    public override void Clear()
    {
        base.Clear();
        _usedMeshes.Clear();
        _meshesCollection.Clear();
    }

    public override void Dispose()
    {
        base.Dispose();
        _meshesCollection.Dispose();
    }

    public new void Sync()
    {
        base.Sync();
        _meshesCollection.Sync();
    }
}

[StructLayout(LayoutKind.Sequential)]
internal struct MeshObjectStruct
{
    public Matrix4x4 WorldToObject;
    public Matrix4x4 ObjectToWorld;
    public uint MeshIndex;
    public Vector3 _pad0;
}
