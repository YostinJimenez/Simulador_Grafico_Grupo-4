using System;
using System.Collections.Generic;
using System.Drawing;
using TrabajoGrupal_SilumadorGráfico.Models;

namespace TrabajoGrupal_SilumadorGráfico.Algorithms
{
    /// <summary>
    /// Fundamental 2D rasterization algorithms: DDA, Bresenham line, Midpoint Circle, and Midpoint Ellipse.
    /// </summary>
    public static class RasterAlgorithms
    {
        public static void DrawLineBresenham(PixelCanvas canvas, int x0, int y0, int x1, int y1, Color color)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                canvas.PutPixel(x0, y0, color);
                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
        }

        public static void DrawLineDDA(PixelCanvas canvas, int x0, int y0, int x1, int y1, Color color)
        {
            int dx = x1 - x0;
            int dy = y1 - y0;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));

            if (steps == 0)
            {
                canvas.PutPixel(x0, y0, color);
                return;
            }

            double xIncrement = dx / (double)steps;
            double yIncrement = dy / (double)steps;
            double x = x0;
            double y = y0;

            for (int i = 0; i <= steps; i++)
            {
                canvas.PutPixel((int)Math.Round(x), (int)Math.Round(y), color);
                x += xIncrement;
                y += yIncrement;
            }
        }

        public static void DrawDashedLineBresenham(PixelCanvas canvas, int x0, int y0, int x1, int y1, Color color, int dashLength)
        {
            if (dashLength < 1)
            {
                dashLength = 4;
            }

            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;
            int step = 0;

            while (true)
            {
                if ((step / dashLength) % 2 == 0)
                {
                    canvas.PutPixel(x0, y0, color);
                }

                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }

                step++;
            }
        }

        public static void DrawCircleMidpoint(PixelCanvas canvas, int xc, int yc, int r, Color color)
        {
            if (r < 0)
            {
                return;
            }
            if (r == 0)
            {
                canvas.PutPixel(xc, yc, color);
                return;
            }

            int x = 0;
            int y = r;
            int p = 1 - r;

            PlotCirclePoints(canvas, xc, yc, x, y, color);

            while (x < y)
            {
                x++;
                if (p < 0)
                {
                    p += 2 * x + 1;
                }
                else
                {
                    y--;
                    p += 2 * (x - y) + 1;
                }
                PlotCirclePoints(canvas, xc, yc, x, y, color);
            }
        }

        private static void PlotCirclePoints(PixelCanvas canvas, int xc, int yc, int x, int y, Color color)
        {
            canvas.PutPixel(xc + x, yc + y, color);
            canvas.PutPixel(xc - x, yc + y, color);
            canvas.PutPixel(xc + x, yc - y, color);
            canvas.PutPixel(xc - x, yc - y, color);
            canvas.PutPixel(xc + y, yc + x, color);
            canvas.PutPixel(xc - y, yc + x, color);
            canvas.PutPixel(xc + y, yc - x, color);
            canvas.PutPixel(xc - y, yc - x, color);
        }

        public static void DrawEllipseMidpoint(PixelCanvas canvas, int xc, int yc, int rx, int ry, Color color)
        {
            if (rx < 0 || ry < 0)
            {
                return;
            }
            if (rx == 0 && ry == 0)
            {
                canvas.PutPixel(xc, yc, color);
                return;
            }
            if (ry == 0)
            {
                DrawLineBresenham(canvas, xc - rx, yc, xc + rx, yc, color);
                return;
            }
            if (rx == 0)
            {
                DrawLineBresenham(canvas, xc, yc - ry, xc, yc + ry, color);
                return;
            }

            int x = 0;
            int y = ry;

            double rx2 = (double)rx * rx;
            double ry2 = (double)ry * ry;
            double dx = 2.0 * ry2 * x;
            double dy = 2.0 * rx2 * y;

            // Region 1: slope magnitude < 1
            double p1 = ry2 - (rx2 * ry) + (0.25 * rx2);
            while (dx < dy)
            {
                PlotEllipsePoints(canvas, xc, yc, x, y, color);
                x++;
                dx += 2.0 * ry2;
                if (p1 < 0.0)
                {
                    p1 += dx + ry2;
                }
                else
                {
                    y--;
                    dy -= 2.0 * rx2;
                    p1 += dx - dy + ry2;
                }
            }

            // Region 2: slope magnitude >= 1
            double p2 = (ry2 * (x + 0.5) * (x + 0.5)) + (rx2 * (y - 1) * (y - 1)) - (rx2 * ry2);
            while (y >= 0)
            {
                PlotEllipsePoints(canvas, xc, yc, x, y, color);
                y--;
                dy -= 2.0 * rx2;
                if (p2 > 0.0)
                {
                    p2 += rx2 - dy;
                }
                else
                {
                    x++;
                    dx += 2.0 * ry2;
                    p2 += dx - dy + rx2;
                }
            }

            // Ensure closure along the horizontal axis for very flat ellipses
            while (x <= rx)
            {
                PlotEllipsePoints(canvas, xc, yc, x, 0, color);
                x++;
            }
        }

        private static void PlotEllipsePoints(PixelCanvas canvas, int xc, int yc, int x, int y, Color color)
        {
            canvas.PutPixel(xc + x, yc + y, color);
            canvas.PutPixel(xc - x, yc + y, color);
            canvas.PutPixel(xc + x, yc - y, color);
            canvas.PutPixel(xc - x, yc - y, color);
        }

        public static void DrawPolygonOutline(PixelCanvas canvas, List<PointF> points, Color color)
        {
            if (points == null || points.Count < 2)
            {
                return;
            }

            for (int i = 0; i < points.Count; i++)
            {
                PointF a = points[i];
                PointF b = points[(i + 1) % points.Count];
                DrawLineBresenham(
                    canvas,
                    (int)Math.Round(a.X),
                    (int)Math.Round(a.Y),
                    (int)Math.Round(b.X),
                    (int)Math.Round(b.Y),
                    color);
            }
        }

        public static void DrawDashedRectangle(PixelCanvas canvas, RectangleF rect, Color color, int dashLength)
        {
            int left = (int)Math.Round(rect.Left);
            int right = (int)Math.Round(rect.Right);
            int top = (int)Math.Round(rect.Top);
            int bottom = (int)Math.Round(rect.Bottom);

            DrawDashedLineBresenham(canvas, left, top, right, top, color, dashLength);
            DrawDashedLineBresenham(canvas, right, top, right, bottom, color, dashLength);
            DrawDashedLineBresenham(canvas, right, bottom, left, bottom, color, dashLength);
            DrawDashedLineBresenham(canvas, left, bottom, left, top, color, dashLength);
        }

        public static void DrawPointHandle(PixelCanvas canvas, int cx, int cy, int halfSize, Color fillColor, Color borderColor)
        {
            int left = cx - halfSize;
            int right = cx + halfSize;
            int top = cy - halfSize;
            int bottom = cy + halfSize;

            for (int y = top; y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                {
                    canvas.PutPixel(x, y, fillColor);
                }
            }

            DrawLineBresenham(canvas, left, top, right, top, borderColor);
            DrawLineBresenham(canvas, right, top, right, bottom, borderColor);
            DrawLineBresenham(canvas, right, bottom, left, bottom, borderColor);
            DrawLineBresenham(canvas, left, bottom, left, top, borderColor);
        }
    }
}
