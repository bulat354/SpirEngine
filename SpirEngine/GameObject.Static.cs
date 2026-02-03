using SpirEngine.Extensions;
using System.Collections.Concurrent;

namespace SpirEngine;

public sealed partial class GameObject
{
    private static readonly List<GameObject> _rootObjects = new();
    private static readonly Dictionary<Type, List<Component>> _allComponents = new();
    private static readonly ConcurrentQueue<Action> _syncActions = new();

    public static void Defer(Action action) => _syncActions.Enqueue(action);

    public static IEnumerable<GameObject> GetRootObjects() => _rootObjects.AsEnumerable();

    internal static void Update()
    {
        // Components lifecycle
        Parallel.ForEach(_allComponents.Values, components => components
            .Where(c => !c.f_onCreateCalled)
            .ForEach(c => c.InvokeOnCreate()));
        Parallel.ForEach(_allComponents.Values, components => components
            .Where(c => c._markForDestroy)
            .ForEach(c => c.OnDestroy()));
        Parallel.ForEach(_allComponents.Values, components => components
            .Where(c => !c._markForDestroy && c.ActiveInHierarchy && !c.f_onStartCalled)
            .ForEach(c => c.InvokeOnStart()));
        Parallel.ForEach(_allComponents.Values, components => components
            .Where(c => !c._markForDestroy && c.ActiveInHierarchy && !c.f_onEnableCalled)
            .ForEach(c => c.InvokeOnEnable()));
        Parallel.ForEach(_allComponents.Values, components => components
            .Where(c => !c._markForDestroy && !c.ActiveInHierarchy && !c.f_onDisableCalled)
            .ForEach(c => c.InvokeOnDisable()));
        Parallel.ForEach(_allComponents.Values, components => components
            .Where(c => !c._markForDestroy && c.ActiveInHierarchy)
            .ForEach(c => c.OnUpdate()));

        // Update objects and components active and destroyed status
        Parallel.ForEach(_rootObjects, g => SyncHierarchyStatuses(g));

        // Sync operations (work with tree)
        while (_syncActions.TryDequeue(out var action))
        {
            if (action == null) continue;
            action();
        }
    }

    private static void SyncHierarchyStatuses(GameObject gameObject, bool activeChanged = false)
    {
        var parent = gameObject._parent;
        // Update active status
        var active = gameObject.ActiveSelf && (parent?._activeInHierarchy ?? true);
        activeChanged = activeChanged || gameObject._activeInHierarchy != active;
        gameObject._activeInHierarchy = active;

        // Update transform dirty status
        if (parent != null && parent.Transform.isDirty)
            gameObject.Transform.MarkDirty();

        // Update destroyed status
        gameObject._markForDestroy |= parent?._markForDestroy ?? false;
        if (gameObject._markForDestroy && (parent?._markForDestroy ?? false))
            Defer(() => ApplyRemoveObject(gameObject));

        foreach (var component in gameObject._components)
        {
            // Update active status
            var newActive = active && component.ActiveSelf;
            if (activeChanged || newActive != component._activeInHierarchy)
            {
                component.f_onEnableCalled = false;
                component.f_onDisableCalled = false;
            }
            component._activeInHierarchy = newActive;

            // Update destroyed status
            component._markForDestroy |= gameObject._markForDestroy;
            if (component._markForDestroy && !gameObject._markForDestroy)
                Defer(() => ApplyRemoveComponent(gameObject, component));
        }

        // Recursively apply to whole tree
        foreach (var child in gameObject._children)
            SyncHierarchyStatuses(child, activeChanged);
    }

    // ============================================= Public Methods ===============================================

    public static GameObject Instantiate(GameObject? parent = null)
    {
        var obj = new GameObject();
        Defer(() => ApplyInstantiate(obj, parent));
        return obj;
    }

    // ============================================= Private Methods ===============================================

    private static void ApplyInstantiate(GameObject gameObject, GameObject? parent = null)
    {
        if (parent == null)
            _rootObjects.Add(gameObject);
        else
            gameObject.ApplySetParent(parent);
    }

    private static void ApplyAddComponent(GameObject gameObject, Component component)
    {
        gameObject._components.Add(component);
        var type = component.GetType();
        if (_allComponents.TryGetValue(type, out var list))
            list.Add(component);
        else
            _allComponents.Add(type, new List<Component>() { component });
    }

    private static void ApplyRemoveComponent(GameObject gameObject, Component component)
    {
        gameObject._components.Remove(component);
        ApplyRemoveComponent(component);
    }

    private static void ApplyRemoveComponent(Component component)
    {
        component.GameObject = null;
        if (_allComponents.TryGetValue(component.GetType(), out var list))
            list.Remove(component);
        component.IsDestroyed = true;
    }

    private static void ApplyRemoveObject(GameObject gameObject) => gameObject.ApplyRemoveObject();
}
