using System.Numerics;
using Vortice.Mathematics;

namespace SpirEngine.Mesh;

public class Mesh
{
    private const int __lifetimeInSeconds = 60;

    private Vector3[] _vertices;
    private UInt3[] _indices;

    private int uses;
    private float _remainedLifetime = __lifetimeInSeconds;

    internal uint indexOffset { get; private set; }
    internal bool isLoaded { get; private set; } = false;
    internal readonly string meshPath = null;

    internal Mesh(Vector3[] vertices, UInt3[] indices)
    {
        isLoaded = true;
        _vertices = vertices;
        _indices = indices;
    }

    internal Mesh(string path)
    {
        isLoaded = false;
        meshPath = path;
    }

    internal void AddUses()
    {
        _remainedLifetime = __lifetimeInSeconds;
        Interlocked.Increment(ref uses);
    }

    internal void RemoveUses()
    {
        Interlocked.Decrement(ref uses);
    }

    internal bool IsLifetimeEnded
    {
        get
        {
            if (uses > 0) return false;
            _remainedLifetime -= Time.UnscaledDeltaTime;
            return _remainedLifetime < 0;
        }
    }

    internal void Load(Vector3[] vertices, UInt3[] indices)
    {
        isLoaded = true;
        _vertices = vertices;
        _indices = indices;
    }

    internal int VerticesCount => _vertices.Length;
    internal int IndicesCount => _indices.Length;

    internal void CopyTo(Vector4[] vertices, UInt4[] indices, ref uint verticesOffset, ref uint indicesOffset)
    {
        if (!isLoaded)
            throw new InvalidOperationException("Mesh isn't loaded");

        indexOffset = indicesOffset;
        for (var i = 0; i < _indices.Length; i++)
        {
            var t = _indices[i];
            indices[indicesOffset++] = new(t.X + verticesOffset, t.Y + verticesOffset, t.Z + verticesOffset, 0);
        }

        for (var i = 0; i < _vertices.Length; i++)
        {
            var t = _vertices[i];
            vertices[verticesOffset++] = new(t, 0);
        }
    }
}
