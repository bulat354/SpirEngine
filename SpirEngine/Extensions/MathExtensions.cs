using System.Numerics;

namespace SpirEngine.Extensions;

public static class MathExtensions
{
    public static Vector3 Normalized(this Vector3 vector) => Vector3.Normalize(vector);
    public static Vector3 Transformed(this Vector3 vector, Quaternion rotation) => Vector3.Transform(vector, rotation);
    public static Vector3 Transformed(this Vector3 vector, Matrix4x4 matrix) => Vector3.Transform(vector, matrix);
}
