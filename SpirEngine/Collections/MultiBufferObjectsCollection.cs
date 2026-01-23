using SpirEngine.Interfaces;
using SpirEngine.MeshUtilities;
using SpirEngine.Utils;
using System.Numerics;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal struct BufferSize
{
    public uint Capacity;
    public uint StructSize;
}

internal abstract class MultiBufferObjectsCollection<T, TContext> : IDisposable
    where T : class, IInstantiated
{
    private readonly Dictionary<Guid, int> _objectIndices;
    private readonly List<T> _objects;
    private readonly HashSet<Guid> _dirtyIds;
    private readonly GraphicsDevice _device;
    private readonly uint[] _structSizes;
    private readonly uint[] _bufferSizes;
    private readonly int _buffersCount;

    private int _dirtyFromIndex;

    public DeviceBuffer[] Buffers { get; private set; }
    public DeviceBuffer[] CountBuffers { get; private set; }

    public MultiBufferObjectsCollection(GraphicsDevice device, int initialCapacity = 256, params BufferSize[] buffers)
    {
        _device = device;
        _objectIndices = new Dictionary<Guid, int>(initialCapacity);
        _objects = new List<T>(initialCapacity);
        _dirtyIds = new HashSet<Guid>(initialCapacity);
        _buffersCount = buffers.Length;
        _structSizes = new uint[_buffersCount];
        _bufferSizes = new uint[_buffersCount];

        _dirtyFromIndex = int.MaxValue;

        CountBuffers = new DeviceBuffer[_buffersCount];
        Buffers = new DeviceBuffer[_buffersCount];
        for (int i = 0; i < _buffersCount; i++)
        {
            _structSizes[i] = buffers[i].StructSize;
            CountBuffers[i] = _device.CreateBuffer(sizeof(uint), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
            CreateBuffer(i, buffers[i].Capacity);
        }
    }

    public int Count => _objects.Count;
    public bool IsDisposed { get; private set; }

    public void MarkDirty(T value) => _dirtyIds.Add(value.InstanceId);

    public void Add(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var index = _objects.Count;
        _objectIndices.Add(value.InstanceId, index);
        _objects.Add(value);
        if (_dirtyFromIndex > index)
            _dirtyIds.Add(value.InstanceId);
        _bufferSizes.Add(GetBufferSizes(value));
    }

    public void Remove(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Remove(value.InstanceId);
    }

    public void Remove(Guid id)
    {
        var index = _objectIndices[id];
        _objectIndices.Remove(id);
        _dirtyIds.Remove(id);
        _bufferSizes.Substract(GetBufferSizes(_objects[index]));
        _objects.RemoveAt(index);
        _dirtyFromIndex = int.Min(_dirtyFromIndex, index);
    }

    public bool Contains(Guid id) => _objectIndices.ContainsKey(id);
    public bool Contains(T value) => Contains(value.InstanceId);

    public T Get(Guid id) => _objects[_objectIndices[id]];

    public bool TryGet(Guid id, out T value)
    {
        if (_objectIndices.TryGetValue(id, out var i))
        {
            value = _objects[i];
            return true;
        }

        value = null;
        return false;
    }

    public void Clear()
    {
        _objects.Clear();
        _dirtyIds.Clear();
        _objectIndices.Clear();
        _dirtyFromIndex = int.MaxValue;
        _bufferSizes.SetToZero();
    }

    protected abstract uint[] GetBufferSizes(T value);

    public void Sync(TContext ctx)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);
        if (_dirtyIds.Count == 0 || _dirtyFromIndex > Count) return;

        for (int i = 0; i < _buffersCount; i++)
        {
            var sizeInBytes = _bufferSizes[i] * _structSizes[i];
            if (sizeInBytes > Buffers[i].SizeInBytes) CreateBuffer(i, _bufferSizes[i]);
            _device.UpdateBuffer(CountBuffers[i], 0, _bufferSizes[i]);
        }

        var offsets = new uint[_buffersCount];
        for (var objIndex = 0; objIndex < _objects.Count; objIndex++)
        {
            var obj = _objects[objIndex];

            for (var i = 0; i < _buffersCount; i++)
            {

            }
        }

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

    protected abstract TStruct ConvertToStruct(T value, TContext ctx);

    public void Sync(TContext ctx)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        if (_prevCount != Count)
        {
            _device.UpdateBuffer(CountBuffer, 0, Count);
            _prevCount = Count;
        }

        if (_dirtyIds.Count == 0 || _dirtyFromIndex > Count) return;

        var bufferSize = Count * _structSize;
        if (bufferSize > Buffer.SizeInBytes) CreateBuffer(Count);

        for (int i = 0; i < Count; i++)
        {
            var obj = _objects[i];
            if (_dirtyFromIndex > i && !_dirtyIds.Contains(obj.InstanceId)) continue;

            _device.UpdateBuffer(Buffer, (uint)i * _structSize, ConvertToStruct(obj, ctx));
        }
    }

    private void CreateBuffer(int index, uint count)
    {
        Buffers[index]?.Dispose();
        Buffers[index] = _device.CreateBuffer(count * _structSizes[index], BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic, _structSizes[index], true);
    }

    public void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;

        foreach (var buffer in Buffers)
        {
            buffer?.Dispose();
        }
        foreach (var buffer in CountBuffers)
        {
            buffer?.Dispose();
        }
    }
}
