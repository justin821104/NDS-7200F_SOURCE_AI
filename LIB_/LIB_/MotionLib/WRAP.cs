using LIB_.DEFINE;
using Object;
using System;

public class WRAP_ : DATA_
{
    #region >> INITIAL MOTION
    public static bool MOTION_INIALIZE()
    {
        if (!LAB_.BOARD_INIALIZE()) return false;
        INI_BUFFER();
        bMOT = LAB_.LD_MotFile();
        LAB_.SetRingCount(CM.RingCount, 100); // 24.1114 HK.PARK SPINNER AXIS RING COUNT 변경!
        LAB_.SetTriggerModule(CM.TriggerCnt);

#if !_7200F && _7200E
#else
        if (!LAB_.SetAnlogInput()) {

        }
#endif
        return true;
    }

    public static void INI_BUFFER() { CLEAR_MOVEDATA(); }
    public static void CLEAR_MOVEDATA()
    {
        for (int i = 0; i < CM.Cnt; i++)
        {
            CM.OPTION[i].DontStop = false;   //' 모타 구동옵션 초기화
            CM.OPTION[i].SpeedNoChange = false;

            CM.STS[i].strHome = "";
            CM.STS[i].strMove = "";
            CM.STS[i].strStop = "";
            CM.STS[i].strOther = "";

            CM.CHK[i].axis = i;
            CM.CHK[i].spd = 1;
            CM.CHK[i].acc = 1000;
            CM.CHK[i].dcc = 1000;
            CM.CHK[i].time = 10000;
            CM.CHK[i].sLog = string.Empty;
            CM.CHK[i].errLog = string.Empty;
            CM.CHK[i].fLog = string.Empty;
            CM.CHK[i].sTime = Environment.TickCount;
            CM.CHK[i].eTime = Environment.TickCount;
            CM.CHK[i].timeStop = Environment.TickCount;
            CM.CHK[i].coment = string.Empty;
            CM.CHK[i].OnBusy = false;
            CM.CHK[i].posStop = -1;
            CM.CHK[i].cmd = string.Empty;
            CM.CHK[i].rslt = string.Empty;
        }
    }
#endregion << INITIAL MOTION

#region >> RUN IO
    public static int GET_IN(double srcVal, bool RoundDown)
    {
        if (!RoundDown) return (int)srcVal;
        string[] sNum = srcVal.ToString().Split('.');
        return int.Parse(sNum[0]);
    }
    public static bool INPUT(short i)
    {
        if (CDI.Chk[i].ContactB) return !CDI.Is[i];
        else return CDI.Is[i];
    }
    public static bool AINON(short i)
    {
        if (CDI.Chk[i].ContactB) return !CDI.Is[i];
        else return CDI.Is[i];
    }
    public static bool AINOFF(short i)
    {
        if (CDI.Chk[i].ContactB) return CDI.Is[i];
        else return !CDI.Is[i];
    }

    public static void OUTPUT(short i, bool b) { CDO.Is[i] = b; }
    public static void OUTPUT(short i, short j, bool b) { CDO.Is[i] = b; CDO.Is[j] = b; }
    public static void OUTPUT(short[] i, bool b)
    {
        for (int n = 0; n < i.Length; n++) { CDO.Is[i[n]] = b; }
    }
    public static bool OUTON(short i) { return CDO.Is[i]; }
    public static bool OUTOFF(short i) { return !CDO.Is[i]; }
    public static void OUTONOFF_(short i, short j)
    {
        LAB_.OutOn_(i);
        LAB_.OutOff_(j);
    }

    public static void SOL2(short on, short off)
    {
        LAB_.OutOn_(on);
        LAB_.OutOff_(off);
    }
    public static void SOL4(short on, short on1, short off, short off1)
    {
        SOL2(on, off);
        SOL2(on1, off1);
    }

