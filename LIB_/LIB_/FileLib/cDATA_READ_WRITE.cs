using LIB_.DEFINE;
using Object;
using System;
//using Excel = Microsoft.Office.Interop.Excel; //HK.PARK (인덕터 요청으로 BladeUseCycle 추가로 엑셀로 진행했었으나 과거 라인 설비에서 엑셀 안되어 변경 됨!. - 22, 53호기 EXCEL 오류 발생 함.!
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

public delegate void EventHandler_ChangeVisionData();
public class FileWR_ : DATA_
{
    public static event EventHandler_ChangeVisionData EVENT_VISIONDATA;
    static readonly FileInfo fileinfo = new FileInfo(Application.ExecutablePath);

    public static int iOldValue = 0;
    public static double dOldValue = 0;
    public static int newStatus = 0;
    public static int oldStatus = 0;

    public static bool OpenJobFile()
    {
        if (!CHK_JOB_FILE())
        {
            bJobMiss = true;
            return false;
        }
        sCurrProcessName = GET_RECIPE_FILE_NAME();
        LD_JOB_FILE();
        return true;
    }
    public static string GET_RECIPE_FILE_NAME()
    {
        if (!File.Exists(PATH_.CurrJOB)) return "";
        string s = File.ReadAllText(PATH_.CurrJOB);

        FileInfo fi = new FileInfo(s);
        string sJOB_NAME = fi.Name.Replace(".job", "");
        string[] sARR = s.Split('\\');
        int iCNT = sARR.Length - 1;
        string sPATH = PATH_.DEVICE + sARR[iCNT - 1] + "\\" + sJOB_NAME;
        return sPATH;
    }

    public static void GetWorkGroup(ListView lv)
    {
        lv.Items.Clear();
        string sFullName;
        DirectoryInfo di = new DirectoryInfo(PATH_.DATA);
        if (di.Exists)
        {
            DirectoryInfo[] gInfo = di.GetDirectories("*", SearchOption.AllDirectories);
            foreach (DirectoryInfo fn in gInfo)
            {
                sFullName = fn.FullName;
                string[] sArr = sFullName.Split('\\');
                int nArr = sArr.Length - 1;
                lv.Items.Add(sArr[nArr].Trim());
            }
        }
    }
    public static void GetWorkRecipe(ListView lGroup, ListView lDevice, DataGridView gDevice, string sRecipe, bool DelFile)
    {
        lDevice.Items.Clear();
        string[] s = Directory.GetFiles(PATH_.DATA + sRecipe);
        if (s.Length == 0)
        {
            if (DelFile) GetWorkGroup(lGroup);
            return;
        }
        for (int i = 0; i < s.Length; i++)
        {
            string[] arr = s[i].Split('\\');
            int idx = arr.Length - 1;
            lDevice.Items.Add(arr[idx].Trim());
        }
        lDevice.EndUpdate();

        gDevice.RowCount = s.Length;
        RecipeList = new string[s.Length];
        for (int i = 0; i < s.Length; i++)
        {
            gDevice.Rows[i].Cells[0].Value = i.ToString();
            string[] aDev = s[i].Split('\\');
            int nIndx = aDev.Length - 1;
            gDevice.Rows[i].Cells[1].Value = aDev[nIndx].Trim();
            RecipeList[i] = aDev[nIndx].Replace(".jog", "");
        }
        UTIL_.ClearGridSelected(ref gDevice);
    }

    public static bool GetSomeWorkGroup(string newrecipe)
    {
        string sFullName;
        string sGroupName;

        DirectoryInfo DI = new DirectoryInfo(PATH_.DATA);
        if (DI.Exists)
        {
            DirectoryInfo[] CInfo = DI.GetDirectories("*", SearchOption.AllDirectories);
            foreach (DirectoryInfo di in CInfo)
            {
                sFullName = di.FullName;
                string[] sARR = sFullName.Split('\\');
                int iARR = sARR.Length - 1;
                sGroupName = sARR[iARR].Trim();
                if (newrecipe == sGroupName) return false;
            }
        }
        return true;
    }
    public static bool GetSomeWorkDevice(string recipe, string newrecipe)
    {
        string[] s = Directory.GetFiles(PATH_.DATA + recipe);
        for (int i = 0; i <= s.Length - 1; i++)
        {
            string[] arr = s[i].Split('\\');
            int idx = arr.Length - 1;
            string temp = arr[idx].Replace(".jog", "");
            if (newrecipe == temp) return false;
        }
        return true;
    }

    public static bool CheckSomeGroupName(string SelectGroupName)
    {
        string FullName;
        string GroupName;
        DirectoryInfo di = new DirectoryInfo(PATH_.DATA);
        if (di.Exists)
        {
            DirectoryInfo[] gInfo = di.GetDirectories("*", SearchOption.AllDirectories);
            foreach (DirectoryInfo fn in gInfo)
            {
                FullName = di.FullName;
                string[] sArr = FullName.Split('\\');
                int idx = sArr.Length - 1;
                GroupName = sArr[idx].Trim();
                if (SelectGroupName == GroupName) return false;
            }
        }
        return true;
    }
    public static bool CheckSomeRecipeName(string Recipe, string NewRecipe)
    {
        string[] s = Directory.GetFiles(PATH_.DATA + Recipe);
        for (int i = 0; i < s.Length - 1; i++)
        {
            string[] sArr = s[i].Split('\\');
            int idx = sArr.Length - 1;
            string sTemp = sArr[idx].Replace(".jog", "");
            if (NewRecipe == sTemp) return false;
        }
        return true;
    }

    public static bool CHK_FILE(string path)
    {
        if (File.Exists(path)) return true;
        return false;
    }
    public static bool CHK_JOB_FILE()
    {
        string fn = sCurrJobName;
        if (File.Exists(fn))
        {
            return true;
        }
        bJobMiss = true;
        return false;
    }

    public static bool Read_RecipeID_InfoBlade(string Ppid)
    {
        if (Ppid.Length > 10)
        {
            DATA_.RecipeMode = Ppid.Substring(0, 4);
            DATA_.RecipeThickness = Ppid.Substring(8, 2);
            return true;
        }
        return false;
    }

    public static bool LD_JOB_FILE()
    {
        if (sCurrJobName == "") return false;
        FileInfo fi = new FileInfo(sCurrJobName);
        sJobName = fi.Name.Replace(".job", "");

        Read_RecipeID_InfoBlade(sJobName);

        string sDIR = fi.Directory.FullName;
        string[] arrDIR = sDIR.Split('\\');
        int iCNT = arrDIR.Length - 1;
        sGroupName = arrDIR[iCNT];

        RD_MDLPara();
        RD_MTDATA();
        Read_Blade();
        Read_SpinnerData();
        Read_CleanTableCleanData();
        Read_Dressing();
        Read_DicingData();
        Read_SawingAlign();
        EVENT_VISIONDATA();

        if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.ChageRecipe();
        return true;
    }

    public static bool ChkAllReadyRun(string ExeFileName)
    {
        Process[] pLIST;
        pLIST = Process.GetProcessesByName(ExeFileName);
        int iCNT = 0;
        foreach (Process pr in pLIST) iCNT += 1;
        if (iCNT >= 2) return false;
        return true;
    }
    public static void KillProgram(string ExeFileName)
    {
        Process[] pLIST;
        pLIST = Process.GetProcessesByName(ExeFileName + ".vshost");
        foreach (Process proc in pLIST) { proc.Kill(); }

        pLIST = Process.GetProcessesByName(ExeFileName + ".exe");
        foreach (Process proc in pLIST) { proc.Kill(); }

        pLIST = Process.GetProcessesByName(ExeFileName);
        foreach (Process proc in pLIST) { proc.Kill(); }
    }
    public static void AutoBackUp()
    {
        if (!Directory.Exists(PATH_.BACKUP_FOLDER) || !bAutoBackUp) return;

        bAutoBackUp = false;
        string nDir = PATH_.BACKUP_FOLDER + "AutoBackUp_" + DateTime.Now.Year.ToString()
                        + "_" + string.Format("{0:00}", DateTime.Now.Month)
                        + "_" + string.Format("{0:00}", DateTime.Now.Day) + "\\Data";

        try
        {
            if (!Directory.Exists(nDir)) Directory.CreateDirectory(nDir);
            Microsoft.VisualBasic.FileIO.FileSystem.CopyDirectory(PATH_.DATA, nDir, true);
        }
        catch (Exception exp)
        {
            LogWR_.SaveLogException("AutoBackUp", exp);
        }
    }

    public static void READ_CUTTING_Z_OFFSET_PASWORD()
    {
        if (!File.Exists(PATH_.CuttingZOffsetParaPassword)) CuttingZOffsetSavePassword = "";
        string s = File.ReadAllText(PATH_.CuttingZOffsetParaPassword);
        CuttingZOffsetSavePassword = s;
    }

    public static void READ_MCNAME()
    {
        if (!File.Exists(PATH_.MachineName)) return;
        string s = File.ReadAllText(PATH_.MachineName);
        MCName = s;
    }
    public static void WRITE_MCNAME(string mc)
    {
        if (MCName == mc) return;
        MCName = mc;
        FILE_.WR_File(PATH_.MachineName, MCName, false);
    }

    public static void SAVE_LANGUAGE()
    {
        try { FILE_.WR_File(PATH_.Language, MCLanguage.ToString(), false); }
        catch (Exception exp) { LogWR_.SaveLogException("TEACH_->SAVE_LANGUAGE", exp); }
    }
    static public void LoadLanguage()
    {
        try
        {
            string[] s = File.ReadAllText(PATH_.Language).Split(',');
            MCLanguage = int.Parse(s[0]);
        }
        catch (Exception exp) { LogWR_.SaveLogException("TEACH_->LoadLanguage", exp); }
    }

    /// <summary>
    /// 프로그램 실행 시 마지막 레스피 불려오기
    /// </summary>
    /// <returns></returns>
    public static string GET_JOB_FILE_NAME()
    {
        if (!File.Exists(PATH_.CurrJOB)) return "";
        string s = File.ReadAllText(PATH_.CurrJOB);
        return s;
    }

    public static void WR_NewJobFile()
    { // 설비 레스피 적아 두기
        mNotTeachSave = true;
        for (int i = 0; i < CMD.Cnt; i++) WR_MDLPara(i, CMD.Is[i]);
        for (int i = 0; i < CM.Cnt; i++)
        {
            for (int j = 0; j < CM.POS; j++) WR_MTDATA(i, j);
        }
        mNotTeachSave = false;
    } // 설비 레스피 적아 두기

    public static int LOAD_SPC_RESET_TIME()
    {
        int Hour;
        try
        {
            if (!File.Exists(PATH_.ResetTime)) return 0;
            string[] sLine = File.ReadAllText(PATH_.ResetTime).Split(ETC.CrLf);
            Hour = int.Parse(sLine[0]);
        }
        catch (Exception ex)
        {
            LogWR_.SaveLogException("LOAD SPC RESET TIME FAIL", ex);
            return START_HOUR;
        }
        return Hour;
    }
    public static bool SAVE_SPC_RESET_TIME(int Hour)
    {
        try
        {
            StreamWriter sw = new StreamWriter(PATH_.ResetTime, false, Encoding.UTF8);
            sw.Write(Hour);
            sw.Close();
            if (START_HOUR != Hour)
            {
                LogWR_.SaveChangeData("SPC ResetTime", START_HOUR.ToString(), Hour.ToString());
                START_HOUR = Hour;
            }
        }
        catch (Exception ex)
        {
            LogWR_.SaveLogException("SAVE SPC RESET FAIL", ex);
            return false;
        }
        return true;
    }

    public static int LOAD_VAC_LOW_LIMIT() {
        int Value = 30;
        try {
            if (!File.Exists(PATH_.VacLowLimit)) return Value;
            string[] sLine = File.ReadAllText(PATH_.VacLowLimit).Split(ETC.CrLf);
            Value = int.Parse(sLine[0]);
        }
        catch (Exception ex) {
            LogWR_.SaveLogException("LOAD VACUUM LOW LIMIT", ex);
            return Value;
        }
        return Value;
    }
    public static bool SAVE_VAC_LOW_LIMIT(int Value) {
        try {
            StreamWriter sw = new StreamWriter(PATH_.VacLowLimit, false, Encoding.UTF8);
            sw.Write(Value);
            sw.Close();
            if (VacLowLimit != Value) {
                LogWR_.SaveChangeData("VacuumLowLimit", VacLowLimit.ToString(), Value.ToString());
                VacLowLimit = Value;
            }
        }
        catch (Exception ex) {
            LogWR_.SaveLogException("SAVE VACUUM LOW LIMIT FAIL", ex);
            return false;
        }
        return true;
    }
    public static int LOAD_STAGE_BAR_CHECK_VAC_LIMIT() {
        int Value = 30;
        try {
            if (!File.Exists(PATH_.StageBarChekVacLowLimit)) return Value;
            string[] sLine = File.ReadAllText(PATH_.StageBarChekVacLowLimit).Split(ETC.CrLf);
            Value = int.Parse(sLine[0]);
        }
        catch (Exception ex) {
            LogWR_.SaveLogException("LOAD STAGE BAR VACUUM CHECK LOW LIMIT", ex);
            return Value;
        }
        return Value;
    }
    public static bool SAVE_STAGE_BAR_CHECK_VAC_LIMIT(int Value) {
        try {
            StreamWriter sw = new StreamWriter(PATH_.StageBarChekVacLowLimit, false, Encoding.UTF8);
            sw.Write(Value);
            sw.Close();
            if (StageVacCheckLimit != Value) {
                LogWR_.SaveChangeData("StageBarCheckVacuumLotLimit", StageVacCheckLimit.ToString(), Value.ToString());
                StageVacCheckLimit = Value;
            }
        }
        catch (Exception ex) {
            LogWR_.SaveLogException("SAVE STAGE BAR CHECK VACUUM LOW LIMIT FAIL", ex);
            return false;
        }
        return true;
    }
    public static int LOAD_SPINNER_VAC_LIMIT() {
        int value = 0;
        try {
            if (!File.Exists(PATH_.SpinnerVacLowLimit)) return value;
            string[] sline = File.ReadAllText(PATH_.SpinnerVacLowLimit).Split(ETC.CrLf);
            value = int.Parse(sline[0]);
        }
        catch (Exception ex) {
            LogWR_.SaveLogException("LOAD SPINNER VACUUM LIMIT", ex);
            return value;
        }
        return value;
    }
    public static bool SAVE_SPINNER_VAC_LIMIT(int value) {
        try {
            StreamWriter sw = new StreamWriter(PATH_.SpinnerVacLowLimit, false, Encoding.UTF8);
            sw.Write(value);
            sw.Close();
            if (SpinnerVacLimit != value) {
                LogWR_.SaveChangeData("SpinnerVacuumLimit", VacLowLimit.ToString(), value.ToString());
                SpinnerVacLimit = value;
            }
        }
        catch (Exception EX) {
            LogWR_.SaveLogException("SAVE SPINNER VACUUM LIMIT FAIL", EX);
            return false;
        }
        return true;
    }
    
    public static void LOAD_BAR_SIZE()
    {
        try
        {
            if (!File.Exists(PATH_.BarSzie)) goto StandardSzie;
            string[] sLine = File.ReadAllText(PATH_.BarSzie).Split(ETC.CrLf);
            string[] sArr = sLine[0].Split(',');
            if (sArr.Length > 3)
            {
                SmallBarX = double.Parse(sArr[0]);
                SmallBarY = double.Parse(sArr[1]);
                LargeBarX = double.Parse(sArr[2]);
                LargeBarY = double.Parse(sArr[3]);
                return;
            }
        }
        catch (Exception ex)
        {
            LogWR_.SaveLogException("LOAD BAR SIZE FAIL", ex);
        }
    StandardSzie:
        SmallBarX = StandardSmallBarW;
        SmallBarY = StandardSmallBarH;
        LargeBarX = StandardLargeBarW;
        LargeBarY = StandardLargeBarH;
    }
    public static bool SAVE_BAR_SIZE(double SX, double SY, double LX, double LY)
    {
        try
        {
            string sData = SX.ToString() + "," + SY.ToString() + "," + LX.ToString() + "," + LY.ToString();
            StreamWriter sw = new StreamWriter(PATH_.BarSzie, false, Encoding.UTF8);
            sw.Write(sData);
            sw.Close();
        }
        catch (Exception ex)
        {
            LogWR_.SaveLogException("SAVE BAR SIZE FAIL", ex);
            return false;
        }
        return true;
    }

    public static void LOAD_CHUCK_CLEAIN_INFO() {
        try {
            if (!File.Exists(PATH_.Def_ChuckCleanerRepeatCnt)) goto StandardValue;
            string[] sLine = File.ReadAllText(PATH_.Def_ChuckCleanerRepeatCnt).Split(ETC.CrLf);
            string[] sArr = sLine[0].Split(',');
            if (sArr.Length > StandardCleaningCnt.Length - 1) {
                for (int n = 0; n < StandardCleaningCnt.Length; n++) {
                    StandardCleaningCnt[n] = int.Parse(sArr[n]);
                }
                return;
            }
        }
        catch (Exception ex) {
            LogWR_.SaveLogException("LOAD CHUCK CLEANING INFO FAIL", ex);
        }
    StandardValue:
        for (int n = 0; n < StandardCleaningCnt.Length; n++) {
            StandardCleaningCnt[n] = 1;
        }        
    }
    public static bool SAVE_CHECK_CLEAN_INFO() {
        try {
            string sData = "";
            for (int n = 0; n < StandardCleaningCnt.Length; n++){
                sData += StandardCleaningCnt[n].ToString();
                if (n < StandardCleaningCnt.Length - 1) {
                    sData += ",";
                }
                StreamWriter sw = new StreamWriter(PATH_.Def_ChuckCleanerRepeatCnt, false, Encoding.UTF8);
                sw.Write(sData);
                sw.Close();
            }
        }
        catch (Exception EX) {
            LogWR_.SaveLogException("SAVE CHECK CLEAN INFO FAIL", EX);
        }
        return true;
    }

