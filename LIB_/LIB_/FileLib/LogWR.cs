using LIB_.DEFINE;
using Object;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

public class LogWR_ : DATA_
{
    public delegate void procChangeACSReciep();
    public static event procChangeACSReciep ProAcsRecipeChangeEvent;
    public static void AcsRecipeChnage() => ProAcsRecipeChangeEvent?.Invoke();

    public delegate void procAddMsgEvent(int nThread, string sMsg);
    public static event procAddMsgEvent ProMsgEvent;
    public static void AddMessage(int iThread, string message) 
    {
        ProMsgEvent?.Invoke(iThread, message);
        //if (ProMsgEvent != null) ProMsgEvent(iThread, message);
    }

    public static string[] arrMonth = new string[24];

    public static void DebugPrint(string msg, bool bsave = false) 
    {
        if (bsave) {
            string sNOW = DateTime.Now.ToString("yyyy.MM.dd hh:mm:ss");
            Trace.WriteLine(sNOW + " -> " + msg);
        }
    }
    public static void LogClear() 
    {
        mLOG.Exception = string.Empty;
        mLOG.WarnMsg = string.Empty;
        mLOG.ParaEvent = string.Empty;
        mLOG.Operate = string.Empty;
        mLOG.Manual = string.Empty;
        mLOG.PringMsg = string.Empty;
        mLOG.Measure = string.Empty;
        mLOG.SawingInfo = string.Empty;
        mLOG.MovePosErr = string.Empty;
        mLOG.Danger = string.Empty;
        mLOG.YOffset = string.Empty;
        mLOG.CenterOffsetData = string.Empty;
        mLOG.LossReport = string.Empty;
        mLOG.ToewrMessage = string.Empty;
        mLOG.ACS = string.Empty;
        mLOG.Remote = string.Empty;
        mLOG.OneDayCount = string.Empty;
        mLOG.UnloadingInfo = string.Empty;
        mLOG.Contact = string.Empty;
        mLOG.RunDown = string.Empty;
        mLOG.RunProductOut = string.Empty;
        mLOG.StageCenter = string.Empty;

        mLOG.MonitoringLog = string.Empty;
        mLOG.Sherlock = string.Empty;

        mLOG.RemoteScenario = string.Empty;
    }

    public static void SaveLog()
    {
        string fn;

        fn = GetDirNameDate(PATH_.LogEXCEPTION) + "EXCEPTION.log";
        LogWriteFile(fn, ref mLOG.Exception);

        fn = GetDirNameDate(PATH_.LogWARNING) + "WARNING.log";
        LogWriteFile(fn, ref mLOG.WarnMsg);

        fn = GetDirNameDate(PATH_.LogEVENT) + "PARAMETER.log";
        FILE_.WR_File(fn, ref mLOG.ParaEvent);

        fn = GetDirNameDate(PATH_.LogAppEVENT) + "MACHINE_EVENT.log";
        LogWriteFile(fn, ref mLOG.Operate);

        fn = GetDirNameDate(PATH_.LogProcMANUAL) + "MANUAL.log";
        LogWriteFile(fn, ref mLOG.Manual);

        fn = GetDirNameDate(PATH_.LogPRINTMESSAGE) + "PRINT_MASSAGE.log";
        LogWriteFile(fn, ref mLOG.PringMsg);

        fn = GetDirNameDate(PATH_.LogMEASURE) + "MEASURE.log";
        LogWriteFile(fn, ref mLOG.Measure);

        fn = GetDirNameDate(PATH_.LogSawingInfo) + "SAWING_INFO.log";
        LogWriteFile(fn, ref mLOG.SawingInfo);

        fn = GetDirNameDate(PATH_.LogRearCuttingMoving) + "SAWING_MOVE.log";
        LogWriteFile(fn, ref mLOG.SawingMoving);

        fn = GetDirNameDate(PATH_.LogYOffset) + "OFFSET.log";
        LogWriteFile(fn, ref mLOG.YOffset);

        fn = GetDirNameDate(PATH_.LogRearTimeCenterOffset) + "CENTEROFFSET.log";
        LogWriteFile(fn, ref mLOG.CenterOffsetData);

        fn = GetDirNameDate(PATH_.LogLossReport) + "LOSS.log";
        LogWriteFile(fn, ref mLOG.LossReport);

        fn = GetDirNameDate(PATH_.LogTowerMessage) + "TOWER MESSAGE.log";
        LogWriteFile(fn, ref mLOG.ToewrMessage);

        fn = GetDirNameDate(PATH_.LogACS) + "ACS.log";
        LogWriteFile(fn, ref mLOG.ACS);

        fn = GetDirNameDate(PATH_.LogRemote) + "REMOTE.log";
        LogWriteFile(fn, ref mLOG.Remote);

        fn = GetDirNameDate(PATH_.LogMovingPosErr) + "SOFTLIMITERR.log";
        LogWriteFile(fn, ref mLOG.MovePosErr);

        fn = GetDirNameDate(PATH_.LogDanger) + "DANGER.log";
        LogWriteFile(fn, ref mLOG.Danger);

        fn = GetDirNameDate(PATH_.LogOneDayCount) + "ONEDAYCOUNT.log";
        LogWriteFile(fn, ref mLOG.OneDayCount);

        fn = GetDirNameDate(PATH_.LogUnloadnig) + "UNLOADING.log";
        LogWriteFile(fn, ref mLOG.UnloadingInfo);

        fn = GetDirNameDate(PATH_.LogContact) + "CONTACT.log";
        LogWriteFile(fn, ref mLOG.Contact);

        fn = GetDirNameDate(PATH_.LogMonRunDown) + "RunDown.log";
        LogWriteFile(fn, ref mLOG.RunDown);

        fn = GetDirNameDate(PATH_.LogMonRunProductOut) + "ProductOut.log";
        LogWriteFile(fn, ref mLOG.RunProductOut);

        fn = GetDirNameDate(PATH_.LogStageCenter) + "StageCenter.log";
        LogWriteFile(fn, ref mLOG.StageCenter);

        //삼성전자 로그 저장
        fn = GetMoniteringLog();
        WriteMarkLog(fn, ref mLOG.MonitoringLog);
        //삼성전기 로그 저장!
        fn = GetSherlockDirName(PATH_.PathLog) + "NDS7200.log";
        WriteSharlockLog(fn, ref mLOG.Sherlock);

        //PROCESS TACT
        fn = GetProcessTactData();
        LogProcessTactFile(fn, ref PATH_.LogProcessTact);

        fn = GetDirNameDate(PATH_.LogMonitoring) + "Monitoring.log";
        LogWriteFile(fn, ref PATH_.Write_Monitoring);

        fn = GetDirNameDate(PATH_.LogGemScenario) + "RemoteScenario.log";
        LogWriteFile(fn, ref mLOG.RemoteScenario);
    }
    static string GetProcessTactData() 
    {
        string s = PATH_.ProcessTact + DateTime.Now.Year.ToString() + "_" + string.Format("{0:00}", DateTime.Now.Month) + "\\";
        if (!Directory.Exists(s)) Directory.CreateDirectory(s); // 폴더 없으면 만듬.
        string strPath = s + DateTime.Now.Year.ToString() + string.Format("{0:00}", DateTime.Now.Month) + string.Format("{0:00}", DateTime.Now.Day) + "_ProcessTact.log";
        if (!File.Exists(strPath)) {
            string firstLine = "WRITE TIME" + '\t' + "LOT ID" + '\t' + "MODEL" + '\t' + "PPID" + '\t' + "GROUP" + '\t' + "RECIPE" + '\t' +
               "BAR INDEX" + '\t' + "LOADING START" + '\t' + "LOADING END" + '\t' + "LOADING TACT" + '\t' +
               "ALIGN START" + '\t' + "ALIGN END" + '\t' + "ALIGN TACT" + '\t' +
               "CH1 START" + '\t' + "CH1 END" + '\t' + "CH1 TACT" + '\t' +
               "CH2 START" + '\t' + "CH2 END" + '\t' + "CH2 TACT" + '\t' +
               "BARCLEANING START" + '\t' + "BARCLEANING END" + '\t' + "BARCLEANING TACT" + '\t' +
               "EJECT START" + '\t' + "EJECT END" + '\t' + "EJECT TACT" + '\t' +
               "ONE CYCLE" + '\t' + 
               "ST" + ETC.NewLine;
            LogProcessTactFile(strPath, ref firstLine);
        } // 파일 없으면 
        return strPath;
    }
    static void LogProcessTactFile(string fn, ref string s, bool appeded = true) 
    {
        if (s == null) return;
        if (s.Length > 4) {
            FILE_.WriteFile(fn, s, appeded);
            s = "";
        }
    }

    static public void LogWriteFile(string fn, ref string s)
    {
        if (s == null) return;
        if (s.Length > 4) { // 10 -> 5
            FILE_.WR_File(fn, s, true);
            s = "";
        }
    }
    public static void LogWriteFile(string fn, ref string s, bool bAppeded)
    {
        if (s == null) return;
        if (s.Length > 4) {
            FILE_.WR_File(fn, s, bAppeded);
            s = "";
        }
    }

    public static string MakeDateFolder(string SubFOLDER) 
    {
        string sYEAR = DateTime.Now.Year.ToString() + "\\";
        string sMONTH = DateTime.Now.Month.ToString() + "\\";
        string sDAY = DateTime.Now.Day.ToString() + "\\";

        string sFOLDER = PATH_.MCLOG + sYEAR;
        if (!Directory.Exists(sFOLDER)) Directory.CreateDirectory(sFOLDER);
        sFOLDER = PATH_.MCLOG + sYEAR + sMONTH;
        if (!Directory.Exists(sFOLDER)) Directory.CreateDirectory(sFOLDER);
        sFOLDER = PATH_.MCLOG + sYEAR + sMONTH + sDAY;
        if (!Directory.Exists(sFOLDER)) Directory.CreateDirectory(sFOLDER);
        sFOLDER = PATH_.MCLOG + sYEAR + sMONTH + sDAY + SubFOLDER; // +"\\";
        if (!Directory.Exists(sFOLDER)) Directory.CreateDirectory(sFOLDER);
        return sFOLDER;
    }

    /// <summary>
    /// 날짜 변경시 TRUE
    /// </summary>
    /// <returns></returns>
    public static bool ResetDay() 
    {
        bool bRESULT = true;
        if (iDay != DateTime.Now.Day) bRESULT = false; // 날짜 바뀜
        iDay = DateTime.Now.Day;
        return bRESULT;
    }

    public static void DeleteOldLogs()
    {
        //' ------------------------------------- Delete MARS LOG
        int cnt = GetYearMountFolder(ref arrMonth);
        //for (int i = 0; i < cnt - 3; i++) { // 3 개월 보관
        //    for (int j = 0; j < PATH_.aPath_DEL_LOGs.Length; j++) {
        //        for (int k = 0; k < arrMonth.Length; k++) {
        //            string ts = PATH_.aPath_DEL_LOGs[j] + arrMonth[k];
        //            if (arrMonth[k] == null || arrMonth[k] == "") continue;
        //            if (Directory.Exists(ts)) {
        //                try {
        //                    string FilePath = ts;
        //                    DirectoryInfo d = new DirectoryInfo(FilePath);
        //                    foreach (var file in d.GetFiles("*.*")) {
        //                        file.Delete();
        //                    }
        //                    Directory.Delete(ts, true);
        //                }
        //                catch (Exception Exp) {
        //                    SaveLogException("[LogWR] DELETE_OLD_LOGs", Exp);
        //                }
        //            }
        //        }
        //    }
        //}
        int logMonths = 3;
        if (cnt - logMonths > 0) {
            for (int j = 0; j < PATH_.aPath_DEL_LOGs.Length; j++) {
                for (int k = 0; k < /*arrMonth.Length*/ cnt - logMonths; k++) {
                    string ts = PATH_.aPath_DEL_LOGs[j] + arrMonth[k];
                    if (arrMonth[k] == null || arrMonth[k] == "") continue;
                    if (Directory.Exists(ts)) {
                        try {
                            string FilePath = ts;
                            DirectoryInfo d = new DirectoryInfo(FilePath);
                            foreach (var file in d.GetFiles("*.*")) {
                                file.Delete();
                            }
                            Directory.Delete(ts);
                        }
                        catch (Exception Exp) {
                            SaveLogException("[LogWR] DELETE_OLD_LOGs", Exp);
                        }
                    }
                }
            }
        }

        //arrMonth = new string[24];
        //cnt = GET_YearMountFolder(ref arrMonth);
        //for (int i = 0; i < cnt - 1; i++) { // 1 개월 보관
        //    for (int j = 0; j < PATH_.sPath_DEL_LOGs_ONE_MONTH.Length; j++) {
        //        for (int k = 0; k < arrMonth.Length; k++) {
        //            string ts = PATH_.sPath_DEL_LOGs_ONE_MONTH[j] + arrMonth[k];
        //            if (arrMonth[k] == null || arrMonth[k] == "") continue;
        //            if (Directory.Exists(ts)) {
        //                try {
        //                    string FilePath = ts;
        //                    DirectoryInfo d = new DirectoryInfo(FilePath);
        //                    foreach (var file in d.GetFiles("*.*")) {
        //                        file.Delete();
        //                    }
        //                    Directory.Delete(ts, true);
        //                }
        //                catch (Exception Exp) {
        //                    SaveLogException("[LogWR] DELETE_OLD_LOGs", Exp);
        //                }
        //            }
        //        }
        //    }
        //}
        if (cnt - 1 > 0) {
            for (int j = 0; j < PATH_.sPath_DEL_LOGs_ONE_MONTH.Length; j++) {
                for (int k = 0; k < /*arrMonth.Length*/ cnt - 1; k++) {
                    string ts = PATH_.sPath_DEL_LOGs_ONE_MONTH[j] + arrMonth[k];
                    if (arrMonth[k] == null || arrMonth[k] == "") continue;
                    if (Directory.Exists(ts)) {
                        try {
                            string FilePath = ts;
                            DirectoryInfo d = new DirectoryInfo(FilePath);
                            foreach (var file in d.GetFiles("*.*")) {
                                file.Delete();
                            }
                            Directory.Delete(ts, true);
                        }
                        catch (Exception Exp) {
                            SaveLogException("[LogWR] DELETE_OLD_LOGs", Exp);
                        }
                    }
                }
            }
        }

        //PathSeqLog(MonitoringSystem), PathStanderdRecipe(RecipeSystem), PathStanderdMeasure(MeasureData) 폴더 안에 파일 지우기 !?
        int DeletedDay = 50;
        try {
            //MonitoringSystem 폴더안에 폴더명이 년도월일로 되어있어서 수정한 날짜 기준으로 60일 이전꺼 삭제함!
            DirectoryInfo di = new DirectoryInfo(PATH_.PathSeqLog);
            if (di.Exists) {
                DirectoryInfo[] dirInfo = di.GetDirectories();
                string lDate = DateTime.Today.AddDays(-DeletedDay).ToString("yyyyMMdd");
                foreach (DirectoryInfo dir in dirInfo) {
                    if (lDate.CompareTo(dir.LastWriteTime.ToString("yyyyMMdd")) > 0) {
                        dir.Attributes = FileAttributes.Normal;
                        dir.Delete(true);
                    }
                }
            }
        }
        catch (Exception) { }
        try {
            DirectoryInfo di = new DirectoryInfo(PATH_.PathStanderdRecipe);
            if (di.Exists) {
                DateTime fileCreatedTime;
                DateTime cmpTime = DateTime.ParseExact(DateTime.Now.AddDays(-DeletedDay).ToString("yyyyMMdd"), "yyyyMMdd", null);
                foreach (FileInfo fi in di.GetFiles()) {
                    fileCreatedTime = fi.CreationTime;
                    //파일생성날짜가 60일전이면 삭제
                    if (DateTime.Compare(cmpTime, fileCreatedTime) > 0) {
                        File.Delete(fi.FullName);
                    }
                }
            }
        }
        catch (Exception) { }

    }
    public static void DeleteLogFolders() 
    {
        for (int i = 2007; i < DateTime.Now.Year; i++) {
            string sFOLDER = PATH_.MCLOG + i.ToString() + "\\";
            if (Directory.Exists(sFOLDER)) Directory.Delete(sFOLDER, true);
        }
    }

    public static void DeleteSamsongLog(int days = 100) 
    {
        string folderPath = PATH_.PathLog;
        if (!Directory.Exists(folderPath)) return; // 폴더가 존재하지 않음
        bool exists = Directory.GetFiles(folderPath, "*.log").Length > 0;
        if (exists) {
            var files = Directory.GetFiles(folderPath, "*.log");
            var threshold = DateTime.Now.AddDays(-days);
            foreach (var file in files) {
                try {
                    DateTime lastWriteTime = File.GetLastWriteTime(file);
                    if (lastWriteTime < threshold) {
                        File.Delete(file);
                    }
                }
                catch (Exception ex) {
                    SaveLogException($"삭제 실패: {file}", ex); // ex.Message
                }
            }
        } // 파일 존재함.
        else { }  // 파일 없음!
       
    }
    public static void DeleteSamsongDetailLog(int days = 100)
    {
        string folderPath = PATH_.PathDetailLog;
        if (!Directory.Exists(folderPath)) return; // 폴더가 존재하지 않음

        int count = Enum.GetNames(typeof(eDetail)).Length;
        if (count > 0) {
            string[] names = Enum.GetNames(typeof(eDetail));
            foreach (var name in names) {
                try {
                    //Console.WriteLine(name);
                    string detailPath = folderPath + name + "\\";
                    if (Directory.Exists(detailPath)) {
                        bool exists = Directory.GetFiles(detailPath, "*.log").Length > 0;
                        if (exists) {
                            var files = Directory.GetFiles(detailPath, "*.log");
                            var threshold = DateTime.Now.AddDays(-days);
                            foreach (var file in files) {
                                try {
                                    DateTime lastWriteTime = File.GetLastWriteTime(file);
                                    if (lastWriteTime < threshold) {
                                        File.Delete(file);
                                    }
                                }
                                catch (Exception ex) {
                                    SaveLogException($"삭제 실패: {file}", ex); // ex.Message
                                }
                            }
                        } // 파일 존재함.
                        else { } // 파일 없음!
                    }                    
                }
                catch (Exception ex) {
                    SaveLogException($"삭제 실패: {name}", ex); // ex.Message
                }
            }
        }
    }

