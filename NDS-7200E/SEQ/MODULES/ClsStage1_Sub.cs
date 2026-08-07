using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System;

namespace NDS_7200E.SEQ
{
    public class CStage1_Sub : CBASIC
    {
        private readonly int th = T.Stage1Sub;
        public const int nSTAGE = (int)eTable.Stage1;
        public double dMovePos = 0;
        public double[] SawContiX = new double[252];
        public double[] SawContiZ1 = new double[252];
        public double[] SawContiZ2 = new double[252];
        public double SawingSpd = 0;
        public string Z1ContiPos = "";
        public string Z2ContiPos = "";
        public string CutMode = "";
        public double StagePos = 0;
        public double Z1SAWPOS = 0;
        public double Z2SAWPOS = 0;

        public void RUN() {
            mSTEP[th] = 0;
            while (true) {
                UTIL_.DELAY(2);
                if (gExit) return;
                if (CBit.Is[CBit.St1DicingCycleRun]) {
                    Setting_CycleStop(C.Stage1.SetCuttingMode, true);
                    SawingSpd = CDbl.Is[CDbl.St1SawSpd];
                    if (bDressingMode) SawingSpd = CDbl.Is[CDbl.DressingSpd] <= 0 ? CDbl.Is[CDbl.St1SawSpd] : CDbl.Is[CDbl.DressingSpd];
                    DualDicing();
                }
            }
        }

