using LIB_.DEFINE;
using NDS_7200E.SEQ;
using Object;
using System;
using System.IO.Ports;
using System.Text;

namespace NDS_7200E.MODULE
{
    public static class TOWER
    {
        public static SerialPort sSERIAL = new SerialPort();
        public const string STX = "02";
        public const string ETX = "03";
        public const string INSERT = "84";
        public const string LED_ON = "02860a0050004f0057003d003100f603"; //02860a0050004f0057003d003100f603
        public const string LED_OFF = "02860a0050004f0057003d003000f503"; //02860a0050004f0057003d003000f503
        public static double dMTBI = 0;
        public static double dMTTR = 0;
        public static int iErrCnt = 0;

        public static string bufferSendMessage = "";

        public static bool PortOpen()
        {
            if (DATA_.bBD) return false;
            try
            {
                string s = "COM" + (Convert.ToInt16(CMC.Is[CMC.TowerComPort])).ToString();
                if (sSERIAL.IsOpen) return true;

                sSERIAL.PortName = s;
                sSERIAL.BaudRate = 115200;
                sSERIAL.DataBits = 8;
                sSERIAL.StopBits = StopBits.One;
                //sSERIAL.Parity = Parity.None;
                sSERIAL.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
                sSERIAL.Open();
                return true;
            }
            catch (SystemException ex)
            {
                LogWR_.SaveLogException("modTOWER->portOpen", ex);
                return false;
            }
        }
        public static void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            sSERIAL = (SerialPort)sender;
            string indata = sSERIAL.ReadExisting();
            Console.Write(indata);
        }
        public static bool PortClose()
        {
            try
            {
                if (null != sSERIAL)
                {
                    if (sSERIAL.IsOpen)
                    {
                        sSERIAL.Close();
                        // sSERIAL.Dispose();
                        //  sSERIAL = null;
                        return true;
                    }
                }
                return false;
            }
            catch (SystemException ex)
            {
                LogWR_.SaveLogException("modTOWER->PortClose", ex);
                return false;
            }
        }

        public static bool Send(string hexStr, bool notStx = false)
        {
            if (sSERIAL == null || DATA_.bBD) return false;
            if (!sSERIAL.IsOpen) PortOpen();
            if (!sSERIAL.IsOpen) return false;

            string strLength;
            string strLengthData;
            string checkSumMsg;
            string result_CheckSumMsg;
            string sendMsg;
            if (notStx == false)
            {
                strLength = String.Format("{0:X4}", (int)(hexStr.Length / 2)); //16진수 4자리수로 반환
                strLengthData = strLength.Substring(2, 2) + strLength.Substring(0, 2); //반환된 16진수값의 위치변환 (뒤 2자리와, 앞 2자리)
                checkSumMsg = STX + INSERT + strLengthData + hexStr;
                result_CheckSumMsg = getCheckSum(checkSumMsg);
                sendMsg = checkSumMsg + result_CheckSumMsg + ETX;
            }
            else
            {
                sendMsg = hexStr;
            }

            byte[] sendBytes = new byte[sendMsg.Length / 2];
            for (int i = 0; i < sendBytes.Length; i++)
            {
                sendBytes[i] = Convert.ToByte(sendMsg.Substring(i * 2, 2), 16);
            }
            sSERIAL.Write(sendBytes, 0, sendBytes.Length);
            return true;
        }
        public static string getCheckSum(string str)
        {
            string input;
            string hex;
            string resultHex;
            int chkSum = 0;
            int ioop = (str.Length / 2);
            for (int i = 0; i < ioop; i++)
            {
                input = str.Substring((i * 2), 2);
                chkSum = chkSum + Convert.ToInt32(input, 16);
            }//들어온 16진수값을 10진수(정수)로 변환하여 값을 다 더한다.

            //총합의 값을 16진수로 다시 변환한뒤 총합의 마지막 2자리를 반환한다.
            hex = String.Format("{0:X}", (int)chkSum);
            resultHex = hex.Substring(hex.Length - 2, 2);
            return resultHex;
        }
        public static string getStringToUnicode(string str)
        {
            StringBuilder ret = new StringBuilder();
            string input = str;
            char[] values = input.ToCharArray();// 유니코드 문자 배열을 생성한다.

            foreach (char _char in values)
            {
                // 한글 필터링
                if (char.GetUnicodeCategory(_char) == System.Globalization.UnicodeCategory.OtherLetter)
                {
                    int value = Convert.ToInt32(_char);
                    string hex = String.Format("{0:X}", value);
                    //16진수의 두자리 앞뒤를 변경해줘야 한다.
                    string tempHex = hex.Substring(2, 2) + hex.Substring(0, 2);
                    ret.Append((tempHex));
                }
                else
                {
                    //영문은 4자리 16진수로 변경후 두자리 앞뒤를 변경함.
                    int value = Convert.ToInt32(_char);
                    string hex = String.Format("{0:X4}", value);
                    string tempHex = hex.Substring(2, 2) + hex.Substring(0, 2);
                    ret.Append(tempHex);
                }
            }
            return ret.ToString();
        }

