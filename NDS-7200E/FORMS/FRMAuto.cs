using HalconDotNet;
using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.RESOURCE;
using NDS_7200E.SEQ;
using NDS_7200E.VISION;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class FRMAuto : Form
    {
        Control ctlSender;
        HWindowControl hWindowDisplay;
        public HWindowControl hWindowDisplayKerf;
        Label lbl;
        FileInfo isMappingTrainFile;
        DataGridViewRow drow { get; set; }

        private readonly Image iSTAGE1 = new Bitmap(317, 327); //317, 325 -> 317, 327
        private readonly Image iSTAGE2 = new Bitmap(317, 327);
        Image[] STAGE { get; set; }
        
        int isIsp = 0, isIspOff = 0;
        int[] LabelPauseOn;
        int[] LabelPauseOff;
        Label[] LabelPause { get; set; }

        int DicingRunStateBlinkCnt = 0;
        int ToStopBlinkCnt = 0;
        int ElectricBoxTempOn = 0;

        public FRMAuto()
        {
            InitializeComponent();

            STAGE = new Image[] { iSTAGE1, iSTAGE2 };

            lbStage1Vac.TabIndex = CAI.STAGE1_WORK_VAC;
            lbStage2Vac.TabIndex = CAI.STAGE2_WORK_VAC;

            dgvInfo.RowCount = 2;
            for (int n = 0; n < dgvInfo.RowCount; n++)
            {
                drow = dgvInfo.Rows[n];
                drow.Height = 21;
            }
            dgvInfo[0, 0].Value = "● LD STACKER";
            dgvInfo[1, 0].Value = "● LD PICKER";
            dgvInfo[2, 0].Value = "● STAGE 1";
            dgvInfo[3, 0].Value = "● STAGE 2";
            dgvInfo[0, 1].Value = "● SPINNER";
            dgvInfo[1, 1].Value = "● ULD PICKER";
            dgvInfo[2, 1].Value = "● ULD STACKER";

            LabelPauseOn = new int[] { isIsp };
            LabelPauseOff = new int[] { isIspOff };
            LabelPause = new Label[] { lVewSampleInspection };
        }

        public void SetTextLanguage()
        {
            lSTAGE1.Text = Str.STAGE1;
            lSTAGE2.Text = Str.STAGE2;
            lSP1.Text = Str.SPINDLE1;
            lSP2.Text = Str.SPINDLE2;
            swStart.Text = Str.START;
            swStop.Text = Str.STOP;
            swInitial.Text = Str.INITIALIZE;
            BTN_FRONT_DOOR_OC.Text = Str.MAGZINE_DOOR;
            BTN_DOOR_OC.Text = Str.FRAME_DOOR;
            btnST1JobReset.Text = Str.STAGE1_JOB_RESET;
            btnST2JobReset.Text = Str.STAGE2_JOB_RESET;
            btnLOADING_STOP.Text = Str.STACKER_LOADING_STOP;
            btnLDStacker.Text = Str.STACKER_SUPPY;
            btnULDStacker.Text = Str.STACKER_OUTPUT;
            lWork1Pi.Text = Str.PI;
            lWork1Ch.Text = Str.CH;
            //lWork1ChSpeed.Text = Str.SPEED;
            lWork2Pi.Text = Str.PI;
            lWork2Ch.Text = Str.CH;
            //lWork2ChSpeed.Text = Str.SPEED;
            lCurrentRPM.Text = Str.SPINDLE_RPM;
            lBladeHight.Text = Str.BLADE_HEIGHT;
            lContactPos.Text = Str.CONTACT_POS;
            lLifeLine.Text = Str.LIFE_LENGTH;
            lCuttingCount.Text = Str.LIFE_COUNT;
            lContact.Text = Str.CONTACT;
            lFirstSpindleExposureUsed.Text = Str.EXPOSRE;
            lSpindleIndex.Text = Str.COUNT;
            BTN_DryRun.Text = Str.DRY_RUN;
            btn_RemoteControlUse.Text = Str.REMOTE_CONTROL_USE;
            BLight.Text = Str.LIGHT;

            lBladeState.Text = Str.lBladeState;
            lWork1BladeState.Text = Str.lWorkBladeState;
            lWork2BladeState.Text = Str.lWorkBladeState;
            lWorkStageVac.Text = Str.lWorkStageVac;
            lAmpere.Text = Str.lAmpere;
            lSpindleSpec.Text = Str.lSpindleSpec;

            lStage1MarkLength.Text = Str.lStage1MarkLength;
            lStage2MarkLength.Text = Str.lStage2MarkLength;
        }

        public void Ini()
        {
            Get_StageVac();

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            pCAM5.Visible = DATA_.InfoMappingLens == (int)eSelectLens.HighScale ? false : true;

            Visible = true;
            timer.Enabled = true;
            VisionWindows();
            //CMC.Is[CMC.UseAI] = (int)eUSE.Use;
        }

        public void GetPreAlignTrainImage()
        {
            isMappingTrainFile = new FileInfo(PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + ((int)eCAM.PreAlign).ToString() + "0.jpg");
            if (isMappingTrainFile.Exists == true)
            {
                using (FileStream fs = new FileStream((PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + ((int)eCAM.PreAlign).ToString() + "0.jpg"), FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fs);
                    Bitmap bitmap = new Bitmap(source);
                    pTrainImage_Pre.Image = bitmap;
                    pTrainImage_Pre.Invalidate();
                    fs.Close();
                }
            }
            else
            {
                pTrainImage_Pre.Image = null;
            }
            isMappingTrainFile = new FileInfo(PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + ((int)eCAM.PreAlign).ToString() + "0_1.jpg");
            if (isMappingTrainFile.Exists == true)
            {
                using (FileStream fs = new FileStream((PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + ((int)eCAM.PreAlign).ToString() + "0_1.jpg"), FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fs);
                    Bitmap bitmap = new Bitmap(source);
                    pTrainImage_Pre1.Image = bitmap;
                    pTrainImage_Pre1.Invalidate();
                    fs.Close();
                }
            }
            else
            {
                pTrainImage_Pre1.Image = null;
            }
        }

        void Get_StageVac()
        {
            lbStage1Vac.Text = CAI.Set[CAI.STAGE1_WORK_VAC].ToString();
            lbStage2Vac.Text = CAI.Set[CAI.STAGE2_WORK_VAC].ToString();
        }

        private void HWindowCreate()
        {
            if (CheckFunc() == false)
            {
                hWindowDisplay = new HWindowControl();
                hWindowDisplayKerf = new HWindowControl();
                lblMappingAlignResult.Controls.Add(hWindowDisplay);
                pKerfResult.Controls.Add(hWindowDisplayKerf);
                hWindowDisplay.BackColor = Color.Black;
                hWindowDisplay.BorderColor = Color.Black;
                hWindowDisplay.ImagePart = new Rectangle(0, 0, 640, 480);
                hWindowDisplay.Location = new Point(0, 2);
                hWindowDisplay.Name = "hWindowDisplay";
                hWindowDisplay.Size = new Size(640, 480);
                hWindowDisplay.TabIndex = 0;
                hWindowDisplay.WindowSize = new Size(640, 480);
                hWindowDisplay.MouseDown += new MouseEventHandler(hWindowDisplay_MouseDown);
                hWindowDisplayKerf.BackColor = Color.Black;
                hWindowDisplayKerf.BorderColor = Color.Black;
                hWindowDisplayKerf.ImagePart = new Rectangle(0, 0, 435, 285);
                hWindowDisplayKerf.Location = new Point(0, 2);
                hWindowDisplayKerf.Name = "hWindowDisplay";
                hWindowDisplayKerf.Size = new Size(435, 285);
                hWindowDisplayKerf.TabIndex = 0;
                hWindowDisplayKerf.WindowSize = new Size(435, 285);
            }
        }

        private void hWindowDisplay_MouseDown(object sender, MouseEventArgs e)
        {
            int icamera = VISION_.SelectCamera;
            if ((icamera == (int)eCAM.Mapping) && CW.ConfirmUser[CW.RunningMassage].MoveOK) {
                C.Cam.AutoPageCheck = true;
                C.Cam.Mouse_Area(hWindowDisplay, e.X, e.Y);
                C.Cam.AutoPageCheck = false;
            }
        }

        public void DocMES()
        {
            F.SecsGem.FormBorderStyle = FormBorderStyle.None;
            F.SecsGem.Size = pnlMes.Size;
            F.SecsGem.Top = -1;
            F.SecsGem.Left = -1;
            F.SecsGem.TopLevel = false;
            pnlMes.Controls.Add(F.SecsGem);
            F.SecsGem.Show();
        }
        public void UnDocMes() { pnlMes.Controls.Remove(F.SecsGem); }

        private static bool CheckFunc()
        {
            try
            {
                CBit.Is[CBit.halconlicense] = true;
                HOperatorSet.WaitSeconds(0.001);
            }
            catch (HOperatorException)
            {
                CBit.Is[CBit.halconlicense] = false;
                return true; // 라이센스 에러 
            }
            return false;
        }

        public void ACS_RecipeChage()
        {
            GetPreAlignTrainImage();
        }

        public void AddProcessMessage(int tn, string msg)
        {
            if (tn < 0) return;
            try
            {
                if (msg == "" || msg == null) return;
                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        AddProcessMessage(tn, msg);
                    });
                }
                else
                {
                    listLog.BeginUpdate();
                    if (listLog.Items.Count > 1000) listLog.Items.RemoveAt(0);
                    ListViewItem lvi = new ListViewItem(DateTime.Now.ToString("HH:mm:ss.ff"));
                    lvi.SubItems.Add(DATA_.ThreadName[tn]);
                    lvi.SubItems.Add(msg);
                    listLog.Items.Add(lvi);
                    listLog.Items[listLog.Items.Count - 1].EnsureVisible();
                    listLog.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                LogWR_.DebugPrint("[FRMAuto-AddProcessMessage] " + ex.Message);
            }
        }
        public void AddPatterResultMessage(string XPos, string YPos, string Angle, string Score, string Result)
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        AddPatterResultMessage(XPos, YPos, Angle, Score, Result);
                    });
                }
                else
                {
                    listPatternResult.BeginUpdate();
                    if (listPatternResult.Items.Count > 1000) listPatternResult.Items.RemoveAt(0);
                    ListViewItem lvi = new ListViewItem(DateTime.Now.ToString("HH:mm:ss.ff"));
                    lvi.SubItems.Add(XPos);
                    lvi.SubItems.Add(YPos);
                    lvi.SubItems.Add(Angle);
                    lvi.SubItems.Add(Score);
                    lvi.SubItems.Add(Result);
                    listPatternResult.Items.Add(lvi);
                    listPatternResult.Items[listPatternResult.Items.Count - 1].EnsureVisible();
                    listPatternResult.EndUpdate();
                }
            }
            catch (Exception e)
            {
                LogWR_.DebugPrint("[FRMAuto-AddPatterResultMessage] " + e.Message);
            }
        }

        private void FRMAuto_Load(object sender, EventArgs e)
        {
            HWindowCreate(); //할콘 윈도우 생성 
            #region "MMI 원격제어 버튼 디스플레이"
            string sLmsg;
            MMI.ReadRemoteControlData();
            if (MMI.iRemoteControlUse == 0)
            {
                btn_RemoteControlUse.BackColor = Color.Red;
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "원격제어 제한" : "  Remote Control Unuse";
            }
            else
            {
                btn_RemoteControlUse.BackColor = Color.Black;
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "원격제어 허용" : "  Remote Control Use";
            }
            #endregion "MMI 원격제어 버튼 디스플레이"

            LogWR_.ProAcsRecipeChangeEvent += ACS_RecipeChage;
            LogWR_.ProMsgEvent += AddProcessMessage;
            DEF.ProMSGEvent += AddProcessMessage;
            CamProcess.ProMSGEvent += AddPatterResultMessage;
            DocMES();

            tclSTATE_VIEW.DrawMode = TabDrawMode.OwnerDrawFixed;

            if (Iverter.m_IsOpen[(int)eSpindle.Sp1]) Iverter.Send((int)eSpindle.Sp1);
            if (Iverter.m_IsOpen[(int)eSpindle.Sp2]) Iverter.Send((int)eSpindle.Sp2);

            if (DATA_.InfoKerfMaesure == (int)eUSE.NotUse)
            {
                tclSTATE_VIEW.TabPages.Remove(tabKerfView);
            }// 커프측정 가능 설비 아니면 커프 이미지 화면 안보이게 하려고

            UTIL_.SetFrame(PNL_MSDC, false, 30, 540, 570, 320); //15, 529, 611, 342 -> 30, 540, 570, 320
            UTIL_.SetFrame(pbxElectricBoxTemp, true, 12, 10, 470, 25);
            UTIL_.SetFrame(pWaterCheckViewer, false, 2, 113, 498, 209);
            //pbxElectricBoxTemp.Image = UTIL_.ChangeOpacity(pbxElectricBoxTemp.Image, 0.7f);
            //pbxElectricBoxTemp.SendToBack();

            lblMEMO.Text = DEF.MCMemo;

            BTN_DOOR_OC.Visible = DATA_.InfoSafetyMode == (int)eUSE.Use ? false : true;
            BTN_DoorLock.Visible = DATA_.InfoSafetyMode == (int)eUSE.Use ? false : true;
        }

        private void FRMAuto_FormClosing(object sender, FormClosingEventArgs e)
        {
            LogWR_.ProAcsRecipeChangeEvent -= ACS_RecipeChage;
            LogWR_.ProMsgEvent -= AddProcessMessage;
            DEF.ProMSGEvent -= AddProcessMessage;
            CamProcess.ProMSGEvent -= AddPatterResultMessage;
        }

        public void VisionWindows()
        {//NoDraw 화면에 스위치 안그리기
            if (CheckFunc() == false)
            {
#if _HALCON_12
                CamProcess.Set_WindowsID(
                    F.Auto.hWindowDisplay.HalconID, F.Auto.hWindowDisplay.HalconID, (IntPtr)0,
                    F.Auto.hWindowDisplay.HalconID, F.Auto.hWindowDisplay.HalconID, true);
                C.Cam.Grab_Live(true);
#else
                CamProcess.Set_WindowsID(
                   F.Auto.hWindowDisplay.HalconWindow, F.Auto.hWindowDisplay.HalconWindow, null,
                   F.Auto.hWindowDisplay.HalconWindow, F.Auto.hWindowDisplay.HalconWindow, true);
                C.Cam.Grab_Live(true);
#endif
            }
        }

        public bool VisionFindImage(int Number, string Filepath)
        {
            FileInfo isfile = new FileInfo(Filepath);
            if (isfile.Exists == true)
            {
                try
                {
                    using (FileStream fsIn = new FileStream((Filepath), FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        Image source = Image.FromStream(fsIn);
                        Bitmap bitmap = new Bitmap(source);
                        if (Number == (int)eCAM.Mapping)
                        {
                            ptbMappingAlignMark.Image = bitmap;
                            ptbMappingAlignMark.Invalidate();
                        }
                        if (Number == (int)eCAM.Spindle1)
                        {
                            ptbSP1AlignMark.Image = bitmap;
                            ptbSP1AlignMark.Invalidate();
                        }
                        if (Number == (int)eCAM.Spindle2)
                        {
                            ptbSP2AlignMark.Image = bitmap;
                            ptbSP2AlignMark.Invalidate();
                        }
                        if (Number == (int)eCAM.PreAlign)
                        {
                            ptbPreAlignMark.Image = bitmap;
                            ptbPreAlignMark.Invalidate();
                        }
                        fsIn.Close();
                    }
                }
                catch (Exception EX)
                {
                    LogWR_.SaveLogException("VisionFindImage FAIL (cam" + Number.ToString() + ")", EX);
                }
            }
            return true;
        }

        public void VisionKerfImage(int Number, string Filepath)
        {
            FileInfo isfile = new FileInfo(Filepath);
            if (isfile.Exists == true)
            {
                using (FileStream fsIn = new FileStream((Filepath), FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    if (Number == 0)
                    {
                        pKerfResult.Image = bitmap;
                        pKerfResult.Invalidate();
                    }
                    fsIn.Close();
                }
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;
            INVOKE_CHK();
            COLOR_BUTTON();

            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                LB_BarSize.Text = "[SMALL BAR]" + CDbl.Is[CDbl.ProductSizeX].ToString() + "/" + CDbl.Is[CDbl.ProductSizeY].ToString();
                LB_BAR_INFO.Text = "SMALL BAR";
            }
            else {
                LB_BarSize.Text = "[LARGE BAR]" + CDbl.Is[CDbl.ProductSizeX].ToString() + "/" + CDbl.Is[CDbl.ProductSizeY].ToString();
                LB_BAR_INFO.Text = "LARGE BAR";
            }

            lbAIEngine.ForeColor = CMC.Is[CMC.UseAI] == (int)eUSE.Use ? Color.Lime : Color.White;
            lbAiEngineCenterMove.BackColor = CBit.Is[CBit.AiMarkPitchMove] ? Color.Lime : Color.DarkOliveGreen;
            lbStageVacLimit.Text = DATA_.StageVacCheckLimit.ToString();

            LB_RECIPE_MODEL.ForeColor = CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use ? Color.Lime : Color.White;
            LB_RECIPE_THICKNESS_INFO.ForeColor = CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use ? Color.Lime : Color.White;
            LBL_MODEL.Text = DATA_.RecipeMode;
            LBL_THICKNESS_INFO.Text = DATA_.RecipeThickness;

            LBL_SP1_BLADE_OD.Text = CDbl.Is[CDbl.Sp1BladeOD].ToString();
            LBL_SP2_BLADE_OD.Text = CDbl.Is[CDbl.Sp2BladeOD].ToString();
            LBL_FLANGE_OD.Text = CMC.Is[CMC.StanderdSindleMountOD] == 0 ? "49.5" : "46.8"; //7200는 무조건 49.5임! // CDbl.Is[CDbl.FlangeOD].ToString(); //RearFlangeOD
            LBL_SP1_EXPOSURE.Text = CDbl.Is[CDbl.CurExposureSp1].ToString();
            LBL_SP2_EXPOSURE.Text = CDbl.Is[CDbl.CurExposureSp2].ToString();
            LBL_INTERLOCK_EXPOSURE.Text = CDbl.Is[CDbl.IntkExposureSp1].ToString("N3") + "/" + CDbl.Is[CDbl.IntkExposureSp2].ToString("N3");

            //MSDC 실행 확인 !
            P_DAILY.BackColor   = MSDC.DailyTest ? Color.Lime : Color.DarkGreen;
            P_WEEKLY.BackColor  = MSDC.WeeklyTest ? Color.Lime : Color.DarkGreen;
            P_MONTHLY.BackColor = MSDC.MonthlyTest ? Color.Lime : Color.DarkGreen;
            PNL_MSDC.Visible    = MSDC.DailyTest || MSDC.WeeklyTest || MSDC.MonthlyTest ? true : false;
            //MSDC 실행 확인 !

            pCAM1.BackColor = VISION_.Data[0].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM2.BackColor = VISION_.Data[1].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM3.BackColor = VISION_.Data[2].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM4.BackColor = VISION_.Data[3].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM5.BackColor = VISION_.Data[4].CamConnect ? Color.Lime : Color.DarkGreen;

            DRAW_STAGE(pbxWorkStage1, (int)eTable.Stage1);
            DRAW_STAGE(pbxWorkStage2, (int)eTable.Stage2);

            lSetRpm.Visible = CE.Is[CE.emsSP1_RunningOverTime] || CE.Is[CE.emsSP2_RunningOverTime] ? true : false;
            lSetRpm.Text = "SET WAIT RPM SET/CUR SP " + CStr.Is[CStr.WaitRPM];

            //SAFETY MODE SWITCH 추가됨
            //BTN_DOOR_OC.Visible = DATA_.InfoSafetyMode == (int)eUSE.Use ? false : true;
            //BTN_DoorLock.Visible = DATA_.InfoSafetyMode == (int)eUSE.Use ? false : true;
            lSTAGE1.ForeColor = CMC.Is[CMC.SkipStage1] == (int)eUSE.Skip ? Color.Red : Color.Black;
            lSTAGE2.ForeColor = CMC.Is[CMC.SkipStage2] == (int)eUSE.Skip ? Color.Red : Color.Black;
            lACSInterlock.BackColor = CStr.Is[CStr.ACS_INTERLOCK] == "1" ? Color.Red : Color.White;

            ledACS.BackColor = CBit.Is[CBit.ASCReading] ? Color.Lime : Color.OliveDrab;
            lACS_LOTVALIDATAION.Text = "LOT VALIDATION : " + CStr.Is[CStr.EQP_LOTVALIDATION];
            lACS_EQP_RESULT.Text = "EQP RESULT : " + CStr.Is[CStr.EQP_REQUEST];
            lACS_RESULT.Text = "ACS RESULT : " + CStr.Is[CStr.ACS_REQUEST];

            lbPreAlign.BackColor = CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use ? Color.Lime : Color.DarkOliveGreen;

            lbOneCycleStartTime.Text = CDbl.Is[CDbl.TactTimeStart].ToString();
            lbFirstBar.BackColor = CBit.Is[CBit.FirstStart] ? Color.Lime : Color.White;
            lbJobResetCTWriteSkip.BackColor = CBit.Is[CBit.JobResetWriteSkip] ? Color.Red : Color.White;

            LB_EQ_WORK.Text = CBit.Is[CBit.EQ_NotWork] ? "EQ_WORKED" : "EQ_WORING";
            LB_EQ_WORK.ForeColor = CBit.Is[CBit.EQ_NotWork] ? Color.Red : Color.Lime;
            lbRunDown_NotBar.Text = CInt.Is[CInt.RunDownCheckCnt].ToString("D3");
            if (CBit.Is[CBit.EQ_NotWork] && DATA_.eMCStatus == eMachineStatus.AUTO) {
                if (CInt.Is[CInt.RunDownCheckCnt] >= 3000) {
                    CInt.Is[CInt.RunDownCheckCnt] = 0;
                    if (CMC.Is[CMC.UseRunDown_NotBar] == (int)eUSE.Use) {
                        CDI.Is[CDI.VtStop] = true;
                    }
                } // 10분정도 소재 없이 런다운 상태이면 강제 stop! 3000 * 200 = 600,000
                else CInt.Is[CInt.RunDownCheckCnt]++;
            } // 자동 운전 중에 소재 없으면 !!!  (200msec)
            else CInt.Is[CInt.RunDownCheckCnt] = 0;

            lbOneDayOutCount.Text = "ONE DAY OUTPUT COUNT : " + CInt.Is[CInt.OneDay_OutCnt].ToString();

            if (ComElectronic.Temperature > CMC.Is[CMC.ElectricBoxTempCheckValue] && CMC.Is[CMC.ElectricBoxTempCheckValue] > 0) {
                //pbxElectricBoxTemp.Visible = true;
                if (ElectricBoxTempOn > 6) {
                    ElectricBoxTempOn = 0;
                    pbxElectricBoxTemp.Visible = !pbxElectricBoxTemp.Visible;
                }
                ElectricBoxTempOn++;
            } // 200 msec
            else {
                pbxElectricBoxTemp.Visible = false;
                ElectricBoxTempOn = 0;
            }

            if (CBit.Is[CBit.SawingWaterErr]) {
                lbWaterWanningMessage.Text = CStr.Is[CStr.SawingWaterErrMesage];
                if (CStr.Is[CStr.SawingWaterErrMesage] != "") {
                    pWaterCheckViewer.Visible = true;
                }
            }
            else pWaterCheckViewer.Visible = false;

            lbIndexAutoSaveMode.BackColor       = CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use ? Color.Lime : Color.DimGray;
            lbIndexAutoSaveMode.ForeColor       = CBit.Is[CBit.IndexAutoSaveMode] ? Color.DarkRed : Color.Black;
            lbIndexAutoSaveBackUpCount.Visible  = CBit.Is[CBit.IndexAutoSaveMode] ? true : false;
            lbIndexAutoSaveBackUpCount.Text     = (CInt.Is[CInt.IndexAutoSaveBackUpDataCnt] + 1).ToString() + "/" + CMC.Is[CMC.IndexAutoSaveBackUpDataCount].ToString();

            pnlBladeThickness.Visible = CMC.Is[CMC.UseASC_AddPara] == (int)eUSE.Use ? true : false;
            lbBladeThickness.Text = "SP1 = " + BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString() + "/" + CDbl.Is[CDbl.RMS_Spinble1BladeThickness].ToString() + '\n' + 
                                    "SP2 = " + BLADE_.Data[(int)eSpindle.Sp2].Thickness.ToString() + "/" + CDbl.Is[CDbl.RMS_Spinble2BladeThickness].ToString();

            BTN_TEST.Visible    = false;   //TEST 용도!!
            timer.Enabled       = true;
        }
        public void INVOKE_CHK()
        {
            try
            {
                DATA_.viewSPC = DATA_.oSPC;
                lbVISION.Text = CBit.Is[CBit.halconlicense] ? DATA_.MCHalconVer : "VISION LICENES FAIL!";
                lbVISION.BackColor = CBit.Is[CBit.halconlicense] ? Color.LawnGreen : Color.IndianRed; //(Orange : Red)
                lbYIndexOffset.Text = CDbl.Is[CDbl.YIndexOffset].ToString() + "(" + CDbl.Is[CDbl.CenterIndexOffset].ToString() + ")" + ETC.NewLine + CDbl.Is[CDbl.TIndexOffset].ToString(); //(Math.Round(CDbl.Is[CDbl.MarkLength], 4)).ToString();

                lbWork1Pi.Text = (CInt.Is[CInt.CurGroup1] + 1).ToString("0");
                lbWork1Ch.Text = (CInt.Is[CInt.CurCh1] + 1).ToString("0");
                lbWork1ChSpeed.Text = CDbl.Is[CDbl.St1DistanceX].ToString("N3") + "mm" + ETC.NewLine + CDbl.Is[CDbl.St1SawSpd].ToString() + " mm/sec";
                lbWork1BladeState.Text = "SP1:" + ((eBladeState)BLADE_.SP1ChuckStatus[(int)eTable.Stage1]).ToString() + ETC.NewLine + "SP2:" + ((eBladeState)BLADE_.SP2ChuckStatus[(int)eTable.Stage1]).ToString();
                lbStage1MarkLength.Text = (Math.Round(CDbl.Is[CDbl.St1TopMarkLength], 4)).ToString() + ETC.NewLine + (Math.Round(CDbl.Is[CDbl.St1BtmMarkLength], 4)).ToString();

                lbWork2Pi.Text = (CInt.Is[CInt.CurGroup2] + 1).ToString("0");
                lbWork2Ch.Text = (CInt.Is[CInt.CurCh2] + 1).ToString("0");
                lbWork2ChSpeed.Text = CDbl.Is[CDbl.St2DistanceX].ToString("N3") + "mm" + ETC.NewLine + CDbl.Is[CDbl.St2SawSpd].ToString() + " mm/sec";
                lbWork2BladeState.Text = "SP1:" + ((eBladeState)BLADE_.SP1ChuckStatus[(int)eTable.Stage2]).ToString() + ETC.NewLine + "SP2:" + ((eBladeState)BLADE_.SP2ChuckStatus[(int)eTable.Stage2]).ToString();
                lbStage2MarkLength.Text = (Math.Round(CDbl.Is[CDbl.St2TopMarkLength], 4)).ToString() + ETC.NewLine + (Math.Round(CDbl.Is[CDbl.St2BtmMarkLength], 4)).ToString();

                lbCurrentRPMZ1.Text = Math.Ceiling(Iverter.mConvActRPM[(int)eSpindle.Sp1]) + "/" + BLADE_.Sts[(int)eSpindle.Sp1].RefSpd + " rpm" + '\n' + "(" + Iverter.mRefPRM[(int)eSpindle.Sp1] + ")";
                lbCurrentRPMZ2.Text = Math.Ceiling(Iverter.mConvActRPM[(int)eSpindle.Sp2]) + "/" + BLADE_.Sts[(int)eSpindle.Sp2].RefSpd + " rpm" + '\n' + "(" + Iverter.mRefPRM[(int)eSpindle.Sp2] + ")";
                if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use)
                {
                    lbBladeHightZ1.Text = (Math.Round(CDbl.Is[CDbl.Sp1RunAutoDnPitch], 4)).ToString() + "/" + CMD.Is[CMD.WarpageDepthZ1].ToString();
                    lbBladeHightZ2.Text = (Math.Round(CDbl.Is[CDbl.Sp2RunAutoDnPitch], 4)).ToString() + "/" + CMD.Is[CMD.WarpageDepthZ2].ToString();
                }
                else
                {
                    lbBladeHightZ1.Text = (Math.Round(CDbl.Is[CDbl.Sp1RunAutoDnPitch], 4)).ToString() + "/" + CMD.Is[CMD.DepthZ1].ToString();
                    lbBladeHightZ2.Text = (Math.Round(CDbl.Is[CDbl.Sp2RunAutoDnPitch], 4)).ToString() + "/" + CMD.Is[CMD.DepthZ2].ToString();
                }

                lbContactPosZ1.Text = CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non ? CMC.Is[CMC.SP1NonContactResult].ToString("N3") : "ST1:" + CMC.Is[CMC.SP1St1ChuckContactResult].ToString("N3") + ETC.NewLine + "ST2:" + CMC.Is[CMC.SP1St2ChuckContactResult].ToString("N3");
                lbContactPosZ2.Text = CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non ? CMC.Is[CMC.SP2NonContactResult].ToString("N3") : "ST1:" + CMC.Is[CMC.SP2St1ChuckContactResult].ToString("N3") + ETC.NewLine + "ST2:" + CMC.Is[CMC.SP2St2ChuckContactResult].ToString("N3");

                lbLifeLineZ1.Text = (CDbl.Is[CDbl.MileafeSp1Length] / 1000).ToString("0.000") + "/" + BLADE_.Data[(int)eSpindle.Sp1].TotalLength.ToString("0");
                lbLifeLineZ1.BackColor = (CDbl.Is[CDbl.MileafeSp1Length] / 1000 > BLADE_.Data[(int)eSpindle.Sp1].TotalLength) ? Color.Red : Color.Silver;

                lbLifeLineZ2.Text = (CDbl.Is[CDbl.MileafeSp2Length] / 1000).ToString("0.000") + "/" + BLADE_.Data[(int)eSpindle.Sp2].TotalLength.ToString("0");
                lbLifeLineZ2.BackColor = (CDbl.Is[CDbl.MileafeSp2Length] / 1000 > BLADE_.Data[(int)eSpindle.Sp2].TotalLength) ? Color.Red : Color.Silver;

                lbCuttingCountZ1.Text = CDbl.Is[CDbl.MileafeSP1Cnt].ToString();
                lbCuttingCountZ2.Text = CDbl.Is[CDbl.MileafeSP2Cnt].ToString();

                lbContactZ1.Text = BLADE_.UseCnt[(int)eSpindle.Sp1].ToString() + "/" + CMD.Is[CMD.ProcessContackZ1Count].ToString();
                lbContactZ2.Text = BLADE_.UseCnt[(int)eSpindle.Sp2].ToString() + "/" + CMD.Is[CMD.ProcessContackZ2Count].ToString();

                lbFirstSpindleExposureUsed.Text = BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000") + "/" + CDbl.Is[CDbl.CurExposureSp1].ToString("0.000");
                lbSecondSpindleExposureUsed.Text = BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000") + "/" + CDbl.Is[CDbl.CurExposureSp2].ToString("0.000");

                LB_ExposureConsumption.Visible = DATA_.eLoginLevel >= eLogLevel.ADMIN ? true : false;
                LB_ExposureConsumption.Text = "BLADE EXPOSURE : " + CDbl.Is[CDbl.ExposureConsumptionSp1].ToString() + "/" + CDbl.Is[CDbl.ExposureConsumptionSp2].ToString() + " => (" + (Math.Round(CDbl.Is[CDbl.Consumption], 5)).ToString() + "/" + (Math.Round(CDbl.Is[CDbl.OneCutPitch], 5)).ToString() + ")";

                lbFirstSpindleExposureUsed.BackColor = (BLADE_.UseExposure[(int)eSpindle.Sp1] > CDbl.Is[CDbl.CurExposureSp1]) ? Color.Red : Color.Silver;

                lbSecondSpindleExposureUsed.BackColor = (BLADE_.UseExposure[(int)eSpindle.Sp2] > CDbl.Is[CDbl.CurExposureSp2]) ? Color.Red : Color.Silver;

                INFO_MANUAL_DOWN_PITCH.Visible = DATA_.eLoginLevel >= eLogLevel.ADMIN ? true : false;
                INFO_MANUAL_DOWN_PITCH.Text = CInt.Is[CInt.Sp1AutoDownChkCnt].ToString() + "=" + CDbl.Is[CDbl.Sp1AutoDownPitch].ToString() + "/" + CInt.Is[CInt.Sp2AutoDownChkCnt].ToString() + "=" + CDbl.Is[CDbl.Sp2AutoDownPitch].ToString();

                LB_USE_BLADE_AUTO_DOWN.Visible = CBit.Is[CBit.UseBladeAutoDown];
                if (CBit.Is[CBit.St1DicingStart])
                {
                    LB_USE_BLADE_AUTO_DOWN.Text = DICING_.Sp1AutoDownPitch[CInt.Is[CInt.CurCh1]].ToString() + "," + DICING_.Sp2AutoDownPitch[CInt.Is[CInt.CurCh1]].ToString() + "(" + DICING_.AutoDownPitchAmpling[CInt.Is[CInt.CurCh1]] + ")";
                }
                if (CBit.Is[CBit.St2DicingStart])
                {
                    LB_USE_BLADE_AUTO_DOWN.Text = DICING_.Sp1AutoDownPitch[CInt.Is[CInt.CurCh2]].ToString() + "," + DICING_.Sp2AutoDownPitch[CInt.Is[CInt.CurCh2]].ToString() + "(" + DICING_.AutoDownPitchAmpling[CInt.Is[CInt.CurCh2]] + ")";
                }

                LB_USE_BLADE_MANUAL_DOWN.Text = DICING_.Saw[CInt.Is[CInt.CurDicingChannel]].ManualDownIndexZ1.ToString() + "=" + ((double)(DICING_.Saw[CInt.Is[CInt.CurDicingChannel]].ManualDownPitchZ1 + 1) / 1000).ToString() + "/" + DICING_.Saw[CInt.Is[CInt.CurDicingChannel]].ManualDownIndexZ2.ToString() + "=" + ((double)(DICING_.Saw[CInt.Is[CInt.CurDicingChannel]].ManualDownPitchZ2 + 1) / 1000).ToString();

                if (lbLifeLineZ1.BackColor == Color.Red || lbLifeLineZ2.BackColor == Color.Red || lbFirstSpindleExposureUsed.BackColor == Color.Red || lbSecondSpindleExposureUsed.BackColor == Color.Red) {
                    if (CBit.Check(CBit.DisBladeLife, false)) {
                        UTIL_.DELAY(300);
                        TOWER.Send_WARNING("Blade Life Err");
                    }
                }
                else CBit.Is[CBit.DisBladeLife] = false;

                lbSp1_BladeState.Text = ((eBladeState)BLADE_.NonStatus[(int)eSpindle.Sp1]).ToString();
                lbSp2_BladeState.Text = ((eBladeState)BLADE_.NonStatus[(int)eSpindle.Sp2]).ToString();

                lbSp1_Spec.Text = BLADE_.Data[(int)eSpindle.Sp1].Spec;
                lbSp2_Spec.Text = BLADE_.Data[(int)eSpindle.Sp2].Spec;

                lbFirstSpindleIndex.Text = CInt.Is[CInt.Sp1SawCnt].ToString() + "/" + lal_Sp1number.Text;
                lbSecondSpindleIndex.Text = CInt.Is[CInt.Sp2SawCnt].ToString() + "/" + lal_Sp2number.Text;

                lbAmpere1.Text = BLADE_.Sts[(int)eSpindle.Sp1].ActCur.ToString();
                lbAmpere2.Text = BLADE_.Sts[(int)eSpindle.Sp2].ActCur.ToString();
                lbWorkStage1Vac.Text = CAI.Measure[CAI.STAGE1_WORK_VAC].ToString("N3");
                lbWorkStage2Vac.Text = CAI.Measure[CAI.STAGE2_WORK_VAC].ToString("N3");

                pbrStage1Vac.Value = (int)CAI.Measure[CAI.STAGE1_WORK_VAC];
                pbrStage2Vac.Value = (int)CAI.Measure[CAI.STAGE2_WORK_VAC];

                lbMachineStartTime.Text = DATA_.cMATH.IntToTime(DATA_.viewSPC.nWorkTime);
                lbRunTime.Text = DATA_.cMATH.IntToTime(DATA_.viewSPC.nRunTime);
                lbStopTime.Text = DATA_.cMATH.IntToTime(DATA_.viewSPC.nStopTime);
                lbAlarmTime.Text = DATA_.cMATH.IntToTime(DATA_.viewSPC.nErrorTime);
                lbContinueRunningTime.Text = DATA_.cMATH.IntToTime(DATA_.viewSPC.nContinueRunTime);
                lbAlarmCount.Text = CInt.Is[CInt.ErrorCount].ToString();

                lbMTBI.Text = DATA_.cMATH.IntToTime((long)TOWER.dMTBI);
                lbMTTR.Text = DATA_.cMATH.IntToTime((long)TOWER.dMTTR);

                lbST.Text = CDbl.Is[CDbl.STTact].ToString();

                lbBarNotRunCnt.Text = CDbl.Is[CDbl.BarNotRunTime].ToString();
                lbRunCycleTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.BarRunCycle]);
                lbCycleTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.TimeCycle]);
                CDbl.Is[CDbl.UPH] = CDbl.Is[CDbl.TimeCycle] <= 0 ? 0 : (3600 / CDbl.Is[CDbl.TimeCycle]) * 1;
                lbUPH.Text = CDbl.Is[CDbl.UPH].ToString("N3"); //DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.UPH]);

                lbWorkingRate.Text = ((double)(((double)DATA_.viewSPC.nRunTime / (double)DATA_.viewSPC.nWorkTime) * 100)).ToString("N3") + " %";
                lbStage1CuttingTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.St1DicingCycleTime]);
                lbStage2CuttingTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.St2DicingCycleTime]);
                lbTotalWorkCount.Text = CInt.Is[CInt.OutCnt].ToString();

                lbCountactTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.ContactCycleTime]);
                lbAlignTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.AlignVisionCycleTime]);
                lbCleanerTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.CleanerCycleTime]);

                lbLDPKRTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.LDPkrCycleTime]);
                lbULDPKRTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.ULDPkrCycleTime]);
                lbLDStackerTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.LDStackerCycleTime]);
                lbULDStackerTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.ULDStackerCycleTime]);

                lbSlitCutMeasureOneBarCycleTime.Text = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.MeasureCycleTime]);
                lbSlitCutMeasureOneCycleTime.Text = (Math.Round(CDbl.Is[CDbl.SlitCutMeasureOneCycleTime], 4)).ToString();

                lbInOutBar.Text = CInt.Is[CInt.InCnt].ToString() + "/" + CInt.Is[CInt.OutCnt].ToString();

                lblLDStacker_Top.BackColor = CDI.Is[CDI.LDStecker_Top] == true ? Color.Lime : Color.OliveDrab;
                lblLDStacker_Btm.BackColor = CDI.Is[CDI.LDStecker_BTM] == true ? Color.Lime : Color.OliveDrab;
                lblLDStackerNoProduct.BackColor = CBit.Is[CBit.LDStackerNoProduct] == true ? Color.Red : Color.DarkRed;

                lblULDStacker_Top.BackColor = CDI.Is[CDI.ULDStecker_TOP] == true ? Color.Lime : Color.OliveDrab;
                lblULDStacker_Btm.BackColor = CDI.Is[CDI.ULDStecker_BTM] == true ? Color.Lime : Color.OliveDrab;

                lblAxisPos_X1.Text = CM.STS[CM.TableX1].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_T1.Text = CM.STS[CM.TableT1].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_X2.Text = CM.STS[CM.TableX2].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_T2.Text = CM.STS[CM.TableT2].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_Y1.Text = CM.STS[CM.SpindleY1].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_Z1.Text = CM.STS[CM.SpindleZ1].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_Y2.Text = CM.STS[CM.SpindleY2].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_Z2.Text = CM.STS[CM.SpindleZ2].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_MY.Text = CM.STS[CM.AlignY].CurrentPosition.ToString("N3") + " mm";
                lblAxisPos_MZ.Text = CM.STS[CM.AlignZ].CurrentPosition.ToString("N3") + " mm";

                lblAxisSpeed_X1.Text = CM.STS[CM.TableX1].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_T1.Text = CM.STS[CM.TableT1].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_X2.Text = CM.STS[CM.TableX2].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_T2.Text = CM.STS[CM.TableT2].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_Y1.Text = CM.STS[CM.SpindleY1].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_Z1.Text = CM.STS[CM.SpindleZ1].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_Y2.Text = CM.STS[CM.SpindleY2].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_Z2.Text = CM.STS[CM.SpindleZ2].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_MY.Text = CM.STS[CM.AlignY].CurrentSpeed.ToString("N3") + " mm/sec";
                lblAxisSpeed_MZ.Text = CM.STS[CM.AlignZ].CurrentSpeed.ToString("N3") + " mm/sec";

                btnLOADING_STOP.BackColor = CBit.Is[CBit.LoadingStop] == true ? Color.Red : Color.Black;
                btnLOADING_STOP.ForeColor = CBit.Is[CBit.LoadingStop] == true ? Color.Yellow : Color.White;

                BTN_DOOR_OC.BackColor = (CDI.Is[CDI.FRAME_DOOR_CLOSE_1] && CDI.Is[CDI.FRAME_DOOR_CLOSE_2] && CDI.Is[CDI.FRAME_DOOR_CLOSE_3] && CDI.Is[CDI.FRAME_DOOR_CLOSE_4] && CDI.Is[CDI.FRAME_DOOR_CLOSE_5] && CDI.Is[CDI.FRAME_DOOR_CLOSE_6] && CDI.Is[CDI.FRAME_DOOR_CLOSE_7] && CDO.Is[CDO.FRAME_DOOR_LOCK]) ? Color.Lime : Color.Black;

                lal_MapCnumber.Visible = CBit.Is[CBit.MappingCam] ? true : false;
                lal_MapCnumber.Text = CStr.Is[CStr.AlignNumber];

                lal_Sp1number.Text = CStr.Is[CStr.InfoCutSp1];
                lal_Sp2number.Text = CStr.Is[CStr.InfoCutSp2];

                lCMD_SPD.Visible = false;
                lCMD_SPD.Text = Iverter.m_ushCmdSpeed[(int)eSpindle.Sp1] + "/" + Iverter.m_ushCmdSpeed[(int)eSpindle.Sp2];
                lblYoffset.Text = "Y Offset = " + CDbl.Is[CDbl.MarkTopLength].ToString("0.000") + " / " + CDbl.Is[CDbl.MarkBtmLength].ToString("0.000");

                btnST1JobReset.Enabled = CBit.Is[CBit.St1Dicing] || CBit.Is[CBit.Stage1MappingRun] ? true : false;
                btnST1JobReset.ForeColor = CBit.Is[CBit.St1JobReset] == true ? Color.Red : Color.Yellow;
                btnST2JobReset.Enabled = CBit.Is[CBit.St2Dicing] || CBit.Is[CBit.Stage2MappingRun] ? true : false;
                btnST2JobReset.ForeColor = CBit.Is[CBit.St2JobReset] == true ? Color.Red : Color.Yellow;

                BTN_DryRun.Visible = DATA_.eLoginLevel > eLogLevel.ADMIN ? true : false;
                BTN_DryRun.BackColor = DATA_.bDRYRUN ? Color.Red : Color.Black;

                BTN_DoorLock.Visible = DATA_.eLoginLevel > eLogLevel.ADMIN ? true : false;
                BTN_DoorLock.BackColor = DATA_.mDOOR_SKIP ? Color.Red : Color.Black;
                if (DATA_.mDOOR_SKIP) BTN_DoorLock.Text = DATA_.MCLanguage == (int)eLanguage.Korea ? "도어 스킵" : "DOOR SKIP";
                else BTN_DoorLock.Text = DATA_.MCLanguage == (int)eLanguage.Korea ? "도어 락" : "DOOR LOCK";

                if (CBit.Check(CBit.SampleInspectionView))
                {
                    TOWER.Send_SampleInspection("SAMPLE INSPECTION");
                    UTIL_.SetFrame(lVewSampleInspection, true, 0, 444, 1281, 100); // 1278, 127
                } //sample inspection view

                BTN_FRONT_DOOR_OC.Visible = lVewSampleInspection.Visible;
                BTN_FRONT_DOOR_OC.BackColor = CDO.Is[CDO.FRAM_FRONT_DOOR_LOCK] ? Color.Lime : Color.Black;

                lbVER.Text = DEF.MCVersion + "_" + DEF.MCMemo;
                lbDRESSING_MODE.Visible = DATA_.bDressingMode;

                lbRS232_SP1.BackColor = CBit.Is[CBit.Sp1Rs232] ? Color.Lime : Color.OliveDrab;
                lbRS232_SP2.BackColor = CBit.Is[CBit.Sp2Rs232] ? Color.Lime : Color.OliveDrab;
                lbSend_SP1.BackColor = CBit.Is[CBit.Sp1Send] ? Color.Lime : Color.OliveDrab;
                lbSend_SP2.BackColor = CBit.Is[CBit.Sp2Send] ? Color.Lime : Color.OliveDrab;

                lSp1SendCnt.Text = CInt.Is[CInt.Sp1Send].ToString("00");
                lSp2SendCnt.Text = CInt.Is[CInt.Sp2Send].ToString("00");

                //LD STACKER 0,0 / LD PICKER 1,0 / STAGE 1 2,0 / STAGE 2 3,0 / SPINNER 0,1 / ULD PICKER 1,1 / ULD STACKER 2,1"
                dgvInfo[0, 0].Style.BackColor = CBit.Is[CBit.LDStackerMask] ? Color.Lime : Color.White;
                dgvInfo[1, 0].Style.BackColor = CBit.Is[CBit.LDPkrMask] ? Color.Lime : Color.White;
                dgvInfo[2, 0].Style.BackColor = CBit.Is[CBit.St1DicingRunning] ? Color.Lime : Color.White;
                dgvInfo[3, 0].Style.BackColor = CBit.Is[CBit.St2DicingRunning] ? Color.Lime : Color.White;
                dgvInfo[0, 1].Style.BackColor = CBit.Is[CBit.CleanWork] ? Color.Lime : Color.White;
                dgvInfo[1, 1].Style.BackColor = CBit.Is[CBit.ULDPkrMask] ? Color.Lime : Color.White;
                dgvInfo[2, 1].Style.BackColor = CBit.Is[CBit.ULDStackerEmpty] ? Color.Lime : Color.White;
                dgvInfo[0, 0].Value = "● LD STACKER " + LOT.Info[T.LDStacker].Index.ToString();
                dgvInfo[1, 0].Value = "● LD PICKER " + LOT.Info[T.LDPicker].Index.ToString();
                dgvInfo[2, 0].Value = "● STAGE 1 " + LOT.Info[T.Stage1].Index.ToString();
                dgvInfo[3, 0].Value = "● STAGE 2 " + LOT.Info[T.Stage2].Index.ToString();
                dgvInfo[0, 1].Value = "● SPINNER " + LOT.Info[T.Cleaner].Index.ToString();
                dgvInfo[1, 1].Value = "● ULD PICKER " + LOT.Info[T.ULDPicker].Index.ToString();
                dgvInfo[2, 1].Value = "● ULD STACKER " + LOT.Info[T.ULDStacker].Index.ToString();


                lbPreAlignResult.Visible = CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use ? true : false;
                if (CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use)
                {
                    lbPreAlignResult.Text = "[PRE-ALIGN] X: " + DEF.PreAlignResult.x.ToString("F3") + " / Y: " + DEF.PreAlignResult.y.ToString("F3") + " / T: " + DEF.PreAlignResult.t.ToString("F3");
                }

                if (CBit.Check(CBit.StageVacValueReView)) Get_StageVac();

                CHK_HIRLINE_ST1_SP1.BackColor = CBit.Is[CBit.ChkSt1_Sp1CamHirLine] ? Color.Lime : Color.DarkGreen;
                CHK_HIRLINE_ST1_SP2.BackColor = CBit.Is[CBit.ChkSt1_Sp2CamHirLine] ? Color.Lime : Color.DarkGreen;
                CHK_HIRLINE_ST2_SP1.BackColor = CBit.Is[CBit.ChkSt2_Sp1CamHirLine] ? Color.Lime : Color.DarkGreen;
                CHK_HIRLINE_ST2_SP2.BackColor = CBit.Is[CBit.ChkSt2_Sp2CamHirLine] ? Color.Lime : Color.DarkGreen;

                lDICING_ST1.BackColor = CBit.Is[CBit.St1DicingStart] ? Color.Lime : Color.DarkGreen;
                lDICING_ST2.BackColor = CBit.Is[CBit.St2DicingStart] ? Color.Lime : Color.DarkGreen;
                lSTOP_REC.BackColor = CBit.Is[CBit.PushStopRec] ? Color.Red : Color.DarkGray;

                lbWaitSampleInspectionDoorOpen.Visible = CBit.Is[CBit.WaitSampleInspectionDoorOpen] ? true : false;
                lbWaitSampleInspectionDoorOpen.ForeColor = CBit.Is[CBit.WaitSampleInspectionDoorOpen] ? Color.White : Color.Orange;
                lLOGIN_MODE_CHECK.Text = DATA_.eLoginLevel.ToString() + " = " + CInt.Is[CInt.AutoRunOPModeCheckTime].ToString() + "/" + CMC.Is[CMC.AutoRunningLoginModeCheckTime].ToString();
                lOptionMappingAlign.BackColor = CBit.Is[CBit.OptionPatternMatchNotRepeat] ? Color.Lime : Color.White;
                lOpenCycle.Visible = CBit.Is[CBit.OneCycleRun];

                lDisAutoComplate.BackColor = CBit.Is[CBit.DisAutoComplate] ? Color.Lime : Color.White;
                lDisWarnning.BackColor = CBit.Is[CBit.DisWarnning] ? Color.Lime : Color.White;
                lDisBladeLife.BackColor = CBit.Is[CBit.DisBladeLife] ? Color.Lime : Color.White;
                lDisSampleInspection.BackColor = CBit.Is[CBit.DisSampleInspection] ? Color.Lime : Color.White;

                LBL_LAMP.BackColor = CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] ? Color.Red : Color.DarkRed;

                //double tdeg = DATA_.cMATH.CalculateAngle(0, 90, 0, 0, 90, 0); //btm, top, lasttop
                lb3PointAngle.Text = "3 POINT ANGLE : " + CDbl.Is[CDbl.Angle3Point].ToString("N3");
                lbTopBtmAngle.Text = "TOP/BTM LINE ANGLE : " + CDbl.Is[CDbl.Top2PointAngle].ToString("N3") + "/" + CDbl.Is[CDbl.Btm2PointAngle].ToString("N3");
                lbTopBtmAngle_1.Text = "TOP/BTM ANGLE : " + CDbl.Is[CDbl.TopBtmAngle].ToString("N3");

                lYIndexOffset.BackColor = CMC.Is[CMC.UseYIndexOffset] == (int)eUSE.Use ? Color.Lime : Color.Red;
                lThIndexOffset.BackColor = CMC.Is[CMC.UseThIndexOffset] == (int)eUSE.Use ? Color.Lime : Color.Red;
                lRecheckMappingAlign.BackColor = CBit.Is[CBit.MappingReCheckFlog] ? Color.Lime : Color.White;

                if (CMC.Is[CMC.UseMappingMarkCenterCheck] == (int)eUSE.Use)
                {
                    lStage1XYOffset.Visible = true;
                    lStage2XYOffset.Visible = true;
                    lStage1XYOffset.Text = "STAGE1 X/Y OFFSET : " + CDbl.Is[CDbl.Stage1_MarkOffsetX].ToString() + " / " + CDbl.Is[CDbl.Stage1_MarkOffsetY].ToString();
                    lStage2XYOffset.Text = "STAGE2 X/Y OFFSET : " + CDbl.Is[CDbl.Stage2_MarkOffsetX].ToString() + " / " + CDbl.Is[CDbl.Stage2_MarkOffsetY].ToString();
                }
                else
                {
                    lStage1XYOffset.Visible = false;
                    lStage2XYOffset.Visible = false;
                }
                Blink();
            }
            catch (Exception exp)
            {
                LogWR_.DebugPrint("FRMAuto->INVOKE_CHK " + exp.Message);
                timer.Enabled = true;
            }
        }

        void Blink() {
            for (int i = 0; i < LabelPause.Length; i++) {
                if (LabelPause[i].Visible) {
                    if (LabelPauseOff[i] > 3) {
                        if (LabelPauseOn[i] > 3) {
                            LabelPauseOn[i] = 0;
                            LabelPauseOff[i] = 0;
                        }
                        else {
                            LabelPauseOn[i]++;
                            LabelPause[i].ForeColor = Color.Red;
                        }
                    }
                    else {
                        LabelPause[i].ForeColor = Color.Yellow;
                        LabelPauseOff[i]++;
                    }
                }
                else LabelPause[i].ForeColor = Color.Yellow;
            }

            if ((CBit.Is[CBit.St1DicingRunning] || CBit.Is[CBit.St2DicingRunning]) && DATA_.eMCStatus == eMachineStatus.AUTO) {
                DicingRunStateBlinkCnt++;
                if (DicingRunStateBlinkCnt >= 3) {
                    DicingRunStateBlinkCnt = 0; 
                    Color nextColor = (lbFirstSpindleIndex.BackColor == Color.Silver) ? Color.Lime : Color.Silver;
                    lbFirstSpindleIndex.BackColor   = nextColor;
                    lbSecondSpindleIndex.BackColor  = nextColor;
                }
            }
            else {
                DicingRunStateBlinkCnt = 0;
                if (lbFirstSpindleIndex.BackColor != Color.Silver || lbSecondSpindleIndex.BackColor != Color.Silver) { 
                    lbFirstSpindleIndex.BackColor = Color.Silver;
                    lbSecondSpindleIndex.BackColor = Color.Silver;
                }
            }

            if (CBit.Is[CBit.ToStop]) {
                ToStopBlinkCnt++;
                if (ToStopBlinkCnt >= 3) {
                    ToStopBlinkCnt = 0;
                    swStop.BackColor = (swStop.BackColor == Color.Black) ? Color.Red : Color.Black;
                }
            }
            else {
                ToStopBlinkCnt = 0;
                swStop.BackColor = Color.Black;
            }
        }
        void DRAW_STAGE(PictureBox pb, int nSTAGE) {
            if (pb == null) return;
            try {
                using (Graphics G = Graphics.FromImage(STAGE[nSTAGE])) {
                    // 안티앨리어싱 비활성화 (다이싱 라인은 픽셀 단위로 선명해야 하므로 속도와 정확도 면에서 유리)
                    G.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None; //추가
                    G.Clear(Color.DimGray); //배경.
                    if (!CBit.Is[CBit.DicingStart[nSTAGE]]){
                        //pb.Image = STAGE[nSTAGE];
                        pb.Invalidate(); // 강제 갱신 대신 Invalidate 권장
                        return;
                    } // Dicing 시작 전이면 단순 배경만 그리고 바로 표시.

                    // 기본 픽셀.
                    int margin = 3;
                    int areaW = pb.Width - (margin * 2);
                    int areaH = pb.Height - (margin * 2);
                    if (areaW < 1 || areaH < 1) return;

                    // PI/CH 인덱스 미리 뽑기
                    int pi = CInt.Is[CInt.CurPi[nSTAGE]];
                    int ch = CInt.Is[CInt.CurCh[nSTAGE]];
                    var cutInfo = DICING_.Result.Cut[nSTAGE, pi, ch];
                    int totalLine = DICING_.Saw[ch].Total + DICING_.Saw[ch].AddFirst + DICING_.Saw[ch].AddLast; // 총 라인 수
                    if (totalLine <= 0) return;
                    
                    int lineHeight = areaH / totalLine;         // 각 라인의 높이
                    int usedHeight = lineHeight * totalLine;    // 실제 사용되는 전체 높이 
                    // 중앙 정렬
                    int offsetY = margin + (areaH - usedHeight) / 2;
                    int offsetX = margin;

                    bool isCutting = CBit.Is[CBit.Dicing[nSTAGE]];
                    int cutMode = DICING_.DualCutMode[nSTAGE, DICING_.curCh];

                    // SP1/SP2 구간
                    int sp1Start = cutInfo.SP1Start;
                    int sp1End = cutInfo.SP1End - 1;

                    int sp2Start = cutInfo.SP2Start;
                    int sp2End = cutInfo.SP2End - 1;

                    for (int line = 0; line < totalLine; line++) {
                        Pen pen = Pens.White; //기본값.
                        int drawY = offsetY + (line * lineHeight);
                        if (isCutting) {
                            switch (cutMode) {
                                case (int)eCuttingMode.Z1:
                                    pen = DICING_.Result.Sp1[nSTAGE, pi, ch, line].cut ? Pens.White : Pens.Lime;
                                    break;

                                case (int)eCuttingMode.Z2:
                                    pen = DICING_.Result.Sp2[nSTAGE, pi, ch, line].cut ? Pens.White : Pens.Green;
                                    break;

                                default: // Dual
                                    if (line >= sp1Start && line <= sp1End) {
                                        bool cut = DICING_.Result.Sp1[nSTAGE, pi, ch, line].cut;
                                        pen = cut ? Pens.White : Pens.Lime;
                                    }
                                    else if (line >= sp2Start && line <= sp2End) {
                                        int sp2Index = line - sp2Start;
                                        bool cut = DICING_.Result.Sp2[nSTAGE, pi, ch, sp2Index].cut;
                                        pen = cut ? Pens.White : Pens.Green;
                                    }
                                    break;
                            }
                        }
                        G.DrawLine(pen, offsetX, drawY, offsetX + areaW, drawY);
                    }
                }
                pb.Image = STAGE[nSTAGE];
            }
            catch (Exception e) {
                LogWR_.DebugPrint("DRAW STAGE FAIL" + ETC.NewLine + e.Message);
            }
        }

        #region "OP SW"
        private void swStart_MouseDown(object sender, MouseEventArgs e)
        {
            if (((CMES.m_nControlState == 2) || (CMES.m_nControlState == 3)) && !CBit.Is[CBit.EESTrackin] && !DATA_.bDRYRUN)
            { //EES 모드시 트렉인이 안되면 자동 동작 불가 
                MessageBox.Show("Check Trackin !");
                return;
            }
            CBit.Is[CBit.ToStop] = false;
            CDI.Is[CDI.VtStart] = true;
            CInt.Is[CInt.OffNumber] = CDI.VtStart;
            tmrOffStopBit.Enabled = true;
        }
        private void swStart_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtStart] = false; }

        private void swStop_MouseDown(object sender, MouseEventArgs e)
        {
            CDI.Is[CDI.VtStop] = true;
            CInt.Is[CInt.OffNumber] = CDI.VtStop;

            if (lVewSampleInspection.Visible)
            {
                CBit.Is[CBit.DisSampleInspection] = false;
                lVewSampleInspection.Visible = false;
            }
            CBit.Check(CBit.DisAutoComplate);
            CBit.Check(CBit.DisBladeLife);
            if (DATA_.eMCStatus == eMachineStatus.WAITRUN || DATA_.eMCStatus == eMachineStatus.USERSTOP || DATA_.eMCStatus == eMachineStatus.ERRSTOP || DATA_.eMCStatus == eMachineStatus.READYSTOP) TOWER.Send_IDLE();
            //LogWR_.DEBUG_PRINT("STOP CLICK");
            if (DATA_.eMCStatus == eMachineStatus.WAITRUN || DATA_.eMCStatus == eMachineStatus.USERSTOP || DATA_.eMCStatus == eMachineStatus.READYSTOP)
            {
                if (CMES.bConnected) CBit.Is[CBit.GemStopView] = true; //F.GEMStop.INI();
            }
            if (CBit.Is[CBit.DisLoadingStop]) CBit.Is[CBit.DisLoadingStop] = false;
            if (CBit.Is[CBit.DisLoaderStackerSupply]) CBit.Is[CBit.DisLoaderStackerSupply] = false;
            tmrOffStopBit.Enabled = true;
        }
        private void swStop_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtStop] = false; }

        public void QueryInitialize()
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "장비 초기화 하시겠습니까?" : "(EXCUTE INITIALIZE ?)";
            if (!UTIL_.PrintMassage(sLmsg, false, false)) return;

            CDI.Is[CDI.VtInitial] = true;
            CInt.Is[CInt.OffNumber] = CDI.VtInitial;
            tmrOffStopBit.Enabled = true;

            SUBFRM_.gIni.Show();
            SUBFRM_.gIni.SetBounds(1, 1, SUBFRM_.gIni.Width, SUBFRM_.gIni.Height);
        }
        private void swInitial_MouseDown(object sender, MouseEventArgs e)
        {
            if (CStr.Is[CStr.FromErrNameText] != "NONE")
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "ERROR를 먼저 CLEAR 하세요." : "Clear the error";
                MessageBox.Show(sLmsg);
                return;
            }
            if (CStr.Is[CStr.ACS_INTERLOCK] == "1")
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "ACS 인터락 상태 입니다." + ETC.NewLine + "ACS 제어 신호 상태 확인 바랍니다." : "ACS SYSTEM INTERLOCK STATE." + ETC.NewLine + "PLEASE CHECK THE STATUS OF THE ACS CONTROL SIGNAL.";
                UTIL_.PrintMassage(sLmsg, false, true);
                return;
            }
            if (!CDI.Is[CDI.MAIN_POWER] && !DATA_.bBD)
            {
                CE.On(CE.eHandlerPower);
                return;
            }
            QueryInitialize();
        }
        private void swInitial_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtInitial] = false; }
        #endregion "OP SW"

        private void tmrOffStopBit_Tick(object sender, EventArgs e)
        {
            tmrOffStopBit.Enabled = false;
            CDI.Is[CInt.Is[CInt.OffNumber]] = false;
        }

        private void FUNCTION_SW_CLICK(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            if (ctlSender.Name == "BLight") CBASIC.MachineLamp(!CDO.Is[CDO.MACHINE_TOP_LAMP]);
        }

        private void btnLOADING_STOP_Click(object sender, EventArgs e)
        {
            CBit.Is[CBit.LoadingStop] = !CBit.Is[CBit.LoadingStop];
            if (CBit.Is[CBit.LoadingStop])
            {
                btnLOADING_STOP.BackColor = Color.Red;
                btnLOADING_STOP.ForeColor = Color.Yellow;
            }
            else
            {
                btnLOADING_STOP.BackColor = Color.Black;
                btnLOADING_STOP.ForeColor = Color.White;
                if (CBit.Is[CBit.DisLoadingStop]) {
                    UTIL_.DELAY(100);
                    CBit.Is[CBit.DisLoadingStop] = false;
                    CBASIC.ChkWarnningReset();
                }
            }
        }

        private void btnStacker_Supply_Click(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            if (ctlSender.Name == "btnLDStacker")
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "로딩 스태커 쉬트 공급 하십시오 !" : "Please supply the loading stacker sheet!";
                if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
                CBit.Is[CBit.LDStackerSupply] = false;
                ctlSender.BackColor = Color.White;
                LogWR_.SaveLogOperate("LOAD-STACKER SHEET SUPPLIED COMPLETE !", "SET");
            }
            else if (ctlSender.Name == "btnULDStacker")
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "언로딩 스태커 쉬트 배출 하십시오 !" : "Unload the sticker sheet!";
                if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
                CBit.Is[CBit.ULDStackerSupply] = false;
                ctlSender.BackColor = Color.White;
                LogWR_.SaveLogOperate("UNLOADER-STACKER SHEET DISCHARGE COMPLETE !", "SET");
            }
        }

        void COLOR_BUTTON()
        {
            if (CBit.Is[CBit.LDStackerSupply])
            {
                btnLDStacker.BackColor = btnLDStacker.BackColor != Color.Red ? Color.Red : Color.White;
            }
            else
            {
                if (btnLDStacker.BackColor != Color.White) btnLDStacker.BackColor = Color.White;
            }

            if (CBit.Is[CBit.ULDStackerSupply])
            {
                btnULDStacker.BackColor = btnULDStacker.BackColor != Color.Red ? Color.Red : Color.White;
            }
            else
            {
                if (btnULDStacker.BackColor != Color.White) btnULDStacker.BackColor = Color.White;
            }
        }

        private void BTN_DoorLock_Click(object sender, EventArgs e)
        {
            if (DATA_.eLoginLevel < eLogLevel.ENG || DATA_.eMCStatus == eMachineStatus.AUTO) return;
            if (!DATA_.mDOOR_SKIP)
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "도어 스킵 기능 활성화 하시겠습니까 ?" : "Do you want to disable DOOR INTERLOCK?";
                if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
            }
            DATA_.mDOOR_SKIP = !DATA_.mDOOR_SKIP;
        }

        private void BTN_DryRun_Click(object sender, EventArgs e)
        {
            if (DATA_.eLoginLevel < eLogLevel.ENG) return;
            if (!DATA_.bDRYRUN)
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "드라이-런 실행 하시겠습니까 ?" : "Do you want to run DRY-RUN?";
                if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
            }
            DATA_.bDRYRUN = !DATA_.bDRYRUN;
        }

        private void BTN_SAFETY_Click(object sender, EventArgs e)
        {
            if ((DATA_.eMCStatus == eMachineStatus.AUTO) || DATA_.eMCStatus == eMachineStatus.INITIAL) return;
            Iverter.Spindle((int)eSpindle.Sp1, stSP.Stop); //안전모드라 스핀들 멈춤
            Iverter.Spindle((int)eSpindle.Sp2, stSP.Stop);
            CBASIC.MachineLamp(true);
            SUBFRM_.gPM.RD_PM();
        }

        private void btnResultClear_Click(object sender, EventArgs e)
        {
            if ((DATA_.eMCStatus == eMachineStatus.AUTO) || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            //listPatternResult.Items.RemoveAt(0);
            //listPatternResult.Clear();
            listPatternResult.Items.Clear();
        }

        private void BTN_MSDC_TEST_Click(object sender, EventArgs e)
        {
            if ((DATA_.eMCStatus == eMachineStatus.AUTO) || DATA_.eMCStatus == eMachineStatus.INITIAL) return;

            bool bRESULT = false;
            CStr.Is[CStr.MSDC_ID] = UTIL_.InputMessage("SYSTEM BASED MSDC", "LOG IN I.D", "", false, ref bRESULT);
            if (!bRESULT || CStr.Is[CStr.MSDC_ID] == "")
            {
                MessageBox.Show("INPUT MSDC ID !");
                return;
            }
            F.MSDN.SetAction();
        }

        private void lblFRONT_DOOR_OC_Click(object sender, EventArgs e)
        {
            if (!CBit.Is[CBit.DisSampleInspection]) return;
            if (!CDO.Is[CDO.FRAME_DOOR_LOCK] || !CDO.Is[CDO.FRAM_FRONT_DOOR_LOCK]) {
                if (!CBASIC.ChkFrameDoor()) {
                    CW.Title = DATA_.MCLanguage == (int)eLanguage.Korea ? "프레임 도어 열려 있습니다 !" : "FRAME DOOR IS OPEN ";
                    CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                    return;
                }
                CDO.SetDoorLock();
            }
            else {
                if (!UTIL_.ChkSafetyModeState()) return;

                if (CBit.Is[CBit.DisSampleInspection]){
                    CBit.Is[CBit.WaitSampleInspectionDoorOpen] = true;
                }
                if (CDO.OldVersion) CDO.Is[CDO.FRAME_DOOR_LOCK] = false; //구형설비면 전면도어락 따로 빠져 있지않음!
                else CDO.Is[CDO.FRAM_FRONT_DOOR_LOCK] = false;
            }
        }

        private void lbAlarmCount_DoubleClick(object sender, EventArgs e)
        {
            if (eLogLevel.ADMIN != DATA_.eLoginLevel) return;
            CInt.Is[CInt.ErrorCount] = 0;
        }

        private void lblDOOR_OC_Click(object sender, EventArgs e)
        {
            if ((DATA_.eMCStatus == eMachineStatus.AUTO) || DATA_.eMCStatus == eMachineStatus.INITIAL) return;
            if (!CDO.Is[CDO.FRAME_DOOR_LOCK] || !CDO.Is[CDO.FRAM_FRONT_DOOR_LOCK])
            {
                if (!CBASIC.ChkFrameDoor())
                {
                    CW.Title = DATA_.MCLanguage == (int)eLanguage.Korea ? "프레임 도어 열려 있습니다 !" : "FRAME DOOR IS OPEN ";
                    CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                    return;
                }
                CDO.SetDoorLock();
            }
            else
            {
                if (CBit.Is[CBit.DisSampleInspection])
                {
                    CBit.Is[CBit.WaitSampleInspectionDoorOpen] = true;
                }
                CDO.ResetDoorLock();
            }
        }

        private void btn_JobReset(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            if (ctlSender.Name == "btnST1JobReset") {
                if (!CBit.Is[CBit.St1JobReset]) {
                    string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "작업테이블1번 다이싱 작업을 취소 하시겠습니까?" : "Are you sure you want to cancel dicing1 job ?";
                    if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
                    CBit.Is[CBit.St1DirectSpindleUp] = false;
                }
                CBit.Is[CBit.St1JobReset] = !CBit.Is[CBit.St1JobReset];
                if (CBit.Is[CBit.St1JobReset]) CBit.Is[CBit.JobResetWriteSkip] = true;
            }
            else if (ctlSender.Name == "btnST2JobReset") {
                if (!CBit.Is[CBit.St2JobReset]) {
                    string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "작업테이블2번 다이싱 작업을 취소 하시겠습니까?" : "Are you sure you want to cancel dicing2 job ?";
                    if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
                    CBit.Is[CBit.St2DirectSpindleUp] = false;
                }
                CBit.Is[CBit.St2JobReset] = !CBit.Is[CBit.St2JobReset];
                if (CBit.Is[CBit.St2JobReset]) CBit.Is[CBit.JobResetWriteSkip] = true;
            }
        }

        private void btn_RemoteControlUse_Click(object sender, EventArgs e)
        {
            string sLmsg;

            if (btn_RemoteControlUse.BackColor == Color.Black)
            {
                btn_RemoteControlUse.BackColor = Color.Red;
                MMI.iRemoteControlUse = 0;
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "원격제어 제한" : "  Remote Control Unuse";
            }
            else
            {
                btn_RemoteControlUse.BackColor = Color.Black;
                MMI.iRemoteControlUse = 1;
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "원격제어 허용" : "  Remote Control Use";
            }
            AddProcessMessage(T.Op, sLmsg);

            try
            {
                MMI.handle = MMI.FindWindow("RemoteMV Client NEON", null);
                if (MMI.handle == IntPtr.Zero) return;
                MMI.PostMessage(MMI.handle, MMI.WM_USER_NEONTECH, 0x12348, MMI.iRemoteControlUse);
                MMI.handle = IntPtr.Zero;
                MMI.CloseHandle(MMI.handle);
            }
            catch (Exception ex)
            {
                if (MMI.handle != IntPtr.Zero)
                {
                    MMI.handle = IntPtr.Zero;
                    MMI.CloseHandle(MMI.handle);
                }
                LogWR_.DebugPrint("btn_RemoteControlUse_Click ->" + ex.ToString());
            }
            MMI.WriteRemoteControlData();
        }

        private void SetPara_StageVac(object sender, EventArgs e)
        {
            lbl = (Label)sender;
            bool bRTN = false;
            string msg = "STAGE1 VACUUM VALUE";
            int nStage = (int)eTable.Stage1;
            if (lbl.Name == "lbStage2Vac") {
                msg = "STAGE2 VACUUM VALUE";
                nStage = (int)eTable.Stage2;
            }
            if (UTIL_.InputMessage("KING", msg + " one-time change", "", true, ref bRTN) != "123") return;

            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, false);
            lbl.BackColor = Color.White;

            double dChageValue = double.Parse(lbl.Text);
            if (CAI.Set[lbl.TabIndex] != dChageValue) {
                CBit.Is[CBit.OneTimeChangeVacValue[nStage]] = true;
                CDbl.Is[CDbl.OneTimeChageVac[nStage]] = CAI.Set[lbl.TabIndex];
                CAI.Set[lbl.TabIndex] = dChageValue;
            }
            Get_StageVac();
        }

        private void tclSTATE_VIEW_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tclSTATE_VIEW.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal);
                bshFore = Brushes.Blue;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White);
                bshFore = new SolidBrush(Color.Black);
            }
            string tabName = this.tclSTATE_VIEW.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }

        private void BTN_TEST_Click(object sender, EventArgs e)
        {
            //"현재 위치를 매칭 마크 중심 위치로 입력 하시겠습니까 ?" + ETC.NewLine + "YES : 마크 중심 위치 입력 / NO : 알람 배출"
            //LogWR_.SaveLogWarning("DOOR CHECK FAIL", "");

            //MSDC TEST
            //DATA_.MSDC_DAILY_TEST = true;
            //MSDC_WEEKLY_TEST = false;
            //MSDC_MONTHLY_TEST = false;

            //string msg = "";
            //if (!DEF.GetBladeUseCycle(ref msg)){
            //    DATA_.ConfirmUser[W.BladeUseCycleCheckFail].msg = "Recipe and blade use cycle parameter do not match !" + ETC.NewLine + msg;
            //    DATA_.ConfirmUser[W.BladeUseCycleCheckFail].useable = true;
            //
            //}

            ////log
            //LogWR_.SaveMarsLog(T.LDPicker, eLogTYPE.TRN, "TEST MOVING", "START");
            //LogWR_.SaveMarsLog(T.LDPicker, eLogTYPE.TRN, "TEST MOVING", "END");

            ////detail log
            //LogWR_.SaveLogDetailContact(eDetail.BladeNonContact, eSpindle.Sp1, "3.11", "3.01");
            //LogWR_.SaveDetailLogContactTime(eDetail.BladeNonContact, eSpindle.Sp1, "8.99");
            //LogWR_.SaveLogDetailContact(eDetail.BladeNonContact, eSpindle.Sp2, "1.22", "2.11");
            //LogWR_.SaveDetailLogContactTime(eDetail.BladeNonContact, eSpindle.Sp2, "10");
            //LogWR_.SaveLogDetailStageVac(eDetail.Stage1, "Load", "48.0");
            //
            //LogWR_.SaveLogDetailStageVac(eDetail.Stage1, "Unload", "4.0");
            //LogWR_.SaveLogDetailOneCycleTime(eDetail.Machine, "3:59.36");
            //
            //LogWR_.SaveLogDetailKerf(eDetail.Machine, eCAM.Mapping, "0.28", "OK");
            //LogWR_.SaveLogDetailKerf(eDetail.Machine, eCAM.Mapping, "0.34", "NG");

            ////CENTER OFFSET LOG SAVE
            //string clog = "TEST_LOT_4,KJH,0.059,0.0540,-0.0170,-0.0090,-0.0045,0.095,0.0860,0.0370,-0.0445,-0.0222\r\nTEST_LOT_4,KJH,0.003,0.0100,0.0080,0.0020,0.0010,0.018,0.0290,-0.0060,-0.0245,-0.0122\r\nTEST_LOT_4,KJH,0.054,0.0500,-0.0240,-0.0130,-0.0065,0.088,0.0800,0.0375,-0.0425,-0.0213\r\nTEST_LOT_4,KJH,-0.002,0.0080,0.0100,0.0030,0.0015,0.015,0.0260,-0.0080,-0.0245,-0.0122\r\nTEST_LOT_4,KJH,0.054,0.0480,-0.0200,-0.0070,-0.0035,0.089,0.0800,0.0360,-0.0485,-0.0242\r\n";
            //LogWR_.SaveCenterOffset(CMES.svvalue.lotid, clog);

            ////gem alarm test 
            //F.SecsGem.SetProcessState((int)EquipmentState.Idle);
            //UTIL_.DELAY(1000);
            //F.SecsGem.SetProcessState((int)EquipmentState.Down);
            //UTIL_.DELAY(1000);
            //F.SecsGem.Err_On("0");
            //UTIL_.DELAY(1000);
            //F.SecsGem.Err_Reset();

            ////acs ini 파일 생성.
            //LogWR_.WRITE_EES_ACS(true);
            //LogWR_.WRITE_EES_PARAMTER(true);
            //LogWR_.WriteAcsPara();

            //TEST
            //CW.ConfirmUser[CW.ReCheckLoadingBar].useable = true;

            //ERROR TEST 
            //CE.On(CE.ePreRunPgm);

            //WARNING TEST 
            //CW.View(-1, CW.ULDPkr_SheetVanish);

            //신축성 오토 저장 테스트
            //if (CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use && CMC.Is[CMC.IndexAutoSaveBackUpDataCount] > 0) {
            //    DEF.IniIndexBackUpData();
            //    CBit.Is[CBit.IndexAutoSaveMode] = true;
            //
            //    //Random rand = new Random();
            //    //for (int n = 0; n < CMC.Is[CMC.IndexAutoSaveBackUpDataCount]; n++)  {
            //    //    double value = -0.01 + rand.NextDouble() * (0.01 - (-0.01));
            //    //    DEF.IndexBackUpData[n] = Math.Round(value, 3);
            //    //}
            //    //DATA_.cMATH.IsGetSelectArrMaxMinValue(DEF.IndexBackUpData, (int)CMC.Is[CMC.IndexAutoSaveBackUpDataCount], ref DEF.IndexAutoSaveMax, ref DEF.IndexAutoSaveMin, ref DEF.IndexAutoSaveAve);
            //    //DEF.IndexMin = Math.Round(DEF.IndexAutoSaveAve - CMC.Is[CMC.IndexAutoSaveParaOffsetPitch], 3);
            //    //DEF.IndexMax = Math.Round(DEF.IndexAutoSaveAve + CMC.Is[CMC.IndexAutoSaveParaOffsetPitch], 3);
            //    //MessageBox.Show("Min Index : " + DEF.IndexMin.ToString() + " / Max Index : " + DEF.IndexMax.ToString());
            //}

            //크린 동작 자동 변경
            //if (CMC.Is[CMC.UseCleanInfoAutoChange] == (int)eUSE.Use) {
            //    for (int n = 0; n < CMC.CleanInfo.Length; n++) {
            //        FileWR_.WR_MCPara(CMC.CleanInfo[n], DATA_.StandardCleaningCnt[n]);
            //    }
            //}

            //LogWR_.SaveYOffsetDataLog("CH1 INDEX AVE : xx.xx [CH1 MIN : xx.xx MAX : xx.xx] / CH2 INDEX AVE : xx.xx [CH2 MIN : xx.xx MAX : xx.xx]", "");

            //LogWR_.StatePicker(ePk.LD, false);
            //LogWR_.StateWorkTableMapping(eTable.Stage1, false);
            //LogWR_.StateWorkTable(eTable.Stage1, false);
            //LogWR_.StateWorkTableMapping(eTable.Stage2, false);
            //LogWR_.StateWorkTable(eTable.Stage2, false);
            //LogWR_.StateWorkCh(eTable.Stage1, 0, false);
            //LogWR_.StatePicker(ePk.ULD, false);
            //LogWR_.StateClenaer(false);
            //
            //LogWR_.MonitoringBarInfo();
            //
            //LogWR_.NcsMeasureValue(eSpindle.Sp1, 30, 31, 30.5);
            //LogWR_.NcsMeasureValue(eSpindle.Sp2, 30, 31, 30.5);


            //LogWR_.MonitoringBarInfo();
            LogWR_.InfoDicingChanelPara();
        }
    }
}