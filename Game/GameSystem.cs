using SpirEngine;
using SpirEngine.Components;
using SpirEngine.Mesh;

namespace Game;

public class GameSystem : IExternalSystem
{
    public void Start()
    {
        //Cursor.Locked = true;
        //Cursor.Visible = false;

        var cameraObj = GameObject.Instantiate();
        cameraObj.AddComponent<Camera>();
        cameraObj.AddComponent<EditorCameraController>();

        var cubeMesh = Meshes.Cube;
        var cube = GameObject.Instantiate();
        var cubeComp = cube.AddComponent<MeshComponent>();
        cubeComp.Mesh = cubeMesh;
        cube.Transform.Position += new System.Numerics.Vector3(5, 0, 0);
    }

    public void Initialize()
    {
        App.CapFPS(144);
    }

    public void Render() { }
    public void Update() { }
}
