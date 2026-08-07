namespace LIB_.SubFROMLib
{
    partial class ThreadInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThreadInfo));
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.sdHistory = new System.Windows.Forms.SaveFileDialog();
            this.cb_1 = new System.Windows.Forms.ComboBox();
            this.swClose = new System.Windows.Forms.Button();
            this.swRePort = new System.Windows.Forms.Button();
            this.editInfo = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // timer
            // 
            this.timer.Interval = 500;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // sdHistory
            // 
            this.sdHistory.DefaultExt = "*.his";
            this.sdHistory.Filter = "History File | *.his";
            this.sdHistory.InitialDirectory = "C:\\\\WORK\\\\OUTPUT\\\\";
            // 
            // cb_1
            // 
            this.cb_1.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_1.FormattingEnabled = true;
            this.cb_1.Location = new System.Drawing.Point(6, 298);
            this.cb_1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cb_1.Name = "cb_1";
            this.cb_1.Size = new System.Drawing.Size(394, 28);
            this.cb_1.TabIndex = 35;
            // 
            // swClose
            // 
            this.swClose.BackColor = System.Drawing.Color.White;
            this.swClose.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swClose.Image = ((System.Drawing.Image)(resources.GetObject("swClose.Image")));
            this.swClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.swClose.Location = new System.Drawing.Point(508, 294);
            this.swClose.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.swClose.Name = "swClose";
            this.swClose.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.swClose.Size = new System.Drawing.Size(105, 39);
            this.swClose.TabIndex = 34;
            this.swClose.Text = "CLOSE";
            this.swClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.swClose.UseVisualStyleBackColor = false;
            this.swClose.Click += new System.EventHandler(this.swClose_Click);
            // 
            // swRePort
            // 
            this.swRePort.BackColor = System.Drawing.Color.White;
            this.swRePort.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swRePort.Image = ((System.Drawing.Image)(resources.GetObject("swRePort.Image")));
            this.swRePort.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.swRePort.Location = new System.Drawing.Point(403, 294);
            this.swRePort.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.swRePort.Name = "swRePort";
            this.swRePort.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.swRePort.Size = new System.Drawing.Size(105, 39);
            this.swRePort.TabIndex = 36;
            this.swRePort.Text = "REPORT";
            this.swRePort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.swRePort.UseVisualStyleBackColor = false;
            this.swRePort.Click += new System.EventHandler(this.swRePort_Click);
            // 
            // editInfo
            // 
            this.editInfo.BackColor = System.Drawing.Color.Black;
            this.editInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.editInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.editInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editInfo.ForeColor = System.Drawing.Color.Yellow;
            this.editInfo.Location = new System.Drawing.Point(0, 0);
            this.editInfo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.editInfo.Name = "editInfo";
            this.editInfo.Size = new System.Drawing.Size(615, 290);
            this.editInfo.TabIndex = 33;
            this.editInfo.Text = "";
            // 
            // ThreadInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.ClientSize = new System.Drawing.Size(615, 337);
            this.ControlBox = false;
            this.Controls.Add(this.cb_1);
            this.Controls.Add(this.swClose);
            this.Controls.Add(this.swRePort);
            this.Controls.Add(this.editInfo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ThreadInfo";
            this.Text = "THREAD INFORMATION";
            this.Load += new System.EventHandler(this.FRMThreadInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion
        internal System.Windows.Forms.SaveFileDialog sdHistory;
        internal System.Windows.Forms.ComboBox cb_1;
        internal System.Windows.Forms.Button swClose;
        internal System.Windows.Forms.Button swRePort;
        internal System.Windows.Forms.RichTextBox editInfo;
        public System.Windows.Forms.Timer timer;
    }
}