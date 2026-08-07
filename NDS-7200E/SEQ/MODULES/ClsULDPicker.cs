using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public class CULDPicker : CBASIC
    {
        private readonly int th = T.ULDPicker;
        private Stopwatch tStamp;

        public void RUN()
        {
            while (true)
            {
                UTIL_.DELAY(10);
                if (gExit) return;
                if (eMCStatus != eMachineStatus.AUTO) continue;
                ReCheckULDPkr:
                if (CBit.Is[CBit.Stage1SheetOutReq]) {
                    Proc_WaferPkr("STAGE1 PICK-UP", eTable.Stage1);
                    F.SecsGem.BarProcess_End();
                } //작업테이블 1번 에서 배출
                if (CBit.Is[CBit.Stage2SheetOutReq]) {
                    Proc_WaferPkr("STAGE2 PICK-UP", eTable.Stage2);
                    F.SecsGem.BarProcess_End();
                } //작업테이블 2번 에서 배출

                if (!CBit.Is[CBit.LoadingStop] && CBit.Is[CBit.LDStackerNoProduct]) {
                    if (CBit.Is[CBit.LDPkrMask] || CBit.Is[CBit.Stage1SheetOutReq] || CBit.Is[CBit.Stage2SheetOutReq] || CBit.Is[CBit.Stage1Mask] || CBit.Is[CBit.Stage2Mask] || CBit.Is[CBit.CleanerTableCleaning]) {
                        CBit.Set(th, CBit.EQ_NotWork, false);  // 더이상 소배 없음 플로그 - off (작업 진행)
                        UTIL_.DELAY(500);
                    } // 작업 진행 중
                    else {
                        CBit.Set(th, CBit.EQ_NotWork, true); // 더이상 소배 없음 플로그 - on
                        CW.View(th, CW.LotEndProcess);
                        ChkWarnning("LOT-END PROCESS !!");
                        int WarningDelayCnt = 0;
                        //int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                        while (UTIL_.WaitWarning(th, CW.LotEndProcess, "LOT-END 처리 진행")) {
                            //if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                            //    if (WaitingTime <= WarningDelayCnt) {
                            //        if (CW.ConfirmUser[CW.LotEndProcess].useable) {
                            //            DEF.SetWarningEvent(eWarResult.Yes);
                            //            UTIL_.DELAY(100);
                            //        }
                            //    }
                            //    WarningDelayCnt++;
                            //}
                            if (3500 <= WarningDelayCnt) {
                                if (CW.ConfirmUser[CW.LotEndProcess].useable) {
                                    DEF.SetWarningEvent(eWarResult.Yes);
                                    UTIL_.DELAY(100);
                                }
                            } // 강제로 
                            WarningDelayCnt++;
                        };
                        if (CW.ConfirmUser[CW.LotEndProcess].result) { } // lot-end 처리
                        else {
                            CBit.Set(th, CBit.LDStackerNoProduct, false);
                            goto ReCheckULDPkr;
                        } //자재 공급 진행 

                        UTIL_.DELAY(500);
                        if (CBit.Is[CBit.DisSampleInspection] || CBit.Is[CBit.DisWarnning]) {
                            CBit.Set(th, CBit.DisSampleInspection, false, CBit.DisWarnning, false);
                            CBit.Set(th, CBit.ViewFrmSampleInspection, true);
                            UTIL_.DELAY(100);
                        }
                        CBit.Set(th, CBit.DisAutoComplate, true);

                        // CBit.Is[CBit.EESLotValidation] = true;
                        if (CBit.Is[CBit.EESLotValidation] && CMC.Is[CMC.UseACS] == (int)eUSE.NotUse) {
                            //22.0526 HK.PARK 스태커에만 비였고 실제 LOT는 안끝났는데?? why ? 
                            if (CInt.Is[CInt.OutCnt] > 0) {
                                CBit.Set(th, CBit.MesWaitLotend, true);
                                //IsBIT[B.Lotend_MES_send] = true; // 22.0527 Process_End(); WHY?
                            }
                        }
                        else {
                            if (CInt.Is[CInt.OutCnt] > 0){
                                CBit.Set(th, CBit.MesWaitLotend, true);
                            }
                            if (CMC.Is[CMC.UseACS] == (int)eUSE.NotUse) CInt.Is[CInt.OutCnt] = 0; //현재 EES 사용 안하고 있으면
                        }
                        TOWER.Send_COMPLATE();
                        UTIL_.DELAY(100);
                        CBit.Is[CBit.LotEnd] = true;
                        CBit.Is[CBit.FirstAutoRun] = true;
                        CBit.Is[CBit.ChkMesFirstAutoRun] = true;
                        CBit.Is[CBit.DisLoadingStop] = false;
                        CBit.Is[CBit.DisLoaderStackerStop] = false;
                        CBit.Is[CBit.DisLoaderStackerSupply] = false;
                        CBit.Is[CBit.LDStackerNoProduct] = false;
                        if (CMC.Is[CMC.UseACS] == (int)eUSE.NotUse) CInt.Is[CInt.InCnt] = 0;
                        CInt.Is[CInt.SampleInspectionCnt] = 0;

                        LogWR_.SaveMarsLog(th, eLogTYPE.PRS, "Lot-End Porcess", "LOTEND");
                        CDI.Is[CDI.VtStop] = true;
                        TOWER.Send_COMPLATE();
                        while (UTIL_.WaitBit(th, CBit.LotEnd, true, "LOT-END 대기")) ;
                        TOWER.Send_COMPLATE();
                        ResetSawingCount();
                        LOT.ClearInfo();
                        DICING_.IniAutoDownPitch();
                        CBit.Is[CBit.DisAutoComplate] = false;
                        CBit.Is[CBit.LDStackerSupply] = false;
                        CBit.Is[CBit.FirstStart] = true;
                        TOWER.Send_COMPLATE();
                        UTIL_.DELAY(500);
                        TOWER.Send_COMPLATE();
                    } // 작업 완료
                } //쉬트 더이상 투입 안됨.                                 
                else {
                    if (CBit.Is[CBit.LDPkrMask] || CBit.Is[CBit.Stage1SheetOutReq] || CBit.Is[CBit.Stage2SheetOutReq] || CBit.Is[CBit.Stage1Mask] || CBit.Is[CBit.Stage2Mask] || CBit.Is[CBit.CleanerTableCleaning]) {
                        CBit.Set(th, CBit.EQ_NotWork, false);   // 더이상 소배 없음 플로그 - off (작업 진행)
                    } // 작업 진행 중 임!
                    else {
                        if (CBit.Is[CBit.LoadingStop] && !CBit.Is[CBit.DisLoadingStop]) {
                            UTIL_.DELAY(100);
                            if (CBit.Is[CBit.DisSampleInspection] || CBit.Is[CBit.DisWarnning]) {
                                CBit.Is[CBit.DisSampleInspection] = false;
                                CBit.Is[CBit.DisWarnning] = false;
                                CBit.Is[CBit.ViewFrmSampleInspection] = true;
                                UTIL_.DELAY(100);
                            }
                            TOWER.Send_COMPLATE();
                            LogWR_.SaveMarsLog(th, eLogTYPE.PRS, "Bar Empty Machine Stop", "EMPTY");
                            CDI.Is[CDI.VtStop] = true;
                            UTIL_.DELAY(100);
                            CInt.Is[CInt.OffNumber] = CDI.VtStop;
                            CBit.Is[CBit.DisLoadingStop] = true;
                            CBit.Is[CBit.LoadingStop] = false;
                            CBit.Is[CBit.LDStackerNoProduct] = false;
                            CBit.Is[CBit.DisAutoComplate] = true;
                            TOWER.Send_COMPLATE();
                            CBit.Is[CBit.DisAutoComplate] = false;
                            CBit.Is[CBit.LDStackerSupply] = false;
                            TOWER.Send_COMPLATE();
                            if (CBit.Is[CBit.DisLoadingStop]) CBit.Is[CBit.DisLoadingStop] = false;
                            UTIL_.DELAY(100);
                        } // 자재 없음 설비 stop!
                        else if (CBit.Is[CBit.LDStackerSupply] && !CBit.Is[CBit.DisLoaderStackerStop]) {
                            UTIL_.DELAY(100);
                            CBit.Set(th, CBit.DisLoaderStackerStop, true);
                            ChkWarnning("Loading Stack Sheet Empty !");
                        } // 자재 없음 로더 스태커 공급 신호 !
                        CBit.Set(th, CBit.EQ_NotWork, true);  // 더이상 소배 없음 플로그 - on
                    } // 작업 완료 
                }
            }
        } //언로더 피커 메인 스레드

        public int Proc_WaferPkr(string comment, eTable isStage)
        {
            while (UTIL_.WaitBit(th, CBit.LDPkrLoading, true, "LOADER PICKER RUNNIG WAIT")) ;
            LogClass(th, comment, "START");
            tStamp = Stopwatch.StartNew();
            CBit.Set(th, CBit.ULDPkrUnloding, true, "UNLOADER PICKER MOVING FLOG ON");
            CBit.Set(th, CBit.ULDPkrUnlodingStage[(int)isStage], true, "UNLOADER PICKER - STAGE" + ((int)isStage + 1).ToString() + "MOVING FLOG ON");
        RePickUp_Stage:
            while (!MoveY(th, CM.PicStage[(int)isStage], "", "MoveULDPkrYStage" + ((int)isStage + 1).ToString() + "PicUpPos")) ;
            //센서 확인 
            if (CDI.Is[CDI.ULDPicker_Material_Chk1] && !bDRYRUN) {
                CE.On(CE.emsULDPkrPicUpFail);
                UTIL_.DELAY(500);
                goto RePickUp_Stage;
            }
            while (!PickUp("SheetPickUp" + isStage.ToString(), CM.PicStage[(int)isStage])) {
                StageVac((int)isStage, true);
                if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "작업 테이블" + ((int)isStage + 1).ToString() + " 쉬트 픽업 실패" + ETC.NewLine + "(YES = 다시 픽업 / NO = 작업 테이블1 쉬트 제거 후 작업 테이블1 진공 출력 OFF 후 진행)";
                else CStr.Is[CStr.Warn] = "STAGE" + ((int)isStage + 1).ToString() + " SHEET PICK-UP FAIL" + ETC.NewLine + "(YES = REPICK-UP /  NO = REMOVE STAGE1 SHEET (STAGE1 VACUUM OUTPUT OFF))";
                CW.View(th, CW.Sheet_Vanish);
                ChkWarnning("STAGE" + ((int)isStage + 1).ToString() + " SHEET PICK-UP FAIL");
                int delayCnt = 0;
                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                while (UTIL_.WaitWarning(th, CW.Sheet_Vanish, "STAGE" + ((int)isStage + 1).ToString() + " 언로더 피커 픽업 실패")) {
                    if (eMCStatus == eMachineStatus.AUTO) {
                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                            if (WaitingTime <= delayCnt) {
                                if (CW.ConfirmUser[CW.Sheet_Vanish].useable) {
                                    DEF.SetWarningEvent(eWarResult.Yes);
                                    UTIL_.DELAY(500);
                                    CE.On(CE.emsStagePicUpFail[(int)isStage]);
                                }
                            }
                            delayCnt++;
                        }
                    }
                };
                ChkWarnningReset();
                if (CW.ConfirmUser[CW.Sheet_Vanish].result) goto RePickUp_Stage;
                while (CDO.Is[CDO.StageWork1Vac[(int)isStage]] || CDO.Is[CDO.StageWork2Vac[(int)isStage]]) {
                    CE.On(CE.emsStageVacOn[(int)isStage]);
                }
                CBit.Set(th, CBit.StageSheetOutReq[(int)isStage], false, "UNLODER PICKER STAGE1 SHEET PICK-UP FINISH");
                CBit.Set(th, CBit.ULDPkrUnloding, false, "UNLOADER PICKER MOVING FLOG ON FLOG OFF");
                CBit.Set(th, CBit.ULDPkrUnlodingStage[(int)isStage], false, "UNLOADER PICKER - STAGE" + ((int)isStage + 1).ToString() + "MOVING FLOG OFF");
                goto SheetVanish;
            }
            string strIndex = isStage == eTable.Stage1 ? LOT.Info[T.Stage1].Index.ToString() : LOT.Info[T.Stage2].Index.ToString();
            LogWR_.UldNonContactInfo(strIndex);
            LOT.SendInfo(isStage == eTable.Stage1 ? T.Stage1 : T.Stage2, th);
            LOT.Info[th].EjectStart = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            CBit.Set(th, CBit.StageSheetOutReq[(int)isStage], false, "UNLODER PICKER STAGE" + ((int)isStage + 1).ToString() + " SHEET PICK-UP FINISH");
            if (CMC.Is[CMC.UseULDPkrBeforeCleaner] == (int)eUSE.Use) {
                ULDPkrAirShower(true);
                for (int i = 0; i < CMC.Is[CMC.ULDPkrBarCleanningRepeatCnt]; i++) {
                    string cmds = i == 0 ? "" : "spd=" + CMC.Is[CMC.ULDPkrBarCleanningSpeed].ToString();
                    while (!MoveY(th, CM.pCleaningStart, cmds, "MoveULDPkrYBarCleanningStartPos")) ;
                    while (!MoveZ(th, CM.pCleaningStart, "", "MoveULDPkrZBarCleanningStartPos")) ;
                    cmds = "spd=" + CMC.Is[CMC.ULDPkrBarCleanningSpeed].ToString();
                    while (!MoveY(th, CM.pCleaningEnd, cmds, "MoveULDPkrYBarCleanningEndPos")) ;
                }
            }
            CBit.Set(th, CBit.ULDPkrUnloding, false, "UNLOADER PICKER MOVING FLOG ON FLOG OFF");
            CBit.Set(th, CBit.ULDPkrUnlodingStage[(int)isStage], false, "UNLOADER PICKER - STAGE" + ((int)isStage + 1).ToString() + "MOVING FLOG OFF");
            ULDPkrAirShower(false);
            if (CMC.Is[CMC.UseCleaner] == (int)eUSE.NotUse) {
                while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
                goto procCleanSkip; //clean 작업 skip
            }
            while (!MoveY(th, CM.pPicPlc_Cleaner, "", "MoveULDPkrYCleanerTableSheetPlacePos")) ;
            if (!Place("CleanerTableSheetPlace", true)) {
                while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
                goto SheetVanish;
            }
            CBit.Set(th, CBit.CleanStageInReq, false, "SPINNER TABLE SHEET LOADING CLEANER WORK RUN 진행 명령");
            while (UTIL_.WaitBit(th, CBit.CleanStageExhust, false, "SPINNER TABLE SHEET 픽업 대기")) ;
            LOT.SendInfo(T.Cleaner, th);
        RePickUp_SpinnerTable:
            while (!PickUp("CleanerTableSheetPickUp", CM.pPicPlc_Cleaner)) {
                CW.View(th, CW.PickUpCleanerTableFail);
                ChkWarnning("SPINNER TABLE SHEET PICK-UP FAIL");
                int WarDelayCnt = 0;
                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                while (UTIL_.WaitWarning(th, CW.PickUpCleanerTableFail, "클리너 테이블 언로더 피커 픽업 실패")) {
                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                        if (WaitingTime <= WarDelayCnt) {
                            if (CW.ConfirmUser[CW.PickUpCleanerTableFail].useable) {
                                if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                else {
                                    DEF.SetWarningEvent(eWarResult.No);
                                    UTIL_.DELAY(100);
                                }
                            }
                        }
                        WarDelayCnt++;
                    }
                };
                ChkWarnningReset();
                if (CW.ConfirmUser[CW.PickUpCleanerTableFail].result) goto RePickUp_SpinnerTable;
                while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
                while (CDO.Is[CDO.SPINNER_WORK_VCM]) {
                    CE.On(CE.emsSpinnerTableVacOn);
                }
                CBit.Set(th, CBit.CleanStageExhust, false, "SPINNER SHEET CLEANING WORKED");
                goto SheetVanish;
            }
            LOT.Info[th].EjectStart = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            CBit.Set(th, CBit.CleanStageExhust, false, "SPINNER SHEET CLEANING WORKED");
        procCleanSkip:
            if (CMC.Is[CMC.UseULDPkrAfterCleaner] == (int)eUSE.Use) {
                ULDPkrAirShower(true);
                while (UTIL_.WaitBit(th, CBit.LDPkrLoading, true, "LOADER PICKER MOVING WAIT")) ;
                CBit.Set(th, CBit.ULDPkrUnloding, true, "UNLOADER PICKER MOVING FLOG ON FLOG ON");
                for (int i = 0; i < CMC.Is[CMC.ULDPkrBarCleanedRepeatCnt]; i++) {
                    string cmds = i == 0 ? "" : "spd=" + CMC.Is[CMC.ULDPkrBarCleanningSpeed].ToString();
                    while (!MoveY(th, CM.pCleaningStart, cmds, "MoveULDPkrYBarCleanningStartPos")) ;
                    while (!MoveZ(th, CM.pCleaningStart, "", "MoveULDPkrZBarCleanningStartPos")) ;
                    cmds = "spd=" + CMC.Is[CMC.ULDPkrBarCleanningSpeed].ToString();
                    while (!MoveY(th, CM.pCleaningEnd, cmds, "MoveULDPkrYBarCleanningEndPos")) ;
                }
                while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
                CBit.Set(th, CBit.ULDPkrUnloding, false, "UNLOADER PICKER MOVING FLOG ON FLOG OFF");
            } //바 클린 테이블 작업 완료 후 언로더 피커 크린 작업!
            else {
                while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
            } 
            CBit.Set(th, CBit.ULDStackerEmpty, false, "UNLOADER STACKER SHEET UNLOADING 요청 플러그");
            while (!MoveY(th, CM.pPlc_ULD, "", "MoveULDPkrYULDStackerSheetPlacePos")) ;
            ULDPkrAirShower(false);
            while (UTIL_.WaitBit(th, CBit.ULDStackerEmpty, false, "UNLOADER STACKER UNLOADING 준비 중")) ;
            while (UTIL_.WaitBit(th, CBit.LDPkrLoading, true, "LOADER PICKER MOVING WAIT")) ;
            CBit.Set(th, CBit.ULDPkrUnloding, true, "UNLOADER PICKER MOVING FLOG ON FLOG ON");
            Place("UloaderStackerSheetPlace", false);
            LOT.Info[th].EjectEnd = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

            DateTime start, end;
            if (DateTime.TryParse(LOT.Info[th].EjectStart, out start) && DateTime.TryParse(LOT.Info[th].EjectEnd, out end)) {
                TimeSpan tact = end - start;
                LOT.Info[th].EjectTact = tact.ToString(@"hh\:mm\:ss\.fff");
            }
            else {
                LOT.Info[th].EjectTact = "";
            }
            //TimeSpan ULDTact = DateTime.Parse(LOT.Info[th].EjectEnd) - DateTime.Parse(LOT.Info[th].EjectStart);
            //LOT.Info[th].EjectTact = ULDTact.ToString(@"hh\:mm\:ss\.fff");

            LogWR_.SaveRunProductOut("[" + CInt.Is[CInt.RunningCout].ToString() + "] Product-Out !", "");
            if (CMC.Is[CMC.UseULDPkCleaning] == (int)eUSE.Use) {
                if (CMC.Is[CMC.ULDPkrRepeatCnt] > 0) {
                    C.Cleaner.Brush(true);
                    ULDPkrAirShower(true);
                    for (int n = 0; n < (int)CMC.Is[CMC.ULDPkrRepeatCnt]; n++) {
                        while (!MoveY(th, CM.pULDPkCleaningStart, "", "MoveULDPkrYCleanningStartPos")) ;
                        while (!MoveZ(th, CM.pULDPkCleaningStart, "", "MoveULDPkrYCleanningStartPos")) ;
                        C.Cleaner.Brush(true, false);
                        while (!MoveY(th, CM.pULDPkCleaningEnd, "", "MoveULDPkrYCleanningEndPos")) ;
                    }
                }
                while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
                C.Cleaner.Brush(false, false);
                while (!MoveY(th, CM.pRdy, "", "MoveULDPkrYReadyPos")) ;
            }
            ULDPkrAirShower(false);
        SheetVanish:
            //언로더 피커 진공 on 상태면 에러 진공 off 요청함.
            if (CDO.Is[CDO.ULDPicker_Vacuum1]) {
                CE.On(CE.eULDPkrVacOn);
                goto SheetVanish;
            }
            CBit.Set(th, CBit.ULDPkrUnloding, false, "UNLOADER PICKER MOVING FLOG ON FLOG OFF");
            tStamp.Stop();
            CDbl.Is[CDbl.ULDPkrCycleTime] = tStamp.ElapsedMilliseconds / 1000;
            if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                LOT.Info[th].ST = "-";
            }
            else {
                int ch1Cut = DICING_.Saw[0].Total + DICING_.Saw[0].AddFirst + DICING_.Saw[0].AddLast - DICING_.Saw[0].SkipFirst - DICING_.Saw[0].SkipLast - 1;
                if (DICING_.Saw[0].MutiCutMode) ch1Cut = ((DICING_.Saw[0].Total + DICING_.Saw[0].AddFirst + DICING_.Saw[0].AddLast - DICING_.Saw[0].SkipFirst - DICING_.Saw[0].SkipLast) / 2) - 1;
                int ch2Cut = DICING_.Saw[1].Total + DICING_.Saw[1].AddFirst + DICING_.Saw[1].AddLast - DICING_.Saw[1].SkipFirst - DICING_.Saw[1].SkipLast - 1;
                if (DICING_.Saw[1].MutiCutMode) ch2Cut = ((DICING_.Saw[1].Total + DICING_.Saw[1].AddFirst + DICING_.Saw[1].AddLast - DICING_.Saw[1].SkipFirst - DICING_.Saw[1].SkipLast) / 2) - 1;
                int chipCount = ch1Cut * ch2Cut;
                double stepid = ((CDbl.Is[CDbl.TimeCycle] / chipCount) * 1000) / 60;
                double st = Math.Round(stepid, 4);
                CDbl.Is[CDbl.STTact]    = st;
                LOT.Info[th].ST         = st.ToString();
            }
            LogWR_.WriteBarTact(th);
            LogClass(th, comment, "END");
            return 0;
        } //언로더 피커 SEQ 함수

        public bool PickUp(string comment, int nPos) {
            if (CM.pPicPlc_Cleaner == nPos) {
                if (!CDI.Is[CDI.AI_SPINDLE_WORK_VAC] && C.Cleaner.Result == eRTN.Fail) return false;  // 클리너 실패
            }
            else {
                if (bDRYRUN) {
                    if (CM.pPic_Stage1 == nPos) LOT.Info[T.ULDPicker].Index = LOT.Info[T.Stage1].Index;
                    if (CM.pPic_Stage2 == nPos) LOT.Info[T.ULDPicker].Index = LOT.Info[T.Stage2].Index;
                }
            } //STAGE1 또는 STAGE2에서 픽업
            LogClass(th, comment, "START", true);
        ReCheckingSensor:
            if (CMC.Is[CMC.UsePicUpBeforeSensorChecking] == (int)eUSE.Use) {
                if (CDI.Is[CDI.ULDPicker_Material_Chk1] && !bDRYRUN) {
                    CE.On(CE.emsULDPkrPicUpBeforeCheckingFail);
                    UTIL_.DELAY(100);
                    goto ReCheckingSensor;
                }
            }
            int RetrayCnt = Convert.ToInt32(CMC.Is[CMC.StackerRepeatCount] - 1);
            if (RetrayCnt < 1) RetrayCnt = 1;
            for (int i = 0; i < RetrayCnt; i++) {
                while (!MovePlaceZ(th, "", "MoveULDPkrZStagePicPos", nPos)) ;
                TableVac(nPos, false);
                while (!Vac(true));
                TableBlow(nPos, true);
                string sOffset = "offset=-" + CMC.Is[CMC.ULDPkPickUpOffsetPitch].ToString();
                while (!MovePlaceZ(th, sOffset, "MoveULDPkrZStagePicCheckUpPos", nPos)) ;
                while (!Vac(true));
                CM.OPTION[CM.ULDPkZ].DontStop = true;
                if (CMC.Is[CMC.UseULDPkrAfterCleaner] == (int)eUSE.Use) {
                    while (!MoveZ(th, CM.pCleaningStart, "", "MoveULDPkrZReadyPos")) ;
                }
                else {
                    while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
                }
                //TableBlow(nPos, false);
                CM.OPTION[CM.ULDPkZ].DontStop = false;
                if (CDI.Is[CDI.ULDPicker_Material_Chk1]) break;
                if (bDRYRUN) break;
                while (!MoveZ(th, CM.pCleaningStart, "", "MoveULDPkrZReadyPos")) ;
                TableBlow(nPos, false);
            }
            UTIL_.DELAY(500);
            if (!CDI.Is[CDI.ULDPicker_Material_Chk1] && !bDRYRUN) {
                if (!bMF) {
                    while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
                    LogClass(th, comment, "FAIL", true);
                    CE.On(CE.eULDPkrFilmCheck1Fail);
                    return false;
                }
            }
            if (CM.pPic_Stage1 == nPos || CM.pPic_Stage2 == nPos) {
                LogWR_.SaveLogDetailStageVac(CM.pPic_Stage1 == nPos ? eDetail.Stage1 : eDetail.Stage2, "Unload", CAI.Measure[CM.pPic_Stage1 == nPos ? CAI.STAGE1_WORK_VAC : CAI.STAGE2_WORK_VAC].ToString("N3")); //로그 추가
            }
            CBit.Set(th, CBit.ULDPkrMask, true, "UNLOADER PICKER PIC-UP");
            LogClass(th, comment, "END", true);
            return true;
        } //언로더 피커 픽업 함수

        public bool Place(string comment, bool isCleaner) {
            LogClass(th, comment, "START", true);
            if (isCleaner) {
                while (UTIL_.WaitBit(th, CBit.CleanerTableCleaning, true, "CLEANER TABLE CLEANING WAIT")) ;
                ReCheckSheet:
                if (!CDI.Is[CDI.ULDPicker_Material_Chk1]) {
                    if (!bDRYRUN) {
                        int delayCnt = 0;
                        int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                        CW.View(th, CW.ULDPkr_SheetVanish);
                        while (UTIL_.WaitWarning(th, CW.ULDPkr_SheetVanish, "SHEET 중간에 사라짐"))  {
                            if (eMCStatus == eMachineStatus.AUTO) {
                                if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                    if (WaitingTime <= delayCnt) {
                                        if (CW.ConfirmUser[CW.ULDPkr_SheetVanish].useable) {
                                            DEF.SetWarningEvent(eWarResult.Yes);
                                            UTIL_.DELAY(500);
                                            CE.On(CE.eULDPkrFilmCheck1Fail);
                                            goto ReCheckSheet;
                                        }
                                    }
                                    delayCnt++;
                                }
                            }
                        };
                        if (CW.ConfirmUser[CW.ULDPkr_SheetVanish].result) goto ReCheckSheet;
                        else return false;
                    }
                }
            ReTrayCleanerTable:
                C.Cleaner.Table_Vac(true); // 클리너 테이블에 소재 있는지 확인 하려고
                if (CMC.Is[CMC.UseCleanerTableBarChecking] == (int)eUSE.Use) {
                    if (CDI.Is[CDI.AI_SPINDLE_WORK_VAC] && !bDRYRUN) {
                        int delayCnt = 0;
                        int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                        CW.View(th, CW.CleanerTableBarCheck);
                        while (UTIL_.WaitWarning(th, CW.CleanerTableBarCheck, "클리너 테이블 위에 소재 감지 되어있어 제거 요청함!")) {
                            if (eMCStatus == eMachineStatus.AUTO) {
                                if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                    if (WaitingTime <= delayCnt) {
                                        if (CW.ConfirmUser[CW.CleanerTableBarCheck].useable) {
                                            DEF.SetWarningEvent(eWarResult.Ok);
                                            UTIL_.DELAY(500);
                                        }
                                    }
                                    delayCnt++;
                                }
                            }
                        };
                        goto ReTrayCleanerTable;
                    } //클리너 테이블에 자재 있으면 치우라고 에러 처리!
                }
                C.Cleaner.Table_Vac(false);
                while (!C.Cleaner.MoveSpinnerReady(th, "MoveSpinnerReadyPos")) ;
                while (!C.Cleaner.SpinnerUp(th, "SpinnerTableUp")) ;
                while (!MoveZ(th, CM.pPicPlc_Cleaner, "", "MoveULDPkrZCleanerTableSheetPlacePos")) ;
                C.Cleaner.Table_Vac(true);
            }
            else {
                while (!MoveZ(th, CM.pPlc_ULD, "", "MoveULDPkrZULDStackerSheetPlacePos")) ;
                CDbl.Is[CDbl.TactTimeEnd] = Environment.TickCount; //msec
                CDbl.Is[CDbl.TimeCycle] = Math.Round((CDbl.Is[CDbl.TactTimeEnd] - CDbl.Is[CDbl.TactTimeStart]) / 1000, 1);
                LogWR_.SaveLogDetailOneCycleTime(eDetail.Machine, CDbl.Is[CDbl.TimeCycle]);
                LOT.Info[th].TactTime = DATA_.cMATH.IntToTime((long)CDbl.Is[CDbl.TimeCycle]);
                CDbl.Is[CDbl.TactTimeStart] = Environment.TickCount;
                DEF.IncCount_Output();
            }
            while (!Vac(false));
            if (isCleaner) {
                while (!MoveZ(th, CM.pCleaningStart, "", "MoveULDPkrZBarCleanningStartPos")) ;
            }
            else {
                while (!MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) ;
            }
            CBit.Set(th, CBit.ULDPkrMask, false, "UNLOADER PICKER PLC");
            LogClass(th, comment, "END", true);
            return true;
        } //언로더 피커 플레이스 함수

        #region MODULE
        public void ULDPkrAirShower(bool bFlog) { CDO.Is[CDO.ULD_PKR_AIRSHOWER] = bFlog; }
        
        public bool Vac(bool iFLAG, bool bDelay = true) {
            int nDelay = iFLAG ? (int)CMC.Is[CMC.ULDPkPickUpDelay] : (int)CMC.Is[CMC.ULDPkPlaceDelay];
            CDO.Is[CDO.ULDPicker_Vacuum1] = iFLAG;
            if (iFLAG) {
                if (!MagneticDn(th, "Unloader picker magnetic cycline down")) return false;
            } 
            else {
                if (!MagneticUp(th, "Unloader picker magnetic cycline up")) return false;
            }
            if (bDelay) UTIL_.DELAY(nDelay);
            return true;
        } // 언로더 피커 진공 실행 함수
        public bool MagneticUp(int tn, string comment, bool bDeay = false) {
            if (CMC.Is[CMC.UseULDPkMagneticCylinder] == (int)eUSE.NotUse) return true;
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.ULDPkrUp, CDI.ULDPkrUp, CDI.ULDPkrDn, CDO.ULDPkrUp, CDO.ULDPkrDn, 100, comment)) return false;
            if (bDeay) UTIL_.DELAY(500);
            return true;
        } // vacuum on
        public bool MagneticDn(int tn, string comment) {
            if (CMC.Is[CMC.UseULDPkMagneticCylinder] == (int)eUSE.NotUse) return true;
            if (!ChkRunMode(tn)) return false;
            if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.ULDPkrDn, CDI.ULDPkrDn, CDI.ULDPkrUp, CDO.ULDPkrDn, CDO.ULDPkrUp, 1, comment)) return false;
            return true;
        } // vacuum off 

        public void TableVac(int iPosNum, bool bFLAG)
        {
            if (iPosNum == CM.pPic_Stage1) StageVac((int)eTable.Stage1, bFLAG);
            else if (iPosNum == CM.pPic_Stage2) StageVac((int)eTable.Stage2, bFLAG);
            else C.Cleaner.Table_Vac(bFLAG);
        } // 작업 테이블 진공 실행 함수
        public void TableBlow(int nPos, bool bFLAG)
        {
            if (nPos == CM.pPic_Stage1) StageBlow((int)eTable.Stage1, bFLAG);
            else if (nPos == CM.pPic_Stage2) StageBlow((int)eTable.Stage2, bFLAG);
            else C.Cleaner.Table_Blow(bFLAG);
        } //작업 테이블 진공 파기 함수

        

        public bool MovePlaceZ(int tn, string cmd, string comment, int nPos)
        {
            if (!ChkRunMode(tn)) return false;
            if (cmd == "")
            {
                if (!bBD) {
                    if (CM.pPic_Stage1 == nPos)
                    {
                        if (!INTERLOCK.Check(CE.emsULDPkZNotPicStage1, true)) return false;
                    }
                    else if (CM.pPic_Stage2 == nPos)
                    {
                        if (!INTERLOCK.Check(CE.emsULDPkZNotPicStage2, true)) return false;
                    }
                    else if (CM.pPicPlc_Cleaner == nPos)
                    {
                        if (!INTERLOCK.Check(CE.emsULDPkZNotPicPlcCleaner, true)) return false;
                    }
                }
            }

            stMoveInfo mt = CM.GetMoveInfo(CM.ULDPkZ, nPos); // new stMoveInfo();
            if (bMF) mt.Pos -= 5;

            string sLocation = LogWR_.LogPos(CM.ULDPkZ, mt, "(ClsBASIC)MoveZ_Place");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.ULDPkZ, mt, 0.01, false, true, false, cmd, sLog)) return false;
            return true;
        }
        public bool MoveZ(int tn, int nPos, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;

            if (CM.pPic_Stage1 == nPos)
            {
                if (!INTERLOCK.Check(CE.emsLDStage1Pos, true)) return false;
            }
            if (CM.pPic_Stage2 == nPos)
            {
                if (!INTERLOCK.Check(CE.emsLDStage2Pos, true)) return false;
            }
            if (CM.pPicPlc_Cleaner == nPos)
            {
                if (!INTERLOCK.Check(CE.emsULDPkrNotCleanerPickAndPlace, true)) return false;
            }
            if (CM.pPlc_ULD == nPos)
            {
                if (!INTERLOCK.Check(CE.emsLDPreAlignPos, true)) return false;
            }

            string sLocation = LogWR_.LogPos(CM.ULDPkZ, nPos, "(ClsULDPicker)MoveZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.ULDPkZ, nPos, 0.01, false, false, false, cmd, sLog)) return false;
            return true;
        }

        public bool MoveY(int tn, int nPos, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (CM.STS[CM.ULDPkY].CurrentPosition < CM.DATA[CM.ULDPkY, CM.pCleaningStart].Pos + 1 || CM.STS[CM.ULDPkY].CurrentPosition < CM.DATA[CM.ULDPkY, CM.pULDPkCleaningStart].Pos + 1) {
                if (nPos == CM.pPicPlc_Cleaner) {
                    if (CM.STS[CM.ULDPkZ].CurrentPosition > CM.DATA[CM.ULDPkZ, CM.pCleaningStart].Pos + 1) {
                        CE.On(CE.emsULDPkrYNotMoveCleanerTableZPosDown);
                        return false;
                    }
                }
                if (nPos == CM.pCleaningStart) {
                    if (CM.STS[CM.ULDPkZ].CurrentPosition > CM.DATA[CM.ULDPkZ, CM.pCleaningStart].Pos + 1) {
                        CE.On(CE.emsULDPkrYNotMoveCleanerTableZPosDown);
                        return false;
                    }
                }
                if (nPos == CM.pULDPkCleaningStart) {
                    if (CM.STS[CM.ULDPkZ].CurrentPosition > CM.DATA[CM.ULDPkZ, CM.pULDPkCleaningStart].Pos + 1) {
                        CE.On(CE.emsULDPkrYNotMoveCleanerTableZPosDown);
                        return false;
                    }
                }
            } // 언로더 피커 소재 크리닝 시작 위치 또는 언로더 피커 크리닝 시작 위치면 !
            else {
                if (nPos == CM.pCleaningStart) {
                    if (CM.STS[CM.ULDPkZ].CurrentPosition > CM.DATA[CM.ULDPkZ, CM.pCleaningStart].Pos + 1) {
                        CE.On(CE.emsULDPkrYNotMoveCleanerTableZPosDown);
                        return false;
                    }
                }
                else {
                    if (!INTERLOCK.Check(CE.emsULDPkrZNotReady, true)) return false;
                }
            }
            while (UTIL_.WaitBit(th, CBit.WaitSampleInspectionDoorOpen, true, "SAMPLE INSPECTION CHECKING!! WAIT!!")) ;

            string sLocation = LogWR_.LogPos(CM.ULDPkY, nPos, "(ClsULDPicker)MoveY");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.ULDPkY, nPos, 0.01, false, false, false, cmd, sLog)) return false;
            return true;
        }
        #endregion MOUDLE
    }
}