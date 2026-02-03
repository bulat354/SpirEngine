namespace SpirEngine.Interfaces;

public interface IDestroyable
{
    bool IsDestroyed { get; }
    void Destroy();
}
