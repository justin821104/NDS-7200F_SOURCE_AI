namespace NDS_7200E.FORMS.COMMON
{
    partial class ACSRecipeChange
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
            this.label5 = new System.Windows.Forms.Label();
            this.dTxtElap = new Owf.Controls.DigitalDisplayControl();
            this.TACS = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Font = new System.Drawing.Font("Tahoma", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(32, 176);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(1201, 131);
            this.label5.TabIndex = 55;
            this.label5.Text = "ACS RECIPE CHANGE....";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dTxtElap
            // 
            this.dTxtElap.BackColor = System.Drawing.Color.Transparent;
            this.dTxtElap.DigitColor = System.Drawing.Color.LightGray;
            this.dTxtElap.DigitText = "0000:00:00";
            this.dTxtElap.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dTxtElap.Location = new System.Drawing.Point(377, 470);
            this.dTxtElap.Name = "dTxtElap";
            this.dTxtElap.Size = new System.Drawing.Size(515, 187);
            this.dTxtElap.TabIndex = 56;
            // 
            // TACS
            // 
            this.TACS.Interval = 300;
            this.TACS.Tick += new System.EventHandler(this.TACS_Tick);
            // 
            // ACSRecipeChange
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.ClientSize = new System.Drawing.Size(1284, 1005);
            this.Controls.Add(this.dTxtElap);
            this.Controls.Add(this.label5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ACSRecipeChange";
            this.Opacity = 0.95D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ACS RECIPE CHNAGE";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private Owf.Controls.DigitalDisplayControl dTxtElap;
        public System.Windows.Forms.Timer TACS;
    }
}