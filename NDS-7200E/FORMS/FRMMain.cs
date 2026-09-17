using LIB_.DEFINE;
using LIB_.SubFROMLib;
using NDS_7200E.FORMS.COMMON;
using NDS_7200E.MODULE;
using NDS_7200E.SEQ;
using NDS_7200E.VISION;
using Object;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Windows.Forms;
//1284, 1027
namespace NDS_7200E.FORMS
{
    public partial class FRMMain : Form
    {
        Control ctlSender;
        int CHK_INVERTER_CNT;
        int CHK_TOWER_CNT;
        int iContactBlickTime = 0;
        int BeforTime = 0;
        int isRunManualOn = 0, isRunManualOff = 0;
        int isLeakOn = 0, isLeakOff = 0;
        bool bSp1Exposure = false, bSp2Exposure = false;
        bool bDoorScreenLock = false;
        int ChkSafetyModeSampleInspectionDoor = 0;
        bool bSafetyModeSampleInspectionDoor = false;
        readonly ToolStripStatusLabel[] ThStatus;
        bool bTowerSleep = false;
        int ACSReadingCnt = 2;
        bool PMFlag = false; // 로그 기록을 위해 추가됨. PMFlag
        private System.Diagnostics.Stopwatch tPmStamp;

        //시퀀스 상태 확인
        private bool _LDPkrMask;
        private bool _Stage1MappingRun;
        private bool _Stage2MappingRun;
        private bool _St1DicingStart;
        private bool _St2DicingStart;
        private bool _Ch1Sawing;
        private bool _Ch2Sawing;
        private bool _CleanWork;
        private bool _ULDPkrMask;

        //원격 연결 상태 확인 -> MAIN FORM TEXT = DICING
        private const int WM_USER_NEONTECH_DICING = 0x0400 + 999;
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            // Check if the message is our custom one
            if (m.Msg == WM_USER_NEONTECH_DICING)
            {
                if (m.LParam.ToInt32() == 1)
                {
                    //MessageBox.Show("11"); 
                    CBit.Is[CBit.RemoteControl] = true;
                    TOWER.Send_RemoteControl();
                } //원격 상태임
                else if (m.LParam.ToInt32() == 0)
                {
                    //MessageBox.Show("00");
                    CBit.Is[CBit.RemoteControl] = false;
                    TOWER.Send_RemoteControlOff();
                } //원격 끊어짐.
            }
        }

        public FRMMain()
        {
            InitializeComponent();

            ThStatus = new ToolStripStatusLabel[] { Th0, Th1, Th2, Th3, Th4, Th5, Th6, Th7 };
        }

        private void InitialForms()
        {
            F.Auto.MdiParent = this;
            F.Auto.Parent = pClientView;
            F.Auto.Dock = DockStyle.Fill;

            F.Device.MdiParent = this;
            F.Device.Parent = pClientView;
            F.Device.Dock = DockStyle.Fill;

            F.Manual.MdiParent = this;
            F.Manual.Parent = pClientView;
            F.Manual.Dock = DockStyle.Fill;

            F.MT.MdiParent = this;
            F.MT.Parent = pClientView;
            F.MT.Dock = DockStyle.Fill;

            F.Operator.MdiParent = this;
            F.Operator.Parent = pClientView;
            F.Operator.Dock = DockStyle.Fill;

            F.Setting.MdiParent = this;
            F.Setting.Parent = pClientView;
            F.Setting.Dock = DockStyle.Fill;

            SUBFRM_.gLogin.MdiParent = this;
            SUBFRM_.gLogin.Parent = pClientView;
            SUBFRM_.gLogin.Dock = DockStyle.Fill;

            SUBFRM_.gLOG.MdiParent = this;
            SUBFRM_.gLOG.Parent = pClientView;
            SUBFRM_.gLOG.Dock = DockStyle.Fill;

            SUBFRM_.gIO.MdiParent = this;
            SUBFRM_.gIO.Parent = pClientView;
            SUBFRM_.gIO.Dock = DockStyle.Fill;
        }
        public void HideForms()
        {
            F.Auto.timer.Enabled = false;
            F.Device.timer.Enabled = false;
            F.Manual.timer.Enabled = false;
            F.MT.timer.Enabled = false;
            F.Operator.tmrOperator.Enabled = false;
            F.Operator.tmrVision.Enabled = false;
            F.Setting.timer.Enabled = false;

            SUBFRM_.gIO.tmrIO.Enabled = false;
            SUBFRM_.gLogin.tmrLogin.Enabled = false;
            SUBFRM_.gLOG.bFRM_VIEW = false;

            F.Auto.Hide();
            F.Device.Hide();
            F.Manual.Hide();
            F.MT.Hide();
            F.Operator.Hide();
            F.Setting.Hide();

            SUBFRM_.gIO.Hide();
            SUBFRM_.gLogin.Hide();
            SUBFRM_.gLOG.Hide();
            SUBFRM_.gTENKEY.Hide();
        }
        public void ClearOPSwitch()
        {
            swLogIn.BackColor = Color.LightGray;
            swAuto.BackColor = Color.LightGray;
            swOPERATOR.BackColor = Color.LightGray;
            swDEVICE.BackColor = Color.LightGray;
            swManual.BackColor = Color.LightGray;
            swError.BackColor = Color.LightGray;
            swSet.BackColor = Color.LightGray;
            swMotionSet.BackColor = Color.LightGray;
            swLogOut.BackColor = Color.LightGray;
        }
        void FRM_(eMainLevel sw)
        {
            DATA_.eLevelMainSw = eMainLevel.Null;
            switch (sw)
            {
                case eMainLevel.AUTO:
                    swMAINOPPANEL_CLICK(swAuto, EventArgs.Empty);
                    break;
                case eMainLevel.LOGIN:

                    break;
            }
        }
        public void OPEN_LOGIN()
        {
            if (DATA_.eLoginLevel < eLogLevel.ADMIN)
            {
                if (CMC.Is[CMC.UseThicknessMEasure] == (int)eUSE.NotUse)
                {
                    FileWR_.WriteMCPara(CMC.UseThicknessMEasure, (int)eUSE.Use);
                }
            }
            FRM_(DATA_.eLevelMainSw);
        }
        public void GET_VISIONDATA() { CamProcess.RecipetoSetting_ChChange(0); }
        void Splash_Screen() { Application.Run(new Splash()); }
        void SetSplashStatus(int nPercent, string sMessage, int Delay = 10)
        {
            DATA_.SPLASH_PROGRESS = nPercent;
            DATA_.SPLASH_STATUS = sMessage;
            UTIL_.DELAY(Delay);
        }
        private void FRMMain_Load(object sender, EventArgs e)
        {
            //1284, 1027
            if (!FileWR_.ChkAllReadyRun(PATH_.EXE_NAME))
            {
                UTIL_.PrintMassage("Program is Multiple Running" + ETC.CrLf
                    + "Usig [ TaskManager ] → All " + PATH_.EXE_NAME + ".exe Close →ReExecute This Program", false, false);
                DATA_.eLoginLevel = eLogLevel.Null;
                Close();
                return;
            }
            Thread t = new Thread(new ThreadStart(Splash_Screen));
            t.Start();
            SetSplashStatus(0, "PROGRAM START");

            DATA_.InfoMappingLens = FileWR_.InfoMappingCamLens(); // mapping low cam 설비 유무 확인
            DATA_.InfoMappingCamLight = FileWR_.InfoMappingCamLight();
            DATA_.InfoSpindleCamCenterLight = FileWR_.InfoSpindleCamCenterLight();
            DATA_.InfoStageThEncoder = FileWR_.InfoStageT();
            DATA_.MCNum = FileWR_.InfoMachineVer();
            DATA_.MCVer = FileWR_.InfoMachineHistory();
            DATA_.InfoTempAndPowerMetter = FileWR_.InfoTempAndPowermeter();
            DATA_.InfoSpindleCreshContact = FileWR_.InfoSpindleCreshContact();
            DATA_.InfoKerfMaesure = FileWR_.InfoKerfMeasure();
            DATA_.InfoRecipeHairline = FileWR_.InfoCheckHairline();
            DATA_.InfoMappingCamShutter = FileWR_.InfoMappingShutter();
            DATA_.InfoCam = FileWR_.InfoCAM();
            DATA_.InfoSafetyMode = FileWR_.InfoSafetyMode();
            DATA_.InfoPowerMeter = FileWR_.InfoPowermeter();
            DATA_.InfoWaterCase = FileWR_.InfoWaterCase();
            DATA_.InfoAirCurtain = FileWR_.InfoAirCurtain();
            DATA_.InfoSpinnerSuction = FileWR_.InfoSpinnerSuction();

            DATA_.Gradient              = FileWR_.LoadGradient();
            DATA_.START_HOUR            = FileWR_.LoadSPCResetTime();
            DATA_.VacLowLimit           = FileWR_.LoadVacLowLimit();
            DATA_.StageVacCheckLimit    = FileWR_.LoadStageBarCheckVacLimit();
            DATA_.SpinnerVacLimit       = FileWR_.LoadSpinnerVacLimit();
            FileWR_.LoadBarSize();
            FileWR_.LoadWaterOffset();
            FileWR_.LoadChuckCleanInfo();
            FileWR_.ReadSkipMotor();

            FileWR_.InfoFDCList();
            FDC.ClearFDCData();
            DEF.InfoMachine();

            UTIL_.SetFrame(pLotWorkInfomation, false, 5, 4, 1274, 878);
            UTIL_.SetFrame(lbRunManual, false, 225, 0, 702, 33); //237, 3, 678, 31 / 237, 3, 840, 35 /682, 30
            UTIL_.SetFrame(lbLeakSensing, false, 1146, 0, 136, 42);
            UTIL_.SetFrame(LBL_ToSTOP, false, 507, 7, 269, 50); //494, 6, 202, 43

            DATA_.cMATH.GET_CPU_SPEED(ref DATA_.lCPUSpeed);
            for (int i = 0; i < 16; i++) { CDI.mod_vac[i] = new List<uint>(); }
            CW.Ini();
            SetSplashStatus(5, "MAKE FOLDER...");
            PATH_.MakeFolders();
            DATA_.IniMemory();
            FileWR_.LoadLanguage();
            
            DEF.ReadName();
            SetSplashStatus(10, "SEND DLL DEFINE...");
            DEF.SendDllDefine();
            LogWR_.LogClear(); // 통합로그 초기화.
            SetSplashStatus(20, "INI DLL...");
            FREE_.FREE.initMyDll();
            UTIL_.DELAY(100);
            SetSplashStatus(30, "PARAMETER LOADING...");
            SPINNER_.Ini();
            FileWR_.ReadAllSpinnerData();
            DRESSING_.Ini();
            DICING_.IniList();
            DICING_.IniAlignPos();
            DICING_.ResetResult();
            FileWR_.ReadDressingLabel();
            FileWR_.ReadMCName();
            FileWR_.ReadCuttingZOffsetPassword();
            DEF.IniSawingDir();
            DEF.Init_G_Vars();
            DATA_.IniOnlyCheckArray();
            DEF.IniIndexBackUpData();

            SetSplashStatus(40, "DLL EVENT...");
            #region "DLL EVENT"
            FileWR_.EVENT_VISIONDATA += new EventHandler_ChangeVisionData(GET_VISIONDATA);
            SUBFRM_.gLogin.EVENT_OPEN += new EventHandler_OPEN(OPEN_LOGIN);
            #endregion

            DATA_.sCurrJobName = FileWR_.GetJobFileName();
            DATA_.sCurrProcessName = FileWR_.GetRecipeFileName();
            if (!FileWR_.OpenJobFile()) CW.View(-1, CW.JobMiss);

            FileWR_.PathUseBladeCycleData();
            FileWR_.ReadUseBladeCycleData();

            SetSplashStatus(60, "INI CLASS...");
            InitialForms();
            if (DEF.CreateClass()) lblTime.BackColor = Color.Gold;
            else lblTime.BackColor = Color.DarkRed;
            UTIL_.DELAY(500);

            SetSplashStatus(75, "INI CAMERA...");
            CamProcess.Init(); //카메라 초기화 

            DATA_.cSPC.Load();
            SPC.Enabled = true;

            DATA_.eLevelMainSw = eMainLevel.Null;
            swMAINOPPANEL_CLICK(this.swLogIn, System.EventArgs.Empty);

            SetSplashStatus(75, "INI SPINDLE INVERTER...");
            CDO.Is[CDO.SPINDLE1_POWER] = true;
            CDO.Is[CDO.SPINDLE2_POWER] = true;
            CDO.Is[CDO.ALING_VISION_CAM_AIR_CURTAIN] = true;
            CDO.Is[CDO.SERVO_MAIN_POSER] = CDI.Is[CDI.MAIN_POWER];  //I_MAIN_POWER
            UTIL_.DELAY(500);
            //인버터 통신 포트 open
            Colibri.Ini_ReceiveData();
            UTIL_.DELAY(100);
            //인버터 시퀸스 CLEAR
            Iverter.ClearSendBuffer((int)eSpindle.Sp1);
            Iverter.ClearSendBuffer((int)eSpindle.Sp2);
            Iverter.Change_SpindleSpeed((int)eSpindle.Sp1, (int)eRPM.Standard, ref BLADE_.dSetRpm[0]);
            Iverter.Change_SpindleSpeed((int)eSpindle.Sp2, (int)eRPM.Standard, ref BLADE_.dSetRpm[1]);
            UTIL_.DELAY(100);
            //인버터 통신 연결
            Iverter.SetCommSpindle1();
            Iverter.SetCommSpindle2();
            if (DATA_.InfoTempAndPowerMetter == (int)eUSE.Use) {
                ComElectronic.Open();
                if (DATA_.InfoPowerMeter == (int)eUSE.Use) PowerMeter.Init();
                else ComEOCR.Open();
            }
            UTIL_.DELAY(500);

            FileWR_.GetDicingTotalCount();
            LogWR_.SaveLogOperate("PROGRAM START", "SET", LogWR_.eEventLog.PROGRAM_START, true);

            //초기에 가지고 있어야 할 값.
            CDbl.Is[CDbl.Sp1HairLineWidth] = BLADE_.Data[(int)eSpindle.Sp1].Thickness;
            CDbl.Is[CDbl.Sp2HairLineWidth] = BLADE_.Data[(int)eSpindle.Sp2].Thickness;

            int[] iMt = { CM.AlignY, CM.SpindleY1, CM.SpindleY2 };
            for (int i = 0; i < iMt.Length; i++) {
                UTIL_.DELAY(7);
                uint TEST = CAXM.AxmCompensationEnable(i, 0);
            }
            if (CMC.Is[CMC.UseTower] == (int)eUSE.Use) {
                TOWER.PortOpen();
                UTIL_.DELAY(100);
                TOWER.Send_LedON();
            }
            UTIL_.DELAY(500);
            LAB_.SetMotRatio(); //토크 읽어오기 적용 

            F.Auto.GetPreAlignTrainImage();

            if (Iverter.m_IsOpen[(int)eSpindle.Sp1]) Iverter.Send((int)eSpindle.Sp1);
            if (Iverter.m_IsOpen[(int)eSpindle.Sp2]) Iverter.Send((int)eSpindle.Sp2);
            UTIL_.DELAY(100); 
            if (DATA_.InfoRecipeHairline == (int)eUSE.Use) {
                if (CMC.Is[CMC.UesRecipeChageHairlineChecking] == (int)eUSE.NotUse) {
                    FileWR_.WriteMCPara(CMC.UesRecipeChageHairlineChecking, (int)eUSE.Use);
                }
            }

            SetSplashStatus(85, "COM PORT AND REMOTE CHECK...");
            //프로그램 실행 시 원격제어 상태 동기화.
            MMI.ReadRemoteControlData();

            if (CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use) {
                string rtnmessage = "";
                if (!DEF.GetBladeUseCycle(ref rtnmessage)) {
                    rtnmessage += "Recipe and blade use cycle parameter do not match !" + ETC.NewLine + rtnmessage;
                    MessageBox.Show(rtnmessage);
                }
            } //블레이드 사용 주기로 판단한다면....
            DICING_.IniAutoDownPitch();

            //STAGE1/2 VAC VALUE CHECK 
            if (CAI.Set[CAI.STAGE1_WORK_VAC] < 30) CAI.Set[CAI.STAGE1_WORK_VAC] = 30;
            if (CAI.Set[CAI.STAGE2_WORK_VAC] < 30) CAI.Set[CAI.STAGE2_WORK_VAC] = 30;
            FileWR_.WriteAnalog();

            if (CMC.Is[CMC.UseYIndexOffset] != (int)eUSE.Use) FileWR_.WriteMCPara(CMC.UseYIndexOffset, 1);
            if (CMC.Is[CMC.UseThIndexOffset] != (int)eUSE.Use) FileWR_.WriteMCPara(CMC.UseThIndexOffset, 1);
            
            MMI.PostMessage(MMI.handle, MMI.WM_USER_NEONTECH, 0x12348, MMI.iRemoteControlUse);

            if (!FileWR_.CheckFile(PATH_.EQP)) LogWR_.WRITE_EES_EQP(true);
            if (!FileWR_.CheckFile(PATH_.FDC)) LogWR_.WRITE_EES_FDC(true);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.ChangeUserID();

            FileWR_.ReadOneDayCount();
            CInt.Is[CInt.BeforeCheckOutputCnt] = CInt.Is[CInt.OneDay_OutCnt];
            CDO.Is[CDO.SPINDLE_CASE_AIR] = true;
            F.SecsGem.SetProcessState((int)EquipmentState.Idle); 
            
            LogWR_.MCNumber();
            LOT.ClearInfo();

            CInt.Is[CInt.InCnt] = 0; // PROGRAM FIRST START
            CInt.Is[CInt.OutCnt] = 0; // PROGRAM FIRST START 

            LogWR_.READ_EES_ACS_LOT_VALIDATION(false);
            LogWR_.MachineRecipe();
            LogWR_.Reset_ProcessStage();
            LogWR_.GetBladeThickness();

            DEF.PreAlignStandardRoi();

            AIEngine.Ini(true);

            // PROBE 
            CBit.Is[CBit.ProbeMeasureMode] = FileWR_.InfoProbeMeasre();
            CBit.Is[CBit.ProbeMeasureMode] = false;     // 임시 26.0909 HK.PARK 우선 프로브 센서 안됨 무조건 FALSE
            if (CBit.Is[CBit.ProbeMeasureMode]) {
                if (!MitutoyoEhController.IsOpen) {
                    string port = "COM" + Convert.ToInt16(CMC.Is[CMC.MitutoyoControllerComPort]).ToString();
                    if (MitutoyoEhController.Open(port)) {
                        CBit.Is[CBit.ComProbe] = true;
                    }
                    else {
                        CBit.Is[CBit.ComProbe] = false;
                        MessageBox.Show("Mitutoyo EH 시리즈 측정기와 RS232 통신연결 실패!!");
                    }
                }
            }

            SetSplashStatus(100, "SUCCESS PROGRAM LOADING", 500);

            t.Abort();
            DATA_.dRunRate = CMC.Is[CMC.RunRate];
            timer.Enabled = true;
        }

