using System;
using System.Collections.Generic;
using System.Drawing;
using TrabajoGrupal_SilumadorGráfico.Algorithms;

namespace TrabajoGrupal_SilumadorGráfico.Models
{
    public enum CurveKind
    {
        Bezier,
        BSpline,
        StraightPolyline
    }

    /// <summary>
    /// Manages trajectory control points, parametric curve generation, arc-length parameterization, and vehicle pose sampling.
    /// </summary>
    public class TrajectoryController
    {
        public List<PointF> ControlPoints { get; private set; }
        public CurveKind Kind { get; set; }
        public List<PointF> SampledPoints { get; private set; }
        public List<double> CumulativeLengths { get; private set; }
        public double TotalLength { get; private set; }
        public double CurrentDistance { get; set; }

        public TrajectoryController()
        {
            ControlPoints = new List<PointF>();
            SampledPoints = new List<PointF>();
            CumulativeLengths = new List<double>();
            Kind = CurveKind.Bezier;
            TotalLength = 0.0;
            CurrentDistance = 0.0;
        }

        public void Clear()
        {
            ControlPoints.Clear();
            SampledPoints.Clear();
            CumulativeLengths.Clear();
            TotalLength = 0.0;
            CurrentDistance = 0.0;
        }

        public void ResetProgress()
        {
            CurrentDistance = 0.0;
        }

        public void Rebuild()
        {
            SampledPoints.Clear();
            CumulativeLengths.Clear();
            TotalLength = 0.0;

            if (ControlPoints.Count == 0)
            {
                CurrentDistance = 0.0;
                return;
            }

            if (ControlPoints.Count == 1)
            {
                SampledPoints.Add(ControlPoints[0]);
                CumulativeLengths.Add(0.0);
                CurrentDistance = 0.0;
                return;
            }

            switch (Kind)
            {
                case CurveKind.Bezier:
                    SampledPoints = CurveAlgorithms.GenerateBezier(ControlPoints, 180);
                    break;
                case CurveKind.BSpline:
                    SampledPoints = CurveAlgorithms.GenerateBSpline(ControlPoints, 32);
                    break;
                case CurveKind.StraightPolyline:
                    SampledPoints = CurveAlgorithms.GeneratePolyline(ControlPoints, 24);
                    break;
            }

            if (SampledPoints.Count == 0)
            {
                CurrentDistance = 0.0;
                return;
            }

            CumulativeLengths.Add(0.0);
            double sum = 0.0;
            for (int i = 1; i < SampledPoints.Count; i++)
            {
                double dx = SampledPoints[i].X - SampledPoints[i - 1].X;
                double dy = SampledPoints[i].Y - SampledPoints[i - 1].Y;
                sum += Math.Sqrt(dx * dx + dy * dy);
                CumulativeLengths.Add(sum);
            }

            TotalLength = sum;
            if (CurrentDistance > TotalLength)
            {
                CurrentDistance = TotalLength;
            }
            if (CurrentDistance < 0.0)
            {
                CurrentDistance = 0.0;
            }
        }

        public bool IsClosedLoop()
        {
            if (SampledPoints.Count < 4)
            {
                return false;
            }
            PointF first = SampledPoints[0];
            PointF last = SampledPoints[SampledPoints.Count - 1];
            double dx = last.X - first.X;
            double dy = last.Y - first.Y;
            return Math.Sqrt(dx * dx + dy * dy) < 18.0;
        }

        public bool Advance(double deltaSeconds, double speedPixelsPerSecond, bool loop)
        {
            if (TotalLength <= 0.001 || SampledPoints.Count < 2)
            {
                return false;
            }

            CurrentDistance += deltaSeconds * speedPixelsPerSecond;
            if (CurrentDistance >= TotalLength)
            {
                if (loop)
                {
                    CurrentDistance = CurrentDistance % TotalLength;
                    return true;
                }
                else
                {
                    CurrentDistance = TotalLength;
                    return false;
                }
            }

            return true;
        }

        public void GetPoseAtDistance(double distance, out PointF position, out double angleRadians)
        {
            if (SampledPoints.Count == 0)
            {
                position = new PointF(100f, 100f);
                angleRadians = 0.0;
                return;
            }

            if (SampledPoints.Count == 1 || TotalLength <= 0.001)
            {
                position = SampledPoints[0];
                angleRadians = 0.0;
                return;
            }

            double clamped = distance;
            if (clamped < 0.0) clamped = 0.0;
            if (clamped > TotalLength) clamped = TotalLength;

            int segIndex = 0;
            for (int i = 0; i < CumulativeLengths.Count - 1; i++)
            {
                if (clamped >= CumulativeLengths[i] && clamped <= CumulativeLengths[i + 1])
                {
                    segIndex = i;
                    break;
                }
            }

            double segStart = CumulativeLengths[segIndex];
            double segEnd = CumulativeLengths[segIndex + 1];
            double segLen = segEnd - segStart;

            PointF a = SampledPoints[segIndex];
            PointF b = SampledPoints[segIndex + 1];

            double t = (segLen > 1e-6) ? (clamped - segStart) / segLen : 0.0;
            position = new PointF(
                (float)((1.0 - t) * a.X + t * b.X),
                (float)((1.0 - t) * a.Y + t * b.Y));

            // Find valid non-degenerate tangent direction around segIndex
            angleRadians = ComputeStableTangentAngle(segIndex);
        }

