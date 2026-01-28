using SpirEngine.Interfaces;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal abstract class ObjectsCollection<T, TStruct> : ObjectsCollectionBase<T>, IDisposable
    where T : class, IInstantiated
    where TStruct : unmanaged
{
    private readonly uint _structSize;
    private readonly GraphicsDevice _device;

    public DeviceBuffer Buffer { get; private set; }
    public ResourceLayout ResourceLayout { get; private set; }
    public ResourceSet ResourceSet { get; private set; }
    public uint BufferSize => (uint)Count;

    public ObjectsCollection(GraphicsDevice device, string layoutName, int initialCapacity = 256)
        : base(initialCapacity)
    {
        _device = device;
        _structSize = (uint)Marshal.SizeOf(typeof(TStruct));

        ResourceLayout = _device.CreateResourceLayout(new ResourceLayoutElementDescription(layoutName, ResourceKind.StructuredBufferReadOnly, ShaderStages.Fragment));
        CreateBuffer(initialCapacity);
    }

    public bool IsDisposed { get; private set; }

    protected abstract TStruct ConvertToStruct(T value);

    public void Sync()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        if (_dirtyIds.Count == 0 || _dirtyFromIndex >= Count) return;

        var bufferSize = Count * _structSize;
        if (bufferSize > Buffer.SizeInBytes) CreateBuffer(Count);

        for (int i = 0; i < Count; i++)
        {
            var obj = _objects[i];
            if (_dirtyFromIndex > i && !_dirtyIds.Contains(obj.InstanceId)) continue;

            _device.UpdateBuffer(Buffer, (uint)i * _structSize, ConvertToStruct(obj));
        }
        _dirtyFromIndex = Count;
    }

    private void CreateBuffer(int count)
    {
        ResourceSet?.Dispose();
        Buffer?.Dispose();
        Buffer = _device.CreateBuffer((uint)count * _structSize, BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic, _structSize, true);
        ResourceSet = _device.CreateResourceSet(ResourceLayout, Buffer);
    }

    public virtual void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;

        ResourceSet?.Dispose();
        Buffer?.Dispose();
        ResourceLayout?.Dispose();
    }
}
