using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using TrabajoGrupal_SilumadorGráfico.Algorithms;
using TrabajoGrupal_SilumadorGráfico.Models;

namespace TrabajoGrupal_SilumadorGráfico
{
    public partial class Form1 : Form
    {
        private enum EditorTool
        {
            LineBresenham,
            LineDDA,
            CircleMidpoint,
            EllipseMidpoint,
            Polygon,
            FloodFill,
            AddControlPoint,
            MoveControlPoint,
            DefineClipWindow
        }

        private readonly SimulationScene scene;
        private readonly PixelCanvas canvas2D;
        private readonly PixelCanvas canvas3D;
        private readonly Stopwatch frameStopwatch;

        private EditorTool currentTool;
        private bool isSimulationRunning;
        private long lastTickMilliseconds;

        // Interactive mouse editing state
        private bool isDraggingShape;
        private PointF dragStartPoint;
        private CircuitShape previewShape;
        private readonly List<PointF> inProgressPolygon;
        private PointF currentMousePosition;
        private int draggedControlPointIndex;
        private RectangleF? previewClipRect;

        public Form1()
        {
            InitializeComponent();

            scene = new SimulationScene();
            canvas2D = new PixelCanvas(pbCanvas2D.Width, pbCanvas2D.Height);
            canvas3D = new PixelCanvas(pbPerspective3D.Width, pbPerspective3D.Height);
            frameStopwatch = new Stopwatch();

            inProgressPolygon = new List<PointF>();
            currentMousePosition = new PointF(0f, 0f);
            draggedControlPointIndex = -1;
            previewClipRect = null;

            pbCanvas2D.Image = canvas2D.Bitmap;
            pbPerspective3D.Image = canvas3D.Bitmap;

            cmbShapeColor.SelectedIndex = 0;
            cmbCurveType.SelectedIndex = 0;

            scene.LoadDefaultDemoScene();
            SetActiveTool(EditorTool.MoveControlPoint);
            RedrawAll();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            simulationTimer.Stop();
            pbCanvas2D.Image = null;
            pbPerspective3D.Image = null;
            canvas2D.Dispose();
            canvas3D.Dispose();
            base.OnFormClosed(e);
        }

        private void OnToolRadioClicked(object sender, EventArgs e)
        {
            if (sender == rbLineBresenham) SetActiveTool(EditorTool.LineBresenham);
            else if (sender == rbLineDDA) SetActiveTool(EditorTool.LineDDA);
            else if (sender == rbCircle) SetActiveTool(EditorTool.CircleMidpoint);
            else if (sender == rbEllipse) SetActiveTool(EditorTool.EllipseMidpoint);
            else if (sender == rbPolygon) SetActiveTool(EditorTool.Polygon);
            else if (sender == rbFloodFill) SetActiveTool(EditorTool.FloodFill);
            else if (sender == rbAddControlPoint) SetActiveTool(EditorTool.AddControlPoint);
            else if (sender == rbMoveControlPoint) SetActiveTool(EditorTool.MoveControlPoint);
            else if (sender == rbDefineClipRect) SetActiveTool(EditorTool.DefineClipWindow);
        }

        private void SetActiveTool(EditorTool tool)
        {
            currentTool = tool;
            isDraggingShape = false;
            previewShape = null;
            previewClipRect = null;
            draggedControlPointIndex = -1;

            if (tool != EditorTool.Polygon)
            {
                inProgressPolygon.Clear();
            }

            rbLineBresenham.Checked = (tool == EditorTool.LineBresenham);
            rbLineDDA.Checked = (tool == EditorTool.LineDDA);
            rbCircle.Checked = (tool == EditorTool.CircleMidpoint);
            rbEllipse.Checked = (tool == EditorTool.EllipseMidpoint);
            rbPolygon.Checked = (tool == EditorTool.Polygon);
            rbFloodFill.Checked = (tool == EditorTool.FloodFill);
            rbAddControlPoint.Checked = (tool == EditorTool.AddControlPoint);
            rbMoveControlPoint.Checked = (tool == EditorTool.MoveControlPoint);
            rbDefineClipRect.Checked = (tool == EditorTool.DefineClipWindow);

            scene.ShowClipFrameOutline = (tool == EditorTool.DefineClipWindow);
            UpdateHelpStatusLabel();
            RedrawAll();
        }

