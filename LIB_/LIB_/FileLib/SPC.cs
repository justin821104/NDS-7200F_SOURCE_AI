using LIB_.DEFINE;
using Object;
using System;
using System.IO;
using System.Windows.Forms;

public class SPC_ : DATA_
{
    public eMachineStatus STATE, BEFORE_STATE;
    public int ERR_OVERTIME = 0;
    public int WAIT_RUNTIME = 0;
    public int BEFORE_TIME = 0;

    //리셋
    int oldLogDelay = DateTime.Now.Hour;
    DateTime lastReset = DateTime.Today;

    public void Load()
    {
        double sDATE = DateTime.Now.ToOADate();
        string WORK_UNIT = LogWR_.GetWorkUnit();
        string FileName = LogWR_.GetPathOperation(sDATE, PATH_.LogSPC) + WORK_UNIT + "_SPC.csv";

        if (File.Exists(FileName))
        {
            string[] sFIRST = File.ReadAllText(FileName).Split(ETC.CrLf);
            try
            {
                string[] sSECOND = sFIRST[1].Split(',');

                oSPC.nWorkTime = int.Parse(sSECOND[0]);
                oSPC.nRunTime = int.Parse(sSECOND[1]);
                oSPC.nStopTime = int.Parse(sSECOND[2]);
                oSPC.nPauseTime = int.Parse(sSECOND[3]);
                oSPC.nErrorTime = int.Parse(sSECOND[4]);
                oSPC.nRunWaitTime = int.Parse(sSECOND[5]);
                oSPC.nRunDownTime = int.Parse(sSECOND[6]);
                oSPC.nPauseCount = int.Parse(sSECOND[7]);
            }
            catch (Exception ex) { MessageBox.Show("CLS_SPC -> LOAD_SPC FAIL" + ETC.NewLine + ex.ToString()); }
        }
    }
    void Save()
    {
        string sTitle = "설비 온-시간,가동시간,정지시간,순간정지시간,고장시간,가동대기시간,런-다운시간,순간정지횟수" + ETC.CrLf;
        string sVal = string.Empty;

        sVal += oSPC.nWorkTime.ToString() + ",";
        sVal += oSPC.nRunTime.ToString() + ",";
        sVal += oSPC.nStopTime.ToString() + ",";
        sVal += oSPC.nPauseTime.ToString() + ",";
        sVal += oSPC.nErrorTime.ToString() + ",";
        sVal += oSPC.nRunWaitTime.ToString() + ",";
        sVal += oSPC.nRunDownTime.ToString() + ",";
        sVal += oSPC.nPauseCount.ToString() + ",";

        string wookUnit = LogWR_.GetWorkUnit();
        string fn = LogWR_.GetDirNameDate(PATH_.LogSPC) + wookUnit + "_SPC.csv";
        FILE_.WR_File(fn, sTitle + sVal, false);
    }
    void Clean()
    {
        oSPC.nWorkTime = 0;
        oSPC.nRunTime = 0;
        oSPC.nStopTime = 0;
        oSPC.nPauseTime = 0;
        oSPC.nErrorTime = 0;
        oSPC.nRunWaitTime = 0;
        oSPC.nRunDownTime = 0;
        oSPC.nPauseCount = 0;
        CInt.Is[CInt.ErrorCount] = 0;
        LogWR_.AddMessage(3, "CLEAN SPC");
    }
    public void LoadData(DateTime dt, string WorkUnit)
    {
        double sDATE = dt.ToOADate();
        string fn = LogWR_.GetPathOperation(sDATE, PATH_.LogSPC) + WorkUnit + "_SPC.csv";
        if (File.Exists(fn)) {
            string[] sFIRST = File.ReadAllText(fn).Split(ETC.CrLf);
            if (sFIRST.Length < 2) return;
            string[] sSECOND = sFIRST[1].Split(',');
            try {
                dateSPC.nWorkTime += int.Parse(sSECOND[0]);
                dateSPC.nRunTime += int.Parse(sSECOND[1]);
                dateSPC.nStopTime += int.Parse(sSECOND[2]);
                dateSPC.nPauseTime += int.Parse(sSECOND[3]);
                dateSPC.nErrorTime += int.Parse(sSECOND[4]);
                dateSPC.nRunWaitTime += int.Parse(sSECOND[5]);
                dateSPC.nRunDownTime += int.Parse(sSECOND[6]);
                dateSPC.nPauseCount += int.Parse(sSECOND[7]);
            }
            catch (Exception exp) { LogWR_.SaveLogException("CLS_SPC->LD_SPC_DATE", exp); }
        }
    }

