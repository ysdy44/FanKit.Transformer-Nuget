using FanKit.Transformer.Cache;
using FanKit.Transformer.Mathematics;
using FanKit.Transformer.Transforms;
using System.Numerics;

namespace FanKit.Transformer.Demos
{
    public class DemoRectBoundsLayer : ChildRectBounds
    {
        public bool IsSelected;
        public Matrix3x2 ActualMatrix;
        public Box0 ActualBox;

        public DemoRectBoundsLayer(Bounds source, Bounds destination)
        {
            this.UpdateAll(source, destination);
        }

        public DemoRectBoundsLayer(Bounds source, Matrix2x2 matrix)
        {
            this.Initialize(source, matrix);
        }

        public void RectChoose(Bounds bounds)
        {
            this.IsSelected = bounds.Contains(this.Destination);
        }

        public void ResetCanvas()
        {
            this.ActualMatrix = Matrix3x2.Identity;

            this.ActualBox = new Box0(this.Destination);
        }

        public void UpdateCanvas()
        {
            this.ActualMatrix = this.HomographyMatrix.ToMatrix3x2();

            this.ActualBox = new Box0(this.Destination);
        }

        public void ResetCanvas(ICanvasMatrix canvasMatrix)
        {
            this.ActualMatrix = this.HomographyMatrix.ToMatrix3x2();

            this.ActualBox = new Box0(this.Destination, canvasMatrix);
        }

        public void UpdateCanvas(ICanvasMatrix canvasMatrix)
        {
            this.ActualMatrix = canvasMatrix.Transform(this.HomographyMatrix).ToMatrix3x2();

            this.ActualBox = new Box0(this.Destination, canvasMatrix);
        }
    }
}