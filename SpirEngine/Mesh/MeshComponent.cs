namespace SpirEngine.Mesh;

public sealed class MeshComponent : Component
{
    private Mesh? _mesh;
    public Mesh? Mesh { get => _mesh; set => SetMesh(_mesh); }

    private void SetMesh(Mesh? mesh)
    {
        _mesh?.RemoveUses();
        mesh?.AddUses();
        _mesh = mesh;
    }

    public override void OnCreate()
    {
        MeshObjects.Add(this);
    }

    public override void OnDestroy()
    {
        MeshObjects.Remove(this);
        _mesh?.RemoveUses();
    }
}
