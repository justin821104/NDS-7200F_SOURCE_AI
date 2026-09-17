using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System;
using System.Diagnostics;

//mfCleanerCycleTime
//4000 = 667 RPM
//5000 = 800 RPM
//8000 = 1350 RPM

namespace NDS_7200E.SEQ
{
    public class CCleaner : CBASIC
    {
        private readonly int th = T.Cleaner;
        private long lTStart;
        private Stopwatch tStamp;
        public eRTN Result = eRTN.Sucess;

        int WarningDelayCnt = 0;

        public void RUN() {
            while (true) {
                UTIL_.DELAY(10);
                if (gExit) return;
                if (eMCStatus != eMachineStatus.AUTO) continue;

                Table_Blow(false);
                CBit.Set(th, CBit.CleanStageInReq, true, "SPINNER TABLE SHEET SUPPLY REQUEST(요청)");
                while (UTIL_.WaitBit(th, CBit.CleanStageInReq, true, "SPINNER TABLE SHEET WAITING FOR SUPPLY(대기)")) ;
                CBit.Set(th, CBit.CleanStageMask, true, "SPINNER TABLE SHHET LOADED");
                CBit.Is[CBit.MonCleaning] = true;
                LOT.SendInfo(T.ULDPicker, th);
                LOT.Info[th].BarCleaningStart = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                Tact();
                if (0 != RunSpinner("SheetCleanning")) {
                    CBit.Set(th, CBit.CleanStageExhust, true, "SPINNER TABLE SHEET CLEAN FAIL ! (NEXT SHEET LOADING)");
                    while (UTIL_.WaitBit(th, CBit.CleanStageExhust, true, "SPINNER TABLE SHEET CLEANED UNLOADING READY STATE")) ; // 25.0116 HK.PARK
                    goto SheetCleanFail;
                } // spinner 공정
                LOT.Info[th].BarCleaningEnd = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                TimeSpan CleanerTact = DateTime.Parse(LOT.Info[th].BarCleaningEnd) - DateTime.Parse(LOT.Info[th].BarCleaningStart);
                LOT.Info[th].BarCleaningTact = CleanerTact.ToString(@"hh\:mm\:ss\.fff");
                CBit.Set(th, CBit.CleanStageExhust, true, "SPINNER TABLE SHEET CLEAN FINISH ! (쉬트 배출 요청)");
                while (UTIL_.WaitBit(th, CBit.CleanStageExhust, true, "SPINNER TABLE SHEET CLEANED UNLOADING READY STATE")) ;
                RetrayCleanning:
                if (CMC.Is[CMC.UseBeforCleanTableCleanning] == (int)eUSE.Use) {
                    if (0 != RunTableCleanning("CLEANER TABLE CELANNING")) goto RetrayCleanning;
                }
                Table_Blow(true, true, 1000);
            SheetCleanFail:
                CBit.Set(th, CBit.CleanStageMask, false, "SPINNER TABLE SHEET UNLOADING FINISH");
                Tact(false);
            }
        } // 클리너 메인 스레드

