using System.Numerics;

namespace SpirEngine.Extensions;

public static class MatrixExtensions
{
    public static Vector3 ExtractPosition(this Matrix4x4 matrix)
        => matrix.Translation;

    public static Quaternion ExtractRotation(this Matrix4x4 matrix)
        => Quaternion.CreateFromRotationMatrix(matrix);

    public static Vector3 ExtractScale(this Matrix4x4 matrix)
    {
        // Извлекаем 3 базисных вектора из матрицы (столбцы: Right, Up, Forward)
        Vector3 right = new Vector3(matrix.M11, matrix.M12, matrix.M13);
        Vector3 up = new Vector3(matrix.M21, matrix.M22, matrix.M23);
        Vector3 forward = new Vector3(matrix.M31, matrix.M32, matrix.M33);

        return new Vector3(
            right.Length(),
            up.Length(),
            forward.Length()
        );
    }
}
