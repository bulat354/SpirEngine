using Veldrid;

namespace SpirEngine;

public static partial class App
{
    public static void SetTitle(string title) => _window.Title = title;

    public static void SetWindowSize(int height, int width)
    {
        _window.Height = height;
        _window.Width = width;
    }

    public static void SetWindowState(WindowState state) => _window.WindowState = state;

    public static void CapFPS(int fps)
    {
        if (fps <= 0) _minFrameTime = 0;
        else _minFrameTime = 1.0 / fps;
    }
}
