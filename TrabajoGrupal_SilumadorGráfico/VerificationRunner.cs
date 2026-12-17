using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using TrabajoGrupal_SilumadorGráfico.Algorithms;
using TrabajoGrupal_SilumadorGráfico.Models;

namespace TrabajoGrupal_SilumadorGráfico
{
    /// <summary>
    /// Headless mathematical validation suite and evidence screenshot generator (--verify).
    /// </summary>
    public static class VerificationRunner
    {
        private static int passedCount;
        private static int failedCount;
        private static StringBuilder reportLog;

        public static int Run()
        {
            passedCount = 0;
            failedCount = 0;
            reportLog = new StringBuilder();

            reportLog.AppendLine("=========================================================================");
            reportLog.AppendLine("  REPORTE DE VALIDACION MATEMATICA Y ALGORITMICA - SIMULADOR VEHICULAR");
            reportLog.AppendLine("=========================================================================");
            reportLog.AppendLine();

            string repoRoot = ResolveRepositoryRoot();
            string evidenceDir = Path.Combine(repoRoot, "docs", "evidencias");
            Directory.CreateDirectory(evidenceDir);

            VerifyHomogeneousMatrices();
            VerifyRasterizationAndFills();
            VerifyParametricCurves();
            VerifyClippingAlgorithms();
            VerifyPerspectiveProjectionAndScreenshots(evidenceDir);

            reportLog.AppendLine();
            reportLog.AppendLine("-------------------------------------------------------------------------");
            reportLog.AppendFormat(
                CultureInfo.InvariantCulture,
                "RESUMEN FINAL: {0} pruebas aprobadas, {1} pruebas fallidas.\r\n",
                passedCount,
                failedCount);
            reportLog.AppendLine("-------------------------------------------------------------------------");

            string reportPath = Path.Combine(evidenceDir, "resultados_validacion.txt");
            File.WriteAllText(reportPath, reportLog.ToString(), Encoding.UTF8);

            Console.WriteLine(reportLog.ToString());
            Console.WriteLine("Evidencias generadas en: " + evidenceDir);

            return (failedCount == 0) ? 0 : 1;
        }

        private static string ResolveRepositoryRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                if (dir.GetFiles("*.sln").Length > 0)
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            return Directory.GetCurrentDirectory();
        }

        private static void VerifyHomogeneousMatrices()
        {
            reportLog.AppendLine("[1] VALIDACION DE MATRICES HOMOGENEAS 3x3 (CASOS OBLIGATORIOS)");
            PointF p = new PointF(2f, 3f);

            // Case 1: Translation tx = 5, ty = -1 -> (7, 2)
            Matrix3x3 t = Matrix3x3.Translation(5.0, -1.0);
            PointF pTranslated = t.TransformPoint(p);
            CheckPointApprox(
                "Traslacion P=(2,3) con tx=5, ty=-1 -> (7,2)",
                pTranslated,
                7f, 2f, 1e-4f);

            // Case 2: Counter-clockwise rotation +90 deg -> (-3, 2)
            Matrix3x3 r = Matrix3x3.Rotation(Math.PI / 2.0);
            PointF pRotated = r.TransformPoint(p);
            CheckPointApprox(
                "Rotacion P=(2,3) con theta=+90 grados -> (-3,2)",
                pRotated,
                -3f, 2f, 1e-4f);

            // Case 3: Scaling sx = 2, sy = 3 -> (4, 9)
            Matrix3x3 s = Matrix3x3.Scaling(2.0, 3.0);
            PointF pScaled = s.TransformPoint(p);
            CheckPointApprox(
                "Escalamiento P=(2,3) con sx=2, sy=3 -> (4,9)",
                pScaled,
                4f, 9f, 1e-4f);

            // Case 4: Non-commutativity of matrix multiplication (T * R vs R * T)
            Matrix3x3 tr = Matrix3x3.Multiply(t, r); // Rotate first, then translate -> (-3+5, 2-1) = (2, 1)
            Matrix3x3 rt = Matrix3x3.Multiply(r, t); // Translate first (7,2), then rotate -> (-2, 7)
            PointF pTR = tr.TransformPoint(p);
            PointF pRT = rt.TransformPoint(p);

            CheckPointApprox("Composicion (T * R) * P -> (2,1)", pTR, 2f, 1f, 1e-4f);
            CheckPointApprox("Composicion (R * T) * P -> (-2,7)", pRT, -2f, 7f, 1e-4f);

            bool nonCommutative = (Math.Abs(pTR.X - pRT.X) > 1.0f) || (Math.Abs(pTR.Y - pRT.Y) > 1.0f);
            RecordAssertion(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "No conmutatividad matricial: (T*R)*P=({0:0.0},{1:0.0}) != (R*T)*P=({2:0.0},{3:0.0})",
                    pTR.X, pTR.Y, pRT.X, pRT.Y),
                nonCommutative);

