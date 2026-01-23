using System.Numerics;

namespace SpirEngine
{
    internal struct VertexPosition
    {
        public const uint SizeInBytes = 8;

        public Vector2 Position;
        public VertexPosition(Vector2 position)
        {
            Position = position;
        }
    }
}
