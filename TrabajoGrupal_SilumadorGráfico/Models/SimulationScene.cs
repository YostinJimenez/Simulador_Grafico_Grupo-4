using System;
using System.Collections.Generic;
using System.Drawing;
using TrabajoGrupal_SilumadorGráfico.Algorithms;

namespace TrabajoGrupal_SilumadorGráfico.Models
{
    /// <summary>
    /// Coordinates the 2D circuit shapes, parametric trajectory, vehicle state, clipping window, and 2D/3D rendering.
    /// </summary>
    public class SimulationScene
    {
        public List<CircuitShape> CircuitShapes { get; private set; }
        public TrajectoryController Trajectory { get; private set; }
        public Vehicle Vehicle { get; private set; }

        public RectangleF ClipWindow { get; set; }
        public bool ClippingEnabled { get; set; }
        public bool ShowClipFrameOutline { get; set; }
        public bool ShowControlPoints { get; set; }

        public double SpeedPixelsPerSecond { get; set; }
        public bool LoopSimulation { get; set; }
        public double FocalLength3D { get; set; }
        public bool ChaseCamera3D { get; set; }

        public Color BackgroundColor2D { get; set; }

        public SimulationScene()
        {
            CircuitShapes = new List<CircuitShape>();
            Trajectory = new TrajectoryController();
            Vehicle = new Vehicle();

            ClipWindow = new RectangleF(115f, 95f, 390f, 405f);
            ClippingEnabled = false;
            ShowControlPoints = true;

            SpeedPixelsPerSecond = 110.0;
            LoopSimulation = true;
            FocalLength3D = 240.0;
            ChaseCamera3D = true;

            BackgroundColor2D = Color.FromArgb(246, 248, 250);
        }

        public void LoadDefaultDemoScene()
        {
            CircuitShapes.Clear();
            Trajectory.Clear();

            // 1. Outer stadium circuit boundary (Bresenham lines)
            Color borderColor = Color.FromArgb(52, 60, 72);
            PointF[] outerCorners = new PointF[]
            {
                new PointF(95f, 36f),
                new PointF(525f, 36f),
                new PointF(584f, 95f),
                new PointF(584f, 505f),
                new PointF(525f, 564f),
                new PointF(95f, 564f),
                new PointF(36f, 505f),
                new PointF(36f, 95f)
            };

            for (int i = 0; i < outerCorners.Length; i++)
            {
                PointF a = outerCorners[i];
                PointF b = outerCorners[(i + 1) % outerCorners.Length];
                CircuitShapes.Add(CircuitShape.CreateLine(a, b, borderColor, false));
            }

            // 2. Start / Finish line across top straightaway (DDA line)
            CircuitShapes.Add(CircuitShape.CreateLine(
                new PointF(260f, 88f),
                new PointF(260f, 175f),
                Color.FromArgb(25, 145, 110),
                true));

            // 3. Central park island (Polygon with Scanline fill + Bresenham outline)
            List<PointF> centralIsland = new List<PointF>
            {
                new PointF(230f, 228f),
                new PointF(390f, 228f),
                new PointF(414f, 258f),
                new PointF(414f, 342f),
                new PointF(390f, 372f),
                new PointF(230f, 372f),
                new PointF(206f, 342f),
                new PointF(206f, 258f)
            };
            CircuitShapes.Add(CircuitShape.CreatePolygon(
                centralIsland,
                Color.FromArgb(60, 122, 68),
                Color.FromArgb(198, 228, 196),
                true));

            // 4. Central lagoon (Midpoint Ellipse + 4-neighbor Flood Fill seed)
            CircuitShapes.Add(CircuitShape.CreateEllipse(
                new PointF(310f, 300f),
                56f,
                28f,
                Color.FromArgb(38, 110, 180)));

            CircuitShapes.Add(CircuitShape.CreateFloodFill(
                new PointF(310f, 300f),
                Color.FromArgb(166, 218, 248)));

            // 5. Communication station (Polygon + Midpoint Circle antenna)
            List<PointF> commStation = new List<PointF>
            {
                new PointF(64f, 78f),
                new PointF(132f, 78f),
                new PointF(140f, 114f),
                new PointF(64f, 114f)
            };
            CircuitShapes.Add(CircuitShape.CreatePolygon(
                commStation,
                Color.FromArgb(55, 78, 122),
                Color.FromArgb(210, 222, 242),
                true));

            CircuitShapes.Add(CircuitShape.CreateCircle(
                new PointF(98f, 96f),
                11f,
                Color.FromArgb(45, 70, 130)));

            // 6. Operations facility (Polygon + Midpoint Circle tower)
            List<PointF> facility = new List<PointF>
            {
                new PointF(476f, 482f),
                new PointF(552f, 482f),
                new PointF(552f, 526f),
                new PointF(476f, 526f)
            };
            CircuitShapes.Add(CircuitShape.CreatePolygon(
                facility,
                Color.FromArgb(140, 96, 42),
                Color.FromArgb(244, 222, 184),
                true));

            CircuitShapes.Add(CircuitShape.CreateCircle(
                new PointF(514f, 504f),
                13f,
                Color.FromArgb(140, 80, 35)));

            // 7. Decorative control beacon circle at top-right corner
            CircuitShapes.Add(CircuitShape.CreateCircle(
                new PointF(516f, 92f),
                18f,
                Color.FromArgb(185, 72, 55)));

            // 8. Default parametric trajectory around the circuit
            Trajectory.Kind = CurveKind.Bezier;
            Trajectory.ControlPoints.Add(new PointF(260f, 130f));
            Trajectory.ControlPoints.Add(new PointF(492f, 98f));
            Trajectory.ControlPoints.Add(new PointF(548f, 220f));
            Trajectory.ControlPoints.Add(new PointF(548f, 388f));
            Trajectory.ControlPoints.Add(new PointF(485f, 508f));
            Trajectory.ControlPoints.Add(new PointF(310f, 520f));
            Trajectory.ControlPoints.Add(new PointF(118f, 498f));
            Trajectory.ControlPoints.Add(new PointF(82f, 300f));
            Trajectory.ControlPoints.Add(new PointF(125f, 134f));
            Trajectory.ControlPoints.Add(new PointF(260f, 130f));
            Trajectory.Rebuild();
            Trajectory.ResetProgress();

            ClipWindow = new RectangleF(115f, 95f, 390f, 405f);
            UpdateVehicleFromTrajectory();
        }

