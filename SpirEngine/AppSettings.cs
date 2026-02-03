using Veldrid;
using Veldrid.StartupUtilities;

namespace SpirEngine;

public sealed class AppSettings
{
    public int WindowHeight = 960;
    public int WindowWidth = 540;
    public WindowState WindowState = WindowState.Normal;
    public string Title = "Title";

    internal WindowCreateInfo GetWindowCreateInfo() => new WindowCreateInfo
    {
        WindowHeight = WindowHeight,
        WindowWidth = WindowWidth,
        WindowInitialState = WindowState,
        X = 0,
        Y = 0,
        WindowTitle = Title
    };

    internal GraphicsDeviceOptions GetGraphicsDeviceOptions() => new GraphicsDeviceOptions
    {
        PreferStandardClipSpaceYDirection = true,
        PreferDepthRangeZeroToOne = true,
    };

    public bool DebugMode = true;
    public int FPSCap = 0;
}