        public void PROGRAM_EXIT()
        {
            FileWR_.WriteOneDayCount();
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "종료하시겠습니까?" : "Are you sure you want to quit ?";
            if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
            LogWR_.SaveLogOperate("PROGRAM EXIT", "SET", LogWR_.eEventLog.PROGRAM_END, true);

            if (Iverter.GetState((int)eSpindle.Sp1) || Iverter.GetState((int)eSpindle.Sp2)) { //READY 상태 
                Iverter.Spindle((int)eSpindle.Sp1, stSP.Stop);
                Iverter.Spindle((int)eSpindle.Sp2, stSP.Stop);
                Thread.Sleep(300);
            }
            else {
                Iverter.Spindle((int)eSpindle.Sp1, stSP.Stop);
                Iverter.Spindle((int)eSpindle.Sp2, stSP.Stop);
            }
            if (spSpindle1.IsOpen) spSpindle1.Close();
            if (spSpindle2.IsOpen) spSpindle2.Close();

            if (DATA_.InfoTempAndPowerMetter == (int)eUSE.Use) {
                if (ComElectronic.IsOpen()) ComElectronic.Close();
                if (DATA_.InfoPowerMeter == (int)eUSE.Use) {
                    //PowerMeter.Close();
                }
                else {
                    if (ComEOCR.IsOpen()) ComEOCR.Close();
                }
            }

            #region "DLL EVENT"
            FileWR_.EVENT_VISIONDATA -= new EventHandler_ChangeVisionData(GET_VISIONDATA);
            SUBFRM_.gLogin.EVENT_OPEN -= new EventHandler_OPEN(OPEN_LOGIN);
            #endregion

            C.LDPicker.GetPreAlignSearchRoi(); // pre-align 때문에 소형바, 확대바 search roi 값 가져옴!!
            DATA_.eLoginLevel = eLogLevel.Null;
            DATA_.gExit = true;
            UTIL_.DELAY(500);
            Application.Exit();
        }

