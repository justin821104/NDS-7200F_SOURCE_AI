using EasyModbus;
using LIB_.DEFINE;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using DWORD = System.UInt32;
using WORD = System.UInt16;

namespace NDS_7200E.MODULE
{
    [StructLayout(LayoutKind.Explicit)]
    public struct UNION_LOCATION_POWER
    {
        [FieldOffset(0)]
        public DWORD nDATA;
        [FieldOffset(0)]
        public WORD wDATA1;
        [FieldOffset(2)]
        public WORD wDATA2;
    }

    public enum RetrunType
    {
        U16,
        U32,
        Float,
        Double
    }

    class PowerMeter
    {
        static ModbusClient mct = new ModbusClient();

        public static string Ip;
        public static int Port;
        public static int TempPort = 8, Baudrate = 9600;

        static object objValue = new object();

        public static double Volt = 0;
        public static double Current = 0;
        public static double Power = 0;
        public static double Wh = 0;

        public PowerMeter()
        {
        }

        public static bool Connect(string ip, int port)
        {
            try
            {
                mct.IPAddress = ip;
                mct.Port = port;

                mct.Connect();
                if (!mct.Connected)
                {
                    return false;
                }

                return true;
            }
            catch (Exception) { return false; }
        }

        public static void Disconnect(string ip, int port)
        {
            try
            {
                mct.IPAddress = ip;
                mct.Port = port;

                mct.Disconnect();
            }
            catch (Exception) { }
        }

        public void Write(int address, int[] value)
        {
            try
            {
                mct.WriteMultipleRegisters(address, value);
            }
            catch (Exception)
            {

            }
        }



        public static object Read(int address, int numInputs, RetrunType type)
        {
            object inputs = new object();
            UNION_LOCATION_POWER mtDATA;
            mtDATA.wDATA1 = 0;
            mtDATA.wDATA2 = 0;
            mtDATA.nDATA = 0;

            try
            {
                if (type == RetrunType.U16 || type == RetrunType.U32)
                {
                    inputs = mct.ReadHoldingRegisters(address, numInputs);
                    var InputList = inputs as IEnumerable;
                    ushort[] data = new ushort[2];
                    int count = 0;
                    foreach (var item in InputList)
                    {
                        data[count] = Convert.ToUInt16(item);
                        count++;
                    }
                    mtDATA.wDATA1 = data[0];
                    mtDATA.wDATA2 = data[1];
                    inputs = mtDATA.nDATA;

                    //int[] Data = mct.ReadHoldingRegisters(address, numInputs);
                    //inputs = Data[0];

                    CBit.Is[CBit.PowerRs232] = !CBit.Is[CBit.PowerRs232];
                }
                else if (type == RetrunType.Float)
                {
                    inputs = Math.Round(ModbusClient.ConvertRegistersToFloat(mct.ReadHoldingRegisters(address, numInputs)), 2);
                }
            }
            catch (Exception)
            {
                //Sub.DebugPrint("PowerMetter Not Connecting" + '\n' + ex.ToString());
                inputs = 0;
                //C.ReInit();
            }
            return inputs;
        }

        public static ushort[] ConvertFloatArrayToUshortArray(float[] values)
        {
            List<byte> byteList = new List<byte>();
            foreach (float item in values)
            {
                byte[] byteArray = BitConverter.GetBytes(item);
                Array.Reverse(byteArray, 0, byteArray.Length);
                byteList.AddRange(byteArray);
            }
            return NetworkBytesToHostUInt16(byteList.ToArray());
        }

        public static ushort[] NetworkBytesToHostUInt16(byte[] networkBytes)
        {
            if (networkBytes == null)
                throw new ArgumentNullException("networkBytes");

            //if (networkBytes.Length % 2 != 0) 
            //    throw new FormatException(Resources.NetworkBytesNotEven);

            ushort[] result = new ushort[networkBytes.Length / 2];

            for (int i = 0; i < result.Length; i++)
                result[i] = (ushort)IPAddress.NetworkToHostOrder(BitConverter.ToInt16(networkBytes, i * 2));

            return result;
        }

