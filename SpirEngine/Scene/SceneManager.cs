using SpirEngine.Collections;
using SpirEngine.Components;
using SpirEngine.Scene;
using Veldrid;

namespace SpirEngine.Scene;

public static class SceneManager
{
    private static GraphicsDevice _device;

    private static Dictionary<Guid, GameObject> _sceneObjects;
    private static MeshesCollection _meshesCollection;
    private static MeshObjectsCollection _meshObjectsCollection;

    internal static void Initialize(GraphicsDevice device, SceneInfo startScene)
    {
        _device = device;
        _meshesCollection = new MeshesCollection(device, startScene.UsedMeshes);
        _meshObjectsCollection = new MeshObjectsCollection(device);

        _sceneObjects = new Dictionary<Guid, GameObject>(startScene.InitialSceneObjects.Length);
        foreach (var sceneObject in startScene.InitialSceneObjects)
        {
            AddObjectToScene(sceneObject);
            var meshComponent = sceneObject.GetComponent<MeshComponent>();
            if (meshComponent != null) AddMeshComponent(meshComponent);
        }
    }

    internal static void AddObjectToScene(GameObject gameObject)
    {
        if (_sceneObjects.ContainsKey(gameObject.InstanceId)) return;
        _sceneObjects.Add(gameObject.InstanceId, gameObject);
    }

    internal static void AddMeshComponent(MeshComponent meshComponent)
    {
        if (_meshObjectsCollection.Contains(meshComponent)) return;
        if (!_meshesCollection.Contains(meshComponent.Mesh))
            throw new InvalidOperationException("Used mesh was not added on scene initialization");

        _meshObjectsCollection.Add(meshComponent);
    }
}
