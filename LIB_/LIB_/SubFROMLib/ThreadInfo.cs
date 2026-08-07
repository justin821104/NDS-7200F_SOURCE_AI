using Object;
using System;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class ThreadInfo : Form
    {
        public ThreadInfo()
        {
            InitializeComponent();
        }

        private void swClose_Click(object sender, EventArgs e)
        {
            timer.Enabled = false;
            this.Hide();
        }

        private void FRMThreadInfo_Load(object sender, EventArgs e)
        {
            cb_1.Items.Clear();
            for (int i = 0; i < DATA_.THREAD; i++)
            {
                cb_1.Items.Add(DATA_.ThreadName[i]);
            }
            cb_1.SelectedIndex = 0;
        }

        public void SET_ACTION()
        {
            timer.Enabled = true;
            Show();
        }

        private string Report_Thread(int thNUM)
        {
            string s = "[ " + DATA_.ThreadName[thNUM] + " ]" + ETC.CrLf;
            s += "THREAD STATE = " + DATA_.LogThread[thNUM].thSts + ETC.CrLf;
            s += "THREAD USE-STATUS = " + DATA_.LogThread[thNUM].Use.ToString();

            s += ETC.CrLf + " =====< LOGIC >===== " + ETC.CrLf;
            s += "LOGIC = " + DATA_.LogThread[thNUM].Logic + ETC.CrLf;
            s += "[START TIME] " + DATA_.LogThread[thNUM].pfLogic.sTime + " → ";
            s += "[END TIME] " + DATA_.LogThread[thNUM].pfLogic.eTime + ETC.CrLf;

            s += ETC.CrLf + " =====< ACTION >===== " + ETC.CrLf;
            s += "ACTION = " + DATA_.LogThread[thNUM].Action + ETC.CrLf;
            s += "[START TIME] " + DATA_.LogThread[thNUM].pfAction.sTime + " → ";
            s += "[END TIME] " + DATA_.LogThread[thNUM].pfAction.eTime + ETC.CrLf;

            s += ETC.CrLf + " =====<Wait>===== " + ETC.CrLf;
            s += "WAITING STATE = " + DATA_.LogThread[thNUM].Wait + ETC.CrLf;
            return s;
        }

        private void swRePort_Click(object sender, EventArgs e)
        {
            sdHistory.InitialDirectory = PATH_.STANDARD;
            if (sdHistory.ShowDialog() != DialogResult.OK) return;
            string[] ss = new string[DATA_.THREAD];
            for (int i = 0; i < DATA_.THREAD; i++)
            {
                ss[i] = Report_Thread(i);
            }

            string sALL = "";
            for (int i = 0; i < DATA_.THREAD; i++)
            {
                sALL += ss[i] + ETC.CrLf;
            }
            FILE_.WR_File(sdHistory.FileName, sALL, false);
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;
            int thNUM = cb_1.SelectedIndex;
            if (thNUM < 0)
            {
                timer.Enabled = true;
                return;
            }
            editInfo.Text = Report_Thread(thNUM);
            if (DATA_.eLoginLevel != eLogLevel.SOFT) this.Hide();
            timer.Enabled = true;
        }
    }
}