using System.Numerics;

namespace SpirEngine.Utils;

internal static class ArrayExtensions
{
    public static void Add<T>(this T[] s, T[] a) where T : IAdditionOperators<T, T, T>
    {
        if (s.Length != a.Length) throw new ArgumentException("Arrays must be same length");

        for (int i = 0; i < a.Length; i++)
        {
            s[i] += a[i];
        }
    }
    public static void Substract<T>(this T[] s, T[] a) where T : ISubtractionOperators<T, T, T>
    {
        if (s.Length != a.Length) throw new ArgumentException("Arrays must be same length");

        for (int i = 0; i < a.Length; i++)
        {
            s[i] -= a[i];
        }
    }

    public static void SetToZero<T>(this T[] s) where T : INumber<T>
    {
        for (int i = 0; i < s.Length; i++)
        {
            s[i] = T.Zero;
        }
    }
}
