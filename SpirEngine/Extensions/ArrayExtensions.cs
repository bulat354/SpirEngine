namespace SpirEngine.Extensions;

public static class ArrayExtensions
{
    public static ReadOnlySpan<T> ToSpan<T>(this T[] values, int offset, int count)
        => new ReadOnlySpan<T>(values, offset, count);
}
