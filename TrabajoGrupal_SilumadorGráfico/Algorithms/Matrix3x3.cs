using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace TrabajoGrupal_SilumadorGráfico.Algorithms
{
    /// <summary>
    /// Homogeneous 3x3 matrix for 2D geometric transformations using column vectors: P' = M * P, P = [x, y, 1]^T.
    /// </summary>
    public class Matrix3x3
    {
        public readonly double[,] Values;

        public Matrix3x3()
        {
            Values = new double[3, 3];
        }

        public double this[int row, int col]
        {
            get { return Values[row, col]; }
            set { Values[row, col] = value; }
        }

        public static Matrix3x3 Identity()
        {
            Matrix3x3 matrix = new Matrix3x3();
            matrix[0, 0] = 1.0;
            matrix[1, 1] = 1.0;
            matrix[2, 2] = 1.0;
            return matrix;
        }

        public static Matrix3x3 Translation(double tx, double ty)
        {
            Matrix3x3 matrix = Identity();
            matrix[0, 2] = tx;
            matrix[1, 2] = ty;
            return matrix;
        }

        public static Matrix3x3 Rotation(double radians)
        {
            double cos = Math.Cos(radians);
            double sin = Math.Sin(radians);

            Matrix3x3 matrix = Identity();
            matrix[0, 0] = cos;
            matrix[0, 1] = -sin;
            matrix[1, 0] = sin;
            matrix[1, 1] = cos;
            return matrix;
        }

        public static Matrix3x3 Scaling(double sx, double sy)
        {
            Matrix3x3 matrix = Identity();
            matrix[0, 0] = sx;
            matrix[1, 1] = sy;
            return matrix;
        }

        public static Matrix3x3 Multiply(Matrix3x3 a, Matrix3x3 b)
        {
            Matrix3x3 result = new Matrix3x3();
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    double sum = 0.0;
                    for (int k = 0; k < 3; k++)
                    {
                        sum += a[row, k] * b[k, col];
                    }
                    result[row, col] = sum;
                }
            }
            return result;
        }

        public PointF TransformPoint(PointF point)
        {
            double x = Values[0, 0] * point.X + Values[0, 1] * point.Y + Values[0, 2];
            double y = Values[1, 0] * point.X + Values[1, 1] * point.Y + Values[1, 2];
            return new PointF((float)x, (float)y);
        }

        public List<PointF> TransformPolygon(List<PointF> points)
        {
            List<PointF> result = new List<PointF>(points.Count);
            for (int i = 0; i < points.Count; i++)
            {
                result.Add(TransformPoint(points[i]));
            }
            return result;
        }

        public string FormatMatrix()
        {
            StringBuilder sb = new StringBuilder();
            for (int row = 0; row < 3; row++)
            {
                string c0 = Values[row, 0].ToString("0.00", CultureInfo.InvariantCulture).PadLeft(7);
                string c1 = Values[row, 1].ToString("0.00", CultureInfo.InvariantCulture).PadLeft(7);
                string c2 = Values[row, 2].ToString("0.00", CultureInfo.InvariantCulture).PadLeft(8);
                sb.Append("| ").Append(c0).Append(" ").Append(c1).Append(" ").Append(c2).Append(" |");
                if (row < 2)
                {
                    sb.AppendLine();
                }
            }
            return sb.ToString();
        }
    }
}
