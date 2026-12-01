using System.Numerics;

namespace FanKit.Transformer
{
    public interface ICanvasInverseMatrix
    {
        Matrix3x2 InverseMatrix { get; }

        float InverseScale(float value);
        Vector2 InverseScale(Vector2 value);

        Vector2 InverseTransform(Vector2 position);
        Vector2 InverseTransform(float xPosition, float yPosition);
        Node InverseTransform(Node node);
        Triangle InverseTransform(Triangle triangle);
        Quadrilateral InverseTransform(Quadrilateral quad);
        Matrix2x2 InverseTransform(Matrix2x2 matrix);
        Matrix3x2 InverseTransform(Matrix3x2 matrix);
        Matrix4x4 InverseTransform(Matrix4x4 matrix);
    }
}