using SpirEngine.Mesh.Loaders;
using System.Numerics;
using Vortice.Mathematics;

namespace SpirEngine.Mesh;

public interface IMeshLoader
{
    void Load(string path, out Vector3[] vertices, out UInt3[] indices);
}

public static class MeshLoader
{
    private static readonly Dictionary<string, IMeshLoader> _meshLoaders = new();

    public static void AddLoader(string fileExtension, IMeshLoader loader) => _meshLoaders.Add(fileExtension, loader);

    internal static void LoadMesh(Mesh mesh)
    {
        if (mesh.isLoaded) return;

        IMeshLoader loader;
        var binaryMesh = Path.ChangeExtension(mesh.meshPath, ".mesh");
        if (File.Exists(binaryMesh))
            loader = new BinaryMeshLoader();
        else
            loader = _meshLoaders[Path.GetExtension(mesh.meshPath)];
        loader.Load(mesh.meshPath, out var vertices, out var indices);
        if (loader is not BinaryMeshLoader)
            BinaryMeshLoader.Save(binaryMesh, vertices, indices);
        mesh.Load(vertices, indices);
    }
}