        private void GetSelectedPaletteColors(out Color strokeColor, out Color fillColor)
        {
            switch (cmbShapeColor.SelectedIndex)
            {
                case 1: // Green
                    strokeColor = Color.FromArgb(50, 120, 62);
                    fillColor = Color.FromArgb(196, 230, 194);
                    break;
                case 2: // Red
                    strokeColor = Color.FromArgb(165, 35, 35);
                    fillColor = Color.FromArgb(246, 192, 192);
                    break;
                case 3: // Amber
                    strokeColor = Color.FromArgb(145, 96, 35);
                    fillColor = Color.FromArgb(245, 224, 182);
                    break;
                case 4: // Water Blue
                    strokeColor = Color.FromArgb(35, 110, 180);
                    fillColor = Color.FromArgb(168, 220, 248);
                    break;
                case 5: // Asphalt Gray
                    strokeColor = Color.FromArgb(52, 58, 68);
                    fillColor = Color.FromArgb(185, 192, 202);
                    break;
                default: // Steel Blue
                    strokeColor = Color.FromArgb(52, 78, 126);
                    fillColor = Color.FromArgb(208, 222, 242);
                    break;
            }
        }

        private void pbCanvas2D_MouseDown(object sender, MouseEventArgs e)
        {
            PointF clickPt = new PointF(e.X, e.Y);
            currentMousePosition = clickPt;

            if (currentTool == EditorTool.Polygon)
            {
                if (e.Button == MouseButtons.Left)
                {
                    inProgressPolygon.Add(clickPt);
                    RedrawAll();
                }
                else if (e.Button == MouseButtons.Right)
                {
                    CommitCurrentPolygon();
                }
                return;
            }

            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            switch (currentTool)
            {
                case EditorTool.LineBresenham:
                case EditorTool.LineDDA:
                case EditorTool.CircleMidpoint:
                case EditorTool.EllipseMidpoint:
                    isDraggingShape = true;
                    dragStartPoint = clickPt;
                    previewShape = BuildDragShape(dragStartPoint, clickPt);
                    RedrawAll();
                    break;

                case EditorTool.FloodFill:
                {
                    Color stroke;
                    Color fill;
                    GetSelectedPaletteColors(out stroke, out fill);
                    scene.CircuitShapes.Add(CircuitShape.CreateFloodFill(clickPt, fill));
                    RedrawAll();
                    break;
                }

                case EditorTool.AddControlPoint:
                    scene.Trajectory.ControlPoints.Add(clickPt);
                    scene.Trajectory.Rebuild();
                    scene.UpdateVehicleFromTrajectory();
                    RedrawAll();
                    break;

                case EditorTool.MoveControlPoint:
                    draggedControlPointIndex = scene.Trajectory.FindNearestControlPoint(clickPt, 14f);
                    RedrawAll();
                    break;

                case EditorTool.DefineClipWindow:
                    isDraggingShape = true;
                    dragStartPoint = clickPt;
                    previewClipRect = MakeNormalizedRect(dragStartPoint, clickPt);
                    RedrawAll();
                    break;
            }
        }

        private void pbCanvas2D_MouseMove(object sender, MouseEventArgs e)
        {
            PointF movePt = new PointF(
                Math.Max(0, Math.Min(canvas2D.Width - 1, e.X)),
                Math.Max(0, Math.Min(canvas2D.Height - 1, e.Y)));
            currentMousePosition = movePt;

            if (currentTool == EditorTool.Polygon && inProgressPolygon.Count > 0)
            {
                UpdateHelpStatusLabel();
                Redraw2DOnly();
                return;
            }

            if (isDraggingShape)
            {
                if (currentTool == EditorTool.DefineClipWindow)
                {
                    previewClipRect = MakeNormalizedRect(dragStartPoint, movePt);
                }
                else
                {
                    previewShape = BuildDragShape(dragStartPoint, movePt);
                }
                UpdateHelpStatusLabel();
                Redraw2DOnly();
                return;
            }

            if (currentTool == EditorTool.MoveControlPoint && draggedControlPointIndex >= 0)
            {
                if (draggedControlPointIndex < scene.Trajectory.ControlPoints.Count)
                {
                    scene.Trajectory.ControlPoints[draggedControlPointIndex] = movePt;
                    scene.Trajectory.Rebuild();
                    scene.UpdateVehicleFromTrajectory();
                    UpdateHelpStatusLabel();
                    RedrawAll();
                    return;
                }
            }

            UpdateHelpStatusLabel();
        }

