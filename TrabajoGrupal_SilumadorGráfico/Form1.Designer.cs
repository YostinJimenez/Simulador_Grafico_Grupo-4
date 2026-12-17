namespace TrabajoGrupal_SilumadorGráfico
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpCircuit;
        private System.Windows.Forms.RadioButton rbLineBresenham;
        private System.Windows.Forms.RadioButton rbLineDDA;
        private System.Windows.Forms.RadioButton rbCircle;
        private System.Windows.Forms.RadioButton rbEllipse;
        private System.Windows.Forms.RadioButton rbPolygon;
        private System.Windows.Forms.RadioButton rbFloodFill;
        private System.Windows.Forms.CheckBox chkFillPolygon;
        private System.Windows.Forms.Label lblColorTitle;
        private System.Windows.Forms.ComboBox cmbShapeColor;
        private System.Windows.Forms.Button btnClosePolygon;
        private System.Windows.Forms.Button btnClearCircuit;
        private System.Windows.Forms.Button btnLoadDemo;

        private System.Windows.Forms.GroupBox grpTrajectory;
        private System.Windows.Forms.RadioButton rbAddControlPoint;
        private System.Windows.Forms.RadioButton rbMoveControlPoint;
        private System.Windows.Forms.Label lblCurveType;
        private System.Windows.Forms.ComboBox cmbCurveType;
        private System.Windows.Forms.CheckBox chkShowControlPoints;
        private System.Windows.Forms.Button btnClearTrajectory;

        private System.Windows.Forms.GroupBox grpSimulation;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.TrackBar trkSpeed;
        private System.Windows.Forms.Label lblScale;
        private System.Windows.Forms.TrackBar trkScale;
        private System.Windows.Forms.CheckBox chkLoop;

        private System.Windows.Forms.GroupBox grpClipping;
        private System.Windows.Forms.RadioButton rbDefineClipRect;
        private System.Windows.Forms.CheckBox chkEnableClipping;

        private System.Windows.Forms.GroupBox grpPerspective;
        private System.Windows.Forms.Label lblFocal;
        private System.Windows.Forms.TrackBar trkFocal;
        private System.Windows.Forms.CheckBox chkChaseCamera;

        private System.Windows.Forms.GroupBox grpCanvas2D;
        private System.Windows.Forms.PictureBox pbCanvas2D;
        private System.Windows.Forms.Label lblHelpStatus;

        private System.Windows.Forms.GroupBox grpView3D;
        private System.Windows.Forms.PictureBox pbPerspective3D;

        private System.Windows.Forms.GroupBox grpMathInfo;
        private System.Windows.Forms.Label lblMathInfo;

        private System.Windows.Forms.Timer simulationTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.grpCircuit = new System.Windows.Forms.GroupBox();
            this.rbLineBresenham = new System.Windows.Forms.RadioButton();
            this.rbLineDDA = new System.Windows.Forms.RadioButton();
            this.rbCircle = new System.Windows.Forms.RadioButton();
            this.rbEllipse = new System.Windows.Forms.RadioButton();
            this.rbPolygon = new System.Windows.Forms.RadioButton();
            this.rbFloodFill = new System.Windows.Forms.RadioButton();
            this.chkFillPolygon = new System.Windows.Forms.CheckBox();
            this.lblColorTitle = new System.Windows.Forms.Label();
            this.cmbShapeColor = new System.Windows.Forms.ComboBox();
            this.btnClosePolygon = new System.Windows.Forms.Button();
            this.btnClearCircuit = new System.Windows.Forms.Button();
            this.btnLoadDemo = new System.Windows.Forms.Button();

            this.grpTrajectory = new System.Windows.Forms.GroupBox();
            this.rbAddControlPoint = new System.Windows.Forms.RadioButton();
            this.rbMoveControlPoint = new System.Windows.Forms.RadioButton();
            this.lblCurveType = new System.Windows.Forms.Label();
            this.cmbCurveType = new System.Windows.Forms.ComboBox();
            this.chkShowControlPoints = new System.Windows.Forms.CheckBox();
            this.btnClearTrajectory = new System.Windows.Forms.Button();

            this.grpSimulation = new System.Windows.Forms.GroupBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.trkSpeed = new System.Windows.Forms.TrackBar();
            this.lblScale = new System.Windows.Forms.Label();
            this.trkScale = new System.Windows.Forms.TrackBar();
            this.chkLoop = new System.Windows.Forms.CheckBox();

            this.grpClipping = new System.Windows.Forms.GroupBox();
            this.rbDefineClipRect = new System.Windows.Forms.RadioButton();
            this.chkEnableClipping = new System.Windows.Forms.CheckBox();

            this.grpPerspective = new System.Windows.Forms.GroupBox();
            this.lblFocal = new System.Windows.Forms.Label();
            this.trkFocal = new System.Windows.Forms.TrackBar();
            this.chkChaseCamera = new System.Windows.Forms.CheckBox();

            this.grpCanvas2D = new System.Windows.Forms.GroupBox();
            this.pbCanvas2D = new System.Windows.Forms.PictureBox();
            this.lblHelpStatus = new System.Windows.Forms.Label();

            this.grpView3D = new System.Windows.Forms.GroupBox();
            this.pbPerspective3D = new System.Windows.Forms.PictureBox();

            this.grpMathInfo = new System.Windows.Forms.GroupBox();
            this.lblMathInfo = new System.Windows.Forms.Label();

            this.simulationTimer = new System.Windows.Forms.Timer(this.components);

            this.grpCircuit.SuspendLayout();
            this.grpTrajectory.SuspendLayout();
            this.grpSimulation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkScale)).BeginInit();
            this.grpClipping.SuspendLayout();
            this.grpPerspective.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkFocal)).BeginInit();
            this.grpCanvas2D.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas2D)).BeginInit();
            this.grpView3D.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPerspective3D)).BeginInit();
            this.grpMathInfo.SuspendLayout();
            this.SuspendLayout();

            // 
            // grpCircuit
            // 
            this.grpCircuit.Controls.Add(this.rbLineBresenham);
            this.grpCircuit.Controls.Add(this.rbLineDDA);
            this.grpCircuit.Controls.Add(this.rbCircle);
            this.grpCircuit.Controls.Add(this.rbEllipse);
            this.grpCircuit.Controls.Add(this.rbPolygon);
            this.grpCircuit.Controls.Add(this.rbFloodFill);
            this.grpCircuit.Controls.Add(this.chkFillPolygon);
            this.grpCircuit.Controls.Add(this.lblColorTitle);
            this.grpCircuit.Controls.Add(this.cmbShapeColor);
            this.grpCircuit.Controls.Add(this.btnClosePolygon);
            this.grpCircuit.Controls.Add(this.btnClearCircuit);
            this.grpCircuit.Controls.Add(this.btnLoadDemo);
            this.grpCircuit.Location = new System.Drawing.Point(10, 8);
            this.grpCircuit.Name = "grpCircuit";
            this.grpCircuit.Size = new System.Drawing.Size(258, 206);
            this.grpCircuit.TabIndex = 0;
            this.grpCircuit.TabStop = false;
            this.grpCircuit.Text = "1. Diseño del Circuito";

            // 
            // rbLineBresenham
            // 
            this.rbLineBresenham.AutoCheck = false;
            this.rbLineBresenham.AutoSize = true;
            this.rbLineBresenham.Location = new System.Drawing.Point(10, 19);
            this.rbLineBresenham.Name = "rbLineBresenham";
            this.rbLineBresenham.Size = new System.Drawing.Size(118, 17);
            this.rbLineBresenham.TabIndex = 0;
            this.rbLineBresenham.Text = "Línea (Bresenham)";
            this.rbLineBresenham.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // rbLineDDA
            // 
            this.rbLineDDA.AutoCheck = false;
            this.rbLineDDA.AutoSize = true;
            this.rbLineDDA.Location = new System.Drawing.Point(140, 19);
            this.rbLineDDA.Name = "rbLineDDA";
            this.rbLineDDA.Size = new System.Drawing.Size(86, 17);
            this.rbLineDDA.TabIndex = 1;
            this.rbLineDDA.Text = "Línea (DDA)";
            this.rbLineDDA.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // rbCircle
            // 
            this.rbCircle.AutoCheck = false;
            this.rbCircle.AutoSize = true;
            this.rbCircle.Location = new System.Drawing.Point(10, 42);
            this.rbCircle.Name = "rbCircle";
            this.rbCircle.Size = new System.Drawing.Size(112, 17);
            this.rbCircle.TabIndex = 2;
            this.rbCircle.Text = "Círculo (P. Medio)";
            this.rbCircle.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // rbEllipse
            // 
            this.rbEllipse.AutoCheck = false;
            this.rbEllipse.AutoSize = true;
            this.rbEllipse.Location = new System.Drawing.Point(140, 42);
            this.rbEllipse.Name = "rbEllipse";
            this.rbEllipse.Size = new System.Drawing.Size(107, 17);
            this.rbEllipse.TabIndex = 3;
            this.rbEllipse.Text = "Elipse (P. Medio)";
            this.rbEllipse.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // rbPolygon
            // 
            this.rbPolygon.AutoCheck = false;
            this.rbPolygon.AutoSize = true;
            this.rbPolygon.Location = new System.Drawing.Point(10, 65);
            this.rbPolygon.Name = "rbPolygon";
            this.rbPolygon.Size = new System.Drawing.Size(68, 17);
            this.rbPolygon.TabIndex = 4;
            this.rbPolygon.Text = "Polígono";
            this.rbPolygon.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // rbFloodFill
            // 
            this.rbFloodFill.AutoCheck = false;
            this.rbFloodFill.AutoSize = true;
            this.rbFloodFill.Location = new System.Drawing.Point(140, 65);
            this.rbFloodFill.Name = "rbFloodFill";
            this.rbFloodFill.Size = new System.Drawing.Size(99, 17);
            this.rbFloodFill.TabIndex = 5;
            this.rbFloodFill.Text = "Relleno (Flood)";
            this.rbFloodFill.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // chkFillPolygon
            // 
            this.chkFillPolygon.AutoSize = true;
            this.chkFillPolygon.Checked = true;
            this.chkFillPolygon.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFillPolygon.Location = new System.Drawing.Point(10, 89);
            this.chkFillPolygon.Name = "chkFillPolygon";
            this.chkFillPolygon.Size = new System.Drawing.Size(166, 17);
            this.chkFillPolygon.TabIndex = 6;
            this.chkFillPolygon.Text = "Rellenar polígono (Scanline)";

            // 
            // lblColorTitle
            // 
            this.lblColorTitle.AutoSize = true;
            this.lblColorTitle.Location = new System.Drawing.Point(10, 117);
            this.lblColorTitle.Name = "lblColorTitle";
            this.lblColorTitle.Size = new System.Drawing.Size(37, 13);
            this.lblColorTitle.TabIndex = 7;
            this.lblColorTitle.Text = "Color:";

            // 
            // cmbShapeColor
            // 
            this.cmbShapeColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShapeColor.FormattingEnabled = true;
            this.cmbShapeColor.Items.AddRange(new object[] {
                "Azul Acero",
                "Verde Parque",
                "Rojo Señal",
                "Ámbar Instalación",
                "Celeste Agua",
                "Gris Asfalto"});
            this.cmbShapeColor.Location = new System.Drawing.Point(56, 113);
            this.cmbShapeColor.Name = "cmbShapeColor";
            this.cmbShapeColor.Size = new System.Drawing.Size(190, 21);
            this.cmbShapeColor.TabIndex = 8;

            // 
            // btnClosePolygon
            // 
            this.btnClosePolygon.Location = new System.Drawing.Point(10, 142);
            this.btnClosePolygon.Name = "btnClosePolygon";
            this.btnClosePolygon.Size = new System.Drawing.Size(115, 26);
            this.btnClosePolygon.TabIndex = 9;
            this.btnClosePolygon.Text = "Cerrar Polígono";
            this.btnClosePolygon.UseVisualStyleBackColor = true;
            this.btnClosePolygon.Click += new System.EventHandler(this.btnClosePolygon_Click);

            // 
            // btnClearCircuit
            // 
            this.btnClearCircuit.Location = new System.Drawing.Point(131, 142);
            this.btnClearCircuit.Name = "btnClearCircuit";
            this.btnClearCircuit.Size = new System.Drawing.Size(115, 26);
            this.btnClearCircuit.TabIndex = 10;
            this.btnClearCircuit.Text = "Limpiar Circuito";
            this.btnClearCircuit.UseVisualStyleBackColor = true;
            this.btnClearCircuit.Click += new System.EventHandler(this.btnClearCircuit_Click);

            // 
            // btnLoadDemo
            // 
            this.btnLoadDemo.Location = new System.Drawing.Point(10, 172);
            this.btnLoadDemo.Name = "btnLoadDemo";
            this.btnLoadDemo.Size = new System.Drawing.Size(236, 26);
            this.btnLoadDemo.TabIndex = 11;
            this.btnLoadDemo.Text = "Cargar Escena Demo";
            this.btnLoadDemo.UseVisualStyleBackColor = true;
            this.btnLoadDemo.Click += new System.EventHandler(this.btnLoadDemo_Click);

            // 
            // grpTrajectory
            // 
            this.grpTrajectory.Controls.Add(this.rbAddControlPoint);
            this.grpTrajectory.Controls.Add(this.rbMoveControlPoint);
            this.grpTrajectory.Controls.Add(this.lblCurveType);
            this.grpTrajectory.Controls.Add(this.cmbCurveType);
            this.grpTrajectory.Controls.Add(this.chkShowControlPoints);
            this.grpTrajectory.Controls.Add(this.btnClearTrajectory);
            this.grpTrajectory.Location = new System.Drawing.Point(10, 218);
            this.grpTrajectory.Name = "grpTrajectory";
            this.grpTrajectory.Size = new System.Drawing.Size(258, 132);
            this.grpTrajectory.TabIndex = 1;
            this.grpTrajectory.TabStop = false;
            this.grpTrajectory.Text = "2. Diseño de Trayectoria";

            // 
            // rbAddControlPoint
            // 
            this.rbAddControlPoint.AutoCheck = false;
            this.rbAddControlPoint.AutoSize = true;
            this.rbAddControlPoint.Location = new System.Drawing.Point(10, 19);
            this.rbAddControlPoint.Name = "rbAddControlPoint";
            this.rbAddControlPoint.Size = new System.Drawing.Size(102, 17);
            this.rbAddControlPoint.TabIndex = 0;
            this.rbAddControlPoint.Text = "Agregar Puntos";
            this.rbAddControlPoint.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // rbMoveControlPoint
            // 
            this.rbMoveControlPoint.AutoCheck = false;
            this.rbMoveControlPoint.AutoSize = true;
            this.rbMoveControlPoint.Location = new System.Drawing.Point(140, 19);
            this.rbMoveControlPoint.Name = "rbMoveControlPoint";
            this.rbMoveControlPoint.Size = new System.Drawing.Size(94, 17);
            this.rbMoveControlPoint.TabIndex = 1;
            this.rbMoveControlPoint.Text = "Mover Puntos";
            this.rbMoveControlPoint.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // lblCurveType
            // 
            this.lblCurveType.AutoSize = true;
            this.lblCurveType.Location = new System.Drawing.Point(10, 46);
            this.lblCurveType.Name = "lblCurveType";
            this.lblCurveType.Size = new System.Drawing.Size(40, 13);
            this.lblCurveType.TabIndex = 2;
            this.lblCurveType.Text = "Curva:";

            // 
            // cmbCurveType
            // 
            this.cmbCurveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurveType.FormattingEnabled = true;
            this.cmbCurveType.Items.AddRange(new object[] {
                "Curva Bézier (De Casteljau)",
                "Curva B-Spline Cúbica",
                "Trayectoria Recta / Polilínea"});
            this.cmbCurveType.Location = new System.Drawing.Point(56, 42);
            this.cmbCurveType.Name = "cmbCurveType";
            this.cmbCurveType.Size = new System.Drawing.Size(190, 21);
            this.cmbCurveType.TabIndex = 3;
            this.cmbCurveType.SelectedIndexChanged += new System.EventHandler(this.cmbCurveType_SelectedIndexChanged);

            // 
            // chkShowControlPoints
            // 
            this.chkShowControlPoints.AutoSize = true;
            this.chkShowControlPoints.Checked = true;
            this.chkShowControlPoints.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowControlPoints.Location = new System.Drawing.Point(10, 70);
            this.chkShowControlPoints.Name = "chkShowControlPoints";
            this.chkShowControlPoints.Size = new System.Drawing.Size(156, 17);
            this.chkShowControlPoints.TabIndex = 4;
            this.chkShowControlPoints.Text = "Mostrar puntos de control";
            this.chkShowControlPoints.CheckedChanged += new System.EventHandler(this.chkShowControlPoints_CheckedChanged);

            // 
            // btnClearTrajectory
            // 
            this.btnClearTrajectory.Location = new System.Drawing.Point(10, 95);
            this.btnClearTrajectory.Name = "btnClearTrajectory";
            this.btnClearTrajectory.Size = new System.Drawing.Size(236, 26);
            this.btnClearTrajectory.TabIndex = 5;
            this.btnClearTrajectory.Text = "Limpiar Trayectoria";
            this.btnClearTrajectory.UseVisualStyleBackColor = true;
            this.btnClearTrajectory.Click += new System.EventHandler(this.btnClearTrajectory_Click);

            // 
            // grpSimulation
            // 
            this.grpSimulation.Controls.Add(this.btnStart);
            this.grpSimulation.Controls.Add(this.btnPause);
            this.grpSimulation.Controls.Add(this.btnReset);
            this.grpSimulation.Controls.Add(this.lblSpeed);
            this.grpSimulation.Controls.Add(this.trkSpeed);
            this.grpSimulation.Controls.Add(this.lblScale);
            this.grpSimulation.Controls.Add(this.trkScale);
            this.grpSimulation.Controls.Add(this.chkLoop);
            this.grpSimulation.Location = new System.Drawing.Point(10, 354);
            this.grpSimulation.Name = "grpSimulation";
            this.grpSimulation.Size = new System.Drawing.Size(258, 164);
            this.grpSimulation.TabIndex = 2;
            this.grpSimulation.TabStop = false;
            this.grpSimulation.Text = "3. Simulación y Vehículo";

            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(10, 19);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(74, 26);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Iniciar";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(91, 19);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(74, 26);
            this.btnPause.TabIndex = 1;
            this.btnPause.Text = "Pausar";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);

            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(172, 19);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(74, 26);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Reiniciar";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // 
            // lblSpeed
            // 
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Location = new System.Drawing.Point(10, 50);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(110, 13);
            this.lblSpeed.TabIndex = 3;
            this.lblSpeed.Text = "Velocidad: 110 px/s";

            // 
            // trkSpeed
            // 
            this.trkSpeed.AutoSize = false;
            this.trkSpeed.Location = new System.Drawing.Point(10, 66);
            this.trkSpeed.Maximum = 300;
            this.trkSpeed.Minimum = 20;
            this.trkSpeed.Name = "trkSpeed";
            this.trkSpeed.Size = new System.Drawing.Size(236, 24);
            this.trkSpeed.TabIndex = 4;
            this.trkSpeed.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkSpeed.Value = 110;
            this.trkSpeed.Scroll += new System.EventHandler(this.trkSpeed_Scroll);

            // 
            // lblScale
            // 
            this.lblScale.AutoSize = true;
            this.lblScale.Location = new System.Drawing.Point(10, 94);
            this.lblScale.Name = "lblScale";
            this.lblScale.Size = new System.Drawing.Size(122, 13);
            this.lblScale.TabIndex = 5;
            this.lblScale.Text = "Escala Vehículo: 1.00x";

            // 
            // trkScale
            // 
            this.trkScale.AutoSize = false;
            this.trkScale.Location = new System.Drawing.Point(10, 110);
            this.trkScale.Maximum = 180;
            this.trkScale.Minimum = 50;
            this.trkScale.Name = "trkScale";
            this.trkScale.Size = new System.Drawing.Size(236, 24);
            this.trkScale.TabIndex = 6;
            this.trkScale.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkScale.Value = 100;
            this.trkScale.Scroll += new System.EventHandler(this.trkScale_Scroll);

            // 
            // chkLoop
            // 
            this.chkLoop.AutoSize = true;
            this.chkLoop.Checked = true;
            this.chkLoop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLoop.Location = new System.Drawing.Point(10, 138);
            this.chkLoop.Name = "chkLoop";
            this.chkLoop.Size = new System.Drawing.Size(96, 17);
            this.chkLoop.TabIndex = 7;
            this.chkLoop.Text = "Ciclo continuo";
            this.chkLoop.CheckedChanged += new System.EventHandler(this.chkLoop_CheckedChanged);

            // 
            // grpClipping
            // 
            this.grpClipping.Controls.Add(this.rbDefineClipRect);
            this.grpClipping.Controls.Add(this.chkEnableClipping);
            this.grpClipping.Location = new System.Drawing.Point(10, 522);
            this.grpClipping.Name = "grpClipping";
            this.grpClipping.Size = new System.Drawing.Size(258, 70);
            this.grpClipping.TabIndex = 3;
            this.grpClipping.TabStop = false;
            this.grpClipping.Text = "4. Recorte (Clipping 2D)";

            // 
            // rbDefineClipRect
            // 
            this.rbDefineClipRect.AutoCheck = false;
            this.rbDefineClipRect.AutoSize = true;
            this.rbDefineClipRect.Location = new System.Drawing.Point(10, 19);
            this.rbDefineClipRect.Name = "rbDefineClipRect";
            this.rbDefineClipRect.Size = new System.Drawing.Size(166, 17);
            this.rbDefineClipRect.TabIndex = 0;
            this.rbDefineClipRect.Text = "Definir Ventana de Recorte";
            this.rbDefineClipRect.Click += new System.EventHandler(this.OnToolRadioClicked);

            // 
            // chkEnableClipping
            // 
            this.chkEnableClipping.AutoSize = true;
            this.chkEnableClipping.Location = new System.Drawing.Point(10, 43);
            this.chkEnableClipping.Name = "chkEnableClipping";
            this.chkEnableClipping.Size = new System.Drawing.Size(218, 17);
            this.chkEnableClipping.TabIndex = 1;
            this.chkEnableClipping.Text = "Activar Recorte (Cohen-Suth. / S-H)";
            this.chkEnableClipping.CheckedChanged += new System.EventHandler(this.chkEnableClipping_CheckedChanged);

            // 
            // grpPerspective
            // 
            this.grpPerspective.Controls.Add(this.lblFocal);
            this.grpPerspective.Controls.Add(this.trkFocal);
            this.grpPerspective.Controls.Add(this.chkChaseCamera);
            this.grpPerspective.Location = new System.Drawing.Point(10, 596);
            this.grpPerspective.Name = "grpPerspective";
            this.grpPerspective.Size = new System.Drawing.Size(258, 96);
            this.grpPerspective.TabIndex = 4;
            this.grpPerspective.TabStop = false;
            this.grpPerspective.Text = "5. Proyección en Perspectiva 3D";

            // 
            // lblFocal
            // 
            this.lblFocal.AutoSize = true;
            this.lblFocal.Location = new System.Drawing.Point(10, 19);
            this.lblFocal.Name = "lblFocal";
            this.lblFocal.Size = new System.Drawing.Size(128, 13);
            this.lblFocal.TabIndex = 0;
            this.lblFocal.Text = "Distancia Focal (d): 240";

            // 
            // trkFocal
            // 
            this.trkFocal.AutoSize = false;
            this.trkFocal.Location = new System.Drawing.Point(10, 36);
            this.trkFocal.Maximum = 450;
            this.trkFocal.Minimum = 120;
            this.trkFocal.Name = "trkFocal";
            this.trkFocal.Size = new System.Drawing.Size(236, 24);
            this.trkFocal.TabIndex = 1;
            this.trkFocal.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkFocal.Value = 240;
            this.trkFocal.Scroll += new System.EventHandler(this.trkFocal_Scroll);

            // 
            // chkChaseCamera
            // 
            this.chkChaseCamera.AutoSize = true;
            this.chkChaseCamera.Checked = true;
            this.chkChaseCamera.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkChaseCamera.Location = new System.Drawing.Point(10, 66);
            this.chkChaseCamera.Name = "chkChaseCamera";
            this.chkChaseCamera.Size = new System.Drawing.Size(192, 17);
            this.chkChaseCamera.TabIndex = 2;
            this.chkChaseCamera.Text = "Cámara de persecución en tramo";
            this.chkChaseCamera.CheckedChanged += new System.EventHandler(this.chkChaseCamera_CheckedChanged);

            // 
            // grpCanvas2D
            // 
            this.grpCanvas2D.Controls.Add(this.pbCanvas2D);
            this.grpCanvas2D.Controls.Add(this.lblHelpStatus);
            this.grpCanvas2D.Location = new System.Drawing.Point(276, 8);
            this.grpCanvas2D.Name = "grpCanvas2D";
            this.grpCanvas2D.Size = new System.Drawing.Size(628, 684);
            this.grpCanvas2D.TabIndex = 5;
            this.grpCanvas2D.TabStop = false;
            this.grpCanvas2D.Text = "Área Gráfica 2D - Circuito, Trayectoria y Vehículo (Rasterización por Píxel)";

            // 
            // pbCanvas2D
            // 
            this.pbCanvas2D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbCanvas2D.Cursor = System.Windows.Forms.Cursors.Cross;
            this.pbCanvas2D.Location = new System.Drawing.Point(4, 18);
            this.pbCanvas2D.Name = "pbCanvas2D";
            this.pbCanvas2D.Size = new System.Drawing.Size(620, 600);
            this.pbCanvas2D.TabIndex = 0;
            this.pbCanvas2D.TabStop = false;
            this.pbCanvas2D.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbCanvas2D_MouseDown);
            this.pbCanvas2D.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbCanvas2D_MouseMove);
            this.pbCanvas2D.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbCanvas2D_MouseUp);

            // 
            // lblHelpStatus
            // 
            this.lblHelpStatus.Location = new System.Drawing.Point(6, 624);
            this.lblHelpStatus.Name = "lblHelpStatus";
            this.lblHelpStatus.Size = new System.Drawing.Size(616, 54);
            this.lblHelpStatus.TabIndex = 1;
            this.lblHelpStatus.Text = "Listo.";

            // 
            // grpView3D
            // 
            this.grpView3D.Controls.Add(this.pbPerspective3D);
            this.grpView3D.Location = new System.Drawing.Point(912, 8);
            this.grpView3D.Name = "grpView3D";
            this.grpView3D.Size = new System.Drawing.Size(298, 316);
            this.grpView3D.TabIndex = 6;
            this.grpView3D.TabStop = false;
            this.grpView3D.Text = "Vista 3D en Perspectiva (Tramo)";

            // 
            // pbPerspective3D
            // 
            this.pbPerspective3D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPerspective3D.Location = new System.Drawing.Point(4, 18);
            this.pbPerspective3D.Name = "pbPerspective3D";
            this.pbPerspective3D.Size = new System.Drawing.Size(290, 290);
            this.pbPerspective3D.TabIndex = 0;
            this.pbPerspective3D.TabStop = false;

            // 
            // grpMathInfo
            // 
            this.grpMathInfo.Controls.Add(this.lblMathInfo);
            this.grpMathInfo.Location = new System.Drawing.Point(912, 330);
            this.grpMathInfo.Name = "grpMathInfo";
            this.grpMathInfo.Size = new System.Drawing.Size(298, 362);
            this.grpMathInfo.TabIndex = 7;
            this.grpMathInfo.TabStop = false;
            this.grpMathInfo.Text = "Estado Matemático (Matriz Homogénea 3x3)";

            // 
            // lblMathInfo
            // 
            this.lblMathInfo.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMathInfo.Location = new System.Drawing.Point(8, 20);
            this.lblMathInfo.Name = "lblMathInfo";
            this.lblMathInfo.Size = new System.Drawing.Size(282, 334);
            this.lblMathInfo.TabIndex = 0;
            this.lblMathInfo.Text = "Matriz 3x3";

            // 
            // simulationTimer
            // 
            this.simulationTimer.Interval = 16;
            this.simulationTimer.Tick += new System.EventHandler(this.simulationTimer_Tick);

            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1220, 700);
            this.Controls.Add(this.grpMathInfo);
            this.Controls.Add(this.grpView3D);
            this.Controls.Add(this.grpCanvas2D);
            this.Controls.Add(this.grpPerspective);
            this.Controls.Add(this.grpClipping);
            this.Controls.Add(this.grpSimulation);
            this.Controls.Add(this.grpTrajectory);
            this.Controls.Add(this.grpCircuit);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simulador Vehicular 2D/3D - Computación Gráfica";

            this.grpCircuit.ResumeLayout(false);
            this.grpCircuit.PerformLayout();
            this.grpTrajectory.ResumeLayout(false);
            this.grpTrajectory.PerformLayout();
            this.grpSimulation.ResumeLayout(false);
            this.grpSimulation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkScale)).EndInit();
            this.grpClipping.ResumeLayout(false);
            this.grpClipping.PerformLayout();
            this.grpPerspective.ResumeLayout(false);
            this.grpPerspective.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkFocal)).EndInit();
            this.grpCanvas2D.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas2D)).EndInit();
            this.grpView3D.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbPerspective3D)).EndInit();
            this.grpMathInfo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
