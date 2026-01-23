using SpirEngine.MeshUtilities;
using SpirEngine.Utils;
using System.Numerics;
using System.Text;

namespace SpirEngine.Resources;

internal class MeshLoader : IResourceLoader<Mesh>
{
    public IEnumerable<Mesh> Load(IEnumerable<string> paths)
    {
        Console.WriteLine("Importing mesh files...");

        var meshes = new List<Mesh>();
        foreach (var path in paths)
        {
            if (!path.EndsWith(".mesh"))
            {
                Console.Error.WriteLine($"'{path}': File has wrong format");
                continue;
            }

            using var reader = new BinaryReader(File.OpenRead(path), encoding: Encoding.UTF8, leaveOpen: false);

            var id = reader.ReadGuid();
            var verticesCount = reader.ReadInt32();
            if (verticesCount <= 0)
            {
                Console.Error.WriteLine($"'{path}': Mesh has no vertices");
                continue;
            }
            var vertices = new Vector3[verticesCount];
            for (int i = 0; i < verticesCount; i++)
            {
                vertices[i] = reader.ReadVector3();
            }

            var indicesCount = reader.ReadInt32();
            if (indicesCount <= 0)
            {
                Console.Error.WriteLine($"'{path}': Mesh has no indices");
                continue;
            }
            var indices = new uint[indicesCount];
            for (int i = 0; i < indicesCount; i++)
            {
                indices[i] = reader.ReadUInt32();
            }

            var nodesCount = reader.ReadInt32();
            if (nodesCount <= 0)
            {
                Console.Error.WriteLine($"'{path}': Mesh has no indices");
                continue;
            }
            var tree = new BVHTreeNode[nodesCount];
            for (int i = 0; i < nodesCount; i++)
            {
                tree[i] = new BVHTreeNode
                {
                    Min = reader.ReadVector3(),
                    Max = reader.ReadVector3(),
                    Count = reader.ReadInt32(),
                    LeftChild = reader.ReadUInt32(),
                };
            }

            meshes.Add(new Mesh(id, path, vertices, indices, tree));
        }
        return meshes;
    }
}