    public static void LOAD_WATER_OFFSET() {
        try {
            if (!File.Exists(PATH_.WaterOffset)) goto StandardValue;
            string[] sLine = File.ReadAllText(PATH_.WaterOffset).Split(ETC.CrLf);
            string[] sArr = sLine[0].Split(',');
            if (sArr.Length > CWT.Cnt - 1) {
                for (int n = 0; n < CWT.Cnt; n++) {
                    CWT.Offset[n] = double.Parse(sArr[n]);
                }
                return;
            }
        }
        catch (Exception ex) {
            LogWR_.SaveLogException("LOAD WATER OFFSET FAIL", ex);
        }
    StandardValue:
        for (int n = 0; n < CWT.Cnt; n++) {
            CWT.Offset[n] = 0;
        }
    }
    public static bool SAVE_WATER_OFFSET() {
        try {
            string sData = "";
            for (int n = 0; n < CWT.Cnt; n++) {
                sData += CWT.Offset[n].ToString();
                if (n < CWT.Cnt - 1) {
                    sData += ",";
                }
            }
            StreamWriter sw = new StreamWriter(PATH_.WaterOffset, false, Encoding.UTF8);
            sw.Write(sData);
            sw.Close();
        }
        catch (Exception EX) {
            LogWR_.SaveLogException("SAVE WATER OFFSET FAIL", EX);
        }
        return true;
    }

    public static double LOAD_GRADIENT() {
        double dGRD = 1.068;
        try {
            string[] sLine = File.ReadAllText(PATH_.Gradient).Split(ETC.CrLf);
            dGRD = double.Parse(sLine[0]);
        }
        catch (Exception EX) {
            LogWR_.SaveLogException("LOAD GRADIENT FAIL", EX);
            return dGRD;
        }
        return dGRD;
    }

    public static bool SAVE_GRADIENT(double dGRAD_VALUE) {
        try {
            StreamWriter sw = new StreamWriter(PATH_.Gradient, false, Encoding.UTF8);
            sw.Write(dGRAD_VALUE);
            sw.Close();
        }
        catch (Exception ex)
        {
            LogWR_.SaveLogException("SAVE GRADIENT FAIL", ex);
            return false;
        }
        return true;
    }

    public static void SAVE_DAY_COUNT(int cEMPTY_TRAY, int cLOADING, int cGOOD_TRAY, int cGOOD, int cREWORK_TRAY, int cREWORK, int cNG, int cLOT, int cPIC, int cPLACE, int cTOTAL)
    {
        string sTitle = "EMPTY TRAY,STRIP LOADING,GOOD TRAY,GOOD UNIT,REWORK TRAY,REWORK UNIT,NG UNIT,LOT,PICKUP,PLACE,TOTAL UNIT" + ETC.CrLf;
        string sVal = cEMPTY_TRAY.ToString() + "," + cLOADING.ToString() + "," + cGOOD_TRAY.ToString() + "," + cGOOD.ToString() + ","
                    + cREWORK_TRAY.ToString() + "," + cREWORK.ToString() + "," + cNG.ToString() + "," + cLOT.ToString() + "," + cPIC.ToString() + "," + cPLACE.ToString() + "," + cTOTAL.ToString();
        try
        {
            string fn = LogWR_.GET_DirNameDate(PATH_.LogCount) + "_" + string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second) + "_COUNT.csv";
            FILE_.WR_File(fn, sTitle + sVal, false);
        }
        catch (Exception E) { LogWR_.SaveLogException("SAVE DAY COUNT FAIL", E); }
    }

    public static void SAVE_COUNT(int cEMPTY_TRAY, int cLOADING, int cGOOD_TRAY, int cGOOD, int cREWORK_TRAY, int cREWORK, int cNG, int cLOT, int cPIC, int cPLACE, int cTOTAL)
    {
        try
        {
            StreamWriter sw = new StreamWriter(PATH_.COUNT, false, Encoding.UTF8);
            sw.WriteLine(cEMPTY_TRAY);
            sw.WriteLine(cLOADING);
            sw.WriteLine(cGOOD_TRAY);
            sw.WriteLine(cGOOD);
            sw.WriteLine(cREWORK_TRAY);
            sw.WriteLine(cREWORK);
            sw.WriteLine(cNG);
            sw.WriteLine(cLOT);
            sw.WriteLine(cPIC);
            sw.WriteLine(cPLACE);
            sw.WriteLine(cTOTAL);
            sw.Close();
        }
        catch (Exception ex) { LogWR_.SaveLogException("SAVE COUNT FAIL", ex); }
    }
    public static void LOAD_COUNT(ref long EmptyTray, ref long Loading, ref long GoodTray, ref long Good, ref long ReworkTray, ref long Rework, ref long NG, ref long Lot, ref long Pic, ref long Place, ref long Total)
    {
        try
        {
            string[] sLine = File.ReadAllText(PATH_.COUNT).Split(ETC.CrLf);
            if (sLine.Length - 1 >= 10)
            {
                EmptyTray = long.Parse(sLine[0].Replace("\r", ""));
                Loading = long.Parse(sLine[1].Replace("\r", ""));
                GoodTray = long.Parse(sLine[2].Replace("\r", ""));
                Good = long.Parse(sLine[3].Replace("\r", ""));
                ReworkTray = long.Parse(sLine[4].Replace("\r", ""));
                Rework = long.Parse(sLine[5].Replace("\r", ""));
                NG = long.Parse(sLine[6].Replace("\r", ""));
                Lot = long.Parse(sLine[7].Replace("\r", ""));
                Pic = long.Parse(sLine[8].Replace("\r", ""));
                Place = long.Parse(sLine[9].Replace("\r", ""));
                Total = long.Parse(sLine[10].Replace("\r", ""));
            }
        }
        catch (Exception ex)
        {
            LogWR_.SaveLogException("lOAD COUNT FAIL", ex);
            EmptyTray = 0;
            Loading = 0;
            GoodTray = 0;
            Good = 0;
            ReworkTray = 0;
            Rework = 0;
            Lot = 0;
            Pic = 0;
            Place = 0;
            Total = 0;
        }
    }

    public static void RD_GRD_DATA(string FileName, DataGridView g)
    {
        string mStr;
        short i = 0;
        try
        {
            StreamReader sr = new StreamReader(FileName);
            g.RowCount = Convert.ToUInt16(sr.ReadLine());
            while (sr.Peek() != -1)
            {
                mStr = sr.ReadLine().Trim();
                if (string.IsNullOrEmpty(mStr) || mStr.Length < 3) break;
                string[] strArray = mStr.Split(',');
                g[0, i].Value = strArray[0].Trim();
                g[0, i].Style.BackColor = Color.FromName(strArray[1]);
                i++;
            }
            sr.Close();
        }
        catch (Exception ex) { MessageBox.Show("RD_GRID_FAIL" + ETC.NewLine + ex.ToString()); }
    }

    public static Color COLOR_CODE(eStatus sts) { return Color.FromName(C_CODE[(short)sts]); }
    public static void Read_Color()
    {
        string mSTR;
        short i = 0;
        try
        {
            StreamReader sr = new StreamReader(PATH_.UNIT_COLOR);
            while (sr.Peek() != -1)
            {
                mSTR = sr.ReadLine().Trim();
                if (string.IsNullOrEmpty(mSTR) || mSTR.Length < 3) break;
                string[] strARRAY = mSTR.Split(',');
                C_CODE[i] = strARRAY[1].Trim();
                i++;
            }
            sr.Close();
        }
        catch (Exception e) { MessageBox.Show("READ COLOR CODE FAIL" + ETC.NewLine + e.ToString()); }
    }

   
    /// <summary> 210909 T삼성 이동석 프로 요청 상황
    /// 설비 맵핑 카메라 렌즈 장착 확인
    /// 리턴값
    /// 0: 저배율/고배율 렌즈 장착됨
    /// 1: 저배율 렌즈 장착됨
    /// </summary>
    /// <returns></returns>
    public static int INFO_MAPPING_CAM_LENS() {
        //if (!File.Exists(PATH_.InfoMappingCamLens)) return (int)eSelectLens.LowScale;
        //string[] sLINE = File.ReadAllText(PATH_.InfoMappingCamLens).Split(ETC.CrLf);
        //try {
        //    string[] sRSLT = sLINE[0].Split(':');
        //    int nINFO = int.Parse(sRSLT[0]);
        //    return nINFO;
        //}
        //catch (Exception ex) {
        //    MessageBox.Show("MAPPING CAMERA LENS INFOMATION READING FAIL !" + ETC.NewLine + ex.ToString());
        //    return (int)eSelectLens.LowScale;
        //}
#if _LowCam
        return (int)eSelectLens.LowScale;   // 저배율 카메라 사용! (맵핑 카메라에 고배율/저배율 카메라 두개 사용)
#else
        return  (int)eSelectLens.HighScale;   // 고배율 카메라만 사용! (맵핑 카메라에 고배율 카메라 한개 사용)
#endif
    }

    /// <summary>
    /// 설비 맵핑 카메라 조명 확인
    /// 0:다솔 조명 콘트롤러
    /// 1:테크닉스 조명 콘트롤러
    /// </summary>
    /// <returns></returns>
    public static int INFO_MAPPING_CAM_LIGHT()
    {
        if (!File.Exists(PATH_.InfoMappingCamLight)) return (int)eLightType.D;
        string[] sLINE = File.ReadAllText(PATH_.InfoMappingCamLight).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception ex)
        {
            MessageBox.Show("MAPPING CAMERA LIGHT TYPE INFOMATION READING FAIL !" + ETC.NewLine + ex.ToString());
            return (int)eLightType.D;
        }
    }

    /// <summary>
    /// 스핀들 카메라 동축 센터 조명 확인
    /// 0:사용 안함
    /// 1:사용
    /// </summary>
    /// <returns></returns>
    public static int INFO_SPINDLE_CAM_CENTER_LIGHT()
    {
        if (!File.Exists(PATH_.InfoSpindleCamCenterLight)) return (int)eUSE.Use;
        string[] sLINE = File.ReadAllText(PATH_.InfoSpindleCamCenterLight).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception ex)
        {
            MessageBox.Show("SPINDLE CAMERA CENTER LIGHT USE INFOMATION READING FAIL !" + ETC.NewLine + ex.ToString());
            return (int)eUSE.Use;
        }
    }

    /// <summary>
    /// 테이블 TH축 확인
    /// 0:요코가와 DD 엔코더 피드팩 안됨
    /// 1:야스카와 DD 엔코더 피드랙 사용
    /// </summary>
    public static int INFO_STAGE_TH()
    {
        if (!File.Exists(PATH_.InfoStageTh)) return (int)eUSE.NotUse;
        string[] sLINE = File.ReadAllText(PATH_.InfoStageTh).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception ex)
        {
            MessageBox.Show("STAGE TH AXIS INFOMATION READING FAIL !" + ETC.NewLine + ex.ToString());
            return (int)eUSE.NotUse;
        }
    }

    /// <summary>
    /// 설비 버전 VER 
    /// VER 1.0 17년도 구설비 23,24,47호기 3대
    /// VER 2.0 17년도 모디파이 설비 22호기 1대
    /// VER 3.0 21년도 52,53호기 2대
    /// VER 4.0 22년도 54호기부터 동일 ~>
    /// </summary>
    public static string INFO_MACHINE_VER()
    {
        if (!File.Exists(PATH_.InfoMachineVersion)) return "NULL";
        string[] sLINE = File.ReadAllText(PATH_.InfoMachineVersion).Split(ETC.CrLf);
        try
        {
            string srtn = sLINE[0];
            return srtn;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE VERSION INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return "NULL";
        }
    }

    /// <summary>
    ///  설비 이력 확인
    ///  
    /// </summary>
    /// <returns></returns>
    public static string INFO_MACHINE_HISTORY()
    {
        if (!File.Exists(PATH_.InfoMachineHistory)) return "NULL";
        string[] sLINE = File.ReadAllText(PATH_.InfoMachineHistory).Split(ETC.CrLf);
        try
        {
            string srtn = sLINE[0];
            return srtn;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE HISTORY INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return "NULL";
        }
    }

    /// <summary>
    /// 온도계 및 전력계 통신 모듈 확인
    /// 0: 통신 모듈 없음 
    /// 1: 통신 모듈 있음 
    /// </summary>
    /// <returns></returns>
    public static int INFO_TEMP_AND_POWERMETER()
    {
        if (!File.Exists(PATH_.InfoTempAndPowerMeter)) return (int)eUSE.NotUse;
        string[] sLINE = File.ReadAllText(PATH_.InfoTempAndPowerMeter).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception ex)
        {
            MessageBox.Show("MACHINE TEMP AND POWER METTER INFOMATION READING FAIL !" + ETC.NewLine + ex.ToString());
            return (int)eUSE.NotUse;
        }
    }

    /// <summary>
    /// 스핀들 Y축 충돌 감지 센서 접점
    /// 0: A접점
    /// 1: B접점 
    /// </summary>
    /// <returns></returns>
    public static int INFO_SPINDLE_CRESH_CONTACT()
    {
        if (!File.Exists(PATH_.InfoSpindleCreshContact)) return (int)eSpindleCresh.A;
        string[] sLINE = File.ReadAllText(PATH_.InfoSpindleCreshContact).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception ex)
        {
            MessageBox.Show("MACHINE SPINDLE Y AXIS CRESH CONTACT INFOMATION READING FAIL !" + ETC.NewLine + ex.ToString());
            return (int)eSpindleCresh.A;
        }
    }

    /// <summary>
    /// FDC 리스트 
    /// </summary>
    public static void INFO_FDC_LIST()
    {
        CMES.FDCList = "";
        string filePath = fileinfo.Directory.FullName + @"\FILE_FDC.TXT";
        FileInfo isfile = new FileInfo(filePath);
        if (isfile.Exists == true) {
            using (FileStream fsIn = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
                using (StreamReader sr = new StreamReader(fsIn)) {
                    while (sr.Peek() > -1) {
                        string input = sr.ReadLine();
                        char[] Separators = new char[] { '\t' };
                        string[] SplitNum = input.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
                        CMES.FDCList += input + ETC.NewLine;
                    }
                    sr.Close();
                }
                fsIn.Close();
            }
        }
    }

    /// <summary>
    /// 커프 측정 사용 설비 정보
    /// 0 : 미사용
    /// 1 : 사용
    /// </summary>
    /// <returns></returns>
    public static int INFO_KERF_MEASURE()
    {
        if (!File.Exists(PATH_.InfoKerfMeasure)) return (int)eUSE.Use;
        string[] sLINE = File.ReadAllText(PATH_.InfoKerfMeasure).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE KERF MEAUSREMENT INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return (int)eUSE.Use;
        }
    }

    /// <summary>
    /// 레스피 변경 시 마다 헤어라인 확인 모드 
    /// 0:파라메타로 관리하게
    /// 1:언제나 헤어라인 확인 하게
    /// </summary>
    public static int INFO_CHECK_HAIRLINE()
    {
        if (!File.Exists(PATH_.InfoChangeRecipeHirlineCheck)) return (int)eUSE.NotUse;
        string[] sLINE = File.ReadAllText(PATH_.InfoChangeRecipeHirlineCheck).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE CURRENT CUTTING MONITORING INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return (int)eUSE.Use;
        }
    }

    /// <summary>
    /// 맵핑 카메라 셔터 유무 확인
    /// 0: 없음
    /// 1: 있음
    /// </summary>
    public static int INFO_MAPPING_SHUTTER()
    {
        if (!File.Exists(PATH_.InfoMappingShutter)) return (int)eUSE.NotUse;
        string[] sLINE = File.ReadAllText(PATH_.InfoMappingShutter).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE MAPPGING CAM SHUTTER INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return (int)eUSE.NotUse;
        }
    }

    /// <summary>
    /// 카메라 모델
    /// 0 : IMI 카메라
    /// 1 : SENTECH 카메라
    /// </summary>
    public static int INFO_CAM()
    {
        if (!File.Exists(PATH_.InfoCam)) return 0;//
        string[] sLINE = File.ReadAllText(PATH_.InfoCam).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE CAM INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return 0;
        }
    }

    /// <summary>
    /// SAFETY MODE SWTICH
    /// 0 : 미사용
    /// 1 : 사용
    /// </summary>
    public static int INFO_SAFETY_MODE()
    {
        if (!File.Exists(PATH_.InfoSafetyMode)) return 0;//
        string[] sLINE = File.ReadAllText(PATH_.InfoSafetyMode).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE SAFETY MODE SWITCH INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return 0;
        }
    }

    /// <summary>
    /// POWERMETER
    /// 0 : 기존(RS485)
    /// 1 : gems7100(TCP)
    /// </summary>
    /// <returns></returns>
    public static int INFO_POWERMETER()
    {
        if (!File.Exists(PATH_.InfoPowerMeter)) return 0;//
        string[] sLINE = File.ReadAllText(PATH_.InfoPowerMeter).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE POWERMETER INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return 0;
        }
    }

    /// <summary>
    /// STAGE AIR CURTAIN
    /// 0: 미설치 
    /// 1: 설치
    /// </summary>
    /// <returns></returns>
    public static int INFO_AIR_CURTAIN()
    {
        if (!File.Exists(PATH_.InfoAirCurtain)) return 0;//
        string[] sLINE = File.ReadAllText(PATH_.InfoAirCurtain).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE STAGE AIR CURTAIN INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return 0;
        }
    }

    /// <summary>
    /// SPINNER SUCTION
    /// 0: 미설치 
    /// 1: 설치
    /// </summary>
    /// <returns></returns>
    public static int INFO_SPINNER_SUCTION()
    {
        if (!File.Exists(PATH_.InfoSpinnerSuction)) return 0;//
        string[] sLINE = File.ReadAllText(PATH_.InfoSpinnerSuction).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("SPINNER SUCTION INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return 0;
        }
    }

    /// <summary>
    /// WATER CASE
    /// 0 : 미사용 
    /// 1 : 사용
    /// </summary>
    public static int INFO_WATERCASE()
    {
        if (!File.Exists(PATH_.InfoWaterCase)) return 0;//
        string[] sLINE = File.ReadAllText(PATH_.InfoWaterCase).Split(ETC.CrLf);
        try
        {
            string[] sRSLT = sLINE[0].Split(':');
            int nINFO = int.Parse(sRSLT[0]);
            return nINFO;
        }
        catch (Exception EX)
        {
            MessageBox.Show("MACHINE WATTER CASE INFOMATION READING FAIL !" + ETC.NewLine + EX.ToString());
            return 0;
        }
    }

