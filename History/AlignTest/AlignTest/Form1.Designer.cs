namespace AlignTest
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
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPkgSizeX = new System.Windows.Forms.TextBox();
            this.txtPkgSizeY = new System.Windows.Forms.TextBox();
            this.txtPkgTeachY = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAlignPos1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAlignPos2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTeachFindEdgeX1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTeachFindEdgeY1 = new System.Windows.Forms.TextBox();
            this.txtTeachFindEdgeY2 = new System.Windows.Forms.TextBox();
            this.txtTeachFindEdgeX2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtStagePkgLoadTheta = new System.Windows.Forms.TextBox();
            this.txtStagePkgLoadX = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtTeachPkgCenY = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtTeachPkgCenX = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtTeachPkgAngle = new System.Windows.Forms.TextBox();
            this.btnTeachPkgCalc = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtOffsetT = new System.Windows.Forms.TextBox();
            this.txtOffsetY = new System.Windows.Forms.TextBox();
            this.txtOffsetX = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.txtFinalT = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.txtFinalY = new System.Windows.Forms.TextBox();
            this.txtFinalX = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtNewPkgCenX = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtNewPkgAngle = new System.Windows.Forms.TextBox();
            this.txtNewPkgCenY = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.btnNewPkgCalc = new System.Windows.Forms.Button();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txtNewFindEdgeY2 = new System.Windows.Forms.TextBox();
            this.txtNewFindEdgeX2 = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtNewFindEdgeY1 = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.txtNewFindEdgeX1 = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(24, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "자재 사이즈 가로 (X축)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(24, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "자재 사이즈 세로 (Y축)";
            // 
            // txtPkgSizeX
            // 
            this.txtPkgSizeX.Location = new System.Drawing.Point(174, 33);
            this.txtPkgSizeX.Name = "txtPkgSizeX";
            this.txtPkgSizeX.ReadOnly = true;
            this.txtPkgSizeX.Size = new System.Drawing.Size(100, 21);
            this.txtPkgSizeX.TabIndex = 2;
            this.txtPkgSizeX.Text = "232";
            this.txtPkgSizeX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPkgSizeY
            // 
            this.txtPkgSizeY.Location = new System.Drawing.Point(174, 60);
            this.txtPkgSizeY.Name = "txtPkgSizeY";
            this.txtPkgSizeY.ReadOnly = true;
            this.txtPkgSizeY.Size = new System.Drawing.Size(100, 21);
            this.txtPkgSizeY.TabIndex = 3;
            this.txtPkgSizeY.Text = "193";
            this.txtPkgSizeY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPkgTeachY
            // 
            this.txtPkgTeachY.Location = new System.Drawing.Point(174, 107);
            this.txtPkgTeachY.Name = "txtPkgTeachY";
            this.txtPkgTeachY.ReadOnly = true;
            this.txtPkgTeachY.Size = new System.Drawing.Size(100, 21);
            this.txtPkgTeachY.TabIndex = 5;
            this.txtPkgTeachY.Text = "177.587";
            this.txtPkgTeachY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(24, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "자재중심 Teaching Y";
            // 
            // txtAlignPos1
            // 
            this.txtAlignPos1.Location = new System.Drawing.Point(174, 134);
            this.txtAlignPos1.Name = "txtAlignPos1";
            this.txtAlignPos1.ReadOnly = true;
            this.txtAlignPos1.Size = new System.Drawing.Size(100, 21);
            this.txtAlignPos1.TabIndex = 7;
            this.txtAlignPos1.Text = "78.531";
            this.txtAlignPos1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(24, 137);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "얼라인 위치 1 Y";
            // 
            // txtAlignPos2
            // 
            this.txtAlignPos2.Location = new System.Drawing.Point(174, 161);
            this.txtAlignPos2.Name = "txtAlignPos2";
            this.txtAlignPos2.ReadOnly = true;
            this.txtAlignPos2.Size = new System.Drawing.Size(100, 21);
            this.txtAlignPos2.TabIndex = 9;
            this.txtAlignPos2.Tag = "";
            this.txtAlignPos2.Text = "270.353";
            this.txtAlignPos2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(24, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "얼라인 위치 2 Y";
            // 
            // txtTeachFindEdgeX1
            // 
            this.txtTeachFindEdgeX1.Location = new System.Drawing.Point(293, 229);
            this.txtTeachFindEdgeX1.Name = "txtTeachFindEdgeX1";
            this.txtTeachFindEdgeX1.ReadOnly = true;
            this.txtTeachFindEdgeX1.Size = new System.Drawing.Size(70, 21);
            this.txtTeachFindEdgeX1.TabIndex = 11;
            this.txtTeachFindEdgeX1.Text = "-2.075";
            this.txtTeachFindEdgeX1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(6, 232);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(258, 12);
            this.label6.TabIndex = 10;
            this.label6.Text = "(역으로 초기 셋팅) 티칭 화면 중심부터 Edge 1";
            // 
            // txtTeachFindEdgeY1
            // 
            this.txtTeachFindEdgeY1.Location = new System.Drawing.Point(368, 229);
            this.txtTeachFindEdgeY1.Name = "txtTeachFindEdgeY1";
            this.txtTeachFindEdgeY1.ReadOnly = true;
            this.txtTeachFindEdgeY1.Size = new System.Drawing.Size(70, 21);
            this.txtTeachFindEdgeY1.TabIndex = 12;
            this.txtTeachFindEdgeY1.Text = "-1.556";
            this.txtTeachFindEdgeY1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTeachFindEdgeY2
            // 
            this.txtTeachFindEdgeY2.Location = new System.Drawing.Point(368, 256);
            this.txtTeachFindEdgeY2.Name = "txtTeachFindEdgeY2";
            this.txtTeachFindEdgeY2.ReadOnly = true;
            this.txtTeachFindEdgeY2.Size = new System.Drawing.Size(70, 21);
            this.txtTeachFindEdgeY2.TabIndex = 15;
            this.txtTeachFindEdgeY2.Text = "-4.734";
            this.txtTeachFindEdgeY2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTeachFindEdgeX2
            // 
            this.txtTeachFindEdgeX2.Location = new System.Drawing.Point(293, 256);
            this.txtTeachFindEdgeX2.Name = "txtTeachFindEdgeX2";
            this.txtTeachFindEdgeX2.ReadOnly = true;
            this.txtTeachFindEdgeX2.Size = new System.Drawing.Size(70, 21);
            this.txtTeachFindEdgeX2.TabIndex = 14;
            this.txtTeachFindEdgeX2.Text = "-1.816";
            this.txtTeachFindEdgeX2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(6, 259);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(258, 12);
            this.label7.TabIndex = 13;
            this.label7.Text = "(역으로 초기 셋팅) 티칭 화면 중심부터 Edge 2";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(320, 214);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(14, 12);
            this.label8.TabIndex = 16;
            this.label8.Text = "X";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(390, 214);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(14, 12);
            this.label9.TabIndex = 17;
            this.label9.Text = "Y";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.Location = new System.Drawing.Point(607, 18);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(37, 12);
            this.label10.TabIndex = 22;
            this.label10.Text = "Theta";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label11.Location = new System.Drawing.Point(518, 18);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(13, 12);
            this.label11.TabIndex = 21;
            this.label11.Text = "X";
            // 
            // txtStagePkgLoadTheta
            // 
            this.txtStagePkgLoadTheta.Location = new System.Drawing.Point(579, 33);
            this.txtStagePkgLoadTheta.Name = "txtStagePkgLoadTheta";
            this.txtStagePkgLoadTheta.ReadOnly = true;
            this.txtStagePkgLoadTheta.Size = new System.Drawing.Size(100, 21);
            this.txtStagePkgLoadTheta.TabIndex = 20;
            this.txtStagePkgLoadTheta.Text = "0.09";
            this.txtStagePkgLoadTheta.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtStagePkgLoadX
            // 
            this.txtStagePkgLoadX.Location = new System.Drawing.Point(473, 33);
            this.txtStagePkgLoadX.Name = "txtStagePkgLoadX";
            this.txtStagePkgLoadX.ReadOnly = true;
            this.txtStagePkgLoadX.Size = new System.Drawing.Size(100, 21);
            this.txtStagePkgLoadX.TabIndex = 19;
            this.txtStagePkgLoadX.Text = "2.013";
            this.txtStagePkgLoadX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(334, 42);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(133, 12);
            this.label12.TabIndex = 18;
            this.label12.Text = "스테이지 자재받는 위치";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.txtStagePkgLoadX);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtStagePkgLoadTheta);
            this.groupBox1.Controls.Add(this.btnTeachPkgCalc);
            this.groupBox1.Controls.Add(this.txtPkgSizeX);
            this.groupBox1.Controls.Add(this.txtPkgSizeY);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtPkgTeachY);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtTeachFindEdgeY2);
            this.groupBox1.Controls.Add(this.txtAlignPos1);
            this.groupBox1.Controls.Add(this.txtTeachFindEdgeX2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtAlignPos2);
            this.groupBox1.Controls.Add(this.txtTeachFindEdgeY1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtTeachFindEdgeX1);
            this.groupBox1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(691, 327);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "역방향으로 자재 가져와서 티칭된 정보";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.txtTeachPkgCenY);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.txtTeachPkgCenX);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.txtTeachPkgAngle);
            this.groupBox3.Location = new System.Drawing.Point(483, 66);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(195, 115);
            this.groupBox3.TabIndex = 23;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "티칭 자재의 중심과 각도";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label16.Location = new System.Drawing.Point(137, 24);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(13, 12);
            this.label16.TabIndex = 24;
            this.label16.Text = "Y";
            // 
            // txtTeachPkgCenY
            // 
            this.txtTeachPkgCenY.Location = new System.Drawing.Point(120, 40);
            this.txtTeachPkgCenY.Name = "txtTeachPkgCenY";
            this.txtTeachPkgCenY.ReadOnly = true;
            this.txtTeachPkgCenY.Size = new System.Drawing.Size(59, 21);
            this.txtTeachPkgCenY.TabIndex = 23;
            this.txtTeachPkgCenY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label15.Location = new System.Drawing.Point(77, 24);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(13, 12);
            this.label15.TabIndex = 22;
            this.label15.Text = "X";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(9, 42);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(29, 12);
            this.label13.TabIndex = 10;
            this.label13.Text = "중심";
            // 
            // txtTeachPkgCenX
            // 
            this.txtTeachPkgCenX.Location = new System.Drawing.Point(55, 39);
            this.txtTeachPkgCenX.Name = "txtTeachPkgCenX";
            this.txtTeachPkgCenX.ReadOnly = true;
            this.txtTeachPkgCenX.Size = new System.Drawing.Size(59, 21);
            this.txtTeachPkgCenX.TabIndex = 11;
            this.txtTeachPkgCenX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label14.Location = new System.Drawing.Point(9, 86);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(29, 12);
            this.label14.TabIndex = 12;
            this.label14.Text = "각도";
            // 
            // txtTeachPkgAngle
            // 
            this.txtTeachPkgAngle.Location = new System.Drawing.Point(55, 77);
            this.txtTeachPkgAngle.Name = "txtTeachPkgAngle";
            this.txtTeachPkgAngle.ReadOnly = true;
            this.txtTeachPkgAngle.Size = new System.Drawing.Size(59, 21);
            this.txtTeachPkgAngle.TabIndex = 13;
            this.txtTeachPkgAngle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnTeachPkgCalc
            // 
            this.btnTeachPkgCalc.Location = new System.Drawing.Point(473, 219);
            this.btnTeachPkgCalc.Name = "btnTeachPkgCalc";
            this.btnTeachPkgCalc.Size = new System.Drawing.Size(206, 90);
            this.btnTeachPkgCalc.TabIndex = 0;
            this.btnTeachPkgCalc.Text = "(1) 티칭정보 적용";
            this.btnTeachPkgCalc.UseVisualStyleBackColor = true;
            this.btnTeachPkgCalc.Click += new System.EventHandler(this.btnTeachPkgCalc_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtOffsetT);
            this.groupBox2.Controls.Add(this.txtOffsetY);
            this.groupBox2.Controls.Add(this.txtOffsetX);
            this.groupBox2.Controls.Add(this.label29);
            this.groupBox2.Controls.Add(this.label28);
            this.groupBox2.Controls.Add(this.txtFinalT);
            this.groupBox2.Controls.Add(this.label26);
            this.groupBox2.Controls.Add(this.label27);
            this.groupBox2.Controls.Add(this.txtFinalY);
            this.groupBox2.Controls.Add(this.txtFinalX);
            this.groupBox2.Controls.Add(this.label25);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.btnNewPkgCalc);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.txtNewFindEdgeY2);
            this.groupBox2.Controls.Add(this.txtNewFindEdgeX2);
            this.groupBox2.Controls.Add(this.label23);
            this.groupBox2.Controls.Add(this.txtNewFindEdgeY1);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.txtNewFindEdgeX1);
            this.groupBox2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.Location = new System.Drawing.Point(12, 346);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(691, 326);
            this.groupBox2.TabIndex = 24;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "새로 투입된 자재";
            // 
            // txtOffsetT
            // 
            this.txtOffsetT.BackColor = System.Drawing.Color.Salmon;
            this.txtOffsetT.Location = new System.Drawing.Point(603, 285);
            this.txtOffsetT.Name = "txtOffsetT";
            this.txtOffsetT.ReadOnly = true;
            this.txtOffsetT.Size = new System.Drawing.Size(70, 21);
            this.txtOffsetT.TabIndex = 43;
            this.txtOffsetT.Text = "0";
            this.txtOffsetT.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtOffsetY
            // 
            this.txtOffsetY.BackColor = System.Drawing.Color.Salmon;
            this.txtOffsetY.Location = new System.Drawing.Point(527, 284);
            this.txtOffsetY.Name = "txtOffsetY";
            this.txtOffsetY.ReadOnly = true;
            this.txtOffsetY.Size = new System.Drawing.Size(70, 21);
            this.txtOffsetY.TabIndex = 42;
            this.txtOffsetY.Text = "0";
            this.txtOffsetY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtOffsetX
            // 
            this.txtOffsetX.BackColor = System.Drawing.Color.Salmon;
            this.txtOffsetX.Location = new System.Drawing.Point(448, 284);
            this.txtOffsetX.Name = "txtOffsetX";
            this.txtOffsetX.ReadOnly = true;
            this.txtOffsetX.Size = new System.Drawing.Size(70, 21);
            this.txtOffsetX.TabIndex = 41;
            this.txtOffsetX.Text = "0";
            this.txtOffsetX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label29.Location = new System.Drawing.Point(2, 287);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(443, 12);
            this.label29.TabIndex = 40;
            this.label29.Text = "(기구 회전 중심 확인 안함) 티칭자재 정보에서 새로운 자재 정보의 Offset";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(625, 229);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(14, 12);
            this.label28.TabIndex = 39;
            this.label28.Text = "T";
            // 
            // txtFinalT
            // 
            this.txtFinalT.BackColor = System.Drawing.Color.Salmon;
            this.txtFinalT.Location = new System.Drawing.Point(603, 244);
            this.txtFinalT.Name = "txtFinalT";
            this.txtFinalT.ReadOnly = true;
            this.txtFinalT.Size = new System.Drawing.Size(70, 21);
            this.txtFinalT.TabIndex = 38;
            this.txtFinalT.Text = "0";
            this.txtFinalT.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(549, 228);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(14, 12);
            this.label26.TabIndex = 37;
            this.label26.Text = "Y";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(475, 228);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(14, 12);
            this.label27.TabIndex = 36;
            this.label27.Text = "X";
            // 
            // txtFinalY
            // 
            this.txtFinalY.BackColor = System.Drawing.Color.Salmon;
            this.txtFinalY.Location = new System.Drawing.Point(527, 243);
            this.txtFinalY.Name = "txtFinalY";
            this.txtFinalY.ReadOnly = true;
            this.txtFinalY.Size = new System.Drawing.Size(70, 21);
            this.txtFinalY.TabIndex = 35;
            this.txtFinalY.Text = "0";
            this.txtFinalY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtFinalX
            // 
            this.txtFinalX.BackColor = System.Drawing.Color.Salmon;
            this.txtFinalX.Location = new System.Drawing.Point(448, 243);
            this.txtFinalX.Name = "txtFinalX";
            this.txtFinalX.ReadOnly = true;
            this.txtFinalX.Size = new System.Drawing.Size(70, 21);
            this.txtFinalX.TabIndex = 34;
            this.txtFinalX.Text = "0";
            this.txtFinalX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label25.Location = new System.Drawing.Point(2, 247);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(399, 12);
            this.label25.TabIndex = 33;
            this.label25.Text = "(회전 중심 확인 후) 티칭자재 정보에서 새로운 자재 정보의 Offset";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtNewPkgCenX);
            this.groupBox4.Controls.Add(this.label17);
            this.groupBox4.Controls.Add(this.txtNewPkgAngle);
            this.groupBox4.Controls.Add(this.txtNewPkgCenY);
            this.groupBox4.Controls.Add(this.label22);
            this.groupBox4.Controls.Add(this.label18);
            this.groupBox4.Controls.Add(this.label21);
            this.groupBox4.Location = new System.Drawing.Point(484, 21);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(195, 115);
            this.groupBox4.TabIndex = 32;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "새로운 자재의 중심과 각도";
            // 
            // txtNewPkgCenX
            // 
            this.txtNewPkgCenX.Location = new System.Drawing.Point(59, 35);
            this.txtNewPkgCenX.Name = "txtNewPkgCenX";
            this.txtNewPkgCenX.ReadOnly = true;
            this.txtNewPkgCenX.Size = new System.Drawing.Size(59, 21);
            this.txtNewPkgCenX.TabIndex = 26;
            this.txtNewPkgCenX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label17.Location = new System.Drawing.Point(141, 20);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(13, 12);
            this.label17.TabIndex = 31;
            this.label17.Text = "Y";
            // 
            // txtNewPkgAngle
            // 
            this.txtNewPkgAngle.Location = new System.Drawing.Point(59, 73);
            this.txtNewPkgAngle.Name = "txtNewPkgAngle";
            this.txtNewPkgAngle.ReadOnly = true;
            this.txtNewPkgAngle.Size = new System.Drawing.Size(59, 21);
            this.txtNewPkgAngle.TabIndex = 28;
            this.txtNewPkgAngle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtNewPkgCenY
            // 
            this.txtNewPkgCenY.Location = new System.Drawing.Point(124, 36);
            this.txtNewPkgCenY.Name = "txtNewPkgCenY";
            this.txtNewPkgCenY.ReadOnly = true;
            this.txtNewPkgCenY.Size = new System.Drawing.Size(59, 21);
            this.txtNewPkgCenY.TabIndex = 30;
            this.txtNewPkgCenY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label22.Location = new System.Drawing.Point(13, 82);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(29, 12);
            this.label22.TabIndex = 27;
            this.label22.Text = "각도";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label18.Location = new System.Drawing.Point(81, 20);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(13, 12);
            this.label18.TabIndex = 29;
            this.label18.Text = "X";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label21.Location = new System.Drawing.Point(13, 38);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(29, 12);
            this.label21.TabIndex = 25;
            this.label21.Text = "중심";
            // 
            // btnNewPkgCalc
            // 
            this.btnNewPkgCalc.Location = new System.Drawing.Point(164, 102);
            this.btnNewPkgCalc.Name = "btnNewPkgCalc";
            this.btnNewPkgCalc.Size = new System.Drawing.Size(206, 90);
            this.btnNewPkgCalc.TabIndex = 18;
            this.btnNewPkgCalc.Text = "(2) 새로운자재 Offset 계산";
            this.btnNewPkgCalc.UseVisualStyleBackColor = true;
            this.btnNewPkgCalc.Click += new System.EventHandler(this.btnNewPkgCalc_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(322, 21);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(14, 12);
            this.label19.TabIndex = 17;
            this.label19.Text = "Y";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(253, 21);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(14, 12);
            this.label20.TabIndex = 16;
            this.label20.Text = "X";
            // 
            // txtNewFindEdgeY2
            // 
            this.txtNewFindEdgeY2.Location = new System.Drawing.Point(300, 63);
            this.txtNewFindEdgeY2.Name = "txtNewFindEdgeY2";
            this.txtNewFindEdgeY2.Size = new System.Drawing.Size(70, 21);
            this.txtNewFindEdgeY2.TabIndex = 15;
            this.txtNewFindEdgeY2.Text = "4.734";
            this.txtNewFindEdgeY2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtNewFindEdgeX2
            // 
            this.txtNewFindEdgeX2.Location = new System.Drawing.Point(226, 63);
            this.txtNewFindEdgeX2.Name = "txtNewFindEdgeX2";
            this.txtNewFindEdgeX2.Size = new System.Drawing.Size(70, 21);
            this.txtNewFindEdgeX2.TabIndex = 14;
            this.txtNewFindEdgeX2.Text = "1.816";
            this.txtNewFindEdgeX2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label23.Location = new System.Drawing.Point(11, 66);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(188, 12);
            this.label23.TabIndex = 13;
            this.label23.Text = "새로운자재 화면 중심부터 Edge 2";
            // 
            // txtNewFindEdgeY1
            // 
            this.txtNewFindEdgeY1.Location = new System.Drawing.Point(300, 36);
            this.txtNewFindEdgeY1.Name = "txtNewFindEdgeY1";
            this.txtNewFindEdgeY1.Size = new System.Drawing.Size(70, 21);
            this.txtNewFindEdgeY1.TabIndex = 12;
            this.txtNewFindEdgeY1.Text = "1.556";
            this.txtNewFindEdgeY1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label24.Location = new System.Drawing.Point(11, 39);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(188, 12);
            this.label24.TabIndex = 10;
            this.label24.Text = "새로운자재 화면 중심부터 Edge 1";
            // 
            // txtNewFindEdgeX1
            // 
            this.txtNewFindEdgeX1.Location = new System.Drawing.Point(226, 36);
            this.txtNewFindEdgeX1.Name = "txtNewFindEdgeX1";
            this.txtNewFindEdgeX1.Size = new System.Drawing.Size(70, 21);
            this.txtNewFindEdgeX1.TabIndex = 11;
            this.txtNewFindEdgeX1.Text = "2.075";
            this.txtNewFindEdgeX1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 685);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPkgSizeX;
        private System.Windows.Forms.TextBox txtPkgSizeY;
        private System.Windows.Forms.TextBox txtPkgTeachY;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAlignPos1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAlignPos2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTeachFindEdgeX1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTeachFindEdgeY1;
        private System.Windows.Forms.TextBox txtTeachFindEdgeY2;
        private System.Windows.Forms.TextBox txtTeachFindEdgeX2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtStagePkgLoadTheta;
        private System.Windows.Forms.TextBox txtStagePkgLoadX;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtTeachPkgCenY;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtTeachPkgCenX;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtTeachPkgAngle;
        private System.Windows.Forms.Button btnTeachPkgCalc;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtNewFindEdgeY2;
        private System.Windows.Forms.TextBox txtNewFindEdgeX2;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtNewFindEdgeY1;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtNewFindEdgeX1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtNewPkgCenY;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtNewPkgCenX;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtNewPkgAngle;
        private System.Windows.Forms.Button btnNewPkgCalc;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox txtFinalT;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox txtFinalY;
        private System.Windows.Forms.TextBox txtFinalX;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtOffsetT;
        private System.Windows.Forms.TextBox txtOffsetY;
        private System.Windows.Forms.TextBox txtOffsetX;
        private System.Windows.Forms.Label label29;
    }
}

