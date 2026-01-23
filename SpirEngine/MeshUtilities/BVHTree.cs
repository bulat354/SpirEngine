using System.Numerics;
using System.Runtime.InteropServices;

namespace SpirEngine.MeshUtilities;

internal class BVHTree
{
    public readonly BVHTreeNode[] Nodes;

    public int Count => Nodes.Length;

    internal BVHTree(BVHTreeNode[] nodes)
    {
        Nodes = nodes;
    }
}

[StructLayout(LayoutKind.Sequential)]
internal struct BVHTreeNode
{
    /// <summary>
    /// Min of bounding box
    /// </summary>
    public Vector3 Min;
    /// <summary>
    /// Index of left child (right child = left + 1) or index of first vertex
    /// </summary>
    public uint LeftChild;

    /// <summary>
    /// Max of bounding box
    /// </summary>
    public Vector3 Max;
    /// <summary>
    /// Count of vertices in node (> 0 mean its leaf node)
    /// </summary>
    public int Count;

    public BVHTreeNode() { }

    public BVHTreeNode(BVHTreeNode node, uint childrenOffset, uint indexOffset)
    {
        Min = node.Min;
        Max = node.Max;
        Count = node.Count;
        LeftChild = node.LeftChild + (node.Count < 1 ? childrenOffset : indexOffset);
    }
}

internal static class BVHBuilder
{
    public static BVHTree BuildTree(Vector3[] vertices, uint[] indices, int minLeafCapacity, int depth)
    {
        // todo: implement code
        var root = new BVHTreeNode
        {
            Min = MinComponent(vertices),
            Max = MaxComponent(vertices),
            Count = indices.Length,
            LeftChild = 0,
        };
        return new BVHTree([root]);
    }

    private static Vector3 MinComponent(Vector3 a, Vector3 b)
        => new Vector3(float.Min(a.X, b.X), float.Min(a.Y, b.Y), float.Min(a.Z, b.Z));
    private static Vector3 MinComponent(params Vector3[] vertices) 
        => vertices.Aggregate(Vector3.One * float.MaxValue, (a, b) => MinComponent(a, b));

    private static Vector3 MaxComponent(Vector3 a, Vector3 b)
        => new Vector3(float.Max(a.X, b.X), float.Max(a.Y, b.Y), float.Max(a.Z, b.Z));
    private static Vector3 MaxComponent(params Vector3[] vertices)
        => vertices.Aggregate(Vector3.Zero, (a, b) => MaxComponent(a, b));
}
