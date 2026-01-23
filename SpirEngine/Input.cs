using System.Numerics;
using Veldrid;

namespace SpirEngine;

public static class Input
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

    internal static void Update(InputSnapshot snapshot)
    {
        _keysReleased.Clear();
        _keysPressed.Clear();

        _isCtrl = false;
        _isAlt = false;
        _isShift = false;

        foreach (var e in snapshot.KeyEvents)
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
        foreach (var e in snapshot.MouseEvents)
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

        _mouseWheelDelta = snapshot.WheelDelta;
        _mousePositionDelta = snapshot.MousePosition - _mousePosition;
        _mousePosition = snapshot.MousePosition;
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
}
