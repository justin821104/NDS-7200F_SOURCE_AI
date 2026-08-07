namespace NDS_7200E.FORMS
{
    partial class FRMDoorOpen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRMDoorOpen));
            this.TMR = new System.Windows.Forms.Timer(this.components);
            this.lbDoorOpen = new System.Windows.Forms.Label();
            this.dTxtElap = new Owf.Controls.DigitalDisplayControl();
            this.DOOR_CLOSE_2 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_1 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_3 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_4 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_8 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_9 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_5 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_6 = new System.Windows.Forms.Label();
            this.DOOR_CLOSE_7 = new System.Windows.Forms.Label();
            this.pbxMachine = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMachine)).BeginInit();
            this.SuspendLayout();
            // 
            // TMR
            // 
            this.TMR.Interval = 500;
            this.TMR.Tick += new System.EventHandler(this.TMR_Tick);
            // 
            // lbDoorOpen
            // 
            this.lbDoorOpen.AutoSize = true;
            this.lbDoorOpen.Font = new System.Drawing.Font("Tahoma", 20.25F);
            this.lbDoorOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbDoorOpen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbDoorOpen.Location = new System.Drawing.Point(468, 79);
            this.lbDoorOpen.Name = "lbDoorOpen";
            this.lbDoorOpen.Size = new System.Drawing.Size(356, 33);
            this.lbDoorOpen.TabIndex = 55;
            this.lbDoorOpen.Text = "DOOR OPEN SCREEN LOCK !";
            // 
            // dTxtElap
            // 
            this.dTxtElap.BackColor = System.Drawing.Color.Transparent;
            this.dTxtElap.DigitColor = System.Drawing.Color.LightGray;
            this.dTxtElap.DigitText = "0000:00:00";
            this.dTxtElap.Font = new System.Drawing.Font("Gulim", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dTxtElap.Location = new System.Drawing.Point(383, 135);
            this.dTxtElap.Name = "dTxtElap";
            this.dTxtElap.Size = new System.Drawing.Size(515, 187);
            this.dTxtElap.TabIndex = 56;
            // 
            // DOOR_CLOSE_2
            // 
            this.DOOR_CLOSE_2.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_2.Location = new System.Drawing.Point(447, 375);
            this.DOOR_CLOSE_2.Name = "DOOR_CLOSE_2";
            this.DOOR_CLOSE_2.Size = new System.Drawing.Size(202, 15);
            this.DOOR_CLOSE_2.TabIndex = 60;
            this.DOOR_CLOSE_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_1
            // 
            this.DOOR_CLOSE_1.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_1.Location = new System.Drawing.Point(460, 940);
            this.DOOR_CLOSE_1.Name = "DOOR_CLOSE_1";
            this.DOOR_CLOSE_1.Size = new System.Drawing.Size(192, 15);
            this.DOOR_CLOSE_1.TabIndex = 59;
            this.DOOR_CLOSE_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_3
            // 
            this.DOOR_CLOSE_3.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_3.Location = new System.Drawing.Point(665, 375);
            this.DOOR_CLOSE_3.Name = "DOOR_CLOSE_3";
            this.DOOR_CLOSE_3.Size = new System.Drawing.Size(202, 15);
            this.DOOR_CLOSE_3.TabIndex = 72;
            this.DOOR_CLOSE_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_4
            // 
            this.DOOR_CLOSE_4.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_4.Location = new System.Drawing.Point(883, 403);
            this.DOOR_CLOSE_4.Name = "DOOR_CLOSE_4";
            this.DOOR_CLOSE_4.Size = new System.Drawing.Size(15, 154);
            this.DOOR_CLOSE_4.TabIndex = 71;
            this.DOOR_CLOSE_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_8
            // 
            this.DOOR_CLOSE_8.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_8.Location = new System.Drawing.Point(448, 645);
            this.DOOR_CLOSE_8.Name = "DOOR_CLOSE_8";
            this.DOOR_CLOSE_8.Size = new System.Drawing.Size(15, 95);
            this.DOOR_CLOSE_8.TabIndex = 74;
            this.DOOR_CLOSE_8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_9
            // 
            this.DOOR_CLOSE_9.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_9.Location = new System.Drawing.Point(448, 532);
            this.DOOR_CLOSE_9.Name = "DOOR_CLOSE_9";
            this.DOOR_CLOSE_9.Size = new System.Drawing.Size(15, 95);
            this.DOOR_CLOSE_9.TabIndex = 73;
            this.DOOR_CLOSE_9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_5
            // 
            this.DOOR_CLOSE_5.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_5.Location = new System.Drawing.Point(883, 580);
            this.DOOR_CLOSE_5.Name = "DOOR_CLOSE_5";
            this.DOOR_CLOSE_5.Size = new System.Drawing.Size(15, 154);
            this.DOOR_CLOSE_5.TabIndex = 75;
            this.DOOR_CLOSE_5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_6
            // 
            this.DOOR_CLOSE_6.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_6.Location = new System.Drawing.Point(882, 754);
            this.DOOR_CLOSE_6.Name = "DOOR_CLOSE_6";
            this.DOOR_CLOSE_6.Size = new System.Drawing.Size(15, 168);
            this.DOOR_CLOSE_6.TabIndex = 77;
            this.DOOR_CLOSE_6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DOOR_CLOSE_7
            // 
            this.DOOR_CLOSE_7.BackColor = System.Drawing.Color.White;
            this.DOOR_CLOSE_7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DOOR_CLOSE_7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.DOOR_CLOSE_7.Location = new System.Drawing.Point(687, 940);
            this.DOOR_CLOSE_7.Name = "DOOR_CLOSE_7";
            this.DOOR_CLOSE_7.Size = new System.Drawing.Size(192, 15);
            this.DOOR_CLOSE_7.TabIndex = 76;
            this.DOOR_CLOSE_7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbxMachine
            // 
            this.pbxMachine.Image = ((System.Drawing.Image)(resources.GetObject("pbxMachine.Image")));
            this.pbxMachine.Location = new System.Drawing.Point(383, 343);
            this.pbxMachine.Name = "pbxMachine";
            this.pbxMachine.Size = new System.Drawing.Size(515, 600);
            this.pbxMachine.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxMachine.TabIndex = 78;
            this.pbxMachine.TabStop = false;
            // 
            // FRMDoorOpen
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(63)))), ((int)(((byte)(63)))));
            this.ClientSize = new System.Drawing.Size(1280, 1010);
            this.Controls.Add(this.DOOR_CLOSE_6);
            this.Controls.Add(this.DOOR_CLOSE_7);
            this.Controls.Add(this.DOOR_CLOSE_2);
            this.Controls.Add(this.DOOR_CLOSE_1);
            this.Controls.Add(this.DOOR_CLOSE_5);
            this.Controls.Add(this.DOOR_CLOSE_3);
            this.Controls.Add(this.DOOR_CLOSE_4);
            this.Controls.Add(this.DOOR_CLOSE_8);
            this.Controls.Add(this.DOOR_CLOSE_9);
            this.Controls.Add(this.pbxMachine);
            this.Controls.Add(this.dTxtElap);
            this.Controls.Add(this.lbDoorOpen);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRMDoorOpen";
            this.Opacity = 0.83D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DOOR OPEN SCREEN";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.pbxMachine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Timer TMR;
        private System.Windows.Forms.Label lbDoorOpen;
        private Owf.Controls.DigitalDisplayControl dTxtElap;
        private System.Windows.Forms.Label DOOR_CLOSE_2;
        private System.Windows.Forms.Label DOOR_CLOSE_1;
        private System.Windows.Forms.Label DOOR_CLOSE_3;
        private System.Windows.Forms.Label DOOR_CLOSE_4;
        private System.Windows.Forms.Label DOOR_CLOSE_8;
        private System.Windows.Forms.Label DOOR_CLOSE_9;
        private System.Windows.Forms.Label DOOR_CLOSE_5;
        private System.Windows.Forms.Label DOOR_CLOSE_6;
        private System.Windows.Forms.Label DOOR_CLOSE_7;
        private System.Windows.Forms.PictureBox pbxMachine;
    }
}