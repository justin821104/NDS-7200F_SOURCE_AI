using LIB_.DEFINE;
using Object;
using System;
using System.IO;
using System.Windows.Forms;

public class LAB_ : DATA_
{
    public static int nAICh         = 0;
    public static int nAIBoardNo    = 0;
    public static int nAIModulePos  = 0;
    public static uint nAIModuleID  = 0;
    public static uint iAIStatus    = 0;
    public static int iAIMoudleCnt  = 0;

    #region "모션 초기화"
    public static bool BOARD_INIALIZE() {
        try {
            string smsg = string.Empty;
            bBD = false;
            if (CAXL.AxlOpen(7) == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) smsg = "AZIN LIBRARY OEPN";
            else {
                smsg = "AzinLibraryOpenFail";
                bBD = true;
            }
            if (CAXL.AxlIsOpened() == 1)    smsg += " SUCCESS!";
            else                            bBD = true;
            LogWR_.SaveLogOperate(smsg, "MC");
            return !bBD;
        }
        catch (Exception ex) {
            bBD = true;
            LogWR_.SaveLogException("cAZIN -> BoardInialize", ex);
            return !bBD;
        }
    }
    public static bool LD_MotFile() {
        if (!File.Exists(PATH_.MotFILE)) {
            //CAXM.AxmMotSaveParaAll(pathMOTFILE);
            MessageBox.Show("Not found motion parameter file !");
            bBD = true;
            return false;
        }
        uint iRtn = CAXM.AxmMotLoadParaAll(PATH_.MotFILE);
        if (iRtn != 0) {
            MessageBox.Show("Set motion parameter file Fail! (" + iRtn.ToString() + ")");
            return false;
        }
        return true;
    }
    public static bool SetRingCount(int[] mt, int delay) {
        bool bStatus = true;
        for (int m = 0; m < CM.Cnt; m++) {
            for (int iChk = 0; iChk < mt.Length; iChk++) {
                if (m != mt[iChk]) continue;
                UTIL_.DELAY(100);
                CAXM.AxmStatusSetActPos(m, 0);
                CAXM.AxmStatusSetCmdPos(m, 0);
                UTIL_.DELAY(delay);
                uint nRtn = CAXM.AxmStatusSetPosType(m, 1, 360, 0);  //m축에 위치정보 표시 범위를 0~360으로 설정.
                if (nRtn != 0) bStatus = false;
            }
        }
        return bStatus;
    }
    public static bool SetAnlogInput() {
        //Analog Input (SIO-AI4RB) 4CH
        if (CAXA.AxaInfoGetModuleCount(ref nAICh) == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) {
            for (int i = 0; i < nAICh; i++) {
                //사용자가 원하는 시점에 AD컨버트 하는 모드로 설정
                if (CAXA.AxaInfoGetModule(i, ref nAIBoardNo, ref nAIModulePos, ref nAIModuleID) == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) {
                    CAXA.AxaiSetTriggerMode(0, 1);
                    CAXA.AxaiSetRange(i, 0.0, 5.0);
                }
            }
            return true;
        }
        else {
            MessageBox.Show("Analog 입력모듈을 찾을 수 없습니다.");
            return false;
        }
    }
    public static bool SetAnlogOutput() {
        if (CAXA.AxaInfoIsAIOModule(ref iAIStatus) == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) {
            if (CAXA.AxaInfoGetModuleCount(ref iAIMoudleCnt) == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) {
                for (int i = 0; i < 4; i++) { CAXA.AxaoSetRange(i, 0.0, 10.0); }
                return true;
            }
            else {
                MessageBox.Show("Not found analog chanel !"); //아날로그 채널 못 찾음.
                return false;
            }
        }
        else {
            MessageBox.Show("Not found analog board !"); //아날로그보드 없음.
            return false;
        }
    }
    public static bool SetMotRatio() {
        bool bRtn = true;
        for (int i = 0; i < CM.Ratio.Length; i++) {
            uint nRTN = CAXM.AxmStatusSetReadServoLoadRatio(CM.Ratio[i], 2);
            if (nRTN != 0) bRtn = false;
            UTIL_.DELAY(18);
        }
        return bRtn;
    }
    //N3MLIII-CNT2 모듈
    public static bool SetTriggerModule(int mCnt) {
        for (int i = 0; i < mCnt; i++) {
            CAXC.AxcMotSetMoveUnitPerPulse(i, 0.001);
            CAXC.AxcSignalSetEncReverse(i, 1);
            CAXC.AxcSignalSetEncInputMethod(i, 3);
            CAXC.AxcTriggerSetLevel(i, 1);
            CAXC.AxcTriggerSetTime(i, 100);
            CAXC.AxcStatusSetActPos(i, 0);
        }
        return true;
    }

    //1D 보정 테이블
    public static bool SetComprmsation(int axis, int Totalcount, double StartPosition, double[] dpPosition, double[] dpCorrection) {
        uint dwRollover = 0;
        uint dEnable;
        uint check;
        if (CM.STS[axis].CurrentPosition >= StartPosition - 0.1) {
            UTIL_.PrintMassage("1D 보정 시작위치 보다 작은 위치에서 하시오 !", false, true);
            return false;
        }

        double[] dpPos = new double[Totalcount];
        double[] dpCorr = new double[Totalcount];
        for (int i = 0; i < Totalcount; i++) {
            dpPos[i] = dpPosition[i];
            dpCorr[i] = dpCorrection[i];
        }
        dpCorr[0] = 0;
        dpCorr[Totalcount - 1] = 0;
        //  dpCorr[Totalcount - 2] = 0;
        bool NotSvon = true;
        // Totalcount 배열기준으로 -1해야함   
        if (CM.STS[axis].bSvOn) {
            NotSvon = false;
            Servo(axis, false);
            UTIL_.DELAY(500);
        }
        dEnable = 0;
        check = CAXM.AxmCompensationEnable(axis, dEnable);
        if (check != 0) UTIL_.PrintMassage("1D Calibration Initailize Fail !", false, true);
        UTIL_.DELAY(200);
        check = CAXM.AxmCompensationSet(axis, Totalcount - 1, StartPosition, dpPos, dpCorr, dwRollover);
        if (check != 0) UTIL_.PrintMassage("1D Calibration Data Fail !", false, true);
        //int Return =0;
        //check = CAXM.AxmCompensationGet(axis, ref Return, ref StartPosition, dpPos, dpCorr, ref dwRollover);
        UTIL_.DELAY(200);
        dEnable = 1;
        check = CAXM.AxmCompensationEnable(axis, dEnable);
        UTIL_.DELAY(200);
        if (check != 0) UTIL_.PrintMassage("1D Calibration 호출 실패 ! Restart!", false, true);
        if (!NotSvon) Servo(axis, true);
        LogWR_.SaveLogManual(CM.Name[axis] + " 1D CORRECTION [" + axis + "]", "1D SET");
        return true;
    }

    static public bool GetComprmsation(int axis) {
        uint dEnable = 1;
        CAXM.AxmCompensationIsEnable(axis, ref dEnable);
        return dEnable == 1 ? true : false; //t:적용, f:미적용
    }
    public static bool ResetComprmsation(int axis) {
        uint dEnable;
        uint check;
        if (GetComprmsation(axis)) {
            //UTIL_.PRINT_MASSAGE(MtName[axis] + ETC.NewLine + "이미 적용 되어 있어 리셋합니다!", false, true, false);
            dEnable = 0;
            Servo(axis, false);
            UTIL_.DELAY(500);
            check = CAXM.AxmCompensationEnable(axis, dEnable);
            Servo(axis, true);
            UTIL_.DELAY(500);
            LogWR_.SaveLogManual(CM.Name[axis] + " 1D RESET [" + axis + "]", "1D RESET");
        }
        else {
            //UTIL_.PRINT_MASSAGE(MtName[axis] + ETC.NewLine +  "Move to zero position !", false, true, false);
            int spd = 100;
            check = StartMove(axis, 0, spd, true);
            while (CM.STS[axis].bBusy) ;
            if (!LogWR_.Load1DData(axis)) {
                UTIL_.PrintMassage("LogWR_.Load1DData 함수 호출 실패 !", false, true);
                return false; //적용시는 데이터를 다시 갱신 
            }
            dEnable = 1;
        }
        if (check != 0) {
            //아진 함수 호출 실패!?
        }
        LogWR_.SaveLogManual(CM.Name[axis] + " 1D CORRECTION [" + axis + "]", "1D SET " + dEnable);
        return true;
    }
    #endregion "모션 초기화"

    #region "IO"
    //READ
    public static void ReadInput() {
        for (int i = 0; i < CDI.Module.Length; i++) {
            uint iVAL = 0;
            int iMODULE = CDI.Module[i];
            int iOFFSET = CDI.Offset[i];
            CAXD.AxdiReadInportWord(iMODULE, iOFFSET, ref iVAL);
            for (int j = 0; j < 16; j++) {
                int iNUM = (16 * i) + j;
                if ((iVAL & 1) == 1) CDI.Is[iNUM] = true;
                else CDI.Is[iNUM] = false;
                iVAL >>= 1;
            }
        }
    }
    public static void WriteOutput() {
        for (int i = 0; i < CDO.Module.Length; i++) {
            for (int j = 0; j < 16; j++) {
                int iNUM = (16 * i) + j;
                int iBIT = (16 * CDO.Offset[i]) + j;
                if (CDO.Is[iNUM]) CAXD.AxdoWriteOutportBit(CDO.Module[i], iBIT, 1);
                else CAXD.AxdoWriteOutportBit(CDO.Module[i], iBIT, 0);
                CDO.Old[iNUM] = CDO.Is[iNUM];
            }
        }
    }

    //INPUT
    public static uint GetInputWord(int iMODULE, int iOFFSET, ref uint uVAL) {
        return CAXD.AxdiReadInportWord(iMODULE, iOFFSET, ref uVAL);
    }
    public static bool GetInput(int i, ref eRTN eCHK) {
        //int Mod = i > InputNum[0] ? 1 : 0;
        int Mod = 0; //i > InputNum[0] ? 1 : 0;
        for (int m = 0; m < CDI.Module.Length; m++) {
            if (CDI.LastNum[m] >= i) {
                Mod = m;
                break;
            }
        }

        int Div16 = WRAP_.GET_IN((double)i / 16, true);
        int Mod16 = i % 16;
        if (Mod >= CDI.ModNum.Length || CDI.ModNum == null) {
            eCHK = eRTN.NotModule;
            return false;
        }

        int nModule = CDI.ModNum[Mod];
        int nOffset = (CDI.Offset[Div16] * 16) + Mod16;
        uint uValue = 0;
        if (0 != CAXD.AxdiReadInportBit(nModule, nOffset, ref uValue)) {
            eCHK = eRTN.ErrInMoudle;
            return false;
        }
        CDI.Is[i] = uValue == 1 ? true : false;
        eCHK = eRTN.Sucess;
        return CDI.Chk[i].ContactB ? !CDI.Is[i] : CDI.Is[i];
    }
    public static bool GetInput(int i) {
        int Mod = 0; //i > InputNum[0] ? 1 : 0;
        for (int m = 0; m < CDI.Module.Length; m++) {
            if (CDI.LastNum[m] > i) {
                Mod = m;
                break;
            }
        }

        int Div16 = WRAP_.GET_IN((double)i / 16, true);
        int Mod16 = i % 16;
        if (Mod >= CDI.ModNum.Length || CDI.ModNum == null) return false;

        int nModule = CDI.ModNum[Mod];
        int nOffset = (CDI.Offset[Div16] * 16) + Mod16;
        uint uValue = 0;
        if (0 != CAXD.AxdiReadInportBit(nModule, nOffset, ref uValue)) return false;
        CDI.Is[i] = uValue == 1 ? true : false;
        return CDI.Chk[i].ContactB ? !CDI.Is[i] : CDI.Is[i];
    }