    public void Run()
    {
        TactTime.iDay = DateTime.Now.Day;
        STATE = eMCStatus;
        oSPC.nWorkTime += 1;
        if ((STATE == eMachineStatus.EMSSTOP || STATE == eMachineStatus.ERRSTOP) && (BEFORE_STATE != eMachineStatus.EMSSTOP && BEFORE_STATE != eMachineStatus.ERRSTOP))
        {
            oSPC.nPauseCount += 1;
            oSPC.nContinueRunTime = 0;
            ERR_OVERTIME = 0;
        } // 순간 정지 횟수.
        if (STATE == eMachineStatus.AUTO)
        {
            ERR_OVERTIME = 0;
            oSPC.nRunTime += 1;
            oSPC.nContinueRunTime += 1;
            if (!bWaitProduct) WAIT_RUNTIME = 0;
            else
            {
                WAIT_RUNTIME += 1;
                if (WAIT_RUNTIME > (60 * 5)) oSPC.nRunDownTime += 1; //5분초과
                else oSPC.nRunWaitTime += 1;
            }
        } // AUTO-RUN 상태
        else {
            oSPC.nStopTime += 1;

            // 설비안에 자재 있으면 
            if (CBit.Is[CBit.LDPkrMask] || CBit.Is[CBit.Stage1SheetOutReq] || CBit.Is[CBit.Stage2SheetOutReq] || CBit.Is[CBit.Stage1Mask] || CBit.Is[CBit.Stage2Mask] || CBit.Is[CBit.CleanerTableCleaning]) { CDbl.Is[CDbl.BarNotRunTime]++; } // 자재 있음!
            else { } // 자재 없음
        }
        if (STATE == eMachineStatus.EMSSTOP || STATE == eMachineStatus.ERRSTOP)
        {
            ERR_OVERTIME += 1;
            oSPC.nContinueRunTime = 0;
            if (ERR_OVERTIME > (60 * 5)) oSPC.nErrorTime += 1; //5분초과
            else oSPC.nPauseTime += 1;
        } // 에러 발생

        //SPC 결과
        oSPC.WorkTime = cMATH.IntToTime(oSPC.nWorkTime);
        oSPC.RunTime = cMATH.IntToTime(oSPC.nRunTime) + cMATH.GetRate(oSPC.nWorkTime, oSPC.nRunTime);
        oSPC.StopTime = cMATH.IntToTime(oSPC.nStopTime) + cMATH.GetRate(oSPC.nWorkTime, oSPC.nStopTime);
        oSPC.PauseTime = cMATH.IntToTime(oSPC.nPauseTime) + cMATH.GetRate(oSPC.nWorkTime, oSPC.nPauseTime);
        oSPC.ErrorTime = cMATH.IntToTime(oSPC.nErrorTime) + cMATH.GetRate(oSPC.nWorkTime, oSPC.nErrorTime);
        oSPC.RunWaitTime = cMATH.IntToTime(oSPC.nRunWaitTime) + cMATH.GetRate(oSPC.nWorkTime, oSPC.nRunWaitTime);
        oSPC.RunDownTime = cMATH.IntToTime(oSPC.nRunDownTime) + cMATH.GetRate(oSPC.nWorkTime, oSPC.nRunDownTime);
        oSPC.PauseCount = oSPC.nPauseCount.ToString();

        Save();
        LogWR_.SaveLog(); // 설비 로그 자장!

        if (oldLogDelay != DateTime.Now.Hour) {
            LogWR_.DeleteOldLogs();
            LogWR_.DeleteLogFolders();

            LogWR_.DeleteSamsongLog();
            LogWR_.DeleteSamsongDetailLog();
            oldLogDelay = DateTime.Now.Hour;
        } // 과거 로그 삭제 1시간에 한번씩만 확인

        if (BEFORE_TIME != DateTime.Now.Hour && DateTime.Now.Hour == START_HOUR) Clean(); 
        BEFORE_STATE = eMCStatus;
        BEFORE_TIME = DateTime.Now.Hour;

        if (lastReset != DateTime.Today) {
            LogWR_.SaveOneDayCount(lastReset.ToString() + '\t' + "InCount = " + CInt.Is[CInt.OneDay_InCnt].ToString() + "/ OutCount = " + CInt.Is[CInt.OneDay_OutCnt].ToString(), "");
            FileWR_.ResetOneDayCount();
            lastReset = DateTime.Today;
        }
    }
}