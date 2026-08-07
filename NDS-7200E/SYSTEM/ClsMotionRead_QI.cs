using LIB_.DEFINE;
using NDS_7200E.MODULE;
using System;

namespace NDS_7200E.SYSTEM
{
    public class MOTION_STATUS : DATA_
    {
        public void RUN()
        {
            while (true)
            {
                if (gExit) return;
                UTIL_.DELAY(1);
                if (bBD) continue;
                DoRead();
                READ_SPINDLE();
                INTERLOCK.State();
            }
        }

        public void DoRead()
        {
            for (int m = 0; m < CM.Cnt; m++)
            {
                WRAP_.READ_STATUS(m);
                WRAP_.CHK_CURRENT_STATUS(m, 1);
            }
        }
        public void READ_SPINDLE()
        {
            for (int i = 0; i < BLADE_.Cnt; i++)
            {
                Iverter.mConvActRPM[i] = double.Parse(string.Format("{0:0.###}", Iverter.m_ushActSpeed[i] * Iverter.mRPMGradient));
                Iverter.mConvActCurrent[i] = double.Parse(string.Format("{0:0.###}", Iverter.m_ushActCurrent[i] * Iverter.mCurGradient));

                BLADE_.Sts[i].ActCur = Iverter.mConvActCurrent[i];
                BLADE_.Sts[i].CurrentSpd = Iverter.mConvActRPM[i];
                BLADE_.Sts[i].RefSpd = Iverter.mRefPRM[i];
                Iverter.m_ushCmdSpeed[i] = (ushort)((Iverter.mRefPRM[i] * 0x3fff) / BLADE_.mMaxRpm);
                BLADE_.Sts[i].CmdSpeed = Iverter.m_ushCmdSpeed[i];

                if (Iverter.m_ushError[i] != 0) BLADE_.Sts[i].bAlram = true;
                else BLADE_.Sts[i].bAlram = false;

                if (Iverter.m_ushReady[i] == 1) BLADE_.Sts[i].bReady = true;
                else BLADE_.Sts[i].bReady = false;

                if (Iverter.mConvActRPM[i] >= (BLADE_.mMinRpm - 500)) BLADE_.Sts[i].bBusy = true;
                else BLADE_.Sts[i].bBusy = false;
            }
        }
    }

    public class HOMMING_STATUS : DATA_
    {
        public void RUN()
        {
            do
            {
                if (gExit) break;
                UTIL_.DELAY(3);
                for (int m = 0; m < CM.Cnt; m++)
                {
                    WRAP_.HOMEING_STATUS(m);
                }
            } while (true);
        }
    }

    public class IO_STATUS : DATA_
    {
        public void RUN()
        {
            do
            {
                if (gExit) break;
                UTIL_.DELAY(3);
                LAB_.ReadInput();
                LAB_.WriteOutput();
            } while (true);
        }
    }

    public class ANALOG_STATUS : DATA_
    {
        double ConversionAD;
        double[] arrVolt = new double[32];
        readonly double[] arrGrad = { 25, 25, 25, 25, 25, 25, 25, 25,
                                        20.2, 20.2, 20.2, 20.2, 20.2, 25, 25, 25,
                                        20, 20, 23.8, 23.8, 20, 20, 25, 20,
                                        20, 20, 20, 20, 20, 20, 20, 20
        };
        
        public void RUN() {
            do {
                if (gExit) break;
                UTIL_.DELAY(3);
                if (CAI.AIO_T1) GetADValue_T1();
                else            GetADValue();
            } while (true);
        }