    //OUTPUT
    public static uint SetOutputBit(int nMODULE, int nBIT, uint uVAL) {
        return CAXD.AxdoWriteOutportBit(nMODULE, nBIT, uVAL);
    }
    public static void PulseOn(int module, int port, int msec) {
        if (!bBD) CAXD.AxdoOutPulseOn(module, port, msec);
    }
    public static eRTN PulseOn(short i, int msec) {
        if (bBD) {
            WRAP_.OUTPUT(i, true);
            UTIL_.DELAY(msec);
            WRAP_.OUTPUT(i, false);
            return eRTN.Sucess;
        }
        int Mod = 0; //i > OutputNum[0] ? 1 : 0;
        for (int m = 0; m < CDO.ModNum.Length; m++) {
            if (CDO.LastNum[m] > i) {
                Mod = m;
                break;
            }
        }
        int Div16 = WRAP_.GET_IN((double)i / 16, true);
        int Mod16 = i % 16;
        if (Mod >= CDO.ModNum.Length || CDO.ModNum == null) return eRTN.NotModule;

        int nModule = CDO.ModNum[Mod];
        int nOffset = (CDO.Offset[Div16] * 16) + Mod16;
        uint uRTN = CAXD.AxdoOutPulseOn(nModule, nOffset, msec);
        if (uRTN != 0) return eRTN.ErrOutModule;
        return eRTN.Sucess;
    }
    public static void OutOn_(short i) {
        WRAP_.OUTPUT(i, true);
        if (!bBD) CAXD.AxdoWriteOutport(i, 1);
        WRAP_.OUTPUT(i, true);
    }
    public static void OutOff_(short i) {
        WRAP_.OUTPUT(i, false);
        if (!bBD) CAXD.AxdoWriteOutport(i, 0);
        WRAP_.OUTPUT(i, false);
    }
    public static void DoubleOut(short i, short j, bool b) {
        WRAP_.OUTPUT(i, b);
        WRAP_.OUTPUT(j, b);
        if (!bBD) {
            CAXD.AxdoWriteOutport(i, b ? 1 : (uint)0);
            CAXD.AxdoWriteOutport(j, b ? 1 : (uint)0);
        }
    }
    public static void ArrOut(short i, short j, bool b) {
        for (short k = i; k < j; k++) {
            WRAP_.OUTPUT(k, b);
            if (!bBD) CAXD.AxdoWriteOutport(k, b ? 1 : (uint)0);
        }
    }
    public static eRTN BitOut(short i, bool b) {
        if (bBD) {
            WRAP_.OUTPUT(i, b);
            return eRTN.Sucess;
        }
        int Mod = 0; //i > OutputNum[0] ? 1 : 0;
        for (int m = 0; m < CDO.ModNum.Length; m++) {
            if (CDO.LastNum[m] > i) {
                Mod = m;
                break;
            }
        }
        int Div16 = WRAP_.GET_IN((double)i / 16, true);
        int Mod16 = i % 16;
        if (Mod >= CDO.ModNum.Length || CDO.ModNum == null) return eRTN.NotModule;

        int nModule = CDO.ModNum[Mod];
        int nOffset = (CDO.Offset[Div16] * 16) + Mod16;
        uint uValue = 0;
        if (b) uValue = 1;

        uint uRTN = CAXD.AxdoWriteOutportBit(nModule, nOffset, uValue);
        if (uRTN != 0) return eRTN.ErrOutModule;
        WRAP_.OUTPUT(i, b);
        return eRTN.Sucess;
    }

    //ANALOG
    public static double GetAIVolt(int iCH) {
        double dVOLlt = 0;
        CAXA.AxaiSwReadVoltage(iCH, ref dVOLlt);
        return dVOLlt;
    }
    public static void SetAOVolt(int iCH, double dVOLT) {
        string sSetVOLT = (dVOLT * (0.416)).ToString("0.000");
        double dSetVOLT = double.Parse(sSetVOLT); //24V = 10V
        if (dSetVOLT > 10) dSetVOLT = 10;
        CAXA.AxaoWriteVoltage(iCH, dSetVOLT);
    }
    public static double GetAOVolt(int iCH) {
        double dVOLT = 0;
        CAXA.AxaoReadVoltage(iCH, ref dVOLT);
        return dVOLT;
    }
    public static void GetMultiVolt(int[] Ch, ref double[] dVolt) {
        try { CAXA.AxaiSwReadMultiVoltage(32, Ch, dVolt); }
        catch (Exception ex) {
            LogWR_.SaveLogException("Azin GetMulitVolt Reading Fail", ex);
        }
    }
    //AxaiSwReadMultiVoltage
    #endregion "IO"

    #region "MOTION"
    public static uint GetHomeSensor(int m) {
        uint upStatus = 0;
        CAXM.AxmHomeReadSignal(m, ref upStatus);
        return upStatus;
    }

    public static void GetLimitStatus(int m, ref uint uStopMode, ref uint uPLevel, ref uint uNLevel, ref uint uPStatus, ref uint uNStatus) {
        CAXM.AxmSignalGetLimit(m, ref uStopMode, ref uPLevel, ref uNLevel); // 리미트 셋팅 상태
        CAXM.AxmSignalReadLimit(m, ref uPStatus, ref uNStatus);
    }

    public static uint GetHomeResult(int m) {
        uint uHomeResult = 0;
        CAXM.AxmHomeGetResult(m, ref uHomeResult);
        return uHomeResult;
    }

    public static uint GetEMO(int m) {
        uint uStatus = 0;
        CAXM.AxmSignalReadStop(m, ref uStatus);
        return uStatus;
    }

    public static void OneShotTri(int i) {
        CAXM.AxmTriggerSetReset(i);
        CAXM.AxmTriggerSetTimeLevel(i, 100, 1, 1, 0);
        CAXM.AxmTriggerOneShot(i);
    }

    public static void OneShortTrigger(int ch, int delay) {
        OneShotTri(ch);
        UTIL_.DELAY(delay);
    }

    public static double GetMotorSpeed(int m) {
        double dCURSPEED = 0;
        CAXM.AxmStatusReadVel(m, ref dCURSPEED);
        return double.Parse(dCURSPEED.ToString("0.000"));
    }

    public static double GetCMDPos(int m) {
        double dCURPOS = 0;
        CAXM.AxmStatusGetCmdPos(m, ref dCURPOS);
        return double.Parse(dCURPOS.ToString("0.000"));
    }

    public static double GetActPos(int m) {
        double dCURPOS = 0, IDGap = 0, IDPos = 0;
        if (bBD) return CM.STS[m].CurrentPosition;

        if (CM.IsNotEncoder(m)) return GetCMDPos(m);
        CAXM.AxmStatusGetActPos(m, ref dCURPOS);
        for (int i = 0; i < CM.Axis1D.Length; i++) {
            if (m == CM.Axis1D[i]) {
                if (CM.Start1D[i] > dCURPOS) IDGap = 0;
                else CAXM.AxmCompensationGetCorrection(m, ref IDGap);

                CAXM.AxmStatusGetActPos(m, ref IDPos);
                dCURPOS = IDPos - IDGap;
            }
        }
        return double.Parse(dCURPOS.ToString("0.000"));
    }

    public static void MakeZero(int m, int delay) {
        UTIL_.DELAY(delay);
        CAXM.AxmStatusSetActPos(m, 0);
        CAXM.AxmStatusSetCmdPos(m, 0);
        UTIL_.DELAY(10);
    }

    public static void SetPosSynch(int m, int delay = 50) {
        UTIL_.DELAY(delay);
        double dACTPOS = GetActPos(m);
        CAXM.AxmStatusSetCmdPos(m, dACTPOS);
    }

    public static double GetRatio(int m) {
        double CurRatio = 0;
        if (!CM.IsNotServoRatio(m)) return CurRatio;
        CAXM.AxmStatusReadServoLoadRatio(m, ref CurRatio);
        CurRatio = double.Parse(string.Format("{0:000}", Math.Abs(CurRatio)));
        return CurRatio;
    }

    public static uint GetSV(int m) {
        uint uStatus = 0;
        CAXM.AxmSignalIsServoOn(m, ref uStatus);
        return uStatus;
    }

    public static bool SvOn(int m) {
        if (CM.STS[m].bAlram) return false;
        CAXM.AxmSignalServoOn(m, 1);
        SetPosSynch(m, 500);
        return true;
    }
    public static bool AllSvOn() {
        uint status = 0;
        for (int m = 0; m < CM.Cnt; m++) {
            if (CM.IsNot(m) || !CM.enableHome[m]) continue;
            if (CM.STS[m].bAlram) return false;
            if (bBD) {
                CM.STS[m].bSvOn = true;
            }
            else {
                CAXM.AxmSignalIsServoOn(m, ref status);
                if (status == 1) continue;
                CAXM.AxmSignalServoOn(m, 1);
            }
        }
        UTIL_.DELAY(1000);
        for (int m = 0; m < CM.Cnt; m++) {
            if (CM.IsNot(m) || bBD) continue;
            SetPosSynch(m);
        }
        UTIL_.DELAY(100);
        return true;
    }
    public static void Servo(int m, bool bValue) {
        uint iValue = bValue ? (uint)1 : (uint)0;
        CAXM.AxmSignalServoOn(m, iValue);
    }
    public static void Servo(int m, uint value) { CAXM.AxmSignalServoOn(m, value); }
    public static bool SvOff(int m) {
        if (eMCStatus == eMachineStatus.AUTO || eMCStatus == eMachineStatus.INITIAL) return false;
        if (bBD) return false;
        CAXM.AxmSignalServoOn(m, 0);
        return true;
    }

    public static uint GetAlarm(int m) {
        uint upStatus = 0;
        CAXM.AxmSignalReadServoAlarm(m, ref upStatus);
        return upStatus;
    }

    public static void AlarmReset(int m) {
        CAXM.AxmSignalServoAlarmReset(m, 1);
        UTIL_.DELAY(200);
        CAXM.AxmSignalServoAlarmReset(m, 0);
    }
    public static void AllAlarmClear() {
        for (int i = 0; i < CM.Cnt; i++) {
            if (CM.STS[i].bAlram) {
                CAXM.AxmSignalServoAlarmReset(i, 1);
                UTIL_.DELAY(200);
                CAXM.AxmSignalServoAlarmReset(i, 0);
            }
        }
    }

    public static uint GetRrady(int m) {
        uint uOn = 0;
        CAXM.AxmSignalReadInputBit(m, 2, ref uOn);
        return uOn;
    }

    public static bool Rdy(int m) {
        uint mBUSY = 0;
        if (!bBD || !CM.STS[m].bAlram) {
            CAXM.AxmStatusReadInMotion(m, ref mBUSY);
            return mBUSY == 0 ? false : true;
        } //T:RDY(구동) , F:NOT RDY(미구동)
        return false;
    }

    public static bool Busy(int m) {
        uint mBUSY = 0;
        if (bBD || (CM.STS[m].bAlram && CM.enableHome[m])) return false;
        CAXM.AxmStatusReadInMotion(m, ref mBUSY);
        return mBUSY == 1 ? true : false; //T:MOVING, F:NOT MOVING
    }