        private void FRMMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            UTIL_.DELAY(100);
            FileWR_.KillProgram(PATH_.EXE_NAME);
        }

        void OPClick(eMainLevel sw)
        {
            HideForms();
            ClearOPSwitch();
            DATA_.bKerfImage = false;
            DATA_.eOldLevelMainSw = DATA_.eLevelMainSw;
            DATA_.eLevelMainSw = sw;
        }
        private void swMAINOPPANEL_CLICK(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            CBit.Is[CBit.PMMode] = false;
            if (ctlSender.Name == "swLogIn")
            {
                if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
                OPClick(eMainLevel.LOGIN);
                SUBFRM_.gLogin.INI();
            }
            if (ctlSender.Name == "swLogOut")
            {
                if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
                PROGRAM_EXIT();
            }
            else if (ctlSender.Name == "swAuto")
            {
                if (DATA_.eLevelMainSw == eMainLevel.AUTO || DATA_.bMF) return;
                OPClick(eMainLevel.AUTO);
                F.Auto.Ini();
            }
            else if (ctlSender.Name == "swOPERATOR")
            {
                if (CW.ConfirmUser[CW.RunningMassage].useable == false)
                {
                    if (DATA_.eLevelMainSw == eMainLevel.OPERATOR || DATA_.eMCStatus == eMachineStatus.AUTO) return;
                }
                OPClick(eMainLevel.OPERATOR);
                F.Operator.INI();
            }
            else if (ctlSender.Name == "swDEVICE")
            {
                if (DATA_.eLevelMainSw == eMainLevel.DEVICE || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;
                OPClick(eMainLevel.DEVICE);
                F.Device.INI();
            }
            else if (ctlSender.Name == "swManual")
            {
                if (DATA_.eLevelMainSw == eMainLevel.MANUALRUN || DATA_.eMCStatus == eMachineStatus.AUTO || (DATA_.bMF && (CBit.Is[CBit.St1DicingCycleRun] || CBit.Is[CBit.St2DicingCycleRun]))) return;
                OPClick(eMainLevel.MANUALRUN);
                F.Manual.Ini();
            }
            else if (ctlSender.Name == "swError")
            {
                if (DATA_.eLevelMainSw == eMainLevel.LOGVIEW/* || DATA_.eMCStatus == eMachineStatus.AUTO*/) return;
                OPClick(eMainLevel.LOGVIEW);
                SUBFRM_.gLOG.INI();
            }
            else if (ctlSender.Name == "swIO")
            {
                if (DATA_.eLoginLevel < eLogLevel.OP) return;
                if (DATA_.eLevelMainSw == eMainLevel.IOVIEW  /*|| DATA_.eMCStatus == eMachineStatus.AUTO*/) return;
                OPClick(eMainLevel.IOVIEW);
                SUBFRM_.gIO.INI();
            }
            else if (ctlSender.Name == "swSet")
            {
                if (DATA_.eLevelMainSw == eMainLevel.SETTING || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;
                OPClick(eMainLevel.SETTING);
                F.Setting.Ini();
            }
            else if (ctlSender.Name == "swMotionSet")
            {
                if (DATA_.eLevelMainSw == eMainLevel.MOTION || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;
                OPClick(eMainLevel.MOTION);
                F.MT.INI();
            }
            if (ctlSender.Name != "swIO") ctlSender.BackColor = Color.LightSkyBlue;
            CBit.Is[CBit.HairlineSuccess] = false;
        }
        public void MAIN_SW_VIEW()
        {
            if (DATA_.eLevelMainSw == eMainLevel.LOGIN) PNL_SW.Enabled = false;
            else if (DATA_.eLoginLevel == eLogLevel.OP)
            {
                PNL_SW.Enabled = true;
                swOPERATOR.Enabled = true;
                swDEVICE.Enabled = true;
                swManual.Enabled = false;
                swSet.Enabled = true;
                swMotionSet.Enabled = true;
            }
            else if ((int)DATA_.eLoginLevel >= (int)eLogLevel.ENG)
            {
                PNL_SW.Enabled = true;
                swOPERATOR.Enabled = true;
                swDEVICE.Enabled = true;
                swManual.Enabled = true;
                swSet.Enabled = true;
                swMotionSet.Enabled = true;
            }
        }

        private void MouseDoubleClickEvent_VenderViewer(object sender, MouseEventArgs e)
        {
            if (DATA_.eLoginLevel == eLogLevel.Null)
            {
                Iverter.Spindle((int)eSpindle.Sp1, stSP.Stop);
                Iverter.Spindle((int)eSpindle.Sp2, stSP.Stop);
                CBASIC.MachineLamp(false);
                SUBFRM_.gPM.RD_PM();
            }
            else
            {
                bool bRTN = false;
                SUBFRM_.gInputBox.sRESULT = "";
                if (UTIL_.InputMessage("KING", "Software access area !", "", true, ref bRTN) != "818181") return; //181818
                DATA_.eLoginLevelBuffer = DATA_.eLoginLevel;
                DATA_.eLoginLevel = eLogLevel.SOFT;
                SUBFRM_.gVENDER.INI();
            }
        }
        private void pnlLOGO_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //if (DATA_.eLoginLevel == eLogLevel.Null){
            //    Iverter.Spindle((int)eSpindle.Sp1, stSP.Stop);
            //    Iverter.Spindle((int)eSpindle.Sp2, stSP.Stop);
            //    CBASIC.MachineLamp(false);
            //    SUBFRM_.gPM.RD_PM();
            //}
            //else{
            //    bool bRTN = false;
            //    SUBFRM_.gInputBox.sRESULT = "";
            //    if (UTIL_.InputMessage("KING", "Software access area !", "", true, ref bRTN) != "181818") return;
            //    DATA_.eLoginLevelBuffer = DATA_.eLoginLevel;
            //    DATA_.eLoginLevel       = eLogLevel.SOFT;
            //    SUBFRM_.gVENDER.INI();
            //}
        }

        private void swSPINDLE_ZUP_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.bMF || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL)
            {
                CBit.Is[CBit.ZUp] = true;
                CDI.Is[CDI.VtStop] = true;
                CInt.Is[CInt.OffNumber] = CDI.VtStop;
                F.Auto.tmrOffStopBit.Enabled = true;
                if (CBit.Is[CBit.St1DicingCycleRun]) CBit.Is[CBit.St1DirectSpindleUp] = true;
                if (CBit.Is[CBit.St2DicingCycleRun]) CBit.Is[CBit.St2DirectSpindleUp] = true;
            }
            else
            {
                CAXM.AxmMoveEStop(CM.SpindleZ1);
                CAXM.AxmMoveEStop(CM.SpindleZ2);
                UTIL_.DELAY(100);
                if (CM.STS[CM.SpindleZ1].bHomeComplete) LAB_.DirectStartMove(CM.SpindleZ1, 0, 100, "(FRMMain)swSPINDLE_ZUP_MouseDown", true);
                if (CM.STS[CM.SpindleZ2].bHomeComplete) LAB_.DirectStartMove(CM.SpindleZ2, 0, 100, "(FRMMain)swSPINDLE_ZUP_MouseDown", true);
                if (CBit.Is[CBit.ToStop] && DATA_.bOnERROR)
                {
                    UTIL_.DELAY(500);
                    CBit.Is[CBit.ZUp] = true;
                    CDI.Is[CDI.VtStop] = true;
                    CInt.Is[CInt.OffNumber] = CDI.VtStop;
                    F.Auto.tmrOffStopBit.Enabled = true;
                    if (CBit.Is[CBit.St1DicingCycleRun]) CBit.Is[CBit.St1DirectSpindleUp] = true;
                    if (CBit.Is[CBit.St2DicingCycleRun]) CBit.Is[CBit.St2DirectSpindleUp] = true;
                }
            }
        }
        private void swSPINDLE_ZUP_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtStop] = false; }
        private void BTN_SENSOR_Click(object sender, EventArgs e) { F.SENSOR.INI(); }

        private void swReset_MouseDown(object sender, MouseEventArgs e)
        {
            CDI.Is[CDI.VtReset] = true;
            CInt.Is[CInt.OffNumber] = CDI.VtReset;
            F.Auto.tmrOffStopBit.Enabled = true;

            if (bSp1Exposure || bSp2Exposure) CBit.Is[CBit.BladeBuzzerReset] = false;
        }
        private void swReset_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtReset] = false; }

        #region SPINDLE DATA RECEIVE
        private void spSpindle1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                UTIL_.Sleep_mSec(1);
                byte[] spDataReceived = new byte[16];
                spSpindle1.Read(spDataReceived, 0, 16);
                Colibri.SP1RecCnt = spDataReceived.Length;
                if (Colibri.SP1RecCnt < 16)
                {
                    for (int i = 0; i < Colibri.SP1RecCnt; i++)
                    {
                        Colibri.SP1ReceiveData[i] = spDataReceived[i];
                    }
                    if (Colibri.SP1RecCnt == 0) Iverter.Send((int)eSpindle.Sp1);
                    return;
                }
                else
                {
                    for (int i = 0; i < Colibri.SP1RecCnt; i++)
                    {
                        Colibri.SP1ReceiveData[i] = spDataReceived[i];
                    }
                }
                spSpindle1.DiscardInBuffer();
                CBit.Is[CBit.Sp1COM] = true;
                CBit.Is[CBit.Sp1Rs232] = true;
                CBit.Is[CBit.Sp1Send] = false;

                Colibri.mRecData[(int)eSpindle.Sp1].Zero = Colibri.SP1ReceiveData[0];
                Colibri.mRecData[(int)eSpindle.Sp1].Length = Colibri.SP1ReceiveData[1];
                Colibri.mRecData[(int)eSpindle.Sp1].Dest = Colibri.SP1ReceiveData[2];
                Colibri.mRecData[(int)eSpindle.Sp1].Source = Colibri.SP1ReceiveData[3];
                Colibri.mRecData[(int)eSpindle.Sp1].Cmd = Colibri.SP1ReceiveData[4];
                Colibri.mRecData[(int)eSpindle.Sp1].PDO_Header[0] = Colibri.SP1ReceiveData[5];
                Colibri.mRecData[(int)eSpindle.Sp1].PDO_Header[1] = Colibri.SP1ReceiveData[6];
                Colibri.GetInverter1RecvData(Colibri.SP1ReceiveData);
                UTIL_.Sleep_mSec(2);
                Iverter.Send((int)eSpindle.Sp1);
            }
            catch (Exception exp)
            {
                LogWR_.SaveLogException("modINVERTER->SetCommSpindle1", exp);
            }
        }
        private void spSpindle2_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                UTIL_.Sleep_mSec(1);
                byte[] spDataReceived = new byte[16];
                spSpindle2.Read(spDataReceived, 0, 16);
                Colibri.SP2RecCnt = spDataReceived.Length;//spSpindle1.BytesToRead;
                if (Colibri.SP2RecCnt < 16)
                {
                    for (int i = 0; i < Colibri.SP2RecCnt; i++)
                    {
                        Colibri.SP2ReceiveData[i] = spDataReceived[i];
                    }
                    if (Colibri.SP2RecCnt == 0) Iverter.Send((int)eSpindle.Sp2); //Colibri.SendIverter2Data();
                    return;
                }
                else
                {
                    for (int i = 0; i < Colibri.SP2RecCnt; i++)
                    {
                        Colibri.SP2ReceiveData[i] = spDataReceived[i];
                    }
                }
                spSpindle2.DiscardInBuffer();
                CBit.Is[CBit.Sp2COM] = true;
                CBit.Is[CBit.Sp2Rs232] = true;
                CBit.Is[CBit.Sp2Send] = false;
                CInt.Is[CInt.Sp2ComSendCnt]++;

                Colibri.mRecData[(int)eSpindle.Sp2].Zero = Colibri.SP2ReceiveData[0];
                Colibri.mRecData[(int)eSpindle.Sp2].Length = Colibri.SP2ReceiveData[1];
                Colibri.mRecData[(int)eSpindle.Sp2].Dest = Colibri.SP2ReceiveData[2];
                Colibri.mRecData[(int)eSpindle.Sp2].Source = Colibri.SP2ReceiveData[3];
                Colibri.mRecData[(int)eSpindle.Sp2].Cmd = Colibri.SP2ReceiveData[4];
                Colibri.mRecData[(int)eSpindle.Sp2].PDO_Header[0] = Colibri.SP2ReceiveData[5];
                Colibri.mRecData[(int)eSpindle.Sp2].PDO_Header[1] = Colibri.SP2ReceiveData[6];
                Colibri.GetInverter2RecvData(Colibri.SP2ReceiveData);
                UTIL_.Sleep_mSec(2);
                Iverter.Send((int)eSpindle.Sp2);
            }
            catch (Exception exp)
            {
                LogWR_.SaveLogException("modINVERTER->SetCommSpindle1", exp);
            }
        }
        #endregion
        #region TIMER
        void Blink()
        {
            if (CBit.Is[CBit.ToStop]) LBL_ToSTOP.Visible = true;
            else LBL_ToSTOP.Visible = false;

            if (DATA_.bMF)
            {
                lbRunManual.Visible = true;
                if (isRunManualOn > 7)
                {
                    if (isRunManualOff > 1)
                    {
                        isRunManualOn = 0;
                        isRunManualOff = 0;
                    }
                    else
                    {
                        isRunManualOff++;
                        lbRunManual.Visible = false;
                    }
                }
                else
                {
                    lbRunManual.Visible = true;
                    isRunManualOn++;
                }
            }
            else lbRunManual.Visible = false;

            if (Iverter.GetBusy((int)eSpindle.Sp1))
            {
                if (BLADE_.UseExposure[(int)eSpindle.Sp1] > (CDbl.Is[CDbl.CurExposureSp1] * 0.9) || (CDbl.Is[CDbl.MileafeSp1Length] / 1000) > (BLADE_.Data[(int)eSpindle.Sp1].TotalLength * 0.9))
                {
                    if (!bSp1Exposure) CBit.Is[CBit.BladeBuzzerReset] = true;
                    bSp1Exposure = true;
                }
                else bSp1Exposure = false;
            }
            if (Iverter.GetBusy((int)eSpindle.Sp2))
            {
                if (BLADE_.UseExposure[(int)eSpindle.Sp2] > (CDbl.Is[CDbl.CurExposureSp2] * 0.9) || (CDbl.Is[CDbl.MileafeSp2Length] / 1000) > (BLADE_.Data[(int)eSpindle.Sp2].TotalLength * 0.9))
                {
                    if (!bSp2Exposure) CBit.Is[CBit.BladeBuzzerReset] = true;
                    bSp2Exposure = true;
                }
                else bSp2Exposure = false;
            }
            if (CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR_SIDE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_WATER_TABLE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR] || CDI.Is[CDI.LEAK_SENSOR_X1_UNDER] || CDI.Is[CDI.LEAK_SENSOR_X2_UNDER] || CDI.Is[CDI.LEAK_SENSOR_SPINNER_TABLE] || bSp1Exposure || bSp2Exposure)
            {
                if ((CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR_SIDE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_WATER_TABLE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR] || CDI.Is[CDI.LEAK_SENSOR_X1_UNDER] || CDI.Is[CDI.LEAK_SENSOR_X2_UNDER] || CDI.Is[CDI.LEAK_SENSOR_SPINNER_TABLE]) && (bSp1Exposure || bSp2Exposure)) lbLeakSensing.Text = "LEAK SENSOR ON !" + ETC.NewLine + "BLADE CHANGE !";
                else if ((CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR_SIDE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_WATER_TABLE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR] || CDI.Is[CDI.LEAK_SENSOR_X1_UNDER] || CDI.Is[CDI.LEAK_SENSOR_X2_UNDER] || CDI.Is[CDI.LEAK_SENSOR_SPINNER_TABLE]) && (!bSp1Exposure && !bSp2Exposure)) lbLeakSensing.Text = "LEAK SENSOR ON !";
                else lbLeakSensing.Text = "BLADE CHANGE !";

                if (CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR_SIDE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_WATER_TABLE] || CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR] || CDI.Is[CDI.LEAK_SENSOR_X1_UNDER] || CDI.Is[CDI.LEAK_SENSOR_X2_UNDER] || CDI.Is[CDI.LEAK_SENSOR_SPINNER_TABLE])
                {
                    if (CMC.Is[CMC.UseLeakWarningBuzzer] == (int)eUSE.Use)
                    {
                        CDO.Is[CDO.TOWER_BZ_ERROR] = true; //LEAK면 계속 부져 울림!
                    }
                }
                else
                {
                    if (CBit.Is[CBit.BladeBuzzerReset]) CDO.Is[CDO.TOWER_BZ_ERROR] = true;
                    else CDO.Is[CDO.TOWER_BZ_ERROR] = false;
                } //BLADE 교체면 리셋 버튼 클릭 하면 더이상 부져 안울리게 변경

                lbLeakSensing.Visible = true;
                if (isLeakOn > 8)
                {
                    if (isLeakOff > 3)
                    {
                        isLeakOn = 0;
                        isLeakOff = 0;
                    }
                    else
                    {
                        isLeakOff++;
                        lbLeakSensing.Visible = false;
                    }
                }
                else
                {
                    lbLeakSensing.Visible = true;
                    isLeakOn++;
                }
            }
            else lbLeakSensing.Visible = false;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;
            INVOKE_CHK();
            MAIN_SW_VIEW();
            CHKAlways();
            Blink();
            AlwaysDisplay();

            if (CAI.AIO_T1) { 
                CDO.SetStageVacState();
                CDO.SetSpinnerVacState();
            }// 구형 23,24, 47호기 용도!.
            if (CDO.DC22) {
                CDO.SetDC22();
            } // 22호기 전용

            if (MitutoyoEhController.IsOpen && !MitutoyoEhController._isWaitingResponse && CBit.Is[CBit.AutoProbeReading]) {
                MitutoyoEhController._isWaitingResponse = true;
                MitutoyoEhController.ReadData("01"); // GA01 PROBE A 값 리딩.
            }

            timer.Enabled = true;
        }
        public void INVOKE_CHK()
        {
            try
            {
                lbRemoteControl.Visible = CBit.Is[CBit.RemoteControl] ? true : false;

                if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar)
                {
                    CDbl.Is[CDbl.ProductSizeX] = DATA_.SmallBarX;
                    CDbl.Is[CDbl.ProductSizeY] = DATA_.SmallBarY;
                }
                else
                {
                    CDbl.Is[CDbl.ProductSizeX] = DATA_.LargeBarX;
                    CDbl.Is[CDbl.ProductSizeY] = DATA_.LargeBarY;
                }

                if (BeforTime != DateTime.Now.Hour && DateTime.Now.Hour == DATA_.START_HOUR)
                {
                    //DEF.CountReset(false);
                }
                BeforTime = DateTime.Now.Hour;
                editStatus.Text = DATA_.eMCStatus.ToString();
                if (!CBit.Is[CBit.BitSleepMode]) CDO.Is[CDO.SERVO_MAIN_POSER] = CDI.Is[CDI.MAIN_POWER];  //I_MAIN_POWER
                CDO.Is[CDO.PC_POWER] = true; // <---PC  POWER LAMP
                CDO.Is[CDO.MACHINE_READY] = DATA_.bInitialComplete; // <---MACHINE READY 상태 확인 램프
                CDO.Is[CDO.SPINDLE1_READY] = BLADE_.Sts[(int)eSpindle.Sp1].bReady; // <---스핀들1 레디 상태 확인 램프
                CDO.Is[CDO.SPINDLE2_READY] = BLADE_.Sts[(int)eSpindle.Sp2].bReady; // <---스핀들2 레디 상태 확인 램프
                CDO.Is[CDO.MAIN_POWER] = CDO.Is[CDO.SERVO_MAIN_POSER];

                if (DATA_.bJobMiss)
                {
                    DATA_.bJobMiss = false;
                    UTIL_.PrintMassage("존재하지 않은 JOB 파일입니다 !" + ETC.CrLf + "OPEN JOB을 하세요." + ETC.CrLf + "(PLEASE OPEN JOB.)", false, true);
                }
                UTIL_.ScenCheckSensing();
                UTIL_.ChkTowerLamp();

                pblTowerR.BackColor = CDO.Is[CDO.TOWER_RED] ? Color.Red : Color.Maroon;
                pnlTowerY.BackColor = CDO.Is[CDO.TOWER_YELLOW] ? Color.Yellow : Color.Olive;
                pnlTowerG.BackColor = CDO.Is[CDO.TOWER_GREEN] ? Color.Lime : Color.DarkGreen;

                editGroup.Text = DATA_.sGroupName;
                editRecipe.Text = DATA_.sJobName;
                lblLOGIN.Text = DATA_.eLoginLevel.ToString();

                lblSp1Com.BackColor = CBit.Is[CBit.Sp1Rs232] == true ? Color.Yellow : Color.Red;
                lblSp2Com.BackColor = CBit.Is[CBit.Sp2Rs232] == true ? Color.Yellow : Color.Red;
                CInt.Is[CInt.TotalChuckContactCnt] = (int)Math.Truncate(CMC.Is[CMC.ChuckContactDistance] / CMC.Is[CMC.ChuckContactPitch]);

                pblTowerR.BackColor = CDO.Is[CDO.TOWER_RED] == true ? Color.Red : Color.Maroon;
                pnlTowerY.BackColor = CDO.Is[CDO.TOWER_YELLOW] == true ? Color.Yellow : Color.DarkGoldenrod;
                pnlTowerG.BackColor = CDO.Is[CDO.TOWER_GREEN] == true ? Color.Lime : Color.DarkGreen;

                CHKError();

                UTIL_.ChkWaterCase();
                UTIL_.ChkCrash();
                UTIL_.ChkEMO();
                UTIL_.RearTimeChkDoor();
                UTIL_.ChkMC();
                UTIL_.ChkTrip();
                UTIL_.ChkAir();
                UTIL_.ChkMaxAir();

                DATA_.mLEAK_SKIP = CMC.Is[CMC.UseLeakAlarm] == (int)eUSE.Use ? false : true;
                UTIL_.ChkLeak();

                if (DATA_.bViewConfirm)
                { // 경고 메세지 처리
                    DATA_.bViewConfirm = false;
                    F.gConf.Show();
                    F.gConf.SET_ACTION();
                }
                if (!DATA_.bViewConfirm && CW.ConfirmG.useable && !F.gConf.meLive) DATA_.bViewConfirm = true;

                //타워 RUN (500 mm)
                if (DATA_.eMCStatus == eMachineStatus.AUTO && !DATA_.bOnERROR)
                {
                    if (CHK_TOWER_CNT > 8)
                    { // 설비 auto run 상태에서 6초에 한번씩 전달
                        CHK_TOWER_CNT = 0;
                        if (CBit.Is[CBit.DisSampleInspection] || CBit.Is[CBit.DisBladeLife] || CBit.Is[CBit.DisWarnning] || CBit.Is[CBit.DisAutoComplate]) { /*auto 진행 중 인스펙션 검사 또는 블레이드 마모 검사 시 PASS !*/}
                        else
                        {
                            if (!CBit.Is[CBit.DisWarnning] && !DATA_.bOnERROR && !CBit.Is[CBit.LotEnd] && !CW.ConfirmG.useable)
                            {
                                if (!CBit.Is[CBit.MCError])
                                {
                                    TOWER.Send_Run();
                                }
                            }
                        }
                    }
                    else CHK_TOWER_CNT++;
                }

                //~~> 에러 처리
                int NumErr = CE.Check();
                if (NumErr > -1)
                {
                    editErrCode.Text = NumErr.ToString();
                    editErrName.Text = CE.GetName(NumErr);
                    CE.editErrName = editErrName.Text;
                    CE.editErrTitle_1 = CE.GetTitle1(NumErr);
                    CE.editErrTitle_2 = CE.GetTitle2(NumErr);

                    if (!DATA_.bOnERROR /* && !DATA_.bMF*/)
                    { // 자동 작업중에 만 에러 발생 
                        if (!CBit.Is[CBit.EESFirstErr])
                        {
                            F.SecsGem.Err_On(NumErr.ToString());
                            CInt.Is[CInt.ErrorCount]++;
                            CInt.Is[CInt.LogErrNum] = NumErr;
                            LogWR_.SaveSherlock_Alarm(CE.GetName(CInt.Is[CInt.LogErrNum]), "START");
                        }
                        CHK_TOWER_CNT = 0;
                        TOWER.Send_Err(editErrName.Text);
                        CBASIC.ChangeState_Run(CE.MMI_COLOR[NumErr]);
                        UTIL_.DELAY(18);
                        for (int n = 0; n < 4; n++)
                        {
                            UTIL_.DELAY(100); // 타워램프 통신 간혈적으로 안되 한번 더 보냄. 0521.22 HK.PARK
                            TOWER.Send_Err(editErrName.Text);
                        }
                        CBit.Is[CBit.MCError] = true;
                    }
                    CBit.Is[CBit.EESFirstErr] = true;
                    if (!DATA_.bOnERROR) SUBFRM_.gErrPopUp.VIEW_ERROR_POPUP();
                    DATA_.bOnERROR = true;
                }
                else
                {
                    editErrCode.Text = "";
                    editErrName.Text = "NONE";
                    CE.editErrName = "NONE";
                    CE.editErrTitle_1 = "NONE";
                    CE.editErrTitle_2 = "NONE";
                }
                CStr.Is[CStr.FromErrNameText] = editErrName.Text;
                //<~~ 에러 처리

                if (CBit.Check(CBit.EndInitial)) CW.View(-1, CW.EndInitial);

                Iverter.m_IsOpen[(int)eSpindle.Sp1] = F.MAIN.spSpindle1.IsOpen;
                Iverter.m_IsOpen[(int)eSpindle.Sp2] = F.MAIN.spSpindle2.IsOpen;
                lblComSP1.BackColor = Iverter.m_IsOpen[(int)eSpindle.Sp1] == true ? Color.Lime : Color.Red;
                lblComSP2.BackColor = Iverter.m_IsOpen[(int)eSpindle.Sp2] == true ? Color.Lime : Color.Red;
                lblMCName.Text = DATA_.MCName;
                lblMCName.ForeColor = CMC.Is[CMC.UseTower] == 1 ? Color.Lime : Color.White;
                lbTCom.BackColor = TOWER.sSERIAL.IsOpen ? Color.Lime : Color.DarkRed;

                for (int i = 0; i < ThStatus.Length; i++)
                {
                    ThStatus[i].Text = DATA_.LogThread[DATA_.thSeqThrad[i]].thSts;
                }

                lbMCSW.Text = ((int)DATA_.eLevelMainSw).ToString();
                lbOLDMCSW.Text = ((int)DATA_.eOldLevelMainSw).ToString();

                if (CBit.Is[CBit.WaitSampleInspectionDoorOpen])
                {
                    if (!CDI.Is[CDI.FRAME_DOOR_CLOSE_1] || !CDI.Is[CDI.FRAME_DOOR_CLOSE_2] || !CDI.Is[CDI.FRAME_DOOR_CLOSE_3] || !CDI.Is[CDI.FRAME_DOOR_CLOSE_4] || !CDI.Is[CDI.FRAME_DOOR_CLOSE_5] || !CDI.Is[CDI.FRAME_DOOR_CLOSE_6] || !CDI.Is[CDI.FRAME_DOOR_CLOSE_7])
                    {
                        CBit.Is[CBit.SampleInspectionDoorOpen] = true;
                    }//도어 열리면
                    if (CDI.Is[CDI.FRAME_DOOR_CLOSE_1] && CDI.Is[CDI.FRAME_DOOR_CLOSE_2] && CDI.Is[CDI.FRAME_DOOR_CLOSE_3] && CDI.Is[CDI.FRAME_DOOR_CLOSE_4] && CDI.Is[CDI.FRAME_DOOR_CLOSE_5] && CDI.Is[CDI.FRAME_DOOR_CLOSE_6] && CDI.Is[CDI.FRAME_DOOR_CLOSE_7] && CBit.Is[CBit.SampleInspectionDoorOpen])
                    {
                        CBit.Is[CBit.SampleInspectionDoorOpen] = false;
                        CDO.SetDoorLock();
                        CBit.Is[CBit.DisSampleInspection] = false;
                        F.Auto.lVewSampleInspection.Visible = false;
                        if (DATA_.InfoSafetyMode == (int)eUSE.Use)
                        {
                            bSafetyModeSampleInspectionDoor = true;
                            ChkSafetyModeSampleInspectionDoor = 0; //2 = 1초; 
                        }
                    }//다시 닫히면
                } // SAMPLE INSPECTION 검사를 위해 DOOR OPEN 함
                if (CBit.Check(CBit.ViewFrmSampleInspection))
                {
                    F.Auto.lVewSampleInspection.Visible = false;
                }
                //safety mode 시 t초 후에 safety mode switch 상태 확인 필요!! 
                if (bSafetyModeSampleInspectionDoor)
                {
                    if (ChkSafetyModeSampleInspectionDoor > 8)
                    {
                        bSafetyModeSampleInspectionDoor = false;
                        if (!UTIL_.ChkSafetyModeState(false))
                        {
                            //UTIL_.OnERROR(CE.emsSafetyModeStateChecking);
                        }
                    }
                    else
                    {
                        ChkSafetyModeSampleInspectionDoor++;
                        if (DATA_.eMCStatus != eMachineStatus.AUTO)
                        {
                            bSafetyModeSampleInspectionDoor = false;
                        }
                    }
                }
                //

                if (CBit.Is[CBit.St1DicingStart])
                {
                    if (DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z1)
                    {
                        if (CBit.Is[CBit.St1Dicing])
                        {  //가공중에 디스플레이
                            CStr.Is[CStr.InfoCutSp1] = "0~" + (DICING_.Saw[CInt.Is[CInt.CurCh1]].Total + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddLast - 1).ToString();
                        }
                        else
                        {
                            CStr.Is[CStr.InfoCutSp1] = "0~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1).ToString();
                        }
                    }
                    else if (DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z2)
                    {
                        if (CBit.Is[CBit.St1Dicing])
                        {//가공중에 디스플레이 
                            CStr.Is[CStr.InfoCutSp2] = "0~" + (DICING_.Saw[CInt.Is[CInt.CurCh1]].Total + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddLast - 1).ToString();
                        }
                        else
                        {
                            CStr.Is[CStr.InfoCutSp2] = "0~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1).ToString();
                        }
                    }
                    else
                    { //듀얼 가공중 
                        if (CBit.Is[CBit.St1Dicing])
                        { //가공중에 디스플레이 
                            CStr.Is[CStr.InfoCutSp1] = DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP1End - 1);
                            CStr.Is[CStr.InfoCutSp2] = DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP2End - 1);
                        }
                        else
                        {
                            CStr.Is[CStr.InfoCutSp1] = DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP1End - 1);
                            CStr.Is[CStr.InfoCutSp2] = DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP2End - 1);
                        }
                    }
                }
                if (CBit.Is[CBit.St2DicingStart])
                {
                    if (DICING_.DualCutMode[(int)eTable.Stage2, DICING_.curCh] == (int)eCuttingMode.Z1)
                    {
                        if (CBit.Is[CBit.St2Dicing]) //가공중에 디스플레이 
                            CStr.Is[CStr.InfoCutSp1] = "1~" + (DICING_.Saw[CInt.Is[CInt.CurCh2]].Total + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddLast).ToString();
                        else
                            CStr.Is[CStr.InfoCutSp1] = "1~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast).ToString();
                    }
                    else if (DICING_.DualCutMode[(int)eTable.Stage2, DICING_.curCh] == (int)eCuttingMode.Z2)
                    {
                        if (CBit.Is[CBit.St2Dicing]) //가공중에 디스플레이 
                            CStr.Is[CStr.InfoCutSp2] = "1~" + (DICING_.Saw[CInt.Is[CInt.CurCh2]].Total + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddLast).ToString();
                        else
                            CStr.Is[CStr.InfoCutSp2] = "1~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast).ToString();
                    }
                    else
                    {
                        if (CBit.Is[CBit.St2Dicing])
                        { //가공중에 디스플레이 
                            CStr.Is[CStr.InfoCutSp1] = DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP1End - 1);
                            CStr.Is[CStr.InfoCutSp2] = DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP2End - 1);
                        }
                        else
                        {
                            CStr.Is[CStr.InfoCutSp1] = DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP1End - 1);
                            CStr.Is[CStr.InfoCutSp2] = DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP2End - 1);
                        }
                    }
                }

                if (CBit.Check(CBit.LossReportCleaning)) {
                    if (DATA_.eMCStatus != eMachineStatus.AUTO) {
                        if (Iverter.GetState((int)eINVERTER.SP1)) Iverter.Spindle((int)eINVERTER.SP1, stSP.Stop); //READY 상태 
                        if (Iverter.GetState((int)eINVERTER.SP2)) Iverter.Spindle((int)eINVERTER.SP2, stSP.Stop); //READY 상태 
                    }
                }

                CDbl.Is[CDbl.PreAlignCamProductCenterOffsetX] = Math.Round(CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX] * CMC.Is[CMC.PreAlignCamResolutionX], 4);
                CDbl.Is[CDbl.PreAlignCamProductCenterOffsetY] = 0;

                CDbl.Is[CDbl.PreAlignCamProductHalfPixelX] = (int)((CDbl.Is[CDbl.ProductSizeY] / CMC.Is[CMC.PreAlignCamResolutionX]) / 2);

                CDbl.Is[CDbl.PreAlignCamProductStandardPX] = (int)((CMC.Is[CMC.PreAlignCamPixelX] / 2) + (CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX] - CDbl.Is[CDbl.PreAlignCamProductHalfPixelX]));
                CDbl.Is[CDbl.PreAlignCamProductStandardPY] = (int)(CMC.Is[CMC.PreAlignCamPixelY] / 2);

                CDbl.Is[CDbl.PreAlignBarCenterPxlX] = (CMC.Is[CMC.PreAlignCamPixelX] / 2) + (CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX] - CDbl.Is[CDbl.PreAlignCamProductHalfPixelX]);
                CDbl.Is[CDbl.PreAlignBarCenterPosY] = CM.DATA[CM.LDPkY, CM.pCenterPreCam].Pos;
                CDbl.Is[CDbl.PreAlienBarStartPosY] = CM.DATA[CM.LDPkY, CM.pCenterPreCam].Pos - (CDbl.Is[CDbl.ProductSizeX] / 2);
                CDbl.Is[CDbl.PreAlienBarEndPosY] = CM.DATA[CM.LDPkY, CM.pCenterPreCam].Pos + (CDbl.Is[CDbl.ProductSizeX] / 2);

                if (CMD.Is[CMD.AutoManualBladeDownPitch] == (int)eUSE.Use && CMD.Is[CMD.ProcessContackMode] == (int)eContackMode.Chanual) CBit.Is[CBit.UseBladeAutoDown] = true;
                else CBit.Is[CBit.UseBladeAutoDown] = false;
            }
            catch (Exception exp)
            {
                System.Diagnostics.Trace.WriteLine("FRMMain", "timer_Timck->INVOKE_CHK" + exp.Message);
                timer.Enabled = true;
            }
        }
        public void CHKAlways()
        { // 항상 체크해야 할 것!!
            if (!CBit.Is[CBit.ManualSpdReal] && DATA_.eLoginLevel != eLogLevel.SOFT)
            {
                if (CMC.Is[CMC.ManualRunRate] > 80) CMC.Is[CMC.ManualRunRate] = 80;
            }
            if (CMC.Is[CMC.ManualRunRate] < 5) CMC.Is[CMC.ManualRunRate] = 5;
            if (CMC.Is[CMC.RunRate] < 5) CMC.Is[CMC.RunRate] = 5;

            if (eLogLevel.ENG < DATA_.eLoginLevel) { }
            else
            {
                if (CMC.Is[CMC.UseMeasureOption] == (int)eMeasureOption.Manual) FileWR_.WriteMCPara(CMC.UseMeasureOption, (int)eMeasureOption.Measure);
            }
            CDO.Is[CDO.SCALE_BLOW] = DATA_.eMCStatus == eMachineStatus.READYSTOP ? false : true;


            if (DATA_.InfoSafetyMode == (int)eUSE.Use)
            {
                if (!UTIL_.ChkDoorSensor() || !UTIL_.ChkSpindleDoorSenser())
                {
                    CDO.Is[CDO.SAFETY_MODE_SWITCH_LOCK] = true;
                } //도어 하나라도 열려있음 !
                else
                {
                    CDO.Is[CDO.SAFETY_MODE_SWITCH_LOCK] = false;
                    if (CDO.arrDoor != null)
                    {
                        for (int n = 0; n < CDO.arrDoor.Length; n++)
                        {
                            if (CDO.Is[CDO.DOOR[n]])
                            {
                                if (CDI.Is[CDI.TEACH_MODE])
                                {
                                    if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) { }
                                    else
                                    {
                                        //if (DATA_.eLoginLevel > eLogLevel.SOFT){
                                        CDO.ResetDoorLock();
                                        //}
                                    }
                                }
                            }
                            else
                            {
                                if (!CDI.Is[CDI.TEACH_MODE])
                                {
                                    CDO.SetDoorLock();
                                }
                            }
                        }
                    }
                    if (CDO.arrSpindleDoor != null)
                    {
                        for (int n = 0; n < CDO.arrSpindleDoor.Length; n++)
                        {
                            if (!CDI.Is[CDI.TEACH_MODE])
                            {
                                if (!CDO.Is[CDO.SpindleDoor[n]])
                                {
                                    if (!CDI.Is[CDI.TEACH_MODE])
                                    {
                                        CDO.SetSpindleDoorLock();
                                    }
                                }
                            }
                        }
                    }
                } //도어 닫혀있음!
            }

            if (!DATA_.mDOOR_SKIP && DATA_.eMCStatus != eMachineStatus.AUTO && DATA_.eLevelMainSw != eMainLevel.LOGIN)
            {
                bDoorScreenLock = false;
                for (int n = 0; n < CDI.DoorScreen.Length; n++)
                {
                    if (!CDI.Is[CDI.DoorScreen[n]])
                    {
                        bDoorScreenLock = true;
                    }
                }
                //샘플 익스펜션 중엔 사용안함 !
                if (bDoorScreenLock && !F.DoorOpenScreen.bViewer && CMC.Is[CMC.UseDoorOpenScreen] == (int)eUSE.Use && !CBit.Is[CBit.BladeChangeView] && !MSDC.View) F.DoorOpenScreen.ScreenLock();
                if (!bDoorScreenLock && F.DoorOpenScreen.bViewer) F.DoorOpenScreen.ScreenUnLock();
            }
            else
            {
                if (F.DoorOpenScreen.bViewer) F.DoorOpenScreen.ScreenUnLock();
            }

            if (CBit.Is[CBit.GemStopView])
            {
                CBit.Is[CBit.GemStopView] = false;
                F.GEMStop.INI();
            }
        }
        public bool CHKError()
        {
            if (DATA_.bBD)
            {
                CBit.Is[CBit.PushEms] = false;
                return true;
            }
            return true;
        }

        private void bIndexOffsetVewerClose_Click(object sender, EventArgs e) { pLotWorkInfomation.Visible = false; }

        void ViewIndexOffset()
        {
            LOT.SetBlade(false);
            string[] sLine = CStr.Is[CStr.Log_IndexOffset].Split('\r');
            double dCh1Point1 = 0, dCh1Point2 = 0, dCh2Point1 = 0, dCh2Point2 = 0;
            double dCh1Center1 = 0, dCh1Center2 = 0, dCh1CenterOffset = 0, dCh2Center1 = 0, dCh2Center2 = 0, dCh2CenterOffset = 0;
            bool bAve = false;
            string LogCenterOffset = "";
            if (sLine.Length > 0)
            {
                for (int n = 0; n < sLine.Length - 1; n++)
                {
                    string[] sRslt = sLine[n].Split('\t');
                    if (sRslt.Length > 11)
                    {
                        dCh1Point1 += double.Parse(sRslt[2]);
                        dCh1Point2 += double.Parse(sRslt[3]);
                        dCh1Center1 += double.Parse(sRslt[4]);
                        dCh1Center2 += double.Parse(sRslt[5]);
                        dCh1CenterOffset += double.Parse(sRslt[6]);

                        dCh2Point1 += double.Parse(sRslt[7]);
                        dCh2Point2 += double.Parse(sRslt[8]);
                        dCh2Center1 += double.Parse(sRslt[9]);
                        dCh2Center2 += double.Parse(sRslt[10]);
                        dCh2CenterOffset += double.Parse(sRslt[11]);

                        LogCenterOffset += CMES.svvalue.lotid + ',' + DATA_.sJobName + "," + sRslt[2] + "," + sRslt[3] + "," + sRslt[4] + "," + sRslt[5] + "," + sRslt[6] + "," + sRslt[7] + "," + sRslt[8] + "," + sRslt[9] + "," + sRslt[10] + "," + sRslt[11] + ETC.NewLine;
                        bAve = true;
                    }
                }
                if (bAve)
                {
                    CStr.Is[CStr.Ch1Poin1] = (dCh1Point1 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch1Poin2] = (dCh1Point2 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch1Center1] = (dCh1Center1 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch1Center2] = (dCh1Center2 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch1CenterOffset] = (dCh1CenterOffset / (sLine.Length - 1)).ToString("N4");

                    CStr.Is[CStr.Ch2Poin1] = (dCh2Point1 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch2Poin2] = (dCh2Point2 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch2Center1] = (dCh2Center1 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch2Center2] = (dCh2Center2 / (sLine.Length - 1)).ToString("N4");
                    CStr.Is[CStr.Ch2CenterOffset] = (dCh2CenterOffset / (sLine.Length - 1)).ToString("N4");

                    //CENTER OFFSET LOG SAVE
                    LogWR_.SaveCenterOffset(CMES.m_strCenterOffsetLotId, LogCenterOffset);
                }
            }

            //if (CMC.Is[CMC.UseCenterOffsetLogView] == (int)eUSE.Use){
            if (sLine.Length > 0)
            {
                dgvIndexOffset.RowCount = sLine.Length - 1;
                for (int n = 0; n < sLine.Length - 1; n++)
                {
                    string[] sRslt = sLine[n].Split('\t');
                    if (sRslt.Length > 11)
                    {
                        dgvIndexOffset.Rows[n].Cells[0].Value = (n + 1).ToString();
                        dgvIndexOffset.Rows[n].Cells[1].Value = CMES.m_strReadLotId;
                        dgvIndexOffset.Rows[n].Cells[2].Value = DATA_.sJobName;

                        dgvIndexOffset.Rows[n].Cells[3].Value = sRslt[2];
                        dgvIndexOffset.Rows[n].Cells[4].Value = sRslt[3];
                        dgvIndexOffset.Rows[n].Cells[5].Value = sRslt[4];
                        dgvIndexOffset.Rows[n].Cells[6].Value = sRslt[5];
                        dgvIndexOffset.Rows[n].Cells[7].Value = sRslt[6];

                        dgvIndexOffset.Rows[n].Cells[8].Value = sRslt[7];
                        dgvIndexOffset.Rows[n].Cells[9].Value = sRslt[8];
                        dgvIndexOffset.Rows[n].Cells[10].Value = sRslt[9];
                        dgvIndexOffset.Rows[n].Cells[11].Value = sRslt[10];
                        dgvIndexOffset.Rows[n].Cells[12].Value = sRslt[11];
                    }
                }
                lbCh1_1PointOffset.Text = CStr.Is[CStr.Ch1Poin1];
                lbCh1_2PointOffset.Text = CStr.Is[CStr.Ch1Poin2];
                lbCh1_Center1P.Text = CStr.Is[CStr.Ch1Center1];
                lbCh1_Center2P.Text = CStr.Is[CStr.Ch1Center2];
                lbCh1_CenterOffset.Text = CStr.Is[CStr.Ch1CenterOffset];

                lbCh2_1PointOffset.Text = CStr.Is[CStr.Ch2Poin1];
                lbCh2_2PointOffset.Text = CStr.Is[CStr.Ch2Poin2];
                lbCh2_Center1P.Text = CStr.Is[CStr.Ch2Center1];
                lbCh2_Center2P.Text = CStr.Is[CStr.Ch2Center2];
                lbCh2_CenterOffset.Text = CStr.Is[CStr.Ch2CenterOffset];

                lbBladeStartZ1.Text = CStr.Is[CStr.Blade1_IndexOffsetStart];
                lbBladeEndZ1.Text = CStr.Is[CStr.Blade1_IndexOffsetEnd];
                lbBladeZ1.Text = (double.Parse(CStr.Is[CStr.Blade1_IndexOffsetEnd]) - double.Parse(CStr.Is[CStr.Blade1_IndexOffsetStart])).ToString();

                lbBladeStartZ2.Text = CStr.Is[CStr.Blade2_IndexOffsetStart];
                lbBladeEndZ2.Text = CStr.Is[CStr.Blade2_IndexOffsetEnd];
                lbBladeZ2.Text = (double.Parse(CStr.Is[CStr.Blade2_IndexOffsetEnd]) - double.Parse(CStr.Is[CStr.Blade2_IndexOffsetStart])).ToString();
                pLotWorkInfomation.Visible = true;
            }
            //}
            LOT.SaveLotWorkingInfo();
        }
        private void AlwaysDisplay()
        {
            if (CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use)
            {
                CDbl.Is[CDbl.CurExposureSp1] = BLADE_.GetThickness[(int)eSpindle.Sp1];
                CDbl.Is[CDbl.CurExposureSp2] = BLADE_.GetThickness[(int)eSpindle.Sp2];
            } //블레드 익스포져 값 - BladeUseCycle 데이터에서 가져옴
            else
            {
                if (CMC.Is[CMC.SetBladeExposure] == (int)ePara.Com) CDbl.Is[CDbl.CurExposureSp1] = CMC.Is[CMC.ComBladeExposureValue];
                else CDbl.Is[CDbl.CurExposureSp1] = BLADE_.Data[(int)eSpindle.Sp1].Exposure;
                if (CMC.Is[CMC.SetBladeExposure] == (int)ePara.Com) CDbl.Is[CDbl.CurExposureSp2] = CMC.Is[CMC.ComBladeExposureValue];
                else CDbl.Is[CDbl.CurExposureSp2] = BLADE_.Data[(int)eSpindle.Sp2].Exposure;
            } //초기 설비에 저장된 값에서 가져옴!

            CDbl.Is[CDbl.Sp1BladeOD] = CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use ? BLADE_.UseCycle[(int)eSpindle.Sp1].BladeOD : BLADE_.Data[(int)eSpindle.Sp1].OD;
            CDbl.Is[CDbl.Sp2BladeOD] = CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use ? BLADE_.UseCycle[(int)eSpindle.Sp2].BladeOD : BLADE_.Data[(int)eSpindle.Sp2].OD;
            CDbl.Is[CDbl.FlangeOD] = 49.5;//DATA_.prMACHINE[MC.StanderdSindleMountOD] == 0 ? 49.5 : 46.8; //7200는 무조건 49.5임!

            CDbl.Is[CDbl.RearFlangeOD] = CMC.Is[CMC.StanderdSindleMountOD] == 0 ? 49.5 : 46.8;
            CDbl.Is[CDbl.IntkBufExposure] = ((CDbl.Is[CDbl.Sp1BladeOD] - CDbl.Is[CDbl.RearFlangeOD]) / 2) - CMD.Is[CMD.ProductThickness] - CMD.Is[CMD.FileThickness];
            CDbl.Is[CDbl.IntkExposureSp1] = CDbl.Is[CDbl.IntkBufExposure];

            CDbl.Is[CDbl.IntkBufExposure] = ((CDbl.Is[CDbl.Sp2BladeOD] - CDbl.Is[CDbl.RearFlangeOD]) / 2) - CMD.Is[CMD.ProductThickness] - CMD.Is[CMD.FileThickness];
            CDbl.Is[CDbl.IntkExposureSp2] = CDbl.Is[CDbl.IntkBufExposure];

            if (CBit.Is[CBit.St1DicingStart])
            {
                if (DICING_.UseAutoDownPitch[CInt.Is[CInt.CurCh1]])
                {
                    CInt.Is[CInt.Sp1AutoDownChkCnt] = DICING_.AutoDownPitchAmpling[CInt.Is[CInt.CurCh1]];
                    CInt.Is[CInt.Sp2AutoDownChkCnt] = DICING_.AutoDownPitchAmpling[CInt.Is[CInt.CurCh1]];
                    CDbl.Is[CDbl.Sp1AutoDownPitch] = DICING_.Sp1AutoDownPitch[CInt.Is[CInt.CurCh1]];
                    CDbl.Is[CDbl.Sp2AutoDownPitch] = DICING_.Sp2AutoDownPitch[CInt.Is[CInt.CurCh1]];
                }
                else
                {
                    CInt.Is[CInt.Sp1AutoDownChkCnt] = DICING_.Saw[CInt.Is[CInt.CurCh1]].ManualDownIndexZ1;
                    CInt.Is[CInt.Sp2AutoDownChkCnt] = DICING_.Saw[CInt.Is[CInt.CurCh1]].ManualDownIndexZ2;
                    CDbl.Is[CDbl.Sp1AutoDownPitch] = (((double)(DICING_.Saw[CInt.Is[CInt.CurCh1]].ManualDownPitchZ1 + 1)) / 1000);
                    CDbl.Is[CDbl.Sp2AutoDownPitch] = (((double)(DICING_.Saw[CInt.Is[CInt.CurCh1]].ManualDownPitchZ2 + 1)) / 1000);
                }
            }
            else if (CBit.Is[CBit.St2DicingStart])
            {
                if (DICING_.UseAutoDownPitch[CInt.Is[CInt.CurCh2]])
                {
                    CInt.Is[CInt.Sp1AutoDownChkCnt] = DICING_.AutoDownPitchAmpling[CInt.Is[CInt.CurCh2]];
                    CInt.Is[CInt.Sp2AutoDownChkCnt] = DICING_.AutoDownPitchAmpling[CInt.Is[CInt.CurCh2]];
                    CDbl.Is[CDbl.Sp1AutoDownPitch] = DICING_.Sp1AutoDownPitch[CInt.Is[CInt.CurCh2]];
                    CDbl.Is[CDbl.Sp2AutoDownPitch] = DICING_.Sp2AutoDownPitch[CInt.Is[CInt.CurCh2]];
                }
                else
                {
                    CInt.Is[CInt.Sp1AutoDownChkCnt] = DICING_.Saw[CInt.Is[CInt.CurCh2]].ManualDownIndexZ1;
                    CInt.Is[CInt.Sp2AutoDownChkCnt] = DICING_.Saw[CInt.Is[CInt.CurCh2]].ManualDownIndexZ2;
                    CDbl.Is[CDbl.Sp1AutoDownPitch] = (((double)(DICING_.Saw[CInt.Is[CInt.CurCh2]].ManualDownPitchZ1 + 1)) / 1000);
                    CDbl.Is[CDbl.Sp2AutoDownPitch] = (((double)(DICING_.Saw[CInt.Is[CInt.CurCh2]].ManualDownPitchZ2 + 1)) / 1000);
                }
            }

            for (int i = 0; i < DATA_.THREAD; i++)
            {
                DATA_.LogThread[i].Use = DATA_.UseThread[i];
                if (DATA_.mcTH[i] == null)
                {
                    DATA_.LogThread[i].thSts = "Null";
                    continue;
                }
                if (UTIL_.GetThreadState(i, ThreadState.Aborted)) DATA_.LogThread[i].thSts = "Aborted";
                if (UTIL_.GetThreadState(i, ThreadState.AbortRequested)) DATA_.LogThread[i].thSts = "AbortRequested";
                if (UTIL_.GetThreadState(i, ThreadState.Background)) DATA_.LogThread[i].thSts = "Background";
                if (UTIL_.GetThreadState(i, ThreadState.Running)) DATA_.LogThread[i].thSts = "Running";
                if (UTIL_.GetThreadState(i, ThreadState.Stopped)) DATA_.LogThread[i].thSts = "Stopped";
                if (UTIL_.GetThreadState(i, ThreadState.StopRequested)) DATA_.LogThread[i].thSts = "StopRequested";
                if (UTIL_.GetThreadState(i, ThreadState.Suspended)) DATA_.LogThread[i].thSts = "Suspended";
                if (UTIL_.GetThreadState(i, ThreadState.SuspendRequested)) DATA_.LogThread[i].thSts = "SuspendRequested";
                if (UTIL_.GetThreadState(i, ThreadState.Unstarted)) DATA_.LogThread[i].thSts = "Unstarted";
                if (UTIL_.GetThreadState(i, ThreadState.WaitSleepJoin)) DATA_.LogThread[i].thSts = "WaitSleepJoin";
            }

            //50msec
            if (CBit.Is[CBit.Sp1NonContactRun] || CBit.Is[CBit.Sp2NonContactRun] || CBit.Is[CBit.Sp1ChuckContactRun] || CBit.Is[CBit.Sp2ChuckContactRun])
            {
                if (iContactBlickTime > 3)
                {
                    CBit.Is[CBit.ContactState] = !CBit.Is[CBit.ContactState];
                    iContactBlickTime = 0;
                }
                iContactBlickTime += 1;
            }
            else
            {
                CBit.Is[CBit.ContactState] = false;
                iContactBlickTime = 0;
            }
            if (CBit.Is[CBit.ContactState])
            {
                lbContact.BackColor = Color.Red;
                lbContact.ForeColor = Color.Yellow;
            }
            else
            {
                lbContact.BackColor = Color.Black;
                lbContact.ForeColor = Color.White;
            }

            if (CInt.Is[CInt.Sp1Send] >= 1 && Iverter.m_IsOpen[(int)eINVERTER.SP1] && CBit.Is[CBit.Sp1COM]) CInt.Is[CInt.Sp1Send] = 0; // 정상
            else if (Iverter.m_IsOpen[(int)eINVERTER.SP1] && (CBit.Is[CBit.Sp1COM] || CBit.Is[CBit.Sp1Rs232] || CBit.Is[CBit.Sp1Send])) {
                CInt.Is[CInt.Sp1Send] = 0;
                if (CMC.Is[CMC.SpComPortState] == (int)eUSE.Use && !CBit.Is[CBit.St1DicingCycleRun]) {
                    CE.On(CE.emsSp1ComPort);
                }
            }
            if (CInt.Is[CInt.Sp2Send] >= 1 && Iverter.m_IsOpen[(int)eINVERTER.SP2] && CBit.Is[CBit.Sp2COM]) CInt.Is[CInt.Sp2Send] = 0; //정상
            else if (Iverter.m_IsOpen[(int)eINVERTER.SP2] && (CBit.Is[CBit.Sp2COM] || CBit.Is[CBit.Sp2Rs232] || CBit.Is[CBit.Sp2Send])) {
                CInt.Is[CInt.Sp2Send] = 0;
                if (CMC.Is[CMC.SpComPortState] == (int)eUSE.Use && !CBit.Is[CBit.St1DicingCycleRun]) {
                    CE.On(CE.emsSp2ComPort);
                }
            }

            if (DATA_.InfoTempAndPowerMetter == (int)eUSE.Use)
            {
                if (DATA_.InfoPowerMeter == (int)eUSE.Use) PowerMeter.GetPMData();
                else ComEOCR.ReadAllStatus();
                ComElectronic.ReadAllStatus();
            }

            bool fWarn = false;
            if (CBit.Is[CBit.LotEnd]) fWarn = true;
            if (fWarn)
            {
                Iverter.mRefPRM[(int)eSpindle.Sp1] = CMC.Is[CMC.StandardRPM];
                Iverter.mRefPRM[(int)eSpindle.Sp2] = CMC.Is[CMC.StandardRPM];
                CDI.Is[CDI.VtStop] = true;
                CW.View(-1, CW.WorkEnd);
                UTIL_.DELAY(300);
                if (CBit.Is[CBit.LotStart])
                {
                    ViewIndexOffset(); // index offset viewer !! 
                    CBit.Is[CBit.LotStart] = false;
                }
                CBit.Is[CBit.LotEnd] = false;
            }

            //ACS REAR TIME SEARCH...
            if (DATA_.AcsLotvalidation && CMC.Is[CMC.UseACS] == (int)eUSE.Use) {
                if (!ACSRecipe.UI.bViewer) {
                    ACSRecipe.UI.bViewer = true;
                    ACSRecipe.UI.tSTAMP.Reset();
                    ACSRecipe.UI.tSTAMP.Start();
                    ACSRecipe.UI.Show();
                    ACSRecipe.UI.Left = 0;
                    ACSRecipe.UI.BringToFront();
                    ACSRecipe.UI.TACS.Enabled = true;
                    UTIL_.DELAY(100);
                } // acs에 lot-validation요청함. (팝업 창 뛰움 !)
                if (ACSRecipe.UI.tSTAMP.Elapsed.TotalSeconds > 60) {
                    LogWR_.WriteMessage("응답 시간 오버 되어 NG 처리 함");
                    LogWR_.ChangeLotValidation("2");
                    DATA_.AcsLotvalidation = false;
                    ACSRecipe.UI.DoClose();
                    LogWR_.SaveRemoteScenarioLog("ACS LotValidation No Response !", "");
                    UTIL_.PrintMassage("ACS MODE LOTVALIDATION NO RESPONSE !" + '\n' + "ACS 모드 LOT-VALIDATION 응답 없습니다.", false, true);
                } // acs 30초동안 응답 없음 (ACS에서 응답 시간 오버됨 에러 처리로 탈출)!
            } // LOT VALIDATION 또 TRAIN-IN 클릭시 !!!.

            if (ACSReadingCnt > 1) {
                ACSReadingCnt = 0;
                LogWR_.EES_ACS_REAR_TIME_READING();
                if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) {
                    if (CStr.Is[CStr.ACS_REQUEST] == "1" && DATA_.AcsLotvalidation && !CBit.Is[CBit.ASCTestRecipeChange]) {
                        LogWR_.READ_EES_ACS_LOT_VALIDATION();
                        LogWR_.ACS_RECIPE_CHANGE();
                    } //ACS LOT 변경 요청 신호 들어옴. (레시피 변경)
                    if (CStr.Is[CStr.ACS_REQUEST] == "0" && ACSRecipe.UI.bViewer && DATA_.SuccessRecipeChange) {
                        if (ACSRecipe.UI.bViewer) ACSRecipe.UI.DoClose();
                        LogWR_.ChangeLotValidation("0");
                        DEF.PreAlignStandardRoi();
                        DATA_.AcsLotvalidation = false;

                        CBit.Is[CBit.EESLotValidation] = true; // ACS LOT-VALIDATION 진행!
                        CBit.Is[CBit.ChkMesFirstAutoRun] = true; // ACS LOT-VALIDATION 진행!
                        CInt.Is[CInt.InCnt] = 0; // ACS LOTVALIDATION 
                        CInt.Is[CInt.OutCnt] = 0; // ACS LOTVALIDATION  

                        CBit.Is[CBit.MesWaitLotend] = false;
                        LogWR_.SaveRemoteLog("LotValidation Sucess", CMES.m_GetPpid + "/" + DATA_.sCurrJobName, "");
                        LogWR_.SaveRemoteScenarioLog("ACS LotValidation Success [" + CMES.m_GetPpid + "/" + DATA_.sCurrJobName + "]", "");
                        // 신축성 오토 저장 사용하면!!!
                        if (CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use && CMC.Is[CMC.IndexAutoSaveBackUpDataCount] > 0)  DEF.SetIndexBackupData();
                        // 클리너 정보 디폴트 값으로 다시 저장.
                        if (CMC.Is[CMC.UseCleanInfoAutoChange] == (int)eUSE.Use) {
                            for (int n = 0; n < CMC.CleanInfo.Length; n++) {
                                FileWR_.WriteMCPara(CMC.CleanInfo[n], DATA_.StandardCleaningCnt[n]);
                            }
                        }
                    } //레스피 정상 변경 완료함!!.

                    if (CStr.Is[CStr.ACS_REQUEST] == "2" && DATA_.AcsLotvalidation) {
                        if (ACSRecipe.UI.bViewer) ACSRecipe.UI.DoClose();
                        LogWR_.ACS_MESSAGE();
                        UTIL_.PrintMassage("RETURN ACS NG SIGNAL !" + '\n' + CStr.Is[CStr.ACS_MESSAGE], false, true);
                        LogWR_.ChangeLotValidation("0");
                        DATA_.AcsLotvalidation = false;
                        LogWR_.SaveRemoteScenarioLog("ACS LotValidation NG", "");
                    } //ACS NG 발생함.

                    if (DATA_.AcsLotvalidation && DATA_.EqpRecipeChangeError) {
                        if (ACSRecipe.UI.bViewer) ACSRecipe.UI.DoClose();
                        LogWR_.SetEqpResult("2", CStr.Is[CStr.EQP_MESSAGE]);
                        UTIL_.PrintMassage(CStr.Is[CStr.EQP_MESSAGE], false, true);
                        DATA_.EqpRecipeChangeError = false;
                        CBit.Is[CBit.ASCTestRecipeChange] = false;
                        LogWR_.SaveRemoteScenarioLog("ACS LotValidation Recipe Chnage Fail !", "");
                    } //RECIPE 변경 중 에러 발생
                    if (CStr.Is[CStr.EQP_REQUEST] == "2" && DATA_.AcsLotvalidation) {
                        if (ACSRecipe.UI.bViewer) ACSRecipe.UI.DoClose();
                        LogWR_.ChangeLotValidation("0");
                        DATA_.AcsLotvalidation = false;
                        LogWR_.SaveRemoteScenarioLog("ACS LotValidation EQP NG !", "");
                    } //EQP NG 발생
                }
            }
            else ACSReadingCnt++;

            if (CBit.Is[CBit.PMMode])
            {
                if (!PMFlag)
                {
                    PMFlag = true;
                    tPmStamp = System.Diagnostics.Stopwatch.StartNew();
                }
            }
            else
            {
                if (PMFlag)
                {
                    PMFlag = false;
                    tPmStamp.Stop();
                    LogWR_.SaveLogOperate("[PM MODE] " + tPmStamp.Elapsed.ToString(@"hh\:mm\:ss") + " sec", "PM", LogWR_.eEventLog.EVENT, true);
                }
            }
        }

        private void tmrRealTime_Tick(object sender, EventArgs e)
        {
            tmrRealTime.Enabled = false; //50msec
            if (DATA_.eMCStatus == eMachineStatus.USERSTOP || DATA_.eMCStatus == eMachineStatus.ERRSTOP)
            {
                CInt.Is[CInt.TimeIntrkChk] += 1;
                if (CInt.Is[CInt.TimeIntrkChk] >= 40)
                { // 정지 후 2초되면 인터록 상태 복사.
                    for (int i = CE.eEMSBegin; i < CE.Cnt; i++)
                    {
                        CE.Intrk[i] = CE.var[i];
                    }
                    CBit.Is[CBit.MCRunIntrkChk] = true;
                }
            }
            else CInt.Is[CInt.TimeIntrkChk] = 0;

            if (CMC.Is[CMC.UseMSDC] == (int)eUSE.Use)
            {
                bool MSDCMonthly = false, MSDCWeekly = false, MSDCDaily = false;
                if (!MSDC.Checking)
                {
                    for (int n = 0; n < MSDC.Cnt; n++)
                    {
                        if (MSDC.Get[n].Monthly - 1 >= 0 && MSDC.Get[n].Monthly <= 12)
                        {
                            if (!MSDC.MonthlyTest && DateTime.Now.Month == MSDC.Get[n].Monthly && DateTime.Now.Day == 1 && DateTime.Now.Hour == MSDC.Get[n].CheckTime - 1 && DateTime.Now.Minute == 0 && (DateTime.Now.Second >= 0 && DateTime.Now.Second <= 5))
                            {
                                CStr.Is[CStr.MSDC_MONTHLY] = DateTime.Now.Month + "/" + DateTime.Now.Day + "_" + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                                MSDC.Ok[n] = false;
                                MSDCMonthly = true;
                            }
                        } //MONTHLY (1월~12월) 확인
                        if (MSDC.Get[n].Weekly - 1 >= 0 && MSDC.Get[n].Weekly <= 7)
                        {
                            if (!MSDC.WeeklyTest && (DateTime.Now.DayOfWeek == MSDC.DailyWeek[MSDC.Get[n].Weekly - 1]) && DateTime.Now.Hour == MSDC.Get[n].CheckTime - 1 && DateTime.Now.Minute == 0 && (DateTime.Now.Second >= 0 && DateTime.Now.Second <= 5))
                            {
                                CStr.Is[CStr.MSDC_WEEKLY] = DateTime.Now.Month + "/" + DateTime.Now.Day + "_" + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                                MSDC.Ok[n] = false;
                                MSDCWeekly = true;
                            }
                        } //WEEKLY (1~7주) 확인
                        if (MSDC.Get[n].Daily - 1 >= 0 && MSDC.Get[n].Daily - 1 <= 23)
                        {
                            if (!MSDC.DailyTest && DateTime.Now.Hour == MSDC.Get[n].Daily && DateTime.Now.Minute == 0 && (DateTime.Now.Second >= 0 && DateTime.Now.Second <= 5))
                            {
                                CStr.Is[CStr.MSDC_DAILY] = DateTime.Now.Month + "/" + DateTime.Now.Day + "_" + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                                MSDC.Ok[n] = false;
                                MSDCDaily = true;
                            }
                        } //DAILY (0시~23시) 확인
                    }
                    if (!MSDC.MonthlyTest && !MSDC.WeeklyTest && !MSDC.DailyTest)
                    {
                        MSDC.MonthlyTest = MSDCMonthly;
                        MSDC.WeeklyTest = MSDCWeekly;
                        MSDC.DailyTest = MSDCDaily;
                        if (!MSDCMonthly && !MSDCWeekly && !MSDCDaily)
                        {
                            for (int n = 0; n < MSDC.Cnt; n++)
                            {
                                MSDC.Ok[n] = true;
                            }
                        }
                    }
                }
            }

            VISION_.PreAlignMakrOffset.x = (int)CMC.Is[CMC.PreAlignMarkRoiOffsetX]; //CMD.Is[CMD.PreAlignMarkRoiOffsetX];
            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                VISION_.PreAlignSearchOffset.x = (int)CMC.Is[CMC.PreAlignSearchRoiOffsetX_S];
            }
            else {
                VISION_.PreAlignSearchOffset.x = (int)CMC.Is[CMC.PreAlignSearchRoiOffsetX_L];
            }
            // 맵핑 카메라 셔터 AUTO -> OPEN/CLOSE
            if (CBit.Is[CBit.JogMove] && !DATA_.bMF && DATA_.eMCStatus != eMachineStatus.AUTO && DATA_.eMCStatus != eMachineStatus.INITIAL) {
                if (CM.STS[CM.AlignZ].bBusy && CM.STS[CM.AlignZ].bHomeComplete) {
                    if (CM.ChkCurrPos(CM.AlignZ, CM.pRdy) == eCOMP.Plus) {
                        if (!CDO.Is[CDO.MappingCam_ShutterOpen] || CDO.Is[CDO.MappingCam_ShutterClose]) {
                            C.Mapping.CamShutter(stBIT.Open);
                            //LogWR_.DebugPrint("Mapping Cam shutter open !", true);
                        }
                    }
                    else if ((CM.ChkCurrPos(CM.AlignZ, CM.pRdy) == eCOMP.Same || CM.ChkCurrPos(CM.AlignZ, CM.pRdy) == eCOMP.Minus)) {
                        //LogWR_.DebugPrint(CM.DATA[CM.AlignZ, CM.pRdy].Pos.ToString(), true);
                        if (CMC.Is[CMC.UseMappingCamDoorManual] == (int)eUSE.NotUse) {
                            if (CDO.Is[CDO.MappingCam_ShutterOpen] || !CDO.Is[CDO.MappingCam_ShutterClose]) {
                                C.Mapping.CamShutter(stBIT.Close);
                                LogWR_.DebugPrint("Mapping Cam shutter close !", true);
                            } // 매핑카메라 Z축 대기 위치에 있으면 맵핑 카메라 셔터 CLOSE
                        }
                    }
                }
            }

            if (DATA_.eMCStatus != eMachineStatus.AUTO && DATA_.eMCStatus != eMachineStatus.INITIAL && !DATA_.bMF)
            {
                if (CStr.Is[CStr.ACS_LOSS] == "1" && !CBit.Is[CBit.LossInterface])
                {
                    CBit.Is[CBit.LossInterface] = true;
                    F.GEMStop.INI();
                }
            }

            // 시퀀스 상태 확인 
            if (CBit.Is[CBit.LDPkrMask] != _LDPkrMask) {
                _LDPkrMask = CBit.Is[CBit.LDPkrMask];
                LogWR_.StatePicker(ePk.LD, CBit.Is[CBit.LDPkrMask]);
            }
            if (CBit.Is[CBit.Stage1MappingRun] != _Stage1MappingRun) {
                _Stage1MappingRun = CBit.Is[CBit.Stage1MappingRun];
                LogWR_.StateWorkTableMapping(eTable.Stage1, CBit.Is[CBit.Stage1MappingRun]);
            }
            if (CBit.Is[CBit.Stage2MappingRun] != _Stage2MappingRun) {
                _Stage2MappingRun = CBit.Is[CBit.Stage2MappingRun];
                LogWR_.StateWorkTableMapping(eTable.Stage2, CBit.Is[CBit.Stage2MappingRun]);
            }
            if (CBit.Is[CBit.St1DicingStart] != _St1DicingStart) {
                _St1DicingStart = CBit.Is[CBit.St1DicingStart];
                LogWR_.StateWorkTable(eTable.Stage1, CBit.Is[CBit.St1DicingStart]);
            }
            if (CBit.Is[CBit.St2DicingStart] != _St2DicingStart) {
                _St2DicingStart = CBit.Is[CBit.St2DicingStart];
                LogWR_.StateWorkTable(eTable.Stage2, CBit.Is[CBit.St2DicingStart]);
            }

            if (CBit.Is[CBit.Ch1Sawing] != _Ch1Sawing) {
                _Ch1Sawing = CBit.Is[CBit.Ch1Sawing];
                LogWR_.StateWorkCh(CBit.Is[CBit.St1DicingStart] ? eTable.Stage1 : eTable.Stage2, 0, CBit.Is[CBit.Ch1Sawing]);
            }
            if (CBit.Is[CBit.Ch2Sawing] != _Ch2Sawing) {
                _Ch2Sawing = CBit.Is[CBit.Ch2Sawing];
                LogWR_.StateWorkCh(CBit.Is[CBit.St1DicingStart] ? eTable.Stage1 : eTable.Stage2, 1, CBit.Is[CBit.Ch2Sawing]);
            }

            if (CBit.Is[CBit.CleanWork] != _CleanWork) {
                _CleanWork = CBit.Is[CBit.CleanWork];
                LogWR_.StateClenaer(CBit.Is[CBit.CleanWork]);
            }
            if (CBit.Is[CBit.ULDPkrMask] != _ULDPkrMask) {
                _ULDPkrMask = CBit.Is[CBit.ULDPkrMask];
                LogWR_.StatePicker(ePk.ULD, CBit.Is[CBit.ULDPkrMask]);
            }
            tmrRealTime.Enabled = true;
        }

        private void SPC_Tick(object sender, EventArgs e)
        {
            SPC.Enabled = false;
            lblTime.Text = DateTime.Now.ToString("yy.MM.dd HH:mm:ss");

            DATA_.cSPC.Run();
            if (DATA_.TW_TIME >= CMC.Is[CMC.BlickTime]) {
                DATA_.TW_TIME = 0;
                DATA_.mCheckFlag = !DATA_.mCheckFlag;
            }
            else DATA_.TW_TIME++;

            if (CHK_INVERTER_CNT > 2) { //2초마다 한번씩 검사
                if (CInt.Is[CInt.Sp1ComSendCnt] > CMC.Is[CMC.InverterSendCnt]) CInt.Is[CInt.Sp1ComSendCnt] = 0;
                else CBit.Is[CBit.Sp1COM] = false;
                if (CInt.Is[CInt.Sp2ComSendCnt] > CMC.Is[CMC.InverterSendCnt]) CInt.Is[CInt.Sp2ComSendCnt] = 0;
                else CBit.Is[CBit.Sp2COM] = false;
                CHK_INVERTER_CNT = 0;
            }
            else CHK_INVERTER_CNT += 1;

            if (DATA_.eMCStatus == eMachineStatus.AUTO) {
                CInt.Is[CInt.RunningCout]++;
                if (DATA_.eLoginLevel > eLogLevel.OP && !DATA_.bDRYRUN) {
                    if (CMC.Is[CMC.AutoRunningLoginModeCheckTime] > 0) {
                        if (CInt.Is[CInt.AutoRunOPModeCheckTime] > CMC.Is[CMC.AutoRunningLoginModeCheckTime]) {
                            DATA_.eLoginLevel = eLogLevel.OP;
                            if (DATA_.mDOOR_LOCK) {
                                DATA_.mDOOR_SKIP = false;
                                //도어락해야함
                            }
                            if (CMC.Is[CMC.UseThicknessMEasure] == (int)eUSE.NotUse) FileWR_.WriteMCPara(CMC.UseThicknessMEasure, (int)eUSE.Use);
                            CInt.Is[CInt.AutoRunOPModeCheckTime] = 0;
                        }
                        else CInt.Is[CInt.AutoRunOPModeCheckTime]++;
                    }
                }
                else CInt.Is[CInt.AutoRunOPModeCheckTime] = 0;
            }
            else {
                CInt.Is[CInt.AutoRunOPModeCheckTime] = 0;
                if (!(DATA_.eMCStatus == eMachineStatus.ERRSTOP) || !(DATA_.eMCStatus == eMachineStatus.INITIAL)) {
                    if (F.GEMStop.nSelectNum == 5 && F.GEMStop.nSelectSubNum == 2) {
                        if (CMC.Is[CMC.CheckChipSizeInspectionDelayTime] > 0) {
                            if (CBit.Is[CBit.ChipSizeInspectionStop]) {
                                if (CInt.Is[CInt.ChipSizeInspectionDelayTime] > CMC.Is[CMC.CheckChipSizeInspectionDelayTime]) {
                                    CBit.Is[CBit.ChipSizeInspectionStop] = false;
                                    CW.View(-1, CW.QualityChipSizeInspection);
                                }
                                CInt.Is[CInt.ChipSizeInspectionDelayTime]++;
                            }
                        }
                    } //CHIP SIZE INSPECTION 정지에서 T초 이상 지나면 경고 메세지 !
                }
            }
            TOWER.MTTR();

            //CntSleepMode
            if (CMC.Is[CMC.SleepMode] > 0) {
                if ((DATA_.eMCStatus == eMachineStatus.WAITRUN || DATA_.eMCStatus == eMachineStatus.USERSTOP) && !CBit.Is[CBit.BitSleepMode]) {
                    CInt.Is[CInt.CntSleepMode]++;
                    if (bTowerSleep) {
                        TOWER.Send_LedON();
                        bTowerSleep = false;
                    }
                    if (CInt.Is[CInt.CntSleepMode] > CMC.Is[CMC.SleepMode]) {
                        CBit.Is[CBit.BitSleepMode] = true;
                        TOWER.Send_LedOFF();
                        UTIL_.DELAY(100);
                        LightingController.SetLight(eCamLight.PreAlign1, 0, false, 0);
                        UTIL_.DELAY(100);
                        LightingController.SetLight(eCamLight.PreAlign2, 0, false, 0);
                        UTIL_.DELAY(100);
                        LightingController.SetLight(eCamLight.Mapping_C, 0, false, 0);
                        UTIL_.DELAY(100);
                        LightingController.SetLight(eCamLight.Mapping_S, 0, false, 0);
                        UTIL_.DELAY(100);
                        SUBFRM_.gSM.RD_SM();
                        bTowerSleep = true;
                    }
                }// auto 중 정지 또는 all 홈 중 정지 일 경우 에만.
                else {
                    CBit.Is[CBit.BitSleepMode] = false;
                    CInt.Is[CInt.CntSleepMode] = 0;
                }
            }
            else {
                if (bTowerSleep) {
                    TOWER.Send_LedON();
                    bTowerSleep = false;
                }
                CBit.Is[CBit.BitSleepMode] = false;
                CInt.Is[CInt.CntSleepMode] = 0;
            }

            //run-down 상태 확인 용도!! 26.0120 hk.park  추가!
            if (CMC.Is[CMC.RunDownCheckTime] > 0) {
                if (DEF.eMCStatus == eMachineStatus.AUTO) {
                    if (CMC.Is[CMC.RunDownCheckTime] < CInt.Is[CInt.MonRunDownCnt]) {
                        if (CInt.Is[CInt.OneDay_OutCnt] == CInt.Is[CInt.BeforeCheckOutputCnt]) {
                            lbRunDown.Visible = true;
                            if (!CBit.Is[CBit.WriteRunDownLog]) {
                                string contact = "";
                                if (CBit.Is[CBit.RunContact]) contact = "[Runing Contact]";
                                LogWR_.SaveRunDown("RUN-DOWN STATES !!! " + contact, "");
                                CBit.Is[CBit.WriteRunDownLog] = true;
                            } //로그 1회 남김!
                        }
                        else {
                            CInt.Is[CInt.BeforeCheckOutputCnt] = CInt.Is[CInt.OneDay_OutCnt];
                            CInt.Is[CInt.MonRunDownCnt] = 0;
                        }
                    }
                    else {
                        CInt.Is[CInt.MonRunDownCnt]++;
                        lbRunDown.Visible = false;
                        CBit.Is[CBit.WriteRunDownLog] = false;
                    }
                    lbRunDownInfoCount.Visible = true;
                    lbRunDownInfoCount.Text = CInt.Is[CInt.MonRunDownCnt].ToString() + '\n' + "(" + CInt.Is[CInt.OneDay_OutCnt].ToString() + "/" + CInt.Is[CInt.BeforeCheckOutputCnt].ToString() + ")";
                }
                else {
                    lbRunDown.Visible = false;
                    CBit.Is[CBit.WriteRunDownLog] = false;
                    lbRunDownInfoCount.Text = "";
                    lbRunDownInfoCount.Visible = false;
                    CInt.Is[CInt.MonRunDownCnt] = 0;
                }
            }
            else {
                lbRunDown.Visible = false;
                CBit.Is[CBit.WriteRunDownLog] = false;
                lbRunDownInfoCount.Text = "";
                lbRunDownInfoCount.Visible = false;
                CInt.Is[CInt.MonRunDownCnt] = 0;
            }
            SPC.Enabled = true;
        }
#endregion
    }
}