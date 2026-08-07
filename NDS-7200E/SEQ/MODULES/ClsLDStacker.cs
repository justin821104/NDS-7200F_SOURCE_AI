using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public class CLDStacker : CBASIC
    {
        private readonly int th = T.LDStacker;
        private Stopwatch tStamp;
        int ReCheckBarLoading = 0;

        public void RUN() {
            while (true) {
            DrayRun:
                if (gExit) return;
                UTIL_.DELAY(10);
                if (eMCStatus != eMachineStatus.AUTO) continue;
                ReCheckBarLoading = 0;
            ReChecking:
                while (UTIL_.WaitBit(th, CBit.LoadingStop, true, "SHEET LOADING STOP")) ; 
                LogClass(th, "LOADING STACKER SHEET LOADING", "START");
                tStamp = Stopwatch.StartNew();
                if (0 != ChkBar("SheetChecking")) goto ReChecking; // 자재 유무 확인
                if (0 != PrepareFilm("SheetLoading")) goto ReChecking; // 자재 투입
                tStamp.Stop();
                CDbl.Is[CDbl.LDStackerCycleTime] = tStamp.ElapsedMilliseconds / 1000;
                if (!bDRYRUN) {
                    if (!CDI.Is[CDI.LDStecker_Top]) {
                        ReCheckBarLoading++;
                        if (ReCheckBarLoading > 2) {
                            CW.View(th, CW.ReCheckLoadingBar);
                            int WarDelayCnt = 0;
                            int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                            while (UTIL_.WaitWarning(th, CW.ReCheckLoadingBar, "스태커 상부 바 감지 못했는데 로더 픽업 진행 확인")) {
                                if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                    if (WaitingTime <= WarDelayCnt) {
                                        if (CW.ConfirmUser[CW.ReCheckLoadingBar].useable) {
                                            DEF.SetWarningEvent(eWarResult.Ok);
                                            UTIL_.DELAY(100);
                                        }
                                    }
                                }
                                WarDelayCnt++;
                            };
                            goto DrayRun;
                        }
                        goto ReChecking; // TOP 센서 감지 못함 다시 진행!!
                    }//TOP 센서 감지 하고 있나 확인 후 진행 
                }
                SendFilm("SHEET PICK-UP READY"); // 자재 픽업 대기
                LogClass(th, "LOADING STACKER SHEET LOADING [TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");
                if (CBit.Check(CBit.OneCycleRun)) {
                    CBit.Set(th, CBit.LoadingStop, true);
                } //블레이드 변경 했으면 더이상 투입 안함
            }
        } //로더 스태커 메인 스레드

        public int ChkBar(string comment) {
            LogClass(th, comment, "START", true);
            if (bDRYRUN) {
                //GoSheetSupply("NOT SHEET SUPPLY REQUEST");
                UTIL_.DELAY(1000);
                LogClass(th, comment, "END", true);
                return 0;
            }
        ReCheckBark:
            int rtn = SheetLoadingChecking(th, "LOADER SHEET CHECK DOWN"); //0 : 정상 1:쉬트 감지 위치까지 보냈는데 센서 확인 못함  2: 정지버튼 3:타임 아웃 
            if (bMF) CStr.Is[CStr.ManualCycleRunMeesge] = "SHEET CHECK LOCATION";
            if (1 == rtn) {
                if (bMF) {
                    CStr.Is[CStr.ManualCycleRunMeesge] = "NOT SHEET";
                    return -1;
                }
                if (CBit.Is[CBit.LoadingStop]) return -1;
                double moveposition = CM.DATA[CM.LDStacker, CM.pBtmChecking].Pos;
                if ((CM.STS[CM.LDStacker].CurrentPosition > moveposition) || WRAP_.INPUT(CDI.LDStecker_BTM)) goto ReCheckBark; // 로더 스펙 제품 찾는 작업중 에러에 의한 재시작루틴 
                GoSheetSupply("NOT SHEET SUPPLY REQUEST");
                goto ReCheckBark;
            }
            if (0 != rtn) {
                UTIL_.DELAY(500);
                goto ReCheckBark;
            }
            UTIL_.DELAY(100);
            LogClass(th, comment, "END", true);
            return 0;
        }
        public int PrepareFilm(string comment) {
            LogClass(th, comment, "START", true);
            if (bDRYRUN) {
                UTIL_.DELAY(500);
                LogClass(th, comment, "END", true);
                return 0;
            }

            int ReCnt = 0;
        ProcEmpty:
            while (true) {
                int rtn = SheetLoadingTop(th, "LOADER STACKER SHEET LOADING"); //0:정상 1:로딩 감지 위치까지 이송했는데 쉬트 감지 못함(쉬트 없음) 2:정지버튼 3:구동시간 오버(타임오버) 4:+리미트 감지
                if (bMF) CStr.Is[CStr.ManualCycleRunMeesge] = "SHEET LOADING POSITION MOVING";
                if (0 == rtn) {
                    CStr.Is[CStr.ManualCycleRunMeesge] = "LOADER SHEET LOADING SUCCESS";
                    break;
                }
                else if (1 == rtn) {
                    if (bMF) {
                        CStr.Is[CStr.ManualCycleRunMeesge] = "NOT SHEET";
                        return -1;
                    }
                    if (!WRAP_.INPUT(CDI.LDStecker_Top)) {
                        if (CMC.Is[CMC.StackerRepeatCount] <= ReCnt) {
                            CE.On(CE.eLDStacker_TopCheckFail);
                            return -1;
                        }
                        ReCnt += 1;
                        goto ProcEmpty;
                    } //혹시 몰라 한번 더 확인
                    goto ProcEmpty;
                }
            }
            if (!SheetLoading("SHEET 높이 맞추도록 내렸다 올림")) {
                if (bMF) {
                    CStr.Is[CStr.ManualCycleRunMeesge] = "NOT SHEET";
                    return -1;
                }
                goto ProcEmpty;
            }
            if (bMF) CStr.Is[CStr.ManualCycleRunMeesge] = "SHEET LOADING POSITION 정렬";
            if (!WRAP_.INPUT(CDI.LDStecker_Top)) {
                if (CMC.Is[CMC.StackerRepeatCount] <= ReCnt) {
                    if (bMF) return -1;
                    CE.On(CE.eLDStacker_TopCheckFail);
                    return -1;
                }
                ReCnt += 1;
                goto ProcEmpty;
            } //혹시 몰라 한번 더 확인
            LogClass(th, comment, "END", true);
            return 0;
        } // 로더 스태커 필름 투입 SEQ 함수

        private int SendFilm(string comment) {
            LogClass(th, comment, "START");
            DEF.IncCount_Input(th);
            //LOT.Info[T.LDPicker].Index = LOT.Info[th].Index;
            CBit.Set(th, CBit.LDStackerMask, true, "STACKER SHEET SUPPLY");
            while (UTIL_.WaitBit(th, CBit.LDStackerMask, true, "SHEET WAITING FOR PICK-UP")) {
                if (CBit.Is[CBit.LDPkrMask] && CBit.Is[CBit.OneCycleRun]) {
                    CBit.Set(th, CBit.LDStackerMask, false);
                    LogClass(th, comment, "END");
                    return 0;
                }
            }
            LogClass(th, comment, "END");
            return 0;
        } // 스태커 필름 로딩 후 로더 피커 잡아 갈때까지 대기하는 함수

        private int GoSheetSupply(string comment) {
            LogClass(th, comment, "START");
            while (!MoveZ(th, CM.pRdy, "", "MoveLDStackerZReadyPos(SheetSupplyDown)")) ;
            CInt.Is[CInt.LDStackerWarnning] = 0;
            CBit.Set(th, CBit.LDStackerSupply, true, "NO LD STACKER SHEETS");
            CBit.Set(th, CBit.LDStackerNoProduct, true, CBit.DisLoaderStackerSupply, true);
            int delayCnt = 0;
            int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
            while (UTIL_.WaitBit(th, CBit.LDStackerSupply, true, "LOADING STACKER SHEET WAITING FOR SUPPLY")) {
                if (eMCStatus == eMachineStatus.AUTO) {
                    UTIL_.DELAY(100);
                    if (CInt.Is[CInt.LDStackerWarnning] > 600 && CBit.Is[CBit.DisLoaderStackerSupply]) {
                        CW.View(th, CW.LoadStack_Empty);
                        ChkWarnning("Loading Stack Sheet Empty !");
                        while (UTIL_.WaitWarning(th, CW.LoadStack_Empty, "로더 바 공급 대기")) {
                            if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                if (WaitingTime <= delayCnt) {
                                    if (CW.ConfirmUser[CW.LoadStack_Empty].useable) {
                                        if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                        else {
                                            DEF.SetWarningEvent(eWarResult.Ok);
                                            CBit.Is[CBit.LDStackerSupply] = false;
                                            CDI.Is[CDI.VtStop] = true;
                                            UTIL_.DELAY(100);
                                        }
                                    }
                                }
                                delayCnt++;
                            }
                        };
                        ChkWarnningReset();
                        CBit.Set(th, CBit.DisLoaderStackerSupply, false);
                    }
                    if (CBit.Is[CBit.DisLoaderStackerSupply]) CInt.Is[CInt.LDStackerWarnning]++;
                    // 설비 안에 더 이상 구동 할 거 없으면 n초 기다렸다가 idle로 변경!!!
                }
            }
            CBit.Set(th, CBit.DisLoaderStackerStop, false);
            UTIL_.DELAY(1000);
            LogClass(th, comment, "END");
            return 0;
        } //로더 스태커 쉬트 없어서 투입 명령 주고 투입 할때까지 대기 하는 함수

        public int SheetLoadingChecking(int tn, string comment) {
            LogClass(tn, comment, "START");
            int cnt = 0;
            double dPos = 0, dSpd = 0, dAcc = 0, dDcc = 0;
            int dTm = 0;
            CM.GetMoveInfoRaw(CM.LDStacker, CM.pBtmChecking, ref dPos, ref dSpd, ref dAcc, ref dDcc, ref dTm);
            if (WRAP_.INPUT(CDI.LDStecker_BTM)) {
                UTIL_.DELAY(500);
                LogClass(tn, comment, "END");
                return 0;
            }
            LAB_.StartMove(CM.LDStacker, dPos, dSpd, true);
            LogWR_.DebugPrint("STACKER DOWN " + dPos.ToString(), DebugLDStacker);
            while (CM.STS[CM.LDStacker].bBusy) {
                UTIL_.DELAY(1);
                cnt++;
                if (CBit.Is[CBit.PushStop]) {
                    LAB_.SStop(CM.LDStacker, comment + "->StopSwitchClick");
                    LogWR_.DebugPrint("STACKER DOWN PushStop", DebugLDStacker);
                    return 2;
                }
                if (CM.STS[CM.LDStacker].bAlram) {
                    LAB_.SStop(CM.LDStacker, comment + "->LoaderStackerZAlarm");
                    CE.OnErrMotion(CM.LDStacker, CE.eALARM);
                    return 3;
                }
                if (WRAP_.INPUT(CDI.LDStecker_BTM)) {
                    LAB_.SStop(CM.LDStacker, comment + "->BottomSenserDetect");
                    LogWR_.DebugPrint("STACKER DOWN BtmSensing1", DebugLDStacker);
                    UTIL_.DELAY(500);
                    LogClass(tn, comment, "END");
                    return 0;
                }
            }
            if (CM.STS[CM.LDStacker].bAlram) {
                LAB_.SStop(CM.LDStacker, comment + "->LoaderStackerZAlarm");
                CE.OnErrMotion(CM.LDStacker, CE.eALARM);
                return 3;
            }
            if (WRAP_.INPUT(CDI.LDStecker_BTM)) {
                LogWR_.DebugPrint("STACKER DOWN BtmSensing2", DebugLDStacker);
                UTIL_.DELAY(500);
                LogClass(tn, comment, "END");
                return 0;
            }
            return 1;
        }
        public int SheetLoadingTop(int tn, string comment) {
            if (!INTERLOCK.Check(CE.emsLDStckerNotLoading, true)) return -1;
            LogClass(tn, comment, "START");

            int cnt = 0;
            double dPos = 0, dSpd = 0, dAcc = 0, dDcc = 0;
            int iTm = 0;
            CM.GetMoveInfoRaw(CM.LDStacker, CM.pTopChecking, ref dPos, ref dSpd, ref dAcc, ref dDcc, ref iTm);
            if (WRAP_.INPUT(CDI.LDStecker_Top)) {
                LogClass(tn, comment, "END");
                return 0;
            } //쉬트 투입 위치 (정상)
            LAB_.StartMove(CM.LDStacker, dPos, dSpd, true);
            LogWR_.DebugPrint("STACKER UP " + dPos.ToString(), DebugLDStacker);
            while (CM.STS[CM.LDStacker].bBusy) {
                UTIL_.DELAY(1);
                cnt++;
                if (CM.STS[CM.LDStacker].bSensorCW) {
                    LAB_.SStop(CM.LDStacker, comment + "->CwLimitSensorDetect");
                    LogWR_.DebugPrint("STACKER UP CwSensing", DebugLDStacker);
                    return 4;
                }  //리미트 센서 감지
                if (CBit.Is[CBit.PushStop]) {
                    LAB_.SStop(CM.LDStacker, comment + "->StopSwitchClick");
                    LogWR_.DebugPrint("STACKER UP PushStop", DebugLDStacker);
                    return 2;
                } // 정지 스위치 눌림.
                if (WRAP_.INPUT(CDI.LDStecker_Top)) {
                    LAB_.SStop(CM.LDStacker, comment + "->TopSensorDetect");
                    LogWR_.DebugPrint("STACKER UP TopSensing1", DebugLDStacker);
                    LogClass(tn, comment, "END");
                    return 0;
                } //쉬트 투입 위치 (정상)
            }
            UTIL_.DELAY(500);
            if (WRAP_.INPUT(CDI.LDStecker_Top)) {
                LogClass(tn, comment, "END");
                LogWR_.DebugPrint("STACKER UP TopSensing2", DebugLDStacker);
                return 0;
            }
            LogWR_.DebugPrint("STACKER UP CHECK FAIL", DebugLDStacker);
            return 1; // 쉬트 없음.
        }
        public bool SheetLoading(string comment)
        {
            if (!INTERLOCK.Check(CE.emsLDStckerNotLoading, true)) return false;

            double dPos = LAB_.GetActPos(CM.LDStacker) - 5;
            LAB_.StartMove(CM.LDStacker, dPos, 5, true);
            while (CM.STS[CM.LDStacker].bBusy) UTIL_.DELAY(1);
            UTIL_.DELAY(100);
            LAB_.StartMove(CM.LDStacker, CM.DATA[CM.LDStacker, CM.pTopChecking].Pos, 1, true);
            LogWR_.DebugPrint("STACKER LOADING " + dPos.ToString(), DebugLDStacker);
            while (CM.STS[CM.LDStacker].bBusy)
            {
                if (WRAP_.INPUT(CDI.LDStecker_Top))
                {
                    LAB_.SStop(CM.LDStacker, comment + "->TopSensorDetect");
                    LogWR_.DebugPrint("STACKER LOADING TopSensing", DebugLDStacker);
                    return true; //쉬트 로딩 센서 감지됨
                }
                UTIL_.DELAY(1);
            }
            LogWR_.DebugPrint("STACKER LOADING Fail", DebugLDStacker);
            return false; //쉬트 로딩 센서 감지 못함   
        }

        #region MODULE
        public bool MoveZ(int tn, int p, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;

            string sLocation = LogWR_.LogPos(CM.LDStacker, p, "(ClsLDPicker)MoveZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.LDStacker, p, 0.05, false, false, false, cmd, sLog)) return false;
            return true;
        }
        public bool MoveZ(int tn, double pos, double addPitch, string commnet)
        {
            if (!ChkRunMode(tn)) return false;

            LAB_.StartMove(CM.LDStacker, pos + addPitch, 10, true, 100);
            while (CM.STS[CM.LDStacker].bBusy) UTIL_.DELAY(1);
            return true;
        }
        #endregion MOUDLE
    }
}