    public static bool EStop(int m, string sHistory, bool bDelay = false) {
        string sDATE = DateTime.Now.ToString() + " " + ETC.CrLf;
        if (eMCStatus == eMachineStatus.EMSSTOP) {
            CAXM.AxmMoveEStop(m);
            CM.STS[m].strStop = sDATE + sHistory + ETC.NewLine + "EMS STOP !";
            return false;
        }
        if (!Busy(m) || (CM.OPTION[m].DontStop && eMCStatus == eMachineStatus.AUTO)) return false;
        CBit.Is[CBit.JogMove] = false;
        CAXM.AxmMoveEStop(m);
        CM.STS[m].strStop = sDATE + sHistory;
        if (bDelay) UTIL_.DELAY(100);
        return true;
    }
    public static bool SStop(int m, string sHistory, bool bDelay = false) {
        string sDATE = DateTime.Now.ToString() + " " + ETC.CrLf;
        if (eMCStatus == eMachineStatus.EMSSTOP) {
            CAXM.AxmMoveEStop(m);
            CM.STS[m].strStop = sDATE + sHistory + ETC.NewLine + "EMS STOP !";
            return false;
        }
        if (!Busy(m) || (CM.OPTION[m].DontStop && eMCStatus == eMachineStatus.AUTO)) return false;
        CBit.Is[CBit.JogMove] = false;
        CAXM.AxmMoveSStop(m);
        CM.STS[m].strStop = sDATE + sHistory;
        if (bDelay) UTIL_.DELAY(100);
        return true;
    }

    public static bool Intk_JogMappingCamDoor(int m) {
        if (m == CM.AlignZ && CMC.Is[CMC.UseMappingCamDoorManual] == (int)eUSE.Use && InfoMappingCamShutter == (int)eUSE.Use) {
            if (!CDO.Is[CDO.MappingCam_ShutterOpen] || CDO.Is[CDO.MappingCam_ShutterClose]) {
                CW.View(-1, CW.Intk_MappingCamZMove, "MAPPING CAM SHUTTER NOT OPEN !!");
                return false;
            } // CDI.MappingCam_ShutterOpen, CDI.MappingCam_ShutterClose
        } //맵핑 카메라 z축 cw + 방향으로 이송 전에 맵핑 카메라 도어 오픈 상태 확인 !!
        return true;
    }
    public static eRTN JogCcw(int mt, double spd) {
        if (eMCStatus == eMachineStatus.AUTO || !CM.STS[mt].bSvOn) return eRTN.Fail;
        if (!CBit.Is[CBit.MasterJog])
        {
            if (!CM.STS[mt].bHomeComplete) return eRTN.Fail;
        }
        if (spd > CM.SoftData[mt].MaxSpd) spd = CM.SoftData[mt].MaxSpd;
        if (bMAINT || bDoorOpen) if (spd > 10) spd = 10;
        double TPos = CM.SoftData[mt].CcwSoftLimit;
        bool bROTATE_MT = false;

        CAXM.AxmMotSetAbsRelMode(mt, 0); //절대좌표 이송
        for (int i = 0; i < CM.RingCount.Length; i++) {
            if (CM.RingCount == null) break;
            if (mt == CM.RingCount[i]) bROTATE_MT = false;
        }
        CBit.Is[CBit.JogMove] = true;
        if (bROTATE_MT) { CAXM.AxmMoveVel(mt, -spd, spd * 7, spd * 7); }
        else { CAXM.AxmMoveStartPos(mt, TPos, spd, spd * 7, spd * 7); }
        return eRTN.Sucess;
    }
    public static eRTN JogCw(int mt, double spd) {
        if (eMCStatus == eMachineStatus.AUTO || !CM.STS[mt].bSvOn) return eRTN.Fail;
        if (!CBit.Is[CBit.MasterJog]) {
            if (!CM.STS[mt].bHomeComplete) return eRTN.Fail;
        }
        if (CE.CheckCwJog(mt, spd) < 0) return eRTN.Fail;
        if (!Intk_JogMappingCamDoor(mt)) return eRTN.Fail;

        if (spd > CM.SoftData[mt].MaxSpd) spd = CM.SoftData[mt].MaxSpd;
        if (bMAINT || bDoorOpen) if (spd > 10) spd = 10;
        double TPos = CM.SoftData[mt].CwSoftLimit;
        bool bROTATE_MT = false;

        CAXM.AxmMotSetAbsRelMode(mt, 0); //절대좌표 이송
        for (int i = 0; i < CM.RingCount.Length; i++) {
            if (CM.RingCount == null) break;
            if (mt == CM.RingCount[i]) bROTATE_MT = false;
        }
        CBit.Is[CBit.JogMove] = true;
        if (bROTATE_MT) { CAXM.AxmMoveVel(mt, spd, spd * 7, spd * 7); }
        else { CAXM.AxmMoveStartPos(mt, TPos, spd, spd * 7, spd * 7); }
        return eRTN.Sucess;
    }
    public static eRTN ManualJog(int mt, double spd, double Distance) {
        if (eMCStatus == eMachineStatus.AUTO || !CM.STS[mt].bSvOn) return eRTN.Fail;
        if (!CM.STS[mt].bHomeComplete) return eRTN.Fail;

        double curPos = CM.STS[mt].CurrentPosition;
        if (curPos < Distance) {
            if (!Intk_JogMappingCamDoor(mt)) return eRTN.Fail;
        } // cw + 방향으로 가면 맵핑 카메라 z축 확인 !

        if (spd > CM.SoftData[mt].MaxSpd) spd = CM.SoftData[mt].MaxSpd;
        if (bMAINT || bDoorOpen) if (spd > 10) spd = 10;
        bool bROTATE_MT = false;

        if (CM.SoftData[mt].CcwSoftLimit > Distance)    return eRTN.Fail;
        if (CM.SoftData[mt].CwSoftLimit < Distance)     return eRTN.Fail;

        CAXM.AxmMotSetAbsRelMode(mt, 0); //절대좌표 이송
        for (int i = 0; i < CM.RingCount.Length; i++) {
            if (CM.RingCount == null) break;
            if (mt == CM.RingCount[i]) bROTATE_MT = false;
        }

        CBit.Is[CBit.JogMove] = true;
        if (bROTATE_MT) { CAXM.AxmMoveVel(mt, spd, spd * 7, spd * 7); }
        else { CAXM.AxmMovePos(mt, Distance, spd, spd * 7, spd * 7); }
        return eRTN.Sucess;
    }
    public static eRTN MutiJog(int[] mt, double[] spd, int[] dir) {
        if (eMCStatus == eMachineStatus.AUTO) return eRTN.Fail;
        double[] AccDec = new double[mt.Length];

        for (int i = 0; i < mt.Length; i++)
        {
            if (spd[i] > CM.SoftData[mt[i]].JogHighSpd) spd[i] = CM.SoftData[mt[i]].JogHighSpd;
            if (spd[i] < CM.SoftData[mt[i]].JogLowSpd) spd[i] = CM.SoftData[mt[i]].JogLowSpd;
            AccDec[i] = spd[i] * 10;
        }
        string s = "";
        for (int i = 0; i < mt.Length; i++)
        {
            s += CM.Name[mt[i]] + " / " + string.Format("{0:0.000}", spd[i]) + "mm/Sec / "
            + string.Format("{0:0.000}", CM.STS[mt[i]].CurrentPosition) + "mm ";
        }
        LogWR_.SaveLogManual(s, "MUTI-JOG");
        double[] TPos = new double[mt.Length];
        for (int i = 0; i < mt.Length; i++)
        {
            if (dir[i] == 0)
            {
                TPos[i] = CM.SoftData[mt[i]].CcwSoftLimit;
            }
            else
            {
                TPos[i] = CM.SoftData[mt[i]].CwSoftLimit;
            }
        }
        switch (true)
        {
            default:
                CBit.Is[CBit.JogMove] = true;
                uint Rtn = CAXM.AxmMoveStartMultiPos(mt.Length, mt, TPos, spd, AccDec, AccDec);
                if (Rtn != 0) return eRTN.MotionLib_Fail;
                break;
        }
        return eRTN.Sucess;
    }

    public static bool Intk_PitchMappingCamDoor(int m) {
        if (m == CM.AlignZ && CMC.Is[CMC.UseMappingCamDoorManual] == (int)eUSE.Use && InfoMappingCamShutter == (int)eUSE.Use) {
            if (!CDO.Is[CDO.MappingCam_ShutterOpen] || CDO.Is[CDO.MappingCam_ShutterClose]) {
                CW.View(-1, CW.Intk_MappingCamZMove, "MAPPING CAM SHUTTER NOT OPEN !!");
                return false;
            } // CDI.MappingCam_ShutterOpen, CDI.MappingCam_ShutterClose
        } //맵핑 카메라 z축 cw + 방향으로 이송 전에 맵핑 카메라 도어 오픈 상태 확인 !!
        return true;
    }
    public static eRTN PitchCcw(int mt, double spd, double pitch) {
        if (eMCStatus == eMachineStatus.AUTO || !CM.STS[mt].bSvOn || !CM.STS[mt].bHomeComplete || pitch <= 0) return eRTN.Fail;
        if (spd > CM.SoftData[mt].MaxSpd) spd = CM.SoftData[mt].MaxSpd;
        if (bMAINT || bDoorOpen) if (spd > 10) spd = 10;
        double TPos = GetCMDPos(mt) - pitch;

        if (CM.SoftData[mt].CcwSoftLimit > TPos) return eRTN.Fail;

        CAXM.AxmMotSetAbsRelMode(mt, 0); //절대모드 = 0 , 상대모드 = 1
        CAXM.AxmMoveStartPos(mt, TPos, spd, spd * 7, spd * 7);
        return eRTN.Sucess;
    }
    public static eRTN PitchCw(int mt, double spd, double pitch) {
        if (eMCStatus == eMachineStatus.AUTO || !CM.STS[mt].bSvOn || !CM.STS[mt].bHomeComplete || pitch <= 0) return eRTN.Fail;
        if (!Intk_PitchMappingCamDoor(mt)) return eRTN.Fail;
        if (spd > CM.SoftData[mt].MaxSpd) spd = CM.SoftData[mt].MaxSpd;
        if (bMAINT || bDoorOpen) if (spd > 10) spd = 10;
        double TPos = GetCMDPos(mt) + pitch;

        if (CM.SoftData[mt].CwSoftLimit < TPos) return eRTN.Fail;
        //위에 내용은 현재 위치에서 피치 값을 더하므로 항시 절대모드로 해야 해서 주석 풀음.

        CAXM.AxmMotSetAbsRelMode(mt, 0); //절대모드 = 0 , 상대모드 = 1
        CAXM.AxmMoveStartPos(mt, TPos, spd, spd * 7, spd * 7);
        return eRTN.Sucess;
    }
    public static eRTN Pitch(int mt, double spd, double pitch) {
        if (eMCStatus == eMachineStatus.AUTO || !CM.STS[mt].bSvOn || !CM.STS[mt].bHomeComplete || pitch == 0) return eRTN.Fail;
        if (spd > CM.SoftData[mt].MaxSpd) spd = CM.SoftData[mt].MaxSpd;
        if (bMAINT || bDoorOpen) if (spd > 10) spd = 10;
        double TPos = GetCMDPos(mt) + pitch;

        double curPos = CM.STS[mt].CurrentPosition;
        if (curPos < TPos) {
            if (!Intk_JogMappingCamDoor(mt)) return eRTN.Fail;
        } // cw + 방향으로 가면 맵핑 카메라 z축 확인 !

        if (CM.SoftData[mt].CwSoftLimit < TPos) return eRTN.Fail;
        if (CM.SoftData[mt].CcwSoftLimit > TPos) return eRTN.Fail;

        CAXM.AxmMotSetAbsRelMode(mt, 0); //절대모드 = 0 , 상대모드 = 1
        CAXM.AxmMoveStartPos(mt, TPos, spd, spd * 7, spd * 7);
        return eRTN.Sucess;
    }
    public static eRTN ManualPitch(int mt, double spd, double pitch) {
        if (eMCStatus == eMachineStatus.AUTO || !CM.STS[mt].bSvOn || !CM.STS[mt].bHomeComplete || pitch == 0) return eRTN.Fail;
        if (spd > CM.SoftData[mt].MaxSpd) spd = CM.SoftData[mt].MaxSpd;
        if (bMAINT || bDoorOpen) if (spd > 10) spd = 10;
        double TPos = GetCMDPos(mt) + pitch;

        double curPos = CM.STS[mt].CurrentPosition;
        if (curPos < TPos) {
            if (!Intk_JogMappingCamDoor(mt)) return eRTN.Fail;
        } // cw + 방향으로 가면 맵핑 카메라 z축 확인 !

        if (CM.SoftData[mt].CwSoftLimit < TPos) return eRTN.Fail;
        if (CM.SoftData[mt].CcwSoftLimit > TPos) return eRTN.Fail;
        CAXM.AxmMovePos(mt, TPos, spd, spd * 7, spd * 7);
        return eRTN.Sucess;
    }
    public static eRTN MutiPitch(int[] mt, double[] spd, double[] pitch, int[] dir) {
        if (eMCStatus == eMachineStatus.AUTO && !CW.ConfirmUser[CW.RunningMassage].useable) return eRTN.Fail; //211118 HK RUN 중 얼라인 경고 발생 시 OPERTOR 화면에서 PITCH 이송 가능하게!
        if (eLevelMainSw == eMainLevel.AUTO) return eRTN.Fail; //211119 HK RUN 중 얼라인 경고 발생 시 AUTO 화면에서는 안되게
        double[] TPos = new double[mt.Length];
        double[] AccDec = new double[mt.Length];
        double[] TPitch = new double[mt.Length];
        string s = "";
        for (int i = 0; i < mt.Length; i++) {
            if (!CM.STS[mt[i]].bSvOn || !CM.STS[mt[i]].bHomeComplete) return eRTN.Fail;
            if (CM.STS[mt[i]].bBusy) return eRTN.Fail;

            TPitch[i] = pitch[i];
            if (spd[i] > CM.SoftData[mt[i]].MaxSpd) spd[i] = CM.SoftData[mt[i]].MaxSpd;
            if (pitch[i] > CM.SoftData[mt[i]].MaxPitch) TPitch[i] = CM.SoftData[mt[i]].MaxPitch;

            AccDec[i] = spd[i] * 10;
            if (dir[i] == 0) {
                TPos[i] = CM.STS[mt[i]].CurrentPosition - TPitch[i];
                if (CM.SoftData[mt[i]].CcwSoftLimit > TPos[i]) return eRTN.Fail;
            } //+
            else {
                TPos[i] = CM.STS[mt[i]].CurrentPosition + TPitch[i];
                if (CM.SoftData[mt[i]].CwSoftLimit < TPos[i]) return eRTN.Fail;
            } //-

            s = CM.Name[i] + " / " + string.Format("{0:0.0000}", spd) + "mm/Sec / "
               + string.Format("{0:0.0000}", pitch[i]) + "mm Pitch / " + string.Format("{0:0.0000}", CM.STS[mt[i]].CurrentPosition) + "mm";

            s += dir[i] == 0 ? " [M]" : " [P]";
        }
        LogWR_.SaveLogManual(s, "MUTI-PITCH");
        uint rtn = CAXM.AxmMoveStartMultiPos(mt.Length, mt, TPos, spd, AccDec, AccDec);
        return rtn != 0 ? eRTN.Fail : eRTN.Sucess;
    }

