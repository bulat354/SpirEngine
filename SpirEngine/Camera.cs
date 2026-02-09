using SpirEngine.Extensions;
using SpirEngine.Rendering;
using System.Numerics;
using System.Runtime.InteropServices;
using Vortice.Mathematics;

namespace SpirEngine;

internal class CameraSystem : ISystem
{
    private static BufferProperty<CameraData> _buffer;

    public void Initialize()
    {
        _buffer = App.AddFrameDataProperty<CameraData>();
    }

    public void Update()
    {
        var data = new CameraData();
        if (Camera.MainCamera != null)
        {
            var camera = Camera.MainCamera;
            var matrix = camera.Transform.ObjectToWorldMatrix;
            Matrix4x4.Decompose(matrix, out var scale, out var rotation, out var position);
            data.Position = position;
            data.Forward = Vector3.Transform(Vector3.UnitZ, rotation);
            data.Up = Vector3.Transform(Vector3.UnitY, rotation);
            data.Right = -Vector3.Transform(Vector3.UnitX, rotation);
            data.HalfTanFovX = MathF.Tan(MathHelper.ToRadians(camera.FieldOfViewX / 2));
            data.HalfTanFovY = data.HalfTanFovX * Window.Height / Window.Width;
            data.InvScreenHeight = 2f / Window.Height;
            data.InvScreenWidth = 2f / Window.Width;
        }
        _buffer.WriteData(data);
    }

    public void Render() { }
}

[StructLayout(LayoutKind.Sequential)]
internal struct CameraData
{
    public Vector3 Position;
    public float HalfTanFovY;
    public Vector3 Forward;
    public float HalfTanFovX;
    public Vector3 Up;
    public float InvScreenWidth;
    public Vector3 Right;
    public float InvScreenHeight;
}

public class Camera : Component
{
    public static Camera MainCamera { get; private set; }
    public bool IsMain => MainCamera == this;

    public float FieldOfViewX { get; set; } = 120f;
    public Vector2 FieldOfView => new(FieldOfViewX, FieldOfViewX * Window.Height / Window.Width);

    public override void OnCreate()
    {
        if (MainCamera == null)
            SetMain();
    }

    public void SetMain()
    {
        MainCamera = this;
    }
}
