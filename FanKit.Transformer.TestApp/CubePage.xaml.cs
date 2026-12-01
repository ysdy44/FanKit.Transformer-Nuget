using FanKit.Transformer.Mathematics;
using FanKit.Transformer.UI;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Effects;
using Microsoft.Graphics.Canvas.Text;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Plane = FanKit.Transformer.UI.Plane;

namespace FanKit.Transformer.TestApp
{
    public class PlaneItem
    {
        public readonly Plane Raw;

        public Plane Map;
        public Vector3 MapCenter;

        public Plane Actual;
        public Vector3 ActualCenter;

        public Quadrilateral ActualBox;
        public Matrix4x4 ActualMatrix;

        public SizeMatrix SourceNormalize;
        public CanvasBitmap Bitmap;

        public Vector3 Translation;
        public bool IsPlayer;
        public int CubeIndex;
        public int PlaneIndex;

        public PlaneItem(Plane plane)
        {
            this.Raw = plane;
            this.Map = this.Raw;
            this.MapCenter = this.Map.Center();
        }

        public void Init()
        {
            this.Map = this.Raw.Add(this.Translation);
            this.MapCenter = this.Map.Center();
        }

        public void UpdateCamera(Camera camera, Vector2 translation)
        {
            this.Actual = camera.Transform(this.Map);
            this.ActualCenter = camera.Transform(this.MapCenter);

            this.ActualBox = this.Actual.Rasterize(translation);
            this.ActualMatrix = this.SourceNormalize.Persp(this.ActualBox);
        }

        public void GoFront(float step) { this.Translation.Z += step; this.Init(); }
        public void GoBack(float step) { this.Translation.Z -= step; this.Init(); }

        public void GoLeft(float step) { this.Translation.X -= step; this.Init(); }
        public void GoRight(float step) { this.Translation.X += step; this.Init(); }

        public void GoTop(float step) { this.Translation.Y -= step; this.Init(); }
        public void GoBottom(float step) { this.Translation.Y += step; this.Init(); }
    }

    public sealed partial class CubePage : Page
    {
        const float S = 64f;
        const float Y = -S;
        const float X1 = -S;
        const float Z1 = -3 * S;
        const float X2 = 5 * S;
        const float Z2 = 3 * S;
        const float X3 = -5 * S;
        const float Z3 = 3 * S;

        const int GridSize = 64;
        const int GridCount = PaneRequestedSize / GridSize;
        const int PaneRequestedSize = 512;
        const int CubeRequestedSize = 128;

        Vector2 StartingPoint;
        Vector2 Point = Vector2.Zero;

        Vector3 StartingRadians;
        Vector3 Radians = new Vector3(-0.4675389f, -0.6213063f, 0f);

        Vector2 SceneCenter;
        Camera Camera = new Camera(new Vector3(-0.4675389f, -0.6213063f, 0f));

        readonly Color White = Color.FromArgb(255, 86, 176, 241);
        readonly Color Gray = Color.FromArgb(255, 63, 141, 196);
        readonly Color Black = Color.FromArgb(255, 72, 125, 167);

        readonly CanvasOperator1 CanvasOperator;
        readonly List<PlaneItem> ZBuffer = new List<PlaneItem>();
        readonly PlaneItem[] Panes = new PlaneItem[]
        {
            new PlaneItem(new Plane
            {
                LeftTop = new Vector3(-PaneRequestedSize, 0f, -PaneRequestedSize),
                RightTop = new Vector3(PaneRequestedSize, 0f, -PaneRequestedSize),
                RightBottom = new Vector3(PaneRequestedSize, 0f, PaneRequestedSize),
                LeftBottom = new Vector3(-PaneRequestedSize, 0f, PaneRequestedSize),
            }),
        };
        readonly PlaneItem[] Cubes = ToCubes().ToArray();
        static IEnumerable<PlaneItem> ToCubes()
        {
            foreach (PlaneItem item in ToCube(true, 0,
                new Vector3(X1 - S, Y - S, Z1 - S),
                new Vector3(X1 + S, Y - S, Z1 - S),
                new Vector3(X1 + S, Y + S, Z1 - S),
                new Vector3(X1 - S, Y + S, Z1 - S),

                new Vector3(X1 - S, Y - S, Z1 + S),
                new Vector3(X1 + S, Y - S, Z1 + S),
                new Vector3(X1 + S, Y + S, Z1 + S),
                new Vector3(X1 - S, Y + S, Z1 + S)))
            {
                yield return item;
            }

            foreach (PlaneItem item in ToCube(false, 1,
                new Vector3(X2 - S, Y - S, Z2 - S),
                new Vector3(X2 + S, Y - S, Z2 - S),
                new Vector3(X2 + S, Y + S, Z2 - S),
                new Vector3(X2 - S, Y + S, Z2 - S),

                new Vector3(X2 - S, Y - S, Z2 + S),
                new Vector3(X2 + S, Y - S, Z2 + S),
                new Vector3(X2 + S, Y + S, Z2 + S),
                new Vector3(X2 - S, Y + S, Z2 + S)))
            {
                yield return item;
            }

            foreach (PlaneItem item in ToCube(false, 2,
                new Vector3(X3 - S, Y - S, Z3 - S),
                new Vector3(X3 + S, Y - S, Z3 - S),
                new Vector3(X3 + S, Y + S, Z3 - S),
                new Vector3(X3 - S, Y + S, Z3 - S),

                new Vector3(X3 - S, Y - S, Z3 + S),
                new Vector3(X3 + S, Y - S, Z3 + S),
                new Vector3(X3 + S, Y + S, Z3 + S),
                new Vector3(X3 - S, Y + S, Z3 + S)))
            {
                yield return item;
            }
        }

