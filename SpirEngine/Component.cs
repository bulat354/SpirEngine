using SpirEngine.Interfaces;

namespace SpirEngine;

public abstract class Component : IDestroyable
{
    private static long _nextId = -1;
    public readonly long Id = Interlocked.Increment(ref _nextId);

    public GameObject GameObject { get; internal set; }
    public Transform Transform => GameObject.Transform;

    private bool _localActive = true;
    internal bool _activeInHierarchy = true;

    public bool ActiveSelf => _localActive;
    public bool ActiveInHierarchy => _activeInHierarchy;

    public void SetActive(bool active) => _localActive = active;

    internal bool _markForDestroy = false;
    public bool IsDestroyed { get; internal set; }

    public void Destroy() => _markForDestroy = true;

    public static void Defer(Action action) => GameObject.Defer(action);

    public T? GetComponent<T>() where T : Component => GameObject.GetComponent<T>();
    public T? GetChildrenComponent<T>() where T : Component => GameObject.GetChildrenComponent<T>();
    public List<T> GetComponents<T>() where T : Component => GameObject.GetComponents<T>();
    public List<T> GetChildrenComponents<T>() where T : Component => GameObject.GetChildrenComponents<T>();

    internal bool f_onCreateCalled = false;
    public virtual void OnCreate() { }
    public virtual void OnDestroy() { }
    internal bool f_onEnableCalled = false;
    public virtual void OnEnable() { }
    internal bool f_onDisableCalled = false;
    public virtual void OnDisable() { }
    internal bool f_onStartCalled = false;
    public virtual void OnStart() { }
    public virtual void OnUpdate() { }
    
    internal void InvokeOnCreate()
    {
        f_onCreateCalled = true;
        OnCreate();
    }
    internal void InvokeOnEnable()
    {
        f_onEnableCalled = true;
        OnEnable();
    }
    internal void InvokeOnDisable()
    {
        f_onDisableCalled = true;
        OnDisable();
    }
    internal void InvokeOnStart()
    {
        f_onStartCalled = true;
        OnStart();
    }
}
