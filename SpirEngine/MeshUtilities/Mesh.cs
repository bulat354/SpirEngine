using SpirEngine.Components;
using SpirEngine.Interfaces;
using System.Numerics;

namespace SpirEngine.MeshUtilities;

public class Mesh : IInstantiated
{
    public readonly Guid InstanceId = Guid.NewGuid();
    internal readonly string FilePath;

    internal readonly Vector3[] Vertices;
    internal readonly uint[] Indices;
    internal readonly BVHTree Tree;

    internal Mesh(Guid id, string path, Vector3[] vertices, uint[] indices, BVHTreeNode[] tree)
    {
        Vertices = vertices;
        Indices = indices;
        Tree = new BVHTree(tree);
        FilePath = path;
        InstanceId = id;
    }

    Guid IInstantiated.InstanceId => throw new NotImplementedException();
}
