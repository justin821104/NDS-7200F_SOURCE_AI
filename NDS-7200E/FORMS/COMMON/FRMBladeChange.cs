using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.RESOURCE;
using NDS_7200E.SEQ;
using NDS_7200E.SYSTEM;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace NDS_7200E.FORMS.COMMON
{ //1284, 1027
    public partial class FRMBladeChange : Form
    {
        bool bSp1Change = false;
        bool bSp2Change = false;
        bool bBladeChange = false;
        public FRMBladeChange()
        {
            InitializeComponent();

            IniGrid();
            InfoBLADE();

            btnSp1WheelCoverOC.TabIndex = MN.Spindle1WheelCover;
            btnSp2WheelCoverOC.TabIndex = MN.Spindle2WheelCover;
        }

        public void SetTextLanguage()
        {
            swCLOSE.Text = Str.swCLOSE;
            bStopSpindle.Text = Str.bStopSpindle;
            btnSPINDLELAMP.Text = Str.btnSPINDLELAMP;
            bStopSpindle.Text = Str.bStopSpindle;
            btnSPINDLELAMP.Text = Str.btnSPINDLELAMP;
            swCLOSE.Text = Str.swCLOSE;
            lbBARCODLE_SP1.Text = Str.lbBARCODLE_SP1;
            lbBARCODLE_SP2.Text = Str.lbBARCODLE_SP2;
            btnChangeBlade1.Text = Str.btnChangeBlade1;
            btnChangeBlade2.Text = Str.btnChangeBlade2;
            btnSp1WheelCoverOC.Text = Str.btnSp1WheelCoverOC;
            btnSp2WheelCoverOC.Text = Str.btnSp2WheelCoverOC;
        }

        private void swCLOSE_Click(object sender, EventArgs e)
        {
            string sManual = DATA_.MCLanguage == (int)eLanguage.Korea ? "신규 블레이드를 클릭하지 않았습니다 고체 하시겠습니까 ?" : "Didn't click on the new blade.  Did you replace it ? ";
            if (!bSp1Change && !bSp2Change) {
                if (UTIL_.PrintMassage(sManual, false, false)) return;
            }
            CDO.Is[CDO.SPINDLE1_LOCK_AIR] = false;
            CDO.Is[CDO.SPINDLE2_LOCK_AIR] = false;
            CDO.Is[CDO.SPINDLE1_WHEEL_COVER_OPEN] = false;
            CDO.Is[CDO.SPINDLE1_WHEEL_COVER_CLOSE] = true;
            CDO.Is[CDO.SPINDLE2_WHEEL_COVER_OPEN] = false;
            CDO.Is[CDO.SPINDLE2_WHEEL_COVER_CLOSE] = true;

            if (CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use) {
                string rtnmessage = "";
                if (!DEF.GetBladeUseCycle(ref rtnmessage)) {
                    CW.View(T.Manual, CW.BladeUseCycleCheckFail, "Recipe and blade use cycle parameter do not match !" + ETC.NewLine + rtnmessage);
                }
            } //블레이드 사용 주기로 판단한다면....
            UTIL_.DELAY(100);
            if (bSp1Change) BLADE_.ResetBladeMileafe(eSpindle.Sp1);
            if (bSp2Change) BLADE_.ResetBladeMileafe(eSpindle.Sp2);
            CBit.Is[CBit.BladeChangeView] = false;
            timer.Enabled = false;
            this.Hide();
        }

        private void IniGrid()
        {
            grdSP1CurrentBlade.RowCount = 1;
            grdSP1CurrentBlade.AllowUserToResizeColumns = false;
            grdSP1CurrentBlade.RowTemplate.Height = 32;

            grdSP2CurrentBlade.RowCount = 1;
            grdSP2CurrentBlade.AllowUserToResizeColumns = false;
            grdSP2CurrentBlade.RowTemplate.Height = 32;
        }

        public void InfoBLADE()
        {
            grdSP1CurrentBlade.Rows.Clear();
            grdSP1CurrentBlade.RowCount = 1;
            grdSP1CurrentBlade.ClearSelection();
            grdSP1CurrentBlade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdSP1CurrentBlade.MultiSelect = false;

            grdSP2CurrentBlade.Rows.Clear();
            grdSP2CurrentBlade.RowCount = 1;
            grdSP2CurrentBlade.ClearSelection();
            grdSP2CurrentBlade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdSP2CurrentBlade.MultiSelect = false;
        }
        public void Refresh_InfoGrid()
        {
            if (BLADE_.Data[(int)eSpindle.Sp1].Spec == "" || BLADE_.Data[(int)eSpindle.Sp1].Spec == null)
            {
                grdSP1CurrentBlade.Rows[0].Cells[0].Value = "SPINDLE 1";
                grdSP1CurrentBlade.Rows[0].Cells[1].Value = "NOT SELECT";
                grdSP1CurrentBlade.Rows[0].Cells[2].Value = "-";
                grdSP1CurrentBlade.Rows[0].Cells[3].Value = "-";
                grdSP1CurrentBlade.Rows[0].Cells[4].Value = "-";
                grdSP1CurrentBlade.Rows[0].Cells[5].Value = "-";
                grdSP1CurrentBlade.Rows[0].Cells[6].Value = "-";
                grdSP1CurrentBlade.Rows[0].Cells[7].Value = "-";
                grdSP1CurrentBlade.Rows[0].Cells[8].Value = "-";
            }
            else
            {
                grdSP1CurrentBlade.Rows[0].Cells[0].Value = "SPINDLE 1";
                grdSP1CurrentBlade.Rows[0].Cells[1].Value = BLADE_.Data[(int)eSpindle.Sp1].Spec;
                grdSP1CurrentBlade.Rows[0].Cells[2].Value = CDbl.Is[CDbl.Sp1BladeOD].ToString();
                grdSP1CurrentBlade.Rows[0].Cells[3].Value = BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString();
                grdSP1CurrentBlade.Rows[0].Cells[4].Value = BLADE_.Data[(int)eSpindle.Sp1].TotalCount.ToString();
                grdSP1CurrentBlade.Rows[0].Cells[5].Value = BLADE_.Data[(int)eSpindle.Sp1].TotalLength.ToString();
                grdSP1CurrentBlade.Rows[0].Cells[6].Value = CDbl.Is[CDbl.CurExposureSp1].ToString();
                grdSP1CurrentBlade.Rows[0].Cells[7].Value = BLADE_.Data[(int)eSpindle.Sp1].Type == 0 ? "HUB" : "HUBLESS";
                grdSP1CurrentBlade.Rows[0].Cells[8].Value = BLADE_.Data[(int)eSpindle.Sp1].Barcode;
            }

            if (BLADE_.Data[(int)eSpindle.Sp2].Spec == "" || BLADE_.Data[(int)eSpindle.Sp2].Spec == null)
            {
                grdSP2CurrentBlade.Rows[0].Cells[0].Value = "SPINDLE 2";
                grdSP2CurrentBlade.Rows[0].Cells[1].Value = "NOT SELECT";
                grdSP2CurrentBlade.Rows[0].Cells[2].Value = "-";
                grdSP2CurrentBlade.Rows[0].Cells[3].Value = "-";
                grdSP2CurrentBlade.Rows[0].Cells[4].Value = "-";
                grdSP2CurrentBlade.Rows[0].Cells[5].Value = "-";
                grdSP2CurrentBlade.Rows[0].Cells[6].Value = "-";
                grdSP2CurrentBlade.Rows[0].Cells[7].Value = "-";
                grdSP2CurrentBlade.Rows[0].Cells[8].Value = "-";
            }
            else
            {
                grdSP2CurrentBlade.Rows[0].Cells[0].Value = "SPINDLE 2";
                grdSP2CurrentBlade.Rows[0].Cells[1].Value = BLADE_.Data[(int)eSpindle.Sp2].Spec;
                grdSP2CurrentBlade.Rows[0].Cells[2].Value = CDbl.Is[CDbl.Sp2BladeOD].ToString();
                grdSP2CurrentBlade.Rows[0].Cells[3].Value = BLADE_.Data[(int)eSpindle.Sp2].Thickness.ToString();
                grdSP2CurrentBlade.Rows[0].Cells[4].Value = BLADE_.Data[(int)eSpindle.Sp2].TotalCount.ToString();
                grdSP2CurrentBlade.Rows[0].Cells[5].Value = BLADE_.Data[(int)eSpindle.Sp2].TotalLength.ToString();
                grdSP2CurrentBlade.Rows[0].Cells[6].Value = CDbl.Is[CDbl.CurExposureSp2].ToString();
                grdSP2CurrentBlade.Rows[0].Cells[7].Value = BLADE_.Data[(int)eSpindle.Sp2].Type == 0 ? "HUB" : "HUBLESS";
                grdSP2CurrentBlade.Rows[0].Cells[8].Value = BLADE_.Data[(int)eSpindle.Sp2].Barcode;
            }
        }

        public void TeachingView()
        {
            Refresh_InfoGrid();

            bBladeChange = true;

            bSp1Change = false;
            bSp2Change = false;

            txSpindle1Barcode.Text = "";
            txSpindle2Barcode.Text = "";

            if (!CBASIC.MoveSpindleZRdy(T.Manual, "BladeChange_MoveAllSpZReadyPos")) return;
            if (!CBASIC.MoveSpindleYRdy(T.Manual, "BladeChange_MoveAllSpYReadyPos")) return;

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();
        }

        private void swManual_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.DRY || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;

            Button btn = (Button)sender;
            int iNum = btn.TabIndex;
            string ss = btn.Text;
            string name = "";
            string[] sArr = ss.Split('\n');
            string[] mTemp;
            for (int i = 0; i < sArr.Length; i++)
            {
                mTemp = sArr[i].Split('\r');
                for (int j = 0; j < mTemp.Length; j++) { name += mTemp[j]; }
            }

            DATA_.iMANUAL.Message = "[ " + name + " ] Excute Manual Action ? ";
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Message, false, false)) return;

            DATA_.iMANUAL.Label = name; //name ??
            DATA_.iMANUAL.bBUTTON = true;
            DATA_.iMANUAL.bLABEL = false;
            btn.BackColor = Color.Lime;
            DEF.manualBackColor = Color.White;

            switch (iNum)
            {
                case MN.Spindle1WheelCover: //Spindle1 Wheel Cover Open/Close
                    DEF.manualBackColor = Color.LightGray;
                    break;
                case MN.Spindle2WheelCover: //Spindle2 Wheel Cover Open/Close
                    DEF.manualBackColor = Color.LightGray;
                    break;

                default:
                    break;
            }
            UTIL_.RunManual(iNum, "BLABE CHANGE");
            try { SUBFRM_.gManualRepeat.lbManualName.Text = name; }
            catch (Exception ex) { LogWR_.SaveLogException("FRMBladeChangeManualFail", ex); }

            LogWR_.SaveLogManual(name, "MANUAL-RUN");
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (CBit.Is[CBit.BladeChangeView] && bBladeChange)
            {
                if (Iverter.mConvActRPM[(int)eSpindle.Sp1] < 3 && Colibri.mRecData[(int)eSpindle.Sp1].con.SpeedZero == 1 && Iverter.mConvActRPM[(int)eSpindle.Sp2] < 3 && Colibri.mRecData[(int)eSpindle.Sp2].con.SpeedZero == 1)
                {
                    bBladeChange = false;
                    CDO.Is[CDO.SPINDLE1_LOCK_AIR] = true;
                    CDO.Is[CDO.SPINDLE2_LOCK_AIR] = true;
                    CDO.Is[CDO.SPINDLE1_WHEEL_COVER_OPEN] = true;
                    CDO.Is[CDO.SPINDLE1_WHEEL_COVER_CLOSE] = false;
                    CDO.Is[CDO.SPINDLE2_WHEEL_COVER_OPEN] = true;
                    CDO.Is[CDO.SPINDLE2_WHEEL_COVER_CLOSE] = false;
                    CDO.Is[CDO.SPINDLE_DOOR_CLOSE] = false;
                }
            }
            LB_SP1_SPEED.Text = "SPINDLE1 SPEED : " + Iverter.mConvActRPM[(int)eSpindle.Sp1].ToString();
            LB_SP2_SPEED.Text = "SPINDLE2 SPEED : " + Iverter.mConvActRPM[(int)eSpindle.Sp2].ToString();

            lbVIEW.BackColor = CBit.Is[CBit.BladeChangeView] ? Color.Red : Color.DarkRed;
            lbCHAGE.BackColor = bBladeChange ? Color.Red : Color.DarkRed;

            lblSpindleOut10.BackColor = CDO.Is[CDO.SPINDLE1_WHEEL_COVER_OPEN] ? Color.Red : Color.DarkRed;
            lblSpindleOut11.BackColor = CDO.Is[CDO.SPINDLE1_WHEEL_COVER_CLOSE] ? Color.Red : Color.DarkRed;
            lblSpindleOut15.BackColor = CDO.Is[CDO.SPINDLE2_WHEEL_COVER_OPEN] ? Color.Red : Color.DarkRed;
            lblSpindleOut16.BackColor = CDO.Is[CDO.SPINDLE2_WHEEL_COVER_CLOSE] ? Color.Red : Color.DarkRed;
            btnSPINDLELAMP.BackColor = CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] ? Color.Lime : Color.White;
            oSp1LockAir.BackColor = CDO.Is[CDO.SPINDLE1_LOCK_AIR] ? Color.Red : Color.DarkRed;
            oSp2LockAir.BackColor = CDO.Is[CDO.SPINDLE2_LOCK_AIR] ? Color.Red : Color.DarkRed;

            lbNCSWaterSp1.BackColor = CDO.Is[CDO.SPINDLE1_NCS_WATER] ? Color.Red : Color.DarkRed;
            lbNCSWaterSp2.BackColor = CDO.Is[CDO.SPINDLE2_NCS_WATER] ? Color.Red : Color.DarkRed;
        }

        private void btnChangeBlade_Click(object sender, EventArgs e)
        {
            int iSelect;
            string mMSG;
            int[] LockAir = { CDO.SPINDLE1_LOCK_AIR, CDO.SPINDLE2_LOCK_AIR };
            int[] WheelCoverOpen = { CDO.SPINDLE1_WHEEL_COVER_OPEN, CDO.SPINDLE2_WHEEL_COVER_OPEN };
            int[] WheelCoverClose = { CDO.SPINDLE1_WHEEL_COVER_CLOSE, CDO.SPINDLE2_WHEEL_COVER_CLOSE };

            Button btn = (Button)sender;
            string sInfoBarcode, sOD, sThickness;
            if (btn.Name == "btnChangeBlade1")
            {
                iSelect = (int)eSpindle.Sp1;
                mMSG = "SPINDLE1";
                if (txSpindle1Barcode.Text == "")
                {
                    MessageBox.Show("YOU HAVE TO ENTER SPINDLE1 BARCODE.");
                    return;
                }
                sInfoBarcode = txSpindle1Barcode.Text;
                sOD = CDbl.Is[CDbl.Sp1BladeOD].ToString();
                sThickness = BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString();
                try
                {
                    string[] sSpec = sInfoBarcode.Split(' ');
                    if (sSpec.Length < 1)
                    {
                        MessageBox.Show("BARCODE DATA READING FAIL!");
                        return;
                    }
                    string[] sData = sSpec[sSpec.Length - 1].Split('x');
                    if (sData.Length == 1)
                    {
                        sData = sSpec[sSpec.Length - 1].Split('X');
                    }
                    if (sData.Length < 1)
                    {
                        MessageBox.Show("BARCODE SPEC READING FAIL!");
                        return;
                    }
                    if (sOD != sData[0])
                    {
                        MessageBox.Show("BARCODE OD DATA NOT SAME!");
                        return;
                    }
                    if (sThickness != sData[1])
                    {
                        MessageBox.Show("BARCODE THICKESS DATA NOT SAME!");
                        return;
                    }
                }
                catch (Exception EX)
                {
                    LogWR_.SaveLogException("SPINDLE1 BLADE CHANGE FAIL", EX);
                    MessageBox.Show(EX.Message);
                    return;
                }
                BLADE_.Select.Barcode = txSpindle1Barcode.Text;
                CBit.Is[CBit.OneCycleRun] = true;
            }
            else if (btn.Name == "btnChangeBlade2")
            {
                iSelect = (int)eSpindle.Sp2;
                mMSG = "SPINDLE2";
                if (txSpindle2Barcode.Text == "")
                {
                    MessageBox.Show("YOU HAVE TO ENTER SPINDLE1 BARCODE.");
                    return;
                }
                sInfoBarcode = txSpindle2Barcode.Text;
                sOD = CDbl.Is[CDbl.Sp2BladeOD].ToString();
                sThickness = BLADE_.Data[(int)eSpindle.Sp2].Thickness.ToString();
                try
                {
                    string[] sSpec = sInfoBarcode.Split(' ');
                    if (sSpec.Length < 1)
                    {
                        MessageBox.Show("BARCODE DATA READING FAIL!");
                        return;
                    }
                    string[] sData = sSpec[sSpec.Length - 1].Split('x');
                    if (sData.Length == 1)
                    {
                        sData = sSpec[sSpec.Length - 1].Split('X');
                    }
                    if (sData.Length < 1)
                    {
                        MessageBox.Show("BARCODE SPEC READING FAIL!");
                        return;
                    }
                    if (sOD != sData[0])
                    {
                        MessageBox.Show("BARCODE OD DATA NOT SAME!");
                        return;
                    }
                    if (sThickness != sData[1])
                    {
                        MessageBox.Show("BARCODE THICKESS DATA NOT SAME!");
                        return;
                    }
                }
                catch (Exception EX)
                {
                    LogWR_.SaveLogException("SPINDLE2 BLADE CHANGE FAIL", EX);
                    MessageBox.Show(EX.Message);
                    return;
                }
                BLADE_.Select.Barcode = txSpindle2Barcode.Text;
                CBit.Is[CBit.OneCycleRun] = true;
            }
            else return;

            string sManual = "[ " + mMSG + " ]  new blade Change ? ";
            if (!UTIL_.PrintMassage(sManual, false, false)) return;
            if (btn.Name == "btnChangeBlade1")
            {
                F.SecsGem.Blade_Del(eSpindle.Sp1, BLADE_.Data[(int)eSpindle.Sp1].Spec);
                F.SecsGem.Blade_NEW((int)eSpindle.Sp1, BLADE_.Data[(int)eSpindle.Sp1].Spec);
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non)
                {
                    BLADE_.NonStatus[(int)eSpindle.Sp1] = (int)eBladeState.New;
                }
                else
                {
                    BLADE_.SP1ChuckStatus[(int)eTable.Stage1] = (int)eBladeState.New;
                    BLADE_.SP1ChuckStatus[(int)eTable.Stage2] = (int)eBladeState.New;
                }
                FileWR_.Write_BladeBarcode((int)eSpindle.Sp1);
                CBit.Is[CBit.ChkSt1_Sp1CamHirLine] = false;
                CBit.Is[CBit.ChkSt2_Sp1CamHirLine] = false;

                //log!!
                LogWR_.SaveMeasireDataLog("SPINDLE1 BLADE CHANGE CURRENT EXPOSURE : " + BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000"), "BLADE1");
                LogWR_.SaveMeasireDataLog("SPINDLE1 BLADE CHANGE LIFE COUNT : " + CDbl.Is[CDbl.MileafeSP1Cnt].ToString(), "BLADE1");
            }
            else if (btn.Name == "btnChangeBlade2")
            {
                F.SecsGem.Blade_Del(eSpindle.Sp2, BLADE_.Data[(int)eSpindle.Sp2].Spec);
                F.SecsGem.Blade_NEW(eSpindle.Sp2, BLADE_.Data[(int)eSpindle.Sp2].Spec);
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non)
                {
                    BLADE_.NonStatus[(int)eSpindle.Sp2] = (int)eBladeState.New;
                }
                else
                {
                    BLADE_.SP2ChuckStatus[(int)eTable.Stage1] = (int)eBladeState.New;
                    BLADE_.SP2ChuckStatus[(int)eTable.Stage2] = (int)eBladeState.New;
                }
                FileWR_.Write_BladeBarcode((int)eSpindle.Sp2);
                CBit.Is[CBit.ChkSt1_Sp2CamHirLine] = false;
                CBit.Is[CBit.ChkSt2_Sp2CamHirLine] = false;
                //log!!
                LogWR_.SaveMeasireDataLog("SPINDLE2 BLADE CHANGE CURRENT EXPOSURE : " + BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000"), "BLADE2");
                LogWR_.SaveMeasireDataLog("SPINDLE2 BLADE CHANGE LIFE COUNT : " + CDbl.Is[CDbl.MileafeSP2Cnt].ToString(), "BLADE2");
            }
            BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();

            FileWR_.Read_Blade();
            CDO.Is[LockAir[iSelect]] = false;
            CDO.Is[WheelCoverOpen[iSelect]] = false;
            CDO.Is[WheelCoverClose[iSelect]] = true;
            CDbl.Is[CDbl.MileafeCnt[iSelect]] = 0;
            CDbl.Is[CDbl.MileafeLength[iSelect]] = 0;

            if (iSelect == (int)eSpindle.Sp1) bSp1Change = true;
            if (iSelect == (int)eSpindle.Sp2) bSp2Change = true;

            Refresh_InfoGrid();
        }

        private void btnSPINDLELAMP_Click(object sender, EventArgs e) { CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] = !CDO.Is[CDO.MACHINE_SPLINDLE_LAMP]; }

        private void bStopSpindle_Click(object sender, EventArgs e)
        {
            Iverter.Spindle((int)eSpindle.Sp1, stSP.Stop);
            Iverter.Spindle((int)eSpindle.Sp2, stSP.Stop);
        }
    }
}