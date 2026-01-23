using SpirEngine.MeshUtilities;

namespace SpirEngine.Scene;

public class SceneInfo
{
    public readonly string Name;
    public readonly Mesh[] UsedMeshes;
    public readonly GameObject[] InitialSceneObjects;

    public SceneInfo(string name, Mesh[] usedMeshes, GameObject[] initialSceneObjects)
    {
        Name = name;
        UsedMeshes = usedMeshes;
        InitialSceneObjects = initialSceneObjects;
    }
}
