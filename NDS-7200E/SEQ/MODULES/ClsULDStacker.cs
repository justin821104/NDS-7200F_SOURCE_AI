using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public class CULDStacker : CBASIC
    {
        private readonly int th = T.ULDStacker;
        private Stopwatch tStamp;

        public void RUN()
        {
            while (true)
            {
            DrayRun:
                if (gExit) return;
                UTIL_.DELAY(10);
                if (eMCStatus != eMachineStatus.AUTO) continue;
                if (bDRYRUN) {
                    CBit.Set(th, CBit.ULDStackerEmpty, true, "[DRAY-RUN] UNLOADER STACKER SHEET REMOVE REQUEST");
                    while (UTIL_.WaitBit(th, CBit.ULDStackerEmpty, true, "SHEET 가져다 놓을 때까지 대기")) ;
                    LOT.SendInfo(T.ULDPicker, th);
                    //드라이-런 샘플링 검사 체크
                    if (CMD.Is[CMD.SampleInspectionCnt] > 0) {
                        if (CMD.Is[CMD.SampleInspectionCnt] <= CInt.Is[CInt.SampleInspectionCnt]) {
                            CInt.Is[CInt.SampleInspectionCnt] = 0;
                            CBit.Set(th, CBit.DisSampleInspection, true);
                            UTIL_.DELAY(100);
                            CBit.Set(th, CBit.SampleInspectionView, true, "SAMPLE INPECTION VIEW 활성화 화면 ON");
                        }
                        else {
                            if (!CBit.Is[CBit.SampleInspectionView]) {
                                if (!bMF) CInt.Is[CInt.SampleInspectionCnt] += 1;
                            }
                        }
                    } //
                    else {
                        CBit.Set(th, CBit.SampleInspectionView, false, "SAMPLE INPECTION VIEW 활성화 화면 OFF");
                        CInt.Is[CInt.SampleInspectionCnt] = 0;
                        UTIL_.DELAY(500);
                    }
                    goto DrayRun;
                }
                LogClass(th, "UNLOADING STACKER SHEET UNLOADING", "START");
                tStamp = Stopwatch.StartNew();
                PrepareSheet("SheetUnloadingStanby"); // 자재 배출
                tStamp.Stop();
                CDbl.Is[CDbl.ULDStackerCycleTime] = tStamp.ElapsedMilliseconds / 1000;
                ReceiveSheet("SheetUnloading"); // 자재 PLACE 대기
                LogClass(th, "UNLOADING STACKER SHEET UNLOADING [TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "START");
            }
        } //언로더 스태커 메인 스레드

        public int PrepareSheet(string comment) {
            LogClass(th, comment, "START", true);
        ProcFull:
            while (true) {
                int rtn = SheetTop(th, "STACKER UNLOADING SENSOR POSITION까지 올림");
                if (0 == rtn) {
                    CStr.Is[CStr.ManualCycleRunMeesge] = "UNLOADER SHEET UNLOADING POSITION로 이송";
                    break;
                }
                else {
                    if (bMF) {
                        CStr.Is[CStr.ManualCycleRunMeesge] = "SHEET 정상 배출 안됨.";
                        return -1;
                    }
                    goto ProcFull;
                }
            }
            UTIL_.DELAY(500);
            while (!SheetUnloading(th, "SHEET 높이 맞추도록 살작 내렸다 올림")) UTIL_.DELAY(1);
            if (bMF) CStr.Is[CStr.ManualCycleRunMeesge] = "UNLOADER SHET UNLOADING POSITION 정렬";
            if (LAB_.GetActPos(CM.ULDStacker) <= CM.DATA[CM.ULDStacker, CM.pRdy].Pos) {
                if (bMF) {
                    CStr.Is[CStr.ManualCycleRunMeesge] = "SHEET FULL 배출 요청 !";
                    return -1;
                }
                GoSheetSupply("UNLOADER STACKER 가득참 쉬트 배출");
                goto ProcFull;
            }

            if (CMD.Is[CMD.SampleInspectionCnt] > 0) {
                if (CMD.Is[CMD.SampleInspectionCnt] <= CInt.Is[CInt.SampleInspectionCnt]) {
                    CInt.Is[CInt.SampleInspectionCnt] = 0;
                    CBit.Set(th, CBit.DisSampleInspection, true);
                    UTIL_.DELAY(100);
                    CBit.Set(th, CBit.SampleInspectionView, true, "SAMPLE INPECTION VIEW 활성화 화면 ON");
                }
                else {
                    if (!CBit.Is[CBit.SampleInspectionView]) {
                        if (!bMF) CInt.Is[CInt.SampleInspectionCnt] += 1;
                    }
                }
            } //
            else {
                CBit.Set(th, CBit.SampleInspectionView, false, "SAMPLE INPECTION VIEW 활성화 화면 OFF");
                CInt.Is[CInt.SampleInspectionCnt] = 0;
            }
            LogClass(th, comment, "END", true);
            return 0;
        }// 언로더 스태커 필름 배출 SEQ 함수

        private int ReceiveSheet(string comment) {
            LogClass(th, comment, "START", true);
            CBit.Set(th, CBit.ULDStackerEmpty, true, "UNLOADER STACKER SHEET REMOVE REQUEST");
            while (UTIL_.WaitBit(th, CBit.ULDStackerEmpty, true, "SHEET 가져다 놓을 때까지 대기")) ;
            LOT.SendInfo(T.ULDPicker, th);
            LogClass(th, comment, "END", true);
            return 0;
        } // 스태커 필름 언로딩 준비 완료 상태 함수 - 언로더 피커 쉬트 언로딩 할때까지 대기하는 함수

        private int GoSheetSupply(string comment) {
            LogClass(th, comment, "START");
            while (!MoveZ(th, CM.pRdy, "", "MoveULDStackerReadyPos")) ;
            int delayCnt = 0;
            int waitTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
            CBit.Set(th, CBit.ULDStackerSupply, true, "FULL ULD STACKER SHEETS");
            while (UTIL_.WaitBit(th, CBit.ULDStackerSupply, true, "")) { 
                if (eMCStatus == eMachineStatus.AUTO) {
                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                        if (waitTime <= delayCnt) {
                            if (!CheckSawing()) {
                                if (CBit.Is[CBit.ULDStackerSupply]) {
                                    CBit.Is[CBit.ULDStackerSupply] = false;
                                    CDI.Is[CDI.VtStop] = true;
                                    UTIL_.DELAY(100);
                                }
                            } //다이싱 중이거나 콘텍 중이면 잠시 대기!!
                        }
                        else delayCnt++;
                    }
                }
            };
            LogClass(th, comment, "END");
            return 0;
        } //언로더 스태커 쉬트 FULL 이라 배출 명령 주고 배출 할때까지 대기 하는 함수

        public int SheetChecking(int tn, string comment)
        {
            if (bDRYRUN) return 0;
            LogClass(tn, comment, "START");

            int cnt = 0;
            double dPos = 0, dSpd = 0, dAcc = 0, dDcc = 0;
            int iTm = 0;
            CM.GetMoveInfoRaw(CM.ULDStacker, CM.pBtmChecking, ref dPos, ref dSpd, ref dAcc, ref dDcc, ref iTm);
            if (WRAP_.INPUT(CDI.ULDStecker_BTM))
            {
                LogClass(tn, comment, "END");
                return 0;
            }
            LAB_.StartMove(CM.ULDStacker, dPos, dSpd, true, 77);
            while (CM.STS[CM.ULDStacker].bBusy)
            {
                UTIL_.DELAY(1);
                if (CBit.Is[CBit.PushStop])
                {
                    LAB_.SStop(CM.ULDStacker, comment + "->StopSwitchClick");
                    return 2;
                }
                if (cnt > 10000)
                {
                    LAB_.SStop(CM.ULDStacker, comment + "->TimeOverError");
                    CE.On(CE.eULDStacker_BtmCheckTimeOver);
                    return 3;
                }
                if (WRAP_.INPUT(CDI.ULDStecker_BTM))
                {
                    LAB_.SStop(CM.ULDStacker, comment + "->BottomSesnorDetect");
                    LogClass(tn, comment, "END");
                    return 0;
                }
            }
            return 1;
        }

        public int SheetTop(int tn, string comment)
        {
            if (!INTERLOCK.Check(CE.emsULDStckerNotUnloading, true)) return -1;
            LogClass(tn, comment, "START");

            bool SlowCheck = false;
            int cnt = 0;
            double dPos = 0, dSpd = 0, dAcc = 0, dDcc = 0;
            int iTm = 0;
            if (WRAP_.INPUT(CDI.ULDStecker_TOP)) { //TOP 센서 감지 하고 있으면 언로더 스태커 다운! 
                CAXM.AxmMoveEStop(CM.ULDStacker);
                UTIL_.DELAY(100);
                CM.GetMoveInfoRaw(CM.ULDStacker, CM.pBtmChecking, ref dPos, ref dSpd, ref dAcc, ref dDcc, ref iTm);
                dSpd = 10;
                LAB_.StartMove(CM.ULDStacker, dPos, dSpd, true, 77);
                while (CM.STS[CM.ULDStacker].bBusy)
                {
                    UTIL_.DELAY(1);
                    cnt++;
                    if (CM.STS[CM.ULDStacker].bSensorCCW)
                    {
                        LAB_.SStop(CM.ULDStacker, comment + "->UldStackerCcwLimitDetect");
                        return 4;
                    }  //리미트 센서 감지
                    if (CBit.Is[CBit.PushStop])
                    {
                        LAB_.SStop(CM.ULDStacker, comment + "->StopSwitchClick");
                        return 2;
                    } // 정지 스위치 눌림.
                    if (cnt > 10000)
                    {
                        LAB_.SStop(CM.ULDStacker, comment + "->TimeOverError");
                        CE.On(CE.eULDStacker_TopCheckTimeOver);
                        return 3;
                    } // 10초 경과 타임 오버

                    if (!WRAP_.INPUT(CDI.ULDStecker_TOP))
                    {
                        LAB_.SStop(CM.ULDStacker, comment + "->TopSensorNotDetect", true);
                        SlowCheck = true;
                        break;
                    } // 쉬트 배출 위치 (정상)
                }
            } // 쉬트 배출 위치 (정상)
            CAXM.AxmMoveEStop(CM.ULDStacker);
            UTIL_.DELAY(100);
            CM.GetMoveInfoRaw(CM.ULDStacker, CM.pTopChecking, ref dPos, ref dSpd, ref dAcc, ref dDcc, ref iTm);
            if (SlowCheck) dSpd = 5;
            LAB_.StartMove(CM.ULDStacker, dPos, dSpd, true, 77);
            cnt = 0;
            while (CM.STS[CM.ULDStacker].bBusy) {
                UTIL_.DELAY(1);
                cnt++;
                if (CM.STS[CM.ULDStacker].bSensorCW) {
                    LAB_.SStop(CM.ULDStacker, comment + "->UldStackerCwLimitDetect");
                    return 5;
                }  //리미트 센서 감지
                if (CBit.Is[CBit.PushStop]) {
                    LAB_.SStop(CM.ULDStacker, comment + "->StopSwitchClick");
                    return 2;
                } // 정지 스위치 눌림.
                if (cnt > 10000) {
                    LAB_.SStop(CM.ULDStacker, comment + "->TimeOverError");
                    CE.On(CE.eULDStacker_MoveTimeOver);
                    return 3;
                } // 10초 경과 타임 오버

                if (WRAP_.INPUT(CDI.ULDStecker_TOP)) {
                    LAB_.EStop(CM.ULDStacker, comment + "->TopSensorDetect");
                    LogClass(tn, comment, "END");
                    return 0;
                } // 쉬트 배출 위치 (정상)
            }
            if (WRAP_.INPUT(CDI.ULDStecker_TOP)) return 0;

            int delayCnt = 0;
            int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
            CW.View(th, CW.ULDStackerDonwUpFail);
            while (UTIL_.WaitWarning(th, CW.ULDStackerDonwUpFail, "언로더 스태커 구동 실패")) {
                if (eMCStatus == eMachineStatus.AUTO) {
                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                        if (WaitingTime <= delayCnt) {
                            if (CW.ConfirmUser[CW.ULDStackerDonwUpFail].useable) {
                                DEF.SetWarningEvent(eWarResult.Ok);
                                UTIL_.DELAY(500);
                                CE.On(CE.eULDStacker_TopCheckTimeOver);
                            }
                        }
                        delayCnt++;
                    }
                }
            }
            return 1; // 1; // 쉬트 배출 위치 (센서 감지 못함.)
        }
        public bool SheetUnloading(int tn, string comment)
        {
            if (bDRYRUN) return true;
            LogClass(tn, comment, "START");

            int nCnt = 0;
        ReMove:
            double dPos = LAB_.GetActPos(CM.ULDStacker) - 5;
            if (!WRAP_.INPUT(CDI.ULDStecker_TOP)) return true;
            LAB_.MovePos(CM.ULDStacker, dPos, 10, 10 * 7, 10 * 7);
            UTIL_.DELAY(100);
            while (CM.STS[CM.ULDStacker].bBusy) UTIL_.DELAY(10);
            if (WRAP_.INPUT(CDI.ULDStecker_TOP))
            {
                if (nCnt > 0)
                {
                    nCnt++;
                    goto ReMove;
                }
            }
            LogClass(tn, comment, "END");
            return true;
        }

        #region MODULE
        public bool MoveZ(int tn, int nPos, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;

            string sLocation = LogWR_.LogPos(CM.ULDStacker, nPos, "(ClsULDStacker)MoveZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.ULDStacker, nPos, 0.05, false, false, false, cmd, sLog)) return false;
            return true;
        }
        #endregion MOUDLE
    }
}