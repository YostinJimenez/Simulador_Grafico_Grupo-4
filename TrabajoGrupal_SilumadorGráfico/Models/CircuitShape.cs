using System;
using System.Collections.Generic;
using System.Drawing;
using TrabajoGrupal_SilumadorGráfico.Algorithms;

namespace TrabajoGrupal_SilumadorGráfico.Models
{
    public enum ShapeKind
    {
        LineBresenham,
        LineDDA,
        Circle,
        Ellipse,
        Polygon,
        FloodFillSeed
    }

    /// <summary>
    /// Represents a 2D geometric element of the circuit rendered exclusively with custom rasterization algorithms.
    /// </summary>
    public class CircuitShape
    {
        public ShapeKind Kind { get; set; }
        public List<PointF> Points { get; set; }
        public Color StrokeColor { get; set; }
        public Color FillColor { get; set; }
        public bool IsFilled { get; set; }

        public CircuitShape()
        {
            Points = new List<PointF>();
            StrokeColor = Color.FromArgb(50, 55, 65);
            FillColor = Color.FromArgb(200, 215, 230);
            IsFilled = false;
        }

        public static CircuitShape CreateLine(PointF start, PointF end, Color color, bool useDda)
        {
            CircuitShape shape = new CircuitShape();
            shape.Kind = useDda ? ShapeKind.LineDDA : ShapeKind.LineBresenham;
            shape.StrokeColor = color;
            shape.Points.Add(start);
            shape.Points.Add(end);
            return shape;
        }

        public static CircuitShape CreateCircle(PointF center, float radius, Color color)
        {
            CircuitShape shape = new CircuitShape();
            shape.Kind = ShapeKind.Circle;
            shape.StrokeColor = color;
            shape.Points.Add(center);
            shape.Points.Add(new PointF(center.X + radius, center.Y));
            return shape;
        }

        public static CircuitShape CreateEllipse(PointF center, float radiusX, float radiusY, Color color)
        {
            CircuitShape shape = new CircuitShape();
            shape.Kind = ShapeKind.Ellipse;
            shape.StrokeColor = color;
            shape.Points.Add(center);
            shape.Points.Add(new PointF(center.X + radiusX, center.Y + radiusY));
            return shape;
        }

        public static CircuitShape CreatePolygon(List<PointF> vertices, Color strokeColor, Color fillColor, bool isFilled)
        {
            CircuitShape shape = new CircuitShape();
            shape.Kind = ShapeKind.Polygon;
            shape.StrokeColor = strokeColor;
            shape.FillColor = fillColor;
            shape.IsFilled = isFilled;
            shape.Points.AddRange(vertices);
            return shape;
        }

        public static CircuitShape CreateFloodFill(PointF seedPoint, Color fillColor)
        {
            CircuitShape shape = new CircuitShape();
            shape.Kind = ShapeKind.FloodFillSeed;
            shape.FillColor = fillColor;
            shape.Points.Add(seedPoint);
            return shape;
        }

        public void Render(PixelCanvas canvas, bool clippingEnabled, RectangleF clipRect)
        {
            if (Points == null || Points.Count == 0)
            {
                return;
            }

            switch (Kind)
            {
                case ShapeKind.LineBresenham:
                case ShapeKind.LineDDA:
                    RenderLine(canvas, clippingEnabled, clipRect);
                    break;

                case ShapeKind.Circle:
                    RenderCircle(canvas, clippingEnabled, clipRect);
                    break;

                case ShapeKind.Ellipse:
                    RenderEllipse(canvas, clippingEnabled, clipRect);
                    break;

                case ShapeKind.Polygon:
                    RenderPolygon(canvas, clippingEnabled, clipRect);
                    break;

                case ShapeKind.FloodFillSeed:
                    RenderFloodFill(canvas, clippingEnabled, clipRect);
                    break;
            }
        }

        private void RenderLine(PixelCanvas canvas, bool clippingEnabled, RectangleF clipRect)
        {
            if (Points.Count < 2)
            {
                return;
            }

            PointF p1 = Points[0];
            PointF p2 = Points[1];

            if (clippingEnabled)
            {
                PointF clipped1;
                PointF clipped2;
                if (!ClippingAlgorithms.ClipLineCohenSutherland(p1, p2, clipRect, out clipped1, out clipped2))
                {
                    return;
                }
                p1 = clipped1;
                p2 = clipped2;
            }

            int x0 = (int)Math.Round(p1.X);
            int y0 = (int)Math.Round(p1.Y);
            int x1 = (int)Math.Round(p2.X);
            int y1 = (int)Math.Round(p2.Y);

            if (Kind == ShapeKind.LineDDA)
            {
                RasterAlgorithms.DrawLineDDA(canvas, x0, y0, x1, y1, StrokeColor);
            }
            else
            {
                RasterAlgorithms.DrawLineBresenham(canvas, x0, y0, x1, y1, StrokeColor);
            }
        }

