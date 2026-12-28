using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPTushonka.SeasonBackport.Btr;

/// <summary>
///     Conversions between Unity's and .NET's math types, which share their memory layout.
///     Unity's <c>a * b</c> for matrices is <c>b * a</c> here.
/// </summary>
public static class NumericsExtensions
{
    private const float MinMagnitude = 0.00001f;

    extension(UnityEngine.Vector3 vector)
    {
        public Vector3 ToNumerics()
        {
            return Unsafe.BitCast<UnityEngine.Vector3, Vector3>(vector);
        }
    }

    extension(UnityEngine.Quaternion rotation)
    {
        public Quaternion ToNumerics()
        {
            return Unsafe.BitCast<UnityEngine.Quaternion, Quaternion>(rotation);
        }
    }

    extension(UnityEngine.Matrix4x4 matrix)
    {
        public Matrix4x4 ToNumerics()
        {
            return Unsafe.BitCast<UnityEngine.Matrix4x4, Matrix4x4>(matrix);
        }
    }

    extension(Vector3 vector)
    {
        public Vector3 Normalized
        {
            get
            {
                var magnitude = vector.Length();
                return magnitude > MinMagnitude ? vector / magnitude : Vector3.Zero;
            }
        }

        public UnityEngine.Vector3 ToUnity()
        {
            return Unsafe.BitCast<Vector3, UnityEngine.Vector3>(vector);
        }
    }

    extension(Quaternion rotation)
    {
        public UnityEngine.Quaternion ToUnity()
        {
            return Unsafe.BitCast<Quaternion, UnityEngine.Quaternion>(rotation);
        }
    }

    extension(in Matrix4x4 matrix)
    {
        public Vector3 Up
        {
            get { return new Vector3(matrix.M21, matrix.M22, matrix.M23); }
        }

        public Vector3 Forward
        {
            get { return new Vector3(matrix.M31, matrix.M32, matrix.M33); }
        }
    }
}