    public static eRTN RunACMotor(int nThread, int[] nERR, int[] OnINPUT, int[] OffINPUT, int[] OnOUTPUT, int[] OffOUTPUT, int delay, double Timeover, string comment)
    {
        long sTIME = Environment.TickCount;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "START");
        for (int i = 0; i < OnOUTPUT.Length; i++)
        {
            if (OnOUTPUT[i] < 0) continue;
            LAB_.BitOut((short)OnOUTPUT[i], true);
        } //ON OUTPUT
        for (int i = 0; i < OffOUTPUT.Length; i++)
        {
            if (OffOUTPUT[i] < 0) continue;
            LAB_.BitOut((short)OffOUTPUT[i], false);
        } //OFF OUTPUT
        if (bBD)
        {
            UTIL_.DELAY(1500);
            for (int i = 0; i < OnINPUT.Length; i++)
            {
                if (OnINPUT[i] < 0) continue;
                int iNUM = OnINPUT[i];
                if (CDI.Chk[iNUM].ContactB) CDI.Is[iNUM] = false;
                else CDI.Is[iNUM] = true;
            }
            for (int i = 0; i < OffINPUT.Length; i++)
            {
                if (OffINPUT[i] < 0) continue;
                int iNUM = OnINPUT[i];
                if (CDI.Chk[iNUM].ContactB) CDI.Is[iNUM] = true;
                else CDI.Is[iNUM] = false;
            }
            goto Sucess;
        }
        int ScanTime = 3;
        for (int i = 0; i < Timeover; i += ScanTime)
        {
            if (gExit)
            {
                for (int j = 0; j < OnOUTPUT.Length; j++)
                {
                    if (OnOUTPUT[j] < 0) continue;
                    LAB_.BitOut((short)OnOUTPUT[j], false);
                } //ON OUTPUT
                return eRTN.Fail;
            }
            UTIL_.DELAY(ScanTime);

            bool bFLAG = true;
            for (int j = 0; j < OnINPUT.Length; j++)
            {
                if (OnINPUT[j] < 0) continue;
                if (!INPUT((short)OnINPUT[j])) bFLAG = false;
                if (!INPUT((short)OnINPUT[j]) && nERR.Length - 1 >= j)
                {
                    for (int o = 0; o < OnOUTPUT.Length; o++)
                    {
                        if (OnOUTPUT[o] < 0) continue;
                        LAB_.BitOut((short)OnOUTPUT[o], false);
                    } //ON OUTPUT
                    CE.On(nERR[i]);
                    goto Fail;
                }
            }
            for (int j = 0; j < OffINPUT.Length; j++)
            {
                if (OffINPUT[j] < 0) continue;
                if (INPUT((short)OffINPUT[j])) bFLAG = false;
            }

            if (bFLAG)
            {
                UTIL_.DELAY((int)ScanTime);
                for (int j = 0; j < OnOUTPUT.Length; j++)
                {
                    if (OnOUTPUT[j] < 0) continue;
                    LAB_.BitOut((short)OnOUTPUT[j], false);
                } //ON OUTPUT
                goto Sucess;
            }
        }
        for (int j = 0; j < OnOUTPUT.Length; j++)
        {
            if (OnOUTPUT[j] < 0) continue;
            LAB_.BitOut((short)OnOUTPUT[j], false);
        } //ON OUTPUT
        UTIL_.DELAY(10);
    Fail:
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "FAIL");
        return eRTN.Fail;
    Sucess:
        UTIL_.DELAY(delay);
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment + "[" + string.Format("{0:0.000}", (Environment.TickCount - sTIME) / 1000) + "sec]", "END");
        return eRTN.Sucess;
    }
    public static eRTN RunCylinder(int nThread, int[] nERR, int[] OnINPUT, int[] OffINPUT, int[] OnOUTPUT, int[] OffOUTPUT, double ScanTime, int nDelay, string comment)
    {
        long sTIME = Environment.TickCount;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "START");
        for (int i = 0; i < OnOUTPUT.Length; i++)
        {
            if (OnOUTPUT[i] < 0) continue;
            LAB_.BitOut((short)OnOUTPUT[i], true);
        } //ON OUTPUT
        for (int i = 0; i < OffOUTPUT.Length; i++)
        {
            if (OffOUTPUT[i] < 0) continue;
            LAB_.BitOut((short)OffOUTPUT[i], false);
        } //OFF OUTPUT

        if (bBD)
        {
            UTIL_.DELAY(1500);
            for (int i = 0; i < OnINPUT.Length; i++)
            {
                if (OnINPUT[i] < 0) continue;
                int iNUM = OnINPUT[i];
                if (CDI.Chk[iNUM].ContactB) CDI.Is[iNUM] = false;
                else CDI.Is[iNUM] = true;
            }
            for (int i = 0; i < OffINPUT.Length; i++)
            {
                if (OffINPUT[i] < 0) continue;
                int iNUM = OnINPUT[i];
                if (CDI.Chk[iNUM].ContactB) CDI.Is[iNUM] = true;
                else CDI.Is[iNUM] = false;
            }
            goto Sucess;
        }

        ScanTime *= 1000;
        for (int i = 0; i < 10000; i += (int)ScanTime)
        {
            if (gExit) return eRTN.Fail;
            UTIL_.DELAY((int)ScanTime);

            bool bFLAG = true;
            for (int j = 0; j < OnINPUT.Length; j++)
            {
                if (OnINPUT[j] < 0) continue;
                if (!INPUT((short)OnINPUT[j])) bFLAG = false;
            }
            for (int j = 0; j < OffINPUT.Length; j++)
            {
                if (OffINPUT[j] < 0) continue;
                if (INPUT((short)OffINPUT[j])) bFLAG = false;
            }
            if (bFLAG) goto Sucess;
        }

        for (int i = 0; i < OnINPUT.Length; i++)
        {
            if (OnINPUT[i] < 0) continue;
            if (!INPUT((short)OnINPUT[i]) && nERR.Length - 1 >= i) CE.On(nERR[i]);
        }
        for (int i = 0; i < OffINPUT.Length; i++)
        {
            if (OffINPUT[i] < 0) continue;
            if (INPUT((short)OffINPUT[i]) && nERR.Length - 1 >= i) CE.On(nERR[i]);
        }
        UTIL_.DELAY(10);
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "FAIL");
        return eRTN.Fail;
    Sucess:
        UTIL_.DELAY(nDelay);
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment + "[" + string.Format("{0:0.000}", (Environment.TickCount - sTIME) / 1000) + "sec]", "END");
        return eRTN.Sucess;
    }
    public static eRTN RunCylinder(int nThread, int[] nERR, int[] OnINPUT, int[] OffINPUT, int[] OnOUTPUT, int[] OffOUTPUT, int nDelay, string comment)
    {
        long sTIME = Environment.TickCount;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "START");
        for (int i = 0; i < OnOUTPUT.Length; i++)
        {
            if (OnOUTPUT[i] < 0) continue;
            LAB_.BitOut((short)OnOUTPUT[i], true);
        } //ON OUTPUT
        for (int i = 0; i < OffOUTPUT.Length; i++)
        {
            if (OffOUTPUT[i] < 0) continue;
            LAB_.BitOut((short)OffOUTPUT[i], false);
        } //OFF OUTPUT
        if (bBD)
        {
            UTIL_.DELAY(1500);
            for (int i = 0; i < OnINPUT.Length; i++)
            {
                if (OnINPUT[i] < 0) continue;
                int iNUM = OnINPUT[i];
                if (CDI.Chk[iNUM].ContactB) CDI.Is[iNUM] = false;
                else CDI.Is[iNUM] = true;
            }
            for (int i = 0; i < OffINPUT.Length; i++)
            {
                if (OffINPUT[i] < 0) continue;
                int iNUM = OnINPUT[i];
                if (CDI.Chk[iNUM].ContactB) CDI.Is[iNUM] = true;
                else CDI.Is[iNUM] = false;
            }
            goto Sucess;
        }

        for (int i = 0; i < 10000; i += 2)
        {
            if (gExit) return eRTN.Fail;
            UTIL_.DELAY(2);

            bool bFLAG = true;
            for (int j = 0; j < OnINPUT.Length; j++)
            {
                if (OnINPUT[j] < 0) continue;
                if (!INPUT((short)OnINPUT[j])) bFLAG = false;
            }
            for (int j = 0; j < OffINPUT.Length; j++)
            {
                if (OffINPUT[j] < 0) continue;
                if (INPUT((short)OffINPUT[j])) bFLAG = false;
            }
            if (bFLAG) goto Sucess;
        }

        for (int i = 0; i < OnINPUT.Length; i++)
        {
            if (OnINPUT[i] < 0) continue;
            if (!INPUT((short)OnINPUT[i]) && nERR.Length - 1 >= i)
            {
                CE.On(nERR[i]);
                goto Fail;
            }
        }
        for (int i = 0; i < OffINPUT.Length; i++)
        {
            if (OffINPUT[i] < 0) continue;
            if (INPUT((short)OffINPUT[i]) && nERR.Length - 1 >= i)
            {
                CE.On(nERR[i]);
                goto Fail;
            }
        }
    Fail:
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "FAIL");
        return eRTN.Fail;
    Sucess:
        UTIL_.DELAY(nDelay);
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment + "[" + string.Format("{0:0.000}", (Environment.TickCount - sTIME) / 1000) + "sec]", "END");
        return eRTN.Sucess;
    }
    public static eRTN RunCylinder(int nThread, int nERR, int OnINPUT, int OffINPUT, int OnOUTPUT, int OffOUTPUT, int nDELAY, string comment)
    {
        long sTIME = Environment.TickCount;
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "START");
        //OUPUT
        if (OnOUTPUT > -1) LAB_.BitOut((short)OnOUTPUT, true);
        if (OffOUTPUT > -1) LAB_.BitOut((short)OffOUTPUT, false);

        if (bBD)
        {
            UTIL_.DELAY(1500);
            if (OnINPUT > -1)
            {
                if (CDI.Chk[OnINPUT].ContactB) CDI.Is[OnINPUT] = false;
                else CDI.Is[OnINPUT] = true;
            }
            if (OffINPUT > -1)
            {
                if (CDI.Chk[OffINPUT].ContactB) CDI.Is[OffINPUT] = true;
                else CDI.Is[OffINPUT] = false;
            }
            goto Sucess;
        }

        //CHECK INPUT
        for (int i = 0; i < 10000; i += 2)
        {
            if (gExit) return eRTN.Fail;
            UTIL_.DELAY(1);
            bool bFLAG = true;
            if (OnINPUT > -1)
            {
                if (!INPUT((short)OnINPUT)) bFLAG = false;
            }
            if (OffINPUT > -1)
            {
                if (INPUT((short)OffINPUT)) bFLAG = false;
            }
            if (bFLAG)
            {
                goto Sucess;
            }
        }
        if (OnINPUT > -1)
        {
            if (!INPUT((short)OnINPUT))
            {
                CE.On(nERR);
                goto Fail;
            }
        }
        if (OffINPUT > -1)
        {
            if (INPUT((short)OffINPUT))
            {
                CE.On(nERR);
                goto Fail;
            }
        }
    Fail:
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment, "FAIL");
        return eRTN.Fail;
    Sucess:
        UTIL_.DELAY(nDELAY);
        LogWR_.SaveMarsLog(nThread, eLogTYPE.FNC, comment + "[" + string.Format("{0:0.000}", (Environment.TickCount - sTIME) / 1000) + "sec]", "END");
        return eRTN.Sucess;
    }
