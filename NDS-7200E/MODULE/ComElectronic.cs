using LIB_.DEFINE;
using System;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace NDS_7200E.MODULE
{
    public class ComElectronic
    {
        #region Values
        public static SerialPort cSerial = null;
        public string reciveData { get; private set; }

        public static bool th_bit = false;
        public static bool threadCommandLock = false;
        public static bool threadReadLock = false;

        // Read Status
        public static double Temperature { get; private set; }          // 온도
        public static double Humidity { get; private set; }             // 습도  
        #endregion

        #region Command
        public static bool Open()
        {
            threadCommandLock = true;
            string strCom = "COM" + (Convert.ToInt16(CMC.Is[CMC.TempComPort])).ToString();
            try
            {
                if (cSerial != null)
                {
                    cSerial.Close();
                    cSerial = null;
                }
                InitData();
                cSerial = new SerialPort(strCom);
                cSerial.PortName = strCom;
                cSerial.BaudRate = 9600;
                cSerial.DataBits = 8;
                cSerial.StopBits = StopBits.One;
                cSerial.Parity = Parity.None;
                cSerial.DataReceived += new SerialDataReceivedEventHandler(Event_DataRecived);
                cSerial.Open();
            }
            catch (Exception ex)
            {
                string exceptionData = ex.Message;
            }
            threadCommandLock = false;
            return (cSerial == null) ? false : cSerial.IsOpen;
        }

        public static void Close()
        {
            threadCommandLock = true;
            if (cSerial != null)
            {
                if (cSerial.IsOpen)
                {
                    cSerial.Close();
                }
                cSerial = null;
            }
            threadCommandLock = false;
            InitData();
        }
        public static bool IsOpen()
        {
            return (cSerial == null) ? false : cSerial.IsOpen;
        }

        public static void Event_DataRecived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                //Thread.Sleep(50); // 문자 전체 받을때까지 대기
                //reciveData = ((SerialPort)sender).ReadExisting();
                //string dsfsdgf = ConvertAsciiToHex(reciveData);
            }
            catch (Exception ex)
            {
                string exceptionData = ex.Message;
            }
        }
        #endregion

        public static void InitData()
        {
            threadCommandLock = false;
        }

        public static string GetCheckSum(string data)
        {
            if (data.Length <= 0) return string.Empty;
            string result;
            int reg = 0xffff;
            for (int i = 0; i < data.Length; i++)
            {
                reg ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((reg & 0x01) == 0) reg >>= 1;
                    else reg = (reg >> 1) ^ 0xa001; //0x8005 //Ox1021;
                }
            }
            result = reg.ToString("X4");
            result = result.Substring(2, 2) + result.Substring(0, 2);
            return result;
        }

        public static string ConvertHexToAscii(string hex)
        {
            try
            {
                string ascii = "";
                for (int i = 0; i < hex.Length; i += 2)
                {
                    String hs = string.Empty;

                    hs = hex.Substring(i, 2);
                    uint decval = Convert.ToUInt32(hs, 16);
                    char character = Convert.ToChar(decval);
                    ascii += character;
                }
                return ascii;
            }
            catch (Exception ex)
            {
                string exceptionMsg = ex.Message;
                return string.Empty;
            }
        }

        public static byte[] ConvertHexStringToHexByte(string hex)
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
        public static bool SendHex(string hexString)
        {
            try
            {
                if ((hexString.Length % 2) != 0) return false;
                byte[] byteToSend = new byte[hexString.Length / 2];
                byteToSend = ConvertHexStringToHexByte(hexString);
                cSerial.Write(byteToSend, 0, byteToSend.Length);
                return true;
            }
            catch (Exception ex)
            {
                string exceptionMsg = ex.Message;
                return false;
            }
        }
        public static string ConvertAsciiToHex(string ascii)
        {
            try
            {
                string result = "";
                StringBuilder sb = new StringBuilder();
                foreach (char item in ascii)
                {
                    sb.AppendFormat("{0:X2}", (int)item);
                }
                result = sb.ToString().Trim();
                return result;
            }
            catch (Exception ex)
            {
                string exceptionMsg = ex.Message;
                return string.Empty;
            }
        }

        public static bool ReadAllStatus()
        {
            int oneDataSize = 4;
            int dataLength = 2;
            string addCount = "0002";//0001: 온도만 받아옴, 0002: 온도+습도 받아옴.
            string startAdd = "0000";
            string command = "0104" + startAdd + addCount;
            //string command = "0103" + "0000" + "001E";
            string CRC = GetCheckSum(ConvertHexToAscii(command));
            string recive;

            if (IsOpen() == false)
            {
                return false;
            }

            try
            {
                threadReadLock = true;

                if (SendHex(command + CRC) == false)
                {
                    threadReadLock = false;
                    return false;
                }

                //UTIL_.DELAY(100);
                recive = cSerial.ReadExisting();
                recive = ConvertAsciiToHex(recive);

                if (recive.Length == 18)
                {
                    // send format
                    // 명령어4자리 + 시작주소4자리 + 읽을테이터 갯수4자리(30이최대) + CRC4자리

                    // return format 
                    // 명령어4자리 + 바이트갯수2자리 + 4자리씩해당 번지 데이터 + CRC4자리

                    // Sample
                    // 보내는 명령-> 0103 0000 001E C5CD
                    // 받는 명령  -> 0103 3C /0000/0000/ 7A3F

                    int startIndex = 4 + dataLength; // command4 + dataLength2 - 1(Index Start From 0)
                    string onDataString = string.Empty;      //온도
                    string onDataString_ = string.Empty;     //습도
                    int onDataInt = 0;
                    int onDataInt_ = 0;

                    //온도 Data획득
                    onDataString = recive.Substring(startIndex, oneDataSize);
                    onDataInt = Convert.ToInt32(onDataString, 16);
                    Temperature = onDataInt / 100.0;  // 온도값


                    //습도 Data획득
                    onDataString_ = recive.Substring(startIndex + 4, oneDataSize);
                    onDataInt_ = Convert.ToInt32(onDataString_, 16);
                    Humidity = onDataInt_ / 100.0; // 습도값

                    CBit.Is[CBit.TempRs232] = !CBit.Is[CBit.TempRs232];
                }
                threadReadLock = false;
            }
            catch (Exception ex)
            {
                string exceptionMsg = ex.Message;
                threadReadLock = false;
                return false;
            }
            threadReadLock = false;
            return true;
        }
    }
}