using System;
using System.Runtime.InteropServices;
using System.Text;

namespace WindowsFormsApp1
{
    public class classIniControl
    {
        private string _Filename;

        #region Win API (DLL)
        // ---- ini 파일 의 읽고 쓰기를 위한 API 함수 선언 ----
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
        #endregion

        public classIniControl(string fname)
        {
            _Filename = fname;
        }


        #region 쓰기 읽기 함수들..(Read??? , Write???)

        /// string 쓰기
        public void WriteString(string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value, _Filename);
        }
        /// string 읽어 오기
        public String ReadString(string section, string key, string defvalue)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue, temp, 255, _Filename);
            return temp.ToString();
        }

        /// integer 쓰기
        public void WriteInteger(string section, string key, int value)
        {
            WritePrivateProfileString(section, key, value.ToString(), _Filename);
        }

        /// integer 읽어 오기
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

        /// bool 쓰기
        public void WriteBoolean(string section, string key, bool Value)
        {
            WritePrivateProfileString(section, key, Value.ToString(), _Filename);
        }

        /// Boolean 읽어 오기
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

        /// Float 쓰기
        public void WriteDouble(string section, string key, double Value)
        {
            WritePrivateProfileString(section, key, Value.ToString(), _Filename);
        }

        /// Float 읽어 오기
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

        #endregion //쓰기 읽기 함수들 끝


        #region  Property

        public string FileName
        {
            get { return _Filename; }
            set { _Filename = value; }
        }
        #endregion
    }
}