#endregion << RUN IO

#region >> CHECK MOTION
    public static void READ_STATUS(int m)
    {
        //uint upStopMode = 0, upPositiveLevel = 0, upNegativelevel = 0;
        //CAXM.AxmSignalGetLimit(m, ref upStopMode, ref upPositiveLevel, ref upNegativelevel);
        //uint dwErrHome = CAXM.AxmStatusReadMotionInfo(m, ref MTStatu);

        //mtSTS[m].bSensorCW      = (((MTStatu.uMechSig & 0x00001) == 0x00001) && (upPositiveLevel == (uint)AXT_MOTION_SIGNAL_LEVEL.ACTIVE))  ? true : false;
        //mtSTS[m].bSensorCCW     = (((MTStatu.uMechSig & 0x00002) == 0x00002) && (upNegativelevel == (uint)AXT_MOTION_SIGNAL_LEVEL.ACTIVE)) ? true : false;
        //mtSTS[m].bSensorHome    = ((MTStatu.uMechSig & 0x00080) == 0x00080) ? true : false;
        //mtSTS[m].bAlram         = (MTStatu.uMechSig & 0x00010) == 0x00010 ? true : false;

        uint uStatus;
        uint uP = 0, uN = 0, uStopMode = 0, uPS = 0, uNS = 0;
        double mCurPos, mComPos, mCurRatio, mCurSpd;

        if (CM.IsNot(m))
        {
            CM.STS[m].bAlram = false;
            CM.STS[m].bHomeComplete = true;
        }
        else
        {
            uStatus = LAB_.GetAlarm(m);
            CM.STS[m].bAlram = uStatus == 1 ? true : false;
        }

        //if (m == 5) {
        //    UTIL_.DELAY(1);
        //}
        uStatus = LAB_.GetSV(m);
        CM.STS[m].bSvOn = uStatus == 1 ? true : false;

        CM.STS[m].bBusy = LAB_.Rdy(m);

        mCurRatio = LAB_.GetRatio(m);
        CM.STS[m].CurrentRatio = mCurRatio;

        mComPos = LAB_.GetCMDPos(m);
        mCurPos = LAB_.GetActPos(m);
        CM.STS[m].CurrentPosition = mCurPos;
        CM.STS[m].CmdPosition = mComPos;

        mCurSpd = LAB_.GetMotorSpeed(m);
        CM.STS[m].CurrentSpeed = mCurSpd;

        uStatus = LAB_.GetHomeSensor(m);
        CM.STS[m].bSensorHome = uStatus == 1 ? true : false;

        LAB_.GetLimitStatus(m, ref uStopMode, ref uP, ref uN, ref uPS, ref uNS);
        if (uP == 2) CM.STS[m].bSensorCW = false;
        else CM.STS[m].bSensorCW = uPS == 1 ? true : false;
        if (uN == 2) CM.STS[m].bSensorCCW = false;
        else CM.STS[m].bSensorCCW = uNS == 1 ? true : false;
    }

    public static void CHK_CURRENT_STATUS(int mt, double dRange)
    {
        double dCP, dPOS;
        for (int p = 0; p < CM.POS; p++)
        {
            dCP = CM.STS[mt].CurrentPosition;
            dPOS = CM.DATA[mt, p].Pos;

            if (dPOS - dRange < dCP && dCP < dPOS + dRange) CM.DATA[mt, p].bPOS = true;
            else CM.DATA[mt, p].bPOS = false;

            if (dCP < (dPOS + dRange)) CM.DATA[mt, p].bMINUS = true;
            else CM.DATA[mt, p].bMINUS = false;

            if (dCP > (dPOS + dRange)) CM.DATA[mt, p].bPLUS = true;
            else CM.DATA[mt, p].bPLUS = false;
        }
    }

    public static int GET_MAX_MOVE_TIME(int[] m)
    {
        int tMOVE = CM.CHK[m[0]].time;
        for (int i = 0; i < m.Length; i++)
        {
            int mt = m[i];
            if (tMOVE < CM.CHK[mt].time) tMOVE = CM.CHK[mt].time;
        }
        return tMOVE;
    }

    public static eCOMP CHK_POS_TEACH_POS_STATE(int iMT, int iPOS)
    {
        double dCP = LAB_.GetActPos(iMT);
        double dPOS = CM.DATA[iMT, iPOS].Pos;
        if (!CM.STS[iMT].bHomeComplete) return eCOMP.NotHome;
        if (Math.Abs(dCP - dPOS) < 0.7) return eCOMP.Same;
        if (dCP >= (dPOS + 0.7)) return eCOMP.Plus;
        return eCOMP.Minus;
    } //모터 위치값 지정 위치값에서의 차이 확인

    public static bool CHK_POS_RANGE(int iMT, int iPOS, double dRANGE)
    {
        double dCP = CM.STS[iMT].CurrentPosition;
        double dPOS = CM.DATA[iMT, iPOS].Pos;
        double NPos = dPOS - dRANGE;
        double PPos = dPOS + dRANGE;

        if (NPos < dCP && dCP < PPos) return true;
        return false;
    } //모터 위치 지정 범위 안에 있는지 확인
    public static bool CHK_POS_2POS(int mt, double dPOS1, double dPOS2)
    {
        double dCP = CM.STS[mt].CurrentPosition;
        double p1 = dPOS1;
        double p2 = dPOS2;
        if (dPOS2 > dPOS1)
        {
            p1 = dPOS2;
            p2 = dPOS1;
        }
        if (p1 < dCP && dCP < p2) return true;
        return false;
    } //두 위치 사이에 있는지 확인
    public static bool CHK_POS_2AXIS(int mt1, int mt2, int pos1, int pos2)
    {
        if (CHK_POS_TEACH_POS_STATE(mt1, pos1) == eCOMP.Same && CHK_POS_TEACH_POS_STATE(mt2, pos2) == eCOMP.Same) return true;
        return false;
    }

    public static void CHK_CURRENT_POS(int mt, int pos)
    {
        if (CHK_POS_RANGE(mt, pos, 2)) CM.DATA[mt, pos].bPOS = true;
        else CM.DATA[mt, pos].bPOS = false;
    }
    public static void CHK_CURRENT_MANUS(int mt, int pos)
    {
        if (CHK_POS_AREA_MINUS(mt, pos, 2)) CM.DATA[mt, pos].bMINUS = true;
        else CM.DATA[mt, pos].bMINUS = false;
    }
    public static void CHK_CURRENT_PLUSE(int mt, int pos)
    {
        if (CHK_POS_AREA_PLUSE(mt, pos, 2)) CM.DATA[mt, pos].bPLUS = true;
        else CM.DATA[mt, pos].bPLUS = false;
    }
    public static eCOMP CHK_POS_CURR_POS_STATE(int iMT, double dPOS)
    {
        double CP = LAB_.GetActPos(iMT);
        double POS = dPOS;
        if (!CM.STS[iMT].bHomeComplete) return eCOMP.NotHome;
        if (Math.Abs(CP - POS) < 0.7) return eCOMP.Same;
        if (CP >= (POS + 0.7)) return eCOMP.Plus;
        return eCOMP.Minus;
    } //모터 위치값 지정 위치값에서의 차이 확인

    public static bool CHK_POS_AREA_PLUSE(int m, int pos, double toller)
    {
        double dCP = LAB_.GetActPos(m);
        if (dCP > (CM.DATA[m, pos].Pos + toller)) return true;
        return false;
    } // 해당 축 티칭 위치보다 +인지 확인
    public static bool CHK_POS_AREA_PLUSE(int m, double pos, double toller)
    {
        double dCP = LAB_.GetActPos(m);
        if (dCP > (pos + toller)) return true;
        return false;
    }

    public static bool CHK_POS_AREA_MINUS(int m, int pos, double toller)
    {
        double dCP = LAB_.GetActPos(m);
        if (dCP < (CM.DATA[m, pos].Pos + toller)) return true;
        return false;
    } // 해당 축 티칭 위치보다 -인지 확인
    public static bool CHK_POS_AREA_MINUS(int m, double pos, double toller)
    {
        double dCP = LAB_.GetActPos(m);
        if (dCP < (pos + toller)) return true;
        return false;
    }

    public static bool CHK_POS(int m, int pos, int clr)
    {
        if (!CM.STS[m].bHomeComplete) return false;
        double dCP = LAB_.GetActPos(m);
        if (Math.Abs(dCP - CM.DATA[m, pos].Pos) < clr) return true;
        return false;
    } // 해당 축 위치 편차 값 확인

    public static bool CHK_MOVING(int m, uint uRTN, string cmd)
    {
        if (uRTN == 0) UTIL_.DELAY(10);
        if (0 != uRTN)
        {
            CM.OPTION[m].DontStop = false;
            CM.CHK[m].errLog = "MTSSTOP[MOVE FAIL]" + ETC.CrLf + cmd + " FAIL !";
            LAB_.SStop(m, CM.CHK[m].errLog);
            if (uRTN == 4152)
            { //구동 중 다른 명령 들어가면.

            }
            LogWR_.SaveMotionErrorLog(m, "CHK_MOVING FAIL !! -> " + cmd + " ==>> dwEnd = " + uRTN.ToString());
            CE.OnErrMotion(m, CE.eMotMOVE);
            return false;
        }
        return true;
    }
    public static bool CHK_ALARM(int m, string cmd)
    {
        if (CM.STS[m].bAlram && CM.enableHome[m])
        {
            CM.OPTION[m].DontStop = false;
            CM.CHK[m].errLog += "MTSSTOP[MOVE ALARM STOP]" + ETC.CrLf + cmd + " FAIL !";
            LAB_.SStop(m, "MT_ARRAY_STOP [MOVE ALARM STOP]");
            CE.OnErrMotion(m, CE.eALARM);
            return false;
        }
        return true;
    }

    public static bool SET_POSZERO(int m, int delay)
    {
        LAB_.MakeZero(m, delay);
        double dCMDPOS = LAB_.GetCMDPos(m);
        double dACTPOS = LAB_.GetActPos(m);
        if (dCMDPOS < 0.005 && dACTPOS < 0.005) return true;
        return false;
    }

    public static bool AlarmStatus(int nThread, string comment)
    {
        for (int i = 0; i < CM.Cnt; i++)
        {
            if (CM.STS[i].bAlram && CM.enableHome[i])
            {
                CE.OnErrMotion(i, CE.eALARM);
                LogWR_.AddMessage(nThread, comment + " -> MOTOR ALARM INTIAL FAIL");
                return false;
            }
        }
        return true;
    }

    public static bool MT_WAITSTOP(int m, int mSec)
    {
        int Delay = mSec <= 0 ? 100 : mSec;
        for (int i = 0; i < Delay; i++)
        {
            UTIL_.DELAY(3);
            if (!LAB_.Busy(m)) return true; //MOVING 완료.
        }
        return false; //MOVING 중.
    }

    public static bool ALL_SVOFF()
    {
        for (int i = 0; i < CM.Cnt; i++) LAB_.SvOff(i);
        UTIL_.DELAY(100);
        return true;
    }

    public static bool MT_ARRAY_STOP(int[] m, string sHistory)
    {
        for (int i = 0; i < m.Length; i++)
        {
            int mt = m[i];
            if (CM.OPTION[i].DontStop)
            {
                CM.STS[mt].strStop = DateTime.Now.ToString() + "->MT_ARRAY_STOP" + ETC.NewLine + sHistory + ETC.NewLine + "Don't Stop Pass";
                continue;
            }
            LAB_.SStop(mt, sHistory);
            CM.STS[mt].strStop = DateTime.Now.ToString() + "->MT_ARRAY_STOP" + ETC.NewLine + sHistory;
        }
        return true;
    }

    public static void MT_ALL_STOP(bool bOPTION, string sHISTORY)
    {
        if (bOPTION)
        {
            for (int i = 0; i < CM.Cnt; i++)
            {
                CM.OPTION[i].DontStop = false;
                CM.CHK[i].Ev = "STOP";
            }
        } // 바로 정지 명령
        for (int i = 0; i < CM.Cnt; i++)
        {
            if (CM.OPTION[i].DontStop)
            {
                CM.STS[i].strStop = DateTime.Now.ToString() + "->MT_ALL_STOP" + ETC.NewLine + sHISTORY + ETC.NewLine + ETC.NewLine + "DON'T STOP PASS";
                continue;
            }
            if (LAB_.Busy(i))
            {
                CM.STS[i].strStop = DateTime.Now.ToString() + "->MT_ALL_STOP" + ETC.NewLine + sHISTORY;
                LAB_.SStop(i, sHISTORY);
            }
        }
    }

    public static bool WAIT_HOME(int m)
    {
        while (CM.CMD[m].CMDHome) UTIL_.DELAY(1);
        if (CM.STS[m].bErrHome)
        {
            CE.OnErrMotion(m, CE.eHOME);
            return false;
        }
        if (!CM.STS[m].bHomeComplete) return false;
        return true;
    }

    public static bool CHK_MOVING(int nAXIS, int[] m, bool bDonStop, string commend)
    {
        if (CM.STS[nAXIS].bSensorCW)
        {
            if (!bDonStop)
            {
                for (int k = 0; k < m.Length; k++) CM.OPTION[m[k]].DontStop = false;
            }
            MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE +LIMIT STOP]");
            CM.CHK[nAXIS].errLog += "[" + commend + "] MT_ARRAY_STOP [MOVE +LIMIT STOP]" + ETC.CrLf;
            CE.OnErrMotion(nAXIS, CE.eLimitP);
            return false;
        }
        if (CM.STS[nAXIS].bSensorCCW)
        {
            if (!bDonStop)
            {
                for (int k = 0; k < m.Length; k++) CM.OPTION[m[k]].DontStop = false;
            }
            MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE -LIMIT STOP]");
            CM.CHK[nAXIS].errLog += "[" + commend + "] MT_ARRAY_STOP [MOVE -LIMIT STOP]" + ETC.CrLf;
            CE.OnErrMotion(nAXIS, CE.eLimitM);
            return false;
        }
        if (CM.STS[nAXIS].bAlram && CM.enableHome[nAXIS])
        {
            if (!bDonStop)
            {
                for (int k = 0; k < m.Length; k++) CM.OPTION[m[k]].DontStop = false;
            }
            MT_ARRAY_STOP(m, "MT_ARRAY_STOP [MOVE ALARM STOP]");
            CM.CHK[nAXIS].errLog += "[" + commend + "] MT_ARRAY_STOP [MOVE ALARM STOP]" + ETC.CrLf;
            CE.OnErrMotion(nAXIS, CE.eALARM);
            return false;
        }

        if (CM.CHK[nAXIS].Ev == "STOP" || CM.CHK[nAXIS].Ev == "stop" || bPushStop)
        {
            if (!bDonStop)
            {
                for (int k = 0; k < m.Length; k++) CM.OPTION[m[k]].DontStop = false;
            }
            MT_ARRAY_STOP(m, "MT_ARRAY_STOP [PUSH STOP SWITCH]");
            CM.CHK[nAXIS].errLog += "[" + commend + "] MT_ARRAY_STOP [PUSH STOP SWITCH]" + ETC.CrLf;
            return false;
        }
        if (CM.CHK[nAXIS].Ev == "ERR" || CM.CHK[nAXIS].Ev == "err")
        {
            if (!bDonStop)
            {
                for (int k = 0; k < m.Length; k++) CM.OPTION[m[k]].DontStop = false;
            }
            MT_ARRAY_STOP(m, "MT_ARRAY_STOP [ERROR STOP]");
            CM.CHK[nAXIS].errLog += "[" + commend + "] MT_ARRAY_STOP [ERROR STOP]" + ETC.CrLf;
            return false;
        }
        if (CM.CHK[nAXIS].Ev == "EMS" || CM.CHK[nAXIS].Ev == "ems")
        {
            if (!bDonStop)
            {
                for (int k = 0; k < m.Length; k++) CM.OPTION[m[k]].DontStop = false;
            }
            MT_ARRAY_STOP(m, "MT_ARRAY_STOP [EMS STOP]");
            CM.CHK[nAXIS].errLog += "[" + commend + "] MT_ARRAY_STOP [EMS STOP]" + ETC.CrLf;
            return false;
        }
        return true;
    }
