using System.Numerics;
using Vortice.Mathematics;

namespace SpirEngine.Extensions;

internal static class BinaryStreamExtensions
{
    public static Guid ReadGuid(this BinaryReader r)
        => new Guid(r.ReadBytes(16));

    public static Vector2 ReadVector2(this BinaryReader r)
        => new Vector2(r.ReadSingle(), r.ReadSingle());
    public static Vector3 ReadVector3(this BinaryReader r)
        => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    public static Vector4 ReadVector4(this BinaryReader r)
        => new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

    public static UInt2 ReadUInt2(this BinaryReader r)
        => new UInt2(r.ReadUInt32(), r.ReadUInt32());
    public static UInt3 ReadUInt3(this BinaryReader r)
        => new UInt3(r.ReadUInt32(), r.ReadUInt32(), r.ReadUInt32());
    public static UInt4 ReadUInt4(this BinaryReader r)
        => new UInt4(r.ReadUInt32(), r.ReadUInt32(), r.ReadUInt32(), r.ReadUInt32());

    public static Matrix4x4 ReadMatrix4x4(this BinaryReader r)
        => new Matrix4x4(
            r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(),
            r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(),
            r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(),
            r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

    public static void Write(this BinaryWriter w, Guid guid)
    {
        w.Write(guid.ToByteArray());
    }

    public static void Write(this BinaryWriter bw, Vector2 v)
    {
        bw.Write(v.X); bw.Write(v.Y);
    }
    public static void Write(this BinaryWriter bw, Vector3 v)
    {
        bw.Write(v.X); bw.Write(v.Y); bw.Write(v.Z);
    }
    public static void Write(this BinaryWriter bw, Vector4 v)
    {
        bw.Write(v.X); bw.Write(v.Y); bw.Write(v.Z); bw.Write(v.W);
    }

    public static void Write(this BinaryWriter bw, UInt2 v)
    {
        bw.Write(v.X); bw.Write(v.Y);
    }
    public static void Write(this BinaryWriter bw, UInt3 v)
    {
        bw.Write(v.X); bw.Write(v.Y); bw.Write(v.Z);
    }
    public static void Write(this BinaryWriter bw, UInt4 v)
    {
        bw.Write(v.X); bw.Write(v.Y); bw.Write(v.Z); bw.Write(v.W);
    }

    public static void Write(this BinaryWriter bw, Matrix4x4 v)
    {
        bw.Write(v.M11); bw.Write(v.M12); bw.Write(v.M13); bw.Write(v.M14);
        bw.Write(v.M21); bw.Write(v.M22); bw.Write(v.M23); bw.Write(v.M24);
        bw.Write(v.M31); bw.Write(v.M32); bw.Write(v.M33); bw.Write(v.M34);
        bw.Write(v.M41); bw.Write(v.M42); bw.Write(v.M43); bw.Write(v.M44);
    }
}
