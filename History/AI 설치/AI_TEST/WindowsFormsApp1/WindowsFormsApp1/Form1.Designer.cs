namespace WindowsFormsApp1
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
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.pnOrigImage = new System.Windows.Forms.Panel();
            this.lbResolution = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txFOV_X = new System.Windows.Forms.TextBox();
            this.txFOV_Y = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.pbxOrigImage = new System.Windows.Forms.PictureBox();
            this.BTN_OPEN_IMAGE = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txWidth = new System.Windows.Forms.TextBox();
            this.txHight = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbResize = new System.Windows.Forms.Label();
            this.lbScale = new System.Windows.Forms.Label();
            this.cbCrossLine = new System.Windows.Forms.CheckBox();
            this.pnOutImage = new System.Windows.Forms.Panel();
            this.pbxOutImage = new System.Windows.Forms.PictureBox();
            this.lbRstPoint = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txMarkHight = new System.Windows.Forms.TextBox();
            this.txMarkWidth = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txSearchHight = new System.Windows.Forms.TextBox();
            this.txSearchWidth = new System.Windows.Forms.TextBox();
            this.lbWidthRange = new System.Windows.Forms.Label();
            this.lbHightRange = new System.Windows.Forms.Label();
            this.ChkSearchRoi = new System.Windows.Forms.CheckBox();
            this.btRun = new System.Windows.Forms.Button();
            this.btStop = new System.Windows.Forms.Button();
            this.ChkAutoRun = new System.Windows.Forms.CheckBox();
            this.btNext = new System.Windows.Forms.Button();
            this.lbStatus = new System.Windows.Forms.Label();
            this.tmr = new System.Windows.Forms.Timer(this.components);
            this.lbImgCnt = new System.Windows.Forms.Label();
            this.btBefore = new System.Windows.Forms.Button();
            this.lbTime = new System.Windows.Forms.Label();
            this.pnOrigImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxOrigImage)).BeginInit();
            this.pnOutImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxOutImage)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(370, 147);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 60);
            this.button1.TabIndex = 0;
            this.button1.Text = "FILTERING (AI)";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pnOrigImage
            // 
            this.pnOrigImage.BackColor = System.Drawing.Color.Black;
            this.pnOrigImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnOrigImage.Controls.Add(this.lbResolution);
            this.pnOrigImage.Controls.Add(this.label3);
            this.pnOrigImage.Controls.Add(this.txFOV_X);
            this.pnOrigImage.Controls.Add(this.txFOV_Y);
            this.pnOrigImage.Controls.Add(this.label10);
            this.pnOrigImage.Controls.Add(this.pbxOrigImage);
            this.pnOrigImage.Controls.Add(this.BTN_OPEN_IMAGE);
            this.pnOrigImage.Controls.Add(this.label1);
            this.pnOrigImage.Controls.Add(this.txWidth);
            this.pnOrigImage.Controls.Add(this.txHight);
            this.pnOrigImage.Controls.Add(this.label2);
            this.pnOrigImage.Controls.Add(this.lbResize);
            this.pnOrigImage.Controls.Add(this.lbScale);
            this.pnOrigImage.Controls.Add(this.cbCrossLine);
            this.pnOrigImage.Location = new System.Drawing.Point(7, 5);
            this.pnOrigImage.Name = "pnOrigImage";
            this.pnOrigImage.Size = new System.Drawing.Size(357, 413);
            this.pnOrigImage.TabIndex = 1;
            // 
            // lbResolution
            // 
            this.lbResolution.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResolution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbResolution.Location = new System.Drawing.Point(126, 322);
            this.lbResolution.Name = "lbResolution";
            this.lbResolution.Size = new System.Drawing.Size(112, 35);
            this.lbResolution.TabIndex = 16;
            this.lbResolution.Text = "Res\' X : 000.000\r\nRes\' Y : 000.000";
            this.lbResolution.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label3.Location = new System.Drawing.Point(8, 321);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 15);
            this.label3.TabIndex = 14;
            this.label3.Text = "FOV X";
            // 
            // txFOV_X
            // 
            this.txFOV_X.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txFOV_X.Location = new System.Drawing.Point(59, 318);
            this.txFOV_X.Name = "txFOV_X";
            this.txFOV_X.Size = new System.Drawing.Size(56, 22);
            this.txFOV_X.TabIndex = 12;
            this.txFOV_X.Text = "2.521";
            this.txFOV_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txFOV_Y
            // 
            this.txFOV_Y.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txFOV_Y.Location = new System.Drawing.Point(59, 341);
            this.txFOV_Y.Name = "txFOV_Y";
            this.txFOV_Y.Size = new System.Drawing.Size(56, 22);
            this.txFOV_Y.TabIndex = 13;
            this.txFOV_Y.Text = "1.82";
            this.txFOV_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label10.Location = new System.Drawing.Point(8, 344);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(40, 15);
            this.label10.TabIndex = 15;
            this.label10.Text = "FOV Y";
            // 
            // pbxOrigImage
            // 
            this.pbxOrigImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbxOrigImage.BackColor = System.Drawing.Color.DimGray;
            this.pbxOrigImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbxOrigImage.Location = new System.Drawing.Point(3, 2);
            this.pbxOrigImage.Name = "pbxOrigImage";
            this.pbxOrigImage.Size = new System.Drawing.Size(350, 263);
            this.pbxOrigImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbxOrigImage.TabIndex = 0;
            this.pbxOrigImage.TabStop = false;
            // 
            // BTN_OPEN_IMAGE
            // 
            this.BTN_OPEN_IMAGE.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BTN_OPEN_IMAGE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_OPEN_IMAGE.Location = new System.Drawing.Point(1, 366);
            this.BTN_OPEN_IMAGE.Name = "BTN_OPEN_IMAGE";
            this.BTN_OPEN_IMAGE.Size = new System.Drawing.Size(354, 44);
            this.BTN_OPEN_IMAGE.TabIndex = 2;
            this.BTN_OPEN_IMAGE.Text = "IMAGE OPEN";
            this.BTN_OPEN_IMAGE.UseVisualStyleBackColor = true;
            this.BTN_OPEN_IMAGE.Click += new System.EventHandler(this.BTN_OPEN_IMAGE_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label1.Location = new System.Drawing.Point(6, 273);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "WIDTH";
            // 
            // txWidth
            // 
            this.txWidth.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txWidth.Location = new System.Drawing.Point(59, 270);
            this.txWidth.Name = "txWidth";
            this.txWidth.Size = new System.Drawing.Size(56, 22);
            this.txWidth.TabIndex = 4;
            this.txWidth.Text = "1440";
            this.txWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txHight
            // 
            this.txHight.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txHight.Location = new System.Drawing.Point(59, 293);
            this.txHight.Name = "txHight";
            this.txHight.Size = new System.Drawing.Size(56, 22);
            this.txHight.TabIndex = 5;
            this.txHight.Text = "1080";
            this.txHight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label2.Location = new System.Drawing.Point(6, 296);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "HIGHT";
            // 
            // lbResize
            // 
            this.lbResize.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lbResize.Location = new System.Drawing.Point(242, 270);
            this.lbResize.Name = "lbResize";
            this.lbResize.Size = new System.Drawing.Size(106, 41);
            this.lbResize.TabIndex = 10;
            this.lbResize.Text = "WIDTH : 000\r\nHIGHT : 000";
            this.lbResize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbScale
            // 
            this.lbScale.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbScale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbScale.Location = new System.Drawing.Point(126, 279);
            this.lbScale.Name = "lbScale";
            this.lbScale.Size = new System.Drawing.Size(106, 23);
            this.lbScale.TabIndex = 11;
            this.lbScale.Text = "000 : 000";
            this.lbScale.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbCrossLine
            // 
            this.cbCrossLine.AutoSize = true;
            this.cbCrossLine.Checked = true;
            this.cbCrossLine.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbCrossLine.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCrossLine.ForeColor = System.Drawing.Color.Yellow;
            this.cbCrossLine.Location = new System.Drawing.Point(257, 340);
            this.cbCrossLine.Name = "cbCrossLine";
            this.cbCrossLine.Size = new System.Drawing.Size(90, 17);
            this.cbCrossLine.TabIndex = 12;
            this.cbCrossLine.Text = "CROSS LINE";
            this.cbCrossLine.UseVisualStyleBackColor = true;
            // 
            // pnOutImage
            // 
            this.pnOutImage.BackColor = System.Drawing.Color.Black;
            this.pnOutImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnOutImage.Controls.Add(this.pbxOutImage);
            this.pnOutImage.Controls.Add(this.lbRstPoint);
            this.pnOutImage.Location = new System.Drawing.Point(494, 5);
            this.pnOutImage.Name = "pnOutImage";
            this.pnOutImage.Size = new System.Drawing.Size(357, 413);
            this.pnOutImage.TabIndex = 3;
            // 
            // pbxOutImage
            // 
            this.pbxOutImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbxOutImage.BackColor = System.Drawing.Color.DimGray;
            this.pbxOutImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbxOutImage.Location = new System.Drawing.Point(3, 2);
            this.pbxOutImage.Name = "pbxOutImage";
            this.pbxOutImage.Size = new System.Drawing.Size(350, 263);
            this.pbxOutImage.TabIndex = 0;
            this.pbxOutImage.TabStop = false;
            // 
            // lbRstPoint
            // 
            this.lbRstPoint.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRstPoint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lbRstPoint.Location = new System.Drawing.Point(3, 280);
            this.lbRstPoint.Name = "lbRstPoint";
            this.lbRstPoint.Size = new System.Drawing.Size(349, 114);
            this.lbRstPoint.TabIndex = 9;
            this.lbRstPoint.Text = "OK / COUNT : 00 / X:00 Y:00";
            this.lbRstPoint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(371, 272);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 15);
            this.label4.TabIndex = 16;
            this.label4.Text = "HIGHT";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(371, 249);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 15);
            this.label5.TabIndex = 15;
            this.label5.Text = "WIDTH";
            // 
            // txMarkHight
            // 
            this.txMarkHight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txMarkHight.Location = new System.Drawing.Point(432, 269);
            this.txMarkHight.Name = "txMarkHight";
            this.txMarkHight.Size = new System.Drawing.Size(56, 21);
            this.txMarkHight.TabIndex = 14;
            this.txMarkHight.Text = "300";
            this.txMarkHight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txMarkWidth
            // 
            this.txMarkWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txMarkWidth.Location = new System.Drawing.Point(432, 246);
            this.txMarkWidth.Name = "txMarkWidth";
            this.txMarkWidth.Size = new System.Drawing.Size(56, 21);
            this.txMarkWidth.TabIndex = 13;
            this.txMarkWidth.Text = "300";
            this.txMarkWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Location = new System.Drawing.Point(370, 220);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(118, 23);
            this.label6.TabIndex = 17;
            this.label6.Text = "MARK ROI";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Location = new System.Drawing.Point(370, 298);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 23);
            this.label7.TabIndex = 22;
            this.label7.Text = "SEARCH ROI";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(371, 350);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 15);
            this.label8.TabIndex = 21;
            this.label8.Text = "HIGHT";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(371, 327);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(46, 15);
            this.label9.TabIndex = 20;
            this.label9.Text = "WIDTH";
            // 
            // txSearchHight
            // 
            this.txSearchHight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txSearchHight.Location = new System.Drawing.Point(432, 347);
            this.txSearchHight.Name = "txSearchHight";
            this.txSearchHight.Size = new System.Drawing.Size(56, 21);
            this.txSearchHight.TabIndex = 19;
            this.txSearchHight.Text = "950";
            this.txSearchHight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txSearchWidth
            // 
            this.txSearchWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txSearchWidth.Location = new System.Drawing.Point(432, 324);
            this.txSearchWidth.Name = "txSearchWidth";
            this.txSearchWidth.Size = new System.Drawing.Size(56, 21);
            this.txSearchWidth.TabIndex = 18;
            this.txSearchWidth.Text = "1250";
            this.txSearchWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbWidthRange
            // 
            this.lbWidthRange.Location = new System.Drawing.Point(367, 375);
            this.lbWidthRange.Name = "lbWidthRange";
            this.lbWidthRange.Size = new System.Drawing.Size(124, 17);
            this.lbWidthRange.TabIndex = 23;
            this.lbWidthRange.Text = "width range -000~000";
            this.lbWidthRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbHightRange
            // 
            this.lbHightRange.Location = new System.Drawing.Point(367, 397);
            this.lbHightRange.Name = "lbHightRange";
            this.lbHightRange.Size = new System.Drawing.Size(124, 17);
            this.lbHightRange.TabIndex = 24;
            this.lbHightRange.Text = "hight range -000~000";
            this.lbHightRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ChkSearchRoi
            // 
            this.ChkSearchRoi.AutoSize = true;
            this.ChkSearchRoi.Location = new System.Drawing.Point(375, 303);
            this.ChkSearchRoi.Name = "ChkSearchRoi";
            this.ChkSearchRoi.Size = new System.Drawing.Size(15, 14);
            this.ChkSearchRoi.TabIndex = 25;
            this.ChkSearchRoi.UseVisualStyleBackColor = true;
            // 
            // btRun
            // 
            this.btRun.Location = new System.Drawing.Point(66, 422);
            this.btRun.Name = "btRun";
            this.btRun.Size = new System.Drawing.Size(74, 40);
            this.btRun.TabIndex = 26;
            this.btRun.Text = "RUN";
            this.btRun.UseVisualStyleBackColor = true;
            this.btRun.Click += new System.EventHandler(this.btRun_Click);
            // 
            // btStop
            // 
            this.btStop.Location = new System.Drawing.Point(289, 422);
            this.btStop.Name = "btStop";
            this.btStop.Size = new System.Drawing.Size(74, 40);
            this.btStop.TabIndex = 27;
            this.btStop.Text = "STOP";
            this.btStop.UseVisualStyleBackColor = true;
            this.btStop.Click += new System.EventHandler(this.button2_Click);
            // 
            // ChkAutoRun
            // 
            this.ChkAutoRun.AutoSize = true;
            this.ChkAutoRun.Checked = true;
            this.ChkAutoRun.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkAutoRun.Location = new System.Drawing.Point(5, 423);
            this.ChkAutoRun.Name = "ChkAutoRun";
            this.ChkAutoRun.Size = new System.Drawing.Size(54, 17);
            this.ChkAutoRun.TabIndex = 28;
            this.ChkAutoRun.Text = "AUTO";
            this.ChkAutoRun.UseVisualStyleBackColor = true;
            // 
            // btNext
            // 
            this.btNext.Location = new System.Drawing.Point(215, 422);
            this.btNext.Name = "btNext";
            this.btNext.Size = new System.Drawing.Size(74, 40);
            this.btNext.TabIndex = 29;
            this.btNext.Text = ">";
            this.btNext.UseVisualStyleBackColor = true;
            this.btNext.Click += new System.EventHandler(this.btNext_Click);
            // 
            // lbStatus
            // 
            this.lbStatus.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbStatus.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus.ForeColor = System.Drawing.Color.Black;
            this.lbStatus.Location = new System.Drawing.Point(404, 5);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(87, 37);
            this.lbStatus.TabIndex = 30;
            this.lbStatus.Text = "STOP";
            this.lbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tmr
            // 
            this.tmr.Enabled = true;
            this.tmr.Interval = 500;
            this.tmr.Tick += new System.EventHandler(this.tmr_Tick);
            // 
            // lbImgCnt
            // 
            this.lbImgCnt.Font = new System.Drawing.Font("Agency FB", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbImgCnt.Location = new System.Drawing.Point(366, 4);
            this.lbImgCnt.Name = "lbImgCnt";
            this.lbImgCnt.Size = new System.Drawing.Size(36, 37);
            this.lbImgCnt.TabIndex = 31;
            this.lbImgCnt.Text = "000";
            this.lbImgCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btBefore
            // 
            this.btBefore.Location = new System.Drawing.Point(140, 422);
            this.btBefore.Name = "btBefore";
            this.btBefore.Size = new System.Drawing.Size(74, 40);
            this.btBefore.TabIndex = 32;
            this.btBefore.Text = "<";
            this.btBefore.UseVisualStyleBackColor = true;
            this.btBefore.Click += new System.EventHandler(this.btBefore_Click);
            // 
            // lbTime
            // 
            this.lbTime.Location = new System.Drawing.Point(722, 447);
            this.lbTime.Name = "lbTime";
            this.lbTime.Size = new System.Drawing.Size(130, 13);
            this.lbTime.TabIndex = 33;
            this.lbTime.Text = "0000-00-00 00:00:00";
            this.lbTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(857, 465);
            this.Controls.Add(this.lbTime);
            this.Controls.Add(this.btBefore);
            this.Controls.Add(this.lbImgCnt);
            this.Controls.Add(this.lbStatus);
            this.Controls.Add(this.btNext);
            this.Controls.Add(this.ChkAutoRun);
            this.Controls.Add(this.btStop);
            this.Controls.Add(this.btRun);
            this.Controls.Add(this.ChkSearchRoi);
            this.Controls.Add(this.lbHightRange);
            this.Controls.Add(this.lbWidthRange);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txSearchHight);
            this.Controls.Add(this.txSearchWidth);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txMarkHight);
            this.Controls.Add(this.txMarkWidth);
            this.Controls.Add(this.pnOutImage);
            this.Controls.Add(this.pnOrigImage);
            this.Controls.Add(this.button1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "AI ENGINE";
            this.pnOrigImage.ResumeLayout(false);
            this.pnOrigImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxOrigImage)).EndInit();
            this.pnOutImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbxOutImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel pnOrigImage;
        private System.Windows.Forms.Button BTN_OPEN_IMAGE;
        private System.Windows.Forms.PictureBox pbxOrigImage;
        private System.Windows.Forms.Panel pnOutImage;
        private System.Windows.Forms.PictureBox pbxOutImage;
        private System.Windows.Forms.TextBox txWidth;
        private System.Windows.Forms.TextBox txHight;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbRstPoint;
        private System.Windows.Forms.Label lbResize;
        private System.Windows.Forms.Label lbScale;
        private System.Windows.Forms.CheckBox cbCrossLine;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txMarkHight;
        private System.Windows.Forms.TextBox txMarkWidth;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txSearchHight;
        private System.Windows.Forms.TextBox txSearchWidth;
        private System.Windows.Forms.Label lbWidthRange;
        private System.Windows.Forms.Label lbHightRange;
        private System.Windows.Forms.CheckBox ChkSearchRoi;
        private System.Windows.Forms.Button btRun;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txFOV_X;
        private System.Windows.Forms.TextBox txFOV_Y;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbResolution;
        private System.Windows.Forms.Button btStop;
        private System.Windows.Forms.CheckBox ChkAutoRun;
        private System.Windows.Forms.Button btNext;
        private System.Windows.Forms.Label lbStatus;
        private System.Windows.Forms.Timer tmr;
        private System.Windows.Forms.Label lbImgCnt;
        private System.Windows.Forms.Button btBefore;
        private System.Windows.Forms.Label lbTime;
    }
}

