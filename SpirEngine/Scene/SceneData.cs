namespace SpirEngine.Scene;

public class SceneData
{
    public readonly string Name;
    public readonly GameObject[] SceneObjects;

    public SceneData(string name, GameObject[] sceneObjects)
    {
        Name = name;
        SceneObjects = sceneObjects;
    }

    public static SceneData GetDefaultScene()
    {
        return new SceneData("Default", []);
    }
}
