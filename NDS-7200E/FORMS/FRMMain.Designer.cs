namespace NDS_7200E.FORMS
{
    partial class FRMMain
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRMMain));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.swSet = new System.Windows.Forms.Button();
            this.swMotionSet = new System.Windows.Forms.Button();
            this.swOPERATOR = new System.Windows.Forms.Button();
            this.swDEVICE = new System.Windows.Forms.Button();
            this.swIO = new System.Windows.Forms.Button();
            this.swError = new System.Windows.Forms.Button();
            this.swManual = new System.Windows.Forms.Button();
            this.swAuto = new System.Windows.Forms.Button();
            this.swLogOut = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbRemoteControl = new System.Windows.Forms.Label();
            this.lbRunManual = new System.Windows.Forms.Label();
            this.lblLOGIN = new System.Windows.Forms.Label();
            this.lblMCName = new System.Windows.Forms.Label();
            this.editRecipe = new System.Windows.Forms.Label();
            this.editGroup = new System.Windows.Forms.Label();
            this.lbl_CurrentRecipe = new System.Windows.Forms.Label();
            this.lbLeakSensing = new System.Windows.Forms.Label();
            this.LBL_ToSTOP = new System.Windows.Forms.Label();
            this.editStatus = new System.Windows.Forms.TextBox();
            this.lblSp2Com = new System.Windows.Forms.Label();
            this.lblSp1Com = new System.Windows.Forms.Label();
            this.lblComSP2 = new System.Windows.Forms.Label();
            this.lblComSP1 = new System.Windows.Forms.Label();
            this.lbTCom = new System.Windows.Forms.Label();
            this.pnlLOGO = new System.Windows.Forms.Panel();
            this.lblTime = new System.Windows.Forms.Label();
            this.swReset = new System.Windows.Forms.Button();
            this.pblTowerR = new System.Windows.Forms.Panel();
            this.pnlTowerY = new System.Windows.Forms.Panel();
            this.pnlTowerG = new System.Windows.Forms.Panel();
            this.BTN_SENSOR = new System.Windows.Forms.Button();
            this.editErrName = new System.Windows.Forms.Label();
            this.lbContact = new System.Windows.Forms.Label();
            this.editErrCode = new System.Windows.Forms.Label();
            this.lbErrLanguage = new System.Windows.Forms.Label();
            this.swSPINDLE_ZUP = new System.Windows.Forms.Button();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.spSpindle1 = new System.IO.Ports.SerialPort(this.components);
            this.spSpindle2 = new System.IO.Ports.SerialPort(this.components);
            this.tmrRealTime = new System.Windows.Forms.Timer(this.components);
            this.pClientView = new System.Windows.Forms.Panel();
            this.pLotWorkInfomation = new System.Windows.Forms.Panel();
            this.pBTM = new System.Windows.Forms.Panel();
            this.bIndexOffsetViewerSaver = new System.Windows.Forms.Button();
            this.lbBladeZ2 = new System.Windows.Forms.Label();
            this.lbBladeEndZ2 = new System.Windows.Forms.Label();
            this.lbBladeStartZ2 = new System.Windows.Forms.Label();
            this.lbBladeZ1 = new System.Windows.Forms.Label();
            this.lbBladeEndZ1 = new System.Windows.Forms.Label();
            this.lbBladeStartZ1 = new System.Windows.Forms.Label();
            this.lbCh2_CenterOffset = new System.Windows.Forms.Label();
            this.lbCh2_Center2P = new System.Windows.Forms.Label();
            this.lbCh2_Center1P = new System.Windows.Forms.Label();
            this.lbCh2_2PointOffset = new System.Windows.Forms.Label();
            this.lbCh2_1PointOffset = new System.Windows.Forms.Label();
            this.lbCh1_CenterOffset = new System.Windows.Forms.Label();
            this.lbCh1_Center2P = new System.Windows.Forms.Label();
            this.lbCh1_Center1P = new System.Windows.Forms.Label();
            this.lbCh1_2PointOffset = new System.Windows.Forms.Label();
            this.lbCh1_1PointOffset = new System.Windows.Forms.Label();
            this.BladeZ2 = new System.Windows.Forms.Label();
            this.BladeZ1 = new System.Windows.Forms.Label();
            this.lbEnd = new System.Windows.Forms.Label();
            this.lbStart = new System.Windows.Forms.Label();
            this.lbOffsetCh2 = new System.Windows.Forms.Label();
            this.lbOffsetCh1 = new System.Windows.Forms.Label();
            this.lbCenterOffset = new System.Windows.Forms.Label();
            this.lbCenter2P = new System.Windows.Forms.Label();
            this.lbCenter1P = new System.Windows.Forms.Label();
            this.lb2PointOffset = new System.Windows.Forms.Label();
            this.lb1PointOffset = new System.Windows.Forms.Label();
            this.bIndexOffsetViewerClose = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pIndexOffset = new System.Windows.Forms.Panel();
            this.dgvIndexOffset = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pTop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.PNL_SW = new System.Windows.Forms.Panel();
            this.lbRunDown = new System.Windows.Forms.Label();
            this.lbRunDownInfoCount = new System.Windows.Forms.Label();
            this.lbOLDMCSW = new System.Windows.Forms.Label();
            this.lbMCSW = new System.Windows.Forms.Label();
            this.swLogIn = new System.Windows.Forms.Button();
            this.SPC = new System.Windows.Forms.Timer(this.components);
            this.statusThread = new System.Windows.Forms.StatusStrip();
            this.Th0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Th1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Th2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Th3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Th4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Th5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Th6 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Th7 = new System.Windows.Forms.ToolStripStatusLabel();
            this.panel1.SuspendLayout();
            this.pClientView.SuspendLayout();
            this.pLotWorkInfomation.SuspendLayout();
            this.pBTM.SuspendLayout();
            this.pIndexOffset.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIndexOffset)).BeginInit();
            this.pTop.SuspendLayout();
            this.PNL_SW.SuspendLayout();
            this.statusThread.SuspendLayout();
            this.SuspendLayout();
            // 
            // swSet
            // 
            this.swSet.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swSet.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swSet, "swSet");
            this.swSet.ForeColor = System.Drawing.Color.Black;
            this.swSet.Name = "swSet";
            this.swSet.UseVisualStyleBackColor = false;
            this.swSet.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swMotionSet
            // 
            this.swMotionSet.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swMotionSet.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swMotionSet, "swMotionSet");
            this.swMotionSet.ForeColor = System.Drawing.Color.Black;
            this.swMotionSet.Name = "swMotionSet";
            this.swMotionSet.UseVisualStyleBackColor = false;
            this.swMotionSet.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swOPERATOR
            // 
            this.swOPERATOR.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swOPERATOR.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swOPERATOR, "swOPERATOR");
            this.swOPERATOR.ForeColor = System.Drawing.Color.Black;
            this.swOPERATOR.Name = "swOPERATOR";
            this.swOPERATOR.UseVisualStyleBackColor = false;
            this.swOPERATOR.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swDEVICE
            // 
            this.swDEVICE.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swDEVICE.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swDEVICE, "swDEVICE");
            this.swDEVICE.ForeColor = System.Drawing.Color.Black;
            this.swDEVICE.Name = "swDEVICE";
            this.swDEVICE.UseVisualStyleBackColor = false;
            this.swDEVICE.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swIO
            // 
            this.swIO.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swIO.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.swIO, "swIO");
            this.swIO.ForeColor = System.Drawing.Color.Black;
            this.swIO.Name = "swIO";
            this.swIO.UseVisualStyleBackColor = false;
            this.swIO.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swError
            // 
            this.swError.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swError.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swError, "swError");
            this.swError.ForeColor = System.Drawing.Color.Black;
            this.swError.Name = "swError";
            this.swError.UseVisualStyleBackColor = false;
            this.swError.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swManual
            // 
            this.swManual.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swManual.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swManual, "swManual");
            this.swManual.ForeColor = System.Drawing.Color.Black;
            this.swManual.Name = "swManual";
            this.swManual.UseVisualStyleBackColor = false;
            this.swManual.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swAuto
            // 
            this.swAuto.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swAuto.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swAuto, "swAuto");
            this.swAuto.ForeColor = System.Drawing.Color.Black;
            this.swAuto.Name = "swAuto";
            this.swAuto.UseVisualStyleBackColor = false;
            this.swAuto.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // swLogOut
            // 
            this.swLogOut.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swLogOut.BackColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.swLogOut, "swLogOut");
            this.swLogOut.ForeColor = System.Drawing.Color.Black;
            this.swLogOut.Name = "swLogOut";
            this.swLogOut.UseVisualStyleBackColor = false;
            this.swLogOut.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gray;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lbRemoteControl);
            this.panel1.Controls.Add(this.lbRunManual);
            this.panel1.Controls.Add(this.lblLOGIN);
            this.panel1.Controls.Add(this.lblMCName);
            this.panel1.Controls.Add(this.editRecipe);
            this.panel1.Controls.Add(this.editGroup);
            this.panel1.Controls.Add(this.lbl_CurrentRecipe);
            this.panel1.Controls.Add(this.lbLeakSensing);
            this.panel1.Controls.Add(this.LBL_ToSTOP);
            this.panel1.Controls.Add(this.editStatus);
            this.panel1.Controls.Add(this.lblSp2Com);
            this.panel1.Controls.Add(this.lblSp1Com);
            this.panel1.Controls.Add(this.lblComSP2);
            this.panel1.Controls.Add(this.lblComSP1);
            this.panel1.Controls.Add(this.lbTCom);
            this.panel1.Controls.Add(this.pnlLOGO);
            this.panel1.Controls.Add(this.lblTime);
            this.panel1.Controls.Add(this.swReset);
            this.panel1.Controls.Add(this.pblTowerR);
            this.panel1.Controls.Add(this.pnlTowerY);
            this.panel1.Controls.Add(this.swIO);
            this.panel1.Controls.Add(this.pnlTowerG);
            this.panel1.Controls.Add(this.BTN_SENSOR);
            this.panel1.Controls.Add(this.editErrName);
            this.panel1.Controls.Add(this.lbContact);
            this.panel1.Controls.Add(this.editErrCode);
            this.panel1.Controls.Add(this.lbErrLanguage);
            this.panel1.Controls.Add(this.swSPINDLE_ZUP);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Name = "panel1";
            // 
            // lbRemoteControl
            // 
            this.lbRemoteControl.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.lbRemoteControl, "lbRemoteControl");
            this.lbRemoteControl.ForeColor = System.Drawing.Color.Yellow;
            this.lbRemoteControl.Name = "lbRemoteControl";
            // 
            // lbRunManual
            // 
            this.lbRunManual.BackColor = System.Drawing.Color.Silver;
            resources.ApplyResources(this.lbRunManual, "lbRunManual");
            this.lbRunManual.ForeColor = System.Drawing.Color.Red;
            this.lbRunManual.Name = "lbRunManual";
            // 
            // lblLOGIN
            // 
            this.lblLOGIN.BackColor = System.Drawing.Color.Blue;
            this.lblLOGIN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.lblLOGIN, "lblLOGIN");
            this.lblLOGIN.ForeColor = System.Drawing.Color.Red;
            this.lblLOGIN.Name = "lblLOGIN";
            // 
            // lblMCName
            // 
            this.lblMCName.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lblMCName, "lblMCName");
            this.lblMCName.ForeColor = System.Drawing.Color.White;
            this.lblMCName.Name = "lblMCName";
            // 
            // editRecipe
            // 
            this.editRecipe.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.editRecipe, "editRecipe");
            this.editRecipe.ForeColor = System.Drawing.Color.White;
            this.editRecipe.Name = "editRecipe";
            // 
            // editGroup
            // 
            this.editGroup.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.editGroup, "editGroup");
            this.editGroup.ForeColor = System.Drawing.Color.White;
            this.editGroup.Name = "editGroup";
            // 
            // lbl_CurrentRecipe
            // 
            this.lbl_CurrentRecipe.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbl_CurrentRecipe, "lbl_CurrentRecipe");
            this.lbl_CurrentRecipe.ForeColor = System.Drawing.Color.Lime;
            this.lbl_CurrentRecipe.Name = "lbl_CurrentRecipe";
            // 
            // lbLeakSensing
            // 
            this.lbLeakSensing.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.lbLeakSensing, "lbLeakSensing");
            this.lbLeakSensing.ForeColor = System.Drawing.Color.Yellow;
            this.lbLeakSensing.Name = "lbLeakSensing";
            // 
            // LBL_ToSTOP
            // 
            this.LBL_ToSTOP.BackColor = System.Drawing.Color.Red;
            this.LBL_ToSTOP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            resources.ApplyResources(this.LBL_ToSTOP, "LBL_ToSTOP");
            this.LBL_ToSTOP.ForeColor = System.Drawing.Color.Yellow;
            this.LBL_ToSTOP.Name = "LBL_ToSTOP";
            // 
            // editStatus
            // 
            this.editStatus.BackColor = System.Drawing.SystemColors.ActiveCaption;
            resources.ApplyResources(this.editStatus, "editStatus");
            this.editStatus.ForeColor = System.Drawing.Color.White;
            this.editStatus.Name = "editStatus";
            this.editStatus.ReadOnly = true;
            // 
            // lblSp2Com
            // 
            this.lblSp2Com.BackColor = System.Drawing.Color.Red;
            this.lblSp2Com.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.lblSp2Com, "lblSp2Com");
            this.lblSp2Com.Name = "lblSp2Com";
            // 
            // lblSp1Com
            // 
            this.lblSp1Com.BackColor = System.Drawing.Color.Red;
            this.lblSp1Com.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.lblSp1Com, "lblSp1Com");
            this.lblSp1Com.Name = "lblSp1Com";
            // 
            // lblComSP2
            // 
            this.lblComSP2.BackColor = System.Drawing.Color.Lime;
            this.lblComSP2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lblComSP2, "lblComSP2");
            this.lblComSP2.Name = "lblComSP2";
            // 
            // lblComSP1
            // 
            this.lblComSP1.BackColor = System.Drawing.Color.White;
            this.lblComSP1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lblComSP1, "lblComSP1");
            this.lblComSP1.Name = "lblComSP1";
            // 
            // lbTCom
            // 
            this.lbTCom.BackColor = System.Drawing.Color.DarkRed;
            this.lbTCom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbTCom, "lbTCom");
            this.lbTCom.ForeColor = System.Drawing.Color.Black;
            this.lbTCom.Name = "lbTCom";
            // 
            // pnlLOGO
            // 
            this.pnlLOGO.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.pnlLOGO, "pnlLOGO");
            this.pnlLOGO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLOGO.Name = "pnlLOGO";
            this.pnlLOGO.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.pnlLOGO_MouseDoubleClick);
            // 
            // lblTime
            // 
            resources.ApplyResources(this.lblTime, "lblTime");
            this.lblTime.BackColor = System.Drawing.Color.DarkRed;
            this.lblTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTime.ForeColor = System.Drawing.Color.Black;
            this.lblTime.Name = "lblTime";
            // 
            // swReset
            // 
            this.swReset.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swReset.BackColor = System.Drawing.Color.White;
            this.swReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.swReset.FlatAppearance.BorderSize = 3;
            this.swReset.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            resources.ApplyResources(this.swReset, "swReset");
            this.swReset.ForeColor = System.Drawing.Color.Black;
            this.swReset.Name = "swReset";
            this.swReset.UseVisualStyleBackColor = false;
            this.swReset.MouseDown += new System.Windows.Forms.MouseEventHandler(this.swReset_MouseDown);
            this.swReset.MouseUp += new System.Windows.Forms.MouseEventHandler(this.swReset_MouseUp);
            // 
            // pblTowerR
            // 
            this.pblTowerR.BackColor = System.Drawing.Color.Maroon;
            resources.ApplyResources(this.pblTowerR, "pblTowerR");
            this.pblTowerR.Name = "pblTowerR";
            // 
            // pnlTowerY
            // 
            this.pnlTowerY.BackColor = System.Drawing.Color.Olive;
            resources.ApplyResources(this.pnlTowerY, "pnlTowerY");
            this.pnlTowerY.Name = "pnlTowerY";
            // 
            // pnlTowerG
            // 
            this.pnlTowerG.BackColor = System.Drawing.Color.DarkGreen;
            resources.ApplyResources(this.pnlTowerG, "pnlTowerG");
            this.pnlTowerG.Name = "pnlTowerG";
            // 
            // BTN_SENSOR
            // 
            this.BTN_SENSOR.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BTN_SENSOR, "BTN_SENSOR");
            this.BTN_SENSOR.Name = "BTN_SENSOR";
            this.BTN_SENSOR.UseVisualStyleBackColor = false;
            this.BTN_SENSOR.Click += new System.EventHandler(this.BTN_SENSOR_Click);
            // 
            // editErrName
            // 
            this.editErrName.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.editErrName, "editErrName");
            this.editErrName.ForeColor = System.Drawing.Color.Red;
            this.editErrName.Name = "editErrName";
            this.editErrName.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.MouseDoubleClickEvent_VenderViewer);
            // 
            // lbContact
            // 
            this.lbContact.BackColor = System.Drawing.Color.Red;
            this.lbContact.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.lbContact, "lbContact");
            this.lbContact.ForeColor = System.Drawing.Color.Yellow;
            this.lbContact.Name = "lbContact";
            // 
            // editErrCode
            // 
            this.editErrCode.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.editErrCode, "editErrCode");
            this.editErrCode.ForeColor = System.Drawing.Color.Red;
            this.editErrCode.Name = "editErrCode";
            // 
            // lbErrLanguage
            // 
            this.lbErrLanguage.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbErrLanguage, "lbErrLanguage");
            this.lbErrLanguage.ForeColor = System.Drawing.Color.Red;
            this.lbErrLanguage.Name = "lbErrLanguage";
            // 
            // swSPINDLE_ZUP
            // 
            this.swSPINDLE_ZUP.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.swSPINDLE_ZUP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            resources.ApplyResources(this.swSPINDLE_ZUP, "swSPINDLE_ZUP");
            this.swSPINDLE_ZUP.ForeColor = System.Drawing.Color.Red;
            this.swSPINDLE_ZUP.Name = "swSPINDLE_ZUP";
            this.swSPINDLE_ZUP.UseVisualStyleBackColor = false;
            this.swSPINDLE_ZUP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.swSPINDLE_ZUP_MouseDown);
            this.swSPINDLE_ZUP.MouseUp += new System.Windows.Forms.MouseEventHandler(this.swSPINDLE_ZUP_MouseUp);
            // 
            // timer
            // 
            this.timer.Interval = 200;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // spSpindle1
            // 
            this.spSpindle1.BaudRate = 57600;
            this.spSpindle1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.spSpindle1_DataReceived);
            // 
            // spSpindle2
            // 
            this.spSpindle2.BaudRate = 57600;
            this.spSpindle2.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.spSpindle2_DataReceived);
            // 
            // tmrRealTime
            // 
            this.tmrRealTime.Enabled = true;
            this.tmrRealTime.Interval = 50;
            this.tmrRealTime.Tick += new System.EventHandler(this.tmrRealTime_Tick);
            // 
            // pClientView
            // 
            this.pClientView.BackColor = System.Drawing.Color.DarkGray;
            this.pClientView.Controls.Add(this.pLotWorkInfomation);
            resources.ApplyResources(this.pClientView, "pClientView");
            this.pClientView.ForeColor = System.Drawing.Color.Black;
            this.pClientView.Name = "pClientView";
            // 
            // pLotWorkInfomation
            // 
            resources.ApplyResources(this.pLotWorkInfomation, "pLotWorkInfomation");
            this.pLotWorkInfomation.BackColor = System.Drawing.Color.Gray;
            this.pLotWorkInfomation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLotWorkInfomation.Controls.Add(this.pBTM);
            this.pLotWorkInfomation.Controls.Add(this.pIndexOffset);
            this.pLotWorkInfomation.Controls.Add(this.pTop);
            this.pLotWorkInfomation.Name = "pLotWorkInfomation";
            // 
            // pBTM
            // 
            this.pBTM.BackColor = System.Drawing.Color.Gray;
            this.pBTM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pBTM.Controls.Add(this.bIndexOffsetViewerSaver);
            this.pBTM.Controls.Add(this.lbBladeZ2);
            this.pBTM.Controls.Add(this.lbBladeEndZ2);
            this.pBTM.Controls.Add(this.lbBladeStartZ2);
            this.pBTM.Controls.Add(this.lbBladeZ1);
            this.pBTM.Controls.Add(this.lbBladeEndZ1);
            this.pBTM.Controls.Add(this.lbBladeStartZ1);
            this.pBTM.Controls.Add(this.lbCh2_CenterOffset);
            this.pBTM.Controls.Add(this.lbCh2_Center2P);
            this.pBTM.Controls.Add(this.lbCh2_Center1P);
            this.pBTM.Controls.Add(this.lbCh2_2PointOffset);
            this.pBTM.Controls.Add(this.lbCh2_1PointOffset);
            this.pBTM.Controls.Add(this.lbCh1_CenterOffset);
            this.pBTM.Controls.Add(this.lbCh1_Center2P);
            this.pBTM.Controls.Add(this.lbCh1_Center1P);
            this.pBTM.Controls.Add(this.lbCh1_2PointOffset);
            this.pBTM.Controls.Add(this.lbCh1_1PointOffset);
            this.pBTM.Controls.Add(this.BladeZ2);
            this.pBTM.Controls.Add(this.BladeZ1);
            this.pBTM.Controls.Add(this.lbEnd);
            this.pBTM.Controls.Add(this.lbStart);
            this.pBTM.Controls.Add(this.lbOffsetCh2);
            this.pBTM.Controls.Add(this.lbOffsetCh1);
            this.pBTM.Controls.Add(this.lbCenterOffset);
            this.pBTM.Controls.Add(this.lbCenter2P);
            this.pBTM.Controls.Add(this.lbCenter1P);
            this.pBTM.Controls.Add(this.lb2PointOffset);
            this.pBTM.Controls.Add(this.lb1PointOffset);
            this.pBTM.Controls.Add(this.bIndexOffsetViewerClose);
            this.pBTM.Controls.Add(this.label3);
            this.pBTM.Controls.Add(this.label2);
            resources.ApplyResources(this.pBTM, "pBTM");
            this.pBTM.Name = "pBTM";
            // 
            // bIndexOffsetViewerSaver
            // 
            resources.ApplyResources(this.bIndexOffsetViewerSaver, "bIndexOffsetViewerSaver");
            this.bIndexOffsetViewerSaver.Name = "bIndexOffsetViewerSaver";
            this.bIndexOffsetViewerSaver.UseVisualStyleBackColor = true;
            // 
            // lbBladeZ2
            // 
            this.lbBladeZ2.BackColor = System.Drawing.Color.White;
            this.lbBladeZ2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbBladeZ2, "lbBladeZ2");
            this.lbBladeZ2.ForeColor = System.Drawing.Color.Black;
            this.lbBladeZ2.Name = "lbBladeZ2";
            // 
            // lbBladeEndZ2
            // 
            this.lbBladeEndZ2.BackColor = System.Drawing.Color.White;
            this.lbBladeEndZ2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbBladeEndZ2, "lbBladeEndZ2");
            this.lbBladeEndZ2.ForeColor = System.Drawing.Color.Black;
            this.lbBladeEndZ2.Name = "lbBladeEndZ2";
            // 
            // lbBladeStartZ2
            // 
            this.lbBladeStartZ2.BackColor = System.Drawing.Color.White;
            this.lbBladeStartZ2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbBladeStartZ2, "lbBladeStartZ2");
            this.lbBladeStartZ2.ForeColor = System.Drawing.Color.Black;
            this.lbBladeStartZ2.Name = "lbBladeStartZ2";
            // 
            // lbBladeZ1
            // 
            this.lbBladeZ1.BackColor = System.Drawing.Color.White;
            this.lbBladeZ1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbBladeZ1, "lbBladeZ1");
            this.lbBladeZ1.ForeColor = System.Drawing.Color.Black;
            this.lbBladeZ1.Name = "lbBladeZ1";
            // 
            // lbBladeEndZ1
            // 
            this.lbBladeEndZ1.BackColor = System.Drawing.Color.White;
            this.lbBladeEndZ1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbBladeEndZ1, "lbBladeEndZ1");
            this.lbBladeEndZ1.ForeColor = System.Drawing.Color.Black;
            this.lbBladeEndZ1.Name = "lbBladeEndZ1";
            // 
            // lbBladeStartZ1
            // 
            this.lbBladeStartZ1.BackColor = System.Drawing.Color.White;
            this.lbBladeStartZ1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbBladeStartZ1, "lbBladeStartZ1");
            this.lbBladeStartZ1.ForeColor = System.Drawing.Color.Black;
            this.lbBladeStartZ1.Name = "lbBladeStartZ1";
            // 
            // lbCh2_CenterOffset
            // 
            this.lbCh2_CenterOffset.BackColor = System.Drawing.Color.White;
            this.lbCh2_CenterOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh2_CenterOffset, "lbCh2_CenterOffset");
            this.lbCh2_CenterOffset.ForeColor = System.Drawing.Color.Black;
            this.lbCh2_CenterOffset.Name = "lbCh2_CenterOffset";
            // 
            // lbCh2_Center2P
            // 
            this.lbCh2_Center2P.BackColor = System.Drawing.Color.White;
            this.lbCh2_Center2P.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh2_Center2P, "lbCh2_Center2P");
            this.lbCh2_Center2P.ForeColor = System.Drawing.Color.Black;
            this.lbCh2_Center2P.Name = "lbCh2_Center2P";
            // 
            // lbCh2_Center1P
            // 
            this.lbCh2_Center1P.BackColor = System.Drawing.Color.White;
            this.lbCh2_Center1P.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh2_Center1P, "lbCh2_Center1P");
            this.lbCh2_Center1P.ForeColor = System.Drawing.Color.Black;
            this.lbCh2_Center1P.Name = "lbCh2_Center1P";
            // 
            // lbCh2_2PointOffset
            // 
            this.lbCh2_2PointOffset.BackColor = System.Drawing.Color.White;
            this.lbCh2_2PointOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh2_2PointOffset, "lbCh2_2PointOffset");
            this.lbCh2_2PointOffset.ForeColor = System.Drawing.Color.Black;
            this.lbCh2_2PointOffset.Name = "lbCh2_2PointOffset";
            // 
            // lbCh2_1PointOffset
            // 
            this.lbCh2_1PointOffset.BackColor = System.Drawing.Color.White;
            this.lbCh2_1PointOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh2_1PointOffset, "lbCh2_1PointOffset");
            this.lbCh2_1PointOffset.ForeColor = System.Drawing.Color.Black;
            this.lbCh2_1PointOffset.Name = "lbCh2_1PointOffset";
            // 
            // lbCh1_CenterOffset
            // 
            this.lbCh1_CenterOffset.BackColor = System.Drawing.Color.White;
            this.lbCh1_CenterOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh1_CenterOffset, "lbCh1_CenterOffset");
            this.lbCh1_CenterOffset.ForeColor = System.Drawing.Color.Black;
            this.lbCh1_CenterOffset.Name = "lbCh1_CenterOffset";
            // 
            // lbCh1_Center2P
            // 
            this.lbCh1_Center2P.BackColor = System.Drawing.Color.White;
            this.lbCh1_Center2P.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh1_Center2P, "lbCh1_Center2P");
            this.lbCh1_Center2P.ForeColor = System.Drawing.Color.Black;
            this.lbCh1_Center2P.Name = "lbCh1_Center2P";
            // 
            // lbCh1_Center1P
            // 
            this.lbCh1_Center1P.BackColor = System.Drawing.Color.White;
            this.lbCh1_Center1P.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh1_Center1P, "lbCh1_Center1P");
            this.lbCh1_Center1P.ForeColor = System.Drawing.Color.Black;
            this.lbCh1_Center1P.Name = "lbCh1_Center1P";
            // 
            // lbCh1_2PointOffset
            // 
            this.lbCh1_2PointOffset.BackColor = System.Drawing.Color.White;
            this.lbCh1_2PointOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh1_2PointOffset, "lbCh1_2PointOffset");
            this.lbCh1_2PointOffset.ForeColor = System.Drawing.Color.Black;
            this.lbCh1_2PointOffset.Name = "lbCh1_2PointOffset";
            // 
            // lbCh1_1PointOffset
            // 
            this.lbCh1_1PointOffset.BackColor = System.Drawing.Color.White;
            this.lbCh1_1PointOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbCh1_1PointOffset, "lbCh1_1PointOffset");
            this.lbCh1_1PointOffset.ForeColor = System.Drawing.Color.Black;
            this.lbCh1_1PointOffset.Name = "lbCh1_1PointOffset";
            // 
            // BladeZ2
            // 
            this.BladeZ2.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.BladeZ2, "BladeZ2");
            this.BladeZ2.ForeColor = System.Drawing.Color.Silver;
            this.BladeZ2.Name = "BladeZ2";
            // 
            // BladeZ1
            // 
            this.BladeZ1.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.BladeZ1, "BladeZ1");
            this.BladeZ1.ForeColor = System.Drawing.Color.Silver;
            this.BladeZ1.Name = "BladeZ1";
            // 
            // lbEnd
            // 
            this.lbEnd.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lbEnd, "lbEnd");
            this.lbEnd.ForeColor = System.Drawing.Color.Silver;
            this.lbEnd.Name = "lbEnd";
            // 
            // lbStart
            // 
            this.lbStart.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lbStart, "lbStart");
            this.lbStart.ForeColor = System.Drawing.Color.Silver;
            this.lbStart.Name = "lbStart";
            // 
            // lbOffsetCh2
            // 
            this.lbOffsetCh2.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lbOffsetCh2, "lbOffsetCh2");
            this.lbOffsetCh2.ForeColor = System.Drawing.Color.Silver;
            this.lbOffsetCh2.Name = "lbOffsetCh2";
            // 
            // lbOffsetCh1
            // 
            this.lbOffsetCh1.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lbOffsetCh1, "lbOffsetCh1");
            this.lbOffsetCh1.ForeColor = System.Drawing.Color.Silver;
            this.lbOffsetCh1.Name = "lbOffsetCh1";
            // 
            // lbCenterOffset
            // 
            this.lbCenterOffset.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lbCenterOffset, "lbCenterOffset");
            this.lbCenterOffset.ForeColor = System.Drawing.Color.Silver;
            this.lbCenterOffset.Name = "lbCenterOffset";
            // 
            // lbCenter2P
            // 
            this.lbCenter2P.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lbCenter2P, "lbCenter2P");
            this.lbCenter2P.ForeColor = System.Drawing.Color.Silver;
            this.lbCenter2P.Name = "lbCenter2P";
            // 
            // lbCenter1P
            // 
            this.lbCenter1P.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lbCenter1P, "lbCenter1P");
            this.lbCenter1P.ForeColor = System.Drawing.Color.Silver;
            this.lbCenter1P.Name = "lbCenter1P";
            // 
            // lb2PointOffset
            // 
            this.lb2PointOffset.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lb2PointOffset, "lb2PointOffset");
            this.lb2PointOffset.ForeColor = System.Drawing.Color.Silver;
            this.lb2PointOffset.Name = "lb2PointOffset";
            // 
            // lb1PointOffset
            // 
            this.lb1PointOffset.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.lb1PointOffset, "lb1PointOffset");
            this.lb1PointOffset.ForeColor = System.Drawing.Color.Silver;
            this.lb1PointOffset.Name = "lb1PointOffset";
            // 
            // bIndexOffsetViewerClose
            // 
            resources.ApplyResources(this.bIndexOffsetViewerClose, "bIndexOffsetViewerClose");
            this.bIndexOffsetViewerClose.Name = "bIndexOffsetViewerClose";
            this.bIndexOffsetViewerClose.UseVisualStyleBackColor = true;
            this.bIndexOffsetViewerClose.Click += new System.EventHandler(this.bIndexOffsetVewerClose_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Name = "label3";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // pIndexOffset
            // 
            this.pIndexOffset.Controls.Add(this.dgvIndexOffset);
            resources.ApplyResources(this.pIndexOffset, "pIndexOffset");
            this.pIndexOffset.Name = "pIndexOffset";
            // 
            // dgvIndexOffset
            // 
            this.dgvIndexOffset.AllowUserToAddRows = false;
            this.dgvIndexOffset.AllowUserToDeleteRows = false;
            this.dgvIndexOffset.AllowUserToResizeColumns = false;
            this.dgvIndexOffset.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvIndexOffset.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgvIndexOffset, "dgvIndexOffset");
            this.dgvIndexOffset.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvIndexOffset.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvIndexOffset.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvIndexOffset.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7});
            this.dgvIndexOffset.GridColor = System.Drawing.Color.Silver;
            this.dgvIndexOffset.MultiSelect = false;
            this.dgvIndexOffset.Name = "dgvIndexOffset";
            this.dgvIndexOffset.ReadOnly = true;
            this.dgvIndexOffset.RowHeadersVisible = false;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvIndexOffset.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvIndexOffset.RowTemplate.Height = 23;
            this.dgvIndexOffset.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIndexOffset.ShowCellErrors = false;
            this.dgvIndexOffset.ShowEditingIcon = false;
            this.dgvIndexOffset.ShowRowErrors = false;
            this.dgvIndexOffset.StandardTab = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn5, "dataGridViewTextBoxColumn5");
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.dataGridViewTextBoxColumn8, "dataGridViewTextBoxColumn8");
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn9
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn9, "dataGridViewTextBoxColumn9");
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn10.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.dataGridViewTextBoxColumn10, "dataGridViewTextBoxColumn10");
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.dataGridViewTextBoxColumn11, "dataGridViewTextBoxColumn11");
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn12
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn12, "dataGridViewTextBoxColumn12");
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            this.dataGridViewTextBoxColumn12.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column1
            // 
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            resources.ApplyResources(this.Column2, "Column2");
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            resources.ApplyResources(this.Column3, "Column3");
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            resources.ApplyResources(this.Column4, "Column4");
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            resources.ApplyResources(this.Column5, "Column5");
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column6
            // 
            resources.ApplyResources(this.Column6, "Column6");
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            resources.ApplyResources(this.Column7, "Column7");
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // pTop
            // 
            this.pTop.Controls.Add(this.label1);
            resources.ApplyResources(this.pTop, "pTop");
            this.pTop.Name = "pTop";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Name = "label1";
            // 
            // PNL_SW
            // 
            this.PNL_SW.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.PNL_SW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNL_SW.Controls.Add(this.lbRunDown);
            this.PNL_SW.Controls.Add(this.lbRunDownInfoCount);
            this.PNL_SW.Controls.Add(this.lbOLDMCSW);
            this.PNL_SW.Controls.Add(this.lbMCSW);
            this.PNL_SW.Controls.Add(this.swLogIn);
            this.PNL_SW.Controls.Add(this.swSet);
            this.PNL_SW.Controls.Add(this.swAuto);
            this.PNL_SW.Controls.Add(this.swMotionSet);
            this.PNL_SW.Controls.Add(this.swError);
            this.PNL_SW.Controls.Add(this.swLogOut);
            this.PNL_SW.Controls.Add(this.swDEVICE);
            this.PNL_SW.Controls.Add(this.swOPERATOR);
            this.PNL_SW.Controls.Add(this.swManual);
            resources.ApplyResources(this.PNL_SW, "PNL_SW");
            this.PNL_SW.Name = "PNL_SW";
            // 
            // lbRunDown
            // 
            this.lbRunDown.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.lbRunDown, "lbRunDown");
            this.lbRunDown.ForeColor = System.Drawing.Color.Yellow;
            this.lbRunDown.Name = "lbRunDown";
            // 
            // lbRunDownInfoCount
            // 
            this.lbRunDownInfoCount.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbRunDownInfoCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            resources.ApplyResources(this.lbRunDownInfoCount, "lbRunDownInfoCount");
            this.lbRunDownInfoCount.Name = "lbRunDownInfoCount";
            // 
            // lbOLDMCSW
            // 
            resources.ApplyResources(this.lbOLDMCSW, "lbOLDMCSW");
            this.lbOLDMCSW.Name = "lbOLDMCSW";
            // 
            // lbMCSW
            // 
            resources.ApplyResources(this.lbMCSW, "lbMCSW");
            this.lbMCSW.Name = "lbMCSW";
            // 
            // swLogIn
            // 
            this.swLogIn.BackColor = System.Drawing.Color.LightSkyBlue;
            resources.ApplyResources(this.swLogIn, "swLogIn");
            this.swLogIn.ForeColor = System.Drawing.Color.Black;
            this.swLogIn.Name = "swLogIn";
            this.swLogIn.UseVisualStyleBackColor = false;
            this.swLogIn.Click += new System.EventHandler(this.swMAINOPPANEL_CLICK);
            // 
            // SPC
            // 
            this.SPC.Interval = 999;
            this.SPC.Tick += new System.EventHandler(this.SPC_Tick);
            // 
            // statusThread
            // 
            resources.ApplyResources(this.statusThread, "statusThread");
            this.statusThread.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Th0,
            this.Th1,
            this.Th2,
            this.Th3,
            this.Th4,
            this.Th5,
            this.Th6,
            this.Th7});
            this.statusThread.Name = "statusThread";
            // 
            // Th0
            // 
            resources.ApplyResources(this.Th0, "Th0");
            this.Th0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th0.Name = "Th0";
            // 
            // Th1
            // 
            resources.ApplyResources(this.Th1, "Th1");
            this.Th1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th1.Name = "Th1";
            // 
            // Th2
            // 
            resources.ApplyResources(this.Th2, "Th2");
            this.Th2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th2.Name = "Th2";
            // 
            // Th3
            // 
            resources.ApplyResources(this.Th3, "Th3");
            this.Th3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th3.Name = "Th3";
            // 
            // Th4
            // 
            resources.ApplyResources(this.Th4, "Th4");
            this.Th4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th4.Name = "Th4";
            // 
            // Th5
            // 
            resources.ApplyResources(this.Th5, "Th5");
            this.Th5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th5.Name = "Th5";
            // 
            // Th6
            // 
            resources.ApplyResources(this.Th6, "Th6");
            this.Th6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th6.Name = "Th6";
            // 
            // Th7
            // 
            resources.ApplyResources(this.Th7, "Th7");
            this.Th7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Th7.Name = "Th7";
            // 
            // FRMMain
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(95)))), ((int)(((byte)(95)))));
            this.ControlBox = false;
            this.Controls.Add(this.statusThread);
            this.Controls.Add(this.PNL_SW);
            this.Controls.Add(this.pClientView);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "FRMMain";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FRMMain_FormClosing);
            this.Load += new System.EventHandler(this.FRMMain_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pClientView.ResumeLayout(false);
            this.pLotWorkInfomation.ResumeLayout(false);
            this.pBTM.ResumeLayout(false);
            this.pIndexOffset.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIndexOffset)).EndInit();
            this.pTop.ResumeLayout(false);
            this.PNL_SW.ResumeLayout(false);
            this.PNL_SW.PerformLayout();
            this.statusThread.ResumeLayout(false);
            this.statusThread.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button swSet;
        internal System.Windows.Forms.Button swMotionSet;
        internal System.Windows.Forms.Button swOPERATOR;
        internal System.Windows.Forms.Button swDEVICE;
        internal System.Windows.Forms.Button swIO;
        internal System.Windows.Forms.Button swError;
        internal System.Windows.Forms.Button swManual;
        internal System.Windows.Forms.Button swAuto;
        internal System.Windows.Forms.Button swLogOut;
        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.Label lblLOGIN;
        internal System.Windows.Forms.Label lbContact;
        internal System.Windows.Forms.Panel pnlTowerG;
        internal System.Windows.Forms.Panel pnlTowerY;
        internal System.Windows.Forms.Panel pblTowerR;
        internal System.Windows.Forms.Label editGroup;
        internal System.Windows.Forms.Label editErrName;
        internal System.Windows.Forms.Label editErrCode;
        internal System.Windows.Forms.Label lbErrLanguage;
        internal System.Windows.Forms.Label lbl_CurrentRecipe;
        internal System.Windows.Forms.Label editRecipe;
        internal System.Windows.Forms.Button swSPINDLE_ZUP;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Panel pnlLOGO;
        internal System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Label lblComSP2;
        private System.Windows.Forms.Label lblComSP1;
        internal System.IO.Ports.SerialPort spSpindle1;
        internal System.IO.Ports.SerialPort spSpindle2;
        internal System.Windows.Forms.Timer tmrRealTime;
        private System.Windows.Forms.Label lblSp2Com;
        private System.Windows.Forms.Label lblSp1Com;
        private System.Windows.Forms.Label lblMCName;
        private System.Windows.Forms.Label lbTCom;
        private System.Windows.Forms.Panel pClientView;
        private System.Windows.Forms.Button BTN_SENSOR;
        public System.Windows.Forms.Panel PNL_SW;
        internal System.Windows.Forms.Button swReset;
        private System.Windows.Forms.Timer SPC;
        private System.Windows.Forms.Button swLogIn;
        internal System.Windows.Forms.TextBox editStatus;
        private System.Windows.Forms.Label lbRunManual;
        private System.Windows.Forms.Label lbLeakSensing;
        private System.Windows.Forms.StatusStrip statusThread;
        private System.Windows.Forms.ToolStripStatusLabel Th0;
        private System.Windows.Forms.ToolStripStatusLabel Th1;
        private System.Windows.Forms.ToolStripStatusLabel Th2;
        private System.Windows.Forms.ToolStripStatusLabel Th3;
        private System.Windows.Forms.ToolStripStatusLabel Th4;
        private System.Windows.Forms.ToolStripStatusLabel Th5;
        private System.Windows.Forms.ToolStripStatusLabel Th6;
        private System.Windows.Forms.ToolStripStatusLabel Th7;
        private System.Windows.Forms.Label lbMCSW;
        private System.Windows.Forms.Label lbOLDMCSW;
        private System.Windows.Forms.Label LBL_ToSTOP;
        private System.Windows.Forms.Panel pLotWorkInfomation;
        internal System.Windows.Forms.DataGridView dgvIndexOffset;
        private System.Windows.Forms.Panel pTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pBTM;
        private System.Windows.Forms.Panel pIndexOffset;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.Button bIndexOffsetViewerClose;
        private System.Windows.Forms.Label lbOffsetCh2;
        private System.Windows.Forms.Label lbOffsetCh1;
        private System.Windows.Forms.Label lbCenterOffset;
        private System.Windows.Forms.Label lbCenter2P;
        private System.Windows.Forms.Label lbCenter1P;
        private System.Windows.Forms.Label lb2PointOffset;
        private System.Windows.Forms.Label lb1PointOffset;
        private System.Windows.Forms.Label BladeZ2;
        private System.Windows.Forms.Label BladeZ1;
        private System.Windows.Forms.Label lbEnd;
        private System.Windows.Forms.Label lbStart;
        private System.Windows.Forms.Label lbCh2_CenterOffset;
        private System.Windows.Forms.Label lbCh2_Center2P;
        private System.Windows.Forms.Label lbCh2_Center1P;
        private System.Windows.Forms.Label lbCh2_2PointOffset;
        private System.Windows.Forms.Label lbCh2_1PointOffset;
        private System.Windows.Forms.Label lbCh1_CenterOffset;
        private System.Windows.Forms.Label lbCh1_Center2P;
        private System.Windows.Forms.Label lbCh1_Center1P;
        private System.Windows.Forms.Label lbCh1_2PointOffset;
        private System.Windows.Forms.Label lbCh1_1PointOffset;
        private System.Windows.Forms.Label lbBladeZ2;
        private System.Windows.Forms.Label lbBladeEndZ2;
        private System.Windows.Forms.Label lbBladeStartZ2;
        private System.Windows.Forms.Label lbBladeZ1;
        private System.Windows.Forms.Label lbBladeEndZ1;
        private System.Windows.Forms.Label lbBladeStartZ1;
        public System.Windows.Forms.Button bIndexOffsetViewerSaver;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.Label lbRemoteControl;
        private System.Windows.Forms.Label lbRunDown;
        private System.Windows.Forms.Label lbRunDownInfoCount;
    }
}

