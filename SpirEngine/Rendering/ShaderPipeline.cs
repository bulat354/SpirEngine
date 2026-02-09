using SpirEngine.Extensions;
using Veldrid;

namespace SpirEngine.Rendering;

public abstract class ShaderPipeline : IDisposable
{
    protected readonly List<List<ShaderBuffer>> buffers = new();
    protected ResourceSet[] resourceSets = [];
    protected ResourceLayout[] resourceLayouts = [];
    protected Shader[] shaders = [];
    protected Pipeline pipeline;
    protected DynamicShaderBuffer _frameBuffer = new DynamicShaderBuffer("FrameData");
    protected Fence fence;

    public void AddBuffer(ShaderBuffer buffer, int set, int binding)
    {
        if (pipeline != null)
            throw new InvalidOperationException("Cant add buffer after pipeline initialization");

        while (buffers.Count <= set)
            buffers.Add(new List<ShaderBuffer>());
        var list = buffers[set];

        while (list.Count <= binding)
            list.Add(null);
        if (list[binding] != null)
            throw new InvalidOperationException($"Buffer (set: {set}, binding: {binding}) already added");
        list[binding] = buffer;

        buffer.AddStages(Stages);
    }

    public BufferProperty<T> AddFrameDataProperty<T>() where T : unmanaged
        => _frameBuffer.AddProperty<T>();

    public void Initialize()
    {
        AddBuffer(_frameBuffer, 0, 0);

        CreateResources();
        shaders = LoadShaders();
        pipeline = CreatePipeline();
        fence = App.Factory.CreateFence(false);
    }

    private void CreateResources()
    {
        resourceSets = new ResourceSet[buffers.Count];
        resourceLayouts = new ResourceLayout[buffers.Count];
        for (int i = 0; i < buffers.Count; i++)
        {
            var buffers = this.buffers[i];
            if (buffers.Count == 0)
                throw new InvalidOperationException($"Resource set {i} is empty");

            var desc = new ResourceLayoutElementDescription[buffers.Count];
            var devices = new DeviceBuffer[buffers.Count];
            for (int b = 0; b < buffers.Count; b++)
            {
                var buffer = buffers[b];
                if (buffer == null)
                    throw new InvalidOperationException($"Buffer with binding {b} is null. Gaps between bindings is not allowed");
                buffer.Initialize();
                desc[b] = new(buffer.Name, buffer.ResourceKind, Stages);
                devices[b] = buffer.Buffer;
            }
            resourceLayouts[i] = App.GraphicsDevice.CreateResourceLayout(desc);
            resourceSets[i] = App.GraphicsDevice.CreateResourceSet(resourceLayouts[i], devices);
        }
    }

    protected abstract Pipeline CreatePipeline();
    protected abstract Shader[] LoadShaders();
    protected abstract ShaderStages Stages { get; }

    protected ShaderDescription LoadShader(string path, ShaderStages stages)
    {
        var bytes = File.ReadAllBytes(path);
        return new ShaderDescription(stages, bytes, "main");
    }

    public abstract void Render();

    protected abstract void SetResourceSet(uint slot, ResourceSet rs);

    protected void SetResources()
    {
        for (int i = 0; i < resourceSets.Length; i++)
        {
            SetResourceSet((uint)i, resourceSets[i]);
        }
    }

    /// <summary>
    /// Recreates dirty sets and some other stuff. Must be called before render.
    /// </summary>
    public void Update()
    {
        _frameBuffer.Update();
        for (int i = 0; i < buffers.Count; i++)
        {
            var buffers = this.buffers[i];
            var dirty = buffers.Any(x => x.IsDirty);

            if (dirty)
            {
                buffers.ForEach(x => x.MarkUndirty());
                resourceSets[i]?.Dispose();
                resourceSets[i] = App.GraphicsDevice.CreateResourceSet(resourceLayouts[i], [.. buffers.Select(x => x.Buffer)]);
            }
        }
    }

    public virtual void Dispose()
    {
        fence.Dispose();
        foreach (var shader in shaders)
            shader?.Dispose();
        foreach (var set in resourceSets)
            set?.Dispose();
        foreach (var buffers in buffers)
            foreach (var buffer in buffers)
                if (buffer != null && !buffer.IsDisposed)
                    buffer.Dispose();
        buffers.Clear();
        foreach (var layout in resourceLayouts)
            layout?.Dispose();
        pipeline?.Dispose();
    }
}