        private double ComputeStableTangentAngle(int segIndex)
        {
            int count = SampledPoints.Count;
            for (int radius = 0; radius < count; radius++)
            {
                int i0 = Math.Max(0, segIndex - radius);
                int i1 = Math.Min(count - 1, segIndex + 1 + radius);
                double dx = SampledPoints[i1].X - SampledPoints[i0].X;
                double dy = SampledPoints[i1].Y - SampledPoints[i0].Y;
                if (dx * dx + dy * dy > 1e-4)
                {
                    return Math.Atan2(dy, dx);
                }
            }
            return 0.0;
        }

        public int FindNearestControlPoint(PointF target, float maxDistance)
        {
            int bestIndex = -1;
            double bestDistSq = maxDistance * maxDistance;

            for (int i = 0; i < ControlPoints.Count; i++)
            {
                double dx = ControlPoints[i].X - target.X;
                double dy = ControlPoints[i].Y - target.Y;
                double dSq = dx * dx + dy * dy;
                if (dSq <= bestDistSq)
                {
                    bestDistSq = dSq;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        public void Render(
            PixelCanvas canvas,
            bool showControlPoints,
            int selectedControlIndex,
            bool clippingEnabled,
            RectangleF clipRect)
        {
            // Draw control polygon first (underneath curve)
            if (showControlPoints && ControlPoints.Count >= 2)
            {
                Color polygonColor = Color.FromArgb(150, 145, 135);
                for (int i = 0; i < ControlPoints.Count - 1; i++)
                {
                    PointF a = ControlPoints[i];
                    PointF b = ControlPoints[i + 1];

                    if (clippingEnabled)
                    {
                        PointF c1;
                        PointF c2;
                        if (!ClippingAlgorithms.ClipLineCohenSutherland(a, b, clipRect, out c1, out c2))
                        {
                            continue;
                        }
                        a = c1;
                        b = c2;
                    }

                    RasterAlgorithms.DrawDashedLineBresenham(
                        canvas,
                        (int)Math.Round(a.X),
                        (int)Math.Round(a.Y),
                        (int)Math.Round(b.X),
                        (int)Math.Round(b.Y),
                        polygonColor,
                        5);
                }
            }

            // Draw parametric curve trajectory
            if (SampledPoints.Count >= 2)
            {
                Color curveColor = (Kind == CurveKind.BSpline)
                    ? Color.FromArgb(145, 35, 185)
                    : (Kind == CurveKind.Bezier ? Color.FromArgb(15, 95, 210) : Color.FromArgb(20, 140, 95));

                for (int i = 0; i < SampledPoints.Count - 1; i++)
                {
                    PointF a = SampledPoints[i];
                    PointF b = SampledPoints[i + 1];

                    if (clippingEnabled)
                    {
                        PointF c1;
                        PointF c2;
                        if (!ClippingAlgorithms.ClipLineCohenSutherland(a, b, clipRect, out c1, out c2))
                        {
                            continue;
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
                        curveColor);
                }
            }

            // Draw control point handles
            if (showControlPoints)
            {
                for (int i = 0; i < ControlPoints.Count; i++)
                {
                    PointF cp = ControlPoints[i];
                    Color fill = (i == selectedControlIndex)
                        ? Color.FromArgb(70, 220, 90)
                        : (i == 0 ? Color.FromArgb(255, 210, 60) : Color.FromArgb(245, 130, 45));
                    Color border = Color.FromArgb(45, 35, 25);

                    if (!clippingEnabled)
                    {
                        RasterAlgorithms.DrawPointHandle(
                            canvas,
                            (int)Math.Round(cp.X),
                            (int)Math.Round(cp.Y),
                            4,
                            fill,
                            border);
                    }
                    else
                    {
                        List<PointF> handleSquare = new List<PointF>
                        {
                            new PointF(cp.X - 4f, cp.Y - 4f),
                            new PointF(cp.X + 4f, cp.Y - 4f),
                            new PointF(cp.X + 4f, cp.Y + 4f),
                            new PointF(cp.X - 4f, cp.Y + 4f)
                        };
                        List<PointF> clippedHandle = ClippingAlgorithms.ClipPolygonSutherlandHodgman(handleSquare, clipRect);
                        if (clippedHandle.Count >= 3)
                        {
                            FillAlgorithms.ScanlineFillPolygon(canvas, clippedHandle, fill);
                            RasterAlgorithms.DrawPolygonOutline(canvas, clippedHandle, border);
                        }
                    }
                }
            }
        }
    }
}
