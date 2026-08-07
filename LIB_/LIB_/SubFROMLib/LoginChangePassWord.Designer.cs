namespace LIB_.SubFROMLib
{
    partial class LoginChangePassWord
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginChangePassWord));
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.txtCheckNewPassWord = new System.Windows.Forms.TextBox();
            this.txtNewPassWord = new System.Windows.Forms.TextBox();
            this.txtOldPassWord = new System.Windows.Forms.TextBox();
            this.lbNewPasswordCheck = new System.Windows.Forms.Label();
            this.lbNewPassword = new System.Windows.Forms.Label();
            this.lbOldPassword = new System.Windows.Forms.Label();
            this.lblPassWord = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.White;
            this.btn_Save.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.Image = ((System.Drawing.Image)(resources.GetObject("btn_Save.Image")));
            this.btn_Save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_Save.Location = new System.Drawing.Point(5, 186);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Padding = new System.Windows.Forms.Padding(5);
            this.btn_Save.Size = new System.Drawing.Size(228, 61);
            this.btn_Save.TabIndex = 417;
            this.btn_Save.Text = "SAVE ";
            this.btn_Save.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.Password_Click);
            // 
            // btn_Exit
            // 
            this.btn_Exit.BackColor = System.Drawing.Color.White;
            this.btn_Exit.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
            this.btn_Exit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_Exit.Location = new System.Drawing.Point(239, 186);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Padding = new System.Windows.Forms.Padding(5);
            this.btn_Exit.Size = new System.Drawing.Size(228, 61);
            this.btn_Exit.TabIndex = 418;
            this.btn_Exit.Text = "RETURN ";
            this.btn_Exit.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btn_Exit.UseVisualStyleBackColor = false;
            this.btn_Exit.Click += new System.EventHandler(this.Password_Click);
            // 
            // txtCheckNewPassWord
            // 
            this.txtCheckNewPassWord.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCheckNewPassWord.Location = new System.Drawing.Point(249, 146);
            this.txtCheckNewPassWord.Name = "txtCheckNewPassWord";
            this.txtCheckNewPassWord.PasswordChar = '*';
            this.txtCheckNewPassWord.Size = new System.Drawing.Size(218, 36);
            this.txtCheckNewPassWord.TabIndex = 416;
            this.txtCheckNewPassWord.Text = "0000";
            this.txtCheckNewPassWord.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtNewPassWord
            // 
            this.txtNewPassWord.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPassWord.Location = new System.Drawing.Point(249, 107);
            this.txtNewPassWord.Name = "txtNewPassWord";
            this.txtNewPassWord.PasswordChar = '*';
            this.txtNewPassWord.Size = new System.Drawing.Size(218, 36);
            this.txtNewPassWord.TabIndex = 415;
            this.txtNewPassWord.Text = "0000";
            this.txtNewPassWord.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtOldPassWord
            // 
            this.txtOldPassWord.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOldPassWord.Location = new System.Drawing.Point(249, 68);
            this.txtOldPassWord.Name = "txtOldPassWord";
            this.txtOldPassWord.PasswordChar = '*';
            this.txtOldPassWord.Size = new System.Drawing.Size(218, 36);
            this.txtOldPassWord.TabIndex = 414;
            this.txtOldPassWord.Text = "0000";
            this.txtOldPassWord.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbNewPasswordCheck
            // 
            this.lbNewPasswordCheck.BackColor = System.Drawing.Color.Gray;
            this.lbNewPasswordCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNewPasswordCheck.ForeColor = System.Drawing.Color.Black;
            this.lbNewPasswordCheck.Location = new System.Drawing.Point(4, 146);
            this.lbNewPasswordCheck.Name = "lbNewPasswordCheck";
            this.lbNewPasswordCheck.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbNewPasswordCheck.Size = new System.Drawing.Size(242, 36);
            this.lbNewPasswordCheck.TabIndex = 413;
            this.lbNewPasswordCheck.Text = "NEW PASSWORD CHECK";
            this.lbNewPasswordCheck.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbNewPassword
            // 
            this.lbNewPassword.BackColor = System.Drawing.Color.Gray;
            this.lbNewPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNewPassword.ForeColor = System.Drawing.Color.Black;
            this.lbNewPassword.Location = new System.Drawing.Point(4, 107);
            this.lbNewPassword.Name = "lbNewPassword";
            this.lbNewPassword.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbNewPassword.Size = new System.Drawing.Size(242, 36);
            this.lbNewPassword.TabIndex = 412;
            this.lbNewPassword.Text = "NEW PASSWORD";
            this.lbNewPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbOldPassword
            // 
            this.lbOldPassword.BackColor = System.Drawing.Color.Gray;
            this.lbOldPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOldPassword.ForeColor = System.Drawing.Color.Black;
            this.lbOldPassword.Location = new System.Drawing.Point(4, 68);
            this.lbOldPassword.Name = "lbOldPassword";
            this.lbOldPassword.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbOldPassword.Size = new System.Drawing.Size(242, 36);
            this.lbOldPassword.TabIndex = 411;
            this.lbOldPassword.Text = "OLD PASSWORD";
            this.lbOldPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPassWord
            // 
            this.lblPassWord.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.lblPassWord.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassWord.ForeColor = System.Drawing.Color.Red;
            this.lblPassWord.Location = new System.Drawing.Point(0, 0);
            this.lblPassWord.Name = "lblPassWord";
            this.lblPassWord.Size = new System.Drawing.Size(471, 65);
            this.lblPassWord.TabIndex = 410;
            this.lblPassWord.Text = "PASSWORD CHANGE";
            this.lblPassWord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoginChangePassWord
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(471, 251);
            this.ControlBox = false;
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.btn_Exit);
            this.Controls.Add(this.txtCheckNewPassWord);
            this.Controls.Add(this.txtNewPassWord);
            this.Controls.Add(this.txtOldPassWord);
            this.Controls.Add(this.lbNewPasswordCheck);
            this.Controls.Add(this.lbNewPassword);
            this.Controls.Add(this.lbOldPassword);
            this.Controls.Add(this.lblPassWord);
            this.Name = "LoginChangePassWord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PASSWORD CHANGE WINDOW";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.TextBox txtCheckNewPassWord;
        private System.Windows.Forms.TextBox txtNewPassWord;
        private System.Windows.Forms.TextBox txtOldPassWord;
        private System.Windows.Forms.Label lbNewPasswordCheck;
        private System.Windows.Forms.Label lbNewPassword;
        private System.Windows.Forms.Label lbOldPassword;
        private System.Windows.Forms.Label lblPassWord;
    }
}