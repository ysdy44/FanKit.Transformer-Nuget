using System.Numerics;

namespace FanKit.Transformer.UI
{
    public struct Plane
    {
        public Vector3 LeftTop;
        public Vector3 RightTop;
        public Vector3 LeftBottom;
        public Vector3 RightBottom;

        public Plane Add(Vector3 adds)
        {
            return new Plane
            {
                LeftTop = this.LeftTop + adds,
                RightTop = this.RightTop + adds,
                LeftBottom = this.LeftBottom + adds,
                RightBottom = this.RightBottom + adds,
            };
        }

        public Vector3 Center()
        {
            return (this.LeftTop
                + this.RightTop
                + this.RightBottom
                + this.LeftBottom) / 4f;
        }

        public Quadrilateral Rasterize(Vector2 position)
        {
            return new Quadrilateral
            {
                LeftTop = Rasterize(this.LeftTop, position),
                RightTop = Rasterize(this.RightTop, position),
                RightBottom = Rasterize(this.RightBottom, position),
                LeftBottom = Rasterize(this.LeftBottom, position)
            };
        }

        public static Vector2 Rasterize(Vector3 point, Vector2 position)
        {
            const float yscale = 1f / 1000;

            float d = -point.Z;
            float z = 1 / (d * yscale + 1);

            float x = point.X * z + position.X;
            float y = point.Y * z + position.Y;

            return new Vector2(x, y);
        }
    }
}