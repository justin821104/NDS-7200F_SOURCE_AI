using LIB_.DEFINE;
using System;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class SoftLimitSetting : Form
    {
        DataGridView dgv = null;
        int mCol, mRow = 0;
        string sMassege = string.Empty;

        public SoftLimitSetting()
        {
            InitializeComponent();

            swClose.Click += (sender, e) => { CLOSE(); };
            swSAVE.Click += (sender, e) => { SAVE(); };
        }

        void GET_COLROW(DataGridView g)
        {
            mCol = g.CurrentCell.ColumnIndex;
            mRow = g.CurrentRow.Index;
        }

        public void REFRESH_GRID()
        {
            try
            {
                dgvMTSOFTSET.Rows.Clear();
                dgvMTSOFTSET.RowCount = CM.Cnt;
                dgvMTSOFTSET.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvMTSOFTSET.AllowUserToResizeColumns = false;
                dgvMTSOFTSET.RowTemplate.Height = dgvMTSOFTSET.RowTemplate.Height;// 32;
                for (short i = 0; i < CM.Cnt; i++)
                {
                    dgvMTSOFTSET.Rows[i].Cells[0].Value = i;
                    dgvMTSOFTSET.Rows[i].Cells[1].Value = CM.Name[i];
                    dgvMTSOFTSET.Rows[i].Cells[2].Value = CM.SoftData[i].CcwSoftLimit;
                    dgvMTSOFTSET.Rows[i].Cells[3].Value = CM.SoftData[i].CwSoftLimit;
                    dgvMTSOFTSET.Rows[i].Cells[4].Value = CM.SoftData[i].MaxPitch;
                    dgvMTSOFTSET.Rows[i].Cells[5].Value = CM.SoftData[i].MinSpd;
                    dgvMTSOFTSET.Rows[i].Cells[6].Value = CM.SoftData[i].MaxSpd;
                    dgvMTSOFTSET.Rows[i].Cells[7].Value = CM.SoftData[i].MinAcc;
                    dgvMTSOFTSET.Rows[i].Cells[8].Value = CM.SoftData[i].MaxAcc;
                    dgvMTSOFTSET.Rows[i].Cells[9].Value = CM.SoftData[i].MinDec;
                    dgvMTSOFTSET.Rows[i].Cells[10].Value = CM.SoftData[i].MaxDec;
                    dgvMTSOFTSET.Rows[i].Cells[11].Value = CM.SoftData[i].JogLowSpd;
                    dgvMTSOFTSET.Rows[i].Cells[12].Value = CM.SoftData[i].JogMiddleSpd;
                    dgvMTSOFTSET.Rows[i].Cells[13].Value = CM.SoftData[i].JogHighSpd;
                    dgvMTSOFTSET.Rows[i].Cells[14].Value = CM.SoftData[i].ShortLength;
                    dgvMTSOFTSET.Rows[i].Cells[15].Value = CM.SoftData[i].ShortSpeed;

                }
                dgvMTSOFTSET.ClearSelection();
            }
            catch (Exception exp) { LogWR_.SaveLogException("FRMSoftLimitSetting -> REFRESH_GRID", exp); }
        }

        public void GRID_DATA()
        {
            for (short i = 0; i < CM.Cnt; i++)
            {
                CM.SoftData[i].CcwSoftLimit = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[2].Value);
                CM.SoftData[i].CwSoftLimit = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[3].Value);
                CM.SoftData[i].MaxPitch = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[4].Value);
                CM.SoftData[i].MinSpd = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[5].Value);
                CM.SoftData[i].MaxSpd = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[6].Value);
                CM.SoftData[i].MinAcc = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[7].Value);
                CM.SoftData[i].MaxAcc = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[8].Value);
                CM.SoftData[i].MinDec = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[9].Value);
                CM.SoftData[i].MaxDec = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[10].Value);
                CM.SoftData[i].JogLowSpd = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[11].Value);
                CM.SoftData[i].JogMiddleSpd = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[12].Value);
                CM.SoftData[i].JogHighSpd = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[13].Value);
                CM.SoftData[i].ShortLength = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[14].Value);
                CM.SoftData[i].ShortSpeed = Convert.ToDouble(dgvMTSOFTSET.Rows[i].Cells[15].Value);
            }
        }

        public void INI_()
        {
            REFRESH_GRID();
            Show();
            tmrSoftLimitSetting.Enabled = true;
        }

        public void CLOSE()
        {
            this.Hide();
            tmrSoftLimitSetting.Enabled = false;
        }

        public void SAVE()
        {
            GRID_DATA();
            REFRESH_GRID();
            for (int i = 0; i < CM.Cnt; i++) FileWR_.WriteSoftLimitData(i);
        }

        private void TimerSoftLimitSetting_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < CM.Cnt; i++)
            {
                dgvMTSOFTSET.Rows[i].Cells[16].Value = CM.STS[i].CurrentPosition;
            }
        }

        private void MTSOFTSET_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgv = (DataGridView)sender;
            GET_COLROW(dgv);
            if (mCol <= 1 || mRow < 0)
            {
                UTIL_.ClearGridSelected(ref dgv);
                return;
            }
            sMassege = CM.Name[e.RowIndex];
            if (e.ColumnIndex == 2) sMassege = sMassege + "CCW SOFT LIMIT";
            else if (e.ColumnIndex == 3) sMassege = sMassege + "CW SOFT LIMIT";
            else if (e.ColumnIndex == 4) sMassege = sMassege + "MAX PITCH";
            else if (e.ColumnIndex == 5) sMassege = sMassege + "MIN SPEED";
            else if (e.ColumnIndex == 6) sMassege = sMassege + "MAX SPEED";
            else if (e.ColumnIndex == 7) sMassege = sMassege + "MIN ACC";
            else if (e.ColumnIndex == 8) sMassege = sMassege + "MAX ACC";
            else if (e.ColumnIndex == 9) sMassege = sMassege + "MIN DEC";
            else if (e.ColumnIndex == 10) sMassege = sMassege + "MAX DEC";
            else if (e.ColumnIndex == 11) sMassege = sMassege + "JOG LOW SPEED";
            else if (e.ColumnIndex == 12) sMassege = sMassege + "JOG MIDDLE SPEED";
            else if (e.ColumnIndex == 13) sMassege = sMassege + "JOG HIGH SPEED";

            UTIL_.OpenKeypad_Grid(sMassege, ref dgv, true);
        }
    }
}