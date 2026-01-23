using SpirEngine.MeshUtilities;
using System.Numerics;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal class MeshesCollection : MultiBufferObjectsCollection<Mesh, MeshesCollectionContext>
{
    private const int __verticesBuffer = 0;
    private const int __indicesBuffer = 1;
    private const int __nodesBuffer = 2;

    private readonly Dictionary<Guid, uint> _bufferOffsets;

    public DeviceBuffer VerticesBuffer => Buffers[__verticesBuffer];
    public DeviceBuffer IndicesBuffer => Buffers[__indicesBuffer];
    public DeviceBuffer NodesBuffer => Buffers[__nodesBuffer];

    public DeviceBuffer VerticesCountBuffer => CountBuffers[__verticesBuffer];
    public DeviceBuffer IndicesCountBuffer => CountBuffers[__indicesBuffer];
    public DeviceBuffer NodesCountBuffer => CountBuffers[__nodesBuffer];

    public MeshesCollection(GraphicsDevice device, int initialCapacity = 64)
        : base(device,
               initialCapacity,
               BufferSize.Create<Vector3>(2048),
               BufferSize.Create<uint>(2048),
               BufferSize.Create<BVHTreeNode>(1024))
    {
        _bufferOffsets = new Dictionary<Guid, uint>();
    }

    protected override void GetBufferSizes(Mesh value, uint[] size)
    {
        size[__verticesBuffer] = (uint)value.Vertices.Length;
        size[__indicesBuffer] = (uint)value.Indices.Length;
        size[__nodesBuffer] = (uint)value.Tree.Count;
    }

    protected override void UpdateBuffer(int bufferIndex, Mesh obj, int objIndex, uint[] offsets, MeshesCollectionContext ctx)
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

internal class MeshesCollectionContext
{ }
