namespace LIB_.SubFROMLib
{
    partial class MTSelect
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MTSelect));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gbxMT = new System.Windows.Forms.GroupBox();
            this.lblRefHalfPos = new System.Windows.Forms.Label();
            this.lblRefPos = new System.Windows.Forms.Label();
            this.btnSetRef = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnAlarmClear = new System.Windows.Forms.Button();
            this.btnSvOn = new System.Windows.Forms.Button();
            this.lbHomeSts = new System.Windows.Forms.Label();
            this.cbJogSpd = new System.Windows.Forms.ComboBox();
            this.btnJogCCW = new System.Windows.Forms.Button();
            this.btnJogCW = new System.Windows.Forms.Button();
            this.GBX_INC = new System.Windows.Forms.GroupBox();
            this.txtIncPitch = new System.Windows.Forms.TextBox();
            this.CHK_USE_INC = new System.Windows.Forms.CheckBox();
            this.lbUNIT_3 = new System.Windows.Forms.Label();
            this.lbUNIT_2 = new System.Windows.Forms.Label();
            this.txtGap = new System.Windows.Forms.TextBox();
            this.lbGAP = new System.Windows.Forms.Label();
            this.lbUNIT_1 = new System.Windows.Forms.Label();
            this.lbUNIT_0 = new System.Windows.Forms.Label();
            this.lbENC = new System.Windows.Forms.Label();
            this.lbCMD = new System.Windows.Forms.Label();
            this.txtEnc = new System.Windows.Forms.TextBox();
            this.txtCmd = new System.Windows.Forms.TextBox();
            this.lblAlarm = new System.Windows.Forms.Label();
            this.lblBusy = new System.Windows.Forms.Label();
            this.lblLimitP = new System.Windows.Forms.Label();
            this.lblOrg = new System.Windows.Forms.Label();
            this.lblLimitN = new System.Windows.Forms.Label();
            this.gridSelect = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pPANEL = new System.Windows.Forms.Panel();
            this.btnGROUP_4 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnGROUP_3 = new System.Windows.Forms.Button();
            this.btnGROUP_2 = new System.Windows.Forms.Button();
            this.btnGROUP_1 = new System.Windows.Forms.Button();
            this.btnGROUP_0 = new System.Windows.Forms.Button();
            this.ArrowImageList = new System.Windows.Forms.ImageList(this.components);
            this.tmrMTSELECT = new System.Windows.Forms.Timer(this.components);
            this.gbxMT.SuspendLayout();
            this.GBX_INC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSelect)).BeginInit();
            this.pPANEL.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbxMT
            // 
            this.gbxMT.Controls.Add(this.lblRefHalfPos);
            this.gbxMT.Controls.Add(this.lblRefPos);
            this.gbxMT.Controls.Add(this.btnSetRef);
            this.gbxMT.Controls.Add(this.btnStop);
            this.gbxMT.Controls.Add(this.btnHome);
            this.gbxMT.Controls.Add(this.btnAlarmClear);
            this.gbxMT.Controls.Add(this.btnSvOn);
            this.gbxMT.Controls.Add(this.lbHomeSts);
            this.gbxMT.Controls.Add(this.cbJogSpd);
            this.gbxMT.Controls.Add(this.btnJogCCW);
            this.gbxMT.Controls.Add(this.btnJogCW);
            this.gbxMT.Controls.Add(this.GBX_INC);
            this.gbxMT.Controls.Add(this.lbUNIT_2);
            this.gbxMT.Controls.Add(this.txtGap);
            this.gbxMT.Controls.Add(this.lbGAP);
            this.gbxMT.Controls.Add(this.lbUNIT_1);
            this.gbxMT.Controls.Add(this.lbUNIT_0);
            this.gbxMT.Controls.Add(this.lbENC);
            this.gbxMT.Controls.Add(this.lbCMD);
            this.gbxMT.Controls.Add(this.txtEnc);
            this.gbxMT.Controls.Add(this.txtCmd);
            this.gbxMT.Controls.Add(this.lblAlarm);
            this.gbxMT.Controls.Add(this.lblBusy);
            this.gbxMT.Controls.Add(this.lblLimitP);
            this.gbxMT.Controls.Add(this.lblOrg);
            this.gbxMT.Controls.Add(this.lblLimitN);
            this.gbxMT.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxMT.ForeColor = System.Drawing.Color.Black;
            this.gbxMT.Location = new System.Drawing.Point(3, 1);
            this.gbxMT.Name = "gbxMT";
            this.gbxMT.Size = new System.Drawing.Size(379, 148);
            this.gbxMT.TabIndex = 3;
            this.gbxMT.TabStop = false;
            this.gbxMT.Text = "-----------------------SELECT MOTOR NAME-----------------------";
            // 
            // lblRefHalfPos
            // 
            this.lblRefHalfPos.BackColor = System.Drawing.Color.White;
            this.lblRefHalfPos.Font = new System.Drawing.Font("굴림체", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRefHalfPos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblRefHalfPos.Location = new System.Drawing.Point(293, 76);
            this.lblRefHalfPos.Name = "lblRefHalfPos";
            this.lblRefHalfPos.Size = new System.Drawing.Size(53, 19);
            this.lblRefHalfPos.TabIndex = 1269;
            this.lblRefHalfPos.Tag = "MC";
            this.lblRefHalfPos.Text = "9999.999";
            this.lblRefHalfPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRefPos
            // 
            this.lblRefPos.BackColor = System.Drawing.Color.White;
            this.lblRefPos.Font = new System.Drawing.Font("굴림체", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRefPos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblRefPos.Location = new System.Drawing.Point(237, 76);
            this.lblRefPos.Name = "lblRefPos";
            this.lblRefPos.Size = new System.Drawing.Size(54, 19);
            this.lblRefPos.TabIndex = 1268;
            this.lblRefPos.Tag = "MC";
            this.lblRefPos.Text = "9999.999";
            this.lblRefPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSetRef
            // 
            this.btnSetRef.BackColor = System.Drawing.Color.White;
            this.btnSetRef.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetRef.Location = new System.Drawing.Point(347, 73);
            this.btnSetRef.Name = "btnSetRef";
            this.btnSetRef.Size = new System.Drawing.Size(33, 22);
            this.btnSetRef.TabIndex = 1267;
            this.btnSetRef.Tag = "0,0";
            this.btnSetRef.Text = "SET";
            this.btnSetRef.UseVisualStyleBackColor = false;
            this.btnSetRef.Click += new System.EventHandler(this.SetRef_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.White;
            this.btnStop.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.ForeColor = System.Drawing.Color.Black;
            this.btnStop.Location = new System.Drawing.Point(178, 32);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(58, 44);
            this.btnStop.TabIndex = 842;
            this.btnStop.Tag = "16";
            this.btnStop.Text = "SV.STOP";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.MT_CLICK);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.White;
            this.btnHome.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.Color.Black;
            this.btnHome.Location = new System.Drawing.Point(120, 32);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(58, 44);
            this.btnHome.TabIndex = 832;
            this.btnHome.Tag = "16";
            this.btnHome.Text = "HOME";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.MT_CLICK);
            // 
            // btnAlarmClear
            // 
            this.btnAlarmClear.BackColor = System.Drawing.Color.White;
            this.btnAlarmClear.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlarmClear.ForeColor = System.Drawing.Color.Black;
            this.btnAlarmClear.Location = new System.Drawing.Point(62, 32);
            this.btnAlarmClear.Name = "btnAlarmClear";
            this.btnAlarmClear.Size = new System.Drawing.Size(58, 44);
            this.btnAlarmClear.TabIndex = 831;
            this.btnAlarmClear.Tag = "16";
            this.btnAlarmClear.Text = "AL CLR";
            this.btnAlarmClear.UseVisualStyleBackColor = false;
            this.btnAlarmClear.Click += new System.EventHandler(this.MT_CLICK);
            // 
            // btnSvOn
            // 
            this.btnSvOn.BackColor = System.Drawing.Color.White;
            this.btnSvOn.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSvOn.ForeColor = System.Drawing.Color.Black;
            this.btnSvOn.Location = new System.Drawing.Point(2, 32);
            this.btnSvOn.Name = "btnSvOn";
            this.btnSvOn.Size = new System.Drawing.Size(60, 44);
            this.btnSvOn.TabIndex = 830;
            this.btnSvOn.Tag = "16";
            this.btnSvOn.Text = "SVON";
            this.btnSvOn.UseVisualStyleBackColor = false;
            this.btnSvOn.Click += new System.EventHandler(this.MT_CLICK);
            // 
            // lbHomeSts
            // 
            this.lbHomeSts.AutoSize = true;
            this.lbHomeSts.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHomeSts.Location = new System.Drawing.Point(87, 117);
            this.lbHomeSts.Name = "lbHomeSts";
            this.lbHomeSts.Size = new System.Drawing.Size(53, 13);
            this.lbHomeSts.TabIndex = 868;
            this.lbHomeSts.Text = "HOME OK";
            this.lbHomeSts.Visible = false;
            // 
            // cbJogSpd
            // 
            this.cbJogSpd.BackColor = System.Drawing.Color.Red;
            this.cbJogSpd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbJogSpd.Font = new System.Drawing.Font("Segoe UI Symbol", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbJogSpd.ForeColor = System.Drawing.Color.White;
            this.cbJogSpd.FormattingEnabled = true;
            this.cbJogSpd.Items.AddRange(new object[] {
            "0.01",
            "0.05",
            "0.1",
            "0.5",
            "1",
            "5",
            "10",
            "30",
            "70",
            "100"});
            this.cbJogSpd.Location = new System.Drawing.Point(80, 79);
            this.cbJogSpd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbJogSpd.Name = "cbJogSpd";
            this.cbJogSpd.Size = new System.Drawing.Size(77, 29);
            this.cbJogSpd.TabIndex = 867;
            this.cbJogSpd.Text = "0.1";
            // 
            // btnJogCCW
            // 
            this.btnJogCCW.BackColor = System.Drawing.Color.White;
            this.btnJogCCW.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogCCW.ForeColor = System.Drawing.Color.Black;
            this.btnJogCCW.Image = ((System.Drawing.Image)(resources.GetObject("btnJogCCW.Image")));
            this.btnJogCCW.Location = new System.Drawing.Point(3, 77);
            this.btnJogCCW.Name = "btnJogCCW";
            this.btnJogCCW.Size = new System.Drawing.Size(75, 61);
            this.btnJogCCW.TabIndex = 866;
            this.btnJogCCW.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnJogCCW.UseVisualStyleBackColor = false;
            this.btnJogCCW.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_JOG_CCW_MOUSE_DOWN);
            this.btnJogCCW.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_JOG_UP_MOUSE_UP);
            // 
            // btnJogCW
            // 
            this.btnJogCW.BackColor = System.Drawing.Color.White;
            this.btnJogCW.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogCW.ForeColor = System.Drawing.Color.Black;
            this.btnJogCW.Image = ((System.Drawing.Image)(resources.GetObject("btnJogCW.Image")));
            this.btnJogCW.Location = new System.Drawing.Point(159, 77);
            this.btnJogCW.Name = "btnJogCW";
            this.btnJogCW.Size = new System.Drawing.Size(76, 61);
            this.btnJogCW.TabIndex = 865;
            this.btnJogCW.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnJogCW.UseVisualStyleBackColor = false;
            this.btnJogCW.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_JOG_CW_MOUSE_DOWN);
            this.btnJogCW.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_JOG_UP_MOUSE_UP);
            // 
            // GBX_INC
            // 
            this.GBX_INC.Controls.Add(this.txtIncPitch);
            this.GBX_INC.Controls.Add(this.CHK_USE_INC);
            this.GBX_INC.Controls.Add(this.lbUNIT_3);
            this.GBX_INC.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.GBX_INC.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBX_INC.ForeColor = System.Drawing.Color.Black;
            this.GBX_INC.Location = new System.Drawing.Point(239, 99);
            this.GBX_INC.Name = "GBX_INC";
            this.GBX_INC.Size = new System.Drawing.Size(109, 48);
            this.GBX_INC.TabIndex = 1;
            this.GBX_INC.TabStop = false;
            // 
            // txtIncPitch
            // 
            this.txtIncPitch.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIncPitch.Location = new System.Drawing.Point(2, 25);
            this.txtIncPitch.Name = "txtIncPitch";
            this.txtIncPitch.Size = new System.Drawing.Size(81, 22);
            this.txtIncPitch.TabIndex = 843;
            this.txtIncPitch.Text = "0.1";
            this.txtIncPitch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // CHK_USE_INC
            // 
            this.CHK_USE_INC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.CHK_USE_INC.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CHK_USE_INC.ForeColor = System.Drawing.Color.Red;
            this.CHK_USE_INC.Location = new System.Drawing.Point(0, 1);
            this.CHK_USE_INC.Name = "CHK_USE_INC";
            this.CHK_USE_INC.Padding = new System.Windows.Forms.Padding(5, 0, 2, 0);
            this.CHK_USE_INC.Size = new System.Drawing.Size(107, 23);
            this.CHK_USE_INC.TabIndex = 0;
            this.CHK_USE_INC.Text = "USE  INC MOVE";
            this.CHK_USE_INC.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CHK_USE_INC.UseVisualStyleBackColor = false;
            // 
            // lbUNIT_3
            // 
            this.lbUNIT_3.AutoSize = true;
            this.lbUNIT_3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUNIT_3.Location = new System.Drawing.Point(83, 31);
            this.lbUNIT_3.Name = "lbUNIT_3";
            this.lbUNIT_3.Size = new System.Drawing.Size(23, 13);
            this.lbUNIT_3.TabIndex = 842;
            this.lbUNIT_3.Text = "mm";
            // 
            // lbUNIT_2
            // 
            this.lbUNIT_2.AutoSize = true;
            this.lbUNIT_2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUNIT_2.Location = new System.Drawing.Point(350, 55);
            this.lbUNIT_2.Name = "lbUNIT_2";
            this.lbUNIT_2.Size = new System.Drawing.Size(23, 13);
            this.lbUNIT_2.TabIndex = 841;
            this.lbUNIT_2.Text = "mm";
            // 
            // txtGap
            // 
            this.txtGap.BackColor = System.Drawing.Color.Black;
            this.txtGap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGap.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGap.ForeColor = System.Drawing.Color.Red;
            this.txtGap.Location = new System.Drawing.Point(268, 53);
            this.txtGap.Name = "txtGap";
            this.txtGap.Size = new System.Drawing.Size(80, 21);
            this.txtGap.TabIndex = 840;
            this.txtGap.Text = "-123.456";
            this.txtGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbGAP
            // 
            this.lbGAP.AutoSize = true;
            this.lbGAP.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGAP.Location = new System.Drawing.Point(237, 55);
            this.lbGAP.Name = "lbGAP";
            this.lbGAP.Size = new System.Drawing.Size(27, 13);
            this.lbGAP.TabIndex = 839;
            this.lbGAP.Text = "GAP";
            // 
            // lbUNIT_1
            // 
            this.lbUNIT_1.AutoSize = true;
            this.lbUNIT_1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUNIT_1.Location = new System.Drawing.Point(350, 36);
            this.lbUNIT_1.Name = "lbUNIT_1";
            this.lbUNIT_1.Size = new System.Drawing.Size(23, 13);
            this.lbUNIT_1.TabIndex = 838;
            this.lbUNIT_1.Text = "mm";
            // 
            // lbUNIT_0
            // 
            this.lbUNIT_0.AutoSize = true;
            this.lbUNIT_0.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUNIT_0.Location = new System.Drawing.Point(350, 18);
            this.lbUNIT_0.Name = "lbUNIT_0";
            this.lbUNIT_0.Size = new System.Drawing.Size(23, 13);
            this.lbUNIT_0.TabIndex = 837;
            this.lbUNIT_0.Text = "mm";
            // 
            // lbENC
            // 
            this.lbENC.AutoSize = true;
            this.lbENC.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbENC.Location = new System.Drawing.Point(237, 35);
            this.lbENC.Name = "lbENC";
            this.lbENC.Size = new System.Drawing.Size(27, 13);
            this.lbENC.TabIndex = 836;
            this.lbENC.Text = "ENC";
            // 
            // lbCMD
            // 
            this.lbCMD.AutoSize = true;
            this.lbCMD.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCMD.Location = new System.Drawing.Point(237, 15);
            this.lbCMD.Name = "lbCMD";
            this.lbCMD.Size = new System.Drawing.Size(29, 13);
            this.lbCMD.TabIndex = 835;
            this.lbCMD.Text = "CMD";
            // 
            // txtEnc
            // 
            this.txtEnc.BackColor = System.Drawing.Color.Black;
            this.txtEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEnc.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEnc.ForeColor = System.Drawing.Color.Lime;
            this.txtEnc.Location = new System.Drawing.Point(268, 33);
            this.txtEnc.Name = "txtEnc";
            this.txtEnc.Size = new System.Drawing.Size(80, 21);
            this.txtEnc.TabIndex = 834;
            this.txtEnc.Text = "-123.456";
            this.txtEnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCmd
            // 
            this.txtCmd.BackColor = System.Drawing.Color.Black;
            this.txtCmd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCmd.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCmd.ForeColor = System.Drawing.Color.Lime;
            this.txtCmd.Location = new System.Drawing.Point(268, 13);
            this.txtCmd.Name = "txtCmd";
            this.txtCmd.Size = new System.Drawing.Size(80, 21);
            this.txtCmd.TabIndex = 833;
            this.txtCmd.Text = "-123.456";
            this.txtCmd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblAlarm
            // 
            this.lblAlarm.BackColor = System.Drawing.Color.Maroon;
            this.lblAlarm.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlarm.ForeColor = System.Drawing.Color.White;
            this.lblAlarm.Location = new System.Drawing.Point(190, 14);
            this.lblAlarm.Name = "lblAlarm";
            this.lblAlarm.Size = new System.Drawing.Size(45, 18);
            this.lblAlarm.TabIndex = 829;
            this.lblAlarm.Tag = "24";
            this.lblAlarm.Text = "ALARM";
            this.lblAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBusy
            // 
            this.lblBusy.BackColor = System.Drawing.Color.Lime;
            this.lblBusy.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBusy.ForeColor = System.Drawing.Color.White;
            this.lblBusy.Location = new System.Drawing.Point(143, 14);
            this.lblBusy.Name = "lblBusy";
            this.lblBusy.Size = new System.Drawing.Size(45, 18);
            this.lblBusy.TabIndex = 828;
            this.lblBusy.Tag = "24";
            this.lblBusy.Text = "BUSY";
            this.lblBusy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLimitP
            // 
            this.lblLimitP.BackColor = System.Drawing.Color.Maroon;
            this.lblLimitP.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLimitP.ForeColor = System.Drawing.Color.White;
            this.lblLimitP.Location = new System.Drawing.Point(96, 14);
            this.lblLimitP.Name = "lblLimitP";
            this.lblLimitP.Size = new System.Drawing.Size(45, 18);
            this.lblLimitP.TabIndex = 827;
            this.lblLimitP.Tag = "24";
            this.lblLimitP.Text = "+ LIMIT";
            this.lblLimitP.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrg
            // 
            this.lblOrg.BackColor = System.Drawing.Color.DarkGreen;
            this.lblOrg.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrg.ForeColor = System.Drawing.Color.White;
            this.lblOrg.Location = new System.Drawing.Point(50, 14);
            this.lblOrg.Name = "lblOrg";
            this.lblOrg.Size = new System.Drawing.Size(45, 18);
            this.lblOrg.TabIndex = 826;
            this.lblOrg.Tag = "24";
            this.lblOrg.Text = "ORG";
            this.lblOrg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLimitN
            // 
            this.lblLimitN.BackColor = System.Drawing.Color.Red;
            this.lblLimitN.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLimitN.ForeColor = System.Drawing.Color.White;
            this.lblLimitN.Location = new System.Drawing.Point(4, 14);
            this.lblLimitN.Name = "lblLimitN";
            this.lblLimitN.Size = new System.Drawing.Size(45, 18);
            this.lblLimitN.TabIndex = 825;
            this.lblLimitN.Tag = "24";
            this.lblLimitN.Text = "- LIMIT";
            this.lblLimitN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gridSelect
            // 
            this.gridSelect.AllowUserToAddRows = false;
            this.gridSelect.AllowUserToDeleteRows = false;
            this.gridSelect.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridSelect.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridSelect.ColumnHeadersHeight = 30;
            this.gridSelect.ColumnHeadersVisible = false;
            this.gridSelect.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridSelect.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridSelect.GridColor = System.Drawing.Color.Silver;
            this.gridSelect.Location = new System.Drawing.Point(114, 152);
            this.gridSelect.Name = "gridSelect";
            this.gridSelect.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridSelect.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridSelect.RowHeadersVisible = false;
            this.gridSelect.RowHeadersWidth = 35;
            this.gridSelect.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            this.gridSelect.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.gridSelect.RowTemplate.Height = 23;
            this.gridSelect.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.gridSelect.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.gridSelect.Size = new System.Drawing.Size(270, 319);
            this.gridSelect.TabIndex = 826;
            this.gridSelect.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Select_CellClick);
            this.gridSelect.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Select_CellDoubleClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "MOTOR";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 350;
            // 
            // pPANEL
            // 
            this.pPANEL.BackColor = System.Drawing.Color.Silver;
            this.pPANEL.Controls.Add(this.btnGROUP_4);
            this.pPANEL.Controls.Add(this.btnClose);
            this.pPANEL.Controls.Add(this.btnGROUP_3);
            this.pPANEL.Controls.Add(this.btnGROUP_2);
            this.pPANEL.Controls.Add(this.btnGROUP_1);
            this.pPANEL.Controls.Add(this.btnGROUP_0);
            this.pPANEL.ForeColor = System.Drawing.Color.Black;
            this.pPANEL.Location = new System.Drawing.Point(1, 153);
            this.pPANEL.Name = "pPANEL";
            this.pPANEL.Size = new System.Drawing.Size(110, 318);
            this.pPANEL.TabIndex = 827;
            // 
            // btnGROUP_4
            // 
            this.btnGROUP_4.BackColor = System.Drawing.Color.DarkGray;
            this.btnGROUP_4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGROUP_4.Location = new System.Drawing.Point(2, 210);
            this.btnGROUP_4.Name = "btnGROUP_4";
            this.btnGROUP_4.Size = new System.Drawing.Size(106, 52);
            this.btnGROUP_4.TabIndex = 4;
            this.btnGROUP_4.Tag = "4";
            this.btnGROUP_4.Text = "GROUP 4";
            this.btnGROUP_4.UseVisualStyleBackColor = false;
            this.btnGROUP_4.Click += new System.EventHandler(this.MT_GROUP_CLICK);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(2, 261);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnClose.Size = new System.Drawing.Size(106, 55);
            this.btnClose.TabIndex = 828;
            this.btnClose.Text = "CLOSE";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnGROUP_3
            // 
            this.btnGROUP_3.BackColor = System.Drawing.Color.DarkGray;
            this.btnGROUP_3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGROUP_3.Location = new System.Drawing.Point(2, 158);
            this.btnGROUP_3.Name = "btnGROUP_3";
            this.btnGROUP_3.Size = new System.Drawing.Size(106, 52);
            this.btnGROUP_3.TabIndex = 3;
            this.btnGROUP_3.Tag = "3";
            this.btnGROUP_3.Text = "GROUP 3";
            this.btnGROUP_3.UseVisualStyleBackColor = false;
            this.btnGROUP_3.Click += new System.EventHandler(this.MT_GROUP_CLICK);
            // 
            // btnGROUP_2
            // 
            this.btnGROUP_2.BackColor = System.Drawing.Color.DarkGray;
            this.btnGROUP_2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGROUP_2.Location = new System.Drawing.Point(2, 106);
            this.btnGROUP_2.Name = "btnGROUP_2";
            this.btnGROUP_2.Size = new System.Drawing.Size(106, 52);
            this.btnGROUP_2.TabIndex = 2;
            this.btnGROUP_2.Tag = "2";
            this.btnGROUP_2.Text = "GROUP 2";
            this.btnGROUP_2.UseVisualStyleBackColor = false;
            this.btnGROUP_2.Click += new System.EventHandler(this.MT_GROUP_CLICK);
            // 
            // btnGROUP_1
            // 
            this.btnGROUP_1.BackColor = System.Drawing.Color.DarkGray;
            this.btnGROUP_1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGROUP_1.Location = new System.Drawing.Point(2, 54);
            this.btnGROUP_1.Name = "btnGROUP_1";
            this.btnGROUP_1.Size = new System.Drawing.Size(106, 52);
            this.btnGROUP_1.TabIndex = 1;
            this.btnGROUP_1.Tag = "1";
            this.btnGROUP_1.Text = "GROUP 1";
            this.btnGROUP_1.UseVisualStyleBackColor = false;
            this.btnGROUP_1.Click += new System.EventHandler(this.MT_GROUP_CLICK);
            // 
            // btnGROUP_0
            // 
            this.btnGROUP_0.BackColor = System.Drawing.Color.DarkGray;
            this.btnGROUP_0.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGROUP_0.Location = new System.Drawing.Point(2, 2);
            this.btnGROUP_0.Name = "btnGROUP_0";
            this.btnGROUP_0.Size = new System.Drawing.Size(106, 52);
            this.btnGROUP_0.TabIndex = 0;
            this.btnGROUP_0.Tag = "0";
            this.btnGROUP_0.Text = "GROUP 0";
            this.btnGROUP_0.UseVisualStyleBackColor = false;
            this.btnGROUP_0.Click += new System.EventHandler(this.MT_GROUP_CLICK);
            // 
            // ArrowImageList
            // 
            this.ArrowImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ArrowImageList.ImageStream")));
            this.ArrowImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.ArrowImageList.Images.SetKeyName(0, "UP.ico");
            this.ArrowImageList.Images.SetKeyName(1, "DOWN.ico");
            this.ArrowImageList.Images.SetKeyName(2, "LEFT.ico");
            this.ArrowImageList.Images.SetKeyName(3, "RIGHT.ico");
            this.ArrowImageList.Images.SetKeyName(4, "UL.ico");
            this.ArrowImageList.Images.SetKeyName(5, "UR.ico");
            this.ArrowImageList.Images.SetKeyName(6, "DL.ico");
            this.ArrowImageList.Images.SetKeyName(7, "DR.ico");
            this.ArrowImageList.Images.SetKeyName(8, "ROTATE_R.ico");
            this.ArrowImageList.Images.SetKeyName(9, "ROTATE_L.ico");
            // 
            // tmrMTSELECT
            // 
            this.tmrMTSELECT.Interval = 500;
            this.tmrMTSELECT.Tick += new System.EventHandler(this.TimerMTSELECT_Tick);
            // 
            // MTSelect
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(384, 471);
            this.ControlBox = false;
            this.Controls.Add(this.pPANEL);
            this.Controls.Add(this.gridSelect);
            this.Controls.Add(this.gbxMT);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MTSelect";
            this.Text = "MOTOR SELECT";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.MTSelect_Load);
            this.gbxMT.ResumeLayout(false);
            this.gbxMT.PerformLayout();
            this.GBX_INC.ResumeLayout(false);
            this.GBX_INC.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSelect)).EndInit();
            this.pPANEL.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxMT;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAlarmClear;
        private System.Windows.Forms.Button btnSvOn;
        private System.Windows.Forms.Label lbHomeSts;
        internal System.Windows.Forms.ComboBox cbJogSpd;
        private System.Windows.Forms.Button btnJogCCW;
        private System.Windows.Forms.Button btnJogCW;
        private System.Windows.Forms.GroupBox GBX_INC;
        private System.Windows.Forms.TextBox txtIncPitch;
        private System.Windows.Forms.Label lbUNIT_3;
        private System.Windows.Forms.CheckBox CHK_USE_INC;
        private System.Windows.Forms.Label lbUNIT_2;
        private System.Windows.Forms.TextBox txtGap;
        private System.Windows.Forms.Label lbGAP;
        private System.Windows.Forms.Label lbUNIT_1;
        private System.Windows.Forms.Label lbUNIT_0;
        private System.Windows.Forms.Label lbENC;
        private System.Windows.Forms.Label lbCMD;
        private System.Windows.Forms.TextBox txtEnc;
        private System.Windows.Forms.TextBox txtCmd;
        private System.Windows.Forms.Label lblAlarm;
        private System.Windows.Forms.Label lblBusy;
        private System.Windows.Forms.Label lblLimitP;
        private System.Windows.Forms.Label lblOrg;
        private System.Windows.Forms.Label lblLimitN;
        internal System.Windows.Forms.DataGridView gridSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Panel pPANEL;
        private System.Windows.Forms.Button btnGROUP_1;
        private System.Windows.Forms.Button btnGROUP_0;
        private System.Windows.Forms.Button btnGROUP_3;
        private System.Windows.Forms.Button btnGROUP_2;
        private System.Windows.Forms.ImageList ArrowImageList;
        public System.Windows.Forms.Timer tmrMTSELECT;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnGROUP_4;
        private System.Windows.Forms.Label lblRefHalfPos;
        private System.Windows.Forms.Label lblRefPos;
        private System.Windows.Forms.Button btnSetRef;
    }
}