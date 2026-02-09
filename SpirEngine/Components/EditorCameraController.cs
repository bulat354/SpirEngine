using System.Numerics;
using Vortice.Mathematics;

namespace SpirEngine.Components;

public class EditorCameraController : Component
{
    public float Speed { get; set; } = 5f;
    public float MouseSensitivity { get; set; } = .5f;
    public float WheelSensitivity { get; set; } = .5f;

    private float maxPitch = MathHelper.PiOver2 - 0.01f;
    private float currentYaw = 0;
    private float currentPitch = 0;

    private Camera Camera;

    public override void OnStart()
    {
        Camera = GetComponent<Camera>()!;
    }

    public override void OnUpdate()
    {
        var mouseDelta = Input.MouseDelta;
        if (Input.IsMouseDown(Veldrid.MouseButton.Left))
        {
            currentPitch = Math.Clamp(currentPitch + MathHelper.ToRadians(mouseDelta.Y * MouseSensitivity), -maxPitch, maxPitch);
            currentYaw -= MathHelper.ToRadians(mouseDelta.X * MouseSensitivity);

            Transform.Rotation = Quaternion.CreateFromYawPitchRoll(currentYaw, currentPitch, 0);
        }
        else if (Input.IsMouseDown(Veldrid.MouseButton.Middle))
        {
            var tanHalfFovX = MathF.Tan(MathHelper.ToRadians(Camera.FieldOfViewX / 2));
            var tanHalfFovY = tanHalfFovX * Window.Height / Window.Width;
            var deltaScreenPos = mouseDelta / Window.Size;
            var deltaPos = tanHalfFovX * deltaScreenPos.X * Transform.Left + tanHalfFovY * deltaScreenPos.Y * Transform.Up;

            Transform.Position += deltaPos * Speed;
        }
        else if (MathF.Abs(Input.MouseWheelDelta) > 0)
        {
            Transform.Position += Transform.Forward * Input.MouseWheelDelta * WheelSensitivity;
        }
    }
}
