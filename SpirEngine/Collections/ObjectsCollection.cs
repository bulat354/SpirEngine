using SpirEngine.Interfaces;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Collections;

internal abstract class ObjectsCollection<T, TStruct, TContext> : IDisposable
    where T : class, IInstantiated
    where TStruct : unmanaged
{
    private readonly Dictionary<Guid, int> _objectIndices;
    private readonly List<T> _objects;
    private readonly HashSet<Guid> _dirtyIds;
    private readonly uint _structSize;
    private readonly GraphicsDevice _device;

    private int _prevCount;
    private int _dirtyFromIndex;

    public DeviceBuffer Buffer { get; private set; }
    public DeviceBuffer CountBuffer { get; private set; }

    public ObjectsCollection(GraphicsDevice device, int initialCapacity = 256)
    {
        _device = device;
        _objectIndices = new Dictionary<Guid, int>(initialCapacity);
        _objects = new List<T>(initialCapacity);
        _dirtyIds = new HashSet<Guid>(initialCapacity);
        _structSize = (uint)Marshal.SizeOf(typeof(TStruct));

        _prevCount = 0;
        _dirtyFromIndex = int.MaxValue;

        CountBuffer = _device.CreateBuffer(sizeof(int), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
        CreateBuffer(initialCapacity);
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