        private void RenderCircle(PixelCanvas canvas, bool clippingEnabled, RectangleF clipRect)
        {
            if (Points.Count < 2)
            {
                return;
            }

            PointF center = Points[0];
            PointF edge = Points[1];
            double dx = edge.X - center.X;
            double dy = edge.Y - center.Y;
            int radius = (int)Math.Round(Math.Sqrt(dx * dx + dy * dy));

            if (!clippingEnabled)
            {
                RasterAlgorithms.DrawCircleMidpoint(
                    canvas,
                    (int)Math.Round(center.X),
                    (int)Math.Round(center.Y),
                    radius,
                    StrokeColor);
            }
            else
            {
                RenderClippedConic(canvas, center.X, center.Y, radius, radius, clipRect);
            }
        }

        private void RenderEllipse(PixelCanvas canvas, bool clippingEnabled, RectangleF clipRect)
        {
            if (Points.Count < 2)
            {
                return;
            }

            PointF center = Points[0];
            PointF corner = Points[1];
            int rx = (int)Math.Round(Math.Abs(corner.X - center.X));
            int ry = (int)Math.Round(Math.Abs(corner.Y - center.Y));

            if (!clippingEnabled)
            {
                RasterAlgorithms.DrawEllipseMidpoint(
                    canvas,
                    (int)Math.Round(center.X),
                    (int)Math.Round(center.Y),
                    rx,
                    ry,
                    StrokeColor);
            }
            else
            {
                RenderClippedConic(canvas, center.X, center.Y, rx, ry, clipRect);
            }
        }

        private void RenderClippedConic(PixelCanvas canvas, float cx, float cy, int rx, int ry, RectangleF clipRect)
        {
            if (rx <= 0 && ry <= 0)
            {
                if (clipRect.Contains(cx, cy))
                {
                    canvas.PutPixel((int)Math.Round(cx), (int)Math.Round(cy), StrokeColor);
                }
                return;
            }

            const int segments = 56;
            PointF prev = new PointF(cx + rx, cy);

            for (int i = 1; i <= segments; i++)
            {
                double angle = (2.0 * Math.PI * i) / segments;
                PointF curr = new PointF(
                    (float)(cx + rx * Math.Cos(angle)),
                    (float)(cy + ry * Math.Sin(angle)));

                PointF c1;
                PointF c2;
                if (ClippingAlgorithms.ClipLineCohenSutherland(prev, curr, clipRect, out c1, out c2))
                {
                    RasterAlgorithms.DrawLineBresenham(
                        canvas,
                        (int)Math.Round(c1.X),
                        (int)Math.Round(c1.Y),
                        (int)Math.Round(c2.X),
                        (int)Math.Round(c2.Y),
                        StrokeColor);
                }

                prev = curr;
            }
        }

        private void RenderPolygon(PixelCanvas canvas, bool clippingEnabled, RectangleF clipRect)
        {
            if (Points.Count < 3)
            {
                return;
            }

            List<PointF> vertices = Points;
            if (clippingEnabled)
            {
                vertices = ClippingAlgorithms.ClipPolygonSutherlandHodgman(Points, clipRect);
                if (vertices.Count < 3)
                {
                    return;
                }
            }

            if (IsFilled)
            {
                FillAlgorithms.ScanlineFillPolygon(canvas, vertices, FillColor);
            }
            RasterAlgorithms.DrawPolygonOutline(canvas, vertices, StrokeColor);
        }

        private void RenderFloodFill(PixelCanvas canvas, bool clippingEnabled, RectangleF clipRect)
        {
            PointF seed = Points[0];
            int sx = (int)Math.Round(seed.X);
            int sy = (int)Math.Round(seed.Y);

            if (!clippingEnabled)
            {
                FillAlgorithms.FloodFill4(canvas, sx, sy, FillColor);
            }
            else
            {
                if (!clipRect.Contains(seed))
                {
                    return;
                }

                int left = (int)Math.Ceiling(clipRect.Left);
                int top = (int)Math.Ceiling(clipRect.Top);
                int right = (int)Math.Floor(clipRect.Right);
                int bottom = (int)Math.Floor(clipRect.Bottom);
                int width = Math.Max(0, right - left + 1);
                int height = Math.Max(0, bottom - top + 1);

                if (width > 0 && height > 0)
                {
                    Rectangle bounds = new Rectangle(left, top, width, height);
                    FillAlgorithms.FloodFill4Bounded(canvas, sx, sy, FillColor, bounds);
                }
            }
        }
    }
}
