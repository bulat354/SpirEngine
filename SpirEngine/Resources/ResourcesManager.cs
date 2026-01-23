using SpirEngine.Collections;
using SpirEngine.Components;
using Veldrid;

namespace SpirEngine.Resources;

internal class ResourcesManager
{
    private static ResourcesManager _instance;

	private readonly GraphicsDevice _device;

	private MeshesCollection _meshes;
	private MeshObjectsCollection _meshObjects;

	public ResourcesManager(GraphicsDevice device)
	{
		if (_instance != null) throw new InvalidOperationException("ResourcesManager already created");
		_instance = this;
		_device = device;
	}
}
