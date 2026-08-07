namespace LIB_.SubFROMLib
{
    partial class ErrorPopUp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ErrorPopUp));
            this.tmrError = new System.Windows.Forms.Timer(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lTitle = new System.Windows.Forms.Label();
            this.lErrorAction = new System.Windows.Forms.Label();
            this.lErrorCause = new System.Windows.Forms.Label();
            this.ErrorAction = new System.Windows.Forms.Label();
            this.ErrorCause = new System.Windows.Forms.Label();
            this.lbSubError = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tmrError
            // 
            this.tmrError.Interval = 500;
            this.tmrError.Tick += new System.EventHandler(this.TimerError_Tick);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnClose.Location = new System.Drawing.Point(1, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(5);
            this.btnClose.Size = new System.Drawing.Size(723, 48);
            this.btnClose.TabIndex = 826;
            this.btnClose.Text = "CLOSE";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.Close_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 148);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(729, 53);
            this.panel1.TabIndex = 827;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lTitle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(729, 42);
            this.panel2.TabIndex = 828;
            // 
            // lTitle
            // 
            this.lTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTitle.ForeColor = System.Drawing.Color.Red;
            this.lTitle.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lTitle.Location = new System.Drawing.Point(0, 0);
            this.lTitle.Name = "lTitle";
            this.lTitle.Size = new System.Drawing.Size(725, 39);
            this.lTitle.TabIndex = 4;
            this.lTitle.Text = "E. 0000";
            this.lTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lErrorAction
            // 
            this.lErrorAction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lErrorAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lErrorAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lErrorAction.ForeColor = System.Drawing.Color.Yellow;
            this.lErrorAction.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lErrorAction.Location = new System.Drawing.Point(56, 80);
            this.lErrorAction.Name = "lErrorAction";
            this.lErrorAction.Size = new System.Drawing.Size(671, 51);
            this.lErrorAction.TabIndex = 832;
            this.lErrorAction.Text = "Action";
            this.lErrorAction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lErrorCause
            // 
            this.lErrorCause.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lErrorCause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lErrorCause.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lErrorCause.ForeColor = System.Drawing.Color.Yellow;
            this.lErrorCause.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lErrorCause.Location = new System.Drawing.Point(56, 44);
            this.lErrorCause.Name = "lErrorCause";
            this.lErrorCause.Size = new System.Drawing.Size(671, 35);
            this.lErrorCause.TabIndex = 831;
            this.lErrorCause.Text = "Cause";
            this.lErrorCause.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ErrorAction
            // 
            this.ErrorAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ErrorAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ErrorAction.ForeColor = System.Drawing.Color.Yellow;
            this.ErrorAction.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ErrorAction.Location = new System.Drawing.Point(2, 80);
            this.ErrorAction.Name = "ErrorAction";
            this.ErrorAction.Size = new System.Drawing.Size(52, 51);
            this.ErrorAction.TabIndex = 830;
            this.ErrorAction.Text = "Action";
            this.ErrorAction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ErrorCause
            // 
            this.ErrorCause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ErrorCause.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ErrorCause.ForeColor = System.Drawing.Color.Yellow;
            this.ErrorCause.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ErrorCause.Location = new System.Drawing.Point(2, 44);
            this.ErrorCause.Name = "ErrorCause";
            this.ErrorCause.Size = new System.Drawing.Size(52, 35);
            this.ErrorCause.TabIndex = 829;
            this.ErrorCause.Text = "Cause";
            this.ErrorCause.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSubError
            // 
            this.lbSubError.BackColor = System.Drawing.Color.Maroon;
            this.lbSubError.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSubError.ForeColor = System.Drawing.Color.Yellow;
            this.lbSubError.Location = new System.Drawing.Point(3, 132);
            this.lbSubError.Name = "lbSubError";
            this.lbSubError.Size = new System.Drawing.Size(724, 15);
            this.lbSubError.TabIndex = 833;
            this.lbSubError.Text = "ERROR...";
            this.lbSubError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ErrorPopUp
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(729, 201);
            this.ControlBox = false;
            this.Controls.Add(this.lbSubError);
            this.Controls.Add(this.lErrorAction);
            this.Controls.Add(this.lErrorCause);
            this.Controls.Add(this.ErrorAction);
            this.Controls.Add(this.ErrorCause);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "ErrorPopUp";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ERROR MESSAGE";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ErrorPopUp_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnClose;
        public System.Windows.Forms.Timer tmrError;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lTitle;
        private System.Windows.Forms.Label lErrorAction;
        private System.Windows.Forms.Label lErrorCause;
        private System.Windows.Forms.Label ErrorAction;
        private System.Windows.Forms.Label ErrorCause;
        private System.Windows.Forms.Label lbSubError;
    }
}