using System;
using System.Collections.Generic;
using System.Drawing;

namespace TrabajoGrupal_SilumadorGráfico.Algorithms
{
    /// <summary>
    /// Parametric trajectory generation: linear polylines, Bezier curves (De Casteljau), and Uniform Cubic B-Splines.
    /// </summary>
    public static class CurveAlgorithms
    {
        public static List<PointF> GeneratePolyline(List<PointF> controlPoints, int stepsPerSegment)
        {
            List<PointF> result = new List<PointF>();
            if (controlPoints == null || controlPoints.Count == 0)
            {
                return result;
            }
            if (controlPoints.Count == 1)
            {
                result.Add(controlPoints[0]);
                return result;
            }

            if (stepsPerSegment < 1)
            {
                stepsPerSegment = 10;
            }

            for (int i = 0; i < controlPoints.Count - 1; i++)
            {
                PointF a = controlPoints[i];
                PointF b = controlPoints[i + 1];
                int limit = (i == controlPoints.Count - 2) ? stepsPerSegment : stepsPerSegment - 1;

                for (int s = 0; s <= limit; s++)
                {
                    double t = s / (double)stepsPerSegment;
                    float x = (float)((1.0 - t) * a.X + t * b.X);
                    float y = (float)((1.0 - t) * a.Y + t * b.Y);
                    result.Add(new PointF(x, y));
                }
            }

            return result;
        }

        public static List<PointF> GenerateBezier(List<PointF> controlPoints, int totalSteps)
        {
            List<PointF> result = new List<PointF>();
            if (controlPoints == null || controlPoints.Count == 0)
            {
                return result;
            }
            if (controlPoints.Count == 1)
            {
                result.Add(controlPoints[0]);
                return result;
            }

            if (totalSteps < 2)
            {
                totalSteps = 50;
            }

            for (int step = 0; step <= totalSteps; step++)
            {
                double t = step / (double)totalSteps;
                result.Add(EvaluateDeCasteljau(controlPoints, t));
            }

            return result;
        }

        public static PointF EvaluateDeCasteljau(List<PointF> controlPoints, double t)
        {
            int n = controlPoints.Count;
            PointF[] work = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                work[i] = controlPoints[i];
            }

            for (int level = 1; level < n; level++)
            {
                for (int i = 0; i < n - level; i++)
                {
                    float x = (float)((1.0 - t) * work[i].X + t * work[i + 1].X);
                    float y = (float)((1.0 - t) * work[i].Y + t * work[i + 1].Y);
                    work[i] = new PointF(x, y);
                }
            }

            return work[0];
        }

        public static List<PointF> GenerateBSpline(List<PointF> controlPoints, int stepsPerSpan)
        {
            List<PointF> result = new List<PointF>();
            if (controlPoints == null || controlPoints.Count == 0)
            {
                return result;
            }
            if (controlPoints.Count == 1)
            {
                result.Add(controlPoints[0]);
                return result;
            }

            if (stepsPerSpan < 2)
            {
                stepsPerSpan = 20;
            }

            // Clamp endpoints with multiplicity 3 so the cubic B-Spline interpolates first and last points
            List<PointF> padded = new List<PointF>(controlPoints.Count + 4);
            PointF first = controlPoints[0];
            PointF last = controlPoints[controlPoints.Count - 1];

            padded.Add(first);
            padded.Add(first);
            for (int i = 0; i < controlPoints.Count; i++)
            {
                padded.Add(controlPoints[i]);
            }
            padded.Add(last);
            padded.Add(last);

            int spanCount = padded.Count - 3;
            for (int span = 0; span < spanCount; span++)
            {
                PointF p0 = padded[span];
                PointF p1 = padded[span + 1];
                PointF p2 = padded[span + 2];
                PointF p3 = padded[span + 3];

                int limit = (span == spanCount - 1) ? stepsPerSpan : stepsPerSpan - 1;
                for (int s = 0; s <= limit; s++)
                {
                    double u = s / (double)stepsPerSpan;
                    double u2 = u * u;
                    double u3 = u2 * u;
                    double oneMinusU = 1.0 - u;

                    double b0 = (oneMinusU * oneMinusU * oneMinusU) / 6.0;
                    double b1 = (3.0 * u3 - 6.0 * u2 + 4.0) / 6.0;
                    double b2 = (-3.0 * u3 + 3.0 * u2 + 3.0 * u + 1.0) / 6.0;
                    double b3 = u3 / 6.0;

                    float x = (float)(b0 * p0.X + b1 * p1.X + b2 * p2.X + b3 * p3.X);
                    float y = (float)(b0 * p0.Y + b1 * p1.Y + b2 * p2.Y + b3 * p3.Y);
                    result.Add(new PointF(x, y));
                }
            }

            return result;
        }
    }
}
