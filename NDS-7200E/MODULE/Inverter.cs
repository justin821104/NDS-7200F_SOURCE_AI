using LIB_.DEFINE;
using Object;
using System;
using System.Collections;
using System.IO.Ports;
using System.Linq;

namespace NDS_7200E.MODULE
{
    public class Iverter : DATA_
    {
        public static bool[] m_IsOpen = new bool[BLADE_.Cnt]; // 통신 연결 상태 확인.

        public const int mInverterMaxCurrent = 29; // 월래는 28.95임
        public static double mRPMGradient = (double)BLADE_.mMaxRpm / 0x3FFF;
        public static double mCurGradient = (double)mInverterMaxCurrent / 0x3FFF;
        public static double[] mRefPRM = new double[BLADE_.Cnt]; // 인버터 속도 지정
        public static double[] mConvActRPM = new double[BLADE_.Cnt]; // 현재 인버터 속도
        public static double[] mConvActCurrent = new double[BLADE_.Cnt]; // 현재 인버터 부하

        public static ushort[] m_ushCmdSpeed = new ushort[BLADE_.Cnt];
        public static ushort[] m_ushActSpeed = new ushort[BLADE_.Cnt];
        public static ushort[] m_ushActCurrent = new ushort[BLADE_.Cnt];
        public static ushort[] m_ushError = new ushort[BLADE_.Cnt];
        public static ushort[] m_ushReady = new ushort[BLADE_.Cnt];

        public static void ClearSendBuffer(int nSpindle) { Colibri.IniControlWord(nSpindle); }

        public static void InterlockRPM(ref double Spindle)
        {
            if (Spindle < BLADE_.mMinRpm) Spindle = BLADE_.mMinRpm;
            if (Spindle >= BLADE_.mInterlockRpm) Spindle = BLADE_.mInterlockRpm;
        }
        public static void InterlockRPM(ref double Sp1, ref double Sp2)
        {
            if (Sp1 < BLADE_.mMinRpm) Sp1 = BLADE_.mMinRpm;
            if (Sp1 >= BLADE_.mInterlockRpm) Sp1 = BLADE_.mInterlockRpm;

            if (Sp2 < BLADE_.mMinRpm) Sp2 = BLADE_.mMinRpm;
            if (Sp2 >= BLADE_.mInterlockRpm) Sp2 = BLADE_.mInterlockRpm;
        }