#region ONE DAY COUNT 
    public static void ResetOneDayCount() {
        CInt.Is[CInt.OneDay_InCnt] = 0;
        CInt.Is[CInt.OneDay_OutCnt] = 0;
        WriteOneDayCount();
    }
    public static void ReadOneDayCount() {
        int idx = 0;
        int[] arr = { CInt.OneDay_InCnt, CInt.OneDay_OutCnt }; 
        if (!File.Exists(PATH_.OneDayCountBuff)) {
            ResetOneDayCount();
            return;
        }
        try {
            StreamReader sr = new StreamReader(PATH_.OneDayCountBuff);
            while (sr.Peek() != -1) {
                if (idx >= 2) break;
                CInt.Is[arr[idx]] = Convert.ToInt32(sr.ReadLine().Trim());
                idx++;
            }
            sr.Close();
        }
        catch (Exception e) {
            LogWR_.SaveLogException("TEACH_->ReadOneDayCount", e);
        }
    }
    public static bool WriteOneDayCount() {
        int[] arr = { CInt.OneDay_InCnt, CInt.OneDay_OutCnt };
        StreamWriter sw = new StreamWriter(PATH_.OneDayCountBuff, false, System.Text.Encoding.UTF8);
        try {
            for (int i = 0; i < arr.Length; i++) {
                sw.WriteLine(CInt.Is[arr[i]]);
            }
            sw.Close();
            sw.Dispose(); // 테스트 22.0830 HK.PARK
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("Write_Water Fail !", e);
            MessageBox.Show("Save Fail" + ETC.CrLf + e.ToString());
        }
        sw.Dispose(); // 테스트 22.0830 HK.PARK
        return false;
    }
#endregion ONE DAY COUNT

#region WATER
    public static void ReadWaterLabel()
    {
        short i = 0;
        StreamReader sr = new StreamReader(PATH_.WaterName);
        try
        {
            while (sr.Peek() != -1)
            {
                if (CWT.Cnt <= i) break;
                string sSTR = sr.ReadLine();
                CWT.Name[i] = sSTR.Trim();
                i++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            sr.Close();
            MessageBox.Show("READ WATER LABEL FAIL !" + ETC.NewLine + e.ToString());
        }
    }

    public static void Read_MaxWater()
    {
        int idx = 0;
        try
        {
            StreamReader sr = new StreamReader(PATH_.MaxWater);
            while (sr.Peek() != -1)
            {
                if (idx >= CWT.Cnt) break;
                CWT.SetMax[idx] = Convert.ToDouble(sr.ReadLine().TrimEnd());
                idx++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("TEACH_->Read_MaxWater", e);
        }
    }
    public static bool Write_MaxWater()
    {
        StreamWriter sw = new StreamWriter(PATH_.MaxWater, false, System.Text.Encoding.UTF8);
        try
        {
            double[] dp = CWT.OldMax;
            for (int i = 0; i < CWT.Cnt; i++)
            {
                if (CWT.Name[i] == null || CWT.Name[i] == "") break;
                sw.WriteLine(CWT.SetMax[i]);
                if (CWT.OldMax[i] != dp[i])
                {
                    LogWR_.SaveChangeData(CWT.Name[i], CWT.OldMax[i].ToString(), dp[i].ToString());
                }
            }
            sw.Close();
            sw.Dispose(); //TEST 22.0830 HK.PARK
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("Write_MaxWater Fail !", e);
            MessageBox.Show("Save Fail" + ETC.CrLf + e.ToString());
        }
        sw.Dispose(); //TEST 22.0830 HK.PARK
        return false;
    }

    public static void Read_Water()
    {
        int idx = 0;
        try
        {
            StreamReader sr = new StreamReader(PATH_.Water);
            while (sr.Peek() != -1)
            {
                if (idx <= CWT.Cnt) break;
                CWT.Set[idx] = Convert.ToDouble(sr.ReadLine().Trim());
                idx++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("TEACH_->Read_Water", e);
        }
    }
    public static bool Write_Water()
    {
        StreamWriter sw = new StreamWriter(PATH_.Water, false, System.Text.Encoding.UTF8);
        try
        {
            double[] dp = CWT.Old;
            for (int i = 0; i < CWT.Cnt; i++)
            {
                if (CWT.Name[i] == null || CWT.Name[i] == "") break;
                sw.WriteLine(CWT.Set[i]);

                if (CWT.Old[i] != dp[i])
                {
                    LogWR_.SaveChangeData(CWT.Name[i], CWT.Old[i].ToString(), dp[i].ToString());
                }
            }
            sw.Close();
            sw.Dispose(); // 테스트 22.0830 HK.PARK
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("Write_Water Fail !", e);
            MessageBox.Show("Save Fail" + ETC.CrLf + e.ToString());
        }
        sw.Dispose(); // 테스트 22.0830 HK.PARK
        return false;
    }
#endregion

#region "RD/WR 설비 디바이스"
    public static void RD_USER()
    {
        string sPath = PATH_.UserID;
        CLEAR_USER();
        if (!File.Exists(sPath)) return;
        IndexUserID = 0;
        string[] sLine = File.ReadAllText(sPath).Split(ETC.CrLf);
        for (int i = 0; i < sLine.Length; i++)
        {
            sLine[i] = sLine[i].Replace("\n", "");
            sLine[i] = sLine[i].Replace("\r", "");
            string[] sRslt = sLine[i].Split(',');
            if (sRslt.Length > 2)
            {
                USER[i].ID = sRslt[0];
                USER[i].Name = sRslt[1];
                USER[i].Password = sRslt[2];
                IndexUserID++;
            }
        }
    }

    public static bool WR_USER()
    {
        string sPath = PATH_.UserID;
        string s = string.Empty;
        int nINDEX = 0;
        for (int i = 0; i < USER.Length; i++)
        {
            if (USER[i].ID == null || USER[i].ID == "") continue;
            s += USER[i].ID + "," + USER[i].Name + "," + USER[i].Password + ETC.NewLine;
            nINDEX++;
        }
        if (File.Exists(sPath))
        {
            File.Delete(sPath);
            UTIL_.DELAY(100);
        }
        FILE_.WR_File(sPath, s, true);
        return true;
    }
#endregion "RD/WR 설비 디바이스"

#region "RD/WR LOGIN PASSWORD"
    public static bool Read_LoginPassword()
    {
        int IDX = 0;
        StreamReader sr = new StreamReader(PATH_.PASSWORD, Encoding.UTF8);
        try
        {
            while (sr.Peek() != -1)
            {
                string rl = sr.ReadLine();
                string[] sTEMP = rl.Split(':');
                switch (IDX)
                {
                    case 0:
                        stPassWord.OP = sTEMP[1];
                        break;
                    case 1:
                        stPassWord.ENG = sTEMP[1];
                        break;
                    case 2:
                        stPassWord.SUP = sTEMP[1];
                        break;
                    case 3:
                        stPassWord.SOFT = sTEMP[1];
                        break;
                }
                IDX++;
            }
        }
        catch (Exception ex) { MessageBox.Show("LOGIN PASSWORD READ FAIL !" + ETC.CrLf + ex.ToString()); }
        return false;
    }

    public static bool WR_LoginPassword()
    {
        string sPassWord;
        StreamWriter sw = new StreamWriter(PATH_.PASSWORD);
        try
        {
            sw.WriteLine("OP:" + "");
            sPassWord = stPassWord.ENG ?? "";
            sw.WriteLine("ENG:" + sPassWord.Trim());
            sPassWord = stPassWord.SUP ?? "";
            sw.WriteLine("ADMIN:" + sPassWord.Trim());
            sPassWord = stPassWord.SOFT ?? "";
            sw.WriteLine("SOFT:" + sPassWord.Trim());
            sw.Close();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("LOGIN PASSWORD WRITE FAIL !" + ETC.CrLf + ex.ToString());
            sw.Close();
        }
        return false;
    }
#endregion "RD/WR LOGIN PASSWORD"

#region "RD/WR TOWER LAMP STATUE"
    public static bool Read_TowerLamp()
    {
        int idx = 0;
        if (!File.Exists(PATH_.TOWERLAMP))
        {
            MessageBox.Show("NOT FIND TOWER LAMP DATA FILE!");
            return false;
        }
        StreamReader sw = new StreamReader(PATH_.TOWERLAMP, Encoding.UTF8);
        try
        {
            while (sw.Peek() != -1)
            {
                string input = sw.ReadLine();
                string[] mTemp = input.Split(':');
                switch (idx)
                {
                    case 0:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                    case 1:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                    case 2:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                    case 3:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                    case 4:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                    case 5:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                    case 6:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                    case 7:
                        DataTowerStatus[idx] = mTemp[1];
                        BackupTowerStatus[idx] = DataTowerStatus[idx];
                        break;
                }
                idx++;
            }
            return true;
        }
        catch (Exception ex) { MessageBox.Show("RD TOWERLAMP FAIL !" + ETC.CrLf + ex.ToString()); }
        return false;
    }

    public static bool WR_TowerLamp()
    {
        StreamWriter sw = new StreamWriter(PATH_.TOWERLAMP);
        try
        {
            sw.WriteLine("RUN:" + DataTowerStatus[0]);
            sw.WriteLine("STOP:" + DataTowerStatus[1]);
            sw.WriteLine("INITIALIZING:" + DataTowerStatus[2]);
            sw.WriteLine("WAIT RUN:" + DataTowerStatus[3]);
            sw.WriteLine("ERROR:" + DataTowerStatus[4]);
            sw.WriteLine("MANUAL:" + DataTowerStatus[5]);
            sw.WriteLine("LOT-END:" + DataTowerStatus[6]);
            sw.WriteLine("WARNING:" + DataTowerStatus[7]);
            sw.Close();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("LOGIN PASSWORD WRITE FAIL = " + ex.ToString());
            sw.Close();
        }
        return false;
    }
#endregion "RD/WR TOWER LAMP STATUE"

#region "RD/WR ANALOG & IO"
    public static void Read_AnalogLabel()
    {
        string sSTR;
        short i = 0;
        StreamReader sr = new StreamReader(PATH_.AnalogName);
        try
        {
            while (sr.Peek() != -1)
            {
                if (CAI.Name.Length < i) break;
                sSTR = sr.ReadLine();
                //AI_NAME[i] = sSTR.Trim();

                string[] sSecond = sSTR.Split(',');
                CAI.Name[i] = sSecond[0];//sSTR.Trim();
                CAI.Unit[i] = sSecond[1];
                i++;
            }
            sr.Close();
        }
        catch (Exception ex)
        {
            sr.Close();
            MessageBox.Show("READ ANALOG LABEL FAIL !" + ETC.NewLine + ex.ToString());
        }
    }

    public static bool Read_MaxAnalog()
    {
        short i = 0;
        try
        {
            StreamReader sr = new StreamReader(PATH_.MaxANALOG);
            while (sr.Peek() != -1)
            {
                if (CAI.Cnt <= i)
                {
                    break;
                    //continue;
                }
                CAI.SetMax[i] = Convert.ToDouble(sr.ReadLine().Trim());
                i++;
            }
            sr.Close();
            return true;
        }
        catch (Exception e) { MessageBox.Show("READ MAX ANALOG DATA FAIL" + ETC.NewLine, e.ToString()); }
        return false;
    }
    public static bool WR_MaxAnalog()
    {
        try
        {
            StreamWriter sw = new StreamWriter(PATH_.MaxANALOG, false, Encoding.UTF8);
            for (int i = 0; i < CAI.SetMax.Length; i++) sw.WriteLine(CAI.SetMax[i]);
            sw.Close();
            return true;
        }
        catch (Exception ex) { MessageBox.Show("WRITE MAX ANALOG DATA FAIL" + ETC.NewLine + ex.ToString()); }
        return false;
    }

    public static bool Read_Analog()
    {
        short i = 0;
        try
        {
            StreamReader ReadFile = new StreamReader(PATH_.ANALOG);
            while (ReadFile.Peek() != -1)
            {
                if (CAI.Cnt <= i)
                {
                    break;
                    //continue;
                }
                CAI.Set[i] = Convert.ToDouble(ReadFile.ReadLine().Trim());
                i++;
            }
            ReadFile.Close();
            return true;
        }
        catch (Exception ex) { MessageBox.Show("READ ANALOG DATA FAIL" + ETC.NewLine + ex.ToString()); }
        return false;
    }

    public static bool WR_Analog()
    {
        try
        {
            StreamWriter writeFile = new StreamWriter(PATH_.ANALOG, false, Encoding.UTF8);
            for (int i = 0; i < CAI.Set.Length; i++) writeFile.WriteLine(CAI.Set[i]);
            writeFile.Close();
            return true;
        }
        catch (Exception ex) { MessageBox.Show("WRITE ANALOG DATA FAIL" + ETC.NewLine + ex.ToString()); }
        return false;
    }

    public static void Read_InputLabel()
    {
        try
        {
            if (File.Exists(PATH_.inputLabel))
            {
                int num = 0;
                StreamReader sr = new StreamReader(PATH_.inputLabel, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if (CDI.Cnt <= num) break;
                    string mstr = sr.ReadLine();
                    string[] sSecond = mstr.Split(',');

                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length > 2) CDI.Name[num] = sSecond[1] + " " + sSecond[2]; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length > 3) CDI.Name[num] = sSecond[1] + " " + sSecond[3]; }
                    num++;
                }
                sr.Close();
            }
            else { /*파일없음.*/ }
        }
        catch (Exception ex) { LogWR_.SaveLogException("TEACH_->LoadINPUTNAME", ex); }
    }

    public static void Read_OutputLabel()
    {
        try
        {
            if (File.Exists(PATH_.outputLabel))
            {
                int num = 0;
                StreamReader sr = new StreamReader(PATH_.outputLabel, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if (CDO.Cnt <= num) break;
                    string mStr = sr.ReadLine();
                    string[] sSecond = mStr.Split(',');

                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length > 2) CDO.Name[num] = sSecond[1] + " " + sSecond[2]; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length > 3) CDO.Name[num] = sSecond[1] + " " + sSecond[3]; }
                    num++;
                }
                sr.Close();
            }
            else { /*파일 없음.*/ }
        }
        catch (Exception ex) { LogWR_.SaveLogException("TEACH_->LoadOUTPUTNUAME", ex); }
    }

    public static void Read_InfoIO()
    {
        for (int i = 0; i < CDI.Cnt; i++)
        {
            CDI.Chk[i].ContactB = false;
            CDI.Chk[i].Checked = false;
            CDI.Chk[i].Virtual = false;
        }
        for (int i = 0; i < CDO.Cnt; i++)
        {
            CDO.Chk[i].ContactB = false;
            CDO.Chk[i].Checked = false;
            CDO.Chk[i].Virtual = false;
        }
        //if (!File.Exists(PATH_.InfoINPUT)){
        //    for (int i = 0; i < CNT_.IN; i++){
        //        chkIN[i].ContactB = false;
        //        chkIN[i].Checked = false;
        //        chkIN[i].Virtual = false;
        //    }
        //}
        //else{
        //    string[] iArr = File.ReadAllLines(PATH_.InfoINPUT);
        //    for (short i = 0; i < /*iArr.Length*/CNT_.IN - 1; i++){
        //        string[] subArr = iArr[i].Split(',');
        //        chkIN[i].ContactB = bool.Parse(subArr[0].Trim());
        //        chkIN[i].Checked = bool.Parse(subArr[1]);
        //        chkIN[i].Virtual = bool.Parse(subArr[2]);
        //    }
        //}
        //
        //if (!File.Exists(PATH_.InfoOUTPUT)){
        //    for (int i = 0; i < CNT_.OUT; i++){
        //        chkOUT[i].ContactB = false;
        //        chkOUT[i].Checked = false;
        //        chkOUT[i].Virtual = false;
        //    }
        //}
        //else{
        //    string[] oArr = File.ReadAllLines(PATH_.InfoOUTPUT);
        //    for (short i = 0; i < /*oArr.Length*/CNT_.OUT - 1; i++){
        //        string[] subArr = oArr[i].Split(',');
        //        chkOUT[i].ContactB = bool.Parse(subArr[0].Trim());
        //        chkOUT[i].Checked = bool.Parse(subArr[1]);
        //        chkOUT[i].Virtual = bool.Parse(subArr[2]);
        //    }
        //}
    }

    public static void WR_InfoIO()
    {
        string sIN = ""; string sOUT = "";
        for (short i = 0; i < CDI.Cnt; i++)
        {
            sIN += CDI.Chk[i].ContactB.ToString() + ",";
            sIN += CDI.Chk[i].Checked.ToString() + ",";
            sIN += CDI.Chk[i].Virtual.ToString() + ",";
            sIN += ETC.CrLf;
        }
        Microsoft.VisualBasic.FileIO.FileSystem.WriteAllText(PATH_.InfoINPUT, sIN, false);

        for (short i = 0; i < CDO.Cnt; i++)
        {
            sOUT += CDO.Chk[i].ContactB.ToString() + ",";
            sOUT += CDO.Chk[i].Checked.ToString() + ",";
            sOUT += CDO.Chk[i].Virtual.ToString() + ",";
            sOUT += Microsoft.VisualBasic.Constants.vbCrLf;
        }
        Microsoft.VisualBasic.FileIO.FileSystem.WriteAllText(PATH_.InfoOUTPUT, sOUT, false);
    }
#endregion "RD/WR ANALOG & IO"