        public int RunSpinner(string comment) {
            LogClass(th, comment, "START", true);
            Result = eRTN.Sucess;
            if (SPINNER_.Data.Total <= 0) goto SpinnerAlarmSpkip;
        RetryChecking:
            if (CMC.Is[CMC.UseCleanerTableBarChecking] == (int)eUSE.Use) {
                if (!CDI.Is[CDI.AI_SPINDLE_WORK_VAC] && !bDRYRUN) {
                    CW.View(th, CW.CLEANER_SheetVanish);
                    int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                    WarningDelayCnt = 0;
                    while (UTIL_.WaitWarning(th, CW.CLEANER_SheetVanish, "SPINNER 작업 중 쉬트 사라짐")) {
                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                            if (WaitingTime <= WarningDelayCnt) {
                                if (CW.ConfirmUser[CW.CLEANER_SheetVanish].useable) {
                                    if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                    else {
                                        DEF.SetWarningEvent(eWarResult.Yes);
                                        CE.On(CE.emsSpinnerSheetVanish);
                                        UTIL_.DELAY(500);
                                    }
                                }
                            }
                            WarningDelayCnt++;
                        }
                    };
                    if (CW.ConfirmUser[CW.CLEANER_SheetVanish].result) goto RetryChecking;  //다시 확인 
                    else {
                        CDI.Is[CDI.VtStop] = true;
                        UTIL_.DELAY(2000);
                        Result = eRTN.Fail;
                        while (CDO.Is[CDO.SPINNER_WORK_VCM]) {
                            CE.On(CE.eCleanerTableVacOn);
                            UTIL_.DELAY(100);
                        }
                        goto CleanerError;
                    }
                } // 진행 전 클리너 테이블 진공 상태 확인
            }
            while (!SpinnerDn(th, "SpinnerTableDown")) ;
            while (!MoveNozzle(th, CM.pCleanStageCenter, "MoveNozzleCleanerTableCenterPos")) ;
            CleanningTact(eTact.Spinner);
        ErrRetry:
            CBit.Set(th, CBit.CleanWork, true); // 클리너 공정 작업 진행
            while (UTIL_.WaitBit(th, CBit.CleanWork, true, "SPINNER RUNNING (SHEET CLEAN)")) ;
            CBit.Is[CBit.MonCleaning] = false;
            if (CBit.Is[CBit.CleanWorkErr] && !bMF) { //에러에 의한 재시작시 
                if (bMF) return -1;
                UTIL_.DELAY(100);
                if (!CDI.Is[CDI.AI_SPINDLE_WORK_VAC]) {
                    CW.View(th, CW.CLEANER_SheetVanish);
                    int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                    WarningDelayCnt = 0;
                    while (UTIL_.WaitWarning(th, CW.CLEANER_SheetVanish, "SPINNER 작업 중 쉬트 사라짐")) {
                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                            if (WaitingTime <= WarningDelayCnt) {
                                if (CW.ConfirmUser[CW.CLEANER_SheetVanish].useable) {
                                    if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                    else {
                                        LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "ClsCleaner_Cleaning Stage Vac' Fail Ring-Frame Rame Check Time-Over MC Stop!", "On");
                                        DEF.SetWarningEvent(eWarResult.Yes);
                                        UTIL_.DELAY(500);
                                        CE.On(CE.emsSpinnerSheetVanish);
                                    }
                                }
                            }
                            WarningDelayCnt++;
                        }
                    };
                    if (CW.ConfirmUser[CW.CLEANER_SheetVanish].result) goto ErrRetry;  //다시 확인 
                    else {
                        CDI.Is[CDI.VtStop] = true;
                        UTIL_.DELAY(2000);
                        Result = eRTN.Fail;
                        while (CDO.Is[CDO.SPINNER_WORK_VCM]) {
                            CE.On(CE.eCleanerTableVacOn);
                        }
                        UTIL_.DELAY(100);
                        LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "Cleaner Bar Remove goto CleanerError !", "On");
                        goto CleanerError;
                    } //클리너 소재 제거 
                }
                goto ErrRetry;
            }
        CleanerError:
            CleanningTact(eTact.Spinner, false);
        RetrayHome: //스피너 홈동작
            int SpinnerTableHomeingDelayCnt = 0;
            if (!bBD) {
                LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "ClsCleaner_SpinnerTable Homing Start", "On");
                CM.OPTION[CM.Spinner].DontStop = true;
                while (!LAB_.MT_HOME(CM.Spinner)) UTIL_.DELAY(10);
                UTIL_.DELAY(500);
                while (CM.CMD[CM.Spinner].CMDHome) {
                    UTIL_.DELAY(10);
                    SpinnerTableHomeingDelayCnt++;
                    if (SpinnerTableHomeingDelayCnt > 6000) {
                        if (!CheckSawing()){
                            LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "ClsCleaner_SpinnerTable Homing Time-over Error", "On");
                            CM.OPTION[CM.Spinner].DontStop = false;
                            CE.On(CE.emsSpinnerTableHomingFail);
                            UTIL_.DELAY(100);
                            goto RetrayHome;
                        }
                    }
                }
                while (!CM.STS[CM.Spinner].bHomeComplete) { // 홈 실패
                    CE.On(CE.eSpinnerThFirstPositionFail);
                    if (bMF) {
                        CM.OPTION[CM.Spinner].DontStop = false;
                        return 0;
                    }
                    goto RetrayHome;
                }
            }
            CM.OPTION[CM.Spinner].DontStop = false;
            UTIL_.DELAY((int)CMC.Is[CMC.SpinnerHomeEndDelay]);
            while (!MoveNozzle(th, CM.pRdy, "MoveNozzleReadyPos")) ;
            while (!MoveSpinnerReady(th, "MoveSpinnerReadyPos")) ;
            UTIL_.DELAY((int)CMC.Is[CMC.SpinnerReadyEndDelay]);
            while (!SpinnerUp(th, "SpinnerTableUp", true)) ;
            SpinnerAlarmSpkip:
            LogClass(th, comment, "END", true);
            if (Result == eRTN.Fail) return -1;
            return 0;
        } // 클리너 공정 작업 실행 함수 

        public int RunTableCleanning(string comment) {
            if (CMC.Is[CMC.UseBeforCleanTableCleanning] == (int)eUSE.NotUse) return 0;
            LogClass(th, comment, "START");
            Result = eRTN.Sucess;
            CBit.Set(th, CBit.CleanerTableCleaning, true, "CLEANER TABLE CLEANING");
            while (!SpinnerDn(th, "SpinnerTableDown")) ;
            while (!MoveNozzle(th, CM.pCleanStageCenter, "MoveNozzleCleanerTableCenterPos")) ;
            ErrRetry:
            Vacuum(false, true);
            CBit.Set(th, CBit.CleannerStageClean, true); // 테이블 크리닝 작업 진행
            while (UTIL_.WaitBit(th, CBit.CleannerStageClean, true, "RUN_TABLE_CLEANNING (TABLE CLEAN)")) ;
            if (CBit.Is[CBit.CleanWorkErr] && !bMF) { //에러에 의한 재시작시 
                if (bMF) return -1;
                UTIL_.DELAY(100);
                goto ErrRetry;
            }
            Vacuum(false, false);
        RetrayHome: //스피너 홈동작
            if (!bBD) {
                CM.OPTION[CM.Spinner].DontStop = true;
                while (!LAB_.MT_HOME(CM.Spinner)) UTIL_.DELAY(10);
                UTIL_.DELAY(500);
                while (CM.CMD[CM.Spinner].CMDHome) UTIL_.DELAY(10);
                while (!CM.STS[CM.Spinner].bHomeComplete) { // 홈 실패
                    CE.On(CE.eSpinnerThFirstPositionFail);
                    if (bMF) {
                        CM.OPTION[CM.Spinner].DontStop = false;
                        return 0;
                    }
                    goto RetrayHome;
                }
            }
            CM.OPTION[CM.Spinner].DontStop = false;
            UTIL_.DELAY((int)CMC.Is[CMC.SpinnerHomeEndDelay]);
            while (!MoveNozzle(th, CM.pRdy, "MoveNozzleReadyPos")) ;
            while (!MoveSpinnerReady(th, "MoveSpinnerReadyPos")) ;
            UTIL_.DELAY((int)CMC.Is[CMC.SpinnerReadyEndDelay]);
            while (!SpinnerUp(th, "SpinnerTableUp", true)) ;
            CBit.Set(th, CBit.CleanerTableCleaning, false, "CLEANER TABLE CLEANED");
            LogClass(th, comment, "END");
            if (Result == eRTN.Fail) return -1;
            return 0;
        } // 클리너 테이블 클린 작업 실행 함수

        #region MODULE
        public void Tact(bool bStart = true)
        {
            if (bStart)
            {
                tStamp = Stopwatch.StartNew();
                LogClass(th, "SHEET CLEANER", "START");
            }
            else
            {
                tStamp.Stop();
                LogClass(th, "SHEET CLEANER [TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");
            }
        }
        public void CleanningTact(eTact Tact, bool bStart = true) {
            if (bStart) lTStart = System.Environment.TickCount;
            else {
                if (eTact.Spinner == Tact) {
                    CDbl.Is[CDbl.CleanerCycleTime] = (System.Environment.TickCount - lTStart) / 1000;
                }
            }
        }

        public void Vacuum(bool Vac, bool Blow)
        {
            CDO.Is[CDO.SPINNER_WORK_VCM] = Vac;
            CDO.Is[CDO.SPINNER_WORK_BLOW] = Blow;
        }
        public void Table_Vac(bool bFlog, bool Delay = true)
        {
            int nDelay = bFlog ? (int)CMC.Is[CMC.CleanerTableVacOnDelay] : 0;
            Vacuum(bFlog, false);
            if (Delay) UTIL_.DELAY(nDelay);
        }
        public void Table_Blow(bool bFlog, bool Delay = true, int OffsetDelay = 0)
        {
            int nDelay = bFlog ? (int)CMC.Is[CMC.CleanerTableRejectDelay] : 0;
            if (OffsetDelay > 0) nDelay = OffsetDelay;
            Vacuum(false, bFlog);
            if (Delay) UTIL_.DELAY(nDelay);
            CDO.Is[CDO.SPINNER_WORK_BLOW] = false;
        }

        public void Brush(bool bFlog, bool delay = true) {
            CDO.Is[CDO.BrushUp] = bFlog;
            CDO.Is[CDO.BrushDn] = !bFlog;
            if (delay) UTIL_.DELAY(500);
        }

        public bool SpinnerUp(int tn, string comment, bool bDeay = false)
        {
            if (CMC.Is[CMC.UseSpinnerTableUpDn] == (int)eUSE.NotUse) return true;   
            if (!ChkRunMode(tn)) return false;
            if (!CM.enableHome[CM.Spinner] || !CM.enableHome[CM.Nozzle]) return true; // 스피너 또는 노즐 사용 안하면 그냥 탈출함 - HK.PARK 25.0206

            int[] arrEms = { CE.emsNozzleNotReady, CE.emsSpinnerNotUp };  // 언로더 피커 z축 바클리닝 위치로 인터락 변경 추후 !
            if (!INTERLOCK.Check(arrEms, true)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.eSpinnerUpFail, CDI.SPINNER_UP, CDI.SPINNER_DN, CDO.SPINNER_UP, CDO.SPINNER_DN, 100, comment)) return false;
            if (bDeay) UTIL_.DELAY(500);
            return true;
        }
        public bool SpinnerDn(int tn, string comment)
        {
            if (CMC.Is[CMC.UseSpinnerTableUpDn] == (int)eUSE.NotUse) return true;
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.eSpinnerDnFail, CDI.SPINNER_DN, CDI.SPINNER_UP, CDO.SPINNER_DN, CDO.SPINNER_UP, 1, comment)) return false;
            return true;
        }

        public bool MoveNozzle(int tn, int p, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (CM.pCleanStageCenter == p)
            {
                if (!INTERLOCK.Check(CE.emsSpinnerNotDown, true)) return false;
            }

            string sLocation = LogWR_.LogPos(CM.Nozzle, p, "(ClsCleaner)MoveNozzle");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.Nozzle, p, 0.05, false, false, false, "", sLog)) return false;
            return true;
        }

        public bool MoveSpinnerReady(int tn, string comment)
        {
            if (!ChkRunMode(tn)) return false;

            string sLocation = LogWR_.LogPos(CM.Spinner, CM.pRdy, "(ClsCleaner)MoveSpinnerReady");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.Spinner, CM.pRdy, 0.05, false, false, false, "", sLog)) return false;
            return true;
        }
        #endregion MODULE
    }
}