        public static void Send_LedON() { Send(LED_ON, true); }
        public static void Send_LedOFF() { Send(LED_OFF, true); }

        public static void MTBI()
        {
            iErrCnt = CInt.Is[CInt.ErrorCount] == 0 ? 1 : CInt.Is[CInt.ErrorCount];
            dMTBI = DATA_.viewSPC.nRunTime / iErrCnt;
        }
        public static void MTTR()
        {
            iErrCnt = CInt.Is[CInt.ErrorCount] == 0 ? 1 : CInt.Is[CInt.ErrorCount];
            dMTTR = DATA_.viewSPC.nErrorTime / iErrCnt;
        }

        public static void Send_Run() {
            MTBI();
            string MTBI_HOUR = DATA_.cMATH.IntToTime((long)dMTBI);
            string MTBI_MIN = DATA_.cMATH.IntToMin((long)dMTBI);
            //RST=1,BTH=2,LNE=1,YSZ=1,USI=001,TXT=$f01,LNE=2,YSZ=1
            bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USI=001,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c03" + DATA_.MCName + ",LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c03MTBI:" + MTBI_MIN.ToString() + "Min"; // dMTBI.ToString() + "Sec"; //MTBI_HOUR.ToString(); // 
            if (CMC.Is[CMC.UseTowerMTBI] == (int)eUSE.NotUse) {
                bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USI=001,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c03" + DATA_.MCName + ",LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c03";
            }
            if (!CBit.Is[CBit.RemoteControl]) Send(getStringToUnicode(bufferSendMessage));

            CDO.Is[CDO.TOWER_RED] = false;
            CDO.Is[CDO.TOWER_YELLOW] = false;
            CDO.Is[CDO.TOWER_GREEN] = true;
            CBASIC.ChangeState_Run((int)CMC.Is[CMC.MMI_RunColor]);
        } //'RST=1,BTH=2,LNE=1,YSZ=1,USI=001,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c03DC' + 호기 + ',LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c03MTBI:' + MTBI값 + 'Min'; -> + 'Min' 추가됨.

        public static void Send_IDLE() {
            //RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=1
            bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c02" + DATA_.MCName + ",LNE=1,YSZ=1,TXT=$f01$c02IDLE";
            if (!CBit.Is[CBit.RemoteControl]) Send(getStringToUnicode(bufferSendMessage));

            CDO.Is[CDO.TOWER_RED] = false;
            CDO.Is[CDO.TOWER_YELLOW] = true;
            CDO.Is[CDO.TOWER_GREEN] = false;
            CBASIC.ChangeState_Run((int)CMC.Is[CMC.MMI_IdleColor]);
            LogWR_.SaveTowerMessage("IDLE", "");
        } //'RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c02DC' + 호기+ ',LNE=1,YSZ=1,TXT=$f01$c02IDLE'

        public static void Send_Err(string sError) {
            MTBI();
            string MTBI_HOUR = DATA_.cMATH.IntToTime((long)dMTBI);
            string MTBI_MIN = DATA_.cMATH.IntToMin((long)dMTBI);
            //RST=1,BTH=2,LNE=1,YSZ=1,USI=002,TXT=$f01,LNE=2,YSZ=1
            bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USI=002,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c01" + DATA_.MCName + ",LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c01MTBI:" + MTBI_MIN.ToString() + "Min " + sError; // dMTBI.ToString() + "Sec " + sError; // MTBI_ + " " + sError; //MTBI_MIN + "Min " + sError;
            //"RST=1,BTH=2,LNE=1,YSZ=1,USI=002,TXT=$f01,LNE=2,YSZ=2,EFF=040004000400,TXT=$f01$c01" + sError + ",LNE=1,YSZ=1,TXT=$f01$c01MTBI:" + dMTBI.ToString("0.00");
            if (CMC.Is[CMC.UseTowerMTBI] == (int)eUSE.Use) {
                bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USI=002,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c01" + DATA_.MCName + ",LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c01" + sError;
            }
            if (!CBit.Is[CBit.RemoteControl]) Send(getStringToUnicode(bufferSendMessage));

            CDO.Is[CDO.TOWER_RED] = true;
            CDO.Is[CDO.TOWER_YELLOW] = false;
            CDO.Is[CDO.TOWER_GREEN] = false;
            LogWR_.SaveTowerMessage("ERROR_" + sError, "");
        } //'RST=1,BTH=2,LNE=1,YSZ=1,USI=002,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c01DC' + 호기 + ',LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c01MTBI:' + MTBI값 + 'Min ' + 에러명;