#region "RD/WR PARAMETERS"
    public static void Write_Parameter(NumericUpDown nup)
    {
        int value = (int)nup.Value;
        if (nup.Tag.ToString() == "MC" || nup.Tag.ToString() == "mc") WR_MCPara(nup.TabIndex, value);
        else WR_MDLPara(nup.TabIndex, value);
    }
    public static void Write_Parameter(Label lbl)
    {
        double value = double.Parse(lbl.Text);
        if (lbl.Tag.ToString() == "MC" || lbl.Tag.ToString() == "mc") WR_MCPara(lbl.TabIndex, value);
        else WR_MDLPara(lbl.TabIndex, value);
    }
    public static void Write_Parameter(JCS.ToggleSwitch ts)
    {
        int value = ts.Checked ? 1 : 0;
        if (ts.Tag.ToString() == "MC" || ts.Tag.ToString() == "mc") WR_MCPara(ts.TabIndex, value);
        else WR_MDLPara(ts.TabIndex, value);
    }
    public static void Write_Parameter(int nPara, string Para, RadioButton[] rbtn)
    {
        int value = 0;
        for (int i = 0; i < rbtn.Length; i++)
        {
            if (rbtn[i].Checked) value = i;
        }
        if (Para == "MC" || Para == "mc") WR_MCPara(nPara, value);
        else WR_MDLPara(nPara, value);
    }

    public static void Write_MachinePara(int nPara, double dValue) { WR_MCPara(nPara, dValue); }
    public static void Write_ModelPara(int nPara, double dValue) { WR_MDLPara(nPara, dValue); }

    public static void Read_MachineParaLabel()
    {
        try
        {
            if (File.Exists(PATH_.MCName))
            {
                int num = 0;
                StreamReader sr = new StreamReader(PATH_.MCName, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if (CMC.Cnt <= num) break;
                    string mStr = sr.ReadLine();
                    string[] sSecond = mStr.Split(',');

                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length >= 2) CMC.Name[num] = sSecond[1]; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length >= 3) CMC.Name[num] = sSecond[2]; }
                    num++;
                }
                sr.Close();
            }
            else { /*파일 없음.*/}
        }
        catch (Exception exp) { LogWR_.SaveLogException("TEACH_->LoadMCParaNAME", exp); }
    }

    public static void Read_ModelParaLabel()
    {
        try
        {
            if (File.Exists(PATH_.MDName))
            {
                int num = 0;
                StreamReader sr = new StreamReader(PATH_.MDName, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if (CMD.Cnt <= num) break;
                    string mStr = sr.ReadLine();
                    string[] sSecond = mStr.Split(',');

                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length >= 2) CMD.Name[num] = sSecond[1]; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length >= 3) CMD.Name[num] = sSecond[2]; }
                    num++;
                }
                sr.Close();
            }
            else { /*파일 없음.*/}
        }
        catch (Exception exp) { LogWR_.SaveLogException("TEACH_->LoadMDParaNAME", exp); }
    }

    public static void Read_MachinePara()
    {
        if (!File.Exists(PATH_.COMMON)) return;
        for (int i = 0; i < CMC.Cnt; i++) CMC.Is[i] = FILE_.RDDouble(PATH_.COMMON, "PARAMETER", "MCPARA_" + i.ToString(), 0.0);
    }

    public static void RD_SelectMCPara(int iPARA)
    {
        if (!File.Exists(PATH_.COMMON)) return;
        CMC.Is[iPARA] = FILE_.RDDouble(PATH_.COMMON, "PARAMETER", "MCPARA_" + iPARA.ToString(), 0.0);
    }

    public static bool WR_MCPara(int iPARA, double dVALUE)
    {
        if (CMC.Is[iPARA] != dVALUE)
        {
            dOldValue = CMC.Is[iPARA];
            CMC.Is[iPARA] = dVALUE;
            FILE_.WRDouble(PATH_.COMMON, "PARAMETER", "MCPARA_" + iPARA.ToString(), CMC.Is[iPARA]);
            if (!mNotTeachSave) LogWR_.SaveChangeData("(MC_" + iPARA.ToString() + ")" + CMC.Name[iPARA], dOldValue.ToString(), dVALUE.ToString());
            LogWR_.WriteAcsPara();
            return true;
        }
        return false;
    }

    public static void RD_MDLPara()
    {
        if (!File.Exists(sCurrJobName)) return;
        for (int i = 0; i < CMD.Cnt; i++) CMD.Is[i] = FILE_.RDDouble(sCurrJobName, "PARAMETER", "MDLPARA_" + i.ToString(), 0.0);
    }

    public static void RD_SelectMDLPara(int iPARA)
    {
        if (!File.Exists(sCurrJobName)) return;
        CMD.Is[iPARA] = FILE_.RDDouble(sCurrJobName, "PARAMETER", "MDLPARA_" + iPARA.ToString(), 0.0);
    }

    public static bool WR_MDLPara(int iPARA, double dVALUE)
    {
        if (CMD.Is[iPARA] != dVALUE)
        {
            dOldValue = CMD.Is[iPARA];
            CMD.Is[iPARA] = dVALUE;
            FILE_.WRDouble(sCurrJobName, "PARAMETER", "MDLPARA_" + iPARA.ToString(), CMD.Is[iPARA]);
            if (!mNotTeachSave) LogWR_.SaveChangeData("(MD_" + iPARA.ToString() + ")" + CMD.Name[iPARA], dOldValue.ToString(), dVALUE.ToString());
            LogWR_.WriteAcsPara();
            return true;
        }
        return false;
    }

    public static void Write_Parameter(RadioButton[] rbtn)
    {
        int value = 0;
        int index = 0;
        string para = "";
        try
        {
            for (int i = 0; i < rbtn.Length; i++)
            {
                if (rbtn[i].Checked)
                {
                    value = i;
                    para = rbtn[i].Tag.ToString();
                    index = rbtn[i].TabIndex;
                }
            }
            if (para == "" || rbtn.Length < 0) return;
            if (para == "MC" || para == "mc") WR_MCPara(index, value);
            else WR_MDLPara(index, value);
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("Write_Parameter => RadioButton", e);
        }
    }

    public static void Write_Parameter(CheckBox ChkBox)
    {
        string para = ChkBox.Tag.ToString();
        int index = ChkBox.TabIndex;
        int value = ChkBox.Checked ? 1 : 0;
        if (para == "") return;

        if (para == "MC" || para == "mc") WR_MCPara(index, value);
        else WR_MDLPara(index, value);
    }
#endregion "RD/WR PARAMETERS"

#region "RD/WR MOTOR DATA"
    public static void Read_MotorLabel()
    {
        try
        {
            if (File.Exists(PATH_.MTName))
            {
                int num = 0;
                StreamReader sr = new StreamReader(PATH_.MTName, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if (CM.Cnt <= num) break;
                    string mStr = sr.ReadLine();
                    string[] sSecond = mStr.Split(',');

                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length >= 2) CM.Name[num] = sSecond[2] + "(" + sSecond[1] + "/" + sSecond[0] + ")"; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length >= 3) CM.Name[num] = sSecond[2] + "(" + sSecond[1] + "/" + sSecond[0] + ")"; }
                    num++;
                }
                sr.Close();
            }
            else { /*파일 없음.*/}
        }
        catch (Exception EX) { LogWR_.SaveLogException("TEACH_->LoadMTNAME", EX); }
    }

    static void PosCount_Reset()
    {
        for (short i = 0; i < CM.Cnt; i++)
        {
            CM.ComCNT[i] = 0;
            CM.IndCnt[i] = 0;
        }
    }

    public static void Read_PostionLabel()
    {
        try
        {
            if (File.Exists(PATH_.POSName))
            {
                int num = 0;
                int numMT, numPOS = 0;
                PosCount_Reset();
                StreamReader sr = new StreamReader(PATH_.POSName, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if ((CM.Cnt * CM.POS) <= num) break;
                    string mStr = sr.ReadLine();
                    string[] sSecond = mStr.Split(','); //COUNTER,MT NUM, POS NUM, KOR, ENG,...

                    numMT = int.Parse(sSecond[1]);
                    numPOS = int.Parse(sSecond[2]); //0~9 CMD, 10~20 IND, 21 CAL
                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length >= 6) CM.PosName[numMT, numPOS] = sSecond[5]; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length >= 7) CM.PosName[numMT, numPOS] = sSecond[6]; }

                    if (numPOS < 10) { if (sSecond[5] != null && sSecond[5] != "") CM.ComCNT[numMT]++; } //COM'
                    else if (numPOS > 9 && numPOS < 21) { if (sSecond[5] != null && sSecond[5] != "") CM.IndCnt[numMT]++; } //IND'
                    num++;
                }
                sr.Close();
            }
            else { /*파일 없음.*/ }
        }
        catch (Exception ex) { LogWR_.SaveLogException("TEACH_->LoadMTPosNAME", ex); }
    }

    public static stMotorSoftData RD_SoftLimitData(string fn, int m)
    {
        stMotorSoftData ms = CM.SoftData[0];
        CM.SoftData[m].CwSoftLimit = FILE_.RDDouble(fn, "MT_" + m.ToString(), "CwLIMIT", 5000);
        CM.SoftData[m].CcwSoftLimit = FILE_.RDDouble(fn, "MT_" + m.ToString(), "CcwLIMIT", -100);
        CM.SoftData[m].MaxPitch = FILE_.RDDouble(fn, "MT_" + m.ToString(), "MaxPITCH", 100);
        CM.SoftData[m].MinSpd = FILE_.RDDouble(fn, "MT_" + m.ToString(), "MinSPD", 1);
        CM.SoftData[m].MaxSpd = FILE_.RDDouble(fn, "MT_" + m.ToString(), "MaxSPD", 1000);
        CM.SoftData[m].MinAcc = FILE_.RDDouble(fn, "MT_" + m.ToString(), "MinAcc", 1);
        CM.SoftData[m].MaxAcc = FILE_.RDDouble(fn, "MT_" + m.ToString(), "MaxAcc", 10000);
        CM.SoftData[m].MinDec = FILE_.RDDouble(fn, "MT_" + m.ToString(), "MinDec", 1);
        CM.SoftData[m].MaxDec = FILE_.RDDouble(fn, "MT_" + m.ToString(), "MaxDec", 10000);
        CM.SoftData[m].JogLowSpd = FILE_.RDDouble(fn, "MT_" + m.ToString(), "JogLowSPD", 1);
        CM.SoftData[m].JogMiddleSpd = FILE_.RDDouble(fn, "MT_" + m.ToString(), "JogMiddleSPD", 10);
        CM.SoftData[m].JogHighSpd = FILE_.RDDouble(fn, "MT_" + m.ToString(), "JogHighSPD", 100);
        return ms;
    }
    public static stMotorTeachingLimit RD_SoftLimitData(string fn, int m, int p)
    {
        stMotorTeachingLimit ml = CM.TeachingLimit[0, 0];
        CM.TeachingLimit[m, p].PosPLimit = FILE_.RDDouble(fn, "MT_" + m.ToString() + "POS_" + p.ToString(), "PosPLimit", 1000);
        CM.TeachingLimit[m, p].PosNLimit = FILE_.RDDouble(fn, "MT_" + m.ToString() + "POS_" + p.ToString(), "PosNLimit", -1000);
        CM.TeachingLimit[m, p].Enable = FILE_.RDBool(fn, "MT_" + m.ToString() + "POS_" + p.ToString(), "ENABLE", false);
        return ml;
    }

    public static void Read_SoftLimit()
    {
        string fn = PATH_.SOFTLIMIT;
        if (!File.Exists(fn)) return;

        for (int i = 0; i < CM.Cnt; i++)
        {
            RD_SoftLimitData(fn, i);
            for (int j = 0; j < CM.POS; j++)
            {
                RD_SoftLimitData(fn, i, j);
            }
        }
    }

    public static bool WR_SoftLimitData(int m)
    {
        stMotorSoftData oldmd = CM.OldSoftData;
        stMotorSoftData md = CM.SoftData[m];
        string fn = PATH_.SOFTLIMIT;
        bool bRTN = false;

        FILE_.WRDouble(fn, "MT_" + m.ToString(), "CwLIMIT", md.CwSoftLimit);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "CcwLIMIT", md.CcwSoftLimit);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "MaxPITCH", md.MaxPitch);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "MinSPD", md.MinSpd);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "MaxSPD", md.MaxSpd);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "MinAcc", md.MinAcc);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "MaxAcc", md.MaxAcc);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "MinDec", md.MinDec);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "MaxDec", md.MaxDec);

        FILE_.WRDouble(fn, "MT_" + m.ToString(), "JogLowSPD", md.JogLowSpd);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "JogMiddleSPD", md.JogMiddleSpd);
        FILE_.WRDouble(fn, "MT_" + m.ToString(), "JogHighSPD", md.JogHighSpd);

        if (!mNotTeachSave)
        {
            if (oldmd.CwSoftLimit != md.CwSoftLimit)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "CW SoftLimit", oldmd.CwSoftLimit.ToString("0.000"), md.CwSoftLimit.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.CcwSoftLimit != md.CcwSoftLimit)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "CCW SoftLimit", oldmd.CcwSoftLimit.ToString("0.000"), md.CcwSoftLimit.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.MaxPitch != md.MaxPitch)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "MAX Pitch", oldmd.MaxPitch.ToString("0.000"), md.MaxPitch.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.MinSpd != md.MinSpd)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "MIN Speed", oldmd.MinSpd.ToString("0.000"), md.MinSpd.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.MaxSpd != md.MaxSpd)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "MAX Speed", oldmd.MaxSpd.ToString("0.000"), md.MaxSpd.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.MinAcc != md.MinAcc)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "MIN Acc", oldmd.MinAcc.ToString("0.000"), md.MinAcc.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.MaxAcc != md.MaxAcc)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "MAX Acc", oldmd.MaxAcc.ToString("0.000"), md.MaxAcc.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.MinDec != md.MinDec)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "MIN Dec", oldmd.MinDec.ToString("0.000"), md.MinDec.ToString("0.000"));
                bRTN = true;
            }
            if (oldmd.MaxDec != md.MaxDec)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "MAX Dec", oldmd.MaxDec.ToString("0.000"), md.MaxDec.ToString("0.000"));
                bRTN = true;
            }
        }
        return bRTN;
    }

    public static bool WR_TeachingLimit(int m, int p)
    {
        stMotorTeachingLimit oldml = CM.OldTeachingLimit;
        stMotorTeachingLimit ml = CM.TeachingLimit[m, p];
        string fn = PATH_.SOFTLIMIT;
        bool bRTN = false;

        FILE_.WRDouble(fn, "MT_" + m.ToString() + "POS_" + p.ToString(), "PosPLimit", ml.PosPLimit);
        FILE_.WRDouble(fn, "MT_" + m.ToString() + "POS_" + p.ToString(), "PosNLimit", ml.PosNLimit);
        FILE_.WRBool(fn, "MT_" + m.ToString() + "POS_" + p.ToString(), "ENABLE", ml.Enable);

        if (!mNotTeachSave)
        {
            if (oldml.PosPLimit != ml.PosPLimit)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "Pos +Limit", oldml.PosPLimit.ToString("0.000"), ml.PosPLimit.ToString("0.000"));
                bRTN = true;
            }
            if (oldml.PosNLimit != ml.PosNLimit)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "Pos -Limit", oldml.PosNLimit.ToString("0.000"), ml.PosNLimit.ToString("0.000"));
                bRTN = true;
            }
            if (oldml.Enable != ml.Enable)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + "Enable", oldml.Enable.ToString(), ml.Enable.ToString());
                bRTN = true;
            }
        }
        return bRTN;
    }

    public static stMoveInfo RD_MTDATA(int m, int p)
    {
        stMoveInfo mi = CM.DATA[0, 0];
        string fn = PATH_.MTData;
        if (p >= CM.ComPos) fn = sCurrJobName;

        mi.Pos = FILE_.RDDouble(fn, "MOTOR_" + m.ToString(), "POSITION_" + p.ToString(), 0.1);
        mi.Spd = FILE_.RDDouble(fn, "MOTOR_" + m.ToString(), "SPEED_" + p.ToString(), 10);
        mi.Acc = FILE_.RDDouble(fn, "MOTOR_" + m.ToString(), "ACCEL_" + p.ToString(), 1000);
        mi.Dec = FILE_.RDDouble(fn, "MOTOR_" + m.ToString(), "DECCEL_" + p.ToString(), 1000);
        mi.MoveTime = FILE_.RDInt(fn, "MOTOR_" + m.ToString(), "MOVE TIME_" + p.ToString(), 10000);
        mi.rMove = FILE_.RDDouble(fn, "MOTOR_" + m.ToString(), "RELATIVE_" + p.ToString(), 0.0);
        mi.Delay = FILE_.RDInt(fn, "MOTOR_" + m.ToString(), "DELAY_" + p.ToString(), 0);
        return mi;
    }

    public static void RD_MTDATA()
    {
        for (int i = 0; i < CM.Cnt; i++)
        {
            for (int j = 0; j < CM.POS; j++) { CM.DATA[i, j] = RD_MTDATA(i, j); }
        }
    }

    public static void Write_MotorPos(DataGridView g, int mt)
    {
        int num;
        double pos;
        for (int i = 0; i < g.RowCount; i++)
        {
            num = int.Parse(g[0, i].Value.ToString());
            pos = double.Parse(g[2, i].Value.ToString());
            SaveMotorPos(mt, num, pos);
        }
    }

    public static void Write_MotorPos(DataGridView g, int[] mt)
    {
        int num;
        double[] pos = new double[mt.Length];
        for (int i = 0; i < g.RowCount; i++)
        {
            for (int j = 0; j < mt.Length; j++)
            {
                num = int.Parse(g[0, i].Value.ToString());
                pos[j] = double.Parse(g[2 + j, i].Value.ToString());
                SaveMotorPos(mt[j], num, pos[j]);
            }
        }
    }

    public static void SaveMotorPos(int mt, int index, double pos)
    {
        CM.OLD = CM.DATA[mt, index];
        CM.DATA[mt, index].Pos = pos;
        CM.SAVE = CM.DATA[mt, index];
        WR_MTDATA(mt, index);
    }

    public static bool WR_MTDATA(int m, int p)
    {
        stMoveInfo oldmi = CM.OLD;
        stMoveInfo mi = CM.DATA[m, p];
        string fn = PATH_.MTData;
        bool bRTN = false;
        if (p >= CM.ComPos) fn = sCurrJobName;

        FILE_.WRDouble(fn, "MOTOR_" + m.ToString(), "POSITION_" + p.ToString(), mi.Pos);
        FILE_.WRDouble(fn, "MOTOR_" + m.ToString(), "SPEED_" + p.ToString(), mi.Spd);
        FILE_.WRDouble(fn, "MOTOR_" + m.ToString(), "ACCEL_" + p.ToString(), mi.Acc);
        FILE_.WRDouble(fn, "MOTOR_" + m.ToString(), "DECCEL_" + p.ToString(), mi.Dec);
        FILE_.WRInt(fn, "MOTOR_" + m.ToString(), "MOVE TIME_" + p.ToString(), mi.MoveTime);
        FILE_.WRDouble(fn, "MOTOR_" + m.ToString(), "RELATIVE_" + p.ToString(), mi.rMove);
        FILE_.WRInt(fn, "MOTOR_" + m.ToString(), "DELAY_" + p.ToString(), mi.Delay);

        mTeachChanged = true;
        if (!mNotTeachSave)
        {
            if (oldmi.Pos != mi.Pos)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + CM.PosName[m, p] + " Postion", oldmi.Pos.ToString("0.000"), mi.Pos.ToString("0.000"));
                bRTN = true;
            }
            if (oldmi.Spd != mi.Spd)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + CM.PosName[m, p] + " Speed", oldmi.Spd.ToString("0.000"), mi.Spd.ToString("0.000"));
                bRTN = true;
            }
            if (oldmi.Acc != mi.Acc)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + CM.PosName[m, p] + " Acc", oldmi.Acc.ToString("0.0"), mi.Acc.ToString("0.0"));
                bRTN = true;
            }
            if (oldmi.Dec != mi.Dec)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + CM.PosName[m, p] + " Dec", oldmi.Dec.ToString("0.0"), mi.Dec.ToString("0.0"));
                bRTN = true;
            }
            if (oldmi.MoveTime != mi.MoveTime)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + CM.PosName[m, p] + " MoveTime", oldmi.MoveTime.ToString("0"), mi.MoveTime.ToString("0"));
                bRTN = true;
            }
            if (oldmi.Delay != mi.Delay)
            {
                LogWR_.SaveChangeData(CM.Name[m] + "-" + CM.PosName[m, p] + " Delay", oldmi.Delay.ToString("0"), mi.Delay.ToString("0"));
                bRTN = true;
            }
        }
        return bRTN;
    }