        public void ClearContiBuffer() {
            for (int n = 0; n < SawContiX.Length; n++) {
                SawContiX[n] = 0;
                SawContiZ1[n] = 0;
                SawContiZ2[n] = 0;
            }
        }
        public void DualDicing() {
            while (CBit.Is[CBit.St1DicingCycleRun]) {
                if (CBit.Is[CBit.St1DirectSpindleUp]) {
                    if (bMF) CBit.Set(th, CBit.St1DirectSpindleUp, false); 
                    Setting_CycleStop(C.Stage1.SetCuttingMode, false);
                    UTIL_.DELAY(100);
                    mSTEP[th] = 0;
                    CBit.Set(th, CBit.St1DicingCycleRun, false);
                    CAXM.AxmMoveEStop(CM.SpindleY1);
                    CAXM.AxmMoveEStop(CM.SpindleZ1);
                    CAXM.AxmMoveEStop(CM.SpindleY2);
                    CAXM.AxmMoveEStop(CM.SpindleZ2);
                    CAXM.AxmMoveEStop(CM.TableT1);
                    CAXM.AxmMoveEStop(CM.TableX1);
                    UTIL_.DELAY(700);
                    LAB_.DirectStartMove(CM.SpindleZ1, 0, 100, "(ClsStage1_Sub)DualDicing_St1DirectSpindleUp", true);
                    LAB_.DirectStartMove(CM.SpindleZ2, 0, 100, "(ClsStage1_Sub)DualDicing_St1DirectSpindleUp", true);
                    return;
                }
                switch (mSTEP[th]) {
                    case 0:
                        CDO.Is[CDO.StageWaterCurtain[(int)eTable.Stage1]] = true;
                        ClearContiBuffer();
                        int[] sSawingAxis = { CM.TableX1, CM.TableT1, CM.SpindleY1, CM.SpindleY2, CM.SpindleZ1, CM.SpindleZ2 };
                        double[] sSawPos = { C.Stage1.SawStart.x, C.Stage1.SawStart.t, C.Stage1.RdyY[0], C.Stage1.RdyY[1], C.Stage1.RdyZ[0], C.Stage1.RdyZ[1] };
                        double[] sSawingSpd = { 600, 200, 200, 200, 150, 150 };
                        bool ChkXPos = Math.Abs(LAB_.GetActPos(sSawingAxis[0]) - sSawPos[0]) > 0.05 ? false : true;
                        bool ChkTPos = Math.Abs(LAB_.GetActPos(sSawingAxis[1]) - sSawPos[1]) > 0.01 ? false : true;
                        bool ChkY1Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[2]) - sSawPos[2]) > 0.01 ? false : true;
                        bool ChkY2Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[3]) - sSawPos[3]) > 0.01 ? false : true;
                        bool ChkZ1Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[4]) - sSawPos[4]) > 0.01 ? false : true;
                        bool ChkZ2Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[5]) - sSawPos[5]) > 0.01 ? false : true;
                        if (!ChkXPos || !ChkTPos || !ChkY1Pos || !ChkZ1Pos || !ChkY2Pos || !ChkZ2Pos) {
                            if (sSawPos[1] < 0 || sSawPos[2] < 0) {
                                LogWR_.SaveDangerlog("[ClsStage1_Sub]DualDicing SPINDLE Y 값 0보다 작은 값으로 연산 됨! SP1" + sSawPos[1].ToString() + "/SP2" + sSawPos[2].ToString(), "");
                            }
                            if (!MoveSawPos(th, sSawingAxis, sSawPos, sSawingSpd, false, "ClsStage1Sub0_MoveDualStage1SawStartPos", true, eTable.Stage1)) return;
                        }
                        break; //XYZ 첫타위치로 이송

                    case 2:
                        if (CM.STS[CM.TableX1].bBusy || CM.STS[CM.TableT1].bBusy || CM.STS[CM.SpindleY1].bBusy || CM.STS[CM.SpindleY2].bBusy || CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        if (!DicingWaterStatus(C.Stage1.SetCuttingMode, true, C.Stage1.SingleWaterBit)) return;
                        break; //다이싱 워터 on

                    case 4:
                        double[] dDicingContactPos = { C.Stage1.SawZ[0], C.Stage1.SawZ[1] };
                        double[] dDicingContactSpd = { CMD.Is[CMD.SlowDownZSpeed], CMD.Is[CMD.SlowDownZSpeed] };
                        CutMode = "FULL";
                        if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                            CutMode = "SLIT";
                            int numX = CMD.Is[CMD.WarpageMode] == (int)eWarpage.Point ? 3 : (int)CMD.Is[CMD.SlitMeasureX];
                            double dFirstThicknessZ1;
                            double dFirstThicknessZ2;
                            if (!CBit.Is[CBit.DualSp1Skip]) {
                                if (DEF.SawDir[(int)eTable.Stage1] == (int)eSawingDir.Down) {
                                    dFirstThicknessZ1 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[numX - 1, CInt.Is[CInt.St1Sp1CurCut]];
                                }
                                else {
                                    dFirstThicknessZ1 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, CInt.Is[CInt.St1Sp1CurCut]];
                                }
                                dDicingContactPos[0] = dDicingContactPos[0] - dFirstThicknessZ1;
                                CStr.Is[CStr.LogCutMath] += "Z1F" + ETC.cspTab + dDicingContactPos[0].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dFirstThicknessZ1.ToString() + ETC.NewLine;
                            }
                            if (!CBit.Is[CBit.DualSp2Skip]) {
                                if (DEF.SawDir[(int)eTable.Stage1] == (int)eSawingDir.Down) {
                                    dFirstThicknessZ2 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[numX - 1, CInt.Is[CInt.St1Sp2CurCut]];
                                }
                                else {
                                    dFirstThicknessZ2 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, CInt.Is[CInt.St1Sp2CurCut]];
                                }
                                dDicingContactPos[1] = dDicingContactPos[1] - dFirstThicknessZ2;
                                CStr.Is[CStr.LogCutMath] += "Z2F" + ETC.cspTab + dDicingContactPos[1].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dFirstThicknessZ2.ToString() + ETC.NewLine;
                            }
                        }
                        Z1SAWPOS = dDicingContactPos[0];
                        Z2SAWPOS = dDicingContactPos[1];
                        Setting_CycleStop(C.Stage1.SetCuttingMode, true);
                        if (((CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.SP1NonSt1ChuckZeroSet]) <= dDicingContactPos[0]) || ((CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.SP2NonSt1ChuckZeroSet]) <= dDicingContactPos[1])) {
                            LogWR_.SaveDangerlog("[ClsStage1_Sub]SPINDLE Z AXIS OVERCUT POSITION SPZ1 CHUCK-NON " + (CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.SP1NonSt1ChuckZeroSet]).ToString() + " => CUT POS " + dDicingContactPos[0].ToString() + " / SPZ2 CHUCK-NON " + (CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.SP2NonSt1ChuckZeroSet]).ToString() + " => CUT POS " + dDicingContactPos[1], "");
                        } //치명적인 로그
                        if (!MoveSawPos(th, CM.SpindleZ, dDicingContactPos, dDicingContactSpd, false, "ClsStage1Sub4_MoveDualStage1SpindleZSawPos", true, eTable.Stage1)) return;
                        break; //스핀들 다운 다이싱 가공 위치로

                    case 6: //X축 가공완료 위치로 이송
                        if (CM.STS[CM.TableX1].bBusy || CM.STS[CM.TableT1].bBusy || CM.STS[CM.SpindleY1].bBusy || CM.STS[CM.SpindleY2].bBusy || CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        CDbl.Is[CDbl.St1SawingStart] = C.Stage1.SawStart.x;
                        int NumCurSp1 = CInt.Is[CInt.St1Sp1CurCut];
                        int NumCurSp2 = CInt.Is[CInt.St1Sp2CurCut];
                        int SlitXCnt = CMD.Is[CMD.WarpageMode] == (int)eWarpage.Point ? 3 : (int)CMD.Is[CMD.SlitMeasureX];
                        double SlitPichX = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].XPitch;
                        double dSp1Thickness;
                        double dSp2Thickness;
                        if (DEF.SawDir[(int)eTable.Stage1] == (int)eSawingDir.Down) { //x방향 역으로! 위에서 아래로 +에서 -방향으로
                            dMovePos = C.Stage1.SawStart.x - (CDbl.Is[CDbl.St1DistanceX] + CMD.Is[CMD.StartMarginZ1] + CMD.Is[CMD.EndMarginZ1]);
                            if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                                for (int n = 0; n < SlitXCnt; n++) {
                                    if (n == 0) {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St1SawingStart] - CMC.Is[CMC.MeasureStartEndMargin], 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage1.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1), NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage1.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage1.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1), NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage1.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //시작
                                    else if (n == SlitXCnt - 1) {
                                        SawContiX[n] = Math.Round(dMovePos + CMC.Is[CMC.MeasureStartEndMargin], 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage1.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage1.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage1.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage1.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[1].ToString() + ETC.NewLine;
                                        }

                                        SawContiX[n + 1] = Math.Round(dMovePos, 3);
                                        SawContiZ1[n + 1] = SawContiZ1[n];
                                        SawContiZ2[n + 1] = SawContiZ2[n];
                                    } //끝
                                    else {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St1SawingStart] - (SlitPichX * n), 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage1.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1) - n, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage1.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage1.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1) - n, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage1.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //중간
                                }
                            }
                        }//다운컷
                        else { // x방향 정방향 아래에서 위로 (-에서 +방향으로 가공)
                            dMovePos = CDbl.Is[CDbl.St1SawingStart] + (CDbl.Is[CDbl.St1DistanceX] + CMD.Is[CMD.StartMarginZ1] + CMD.Is[CMD.EndMarginZ1]);
                            if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                                for (int n = 0; n < SlitXCnt; n++) {
                                    if (n == 0) {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St1SawingStart] + CMC.Is[CMC.MeasureStartEndMargin], 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage1.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage1.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage1.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage1.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //시작
                                    else if (n == SlitXCnt - 1) {
                                        SawContiX[n] = Math.Round(dMovePos - CMC.Is[CMC.MeasureStartEndMargin], 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage1.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[SlitXCnt - 1, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage1.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage1.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[SlitXCnt - 1, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage1.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[1].ToString() + ETC.NewLine;
                                        }

                                        SawContiX[n + 1] = Math.Round(dMovePos, 3);
                                        SawContiZ1[n + 1] = SawContiZ1[n];
                                        SawContiZ2[n + 1] = SawContiZ2[n];
                                    } //끝
                                    else {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St1SawingStart] + (SlitPichX * n), 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage1.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[n, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage1.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage1.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[n, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage1.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage1.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //중간
                                }
                            }
                        }//업컷

                        StagePos = CM.STS[CM.TableX1].CurrentPosition;
                        if (StagePos == dMovePos) {
                            LogWR_.SaveDangerlog("STAGE1 SAWING X AXIS BEFORE " + ((eSawingDir)DEF.SawDir[(int)eTable.Stage1]).ToString() + " X START = " + C.Stage1.SawStart.x.ToString() + " DISTANCE X = " + CDbl.Is[CDbl.St1DistanceX].ToString() + " START MARGIN = " + CMD.Is[CMD.StartMarginZ1].ToString() + " END MARGIN = " + CMD.Is[CMD.EndMarginZ1].ToString(), "");
                            UTIL_.DELAY(100);
                        }
                        if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                            Z1ContiPos = "";
                            Z2ContiPos = "";
                            for (int i = 0; i < SlitXCnt; i++) {
                                Z1ContiPos += (SawContiZ1[i] + "/");
                                Z2ContiPos += (SawContiZ2[i] + "/");
                            }
                            int[] contiAxis = { CM.TableX1, CM.SpindleZ1, CM.SpindleZ2 };
                        ReChkRdy:
                            if (LAB_.Rdy(CM.TableX1) || LAB_.Rdy(CM.SpindleZ1) || LAB_.Rdy(CM.SpindleZ2)) {
                                UTIL_.DELAY(1);
                                goto ReChkRdy;
                            }
                            if (!LAB_.MoveContiStarAxis(0, contiAxis, SlitXCnt + 1, SawContiX, SawContiZ1, SawContiZ2, SawingSpd, true, eTable.Stage1)) return;
                        }
                        else {
                            if (!LAB_.DirectStartMove(CM.TableX1, dMovePos, SawingSpd, "(ClsStage1_Sub)DualSaw_XMoving", true, true, eTable.Stage1)) return; //가동률 스킵 기능 추가
                        }
                        break;

                    case 8:// Z축 안전 위치로 이송
                        if (LAB_.Rdy(CM.TableX1) || LAB_.Rdy(CM.SpindleZ1) || LAB_.Rdy(CM.SpindleZ2)) return;
                        if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                            LogWR_.SaveSawingInfo("STAGE1_" + CutMode, "SP1:" + CInt.Is[CInt.St1Sp1CurCut].ToString() + "/SP2:" + CInt.Is[CInt.St1Sp2CurCut].ToString(),
                                                        CM.STS[CM.SpindleY1].CurrentPosition, CM.STS[CM.SpindleY2].CurrentPosition, Z1SAWPOS, CM.STS[CM.SpindleZ1].CurrentPosition, Z2SAWPOS, CM.STS[CM.SpindleZ2].CurrentPosition, CM.STS[CM.TableT1].CurrentPosition, StagePos, CM.STS[CM.TableX1].CurrentPosition, Z1ContiPos, Z2ContiPos, "", true);
                            CAXM.AxmContiWriteClear(0);
                            UTIL_.DELAY(100);
                        }
                        else {
                            LogWR_.SaveSawingInfo("STAGE1_" + CutMode, "SP1:" + CInt.Is[CInt.St1Sp1CurCut].ToString() + "/SP2:" + CInt.Is[CInt.St1Sp2CurCut].ToString(),
                                                        CM.STS[CM.SpindleY1].CurrentPosition, CM.STS[CM.SpindleY2].CurrentPosition, Z1SAWPOS, CM.STS[CM.SpindleZ1].CurrentPosition, Z2SAWPOS, CM.STS[CM.SpindleZ2].CurrentPosition, CM.STS[CM.TableT1].CurrentPosition, StagePos, CM.STS[CM.TableX1].CurrentPosition, "", "", "");
                        }
                        if (StagePos == CM.STS[CM.TableX1].CurrentPosition) {
                            LogWR_.SaveDangerlog("STAGE1 SAWING X AXIS " + CM.STS[CM.TableX1].CurrentPosition.ToString() + " X START = " + StagePos.ToString() + " -> " + dMovePos.ToString(), "");
                            UTIL_.DELAY(100);
                        }

                        //Z UP
                        InfoSaw((int)eTable.Stage1, CInt.Is[CInt.St1Sp1Cut], CInt.Is[CInt.St1Sp2Cut]);
                        if (LAB_.GetActPos(CM.SpindleZ1) > (C.Stage1.CuttedPitchUp[0] - 0.1)) {
                            if (!LAB_.DirectStartMove(CM.SpindleZ1, C.Stage1.CuttedPitchUp[0], 30, "(ClsStage1_Sub)DualSaw_Z1PitchUp", false, true, eTable.Stage1)) return;
                        }
                        if (LAB_.GetActPos(CM.SpindleZ2) > (C.Stage1.CuttedPitchUp[1] - 0.1)) {
                            if (!LAB_.DirectStartMove(CM.SpindleZ2, C.Stage1.CuttedPitchUp[1], 30, "(ClsStage1_Sub)DualSaw_Z2PitchUp", false, true, eTable.Stage1)) return;
                        }
                        break;

                    case 10:// 카메라 위치로 이송.
                        if (CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        if (eMCStatus != eMachineStatus.AUTO && !bMF) {
                            CBit.Is[CBit.SawingStop] = true;
                            if (CInt.Is[CInt.SawStartNum1] < DICING_.Saw[CInt.Is[CInt.CurCh1]].Total + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddLast) {
                                CInt.Is[CInt.SawStartNum1]++;
                            } // 일시정시 카운터 증가 
                            DualCountComplete(eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1], CInt.Is[CInt.St1Sp1Cut], CInt.Is[CInt.St1Sp2Cut]);
                            DicingWaterStatus((int)eSpindle.Sp1, false, C.Stage1.SingleWaterBit);
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Dicing, ref BLADE_.dSetRpm[(int)eSpindle.Sp1]);
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Dicing, ref BLADE_.dSetRpm[(int)eSpindle.Sp2]);

                            //spindle cam view
                            int[] sCamViewaxis = { CM.TableX1, CM.SpindleY1, CM.SpindleZ1, CM.SpindleY2, CM.SpindleZ2 };
                            double[] sCamViewPos = new double[5];
                            sCamViewPos[0] = C.Stage1.SawStart.x;
                            if (!CBit.Is[CBit.DualSp1Skip]) {
                                sCamViewPos[1] = C.Stage1.RdyY[0];
                                sCamViewPos[2] = DICING_.Pos[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].Z[0] + CMC.Is[CMC.MappingCameraSt1SP1Offset];
                                sCamViewPos[3] = CM.DATA[CM.SpindleY2, CM.pRdy].Pos;
                                sCamViewPos[4] = CM.DATA[CM.SpindleZ2, CM.pRdy].Pos;

                                sCamViewPos[0] = sCamViewPos[0] - CMC.Is[CMC.Sp1CamCutLineDistanceX];
                                sCamViewPos[1] = sCamViewPos[1] - CMC.Is[CMC.Sp1CamCutLineDistanceY];
                                SpCamBlow((int)eSpindle.Sp1, true);
                            } //spindle z1 cam view
                            else {
                                sCamViewPos[1] = CM.DATA[CM.SpindleY1, CM.pRdy].Pos;
                                sCamViewPos[2] = CM.DATA[CM.SpindleZ1, CM.pRdy].Pos;
                                sCamViewPos[3] = C.Stage1.RdyY[1];
                                sCamViewPos[4] = DICING_.Pos[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].Z[0] + CMC.Is[CMC.MappingCameraSt1SP2Offset];

                                sCamViewPos[0] = sCamViewPos[0] - CMC.Is[CMC.Sp2CamCutLineDistanceX];
                                sCamViewPos[3] = sCamViewPos[3] - CMC.Is[CMC.Sp2CamCutLineDistanceY];
                                SpCamBlow((int)eSpindle.Sp2, true);
                            } //spindle z2 cam view
                            if (DEF.SawDir[(int)eTable.Stage1] == (int)eSawingDir.Down) sCamViewPos[0] -= CMD.Is[CMD.EndMarginZ1];
                            else sCamViewPos[0] += CMD.Is[CMD.StartMarginZ1];

                            //mapping cam view
                            int[] HairlineViewaxis = { CM.TableX1, CM.AlignY, CM.AlignZ, CM.SpindleZ1, CM.SpindleZ2 };
                            double[] HairlineViewPos = new double[5];
                            double[] HairLineViewSpd = { 500, 400, 10, 100, 100 };
                            double DicnigStageCenterX = CM.DATA[CM.TableX1, CM.pMappingCam_StageCenter].Pos;
                            double DicnigStageCenterY;
                            double CamStageCenterX;
                            double CamStageCenterY = CM.DATA[CM.AlignY, CM.pStage1_Center].Pos;
                            CBit.Set(th, CBit.MappingCam, CBit.MappingLCam, true, false, "정지 쏘잉 자리 확인 맵핑 고배율 카메라 전환 플로그 ON / 저배율 카메라 플로그 OFF", false); // <= CBit.Set(th, CBit.MappingCam, true);
                            VISION_.SelectCamera = (int)eCAM.Mapping;
                            C.Cam.Grab_Live(true);
                            if (!CBit.Is[CBit.DualSp1Skip]) {
                                CamStageCenterX = CM.DATA[CM.TableX1, CM.pSpindle1Cam_StageCenter].Pos;
                                DicnigStageCenterY = CM.DATA[CM.SpindleY1, CM.pStage1_Center].Pos;
                                HairlineViewPos[0] = sCamViewPos[0] + (DicnigStageCenterX - CamStageCenterX);
                                HairlineViewPos[1] = sCamViewPos[1] + (CamStageCenterY - DicnigStageCenterY);
                            }
                            else {
                                CamStageCenterX = CM.DATA[CM.TableX1, CM.pSpindle2Cam_StageCenter].Pos;
                                DicnigStageCenterY = CM.DATA[CM.SpindleY2, CM.pStage1_Center].Pos;
                                HairlineViewPos[0] = sCamViewPos[0] + (DicnigStageCenterX - CamStageCenterX);
                                HairlineViewPos[1] = DicnigStageCenterY - (sCamViewPos[3] - CamStageCenterY);
                            }
                            HairlineViewPos[2] = DICING_.Pos[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Z[0];//mtDATA[M.mAlignCamZ, M.pStage1CheckConteckSPStart_0].Pos;
                            HairlineViewPos[3] = CM.DATA[CM.SpindleZ1, CM.pRdy].Pos;
                            HairlineViewPos[4] = CM.DATA[CM.SpindleZ2, CM.pRdy].Pos;
                            if (!MoveSawPos(th, HairlineViewaxis, HairlineViewPos, HairLineViewSpd, false, "ClsStage1Sub10_MoveDualStage1SawedLineViewPos", true, eTable.Stage1)) return;
                            C.Mapping.AirBlow(true);
                            VISION.CamProcess.KerfLight((int)eCAM.Mapping);
                            if (CBit.Is[CBit.Stage2MappingRun]) {
                                CBit.Set(th, CBit.ReCheckMappingAlign, true);
                            }
                            CBit.Set(th, CBit.HairlineSuccess, true);
                            Setting_CycleStop(C.Stage1.SetCuttingMode, false);
                        } // 카메라 위치로 이송.
                        break;

                    case 12:
                        if (CM.STS[CM.TableX1].bBusy || CM.STS[CM.TableT1].bBusy || CM.STS[CM.SpindleY1].bBusy || CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleY2].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        Setting_CycleStop(C.Stage1.SetCuttingMode, false);
                        CBit.Set(th, CBit.St1DicingCycleRun, false);
                        mSTEP[th] = 0;
                        return;

                    case 1000: //혹시 모르는 무한루프 확인. 
                        mSTEP[th] = 0;
                        return;
                    default: break;
                }
                mSTEP[th] += 1;
            }
        }

        public void Setting_CycleStop(int iMode, bool bFlag) {
            if (iMode == (int)eCuttingMode.Dual) {
                CM.OPTION[CM.TableX1].DontStop = bFlag;
                CM.OPTION[CM.TableT1].DontStop = bFlag;
                CM.OPTION[CM.SpindleY1].DontStop = bFlag;
                CM.OPTION[CM.SpindleZ1].DontStop = bFlag;
                CM.OPTION[CM.SpindleY2].DontStop = bFlag;
                CM.OPTION[CM.SpindleZ2].DontStop = bFlag;
            }
            else { // 변경 해야 함!! sp1 또는 sp2
                CM.OPTION[CM.TableX1].DontStop = bFlag;
                CM.OPTION[CM.TableT1].DontStop = bFlag;
                CM.OPTION[CM.SpindleY1].DontStop = bFlag;
                CM.OPTION[CM.SpindleZ1].DontStop = bFlag;
            }
        }
    }
}