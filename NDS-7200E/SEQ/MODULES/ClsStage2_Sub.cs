using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System;

namespace NDS_7200E.SEQ
{
    public class CStage2_Sub : CBASIC
    {
        private readonly int th = T.Stage2Sub;
        public const int nSTAGE = (int)eTable.Stage2;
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
                if (CBit.Is[CBit.St2DicingCycleRun]) {
                    Setting_CycleStop(C.Stage2.SetCuttingMode, true);
                    SawingSpd = CDbl.Is[CDbl.St2SawSpd];
                    if (bDressingMode) SawingSpd = CDbl.Is[CDbl.DressingSpd] <= 0 ? CDbl.Is[CDbl.St2SawSpd] : CDbl.Is[CDbl.DressingSpd];
                    DualDicing(); //두얼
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
            while (CBit.Is[CBit.St2DicingCycleRun]) {
                if (CBit.Is[CBit.St2DirectSpindleUp]) {
                    if (bMF) CBit.Set(th, CBit.St2DirectSpindleUp, false);
                    Setting_CycleStop(C.Stage2.SetCuttingMode, false);
                    UTIL_.DELAY(100);
                    mSTEP[th] = 0;
                    CBit.Set(th, CBit.St2DicingCycleRun, false);
                    CAXM.AxmMoveEStop(CM.SpindleY1);
                    CAXM.AxmMoveEStop(CM.SpindleZ1);
                    CAXM.AxmMoveEStop(CM.SpindleY2);
                    CAXM.AxmMoveEStop(CM.SpindleZ2);
                    CAXM.AxmMoveEStop(CM.TableT2);
                    CAXM.AxmMoveEStop(CM.TableX2);
                    UTIL_.DELAY(700);
                    LAB_.DirectStartMove(CM.SpindleZ1, 0, 100, "(ClsStage2_Sub)DualDicing_St2DirectSpindleUp", true);
                    LAB_.DirectStartMove(CM.SpindleZ2, 0, 100, "(ClsStage2_Sub)DualDicing_St2DirectSpindleUp", true);
                    return;
                }
                switch (mSTEP[th]) {
                    case 0:
                        CDO.Is[CDO.StageWaterCurtain[(int)eTable.Stage2]] = true;
                        ClearContiBuffer();
                        int[] sSawingAxis = { CM.TableX2, CM.TableT2, CM.SpindleY1, CM.SpindleY2, CM.SpindleZ1, CM.SpindleZ2 };
                        double[] sSawPos = { C.Stage2.SawStart.x, C.Stage2.SawStart.t, C.Stage2.RdyY[0], C.Stage2.RdyY[1], C.Stage2.RdyZ[0], C.Stage2.RdyZ[1] };
                        double[] sSawingSpd = { 600, 200, 200, 200, 150, 150 };
                        bool ChkXPos = Math.Abs(LAB_.GetActPos(sSawingAxis[0]) - sSawPos[0]) > 0.05 ? false : true;
                        bool ChkTPos = Math.Abs(LAB_.GetActPos(sSawingAxis[1]) - sSawPos[1]) > 0.01 ? false : true;
                        bool ChkY1Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[2]) - sSawPos[2]) > 0.01 ? false : true;
                        bool ChkY2Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[3]) - sSawPos[3]) > 0.01 ? false : true;
                        bool ChkZ1Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[4]) - sSawPos[4]) > 0.01 ? false : true;
                        bool ChkZ2Pos = Math.Abs(LAB_.GetActPos(sSawingAxis[5]) - sSawPos[5]) > 0.01 ? false : true;
                        if (!ChkXPos || !ChkTPos || !ChkY1Pos || !ChkZ1Pos || !ChkY2Pos || !ChkZ2Pos) {
                            if (sSawPos[1] < 0 || sSawPos[2] < 0) {
                                LogWR_.SaveDangerlog("[ClsStage2_Sub]DualDicing SPINDLE Y 값 0보다 작은 값으로 연산 됨! SP1" + sSawPos[1].ToString() + "/SP2" + sSawPos[2].ToString(), "");
                            }
                            if (!MoveSawPos(th, sSawingAxis, sSawPos, sSawingSpd, false, "ClsStage2Sub0_MoveDualStage2SawStartPos", true, eTable.Stage2)) return;
                        }
                        break; //XYZ 첫타위치로 이송

                    case 2:
                        if (CM.STS[CM.TableX2].bBusy || CM.STS[CM.TableT2].bBusy || CM.STS[CM.SpindleY1].bBusy || CM.STS[CM.SpindleY2].bBusy || CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        if (!DicingWaterStatus(C.Stage2.SetCuttingMode, true, C.Stage2.SingleWaterBit)) return;
                        break; //다이싱 워터 on

                    case 4:
                        double[] dDicingContactPos = { C.Stage2.SawZ[0], C.Stage2.SawZ[1] };
                        double[] dDicingContactSpd = { CMD.Is[CMD.SlowDownZSpeed], CMD.Is[CMD.SlowDownZSpeed] };
                        CutMode = "FULL";
                        if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
                            CutMode = "SLIT";
                            int numX = CMD.Is[CMD.WarpageMode] == (int)eWarpage.Point ? 3 : (int)CMD.Is[CMD.SlitMeasureX];
                            double dFirstThicknessZ1;
                            double dFirstThicknessZ2;
                            if (!CBit.Is[CBit.DualSp1Skip]) {
                                if (DEF.SawDir[(int)eTable.Stage2] == (int)eSawingDir.Down) {
                                    dFirstThicknessZ1 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[numX - 1, CInt.Is[CInt.St2Sp1CurCut]];
                                }
                                else {
                                    dFirstThicknessZ1 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, CInt.Is[CInt.St2Sp1CurCut]];
                                }
                                dDicingContactPos[0] = dDicingContactPos[0] - dFirstThicknessZ1;
                                CStr.Is[CStr.LogCutMath] += "Z1F" + ETC.cspTab + dDicingContactPos[0].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dFirstThicknessZ1.ToString() + ETC.NewLine;
                            }
                            if (!CBit.Is[CBit.DualSp2Skip]) {
                                if (DEF.SawDir[(int)eTable.Stage2] == (int)eSawingDir.Down) {
                                    dFirstThicknessZ2 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[numX - 1, CInt.Is[CInt.St2Sp2CurCut]];
                                }
                                else {
                                    dFirstThicknessZ2 = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, CInt.Is[CInt.St2Sp2CurCut]];
                                }
                                dDicingContactPos[1] = dDicingContactPos[1] - dFirstThicknessZ2;
                                CStr.Is[CStr.LogCutMath] += "Z2F" + ETC.cspTab + dDicingContactPos[1].ToString() + ETC.cspTab + "SLIT" + dFirstThicknessZ2.ToString() + ETC.NewLine;
                            }
                        }
                        Z1SAWPOS = dDicingContactPos[0];
                        Z2SAWPOS = dDicingContactPos[1];
                        Setting_CycleStop(C.Stage1.SetCuttingMode, true);
                        if (((CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.SP1NonSt2ChuckZeroSet]) <= dDicingContactPos[0]) || ((CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.SP2NonSt2ChuckZeroSet]) <= dDicingContactPos[1])) {
                            LogWR_.SaveDangerlog("[ClsStage2_Sub]SPINDLE Z AXIS OVERCUT POSITION SPZ1 CHUCK-NON " + (CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.SP1NonSt2ChuckZeroSet]).ToString() + " => CUT POS " + dDicingContactPos[0].ToString() + " / SPZ2 CHUCK-NON " + (CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.SP2NonSt1ChuckZeroSet]).ToString() + " => CUT POS " + dDicingContactPos[1], "");
                        } //치명적인 로그
                        if (!MoveSawPos(th, CM.SpindleZ, dDicingContactPos, dDicingContactSpd, false, "ClsStage2Sub4_MoveDualStage2SpindleZSawPos", true, eTable.Stage2)) return;
                        break; //스핀들 다운 다이싱 가공 위치로

                    case 6:
                        if (CM.STS[CM.TableX2].bBusy || CM.STS[CM.TableT2].bBusy || CM.STS[CM.SpindleY1].bBusy || CM.STS[CM.SpindleY2].bBusy || CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        CDbl.Is[CDbl.St2SawingStart] = C.Stage2.SawStart.x;
                        int NumCurSp1 = CInt.Is[CInt.St2Sp1CurCut];
                        int NumCurSp2 = CInt.Is[CInt.St2Sp2CurCut];
                        int SlitXCnt = CMD.Is[CMD.WarpageMode] == (int)eWarpage.Point ? 3 : (int)CMD.Is[CMD.SlitMeasureX];
                        double SlitPichX = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].XPitch;
                        double dSp1Thickness;
                        double dSp2Thickness;
                        if (DEF.SawDir[(int)eTable.Stage2] == (int)eSawingDir.Down) {
                            dMovePos = C.Stage2.SawStart.x - (CDbl.Is[CDbl.St2DistanceX] + CMD.Is[CMD.StartMarginZ1] + CMD.Is[CMD.EndMarginZ2]);
                            if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                                for (int n = 0; n < SlitXCnt; n++) {
                                    if (n == 0) {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St2SawingStart] - CMC.Is[CMC.MeasureStartEndMargin], 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage2.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1), NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage2.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage2.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1), NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage2.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //시작
                                    else if (n == SlitXCnt - 1) {
                                        SawContiX[n] = Math.Round(dMovePos + CMC.Is[CMC.MeasureStartEndMargin], 3); ;
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage2.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage2.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage2.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage2.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[1].ToString() + ETC.NewLine;
                                        }

                                        SawContiX[n + 1] = Math.Round(dMovePos, 3);
                                        SawContiZ1[n + 1] = SawContiZ1[n];
                                        SawContiZ2[n + 1] = SawContiZ2[n];
                                    } //끝
                                    else {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St2SawingStart] - (SlitPichX * n), 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage2.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1) - n, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage2.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage2.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[(SlitXCnt - 1) - n, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage2.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //중간
                                }
                            }
                        }
                        else { //다운컷 
                            dMovePos = CDbl.Is[CDbl.St2SawingStart] + (CDbl.Is[CDbl.St2DistanceX] + CMD.Is[CMD.StartMarginZ1] + CMD.Is[CMD.EndMarginZ2]);
                            if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                                for (int n = 0; n < SlitXCnt; n++) {
                                    if (n == 0) {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St2SawingStart] + CMC.Is[CMC.MeasureStartEndMargin], 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage2.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage2.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage2.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[0, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage2.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //시작
                                    else if (n == SlitXCnt - 1) {
                                        SawContiX[n] = Math.Round(dMovePos - CMC.Is[CMC.MeasureStartEndMargin], 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage2.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[SlitXCnt - 1, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage2.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage2.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[SlitXCnt - 1, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage2.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                        SawContiX[n + 1] = Math.Round(dMovePos, 3);
                                        SawContiZ1[n + 1] = SawContiZ1[n];
                                        SawContiZ2[n + 1] = SawContiZ2[n];
                                    } //끝
                                    else {
                                        SawContiX[n] = Math.Round(CDbl.Is[CDbl.St2SawingStart] + (SlitPichX * n), 3);
                                        if (CBit.Is[CBit.DualSp1Skip]) SawContiZ1[n] = C.Stage2.SawZ[0];
                                        else {
                                            dSp1Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[n, NumCurSp1];
                                            SawContiZ1[n] = Math.Round(C.Stage2.SawZ[0] - dSp1Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z1" + n.ToString() + "_" + NumCurSp1.ToString() + ETC.cspTab + SawContiZ1[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp1Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[0].ToString() + ETC.NewLine;
                                        }
                                        if (CBit.Is[CBit.DualSp2Skip]) SawContiZ2[n] = C.Stage2.SawZ[1];
                                        else {
                                            dSp2Thickness = DICING_.Slit[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Thickness[n, NumCurSp2];
                                            SawContiZ2[n] = Math.Round(C.Stage2.SawZ[1] - dSp2Thickness, 3);
                                            CStr.Is[CStr.LogCutMath] += "Z2" + n.ToString() + "_" + NumCurSp2.ToString() + ETC.cspTab + SawContiZ2[n].ToString() + ETC.cspTab + "SLIT" + ETC.cspTab + dSp2Thickness.ToString() + ETC.cspTab + "CUT Z" + ETC.cspTab + C.Stage2.SawZ[1].ToString() + ETC.NewLine;
                                        }
                                    } //중간
                                }
                            }
                        }

                        StagePos = CM.STS[CM.TableX2].CurrentPosition;
                        if (StagePos == dMovePos) {
                            LogWR_.SaveDangerlog("STAGE2 SAWING X AXIS BEFORE " + ((eSawingDir)DEF.SawDir[(int)eTable.Stage2]).ToString() + " X START = " + C.Stage2.SawStart.x.ToString() + " DISTANCE X = " + CDbl.Is[CDbl.St2DistanceX].ToString() + " START MARGIN = " + CMD.Is[CMD.StartMarginZ1].ToString() + " END MARGIN = " + CMD.Is[CMD.EndMarginZ1].ToString(), "");
                            UTIL_.DELAY(100);
                        }
                        if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                            Z1ContiPos = "";
                            Z2ContiPos = "";
                            for (int i = 0; i < SlitXCnt; i++) {
                                Z1ContiPos += (SawContiZ1[i] + "/");
                                Z2ContiPos += (SawContiZ2[i] + "/");
                            }
                            int[] contiAxis = { CM.TableX2, CM.SpindleZ1, CM.SpindleZ2 };
                        ReChkRdy:
                            if (LAB_.Rdy(CM.TableX2) || LAB_.Rdy(CM.SpindleZ1) || LAB_.Rdy(CM.SpindleZ2)) {
                                UTIL_.DELAY(1);
                                goto ReChkRdy;
                            }
                            if (!LAB_.MoveContiStarAxis(1, contiAxis, SlitXCnt + 1, SawContiX, SawContiZ1, SawContiZ2, SawingSpd, true, eTable.Stage2)) return;
                        }
                        else {
                            if (!LAB_.DirectStartMove(CM.TableX2, dMovePos, SawingSpd, "(ClsStage2_Sub)DualSaw_XMoving", true, true, eTable.Stage2)) return; //가동률 스킵 기능 추가
                        }
                        break;

                    case 8:
                        if (LAB_.Rdy(CM.TableX2) || LAB_.Rdy(CM.SpindleZ1) || LAB_.Rdy(CM.SpindleZ2)) return;
                        if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use && CMD.Is[CMD.OptionLineMode] == (int)eWarpageOption.Inter) {
                            LogWR_.SaveSawingInfo("STAGE2_" + CutMode, "SP1:" + CInt.Is[CInt.St2Sp1CurCut].ToString() + "/SP2:" + CInt.Is[CInt.St2Sp2CurCut].ToString(),
                                CM.STS[CM.SpindleY1].CurrentPosition, CM.STS[CM.SpindleY2].CurrentPosition, Z1SAWPOS, CM.STS[CM.SpindleZ1].CurrentPosition, Z2SAWPOS, CM.STS[CM.SpindleZ2].CurrentPosition, CM.STS[CM.TableT2].CurrentPosition, StagePos, CM.STS[CM.TableX2].CurrentPosition, Z1ContiPos, Z2ContiPos, "", true);
                            CAXM.AxmContiWriteClear(1);
                            UTIL_.DELAY(100);
                        }
                        else {
                            LogWR_.SaveSawingInfo("STAGE2_" + CutMode, "SP1:" + CInt.Is[CInt.St2Sp1CurCut].ToString() + "/SP2:" + CInt.Is[CInt.St2Sp2CurCut].ToString(),
                                CM.STS[CM.SpindleY1].CurrentPosition, CM.STS[CM.SpindleY2].CurrentPosition, Z1SAWPOS, CM.STS[CM.SpindleZ1].CurrentPosition, Z2SAWPOS, CM.STS[CM.SpindleZ2].CurrentPosition, CM.STS[CM.TableT2].CurrentPosition, StagePos, CM.STS[CM.TableX2].CurrentPosition, "", "", "");
                        }
                        if (StagePos == CM.STS[CM.TableX2].CurrentPosition) {
                            LogWR_.SaveDangerlog("STAGE2 SAWING X AXIS " + CM.STS[CM.TableX2].CurrentPosition.ToString() + " X START = " + StagePos.ToString() + " -> " + dMovePos.ToString(), "");
                            UTIL_.DELAY(100);
                        }

                        InfoSaw((int)eTable.Stage2, CInt.Is[CInt.St2Sp1Cut], CInt.Is[CInt.St2Sp2Cut]);
                        if (LAB_.GetActPos(CM.SpindleZ1) > C.Stage2.CuttedUpPitch[0] - 0.1) {
                            if (!LAB_.DirectStartMove(CM.SpindleZ1, C.Stage2.CuttedUpPitch[0], 300, "(ClsStage2_Sub)DualSaw_Z1PitchUp", false, true, eTable.Stage2)) return;
                        }
                        if (LAB_.GetActPos(CM.SpindleZ2) > C.Stage2.CuttedUpPitch[1] - 0.1) {
                            if (!LAB_.DirectStartMove(CM.SpindleZ2, C.Stage2.CuttedUpPitch[1], 300, "(ClsStage2_Sub)DualSaw_Z2PitchUp", false, true, eTable.Stage2)) return;
                        }
                        break;

                    case 10:
                        if (CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        if (eMCStatus != eMachineStatus.AUTO && !bMF) {
                            CBit.Is[CBit.SawingStop] = true;
                            if (CInt.Is[CInt.SawStartNum2] < DICING_.Saw[CInt.Is[CInt.CurCh2]].Total + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddLast) {
                                CInt.Is[CInt.SawStartNum2]++;
                            } // 일시정시 카운터 증가 
                            DualCountComplete(eTable.Stage2, (int)CInt.Is[CInt.CurGroup2], (int)CInt.Is[CInt.CurCh2], (int)CInt.Is[CInt.St2Sp1Cut], (int)CInt.Is[CInt.St2Sp2Cut]);
                            DicingWaterStatus((int)eSpindle.Sp1, false, C.Stage2.SingleWaterBit);
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Dicing, ref BLADE_.dSetRpm[(int)eSpindle.Sp1]);
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Dicing, ref BLADE_.dSetRpm[(int)eSpindle.Sp2]);

                            int[] sCamViewaxis = { CM.TableX2, CM.SpindleY1, CM.SpindleZ1, CM.SpindleY2, CM.SpindleZ2 };
                            double[] sCamViewPos = new double[5];
                            if (!CBit.Is[CBit.DualSp1Skip]) {
                                sCamViewPos[0] = C.Stage2.SawStart.x;
                                sCamViewPos[1] = C.Stage2.RdyY[0]; //sp y1
                                sCamViewPos[2] = DICING_.Pos[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].Z[0] + CMC.Is[CMC.MappingCameraSt2SP1Offset];
                                sCamViewPos[3] = CM.DATA[CM.SpindleY2, CM.pRdy].Pos;
                                sCamViewPos[4] = CM.DATA[CM.SpindleZ2, CM.pRdy].Pos;

                                sCamViewPos[0] = sCamViewPos[0] - CMC.Is[CMC.Sp1CamSt2_CutLineDistanceX];
                                sCamViewPos[1] = sCamViewPos[1] - CMC.Is[CMC.Sp1CamSt2_CutLineDistanceY];
                                SpCamBlow((int)eSpindle.Sp1, true);
                            }
                            else {
                                sCamViewPos[0] = C.Stage2.SawStart.x;
                                sCamViewPos[1] = CM.DATA[CM.SpindleY1, CM.pRdy].Pos;
                                sCamViewPos[2] = CM.DATA[CM.SpindleZ1, CM.pRdy].Pos;
                                sCamViewPos[3] = C.Stage2.RdyY[1];  //sp y2
                                sCamViewPos[4] = DICING_.Pos[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].Z[0] + CMC.Is[CMC.MappingCameraSt2SP2Offset];

                                sCamViewPos[0] = sCamViewPos[0] - CMC.Is[CMC.Sp2St2_CamCutLineDistanceX];
                                sCamViewPos[3] = sCamViewPos[3] - CMC.Is[CMC.Sp2St2_CamCutLineDistanceY];
                                SpCamBlow((int)eSpindle.Sp2, true);
                            }
                            if (DEF.SawDir[(int)eTable.Stage2] == (int)eSawingDir.Down) sCamViewPos[0] -= CMD.Is[CMD.EndMarginZ2];
                            else sCamViewPos[0] += CMD.Is[CMD.StartMarginZ2];

                            //mapping cam view
                            int[] HairlineViewaxis = { CM.TableX2, CM.AlignY, CM.AlignZ, CM.SpindleZ1, CM.SpindleZ2 };
                            double[] HairlineViewPos = new double[5];
                            double[] HairLineViewSpd = { 500, 400, 10, 100, 100 };
                            double DicnigStageCenterX = CM.DATA[CM.TableX2, CM.pMappingCam_StageCenter].Pos;
                            double DicnigStageCenterY;
                            double CamStageCenterX;
                            double CamStageCenterY = CM.DATA[CM.AlignY, CM.pStage2_Center].Pos;
                            CBit.Set(th, CBit.MappingCam, CBit.MappingLCam, true, false, "정지 쏘잉 자리 확인 맵핑 고배율 카메라 전환 플로그 ON / 저배율 전환 플로그 OFF", false); // <= CBit.Set(th, CBit.MappingCam, true);
                            VISION_.SelectCamera = (int)eCAM.Mapping;
                            C.Cam.Grab_Live(true);
                            if (!CBit.Is[CBit.DualSp1Skip]) {
                                CamStageCenterX = CM.DATA[CM.TableX2, CM.pSpindle1Cam_StageCenter].Pos;
                                DicnigStageCenterY = CM.DATA[CM.SpindleY1, CM.pStage2_Center].Pos;
                                HairlineViewPos[0] = sCamViewPos[0] + (DicnigStageCenterX - CamStageCenterX);
                                HairlineViewPos[1] = sCamViewPos[1] + (CamStageCenterY - DicnigStageCenterY);
                            }
                            else {
                                CamStageCenterX = CM.DATA[CM.TableX2, CM.pSpindle2Cam_StageCenter].Pos;
                                DicnigStageCenterY = CM.DATA[CM.SpindleY2, CM.pStage2_Center].Pos;
                                HairlineViewPos[0] = sCamViewPos[0] + (DicnigStageCenterX - CamStageCenterX);
                                HairlineViewPos[1] = DicnigStageCenterY - (sCamViewPos[3] - CamStageCenterY);
                            }
                            HairlineViewPos[2] = DICING_.Pos[nSTAGE, CInt.Is[CInt.CurPi[nSTAGE]], CInt.Is[CInt.CurCh[nSTAGE]]].Z[0];
                            HairlineViewPos[3] = CM.DATA[CM.SpindleZ1, CM.pRdy].Pos;
                            HairlineViewPos[4] = CM.DATA[CM.SpindleZ2, CM.pRdy].Pos;
                            if (!MoveSawPos(th, HairlineViewaxis, HairlineViewPos, HairLineViewSpd, false, "ClsStage2Sub10_MoveDualStage2SawedLineViewPos", true, eTable.Stage2)) return;
                            C.Mapping.AirBlow(true);
                            VISION.CamProcess.KerfLight((int)eCAM.Mapping);
                            if (CBit.Is[CBit.Stage1MappingRun]) {
                                CBit.Set(th, CBit.ReCheckMappingAlign, true);
                            }
                            CBit.Set(th, CBit.HairlineSuccess, true);
                            Setting_CycleStop(C.Stage2.SetCuttingMode, false);
                        } // 카메라 위치로 이송.
                        break;

                    case 12:
                        if (CM.STS[CM.TableX2].bBusy || CM.STS[CM.TableT2].bBusy || CM.STS[CM.SpindleY1].bBusy || CM.STS[CM.SpindleZ1].bBusy || CM.STS[CM.SpindleY2].bBusy || CM.STS[CM.SpindleZ2].bBusy) return;
                        Setting_CycleStop(C.Stage2.SetCuttingMode, false);
                        CBit.Set(th, CBit.St2DicingCycleRun, false);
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
                CM.OPTION[CM.TableX2].DontStop = bFlag;
                CM.OPTION[CM.TableT2].DontStop = bFlag;
                CM.OPTION[CM.SpindleY1].DontStop = bFlag;
                CM.OPTION[CM.SpindleZ1].DontStop = bFlag;
                CM.OPTION[CM.SpindleY2].DontStop = bFlag;
                CM.OPTION[CM.SpindleZ2].DontStop = bFlag;
            }
            else { // 변경 해야 함!! sp1 또는 sp2
                CM.OPTION[CM.TableX2].DontStop = bFlag;
                CM.OPTION[CM.TableT2].DontStop = bFlag;
                CM.OPTION[CM.SpindleY2].DontStop = bFlag;
                CM.OPTION[CM.SpindleZ2].DontStop = bFlag;
            }
        }
    }
}