using SharpGen.Runtime;
using SpirEngine.Rendering;
using System.Buffers;
using System.Numerics;
using System.Runtime.InteropServices;
using Vortice.Mathematics;

namespace SpirEngine.Mesh;

public class Meshes : ISystem, IDisposable
{
    private static readonly List<Mesh> _meshes = new();
    private static readonly Dictionary<string, Mesh> _meshesByPath = new();

    private static StructuredShaderBuffer<Vector4> _verticesBuffer;
    private static StructuredShaderBuffer<UInt4> _indicesBuffer;
    private static StructuredShaderBuffer<TriangleAccel> _trianglesBuffer;
    private static BufferProperty<uint> _trianglesCountBuffer;
    private static TrianglesBuilderPipeline _trianglesBuilder;
    private static StagingBuffer<TriangleAccel> _stagingBuffer;

    private static bool _isDirty = true;

    public static Mesh Get(string path)
    {
        lock (_meshes)
        {
            var fullPath = Path.GetFullPath(Path.ChangeExtension(path, ".mesh"));
            if (_meshesByPath.TryGetValue(fullPath, out var mesh))
                return mesh;

            var result = new Mesh(Path.GetFullPath(path));
            Add(fullPath, result);
            return result;
        }
    }

    public static Mesh Get(Vector3[] vertices, UInt3[] indices)
    {
        lock (_meshes)
        {
            var result = new Mesh(vertices, indices);
            Add(result);
            return result;
        }
    }

    private static void Add(string path, Mesh mesh)
    {
        _meshesByPath.Add(path, mesh);
        _meshes.Add(mesh);
        _isDirty = true;
    }

    private static void Add(Mesh mesh)
    {
        _meshes.Add(mesh);
        _isDirty = true;
    }

    public void Initialize()
    {
        _trianglesBuilder = new TrianglesBuilderPipeline();

        _verticesBuffer = new StructuredShaderBuffer<Vector4>("VerticesBuffer", 2048);
        _trianglesBuilder.AddBuffer(_verticesBuffer, 1, 0);
        //App.AddBuffer(_verticesBuffer, 1, 0);

        _indicesBuffer = new StructuredShaderBuffer<UInt4>("IndicesBuffer", 2048);
        _trianglesBuilder.AddBuffer(_indicesBuffer, 1, 1);
        //App.AddBuffer(_indicesBuffer, 1, 1);

        _trianglesBuffer = new StructuredShaderBuffer<TriangleAccel>("TrianglesBuffer", 1024, false);
        _trianglesBuilder.AddBuffer(_trianglesBuffer, 2, 0);
        App.AddBuffer(_trianglesBuffer, 1, 0);

        _trianglesCountBuffer = _trianglesBuilder.AddFrameDataProperty<uint>();

        _trianglesBuilder.Initialize();

        _stagingBuffer = new StagingBuffer<TriangleAccel>(_trianglesBuffer, 5);
    }

    public void Update()
    {
        CheckLifeTimes();
        LoadMeshes();

        if (!_isDirty) return;
        //_isDirty = false;

        var (verticesCount, indicesCount) = _meshes.Aggregate((0, 0), (s, a) => (s.Item1 + a.VerticesCount, s.Item2 + a.IndicesCount));
        var allVertices = ArrayPool<Vector4>.Shared.Rent(verticesCount);
        var allIndices = ArrayPool<UInt4>.Shared.Rent(indicesCount);

        try
        {
            var verticesOffset = 0U;
            var indicesOffset = 0U;
            foreach (var mesh in _meshes)
            {
                mesh.CopyTo(allVertices, allIndices, ref verticesOffset, ref indicesOffset);
            }

            var tCount = indicesOffset;
            _verticesBuffer.EnsureCapacity(verticesOffset);
            _indicesBuffer.EnsureCapacity(indicesOffset);
            _trianglesBuffer.EnsureCapacity(tCount);

            _verticesBuffer.WriteData(allVertices, 0, verticesCount);
            _indicesBuffer.WriteData(allIndices, 0, indicesCount);
            _trianglesCountBuffer.WriteData(tCount);

            _trianglesBuilder.TrianglesCount = tCount;
        }
        finally
        {
            ArrayPool<Vector4>.Shared.Return(allVertices);
            ArrayPool<UInt4>.Shared.Return(allIndices);
        }

        _trianglesBuilder.Update();
    }

    public void Render()
    {
        if (!_isDirty) return;
        _isDirty = false;

        _trianglesBuilder.Render();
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

    public static Mesh Cube => GetCubeMesh();
    private static Mesh GetCubeMesh()
    {
        lock (_meshes)
        {
            var path = "Cube.mesh";
            if (_meshesByPath.TryGetValue(path, out var mesh))
                return mesh;

            mesh = new Mesh([
                new Vector3(0, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0), new Vector3(1, 0, 0),
                new Vector3(0, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 1, 1), new Vector3(0, 1, 1),
            ], [
                new(0, 2, 1),    new(0, 3, 2), // back
                new(4, 6, 5),    new(4, 7, 6), // front
                new(0, 7, 4),    new(0, 1, 7), // right
                new(3, 6, 2),    new(3, 5, 6), // left
                new(1, 6, 7),    new(1, 2, 6), // top
                new(0, 5, 3),    new(0, 4, 5), // bottom
            ]);
            Add(path, mesh);
            return mesh;
        }
    }

    public void Dispose()
    {
        _trianglesBuilder?.Dispose();
        _stagingBuffer?.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
internal struct TriangleAccel
{
    Matrix3x4 Matrix;
}
