namespace LIB_.SubFROMLib
{
    partial class PM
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PM));
            this.dTxtElap = new Owf.Controls.DigitalDisplayControl();
            this.btnClose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tmrPM = new System.Windows.Forms.Timer(this.components);
            this.txtSAFETY_PASSWORK = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlLockState = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Button1 = new System.Windows.Forms.Button();
            this.Button2 = new System.Windows.Forms.Button();
            this.swEnter = new System.Windows.Forms.Button();
            this.Button3 = new System.Windows.Forms.Button();
            this.Button15 = new System.Windows.Forms.Button();
            this.swBack = new System.Windows.Forms.Button();
            this.Button16 = new System.Windows.Forms.Button();
            this.Button8 = new System.Windows.Forms.Button();
            this.swCancel = new System.Windows.Forms.Button();
            this.Button7 = new System.Windows.Forms.Button();
            this.Button10 = new System.Windows.Forms.Button();
            this.Button6 = new System.Windows.Forms.Button();
            this.Button11 = new System.Windows.Forms.Button();
            this.swClear = new System.Windows.Forms.Button();
            this.Button12 = new System.Windows.Forms.Button();
            this.pnlLockState.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dTxtElap
            // 
            this.dTxtElap.BackColor = System.Drawing.Color.Transparent;
            this.dTxtElap.DigitColor = System.Drawing.Color.LightGray;
            this.dTxtElap.DigitText = "0000:00:00";
            this.dTxtElap.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dTxtElap.Location = new System.Drawing.Point(385, 247);
            this.dTxtElap.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dTxtElap.Name = "dTxtElap";
            this.dTxtElap.Size = new System.Drawing.Size(515, 187);
            this.dTxtElap.TabIndex = 50;
            this.dTxtElap.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Black;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(586, 618);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(5, 0, 10, 0);
            this.btnClose.Size = new System.Drawing.Size(177, 87);
            this.btnClose.TabIndex = 49;
            this.btnClose.Text = "CLOSE";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.Close_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label2.Location = new System.Drawing.Point(40, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(433, 28);
            this.label2.TabIndex = 48;
            this.label2.Text = "Press the close button to close the screen";
            this.label2.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label1.Location = new System.Drawing.Point(40, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(330, 28);
            this.label1.TabIndex = 47;
            this.label1.Text = "Lock the screen for your safety!";
            // 
            // tmrPM
            // 
            this.tmrPM.Interval = 500;
            this.tmrPM.Tick += new System.EventHandler(this.TimerPM_Tick);
            // 
            // txtSAFETY_PASSWORK
            // 
            this.txtSAFETY_PASSWORK.Font = new System.Drawing.Font("굴림", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtSAFETY_PASSWORK.Location = new System.Drawing.Point(248, 564);
            this.txtSAFETY_PASSWORK.Name = "txtSAFETY_PASSWORK";
            this.txtSAFETY_PASSWORK.Size = new System.Drawing.Size(515, 39);
            this.txtSAFETY_PASSWORK.TabIndex = 51;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label3.Location = new System.Drawing.Point(243, 528);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 28);
            this.label3.TabIndex = 52;
            this.label3.Text = "Password";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label4.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(249, 616);
            this.label4.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(328, 245);
            this.label4.TabIndex = 53;
            this.label4.Text = "Do Not Operate !\r\nOngoing\r\nMaintenance, Repair\r\nAnd Cleaning";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label5.Font = new System.Drawing.Font("Tahoma", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(325, 159);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(619, 85);
            this.label5.TabIndex = 54;
            this.label5.Text = "Lock-Out Tag Out (LOTO)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLockState
            // 
            this.pnlLockState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlLockState.Controls.Add(this.panel2);
            this.pnlLockState.Location = new System.Drawing.Point(806, 564);
            this.pnlLockState.Name = "pnlLockState";
            this.pnlLockState.Size = new System.Drawing.Size(318, 323);
            this.pnlLockState.TabIndex = 55;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.Button1);
            this.panel2.Controls.Add(this.Button2);
            this.panel2.Controls.Add(this.swEnter);
            this.panel2.Controls.Add(this.Button3);
            this.panel2.Controls.Add(this.Button15);
            this.panel2.Controls.Add(this.swBack);
            this.panel2.Controls.Add(this.Button16);
            this.panel2.Controls.Add(this.Button8);
            this.panel2.Controls.Add(this.swCancel);
            this.panel2.Controls.Add(this.Button7);
            this.panel2.Controls.Add(this.Button10);
            this.panel2.Controls.Add(this.Button6);
            this.panel2.Controls.Add(this.Button11);
            this.panel2.Controls.Add(this.swClear);
            this.panel2.Controls.Add(this.Button12);
            this.panel2.Location = new System.Drawing.Point(19, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(282, 283);
            this.panel2.TabIndex = 258;
            // 
            // Button1
            // 
            this.Button1.BackColor = System.Drawing.Color.White;
            this.Button1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button1.Location = new System.Drawing.Point(4, 8);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(64, 63);
            this.Button1.TabIndex = 237;
            this.Button1.Text = "7";
            this.Button1.UseVisualStyleBackColor = false;
            this.Button1.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // Button2
            // 
            this.Button2.BackColor = System.Drawing.Color.White;
            this.Button2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button2.Location = new System.Drawing.Point(71, 8);
            this.Button2.Name = "Button2";
            this.Button2.Size = new System.Drawing.Size(64, 63);
            this.Button2.TabIndex = 238;
            this.Button2.Text = "8";
            this.Button2.UseVisualStyleBackColor = false;
            this.Button2.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // swEnter
            // 
            this.swEnter.BackColor = System.Drawing.Color.White;
            this.swEnter.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swEnter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.swEnter.ImageIndex = 0;
            this.swEnter.Location = new System.Drawing.Point(139, 208);
            this.swEnter.Name = "swEnter";
            this.swEnter.Size = new System.Drawing.Size(137, 63);
            this.swEnter.TabIndex = 251;
            this.swEnter.Text = "ENTER";
            this.swEnter.UseVisualStyleBackColor = false;
            this.swEnter.Click += new System.EventHandler(this.KEYPAD_CLICK);
            // 
            // Button3
            // 
            this.Button3.BackColor = System.Drawing.Color.White;
            this.Button3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button3.Location = new System.Drawing.Point(139, 8);
            this.Button3.Name = "Button3";
            this.Button3.Size = new System.Drawing.Size(64, 63);
            this.Button3.TabIndex = 239;
            this.Button3.Text = "9";
            this.Button3.UseVisualStyleBackColor = false;
            this.Button3.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // Button15
            // 
            this.Button15.BackColor = System.Drawing.Color.White;
            this.Button15.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button15.Location = new System.Drawing.Point(71, 208);
            this.Button15.Name = "Button15";
            this.Button15.Size = new System.Drawing.Size(64, 63);
            this.Button15.TabIndex = 250;
            this.Button15.Text = ".";
            this.Button15.UseVisualStyleBackColor = false;
            this.Button15.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // swBack
            // 
            this.swBack.BackColor = System.Drawing.Color.White;
            this.swBack.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.swBack.ImageIndex = 1;
            this.swBack.Location = new System.Drawing.Point(207, 8);
            this.swBack.Name = "swBack";
            this.swBack.Size = new System.Drawing.Size(69, 63);
            this.swBack.TabIndex = 240;
            this.swBack.Text = "BACK";
            this.swBack.UseVisualStyleBackColor = false;
            this.swBack.Click += new System.EventHandler(this.KEYPAD_CLICK);
            // 
            // Button16
            // 
            this.Button16.BackColor = System.Drawing.Color.White;
            this.Button16.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button16.Location = new System.Drawing.Point(4, 208);
            this.Button16.Name = "Button16";
            this.Button16.Size = new System.Drawing.Size(64, 63);
            this.Button16.TabIndex = 249;
            this.Button16.Text = "0";
            this.Button16.UseVisualStyleBackColor = false;
            this.Button16.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // Button8
            // 
            this.Button8.BackColor = System.Drawing.Color.White;
            this.Button8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button8.Location = new System.Drawing.Point(4, 74);
            this.Button8.Name = "Button8";
            this.Button8.Size = new System.Drawing.Size(64, 63);
            this.Button8.TabIndex = 241;
            this.Button8.Text = "4";
            this.Button8.UseVisualStyleBackColor = false;
            this.Button8.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // swCancel
            // 
            this.swCancel.BackColor = System.Drawing.Color.White;
            this.swCancel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.swCancel.ImageIndex = 2;
            this.swCancel.Location = new System.Drawing.Point(207, 141);
            this.swCancel.Name = "swCancel";
            this.swCancel.Size = new System.Drawing.Size(69, 63);
            this.swCancel.TabIndex = 248;
            this.swCancel.Text = "CANCEL";
            this.swCancel.UseVisualStyleBackColor = false;
            this.swCancel.Click += new System.EventHandler(this.KEYPAD_CLICK);
            // 
            // Button7
            // 
            this.Button7.BackColor = System.Drawing.Color.White;
            this.Button7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button7.Location = new System.Drawing.Point(71, 74);
            this.Button7.Name = "Button7";
            this.Button7.Size = new System.Drawing.Size(64, 63);
            this.Button7.TabIndex = 242;
            this.Button7.Text = "5";
            this.Button7.UseVisualStyleBackColor = false;
            this.Button7.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // Button10
            // 
            this.Button10.BackColor = System.Drawing.Color.White;
            this.Button10.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button10.Location = new System.Drawing.Point(139, 141);
            this.Button10.Name = "Button10";
            this.Button10.Size = new System.Drawing.Size(64, 63);
            this.Button10.TabIndex = 247;
            this.Button10.Text = "3";
            this.Button10.UseVisualStyleBackColor = false;
            this.Button10.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // Button6
            // 
            this.Button6.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Button6.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button6.Location = new System.Drawing.Point(139, 74);
            this.Button6.Name = "Button6";
            this.Button6.Size = new System.Drawing.Size(64, 63);
            this.Button6.TabIndex = 243;
            this.Button6.Text = "6";
            this.Button6.UseVisualStyleBackColor = false;
            this.Button6.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // Button11
            // 
            this.Button11.BackColor = System.Drawing.Color.White;
            this.Button11.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button11.Location = new System.Drawing.Point(71, 141);
            this.Button11.Name = "Button11";
            this.Button11.Size = new System.Drawing.Size(64, 63);
            this.Button11.TabIndex = 246;
            this.Button11.Text = "2";
            this.Button11.UseVisualStyleBackColor = false;
            this.Button11.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // swClear
            // 
            this.swClear.BackColor = System.Drawing.Color.White;
            this.swClear.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.swClear.ImageIndex = 3;
            this.swClear.Location = new System.Drawing.Point(207, 74);
            this.swClear.Name = "swClear";
            this.swClear.Size = new System.Drawing.Size(69, 63);
            this.swClear.TabIndex = 244;
            this.swClear.Text = "CLR";
            this.swClear.UseVisualStyleBackColor = false;
            this.swClear.Click += new System.EventHandler(this.KEYPAD_CLICK);
            // 
            // Button12
            // 
            this.Button12.BackColor = System.Drawing.Color.White;
            this.Button12.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Button12.Location = new System.Drawing.Point(4, 141);
            this.Button12.Name = "Button12";
            this.Button12.Size = new System.Drawing.Size(64, 63);
            this.Button12.TabIndex = 245;
            this.Button12.Text = "1";
            this.Button12.UseVisualStyleBackColor = false;
            this.Button12.Click += new System.EventHandler(this.TENKEY_NUMBER_CLICK);
            // 
            // PM
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1280, 1020);
            this.Controls.Add(this.pnlLockState);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtSAFETY_PASSWORK);
            this.Controls.Add(this.dTxtElap);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PM";
            this.Opacity = 0.9D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PM MODE";
            this.TopMost = true;
            this.pnlLockState.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Owf.Controls.DigitalDisplayControl dTxtElap;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Timer tmrPM;
        private System.Windows.Forms.TextBox txtSAFETY_PASSWORK;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel pnlLockState;
        private System.Windows.Forms.Panel panel2;
        internal System.Windows.Forms.Button Button1;
        internal System.Windows.Forms.Button Button2;
        internal System.Windows.Forms.Button swEnter;
        internal System.Windows.Forms.Button Button3;
        internal System.Windows.Forms.Button Button15;
        internal System.Windows.Forms.Button swBack;
        internal System.Windows.Forms.Button Button16;
        internal System.Windows.Forms.Button Button8;
        internal System.Windows.Forms.Button swCancel;
        internal System.Windows.Forms.Button Button7;
        internal System.Windows.Forms.Button Button10;
        internal System.Windows.Forms.Button Button6;
        internal System.Windows.Forms.Button Button11;
        internal System.Windows.Forms.Button swClear;
        internal System.Windows.Forms.Button Button12;
    }
}