    public static bool MT_HOME(int m) {
        CM.STS[m].bHomeComplete = false;
        if (!CM.enableHome[m])
        {
            CM.CMD[m].CMDHome = true;
            return true;
        }
        if (CM.STS[m].bAlram && CM.enableHome[m])
        {
            CM.CMD[m].CMDReset = true;
            AlarmReset(m);
        }
        if (CM.STS[m].bAlram && CM.enableHome[m])
        {
            CM.STS[m].bErrHome = true;
            CM.STS[m].bHomming = false;
            CE.OnErrMotion(m, CE.eHOME);
            return false;
        }
        if (Busy(m))
        {
            SStop(m, "MT_HOME -> MTBUSY STOP");
            CE.OnErrMotion(m, CE.eHOME);
            return false;
        }
        if (!CM.STS[m].bSvOn)
        {
            SvOn(m);
            UTIL_.DELAY(100);
            if (!CM.STS[m].bSvOn && !CM.IsNotEncoder(m))
            {
                CE.OnErrMotion(m, CE.eHOME);
                return false;
            }
        }

        if (m == CM.SpindleY1)
        {
            CBit.Is[CBit.ChkSt1_Sp1CamHirLine] = false;
            CBit.Is[CBit.ChkSt2_Sp1CamHirLine] = false;
        }
        if (m == CM.SpindleY2)
        {
            CBit.Is[CBit.ChkSt1_Sp2CamHirLine] = false;
            CBit.Is[CBit.ChkSt2_Sp2CamHirLine] = false;
        }
        if (UTIL_.CurrentLocationHome(m)) return true;// 현재 위치에서 홈

        int dir = 0;
        uint sig = 0, z = 0;
        double ct = 0, ost = 0;
        uint uRTN = CAXM.AxmHomeGetMethod(m, ref dir, ref sig, ref z, ref ct, ref ost);
        if (uRTN != 0)
        {
            CE.OnErrMotion(m, CE.eHOME);
            return false;
        }
        CM.STS[m].strHome = "HOME START";
        CM.STS[m].bHomeComplete = false;
        CM.STS[m].bErrHome = false;
        CM.STS[m].bHomming = true;
        uRTN = CAXM.AxmHomeSetStart(m);
        if (uRTN != 0)
        {
            CE.OnErrMotion(m, CE.eHOME);
            return false;
        }
        CM.CMD[m].CMDHome = true;
        return true;
    }

    public static uint SetMoveMode(int m, uint uAbsRelMode) {
        return CAXM.AxmMotSetAbsRelMode(m, uAbsRelMode); // POS_ABS_MODE '0' - 절대 좌표계/POS_REL_MODE '1' - 상대 좌표계 
    }
    public static uint SetProfileMode(int m, uint uProfileMode) {
        // 지정 축의 구동 속도 프로파일 모드를 설정한다.
        // ProfileMode : SYM_TRAPEZOIDE_MODE    '0' - 대칭 Trapezode
        //               ASYM_TRAPEZOIDE_MODE   '1' - 비대칭 Trapezode
        //               QUASI_S_CURVE_MODE     '2' - 대칭 Quasi-S Curve
        //               SYM_S_CURVE_MODE       '3' - 대칭 S Curve
        //               ASYM_S_CURVE_MODE      '4' - 비대칭 S Curve
        //               SYM_TRAP_M3_SW_MODE    '5' - 대칭 Trapezode : MLIII 내부 S/W Profile
        //               ASYM_TRAP_M3_SW_MODE   '6' - 비대칭 Trapezode : MLIII 내부 S/W Profile
        //               SYM_S_M3_SW_MODE       '7' - 대칭 S Curve : MLIII 내부 S/W Profile
        //               ASYM_S_M3_SW_MODE      '8' - asymmetric S Curve : MLIII 내부 S/W Profile
        return CAXM.AxmMotSetProfileMode(m, uProfileMode);
    }
    public static uint SetProfileMode(int[] m, uint uProfileMode) {
        uint uRtn = 0;
        for (int i = 0; i < m.Length; i++) {
            uRtn = CAXM.AxmMotSetProfileMode(m[i], uProfileMode);
        }
        return uRtn;
    }

    public static uint SetOverrideVel(int m, double s) {
        //return CAXM.AxmOverrideAccelVelDecel(m, s, s * 7, s * 7);
        return CAXM.AxmOverrideVel(m, s);
    }
    public static uint OverrideMove(int m, double s, double maxspd) {
        //CAXM.AxmMotSetMinVel(m, s < 10 ? 0.01 : 10);
        CAXM.AxmOverrideSetMaxVel(m, maxspd);
        return CAXM.AxmMoveVel(m, s, s * 7, s * 7);
    }

    public static uint MoveVal(int m, double s) {
        //CAXM.AxmMotSetMinVel(m, s < 10 ? 0.01 : 10);
        return CAXM.AxmMoveVel(m, s, s * 10, s * 10);
    }
    public static uint StartMove(int m, double p, double s, bool Delay = false, int nDelay = 18) {
        uint dwEnd = CAXM.AxmMoveStartPos(m, p, s, s * 10, s * 10); // 펄스가 출력되는 시점에서 함수를 벗어난다.
        if (Delay) {
            nDelay = CMC.Is[CMC.DirectMoveDeley] < 15 ? nDelay : (int)CMC.Is[CMC.DirectMoveDeley];
            UTIL_.DELAY(nDelay);
        }
        return dwEnd;
    }
    public static void StartMove(int[] m, double[] p, double[] s, bool Delay = false, int nDelay = 18) {
        for (int i = 0; i < m.Length; i++) {
            CAXM.AxmMoveStartPos(m[i], p[i], s[i], s[i] * 10, s[i] * 10);
        }
        if (Delay) {
            nDelay = CMC.Is[CMC.DirectMoveDeley] < nDelay ? nDelay : (int)CMC.Is[CMC.DirectMoveDeley];
            UTIL_.DELAY(nDelay);
        }
    }
    public static uint MoveStart(int m, double pos, double spd, double acc, double dec) {
        return CAXM.AxmMoveStartPos(m, pos, spd, acc, dec); // 펄스가 출력되는 시점에서 함수를 벗어난다.
    }
    public static uint MovePos(int m, double pos, double spd, double acc, double dec) {
        return CAXM.AxmMovePos(m, pos, spd, acc, dec); // 펄스 출력이 종료되는 시점에서 함수를 벗어난다
    }
    public static uint MoveMutiPos(int[] m, double[] pos, double[] spd, double[] acc, double[] dec) {
        //for (int i = 0; i < m.Length; i++)  CAXM.AxmMotSetMinVel(m[i], 5);
        return CAXM.AxmMoveStartMultiPos(m.Length, m, pos, spd, acc, dec);  // 함수를 실행하면 해당 Motion 동작을 시작한 후 Motion 이 완료될때까지 기다리지 않고 바로 함수를 빠져나간다."
    }
    public static uint MoveMutiLinePos(int[] m, double[] pos, double spd, double acc, double dec, uint uAbsRelMode) {
        uint lPosSize = (uint)pos.Length;
        int lCoordinate = 0;
        //for (int i = 0; i < m.Length; i++) CAXM.AxmMotSetMinVel(m[i], 5);

        CAXM.AxmContiWriteClear(lCoordinate);
        CAXM.AxmContiSetAxisMap(lCoordinate, lPosSize, m);
        CAXM.AxmContiSetAbsRelMode(lCoordinate, uAbsRelMode);
        uint uRTN = CAXM.AxmLineMove(lCoordinate, pos, spd, acc, dec);
        return uRTN;
    }
    public static uint MoveOverrideVel(int m, double Pos, double Vel, double Acc, double Dec, double[] ArrPos, double[] ArrSpd, int Target, uint OverrideMode, double OverrideMaxSpd) {
        int CntPos = ArrPos.Length;
        CAXM.AxmOverrideSetMaxVel(m, OverrideMaxSpd);
        uint uRTN = CAXM.AxmOverrideVelAtMultiPos(m, Pos, Vel, Acc, Dec, CntPos, ArrPos, ArrSpd, Target, OverrideMode);
        return uRTN;
    }

    public static uint MoveOverrideVel(int m, double Pos, double Vel, double Acc, double Dec, double OverPos, double OverVel, int lTarget) {
        //CAXM.AxmMotSetMinVel(m, Vel < 10 ? 0.01 : 10);
        CAXM.AxmOverrideSetMaxVel(m, 2000);
        return CAXM.AxmOverrideVelAtPos(m, Pos, Vel, Acc, Dec, OverPos, OverVel, lTarget);
    }