        private void pbCanvas2D_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            PointF endPt = new PointF(
                Math.Max(0, Math.Min(canvas2D.Width - 1, e.X)),
                Math.Max(0, Math.Min(canvas2D.Height - 1, e.Y)));

            if (isDraggingShape)
            {
                isDraggingShape = false;

                if (currentTool == EditorTool.DefineClipWindow)
                {
                    RectangleF candidate = MakeNormalizedRect(dragStartPoint, endPt);
                    if (candidate.Width >= 12f && candidate.Height >= 12f)
                    {
                        scene.ClipWindow = candidate;
                    }
                    previewClipRect = null;
                }
                else
                {
                    CircuitShape finalShape = BuildDragShape(dragStartPoint, endPt);
                    if (finalShape != null && Distance(dragStartPoint, endPt) >= 2.0)
                    {
                        scene.CircuitShapes.Add(finalShape);
                    }
                    previewShape = null;
                }

                RedrawAll();
            }

            if (draggedControlPointIndex >= 0)
            {
                draggedControlPointIndex = -1;
                Redraw2DOnly();
            }
        }

        private CircuitShape BuildDragShape(PointF start, PointF current)
        {
            Color stroke;
            Color fill;
            GetSelectedPaletteColors(out stroke, out fill);

            switch (currentTool)
            {
                case EditorTool.LineBresenham:
                    return CircuitShape.CreateLine(start, current, stroke, false);

                case EditorTool.LineDDA:
                    return CircuitShape.CreateLine(start, current, stroke, true);

                case EditorTool.CircleMidpoint:
                {
                    float r = (float)Distance(start, current);
                    return CircuitShape.CreateCircle(start, r, stroke);
                }

                case EditorTool.EllipseMidpoint:
                {
                    float rx = Math.Abs(current.X - start.X);
                    float ry = Math.Abs(current.Y - start.Y);
                    return CircuitShape.CreateEllipse(start, rx, ry, stroke);
                }

                default:
                    return null;
            }
        }

        private void CommitCurrentPolygon()
        {
            if (inProgressPolygon.Count >= 3)
            {
                Color stroke;
                Color fill;
                GetSelectedPaletteColors(out stroke, out fill);
                CircuitShape poly = CircuitShape.CreatePolygon(
                    inProgressPolygon,
                    stroke,
                    fill,
                    chkFillPolygon.Checked);
                scene.CircuitShapes.Add(poly);
            }
            inProgressPolygon.Clear();
            RedrawAll();
        }

        private void btnClosePolygon_Click(object sender, EventArgs e)
        {
            CommitCurrentPolygon();
        }

        private void btnClearCircuit_Click(object sender, EventArgs e)
        {
            inProgressPolygon.Clear();
            previewShape = null;
            scene.CircuitShapes.Clear();
            RedrawAll();
        }

        private void btnLoadDemo_Click(object sender, EventArgs e)
        {
            PauseSimulation();
            inProgressPolygon.Clear();
            previewShape = null;
            scene.LoadDefaultDemoScene();
            cmbCurveType.SelectedIndex = 0;
            RedrawAll();
        }

        private void cmbCurveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (scene == null) return;

            switch (cmbCurveType.SelectedIndex)
            {
                case 0:
                    scene.Trajectory.Kind = CurveKind.Bezier;
                    break;
                case 1:
                    scene.Trajectory.Kind = CurveKind.BSpline;
                    break;
                case 2:
                    scene.Trajectory.Kind = CurveKind.StraightPolyline;
                    break;
            }

