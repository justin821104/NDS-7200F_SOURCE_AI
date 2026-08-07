using System;
using System.Drawing;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    partial class FrmCalibration2D
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private GroupBox groupBoxScan;
        private GroupBox groupBoxVision;
        private GroupBox groupBoxCorrection;
        private Label labelStartX;
        private Label labelStartY;
        private Label labelEndX;
        private Label labelEndY;
        private Label labelPitch;
        private Label labelCenterRow;
        private Label labelCenterCol;
        private Label labelMmPerPixelX;
        private Label labelMmPerPixelY;
        private Label labelModelPath;
        private Label labelTargetX;
        private Label labelTargetY;
        private TextBox txtStartX;
        private TextBox txtStartY;
        private TextBox txtEndX;
        private TextBox txtEndY;
        private TextBox txtPitch;
        private TextBox txtCenterRow;
        private TextBox txtCenterCol;
        private TextBox txtMmPerPixelX;
        private TextBox txtMmPerPixelY;
        private TextBox txtModelPath;
        private TextBox txtTargetX;
        private TextBox txtTargetY;
        private CheckBox chkSnakeScan;
        private CheckBox chkDryRun;
        private Button btnStart;
        private Button btnStop;
        private Button btnSaveCsv;
        private Button btnLoadModel;
        private Button btnTestCorrection;
        private Label lblStatus;
        private Label lblCurrentPoint;
        private Label lblCorrection;
        private ListBox listBoxLog;
        private PictureBox pictureBoxHeatmap;
        private Label lblHeatmapInfo;
        private RadioButton rdoTotalError;
        private RadioButton rdoOffsetX;
        private RadioButton rdoOffsetY;
        private PictureBox pictureBoxZoom;
        private Label lblSelectedPointInfo;
        private TabControl tabView;
        private TabPage tabPageHeatmap;
        private TabPage tabPageVectorMap;
        private PictureBox pictureBoxVectorMap;
        private Label lblVectorInfo;
        private Label lblVectorScale;
        private NumericUpDown numVectorScale;
        private CheckBox chkShowTotalVector;
        private CheckBox chkShowXVector;
        private CheckBox chkShowYVector;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxScan = new System.Windows.Forms.GroupBox();
            this.labelStartX = new System.Windows.Forms.Label();
            this.txtStartX = new System.Windows.Forms.TextBox();
            this.labelStartY = new System.Windows.Forms.Label();
            this.txtStartY = new System.Windows.Forms.TextBox();
            this.labelEndX = new System.Windows.Forms.Label();
            this.txtEndX = new System.Windows.Forms.TextBox();
            this.btnSaveCsv = new System.Windows.Forms.Button();
            this.labelEndY = new System.Windows.Forms.Label();
            this.txtEndY = new System.Windows.Forms.TextBox();
            this.labelPitch = new System.Windows.Forms.Label();
            this.txtPitch = new System.Windows.Forms.TextBox();
            this.chkSnakeScan = new System.Windows.Forms.CheckBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.groupBoxVision = new System.Windows.Forms.GroupBox();
            this.labelCenterRow = new System.Windows.Forms.Label();
            this.txtCenterRow = new System.Windows.Forms.TextBox();
            this.labelCenterCol = new System.Windows.Forms.Label();
            this.txtCenterCol = new System.Windows.Forms.TextBox();
            this.labelMmPerPixelX = new System.Windows.Forms.Label();
            this.txtMmPerPixelX = new System.Windows.Forms.TextBox();
            this.labelMmPerPixelY = new System.Windows.Forms.Label();
            this.txtMmPerPixelY = new System.Windows.Forms.TextBox();
            this.labelModelPath = new System.Windows.Forms.Label();
            this.txtModelPath = new System.Windows.Forms.TextBox();
            this.btnLoadModel = new System.Windows.Forms.Button();
            this.chkDryRun = new System.Windows.Forms.CheckBox();
            this.groupBoxCorrection = new System.Windows.Forms.GroupBox();
            this.btnMoveCorrected = new System.Windows.Forms.Button();
            this.labelTargetX = new System.Windows.Forms.Label();
            this.txtTargetX = new System.Windows.Forms.TextBox();
            this.labelTargetY = new System.Windows.Forms.Label();
            this.txtTargetY = new System.Windows.Forms.TextBox();
            this.btnTestCorrection = new System.Windows.Forms.Button();
            this.lblCorrection = new System.Windows.Forms.Label();
            this.rdoTotalError = new System.Windows.Forms.RadioButton();
            this.rdoOffsetX = new System.Windows.Forms.RadioButton();
            this.rdoOffsetY = new System.Windows.Forms.RadioButton();
            this.pictureBoxZoom = new System.Windows.Forms.PictureBox();
            this.lblSelectedPointInfo = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCurrentPoint = new System.Windows.Forms.Label();
            this.listBoxLog = new System.Windows.Forms.ListBox();
            this.tabView = new System.Windows.Forms.TabControl();
            this.tabPageHeatmap = new System.Windows.Forms.TabPage();
            this.pictureBoxHeatmap = new System.Windows.Forms.PictureBox();
            this.lblHeatmapInfo = new System.Windows.Forms.Label();
            this.tabPageVectorMap = new System.Windows.Forms.TabPage();
            this.pictureBoxVectorMap = new System.Windows.Forms.PictureBox();
            this.lblVectorScale = new System.Windows.Forms.Label();
            this.numVectorScale = new System.Windows.Forms.NumericUpDown();
            this.chkShowTotalVector = new System.Windows.Forms.CheckBox();
            this.chkShowXVector = new System.Windows.Forms.CheckBox();
            this.chkShowYVector = new System.Windows.Forms.CheckBox();
            this.lblVectorInfo = new System.Windows.Forms.Label();
            this.btnLoadCsv = new System.Windows.Forms.Button();
            this.groupBoxScan.SuspendLayout();
            this.groupBoxVision.SuspendLayout();
            this.groupBoxCorrection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxZoom)).BeginInit();
            this.tabView.SuspendLayout();
            this.tabPageHeatmap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHeatmap)).BeginInit();
            this.tabPageVectorMap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVectorMap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVectorScale)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxScan
            // 
            this.groupBoxScan.Controls.Add(this.labelStartX);
            this.groupBoxScan.Controls.Add(this.txtStartX);
            this.groupBoxScan.Controls.Add(this.labelStartY);
            this.groupBoxScan.Controls.Add(this.txtStartY);
            this.groupBoxScan.Controls.Add(this.labelEndX);
            this.groupBoxScan.Controls.Add(this.txtEndX);
            this.groupBoxScan.Controls.Add(this.btnSaveCsv);
            this.groupBoxScan.Controls.Add(this.labelEndY);
            this.groupBoxScan.Controls.Add(this.txtEndY);
            this.groupBoxScan.Controls.Add(this.labelPitch);
            this.groupBoxScan.Controls.Add(this.txtPitch);
            this.groupBoxScan.Controls.Add(this.chkSnakeScan);
            this.groupBoxScan.Controls.Add(this.btnStart);
            this.groupBoxScan.Controls.Add(this.btnStop);
            this.groupBoxScan.Location = new System.Drawing.Point(12, 10);
            this.groupBoxScan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxScan.Name = "groupBoxScan";
            this.groupBoxScan.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxScan.Size = new System.Drawing.Size(300, 192);
            this.groupBoxScan.TabIndex = 0;
            this.groupBoxScan.TabStop = false;
            this.groupBoxScan.Text = "Scan Setting";
            // 
            // labelStartX
            // 
            this.labelStartX.Location = new System.Drawing.Point(16, 24);
            this.labelStartX.Name = "labelStartX";
            this.labelStartX.Size = new System.Drawing.Size(80, 18);
            this.labelStartX.TabIndex = 0;
            this.labelStartX.Text = "Start X";
            // 
            // txtStartX
            // 
            this.txtStartX.Location = new System.Drawing.Point(110, 21);
            this.txtStartX.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtStartX.Name = "txtStartX";
            this.txtStartX.Size = new System.Drawing.Size(120, 21);
            this.txtStartX.TabIndex = 1;
            // 
            // labelStartY
            // 
            this.labelStartY.Location = new System.Drawing.Point(16, 48);
            this.labelStartY.Name = "labelStartY";
            this.labelStartY.Size = new System.Drawing.Size(80, 18);
            this.labelStartY.TabIndex = 2;
            this.labelStartY.Text = "Start Y";
            // 
            // txtStartY
            // 
            this.txtStartY.Location = new System.Drawing.Point(110, 45);
            this.txtStartY.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtStartY.Name = "txtStartY";
            this.txtStartY.Size = new System.Drawing.Size(120, 21);
            this.txtStartY.TabIndex = 3;
            // 
            // labelEndX
            // 
            this.labelEndX.Location = new System.Drawing.Point(16, 72);
            this.labelEndX.Name = "labelEndX";
            this.labelEndX.Size = new System.Drawing.Size(80, 18);
            this.labelEndX.TabIndex = 4;
            this.labelEndX.Text = "End X";
            // 
            // txtEndX
            // 
            this.txtEndX.Location = new System.Drawing.Point(110, 69);
            this.txtEndX.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEndX.Name = "txtEndX";
            this.txtEndX.Size = new System.Drawing.Size(120, 21);
            this.txtEndX.TabIndex = 5;
            // 
            // btnSaveCsv
            // 
            this.btnSaveCsv.Location = new System.Drawing.Point(190, 164);
            this.btnSaveCsv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSaveCsv.Name = "btnSaveCsv";
            this.btnSaveCsv.Size = new System.Drawing.Size(80, 18);
            this.btnSaveCsv.TabIndex = 13;
            this.btnSaveCsv.Text = "Save CSV";
            this.btnSaveCsv.Click += new System.EventHandler(this.btnSaveCsv_Click);
            // 
            // labelEndY
            // 
            this.labelEndY.Location = new System.Drawing.Point(16, 96);
            this.labelEndY.Name = "labelEndY";
            this.labelEndY.Size = new System.Drawing.Size(80, 18);
            this.labelEndY.TabIndex = 6;
            this.labelEndY.Text = "End Y";
            // 
            // txtEndY
            // 
            this.txtEndY.Location = new System.Drawing.Point(110, 93);
            this.txtEndY.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEndY.Name = "txtEndY";
            this.txtEndY.Size = new System.Drawing.Size(120, 21);
            this.txtEndY.TabIndex = 7;
            // 
            // labelPitch
            // 
            this.labelPitch.Location = new System.Drawing.Point(16, 120);
            this.labelPitch.Name = "labelPitch";
            this.labelPitch.Size = new System.Drawing.Size(80, 18);
            this.labelPitch.TabIndex = 8;
            this.labelPitch.Text = "Pitch(mm)";
            // 
            // txtPitch
            // 
            this.txtPitch.Location = new System.Drawing.Point(110, 117);
            this.txtPitch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPitch.Name = "txtPitch";
            this.txtPitch.Size = new System.Drawing.Size(120, 21);
            this.txtPitch.TabIndex = 9;
            // 
            // chkSnakeScan
            // 
            this.chkSnakeScan.Location = new System.Drawing.Point(16, 146);
            this.chkSnakeScan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkSnakeScan.Name = "chkSnakeScan";
            this.chkSnakeScan.Size = new System.Drawing.Size(120, 19);
            this.chkSnakeScan.TabIndex = 10;
            this.chkSnakeScan.Text = "Snake Scan";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(16, 164);
            this.btnStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(80, 18);
            this.btnStart.TabIndex = 11;
            this.btnStart.Text = "Start";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(104, 164);
            this.btnStop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(80, 18);
            this.btnStop.TabIndex = 12;
            this.btnStop.Text = "Stop";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // groupBoxVision
            // 
            this.groupBoxVision.Controls.Add(this.labelCenterRow);
            this.groupBoxVision.Controls.Add(this.txtCenterRow);
            this.groupBoxVision.Controls.Add(this.labelCenterCol);
            this.groupBoxVision.Controls.Add(this.txtCenterCol);
            this.groupBoxVision.Controls.Add(this.labelMmPerPixelX);
            this.groupBoxVision.Controls.Add(this.txtMmPerPixelX);
            this.groupBoxVision.Controls.Add(this.labelMmPerPixelY);
            this.groupBoxVision.Controls.Add(this.txtMmPerPixelY);
            this.groupBoxVision.Controls.Add(this.labelModelPath);
            this.groupBoxVision.Controls.Add(this.txtModelPath);
            this.groupBoxVision.Controls.Add(this.btnLoadModel);
            this.groupBoxVision.Controls.Add(this.chkDryRun);
            this.groupBoxVision.Location = new System.Drawing.Point(330, 10);
            this.groupBoxVision.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxVision.Name = "groupBoxVision";
            this.groupBoxVision.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxVision.Size = new System.Drawing.Size(430, 192);
            this.groupBoxVision.TabIndex = 1;
            this.groupBoxVision.TabStop = false;
            this.groupBoxVision.Text = "Vision Setting";
            // 
            // labelCenterRow
            // 
            this.labelCenterRow.Location = new System.Drawing.Point(16, 24);
            this.labelCenterRow.Name = "labelCenterRow";
            this.labelCenterRow.Size = new System.Drawing.Size(90, 18);
            this.labelCenterRow.TabIndex = 0;
            this.labelCenterRow.Text = "Center Row";
            // 
            // txtCenterRow
            // 
            this.txtCenterRow.Location = new System.Drawing.Point(120, 21);
            this.txtCenterRow.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCenterRow.Name = "txtCenterRow";
            this.txtCenterRow.Size = new System.Drawing.Size(120, 21);
            this.txtCenterRow.TabIndex = 1;
            // 
            // labelCenterCol
            // 
            this.labelCenterCol.Location = new System.Drawing.Point(16, 48);
            this.labelCenterCol.Name = "labelCenterCol";
            this.labelCenterCol.Size = new System.Drawing.Size(90, 18);
            this.labelCenterCol.TabIndex = 2;
            this.labelCenterCol.Text = "Center Col";
            // 
            // txtCenterCol
            // 
            this.txtCenterCol.Location = new System.Drawing.Point(120, 45);
            this.txtCenterCol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCenterCol.Name = "txtCenterCol";
            this.txtCenterCol.Size = new System.Drawing.Size(120, 21);
            this.txtCenterCol.TabIndex = 3;
            // 
            // labelMmPerPixelX
            // 
            this.labelMmPerPixelX.Location = new System.Drawing.Point(16, 72);
            this.labelMmPerPixelX.Name = "labelMmPerPixelX";
            this.labelMmPerPixelX.Size = new System.Drawing.Size(90, 18);
            this.labelMmPerPixelX.TabIndex = 4;
            this.labelMmPerPixelX.Text = "mm/pixel X";
            // 
            // txtMmPerPixelX
            // 
            this.txtMmPerPixelX.Location = new System.Drawing.Point(120, 69);
            this.txtMmPerPixelX.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMmPerPixelX.Name = "txtMmPerPixelX";
            this.txtMmPerPixelX.Size = new System.Drawing.Size(120, 21);
            this.txtMmPerPixelX.TabIndex = 5;
            // 
            // labelMmPerPixelY
            // 
            this.labelMmPerPixelY.Location = new System.Drawing.Point(16, 96);
            this.labelMmPerPixelY.Name = "labelMmPerPixelY";
            this.labelMmPerPixelY.Size = new System.Drawing.Size(90, 18);
            this.labelMmPerPixelY.TabIndex = 6;
            this.labelMmPerPixelY.Text = "mm/pixel Y";
            // 
            // txtMmPerPixelY
            // 
            this.txtMmPerPixelY.Location = new System.Drawing.Point(120, 93);
            this.txtMmPerPixelY.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMmPerPixelY.Name = "txtMmPerPixelY";
            this.txtMmPerPixelY.Size = new System.Drawing.Size(120, 21);
            this.txtMmPerPixelY.TabIndex = 7;
            // 
            // labelModelPath
            // 
            this.labelModelPath.Location = new System.Drawing.Point(16, 120);
            this.labelModelPath.Name = "labelModelPath";
            this.labelModelPath.Size = new System.Drawing.Size(90, 18);
            this.labelModelPath.TabIndex = 8;
            this.labelModelPath.Text = "Shape Model";
            // 
            // txtModelPath
            // 
            this.txtModelPath.Location = new System.Drawing.Point(120, 117);
            this.txtModelPath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtModelPath.Name = "txtModelPath";
            this.txtModelPath.Size = new System.Drawing.Size(220, 21);
            this.txtModelPath.TabIndex = 9;
            // 
            // btnLoadModel
            // 
            this.btnLoadModel.Location = new System.Drawing.Point(345, 116);
            this.btnLoadModel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLoadModel.Name = "btnLoadModel";
            this.btnLoadModel.Size = new System.Drawing.Size(70, 18);
            this.btnLoadModel.TabIndex = 10;
            this.btnLoadModel.Text = "Load Model";
            this.btnLoadModel.Click += new System.EventHandler(this.btnLoadModel_Click);
            // 
            // chkDryRun
            // 
            this.chkDryRun.Location = new System.Drawing.Point(16, 146);
            this.chkDryRun.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkDryRun.Name = "chkDryRun";
            this.chkDryRun.Size = new System.Drawing.Size(180, 19);
            this.chkDryRun.TabIndex = 11;
            this.chkDryRun.Text = "Dry Run (Dummy Vision)";
            // 
            // groupBoxCorrection
            // 
            this.groupBoxCorrection.Controls.Add(this.btnLoadCsv);
            this.groupBoxCorrection.Controls.Add(this.btnMoveCorrected);
            this.groupBoxCorrection.Controls.Add(this.labelTargetX);
            this.groupBoxCorrection.Controls.Add(this.txtTargetX);
            this.groupBoxCorrection.Controls.Add(this.labelTargetY);
            this.groupBoxCorrection.Controls.Add(this.txtTargetY);
            this.groupBoxCorrection.Controls.Add(this.btnTestCorrection);
            this.groupBoxCorrection.Controls.Add(this.lblCorrection);
            this.groupBoxCorrection.Location = new System.Drawing.Point(780, 10);
            this.groupBoxCorrection.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxCorrection.Name = "groupBoxCorrection";
            this.groupBoxCorrection.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxCorrection.Size = new System.Drawing.Size(380, 192);
            this.groupBoxCorrection.TabIndex = 2;
            this.groupBoxCorrection.TabStop = false;
            this.groupBoxCorrection.Text = "Correction Test";
            // 
            // btnMoveCorrected
            // 
            this.btnMoveCorrected.Location = new System.Drawing.Point(251, 76);
            this.btnMoveCorrected.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMoveCorrected.Name = "btnMoveCorrected";
            this.btnMoveCorrected.Size = new System.Drawing.Size(105, 18);
            this.btnMoveCorrected.TabIndex = 6;
            this.btnMoveCorrected.Text = "Move Corrected";
            this.btnMoveCorrected.Click += new System.EventHandler(this.btnMoveCorrected_Click);
            // 
            // labelTargetX
            // 
            this.labelTargetX.Location = new System.Drawing.Point(16, 24);
            this.labelTargetX.Name = "labelTargetX";
            this.labelTargetX.Size = new System.Drawing.Size(80, 18);
            this.labelTargetX.TabIndex = 0;
            this.labelTargetX.Text = "Target X";
            // 
            // txtTargetX
            // 
            this.txtTargetX.Location = new System.Drawing.Point(100, 21);
            this.txtTargetX.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTargetX.Name = "txtTargetX";
            this.txtTargetX.Size = new System.Drawing.Size(100, 21);
            this.txtTargetX.TabIndex = 1;
            // 
            // labelTargetY
            // 
            this.labelTargetY.Location = new System.Drawing.Point(16, 48);
            this.labelTargetY.Name = "labelTargetY";
            this.labelTargetY.Size = new System.Drawing.Size(80, 18);
            this.labelTargetY.TabIndex = 2;
            this.labelTargetY.Text = "Target Y";
            // 
            // txtTargetY
            // 
            this.txtTargetY.Location = new System.Drawing.Point(100, 45);
            this.txtTargetY.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTargetY.Name = "txtTargetY";
            this.txtTargetY.Size = new System.Drawing.Size(100, 21);
            this.txtTargetY.TabIndex = 3;
            // 
            // btnTestCorrection
            // 
            this.btnTestCorrection.Location = new System.Drawing.Point(135, 76);
            this.btnTestCorrection.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTestCorrection.Name = "btnTestCorrection";
            this.btnTestCorrection.Size = new System.Drawing.Size(105, 18);
            this.btnTestCorrection.TabIndex = 4;
            this.btnTestCorrection.Text = "Test Correction";
            this.btnTestCorrection.Click += new System.EventHandler(this.btnTestCorrection_Click);
            // 
            // lblCorrection
            // 
            this.lblCorrection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCorrection.Location = new System.Drawing.Point(16, 108);
            this.lblCorrection.Name = "lblCorrection";
            this.lblCorrection.Size = new System.Drawing.Size(340, 64);
            this.lblCorrection.TabIndex = 5;
            // 
            // rdoTotalError
            // 
            this.rdoTotalError.Checked = true;
            this.rdoTotalError.Location = new System.Drawing.Point(12, 296);
            this.rdoTotalError.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoTotalError.Name = "rdoTotalError";
            this.rdoTotalError.Size = new System.Drawing.Size(100, 19);
            this.rdoTotalError.TabIndex = 0;
            this.rdoTotalError.TabStop = true;
            this.rdoTotalError.Text = "Total Error";
            // 
            // rdoOffsetX
            // 
            this.rdoOffsetX.Location = new System.Drawing.Point(120, 296);
            this.rdoOffsetX.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoOffsetX.Name = "rdoOffsetX";
            this.rdoOffsetX.Size = new System.Drawing.Size(80, 19);
            this.rdoOffsetX.TabIndex = 1;
            this.rdoOffsetX.Text = "X Error";
            // 
            // rdoOffsetY
            // 
            this.rdoOffsetY.Location = new System.Drawing.Point(210, 296);
            this.rdoOffsetY.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoOffsetY.Name = "rdoOffsetY";
            this.rdoOffsetY.Size = new System.Drawing.Size(80, 19);
            this.rdoOffsetY.TabIndex = 2;
            this.rdoOffsetY.Text = "Y Error";
            // 
            // pictureBoxZoom
            // 
            this.pictureBoxZoom.BackColor = System.Drawing.Color.Black;
            this.pictureBoxZoom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxZoom.Location = new System.Drawing.Point(12, 552);
            this.pictureBoxZoom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBoxZoom.Name = "pictureBoxZoom";
            this.pictureBoxZoom.Size = new System.Drawing.Size(300, 192);
            this.pictureBoxZoom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxZoom.TabIndex = 7;
            this.pictureBoxZoom.TabStop = false;
            // 
            // lblSelectedPointInfo
            // 
            this.lblSelectedPointInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSelectedPointInfo.Location = new System.Drawing.Point(325, 552);
            this.lblSelectedPointInfo.Name = "lblSelectedPointInfo";
            this.lblSelectedPointInfo.Size = new System.Drawing.Size(835, 192);
            this.lblSelectedPointInfo.TabIndex = 8;
            this.lblSelectedPointInfo.Text = "Selected Point Info";
            // 
            // lblStatus
            // 
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Location = new System.Drawing.Point(12, 260);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1148, 32);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status";
            // 
            // lblCurrentPoint
            // 
            this.lblCurrentPoint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCurrentPoint.Location = new System.Drawing.Point(12, 216);
            this.lblCurrentPoint.Name = "lblCurrentPoint";
            this.lblCurrentPoint.Size = new System.Drawing.Size(1148, 40);
            this.lblCurrentPoint.TabIndex = 3;
            this.lblCurrentPoint.Text = "Current Point";
            // 
            // listBoxLog
            // 
            this.listBoxLog.ItemHeight = 12;
            this.listBoxLog.Location = new System.Drawing.Point(590, 296);
            this.listBoxLog.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listBoxLog.Name = "listBoxLog";
            this.listBoxLog.Size = new System.Drawing.Size(570, 232);
            this.listBoxLog.TabIndex = 5;
            // 
            // tabView
            // 
            this.tabView.Controls.Add(this.tabPageHeatmap);
            this.tabView.Controls.Add(this.tabPageVectorMap);
            this.tabView.Location = new System.Drawing.Point(12, 296);
            this.tabView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabView.Name = "tabView";
            this.tabView.SelectedIndex = 0;
            this.tabView.Size = new System.Drawing.Size(560, 240);
            this.tabView.TabIndex = 6;
            // 
            // tabPageHeatmap
            // 
            this.tabPageHeatmap.Controls.Add(this.rdoTotalError);
            this.tabPageHeatmap.Controls.Add(this.rdoOffsetX);
            this.tabPageHeatmap.Controls.Add(this.rdoOffsetY);
            this.tabPageHeatmap.Controls.Add(this.pictureBoxHeatmap);
            this.tabPageHeatmap.Controls.Add(this.lblHeatmapInfo);
            this.tabPageHeatmap.Location = new System.Drawing.Point(4, 22);
            this.tabPageHeatmap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageHeatmap.Name = "tabPageHeatmap";
            this.tabPageHeatmap.Size = new System.Drawing.Size(552, 214);
            this.tabPageHeatmap.TabIndex = 0;
            this.tabPageHeatmap.Text = "Heatmap";
            // 
            // pictureBoxHeatmap
            // 
            this.pictureBoxHeatmap.Location = new System.Drawing.Point(6, 5);
            this.pictureBoxHeatmap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBoxHeatmap.Name = "pictureBoxHeatmap";
            this.pictureBoxHeatmap.Size = new System.Drawing.Size(540, 180);
            this.pictureBoxHeatmap.TabIndex = 3;
            this.pictureBoxHeatmap.TabStop = false;
            // 
            // lblHeatmapInfo
            // 
            this.lblHeatmapInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHeatmapInfo.Location = new System.Drawing.Point(6, 189);
            this.lblHeatmapInfo.Name = "lblHeatmapInfo";
            this.lblHeatmapInfo.Size = new System.Drawing.Size(540, 20);
            this.lblHeatmapInfo.TabIndex = 4;
            this.lblHeatmapInfo.Text = "Heatmap Info";
            // 
            // tabPageVectorMap
            // 
            this.tabPageVectorMap.Controls.Add(this.pictureBoxVectorMap);
            this.tabPageVectorMap.Controls.Add(this.lblVectorScale);
            this.tabPageVectorMap.Controls.Add(this.numVectorScale);
            this.tabPageVectorMap.Controls.Add(this.chkShowTotalVector);
            this.tabPageVectorMap.Controls.Add(this.chkShowXVector);
            this.tabPageVectorMap.Controls.Add(this.chkShowYVector);
            this.tabPageVectorMap.Controls.Add(this.lblVectorInfo);
            this.tabPageVectorMap.Location = new System.Drawing.Point(4, 22);
            this.tabPageVectorMap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageVectorMap.Name = "tabPageVectorMap";
            this.tabPageVectorMap.Size = new System.Drawing.Size(552, 214);
            this.tabPageVectorMap.TabIndex = 1;
            this.tabPageVectorMap.Text = "Vector Map";
            // 
            // pictureBoxVectorMap
            // 
            this.pictureBoxVectorMap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(24)))));
            this.pictureBoxVectorMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxVectorMap.Location = new System.Drawing.Point(6, 5);
            this.pictureBoxVectorMap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBoxVectorMap.Name = "pictureBoxVectorMap";
            this.pictureBoxVectorMap.Size = new System.Drawing.Size(540, 160);
            this.pictureBoxVectorMap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxVectorMap.TabIndex = 0;
            this.pictureBoxVectorMap.TabStop = false;
            // 
            // lblVectorScale
            // 
            this.lblVectorScale.Location = new System.Drawing.Point(6, 168);
            this.lblVectorScale.Name = "lblVectorScale";
            this.lblVectorScale.Size = new System.Drawing.Size(70, 18);
            this.lblVectorScale.TabIndex = 1;
            this.lblVectorScale.Text = "Scale";
            // 
            // numVectorScale
            // 
            this.numVectorScale.Location = new System.Drawing.Point(80, 166);
            this.numVectorScale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numVectorScale.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numVectorScale.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numVectorScale.Name = "numVectorScale";
            this.numVectorScale.Size = new System.Drawing.Size(70, 21);
            this.numVectorScale.TabIndex = 2;
            this.numVectorScale.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // chkShowTotalVector
            // 
            this.chkShowTotalVector.Checked = true;
            this.chkShowTotalVector.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowTotalVector.Location = new System.Drawing.Point(165, 166);
            this.chkShowTotalVector.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkShowTotalVector.Name = "chkShowTotalVector";
            this.chkShowTotalVector.Size = new System.Drawing.Size(80, 19);
            this.chkShowTotalVector.TabIndex = 3;
            this.chkShowTotalVector.Text = "Total";
            // 
            // chkShowXVector
            // 
            this.chkShowXVector.Checked = true;
            this.chkShowXVector.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowXVector.Location = new System.Drawing.Point(250, 166);
            this.chkShowXVector.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkShowXVector.Name = "chkShowXVector";
            this.chkShowXVector.Size = new System.Drawing.Size(70, 19);
            this.chkShowXVector.TabIndex = 4;
            this.chkShowXVector.Text = "X";
            // 
            // chkShowYVector
            // 
            this.chkShowYVector.Checked = true;
            this.chkShowYVector.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowYVector.Location = new System.Drawing.Point(320, 166);
            this.chkShowYVector.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkShowYVector.Name = "chkShowYVector";
            this.chkShowYVector.Size = new System.Drawing.Size(70, 19);
            this.chkShowYVector.TabIndex = 5;
            this.chkShowYVector.Text = "Y";
            // 
            // lblVectorInfo
            // 
            this.lblVectorInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVectorInfo.Location = new System.Drawing.Point(6, 188);
            this.lblVectorInfo.Name = "lblVectorInfo";
            this.lblVectorInfo.Size = new System.Drawing.Size(540, 20);
            this.lblVectorInfo.TabIndex = 6;
            this.lblVectorInfo.Text = "Vector Map Info";
            // 
            // btnLoadCsv
            // 
            this.btnLoadCsv.Location = new System.Drawing.Point(18, 76);
            this.btnLoadCsv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLoadCsv.Name = "btnLoadCsv";
            this.btnLoadCsv.Size = new System.Drawing.Size(105, 18);
            this.btnLoadCsv.TabIndex = 7;
            this.btnLoadCsv.Text = "Load CSV";
            this.btnLoadCsv.Click += new System.EventHandler(this.btnLoadCsv_Click);
            // 
            // FrmCalibration2D
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 768);
            this.Controls.Add(this.groupBoxScan);
            this.Controls.Add(this.groupBoxVision);
            this.Controls.Add(this.groupBoxCorrection);
            this.Controls.Add(this.lblCurrentPoint);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.listBoxLog);
            this.Controls.Add(this.tabView);
            this.Controls.Add(this.pictureBoxZoom);
            this.Controls.Add(this.lblSelectedPointInfo);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmCalibration2D";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "2D Calibration Test Program";
            this.groupBoxScan.ResumeLayout(false);
            this.groupBoxScan.PerformLayout();
            this.groupBoxVision.ResumeLayout(false);
            this.groupBoxVision.PerformLayout();
            this.groupBoxCorrection.ResumeLayout(false);
            this.groupBoxCorrection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxZoom)).EndInit();
            this.tabView.ResumeLayout(false);
            this.tabPageHeatmap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHeatmap)).EndInit();
            this.tabPageVectorMap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVectorMap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVectorScale)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Button btnMoveCorrected;
        private Button btnLoadCsv;
    }
}

