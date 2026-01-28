using SpirEngine.Collections;
using SpirEngine.Components;
using System.Numerics;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Scene;

[StructLayout(LayoutKind.Sequential)]
internal struct FrameUniformData
{
    // Main data
    public Matrix4x4 CameraToWorld;
    public Vector2 FieldOfView;

    // Buffer sizes
    public uint VerticesCount;
    public uint IndicesCount;
    public uint MeshNodesCount;
    public uint MeshObjectsCount;

    public Vector2 _padding;
}

public static class SceneManager
{
    private static GraphicsDevice _device;

    private static Dictionary<Guid, GameObject> _sceneObjects;
    private static MeshObjectsCollection _meshObjectsCollection;

    private static DeviceBuffer _perFrameBuffer;
    private static ResourceLayout _resourceLayout;
    private static ResourceSet _resourceSet;

    internal static void Initialize(GraphicsDevice device)
    {
        _device = device;
        _meshObjectsCollection = new MeshObjectsCollection(device);

        _sceneObjects = new Dictionary<Guid, GameObject>();
        _resourceLayout = _device.CreateResourceLayout(new ResourceLayoutElementDescription("FrameData", ResourceKind.UniformBuffer, ShaderStages.Vertex | ShaderStages.Fragment));
        _perFrameBuffer = _device.CreateBuffer((uint)Marshal.SizeOf<FrameUniformData>(), BufferUsage.UniformBuffer | BufferUsage.Dynamic);
        _resourceSet = _device.CreateResourceSet(_resourceLayout, _perFrameBuffer);
    }

    internal static void AddObject(GameObject gameObject)
    {
        _sceneObjects.Add(gameObject.InstanceId, gameObject);
    }

    internal static void AddMeshObject(MeshComponent meshComponent)
    {
        _meshObjectsCollection.Add(meshComponent);
    }

    internal static void RemoveObject(GameObject gameObject)
    {
        _sceneObjects.Remove(gameObject.InstanceId);
    }

    internal static void RemoveMeshObject(MeshComponent meshComponent)
    {
        _meshObjectsCollection.Remove(meshComponent);
    }

    internal static ResourceLayout[] GetLayouts() => [
        _resourceLayout,
        _meshObjectsCollection.ResourceLayout,
        _meshObjectsCollection.MeshesCollection.ResourceLayout,
    ];

    internal static void OnUpdate(float aspectRatio)
    {
        var objectsSnapshot = _sceneObjects.Values.Where(o => o.IsEnabled).ToArray();
        Parallel.ForEach(objectsSnapshot, o => o.Update());

        _meshObjectsCollection.Sync();
        _device.UpdateBuffer(_perFrameBuffer, 0, GetFrameData(aspectRatio));
    }

    private static FrameUniformData GetFrameData(float aspectRatio) => new FrameUniformData
    {
        CameraToWorld = Camera.MainCamera?.GameObject.Transform.ObjectToWorldMatrix ?? default,
        FieldOfView = new Vector2(1, aspectRatio) * (Camera.MainCamera?.FieldOfView ?? 90),

        VerticesCount = _meshObjectsCollection.MeshesCollection.VerticesBufferSize,
        IndicesCount = _meshObjectsCollection.MeshesCollection.IndicesBufferSize,
        MeshNodesCount = _meshObjectsCollection.MeshesCollection.NodesBufferSize,
        MeshObjectsCount = _meshObjectsCollection.BufferSize,
    };

    internal static void OnDraw()
    {
        
    }

    internal static void Dispose()
    {
        _meshObjectsCollection.Dispose();
        _resourceSet.Dispose();
        _perFrameBuffer.Dispose();
        _resourceLayout.Dispose();
    }
}
