using SpirEngine.Components;
using SpirEngine.Interfaces;
using SpirEngine.Scene;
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

    public GameObject? Parent => Transform.Parent;
    public IEnumerable<GameObject> Children => Transform.Children;

    private bool isEnabled;
    public bool IsEnabled => isEnabled && (Parent == null || Parent.IsEnabled);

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
            foreach (var component in child.GetChildrenComponents<T>())
            {
                yield return component;
            }
        }
    }

    public T? GetChildrenComponent<T>() where T : Component
        => GetChildrenComponents<T>().FirstOrDefault();

    public bool HasComponent<T>() where T : Component
        => _components.Has<T>();

    private event Action OnDestroy;
    private event Action OnEnable;
    private event Action OnDisable;
    private event Action OnUpdate;

    public T AddComponent<T>() where T : Component, new()
    {
        var component = new T();
        component.GameObject = this;
        _components.Add(component);
        component.OnCreate();
        if (component is IOnDestroy onDestroy) OnDestroy += onDestroy.OnDestroy;
        if (component is IOnEnable onEnable) OnEnable += onEnable.OnEnable;
        if (component is IOnDisable onDisable) OnDisable += onDisable.OnDisable;
        if (component is IOnUpdate onUpdate) OnUpdate += onUpdate.OnUpdate;
        return component;
    }

    public void RemoveComponent(Component component)
    {
        component.OnDestroy();
        if (component is IOnDestroy onDestroy) OnDestroy -= onDestroy.OnDestroy;
        if (component is IOnEnable onEnable) OnEnable -= onEnable.OnEnable;
        if (component is IOnDisable onDisable) OnDisable -= onDisable.OnDisable;
        if (component is IOnUpdate onUpdate) OnUpdate -= onUpdate.OnUpdate;
        _components.Remove(component);
    }

    internal void Update()
    {
        OnUpdate?.Invoke();
    }

    public void Enable()
    {
        if (IsEnabled) return;

        isEnabled = true;
        OnEnable?.Invoke();
        foreach (var child in Transform.Children)
            child.OnEnable?.Invoke();
    }

    public void Disable()
    {
        if (!IsEnabled) return;

        isEnabled = false;
        OnDisable?.Invoke();
        foreach (var child in Transform.Children)
            child.OnDisable?.Invoke();
    }

    public void Destroy()
    {
        OnDestroy?.Invoke();
        SceneManager.RemoveObject(this);
    }
}