            scene.Trajectory.Rebuild();
            scene.UpdateVehicleFromTrajectory();
            RedrawAll();
        }

        private void chkShowControlPoints_CheckedChanged(object sender, EventArgs e)
        {
            if (scene == null) return;
            scene.ShowControlPoints = chkShowControlPoints.Checked;
            Redraw2DOnly();
        }

        private void btnClearTrajectory_Click(object sender, EventArgs e)
        {
            PauseSimulation();
            draggedControlPointIndex = -1;
            scene.Trajectory.Clear();
            SetActiveTool(EditorTool.AddControlPoint);
            RedrawAll();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (scene.Trajectory.SampledPoints.Count < 2)
            {
                MessageBox.Show(
                    "Agregue al menos 2 puntos de control en la trayectoria antes de iniciar la simulación.",
                    "Trayectoria insuficiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (!chkLoop.Checked && scene.Trajectory.CurrentDistance >= scene.Trajectory.TotalLength - 0.5)
            {
                scene.Trajectory.ResetProgress();
                scene.UpdateVehicleFromTrajectory();
            }

            isSimulationRunning = true;
            frameStopwatch.Restart();
            lastTickMilliseconds = 0;
            simulationTimer.Start();
            UpdateHelpStatusLabel();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            PauseSimulation();
            UpdateHelpStatusLabel();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            PauseSimulation();
            scene.Trajectory.ResetProgress();
            scene.UpdateVehicleFromTrajectory();
            RedrawAll();
        }

        private void PauseSimulation()
        {
            isSimulationRunning = false;
            simulationTimer.Stop();
            frameStopwatch.Stop();
        }

        private void simulationTimer_Tick(object sender, EventArgs e)
        {
            if (!isSimulationRunning)
            {
                return;
            }

            long nowMs = frameStopwatch.ElapsedMilliseconds;
            double dt = (nowMs - lastTickMilliseconds) / 1000.0;
            lastTickMilliseconds = nowMs;

            if (dt <= 0.0) dt = 0.016;
            if (dt > 0.10) dt = 0.10;

            bool keepRunning = scene.Trajectory.Advance(dt, scene.SpeedPixelsPerSecond, scene.LoopSimulation);
            scene.UpdateVehicleFromTrajectory();
            RedrawAll();

            if (!keepRunning)
            {
                PauseSimulation();
                UpdateHelpStatusLabel();
            }
        }

        private void trkSpeed_Scroll(object sender, EventArgs e)
        {
            scene.SpeedPixelsPerSecond = trkSpeed.Value;
            lblSpeed.Text = string.Format(CultureInfo.InvariantCulture, "Velocidad: {0} px/s", trkSpeed.Value);
            UpdateMathPanel();
        }

        private void trkScale_Scroll(object sender, EventArgs e)
        {
            double scale = trkScale.Value / 100.0;
            scene.Vehicle.Scale = scale;
            lblScale.Text = string.Format(CultureInfo.InvariantCulture, "Escala Vehículo: {0:0.00}x", scale);
            RedrawAll();
        }

        private void chkLoop_CheckedChanged(object sender, EventArgs e)
        {
            scene.LoopSimulation = chkLoop.Checked;
        }

        private void chkEnableClipping_CheckedChanged(object sender, EventArgs e)
        {
            scene.ClippingEnabled = chkEnableClipping.Checked;
            Redraw2DOnly();
            UpdateMathPanel();
        }

        private void trkFocal_Scroll(object sender, EventArgs e)
        {
            scene.FocalLength3D = trkFocal.Value;
            lblFocal.Text = string.Format(CultureInfo.InvariantCulture, "Distancia Focal (d): {0}", trkFocal.Value);
            scene.Render3D(canvas3D);
            pbPerspective3D.Invalidate();
            UpdateMathPanel();
        }

        private void chkChaseCamera_CheckedChanged(object sender, EventArgs e)
        {
            scene.ChaseCamera3D = chkChaseCamera.Checked;
            scene.Render3D(canvas3D);
            pbPerspective3D.Invalidate();
            UpdateMathPanel();
        }

        private void Redraw2DOnly()
        {
            scene.Render2D(
                canvas2D,
                previewShape,
                inProgressPolygon,
                currentMousePosition,
                draggedControlPointIndex,
                previewClipRect);
            pbCanvas2D.Invalidate();
        }

        private void RedrawAll()
        {
            scene.Render2D(
                canvas2D,
                previewShape,
                inProgressPolygon,
                currentMousePosition,
                draggedControlPointIndex,
                previewClipRect);
            pbCanvas2D.Invalidate();

            scene.Render3D(canvas3D);
            pbPerspective3D.Invalidate();

            UpdateMathPanel();
            UpdateHelpStatusLabel();
        }

        private void UpdateHelpStatusLabel()
        {
            string toolInstruction;
            switch (currentTool)
            {
                case EditorTool.LineBresenham:
                    toolInstruction = "Línea (Bresenham): presione clic izquierdo y arrastre para trazar un segmento recto.";
                    break;
                case EditorTool.LineDDA:
                    toolInstruction = "Línea (DDA): presione clic izquierdo y arrastre para discretizar un segmento mediante incremento diferencial.";
                    break;
                case EditorTool.CircleMidpoint:
                    toolInstruction = "Círculo (Punto Medio): arrastre desde el centro hacia afuera para definir el radio r.";
                    break;
                case EditorTool.EllipseMidpoint:
                    toolInstruction = "Elipse (Punto Medio): arrastre desde el centro para definir los semiejes rx y ry.";
                    break;
                case EditorTool.Polygon:
                    toolInstruction = string.Format(
                        CultureInfo.InvariantCulture,
                        "Polígono: clic izquierdo agrega vértices ({0} actuales), clic derecho o botón 'Cerrar Polígono' finaliza.",
                        inProgressPolygon.Count);
                    break;
                case EditorTool.FloodFill:
                    toolInstruction = "Relleno (Flood Fill 4-vecinos): haga clic dentro de cualquier región cerrada para rellenarla.";
                    break;
                case EditorTool.AddControlPoint:
                    toolInstruction = "Agregar Puntos de Control: haga clic izquierdo sobre el lienzo para extender la curva paramétrica.";
                    break;
                case EditorTool.MoveControlPoint:
                    toolInstruction = "Mover Puntos de Control: arrastre cualquier nodo naranja/amarillo para deformar la trayectoria en tiempo real.";
                    break;
                case EditorTool.DefineClipWindow:
                    toolInstruction = "Ventana de Recorte: arrastre sobre el lienzo para redefinir el rectángulo [xmin, ymin, xmax, ymax].";
                    break;
                default:
                    toolInstruction = "Seleccione una herramienta.";
                    break;
            }

            string stateText = isSimulationRunning ? "EN EJECUCIÓN" : "PAUSADO / EDICIÓN";
            lblHelpStatus.Text = string.Format(
                CultureInfo.InvariantCulture,
                "Herramienta: {0}\r\nCursor: ({1:0}, {2:0}) px   |   Estado Simulación: {3}   |   Figuras Circuito: {4}",
                toolInstruction,
                currentMousePosition.X,
                currentMousePosition.Y,
                stateText,
                scene.CircuitShapes.Count);
        }

        private void UpdateMathPanel()
        {
            Matrix3x3 m = scene.Vehicle.GetTransformMatrix();
            double angleDeg = scene.Vehicle.AngleRadians * 180.0 / Math.PI;
            string curveName = (scene.Trajectory.Kind == CurveKind.Bezier)
                ? "Bézier (De Casteljau)"
                : (scene.Trajectory.Kind == CurveKind.BSpline ? "B-Spline Cúbica" : "Polilínea Recta");

            RectangleF clip = scene.ClipWindow;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("VEHÍCULO (P' = M * P):");
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Posición (tx,ty): ({0:0.0}, {1:0.0})\r\n", scene.Vehicle.Position.X, scene.Vehicle.Position.Y);
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Ángulo (theta)  : {0:0.0}° ({1:0.00} rad)\r\n", angleDeg, scene.Vehicle.AngleRadians);
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Escala (sx,sy)  : {0:0.00}x\r\n", scene.Vehicle.Scale);
            sb.AppendLine();
            sb.AppendLine("MATRIZ HOMOGÉNEA M = T * R * S:");
            sb.AppendLine(m.FormatMatrix());
            sb.AppendLine();
            sb.AppendLine("TRAYECTORIA PARAMÉTRICA:");
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Tipo   : {0}\r\n", curveName);
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Puntos : {0} control / {1} muestras\r\n", scene.Trajectory.ControlPoints.Count, scene.Trajectory.SampledPoints.Count);
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Avance : {0:0.0} / {1:0.0} px\r\n", scene.Trajectory.CurrentDistance, scene.Trajectory.TotalLength);
            sb.AppendLine();
            sb.AppendLine("RECORTE Y PROYECCIÓN 3D:");
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Recorte: {0}\r\n", scene.ClippingEnabled ? "ACTIVO" : "INACTIVO");
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Ventana: [{0:0},{1:0}] a [{2:0},{3:0}]\r\n", clip.Left, clip.Top, clip.Right, clip.Bottom);
            sb.AppendFormat(CultureInfo.InvariantCulture, "  Focal d: {0:0} px ({1})", scene.FocalLength3D, scene.ChaseCamera3D ? "Persecución" : "Fija");

            lblMathInfo.Text = sb.ToString();
        }

        private static double Distance(PointF a, PointF b)
        {
            double dx = b.X - a.X;
            double dy = b.Y - a.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private static RectangleF MakeNormalizedRect(PointF a, PointF b)
        {
            float left = Math.Min(a.X, b.X);
            float top = Math.Min(a.Y, b.Y);
            float width = Math.Abs(b.X - a.X);
            float height = Math.Abs(b.Y - a.Y);
            return new RectangleF(left, top, width, height);
        }
    }
}
