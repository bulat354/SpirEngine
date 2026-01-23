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
/// Executes every frame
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