    public static string GetWorkUnit() 
    {
        int iHOURS = DateTime.Now.TimeOfDay.Hours;

        if (IsSHIFT == eShift.Three) {
            if (iHOURS >= 5 && iHOURS < 14) return "A"; //06-14
            else if (iHOURS >= 14 && iHOURS < 20) return "B"; //14-22
            else return "C"; //22-06
        } //3교대조
        else if (IsSHIFT == eShift.Two) {
            if (iHOURS >= 6 && iHOURS < 20) return "A"; //06-22
            else return "B"; //22-06
        } //2교대조
        else
            return "A"; //교대없음.
    }
    public static int GetYearMountFolder(ref string[] arr)
    {
        int iYEAR = DateTime.Now.Year - 1;
        int iMONTH = DateTime.Now.Month;

        for (int i = 0; i < 12; i++) arr[i] = iYEAR.ToString() + "_" + string.Format("{0:00}", i + 1);

        iYEAR = DateTime.Now.Year;
        int idx = 12;
        for (int i = 1; i < iMONTH - 2; i++) {
            arr[idx] = iYEAR.ToString() + "_" + string.Format("{0:00}", i);
            idx += 1;
        }
        return idx;
    }
    public static string GetNowDataTime(string DELI)
    {
        string sRTN = string.Format("{0:00}", DateTime.Now.Year) + DELI + string.Format("{0:00}", DateTime.Now.Month) + DELI
                        + string.Format("{0:00}", DateTime.Now.Day) + DELI + string.Format("{0:00}", DateTime.Now.Hour) + DELI
                        + string.Format("{0:00}", DateTime.Now.Minute) + DELI + string.Format("{0:00}", DateTime.Now.Second);
        return sRTN;
    }
    public static string GetLogTag(string sID)
    {
        string sLevel = eLoginLevel.ToString();
        string sMcSts = eMCStatus.ToString();
        string sShift = GetWorkUnit();
        string sId = sID;
        string sTime = GetNowDataTime(":");
        string sRTN = sLevel + "," + sMcSts + "," + sShift + "," + sId + "," + sTime + ",";
        return sRTN;
    }
    public static string GetDirNameDate(string sPreDir) 
    {
        string s = sPreDir + DateTime.Now.Year.ToString() + "_" + string.Format("{0:00}", DateTime.Now.Month) + "\\";
        if (!Directory.Exists(s)) Directory.CreateDirectory(s);
        return s + DateTime.Now.Year.ToString() + string.Format("{0:00}", DateTime.Now.Month) + string.Format("{0:00}", DateTime.Now.Day) + "_";
    }
    public static string GetPathOperation(double dt, string preDir) 
    {
        DateTime d = DateTime.FromOADate(dt);
        string s = preDir + d.Year.ToString() + "_" + string.Format("{0:00}", d.Month) + "\\";
        return s + d.Year.ToString() + string.Format("{0:00}", d.Month) + string.Format("{0:00}", d.Day) + "_";
    }
    public static string GetLogTime(string str) 
    {
        string s = DateTime.Now.Year.ToString() + "-" + string.Format("{0:00}", DateTime.Now.Month) + "-" + string.Format("{0:00}", DateTime.Now.Day) + ETC.cspTab;
        s += string.Format("{0:00}", DateTime.Now.Hour) + ":" + string.Format("{0:00}", DateTime.Now.Minute)
          + ":" + string.Format("{0:00}", DateTime.Now.Second) + "." + string.Format("{0:00}", DateTime.Now.Millisecond)
          + ETC.cspTab + str + ETC.NewLine;
        return s;
    }
    public static string GetDate() 
    { // format : 20180909120000
        return DateTime.Now.Year.ToString() + string.Format("{0:00}", DateTime.Now.Month) + string.Format("{0:00}", DateTime.Now.Day) + string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
    }
    public static string GetData(string str) 
    {
        return DateTime.Now.Year.ToString() + str + string.Format("{0:00}", DateTime.Now.Month) + str + string.Format("{0:00}", DateTime.Now.Day);
    }
    public static string GetTime(string str)
    {
        return string.Format("{0:00}", DateTime.Now.Hour) + str + string.Format("{0:00}", DateTime.Now.Minute) + str + string.Format("{0:00}", DateTime.Now.Second);
    }

    static public bool InCmd(string cmd, string str)
    {
        if (cmd.IndexOf(str) > -1) return true;
        return false;
    }//Fend

    public static void AddLog(string s) 
    {
        sLOG = sLOG + s + " -> " + DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString() + ":" + DateTime.Now.Second + ETC.CrLf;
    }
    public static void LogHome(int m, string sACTION) 
    {
        AddLog(sACTION);
        CM.STS[m].strHome = sACTION;
    }

    public static void SaveLogException(string sMSG, Exception exc) 
    {
        string fn = GetDirNameDate(PATH_.LogEXCEPTION) + "EXCEPTION_"
            + string.Format("{0:00}", DateTime.Now.Day) + string.Format("{0:00}", DateTime.Now.Hour)
            + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second) + ".txt";

