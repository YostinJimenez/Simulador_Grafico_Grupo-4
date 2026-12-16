using System;
using System.Collections.Generic;
using System.Drawing;
using TrabajoGrupal_SilumadorGráfico.Algorithms;

namespace TrabajoGrupal_SilumadorGráfico.Models
{
    /// <summary>
    /// 2D vehicle built from geometric primitives in local coordinates and transformed via 3x3 homogeneous matrices.
    /// </summary>
    public class Vehicle
    {
        public PointF Position { get; set; }
        public double AngleRadians { get; set; }
        public double Scale { get; set; }
        public Color BodyColor { get; set; }

        private readonly List<PointF> chassisLocal;
        private readonly List<PointF> cabinLocal;
        private readonly List<PointF> windshieldLocal;
        private readonly List<List<PointF>> wheelsLocal;
        private readonly List<PointF> headlightLeftLocal;
        private readonly List<PointF> headlightRightLocal;

        public Vehicle()
        {
            Position = new PointF(120f, 140f);
            AngleRadians = 0.0;
            Scale = 1.0;
            BodyColor = Color.FromArgb(215, 48, 48);

            // Local coordinates centered at (0, 0), facing +X
            chassisLocal = new List<PointF>
            {
                new PointF(-20f, -10f),
                new PointF(17f, -10f),
                new PointF(22f, -7f),
                new PointF(22f, 7f),
                new PointF(17f, 10f),
                new PointF(-20f, 10f)
            };

            cabinLocal = new List<PointF>
            {
                new PointF(-11f, -7f),
                new PointF(5f, -7f),
                new PointF(5f, 7f),
                new PointF(-11f, 7f)
            };

            windshieldLocal = new List<PointF>
            {
                new PointF(5f, -6.5f),
                new PointF(13f, -5f),
                new PointF(13f, 5f),
                new PointF(5f, 6.5f)
            };

            wheelsLocal = new List<List<PointF>>
            {
                CreateRect(-16f, -13f, -7f, -10f),
                CreateRect(6f, -13f, 15f, -10f),
                CreateRect(-16f, 10f, -7f, 13f),
                CreateRect(6f, 10f, 15f, 13f)
            };

            headlightLeftLocal = CreateOctagon(20.5f, -5.2f, 2.0f);
            headlightRightLocal = CreateOctagon(20.5f, 5.2f, 2.0f);
        }

        private static List<PointF> CreateRect(float x0, float y0, float x1, float y1)
        {
            return new List<PointF>
            {
                new PointF(x0, y0),
                new PointF(x1, y0),
                new PointF(x1, y1),
                new PointF(x0, y1)
            };
        }

        private static List<PointF> CreateOctagon(float cx, float cy, float r)
        {
            List<PointF> pts = new List<PointF>(8);
            for (int i = 0; i < 8; i++)
            {
                double a = (2.0 * Math.PI * i) / 8.0;
                pts.Add(new PointF((float)(cx + r * Math.Cos(a)), (float)(cy + r * Math.Sin(a))));
            }
            return pts;
        }

        /// <summary>
        /// Builds the composite homogeneous transformation matrix M = T * R * S.
        /// </summary>
        public Matrix3x3 GetTransformMatrix()
        {
            Matrix3x3 translation = Matrix3x3.Translation(Position.X, Position.Y);
            Matrix3x3 rotation = Matrix3x3.Rotation(AngleRadians);
            Matrix3x3 scaling = Matrix3x3.Scaling(Scale, Scale);

            Matrix3x3 tr = Matrix3x3.Multiply(translation, rotation);
            return Matrix3x3.Multiply(tr, scaling);
        }

