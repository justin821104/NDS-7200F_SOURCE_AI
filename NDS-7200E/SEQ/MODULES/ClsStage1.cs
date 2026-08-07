using LIB_.DEFINE;
using Object;
using System;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public class CStage1 : CBASIC
    {
        private readonly int th = T.Stage1;

        public int SetCuttingMode = 0;
        public bool SingleWaterBit = false;

        private readonly int isSTAGE = (int)eTable.Stage1;
        public int SelectY = CM.SpindleY1;
        public int SelectZ = CM.SpindleZ1;
        public double OffsetZ = 0;

        public dxyt SawStart;
        public double[] RdyY = new double[2]; //
        public double[] RdyZ = new double[2];
        public double[] SawZ = new double[2];
        public double[] CuttedPitchUp = new double[2];

        int WarningDelayCnt = 0;

        public void RUN() {
            while (true) {
            ReCheck:
                UTIL_.DELAY(10);
                if (gExit) return;
                if (eMCStatus != eMachineStatus.AUTO || (CMC.Is[CMC.SkipStage1] == (int)eUSE.Skip)) {
                    CBit.Set(th, CBit.StageMask[isSTAGE], false);
                    continue;
                }
                LogClass(th, "STAGE1 WORK", "START");
                Stopwatch tStamp = Stopwatch.StartNew();
                if (0 != GetWafer("STAGE1 SHEET LOADING")) goto ReCheck;
                procAlign:
                if (0 != AlignMappingWafer("STAGE1 MAPPING ALIGN")) goto procAlign;
                while (UTIL_.WaitBit(th, CBit.St2DicingRunning, true, "[DUAL DICING] STAGE2 DICING WORKING  WAIT")) ;
                CBit.Set(th, CBit.StageWork[isSTAGE], true, "STAGE1 SHEET DICING WORK START FLOG ON");
            procReAttachInsp:
                if (0 != AttachInsp("STAGE1 SAWING")) goto procReAttachInsp;
                OutWafer("STAGE1 SHEET UNLOADING");
                tStamp.Stop();
                LogClass(th, "STAGE1 WORK [TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");
            }
        } // 스테이즈1 메인 스레드

        private int GetWafer(string comment) {
            LogClass(th, comment, "START");
            ChuckCleanning(th, eTable.Stage1, eChuckClean.Before); // 테이블에 내려 놓기 전에 
            while (!MoveStage(th, eTable.Stage1, CM.pLoadingUnloading, "", "", "MoveStage1LDPos")) ;
            CBit.Set(th, CBit.StageMask[isSTAGE], false);
            CBit.Set(th, CBit.StageSheetInReq[isSTAGE], true, "STRAGE1 SHEET LOADING 요청");
            while (UTIL_.WaitBit(th, CBit.StageSheetInReq[isSTAGE], true, "SHEET 공급 할때 까지 대기")) ;
            if (CMC.Is[CMC.SkipStage1] == (int)eUSE.Skip) return -1;
            LOT.SendInfo(T.LDPicker, th);
            CBit.Set(th, CBit.StageMask[isSTAGE], true, "STAGE1 SHEET LOADING OK");
            LogClass(th, comment, "END");
            return 0;
        } // 쉬트 공급 함수
        public int AlignMappingWafer(string comment) {
            LogClass(th, comment, "START");
            while (UTIL_.WaitBit(th, CBit.Stage2MappingRun, true, "[STAGE1] STAGE2 SHEET MAPPING ALING WAIT")) ;
            CBit.Set(th, CBit.StageMapping[isSTAGE], true, "STAGE1 SEET MAPPING ALIGN RUN FLOG ON");
            while (UTIL_.WaitBit(th, CBit.StageMapping[isSTAGE], true, "STAGE1 SHEET MAPPING ALIGN WAIT")) ;
            LogClass(th, comment, "END");
            return 0;
        } //맵핑 카메라 얼라인 함수
        public int AttachInsp(string comment) {
            LogClass(th, comment, "START");
            if (!bMF || (bMF && !CBit.Is[CBit.St1DicingStart])) ResetDicingAttachCount(eTable.Stage1);
            if (!CheckExposure(true)) return 1;
            CBit.Set(th, CBit.DicingStart[isSTAGE], true); // 작업 테이블1 다이싱 진행
            long lTStart = Environment.TickCount;
            WorkDualDicing(th, isSTAGE, ref SetCuttingMode, ref RdyY, ref RdyZ, ref SawStart, ref CInt.Is[CInt.St1Sp1Cut], ref CInt.Is[CInt.St1Sp2Cut], ref CInt.Is[CInt.St1Sp1CurCut], ref CInt.Is[CInt.St1Sp2CurCut], ref SawZ, ref CuttedPitchUp, ref DEF.SawDir[isSTAGE], ref SingleWaterBit, "DualSaw");
            CDbl.Is[CDbl.St1DicingCycleTime] = (Environment.TickCount - lTStart) / 1000;
            DicingWaterStatus((int)eSpindle.Sp1, false, false);
            WorkEnd(th, isSTAGE);
            LogClass(th, comment, "END");
            return 0;
        } // 다이싱 가공 함수
        private int OutWafer(string comment) { //0=정상, 1=없음
            LogClass(th, comment, "START");
            IniAlgnResult(); //프리 얼라인 보정값 지우기             
            while (!MoveStage(th, eTable.Stage1, CM.pLoadingUnloading, "", "", "MoveStage1ULDPos")) ;
            StageAirWater(eTable.Stage1, false, false);
            if (!CBit.Is[CBit.JobCancel[isSTAGE]]) {
                CBit.Set(th, CBit.Stage1SheetOutReq, true, "STAGE1 SHEET UNLOADING 요청");
                while (UTIL_.WaitBit(th, CBit.Stage1SheetOutReq, true, "STAGE1 SHEET UNLODER PICKER PICK-UP WAIT")) ;
            }
            if (CBit.Is[CBit.JobCancel[isSTAGE]]) {
                CBit.Set(th, CBit.JobCancel[isSTAGE], false, "STAGE1 JOB CANCEL FLOG OFF");
                CW.View(th, CW.JobCancelStage1);
                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                WarningDelayCnt = 0;
                while (UTIL_.WaitWarning(th, CW.JobCancelStage1, "STAGE1 작업 취소 진행")) {
                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                        if (WaitingTime <= WarningDelayCnt) {
                            if (CW.ConfirmUser[CW.JobCancelStage1].useable) {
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
                if (CDO.Is[CDO.STAGE1_WORK1_VCM] || CDO.Is[CDO.STAGE1_WORK2_VCM]) {
                    CE.On(CE.emsStage1JobCancel_StageVacNotOff);
                    UTIL_.DELAY(700);
                    goto ReCheckStageVac;
                }
            }
            ChuckCleanning(th, eTable.Stage1, eChuckClean.After); // 자재 컷팅 완료하여 배출 후에 
            if (!CheckExposure(true)) return 0;
            LogClass(th, comment, "END");
            return 0;
        } // 가공 후 배출 함수
    }
}