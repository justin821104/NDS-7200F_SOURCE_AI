using LIB_.DEFINE;
using System;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace NDS_7200E.MODULE
{
    public class ComEOCR
    {
        public static SerialPort serialPort = null;
        public static double PhaseCurrentR { get; private set; }       // 상 전류 R
        public static double PhaseCurrentS { get; private set; }       // 상 전류 S
        public static double PhaseCurrentT { get; private set; }       // 상 전류 T

        public static bool Open()
        {
            string strCom = "COM" + (Convert.ToInt16(CMC.Is[CMC.PowerMeterComPort])).ToString();
            try
            {
                if (serialPort != null)
                {
                    serialPort.Close();
                    serialPort = null;
                }

                serialPort = new SerialPort(strCom);
                serialPort.PortName = strCom;
                serialPort.BaudRate = 19200;
                serialPort.DataBits = 8;
                serialPort.StopBits = StopBits.One;
                serialPort.Parity = Parity.Even;
                serialPort.Open();
            }
            catch (Exception e)
            {
                string exceptionMsg = e.Message;
            }
            return IsOpen();
        }

        public static bool IsOpen()
        {
            return (serialPort != null) ? serialPort.IsOpen : false;
        }

        public static void Close()
        {
            if (serialPort != null)
            {
                if (serialPort.IsOpen)
                {
                    try
                    {
                        serialPort.Close();
                    }
                    catch (Exception e)
                    {
                        string exceptionMsg = e.Message;
                    }
                }
                serialPort = null;
            }
        }

        public static string GetCheckSum(string data)
        {
            if (data.Length <= 0)
            {
                return string.Empty;
            }
            string result;
            int reg = 0xffff;
            for (int i = 0; i < data.Length; i++)
            {
                reg ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((reg & 0x01) == 0) reg = reg >> 1;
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
                serialPort.Write(byteToSend, 0, byteToSend.Length);
                return true;
            }
            catch (Exception ex)
            {
                string exceptionMsg = ex.Message;
                return false;
            }
        }

        public static bool ReadAllStatus()
        {
            int readAddressCount = 6;
            int oneDataSize = 4;
            int dataLength = 2;
            string addCount = readAddressCount.ToString("X4");
            string startAdd = "01F5"; // 40502 minus offset 40001
            string command = "0103" + startAdd + addCount;
            //string command = "0103" + "01F5" + addCount;
            string CRC = GetCheckSum(ConvertHexToAscii(command));
            string recive = "";

            if (IsOpen() == false) return false;
            try
            {
                if (SendHex(command + CRC) == false)
                {
                    return false;
                }

                //UTIL_.DELAY(100);
                //recive = serialPort.ReadExisting();
                //recive = ConvertAsciiToHex(recive);
                int reciveSize = serialPort.BytesToRead;
                if (reciveSize != 0)
                {
                    byte[] buff = new byte[reciveSize];
                    serialPort.Read(buff, 0, reciveSize);
                    for (int i = 0; i < reciveSize; i++)
                    {
                        recive += buff[i].ToString("X2");
                    }
                }

                if (recive.Length >=
                    (readAddressCount * oneDataSize)    // 받을 데이터 갯수
                    + dataLength                        // 데이터 갯수 피드백
                    + startAdd.Length                   // 커맨드 피드백
                    + 4                                 // CRC
                    )
                {
                    // send format
                    // 명령어4자리 + 시작주소4자리 + 읽을테이터 갯수4자리(30이최대) + CRC4자리

                    // return format 
                    // 명령어4자리 + 바이트갯수2자리 + 4자리씩해당 번지 데이터 + CRC4자리

                    // Sample
                    // 보내는 명령-> 0103 0000 001E C5CD
                    // 받는 명령  -> 0103 3C /0000/0000/ 7A3F

                    int startIndex = 4 + dataLength; // command4 + dataLength2 - 1(Index Start From 0)
                    string onDataString = string.Empty;
                    int onDataInt = 0;

                    // Address 40502 상 전류(T)                                                  
                    onDataString = recive.Substring(startIndex + (0 * oneDataSize), oneDataSize);
                    onDataInt = Convert.ToInt32(onDataString, 16);
                    PhaseCurrentT = onDataInt / 100.0;

                    // Address 40504 상 전류(R)
                    onDataString = recive.Substring(startIndex + (2 * oneDataSize), oneDataSize);
                    onDataInt = Convert.ToInt32(onDataString, 16);
                    PhaseCurrentR = onDataInt / 100.0;

                    // Address 40506 상 전류(S)
                    onDataString = recive.Substring(startIndex + (4 * oneDataSize), oneDataSize);
                    onDataInt = Convert.ToInt32(onDataString, 16);
                    PhaseCurrentS = onDataInt / 100.0;

                    CBit.Is[CBit.PowerRs232] = !CBit.Is[CBit.PowerRs232];
                }
            }
            catch (Exception ex)
            {
                string exceptionMsg = ex.Message;
                return false;
            }
            return true;
        }
    }
}