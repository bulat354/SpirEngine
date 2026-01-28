using Newtonsoft.Json.Linq;
using SpirEngine.Interfaces;
using SpirEngine.Utils;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal struct BufferSize
{
    public uint Capacity;
    public uint StructSize;
    public string LayoutName;

    private BufferSize(uint capacity, uint structSize, string layoutName)
    {
        Capacity = capacity;
        StructSize = structSize;
        LayoutName = layoutName;
    }

    public static BufferSize Create<T>(uint capacity, string layoutName) where T : unmanaged
        => new BufferSize(capacity, (uint)Marshal.SizeOf<T>(), layoutName);
}

internal abstract class MultiBufferObjectsCollection<T> : ObjectsCollectionBase<T>, IDisposable
    where T : class, IInstantiated
{
    private readonly GraphicsDevice _device;
    private readonly uint[] _structSizes;
    private readonly uint[] _tmpBufferSizes;
    private readonly int _buffersCount;
    protected readonly uint[] _bufferSizes;

    public DeviceBuffer[] Buffers { get; private set; }
    public ResourceLayout ResourceLayout { get; private set; }
    public ResourceSet ResourceSet { get; private set; }

    public MultiBufferObjectsCollection(GraphicsDevice device, int initialCapacity = 256, params BufferSize[] buffers)
        : base(initialCapacity)
    {
        if (buffers.Length == 0)
            throw new ArgumentException("Cannot be empty", nameof(buffers));

        _device = device;
        _buffersCount = buffers.Length;
        _structSizes = new uint[_buffersCount];
        _bufferSizes = new uint[_buffersCount];
        _tmpBufferSizes = new uint[_buffersCount];

        Buffers = new DeviceBuffer[_buffersCount];
        var layoutDescriptions = new ResourceLayoutElementDescription[_buffersCount];
        for (int i = 0; i < _buffersCount; i++)
        {
            _structSizes[i] = buffers[i].StructSize;
            CreateBuffer(i, buffers[i].Capacity);
            layoutDescriptions[i] = new(buffers[i].LayoutName, ResourceKind.StructuredBufferReadOnly, ShaderStages.Fragment);
        }
        CreateResourceSet();
    }

    public bool IsDisposed { get; private set; }

    public override void MarkDirty(T value) => _dirtyFromIndex = int.Min(_dirtyFromIndex, _objectIndices[value.InstanceId]);

    public override void Add(T value)
    {
        base.Add(value);
        for (var i = 0; i < _buffersCount; i++)
        {
            _bufferSizes[i] += GetBufferSize(value, i);
        }
    }

    public override T Remove(Guid id)
    {
        var obj = base.Remove(id);
        for (var i = 0; i < _buffersCount; i++)
        {
            _bufferSizes[i] -= GetBufferSize(obj, i);
        }
        return obj;
    }

    public override void Clear()
    {
        base.Clear();
        _bufferSizes.SetToZero();
    }

    protected abstract uint GetBufferSize(T value, int bufferIndex);

    protected abstract void UpdateBuffer(int bufferIndex, T obj, int objIndex, uint[] offsets);

    protected void UpdateBuffer<TStruct>(int bufferIndex, uint[] offsets, TStruct[] data)
        where TStruct : unmanaged
        => _device.UpdateBuffer(Buffers[bufferIndex], offsets[bufferIndex] * _structSizes[bufferIndex], data);

    public void Sync()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);
        if (_dirtyIds.Count == 0 || _dirtyFromIndex >= Count) return;

        var createSet = false;
        for (int i = 0; i < _buffersCount; i++)
        {
            var sizeInBytes = _bufferSizes[i] * _structSizes[i];
            if (sizeInBytes > Buffers[i].SizeInBytes)
            {
                createSet = true;
                CreateBuffer(i, _bufferSizes[i]);
            }
        }
        if (createSet) CreateResourceSet();

        var offsets = new uint[_buffersCount];
        for (var objIndex = 0; objIndex < _objects.Count; objIndex++)
        {
            var obj = _objects[objIndex];
            if (_dirtyFromIndex <= objIndex || _dirtyIds.Contains(obj.InstanceId))
            {
                for (var i = 0; i < _buffersCount; i++)
                {
                    UpdateBuffer(i, obj, objIndex, offsets);
                }
            }

            for (var i = 0; i < _buffersCount; i++)
            {
                offsets[i] += GetBufferSize(obj, i);
            }
        }
        _dirtyFromIndex = Count;
    }

    private void CreateBuffer(int index, uint count)
    {
        Buffers[index]?.Dispose();
        Buffers[index] = _device.CreateBuffer(count * _structSizes[index], BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic, _structSizes[index], true);
    }

    private void CreateResourceSet()
    {
        ResourceSet?.Dispose();
        ResourceSet = _device.CreateResourceSet(ResourceLayout, Buffers);
    }

    public virtual void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;

        ResourceSet?.Dispose();
        foreach (var buffer in Buffers)
        {
            buffer?.Dispose();
        }
        ResourceLayout?.Dispose();
    }
}
