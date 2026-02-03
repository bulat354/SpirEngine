namespace SpirEngine;

internal class FpsCounter : ISystem
{
    private static Queue<double> _frameTimes = new Queue<double>();
    private const int SampleSize = 60;

    public static int FPS { get; private set; }
    public static double AverageFrameTime { get; private set; }

    internal FpsCounter() { }

    public void Update()
    {
        _frameTimes.Enqueue(Time.UnscaledDeltaTime);

        if (_frameTimes.Count > SampleSize)
        {
            _frameTimes.Dequeue();
        }

        AverageFrameTime = _frameTimes.Average();
        FPS = (int)Math.Truncate(1.0 / AverageFrameTime);
    }

    public void Initialize() { }
    public void Render() { }
}
