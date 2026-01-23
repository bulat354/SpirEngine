using SpirEngine.Interfaces;

namespace SpirEngine.Collections;

internal abstract class ObjectsCollectionBase<T>
    where T : class, IInstantiated
{
    protected readonly Dictionary<Guid, int> _objectIndices;
    protected readonly List<T> _objects;
    protected readonly HashSet<Guid> _dirtyIds;
    protected int _dirtyFromIndex;

    public ObjectsCollectionBase(int initialCapacity = 256)
    {
        _objectIndices = new Dictionary<Guid, int>(initialCapacity);
        _objects = new List<T>(initialCapacity);
        _dirtyIds = new HashSet<Guid>(initialCapacity);
        _dirtyFromIndex = int.MaxValue;
    }

    public int Count => _objects.Count;

    public void MarkDirty(T value) => _dirtyIds.Add(value.InstanceId);

    public void Add(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (_objectIndices.ContainsKey(value.InstanceId)) return;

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

    public T Remove(Guid id)
    {
        var index = _objectIndices[id];
        var obj = _objects[index];
        _objectIndices.Remove(id);
        _dirtyIds.Remove(id);
        _objects.RemoveAt(index);
        _dirtyFromIndex = int.Min(_dirtyFromIndex, index);
        return obj;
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

        value = default;
        return false;
    }

    public void Clear()
    {
        _objects.Clear();
        _dirtyIds.Clear();
        _objectIndices.Clear();
        _dirtyFromIndex = int.MaxValue;
    }
}