        public void Render(PixelCanvas canvas, bool clippingEnabled, RectangleF clipRect)
        {
            Matrix3x3 matrix = GetTransformMatrix();

            Color wheelFill = Color.FromArgb(35, 38, 44);
            Color wheelBorder = Color.FromArgb(20, 20, 25);
            for (int i = 0; i < wheelsLocal.Count; i++)
            {
                RenderPart(canvas, matrix, wheelsLocal[i], wheelFill, wheelBorder, clippingEnabled, clipRect);
            }

            Color chassisBorder = Color.FromArgb(95, 18, 18);
            RenderPart(canvas, matrix, chassisLocal, BodyColor, chassisBorder, clippingEnabled, clipRect);

            Color cabinFill = Color.FromArgb(236, 240, 246);
            Color cabinBorder = Color.FromArgb(70, 80, 95);
            RenderPart(canvas, matrix, cabinLocal, cabinFill, cabinBorder, clippingEnabled, clipRect);

            Color glassFill = Color.FromArgb(120, 200, 238);
            Color glassBorder = Color.FromArgb(45, 95, 130);
            RenderPart(canvas, matrix, windshieldLocal, glassFill, glassBorder, clippingEnabled, clipRect);

            // Headlights: Midpoint circle when unclipped, Sutherland-Hodgman polygon when clipped
            Color lightFill = Color.FromArgb(255, 238, 110);
            Color lightBorder = Color.FromArgb(180, 140, 20);
            if (!clippingEnabled)
            {
                PointF leftCenter = matrix.TransformPoint(new PointF(20.5f, -5.2f));
                PointF rightCenter = matrix.TransformPoint(new PointF(20.5f, 5.2f));
                int r = Math.Max(1, (int)Math.Round(2.0 * Scale));

                RasterAlgorithms.DrawCircleMidpoint(canvas, (int)Math.Round(leftCenter.X), (int)Math.Round(leftCenter.Y), r, lightFill);
                canvas.PutPixel((int)Math.Round(leftCenter.X), (int)Math.Round(leftCenter.Y), lightFill);

                RasterAlgorithms.DrawCircleMidpoint(canvas, (int)Math.Round(rightCenter.X), (int)Math.Round(rightCenter.Y), r, lightFill);
                canvas.PutPixel((int)Math.Round(rightCenter.X), (int)Math.Round(rightCenter.Y), lightFill);
            }
            else
            {
                RenderPart(canvas, matrix, headlightLeftLocal, lightFill, lightBorder, true, clipRect);
                RenderPart(canvas, matrix, headlightRightLocal, lightFill, lightBorder, true, clipRect);
            }

            // Forward heading direction vector
            Color axisColor = Color.FromArgb(25, 65, 145);
            PointF originWorld = matrix.TransformPoint(new PointF(0f, 0f));
            PointF tipWorld = matrix.TransformPoint(new PointF(31f, 0f));
            PointF wingLeft = matrix.TransformPoint(new PointF(25f, -4f));
            PointF wingRight = matrix.TransformPoint(new PointF(25f, 4f));

            DrawTransformedSegment(canvas, originWorld, tipWorld, axisColor, clippingEnabled, clipRect);
            DrawTransformedSegment(canvas, wingLeft, tipWorld, axisColor, clippingEnabled, clipRect);
            DrawTransformedSegment(canvas, wingRight, tipWorld, axisColor, clippingEnabled, clipRect);
        }

        private static void RenderPart(
            PixelCanvas canvas,
            Matrix3x3 matrix,
            List<PointF> localVertices,
            Color fillColor,
            Color borderColor,
            bool clippingEnabled,
            RectangleF clipRect)
        {
            List<PointF> worldVertices = matrix.TransformPolygon(localVertices);
            if (clippingEnabled)
            {
                worldVertices = ClippingAlgorithms.ClipPolygonSutherlandHodgman(worldVertices, clipRect);
                if (worldVertices.Count < 3)
                {
                    return;
                }
            }

            FillAlgorithms.ScanlineFillPolygon(canvas, worldVertices, fillColor);
            RasterAlgorithms.DrawPolygonOutline(canvas, worldVertices, borderColor);
        }

        private static void DrawTransformedSegment(
            PixelCanvas canvas,
            PointF a,
            PointF b,
            Color color,
            bool clippingEnabled,
            RectangleF clipRect)
        {
            if (clippingEnabled)
            {
                PointF c1;
                PointF c2;
                if (!ClippingAlgorithms.ClipLineCohenSutherland(a, b, clipRect, out c1, out c2))
                {
                    return;
                }
                a = c1;
                b = c2;
            }

            RasterAlgorithms.DrawLineBresenham(
                canvas,
                (int)Math.Round(a.X),
                (int)Math.Round(a.Y),
                (int)Math.Round(b.X),
                (int)Math.Round(b.Y),
                color);
        }
    }
}