        public static void Send_MESSTOP(string msg) {
            //RST = 1,BTH = 2,LNE = 1,YSZ = 1,USI = 003,TXT =$f01,LNE = 2,YSZ = 1
            bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c02" + DATA_.MCName + ",LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c02" + msg;
            if (!CBit.Is[CBit.RemoteControl]) Send(getStringToUnicode(bufferSendMessage));

            CDO.Is[CDO.TOWER_RED] = true;
            CDO.Is[CDO.TOWER_YELLOW] = false;
            CDO.Is[CDO.TOWER_GREEN] = false;
            LogWR_.SaveTowerMessage("LOSS REPORT_" + msg, "");
        } //'RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=2,TXT=$f01$c02DC' + 호기 + ',LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c02' + 유실명;

        public static void Send_COMPLATE() {
            //RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=1
            bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=2,EFF=040004000400,TXT=$f01$c03" + "Auto Job Complete" + ",LNE=1,YSZ=1,USM=001,TXT=$f01";
            if (!CBit.Is[CBit.RemoteControl]) Send(getStringToUnicode(bufferSendMessage));
            LogWR_.SaveTowerMessage("COMPLATE", "");
        } //'RST=1,BTH=2,LNE=1,YSZ=1,USI=003,TXT=$f01,LNE=2,YSZ=2,EFF=040004000400,TXT=$f01$c03' + 작업완료 메시지 + ',LNE=1,YSZ=1,USM=001,TXT=$f01';

        public static void Send_WARNING(string msg) {
            //RST=1,BTH=2,LNE=1,YSZ=1,USM=003,TXT=$f01,LNE=2,YSZ=1
            bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USM=003,TXT=$f01,LNE=2,YSZ=2,EFF=040004000400,TXT=$f01$c01" + DATA_.MCName + ",LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c01" + msg;
            //"RST=1,BTH=2,LNE=1,YSZ=1,USM=003,TXT=$f01,LNE=2,YSZ=2,EFF=040004000400,TXT=$f01$c01" + msg + ",LNE=1,YSZ=1,USI=001,TXT=$f01";
            if (!CBit.Is[CBit.RemoteControl]) Send(getStringToUnicode(bufferSendMessage));

            CDO.Is[CDO.TOWER_RED] = true;
            CDO.Is[CDO.TOWER_YELLOW] = false;
            CDO.Is[CDO.TOWER_GREEN] = false;
            LogWR_.SaveTowerMessage("WARNING_" + msg, "");
        } //'RST=1,BTH=2,LNE=1,YSZ=1,USM=003,TXT=$f01,LNE=2,YSZ=2,EFF=040004000400,TXT=$f01$c01' + 경고 메시지+ ',LNE=1,YSZ=1,USI=001,TXT=$f01';

        public static void Send_SampleInspection(string msg) {
            //RST=1,BTH=2,LNE=1,YSZ=1,USM=001,TXT=$f01,LNE=2,YSZ=1
            bufferSendMessage = "RST=1,BTH=2,LNE=1,YSZ=1,USM=001,TXT=$f01,LNE=2,YSZ=2,EFF=040004000400,TXT=$f01$c01" + DATA_.MCName + ",LNE=1,YSZ=1,EFF=040004000400,TXT=$f01$c01" + msg;
            if (!CBit.Is[CBit.RemoteControl]) Send(getStringToUnicode(bufferSendMessage));
            LogWR_.SaveTowerMessage("SAMPLE INSPECTION", "");
        }

        public static void Send_RemoteControl() {
            //RST = 1,BTH = 2,LNE = 1,YSZ = 1,USI = 006,TXT =$f01,LNE = 2,YSZ = 1
            string sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,USI=006,TXT=$f01,LNE=2,YSZ=2,USI=006,TXT=$f01$c02Remote control,LNE=1,YSZ=1,USI=006,TXT=$f01";
            Send(getStringToUnicode(sSendData));
            LogWR_.SaveTowerMessage("REMOTE CONTROL ON", "");
        }
        public static void Send_RemoteControlOff() {
            CBit.Is[CBit.RemoteControl] = false;
            Send(getStringToUnicode(bufferSendMessage));
            LogWR_.SaveTowerMessage("REMOTE CONTROL OFF", "");
        }
    }
}