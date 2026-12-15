using System;
using System.Collections.Generic;
using System.Drawing;
using TrabajoGrupal_SilumadorGráfico.Models;

namespace TrabajoGrupal_SilumadorGráfico.Algorithms
{
    /// <summary>
    /// Region filling algorithms: Scanline polygon fill and iterative 4-neighbor Flood Fill.
    /// </summary>
    public static class FillAlgorithms
    {
        public static void ScanlineFillPolygon(PixelCanvas canvas, List<PointF> vertices, Color fillColor)
        {
            if (vertices == null || vertices.Count < 3)
            {
                return;
            }

            float minYf = vertices[0].Y;
            float maxYf = vertices[0].Y;
            for (int i = 1; i < vertices.Count; i++)
            {
                if (vertices[i].Y < minYf) minYf = vertices[i].Y;
                if (vertices[i].Y > maxYf) maxYf = vertices[i].Y;
            }

            int yMin = Math.Max(0, (int)Math.Floor(minYf));
            int yMax = Math.Min(canvas.Height - 1, (int)Math.Ceiling(maxYf));
            List<double> intersections = new List<double>();

            for (int y = yMin; y <= yMax; y++)
            {
                intersections.Clear();
                int count = vertices.Count;

                for (int i = 0; i < count; i++)
                {
                    PointF p1 = vertices[i];
                    PointF p2 = vertices[(i + 1) % count];

                    // Half-open interval rule avoids double counting shared vertices
                    if ((p1.Y <= y && p2.Y > y) || (p2.Y <= y && p1.Y > y))
                    {
                        double x = p1.X + (y - p1.Y) * (p2.X - p1.X) / (double)(p2.Y - p1.Y);
                        intersections.Add(x);
                    }
                }

                intersections.Sort();

                for (int i = 0; i + 1 < intersections.Count; i += 2)
                {
                    int xStart = (int)Math.Ceiling(intersections[i]);
                    int xEnd = (int)Math.Floor(intersections[i + 1]);

                    if (xStart < 0) xStart = 0;
                    if (xEnd >= canvas.Width) xEnd = canvas.Width - 1;

                    for (int x = xStart; x <= xEnd; x++)
                    {
                        canvas.PutPixel(x, y, fillColor);
                    }
                }
            }
        }

        public static void FloodFill4(PixelCanvas canvas, int startX, int startY, Color replacementColor)
        {
            Rectangle fullBounds = new Rectangle(0, 0, canvas.Width, canvas.Height);
            FloodFill4Bounded(canvas, startX, startY, replacementColor, fullBounds);
        }

        public static void FloodFill4Bounded(PixelCanvas canvas, int startX, int startY, Color replacementColor, Rectangle bounds)
        {
            int minX = Math.Max(0, bounds.Left);
            int minY = Math.Max(0, bounds.Top);
            int maxX = Math.Min(canvas.Width - 1, bounds.Right - 1);
            int maxY = Math.Min(canvas.Height - 1, bounds.Bottom - 1);

            if (startX < minX || startX > maxX || startY < minY || startY > maxY)
            {
                return;
            }

            int targetArgb = canvas.GetPixelArgb(startX, startY);
            int replacementArgb = replacementColor.ToArgb();

            if (targetArgb == replacementArgb)
            {
                return;
            }

            Stack<Point> stack = new Stack<Point>();
            canvas.PutPixel(startX, startY, replacementColor);
            stack.Push(new Point(startX, startY));

            while (stack.Count > 0)
            {
                Point current = stack.Pop();

                TryPush(canvas, stack, current.X + 1, current.Y, minX, minY, maxX, maxY, targetArgb, replacementColor);
                TryPush(canvas, stack, current.X - 1, current.Y, minX, minY, maxX, maxY, targetArgb, replacementColor);
                TryPush(canvas, stack, current.X, current.Y + 1, minX, minY, maxX, maxY, targetArgb, replacementColor);
                TryPush(canvas, stack, current.X, current.Y - 1, minX, minY, maxX, maxY, targetArgb, replacementColor);
            }
        }

        private static void TryPush(
            PixelCanvas canvas,
            Stack<Point> stack,
            int x,
            int y,
            int minX,
            int minY,
            int maxX,
            int maxY,
            int targetArgb,
            Color replacementColor)
        {
            if (x >= minX && x <= maxX && y >= minY && y <= maxY)
            {
                if (canvas.GetPixelArgb(x, y) == targetArgb)
                {
                    canvas.PutPixel(x, y, replacementColor);
                    stack.Push(new Point(x, y));
                }
            }
        }
    }
}
