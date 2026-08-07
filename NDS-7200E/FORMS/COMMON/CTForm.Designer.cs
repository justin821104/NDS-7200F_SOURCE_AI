namespace NDS_7200E.FORMS
{
    partial class CTForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.timer_sendS9F13 = new System.Windows.Forms.Timer(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_Recipe = new System.Windows.Forms.Label();
            this.lbl_ReadLot = new System.Windows.Forms.Label();
            this.lbl_Mexp = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_Edid = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_CtTime = new System.Windows.Forms.Label();
            this.btn_Ok = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "READ LOT";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timer_sendS9F13
            // 
            this.timer_sendS9F13.Tick += new System.EventHandler(this.timer_sendS9F13_Tick);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "RECIPE";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Recipe
            // 
            this.lbl_Recipe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Recipe.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Recipe.Location = new System.Drawing.Point(159, 48);
            this.lbl_Recipe.Name = "lbl_Recipe";
            this.lbl_Recipe.Size = new System.Drawing.Size(144, 29);
            this.lbl_Recipe.TabIndex = 3;
            this.lbl_Recipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ReadLot
            // 
            this.lbl_ReadLot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_ReadLot.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ReadLot.Location = new System.Drawing.Point(159, 9);
            this.lbl_ReadLot.Name = "lbl_ReadLot";
            this.lbl_ReadLot.Size = new System.Drawing.Size(144, 29);
            this.lbl_ReadLot.TabIndex = 2;
            this.lbl_ReadLot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Mexp
            // 
            this.lbl_Mexp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Mexp.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mexp.Location = new System.Drawing.Point(159, 88);
            this.lbl_Mexp.Name = "lbl_Mexp";
            this.lbl_Mexp.Size = new System.Drawing.Size(144, 29);
            this.lbl_Mexp.TabIndex = 5;
            this.lbl_Mexp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 29);
            this.label6.TabIndex = 4;
            this.label6.Text = "MEXP";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Edid
            // 
            this.lbl_Edid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Edid.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Edid.Location = new System.Drawing.Point(159, 130);
            this.lbl_Edid.Name = "lbl_Edid";
            this.lbl_Edid.Size = new System.Drawing.Size(144, 29);
            this.lbl_Edid.TabIndex = 7;
            this.lbl_Edid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(9, 130);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(144, 29);
            this.label8.TabIndex = 6;
            this.label8.Text = "EDID";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_CtTime
            // 
            this.lbl_CtTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CtTime.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_CtTime.Location = new System.Drawing.Point(9, 179);
            this.lbl_CtTime.Name = "lbl_CtTime";
            this.lbl_CtTime.Size = new System.Drawing.Size(144, 29);
            this.lbl_CtTime.TabIndex = 8;
            this.lbl_CtTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Ok
            // 
            this.btn_Ok.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Ok.Location = new System.Drawing.Point(159, 179);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(143, 29);
            this.btn_Ok.TabIndex = 9;
            this.btn_Ok.Text = "OK";
            this.btn_Ok.UseVisualStyleBackColor = true;
            this.btn_Ok.Click += new System.EventHandler(this.btn_Ok_Click);
            // 
            // CTForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(309, 216);
            this.ControlBox = false;
            this.Controls.Add(this.btn_Ok);
            this.Controls.Add(this.lbl_CtTime);
            this.Controls.Add(this.lbl_Edid);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lbl_Mexp);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbl_Recipe);
            this.Controls.Add(this.lbl_ReadLot);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "CTForm";
            this.Text = "CT";
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer_sendS9F13;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_Recipe;
        private System.Windows.Forms.Label lbl_ReadLot;
        private System.Windows.Forms.Label lbl_Mexp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_Edid;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_CtTime;
        private System.Windows.Forms.Button btn_Ok;
    }
}