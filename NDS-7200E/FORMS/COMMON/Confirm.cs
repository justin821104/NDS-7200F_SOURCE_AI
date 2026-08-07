using LIB_.DEFINE;
using NDS_7200E.SEQ;
using NDS_7200E.VISION;
using Object;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class Confirm : Form
    {
        public Stopwatch timeStamp = Stopwatch.StartNew();
        public bool meLive = false;
        public bool bOptionMeasuree = false;
        public int iMeasureLine = 0;
        int iBZ = 0;

        int Pitchindex = 0;
        double[] dPitch = { 1, 3, 5, 10, 20, 50, 100 };
        double PitchPos = 3;

        public Confirm()
        {
            InitializeComponent();

            #region "CONTROL EVENT"
            swYes1.Click += (sender, e) => { YES_(); };
            swNo1.Click += (sender, e) => { NO_(); };
            swOk.Click += (sender, e) => { OK_(); };
            #endregion "CONTROL EVENT"
        }

        public void EventResultClick(int clickEvent)
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        if (clickEvent == 0) YES_();
                        else if (clickEvent == 1) NO_();
                        else if (clickEvent == 2) OK_();
                    });
                }
                else
                {
                    if (clickEvent == 0) YES_();
                    else if (clickEvent == 1) NO_();
                    else if (clickEvent == 2) OK_();
                }
            }
            catch (Exception e)
            {
                LogWR_.DebugPrint("[FRMManual-AddNonContactResultMessage] " + e.Message);
            }
        }

        private void Confirm_FormClosing(object sender, FormClosingEventArgs e)
        {
            meLive = false;
            DATA_.bWF = false;
            CW.ConfirmG.MoveOK              = false; //모터 이송버튼
            CW.ConfirmG.CenterOffsetMark    = false;
            CW.ConfirmG.LowCam              = false;
            tmrConfirm.Enabled              = false;
        }

        private void Confirm_Activated(object sender, EventArgs e)
        {
            meLive = true;
            lblMESSAGE.Text = CW.ConfirmG.msg;
            lbNum.Text = CW.ConfirmG.num.ToString("000");
            if (CW.ConfirmG.TypeOk)
            {
                swOk.Visible = true;
                swYes1.Visible = false;
                swNo1.Visible = false;
            }
            else
            {
                swOk.Visible = false;
                swYes1.Visible = true;
                swNo1.Visible = true;
            }

            //497, 418 <->  497, 199
            if (CW.ConfirmG.MoveOK)
            {
                lFindResult.BackColor = Color.White;
                lMarkCenterResult.BackColor = Color.White;
                pOptionBox.Visible = true;
                Width = 497;
                Height = 418;
            } // 얼라인 마크 검사 실패로 옵션 창 viewer (512, 356)
            else
            {
                pOptionBox.Visible = false;
                Width = 497;
                Height = 199;
            }
            // 화면 중심으로 폼 뜨게 변경 요청함 - 241014 sonny
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            //int screenHeight = Screen.PrimaryScreen.Bounds.Height;
            int formX = (screenWidth / 2) + 20;// - (Width / 2); //(screenWidth - Width) / 2;
            //int formY = (screenHeight - Height);//(screenHeight - Height) / 2;
            //this.Location = new Point(formX, 10);
            Top = 55;
            Left = formX;

            if (CW.ConfirmG.isShowEmptPocket) { }

            Pitchindex = 0;
            PitchPos = dPitch[Pitchindex]; /*0.003*/;
            Btn_Step.Text = "STEP(mm) " + PitchPos.ToString("0.000");
        }

        public void SET_ACTION()
        {
            if (CW.ConfirmG.bz < 0) return;
            iBZ = CW.ConfirmG.bz;
            for (int i = 0; i < CDO.BZ.Length; i++) CBit.Is[CDO.BZ[i]] = false;
            CDO.Is[iBZ] = true;
            CBit.Is[CBit.OptionPatternMatchNotRepeat] = false;
            CHK_REPEAT_MATCHING.Checked = false;
            timeStamp.Restart();
            tmrConfirm.Enabled = true;
        }
        public void OffBz()
        {
            if (CW.ConfirmG.bz < 0) return;
            iBZ = CW.ConfirmG.bz;
            CDO.Is[iBZ] = false;
            timeStamp.Restart();
        }

        void Click_() {
            CW.ConfirmG.useable             = false;
            meLive                          = false;
            DATA_.bWF                       = false;
            CW.ConfirmG.MoveOK              = false;
            CW.ConfirmG.CenterOffsetMark    = false;
            CW.ConfirmG.LowCam              = false;
            OffBz();
            Hide();
        }

        public void YES_()
        {
            CW.ConfirmG.result = true;
            LogWR_.SaveLogWarning(CW.ConfirmG.num,  CW.ConfirmG.msg + " => Yes", "WARNNING");
            Click_();
        }
        public void NO_()
        {
            CW.ConfirmG.result = false;
            LogWR_.SaveLogWarning(CW.ConfirmG.num, CW.ConfirmG.msg + " => No", "WARNNING");
            Click_();
        }
        public void OK_() {
            if (DATA_.eMCStatus == eMachineStatus.WAITRUN && CW.ConfirmUser[CW.EndInitial].useable) {
                SUBFRM_.gIni.tmrInitialStatus.Enabled = false;
                SUBFRM_.gIni.Hide();
            }
            CW.ConfirmG.result = true;
            LogWR_.SaveLogWarning(CW.ConfirmG.num, CW.ConfirmG.msg + " => Ok", "WARNNING"); 
            Click_();
        }

        private void tmrConfirm_Tick(object sender, EventArgs e)
        {
            if (!CW.ConfirmG.useable) Hide();
            if (timeStamp.ElapsedMilliseconds > (CMC.Is[CMC.BzOffTime] * 1000))
            {
                if (CW.ConfirmG.AllBzNum != null)
                {
                    for (int i = 0; i < CW.ConfirmG.AllBzNum.Length; i++)
                    {
                        int iBz = CW.ConfirmG.AllBzNum[i];
                        CDO.Is[iBz] = false;
                    }
                }
                tmrConfirm.Enabled = false;
            }

            if (CW.ConfirmG.MoveOK)
            {
                lTatile.Text = CM.Name[CW.ConfirmG.MoveAxisX] + "/" + CM.Name[CW.ConfirmG.MoveAxisY] + "/Group:" + (CW.ConfirmG.Group + 1).ToString() + "/Channal:" + (CW.ConfirmG.Channal + 1).ToString();
            }
        }

        private void MovingOption_Click(object sender, EventArgs e)
        {
            int mSelectAxisY = CW.ConfirmG.MoveAxisY;
            int mSelectAxisX = CW.ConfirmG.MoveAxisX;
            int mSelectAxisT = CW.ConfirmG.MoveAxisT;
            if (!CM.STS[mSelectAxisY].bSvOn || !CM.STS[mSelectAxisX].bSvOn) return;
            if (CM.STS[mSelectAxisY].bBusy || CM.STS[mSelectAxisX].bBusy || CM.STS[mSelectAxisT].bBusy) return;

            Button bt = (Button)sender;
            double dPOS;
            if (bt.Name == "Btn_Step") {
                Pitchindex++;
                if (Pitchindex > 6) Pitchindex = 0;
                PitchPos = dPitch[Pitchindex];
                Btn_Step.Text = "STEP(um) " + PitchPos.ToString();
            }
            dPOS = PitchPos / 1000;
            if (bt.Name == "Btn_Up") {
                if (mSelectAxisY == CM.SpindleY2)
                    LAB_.DirectStartMove(mSelectAxisY, CM.STS[mSelectAxisY].CurrentPosition - dPOS, 5, "(ConFirmprocess)MovingOption_Click", false);// 피치 이송 명령 
                else
                    LAB_.DirectStartMove(mSelectAxisY, CM.STS[mSelectAxisY].CurrentPosition + dPOS, 5, "(ConFirmprocess)MovingOption_Click", false);// 피치 이송 명령 
            }
            if (bt.Name == "Btn_DOWN") {
                if (mSelectAxisY == CM.SpindleY2)
                    LAB_.DirectStartMove(mSelectAxisY, CM.STS[mSelectAxisY].CurrentPosition + dPOS, 5, "(ConFirmprocess)MovingOption_Click", false);// 피치 이송 명령
                else
                    LAB_.DirectStartMove(mSelectAxisY, CM.STS[mSelectAxisY].CurrentPosition - dPOS, 5, "(ConFirmprocess)MovingOption_Click", false);// 피치 이송 명령
            }
            if (bt.Name == "Btn_P") {
                LAB_.DirectStartMove(mSelectAxisX, CM.STS[mSelectAxisX].CurrentPosition + dPOS, 5, "(ConFirmprocess)MovingOption_Click", false);// 피치 이송 명령 
            }
            if (bt.Name == "Btn_M") {
                LAB_.DirectStartMove(mSelectAxisX, CM.STS[mSelectAxisX].CurrentPosition - dPOS, 5, "(ConFirmprocess)MovingOption_Click", false);// 피치 이송 명령 
            }
            if (bt.Name == "bFind") {
                lFindResult.BackColor = Color.White;
                dxyzt rMaching = new dxyzt(); //얼라인 결과 값 // ref DEF.RstMaching
                int ch = CInt.Is[CInt.CurMappingCh] > 1 ? 0 : CInt.Is[CInt.CurMappingCh];
                int SelectCam = (int)eCAM.Mapping;
                if (CW.ConfirmG.LowCam) SelectCam = (int)eCAM.MappingLow;
                int option = CW.ConfirmG.CenterOffsetMark ? 1 : 0;
                if (CW.ConfirmG.MoveAxisY == CM.SpindleY1) SelectCam = (int)eCAM.Spindle1;
                if (CW.ConfirmG.MoveAxisY == CM.SpindleY2) SelectCam = (int)eCAM.Spindle2;
                if (0 == CBASIC.MatchResult(T.Manual, SelectCam, ch, ref rMaching, true, option)) lFindResult.BackColor = Color.Lime;
                else lFindResult.BackColor = Color.Red;
            }
            if (bt.Name == "bMarkCenter") {
                lMarkCenterResult.BackColor = Color.White;
                int ch = CInt.Is[CInt.CurMappingCh] > 1 ? 0 : CInt.Is[CInt.CurMappingCh];
                int SelectCam = (int)eCAM.Mapping;
                if (CW.ConfirmG.LowCam)                     SelectCam = (int)eCAM.MappingLow;
                if (CW.ConfirmG.MoveAxisY == CM.SpindleY1)  SelectCam = (int)eCAM.Spindle1;
                if (CW.ConfirmG.MoveAxisY == CM.SpindleY2)  SelectCam = (int)eCAM.Spindle2;
                int Changeindex = 0;
                switch (SelectCam) {
                    case (int)eCAM.Spindle1:
                        Changeindex = 0;
                        break;
                    case (int)eCAM.Spindle2:
                        Changeindex = 1;
                        break;
                    case (int)eCAM.Mapping:
                        Changeindex = 2;
                        break;
                    case (int)eCAM.PreAlign:
                        Changeindex = 3;
                        break;
                    case (int)eCAM.MappingLow:
                        Changeindex = 4;
                        break;
                }
                int nParaNum = CMD.Sp1CamMatchMode + (Changeindex * 20) + ch;
                if (CamProcess.Get_Find(T.Manual, (int)CMD.Is[nParaNum], SelectCam, ch, ref DEF.RstMaching, false)) {
                    lMarkCenterResult.BackColor = Color.Lime;
                    eTable SelectTable = mSelectAxisX == CM.TableX1 ? eTable.Stage1 : eTable.Stage2;
                    DEF.RstMaching.t = CM.STS[mSelectAxisT].CmdPosition;
                    double dPosY = CM.STS[mSelectAxisY].CurrentPosition + DEF.RstMaching.y;
                    double dPosX = CM.STS[mSelectAxisX].CurrentPosition + DEF.RstMaching.x;
                    double dPosT = CM.STS[mSelectAxisT].CurrentPosition;
                    CBASIC.CamMarkMove(T.Mapping, "Move" + ((eCAM)SelectCam).ToString() + (SelectTable).ToString() + " MarkCenterPos", mSelectAxisX, mSelectAxisY, mSelectAxisT, dPosX, dPosY, dPosT);
                }
                else lMarkCenterResult.BackColor = Color.Red;
            }
        }

        private void CHK_REPEAT_MATCHING_CheckedChanged(object sender, EventArgs e)
        {
            CBit.Is[CBit.OptionPatternMatchNotRepeat] = CHK_REPEAT_MATCHING.Checked;
        }

        private void Confirm_Load(object sender, EventArgs e)
        {
            DEF.ProWarningEvent += EventResultClick;
        }
    }
}