        string ss = sMSG + " | " + exc.Message + " / " + exc.ToString();
        try {
            FILE_.WR_File(fn, ss, false);
        }
        catch (Exception exp) {
            DebugPrint(exp.Message);
            return;
        }
        mLOG.Exception += GetLogTag("Exception") + sMSG + ETC.CrLf + "☞" + fn + ETC.NewLine;
    }
    public static void SaveLogPrintMessage(string sLogs, string sID) { mLOG.PringMsg += GetLogTag(sID) + sLogs + ETC.NewLine; }

    public static void Save1DData(int SavePoint, int Axis, int Count, double First, double[] Relative, double[] Correction) 
    {
        string fn = PATH_.SYSTEM + "Axis1D" + +SavePoint + ".txt";

        StreamWriter sw = new StreamWriter(fn);
        sw.WriteLine(Count + "," + Axis + "," + First); // 총카운터 , 해당축 , 시작위치 
        for (int i = 0; i < Count; i++) {
            string sVal = "";
            sVal += Relative[i].ToString() + ",";  // 상대 위치값
            sVal += Correction[i].ToString();      // 보정 수치값 
            sw.WriteLine(sVal);
        }
        sw.Close();
    }
    public static bool Load1DData(int LoadAxis)
    {
        string fn1 = "";
        string fn2 = "";
        // 메카트로링크 특성상 500 포인트가 주어짐
        if (CM.Axis1D[0] == LoadAxis) {
            fn1 = PATH_.SYSTEM + "Axis1D" + +(int)e1DState.MappingStage1 + ".txt";
            fn2 = PATH_.SYSTEM + "Axis1D" + +(int)e1DState.MappingStage2 + ".txt";
        } //MA
        else if (CM.Axis1D[1] == LoadAxis) {
            fn1 = PATH_.SYSTEM + "Axis1D" + +(int)e1DState.Spindle1Stage1 + ".txt";
            fn2 = PATH_.SYSTEM + "Axis1D" + +(int)e1DState.Spindle1Stage2 + ".txt";
        }
        else if (CM.Axis1D[2] == LoadAxis) {
            fn1 = PATH_.SYSTEM + "Axis1D" + +(int)e1DState.Spindle2Stage2 + ".txt";
            fn2 = PATH_.SYSTEM + "Axis1D" + +(int)e1DState.Spindle2Stage1 + ".txt";
        }

        if (!File.Exists(fn1)) {
            UTIL_.PrintMassage(fn1 + ETC.NewLine + "File does't exist. !", false, true);
            return false;
        }
        if (!File.Exists(fn2)) {
            UTIL_.PrintMassage(fn2 + ETC.NewLine + "File does't exist. !", false, true);
            return false;
        }

        string mStr;
        int i = 0;
        int TotalCount1 = 0;
        int Axis1 = 0;
        double First1 = 0;
        int TotalCount2 = 0;
        int Axis2;
        double First2;
        double[] dRelativePosition = new double[1000];
        double[] dCorrection = new double[1000];
        double Index;
        int NextCount = 0;
        try {
            StreamReader ReadFile1 = new StreamReader(fn1); // 시작 영역 
            while (ReadFile1.Peek() != -1) {
                mStr = ReadFile1.ReadLine();
                string[] strArray1 = mStr.Split(',');
                if (strArray1.Length <= 1) break;
                if (i == 0) {
                    TotalCount1 = Convert.ToInt16(strArray1[0]);
                    Axis1 = Convert.ToInt16(strArray1[1]);
                    First1 = Convert.ToDouble(strArray1[2]);
                }
                else {
                    dRelativePosition[i - 1] = Convert.ToDouble(strArray1[0]);
                    dCorrection[i - 1] = Convert.ToDouble(strArray1[1]);
                }
                i++;
            }
            dCorrection[0] = 0;
            Index = dRelativePosition[1]; // 처음에서 다음값을 읽어오면 피치값 
            i = 0;
            StreamReader ReadFile2 = new StreamReader(fn2); // 끝 영역 
            while (ReadFile2.Peek() != -1) {
                mStr = ReadFile2.ReadLine();
                string[] strArray1 = mStr.Split(',');
                if (strArray1.Length <= 1) break;
                if (i == 0) {
                    TotalCount2 = Convert.ToInt16(strArray1[0]);
                    Axis2 = Convert.ToInt16(strArray1[1]);
                    First2 = Convert.ToDouble(strArray1[2]);
                    NextCount = (int)Math.Truncate((First2 - First1) / Index) + 1;
                    for (int n = TotalCount1; n < NextCount; n++) {
                        dRelativePosition[n] = dRelativePosition[TotalCount1 - 1] + ((Index) * ((n - TotalCount1) + 1));
                        if (n == TotalCount1) {
                            dCorrection[n] = dCorrection[TotalCount1 - 1]; // STAGE1 마지막 보정값에서 1개 더 추가 -> 추가된 인덱스 값은 STAGE1 마지막 보정값으로 적용 !
                        }
                        else dCorrection[n] = 0; //STAGE1 마지막 보정 값 인덱스에서 STAGE2 시작 인덱스 전까지의 보정 값은 0으로 !
                    }
                }
                else {
                    dRelativePosition[NextCount + i - 1] = dRelativePosition[NextCount - 1] + Convert.ToDouble(strArray1[0]) + Index; //Convert.ToDouble(strArray1[0]);
                    dCorrection[NextCount + i - 1] = Convert.ToDouble(strArray1[1]);
                }
                i++;
            }
            dRelativePosition[NextCount + (i - 1)] = dRelativePosition[NextCount + (i - 1) - 1] + 1;
            dCorrection[NextCount + (i - 1)] = dCorrection[NextCount + (i - 1) - 1]; //0; //마지막 오차값은 0으로 해야한다
            dCorrection[NextCount + i] = 0; //마지막 오차값은 0으로 해야한다

            for (int loop = 0; loop < (NextCount + TotalCount2); loop++) {
                dRelativePosition[loop] = Index * loop;
            }

            ReadFile1.Close();
            ReadFile2.Close();
            if (CM.Axis1D[0] == LoadAxis) CM.Start1D[0] = First1; //mF.var[mF.mf1DCameraYStart] = First1;
            else if (CM.Axis1D[1] == LoadAxis) CM.Start1D[1] = First1;//mF.var[mF.mf1DSP1YStart] = First1;
            else if (CM.Axis1D[2] == LoadAxis) CM.Start1D[2] = First1;//mF.var[mF.mf1DSP2YStart] = First1;

            LAB_.SetComprmsation(Axis1, (NextCount + TotalCount2 + 1), First1, dRelativePosition, dCorrection); //1D보정 값 전달 
            return true;
        }
        catch (Exception e) {
            SaveLogException("ModLOG->Load1Ddata", e);
            MessageBox.Show("1D DATA READING FAIL !." + ETC.NewLine + e.ToString());
            return false;
        }
    }
    public static void SaveLog_1DData(string sFile, string log)
    {
        if (log == null || log == "") return;
        string sPath = GetDirNameDate(PATH_.LogMapping) + sFile;
        FILE_.WRL_File(sPath, log + ETC.CrLf, true);
    }

    public static void SaveLogSheetMappingCamPos(int ch, string sLogs, string nStage) 
    {
        if (sLogs == null || sLogs == "") return;
        string sTime = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
        string sPath = GetDirNameDate(PATH_.LogMappingCam) + sTime + "_" + nStage + "Ch" + ch.ToString() + ".csv";
        FILE_.WRL_File(sPath, sLogs + ETC.CrLf, true);
    }
    public static void SaveLogSheetSpindleCamPos(string sLogs, string stage) 
    {
        if (sLogs == null || sLogs == "") return;
        string sTime = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
        string sPath = GetDirNameDate(PATH_.LogSpindleCam) + sTime + "_Cam" + stage + ".csv";
        FILE_.WRL_File(sPath, sLogs + ETC.CrLf, true);
    }
    public static void SaveLogSheetBladePos(string sLogs, string stage) 
    {
        if (sLogs == null || sLogs == "") return;
        string sTime = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
        string sPath = GetDirNameDate(PATH_.LogBlade) + sTime + "_Blade" + stage + ".csv";
        FILE_.WRL_File(sPath, sLogs + ETC.CrLf, true);
    }
    public static void SaveLogSawingLocation(string sLogs, string stage) 
    {
        if (sLogs == null || sLogs == "") return;
        string sTime = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
        string sPath = GetDirNameDate(PATH_.LogSawingData) + sTime + "_Saw" + stage + ".csv";
        FILE_.WRL_File(sPath, sLogs + ETC.CrLf, true);
    }
    public static void SaveSawingInfo(string stage, string spindleInfo, double Y1Pos, double Y2Pos, double Z1Pos, double Z1CurPos, double Z2Pos, double Z2CurPos, double ThPos, double BeforeXPos, double XPos, string Sp1SlipData, string Sp2SlipData, string sID, bool bSlip = false) 
    {
        if (bSlip) {
            mLOG.SawingInfo += GetLogTag(sID) + stage + "," + spindleInfo + "," + Y1Pos.ToString() + "," + Y2Pos.ToString() + "," + Z1Pos.ToString() + "," + Z1CurPos.ToString() + "," + Z2Pos.ToString() + "," + Z2CurPos.ToString() + "," + ThPos.ToString() + "," + BeforeXPos.ToString() + "," + XPos.ToString() + "," + Sp1SlipData + "," + Sp2SlipData + ETC.NewLine;
        }
        else {
            mLOG.SawingInfo += GetLogTag(sID) + stage + "," + spindleInfo + "," + Y1Pos.ToString() + "," + Y2Pos.ToString() + "," + Z1Pos.ToString() + "," + Z1CurPos.ToString() + "," + Z2Pos.ToString() + "," + Z2CurPos.ToString() + "," + ThPos.ToString() + "," + BeforeXPos.ToString() + "," + XPos.ToString() + "," + "-" + "," + "-" + ETC.NewLine;
        }
    }

    public static void SaveOneDayCount(string logs, string sid) => mLOG.OneDayCount += GetLogTag(sid) + logs + "," + ETC.NewLine;

    public static void SaveUnloadingInfo(string logs, string sid) => mLOG.UnloadingInfo += GetLogTag(sid) +  logs + "," + ETC.NewLine;

    public static void SaveProcessTact(string writeTime, string lotID, string model, string ppid, string group, string recipe, int barIndex, string LDStart, string LDEnd, string LDTact, string AlingStart, string AlignEnd, string AlignTact, string Ch1Start, string Ch1End, string Ch1Tact, string Ch2Start, string Ch2End, string Ch2Tact, string CleanerStart, string CleanEnd, string CleanTact, string ULDStart, string ULDEnd, string ULDTact, string OneCycle, string ST) {
        string rtn = writeTime + '\t' + lotID + '\t' + model + '\t' + ppid + '\t' + group + '\t' + recipe + '\t' +
            barIndex.ToString() + '\t' + LDStart + '\t' + LDEnd + '\t' + LDTact + '\t' +
            AlingStart + '\t' + AlignEnd + '\t' + AlignTact + '\t' +
            Ch1Start + '\t' + Ch1End + '\t' + Ch1Tact + '\t' +
            Ch2Start + '\t' + Ch2End + '\t' + Ch2Tact + '\t' +
            CleanerStart + '\t' + CleanEnd + '\t' + CleanTact + '\t' +
            ULDStart + '\t' + ULDEnd + '\t' + ULDTact + '\t' +
            OneCycle + '\t' + ST;
            
        PATH_.LogProcessTact += rtn + ETC.NewLine;
    }

    public static void SaveACSLog(string logs, string states) 
    {
        string mc = MCName;
        string sLevel = eLoginLevel.ToString();
        string sMcSts = eMCStatus.ToString();
        string sTime = GetNowDataTime("-");
        string rtn = sTime + '\t' + states + '\t' + mc + '\t' + sMcSts + '\t' + sLevel + ETC.NewLine + logs + ETC.NewLine;
        mLOG.ACS += rtn + ETC.NewLine;
    }

    public static void SaveMonitoringLog(string logs, string states) 
    {
        string mc = MCName;
        string sLevel = eLoginLevel.ToString();
        string sMcSts = eMCStatus.ToString();
        string sTime = GetNowDataTime("-");
        string rtn = sTime + '\t' + mc + '\t' + sMcSts + '\t' + sLevel + '\t' + states + ETC.NewLine + '\t' + logs + ETC.NewLine;
        PATH_.Write_Monitoring += rtn + ETC.NewLine;
    }

    public static void SaveRemoteLog(string logs, string  memo, string sid) => mLOG.Remote += GetLogTag(sid) + logs + "," + memo + "," + CMES.svvalue.lotid + ",[" + sGroupName + "]" + sJobName + ETC.NewLine;

    public static void SaveLossDetailLog(string sFile, string log) 
    {
        if (log == null || log == "") return;
        string sPath = GetDirNameDate(PATH_.LogLossDetail) + sFile;
        FILE_.WRL_File(sPath, log, true);
    }
    public static void SaveLossReport(string logs, string sid) { mLOG.LossReport += GetLogTag(sid) + logs + "," + ETC.NewLine; }
    public static void SaveTowerMessage(string logs, string sID) { mLOG.ToewrMessage += GetLogTag(sID) + logs + "," + ETC.NewLine; }

    public static void SaveLogWarning(int nWar, string sLogs, string sID) 
    {
        if (sLogs == null) return;
        //string logs = sLogs;
        string[] sLine = sLogs.Split(ETC.CrLf);
        if (sLine.Length > 0) {
            string LOGMGS = "";
            for (int n = 0; n < sLine.Length; n++) {
                sLine[n] = sLine[n].Replace("\n", "");
                sLine[n] = sLine[n].Replace("\r", "");
                LOGMGS += sLine[n];
                if (n < sLine.Length - 1) LOGMGS += "  ";
            }
            sLogs = LOGMGS;
        }
        mLOG.WarnMsg += GetLogTag(sID) + "[" + nWar.ToString() + "] " + sLogs + ETC.NewLine;

        //string[] lines = logs.Split('\n');
        //string tmep = "";
        //for (int n = 0; n < lines.Length; n++) {
        //    tmep += lines[n] + " ";
        //}
        SaveMarsLog(CW.ConfirmG.thread, eLogTYPE.WAR, sLogs, "WARNNING");
    }
    public static void SaveLogManual(string sLogs, string sID) { mLOG.Manual += GetLogTag(sID) + sLogs + ETC.NewLine; }
    public static void SaveContactLog(string logs, string sID) { mLOG.Contact += GetLogTag(sID) + logs + ETC.NewLine; }
    public static void SaveRunDown(string logs, string sID) { mLOG.RunDown += GetLogTag(sID) + logs + ETC.NewLine; }
    public static void SaveStageCenter(string logs, string sID) { mLOG.StageCenter += GetLogTag(sID) + logs + ETC.NewLine; }
    public static void SaveRunProductOut(string logs, string sID) { mLOG.RunProductOut += GetLogTag(sID) + logs + ETC.NewLine; }
    public static void SaveDangerlog(string LOGs, string sID) { mLOG.Danger += GetLogTag(sID) + LOGs + ETC.NewLine; }
    public static void SaveSawingMovingLog(string LOGs, string sID) { mLOG.SawingMoving += GetLogTag(sID) + LOGs + ETC.NewLine; }
    public static void SaveMeasireDataLog(string sLogs, string sID) { mLOG.Measure += GetLogTag(sID) + sLogs + "," + CMES.svvalue.lotid + ",[" + sGroupName + "]" + sJobName + ETC.NewLine; }
    public static void SaveYOffsetDataLog(string LOGs, string sID) { mLOG.YOffset += GetLogTag(sID) + LOGs + "," + CMES.svvalue.lotid + ",[" + sGroupName + "]" + sJobName + ETC.NewLine; }
    public static void SaveCenterOffsetLog(double Ch1Point1, double Ch1Point2, double Ch1CP1, double Ch1CP2, double Ch1Offset, double Ch2Point1, double Ch2Point2, double Ch2CP1, double Ch2CP2, double Ch2Offset, double Sp1Exposre, double Sp2Exposre, double Ch1YIndexOffset, double Ch2YIndexOffset, string sID)
    {
        mLOG.CenterOffsetData += GetLogTag(sID) + Ch1Point1.ToString() + "," + Ch1Point2.ToString() + "," + Ch1CP1.ToString() + "," + Ch1CP2.ToString() + "," + Ch1Offset.ToString() + "," +
                                                    Ch2Point1.ToString() + "," + Ch2Point2.ToString() + "," + Ch2CP1.ToString() + "," + Ch2CP2.ToString() + "," + Ch2Offset.ToString() + "," + CMES.svvalue.lotid + ",[" + sGroupName + "]" + sJobName + "," + Sp1Exposre.ToString() + "," + Sp2Exposre.ToString() + "," + Ch1YIndexOffset.ToString() + "," + Ch2YIndexOffset.ToString() + "," + ETC.NewLine;
    }

    public static void SaveRemoteScenarioLog(string logs, string sID) { mLOG.RemoteScenario += GetNowDataTime(":") + "," + DATA_.MCName + "," + logs + ETC.NewLine; }

    public static void SaveMotionPosLog(string LOGs, string sID) { mLOG.MovePosErr += GetLogTag(sID) + LOGs + ETC.NewLine; }
    //UseLogPostion
    public static string LogPos(int m, double pos, string sFunctionName)
    {
        string sRTN = "[" + CM.Name[m] + "=" + CM.STS[m].CurrentPosition.ToString("0.000") + "->" + pos.ToString("0.000") + "]";
        if (CMC.Is[CMC.UseLogPostion] == (int)eUSE.Use) {
            if (CM.SpindleY1 == m || CM.SpindleY2 == m || CM.SpindleZ1 == m || CM.SpindleZ2 == m) {
                SaveMotionPosLog(sFunctionName + "=>" + sRTN, "");
            }
        }
        return sRTN;
    }
    public static string LogPos(int m, int pn, string sFunctionName) 
    {
        string sRTN = "[" + CM.Name[m] + "=" + CM.STS[m].CurrentPosition.ToString("0.000") + "->" + CM.DATA[m, pn].Pos.ToString("0.000") + "]";
        if (CMC.Is[CMC.UseLogPostion] == (int)eUSE.Use) {
            if (CM.SpindleY1 == m || CM.SpindleY2 == m || CM.SpindleZ1 == m || CM.SpindleZ2 == m) {
                SaveMotionPosLog(sFunctionName + "=>" + sRTN, "");
            }
        }
        return sRTN;
    }
    public static string LogPos(int m, stMoveInfo mi, string sFunctionName)
    {
        string sRTN = "[" + CM.Name[m] + "=" + CM.STS[m].CurrentPosition.ToString("0.000") + "->" + mi.Pos.ToString("0.000") + "]";
        if (CMC.Is[CMC.UseLogPostion] == (int)eUSE.Use) {
            if (CM.SpindleY1 == m || CM.SpindleY2 == m || CM.SpindleZ1 == m || CM.SpindleZ2 == m) {
                SaveMotionPosLog(sFunctionName + "=>" + sRTN, "");
            }
        }
        return sRTN;
    }
    public static string LogPos(int[] m, int[] pn, string sFunctionName)
    {
        string sRTN = "[";
        bool bLogFlog = false;
        for (int i = 0; i < m.Length; i++) {
            if (CM.SpindleY1 == m[i] || CM.SpindleY2 == m[i] || CM.SpindleZ1 == m[i] || CM.SpindleZ2 == m[i]) bLogFlog = true;

            sRTN += CM.Name[m[i]] + "=" + CM.STS[m[i]].CurrentPosition.ToString("0.000") + "->" + CM.DATA[m[i], pn[i]].Pos.ToString("0.000");
            if (i != m.Length - 1) sRTN += "/";
        }
        sRTN += "]";
        if (CMC.Is[CMC.UseLogPostion] == (int)eUSE.Use) {
            if (bLogFlog) SaveMotionPosLog(sFunctionName + "=>" + sRTN, "");
        }
        return sRTN;
    }
    public static string LogPos(int[] m, stMoveInfo[] mi, string sFunctionName)
    {
        string sRTN = "[";
        bool bLogFlog = false;
        for (int i = 0; i < m.Length; i++) {
            if (CM.SpindleY1 == m[i] || CM.SpindleY2 == m[i] || CM.SpindleZ1 == m[i] || CM.SpindleZ2 == m[i]) bLogFlog = true;

            sRTN += CM.Name[m[i]] + "=" + CM.STS[m[i]].CurrentPosition.ToString("0.000") + "->" + mi[i].Pos.ToString("0.000");
            if (i != m.Length - 1) sLOG += "/";
        }
        sRTN += "]";
        if (CMC.Is[CMC.UseLogPostion] == (int)eUSE.Use) {
            if (bLogFlog) SaveMotionPosLog(sFunctionName + "=>" + sRTN, "");
        }
        return sRTN;
    }
    public static string LogPos(int[] m, double[] p, string sFunctionName) 
    {
        string sRTN = "[";
        bool bLogFlog = false;
        for (int i = 0; i < m.Length; i++) {
            if (CM.SpindleY1 == m[i] || CM.SpindleY2 == m[i] || CM.SpindleZ1 == m[i] || CM.SpindleZ2 == m[i]) bLogFlog = true;

            sRTN += CM.Name[m[i]] + "=" + CM.STS[m[i]].CurrentPosition.ToString("0.000") + "->" + p[i].ToString("0.000");
            if (i != m.Length - 1) sLOG += "/";
        }
        sRTN += "]";
        if (CMC.Is[CMC.UseLogPostion] == (int)eUSE.Use) {
            if (bLogFlog) SaveMotionPosLog(sFunctionName + "=>" + sRTN, "");
        }
        return sRTN;
    }

    public static void SaveLogOperate(string sLogs, string sID, eEventLog eventLog = eEventLog.EVENT, bool SharlockLog = false) 
    {
        mLOG.Operate += GetLogTag(sID) + sLogs + "," + CMES.svvalue.lotid + ",[" + sGroupName + "]" + sJobName + ETC.NewLine;
        SaveMarsLog(3 /*T.Op*/, eLogTYPE.PRS, sLogs, sID);
        if (SharlockLog) SaveSherlock_Event(eventLog, sID);
    }

    #region >> acs test <<


    #endregion >> acs test <<

    public static void WriteParamLog(bool save = true) 
    {
        string sLog;
        string sData = string.Empty;
        string sDate;
        string sFN;

        if (save) {
            sLog = "Reciep : " + sGroupName + " // " + sJobName + ETC.NewLine;
            for (int m = 0; m < CM.Cnt; m++) {
                for (int p = 0; p < CM.POS; p++) {
                    if (CM.Name[m] == "" || CM.Name[m] == null || CM.PosName[m, p] == "" || CM.PosName[m, p] == null) continue;
                    sData = sData + "(" + CM.Name[m] + ")" + CM.PosName[m, p] + " LOCATION :" + CM.DATA[m, p].Pos.ToString() + ETC.NewLine +
                            "(" + CM.Name[m] + ") " + CM.PosName[m, p] + " SPEED :" + CM.DATA[m, p].Spd.ToString() + ETC.NewLine +
                            "(" + CM.Name[m] + ") " + CM.PosName[m, p] + " ACCELERATE :" + CM.DATA[m, p].Acc.ToString() + ETC.NewLine +
                            "(" + CM.Name[m] + ") " + CM.PosName[m, p] + " DECELERATE :" + CM.DATA[m, p].Dec.ToString() + ETC.NewLine +
                            "(" + CM.Name[m] + ") " + CM.PosName[m, p] + " MOVE TIME :" + CM.DATA[m, p].MoveTime.ToString() + ETC.NewLine;
                }
            }
            sLog += sData;
            sData = "";
            for (int i = 0; i < CMC.Cnt; i++) {
                if (CMC.Name[i] == null || CMC.Name[i] == "") continue;
                sData = sData + CMC.Name[i] + ":" + CMC.Is[i].ToString() + ETC.NewLine;
            }
            sLog += sData;
            sData = "";
            for (int i = 0; i < CMD.Cnt; i++) {
                if (CMD.Name[i] == null || CMD.Name[i] == "") continue;
                sData = sData + CMD.Name[i] + ":" + CMD.Is[i].ToString() + ETC.NewLine;
            }
            sLog += sData;

            //DICING 파라메타 
            sData = "";
            for (int c = 0; c < DICING_.ChannelCnt + 1; c++) {
                sData += "Channel_" + (c + 1).ToString() + " Spindle RPM Z1 : " + DICING_.Saw[c].Z1_RPM.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Spindle RPM Z2 : " + DICING_.Saw[c].Z2_RPM.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Skip First Line : " + DICING_.Saw[c].SkipFirst.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Skip Last Line : " + DICING_.Saw[c].SkipLast.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " All Skip : " + DICING_.Saw[c].AllSkip.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Add First Line : " + DICING_.Saw[c].AddFirst.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Add Last Line : " + DICING_.Saw[c].AddLast.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Mode : " + DICING_.Saw[c].Mode.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Dir : " + DICING_.Saw[c].Dir.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Sawing Speed : " + DICING_.Saw[c].Speed.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Saw Pitch : " + DICING_.Saw[c].Pitch.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Saw Pitch First Line : " + DICING_.Saw[c].CuttingLine.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Align Jump : " + DICING_.Saw[c].AlingJump.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Align Ditance : " + DICING_.Saw[c].Ditance.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Align Total : " + DICING_.Saw[c].Total.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Muti-Cut Mode : " + DICING_.Saw[c].MutiCutMode.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Saw Second Pitch : " + DICING_.Saw[c].SecondCuttingPitch.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Saw Pitch Second Line : " + DICING_.Saw[c].SecondCuttingLine.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Cutting Line Check Line Number : " + DICING_.Saw[c].InspectionLine.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Kerf Measure Check X Pitch : " + DICING_.Saw[c].KerfLineViewPitch.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Manual Blade Down Spindle1 Index : " + DICING_.Saw[c].ManualDownIndexZ1.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Manual Blade Down Spindle2 Index : " + DICING_.Saw[c].ManualDownIndexZ2.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Manual Blade Down Spindle1 Pitch : " + DICING_.Saw[c].ManualDownPitchZ1.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Manual Blade Down Spindle2 Pitch : " + DICING_.Saw[c].ManualDownPitchZ2.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Align Offset Stage1 Y Sheet Offset : " + DICING_.Saw[c].YOffset1.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Align Offset Stage2 Y Sheet Offset : " + DICING_.Saw[c].YOffset2.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Align Offset Stage1 Y Index Offset : " + DICING_.Saw[c].YIndexOffset1.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Align Offset Stage2 Y Index Offset : " + DICING_.Saw[c].YIndexOffset2.ToString() + ETC.NewLine;

                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Center Align Count : " + DICING_.Saw[c].CenterAlignCount.ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Center Align Index1 : " + DICING_.Saw[c].CenterAlignIndex[0].ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Center Align Index2 : " + DICING_.Saw[c].CenterAlignIndex[1].ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Center Align Index3 : " + DICING_.Saw[c].CenterAlignIndex[2].ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Center Align Index4 : " + DICING_.Saw[c].CenterAlignIndex[3].ToString() + ETC.NewLine;
                sData += "Channel_" + (c + 1).ToString() + " Cutting Parameter Center Align Index5 : " + DICING_.Saw[c].CenterAlignIndex[4].ToString() + ETC.NewLine;
            }
            sLog += sData;
            sDate = GetDate();
            sFN = PATH_.PathStanderdRecipe + MCName + "_" + sDate + ".txt";
            FILE_.WR_File(sFN, sLog, false);
        }
    } // 삼성 로그 저장 내용.
    public static void SaveChangeData(string sLOGS, string oldValue, string newValue, bool SharlockLog = true) 
    {
        bAutoBackUp = true;
        mLOG.ParaEvent += GetLogTag("") + sLOGS + " : " + oldValue + " -> " + newValue + "," + CMES.svvalue.lotid + ",[" + sGroupName + "]" + sJobName + ETC.NewLine;
        WriteParamLog();
        if (SharlockLog) SaveSherlock_Para(sLOGS, oldValue, newValue);
    }

    public static void SaveLogSlitData(string sLogs, string nStage) 
    {
        if (sLogs == null || sLogs == "") return;
        string sTime = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
        string sPath = GetDirNameDate(PATH_.LogSlitData) + sTime + "_SlitData_" + nStage + ".csv";
        FILE_.WRL_File(sPath, sLogs + ETC.CrLf, true);
    }
    public static void SaveLogCutMath(string sLogs, string nStage)
    {
        if (sLogs == null || sLogs == "") return;
        string sTime = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
        string sPath = GetDirNameDate(PATH_.LogCutMath) + sTime + "_CutMath_" + nStage + ".csv";
        FILE_.WRL_File(sPath, sLogs + ETC.CrLf, true);
    }

    public static void SaveCmdActNotSame(int mt, string logs) 
    {
        if (logs == "" || logs == null) return;
        string sPATH = GetDirNameDate(PATH_.LogMovePosNotSame) + "MTERROR.log";
        string sTIME = DateTime.Now.ToString("HH:mm:ss.fff");
        string sLOG_WRITE = sTIME + " - " + CM.Name[mt] + " [ " + mt.ToString("00") + " ] = " + logs.ToString();
        FILE_.WRL_File(sPATH, sLOG_WRITE, true);
    }
    public static void SaveMovingErrorLog(int mt, string sLOG) 
    {
        if (sLOG == "" || sLOG == null) return;
        string sPATH = GetDirNameDate(PATH_.LogMovingERR) + "MTERROR.log";
        string sTIME = DateTime.Now.ToString("HH:mm:ss.fff");
        string sLOG_WRITE = sTIME + " - " + CM.Name[mt] + " [ " + mt.ToString("00") + " ] = " + sLOG.ToString();
        FILE_.WRL_File(sPATH, sLOG_WRITE, true);
    }
    public static void SaveMotionErrorLog(int mt, string sLOG) 
    {
        if (sLOG == "" || sLOG == null) return;
        string sPATH = GetDirNameDate(PATH_.LogMotionERR) + "MOTIONERROR.log";
        string sTIME = DateTime.Now.ToString("HH:mm:ss.fff");
        string sLOG_WRITE = sTIME + " - " + CM.Name[mt] + " = " + sLOG;
        FILE_.WRL_File(sPATH, sLOG_WRITE, true);
    }
    public static void SaveMotionErrorLog(int[] mt, string sLOG) 
    {
        if (sLOG == "" || sLOG == null) return;
        string sPATH = GetDirNameDate(PATH_.LogMotionERR) + "MOTIONERROR.log";
        string sTIME = DateTime.Now.ToString("HH:mm:ss.fff");
        string MtName = "";
        try {
            for (int m = 0; m < mt.Length; m++) {
                MtName += MtName[m] + "//";
            }
            string sLOG_WRITE = sTIME + " - " + MtName + " = " + sLOG;
            FILE_.WRL_File(sPATH, sLOG_WRITE, true);
        }
        catch (Exception e) {
            SaveLogException("MOTION ERROR (ARRAY MOTOR) => " + sLOG, e);
        }
    }

    public static void WriteMarkLog(string fn, ref string s) 
    {
        if (s == null) return;
        if (s.Length > 4) {
            FILE_.WR_File(fn, s, true);
            s = "";
        }
    }
    public static string SaveMarsLog(int iTH, eLogTYPE LogType, string sMars, string sState, bool bSaveSkip = false) 
    {
        string sLOG = sMars + " " + sState;
        AddMessage(iTH, sLOG);
        if (!bMF) {
            if (LogType == eLogTYPE.PRS && iTH > 0) {
                LogThread[iTH].Logic = sMars + " = " + sState;
                if (sState == "START") {
                    LogThread[iTH].pfLogic.eTime = "";
                    LogThread[iTH].pfLogic.sTime = GetTime(":");
                }
                if (sState == "END") LogThread[iTH].pfLogic.eTime = GetTime(":");
            }
            if ((LogType == eLogTYPE.TRN || LogType == eLogTYPE.FNC) && iTH > 0) {
                LogThread[iTH].Action = sMars + " = " + sState;
                if (sState == "START") {
                    LogThread[iTH].pfAction.eTime = "";
                    LogThread[iTH].pfAction.sTime = GetTime(":");
                }
                if (sState == "END") LogThread[iTH].pfAction.eTime = GetTime(":");
            }

            //for (int i = 0; i < thSeqThrad.Length; i++) {
            //    if (thSeqThrad[i] == iTH) {
            //        //WriteMarsLog(iTH, LogType, sMars, sState, bSaveSkip);
            //    }
            //}
            WriteMarsLog(iTH, LogType, sMars, sState, bSaveSkip);
        }
        return sMars;
    }
    public static void WriteMarsLog(int iTH, eLogTYPE LogType, string sLOG, string sSTATE, bool bSaveSkip) 
    {
        string sDateTime = DateTime.Now.Year.ToString() + "-" + string.Format("{0:00}", DateTime.Now.Month) + "-" + string.Format("{0:00}", DateTime.Now.Day) + " " + string.Format("{0:00}", DateTime.Now.Hour) + ":" + string.Format("{0:00}", DateTime.Now.Minute) + ":" + string.Format("{0:00}", DateTime.Now.Second) + "." + string.Format("{0:000}", DateTime.Now.Millisecond) + ETC.cspTab;
        string sLogType = LogType.ToString() + ETC.cspTab;
        string sMCStatus = eMCStatus.ToString() + ETC.cspTab;
        string sDEVICE = "Machine" + ETC.cspTab; ;
        if (iTH > -1) sDEVICE = ThreadName[iTH] + ETC.cspTab;
        string sEVENT = sSTATE;
        string sMonitoringLog;

        sMonitoringLog = sDateTime + sLogType + sMCStatus + sDEVICE + sLOG + ETC.cspTab + sEVENT + ETC.NewLine; //etc.cspTab;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse && !bSaveSkip) {
                mLOG.MonitoringLog += sMonitoringLog;
            }
        }
        catch (Exception exp) {
            DebugPrint(exp.Message);
            return;
        }
    }

    public static string GetPathCenterOffset(double dt, string prDir) 
    {
        DateTime d = DateTime.FromOADate(dt);
        string s = prDir + d.Year.ToString() + "_" + string.Format("{0:00}", d.Month) + "\\";
        return s + d.Year.ToString() + string.Format("{0:00}", d.Month) + string.Format("{0:00}", d.Day) + "_";
    }
    public static void SaveCenterOffset(string lotid, string sLogs) {
        if (sLogs == null || sLogs == "") return;
        string s = PATH_.LogCenterOffset + DateTime.Now.Year.ToString() + "_" + string.Format("{0:00}", DateTime.Now.Month) + "\\" + DateTime.Now.Year.ToString() + string.Format("{0:00}", DateTime.Now.Month) + string.Format("{0:00}", DateTime.Now.Day) + "\\";
        if (!Directory.Exists(s)) Directory.CreateDirectory(s); //D:\WORK\OUTPUT\NEONTECH\NDS-7200E\LOG\CENTER OFFSET\25_03\202503010\

        string filename = lotid != "" ? lotid : string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute);
        filename += ".log";
        FILE_.WRL_File(s + filename, sLogs, true);
    }

    public static string SaveImageFolder() 
    {
        string fn = GetDirNameDate(PATH_.LogImage);
        fn += string.Format("{0:00}", DateTime.Now.Hour)
                + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second) + "_";
        return fn;
    }

    #region >> 삼성전기 SHERLOCK LOG ->
    public enum eEventLog {
        PROGRAM_START = 0,
        PROGRAM_END = 1,
        AUTORUN_START = 2,
        AUTORUN_END = 3,
        LOT_START = 4,
        LOT_END = 5,
        USER_LOGIN = 6,

        EVENT = 10, // 
    }

    public static void WriteSherlockLog(int iTH, string sLOG, string sSTATE, string stData = "-", bool bSaveSkip = false) 
    {
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse && !bSaveSkip) {
                SaveSherlock_Seq(iTH, sLOG, sSTATE, stData);
            }
        }
        catch (Exception exp) {
            LogWR_.DebugPrint(exp.Message);
            return;
        }
    }

    static public void WriteSharlockLog(string fn, ref string s)
    {
        if (s == null) return;
        if (s.Length > 4) {
            // 파일 없으면 log 초기 생성 시 
            // 1열 : "SEM_LOG_VERSION=2.0"
            // 2열 : "Datetime" + '\t' + "MachineID" + '\t' + "LogType" + '\t' + "LotID" + '\t' + "Recipe" + '\t' + "ProductID" + '\t' + "Status" + '\t' + "Scope" + '\t' + "OperationName" + '\t' + "OperationStatus" + '\t' + "Data"
            if (!File.Exists(fn)) {
                FILE_.WRL_File(fn, "SEM_LOG_VERSION=2.0", true);
                FILE_.WRL_File(fn, "Datetime" + '\t' + "MachineID" + '\t' + "LogType" + '\t' + "LotID" + '\t' + "Recipe" + '\t' + "ProductID" + '\t' + "Status" + '\t' + "Scope" + '\t' + "OperationName" + '\t' + "OperationStatus" + '\t' + "Data", true);
            }
            FILE_.WR_File(fn, s, true);
            s = "";
        }
    }

    public static string GetMoniteringLog() 
    {
        string s = PATH_.PathSeqLog + DateTime.Now.Year.ToString() + string.Format("{0:00}", DateTime.Now.Month) + string.Format("{0:00}", DateTime.Now.Day) + "\\";
        if (!Directory.Exists(s))  Directory.CreateDirectory(s); // 폴더 생성!
        return s += PATH_.MACHINE_NAME + "_" + MCName + "_" + string.Format("{0:00}", DateTime.Now.Hour) + ".log";
    }
    public static string GetSherlockDirName(string sPreDir)
    {
        string s = sPreDir;
        if (!Directory.Exists(s)) Directory.CreateDirectory(s);
        return s + DateTime.Now.Year.ToString() + string.Format("{0:00}", DateTime.Now.Month) + string.Format("{0:00}", DateTime.Now.Day) + "_";
    }
    public static void GetEqpSherlock(int thread, ref string DataTime, ref string MachineID, ref string LogType, ref string LotID, ref string Recipe, ref string ProductID, ref string Status) 
    {
        DataTime = DateTime.Now.Year.ToString() + "-" + string.Format("{0:00}", DateTime.Now.Month) + "-" + string.Format("{0:00}", DateTime.Now.Day) + " " + string.Format("{0:00}", DateTime.Now.Hour) + ":" + string.Format("{0:00}", DateTime.Now.Minute) + ":" + string.Format("{0:00}", DateTime.Now.Second) + "." + string.Format("{0:000}", DateTime.Now.Millisecond);
        MachineID = MCName;
        LogType = eMCStatus == eMachineStatus.AUTO ? "A" : "M";
        LotID = LOT.ID == "" ? "-" : LOT.ID;
        Recipe = sJobName == "" ? "-" : sJobName;
        if (thread < 0) ProductID = "-";
        else {
            int numProductID = LOT.Info[thread].Index <= 0 ? 1 : LOT.Info[thread].Index;
            ProductID = LOT.Get.Product == null || LOT.Get.Product == "" ? numProductID.ToString() : LOT.Get.Product;
        }
        string strStatus = "IDLE"; // public enum value_equipment_state : int { run = 1, idle = 2 , stop = 3, down = 4 }
        if (1 == nEqpState) strStatus = "RUN";
        else if (3 == nEqpState) strStatus = "STOP";
        else if (4 == nEqpState) strStatus = "ERRROR";
        Status = strStatus;
    }

    public static void SaveSherlock_Event(eEventLog eventLog, string State)
    {
        string strDateTime = "", strMachineID = "-", strLogType = "-", strLotID = "-", strRecipe = "-", strProductID = "-", strStatus = "-";
        GetEqpSherlock(-1, ref strDateTime, ref strMachineID, ref strLogType, ref strLotID, ref strRecipe, ref strProductID, ref strStatus);
        string strScope = "EVENT";
        string strOperationName = eventLog.ToString();
        string strOperationStatus = State;
        string strData = "-";

        string strLog = strDateTime + '\t' + strMachineID + '\t' + strLogType + '\t' + strLotID + '\t' + strRecipe + '\t' + strProductID + '\t' +
                            strStatus + '\t' + strScope + '\t' + strOperationName + '\t' + strOperationStatus + '\t' + strData + '\n';
        mLOG.Sherlock += strLog;
    }
    public static void SaveSherlock_Para(string sLog, string OldValue, string NewValue)
    {
        string strDateTime = "", strMachineID = "-", strLogType = "-", strLotID = "-", strRecipe = "-", strProductID = "-", strStatus = "-";
        GetEqpSherlock(-1, ref strDateTime, ref strMachineID, ref strLogType, ref strLotID, ref strRecipe, ref strProductID, ref strStatus);
        string strScope = "EVENT";
        string strOperationName = "PARAMETER_CHANGE";
        string strOperationStatus = "SET";

        string[] sLine = sLog.Split(' ');
        string sTemp = "";
        for (int n = 0; n < sLine.Length; n++) {
            sTemp += sLine[n];
            if (n <= sLine.Length - 2) {
                sTemp += "_";
            }
        }
        string strData = sTemp + "," + OldValue + "," + NewValue;

        string strLog = strDateTime + '\t' + strMachineID + '\t' + strLogType + '\t' + strLotID + '\t' + strRecipe + '\t' + strProductID + '\t' +
                             strStatus + '\t' + strScope + '\t' + strOperationName + '\t' + strOperationStatus + '\t' + strData + '\n';
        mLOG.Sherlock += strLog;
    }
    public static void SaveSherlock_Seq(int nThread, string sMARS, string State, string stData = "-")
    {
        string strDateTime = "", strMachineID = "-", strLogType = "-", strLotID = "-", strRecipe = "-", strProductID = "-", strStatus = "-";
        GetEqpSherlock(nThread, ref strDateTime, ref strMachineID, ref strLogType, ref strLotID, ref strRecipe, ref strProductID, ref strStatus);
        string strScore = ThreadName[nThread];

        string[] sherlockLog = sMARS.Split('[');
        string[] sLine = sherlockLog[0].Split(' '); //sMARS.Split(' ');
        string sTemp = "";
        for (int n = 0; n < sLine.Length; n++) {
            sTemp += sLine[n];
            if (n <= sLine.Length - 2) {
                sTemp += "_";
            }
        }
        string strOperationName = sTemp;
        string strOperationStatus = State;
        string strData = stData;

        string strLog = strDateTime + '\t' + strMachineID + '\t' + strLogType + '\t' + strLotID + '\t' + strRecipe + '\t' + strProductID + '\t' +
                            strStatus + '\t' + strScore + '\t' + strOperationName + '\t' + strOperationStatus + '\t' + strData + '\n';

        mLOG.Sherlock += strLog;
    }
    public static void SaveSherlock_Alarm(string sLog, string State)
    {
        string strDateTime = "", strMachineID = "-", strLogType = "-", strLotID = "-", strRecipe = "-", strProductID = "-", strStatus = "-";
        GetEqpSherlock(-1, ref strDateTime, ref strMachineID, ref strLogType, ref strLotID, ref strRecipe, ref strProductID, ref strStatus);
        string strScore = "ALARM";

        string[] sLine = sLog.Split(' ');
        string sTemp = "";
        for (int n = 0; n < sLine.Length; n++) {
            sTemp += sLine[n];
            if (n <= sLine.Length - 2) {
                sTemp += "_";
            }
        }
        string strOperationName = sTemp;
        string strOperationStatus = State;
        string strData = "-";

        string strLog = strDateTime + '\t' + strMachineID + '\t' + strLogType + '\t' + strLotID + '\t' + strRecipe + '\t' + strProductID + '\t' +
                            strStatus + '\t' + strScore + '\t' + strOperationName + '\t' + strOperationStatus + '\t' + strData + '\n';

        mLOG.Sherlock += strLog;
    }

    public static void DeleteOldDetailLog(string strPath) 
    {
        try {
            DirectoryInfo di = new DirectoryInfo(strPath);
            if (di.Exists) {
                DateTime fileCreatedTime;
                DateTime cmpTime = DateTime.ParseExact(DateTime.Now.AddDays(-30).ToString("yyyyMMdd"), "yyyyMMdd", null);
                foreach (FileInfo fi in di.GetFiles()) {
                    fileCreatedTime = fi.CreationTime;
                    if (DateTime.Compare(cmpTime, fileCreatedTime) > 0) File.Delete(fi.FullName);
                }
            }
        }
        catch (Exception) { }
    }
    public static string GetDetailDirName(eDetail Title) 
    {
        string sPath = PATH_.PathDetailLog + Title.ToString() + "\\";
        if (!Directory.Exists(sPath)) Directory.CreateDirectory(sPath);
        DeleteOldDetailLog(sPath);
        return sPath + DateTime.Now.Year.ToString() + string.Format("{0:00}", DateTime.Now.Month) + string.Format("{0:00}", DateTime.Now.Day) + string.Format("{0:00}", DateTime.Now.Hour) + "_";
    }
    static string GetDetailLog_FirstLine() 
    {
        return "SEM_LOG_VERSION=2.0" + ETC.NewLine + "Time" + '\t';
    }
    static string GetDetailLog_Time() 
    {
        return DateTime.Now.Year.ToString() + "-" + string.Format("{0:00}", DateTime.Now.Month) + "-" + string.Format("{0:00}", DateTime.Now.Day) + " " + string.Format("{0:00}", DateTime.Now.Hour) + ":" + string.Format("{0:00}", DateTime.Now.Minute) + ":" + string.Format("{0:00}", DateTime.Now.Second) + "." + string.Format("{0:000}", DateTime.Now.Millisecond) + '\t';
    }
    public static void SaveDetailLogContactTime(eDetail Title, eSpindle Spindle, string tactTime) 
    {
        bool bFirstLine = false;
        string sFile = GetDetailDirName(Title) + Spindle.ToString() + "Tact.log";
        FileInfo fi = new FileInfo(sFile);
        if (!fi.Exists) bFirstLine = true;
        string FirstLine = GetDetailLog_FirstLine() + "Contact time" + ETC.NewLine;
        string Data = GetDetailLog_Time() + tactTime;

        string Logs = FirstLine + Data;
        if (!bFirstLine) Logs = Data;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse) FILE_.WRL_File_Comma(sFile, Logs, true);
        }
        catch (Exception exp) {
            SaveLogException("SaveLogDetail Fail !", exp);
            return;
        }
    }
    public static void SaveLogDetailContact(eDetail Title, eSpindle Spindle, string oldValue, string value)
    {
        bool bFirstLine = false;
        string sFile = GetDetailDirName(Title) + Spindle.ToString() + ".log";
        FileInfo fi = new FileInfo(sFile);
        if (!fi.Exists) bFirstLine = true;
        string FirstLine = GetDetailLog_FirstLine() + "Exposure befer(mm)" + '\t' + "Exposure after(mm)" + ETC.NewLine;
        string Data = GetDetailLog_Time() + oldValue + '\t' + value;

        string Logs = FirstLine + Data;
        if (!bFirstLine) Logs = Data;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse) FILE_.WRL_File_Comma(sFile, Logs, true);
        }
        catch (Exception exp) {
            SaveLogException("SaveLogDetail Fail !", exp);
            return;
        }
    }
    public static void SaveLogDetailContactPos(eDetail Title, eSpindle Spindle, string oldValue, string value) 
    {
        bool bFirstLine = false;
        string sFile = GetDetailDirName(Title) + Spindle.ToString() + "ContactPos.log";
        FileInfo fi = new FileInfo(sFile);
        if (!fi.Exists) bFirstLine = true;
        string FirstLine = GetDetailLog_FirstLine() + "Pos befer(mm)" + '\t' + "Pos after(mm)" + ETC.NewLine;
        string Data = GetDetailLog_Time() + oldValue + '\t' + value;
        string Logs = FirstLine + Data;
        if (!bFirstLine) Logs = Data;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse) FILE_.WRL_File_Comma(sFile, Logs, true);
        }
        catch (Exception exp) {
            SaveLogException("SaveLogDetail Fail !", exp);
            return;
        }
    }
    public static void SaveLogDetailStageVac(eDetail Title, string section, string value)
    {
        bool bFirstLine = false;
        string sFile = GetDetailDirName(Title) + "StageVacuum.log";
        FileInfo fi = new FileInfo(sFile);
        if (!fi.Exists) bFirstLine = true;
        string FirstLine = GetDetailLog_FirstLine() + "Product In" + '\t' + "Vacuum Value" + ETC.NewLine;
        string Data = GetDetailLog_Time() + section + '\t' + value;

        string Logs = FirstLine + Data;
        if (!bFirstLine) Logs = Data;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse) FILE_.WRL_File_Comma(sFile, Logs, true);
        }
        catch (Exception exp) {
            SaveLogException("SaveLogDetail Fail !", exp);
            return;
        }
    }
    public static void SaveLogDetailMatching(eDetail Title, eCAM cam, string value) 
    {
        bool bFirstLine = false;
        string sFile = GetDetailDirName(Title) + "Matching.log";
        FileInfo fi = new FileInfo(sFile);
        if (!fi.Exists) bFirstLine = true;
        string FirstLine = GetDetailLog_FirstLine() + "Camera" + '\t' + "Matching" + ETC.NewLine;
        string Data = GetDetailLog_Time() + cam.ToString() + '\t' + value;

        string Logs = FirstLine + Data;
        if (!bFirstLine) Logs = Data;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse) FILE_.WRL_File_Comma(sFile, Logs, true);
        }
        catch (Exception exp) {
            SaveLogException("SaveLogDetail Fail !", exp);
            return;
        }
    }
    public static void SaveLogDetailKerf(eDetail Title, eCAM cam, string kerfdata, string value) 
    {
        bool bFirstLine = false;
        string sFile = GetDetailDirName(Title) + "KerfMeasure.log";
        FileInfo fi = new FileInfo(sFile);
        if (!fi.Exists) bFirstLine = true;
        string FirstLine = GetDetailLog_FirstLine() + "Camera" + '\t' + "Spindle1 Kerf" + '\t' + "Spindle2 Kerf" + '\t' + "Spec" + '\t' + "Kerf Rsult" + '\t' + "Kerf Value" + ETC.NewLine;
        string Data = GetDetailLog_Time() + cam.ToString() + '\t' + BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString() + '\t' + BLADE_.Data[(int)eSpindle.Sp2].Thickness.ToString() + '\t' + CMC.Is[CMC.kerfMeasureSpec].ToString() + '\t' + value + '\t' + kerfdata;
        string Logs = FirstLine + Data;
        if (!bFirstLine) Logs = Data;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse) FILE_.WRL_File_Comma(sFile, Logs, true);
        }
        catch (Exception exp) {
            SaveLogException("SaveLogDetail Fail !", exp);
            return;
        }
    }
    public static void SaveLogDetailOneCycleTime(eDetail Title, double cycleTime)
    {
        bool bFirstLine = false;
        string sFile = GetDetailDirName(Title) + "OenCycleTime.log";
        FileInfo fi = new FileInfo(sFile);
        if (!fi.Exists) bFirstLine = true;
        string FirstLine = GetDetailLog_FirstLine() + "OneCycleTime" + ETC.NewLine;
        string OneCycle = cycleTime.ToString(); //cMATH.IntToTime((long)cycleTime);
        string Data = GetDetailLog_Time() + OneCycle;

        string Logs = FirstLine + Data;
        if (!bFirstLine) Logs = Data;
        try {
            if (CMC.Is[CMC.LogSaveSkip] == (int)eUSE.NotUse) FILE_.WRL_File_Comma(sFile, Logs, true);
        }
        catch (Exception exp) {
            SaveLogException("SaveLogDetail Fail !", exp);
            return;
        }
    }
    #endregion >> 삼성전기 SHERLOCK LOG <-

    public static void WRITE_EES_ACS(bool bDefine = false) 
    {
        string tatilelog = "";

        FILE_.WRString(PATH_.ACS, "CONTROL", "INTERLOCK", "0");
        tatilelog += "CONTROL,INTERLOCK," + "0" + ETC.NewLine;

        FILE_.WRString(PATH_.ACS, "RECIPE", "REQUSET", "0");
        tatilelog += "RECIPE,REQUSET," + "0" + ETC.NewLine;
        FILE_.WRString(PATH_.ACS, "RECIPE", "REQUSET_TIME", "0");
        tatilelog += "RECIPE,REQUSET_TIME," + "0" + ETC.NewLine;

        FILE_.WRString(PATH_.ACS, "RECIPE", "LOT", CMES.m_strReadLotId);
        tatilelog += "RECIPE,LOT," + CMES.m_strReadLotId + ETC.NewLine;
        FILE_.WRString(PATH_.ACS, "RECIPE", "MODEL", CMES.m_strProductModel);
        tatilelog += "RECIPE,MODEL," + CMES.m_strProductModel + ETC.NewLine;
        FILE_.WRString(PATH_.ACS, "RECIPE", "PPID", CMES.m_strPpId);
        tatilelog += "RECIPE,PPID," + CMES.m_strPpId + ETC.NewLine;
        FILE_.WRString(PATH_.ACS, "RECIPE", "MESSAGE", "");

        tatilelog += "RECIPE,MESSAGE," + "" + ETC.NewLine;
        FILE_.WRString(PATH_.ACS, "RECIPE", "RECIPE_ID", "");
        tatilelog += "RECIPE,RECIPE_ID," + "" + ETC.NewLine;
        FILE_.WRString(PATH_.ACS, "RECIPE", "RECIPE_VAL", "");
        tatilelog += "RECIPE,RECIPE_VAL," + "" + ETC.NewLine;

        //내려 주실 레스피 파라메타
        if (bDefine) {
            string fname = PATH_.EESPara + "ACSList.csv";
            try {
                FileStream fs = new FileStream(fname, FileMode.Create);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(tatilelog);
                sw.Flush();
                sw.Close();
            }
            catch (Exception e)
            {
                SaveLogException("WRITE EES PARA LIST FAIL", e);
            }
        }
    } //test용도 초기 하나 만들어 두려고 !! 
    public static void WRITE_EES_EQP(bool bDefine = false)
    {
        string tatilelog = "";

        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "EQ_STATE", "2"); //Run = 1, Idle = 2, Stop = 3, Down = 4 
        tatilelog += "EQUIPMENT,EQ_STATE,1=RUN/2=IDLE/3=STOP/4=DOWN" + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "ALARM", "0/0"); // 발생 유무 0(미발생 또는 리셋) 1(발생) / 발생시 알람 번호 
        tatilelog += "EQUIPMENT,ALARM,0/0 [FORMAT = ALARM STATUS 0(READY) or 1(ALARM) / ALARM STATUS = 1 일경우 ALARM NUMBER]" + ETC.NewLine;

        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_ID", CMES.m_strReadLotId);
        tatilelog += "EQUIPMENT,LOT_ID," + CMES.m_strReadLotId + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_VALIDATION", "0");
        tatilelog += "EQUIPMENT,LOT_VALIDATION,0=대기/1=요청/2=완료/3=NG" + ETC.NewLine; //

        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "CUR_GROUP", sGroupName);
        tatilelog += "EQUIPMENT,CUR_GROUP," + sGroupName + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "CUR_RECIPE", sJobName);
        tatilelog += "EQUIPMENT,CUR_RECIPE," + sJobName + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "USER_ID", CMES.svvalue.userid);
        tatilelog += "EQUIPMENT,USER_ID," + CMES.svvalue.userid + ETC.NewLine;

        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_START", "");
        tatilelog += "EQUIPMENT,LOT_START," + "" + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_END", "");
        tatilelog += "EQUIPMENT,LOT_END," + "" + ETC.NewLine;

        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_IN_NO", "");
        tatilelog += "EQUIPMENT,BAR_IN_NO," + CInt.Is[CInt.InCnt].ToString() + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_IN_TIME", "");
        tatilelog += "EQUIPMENT,BAR_IN_TIME," + "" + ETC.NewLine;

        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_OUT_NO", "");
        tatilelog += "EQUIPMENT,BAR_IN_NO," + CInt.Is[CInt.OutCnt].ToString() + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_OUT_TIME", "");
        tatilelog += "EQUIPMENT,BAR_IN_TIME," + "" + ETC.NewLine;

        FILE_.WRString(PATH_.EQP, "RECIPE", "RESULT", "0"); //REDY = 0(대기상태), 요청 = 1, SUCCESS = 2(레스피 변경 완료), ERROR = 3(변경 중 에러 발생)
        tatilelog += "RECIPE,RESULT,0=READY 1=RECIPE CHANGE SUCCESS 2=RECIPE CHANGE ERROR" + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "RECIPE", "RECIPE_ERR", "0"); //REDY = 0(대기상태), 요청 = 1, SUCCESS = 1(레스피 변경 완료), ERROR = 2(변경 중 에러 발생)
        tatilelog += "RECIPE,RECIPE_ERR," + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "RECIPE", "UPDATA_TIME", ""); //2025-05-29 23:59:59.000 
        tatilelog += "RECIPE,UPDATA_TIME,RECIPE CHANGE SUCCESS TIME LOG" + ETC.NewLine;
        FILE_.WRString(PATH_.EQP, "RECIPE", "MESSAGE", "");
        tatilelog += "RECIPE,MESSAGE," + "" + ETC.NewLine;

        //변경 레스피 확인 는 PARAM.ini 파일에서 확인 바람. (변경 완료 신호 보내기 전에 PARAM.ini 파일 수정 되어 올라와 있을 거임)
        if (bDefine) {
            string fname = PATH_.EESPara + "EQPList.csv";
            try {
                FileStream fs = new FileStream(fname, FileMode.Create);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(tatilelog);
                sw.Flush();
                sw.Close();
            }
            catch (Exception e) {
                SaveLogException("WRITE EES PARA LIST FAIL", e);
            }
        }
    } // 파일 없으면 초기에 한번 만들어 주려고...
    public static void WRITE_EES_FDC(bool bDefine = false) {
        string tatilelog = "", logs = "";
        for (int n = 0; n < FDC.DATA_FDC.Length; n++) {
            FILE_.WRString(PATH_.FDC, "PARAMETERS", "SVID_" + FDC.Svid[n].ToString(), FDC.DATA_FDC[n].Value);
            logs += '\t' + "SVID_" + FDC.Svid[n].ToString() + " = " + FDC.DATA_FDC[n].Value.ToString() + '\n';
            if (bDefine) tatilelog += "SVID_" + FDC.Svid[n].ToString() + ',' + FDC.Name[n] + ETC.NewLine;
        }
        SaveACSLog(logs, "[OUT_FDC]");
        if (bDefine) {
            string fname = PATH_.EESPara + "FDCList.csv";
            try {
                FileStream fs = new FileStream(fname, FileMode.Create);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(tatilelog);
                sw.Flush();
                sw.Close();
            }
            catch (Exception e) {
                SaveLogException("WRITE EES FDC LIST FAIL", e);
            }
        }
    } // 실시간 설비에서 FDC 값 쓰기... 

    public static void EES_ACS_REAR_TIME_READING() {
        if (CMC.Is[CMC.UseACS] == (int)eUSE.NotUse) {
            CStr.Is[CStr.ACS_INTERLOCK] = "0";
            CStr.Is[CStr.ACS_REQUEST] = "0";
        }
        CBit.Is[CBit.ASCReading]        = !CBit.Is[CBit.ASCReading];
        CStr.Is[CStr.ACS_INTERLOCK]     = FILE_.RDString(PATH_.ACS, "CONTROL", "INTERLOCK", "0");
        CStr.Is[CStr.ACS_STATE]         = FILE_.RDString(PATH_.ACS, "CONTROL", "STATE", "0");
        CStr.Is[CStr.ACS_REQUEST]       = FILE_.RDString(PATH_.ACS, "RECIPE", "REQUSET", "0");
        CStr.Is[CStr.ACS_REQUEST_TIME]  = FILE_.RDString(PATH_.ACS, "RECIPE", "REQUSET_TIME", "0");
        if (CStr.Is[CStr.ACS_REQUEST] == "0") {
            CBit.Is[CBit.ASCTestRecipeChange] = false;
            if (CStr.Is[CStr.EQP_REQUEST] != "0") SetEqpResult("0", "");
        } // acs result 값 0으로 변경 하면 eqp도 자동으로 0으로 변경함.

        CStr.Is[CStr.ACS_LOSS] = FILE_.RDString(PATH_.ACS, "CONTROL", "LOSS", "0");
        if (CStr.Is[CStr.ACS_LOSS] == "0") {
            CBit.Is[CBit.LossInterface] = false;
        }        
    } //실시간으로 ACS값(상태) 리딩함.

    public static void ACS_MESSAGE() {
        CStr.Is[CStr.ACS_MESSAGE] = FILE_.RDString(PATH_.ACS, "RECIPE", "MESSAGE", "");

        string logs = '\t' + "ACS_MESSAGE = " + CStr.Is[CStr.ACS_MESSAGE];
        SaveACSLog(logs, "[IN_ACS_MESSAGE]");
    } // ACS에서 에러 발생 했을 경우 원인 라벨 읽어옴!.

    public static void EQP_Status(string value) {
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "EQ_STATE", value); // 설비 상태 보고 :Run = 1, Idle = 2, Stop = 3, Down = 4

        string logs = '\t' + "EQ_STATE = " + value;
        SaveACSLog(logs, "[OUT_EQ_STATE]");
        MachineState(value);
    } 
    public static void ChangeUserID() {
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "USER_ID", CMES.svvalue.userid); // 사용자 ID 변경 이벤트

        string logs = '\t' + "USER_ID = " + CMES.svvalue.userid;
        SaveACSLog(logs, "[OUT_USER_ID]");
    }
    public static void ChangeLotID() {
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_ID", CMES.m_strReadLotId); // LOT-ID 입력 후 LOT-VALIDATION 또는 TRACK-IN 클릭시 LOT-ID 기록.

        string logs = '\t' + "LOT_ID = " + CMES.m_strReadLotId;
        SaveACSLog(logs, "[OUT_LOT_ID]");
    }
    public static void WriteMessage(string message){
        CStr.Is[CStr.EQP_MESSAGE] = message;
        FILE_.WRString(PATH_.EQP, "RECIPE", "MESSAGE", CStr.Is[CStr.EQP_MESSAGE]);

        string logs = '\t' + "EQP_MESSAGE = " + CStr.Is[CStr.EQP_MESSAGE];
        SaveACSLog(logs, "[OUT_EQP_MESSAGE]");
    }
    public static void ChangeLotValidation(string value) {
        CStr.Is[CStr.EQP_LOTVALIDATION] = value;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_VALIDATION", CStr.Is[CStr.EQP_LOTVALIDATION]);

        string logs = '\t' + "Change Lot Validation = " + value;
        SaveACSLog(logs, "[OUT_CHANGE_LOT_VALIDATION]");
    } // LOT-VALIDATION 진행 상태 보고 (ACS하고 INTERFACE 용도)
    public static void READ_EES_ACS_LOT_VALIDATION(bool logSave = true) { 
        string pathname = PATH_.EESPara + "ACS.ini";
        CStr.Is[CStr.ACS_LOT] = FILE_.RDString(pathname, "RECIPE", "LOT", "0");
        CStr.Is[CStr.ACS_MODEL] = FILE_.RDString(pathname, "RECIPE", "MODEL", "0");
        CStr.Is[CStr.ACS_PPID] = FILE_.RDString(pathname, "RECIPE", "PPID", "0");

        if (logSave) {
            string logs = '\t' + "ACS LOT = " + CStr.Is[CStr.ACS_LOT] + ETC.NewLine + '\t' + "ACS MODLE = " + CStr.Is[CStr.ACS_MODEL] + ETC.NewLine + '\t' + "ACS PPID = " + CStr.Is[CStr.ACS_PPID];
            SaveACSLog(logs, "[IN_ACS_LOT_VALIDATION_INFO]");
        }
    }
    public static void SetEqpResult(string value, string message) {
        WriteMessage(message);
        CStr.Is[CStr.EQP_REQUEST] = value;
        FILE_.WRString(PATH_.EQP, "RECIPE", "RESULT", CStr.Is[CStr.EQP_REQUEST]);

        string logs = '\t' + "SET EQP RESULT = " + value;
        SaveACSLog(logs, "[OUT_SET_EQP_RESULT]");
    }
    public static bool ACS_RECIPE_CHANGE() {
        if  (CStr.Is[CStr.ACS_PPID] == ""){
            if (CStr.Is[CStr.EQP_REQUEST] != "2"){
                SetEqpResult("2", "PPID DOES NOT EXIST.");
            }
            UTIL_.PrintMassage("PPID DOES NOT EXIST !!" + '\n' + "ACS에서 PPID 작성하지 않습니다.", false, true);
            return false;
        }
        if (CBit.Is[CBit.ASCTestRecipeChange]) return false; //레스피 변경 중임.
        CBit.Is[CBit.ASCTestRecipeChange] = true;
        string[] RecipeName = CStr.Is[CStr.ACS_PPID].Split('/');
        string filePath;
        if (RecipeName.Length > 1){
            filePath = PATH_.GROUP + RecipeName[0] + "\\";
            if (!Directory.Exists(filePath)){
                CStr.Is[CStr.EQP_MESSAGE] = "RECIPE DOES NOT EXIST IN THE EQP.";
                EqpRecipeChangeError = true;
                return false;
            }
        }
        else {
            CStr.Is[CStr.EQP_MESSAGE] = "PPID MUST BE CHECKED. INPUT VALUE ERROR OCCURRED.";
            EqpRecipeChangeError = true;
            return false;
        }
        
        string filepath_recipe = filePath + RecipeName[1] + ".job";
        string filepath_dicing = PATH_.DEVICE + RecipeName[0] + "\\" + RecipeName[1];
        string filepath_vision = PATH_.VISION + RecipeName[0] + "\\" + RecipeName[1];
        if (!File.Exists(filepath_recipe)) {
            CStr.Is[CStr.EQP_MESSAGE] = RecipeName[0] + "//" + RecipeName[1] + " RECIPE DOES NOT EXIST IN THE EQP.";
            EqpRecipeChangeError = true;
            return false;
        }

        string OldGroupName = sGroupName;
        string OldJobName = sJobName;
        string CheckOldRecipe = OldGroupName + "/" + OldJobName;
        string NewGroupName = RecipeName[0];
        string NewJobName = RecipeName[1];
        string CheckNewRecipe = NewGroupName + "/" + NewJobName;
        //if (CheckNewRecipe == CheckOldRecipe) { }//동일한거임!
        //else {
            sCurrJobName = filepath_recipe;
            sCurrProcessName = filepath_dicing;
            sCurrVisionName = filepath_vision;

            //recipe open !
            CInt.Is[CInt.SawingCnt1] = 0;
            CInt.Is[CInt.SawingCnt2] = 0;
            FileWR_.GetDicingTotalCount();
            FILE_.WR_File(PATH_.CurrJOB, DATA_.sCurrJobName, false);
            FileWR_.LoadJobFile();
        
            AddMessage(3, "EES -> Job Changed (" + CheckOldRecipe + " -> " + CMES.m_GetPpid + ")");
            SaveLogOperate("[GEM] OPEN JOB -> " + sCurrJobName, "SET");
            SaveChangeData("RECIPE CHANGE (EES)", CheckOldRecipe, DATA_.sCurrJobName);
            if (CMC.Is[CMC.UesRecipeChageHairlineChecking] == (int)eUSE.Use){
                CBit.Is[CBit.ChkSt1_Sp1CamHirLine] = false;
                CBit.Is[CBit.ChkSt2_Sp1CamHirLine] = false;
                CBit.Is[CBit.ChkSt1_Sp2CamHirLine] = false;
                CBit.Is[CBit.ChkSt2_Sp2CamHirLine] = false;
            }
            AcsRecipeChnage(); 
        //} //레스피 오픈!

        // RECIPE ID , RECIPE VALUE 값 읽어오기.
        if (!ReadRecipePara()) {
            SetEqpResult("3", CStr.Is[CStr.EQP_MESSAGE]);
        }
        else {
            if (CStr.Is[CStr.EQP_REQUEST] != "1") {
                SetEqpResult("1", "");
            }
        }
        GetBladeThickness();
        CBit.Is[CBit.ASCTestRecipeChange] = false;
        SuccessRecipeChange = true;
        return true;
    } // ACS 레스피 변경 함수 
    
    public static void ChageRecipe() {
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "CUR_GROUP", sGroupName);
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "CUR_RECIPE", sJobName);
        FILE_.WRString(PATH_.EQP, "RECIPE", "UPDATA_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm")); //2025-05-29 23:59:59.000 

        string logs = '\t' + "EQP CHANGE REIPEC" + ETC.NewLine + '\t' + "GROUP = " + sGroupName + ETC.NewLine + '\t' + "RECIPE = " + sJobName;
        SaveACSLog(logs, "[OUT_EQP_CHANGE_RECIPE]");
    } // 설비 레스피 변경시 !

    public static int GetBladeThickness() {
        if (CMC.Is[CMC.UseACSParaWrite] == (int)eUSE.NotUse || CMC.Is[CMC.UseASC_AddPara] == (int)eUSE.NotUse) return 0;
        string pathname = PATH_.EESPara + "ACS.ini";
        CStr.Is[CStr.ACS_PARA] = FILE_.RDString(pathname, "RECIPE", "RECIPE_ID", "-");
        CStr.Is[CStr.ACS_PARA_VALUE] = FILE_.RDString(pathname, "RECIPE", "RECIPE_VAL", "-");
        if (CStr.Is[CStr.ACS_PARA] == "-" || CStr.Is[CStr.ACS_PARA_VALUE] == "-") return 2;
        string[] subPara = CStr.Is[CStr.ACS_PARA].Split(',');
        string[] subParaValue = CStr.Is[CStr.ACS_PARA_VALUE].Split(',');
        if (subPara.Length != subParaValue.Length) return -1;

        string value;
        for (int n = 0; n < subPara.Length; n++) {
            try {
                if (subPara[n] == "1028") {
                    value = subParaValue[n];
                    CDbl.Is[CDbl.RMS_Spinble1BladeThickness] = Convert.ToDouble(value);
                } //spindle1 blade thickness
                if (subPara[n] == "1029") {
                    value = subParaValue[n];
                    CDbl.Is[CDbl.RMS_Spinble2BladeThickness] = Convert.ToDouble(value);
                } //spindle2 blade thickness
            }
            catch (Exception ex) {
                SaveLogException("GetBladeThickness -> " + subPara[n] + " value = " + subParaValue[n] + " Fail !", ex);
            }
        }
        return 1;
    } // -1: acs 파라값 잘못 기록됨, 0: not use (사용중이지 않음) 1:리딩 성공! 2: rms값 없음
    public static bool ReadRecipePara() {
        if (CMC.Is[CMC.UseACSParaWrite] == (int)eUSE.NotUse) return true;
        string readRecipeLog = "";
        string pathname = PATH_.EESPara + "ACS.ini";
        CStr.Is[CStr.ACS_PARA] = FILE_.RDString(pathname, "RECIPE", "RECIPE_ID", "-");
        CStr.Is[CStr.ACS_PARA_VALUE] = FILE_.RDString(pathname, "RECIPE", "RECIPE_VAL", "-");
        if (CStr.Is[CStr.ACS_PARA] == "-" || CStr.Is[CStr.ACS_PARA_VALUE] == "-") {
            CStr.Is[CStr.EQP_MESSAGE] = "RECIP_ID OR RECIPE_VAL, THE VALUE DOES NOT EXIST.";
            ErrChangeRecipe();
            return false;
        }
        string[] subPara = CStr.Is[CStr.ACS_PARA].Split(',');
        string[] subParaValue = CStr.Is[CStr.ACS_PARA_VALUE].Split(',');
        if (subPara.Length  != subParaValue.Length) {
            CStr.Is[CStr.EQP_MESSAGE] = "PARAMTER NUMBER AND PARAMTER VALUE DO NOT MATCH.";
            ErrChangeRecipe();
            return false;
        }

        //나중에 쓰레기값 넘어올수 있기때문에 try/catch 추가 필요...?
        stInfoDicing OldCh1Saw = DICING_.Saw[0];
        stInfoDicing OldCh2Saw = DICING_.Saw[1];
        string log = "";
        string value;
        int ival;
        try {
            for (int n = 0; n < subPara.Length; n++) {
                #region >> 파라메타 <<
                if (subPara[n] == "1000") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.FileThickness].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.FileThickness, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1000 = " + value;
                } // 필름 두께 (레스피 파라 MD4)
                if (subPara[n] == "1001") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.ProductThickness].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.ProductThickness, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1001 = " + value;
                } // 소재 두께 (레스피 파라  MD5)
                if (subPara[n] == "1002") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.SelectProductSize].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1) {
                        FileWR_.WriteMDLPara(CMD.SelectProductSize, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1002 = " + value;
                } // 바 사이즈 (0:소형/ 1:확대  MD3)
                if (subPara[n] == "1003"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMC.Is[CMC.StanderdSindleMountOD].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1) {
                        FileWR_.WriteMCPara(CMC.StanderdSindleMountOD, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1003 = " + value;
                } // 스핀들 마운트 외경 (0:49.5/ 1:46.8)
                if (subPara[n] == "1004") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.ProcessContackMode].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1 || Convert.ToInt32(value) == 2 || Convert.ToInt32(value) == 3 || Convert.ToInt32(value) == 4) {
                        FileWR_.WriteMDLPara(CMD.ProcessContackMode, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1004 = " + value;
                } // 콘텍모드 (0:콘텍전/ 1:콘텍후/2:USE/3:CH/4:사용안함)
                if (subPara[n] == "1005") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.ProcessContackZ1Length].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.ProcessContackZ1Length, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1005 = " + value;
                } // 스핀들1 콘텍모드 조건 거리
                if (subPara[n] == "1006") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.ProcessContackZ2Length].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.ProcessContackZ2Length, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1006 = " + value;
                } // 스핀들2 콘텍모드 조건 거리
                if (subPara[n] == "1007") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.ProcessContackZ1Count].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.ProcessContackZ1Count, Convert.ToInt32(value));

                    readRecipeLog += '\t' + "1007 = " + value;
                } // 스핀들1 콘텍모드 조건 수량
                if (subPara[n] == "1008") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.ProcessContackZ2Count].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.ProcessContackZ2Count, Convert.ToInt32(value));

                    readRecipeLog += '\t' + "1008 = " + value;
                } // 스핀들2 콘텍모드 조건 수량
                if (subPara[n] == "1009") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.UseWarpage].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1) {
                        FileWR_.WriteMDLPara(CMD.UseWarpage, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1009 = " + value;
                } // 슬립컷모드 사용 유무 (0:미사용 / 1:사용)
                if (subPara[n] == "1010") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMC.Is[CMC.UseMeasureOption].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1){
                        FileWR_.WriteMCPara(CMC.UseMeasureOption, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1010 = " + value;
                } // 슬립컷모드 센서 0점 (0:센서값 / 1:파라메타 값 적용)
                if (subPara[n] == "1011") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.WarpageMode].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1) {
                        FileWR_.WriteMDLPara(CMD.WarpageMode, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1011 = " + value;
                } // 슬립컷 측정 모드 (0:9포인트 / 1:파라메타 포인트 적용)
                if (subPara[n] == "1012") {
                    value = subParaValue[n];
                    log = subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.OptionLineMode].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1) {
                        FileWR_.WriteMDLPara(CMD.OptionLineMode, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1012 = " + value;
                } // 슬립컷 측정 값 적용 (0:보간 제어 컷팅 / 1:평균값 컷팅)
                if (subPara[n] == "1013") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.SlitMeasureY].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.SlitMeasureY, Convert.ToInt32(value));

                    readRecipeLog += '\t' + "1013 = " + value;
                } // 슬립 컷 모드 - y방향 측정 수량
                if (subPara[n] == "1014") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.SlitMeasureX].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.SlitMeasureX, Convert.ToInt32(value));

                    readRecipeLog += '\t' + "1014 = " + value;
                } // 슬립 컷 모드 - x방향 측정 수량
                if (subPara[n] == "1015") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.SlitMeaureFirstSkipCnt].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.SlitMeaureFirstSkipCnt, Convert.ToInt32(value));

                    readRecipeLog += '\t' + "1015 = " + value;
                } // 슬립 컷 모드 - 시작 스킵 수량
                if (subPara[n] == "1016") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.SlitMeaureLastSkipCnt].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.SlitMeaureLastSkipCnt, Convert.ToInt32(value));

                    readRecipeLog += '\t' + "1016 = " + value;
                } // 슬립 컷 모드 - 끝 스킵 수량
                if (subPara[n] == "1017") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMC.Is[CMC.MeasureStartEndMargin].ToString() + "]" + '\n';
                    FileWR_.WriteMCPara(CMC.MeasureStartEndMargin, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1017 = " + value;
                } // 슬립 컷 모드 - 시작/끝 마진 길이
                if (subPara[n] == "1018") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.DepthZ1].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.DepthZ1, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1018 = " + value;
                } // 스핀들1 다이싱 블레이드 높이
                if (subPara[n] == "1019") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.DepthZ2].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.DepthZ2, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1019 = " + value;
                } // 스핀들2 다이싱 블레이드 높이
                if (subPara[n] == "1020") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.StartMarginZ1].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.StartMarginZ1, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1020 = " + value;
                } // 스핀들1 다이싱 시작 마진
                if (subPara[n] == "1021") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.StartMarginZ2].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.StartMarginZ2, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1021 = " + value;
                } // 스핀들2 다이싱 시작 마진
                if (subPara[n] == "1022") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.EndMarginZ1].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.EndMarginZ1, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1022 = " + value;
                } // 스핀들1 다이싱 끝 마진
                if (subPara[n] == "1023") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.EndMarginZ2].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.EndMarginZ2, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1023 = " + value;
                } // 스핀들2 다이싱 끝 마진
                if (subPara[n] == "1024") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.WarpageDepthZ1].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.WarpageDepthZ1, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1024 = " + value;
                } // 스핀들1 슬립컷 뎁스
                if (subPara[n] == "1025") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.WarpageDepthZ2].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.WarpageDepthZ2, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1025 = " + value;
                } // 스핀들2 슬립컷 뎁스
                if (subPara[n] == "1026") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.SampleInspectionCnt].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.SampleInspectionCnt, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1026 = " + value;
                } // 샘플 인스펙션 검사 주기

                if (subPara[n] == "1027"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.AutoManualBladeDownPitch].ToString() + "]" + '\n';
                    if (Convert.ToInt32(value) == 0 || Convert.ToInt32(value) == 1) {
                        FileWR_.WriteMDLPara(CMD.AutoManualBladeDownPitch, Convert.ToInt32(value));
                    }

                    readRecipeLog += '\t' + "1027 = " + value;
                } // 메뉴얼 블레이드 다운 모드 (0:메뉴얼 다운 / 1:오토 다움)


                if (subPara[n] == "1030") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + CMD.Is[CMD.CutTurn].ToString() + "]" + '\n';
                    FileWR_.WriteMDLPara(CMD.CutTurn, Convert.ToDouble(value));

                    readRecipeLog += '\t' + "1030 = " + value;
                }

                GetBladeThickness();
                #endregion >> 파라메타 <<

                if (subPara[n] == "2000") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + "[before=" + DICING_.ChannelCnt.ToString() + "]" + '\n';
                    DICING_.ChannelCnt = Int32.Parse(value);

                    readRecipeLog += '\t' + "2000 = " + value;
                }

                #region >> 채널0 <<
                if (subPara[n] == "2001") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[0].Z1_RPM = double.Parse(value);

                    readRecipeLog += '\t' + "2001 = " + value;
                }  // 스핀들1 rmp
                if (subPara[n] == "2002") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[0].Z2_RPM = double.Parse(value);

                    readRecipeLog += '\t' + "2002 = " + value;
                } // 스핀들2 rmp

                if (subPara[n] == "2003") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    if (Int32.Parse(value) == 0 || Int32.Parse(value) == 1 || Int32.Parse(value) == 2) {
                        DICING_.Saw[0].Mode = Int32.Parse(value);
                    }

                    readRecipeLog += '\t' + "2003 = " + value;
                } // 컷팅 모드 (0:Z1 1:Z2 2:DUAL)
                if (subPara[n] == "2004"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    if (Int32.Parse(value) == 0 || Int32.Parse(value) == 1 || Int32.Parse(value) == 2){
                        DICING_.Saw[0].Dir = Int32.Parse(value);
                    }

                    readRecipeLog += '\t' + "2004 = " + value;
                } // 컷팅 방향 (0:DOWN, 1:UP, 2:REPEAT)

                if (subPara[n] == "2005") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[0].Speed = double.Parse(value);

                    readRecipeLog += '\t' + "2005 = " + value;
                } // 컷팅 x축 속도
                if (subPara[n] == "2006") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[0].Pitch = double.Parse(value);

                    readRecipeLog += '\t' + "2006 = " + value;
                } //컷팅 피치
                if (subPara[n] == "2007") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].Total = ival;

                    readRecipeLog += '\t' + "2007 = " + value;
                } // 컷팅 수량
                if (subPara[n] == "2008") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[0].Ditance = double.Parse(value);

                    readRecipeLog += '\t' + "2008 = " + value;
                } //컷팅 거리
                if (subPara[n] == "2009") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].SkipFirst = ival;

                    readRecipeLog += '\t' + "2009 = " + value;
                } // 시작 라인 스킨 수량
                if (subPara[n] == "2010") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].SkipLast = ival;

                    readRecipeLog += '\t' + "2010 = " + value;
                } // 끝 라인 스킨 수량
                if (subPara[n] == "2011") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].AddFirst = ival;

                    readRecipeLog += '\t' + "2011 = " + value;
                } // 시작 라인 추가 컷 수량
                if (subPara[n] == "2012") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].AddLast = ival;

                    readRecipeLog += '\t' + "2012 = " + value;
                } // 끝 라인 추가 컷 수량

                if (subPara[n] == "2013") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].ManualDownIndexZ1 = ival;

                    readRecipeLog += '\t' + "2013 = " + value;
                } // 스핀들1 메뉴얼 블레이드 다운 
                if (subPara[n] == "2014") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].ManualDownIndexZ2 = ival;

                    readRecipeLog += '\t' + "2014 = " + value;
                } // 스핀들2 메뉴얼 블레이드 다운 
                if (subPara[n] == "2015") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].ManualDownPitchZ1 = ival;

                    readRecipeLog += '\t' + "2015 = " + value;
                } // 스핀들1 메뉴얼 블레이드 다운 피치 (0:0.001mm ~ 9:0.01mm)
                if (subPara[n] == "2016") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].ManualDownPitchZ2 = ival;

                    readRecipeLog += '\t' + "2016 = " + value;
                } // 스핀들2 메뉴얼 블레이드 다운  피치 (0:0.001mm ~ 9:0.01mm)

                if (subPara[n] == "2017"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[0].AllSkip = ival == 1 ? true : false;

                    readRecipeLog += '\t' + "2017 = " + value;
                } // 채널 스킵 //public bool AllSkip; 1:true
                #endregion >> 채널0 <<

                #region >> 채널1 <<
                if (subPara[n] == "3001") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[1].Z1_RPM = double.Parse(value);

                    readRecipeLog += '\t' + "3001 = " + value;
                }  // 스핀들1 rmp
                if (subPara[n] == "3002"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[1].Z2_RPM = double.Parse(value);

                    readRecipeLog += '\t' + "3002 = " + value;
                } // 스핀들2 rmp

                if (subPara[n] == "3003"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    if (Int32.Parse(value) == 0 || Int32.Parse(value) == 1 || Int32.Parse(value) == 2) {
                        DICING_.Saw[1].Mode = Int32.Parse(value);
                    }

                    readRecipeLog += '\t' + "3003 = " + value;
                } // 컷팅 모드 (0:Z1 1:Z2 2:DUAL)
                if (subPara[n] == "3004"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    if (Int32.Parse(value) == 0 || Int32.Parse(value) == 1 || Int32.Parse(value) == 2) {
                        DICING_.Saw[1].Dir = Int32.Parse(value);
                    }

                    readRecipeLog += '\t' + "3004 = " + value;
                } // 컷팅 방향 (0:DOWN, 1:UP, 2:REPEAT)

                if (subPara[n] == "3005") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[1].Speed = double.Parse(value);

                    readRecipeLog += '\t' + "3005 = " + value;
                } // 컷팅 x축 속도
                if (subPara[n] == "3006") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[1].Pitch = double.Parse(value);

                    readRecipeLog += '\t' + "3006 = " + value;
                } //컷팅 피치
                if (subPara[n] == "3007") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].Total = ival;

                    readRecipeLog += '\t' + "3007 = " + value;
                } // 컷팅 수량

                if (subPara[n] == "3008") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    DICING_.Saw[1].Ditance = double.Parse(value);

                    readRecipeLog += '\t' + "3008 = " + value;
                } //컷팅 거리
                if (subPara[n] == "3009") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].SkipFirst = ival;

                    readRecipeLog += '\t' + "3009 = " + value;
                } // 시작 라인 스킨 수량
                if (subPara[n] == "3010") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].SkipLast = ival;

                    readRecipeLog += '\t' + "3010 = " + value;
                } // 끝 라인 스킨 수량
                if (subPara[n] == "3011") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].AddFirst = ival;

                    readRecipeLog += '\t' + "3011 = " + value;
                } // 시작 라인 추가 컷 수량
                if (subPara[n] == "3012") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].AddLast = ival;

                    readRecipeLog += '\t' + "3012 = " + value;
                } // 끝 라인 추가 컷 수량

                if (subPara[n] == "3013") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].ManualDownIndexZ1 = ival;

                    readRecipeLog += '\t' + "3013 = " + value;
                } // 스핀들1 메뉴얼 블레이드 다운 
                if (subPara[n] == "3014") {
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].ManualDownIndexZ2 = ival;

                    readRecipeLog += '\t' + "3014 = " + value;
                } // 스핀들2 메뉴얼 블레이드 다운 
                if (subPara[n] == "3015"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].ManualDownPitchZ1 = ival;

                    readRecipeLog += '\t' + "3015 = " + value;
                } // 스핀들1 메뉴얼 블레이드 다운 피치 (0:0.001mm ~ 9:0.01mm)
                if (subPara[n] == "3016"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].ManualDownPitchZ2 = ival;

                    readRecipeLog += '\t' + "3016 = " + value;
                } // 스핀들2 메뉴얼 블레이드 다운  피치 (0:0.001mm ~ 9:0.01mm)

                if (subPara[n] == "3017"){
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    DICING_.Saw[1].AllSkip = ival == 1 ? true : false;

                    readRecipeLog += '\t' + "3017 = " + value;
                } // 채널 스킵 //public bool AllSkip; 1:true
                #endregion >> 채널1 <<

                #region >> SPINNER <<
                //SPINNER_.Data.Total
                //SPINNER_.Data.Nozzle[i]
                //SPINNER_.Data.Time[i]
                //SPINNER_.Data.Turn[i]
                if (subPara[n] == "4000") {
                    SPINNER_.Data.Total = 2;
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    SPINNER_.Data.Nozzle[0] = ival;

                    readRecipeLog += '\t' + "4000 = " + value;
                }
                if (subPara[n] == "4001") {
                    SPINNER_.Data.Total = 2;
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    SPINNER_.Data.Time[0] = ival;

                    readRecipeLog += '\t' + "4001 = " + value;
                }
                if (subPara[n] == "4002") {
                    SPINNER_.Data.Total = 2;
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    SPINNER_.Data.Turn[0] = ival;

                    readRecipeLog += '\t' + "4002 = " + value;
                }

                if (subPara[n] == "4003") {
                    SPINNER_.Data.Total = 2;
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    SPINNER_.Data.Nozzle[1] = ival;

                    readRecipeLog += '\t' + "4003 = " + value;
                }
                if (subPara[n] == "4004"){
                    SPINNER_.Data.Total = 2;
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    SPINNER_.Data.Time[1] = ival;

                    readRecipeLog += '\t' + "4004 = " + value;
                }
                if (subPara[n] == "4005") {
                    SPINNER_.Data.Total = 2;
                    value = subParaValue[n];
                    log += subPara[n] + "=" + value + '\n';
                    ival = int.Parse(value);
                    SPINNER_.Data.Turn[1] = ival;

                    readRecipeLog += '\t' + "4005 = " + value;
                }
                #endregion >> SPINNER <<

                readRecipeLog += ETC.NewLine;
            }
            DICING_.OldSaw = OldCh1Saw;
            FileWR_.WriteDicingData(0);
            DICING_.OldSaw = OldCh2Saw;
            FileWR_.WriteDicingData(1);
            FileWR_.WriteAcsSpindleData();
            FileWR_.ReadAllSpinnerData();
        }
        catch (Exception ex) {
            SaveLogException("ASC PARAMETER LIST FAIL - Para = " + CStr.Is[CStr.ACS_PARA]  + " / Val = " + CStr.Is[CStr.ACS_PARA_VALUE], ex);
            readRecipeLog = '\t' + ex.ToString();
        }
        FileWR_.ReadDicingData();
        WriteAcsPara();
        SetChangeRecipe();
        BackUpAcsParaList(log);

        SaveACSLog(readRecipeLog, "[IN_EQP_CHANGE_RECIPE]");
        return true;
    } // ACS에서 파라메타 값 읽어와서 서로 파라메타 다른 경우 변경 진행 함수.
    public static void WriteAcsPara() {
        string val;
        #region >> 파라메타 <<
        FILE_.WRString(PATH_.ACSPara, "PARA", "1000", CMD.Is[CMD.FileThickness].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1001", CMD.Is[CMD.ProductThickness].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1002", CMD.Is[CMD.SelectProductSize].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1003", CMC.Is[CMC.StanderdSindleMountOD].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1004", CMD.Is[CMD.ProcessContackMode].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1005", CMD.Is[CMD.ProcessContackZ1Length].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1006", CMD.Is[CMD.ProcessContackZ2Length].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1007", CMD.Is[CMD.ProcessContackZ1Count].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1008", CMD.Is[CMD.ProcessContackZ2Count].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1009", CMD.Is[CMD.UseWarpage].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1010", CMC.Is[CMC.UseMeasureOption].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1011", CMD.Is[CMD.WarpageMode].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1012", CMD.Is[CMD.OptionLineMode].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1013", CMD.Is[CMD.SlitMeasureY].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1014", CMD.Is[CMD.SlitMeasureX].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1015", CMD.Is[CMD.SlitMeaureFirstSkipCnt].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1016", CMD.Is[CMD.SlitMeaureLastSkipCnt].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1017", CMC.Is[CMC.MeasureStartEndMargin].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1018", CMD.Is[CMD.DepthZ1].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1019", CMD.Is[CMD.DepthZ2].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1020", CMD.Is[CMD.StartMarginZ1].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1021", CMD.Is[CMD.StartMarginZ2].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1022", CMD.Is[CMD.EndMarginZ1].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1023", CMD.Is[CMD.EndMarginZ2].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1024", CMD.Is[CMD.WarpageDepthZ1].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1025", CMD.Is[CMD.WarpageDepthZ2].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1026", CMD.Is[CMD.SampleInspectionCnt].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1027", CMD.Is[CMD.AutoManualBladeDownPitch].ToString());


        FILE_.WRString(PATH_.ACSPara, "PARA", "1030", CMD.Is[CMD.CutTurn].ToString());

        FILE_.WRString(PATH_.ACSPara, "PARA", "1028", CDbl.Is[CDbl.RMS_Spinble1BladeThickness].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "1029", CDbl.Is[CDbl.RMS_Spinble2BladeThickness].ToString());
        #endregion >> 파라메타 <<

        FILE_.WRString(PATH_.ACSPara, "PARA", "2000", DICING_.ChannelCnt.ToString());

        #region >> 채널0 <<
        FILE_.WRString(PATH_.ACSPara, "PARA", "2001", DICING_.Saw[0].Z1_RPM.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2002", DICING_.Saw[0].Z2_RPM.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2003", DICING_.Saw[0].Mode.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2004", DICING_.Saw[0].Dir.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2005", DICING_.Saw[0].Speed.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2006", DICING_.Saw[0].Pitch.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2007", DICING_.Saw[0].Total.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2008", DICING_.Saw[0].Ditance.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2009", DICING_.Saw[0].SkipFirst.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2010", DICING_.Saw[0].SkipLast.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2011", DICING_.Saw[0].AddFirst.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2012", DICING_.Saw[0].AddLast.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2013", DICING_.Saw[0].ManualDownIndexZ1.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2014", DICING_.Saw[0].ManualDownIndexZ2.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2015", DICING_.Saw[0].ManualDownPitchZ1.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "2016", DICING_.Saw[0].ManualDownPitchZ2.ToString());
        val = DICING_.Saw[0].AllSkip ? "1" : "0";
        FILE_.WRString(PATH_.ACSPara, "PARA", "2017", val);
        #endregion >> 채널0 <<

        #region >> 채널1 <<
        FILE_.WRString(PATH_.ACSPara, "PARA", "3001", DICING_.Saw[1].Z1_RPM.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3002", DICING_.Saw[1].Z2_RPM.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3003", DICING_.Saw[1].Mode.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3004", DICING_.Saw[1].Dir.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3005", DICING_.Saw[1].Speed.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3006", DICING_.Saw[1].Pitch.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3007", DICING_.Saw[1].Total.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3008", DICING_.Saw[1].Ditance.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3009", DICING_.Saw[1].SkipFirst.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3010", DICING_.Saw[1].SkipLast.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3011", DICING_.Saw[1].AddFirst.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3012", DICING_.Saw[1].AddLast.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3013", DICING_.Saw[1].ManualDownIndexZ1.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3014", DICING_.Saw[1].ManualDownIndexZ2.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3015", DICING_.Saw[1].ManualDownPitchZ1.ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "3016", DICING_.Saw[1].ManualDownPitchZ2.ToString());
        val = DICING_.Saw[1].AllSkip ? "1" : "0";
        FILE_.WRString(PATH_.ACSPara, "PARA", "3017", val);
        #endregion >> 채널1 <<

        #region >> SPINNER <<
        FILE_.WRString(PATH_.ACSPara, "PARA", "4000", SPINNER_.Data.Nozzle[0].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "4001", SPINNER_.Data.Time[0].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "4002", SPINNER_.Data.Turn[0].ToString());

        FILE_.WRString(PATH_.ACSPara, "PARA", "4003", SPINNER_.Data.Nozzle[1].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "4004", SPINNER_.Data.Time[1].ToString());
        FILE_.WRString(PATH_.ACSPara, "PARA", "4005", SPINNER_.Data.Turn[1].ToString());
        #endregion >> SPINNER <<

        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "PARA_UPDATA_TIME", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
    } // 현재 설비 파라메타 값 기록!
    public static void BackUpAcsParaList(string log) {
        string sFileName = PATH_.LogAcsPara;
        string sDate = GetDate();
        sFileName += sDate + ".txt";
        FILE_.WR_File(sFileName, log, false);
    } // 내가 확인 하려고 확인 용도 로그!

    public static void SetChangeRecipe() {
        FILE_.WRString(PATH_.EQP, "RECIPE", "RECIPE_ERR","0");
        FILE_.WRString(PATH_.EQP, "RECIPE", "UPDATA_TIME", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));

        SaveACSLog("0", "[OUT_SET_CHANGE_RECIPE]");
    } // lot validation에서 레스피 변경 후 파라메타 변경 후에 완료 했다고 한번 호출!.
    public static void ErrChangeRecipe() {
        FILE_.WRString(PATH_.EQP, "RECIPE", "RECIPE_ERR", "1");

        SaveACSLog("1", "[OUT_ERROR_CHANGE_RECIPE]");
    } // lot validation에서 레스피 변경 후 파라메타 변경 과정에 문제 발생시 에러 처리하려고!

    public static void SetAlarm(string value) {
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "ALARM", value); // 설비 알람 이벤트

        string logs = '\t' + "ALARM = " + value;
        SaveACSLog(logs, "[OUT_ALARM]");
    }
    public static void LotStart(string time) {
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_START", time);
        string logs = '\t' + "LOT_START = " + time;
        SaveACSLog(logs, "[OUT_LOT_START]");
        SaveRemoteLog("Lot Start", time, "");
    }
    public static void ProcessStart() {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "PROCESS_START", time);

        string logs = '\t' + "PROCESS_START = " + time;
        SaveACSLog(logs, "[OUT_PROCESS_START]");
        SaveRemoteLog("Process Start", time, "");
    }
    public static void ProcessEnd() {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "PROCESS_END", time);

        string logs = '\t' + "PROCESS_END = " + time;
        SaveACSLog(logs, "[OUT_PROCESS_END]");
        SaveRemoteLog("Process End", time, "");
    }
    public static void InBar() {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_IN_NO", CInt.Is[CInt.InCnt].ToString());
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_IN_TIME", time);

        string logs = '\t' + "BAR_IN_NO = " + CInt.Is[CInt.InCnt].ToString() + '\n' +
                   '\t' + "BAR_IN_TIME = " + time;
        SaveACSLog(logs, "[OUT_BAR_IN]");
        SaveRemoteLog("Bar In " + CInt.Is[CInt.InCnt].ToString(), time, "");
    }
    public static void OutBar(){
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_OUT_NO", CInt.Is[CInt.OutCnt].ToString());
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "BAR_OUT_TIME", time);

        string logs = '\t' + "BAR_OUT_NO = " + CInt.Is[CInt.OutCnt].ToString() + '\n' +
                   '\t' + "BAR_OUT_TIME = " + time;
        SaveACSLog(logs, "[OUT_BAR_OUT]");
        SaveRemoteLog("Bar Out " + CInt.Is[CInt.OutCnt].ToString(), time, "");
        STTact(CDbl.Is[CDbl.STTact].ToString());
    }
    public static void LotEnd() {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOT_END", time);

        string logs = '\t' + "LOT_END = " + time;
        SaveACSLog(logs, "[OUT_LOT_END]");
        SaveRemoteLog("Lot End", time, "");
    }
    public static void LossReport(string LossValue, string SubLossValue) {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOSS_ID", LossValue/* + "," + SubLossValue*/);
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOSS_SUB_ID", SubLossValue);
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "LOSS_ID_TIME", time);

        string logs = '\t' + "LOSS_ID = " + LossValue + '\n' +
                   '\t' + "LOSS_SUB_ID = " + SubLossValue + '\n' +
                   '\t' + "LOSS_ID_TIME = " + time;
        SaveACSLog(logs, "[OUT_LOT_REPORT]");
        Event_Loss(LossValue, SubLossValue);
    } // 로스보고 기록
    
    public static void NonContact_Sp1(double contactValue) {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "SP1_NON_CONTACT", contactValue.ToString());
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "SP1_NON_CONTACT_TIME", time);

        string logs = '\t' + "SP1_NON_CONTACT = " + contactValue.ToString() + '\n' +
                    '\t' + "SP1_NON_CONTACT_TIME = " + time;
        SaveACSLog(logs, "[OUT_NON_CONTACT_SP1]");
    } // 스핀들1 논콘텍 값 기록
    public static void NonContact_Sp2(double contactValue) {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "SP2_NON_CONTACT", contactValue.ToString());
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "SP2_NON_CONTACT_TIME", time);

        string logs = '\t' + "SP2_NON_CONTACT = " + contactValue.ToString() + '\n' +
                    '\t' + "SP2_NON_CONTACT_TIME = " + time;
        SaveACSLog(logs, "[OUT_NON_CONTACT_SP2]");
    } // 스핀들2 논콘텍 값 기록
    public static void NonContact_Index(string index) {
        string logs = '\t' + "NON_INDEX = " + index;
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "NON_INDEX", index); // 논콘텍 하려 갈때 테이블위에 있는 바 투입 번호 기록 !
        SaveACSLog(logs, "[OUT_NON_CONTACT_INDEX]");
    }
    public static void UldNonContactInfo(string index) {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "UNLOAD_SP1_NON_CONTACT", CMC.Is[CMC.NonContackResult[(int)eContact.Sp1]].ToString());
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "UNLOAD_SP2_NON_CONTACT", CMC.Is[CMC.NonContackResult[(int)eContact.Sp2]].ToString());
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "UNLOAD_NON_INDEX", index);
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "UNLOAD_NON_TIME", time);

        string logs = '\t' + "UNLOAD_SP1_NON_CONTACT = " + CMC.Is[CMC.NonContackResult[(int)eContact.Sp1]].ToString() + '\n' +
                    '\t' + "UNLOAD_SP2_NON_CONTACT = " + CMC.Is[CMC.NonContackResult[(int)eContact.Sp2]].ToString() + '\n' +
                    '\t' + "UNLOAD_NON_INDEX = " + index + '\n' +
                    '\t' + "UNLOAD_NON_TIME = " + time;
        SaveACSLog(logs, "[OUT_NON_CONTACT_INFO]");
    } // 언로더 스태커로 배출 후 배출 소재 정보 기록!

    public static void MesControlState(uint state) {
        string logs = '\t' + "ControlState = " + state.ToString();
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "ControlState", state.ToString()); // Offline = 0, Manual = 1, TrackIn = 2, Remote = 3
        SaveACSLog(logs, "[OUT_CONTROL_STATE]");
    }
    public static void AcsProductionType(string type) {
        string logs = '\t' + "PRODUCTION_TYPE = " + type.ToString();
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "PRODUCTION_TYPE", type.ToString()); //Product = 1, PreProduct = 2
        SaveACSLog(logs, "[OUT_PRODUCTION_TYPE]");
    }
    public static void STTact(string st) {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "ST", st);
        FILE_.WRString(PATH_.EQP, "EQUIPMENT", "ST_UPDATE_TIME", time);

        string logs = '\t' + "EQUIPMENT = " + st + '\n' +
                  '\t' + "ST_UPDATE_TIME = " + time;
        SaveACSLog(logs, "[OUT_BAR_OUT]");
    }

    // 모니터링 추가!
    public static void MCNumber() {
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", MonitorItem.MachineNo.ToString(), MCName);
        SaveMonitoringLog(MCName, "[MachineNo]");
    }
    public static void MachineState(string state) {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "EQ_STATE", state); // 설비 상태 보고 :Run = 1, Idle = 2, Stop = 3, Down = 4
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "EQ_STATE WriteTime", time);
        string logs = "EQ_STATE = " + state;
        SaveMonitoringLog(logs, "[OUT_EQ_STATE]");
    }
    public static void MachineRecipe() {
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "LOT ID", CStr.Is[CStr.ACS_LOT]);
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "MODEL", CStr.Is[CStr.ACS_MODEL]);
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "PPID", CStr.Is[CStr.ACS_PPID]);
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "GROUP", DATA_.sGroupName);
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "RECIPE", DATA_.sJobName);
    }

    public static void Event_Loss(string LossValue, string SubLossValue) {
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.Monitoring, "LOSS REPORT", "ID", LossValue);
        FILE_.WRString(PATH_.Monitoring, "LOSS REPORT", "SubID", SubLossValue);
        FILE_.WRString(PATH_.Monitoring, "LOSS REPORT", "WriteTime", time);
    }
    public static void Event_LossReset() {
        if (!CBit.Is[CBit.LossClick]) return;
        CBit.Is[CBit.LossClick] = false;
        string time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        FILE_.WRString(PATH_.Monitoring, "LOSS REPORT", "EndTime", time);
    }
    
    public static void Reset_ProcessStage() {
        StatePicker(ePk.LD, false);
        StateWorkTableMapping(eTable.Stage1, false);
        StateWorkTableMapping(eTable.Stage2, false);
        StateWorkTable(eTable.Stage1, false);
        StateWorkTable(eTable.Stage2, false);
        StateWorkCh(eTable.Stage1, 0, false);
        StateWorkCh(eTable.Stage2, 0, false);
        StatePicker(ePk.ULD, false);
        StateClenaer(false);
    }

    public static void StateWorkTableMapping(eTable stage, bool state) {
        string selectStage = eTable.Stage1 == stage ? MonitorItem.Stage1_Mapping.ToString() : MonitorItem.Stage2_Mapping.ToString();
        string work = state ? "1" : "0";
        string writeTime = eTable.Stage1 == stage ? "Stage1_MappingWriteTime" : "Stage2_MappingWriteTime";
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", selectStage, work); //작업 중 = 1, 미작업 = 0
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", writeTime, time);
        SaveMonitoringLog(work, "[" + selectStage + "]");
    }
    public static void StateWorkTable(eTable stage, bool state) {
        string selectStage = eTable.Stage1 == stage ? MonitorItem.Stage1_Saw.ToString() : MonitorItem.Stage2_Saw.ToString();
        string work = state ? "1" : "0";
        string writeTime = eTable.Stage1 == stage ? "Stage1_SawWriteTime" : "Stage2_SawWriteTime";
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", selectStage, work); //작업 중 = 1, 미작업 = 0
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", writeTime, time);
        SaveMonitoringLog(work, "[" + selectStage + "]");
    }
    public static void StateWorkCh(eTable stage, int ch, bool state) {
        string selectCh = ch == 0 ? MonitorItem.Ch1.ToString() : MonitorItem.Ch2.ToString();
        string work = state ? "1" : "0";
        string writeTime = ch == 0 ? "Ch1WriteTime" : "Ch2WriteTime";
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", selectCh, work); //작업 중 = 1, 미작업 = 0
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", writeTime, time);
        SaveMonitoringLog(work, "[" + selectCh + "]");
    }
    public static void InfoDicingChanelPara() {
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.LFeedSpeed.ToString(), DICING_.Saw[0].Speed.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.WFeedSpeed.ToString(), DICING_.Saw[1].Speed.ToString());

        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle1_ManualBladeDown_ea.ToString(), DICING_.Saw[0].ManualDownIndexZ1.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle1_ManualBladeDown_um.ToString(), (DICING_.Saw[0].ManualDownPitchZ1 + 1).ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle2_ManualBladeDown_ea.ToString(), DICING_.Saw[0].ManualDownIndexZ2.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle2_ManualBladeDown_um.ToString(), (DICING_.Saw[0].ManualDownPitchZ2 + 1).ToString());

        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle1_ManualBladeDown_ea_Ch2.ToString(), DICING_.Saw[1].ManualDownIndexZ1.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle1_ManualBladeDown_um_Ch2.ToString(), (DICING_.Saw[1].ManualDownPitchZ1 + 1).ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle2_ManualBladeDown_ea_Ch2.ToString(), DICING_.Saw[1].ManualDownIndexZ2.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Spindle2_ManualBladeDown_um_Ch2.ToString(), (DICING_.Saw[1].ManualDownPitchZ2 + 1).ToString());

        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage1_IndexOffset.ToString(), DICING_.Saw[0].YIndexOffset1.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage1_YOffset.ToString(), DICING_.Saw[0].YOffset1.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage1_IndexOffset_Ch2.ToString(), DICING_.Saw[1].YIndexOffset1.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage1_YOffset_Ch2.ToString(), DICING_.Saw[1].YOffset1.ToString());

        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage2_IndexOffset.ToString(), DICING_.Saw[0].YIndexOffset2.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage2_YOffset.ToString(), DICING_.Saw[0].YOffset2.ToString()); 
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage2_IndexOffset_Ch2.ToString(), DICING_.Saw[1].YIndexOffset2.ToString());
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.Stage2_YOffset_Ch2.ToString(), DICING_.Saw[1].YOffset2.ToString());

        string barInfo = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? "9-NINE" : "QUAD";
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", MonitorItem.BarInfomation.ToString(), barInfo);

        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "DICING PARA", "WriteTime", time);
    }

    public static void StatePicker(ePk picker, bool state) {
        string selectPicker = ePk.LD == picker ? MonitorItem.LoaderPicker.ToString() : MonitorItem.UnloaderPicker.ToString();
        string work = state ? "1" : "0";
        string writeTime = ePk.LD == picker ? "LoaderPickerWriteTime" : "UnloaderPickerWriteTime";
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", selectPicker, work); //작업 중 = 1, 미작업 = 0
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", writeTime, time);
        SaveMonitoringLog(work, "[" + selectPicker + "]");
    }
    public static void StateClenaer(bool state) {
        string work = state ? "1" : "0";
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", MonitorItem.CleanerTable.ToString(), work); //작업 중 = 1, 미작업 = 0
        FILE_.WRString(PATH_.Monitoring, "EQUIPMENT", "CleanerTableWriteTime", time);
        SaveMonitoringLog(work, "[" + MonitorItem.CleanerTable.ToString() + "]");
    }   
    
    public static void NcsMeasureValue(eSpindle spindle, double first, double second, double average) {
        string selectSpindle = eSpindle.Sp1 == spindle ? MonitorItem.Spindle1_NCS_Measurement_Value.ToString() : MonitorItem.Spindle2_NCS_Measurement_Value.ToString();
        string value = first.ToString() + "," + second.ToString() + "," + average.ToString();
        FILE_.WRString(PATH_.Monitoring, "NONCONTACT", selectSpindle, value);

        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "NONCONTACT", selectSpindle + "_WriteTime", time);
        SaveMonitoringLog(value, "[" + selectSpindle + "]");
    }

    public static void MonitoringPara(MonitorItem item, string value) {
        FILE_.WRString(PATH_.Monitoring, "REAL_TIME", item.ToString(), value.ToString());
        
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "REAL_TIME", item.ToString() + "_WriteTime", time);
        SaveMonitoringLog(item.ToString() + " => " + value.ToString(), "MONITORING LIST");
    }

    public static void MonitoringBarInfo() {
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.BladeThickness.ToString(), RecipeThickness ?? "");
        
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.SP1_BladeThickness.ToString(), BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString());
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.SP2_BladeThickness.ToString(), BLADE_.Data[(int)eSpindle.Sp2].Thickness.ToString());

        string Sp1BladeHeight = CMD.Is[CMD.UseWarpage] == (int)eUSE.Use ? CMD.Is[CMD.WarpageDepthZ1].ToString() : CMD.Is[CMD.DepthZ1].ToString();
        string Sp2BladeHeight = CMD.Is[CMD.UseWarpage] == (int)eUSE.Use ? CMD.Is[CMD.WarpageDepthZ2].ToString() : CMD.Is[CMD.DepthZ2].ToString();
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Spindle1_BladeHeight.ToString(), Sp1BladeHeight);
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Spindle2_BladeHeight.ToString(), Sp2BladeHeight);
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Spindle1_HairlineValue.ToString(), BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString());
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Spindle2_HairlineValue.ToString(), BLADE_.Data[(int)eSpindle.Sp2].Thickness.ToString());

        //옵셋
        double stage1Sp1CutOffset = CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non ? CMC.Is[CMC.Sp1St1CuttingOffset] : CMC.Is[CMC.Sp1St1ChuckOffset];
        double stage1Sp2CutOFfset = CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non ? CMC.Is[CMC.Sp2St1CuttingOffset] : CMC.Is[CMC.Sp2St1ChuckOffset];
        double stage2Sp1CutOffset = CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non ? CMC.Is[CMC.Sp1St2CuttingOffset] : CMC.Is[CMC.Sp1St2ChuckOffset];
        double stage2Sp2CutOFfset = CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non ? CMC.Is[CMC.Sp2St2CuttingOffset] : CMC.Is[CMC.Sp2St2ChuckOffset];
        if (CMD.Is[CMD.UseWarpage] == (int)eUSE.Use) {
            stage1Sp1CutOffset = CMC.Is[CMC.SlitCutSp1St1CuttingOffset];
            stage1Sp2CutOFfset = CMC.Is[CMC.SlitCutSp2St1CuttingOffset];
            stage2Sp1CutOffset = CMC.Is[CMC.SlitCutSp1St2CuttingOffset];
            stage2Sp2CutOFfset = CMC.Is[CMC.SlitCutSp2St2CuttingOffset];
        }
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Stage1Spindle1_ZOffset.ToString(), stage1Sp1CutOffset.ToString());
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Stage1Spindle2_ZOffset.ToString(), stage1Sp2CutOFfset.ToString());
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Stage2Spindle1_ZOffset.ToString(), stage2Sp1CutOffset.ToString());
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.Stage2Spindle2_ZOffset.ToString(), stage2Sp2CutOFfset.ToString());

        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.CH1_SelectSpindle.ToString(), DICING_.Saw[0].Mode.ToString());
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.CH2_SelectSpindle.ToString(), DICING_.Saw[1].Mode.ToString());
        int useStage;
        if (CMC.Is[CMC.SkipStage1] == (int)eUSE.Skip && CMC.Is[CMC.SkipStage2] == (int)eUSE.Skip) useStage = 3;
        else if (CMC.Is[CMC.SkipStage1] != (int)eUSE.Skip && CMC.Is[CMC.SkipStage2] == (int)eUSE.Skip) useStage = 0;
        else if (CMC.Is[CMC.SkipStage1] == (int)eUSE.Skip && CMC.Is[CMC.SkipStage2] != (int)eUSE.Skip) useStage = 1;
        else useStage = 2;
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", MonitorItem.UseStage.ToString(), useStage.ToString());

        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.Monitoring, "RECIPE PARA", "WriteTime", time);
    }

    public static void WriteBarTact(int th) {
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        FILE_.WRString(PATH_.BarTact, "TACT", "WRITE TIME", time);

        FILE_.WRString(PATH_.BarTact, "TACT", "LOT ID", CStr.Is[CStr.ACS_LOT]);
        FILE_.WRString(PATH_.BarTact, "TACT", "MODEL", CStr.Is[CStr.ACS_MODEL]);
        FILE_.WRString(PATH_.BarTact, "TACT", "PPID", CStr.Is[CStr.ACS_PPID]);

        FILE_.WRString(PATH_.BarTact, "TACT", "GROUP", DATA_.sGroupName);
        FILE_.WRString(PATH_.BarTact, "TACT", "RECIPE", DATA_.sJobName);

        FILE_.WRString(PATH_.BarTact, "TACT", "BAR INDEX", LOT.Info[th].Index.ToString());
        
        FILE_.WRString(PATH_.BarTact, "TACT", "LOADING START", LOT.Info[th].LoadingStart);
        FILE_.WRString(PATH_.BarTact, "TACT", "LOADING END", LOT.Info[th].LoadingEnd);
        FILE_.WRString(PATH_.BarTact, "TACT", "LOADING TACT", LOT.Info[th].LoadingTact);
        
        FILE_.WRString(PATH_.BarTact, "TACT", "ALIGN START", LOT.Info[th].AlignmentStart);
        FILE_.WRString(PATH_.BarTact, "TACT", "ALIGN END", LOT.Info[th].AlignmentEnd);
        FILE_.WRString(PATH_.BarTact, "TACT", "ALIGN TACT", LOT.Info[th].AlignmentTact);

        FILE_.WRString(PATH_.BarTact, "TACT", "CH1 START", LOT.Info[th].Ch1CutStart);
        FILE_.WRString(PATH_.BarTact, "TACT", "CH1 END", LOT.Info[th].Ch1CutEnd);
        FILE_.WRString(PATH_.BarTact, "TACT", "CH1 TACT", LOT.Info[th].Ch1CutTact);

        FILE_.WRString(PATH_.BarTact, "TACT", "CH2 START", LOT.Info[th].Ch2CutStart);
        FILE_.WRString(PATH_.BarTact, "TACT", "CH2 END", LOT.Info[th].Ch2CutEnd);
        FILE_.WRString(PATH_.BarTact, "TACT", "CH2 TACT", LOT.Info[th].Ch2CutTact);

        FILE_.WRString(PATH_.BarTact, "TACT", "BARCLEANING START", LOT.Info[th].BarCleaningStart);
        FILE_.WRString(PATH_.BarTact, "TACT", "BARCLEANING END", LOT.Info[th].BarCleaningEnd);
        FILE_.WRString(PATH_.BarTact, "TACT", "BARCLEANING TACT", LOT.Info[th].BarCleaningTact);

        FILE_.WRString(PATH_.BarTact, "TACT", "EJECT START", LOT.Info[th].EjectStart);
        FILE_.WRString(PATH_.BarTact, "TACT", "EJECT END", LOT.Info[th].EjectEnd);
        FILE_.WRString(PATH_.BarTact, "TACT", "EJECT TACT", LOT.Info[th].EjectTact);

        FILE_.WRString(PATH_.BarTact, "TACT", "ONE CYCLE", LOT.Info[th].TactTime);
        FILE_.WRString(PATH_.BarTact, "TACT", "ST", LOT.Info[th].ST);

        //로그 추가
        string logs = "BAR INDEX = " + LOT.Info[th].Index.ToString() + '\n' +

                     '\t' + "LOADING START = " + LOT.Info[th].LoadingStart + '\n' +
                     '\t' + "LOADING END = " + LOT.Info[th].LoadingEnd + '\n' +
                     '\t' + "LOADING TACT = " + LOT.Info[th].LoadingTact + '\n' +

                     '\t' + "ALIGN START = " + LOT.Info[th].AlignmentStart + '\n' +
                     '\t' + "ALIGN END = " + LOT.Info[th].AlignmentEnd + '\n' +
                     '\t' + "ALIGN TACT = " + LOT.Info[th].AlignmentTact + '\n' +

                     '\t' + "CH1 START = " + LOT.Info[th].Ch1CutStart + '\n' +
                     '\t' + "CH1 END = " + LOT.Info[th].Ch1CutEnd + '\n' +
                     '\t' + "CH1 TACT = " + LOT.Info[th].Ch1CutTact + '\n' +

                     '\t' + "CH2 START = " + LOT.Info[th].Ch2CutStart + '\n' +
                     '\t' + "CH2 END = " + LOT.Info[th].Ch2CutEnd + '\n' +
                     '\t' + "CH2 TACT = " + LOT.Info[th].Ch2CutTact + '\n' +

                     '\t' + "BARCLEANING START = " + LOT.Info[th].BarCleaningStart + '\n' +
                     '\t' + "BARCLEANING END = " + LOT.Info[th].BarCleaningEnd + '\n' +
                     '\t' + "BARCLEANING TACT = " + LOT.Info[th].BarCleaningTact + '\n' +

                     '\t' + "EJECT START = " + LOT.Info[th].EjectStart + '\n' +
                     '\t' + "EJECT END = " + LOT.Info[th].EjectEnd + '\n' +
                     '\t' + "EJECT TACT = " + LOT.Info[th].EjectTact + '\n' +

                     '\t' + "ONE CYCLE = " + LOT.Info[th].TactTime + '\n' +
                    '\t' + "ST = " + LOT.Info[th].ST + '\n';
        SaveMonitoringLog(logs, "[ProcessTact]");

        SaveProcessTact(time, CStr.Is[CStr.ACS_LOT], CStr.Is[CStr.ACS_MODEL], CStr.Is[CStr.ACS_PPID], DATA_.sGroupName, DATA_.sJobName,
            LOT.Info[th].Index, 
            LOT.Info[th].LoadingStart, LOT.Info[th].LoadingEnd, LOT.Info[th].LoadingTact, 
            LOT.Info[th].AlignmentStart, LOT.Info[th].AlignmentEnd, LOT.Info[th].AlignmentTact, 
            LOT.Info[th].Ch1CutStart, LOT.Info[th].Ch1CutEnd, LOT.Info[th].Ch1CutTact, 
            LOT.Info[th].Ch2CutStart, LOT.Info[th].Ch2CutEnd, LOT.Info[th].Ch2CutTact, 
            LOT.Info[th].BarCleaningStart, LOT.Info[th].BarCleaningEnd, LOT.Info[th].BarCleaningTact, 
            LOT.Info[th].EjectStart, LOT.Info[th].EjectEnd, LOT.Info[th].EjectTact, 
            LOT.Info[th].TactTime, LOT.Info[th].ST);
    }
}
