using Newtonsoft.Json.Linq;
using SpirEngine.Interfaces;
using SpirEngine.Utils;
using System;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal struct BufferSize
{
    public uint Capacity;
    public uint StructSize;

    private BufferSize(uint capacity, uint structSize)
    {
        Capacity = capacity;
        StructSize = structSize;
    }

    public static BufferSize Create<T>(uint capacity) where T : unmanaged
        => new BufferSize(capacity, (uint)Marshal.SizeOf<T>());
}

internal abstract class MultiBufferObjectsCollection<T, TContext> : ObjectsCollectionBase<T>, IDisposable
    where T : class, IInstantiated
{
    private readonly GraphicsDevice _device;
    private readonly uint[] _structSizes;
    private readonly uint[] _bufferSizes;
    private readonly uint[] _objBufferSizes;
    private readonly int _buffersCount;

    public DeviceBuffer[] Buffers { get; private set; }
    public DeviceBuffer[] CountBuffers { get; private set; }

    public MultiBufferObjectsCollection(GraphicsDevice device, int initialCapacity = 256, params BufferSize[] buffers)
        : base(initialCapacity)
    {
        if (buffers.Length == 0)
            throw new ArgumentException("Cannot be empty", nameof(buffers));

        _device = device;
        _buffersCount = buffers.Length;
        _structSizes = new uint[_buffersCount];
        _bufferSizes = new uint[_buffersCount];
        _objBufferSizes = new uint[_buffersCount];

        CountBuffers = new DeviceBuffer[_buffersCount];
        Buffers = new DeviceBuffer[_buffersCount];
        for (int i = 0; i < _buffersCount; i++)
        {
            _structSizes[i] = buffers[i].StructSize;
            CountBuffers[i] = _device.CreateBuffer(sizeof(uint), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
            CreateBuffer(i, buffers[i].Capacity);
        }
    }

    public bool IsDisposed { get; private set; }

    public new void Add(T value)
    {
        base.Add(value);
        GetBufferSizes(value, _objBufferSizes);
        _bufferSizes.Add(_objBufferSizes);
    }

    public new T Remove(Guid id)
    {
        var obj = base.Remove(id);
        GetBufferSizes(obj, _objBufferSizes);
        _bufferSizes.Substract(_objBufferSizes);
        return obj;
    }

    public new void Clear()
    {
        base.Clear();
        _bufferSizes.SetToZero();
    }

    protected abstract void GetBufferSizes(T value, uint[] size);

    protected abstract void UpdateBuffer(int bufferIndex, T obj, int objIndex, uint[] offsets, TContext ctx);

    protected void UpdateBuffer<TStruct>(int bufferIndex, uint[] offsets, TStruct[] data)
        where TStruct : unmanaged
        => _device.UpdateBuffer(Buffers[bufferIndex], offsets[bufferIndex] * _structSizes[bufferIndex], data);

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
            if (_dirtyFromIndex <= objIndex || _dirtyIds.Contains(obj.InstanceId))
            {
                for (var i = 0; i < _buffersCount; i++)
                {
                    UpdateBuffer(i, obj, objIndex, offsets, ctx);
                }
            }

            GetBufferSizes(obj, _objBufferSizes);
            offsets.Add(_objBufferSizes);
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
