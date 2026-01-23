using SpirEngine.Interfaces;
using SpirEngine.MeshUtilities;

namespace SpirEngine.Components;

public class MeshComponent : Component, IInstantiated
{
    public Mesh Mesh { get; set; }
    public Guid InstanceId => GameObject.InstanceId;
}
