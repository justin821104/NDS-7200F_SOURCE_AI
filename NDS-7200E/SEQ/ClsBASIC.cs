using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.VISION;
using Object;
using System;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public class CBASIC : DATA_
    {
        public static dxy GetMapCamStageCenter;
        public static dxy GetSp1CamStageCenter;
        public static dxy GetSp1CamBladeDistance;
        public static dxy GetSp2CamStageCenter;
        public static dxy GetSp2CamBladeDistance;

        static public bool ChkRunMode(int tn)
        {
            if (eMCStatus != eMachineStatus.AUTO && tn != T.Manual && !bMF) return false;
            return true;
        }
        public static void LogClass(int tn, string log, string state, bool bLogSherlock = false) {
            LogWR_.SaveMarsLog(tn, eLogTYPE.PRS, log, state);
            if (bLogSherlock) LogSherlock(tn, log, state);
        }
        public static void LogSherlock(int tn, string log, string state, string data = "-")
        {
            LogWR_.WriteSherlockLog(tn, log, state, data);
        }

        public static void End(int nDELAY)
        {
            if (bMF)
            {
                CDI.Is[CDI.VtStop] = true;
                UTIL_.DELAY(2000);
            }
            UTIL_.DELAY(nDELAY);
        }

        public static bool CheckSawing() {
            if (CBit.Is[CBit.St1DicingStart] || CBit.Is[CBit.St2DicingStart] || CBit.Is[CBit.Sp1NonContactRun] || CBit.Is[CBit.Sp2NonContactRun] || CBit.Is[CBit.Sp1ChuckContactRun] || CBit.Is[CBit.Sp2ChuckContactRun]) {
                return true;
            }
            return false;
        } //다이싱 중이거나 콘텍 중이면 대기!!!

        public static void ChkWarnning(int th, int nWar, string msg)
        {
            CW.View(th, nWar, msg);
            CBit.Is[CBit.DisWarnning] = true;
            UTIL_.DELAY(300);
            TOWER.Send_WARNING(msg);
        }

        public static void ChkWarnningMappingAlign(int th, int nWar, eTable eSt, int g, int c, string msg, bool centerOffsetMark = false, bool lowCam = false)
        {
            CBit.Is[CBit.OptionPatternMatchNotRepeat] = false;
            CW.View(th, nWar, CM.StageX[(int)eSt], g, c, centerOffsetMark, lowCam);
            CBit.Is[CBit.DisWarnning] = true;
            UTIL_.DELAY(300);
            TOWER.Send_WARNING(msg);
        }
        public static void ChkWarnning(string msg)
        {
            CBit.Is[CBit.DisWarnning] = true;
            UTIL_.DELAY(300);
            TOWER.Send_WARNING(msg);
        }
        public static void ChkWarnningReset()
        {
            CBit.Is[CBit.DisWarnning] = false;
            if (CBit.Is[CBit.DisSampleInspection]) TOWER.Send_SampleInspection("SAMPLE INSPECTION");
            if (CBit.Is[CBit.DisBladeLife]) TOWER.Send_WARNING("Blade Life Err");
        }

        public static void ChangeState_Run(int nMMI_COLOR)
        {
            try
            {
                MMI.handle = MMI.FindWindow("RemoteMV Client NEON", null);
                if (MMI.handle == IntPtr.Zero) return;
                MMI.PostMessage(MMI.handle, MMI.WM_USER_NEONTECH, 0x12347, nMMI_COLOR);
                MMI.handle = IntPtr.Zero;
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
                LogWR_.SaveLogException("mcBASIC->ChangeState_Run", ex);
            }
        }

        public static bool ChkFrameDoor()
        {
            if (CDI.Is[CDI.FRAME_DOOR_CLOSE_1] && CDI.Is[CDI.FRAME_DOOR_CLOSE_2] && CDI.Is[CDI.FRAME_DOOR_CLOSE_3] && CDI.Is[CDI.FRAME_DOOR_CLOSE_4] && CDI.Is[CDI.FRAME_DOOR_CLOSE_5] && CDI.Is[CDI.FRAME_DOOR_CLOSE_6] && CDI.Is[CDI.FRAME_DOOR_CLOSE_7])
            {
                return true;
            }
            return false;
        }

        #region "SYSTEM FUNCTION's"


        public static bool AllVac(bool bFlag) {
            C.LDPicker.Vacuum(bFlag, false);
            StageVac((int)eTable.Stage1, bFlag, false);
            StageVac((int)eTable.Stage2, bFlag, false);
            C.Cleaner.Vacuum(bFlag, false);
            if (!C.ULDPicker.Vac(bFlag, false)) return false;
            UTIL_.DELAY(2000);
            return true;
        }

        public static bool DressingState()
        {
            if (bDressingMode)
            {
                int nCNT = 0;
                for (int i = 0; i < DRESSING_.Data.Total; i++)
                {
                    nCNT += DRESSING_.Data.Count[i];
                    if (nCNT <= CInt.Is[CInt.DressingCurCnt]) { }
                    else
                    {
                        if (nCNT >= CInt.Is[CInt.DressingCurCnt])
                        {
                            CDbl.Is[CDbl.DressingSpd] = DRESSING_.Data.Speed[i];
                            CInt.Is[CInt.DressingCurCnt]++;
                            return true;
                        }
                    }
                }
                bDressingMode = false;
            }
            return false;
        }

        public static bool ChkSpindleState()
        {
            if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non)
            {
                if (BLADE_.NonStatus[(int)eSpindle.Sp1] == (int)eBladeState.New)
                {
                    CE.On(CE.emsSp1BladeStateNotUse);
                    return false;
                }
                if (BLADE_.NonStatus[(int)eSpindle.Sp2] == (int)eBladeState.New)
                {
                    CE.On(CE.emsSp2BladeStateNotUse);
                    return false;
                }
            } //논-콘텍 모드

            if (CMC.Is[CMC.SkipStage1] != (int)eUSE.Skip)
            {
                if (BLADE_.SP1ChuckStatus[(int)eTable.Stage1] == (int)eBladeState.New)
                {
                    CE.On(CE.emsSp1Stage1BladeStateNotUse);
                    return false;
                }
                if (BLADE_.SP2ChuckStatus[(int)eTable.Stage1] == (int)eBladeState.New)
                {
                    CE.On(CE.emsSp2Stage1BladeStateNotUse);
                    return false;
                }
            }
            if (CMC.Is[CMC.SkipStage2] != (int)eUSE.Skip)
            {
                if (BLADE_.SP1ChuckStatus[(int)eTable.Stage2] == (int)eBladeState.New)
                {
                    CE.On(CE.emsSp1Stage2BladeStateNotUse);
                    return false;
                }
                if (BLADE_.SP2ChuckStatus[(int)eTable.Stage2] == (int)eBladeState.New)
                {
                    CE.On(CE.emsSp2Stage2BladeStateNotUse);
                    return false;
                }
            }
            return true;
        }

        static public bool SpindleDoorLock(int tn, string comment)
        {
            if (!CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE] && !bBD)
            {
                CE.On(CE.eSpindle_LeftDoor);
                return false;
            }
            if (!CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] && !bBD)
            {
                CE.On(CE.eSpindle_RightDoor);
                return false;
            }
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.eSpindle_DoorFwdFail, CDI.SPINDLE_DOOR_LOCK_FWD, -1, CDO.SPINDLE_DOOR_CLOSE, -1, 100, comment)) return false;
            return true;
        } // 스핀들 도어 락

        static public void WaterCaseDoor(bool bLock) {
            CDO.Is[CDO.WATER_CASE_LOCK] = bLock;
            CDO.Is[CDO.WATER_CASE_UNLOCK] = !bLock;
        }
        static public bool WaterCaseDoor(int tn, bool bLock, string comment) {
            if (InfoWaterCase == (int)eUSE.NotUse) {
                WaterCaseDoor(false);
                return true;
            }
            if (bLock) {
                if (CMC.Is[CMC.UseWaterCaseDoorCheck] == (int)eUSE.Use) {
                    if (CDI.Is[CDI.WaterCaseDoorCheck]) {
                        CE.On(CE.WaterCaseDoorCheck);
                        return false;
                    }
                }
                if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.WaterCaseLock, CDI.WATER_CASE_LOCK, CDI.WATER_CASE_UNLOCK, CDO.WATER_CASE_LOCK, CDO.WATER_CASE_UNLOCK, 100, comment)) return false;
            }
            else {
                if (eMachineStatus.AUTO == eMCStatus || eMachineStatus.INITIAL == eMCStatus) return true;
                if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.WaterCaseUnlock, CDI.WATER_CASE_UNLOCK, CDI.WATER_CASE_LOCK, CDO.WATER_CASE_UNLOCK, CDO.WATER_CASE_LOCK, 100, comment)) return false;
            }
            return true;
        } // 워터 케이스 도어 락/언락
        #endregion "SYSTEM FUNCTION's"

        #region "WORK STAGE"
        #region "다이싱 중"
        public static bool CheckExposure(bool bError)
        {
            if (bBD) return true; // 노트북!
            if (Iverter.GetBusy((int)eSpindle.Sp1))
            {
                if (BLADE_.UseExposure[(int)eSpindle.Sp1] > CDbl.Is[CDbl.CurExposureSp1])
                {
                    if (bError) CE.On(CE.sSp1LifeOver);
                    return false;
                }
                if (CDbl.Is[CDbl.MileafeSp1Length] / 1000 > BLADE_.Data[(int)eSpindle.Sp1].TotalLength)
                {
                    if (bError) CE.On(CE.sSp1LifeOver);
                    return false;
                }
            }
            if (Iverter.GetBusy((int)eSpindle.Sp2))
            {
                if (BLADE_.UseExposure[(int)eSpindle.Sp2] > CDbl.Is[CDbl.CurExposureSp2])
                {
                    if (bError) CE.On(CE.sSp2LifeOver);
                    return false;
                }
                if (CDbl.Is[CDbl.MileafeSp2Length] / 1000 > BLADE_.Data[(int)eSpindle.Sp2].TotalLength)
                {
                    if (bError) CE.On(CE.sSp2LifeOver);
                    return false;
                }
            }
            return true;
        }

        public static void NCSAirWater(eContact nSp, bool bAIR, bool bWATER)
        {
            if (nSp == eContact.All)
            {
                CDO.Is[CDO.SpindleNCSAirBlow[(int)eContact.Sp1]] = bAIR;
                CDO.Is[CDO.SpindleNCSWater[(int)eContact.Sp1]] = bWATER;
                CDO.Is[CDO.SpindleNCSAirBlow[(int)eContact.Sp2]] = bAIR;
                CDO.Is[CDO.SpindleNCSWater[(int)eContact.Sp2]] = bWATER;
            }
            else
            {
                CDO.Is[CDO.SpindleNCSAirBlow[(int)nSp]] = bAIR;
                CDO.Is[CDO.SpindleNCSWater[(int)nSp]] = bWATER;
            }
        }
        public static void StageAirWater(eTable nSt, bool bAIR, bool bWATER, bool AddAirCurtain = false)
        {
            if (eTable.All == nSt)
            {
                CDO.Is[CDO.StageAirCurtain[(int)eTable.Stage1]] = bAIR;
                CDO.Is[CDO.StageWaterCurtain[(int)eTable.Stage1]] = bWATER;
                CDO.Is[CDO.StageAirCurtain[(int)eTable.Stage2]] = bAIR;
                CDO.Is[CDO.StageWaterCurtain[(int)eTable.Stage2]] = bWATER;
                if (InfoAirCurtain == (int)eUSE.Use) CDO.Is[CDO.StageAddAirCurtain[(int)eTable.Stage1]] = AddAirCurtain;
            }
            else
            {
                CDO.Is[CDO.StageAirCurtain[(int)nSt]] = bAIR;
                CDO.Is[CDO.StageWaterCurtain[(int)nSt]] = bWATER;
                if (InfoAirCurtain == (int)eUSE.Use) CDO.Is[CDO.StageAddAirCurtain[(int)nSt]] = AddAirCurtain;
            }
        }

        static public void AllStage_WaterOff()
        {
            if (CBit.Is[CBit.BladeChangeView] && CMC.Is[CMC.UseBladeChangeNCSWaterOn] == (int)eUSE.Use)
            {
                CDO.Is[CDO.SPINDLE1_NCS_WATER] = true;
                CDO.Is[CDO.SPINDLE2_NCS_WATER] = true;
            }
            else
            {
                CDO.Is[CDO.SPINDLE1_NCS_WATER] = false;
                CDO.Is[CDO.SPINDLE2_NCS_WATER] = false;
            }

            CDO.Is[CDO.STAGE1_WATER_CURTAIN] = false;
            CDO.Is[CDO.SPINDLE1_WATER_JET_WATER] = false;

            CDO.Is[CDO.STAGE2_WATER_CURTAIN] = false;
            CDO.Is[CDO.SPINDLE2_WATER_JET_WATER] = false;
        }

        public static void SpindleCamShutterOpen()
        {
            CDO.Is[CDO.SPINDLE1_WATER_JET_WATER] = false;
            CDO.Is[CDO.SPINDLE2_WATER_JET_WATER] = false;
            CDO.Is[CDO.SPINDLE1_WHEEL_COVER_WATER] = false;
            CDO.Is[CDO.SPINDLE2_WHEEL_COVER_WATER] = false;
            CDO.Is[CDO.SPINDLE1_BLADE_CLEAN_WATER] = false;
            CDO.Is[CDO.SPINDLE2_BLADE_CLEAN_WATER] = false;
            CDO.Is[CDO.SPINDLE1_DICING_NOZZLE_WATER] = false;
            CDO.Is[CDO.SPINDLE2_DICING_NOZZLE_WATER] = false;
            CDO.Is[CDO.STAGE1_AIR_CURTAIN] = false;
            CDO.Is[CDO.STAGE2_AIR_CURTAIN] = false;
            CDO.Is[CDO.SPINDLE1_WATER_JET_AIR] = false;
            CDO.Is[CDO.SPINDLE2_WATER_JET_AIR] = false;
        }

        static public bool DicingWaterStatus(int isSpindle, bool bFlag, bool WaterSingle) {
            bool bDelay = false;
            
            if (bFlag && WaterSingle) {
                if (!CDO.Is[CDO.SpindleNozzleWater[isSpindle]] || !CDO.Is[CDO.SpindleBladeCleanWater[isSpindle]] || !CDO.Is[CDO.SpindleWaterJigWater[isSpindle]] || !CDO.Is[CDO.SpindleWaterJetAir[isSpindle]] || !CDO.Is[CDO.SpindleWheelCoverWater[isSpindle]]) bDelay = true;
                CDO.Is[CDO.SpindleNozzleWater[isSpindle]] = bFlag;
                CDO.Is[CDO.SpindleBladeCleanWater[isSpindle]] = bFlag;
                CDO.Is[CDO.SpindleWaterJigWater[isSpindle]] = bFlag;
                CDO.Is[CDO.SpindleWaterJetAir[isSpindle]] = bFlag;
                CDO.Is[CDO.SpindleWheelCoverWater[isSpindle]] = bFlag;
            } //두얼 다이싱 모드 중 스핀들 1개만 사용할 경우.
            else {
                for (int i = 0; i < 2; i++) {
                    if (!CDO.Is[CDO.SpindleNozzleWater[i]] || !CDO.Is[CDO.SpindleBladeCleanWater[i]] || !CDO.Is[CDO.SpindleWaterJigWater[i]] || !CDO.Is[CDO.SpindleWaterJetAir[i]] || !CDO.Is[CDO.SpindleWheelCoverWater[i]]) bDelay = true;
                    CDO.Is[CDO.SpindleNozzleWater[i]] = bFlag;
                    CDO.Is[CDO.SpindleBladeCleanWater[i]] = bFlag;
                    CDO.Is[CDO.SpindleWaterJigWater[i]] = bFlag;
                    CDO.Is[CDO.SpindleWaterJetAir[i]] = bFlag;
                    CDO.Is[CDO.SpindleWheelCoverWater[i]] = bFlag;
                }
            } //두얼 다이싱 모드 중 스핀들 2개 다 사용할 경우.

            CStr.Is[CStr.SawingWaterErrMesage] = "" + '\n';
            if (bDelay) {
                int WaterDealy = (int)CMC.Is[CMC.WaterOnDelayTime] < 1500 ? 1500 : (int)CMC.Is[CMC.WaterOnDelayTime];
                UTIL_.DELAY(WaterDealy);
            }
            if (bFlag) {
                if (!CBit.Is[CBit.FirstWaterCheck]) {
                    UTIL_.DELAY(1000); //DICING WATER ON 후 ERROR CHECK TIME
                    CBit.Is[CBit.FirstWaterCheck] = true;
                }
                
                if (bFlag && WaterSingle) { //두얼 다이싱 모드 중 스핀들 1개만 사용할 경우.
                    if (CWT.Water[CWT.BladeCleanWater[isSpindle]] < CWT.Set[CWT.BladeCleanWater[isSpindle]]) { // 에러
                        if (CMC.Is[CMC.SelectWaterErr] == (int)eUSE.Error) {
                            CE.On(CE.SpindleBladeCleanWater[isSpindle]);
                            return false;
                        }
                        else {
                            CStr.Is[CStr.SawingWaterErrMesage] = ((eSpindle)isSpindle).ToString() + " Blade Clean Water Error" + '\n';
                            CBit.Is[CBit.SawingWaterErr] = true;
                        } //eUSE.Warning
                    }
                    if (CMC.Is[CMC.SelectWaterErr] == (int)eUSE.Error) {
                        if (CWT.Water[CWT.BladeCleanWater[isSpindle]] > CWT.SetMax[CWT.BladeCleanWater[isSpindle]]) {
                            CE.On(CE.SpindleBladeCleanMaxWater[isSpindle]);
                            return false; 
                        }
                    }

                    if (CWT.Water[CWT.DicingNozzleWater[isSpindle]] < CWT.Set[CWT.DicingNozzleWater[isSpindle]]) { // 에러
                        if (CMC.Is[CMC.SelectWaterErr] == (int)eUSE.Error) {
                            CE.On(CE.SpindleDicingNozzleWater[isSpindle]);
                            return false;
                        }
                        else {
                            CStr.Is[CStr.SawingWaterErrMesage] = ((eSpindle)isSpindle).ToString() + " Dicing Nozzle Water Error";
                            CBit.Is[CBit.SawingWaterErr] = true;
                        }
                    }
                    if (CMC.Is[CMC.SelectWaterErr] == (int)eUSE.Error) {
                        if (CWT.Water[CWT.DicingNozzleWater[isSpindle]] > CWT.SetMax[CWT.DicingNozzleWater[isSpindle]]) {
                            CE.On(CE.SpinldeDicingNozzleMaxWater[isSpindle]);
                            return false;
                        }
                    }
                }
                else { //두얼 다이싱 모드 중 스핀들 2개 다 사용할 경우.
                    for (int i = 0; i < 2; i++) {
                        if (CWT.Water[CWT.BladeCleanWater[i]] < CWT.Set[CWT.BladeCleanWater[i]]) { // 에러
                            if (CMC.Is[CMC.SelectWaterErr] == (int)eUSE.Error) {
                                CE.On(CE.SpindleBladeCleanWater[i]);
                                return false;
                            }
                            else {
                                CStr.Is[CStr.SawingWaterErrMesage] = ((eSpindle)i).ToString() + " Blade Clean Water Error" + '\n';
                                CBit.Is[CBit.SawingWaterErr] = true;
                            }
                        }
                        if (CWT.Water[CWT.DicingNozzleWater[i]] < CWT.Set[CWT.DicingNozzleWater[i]]) { // 에러
                            if (CMC.Is[CMC.SelectWaterErr] == (int)eUSE.Error) {
                                CE.On(CE.SpindleDicingNozzleWater[i]);
                                return false;
                            }
                            else {
                                CStr.Is[CStr.SawingWaterErrMesage] = ((eSpindle)i).ToString() + " Dicing Nozzle Water Error" + '\n';
                                CBit.Is[CBit.SawingWaterErr] = true;
                            }
                        }
                    }
                }
            }
            else {
                CBit.Is[CBit.FirstWaterCheck]       = false;
                CBit.Is[CBit.SawingWaterErr]        = false; // 물 OFF 확인 필요 없음!
                CStr.Is[CStr.SawingWaterErrMesage]  = "";
            }
            return true;
        }

        public static void StageVac(int isStage, bool bFlog, bool bDelay = true) {
            int nDelay = bFlog ? (int)CMC.Is[CMC.StageVacOnDelay] : 0;
            CDO.Is[CDO.StageWork1Vac[isStage]] = bFlog;
            CDO.Is[CDO.StageWork2Vac[isStage]] = bFlog;
            CDO.Is[CDO.StageWorkBlow[isStage]] = false;
            if (bDelay) UTIL_.DELAY(nDelay);
        }
        public static void StageBlow(int isStage, bool bFlog, bool bOff = true) {
            int nDelay = bFlog ? (int)CMC.Is[CMC.StageRejectDelay] : 0;
            CDO.Is[CDO.StageWork1Vac[isStage]] = false;
            CDO.Is[CDO.StageWork2Vac[isStage]] = false;
            CDO.Is[CDO.StageWorkBlow[isStage]] = bFlog;
            if (bOff) {
                UTIL_.DELAY(nDelay);
                CDO.Is[CDO.StageWorkBlow[isStage]] = false;
            }
        }
        #endregion "다이싱 중 IO 동작"

        #region "CAM CYCLINDER"
        public static void SpCamBlow(int nSpinde, bool bFlog) { CDO.Is[CDO.CamVisionBlow[nSpinde]] = bFlog; }
        public static bool OpenCamShutter(int tn, eSpindle nSp, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.CamShutterFwd[(int)nSp], -1, -1, CDO.CamShutterOpen[(int)nSp], CDO.CamShutterClose[(int)nSp], 100, comment)) return false;
            SpCamBlow((int)nSp, true);
            return true;
        }
        public static bool CloseCamShutter(int tn, eSpindle nSp, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.CamShutterFwd[(int)nSp], -1, -1, CDO.CamShutterClose[(int)nSp], CDO.CamShutterOpen[(int)nSp], 100, comment)) return false;
            SpCamBlow((int)nSp, false);
            return true;
        }
        static public bool CloseCamShutter(int tn, string comment)
        { //CLOSE
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.CamShutterBwd, CDI.Null, CDI.Null, CDO.CamShutterClose, CDO.CamShutterOpen, 100, comment)) return false;
            SpCamBlow((int)eSpindle.Sp1, false);
            SpCamBlow((int)eSpindle.Sp2, false);
            return true;
        }
        #endregion "CAM CYCLINER"

        #region "SPINDLE CYCLINDER"
        public static void NCSCover(eSpindle nSp, bool bFLOG)
        {
            if (CM.STS[CM.SpindleZ[(int)nSp]].CurrentPosition > (CM.DATA[CM.SpindleZ[(int)nSp], CM.pRdy].Pos + 3)) return;
            CDO.Is[CDO.NCSCoverOpen[(int)nSp]] = bFLOG;
            CDO.Is[CDO.NCSCoverClose[(int)nSp]] = !bFLOG;
        }
        public static void WheelCover(eSpindle nSp, bool bFLOG)
        {
            if (CM.STS[CM.SpindleZ[(int)nSp]].CurrentPosition > (CM.DATA[CM.SpindleZ[(int)nSp], CM.pRdy].Pos + 3)) return;
            CDO.Is[CDO.WheelCoverOpen[(int)nSp]] = bFLOG;
            CDO.Is[CDO.WheelCoverClose[(int)nSp]] = !bFLOG;
        }
        public static void NonContectCover(eSpindle nSp, bool bFLOG)
        {
            NCSCover(nSp, bFLOG);
            WheelCover(nSp, bFLOG);
        }
        public static void NonContectCover(bool bFLOG)
        {
            NCSCover(eSpindle.Sp1, bFLOG);
            WheelCover(eSpindle.Sp1, bFLOG);
            NCSCover(eSpindle.Sp2, bFLOG);
            WheelCover(eSpindle.Sp2, bFLOG);
        }
        public static bool OpenNCSCover(int tn, eSpindle nSp, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsNCSCoverCrash[(int)nSp], true)) return false;

            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.NCSCoverOpen[(int)nSp], CDI.NCSCoverOpen[(int)nSp], CDI.NCSCoverClose[(int)nSp], CDO.NCSCoverOpen[(int)nSp], CDO.NCSCoverClose[(int)nSp], 100, comment)) return false;
            return true;
        }
        public static bool CloseNCSCover(int tn, eSpindle nSp, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsNCSCoverCrash[(int)nSp], true)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.NCSCoverClose[(int)nSp], CDI.NCSCoverClose[(int)nSp], CDI.NCSCoverOpen[(int)nSp], CDO.NCSCoverClose[(int)nSp], CDO.NCSCoverOpen[(int)nSp], 100, comment)) return false;
            return true;
        }
        static public bool OpenSpindleNCSCover(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            int[] arrEms = { CE.emsSP1Z_NonContactCurverCrash, CE.emsSP2Z_NonContactCurverCrash };
            if (!INTERLOCK.Check(arrEms, true)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.NCSCoverOpen, CDI.NCSCoverOpen, CDI.NCSCoverClose, CDO.NCSCoverOpen, CDO.NCSCoverClose, 100, comment)) return false;
            return true;
        }
        static public bool CloseSpindleNCSCover(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            int[] arrEms = { CE.emsSP1Z_NonContactCurverCrash, CE.emsSP2Z_NonContactCurverCrash };
            if (!INTERLOCK.Check(arrEms, true)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.NCSCoverClose, CDI.NCSCoverClose, CDI.NCSCoverOpen, CDO.NCSCoverClose, CDO.NCSCoverOpen, 100, comment)) return false;
            return true;
        }

        public static bool OpenWheelCover(int tn, eSpindle nSp, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.WheelCoverOpen[(int)nSp], CDI.WheelCoverOpen[(int)nSp], CDI.WheelCoverClose[(int)nSp], CDO.WheelCoverOpen[(int)nSp], CDO.WheelCoverClose[(int)nSp], 100, comment)) return false;
            return true;
        }
        public static bool CloseWheelCover(int tn, eSpindle nSp, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.WheelCoverClose[(int)nSp], CDI.WheelCoverClose[(int)nSp], CDI.WheelCoverOpen[(int)nSp], CDO.WheelCoverClose[(int)nSp], CDO.WheelCoverOpen[(int)nSp], 100, comment)) return false;
            return true;
        }
        static public bool OpenSpindleWheelCover(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.WheelCoverOpen, CDI.WheelCoverOpen, CDI.WheelCoverClose, CDO.WheelCoverOpen, CDO.WheelCoverClose, 100, comment)) return false;
            return true;
        }
        static public bool CloesSpindleWheelCover(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.WheelCoverClose, CDI.WheelCoverClose, CDI.WheelCoverOpen, CDO.WheelCoverClose, CDO.WheelCoverOpen, 100, comment)) return false;
            return true;
        }
        #endregion "SPINDLE CYCLINDER"

        #region "STAGE 모션 구동 함수"
        public static bool MoveStage(int tn, eTable nSt, int nPos, string cmdX, string cmdT, string comment) {
            if (!ChkRunMode(tn)) return false;
            if (nPos == CM.pRdy || nPos == CM.pSpindleCheckConteck0 || nPos == CM.pSpindleCheckConteck1) {
                if (!INTERLOCK.Check(CE.emsStageNotReady[(int)nSt], true)) return false;
            }
            if (nPos == CM.pMappingCam_StageCenter) {
                int[] arrEms = { CE.emsStageNotMoveMappingToLoadingPos[(int)nSt], CE.emsStageNotMoveSpindleToMappingPos[(int)nSt] };
                if (!INTERLOCK.Check(arrEms, true)) return false;
            }
            if (nPos == CM.pSpindle1Cam_StageCenter || nPos == CM.pSpindle2Cam_StageCenter) {
                if (!INTERLOCK.Check(CE.emsStageNotSpindleCenter[(int)nSt], true)) return false;
                if (CM.ChkPosRange(CM.StageX[(int)nSt], CM.pLoadingUnloading, 130)) {
                    if (!INTERLOCK.Check(CE.emsStageNotReady[(int)nSt], true)) return false;
                }
            }

            int[] axis = { CM.StageX[(int)nSt], CM.StageT[(int)nSt] };
            int[] pos = { nPos, nPos };
            double[] toller = { 0.01, 0.01 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { cmdX, cmdT };
            string sLocation = LogWR_.LogPos(axis, pos, "(ClsBASIC)MoveStage");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        public static bool MoveStageReady(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsStageNotReady, true)) return false;

            int[] axis = { CM.TableX1, CM.TableT1, CM.TableX2, CM.TableT2 };
            int[] pos = { CM.pRdy, CM.pRdy, CM.pRdy, CM.pRdy };
            double[] toller = { 0.05, 0.05, 0.05, 0.05 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { "", "", "", "", "", "" };
            string sLocation = LogWR_.LogPos(axis, pos, "(ClsBASIC)MoveStageReady");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        public static bool MoveStageCleanStartPos(int tn, eTable nSt, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsStageNotReady[(int)nSt], true)) return false;

            stMoveInfo mInfoT = CM.GetMoveInfo(CM.StageT[(int)nSt], CM.pLoadingUnloading);
            string sLocation = LogWR_.LogPos(CM.StageT[(int)nSt], mInfoT, "(ClsBASIC)MoveStageCleanStartPos");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.StageT[(int)nSt], mInfoT, 0.05, false, false, false, cmd, sLog)) return false;

            stMoveInfo mInfoX = CM.GetMoveInfo(CM.StageX[(int)nSt], CM.pLoadingUnloading);
            mInfoX.Pos = CMD.Is[CMD.StageCleanStartPos[(int)nSt]];
            sLocation = LogWR_.LogPos(CM.StageX[(int)nSt], mInfoX, "(ClsBASIC)MoveStageCleanStartPos");
            sLog += sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.StageX[(int)nSt], mInfoX, 0.05, false, false, false, "", sLog)) return false;
            return true;
        }
        public static bool MoveStageCleanning(int tn, eTable nSt, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsStageNotReady[(int)nSt], true)) return false;

            stMoveInfo mInfo = CM.GetMoveInfo(CM.StageX[(int)nSt], CM.pCAL_);
            mInfo.Pos = CMD.Is[CMD.StageCleanStartPos[(int)nSt]] - CMD.Is[CMD.SheetCleanDistion];
            mInfo.Spd = CMD.Is[CMD.SheetCleanSpeed];
            mInfo.Acc = mInfo.Spd * 7;
            mInfo.Dec = mInfo.Spd * 7;
            string sLocation = LogWR_.LogPos(CM.StageX[(int)nSt], mInfo, "(ClsBASIC)MoveStageCleanning");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.StageX[(int)nSt], mInfo, 0.05, false, false, false, "", sLog)) return false;
            return true;
        }

        public static void IniAlgnResult() {
            DEF.BufPreAlign.x = 0;
            DEF.BufPreAlign.y = 0;
            DEF.BufPreAlign.t = 0;
        }
        public static bool MoveSheetLoading(int tn, eTable nSt, dxyt Offset, string comment) {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsStageNotReady[(int)nSt], true)) return false;

            stMoveInfo mx = CM.GetMoveInfo(CM.StageX[(int)nSt], CM.pLoadingUnloading);
            stMoveInfo mth = CM.GetMoveInfo(CM.StageT[(int)nSt], CM.pLoadingUnloading);
            stMoveInfo my = CM.GetMoveInfo(CM.LDPkY, CM.PlcStage[(int)nSt]);
            mx.Pos += Offset.x;
            my.Pos += Offset.y;
            mth.Pos += Offset.t;
            DEF.BufPreAlign = Offset;

            stMoveInfo[] ms = { mx, my, mth };
            int[] mt = { CM.StageX[(int)nSt], CM.LDPkY, CM.StageT[(int)nSt] };
            double[] toller = { 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false };
            bool[] bNoChange = { false, false, false };
            bool[] bDontStop = { false, false, false };
            string[] cmds = { "", "", "" };
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)MoveSheetLoading");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        } // stage에 소재 안착!! (프리얼라인 보정 옵셋 적용 !)
        #endregion "STAGE 모션 구동 함수"

        #region "스핀들 모션 구동 함수"
        public static bool MoveSpindleZ(int tn, eSpindle nSp, int nPos, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (nPos == CM.pNonConteck)
            {
                if (!INTERLOCK.Check(CE.emsSpindleNotNonConteckDown[(int)nSp], true)) return false;
            }

            string sLocation = LogWR_.LogPos(CM.SpindleZ[(int)nSp], nPos, "(ClsBASIC)MoveSpindleZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.SpindleZ[(int)nSp], nPos, 0.05, false, false, false, "", sLog)) return false;
            return true;
        }
        public static bool MoveSpindleZ(int tn, int mtSpindle, double dPos, double dSpd, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            int mt = mtSpindle;
            double toller = 0.01;
            bool bOnlyStart = false;
            bool bNoChange = false;
            bool bDontStop = false;
            string cmds = "";

            stMoveInfo ms = CM.GetMoveInfo(mt, CM.pCAL_);
            ms.Pos = dPos;
            ms.Spd = dSpd;
            ms.Acc = dSpd * 7;
            ms.Dec = dSpd * 7;
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)MoveSPZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        public static bool MoveSpindleY(int tn, eSpindle nSp, int nPos, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (nPos == CM.pRdy)
            {
                if (!INTERLOCK.Check(CE.emsSpindleZNotReady[(int)nSp], true)) return false;
            }
            if (nPos == CM.pStage1_Center | nPos == CM.pNonConteck)
            {
                int[] arrEms = { CE.emsSpindleZNotReady[(int)nSp], CE.emsSpNotRdy_NotMoveStage[(int)nSp] };
                if (!INTERLOCK.Check(arrEms, true)) return false;
            }
            if (nPos == CM.pStage2_Center)
            {
                int[] arrEms = { CE.emsSpindleZNotReady[(int)nSp], CE.emsSpNotRdy_NotMoveStage[(int)nSp] };
                if (!INTERLOCK.Check(arrEms, true)) return false;
                if (CM.SpindleY1 == CM.SpindleY[(int)nSp])
                {
                    if (!INTERLOCK.Check(CE.emsSp1NotMoveStage2Center, true)) return false;
                }
            }

            string sLocation = LogWR_.LogPos(CM.SpindleY[(int)nSp], nPos, "(ClsBASIC)MoveSpindleY");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.SpindleY[(int)nSp], nPos, 0.05, false, false, false, "", sLog)) return false;
            return true;
        }
        public static bool MoveSpindle(int tn, eSpindle nSp, int nPos, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (CM.pStage1_Center == nPos)
            {
                int[] arrEms = { CE.emsSpNotRdy_NotMoveStage[(int)nSp], CE.emsSpindleNotStagePos[(int)nSp] };
                if (!INTERLOCK.Check(arrEms, true)) return false;
                if (CM.SpindleY1 == CM.SpindleY[(int)nSp])
                {

                }
            }
            if (nPos == CM.pStage2_Center)
            {
                int[] arrEms = { CE.emsSpindleZNotReady[(int)nSp], CE.emsSpNotRdy_NotMoveStage[(int)nSp] };
                if (!INTERLOCK.Check(arrEms, true)) return false;
                if (CM.SpindleY1 == CM.SpindleY[(int)nSp])
                {
                    if (!INTERLOCK.Check(CE.emsSp1NotMoveStage2Center, true)) return false;
                }
            }

            int[] axis = { CM.SpindleZ[(int)nSp], CM.SpindleY[(int)nSp] };
            int[] pos = { nPos, nPos };
            double[] toller = { 0.01, 0.01 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { "", "" };
            string sLocation = LogWR_.LogPos(axis, pos, "(ClsBASIC)MoveSpindle");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool MoveSpindleZRdy(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;

            int[] axis = { CM.SpindleZ1, CM.SpindleZ2 };
            int[] pos = { CM.pRdy, CM.pRdy };
            double[] toller = { 0.05, 0.05 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { "", "" };
            string sLocation = LogWR_.LogPos(axis, pos, "(ClsBASIC)SpindleZReadyMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        static public bool MoveSpindleYRdy(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            int[] arrEms = { CE.emsSp1ZNotReady, CE.emsSp2ZNotReady };
            if (!INTERLOCK.Check(arrEms, true)) return false;

            int[] axis = { CM.SpindleY1, CM.SpindleY2 };
            int[] pos = { CM.pRdy, CM.pRdy };
            double[] toller = { 0.05, 0.05 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { "", "" };
            string sLocation = LogWR_.LogPos(axis, pos, "(ClsBASIC)SpindleYReadyMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool MoveSpindleZ(int tn, string comment, int iSpindle, double dPos, double dSpd)
        {
            if (!ChkRunMode(tn)) return false;
            stMoveInfo mt = CM.GetMoveInfo(CM.SpindleZ[iSpindle], CM.pCAL_);
            mt.Pos = dPos;
            mt.Spd = dSpd;
            mt.Acc = dSpd * 7;
            mt.Dec = dSpd * 7;
            if (LAB_.GetActPos(CM.SpindleZ[iSpindle]) > mt.Pos) return true; //보낼 위치보다 높이 있으면 낮출 필요 없음.

            string sLocation = LogWR_.LogPos(CM.SpindleZ[iSpindle], mt, "(ClsBASIC)SpindleZMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.SpindleZ[iSpindle], mt, 0.01, false, true, false, "", sLog)) return false;
            return true;
        }
        #endregion "스핀들 모션 구동 함수"

        #region "스핀들 CONTACK 구동 함수" 
        static public bool MoveSpindleNonContact(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            int[] arrEms = { CE.emsSp1ZNotReady, CE.emsSp2ZNotReady };
            if (!INTERLOCK.Check(arrEms, true)) return false;

            int[] axis = { CM.SpindleY1, CM.SpindleY2 };
            int[] pos = { CM.pNonConteck, CM.pNonConteck };
            double[] toller = { 0.01, 0.01 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { "", "" };
            string sLocation = LogWR_.LogPos(axis, pos, "(ClsBASIC)SpindleYNonContactMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        static public bool MoveSpindleNonContact(int tn, string comment, int iSpindle)
        {
            if (!ChkRunMode(tn)) return false;
            int[] arrEms = { CE.emsSpindleZNotReady[iSpindle], CE.emsSpNotRdy_NotMoveStage[iSpindle] };
            if (!INTERLOCK.Check(arrEms, true)) return false;

            stMoveInfo mt = CM.GetMoveInfo(CM.SpindleY[iSpindle], CM.pNonConteck);
            string sLocation = LogWR_.LogPos(CM.SpindleY[iSpindle], mt, "(ClsBASIC)SpindleYSelectNonContact");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.SpindleY[iSpindle], mt, 0.005, false, true, false, "", sLog)) return false;
            return true;
        }

        static public bool MoveSpindleZNonContactStart(int tn, string comment) {
            if (!ChkRunMode(tn)) return false;
            int[] arrEms = { CE.emsSpindle1NotNonConteckDownMove, CE.emsSpindle2NotNonConteckDownMove };
            if (!INTERLOCK.Check(arrEms, true)) return false;
            if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                CE.On(CE.emsSp1ZNotMove_NCSCoverNotOpen);
                return false;
            }
            if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]) {
                CE.On(CE.emsSp2ZNotMove_NCSCoverNotOpen);
                return false;
            }
            if (!CDI.Is[CDI.SPINDLE1_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_WHEEL_COVER_CLOSE]) {
                CE.On(CE.emsSp1ZNotMove_WheelCoverNotOpen);
                return false;
            }
            if (!CDI.Is[CDI.SPINDLE2_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_WHEEL_COVER_CLOSE]) {
                CE.On(CE.emsSp2ZNotMove_WheelCoverNotOpen);
                return false;
            }

            double dUpPitch = CMC.Is[CMC.SPUseStartUpPitch] < 0.03 ? 0.03 : CMC.Is[CMC.SPUseStartUpPitch];
            double dSP1StartPos = CMC.Is[CMC.SP1NonContactResult] - dUpPitch;
            double dSP2StartPos = CMC.Is[CMC.SP2NonContactResult] - dUpPitch;

            int[] axis = { CM.SpindleZ1, CM.SpindleZ2 };
            double[] toller = { 0.01, 0.01 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { "", "" };
            stMoveInfo[] mt = new stMoveInfo[2];
            mt[0] = CM.GetMoveInfo(CM.SpindleZ1, CM.pNonConteck);
            if (BLADE_.NonStatus[(int)eSpindle.Sp1] == (int)eBladeState.Use)
            {
                if (dSP1StartPos < mt[0].Pos) dSP1StartPos = mt[0].Pos;
                mt[0].Pos = dSP1StartPos;
            }
            CDbl.Is[CDbl.Sp1ContactStart] = mt[0].Pos;
            mt[1] = CM.GetMoveInfo(CM.SpindleZ2, CM.pNonConteck);
            if (BLADE_.NonStatus[(int)eSpindle.Sp1] == (int)eBladeState.Use)
            {
                if (dSP2StartPos < mt[1].Pos) dSP2StartPos = mt[1].Pos;
                mt[1].Pos = dSP2StartPos;
            }
            CDbl.Is[CDbl.Sp2ContactStart] = mt[1].Pos;

            string sLocation = LogWR_.LogPos(axis, mt, "(ClsBASIC)SpindleZNonContactStartMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, mt, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        static public bool MoveSpindleZNonContactStart(int tn, string comment, int iSpindle, int SpState)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsSpindleNotNonConteckDown[iSpindle], true)) return false;
            if (iSpindle == (int)eSpindle.Sp1) {
                if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                    CE.On(CE.emsSp1ZNotMove_NCSCoverNotOpen);
                    return false;
                }
                if (!CDI.Is[CDI.SPINDLE1_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_WHEEL_COVER_CLOSE]) {
                    CE.On(CE.emsSp1ZNotMove_WheelCoverNotOpen);
                    return false;
                }
            } //spindle1 ncs
            else {
                if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]) {
                    CE.On(CE.emsSp2ZNotMove_NCSCoverNotOpen);
                    return false;
                }
                if (!CDI.Is[CDI.SPINDLE2_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_WHEEL_COVER_CLOSE]) {
                    CE.On(CE.emsSp2ZNotMove_WheelCoverNotOpen);
                    return false;
                }
            } //spindle2 ncs

            double dUpPitch = CMC.Is[CMC.SPUseStartUpPitch] < 0.03 ? 0.03 : CMC.Is[CMC.SPUseStartUpPitch];
            double dStartPos = CMC.Is[CMC.NonContackResult[iSpindle]] - dUpPitch;
            stMoveInfo p = CM.GetMoveInfo(CM.SpindleZ[iSpindle], CM.pNonConteck);
            if (SpState == (int)eBladeState.Use)
            {
                if (dStartPos < p.Pos)
                {
                    dStartPos = p.Pos;
                }
                p.Pos = dStartPos;
            }
            CDbl.Is[CDbl.ContactStart[iSpindle]] = p.Pos;

            string sLocation = LogWR_.LogPos(CM.SpindleZ[iSpindle], p, "(ClsBASIC)SpindleZSelect_NonContact");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.SpindleZ[iSpindle], p, 0.005, false, true, false, "", sLog)) return false;
            return true;
        }

        static public bool MoveSpindleZChuckContactStart(int tn, string comment, int iStage, int iSpindle, int iChuckContactCnt)
        {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo mt; //= new stMoveInfo();
                           //NEW BLADE CONTACT
            if (iChuckContactCnt > CInt.Is[CInt.TotalChuckContactCnt])
            {//두번째 위치
                mt = CM.GetMoveInfo(CM.SpindleZ[iSpindle], CM.Stage90DegChuckContack[iStage]);
            }
            else
            {//첫번째 위치
                mt = CM.GetMoveInfo(CM.SpindleZ[iSpindle], CM.Stage0DegChuckContck[iStage]);
            }
            //USE BLADE CONTACT
            int[] iSPST1ChuckContact_Result = { CMC.SP1St1ChuckContactResult, CMC.SP2St1ChuckContactResult };
            int[] iSPST2ChuckContact_Result = { CMC.SP1St2ChuckContactResult, CMC.SP2St2ChuckContactResult };

            int CurBladeState = iSpindle == (int)eSpindle.Sp1 ? BLADE_.SP1ChuckStatus[iStage] : BLADE_.SP2ChuckStatus[iStage];//BLADE_.SP1Status : BLADE_.SP2Status;
            if (CurBladeState == ((int)eBladeState.Use))
            {
                double dUseUpPitch = CMC.Is[CMC.UseChuckContactStartPitch] <= 0 ? 0.1 : CMC.Is[CMC.UseChuckContactStartPitch];
                if (iStage == (int)eTable.Stage1) mt.Pos = CMC.Is[iSPST1ChuckContact_Result[iSpindle]] - dUseUpPitch;
                else mt.Pos = CMC.Is[iSPST2ChuckContact_Result[iSpindle]] - dUseUpPitch;
            } //만약 new 블레이드가 아니면 시작 위치값 변경하려고...
            CDbl.Is[CDbl.ContactStart[iSpindle]] = mt.Pos;

            string sLocation = LogWR_.LogPos(CM.SpindleZ[iSpindle], mt, "(ClsBASIC)SpindleZChuckContactStartPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.SpindleZ[iSpindle], mt, 0.01, false, true, false, "", sLog)) return false;
            return true;
        }
        static public bool MoveSpindleZChuckContactStart(int tn, string comment, int iStage, int iChuckContactCnt)
        {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo[] ms = new stMoveInfo[2];
            int[] mt = { CM.SpindleZ1, CM.SpindleZ2 };
            double[] toller = { 0.01, 0.01 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { "", "" };

            //NEW 블레이드 
            if (iChuckContactCnt > CInt.Is[CInt.TotalChuckContactCnt])
            {
                ms[0] = CM.GetMoveInfo(mt[0], CM.Stage90DegChuckContack[iStage]);
                ms[1] = CM.GetMoveInfo(mt[1], CM.Stage90DegChuckContack[iStage]);
            } // 두번째 위치
            else
            {
                ms[0] = CM.GetMoveInfo(mt[0], CM.Stage0DegChuckContck[iStage]);
                ms[1] = CM.GetMoveInfo(mt[1], CM.Stage0DegChuckContck[iStage]);
            } // 첫번째 위치

            //USE 블레이드
            if (BLADE_.SP1ChuckStatus[iStage] == ((int)eBladeState.Use))
            {
                ms[0].Pos = CMC.Is[CMC.Sp1ChuckContackResult[iStage]] - CMC.Is[CMC.UseChuckContactStartPitch];
            }
            if (BLADE_.SP2ChuckStatus[iStage] == ((int)eBladeState.Use))
            {
                ms[1].Pos = CMC.Is[CMC.Sp2ChuckContackResult[iStage]] - CMC.Is[CMC.UseChuckContactStartPitch];
            }
            CDbl.Is[CDbl.Sp1ContactStart] = ms[0].Pos;
            CDbl.Is[CDbl.Sp2ContactStart] = ms[1].Pos;
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)SpindleZDualChuckContactStartPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        #endregion "스핀들 CONTACK 구동 함수"

        #region "MAPPING/STAGE/SPINDLE 모션 구동 함수(DICING 관련 구동부)"
        static public bool MoveStageChuckContact(int tn, string comment, int iStage, int iSpindle, int iChuckContactCnt)
        {
            if (!ChkRunMode(tn)) return false;
            double dGetPitch;

            stMoveInfo[] ms = new stMoveInfo[3];
            int[] mt = new int[3];
            double[] toller = { 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false };
            bool[] bNoChange = { false, false, false };
            bool[] bDontStop = { false, false, false };
            string[] cmds = { "", "", "" };

            mt[0] = CM.StageX[iStage];
            mt[1] = CM.StageT[iStage];
            mt[2] = CM.SpindleY[iSpindle];

            if (iChuckContactCnt > CInt.Is[CInt.TotalChuckContactCnt])
            {//(BTM)두번째 위치
                ms[0] = CM.GetMoveInfo(mt[0], CM.pSpindleCheckConteck1);
                ms[1] = CM.GetMoveInfo(mt[1], CM.pSpindleCheckConteck1);
                ms[2] = CM.GetMoveInfo(mt[2], CM.Stage90DegChuckContack[iStage]);
                dGetPitch = CMC.Is[CMC.ChuckContactPitch] * (iChuckContactCnt - CInt.Is[CInt.TotalChuckContactCnt]);
            }
            else
            {//(TOP)첫번째 위치
                ms[0] = CM.GetMoveInfo(mt[0], CM.pSpindleCheckConteck0);
                ms[1] = CM.GetMoveInfo(mt[1], CM.pSpindleCheckConteck0);
                ms[2] = CM.GetMoveInfo(mt[2], CM.Stage0DegChuckContck[iStage]);
                dGetPitch = CMC.Is[CMC.ChuckContactPitch] * iChuckContactCnt;
            }
            if (iSpindle == (int)eSpindle.Sp1) ms[2].Pos += dGetPitch; //SPINDLE1 = +
            else ms[2].Pos -= dGetPitch; //SPINDLE2 = -

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)StageChuckContactPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool MoveChuckContact(int tn, string comment, int iStage, int iChuckContactCnt)
        {
            if (!ChkRunMode(tn)) return false;
            double dGetPitch;

            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { "", "", "", "" };

            mt[0] = CM.StageX[iStage];
            mt[1] = CM.StageT[iStage];
            mt[2] = CM.SpindleY1;
            mt[3] = CM.SpindleY2;

            if (iChuckContactCnt > CInt.Is[CInt.TotalChuckContactCnt])
            {//(BTM)두번째 위치
                ms[0] = CM.GetMoveInfo(mt[0], CM.pSpindleCheckConteck1);
                ms[1] = CM.GetMoveInfo(mt[1], CM.pSpindleCheckConteck1);
                ms[2] = CM.GetMoveInfo(mt[2], CM.Stage90DegChuckContack[iStage]);
                ms[3] = CM.GetMoveInfo(mt[3], CM.Stage90DegChuckContack[iStage]);
                dGetPitch = CMC.Is[CMC.ChuckContactPitch] * (iChuckContactCnt - CInt.Is[CInt.TotalChuckContactCnt]);
            }
            else
            {//(TOP)첫번째 위치
                ms[0] = CM.GetMoveInfo(mt[0], CM.pSpindleCheckConteck0);
                ms[1] = CM.GetMoveInfo(mt[1], CM.pSpindleCheckConteck0);
                ms[2] = CM.GetMoveInfo(mt[2], CM.Stage0DegChuckContck[iStage]);
                ms[3] = CM.GetMoveInfo(mt[3], CM.Stage0DegChuckContck[iStage]);
                dGetPitch = CMC.Is[CMC.ChuckContactPitch] * iChuckContactCnt;
            }
            ms[2].Pos += dGetPitch;
            ms[3].Pos -= dGetPitch;

            //스핀들 구동 전 인터락 추가! 22.0609 HK.PARK
            if (CMC.Is[CMC.Spindle1CwMaxPos] < ms[2].Pos)
            {
                LogWR_.SaveDangerlog("(StageChuckcontactYSPPosMove)SPINDLE1 INTERLOCK MAX POS " + ms[2].Pos.ToString(), "");
                CE.On(CE.emsSp1ContectPosInterlockMaxOver);
                return false;
            }
            if (CMC.Is[CMC.Spindle2CwMaxPos] < ms[3].Pos)
            {
                LogWR_.SaveDangerlog("(StageChuckcontactYSPPosMove)SPINDLE2 INTERLOCK MAX POS " + ms[3].Pos.ToString(), "");
                CE.On(CE.emsSp2ContectPosInterlockMaxOver);
                return false;
            }
            //다이싱 시작 위치보다 안착이면 인터락 추가 필요!
            if (CMC.Is[CMC.UseSpnidleCrashInterlock] == (int)eUSE.Use)
            {
                if (INTERLOCK.ChkSP1SP2TargetPosInterlock_SP1(ms[2].Pos, ms[3].Pos))
                {
                    LogWR_.SaveDangerlog("(StageChuckcontactYSPPosMove)SPINDLE1 TARGET INTERLOCK /SP1 TARGET " + ms[2].Pos.ToString() + "/SP2 TARGET " + ms[3].Pos.ToString(), "");
                    CE.On(CE.emsSp1Sp2ContectposInterlock_Sp1Err);
                    return false;
                }
                if (INTERLOCK.ChkSP1SP2TargetPosInterlock_SP2(ms[2].Pos, ms[3].Pos))
                {
                    LogWR_.SaveDangerlog("(StageChuckcontactYSPPosMove)SPINDLE2 TARGET INTERLOCK /SP1 TARGET " + ms[2].Pos.ToString() + "/SP2 TARGET " + ms[3].Pos.ToString(), "");
                    CE.On(CE.emsSp1Sp2ContectposInterlock_Sp2Err);
                    return false;
                }
            }

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)StageChuckcontactYSPPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool MoveCamView(int tn, string comment, int mtX, int mtY, int mtZ, int mtTh, double mtXPos, double mtYPos, double mtZPos, double mtThPos, bool bCal1D = false)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsChkSpindleCrashSensor, true)) return false;

            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { "", "", "", "", "" };

            mt[0] = mtX;
            mt[1] = mtY;
            mt[2] = mtZ;
            mt[3] = mtTh;

            ms[0] = CM.GetMoveInfo(mt[0], CM.pCAL_);
            ms[1] = CM.GetMoveInfo(mt[1], CM.pCAL_);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pCAL_);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pCAL_);

            ms[0].Pos = mtXPos;
            ms[1].Pos = mtYPos;
            ms[2].Pos = mtZPos;
            ms[3].Pos = mtThPos;

            if (bCal1D)
            {
                ms[0].Spd = CMC.Is[CMC.CalSpeedX] < 30 ? 500 : CMC.Is[CMC.CalSpeedX];
                ms[1].Spd = CMC.Is[CMC.CalSpeedY] < 30 ? 300 : CMC.Is[CMC.CalSpeedY];
                ms[2].Spd = CMC.Is[CMC.CalSpeedZ] < 30 ? 200 : CMC.Is[CMC.CalSpeedZ];
                ms[3].Spd = 200;
            }
            else
            {
                ms[0].Spd = 500;
                ms[1].Spd = 300;
                ms[2].Spd = 200;
                ms[3].Spd = 200;
            }

            ms[0].Acc = ms[0].Spd * 10;
            ms[1].Acc = ms[1].Spd * 10;
            ms[2].Acc = ms[2].Spd * 10;
            ms[3].Acc = ms[3].Spd * 10;

            ms[0].Dec = ms[0].Spd * 5;
            ms[1].Dec = ms[1].Spd * 5;
            ms[2].Dec = ms[2].Spd * 5;
            ms[3].Dec = ms[3].Spd * 5;

            if (mtZ == CM.AlignZ)
            {
                if (!C.Mapping.CheckMappingCamShutter(tn, "StageXYZPositionMove_MappingCamShutterOpen")) return false;
            }

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)StageXYZPositionMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;

            double EX = 0, EY = 0, ET = 0, EZ = 0;
            CAXM.AxmStatusGetActPos(mtX, ref EX);
            CAXM.AxmStatusGetActPos(mtY, ref EY);
            CAXM.AxmStatusGetActPos(mtZ, ref EZ);
            CAXM.AxmStatusGetActPos(mtTh, ref ET);
            return true;
        }

        static public bool MoveDualStageXYZ(int tn, string comment, int mtX, int mtY1, int mtY2, int mtZ1, int mtZ2, int mtTh, double mtXPos, double mtYPos1, double mtYPos2, double mtZPos1, double mtZPos2, double mtThPos)
        {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsChkSpindleCrashSensor, true)) return false;

            //다이랙스 무브로 
            int axis = mtTh;
            CM.DATA[axis, CM.pCAL_].Pos = mtThPos;
            CM.DATA[axis, CM.pCAL_].MoveTime = 10000;

            stMoveInfo[] ms = new stMoveInfo[5]; //6
            int[] mt = new int[5];
            double[] toller = { 0.02, 0.02, 0.02, 0.02, 0.02, 0.02 };
            bool[] bOnlyStart = { false, false, false, false, false, false };
            bool[] bNoChange = { false, false, false, false, false, false };
            string[] cmds = { "", "", "", "", "", "" };

            mt[0] = mtX;
            mt[1] = mtY1;
            mt[2] = mtY2;
            mt[3] = mtZ1;
            mt[4] = mtZ2;

            ms[0] = CM.GetMoveInfo(mt[0], CM.pCAL_);
            ms[1] = CM.GetMoveInfo(mt[1], CM.pCAL_);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pCAL_);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pCAL_);
            ms[4] = CM.GetMoveInfo(mt[4], CM.pCAL_);

            ms[0].Pos = mtXPos;
            ms[1].Pos = mtYPos1;
            ms[2].Pos = mtYPos2;
            ms[3].Pos = mtZPos1;
            ms[4].Pos = mtZPos2;

            ms[0].Spd = 600;
            ms[1].Spd = 300;
            ms[2].Spd = 300;
            ms[3].Spd = 100;
            ms[4].Spd = 100;

            if (10 > Math.Abs(LAB_.GetActPos(mt[1]) - ms[1].Pos))
            {
                ms[1].Spd = 70;
                ms[2].Spd = 70;
            }
            if (10 > Math.Abs(LAB_.GetActPos(mt[2]) - ms[2].Pos))
            {
                ms[1].Spd = 70;
                ms[2].Spd = 70;
            }

            ms[0].Acc = ms[0].Spd * 7;
            ms[1].Acc = ms[1].Spd * 7;
            ms[2].Acc = ms[2].Spd * 7;
            ms[3].Acc = ms[3].Spd * 7;
            ms[4].Acc = ms[4].Spd * 7;

            ms[0].Dec = ms[0].Spd * 7;
            ms[1].Dec = ms[1].Spd * 7;
            ms[2].Dec = ms[2].Spd * 7;
            ms[3].Dec = ms[3].Spd * 7;
            ms[4].Dec = ms[4].Spd * 7;

            uint uEwd = WRAP_.DIRECT_MOVE(axis, CM.pCAL_, 200);
            if (0 != uEwd)
            {
                if (bBD)
                {
                    CM.STS[mtX].CurrentPosition = mtXPos;
                    CM.STS[mtY1].CurrentPosition = mtYPos1;
                    CM.STS[mtY2].CurrentPosition = mtYPos2;
                    CM.STS[mtZ1].CurrentPosition = mtZPos1;
                    CM.STS[mtZ2].CurrentPosition = mtZPos1;
                    UTIL_.DELAY(100);
                }
                else
                {
                    LogWR_.SaveMotionErrorLog(axis, "[MoveDualStageXYZ] -> " + comment + " ==>> dwEnd = " + uEwd.ToString());
                    CE.OnErrMotion(axis, CE.eMotMOVE);
                    return false;
                }
            }

            if (ms[1].Pos < 0 || ms[2].Pos < 0)
            {
                LogWR_.SaveDangerlog("(DualStageXYZPositionMove)SPINDLE Y 값 0보다 작은 값으로 연산 됨! SP1" + ms[1].Pos.ToString() + "/SP2" + ms[2].Pos.ToString(), "");
            } //치명적 로그 추가

            if (CMC.Is[CMC.Spindle1CwMaxPos] < mtYPos1)
            {
                LogWR_.SaveDangerlog("(DualStageXYZPositionMove)SPINDLE1 INTERLOCK MAX POS " + mtYPos1.ToString(), "");
                CE.On(CE.emsSp1InterlockMaxPosOver);
                return false;
            }
            if (CMC.Is[CMC.Spindle2CwMaxPos] < mtYPos2)
            {
                LogWR_.SaveDangerlog("(DualStageXYZPositionMove)SPINDLE2 INTERLOCK MAX POS " + mtYPos2.ToString(), "");
                CE.On(CE.emsSp2InterlockMaxPosOver);
                return false;
            }
            //다이싱 시작 위치보다 안착이면 인터락 추가 필요!

            if (CMC.Is[CMC.UseSpnidleCrashInterlock] == (int)eUSE.Use)
            {
                if (INTERLOCK.ChkSP1SP2TargetPosInterlock_SP1(mtYPos1, mtYPos2))
                {
                    LogWR_.SaveDangerlog("(DualStageXYZPositionMove)SPINDLE1 TARGET INTERLOCK /SP1 TARGET " + mtYPos1.ToString() + "/SP2 TARGET " + mtYPos2.ToString(), "");
                    CE.On(CE.emsSp1Sp2Interlock_Sp1Err);
                    return false;
                }
                if (INTERLOCK.ChkSP1SP2TargetPosInterlock_SP2(mtYPos1, mtYPos2))
                {
                    LogWR_.SaveDangerlog("(DualStageXYZPositionMove)SPINDLE2 TARGET INTERLOCK /SP1 TARGET " + mtYPos1.ToString() + "/SP2 TARGET " + mtYPos2.ToString(), "");
                    CE.On(CE.emsSp1Sp2Interlock_Sp2Err);
                    return false;
                }
            }

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)DualStageXYZPositionMove");
            string sLog = comment + sLocation;
            if (bBD)
            {
                UTIL_.DELAY(100);
                return true;
            }
            if (eRTN.Sucess != WRAP_.MUTI_MOVE_InEachBoard(tn, mt, ms, toller, bOnlyStart, bNoChange, cmds, sLog)) return false;
            while (true)
            {
                if (!CM.STS[axis].bBusy)
                { ////위치비교
                    UTIL_.DELAY(100);
                    if (bBD) return true;
                    double cpos = LAB_.GetActPos(axis);
                    double Errtoller = Math.Abs(cpos - mtThPos);
                    if (Errtoller > 0.01)
                    {
                        LogWR_.SaveCmdActNotSame(axis, "MoveDualStageXYZ -> " + comment + " ==> " + mtThPos.ToString() + " != " + cpos.ToString() + " [" + Errtoller + "]");
                        CE.OnErrMotion(axis, CE.eCmdActNotSame);
                        return false;
                    }
                    break;
                }
            }
            return true;
        }

        static public bool MoveStageDicingWorking(int tn, string comment, int iDicingMode, int iStage, int iSpindle, double dStartPos, double dDicingDistance_X, double dDicingX_Spd, double dEndMargin, int iDirDicing)
        {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo mt = CM.GetMoveInfo(CM.StageX[iStage], CM.pSpindle1Cam_StageCenter);
            mt.Pos = dStartPos;
            if (iDirDicing == (int)eSawingDir.Down) mt.Pos -= (dDicingDistance_X + dEndMargin); //0 
            else mt.Pos += (dDicingDistance_X + dEndMargin); //1
            mt.Spd = dDicingX_Spd;
            mt.Acc = mt.Spd * 7;
            mt.Dec = mt.Spd * 7;
            mt.MoveTime = 20000;

            string sLocation = LogWR_.LogPos(CM.StageX[iStage], mt, "(ClsBASIC)StageDicingWorkingMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.StageX[iStage], mt, 0.01, false, true, false, "", sLog)) return false;

            if (iDicingMode == (int)eDicingMode.Dual)
            {
                for (int i = 0; i < 2; i++)
                {
                    CInt.Is[CInt.SawingCnt[i]] += 1;
                    BLADE_.UseCnt[(int)eSpindle.Sp1]++;
                    BLADE_.UseCnt[(int)eSpindle.Sp2]++;
                    BLADE_.UseLength[(int)eSpindle.Sp1] += (dDicingDistance_X + dEndMargin);
                    BLADE_.UseLength[(int)eSpindle.Sp2] += (dDicingDistance_X + dEndMargin);
                }
            }
            else
            {
                CInt.Is[CInt.SawingCnt[iSpindle]] += 1;
                if (iSpindle == (int)eSpindle.Sp1)
                {
                    BLADE_.UseCnt[(int)eSpindle.Sp1]++;
                    BLADE_.UseLength[(int)eSpindle.Sp1] += (dDicingDistance_X + dEndMargin);
                }
                else
                {
                    BLADE_.UseCnt[(int)eSpindle.Sp2]++;
                    BLADE_.UseLength[(int)eSpindle.Sp2] += (dDicingDistance_X + dEndMargin);
                }
            }
            return true;
        }

        public static void GetMarkPosition(int isCam, int iStage, int group, int channel, bool bFirst, ref dxyz GetMarkPos)
        {
            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            mt[0] = CM.AlignY;
            mt[1] = CM.AlignZ;
            mt[2] = CM.StageX[iStage];
            mt[3] = CM.StageT[iStage];

            ms[0] = CM.GetMoveInfo(mt[0], CM.StageCenter[iStage]);
            ms[1] = CM.GetMoveInfo(mt[1], CM.StageCenter[iStage]);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pMappingCam_StageCenter);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pMappingCam_StageCenter);

            //dxyt Offset = DEF.BufPreAlign; 25.1228 HK.PARK - 삭제 필요없음!
            double LensOffsetX = isCam != (int)eCAM.MappingLow ? 0 : CMC.Is[CMC.MappingHighLowScaleCamDistanceX];
            double LensOffsetY = isCam != (int)eCAM.MappingLow ? 0 : CMC.Is[CMC.MappingHighLowScaleCamDistanceY];
            double LensOffsetZ = isCam != (int)eCAM.MappingLow ? 0 : CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];

            int iPos = bFirst == true ? 0 : 1;
            ms[0].Pos = ms[0].Pos - DICING_.Pos[iStage, group, channel].Y[iPos] + LensOffsetY; //- Offset.y + LensOffsetY; 25.1228 HK.PARK - 삭제 필요없음!
            ms[2].Pos = ms[2].Pos - DICING_.Pos[iStage, group, channel].X[iPos] + LensOffsetX; //- Offset.x + LensOffsetX;
            ms[1].Pos = DICING_.Pos[iStage, group, channel].Z[iPos] + LensOffsetZ;
            ms[3].Pos = DICING_.Pos[iStage, group, channel].T[iPos];

            GetMarkPos.x = ms[2].Pos;
            GetMarkPos.y = ms[0].Pos;
        }
        static public bool MoveMappingCamMark(int tn, string comment, int isCam, int iStage, int iGroup, int iChannel, bool bFirst, bool UseLowCam = false) {
            if (!ChkRunMode(tn)) return false;
            //스테이즈 로더/언로더 위치에서 피커 다운되어 있으면 인터락 처리 추가 해야함.
            //스테이즈 spindle 위치에서 spindle z 다운되어 있으면 인터락 처리 추가 해야함.

            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { true, true, true, true }; // false -> true  !! (250927 HK.PARK 변경)!
            string[] cmds = { "", "", "", "" };

            mt[0] = CM.AlignY;
            mt[1] = CM.AlignZ;
            mt[2] = CM.StageX[iStage];
            mt[3] = CM.StageT[iStage];

            //dxyt Offset = DEF.BufPreAlign; 25.1228 HK.PARK - 삭제 필요없음!
            double LensOffsetX = isCam != (int)eCAM.MappingLow ? 0 : CMC.Is[CMC.MappingHighLowScaleCamDistanceX];
            double LensOffsetY = isCam != (int)eCAM.MappingLow ? 0 : CMC.Is[CMC.MappingHighLowScaleCamDistanceY];
            double LensOffsetZ = isCam != (int)eCAM.MappingLow ? 0 : CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];

            ms[0] = CM.GetMoveInfo(mt[0], CM.StageCenter[iStage]);
            ms[1] = CM.GetMoveInfo(mt[1], CM.StageCenter[iStage]);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pMappingCam_StageCenter);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pMappingCam_StageCenter);

            int iPos = bFirst == true ? 0 : 1;
            ms[0].Pos = ms[0].Pos - DICING_.Pos[iStage, iGroup, iChannel].Y[iPos] + LensOffsetY; //- Offset.y + LensOffsetY; 25.1228 HK.PARK - 삭제 필요없음!
            ms[2].Pos = ms[2].Pos - DICING_.Pos[iStage, iGroup, iChannel].X[iPos] + LensOffsetX; //- Offset.x + LensOffsetX;
            ms[1].Pos = DICING_.Pos[iStage, iGroup, iChannel].Z[iPos] + LensOffsetZ;
            ms[3].Pos = DICING_.Pos[iStage, iGroup, iChannel].T[iPos];

            if (UseLowCam) {
                double posX = bFirst ? DICING_.Result.Cut[iStage, iGroup, iChannel].LowPoint1.x : DICING_.Result.Cut[iStage, iGroup, iChannel].LowPoint2.x; ;
                double posY = bFirst ? DICING_.Result.Cut[iStage, iGroup, iChannel].LowPoint1.y : DICING_.Result.Cut[iStage, iGroup, iChannel].LowPoint2.y;
                double posZ = bFirst ? DICING_.Result.Cut[iStage, iGroup, iChannel].LowPoint1.z : DICING_.Result.Cut[iStage, iGroup, iChannel].LowPoint2.z;
                double posT = DICING_.Result.Cut[iStage, iGroup, iChannel].LowCamT;

                ms[2].Pos = posX - CMC.Is[CMC.MappingHighLowScaleCamDistanceX]; //- Offset.x - CMC.Is[CMC.MappingHighLowScaleCamDistanceX]; 25.1228 HK.PARK - 삭제 필요없음!
                ms[0].Pos = posY - CMC.Is[CMC.MappingHighLowScaleCamDistanceY]; //- Offset.y - CMC.Is[CMC.MappingHighLowScaleCamDistanceY];
                ms[1].Pos = posZ - CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];
                ms[3].Pos = posT;
            }

            if (!C.Mapping.CheckMappingCamShutter(tn, "MappingCamMarkPosMove_MappingCamShutterOpen")) return false;
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)MappingCamMarkPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool MoveCamMark(int tn, string comment, int iCam, int iStage, int iGroup, int iChannel, bool bFirst) {
            if (!ChkRunMode(tn)) return false;
            //스테이즈 로더/언로더 위치에서 피커 다운되어 있으면 인터락 처리 추가 해야함.
            //스테이즈 spindle 위치에서 spindle z 다운되어 있으면 인터락 처리 추가 해야함.

            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { "", "", "", "" };
            //dxyt Offset = DEF.BufPreAlign; 25.1228 HK.PARK - 삭제 필요없음!
            //25.1223 hk.park 고/저배율 방향 확인 !
            double LensOffsetX = iCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceX] : 0;
            double LensOffsetY = iCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceY] : 0;
            double LensOffsetZ = iCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceZ] : 0;
            int iPos = bFirst == true ? 0 : 1;
            if (iCam == (int)eCAM.Mapping || iCam == (int)eCAM.MappingLow) {
                mt[0] = CM.AlignY;
                mt[1] = CM.AlignZ;
            }
            else if (iCam == (int)eCAM.Spindle1) {
                mt[0] = CM.SpindleY1;
                mt[1] = CM.SpindleZ1;
            }
            else if (iCam == (int)eCAM.Spindle2) {
                mt[0] = CM.SpindleY2;
                mt[1] = CM.SpindleZ2;
            }
            else return false;

            mt[2] = CM.StageX[iStage];
            mt[3] = CM.StageT[iStage];

            ms[0] = CM.GetMoveInfo(mt[0], CM.StageCenter[iStage]);
            ms[1] = CM.GetMoveInfo(mt[1], CM.StageCenter[iStage]);

            //0=Y(CAM),1=Z(CAM),2=X(STAGE),3=T(STAGE)
            if ((iCam == (int)eCAM.Mapping) || ((iCam == (int)eCAM.MappingLow))) {
                ms[1].Pos = DICING_.Pos[iStage, iGroup, iChannel].Z[iPos] + LensOffsetZ;
                ms[1].Spd = 100;
                ms[1].Acc = ms[1].Spd * 7;
                ms[1].Dec = ms[1].Spd * 7;
                ms[1].MoveTime = 10000;

                ms[2] = CM.GetMoveInfo(mt[2], CM.pMappingCam_StageCenter);
                ms[3] = CM.GetMoveInfo(mt[3], CM.pMappingCam_StageCenter);

                if (!C.Mapping.CheckMappingCamShutter(tn, "CamMarkPosMove_MappingCamShutterOpen")) return false;
            }
            else if (iCam == (int)eCAM.Spindle1) {
                ms[1].Pos = CM.DATA[mt[1], CM.StageCenter[iStage]].Pos;
                ms[2] = CM.GetMoveInfo(mt[2], CM.pSpindle1Cam_StageCenter);
                ms[3] = CM.GetMoveInfo(mt[3], CM.pSpindle1Cam_StageCenter);
            }
            else {
                ms[1].Pos = CM.DATA[mt[1], CM.StageCenter[iStage]].Pos;
                ms[2] = CM.GetMoveInfo(mt[2], CM.pSpindle2Cam_StageCenter);
                ms[3] = CM.GetMoveInfo(mt[3], CM.pSpindle2Cam_StageCenter);
            }

            //0=Y(CAM),1=Z(CAM),2=X(STAGE),3=T(STAGE)
            if (iCam == (int)eCAM.Spindle2) {
                ms[0].Pos = ms[0].Pos + DICING_.Pos[iStage, iGroup, iChannel].Y[iPos]; // + Offset.y;  25.1228 HK.PARK - 삭제 필요없음!
            }
            else {
                ms[0].Pos = ms[0].Pos - DICING_.Pos[iStage, iGroup, iChannel].Y[iPos] + LensOffsetY; // - Offset.y + LensOffsetY;
            }
            ms[2].Pos = ms[2].Pos - DICING_.Pos[iStage, iGroup, iChannel].X[iPos] + LensOffsetX; // - Offset.x + LensOffsetX;
            ms[3].Pos = DICING_.Pos[iStage, iGroup, iChannel].T[0];

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)CamMarkPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool MoveCamLens(int tn, string comment, int iCam, int iStage)
        {
            if (!ChkRunMode(tn)) return false;
            //스테이즈 로더/언로더 위치에서 피커 다운되어 있으면 인터락 처리 추가 해야함.
            //스테이즈 spindle 위치에서 spindle z 다운되어 있으면 인터락 처리 추가 해야함.

            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { "", "", "", "" };
            double LensOffsetX;
            double LensOffsetY;
            double LensOffsetZ;
            if (iCam == (int)eCAM.Mapping) {
                LensOffsetX = -CMC.Is[CMC.MappingHighLowScaleCamDistanceX];
                LensOffsetY = -CMC.Is[CMC.MappingHighLowScaleCamDistanceY];
                LensOffsetZ = -CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];
            }
            else if (iCam == (int)eCAM.MappingLow) {
                LensOffsetX = CMC.Is[CMC.MappingHighLowScaleCamDistanceX];
                LensOffsetY = CMC.Is[CMC.MappingHighLowScaleCamDistanceY];
                LensOffsetZ = CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];
            }
            else return false;

            mt[0] = CM.AlignY;
            mt[1] = CM.AlignZ;
            mt[2] = CM.StageX[iStage];
            mt[3] = CM.StageT[iStage];

            if (!C.Mapping.CheckMappingCamShutter(tn, "CamLensPosMove_MappingCamShutterOpen")) return false;

            ms[0] = CM.GetMoveInfo(mt[0], CM.StageCenter[iStage]);
            ms[1] = CM.GetMoveInfo(mt[1], CM.StageCenter[iStage]);
            //0=Y(CAM),1=Z(CAM),2=X(STAGE),3=T(STAGE)
            ms[2] = CM.GetMoveInfo(mt[2], CM.pMappingCam_StageCenter);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pMappingCam_StageCenter);

            ms[0].Pos = LAB_.GetActPos(mt[0]) + LensOffsetY;
            ms[1].Pos = LAB_.GetActPos(mt[1]) + LensOffsetZ;
            ms[2].Pos = LAB_.GetActPos(mt[2]) + LensOffsetX;
            ms[3].Pos = LAB_.GetActPos(mt[3]);

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)CamLensPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool CamMarkMove(int tn, string comment, int mX, int mY, int mT, double dPosX, double dPosY, double dPosT)
        {
            if (!ChkRunMode(tn)) return false;
            //스테이즈 로더/언로더 위치에서 피커 다운되어 있으면 인터락 처리 추가 해야함.
            //스테이즈 spindle 위치에서 spindle z 다운되어 있으면 인터락 처리 추가 해야함.

            stMoveInfo[] ms = new stMoveInfo[3];
            int[] mt = new int[3];
            double[] toller = { 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false };
            bool[] bNoChange = { false, false, false };
            bool[] bDontStop = { false, false, false };
            string[] cmds = { "", "", "" };

            mt[0] = mX;
            mt[1] = mY;
            mt[2] = mT;

            ms[0] = CM.GetMoveInfo(mt[0], CM.pStage1_Center);
            ms[1] = CM.GetMoveInfo(mt[1], CM.pStage1_Center);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pMappingCam_StageCenter);

            ms[0].Pos = dPosX;
            ms[1].Pos = dPosY;
            ms[2].Pos = dPosT;

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)CamMarkMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        #endregion "MAPPING/STAGE/SPINDLE 모션 구동 함수(DICING 관련 구동부)"

        public static bool MoveMeasureXYTZ(int tn, string comment, int nSTAGE, double PosX, double PosY, double PosT, double PosZ)
        {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { "", "", "", "" };

            mt[0] = CM.StageX[nSTAGE];
            mt[1] = CM.AlignY;
            mt[2] = CM.AlignZ;
            mt[3] = CM.StageT[nSTAGE];

            ms[0] = CM.GetMoveInfo(mt[0], CM.pMappingCam_StageCenter);
            ms[1] = CM.GetMoveInfo(mt[1], CM.StageCenter[nSTAGE]);
            ms[2] = CM.GetMoveInfo(mt[2], CM.StageCenter[nSTAGE]);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pMappingCam_StageCenter);

            ms[0].Pos = PosX + CMC.Is[CMC.WarpageSensorMappingCamOffsetX];
            ms[1].Pos = PosY + CMC.Is[CMC.WarpageSensorMappingCamOffsetY];
            ms[2].Pos = PosZ;
            ms[3].Pos = PosT;

            ms[0].Spd = CMC.Is[CMC.MeausreMovingSpdX];
            ms[1].Spd = CMC.Is[CMC.MeausreMovingSpdY];
            ms[0].Acc = CMC.Is[CMC.MeausreMovingSpdX] * 7;
            ms[1].Acc = CMC.Is[CMC.MeausreMovingSpdY] * 7;
            ms[0].Dec = CMC.Is[CMC.MeausreMovingSpdX] * 7;
            ms[1].Dec = CMC.Is[CMC.MeausreMovingSpdY] * 7;

            if (!C.Mapping.CheckMappingCamShutter(tn, "MoveWarpageMeasureXYTZ_MappingCamShutterOpen")) return false;

            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)MoveWarpageMeasureXYTZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            UTIL_.DELAY((int)CMC.Is[CMC.MeasureDelay]);
            return true;
        }
        ////현재 프로브가 보는 위치로 맵핑 카메라 이송
        public static bool MoveMeasureStageCenter(int tn, string comment, int nSTAGE, bool MappingCamView = true)
        {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo[] ms = new stMoveInfo[3];
            int[] mt = new int[3];
            double[] toller = { 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false };
            bool[] bNoChange = { false, false, false };
            bool[] bDontStop = { false, false, false };
            string[] cmds = { "", "", "" };

            mt[0] = CM.StageX[nSTAGE];
            mt[1] = CM.AlignY;
            mt[2] = CM.AlignZ;

            ms[0] = CM.GetMoveInfo(mt[0], CM.pMappingCam_StageCenter);
            ms[1] = CM.GetMoveInfo(mt[1], CM.StageCenter[nSTAGE]);
            ms[2] = CM.GetMoveInfo(mt[2], CM.StageCenter[nSTAGE]);

            ms[0].Pos = CM.STS[CM.StageX[nSTAGE]].CurrentPosition;
            ms[1].Pos = CM.STS[CM.AlignY].CurrentPosition;
            ms[2].Pos = CM.DATA[CM.AlignZ, CM.pRdy].Pos;

            if (MappingCamView) {
                ms[0].Pos = ms[0].Pos - CMC.Is[CMC.WarpageSensorMappingCamOffsetX];
                ms[1].Pos = ms[1].Pos - CMC.Is[CMC.WarpageSensorMappingCamOffsetY];
            } // 레이져 센서 -> 맵핑 카메라 
            else {
                ms[0].Pos = ms[0].Pos + CMC.Is[CMC.WarpageSensorMappingCamOffsetX];
                ms[1].Pos = ms[1].Pos + CMC.Is[CMC.WarpageSensorMappingCamOffsetY];
            } // 맵핑 카메라 -> 레이져 센서

            if (!C.Mapping.CheckMappingCamShutter(tn, "WarpageStageCenterPosMove_MappingCamShutterOpen")) return false;
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)WarpageStageCenterPosMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        public static bool MoveStageChuckMeasure(int tn, string comment, int nSTAGE, double xpos, double ypos, double zpos)
        {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo[] ms = new stMoveInfo[3];
            int[] mt = new int[3];
            double[] toller = { 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false };
            bool[] bNoChange = { false, false, false };
            bool[] bDontStop = { false, false, false };
            string[] cmds = { "", "", "" };

            mt[0] = CM.StageX[nSTAGE];
            mt[1] = CM.AlignY;
            mt[2] = CM.AlignZ;

            ms[0] = CM.GetMoveInfo(mt[0], CM.pMappingCam_StageCenter);
            ms[1] = CM.GetMoveInfo(mt[1], CM.StageCenter[nSTAGE]);
            ms[2] = CM.GetMoveInfo(mt[2], CM.StageCenter[nSTAGE]);

            ms[0].Pos = xpos;
            ms[1].Pos = ypos;
            ms[2].Pos = zpos;

            if (!C.Mapping.CheckMappingCamShutter(tn, "MoveStageChuckMeasure_MappingCamShutterOpen")) return false;
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)MoveStageChuckMeasure");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        #endregion "WORK STAGE"

        #region "다이싱"
        public static void ResetSawingCount()
        {
            CInt.Is[CInt.SawingCnt1] = 0;
            CInt.Is[CInt.SawingCnt2] = 0;
        }
        public static void ResetDicingAttachCount(eTable nSTAGE)
        {
            CInt.Is[CInt.CurPi[(int)nSTAGE]] = 0;
            CInt.Is[CInt.CurCh[(int)nSTAGE]] = 0;
            CInt.Is[CInt.CurSawCnt[(int)nSTAGE]] = 0;
            CInt.Is[CInt.SawingCnt[(int)nSTAGE]] = 0;
        }
        public static void ChuckCleanning(int tn, eTable nSTAGE, eChuckClean nCleanSelect)
        {
            int WaterCnt = 0, AirCnt = 0;
            bool WaterAir1 = false, WaterAir2 = false, Air1 = false, Air2 = false;
            if (eChuckClean.Before == nCleanSelect)
            {
                if (CMC.Is[CMC.UseBeforeStageCleaning] == (int)eUSE.NotUse) return;
                WaterCnt = (int)CMC.Is[CMC.BeforPressingChuckWaterCleanCnt];
                AirCnt = (int)CMC.Is[CMC.BeforPressingChuckAirCleanCnt];
                WaterAir1 = CMC.Is[CMC.BeforPressingChuckWater_Air1] == (int)eUSE.Use ? true : false;
                WaterAir2 = CMC.Is[CMC.BeforPressingChuckWater_Air2] == (int)eUSE.Use ? true : false;
                Air1 = CMC.Is[CMC.BeforePressingChuckAir1] == (int)eUSE.Use ? true : false;
                Air2 = CMC.Is[CMC.BeforePressingChuckAir2] == (int)eUSE.Use ? true : false;
            }
            else if (eChuckClean.After == nCleanSelect)
            {
                if (CMC.Is[CMC.UseAfterStageCleaning] == (int)eUSE.NotUse) return;
                WaterCnt = (int)CMC.Is[CMC.AfterPressingChuckWaterCleanCnt];
                AirCnt = (int)CMC.Is[CMC.AfterPressingChuckAirCleanCnt];
                WaterAir1 = CMC.Is[CMC.AfterPressingChuckWater_Air1] == (int)eUSE.Use ? true : false;
                WaterAir2 = CMC.Is[CMC.AfterPressingChuckWater_Air2] == (int)eUSE.Use ? true : false;
                Air1 = CMC.Is[CMC.AfterPressingChuckAir1] == (int)eUSE.Use ? true : false;
                Air2 = CMC.Is[CMC.AfterPressingChuckAir2] == (int)eUSE.Use ? true : false;
            }
            int iCnt = 0;
            string sOffset;
            CBit.Set(tn, CBit.ChuckClean[(int)nSTAGE], true, (nSTAGE).ToString() + " 척 크리닝 작업 진행");
            StageBlow((int)nSTAGE, true);
            for (int i = 0; i < WaterCnt; i++)
            { // 세척
                StageAirWater(nSTAGE, WaterAir1, true, WaterAir2);
                iCnt++;
                if ((iCnt % 2) == 0) sOffset = "offset=" + CMC.Is[CMC.StageCleanningAngle].ToString(); //th 회전 +/- 5도 왔다갔다함
                else sOffset = "offset=-" + CMC.Is[CMC.StageCleanningAngle].ToString();
                while (!MoveStageCleanStartPos(tn, nSTAGE, sOffset, "Move" + nSTAGE.ToString() + "CleanStartPos")) ;
                CDO.Is[CDO.StageWorkBlow[(int)nSTAGE]] = true;
                while (!MoveStageCleanning(tn, nSTAGE, "Move" + nSTAGE.ToString() + "CleanStartPos")) ;
            }
            iCnt = 0;
            for (int i = 0; i < AirCnt; i++)
            { //에어
                StageAirWater(nSTAGE, Air1, false, Air2);
                iCnt++;
                if ((iCnt % 2) == 0) sOffset = "offset=" + CMC.Is[CMC.StageCleanningAngle].ToString(); //5"; //th 회전 +/- 5도 왔다갔다함
                else sOffset = "offset=-" + CMC.Is[CMC.StageCleanningAngle].ToString(); //5";
                while (!MoveStageCleanStartPos(tn, nSTAGE, sOffset, "Move" + nSTAGE.ToString() + "CleanStartPos")) ;
                CDO.Is[CDO.StageWorkBlow[(int)nSTAGE]] = true;
                while (!MoveStageCleanning(tn, nSTAGE, "Move" + nSTAGE.ToString() + "CleanStartPos")) ;
            }
            StageAirWater(nSTAGE, false, false);
            StageBlow((int)nSTAGE, false);
            CBit.Set(tn, CBit.ChuckClean[(int)nSTAGE], false, (nSTAGE).ToString() + " 척 크리닝 작업 진행 완료");
        }

        public static void WorkedSheetCleanning(int tn, eTable nSTAGE)
        {
            int iCnt = 0;
            bool Air1 = CMC.Is[CMC.WorkedWater_Air1] == (int)eUSE.Use ? true : false; // 기존 에어 커튼
            bool Air2 = CMC.Is[CMC.WorkedWater_Air2] == (int)eUSE.Use ? true : false; // 추가 에어 커튼
            string sOffset;
            for (int i = 0; i < (int)CMC.Is[CMC.WorkedWaterCleanCnt]; i++)
            {
                StageAirWater(nSTAGE, Air1, true, Air2);
                iCnt++;
                if ((iCnt % 2) == 0) sOffset = "offset=" + CMC.Is[CMC.StageCleanningAngle].ToString(); //5"; //th 회전 +/- 5도 왔다갔다함
                else sOffset = "offset=-" + CMC.Is[CMC.StageCleanningAngle].ToString(); //5";
                while (!MoveStageCleanStartPos(tn, nSTAGE, sOffset, "Move" + ((eTable)nSTAGE).ToString() + "CleanStartPos")) ;
                while (!MoveStageCleanning(tn, nSTAGE, ((eTable)nSTAGE).ToString() + "CleanStartPos")) ;
            } // SHEET WATER CLEANING REPEAT COUNT

            Air1 = CMC.Is[CMC.WorkedAir1] == (int)eUSE.Use ? true : false; //true;
            Air2 = CMC.Is[CMC.WorkedAir2] == (int)eUSE.Use ? true : false; //false;
            for (int i = 0; i < (int)CMC.Is[CMC.WorkedCleanCnt]; i++)
            {
                StageAirWater(nSTAGE, Air1, false, Air2);
                iCnt++;
                if ((iCnt % 2) == 0) sOffset = "offset=" + CMC.Is[CMC.StageCleanningAngle].ToString(); //5"; //th 회전 +/- 5도 왔다갔다함
                else sOffset = "offset=-" + CMC.Is[CMC.StageCleanningAngle].ToString(); //5";
                while (!MoveStageCleanStartPos(tn, nSTAGE, sOffset, "Move" + ((eTable)nSTAGE).ToString() + "CleanStartPos")) ;
                while (!MoveStageCleanning(tn, nSTAGE, ((eTable)nSTAGE).ToString() + "CleanStartPos")) ;
            } // SHEET AIR CLEANING REPEAT COUNT
            StageAirWater(nSTAGE, false, false);
        }

        public static bool ChkSignleSpindleRPM(eSpindle nSP, double RPM)
        {
            double dSetRPM = 0;
            if (!Iverter.ChkSpindleDicingRPM((int)nSP, RPM, ref dSetRPM)) return false;
            return true;
        }
        public static bool ChkDualSpindleRPM(double Sp1RPM, double Sp2RPM)
        {
            double dSetSp1RPM = 0, dSetSp2RPM = 0;
            if (!Iverter.AllChkSpindleDicingRPM(Sp1RPM, Sp2RPM, ref dSetSp1RPM, ref dSetSp2RPM)) return false; //스핀들 회전 상태 확인
            return true;
        }

        public static void DualCountComplete(eTable nSTAGE, int Group, int Chanel, long Spindle1Cnt, long Spindle2Cnt)
        {
            if (Spindle1Cnt >= 0)
            {
                DICING_.Result.Sp1[(int)nSTAGE, Group, Chanel, Spindle1Cnt].cut = false;
            }
            if (Spindle2Cnt >= 0)
            {
                DICING_.Result.Sp2[(int)nSTAGE, Group, Chanel, Spindle2Cnt].cut = false;
            }
        }

        public static int WorkDualDicingCuttingMode(int isSTAGE)
        {
            for (int i = 0; i < DICING_.cntGroup; i++)
            {
                for (int j = 0; j < DICING_.cntCh; j++)
                {
                    if (DICING_.DualSafeOverLoad[isSTAGE, j])
                    {
                        if (!CBit.Is[CBit.ChkSpindleRecovery]) DICING_.DualCutMode[isSTAGE, j] = (int)eCuttingMode.Z1;
                        else DICING_.DualCutMode[isSTAGE, j] = (int)eCuttingMode.Z2;
                    }
                    else
                    {
                        DICING_.DualCutMode[isSTAGE, j] = DICING_.Saw[j].Mode;
                    }
                }
            }
            return 0;
        } //두얼 다이싱 가공(cut) 모드 갱신 함수

        #region >> 다이싱 가공 위치 연산
        public static void IniSawingData(eTable nSTAGE)
        {
            for (int g = 0; g < DICING_.cntGroup; g++)
            {
                for (int c = 0; c < DICING_.cntCh; c++)
                {
                    for (int z = 0; z < DICING_.cntMaxCut; z++)
                    {
                        DICING_.Result.Sp1[(int)nSTAGE, g, c, z].x = 0;
                        DICING_.Result.Sp1[(int)nSTAGE, g, c, z].y = 0;
                        DICING_.Result.Sp1[(int)nSTAGE, g, c, z].t = 0;
                        DICING_.Result.Sp1[(int)nSTAGE, g, c, z].dir = 0;
                        DICING_.Result.Sp1[(int)nSTAGE, g, c, z].cut = false;

                        DICING_.Result.Sp2[(int)nSTAGE, g, c, z].x = 0;
                        DICING_.Result.Sp2[(int)nSTAGE, g, c, z].y = 0;
                        DICING_.Result.Sp2[(int)nSTAGE, g, c, z].t = 0;
                        DICING_.Result.Sp2[(int)nSTAGE, g, c, z].dir = 0;
                        DICING_.Result.Sp2[(int)nSTAGE, g, c, z].cut = false;
                    }
                    DICING_.DualSafeOverLoad[(int)nSTAGE, c] = false;
                }
            }
        }
        public static void StandardPoint(eTable nSTAGE, ref dxy MappingCamStageCenter, ref dxy Sp1CamStageCenter, ref dxy Sp1CamBladeDistance, ref dxy Sp2CamStageCenter, ref dxy Sp2CamBladeDistance)
        {
            IniSawingData(nSTAGE);

            MappingCamStageCenter.x = CM.DATA[CM.StageX[(int)nSTAGE], CM.pMappingCam_StageCenter].Pos;
            MappingCamStageCenter.y = CM.DATA[CM.AlignY, CM.StageCenter[(int)nSTAGE]].Pos;

            Sp1CamStageCenter.x = CM.DATA[CM.StageX[(int)nSTAGE], CM.pSpindle1Cam_StageCenter].Pos;
            Sp1CamStageCenter.y = CM.DATA[CM.SpindleY1, CM.StageCenter[(int)nSTAGE]].Pos;

            Sp1CamBladeDistance.x = CMC.Is[CMC.StageSp1CamCutLineDistanceX[(int)nSTAGE]];
            Sp1CamBladeDistance.y = 0;

            Sp2CamStageCenter.x = CM.DATA[CM.StageX[(int)nSTAGE], CM.pSpindle2Cam_StageCenter].Pos;
            Sp2CamStageCenter.y = CM.DATA[CM.SpindleY2, CM.StageCenter[(int)nSTAGE]].Pos;

            Sp2CamBladeDistance.x = CMC.Is[CMC.StageSp2CamCutLineDistanceX[(int)nSTAGE]];
            Sp2CamBladeDistance.y = 0;

            IniSawingData(nSTAGE);
        }

        public static void GetDualDicingData(eTable nSTAGE)
        {
            if (bMF)
            { // 20170118
                if (CBit.Is[CBit.St2DicingStart]) return; //메뉴얼 가공중에 일시정지는 컷데이터 초기화를 안함 
            }
            string sLOG = nSTAGE.ToString() + ETC.NewLine + "Dual" + ETC.NewLine;
            string LogCal = sLOG;
            double dSafeLength;
            int SafeMaxCnt;
            int SP1StartCnt, SP1EndCnt, SP2StartCnt, SP2EndCnt, SafeIndex;
            bool NotDirCheck;
            StandardPoint(nSTAGE, ref GetMapCamStageCenter, ref GetSp1CamStageCenter, ref GetSp1CamBladeDistance, ref GetSp2CamStageCenter, ref GetSp2CamBladeDistance);
            CDbl.Is[CDbl.Sp1CamCenterY[(int)nSTAGE]] = GetSp1CamStageCenter.y;
            CDbl.Is[CDbl.Sp2CamCenterY[(int)nSTAGE]] = GetSp2CamStageCenter.y;
            CDbl.Is[CDbl.MappingCenterY[(int)nSTAGE]] = GetMapCamStageCenter.y;
            for (int g = 0; g < DICING_.GroupCnt + 1; g++)
            {
                sLOG += "Group" + g.ToString() + ETC.NewLine; LogCal += "Group" + g.ToString() + ETC.NewLine;
                for (int c = 0; c < DICING_.ChannelCnt + 1; c++)
                {
                    sLOG += "Ch" + c.ToString() + ETC.NewLine; LogCal += "Ch" + c.ToString() + ETC.NewLine;
                    sLOG += "Total" + DICING_.Saw[c].Total.ToString() + ETC.NewLine; LogCal += "Total" + DICING_.Saw[c].Total.ToString() + ETC.NewLine;
                    dSafeLength = CMC.Is[CMC.SpindleSefetyPitch];
                    if (DICING_.Saw[c].Mode == (int)eCuttingMode.Z1)
                    {
                        CBit.Is[CBit.ChkSpindleRecovery] = false;
                        dSafeLength = 9999;
                    } // sp1만 컷팅함.
                    else if (DICING_.Saw[c].Mode == (int)eCuttingMode.Z2)
                    {
                        CBit.Is[CBit.ChkSpindleRecovery] = false;
                        dSafeLength = 9999;
                    } // sp2만 컷팅함.

                    if (CBit.Is[CBit.ChkSpindleRecovery] && DICING_.Saw[c].Mode == (int)eCuttingMode.Dual)
                    {
                        if ((((DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast) * DICING_.Saw[c].Pitch / 2) > dSafeLength) || (dSafeLength == 9999)) { }//안전거리 확보
                        else CBit.Is[CBit.ChkSpindleRecovery] = false; //안전거리 미확보!  
                    } // 스핀들2번이 더 많이 짜르지만 인터락 피치 보다 작으면 무조건 스핀들1번이 많이 짜르게 변경함! 아니면 sp1/sp2 충돌함!

                    if ((((DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast) * DICING_.Saw[c].Pitch / 2) > dSafeLength) || (dSafeLength == 9999))
                    { //안전거리 확보  
                        if (DICING_.Saw[c].Mode == (int)eCuttingMode.Dual)
                        {
                            if (((DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast) % 2) == 0)
                            { //짝수 반띵
                                SP1StartCnt = 0;
                                SP1EndCnt = (DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast) / 2;
                                SP2StartCnt = SP1EndCnt;
                                SP2EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                                SafeMaxCnt = SP1EndCnt;
                                NotDirCheck = true;
                            } //짝수 반띵
                            else
                            { //홀수
                                SP1StartCnt = 0;
                                //우선 스킵 sp2가 많이 컷팅하고 스킵 첫마지막 잇을경우.. 확인 필요~
                                //if (!CBit.Is[CBit.ChkSpindleRecovery])  SP1EndCnt = ((DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast) / 2) + 1;                         //스핀들1 더 가공[->방향(기본방향)]
                                //else                                    SP1EndCnt = (int)Math.Truncate((double)(DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast) / 2);   //스핀들2 더 가공[<-방향(역으로 연산)]
                                SP1EndCnt = ((DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast) / 2) + 1; // 임시

                                SP2StartCnt = SP1EndCnt;
                                SP2EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                                SafeMaxCnt = SP1EndCnt; //!CBit.Is[CBit.ChkSpindleRecovery] ? SP1EndCnt : SP2EndCnt - SP2StartCnt;
                                NotDirCheck = false;
                            } //홀수
                        } //두얼 다이싱
                        else
                        {
                            if (DICING_.Saw[c].Mode == (int)eCuttingMode.Z1)
                            {
                                SP1StartCnt = 0;
                                SP1EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                                SP2StartCnt = 0;
                                SP2EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                                SafeMaxCnt = SP1EndCnt;
                                NotDirCheck = true;
                            } // 스핀들1
                            else
                            {
                                SP1StartCnt = 0;
                                SP1EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                                SP2StartCnt = 0;
                                SP2EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                                SafeMaxCnt = SP2EndCnt;
                                NotDirCheck = true;
                            } // 스핀들2
                        } //싱글 다이싱
                    } // 안전거리 확보
                    else
                    { //안전거리 미확보
                        if (dSafeLength == 9999) SafeIndex = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                        else SafeIndex = (int)(CMC.Is[CMC.SpindleSefetyPitch] / DICING_.Saw[c].Pitch) + 1 + DICING_.Saw[c].SkipFirst;

                        if (SafeIndex > DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast)
                        {
                            DICING_.DualSafeOverLoad[(int)nSTAGE, c] = true;
                            SafeIndex = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                        }

                        SP1StartCnt = 0;
                        //if (!CBit.Is[CBit.ChkSpindleRecovery]){
                        SP1EndCnt = SafeIndex;
                        if (SP1EndCnt == DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast)
                        {
                            SP2StartCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast + 1;
                            SP2EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast + 1;
                        }
                        else
                        {
                            SP2StartCnt = SP1EndCnt;
                            SP2EndCnt = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                        }
                        SafeMaxCnt = SP1EndCnt;
                        //} //스핀들1 더 가공[->방향(기본방향)]
                        //else{
                        //    SP1EndCnt   = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast - SafeIndex;
                        //    SP2StartCnt = SP1EndCnt;
                        //    SP2EndCnt   = DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast;
                        //    SafeMaxCnt  = SP2EndCnt - SP2StartCnt;
                        //} //스핀들2 더 가공[<-방향(역으로 연산)]
                        NotDirCheck = false;
                    }//안전거리 미확보
                    DICING_.Result.Cut[(int)nSTAGE, g, c].SP1Start = SP1StartCnt;
                    DICING_.Result.Cut[(int)nSTAGE, g, c].SP1End = SP1EndCnt;
                    DICING_.Result.Cut[(int)nSTAGE, g, c].SP2Start = SP2StartCnt;
                    DICING_.Result.Cut[(int)nSTAGE, g, c].SP2End = SP2EndCnt;
                    sLOG += "Sp1" + ETC.cspTab + "Start" + ETC.cspTab + SP1StartCnt.ToString() + ETC.cspTab + "End" + ETC.cspTab + SP1EndCnt.ToString() + ETC.NewLine;
                    sLOG += "Sp2" + ETC.cspTab + "Start" + ETC.cspTab + SP2StartCnt.ToString() + ETC.cspTab + "End" + ETC.cspTab + SP2EndCnt.ToString() + ETC.NewLine;

                    LogCal += "Sp1" + ETC.cspTab + "Start" + ETC.cspTab + SP1StartCnt.ToString() + ETC.cspTab + "End" + ETC.cspTab + SP1EndCnt.ToString() + ETC.NewLine +
                              "Sp2" + ETC.cspTab + "Start" + ETC.cspTab + SP2StartCnt.ToString() + ETC.cspTab + "End" + ETC.cspTab + SP2EndCnt.ToString() + ETC.NewLine;

                    LogCal += "TopLength" + ETC.cspTab + DICING_.Result.Cut[(int)nSTAGE, g, c].TopLength.ToString() + ETC.NewLine +
                              "BtmLength" + ETC.cspTab + DICING_.Result.Cut[(int)nSTAGE, g, c].BtmLength.ToString() + ETC.NewLine +
                              "Offset" + ETC.cspTab + DICING_.Result.Cut[(int)nSTAGE, g, c].OffsetY.ToString() + ETC.NewLine +
                              "OffsetY" + ETC.cspTab + DICING_.Result.Cut[(int)nSTAGE, g, c].IndexOffsetY.ToString() + ETC.NewLine;

                    double OffsetY1;
                    double OffsetY2;
                    int AddIndex = 1;
                    for (int p = 0; p < SafeMaxCnt; p++)
                    {
                        if (NotDirCheck)
                        {
                            DICING_.Result.Cut[(int)nSTAGE, g, c].CountMode = (int)eCntMode.Half;
                            OffsetY1 = DICING_.Result.Offset[(int)nSTAGE, g, c, p].y;
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y = DICING_.Result.Standard[(int)nSTAGE, g, c, p].y + (GetSp1CamStageCenter.y - GetMapCamStageCenter.y) + GetSp1CamBladeDistance.y + OffsetY1;
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].t = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, p].t;
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut = true;

                            OffsetY2 = DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].y;
                            DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y = GetSp2CamStageCenter.y - (DICING_.Result.Standard[(int)nSTAGE, g, c, SP2StartCnt + p].y - GetMapCamStageCenter.y) + GetSp2CamBladeDistance.y - OffsetY2;
                            DICING_.Result.Sp2[(int)nSTAGE, g, c, p].t = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].t;
                            DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut = true;
                        } // 싱글 또는 두얼 다이싱 경우 짝수 반띵
                        else
                        {
                            //if (!CBit.Is[CBit.ChkSpindleRecovery]){
                            //    DICING_.Result.Cut[(int)nSTAGE, g, c].CountMode     = (int)eCntMode.AddSp1;
                            //    OffsetY1                                            = DICING_.Result.Offset[(int)nSTAGE, g, c, p].y;
                            //    DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y          = DICING_.Result.Standard[(int)nSTAGE, g, c, p].y + (GetSp1CamStageCenter.y - GetMapCamStageCenter.y) + GetSp1CamBladeDistance.y + OffsetY1;
                            //    DICING_.Result.Sp1[(int)nSTAGE, g, c, p].t          = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, p].t;
                            //    DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut        = true;
                            //    
                            //    OffsetY2                                            = DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].y;
                            //    DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y          = GetSp2CamStageCenter.y - (DICING_.Result.Standard[(int)nSTAGE, g, c, SP2StartCnt + p].y - GetMapCamStageCenter.y) + GetSp2CamBladeDistance.y - OffsetY2;
                            //    DICING_.Result.Sp2[(int)nSTAGE, g, c, p].t          = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].t;
                            //    if (DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast > SP2StartCnt + p) DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut = true;
                            //    else{
                            //        AddIndex++;
                            //        DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y      = (GetSp2CamStageCenter.y - (DICING_.Result.Standard[(int)nSTAGE, g, c, SP2EndCnt - 1].y - GetMapCamStageCenter.y) + GetSp2CamBladeDistance.y - OffsetY2) - (DICING_.Saw[c].Pitch * AddIndex);
                            //        DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut    = false;
                            //    } // 혓가공 위치 선정
                            //}  // 기본 정방향. (스핀들1이 더 많이 짜르는 조건)
                            //else{
                            //    #region 정방향 가공 공식
                            //    DICING_.Result.Cut[(int)nSTAGE, g, c].CountMode     = (int)eCntMode.AddSp2;
                            //    OffsetY1                                            = DICING_.Result.Offset[(int)nSTAGE, g, c, SP1StartCnt + p].y;
                            //    DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y          = DICING_.Result.Standard[(int)nSTAGE, g, c, p].y + (GetSp1CamStageCenter.y - GetMapCamStageCenter.y) + GetSp1CamBladeDistance.y + OffsetY1;
                            //    DICING_.Result.Sp1[(int)nSTAGE, g, c, p].t          = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, p].t;
                            //    if ((SP1EndCnt - SP1StartCnt) > p) DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut = true;
                            //    else{
                            //        AddIndex++;
                            //        DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y      = (DICING_.Result.Standard[(int)nSTAGE, g, c, SP1EndCnt].y + (GetSp1CamStageCenter.y - GetMapCamStageCenter.y) + GetSp1CamBladeDistance.y + OffsetY1) - (DICING_.Saw[c].Pitch * AddIndex);
                            //        DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut    = false;
                            //    }  // 혓가공 위치 선정
                            //    OffsetY2                                            = DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].y;
                            //    DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y          = GetSp2CamStageCenter.y - (DICING_.Result.Standard[(int)nSTAGE, g, c, SP2StartCnt + p].y - GetMapCamStageCenter.y) + GetSp2CamBladeDistance.y - OffsetY2;
                            //    DICING_.Result.Sp2[(int)nSTAGE, g, c, p].t          = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].t;
                            //    DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut        = true;
                            //    #endregion 정방향 가공 공식
                            //} // 역방향으로 가공 (스핀들2번이 더 많이 가공하면 역순으로 데이터 입력) [추후 가공 방향은 정뱡향으로 변경 필요]


                            //버그 잠시 sp1이 무조건 많이
                            DICING_.Result.Cut[(int)nSTAGE, g, c].CountMode = (int)eCntMode.AddSp1;
                            OffsetY1 = DICING_.Result.Offset[(int)nSTAGE, g, c, p].y;
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y = DICING_.Result.Standard[(int)nSTAGE, g, c, p].y + (GetSp1CamStageCenter.y - GetMapCamStageCenter.y) + GetSp1CamBladeDistance.y + OffsetY1;
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].t = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, p].t;
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut = true;

                            OffsetY2 = DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].y;
                            DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y = GetSp2CamStageCenter.y - (DICING_.Result.Standard[(int)nSTAGE, g, c, SP2StartCnt + p].y - GetMapCamStageCenter.y) + GetSp2CamBladeDistance.y - OffsetY2;
                            DICING_.Result.Sp2[(int)nSTAGE, g, c, p].t = DICING_.Result.Standard[(int)nSTAGE, g, c, p].t + DICING_.Result.Offset[(int)nSTAGE, g, c, SP2StartCnt + p].t;
                            if (DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast > SP2StartCnt + p) DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut = true;
                            else {
                                AddIndex++;
                                DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y = (GetSp2CamStageCenter.y - (DICING_.Result.Standard[(int)nSTAGE, g, c, SP2EndCnt - 1].y - GetMapCamStageCenter.y) + GetSp2CamBladeDistance.y - OffsetY2) - (DICING_.Saw[c].Pitch * AddIndex);
                                DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut = false;
                            } // 혓가공 위치 선정
                            Debug.Print(p.ToString() + "(" + SafeMaxCnt.ToString() + ") Sp1=" + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut.ToString() + " (" + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y.ToString() + ") Sp2=" + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut.ToString() + "(" + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y.ToString() + ")");
                        } // 홀수
                        LogCal += p.ToString() + ETC.cspTab + "Sp1" + ETC.cspTab + "StandardY" + ETC.cspTab + DICING_.Result.Standard[(int)nSTAGE, g, c, p].y.ToString() + ETC.cspTab + "+" + ETC.cspTab + "(Sp1CamCenterY" + ETC.cspTab + GetSp1CamStageCenter.y.ToString() + ETC.cspTab + "-" + ETC.cspTab + "MapCamCenterY)" + ETC.cspTab + GetMapCamStageCenter.y.ToString() + ETC.cspTab + "+" + ETC.cspTab + "Sp1CamBladeY" + ETC.cspTab + GetSp1CamBladeDistance.y + ETC.cspTab + "+" + ETC.cspTab + "OffsetY1" + ETC.cspTab + OffsetY1.ToString() + ETC.cspTab + "=" + ETC.cspTab + "AttachY" + ETC.cspTab + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y.ToString() + ETC.cspTab + "Cut" + ETC.cspTab + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut.ToString() + ETC.NewLine +
                                  p.ToString() + ETC.cspTab + "Sp2" + ETC.cspTab + "Sp2CamCenterY" + ETC.cspTab + GetSp2CamStageCenter.y.ToString() + ETC.cspTab + "-" + ETC.cspTab + "(StandardY" + ETC.cspTab + DICING_.Result.Standard[(int)nSTAGE, g, c, SP2StartCnt + p].y.ToString() + ETC.cspTab + "-" + ETC.cspTab + "MapCamCenterY)" + ETC.cspTab + GetMapCamStageCenter.y.ToString() + ETC.cspTab + "+" + ETC.cspTab + "Sp2CamBladeY" + ETC.cspTab + GetSp2CamBladeDistance.y.ToString() + ETC.cspTab + "-" + ETC.cspTab + "OffsetY2" + ETC.cspTab + OffsetY2.ToString() + ETC.cspTab + "=" + ETC.cspTab + "AttachY" + ETC.cspTab + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y.ToString() + ETC.cspTab + "Cut" + ETC.cspTab + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut.ToString() + ETC.NewLine;
                    }

                    for (int p = 0; p < SafeMaxCnt; p++)
                    {
                        if (DICING_.Saw[c].Dir == (int)eSawingDir.Up)
                        {
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Up;
                            DICING_.Result.Sp2[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Up;
                        }//UP 컷
                        else if (DICING_.Saw[c].Dir == (int)eSawingDir.Down)
                        {
                            DICING_.Result.Sp1[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Down;
                            DICING_.Result.Sp2[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Down;
                        }//DOWN 컷
                        else
                        {
                            if ((p % 2) == 0)
                            {
                                DICING_.Result.Sp1[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Up;
                                DICING_.Result.Sp2[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Up;
                            }//UP 컷
                            else
                            {
                                DICING_.Result.Sp1[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Down;
                                DICING_.Result.Sp2[(int)nSTAGE, g, c, p].dir = (int)eSawingDir.Down;
                            }//DOWN 컷
                        }//REPEAT 컷
                        DICING_.Result.Sp1[(int)nSTAGE, g, c, p].x = DICING_.Result.Standard[(int)nSTAGE, g, c, p].x + (GetSp1CamStageCenter.x - GetMapCamStageCenter.x) + GetSp1CamBladeDistance.x;
                        DICING_.Result.Sp2[(int)nSTAGE, g, c, p].x = DICING_.Result.Standard[(int)nSTAGE, g, c, p].x + (GetSp2CamStageCenter.x - GetMapCamStageCenter.x) + GetSp2CamBladeDistance.x;

                        sLOG += p.ToString() + ETC.cspTab +
                               "Y1" + ETC.cspTab + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y.ToString("0.0000") + ETC.cspTab + "Y2" + ETC.cspTab + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y.ToString("0.0000") + ETC.cspTab +
                               "X1" + ETC.cspTab + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].x.ToString("0.0000") + ETC.cspTab + "X2" + ETC.cspTab + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].x.ToString("0.0000") + ETC.cspTab +
                               "T1" + ETC.cspTab + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].t.ToString("0.0000") + ETC.cspTab + "T2" + ETC.cspTab + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].t.ToString("0.0000") + ETC.cspTab +
                               "Z1" + ETC.cspTab + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut.ToString() + ETC.cspTab + "Z2" + ETC.cspTab + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut.ToString() + ETC.NewLine;

                        // 위치 check
                        LogWR_.DebugPrint(nSTAGE.ToString() + " G:" + g.ToString() + "/C:" + c.ToString() + "/CNT:" + p.ToString() +
                            " : (SP1 X=" + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].x.ToString("0.000") + " / Y=" + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].y.ToString("0.000") + " / T=" + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].t.ToString("0.000") +
                            " / Dir=" + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].dir + " / UseCUT=" + DICING_.Result.Sp1[(int)nSTAGE, g, c, p].cut + ") " +

                            " (SP2 X=" + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].x.ToString("0.000") + " / Y=" + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].y.ToString("0.000") + " / T=" + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].t.ToString("0.000") +
                            " / Dir=" + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].dir + " / UseCUT=" + DICING_.Result.Sp2[(int)nSTAGE, g, c, p].cut + ")", DebugDicing);
                    } //두얼 다이싱 X위치, dir 방향 선택만
                } //CHANNEL COUNTER
            } //GROUP COUNTER
            LogWR_.SaveLogSheetSpindleCamPos(sLOG, nSTAGE.ToString());
            LogWR_.SaveLogSheetBladePos(LogCal, nSTAGE.ToString());
        }
        #endregion >> 다이싱 가공 위치 연산

        public static bool ChkContack(int tn, eTable nStage, int ChNum, int SelectSpindle, int nContackMode, bool bRun) { //스테이즈, 스핀들, 두얼싱글 판단, 전후유무
            double[] dContact = new double[2];
            double[] dUseContact = new double[2];
            if ((CMD.Is[CMD.ProcessContackMode] == nContackMode) || bRun) {
                if (CMD.Is[CMD.ProcessContackMode] == (int)eContackMode.Chanual || bRun) {
                    CBit.Set(tn, CBit.ChanelContackMode, true);
                    goto ConTackStart;
                }
                if (CMD.Is[CMD.ContackLength[(int)eSpindle.Sp1]] > 0) {
                    dUseContact[0] = BLADE_.UseLength[(int)eSpindle.Sp1];
                    dContact[0] = CMD.Is[CMD.ContackLength[(int)eSpindle.Sp1]];
                }
                else {
                    dUseContact[0] = BLADE_.UseCnt[(int)eSpindle.Sp1];
                    dContact[0] = CMD.Is[CMD.ContackCnt[(int)eSpindle.Sp1]];
                }
                if (CMD.Is[CMD.ContackLength[(int)eSpindle.Sp2]] > 0) {
                    dUseContact[1] = BLADE_.UseLength[(int)eSpindle.Sp2];
                    dContact[1] = CMD.Is[CMD.ContackLength[(int)eSpindle.Sp2]];
                }
                else {
                    dUseContact[1] = BLADE_.UseCnt[(int)eSpindle.Sp2];
                    dContact[1] = CMD.Is[CMD.ContackCnt[(int)eSpindle.Sp2]];
                }
            ConTackStart:
                if (dContact[0] <= dUseContact[0] || dContact[1] <= dUseContact[1] || CBit.Is[CBit.ChanelContackMode]) {
                    CBit.Is[CBit.MonContact] = true;
                    LogWR_.SaveContactLog("[WorkDualDicing] ChkContack => " + nStage.ToString() + " / " + ((eContackMode)nContackMode).ToString() + " Contact Start", "");
                    Iverter.mRefPRM[(int)eSpindle.Sp1] = CMC.Is[CMC.StandardRPM];
                    Iverter.mRefPRM[(int)eSpindle.Sp2] = CMC.Is[CMC.StandardRPM];
                    DicingWaterStatus(SelectSpindle, false, false);
                    string cmd = SelectSpindle == (int)eContact.All ? "AllSpindle" : ((eContact)SelectSpindle).ToString();
                    if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non) {
                        string strIndex = nStage == eTable.Stage1 ? LOT.Info[T.Stage1].Index.ToString() : LOT.Info[T.Stage2].Index.ToString();
                        if (!GetNonContact(tn, cmd + "_NonContact", SelectSpindle, false, false, strIndex)) return false;
                    } //논-콘텍
                    else {
                        if (!GetChuckContact(tn, cmd + "_ChuckContact", (int)nStage, SelectSpindle, false, false)) return false;
                    } //척-콘텍
                    
                    if (CBit.Is[CBit.ChanelContackMode]) {
                        int HafCnt = (int)(DICING_.Saw[ChNum].Total / 2);
                        CDbl.Is[CDbl.Consumption] = (CDbl.Is[CDbl.ExposureConsumptionSp1] + CDbl.Is[CDbl.ExposureConsumptionSp2]) / 2;
                        CDbl.Is[CDbl.OneCutPitch] = CDbl.Is[CDbl.Consumption] / HafCnt; //Math.Round((Consumption / HafCnt), 5);
                        bool FindIndex = false;
                        if (CDbl.Is[CDbl.Consumption] > 0.005) {
                            if (CDbl.Is[CDbl.OneCutPitch] < 0.001) {
                                for (int n = 0; n < HafCnt; n++) {
                                    if (CDbl.Is[CDbl.OneCutPitch] > 0.001) {
                                        CDbl.Is[CDbl.OneCutPitch] = Math.Round(CDbl.Is[CDbl.OneCutPitch], 4);
                                        DICING_.AutoDownPitchAmpling[ChNum] = n + 1; // 다운 피치가 0.001mm 이상일때까지 인덱스값 찾기 샘플링 확인!
                                        FindIndex = true;
                                        break;
                                    }
                                    else {
                                        CDbl.Is[CDbl.OneCutPitch] += CDbl.Is[CDbl.OneCutPitch];
                                    }
                                }
                            }
                            else {
                                CDbl.Is[CDbl.OneCutPitch] = Math.Round(CDbl.Is[CDbl.OneCutPitch], 4);
                                DICING_.AutoDownPitchAmpling[ChNum] = 1;
                                FindIndex = true;
                            }
                            DICING_.Sp1AutoDownPitch[ChNum] = CDbl.Is[CDbl.OneCutPitch];
                            DICING_.Sp2AutoDownPitch[ChNum] = CDbl.Is[CDbl.OneCutPitch];
                            if (CBit.Is[CBit.UseBladeAutoDown] && FindIndex) DICING_.UseAutoDownPitch[ChNum] = true;
                            else DICING_.UseAutoDownPitch[ChNum] = false;
                        }
                        else {
                            DICING_.UseAutoDownPitch[ChNum] = false;
                        }
                    } // 채널당 다운 피치 계산
                    CBit.Set(tn, CBit.ChanelContackMode, false);
                    if (CMC.Is[CMC.UseChkOverCutting] == (int)eUSE.Use) CBit.Is[CBit.ChkOverCut[(int)nStage]] = true;
                    DicingWaterStatus(SelectSpindle, true, false);
                    LogWR_.SaveContactLog("[WorkDualDicing] ChkContack => " + nStage.ToString() + " / " + ((eContackMode)nContackMode).ToString() + " Contact End", "");
                }
            }
            return true;
        } // NON, CHUCK CONTACK 실행 CHECK

        public static void GetContactPos(eTable nStage, int nCuttingMode, ref double Spindle1Pos, ref double Spindle2Pos) {
            //eCuttingMode.Dual
            Spindle1Pos = 0;
            Spindle2Pos = 0;
            if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non) {
                if (nCuttingMode == (int)eCuttingMode.Dual) {
                    if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                        Spindle1Pos = Math.Round(CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.Sp1NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.WarpageSp1CuttingOffset[(int)nStage]], 3);
                        Spindle2Pos = Math.Round(CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.Sp2NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.WarpageSp2CuttingOffset[(int)nStage]], 3);
                    } // SLIT CUT (SAWING DOWN POS = 논콘텍 결과 값 - 논/척콘텍 편차 + 슬릿컷 옵셋)
                    else {
                        Spindle1Pos = Math.Round(CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.Sp1NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.Sp1CuttingOffset[(int)nStage]], 3);
                        Spindle2Pos = Math.Round(CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.Sp2NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.Sp2CuttingOffset[(int)nStage]], 3);
                    } // FULL CUT (SAWING DOWN POS = 논콘텍 결과 값 - 논/척콘텍 편차 + 논콘텍 옵셋)
                } // DUAL SAW
                else if (nCuttingMode == (int)eCuttingMode.Z1) {
                    if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                        Spindle1Pos = Math.Round(CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.Sp1NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.WarpageSp1CuttingOffset[(int)nStage]], 3);
                    } // SLIT CUT
                    else {
                        Spindle1Pos = Math.Round(CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.Sp1NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.Sp1CuttingOffset[(int)nStage]], 3);
                    } // DUAL CUT
                } // SPINDLE 1 SAW
                else {
                    if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                        Spindle2Pos = Math.Round(CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.Sp2NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.WarpageSp2CuttingOffset[(int)nStage]], 3);
                    } // SLIT CUT
                    else {
                        Spindle2Pos = Math.Round(CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.Sp2NonChuckZeroSet[(int)nStage]] + CMC.Is[CMC.Sp2CuttingOffset[(int)nStage]], 3);
                    } // FULL CUT
                } // SPINDLE 2 SAW
            } // SET-UP PARA SELECT CONTACT = 논-콘텍 모드
            else {
                if (nCuttingMode == (int)eCuttingMode.Dual) {
                    if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                        Spindle1Pos = CMC.Is[CMC.Sp1ChuckContackResult[(int)nStage]] + CMC.Is[CMC.WarpageSp1CuttingOffset[(int)nStage]];
                        Spindle2Pos = CMC.Is[CMC.Sp2ChuckContackResult[(int)nStage]] + CMC.Is[CMC.WarpageSp2CuttingOffset[(int)nStage]];
                    } // SLIT CUT (SAWING DOWN POS = 척콘텍 결과 값 + 슬릿컷 옵셋)
                    else {
                        Spindle1Pos = CMC.Is[CMC.Sp1ChuckContackResult[(int)nStage]] + CMC.Is[CMC.Sp1ContackOffset[(int)nStage]];
                        Spindle2Pos = CMC.Is[CMC.Sp2ChuckContackResult[(int)nStage]] + CMC.Is[CMC.Sp2ContackOffset[(int)nStage]];
                    } // FULL CUT (SAWING DOWN POS = 척콘텍 결과 값 + 척콘텍 옵셋)
                } // DUAL SAW
                else if (nCuttingMode == (int)eCuttingMode.Z1) {
                    if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                        Spindle1Pos = CMC.Is[CMC.Sp1ChuckContackResult[(int)nStage]] + CMC.Is[CMC.WarpageSp1CuttingOffset[(int)nStage]];
                    } // SLIT CUT
                    else {
                        Spindle1Pos = CMC.Is[CMC.Sp1ChuckContackResult[(int)nStage]] + CMC.Is[CMC.Sp1ContackOffset[(int)nStage]];
                    } // FULL CUT
                } // SPINDLE 1 SAW
                else {
                    if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                        Spindle2Pos = CMC.Is[CMC.Sp2ChuckContackResult[(int)nStage]] + CMC.Is[CMC.WarpageSp2CuttingOffset[(int)nStage]];
                    } // SLIT CUT
                    else {
                        Spindle2Pos = CMC.Is[CMC.Sp2ChuckContackResult[(int)nStage]] + CMC.Is[CMC.Sp2ContackOffset[(int)nStage]];
                    } // FULL CUT
                } // SPINDLE 2 SAW
            } //SET-UP PARA SELECT CONTACT = 척-콘텍 모드
        } // 스테이즈 콘텍 위치 확인 함수

        public static void ChkCutLine(int tn, eTable nSTAGE, int nCH, int nCutLine, eCuttingMode nMODE) {
            if ((DICING_.Saw[nCH].InspectionLine - 1) == nCutLine) {
                if (bMF) CInt.Is[CInt.CurSawCnt[(int)nSTAGE]]++;
                if (nMODE == eCuttingMode.Dual || nMODE == eCuttingMode.Z1) CBit.Set(tn, CBit.CutStopSp1Cam, true);
                else CBit.Set(tn, CBit.CutStopSp2Cam, true);
                CDI.Is[CDI.VtStop] = true;
                CW.View(tn, CW.CuttingLineInspection);
                UTIL_.DELAY(500);
            }
        }

        public static bool MoveSawPos(int tn, int[] m, double[] p, double[] v, bool bNotSpdChange, string comment, bool ZUp = false, eTable stage = eTable.All) {
            for (int n = 0; n < m.Length; n++) {
                if (m[n] == CM.AlignZ) {
                    if (!C.Mapping.CheckMappingCamShutter(tn, "MoveSawingPos_MappingCamShutterOpen")) return false;
                }
            }

            if (CM.OldVersion) {
                stMoveInfo[] ms = new stMoveInfo[m.Length]; //CM.GetMoveInfo(CM.StageX[(int)nSt], CM.pLoadingUnloading);
                for (int mt = 0; mt < m.Length; mt++) {
                    ms[mt] = CM.GetMoveInfo(m[mt], CM.pCAL_);
                    ms[mt].Pos = p[mt];
                    ms[mt].Spd = v[mt];
                    ms[mt].Acc = v[mt] * 10;
                    ms[mt].Dec = v[mt] * 10;
                }

                double[] toller = new double[m.Length]; // { 0.01, 0.01, 0.01, 0.01 };
                bool[] bOnlyStart = new bool[m.Length]; //{ false, false, false, false };
                bool[] bNoChange = new bool[m.Length]; //{ false, false, false, false };
                bool[] bDontStop = new bool[m.Length]; //{ false, false, false, false };
                string[] cmds = new string[m.Length]; //{ "", "", "", "" };
                for (int n = 0; n < m.Length; n++) {
                    toller[n] = 0.01;
                    bOnlyStart[n] = false;
                    bNoChange[n] = bNotSpdChange;
                    bDontStop[n] = true;
                    cmds[n] = "";
                }
                if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, m, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, comment)) {
                    if (ZUp) {
                        CBit.Set(tn, CBit.SpindleZUp[(int)stage], true);
                    }
                    return false;
                }
            } // 구형 23,24,47호기 구동할때마다 계속 4160 똑같은 보드 내에 있지 않을 경우 알람으로 구동 할 수 없음/ 그래서 변경 함 25.0117 HK.PARK
            else {
                if (!LAB_.DirectMultiStartMove(tn, m, p, v, comment, bNotSpdChange, comment)) {
                    if (ZUp) {
                        CBit.Set(tn, CBit.SpindleZUp[(int)stage], true);
                    }
                    return false;
                }
            }

            //if (!LAB_.DirectMultiStartMove(tn, m, p, v, comment, bNotSpdChange, comment)) {
            //    if (ZUp) {
            //        CBit.Set(tn, CBit.SpindleZUp[(int)stage], true);
            //    }
            //    return false;
            //}
            return true;
        }

        public static void DualDicingCutNumber(int nSTAGE) {
            bool Sp1_skip;
            bool Sp2_skip;
            int[] SpNum = new int[2];
            for (int g = CInt.Is[CInt.CurPi[nSTAGE]]; g < DICING_.GroupCnt + 1; g++) {
                for (int c = CInt.Is[CInt.CurCh[nSTAGE]]; c < DICING_.ChannelCnt + 1; c++) {
                    for (int n = 0; n < DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast; n++) {
                        Sp1_skip = false;
                        if (DICING_.Result.Sp1[nSTAGE, g, c, n].cut) {
                            if (DICING_.Result.Cut[nSTAGE, g, c].CountMode == (int)eCntMode.AddSp2) {
                                SpNum[0] = DICING_.Result.Cut[nSTAGE, g, c].SP1End - DICING_.Result.Cut[nSTAGE, g, c].SP1Start - n;
                            } //스핀들2 가공 조건
                            else {
                                SpNum[0] = DICING_.Result.Cut[nSTAGE, g, c].SP1Start + n;
                            } //스핀들 1 가공 조건 또는 스핀들 1/2 가공 조건

                            if ((SpNum[0] <= (DICING_.Saw[c].SkipFirst - 1)) || (SpNum[0] >= (DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast - DICING_.Saw[c].SkipLast))) {
                                Sp1_skip = true;
                            }
                        }

                        Sp2_skip = false;
                        if (DICING_.Result.Sp2[nSTAGE, g, c, n].cut) {
                            if (DICING_.Result.Cut[nSTAGE, g, c].CountMode == (int)eCntMode.AddSp2) {
                                SpNum[1] = DICING_.Result.Cut[nSTAGE, g, c].SP2End - n;
                            } //스핀들2 가공 조건
                            else {
                                SpNum[1] = DICING_.Result.Cut[nSTAGE, g, c].SP2Start + n;
                            } //스핀들 1 가공 조건 또는 스핀들 1/2 가공 조건

                            if ((SpNum[1] <= (DICING_.Saw[c].SkipFirst - 1)) || (SpNum[1] >= (DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast - DICING_.Saw[c].SkipLast))) {
                                Sp2_skip = true;
                            }
                        }
                        if (DICING_.Result.Sp1[nSTAGE, g, c, n].cut && !Sp1_skip) SpNum[0]++;
                        if (DICING_.Result.Sp2[nSTAGE, g, c, n].cut && !Sp2_skip) SpNum[1]++;
                    }
                }
            }
        } // 두얼 가공시 가공 카운터 반환!!

        public static bool GetDualCuttingNumber(int nSTAGE, int Group, int Chanel, ref int Sp1Cnt, ref int Sp2Cnt) {
            bool Sp1_skip;
            bool Sp2_skip;
            bool SP1Check = false;
            bool SP2Check = false;
            int[] SpNum = new int[2];
            int NowCount = 0;

            Sp1Cnt = 0;
            Sp2Cnt = 0;
            for (int n = 0; n < DICING_.Saw[Chanel].Total + DICING_.Saw[Chanel].AddFirst + DICING_.Saw[Chanel].AddLast; n++) {
                Sp1_skip = false;
                if (DICING_.Result.Sp1[nSTAGE, Group, Chanel, n].cut) {
                    if (DICING_.Result.Cut[nSTAGE, Group, Chanel].CountMode == (int)eCntMode.AddSp2) {
                        SpNum[0] = DICING_.Result.Cut[nSTAGE, Group, Chanel].SP1End - DICING_.Result.Cut[nSTAGE, Group, Chanel].SP1Start - n;
                        if ((SpNum[0] <= DICING_.Saw[Chanel].SkipFirst) || (SpNum[0] > (DICING_.Saw[Chanel].Total + DICING_.Saw[Chanel].AddFirst + DICING_.Saw[Chanel].AddLast - DICING_.Saw[Chanel].SkipLast))) {
                            Sp1_skip = true;
                        }//라인 스킵
                    } //스핀들2 +1 가공 조건 (역방향 가공)! 
                    else {
                        SpNum[0] = DICING_.Result.Cut[nSTAGE, Group, Chanel].SP1Start + n;
                        if ((SpNum[0] <= (DICING_.Saw[Chanel].SkipFirst - 1)) || (SpNum[0] >= (DICING_.Saw[Chanel].Total + DICING_.Saw[Chanel].AddFirst + DICING_.Saw[Chanel].AddLast - DICING_.Saw[Chanel].SkipLast))) {
                            Sp1_skip = true;
                        }//라인 스킵
                    } //스핀들1 +1 또는 반반 조건 !
                }

                Sp2_skip = false;
                if (DICING_.Result.Sp2[nSTAGE, Group, Chanel, n].cut) {
                    if (DICING_.Result.Cut[nSTAGE, Group, Chanel].CountMode == (int)eCntMode.AddSp2) {
                        SpNum[1] = DICING_.Result.Cut[nSTAGE, Group, Chanel].SP2End - 1 - n;
                        if ((SpNum[1] <= DICING_.Saw[Chanel].SkipFirst) || (SpNum[1] > (DICING_.Saw[Chanel].Total + DICING_.Saw[Chanel].AddFirst + DICING_.Saw[Chanel].AddLast - DICING_.Saw[Chanel].SkipLast))) {
                            Sp2_skip = true;
                        }//라인 스킵
                    } //스핀들2 +1 가공 조건 (역방향 가공)! 
                    else {
                        SpNum[1] = DICING_.Result.Cut[nSTAGE, Group, Chanel].SP2Start + n;
                        if ((SpNum[1] <= (DICING_.Saw[Chanel].SkipFirst - 1)) || (SpNum[1] >= (DICING_.Saw[Chanel].Total + DICING_.Saw[Chanel].AddFirst + DICING_.Saw[Chanel].AddLast - DICING_.Saw[Chanel].SkipLast))) {
                            Sp2_skip = true;
                        }//라인 스킵.
                    } //스핀들1 +1 또는 반반 조건
                }

                if (DICING_.Result.Sp1[nSTAGE, Group, Chanel, n].cut && !Sp1_skip && !SP1Check) {
                    Sp1Cnt = n;
                    SP1Check = true;
                }
                if (DICING_.Result.Sp2[nSTAGE, Group, Chanel, n].cut && !Sp2_skip && !SP2Check) {
                    Sp2Cnt = n;
                    SP2Check = true;
                }
                NowCount = n;
                if (SP1Check && SP2Check) break;
            }
            if ((!SP1Check) || (!SP2Check)) { // 동시에 컷팅이 아니면 상대편 카운터 번호를 전달 
                if (SP1Check) Sp2Cnt = SpNum[0];
                if (SP2Check) Sp1Cnt = SpNum[1];
            }
            if (SP1Check || SP2Check) {
                string sMsg = "";
                if (DICING_.Result.Cut[nSTAGE, Group, Chanel].CountMode == (int)eCntMode.AddSp1) sMsg += "SP1 + ";
                if (DICING_.Result.Cut[nSTAGE, Group, Chanel].CountMode == (int)eCntMode.AddSp2) sMsg += "SP2 + ";
                sMsg += NowCount.ToString();
                if (SP1Check) sMsg += " SP1:" + Sp1Cnt.ToString();
                if (SP2Check) sMsg += " SP2:" + Sp2Cnt.ToString();
                CStr.Is[CStr.GetCutNumber] = sMsg;
                return true; //가공할 카운터가 있음 
            }
            else return false;  //가공할 카운터가 없음  
        } //두얼 가공시 가공 카운터 반환 

        public static int WorkDualDicing(int tn, int isSTAGE, ref int SelectCuttingMode, ref double[] DicingStagePosY, ref double[] RdyZPos, ref dxyt DicingStartPos, ref int SP1Cut, ref int SP2Cut, ref int CurSP1Cut, ref int CurSP2Cut, ref double[] DicingZPos, ref double[] dCuttedPitchUp, ref int DicingDir, ref bool WaterSinlgeBit, string comment) {
            double SetSpindleRPM;
            double MappingY1Offset = 0;
            double MappingY2Offset = 0;
            double dDicingCuttingZReadyPos;
            double[] dConTactPos = new double[2];
            double[] dGetRPM = new double[2];
            bool bFirstCut = true;
            eRTN eRETURN;
            int nCH = 0;
            string strLogData = "Stage " + ETC.cspTab + isSTAGE.ToString() + ETC.NewLine + "Dual" + ETC.NewLine;
            CStr.Is[CStr.LogCutMath] = "STAGE" + isSTAGE.ToString() + ETC.NewLine;
            CBit.Set(tn, CBit.Dicing[isSTAGE], true); // 두얼 다이싱 진행!
            LogWR_.InfoDicingChanelPara();
            while (!ChkContack(tn, (eTable)isSTAGE, -1, (int)DICING_.CurDiveUseSpindle, (int)eContackMode.CuttingBefore, false)) UTIL_.DELAY(300); //쏘잉 전에 콘텍 진행 여부
            for (int i = CInt.Is[CInt.CurPi[isSTAGE]]; i < DICING_.GroupCnt + 1; i++) {
                CInt.Is[CInt.CurPi[isSTAGE]] = i;
                for (int j = CInt.Is[CInt.CurCh[isSTAGE]]; j < DICING_.ChannelCnt + 1; j++) {
                    nCH = j;
                    if (bMF && CBit.Is[CBit.ManualUseSelectCh]) {
                        if (CInt.Is[CInt.ManualUseSelectCh] != nCH) continue;
                    }
                    else {
                        if (CMD.Is[CMD.CutTurn] == (int)eCutTurn.Bwd) nCH = DICING_.ChannelCnt - j;
                    }
                    if (DICING_.Saw[nCH].AllSkip) continue;
                    if (nCH == 0) {
                        CBit.Is[CBit.Ch1Sawing] = true;
                        LOT.Info[tn].Ch1CutStart = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    }
                    else {
                        CBit.Is[CBit.Ch2Sawing] = true;
                        LOT.Info[tn].Ch2CutStart = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    }
                    if (DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Dual) SelectCuttingMode = (int)eCuttingMode.Dual;
                    else if (DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Z1) SelectCuttingMode = (int)eCuttingMode.Z1;
                    else SelectCuttingMode = (int)eCuttingMode.Z2;

                    strLogData += "Group" + ETC.cspTab + i.ToString() + ETC.NewLine + "Ch" + ETC.cspTab + nCH.ToString() + ETC.NewLine
                        + "Total" + ETC.cspTab + DICING_.Saw[nCH].Total.ToString() + ETC.cspTab + "F+" + ETC.cspTab + DICING_.Saw[nCH].AddFirst.ToString() + ETC.cspTab + "L+" + ETC.cspTab + DICING_.Saw[nCH].AddLast.ToString() + ETC.cspTab
                        + "F-" + ETC.cspTab + DICING_.Saw[nCH].SkipFirst.ToString() + ETC.cspTab + "L-" + ETC.cspTab + DICING_.Saw[nCH].SkipLast.ToString() + ETC.NewLine;
                    CInt.Is[CInt.CurCh[isSTAGE]] = nCH;
                    CInt.Is[CInt.CurDicingChannel] = nCH;
                    CInt.Is[CInt.Sp1SawCnt] = 0;
                    CInt.Is[CInt.Sp2SawCnt] = 0;

                    #region >>스테이지 자동 척센터 측정
                    bool isAutocheck = false;
                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use && CMD.Is[CMD.SpCamStandardMarkSerching] == (int)eSpCam.All) {
                        CBit.Set(tn, CBit.ChuckCenterAutoCheck[isSTAGE], true);
                    }
                    if (bMF) { //매뉴얼 모드시 
                        if ((nCH == 0) || CBit.Is[CBit.ManualUseSelectCh]) { //채널처음 과 매뉴얼 스킵이면 
                            if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use) isAutocheck = CBit.Is[CBit.ChuckCenterAutoCheck[isSTAGE]];
                            if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use && CMD.Is[CMD.SpCamStandardMarkSerching] == (int)eSpCam.All) isAutocheck = true;
                            if (!isAutocheck) {
                                MappingY1Offset = 0;
                                MappingY2Offset = 0;
                            }
                        }
                        else isAutocheck = false;
                    }
                    else {
                        if (nCH == 0) {
                            isAutocheck = CBit.Is[CBit.ChuckCenterAutoCheck[isSTAGE]];
                            if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use && CMD.Is[CMD.SpCamStandardMarkSerching] == (int)eSpCam.All) isAutocheck = true;
                            if (!isAutocheck) {
                                MappingY1Offset = 0;
                                MappingY2Offset = 0;
                            }
                        }
                    }
                    if (isAutocheck) { // "[스핀들 카메라] 첫 마크 위치 확인 플러그 활성화 ON"
                        CBit.Set(tn, CBit.ChuckCenterWater[isSTAGE], true, CBit.AutoChuckCheck, true);
                        //spindle y1축 옵셋 적용
                        double InterlockMove = INTERLOCK.ChkSP1SP2TargetPosInterlock_SP2Move(CDbl.Is[CDbl.Sp1FirstLineY[isSTAGE]], CDbl.Is[CDbl.Sp2FirstLineY[isSTAGE]]);
                        DicingStagePosY[0] = CDbl.Is[CDbl.Sp1FirstLineY[isSTAGE]];
                        DicingStagePosY[1] = InterlockMove;
                        DicingStartPos.x = CDbl.Is[CDbl.Sp1FirstLineX[isSTAGE]];
                        RdyZPos[0] = DICING_.Pos[isSTAGE, CInt.Is[CInt.CurPi[isSTAGE]], CInt.Is[CInt.CurCh[isSTAGE]]].Z[0] + CMC.Is[CMC.MappingSp1CamStageFocusOffsetZ[isSTAGE]];
                        RdyZPos[1] = DICING_.Pos[isSTAGE, CInt.Is[CInt.CurPi[isSTAGE]], CInt.Is[CInt.CurCh[isSTAGE]]].Z[0] + CMC.Is[CMC.MappingSp2CamStageFocusOffsetZ[isSTAGE]];
                        DicingStartPos.t = CDbl.Is[CDbl.StageFirstLineT[isSTAGE]];
                        CBit.Set(tn, CBit.CutStopSp1Cam, true); // 스핀들1 카메라로 화면 전환 활성화 
                        while (!MoveDualStageXYZ(tn, "(Correction)Stage1", CM.TableX1, CM.SpindleY1, CM.SpindleY2, CM.SpindleZ1, CM.SpindleZ2, CM.TableT1, DicingStartPos.x, DicingStagePosY[0], DicingStagePosY[1], RdyZPos[0], RdyZPos[1], DicingStartPos.t)) ;
                        CBit.Set(tn, CBit.Sp1CamShutterOpen, true); // 스핀들1 카메라 셔터 open
                        UTIL_.DELAY(1500);
                        if (0 != MatchResult(tn, (int)eCAM.Spindle1, nCH, ref DEF.MappingAlign, true)) {
                            double StartYPosition = LAB_.GetActPos(CM.SpindleY1);
                            if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "현재 위치를 등록 하시겠습니까 ?" + ETC.CrLf + "Yes : 등록 / No : 미등록";
                            else CStr.Is[CStr.Warn] = "Do you want register current position ?" + ETC.CrLf + "Yes : Register / No : Unregistered";
                            CW.View(tn, CW.RunningMassage, CM.StageX[isSTAGE], CM.SpindleY1, i, j);
                            ChkWarnning("Do you want register current position ?");
                            while (CW.ConfirmUser[CW.RunningMassage].useable) UTIL_.DELAY(1);
                            ChkWarnningReset();
                            if (CW.ConfirmUser[CW.RunningMassage].result) { // 현재 위치를 위치로 등록 
                                MappingY1Offset = LAB_.GetActPos(CM.SpindleY1) - StartYPosition;
                            }
                        } // 스핀들1 카메라 매칭 
                        else MappingY1Offset = DEF.MappingAlign.y;
                        CBit.Set(tn, CBit.Sp1CamShutterOpen, false);

                        //spindle y2축 옵셋 적용
                        InterlockMove = INTERLOCK.ChkSP2SP1TargetPosInterlock_SP1Move(CDbl.Is[CDbl.St1Sp1FirstLineY], CDbl.Is[CDbl.St1Sp2FirstLineY]);
                        DicingStagePosY[0] = InterlockMove;
                        DicingStagePosY[1] = CDbl.Is[CDbl.Sp2FirstLineY[isSTAGE]];
                        DicingStartPos.x = CDbl.Is[CDbl.Sp2FirstLineX[isSTAGE]];
                        RdyZPos[0] = DICING_.Pos[isSTAGE, CInt.Is[CInt.CurPi[isSTAGE]], CInt.Is[CInt.CurCh[isSTAGE]]].Z[0] + CMC.Is[CMC.MappingSp1CamStageFocusOffsetZ[isSTAGE]];
                        RdyZPos[1] = DICING_.Pos[isSTAGE, CInt.Is[CInt.CurPi[isSTAGE]], CInt.Is[CInt.CurCh[isSTAGE]]].Z[0] + CMC.Is[CMC.MappingSp2CamStageFocusOffsetZ[isSTAGE]];
                        DicingStartPos.t = CDbl.Is[CDbl.StageFirstLineT[isSTAGE]];
                        CBit.Set(tn, CBit.CutStopSp2Cam, true); // 스핀들2 카메라로 화면 전환 활성화
                        while (!MoveDualStageXYZ(tn, "(Correction)Stage1 ", CM.TableX1, CM.SpindleY1, CM.SpindleY2, CM.SpindleZ1, CM.SpindleZ2, CM.TableT1, DicingStartPos.x, DicingStagePosY[0], DicingStagePosY[1], RdyZPos[0], RdyZPos[1], DicingStartPos.t)) ;
                        CBit.Set(tn, CBit.Sp2CamShutterOpen, true); // 스핀들2 카메라 셔터 open
                        UTIL_.DELAY(1500);
                        if (0 != MatchResult(tn, (int)eCAM.Spindle2, nCH, ref DEF.MappingAlign, true)) {
                            double StartYPosition = LAB_.GetActPos(CM.SpindleY2);
                            if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "현재 위치를 등록 하시겠습니까 ?" + ETC.CrLf + "Yes : 등록 / No : 미등록";
                            else CStr.Is[CStr.Warn] = "Do you want register current position ?" + ETC.CrLf + "Yes : Register / No : Unregistered";
                            CW.View(tn, CW.RunningMassage, CM.StageX[isSTAGE], CM.SpindleY2, i, j);
                            ChkWarnning("Do you want register current position ?");
                            while (CW.ConfirmUser[CW.RunningMassage].useable) UTIL_.DELAY(1);
                            ChkWarnningReset();
                            if (CW.ConfirmUser[CW.RunningMassage].result) { // 현재 위치를 위치로 등록 
                                MappingY2Offset = LAB_.GetActPos(CM.SpindleY2) - StartYPosition;
                            }
                        } // 스핀들2 카메라 매칭 
                        else MappingY2Offset = DEF.MappingAlign.y;
                        CBit.Set(tn, CBit.Sp2CamShutterOpen, false);
                        
                        if ((CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(MappingY1Offset)) || (CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(MappingY1Offset))) MappingY1Offset = 0;
                        if ((CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(MappingY2Offset)) || (CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(MappingY2Offset))) MappingY2Offset = 0;
                        CBit.Set(tn, CBit.MappingCam, true); // 맵핑 카메라로 화면 전환 활성화
                        
                        CBit.Set(tn, CBit.ChuckCenterWater[isSTAGE], false, CBit.AutoChuckCheck, false); //"[스핀들 카메라] 첫 마크 위치 확인 플러그 활성화 OFF"
                        if (isSTAGE == (int)eTable.Stage1) {
                            if (CBit.Is[CBit.St2FirstAutoRun]) CBit.Set(tn, CBit.St2ChuckCenterAutoCheck, true);
                            CBit.Set(tn, CBit.St2FirstAutoRun, false);
                        }
                    } //
                    CDbl.Is[CDbl.MappingY1Offset[isSTAGE]] = MappingY1Offset;
                    CDbl.Is[CDbl.MappingY2Offset[isSTAGE]] = MappingY2Offset;
                    #endregion <<스테이지 자동 척센터 측정
                    CBit.Set(tn, CBit.StageMappingWait[isSTAGE], false);

                    string debug;
                    for (int x = CInt.Is[CInt.CurSawCnt[isSTAGE]]; x < DICING_.Saw[nCH].Total + DICING_.Saw[nCH].AddFirst + DICING_.Saw[nCH].AddLast; x++) {
                        string CutCntChecking = CInt.Is[CInt.CurSawCnt[isSTAGE]].ToString(); //위 이유 확인용 로그
                        CInt.Is[CInt.CurSawCnt[isSTAGE]] = x;
                    ReCONTACT:
                        while (!ChkContack(tn, (eTable)isSTAGE, nCH, SelectCuttingMode, (int)eContackMode.Use, false)) UTIL_.DELAY(300);// 콘텍 진행
                        if (DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Dual) {
                            if (!GetDualCuttingNumber(isSTAGE, i, nCH, ref SP1Cut, ref SP2Cut)) continue;

                            Iverter.SetCurRPM(DICING_.Saw[nCH].Z1_RPM, DICING_.Saw[nCH].Z2_RPM, ref dGetRPM[0], ref dGetRPM[1]); // 스핀들 RPM SETTING
                            WaterSinlgeBit = false;
                        } // 듀얼 컷팅 모드
                        else {
                            if ((x <= (DICING_.Saw[nCH].SkipFirst - 1)) || (x >= (DICING_.Saw[nCH].Total + (DICING_.Saw[nCH].AddFirst + DICING_.Saw[nCH].AddLast) - DICING_.Saw[nCH].SkipLast))) continue; // 싱글 컷팅 모드에서 라인 스킵 또는 라인 추가 확인                             
                            SP1Cut = x;
                            SP2Cut = x;

                            SetSpindleRPM = DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Z1 ? DICING_.Saw[nCH].Z1_RPM : DICING_.Saw[nCH].Z2_RPM;
                            Iverter.SetCurRPM(DICING_.DualCutMode[isSTAGE, nCH], SetSpindleRPM, ref dGetRPM[0]); // 스핀들 RPM SETTING
                            WaterSinlgeBit = true;
                        } // 싱글 컷팅 모드
                        CBit.Is[CBit.MonContact] = false;
                        debug = "SP1 = " + SP1Cut.ToString("d2") + " / SP2 = " + SP2Cut.ToString("d2") + " ";
                        //LogWR_.DEBUG_PRINT("SP1 = " + SP1Cut.ToString("d2") +  " / SP2 = " + SP2Cut.ToString("d2"));

                        strLogData += x.ToString() + ETC.cspTab + "Sp1" + ETC.cspTab + SP1Cut.ToString() + ETC.cspTab + "Sp2" + ETC.cspTab + SP2Cut.ToString() + ETC.cspTab;
                        CurSP1Cut = SP1Cut;
                        CurSP2Cut = SP2Cut + DICING_.Result.Cut[isSTAGE, CInt.Is[CInt.CurPi[isSTAGE]], CInt.Is[CInt.CurCh[isSTAGE]]].SP2Start;
                    ReCHECK:
                        if (CBit.Is[CBit.JobCancel[isSTAGE]]) goto JobReset;
                        if (CBit.Is[CBit.ChkOverCut[isSTAGE]] && CMC.Is[CMC.UseChkOverCutting] == (int)eUSE.Use) {
                            DicingWaterStatus(SelectCuttingMode, false, WaterSinlgeBit);
                            eRETURN = CheckOverCutting(tn, "(DUAL DICING=" + ((eTable)isSTAGE).ToString() + " OverCuttingCheck)", isSTAGE, SelectCuttingMode);
                            if (eRTN.Sucess == eRETURN) CBit.Set(tn, CBit.ChkOverCut[isSTAGE], false);
                            else if (eRTN.OverCut == eRETURN) goto ReCONTACT;
                            else goto ReCHECK;
                        } //과절단 확인
                        else CBit.Set(tn, CBit.ChkOverCut[isSTAGE], false);

                        ReTryChecking:
                        if (CBit.Is[CBit.JobCancel[isSTAGE]]) goto JobReset;
                        if (!bBD && !bDRYRUN && !CDI.Is[CDI.StageWorkVac[isSTAGE]]) {
                            if (CBit.Is[CBit.JobCancel[isSTAGE]]) goto JobReset;
                            CE.On(CE.StageVacFail[isSTAGE]);
                            if (bMF) return 0;
                            goto ReTryChecking;
                        }
                        if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.NotUse || CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.Skip) {
                            CDbl.Is[CDbl.SawDistance[isSTAGE]] = DICING_.Saw[nCH].Ditance;
                        } // 맵핑 카메라 스킵상태이면 다이싱 파라메타 거리로 환산함 !
                        else {
                            CDbl.Is[CDbl.SawDistance[isSTAGE]] = DICING_.Result.Cut[isSTAGE, i, nCH].Distance; //DICING_.Saw[nCH].Ditance;
                        } // 맵핑 카메라 사용 중이면 마크 거리로 환산함 !
                        CDbl.Is[CDbl.SawSpeed[isSTAGE]] = DICING_.Saw[nCH].Speed;
                        GetContactPos((eTable)isSTAGE, SelectCuttingMode, ref dConTactPos[0], ref dConTactPos[1]);
                        dDicingCuttingZReadyPos = CMC.Is[CMC.SpindleZDicingReadyPitch] <= 1 ? 1 : CMC.Is[CMC.SpindleZDicingReadyPitch];
                        string scutMsg = "";
                        if (CDbl.Is[CDbl.SawDistance[isSTAGE]] <= (DICING_.Saw[nCH].Ditance - 30)) {
                            CE.On(CE.emsStageDicingDistanceZero[isSTAGE]);
                            goto ReTryChecking;
                        }
                        //각도 확인 필요! ch1/ch2 셋팅 각도에서 +/-5도? - HK.PARK 추후 각도 인터락 추가 
                        if (CDbl.Is[CDbl.SawSpeed[isSTAGE]] <= 0) {
                            CE.On(CE.emsStageDicingSpeedZero[isSTAGE]);
                            goto ReTryChecking;
                        }
                        if (DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].cut && !(DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Z2)) {
                            if (CMD.Is[CMD.UseWarpage] != (int)eUSE.Use) {
                                DicingZPos[0] = Math.Round((dConTactPos[0] - CMD.Is[CMD.DepthZ1]) + CDbl.Is[CDbl.Sp1RunAutoDnPitch], 3);
                                strLogData += "Full" + ETC.cspTab + "Z1Contact" + ETC.cspTab + dConTactPos[0].ToString() + ETC.cspTab + "Depth" + ETC.cspTab + CMD.Is[CMD.DepthZ1].ToString() + ETC.cspTab + "AutoDownPitch" + ETC.cspTab + CDbl.Is[CDbl.Sp1RunAutoDnPitch].ToString() + ETC.cspTab + "SawingZ" + ETC.cspTab + DicingZPos[0].ToString() + ETC.cspTab;
                            } //일반 DEPTH 컷
                            else {
                                DicingZPos[0] = Math.Round(dConTactPos[0] + CMD.Is[CMD.WarpageDepthZ1], 3);
                                if (CMC.Is[CMC.UseChuckAverage] == (int)eUSE.Use) {
                                    DicingZPos[0] = Math.Round(DicingZPos[0] - CMC.Is[CMC.ChuckAverage[isSTAGE]], 3);
                                }
                                strLogData += "Slit" + ETC.cspTab + "Z1Contact" + ETC.cspTab + dConTactPos[0].ToString() + ETC.cspTab + "SlitDepth" + ETC.cspTab + CMD.Is[CMD.WarpageDepthZ1].ToString() + ETC.cspTab + "ChuckOffset" + CMC.Is[CMC.UseChuckAverage].ToString() + ETC.cspTab + CMC.Is[CMC.ChuckAverage[isSTAGE]].ToString() + ETC.cspTab;
                            } //WARPAGE MEASUREMENT 컷
                            if (bDRYRUN) DicingZPos[0] = DicingZPos[0] - 5; //드라이-런이면 헛가공하려고
                            CInt.Is[CInt.Sp1SawCnt] = SP1Cut + DICING_.Result.Cut[isSTAGE, i, nCH].SP1Start;
                            RdyZPos[0] = DicingZPos[0] - dDicingCuttingZReadyPos;
                            dCuttedPitchUp[0] = DicingZPos[0] - (CMD.Is[CMD.ProductThickness] + CMD.Is[CMD.FileThickness] + 2);
                            scutMsg += " ZCut SP1: " + SP1Cut.ToString() + " Down" + ETC.cspTab + "{" + DicingZPos[0].ToString() + "(" + DICING_.Result.Sp1[isSTAGE, i, nCH, x].cut + ")}";
                            strLogData += "RdyZ" + ETC.cspTab + RdyZPos[0].ToString() + ETC.cspTab + "Sawed UpPitch" + ETC.cspTab + dCuttedPitchUp[0].ToString() + ETC.cspTab;
                            CBit.Set(tn, CBit.DualSp1Skip, false);
                            debug += "Sp1=True ";
                        }
                        else {
                            DicingZPos[0] = CM.DATA[CM.SpindleZ1, CM.pRdy].Pos;
                            RdyZPos[0] = CM.DATA[CM.SpindleZ1, CM.pRdy].Pos;
                            dCuttedPitchUp[0] = CM.DATA[CM.SpindleZ1, CM.pRdy].Pos;
                            scutMsg += " ZCut SP1: " + SP1Cut.ToString() + " Up" + ETC.cspTab + "{" + DicingZPos[0].ToString() + "(" + DICING_.Result.Sp1[isSTAGE, i, nCH, x].cut + ")}";
                            strLogData += ETC.cspTab + "Sp1 Skip" + ETC.cspTab + DicingZPos[0].ToString() + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab;
                            CBit.Set(tn, CBit.DualSp1Skip, true);
                            debug += "Sp1=Skip ";
                        }

                        if (DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].cut && !(DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Z1)) {
                            if (CMD.Is[CMD.UseWarpage] != (int)eUSE.Use) {
                                DicingZPos[1] = Math.Round((dConTactPos[1] - CMD.Is[CMD.DepthZ2]) + CDbl.Is[CDbl.Sp2RunAutoDnPitch], 3);
                                strLogData += "Full" + ETC.cspTab + "Z2Contact" + ETC.cspTab + dConTactPos[1].ToString() + ETC.cspTab + "Depth" + ETC.cspTab + CMD.Is[CMD.DepthZ2].ToString() + ETC.cspTab + "AutoDownPitch" + ETC.cspTab + CDbl.Is[CDbl.Sp2RunAutoDnPitch].ToString() + ETC.cspTab + "SawingZ" + ETC.cspTab + DicingZPos[1].ToString() + ETC.cspTab;
                            } //일반 DEPTH 컷
                            else {
                                DicingZPos[1] = Math.Round(dConTactPos[1] + CMD.Is[CMD.WarpageDepthZ2], 3);
                                if (CMC.Is[CMC.UseChuckAverage] == (int)eUSE.Use) {
                                    DicingZPos[1] = Math.Round(DicingZPos[1] - CMD.Is[CMC.ChuckAverage[isSTAGE]], 3);
                                }
                                strLogData += "Slit" + ETC.cspTab + "Z2Contact" + ETC.cspTab + dConTactPos[1].ToString() + ETC.cspTab + "SlitDepth" + ETC.cspTab + CMD.Is[CMD.WarpageDepthZ2].ToString() + ETC.cspTab + "ChuckOffset" + ETC.cspTab + CMC.Is[CMC.UseChuckAverage].ToString() + ETC.cspTab + CMC.Is[CMC.ChuckAverage[isSTAGE]].ToString() + ETC.cspTab;
                            } //WARPAGE MEASUREMENT 컷
                            if (bDRYRUN) DicingZPos[1] = DicingZPos[1] - 5; //드라이-런이면 헛가공하려고
                            CInt.Is[CInt.Sp2SawCnt] = SP2Cut + DICING_.Result.Cut[isSTAGE, i, nCH].SP2Start;
                            RdyZPos[1] = DicingZPos[1] - dDicingCuttingZReadyPos;
                            dCuttedPitchUp[1] = DicingZPos[1] - (CMD.Is[CMD.ProductThickness] + CMD.Is[CMD.FileThickness] + 2);
                            scutMsg += ETC.cspTab + " ZCut SP2: " + SP2Cut.ToString() + " Down" + ETC.cspTab + "{" + DicingZPos[1].ToString() + "(" + DICING_.Result.Sp2[isSTAGE, i, nCH, x].cut + ")}";
                            strLogData += "RdyZ" + ETC.cspTab + RdyZPos[1].ToString() + ETC.cspTab + "Sawed UpPitch" + ETC.cspTab + dCuttedPitchUp[1].ToString() + ETC.cspTab;
                            CBit.Set(tn, CBit.DualSp2Skip, false);
                            debug += "Sp2=True ";
                        }
                        else {
                            DicingZPos[1] = CM.DATA[CM.SpindleZ2, CM.pRdy].Pos;
                            RdyZPos[1] = CM.DATA[CM.SpindleZ2, CM.pRdy].Pos;
                            dCuttedPitchUp[1] = CM.DATA[CM.SpindleZ2, CM.pRdy].Pos;
                            scutMsg += ETC.cspTab + " ZCut SP2: " + SP2Cut.ToString() + " Up" + ETC.cspTab + "{" + DicingZPos[1].ToString() + "(" + DICING_.Result.Sp2[isSTAGE, i, nCH, x].cut + ")}";
                            strLogData += ETC.cspTab + "Sp2 Skip" + ETC.cspTab + DicingZPos[1].ToString() + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab;
                            CBit.Set(tn, CBit.DualSp2Skip, true);
                            debug += "Sp2=Skip ";
                        }

                        double XStart, StartMargine;
                        if (DICING_.Saw[nCH].Mode == (int)eCuttingMode.Dual || DICING_.Saw[nCH].Mode == (int)eCuttingMode.Z1) {
                            DicingDir = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].dir;
                            XStart = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].x;
                            StartMargine = CMD.Is[CMD.StartMarginZ1];
                            DicingStartPos.x = cMATH.SawCuttingStartPosition(DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].x, CDbl.Is[CDbl.SawDistance[isSTAGE]], CMD.Is[CMD.StartMarginZ1], DicingDir);
                        }
                        else {
                            DicingDir = DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].dir;
                            XStart = DICING_.Result.Sp2[isSTAGE, i, nCH, SP1Cut].x;
                            StartMargine = CMD.Is[CMD.StartMarginZ2];
                            DicingStartPos.x = cMATH.SawCuttingStartPosition(DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].x, CDbl.Is[CDbl.SawDistance[isSTAGE]], CMD.Is[CMD.StartMarginZ2], DicingDir);
                        }
                        strLogData += "Dir" + ETC.cspTab + DicingDir.ToString() + ETC.cspTab + "StartX" + ETC.cspTab + XStart.ToString() + ETC.cspTab + "Distance" + ETC.cspTab + CDbl.Is[CDbl.SawDistance[isSTAGE]].ToString() + ETC.cspTab + "SMargine" + ETC.cspTab + StartMargine.ToString() + ETC.cspTab + "StageX" + ETC.cspTab + DicingStartPos.x.ToString() + ETC.cspTab;

                        if (DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Z1) {
                            DicingStagePosY[0] = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].y + MappingY1Offset + CMC.Is[CMC.StageSp1CamCutLineDistanceY[isSTAGE]];
                            DicingStagePosY[1] = CM.DATA[CM.SpindleY2, CM.pRdy].Pos;
                            DicingStartPos.t = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].t;
                            strLogData += "Sp1 Sawing" + ETC.cspTab + "AttachY" + ETC.cspTab + DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].y.ToString() + ETC.cspTab + "MappingY1Offset" + ETC.cspTab + MappingY1Offset.ToString() + ETC.cspTab + "BladeOffsetY" + ETC.cspTab + CMC.Is[CMC.StageSp1CamCutLineDistanceY[isSTAGE]].ToString() + ETC.cspTab + "Y" + ETC.cspTab + DicingStagePosY[0].ToString() + ETC.cspTab + "T" + ETC.cspTab + DicingStartPos.t.ToString() + ETC.cspTab;
                            CDbl.Is[CDbl.MappingCamOffsetY1[isSTAGE]] = MappingY1Offset;
                            CDbl.Is[CDbl.MappingCamOffsetY2[isSTAGE]] = 0;
                            CDbl.Is[CDbl.Sp1CamBladeOffsetY[isSTAGE]] = CMC.Is[CMC.StageSp1CamCutLineDistanceY[isSTAGE]];
                            CDbl.Is[CDbl.Sp2CamBladeOffsetY[isSTAGE]] = 0;
                        } // SP1 SAWING
                        else if (DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Z2) {
                            DicingStagePosY[0] = CM.DATA[CM.SpindleY1, CM.pRdy].Pos;
                            DicingStagePosY[1] = DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].y + MappingY2Offset + CMC.Is[CMC.StageSp2CamCutLineDistanceY[isSTAGE]];
                            DicingStartPos.t = DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].t;
                            strLogData += "Sp2 Sawing" + ETC.cspTab + "AttachY" + ETC.cspTab + DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].y.ToString() + ETC.cspTab + "MappingY2Offset" + ETC.cspTab + MappingY2Offset.ToString() + ETC.cspTab + "BladeOffsetY" + ETC.cspTab + CMC.Is[CMC.StageSp2CamCutLineDistanceY[isSTAGE]].ToString() + ETC.cspTab + "Y" + ETC.cspTab + DicingStagePosY[1].ToString() + ETC.cspTab + "T" + ETC.cspTab + DicingStartPos.t.ToString() + ETC.cspTab;
                            CDbl.Is[CDbl.MappingCamOffsetY1[isSTAGE]] = 0;
                            CDbl.Is[CDbl.MappingCamOffsetY2[isSTAGE]] = MappingY2Offset;
                            CDbl.Is[CDbl.Sp1CamBladeOffsetY[isSTAGE]] = 0;
                            CDbl.Is[CDbl.Sp2CamBladeOffsetY[isSTAGE]] = CMC.Is[CMC.StageSp2CamCutLineDistanceY[isSTAGE]];
                        } // SP2 SAWING
                        else {
                            DicingStartPos.t = (DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].t + DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].t) / 2;
                            DicingStagePosY[0] = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].y + MappingY1Offset + CMC.Is[CMC.StageSp1CamCutLineDistanceY[isSTAGE]];
                            DicingStagePosY[1] = DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].y + MappingY2Offset + CMC.Is[CMC.StageSp2CamCutLineDistanceY[isSTAGE]];
                            if (DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].cut) {
                                strLogData += "Sp1 Sawing" + ETC.cspTab + "AttachPosY" + ETC.cspTab + DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].y.ToString() + ETC.cspTab + "MappingY1Offset" + ETC.cspTab + MappingY1Offset.ToString() + ETC.cspTab + "BladeOffsetY" + ETC.cspTab + CMC.Is[CMC.StageSp1CamCutLineDistanceY[isSTAGE]].ToString() + ETC.cspTab + "Y" + ETC.cspTab + DicingStagePosY[0].ToString() + ETC.cspTab + "T" + ETC.cspTab + DicingStartPos.t.ToString() + ETC.cspTab;
                            }
                            else {
                                double d1y = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].y + MappingY1Offset + CMC.Is[CMC.StageSp1CamCutLineDistanceY[isSTAGE]];
                                DicingStagePosY[0] = d1y;
                                strLogData += "Sp1 NoCut" + ETC.cspTab + "Y" + ETC.cspTab + DicingStagePosY[0] + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab;
                            }

                            if (DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].cut) {
                                strLogData += "Sp2 Sawing" + ETC.cspTab + "AttachPosY" + ETC.cspTab + DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].y.ToString() + ETC.cspTab + "MappingY2Offset" + ETC.cspTab + MappingY2Offset.ToString() + ETC.cspTab + "BladeOffsetY" + ETC.cspTab + CMC.Is[CMC.StageSp2CamCutLineDistanceY[isSTAGE]].ToString() + ETC.cspTab + "Y" + ETC.cspTab + DicingStagePosY[1].ToString() + ETC.cspTab + "T" + ETC.cspTab + DicingStartPos.t.ToString() + ETC.cspTab;
                            }
                            else {
                                double d2y = DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].y + MappingY2Offset + CMC.Is[CMC.StageSp2CamCutLineDistanceY[isSTAGE]];
                                DicingStagePosY[1] = d2y; //CM.DATA[CM.SpindleY2, CM.pRdy].Pos;
                                strLogData += "Sp2 NoCut" + ETC.cspTab + "Y" + ETC.cspTab + DicingStagePosY[1] + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab + ETC.cspTab;
                            }

                            CDbl.Is[CDbl.MappingCamOffsetY1[isSTAGE]] = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].cut ? MappingY1Offset : 0;
                            CDbl.Is[CDbl.Sp1CamBladeOffsetY[isSTAGE]] = DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].cut ? CMC.Is[CMC.StageSp1CamCutLineDistanceY[isSTAGE]] : 0;

                            CDbl.Is[CDbl.MappingCamOffsetY2[isSTAGE]] = DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].cut ? MappingY2Offset : 0;
                            CDbl.Is[CDbl.Sp2CamBladeOffsetY[isSTAGE]] = DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].cut ? CMC.Is[CMC.StageSp2CamCutLineDistanceY[isSTAGE]] : 0;
                        } //DUAL SAWING
                        debug += "DualSaw Y1 =  " + DicingStagePosY[0].ToString() + "(" + DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].y.ToString() + ") Cut=" + DICING_.Result.Sp1[isSTAGE, i, nCH, SP1Cut].cut + " / DualSaw Y2 =  " + DicingStagePosY[1].ToString() + "(" + DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].y.ToString() + ") Cut=" + DICING_.Result.Sp2[isSTAGE, i, nCH, SP2Cut].cut;
                        LogWR_.DebugPrint(debug);
                        scutMsg += " (SP1 Y=" + DicingStagePosY[0].ToString() + "/SP2 Y=" + DicingStagePosY[1].ToString() + ")";
                        CDbl.Is[CDbl.Sp1HairLineY] = DicingStagePosY[0];
                        CDbl.Is[CDbl.Sp2HairLineY] = DicingStagePosY[1];
                        CBit.Is[CBit.HairlineSuccess] = false;
                        if (CBit.Is[CBit.JobCancel[isSTAGE]]) goto JobReset;

                        if (DicingStagePosY[0] < 0 || DicingStagePosY[1] < 0) {
                            LogWR_.SaveDangerlog("(ClsBASIC)STAGE" + isSTAGE.ToString() + " SPINDLE Y 값 0보다 작은 값으로 연산 됨! SP1" + DicingStagePosY[0].ToString() + "/SP2" + DicingStagePosY[1].ToString(), "");
                        }  //치명적 로그 추가
                        LogWR_.SaveSawingMovingLog(((eTable)isSTAGE).ToString() + ",CH " + j.ToString() + ",CUT " + x.ToString() + "(" + CutCntChecking + "),SP1 CUT," + SP1Cut.ToString() + ",SP2 CUT," + SP2Cut.ToString() + ",SP1 Y," + DicingStagePosY[0].ToString() + ",SP2 Y," + DicingStagePosY[1].ToString(), "");
                        LogSherlock(tn, ((eTable)isSTAGE).ToString() + "SheetSawing", "START", "Ch=" + j.ToString() + "/Cut=" + x.ToString());
                    ReCheckDRPM:
                        while (!MoveDualStageXYZ(tn, comment + "Group=" + i.ToString() + "/Chnanel=" + nCH.ToString() + "Cut" + x.ToString(), CM.StageX[isSTAGE], CM.SpindleY1, CM.SpindleY2, CM.SpindleZ1, CM.SpindleZ2, CM.StageT[isSTAGE], DicingStartPos.x, DicingStagePosY[0], DicingStagePosY[1], RdyZPos[0], RdyZPos[1], DicingStartPos.t)) {
                            if (CBit.Is[CBit.JobCancel[isSTAGE]]) goto JobReset;
                        }
                        if (CBit.Is[CBit.JobCancel[isSTAGE]]) goto JobReset;
                        if (DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Dual) {
                            Iverter.SetCurRPM(DICING_.Saw[nCH].Z1_RPM, DICING_.Saw[nCH].Z2_RPM, ref dGetRPM[0], ref dGetRPM[1]); // 스핀들 RPM SETTING
                            while (!ChkDualSpindleRPM(DICING_.Saw[nCH].Z1_RPM, DICING_.Saw[nCH].Z2_RPM)) goto ReCheckDRPM;
                        }
                        else {
                            SetSpindleRPM = DICING_.DualCutMode[isSTAGE, nCH] == (int)eCuttingMode.Z1 ? DICING_.Saw[nCH].Z1_RPM : DICING_.Saw[nCH].Z2_RPM;
                            Iverter.SetCurRPM(SelectCuttingMode, SetSpindleRPM, ref dGetRPM[0]); // 스핀들 RPM SETTING
                            while (!ChkSignleSpindleRPM((eSpindle)SelectCuttingMode, SetSpindleRPM)) goto ReCheckDRPM;
                        }
                        DressingState();
                    DicingReStart:
                        if (CBit.Is[CBit.JobCancel[isSTAGE]]) goto JobReset;
                        CBit.Set(tn, CBit.Sp1CamShutterOpen, false, CBit.Sp2CamShutterOpen, false); //"스핀들 카메라 셔터 OPEN 플러그 OFF"
                        if (bFirstCut) {
                            if (CMC.Is[CMC.UseFirstSawZPosChecking] == (int)eUSE.Use) {
                                if (DICING_.Saw[nCH].Mode == (int)eCuttingMode.Z1 || DICING_.Saw[nCH].Mode == (int)eCuttingMode.Dual) {
                                    if ((CMC.Is[CMC.Sp1ChuckContackResult[isSTAGE]] + CMC.Is[CMC.SawingDownInterlockOffset]) < DicingZPos[0]) {
                                        CE.On(CE.emsStageSpZ1_PosOverCutData[isSTAGE], 300);
                                        goto ReCONTACT;
                                    }
                                }
                                if (DICING_.Saw[nCH].Mode == (int)eCuttingMode.Z2 || DICING_.Saw[nCH].Mode == (int)eCuttingMode.Dual) {
                                    if ((CMC.Is[CMC.Sp2ChuckContackResult[isSTAGE]] + CMC.Is[CMC.SawingDownInterlockOffset]) < DicingZPos[1]) {
                                        CE.On(CE.emsStageSpZ2_PosOverCutData[isSTAGE], 300);
                                        goto ReCONTACT;
                                    }
                                }
                            }  // 쏘잉 전에 척콘텍 위치 보다 스핀들 z축 위치가 크면 알람 
                            bFirstCut = false;
                        } // 25.0523 HK.PARK - LEE 요청 !
                        CBit.Set(tn, CBit.Sawing[isSTAGE], true);
                        while (UTIL_.WaitBit(tn, CBit.Sawing[isSTAGE], true, "두얼 다이싱 작업 중")) ;
                        strLogData += "SawedXPos" + ETC.cspTab + CM.STS[CM.StageX[isSTAGE]].CurrentPosition.ToString() + ETC.cspTab;
                        //} // 보드 있어야 
                        strLogData += ETC.NewLine;
                        LogSherlock(tn, ((eTable)isSTAGE).ToString() + "SheetSawing", "END", "Ch=" + j.ToString() + "/Cut=" + x.ToString());
                        CBit.Set(tn, CBit.Sp1CamShutterOpen, false, CBit.Sp2CamShutterOpen, false); //"스핀들 카메라 셔터 OPEN 플러그 OFF"
                        if (CBit.Check(CBit.SpindleZUp[isSTAGE])) goto DicingReStart;
                        #region Check Manual Auto Down
                        if (cMATH.Multiple(CInt.Is[CInt.Sp1AutoDownChkCnt], BLADE_.UseCnt[(int)eSpindle.Sp1])) {
                            if (CMC.Is[CMC.CuttingAutoDownInterlockPitch] >= CDbl.Is[CDbl.Sp1RunAutoDnPitch]) {
                                if (DICING_.Saw[nCH].Mode == (int)eCuttingMode.Dual || DICING_.Saw[nCH].Mode == (int)eCuttingMode.Z1) {
                                    CDbl.Is[CDbl.Sp1RunAutoDnPitch] = CDbl.Is[CDbl.Sp1RunAutoDnPitch] + CDbl.Is[CDbl.Sp1AutoDownPitch];
                                }
                            }
                        } // CH1 SPINDLE Z1 MANUAL DOWN !
                        if (cMATH.Multiple(CInt.Is[CInt.Sp2AutoDownChkCnt], BLADE_.UseCnt[(int)eSpindle.Sp2])) {
                            if (CMC.Is[CMC.CuttingAutoDownInterlockPitch] >= CDbl.Is[CDbl.Sp2RunAutoDnPitch]) {
                                if (DICING_.Saw[nCH].Mode == (int)eCuttingMode.Dual || DICING_.Saw[nCH].Mode == (int)eCuttingMode.Z2) {
                                    CDbl.Is[CDbl.Sp2RunAutoDnPitch] = CDbl.Is[CDbl.Sp2RunAutoDnPitch] + CDbl.Is[CDbl.Sp2AutoDownPitch];
                                }
                            }
                        } // CH2 SPINDLE Z2 MANUAL DOWN !
                        #endregion Check Manual Auto Down

                        DualCountComplete((eTable)isSTAGE, i, nCH, SP1Cut, SP2Cut);
                        LogWR_.DebugPrint(scutMsg + "(" + SP1Cut.ToString() + "/" + SP2Cut.ToString() + ")", DebugDicing);
                        ChkCutLine(tn, (eTable)isSTAGE, nCH, x, (eCuttingMode)SelectCuttingMode); // HK 190516 CUTTING LINE INSPECIOTN 기능 추가.
                    } // SAWING COUNT!
                    while (!ChkContack(tn, (eTable)isSTAGE, nCH, SelectCuttingMode, (int)eContackMode.Chanual, false)) UTIL_.DELAY(300);
                    CInt.Is[CInt.CurSawCnt[isSTAGE]] = 0;
                    TimeSpan SawTact;
                    try {
                        if (nCH == 0) {
                            LOT.Info[tn].Ch1CutEnd = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                            SawTact = DateTime.Parse(LOT.Info[tn].Ch1CutEnd) - DateTime.Parse(LOT.Info[tn].Ch1CutStart);
                            LOT.Info[tn].Ch1CutTact = SawTact.ToString(@"hh\:mm\:ss\.fff");
                            CBit.Is[CBit.Ch1Sawing] = false;
                        }
                        else {
                            LOT.Info[tn].Ch2CutEnd = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                            SawTact = DateTime.Parse(LOT.Info[tn].Ch2CutEnd) - DateTime.Parse(LOT.Info[tn].Ch2CutStart);
                            LOT.Info[tn].Ch2CutTact = SawTact.ToString(@"hh\:mm\:ss\.fff");
                            CBit.Is[CBit.Ch2Sawing] = false;
                        }
                    }
                    catch (Exception Exp) {
                        if (nCH == 0) {
                            LOT.Info[tn].Ch1CutEnd = "Null";
                            LOT.Info[tn].Ch1CutTact = "Null";
                            CBit.Is[CBit.Ch1Sawing] = false;
                        }
                        else {
                            LOT.Info[tn].Ch2CutEnd = "Null";
                            LOT.Info[tn].Ch2CutTact = "Null";
                            CBit.Is[CBit.Ch2Sawing] = false;
                        }
                        LogWR_.SaveLogException("Sawing Tact Write Error", Exp);
                    }
                } //CHANEL COUNT!
                strLogData += ETC.NewLine;
                //while (!ChkContack(tn, (eTable)isSTAGE, -1, (int)DICING_.CurDiveUseSpindle, (int)eContackMode.CuttingAfter, false));
                CInt.Is[CInt.CurCh[isSTAGE]] = 0;
            }  //GROUP COUNT!
            while (!ChkContack(tn, (eTable)isSTAGE, -1, (int)DICING_.CurDiveUseSpindle, (int)eContackMode.CuttingAfter, false)) UTIL_.DELAY(300); //  //쏘잉 완료 후 콘텍 진행 여부
        JobReset:
            LogWR_.SaveLogSawingLocation(strLogData, ((eTable)isSTAGE).ToString());
            CDO.Is[CDO.StageWaterCurtain[isSTAGE]] = false;
            CBit.Set(tn, CBit.ChkSpindleRecovery, !CBit.Is[CBit.ChkSpindleRecovery], CBit.ChkOverCut[isSTAGE], false);
            CInt.Is[CInt.CurPi[isSTAGE]] = 0;
            CBit.Set(tn, CBit.Dicing[isSTAGE], false, CBit.RunWarpage[isSTAGE], false); //두얼 다이싱 진행 완료"
            CBit.Is[CBit.MonContact] = false;
            if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) LogWR_.SaveLogCutMath(CStr.Is[CStr.LogCutMath], ((eTable)isSTAGE).ToString());
            return 0;
        }

        public static int WorkEnd(int th, int isSTAGE) {
            CBit.Set(th, CBit.LDStackerDicingWait, false, ((eTable)isSTAGE).ToString() + " 다이싱 진행 완료");
            while (!MoveSpindleZRdy(th, "MoveAllSpZReadyPos")) ;
            while (!MoveSpindleYRdy(th, "MoveAllSpYReadyPos")) ;
            CBit.Set(th, CBit.StageWork[isSTAGE], false, ((eTable)isSTAGE).ToString() + " SHEET DICING WORKED FINISH");  //STAGE SAWING 작업 완료 대기 STAGE 작업 진행 
            if (!CBit.Is[CBit.JobCancel[isSTAGE]]) {
                WorkedSheetCleanning(th, (eTable)isSTAGE); // 소재 컷팅 후 소재 세척
            }
            if (CBit.Is[CBit.OneTimeChangeVacValue[isSTAGE]]) {
                CBit.Set(th, CBit.OneTimeChangeVacValue[isSTAGE], false, ((eTable)isSTAGE).ToString() + " TEST VACUUM PARAMETER VALUE CHANGE FLOG OFF");
                CAI.Set[CAI.StageWorkVac[isSTAGE]] = CDbl.Is[CDbl.OneTimeChageVac[isSTAGE]] < 30 ? 30 : CDbl.Is[CDbl.OneTimeChageVac[isSTAGE]];
                CBit.Set(th, CBit.StageVacValueReView, true, "임시 진공값 변경 원복 플러그 ON");
            }
            if (bMF) {
                while (!MoveStage(th, (eTable)isSTAGE, CM.pLoadingUnloading, "", "", "Move" + ((eTable)isSTAGE).ToString() + "ULDPos")) ;
                Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eSpindle.Sp1]);
                Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eSpindle.Sp2]);
            }
            CBit.Set(th, CBit.DicingStart[isSTAGE], false);
            return 0;
        }

        public static void InfoSaw(int nSTAGE, int Sp1Cut, int Sp2Cut) {
            CInt.Is[CInt.SawingCnt[nSTAGE]]++;
            if (DICING_.DualCutMode[nSTAGE, CInt.Is[CInt.CurCh[nSTAGE]]] == (int)eCuttingMode.Dual) {
                if (DICING_.Result.Sp1[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]], Sp1Cut].cut) {
                    CDbl.Is[CDbl.MileafeSP1Cnt] += 1;
                    CDbl.Is[CDbl.MileafeSp1Length] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
                    BLADE_.UseCnt[(int)eSpindle.Sp1] += 1;
                    BLADE_.UseLength[(int)eSpindle.Sp1] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
                }
                if (DICING_.Result.Sp2[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]], Sp2Cut].cut) {
                    CDbl.Is[CDbl.MileafeSP2Cnt] += 1;
                    CDbl.Is[CDbl.MileafeSp2Length] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
                    BLADE_.UseCnt[(int)eSpindle.Sp2] += 1;
                    BLADE_.UseLength[(int)eSpindle.Sp2] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
                }
            }
            else if (DICING_.DualCutMode[nSTAGE, CInt.Is[CInt.CurCh[nSTAGE]]] == (int)eCuttingMode.Z1) {
                CDbl.Is[CDbl.MileafeSP1Cnt] += 1;
                CDbl.Is[CDbl.MileafeSp1Length] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
                BLADE_.UseCnt[(int)eSpindle.Sp1] += 1;
                BLADE_.UseLength[(int)eSpindle.Sp1] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
            }
            else {
                CDbl.Is[CDbl.MileafeSP2Cnt] += 1;
                CDbl.Is[CDbl.MileafeSp2Length] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
                BLADE_.UseCnt[(int)eSpindle.Sp2] += 1;
                BLADE_.UseLength[(int)eSpindle.Sp2] += CDbl.Is[CDbl.SawDistance[nSTAGE]];
            }
        }

        static public int MatchResult(int tn, int iCAM, int iChannel, ref dxyzt ResultPitch, bool bImageSave, int option = 0)
        { // - Option 센터옵셋 얼라인 마크 추가로 인하여 맵핑 카메라1개에서 roi 크기가 따로라 추가함 25.0522 HK.PARK
            int ParaIndex = 0;
            switch (iCAM)
            {
                case (int)eCAM.Mapping:
                    if (option == 0) ParaIndex = CMD.MappingCamMatchMode;
                    else ParaIndex = CMD.CenterOffsetMatchMode;
                    break;
                case (int)eCAM.Spindle1:
                    ParaIndex = CMD.Sp1CamMatchMode;
                    break;
                case (int)eCAM.Spindle2:
                    ParaIndex = CMD.Sp2CamMatchMode;
                    break;
                case (int)eCAM.PreAlign:
                    ParaIndex = CMD.PreAligCamMatchMode;
                    break;
                case (int)eCAM.MappingLow:
                    ParaIndex = CMD.MappingCamLMatchMode;
                    break;
            }// MappingCam = 0, Spindle1Cam = 1 , Spindle2Cam = 2 , PreAlignCam = 3 , MappingCamL = 4
            if (!CamProcess.Get_Find(tn, (int)CMD.Is[ParaIndex + iChannel], iCAM, iChannel, ref ResultPitch, bImageSave, option)) return -1;
            if (VISION_.Data[iCAM].GetScore >= 95) {
                LogWR_.SaveLogDetailMatching(eDetail.Machine, (eCAM)iCAM, VISION_.Data[iCAM].GetScore.ToString());
            }
            return 0;
        }

        public static bool KerfResult(int nCam, int mode) {
            bool bKerfResult; //CMD.Is[CMD.KerfMeasureMethod]
            if (mode == 0) bKerfResult = CamProcess.KerfCheckOld(nCam);//CamProcess.KerfCheck2(SelectCam);
            else if (mode == 1) bKerfResult = CamProcess.KerfCheckMetrology(nCam);
            else bKerfResult = CamProcess.KerfCheckMetrology(nCam);
            if (bKerfResult) LogWR_.SaveLogDetailKerf(eDetail.Machine, (eCAM)nCam, VISION_.Data[nCam].kerfSize.ToString(), "OK"); // log
            else LogWR_.SaveLogDetailKerf(eDetail.Machine, (eCAM)nCam, VISION_.Data[nCam].kerfSize.ToString(), "NG");
            return bKerfResult;
        }

        static public bool FindPreAlign(int tn, ePreAlign Select, ref dxyzt ResultPitch, ref dxy ResultPxl) {
            VISION_.PreAlignType = (int)Select;
            int SelectMode = CMC.Is[CMC.OptionPreAlignFind] == (int)eOptionPreAlign.NCC ? (int)eFindMode.NCC : (int)eFindMode.EdageFind;
            if (!CamProcess.Get_Find(tn, SelectMode, (int)eCAM.PreAlign, 0, ref ResultPitch, false)) return false;
            ResultPitch.x = Math.Round(ResultPitch.x, 3);
            ResultPitch.y = Math.Round(ResultPitch.y, 3);
            ResultPxl.x = (int)VISION_.Data[(int)eCAM.PreAlign].GetPxelX;
            ResultPxl.y = (int)VISION_.Data[(int)eCAM.PreAlign].GetPxelY;
            return true;
        }

        static public bool ChkThetaAlign(int tn, string comment, int iCam, int iGroup, int iCh, int mtX, int mtY, int mtTh,
            dxyz mtSPos, dxyz mtEPos, double mtThPos, dxy CamCenter, ref dxyt dRtnSPos, ref dxyt dRtnEPos, ref double dRtnThPos)
        {
            eTable seletTable = mtX == CM.TableX1 ? eTable.Stage1 : eTable.Stage2;
            dxyz RetayStart = new dxyz();
            dxyz RetayEnd = new dxyz();
            double RetayThPos = 0;
            double dThPos = mtThPos;

            for (int i = 0; i < 10; i++) {
                if (!C.Mapping.Move_CamMuti(tn, "", comment, mtX, mtY, mtTh, mtSPos.x, mtSPos.y, dThPos)) return false;
                UTIL_.DELAY(150);
                if (0 != MatchResult(tn, iCam, iCh, ref DEF.MappingAlign, false)) {
                    C.Mapping.SetWarnningLabel(seletTable);
                    ChkWarnningMappingAlign(tn, CW.RunningMassage, seletTable, iGroup, iCh, "Do you want to enter current position as the matching mark center location ?");
                    while (UTIL_.WaitWarning(tn, CW.RunningMassage, "얼라인 마크 매칭 실패")) ;
                    ChkWarnningReset();
                    if (CW.ConfirmUser[CW.RunningMassage].result) {
                        mtSPos.x = LAB_.GetActPos(mtX);
                        mtSPos.y = LAB_.GetActPos(CM.AlignY);
                        mtSPos.z = LAB_.GetActPos(CM.AlignZ);
                    }
                    else return false;
                }
                else {
                    mtSPos.x = LAB_.GetActPos(mtX) + DEF.MappingAlign.x;
                    mtSPos.y = LAB_.GetActPos(CM.AlignY) + DEF.MappingAlign.y;
                    mtSPos.z = LAB_.GetActPos(CM.AlignZ);
                }

                if (!C.Mapping.Move_CamMuti(tn, "", comment, mtX, mtY, mtTh, mtEPos.x, mtEPos.y, dThPos)) return false;
                UTIL_.DELAY(150);
                if (0 != MatchResult(tn, iCam, iCh, ref DEF.MappingAlign, false)) {
                    C.Mapping.SetWarnningLabel(seletTable);
                    ChkWarnningMappingAlign(tn, CW.RunningMassage, seletTable, iGroup, iCh, "Do you want to enter current position as the matching mark center location ?");
                    while (UTIL_.WaitWarning(tn, CW.RunningMassage, "얼라인 마크 매칭 실패")) ;
                    ChkWarnningReset();
                    if (CW.ConfirmUser[CW.RunningMassage].result) {
                        mtEPos.x = LAB_.GetActPos(mtX);
                        mtEPos.y = LAB_.GetActPos(CM.AlignY);
                        mtEPos.z = LAB_.GetActPos(CM.AlignZ);
                    }
                    else return false;
                }
                else {
                    mtEPos.x = LAB_.GetActPos(mtX) + DEF.MappingAlign.x;
                    mtEPos.y = LAB_.GetActPos(CM.AlignY) + DEF.MappingAlign.y;
                    mtEPos.z = LAB_.GetActPos(CM.AlignZ);
                }

                double CurTh = LAB_.GetActPos(mtTh);
                double th = Math.Round(cMATH.GetAlignment(mtSPos.x, mtSPos.y, mtEPos.x, mtEPos.y, CurTh, CamCenter, ref RetayStart, ref RetayEnd, ref RetayThPos, false), 3);
                if (Math.Abs(th) <= CMC.Is[CMC.AngleSpec]) {
                    dRtnSPos.x = RetayStart.x;
                    dRtnSPos.y = RetayStart.y;
                    dRtnEPos.x = RetayEnd.x;
                    dRtnEPos.y = RetayEnd.y;
                    dRtnThPos = RetayThPos;
                    return true;
                }
                dThPos += th; // SPEC OUT TH 보정
                if (!C.Mapping.Move_CamMuti(tn, "", comment, mtX, mtY, mtTh, mtEPos.x, mtEPos.y, mtThPos + th)) return false;
            }
            return false;
        }
        #endregion "다이싱"

        #region "OPERATOR"
        public static void MachineLamp(bool bFlog) {
            CDO.Is[CDO.MACHINE_TOP_LAMP] = bFlog;
            CDO.Is[CDO.MACHINE_BTM_LAMP] = bFlog;
            CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] = bFlog;
        }

        public static void MachineRunOlayOnSol(bool bFlag = true) {
            CDO.Is[CDO.SPINDLE_DOOR_CLEAN_WATER] = bFlag;
            CDO.Is[CDO.WATER_CASE_DRAIN_WATER] = bFlag;
            CDO.Is[CDO.SPINDLE_BODY_CLEAN_AIR] = bFlag;
            CDO.Is[CDO.SPINDLE_CASE_AIR] = bFlag;
        }

        public static void WaterCaseWaterAir(bool bCheck = true) {
            if (bCheck) {
                if (CBit.Is[CBit.St1DicingStart]) {
                    if (InfoAirCurtain != (int)eUSE.Use) {
                        CDO.Is[CDO.WATER_CASE_BLOW_1] = true;
                        CDO.Is[CDO.WATER_CASE_BLOW_2] = true;
                    }
                    if (InfoSpinnerSuction != (int)eUSE.Use) {
                        CDO.Is[CDO.WATER_CASE_BLOW_3] = false;
                    }
                    CDO.Is[CDO.WATER_CASE_WATER_1] = true;
                    CDO.Is[CDO.WATER_CASE_WATER_2] = true;
                    CDO.Is[CDO.WATER_CASE_WATER_3] = false;
                }
                else if (CBit.Is[CBit.St2DicingStart]) {
                    if (InfoAirCurtain != (int)eUSE.Use) {
                        CDO.Is[CDO.WATER_CASE_BLOW_1] = false;
                        CDO.Is[CDO.WATER_CASE_BLOW_2] = true;
                    }
                    if (InfoSpinnerSuction != (int)eUSE.Use) {
                        CDO.Is[CDO.WATER_CASE_BLOW_3] = true;
                    }
                    CDO.Is[CDO.WATER_CASE_WATER_1] = false;
                    CDO.Is[CDO.WATER_CASE_WATER_2] = true;
                    CDO.Is[CDO.WATER_CASE_WATER_3] = true;
                }
                else {
                    if (InfoAirCurtain != (int)eUSE.Use) {
                        CDO.Is[CDO.WATER_CASE_BLOW_1] = true;
                        CDO.Is[CDO.WATER_CASE_BLOW_2] = true;
                    }
                    if (InfoSpinnerSuction != (int)eUSE.Use) {
                        CDO.Is[CDO.WATER_CASE_BLOW_3] = true;
                    }
                    CDO.Is[CDO.WATER_CASE_WATER_1] = true;
                    CDO.Is[CDO.WATER_CASE_WATER_2] = true;
                    CDO.Is[CDO.WATER_CASE_WATER_3] = true;
                }
            }
            else {
                if (InfoAirCurtain != (int)eUSE.Use) {
                    CDO.Is[CDO.WATER_CASE_BLOW_1] = false;
                    CDO.Is[CDO.WATER_CASE_BLOW_2] = false;
                }
                if (InfoSpinnerSuction != (int)eUSE.Use) {
                    CDO.Is[CDO.WATER_CASE_BLOW_3] = false;
                }
                CDO.Is[CDO.WATER_CASE_WATER_1] = false;
                CDO.Is[CDO.WATER_CASE_WATER_2] = false;
                CDO.Is[CDO.WATER_CASE_WATER_3] = false;
            }
        }

        public static void CamShutter(eCAM CAM, bool FLAG) {
            if (eCAM.Spindle1 == CAM) {
                CDO.Is[CDO.CAM1_SHUTTER_OPEN] = FLAG;
                CDO.Is[CDO.CAM1_VISION_BLOW] = FLAG;
                CDO.Is[CDO.CAM1_SHUTTER_CLOSE] = !FLAG;
            }
            if (eCAM.Spindle2 == CAM) {
                CDO.Is[CDO.CAM2_SHUTTER_OPEN] = FLAG;
                CDO.Is[CDO.CAM2_VISION_BLOW] = FLAG;
                CDO.Is[CDO.CAM2_SHUTTER_CLOSE] = !FLAG;
            }
        }

        static public bool MoveCamCal(int tn, int m1, int m2, double tpos1, double pos, string cmd, string comment) {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo[] sm = new stMoveInfo[2];
            int[] mt = new int[2];
            double[] toller = { 0.01, 0.01 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { cmd, cmd };

            mt[0] = m1;
            mt[1] = m2;

            sm[0].Pos = tpos1;
            sm[1].Pos = pos;

            sm[0].Spd = 50;
            sm[0].Acc = sm[0].Spd * 10;
            sm[0].Dec = sm[0].Spd * 10;
            sm[0].MoveTime = 10000;

            sm[1].Spd = 50;
            sm[1].Acc = sm[1].Spd * 10;
            sm[1].Dec = sm[1].Spd * 10;
            sm[1].MoveTime = 10000;

            string sLocation = LogWR_.LogPos(mt, sm, "(ClsBASIC)CamCalMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, sm, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        static public bool MoveCamStandardFouce(int tn, string comment, int isStage, int isCam) {
            if (!ChkRunMode(tn)) return false;

            double dSheetThickness = CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness];
            stMoveInfo mt = new stMoveInfo();
            int axis = CM.AlignZ;
            double dMovePosition = CMC.Is[CMC.MappingCamStageFocusPos[isStage]];
            double LensOffsetZ = CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];
            if (isCam == (int)eCAM.MappingLow) {
                axis = CM.AlignZ;
                dMovePosition = CMC.Is[CMC.MappingCamStageFocusPos[isStage]] + LensOffsetZ;
            }
            else if (isCam == (int)eCAM.Spindle1) {
                axis = CM.SpindleZ1;
                dMovePosition = CMC.Is[CMC.Sp1StageFocusPos[isStage]];
            }
            else if (isCam == (int)eCAM.Spindle2) {
                axis = CM.SpindleZ2;
                dMovePosition = CMC.Is[CMC.Sp2StageFocusPos[isStage]];
            }
            mt.Pos = dMovePosition - dSheetThickness;
            mt.Spd = 50;
            mt.Acc = mt.Spd * 7;
            mt.Dec = mt.Spd * 7;
            mt.MoveTime = 20000;

            string sLocation = LogWR_.LogPos(axis, mt, "(ClsBASIC)CamStandardFouceMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, axis, mt, 0.01, false, true, false, "", sLog)) return false;
            return true;
        }

        static public bool MoveCamAutoFouce(int tn, string comment, int isStage, int iGroup, int iCh, int isCam, int option = 0) {
            if (CMD.Is[CMD.MappingCamAutoFocus] == (int)eUSE.NotUse) return true;
            if (!ChkRunMode(tn)) return false;

            double dSheetThickness = CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness]; // (CMD.Is[CMD.AutoFocusIndex] / 2) + CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness];
            double dStep = CMD.Is[CMD.AutoFocusStep]; // isCam == (int)eCAM.MappingLow ? (CMD.Is[CMD.AutoFocusStep] * 2) : CMD.Is[CMD.AutoFocusStep];
            int ITotalNumber = (int)Math.Round(CMD.Is[CMD.AutoFocusIndex] / dStep) + 1;
            //int Count = 0; 
            double dMovePosition;
            double LensOffsetZ = 0;
            int iSpindle = -1;
            C.Cam.Grab_Live(true);
            double[] dReturnFocus = new double[1000];
            stMoveInfo mt = new stMoveInfo();
            int axis = CM.AlignZ;
            dMovePosition = CMC.Is[CMC.MappingCamStageFocusPos[isStage]];
            if (isCam == (int)eCAM.MappingLow || isCam == (int)eCAM.Mapping) {
                LensOffsetZ = -CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];
                axis = CM.AlignZ;
                dMovePosition = CMC.Is[CMC.MappingCamStageFocusPos[isStage]] + LensOffsetZ;
            }
            else if (isCam == (int)eCAM.Spindle1) {
                iSpindle = (int)eSpindle.Sp1;
                axis = CM.SpindleZ1;
                dMovePosition = CMC.Is[CMC.Sp1StageFocusPos[isStage]];
            }
            else if (isCam == (int)eCAM.Spindle2) {
                iSpindle = (int)eSpindle.Sp2;
                axis = CM.SpindleZ2;
                dMovePosition = CMC.Is[CMC.Sp2StageFocusPos[isStage]];
            }

            double MaxFocus = 0;
            string sLocation;
            string sLog;
            for (int i = 0; i < ITotalNumber; i++) {
                mt.Pos = dMovePosition - (dSheetThickness + (i * dStep));
                if (iSpindle == ((int)eSpindle.Sp1))        mt.Pos = INTERLOCK.SPZMoveInterLockCheck(isStage, iSpindle, mt.Pos);
                else if (iSpindle == ((int)eSpindle.Sp2))   mt.Pos = INTERLOCK.SPZMoveInterLockCheck(isStage, iSpindle, mt.Pos);

                mt.Spd = 10;
                mt.Acc = mt.Spd * 7;
                mt.Dec = mt.Spd * 7;
                mt.MoveTime = 10000;

                sLocation = LogWR_.LogPos(axis, mt, "(ClsBASIC)CamAutoFouceMove_1");
                sLog = comment + sLocation;
                if (eRTN.Sucess != WRAP_.MOVE(tn, axis, mt, 0.01, false, true, false, "", sLog)) return false;
                int grapDelay = CMC.Is[CMC.AutoFocusGrapDelay] <= 0 ? 30 : (int)CMC.Is[CMC.AutoFocusGrapDelay];
                UTIL_.DELAY(grapDelay);

                double Focus = CamProcess.Get_Focus(isCam, option);
                dReturnFocus[i] = Focus;
                if (i < 3) dReturnFocus[i] = 0;
                if (MaxFocus < dReturnFocus[i]) MaxFocus = dReturnFocus[i]; //포커스 가장 잘맞는 위치  
                if (i > 5) {
                    if ((MaxFocus - 0.5) > dReturnFocus[i]) break; //포커스 맞는 위치를 벗어나고 있음
                }
            }

            double min = 0;
            double max = 0;
            double average = 0;
            int idxMin = 0;
            int idxMax = 0;
            cMATH.ArrMinMaxRangeVal(dReturnFocus, 0, ITotalNumber, ref min, ref max, ref average, ref idxMin, ref idxMax);
            mt.Pos = dMovePosition - (dSheetThickness + (idxMax * dStep));
            mt.Spd = 10;
            mt.Acc = mt.Spd * 7;
            mt.Dec = mt.Spd * 7;
            mt.MoveTime = 10000;
            sLocation = LogWR_.LogPos(axis, mt, "(ClsBASIC)CamAutoFouceMove_2");
            sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, axis, mt, 0.01, false, true, false, "", sLog)) return false;

            //포커스 데이터 전달 
            if (isStage == (int)eTable.Stage1 || isStage == (int)eTable.Stage2)
            { //(X8/TH0) (X9/TH1)
                DICING_.OldPos = DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh];
                if ((isCam == (int)eCAM.Mapping) || (isCam == (int)eCAM.MappingLow))
                {
                    DICING_.Pos[isStage, iGroup, iCh].Z[0] = mt.Pos - LensOffsetZ;
                    DICING_.Pos[isStage, iGroup, iCh].Z[1] = mt.Pos - LensOffsetZ;
                }
                FileWR_.WriteSwingAlign();
            }
            C.Cam.Grab_Live(true);
            return true;
        }

        static public bool MoveTwoPointAlignTest(int tn, string comment, int iStage, int mtY, int mtZ, double XPos, double YPos, double ZPos, double ThPos)
        {
            if (!ChkRunMode(tn)) return false;
            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { "", "", "", "" };

            mt[0] = mtY;
            mt[1] = mtZ;
            mt[2] = CM.StageX[iStage];
            mt[3] = CM.StageT[iStage];

            ms[0] = CM.GetMoveInfo(mt[0], CM.pStage1_Center);
            ms[1] = CM.GetMoveInfo(mt[1], CM.pStage1_Center);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pMappingCam_StageCenter);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pMappingCam_StageCenter);

            ms[0].Pos = YPos;
            ms[1].Pos = ZPos;
            ms[2].Pos = XPos;
            ms[3].Pos = ThPos;

            if (CM.AlignZ == mtZ)
            {
                if (!C.Mapping.CheckMappingCamShutter(tn, "TwoPointAlignTestMove_MappingCamShutterOpen")) return false;
            }
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsBASIC)TwoPointAlignTestMove");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }

        public static void SelectSpindleContactState(int nMode, bool bNew)
        {
            if (bNew)
            {
                if (nMode == (int)eContact.Sp1 || nMode == (int)eContact.All) BLADE_.NonStatus[(int)eSpindle.Sp1] = (int)eBladeState.New;
                if (nMode == (int)eContact.Sp2 || nMode == (int)eContact.All) BLADE_.NonStatus[(int)eSpindle.Sp2] = (int)eBladeState.New;
                BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
            }
        }
        public static void SetSpindleContactUse(int nMode, bool bNew)
        {
            if (nMode == (int)eContact.Sp1 || nMode == (int)eContact.All)
            {
                if (!bNew) BLADE_.NonStatus[(int)eSpindle.Sp1] = (int)eBladeState.Use;
                BLADE_.UseCnt[(int)eSpindle.Sp1] = 0;
                BLADE_.UseLength[(int)eSpindle.Sp1] = 0;
                CDbl.Is[CDbl.Sp1RunAutoDnPitch] = 0;
                CDbl.Is[CDbl.Sp1Contact] = CMC.Is[CMC.SP1NonContactResult];
                CDO.Is[CDO.SPINDLE1_NCS_COVER_OPEN] = false;
                CDO.Is[CDO.SPINDLE1_NCS_COVER_CLOSE] = true;
                CDO.Is[CDO.SPINDLE1_WHEEL_COVER_OPEN] = false;
                CDO.Is[CDO.SPINDLE1_WHEEL_COVER_CLOSE] = true;
                CBit.Is[CBit.Sp1NonContactRun] = false;
            }
            if (nMode == (int)eContact.Sp2 || nMode == (int)eContact.All)
            {
                if (!bNew) BLADE_.NonStatus[(int)eSpindle.Sp2] = (int)eBladeState.Use;
                BLADE_.UseCnt[(int)eSpindle.Sp2] = 0;
                BLADE_.UseLength[(int)eSpindle.Sp2] = 0;
                CDbl.Is[CDbl.Sp2RunAutoDnPitch] = 0;
                CDbl.Is[CDbl.Sp2Contact] = CMC.Is[CMC.SP2NonContactResult];
                CDO.Is[CDO.SPINDLE2_NCS_COVER_OPEN] = false;
                CDO.Is[CDO.SPINDLE2_NCS_COVER_CLOSE] = true;
                CDO.Is[CDO.SPINDLE2_WHEEL_COVER_OPEN] = false;
                CDO.Is[CDO.SPINDLE2_WHEEL_COVER_CLOSE] = true;
                CBit.Is[CBit.Sp2NonContactRun] = false;
            }
        }

        public static void ResetNonContectBit() {
            CBit.Is[CBit.Sp1NonContactRun] = false;
            CBit.Is[CBit.Sp2NonContactRun] = false;
        }
        static bool DelayContactCleaning(int delay) {
            for (int n = 0; n < delay; n++) {
                UTIL_.DELAY(1);
                if (CBit.Is[CBit.PushStop]) return false;
                if (CBit.Is[CBit.MCError]) return false;   
            }
            return true;
        }
        static public int CleanningNonContact(int tn, int iMode) {
            int CleanErrcount = 0;
            int RetryCheckCnt = 0;
            CDO.Is[CDO.STAGE1_WATER_CURTAIN] = false;
            CDO.Is[CDO.STAGE2_WATER_CURTAIN] = false;
            LogWR_.SaveContactLog(((eContact)iMode).ToString() + " Contact - Cleaning ! -> Water On [" + CMC.Is[CMC.NonContackWaterDelay].ToString() + "]", "");
            if (iMode == (int)eContact.Sp1 || iMode == (int)eContact.Sp2) {
                if ((int)CMC.Is[CMC.NonContackWaterDelay] > 0) {
                    CDO.Is[CDO.SpindleNCSWater[iMode]] = true;
                }
                CDO.Is[CDO.SpindleSetupBlow[iMode]] = false;
                if (!DelayContactCleaning((int)CMC.Is[CMC.NonContackWaterDelay])) {
                    CDO.Is[CDO.SpindleNCSWater[iMode]] = false;
                    return 1;
                }
                CDO.Is[CDO.SpindleNCSWater[iMode]] = false;
                LAB_.BitOut((short)CDO.SpindleNCSWater[iMode], false);

                LogWR_.SaveContactLog(((eContact)iMode).ToString() + " Contact - Cleaning ! -> Air On [" + CMC.Is[CMC.NonContackAirDelay].ToString() + "]", "");
            RetryAir:
                CDO.Is[CDO.SpindleNCSAirBlow[iMode]] = true;
                if (!DelayContactCleaning((int)CMC.Is[CMC.NonContackAirDelay])) {
                    CDO.Is[CDO.SpindleNCSAirBlow[iMode]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[iMode]] = false;
                    return 1;
                }
                CDO.Is[CDO.SpindleNCSAirBlow[iMode]] = false;
                CDO.Is[CDO.SpindleSetupBlow[iMode]] = false;
                if (CDI.Is[CDI.SpindleNCS_NG[iMode]]) {
                    CleanErrcount++;
                    if (CleanErrcount < 3) goto RetryAir;
                    if (CMC.Is[CMC.UseNonContactCleanTrayCheck] == (int)eUSE.Use) {
                        CBit.Is[CBit.NonContactCleanCheck[iMode]] = true;
                        if (RetryCheckCnt > 0) return -1;
                        if (!CloseNCSCover(tn, (eSpindle)iMode, ((eContact)iMode).ToString() + "NCSCoverClose")) return -1;
                        CDO.Is[CDO.SpindleNCSWater[iMode]] = false;
                        for (int n = 0; n < CMC.Is[CMC.NonContactCleanTrayOnOffRepeat]; n++)  {
                            CDO.Is[CDO.SpindleNCSAirBlow[iMode]] = true;
                            UTIL_.DELAY((int)CMC.Is[CMC.NonContactCleanTrayOnOffTime]);
                            CDO.Is[CDO.SpindleNCSAirBlow[iMode]] = false;
                            UTIL_.DELAY((int)CMC.Is[CMC.NonContactCleanTrayOnOffTime]);
                        }
                        if (!OpenNCSCover(tn, (eSpindle)iMode, ((eContact)iMode).ToString() + "NCSCoverOpen")) return -1;
                        RetryCheckCnt++;
                        goto RetryAir;
                    }
                    return -1;
                }
            }
            else {
                CDO.Is[CDO.SPINDLE1_SETUP_BLOW] = false;
                CDO.Is[CDO.SPINDLE2_SETUP_BLOW] = false;
                if ((int)CMC.Is[CMC.NonContackWaterDelay] > 0) {
                    CDO.Is[CDO.SPINDLE1_NCS_WATER] = true;
                    CDO.Is[CDO.SPINDLE2_NCS_WATER] = true;
                }
                if (!DelayContactCleaning((int)CMC.Is[CMC.NonContackWaterDelay])){
                    CDO.Is[CDO.SPINDLE1_NCS_WATER] = false;
                    CDO.Is[CDO.SPINDLE2_NCS_WATER] = false;
                    return 1;
                }
                CDO.Is[CDO.SPINDLE1_NCS_WATER] = false;
                CDO.Is[CDO.SPINDLE2_NCS_WATER] = false;
                LAB_.BitOut(CDO.SPINDLE1_NCS_WATER, false);
                LAB_.BitOut(CDO.SPINDLE2_NCS_WATER, false);

                LogWR_.SaveContactLog(((eContact)iMode).ToString() + " Contact - Cleaning ! -> Air On [" + CMC.Is[CMC.NonContackAirDelay].ToString() + "]", "");
            RetryDualAir:
                CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = true;
                CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = true;
                if (!DelayContactCleaning((int)CMC.Is[CMC.NonContackAirDelay])) {
                    CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = false;
                    CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = false;
                    CDO.Is[CDO.SPINDLE1_SETUP_BLOW] = false;
                    CDO.Is[CDO.SPINDLE2_SETUP_BLOW] = false;
                    return 1;
                }
                CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = false;
                CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = false;
                CDO.Is[CDO.SPINDLE1_SETUP_BLOW] = false;
                CDO.Is[CDO.SPINDLE2_SETUP_BLOW] = false;
                if (CDI.Is[CDI.SP1_NCS_NG] || CDI.Is[CDI.SP2_NCS_NG]) {
                    CleanErrcount++;
                    if (CleanErrcount < 3) goto RetryDualAir;
                    if (CMC.Is[CMC.UseNonContactCleanTrayCheck] == (int)eUSE.Use) {
                        CBit.Is[CBit.Sp1NonContactCleanCheck] = true;
                        CBit.Is[CBit.Sp2NonContactCleanCheck] = true;
                        if (RetryCheckCnt > 0) return -1;
                        if (!CloseSpindleNCSCover(tn, "AllSpinldeNCSCoverClose")) return -1;
                        CDO.Is[CDO.SPINDLE1_NCS_WATER] = false;
                        CDO.Is[CDO.SPINDLE2_NCS_WATER] = false;
                        for (int n = 0; n < CMC.Is[CMC.NonContactCleanTrayOnOffRepeat]; n++) {
                            CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = true;
                            CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = true;
                            UTIL_.DELAY((int)CMC.Is[CMC.NonContactCleanTrayOnOffTime]);
                            CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = false;
                            CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = false;
                            UTIL_.DELAY((int)CMC.Is[CMC.NonContactCleanTrayOnOffTime]);
                        }
                        if (!OpenSpindleNCSCover(tn, "AllSpindleNCSCoverOpen")) return -1;
                        RetryCheckCnt++;
                        goto RetryDualAir;
                    }
                    return -1;
                }
            }
            CBit.Is[CBit.Sp1NonContactCleanCheck] = false;
            CBit.Is[CBit.Sp2NonContactCleanCheck] = false;
            return 0;
        } // 0:크리닝 완료, -1:크리닝 실패, 1:설비 정지 또는 에러 정지일 경우
        static public bool GetNonContact(int tn, string comment, int nContact, bool bFistContack, bool bNew, string index = "-") {
            long TackStart;
            int[] iMT;
            double[] dSearchSpd;
            double[] dSearchUpSpd;
            double[] dSPEndPos;
            double[] dSPWaitPos;
            int iREPEAT_CNT;
            int ResultRepeat = 0;
            double[] dAveContact;
            int[] SpState;
            double UpBuffer = CMC.Is[CMC.SPStartBuffer] < 0.01 ? 0.03 : CMC.Is[CMC.SPStartBuffer];
            double SearchSpd = CMC.Is[CMC.NocContackSearchSpd] < 0.001 ? 0.005 : CMC.Is[CMC.NocContackSearchSpd];
            int RtnCleaning;

            CBit.Is[CBit.RunContact] = true;
            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact Start!!", "");
            if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                iMT = new int[1];
                dSearchSpd = new double[1];
                dSearchUpSpd = new double[1];
                dSPEndPos = new double[1];
                dSPWaitPos = new double[1];
                dAveContact = new double[1];
                SpState = new int[1];
                iMT[0] = CM.SpindleZ[nContact]; //mMT.mtSPINDLE1_Z;
                dSearchSpd[0] = 1; //SearchSpd;
                dSearchUpSpd[0] = 5;
                dSPEndPos[0] = CMC.Is[CMC.SpindleNonContactDownPos[nContact]]; //SP Z축 MAX DOWN 위치 (NCS 감지 다운)      
                dAveContact[0] = 0;
                SpState[0] = nContact == (int)eContact.Sp1 ? BLADE_.NonStatus[(int)eSpindle.Sp1] : BLADE_.NonStatus[(int)eSpindle.Sp2];
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact Status Check!!", "");
                SelectSpindleContactState(nContact, bNew);
            } //스핀들1개만 논콘텍 진행
            else {
                iMT = new int[2];
                dSearchSpd = new double[2];
                dSearchUpSpd = new double[2];
                dSPEndPos = new double[2];
                dSPWaitPos = new double[2];
                dAveContact = new double[2];
                SpState = new int[2];
                for (int n = 0; n < iMT.Length; n++) {
                    iMT[n] = CM.SpindleZ[n];
                    dSearchSpd[n] = 1;//SearchSpd;
                    dSearchUpSpd[n] = 5;
                    dSPEndPos[n] = CMC.Is[CMC.SpindleNonContactDownPos[n]];
                    CBit.Is[CBit.NonSensing[n]] = false;
                    dAveContact[n] = 0;
                }
                SpState[0] = BLADE_.NonStatus[(int)eSpindle.Sp1];
                SpState[1] = BLADE_.NonStatus[(int)eSpindle.Sp2];
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact Status Check!!", "");
                SelectSpindleContactState(nContact, bNew);
            } //스핀들 2개 논콘텍 진행

            int iRetryCount = 0;
            long GetTickCount = Environment.TickCount;
            Stopwatch tStamp = Stopwatch.StartNew();
            LogWR_.DebugPrint("논-콘텍 시작/" + (Environment.TickCount - GetTickCount).ToString(), DebugChuctNon);
            LogClass(tn, "NON-CONTACT " + ((eContact)nContact).ToString(), "START");
        ReStart:
            iREPEAT_CNT = 0;
            #region >> 논 콘텍 시작 전 상태 확인 
            if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - Water ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                NCSAirWater((eContact)nContact, true, false);
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - RPM CHECK ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                Iverter.SetRPM(nContact, CMC.Is[CMC.StandardRPM]);
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - SPINDLE Z UP ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!MoveSpindleZ(tn, (eSpindle)nContact, CM.pRdy, comment + "Move" + ((eSpindle)nContact).ToString() + "ZReadyPos")) return false;
                TackStart = Environment.TickCount; //척콘텍 택-타임 시작
                if (CMC.Is[CMC.UseAirOnBeforeNonContactCoverOpen] == (int)eUSE.Use) {
                    CBit.Is[CBit.BeforeNonCoverOpen_AirOn] = true;
                    if (CMC.Is[CMC.NonBeforeCoverOpenAirOnTime] > 0) {
                        CDO.Is[CDO.SpindleNCSWater[nContact]] = false;
                        CDO.Is[CDO.SpindleNCSAirBlow[nContact]] = true;
                        UTIL_.DELAY((int)CMC.Is[CMC.NonBeforeCoverOpenAirOnTime]);
                        CDO.Is[CDO.SpindleNCSAirBlow[nContact]] = false;
                    }
                }
                CBit.Is[CBit.BeforeNonCoverOpen_AirOn] = false;
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - NCS COVER OPEN ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!OpenNCSCover(tn, (eSpindle)nContact, comment + ((eContact)nContact).ToString() + "NCSCoverOpen")) return false;
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - WHEEL COVER OPEN ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!OpenWheelCover(tn, (eSpindle)nContact, comment + ((eContact)nContact).ToString() + "WheelCoverOpen")) return false;
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - Y-AXIS CONTACT POSITION ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!MoveSpindleNonContact(tn, comment + "Move" + ((eSpindle)nContact).ToString() + "YContactPos", nContact)) return false;
                Iverter.Change_SpindleSpeed(nContact, (int)eRPM.Standard, ref BLADE_.dSetRpm[nContact]);
                if (!Iverter.GetBusy(nContact)) Iverter.Run(nContact, true);
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - RPM CHECK ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!Iverter.WaitRPM(nContact, BLADE_.dSetRpm[nContact])) {
                    NonContectCover((eSpindle)nContact, stBIT.Close);
                    CE.On(CE.emsSPRunningOverTime[nContact]);
                    Iverter.mRefPRM[nContact] = CMC.Is[CMC.StandardRPM];
                    goto NonContactFail;
                }//5초 동안 속도 도달 실패
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - CLEANING ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                RtnCleaning = CleanningNonContact(tn, nContact);
                if (0 != RtnCleaning) {
                    CBit.Is[CBit.Sp1NonContactCleanCheck] = false;
                    CBit.Is[CBit.Sp2NonContactCleanCheck] = false;
                    if (!MoveSpindleZ(tn, (eSpindle)nContact, CM.pRdy, comment + "Move" + ((eSpindle)nContact).ToString() + " ZReadyPos")) goto NonContactFail;
                    NonContectCover((eSpindle)nContact, stBIT.Close);
                    if (-1 == RtnCleaning) CE.On(CE.emsNonContackAlarm[nContact]);
                    goto NonContactFail;
                } //논-콘텍 센서 세척
                CBit.Is[CBit.RunNonContact[nContact]] = true;
                CDbl.Is[CDbl.ContactEndPos[nContact]] = dSPEndPos[0];
                if (!OpenNCSCover(tn, (eSpindle)nContact, comment + ((eContact)nContact).ToString() + "NCSCoverOpen")) return false;
                if (!MoveSpindleZNonContactStart(tn, comment + "Move" + ((eSpindle)nContact).ToString() + "Z_NonContactStartPos", nContact, SpState[0])) goto NonContactFail; //논-콘텍 초기 시작 위치 (추후 NEW/USE 구분)
            }  // sp1 or sp2 하나면 논 콘텍 진행
            else {
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - Water ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                for (int n = 0; n < iMT.Length; n++) {
                    NCSAirWater((eContact)n, true, false);
                }
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - RPM CHECK ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                Iverter.SetRPM(CMC.Is[CMC.StandardRPM], CMC.Is[CMC.StandardRPM]);
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - SPINDLE Z UP ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                TackStart = Environment.TickCount; //척콘텍 택-타임 시작
                if (CMC.Is[CMC.UseAirOnBeforeNonContactCoverOpen] == (int)eUSE.Use) {
                    CBit.Is[CBit.BeforeNonCoverOpen_AirOn] = true;
                    if (CMC.Is[CMC.NonBeforeCoverOpenAirOnTime] > 0) {
                        CDO.Is[CDO.SPINDLE1_NCS_WATER] = false;
                        CDO.Is[CDO.SPINDLE2_NCS_WATER] = false;
                        CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = true;
                        CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = true;
                        UTIL_.DELAY((int)CMC.Is[CMC.NonBeforeCoverOpenAirOnTime]);
                        CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = false;
                        CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = false;
                    }
                }
                CBit.Is[CBit.BeforeNonCoverOpen_AirOn] = false;
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - NCS COVER OPEN ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!OpenSpindleNCSCover(tn, comment + "AllSpindleNCSCoverOpen")) return false;
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - WHEEL COVER OPEN ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!OpenSpindleWheelCover(tn, comment + "Sp1Sp2WheelCoverOpen")) return false;
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - Y-AXIS CONTACT POSITION ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!MoveSpindleNonContact(tn, comment + "MoveAllSpY_NonContactPos")) return false;
                Iverter.Change_SpindleSpeed((int)eContact.Sp1, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eContact.Sp1]);
                Iverter.Change_SpindleSpeed((int)eContact.Sp2, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eContact.Sp2]);
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - RPM CHECK ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                if (!Iverter.AllChkSpindleDicingRPM((int)CMC.Is[CMC.StandardRPM], (int)CMC.Is[CMC.StandardRPM], ref BLADE_.dSetRpm[0], ref BLADE_.dSetRpm[1])) {
                    NonContectCover(stBIT.Close);
                    if (Iverter.mConvActRPM[0] < CMC.Is[CMC.StandardRPM] - 500 || Iverter.mConvActRPM[0] > CMC.Is[CMC.StandardRPM] + 500) {
                        CE.On(CE.emsSP1_RunningOverTime);
                    }
                    if (Iverter.mConvActRPM[1] < CMC.Is[CMC.StandardRPM] - 500 || Iverter.mConvActRPM[1] > CMC.Is[CMC.StandardRPM] + 500) {
                        CE.On(CE.emsSP2_RunningOverTime);
                    }
                    Iverter.mRefPRM[0] = CMC.Is[CMC.StandardRPM];
                    Iverter.mRefPRM[1] = CMC.Is[CMC.StandardRPM];
                    goto NonContactFail;
                }//스핀들 회전 상태 확인
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - CLEANING ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                RtnCleaning = CleanningNonContact(tn, nContact);
                if (RtnCleaning != 0) {
                    CBit.Is[CBit.Sp1NonContactCleanCheck] = false;
                    CBit.Is[CBit.Sp2NonContactCleanCheck] = false;
                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) goto NonContactFail;
                    NonContectCover(stBIT.Close);
                    if (RtnCleaning == -1) CE.On(CE.emsNonContackAlarm[2]);
                    goto NonContactFail;
                } //논-콘텍 센서 세척
                for (int n = 0; n < iMT.Length; n++) {
                    CBit.Is[CBit.RunNonContact[n]] = true;
                    CDbl.Is[CDbl.ContactEndPos[n]] = dSPEndPos[n];
                }
                if (!OpenSpindleNCSCover(tn, comment + "AllSpindleNCSCoverOpen")) return false;
                if (!MoveSpindleZNonContactStart(tn, comment + "MoveAllSpZ_NonContactStartPos")) goto NonContactFail;
            } // 스핀들 2개 논콘텍 진행
        #endregion << 논 콘텍 시작 전 상태 확인 

        #region "논-콘텍 동작"
        REPEAT_RUN:
            //open 안되어 있으면 에러 처리로~~
            if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
            
            } //싱글 논!
            else {

            } //두알 논!
            UTIL_.DELAY(77);
            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact 전에 확인 ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
            for (int i = 0; i < iMT.Length; i++) {
                if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.All) {
                    if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                        if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                        CE.On(CE.eSp1_NCSCoverOpenFail);
                        goto NonContactFail;
                    }
                    if (!CDI.Is[CDI.SPINDLE1_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_WHEEL_COVER_CLOSE]) {
                        if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                        CE.On(CE.eSp1_WheelCoverOpenFail);
                        goto NonContactFail;
                    }
                } //spindle1 ncs wheel cover 상태 확인 
                if (nContact == (int)(int)eContact.Sp2 || nContact == (int)eContact.All) { 
                    if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]){
                        if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                        CE.On(CE.eSp2_NCSCoverOpenFail);
                        goto NonContactFail;
                    }
                    if (!CDI.Is[CDI.SPINDLE2_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_WHEEL_COVER_CLOSE]){
                        if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                        CE.On(CE.eSp2_WheelCoverOpenFail);
                        goto NonContactFail;
                    }
                } //spindle2 ncs wheel cover 상태 확인
            } // 논콘텍 전  
            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - StartMove ! " + dSPEndPos.ToString() + "/" + dSearchSpd.ToString() + " [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
            LAB_.StartMove(iMT, dSPEndPos, dSearchSpd, true, 77);
            while (true) { //구동 타임 아웃 설정
                UTIL_.DELAY(1);
                if (CBit.Is[CBit.PushStop]) {
                    if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.All) CAXM.AxmMoveEStop(CM.SpindleZ1);
                    if (nContact == (int)eContact.Sp2 || nContact == (int)eContact.All) CAXM.AxmMoveEStop(CM.SpindleZ2);
                    UTIL_.DELAY(100);
                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                    goto NonContactFail;
                } // 논-콘텍 중에 stop 버튼 클릭됨

                if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                    if (CDI.Is[CDI.SpindleNCS_OK[nContact]]) {
                        CAXM.AxmMoveEStop(iMT[0]);
                        LogWR_.DebugPrint("SETTING = " + LAB_.GetActPos(iMT[0]) + "/" + (Environment.TickCount - GetTickCount).ToString(), DebugChuctNon);
                        if (iREPEAT_CNT == 0){
                            dSPWaitPos[0] = Math.Round(LAB_.GetActPos(iMT[0]) - UpBuffer, 3); //1차 2차 논콘텍시 이송대기위치 
                            dSearchSpd[0] = SearchSpd;
                            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - first searching ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                        } //첫 감지 됨
                        else if (iREPEAT_CNT == 1) {
                            CDbl.Is[CDbl.NonContactFirstPos[nContact]] = LAB_.GetActPos(iMT[0]);
                            LogWR_.SaveMeasireDataLog("(SPINDLE_" + (nContact + 1).ToString() + ")FIRST CONTACT POS : " + CDbl.Is[CDbl.NonContactFirstPos[nContact]].ToString("0.000"), "");
                            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - sencond searching ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                        } //2번째 감지 됨
                        else if (iREPEAT_CNT == 2) {
                            CDbl.Is[CDbl.NonContactSecondPos[nContact]] = LAB_.GetActPos(iMT[0]);
                            LogWR_.SaveMeasireDataLog("(SPINDLE_" + (nContact + 1).ToString() + ")SECOND CONTACT POS : " + CDbl.Is[CDbl.NonContactSecondPos[nContact]].ToString("0.000"), "");
                            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - last searching ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                        } //3번째 감지 됨
                        break;
                    } // 논콘텍 센서 상태 확인 
                    if (CDO.Is[CDO.NCSCoverClose[nContact]] || !CDO.Is[CDO.NCSCoverOpen[nContact]]) {
                        CAXM.AxmMoveEStop(iMT[0]);
                        if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                        CE.On(CE.emsSpZNotMove_NCSCoverNotOpen[nContact]);
                        return false;
                    }
                    if (CM.STS[iMT[0]].bSensorCW) {
                        for (int i = 0; i < iMT.Length; i++) { LAB_.SStop(iMT[i], "CONTACT CHECK -> INTERLOCK CW LIMIT SENSER SENSING"); }
                        LAB_.DirectStartMove(iMT[0], CM.DATA[iMT[0], CM.pRdy].Pos, 100, comment, true);
                        while (CM.STS[iMT[0]].bBusy) UTIL_.DELAY(100);
                        NonContectCover((eSpindle)nContact, stBIT.Close);
                        CE.On(CE.emsNonContactCwLimitSensing[nContact]);
                        goto NonContactFail;
                    } // +limit 센서 상태 확인 센서 감지면 에러
                    if (CM.STS[iMT[0]].CurrentPosition >= dSPEndPos[0]) {
                        for (int i = 0; i < iMT.Length; i++) { LAB_.SStop(iMT[i], "CONTACT CHECK -> INTERLOCK END POSITION"); }
                        LAB_.DirectStartMove(iMT[0], CM.DATA[iMT[0], CM.pRdy].Pos, 100, comment, true);
                        while (CM.STS[iMT[0]].bBusy) UTIL_.DELAY(100);
                        NonContectCover((eSpindle)nContact, stBIT.Close);
                        CE.On(CE.emsNonContactFail[nContact]);
                        goto NonContactFail;
                    } // 논-콘텍 다운 완료 위치와 같거나 크면 에러 처리
                } // sp1 or sp2 스핀들 하나만 논콘텍 실행
                else {
                    for (int n = 0; n < iMT.Length; n++) {
                        if (CDI.Is[CDI.SpindleNCS_OK[n]]) {
                            CAXM.AxmMoveEStop(iMT[n]);
                            CBit.Is[CBit.NonSensing[n]] = true;
                        } //논콘텍 센서 상태 확인
                    }
                    if (CDO.Is[CDO.SPINDLE1_NCS_COVER_CLOSE] || !CDO.Is[CDO.SPINDLE1_NCS_COVER_OPEN]) {
                        CAXM.AxmMoveEStop(iMT[0]);
                        CAXM.AxmMoveEStop(iMT[1]);
                        UTIL_.DELAY(77);
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.DirectStartMove(iMT[i], CM.DATA[iMT[i], CM.pRdy].Pos, 100, comment, true);
                        }
                        while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                        CE.On(CE.emsSp1ZNotMove_NCSCoverNotOpen);
                        goto NonContactFail;
                    }
                    if (CDO.Is[CDO.SPINDLE2_NCS_COVER_CLOSE] || !CDO.Is[CDO.SPINDLE2_NCS_COVER_OPEN]) {
                        CAXM.AxmMoveEStop(iMT[0]);
                        CAXM.AxmMoveEStop(iMT[1]);
                        UTIL_.DELAY(77);
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.DirectStartMove(iMT[i], CM.DATA[iMT[i], CM.pRdy].Pos, 100, comment, true);
                        }
                        while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                        CE.On(CE.emsSp2ZNotMove_NCSCoverNotOpen);
                        goto NonContactFail;
                    }
                    if (CM.STS[iMT[0]].bSensorCW || CM.STS[iMT[1]].bSensorCW) {
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.EStop(iMT[i], "CONTACT CHECK -> INTERLOCK CW LIMIT SENSOR SENSING");
                        }
                        UTIL_.DELAY(77);
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.DirectStartMove(iMT[i], CM.DATA[iMT[i], CM.pRdy].Pos, 100, comment, true);
                        }
                        while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                        CE.On(CE.emsNonContactZAxisCwLimitSensing);
                        goto NonContactFail;
                    } // +limit 센서 상태 확인 센서 감지면 에러
                    if (CM.STS[iMT[0]].CurrentPosition >= dSPEndPos[0] || CM.STS[iMT[1]].CurrentPosition >= dSPEndPos[1]) {
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.EStop(iMT[i], "CONTACT CHECK -> INTERLOCK END POSITION");
                        }
                        UTIL_.DELAY(77);
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.DirectStartMove(iMT[i], CM.DATA[iMT[i], CM.pRdy].Pos, 100, comment, true);
                        }
                        while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                        NonContectCover(stBIT.Close);
                        CE.On(CE.emsSPNonContactFail);
                        goto NonContactFail;
                    } // 논-콘텍 다운 완료 위치와 같거나 크면 에러 처리
                    if (CBit.Is[CBit.NonSensing[0]] && CBit.Is[CBit.NonSensing[1]]) {
                        LogWR_.DebugPrint("SETTING = SP1 : " + LAB_.GetActPos(iMT[0]) + " SP2 : " + LAB_.GetActPos(iMT[1]) + "/" + (Environment.TickCount - GetTickCount).ToString(), DebugChuctNon);
                        for (int n = 0; n < iMT.Length; n++) {
                            if (iREPEAT_CNT == 0) {
                                dSPWaitPos[n] = Math.Round(LAB_.GetActPos(iMT[n]) - UpBuffer, 3); //1차 2차 논콘텍시 이송대기위치 
                                dSearchSpd[n] = SearchSpd;
                                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - first searching ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                            }
                            if (iREPEAT_CNT == 1) {
                                CDbl.Is[CDbl.NonContactFirstPos[n]] = LAB_.GetActPos(iMT[n]);
                                LogWR_.SaveMeasireDataLog("(SPINDLE_" + (n + 1).ToString() + ")FIRST CONTACT POS : " + CDbl.Is[CDbl.NonContactFirstPos[n]].ToString("0.000"), "");
                                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - sencond searching ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                            } //2번째 감지 됨 
                            if (iREPEAT_CNT == 2) {
                                CDbl.Is[CDbl.NonContactSecondPos[n]] = LAB_.GetActPos(iMT[n]);
                                LogWR_.SaveMeasireDataLog("(SPINDLE_" + (n + 1).ToString() + ")SECOND CONTACT POS : " + CDbl.Is[CDbl.NonContactSecondPos[n]].ToString("0.000"), "");
                                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - last searching ! [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                            } //3번째 감지 됨
                        }
                        break;
                    } // sp1/sp2 둘다 논콘텍 센서 감지 되면 if문 안으로 

                    // 구동안하고 있으면 에러 처리추가해야 함!!!! hk.park 25.0416
                    bool bMovingCheck = true;
                    if (!CBit.Is[CBit.NonSensing[0]]) {
                        if (!CM.STS[iMT[0]].bBusy) bMovingCheck = false;
                    } // 센서 확인 못했는데 구동 안하고 있으면 에러 처리
                    if (!CBit.Is[CBit.NonSensing[1]]) {
                        if (!CM.STS[iMT[1]].bBusy) bMovingCheck = false;
                    } // 센서 확인 못했는데 구동 안하고 있으면 에러 처리
                    if (!bMovingCheck) {
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.EStop(iMT[i], "CONTACT CHECK -> INTERLOCK END POSITION");
                        }
                        UTIL_.DELAY(77);
                        for (int i = 0; i < iMT.Length; i++) {
                            LAB_.DirectStartMove(iMT[i], CM.DATA[iMT[i], CM.pRdy].Pos, 100, comment, true);
                        }
                        while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                        NonContectCover(stBIT.Close);
                        CE.On(CE.emsNonContactSensorSearchingFail);
                        goto NonContactFail;
                    }
                } //스핀들 두개 논콘텍 실행
            }
            iREPEAT_CNT += 1;
            if (iREPEAT_CNT < 3) { // 반복으로 논콘텍 진행
                LogWR_.DebugPrint("논-콘텍 반복 시작 위치/" + (Environment.TickCount - GetTickCount).ToString(), DebugChuctNon);
                for (int i = 0; i < iMT.Length; i++) {
                    if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.All) {
                        if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                            CE.On(CE.eSp1_NCSCoverOpenFail);
                            goto NonContactFail;
                        }
                        if (!CDI.Is[CDI.SPINDLE1_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_WHEEL_COVER_CLOSE]) {
                            CE.On(CE.eSp1_WheelCoverOpenFail);
                            goto NonContactFail;
                        }
                    } //spindle1 ncs wheel cover 상태 확인 
                    if (nContact == (int)(int)eContact.Sp2 || nContact == (int)eContact.All) {
                        if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]) {
                            CE.On(CE.eSp2_NCSCoverOpenFail);
                            goto NonContactFail;
                        }
                        if (!CDI.Is[CDI.SPINDLE2_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_WHEEL_COVER_CLOSE]) {
                            CE.On(CE.eSp2_WheelCoverOpenFail);
                            goto NonContactFail;
                        }
                    } //spindle2 ncs wheel cover 상태 확인
                }
                //여기서 올려야 하는딩 왜 내려감.?? 위치값은 올림?? HK.PARK 25.0416
                UTIL_.DELAY(50);
                if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                    while (CM.STS[iMT[0]].bBusy) UTIL_.DELAY(100);
                } //스핀들 하나만 논콘텍 진행
                else {
                    while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                } //스핀들 두개 논콘텍 진행
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - 재측정 ! " + dSPWaitPos.ToString() + "/" + dSearchUpSpd.ToString() + " [REPEAT COUNT" + iREPEAT_CNT.ToString() + "]", "");
                LAB_.StartMove(iMT, dSPWaitPos, dSearchUpSpd, true, 77); // 논콘텍 재시작 시 센서 벗어나는 위치로 이송
                if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                    while (CM.STS[iMT[0]].bBusy) UTIL_.DELAY(100);
                } //스핀들 하나만 논콘텍 진행
                else {
                    while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                    for (int n = 0; n < iMT.Length; n++) {
                        CBit.Is[CBit.NonSensing[n]] = false;
                    }
                } //스핀들 두개 논콘텍 진행
                  //UTIL_.DELAY(5000);
                goto REPEAT_RUN;
            } //논콘텍 진행 !

            // 논콘텍 완료 후 데이터 정립 
            CDbl.Is[CDbl.ContactCycleTime] = (Environment.TickCount - TackStart) / 1000;
            LogWR_.DebugPrint("논-콘텍 완료/" + (Environment.TickCount - GetTickCount).ToString(), DebugChuctNon);

            #region >> 논콘텍 1/2차 편차값 확인 !!
            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - 편차값 확인 ! ", "");
            if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                if (Math.Abs(CDbl.Is[CDbl.NonContactFirstPos[nContact]] - CDbl.Is[CDbl.NonContactSecondPos[nContact]]) > CMC.Is[CMC.SpindleRepeat12Retry[nContact]]) {
                    iRetryCount++;
                    if (iRetryCount == 1) {
                        if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.All) {
                            if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                                CE.On(CE.eSp1_NCSCoverOpenFail);
                                goto NonContactFail;
                            }
                            if (!CDI.Is[CDI.SPINDLE1_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_WHEEL_COVER_CLOSE]) {
                                CE.On(CE.eSp1_WheelCoverOpenFail);
                                goto NonContactFail;
                            }
                        } //spindle1 ncs wheel cover 상태 확인 
                        if (nContact == (int)(int)eContact.Sp2 || nContact == (int)eContact.All) {
                            if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]) {
                                CE.On(CE.eSp2_NCSCoverOpenFail);
                                goto NonContactFail;
                            }
                            if (!CDI.Is[CDI.SPINDLE2_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_WHEEL_COVER_CLOSE]) {
                                CE.On(CE.eSp2_WheelCoverOpenFail);
                                goto NonContactFail;
                            }
                        } //spindle2 ncs wheel cover 상태 확인
                        LAB_.DirectStartMove(iMT[0], dSPWaitPos[0], 10, comment, true);
                        UTIL_.DELAY(30);
                        while (CM.STS[iMT[0]].bBusy) UTIL_.DELAY(100);
                        //dAveContact[0] = 0;
                        iREPEAT_CNT = 1;
                        goto REPEAT_RUN;
                    }
                    if (!MoveSpindleZ(tn, (eSpindle)nContact, CM.pRdy, comment + "Move" + ((eSpindle)nContact).ToString() + "ZReadyPos")) return false;
                    NonContectCover((eSpindle)nContact, stBIT.Close);
                    CE.On(CE.emsSpindleZNonContact12Over[nContact]); //1.2회 결과값 편차 발생
                    goto NonContactFail;
                } // 논-콘텍 첫번째값하고 두번째 값 편차 확인 하여 반복 편차 값 보다 크면 1회 반복 후에도 편차값 보다 크면 에러 
                if (!MoveSpindleZ(tn, (eSpindle)nContact, CM.pRdy, comment + "Move" + ((eSpindle)nContact).ToString() + "ZReadyPos")) return false;
            } // 스핀들1개만 논콘텍함.
            else {
                if ((Math.Abs(CDbl.Is[CDbl.Sp1NonSensing1] - CDbl.Is[CDbl.Sp1NonSensing2]) > CMC.Is[CMC.SP1Repeat12Retry]) || (Math.Abs(CDbl.Is[CDbl.Sp2NonSensing1] - CDbl.Is[CDbl.Sp2NonSensing2]) > CMC.Is[CMC.SP2Repeat12Retry])) {
                    iRetryCount++;
                    if (iRetryCount == 1) {
                        LogWR_.DebugPrint("(콘텍 결과 1/2 편차 에러로 1회 다시 실행)논-콘텍 반복 시작 위치/" + (Environment.TickCount - GetTickCount).ToString(), DebugChuctNon);
                        for (int i = 0; i < iMT.Length; i++) {
                            if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.All) {
                                if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                                    CE.On(CE.eSp1_NCSCoverOpenFail);
                                    goto NonContactFail;
                                }
                                if (!CDI.Is[CDI.SPINDLE1_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE1_WHEEL_COVER_CLOSE]) {
                                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                                    CE.On(CE.eSp1_WheelCoverOpenFail);
                                    goto NonContactFail;
                                }
                            } //spindle1 ncs wheel cover 상태 확인 
                            if (nContact == (int)(int)eContact.Sp2 || nContact == (int)eContact.All) {
                                if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]) {
                                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                                    CE.On(CE.eSp2_NCSCoverOpenFail);
                                    goto NonContactFail;
                                }
                                if (!CDI.Is[CDI.SPINDLE2_WHEEL_COVER_OPEN] || CDI.Is[CDI.SPINDLE2_WHEEL_COVER_CLOSE]) {
                                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                                    CE.On(CE.eSp2_WheelCoverOpenFail);
                                    goto NonContactFail;
                                }
                            } //spindle2 ncs wheel cover 상태 확인
                        }
                        LAB_.StartMove(iMT, dSPWaitPos, dSearchUpSpd, true, 77); //논콘텍 재 시작시 센서빛을 벗어나는 위치 이송 
                        if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                            while (CM.STS[iMT[0]].bBusy) UTIL_.DELAY(100);
                        } //스핀들 하나만 논콘텍 진행
                        else {
                            while (CM.STS[iMT[0]].bBusy || CM.STS[iMT[1]].bBusy) UTIL_.DELAY(100);
                            for (int n = 0; n < iMT.Length; n++) {
                                CBit.Is[CBit.NonSensing[n]] = false;
                            }
                        } //스핀들 두개 논콘텍 진행
                        goto REPEAT_RUN;
                    } // 논-콘텍 첫번째값하고 두번째 값 편차 확인 하여 반복 편차 값 보다 크면 1회 반복 후에도 편차값 보다 크면 에러
                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                    NonContectCover(stBIT.Close);
                    CE.On(CE.emsSP2Z_NonContact12Over); //1.2회 결과값 편차 발생 
                    goto NonContactFail;
                }
                if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
            } //스핀들 2개 논콘텍 진행
            #endregion << 논콘텍 1/2차 편차값 확인 !!

            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - 결과값 등록 ! ", "");
            if (nContact == (int)eContact.Sp1 || nContact == (int)eContact.Sp2) {
                LogWR_.SaveChangeData("(MC_" + CMC.NonContackResult[nContact].ToString() + ")" + "/Wait:" + dSPWaitPos[0].ToString() + "/1:" + CDbl.Is[CDbl.NonContactFirstPos[nContact]].ToString() + "/2:" + CDbl.Is[CDbl.NonContactSecondPos[nContact]].ToString(), "", "", false);
                dAveContact[0] = double.Parse(string.Format("{0:0.000}", (CDbl.Is[CDbl.NonContactFirstPos[nContact]] + CDbl.Is[CDbl.NonContactSecondPos[nContact]]) / 2));
                double Offset = dAveContact[0] - CMC.Is[CMC.NonContackResult[nContact]];
                if (SpState[0] == (int)eBladeState.Use && (Offset > CMC.Is[CMC.SpRepeatMaxOverPitch[nContact]] || Offset < CMC.Is[CMC.SpRepeat1Retry[nContact]])) { // 논콘텍 결과 최대편차 에러 
                    ResultRepeat++;
                    if (ResultRepeat == 1) goto ReStart;
                    if (!MoveSpindleZ(tn, (eSpindle)nContact, CM.pRdy, comment + "Move" + ((eSpindle)nContact).ToString() + " ZReadyPos")) return false;
                    NonContectCover((eSpindle)nContact, stBIT.Close);
                    if (Offset > CMC.Is[CMC.SpRepeatMaxOverPitch[nContact]])    CE.On(CE.emsSpZNonContactResultOverF[nContact]);
                    else                                                        CE.On(CE.emsSpZNonContactResultOverR[nContact]);
                    LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - 결과값 등록 오버 실패! ", "");
                    goto NonContactFail;
                } // 스핀들 콘텍 앞전 값과 현재 값 최소 편차 값보다 작거나 최대 편차 값보다 크면 1회 더 반복 후 에도 동일 하면 에러 발생 

                LogWR_.SaveLogDetailContactPos(eDetail.BladeNonContact, eSpindle.Sp1, CMC.Is[CMC.NonContackResult[nContact]].ToString(), Math.Round(dAveContact[0], 3).ToString());//DetailLog 추가
                FileWR_.WriteMCPara(CMC.NonContackResult[nContact], dAveContact[0]);
                LogWR_.SaveMeasireDataLog("(MCPARA_" + CMC.NonContackResult[nContact].ToString() + ")" + CMC.Name[CMC.NonContackResult[nContact]] + " : " + dAveContact[0].ToString("0.000"), "MC PARA");
                if (bFistContack) { //블레이드 기준 값 지정.
                    FileWR_.WriteMCPara(CMC.StanderdSpindleNon[nContact], CMC.Is[CMC.NonContackResult[nContact]] + ((CDbl.Is[CDbl.BladeOD[nContact]] - CDbl.Is[CDbl.FlangeOD]) / 2));
                    LogWR_.SaveMeasireDataLog("(MCPARA_" + CMC.StanderdSpindleNon[nContact].ToString() + ")" + CMC.Name[CMC.StanderdSpindleNon[nContact]] + " : " + CMC.Is[CMC.StanderdSpindleNon[nContact]].ToString("0.000"), "MC PARA");
                }
                SetSpindleContactUse(nContact, bNew);
                tStamp.Stop();
                LogClass(tn, "NON-CONTACT " + ((eContact)nContact).ToString() + "[TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");

                double dContactTact = double.Parse(tStamp.Elapsed.TotalSeconds.ToString());
                // 블레이드 사용량 체크 OD 50기준에값에서 현재 콘텍값에서 OD 50 차이값   
                if (nContact == (int)eContact.Sp1) {
                    BLADE_.OldUseExposure[(int)eSpindle.Sp1] = BLADE_.UseExposure[(int)eSpindle.Sp1];
                    BLADE_.UseExposure[(int)eSpindle.Sp1] = Math.Round((CDbl.Is[CDbl.Sp1Contact] + ((CDbl.Is[CDbl.Sp1BladeOD] - CDbl.Is[CDbl.FlangeOD]) / 2)) - CMC.Is[CMC.StanderdSP1NonResult], 4);
                    LogWR_.SaveMeasireDataLog("SPINDLE1 BLADE EXPOSURE : " + BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000"), "SPINDLE1");
                    LogWR_.SaveDetailLogContactTime(eDetail.BladeNonContact, eSpindle.Sp1, Math.Round(dContactTact, 1).ToString());
                    LogWR_.SaveLogDetailContact(eDetail.BladeNonContact, eSpindle.Sp1, Math.Round(BLADE_.OldUseExposure[(int)eSpindle.Sp1], 3).ToString(), Math.Round(BLADE_.UseExposure[(int)eSpindle.Sp1], 3).ToString());//DetailLog 추가
                    CDbl.Is[CDbl.ExposureConsumptionSp1] = Math.Round(BLADE_.OldUseExposure[(int)eSpindle.Sp1] - BLADE_.UseExposure[(int)eSpindle.Sp1], 3);
                }
                else {
                    BLADE_.OldUseExposure[(int)eSpindle.Sp2] = BLADE_.UseExposure[(int)eSpindle.Sp2];
                    BLADE_.UseExposure[(int)eSpindle.Sp2] = Math.Round((CDbl.Is[CDbl.Sp2Contact] + ((CDbl.Is[CDbl.Sp1BladeOD] - CDbl.Is[CDbl.FlangeOD]) / 2)) - CMC.Is[CMC.StanderdSP2NonResult], 4);
                    LogWR_.SaveMeasireDataLog("SPINDLE2 BLADE EXPOSURE : " + BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000"), "SPINDLE2");
                    LogWR_.SaveDetailLogContactTime(eDetail.BladeNonContact, eSpindle.Sp2, Math.Round(dContactTact, 1).ToString());
                    LogWR_.SaveLogDetailContact(eDetail.BladeNonContact, eSpindle.Sp2, Math.Round(BLADE_.OldUseExposure[(int)eSpindle.Sp2], 3).ToString(), Math.Round(BLADE_.UseExposure[(int)eSpindle.Sp2], 3).ToString());//DetailLog 추가
                    CDbl.Is[CDbl.ExposureConsumptionSp2] = Math.Round(BLADE_.OldUseExposure[(int)eSpindle.Sp2] - BLADE_.UseExposure[(int)eSpindle.Sp2], 3);
                }
                BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
                if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) {
                    if (nContact == (int)eContact.Sp1) LogWR_.NonContact_Sp1(CMC.Is[CMC.NonContackResult[nContact]]);
                    if (nContact == (int)eContact.Sp2) LogWR_.NonContact_Sp2(CMC.Is[CMC.NonContackResult[nContact]]);
                }
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " NonConatct = " + CMC.Is[CMC.NonContackResult[nContact]].ToString(), "");
                if (eMCStatus == eMachineStatus.AUTO) Iverter.mRefPRM[nContact] = CMD.Is[CMD.SpindleRPM[nContact]];
                if (!CloseNCSCover(tn, (eSpindle)nContact, comment + "NCSCoverClose")) return false;
                if (!CloseWheelCover(tn, (eSpindle)nContact, comment + "WheelCoverClose")) return false;

                LogWR_.NcsMeasureValue((eSpindle)nContact, CDbl.Is[CDbl.NonContactFirstPos[nContact]], CDbl.Is[CDbl.NonContactSecondPos[nContact]], CMC.Is[CMC.NonContackResult[nContact]]);
            }
            else {
                double[] Offset = new double[2];
                for (int n = 0; n < iMT.Length; n++) {
                    LogWR_.SaveChangeData("(MC_" + CMC.NonContackResult[n].ToString() + ")" + "/Wait:" + dSPWaitPos[n].ToString() + "/1:" + CDbl.Is[CDbl.NonContactFirstPos[n]].ToString() + "/2:" + CDbl.Is[CDbl.NonContactSecondPos[n]].ToString(), "", "", false);
                    dAveContact[n] = double.Parse(string.Format("{0:0.000}", (CDbl.Is[CDbl.NonContactFirstPos[n]] + CDbl.Is[CDbl.NonContactSecondPos[n]]) / 2)); // 논콘텍 결과 편차 에러
                    Offset[n] = dAveContact[n] - CMC.Is[CMC.NonContackResult[n]];
                }
                if (BLADE_.NonStatus[(int)eSpindle.Sp1] == (int)eBladeState.Use && (Offset[0] > CMC.Is[CMC.SP1RepeatMaxOverPitch] || Offset[0] < CMC.Is[CMC.SP1Repeat1Retry])) {
                    ResultRepeat++;
                    if (ResultRepeat == 1) {
                        CBit.Is[CBit.NonSensing[0]] = false;
                        CBit.Is[CBit.NonSensing[1]] = false;
                        goto ReStart;
                    }
                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                    NonContectCover(stBIT.Close);
                    if (Offset[0] > CMC.Is[CMC.SP1RepeatMaxOverPitch])  CE.On(CE.emsSP1Z_NonContactResultOverF);
                    else                                                CE.On(CE.emsSP1Z_NonContactResultOverR);
                    LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - 스핀들1 결과값 등록 오버 실패! ", "");
                    goto NonContactFail;
                } //스핀들1 콘텍 앞전 값과 현재 값 최소 편차 값보다 작거나 최대 편차 값보다 크면 1회 더 반복 후 에도 동일 하면 에러 발생 
                if (BLADE_.NonStatus[(int)eSpindle.Sp2] == (int)eBladeState.Use && (Offset[1] > CMC.Is[CMC.SP2RepeatMaxOverPitch] || Offset[1] < CMC.Is[CMC.SP2Repeat1Retry])) {
                    ResultRepeat++;
                    if (ResultRepeat == 1) {
                        CBit.Is[CBit.NonSensing[0]] = false;
                        CBit.Is[CBit.NonSensing[1]] = false;
                        goto ReStart;
                    }
                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return false;
                    NonContectCover(stBIT.Close);
                    if (Offset[1] > CMC.Is[CMC.SP2RepeatMaxOverPitch])  CE.On(CE.emsSP2Z_NonContactResultOverF);
                    else                                                CE.On(CE.emsSP2Z_NonContactResultOverR);
                    LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact - 스핀들2 결과값 등록 오버 실패! ", "");
                    goto NonContactFail;
                } //스핀들2 콘텍 앞전 값과 현재 값 최소 편차 값보다 작거나 최대 편차 값보다 크면 1회 더 반복 후 에도 동일 하면 에러 발생 

                for (int n = 0; n < iMT.Length; n++) {
                    LogWR_.SaveLogDetailContactPos(eDetail.BladeNonContact, (eSpindle)n, CMC.Is[CMC.NonContackResult[n]].ToString(), Math.Round(dAveContact[n], 3).ToString());//DetailLog 추가
                    FileWR_.WriteMCPara(CMC.NonContackResult[n], dAveContact[n]);
                    LogWR_.SaveMeasireDataLog("(MC_" + CMC.NonContackResult[n].ToString() + ")" + CMC.Name[CMC.NonContackResult[n]] + " : " + dAveContact[n].ToString("0.000"), "MC PARA");
                }
                if (bFistContack) { //블레이드 기준 값 지정.
                    FileWR_.WriteMCPara(CMC.StanderdSP1NonResult, CMC.Is[CMC.SP1NonContactResult] + ((CDbl.Is[CDbl.Sp1BladeOD] - CDbl.Is[CDbl.FlangeOD]) / 2));
                    FileWR_.WriteMCPara(CMC.StanderdSP2NonResult, CMC.Is[CMC.SP2NonContactResult] + ((CDbl.Is[CDbl.Sp2BladeOD] - CDbl.Is[CDbl.FlangeOD]) / 2));
                    LogWR_.SaveMeasireDataLog("(MC_" + CMC.StanderdSP1NonResult.ToString() + ")" + CMC.Name[CMC.StanderdSP1NonResult] + " : " + CMC.Is[CMC.StanderdSP1NonResult].ToString("0.000"), "MC PARA");
                    LogWR_.SaveMeasireDataLog("(MC_" + CMC.StanderdSP2NonResult.ToString() + ")" + CMC.Name[CMC.StanderdSP2NonResult] + " : " + CMC.Is[CMC.StanderdSP2NonResult].ToString("0.000"), "MC PARA");
                }
                SetSpindleContactUse(nContact, bNew);
                tStamp.Stop();
                LogClass(tn, "NON-CONTACT " + ((eContact)nContact).ToString() + "[TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");

                double dContactTact = double.Parse(tStamp.Elapsed.TotalSeconds.ToString());
                // 블레이드 사용량 체크 OD 50기준에값에서 현재 콘텍값에서 OD 50 차이값   
                BLADE_.OldUseExposure[(int)eSpindle.Sp1] = BLADE_.UseExposure[(int)eSpindle.Sp1];
                BLADE_.OldUseExposure[(int)eSpindle.Sp2] = BLADE_.UseExposure[(int)eSpindle.Sp2];
                BLADE_.UseExposure[(int)eSpindle.Sp1] = Math.Round((CDbl.Is[CDbl.Sp1Contact] + ((CDbl.Is[CDbl.Sp1BladeOD] - CDbl.Is[CDbl.FlangeOD]) / 2)) - CMC.Is[CMC.StanderdSP1NonResult], 4);
                BLADE_.UseExposure[(int)eSpindle.Sp2] = Math.Round((CDbl.Is[CDbl.Sp2Contact] + ((CDbl.Is[CDbl.Sp2BladeOD] - CDbl.Is[CDbl.FlangeOD]) / 2)) - CMC.Is[CMC.StanderdSP2NonResult], 4);
                LogWR_.SaveMeasireDataLog("SPINDLE1 BLADE EXPOSURE : " + BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000"), "SPINDLE1");
                LogWR_.SaveMeasireDataLog("SPINDLE2 BLADE EXPOSURE : " + BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000"), "SPINDLE2");
                LogWR_.SaveDetailLogContactTime(eDetail.BladeNonContact, eSpindle.Sp1, Math.Round(dContactTact, 1).ToString()); ;
                LogWR_.SaveDetailLogContactTime(eDetail.BladeNonContact, eSpindle.Sp2, Math.Round(dContactTact, 1).ToString());
                LogWR_.SaveLogDetailContact(eDetail.BladeNonContact, eSpindle.Sp1, Math.Round(BLADE_.OldUseExposure[(int)eSpindle.Sp1], 3).ToString(), Math.Round(BLADE_.UseExposure[(int)eSpindle.Sp1], 3).ToString());//DetailLog 추가
                LogWR_.SaveLogDetailContact(eDetail.BladeNonContact, eSpindle.Sp2, Math.Round(BLADE_.OldUseExposure[(int)eSpindle.Sp2], 3).ToString(), Math.Round(BLADE_.UseExposure[(int)eSpindle.Sp2], 3).ToString());//DetailLog 추가
                CDbl.Is[CDbl.ExposureConsumptionSp1] = Math.Round(BLADE_.UseExposure[(int)eSpindle.Sp1] - BLADE_.OldUseExposure[(int)eSpindle.Sp1], 3);
                CDbl.Is[CDbl.ExposureConsumptionSp2] = Math.Round(BLADE_.UseExposure[(int)eSpindle.Sp2] - BLADE_.OldUseExposure[(int)eSpindle.Sp2], 3);
                BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
                if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) {
                    LogWR_.NonContact_Sp1(CMC.Is[CMC.NonContackResult[(int)eContact.Sp1]]);
                    LogWR_.NonContact_Sp2(CMC.Is[CMC.NonContackResult[(int)eContact.Sp2]]);
                }
                LogWR_.SaveContactLog(((eContact)nContact).ToString() + " NonConatct = " + CMC.Is[CMC.NonContackResult[(int)eContact.Sp1]].ToString() + "/" + CMC.Is[CMC.NonContackResult[(int)eContact.Sp2]].ToString(), "");
                if (eMCStatus == eMachineStatus.AUTO) {
                    Iverter.mRefPRM[(int)eINVERTER.SP1] = CMD.Is[CMD.RpmZ1];
                    Iverter.mRefPRM[(int)eINVERTER.SP2] = CMD.Is[CMD.RpmZ2];
                }
                if (!CloseSpindleNCSCover(tn, comment + "NCSCoverClose")) return false;
                if (!CloesSpindleWheelCover(tn, comment + "WheelCoverClose")) return false;

                LogWR_.NcsMeasureValue(eSpindle.Sp1, CDbl.Is[CDbl.Sp1NonSensing1], CDbl.Is[CDbl.Sp1NonSensing2], CMC.Is[CMC.SP1NonContactResult]);
                LogWR_.NcsMeasureValue(eSpindle.Sp2, CDbl.Is[CDbl.Sp2NonSensing1], CDbl.Is[CDbl.Sp2NonSensing2], CMC.Is[CMC.SP2NonContactResult]);
            }
            LogWR_.NonContact_Index(index);
            #endregion "논-콘텍 동작 (ANALOG)"    
            ResetNonContectBit();
            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact Seccuse !!", "");
            LogClass(tn, "NON-CONTACT " + ((eContact)nContact).ToString(), "END");
            return true;
        NonContactFail:
            LogWR_.SaveContactLog(((eContact)nContact).ToString() + " Contact Fail !!", "");
            ResetNonContectBit();
            LogClass(tn, "NON-CONTACT " + ((eContact)nContact).ToString(), "FAIL");
            UTIL_.DELAY(700);
            return false;
        }

        public static void ResetChuckContactBit() {
            CBit.Is[CBit.Sp1ChuckContactRun] = false;
            CBit.Is[CBit.Sp2ChuckContactRun] = false;
            CBit.Is[CBit.RunContact] = false;
        }
        public static bool SuccessSpindleContect(int tn, int nMode) {
            if (nMode == (int)eContact.Sp1 || nMode == (int)eContact.All) {
                BLADE_.UseCnt[(int)eSpindle.Sp1] = 0;
                BLADE_.UseLength[(int)eSpindle.Sp1] = 0;
                CDbl.Is[CDbl.Sp1RunAutoDnPitch] = 0;
                if (nMode == (int)eContact.Sp1) {
                    if (!CloseWheelCover(tn, eSpindle.Sp1, "Sp1WheelCoverClose")) return false;
                }
                else {
                    if (!CloesSpindleWheelCover(tn, "Sp1Sp2WheelCoverClose")) return false;
                }
            }
            if (nMode == (int)eContact.Sp2 || nMode == (int)eContact.All) {
                BLADE_.UseCnt[(int)eSpindle.Sp2] = 0;
                BLADE_.UseLength[(int)eSpindle.Sp2] = 0;
                CDbl.Is[CDbl.Sp2RunAutoDnPitch] = 0;
                if (nMode == (int)eContact.Sp1) {
                    if (!CloseWheelCover(tn, eSpindle.Sp1, "Sp1WheelCoverClose")) return false;
                }
                else {
                    if (!CloesSpindleWheelCover(tn, "Sp1Sp2WheelCoverClose")) return false;
                }
            }
            return true;
        }
        static public bool CheckChuckContact(int iStage, int ContactSpindle) {
            double[] dSetRPM = new double[2];
            //CONTACT COUNT CHECK
            if (CInt.Is[CInt.ChuckContackCnt[iStage]] >= (CInt.Is[CInt.TotalChuckContactCnt] * 2)) {
                CE.On(CE.emsStageChuckContackFullcount[iStage]);
                return false;
            }

            //SPINDLE RPM CHECK
            if (ContactSpindle == (int)eContact.All) {
                if (!Iverter.AllChkSpindleDicingRPM((int)CMC.Is[CMC.StandardRPM], (int)CMC.Is[CMC.StandardRPM], ref dSetRPM[0], ref dSetRPM[1])) return false; //스핀들 회전 상태 확인
                CDO.Is[CDO.SpindleSetupBlow[0]] = true;
                CDO.Is[CDO.SpindleSetupBlow[1]] = true;
            }
            else {
                if (!Iverter.ChkSpindleDicingRPM(ContactSpindle, (int)CMC.Is[CMC.StandardRPM], ref dSetRPM[0])) return false; //스핀들 회전 상태 확인
                CDO.Is[CDO.SpindleSetupBlow[ContactSpindle]] = true;
            }
            if (!ChekDisconnection(iStage)) return false;
            CInt.Is[CInt.ChuckContackCnt[iStage]] += 1; //실제 콘텍 후에 count 변경 안하고 미리 --??.. WHY??
            return true;
        }
        public static bool ChekDisconnection(int iStage) {
            //테이블 단선 확인!
            CDO.Is[CDO.TableChuckContact[iStage]] = false;
            CDO.Is[CDO.StageChckContactGround[iStage]] = false;
            UTIL_.DELAY(500);
            if (!CDI.Is[CDI.StageChuckContck[iStage]] && !bBD) {
                CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                CE.On(CE.emsStageBreackDown[iStage]);
                return false;
            }
            CDO.Is[CDO.TableChuckContact[iStage]] = false;
            CDO.Is[CDO.StageChckContactGround[iStage]] = true;
            UTIL_.DELAY(500);
            if (CDI.Is[CDI.StageChuckContck[iStage]] && !bBD) {
                CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                CE.On(CE.emsStageBreackDown[iStage]);
                return false;
            }
            CDO.Is[CDO.TableChuckContact[iStage]] = true;
            CDO.Is[CDO.StageChckContactGround[iStage]] = true;
            UTIL_.DELAY(500);
            if (!CDI.Is[CDI.StageChuckContck[iStage]] && !bBD) {
                CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                CDO.Is[CDO.TableChuckContact[iStage]] = false;
                CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                CE.On(CE.emsStageBreackDown[iStage]);
                return false;
            }
            CDO.Is[CDO.TableChuckContact[iStage]] = false;
            UTIL_.DELAY(300);
            if (CDI.Is[CDI.StageChuckContck[iStage]] && !bBD) {
                CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                CE.On(CE.emsStageBreackDown[iStage]);
                return false;
            }
            return true;
        } // 테이블 단선!

        static public bool GetChuckContact(int tn, string comment, int iStage, int nContect, bool bFistContack, bool bNew) {
            long TackStart;
            int[] iMT;
            int iRepeatCnt = 0;
            int[] iParaNum;
            int[] iStBladePara;
            double[] dEndDownPosition;
            double[] dContactPos;
            int[] iSelectSp;
            LogClass(tn, "CHUCK-CONTACT " + ((eContact)nContect).ToString(), "START");
            if (nContect == (int)eContact.Sp1 || nContect == (int)eContact.Sp2) {
                iMT = new int[1];
                iParaNum = new int[1];
                iStBladePara = new int[1];
                dEndDownPosition = new double[1];
                dContactPos = new double[1];
                iSelectSp = new int[1];

                iMT[0] = CM.SpindleZ[nContect];
                iSelectSp[0] = nContect;
                if (iStage == (int)eTable.Stage1) {
                    iParaNum[0] = CMC.St1ChuckContactResult[nContect]; // 척-콘텍 결과 값
                    iStBladePara[0] = CMC.SpindleSt1Chuck[nContect]; // +pmST1_OffsetChuck[iSpindle];
                    dEndDownPosition[0] = CMC.Is[CMC.SpingleSt1ContactDownPos[nContect]];
                }//작업테이블1
                else {
                    iParaNum[0] = CMC.St2ChuckContactResult[nContect];
                    iStBladePara[0] = CMC.SpindleSt2Chuck[nContect];// +pmST2_OffsetChuck[iSpindle];
                    dEndDownPosition[0] = CMC.Is[CMC.SpinldeSt2ContactDownPos[nContect]];
                }//작업테이블2
                if (nContect == (int)eContact.Sp1) CDbl.Is[CDbl.Sp1ContactEnd] = dEndDownPosition[0];
                if (nContect == (int)eContact.Sp2) CDbl.Is[CDbl.Sp2ContactEnd] = dEndDownPosition[0];
                dContactPos[0] = 0;
                CDO.Is[CDO.SpindleCarbonCheck[nContect]] = true;
                UTIL_.DELAY(300);
                if (!CDI.Is[CDI.SpindleCarbonBrushCheck[nContect]] && !bBD) {
                    CDO.Is[CDO.SpindleCarbonCheck[nContect]] = false;
                    CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                    CE.On(CE.emsSpCarbonBrushAlarm[nContect]);
                    goto ChuckContactFail;
                } //ERROR!!
                CDO.Is[CDO.SpindleCarbonCheck[nContect]] = false;

                if (bFistContack || bNew) {
                    if (nContect == (int)eSpindle.Sp1) BLADE_.SP1ChuckStatus[iStage] = (int)eBladeState.New; //척-논콘텍 일때는 블레이드 상태가 new입니다
                    if (nContect == (int)eSpindle.Sp2) BLADE_.SP2ChuckStatus[iStage] = (int)eBladeState.New; //척-논콘텍 일때는 블레이드 상태가 new입니다
                    BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
                }
                if (bMF) {
                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) goto ChuckContactFail;
                }
                else {
                    if (!MoveSpindleZ(tn, (eSpindle)nContect, CM.pRdy, comment + "Move" + ((eSpindle)nContect).ToString() + " ZReadyPos")) goto ChuckContactFail;
                }
            } //싱글 
            else {
                iMT = new int[2];
                iParaNum = new int[2];
                iStBladePara = new int[2];
                dEndDownPosition = new double[2];
                dContactPos = new double[2];
                iSelectSp = new int[2];
                for (int i = 0; i < 2; i++) {
                    iMT[i] = CM.SpindleZ[i];
                    iSelectSp[i] = (int)eSpindle.Sp1 + 1;
                    if (iStage == (int)eTable.Stage1) {
                        iParaNum[i] = CMC.St1ChuckContactResult[i];
                        iStBladePara[i] = CMC.SpindleSt1Chuck[i];// +pmST1_OffsetChuck[i];
                        dEndDownPosition[i] = CMC.Is[CMC.SpingleSt1ContactDownPos[i]];
                    } //작업 테이블 1번
                    else {
                        iParaNum[i] = CMC.St2ChuckContactResult[i];
                        iStBladePara[i] = CMC.SpindleSt2Chuck[i];// +pmST2_OffsetChuck[i];
                        dEndDownPosition[i] = CMC.Is[CMC.SpinldeSt2ContactDownPos[i]];
                    } //작업 테이블 2번
                    CDbl.Is[CDbl.Sp1ContactEnd] = dEndDownPosition[0];
                    CDbl.Is[CDbl.Sp2ContactEnd] = dEndDownPosition[1];
                    dContactPos[i] = 0;
                    CDO.Is[CDO.SpindleCarbonCheck[i]] = true;
                }
                UTIL_.DELAY(300);
                if (!CDI.Is[CDI.SpindleCarbonBrushCheck[0]] || !CDI.Is[CDI.SpindleCarbonBrushCheck[1]]) {
                    for (int i = 0; i < 2; i++) CDO.Is[CDO.SpindleCarbonCheck[i]] = false;
                    CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                    CE.On(CE.emsSpindleCarbonBrushAlarm);
                    goto ChuckContactFail;
                } //ERROR!!
                for (int i = 0; i < 2; i++) CDO.Is[CDO.SpindleCarbonCheck[i]] = false;

                if (bFistContack || bNew) { //척-논콘텍 일때는 블레이드 상태가 new입니다  
                    BLADE_.SP1ChuckStatus[iStage] = (int)eBladeState.New;
                    BLADE_.SP2ChuckStatus[iStage] = (int)eBladeState.New;
                    BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
                }
                if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) goto ChuckContactFail;
            } //두얼
            if (!CheckChuckContact(iStage, nContect)) goto ChuckContactFail; //STAGE CHUCK CONTACT 진행 여부 확인.

            Stopwatch tStamp = Stopwatch.StartNew();
            TackStart = Environment.TickCount; //척콘텍 택-타임 시작
            if (nContect == (int)eContact.Sp1 || nContect == (int)eContact.All) CBit.Is[CBit.Sp1ChuckContactRun] = true;
            if (nContect == (int)eContact.Sp2 || nContect == (int)eContact.All) CBit.Is[CBit.Sp2ChuckContactRun] = true;
            //REPEAT_RUN:
            if (nContect == (int)eContact.Sp1 || nContect == (int)eContact.Sp2) {
                if (nContect == (int)eContact.Sp1 && bMF) {
                    if (!MoveSpindleY(tn, eSpindle.Sp2, CM.pRdy, comment + "MoveSp2YReadyPos")) goto ChuckContactFail;
                }
                else if (nContect == (int)eContact.Sp2 && bMF) {
                    if (!MoveSpindleY(tn, eSpindle.Sp1, CM.pRdy, comment + "MoveSp1YReadyPos")) goto ChuckContactFail;
                }
                if (CMC.Is[CMC.UseChuckContactWheelCoverOpen] == (int)eUSE.Use) {
                    if (!OpenWheelCover(tn, (eSpindle)nContect, comment + ((eContact)nContect).ToString() + "WheelCoverOpen")) goto ChuckContactFail;
                }
                if (!MoveStageChuckContact(tn, comment + "Move" + ((eSpindle)nContect).ToString() + ((eTable)iStage).ToString() + " XYT_ChuckContactStartPos", iStage, nContect, CInt.Is[CInt.ChuckContackCnt[iStage]])) goto ChuckContactFail;
                if (!MoveSpindleZChuckContactStart(tn, comment + ((eSpindle)nContect).ToString() + "ZContactStartPos", iStage, nContect, CInt.Is[CInt.ChuckContackCnt[iStage]])) {
                    if (!MoveSpindleZ(tn, (eSpindle)nContect, CM.pRdy, comment + ((eSpindle)nContect).ToString() + "ZReadyPos(ContactFail)")) return false;
                    goto ChuckContactFail;
                }
            }
            else {
                if (CMC.Is[CMC.UseChuckContactWheelCoverOpen] == (int)eUSE.Use) {
                    if (!OpenSpindleWheelCover(tn, comment + "Sp1Sp2WheelCoverOpen")) goto ChuckContactFail;
                }
                if (!MoveChuckContact(tn, comment + "MoveSp1Sp2" + ((eTable)iStage).ToString() + "StartPos", iStage, CInt.Is[CInt.ChuckContackCnt[iStage]])) goto ChuckContactFail;
                if (!MoveSpindleZChuckContactStart(tn, comment + "MoveAllSpZ_ContactStartPos", iStage, CInt.Is[CInt.ChuckContackCnt[iStage]])) {
                    if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos(ContactFail)")) goto ChuckContactFail;
                    goto ChuckContactFail;
                }
            }
            for (int i = 0; i < iMT.Length; i++) {
                UTIL_.DELAY(7);
                uint uEwd = LAB_.StartMove(iMT[i], dEndDownPosition[i], CMC.Is[CMC.ChuckContactSpeed]);
                if (0 != uEwd) {
                    if (!bBD) {
                        LogWR_.SaveMotionErrorLog(iMT[i], "[GetChuckContact] -> " + comment + " ==>> dwEnd = " + uEwd.ToString());
                        CE.OnErrMotion(iMT[i], CE.eMotMOVE);
                        goto ChuckContactFail;
                    }
                }
                while (true) {
                    UTIL_.DELAY(1);
                    if (CBit.Is[CBit.PushStop]) {
                        CAXM.AxmMoveEStop(iMT[i]);
                        CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                        CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                        CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                        goto ChuckContactFail;
                    }
                    if (LAB_.GetActPos(iMT[i]) >= dEndDownPosition[i]) {
                        CAXM.AxmMoveEStop(iMT[i]);
                        CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                        CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                        CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                        ResetChuckContactBit();
                        if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) goto ChuckContactFail;
                        CE.On(CE.emsSpindleChuckContackDownFail[i]);
                        goto ChuckContactFail;
                    }
                    if (LAB_.GetInput(CDI.StageChuckContck[iStage])) {
                        CAXM.AxmMoveEStop(iMT[i]);
                        dContactPos[i] = LAB_.GetActPos(iMT[i]);
                        if (!MoveSpindleZ(tn, iMT[i], CM.DATA[iMT[i], CM.pRdy].Pos, CM.DATA[iMT[i], CM.pRdy].Spd, comment + "Move" + ((eSpindle)i).ToString() + "ReadyPos")) return false;
                        LogWR_.DebugPrint("CHUCK CONTACT OK = " + LAB_.GetActPos(iMT[i]), DebugChuctNon);
                        break;
                    }
                }
            }
            UTIL_.DELAY(7);
            iRepeatCnt += 1;
            for (int i = 0; i < iMT.Length; i++) {
                if (iRepeatCnt == 1) {
                    CDO.Is[CDO.StageChckContactGround[iStage]] = false;
                    if (iMT[i] == CM.SpindleZ1) BLADE_.SP1ChuckStatus[iStage] = (int)eBladeState.Use;
                    if (iMT[i] == CM.SpindleZ2) BLADE_.SP2ChuckStatus[iStage] = (int)eBladeState.Use;
                    BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
                }
            }
            CDO.Is[CDO.StageChckContactGround[iStage]] = false;
            CDO.Is[CDO.SpindleSetupBlow[0]] = false;
            CDO.Is[CDO.SpindleSetupBlow[1]] = false;
            if (iMT.Length > 1) {
                ResetChuckContactBit();
            }
            else {
                CBit.Is[CBit.RunSpindleChuckContact[nContect]] = false;
            }
            if (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) goto ChuckContactFail;
            CDbl.Is[CDbl.ContactCycleTime] = (Environment.TickCount - TackStart) / 1000;
            for (int i = 0; i < iMT.Length; i++) {
                LogWR_.SaveMeasireDataLog("(MC_" + iParaNum[i].ToString() + ")" + CMC.Name[iParaNum[i]] + " : " + CMC.Is[iParaNum[i]].ToString("0.000") + " -> " + dContactPos[i].ToString("0.000"), "MC PARA");
                FileWR_.WriteMCPara(iParaNum[i], dContactPos[i]);
                if (bFistContack) { //기준 OD 값
                    FileWR_.WriteMCPara(iStBladePara[i], CMC.Is[iParaNum[i]] + ((CDbl.Is[CDbl.BladeOD[i]] - CDbl.Is[CDbl.FlangeOD]) / 2));
                }
                // 블레이드 사용량 체크 OD 50기준에값에서 현재 콘텍값에서 OD 50 차이값  
                double dExposure = ((CDbl.Is[CDbl.BladeOD[i]] - CDbl.Is[CDbl.FlangeOD]) / 2) - (CMC.Is[iStBladePara[i]] - CMC.Is[iParaNum[i]]);
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Chuck) {
                    if (iMT[i] == CM.SpindleZ1) BLADE_.UseExposure[(int)eSpindle.Sp1] = Math.Round(dExposure, 3);
                    else BLADE_.UseExposure[(int)eSpindle.Sp2] = Math.Round(dExposure, 3);
                    BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
                }
            }
            if (!SuccessSpindleContect(tn, nContect)) return false;
            tStamp.Stop();
            LogClass(tn, "CHUCK-CONTACT " + ((eContact)nContect).ToString() + "[TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");
            LogClass(tn, "CHUCK-CONTACT " + ((eContact)nContect).ToString(), "END");
            return true;
        ChuckContactFail:
            LogClass(tn, "CHUCK-CONTACT " + ((eContact)nContect).ToString(), "FAIL");
            return false;
        }

        public static eRTN CheckOverCutting(int tn, string comment, int nSTAGE, int ContactSpindle) {
            int[] iMT;
            double[] dEndDownPosition;
            double[] ContactCurPos = new double[2];
            double[] OverCutChkPos = new double[2];

            if (ContactSpindle == (int)eContact.Sp1 || ContactSpindle == (int)eContact.Sp2) {
                iMT = new int[1];
                dEndDownPosition = new double[1];
                iMT[0] = CM.SpindleZ[ContactSpindle];
                eCuttingMode SetCuttingMode = (eCuttingMode)ContactSpindle; //1:spdinel1, 2:spdinel2, 3:all
                if (nSTAGE == (int)eTable.Stage1) {
                    dEndDownPosition[0] = CMC.Is[CMC.St1ChuckContactResult[ContactSpindle]] - CMC.Is[CMC.OverCutCheckOffsetZ[ContactSpindle]];
                    if (BLADE_.SP1ChuckStatus[nSTAGE] != (int)eBladeState.Use)
                    {//블레이드 상태 확인 NEW면 에러
                        CE.On(CE.emsOvercutSpStage1BladeStateNotUse[ContactSpindle]);
                        return eRTN.BladeStateFail;
                    }
                }//작업테이블1
                else {
                    dEndDownPosition[0] = CMC.Is[CMC.St2ChuckContactResult[ContactSpindle]] - CMC.Is[CMC.OverCutCheckOffsetZ[ContactSpindle]];
                    if (BLADE_.SP2ChuckStatus[nSTAGE] != (int)eBladeState.Use) { // 블레이드 상태 확인 NEW면 에러
                        CE.On(CE.emsOvercutSpStage2BladeStateNotUse[ContactSpindle]);
                        return eRTN.BladeStateFail;
                    }
                }//작업테이블2

                if (ContactSpindle == (int)eSpindle.Sp1 && bMF) {
                    if (!MoveSpindleZ(tn, eSpindle.Sp2, CM.pRdy, comment + " MoveSp2ZReadyPos")) return eRTN.Fail;
                    if (!MoveSpindleY(tn, eSpindle.Sp2, CM.pRdy, comment + " MoveSp2YReadyPos")) return eRTN.Fail;
                }
                else if (ContactSpindle == (int)eSpindle.Sp2 && bMF) {
                    if (!MoveSpindleZ(tn, eSpindle.Sp1, CM.pRdy, comment + " MoveSp1ZReadyPos")) return eRTN.Fail;
                    if (!MoveSpindleY(tn, eSpindle.Sp1, CM.pRdy, comment + " MoveSp1YReadyPos")) return eRTN.Fail;
                }
                if (!MoveSpindleZ(tn, (eSpindle)ContactSpindle, CM.pRdy, comment + ((eSpindle)ContactSpindle).ToString() + "MoveZReadyPos")) return eRTN.Fail;
                if (!MoveStageChuckContact(tn, comment + "MoveStage" + (nSTAGE + 1).ToString() + "XT_Spindle" + (ContactSpindle + 1).ToString() + "YContactStartPos", nSTAGE, ContactSpindle, CInt.Is[CInt.ChuckContackCnt[nSTAGE]])) return eRTN.Fail;

                CDO.Is[CDO.SpindleCarbonCheck[ContactSpindle]] = true;
                UTIL_.DELAY(500);
                if (!CDI.Is[CDI.SpindleCarbonBrushCheck[ContactSpindle]] && !bBD) {
                    CDO.Is[CDO.SpindleCarbonCheck[ContactSpindle]] = false;
                    CDO.Is[CDO.StageChckContactGround[nSTAGE]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                    CE.On(CE.emsSpCarbonBrushAlarm[ContactSpindle]);
                    return eRTN.CarbonBrushAlarm;
                }
                CDO.Is[CDO.SpindleCarbonCheck[ContactSpindle]] = false;
                GetContactPos((eTable)nSTAGE, (int)SetCuttingMode, ref ContactCurPos[0], ref ContactCurPos[1]);
                OverCutChkPos[0] = (ContactCurPos[ContactSpindle] - CMD.Is[CMD.Depth[ContactSpindle]]) + CDbl.Is[CDbl.SpindleAutoDownPitch[ContactSpindle]];
            } //싱글 
            else {
                iMT = new int[2];
                dEndDownPosition = new double[2];
                for (int i = 0; i < 2; i++) {
                    iMT[i] = CM.SpindleZ[i];
                    if (nSTAGE == (int)eTable.Stage1) {
                        dEndDownPosition[i] = CMC.Is[CMC.St1ChuckContactResult[i]] - CMC.Is[CMC.OverCutCheckOffsetZ[i]];
                    } //작업 테이블 1번
                    else {
                        dEndDownPosition[i] = CMC.Is[CMC.St2ChuckContactResult[i]] - CMC.Is[CMC.OverCutCheckOffsetZ[i]];
                    } //작업 테이블 2번
                    CDO.Is[CDO.SpindleCarbonCheck[i]] = true;
                }
                if (BLADE_.SP1ChuckStatus[nSTAGE] != (int)eBladeState.Use || BLADE_.SP2ChuckStatus[nSTAGE] != (int)eBladeState.Use) { //블레이드 상태 확인 NEW면 에러
                    for (int i = 0; i < 2; i++) CDO.Is[CDO.SpindleCarbonCheck[i]] = false;
                    CE.On(CE.emsOvercutSp12StageBladeStateNotUse[nSTAGE]);
                    return eRTN.BladeStateFail;
                }
                UTIL_.DELAY(300);
                if (!MoveSpindleZRdy(tn, comment + " MoveAllSpZReadyPos")) return eRTN.Fail;
                if (!MoveChuckContact(tn, comment + " MoveSp1Sp2Stage" + (nSTAGE + 1).ToString() + "ContactStartPos", nSTAGE, CInt.Is[CInt.ChuckContackCnt[nSTAGE]])) return eRTN.Fail;

                if (!CDI.Is[CDI.SpindleCarbonBrushCheck[0]] || !CDI.Is[CDI.SpindleCarbonBrushCheck[1]]) {
                    for (int i = 0; i < 2; i++) CDO.Is[CDO.SpindleCarbonCheck[i]] = false;
                    CDO.Is[CDO.StageChckContactGround[nSTAGE]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                    CE.On(CE.emsSpindleCarbonBrushAlarm);
                    return eRTN.CarbonBrushAlarm;
                }
                for (int i = 0; i < 2; i++) CDO.Is[CDO.SpindleCarbonCheck[i]] = false;
                GetContactPos((eTable)nSTAGE, (int)eCuttingMode.Dual, ref ContactCurPos[0], ref ContactCurPos[1]);
                OverCutChkPos[0] = (ContactCurPos[0] - CMD.Is[CMD.DepthZ1]) + CDbl.Is[CDbl.Sp1RunAutoDnPitch];
                OverCutChkPos[1] = (ContactCurPos[1] - CMD.Is[CMD.DepthZ2]) + CDbl.Is[CDbl.Sp2RunAutoDnPitch];
            } //두얼

            if (!CheckChuckContact(nSTAGE, ContactSpindle)) return eRTN.StageContactCntOver;
            //척-콘텍 대기위치.
            if (ContactSpindle == (int)eSpindle.Sp1 || ContactSpindle == (int)eSpindle.Sp2) {
                while (!MoveSpindleZChuckContactStart(tn, comment + ((eSpindle)ContactSpindle).ToString() + "ZContactStartPos", nSTAGE, ContactSpindle, CInt.Is[CInt.ChuckContackCnt[nSTAGE]])) ;
                CBit.Is[CBit.RunSpindleChuckContact[ContactSpindle]] = true;
            }
            else {
                while (!MoveSpindleZChuckContactStart(tn, comment + "MoveAllSpZ_ContactStartPos", nSTAGE, CInt.Is[CInt.ChuckContackCnt[nSTAGE]])) ;
                CBit.Is[CBit.Sp1ChuckContactRun] = true;
                CBit.Is[CBit.Sp2ChuckContactRun] = true;
            }

            //OVERCUT CHECK 위치까지  SPINDLE Z AXIS DOWN
            double dDownSpd = CMD.Is[CMD.SlowDownZSpeed] <= 0 ? 1 : CMD.Is[CMD.SlowDownZSpeed];
            for (int i = 0; i < iMT.Length; i++) {
                uint uEwd = LAB_.StartMove(iMT[i], OverCutChkPos[i], dDownSpd, true);
                if (0 != uEwd) {
                    CAXM.AxmMoveEStop(iMT[i]);
                    if (ContactSpindle == (int)eSpindle.Sp1 || ContactSpindle == (int)eSpindle.Sp2) {
                        while (!MoveSpindleZ(tn, (eSpindle)ContactSpindle, CM.pRdy, comment + "Move" + ((eSpindle)ContactSpindle).ToString() + "ZReadyPos")) ;
                        CBit.Is[CBit.RunSpindleChuckContact[ContactSpindle]] = false;
                    }
                    else {
                        while (!MoveSpindleZRdy(tn, comment + " MoveAllSpZReadyPos")) ;
                        ResetChuckContactBit();
                    }
                    LogWR_.SaveMotionErrorLog(iMT[i], "[CheckOverCutting] -> " + comment + " ==>> dwEnd = " + uEwd.ToString());
                    CE.OnErrMotion(iMT[i], CE.eMotMOVE);
                    return eRTN.NotMove;
                }
                while (CM.STS[iMT[i]].bBusy) {
                    UTIL_.DELAY(1);
                    if (CBit.Is[CBit.PushStop]) {
                        CDO.Is[CDO.StageChckContactGround[nSTAGE]] = false;
                        CAXM.AxmMoveEStop(iMT[i]);
                        CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                        CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                        return eRTN.PushStop;
                    }
                    if (LAB_.GetInput(CDI.StageChuckContck[nSTAGE])) {
                        CAXM.AxmMoveEStop(iMT[i]);
                        if (ContactSpindle == (int)eSpindle.Sp1 || ContactSpindle == (int)eSpindle.Sp2) {
                            while (!MoveSpindleZ(tn, (eSpindle)ContactSpindle, CM.pRdy, comment + "Move" + ((eSpindle)ContactSpindle).ToString() + "ZReadyPos")) ;
                            CBit.Is[CBit.RunSpindleChuckContact[ContactSpindle]] = false;
                        }
                        else {
                            while (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) ;
                            ResetChuckContactBit();
                        }
                        CDO.Is[CDO.StageChckContactGround[nSTAGE]] = false;
                        CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                        CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                        CE.On(CE.emsStageOvercutCheck[nSTAGE]);
                        return eRTN.OverCut;
                    }
                }
                UTIL_.DELAY((int)CMC.Is[CMC.OverCutCheckDelay]);
                if (LAB_.GetInput(CDI.StageChuckContck[nSTAGE])) {
                    CAXM.AxmMoveEStop(iMT[i]);
                    if (ContactSpindle == (int)eSpindle.Sp1 || ContactSpindle == (int)eSpindle.Sp2) {
                        while (!MoveSpindleZ(tn, (eSpindle)ContactSpindle, CM.pRdy, comment + "Move" + ((eSpindle)ContactSpindle).ToString() + "ZReadyPos")) ;
                        CBit.Is[CBit.RunSpindleChuckContact[ContactSpindle]] = false;
                    }
                    else {
                        while (!MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) ;
                        ResetChuckContactBit();
                    }
                    CDO.Is[CDO.StageChckContactGround[nSTAGE]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[0]] = false;
                    CDO.Is[CDO.SpindleSetupBlow[1]] = false;
                    CE.On(CE.emsStageOvercutCheck[nSTAGE]);
                    return eRTN.OverCut;
                }
                while (!MoveSpindleZ(tn, iMT[i], CM.DATA[iMT[i], CM.pRdy].Pos, CM.DATA[iMT[i], CM.pRdy].Spd, comment + "Move" + CM.Name[iMT[i]] + "ReadyPos")) ;
            }
            ResetChuckContactBit();
            CDO.Is[CDO.StageChckContactGround[nSTAGE]] = false;
            return eRTN.Sucess;
        }
        #endregion "OPERATOR"
    }
}