#endregion "RD/WR MOTOR DATA"

#region "RD ERROR LIST"
    public static void LabelDEFINE_MOTION_ERR()
    {
        CE.eMTEnd = CM.Cnt * CE.eMTGap;
        string[] sMT = { "CW LIMIT", "CCW LIMIT", "NOT HOME", "SERVO. CMD/ACT DEFERENCE",
                           "NOT STOP", "MOVING TIME OVER", "NOT SERVO ON", "SERVO ALARM", "MOVING", "INITIALIZE FAIL"};

        for (int m = 0; m < CE.eMTEnd; m++)
        {
            int MtNUM = (m - CE.eMTBegin) / 10;
            int ErrNUM = (m - CE.eMTBegin) % 10;
            string s = CM.Name[MtNUM];
            s = "[" + s + "] " + sMT[ErrNUM] + " ERROR";
            CE.Name[m] = s;
        }

        for (int e = 0; e < CE.Cnt; e++)
        {
            if (e >= CE.eErrBegin) CE.Name[e] = FILE_.RDString(PATH_.ErrDEFINE, "ERROR DEFINE", "NAME_" + e.ToString(), "");
            
            
            CE.ErrINFO[e].enRec = FILE_.RDBool(PATH_.ErrDEFINE, "ERROR DEFINE", "EN_" + e.ToString(), false);
            CE.ErrINFO[e].kind = FILE_.RDInt(PATH_.ErrDEFINE, "ERROR DEFINE", "KINK_" + e.ToString(), 0);
            int rstLevel = FILE_.RDInt(PATH_.ErrDEFINE, "ERROR DEFINE", "LEVEL_" + e.ToString(), 0);
            CE.ErrINFO[e].rstLevel = (eLogLevel)rstLevel;

            CE.NameKr[e] = CE.Name[e];
            CE.NameEn[e] = CE.Name[e];
        }
    } //모션 에러 리스트

    public static void Read_ErrorLabel()
    {
        try
        {
            if (File.Exists(PATH_.SystemError))
            {
                int num = 0;
                StreamReader sr = new StreamReader(PATH_.SystemError, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if (CE.Cnt <= num) break;
                    string mSTR = sr.ReadLine();
                    string[] sSecond = mSTR.Split(',');

                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length >= 2) CE.Name[num + CE.eErrBegin] = sSecond[1]; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length >= 3) CE.Name[num + CE.eErrBegin] = sSecond[2]; }

                    CE.NameKr[num + CE.eErrBegin] = sSecond[1];
                    CE.NameEn[num + CE.eErrBegin] = sSecond[2];
                    num++;
                }
                sr.Close();
            }
            else { /* 파일없음 */ }
        }
        catch (Exception ex) { MessageBox.Show("RD_SYSTEM_ERROR FAIL" + ETC.NewLine + ex.ToString()); }
    }

    public static void Read_InterlockErrorLabel()
    {
        try
        {
            if (File.Exists(PATH_.InterlockError))
            {
                int num = 0;
                StreamReader sr = new StreamReader(PATH_.InterlockError, Encoding.GetEncoding("euc-kr"));
                while (sr.Peek() != -1)
                {
                    if (CE.Cnt <= num) break;
                    string mSTR = sr.ReadLine();
                    string[] sSecond = mSTR.Split(',');

                    if (MCLanguage == (int)eLanguage.Korea) { if (sSecond.Length >= 2) CE.Name[num + CE.eEMSBegin] = sSecond[1]; }
                    else if (MCLanguage == (int)eLanguage.English) { if (sSecond.Length >= 3) CE.Name[num + CE.eEMSBegin] = sSecond[2]; }

                    CE.NameKr[num + CE.eEMSBegin] = sSecond[1];
                    CE.NameEn[num + CE.eEMSBegin] = sSecond[2];
                    num++;
                }
                sr.Close();
            }
            else { /* 파일없음 */}
        }
        catch (Exception ex) { MessageBox.Show("RD_INTERLOCK_ERROR FAIL" + ETC.NewLine + ex.ToString()); }
    }
#endregion "RD ERROR LIST"

#region "WARNING LIST"
    public static void Read_WarningLabel()
    {
        string mSTR;
        string mLabel;
        short n;
        try
        {
            StreamReader sr = new StreamReader(PATH_.WarningName, Encoding.GetEncoding("euc-kr"));
            while (sr.Peek() != -1)
            {
                mSTR = sr.ReadLine();
                if (mSTR.Length > 1)
                {
                    string[] sARR = mSTR.Split(',');
                    mLabel = string.Empty;
                    if (sARR.Length >= 2)
                    {
                        n = Convert.ToInt16(sARR[0]);
                        string[] sLabel = sARR[1].Split('/');
                        for (int i = 0; i < sLabel.Length; i++)
                        {
                            mLabel += sLabel[i];
                            if (i < sLabel.Length - 1) mLabel += ETC./*NewLine*/CrLf;
                        }
                        CW.ConfirmUser[n].msg = mLabel;
                    }
                }
            }
            sr.Close();
        }
        catch (Exception ex) { MessageBox.Show("READ_MD_PARA_LABEL FAIL" + ETC.NewLine + ex.ToString()); }
    }
#endregion "WARNING LIST"

