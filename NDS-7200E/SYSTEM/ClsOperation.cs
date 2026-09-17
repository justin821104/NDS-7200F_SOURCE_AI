using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.SEQ;
using NDS_7200E.VISION;
using Object;
using System;
using System.Threading;

namespace NDS_7200E.SYSTEM
{
    public class COperation : DATA_
    {
        private bool OnStopEdge = false;
        public int nErrNum = 0;
        public string sErrName = string.Empty;
        private readonly int thNUM = T.Op;

        public void Run()
        {
            eMCStatus = (int)eMachineStatus.NONE;
            bAllHomeComplete = false;
            bInitialComplete = false;

            while (true)
            {
                UTIL_.DELAY(1);
                if (gExit) {
                    CMC.Is[CMC.RunRate] = 1;
                    UTIL_.DELAY(1000);
                    DELETEThread(); // 쓰레드 삭제
                    return;
                }

                #region "OP SWITCH 확인"
                if (!CDI.Is[CDI.VtStart]) CBit.Is[CBit.PushStart] = false;
                else {
                    CBit.Is[CBit.SawingStop] = false;
                    CDI.Is[CDI.VtStart] = false;
                    CBit.Is[CBit.PushStart] = true;
                } // 스타트 스위치

                if (CBit.Is[CBit.ToStop]) {
                    if (!CBit.Is[CBit.Sp1NonContactRun] && !CBit.Is[CBit.Sp2NonContactRun] && !CBit.Is[CBit.Sp1ChuckContactRun] && !CBit.Is[CBit.Sp2ChuckContactRun]) {
                        CDI.Is[CDI.VtStop] = true;
                    }
                }
                if (!CDI.Is[CDI.VtStop] /*&& !mDI.var[mDI.I_STOP]*/) CBit.Is[CBit.PushStop] = false;
                else {
                    if ((CBit.Is[CBit.Sp1NonContactRun] || CBit.Is[CBit.Sp2NonContactRun] || CBit.Is[CBit.Sp1ChuckContactRun] || CBit.Is[CBit.Sp2ChuckContactRun]) && !CBit.Is[CBit.ZUp]) {
                        CBit.Is[CBit.ToStop] = true;
                    }
                    else {
                        CBit.Is[CBit.PushStop] = true;
                        CDI.Is[CDI.VtStop] = false;
                        CBit.Is[CBit.ToStop] = false;
                        CDO.StopAcMotor();
                        if (!CBit.Is[CBit.St1DicingCycleRun] && !CBit.Is[CBit.Stage1MappingRun]) CBit.Is[CBit.St1DirectSpindleUp] = false;
                        if (!CBit.Is[CBit.St2DicingCycleRun] && !CBit.Is[CBit.Stage2MappingRun]) CBit.Is[CBit.St2DirectSpindleUp] = false;
                        WRAP_.MT_ALL_STOP(false, "ClsMCOperation → Run() → AllSvSTOP(Case 1)" + ETC.CrLf + "PUSH STOP");
                        LogWR_.DebugPrint("OP STOP EVENT", true);
                        INTERLOCK.SpindleZSafety();
                    }
                }
                if (OnStopEdge != CBit.Is[CBit.PushStop]) {
                    OnStopEdge = CBit.Is[CBit.PushStop];
                    if (OnStopEdge && bMF) {
                        ReCreateManualThread();
                        DEF.manualbtSW.BackColor = System.Drawing.Color.FromArgb(135, 135, 135);
                    }
                } // 정지 스위치

                if (CBit.Check(CBit.ManualFlagCancel)) {
                    ReCreateManualThread();
                    DEF.manualbtSW.BackColor = System.Drawing.Color.FromArgb(135, 135, 135);
                } // 매뉴얼 작업 중 취소 

                if (!CDI.Is[CDI.RESET] && !CDI.Is[CDI.VtReset]) CBit.Is[CBit.PushReset] = false;
                else {
                    CDI.Is[CDI.VtReset] = false;
                    CBit.Is[CBit.PushReset] = true;
                    CDO.Is[CDO.SAFETY_RESET] = true;
                    UTIL_.DELAY(100);
                    CDO.Is[CDO.SAFETY_RESET] = false;
                    CBit.Is[CBit.MCError] = false;
                    if (CDO.Is[CDO.TOWER_BZ_END]) CDO.Is[CDO.TOWER_BZ_END] = false;
                    if (CDO.Is[CDO.TOWER_BZ_ERROR]) CDO.Is[CDO.TOWER_BZ_ERROR] = false;
                } // 리셋 스위치
                if (bOnERROR && CBit.Is[CBit.PushReset]) {
                    if (InfoSafetyMode == (int)eUSE.NotUse) CDO.ResetDoorLock();
                    if (bOnERROR) {
                        F.SecsGem.Err_Reset();
                        LogWR_.SaveSherlock_Alarm(CE.GetName(CInt.Is[CInt.LogErrNum]), "END");
                        TOWER.Send_IDLE();
                        UTIL_.DELAY(100);
                    }
                    CE.Clear();
                    LogWR_.SaveLogOperate("EREEOR RESET", "SET");
                } // 에러 리셋

                if (!CDI.Is[CDI.VtInitial]) CBit.Is[CBit.PushInitial] = false;
                else {
                    CDI.Is[CDI.VtInitial] = false;
                    CBit.Is[CBit.PushInitial] = true;
                } // 초기화 스위치
                #endregion "OP SWITCH 확인"

                #region "장비 상태"
                if (bMF && (eMCStatus == eMachineStatus.WAITRUN || eMCStatus == eMachineStatus.USERSTOP) && bOnERROR) {
                    bMF = false;
                    STOPThread();
                    eMCStatus = eMachineStatus.ERRSTOP;
                    WRAP_.MT_ALL_STOP(false, "ClsMCOperation → Run() → Case 2" + ETC.CrLf + "MACHINE STATUS.ERRORSTOP");
                    for (int i = 0; i < CM.Cnt; i++) {
                        CM.CHK[i].Ev = "ERR";
                    }
                    CDO.Is[CDO.TOWER_BZ_ERROR] = true;
                    LogWR_.SaveLogOperate("MCHINE MANUAL RUN", "END");
                    LogWR_.SaveLogOperate("MCHINE MANUAL ERROR", "START");
                } // 매뉴얼 런닝 중에 에러 발생 

                if (eMCStatus == eMachineStatus.INITIAL && bInitialComplete && !bOnERROR) {
                    eMCStatus = eMachineStatus.WAITRUN;
                    CBit.Is[CBit.EndInitial] = true;
                    CBit.Is[CBit.EESFirstErr] = false;
                    CInt.Is[CInt.RunDownCheckCnt] = 0;
                    LogWR_.SaveLogOperate("INITIAL END", "SET");
                    CDO.ResetDoorLock();
                    TOWER.Send_IDLE();
                } // 초기화 -> 운전대기

                if ((eMCStatus == eMachineStatus.ERRSTOP || eMCStatus == eMachineStatus.USERSTOP || eMCStatus == eMachineStatus.WAITRUN)
                    && CBit.Is[CBit.PushStart] && bInitialComplete && !bOnERROR && eLevelMainSw == eMainLevel.AUTO)
                {
                    CBit.Is[CBit.SpindleHairLineVew] = false;
                    bool DoorUnlock = false;
                    if (!mDOOR_SKIP) {
                        for (int i = 0; i < CDO.DOOR.Length; i++) {
                            if (!CDO.Is[CDO.DOOR[i]]) DoorUnlock = true;
                        }
                        if (DoorUnlock) CDO.SetDoorLock();
                    }
                    CDO.SetSpindleDoorLock();
                    if (RUNThread()) {
                        if (eMCStatus == eMachineStatus.USERSTOP) LogWR_.SaveLogOperate("MACHINE STOP", "END"); // 앞전 상태 로그
                        if (eMCStatus == eMachineStatus.ERRSTOP) LogWR_.SaveLogOperate("MACHINE ERROR", "END"); // 
                        LogWR_.Event_LossReset();
                        LogWR_.SaveLogOperate("MACHINE RUN", "START", LogWR_.eEventLog.AUTORUN_START, true);
                        SUBFRM_.gLOG.ERR_CLEAR();
                        CBit.Is[CBit.PMMode] = false;
                        CBit.Is[CBit.JogMove] = false;
                        CBit.Is[CBit.PushStart] = true;
                        CBit.Is[CBit.EESFirstErr] = false;
                        CBit.Is[CBit.OneClick] = true;
                        CInt.Is[CInt.RunDownCheckCnt] = 0;
                        CInt.Is[CInt.RunningCout] = 0;
                        LogWR_.MonitoringBarInfo();
                        LogWR_.SaveRunProductOut("[" + CInt.Is[CInt.RunningCout].ToString() + "] AutoRun !", "");
                        
                        //MES LOT START 보고 차후
                        eMCStatus = eMachineStatus.AUTO;
                        UTIL_.DELAY(50);
                        TOWER.Send_Run();
                        LogWR_.SaveTowerMessage("RUN", "");
                        LogWR_.SaveRemoteLog("Run", "", "");

                        if (CBit.Is[CBit.FirstStart]) {
                            CBit.Is[CBit.FirstStart] = false;
                            CBit.Is[CBit.JobResetWriteSkip] = false;
                            CDbl.Is[CDbl.TactTimeStart] = Environment.TickCount;
                            CDbl.Is[CDbl.BarNotRunTime] = 0;
                        }
                    } // 자동운전 조건 확인

                } // 정지 -> 자동운전

                if (eMCStatus == eMachineStatus.AUTO && CBit.Is[CBit.PushStopRec]) {
                    LogWR_.DebugPrint("STOP EVENT", true);
                    CDO.ResetDoorLock();
                    STOPThread();
                    eMCStatus = eMachineStatus.USERSTOP;
                    for (int i = 0; i < CM.Cnt; i++) {
                        CM.CHK[i].Ev = "STOP";
                    }
                    LogWR_.SaveLogOperate("MACHINE RUN", "END", LogWR_.eEventLog.AUTORUN_END, true);
                    LogWR_.SaveLogOperate("MACHINE STOP", "START");
                    LogWR_.SaveRunProductOut("[" + CInt.Is[CInt.RunningCout].ToString() + "] User Stop !", "");
                    if (!CBit.Is[CBit.DisAutoComplate]) TOWER.Send_IDLE();
                    if (CMES.bConnected) CBit.Is[CBit.GemStopView] = true; //F.GEMStop.INI();

                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use && (CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.All || CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.TopBtm)) {
                        if (CBit.Is[CBit.Stage1MappingRun] || CBit.Is[CBit.Stage2MappingRun]) CBit.Is[CBit.MappingReCheckFlog] = true; // 맵핑 검사 중에 정지 했으면 !
                    }
                    CInt.Is[CInt.RunDownCheckCnt] = 0;
                    LogWR_.SaveRemoteLog("Stop", "", "");
                } // 자동운전 -> USER STOP

                if ((eMCStatus == eMachineStatus.AUTO) && bOnERROR) {
                    STOPThread();
                    eMCStatus = eMachineStatus.ERRSTOP;
                    WRAP_.MT_ALL_STOP(false, "ClsMCOperation → Run() → Case 2" + ETC.CrLf + "MACHINE STATUS.ERRORSTOP");
                    for (int i = 0; i < CM.Cnt; i++) {
                        CM.CHK[i].Ev = "ERR";
                    }
                    CInt.Is[CInt.RunDownCheckCnt] = 0;
                    CDO.Is[CDO.TOWER_BZ_ERROR] = true;
                    LogWR_.SaveLogOperate("MACHINE RUN", "END", LogWR_.eEventLog.AUTORUN_END, true);
                    LogWR_.SaveLogOperate("MACHINE ERROR", "START");
                    LogWR_.SaveRunProductOut("[" + CInt.Is[CInt.RunningCout].ToString() + "] Error Stop !", "");

                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use && (CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.All || CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.TopBtm)) {
                        if (CBit.Is[CBit.Stage1MappingRun] || CBit.Is[CBit.Stage2MappingRun]) CBit.Is[CBit.MappingReCheckFlog] = true; // 맵핑 검사 중에 정지 했으면 !
                    }
                    LogWR_.SaveRemoteLog("Error", "", "");
                } // 자동운전 -> ERROR STOP

