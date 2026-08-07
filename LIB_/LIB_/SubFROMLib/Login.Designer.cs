namespace LIB_.SubFROMLib
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.tmrLogin = new System.Windows.Forms.Timer(this.components);
            this.BTN_PasswordChenge = new System.Windows.Forms.Button();
            this.BTN_LOGIN = new System.Windows.Forms.Button();
            this.txtPassWord = new System.Windows.Forms.TextBox();
            this.btn_Master = new System.Windows.Forms.Button();
            this.btn_Maint = new System.Windows.Forms.Button();
            this.btn_Opp = new System.Windows.Forms.Button();
            this.lbVer = new System.Windows.Forms.Label();
            this.LBL_IO_MODULE = new System.Windows.Forms.Label();
            this.LBL_MC = new System.Windows.Forms.Label();
            this.LBL_HALCON = new System.Windows.Forms.Label();
            this.LBL_INFO_TABLE_TH = new System.Windows.Forms.Label();
            this.LBL_INFO_LED_CONTROLOR = new System.Windows.Forms.Label();
            this.LBL_INFO_CONTACT = new System.Windows.Forms.Label();
            this.LBL_INFO_MAPPING_CAM = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tmrLogin
            // 
            this.tmrLogin.Interval = 500;
            this.tmrLogin.Tick += new System.EventHandler(this.TimerLogin_Tick);
            // 
            // BTN_PasswordChenge
            // 
            this.BTN_PasswordChenge.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BTN_PasswordChenge, "BTN_PasswordChenge");
            this.BTN_PasswordChenge.ForeColor = System.Drawing.Color.Black;
            this.BTN_PasswordChenge.Name = "BTN_PasswordChenge";
            this.BTN_PasswordChenge.UseVisualStyleBackColor = false;
            this.BTN_PasswordChenge.Click += new System.EventHandler(this.LOGIN_CLICK);
            // 
            // BTN_LOGIN
            // 
            this.BTN_LOGIN.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BTN_LOGIN, "BTN_LOGIN");
            this.BTN_LOGIN.ForeColor = System.Drawing.Color.Black;
            this.BTN_LOGIN.Name = "BTN_LOGIN";
            this.BTN_LOGIN.UseVisualStyleBackColor = false;
            this.BTN_LOGIN.Click += new System.EventHandler(this.LOGIN_CLICK);
            // 
            // txtPassWord
            // 
            resources.ApplyResources(this.txtPassWord, "txtPassWord");
            this.txtPassWord.Name = "txtPassWord";
            this.txtPassWord.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.PassWord_KeyPress);
            // 
            // btn_Master
            // 
            this.btn_Master.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btn_Master, "btn_Master");
            this.btn_Master.Name = "btn_Master";
            this.btn_Master.Tag = "2";
            this.btn_Master.UseVisualStyleBackColor = false;
            this.btn_Master.Click += new System.EventHandler(this.LogInLevel_CLICK);
            // 
            // btn_Maint
            // 
            this.btn_Maint.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btn_Maint, "btn_Maint");
            this.btn_Maint.Name = "btn_Maint";
            this.btn_Maint.Tag = "1";
            this.btn_Maint.UseVisualStyleBackColor = false;
            this.btn_Maint.Click += new System.EventHandler(this.LogInLevel_CLICK);
            // 
            // btn_Opp
            // 
            this.btn_Opp.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            resources.ApplyResources(this.btn_Opp, "btn_Opp");
            this.btn_Opp.Name = "btn_Opp";
            this.btn_Opp.Tag = "0";
            this.btn_Opp.UseVisualStyleBackColor = false;
            this.btn_Opp.Click += new System.EventHandler(this.LogInLevel_CLICK);
            // 
            // lbVer
            // 
            resources.ApplyResources(this.lbVer, "lbVer");
            this.lbVer.Name = "lbVer";
            // 
            // LBL_IO_MODULE
            // 
            resources.ApplyResources(this.LBL_IO_MODULE, "LBL_IO_MODULE");
            this.LBL_IO_MODULE.Name = "LBL_IO_MODULE";
            // 
            // LBL_MC
            // 
            resources.ApplyResources(this.LBL_MC, "LBL_MC");
            this.LBL_MC.ForeColor = System.Drawing.Color.Red;
            this.LBL_MC.Name = "LBL_MC";
            // 
            // LBL_HALCON
            // 
            resources.ApplyResources(this.LBL_HALCON, "LBL_HALCON");
            this.LBL_HALCON.Name = "LBL_HALCON";
            // 
            // LBL_INFO_TABLE_TH
            // 
            resources.ApplyResources(this.LBL_INFO_TABLE_TH, "LBL_INFO_TABLE_TH");
            this.LBL_INFO_TABLE_TH.Name = "LBL_INFO_TABLE_TH";
            // 
            // LBL_INFO_LED_CONTROLOR
            // 
            resources.ApplyResources(this.LBL_INFO_LED_CONTROLOR, "LBL_INFO_LED_CONTROLOR");
            this.LBL_INFO_LED_CONTROLOR.Name = "LBL_INFO_LED_CONTROLOR";
            // 
            // LBL_INFO_CONTACT
            // 
            resources.ApplyResources(this.LBL_INFO_CONTACT, "LBL_INFO_CONTACT");
            this.LBL_INFO_CONTACT.Name = "LBL_INFO_CONTACT";
            // 
            // LBL_INFO_MAPPING_CAM
            // 
            resources.ApplyResources(this.LBL_INFO_MAPPING_CAM, "LBL_INFO_MAPPING_CAM");
            this.LBL_INFO_MAPPING_CAM.Name = "LBL_INFO_MAPPING_CAM";
            // 
            // Login
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Silver;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.LBL_INFO_TABLE_TH);
            this.Controls.Add(this.LBL_INFO_LED_CONTROLOR);
            this.Controls.Add(this.LBL_INFO_CONTACT);
            this.Controls.Add(this.LBL_INFO_MAPPING_CAM);
            this.Controls.Add(this.LBL_HALCON);
            this.Controls.Add(this.LBL_MC);
            this.Controls.Add(this.LBL_IO_MODULE);
            this.Controls.Add(this.lbVer);
            this.Controls.Add(this.BTN_PasswordChenge);
            this.Controls.Add(this.BTN_LOGIN);
            this.Controls.Add(this.txtPassWord);
            this.Controls.Add(this.btn_Master);
            this.Controls.Add(this.btn_Maint);
            this.Controls.Add(this.btn_Opp);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button BTN_PasswordChenge;
        internal System.Windows.Forms.Button BTN_LOGIN;
        internal System.Windows.Forms.TextBox txtPassWord;
        private System.Windows.Forms.Button btn_Master;
        private System.Windows.Forms.Button btn_Maint;
        private System.Windows.Forms.Button btn_Opp;
        public System.Windows.Forms.Timer tmrLogin;
        private System.Windows.Forms.Label lbVer;
        private System.Windows.Forms.Label LBL_IO_MODULE;
        private System.Windows.Forms.Label LBL_MC;
        private System.Windows.Forms.Label LBL_HALCON;
        private System.Windows.Forms.Label LBL_INFO_TABLE_TH;
        private System.Windows.Forms.Label LBL_INFO_LED_CONTROLOR;
        private System.Windows.Forms.Label LBL_INFO_CONTACT;
        private System.Windows.Forms.Label LBL_INFO_MAPPING_CAM;
    }
}