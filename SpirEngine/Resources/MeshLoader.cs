using SpirEngine.MeshUtilities;
using SpirEngine.Utils;
using System.Numerics;
using System.Text;

namespace SpirEngine.Resources;

internal class MeshLoader
{
    public Mesh Load(string path)
    {
        Console.WriteLine($"'{path}': Importing mesh file...");

        if (!path.EndsWith(".mesh"))
            throw new ArgumentException($"'{path}': File has wrong format");

        using var reader = new BinaryReader(File.OpenRead(path), encoding: Encoding.UTF8, leaveOpen: false);

        var id = reader.ReadGuid();
        var verticesCount = reader.ReadInt32();
        if (verticesCount <= 0)
            throw new ArgumentException($"'{path}': Mesh has no vertices");
        var vertices = new Vector3[verticesCount];
        for (int i = 0; i < verticesCount; i++)
        {
            vertices[i] = reader.ReadVector3();
        }

        var indicesCount = reader.ReadInt32();
        if (indicesCount <= 0)
            throw new ArgumentException($"'{path}': Mesh has no indices");
        var indices = new uint[indicesCount];
        for (int i = 0; i < indicesCount; i++)
        {
            indices[i] = reader.ReadUInt32();
        }

        var nodesCount = reader.ReadInt32();
        if (nodesCount <= 0)
            throw new ArgumentException($"'{path}': Mesh has no BVH nodes");
        var tree = new BVHTreeNode[nodesCount];
        for (int i = 0; i < nodesCount; i++)
        {
            tree[i] = new BVHTreeNode
            {
                Min = reader.ReadVector3(),
                Max = reader.ReadVector3(),
                Count = reader.ReadInt32(),
                LeftChild = reader.ReadInt32(),
            };
        }

        return new Mesh(id, vertices, indices, tree);
    }

    public void Save(Mesh mesh, string directory)
    {
        var fullPath = Path.Combine(directory, mesh.InstanceId + ".mesh");
        using var writer = new BinaryWriter(File.OpenWrite(fullPath), encoding: Encoding.UTF8, leaveOpen: false);

        writer.Write(mesh.InstanceId);
        writer.Write(mesh.Vertices.Length);
        for (int i = 0; i < mesh.Vertices.Length; i++)
        {
            writer.Write(mesh.Vertices[i]);
        }
        writer.Flush();

        writer.Write(mesh.Indices.Length);
        for (int i = 0; i < mesh.Indices.Length; i++)
        {
            writer.Write(mesh.Indices[i]);
        }
        writer.Flush();

        writer.Write(mesh.Tree.Count);
        foreach (var node in mesh.Tree.Nodes)
        {
            writer.Write(node.Min);
            writer.Write(node.Max);
            writer.Write(node.Count);
            writer.Write(node.LeftChild);
        }
        writer.Flush();
    }
}
