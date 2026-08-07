namespace NDS_7200E.FORMS
{
    partial class Confirm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Confirm));
            this.tmrConfirm = new System.Windows.Forms.Timer(this.components);
            this.lblMESSAGE = new System.Windows.Forms.Label();
            this.lbNum = new System.Windows.Forms.Label();
            this.swOk = new System.Windows.Forms.Button();
            this.swNo1 = new System.Windows.Forms.Button();
            this.swYes1 = new System.Windows.Forms.Button();
            this.pOptionBox = new System.Windows.Forms.Panel();
            this.lMarkCenterResult = new System.Windows.Forms.Label();
            this.lTatile = new System.Windows.Forms.Label();
            this.lFindResult = new System.Windows.Forms.Label();
            this.bMarkCenter = new System.Windows.Forms.Button();
            this.bFind = new System.Windows.Forms.Button();
            this.Btn_Up = new System.Windows.Forms.Button();
            this.CHK_REPEAT_MATCHING = new System.Windows.Forms.CheckBox();
            this.Btn_DOWN = new System.Windows.Forms.Button();
            this.Btn_M = new System.Windows.Forms.Button();
            this.Btn_Step = new System.Windows.Forms.Button();
            this.Btn_P = new System.Windows.Forms.Button();
            this.pOptionBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // tmrConfirm
            // 
            this.tmrConfirm.Interval = 500;
            this.tmrConfirm.Tick += new System.EventHandler(this.tmrConfirm_Tick);
            // 
            // lblMESSAGE
            // 
            this.lblMESSAGE.BackColor = System.Drawing.Color.Maroon;
            this.lblMESSAGE.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMESSAGE.ForeColor = System.Drawing.Color.Yellow;
            this.lblMESSAGE.Location = new System.Drawing.Point(0, 47);
            this.lblMESSAGE.Name = "lblMESSAGE";
            this.lblMESSAGE.Size = new System.Drawing.Size(480, 112);
            this.lblMESSAGE.TabIndex = 58;
            this.lblMESSAGE.Text = "웨이퍼 로딩동작을 재실행 하시겠습니까 ?\r\nWAFER LOADING START?";
            this.lblMESSAGE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbNum
            // 
            this.lbNum.BackColor = System.Drawing.Color.Maroon;
            this.lbNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbNum.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNum.ForeColor = System.Drawing.Color.Yellow;
            this.lbNum.Location = new System.Drawing.Point(3, 3);
            this.lbNum.Name = "lbNum";
            this.lbNum.Size = new System.Drawing.Size(79, 41);
            this.lbNum.TabIndex = 57;
            this.lbNum.Text = "000";
            this.lbNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // swOk
            // 
            this.swOk.BackColor = System.Drawing.Color.White;
            this.swOk.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.swOk.ForeColor = System.Drawing.Color.Black;
            this.swOk.Image = ((System.Drawing.Image)(resources.GetObject("swOk.Image")));
            this.swOk.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.swOk.Location = new System.Drawing.Point(83, 1);
            this.swOk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.swOk.Name = "swOk";
            this.swOk.Padding = new System.Windows.Forms.Padding(10, 0, 15, 0);
            this.swOk.Size = new System.Drawing.Size(394, 42);
            this.swOk.TabIndex = 56;
            this.swOk.Text = "OK";
            this.swOk.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.swOk.UseVisualStyleBackColor = false;
            // 
            // swNo1
            // 
            this.swNo1.BackColor = System.Drawing.Color.White;
            this.swNo1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.swNo1.ForeColor = System.Drawing.Color.Black;
            this.swNo1.Image = ((System.Drawing.Image)(resources.GetObject("swNo1.Image")));
            this.swNo1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.swNo1.Location = new System.Drawing.Point(284, 1);
            this.swNo1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.swNo1.Name = "swNo1";
            this.swNo1.Padding = new System.Windows.Forms.Padding(10, 0, 15, 0);
            this.swNo1.Size = new System.Drawing.Size(196, 43);
            this.swNo1.TabIndex = 55;
            this.swNo1.Text = "NO";
            this.swNo1.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.swNo1.UseVisualStyleBackColor = false;
            // 
            // swYes1
            // 
            this.swYes1.BackColor = System.Drawing.Color.White;
            this.swYes1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.swYes1.ForeColor = System.Drawing.Color.Black;
            this.swYes1.Image = ((System.Drawing.Image)(resources.GetObject("swYes1.Image")));
            this.swYes1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.swYes1.Location = new System.Drawing.Point(82, 1);
            this.swYes1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.swYes1.Name = "swYes1";
            this.swYes1.Padding = new System.Windows.Forms.Padding(5);
            this.swYes1.Size = new System.Drawing.Size(196, 43);
            this.swYes1.TabIndex = 54;
            this.swYes1.Text = "YES";
            this.swYes1.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.swYes1.UseVisualStyleBackColor = false;
            // 
            // pOptionBox
            // 
            this.pOptionBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pOptionBox.Controls.Add(this.lMarkCenterResult);
            this.pOptionBox.Controls.Add(this.lTatile);
            this.pOptionBox.Controls.Add(this.lFindResult);
            this.pOptionBox.Controls.Add(this.bMarkCenter);
            this.pOptionBox.Controls.Add(this.bFind);
            this.pOptionBox.Controls.Add(this.Btn_Up);
            this.pOptionBox.Controls.Add(this.CHK_REPEAT_MATCHING);
            this.pOptionBox.Controls.Add(this.Btn_DOWN);
            this.pOptionBox.Controls.Add(this.Btn_M);
            this.pOptionBox.Controls.Add(this.Btn_Step);
            this.pOptionBox.Controls.Add(this.Btn_P);
            this.pOptionBox.ForeColor = System.Drawing.Color.Black;
            this.pOptionBox.Location = new System.Drawing.Point(1, 160);
            this.pOptionBox.Name = "pOptionBox";
            this.pOptionBox.Size = new System.Drawing.Size(479, 219);
            this.pOptionBox.TabIndex = 61;
            // 
            // lMarkCenterResult
            // 
            this.lMarkCenterResult.BackColor = System.Drawing.Color.White;
            this.lMarkCenterResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lMarkCenterResult.Location = new System.Drawing.Point(245, 163);
            this.lMarkCenterResult.Name = "lMarkCenterResult";
            this.lMarkCenterResult.Size = new System.Drawing.Size(27, 25);
            this.lMarkCenterResult.TabIndex = 64;
            // 
            // lTatile
            // 
            this.lTatile.BackColor = System.Drawing.Color.DarkGray;
            this.lTatile.Dock = System.Windows.Forms.DockStyle.Top;
            this.lTatile.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTatile.Location = new System.Drawing.Point(0, 0);
            this.lTatile.Name = "lTatile";
            this.lTatile.Size = new System.Drawing.Size(477, 25);
            this.lTatile.TabIndex = 63;
            this.lTatile.Text = "STAGE, Y AXIS, GROUP, CHANUAL";
            this.lTatile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lFindResult
            // 
            this.lFindResult.BackColor = System.Drawing.Color.White;
            this.lFindResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lFindResult.Location = new System.Drawing.Point(8, 163);
            this.lFindResult.Name = "lFindResult";
            this.lFindResult.Size = new System.Drawing.Size(27, 25);
            this.lFindResult.TabIndex = 62;
            // 
            // bMarkCenter
            // 
            this.bMarkCenter.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.bMarkCenter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bMarkCenter.Location = new System.Drawing.Point(238, 156);
            this.bMarkCenter.Name = "bMarkCenter";
            this.bMarkCenter.Size = new System.Drawing.Size(237, 52);
            this.bMarkCenter.TabIndex = 61;
            this.bMarkCenter.Text = "MARK\r\nCENTER";
            this.bMarkCenter.UseVisualStyleBackColor = true;
            this.bMarkCenter.Click += new System.EventHandler(this.MovingOption_Click);
            // 
            // bFind
            // 
            this.bFind.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.bFind.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bFind.Location = new System.Drawing.Point(1, 156);
            this.bFind.Name = "bFind";
            this.bFind.Size = new System.Drawing.Size(237, 52);
            this.bFind.TabIndex = 60;
            this.bFind.Text = "FIND";
            this.bFind.UseVisualStyleBackColor = true;
            this.bFind.Click += new System.EventHandler(this.MovingOption_Click);
            // 
            // Btn_Up
            // 
            this.Btn_Up.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Up.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Btn_Up.Location = new System.Drawing.Point(1, 27);
            this.Btn_Up.Name = "Btn_Up";
            this.Btn_Up.Size = new System.Drawing.Size(154, 47);
            this.Btn_Up.TabIndex = 54;
            this.Btn_Up.Text = "∧";
            this.Btn_Up.UseVisualStyleBackColor = true;
            this.Btn_Up.Click += new System.EventHandler(this.MovingOption_Click);
            // 
            // CHK_REPEAT_MATCHING
            // 
            this.CHK_REPEAT_MATCHING.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CHK_REPEAT_MATCHING.ForeColor = System.Drawing.Color.Blue;
            this.CHK_REPEAT_MATCHING.Location = new System.Drawing.Point(1, 125);
            this.CHK_REPEAT_MATCHING.Name = "CHK_REPEAT_MATCHING";
            this.CHK_REPEAT_MATCHING.Size = new System.Drawing.Size(474, 28);
            this.CHK_REPEAT_MATCHING.TabIndex = 59;
            this.CHK_REPEAT_MATCHING.Text = "[OPTION] PATTERN ERROR REPEAT COUNTER ONLY 1";
            this.CHK_REPEAT_MATCHING.UseVisualStyleBackColor = true;
            this.CHK_REPEAT_MATCHING.CheckedChanged += new System.EventHandler(this.CHK_REPEAT_MATCHING_CheckedChanged);
            // 
            // Btn_DOWN
            // 
            this.Btn_DOWN.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_DOWN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Btn_DOWN.Location = new System.Drawing.Point(322, 27);
            this.Btn_DOWN.Name = "Btn_DOWN";
            this.Btn_DOWN.Size = new System.Drawing.Size(154, 47);
            this.Btn_DOWN.TabIndex = 55;
            this.Btn_DOWN.Text = "∨";
            this.Btn_DOWN.UseVisualStyleBackColor = true;
            this.Btn_DOWN.Click += new System.EventHandler(this.MovingOption_Click);
            // 
            // Btn_M
            // 
            this.Btn_M.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_M.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Btn_M.Location = new System.Drawing.Point(1, 74);
            this.Btn_M.Name = "Btn_M";
            this.Btn_M.Size = new System.Drawing.Size(154, 47);
            this.Btn_M.TabIndex = 58;
            this.Btn_M.Text = "＜";
            this.Btn_M.UseVisualStyleBackColor = true;
            this.Btn_M.Click += new System.EventHandler(this.MovingOption_Click);
            // 
            // Btn_Step
            // 
            this.Btn_Step.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Step.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Btn_Step.Location = new System.Drawing.Point(155, 27);
            this.Btn_Step.Name = "Btn_Step";
            this.Btn_Step.Size = new System.Drawing.Size(167, 94);
            this.Btn_Step.TabIndex = 56;
            this.Btn_Step.Text = "STEP(mm) 0.000";
            this.Btn_Step.UseVisualStyleBackColor = true;
            this.Btn_Step.Click += new System.EventHandler(this.MovingOption_Click);
            // 
            // Btn_P
            // 
            this.Btn_P.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_P.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Btn_P.Location = new System.Drawing.Point(322, 74);
            this.Btn_P.Name = "Btn_P";
            this.Btn_P.Size = new System.Drawing.Size(154, 47);
            this.Btn_P.TabIndex = 57;
            this.Btn_P.Text = "＞";
            this.Btn_P.UseVisualStyleBackColor = true;
            this.Btn_P.Click += new System.EventHandler(this.MovingOption_Click);
            // 
            // Confirm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(481, 160);
            this.ControlBox = false;
            this.Controls.Add(this.pOptionBox);
            this.Controls.Add(this.lblMESSAGE);
            this.Controls.Add(this.lbNum);
            this.Controls.Add(this.swOk);
            this.Controls.Add(this.swNo1);
            this.Controls.Add(this.swYes1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Confirm";
            this.Text = "CONFIRM PROCESS";
            this.TopMost = true;
            this.Activated += new System.EventHandler(this.Confirm_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Confirm_FormClosing);
            this.Load += new System.EventHandler(this.Confirm_Load);
            this.pOptionBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Timer tmrConfirm;
        internal System.Windows.Forms.Label lblMESSAGE;
        internal System.Windows.Forms.Label lbNum;
        internal System.Windows.Forms.Button swOk;
        internal System.Windows.Forms.Button swNo1;
        internal System.Windows.Forms.Button swYes1;
        private System.Windows.Forms.Panel pOptionBox;
        private System.Windows.Forms.Label lMarkCenterResult;
        private System.Windows.Forms.Label lTatile;
        private System.Windows.Forms.Label lFindResult;
        private System.Windows.Forms.Button bMarkCenter;
        private System.Windows.Forms.Button bFind;
        private System.Windows.Forms.Button Btn_Up;
        private System.Windows.Forms.CheckBox CHK_REPEAT_MATCHING;
        private System.Windows.Forms.Button Btn_DOWN;
        private System.Windows.Forms.Button Btn_M;
        private System.Windows.Forms.Button Btn_Step;
        private System.Windows.Forms.Button Btn_P;
    }
}