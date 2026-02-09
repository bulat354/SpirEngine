using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace SpirEngine;

public class Cursor
{
    internal static WindowValue<bool> visible;
    public static bool Visible { get => visible; set => visible.SetValue(value); }

    internal static WindowValue<bool> locked;
    public static bool Locked { get => locked; set => locked.SetValue(value); }
}

public class Window : ISystem
{
    private static WindowValue<string> _title;
    public static string Title { get => _title; set => _title.SetValue(value); }

    private static WindowValue<int> _height;
    public static int Height { get => _height; set => _height.SetValue(value); }

    private static WindowValue<int> _width;
    public static int Width { get => _width; set => _width.SetValue(value); }

    public static Vector2 Size
    {
        get => new Vector2(Width, Height);
        set
        {
            Width = (int)value.X;
            Height = (int)value.Y;
        }
    }

    private static WindowValue<WindowState> _state;
    public static WindowState State { get => _state; set => _state.SetValue(value); }

    public void Initialize()
    {
        _title = new(App.Window.Title, v => App.Window.Title = v);
        _height = new(App.Window.Height, v => App.Window.Height = v);
        _width = new(App.Window.Width, v => App.Window.Width = v);
        _state = new(App.Window.WindowState, v => App.Window.WindowState = v);

        Cursor.visible = new(App.Window.CursorVisible, v => App.Window.CursorVisible = v);
        Cursor.locked = new(false, v =>
        {
            if (!App.Window.Focused || !v)
                return;

            var pos = Size * 0.5f;
            App.Window.SetMousePosition(pos);
            Input.ResetMousePosition(pos);
        });
    }

    public void Update()
    {
        _title.Apply();
        _height.Apply();
        _width.Apply();
        _state.Apply();

        Cursor.visible.Apply();
        Cursor.locked.Apply(true);
    }

    public void Render() { }
}

internal class WindowValue<T>
{
    private T value;
    private bool changed;
    private Action<T> apply;

    public WindowValue(T value, Action<T> apply, bool changed = false)
    {
        this.value = value;
        this.changed = changed;
        this.apply = apply;
    }

    public void SetValue(T value)
    {
        this.value = value;
        changed = true;
    }

    public T GetValue() => this.value;

    public static implicit operator T(WindowValue<T> obj) => obj.value;

    public void Apply(bool force = false)
    {
        if (!force && !changed) return;
        apply(value);
        changed = false;
    }
}
