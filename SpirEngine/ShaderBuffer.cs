using SpirEngine.Extensions;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Rendering;

internal class BufferSystem : ISystem, IDisposable
{
	public void Dispose() => ShaderBuffer.DisposeAll();
	public void Initialize() => ShaderBuffer.Initialize();
    public void Update() { }
	public void Render() => ShaderBuffer.SetResources();
}

internal class ShaderBuffer : IDisposable
{
    private static readonly List<ShaderBuffer> _buffers = new();

    private static ResourceLayout[] _resourceLayouts;
    private static ResourceSet[] _resourceSets;
	private static bool _initialized = false;

	private readonly string _name;
	private readonly int _set = 0;
	private readonly uint _structSize;
	private readonly BufferKind _bufferKind;
	private readonly ResourceKind _resourceKind;
    private uint _capacity;
    private int _binding = 0;
    private DeviceBuffer _buffer;

	public uint Capacity => _capacity;

	public static ShaderBuffer BuildStructured<T>(string name, uint capacity, int set)
		where T : unmanaged
		=> new ShaderBuffer(name, capacity, (uint)Marshal.SizeOf<T>(), set, BufferKind.Structured);
    public static ShaderBuffer BuildUniform<T>(string name, int set)
        where T : unmanaged
        => new ShaderBuffer(name, 1, (uint)Marshal.SizeOf<T>(), set, BufferKind.Uniform);

    private ShaderBuffer(string name, uint capacity, uint structSize, int set, BufferKind bufferKind)
	{
		if (_initialized)
            throw new InvalidOperationException("You cannot create buffer after graphics pipeline initialization");

        _name = name;
        _structSize = structSize;
		_capacity = capacity;
		_set = set;
		_bufferKind = bufferKind;
		_resourceKind = bufferKind switch
		{
			BufferKind.Uniform => ResourceKind.UniformBuffer,
			BufferKind.Structured => ResourceKind.StructuredBufferReadOnly,
		};

        _buffers.Add(this);
	}

	public uint EnsureCapacity(uint capacity)
	{
		if (_capacity >= capacity) return _capacity;

        var set = _resourceSets[_set];
        var layout = _resourceLayouts[_set];
        var buffers = _buffers.Where(x => x._set == _set).ToArray();
        var deviceBuffers = new DeviceBuffer[buffers.Length];
        for (var i = 0; i < buffers.Length; i++)
        {
            deviceBuffers[buffers[i]._binding] = buffers[i]._buffer;
        }
        set.Dispose();
        _buffer.Dispose();

		while (_capacity < capacity)
			_capacity *= 2;
        CreateBuffer();
        deviceBuffers[_binding] = _buffer;
        set = App.GraphicsDevice.CreateResourceSet(layout, deviceBuffers);
		return _capacity;
    }

    public void WriteData<T>(T data) where T : unmanaged
        => App.GraphicsDevice.UpdateBuffer(_buffer, 0, data);
    public void WriteData<T>(T data, uint offset) where T : unmanaged
        => App.GraphicsDevice.UpdateBuffer(_buffer, offset * _structSize, data);
    public void WriteData<T>(T[] data, uint offset) where T : unmanaged
        => App.GraphicsDevice.UpdateBuffer(_buffer, offset * _structSize, data);
    public void WriteData<T>(Span<T> data, uint offset) where T : unmanaged
        => App.GraphicsDevice.UpdateBuffer(_buffer, offset * _structSize, data);
    public void WriteData<T>(ReadOnlySpan<T> data, uint offset) where T : unmanaged
        => App.GraphicsDevice.UpdateBuffer(_buffer, offset * _structSize, data);
    public void WriteData<T>(T[] data, uint offset, int count) where T : unmanaged
		=> App.GraphicsDevice.UpdateBuffer(_buffer, offset * _structSize, new ReadOnlySpan<T>(data, 0, count));

    public static void Initialize()
	{
		if (_initialized)
			throw new InvalidOperationException("BufferSystem is already initialized");

		_initialized = true;
        var setsCount = _buffers.Max(x => x._set) + 1;
		_resourceLayouts = new ResourceLayout[setsCount];
		_resourceSets = new ResourceSet[setsCount];
		for (int i = 0; i < setsCount; i++)
		{
			var buffers = _buffers.Where(x => x._set == i).ToArray();
			var layoutDescriptions = new ResourceLayoutElementDescription[buffers.Length];
			var deviceBuffers = new DeviceBuffer[buffers.Length];
			for (int b = 0; b < buffers.Length; b++)
			{
				layoutDescriptions[b] = new ResourceLayoutElementDescription(buffers[b]._name, buffers[b]._resourceKind, ShaderStages.Vertex | ShaderStages.Fragment);
				buffers[b].CreateBuffer();
				deviceBuffers[b] = buffers[b]._buffer;
				buffers[b]._binding = b;
			}
			_resourceLayouts[i] = App.GraphicsDevice.CreateResourceLayout(layoutDescriptions);
			_resourceSets[i] = App.GraphicsDevice.CreateResourceSet(_resourceLayouts[i], deviceBuffers);
		}
    }

	public static ResourceLayout[] ResourceLayouts => _resourceLayouts;

	private void CreateBuffer() => _buffer = _bufferKind switch
	{
		BufferKind.Structured => App.GraphicsDevice.CreateBuffer(_capacity * _structSize, BufferUsage.UniformBuffer | BufferUsage.Dynamic, _structSize, true),
		BufferKind.Uniform => App.GraphicsDevice.CreateBuffer(_structSize, BufferUsage.UniformBuffer | BufferUsage.Dynamic),
		_ => throw new NotSupportedException(_bufferKind + " is not supported buffer type"),
	};

    public static void SetResources()
	{
		for (var i = 0; i < _resourceSets.Length; i++)
		{
			if (_resourceSets[i] == null) continue;
            App.CommandList.SetGraphicsResourceSet((uint)i, _resourceSets[i]);
        }
	}

    public virtual void Dispose()
	{
		_buffer?.Dispose();
	}

	public static void DisposeAll()
    {
        foreach (var set in _resourceSets)
            set.Dispose();
        foreach (var buffer in _buffers)
            buffer.Dispose();
        foreach (var layout in _resourceLayouts)
            layout.Dispose();
    }

	private enum BufferKind
	{
		Uniform, Structured,
	}
}
