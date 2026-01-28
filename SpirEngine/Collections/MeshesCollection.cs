using SpirEngine.MeshUtilities;
using System.Numerics;
using Veldrid;

namespace SpirEngine.Collections;

internal class MeshesCollection : MultiBufferObjectsCollection<Mesh>
{
    private const int __verticesBuffer = 0;
    private const int __indicesBuffer = 1;
    private const int __nodesBuffer = 2;

    private readonly Dictionary<Guid, uint> _bufferOffsets;

    public DeviceBuffer VerticesBuffer => Buffers[__verticesBuffer];
    public DeviceBuffer IndicesBuffer => Buffers[__indicesBuffer];
    public DeviceBuffer NodesBuffer => Buffers[__nodesBuffer];

    public uint VerticesBufferSize => _bufferSizes[__verticesBuffer];
    public uint IndicesBufferSize => _bufferSizes[__indicesBuffer];
    public uint NodesBufferSize => _bufferSizes[__nodesBuffer];

    public MeshesCollection(GraphicsDevice device)
        : base(device,
               ProgramSettings.MeshesCapacity,
               BufferSize.Create<Vector3>(ProgramSettings.VerticesBufferCapacity, "VerticesBuffer"),
               BufferSize.Create<uint>(ProgramSettings.IndicesBufferCapacity, "IndicesBuffer"),
               BufferSize.Create<BVHTreeNode>(ProgramSettings.NodesBufferCapacity, "NodesBuffer"))
    {
        _bufferOffsets = new Dictionary<Guid, uint>(ProgramSettings.MeshesCapacity);
    }

    protected override uint GetBufferSize(Mesh value, int bufferIndex)
        => bufferIndex switch
        {
            __verticesBuffer => (uint)value.Vertices.Length,
            __indicesBuffer => (uint)value.Indices.Length,
            __nodesBuffer => (uint)value.Tree.Count,
            _ =>
                throw new ArgumentException($"'{nameof(bufferIndex)}' must be one of {string.Join(", ", __verticesBuffer, __indicesBuffer, __nodesBuffer)}");
        };

    protected override void UpdateBuffer(int bufferIndex, Mesh obj, int objIndex, uint[] offsets)
    {
        switch (bufferIndex)
        {
            case __verticesBuffer:
                UpdateBuffer(bufferIndex, offsets, obj.Vertices);
                break;

            case __indicesBuffer:
                UpdateBuffer(bufferIndex, offsets, obj.Indices);
                break;

            case __nodesBuffer:
                _bufferOffsets[obj.InstanceId] = offsets[bufferIndex];
                UpdateBuffer(bufferIndex, offsets, obj.Tree.Nodes);
                break;

            default:
                throw new ArgumentException($"'{nameof(bufferIndex)}' must be one of {string.Join(", ", __verticesBuffer, __indicesBuffer, __nodesBuffer)}");
        }
    }

    public uint GetMeshOffset(Mesh mesh) => _bufferOffsets[mesh.InstanceId];
    public uint GetMeshOffset(Guid guid) => _bufferOffsets[guid];
}