                if (eMCStatus != eMachineStatus.EMSSTOP && CBit.Is[CBit.PushEms]) {
                    CDO.ResetDoorLock();
                    if (eMCStatus == eMachineStatus.AUTO) STOPThread();
                    eMCStatus = eMachineStatus.EMSSTOP;
                    for (int i = 0; i < CM.Cnt; i++) {
                        CM.CHK[i].Ev = "EMS";
                    }
                    CDO.Is[CDO.TOWER_BZ_ERROR] = true;
                    LogWR_.SaveLogOperate("EMS", "SET");
                    LogWR_.SaveRemoteLog("EMS", "", "");
                } // EMS 발생

                if (eMCStatus == eMachineStatus.INITIAL && (CBit.Is[CBit.PushStopRec] || bOnERROR || CBit.Is[CBit.InitFail])) {
                    CDO.ResetDoorLock();
                    eMCStatus = eMachineStatus.READYSTOP;
                    bAllHomeComplete = false;
                    bInitialComplete = false;
                    StopInitial();
                    CDO.Is[CDO.TOWER_BZ_ERROR] = true;
                    CW.View(thNUM, CW.AllHomeFail);
                    LogWR_.SaveLogOperate("INITIAL FAIL", "SET");
                    TOWER.Send_IDLE();
                } // 초기화 중 에러 또는 정지

