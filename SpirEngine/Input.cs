using System.Numerics;
using Veldrid;

namespace SpirEngine;

public class Input : ISystem
{
    private static readonly HashSet<Key> _keysDown = [];
    private static readonly HashSet<Key> _keysReleased = [];
    private static readonly HashSet<Key> _keysPressed = [];
    private static bool _isCtrl;
    private static bool _isAlt;
    private static bool _isShift;

    private static readonly HashSet<MouseButton> _mouseDown = [];
    private static readonly HashSet<MouseButton> _mouseReleased = [];
    private static readonly HashSet<MouseButton> _mousePressed = [];
    private static float _mouseWheelDelta;
    private static Vector2 _mousePosition;
    private static Vector2 _mousePositionDelta;

    public void Update()
    {
        _keysReleased.Clear();
        _keysPressed.Clear();

        _isCtrl = false;
        _isAlt = false;
        _isShift = false;

        foreach (var e in App.InputSnapshot.KeyEvents)
        {
            if (e.Down)
            {
                _keysPressed.Add(e.Key);
                _keysDown.Add(e.Key);
            }
            else
            {
                _keysReleased.Add(e.Key);
                _keysDown.Remove(e.Key);
            }
            _isCtrl = _isCtrl || e.Modifiers.HasFlag(ModifierKeys.Control);
            _isAlt = _isAlt || e.Modifiers.HasFlag(ModifierKeys.Alt);
            _isShift = _isShift || e.Modifiers.HasFlag(ModifierKeys.Shift);
        }

        _mouseReleased.Clear();
        _mousePressed.Clear();
        foreach (var e in App.InputSnapshot.MouseEvents)
        {
            if (e.Down)
            {
                _mousePressed.Add(e.MouseButton);
                _mouseDown.Add(e.MouseButton);
            }
            else
            {
                _mouseReleased.Add(e.MouseButton);
                _mouseDown.Remove(e.MouseButton);
            }
        }

        _mouseWheelDelta = App.InputSnapshot.WheelDelta;
        _mousePositionDelta = App.InputSnapshot.MousePosition - _mousePosition;
        _mousePosition = App.InputSnapshot.MousePosition;

        if (IsKeyPressed(Key.I))
        {
            Console.WriteLine("[DEBUG]\t[INPUT]\tInput data:");
            Console.WriteLine($"MouseDelta: {_mousePositionDelta};");
        }
    }

    internal static void ResetMousePosition(Vector2 mousePosition)
    {
        _mousePosition = mousePosition;
    }

    public static bool IsKeyPressed(Key key) => _keysPressed.Contains(key);
    public static bool IsKeyReleased(Key key) => _keysReleased.Contains(key);
    public static bool IsKeyDown(Key key) => _keysDown.Contains(key);

    public static bool IsControl => _isCtrl;
    public static bool IsAlt => _isAlt;
    public static bool IsShift => _isShift;

    public static bool IsMousePressed(MouseButton button) => _mousePressed.Contains(button);
    public static bool IsMouseReleased(MouseButton button) => _mouseReleased.Contains(button);
    public static bool IsMouseDown(MouseButton button) => _mouseDown.Contains(button);

    public static float MouseWheelDelta => _mouseWheelDelta;
    public static Vector2 MousePosition => _mousePosition;
    public static Vector2 MouseDelta => _mousePositionDelta;

    public void Initialize() { }
    public void Render() { }
}
