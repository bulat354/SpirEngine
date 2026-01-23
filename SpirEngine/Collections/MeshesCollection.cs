using SpirEngine.MeshUtilities;
using System.Numerics;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal class MeshesCollection : IDisposable
{
    private readonly List<Mesh> _meshes;
    private readonly Dictionary<Guid, int> _meshIndexes;
    private readonly GraphicsDevice _device;

    private bool _initialized = false;

    public DeviceBuffer VerticesBuffer { get; private set; }
    public DeviceBuffer IndicesBuffer { get; private set; }
    public DeviceBuffer BvhNodesBuffer { get; private set; }

    public DeviceBuffer VerticesCountBuffer { get; private set; }
    public DeviceBuffer IndicesCountBuffer { get; private set; }
    public DeviceBuffer BvhNodesCountBuffer { get; private set; }

    public int Count => _meshes.Count;
    public bool IsDisposed { get; private set; }

    public MeshesCollection(GraphicsDevice device, int initialCapacity = 256)
    {
        _device = device;
        _meshes = new List<Mesh>(initialCapacity);
        _meshIndexes = new Dictionary<Guid, int>(initialCapacity);
        Initialize(meshes);
    }

    public void Initialize(IEnumerable<Mesh> meshes)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        _meshes.Clear();
        _meshIndexes.Clear();
        _meshes.AddRange(meshes);
        var arrayLengths = meshes.Aggregate(new ArrayLengths(), (s, m) => s.Add(m));

        var vectorSize = (uint)Marshal.SizeOf<Vector3>();
        var nodeSize = (uint)Marshal.SizeOf<BVHTreeNode>();
        var bufferSizes = new ArrayLengths
        {
            Vertices = arrayLengths.Vertices * vectorSize,
            Indices = arrayLengths.Indices * sizeof(uint),
            BvhNodes = arrayLengths.BvhNodes * nodeSize,
        };

        if (!_initialized || VerticesBuffer.SizeInBytes < bufferSizes.Vertices)
        {
            VerticesBuffer?.Dispose();
            VerticesBuffer = _device.CreateBuffer(bufferSizes.Vertices, BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic, vectorSize, true);
        }
        if (!_initialized || IndicesBuffer.SizeInBytes < bufferSizes.Indices)
        {
            IndicesBuffer?.Dispose();
            IndicesBuffer = _device.CreateBuffer(bufferSizes.Indices, BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic, sizeof(uint), true);
        }
        if (!_initialized || BvhNodesBuffer.SizeInBytes < bufferSizes.BvhNodes)
        {
            BvhNodesBuffer?.Dispose();
            BvhNodesBuffer = _device.CreateBuffer(bufferSizes.BvhNodes, BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic, nodeSize, true);
        }

        if (!_initialized)
        {
            VerticesCountBuffer = _device.CreateBuffer(sizeof(uint), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
            IndicesCountBuffer = _device.CreateBuffer(sizeof(uint), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
            BvhNodesCountBuffer = _device.CreateBuffer(sizeof(uint), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
        }

        var verticesBuffer = new Vector3[arrayLengths.Vertices];
        var indicesBuffer = new uint[arrayLengths.Indices];
        var nodesBuffer = new BVHTreeNode[arrayLengths.BvhNodes];

        var offsets = new ArrayLengths();
        offsets.BvhNodes = (uint)_meshes.Count;
        for (var meshIndex = 0; meshIndex < _meshes.Count; meshIndex++)
        {
            var mesh = _meshes[meshIndex];
            _meshIndexes.Add(mesh.InstanseId, meshIndex);

            for (var i = 0; i < mesh.Vertices.Length; i++)
            {
                verticesBuffer[offsets.Vertices + i] = mesh.Vertices[i];
            }
            for (var i = 0; i < mesh.Indices.Length; i++)
            {
                indicesBuffer[offsets.Indices + i] = mesh.Indices[i] + offsets.Vertices;
            }
            nodesBuffer[meshIndex] = new BVHTreeNode(mesh.Tree.Nodes[0], offsets.BvhNodes, offsets.Indices);
            for (var i = 1; i < mesh.Tree.Count; i++)
            {
                nodesBuffer[offsets.BvhNodes] = new BVHTreeNode(mesh.Tree.Nodes[i], offsets.BvhNodes, offsets.Indices);
            }
            offsets.Add(mesh.Vertices.Length, mesh.Indices.Length, mesh.Tree.Count - 1);
        }

        _device.UpdateBuffer(VerticesBuffer, 0, verticesBuffer);
        _device.UpdateBuffer(IndicesBuffer, 0, indicesBuffer);
        _device.UpdateBuffer(BvhNodesBuffer, 0, nodesBuffer);

        _device.UpdateBuffer(VerticesCountBuffer, sizeof(uint), offsets.Vertices);
        _device.UpdateBuffer(IndicesCountBuffer, sizeof(uint), offsets.Indices);
        _device.UpdateBuffer(BvhNodesCountBuffer, sizeof(uint), offsets.BvhNodes);

        _initialized = true;
    }

    public int IndexOf(Guid instanceId) => _meshIndexes[instanceId];
    public bool Contains(Guid instanceId) => _meshIndexes.ContainsKey(instanceId);

    public int IndexOf(Mesh mesh) => _meshIndexes[mesh.InstanceId];
    public bool Contains(Mesh mesh) => _meshIndexes.ContainsKey(mesh.InstanceId);

    public void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;

        VerticesBuffer?.Dispose();
        IndicesBuffer?.Dispose();
        BvhNodesBuffer?.Dispose();

        BvhNodesCountBuffer?.Dispose();
        VerticesCountBuffer?.Dispose();
        IndicesCountBuffer?.Dispose();
    }

    private struct ArrayLengths
    {
        public uint Vertices;
        public uint Indices;
        public uint BvhNodes;

        public ArrayLengths Add(Mesh mesh) => Add(mesh.Vertices.Length, mesh.Indices.Length, mesh.Tree.Count);

        public ArrayLengths Add(int vertices, int indices, int bvhNodes)
        {
            Vertices += (uint)vertices;
            Indices += (uint)indices;
            BvhNodes += (uint)bvhNodes;
            return this;
        }
    }
}
