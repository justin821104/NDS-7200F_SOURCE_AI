namespace LIB_.SubFROMLib
{
    partial class ErrorList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.swSave = new System.Windows.Forms.Button();
            this.swClose = new System.Windows.Forms.Button();
            this.gridError = new System.Windows.Forms.DataGridView();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CsvFileSave = new System.Windows.Forms.Button();
            this.SD = new System.Windows.Forms.SaveFileDialog();
            this.READ_ERROR_FILE = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridError)).BeginInit();
            this.SuspendLayout();
            // 
            // swSave
            // 
            this.swSave.BackColor = System.Drawing.Color.Black;
            this.swSave.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swSave.ForeColor = System.Drawing.Color.White;
            this.swSave.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.swSave.ImageKey = "swMotorSave.ico";
            this.swSave.Location = new System.Drawing.Point(408, 351);
            this.swSave.Margin = new System.Windows.Forms.Padding(0);
            this.swSave.Name = "swSave";
            this.swSave.Padding = new System.Windows.Forms.Padding(5);
            this.swSave.Size = new System.Drawing.Size(203, 58);
            this.swSave.TabIndex = 29;
            this.swSave.Text = "SAVE";
            this.swSave.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.swSave.UseVisualStyleBackColor = false;
            // 
            // swClose
            // 
            this.swClose.BackColor = System.Drawing.Color.Black;
            this.swClose.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.swClose.ForeColor = System.Drawing.Color.White;
            this.swClose.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.swClose.ImageKey = "OutBox.ico";
            this.swClose.Location = new System.Drawing.Point(610, 351);
            this.swClose.Margin = new System.Windows.Forms.Padding(0);
            this.swClose.Name = "swClose";
            this.swClose.Padding = new System.Windows.Forms.Padding(5);
            this.swClose.Size = new System.Drawing.Size(203, 58);
            this.swClose.TabIndex = 28;
            this.swClose.Text = "CLOSE";
            this.swClose.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.swClose.UseVisualStyleBackColor = false;
            // 
            // gridError
            // 
            this.gridError.AllowUserToAddRows = false;
            this.gridError.AllowUserToDeleteRows = false;
            this.gridError.AllowUserToResizeColumns = false;
            this.gridError.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridError.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridError.BackgroundColor = System.Drawing.Color.FloralWhite;
            this.gridError.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.gridError.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gridError.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridError.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column2,
            this.DataGridViewTextBoxColumn5,
            this.Column1,
            this.Column3,
            this.Column4});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridError.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridError.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridError.GridColor = System.Drawing.Color.Silver;
            this.gridError.Location = new System.Drawing.Point(0, 0);
            this.gridError.MultiSelect = false;
            this.gridError.Name = "gridError";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridError.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.gridError.RowHeadersWidth = 25;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            this.gridError.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.gridError.RowTemplate.Height = 23;
            this.gridError.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridError.ShowCellErrors = false;
            this.gridError.ShowEditingIcon = false;
            this.gridError.ShowRowErrors = false;
            this.gridError.Size = new System.Drawing.Size(814, 351);
            this.gridError.StandardTab = true;
            this.gridError.TabIndex = 27;
            this.gridError.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Error_CellClick);
            // 
            // Column2
            // 
            this.Column2.HeaderText = "CODE";
            this.Column2.Name = "Column2";
            this.Column2.Width = 50;
            // 
            // DataGridViewTextBoxColumn5
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.DataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle3;
            this.DataGridViewTextBoxColumn5.HeaderText = "ERROR NAME";
            this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
            this.DataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DataGridViewTextBoxColumn5.Width = 510;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "KIND";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 55;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "RST. LEVEL";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 80;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "NOT SAVE";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 75;
            // 
            // CsvFileSave
            // 
            this.CsvFileSave.BackColor = System.Drawing.Color.Black;
            this.CsvFileSave.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CsvFileSave.ForeColor = System.Drawing.Color.White;
            this.CsvFileSave.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.CsvFileSave.ImageKey = "swMotorSave.ico";
            this.CsvFileSave.Location = new System.Drawing.Point(204, 351);
            this.CsvFileSave.Margin = new System.Windows.Forms.Padding(0);
            this.CsvFileSave.Name = "CsvFileSave";
            this.CsvFileSave.Padding = new System.Windows.Forms.Padding(5);
            this.CsvFileSave.Size = new System.Drawing.Size(203, 58);
            this.CsvFileSave.TabIndex = 31;
            this.CsvFileSave.Text = "CSV FILE SAVE";
            this.CsvFileSave.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.CsvFileSave.UseVisualStyleBackColor = false;
            this.CsvFileSave.Click += new System.EventHandler(this.CsvFileSave_Click);
            // 
            // READ_ERROR_FILE
            // 
            this.READ_ERROR_FILE.BackColor = System.Drawing.Color.Black;
            this.READ_ERROR_FILE.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.READ_ERROR_FILE.ForeColor = System.Drawing.Color.White;
            this.READ_ERROR_FILE.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.READ_ERROR_FILE.ImageKey = "swMotorSave.ico";
            this.READ_ERROR_FILE.Location = new System.Drawing.Point(0, 351);
            this.READ_ERROR_FILE.Margin = new System.Windows.Forms.Padding(0);
            this.READ_ERROR_FILE.Name = "READ_ERROR_FILE";
            this.READ_ERROR_FILE.Padding = new System.Windows.Forms.Padding(5);
            this.READ_ERROR_FILE.Size = new System.Drawing.Size(203, 58);
            this.READ_ERROR_FILE.TabIndex = 32;
            this.READ_ERROR_FILE.Text = "READING ERROR FILE";
            this.READ_ERROR_FILE.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.READ_ERROR_FILE.UseVisualStyleBackColor = false;
            this.READ_ERROR_FILE.Click += new System.EventHandler(this.READ_ERROR_FILE_Click);
            // 
            // ErrorList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(814, 410);
            this.ControlBox = false;
            this.Controls.Add(this.READ_ERROR_FILE);
            this.Controls.Add(this.CsvFileSave);
            this.Controls.Add(this.swSave);
            this.Controls.Add(this.swClose);
            this.Controls.Add(this.gridError);
            this.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Name = "ErrorList";
            this.Text = "ERROR EDIT";
            ((System.ComponentModel.ISupportInitialize)(this.gridError)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button swSave;
        internal System.Windows.Forms.Button swClose;
        internal System.Windows.Forms.DataGridView gridError;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        internal System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn5;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        internal System.Windows.Forms.Button CsvFileSave;
        private System.Windows.Forms.SaveFileDialog SD;
        internal System.Windows.Forms.Button READ_ERROR_FILE;
    }
}