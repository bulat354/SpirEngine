using SpirEngine.Interfaces;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal abstract class ObjectsCollection<T, TStruct, TContext> : ObjectsCollectionBase<T>, IDisposable
    where T : class, IInstantiated
    where TStruct : unmanaged
{
    private readonly uint _structSize;
    private readonly GraphicsDevice _device;

    private int _prevCount;

    public DeviceBuffer Buffer { get; private set; }
    public DeviceBuffer CountBuffer { get; private set; }

    public ObjectsCollection(GraphicsDevice device, int initialCapacity = 256)
        : base(initialCapacity)
    {
        _device = device;
        _structSize = (uint)Marshal.SizeOf(typeof(TStruct));
        _prevCount = 0;

        CountBuffer = _device.CreateBuffer(sizeof(int), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
        CreateBuffer(initialCapacity);
    }

    public bool IsDisposed { get; private set; }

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

    private void CreateBuffer(int count)
    {
        Buffer?.Dispose();
        Buffer = _device.CreateBuffer((uint)count * _structSize, BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic, _structSize, true);
    }

    public void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;

        Buffer?.Dispose();
        CountBuffer?.Dispose();
    }
}