                if (eMCStatus == eMachineStatus.EMSSTOP && !CBit.Is[CBit.PushEms] && CBit.Is[CBit.PushReset]) {
                    eMCStatus = eMachineStatus.NONE;
                } // 비상정지 -> NONE

                if (eMCStatus == eMachineStatus.ERRSTOP && CBit.Is[CBit.PushReset]) {
                    SUBFRM_.gLOG.ERR_CLEAR();
                } // 에러발생  -> RESET SW'

                if (eMCStatus == eMachineStatus.NONE && !CBit.Is[CBit.PushEms]) {
                    eMCStatus = eMachineStatus.READYSTOP;
                    LogWR_.SaveLogOperate("REDY STOP", "SET");
                } //NONE -> READY STOP

                if ((eMCStatus == eMachineStatus.READYSTOP || eMCStatus == eMachineStatus.WAITRUN || eMCStatus == eMachineStatus.USERSTOP || eMCStatus == eMachineStatus.ERRSTOP)
                    && CBit.Is[CBit.PushInitial] && !bOnERROR && !CBit.Is[CBit.PushStopRec])
                {
                    if (CBASIC.WaterCaseDoor(T.Manual, true, "Manual water case door lock")) {
                        CDO.SetDoorLock();
                        CDO.SetSpindleDoorLock();
                        eMCStatus = eMachineStatus.INITIAL;
                        cMATH.GET_CPU_CLOCK(ref lTimeInitialStartTime);
                        ResetPGM();

                        bInitialComplete = false;
                        CBit.Is[CBit.LotStart] = false;
                        CBit.Is[CBit.LotEnd] = false;
                        CBit.Is[CBit.InitFail] = false;
                        CBit.Is[CBit.Sp1DressCutContact] = false;
                        CBit.Is[CBit.Sp2DressCutContact] = false;
                        CBit.Is[CBit.LDStackerSupply] = false;
                        CInt.Is[CInt.RunDownCheckCnt] = 0;
                        CBASIC.ResetSawingCount();
                        UTIL_.RunManual(0, "MACHINE ALL INITIAL");
                        LogWR_.SaveLogOperate("ALL INITIAL", "SET");
                        TOWER.Send_IDLE();
                    }
                } //초기화 진행

                if ((eMCStatus == eMachineStatus.WAITRUN || eMCStatus == eMachineStatus.USERSTOP || eMCStatus == eMachineStatus.ERRSTOP) && !bInitialComplete) {
                    eMCStatus = eMachineStatus.READYSTOP;
                    LogWR_.SaveLogOperate("REDY STOP", "SET");
                }

