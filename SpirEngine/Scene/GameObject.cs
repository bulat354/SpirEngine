using SpirEngine.Components;
using SpirEngine.Interfaces;
using SpirEngine.Utils;

namespace SpirEngine;

public class GameObject : IInstantiated
{
    public readonly Transform Transform;
    public readonly Guid InstanceId;

    private readonly TypedCollection<Component> _components;

    internal GameObject()
    {
        Transform = new Transform(this);
        InstanceId = Guid.NewGuid();
        _components = new TypedCollection<Component>();
    }

    Guid IInstantiated.InstanceId => InstanceId;

    public IEnumerable<T> GetComponents<T>() where T : Component
        => _components.GetValues<T>();

    public T? GetComponent<T>() where T : Component
        => _components.GetValue<T>();

    public IEnumerable<T> GetChildrenComponents<T>() where T : Component
    {
        foreach (var component in GetComponents<T>())
        {
            yield return component;
        }

        foreach (var child in Transform.Children)
        {
            foreach (var component in child.GameObject.GetChildrenComponents<T>())
            {
                yield return component;
            }
        }
    }

    public T? GetChildrenComponent<T>() where T : Component
        => GetChildrenComponents<T>().FirstOrDefault();

    public bool HasComponent<T>() where T : Component
        => _components.Has<T>();

    internal T AddComponent<T>() where T : Component, new()
    {
        var component = new T();
        _components.Add(component);
        return component;
    }
}
