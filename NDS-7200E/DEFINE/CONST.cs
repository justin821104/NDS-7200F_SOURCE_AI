using LIB_.DEFINE;
using NDS_7200E.FORMS;
using NDS_7200E.FORMS.COMMON;
using NDS_7200E.FORMS.SETUP;
using NDS_7200E.SEQ;
using NDS_7200E.SYSTEM;
using NDS_7200E.VISION;
using Object;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NDS_7200E
{
    #region "프로그램 변수 정의"
    public class DEF : DATA_
    {
        public delegate void procAddMSGEvent(int nThread, string Messgae);
        public static event procAddMSGEvent ProMSGEvent;
        static int msgThread = 0;
        public static void AddMessage(int nThread, string msg) {
            try {
                msgThread = bMF ? T.Manual : nThread;
                ProMSGEvent?.Invoke(msgThread, msg);
            }
            catch (Exception EX) {
                LogWR_.SaveLogException("[BASE] ADD MESSAGE FAIL!" + ETC.NewLine + "THREAD NUMBER = " + nThread.ToString() + " / " + msg, EX);
            }
        }

        public delegate void procAddRepeatNonContactMSGEvent(string Result);
        public static event procAddRepeatNonContactMSGEvent ProNonMSGEvent;
        public static void AddNonContactRepeatResult(string result) {
            try {
                ProNonMSGEvent?.Invoke(result);
            }
            catch (Exception EX) {
                LogWR_.SaveLogException("[BASE] AddNonContactRepeatResult FAIL!", EX);
            }
        }

        public delegate void procEventWarning(int nClick);
        public static event procEventWarning ProWarningEvent;
        public static void SetWarningEvent(eWarResult click) {
            try {
                ProWarningEvent?.Invoke((int)click);
            }
            catch (Exception ex) {
                LogWR_.SaveLogException("[BASE] SetWarningEvent FAIL!", ex);
            }
        } // click : 0=yes / 1=no / 2=ok

        public static double[] Sp1_RepeatNonContactValue = new double[100];
        public static double[] Sp2_RepeatNonContactValue = new double[100];
        public static void IniRepeatNonValue() {
            for (int i = 0; i < Sp1_RepeatNonContactValue.Length; i++) {
                Sp1_RepeatNonContactValue[i] = 0;
                Sp2_RepeatNonContactValue[i] = 0;
            }
        }

        /// <summary> 설비 입고 HISTORY !
        /// ver 1.0 = NDS-7200P 03대 [2017.?]    MOTION 펄스/ML-II AZIN, IO/ANLOG T1) -> VS 2013 -> 배버그 진행  DC23,24,47 호기
        /// ver 2.0 = NDS-7200E 01대 [2021.03]   MOTION ML-III AZIN, IO/ANLOG AZIN 변경 (LOADER/UNLOADER STACKER AND STAGE TH 1/2 AXIS 만 펄스 타입)) -> VS 2019 -> 기존 소스 버리고 새로 진행 HK.PARK -> DC22호기
        /// ver 3.0 = NDS-7200F 02대 [2021.10]   DC52,53호기 MOTION ALL ML-III 변경 [VS 2019]
        /// ver 4.0 = NDS-7200F 08대 [2022.06]   할콘 12.O 단종 버전 업 -> 18.0 -> "HALCON WINDOW <- HALCON ID" -> VS 2019; DC54호기 부터 
        /// ver 4.0 = NDS-7200F 10대 [2022.09] 
        /// ver 4.0 = NDS-7200F 01대 [2023.11]  
        /// ver 5.0 = NDS-7200F 02대 [2025.02]   IMI CAM 기존 카메라 센서 단종 -> OMRON SENTECH CAM로 변경됨 DC74,75호기
        /// ver 5.0 = NDS-7200F 08대 [2025.]
        /// ver 5.0 = NDS-7200F 10대 [2025.]
        /// ver 6.0 = NDS-7200F 02대 [2025.12]   DC96호기 부터 MAPPING CAM - LOW CAM 추가됨!
        /// ver 7.0 = NDS-7200F 04대 [2026.03]   AI ENGINE 추가
        /// </summary> 설비 입고 HISTORY !
        public static string BackUpDate = "";
        public static string MCVersion  = "";
        public static string MCMemo     = "";
        public static void InfoMachine() {
#if _HALCON_12
            MCHalconVer = "HalconID_12.0x86";
#else
            MCHalconVer = "HalconWindow_18.11x86";
#endif
            BackUpDate = "0723.26"; //AI 추가됨 -> ACS RMS ADD. -> ST값 초에서 분으로 수정 -> 상위모니터링 정보에서 ch1/2 스핀들 선택 정보 및 stage 선택 정보 추가.
            MCVersion = PATH_.sDLL + " DICING SAW.CS " + BackUpDate;
            MCMemo = "VER 7.6.7";

            //디버깅 용도 플로그
            DebugChuctNon   = false;
            DebugLDStacker  = false;
            DebugDicing     = false;
            // 나중에 모두 FALSE
        }

        public static void SendDllDefine() {
            for (int i = 0; i < CAI.mREAD_WORD.Length; i++) CAI.mREAD_WORD[i] = new List<uint>();
        }

        public static int DevicePage = -1;
        public static int ManualPage = -1;
        public static int MotorPage = -1;
        public static int OperatorPage = -1;
        public static bool TenKeyOption = false;
        public static dxyzt RstMaching; //얼라인 결과 값

        public static bool ManualRunSlitRepeat = false;

        public static dxyt BufPreAlign; //프리얼라인 옵셋갑 버퍼 (stage 전달용) // 25.1228 HK.PARK - 필요없음 삭제 대기!!! 

        public static dxyzt PreAlign; //프리얼라인 결과값 (옵셋값)
        public static dxy PreAlingPxl; // 프리얼라인 x방향 결과값 (픽셀)
        public static dxyt PreAlign1;
        public static dxy PreAlign1Pxl;
        public static dxyt PreAlign2;
        public static dxy PreAlign2Pxl;
        public static dxyt PreAlignStart;
        public static dxyt PreAlignEnd;
        public static dxyt PreAlignResult;

        public static dxyt GetPreAlign1;
        public static dxyt GetPreAlign2;
        public static double GetPreAlignPos1_Y;
        public static double GetPreAlignPos2_Y;

        public static dxyt TeachingCenter;
        public static dxyt BarCenter;

        public static dxyzt MappingAlign; //맵핑 얼라인 결과값 
        public static dxyt PlacePos; //모니터링
        public static int[] SawDir = new int[2]; // 다이싱 컷팅 방향 (0:UP / 1:DOWN / 2:REPEAT)
        public static void IniSawingDir() {
            SawDir[0] = 0;
            SawDir[1] = 0;
        }

        public static double[] IndexBackUpDataCh1   = new double[10]; // 신축성 백업 데이트 확보 버퍼
        public static double[] IndexBackUpDataCh2   = new double[10]; // 신축성 백업 데이트 확보 버퍼
        public static double IndexAutoSaveMaxCh1;
        public static double IndexAutoSaveMaxCh2;
        public static double IndexAutoSaveMinCh1;
        public static double IndexAutoSaveMinCh2;
        public static double IndexAutoSaveAveCh1;
        public static double IndexAutoSaveAveCh2;
        public static double IndexMinCh1;
        public static double IndexMaxCh1;
        public static double IndexMinCh2;
        public static double IndexMaxCh2;

        public static void IniIndexBackUpData() {
            CInt.Is[CInt.IndexAutoSaveBackUpDataCnt] = 0;
            IndexAutoSaveMaxCh1 = 0;
            IndexAutoSaveMaxCh2 = 0;
            IndexAutoSaveMinCh1 = 0;
            IndexAutoSaveMinCh2 = 0;
            IndexAutoSaveAveCh1 = 0;
            IndexAutoSaveAveCh2 = 0;
            IndexMinCh1         = 0;
            IndexMaxCh1         = 0;
            IndexMinCh2         = 0;
            IndexMaxCh2         = 0;
            for (int n = 0; n < IndexBackUpDataCh1.Length; n++) {
                IndexBackUpDataCh1[n] = 0;
                IndexBackUpDataCh2[n] = 0;
            }
        }
        public static void SetIndexBackupData() {
            IniIndexBackUpData();
            FileWR_.WR_MDLPara(CMD.AutoElasticityMinusLimit, CMD.Is[CMD.ElasticityMinusLimit]);
            FileWR_.WR_MDLPara(CMD.AutoElasticityPlusLimit, CMD.Is[CMD.ElasticityPlusLimit]);
            FileWR_.WR_MDLPara(CMD.AutoElasticityMinusLimitCh2, CMD.Is[CMD.ElasticityMinusLimit]);
            FileWR_.WR_MDLPara(CMD.AutoElasticityPlusLimitCh2, CMD.Is[CMD.ElasticityPlusLimit]);
            CBit.Is[CBit.IndexAutoSaveMode] = true;
        }

        public static bool CreateClass()
        {
            bool bRtn = WRAP_.MOTION_INIALIZE();

            UTIL_.RUN_THREAD(ref mcTH[T.Cam], C.Cam.Run);
            UTIL_.RUN_THREAD(ref mcTH[T.Manual], C.MANUAL.Run);
            UTIL_.RUN_THREAD(ref mcTH[T.ManualRepeat], C.MANUAL_REPEAT.Run);
            UTIL_.RUN_THREAD(ref mcTH[T.Op], C.MCOperation.Run);
            UTIL_.RUN_THREAD(ref mcTH[T.OpSub], C.OPSub.Run);

            UTIL_.RUN_THREAD(ref mcTH[T.RearCheck], C.RearCheck.Run);
            UTIL_.RUN_THREAD(ref mcTH[T.Motion], C.MotionStatus.RUN);
            UTIL_.RUN_THREAD(ref mcTH[T.Homming], C.HommingStatus.RUN);
            UTIL_.RUN_THREAD(ref mcTH[T.IO], C.IOStatus.RUN);
            UTIL_.RUN_THREAD(ref mcTH[T.Analog], C.AnalogStatus.RUN);
            UTIL_.RUN_THREAD(ref mcTH[T.Warnning], C.WarnHandler.Run);

            UTIL_.RUN_THREAD(ref mcTH[T.CleanerSub], C.CleanerSub.RUN);
            UTIL_.RUN_THREAD(ref mcTH[T.Stage1Sub], C.Stage1Sub.RUN);
            UTIL_.RUN_THREAD(ref mcTH[T.Stage2Sub], C.Stage2Sub.RUN);

            IniThreadLog();
            return bRtn;
        }

        //나중에 검증 끝나면 SaveToolUse, LoadToolUse 삭제!!!  26.0212 HK.PARK
        public static void SaveToolUse()
        {
            string s = BLADE_.UseLength[(int)eSpindle.Sp1].ToString() + ",";
            s += BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000") + ",";
            s += BLADE_.UseCnt[(int)eSpindle.Sp1].ToString() + ",";
            s += BLADE_.UseLength[(int)eSpindle.Sp2].ToString() + ",";
            s += BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000") + ",";
            s += BLADE_.UseCnt[(int)eSpindle.Sp2].ToString() + ",";
            s += CInt.Is[CInt.ChuckContactCnt1].ToString() + ",";
            s += CInt.Is[CInt.ChuckContactCnt2].ToString() + ",";

            s += BLADE_.NonStatus[(int)eSpindle.Sp1].ToString() + ",";
            s += BLADE_.NonStatus[(int)eSpindle.Sp2].ToString() + ",";

            // 스핀들1 척-콘텍 후 논-콘텍 후 논-콘택 결과 
            s += CDbl.Is[CDbl.Sp1St1ChuckNon_NonResult].ToString() + ",";
            s += CDbl.Is[CDbl.Sp2St1ChuckNon_NonResult].ToString() + ",";
            s += CDbl.Is[CDbl.Sp1St2ChuckNon_NonResult].ToString() + ",";
            s += CDbl.Is[CDbl.Sp2St2ChuckNon_NonResult].ToString() + ",";

            s += CDbl.Is[CDbl.Sp1St1ChuckNon_ChuckResult].ToString() + ",";
            s += CDbl.Is[CDbl.Sp2St1ChuckNon_ChuckResult].ToString() + ",";
            s += CDbl.Is[CDbl.Sp1St2ChuckNon_ChuckResult].ToString() + ",";
            s += CDbl.Is[CDbl.Sp2St2ChuckNon_ChuckResult].ToString() + ",";

            s += CDbl.Is[CDbl.Sp1RunAutoDnPitch].ToString() + ",";
            s += CDbl.Is[CDbl.Sp2RunAutoDnPitch].ToString() + ",";

            s += CDbl.Is[CDbl.MileafeSP1Cnt].ToString() + ",";
            s += CDbl.Is[CDbl.MileafeSp1Length].ToString() + ",";
            s += CDbl.Is[CDbl.MileafeSP2Cnt].ToString() + ",";
            s += CDbl.Is[CDbl.MileafeSp2Length].ToString() + ",";

            s += BLADE_.SP1ChuckStatus[(int)eTable.Stage1].ToString() + ",";
            s += BLADE_.SP1ChuckStatus[(int)eTable.Stage2].ToString() + ",";

            s += BLADE_.SP2ChuckStatus[(int)eTable.Stage1].ToString() + ",";
            s += BLADE_.SP2ChuckStatus[(int)eTable.Stage2].ToString() + ",";

            if (s.Length <= 27) return;
            try { FILE_.WR_File(PATH_.ToolUseDATA, s, false); }
            catch (Exception Exp) { LogWR_.SaveLogException("modCONST->SaveTOOLUSE", Exp); }
        }
        public static void LoadToolUse()
        {
            try
            {
                string[] s = File.ReadAllText(PATH_.ToolUseDATA).Split(',');
                int Count = s.Length;
                BLADE_.UseLength[(int)eSpindle.Sp1] = double.Parse(s[0]);
                BLADE_.UseExposure[(int)eSpindle.Sp1] = double.Parse(s[1]);
                BLADE_.UseCnt[(int)eSpindle.Sp1] = int.Parse(s[2]);
                BLADE_.UseLength[(int)eSpindle.Sp2] = double.Parse(s[3]);
                BLADE_.UseExposure[(int)eSpindle.Sp2] = double.Parse(s[4]);
                BLADE_.UseCnt[(int)eSpindle.Sp2] = int.Parse(s[5]);
                CInt.Is[CInt.ChuckContactCnt1] = int.Parse(s[6]);
                CInt.Is[CInt.ChuckContactCnt2] = int.Parse(s[7]);
                BLADE_.NonStatus[(int)eSpindle.Sp1] = int.Parse(s[8]);
                BLADE_.NonStatus[(int)eSpindle.Sp2] = int.Parse(s[9]);

                // 스핀들1 척-콘텍 후 논-콘텍 후 논-콘택 결과 
                CDbl.Is[CDbl.Sp1St1ChuckNon_NonResult] = double.Parse(s[10]);
                CDbl.Is[CDbl.Sp2St1ChuckNon_NonResult] = double.Parse(s[11]);
                CDbl.Is[CDbl.Sp1St2ChuckNon_NonResult] = double.Parse(s[12]);
                CDbl.Is[CDbl.Sp2St2ChuckNon_NonResult] = double.Parse(s[13]);
                CDbl.Is[CDbl.Sp1St1ChuckNon_ChuckResult] = double.Parse(s[14]);
                CDbl.Is[CDbl.Sp2St1ChuckNon_ChuckResult] = double.Parse(s[15]);
                CDbl.Is[CDbl.Sp1St2ChuckNon_ChuckResult] = double.Parse(s[16]);
                CDbl.Is[CDbl.Sp2St2ChuckNon_ChuckResult] = double.Parse(s[17]);
                CDbl.Is[CDbl.Sp1RunAutoDnPitch] = double.Parse(s[18]);
                CDbl.Is[CDbl.Sp2RunAutoDnPitch] = double.Parse(s[19]);
                CDbl.Is[CDbl.MileafeSP1Cnt] = double.Parse(s[20]);
                CDbl.Is[CDbl.MileafeSp1Length] = double.Parse(s[21]);
                CDbl.Is[CDbl.MileafeSP2Cnt] = double.Parse(s[22]);
                CDbl.Is[CDbl.MileafeSp2Length] = double.Parse(s[23]);
                BLADE_.SP1ChuckStatus[(int)eTable.Stage1] = int.Parse(s[24]);
                BLADE_.SP1ChuckStatus[(int)eTable.Stage2] = int.Parse(s[25]);
                BLADE_.SP2ChuckStatus[(int)eTable.Stage1] = int.Parse(s[26]);
                BLADE_.SP2ChuckStatus[(int)eTable.Stage2] = int.Parse(s[27]);
            }
            catch (Exception Exp)
            {
                LogWR_.SaveLogException("modCONST->LoadTOOLUSE", Exp);
                MessageBox.Show("READ ANALOG LABEL FAIL !" + ETC.NewLine + Exp.ToString());
            }
        }

        public static void IncCount_Input(int thread)
        {
            CInt.Is[CInt.OneDay_InCnt]++;
            CInt.Is[CInt.InCnt] += 1;
            LOT.ResetInfo(thread);
            LOT.Info[thread].Index = CInt.Is[CInt.InCnt];
        }
        public static void IncCount_Output()
        {
            CInt.Is[CInt.OneDay_OutCnt]++;
            CInt.Is[CInt.OutCnt] += 1;

            LogWR_.SaveUnloadingInfo( CInt.Is[CInt.OneDay_OutCnt].ToString(), "");
            if (TactTime.iDay != DateTime.Now.Day) CInt.Is[CInt.OutCnt] = 0; // 날짜 바뀜 배출개수 0으로~
            TactTime.iDay = DateTime.Now.Day;
        }

        public static bool GetBladeUseCycle(ref string Message)
        {
            bool bSP1 = false, bSP2 = false;
            double Sp1OD, Sp2OD;
            double FlangeOD = CMC.Is[CMC.StanderdSindleMountOD] == 0 ? 49.5 : 46.8;
            string[] sSpec = BLADE_.Data[(int)eSpindle.Sp1].Barcode.Split(' ');
            if (sSpec.Length < 1)
            {
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들1 블레이드 바코드 등록이 안되어 있습니다.!";
                else Message = "Blade barcode not registered. (spindle1)";
                return false;
            }
            string[] sData = sSpec[sSpec.Length - 1].Split('x');
            if (sData.Length == 1)
            {
                sData = sSpec[sSpec.Length - 1].Split('X');
            }
            if (sData.Length < 1)
            {
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들1 블레이드 바코드 값 등록이 잘못 되어 있습니다.!";
                else Message = "Invalid blade spec registration. (spindle1)";
                return false;
            }
            try
            {
                Sp1OD = double.Parse(sData[0]);
            }
            catch (Exception exp)
            {
                MessageBox.Show("스핀들1 블레이드 OD 값 리딩 실패 (블레이드 바코드 이상함)" + ETC.NewLine + "Blade OD reading fail." + ETC.NewLine + exp.Message);
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들1 블레이드 OD 값 리딩 실패 (블레이드 바코드 이상함)";
                else Message = "Blade OD reading fail.";
                return false;
            }

            sSpec = BLADE_.Data[(int)eSpindle.Sp2].Barcode.Split(' ');
            if (sSpec.Length < 1)
            {
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들2 블레이드 바코드 등록이 안되어 있습니다.!";
                else Message = "Blade barcode not registered. (spindle2)";
                return false;
            }
            sData = sSpec[sSpec.Length - 1].Split('x');
            if (sData.Length == 1) sData = sSpec[sSpec.Length - 1].Split('X');
            if (sData.Length < 1)
            {
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들2 블레이드 바코드 값 등록이 잘못 되어 있습니다.!";
                else Message = "Invalid blade spec registration. (spindle2)";
                return false;
            }
            try
            {
                Sp2OD = double.Parse(sData[0]);
            }
            catch (Exception exp)
            {
                MessageBox.Show("스핀들2 블레이드 OD 값 리딩 실패 (블레이드 바코드 이상함)" + ETC.NewLine + "Blade OD reading fail." + ETC.NewLine + exp.Message);
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들2 블레이드 OD 값 리딩 실패 (블레이드 바코드 이상함)";
                else Message = "Blade OD reading fail.";
                return false;
            }

            //flange od는 왜 확인 안하지?? 추후 확인 필요~~~!!
            for (int x = 0; x < BLADE_.AllUseCycle.Length; x++)
            {
                if (BLADE_.AllUseCycle[x].Model == RecipeMode)
                {
                    if (Sp1OD == BLADE_.AllUseCycle[x].BladeOD)
                    {
                        if (FlangeOD == BLADE_.AllUseCycle[x].FlangeOD)
                        {
                            BLADE_.UseCycle[(int)eSpindle.Sp1] = BLADE_.AllUseCycle[x];
                            for (int n = 0; n < BLADE_.BladeUseCycleTitle.Length - 3; n++)
                            {
                                if (RecipeThickness == BLADE_.BladeUseCycleTitle[n + 3])
                                {
                                    BLADE_.GetThickness[(int)eSpindle.Sp1] = BLADE_.UseCycle[(int)eSpindle.Sp1].BarThickness[n];
                                    bSP1 = true;
                                    break;
                                }
                            }
                        }
                    }
                    if (Sp2OD == BLADE_.AllUseCycle[x].BladeOD)
                    {
                        if (FlangeOD == BLADE_.AllUseCycle[x].FlangeOD)
                        {
                            BLADE_.UseCycle[(int)eSpindle.Sp2] = BLADE_.AllUseCycle[x];
                            for (int n = 0; n < BLADE_.BladeUseCycleTitle.Length - 3; n++)
                            {
                                if (RecipeThickness == BLADE_.BladeUseCycleTitle[n + 3])
                                {
                                    BLADE_.GetThickness[(int)eSpindle.Sp2] = BLADE_.UseCycle[(int)eSpindle.Sp2].BarThickness[n];
                                    bSP2 = true;
                                    break;
                                }
                            }
                        }
                    }
                    if (bSP1 && bSP2) return true;
                }
            }
            if (!bSP1 && bSP2)
            {
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들1번 블레이드 사용 주기 항목에 해당 소재 두께 정보 존재 하지 않습니다..!";
                else Message = "[SPINDLE1] BAR THICKNESS INFORMATION DOES NOT EXIST IN THE BLADE USE INFORMATION LIST !";
            }
            else if (bSP1 && !bSP2)
            {
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들2번 블레이드 사용 주기 항목에 해당 소재 두께 정보 존재 하지 않습니다..!";
                else Message = "[SPINDLE2] BAR THICKNESS INFORMATION DOES NOT EXIST IN THE BLADE USE INFORMATION LIST !";
            }
            else
            {
                if (MCLanguage == (int)eLanguage.Korea) Message = "스핀들1/2번 블레이드 사용 주기 항목에 해당 소재 두께 정보 존재 하지 않습니다..!";
                else Message = "[SPINDLE1/2] BAR THICKNESS INFORMATION DOES NOT EXIST IN THE BLADE USE INFORMATION LIST !";
            }
            return false;
        }

        public static void PreAlignStandardRoi() {
            int cam_half_pixel_w = (int)(CMC.Is[CMC.PreAlignCamPixelX] / 2);
            int cam_half_pixel_h = (int)(CMC.Is[CMC.PreAlignCamPixelY] / 2);

            //double barSize_x = (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) ? SmallBarX : LargeBarX;
            double barSize_y = (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) ? SmallBarY : LargeBarY;

            int bar_half_pixel_w = (int)((barSize_y / 2) / CMC.Is[CMC.PreAlignCamResolutionX]);
            //int bar_half_pixel_h = (int)((barSize_x / 2) / CMC.Is[CMC.PreAlignCamResolutionY]);

            //int barCenter_pixel_w = (int)(cam_half_pixel_w + CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX]);
            int barcenter_pixel_h = cam_half_pixel_h;

            int bar_w = (int)CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX] - bar_half_pixel_w;
            int barEnd_w = cam_half_pixel_w + bar_w;

            CDbl.Is[CDbl.PreAlignStandardOffsetX] = /*barCenter_pixel_w -*/ barEnd_w;
            CDbl.Is[CDbl.PreAlignStandardOffsetY] = barcenter_pixel_h;
        }

        //각도계산
        public static double GetAngle(dxy dxyStart, dxy dxyEnd) {
            double dLenX = Math.Abs(dxyEnd.x - dxyStart.x);
            double dLenY = Math.Abs(dxyEnd.y - dxyStart.y);

            double dY, dX;
            double dA = 0;

            if (dLenX > dLenY) {
                //X가 장변
                if (dxyStart.x < dxyEnd.x) {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyEnd.x - dxyStart.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                }
                else {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyStart.x - dxyEnd.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                    dA *= -1;
                }
            }
            else if (dLenX < dLenY) {
                //Y가 장변
                if (dxyStart.y < dxyEnd.y) {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyEnd.x - dxyStart.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                    dA -= 90;
                }
                else {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyEnd.x - dxyStart.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                    dA = -90 - dA;
                    dA *= -1;
                }
            }
            return dA;
        }
        //거리계산
        public static double GetDistance(dxy ptStart, dxy ptEnd) {
            double dDist = Math.Sqrt(
                                ((ptEnd.x - ptStart.x) * (ptEnd.x - ptStart.x)) +
                                ((ptEnd.y - ptStart.y) * (ptEnd.y - ptStart.y))
                             );
            return dDist;
        }
        // 
        public static void RefStage(eTable stage, ref dxy dxyPkgSize, ref double dPkgTeachY, ref double dTeachAngle, ref dxy dxyPkgTeachCenterRotateDeg) {
            dxyPkgSize.x = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? SmallBarY : LargeBarY; //x 가로 
            dxyPkgSize.y = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? SmallBarX : LargeBarX; //y 세로

            dPkgTeachY = CM.DATA[CM.AlignY, CM.pCenterPreCam].Pos;

            dxy dxyTeachEdge1 = new dxy {
                x = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? CMC.Is[CMC.PreAlignOffset_SX1[(int)stage]] : CMC.Is[CMC.PreAlignOffset_LX1[(int)stage]],
                y = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? CMC.Is[CMC.PreAlignOffset_SY1[(int)stage]] : CMC.Is[CMC.PreAlignOffset_LY1[(int)stage]]
            };

            dxy dxyTeachEdge2 = new dxy {
                x = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? CMC.Is[CMC.PreAlignOffset_SX2[(int)stage]] : CMC.Is[CMC.PreAlignOffset_LX2[(int)stage]],
                y = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? CMC.Is[CMC.PreAlignOffset_SY2[(int)stage]] : CMC.Is[CMC.PreAlignOffset_LY2[(int)stage]]
            };

            //티칭 시 찾은 Edge Offset에 모터좌표계를 대입한다. X는 모터가 없으니 화면중심을 0 으로 한다.  
            dxy dxyTeachMotor1 = new dxy {
                x = 0 + dxyTeachEdge1.x,
                y = dPkgTeachY - (dxyPkgSize.y / 2) + dxyTeachEdge1.y
            };
            dxy dxyTeachMotor2 = new dxy {
                x = 0 + dxyTeachEdge2.x,
                y = dPkgTeachY + (dxyPkgSize.y / 2) + dxyTeachEdge2.y
            };

            //거리 계산
            double dTeachDistY = GetDistance(dxyTeachMotor1, dxyTeachMotor2);
            //시계방향이 + 각도기준
            dTeachAngle = GetAngle(dxyTeachMotor1, dxyTeachMotor2);

            //티칭Edge 1번 모터좌표를 기준으로 자재의 중심 계산, 먼저 회전 안된 중심위치      
            dxy dxyPkgTeachCenterZeroDeg = new dxy {
                x = dxyTeachMotor1.x + (dxyPkgSize.x / 2), //X방향은 카메라로 볼수 없으므로 설정한 자재사이즈 이용
                y = dxyTeachMotor1.y + (dTeachDistY / 2) // 카메라로 측정한  Y 방향 길이로 적용
            };

            //각도를 적용하여 0도기준의 중심이 회전 후 변화된 위치를 계산
            //* 이 중심이 새로운자재 투입 시 Reference가 되는 중요한 값!!   
            dxyPkgTeachCenterRotateDeg = GetRotateTranslateXy(dxyTeachMotor1, dxyPkgTeachCenterZeroDeg, dxyTeachMotor1, dTeachAngle);

            TeachingCenter.x = dxyPkgTeachCenterRotateDeg.x;
            TeachingCenter.y = dxyPkgTeachCenterRotateDeg.y;
            TeachingCenter.t = dTeachAngle;
        }
        /// <summary>
        /// 티칭된 유닛의 중심과 Target을 입력받고, 새로운 자재의 중심을 입력받아 새로운 자재의 Target 위치를 구한다.
        /// 중심위치(Pivot)를 구하여 계산해야한다.
        /// </summary>
        /// <param name="dxyTeachCenter"></param>
        /// <param name="dxyTeachTarget"></param>
        /// <param name="dxyNewCenter"></param>
        /// <param name="deg"></param>
        /// <returns></returns>
        public static dxy GetRotateTranslateXy(dxy dxyTeachCenter, dxy dxyTeachTarget, dxy dxyNewCenter, double deg) {
            // 기존 자재 중심
            double oldCenterX = dxyTeachCenter.x;
            double oldCenterY = dxyTeachCenter.y;

            // 기존 유닛 위치
            double unitX = dxyTeachTarget.x;
            double unitY = dxyTeachTarget.y;

            // 새로운 자재 중심
            double newCenterX = dxyNewCenter.x;
            double newCenterY = dxyNewCenter.y;

            // 회전 각도 (도 -> 라디안)
            double angleDeg = deg;
            double angleRad = angleDeg * Math.PI / 180.0;

            // 기존 유닛의 상대 좌표 (자재 기준)
            double relativeX = unitX - oldCenterX;
            double relativeY = unitY - oldCenterY;

            // 회전 적용 (시계 방향 = 음수)
            double rotatedX = relativeX * Math.Cos(angleRad) - relativeY * Math.Sin(angleRad);
            double rotatedY = relativeX * Math.Sin(angleRad) + relativeY * Math.Cos(angleRad);

            // 새 자재 중심 기준 유닛 위치
            double newUnitX = newCenterX + rotatedX;
            double newUnitY = newCenterY + rotatedY;

            return new dxy(newUnitX, newUnitY);
        }

        public static void GetPkgCal(eTable stage) {
            dxy dxyNewEdge1 = new dxy {
                x = GetPreAlign1.x,
                y = GetPreAlign1.y
            };

            dxy dxyNewEdge2 = new dxy {
                x = GetPreAlign2.x,
                y = GetPreAlign2.y
            };

            //ref 정보 가져오기
            dxy dxyPkgSize = new dxy();
            double dPkgTeachY = 0, dTeachAngle = 0;
            dxy dxyPkgTeachCenterRotateDeg = new dxy();
            RefStage(stage, ref dxyPkgSize, ref dPkgTeachY, ref dTeachAngle, ref dxyPkgTeachCenterRotateDeg);

            //티칭 시 찾은 Edge Offset에 모터좌표계를 대입한다. X는 모터가 없으니 화면중심을 0 으로 한다.  
            dxy dxyNewMotor1 = new dxy {
                x = 0 + dxyNewEdge1.x,
                y = dxyNewMotor1.y = dPkgTeachY - (dxyPkgSize.y / 2) + dxyNewEdge1.y
            };
            dxy dxyNewMotor2 = new dxy {
                x = 0 + dxyNewEdge2.x,
                y = dPkgTeachY + (dxyPkgSize.y / 2) + dxyNewEdge2.y
            };

            //거리계산
            double dNewDistY = GetDistance(dxyNewMotor1, dxyNewMotor2);
            //시계방향이 + 각도기준
            double dNewAngle = GetAngle(dxyNewMotor1, dxyNewMotor2);

            //새로운자재 Edge 1번 모터좌표를 기준으로 자재의 중심 계산, 먼저 회전 안된 중심위치 
            dxy dxyPkgNewCenterZeroDeg = new dxy {
                x = dxyNewMotor1.x + (dxyPkgSize.x / 2), //X방향은 카메라로 볼수 없으므로 설정한 자재사이즈 이용
                y = dxyNewMotor1.y + (dNewDistY / 2) // 카메라로 측정한  Y 방향 길이로 적용
            };

            //각도를 적용하여 0도기준의 중심이 회전 후 변화된 위치를 계산      
            dxy dxyPkgNewCenterRotateDeg = new dxy();
            dxyPkgNewCenterRotateDeg = GetRotateTranslateXy(dxyNewMotor1, dxyPkgNewCenterZeroDeg, dxyNewMotor1, dNewAngle);
            BarCenter.x = dxyPkgNewCenterRotateDeg.x;
            BarCenter.y = dxyPkgNewCenterRotateDeg.y;
            BarCenter.t = dNewAngle;

            double dFinalAngle = dTeachAngle - dNewAngle;
            dxy dxyFinalAlign = new dxy();
            dxyFinalAlign = GetRotateTranslateXy(dxyPkgTeachCenterRotateDeg, dxyPkgTeachCenterRotateDeg, dxyPkgNewCenterRotateDeg, dFinalAngle);

            dxy dxyOffset;
            dxyOffset.x = dxyPkgTeachCenterRotateDeg.x - dxyPkgNewCenterRotateDeg.x;
            dxyOffset.y = dxyPkgTeachCenterRotateDeg.y - dxyPkgNewCenterRotateDeg.y;
            LogWR_.DebugPrint("First Pre-align value x/y/t : " + dxyOffset.x.ToString() + "/" + dxyOffset.y.ToString() + "/" + dFinalAngle.ToString());

            dxyt ResultOffset;
            ResultOffset.x = dxyOffset.x;
            ResultOffset.y = dxyOffset.y * -1;
            ResultOffset.t = dFinalAngle * -1;

            // 기구 옵셋 적용! 
            ResultOffset.x += CMC.Is[CMC.PreAlignMCOffsetX[(int)stage]];
            ResultOffset.y += CMC.Is[CMC.PreAlignMCOffsetY[(int)stage]];

            // stage x는 소프트 리미트 값보다 작으면 소프트 리미트값까지만 이송함.
            double ccwX_Limit = (CM.DATA[CM.StageX[(int)stage], CM.pLoadingUnloading].Pos - CM.SoftData[CM.StageX[(int)stage]].CcwSoftLimit) * -1;
            if (ResultOffset.x <= ccwX_Limit) {
                ResultOffset.x = ccwX_Limit + 0.05;
            }
            if (CMC.Is[CMC.PreAlignOffsetX_PLimit] != 0) {
                if (ResultOffset.x > CMC.Is[CMC.PreAlignOffsetX_PLimit]) ResultOffset.x = CMC.Is[CMC.PreAlignOffsetX_PLimit];
            } 
            if (CMC.Is[CMC.PreAlignOffsetY_PLimit] != 0) {
                if (ResultOffset.y > CMC.Is[CMC.PreAlignOffsetY_PLimit]) ResultOffset.y = CMC.Is[CMC.PreAlignOffsetY_PLimit];
            }
            if (CMC.Is[CMC.PreAlignOffsetY_MLimit] != 0) {
                if (ResultOffset.y < -CMC.Is[CMC.PreAlignOffsetY_MLimit]) ResultOffset.y = -CMC.Is[CMC.PreAlignOffsetY_MLimit];
            } 
            if (CMC.Is[CMC.PreAlignOffsetT_Limit] != 0) {
                if (Math.Abs(ResultOffset.t) > CMC.Is[CMC.PreAlignOffsetT_Limit]) {
                    if (ResultOffset.t > 0) ResultOffset.t = CMC.Is[CMC.PreAlignOffsetT_Limit];
                    if (ResultOffset.t < 0) ResultOffset.t = -CMC.Is[CMC.PreAlignOffsetT_Limit];
                }
            }
            PreAlignResult.x = ResultOffset.x;
            PreAlignResult.y = ResultOffset.y;
            PreAlignResult.t = ResultOffset.t;
        }

        #region "COMMON GLOBAL VARIABLE's"
        // 매뉴얼동작에 사용할 임시 라벨 및 버튼
        static public Label manuallbSW = new Label();
        static public Button manualbtSW = new Button();
        static public Color manualBackColor = new Color();

        static public RefAxis dXYTZRefPos = new RefAxis();
        public static void Init_G_Vars()
        { //초기화가 필요한 전역 변수 최초 초기화
            dXYTZRefPos.X = 0;
            dXYTZRefPos.T = 0;
            dXYTZRefPos.Y1 = 0;
            dXYTZRefPos.Y2 = 0;
            dXYTZRefPos.Z1 = 0;
            dXYTZRefPos.Z2 = 0;
            dXYTZRefPos.X1 = 0;
            dXYTZRefPos.X2 = 0;
            dXYTZRefPos.T1 = 0;
            dXYTZRefPos.T2 = 0;
        }
        #endregion "COMMON GLOBAL VARIABLE's"

        public static void ReadName() {
            T.Label();
            CStr.Label();
            CInt.Label();
            CDbl.Label();
            CBit.Label();

            FileWR_.Read_AnalogLabel();
            FileWR_.ReadWaterLabel();
            FileWR_.Read_InputLabel();
            FileWR_.Read_OutputLabel();
            FileWR_.Read_MachineParaLabel();
            FileWR_.Read_ModelParaLabel();
            FileWR_.Read_MotorLabel();
            FileWR_.Read_PostionLabel();
            FileWR_.LabelDEFINE_MOTION_ERR();
            FileWR_.Read_ErrorLabel();
            FileWR_.Read_InterlockErrorLabel();
            FileWR_.RD_USER();

            BLADE_.LoadToolUseInfo(); // -> //LoadToolUse(); => CONST.cs
            FileWR_.Read_LoginPassword();
            FileWR_.Read_TowerLamp();
            FileWR_.Read_MaxAnalog();
            FileWR_.Read_Analog();
            FileWR_.Read_MaxWater();
            FileWR_.Read_Water();
            FileWR_.Read_MachinePara();
            FileWR_.Read_SoftLimit();
            FileWR_.Read_InfoIO();
            FileWR_.Read_BladeLabel();
            FileWR_.READ_MSDC();

            FDC.Label();
        }
    }
    #endregion "프로그램 변수 정의"

    public class F
    {
        // COMMON MMI
        public static Confirm gConf = new Confirm();
        static public FRMBladeChange BladeChange = new FRMBladeChange();
        static public FRMDoorOpen DoorOpenScreen = new FRMDoorOpen();
        static public FRMSecsGem SecsGem = new FRMSecsGem();
        public static FrmSensor SENSOR = new FrmSensor();
        static public FRMGEMStop GEMStop = new FRMGEMStop();
        public static FrmMSDN MSDN = new FrmMSDN();
        // MACHINE MMI
        static public FRMAuto Auto = new FRMAuto();
        static public FRMDevice Device = new FRMDevice();
        static public FRMMain MAIN = new FRMMain();
        static public FRMManual Manual = new FRMManual();
        static public FRMMTTeaching MT = new FRMMTTeaching();
        static public FRMOperator Operator = new FRMOperator();
        static public FRMSetting Setting = new FRMSetting();
        static public FrmCalibration2D Calibration2D = new FrmCalibration2D();
    }

    public class C
    {
        //SYSTEM
        public static CCAM Cam = new CCAM();
        static public CMANUAL MANUAL = new CMANUAL();
        static public CMANUAL_REPEAT MANUAL_REPEAT = new CMANUAL_REPEAT();
        static public COperation MCOperation = new COperation();
        static public CMcOperation_Sub OPSub = new CMcOperation_Sub();
        static public CWarnning WarnHandler = new CWarnning();
        static public MOTION_STATUS MotionStatus = new MOTION_STATUS();
        static public HOMMING_STATUS HommingStatus = new HOMMING_STATUS();
        static public IO_STATUS IOStatus = new IO_STATUS();
        static public ANALOG_STATUS AnalogStatus = new ANALOG_STATUS();
        static public CRearCheck RearCheck = new CRearCheck();
        //SEQ
        static public CCleaner Cleaner = new CCleaner();
        static public CLDPicker LDPicker = new CLDPicker();
        static public CLDStacker LDStacker = new CLDStacker();
        static public CMappingVision Mapping = new CMappingVision();
        static public CStage1 Stage1 = new CStage1();
        static public CStage2 Stage2 = new CStage2();
        static public CULDPicker ULDPicker = new CULDPicker();
        static public CULDStacker ULDStacker = new CULDStacker();
        //SEQ 보조 
        static public CCleaner_Sub CleanerSub = new CCleaner_Sub();
        static public CStage1_Sub Stage1Sub = new CStage1_Sub();
        static public CStage2_Sub Stage2Sub = new CStage2_Sub();
    }

    public class T : DATA_
    {
        //SYSTEM
        public const int Cam = 0;
        public const int Manual = 1;
        public const int ManualRepeat = 2;
        public const int Op = 3; //LogWR_.ACS_RECIPE_CHANGE -> 3으로 사용.
        public const int OpSub = 4;
        public const int RearCheck = 5;
        public const int Motion = 6;
        public const int Homming = 7;
        public const int IO = 8;
        public const int Analog = 9;
        public const int Warnning = 10;
        //SEQUENCE
        public const int Cleaner = 11;

        public const int LDPicker = 13;
        public const int LDStacker = 14;
        public const int Mapping = 15;
        public const int Stage1 = 16;

        public const int Stage2 = 18;

        public const int ULDPicker = 20;
        public const int ULDStacker = 21;
        //SUB
        public const int CleanerSub = 12;
        public const int Stage1Sub = 17;
        public const int Stage2Sub = 19;

        static public void Label()
        {
            thSeqThrad      = new int[] { Cleaner, LDPicker, LDStacker, Mapping, Stage1, Stage2, ULDPicker, ULDStacker };
            thNotSeqThread  = new int[] { Cam, Manual, ManualRepeat, Op, OpSub, RearCheck, Motion, Homming, IO, Analog, Warnning, CleanerSub, Stage1Sub, Stage2Sub }; //mcoperation 확인 하지 말아야하는 쓰레드.

            ThreadName[Cam]             = "Cam";
            ThreadName[Manual]          = "Manual";
            ThreadName[ManualRepeat]    = "ManualRepeat";
            ThreadName[Op]              = "Oper"; //operato r
            ThreadName[OpSub]           = "OperatorSub";
            ThreadName[RearCheck]       = "RearCheck";
            ThreadName[Motion]          = "Motion";
            ThreadName[Homming]         = "Homming";
            ThreadName[IO]              = "IO";
            ThreadName[Analog]          = "Analog";
            ThreadName[Warnning]        = "Warning";

            ThreadName[Cleaner]         = "Cleaner";
            ThreadName[CleanerSub]      = "Spinner";
            ThreadName[LDPicker]        = "LDPkr";
            ThreadName[LDStacker]       = "Load";
            ThreadName[Mapping]         = "Mapping";
            ThreadName[Stage1]          = "Stage1";
            ThreadName[Stage1Sub]       = "Sawing1";
            ThreadName[Stage2]          = "Stage2";
            ThreadName[Stage2Sub]       = "Sawing2";
            ThreadName[ULDPicker]       = "ULDPkr";
            ThreadName[ULDStacker]      = "Unload";
        }
    } //쓰레드 관련 정의
}