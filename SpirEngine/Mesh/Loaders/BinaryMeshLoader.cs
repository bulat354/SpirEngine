using SpirEngine.Core.Extensions;
using System.Numerics;
using System.Text;

namespace SpirEngine.Mesh.Loaders;

internal class BinaryMeshLoader : IMeshLoader
{
    public void Load(string path, out Vector3[] vertices, out uint[] indices)
    {
        using var reader = new BinaryReader(File.OpenRead(path), Encoding.UTF8, false);

        var verticesCount = reader.ReadInt32();
        var indicesCount = reader.ReadInt32();
        vertices = new Vector3[verticesCount];
        indices = new uint[indicesCount];

        for (var i = 0; i < verticesCount; i++)
            vertices[i] = reader.ReadVector3();
        for (var i = 0; i < indicesCount; i++)
            indices[i] = reader.ReadUInt32();
    }

    public static void Save(string path, Vector3[] vertices, uint[] indices)
    {
        using var writer = new BinaryWriter(File.OpenWrite(path), Encoding.UTF8, false);

        writer.Write(vertices.Length);
        writer.Write(indices.Length);

        for (var i = 0; i < vertices.Length; i++)
            writer.Write(vertices[i]);
        writer.Flush();
        for (var i = 0; i < indices.Length; i++)
            writer.Write(indices[i]);
        writer.Flush();
    }
}
