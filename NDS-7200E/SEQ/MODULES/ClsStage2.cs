using LIB_.DEFINE;
using Object;
using System;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public class CStage2 : CBASIC
    {
        private readonly int th = T.Stage2;

        public int SetCuttingMode = 0;
        public bool SingleWaterBit = false;

        private readonly int isSTAGE = (int)eTable.Stage2;
        public int SelectY = CM.SpindleY2;
        public int SelectZ = CM.SpindleZ2;
        public double OffsetZ = 0;

        public dxyt SawStart;
        public double[] RdyY = new double[2];
        public double[] RdyZ = new double[2];
        public double[] SawZ = new double[2];
        public double[] CuttedUpPitch = new double[2];

        int WarningDelayCnt = 0;

        public void RUN() {
            while (true) {
            ReCheck:
                UTIL_.DELAY(10);
                if (gExit) return;
                if (eMCStatus != eMachineStatus.AUTO || (CMC.Is[CMC.SkipStage2] == (int)eUSE.Skip)) {
                    CBit.Set(th, CBit.StageMask[isSTAGE], false);
                    continue;
                }
                LogClass(th, "STAGE2 WORK", "START");
                Stopwatch tStamp = Stopwatch.StartNew();
                if (0 != GetWafer("STAGE2 SHEET LOADING")) goto ReCheck;
                procAlign:
                if (0 != AlignMappingWafer("STAGE2 MAPPING ALIGN")) goto procAlign;
                while (UTIL_.WaitBit(th, CBit.St1DicingRunning, true, "[DUAL DICING] STAGE1 DICING SAW 작업 중 대기")) ;
                CBit.Set(th, CBit.StageWork[isSTAGE], true, "STAGE2 SHEET DICING SAW 작업 진행");
            procReAttachInsp:
                if (0 != AttachInsp("STAGE2 SAWING")) goto procReAttachInsp;
                OutWafer("STAGE2 SHEET UNLOADING");
                tStamp.Stop();
                LogClass(th, "STAGE2 WORK [TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");
            }
        } // 스테이즈2 메인 스레드

        private int GetWafer(string comment) {
            LogClass(th, comment, "START");
            ChuckCleanning(th, eTable.Stage2, eChuckClean.Before); // 테이블에 내려 놓기 전에 
            while (!MoveStage(th, eTable.Stage2, CM.pLoadingUnloading, "", "", "MoveStage2LDPos")) ;
            CBit.Set(th, CBit.StageMask[isSTAGE], false);
            CBit.Set(th, CBit.StageSheetInReq[isSTAGE], true, "STAGE2 SHEET 공급 요청");
            while (UTIL_.WaitBit(th, CBit.StageSheetInReq[isSTAGE], true, "SHEET 공급 할때 까지 대기")) ;
            if (CMC.Is[CMC.SkipStage2] == (int)eUSE.Skip) return -1;
            LOT.SendInfo(T.LDPicker, th);
            CBit.Set(th, CBit.StageMask[isSTAGE], true, "작업 테이블2 쉬트 유무 플러그 ON");
            LogClass(th, comment, "END");
            return 0;
        } // 쉬트 공급 함수
        public int AlignMappingWafer(string comment) {
            LogClass(th, comment, "START");
            while (UTIL_.WaitBit(th, CBit.Stage1MappingRun, true, "작업 테이블1 쉬트 맵핑 얼라인 중 대기")) ;
            CBit.Set(th, CBit.StageMapping[isSTAGE], true, "작업 테이블2 쉬트 맴핑 얼라인 진행");
            while (UTIL_.WaitBit(th, CBit.Stage2MappingRun, true, "스테이즈2 맵핑 얼라인 중 대기")) ;
            LogClass(th, comment, "END");
            return 0;
        } //맵핑 카메라 얼라인 함수
        public int AttachInsp(string comment) {
            LogClass(th, comment, "START");
            if (!bMF || (bMF && !CBit.Is[CBit.St2DicingStart])) ResetDicingAttachCount(eTable.Stage2);
            if (!CheckExposure(true)) return 1;
            CBit.Set(th, CBit.DicingStart[isSTAGE], true); // 작업 테이블2 다이싱 진행
            long lTStart = Environment.TickCount;
            WorkDualDicing(th, isSTAGE, ref SetCuttingMode, ref RdyY, ref RdyZ, ref SawStart, ref CInt.Is[CInt.St2Sp1Cut], ref CInt.Is[CInt.St2Sp2Cut], ref CInt.Is[CInt.St2Sp1CurCut], ref CInt.Is[CInt.St2Sp2CurCut], ref SawZ, ref CuttedUpPitch, ref DEF.SawDir[isSTAGE], ref SingleWaterBit, "DualSaw");
            CDbl.Is[CDbl.St2DicingCycleTime] = (Environment.TickCount - lTStart) / 1000;
            DicingWaterStatus((int)eSpindle.Sp2, false, false);
            WorkEnd(th, isSTAGE);
            LogClass(th, comment, "END");
            return 0;
        } // 다이싱 가공 함수    
        private int OutWafer(string comment) { //0=정상, 1=없음
            LogClass(th, comment, "START");
            IniAlgnResult(); //프리 얼라인 보정값 지우기 
            while (!MoveStage(th, eTable.Stage2, CM.pLoadingUnloading, "", "", "MoveStage2ULDPos")) ;
            StageAirWater(eTable.Stage2, false, false);
            if (!CBit.Is[CBit.JobCancel[isSTAGE]]) {
                CBit.Set(th, CBit.Stage2SheetOutReq, true, "작업 테이블2 쉬트 배출 요청");
                while (UTIL_.WaitBit(th, CBit.Stage2SheetOutReq, true, "필름 공급 할때 까지 대기")) ;
            }
            if (CBit.Is[CBit.JobCancel[isSTAGE]]) {
                CBit.Set(th, CBit.JobCancel[isSTAGE], false, "작업 테이블2 작업 취소 플러그 OFF");
                CW.View(th, CW.JobCancelStage2);
                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                WarningDelayCnt = 0;
                while (UTIL_.WaitWarning(th, CW.JobCancelStage2, "STAGE2 작업 취소 진행")) {
                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                        if (WaitingTime <= WarningDelayCnt) {
                            if (CW.ConfirmUser[CW.JobCancelStage2].useable) {
                                if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                else {
                                    DEF.SetWarningEvent(eWarResult.Ok);
                                    UTIL_.DELAY(100);
                                }
                            }
                        }
                        WarningDelayCnt++;
                    }
                };
                CDI.Is[CDI.VtStop] = true;
                UTIL_.DELAY(2000);
            ReCheckStageVac:
                if (CDO.Is[CDO.STAGE2_WORK1_VCM] || CDO.Is[CDO.STAGE2_WORK2_VCM]) {
                    CE.On(CE.emsStage2JobCancel_StageVacNotOff);
                    goto ReCheckStageVac;
                }
            }
            ChuckCleanning(th, eTable.Stage2, eChuckClean.After); // 자재 컷팅 완료하여 배출 후에 
            if (!CheckExposure(false)) return 0;
            LogClass(th, comment, "END");
            return 0;
        } // 가공 후 배출 함수
    }
}