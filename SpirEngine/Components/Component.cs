using SpirEngine.Interfaces;

namespace SpirEngine.Components;

public abstract class Component
{
    public GameObject GameObject { get; internal set; }
    protected bool isEnabled { get; private set; }
    public bool IsEnabled => isEnabled && GameObject.IsEnabled;

    public void Enable()
    {
        if (isEnabled) return;
        isEnabled = true;
        if (GameObject.IsEnabled) return;
        this.OnEnable();
    }

    public void Disable()
    {
        if (!isEnabled) return;
        isEnabled = false;
        if (!GameObject.IsEnabled) return;
        this.OnDisable();
    }
}