        public void GetADValue() { //mSET_AI
            LAB_.GetMultiVolt(CAI.Ch, ref arrVolt);
            for (int i = 0; i < CAI.Cnt; i++) {
                try {
                    CAI.Volt[i] = Math.Truncate(arrVolt[i] * 1000) / 1000;
                    if (i == CAI.LASER_SENSOR) {
                        CAI.Volt[i] += CMC.Is[CMC.LaserSensorOffsetVolt];
                        CDbl.Is[CDbl.CurLaserDistanceSt1] = Math.Round((CAI.Volt[i] - CMC.Is[CMC.LaserMeasureSt1ZeroVolt]) * DATA_.Gradient, 3);
                        CDbl.Is[CDbl.CurLaserDistanceSt2] = Math.Round((CAI.Volt[i] - CMC.Is[CMC.LaserMeasureSt2ZeroVolt]) * DATA_.Gradient, 3);
                    } //Volt
                    if (i == CAI.SP1_NCS || i == CAI.SP2_NCS || i == CAI.ChkMATERIAL_2EA || i == CAI.LASER_SENSOR) {
                        CAI.Measure[i] = Math.Round(CAI.Volt[i], 3);
                    } //Volt

                    if (i == CAI.DIRVE_AIR || i == CAI.BLOW_AIR1 || i == CAI.BLOW_AIR2 || i == CAI.SPINDLE_AIR || i == CAI.PICKER_FLOW || i == CAI.BLOW_AIR1_FLOW || i == CAI.BLOW_AIR2_FLOW || i == CAI.PICKER_AIR ||
                        i == CAI.DRIVE_AIR_FLOW || i == CAI.SPINDLE_AIR_FLOW ||
                        i == CAI.PICKER_AIR || i == CAI.SPINDLE_AIR_FLOW || i == CAI.DRIVE_AIR_FLOW || i == CAI.BLOW_AIR1_FLOW || i == CAI.BLOW_AIR2_FLOW || i == CAI.PICKER_FLOW)
                    {
                        CAI.Measure[i] = Math.Round((CAI.Volt[i] - 1) * 0.25, 3);
                        if (CAI.Measure[i] < 0) CAI.Measure[i] = 0;
                    } //Mpa
                    if (i == CAI.STAGE1_WORK_VAC || i == CAI.STAGE1_CHUCK_VAC || i == CAI.STAGE2_WORK_VAC || i == CAI.STAGE2_CHUCK_VAC ||
                        i == CAI.SPINDLE_WORK_VAC || i == CAI.LD_PKR_VAC)
                    {
                        CAI.Measure[i] = Math.Round((CAI.Volt[i] - 1) * 25.25, 3);
                        if (CAI.Measure[i] < 0) CAI.Measure[i] = 0;
                    } //Kpa

                    ConversionAD = arrGrad[i] * CAI.Volt[i];
                    if (i == CAI.DIRVE_AIR || i == CAI.BLOW_AIR1 || i == CAI.BLOW_AIR2 || i == CAI.SPINDLE_AIR || i == CAI.PICKER_FLOW || i == CAI.BLOW_AIR1_FLOW || i == CAI.BLOW_AIR2_FLOW || i == CAI.PICKER_AIR ||
                        i == CAI.DRIVE_AIR_FLOW || i == CAI.SPINDLE_AIR_FLOW ||
                        i == CAI.PICKER_AIR || i == CAI.SPINDLE_AIR_FLOW || i == CAI.DRIVE_AIR_FLOW || i == CAI.BLOW_AIR1_FLOW || i == CAI.BLOW_AIR2_FLOW || i == CAI.PICKER_FLOW ||
                        i == CAI.STAGE1_WORK_VAC || i == CAI.STAGE1_CHUCK_VAC || i == CAI.STAGE2_WORK_VAC || i == CAI.STAGE2_CHUCK_VAC ||
                        i == CAI.SPINDLE_WORK_VAC || i == CAI.LD_PKR_VAC)
                    {
                        if (CAI.Measure[i] >= CAI.Set[i])           CDI.Is[CDI.AI_DRIVE_AIR + i] = true;
                        else                                        CDI.Is[CDI.AI_DRIVE_AIR + i] = false;

                        if (CAI.Measure[i] > CAI.SetMax[i])         CAI.Max[i] = true;
                        else                                        CAI.Max[i] = false;

                        if (i == CAI.STAGE1_CHUCK_VAC) {
                            if (CAI.Measure[i] >= CAI.SetMax[i])    bStage1BarChekVac = true;
                            else                                    bStage1BarChekVac = false;
                        }
                        if (i == CAI.STAGE2_CHUCK_VAC) {
                            if (CAI.Measure[i] >= CAI.SetMax[i])    bStage2BarChekVac = true;
                            else                                    bStage2BarChekVac = false;
                        }
                    }
                    else {
                        if (ConversionAD >= CAI.Set[i])             CDI.Is[CDI.AI_DRIVE_AIR + i] = true;
                        else                                        CDI.Is[CDI.AI_DRIVE_AIR + i] = false;

                        if (ConversionAD > CAI.SetMax[i])           CAI.Max[i] = true;
                        else                                        CAI.Max[i] = false;
                    }
                    CAI.Value[i] = Math.Round(ConversionAD, 1);
                    if (CAI.ChkMATERIAL_2EA == i)               CAI.Conv[CAI.ChkMATERIAL_2EA] = Math.Round((CAI.Volt[i] * 2) - 5, 3);
                    if (CAI.SP1_NCS == i || CAI.SP2_NCS == i)   CAI.Conv[i] = (short)(CAI.Volt[i] * 3276.8);
                }
                catch (Exception ex) {
                    LogWR_.SaveLogException("GetADValue Reading Fail (arrVolt Length : " + arrVolt.Length.ToString() + "CAI Cnt : " + CAI.Cnt.ToString() + ")", ex);
                }
            }
        }

