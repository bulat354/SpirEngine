using SpirEngine.Extensions;
using SpirEngine.Rendering;
using System.Numerics;
using System.Runtime.InteropServices;

namespace SpirEngine.Mesh;

internal class MeshObjects : ISystem
{
    private static readonly List<MeshComponent> _meshes = new();
    private static MeshObjectStruct[] _structs;

    private static StructuredShaderBuffer<MeshObjectStruct> _buffer;
    private static BufferProperty<int> _countBuffer;

    internal static void Add(MeshComponent component) 
        => _meshes.Add(component);

    internal static void Remove(MeshComponent component)
        => _meshes.Remove(component);

    public void Initialize()
    {
        _buffer = new StructuredShaderBuffer<MeshObjectStruct>("MeshObjects", 256);
        _countBuffer = App.AddFrameDataProperty<int>();
        App.AddBuffer(_buffer, 2, 0);
    }

    public void Update()
    {
        var validMeshesCount = _meshes.Count(m => m.Mesh != null && m.ActiveInHierarchy);
        _countBuffer.WriteData(validMeshesCount);

        if (_structs == null)
            _structs = new MeshObjectStruct[int.Max(validMeshesCount * 2, (int)_buffer.Capacity)];
        if (_structs.Length < validMeshesCount)
        {
            var capacity = _structs.Length;
            while (capacity < validMeshesCount)
                capacity *= 2;
            _structs = new MeshObjectStruct[capacity];
        }
        _buffer.EnsureCapacity((uint)validMeshesCount);

        var i = 0;
        var startIndex = int.MaxValue;
        foreach (var mesh in _meshes)
        {
            if (mesh.Mesh == null || !mesh.ActiveInHierarchy) continue;

            var @struct = _structs[i];
            var dirty = mesh.Transform.isDirty ||
                        @struct.Id != mesh.Id ||
                        @struct.MeshTriangleIndex != mesh.Mesh.indexOffset ||
                        @struct.MeshTrianglesCount != (uint)mesh.Mesh.IndicesCount;

            if (dirty)
            {
                _structs[i] = new MeshObjectStruct
                {
                    Id = mesh.Id,
                    MeshTrianglesCount = (uint)mesh.Mesh.IndicesCount,
                    MeshTriangleIndex = mesh.Mesh.indexOffset,
                    ObjectToWorldMatrix = mesh.Transform.ObjectToWorldMatrix,
                    WorldToObjectMatrix = mesh.Transform.WorldToObjectMatrix,
                };
                startIndex = int.Min(startIndex, i);
            }
            else if (startIndex < i)
            {
                _buffer.WriteData(_structs.ToSpan(startIndex, i - startIndex), (uint)startIndex);
                startIndex = int.MaxValue;
            }
            i++;
        }
        if (startIndex < i)
        {
            _buffer.WriteData(new ReadOnlySpan<MeshObjectStruct>(_structs, startIndex, i - startIndex), (uint)startIndex);
        }
    }

    public void Render() { }
}

[StructLayout(LayoutKind.Sequential)]
internal struct MeshObjectStruct
{
    public Matrix4x4 ObjectToWorldMatrix;
    public Matrix4x4 WorldToObjectMatrix;

    public uint MeshTriangleIndex;
    public uint MeshTrianglesCount;

    public long Id;
}
