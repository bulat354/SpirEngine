namespace SpirEngine;

public class GameObjectsSystem : ISystem
{
    public void Initialize() { }
    public void Update() => GameObject.Update();
    public void Render() { }
}
