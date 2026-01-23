using System.Collections;

namespace SpirEngine.Utils;

public class TypedCollection<TBase>
    where TBase : class
{
    private readonly List<TBase> _values = new();

    public IEnumerable<T> GetValues<T>() where T : TBase => _values.OfType<T>();
    public T? GetValue<T>() where T : TBase => _values.OfType<T>().FirstOrDefault();

    public void Add(TBase value) => _values.Add(value);
    public void Remove(TBase value) => _values.Remove(value);

    public bool Has<T>() where T : TBase => _values.OfType<T>().Any();

    public void Clear() => _values.Clear();
}
