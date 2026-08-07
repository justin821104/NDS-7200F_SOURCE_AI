namespace TeknixHalcon
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.hWindowControl1 = new HalconDotNet.HWindowControl();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.ModelFind = new System.Windows.Forms.Button();
            this.StandScoreV = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ResultScore = new System.Windows.Forms.TextBox();
            this.Exit = new System.Windows.Forms.Button();
            this.hWindowControl2 = new HalconDotNet.HWindowControl();
            this.SuspendLayout();
            // 
            // hWindowControl1
            // 
            this.hWindowControl1.BackColor = System.Drawing.Color.Black;
            this.hWindowControl1.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl1.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl1.Location = new System.Drawing.Point(6, 7);
            this.hWindowControl1.Name = "hWindowControl1";
            this.hWindowControl1.Size = new System.Drawing.Size(419, 460);
            this.hWindowControl1.TabIndex = 0;
            this.hWindowControl1.WindowSize = new System.Drawing.Size(419, 460);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(439, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(96, 39);
            this.button1.TabIndex = 1;
            this.button1.Text = "이미지 로드";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(439, 54);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(96, 39);
            this.button2.TabIndex = 2;
            this.button2.Text = "모델 생성";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // ModelFind
            // 
            this.ModelFind.Location = new System.Drawing.Point(439, 100);
            this.ModelFind.Name = "ModelFind";
            this.ModelFind.Size = new System.Drawing.Size(96, 39);
            this.ModelFind.TabIndex = 3;
            this.ModelFind.Text = "모델 찾기";
            this.ModelFind.UseVisualStyleBackColor = true;
            this.ModelFind.Click += new System.EventHandler(this.ModelFind_Click);
            // 
            // StandScoreV
            // 
            this.StandScoreV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.StandScoreV.Location = new System.Drawing.Point(444, 192);
            this.StandScoreV.Name = "StandScoreV";
            this.StandScoreV.Size = new System.Drawing.Size(97, 20);
            this.StandScoreV.TabIndex = 4;
            this.StandScoreV.Text = "0.5";
            this.StandScoreV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(441, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "점수 설정 (모델: 1)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(437, 234);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "점수 결과 (모델: 1)";
            // 
            // ResultScore
            // 
            this.ResultScore.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ResultScore.Location = new System.Drawing.Point(444, 264);
            this.ResultScore.Name = "ResultScore";
            this.ResultScore.ReadOnly = true;
            this.ResultScore.Size = new System.Drawing.Size(97, 20);
            this.ResultScore.TabIndex = 7;
            this.ResultScore.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Exit
            // 
            this.Exit.Location = new System.Drawing.Point(439, 296);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(95, 171);
            this.Exit.TabIndex = 8;
            this.Exit.Text = "나가기";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // hWindowControl2
            // 
            this.hWindowControl2.BackColor = System.Drawing.Color.Black;
            this.hWindowControl2.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl2.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl2.Location = new System.Drawing.Point(558, 21);
            this.hWindowControl2.Name = "hWindowControl2";
            this.hWindowControl2.Size = new System.Drawing.Size(152, 157);
            this.hWindowControl2.TabIndex = 9;
            this.hWindowControl2.WindowSize = new System.Drawing.Size(152, 157);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 481);
            this.Controls.Add(this.hWindowControl2);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.ResultScore);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.StandScoreV);
            this.Controls.Add(this.ModelFind);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.hWindowControl1);
            this.Name = "Form1";
            this.Text = "HALCON SHAPE MATCHING";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private HalconDotNet.HWindowControl hWindowControl1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button ModelFind;
        private System.Windows.Forms.TextBox StandScoreV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox ResultScore;
        private System.Windows.Forms.Button Exit;
        private HalconDotNet.HWindowControl hWindowControl2;
    }
}

