using SpirEngine.Extensions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Veldrid;

namespace SpirEngine.Rendering;

public abstract class ShaderBuffer : IDisposable
{
	public readonly string Name;
	public readonly ResourceKind ResourceKind;

    public DeviceBuffer Buffer { get; protected set; }
	public bool IsDirty { get; protected set; }
	public void MarkUndirty() => IsDirty = false;
    public bool IsInitialized = false;

    public ShaderBuffer(string name, ResourceKind resourceKind)
	{
		Name = name;
		ResourceKind = resourceKind;
	}

    internal virtual void Initialize()
    {
        if (IsInitialized)
            return;

        Buffer = CreateBuffer();
        IsInitialized = true;
    }

    public ShaderStages Stages { get; private set; }
	public void AddStages(ShaderStages stage) => Stages |= stage;

    protected abstract DeviceBuffer CreateBuffer();

	public bool IsDisposed => Buffer == null || Buffer.IsDisposed;
    public virtual void Dispose() => Buffer?.Dispose();
}

public abstract class ShaderBuffer<T> : ShaderBuffer where T : unmanaged
{
	public readonly uint StructSize;

	public ShaderBuffer(string name, ResourceKind kind) : base(name, kind)
    {
        StructSize = (uint)Marshal.SizeOf<T>();
        if (StructSize % 16 > 0)
            throw new InvalidOperationException($"Type {typeof(T).Name} size must packed by 16");
    }

    public void WriteData(T data)
        => App.GraphicsDevice.UpdateBuffer(Buffer, 0, data);
    public void WriteData(T data, uint offset)
        => App.GraphicsDevice.UpdateBuffer(Buffer, offset * StructSize, data);
    public void WriteData(T[] data, uint offset)
        => App.GraphicsDevice.UpdateBuffer(Buffer, offset * StructSize, data);
    public void WriteData(Span<T> data, uint offset)
        => App.GraphicsDevice.UpdateBuffer(Buffer, offset * StructSize, data);
    public void WriteData(ReadOnlySpan<T> data, uint offset)
        => App.GraphicsDevice.UpdateBuffer(Buffer, offset * StructSize, data);
    public void WriteData(T[] data, uint offset, int count)
        => App.GraphicsDevice.UpdateBuffer(Buffer, offset * StructSize, new ReadOnlySpan<T>(data, 0, count));
}

public class StructuredShaderBuffer<T> : ShaderBuffer<T> where T : unmanaged
{
    public readonly bool ReadOnly;
	public uint Capacity { get; private set; }

    public StructuredShaderBuffer(string name, uint capacity, bool readOnly = true)
		: base(name, readOnly ? ResourceKind.StructuredBufferReadOnly : ResourceKind.StructuredBufferReadWrite)
    {
		Capacity = capacity;
        ReadOnly = readOnly;
    }

    protected override DeviceBuffer CreateBuffer()
		=> App.GraphicsDevice.CreateBuffer(Capacity * StructSize, BufferUsage, StructSize, ReadOnly);

	private BufferUsage BufferUsage => ResourceKind switch
	{
		ResourceKind.StructuredBufferReadOnly => BufferUsage.StructuredBufferReadOnly | BufferUsage.Dynamic,
		ResourceKind.StructuredBufferReadWrite => BufferUsage.StructuredBufferReadWrite,
	};

	public uint EnsureCapacity(uint capacity)
    {
        if (Capacity >= capacity) return Capacity;

        IsDirty = true;
		Capacity = capacity * 2;
		Buffer?.Dispose();
        while (Capacity < capacity)
            Capacity *= 2;
        Buffer = CreateBuffer();
		return Capacity;
    }
}

public class UniformShaderBuffer<T> : ShaderBuffer<T> where T : unmanaged
{
    public UniformShaderBuffer(string name)
        : base(name, ResourceKind.UniformBuffer)
    { }

    protected override DeviceBuffer CreateBuffer()
        => App.GraphicsDevice.CreateBuffer(StructSize, BufferUsage.UniformBuffer);
}

public class DynamicShaderBuffer : ShaderBuffer
{
    private uint size = 0;
    private byte[] cache;

    public DynamicShaderBuffer(string name)
		: base(name, ResourceKind.UniformBuffer)
    { }

	protected override DeviceBuffer CreateBuffer() => null;

    internal void WriteData<T>(T data, BufferProperty<T> prop) where T : unmanaged
    {
        Unsafe.WriteUnaligned(ref cache![prop.Offset], data);
    }

	internal override void Initialize()
    {
        if (IsInitialized)
            return;
        base.Initialize();

		cache = new byte[size];
		Buffer = App.GraphicsDevice.CreateBuffer(size, BufferUsage.UniformBuffer | BufferUsage.Dynamic);
    }

	internal void Update()
    {
        App.GraphicsDevice.UpdateBuffer(Buffer, 0, cache);
    }

    public BufferProperty<T> AddProperty<T>() where T : unmanaged
    {
        if (IsInitialized)
            throw new InvalidOperationException("Cannot add property after initialization");
        var result = new BufferProperty<T>(size, this);

        size += (uint)Marshal.SizeOf<T>();
        var padding = 16 - size % 16;
        if (padding < 16)
            size += padding;

        return result;
    }
}

public class BufferProperty<T> where T : unmanaged
{
    public readonly uint Offset;
    private readonly DynamicShaderBuffer _buffer;

    internal BufferProperty(uint offset, DynamicShaderBuffer buffer)
    {
        Offset = offset;
        _buffer = buffer;
    }

    public void WriteData(T data)
        => _buffer.WriteData(data, this);
}

public class StagingBuffer<T> : IDisposable where T : unmanaged
{
    private readonly uint _structSize;
    private readonly uint _capacity;

    private DeviceBuffer deviceBuffer;
    private StructuredShaderBuffer<T> underlyingBuffer;

    public StagingBuffer(StructuredShaderBuffer<T> buffer, uint capacity)
    {
        underlyingBuffer = buffer;
        _structSize = (uint)Marshal.SizeOf<T>();
        _capacity = capacity;
    }

    public void StartReadData()
    {
        if (underlyingBuffer == null || underlyingBuffer.Buffer == null || underlyingBuffer.Capacity == 0)
            return;

        if (deviceBuffer == null)
        {
            deviceBuffer?.Dispose();
            deviceBuffer = App.GraphicsDevice.CreateBuffer(_structSize * _capacity, BufferUsage.Staging);
        }

        App.CommandList.CopyBuffer(underlyingBuffer.Buffer, 0, deviceBuffer, 0, deviceBuffer.SizeInBytes);
    }

    public T[] EndReadData()
    {
        if (underlyingBuffer == null || underlyingBuffer.Buffer == null || underlyingBuffer.Capacity == 0 || deviceBuffer == null)
            return Array.Empty<T>();

        var results = new T[_capacity];
        var mapped = App.GraphicsDevice.Map<T>(deviceBuffer, MapMode.Read);
        for (int i = 0; i < _capacity; i++)
        {
            results[i] = mapped[i];
        }
        App.GraphicsDevice.Unmap(deviceBuffer);
        return results;
    }

    public void Dispose()
    {
        deviceBuffer?.Dispose();
    }
}