        public CubePage()
        {
            this.InitializeComponent();
            this.CanvasOperator = new CanvasOperator1(this.CanvasControl);
            base.Unloaded += delegate
            {
                // Explicitly remove references to allow the Win2D controls to get garbage collected
                this.CanvasControl.RemoveFromVisualTree();
                this.CanvasControl = null;
            };

            this.CanvasControl.CreateResources += (s, args) =>
            {
                ICanvasResourceCreator resourceCreator = s;

                foreach (PlaneItem item in this.Panes)
                {
                    CanvasRenderTarget renderTarget = new CanvasRenderTarget(s, PaneRequestedSize, PaneRequestedSize, 96f);
                    using (CanvasDrawingSession ds = renderTarget.CreateDrawingSession())
                    {
                        ds.Clear(Colors.Gray);
                        for (int y = 0; y < GridCount; y++)
                        {
                            for (int x = 0; x < GridCount; x++)
                            {
                                if ((x + y) % 2 == 0)
                                {
                                    ds.FillRectangle(x * GridSize, y * GridSize, GridSize, GridSize, Colors.LightGray);
                                }
                            }
                        }
                    }

                    SizeMatrix norm = new SizeMatrix(PaneRequestedSize, PaneRequestedSize);

                    item.SourceNormalize = norm;
                    item.Bitmap = renderTarget;
                }

                using (CanvasTextFormat textFormat = new CanvasTextFormat
                {
                    HorizontalAlignment = CanvasHorizontalAlignment.Center,
                    VerticalAlignment = CanvasVerticalAlignment.Center,
                    FontWeight = Windows.UI.Text.FontWeights.Medium,
                    FontSize = 32f,
                })
                {
                    SizeMatrix norm = new SizeMatrix(CubeRequestedSize, CubeRequestedSize);

                    for (int k = 0; k < this.Cubes.Length; k++)
                    {
                        PlaneItem item = this.Cubes[k];

                        item.SourceNormalize = norm;

                        switch (item.PlaneIndex)
                        {
                            case 0: item.Bitmap = CreateTexture(resourceCreator, "Back", textFormat, Black); break;
                            case 1: item.Bitmap = CreateTexture(resourceCreator, "Front", textFormat, Black); break;

                            case 2: item.Bitmap = CreateTexture(resourceCreator, "Left", textFormat, Gray); break;
                            case 3: item.Bitmap = CreateTexture(resourceCreator, "Right", textFormat, Gray); break;

                            case 4: item.Bitmap = CreateTexture(resourceCreator, "Top", textFormat, White); break;
                            case 5: item.Bitmap = CreateTexture(resourceCreator, "Bottom", textFormat, White); break;

                            default: break;
                        }
                    }
                }

                this.UpdateCamera();
                this.UpdateZBuffer();
            };
            this.CanvasControl.Draw += (s, e) =>
            {
                CanvasDrawingSession drawingSession = e.DrawingSession;

                foreach (PlaneItem item in this.Panes)
                {
                    drawingSession.DrawImage(new Transform3DEffect
                    {
                        TransformMatrix = item.ActualMatrix,
                        Source = item.Bitmap
                    });
                }

                foreach (PlaneItem item in this.Cubes)
                {
                    if (item.IsPlayer)
                    {
                        if (item.ActualCenter.Z > 600f)
                        {
                            continue;
                        }

                        DrawBounds(drawingSession, item.ActualBox);
                    }
                }

                foreach (PlaneItem item in this.ZBuffer)
                {
                    if (item.ActualCenter.Z > 600f)
                    {
                        continue;
                    }

                    e.DrawingSession.DrawImage(new Transform3DEffect
                    {
                        TransformMatrix = item.ActualMatrix,
                        Source = item.Bitmap
                    });
                }
            };
            this.CanvasControl.SizeChanged += (s, e) =>
            {
                if (e.NewSize == Size.Empty) return;
                if (e.NewSize == e.PreviousSize) return;

                float viewportWidth = (float)e.NewSize.Width;
                float viewportHeight = (float)e.NewSize.Height;

                this.SceneCenter = new Vector2
                {
                    X = 0.5f * viewportWidth,
                    Y = 0.5f * viewportHeight,
                };

                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };

            this.CanvasOperator.Single_Start += (startingX, startingY, p) =>
            {
                this.StartingPoint = this.Point = new Vector2((float)startingX, (float)startingY);
                this.StartingRadians = this.Radians;
            };
            this.CanvasOperator.Single_Delta += (x, y, p) =>
            {
                this.Point = new Vector2((float)x, (float)y);

                float horizontalOffset = this.Point.X - this.StartingPoint.X;
                float verticalOffset = this.Point.Y - this.StartingPoint.Y;
                this.Radians = Camera.ScrollTo(this.StartingRadians, 200f, horizontalOffset, verticalOffset);

                this.Camera = new Camera(this.Radians);

                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
            this.CanvasOperator.Single_Complete += (x, y, p) =>
            {
                this.Point = new Vector2((float)x, (float)y);

                if (System.Math.Abs(this.StartingPoint.X - this.Point.X) < 4d)
                {
                    if (System.Math.Abs(this.StartingPoint.Y - this.Point.Y) < 4d)
                    {
                        int cubeIndex = -1;

                        foreach (PlaneItem item in this.Cubes)
                        {
                            if (item.ActualCenter.Z <= 600f && item.ActualBox.ContainsPoint(this.Point))
                            {
                                cubeIndex = item.CubeIndex;
                                break;
                            }
                        }

                        foreach (PlaneItem item in this.Cubes)
                        {
                            item.IsPlayer = item.CubeIndex == cubeIndex;
                        }

                        this.CanvasControl.Invalidate();
                    }
                }
            };

            this.LeftButton.Click += delegate
            {
                foreach (PlaneItem item in this.Cubes)
                {
                    if (item.IsPlayer)
                    {
                        item.GoLeft(16f);
                        item.UpdateCamera(this.Camera, this.SceneCenter);
                    }
                }

                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
            this.BackButton.Click += delegate
            {
                foreach (PlaneItem item in this.Cubes)
                {
                    if (item.IsPlayer)
                    {
                        item.GoBack(16f);
                        item.UpdateCamera(this.Camera, this.SceneCenter);
                    }
                }

                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
            this.RightButton.Click += delegate
            {
                foreach (PlaneItem item in this.Cubes)
                {
                    if (item.IsPlayer)
                    {
                        item.GoRight(16f);
                        item.UpdateCamera(this.Camera, this.SceneCenter);
                    }
                }

                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
            this.FrontButton.Click += delegate
            {
                foreach (PlaneItem item in this.Cubes)
                {
                    if (item.IsPlayer)
                    {
                        item.GoFront(16f);
                        item.UpdateCamera(this.Camera, this.SceneCenter);
                    }
                }

                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };

            this.XMinusButton.Click += delegate
            {
                this.Radians.X -= Mathematics.Math.PI / 60;
                this.Camera = new Camera(this.Radians);
                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
            this.XPlusButton.Click += delegate
            {
                this.Radians.X += Mathematics.Math.PI / 60;
                this.Camera = new Camera(this.Radians);
                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };

            this.YMinusButton.Click += delegate
            {
                this.Radians.Y -= Mathematics.Math.PI / 60;
                this.Camera = new Camera(this.Radians);
                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
            this.YPlusButton.Click += delegate
            {
                this.Radians.Y += Mathematics.Math.PI / 60;
                this.Camera = new Camera(this.Radians);
                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };

            this.ZMinusButton.Click += delegate
            {
                this.Radians.Z -= Mathematics.Math.PI / 60;
                this.Camera = new Camera(this.Radians);
                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
            this.ZPlusButton.Click += delegate
            {
                this.Radians.Z += Mathematics.Math.PI / 60;
                this.Camera = new Camera(this.Radians);
                this.UpdateCamera();
                this.UpdateZBuffer();
                this.CanvasControl.Invalidate();
            };
        }

        private static float OrderBy(PlaneItem item)
        {
            return item.ActualCenter.Z;
        }

        private static void DrawBounds(CanvasDrawingSession drawingSession, Quadrilateral box)
        {
            drawingSession.DrawLine(box.LeftTop, box.RightTop, Colors.OrangeRed, 6f);
            drawingSession.DrawLine(box.RightTop, box.RightBottom, Colors.OrangeRed, 6f);
            drawingSession.DrawLine(box.RightBottom, box.LeftBottom, Colors.OrangeRed, 6f);
            drawingSession.DrawLine(box.LeftBottom, box.LeftTop, Colors.OrangeRed, 6f);
        }

        private static CanvasBitmap CreateTexture(ICanvasResourceCreator resourceCreator, string textString, CanvasTextFormat textFormat, Color color)
        {
            CanvasRenderTarget renderTarget = new CanvasRenderTarget(resourceCreator, CubeRequestedSize, CubeRequestedSize, 96f);

            using (CanvasDrawingSession drawingSession = renderTarget.CreateDrawingSession())
            using (CanvasTextLayout textLayout = new CanvasTextLayout(resourceCreator, textString, textFormat, CubeRequestedSize, CubeRequestedSize))
            {
                drawingSession.Clear(color);
                drawingSession.DrawTextLayout(textLayout, 0f, 0f, Windows.UI.Colors.White);
            }

            return renderTarget;
        }

        private void UpdateCamera()
        {
            foreach (PlaneItem item in this.Panes)
            {
                item.UpdateCamera(this.Camera, this.SceneCenter);
            }

            foreach (PlaneItem item in this.Cubes)
            {
                item.UpdateCamera(this.Camera, this.SceneCenter);
            }
        }

        private void UpdateZBuffer()
        {
            this.ZBuffer.Clear();
            foreach (PlaneItem item in this.Cubes.OrderBy(OrderBy))
            {
                this.ZBuffer.Add(item);
            }
        }

        static IEnumerable<PlaneItem> ToCube(
            bool isPlayer,
            int index,
            Vector3 backLeftTop,
            Vector3 backRightTop,
            Vector3 backLeftBottom,
            Vector3 backRightBottom,

            Vector3 frontLeftTop,
            Vector3 frontRightTop,
            Vector3 frontLeftBottom,
            Vector3 frontRightBottom)
        {
            yield return new PlaneItem(new Plane
            {
                LeftTop = backRightTop,
                RightTop = backLeftTop,
                RightBottom = backRightBottom,
                LeftBottom = backLeftBottom,
            })
            {
                IsPlayer = isPlayer,
                CubeIndex = index,
                PlaneIndex = 0,
            };

            yield return new PlaneItem(new Plane
            {
                LeftTop = frontLeftTop,
                RightTop = frontRightTop,
                RightBottom = frontLeftBottom,
                LeftBottom = frontRightBottom,
            })
            {
                IsPlayer = isPlayer,
                CubeIndex = index,
                PlaneIndex = 1,
            };

            yield return new PlaneItem(new Plane
            {
                LeftTop = backLeftTop,
                RightTop = frontLeftTop,
                RightBottom = frontRightBottom,
                LeftBottom = backRightBottom,
            })
            {
                IsPlayer = isPlayer,
                CubeIndex = index,
                PlaneIndex = 2,
            };

            yield return new PlaneItem(new Plane
            {
                LeftTop = frontRightTop,
                RightTop = backRightTop,
                RightBottom = backLeftBottom,
                LeftBottom = frontLeftBottom,
            })
            {
                IsPlayer = isPlayer,
                CubeIndex = index,
                PlaneIndex = 3,
            };

            yield return new PlaneItem(new Plane
            {
                LeftTop = frontLeftTop,
                RightTop = backLeftTop,
                RightBottom = backRightTop,
                LeftBottom = frontRightTop,
            })
            {
                IsPlayer = isPlayer,
                CubeIndex = index,
                PlaneIndex = 4,
            };

            yield return new PlaneItem(new Plane
            {
                LeftTop = backLeftBottom,
                RightTop = frontLeftBottom,
                RightBottom = frontRightBottom,
                LeftBottom = backRightBottom,
            })
            {
                IsPlayer = isPlayer,
                CubeIndex = index,
                PlaneIndex = 5,
            };
        }
    }
}