        static bool ReadPowerMeterSetting()
        {
            string section;
            string path = @"D:\WORK\OUTPUT\NEONTECH\NDS-7200E\SYSTEM\gems7100.ini"; //"D:\gems7100.ini"; 
            fpIni files = new fpIni(path);

            try
            {
                if (!System.IO.File.Exists(path)) return false;
                section = "Setting";

                Ip = files.ReadString(section, "Ip", "127.0.0.1");
                Port = files.ReadInteger(section, "Port", 502);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void Init()
        {
            ReadPowerMeterSetting();
            try
            {
                // 전력계 통신 연결
                Connect(Ip, Port);
            }
            catch (Exception) { }
        }

        public void ReInit()
        {
            Disconnect(Ip, Port);

            UTIL_.DELAY(500);

            Connect(Ip, Port);
        }

        public static void GetPMData()
        {
            try
            {
                /*DV[i]*/
                objValue = Read(12, 2, RetrunType.Float);  // V
                Volt = double.Parse(objValue.ToString());

                /*DI[i]*/
                objValue = Read(66, 2, RetrunType.Float);  // I 
                Current = double.Parse(objValue.ToString());

                /*DP[i]*/
                objValue = Read(106, 2, RetrunType.Float); // P
                Power = double.Parse(objValue.ToString());

                /*DWh[i]*/
                objValue = Read(300, 2, RetrunType.U32); // Wh
                Wh = double.Parse(objValue.ToString());
            }
            catch (Exception) { }
        }

        public static void Close()
        {
            if (mct.Connected)
                Disconnect(Ip, Port);
        }
    }

    public class fpIni
    {
        #region 임시 ini

        private string _Filename;

        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(    // ini Read 함수
                    string section,
                    string key,
                    string def,
                    StringBuilder retVal,
                    int size,
                    string filePath);

        [DllImport("kernel32.dll")]
        private static extern long WritePrivateProfileString(  // ini Write 함수
                    string section,
                    string key,
                    string val,
                    string filePath);

        public fpIni()
        {

        }
        public fpIni(string fname)
        {
            _Filename = fname;
        }
        public void WriteString(string section, string key, string value)
        {
            long FTemp = 0;
            FTemp = WritePrivateProfileString(section, key, value, _Filename);
        }
        public String ReadString(string section, string key, string defvalue)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue, temp, 255, _Filename);
            return temp.ToString();
        }
        public void WriteInteger(string section, string key, int value)
        {
            WritePrivateProfileString(section, key, value.ToString(), _Filename);
        }
        public int ReadInteger(string section, string key, int defvalue)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue.ToString(), temp, 255, _Filename);
            try
            {
                return int.Parse(temp.ToString());
            }
            catch
            {
                return defvalue;
            }
        }
        public void WriteBoolean(string section, string key, bool Value)
        {
            WritePrivateProfileString(section, key, Value.ToString(), _Filename);
        }
        public Boolean ReadBoolean(string section, string key, bool defvalue)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue.ToString(), temp, 255, _Filename);
            try
            {
                return bool.Parse(temp.ToString());
            }
            catch
            {
                return defvalue;
            }
        }
        public void WriteDouble(string section, string key, double Value)
        {
            long FTemp = 0;
            FTemp = WritePrivateProfileString(section, key, Value.ToString(), _Filename);
        }
        public double ReadDouble(string section, string key, double defvalue)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue.ToString(), temp, 255, _Filename);
            try
            {
                return double.Parse(temp.ToString());
            }
            catch
            {
                return defvalue;
            }
        }
        public string FileName
        {
            get { return _Filename; }
            set { _Filename = value; }
        }
        #endregion 임시 ini
    }
}
