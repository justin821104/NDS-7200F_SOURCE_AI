using LIB_.DEFINE;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class FRMDoorOpen : Form
    {
        public Stopwatch tSTAMP = new Stopwatch();
        string sElapsedTime = "";
        public bool bViewer = false;
        private readonly Label[] Door;
        //1284, 1027
        public FRMDoorOpen()
        {
            InitializeComponent();

            Door = new Label[] { DOOR_CLOSE_1, DOOR_CLOSE_2, DOOR_CLOSE_3, DOOR_CLOSE_4, DOOR_CLOSE_5, DOOR_CLOSE_6, DOOR_CLOSE_7,
                                DOOR_CLOSE_8, DOOR_CLOSE_9
            };
        }

        public void ScreenLock()
        {
            tSTAMP.Restart();
            bViewer = true;
            TMR.Enabled = true;
            //this.ShowDialog();
            Show();
            BringToFront();
        }

        public void ScreenUnLock()
        {
            bViewer = false;
            TMR.Enabled = false;
            //Visible = false;
            this.Hide();
        }

        private void TMR_Tick(object sender, EventArgs e)
        {
            sElapsedTime = String.Format("{0:00}", tSTAMP.Elapsed.Hours) + ":";
            sElapsedTime += String.Format("{0:00}", tSTAMP.Elapsed.Minutes) + ":";
            sElapsedTime += String.Format("{0:00}", tSTAMP.Elapsed.Seconds);
            dTxtElap.DigitText = sElapsedTime;

            for (int n = 0; n < Door.Length; n++)
            {
                Door[n].BackColor = CDI.Is[CDI.DoorScreen[n]] ? Color.Lime : Color.White;
            }

            //모터 구동 축 있으면 정지!!!
            if (DATA_.eMCStatus != Object.eMachineStatus.AUTO && bViewer)
            {
                for (int m = 0; m < CM.Cnt; m++)
                {
                    if (CM.STS[m].bBusy)
                    {
                        LAB_.EStop(m, "Door Open - Motion Stop");
                    }
                }
            }
        }
    }
}
