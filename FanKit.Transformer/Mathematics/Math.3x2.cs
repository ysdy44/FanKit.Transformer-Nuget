using System.Numerics;
using System.Runtime.CompilerServices;

namespace FanKit.Transformer.Mathematics
{
    partial class Math
    {
        // -------------------- 1x2_3x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Transform(Vector2 position, Matrix3x2 matrix)
        {
            return new Vector2
            {
                X = matrix.M11 * position.X + matrix.M21 * position.Y + matrix.M31,
                Y = matrix.M12 * position.X + matrix.M22 * position.Y + matrix.M32,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Transform(float xPosition, float yPosition, Matrix3x2 matrix)
        {
            return new Vector2
            {
                X = matrix.M11 * xPosition + matrix.M21 * yPosition + matrix.M31,
                Y = matrix.M12 * xPosition + matrix.M22 * yPosition + matrix.M32,
            };
        }

        // -------------------- 2x2_3x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        //public static Matrix2x2 Transform(Matrix2x2 value1, Matrix3x2 value2) => value1 * value2;
        public static Matrix2x2 Transform(Matrix2x2 value1, Matrix3x2 value2)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = value1.ScaleX * value2.M11,

                // Second row
                ScaleY = value1.ScaleY * value2.M22,

                // Third row
                TranslateX = value1.TranslateX * value2.M11 + value1.TranslateY * value2.M21 + value2.M31,
                TranslateY = value1.TranslateX * value2.M12 + value1.TranslateY * value2.M22 + value2.M32,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 Transform(Matrix3x2 value1, Matrix3x2 value2)
        {
            return value1 * value2;
        }

        // -------------------- 1x2_3x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 TransformTranslation(Vector2 translate, Matrix3x2 matrix)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.M11,

                // Second row
                ScaleY = matrix.M22,

                // Third row
                TranslateX = translate.X * matrix.M11 + translate.Y * matrix.M21 + matrix.M31,
                TranslateY = translate.X * matrix.M12 + translate.Y * matrix.M22 + matrix.M32,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 TransformTranslation(float translateX, float translateY, Matrix3x2 matrix)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.M11,

                // Second row
                ScaleY = matrix.M22,

                // Third row
                TranslateX = translateX * matrix.M11 + translateY * matrix.M21 + matrix.M31,
                TranslateY = translateX * matrix.M12 + translateY * matrix.M22 + matrix.M32,
            };
        }

        // -------------------- 3x3_3x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 Transform(Matrix4x4 value1, Matrix3x2 value2)
        {
            return new Matrix4x4
            {
                // X 123
                M11 = value2.M11 * value1.M11 + value2.M21 * value1.M12 + value1.M13 + value2.M31 * value1.M14,
                M21 = value2.M11 * value1.M21 + value2.M21 * value1.M22 + value1.M13 + value2.M31 * value1.M24,
                M31 = value1.M31,
                M41 = value2.M11 * value1.M41 + value2.M21 * value1.M42 + value1.M43 + value2.M31 * value1.M44,

                // Y 123
                M12 = value2.M12 * value1.M11 + value2.M22 * value1.M12 + value1.M13 + value2.M32 * value1.M14,
                M22 = value2.M12 * value1.M21 + value2.M22 * value1.M22 + value1.M13 + value2.M32 * value1.M24,
                M32 = value1.M32,
                M42 = value2.M12 * value1.M41 + value2.M22 * value1.M42 + value1.M43 + value2.M32 * value1.M44,

                M13 = value1.M13,
                M23 = value1.M23,
                M33 = value1.M33,
                M43 = value1.M43,

                M14 = value1.M14,
                M24 = value1.M24,
                M34 = value1.M34,
                M44 = value1.M44,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 Multiply(Matrix4x4 value1, Matrix3x2 value2)
        {
            return new Matrix4x4
            {
                // X 123
                M11 = value1.M11 * value2.M11 + value1.M12 * value2.M21 + value1.M14 * value2.M31,
                M12 = value1.M11 * value2.M12 + value1.M12 * value2.M22 + value1.M14 * value2.M32,
                M13 = value1.M13,
                M14 = value1.M14,

                // Y 123
                M21 = value1.M21 * value2.M11 + value1.M22 * value2.M21 + value1.M24 * value2.M31,
                M22 = value1.M21 * value2.M12 + value1.M22 * value2.M22 + value1.M24 * value2.M32,
                M23 = value1.M23,
                M24 = value1.M24,

                M31 = value1.M31 * value2.M11 + value1.M32 * value2.M21 + value1.M34 * value2.M31,
                M32 = value1.M31 * value2.M12 + value1.M32 * value2.M22 + value1.M34 * value2.M32,
                M33 = value1.M33,
                M34 = value1.M34,

                M41 = value1.M41 * value2.M11 + value1.M42 * value2.M21 + value1.M44 * value2.M31,
                M42 = value1.M41 * value2.M12 + value1.M42 * value2.M22 + value1.M44 * value2.M32,
                M43 = value1.M43,
                M44 = value1.M44,
            };
        }
    }
}