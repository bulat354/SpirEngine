using SpirEngine.Extensions;
using System.Numerics;

namespace SpirEngine;

/// <summary>
/// Resets <see cref="Transform.isDirty"/> statuses
/// </summary>
/// <remarks>Must be called before or after <see cref="GameObjectsSystem"/> and other systems that uses <see cref="Transform.isDirty"/> status</remarks>
internal class TransformUndirtySystem : ISystem
{
    public void Initialize() { }

    public void Render() { }

    public void Update()
    {
        Parallel.ForEach(GameObject.GetRootObjects(), Undirty);
    }

    private void Undirty(GameObject gameObject)
    {
        gameObject.Transform.Undirty();
        foreach (var obj in gameObject.Children)
            Undirty(obj);
    }
}

public sealed class Transform
{
    public readonly GameObject GameObject;
	public Transform? Parent => GameObject.Parent?.Transform;

	internal Transform(GameObject gameObject)
	{
		GameObject = gameObject;
	}

	private Vector3 position = Vector3.Zero;
	public Vector3 Position { get => position; set { position = value; MarkDirty(); } }

	private Quaternion rotation = Quaternion.Identity;
    public Quaternion Rotation { get => rotation; set { rotation = value; MarkDirty(); } }

    private Vector3 scale = Vector3.One;
    public Vector3 Scale { get => scale; set { scale = value; MarkDirty(); } }

    public Vector3 Forward  => Vector3.UnitZ.Transformed(Rotation);
    public Vector3 Left     => Vector3.UnitX.Transformed(Rotation);
    public Vector3 Up       => Vector3.UnitY.Transformed(Rotation);
    public Vector3 Backward => -Forward;
    public Vector3 Right    => -Left;
    public Vector3 Down     => -Up;

    internal bool isDirty { get; private set; }
    internal void MarkDirty()
	{
        isDirty = true;
		_dirtyObjectToWorld = true;
		_dirtyWorldToObject = true;
	}
    internal void Undirty()
    {
        isDirty = false;
    }

    public Matrix4x4 ObjectToParentMatrix =>
        Matrix4x4.CreateScale(Scale) *
        Matrix4x4.CreateFromQuaternion(Rotation) *
        Matrix4x4.CreateTranslation(Position);
    public Matrix4x4 ParentToObjectMatrix =>
        Matrix4x4.CreateTranslation(-Position) *
        Matrix4x4.CreateFromQuaternion(Quaternion.Inverse(Rotation)) *
        Matrix4x4.CreateScale(1 / Scale.X, 1 / Scale.Y, 1 / Scale.Z);

    private bool _dirtyObjectToWorld = true;
	private Matrix4x4 _cachedObjectToWorld;
    public Matrix4x4 ObjectToWorldMatrix
    {
        get
        {
            if (_dirtyObjectToWorld)
                _cachedObjectToWorld = Parent == null ? ObjectToParentMatrix : ObjectToParentMatrix * Parent.ObjectToWorldMatrix;
            _dirtyObjectToWorld = false;
            return _cachedObjectToWorld;
        }
    }

    private bool _dirtyWorldToObject = true;
    private Matrix4x4 _cachedWorldToObject;
    public Matrix4x4 WorldToObjectMatrix
    {
        get
        {
            if (_dirtyWorldToObject)
                _cachedWorldToObject = Parent == null ? ParentToObjectMatrix : ParentToObjectMatrix * Parent.WorldToObjectMatrix;
            _dirtyWorldToObject = false;
            return _cachedWorldToObject;
        }
    }
}