#region >> 다이싱 데이타
    public static void Read_DicingData()
    {
        string fn = sCurrProcessName + "_DICING.TXT";
        int nBOOL;
        DICING_.GroupCnt = FILE_.RDInt(fn, "DICING", "GROUP_COUNT", 0);
        DICING_.ChannelCnt = FILE_.RDInt(fn, "DICING", "CHANNEL_COUNT", 0);

        for (int i = 0; i < DICING_.cntGroup; i++)
        {
            DICING_.SkipGroup[i] = Convert.ToBoolean(FILE_.RDString(fn, "DICING", "GROUP_SKIP_" + i.ToString(), "false"));
        }
        for (int i = 0; i < DICING_.cntCh; i++)
        {
            DICING_.Saw[i].Z1_RPM = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_Z1 SPINDLE RPM", 0.0);
            DICING_.Saw[i].Z2_RPM = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_Z2 SPINDLE RPM", 0.0);
            DICING_.Saw[i].SkipFirst = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_FIRST CUT LINE SKIP", 0);
            DICING_.Saw[i].SkipLast = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_LAST CUT LINE SKIP", 0);
            nBOOL = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_ALL_SKIP", 0);
            DICING_.Saw[i].AllSkip = nBOOL == 0 ? false : true;

            DICING_.Saw[i].AddFirst = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_FIRST CUT LINE ADD", 0);
            DICING_.Saw[i].AddLast = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_LAST CUT LINE ADD", 0);

            DICING_.Saw[i].Mode = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING MODE", 0);
            DICING_.Saw[i].Dir = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING DIR", 0);
            DICING_.Saw[i].Speed = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING Z SPEED", 0.0);
            DICING_.Saw[i].Pitch = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING PITCH", 0.0);
            DICING_.Saw[i].CuttingLine = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING PITCH LINE", 0);
            DICING_.Saw[i].AlingJump = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_ALIGN_JUMP", 0);
            DICING_.Saw[i].Ditance = FILE_.RDDouble(fn, "DICING", "CHANEL " + i.ToString() + "_DISTANCE", 0.0);
            DICING_.Saw[i].Total = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_TOTAL COUNT", 0);

            nBOOL = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_MUTI_CUT_MODE", 0);
            DICING_.Saw[i].MutiCutMode = nBOOL == 0 ? false : true;
            DICING_.Saw[i].SecondCuttingPitch = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING SECOND PITCH", 0.0);
            DICING_.Saw[i].SecondCuttingLine = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING SCECOND PITCH LINE", 0);

            DICING_.Saw[i].InspectionLine = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CUTTING LINE_INSPECTION", 0);
            DICING_.Saw[i].KerfLineViewPitch = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_KERF_MEASURE_PITCH", 0.0);

            DICING_.Saw[i].ManualDownIndexZ1 = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_Z1 MANAUL BLADE DOWN INDEX", 0);
            DICING_.Saw[i].ManualDownIndexZ2 = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_Z2 MANAUL BLADE DOWN INDEX", 0);
            DICING_.Saw[i].ManualDownPitchZ1 = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_Z1 MANAUL BLADE DOWN PITCH", 0);
            DICING_.Saw[i].ManualDownPitchZ2 = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_Z2 MANAUL BLADE DOWN PITCH", 0);

            DICING_.Saw[i].YOffset1 = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_VISION Yoffset", 0.0);
            DICING_.Saw[i].YOffset2 = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_VISION Yoffset2", 0.0);

            DICING_.Saw[i].YIndexOffset1 = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_VISION Y2offset", 0.0);
            DICING_.Saw[i].YIndexOffset2 = FILE_.RDDouble(fn, "DICING", "CHANNEL " + i.ToString() + "_VISION Y2offset2", 0.0);

            DICING_.Saw[i].CenterAlignCount = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CENTER ALIGN COUNT", 0);
            DICING_.Saw[i].CenterAlignIndex[0] = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CENTER INDEX 1", 0);
            DICING_.Saw[i].CenterAlignIndex[1] = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CENTER INDEX 2", 0);
            DICING_.Saw[i].CenterAlignIndex[2] = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CENTER INDEX 3", 0);
            DICING_.Saw[i].CenterAlignIndex[3] = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CENTER INDEX 4", 0);
            DICING_.Saw[i].CenterAlignIndex[4] = FILE_.RDInt(fn, "DICING", "CHANNEL " + i.ToString() + "_CENTER INDEX 5", 0);
        }
    }
    public static int GetDicingTotalCount()
    {
        int idx = 0;
        for (int i = 0; i < DICING_.GroupCnt + 1; i++)
        {
            for (int j = 0; j < DICING_.ChannelCnt + 1; j++)
            {
                idx += DICING_.Saw[j].Total;
            }
        }
        return idx;
    }

    public static void Write_DicingGroup()
    {
        string fn = sCurrProcessName + "_DICING.TXT";

        FILE_.WRInt(fn, "DICING", "GROUP_COUNT", DICING_.GroupCnt);
    }
    public static void Write_DicingChanal()
    {
        string fn = sCurrProcessName + "_DICING.TXT";
        FILE_.WRInt(fn, "DICING", "CHANNEL_COUNT", DICING_.ChannelCnt);
    }
    public static void Wrtie_DicingSkipGroup(int idx)
    {
        string fn = sCurrProcessName + "_DICING.TXT";
        bool oldskipcurgroup = DICING_.OldSkipGroup;
        bool dp = DICING_.SkipGroup[idx];
        FILE_.WRString(fn, "DICING", "GROUP_SKIP_" + idx.ToString(), DICING_.SkipGroup[idx].ToString());
        if (dp != oldskipcurgroup)
        {
            LogWR_.SaveChangeData("(DicingRecipe)SkipGripIndex" + (idx + 1).ToString(), oldskipcurgroup.ToString(), dp.ToString());
        }
    }
    public static void Write_DicingData(int nCH)
    {
        string fn = sCurrProcessName + "_DICING.TXT";
        stInfoDicing olddata = DICING_.OldSaw;
        stInfoDicing dp = DICING_.Saw[nCH];

        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_Z1 SPINDLE RPM", DICING_.Saw[nCH].Z1_RPM);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_Z2 SPINDLE RPM", DICING_.Saw[nCH].Z2_RPM);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_FIRST CUT LINE SKIP", DICING_.Saw[nCH].SkipFirst);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_LAST CUT LINE SKIP", DICING_.Saw[nCH].SkipLast);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_ALL_SKIP", DICING_.Saw[nCH].AllSkip == true ? 1 : 0);

        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_FIRST CUT LINE ADD", DICING_.Saw[nCH].AddFirst);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_LAST CUT LINE ADD", DICING_.Saw[nCH].AddLast);

        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING MODE", DICING_.Saw[nCH].Mode);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING DIR", DICING_.Saw[nCH].Dir);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING Z SPEED", DICING_.Saw[nCH].Speed);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING PITCH", DICING_.Saw[nCH].Pitch);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING PITCH LINE", DICING_.Saw[nCH].CuttingLine);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_ALIGN_JUMP", DICING_.Saw[nCH].AlingJump);
        FILE_.WRDouble(fn, "DICING", "CHANEL " + nCH.ToString() + "_DISTANCE", DICING_.Saw[nCH].Ditance);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_TOTAL COUNT", DICING_.Saw[nCH].Total);

        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_MUTI_CUT_MODE", DICING_.Saw[nCH].MutiCutMode == true ? 1 : 0);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING SECOND PITCH", DICING_.Saw[nCH].SecondCuttingPitch);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING SCECOND PITCH LINE", DICING_.Saw[nCH].SecondCuttingLine);

        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CUTTING LINE_INSPECTION", DICING_.Saw[nCH].InspectionLine);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_KERF_MEASURE_PITCH", DICING_.Saw[nCH].KerfLineViewPitch);

        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_Z1 MANAUL BLADE DOWN INDEX", DICING_.Saw[nCH].ManualDownIndexZ1);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_Z2 MANAUL BLADE DOWN INDEX", DICING_.Saw[nCH].ManualDownIndexZ2);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_Z1 MANAUL BLADE DOWN PITCH", DICING_.Saw[nCH].ManualDownPitchZ1);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_Z2 MANAUL BLADE DOWN PITCH", DICING_.Saw[nCH].ManualDownPitchZ2);

        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_VISION Yoffset", DICING_.Saw[nCH].YOffset1);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_VISION Yoffset2", DICING_.Saw[nCH].YOffset2);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_VISION Y2offset", DICING_.Saw[nCH].YIndexOffset1);
        FILE_.WRDouble(fn, "DICING", "CHANNEL " + nCH.ToString() + "_VISION Y2offset2", DICING_.Saw[nCH].YIndexOffset2);

        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CENTER ALIGN COUNT", DICING_.Saw[nCH].CenterAlignCount);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CENTER INDEX 1", DICING_.Saw[nCH].CenterAlignIndex[0]);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CENTER INDEX 2", DICING_.Saw[nCH].CenterAlignIndex[1]);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CENTER INDEX 3", DICING_.Saw[nCH].CenterAlignIndex[2]);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CENTER INDEX 4", DICING_.Saw[nCH].CenterAlignIndex[3]);
        FILE_.WRInt(fn, "DICING", "CHANNEL " + nCH.ToString() + "_CENTER INDEX 5", DICING_.Saw[nCH].CenterAlignIndex[4]);

        if (dp.Z1_RPM != olddata.Z1_RPM)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")Z1 RPM", olddata.Z1_RPM.ToString(), dp.Z1_RPM.ToString());
        }
        if (dp.Z2_RPM != olddata.Z2_RPM)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")Z2 RPM", olddata.Z2_RPM.ToString(), dp.Z2_RPM.ToString());
        }
        if (dp.SkipFirst != olddata.SkipFirst)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")FirstLineSkip", olddata.SkipFirst.ToString(), dp.SkipFirst.ToString());
        }
        if (dp.SkipLast != olddata.SkipLast)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")LastLineSkip", olddata.SkipLast.ToString(), dp.SkipLast.ToString());
        }
        if (dp.AllSkip != olddata.AllSkip)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")ChannelAllSkip", olddata.AllSkip.ToString(), dp.AllSkip.ToString());
        }

        if (dp.AddFirst != olddata.AddFirst)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")FirstLineAdd", olddata.AddFirst.ToString(), dp.AddFirst.ToString());
        }
        if (dp.AddLast != olddata.AddLast)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")LastLineAdd", olddata.AddLast.ToString(), dp.AddLast.ToString());
        }

        if (dp.Mode != olddata.Mode)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CuttingMode", olddata.Mode.ToString(), dp.Mode.ToString());
        }
        if (dp.Dir != olddata.Dir)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CutingDir", olddata.Dir.ToString(), dp.Dir.ToString());
        }
        if (dp.Speed != olddata.Speed)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CuttingXSpeed", olddata.Speed.ToString(), dp.Speed.ToString());
        }
        if (dp.Pitch != olddata.Pitch)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CuttingPitch", olddata.Pitch.ToString(), dp.Pitch.ToString());
        }
        if (dp.CuttingLine != olddata.CuttingLine)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CutingPitchLine", olddata.CuttingLine.ToString(), dp.CuttingLine.ToString());
        }
        if (dp.AlingJump != olddata.AlingJump)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")AlignJump", olddata.AlingJump.ToString(), dp.AlingJump.ToString());
        }
        if (dp.Ditance != olddata.Ditance)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CuttingXDistance", olddata.Ditance.ToString(), dp.Ditance.ToString());
        }
        if (dp.Total != olddata.Total)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")TotalCutCount", olddata.Total.ToString(), dp.Total.ToString());
        }

        if (dp.MutiCutMode != olddata.MutiCutMode)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")Muti cut mode", olddata.MutiCutMode.ToString(), dp.MutiCutMode.ToString());
        }
        if (dp.SecondCuttingPitch != olddata.SecondCuttingPitch)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CuttingSecondPitch", olddata.SecondCuttingPitch.ToString(), dp.SecondCuttingPitch.ToString());
        }
        if (dp.SecondCuttingLine != olddata.SecondCuttingLine)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")CutingSecondPitchLine", olddata.SecondCuttingLine.ToString(), dp.SecondCuttingLine.ToString());
        }

        if (dp.InspectionLine != olddata.InspectionLine)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")InspedctionCuttingLine", olddata.InspectionLine.ToString(), dp.InspectionLine.ToString());
        }
        if (dp.KerfLineViewPitch != olddata.KerfLineViewPitch)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")KerfMeasurePitch", olddata.KerfLineViewPitch.ToString(), dp.KerfLineViewPitch.ToString());
        }

        if (dp.ManualDownIndexZ1 != olddata.ManualDownIndexZ1)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")Z1 ManualDownIndex", olddata.ManualDownIndexZ1.ToString(), dp.ManualDownIndexZ1.ToString());
        }
        if (dp.ManualDownIndexZ2 != olddata.ManualDownIndexZ2)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")Z2 ManualDownIndex", olddata.ManualDownIndexZ2.ToString(), dp.ManualDownIndexZ2.ToString());
        }
        if (dp.ManualDownPitchZ1 != olddata.ManualDownPitchZ1)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")Z1 ManualDownPitch", olddata.ManualDownPitchZ1.ToString(), dp.ManualDownPitchZ1.ToString());
        }
        if (dp.ManualDownPitchZ2 != olddata.ManualDownPitchZ2)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")Z2 ManualDownPitch", olddata.ManualDownPitchZ2.ToString(), dp.ManualDownPitchZ2.ToString());
        }

        if (dp.YOffset1 != olddata.YOffset1)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")VisionStage1AlignMarkYDirSheetOffsetPitch", olddata.YOffset1.ToString(), dp.YOffset1.ToString());
        }
        if (dp.YOffset2 != olddata.YOffset2)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")VisionStage2AlignMarkYDirSheetOffsetPitch", olddata.YOffset2.ToString(), dp.YOffset2.ToString());
        }
        if (dp.YIndexOffset1 != olddata.YIndexOffset1)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")VisionStage1CutYLineIndexOffsetPitch", olddata.YIndexOffset1.ToString(), dp.YIndexOffset1.ToString());
        }
        if (dp.YIndexOffset2 != olddata.YIndexOffset2)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ")VisionStage2CutYLineIndexOffsetPitch", olddata.YIndexOffset2.ToString(), dp.YIndexOffset2.ToString());
        }

        if (dp.CenterAlignCount != olddata.CenterAlignCount)
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ") Center Align Count", olddata.CenterAlignCount.ToString(), dp.CenterAlignCount.ToString());
        }
        if (dp.CenterAlignIndex[0] != olddata.CenterAlignIndex[0])
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ") Center Align Index 1", olddata.CenterAlignIndex[0].ToString(), dp.CenterAlignIndex[0].ToString());
        }
        if (dp.CenterAlignIndex[1] != olddata.CenterAlignIndex[1])
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ") Center Align Index 2", olddata.CenterAlignIndex[1].ToString(), dp.CenterAlignIndex[1].ToString());
        }
        if (dp.CenterAlignIndex[2] != olddata.CenterAlignIndex[2])
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ") Center Align Index 3", olddata.CenterAlignIndex[2].ToString(), dp.CenterAlignIndex[2].ToString());
        }
        if (dp.CenterAlignIndex[3] != olddata.CenterAlignIndex[3])
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ") Center Align Index 4", olddata.CenterAlignIndex[3].ToString(), dp.CenterAlignIndex[3].ToString());
        }
        if (dp.CenterAlignIndex[4] != olddata.CenterAlignIndex[4])
        {
            LogWR_.SaveChangeData("(DicingRecip Ch" + (nCH + 1).ToString() + ") Center Align Index 5", olddata.CenterAlignIndex[4].ToString(), dp.CenterAlignIndex[4].ToString());
        }

        LogWR_.WriteAcsPara();
    }

    public static void Read_SawingAlign()
    {
        string fn = sCurrProcessName + "_DICING_ALIGN_POSITION.TXT";
        for (int nStage = 0; nStage < DICING_.cntStage; nStage++)
        {
            for (int g = 0; g < /*DICING_.GroupCnt + 1*/DICING_.cntGroup; g++)
            {
                for (int ch = 0; ch < /*DICING_.ChannelCnt + 1*/DICING_.cntCh; ch++)
                {
                    for (int z = 0; z < 2; z++)
                    {
                        DICING_.Pos[nStage, g, ch].X[z] = FILE_.RDDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_X POSITION " + z.ToString(), 0.0);
                        DICING_.Pos[nStage, g, ch].Y[z] = FILE_.RDDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_Y POSITION " + z.ToString(), 0.0);
                        DICING_.Pos[nStage, g, ch].Z[z] = FILE_.RDDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_Z POSITION " + z.ToString(), 0.0);
                        DICING_.Pos[nStage, g, ch].T[z] = FILE_.RDDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_TH POSITION " + z.ToString(), 0.0);
                    }
                }
            }
        }
    }

    public static bool WriteSwingPostion(int nZ, double XPos, double YPos, double ZPos, double TPos, ref string sMessage)
    {
        string fn = sCurrProcessName + "_DICING_ALIGN_POSITION.TXT";
        string sLogMessage;
        sMessage = "";
        if (nZ == 1)
        {
            double dInterlockPitch = DICING_.Saw[DICING_.curCh].Ditance / 2;
            double dRearPPos = DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].X[0] + dInterlockPitch;
            double dRearMPos = DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].X[0] - dInterlockPitch;
            double dRearSetPos = XPos;
            if ((dRearPPos > dRearSetPos) && (dRearMPos < dRearSetPos))
            {
                sMessage = "1/2 POINT X POSITION CHECK NOT SAVE" + ETC.NewLine + "LOCATION CHECK";
                return false;
            }
        } // 1point(0)는 비교 안함  2point(1)에서 1point와 값 동일 하면 에러 

        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + DICING_.curStage.ToString() + "GROUP " + DICING_.curGroup.ToString() + " CHANNEL " + DICING_.curCh.ToString() + "_X POSITION " + nZ.ToString(), XPos);
        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + DICING_.curStage.ToString() + "GROUP " + DICING_.curGroup.ToString() + " CHANNEL " + DICING_.curCh.ToString() + "_Y POSITION " + nZ.ToString(), YPos);
        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + DICING_.curStage.ToString() + "GROUP " + DICING_.curGroup.ToString() + " CHANNEL " + DICING_.curCh.ToString() + "_Z POSITION " + nZ.ToString(), ZPos);
        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + DICING_.curStage.ToString() + "GROUP " + DICING_.curGroup.ToString() + " CHANNEL " + DICING_.curCh.ToString() + "_TH POSITION " + nZ.ToString(), TPos);

        if (DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].X[nZ] != XPos)
        {
            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
            if (nZ == 0) sLogMessage += " FIRST MARK POSTION X";
            else sLogMessage += " SENCOND MARK POSITION X";
            LogWR_.SaveChangeData(sLogMessage, DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].X[nZ].ToString(), XPos.ToString());

        }
        if (DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Y[nZ] != YPos)
        {
            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
            if (nZ == 0) sLogMessage += " FIRST MARK POSTION Y";
            else sLogMessage += " SENCOND MARK POSITION Y";
            LogWR_.SaveChangeData(sLogMessage, DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Y[nZ].ToString(), YPos.ToString());

        }
        if (DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Z[nZ] != ZPos)
        {
            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
            if (nZ == 0) sLogMessage += " FIRST MARK POSTION Z";
            else sLogMessage += " SENCOND MARK POSITION Z";
            LogWR_.SaveChangeData(sLogMessage, DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Z[nZ].ToString(), ZPos.ToString());

        }
        if (DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].T[nZ] != TPos)
        {
            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
            if (nZ == 0) sLogMessage += " FIRST MARK POSTION T";
            else sLogMessage += " SENCOND MARK POSITION T";
            LogWR_.SaveChangeData(sLogMessage, DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].T[nZ].ToString(), TPos.ToString());

        }
        DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].X[nZ] = XPos;
        DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Y[nZ] = YPos;
        DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Z[nZ] = ZPos;
        DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].T[nZ] = TPos;
        return true;
    }

    public static void Write_SwingAlign()
    {
        string fn = sCurrProcessName + "_DICING_ALIGN_POSITION.TXT";
        stInfoDisingPos oldpos = DICING_.OldPos;
        stInfoDisingPos dp = DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh];
        string sLogMessage;

        for (int nStage = 0; nStage < DICING_.cntStage; nStage++)
        {
            for (int g = 0; g < DICING_.GroupCnt + 1; g++)
            {
                for (int ch = 0; ch < DICING_.ChannelCnt + 1; ch++)
                {
                    for (int z = 0; z < 2; z++)
                    {
                        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_X POSITION " + z.ToString(), DICING_.Pos[nStage, g, ch].X[z]);
                        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_Y POSITION " + z.ToString(), DICING_.Pos[nStage, g, ch].Y[z]);
                        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_Z POSITION " + z.ToString(), DICING_.Pos[nStage, g, ch].Z[z]);
                        FILE_.WRDouble(fn, "DICINGPOSITION", "STAGE " + nStage.ToString() + "GROUP " + g.ToString() + " CHANNEL " + ch.ToString() + "_TH POSITION " + z.ToString(), DICING_.Pos[nStage, g, ch].T[z]);

                        if (dp.X[z] != oldpos.X[z])
                        {
                            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
                            if (z == 0) sLogMessage += " FIRST MARK POSTION";
                            else sLogMessage += " SENCOND MARK POSITION";
                            LogWR_.SaveChangeData(sLogMessage, oldpos.X[z].ToString(), dp.X[z].ToString());
                        }
                        if (dp.Y[z] != oldpos.Y[z])
                        {
                            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
                            if (z == 0) sLogMessage += " FIRST MARK POSTION";
                            else sLogMessage += " SENCOND MARK POSITION";
                            LogWR_.SaveChangeData(sLogMessage, oldpos.Y[z].ToString(), dp.Y[z].ToString());
                        }
                        if (dp.Z[z] != oldpos.Z[z])
                        {
                            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
                            if (z == 0) sLogMessage += " FIRST MARK POSTION";
                            else sLogMessage += " SENCOND MARK POSITION";
                            LogWR_.SaveChangeData(sLogMessage, oldpos.Z[z].ToString(), dp.Z[z].ToString());
                        }
                        if (dp.T[z] != oldpos.T[z])
                        {
                            sLogMessage = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
                            if (z == 0) sLogMessage += " FIRST MARK POSTION";
                            else sLogMessage += " SENCOND MARK POSITION";
                            LogWR_.SaveChangeData(sLogMessage, oldpos.T[z].ToString(), dp.T[z].ToString());
                        }
                    }
                }
            }
        }
    }
#endregion

