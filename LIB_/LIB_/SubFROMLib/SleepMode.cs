using LIB_.DEFINE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class SleepMode : Form
    {
        public Stopwatch tSTAMP = Stopwatch.StartNew();
        string strElapsedTime = string.Empty;

        public SleepMode()
        {
            InitializeComponent();
        }

        public void RD_SM()
        {
            tmrSM.Enabled = true;

            CDO.Is[CDO.MACHINE_TOP_LAMP] = false;
            CDO.Is[CDO.MACHINE_BTM_LAMP] = false;
            CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] = false;
            CDO.Is[CDO.SERVO_MAIN_POSER] = false;

            tSTAMP.Restart();
            this.ShowDialog();
        }

        private void tmrSM_Tick(object sender, EventArgs e)
        {
            dTxtElap.Visible = true;
            strElapsedTime = String.Format("{0:00}", tSTAMP.Elapsed.Hours) + ":";
            strElapsedTime += (String.Format("{0:00}", tSTAMP.Elapsed.Minutes) + ":");
            strElapsedTime += (String.Format("{0:00}", tSTAMP.Elapsed.Seconds));
            dTxtElap.DigitText = strElapsedTime;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            CBit.Is[CBit.BitSleepMode] = false;
            CInt.Is[CInt.CntSleepMode] = 0;
            tmrSM.Enabled = false;
            dTxtElap.Visible = false;
            Visible = false;
        }
    }
}