    //스핀들1개로 컷팅시 (싱글/듀얼 스핀들1개 스킵)
    public static bool MoveContiStarAxis(int ContiCnt, int[] m, int ArrayCount, double[] px, double[] pz, double v, string cmd, bool ZUp = false, eTable stage = eTable.All) {
        //ContiCnt 연속 보간 그룹 개수 : 0이 1개임.
        //m : 축 들의 보드 넘버
        //px : 첫번째 축의 위치 값.
        //pz : 두번째 축의 위치 값
        //위의 첫번째,두번째 축의 위치 값의 개수는 같다.

        double[] dPOS = new double[2];
        uint uRST = CAXM.AxmContiWriteClear(0); //버퍼 정보 Clear
        uRST = CAXM.AxmContiSetAxisMap(ContiCnt, (uint)m.Length, m); //
        uRST = CAXM.AxmContiSetAbsRelMode(ContiCnt, 0); //0:절대 좌표, 1:상태좌표 입력
        uRST = CAXM.AxmContiBeginNode(ContiCnt); // 좌표 입력 전 함수

        for (int n = 0; n < ArrayCount; n++) {
            dPOS[0] = px[n];
            dPOS[1] = pz[n];
            uRST = CAXM.AxmLineMove(ContiCnt, dPOS, v, v * 7, v * 7);
        }
        uRST = CAXM.AxmContiEndNode(ContiCnt);
        uRST = CAXM.AxmContiSetAbsRelMode(ContiCnt, 0); //0:절대 좌표, 1:상태좌표 입력

        //2번째 인자 : uProfileset (CONTI_NODE_VELOCITY(0) : 연속 보간 사용, CONTI_NODE_MANUAL(1) : 프로파일 보간 사용 , CONTI_NODE_AUTO(2) : 자동 프로파일 보간)
        //3번째 인자 : 2번째 프로파일 값이 2(자동 보정 기능) 이였을대 속도보상 모드 데이터
        uint dwEnd = CAXM.AxmContiStart(ContiCnt, 0, 0);
        if (0 != dwEnd) {
            string serr = "SvStop(MoveContiStarAxis2 → Fail) " + ETC.CrLf + "dwEnd = " + dwEnd.ToString();
            for (int i = 0; i < m.Length; i++)
            {
                CM.CHK[m[i]].errLog += serr + ETC.CrLf;
            }
            WRAP_.MT_ARRAY_STOP(m, serr);
            LogWR_.SaveMotionErrorLog(m, serr + " -> " + cmd);
            CE.OnErrMotion(m[0], CE.eMotMOVE);
            if (ZUp) CBit.Is[CBit.SpindleZUp[(int)stage]] = true;
            return false;
        }
        UTIL_.DELAY(77);
        return true;
    }
    //듀얼
    public static bool MoveContiStarAxis(int ContiCnt, int[] m, int ArrayCount, double[] px, double[] pz1, double[] pz2, double v, bool ZUp = false, eTable stage = eTable.All) {
        //m 연속 보간 그룹 개수 : 0이 1개임.
        //AxisNumber : 축 들의 보드 넘버
        //px : 첫번째 축의 위치 값.
        //pz1 : 두번째 축의 위치 값
        //pz2 : 세번째 축의 위치 값
        //위의 첫번째,두번째 축의 위치 값의 개수는 같다.
        double[] dPOS = new double[3];

        if (bBD) {
            string x_pos = "";
            for (int n = 0; n < ArrayCount; n++) {
                x_pos += n.ToString() + "=" + px[n].ToString();
                if (n < ArrayCount - 1) x_pos += ",";
            }
            LogWR_.DEBUG_PRINT("Slip Moving (" + ArrayCount.ToString() + ") : " + x_pos);
            UTIL_.DELAY(1000);
            for (int n = 0; n < ArrayCount; n++) {
                CM.STS[m[0]].CurrentPosition = px[n];
                CM.STS[m[1]].CmdPosition = pz1[n];
                CM.STS[m[2]].CmdPosition = pz2[n];
                UTIL_.DELAY(500);
            }
            for (int n = 0; n < m.Length; n++) {
                CM.OPTION[m[n]].DontStop = false;
                UTIL_.DELAY(500);
            }
            LogWR_.DEBUG_PRINT("Slip x moved...");
            UTIL_.DELAY(1000);
            return true;
        }

        uint uRST = CAXM.AxmContiWriteClear(ContiCnt); //버퍼 정보 Clear
        uRST = CAXM.AxmContiSetAxisMap(ContiCnt, (uint)m.Length, m); //
        uRST = CAXM.AxmContiSetAbsRelMode(ContiCnt, 0); //0:절대 좌표, 1:상태좌표 입력
        uRST = CAXM.AxmContiBeginNode(ContiCnt); // 좌표 입력 전 함수
        for (int n = 0; n < ArrayCount; n++) {
            dPOS[0] = px[n];
            dPOS[1] = pz1[n];
            dPOS[2] = pz2[n];
            uRST = CAXM.AxmLineMove(ContiCnt, dPOS, v, v * 7, v * 7);
        }
        uRST = CAXM.AxmContiEndNode(ContiCnt);
        uRST = CAXM.AxmContiSetAbsRelMode(ContiCnt, 0); //0:절대 좌표, 1:상태좌표 입력
        //2번째 인자 : uProfileset (CONTI_NODE_VELOCITY(0) : 연속 보간 사용, CONTI_NODE_MANUAL(1) : 프로파일 보간 사용 , CONTI_NODE_AUTO(2) : 자동 프로파일 보간)
        //3번째 인자 : 2번째 프로파일 값이 2(자동 보정 기능) 이였을대 속도보상 모드 데이터
        uint dwEnd = CAXM.AxmContiStart(ContiCnt, 0, 0);
        if (0 != dwEnd) {
            string serr = "SvStop(MoveContiStarAxis2 → Fail) " + ETC.CrLf + "dwEnd = " + dwEnd.ToString();
            for (int i = 0; i < m.Length; i++) {
                CM.CHK[m[i]].errLog += serr + ETC.CrLf;
            }
            WRAP_.MT_ARRAY_STOP(m, serr);
            LogWR_.SaveMotionErrorLog(m, serr + " -> MoveContiStarAxis Fail");
            CE.OnErrMotion(m[0], CE.eMotMOVE);
            if (ZUp) CBit.Is[CBit.SpindleZUp[(int)stage]] = true;
            return false;
        }
        UTIL_.DELAY(77);
        return true;
    }

    public static bool DirectStartMove(int m, double p, double v, string cmd, bool bNotSpdChange, bool ZUp = false, eTable stage = eTable.All) {
        CAXM.AxmMotSetAbsRelMode(m, 0); //절대모드 = 0 , 상대모드 = 1
        CAXM.AxmMotSetProfileMode(m, 0); //대칭Trapezode = 0, 비대칭Trapezode = 1, 대칭 Quasi-S Curve = 2(PCI-N404/804는 지원안함.) , 대칭 S Curve = 3, 비대칭 S Curve = 4
        double myRunRate = dRunRate;
        if (myRunRate > 100) myRunRate = 100;
        if (myRunRate < 5) myRunRate = 5;
        if (!bNotSpdChange) {
            if (v > 50) v *= (myRunRate / 100);  // 가동율 조정
        }
        if (bBD) {
            if (bBD) {
                int nMT = m;
                CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                CM.OPTION[nMT].DontStop = false;
                UTIL_.DELAY(100);
            }
            return true;
        }
        uint dwEnd = StartMove(m, p, v, true); //CAXM.AxmMoveStartPos(m, p, v, v * 10, v * 10);
        if (0 != dwEnd) {
            string serr = "SvStop(DirectStartMove → Fail) " + ETC.CrLf + "dwEnd = " + dwEnd.ToString();
            CM.CHK[m].errLog += serr + ETC.CrLf;
            SStop(m, serr);
            LogWR_.SaveMotionErrorLog(m, serr + " -> " + cmd);
            CE.OnErrMotion(m, CE.eMotMOVE);
            if (ZUp) CBit.Is[CBit.SpindleZUp[(int)stage]] = true;
            return false;
        }
        return true;
    }

