using SpirEngine.Rendering;
using System.Buffers;
using System.Numerics;

namespace SpirEngine.Mesh;

public class Meshes : ISystem
{
    private static readonly List<Mesh> _meshes = new();
    private static readonly Dictionary<string, Mesh> _meshesByPath = new();

    private static ShaderBuffer _verticesBuffer;
    private static ShaderBuffer _indicesBuffer;

    private static bool _isDirty = true;

    public static Mesh Get(string path)
    {
        lock (_meshes)
        {
            var fullPath = Path.GetFullPath(Path.ChangeExtension(path, ".mesh"));
            if (_meshesByPath.TryGetValue(fullPath, out var mesh))
                return mesh;

            var result = new Mesh(fullPath);
            _meshesByPath.Add(fullPath, result);
            _meshes.Add(result);
            _isDirty = true;
            return result;
        }
    }

    public static Mesh Get(Vector3[] vertices, uint[] indices)
    {
        lock (_meshes)
        {
            var result = new Mesh(vertices, indices);
            _meshes.Add(result);
            _isDirty = true;
            return result;
        }
    }

    public void Initialize()
    {
        _verticesBuffer = ShaderBuffer.BuildStructured<Vector3>("VerticesBuffer", 2048, 0);
        _indicesBuffer = ShaderBuffer.BuildStructured<uint>("IndicesBuffer", 2048, 0);
    }

    public void Update()
    {
        CheckLifeTimes();
        LoadMeshes();

        if (!_isDirty) return;
        _isDirty = false;

        var totalCount = _meshes.Aggregate((0, 0), (s, a) => (s.Item1 + a.VerticesCount, s.Item2 + a.IndicesCount));
        var allVertices = ArrayPool<Vector3>.Shared.Rent(totalCount.Item1);
        var allIndices = ArrayPool<uint>.Shared.Rent(totalCount.Item2);

        try
        {
            var verticesIndex = 0U;
            var indicesIndex = 0U;
            foreach (var mesh in _meshes)
            {
                mesh.CopyTo(allVertices, allIndices, ref verticesIndex, ref indicesIndex);
            }

            _verticesBuffer.EnsureCapacity(verticesIndex);
            _indicesBuffer.EnsureCapacity(indicesIndex);

            _verticesBuffer.WriteData(allVertices, 0, totalCount.Item1);
            _indicesBuffer.WriteData(allIndices, 0, totalCount.Item2);
        }
        finally
        {
            ArrayPool<Vector3>.Shared.Return(allVertices);
            ArrayPool<uint>.Shared.Return(allIndices);
        }
    }

    private static void CheckLifeTimes()
    {
        var expiredMeshes = _meshes.Where(x => x.IsLifetimeEnded).ToArray();
        foreach (var mesh in expiredMeshes)
        {
            _meshes.Remove(mesh);
            _isDirty = true;
        }
    }

    private static void LoadMeshes()
    {
        Parallel.ForEach(_meshes, mesh => MeshLoader.LoadMesh(mesh));
    }

    public void Render() { }
}
