using Veldrid;
using Veldrid.StartupUtilities;

namespace SpirEngine;

public sealed class AppSettings
{
    public int WindowHeight = 540;
    public int WindowWidth = 960;
    public WindowState WindowState = WindowState.Normal;
    public string Title = "SpirEngine";

    internal WindowCreateInfo GetWindowCreateInfo() => new WindowCreateInfo
    {
        WindowHeight = WindowHeight,
        WindowWidth = WindowWidth,
        WindowInitialState = WindowState,
        X = 100,
        Y = 100,
        WindowTitle = Title,
    };

    internal GraphicsDeviceOptions GetGraphicsDeviceOptions() => new GraphicsDeviceOptions
    {
        PreferStandardClipSpaceYDirection = true,
        PreferDepthRangeZeroToOne = true,
        Debug = DebugMode,
    };

    public bool DebugMode = true;
    public int FPSCap = 0;
}
