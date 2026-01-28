using System.Numerics;

namespace SpirEngine;

public sealed class Transform
{
    private Transform? _parent;
    private readonly List<Transform> _children = [];

    public readonly GameObject GameObject;

    public Transform(GameObject gameObject)
    {
        GameObject = gameObject;
    }

    public Vector3 Position = Vector3.Zero;
    public Quaternion Rotation = Quaternion.Identity;
    public Vector3 Scale = Vector3.One;

    public Matrix4x4 ObjectToParentMatrix =>
        Matrix4x4.CreateScale(Scale) *
        Matrix4x4.CreateFromQuaternion(Rotation) *
        Matrix4x4.CreateTranslation(Position);
    public Matrix4x4 ParentToObjectMatrix =>
        Matrix4x4.CreateTranslation(-Position) *
        Matrix4x4.CreateFromQuaternion(Quaternion.Inverse(Rotation)) *
        Matrix4x4.CreateScale(1 / Scale.X, 1 / Scale.Y, 1 / Scale.Z);

    private bool _isDirty = true;
    public void MarkDirty()
    {
        _isDirty = true;
        foreach (var child in _children)
        {
            child.MarkDirty();
        }
    }

    private Matrix4x4 _cachedToWorldMatrix;
    private Matrix4x4 _cachedFromWorldMatrix;

    public Matrix4x4 ObjectToWorldMatrix
    {
        get => GetCached(
            ref _cachedToWorldMatrix,
            () => _parent == null ? ObjectToParentMatrix : ObjectToParentMatrix * _parent.ObjectToWorldMatrix);
    }
    public Matrix4x4 WorldToObjectMatrix
    {
        get => GetCached(
            ref _cachedFromWorldMatrix,
            () => _parent == null ? ParentToObjectMatrix : ParentToObjectMatrix * _parent.WorldToObjectMatrix);
    }

    private T GetCached<T>(ref T cachedValue, Func<T> calculateCache) where T : struct
    {
        if (_isDirty)
        {
            cachedValue = calculateCache();
            _isDirty = false;
        }
        return cachedValue;
    }

    public void SetParent(Transform parent)
    {
        if (parent == null) RemoveParent();

        var localMatrix = ObjectToWorldMatrix * parent.WorldToObjectMatrix;
        Matrix4x4.Decompose(localMatrix, out Scale, out Rotation, out Position);
        _parent = parent;
        parent._children.Add(this);
    }
    public void AppendChild(Transform child) => child.SetParent(this);

    public void RemoveParent()
    {
        if (_parent == null) return;

        var worldMatrix = ObjectToWorldMatrix;
        Matrix4x4.Decompose(worldMatrix, out Scale, out Rotation, out Position);
        _parent._children.Remove(this);
        _parent = null;
    }
    public void RemoveChild(Transform child) => child.RemoveParent();

    public GameObject? Parent => _parent?.GameObject;
    public IEnumerable<GameObject> Children => _children.Select(x => x.GameObject);
}