                if (CMC.Is[CMC.UseAwaysErrBuzzerOn] == (int)eUSE.Use) {
                    CDO.Is[CDO.TOWER_BZ_ERROR] = bOnERROR;
                }
                #endregion "장비 상태"
            }
        }
        private void StopInitial() {
            for (int i = 0; i < CM.Cnt; i++) {
                LAB_.SStop(i, "ClsMCOperation → StopInitial()");
            }
        }

        public bool ChkStartCondition() {
            CMC.Is[CMC.ManualRunRate] = 90;
            dRunRate = CMC.Is[CMC.RunRate];
            if (bMF) {
                CW.View(thNUM, CW.ManualNotComplete);
                return false;
            }
            if (!FileWR_.ChkAllReadyRun(PATH_.EXE_NAME)) {
                CE.On(CE.ePreRunPgm);
                return false;
            }
            if (bJobMiss) return false;
            //if (!FileWR_.OpenJobFile()) return false;
            if (CBit.Check(CBit.MCRunIntrkChk)) {
                bool bChkIntrk = false;
                for (int i = CE.eEMSBegin; i < CE.Cnt; i++) {
                    if (CE.Intrk[i] != CE.var[i]) {
                        UTIL_.SystemMessage(i, false);
                        bChkIntrk = true;
                    }
                }
                if (bChkIntrk) return false;
            } // 정지상태에서 인터록조건 변경되었는지 확인

            if (!UTIL_.ChkDoor() || !UTIL_.ChkSpindleDoor()) {
                CW.View(T.Manual, CW.ChkDoor, CW.Title);
                return false;
            }
            if (!CBASIC.WaterCaseDoor(T.Manual, true, "Manual water case door lock")) return false;

            if (InfoSafetyMode == (int)eUSE.Use) {
                if (CDI.Is[CDI.TEACH_MODE]) {
                    CW.View(thNUM, CW.SafetyMode_NotAuto);
                    while (UTIL_.WaitWarning(thNUM, CW.SafetyMode_NotAuto, "안전모드 스위치 오토로 전환 여부")) ;
                    return false;
                }
            }

            if (CStr.Is[CStr.ACS_INTERLOCK] == "1") {
                string sLmsg = MCLanguage == (int)eLanguage.Korea ? "ACS 인터락 상태 입니다." + ETC.NewLine + "ACS 제어 신호 상태 확인 바랍니다." : "ACS SYSTEM INTERLOCK STATE." + ETC.NewLine + "PLEASE CHECK THE STATUS OF THE ACS CONTROL SIGNAL.";
                UTIL_.PrintMassage(sLmsg, false, true);
                return false;
            }

            if (bDRYRUN) {
                if (eLoginLevel >= eLogLevel.ENG) {
                    CW.View(thNUM, CW.DryRunMode);
                    while (UTIL_.WaitWarning(thNUM, CW.DryRunMode, "드라이-런 모드 설비 구동 여부")) ;
                    if (CW.ConfirmUser[CW.DryRunMode].result) { } // yes = run 진행
                    else return false; // no = stop
                }
                else {
                    CW.View(thNUM, CW.SelectDryRun);
                    while (UTIL_.WaitWarning(thNUM, CW.SelectDryRun, "드라이-런 모드 설비 구동 X")) ;
                    return false;
                }
                if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.NotUse) {
                    if (eLoginLevel >= eLogLevel.ENG) {
                        CW.View(thNUM, CW.NotUseMappingCam);
                        while (UTIL_.WaitWarning(thNUM, CW.NotUseMappingCam, "맵핑 카메라 스킨 상태로 설비 진행 여부")) ;
                        if (CW.ConfirmUser[CW.NotUseMappingCam].result) { } // yes = run 진행
                        else return false; // no = stop
                    }
                    else {
                        CW.View(thNUM, CW.NotUseMappingAlign);
                        while (UTIL_.WaitWarning(thNUM, CW.NotUseMappingAlign, "맵핑 카메라 스킨 상태 설비 구동 X")) ;
                        FileWR_.WriteMCPara(CMC.UseMappingAlign, (int)eUSE.Use);
                        CMC.Is[CMC.UseMappingAlign] = (int)eUSE.Use;
                    }
                } //맵핑 얼라인 사용 스킵이면 
            } //드라이-런 모드 
            else {
                if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.NotUse) {
                    CW.View(thNUM, CW.NotUseMappingAlign);
                    while (UTIL_.WaitWarning(thNUM, CW.NotUseMappingAlign, "맵핑 카메라 스킨 상태 설비 구동 X")) ;
                    FileWR_.WriteMCPara(CMC.UseMappingAlign, (int)eUSE.Use);
                    CMC.Is[CMC.UseMappingAlign] = (int)eUSE.Use;
                } //맵핑 얼라인 사용 스킵이면 
            }

            if (!CBit.Is[CBit.Sp1NonContactRun] && !bBD) {
                if (CM.DATA[CM.SpindleZ1, CM.pRdy].Pos + 5 > CM.STS[CM.SpindleZ1].CurrentPosition) {
                    if (CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN]) {
                        if (!CBASIC.CloseNCSCover(T.Manual, eSpindle.Sp1, "First running checking spindle1 non-contact cover close")) return false;
                    }
                } //스핀들 대기위치 + 5보다 크면 닫고 다시 실행
                if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                    CE.On(CE.emsSp1NcsCoverOpen);
                    return false;
                }
            }
            if (!CBit.Is[CBit.Sp2NonContactRun] && !bBD) {
                if (CM.DATA[CM.SpindleZ2, CM.pRdy].Pos + 5 > CM.STS[CM.SpindleZ2].CurrentPosition) {
                    if (CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN]) {
                        if (!CBASIC.CloseNCSCover(T.Manual, eSpindle.Sp2, "First running checking spindle2 non-contact cover close")) return false;
                    }
                } //스핀들 대기위치 + 5보다 크면 닫고 다시 실행
                if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]) {
                    CE.On(CE.emsSp2NcsCoverOpen);
                    return false;
                }
            }

            if (!CBASIC.ChkSpindleState()) return false;
            if (!bDRYRUN) {
                if (CMC.Is[CMC.SkipStage1] != (int)eUSE.Skip && !bBD) {
                    if (!CBit.Is[CBit.ChkSt1_Sp1CamHirLine] || !CBit.Is[CBit.ChkSt1_Sp2CamHirLine]) {
                        CW.View(thNUM, CW.SpindleHairlineCheck);
                        return false;
                    }
                }
                if (CMC.Is[CMC.SkipStage2] != (int)eUSE.Skip && !bBD) {
                    if (!CBit.Is[CBit.ChkSt2_Sp1CamHirLine] || !CBit.Is[CBit.ChkSt2_Sp2CamHirLine]) {
                        CW.View(thNUM, CW.SpindleHairlineCheck);
                        return false;
                    }
                }
            }

            CDO.Is[CDO.ALING_VISION_CAM_AIR_CURTAIN] = true;
            dRunRate = CMC.Is[CMC.RunRate];

            if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                bool bSlitCutAutoRun = true;
                for (int g = 0; g < DICING_.GroupCnt + 1; g++) {
                    for (int c = 0; c < DICING_.ChannelCnt + 1; c++) {
                        if (DICING_.Saw[c].Total < CMD.Is[CMD.SlitMeasureY]) {
                            bSlitCutAutoRun = false;
                        }
                    }
                }
                if (!bSlitCutAutoRun) {

                }
            }

            if (CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use) {
                string rtnmessage = "";
                if (!DEF.GetBladeUseCycle(ref rtnmessage)) {
                    CW.View(thNUM, CW.BladeUseCycleParaNotMatch, "Recipe and blade use cycle parameter do not match !" + ETC.NewLine + rtnmessage);
                    return false;
                }
            } //블레이드 사용 주기로 판단한다면....

            //EXPOSURE 인터락 CHECK
            if (CMC.Is[CMC.UseMachineExposureInterlock] == (int)eUSE.Use) {
                if (CDbl.Is[CDbl.IntkExposureSp1] <= CDbl.Is[CDbl.CurExposureSp1]) {
                    CW.View(thNUM, CW.Intk_ExposureSp1);
                    while (UTIL_.WaitWarning(thNUM, CW.Intk_ExposureSp1, "스핀들1 EXPOSURE 인터락 발생")) ;
                    return false;
                }
                if (CDbl.Is[CDbl.IntkExposureSp2] <= CDbl.Is[CDbl.CurExposureSp2]) {
                    CW.View(thNUM, CW.Intk_ExposureSp2);
                    while (UTIL_.WaitWarning(thNUM, CW.Intk_ExposureSp2, "스핀들2 EXPOSURE 인터락 발생")) ;
                    return false;
                }
            }

            //>> 현재 레스피 확인 하여 해당 스핀들만 run

            bool bSpindleRunDelay = false;
            bool bUseSpindle1 = false;
            bool bUseSpindle2 = false;
            for (int c = 0; c < DICING_.ChannelCnt + 1; c++) {
                if (DICING_.Saw[c].Mode == (int)eCuttingMode.Dual) {
                    DICING_.CurDiveUseSpindle = eContact.All;
                    bUseSpindle1 = true;
                    bUseSpindle2 = true;
                }
                else if (DICING_.Saw[c].Mode == (int)eCuttingMode.Z1) {
                    DICING_.CurDiveUseSpindle = eContact.Sp1;
                    bUseSpindle1 = true;
                }
                else {
                    DICING_.CurDiveUseSpindle = eContact.Sp2;
                    bUseSpindle2 = true;
                }
            }
            if (bUseSpindle1 && bUseSpindle2) {
                DICING_.CurDiveUseSpindle = eContact.All;
            }

            if (bUseSpindle1) {
                if (Iverter.GetState((int)eINVERTER.SP1)) { } //SPINDLE1 RUNNING!
                else {
                    CDO.Reverse(CDO.SPINDLE1_LOCK_AIR);
                    if (!CBASIC.SpindleDoorLock(T.Manual, "ManualSpindleDoorLock")) return false;
                    Iverter.Spindle((int)eINVERTER.SP1, stSP.Run);
                    UTIL_.DELAY(1000);
                    bSpindleRunDelay = true;
                }
            }
            if (bUseSpindle2) {
                if (Iverter.GetState((int)eINVERTER.SP2)) { } //SPINDLE2 RUNNING!
                else {
                    CDO.Reverse(CDO.SPINDLE2_LOCK_AIR);
                    if (!CBASIC.SpindleDoorLock(T.Manual, "ManualSpindleDoorLock")) return false;
                    Iverter.Spindle((int)eINVERTER.SP2, stSP.Run);
                    UTIL_.DELAY(1000);
                    bSpindleRunDelay = true;
                }
            }
            if (bSpindleRunDelay) UTIL_.DELAY(1000);

            if (CMC.Is[CMC.UseBladeThicknessCheck] == (int)eUSE.Use) {
                int rtnBladeCheck = LogWR_.GetBladeThickness();
                bool bErrSpindle1 = false;
                bool bErrSpindle2 = false;
                if (rtnBladeCheck == 1) {
                    if (bUseSpindle1 && BLADE_.Data[(int)eSpindle.Sp1].Thickness != CDbl.Is[CDbl.RMS_Spinble1BladeThickness]) {
                        bErrSpindle1 = true;
                    }
                    if (bUseSpindle2 && BLADE_.Data[(int)eSpindle.Sp2].Thickness != CDbl.Is[CDbl.RMS_Spinble2BladeThickness]) {
                        bErrSpindle2 = true;
                    }
                    if (bErrSpindle1 || bErrSpindle2) {
                        string spindleBladeWarningMessage = "Spindle1/Spindle2 Blade thickness does not match !" + '\n' + "Please Check the blade !";
                        if (bErrSpindle1 && !bErrSpindle2) spindleBladeWarningMessage = "Spindle1 Blade thickness does not match !" + '\n' + "Please Check the blade !";
                        if (!bErrSpindle1 && bErrSpindle2) spindleBladeWarningMessage = "Spindle2 Blade thickness does not match !" + '\n' + "Please Check the blade !";

                        CW.View(thNUM, CW.BladeThicknessCheckNG, spindleBladeWarningMessage);
                        while (UTIL_.WaitWarning(thNUM, CW.BladeThicknessCheckNG, "블레이드 두께 불일치 알람 발생.")) ;
                        return false;
                    }
                }
                else if (rtnBladeCheck != 0) { 
                    if (bUseSpindle1 && BLADE_.Data[(int)eSpindle.Sp1].Thickness != CDbl.Is[CDbl.RMS_Spinble1BladeThickness]) {
                        bErrSpindle1 = true;
                    }
                    if (bUseSpindle2 && BLADE_.Data[(int)eSpindle.Sp2].Thickness != CDbl.Is[CDbl.RMS_Spinble2BladeThickness]) {
                        bErrSpindle2 = true;
                    }
                    if (bErrSpindle1 || bErrSpindle2) {
                        string spindleBladeWarningMessage = "[RMS Parameter Reading Fail] Check Spindle1/Spindle2 Blade Thickness value !" + '\n' + "Please Check RMS Parameter data !";
                        if (bErrSpindle1 && !bErrSpindle2) spindleBladeWarningMessage = "[RMS Parameter Reading Fail] Check Spindle1 Blade Thickness value !" + '\n' + "Please Check RMS Parameter data !";
                        if (!bErrSpindle1 && bErrSpindle2) spindleBladeWarningMessage = "[RMS Parameter Reading Fail] Check Spindle2 Blade Thickness value !" + '\n' + "Please Check RMS Parameter data !";

                        CW.View(thNUM, CW.BladeThicknessCheckNG, spindleBladeWarningMessage);
                        while (UTIL_.WaitWarning(thNUM, CW.BladeThicknessCheckNG, "블레이드 두께 불일치 알람 발생.")) ;
                        return false;
                    }
                    return false;
                }
            }
            //<<

            // 모터 스킵 상태 확인 !
            if (!CM.enableHome[CM.TableT1] || !CM.enableHome[CM.TableX1]) {
                if (CMC.Is[CMC.SkipStage1] == (int)eUSE.NotUse) {
                    CW.View(thNUM, CW.SkipStage1);
                    while (UTIL_.WaitWarning(thNUM, CW.SkipStage1, "작업 테이블1 사용 금지 요청.")) ;
                    return false;
                }
            }
            if (!CM.enableHome[CM.TableT2] || !CM.enableHome[CM.TableX2]) {
                if (CMC.Is[CMC.SkipStage2] == (int)eUSE.NotUse) {
                    CW.View(thNUM, CW.SkipStage2);
                    while (UTIL_.WaitWarning(thNUM, CW.SkipStage2, "작업 테이블2 사용 금지 요청.")) ;
                    return false;
                }
            }
            if (!CM.enableHome[CM.SpindleY1] || !CM.enableHome[CM.SpindleZ1]) {
                for (int c = 0; c < DICING_.ChannelCnt + 1; c++) {
                    if (DICING_.Saw[c].Mode == (int)eCuttingMode.Z1 || DICING_.Saw[c].Mode == (int)eCuttingMode.Dual) {
                        CW.View(thNUM, CW.NotUseSpindle1);
                        while (UTIL_.WaitWarning(thNUM, CW.NotUseSpindle1, "스핀들1 사용 금지 요청.")) ;
                        return false;
                    }
                }
            }
            if (!CM.enableHome[CM.SpindleY2] || !CM.enableHome[CM.SpindleZ2]) {
                for (int c = 0; c < DICING_.ChannelCnt + 1; c++) {
                    if (DICING_.Saw[c].Mode == (int)eCuttingMode.Z2 || DICING_.Saw[c].Mode == (int)eCuttingMode.Dual) {
                        CW.View(thNUM, CW.NotUseSpindle2);
                        while (UTIL_.WaitWarning(thNUM, CW.NotUseSpindle2, "스핀들2 사용 금지 요청.")) ;
                        return false;
                    }
                }
            }
            if (!CM.enableHome[CM.Spinner] || !CM.enableHome[CM.Nozzle]) {
                if (CMC.Is[CMC.UseCleaner] == (int)eUSE.Use) {
                    CW.View(thNUM, CW.SkipCleaner);
                    while (UTIL_.WaitWarning(thNUM, CW.SkipCleaner, "클리너 사용 금지 요청.")) ;
                    return false;
                }
            }

            if (!CM.enableHome[CM.LDStacker]) {
                CW.View(thNUM, CW.SkipLDStacker);
                while (UTIL_.WaitWarning(thNUM, CW.SkipLDStacker, "로더 스태커 축 미사용으로 설비 구동 금지 요청")) ;
                return false;
            } // 로더 스태커축 스킵 상태임.
            if (!CM.enableHome[CM.ULDStacker]) {
                CW.View(thNUM, CW.SkipULDStacker);
                while (UTIL_.WaitWarning(thNUM, CW.SkipULDStacker, "언로더 스태커 축 미사용으로 설비 구동 금지 요청")) ;
                return false;
            } // 언로더 스태커축 스킵 상태임.
            if (!CM.enableHome[CM.AlignY] || !CM.enableHome[CM.AlignZ]) {
                CW.View(thNUM, CW.SkipAlign);
                while (UTIL_.WaitWarning(thNUM, CW.SkipAlign, "맵핑 카메라 축 미사용으로 설비 구동 금지 요청")) ;
                return false;
            } // 맵핑 얼라인축 스킵 상태임.
            if (!CM.enableHome[CM.LDPkY] || !CM.enableHome[CM.LDPkZ]) {
                CW.View(thNUM, CW.SkipLDPicker);
                while (UTIL_.WaitWarning(thNUM, CW.SkipLDPicker, "로더 피커 축 미사용으로 설비 구동 금지 요청")) ;
                return false;
            } // 로더 피커축 스킵 상태임.
            if (!CM.enableHome[CM.ULDPkY] || !CM.enableHome[CM.ULDPkZ]) {
                CW.View(thNUM, CW.SkipULDPicker);
                while (UTIL_.WaitWarning(thNUM, CW.SkipULDPicker, "언로더 피커 축 미사용으로 설비 구동 금지 요청")) ;
                return false;
            } // 언로더 피커축 스킵 상태임.

            if (!AIEngine.Ini()) return false;
            C.LDPicker.LightPreAlign();

            CBit.Is[CBit.ManualSpdReal] = false;
            return true;
        }  // 자동운전 조건 확인 !

        #region "THEAD HANDLING"
        //https://intrepidgeeks.com/tutorial/old-solution-for-susend-and-resume-in-thread

        private bool RUNThread() {
            if (!ChkStartCondition()) return false;
            for (int i = 0; i < THREAD; i++) {
                if (!UseThread[i]) continue;
                if (UTIL_.GetThreadState(i, ThreadState.Unstarted)) { mcTH[i].Start(); } // 쓰레드 RUN
                else if (UTIL_.GetThreadState(i, ThreadState.Suspended)) { mcTH[i].Resume(); } // 일시 정지
            }
            CDO.SetDoorLock();
            return true;
        } // 자동 운전 조건
        private void STOPThread() {
            for (int i = 0; i < THREAD; i++) {
                if (mcTH[i] == null || UTIL_.NotCheckThread(i)) continue;
                try {
                    if (UTIL_.GetThreadState(i, ThreadState.Running) || UTIL_.GetThreadState(i, ThreadState.WaitSleepJoin)) {
                        mcTH[i].Suspend();
                    }
                }
                catch (Exception Exp) {
                    LogWR_.DebugPrint(Exp.Message, true);
                    continue;
                }
            }
            UTIL_.DELAY(100);
            CDO.StopAcMotor();
            INTERLOCK.SpindleZSafety();
        } // 운전 정지
        private void DELETEThread() {
            double spd = CMC.Is[CMC.RunRate];
            CMC.Is[CMC.RunRate] = 1;
            UTIL_.DELAY(100);
            for (int i = 0; i < THREAD; i++) {
                if (mcTH[i] == null || UTIL_.NotCheckThread(i)) continue;
                if (UTIL_.GetThreadState(i, ThreadState.Unstarted)) continue;
                if (UTIL_.GetThreadState(i, ThreadState.Suspended) || !UTIL_.GetThreadState(i, ThreadState.Running)) { mcTH[i].Resume(); }
                UTIL_.DELAY(10);
                mcTH[i].Abort();
            }
            CMC.Is[CMC.RunRate] = spd;
        } // 쓰레드 제거

        private void ResetPGM() {
            DELETEThread();
            MAKEThread();
        } // 시퀸스 쓰레드 자동운전
        private void MAKEThread() {
            mcTH[T.Cleaner] = new Thread(new ThreadStart(C.Cleaner.RUN));
            mcTH[T.LDPicker] = new Thread(new ThreadStart(C.LDPicker.RUN));
            mcTH[T.LDStacker] = new Thread(new ThreadStart(C.LDStacker.RUN));
            mcTH[T.Mapping] = new Thread(new ThreadStart(C.Mapping.RUN));
            mcTH[T.Stage1] = new Thread(new ThreadStart(C.Stage1.RUN));
            mcTH[T.Stage2] = new Thread(new ThreadStart(C.Stage2.RUN));
            mcTH[T.ULDPicker] = new Thread(new ThreadStart(C.ULDPicker.RUN));
            mcTH[T.ULDStacker] = new Thread(new ThreadStart(C.ULDStacker.RUN));
        } // 쓰레드 생성

        public void ReCreateManualThread() {
            UTIL_.RECREATE_THREAD(ref mcTH[T.Manual], C.MANUAL.Run);
        } // 매뉴얼 스레드 재생성
        #endregion "THREAD HANDLING"
    }

    public class CMcOperation_Sub : DATA_
    {
        public void Run() {
            while (true) {
                UTIL_.DELAY(2);
                if (gExit) return;
                if (CBit.Is[CBit.PushStop]) {
                    CBit.Is[CBit.PushStopRec] = true;
                    UTIL_.DELAY(500);
                    CBit.Is[CBit.PushStopRec] = false;
                }
            }
        }
    }

    public class CRearCheck : DATA_
    {
        int CntSec = 0;
        bool bWater = false;
        bool[] bOnCheck = new bool[CWT.Input.Length];
        eRTN eRETURN = eRTN.Null;
        public double CurPosTableX1 = 0.0, CurPosTableX2 = 0.0;
        int ChkCntTable = 0;
        public void Run() {
            while (true) {
                CurPosTableX1 = CM.STS[CM.TableX1].CurrentPosition;
                CurPosTableX2 = CM.STS[CM.TableX2].CurrentPosition;
                UTIL_.DELAY(3);
                if (gExit) return;
                CheckSpindleAir();          //스핀들 회전시 SPINDLE AIR 공급 상태 확인
                StateWaterSensoer();        //WATER SENSOR 확인
                Camerashutter();            //카메라 셔터 
                WaterCaseWaterAir();        //워터케이스 (테이블 바닥) 워터 에어 

                if (eMCStatus == eMachineStatus.AUTO || bMF) {
                    if (CBit.Is[CBit.St1DicingStart] || CBit.Is[CBit.St2DicingStart]) bWater = true;
                    //설비 구동 중 일 경우 항시 온 되어야 하는 IO
                    CBASIC.MachineRunOlayOnSol();
                }
                else {
                    if (CBit.Check(CBit.OneClick)) {
                        if (!CBit.Is[CBit.St1DicingStart]) {
                            CDO.Is[CDO.STAGE1_WATER_CURTAIN] = false;
                            CDO.Is[CDO.SPINDLE1_WATER_JET_WATER] = false;
                        }
                        if (!CBit.Is[CBit.St2DicingStart]) {
                            CDO.Is[CDO.STAGE2_WATER_CURTAIN] = false;
                            CDO.Is[CDO.SPINDLE2_WATER_JET_WATER] = false;
                        }
                    }
                    if (CE.Is[CE.WaterCaseDoorCheck]) {
                        CBASIC.MachineRunOlayOnSol(false);
                    }
                }

                //SPINDLE1 NCS AIR 상태 (OPEN - 항시 ON (단 NON콘텍때는 무시) / CLSE - 항시 OFF)
                //SPINDLE1 NCS WATER 상태 
                if (CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE]) {
                    if (!CBit.Is[CBit.BeforeNonCoverOpen_AirOn] && !CBit.Is[CBit.Sp1NonContactCleanCheck]) {
                        CBASIC.NCSAirWater(eContact.Sp1, false, true);
                    }
                    if (!CBit.Is[CBit.PMMode] && !CBit.Is[CBit.Sp1NonContactCleanCheck]) CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = false;
                } //CLOSE 상태
                else {
                    if (!CBit.Is[CBit.Sp1NonContactRun] && !CBit.Is[CBit.PMMode] && !CBit.Is[CBit.Sp1NonContactCleanCheck]) {
                        CDO.Is[CDO.SPINDLE1_NCS_WATER] = false;
                        CDO.Is[CDO.SPINDLE1_NCS_AIR_BLOW] = true;
                    }
                } //OPEN 상태
                  //SPINDLE2 NCS WATER 상태
                if (CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE]) {
                    if (!CBit.Is[CBit.BeforeNonCoverOpen_AirOn] && !CBit.Is[CBit.Sp2NonContactCleanCheck]) {
                        CBASIC.NCSAirWater(eContact.Sp2, false, true);
                    }
                    if (!CBit.Is[CBit.PMMode] && !CBit.Is[CBit.Sp2NonContactCleanCheck]) CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = false;
                } //CLOSE 상태
                else {
                    if (!CBit.Is[CBit.Sp2NonContactRun] && !CBit.Is[CBit.PMMode] && !CBit.Is[CBit.Sp2NonContactCleanCheck]) {
                        CDO.Is[CDO.SPINDLE2_NCS_WATER] = false;
                        CDO.Is[CDO.SPINDLE2_NCS_AIR_BLOW] = true;
                    }
                } //OPEN 상태

                // 블레이드 변경 FORM 디스플레이 되면 모든 물 OFF함!
                if (CBit.Is[CBit.BladeChangeView]) CBASIC.AllStage_WaterOff();

                // 설비 구동 상태에 따른 상태 확인!
                if (eMCStatus == eMachineStatus.WAITRUN || eMCStatus == eMachineStatus.EMSSTOP || eMCStatus == eMachineStatus.ERRSTOP || eMCStatus == eMachineStatus.USERSTOP) {
                    if (bWater && !bMF) { // 스핀들 대기 RPM 적용
                        if (!CBit.Is[CBit.St1DicingCycleRun]) {
                            Iverter.mRefPRM[(int)eINVERTER.SP1] = CMD.Is[CMD.RpmZ1];
                            Iverter.mRefPRM[(int)eINVERTER.SP2] = CMD.Is[CMD.RpmZ2];
                        }
                        if (!CBit.Is[CBit.St2DicingCycleRun]) {
                            Iverter.mRefPRM[(int)eINVERTER.SP1] = CMD.Is[CMD.RpmZ1];
                            Iverter.mRefPRM[(int)eINVERTER.SP2] = CMD.Is[CMD.RpmZ2];
                        }
                        //?
                        if (!CBit.Is[CBit.St1DicingCycleRun] && !CBit.Is[CBit.St2DicingCycleRun]) {
                            CBASIC.DicingWaterStatus((int)eSpindle.Sp1, false, false);
                            bWater = false;
                        }
                    }
                    CDO.Is[CDO.WATER_CASE_DRAIN_WATER] = false;
                }

                //설비 초기화 시 모든 물 OFF함!
                if (eMCStatus == eMachineStatus.INITIAL) {
                    bWater = false;
                    CBASIC.AllStage_WaterOff();
                }
            }
        }

        public void CheckSpindleAir() {
            if (Iverter.GetState((int)eINVERTER.SP1)) { //스핀들 회전시 에러 
                if (!CDI.Is[CDI.AI_SPINDLE_AIR] && !bBD) { // 스핀들 에어 알람 1/2 모두 스핀들 stop 해야 하지 않나..?? hk.park 확인 필요! 
                    Iverter.Spindle((int)eINVERTER.SP1, stSP.Stop);
                    CE.On(CE.sMainSpindleAirErr);
                }
                if (CWT.Water[CWT.SP1_COOLING_WATER] < CWT.Set[CWT.SP1_COOLING_WATER]) { // 에러
                    Iverter.Spindle((int)eINVERTER.SP1, stSP.Stop);
                    CE.On(CE.eSp1_CoolingWaterFail);
                }
            }
            if (Iverter.GetState((int)eINVERTER.SP2)) { //스핀들 회전시 에러 
                if (!CDI.Is[CDI.AI_SPINDLE_AIR] && !bBD) { // 스핀들 에어 알람 
                    Iverter.Spindle((int)eINVERTER.SP2, stSP.Stop);
                    CE.On(CE.sMainSpindleAirErr);
                }
                if (CWT.Water[CWT.SP2_COOLING_WATER] < CWT.Set[CWT.SP2_COOLING_WATER]) { // 에러
                    Iverter.Spindle((int)eINVERTER.SP2, stSP.Stop);
                    CE.On(CE.eSp2_CoolingWaterFail);
                }
            }
        }

        public void StateWaterSensoer() {
            double Offset;
            double parsent; // 100 = 1 / 50 = 1.5 / 10 = 1.1 / 1 = 1.01
            if (CntSec >= 1000) {
                CntSec = 0;
                for (int i = 0; i < CWT.Cnt; i++) {
                    Offset = CWT.Offset[i];
                    parsent = (Offset / 100) + 1;
                    CWT.Water[i] = Math.Round(((CWT.Value[i] * 60) / 5000) * parsent, 3);
                    CWT.Value[i] = 0;
                }
            }

            for (int i = 0; i < CWT.Cnt; i++) {
                if (LAB_.GetInput(CWT.Input[i], ref eRETURN) && (!bOnCheck[i])) {
                    CWT.Value[i] += 1;
                    bOnCheck[i] = true;
                }
                else if (!LAB_.GetInput(CWT.Input[i], ref eRETURN)) {
                    bOnCheck[i] = false;
                } //물 센서 오프 체크 
                CWT.Is[i] = CWT.Water[i] >= CWT.Set[i] ? true : false;
                CWT.Max[i] = CWT.Water[i] > CWT.SetMax[i] ? true : false;
            }
            CntSec += 1;
        }

        public void Camerashutter() {
            //스핀들1 카메라 셔터 상태 
            if (CM.STS[CM.SpindleY1].CurrentPosition <= CM.DATA[CM.SpindleY1, CM.pRdy].Pos + 3) {
                CBASIC.CamShutter(eCAM.Spindle1, stBIT.Close);
            } //스핀들 Y축 대기위치에 있으면 무조건 커터 CLOES 상태여야함!
            else {
                if (CDO.Is[CDO.SPINDLE1_WHEEL_COVER_WATER] || CDO.Is[CDO.SPINDLE2_WHEEL_COVER_WATER] ||
                    CDO.Is[CDO.SPINDLE1_BLADE_CLEAN_WATER] || CDO.Is[CDO.SPINDLE2_BLADE_CLEAN_WATER] ||
                    CDO.Is[CDO.SPINDLE1_DICING_NOZZLE_WATER] || CDO.Is[CDO.SPINDLE2_DICING_NOZZLE_WATER] ||
                    CDO.Is[CDO.STAGE1_AIR_CURTAIN] || CDO.Is[CDO.STAGE2_AIR_CURTAIN] ||
                    CDO.Is[CDO.SPINDLE1_WATER_JET_AIR] || CDO.Is[CDO.SPINDLE2_WATER_JET_AIR])
                {
                    if (!CBit.Is[CBit.AutoChuckCheck] && !CBit.Is[CBit.Sp1CamShutterOpen]) {
                        CBASIC.CamShutter(eCAM.Spindle1, stBIT.Close);
                    }
                    else if (CBit.Is[CBit.Sp1CamShutterOpen]) {
                        CBASIC.CamShutter(eCAM.Spindle1, stBIT.Open);
                    }
                }
                else {
                    CBASIC.CamShutter(eCAM.Spindle1, stBIT.Open);
                }
            }

            //스핀들2 카메라 셔터 상태
            if (CM.STS[CM.SpindleY2].CurrentPosition <= CM.DATA[CM.SpindleY2, CM.pRdy].Pos + 3) {
                CBASIC.CamShutter(eCAM.Spindle2, stBIT.Close);
            } //스핀들 Y축 대기위치에 있으면 무조건 커터 CLOES 상태여야함!
            else {
                if (CDO.Is[CDO.SPINDLE1_WHEEL_COVER_WATER] || CDO.Is[CDO.SPINDLE2_WHEEL_COVER_WATER] ||
                    CDO.Is[CDO.SPINDLE1_BLADE_CLEAN_WATER] || CDO.Is[CDO.SPINDLE2_BLADE_CLEAN_WATER] ||
                    CDO.Is[CDO.SPINDLE1_DICING_NOZZLE_WATER] || CDO.Is[CDO.SPINDLE2_DICING_NOZZLE_WATER] ||
                    CDO.Is[CDO.STAGE1_AIR_CURTAIN] || CDO.Is[CDO.STAGE2_AIR_CURTAIN] ||
                    CDO.Is[CDO.SPINDLE1_WATER_JET_AIR] || CDO.Is[CDO.SPINDLE2_WATER_JET_AIR])
                {
                    if (!CBit.Is[CBit.AutoChuckCheck] && !CBit.Is[CBit.Sp2CamShutterOpen]) {
                        CBASIC.CamShutter(eCAM.Spindle2, stBIT.Close);
                    }
                    else if (CBit.Is[CBit.Sp2CamShutterOpen]) {
                        CBASIC.CamShutter(eCAM.Spindle2, stBIT.Open);
                    }
                }
                else {
                    CBASIC.CamShutter(eCAM.Spindle2, stBIT.Open);
                }
            }
        }

        public void WaterCaseWaterAir() {
            if (CE.Is[CE.WaterCaseDoorCheck]) CBASIC.WaterCaseWaterAir(false);
            else {
                if (CMC.Is[CMC.ChkStageWaterCurtain] == (int)eUSE.Always) CBASIC.WaterCaseWaterAir(); //테이블 바닥에 워터 에어
                else {
                    if ((CM.STS[CM.TableX1].bBusy || CM.STS[CM.TableX2].bBusy) && (eMCStatus == eMachineStatus.AUTO || bMF)) {
                        if (ChkCntTable > 50) {
                            ChkCntTable = 0;
                            if (CurPosTableX1 < CM.STS[CM.TableX1].CurrentPosition || CurPosTableX2 < CM.STS[CM.TableX2].CurrentPosition) CBASIC.WaterCaseWaterAir(); //테이블 바닥에 워터 에어 
                            else CBASIC.WaterCaseWaterAir(false);
                        }
                        else ChkCntTable++;
                    }
                    else if (!CM.STS[CM.TableX1].bBusy && !CM.STS[CM.TableX2].bBusy) ChkCntTable = 0;
                    if (eMCStatus != eMachineStatus.AUTO && !bMF) CBASIC.WaterCaseWaterAir(false);
                }  // 모터 방향 +로 이송시에는 WATER CASE WATER AIR ON
            } // 워터 케이스 바닥 워터 에어 
        }
    }
}