using System.Numerics;
using System.Runtime.CompilerServices;

namespace FanKit.Transformer.Mathematics
{
    partial class Math
    {
        // -------------------- 1x2_1x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Translate(Vector2 position, Vector2 translate)
        {
            return new Vector2(position.X + translate.X, position.Y + translate.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Translate(Vector2 position, float translateX, float translateY)
        {
            return new Vector2(position.X + translateX, position.Y + translateY);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Translate(float xPosition, float yPosition, Vector2 translate)
        {
            return new Vector2(xPosition + translate.X, yPosition + translate.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Translate(float xPosition, float yPosition, float translateX, float translateY)
        {
            return new Vector2(xPosition + translateX, yPosition + translateY);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TranslateX(Vector2 position, float translateX)
        {
            return new Vector2(position.X + translateX, position.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TranslateX(float xPosition, float yPosition, float translateX)
        {
            return new Vector2(xPosition + translateX, yPosition);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TranslateY(Vector2 position, float translateY)
        {
            return new Vector2(position.X, position.Y + translateY);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TranslateY(float xPosition, float yPosition, float translateY)
        {
            return new Vector2(xPosition, yPosition + translateY);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(Vector2 position, float scale)
        {
            return new Vector2(position.X * scale, position.Y * scale);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(Vector2 position, Vector2 scales)
        {
            return new Vector2(position.X * scales.X, position.Y * scales.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(Vector2 position, float xScale, float yScale)
        {
            return new Vector2(position.X * xScale, position.Y * yScale);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(float xPosition, float yPosition, float scale)
        {
            return new Vector2(xPosition * scale, yPosition * scale);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(float xPosition, float yPosition, Vector2 scales)
        {
            return new Vector2(xPosition * scales.X, yPosition * scales.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(float xPosition, float yPosition, float xScale, float yScale)
        {
            return new Vector2(xPosition * xScale, yPosition * yScale);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(Vector2 position, float scale, Vector2 centerPoint)
        {
            return new Vector2(
                (position.X - centerPoint.X) * scale + centerPoint.X,
                (position.Y - centerPoint.Y) * scale + centerPoint.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(Vector2 position, Vector2 scales, Vector2 centerPoint)
        {
            return new Vector2(
                (position.X - centerPoint.X) * scales.X + centerPoint.X,
                (position.Y - centerPoint.Y) * scales.Y + centerPoint.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(Vector2 position, float xScale, float yScale, Vector2 centerPoint)
        {
            return new Vector2(
                (position.X - centerPoint.X) * xScale + centerPoint.X,
                (position.Y - centerPoint.Y) * yScale + centerPoint.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(float xPosition, float yPosition, float scale, Vector2 centerPoint)
        {
            return new Vector2(
                (xPosition - centerPoint.X) * scale + centerPoint.X,
                (yPosition - centerPoint.Y) * scale + centerPoint.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(float xPosition, float yPosition, Vector2 scales, Vector2 centerPoint)
        {
            return new Vector2(
                (xPosition - centerPoint.X) * scales.X + centerPoint.X,
                (yPosition - centerPoint.Y) * scales.Y + centerPoint.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Scale(float xPosition, float yPosition, float xScale, float yScale, Vector2 centerPoint)
        {
            return new Vector2(
                (xPosition - centerPoint.X) * xScale + centerPoint.X,
                (yPosition - centerPoint.Y) * yScale + centerPoint.Y);
        }

        // -------------------- 2x2_1x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 Translate(Matrix2x2 matrix, Vector2 translate)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.ScaleX,
                ScaleY = matrix.ScaleY,

                // Second row
                TranslateX = matrix.TranslateX + translate.X,
                TranslateY = matrix.TranslateY + translate.Y,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 Translate(Matrix2x2 matrix, float translateX, float translateY)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.ScaleX,
                ScaleY = matrix.ScaleY,

                // Second row
                TranslateX = matrix.TranslateX + translateX,
                TranslateY = matrix.TranslateY + translateY,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 TranslateX(Matrix2x2 matrix, float translateX)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.ScaleX,
                ScaleY = matrix.ScaleY,

                // Second row
                TranslateX = matrix.TranslateX + translateX,
                TranslateY = matrix.TranslateY,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 TranslateY(Matrix2x2 matrix, float translateY)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.ScaleX,
                ScaleY = matrix.ScaleY,

                // Second row
                TranslateX = matrix.TranslateX,
                TranslateY = matrix.TranslateY + translateY,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 Scale(Matrix2x2 matrix, float scale)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.ScaleX * scale,
                ScaleY = matrix.ScaleY * scale,

                // Second row
                TranslateX = matrix.TranslateX * scale,
                TranslateY = matrix.TranslateY * scale,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 Scale(Matrix2x2 matrix, Vector2 scales)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.ScaleX * scales.X,
                ScaleY = matrix.ScaleY * scales.Y,

                // Second row
                TranslateX = matrix.TranslateX * scales.X,
                TranslateY = matrix.TranslateY * scales.Y,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 Scale(Matrix2x2 matrix, float xScale, float yScale)
        {
            return new Matrix2x2
            {
                // First row
                ScaleX = matrix.ScaleX * xScale,
                ScaleY = matrix.ScaleY * yScale,

                // Second row
                TranslateX = matrix.TranslateX * xScale,
                TranslateY = matrix.TranslateY * yScale,
            };
        }

        // -------------------- 3x2_1x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 Translate(Matrix3x2 matrix, Vector2 translate)
        {
            return new Matrix3x2
            {
                // First row
                M11 = matrix.M11,
                M12 = matrix.M12,

                // Second row
                M21 = matrix.M21,
                M22 = matrix.M22,

                // Third row
                M31 = matrix.M31 + translate.X,
                M32 = matrix.M32 + translate.Y,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 Translate(Matrix3x2 matrix, float translateX, float translateY)
        {
            return new Matrix3x2
            {
                // First row
                M11 = matrix.M11,
                M12 = matrix.M12,

                // Second row
                M21 = matrix.M21,
                M22 = matrix.M22,

                // Third row
                M31 = matrix.M31 + translateX,
                M32 = matrix.M32 + translateY,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 TranslateX(Matrix3x2 matrix, float translateX)
        {
            return new Matrix3x2
            {
                // First row
                M11 = matrix.M11,
                M12 = matrix.M12,

                // Second row
                M21 = matrix.M21,
                M22 = matrix.M22,

                // Third row
                M31 = matrix.M31 + translateX,
                M32 = matrix.M32,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 TranslateY(Matrix3x2 matrix, float translateY)
        {
            return new Matrix3x2
            {
                // First row
                M11 = matrix.M11,
                M12 = matrix.M12,

                // Second row
                M21 = matrix.M21,
                M22 = matrix.M22,

                // Third row
                M31 = matrix.M31,
                M32 = matrix.M32 + translateY,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 Scale(Matrix3x2 matrix, float scale)
        {
            return new Matrix3x2
            {
                // First row
                M11 = matrix.M11 * scale,
                M12 = matrix.M12 * scale,

                // Second row
                M21 = matrix.M21 * scale,
                M22 = matrix.M22 * scale,

                // Third row
                M31 = matrix.M31 * scale,
                M32 = matrix.M32 * scale,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 Scale(Matrix3x2 matrix, Vector2 scales)
        {
            return new Matrix3x2
            {
                // First row
                M11 = matrix.M11 * scales.X,
                M12 = matrix.M12 * scales.Y,

                // Second row
                M21 = matrix.M21 * scales.X,
                M22 = matrix.M22 * scales.Y,

                // Third row
                M31 = matrix.M31 * scales.X,
                M32 = matrix.M32 * scales.Y,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2 Scale(Matrix3x2 matrix, float xScale, float yScale)
        {
            return new Matrix3x2
            {
                // First row
                M11 = matrix.M11 * xScale,
                M12 = matrix.M12 * yScale,

                // Second row
                M21 = matrix.M21 * xScale,
                M22 = matrix.M22 * yScale,

                // Third row
                M31 = matrix.M31 * xScale,
                M32 = matrix.M32 * yScale,
            };
        }

        // -------------------- 3x3_1x2 -------------------- //

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 Translate(Matrix4x4 matrix, Vector2 translate)
        {
            return new Matrix4x4(
                // First row
                matrix.M11 + matrix.M14 * translate.X,
                matrix.M12 + matrix.M14 * translate.Y,
                matrix.M13,
                matrix.M14,
            
                // Second row
                matrix.M21 + matrix.M24 * translate.X,
                matrix.M22 + matrix.M24 * translate.Y,
                matrix.M23,
                matrix.M24,
            
                // Third row
                matrix.M31,
                matrix.M32,
                matrix.M33,
                matrix.M34,
            
                // Fourth row
                matrix.M41 + matrix.M44 * translate.X,
                matrix.M42 + matrix.M44 * translate.Y,
                matrix.M43,
                matrix.M44);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 Translate(Matrix4x4 matrix, float translateX, float translateY)
        {
            return new Matrix4x4(
                // First row
                matrix.M11 + matrix.M14 * translateX,
                matrix.M12 + matrix.M14 * translateY,
                matrix.M13,
                matrix.M14,
            
                // Second row
                matrix.M21 + matrix.M24 * translateX,
                matrix.M22 + matrix.M24 * translateY,
                matrix.M23,
                matrix.M24,
            
                // Third row
                matrix.M31,
                matrix.M32,
                matrix.M33,
                matrix.M34,
            
                // Fourth row
                matrix.M41 + matrix.M44 * translateX,
                matrix.M42 + matrix.M44 * translateY,
                matrix.M43,
                matrix.M44);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 TranslateX(Matrix4x4 matrix, float translateX)
        {
            return new Matrix4x4(
                // First row
                matrix.M11 + matrix.M14 * translateX,
                matrix.M12,
                matrix.M13,
                matrix.M14,
            
                // Second row
                matrix.M21 + matrix.M24 * translateX,
                matrix.M22,
                matrix.M23,
                matrix.M24,
            
                // Third row
                matrix.M31,
                matrix.M32,
                matrix.M33,
                matrix.M34,
            
                // Fourth row
                matrix.M41 + matrix.M44 * translateX,
                matrix.M42,
                matrix.M43,
                matrix.M44);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 TranslateY(Matrix4x4 matrix, float translateY)
        {
            return new Matrix4x4(
                // First row
                matrix.M11,
                matrix.M12 + matrix.M14 * translateY,
                matrix.M13,
                matrix.M14,
            
                // Second row
                matrix.M21,
                matrix.M22 + matrix.M24 * translateY,
                matrix.M23,
                matrix.M24,
            
                // Third row
                matrix.M31,
                matrix.M32,
                matrix.M33,
                matrix.M34,
            
                // Fourth row
                matrix.M41,
                matrix.M42 + matrix.M44 * translateY,
                matrix.M43,
                matrix.M44);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 Scale(Matrix4x4 matrix, float scale)
        {
            return new Matrix4x4(
                // First row
                matrix.M11 * scale,
                matrix.M12 * scale,
                matrix.M13,
                matrix.M14,
         
                // Second row
                matrix.M21 * scale,
                matrix.M22 * scale,
                matrix.M23,
                matrix.M24,
         
                // Third row
                matrix.M31,
                matrix.M32,
                matrix.M33,
                matrix.M34,
         
                // Fourth row
                matrix.M41 * scale,
                matrix.M42 * scale,
                matrix.M43,
                matrix.M44);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 Scale(Matrix4x4 matrix, Vector2 scales)
        {
            return new Matrix4x4(
                // First row
                matrix.M11 * scales.X,
                matrix.M12 * scales.Y,
                matrix.M13,
                matrix.M14,
         
                // Second row
                matrix.M21 * scales.X,
                matrix.M22 * scales.Y,
                matrix.M23,
                matrix.M24,
         
                // Third row
                matrix.M31,
                matrix.M32,
                matrix.M33,
                matrix.M34,
         
                // Fourth row
                matrix.M41 * scales.X,
                matrix.M42 * scales.Y,
                matrix.M43,
                matrix.M44);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4 Scale(Matrix4x4 matrix, float xScale, float yScale)
        {
            return new Matrix4x4(
                // First row
                matrix.M11 * xScale,
                matrix.M12 * yScale,
                matrix.M13,
                matrix.M14,
         
                // Second row
                matrix.M21 * xScale,
                matrix.M22 * yScale,
                matrix.M23,
                matrix.M24,
         
                // Third row
                matrix.M31,
                matrix.M32,
                matrix.M33,
                matrix.M34,
         
                // Fourth row
                matrix.M41 * xScale,
                matrix.M42 * yScale,
                matrix.M43,
                matrix.M44);
        }
    }
}