#endregion << CHECK MOTION

#region >> RUN MOTION
    public static void HOMEING_STATUS(int mt)
    {
        uint uStatus;
        if (CM.CMD[mt].CMDReset)
        {
            CM.tmReset[mt] += 1;
            if (CM.tmReset[mt] > 100) LAB_.AlarmReset(mCurTeachMotor);
            CM.CMD[mt].CMDReset = false;
        }
        else CM.tmReset[mt] = 0;

        if (CM.CMD[mt].CMDHome)
        {
            CM.tmHome[mt] += 1;
            uStatus = LAB_.GetHomeResult(mt);
            if (!CM.enableHome[mt])
            {
                uStatus = 1;
            } // 모터 스킵 상태

            if (1 == uStatus)
            {
                CM.STS[mt].bHomeComplete = true;
                CM.STS[mt].bHomming = false;
                CM.CMD[mt].CMDHome = false;
                LogWR_.LOG_HOME(mt, "HOME OK");
            } // 홈 동작 완료
            if (30000 < CM.tmHome[mt])
            {
                LAB_.SStop(mt, "HOME TIME-OVER");
                LogWR_.LOG_HOME(mt, "HOME TIME-OVER");
                CM.CMD[mt].CMDHome = false;
            } // 홈 타임오버 알람.
            if (/*INPUT((short)iSTOP) || */CDI.Is[(short)CDI.VtStop] || bPushStop_Rec)
            {
                LAB_.SStop(mt, "HOME USE-STOP");
                LogWR_.LOG_HOME(mt, "HOME TIME-OVER");
                CM.CMD[mt].CMDHome = false;
            } // 홈 진행 중 정지
            if (CM.STS[mt].bAlram && CM.enableHome[mt])
            {
                CM.STS[mt].bErrSVAlarm = true;
                CM.CMD[mt].CMDHome = false;
            } // 홈 진행 중 모터 알람.
        }
        else CM.tmHome[mt] = 0;

        if (CM.bHomeZero[mt])
        {
            CM.tmHomeZero[mt] += 1;
            if (CM.tmHomeZero[mt] > 1000)
            {
                LAB_.MakeZero(mt, 0);
                CM.bHomeZero[mt] = false;
            }
        }
        else CM.tmHomeZero[mt] = 0;
    }

    public static bool PRE_MOVE_CHECK(int m)
    {
        if (bBD)
        {
            UTIL_.DELAY(100);
            return true;
        }
        if (!bAllHomeComplete && eMCStatus != eMachineStatus.INITIAL) return false;
        if (!CM.STS[m].bHomeComplete)
        {
            CE.On(CE.eMTBegin + (CE.eMTGap * m) + CE.eNotHome);
            return false;
        }
        if (!CM.STS[m].bSvOn) LAB_.SvOn(m);
        if (CM.STS[m].bAlram && CM.enableHome[m])
        {
            CE.On(CE.eMTBegin + (CE.eMTGap * m) + CE.eALARM);
            return false;
        }
        return true;
    }

    public static double GetOffset(string cmd)
    {
        string[] arr = cmd.Split(':');
        double offset = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            string[] sArr = arr[i].Split('=');
            if (sArr[0].IndexOf("offset") > -1) offset = double.Parse(sArr[1]);
        }
        return offset;
    } //구동 위치에 offset 값 적용하려고.
    public static double GetSpeed(string cmd)
    {
        string[] arr = cmd.Split(':');
        double spd = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            string[] sArr = arr[i].Split('=');
            if (sArr[0].IndexOf("spd") > -1) spd = double.Parse(sArr[1]);
        }
        return spd;
    }

    public static uint DIRECT_MOVE(int m, int pos, double spd)
    {
        stMoveInfo mi = CM.DATA[m, pos];
        if (spd > CM.SoftData[m].MaxSpd) spd = CM.SoftData[m].MaxSpd;
        if (spd < CM.SoftData[m].MinSpd) spd = CM.SoftData[m].MinSpd;

        if (bBD && bDRYRUN)
        {
            UTIL_.DELAY(500);
            return 0;
        }
        return LAB_.MovePos(m, mi.Pos, spd, spd * 7, spd * 7);
    } //MOVING 완료 !

    public static eRTN MOVE(int nThread, int m, int pos, double toller, bool OnlyStart, bool NoChange, bool DontStop, string cmd, string comment)
    {
        stMoveInfo mv = CM.GetMoveInfo(m, pos);
        mv.Pos += GetOffset(cmd);
        double spd = GetSpeed(cmd);
        if (spd != 0) mv.Spd = spd;
        if (mv.Acc < mv.Spd * 10) mv.Acc = mv.Spd * 10;
        if (mv.Dec < mv.Spd * 10) mv.Dec = mv.Spd * 10;
        if (mv.MoveTime < 5000) mv.MoveTime = 10000;
        comment += "-MOVE";

        int[] mt = { m };
        stMoveInfo[] ms = { mv };
        double[] tollers = { toller };
        bool[] noChanges = { NoChange };
        bool[] onlyStarts = { OnlyStart };
        bool[] dontStop = { DontStop };
        string[] cmds = { cmd };

        return LAB_.Move(nThread, mt, ms, tollers, onlyStarts, noChanges, dontStop, cmds, comment);
    }
    public static eRTN MOVE(int nThread, int m, stMoveInfo mi, double toller, bool onlystart, bool nochange, bool DontStop, string cmd, string comment)
    {
        mi.Pos += GetOffset(cmd);
        double spd = GetSpeed(cmd);
        if (spd != 0) mi.Spd = spd;
        comment += "-MOVE";

        int[] mt = { m };
        stMoveInfo[] pos = { mi };
        double[] tollers = { toller };
        bool[] noChanges = { nochange };
        bool[] onlyStarts = { onlystart };
        bool[] dontStop = { DontStop };
        string[] cmds = { cmd };

        return LAB_.Move(nThread, mt, pos, tollers, onlyStarts, noChanges, dontStop, cmds, comment);
    }

    public static eRTN MUTI_MOVE(int nThread, int[] m, int[] pos, double[] toller, bool[] OnlyStart, bool[] NoChange, bool[] DontStop, string[] cmd, string comment)
    {
        int cMT = m.Length;
        stMoveInfo[] mi = new stMoveInfo[cMT];
        for (int i = 0; i < cMT; i++)
        {
            int mt = m[i];
            int nPos = pos[i];
            mi[i] = CM.GetMoveInfo(mt, nPos);
            mi[i].Pos += GetOffset(cmd[i]);
            double spd = GetSpeed(cmd[i]);
            if (spd != 0) mi[i].Spd = spd;
        }
        comment += "-MUTI_MOVE";
        return LAB_.Move(nThread, m, mi, toller, OnlyStart, NoChange, DontStop, cmd, comment);
    }
    public static eRTN MUTI_MOVE(int nThread, int[] m, stMoveInfo[] mi, double[] toller, bool[] OnlyStart, bool[] NoChange, bool[] DontStop, string[] cmd, string comment)
    {
        int cMT = m.Length;
        for (int i = 0; i < cMT; i++)
        {
            mi[i].Pos += GetOffset(cmd[i]);
            double spd = GetSpeed(cmd[i]);
            if (spd != 0) mi[i].Spd = spd;
        }
        comment += "-MUTI_MOVE";
        return LAB_.Move(nThread, m, mi, toller, OnlyStart, NoChange, DontStop, cmd, comment);
    }

    //같은보드내 동시구동함수(아진 함수에서 멀티구동, 펄스 출력시점 맞출 수 있다)
    public static eRTN MUTI_MOVE_InEachBoard(int nThread, int[] m, int[] pos, double[] toller, bool[] OnlyStart, bool[] NoChange, string[] cmd, string comment)
    {
        int cMT = m.Length;
        stMoveInfo[] mi = new stMoveInfo[cMT];
        for (int i = 0; i < cMT; i++)
        {
            int mt = m[i];
            int ipos = pos[i];
            mi[i] = CM.GetMoveInfo(mt, ipos);
            mi[i].Pos += GetOffset(cmd[i]);
            double spd = GetSpeed(cmd[i]);
            if (spd != 0) mi[i].Spd = spd;
        }
        comment += "-MUTI_MOVE_InEachBoard";
        return LAB_.MutiMoveInEachBoard(nThread, m, mi, toller, OnlyStart, NoChange, cmd, comment);
    }
    public static eRTN MUTI_MOVE_InEachBoard(int nThread, int[] m, stMoveInfo[] mi, double[] toller, bool[] OnlyStart, bool[] NoChange, string[] cmd, string comment)
    {
        int cMT = m.Length;
        for (int i = 0; i < cMT; i++)
        {
            mi[i].Pos += GetOffset(cmd[i]);
            double spd = GetSpeed(cmd[i]);
            if (spd != 0) mi[i].Spd = spd;
        }
        comment += "-MUTI_MOVE_InEachBoard";
        return LAB_.MutiMoveInEachBoard(nThread, m, mi, toller, OnlyStart, NoChange, cmd, comment);
    }
#endregion << RUN MOTION
}