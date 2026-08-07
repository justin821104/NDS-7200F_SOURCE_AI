using LIB_.DEFINE;
using Object;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class MTSelect : Form
    {
        public int[] MT_LIST;
        bool bCHANGE = false;
        double dSPD = 0, dPITCH = 0;
        string sTITLE = "";
        public dxy dRefPos = new dxy();
        public double dRefCurPos = 0;
        Button BTN;
        Button gBTN;
        int nMT = 0;
        double RefGap = 0;

        public MTSelect()
        {
            InitializeComponent();

            btnClose.Click += (sender, e) => { CLOSE_(); };
        }

        private void MTSelect_Load(object sender, EventArgs e) { //400, 510
            Width = 400;
            Height = 510;
            btnGROUP_0.Text = CM.GROUP_0_NAME;
            btnGROUP_1.Text = CM.GROUP_1_NAME;
            btnGROUP_2.Text = CM.GROUP_2_NAME;
            btnGROUP_3.Text = CM.GROUP_3_NAME;
            btnGROUP_4.Text = CM.GROUP_4_NAME;

            //btnJogCCW.Image = ArrowImageList
            //btnJogCCW.Image = ArrowImageList.Images[0];
        }

        void CLOSE_()
        {
            CBit.Is[CBit.MasterJog] = false;
            tmrMTSELECT.Enabled = false;
            SUBFRM_.gMTPosTeching.Hide();
            SUBFRM_.gMTPosTechingData.Hide();
            Hide();
        }

        void RESET_SUB_SCREEN()
        {
            for (int nCtrlCnt = 0; nCtrlCnt < 10; nCtrlCnt++)
            {
                gBTN = Controls.Find("btnGROUP_" + nCtrlCnt.ToString(), true).FirstOrDefault() as Button;
                if (gBTN != null)
                {
                    gBTN.BackColor = Color.DarkGray;
                    gBTN.ForeColor = Color.Black;
                }
            }
        }
        void SUB_SCREEN_CHAGNE(int nNUM)
        {
            RESET_SUB_SCREEN();
            gBTN = Controls.Find("btnGROUP_" + nNUM.ToString(), true).FirstOrDefault() as Button;
            if (gBTN != null)
            {
                gBTN.BackColor = Color.Green;
                gBTN.ForeColor = Color.White;
            }
        }

        void GET_MT_LIST(int index)
        {
            if (index == 0) DATA_.cMATH.Resize_n_Copy(CM.GROUP_0, ref MT_LIST);
            if (index == 1) DATA_.cMATH.Resize_n_Copy(CM.GROUP_1, ref MT_LIST);
            if (index == 2) DATA_.cMATH.Resize_n_Copy(CM.GROUP_2, ref MT_LIST);
            if (index == 3) DATA_.cMATH.Resize_n_Copy(CM.GROUP_3, ref MT_LIST);
            if (index == 4) DATA_.cMATH.Resize_n_Copy(CM.GROUP_4, ref MT_LIST);
        }

        void SET_MT_LIST()
        {
            gridSelect.RowCount = MT_LIST.Length;
            for (int i = 0; i < MT_LIST.Length; i++)
            {
                gridSelect.Rows[i].Height = 55;
                nMT = MT_LIST[i];
                gridSelect.Rows[i].Cells[0].Value = (nMT + 1).ToString() + "." + CM.Name[nMT];
                gridSelect.Rows[i].Cells[0].Style.BackColor = Color.White;
            }
            UTIL_.ClearGridSelected(ref gridSelect);
        }

        private void MT_GROUP_CLICK(object sender, EventArgs e)
        {
            BTN = sender as Button;
            SUB_SCREEN_CHAGNE(Convert.ToInt16(BTN.Tag));
            GET_MT_LIST(int.Parse(BTN.Tag.ToString()));
            SET_MT_LIST();
            DATA_.mCurTeachMotor = -1;
            bCHANGE = true;
        }

        private void BTN_JOG_UP_MOUSE_UP(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            if (CHK_USE_INC.Checked) return;
            CBit.Is[CBit.MasterJog] = false;
            nMT = DATA_.mCurTeachMotor;
            LAB_.SStop(nMT, "fMTSelect -> BTN_JOG_UP_MOUSE_UP");
        }

        bool CHK_RETURN(ref double dSPD, ref double dPITCH)
        {
            try
            {
                dSPD = double.Parse(cbJogSpd.Text);
                dPITCH = double.Parse(txtIncPitch.Text);
                if (dPITCH <= 0 || dSPD <= 0) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Only number are allowed !", ex.ToString());
                return false;
            }
        }
        private void BTN_JOG_CCW_MOUSE_DOWN(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || !CM.STS[DATA_.mCurTeachMotor].bSvOn) return;
            if (!CHK_RETURN(ref dSPD, ref dPITCH)) return;

            CBit.Is[CBit.MasterJog] = true;
            if (CHK_USE_INC.Checked) { LAB_.PitchCcw(DATA_.mCurTeachMotor, dSPD, dPITCH); }
            else { LAB_.JogCcw(DATA_.mCurTeachMotor, dSPD); }
        }

        private void BTN_JOG_CW_MOUSE_DOWN(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || !CM.STS[DATA_.mCurTeachMotor].bSvOn) return;
            if (!CHK_RETURN(ref dSPD, ref dPITCH)) return;

            CBit.Is[CBit.MasterJog] = true;
            if (CHK_USE_INC.Checked) { LAB_.PitchCw(DATA_.mCurTeachMotor, dSPD, dPITCH); }
            else { LAB_.JogCw(DATA_.mCurTeachMotor, dSPD); }
        }

        void DATA_CLEAN()
        {
            gbxMT.Enabled = false;
            SUBFRM_.gMTPosTeching.Hide();
            SUBFRM_.gMTPosTechingData.Hide();
            SUBFRM_.gMTPosTechingData.tmrMTPositionTeachingData.Enabled = false;

            txtCmd.Text = "-";
            txtEnc.Text = "-";
            txtGap.Text = "-";
            lblLimitN.BackColor = Color.Maroon;
            lblLimitP.BackColor = Color.Maroon;
            lblAlarm.BackColor = Color.Maroon;
            lblOrg.BackColor = Color.DarkGreen;
            lblBusy.BackColor = Color.DarkGreen;

            btnSvOn.BackColor = Color.White;
            btnAlarmClear.BackColor = Color.White;
            btnHome.BackColor = Color.White;
            btnStop.BackColor = Color.White;

            if (gbxMT.Text != "SELECT MOTOR NAME") { gbxMT.Text = "SELECT MOTOR NAME"; }
        }

        private void Select_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string[] sMT = gridSelect.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString().Split('.');
            DATA_.mCurTeachMotor = int.Parse(sMT[0]) - 1;
            bCHANGE = true;
        }

        private void Select_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string[] sMT = gridSelect.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString().Split('.');
            DATA_.mCurTeachMotor = int.Parse(sMT[0]) - 1;
            for (int i = 0; i < gridSelect.RowCount; i++) { gridSelect.Rows[i].Cells[0].Style.BackColor = Color.White; }
            //gridSelect.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.Blue;
            SUBFRM_.gMTPosTeching.INI_();
            bCHANGE = true;
        }

        private void SetRef_Click(object sender, EventArgs e)
        {
            if (DATA_.mCurTeachMotor < 0) return;
            dRefCurPos = LAB_.GetActPos(DATA_.mCurTeachMotor);
        }

        private void MT_CLICK(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.mCurTeachMotor < 0) return;
            if (BTN.Name == "btnSvOn")
            {
                if (CM.STS[DATA_.mCurTeachMotor].bSvOn)
                {
                    LAB_.SvOff(DATA_.mCurTeachMotor);
                }
                else LAB_.SvOn(DATA_.mCurTeachMotor);
            }
            if (BTN.Name == "btnAlarmClear")
            {
                if (CM.STS[DATA_.mCurTeachMotor].bAlram)
                {
                    CM.CMD[DATA_.mCurTeachMotor].CMDReset = true;
                    LAB_.AlarmReset(DATA_.mCurTeachMotor);
                }
            }
            if (BTN.Name == "btnHome")
            {
                if (!UTIL_.PrintMassage("이 동작은 (HOME) 인터락이 걸려 있지 않습니다. 진행 하시겠습니까 ?" + ETC.CrLf + "This behavior is dongerous. Excute ?", false, false)) return;
                LogWR_.SaveLogOperate("[MTSelect] " + CM.Name[DATA_.mCurTeachMotor] + " HOME", "SET");
                switch (DATA_.mCurTeachMotor)
                {
                    default:
                        LAB_.MT_HOME(DATA_.mCurTeachMotor);
                        break;
                }
            }
            if (BTN.Name == "btnStop") LAB_.SStop(DATA_.mCurTeachMotor, "fMTSelect->swMT_CLICK(STOP)");
        }

        private void TimerMTSELECT_Tick(object sender, EventArgs e)
        {
            if (DATA_.eLoginLevel < eLogLevel.ENG) CLOSE_();
            if (DATA_.mCurTeachMotor < 0)
            {
                DATA_CLEAN();
                return;
            }
            else { gbxMT.Enabled = true; }

            btnSvOn.BackColor = CM.STS[DATA_.mCurTeachMotor].bSvOn == true ? Color.Lime : Color.White;
            btnHome.BackColor = CM.STS[DATA_.mCurTeachMotor].bHomeComplete == true ? Color.YellowGreen : Color.White;
            btnAlarmClear.BackColor = CM.STS[DATA_.mCurTeachMotor].bAlram == true ? Color.Red : Color.White;
            lblLimitN.BackColor = CM.STS[DATA_.mCurTeachMotor].bSensorCCW == true ? Color.Red : Color.Maroon;
            lblLimitP.BackColor = CM.STS[DATA_.mCurTeachMotor].bSensorCW == true ? Color.Red : Color.Maroon;
            lblOrg.BackColor = CM.STS[DATA_.mCurTeachMotor].bSensorHome == true ? Color.Lime : Color.DarkGreen;
            lblBusy.BackColor = CM.STS[DATA_.mCurTeachMotor].bBusy == true ? Color.Lime : Color.DarkGreen;
            lblAlarm.BackColor = CM.STS[DATA_.mCurTeachMotor].bAlram == true ? Color.Red : Color.Maroon;
            txtCmd.Text = string.Format("{0:0.000}", CM.STS[DATA_.mCurTeachMotor].CmdPosition);
            txtEnc.Text = string.Format("{0:0.000}", CM.STS[DATA_.mCurTeachMotor].CurrentPosition);
            RefGap = Math.Abs(CM.STS[DATA_.mCurTeachMotor].CurrentPosition - CM.STS[DATA_.mCurTeachMotor].CmdPosition);
            txtGap.Text = string.Format("{0:0.000}", RefGap);
            lbHomeSts.Text = CM.STS[DATA_.mCurTeachMotor].strHome;
            sTITLE = CM.Name[DATA_.mCurTeachMotor];

            lblRefPos.Text = string.Format("{0:0.###}", CM.STS[DATA_.mCurTeachMotor].CurrentPosition - dRefCurPos);
            lblRefHalfPos.Text = string.Format("{0:0.###}", (CM.STS[DATA_.mCurTeachMotor].CurrentPosition - dRefCurPos) / 2);

            if (bCHANGE)
            {
                bCHANGE = false;
                gbxMT.Text = sTITLE;
            }
        }
    }
}