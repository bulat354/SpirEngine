using SpirEngine.Interfaces;
using SpirEngine.MeshUtilities;
using SpirEngine.Scene;

namespace SpirEngine.Components;

public class MeshComponent : Component, IInstantiated, IOnEnable, IOnDisable, IOnDestroy
{
    public Mesh Mesh { get; private set; }
    public Guid InstanceId => GameObject.InstanceId;

    public void SetMesh(Mesh mesh)
    {
        if (Mesh == mesh) return;

        Disable();
        Mesh = mesh;
        if (Mesh != null)
            Enable();
    }

    public void OnDestroy()
    {
        SceneManager.RemoveMeshObject(this);
    }

    public void OnDisable()
    {
        SceneManager.RemoveMeshObject(this);
    }

    public void OnEnable()
    {
        SceneManager.AddMeshObject(this);
    }
}
