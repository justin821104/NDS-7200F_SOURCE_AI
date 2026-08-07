using LIB_.DEFINE;
using LIB_.RESOURCE;
using Object;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class LOG : Form
    {
        int[] arrTEMP;
        public int LogPAGE = -1;
        DateTime dt;
        DataGridView DGV;
        private stERR[] cERR = new stERR[10000];
        private stERR[] rERR = new stERR[10000];
        int pos = 0;
        bool UpdateFlag = false;
        double sDate = 0;
        double eDate = 0;
        int CntValid = 0;
        int eNUM = 0;
        int idx = 0;
        string sAll = string.Empty;
        string sUnit = string.Empty;
        double[] yVAL = new double[6];
        string sCALENDAR = string.Empty;
        string sYEAR = string.Empty;
        string sMONTH = string.Empty;
        string sDAY = string.Empty;
        string sFile = string.Empty;
        string sPath = string.Empty;
        public bool bFRM_VIEW = false;
        void INI_GRIDVIEW()
        {
            gridError.RowCount = 10;
            for (int i = 0; i < gridError.RowCount; i++)
            {
                gridError.Rows[i].Cells[0].Value = i.ToString();
            }

            gridHistory.RowCount = 1;
            for (int i = 0; i < gridHistory.RowCount; i++)
            {
                gridHistory.Rows[i].Cells[0].Value = i.ToString();
            }

            gridPara.RowCount = 1;
            for (int i = 0; i < gridPara.RowCount; i++)
            {
                gridPara.Rows[i].Cells[0].Value = i.ToString();
            }

            //CENTER OFFSET 
            lbCh1_1PointOffset.Text = "";
            lbCh1_2PointOffset.Text = "";
            lbCh1_Center1P.Text = "";
            lbCh1_Center2P.Text = "";
            lbCh1_CenterOffset.Text = "";

            lbCh2_1PointOffset.Text = "";
            lbCh2_2PointOffset.Text = "";
            lbCh2_Center1P.Text = "";
            lbCh2_Center2P.Text = "";
            lbCh2_CenterOffset.Text = "";
        }

        public LOG()
        {
            InitializeComponent();
            INI_GRIDVIEW();

            #region Event>>
            btnLOG_0.Click += LOG_CLICK;
            btnLOG_4.Click += LOG_CLICK;
            btnLOG_1.Click += LOG_CLICK;
            btnLOG_3.Click += LOG_CLICK;
            btnLOG_2.Click += LOG_CLICK;
            btnLOG_6.Click += LOG_CLICK;
            btnLOG_5.Click += LOG_CLICK;
            btnLOG_7.Click += LOG_CLICK;
            btnLOG_8.Click += LOG_CLICK;
            btnLOG_9.Click += LOG_CLICK;
            btnLOG_10.Click += LOG_CLICK;
            btnLOG_11.Click += LOG_CLICK;
            btnLOG_12.Click += LOG_CLICK;

            swLogView.Click += (sender, e) => LogView_Click(swLogView);
            swSave.Click += (sender, e) => LogSAVE(swSave);
            #endregion
        }

        public void SetTextLanguage()
        {
            btnLOG_0.Text = Str.btnLOG_0;
            btnLOG_4.Text = Str.btnLOG_4;
            btnLOG_1.Text = Str.btnLOG_1;
            btnLOG_3.Text = Str.btnLOG_3;
            btnLOG_2.Text = Str.btnLOG_2;
            btnLOG_6.Text = Str.btnLOG_6;
            btnLOG_5.Text = Str.btnLOG_5;
            btnLOG_7.Text = Str.btnLOG_7;
            btnLOG_8.Text = Str.btnLOG_8;
            btnLOG_9.Text = Str.btnLOG_9;
            swLogView.Text = Str.swLogView;
            swSave.Text = Str.CSVSAVE;
        }

        public void INI()
        {
            if (LogPAGE < 0) LOG_CLICK(btnLOG_0, EventArgs.Empty);

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            bFRM_VIEW = true;
            tmrHISTORY.Enabled = true;
            Show();
            BringToFront();
        }

        void LogSAVE(object sender)
        {
            if (SD.ShowDialog() == DialogResult.Cancel) return;
            string sPath = SD.FileName;

            if (LogPAGE == 0) DGV = gridHistory;
            else if (LogPAGE == 1) DGV = gridPara;
            else if (LogPAGE == 3) DGV = dgvManual;
            else if (LogPAGE == 4) DGV = dgvWarning;
            else if (LogPAGE == 5) DGV = dgvProcess;
            else if (LogPAGE == 6) DGV = dgwEvent;
            else if (LogPAGE == 7) DGV = gridMeasure;
            else if (LogPAGE == 10) DGV = dgvCenterOffset;
            else return;
            if (DGV == null || DGV.RowCount == 0) return;

            //using (StreamWriter writer = new StreamWriter(sPath, false, /*Encoding.GetEncoding("euc - kr""shift_jis")) */ Encoding.UTF8)){
            //    int rowCount = DGV.Rows.Count;
            //    if (DGV.AllowUserToAddRows == true) rowCount = rowCount - 1;
            //    for (int i = 0; i < rowCount; i++){
            //        List<string> strList = new List<string>();
            //        for (int j = 0; j < DGV.Columns.Count; j++){
            //            strList.Add(DGV[j, i].Value.ToString());
            //        }
            //        string[] strArray = strList.ToArray();
            //        strCsvData += string.Join(",", strArray);
            //        string strCsvData += ETC.NewLine;
            //        writer.WriteLine(strCsvData);
            //    }
            //    writer.Close();
            //}

            string fname = sPath + ".csv";
            int rowCount = DGV.Rows.Count;
            if (DGV.AllowUserToAddRows == true) rowCount -= 1;
            string strCsvData = "";
            for (int i = 0; i < rowCount; i++)
            {
                List<string> strList = new List<string>();
                for (int j = 0; j < DGV.Columns.Count; j++)
                {
                    if (DGV[j, i].Value == null) DGV[j, i].Value = 0;
                    strList.Add(DGV[j, i].Value.ToString());
                }
                string[] strArray = strList.ToArray();
                strCsvData += string.Join(",", strArray);
                strCsvData += ETC.NewLine;
            }

            try
            {
                FileStream fs = new FileStream(fname, FileMode.Append);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(strCsvData);
                sw.Flush();
                sw.Close();
            }
            catch (Exception e)
            {
                LogWR_.SaveLogException("WRITE LOG FAIL", e);
            }
        }

        void RESET_SCREEN_CHANGE()
        {
            for (int i = 0; i < 15; i++)
            {
                Button bt = Controls.Find("btnLOG_" + i.ToString(), true).FirstOrDefault() as Button;
                if (bt != null)
                {
                    bt.ForeColor = Color.Black;
                    bt.BackColor = Color.White;
                }
            }
        }
        void SUB_SCREEN_CHANGE(int nPage)
        {
            RESET_SCREEN_CHANGE();
            Button bt = Controls.Find("btnLOG_" + nPage.ToString(), true).FirstOrDefault() as Button;
            if (bt != null)
            {
                bt.ForeColor = Color.Black;
                bt.BackColor = Color.LightSkyBlue; //Color.SeaShell;
            }
            tcMTPAGE.SelectedIndex = nPage;
        }

        private void LOG_CLICK(object sender, EventArgs e)
        {
            Button nBTN = sender as Button;
            SUB_SCREEN_CHANGE(Convert.ToInt32(nBTN.Tag));
            LogPAGE = Convert.ToInt32(nBTN.Tag);
        }
        private void LogView_Click(object sender)
        {
            FileWR_.WriteOneDayCount();
            if (LogPAGE == 0) VIEW_ERROR();
            if (LogPAGE == 1) VIEW_TEACHING();
            if (LogPAGE == 2) VIEW_SPC();
            if (LogPAGE == 3) VIEW_MANUAL();
            if (LogPAGE == 4) VIEW_WARNING();
            if (LogPAGE == 5) VIEW_CENTEROFFSET(); //INDEX OFFSET VIEW 변경됨 !
            if (LogPAGE == 6) VIEW_MC_EVENT();
            if (LogPAGE == 7) VIEW_MEASURE();
            if (LogPAGE == 8) VIEW_SAWING_INFO();
            if (LogPAGE == 9) VIEW_YOFFSET_INFO();
            if (LogPAGE == 10) VIEW_CETNTEROFFSET_1(); //실시간 저장 뷰어 
            if (LogPAGE == 11) VIEW_LOSS_REPORT();
            if (LogPAGE == 12) VIEW_REMOTE();
        }
        string GET_LOG_FILE_PATH(double dDATA)
        {
            dt = DateTime.FromOADate(dDATA);
            sCALENDAR = dt.ToString("yyyyMMdd");
            sYEAR = dt.Year.ToString() + "\\";
            sMONTH = dt.Month.ToString() + "\\";
            sDAY = dt.Day.ToString() + "\\";
            sFile = PATH_.MCLOG + sYEAR + sMONTH + sDAY + PATH_.ErrLOG + "ERROR_DB_" + sCALENDAR + ".lgf";

            return sFile;
        }
        void VIEW_ERROR_HISTOGRAM(int idx)
        {
            CntValid = 0;
            for (int i = 0; i < idx; i++)
            {
                if (cERR[i].ErrorNumber < 0) break;
                eNUM = cERR[i].ErrorNumber;
                arrTEMP[eNUM] += 1;
            }
            for (int i = 0; i < CE.Cnt; i++)
            {
                if (arrTEMP[i] > 0) CntValid += 1;
            }

            gridErrorHisto.RowCount = CntValid;
            for (int i = 0; i < CntValid; i++)
            {
                eNUM = DATA_.cMATH.IsGetArrMaxIndex(arrTEMP);
                if (eNUM < 0) return;
                gridErrorHisto.Rows[i].Cells[0].Value = eNUM.ToString();
                gridErrorHisto.Rows[i].Cells[1].Value = CE.GetName(eNUM);
                gridErrorHisto.Rows[i].Cells[2].Value = arrTEMP[eNUM];
                arrTEMP[eNUM] = 0;
            }
        } // 발생 빈도.
        void VIEW_ERROR()
        {
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            idx = 0;
            try
            {
                for (double d = sDate; d < eDate + 1; d++)
                {
                    sPath = GET_LOG_FILE_PATH(d);
                    if (!File.Exists(sPath)) continue;
                    int rCNT = FILE_.RDInt(sPath, "ERROR", "COUNT", 0);
                    for (int i = 0; i < rCNT; i++)
                    {
                        cERR[idx].ErrorNumber = FILE_.RDInt(sPath, "ERROR NUMBER", i.ToString(), 0);
                        cERR[idx].BeginTime = FILE_.RDString(sPath, "BEGIN TIME", i.ToString(), "");
                        cERR[idx].EndTime = FILE_.RDString(sPath, "END TIME", i.ToString(), "");

                        idx += 1;
                        if (idx >= cERR.Length) break;
                    }
                    if (idx >= cERR.Length) break;
                }
                gridHistory.RowCount = idx;
                for (int i = 0; i < idx; i++)
                {
                    gridHistory.Rows[i].Cells[0].Value = i.ToString();
                    gridHistory.Rows[i].Cells[1].Value = cERR[i].ErrorNumber;
                    gridHistory.Rows[i].Cells[2].Value = CE.GetName(cERR[i].ErrorNumber);
                    gridHistory.Rows[i].Cells[3].Value = cERR[i].BeginTime;
                    gridHistory.Rows[i].Cells[4].Value = cERR[i].EndTime;
                }
                VIEW_ERROR_HISTOGRAM(idx);
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLG->VIEW_ERROR", ex); }
        }
        void VIEW_WARNING()
        {
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            idx = 0;
            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogWARNING) + "WARNING.log";
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 10000) break;
                    }
                }

                dgvWarning.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    //if (subARR.Length < 1) continue;
                    //if (subARR.Length == 1){
                    //    dgvWarning.Rows[wIdx].Cells[0].Value = i.ToString();
                    //    dgvWarning.Rows[wIdx].Cells[5].Value = dgvWarning.Rows[wIdx].Cells[5].Value.ToString() + " " + subARR[0];
                    //}
                    //else if (subARR.Length > 5){
                    //    dgvWarning.Rows[wIdx].Cells[0].Value = i.ToString();
                    //    dgvWarning.Rows[wIdx].Cells[1].Value = subARR[4];
                    //    dgvWarning.Rows[wIdx].Cells[2].Value = subARR[0];
                    //    dgvWarning.Rows[wIdx].Cells[3].Value = subARR[1];
                    //    dgvWarning.Rows[wIdx].Cells[4].Value = subARR[2];
                    //    dgvWarning.Rows[wIdx].Cells[5].Value = subARR[5];
                    //    wIdx++;
                    //}
                    if (subARR.Length < 5)
                    {
                        //if (subARR.Length == 1){
                        //    dgvWarning.Rows[wIdx].Cells[5].Value = dgvWarning.Rows[wIdx].Cells[5].Value + " " + subARR[0];
                        //}
                        continue;
                    }
                    dgvWarning.Rows[wIdx].Cells[0].Value = i.ToString();
                    dgvWarning.Rows[wIdx].Cells[1].Value = subARR[4];
                    dgvWarning.Rows[wIdx].Cells[2].Value = subARR[0];
                    dgvWarning.Rows[wIdx].Cells[3].Value = subARR[1];
                    dgvWarning.Rows[wIdx].Cells[4].Value = subARR[2];
                    dgvWarning.Rows[wIdx].Cells[5].Value = subARR[5];
                    wIdx++;
                }
                if (dgvWarning.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLG->VIEW_WARNING", ex); }
        }
        void VIEW_TEACHING()
        {
            string fLOG = "PARAMETER.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            int idx = 0;

            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogEVENT) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 10000) break;
                    }
                }

                gridPara.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 5) continue;
                    gridPara.Rows[wIdx].Cells[0].Value = i.ToString();
                    gridPara.Rows[wIdx].Cells[1].Value = subARR[4];
                    gridPara.Rows[wIdx].Cells[2].Value = subARR[0];
                    gridPara.Rows[wIdx].Cells[3].Value = subARR[1];
                    gridPara.Rows[wIdx].Cells[4].Value = subARR[2];
                    if (subARR.Length == 6)
                    {
                        gridPara.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    else
                    {
                        gridPara.Rows[wIdx].Cells[5].Value = subARR[6];
                        gridPara.Rows[wIdx].Cells[6].Value = subARR[7];
                        gridPara.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    wIdx++;
                }
                if (gridPara.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_TEACHING", ex); }
        }
        void VIEW_MANUAL()
        {
            string fLOG = "MANUAL.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            idx = 0;

            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogProcMANUAL) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 5000) break;
                    }
                }

                dgvManual.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 5) continue;
                    dgvManual.Rows[wIdx].Cells[0].Value = i.ToString();

                    dgvManual.Rows[wIdx].Cells[1].Value = subARR[4];
                    dgvManual.Rows[wIdx].Cells[2].Value = subARR[0];
                    dgvManual.Rows[wIdx].Cells[3].Value = subARR[1];
                    dgvManual.Rows[wIdx].Cells[4].Value = subARR[2];
                    dgvManual.Rows[wIdx].Cells[5].Value = subARR[5];
                    wIdx++;
                }
                if (dgvManual.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLG->MANUALRUN", ex); }

        }
        void VIEW_SPC()
        {

        }

        private void LOG_Load(object sender, EventArgs e)
        {
            arrTEMP = new int[CE.Cnt];
            if (LogPAGE < 0) LOG_CLICK(btnLOG_0, EventArgs.Empty);
            tmrHISTORY.Enabled = true;
        }

        void VIEW_CENTEROFFSET()
        { //INDEX OFFSET VIEW 변경됨 !
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            try
            {
                DateTime d = DateTime.FromOADate(sDate);
                string path = PATH_.LogCenterOffset + d.Year.ToString() + "_" + string.Format("{0:00}", d.Month) + "\\" + d.Year.ToString() + string.Format("{0:00}", d.Month) + string.Format("{0:00}", d.Day) + "\\";
                CBX_CENTEROFFSET_LIST.Items.Clear();
                string[] allfiles = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
                for (int n = 0; n < allfiles.Length; n++)
                {
                    string[] arr = allfiles[n].Split('\\');
                    if (arr.Length > 9)
                    {
                        string[] filename = arr[9].Split('.');
                        CBX_CENTEROFFSET_LIST.Items.Add(filename[0]);
                    }
                }

                //int idx = 0;
                //for (double d = sDate; d < eDate + 1; d++){
                //    string fn = LogWR_.GetPathCenterOffset(d, PATH_.LogCenterOffset);
                //        if (!File.Exists(fn)) continue;
                //        string[] sARR = File.ReadAllLines(fn);
                //        for (int cnt = 0; cnt < sARR.Length; cnt++){
                //            string[] subarr = sARR[cnt].Split(',');
                //            if (sUnit != "All" && sUnit != subarr[2]) continue;
                //            sAll += sARR[cnt] + ETC.CrLf;
                //            idx += 1;
                //            if (cnt > 5000) break;
                //        }
                //}

                //
                //    //dgvProcess.RowCount = idx;
                //    //string[] allARR = sAll.Split(ETC.CrLf);
                //    //int wIdx = 0;
                //    //for (int i = 0; i < idx; i++){
                //    //    string[] subARR = allARR[i].Split(',');
                //    //    if (subARR.Length < 5) continue;
                //    //    dgvProcess.Rows[wIdx].Cells[0].Value     = i.ToString();
                //    //
                //    //    dgvProcess.Rows[wIdx].Cells[1].Value     = subARR[4];
                //    //    dgvProcess.Rows[wIdx].Cells[2].Value    = subARR[0];
                //    //    dgvProcess.Rows[wIdx].Cells[3].Value    = subARR[1];
                //    //    dgvProcess.Rows[wIdx].Cells[4].Value    = subARR[2];
                //    //    dgvProcess.Rows[wIdx].Cells[5].Value    = subARR[5];
                //    //
                //    //    wIdx++;
                //    //}
                //    //if (dgvProcess.RowCount <= 0) return;
                //
                //    //DataGridViewCell _dgvCell = dataGridView1.Rows[dataGridView1.RowCount].Cells[1];
                //    //dataGridView1.FirstDisplayedCell = _dgvCell;
                //    //dataGridView1.CurrentCell = _dgvCell;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_CENTEROFFSET", ex); }
        }
        private void BtnCenterOffsetViewer_Click(object sender, EventArgs e)
        {
            sDate = dtBegin.Value.Date.ToOADate();
            try
            {
                DateTime d = DateTime.FromOADate(sDate);
                string path = PATH_.LogCenterOffset + d.Year.ToString() + "_" + string.Format("{0:00}", d.Month) + "\\" + d.Year.ToString() + string.Format("{0:00}", d.Month) + string.Format("{0:00}", d.Day) + "\\";
                string filename = CBX_CENTEROFFSET_LIST.Text;
                if (filename == "") return;
                string fn = path + filename + ".log";
                if (!File.Exists(fn)) return;

                int idx = 0;
                string[] sARR = File.ReadAllLines(fn);
                for (int cnt = 0; cnt < sARR.Length; cnt++)
                {
                    string[] subARR = sARR[cnt].Split(',');
                    if (subARR.Length < 11) continue;
                    idx += 1;
                }
                dgvProcess.RowCount = idx;
                double Ch1Point1 = 0, Ch1Point2 = 0, Ch1CenterP1 = 0, Ch1CenterP2 = 0, Ch1CenterOffset = 0, Ch2Point1 = 0, Ch2Point2 = 0, Ch2CenterP1 = 0, Ch2CenterP2 = 0, Ch2CenterOffset = 0;
                int wIdx = 0;
                for (int n = 0; n < sARR.Length; n++)
                {
                    string[] subARR = sARR[n].Split(',');
                    if (subARR.Length < 11) continue;

                    dgvProcess.Rows[n].Cells[0].Value = n.ToString();   //no
                    dgvProcess.Rows[n].Cells[1].Value = subARR[0];      //lot
                    dgvProcess.Rows[n].Cells[2].Value = subARR[1];      //model

                    dgvProcess.Rows[n].Cells[3].Value = subARR[2];      //ch1 1point
                    dgvProcess.Rows[n].Cells[4].Value = subARR[3];      //ch1 2point
                    dgvProcess.Rows[n].Cells[5].Value = subARR[4];      //ch1 cp1
                    dgvProcess.Rows[n].Cells[6].Value = subARR[5];      //ch1 cp2
                    dgvProcess.Rows[n].Cells[7].Value = subARR[6];      //ch1 yoffset

                    dgvProcess.Rows[n].Cells[8].Value = subARR[7];      //ch2 1point
                    dgvProcess.Rows[n].Cells[9].Value = subARR[8];      //ch2 2point
                    dgvProcess.Rows[n].Cells[10].Value = subARR[9];     //ch2 cp1
                    dgvProcess.Rows[n].Cells[11].Value = subARR[10];    //ch2 cp2
                    dgvProcess.Rows[n].Cells[12].Value = subARR[11];    //ch2 yoffset

                    Ch1Point1 += double.Parse(subARR[2]);
                    Ch1Point2 += double.Parse(subARR[3]);
                    Ch1CenterP1 += double.Parse(subARR[4]);
                    Ch1CenterP2 += double.Parse(subARR[5]);
                    Ch1CenterOffset += double.Parse(subARR[6]);

                    Ch2Point1 += double.Parse(subARR[7]);
                    Ch2Point2 += double.Parse(subARR[8]);
                    Ch2CenterP1 += double.Parse(subARR[9]);
                    Ch2CenterP2 += double.Parse(subARR[10]);
                    Ch2CenterOffset += double.Parse(subARR[11]);

                    wIdx++;
                }

                lbCh1_1PointOffset.Text = Math.Round(Ch1Point1 / wIdx, 4).ToString();
                lbCh1_2PointOffset.Text = Math.Round(Ch1Point2 / wIdx, 4).ToString();
                lbCh1_Center1P.Text = Math.Round(Ch1CenterP1 / wIdx, 4).ToString();
                lbCh1_Center2P.Text = Math.Round(Ch1CenterP2 / wIdx, 4).ToString();
                lbCh1_CenterOffset.Text = Math.Round(Ch1CenterOffset / wIdx, 4).ToString();

                lbCh2_1PointOffset.Text = Math.Round(Ch2Point1 / wIdx, 4).ToString();
                lbCh2_2PointOffset.Text = Math.Round(Ch2Point2 / wIdx, 4).ToString();
                lbCh2_Center1P.Text = Math.Round(Ch2CenterP1 / wIdx, 4).ToString();
                lbCh2_Center2P.Text = Math.Round(Ch2CenterP2 / wIdx, 4).ToString();
                lbCh2_CenterOffset.Text = Math.Round(Ch2CenterOffset / wIdx, 4).ToString();
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_CENTEROFFSET 2", ex); }
        }

        //center offset
        void VIEW_CETNTEROFFSET_1()
        {
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            idx = 0;

            try
            {
                CBX_CENTEROFFSET_SEARCH_LIST.Items.Clear();
                int idx = 0;
                for (double d = sDate; d < eDate + 1; d++) {
                    string fn = LogWR_.GetPathCenterOffset(d, PATH_.LogRearTimeCenterOffset) + "CENTEROFFSET.log";
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++) {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 5000) break;
                    }
                }
                dgvCenterOffset.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                double Ch1Point1 = 0, Ch1Point2 = 0, Ch1CenterP1 = 0, Ch1CenterP2 = 0, Ch1CenterOffset = 0, Ch2Point1 = 0, Ch2Point2 = 0, Ch2CenterP1 = 0, Ch2CenterP2 = 0, Ch2CenterOffset = 0;
                double FirstBlade1Exposure = 0, LastBlade1Exposure = 0, FirstBlade2Exposure = 0, LastBlade2Exposure = 0;
                string lotname = "null";
                int wIdx = 0;
                bool bBladeExsposure = false;
                for (int i = 0; i < idx; i++) {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 19) continue;

                    //[0]NO(0),         [1]LOT(16),         [2]MODEL(15),
                    //[3]CH1 1POINT(5), [4]CH1 2POINT(6),   [5]CH1 CP1(7),  [6]CH1 CP2(8),  [7]CH1 OFFSET(9),   [8]CH1 INDEX
                    //[9]CH2 1POINT(10),[10]CH2 2POINT(11), [11]CH2 CP1(12),[12]CH2 CP2(13),[13]CH2 OFFSET(14), [14]CH2 INDEX
                    //[15]SP1 EXP'(17), [16]SP2 EXP'(18)
                    string writelotneme  = "";
                    dgvCenterOffset.Rows[wIdx].Cells[0].Value = i.ToString();   //NO
                    dgvCenterOffset.Rows[wIdx].Cells[1].Value = subARR[15];     //LOT
                    dgvCenterOffset.Rows[wIdx].Cells[2].Value = subARR[16];     //MODEL
                    dgvCenterOffset.Rows[wIdx].Cells[3].Value   = subARR[5];      //CH1 1POINT
                    dgvCenterOffset.Rows[wIdx].Cells[4].Value   = subARR[6];      //CH1 2POINT
                    dgvCenterOffset.Rows[wIdx].Cells[5].Value   = subARR[7];      //CH1 CP1
                    dgvCenterOffset.Rows[wIdx].Cells[6].Value   = subARR[8];      //CH1 CP2
                    dgvCenterOffset.Rows[wIdx].Cells[7].Value   = subARR[9];      //CH1 OFFSET

                    dgvCenterOffset.Rows[wIdx].Cells[9].Value   = subARR[10];     //CH2 1POINT
                    dgvCenterOffset.Rows[wIdx].Cells[10].Value  = subARR[11];     //CH2 2POINT
                    dgvCenterOffset.Rows[wIdx].Cells[11].Value  = subARR[12];    //CH2 CP1
                    dgvCenterOffset.Rows[wIdx].Cells[12].Value  = subARR[13];    //CH2 CP2
                    dgvCenterOffset.Rows[wIdx].Cells[13].Value  = subARR[14];    //CH2 OFFSET                      
                    if (subARR.Length > 20) {
                        dgvCenterOffset.Rows[wIdx].Cells[8].Value   = subARR[19];      //CH1 Y-INDEX OFFSET
                        dgvCenterOffset.Rows[wIdx].Cells[14].Value  = subARR[20];      //CH2 Y-INDEX OFFSET

                    } // 25.1229 hk.park 수정 중간에 ch y index offset 추가 

                    if (subARR.Length > 19) {
                        bBladeExsposure = true;
                        dgvCenterOffset.Rows[wIdx].Cells[15].Value = subARR[17]; //SPINDLE1 BLADE EXPOSURE
                        dgvCenterOffset.Rows[wIdx].Cells[16].Value = subARR[18]; //SPINDLE2 BLADE EXPOSURE
                        if (i == 0) {
                            FirstBlade1Exposure = Math.Round(double.Parse(subARR[17]), 4);  //sp1 blade exposure
                            FirstBlade2Exposure = Math.Round(double.Parse(subARR[18]), 4);  //sp2 blade exposure
                        }
                        if (i >= idx - 1) {
                            LastBlade1Exposure = Math.Round(double.Parse(subARR[17]), 4);   //sp1 blade exposure
                            LastBlade2Exposure = Math.Round(double.Parse(subARR[18]), 4);   //sp2 blade exposure
                        }
                    } // ADD BLADE EXPOSURE
                    else {
                        dgvCenterOffset.Rows[wIdx].Cells[15].Value = "0";   //SPINDLE1 BLADE EXPOSURE
                        dgvCenterOffset.Rows[wIdx].Cells[16].Value = "0";   //SPINDLE2 BLADE EXPOSURE
                    } // 과거 데이터 과거엔 저장 안했음.      

                    Ch1Point1 += double.Parse(subARR[5]);     //CH1 1POINT
                    Ch1Point2 += double.Parse(subARR[6]);     //CH1 2POINT
                    Ch1CenterP1 += double.Parse(subARR[7]);     //CH1 CP1
                    Ch1CenterP2 += double.Parse(subARR[8]);     //CH1 CP2
                    Ch1CenterOffset += double.Parse(subARR[9]);     //CH1 OFFSET

                    Ch2Point1 += double.Parse(subARR[10]);    //CH2 1POINT
                    Ch2Point2 += double.Parse(subARR[11]);    //CH2 2POINT
                    Ch2CenterP1 += double.Parse(subARR[12]);    //CH2 CP1
                    Ch2CenterP2 += double.Parse(subARR[13]);    //CH2 CP2
                    Ch2CenterOffset += double.Parse(subARR[14]);    //CH2 OFFSET

                    writelotneme = subARR[15]; //LOT
                    if (writelotneme != lotname) {
                        lotname = writelotneme;
                        if (CBX_CENTEROFFSET_SEARCH_LIST.Items.Count <= 0) {
                            CBX_CENTEROFFSET_SEARCH_LIST.Items.Add(writelotneme);
                        }
                        else {
                            bool addlot = false;
                            int sc = CBX_CENTEROFFSET_SEARCH_LIST.Items.Count - 1;
                            for (int n = 0; n < sc; n++) {
                                string itemText = CBX_CENTEROFFSET_SEARCH_LIST.Items[n].ToString();
                                if (lotname != itemText) {
                                    addlot = true;
                                    break;
                                }
                            }
                            if (addlot || sc == 0) {
                                CBX_CENTEROFFSET_SEARCH_LIST.Items.Add(writelotneme);
                            }
                        }
                    }
                    wIdx++;
                }

                if (dgvCenterOffset.RowCount <= 0) {
                    rCh1_1PointOffset.Text = "0";
                    rCh1_2PointOffset.Text = "0";
                    rCh1_Center1P.Text = "0";
                    rCh1_Center2P.Text = "0";
                    rCh1_CenterOffset.Text = "0";

                    rCh2_1PointOffset.Text = "0";
                    rCh2_2PointOffset.Text = "0";
                    rCh2_Center1P.Text = "0";
                    rCh2_Center2P.Text = "0";
                    rCh2_CenterOffset.Text = "0";

                    rSp1ExsposureStart.Text = "0";
                    rSp2ExsposureStart.Text = "0";
                    rSp1ExsposureEnd.Text = "0";
                    rSp2ExsposureEnd.Text = "0";

                    rSp1Exsposure.Text = "0";
                    rSp2Exsposure.Text = "0";
                    return;
                }
                rCh1_1PointOffset.Text  = Math.Round(Ch1Point1 / wIdx, 4).ToString();
                rCh1_2PointOffset.Text  = Math.Round(Ch1Point2 / wIdx, 4).ToString();
                rCh1_Center1P.Text      = Math.Round(Ch1CenterP1 / wIdx, 4).ToString();
                rCh1_Center2P.Text      = Math.Round(Ch1CenterP2 / wIdx, 4).ToString();
                rCh1_CenterOffset.Text  = Math.Round(Ch1CenterOffset / wIdx, 4).ToString();

                rCh2_1PointOffset.Text  = Math.Round(Ch2Point1 / wIdx, 4).ToString();
                rCh2_2PointOffset.Text  = Math.Round(Ch2Point2 / wIdx, 4).ToString();
                rCh2_Center1P.Text      = Math.Round(Ch2CenterP1 / wIdx, 4).ToString();
                rCh2_Center2P.Text      = Math.Round(Ch2CenterP2 / wIdx, 4).ToString();
                rCh2_CenterOffset.Text  = Math.Round(Ch2CenterOffset / wIdx, 4).ToString();

                if (bBladeExsposure) {
                    rSp1ExsposureStart.Text = Math.Round(FirstBlade1Exposure, 4).ToString();
                    rSp2ExsposureStart.Text = Math.Round(FirstBlade2Exposure, 4).ToString();
                    rSp1ExsposureEnd.Text   = Math.Round(LastBlade1Exposure, 4).ToString();
                    rSp2ExsposureEnd.Text   = Math.Round(LastBlade2Exposure, 4).ToString();
                }
                else {
                    rSp1ExsposureStart.Text = "0";
                    rSp2ExsposureStart.Text = "0";
                    rSp1ExsposureEnd.Text   = "0";
                    rSp2ExsposureEnd.Text   = "0";
                }
                //lbBladeZ1.Text = (double.Parse(CStr.Is[CStr.Blade1_IndexOffsetEnd]) - double.Parse(CStr.Is[CStr.Blade1_IndexOffsetStart])).ToString();
                //lbBladeZ2.Text = (double.Parse(CStr.Is[CStr.Blade2_IndexOffsetEnd]) - double.Parse(CStr.Is[CStr.Blade2_IndexOffsetStart])).ToString();
                rSp1Exsposure.Text = Math.Round(LastBlade1Exposure - FirstBlade1Exposure, 4).ToString();
                rSp2Exsposure.Text = Math.Round(LastBlade2Exposure - FirstBlade2Exposure, 4).ToString();
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_CENTEROFFSET 1", ex); }
        }
        void VIEW_LOSS_REPORT()
        {
            string fLOG = "LOSS.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            idx = 0;

            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogLossReport) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 5000) break;
                    }
                }

                GridLossReport.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 5) continue;
                    GridLossReport.Rows[wIdx].Cells[0].Value = i.ToString();

                    GridLossReport.Rows[wIdx].Cells[1].Value = subARR[4];
                    GridLossReport.Rows[wIdx].Cells[2].Value = subARR[0];
                    GridLossReport.Rows[wIdx].Cells[3].Value = subARR[1];
                    GridLossReport.Rows[wIdx].Cells[4].Value = subARR[2];
                    GridLossReport.Rows[wIdx].Cells[5].Value = subARR[3];
                    GridLossReport.Rows[wIdx].Cells[6].Value = subARR[5];
                    GridLossReport.Rows[wIdx].Cells[7].Value = subARR[6];
                    GridLossReport.Rows[wIdx].Cells[8].Value = subARR[7];
                    wIdx++;
                }
                if (GridLossReport.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLG->MANUALRUN", ex); }
        }
        private void BtnCenterOffsetSearchViewer_Click(object sender, EventArgs e)
        {
            if (CBX_CENTEROFFSET_SEARCH_LIST.Text == null || dgvCenterOffset.RowCount <= 0) return;
            try
            {
                VIEW_CETNTEROFFSET_1();
                int idx = dgvCenterOffset.RowCount;
                string lotname = CBX_CENTEROFFSET_SEARCH_LIST.Text == "" ? "" : CBX_CENTEROFFSET_SEARCH_LIST.Text;
                string searchoffset = "";
                double FirstBlade1Exposure = 0, LastBlade1Exposure = 0, FirstBlade2Exposure = 0, LastBlade2Exposure = 0;
                int wIdx = 0;
                for (int n = 0; n < idx; n++)
                {
                    if (dgvCenterOffset.Rows[n].Cells[1].Value.ToString() == lotname)
                    {
                        //dgvCenterOffset.Rows[wIdx].Cells[1].Value = subARR[15]; //LOT
                        //dgvCenterOffset.Rows[wIdx].Cells[2].Value = subARR[16]; //MODEL

                        //dgvCenterOffset.Rows[wIdx].Cells[3].Value = subARR[5]; //CH1 1POINT
                        //dgvCenterOffset.Rows[wIdx].Cells[4].Value = subARR[6]; //CH1 2POINT
                        //dgvCenterOffset.Rows[wIdx].Cells[5].Value = subARR[7]; //CH1 CP1
                        //dgvCenterOffset.Rows[wIdx].Cells[6].Value = subARR[8]; //CH1 CP2
                        //dgvCenterOffset.Rows[wIdx].Cells[7].Value = subARR[9]; //CH1 OFFSET

                        //dgvCenterOffset.Rows[wIdx].Cells[8].Value = subARR[10]; //CH2 1POINT
                        //dgvCenterOffset.Rows[wIdx].Cells[9].Value = subARR[11]; //CH2 2POINT
                        //dgvCenterOffset.Rows[wIdx].Cells[10].Value = subARR[12]; //CH2 CP1
                        //dgvCenterOffset.Rows[wIdx].Cells[11].Value = subARR[13]; //CH2 CP2
                        //dgvCenterOffset.Rows[wIdx].Cells[12].Value = subARR[14]; //CH2 OFFSET

                        //dgvCenterOffset.Rows[wIdx].Cells[13].Value = subARR[17]; //SPINDLE1 BLADE EXPOSURE
                        //dgvCenterOffset.Rows[wIdx].Cells[14].Value = subARR[18]; //SPINDLE2 BLADE EXPOSURE

                        searchoffset += dgvCenterOffset.Rows[n].Cells[1].Value + "," + dgvCenterOffset.Rows[n].Cells[2].Value + "," +
                            dgvCenterOffset.Rows[n].Cells[3].Value + "," + dgvCenterOffset.Rows[n].Cells[4].Value + "," + dgvCenterOffset.Rows[n].Cells[5].Value + "," + dgvCenterOffset.Rows[n].Cells[6].Value + "," + dgvCenterOffset.Rows[n].Cells[7].Value + "," +
                            dgvCenterOffset.Rows[n].Cells[8].Value + "," + dgvCenterOffset.Rows[n].Cells[9].Value + "," + dgvCenterOffset.Rows[n].Cells[10].Value + "," + dgvCenterOffset.Rows[n].Cells[11].Value + "," + dgvCenterOffset.Rows[n].Cells[12].Value + "," +
                            dgvCenterOffset.Rows[n].Cells[13].Value + "," + dgvCenterOffset.Rows[n].Cells[14].Value + ETC.NewLine;

                        wIdx++;
                    }
                }

                dgvCenterOffset.RowCount = wIdx;
                string[] allARR = searchoffset.Split(ETC.CrLf);
                double Ch1Point1 = 0, Ch1Point2 = 0, Ch1CenterP1 = 0, Ch1CenterP2 = 0, Ch1CenterOffset = 0, Ch2Point1 = 0, Ch2Point2 = 0, Ch2CenterP1 = 0, Ch2CenterP2 = 0, Ch2CenterOffset = 0;
                int searchIdx = 0;
                for (int i = 0; i < wIdx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 13) continue;
                    dgvCenterOffset.Rows[i].Cells[0].Value = i.ToString();

                    dgvCenterOffset.Rows[i].Cells[1].Value = subARR[0]; //LOT
                    dgvCenterOffset.Rows[i].Cells[2].Value = subARR[1]; //MODEL
                    dgvCenterOffset.Rows[i].Cells[3].Value = subARR[2]; //CH1 1POINT
                    dgvCenterOffset.Rows[i].Cells[4].Value = subARR[3]; //CH1 2POINT
                    dgvCenterOffset.Rows[i].Cells[5].Value = subARR[4]; //CH1 CP1
                    dgvCenterOffset.Rows[i].Cells[6].Value = subARR[5]; //CH1 CP2
                    dgvCenterOffset.Rows[i].Cells[7].Value = subARR[6]; //CH1 OFFSET
                    dgvCenterOffset.Rows[i].Cells[8].Value = subARR[7]; //CH2 1POINT
                    dgvCenterOffset.Rows[i].Cells[9].Value = subARR[8]; //CH2 2POINT
                    dgvCenterOffset.Rows[i].Cells[10].Value = subARR[9]; //CH2 CP1
                    dgvCenterOffset.Rows[i].Cells[11].Value = subARR[10]; //CH2 CP2
                    dgvCenterOffset.Rows[i].Cells[12].Value = subARR[11]; //CH2 OFFSET
                    dgvCenterOffset.Rows[i].Cells[13].Value = subARR[12]; //SP1 BLADE EXPOSURE
                    dgvCenterOffset.Rows[i].Cells[14].Value = subARR[13]; //SP2 BLADE EXPOSURE

                    Ch1Point1 += double.Parse(subARR[2]);
                    Ch1Point2 += double.Parse(subARR[3]);
                    Ch1CenterP1 += double.Parse(subARR[4]);
                    Ch1CenterP2 += double.Parse(subARR[5]);
                    Ch1CenterOffset += double.Parse(subARR[6]);

                    Ch2Point1 += double.Parse(subARR[7]);
                    Ch2Point2 += double.Parse(subARR[8]);
                    Ch2CenterP1 += double.Parse(subARR[9]);
                    Ch2CenterP2 += double.Parse(subARR[10]);
                    Ch2CenterOffset += double.Parse(subARR[11]);

                    if (i == 0)
                    {
                        FirstBlade1Exposure = double.Parse(dgvCenterOffset.Rows[i].Cells[13].Value.ToString());
                        FirstBlade2Exposure = double.Parse(dgvCenterOffset.Rows[i].Cells[14].Value.ToString());
                    }
                    LastBlade1Exposure = double.Parse(dgvCenterOffset.Rows[i].Cells[13].Value.ToString());
                    LastBlade2Exposure = double.Parse(dgvCenterOffset.Rows[i].Cells[14].Value.ToString());

                    searchIdx++;
                }
                if (dgvCenterOffset.RowCount <= 0)
                {
                    rCh1_1PointOffset.Text = "0";
                    rCh1_2PointOffset.Text = "0";
                    rCh1_Center1P.Text = "0";
                    rCh1_Center2P.Text = "0";
                    rCh1_CenterOffset.Text = "0";

                    rCh2_1PointOffset.Text = "0";
                    rCh2_2PointOffset.Text = "0";
                    rCh2_Center1P.Text = "0";
                    rCh2_Center2P.Text = "0";
                    rCh2_CenterOffset.Text = "0";

                    rSp1ExsposureStart.Text = "0";
                    rSp2ExsposureStart.Text = "0";
                    rSp1ExsposureEnd.Text = "0";
                    rSp2ExsposureEnd.Text = "0";

                    rSp1Exsposure.Text = "0";
                    rSp2Exsposure.Text = "0";
                    return;
                }
                rCh1_1PointOffset.Text = Math.Round(Ch1Point1 / searchIdx, 4).ToString();
                rCh1_2PointOffset.Text = Math.Round(Ch1Point2 / searchIdx, 4).ToString();
                rCh1_Center1P.Text = Math.Round(Ch1CenterP1 / searchIdx, 4).ToString();
                rCh1_Center2P.Text = Math.Round(Ch1CenterP2 / searchIdx, 4).ToString();
                rCh1_CenterOffset.Text = Math.Round(Ch1CenterOffset / searchIdx, 4).ToString();

                rCh2_1PointOffset.Text = Math.Round(Ch2Point1 / searchIdx, 4).ToString();
                rCh2_2PointOffset.Text = Math.Round(Ch2Point2 / searchIdx, 4).ToString();
                rCh2_Center1P.Text = Math.Round(Ch2CenterP1 / searchIdx, 4).ToString();
                rCh2_Center2P.Text = Math.Round(Ch2CenterP2 / searchIdx, 4).ToString();
                rCh2_CenterOffset.Text = Math.Round(Ch2CenterOffset / searchIdx, 4).ToString();

                rSp1ExsposureStart.Text = Math.Round(FirstBlade1Exposure, 4).ToString();
                rSp2ExsposureStart.Text = Math.Round(FirstBlade2Exposure, 4).ToString();
                rSp1ExsposureEnd.Text = Math.Round(LastBlade1Exposure, 4).ToString();
                rSp2ExsposureEnd.Text = Math.Round(LastBlade2Exposure, 4).ToString();

                rSp1Exsposure.Text = Math.Round(LastBlade1Exposure - FirstBlade1Exposure, 4).ToString();
                rSp2Exsposure.Text = Math.Round(LastBlade2Exposure - FirstBlade2Exposure, 4).ToString();
            }
            catch (Exception ex)
            {
                LogWR_.SaveLogException("frmLOG->VIEW_CENTEROFFSET 1 - OPTION VIWER FAIL !", ex);
            }
        }
        void VIEW_MC_EVENT()
        {
            string fLOG = "MACHINE_EVENT.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            idx = 0;

            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogAppEVENT) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 5000) break;
                    }
                }

                dgwEvent.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 5) continue;
                    dgwEvent.Rows[wIdx].Cells[0].Value = i.ToString();

                    dgwEvent.Rows[wIdx].Cells[1].Value = subARR[4];
                    dgwEvent.Rows[wIdx].Cells[2].Value = subARR[0];
                    dgwEvent.Rows[wIdx].Cells[3].Value = subARR[1];
                    dgwEvent.Rows[wIdx].Cells[4].Value = subARR[2];
                    if (subARR.Length == 6)
                    {
                        dgwEvent.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    else
                    {
                        dgwEvent.Rows[wIdx].Cells[5].Value = subARR[6];
                        dgwEvent.Rows[wIdx].Cells[6].Value = subARR[7];
                        dgwEvent.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    wIdx++;
                }
                if (dgwEvent.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->EVENT", ex); }
        }
        void VIEW_MEASURE()
        {
            //LogMEASURE
            string fLOG = "MEASURE.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            int idx = 0;
            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogMEASURE) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 20000) break;
                    }
                }

                gridMeasure.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 5) continue;
                    gridMeasure.Rows[wIdx].Cells[0].Value = i.ToString();
                    gridMeasure.Rows[wIdx].Cells[1].Value = subARR[4];
                    gridMeasure.Rows[wIdx].Cells[2].Value = subARR[0];
                    gridMeasure.Rows[wIdx].Cells[3].Value = subARR[1];
                    gridMeasure.Rows[wIdx].Cells[4].Value = subARR[2];
                    if (subARR.Length == 6)
                    {
                        gridMeasure.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    else
                    {
                        gridMeasure.Rows[wIdx].Cells[5].Value = subARR[6];
                        gridMeasure.Rows[wIdx].Cells[6].Value = subARR[7];
                        gridMeasure.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    wIdx++;
                }
                if (gridMeasure.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_MEASURE", ex); }
        }
        void VIEW_SAWING_INFO()
        {
            string fLOG = "SAWING_INFO.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtBegin.Value.Date.ToOADate(); //dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            int idx = 0;
            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogSawingInfo) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 10000) break;
                    }
                }
                gridSawingData.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 12) continue;
                    gridSawingData.Rows[wIdx].Cells[0].Value = i.ToString();
                    gridSawingData.Rows[wIdx].Cells[1].Value = subARR[4];
                    gridSawingData.Rows[wIdx].Cells[2].Value = subARR[0];
                    gridSawingData.Rows[wIdx].Cells[3].Value = subARR[2];

                    gridSawingData.Rows[wIdx].Cells[4].Value = subARR[5];
                    gridSawingData.Rows[wIdx].Cells[5].Value = subARR[6];
                    gridSawingData.Rows[wIdx].Cells[6].Value = subARR[7];
                    gridSawingData.Rows[wIdx].Cells[7].Value = subARR[8];
                    gridSawingData.Rows[wIdx].Cells[8].Value = subARR[9];
                    gridSawingData.Rows[wIdx].Cells[9].Value = subARR[10];
                    gridSawingData.Rows[wIdx].Cells[10].Value = subARR[11];
                    gridSawingData.Rows[wIdx].Cells[11].Value = subARR[12];
                    if (subARR.Length == 14)
                    {
                        gridSawingData.Rows[wIdx].Cells[12].Value = subARR[13];
                    }
                    if (subARR.Length == 18)
                    {
                        gridSawingData.Rows[wIdx].Cells[12].Value = subARR[13];
                        gridSawingData.Rows[wIdx].Cells[13].Value = subARR[14];
                        gridSawingData.Rows[wIdx].Cells[14].Value = subARR[15];
                        gridSawingData.Rows[wIdx].Cells[15].Value = subARR[16];
                        gridSawingData.Rows[wIdx].Cells[16].Value = subARR[17];
                    }
                    wIdx++;
                }
                if (gridSawingData.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_SAWING_INFO", ex); }
        }
        void VIEW_YOFFSET_INFO()
        {
            string fLOG = "OFFSET.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            int idx = 0;
            try
            {
                for (double i = sDate; i < eDate + 1; i++)
                {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogYOffset) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++)
                    {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 10000) break;
                    }
                }

                dgvYOFFSET.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++)
                {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 5) continue;
                    dgvYOFFSET.Rows[wIdx].Cells[0].Value = i.ToString();
                    dgvYOFFSET.Rows[wIdx].Cells[1].Value = subARR[4];
                    dgvYOFFSET.Rows[wIdx].Cells[2].Value = subARR[0];
                    dgvYOFFSET.Rows[wIdx].Cells[3].Value = subARR[1];
                    dgvYOFFSET.Rows[wIdx].Cells[4].Value = subARR[2];
                    if (subARR.Length == 6)
                    {
                        dgvYOFFSET.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    else
                    {
                        dgvYOFFSET.Rows[wIdx].Cells[5].Value = subARR[6];
                        dgvYOFFSET.Rows[wIdx].Cells[6].Value = subARR[7];
                        dgvYOFFSET.Rows[wIdx].Cells[7].Value = subARR[5];
                    }
                    wIdx++;
                }
                if (dgvYOFFSET.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_YOFFSET_INFO", ex); }
        }
        void VIEW_REMOTE() {
            string fLOG = "REMOTE.log";
            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sAll = "";
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";
            int idx = 0;
            try {
                for (double i = sDate; i < eDate + 1; i++) {
                    string fn = LogWR_.GET_PathOperation(i, PATH_.LogRemote) + fLOG;
                    if (!File.Exists(fn)) continue;
                    string[] sARR = File.ReadAllLines(fn);
                    for (int cnt = 0; cnt < sARR.Length; cnt++) {
                        string[] subarr = sARR[cnt].Split(',');
                        if (sUnit != "All" && sUnit != subarr[2]) continue;
                        sAll += sARR[cnt] + ETC.CrLf;
                        idx += 1;
                        if (cnt > 10000) break;
                    }
                }

                dgwRemote.RowCount = idx;
                string[] allARR = sAll.Split(ETC.CrLf);
                int wIdx = 0;
                for (int i = 0; i < idx; i++) {
                    string[] subARR = allARR[i].Split(',');
                    if (subARR.Length < 8) continue;
                    dgwRemote.Rows[wIdx].Cells[0].Value = i.ToString(); //num
                    dgwRemote.Rows[wIdx].Cells[1].Value = subARR[4];    //time
                    dgwRemote.Rows[wIdx].Cells[2].Value = subARR[0];    //log-in
                    dgwRemote.Rows[wIdx].Cells[3].Value = subARR[1];    //mc status
                    dgwRemote.Rows[wIdx].Cells[4].Value = subARR[2];    //shift
                    dgwRemote.Rows[wIdx].Cells[5].Value = subARR[7];    //lot
                    dgwRemote.Rows[wIdx].Cells[6].Value = subARR[8];    //recipe
                    dgwRemote.Rows[wIdx].Cells[7].Value = subARR[5];    //event
                    dgwRemote.Rows[wIdx].Cells[8].Value = subARR[6];    //memo 
                    wIdx++;
                }
                if (dgwRemote.RowCount <= 0) return;
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->VIEW_REMOTE INFO", ex); }
        }


        public void ERR_CLEAR()
        {
            for (int i = 0; i < CE.Cnt; i++)
            {
                if (!rERR[i].use) break;
                rERR[i].EndTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            }
            ERR_SAVE();
            for (int i = 0; i < CE.Cnt; i++) rERR[i].use = false;
        }
        public void ERR_SAVE()
        {
            sCALENDAR = DateTime.Now.ToString("yyyyMMdd");
            string fn = LogWR_.MAKE_DATE_FOLDER(PATH_.ErrLOG) + "ERROR_DB_" + sCALENDAR + ".lgf";
            int idx = FILE_.RDInt(fn, "ERROR", "COUNT", 0);
            for (int i = 0; i < CE.RecErr; i++)
            {
                if (!rERR[i].use) break;
                FILE_.WRInt(fn, "ERROR NUMBER", idx.ToString(), rERR[i].ErrorNumber);
                FILE_.WRString(fn, "BEGIN TIME", idx.ToString(), rERR[i].BeginTime);
                FILE_.WRString(fn, "END TIME", idx.ToString(), rERR[i].EndTime);
                idx++;
            }
            FILE_.WRInt(fn, "ERROR", "COUNT", idx);
        }

        void ERR_RECORD(int idx)
        {
            for (int i = 0; i < CE.RecErr; i++)
            {
                if (rERR[i].use) continue;
                rERR[i].use = true;
                rERR[i].BeginTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                rERR[i].ErrorNumber = idx;
                return;
            }
        }
        void UPDATA_ERROR_HISTORY(int idx)
        {
            if (DATA_.bErrNotSave) return;
            if (CE.ErrINFO[idx].enRec) return;
            ERR_RECORD(idx);
        }

        public void DRAW_CHART()
        {
            if (rbSelected.Checked) DATA_.viewSPC = DATA_.dateSPC;
            else DATA_.viewSPC = DATA_.oSPC;
            string[] xVAL = { "RUN TIME", "STOP TIME", "PAUSE TIME", "ERROR TIME", "RUN-READY TIME", "RUN-DOWN TIME" };
            try
            {
                yVAL[0] = ((double)(DATA_.viewSPC.nRunTime) / DATA_.viewSPC.nWorkTime) * 100;
                yVAL[1] = ((double)(DATA_.viewSPC.nStopTime) / DATA_.viewSPC.nWorkTime) * 100;
                yVAL[2] = ((double)(DATA_.viewSPC.nPauseTime) / DATA_.viewSPC.nWorkTime) * 100;
                yVAL[3] = ((double)(DATA_.viewSPC.nErrorTime) / DATA_.viewSPC.nWorkTime) * 100;
                yVAL[4] = ((double)(DATA_.viewSPC.nRunWaitTime) / DATA_.viewSPC.nWorkTime) * 100;
                yVAL[5] = ((double)(DATA_.viewSPC.nRunDownTime) / DATA_.viewSPC.nWorkTime) * 100;

                for (int i = 0; i < xVAL.Length; i++)
                {
                    xVAL[i] = xVAL[i] + ":" + string.Format("{0:0.0}", yVAL[i]) + "%";
                    if (yVAL[i] < 1) xVAL[i] = "0";
                }
            }
            catch (Exception ex) { LogWR_.SaveLogException("frmLOG->DRAW_CHART(1)", ex); }

            chart1.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            chart1.Series["Series1"]["PieLabelStyle"] = "inside";
            chart1.Series["Series1"]["DoughnutRadius"] = "60";
            chart1.Series["Series1"]["PieDrawingStyle"] = "Concave";
            try
            {
                chart1.Series["Series1"].Points.DataBindXY(xVAL, yVAL);
            }
            catch (Exception exp) { LogWR_.SaveLogException("frmLOG->DRAW_CHART(2)", exp); }

            double sm = 0;
            for (int i = 0; i < yVAL.Length; i++)
            {
                sm += yVAL[i];
            }
        }

        private void ErrorEdit_CheckedChanged(object sender, EventArgs e) { SUBFRM_.gErrList.RD_ERRORLIST(); }

        private void ViewSpc_Click(object sender, EventArgs e)
        {
            DATA_.dateSPC.nWorkTime = 1;
            DATA_.dateSPC.nRunTime = 0;
            DATA_.dateSPC.nStopTime = 0;
            DATA_.dateSPC.nPauseTime = 0;
            DATA_.dateSPC.nErrorTime = 0;
            DATA_.dateSPC.nRunWaitTime = 0;
            DATA_.dateSPC.nRunDownTime = 0;
            DATA_.dateSPC.nPauseCount = 0;

            sDate = dtBegin.Value.Date.ToOADate();
            eDate = dtEnd.Value.Date.ToOADate();
            sUnit = "All";
            if (rbUnitA.Checked) sUnit = "A";
            if (rbUnitB.Checked) sUnit = "B";
            if (rbUnitC.Checked) sUnit = "C";

            for (double i = sDate; i < eDate + 1; i++)
            {
                dt = DateTime.FromOADate(i);
                if (sUnit == "All")
                {
                    DATA_.cSPC.LD_SPC_DATA(dt, "A");
                    DATA_.cSPC.LD_SPC_DATA(dt, "B");
                    DATA_.cSPC.LD_SPC_DATA(dt, "C");
                }
                else
                {
                    DATA_.cSPC.LD_SPC_DATA(dt, sUnit);
                }
            }
        }

        private void TimerHISTORY_Tick(object sender, EventArgs e)
        {
            btnLOG_8.Visible = DATA_.eLoginLevel >= eLogLevel.SOFT ? true : false;

            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;

            pos = 0;
            UpdateFlag = false;
            for (int i = 0; i < CE.Cnt; i++)
            {
                if (CE.Is[i])
                {
                    UpdateFlag = false;
                    for (int j = 0; j < gridError.RowCount; j++)
                    {
                        if (gridError.Rows[j].Cells[0].Value.ToString() == i.ToString())
                        {
                            UpdateFlag = true;
                            break;
                        }
                    }
                    if (!UpdateFlag) UPDATA_ERROR_HISTORY(i);
                    if (pos < gridError.RowCount)
                    {
                        gridError.Rows[pos].Cells[0].Value = i.ToString();
                        gridError.Rows[pos].Cells[1].Value = CE.GetName(i);
                        pos += 1;
                    }
                }
            }
            for (int i = pos; i < gridError.RowCount; i++)
            {
                gridError.Rows[pos].Cells[0].Value = "";
                gridError.Rows[pos].Cells[1].Value = "";
                pos += 1;
            }

            if (!bFRM_VIEW) return;
            lblStep.Text = LogPAGE.ToString("00");

            dclWORK.DigitText = DATA_.cMATH.IntToTime(DATA_.viewSPC.nWorkTime);
            dclRUN.DigitText = DATA_.cMATH.IntToTime(DATA_.viewSPC.nRunTime) + DATA_.cMATH.GetRate(DATA_.viewSPC.nWorkTime, DATA_.viewSPC.nRunTime);
            dclSTOP.DigitText = DATA_.cMATH.IntToTime(DATA_.viewSPC.nStopTime) + DATA_.cMATH.GetRate(DATA_.viewSPC.nWorkTime, DATA_.viewSPC.nStopTime);
            dclPAUSE.DigitText = DATA_.cMATH.IntToTime(DATA_.viewSPC.nPauseTime) + DATA_.cMATH.GetRate(DATA_.viewSPC.nWorkTime, DATA_.viewSPC.nPauseTime);
            dclDOWN.DigitText = DATA_.cMATH.IntToTime(DATA_.viewSPC.nErrorTime) + DATA_.cMATH.GetRate(DATA_.viewSPC.nWorkTime, DATA_.viewSPC.nErrorTime);
            dclPRODUCT_WAIT.DigitText = DATA_.cMATH.IntToTime(DATA_.viewSPC.nRunWaitTime) + DATA_.cMATH.GetRate(DATA_.viewSPC.nWorkTime, DATA_.viewSPC.nRunWaitTime);
            dclRUN_DOWN.DigitText = DATA_.cMATH.IntToTime(DATA_.viewSPC.nRunDownTime) + DATA_.cMATH.GetRate(DATA_.viewSPC.nWorkTime, DATA_.viewSPC.nRunDownTime);
            dclPAUSE_CNT.DigitText = DATA_.viewSPC.nPauseCount.ToString();

            try
            {
                if (DATA_.viewSPC.nPauseCount > 0)
                {
                    lbMtba.Text = "MTBA = " + string.Format("{0:0.00}", DATA_.viewSPC.nRunTime / DATA_.viewSPC.nPauseCount);
                    lbMtbf.Text = "MTBF = " + string.Format("", (DATA_.viewSPC.nRunTime - DATA_.viewSPC.nStopTime) / DATA_.viewSPC.nPauseCount);
                }
            }
            catch (Exception exc) { LogWR_.SaveLogException("frmLOG -> tmrHISTORY_Tick(MTB)", exc); }

            DRAW_CHART();
        }
    }
}