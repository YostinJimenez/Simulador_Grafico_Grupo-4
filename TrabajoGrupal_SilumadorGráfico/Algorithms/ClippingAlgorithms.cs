using System;
using System.Collections.Generic;
using System.Drawing;

namespace TrabajoGrupal_SilumadorGráfico.Algorithms
{
    /// <summary>
    /// 2D clipping algorithms: Cohen-Sutherland for line segments and Sutherland-Hodgman for polygons.
    /// </summary>
    public static class ClippingAlgorithms
    {
        private const int INSIDE = 0;
        private const int LEFT = 1;
        private const int RIGHT = 2;
        private const int TOP = 4;
        private const int BOTTOM = 8;

        private enum ClipEdge
        {
            Left,
            Right,
            Top,
            Bottom
        }

        private static int ComputeOutCode(double x, double y, double xMin, double yMin, double xMax, double yMax)
        {
            int code = INSIDE;
            if (x < xMin)
            {
                code |= LEFT;
            }
            else if (x > xMax)
            {
                code |= RIGHT;
            }

            if (y < yMin)
            {
                code |= TOP;
            }
            else if (y > yMax)
            {
                code |= BOTTOM;
            }

            return code;
        }

        public static bool ClipLineCohenSutherland(
            PointF p1,
            PointF p2,
            RectangleF clipRect,
            out PointF outP1,
            out PointF outP2)
        {
            outP1 = p1;
            outP2 = p2;

            if (clipRect.Width <= 0f || clipRect.Height <= 0f)
            {
                return false;
            }

            double xMin = clipRect.Left;
            double yMin = clipRect.Top;
            double xMax = clipRect.Right;
            double yMax = clipRect.Bottom;

            double x0 = p1.X;
            double y0 = p1.Y;
            double x1 = p2.X;
            double y1 = p2.Y;

            int outcode0 = ComputeOutCode(x0, y0, xMin, yMin, xMax, yMax);
            int outcode1 = ComputeOutCode(x1, y1, xMin, yMin, xMax, yMax);

            for (int iter = 0; iter < 16; iter++)
            {
                if ((outcode0 | outcode1) == 0)
                {
                    outP1 = new PointF((float)x0, (float)y0);
                    outP2 = new PointF((float)x1, (float)y1);
                    return true;
                }

                if ((outcode0 & outcode1) != 0)
                {
                    return false;
                }

                int outcodeOut = (outcode0 != 0) ? outcode0 : outcode1;
                double x = 0.0;
                double y = 0.0;

                if ((outcodeOut & TOP) != 0)
                {
                    if (Math.Abs(y1 - y0) < 1e-9) return false;
                    x = x0 + (x1 - x0) * (yMin - y0) / (y1 - y0);
                    y = yMin;
                }
                else if ((outcodeOut & BOTTOM) != 0)
                {
                    if (Math.Abs(y1 - y0) < 1e-9) return false;
                    x = x0 + (x1 - x0) * (yMax - y0) / (y1 - y0);
                    y = yMax;
                }
                else if ((outcodeOut & RIGHT) != 0)
                {
                    if (Math.Abs(x1 - x0) < 1e-9) return false;
                    y = y0 + (y1 - y0) * (xMax - x0) / (x1 - x0);
                    x = xMax;
                }
                else if ((outcodeOut & LEFT) != 0)
                {
                    if (Math.Abs(x1 - x0) < 1e-9) return false;
                    y = y0 + (y1 - y0) * (xMin - x0) / (x1 - x0);
                    x = xMin;
                }

                if (outcodeOut == outcode0)
                {
                    x0 = x;
                    y0 = y;
                    outcode0 = ComputeOutCode(x0, y0, xMin, yMin, xMax, yMax);
                }
                else
                {
                    x1 = x;
                    y1 = y;
                    outcode1 = ComputeOutCode(x1, y1, xMin, yMin, xMax, yMax);
                }
            }

            return false;
        }

        public static List<PointF> ClipPolygonSutherlandHodgman(List<PointF> subjectPolygon, RectangleF clipRect)
        {
            List<PointF> output = new List<PointF>();
            if (subjectPolygon == null || subjectPolygon.Count < 3 || clipRect.Width <= 0f || clipRect.Height <= 0f)
            {
                return output;
            }

            output.AddRange(subjectPolygon);
            output = ClipPolygonAgainstEdge(output, ClipEdge.Left, clipRect);
            if (output.Count == 0) return output;

            output = ClipPolygonAgainstEdge(output, ClipEdge.Right, clipRect);
            if (output.Count == 0) return output;

            output = ClipPolygonAgainstEdge(output, ClipEdge.Top, clipRect);
            if (output.Count == 0) return output;

            output = ClipPolygonAgainstEdge(output, ClipEdge.Bottom, clipRect);
            return output;
        }

        private static List<PointF> ClipPolygonAgainstEdge(List<PointF> input, ClipEdge edge, RectangleF rect)
        {
            List<PointF> output = new List<PointF>();
            if (input.Count == 0)
            {
                return output;
            }

            PointF prev = input[input.Count - 1];
            bool prevInside = IsInsideEdge(prev, edge, rect);

            for (int i = 0; i < input.Count; i++)
            {
                PointF curr = input[i];
                bool currInside = IsInsideEdge(curr, edge, rect);

                if (currInside)
                {
                    if (!prevInside)
                    {
                        output.Add(ComputeEdgeIntersection(prev, curr, edge, rect));
                    }
                    output.Add(curr);
                }
                else if (prevInside)
                {
                    output.Add(ComputeEdgeIntersection(prev, curr, edge, rect));
                }

                prev = curr;
                prevInside = currInside;
            }

            return output;
        }

        private static bool IsInsideEdge(PointF point, ClipEdge edge, RectangleF rect)
        {
            switch (edge)
            {
                case ClipEdge.Left:
                    return point.X >= rect.Left;
                case ClipEdge.Right:
                    return point.X <= rect.Right;
                case ClipEdge.Top:
                    return point.Y >= rect.Top;
                case ClipEdge.Bottom:
                    return point.Y <= rect.Bottom;
                default:
                    return false;
            }
        }

        private static PointF ComputeEdgeIntersection(PointF a, PointF b, ClipEdge edge, RectangleF rect)
        {
            double dx = b.X - a.X;
            double dy = b.Y - a.Y;

            switch (edge)
            {
                case ClipEdge.Left:
                {
                    double t = Math.Abs(dx) < 1e-9 ? 0.0 : (rect.Left - a.X) / dx;
                    return new PointF(rect.Left, (float)(a.Y + t * dy));
                }
                case ClipEdge.Right:
                {
                    double t = Math.Abs(dx) < 1e-9 ? 0.0 : (rect.Right - a.X) / dx;
                    return new PointF(rect.Right, (float)(a.Y + t * dy));
                }
                case ClipEdge.Top:
                {
                    double t = Math.Abs(dy) < 1e-9 ? 0.0 : (rect.Top - a.Y) / dy;
                    return new PointF((float)(a.X + t * dx), rect.Top);
                }
                case ClipEdge.Bottom:
                {
                    double t = Math.Abs(dy) < 1e-9 ? 0.0 : (rect.Bottom - a.Y) / dy;
                    return new PointF((float)(a.X + t * dx), rect.Bottom);
                }
                default:
                    return a;
            }
        }
    }
}
