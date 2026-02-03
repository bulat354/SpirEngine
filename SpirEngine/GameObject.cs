using SpirEngine.Interfaces;

namespace SpirEngine;

public sealed partial class GameObject : IDestroyable
{
    private static long _nextId = 1;
    public readonly long Id = Interlocked.Increment(ref _nextId);

    private GameObject? _parent;
    public GameObject? Parent { get => _parent; set => SetParent(value); }

    private List<GameObject> _children = new();
    public IEnumerable<GameObject> Children => _children.AsEnumerable();

    private List<Component> _components = new();

    private bool _localActive = true;
    internal bool _activeInHierarchy = true;

    public bool ActiveSelf => _localActive;
    public bool ActiveInHierarchy => _activeInHierarchy;

    private bool _markForDestroy = false;
    public bool IsDestroyed { get; private set; } = false;

    public readonly Transform Transform;

    internal GameObject()
    {
        Transform = new Transform(this);
    }

    // ============================================= Public Methods ===============================================

    public void SetParent(GameObject? parent = null) => Defer(() => ApplySetParent(parent));

    public T AddComponent<T>() where T : Component, new()
    {
        var component = new T() { GameObject = this };
        Defer(() => ApplyAddComponent(this, component));
        return component;
    }

    public void SetActive(bool active) => _localActive = active;

    public void Destroy() => _markForDestroy = true;

    // ============================================= Private Methods ===============================================

    private void ApplySetParent(GameObject? parent = null)
    {
        if (parent != _parent) return;

        if (_parent != null)
        {
            _parent._children.Remove(this);
            if (parent == null)
                _rootObjects.Add(this);
        }
        if (parent != null)
        {
            parent._children.Add(this);
            if (_parent == null)
                _rootObjects.Remove(this);
        }

        _parent = parent;
    }

    private void ApplyRemoveObject()
    {
        if (_parent == null)
            _rootObjects.Remove(this);
        else
            _parent._children.Remove(this);
        MarkAsDestroyed();
        foreach (var component in _components)
            ApplyRemoveComponent(component);
        _children.Clear();
        _components.Clear();
        _parent = null;
    }

    private void MarkAsDestroyed()
    {
        IsDestroyed = true;
        foreach (var component in _components)
            component.IsDestroyed = true;
        foreach (var child in _children)
            child.MarkAsDestroyed();
    }
}
