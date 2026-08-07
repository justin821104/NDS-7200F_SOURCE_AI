using LIB_.DEFINE;
using Object;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NDS_7200E.FORMS.COMMON
{
    public partial class FrmMSDN : Form
    {
        public enum MSDCCheking
        {
            Ready = 0,
            Open = 1,
            Close = 2
        }
        bool[] bTEST = new bool[13];
        double[] CheckTime = new double[13];
        int[] nCHECKING = new int[13];
        bool bSETTING = false; // msdc 파라메타 셋팅 확인 (true : 파라메타 티칭 화면, false : msdc 검사 화면)

        Label[] LB_MONTHLY;
        Label[] LB_WEEKLY;
        Label[] LB_CHECK_HOUR;
        Label[] LB_DAILY;
        Label[] LB_EXEC_TIME;

        Label[] IDOOR;
        Label[] lbCheckingValue;
        Label[] LB_SAFETY_DEVICES;
        Label[] L_SAFETY_DEVICES;
        Label[] LB_EXEC;
        Label[] LB_CHECK_DATE;
        Label[] LB_CHECK_BY;

        Button[] BtnTEST;
        Label[] LB_RESULT;
        CheckBox[] CHK_OK;

        Label[] LB_BEFORE_CHECK_DATE;
        Label[] LB_BEFORE_CHECK_BY;

        public FrmMSDN()
        {
            InitializeComponent();

            CHK_OK = new CheckBox[] { CHK_OK_1, CHK_OK_2, CHK_OK_3, CHK_OK_4, CHK_OK_5, CHK_OK_6, CHK_OK_7, CHK_OK_8, CHK_OK_9, CHK_OK_10, CHK_OK_11, CHK_OK_12, CHK_OK_13 };

            BtnTEST = new Button[] { BTN_CHECK_1, BTN_CHECK_2, BTN_CHECK_3, BTN_CHECK_4, BTN_CHECK_5, BTN_CHECK_6, BTN_CHECK_7, BTN_CHECK_8, BTN_CHECK_9, BTN_CHECK_10, BTN_CHECK_11, BTN_CHECK_12, BTN_CHECK_13 };
            LB_RESULT = new Label[] { LB_RESULT_1, LB_RESULT_2, LB_RESULT_3, LB_RESULT_4, LB_RESULT_5, LB_RESULT_6, LB_RESULT_7, LB_RESULT_8, LB_RESULT_9, LB_RESULT_10, LB_RESULT_11, LB_RESULT_12, LB_RESULT_13 };

            IDOOR = new Label[] { IDOOR_1, IDOOR_2, IDOOR_3, IDOOR_4, IDOOR_5, IDOOR_6, IDOOR_7, IDOOR_8, IDOOR_9, IDOOR_10, IDOOR_11, IDOOR_12, IDOOR_13 };
            lbCheckingValue = new Label[] { lbCheckingValue_1, lbCheckingValue_2, lbCheckingValue_3, lbCheckingValue_4, lbCheckingValue_5, lbCheckingValue_6, lbCheckingValue_7, lbCheckingValue_8, lbCheckingValue_9, lbCheckingValue_10, lbCheckingValue_11, lbCheckingValue_12, lbCheckingValue_13 };
            LB_SAFETY_DEVICES = new Label[] { LB_SAFETY_DEVICES_1, LB_SAFETY_DEVICES_2, LB_SAFETY_DEVICES_3, LB_SAFETY_DEVICES_4, LB_SAFETY_DEVICES_5, LB_SAFETY_DEVICES_6, LB_SAFETY_DEVICES_7, LB_SAFETY_DEVICES_8, LB_SAFETY_DEVICES_9, LB_SAFETY_DEVICES_10, LB_SAFETY_DEVICES_11, LB_SAFETY_DEVICES_12, LB_SAFETY_DEVICES_13 };
            L_SAFETY_DEVICES = new Label[] { L_SAFETY_DEVICES_1, L_SAFETY_DEVICES_2, L_SAFETY_DEVICES_3, L_SAFETY_DEVICES_4, L_SAFETY_DEVICES_5, L_SAFETY_DEVICES_6, L_SAFETY_DEVICES_7, L_SAFETY_DEVICES_8, L_SAFETY_DEVICES_9, L_SAFETY_DEVICES_10, L_SAFETY_DEVICES_11, L_SAFETY_DEVICES_12, L_SAFETY_DEVICES_13 };
            LB_EXEC = new Label[] { LB_EXEC_1, LB_EXEC_2, LB_EXEC_3, LB_EXEC_4, LB_EXEC_5, LB_EXEC_6, LB_EXEC_7, LB_EXEC_8, LB_EXEC_9, LB_EXEC_10, LB_EXEC_11, LB_EXEC_12, LB_EXEC_13 };

            LB_CHECK_DATE = new Label[] { LB_CHECK_DATE_1, LB_CHECK_DATE_2, LB_CHECK_DATE_3, LB_CHECK_DATE_4, LB_CHECK_DATE_5, LB_CHECK_DATE_6, LB_CHECK_DATE_7, LB_CHECK_DATE_8, LB_CHECK_DATE_9, LB_CHECK_DATE_10, LB_CHECK_DATE_11, LB_CHECK_DATE_12, LB_CHECK_DATE_13 };
            LB_CHECK_BY = new Label[] { LB_CHECK_BY_1, LB_CHECK_BY_2, LB_CHECK_BY_3, LB_CHECK_BY_4, LB_CHECK_BY_5, LB_CHECK_BY_6, LB_CHECK_BY_7, LB_CHECK_BY_8, LB_CHECK_BY_9, LB_CHECK_BY_10, LB_CHECK_BY_11, LB_CHECK_BY_12, LB_CHECK_BY_13 };

            LB_MONTHLY = new Label[] { LB_MONTHLY_1, LB_MONTHLY_2, LB_MONTHLY_3, LB_MONTHLY_4, LB_MONTHLY_5, LB_MONTHLY_6, LB_MONTHLY_7, LB_MONTHLY_8, LB_MONTHLY_9, LB_MONTHLY_10, LB_MONTHLY_11, LB_MONTHLY_12, LB_MONTHLY_13 };
            LB_WEEKLY = new Label[] { LB_WEEKLY_1, LB_WEEKLY_2, LB_WEEKLY_3, LB_WEEKLY_4, LB_WEEKLY_5, LB_WEEKLY_6, LB_WEEKLY_7, LB_WEEKLY_8, LB_WEEKLY_9, LB_WEEKLY_10, LB_WEEKLY_11, LB_WEEKLY_12, LB_WEEKLY_13 };
            LB_CHECK_HOUR = new Label[] { LB_CHECK_HOUR_1, LB_CHECK_HOUR_2, LB_CHECK_HOUR_3, LB_CHECK_HOUR_4, LB_CHECK_HOUR_5, LB_CHECK_HOUR_6, LB_CHECK_HOUR_7, LB_CHECK_HOUR_8, LB_CHECK_HOUR_9, LB_CHECK_HOUR_10, LB_CHECK_HOUR_11, LB_CHECK_HOUR_12, LB_CHECK_HOUR_13 };
            LB_DAILY = new Label[] { LB_DAILY_1, LB_DAILY_2, LB_DAILY_3, LB_DAILY_4, LB_DAILY_5, LB_DAILY_6, LB_DAILY_7, LB_DAILY_8, LB_DAILY_9, LB_DAILY_10, LB_DAILY_11, LB_DAILY_12, LB_DAILY_13 };
            LB_EXEC_TIME = new Label[] { LB_EXEC_TIME_1, LB_EXEC_TIME_2, LB_EXEC_TIME_3, LB_EXEC_TIME_4, LB_EXEC_TIME_5, LB_EXEC_TIME_6, LB_EXEC_TIME_7, LB_EXEC_TIME_8, LB_EXEC_TIME_9, LB_EXEC_TIME_10, LB_EXEC_TIME_11, LB_EXEC_TIME_12, LB_EXEC_TIME_13 };

            LB_BEFORE_CHECK_DATE = new Label[] { LB_BEFORE_CHECK_DATE_1, LB_BEFORE_CHECK_DATE_2, LB_BEFORE_CHECK_DATE_3, LB_BEFORE_CHECK_DATE_4, LB_BEFORE_CHECK_DATE_5, LB_BEFORE_CHECK_DATE_6, LB_BEFORE_CHECK_DATE_7, LB_BEFORE_CHECK_DATE_8, LB_BEFORE_CHECK_DATE_9, LB_BEFORE_CHECK_DATE_10, LB_BEFORE_CHECK_DATE_11, LB_BEFORE_CHECK_DATE_12, LB_BEFORE_CHECK_DATE_13 };
            LB_BEFORE_CHECK_BY = new Label[] { LB_BEFORE_CHECK_BY_1, LB_BEFORE_CHECK_BY_2, LB_BEFORE_CHECK_BY_3, LB_BEFORE_CHECK_BY_4, LB_BEFORE_CHECK_BY_5, LB_BEFORE_CHECK_BY_6, LB_BEFORE_CHECK_BY_7, LB_BEFORE_CHECK_BY_8, LB_BEFORE_CHECK_BY_9, LB_BEFORE_CHECK_BY_10, LB_BEFORE_CHECK_BY_11, LB_BEFORE_CHECK_BY_12, LB_BEFORE_CHECK_BY_13 };

            SET_FRAME(pDATA, false, 0, 56, 1283, 810);
        }

        public void SET_FRAME(Panel p, bool b, int X, int Y, int W, int H)
        {
            p.Visible = b;
            p.Location = new Point(X, Y);
            p.Size = new Size(W, H);
            p.BringToFront();
        }
        private void FRAME_SET(Panel p, int X, int Y, int W, int H) { SET_FRAME(p, true, X, Y, W, H); }
        private void FrmMSDN_Load(object sender, EventArgs e) { /*SET_FRAME(pDATA, false, 0, 56, 1283, 775);*/ } //6, 56 1283, 515 -> 1277, 775 // 파라메타 입력 화면 

        void Ini_Label()
        {
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                LB_SAFETY_DEVICES[n].Text = CDI.Name[CDI.MSDC_FRAME_DOOR[n]];
                L_SAFETY_DEVICES[n].Text = CDI.Name[CDI.MSDC_FRAME_DOOR[n]];

                LB_CHECK_DATE[n].Text = "";
                LB_EXEC[n].Text = MSDC.Get[/*n*/0].ExecTime.ToString();
                CHK_OK[n].Checked = false;
                LB_CHECK_BY[n].Text = MSDC.CheckID[n];

                MSDC.CheckData[n] = "";
                MSDC.CheckID[n] = "";

                CheckTime[n] = 0;
                MSDC.Ng[n] = false;
                nCHECKING[n] = (int)MSDCCheking.Ready;
                bTEST[n] = false;
            }

            for (int n = 0; n < MSDC.Cnt; n++)
            {
                Label L = Controls.Find("LB_RESULT_" + (n + 1).ToString(), true).FirstOrDefault() as Label;
                if (L != null)
                {
                    if (MSDC.Ok[n])
                    {
                        L.BackColor = Color.Lime;
                        L.ForeColor = Color.White;
                        L.Text = "GOOD";
                    }
                    else
                    {
                        L.BackColor = Color.White;
                        L.ForeColor = Color.Black;
                        L.Text = "READY";
                    }
                }
            }
        }
        void Ini_BeforeCheckLog()
        {
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                LB_BEFORE_CHECK_BY[n].Text = MSDC.Log[n].ID;
                LB_BEFORE_CHECK_DATE[n].Text = MSDC.Log[n].CheckTime;
            }
        }
        void ViewData()
        {
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                LB_MONTHLY[n].Text = MSDC.Get[n].Monthly.ToString();
                LB_WEEKLY[n].Text = MSDC.Get[n].Weekly.ToString();
                LB_CHECK_HOUR[n].Text = MSDC.Get[n].CheckTime.ToString();
                LB_EXEC_TIME[n].Text = MSDC.Get[n].ExecTime.ToString();
                LB_DAILY[n].Text = MSDC.Get[n].Daily.ToString();

                LB_EXEC[n].Text = MSDC.Get[/*n*/0].ExecTime.ToString();
            }
        }

        public void SetAction(bool Teaching = false)
        {
            MSDC.View = true;
            Ini_Label();
            if (Teaching)
            {
                FRAME_SET(pDATA, 0, 56, 1283, 810); // 파라메타 입력 화면 VIEWER
                bSETTING = true;
                MSDC.Checking = false;
            }
            else
            {
                LB_ID.Text = "ID : " + CStr.Is[CStr.MSDC_ID];
                FileWR_.BeforeCheckLog();
                Ini_BeforeCheckLog();
                pDATA.Visible = false; // 파라메타 입력 화면 
                bSETTING = false;
                MSDC.Checking = true;
            }
            ViewData();
            timer.Enabled = true;
            tSEC.Enabled = true;
            Show();
            BringToFront();
        }

        void Check_(int nINDEX)
        {
            LB_RESULT[nINDEX].Text = "CHECKING";
            LB_RESULT[nINDEX].BackColor = Color.White;
            LB_RESULT[nINDEX].ForeColor = Color.Black;
        }
        private void CHECK_Click(object sender, EventArgs e)
        {
            Button B = sender as Button;
            int nINDEX = B.TabIndex;

            if (bTEST[nINDEX] || MSDC.Ok[nINDEX]) return;

            //EMO 부터는 스핀들 회전 OFF 후 전원 버튼 OFF 추가 필요!!!


            Check_(nINDEX);
            MSDC.Ok[nINDEX] = false;
            MSDC.Ng[nINDEX] = false;
            CheckTime[nINDEX] = 0;
            nCHECKING[nINDEX] = (int)MSDCCheking.Ready;
            bTEST[nINDEX] = true;
        }

        void OK_(int nINDEX)
        {
            LB_RESULT[nINDEX].Text = "GOOD";
            LB_RESULT[nINDEX].BackColor = Color.Lime;
            LB_RESULT[nINDEX].ForeColor = Color.White;

            string mTitle = "";
            if (MSDC.MonthlyTest)
            {
                mTitle = "[MONTHLY " + CStr.Is[CStr.MSDC_MONTHLY] + "]";
            }
            if (MSDC.WeeklyTest)
            {
                if (mTitle == "") mTitle = "[WEEKLY " + CStr.Is[CStr.MSDC_WEEKLY] + "]";
                else mTitle += "[WEEKLY " + CStr.Is[CStr.MSDC_WEEKLY] + "]";
            }
            if (MSDC.DailyTest)
            {
                if (mTitle == "") mTitle = "[DAILY " + CStr.Is[CStr.MSDC_DAILY] + "]";
                else mTitle += "[WEEKLY " + CStr.Is[CStr.MSDC_WEEKLY] + "]";
            }
            MSDC.CheckData[nINDEX] = LogWR_.GET_DATA("/") + ETC.NewLine + LogWR_.GET_TIME(":");
            MSDC.CheckID[nINDEX] = CStr.Is[CStr.MSDC_ID];
            LogWR_.SaveLogOperate("[MSDC] " + CDI.Name[CDI.MSDC_FRAME_DOOR[nINDEX]] + " OK //" + mTitle + " CHECK BY " + MSDC.CheckID[nINDEX], "SET");
            FileWR_.WRITE_MSDCCheckLog(nINDEX, MSDC.CheckID[nINDEX], LogWR_.GET_DATA("/") + ',' + LogWR_.GET_TIME(":"));
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            BTN_HOME.Enabled = bSETTING ? false : true;
            BTN_MSDC_SETTING.BackColor = bSETTING ? Color.Lime : Color.White;
            BTN_SAVE.Visible = bSETTING ? true : false;
            BTN_CLOSE.Visible = bSETTING ? true : false;

            bool bCheckEnd = true;
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                BtnTEST[n].Enabled = MSDC.MonthlyTest || MSDC.WeeklyTest || MSDC.DailyTest ? true : false;
                BtnTEST[n].ForeColor = bTEST[n] ? Color.Lime : Color.White;
                IDOOR[n].BackColor = CDI.Is[CDI.MSDC_FRAME_DOOR[n]] ? Color.Lime : Color.White;
                lbCheckingValue[n].Text = nCHECKING[n].ToString();
                LB_EXEC[n].Text = bTEST[n] ? CheckTime[n].ToString() + " (" + MSDC.Get[n/*0*/].ExecTime.ToString() + ")" : MSDC.Get[n/*0*/].ExecTime.ToString();
                CHK_OK[n].Enabled = bTEST[n];

                //DDOR CHECK 상태 확인  //DOOR SENSOR로 상태 확인 변경 !!!!
                if (bTEST[n])
                {
                    if (nCHECKING[n] == (int)MSDCCheking.Ready)
                    {
                        if (!CDI.Is[CDI.MSDC_FRAME_DOOR[n]]) nCHECKING[n] = (int)MSDCCheking.Open;
                    }
                    if (nCHECKING[n] == (int)MSDCCheking.Open)
                    {
                        if (CHK_OK[n].Checked || CDI.Is[CDI.MSDC_FRAME_DOOR[n]]) nCHECKING[n] = (int)MSDCCheking.Close;
                    }
                    if (nCHECKING[n] == (int)MSDCCheking.Close)
                    {
                        MSDC.Ok[n] = true;
                        bTEST[n] = false;
                        nCHECKING[n] = (int)MSDCCheking.Ready;

                        OK_(n);
                        LB_CHECK_DATE[n].Text = MSDC.CheckData[n];
                        LB_CHECK_BY[n].Text = MSDC.CheckID[n];
                    }
                } // DDOR CHECK 상태 확인
                if (!MSDC.Ok[n]) bCheckEnd = false;
            }
            if (bCheckEnd && MSDC.Checking)
            {
                if (CMC.Is[CMC.UseMSDCAutoClose] == (int)eUSE.Use)
                {
                    bool bResult = true;
                    for (int n = 0; n < MSDC.Cnt; n++)
                    {
                        if (bTEST[n]) return;
                    }
                    for (int n = 0; n < MSDC.Cnt; n++)
                    {
                        if (!MSDC.Ok[n]) bResult = false;
                    }
                    MSDC.DailyTest = MSDC.DailyTest ? !bResult : false;
                    MSDC.WeeklyTest = MSDC.WeeklyTest ? !bResult : false;
                    MSDC.MonthlyTest = MSDC.MonthlyTest ? !bResult : false;

                    MSDC.View = false;
                    timer.Enabled = false;
                    tSEC.Enabled = false;
                    this.Hide();
                }
            }
            PTEST_BOX.Visible = DATA_.eLoginLevel >= eLogLevel.SOFT || DATA_.bBD;
        }

        void NG_(int nINDEX)
        {
            LB_RESULT[nINDEX].Text = "FAIL";
            LB_RESULT[nINDEX].BackColor = Color.Red;
            LB_RESULT[nINDEX].ForeColor = Color.White;
        }
        private void tSEC_Tick(object sender, EventArgs e)
        {
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                if (bTEST[n])
                {
                    if (MSDC.Get[n/*0*/].ExecTime <= CheckTime[n])
                    {
                        bTEST[n] = false;
                        if (!MSDC.Ok[n])
                        {
                            MSDC.Ng[n] = true;
                            NG_(n);
                        }
                    }
                    else CheckTime[n]++;
                }
            }
        }

        private void BTN_MSDC_SETTING_Click(object sender, EventArgs e)
        {
            bool viewer = true;
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                if (bSETTING || bTEST[n]) viewer = false;
            }
            if (viewer)
            {
                FRAME_SET(pDATA, 0, 56, 1283, 810); // 파라메타 입력 화면  VIEWER
                bSETTING = true;
            }
        } // hk.park

        private void BTN_HOME_Click(object sender, EventArgs e)
        {
            bool bResult = true;
            for (int n = 0; n < bTEST.Length; n++)
            {
                if (bTEST[n]) return;
            }
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                if (!MSDC.Ok[n]) bResult = false;
            }
            if (bResult) MSDC.Checking = false;

            MSDC.DailyTest = MSDC.DailyTest ? !bResult : false;
            MSDC.WeeklyTest = MSDC.WeeklyTest ? !bResult : false;
            MSDC.MonthlyTest = MSDC.MonthlyTest ? !bResult : false;

            MSDC.View = false;
            timer.Enabled = false;
            tSEC.Enabled = false;
            this.Hide();
        } // hk.park

        void Save()
        {
            for (int n = 0; n < MSDC.Cnt; n++)
            {
                MSDC.Get[n].Monthly = int.Parse(LB_MONTHLY[n].Text);
                MSDC.Get[n].Weekly = int.Parse(LB_WEEKLY[n].Text);
                MSDC.Get[n].CheckTime = int.Parse(LB_CHECK_HOUR[n].Text);
                MSDC.Get[n].Daily = int.Parse(LB_DAILY[n].Text);
                MSDC.Get[n].ExecTime = int.Parse(LB_EXEC_TIME[n].Text);
            }
            FileWR_.WRITE_MSDC();
        }
        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == MessageBox.Show("SAVE MSDC PARAMETER ?", "Select", MessageBoxButtons.OKCancel))
            {
                MSDC.Old = MSDC.Get;
                Save();
                ViewData();
            }
        } // hk.park

        private void BTN_CLOSE_Click(object sender, EventArgs e)
        {
            MSDC.View = false;
            MSDC.Checking = false;

            bSETTING = false;
            pDATA.Visible = false; // 파라메타 입력 화면 

            MSDC.Teaching = false;
            timer.Enabled = false;
            tSEC.Enabled = false;
            this.Hide();
        } // hk.park

        private void MSDC_PARA_DoubleClick(object sender, EventArgs e)
        {
            Label L = sender as Label;
            string msg = L.Tag.ToString();
            DEF.TenKeyOption = false;
            UTIL_.OpenKeypad_Label(msg, ref L, DEF.TenKeyOption, Color.Black);
            int nVALUE = int.Parse(L.Text);

            //0값이면 사용 안함!!
            if (msg == "MONTHLY")
            {
                if (nVALUE < 0) L.Text = "0";
                if (nVALUE > 12) L.Text = "12";
            } //1~12
            if (msg == "WEEKLY")
            {
                if (nVALUE < 0) L.Text = "0";
                if (nVALUE > 7) L.Text = "7";
            } //1~7
            if (msg == "CHECK HOUR")
            {
                if (nVALUE < 0) L.Text = "0";
                if (nVALUE > 24) L.Text = "24";
            } //0~23
            if (msg == "DAILY")
            {
                if (nVALUE < 0) L.Text = "0";
                if (nVALUE > 24) L.Text = "24";
            } //0~23
        }
    }
}