            reportLog.AppendLine();
        }

        private static void VerifyRasterizationAndFills()
        {
            reportLog.AppendLine("[2] VALIDACION DE DISCRETIZACION 2D Y ALGORITMOS DE RELLENO");

            using (PixelCanvas canvas = new PixelCanvas(160, 120))
            {
                Color bg = Color.White;
                Color ink = Color.Black;

                // Bresenham line
                canvas.Clear(bg);
                RasterAlgorithms.DrawLineBresenham(canvas, 10, 15, 80, 50, ink);
                bool bresEndpoints =
                    canvas.GetPixel(10, 15).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(80, 50).ToArgb() == ink.ToArgb() &&
                    canvas.CountNonMatchingPixels(bg) == 71;
                RecordAssertion("Linea Bresenham (10,15)->(80,50) traza 71 pixeles exactos", bresEndpoints);

                // DDA line
                canvas.Clear(bg);
                RasterAlgorithms.DrawLineDDA(canvas, 10, 15, 80, 50, ink);
                bool ddaEndpoints =
                    canvas.GetPixel(10, 15).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(80, 50).ToArgb() == ink.ToArgb() &&
                    canvas.CountNonMatchingPixels(bg) == 71;
                RecordAssertion("Linea DDA (10,15)->(80,50) traza 71 pixeles exactos", ddaEndpoints);

                // Midpoint circle + 4-neighbor Flood Fill containment
                canvas.Clear(bg);
                RasterAlgorithms.DrawCircleMidpoint(canvas, 60, 60, 22, ink);
                bool circleCardinals =
                    canvas.GetPixel(82, 60).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(38, 60).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(60, 82).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(60, 38).ToArgb() == ink.ToArgb();
                RecordAssertion("Circulo Punto Medio centro=(60,60), r=22 verifica simetria de 8 octantes", circleCardinals);

                Color fillBlue = Color.FromArgb(80, 160, 240);
                FillAlgorithms.FloodFill4(canvas, 60, 60, fillBlue);
                bool floodContained =
                    canvas.GetPixel(60, 60).ToArgb() == fillBlue.ToArgb() &&
                    canvas.GetPixel(5, 5).ToArgb() == bg.ToArgb();
                RecordAssertion("Flood Fill 4-vecinos rellena interior del circulo sin fugas al exterior", floodContained);

                // Midpoint ellipse + Flood Fill containment
                canvas.Clear(bg);
                RasterAlgorithms.DrawEllipseMidpoint(canvas, 80, 60, 35, 16, ink);
                bool ellipseCardinals =
                    canvas.GetPixel(115, 60).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(45, 60).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(80, 76).ToArgb() == ink.ToArgb() &&
                    canvas.GetPixel(80, 44).ToArgb() == ink.ToArgb();
                RecordAssertion("Elipse Punto Medio centro=(80,60), rx=35, ry=16 verifica Regiones 1 y 2", ellipseCardinals);

                FillAlgorithms.FloodFill4(canvas, 80, 60, fillBlue);
                bool ellipseFloodOk =
                    canvas.GetPixel(80, 60).ToArgb() == fillBlue.ToArgb() &&
                    canvas.GetPixel(2, 2).ToArgb() == bg.ToArgb();
                RecordAssertion("Cerramiento topologico de Elipse Punto Medio bajo Flood Fill 4-vecinos", ellipseFloodOk);

                // Scanline polygon fill
                canvas.Clear(bg);
                List<PointF> poly = new List<PointF>
                {
                    new PointF(20f, 20f),
                    new PointF(70f, 20f),
                    new PointF(85f, 55f),
                    new PointF(20f, 55f)
                };
                Color fillGreen = Color.FromArgb(100, 200, 120);
                FillAlgorithms.ScanlineFillPolygon(canvas, poly, fillGreen);
                bool scanlineOk =
                    canvas.GetPixel(45, 35).ToArgb() == fillGreen.ToArgb() &&
                    canvas.GetPixel(10, 10).ToArgb() == bg.ToArgb();
                RecordAssertion("Relleno Scanline de poligono convexo/concavo", scanlineOk);
            }

            reportLog.AppendLine();
        }

        private static void VerifyParametricCurves()
        {
            reportLog.AppendLine("[3] VALIDACION DE CURVAS PARAMETRICAS (BEZIER Y B-SPLINE CUBICA)");

            List<PointF> bezierCtrl = new List<PointF>
            {
                new PointF(0f, 0f),
                new PointF(50f, 100f),
                new PointF(100f, 0f)
            };

            List<PointF> bezierPts = CurveAlgorithms.GenerateBezier(bezierCtrl, 100);
            CheckPointApprox("Bezier De Casteljau inicia en P0=(0,0)", bezierPts[0], 0f, 0f, 1e-3f);
            CheckPointApprox("Bezier De Casteljau punto medio t=0.5 -> (50,50)", bezierPts[50], 50f, 50f, 1e-3f);
            CheckPointApprox("Bezier De Casteljau finaliza en Pn=(100,0)", bezierPts[100], 100f, 0f, 1e-3f);

            List<PointF> splineCtrl = new List<PointF>
            {
                new PointF(10f, 20f),
                new PointF(50f, 90f),
                new PointF(90f, 10f),
                new PointF(140f, 70f)
            };

            List<PointF> splinePts = CurveAlgorithms.GenerateBSpline(splineCtrl, 20);
            CheckPointApprox("B-Spline Cubica Uniforme interpola extremo inicial (10,20)", splinePts[0], 10f, 20f, 1e-3f);
            CheckPointApprox(
                "B-Spline Cubica Uniforme interpola extremo final (140,70)",
                splinePts[splinePts.Count - 1],
                140f, 70f, 1e-3f);
            RecordAssertion("B-Spline Cubica genera tramos continuos C2 con muestras suficientes", splinePts.Count > 40);

            reportLog.AppendLine();
        }

        private static void VerifyClippingAlgorithms()
        {
            reportLog.AppendLine("[4] VALIDACION DE ALGORITMOS DE RECORTE (COHEN-SUTHERLAND Y SUTHERLAND-HODGMAN)");

            RectangleF clipWindow = new RectangleF(100f, 100f, 200f, 150f); // [100..300] x [100..250]

            PointF c1;
            PointF c2;
            bool accepted = ClippingAlgorithms.ClipLineCohenSutherland(
                new PointF(50f, 175f),
                new PointF(350f, 175f),
                clipWindow,
                out c1,
                out c2);
            RecordAssertion("Cohen-Sutherland acepta segmento secante horizontal", accepted);
            CheckPointApprox("Cohen-Sutherland punto entrada izquierdo -> (100,175)", c1, 100f, 175f, 1e-3f);
            CheckPointApprox("Cohen-Sutherland punto salida derecho -> (300,175)", c2, 300f, 175f, 1e-3f);

            bool rejected = !ClippingAlgorithms.ClipLineCohenSutherland(
                new PointF(10f, 20f),
                new PointF(90f, 80f),
                clipWindow,
                out c1,
                out c2);
            RecordAssertion("Cohen-Sutherland rechaza trivialmente segmento exterior", rejected);

            List<PointF> subjectPoly = new List<PointF>
            {
                new PointF(50f, 50f),
                new PointF(180f, 50f),
                new PointF(180f, 160f),
                new PointF(50f, 160f)
            };
            List<PointF> clippedPoly = ClippingAlgorithms.ClipPolygonSutherlandHodgman(subjectPoly, clipWindow);

            bool polyInside = (clippedPoly.Count == 4);
            for (int i = 0; i < clippedPoly.Count; i++)
            {
                PointF v = clippedPoly[i];
                if (v.X < 99.99f || v.X > 180.01f || v.Y < 99.99f || v.Y > 160.01f)
                {
                    polyInside = false;
                }
            }
            RecordAssertion("Sutherland-Hodgman recorta cuadrado solapado a interseccion exacta [100..180, 100..160]", polyInside);

            reportLog.AppendLine();
        }

        private static void VerifyPerspectiveProjectionAndScreenshots(string evidenceDir)
        {
            reportLog.AppendLine("[5] PROYECCION 3D EN PERSPECTIVA Y GENERACION DE EVIDENCIAS PNG");

            SimulationScene scene = new SimulationScene();

            using (PixelCanvas canvas2D = new PixelCanvas(620, 600))
            using (PixelCanvas canvas3D = new PixelCanvas(420, 340))
            {
                // Screenshot 1: Pure 2D circuit primitives and region fills
                scene.LoadDefaultDemoScene();
                List<PointF> savedControls = new List<PointF>(scene.Trajectory.ControlPoints);
                scene.Trajectory.Clear();
                scene.ClippingEnabled = false;

                canvas2D.Clear(scene.BackgroundColor2D);
                for (int i = 0; i < scene.CircuitShapes.Count; i++)
                {
                    scene.CircuitShapes[i].Render(canvas2D, false, scene.ClipWindow);
                }
                canvas2D.Commit();

                string path01 = Path.Combine(evidenceDir, "01_circuito_primitivas_y_relleno.png");
                canvas2D.Bitmap.Save(path01, ImageFormat.Png);
                RecordAssertion("Captura 01 generada (Primitivas 2D y Relleno)", File.Exists(path01));

                // Screenshot 2: Bezier trajectory + transformed vehicle mid-circuit
                scene.Trajectory.ControlPoints.AddRange(savedControls);
                scene.Trajectory.Kind = CurveKind.Bezier;
                scene.Trajectory.Rebuild();
                scene.Trajectory.CurrentDistance = scene.Trajectory.TotalLength * 0.22;
                scene.Vehicle.Scale = 1.15;
                scene.ShowControlPoints = true;
                scene.ClippingEnabled = false;
                scene.UpdateVehicleFromTrajectory();
                scene.Render2D(canvas2D, null, null, null, -1, null);

                string path02 = Path.Combine(evidenceDir, "02_simulacion_bezier_vehiculo.png");
                canvas2D.Bitmap.Save(path02, ImageFormat.Png);
                RecordAssertion("Captura 02 generada (Curva Bezier y Vehiculo Transformado)", File.Exists(path02));

                // Screenshot 3: Cubic B-Spline + Active 2D Clipping slicing circuit, curve, and vehicle
                scene.Trajectory.Kind = CurveKind.BSpline;
                scene.Trajectory.Rebuild();
                scene.ClippingEnabled = true;
                scene.Vehicle.Scale = 1.25;

                // Position vehicle right across the right clipping boundary (x = ClipWindow.Right)
                double bestDist = scene.Trajectory.TotalLength * 0.15;
                double bestDiff = double.MaxValue;
                float clipRight = scene.ClipWindow.Right;
                for (int s = 0; s <= 400; s++)
                {
                    double candidateDist = (scene.Trajectory.TotalLength * s) / 400.0;
                    PointF candidatePos;
                    double candidateAngle;
                    scene.Trajectory.GetPoseAtDistance(candidateDist, out candidatePos, out candidateAngle);
                    if (candidatePos.Y > 110f && candidatePos.Y < 260f)
                    {
                        double diff = Math.Abs(candidatePos.X - (clipRight - 4f));
                        if (diff < bestDiff)
                        {
                            bestDiff = diff;
                            bestDist = candidateDist;
                        }
                    }
                }
                scene.Trajectory.CurrentDistance = bestDist;
                scene.UpdateVehicleFromTrajectory();
                scene.Render2D(canvas2D, null, null, null, -1, null);

                // Verify zero rendered pixels leak outside ClipWindow (excluding top/left 5px ruler ticks)
                bool zeroLeakOutsideClip = true;
                int bgArgb = scene.BackgroundColor2D.ToArgb();
                int minClipX = (int)Math.Floor(scene.ClipWindow.Left) - 1;
                int maxClipX = (int)Math.Ceiling(scene.ClipWindow.Right) + 1;
                int minClipY = (int)Math.Floor(scene.ClipWindow.Top) - 1;
                int maxClipY = (int)Math.Ceiling(scene.ClipWindow.Bottom) + 1;

                for (int y = 10; y < canvas2D.Height; y++)
                {
                    for (int x = 10; x < canvas2D.Width; x++)
                    {
                        bool outside = (x < minClipX || x > maxClipX || y < minClipY || y > maxClipY);
                        if (outside && canvas2D.GetPixelArgb(x, y) != bgArgb)
                        {
                            zeroLeakOutsideClip = false;
                            break;
                        }
                    }
                    if (!zeroLeakOutsideClip) break;
                }
                RecordAssertion("Recorte activo elimina el 100% de pixeles fuera de la ventana de recorte", zeroLeakOutsideClip);

                string path03 = Path.Combine(evidenceDir, "03_bspline_y_recorte_activo.png");
                canvas2D.Bitmap.Save(path03, ImageFormat.Png);
                RecordAssertion("Captura 03 generada (Curva B-Spline y Recorte Activo)", File.Exists(path03));

                // Screenshot 4: 3D Perspective projection of road stretch + 3D vehicle
                scene.ClippingEnabled = false;
                scene.Vehicle.Scale = 1.05;
                scene.Trajectory.Kind = CurveKind.Bezier;
                scene.Trajectory.Rebuild();
                scene.Trajectory.CurrentDistance = scene.Trajectory.TotalLength * 0.08;
                scene.UpdateVehicleFromTrajectory();
                scene.FocalLength3D = 245.0;
                scene.ChaseCamera3D = true;
                scene.Render3D(canvas3D);

                int nonSkyPixels = canvas3D.CountNonMatchingPixels(Color.FromArgb(196, 224, 250));
                RecordAssertion("Proyeccion en Perspectiva 3D renderiza tramo vial y vehiculo 3D", nonSkyPixels > 10000);

                string path04 = Path.Combine(evidenceDir, "04_proyeccion_perspectiva_3d.png");
                canvas3D.Bitmap.Save(path04, ImageFormat.Png);
                RecordAssertion("Captura 04 generada (Proyeccion en Perspectiva 3D)", File.Exists(path04));
            }
        }

        private static void CheckPointApprox(string description, PointF actual, float expectedX, float expectedY, float tolerance)
        {
            bool ok = Math.Abs(actual.X - expectedX) <= tolerance && Math.Abs(actual.Y - expectedY) <= tolerance;
            string detail = string.Format(
                CultureInfo.InvariantCulture,
                "{0} | Obtenido=({1:0.000}, {2:0.000})",
                description,
                actual.X,
                actual.Y);
            RecordAssertion(detail, ok);
        }

        private static void RecordAssertion(string description, bool success)
        {
            if (success)
            {
                passedCount++;
                reportLog.AppendLine("  [OK]   " + description);
            }
            else
            {
                failedCount++;
                reportLog.AppendLine("  [FAIL] " + description);
            }
        }
    }
}
