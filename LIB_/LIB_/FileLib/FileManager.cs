using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public class FILE_ : DATA_
{
    public delegate void DeleAddException(string strErr);
    public event DeleAddException DeleException = null;

    [DllImport("kernel32")]
    private static extern long WritePrivateProfileString(String section, String key, String val, String filePath);
    [DllImport("kernel32")]
    private static extern int GetPrivateProfileString(String section, String key, String def, StringBuilder retVal, int size, String filePath);

    #region "INTEGER WR/RD"
    /// <summary>
    /// INTEGER VALUE INI 파일로 쓰기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    public static void WRInt(String FileName, String Section, String key, int Value) { WritePrivateProfileString(Section, key, Value.ToString("0"), FileName); }
    /// <summary>
    /// INTEGER VALUE INI 파일에서 읽기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    /// <returns></returns>
    public static int RDInt(String FileName, String Section, String key, int Value)
    {
        StringBuilder sb = new StringBuilder(255);
        GetPrivateProfileString(Section, key, "", sb, sb.Capacity, FileName);
        if (sb.Length <= 0) return Value;
        string sVAL = sb.ToString();
        double dVAL = double.Parse(sVAL);
        int nVAL = (int)dVAL;
        return nVAL;//int.Parse(sb.ToString());
    }
    #endregion "INTEGER WR/RD"

    #region "DOUBLE WR/RD"
    /// <summary>
    /// DOUBLE VALUE INI 파일로 쓰기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    public static void WRDouble(String FileName, String Section, String key, double Value) { WritePrivateProfileString(Section, key, Value.ToString("0.000000"), FileName); }
    /// <summary>
    /// DOUBLE VALUE INI 파일에서 읽기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    /// <returns></returns>
    public static double RDDouble(String FileName, String Section, String key, double Value)
    {
        StringBuilder sb = new StringBuilder(255);
        GetPrivateProfileString(Section, key, "", sb, 255, FileName);
        if (sb.Length <= 0) return Value;
        //if (double.TryParse(sb.ToString(), out double dValue)) dValue = double.Parse(sb.ToString());
        return double.Parse(sb.ToString()); //dValue;
    }
    #endregion "DOUBLE WR/RD"

    #region "STRING WR/RD"
    /// <summary>
    /// STRING VALUE INI 파일로 쓰기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    public static void WRString(String FileName, String Section, String key, String Value) { WritePrivateProfileString(Section, key, Value, FileName); }
    /// <summary>
    /// STRING VALUE INI 파일에서 읽기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    /// <returns></returns>
    public static String RDString(String FileName, String Section, String key, String Value)
    {
        StringBuilder sb = new StringBuilder(255);
        GetPrivateProfileString(Section, key, "", sb, 255, FileName);
        if (sb.Length <= 0) return Value;
        //string sValue = sb.ToString();
        return sb.ToString();  //sValue;
    }
    #endregion "STRING WR/RD"

    #region "BOOL WR/RD"
    /// <summary>
    /// BOOL VALUE INI 파일에 쓰기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    public static void WRBool(String FileName, String Section, String key, bool Value)
    {
        int i = Value ? 1 : 0;
        WritePrivateProfileString(Section, key, i.ToString(), FileName);
    }
    /// <summary>
    /// BOOL VALUE INI 파일에서 읽기
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Section"></param>
    /// <param name="key"></param>
    /// <param name="Value"></param>
    /// <returns></returns>
    public static bool RDBool(String FileName, String Section, String key, bool Value)
    {
        StringBuilder sb = new StringBuilder(255);
        /*int i = */
        GetPrivateProfileString(Section, key, "", sb, 255, FileName);
        //if (sb.Length <= 0) return Value;
        try
        {
            if (int.TryParse(sb.ToString(), out int iValue)) iValue = int.Parse(sb.ToString());
            return /*int.Parse(sb.ToString())*/iValue == 1 ? true : false; //Value == 1 ? true : false;
        }
        catch
        {
            return Value;
        }
    }
    #endregion "BOOL WR/RD"

    #region "WRITE FILE"
    public static void WR_File(string path, string s, bool appeded) {
        int fm = (int)FileMode.Create;          // 파일 만듬. 같은 이름 파일이 있으면 이전 파일 지우고 만듬.
        if (appeded) fm = (int)FileMode.Append; // 추가모드로 OPEN. 파일 없으면 만듬.
        try {
            FileStream fs = new FileStream(path, (FileMode)fm);
            StreamWriter sw = new StreamWriter(fs, Encoding.Unicode);
            sw.Write(s);
            sw.Flush();
            sw.Close();
        }
        catch (Exception e) { LogWR_.SaveLogException("WR FILE FAIL [" + path + "]", e); }
    }
    public static void WRL_File(string path, string s, bool appeded)
    {
        int fm = (int)FileMode.Create;          // 파일 만듬. 같은 이름 파일이 있으면 이전 파일 지우고 만듬.
        if (appeded) fm = (int)FileMode.Append; // 추가모드로 OPEN. 파일 없으면 만듬.
        try
        {
            FileStream fs = new FileStream(path, (FileMode)fm);
            StreamWriter sw = new StreamWriter(fs, Encoding.Unicode);
            sw.WriteLine(s);
            sw.Flush();
            sw.Close();
        }
        catch (Exception e) { LogWR_.SaveLogException("WR FILE FAIL [" + path + "]", e); }
    }

    public static void WR_ASCLL_FILE(string path, string msg)
    {
        try
        {
            StreamWriter sw = new StreamWriter(path, false, Encoding.ASCII);
            sw.Write(msg);
            sw.Close();
            sw.Dispose();
        }
        catch (Exception ex) { LogWR_.SaveLogException("WR FILE FAIL [" + path + "]", ex); }
    }


    public static void WriteFile(string path, string s, bool appended) {
        FileMode mode = appended ? FileMode.Append : FileMode.Create;
        try {
            using (FileStream fs = new FileStream(
                path,
                mode,
                FileAccess.Write,
                FileShare.Read)) // 읽기 허용 , FileShare.ReadWrite -> 읽기와 쓰기 모두 공유 허용
            using (StreamWriter sw = new StreamWriter(fs, /*Encoding.UTF8*/Encoding.Unicode)) {
                sw.Write(s);
            }
        }
        catch (Exception e) {
            LogWR_.SaveLogException("WriteFile FAIL [" + path + "]", e);
        }
    }
    public static string ReadFile(string path) {
        try {
            using (FileStream fs = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite)) // 쓰는 중에도 읽기 허용
            using (StreamReader sr = new StreamReader(fs, Encoding.UTF8)) {
                return sr.ReadToEnd();
            }
        }
        catch (Exception e) {
            LogWR_.SaveLogException("ReadFile FAIL [" + path + "]", e);
            return "";
        }
    }
    #endregion "WRITE FILE"

    #region "OPTION FILE"
    /// <summary>
    /// 문자열에서 특정문자 갯수 확인
    /// </summary>
    /// <param name="strTotal"></param>
    /// <param name="strFind"></param>
    /// <returns></returns>
    public int GetStringcount(string strTotal, string strFind)
    {
        Regex cntStr = new Regex(strFind);
        return int.Parse(cntStr.Matches(strTotal, 0).Count.ToString());
    }

    /// <summary>
    /// clipboard to image
    /// </summary>
    /// <param name="TargetFileName"></param>
    /// <returns></returns>
    public bool SaveClipboardImg(string TargetFileName)
    {
        try
        {
            IDataObject ob = null;
            PictureBox pic = new PictureBox();

            ob = Clipboard.GetDataObject();
            pic.Image = (Image)ob.GetData(DataFormats.Bitmap);
            Image Im = pic.Image;

            if (Im == null) return false;

            FileStream fs = new FileStream(TargetFileName, FileMode.Create, FileAccess.ReadWrite);
            Im.Save(fs, System.Drawing.Imaging.ImageFormat.Jpeg);
            fs.Dispose();
            return true;
        }
        catch (Exception ex)
        {
            DeleException?.Invoke(ex.ToString());
            //if (DeleException != null)
            //    DeleException(ex.ToString());
            return false;
        }
    }

    /// <summary>
    /// 문자열 안에서 숫자만 뽑기
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public string ParseInt(string str)
    {
        string strRet;
        strRet = Regex.Replace(str, @"\D", ""); // 닷넷 정규식에서 \d는 숫자. \D는 숫자가 아닌 문자를 의미
        return strRet;
    }

    /// <summary>
    /// 문자열 안에서 숫자를 제외한 문자만 뽑기
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public string ParseStr(string str)
    {
        string strRet;
        strRet = Regex.Replace(str, @"\d", ""); // 닷넷 정규식에서 \d는 숫자. \D는 숫자가 아닌 문자를 의미
        return strRet;
    }

    /// <summary>
    /// 파일경로 에서 파일명 얻기
    /// </summary>
    /// <param name="strFile"></param>
    /// <returns></returns>
    public string GetFileName(string strFile)
    {
        string[] nameArr = strFile.Split('\\');
        //마지막으로 스플릿된 문자열이 파일이름
        string fileName = nameArr[nameArr.Length - 1];
        return fileName;
    }

    /// <summary>
    /// 파일경로 에서 확장자 얻기
    /// </summary>
    /// <param name="strFile"></param>
    /// <returns></returns>
    public string GetFileExtension(string strFile)
    {
        string[] extArr = strFile.Split('.');
        string fileExt = extArr[extArr.Length - 1];
        return fileExt;
    }

    /// <summary>
    /// 두 날짜의 차이 구하기 (날짜 포맷 : 2015-04-30)
    /// </summary>
    /// <param name="strSDate"></param>
    /// <param name="strEDate"></param>
    /// <returns></returns>
    public int GetBetweenDaybyDay(string strSDate, string strEDate)
    {
        DateTime T1 = DateTime.Parse(strSDate);
        DateTime T2 = DateTime.Parse(strEDate);
        TimeSpan TS = T2 - T1;
        int nCnt = Convert.ToInt32(TS.TotalDays.ToString());
        return nCnt;
    }

    /// <summary>
    /// 파일내용 안에 같은 문자열의 존재 확인
    /// </summary>
    /// <param name="strFilePath"></param>
    /// <param name="strCompareString"></param>
    /// <returns></returns>
    public bool IsExistsStringInFile(string strFilePath, string strCompareString)
    {
        StreamReader streamReader = new StreamReader(strFilePath);
        string text = streamReader.ReadToEnd();
        streamReader.Close();

        return text.Contains(strCompareString);
    }

    /// <summary>
    /// 현재 exe실행 경로얻기
    /// </summary>
    /// <returns></returns>
    public string GetExecutablePath()
    {
        return Path.GetDirectoryName(Application.ExecutablePath);
    }

    /// <summary>
    /// File size 확인
    /// </summary>
    /// <param name="strPath"></param>
    /// <param name="size"></param>
    /// <returns></returns>
    public bool GetFileSize(string strPath, ref int size)
    {
        long filesize = 0;
        try
        {
            if (File.Exists(strPath))
            {
                FileInfo fi = new FileInfo(strPath);
                filesize = fi.Length;
            }
            //size += 244;
            size = (int)filesize;
            return true;
        }
        catch
        {
            size = 0;
            return false;
        }
    }

    /// <summary>
    /// 로그 파일 삭제 - ??월 미만에 만들어진 파일 삭제
    /// </summary>
    /// <param name="keepMonth">유지 월(그 이상은 삭제)</param>
    public void DeleteLogByMonth(string folderPath, int keepMonth)
    {
        DirectoryInfo di = new DirectoryInfo(folderPath);
        foreach (FileInfo fi in di.GetFiles())
        {
            if (fi.Extension != ".log") continue;

            // 한달 이전 로그를 삭제.
            //if (fi.CreationTime <= DateTime.Now.AddMonths(-1))
            if (fi.CreationTime <= DateTime.Now.AddDays(-keepMonth)) fi.Delete();
        }
    }

    /// <summary>
    /// 폴더 백업
    /// </summary>
    /// <param name="BackUpFile"></param>
    /// <returns></returns>
    public static bool FolderCopy(string pathBackUpFile, string FileName)
    {
        FileInfo fi = new FileInfo(pathBackUpFile);
        long lSize = 0;
        long lTotalSize = fi.Length;
        byte[] bBuf = new byte[1024];

        //동일한 파일 있으면 삭제 후 다시 
        if (File.Exists(PATH_.BACKUP_FOLDER + FileName)) File.Delete(PATH_.BACKUP_FOLDER + FileName);
        //원본 파일 열기
        FileStream fsIn = new FileStream(pathBackUpFile, FileMode.Open, FileAccess.Read, FileShare.Read);
        //대상 파일 만들기
        FileStream fsOut = new FileStream(PATH_.BACKUP_FOLDER, FileMode.Create, FileAccess.Write);

        while (lSize < lTotalSize)
        {
            try
            {
                int iLen = fsIn.Read(bBuf, 0, bBuf.Length);
                lSize += iLen;
                fsOut.Write(bBuf, 0, iLen);
            }
            catch (Exception ex)
            {
                //파일 연결 해제
                fsOut.Flush();
                fsOut.Close();
                fsIn.Close();
                //에러시 삭제
                //if (File.Exists(PATH_.BACKUP_FOLDER)) File.Delete(PATH_.BACKUP_FOLDER);

                LogWR_.SaveLogException("백업 실패", ex);
                return false;
            }
        }
        //파일 연결 해제
        fsOut.Flush();
        fsOut.Close();
        fsIn.Close();
        return true;
    }
    /// <summary>
    /// 파일 백업
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="TargetPath"></param>
    /// <returns></returns>
    public static bool FileCopy(string FileName, string TargetPath)
    {

        return true;
    }

    /// <summary>
    /// 폴더를 복사합니다
    /// </summary>
    /// <param name="sourceDirName"></param>
    /// <param name="destDirName"></param>
    /// <param name="copySubDirs"></param>
    public static void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs, bool overWrite = true)
    {
        // Get the subdirectories for the specified directory.
        DirectoryInfo dir = new DirectoryInfo(sourceDirName);

        //if (!dir.Exists)
        //{
        //    throw new DirectoryNotFoundException(
        //        "Source directory does not exist or could not be found: "
        //        + sourceDirName);
        //}

        DirectoryInfo[] dirs = dir.GetDirectories();
        // If the destination directory doesn't exist, create it.
        if (!Directory.Exists(destDirName))
        {
            Directory.CreateDirectory(destDirName);
        }

        // Get the files in the directory and copy them to the new location.
        FileInfo[] files = dir.GetFiles();
        foreach (FileInfo file in files)
        {
            string temppath = Path.Combine(destDirName, file.Name);
            file.CopyTo(temppath, overWrite);
        }

        // If copying subdirectories, copy them and their contents to new location.
        if (copySubDirs)
        {
            foreach (DirectoryInfo subdir in dirs)
            {
                string temppath = Path.Combine(destDirName, subdir.Name);
                DirectoryCopy(subdir.FullName, temppath, copySubDirs);
            }
        }
    }

    /// <summary>
    /// 텍스트 파일 씀
    /// </summary>
    /// <param name="Path"></param>
    /// <param name="msg"></param>
    public static void WR_File(string Path, ref string msg)
    {
        if (msg == null) return;
        if (msg.Length > 10)
        {
            Microsoft.VisualBasic.FileIO.FileSystem.WriteAllText(Path, msg, true);
            msg = "";
        }
    }

    /// <summary>
    /// 텍스트 파일에 씀.
    /// </summary>
    /// <param name="path"></param>
    /// <param name="s"></param>
    /// <param name="appeded"></param>
    public static void WRL_File_Comma(string path, string s, bool appeded)
    {
        int fm = (int)FileMode.Create;          // 파일 만듬. 같은 이름 파일이 있으면 이전 파일 지우고 만듬.
        if (appeded) fm = (int)FileMode.Append; // 추가모드로 OPEN. 파일 없으면 만듬.
        try
        {
            FileStream fs = new FileStream(path, (FileMode)fm);
            StreamWriter sw = new StreamWriter(fs, Encoding.Unicode);
            sw.WriteLine(s); //("{0}",s); //(s); //("{0}","\"" + s + "\"");
            sw.Flush();
            sw.Close();
        }
        catch (Exception e) { LogWR_.SaveLogException("WR FILE FAIL [" + path + "]", e); }
    }
    #endregion "OPTION FILE"
}
public class ETC
{
    public const char CrLf = '\n'; //다음줄
    public const char cspCr = '\r';
    public const char cspTab = '\t';
    //public const char Next      = '\r\n';
    public const string NewLine = Microsoft.VisualBasic.Constants.vbNewLine;

    public const byte STX = 0x02;
    public const byte ETX = 0x03;
    public const byte ENQ = 0x05;
    public const byte ACK = 0x06;
    public const byte LF = 0x0A;
    public const byte CR = 0x0D;
    public const byte NAK = 0x15;
}