        public void GetADValue_T1() {
            int nMod, iOff, nOUT1, nOUT2;
            uint uReadWord, sum, temp;
            double SetAD, SetMaxAD, AIValte, ConversionAD;

            for (int m = 0; m < CAI.ModNum.Length; m++) {
                for (int i = 0; i < CAI.Offset.Length; i++) {
                    nMod = CAI.ModNum[m];
                    iOff = CAI.Offset[i];
                    if (nMod == 2 && iOff == 0) UTIL_.DELAY(1);
                    if (nMod == 4) UTIL_.DELAY(1);

                    uReadWord = 0;
                    CAXD.AxdiReadInportWord(nMod, iOff, ref uReadWord);
                    CAI.mREAD_WORD[m].Add(uReadWord);
                    if (CAI.mREAD_WORD[m].Count > 1) CAI.mREAD_WORD[m].RemoveAt(0);

                    sum = 0;
                    foreach (uint value in CAI.mREAD_WORD[m]) sum += value;
                    temp = sum / (uint)(CAI.mREAD_WORD[m].Count);

                    nOUT1 = CDO.aOut1[m];
                    nOUT2 = CDO.aOut2[m];
                    SetAD = CAI.Set[i + (8 * m)]; //최소값
                    SetMaxAD = CAI.SetMax[i + (8 * m)]; //최대값
                    SetOutput(nOUT1, nOUT2, nMod, i);

                    if (nMod == 2 || nMod == 3) {
                        ConversionAD = (temp & 0x03ff) * 0.1; //12bit 아날로그 값.
                        AIValte = (ConversionAD * 0.03) + 1; //WHYB * 0.04? 1V-5V라 +1함
                    } 
                    else {
                        ConversionAD = Math.Round((temp / 3276.8), 4); //(temp / 32768) * 0.1; ////16bit 아날로그 값
                        AIValte = ConversionAD;
                    } // 4 모듈은 16 bit

                    if (ConversionAD >= SetAD) {
                        if (CDI.AI_BLOW_AIR1 == CDI.AI_DRIVE_AIR + i + (8 * m)) {
                            //UTIL_.DELAY(1);
                        }
                        CDI.Is[CDI.AI_DRIVE_AIR + i + (8 * m)] = true; 
                    }
                    else {
                        if (CDI.AI_BLOW_AIR1 == CDI.AI_DRIVE_AIR + i + (8 * m)) {
                            //UTIL_.DELAY(1);
                        }
                        CDI.Is[CDI.AI_DRIVE_AIR + i + (8 * m)] = false;
                    }
                    CAI.Get[i + (8 * m)]        = ConversionAD;
                    CAI.Volt[i + (8 * m)]           = AIValte;
                    CAI.SetConversion[i + (8 * m)]  = (AIValte - 1) * 0.3;//0.225;

                    if (CAI.ChkMATERIAL_2EA == i + (8 * m)) {
                        CAI.Conv[CAI.ChkMATERIAL_2EA] = Math.Round((CAI.Get[i + (8 * m)] * 2) - 5, 3);
                    }
                    if (CAI.SP1_NCS == i + (8 * m) || CAI.SP2_NCS == i + (8 * m)) {
                        CAI.Conv[i + (8 * m)] = CAI.Get[i + (8 * m)];
                    }

                    int numIN = CAI.Input[m] + (i * 16);
                    if (i + (8 * m) == CAI.DIRVE_AIR || i + (8 * m) == CAI.BLOW_AIR1 || i + (8 * m) == CAI.BLOW_AIR2 || i + (8 * m) == CAI.SPINDLE_AIR || i + (8 * m) == CAI.PICKER_FLOW || i + (8 * m) == CAI.BLOW_AIR1_FLOW || i + (8 * m) == CAI.BLOW_AIR2_FLOW || i + (8 * m) == CAI.PICKER_AIR ||
                       i + (8 * m) == CAI.DRIVE_AIR_FLOW || i + (8 * m) == CAI.SPINDLE_AIR_FLOW ||
                       i + (8 * m) == CAI.PICKER_AIR || i + (8 * m) == CAI.SPINDLE_AIR_FLOW || i + (8 * m) == CAI.DRIVE_AIR_FLOW || i + (8 * m) == CAI.BLOW_AIR1_FLOW || i + (8 * m) == CAI.BLOW_AIR2_FLOW || i + (8 * m) == CAI.PICKER_FLOW)
                    {
                        CAI.Measure[i + (8 * m)] = Math.Round((CAI.Volt[i + (8 * m)]) * 0.25, 3);
                        if (CAI.Measure[i + (8 * m)] < 0) CAI.Measure[i + (8 * m)] = 0;
                        if (CAI.Measure[i + (8 * m)] >= SetAD) CDI.Is[numIN] = true;
                        else CDI.Is[numIN] = false;
                        if (CAI.Measure[i + (8 * m)] > SetMaxAD) CAI.Max[i + (8 * m)] = true;
                        else CAI.Max[i + (8 * m)] = false;
                    } //Mpa
                    else if (i + (8 * m) == CAI.STAGE1_WORK_VAC || i + (8 * m) == CAI.STAGE1_CHUCK_VAC || i + (8 * m) == CAI.STAGE2_WORK_VAC || i + (8 * m) == CAI.STAGE2_CHUCK_VAC ||
                        i + (8 * m) == CAI.SPINDLE_WORK_VAC  || i + (8 * m) == CAI.LD_PKR_VAC)
                    {
                        CAI.Measure[i + (8 * m)] = Math.Round((CAI.Volt[i + (8 * m)] - 1) * 25.25, 3);
                        if (CAI.Measure[i + (8 * m)] < 0) CAI.Measure[i + (8 * m)] = 0;
                        if (CAI.Measure[i + (8 * m)] >= SetAD)  CDI.Is[numIN] = true;
                        else                                    CDI.Is[numIN] = false;
                        if (CAI.Measure[i + (8 * m)] > SetMaxAD) CAI.Max[i + (8 * m)] = true;
                        else CAI.Max[i + (8 * m)] = false;
                    } //Kpa
                    else if (i + (8 * m) == CAI.LASER_SENSOR) {
                        CAI.Volt[i + (8 * m)] += CMC.Is[CMC.LaserSensorOffsetVolt];
                        CDbl.Is[CDbl.CurLaserDistanceSt1] = Math.Round((CAI.Volt[i + (8 * m)] - CMC.Is[CMC.LaserMeasureSt1ZeroVolt]) * DATA_.Gradient, 3);
                        CDbl.Is[CDbl.CurLaserDistanceSt2] = Math.Round((CAI.Volt[i + (8 * m)] - CMC.Is[CMC.LaserMeasureSt2ZeroVolt]) * DATA_.Gradient, 3);
                    }// LASER SENSOR OFFSET VOLT 적용
                    else {
                        //ConversionAD = arrGrad[i] * mVOLT[i + (8 * m)]; //이거 왜한거지?
                        if (ConversionAD >= SetAD)      CDI.Is[numIN] = true;
                        else                            CDI.Is[numIN] = false;
                        if (ConversionAD > SetMaxAD)    CAI.Max[i + (8 * m)] = true;
                        else                            CAI.Max[i + (8 * m)] = false;
                    } //그이외에것들
                }
            }
        }
        void SetOutput(int out1, int out2, int mod, int offset) {
            int o1 = out1 + (offset * 16);
            int o2 = out2 + (offset * 16);
            bool bOUT1 = CDO.Is[o1]; //V
            bool bOUT2 = CDO.Is[o2]; //B

            if (mod == 2 || mod == 3) { //12bit
                if (bOUT1) {
                    CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 10, 1);
                    CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 11, 0);
                    if (!CDO.Is[o1]) CDO.Is[o1] = true;
                    if (CDO.Is[o2]) CDO.Is[o2] = false;
                } //VAC
                else if (bOUT2) {
                    CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 10, 0);
                    CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 11, 1);
                    if (CDO.Is[o1]) CDO.Is[o1] = false;
                    if (!CDO.Is[o2]) CDO.Is[o2] = true;
                } //BLOW
                else {
                    CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 10, 0);
                    CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 11, 0);
                    if (CDO.Is[o1]) CDO.Is[o1] = false;
                    if (CDO.Is[o2]) CDO.Is[o2] = false;
                } //FREE
            }
            else { //16bit
                //if (bOUT1)  CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 10, 1);
                //else        CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 10, 0);
                //
                //if (bOUT2)  CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 11, 1);
                //else        CAXD.AxdoWriteOutportBit(mod, (16 * offset) + 11, 0);
            }
        }
    }
}