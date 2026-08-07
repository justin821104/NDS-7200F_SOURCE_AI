using LIB_.DEFINE;
using Object;
using System;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace NDS_7200E.VISION
{
    public class LightingController : DATA_
    {
        static SerialPort port = new SerialPort();
        static readonly int LightCh = 16; //조명 콘트롤러 전체 채널
        static int[] Buffer = new int[LightCh + 1];

        public static void SetLight(eCamLight Ch, int Value, bool Power, int ipVal)
        {
            if (eCamLight.PreAlign1 == Ch || eCamLight.PreAlign2 == Ch) {
                if (CMC.Is[CMC.UsePreAlignLight16] == (int)eUSE.Use) {
                    Ch = eCamLight.PreAlign;
                }
            }
            int ich = (int)Ch; //CH 16
            string s;
            if (Ch == eCamLight.Spindle1_C || Ch == eCamLight.Spindle2_C)
            {
                if (InfoSpindleCamCenterLight == (int)eUSE.NotUse) return;
            }
            s = "COM" + Convert.ToInt16(CMC.Is[CMC.ComCamLamp]).ToString();
            string sCh = string.Format("{0:00}", ich /*+ 1*/); //다솔 조명은 ch번호 1번이 0번임.
            bool bDELAY = true;
            if (Buffer[ich] == Value) bDELAY = false; //return; // 현재 조명값하고 같으면 통신동작 패스  -> 0820.22 HK.PARK 프로그램 끄고 다시 실행 시 버퍼 0이라 문제 있음 
            Buffer[ich] = Value;
            string sVal = string.Format("{0:000}", Value);
            if (bBD) return;
            SerialPort sp = new SerialPort(s);
            if (sp.IsOpen) sp.Close();
            try
            {
                sp.PortName = s;
                sp.BaudRate = 9600;
                sp.DataBits = 8;
                sp.StopBits = StopBits.One;
                sp.Parity = Parity.None;
                sp.Open();
            }
            catch (Exception ex)
            {
                LogWR_.DebugPrint("LightingController -> " + ex.Message);
                return;
            }

            string sSend;
            if (Power) sSend = "]" + sCh + ipVal.ToString();
            else sSend = "[" + sCh + sVal;
            sp.Write(sSend);
            try
            {
                sp.Close();
                //sp.Dispose();
            }
            catch (Exception ex)
            {
                LogWR_.DebugPrint("LightingController -> " + ex.Message);
                return;
            }

            if (bDELAY) UTIL_.DELAY(100);
            if (eMachineStatus.AUTO != eMCStatus)
            {
                LogWR_.SaveLogManual("CHANNEL " + sCh + " : " + sSend, "LIGHT CONTROLLER");
            }
        } // 조명 콘트롤러 조명 값 통신

        public static bool SetLightValue(eCamLight ch, int value)
        { // Teknix 조명 컨트롤러 조명 값 설정
            if (bBD) return true;
            try
            {
                //if (!IsOpen) return false;
                if (!port.IsOpen)
                {
                    port.PortName = "COM" + Convert.ToInt16(CMC.Is[CMC.ComCamLampT]).ToString();//"COM3"; // 저장 파라미터로 변경 필요 
                    port.BaudRate = 9600;
                    port.Parity = (Parity)0;
                    port.DataBits = 8;
                    port.StopBits = (StopBits)1;
                    port.Open();
                }

                string channel = string.Empty;
                switch (ch)
                {
                    // eCamLight 변경 필요
                    case eCamLight.MappingL_C:
                        channel = "34";
                        break;

                    case eCamLight.Mapping_C:
                        channel = "34";
                        break;
                    case eCamLight.MappingKerf1:
                        channel = "34";
                        break;
                }

                //string channel = string.Empty;
                //int nCh = (int)ch;
                //if (nCh == 1) channel = "31";
                //else if (nCh == 2) channel = "32";
                //else if (nCh == 3) channel = "33";
                //else if (nCh == 4) channel = "34";

                string strData = GetComString(channel, value.ToString());
                if (strData == null) return false;

                SendHex(strData);
                if (port.IsOpen) port.Close();
            }
            catch (Exception ex)
            {
                LogWR_.SaveLogException("테크닉스 조명 값 변경 오류", ex);
                return false;
            }
            return true;
        }

        public static bool SetLightOnOff(eCamLight ch, string strOnOff)
        { // Teknix 조명 컨트롤러 조명 값 설정
            try
            {
                if (!port.IsOpen)
                {
                    port.PortName = "COM" + Convert.ToInt16(CMC.Is[CMC.ComCamLampT]).ToString();//"COM3"; // 저장 파라미터로 변경 필요
                    port.BaudRate = 9600;
                    port.Parity = (Parity)0;
                    port.DataBits = 8;
                    port.StopBits = (StopBits)1;
                    port.Open();
                }

                string channel = string.Empty;
                switch (ch)
                {
                    // eCamLight 변경 필요
                    case eCamLight.Mapping_C:
                        channel = "34";
                        break;
                    case eCamLight.MappingKerf1:
                        channel = "34";
                        break;
                }

                string strData = GetComString(channel, strOnOff);
                if (strData == null) return false;

                SendHex(strData);
                if (port.IsOpen) port.Close();
            }
            catch (Exception ex)
            {
                LogWR_.SaveLogException("테크닉스 조명 값 변경 오류", ex);
                return false;
            }
            return true;
        }

        private static string GetComString(string ch, string value)
        {
            int length = value.Length;
            string strComWriteString;
            string stx = "02";
            string etx = "03";

            strComWriteString = stx;
            strComWriteString += ch.ToString();

            if (value == "ON") strComWriteString += ch.ToString();
            else if (value == "OFF") { }
            else
            {
                if (length <= 1) strComWriteString += "3030";
                if (length == 2) strComWriteString += "30";
            }
            strComWriteString += StringToHex(value);
            strComWriteString += etx;
            return strComWriteString;
        }

        private static string StringToHex(string data)
        {
            string resultHex = string.Empty;
            byte[] arr_byteStr = Encoding.Default.GetBytes(data);//Encoding.GetBytes(data);

            foreach (byte byteStr in arr_byteStr)
                resultHex += string.Format("{0:X2}", byteStr);

            return resultHex;
        }

        private static bool SendHex(string hexString)
        {
            try
            {
                if ((hexString.Length % 2) != 0) return false;
                byte[] byteToSend = new byte[hexString.Length / 2];
                byteToSend = ConvertHexStringToHexByte(hexString);
                port.Write(byteToSend, 0, byteToSend.Length);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static byte[] ConvertHexStringToHexByte(string hex)
        {
            try
            {
                byte[] result = Enumerable.Range(0, hex.Length)
                                          .Where(x => x % 2 == 0)
                                          .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                                          .ToArray();
                return result;
            }
            catch (Exception ex)
            {
                string exceptionMsg = ex.Message;
                return null;
            }
        }
    }
}