    public static bool DirectMultiStartMove(int nThread, int[] m, double[] p, double[] v, string cmd, bool bNotSpdChange, string sLOG) {
        for (int i = 0; i < m.Length; i++) {
            if (!WRAP_.PRE_MOVE_CHECK(m[i])) {
                WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP" + ETC.CrLf + "PRE_MOVE_CHECK() FAIL !");
                CM.CHK[m[i]].errLog = "PRE_MOVE_CHECK() FAIL" + ETC.CrLf;
                return false;
            }
            CM.CHK[m[i]].sts = "DirectMultiMove → Complete" + ETC.CrLf;
            double myRunRate = dRunRate;
            if (myRunRate > 100) myRunRate = 100;
            if (myRunRate < 5) myRunRate = 5;
            if (!bNotSpdChange) {
                if (v[i] > 50) {
                    v[i] = v[i] * (myRunRate / 100);  // 가동율 조정
                }
            }
        }
        double[] acc = new double[m.Length];
        double[] dec = new double[m.Length];
        for (int i = 0; i < m.Length; i++) {
            acc[i] = v[i] * 10;
            dec[i] = v[i] * 10;
        }
        string sLocation = LogWR_.LogPos(m, p, "DirectMultiStartMove");
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, sLOG + sLocation, "START");
        if (bBD) {
            if (bBD) {
                for (int n = 0; n < m.Length; n++) {
                    int nMT = m[n];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                    CM.OPTION[nMT].DontStop = false;
                    UTIL_.DELAY(50);
                }
            }
            return true;
        }
        uint dwEnd = CAXM.AxmMoveStartMultiPos(m.Length, m, p, v, acc, dec);
        if (0 != dwEnd) {
            string serr = "SvStop(DirectMultiStartMove → Fail) " + ETC.CrLf + "dwEnd = " + dwEnd.ToString();
            for (int i = 0; i < m.Length; i++) {
                CM.CHK[m[i]].errLog += serr + ETC.CrLf;
            }
            LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, sLOG + ":" + sLocation, "FAIL");
            WRAP_.MT_ARRAY_STOP(m, serr);
            LogWR_.SaveMotionErrorLog(m, serr + " -> " + cmd);
            CE.OnErrMotion(m[0], CE.eMotMOVE);
            return false;
        }
        UTIL_.DELAY(77);
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, sLOG + sLocation, "END");
        return true;
    }

    public static eRTN Move(int nThread, int[] m, stMoveInfo[] mv, double[] toller, bool[] onlyStart, bool[] NoChange, bool[] DontStop, string[] cmd, string comment) {
        int ReCheckMoveTimeOver = 0;
    ReCheckMoveTimeOver:
        long sTIME = Environment.TickCount;
        int cMT = m.Length;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "START");
        for (int i = 0; i < m.Length; i++) { //모션 이송.
            int mt = m[i];
            CM.ClearCheckMoving(mt, mv[i]);
            CM.CHK[mt].cmd = cmd[i];
            CM.CHK[mt].coment = comment + " -> MOVE";
            CM.CHK[mt].toller = toller[i];
            CM.CHK[mt].onlyStart = onlyStart[i];
            CM.CHK[mt].noChange = NoChange[i];
            CM.OPTION[mt].DontStop = DontStop[i];
            CM.CHK[mt].Ev = "";
            if (!WRAP_.PRE_MOVE_CHECK(mt)) {
                WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP" + ETC.CrLf + "PRE_MOVE_CHECK() FAIL !");
                CM.CHK[mt].errLog = "PRE_MOVE_CHECK() FAIL" + ETC.CrLf;
                goto Fail;
            }
            else CM.CHK[mt].sts = "PRE_MOVE_CHECK() -> COMPLETE" + ETC.CrLf;
            if (Busy(mt)) {
                CM.CHK[mt].errLog += "BUSY STOP" + ETC.CrLf;
                SStop(mt, "BUSY STOP", true);
            }
            CM.CHK[mt].sts = "MTBUSY -> COMPLETE" + ETC.CrLf;

            SetMoveMode(mt, 0); // 절대좌표 이송
            double dRUN_RATE = dRunRate;
            if (dRUN_RATE > 100) dRUN_RATE = 100;
            if (dRUN_RATE < 1) dRUN_RATE = 1;
            if (!CM.CHK[mt].noChange && CM.CHK[mt].spd > 50) {
                CM.CHK[mt].spd = CM.CHK[mt].spd * (dRUN_RATE / 100);
                CM.CHK[mt].acc = CM.CHK[mt].acc * (dRUN_RATE / 100);
                CM.CHK[mt].dcc = CM.CHK[mt].dcc * (dRUN_RATE / 100);
                CM.CHK[mt].time = CM.CHK[mt].time * (int)(100 / dRUN_RATE);
            }

            double dPOS = GetActPos(mt);
            CM.CHK[mt].posBegin = dPOS;
            double gPOS = Math.Abs(dPOS - CM.CHK[mt].pos);
            double ShortSpd = CM.SoftData[mt].ShortSpeed < 10 ? 10 : CM.SoftData[mt].ShortSpeed;
            if (gPOS < CM.SoftData[mt].ShortLength && CM.CHK[mt].spd > ShortSpd) CM.CHK[mt].spd = ShortSpd;
            CM.CHK[mt].sts += "SPEED ADJUST -> COMPLETE" + ETC.CrLf;

            uint dwEND = 0;
            for (int j = 0; j < 100; j++) {
                if (bBD) {
                    UTIL_.DELAY(500);
                    dwEND = 0;
                    break;
                }
                if (Busy(mt)) SStop(mt, "BUSY STOP", true);
                SetProfileMode(mt, (uint)AXT_MOTION_PROFILE_MODE.ASYM_S_CURVE_MODE);
                if (!CM.enableHome[mt]) break; // 모터 스킵 상태면 그냥 패스! 
                dwEND = MoveStart(mt, CM.CHK[mt].pos, CM.CHK[mt].spd, CM.CHK[mt].acc, CM.CHK[mt].dcc);
                if (dwEND == 0) {
                    CM.CHK[mt].sts += "MTMOVE -> COMPLETE" + ETC.CrLf;
                    UTIL_.DELAY(10);
                    break;
                }
            }
            if (0 != dwEND) {
                for (int k = 0; k < cMT; k++) CM.OPTION[m[k]].DontStop = false;
                WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP" + ETC.CrLf + "MTMOVE() FAIL !");
                CM.CHK[mt].errLog = "MT_ARRAY_STOP" + ETC.CrLf + "MTMOVE() FAIL !";
                if (dwEND == 4152) { //구동 중 다른 명령 들어가면.
                
                }
                WRAP_.MT_ARRAY_STOP(m, CM.CHK[mt].errLog);
                LogWR_.SaveMotionErrorLog(m, "MTMOVE() FAIL !! -> " + comment + " ==>> dwEnd = " + dwEND.ToString());
                CE.OnErrMotion(mt, CE.eMotMOVE);
                goto Fail;
            }
        }

        //이송 완료 후 상태 확인
        bool bOnlyStart = true;
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            if (!CM.CHK[mt].onlyStart) bOnlyStart = false;
        }
        if (bOnlyStart) {
            if (bBD) {
                UTIL_.DELAY(500);
                for (int j = 0; j < cMT; j++) {
                    int nMT = m[j];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                    CM.OPTION[nMT].DontStop = false;
                }
            }
            goto Sucess;
        }

        int tm = WRAP_.GET_MAX_MOVE_TIME(m);
        bool bPOS = true;
        for (int i = 0; i < tm; i++) {
            if (bBD) {
                UTIL_.DELAY(500);
                for (int j = 0; j < cMT; j++) {
                    int nMT = m[j];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                    CM.OPTION[nMT].DontStop = false;
                }
                goto Sucess;
            }
            UTIL_.DELAY(1);
            bPOS = true;
            for (int j = 0; j < cMT; j++) {
                int nAXIS = m[j];
                if (!WRAP_.CHK_MOVING(nAXIS, m, false, "MOVE")) goto Fail;

                double cPOS = GetActPos(nAXIS);
                double chkPOS = CM.CHK[nAXIS].pos;
                double chkTOLLER = CM.CHK[nAXIS].toller;
                double errTOLLER = Math.Abs(cPOS - chkPOS);
                if (errTOLLER > chkTOLLER && !CM.CHK[nAXIS].onlyStart && CM.enableHome[nAXIS]) {
                    if (errTOLLER > 0.05) bPOS = false;
                    else bPOS = false;
                }
                if (Busy(nAXIS)) bPOS = false;
                if (i >= (tm - 1)) {
                    for (int k = 0; k < cMT; k++) {
                        int cutm = m[k];
                        double curps = GetActPos(cutm);
                        double chkps = CM.CHK[cutm].pos;
                        double chktlr = CM.CHK[cutm].toller;
                        double errtlr = Math.Abs(curps - chkps);
                        uint uSTOP = 0;
                        CAXM.AxmStatusReadStop(cutm, ref uSTOP);
                        if (errtlr > chktlr && !CM.CHK[cutm].onlyStart) {
                            for (int u = 0; u < cMT; u++) {
                                CM.OPTION[m[u]].DontStop = false;
                            }
                            string TGPos = "[";
                            for (int q = 0; q < cMT; q++) {
                                TGPos += GetActPos(m[q]) + ",";
                            }
                            TGPos += "]";
                            LogWR_.SaveMovingErrorLog(cutm, uSTOP.ToString() + " -> " + comment + " =>=>=> " + TGPos);
                            ReCheckMoveTimeOver++;
                            if (ReCheckMoveTimeOver == 1) goto ReCheckMoveTimeOver; 
                            CE.OnErrMotion(cutm, CE.eTimeOver);
                            goto Fail;
                        }
                    }
                    bPOS = true;
                    break;
                }
                for (int k = 0; k < cMT; k++) {
                    int n = m[k];
                    double p = CM.CHK[n].pos;
                    double eToller = Math.Abs(GetActPos(n) - p);
                    double cToller = 0.3;// mtCHK[n].toller;
                    if (eToller > cToller || Busy(n)) {
                        if (CM.enableHome[n]) bPOS = false;
                    }
                }
            }
            if (bPOS) break;
        }

        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].sts += "MOVE END" + ETC.CrLf;
            CM.CHK[mt].eTime = Environment.TickCount;
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop - CM.CHK[mt].pos);
            CM.CHK[mt].rTime = (CM.CHK[mt].eTime - CM.CHK[mt].sTime) / 1000;
        }

        if (!bPOS) { //구동 실패
            for (int i = 0; i < cMT; i++) {
                int mt = m[i];
                string sERR = "FAIL RUN TIME = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " Sec , Gap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap);
                CM.CHK[mt].sts += sERR + ETC.CrLf;
                CM.CHK[mt].rslt = CM.GetMoveResult(mt);
                CM.OPTION[mt].DontStop = false;
            }
            goto Fail;
        }
    Sucess:
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop - CM.CHK[mt].pos);
            CM.CHK[mt].sts = "Succes Run Time = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " Sec , Grap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap) + ETC.CrLf;
            CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            CM.OPTION[mt].DontStop = false;
        }
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment + " (" + string.Format("{0:0.000}", ((Environment.TickCount - sTIME) / 1000)) + "sec)", "END");
        return eRTN.Sucess;
    Fail:
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "FAIL");
        return eRTN.Fail;
    }

    //같은 보드내에 있는 축 동시 구동.
    public static eRTN MutiMoveInEachBoard(int nThread, int[] m, stMoveInfo[] mv, double[] toller, bool[] onlyStart, bool[] NoChange, string[] cmd, string comment) {
        int ReCheckMoveTimeOver = 0;
    ReCheckMoveTimeOver:
        long sTIME = Environment.TickCount;
        int cMT = m.Length;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "START");
        for (int i = 0; i < m.Length; i++) {
            int mt = m[i];
            CM.ClearCheckMoving(mt, mv[i]);
            CM.CHK[mt].cmd = cmd[i];
            CM.CHK[mt].coment = comment + " -> MOVE";
            CM.CHK[mt].toller = toller[i];
            CM.CHK[mt].onlyStart = onlyStart[i];
            CM.CHK[mt].noChange = NoChange[i];
            CM.CHK[mt].Ev = "";
            if (!WRAP_.PRE_MOVE_CHECK(mt)) {
                WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP" + ETC.CrLf + "PRE_MOVE_CHECK() FAIL !");
                CM.CHK[mt].errLog = "PRE_MOVE_CHECK() FAIL" + ETC.CrLf;
                return eRTN.Fail;
            }
            else CM.CHK[mt].sts = "PRE_MOVE_CHECK() -> COMPLETE" + ETC.CrLf;

            if (Busy(mt)) {
                CM.CHK[mt].errLog += "BUSY STOP" + ETC.CrLf;
                SStop(mt, "BUSY STOP", true);
            }
            CM.CHK[mt].sts = "MTBUSY -> COMPLETE" + ETC.CrLf;

            SetMoveMode(mt, 0); // 절대좌표 이송
            double dRUN_RATE = dRunRate;
            if (dRUN_RATE > 100) dRUN_RATE = 100;
            if (dRUN_RATE < 1) dRUN_RATE = 1;
            if (!CM.CHK[mt].noChange && CM.CHK[mt].spd > 50) {
                CM.CHK[mt].spd = CM.CHK[mt].spd * (dRUN_RATE / 100);
                CM.CHK[mt].acc = CM.CHK[mt].acc * (dRUN_RATE / 100);
                CM.CHK[mt].dcc = CM.CHK[mt].dcc * (dRUN_RATE / 100);
                CM.CHK[mt].time = CM.CHK[mt].time * (int)(100 / dRUN_RATE);
            }
        }

        uint dwEND;
        int[] nAXIS = new int[cMT];
        double[] dPOS = new double[cMT];
        double[] dVEL = new double[cMT];
        double[] dACC = new double[cMT];
        double[] dDEC = new double[cMT];
        for (int i = 0; i < cMT; i++) {
            nAXIS[i] = m[i];
            dPOS[i] = mv[i].Pos;
            dVEL[i] = CM.CHK[m[i]].spd;
            dACC[i] = CM.CHK[m[i]].acc;
            dDEC[i] = CM.CHK[m[i]].dcc;
            if (Busy(m[i])) SStop(m[i], "BUSY STOP", true);
        }

        //멀티 구동 함수 !
        SetProfileMode(nAXIS, (uint)AXT_MOTION_PROFILE_MODE.ASYM_S_CURVE_MODE);
        dwEND = MoveMutiPos(nAXIS, dPOS, dVEL, dACC, dDEC);
        if (bBD) {
            UTIL_.DELAY(100);
            dwEND = 0;
        }
        if (0 != dwEND) {
            WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP" + ETC.CrLf + "MUTI_MOVE_IN_EACH_BOARD() FAIL !");
            CM.CHK[nAXIS[0]].errLog = "MT_ARRAY_STOP" + ETC.CrLf + "MUTI_MOVE_IN_EACH_BOARD() FAIL !";
            LogWR_.SaveMotionErrorLog(m, "MUTI_MOVE_IN_EACH_BOARD() FAIL !! -> " + comment + " ==>> dwEnd = " + dwEND.ToString());
            CE.OnErrMotion(nAXIS[0], CE.eMotMOVE);
            goto Fail;
        }

        //이송 완료 후 상태 확인
        bool bOnlyStart = true; //모든 축 이송 온리
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            if (!CM.CHK[mt].onlyStart) bOnlyStart = false;
        }
        if (bOnlyStart) {
            if (bBD) {
                UTIL_.DELAY(500);
                for (int j = 0; j < cMT; j++) {
                    int nMT = m[j];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                    CM.OPTION[nMT].DontStop = false;
                }
            }
            goto Sucess;
        }
        int tm = WRAP_.GET_MAX_MOVE_TIME(m);
        bool bPOS = true;
        for (int i = 0; i < tm; i++) {
            if (bBD) {
                UTIL_.DELAY(100);
                for (int j = 0; j < m.Length; j++) {
                    int nMT = m[j];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                }
                goto Sucess;
            }
            UTIL_.DELAY(1);
            bPOS = true;
            for (int j = 0; j < cMT; j++) {
                int nMT = m[j];
                if (CM.STS[nMT].bSensorCW) {
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE +LIMIT STOP]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [MOVE +LIMIT STOP]" + ETC.CrLf;
                    CE.OnErrMotion(nMT, CE.eLimitP);
                    goto Fail;
                }
                if (CM.STS[nMT].bSensorCCW) {
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE -LIMIT STOP]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [MOVE -LIMIT STOP]" + ETC.CrLf;
                    CE.OnErrMotion(nMT, CE.eLimitM);
                    goto Fail;
                }
                if (CM.STS[nMT].bAlram && CM.enableHome[nMT]) {
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE ALARM STOP]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [MOVE ALARM STOP]" + ETC.CrLf;
                    CE.OnErrMotion(nMT, CE.eALARM);
                    goto Fail;
                }

                if (CM.CHK[nMT].Ev == "STOP" || CM.CHK[nMT].Ev == "stop") {
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [PUSH STOP SWITCH]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [PUSH STOP SWITCH]" + ETC.CrLf;
                    goto Fail;
                }
                if (CM.CHK[nMT].Ev == "ERR" || CM.CHK[nMT].Ev == "err") {
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [ERROR STOP]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [ERROR STOP]" + ETC.CrLf;
                    goto Fail;
                }
                if (CM.CHK[nMT].Ev == "EMS" || CM.CHK[nMT].Ev == "ems") {
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [EMS STOP]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [EMS STOP]" + ETC.CrLf;
                    goto Fail;
                }

                if (!WRAP_.CHK_MOVING(nMT, m, false, "MUTI_MOVE_IN_EACH_BOARD")) goto Fail;

                double cPOS = GetActPos(nMT);
                double chkPOS = CM.CHK[nMT].pos;
                double chkTOLLER = CM.CHK[nMT].toller;
                double errTOLLER = Math.Abs(cPOS - chkPOS);
                if (errTOLLER > chkTOLLER && !CM.CHK[nMT].onlyStart) {
                    if (errTOLLER > 0.05) bPOS = false;
                    else bPOS = false;
                }
                if (Busy(nMT)) bPOS = false;
                if (i >= (tm - 1)) {
                    double dCUR = GetActPos(nMT);
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE TIME OVER]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [MOVE TIME OVER]" + ETC.CrLf;
                    uint uSTOP = 0;
                    CAXM.AxmStatusReadStop(nMT, ref uSTOP);
                    errTOLLER = Math.Abs(dCUR - chkPOS);
                    if (errTOLLER > chkTOLLER && CM.CHK[nMT].onlyStart) {
                        LogWR_.SaveMovingErrorLog(nMT, uSTOP.ToString() + " -> " + comment + " =>=>=> " + dCUR.ToString());
                        ReCheckMoveTimeOver++;
                        if (ReCheckMoveTimeOver == 1) goto ReCheckMoveTimeOver; 
                        CE.OnErrMotion(nMT, CE.eTimeOver);
                        goto Fail;
                    }
                    else if (errTOLLER < 0.02) {
                        bPOS = true;
                        break;
                    }
                }
                //if (MTBUSY(nMT)) bPOS = false;
                for (int k = 0; k < cMT; k++) {
                    int n = m[k];
                    double p = CM.CHK[n].pos;
                    double eToller = Math.Abs(GetActPos(n) - p);
                    double cToller = 0.3;//mtCHK[n].toller;
                    if (eToller > cToller || Busy(n)) bPOS = false;
                }
            }
            if (bPOS) break;
        }
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].sts += "MOVE END" + ETC.CrLf;
            CM.CHK[mt].eTime = Environment.TickCount;
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop - CM.CHK[mt].pos);
            CM.CHK[mt].rTime = (CM.CHK[mt].eTime - CM.CHK[mt].sTime) / 1000;
        }
        if (!bPOS) {
            for (int i = 0; i < cMT; i++) {
                int mt = m[i];
                string sERR = "FAIL RUN TIME = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " Sec , Gap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap);
                CM.CHK[mt].sts += sERR + ETC.CrLf;
                CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            }
            goto Fail;
        }
    Sucess:
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop = CM.CHK[mt].pos);
            CM.CHK[mt].sts = "Succes Run Time = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " Sec , Grap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap) + ETC.CrLf;
            CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            CM.OPTION[mt].DontStop = false;
        }
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment + " (" + string.Format("{0:0.000}", ((Environment.TickCount - sTIME) / 1000)) + "sec)", "END");
        return eRTN.Sucess;
    Fail:
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop = CM.CHK[mt].pos);
            CM.CHK[mt].sts = "Fail Run Time = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " Sec , Grap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap) + ETC.CrLf;
            CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            CM.OPTION[mt].DontStop = false;
        }
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "FAIL");
        return eRTN.Fail;
    }

    //같은 보드내에 있는 축 - 연속 보간 구동 함수
    public static eRTN MoveMutiLine(int nThread, int[] m, stMoveInfo[] mv, double spd, double acc, double dec, int MoveTime, double toller, bool onlyStart, bool NoChange, string cmd, string comment) {
        long sTIME = Environment.TickCount;
        int cMT = m.Length;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "START");
        for (int i = 0; i < m.Length; i++) {
            int mt = m[i];
            CM.ClearCheckMoving(mt, mv[i]);
            CM.CHK[mt].cmd = cmd;
            CM.CHK[mt].coment = comment + " -> MOVE";
            CM.CHK[mt].Ev = "";
            if (!WRAP_.PRE_MOVE_CHECK(mt)) {
                WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP" + ETC.CrLf + "PRE_MOVE_CHECK() FAIL !");
                CM.CHK[mt].errLog = "PRE_MOVE_CHECK() FAIL" + ETC.CrLf;
                goto Fail;
            }
            else CM.CHK[mt].sts = "PRE_MOVE_CHECK() -> COMPLETE" + ETC.CrLf;

            if (Busy(mt)) {
                CM.CHK[mt].errLog += "BUSY STOP" + ETC.CrLf;
                SStop(mt, "BUSY STOP", true);
            }
            CM.CHK[mt].sts = "MTBUSY -> COMPLETE" + ETC.CrLf;
            SetMoveMode(mt, 0); // 절대좌표 이송
        }

        double dRUN_RATE = dRunRate;
        if (dRUN_RATE > 100) dRUN_RATE = 100;
        if (dRUN_RATE < 1) dRUN_RATE = 1;
        if (!NoChange && spd > 50) {
            spd *= (dRUN_RATE / 100);
            acc *= (dRUN_RATE / 100);
            dec *= (dRUN_RATE / 100);
            MoveTime *= (int)(100 / dRUN_RATE);
        }

        //동일 위치 확인
        bool bChkPos = true;
        for (int i = 0; i < cMT; i++) {
            double dCUR = GetActPos(m[i]);
            double dMOVE_POS = CM.CHK[m[i]].pos;
            double ChkToller = Math.Abs(dCUR - dMOVE_POS);
            if (ChkToller > toller) bChkPos = false;
        }
        if (bChkPos) goto END_MOVING;

        uint dwEND;
        int[] nAXIS = new int[cMT];
        double[] dPOS = new double[cMT];
        for (int i = 0; i < cMT; i++) {
            nAXIS[i] = m[i];
            dPOS[i] = mv[i].Pos;
            if (Busy(m[i])) SStop(m[i], "BUSY STOP");
            CM.OPTION[m[i]].DontStop = true;
        }

        //멀티 라인 구동 함수 !
        SetProfileMode(nAXIS, (uint)AXT_MOTION_PROFILE_MODE.ASYM_S_CURVE_MODE);
        dwEND = MoveMutiLinePos(nAXIS, dPOS, spd, acc, dec, 0); // 절대좌표 이송
        if (0 != dwEND) {
            for (int k = 0; k < cMT; k++) CM.OPTION[m[k]].DontStop = false;
            WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP" + ETC.CrLf + "MUTI_LINE_MOVE() FAIL !");
            CM.CHK[nAXIS[0]].errLog = "MT_ARRAY_STOP" + ETC.CrLf + "MUTI_LINE_MOVE() FAIL !";
            LogWR_.SaveMotionErrorLog(m, "MUTI_LINE_MOVE() FAIL !! -> " + comment + " ==>> dwEnd = " + dwEND.ToString());
            CE.OnErrMotion(nAXIS[0], CE.eMotMOVE);
            goto Fail;
        }
    END_MOVING:
        //이송 완료 후 상태 확인
        if (onlyStart) return eRTN.Sucess;
        bool bPOS = true;
        for (int i = 0; i < MoveTime; i++) {
            if (bBD) {
                UTIL_.DELAY(500);
                for (int j = 0; j < cMT; j++) {
                    int nMT = m[j];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                    CM.OPTION[nMT].DontStop = false;
                }
                goto Sucess;
            }
            UTIL_.DELAY(1);
            bPOS = true;
            for (int j = 0; j < cMT; j++) {
                int nMT = m[j];
                if (!WRAP_.CHK_MOVING(nMT, m, false, "MUTI_LINE_MOVE")) return eRTN.Fail;

                double cPOS = GetActPos(nMT);
                double chkPOS = CM.CHK[nMT].pos;
                double chkTOLLER = toller;
                double errTOLLER = Math.Abs(cPOS - chkPOS);
                if (errTOLLER > chkTOLLER && !CM.CHK[nMT].onlyStart) {
                    if (errTOLLER > 0.05) bPOS = false;
                    else bPOS = false;
                }
                if (Busy(nMT)) bPOS = false;
                if (i >= (MoveTime - 1)) {
                    double dCUR = GetActPos(nMT);
                    WRAP_.MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE TIME OVER]");
                    CM.CHK[nMT].errLog += "MT_ARRAY_STOP [MOVE TIME OVER]" + ETC.CrLf;
                    uint uSTOP = 0;
                    CAXM.AxmStatusReadStop(nMT, ref uSTOP);
                    errTOLLER = Math.Abs(dCUR - chkPOS);
                    if (errTOLLER > chkTOLLER && CM.CHK[nMT].onlyStart) {
                        for (int k = 0; k < cMT; k++) CM.OPTION[m[k]].DontStop = false;
                        string TGPos = "[";
                        for (int q = 0; q < cMT; q++) {
                            TGPos += GetActPos(m[q]) + ",";
                        }
                        TGPos += "]";
                        LogWR_.SaveMovingErrorLog(nMT, uSTOP.ToString() + " -> " + comment + " =>=>=> " + TGPos);
                        CE.OnErrMotion(nMT, CE.eTimeOver);
                        goto Fail;
                    }
                    else if (errTOLLER < 0.02) {
                        bPOS = true;
                        break;
                    }
                }
                //if (MTBUSY(nMT)) bPOS = false;
                for (int k = 0; k < cMT; k++) {
                    int n = m[k];
                    double p = CM.CHK[n].pos;
                    double eToller = Math.Abs(GetActPos(n) - p);
                    double cToller = 0.3;// mtCHK[n].toller;
                    if (eToller > cToller || Busy(n)) bPOS = false;
                }
            }
            if (bPOS) break;
        }
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].sts += "MOVE END" + ETC.CrLf;
            CM.CHK[mt].eTime = Environment.TickCount;
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop - CM.CHK[mt].pos);
            CM.CHK[mt].rTime = (CM.CHK[mt].eTime - CM.CHK[mt].sTime) / 1000;
        }
        if (!bPOS) {
            for (int i = 0; i < cMT; i++) {
                int mt = m[i];
                string sERR = "FAIL RUN TIME = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " sec, Gap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap);
                CM.CHK[mt].sts += sERR + ETC.CrLf;
                CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            }
            for (int k = 0; k < cMT; k++) CM.OPTION[m[k]].DontStop = false;
            goto Fail;
        }
    Sucess:
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop = CM.CHK[mt].pos);
            CM.CHK[mt].sts = "Succes Run Time = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " Sec , Grap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap) + ETC.CrLf;
            CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            CM.OPTION[mt].DontStop = false;
        }
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment + " (" + string.Format("{0:0.000}", ((Environment.TickCount - sTIME) / 1000)) + "sec)", "END");
        return eRTN.Sucess;
    Fail:
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop = CM.CHK[mt].pos);
            CM.CHK[mt].sts = "Fail Run Time = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + "sec, Grap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap) + ETC.CrLf;
            CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            CM.OPTION[mt].DontStop = false;
        }
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "FAIL");
        return eRTN.Fail;
    }

    //속도 오버라이드 구동.
    public static eRTN MoveSpeedOverride(int nThread, int[] m, stMoveInfo[] mv, double[] overPos, double[] overSpd, double[] toller, bool[] onlyStart, string[] cmd, string comment) {
        long sTIME = Environment.TickCount;
        int cMT = m.Length;
        eRTN eMoveFail = eRTN.Fail;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "START");

        for (int i = 0; i < m.Length; i++) {
            int mt = m[i];
            CM.ClearCheckMoving(mt, mv[i]);
            CM.CHK[mt].cmd = cmd[i];
            CM.CHK[mt].coment = comment + " -> MOVE";
            CM.CHK[mt].toller = toller[i];
            CM.CHK[mt].onlyStart = onlyStart[i];
            CM.CHK[mt].noChange = true;
            CM.CHK[mt].Ev = "";

            if (!WRAP_.PRE_MOVE_CHECK(mt)) {
                SStop(mt, "MT_ARRAY_STOP" + ETC.CrLf + "PRE_MOVE_CHECK() FAIL !");
                CM.CHK[mt].errLog = "PRE_MOVE_CHECK() FAIL" + ETC.CrLf;
                return eRTN.Fail;
            }
            else CM.CHK[mt].sts = "PRE_MOVE_CHECK() -> COMPLETE" + ETC.CrLf;
            if (Busy(mt)) {
                CM.CHK[mt].errLog += "BUSY STOP" + ETC.CrLf;
                SStop(mt, "BUSY STOP", true);
            }
            CM.CHK[mt].sts = "MTBUSY -> COMPLETE" + ETC.CrLf;

            SetMoveMode(mt, 0); // 절대좌표 이송
            double dRUN_RATE = dRunRate;
            if (dRUN_RATE > 100) dRUN_RATE = 100;
            if (dRUN_RATE < 1) dRUN_RATE = 1;
            if (!CM.CHK[mt].noChange && CM.CHK[mt].spd > 50) {
                CM.CHK[mt].spd = CM.CHK[mt].spd * (dRUN_RATE / 100);
                CM.CHK[mt].acc = CM.CHK[mt].acc * (dRUN_RATE / 100);
                CM.CHK[mt].dcc = CM.CHK[mt].dcc * (dRUN_RATE / 100);
                CM.CHK[mt].time = CM.CHK[mt].time * (int)(100 / dRUN_RATE);
            }
        }

        uint dwEND;
        int[] nAXIS = new int[cMT];
        double[] dPOS = new double[cMT];
        double[] dVEL = new double[cMT];
        double[] dACC = new double[cMT];
        double[] dDEC = new double[cMT];
        double[] cPOS = new double[cMT];
        double[] GapPos = new double[cMT];
        double[] ShortSpd = new double[cMT];
        for (int i = 0; i < cMT; i++) {
            nAXIS[i] = m[i];
            dPOS[i] = mv[i].Pos;
            dVEL[i] = CM.CHK[m[i]].spd;
            dACC[i] = CM.CHK[m[i]].acc;
            dDEC[i] = CM.CHK[m[i]].dcc;
            cPOS[i] = GetActPos(i);
            if (Busy(m[i])) SStop(m[i], "BUSY STOP", true);
            CM.CHK[m[i]].posBegin = cPOS[i];
            GapPos[m[i]] = Math.Abs(cPOS[i] - CM.CHK[m[i]].pos);
            ShortSpd[m[i]] = CM.SoftData[m[i]].ShortSpeed < 10 ? 10 : CM.SoftData[m[i]].ShortSpeed;

            CM.CHK[m[i]].sts += "(" + CM.Name[m[i]] + ") SPEED ADJUST -> COMPLETE" + ETC.CrLf;
            if (GapPos[m[i]] < CM.SoftData[m[i]].ShortLength && CM.CHK[m[i]].spd > ShortSpd[m[i]]) {
                CM.CHK[m[i]].spd = ShortSpd[m[i]];
                for (int j = 0; j < 100; j++) {
                    if (bBD) {
                        UTIL_.DELAY(500);
                        break;
                    }
                    if (Busy(m[i])) SStop(m[i], "(" + CM.Name[m[i]] + ") BUSY STOP", true);
                    SetProfileMode(m[i], (uint)AXT_MOTION_PROFILE_MODE.ASYM_S_CURVE_MODE);
                    dwEND = MoveStart(m[i], CM.CHK[m[i]].pos, CM.CHK[m[i]].spd, CM.CHK[m[i]].acc, CM.CHK[m[i]].dcc);
                    if (dwEND != 0) {
                        LogWR_.SaveMotionErrorLog(m, "MOVE_SPEED_OVERRIDE() FAIL !! -> " + comment);
                    }
                }
            }
            else {
                for (int j = 0; j < 100; j++) {
                    if (bBD) {
                        UTIL_.DELAY(500);
                        break;
                    }
                    if (Busy(m[i])) SStop(m[i], "[" + CM.Name[m[i]] + "] BUSY STOP", true);
                    SetProfileMode(m[i], (uint)AXT_MOTION_PROFILE_MODE.ASYM_S_CURVE_MODE);
                    dwEND = MoveOverrideVel(m[i], CM.CHK[m[i]].pos, CM.CHK[m[i]].spd, CM.CHK[m[i]].acc, CM.CHK[m[i]].dcc, overPos[i], overSpd[i], (int)AXT_MOTION_SELECTION.COMMAND); //1231
                    if (dwEND != 0) {
                        CM.OPTION[m[i]].DontStop = false;
                        EStop(m[i], "MT_ARRAY_STOP" + ETC.CrLf + "MOVE_SPEED_OVERRIDE() FAIL !");
                        CM.CHK[m[i]].errLog = "MT_STOP" + ETC.CrLf + "MOVE_SPEED_OVERRIDE() FAIL !";
                        if (dwEND == 4152) { //구동 중 다른 명령 들어가면.

                        }
                        EStop(m[i], CM.CHK[m[i]].errLog);
                        LogWR_.SaveMotionErrorLog(m, "MOVE_SPEED_OVERRIDE() FAIL !! -> " + comment + " ==>> dwEnd = " + dwEND.ToString());
                        CE.OnErrMotion(m[i], CE.eMotMOVE);
                        goto Fail;
                    }
                }
            }
        }

        bool bOnlyStart = true;
        for (int i = 0; i < cMT; i++) {
            int mt = m[i];
            if (!CM.CHK[mt].onlyStart) bOnlyStart = false;
        }
        if (bOnlyStart) goto Sucess;
        int tm = WRAP_.GET_MAX_MOVE_TIME(m);
        bool bPOS = true;
        for (int i = 0; i < tm; i++) {
            if (bBD) {
                UTIL_.DELAY(500);
                for (int j = 0; j < cMT; j++) {
                    int nMT = m[j];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                    CM.OPTION[nMT].DontStop = false;
                }
                goto Sucess;
            }
            UTIL_.DELAY(1);

            if (bBD) {
                UTIL_.DELAY(100);
                for (int j = 0; j < cMT; j++) {
                    int nMT = m[j];
                    CM.STS[nMT].CurrentPosition = CM.CHK[nMT].pos;
                    CM.STS[nMT].CmdPosition = CM.CHK[nMT].pos;
                    CM.OPTION[nMT].DontStop = false;
                }
                goto Sucess;
            }
            UTIL_.DELAY(1);
            bPOS = true;
            for (int j = 0; j < cMT; j++) {
                int nMT = m[j];
                if (!WRAP_.CHK_MOVING(nMT, m, false, "MOVE")) goto Fail;

                double chkTOLLER = CM.CHK[nMT].toller;
                double errTOLLER = Math.Abs(GetActPos(nMT) - CM.CHK[nMT].pos);
                if (errTOLLER > chkTOLLER && !CM.CHK[nMT].onlyStart) {
                    if (errTOLLER > 0.05) bPOS = false;
                    else bPOS = false;
                }
                if (Busy(nMT)) bPOS = false;
                if (i >= (tm - 1)) {
                    for (int k = 0; k < cMT; k++) {
                        int cutm = m[k];
                        double curps = GetActPos(cutm);
                        double chkps = CM.CHK[cutm].pos;
                        double chktlr = CM.CHK[cutm].toller;
                        double errtlr = Math.Abs(curps - chkps);
                        uint uSTOP = 0;
                        CAXM.AxmStatusReadStop(cutm, ref uSTOP);
                        if (errtlr > chktlr && !CM.CHK[cutm].onlyStart)
                        {
                            for (int u = 0; u < cMT; u++)
                            {
                                CM.OPTION[m[u]].DontStop = false;
                            }
                            string TGPos = "[";
                            for (int q = 0; q < cMT; q++)
                            {
                                TGPos += GetActPos(m[q]) + ",";
                            }
                            TGPos += "]";
                            LogWR_.SaveMovingErrorLog(cutm, uSTOP.ToString() + " -> " + comment + " =>=>=> " + TGPos);
                            CE.OnErrMotion(cutm, CE.eTimeOver);
                            goto Fail;
                        }
                    }
                    bPOS = true;
                    break;
                }
            }
            if (bPOS) break;
        }

        for (int i = 0; i < cMT; i++)
        {
            int mt = m[i];
            CM.CHK[mt].sts += "MOVE END" + ETC.CrLf;
            CM.CHK[mt].eTime = Environment.TickCount;
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop - CM.CHK[mt].pos);
            CM.CHK[mt].rTime = (CM.CHK[mt].eTime - CM.CHK[mt].sTime) / 1000;
        }
        if (!bPOS) goto Fail; // 구동 실패함.

        Sucess:
        for (int i = 0; i < cMT; i++)
        {
            int mt = m[i];
            CM.CHK[mt].posStop = GetActPos(mt);
            CM.CHK[mt].posGap = Math.Abs(CM.CHK[mt].posStop - CM.CHK[mt].pos);
            CM.CHK[mt].sts = "Succes Run Time = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + " Sec , Grap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap) + ETC.CrLf;
            CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            CM.OPTION[mt].DontStop = false;
        }
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment + " (" + string.Format("{0:0.000}", ((Environment.TickCount - sTIME) / 1000)) + "sec)", "END");
        return eRTN.Sucess;
    Fail:
        for (int i = 0; i < cMT; i++)
        {
            int mt = m[i];
            string sERR = "FAIL RUN TIME = " + string.Format("{0:0.000}", CM.CHK[mt].rTime) + "sec, Gap = " + string.Format("{0:0.000}", CM.CHK[mt].posGap);
            CM.CHK[mt].sts += sERR + ETC.CrLf;
            CM.CHK[mt].rslt = CM.GetMoveResult(mt);
            CM.OPTION[mt].DontStop = false;
        }
        LogWR_.SaveMarsLog(nThread, eLogTYPE.TRN, comment, "FAIL");
        return eMoveFail;
    }
    #endregion "MOTION"
}