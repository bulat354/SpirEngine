namespace SpirEngine.Interfaces;

/// <summary>
/// Executes after object instantiation
/// </summary>
public interface IOnCreate
{
    /// <summary><inheritdoc cref="IOnCreate"/></summary>
    void OnCreate();
}

/// <summary>
/// Executes before first update
/// </summary>
public interface IOnStart
{
    /// <summary><inheritdoc cref="IOnStart"/></summary>
    void OnStart();
}

/// <summary>
/// Executes every frame (uses Parallel.For, so try not to touch other objects)
/// </summary>
public interface IOnUpdate
{
    /// <summary><inheritdoc cref="IOnUpdate"/></summary>
    void OnUpdate();
}

/// <summary>
/// Executes before destroy object
/// </summary>
public interface IOnDestroy
{
    /// <summary><inheritdoc cref="IOnDestroy"/></summary>
    void OnDestroy();
}

/// <summary>
/// Executes after enabling
/// </summary>
public interface IOnEnable
{
    /// <summary><inheritdoc cref="IOnEnable"/></summary>
    void OnEnable();
}

/// <summary>
/// Executes before disabling
/// </summary>
public interface IOnDisable
{
    /// <summary><inheritdoc cref="IOnDisable"/></summary>
    void OnDisable();
}

public static class LyfecycleHelper
{
    public static void OnCreate(this object obj)
    {
        if (obj is IOnCreate x) x.OnCreate();
    }
    public static void OnStart(this object obj)
    {
        if (obj is IOnStart x) x.OnStart();
    }
    public static void OnUpdate(this object obj)
    {
        if (obj is IOnUpdate x) x.OnUpdate();
    }
    public static void OnDestroy(this object obj)
    {
        if (obj is IOnDestroy x) x.OnDestroy();
    }
    public static void OnEnable(this object obj)
    {
        if (obj is IOnEnable x) x.OnEnable();
    }
    public static void OnDisable(this object obj)
    {
        if (obj is IOnDisable x) x.OnDisable();
    }
}