        static public bool Spindle(int iINVERTER, bool bRUN)
        {
            if (bRUN)
            {
                if (CDO.Is[CDO.SpindleLockAir[iINVERTER]])
                {
                    CE.On(CE.emsSpindleRunFail[iINVERTER]);
                    return false;
                }
                if (!CDI.Is[CDI.AI_SPINDLE_AIR] && !bBD)
                { // 스핀들 에어 알람 
                    CE.On(CE.sMainSpindleAirErr);
                    return false;
                }
                if (CWT.Water[CWT.SpindleCoolingWater[iINVERTER]] < CWT.Set[CWT.SpindleCoolingWater[iINVERTER]])
                { // 에러
                    CE.On(CE.SpindleCoolingWaterFail[iINVERTER]);
                    return false;
                }
                if (CWT.Water[CWT.SpindleCoolingWater[iINVERTER]] > CWT.SetMax[CWT.SpindleCoolingWater[iINVERTER]])
                {
                    CE.On(CE.SpindleCoolinWaaterMaxFail[iINVERTER]);
                    return false;
                }
                Colibri.m_ControlWord[iINVERTER].SwitchOn = 0x01;
                UTIL_.DELAY(700); //Sleep_Sec(1);
                Colibri.m_ControlWord[iINVERTER].EnableOperation = 0x01;
            }
            else
            {
                Colibri.m_ControlWord[iINVERTER].EnableOperation = 0x00;
                UTIL_.Sleep_mSec(5);
                Colibri.m_ControlWord[iINVERTER].SwitchOn = 0x00;
            }
            return true;
        } // 스핀들 인버터 회전 RUN/STOP  함수
        public static void StandardRPM()
        {
            Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eSpindle.Sp1]);
            Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eSpindle.Sp2]);
        }

        static public void SetCommSpindle1()
        {
            if (bBD) return;
            string s = "COM" + Convert.ToInt16(CMC.Is[CMC.ComSpindleInverter1]).ToString();
            if (F.MAIN.spSpindle1.IsOpen) return;
            try
            {
                F.MAIN.spSpindle1.PortName = s;
                F.MAIN.spSpindle1.BaudRate = 57600;
                F.MAIN.spSpindle1.DataBits = 8;
                F.MAIN.spSpindle1.StopBits = StopBits.One;
                F.MAIN.spSpindle1.Parity = Parity.None;
                F.MAIN.spSpindle1.Open();
                UTIL_.DELAY(77);
                if (F.MAIN.spSpindle1.IsOpen) m_IsOpen[(int)eINVERTER.SP1] = true;
            }
            catch (Exception ex)
            {
                LogWR_.SaveLogException("modINVERTER->SetCommSpindle1", ex);
                return;
            }
        }
        static public void SetCommSpindle2()
        {
            if (bBD) return;
            string s = "COM" + Convert.ToInt16(CMC.Is[CMC.ComSpindleInverter2]).ToString();
            if (F.MAIN.spSpindle2.IsOpen) return;
            try
            {
                F.MAIN.spSpindle2.PortName = s;
                F.MAIN.spSpindle2.BaudRate = 57600;
                F.MAIN.spSpindle2.DataBits = 8;
                F.MAIN.spSpindle2.StopBits = StopBits.One;
                F.MAIN.spSpindle2.Parity = Parity.None;
                F.MAIN.spSpindle2.Open();
                UTIL_.DELAY(77);
                if (F.MAIN.spSpindle2.IsOpen) m_IsOpen[(int)eINVERTER.SP2] = true;
            }
            catch (Exception ex)
            {
                LogWR_.SaveLogException("modINVERTER->SetCommSpindle2", ex);
                return;
            }
        }
        public static void SetComSpinlde_Close(eINVERTER nInverter)
        {
            if (eINVERTER.SP1 == nInverter)
            {
                if (F.MAIN.spSpindle1.IsOpen)
                {
                    F.MAIN.spSpindle1.Close();
                    m_IsOpen[(int)eINVERTER.SP1] = false;
                    CBit.Is[CBit.Sp1Rs232] = false;
                    CBit.Is[CBit.Sp1Send] = false;
                }
            }
            else
            {
                if (F.MAIN.spSpindle2.IsOpen)
                {
                    F.MAIN.spSpindle2.Close();
                    m_IsOpen[(int)eINVERTER.SP2] = false;
                    CBit.Is[CBit.Sp2Rs232] = false;
                    CBit.Is[CBit.Sp2Send] = false;
                }
            }
        }

        public static void Send(int nInverter)
        {
            if (nInverter == (int)eINVERTER.SP1) Colibri.SendIverter1Data();
            else Colibri.SendIverter2Data();
        }

        static public bool Run(int iINVERTER, bool bRUN)
        {
            if (bRUN)
            {
                if (CDO.Is[CDO.SpindleLockAir[iINVERTER]])
                {
                    CDO.Is[CDO.SpindleLockAir[iINVERTER]] = false;
                    UTIL_.DELAY(500);
                }
                Colibri.m_ControlWord[iINVERTER].SwitchOn = 0x01;
                UTIL_.DELAY(700); //Sleep_Sec(1);
                Colibri.m_ControlWord[iINVERTER].EnableOperation = 0x01;
                UTIL_.DELAY(77);
            }
            else
            {
                Colibri.m_ControlWord[iINVERTER].EnableOperation = 0x00;
                UTIL_.Sleep_mSec(5);
                Colibri.m_ControlWord[iINVERTER].SwitchOn = 0x00;
            }
            return true;
        }

        static public void Change_SpindleSpeed(int iCH, int iMODE, ref double GetRPM)
        {
            if (iCH == (int)eINVERTER.SP1)
            {
                if (iMODE == (int)eRPM.Standard) mRefPRM[(int)eINVERTER.SP1] = CMC.Is[CMC.StandardRPM];
                else mRefPRM[(int)eINVERTER.SP1] = CMD.Is[CMD.RpmZ1];
            }
            else if (iCH == (int)eINVERTER.SP2)
            {
                if (iMODE == (int)eRPM.Standard) mRefPRM[(int)eINVERTER.SP2] = CMC.Is[CMC.StandardRPM];
                else mRefPRM[(int)eINVERTER.SP2] = CMD.Is[CMD.RpmZ2];
            }
            if (mRefPRM[iCH] < BLADE_.mMinRpm) mRefPRM[iCH] = BLADE_.mMinRpm;
            if (mRefPRM[iCH] >= BLADE_.mMaxRpm) mRefPRM[iCH] = BLADE_.mMaxRpm;
            GetRPM = mRefPRM[iCH];
        } //스핀들 회전 속도 변경

        static public int SetCurRPM(int iINVERTER, double dSetRPM, ref double dSetCurRPM)
        {
            double dRPM = dSetRPM;
            bool bDelay = false;
            if (bBD)
            {
                UTIL_.DELAY(1000);
                dSetCurRPM = dSetRPM;
                return 0;
            }
            if (dSetRPM != mRefPRM[iINVERTER]) bDelay = true;
            if (dRPM < BLADE_.mMinRpm) dRPM = BLADE_.mMinRpm;
            if (dRPM >= BLADE_.mMaxRpm) dRPM = BLADE_.mMaxRpm;
            mRefPRM[iINVERTER] = dRPM;
            dSetCurRPM = dRPM;
            if (bDelay) UTIL_.DELAY(1000);
            return 0;
        }
        public static int SetCurRPM(double dSetRPM_SP1, double dSetRPM_SP2, ref double dSetCurRPM_SP1, ref double dSetCurRPM_SP2)
        {
            double[] dSetRPM = new double[2];
            bool bDelay = false;
            dSetRPM[0] = dSetRPM_SP1;
            dSetRPM[1] = dSetRPM_SP2;
            if (dSetRPM[0] != mRefPRM[0] || dSetRPM[1] != mRefPRM[1]) bDelay = true;
            for (int n = 0; n < 2; n++)
            {
                if (dSetRPM[n] < BLADE_.mMinRpm) dSetRPM[n] = BLADE_.mMinRpm;
                if (dSetRPM[n] >= BLADE_.mMaxRpm) dSetRPM[n] = BLADE_.mMaxRpm;
                mRefPRM[n] = dSetRPM[n];
            }
            dSetCurRPM_SP1 = dSetRPM[0];
            dSetCurRPM_SP2 = dSetRPM[1];
            if (bDelay) UTIL_.DELAY(1000);
            return 0;
        }

        public static void SetRPM(int inverter, double setRPM)
        {
            if (bBD)
            {
                UTIL_.DELAY(1000);
                return;
            }
            bool bDelay = false;
            double dRPM = setRPM;
            if (setRPM != mRefPRM[inverter]) bDelay = true;
            if (dRPM < BLADE_.mMinRpm) dRPM = BLADE_.mMinRpm;
            if (dRPM >= BLADE_.mMaxRpm) dRPM = BLADE_.mMaxRpm;
            mRefPRM[inverter] = dRPM;
            if (bDelay) UTIL_.DELAY(1000);
            return;
        }
        public static void SetRPM(double sp1_rpm, double sp2_rpm)
        {
            double[] dSetRPM = new double[2];
            bool bDelay = false;
            dSetRPM[0] = sp1_rpm;
            dSetRPM[1] = sp2_rpm;
            if (dSetRPM[0] != mRefPRM[0] || dSetRPM[1] != mRefPRM[1]) bDelay = true;
            for (int n = 0; n < 2; n++)
            {
                if (dSetRPM[n] < BLADE_.mMinRpm) dSetRPM[n] = BLADE_.mMinRpm;
                if (dSetRPM[n] >= BLADE_.mMaxRpm) dSetRPM[n] = BLADE_.mMaxRpm;
                mRefPRM[n] = dSetRPM[n];
            }
            if (bDelay) UTIL_.DELAY(1000);
            return;
        }

        static public bool GetBusy(int iINVERTER)
        {
            if (bBD) return true;
            if (BLADE_.Sts[iINVERTER].bBusy) return true;
            return false;
        } //구동  중인지 확인

        static public bool GetState(int iINVERTER)
        {
            if (Colibri.m_ControlWord[iINVERTER].SwitchOn == 0x01 || Colibri.m_ControlWord[iINVERTER].EnableOperation == 0x01) return true;  //BUSY구동 중 -> SPINDLE AIR / SPINDLE COOLING WATER 상태 확인 필요!
            return false; //NOT BUSY (미구동)
        } //현재 인버터 회전 상태

        static public bool GetAlram(int iINVERTER)
        {
            if (BLADE_.Sts[iINVERTER].bAlram) return true;
            return false;
        } //인버터 알람 상태

        static public bool WaitRPM(int iINVERTER, double dRPM)
        {
            long eDelayTime = 0;
            int Delay = CMC.Is[CMC.SpindleRpmReachTime] < 3000 ? 3000 : (int)CMC.Is[CMC.SpindleRpmReachTime]; //(int) 10000;
            if (bBD) return true;

            while (true)
            {
                UTIL_.DELAY(1);
                if (mConvActRPM[iINVERTER] > (dRPM - 1000)) break; //(+/-)
                eDelayTime += 1;
                if (eDelayTime > Delay)
                {
                    CStr.Is[CStr.WaitRPM] = iINVERTER.ToString() + " Act." + mConvActRPM[iINVERTER].ToString() + "/" + dRPM.ToString();
                    CE.On(CE.emsSPRunningOverTime[iINVERTER]);
                    return false;
                }

                if (m_ushError[iINVERTER] != 0)
                {
                    CE.On(CE.emsInverterError[iINVERTER]);
                    return false;
                } //스핀들 인버터 에러 발생 확인 
            }
            return true;
        } // RPM 도달 할때 까지 기다리는 함수

        static public bool AllWaitRPM(double dsSP1_RPM, double dsSP2_RPM)
        {
            long eDelayTime = 0;
            while (true)
            {
                UTIL_.DELAY(1);
                if ((mConvActRPM[(int)eINVERTER.SP1] > (dsSP1_RPM - 500)) && (mConvActRPM[(int)eINVERTER.SP2] > (dsSP2_RPM - 500))) break;  //(+/-)
                eDelayTime += 1;
                if (eDelayTime > 5000)
                {
                    //CE.On(CE.emSP_RunningOverTime, 100);
                    return false;
                }
            }
            return true;
        } // RPM 도달 할때 까지 기다리는 함수

        static public bool ChkSpindleDicingRPM(int isINVERTER, double dSetRPM, ref double RefSetRPM)
        {
            SetCurRPM(isINVERTER, dSetRPM, ref RefSetRPM);
            if (!GetBusy(isINVERTER)) Run(isINVERTER, true);
            if (!WaitRPM(isINVERTER, dSetRPM)) return false;
            return true;
        }
        static public bool AllChkSpindleDicingRPM(double dSetRPM1, double dSetRPM2, ref double RefSetRPM1, ref double RefSetRPM2)
        {
            SetCurRPM(dSetRPM1, dSetRPM2, ref RefSetRPM1, ref RefSetRPM2);
            if (!GetBusy((int)eINVERTER.SP1)) Run((int)eINVERTER.SP1, true);
            if (!GetBusy((int)eINVERTER.SP2)) Run((int)eINVERTER.SP2, true);
            if (!WaitRPM((int)eINVERTER.SP1, dSetRPM1)) return false;
            if (!WaitRPM((int)eINVERTER.SP2, dSetRPM2)) return false;
            return true;
        }
    }

    public class Colibri : DATA_
    {
        //spDataReceived
        public const short DataReceivedSise = 16; //mDNC8.NDC8_SIZE = 16
        static public int SP1RecCnt;
        static public int SP2RecCnt;

        static public byte[] SP1ReceiveData = new byte[16];
        static public byte[] SP2ReceiveData = new byte[16];

        //DNC8 >>
        public const byte DNC8_ZERO = 0x00;
        public const byte DNC8_LEN = 0x0D;
        public const byte DNC8_TDEST = 0x02;
        public const byte DNC8_TSOUR = 0x01;
        public const byte DNC8_TCMD = 0x10;
        public const byte DNC8_RDEST = DNC8_TSOUR;
        public const byte DNC8_RSOUR = DNC8_TDEST;
        public const byte DNC8_RCMD = 0x90;

        public static stDNC8RecvData[] mRecData = new stDNC8RecvData[BLADE_.Cnt];
        static public void Ini_ReceiveData()
        {
            for (int i = 0; i < BLADE_.Cnt; i++)
            {
                mRecData[i].PDO_Header = new byte[BLADE_.Cnt];
                BLADE_.dSetRpm[i] = 0;
            }
        }
        public static stControlWord[] m_ControlWord = new stControlWord[BLADE_.Cnt];
        //DNC8.m_ushCmdSpeed = (ushort)((System.Convert.ToInt32(tbRefRpm.Text) * 0x3fff) / System.Convert.ToInt32(tbMaxRpm.Text));
        static public void IniControlWord(int Ch)
        {
            if (Ch == (int)eINVERTER.SP1)
            {
                m_ControlWord[(int)eINVERTER.SP1].SwitchOn = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].EnableVoltage = 0x01;
                m_ControlWord[(int)eINVERTER.SP1].QuickStop = 0x01;
                m_ControlWord[(int)eINVERTER.SP1].EnableOperation = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Mode0 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Mode1 = 0x01;
                m_ControlWord[(int)eINVERTER.SP1].Mode2 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Hold = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].FaultReset = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Reserved9 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Reserved10 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Reserved11 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Reserved12 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Reserved13 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Reserved14 = 0x00;
                m_ControlWord[(int)eINVERTER.SP1].Reserved15 = 0x00;
            }
            else
            {
                m_ControlWord[(int)eINVERTER.SP2].SwitchOn = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].EnableVoltage = 0x01;
                m_ControlWord[(int)eINVERTER.SP2].QuickStop = 0x01;
                m_ControlWord[(int)eINVERTER.SP2].EnableOperation = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Mode0 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Mode1 = 0x01;
                m_ControlWord[(int)eINVERTER.SP2].Mode2 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].FaultReset = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Hold = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Reserved9 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Reserved10 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Reserved11 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Reserved12 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Reserved13 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Reserved14 = 0x00;
                m_ControlWord[(int)eINVERTER.SP2].Reserved15 = 0x00;
            }
        }

        static public void SendInverterData(int nInverter)
        {
            byte[] SendBuffer1 = new byte[16];
            byte[] SendBuffer2 = new byte[16];

            if (nInverter == (int)eINVERTER.SP1)
            {
                CBit.Is[CBit.Sp1Rs232] = false;
                CBit.Is[CBit.Sp1Send] = true;
                if (!Iverter.m_IsOpen[(int)eINVERTER.SP1]) return;
                CInt.Is[CInt.Sp1ComSendCnt] += 1;
                CInt.Is[CInt.Sp1Send]++;
                GetInverter1TransData(ref SendBuffer1);
            }
            else if (nInverter == (int)eINVERTER.SP2)
            {
                CBit.Is[CBit.Sp2Rs232] = false;
                CBit.Is[CBit.Sp2Send] = true;
                if (!Iverter.m_IsOpen[(int)eINVERTER.SP2]) return;
                CInt.Is[CInt.Sp2ComSendCnt] += 1;
                CInt.Is[CInt.Sp2Send]++;
                GetInverter2TransData(ref SendBuffer2);
            }
            UTIL_.DELAY(100);
            if (nInverter == (int)eINVERTER.SP1) F.MAIN.spSpindle1.Write(SendBuffer1, 0, 16);
            else if (nInverter == (int)eINVERTER.SP2) F.MAIN.spSpindle2.Write(SendBuffer2, 0, 16);
        }

        static public void SendIverter1Data()
        {
            try
            {
                byte[] SendBuffer = new byte[16];
                CBit.Is[CBit.Sp1Rs232] = false;
                CBit.Is[CBit.Sp1Send] = true;
                if (!Iverter.m_IsOpen[(int)eINVERTER.SP1]) return;
                CInt.Is[CInt.Sp1ComSendCnt] += 1;
                CInt.Is[CInt.Sp1Send]++;
                GetInverter1TransData(ref SendBuffer);
                UTIL_.Sleep_mSec(2);
                SP1RecCnt = 0;
                F.MAIN.spSpindle1.Write(SendBuffer, 0, 16);
            }
            catch (Exception exp)
            {
                LogWR_.SaveLogException("modINVERTER->SendInverter1Data", exp);
            }
        }
        static public void SendIverter2Data()
        {
            try
            {
                byte[] SendBuffer = new byte[16];
                CBit.Is[CBit.Sp2Rs232] = false;
                CBit.Is[CBit.Sp2Send] = true;
                if (!Iverter.m_IsOpen[(int)eINVERTER.SP2]) return;
                CInt.Is[CInt.Sp2ComSendCnt] += 1;
                CInt.Is[CInt.Sp2Send]++;
                GetInverter2TransData(ref SendBuffer);
                UTIL_.Sleep_mSec(2);
                SP2RecCnt = 0;
                F.MAIN.spSpindle2.Write(SendBuffer, 0, 16);
            }
            catch (Exception exp)
            {
                LogWR_.SaveLogException("modINVERTER->SendInverter2Data", exp);
            }
        }

        static public void GetRecvData(int nInverter, byte[] pRecev)
        {
            //STATUS WORD
            byte PDOdata0 = pRecev[7];
            byte PDOdata1 = pRecev[8];
            BitArray bStateWord1 = new BitArray(BitConverter.GetBytes(PDOdata0).ToArray());
            BitArray bStateWord2 = new BitArray(BitConverter.GetBytes(PDOdata1).ToArray());
            bool[] state = new bool[16];
            for (int i = 0; i < 8; i++) { state[i] = bStateWord1[i]; }
            for (int i = 0; i < 8; i++) { state[i + 8] = bStateWord2[i]; }

            //NORMALIZED ACTUAL SPEED
            int Detemine = 1;
            byte PDOdata2 = pRecev[9];
            byte PDOdata3 = pRecev[10];
            BitArray bActSpd1 = new BitArray(BitConverter.GetBytes(PDOdata2).ToArray());
            BitArray bActSpd2 = new BitArray(BitConverter.GetBytes(PDOdata3).ToArray());
            bool[] actspd = new bool[16];
            for (int i = 0; i < 8; i++) { actspd[i] = bActSpd1[i]; }
            for (int i = 0; i < 8; i++) { actspd[i + 8] = bActSpd2[i]; }
            int wActSpeed = 0;
            for (int i = 0; i < actspd.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (actspd[i] == true) { wActSpeed += Detemine; }
            }

            //DRIVE ERROR
            Detemine = 1;
            byte PDOdata4 = pRecev[11];
            byte PDOdata5 = pRecev[12];
            BitArray bDrvErr1 = new BitArray(BitConverter.GetBytes(PDOdata4).ToArray());
            BitArray bDrvErr2 = new BitArray(BitConverter.GetBytes(PDOdata5).ToArray());
            bool[] drverr = new bool[16];
            for (int i = 0; i < 8; i++) { drverr[i] = bDrvErr1[i]; }
            for (int i = 0; i < 8; i++) { drverr[i + 8] = bDrvErr2[i]; }
            int wDriError = 0;
            for (int i = 0; i < drverr.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (drverr[i] == true) { wDriError += Detemine; }
            }

            //NORMALIZED ACTUAL CURRENT
            Detemine = 1;
            byte PDOdata6 = pRecev[13];
            byte PDOdata7 = pRecev[14];
            BitArray bActCrt1 = new BitArray(BitConverter.GetBytes(PDOdata6).ToArray());
            BitArray bActCrt2 = new BitArray(BitConverter.GetBytes(PDOdata7).ToArray());
            bool[] actcurrent = new bool[16];
            for (int i = 0; i < 8; i++) { actcurrent[i] = bActCrt1[i]; }
            for (int i = 0; i < 8; i++) { actcurrent[i + 8] = bActCrt2[i]; }
            int wActCurrent = 0;
            for (int i = 0; i < actcurrent.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (actcurrent[i] == true) { wActCurrent += Detemine; }
            }

            //인버터 상태 값.
            mRecData[nInverter].con.ReadyToSwitchOn = Convert.ToUInt16(state[0] == true ? 1 : 0);
            mRecData[nInverter].con.SwitchedOn = Convert.ToUInt16(state[1] == true ? 1 : 0);
            mRecData[nInverter].con.OperationEnabled = Convert.ToUInt16(state[2] == true ? 1 : 0);
            mRecData[nInverter].con.Fault = Convert.ToUInt16(state[3] == true ? 1 : 0);
            mRecData[nInverter].con.VoltageEnabled = Convert.ToUInt16(state[4] == true ? 1 : 0);
            mRecData[nInverter].con.QuickStop = Convert.ToUInt16(state[5] == true ? 1 : 0);
            mRecData[nInverter].con.SwitchOnDisabled = Convert.ToUInt16(state[6] == true ? 1 : 0);
            mRecData[nInverter].con.Warning = Convert.ToUInt16(state[7] == true ? 1 : 0);
            mRecData[nInverter].con.Reserved = Convert.ToUInt16(state[8] == true ? 1 : 0);
            mRecData[nInverter].con.Remote = Convert.ToUInt16(state[9] == true ? 1 : 0);
            mRecData[nInverter].con.TargetReached = Convert.ToUInt16(state[10] == true ? 1 : 0);
            mRecData[nInverter].con.InternalLimitActive = Convert.ToUInt16(state[11] == true ? 1 : 0);
            mRecData[nInverter].con.SpeedZero = Convert.ToUInt16(state[12] == true ? 1 : 0);
            mRecData[nInverter].con.MaxTargetTorqueReached = Convert.ToUInt16(state[13] == true ? 1 : 0);
            mRecData[nInverter].con.Reserved14 = Convert.ToUInt16(state[14] == true ? 1 : 0);
            mRecData[nInverter].con.Reserved15 = Convert.ToUInt16(state[15] == true ? 1 : 0);

            Iverter.m_ushActSpeed[nInverter] = Convert.ToUInt16(wActSpeed);
            Iverter.m_ushActCurrent[nInverter] = Convert.ToUInt16(wActCurrent);
            Iverter.m_ushError[nInverter] = Convert.ToUInt16(wDriError);
            Iverter.m_ushReady[nInverter] = mRecData[nInverter].con.ReadyToSwitchOn;
        }
        static public void GetTransData(ref byte[] pDATA, int numInverter)
        {
            pDATA[0] = DNC8_ZERO;
            pDATA[1] = DNC8_LEN;
            pDATA[2] = DNC8_TDEST;
            pDATA[3] = DNC8_TSOUR;
            pDATA[4] = DNC8_TCMD;
            pDATA[5] = 0x01;
            pDATA[6] = 0x00;

            byte CntWord1 = 0;
            byte CntWord2 = 0;
            if (m_ControlWord[numInverter].SwitchOn > 0) CntWord1 += 1;
            if (m_ControlWord[numInverter].EnableVoltage > 0) CntWord1 += 2;
            if (m_ControlWord[numInverter].QuickStop > 0) CntWord1 += 4;
            if (m_ControlWord[numInverter].EnableOperation > 0) CntWord1 += 8;
            if (m_ControlWord[numInverter].Mode0 > 0) CntWord1 += 16;
            if (m_ControlWord[numInverter].Mode1 > 0) CntWord1 += 32;
            if (m_ControlWord[numInverter].Mode2 > 0) CntWord1 += 64;
            if (m_ControlWord[numInverter].FaultReset > 0) CntWord1 += 128;

            if (m_ControlWord[numInverter].Hold > 0) CntWord2 += 1;
            if (m_ControlWord[numInverter].Reserved9 > 0) CntWord2 += 2;
            if (m_ControlWord[numInverter].Reserved10 > 0) CntWord2 += 4;
            if (m_ControlWord[numInverter].Reserved11 > 0) CntWord2 += 8;
            if (m_ControlWord[numInverter].Reserved12 > 0) CntWord2 += 16;
            if (m_ControlWord[numInverter].Reserved13 > 0) CntWord2 += 32;
            if (m_ControlWord[numInverter].Reserved14 > 0) CntWord2 += 64;
            if (m_ControlWord[numInverter].Reserved15 > 0) CntWord2 += 128;

            pDATA[7] = CntWord1;
            pDATA[8] = CntWord2;

            byte[] spdArr = new byte[2];
            spdArr = BitConverter.GetBytes(Iverter.m_ushCmdSpeed[numInverter]);

            pDATA[9] = spdArr[0];
            pDATA[10] = spdArr[1];

            pDATA[11] = 0x00;
            pDATA[12] = 0x00;

            byte chksum = CalCheckSum(pDATA);
            pDATA[13] = chksum;

            if (numInverter == (int)eINVERTER.SP1)
            {
                //System.Diagnostics.Trace.WriteLine("");
            }
        }
        static public byte CalCheckSum(byte[] pCh)
        {
            int sum = 0;
            for (int i = 1; i < 14; i++)
            {
                sum += pCh[i];
            }
            int ret = 0x0000ff - sum;

            //if (ret < 0) ret = 256 - Math.Abs(ret);
            //if (ret < 0) ret = 256 - Math.Abs(ret);
            //if (ret < 0) ret = 256 - Math.Abs(ret);
            while (ret < 0)
            {
                ret = 256 - Math.Abs(ret);
                UTIL_.DELAY(1);
            }
            return Convert.ToByte(ret);
        }

        static public byte CalSP1CheckSum(byte[] pCh)
        {
            int sum = 0;
            for (int i = 1; i < 14; i++)
            {
                sum += pCh[i];
            }
            int ret = 0x0000ff - sum;

            if (ret < 0) ret = 256 - Math.Abs(ret);
            if (ret < 0) ret = 256 - Math.Abs(ret);
            if (ret < 0) ret = 256 - Math.Abs(ret);
            if (ret < 0) ret = 256 - Math.Abs(ret);
            return Convert.ToByte(ret);
        }
        static public byte CalSP2CheckSum(byte[] pCh)
        {
            int sum = 0;
            for (int i = 1; i < 14; i++)
            {
                sum += pCh[i];
            }
            int ret = 0x0000ff - sum;
            if (ret < 0) ret = 256 - Math.Abs(ret);
            if (ret < 0) ret = 256 - Math.Abs(ret);
            if (ret < 0) ret = 256 - Math.Abs(ret);
            if (ret < 0) ret = 256 - Math.Abs(ret);
            return Convert.ToByte(ret);
        }

        static public void GetInverter1RecvData(byte[] pRecev)
        {
            //STATUS WORD
            byte PDOdata0 = pRecev[7];
            byte PDOdata1 = pRecev[8];
            BitArray bStateWord1 = new BitArray(BitConverter.GetBytes(PDOdata0).ToArray());
            BitArray bStateWord2 = new BitArray(BitConverter.GetBytes(PDOdata1).ToArray());
            bool[] state = new bool[16];
            for (int i = 0; i < 8; i++) { state[i] = bStateWord1[i]; }
            for (int i = 0; i < 8; i++) { state[i + 8] = bStateWord2[i]; }

            //NORMALIZED ACTUAL SPEED
            int Detemine = 1;
            byte PDOdata2 = pRecev[9];
            byte PDOdata3 = pRecev[10];
            BitArray bActSpd1 = new BitArray(BitConverter.GetBytes(PDOdata2).ToArray());
            BitArray bActSpd2 = new BitArray(BitConverter.GetBytes(PDOdata3).ToArray());
            bool[] actspd = new bool[16];
            for (int i = 0; i < 8; i++) { actspd[i] = bActSpd1[i]; }
            for (int i = 0; i < 8; i++) { actspd[i + 8] = bActSpd2[i]; }
            int wActSpeed = 0;
            for (int i = 0; i < actspd.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (actspd[i] == true) { wActSpeed += Detemine; }
            }

            //DRIVE ERROR
            Detemine = 1;
            byte PDOdata4 = pRecev[11];
            byte PDOdata5 = pRecev[12];
            BitArray bDrvErr1 = new BitArray(BitConverter.GetBytes(PDOdata4).ToArray());
            BitArray bDrvErr2 = new BitArray(BitConverter.GetBytes(PDOdata5).ToArray());
            bool[] drverr = new bool[16];
            for (int i = 0; i < 8; i++) { drverr[i] = bDrvErr1[i]; }
            for (int i = 0; i < 8; i++) { drverr[i + 8] = bDrvErr2[i]; }
            int wDriError = 0;
            for (int i = 0; i < drverr.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (drverr[i] == true) { wDriError += Detemine; }
            }

            //NORMALIZED ACTUAL CURRENT
            Detemine = 1;
            byte PDOdata6 = pRecev[13];
            byte PDOdata7 = pRecev[14];
            BitArray bActCrt1 = new BitArray(BitConverter.GetBytes(PDOdata6).ToArray());
            BitArray bActCrt2 = new BitArray(BitConverter.GetBytes(PDOdata7).ToArray());
            bool[] actcurrent = new bool[16];
            for (int i = 0; i < 8; i++) { actcurrent[i] = bActCrt1[i]; }
            for (int i = 0; i < 8; i++) { actcurrent[i + 8] = bActCrt2[i]; }
            int wActCurrent = 0;
            for (int i = 0; i < actcurrent.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (actcurrent[i] == true) { wActCurrent += Detemine; }
            }

            //인버터 상태 값 [(int)enmINVERTER.SPINDLE1].
            mRecData[(int)eINVERTER.SP1].con.ReadyToSwitchOn = Convert.ToUInt16(state[0] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.SwitchedOn = Convert.ToUInt16(state[1] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.OperationEnabled = Convert.ToUInt16(state[2] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.Fault = Convert.ToUInt16(state[3] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.VoltageEnabled = Convert.ToUInt16(state[4] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.QuickStop = Convert.ToUInt16(state[5] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.SwitchOnDisabled = Convert.ToUInt16(state[6] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.Warning = Convert.ToUInt16(state[7] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.Reserved = Convert.ToUInt16(state[8] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.Remote = Convert.ToUInt16(state[9] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.TargetReached = Convert.ToUInt16(state[10] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.InternalLimitActive = Convert.ToUInt16(state[11] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.SpeedZero = Convert.ToUInt16(state[12] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.MaxTargetTorqueReached = Convert.ToUInt16(state[13] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.Reserved14 = Convert.ToUInt16(state[14] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP1].con.Reserved15 = Convert.ToUInt16(state[15] == true ? 1 : 0);

            Iverter.m_ushActSpeed[(int)eINVERTER.SP1] = Convert.ToUInt16(wActSpeed);
            Iverter.m_ushActCurrent[(int)eINVERTER.SP1] = Convert.ToUInt16(wActCurrent);
            Iverter.m_ushError[(int)eINVERTER.SP1] = Convert.ToUInt16(wDriError);
            Iverter.m_ushReady[(int)eINVERTER.SP1] = mRecData[(int)eINVERTER.SP1].con.ReadyToSwitchOn;
        }
        static public void GetInverter1TransData(ref byte[] pDATA)
        {
            pDATA[0] = DNC8_ZERO;
            pDATA[1] = DNC8_LEN;
            pDATA[2] = DNC8_TDEST;
            pDATA[3] = DNC8_TSOUR;
            pDATA[4] = DNC8_TCMD;
            pDATA[5] = 0x01;
            pDATA[6] = 0x00;

            byte CntWord1 = 0;
            byte CntWord2 = 0;
            if (m_ControlWord[(int)eINVERTER.SP1].SwitchOn > 0) CntWord1 += 1;
            if (m_ControlWord[(int)eINVERTER.SP1].EnableVoltage > 0) CntWord1 += 2;
            if (m_ControlWord[(int)eINVERTER.SP1].QuickStop > 0) CntWord1 += 4;
            if (m_ControlWord[(int)eINVERTER.SP1].EnableOperation > 0) CntWord1 += 8;
            if (m_ControlWord[(int)eINVERTER.SP1].Mode0 > 0) CntWord1 += 16;
            if (m_ControlWord[(int)eINVERTER.SP1].Mode1 > 0) CntWord1 += 32;
            if (m_ControlWord[(int)eINVERTER.SP1].Mode2 > 0) CntWord1 += 64;
            if (m_ControlWord[(int)eINVERTER.SP1].FaultReset > 0) CntWord1 += 128;

            if (m_ControlWord[(int)eINVERTER.SP1].Hold > 0) CntWord2 += 1;
            if (m_ControlWord[(int)eINVERTER.SP1].Reserved9 > 0) CntWord2 += 2;
            if (m_ControlWord[(int)eINVERTER.SP1].Reserved10 > 0) CntWord2 += 4;
            if (m_ControlWord[(int)eINVERTER.SP1].Reserved11 > 0) CntWord2 += 8;
            if (m_ControlWord[(int)eINVERTER.SP1].Reserved12 > 0) CntWord2 += 16;
            if (m_ControlWord[(int)eINVERTER.SP1].Reserved13 > 0) CntWord2 += 32;
            if (m_ControlWord[(int)eINVERTER.SP1].Reserved14 > 0) CntWord2 += 64;
            if (m_ControlWord[(int)eINVERTER.SP1].Reserved15 > 0) CntWord2 += 128;

            pDATA[7] = CntWord1;
            pDATA[8] = CntWord2;

            byte[] spdArr = new byte[2];
            spdArr = BitConverter.GetBytes(Iverter.m_ushCmdSpeed[(int)eINVERTER.SP1]);

            pDATA[9] = spdArr[0];
            pDATA[10] = spdArr[1];

            pDATA[11] = 0x00;
            pDATA[12] = 0x00;

            byte chksum = CalSP1CheckSum(pDATA);
            pDATA[13] = chksum;
        }

        static public void GetInverter2RecvData(byte[] pRecev)
        {
            //STATUS WORD
            byte PDOdata0 = pRecev[7];
            byte PDOdata1 = pRecev[8];
            BitArray bStateWord1 = new BitArray(BitConverter.GetBytes(PDOdata0).ToArray());
            BitArray bStateWord2 = new BitArray(BitConverter.GetBytes(PDOdata1).ToArray());
            bool[] state = new bool[16];
            for (int i = 0; i < 8; i++) { state[i] = bStateWord1[i]; }
            for (int i = 0; i < 8; i++) { state[i + 8] = bStateWord2[i]; }

            //NORMALIZED ACTUAL SPEED
            int Detemine = 1;
            byte PDOdata2 = pRecev[9];
            byte PDOdata3 = pRecev[10];
            BitArray bActSpd1 = new BitArray(BitConverter.GetBytes(PDOdata2).ToArray());
            BitArray bActSpd2 = new BitArray(BitConverter.GetBytes(PDOdata3).ToArray());
            bool[] actspd = new bool[16];
            for (int i = 0; i < 8; i++) { actspd[i] = bActSpd1[i]; }
            for (int i = 0; i < 8; i++) { actspd[i + 8] = bActSpd2[i]; }
            int wActSpeed = 0;
            for (int i = 0; i < actspd.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (actspd[i] == true) { wActSpeed += Detemine; }
            }

            //DRIVE ERROR
            Detemine = 1;
            byte PDOdata4 = pRecev[11];
            byte PDOdata5 = pRecev[12];
            BitArray bDrvErr1 = new BitArray(BitConverter.GetBytes(PDOdata4).ToArray());
            BitArray bDrvErr2 = new BitArray(BitConverter.GetBytes(PDOdata5).ToArray());
            bool[] drverr = new bool[16];
            for (int i = 0; i < 8; i++) { drverr[i] = bDrvErr1[i]; }
            for (int i = 0; i < 8; i++) { drverr[i + 8] = bDrvErr2[i]; }
            int wDriError = 0;
            for (int i = 0; i < drverr.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (drverr[i] == true) { wDriError += Detemine; }
            }

            //NORMALIZED ACTUAL CURRENT
            Detemine = 1;
            byte PDOdata6 = pRecev[13];
            byte PDOdata7 = pRecev[14];
            BitArray bActCrt1 = new BitArray(BitConverter.GetBytes(PDOdata6).ToArray());
            BitArray bActCrt2 = new BitArray(BitConverter.GetBytes(PDOdata7).ToArray());
            bool[] actcurrent = new bool[16];
            for (int i = 0; i < 8; i++) { actcurrent[i] = bActCrt1[i]; }
            for (int i = 0; i < 8; i++) { actcurrent[i + 8] = bActCrt2[i]; }
            int wActCurrent = 0;
            for (int i = 0; i < actcurrent.Length; i++)
            {
                Detemine *= i == 0 ? 1 : 2;
                if (actcurrent[i] == true) { wActCurrent += Detemine; }
            }

            //인버터 상태 값 [(int)enmINVERTER.SPINDLE2].
            mRecData[(int)eINVERTER.SP2].con.ReadyToSwitchOn = Convert.ToUInt16(state[0] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.SwitchedOn = Convert.ToUInt16(state[1] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.OperationEnabled = Convert.ToUInt16(state[2] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.Fault = Convert.ToUInt16(state[3] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.VoltageEnabled = Convert.ToUInt16(state[4] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.QuickStop = Convert.ToUInt16(state[5] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.SwitchOnDisabled = Convert.ToUInt16(state[6] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.Warning = Convert.ToUInt16(state[7] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.Reserved = Convert.ToUInt16(state[8] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.Remote = Convert.ToUInt16(state[9] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.TargetReached = Convert.ToUInt16(state[10] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.InternalLimitActive = Convert.ToUInt16(state[11] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.SpeedZero = Convert.ToUInt16(state[12] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.MaxTargetTorqueReached = Convert.ToUInt16(state[13] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.Reserved14 = Convert.ToUInt16(state[14] == true ? 1 : 0);
            mRecData[(int)eINVERTER.SP2].con.Reserved15 = Convert.ToUInt16(state[15] == true ? 1 : 0);

            Iverter.m_ushActSpeed[(int)eINVERTER.SP2] = Convert.ToUInt16(wActSpeed);
            Iverter.m_ushActCurrent[(int)eINVERTER.SP2] = Convert.ToUInt16(wActCurrent);
            Iverter.m_ushError[(int)eINVERTER.SP2] = Convert.ToUInt16(wDriError);
            Iverter.m_ushReady[(int)eINVERTER.SP2] = mRecData[(int)eINVERTER.SP2].con.ReadyToSwitchOn;
        }
        static public void GetInverter2TransData(ref byte[] pDATA)
        {
            pDATA[0] = DNC8_ZERO;
            pDATA[1] = DNC8_LEN;
            pDATA[2] = DNC8_TDEST;
            pDATA[3] = DNC8_TSOUR;
            pDATA[4] = DNC8_TCMD;
            pDATA[5] = 0x01;
            pDATA[6] = 0x00;

            byte CntWord1 = 0;
            byte CntWord2 = 0;
            if (m_ControlWord[(int)eINVERTER.SP2].SwitchOn > 0) CntWord1 += 1;
            if (m_ControlWord[(int)eINVERTER.SP2].EnableVoltage > 0) CntWord1 += 2;
            if (m_ControlWord[(int)eINVERTER.SP2].QuickStop > 0) CntWord1 += 4;
            if (m_ControlWord[(int)eINVERTER.SP2].EnableOperation > 0) CntWord1 += 8;
            if (m_ControlWord[(int)eINVERTER.SP2].Mode0 > 0) CntWord1 += 16;
            if (m_ControlWord[(int)eINVERTER.SP2].Mode1 > 0) CntWord1 += 32;
            if (m_ControlWord[(int)eINVERTER.SP2].Mode2 > 0) CntWord1 += 64;
            if (m_ControlWord[(int)eINVERTER.SP2].FaultReset > 0) CntWord1 += 128;

            if (m_ControlWord[(int)eINVERTER.SP2].Hold > 0) CntWord2 += 1;
            if (m_ControlWord[(int)eINVERTER.SP2].Reserved9 > 0) CntWord2 += 2;
            if (m_ControlWord[(int)eINVERTER.SP2].Reserved10 > 0) CntWord2 += 4;
            if (m_ControlWord[(int)eINVERTER.SP2].Reserved11 > 0) CntWord2 += 8;
            if (m_ControlWord[(int)eINVERTER.SP2].Reserved12 > 0) CntWord2 += 16;
            if (m_ControlWord[(int)eINVERTER.SP2].Reserved13 > 0) CntWord2 += 32;
            if (m_ControlWord[(int)eINVERTER.SP2].Reserved14 > 0) CntWord2 += 64;
            if (m_ControlWord[(int)eINVERTER.SP2].Reserved15 > 0) CntWord2 += 128;

            pDATA[7] = CntWord1;
            pDATA[8] = CntWord2;

            byte[] spdArr = new byte[2];
            spdArr = BitConverter.GetBytes(Iverter.m_ushCmdSpeed[(int)eINVERTER.SP2]);

            pDATA[9] = spdArr[0];
            pDATA[10] = spdArr[1];

            pDATA[11] = 0x00;
            pDATA[12] = 0x00;

            byte chksum = CalCheckSum(pDATA);
            pDATA[13] = chksum;
        }
    }
}