        public void UpdateVehicleFromTrajectory()
        {
            if (Trajectory.SampledPoints.Count >= 1)
            {
                PointF pos;
                double angle;
                Trajectory.GetPoseAtDistance(Trajectory.CurrentDistance, out pos, out angle);
                Vehicle.Position = pos;
                Vehicle.AngleRadians = angle;
            }
        }

        public void Render2D(
            PixelCanvas canvas,
            CircuitShape previewShape,
            List<PointF> inProgressPolygon,
            PointF? currentMousePos,
            int selectedControlIndex,
            RectangleF? previewClipWindow)
        {
            canvas.Clear(BackgroundColor2D);

            // Subtle ruler ticks along top and left borders (does not interfere with interior flood fill)
            Color tickColor = Color.FromArgb(185, 195, 208);
            for (int x = 50; x < canvas.Width; x += 50)
            {
                RasterAlgorithms.DrawLineBresenham(canvas, x, 0, x, 5, tickColor);
            }
            for (int y = 50; y < canvas.Height; y += 50)
            {
                RasterAlgorithms.DrawLineBresenham(canvas, 0, y, 5, y, tickColor);
            }

            RectangleF activeClip = previewClipWindow.HasValue ? previewClipWindow.Value : ClipWindow;

            // Render committed circuit primitives & fills
            for (int i = 0; i < CircuitShapes.Count; i++)
            {
                CircuitShapes[i].Render(canvas, ClippingEnabled, activeClip);
            }

            // Render interactive shape drag preview
            if (previewShape != null)
            {
                previewShape.Render(canvas, ClippingEnabled, activeClip);
            }

            // Render in-progress polygon vertices and rubber-band edge
            if (inProgressPolygon != null && inProgressPolygon.Count > 0)
            {
                Color polyPreviewColor = Color.FromArgb(200, 95, 30);
                for (int i = 0; i < inProgressPolygon.Count - 1; i++)
                {
                    RasterAlgorithms.DrawLineBresenham(
                        canvas,
                        (int)Math.Round(inProgressPolygon[i].X),
                        (int)Math.Round(inProgressPolygon[i].Y),
                        (int)Math.Round(inProgressPolygon[i + 1].X),
                        (int)Math.Round(inProgressPolygon[i + 1].Y),
                        polyPreviewColor);
                }

                if (currentMousePos.HasValue)
                {
                    PointF last = inProgressPolygon[inProgressPolygon.Count - 1];
                    RasterAlgorithms.DrawDashedLineBresenham(
                        canvas,
                        (int)Math.Round(last.X),
                        (int)Math.Round(last.Y),
                        (int)Math.Round(currentMousePos.Value.X),
                        (int)Math.Round(currentMousePos.Value.Y),
                        polyPreviewColor,
                        4);
                }

                for (int i = 0; i < inProgressPolygon.Count; i++)
                {
                    RasterAlgorithms.DrawPointHandle(
                        canvas,
                        (int)Math.Round(inProgressPolygon[i].X),
                        (int)Math.Round(inProgressPolygon[i].Y),
                        3,
                        Color.FromArgb(255, 195, 70),
                        Color.FromArgb(80, 40, 10));
                }
            }

            // Render parametric trajectory and control polygon
            Trajectory.Render(canvas, ShowControlPoints, selectedControlIndex, ClippingEnabled, activeClip);

            // Render vehicle transformed by 3x3 homogeneous matrix
            if (Trajectory.SampledPoints.Count > 0 || CircuitShapes.Count > 0)
            {
                Vehicle.Render(canvas, ClippingEnabled, activeClip);
            }

            // Render clipping window rectangle frame when enabled or while defining it
            if (ClippingEnabled || ShowClipFrameOutline || previewClipWindow.HasValue)
            {
                Color clipBorderColor = ClippingEnabled
                    ? Color.FromArgb(215, 35, 95)
                    : Color.FromArgb(120, 90, 190);
                RasterAlgorithms.DrawDashedRectangle(canvas, activeClip, clipBorderColor, 6);
            }

            canvas.Commit();
        }

        public void Render3D(PixelCanvas canvas3D)
        {
            PerspectiveProjector.RenderStretch3D(
                canvas3D,
                Trajectory,
                Vehicle,
                FocalLength3D,
                ChaseCamera3D);
            canvas3D.Commit();
        }
    }
}