#region 블레이드
    static void IniBlade()
    {
        BLADE_.CntList = 0;
        BLADE_.List = new stInfoBlade[999];
    }
    public static void Read_BladeLabel()
    {
        try
        {
            if (File.Exists(PATH_.InfoBlade))
            {
                IniBlade();
                string[] sFirst = File.ReadAllLines(PATH_.InfoBlade);
                for (int i = 0; i < sFirst.Length; i++)
                {
                    string[] sSecond = sFirst[i].Split(',');
                    try
                    {
                        BLADE_.List[i].Spec = sSecond[0];
                        BLADE_.List[i].Type = sSecond[1] == "HUB" ? 0 : 1;
                        BLADE_.List[i].OD = Convert.ToDouble(sSecond[2]);
                        BLADE_.List[i].Thickness = Convert.ToDouble(sSecond[3]);
                        BLADE_.List[i].TotalCount = (int)(Convert.ToDouble(sSecond[4]));
                        BLADE_.List[i].TotalLength = Convert.ToDouble(sSecond[5]);
                        BLADE_.List[i].Exposure = Convert.ToDouble(sSecond[6]);
                    }
                    catch (Exception read) { LogWR_.SaveLogException("TEACH_->Read_BladeLabel(Read Fail)", read); }
                    BLADE_.CntList++;
                }
            }
            else MessageBox.Show("BLADE INFO READING FAIL!");
        }
        catch (Exception e) { LogWR_.SaveLogException("TEACH_->Read_BladeLabel", e); }
    }
    public static void Read_Blade()
    {
        string fn = sCurrProcessName + "_BLADE.TXT";
        for (int i = 0; i < 2; i++)
        {
            BLADE_.Data[i].Spec = FILE_.RDString(fn, "BLADE", "SPEC_" + i.ToString(), "");
            BLADE_.Data[i].Type = FILE_.RDInt(fn, "BLADE", "TYPE_" + i.ToString(), 0);
            BLADE_.Data[i].OD = FILE_.RDDouble(fn, "BLADE", "OD_" + i.ToString(), 0.0);
            BLADE_.Data[i].Thickness = FILE_.RDDouble(fn, "BLADE", "THICKNESS_" + i.ToString(), 0.0);
            BLADE_.Data[i].TotalCount = FILE_.RDInt(fn, "BLADE", "TOTALCOUNT_" + i.ToString(), 0);
            BLADE_.Data[i].TotalLength = FILE_.RDDouble(fn, "BLADE", "TOTALLENGTH_" + i.ToString(), 0.0);
            BLADE_.Data[i].Exposure = FILE_.RDDouble(fn, "BLADE", "EXPOSURE_" + i.ToString(), 0.0);

            BLADE_.Data[i].CurCount = FILE_.RDInt(fn, "BLADE", "CURRENTCOUNT_" + i.ToString(), 0);
            BLADE_.Data[i].CurLength = FILE_.RDDouble(fn, "BLADE", "CURRENTLENGTH_" + i.ToString(), 0.0);
            BLADE_.Data[i].CurExposure = FILE_.RDDouble(fn, "BLADE", "CURRENTEXPOSURE_" + i.ToString(), 0.0);

            BLADE_.Data[i].Barcode = FILE_.RDString(fn, "BLADE", "BARCODE_" + i.ToString(), "");
        }
    }

    public static bool Write_NewBlade(string spec, string sInfoBladePara)
    {
        StreamWriter sw = new StreamWriter(PATH_.InfoBlade, true);
        try
        {
            sw.Write(sInfoBladePara);
            sw.Write(ETC.CrLf);
            sw.Close();
            LogWR_.SaveChangeData("(NEW BLADE DATE SAVE ID " + spec + ")Data", "", sInfoBladePara, false);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("ADD NEW BLADE SAVE FAIL", e);
            MessageBox.Show("Save Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }
    public static bool Write_BladeParaChange(string spec, string sInfoBladePara)
    {
        StreamReader sr = new StreamReader(PATH_.InfoBlade, Encoding.GetEncoding("euc-kr"));
        int iCnt = 0;
        string[] strBackUp = new string[999];
        string[] sTemp = sInfoBladePara.Split(',');
        string OldInfoBlade = "";
        try
        {
            while (sr.Peek() != -1)
            {
                string mStr = sr.ReadLine();
                string[] sSub = mStr.Split(',');
                if (sTemp[0] == sSub[0]) OldInfoBlade = mStr;
                if (sTemp[0] == sSub[0]) strBackUp[iCnt] = sInfoBladePara;
                else strBackUp[iCnt] = mStr;
                iCnt++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("BLADE PARAMETER CHANGE READING FAIL", e);
            MessageBox.Show("Change Reading Fail" + ETC.CrLf + e.ToString());
            sr.Close();
            return false;
        }
        StreamWriter sw = new StreamWriter(PATH_.InfoBlade);
        try
        {
            for (int i = 0; i < iCnt; i++)
            {
                sw.WriteLine(strBackUp[i]);
            }
            sw.Close();
            LogWR_.SaveChangeData("(BLADE DATE CHANGE ID " + spec + ")OldData", OldInfoBlade, sInfoBladePara);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("BLADE PARAMETER CHANGE SAVE FAIL", e);
            MessageBox.Show("Chage Save Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }
    public static void Write_BladePara(int idx)
    {
        string fn = sCurrProcessName + "_BLADE.TXT";
        stInfoBlade oldbladedata = BLADE_.Data[idx];
        stInfoBlade dp = BLADE_.Select;

        FILE_.WRString(fn, "BLADE", "SPEC_" + idx.ToString(), BLADE_.Select.Spec);
        FILE_.WRInt(fn, "BLADE", "TYPE_" + idx.ToString(), BLADE_.Select.Type);
        FILE_.WRDouble(fn, "BLADE", "OD_" + idx.ToString(), BLADE_.Select.OD);
        FILE_.WRDouble(fn, "BLADE", "THICKNESS_" + idx.ToString(), BLADE_.Select.Thickness);
        FILE_.WRInt(fn, "BLADE", "TOTALCOUNT_" + idx.ToString(), BLADE_.Select.TotalCount);
        FILE_.WRDouble(fn, "BLADE", "TOTALLENGTH_" + idx.ToString(), BLADE_.Select.TotalLength);
        FILE_.WRDouble(fn, "BLADE", "EXPOSURE_" + idx.ToString(), BLADE_.Select.Exposure);

        FILE_.WRInt(fn, "BLADE", "CURRENTCOUNT_" + idx.ToString(), BLADE_.Select.CurCount);
        FILE_.WRDouble(fn, "BLADE", "CURRENTLENGTH_" + idx.ToString(), BLADE_.Select.CurLength);
        FILE_.WRDouble(fn, "BLADE", "CURRENTEXPOSURE_" + idx.ToString(), BLADE_.Select.CurExposure);

        FILE_.WRString(fn, "BLADE", "BARCODE_" + idx.ToString(), BLADE_.Select.Barcode);
        if (dp.Spec != oldbladedata.Spec)
        {
            LogWR_.SaveChangeData("(SP" + (idx + 1).ToString() + " BlabeCheck)Spec", oldbladedata.Spec, dp.Spec);
        }
    }
    public static void Write_BladeBarcode(int idx)
    {
        string fn = sCurrProcessName + "_BLADE.TXT";
        FILE_.WRString(fn, "BLADE", "BARCODE_" + idx.ToString(), BLADE_.Select.Barcode);
    }

    public static bool Delete_BladePara(int idx, string spec)
    {
        StreamReader sr = new StreamReader(PATH_.InfoBlade, Encoding.GetEncoding("euc-kr"));
        int iNum = 0;
        int iArrNum = 0;
        string[] strTemp = new string[999];
        try
        {
            while (sr.Peek() != -1)
            {
                string mStr = sr.ReadLine();
                if (iNum != idx)
                {
                    strTemp[iArrNum] = mStr;
                    iArrNum++;
                }
                iNum++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("BLADE PARAMETER DELETE READING FAIL", e);
            MessageBox.Show("Blade data Reading Fail" + ETC.CrLf + e.ToString());
            sr.Close();
            return false;
        }
        StreamWriter sw = new StreamWriter(PATH_.InfoBlade);
        try
        {
            for (int i = 0; i < iArrNum; i++)
            {
                sw.WriteLine(strTemp[i]);
            }
            sw.Close();
            LogWR_.SaveChangeData("(DeleteBladeList)Spec", "", spec, false);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("BLADE PARAMETER DELETE SAVE FAIL", e);
            MessageBox.Show("Blade data delate Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }

    public static void IniBladeUseCycleList()
    {
        for (int n = 0; n < BLADE_.BladeUseCycleList.Length; n++)
        {
            BLADE_.BladeUseCycleList[n] = null;
        }
    }
    public static void InitialBladeCycleList(int BarThicknessCount)
    {
        for (int n = 0; n < BLADE_.AllUseCycle.Length; n++)
        {
            BLADE_.AllUseCycle[n].Model = "";
            BLADE_.AllUseCycle[n].BladeOD = 0.0;
            BLADE_.AllUseCycle[n].FlangeOD = 0.0;
            BLADE_.AllUseCycle[n].BarThickness = new double[BarThicknessCount];
        } //전체 리스트 초기화!

        for (int n = 0; n < BLADE_.UseCycle.Length; n++)
        {
            BLADE_.UseCycle[n].Model = "";
            BLADE_.UseCycle[n].BladeOD = 0.0;
            BLADE_.UseCycle[n].FlangeOD = 0.0;
            BLADE_.UseCycle[n].BarThickness = new double[BarThicknessCount];
        } // 현재 장착 블레이드 정보 및 디바이스 블레이드 선택 블레이드 정보
        BLADE_.SelectUseCycle.BarThickness = new double[BarThicknessCount];

        //list upload !!
        for (int n = 0; n < BLADE_.BladeUseCycleList.Length; n++)
        {
            if (BLADE_.BladeUseCycleList[n] == null) continue;
            string[] values = BLADE_.BladeUseCycleList[n].Split(',');  // 콜마로 분리
            if (values.Length < 15) continue;

            BLADE_.AllUseCycle[n].Model = values[0];
            BLADE_.AllUseCycle[n].BladeOD = double.Parse(values[1]);
            BLADE_.AllUseCycle[n].FlangeOD = double.Parse(values[2]);
            for (int i = 0; i < BarThicknessCount; i++)
            {
                BLADE_.AllUseCycle[n].BarThickness[i] = double.Parse(values[3 + i]);
            }
        }
    }

    public static void PathUseBladeCycleData()
    {
        if (sGroupName == "SLIT")
        {
            if (File.Exists(PATH_.InfoSlitBladeUseCyle))
            {
                BLADE_.CurBladeUseCycleFile = PATH_.InfoSlitBladeUseCyle;
            }
            else BLADE_.CurBladeUseCycleFile = PATH_.InfoBladeUseCycle;
        }
        else BLADE_.CurBladeUseCycleFile = PATH_.InfoBladeUseCycle;
    }
    public static void ReadUseBladeCycleData()
    {
        try
        {
            string PathFile = BLADE_.CurBladeUseCycleFile; //PATH_.InfoBladeUseCycle;
            if (File.Exists(PathFile))
            {
                using (FileStream fs = new FileStream(PathFile, FileMode.Open, FileAccess.Read))
                {
                    using (StreamReader sr = new StreamReader(fs, /*Encoding.Default*/Encoding.UTF8, false))
                    {
                        string lines = null;
                        string[] values = null;
                        int nCnt = 0;
                        BLADE_.CntUseCycleAllList = 0;
                        while ((lines = sr.ReadLine()) != null)
                        {
                            if (string.IsNullOrEmpty(lines)) return;
                            values = lines.Split(',');  // 콜마로 분리
                            if (nCnt == 0)
                            {
                                BLADE_.BladeUseCycleTitle = new string[values.Length];
                                BLADE_.CurBladeUseCycleTitle = new string[values.Length];
                                IniBladeUseCycleList();
                                BLADE_.CntBarThickness = values.Length - 3;
                                for (int n = 0; n < values.Length; n++)
                                {
                                    double result;
                                    if (double.TryParse(values[n], out result))
                                    {
                                        BLADE_.CurBladeUseCycleTitle[n] = values[n];
                                        string[] sDouble = values[n].Split('.');
                                        string rslt;
                                        if (sDouble.Length > 1) rslt = sDouble[0] + sDouble[1];
                                        else rslt = sDouble[0] + "0";
                                        BLADE_.BladeUseCycleTitle[n] = rslt;//values[n];
                                    }
                                    else
                                    {
                                        BLADE_.CurBladeUseCycleTitle[n] = values[n];
                                        BLADE_.BladeUseCycleTitle[n] = values[n];
                                    }
                                }
                            } //Title list
                            else
                            {
                                string sListResult = "";
                                for (int n = 0; n < values.Length; n++)
                                {
                                    if (n < values.Length - 1) sListResult += values[n].ToString() + ",";
                                    else sListResult += values[n].ToString();
                                }
                                BLADE_.BladeUseCycleList[BLADE_.CntUseCycleAllList] = sListResult;
                                BLADE_.CntUseCycleAllList++;
                            } //Data list
                            nCnt++;
                        }
                    }
                }
                BLADE_.RowBladeUesCycle = BLADE_.CntBarThickness + 3;
                BLADE_.ColBladeUesCycle = BLADE_.CntUseCycleAllList + 1;
                InitialBladeCycleList(BLADE_.CntBarThickness);
            }
            else
            {
                MessageBox.Show("BLADE USE CYCLE LIST FILE READ FAIL !!");
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
    }

    public static bool Wrtie_NewBladeUseCycle(string model, string bladeOD, string flangeOD)
    {
        string PathFile = BLADE_.CurBladeUseCycleFile; //PATH_.InfoBladeUseCycle;
        StreamWriter sw = new StreamWriter(PathFile, true);
        try
        {
            string AddData = model + "," + bladeOD + "," + flangeOD + ",";
            for (int n = 0; n < BLADE_.CntBarThickness; n++)
            {
                AddData += "0.0";
                if (n >= BLADE_.CntBarThickness - 1)
                {

                }
                else
                {
                    AddData += ",";
                }
            }
            sw.Write(AddData);
            sw.Write('\n');
            sw.Close();
            //LogWR_.SAVE_ChangeDataEvent("[NEW BLADE USE CYCLE DATE SAVE MODLE " + model + "] DATA", "", sInfoBladeUseCyclePara, false);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("ADD NEW BLADE USE CYCLE SAVE FAIL", e);
            MessageBox.Show("Save csv Fail" + '\n' + e.ToString());
            sw.Close();
        }
        return false;
    }

    public static bool Modify_BladeUseCycle()
    {
        string PathFile = BLADE_.CurBladeUseCycleFile; //PATH_.InfoBladeUseCycle;
        string ListUseBladeCycleData = "";
        StreamWriter sw = new StreamWriter(PathFile);
        try
        {
            for (int i = 0; i < BLADE_.BladeUseCycleTitle.Length; i++)
            {
                if (BLADE_.BladeUseCycleTitle.Length - 1 <= i)
                {
                    ListUseBladeCycleData += BLADE_.CurBladeUseCycleTitle[i];
                }
                else
                {
                    ListUseBladeCycleData += BLADE_.CurBladeUseCycleTitle[i] + ",";
                }
            }

            sw.WriteLine(ListUseBladeCycleData);
            for (int i = 0; i < BLADE_.CntUseCycleAllList; i++)
            {
                ListUseBladeCycleData = "";
                ListUseBladeCycleData += BLADE_.AllUseCycle[i].Model + "," + BLADE_.AllUseCycle[i].BladeOD + "," + BLADE_.AllUseCycle[i].FlangeOD + ",";
                for (int y = 0; y < BLADE_.CntBarThickness; y++)
                {
                    if (BLADE_.CntBarThickness - 1 <= y)
                    {
                        ListUseBladeCycleData += BLADE_.AllUseCycle[i].BarThickness[y];
                        sw.WriteLine(ListUseBladeCycleData);
                    }
                    else
                    {
                        ListUseBladeCycleData += BLADE_.AllUseCycle[i].BarThickness[y] + ",";
                    }
                }
            }
            sw.Close();
            ReadUseBladeCycleData();
            return true;
        }
        catch (Exception e)
        {
            sw.Close();
            MessageBox.Show(e.ToString());
        }
        return false;
    }
#endregion

#region 스피너
    public static void Read_CleanTableCleanData()
    {
        if (!File.Exists(PATH_.BeforeCleanTableCleanData)) return;
        for (int i = 0; i < 10; i++)
        {
            SPINNER_.BeforClean.Mode[i] = FILE_.RDInt(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "MODE_" + i.ToString(), 0);
            SPINNER_.BeforClean.Nozzle[i] = FILE_.RDDouble(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "NOZZLE_" + i.ToString(), 0);
            SPINNER_.BeforClean.Time[i] = FILE_.RDInt(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "TIME_" + i.ToString(), 0);
            SPINNER_.BeforClean.Turn[i] = FILE_.RDDouble(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "TURN_" + i.ToString(), 0);
        }
    }
    public static bool WR_CLEAN_DATA(int iNUM, int iModeValue, double dNozzle, int dTime, double dTurn)
    {
        bool bRETUN = false;
        if (SPINNER_.BeforClean.Mode[iNUM] != iModeValue)
        {
            iOldValue = SPINNER_.BeforClean.Mode[iNUM];
            SPINNER_.BeforClean.Mode[iNUM] = iModeValue;
            FILE_.WRInt(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "MODE_" + iNUM.ToString(), SPINNER_.BeforClean.Mode[iNUM]);
            if (!mNotTeachSave)
            {
                LogWR_.SaveChangeData("(BeforeClanTableCleanning)Mode " + iNUM.ToString(), iOldValue.ToString(), iModeValue.ToString());
                bRETUN = true;
            }
        }
        if (SPINNER_.BeforClean.Nozzle[iNUM] != dNozzle)
        {
            dOldValue = SPINNER_.BeforClean.Nozzle[iNUM];
            SPINNER_.BeforClean.Nozzle[iNUM] = dNozzle;
            FILE_.WRDouble(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "NOZZLE_" + iNUM.ToString(), SPINNER_.BeforClean.Nozzle[iNUM]);
            if (!mNotTeachSave)
            {
                LogWR_.SaveChangeData("(BeforeClanTableCleanning)Nozzle " + iNUM.ToString(), dOldValue.ToString(), dNozzle.ToString());
                bRETUN = true;
            }
        }
        if (SPINNER_.BeforClean.Time[iNUM] != dTime)
        {
            dOldValue = SPINNER_.BeforClean.Time[iNUM];
            SPINNER_.BeforClean.Time[iNUM] = dTime;
            FILE_.WRInt(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "TIME_" + iNUM.ToString(), SPINNER_.BeforClean.Time[iNUM]);
            if (!mNotTeachSave)
            {
                LogWR_.SaveChangeData("(BeforeClanTableCleanning)Time " + iNUM.ToString(), dOldValue.ToString(), dTime.ToString());
                bRETUN = true;
            }
        }
        if (SPINNER_.BeforClean.Turn[iNUM] != dTurn)
        {
            dOldValue = SPINNER_.BeforClean.Turn[iNUM];
            SPINNER_.BeforClean.Turn[iNUM] = dTurn;
            FILE_.WRDouble(PATH_.BeforeCleanTableCleanData, "CLEAN_DATA", "TURN_" + iNUM.ToString(), SPINNER_.BeforClean.Turn[iNUM]);
            if (!mNotTeachSave)
            {
                LogWR_.SaveChangeData("(BeforeClanTableCleanning)Turn " + iNUM.ToString(), dOldValue.ToString(), dTurn.ToString());
                bRETUN = true;
            }
        }
        return bRETUN;
    }

    public static void Read_SpinnerData()
    {
        string fn = sCurrProcessName + "_SPINNER.TXT";
        SPINNER_.Data.ID = FILE_.RDString(fn, "SPINNER", "ID", "");
        SPINNER_.Data.Total = FILE_.RDInt(fn, "SPINNER", "TOTAL", 0);
        for (int i = 0; i < SPINNER_.CntBuffer; i++)
        {
            SPINNER_.Data.Mode[i] = FILE_.RDInt(fn, "SPINNER", "MODE_" + i.ToString(), 0);
            SPINNER_.Data.Nozzle[i] = FILE_.RDDouble(fn, "SPINNER", "NOZZLE_" + i.ToString(), 0.0);
            SPINNER_.Data.Time[i] = FILE_.RDInt(fn, "SPINNER", "TIME_" + i.ToString(), 0);
            SPINNER_.Data.Turn[i] = FILE_.RDDouble(fn, "SPINNER", "TURN_" + i.ToString(), 0.0);
        }
    }

    static void IniSpinner()
    {
        SPINNER_.CntList = 0;
        SPINNER_.List = new stInfoSpinner[999];
        for (int i = 0; i < 999; i++)
        {
            SPINNER_.List[i].Mode = new int[SPINNER_.CntBuffer];
            SPINNER_.List[i].Nozzle = new double[SPINNER_.CntBuffer];
            SPINNER_.List[i].Time = new int[SPINNER_.CntBuffer];
            SPINNER_.List[i].Turn = new double[SPINNER_.CntBuffer];
        }
    }
    public static void Read_AllSpinnerData()
    {
        try
        {
            if (File.Exists(PATH_.InfoSpinner))
            {
                IniSpinner();
                string[] sFirst = File.ReadAllLines(PATH_.InfoSpinner);

                for (int i = 0; i < sFirst.Length; i++)
                {
                    string[] sSecond = sFirst[i].Split(',');
                    try
                    {
                        SPINNER_.List[i].ID = sSecond[0];
                        SPINNER_.List[i].Total = Convert.ToInt16(sSecond[1]);
                        for (int j = 0; j < SPINNER_.CntBuffer; j++)
                        {
                            SPINNER_.List[i].Mode[j] = Convert.ToInt16(sSecond[2 + j]);
                            SPINNER_.List[i].Nozzle[j] = Convert.ToDouble(sSecond[12 + j]);
                            SPINNER_.List[i].Time[j] = Convert.ToInt16(sSecond[22 + j]);
                            SPINNER_.List[i].Turn[j] = Convert.ToDouble(sSecond[32 + j]);
                        }
                    }
                    catch (Exception read)
                    {
                        LogWR_.SaveLogException("TEACH_->Read_AllSpinnerData(Read Fail)", read);
                    }
                    SPINNER_.CntList++;
                }
            }
            else MessageBox.Show("SPINNER INFO READING FAIL! (NOT FILE)");
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("TEACH_->Read_AllSpinnerData", e);
            MessageBox.Show("SPINNER INFO READING FAIL! (READING FAIL)");
        }
    }

    public static bool Write_NewSpinner(string spec, string sInfoSpinnerPara)
    {
        StreamWriter sw = new StreamWriter(PATH_.InfoSpinner, true);
        try
        {
            sw.Write(sInfoSpinnerPara);
            sw.Write(ETC.CrLf);
            sw.Close();
            LogWR_.SaveChangeData("(NEW SPINNER DATE SAVE ID " + spec + ")DATA", "", sInfoSpinnerPara, false);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("ADD NEW SPINNER SAVE FAIL", e);
            MessageBox.Show("Save Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }

    public static void Write_AcsSpindleData()
    {
        string fn = sCurrProcessName + "_SPINNER.TXT";
        stInfoSpinner oldspinnerdata = SPINNER_.Data;

        FILE_.WRString(fn, "SPINNER", "ID", SPINNER_.Data.ID);
        FILE_.WRInt(fn, "SPINNER", "TOTAL", SPINNER_.Data.Total);
        for (int i = 0; i < SPINNER_.CntBuffer; i++)
        {
            FILE_.WRInt(fn, "SPINNER", "MODE_" + i.ToString(), SPINNER_.Data.Mode[i]);
            FILE_.WRDouble(fn, "SPINNER", "NOZZLE_" + i.ToString(), SPINNER_.Data.Nozzle[i]);
            FILE_.WRDouble(fn, "SPINNER", "TIME_" + i.ToString(), SPINNER_.Data.Time[i]);
            FILE_.WRDouble(fn, "SPINNER", "TURN_" + i.ToString(), SPINNER_.Data.Turn[i]);
        }
        if (SPINNER_.Data.ID != oldspinnerdata.ID)
        {
            LogWR_.SaveChangeData("(AcsSpinnerDataChange)ID", oldspinnerdata.ID, SPINNER_.Data.ID);
        }
        if (SPINNER_.Data.Total != oldspinnerdata.Total)
        {
            LogWR_.SaveChangeData("(AcsSpinnerDataChange)Total", oldspinnerdata.Total.ToString(), SPINNER_.Data.Total.ToString());
        }
        for (int i = 0; i < SPINNER_.CntBuffer; i++)
        {
            if (SPINNER_.Data.Mode[i] != oldspinnerdata.Mode[i])
            {
                LogWR_.SaveChangeData("(AcsSpinnerDataChange)Mode(" + (i + 1).ToString() + ")", oldspinnerdata.Mode[i].ToString(), SPINNER_.Data.Mode[i].ToString());
            }
            if (SPINNER_.Data.Nozzle[i] != oldspinnerdata.Nozzle[i])
            {
                LogWR_.SaveChangeData("(AcsSpinnerDataChange)Nozzle(" + (i + 1).ToString() + ")", oldspinnerdata.Nozzle[i].ToString(), SPINNER_.Data.Nozzle[i].ToString());
            }
            if (SPINNER_.Data.Time[i] != oldspinnerdata.Time[i])
            {
                LogWR_.SaveChangeData("(AcsSpinnerDataChange)Time(" + (i + 1).ToString() + ")", oldspinnerdata.Time[i].ToString(), SPINNER_.Data.Time[i].ToString());
            }
            if (SPINNER_.Data.Turn[i] != oldspinnerdata.Turn[i])
            {
                LogWR_.SaveChangeData("(AcsSpinnerDataChange)Turn(" + (i + 1).ToString() + ")", oldspinnerdata.Turn[i].ToString(), SPINNER_.Data.Turn[i].ToString());
            }
        }
    }

    public static void Wrtie_SpinnerData()
    {
        string fn = sCurrProcessName + "_SPINNER.TXT";
        stInfoSpinner oldspinnerdata = SPINNER_.Data;
        stInfoSpinner dp = SPINNER_.Select;

        FILE_.WRString(fn, "SPINNER", "ID", SPINNER_.Select.ID);
        FILE_.WRInt(fn, "SPINNER", "TOTAL", SPINNER_.Select.Total);
        for (int i = 0; i < SPINNER_.CntBuffer; i++)
        {
            FILE_.WRInt(fn, "SPINNER", "MODE_" + i.ToString(), SPINNER_.Select.Mode[i]);
            FILE_.WRDouble(fn, "SPINNER", "NOZZLE_" + i.ToString(), SPINNER_.Select.Nozzle[i]);
            FILE_.WRDouble(fn, "SPINNER", "TIME_" + i.ToString(), SPINNER_.Select.Time[i]);
            FILE_.WRDouble(fn, "SPINNER", "TURN_" + i.ToString(), SPINNER_.Select.Turn[i]);
        }

        if (dp.ID != oldspinnerdata.ID)
        {
            LogWR_.SaveChangeData("(SpinnerDataChange)ID", oldspinnerdata.ID, dp.ID);
        }
        if (dp.Total != oldspinnerdata.Total)
        {
            LogWR_.SaveChangeData("(SpinnerDataChange)Total", oldspinnerdata.Total.ToString(), dp.Total.ToString());
        }
        for (int i = 0; i < SPINNER_.CntBuffer; i++)
        {
            if (dp.Mode[i] != oldspinnerdata.Mode[i])
            {
                LogWR_.SaveChangeData("(SpinnerDataChange)Mode(" + (i + 1).ToString() + ")", oldspinnerdata.Mode[i].ToString(), dp.Mode[i].ToString());
            }
            if (dp.Nozzle[i] != oldspinnerdata.Nozzle[i])
            {
                LogWR_.SaveChangeData("(SpinnerDataChange)Nozzle(" + (i + 1).ToString() + ")", oldspinnerdata.Nozzle[i].ToString(), dp.Nozzle[i].ToString());
            }
            if (dp.Time[i] != oldspinnerdata.Time[i])
            {
                LogWR_.SaveChangeData("(SpinnerDataChange)Time(" + (i + 1).ToString() + ")", oldspinnerdata.Time[i].ToString(), dp.Time[i].ToString());
            }
            if (dp.Turn[i] != oldspinnerdata.Turn[i])
            {
                LogWR_.SaveChangeData("(SpinnerDataChange)Turn(" + (i + 1).ToString() + ")", oldspinnerdata.Turn[i].ToString(), dp.Turn[i].ToString());
            }
        }
    }
    public static bool Delete_SpinnerData(int idx, string spec)
    {
        StreamReader sr = new StreamReader(PATH_.InfoSpinner, Encoding.GetEncoding("euc-kr"));
        int iNum = 0;
        int iArrNum = 0;
        string[] strTemp = new string[999];
        try
        {
            while (sr.Peek() != -1)
            {
                string mStr = sr.ReadLine();
                if (iNum != idx)
                {
                    strTemp[iArrNum] = mStr;
                    iArrNum++;
                }
                iNum++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("SPINNER PARAMETER DELETE READING FAIL", e);
            MessageBox.Show("Spinner data Reading Fail" + ETC.CrLf + e.ToString());
            sr.Close();
            return false;
        }
        StreamWriter sw = new StreamWriter(PATH_.InfoSpinner);
        try
        {
            for (int i = 0; i < iArrNum; i++)
            {
                sw.WriteLine(strTemp[i]);
            }
            sw.Close();
            LogWR_.SaveChangeData("(DELETE SPINNER LIST)SPEC", "", spec, false);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("SPINNER PARAMETER DELETE SAVE FAIL", e);
            MessageBox.Show("Spinner data delate Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }
#endregion

#region 드레싱
    static void IniDressing()
    {
        DRESSING_.CntList = 0;
        DRESSING_.List = new stDessingList[999];
        for (int i = 0; i < 999; i++)
        {
            DRESSING_.List[i].Speed = new double[DRESSING_.CntBuffer];
            DRESSING_.List[i].Count = new int[DRESSING_.CntBuffer];
        }
    }
    public static void Read_DressingLabel()
    {
        try
        {
            if (File.Exists(PATH_.InfoDressing))
            {
                IniDressing();
                string[] sFirst = File.ReadAllLines(PATH_.InfoDressing);
                for (int i = 0; i < sFirst.Length; i++)
                {
                    string[] sSecond = sFirst[i].Split(',');
                    try
                    {
                        DRESSING_.List[i].ID = sSecond[0];
                        DRESSING_.List[i].Total = Convert.ToInt16(sSecond[1]);
                        for (int j = 0; j < DRESSING_.CntBuffer; j++)
                        {
                            DRESSING_.List[i].Speed[j] = Convert.ToDouble(sSecond[2 + j]);
                            DRESSING_.List[i].Count[j] = Convert.ToInt16(sSecond[22 + j]);
                        }
                    }
                    catch (Exception Exp)
                    {
                        LogWR_.SaveLogException("TEACH_->Read_DressingLabel", Exp);
                    }
                    DRESSING_.CntList++;
                }
            }
            else MessageBox.Show("DRESSING INFO READING FAIL! (NOT FILE)");
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("TEACH_->Read_DressingLabel", e);
        }
    }
    public static void Read_Dressing()
    {
        string fn = sCurrProcessName + "_DRESSING.TXT";
        DRESSING_.Data.ID = FILE_.RDString(fn, "DRESSING", "ID", "");
        DRESSING_.Data.Total = FILE_.RDInt(fn, "DRESSING", "TOTAL", 0);
        for (int i = 0; i < DRESSING_.CntBuffer; i++)
        {
            DRESSING_.Data.Speed[i] = FILE_.RDDouble(fn, "DRESSING", "SPEED_" + i.ToString(), 0.0);
            DRESSING_.Data.Count[i] = FILE_.RDInt(fn, "DRESSING", "COUNT_" + i.ToString(), 0);
        }
    }

    public static bool Write_NewDressing(string spec, string sInfoDressingPara)
    {
        StreamWriter sw = new StreamWriter(PATH_.InfoDressing, true);
        try
        {
            sw.Write(sInfoDressingPara);
            sw.Write(ETC.CrLf);
            sw.Close();
            LogWR_.SaveChangeData("(NEW DRESSING DATE SAVE ID " + spec + ")DATA", "", sInfoDressingPara, false);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("ADD NEW DRESSING SAVE FAIL", e);
            MessageBox.Show("Save Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }
    public static bool Write_DressingParaChange(string ID, string sInfoDressingPara)
    {
        StreamReader sr = new StreamReader(PATH_.InfoDressing, Encoding.GetEncoding("euc-kr"));
        int iNum = 0;
        string[] strTemp = new string[999];
        string OldData = "";
        try
        {
            while (sr.Peek() != -1)
            {
                string mStr = sr.ReadLine();
                string[] sSub = mStr.Split(',');
                if (ID == sSub[0]) OldData = mStr;
                if (ID == sSub[0]) strTemp[iNum] = sInfoDressingPara;
                else strTemp[iNum] = mStr;
                iNum++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("DRESSING PARAMETER CHANGE READING FAIL", e);
            MessageBox.Show("Change Reading Fail" + ETC.CrLf + e.ToString());
            sr.Close();
            return false;
        }
        StreamWriter sw = new StreamWriter(PATH_.InfoDressing);
        try
        {
            for (int i = 0; i < iNum; i++)
            {
                sw.WriteLine(strTemp[i]);
            }
            sw.Close();
            LogWR_.SaveChangeData("(DressingDataChangeID " + ID + ")OldData", OldData, sInfoDressingPara);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("DRESSING PARAMETER CHANGE SAVE FAIL", e);
            MessageBox.Show("Chage Save Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }
    public static void Write_DressingPara()
    {
        string fn = sCurrProcessName + "_DRESSING.TXT";
        FILE_.WRString(fn, "DRESSING", "ID", DRESSING_.Select.ID);
        FILE_.WRInt(fn, "DRESSING", "TOTAL", DRESSING_.Select.Total);
        for (int i = 0; i < DRESSING_.CntBuffer; i++)
        {
            FILE_.WRDouble(fn, "DRESSING", "SPEED_" + i.ToString(), DRESSING_.Select.Speed[i]);
            FILE_.WRInt(fn, "DRESSING", "COUNT_" + i.ToString(), DRESSING_.Select.Count[i]);
        }
    }
    public static bool Delete_DressingPara(string ID, int idx)
    {
        StreamReader sr = new StreamReader(PATH_.InfoDressing, Encoding.GetEncoding("euc-kr"));
        int iNum = 0;
        int iArrNum = 0;
        string[] sTemp = new string[999];
        try
        {
            while (sr.Peek() != -1)
            {
                string mStr = sr.ReadLine();
                if (iNum != idx)
                {
                    sTemp[iArrNum] = mStr;
                    iArrNum++;
                }
                iNum++;
            }
            sr.Close();
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("DRESSING PARAMETER CHANGE READING FAIL", e);
            MessageBox.Show("Change Reading Fail" + ETC.CrLf + e.ToString());
            sr.Close();
            return false;
        }
        StreamWriter sw = new StreamWriter(PATH_.InfoDressing);
        try
        {
            for (int i = 0; i < iArrNum; i++)
            {
                sw.WriteLine(sTemp[i]);
            }
            sw.Close();
            LogWR_.SaveChangeData("(DELETE DRESSING LIST)ID", "", ID, false);
            return true;
        }
        catch (Exception e)
        {
            LogWR_.SaveLogException("DRESSING PARAMETER CHANGE SAVE FAIL", e);
            MessageBox.Show("Chage Save Fail" + ETC.CrLf + e.ToString());
            sw.Close();
        }
        return false;
    }
#endregion

#region MSCD
    public static bool READ_MSDC()
    {
        if (!File.Exists(PATH_.InfoMSDC)) return false;
        for (int i = 0; i < MSDC.Cnt; i++)
        {
            MSDC.Get[i].Monthly = FILE_.RDInt(PATH_.InfoMSDC, "MSDC_" + i.ToString(), "MONTHLY", 0);
            MSDC.Get[i].Weekly = FILE_.RDInt(PATH_.InfoMSDC, "MSDC_" + i.ToString(), "WEEKLY", 0);
            MSDC.Get[i].CheckTime = FILE_.RDInt(PATH_.InfoMSDC, "MSDC_" + i.ToString(), "CheckTime", 0);
            MSDC.Get[i].Daily = FILE_.RDInt(PATH_.InfoMSDC, "MSDC_" + i.ToString(), "DAILY", 0);
            MSDC.Get[i].ExecTime = FILE_.RDInt(PATH_.InfoMSDC, "MSDC_" + i.ToString(), "ExecTime", 0);
        }
        MSDC.Ini();
        return true;
    }
    public static bool WRITE_MSDC()
    {
        string fn = PATH_.InfoMSDC;

        for (int i = 0; i < MSDC.Cnt; i++)
        {
            FILE_.WRInt(fn, "MSDC_" + i.ToString(), "MONTHLY", MSDC.Get[i].Monthly);
            FILE_.WRInt(fn, "MSDC_" + i.ToString(), "WEEKLY", MSDC.Get[i].Weekly);
            FILE_.WRInt(fn, "MSDC_" + i.ToString(), "CheckTime", MSDC.Get[i].CheckTime);
            FILE_.WRInt(fn, "MSDC_" + i.ToString(), "DAILY", MSDC.Get[i].Daily);
            FILE_.WRInt(fn, "MSDC_" + i.ToString(), "ExecTime", MSDC.Get[i].ExecTime);
        }

        //파라 저장 로그
        for (int i = 0; i < MSDC.Cnt; i++)
        {
            if (MSDC.Old[i].Monthly != MSDC.Get[i].Monthly)
            {
                LogWR_.SaveChangeData("(MSDC)Monthly(" + (i + 1).ToString() + ")", MSDC.Old[i].Monthly.ToString(), MSDC.Get[i].Monthly.ToString());
            }
            if (MSDC.Old[i].Weekly != MSDC.Get[i].Weekly)
            {
                LogWR_.SaveChangeData("(MSDC)Weekly(" + (i + 1).ToString() + ")", MSDC.Old[i].Weekly.ToString(), MSDC.Get[i].Weekly.ToString());
            }
            if (MSDC.Old[i].CheckTime != MSDC.Get[i].CheckTime)
            {
                LogWR_.SaveChangeData("(MSDC)CheckTime(" + (i + 1).ToString() + ")", MSDC.Old[i].CheckTime.ToString(), MSDC.Get[i].CheckTime.ToString());
            }
            if (MSDC.Old[i].Daily != MSDC.Get[i].Daily)
            {
                LogWR_.SaveChangeData("(MSDC)Daily(" + (i + 1).ToString() + ")", MSDC.Old[i].Daily.ToString(), MSDC.Get[i].Daily.ToString());
            }
            if (MSDC.Old[i].ExecTime != MSDC.Get[i].ExecTime)
            {
                LogWR_.SaveChangeData("(MSDC)ExecTime(" + (i + 1).ToString() + ")", MSDC.Old[i].ExecTime.ToString(), MSDC.Get[i].ExecTime.ToString());
            }
        }
        return true;
    }

    public static bool BeforeCheckLog()
    {
        if (!File.Exists(PATH_.MSDC_LOG))
        {
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                MSDC.Log[n].ID = "";
                MSDC.Log[n].CheckTime = "";
            }
            return false;
        }

        string strCheckLog;
        for (int n = 0; n < MSDC.Cnt; n++)
        {
            MSDC.Log[n].ID = FILE_.RDString(PATH_.MSDC_LOG, "MSDC_" + n.ToString(), "ID", "");
            strCheckLog = FILE_.RDString(PATH_.MSDC_LOG, "MSDC_" + n.ToString(), "CheckTime", "");

            string[] keys = strCheckLog.Split(',');
            if (keys.Length > 1) MSDC.Log[n].CheckTime = keys[0] + '\n' + keys[1];
            else MSDC.Log[n].CheckTime = keys[0];
        }
        return true;
    }
    public static bool WRITE_MSDCCheckLog(int n, string ID, string checkTime)
    {
        FILE_.WRString(PATH_.MSDC_LOG, "MSDC_" + n.ToString(), "ID", ID);
        FILE_.WRString(PATH_.MSDC_LOG, "MSDC_" + n.ToString(), "CheckTime", checkTime);
        return true;
    }
#endregion

#region "SKIP MOTOR"
    public static bool RD_SKIP_MOTOR()
    {
        if (!File.Exists(PATH_.MotorSkip))
        {
            for (int m = 0; m < CM.Cnt; m++)
            {
                CM.enableHome[m] = true;
            }
            return false;
        }
        int i = 0;
        try
        {
            StreamReader sr = new StreamReader(PATH_.MotorSkip);
            while (sr.Peek() != -1)
            {
                if (i >= CM.Cnt) break;
                if (sr.ReadLine() == "F") CM.enableHome[i] = false;
                else CM.enableHome[i] = true;
                i++;
            }
            sr.Close();
        }
        catch (Exception e) { MessageBox.Show("READ SKIP MOTOR FAIL." + ETC.CrLf + e.ToString()); }
        return true;
    }
    public static bool WR_SKIP_MOTOR()
    {
        try
        {
            StreamWriter sw = new StreamWriter(PATH_.MotorSkip, false, Encoding.UTF8);
            for (int m = 0; m < CM.Cnt; m++)
            {
                sw.WriteLine(CM.enableHome[m] ? "T" : "F");
            }
            sw.Close();
            return true;
        }
        catch (Exception e) { MessageBox.Show("WRITE SKIP MOTOR FAIL !" + ETC.CrLf + e.ToString()); }
        return false;
    }
#endregion "SKIP MOTOR"
}