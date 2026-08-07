using LIB_.DEFINE;
using NDS_7200E.MODULE;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class FRMGEMStop : Form
    {
        FileInfo fileinfo = new FileInfo(Application.ExecutablePath);
        public string[] LossInputLabel = new string[20];
        public string[] LossInputMessage = new string[20];
        public string SelectLossInputMessage;
        public string[] SubInputLabel = new string[10];
        public int nSelectNum = -1;
        public int nSelectSubNum = -1;
        long TackStart = 0, TackEnd = 0, Tack = 0;

        public FRMGEMStop()
        {
            InitializeComponent();

            READ_LABEL();
        }

        public void READ_LABEL()
        {
            string filePath = fileinfo.Directory.FullName + @"\Machine Data_Loss\Loss.txt";
            FileInfo isfile = new FileInfo(filePath);
            if (isfile.Exists == false) return;
            string[] lineOfContents = File.ReadAllLines(filePath, Encoding.Default);
            int linecount;
            foreach (var line in lineOfContents)
            {
                string[] temp = line.Split(';');
                if (temp[0] == "") return;
                linecount = int.Parse(temp[0]);
                switch (linecount)
                {
                    case 1:
                        btnLossInput1.Visible = true;
                        lbLossInput1.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput1.Text = temp[0];//tokens[0];
                            lbLossInput1.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput1.Text = temp[1];//tokens[0];
                            lbLossInput1.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput1.Text;
                        LossInputMessage[linecount - 1] = lbLossInput1.Text;
                        break;
                    case 2:
                        btnLossInput2.Visible = true;
                        lbLossInput2.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput2.Text = temp[0];//tokens[0];
                            lbLossInput2.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput2.Text = temp[1];//tokens[0];
                            lbLossInput2.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput2.Text;
                        LossInputMessage[linecount - 1] = lbLossInput2.Text;
                        break;
                    case 3:
                        btnLossInput3.Visible = true;
                        lbLossInput3.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput3.Text = temp[0];//tokens[0];
                            lbLossInput3.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput3.Text = temp[1];//tokens[0];
                            lbLossInput3.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput3.Text;
                        LossInputMessage[linecount - 1] = lbLossInput3.Text;
                        break;
                    case 4:
                        btnLossInput4.Visible = true;
                        lbLossInput4.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput4.Text = temp[0];//tokens[0];
                            lbLossInput4.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput4.Text = temp[1];//tokens[0];
                            lbLossInput4.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput4.Text;
                        LossInputMessage[linecount - 1] = lbLossInput4.Text;
                        break;
                    case 5:
                        btnLossInput5.Visible = true;
                        lbLossInput5.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput5.Text = temp[0];//tokens[0];
                            lbLossInput5.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput5.Text = temp[1];//tokens[0];
                            lbLossInput5.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput5.Text;
                        LossInputMessage[linecount - 1] = lbLossInput5.Text;
                        break;
                    case 6:
                        btnLossInput6.Visible = true;
                        lbLossInput6.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput6.Text = temp[0];//tokens[0];
                            lbLossInput6.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput6.Text = temp[1];//tokens[0];
                            lbLossInput6.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput6.Text;
                        LossInputMessage[linecount - 1] = lbLossInput6.Text;
                        break;
                    case 7:
                        btnLossInput7.Visible = true;
                        lbLossInput7.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput7.Text = temp[0];//tokens[0];
                            lbLossInput7.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput7.Text = temp[1];//tokens[0];
                            lbLossInput7.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput7.Text;
                        LossInputMessage[linecount - 1] = lbLossInput7.Text;
                        break;
                    case 8:
                        btnLossInput8.Visible = true;
                        lbLossInput8.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput8.Text = temp[0];//tokens[0];
                            lbLossInput8.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput8.Text = temp[1];//tokens[0];
                            lbLossInput8.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput8.Text;
                        LossInputMessage[linecount - 1] = lbLossInput8.Text;
                        break;
                    case 9:
                        btnLossInput9.Visible = true;
                        lbLossInput9.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput9.Text = temp[0];//tokens[0];
                            lbLossInput9.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput9.Text = temp[1];//tokens[0];
                            lbLossInput9.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput9.Text;
                        LossInputMessage[linecount - 1] = lbLossInput9.Text;
                        break;
                    case 10:
                        btnLossInput10.Visible = true;
                        lbLossInput10.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput10.Text = temp[0];//tokens[0];
                            lbLossInput10.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput10.Text = temp[1];//tokens[0];
                            lbLossInput10.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput10.Text;
                        LossInputMessage[linecount - 1] = lbLossInput10.Text;
                        break;
                    case 11:
                        btnLossInput11.Visible = true;
                        lbLossInput11.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput11.Text = temp[0];//tokens[0];
                            lbLossInput11.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput11.Text = temp[1];//tokens[0];
                            lbLossInput11.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput11.Text;
                        LossInputMessage[linecount - 1] = lbLossInput11.Text;
                        break;
                    case 12:
                        btnLossInput12.Visible = true;
                        lbLossInput12.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput12.Text = temp[0];//tokens[0];
                            lbLossInput12.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput12.Text = temp[1];//tokens[0];
                            lbLossInput12.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput12.Text;
                        LossInputMessage[linecount - 1] = lbLossInput12.Text;
                        break;
                    case 13:
                        btnLossInput13.Visible = true;
                        lbLossInput13.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput13.Text = temp[0];//tokens[0];
                            lbLossInput13.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput13.Text = temp[1];//tokens[0];
                            lbLossInput13.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput13.Text;
                        LossInputMessage[linecount - 1] = lbLossInput13.Text;
                        break;
                    case 14:
                        btnLossInput14.Visible = true;
                        lbLossInput14.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput14.Text = temp[0];//tokens[0];
                            lbLossInput14.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput14.Text = temp[1];//tokens[0];
                            lbLossInput14.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput14.Text;
                        LossInputMessage[linecount - 1] = lbLossInput14.Text;
                        break;
                    case 15:
                        btnLossInput15.Visible = true;
                        lbLossInput15.Visible = true;
                        if ((temp.Length) == 2)
                        {
                            btnLossInput15.Text = temp[0];//tokens[0];
                            lbLossInput15.Text = temp[1];
                        }
                        else
                        {
                            btnLossInput15.Text = temp[1];//tokens[0];
                            lbLossInput15.Text = temp[2];
                        }
                        LossInputLabel[linecount - 1] = btnLossInput15.Text;
                        LossInputMessage[linecount - 1] = lbLossInput15.Text;
                        break;
                    default:
                        break;
                }
            }
        }

        void RESET_SUBLOSS_BUTTON()
        {
            for (int i = 0; i < 20; i++)
            {
                if (Controls.Find("btnLossSubInput" + (i + 1).ToString(), true).FirstOrDefault() is Button nBTN) nBTN.Visible = false;
            }
        }
        public bool READ_SUB_LABEL(int NumLass)
        {
            RESET_SUBLOSS_BUTTON();
            string filePath = fileinfo.Directory.FullName + @"\Machine Data_Loss\LossDetail.txt";
            FileInfo isfile = new FileInfo(filePath);
            if (isfile.Exists == false) return false;
            string[] lineOfContents = File.ReadAllLines(filePath, Encoding.Default);
            int linecount = 0;
            foreach (var line in lineOfContents)
            {
                string[] temp = line.Split(';');
                if (temp[0] == "") return false;
                linecount = int.Parse(temp[0]);

                if (NumLass == linecount)
                {
                    int nCnt = 0;
                    if (temp.Length > 2)
                    {
                        for (int i = 2; i < temp.Length; i++)
                        {
                            if (Controls.Find("btnLossSubInput" + (nCnt + 1).ToString(), true).FirstOrDefault() is Button nBTN)
                            {
                                nBTN.Visible = true;
                                nBTN.Text = temp[i];
                            }
                            nCnt++;
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        void ReestLossButton()
        {
            for (int i = 0; i < 20; i++)
            {
                if (Controls.Find("btnLossInput" + (i + 1).ToString(), true).FirstOrDefault() is Button nBTN) nBTN.BackColor = Color.Silver;
            }
        }
        void SelectLossButton(int Index)
        {
            ReestLossButton();
            if (Controls.Find("btnLossInput" + Index.ToString(), true).FirstOrDefault() is Button nBtn) nBtn.BackColor = Color.Lime;
        }

        public void INI()
        {
            nSelectNum = -1;
            nSelectSubNum = -1;
            tclLOSS.SelectedIndex = 0;
            lblLoss.Text = "Loss Of Input";
            lbSELECT.Text = nSelectNum.ToString() + "/" + nSelectSubNum.ToString();
            ReestLossButton();
            Show();
            TackStart = Environment.TickCount;
        }

        private void btnLossInput1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Name == "btnLossInput1")        nSelectNum = 0;     //Waiting              
            else if (btn.Name == "btnLossInput2")   nSelectNum = 1;     //Work Preparation
            else if (btn.Name == "btnLossInput3")   nSelectNum = 2;     //Materrial Problem
            else if (btn.Name == "btnLossInput4")   nSelectNum = 3;     //Change Over
            else if (btn.Name == "btnLossInput5")   nSelectNum = 4;     //Quality Problem
            else if (btn.Name == "btnLossInput6")   nSelectNum = 5;     //Re-Work
            else if (btn.Name == "btnLossInput7")   nSelectNum = 6;     //Production Line Samping
            else if (btn.Name == "btnLossInput8")   nSelectNum = 7;     //Maintenance
            else if (btn.Name == "btnLossInput9")   nSelectNum = 8;     //BreakDown
            else if (btn.Name == "btnLossInput10")  nSelectNum = 9;     //Non Scheduled time
            else if (btn.Name == "btnLossInput11")  nSelectNum = 10;    //RECESS DINING
            else if (btn.Name == "btnLossInput12")  nSelectNum = 11;    //Shift Work
            else if (btn.Name == "btnLossInput13")  nSelectNum = 12;    //Non Scheduled time
            else if (btn.Name == "btnLossInput14")  nSelectNum = 13;    //RECESS DINING
            else if (btn.Name == "btnLossInput15")  nSelectNum = 14;    //Shift Work
            else return;
            nSelectNum += 1;
            nSelectSubNum = -1;
            lbSELECT.Text = nSelectNum.ToString() + "/" + nSelectSubNum.ToString();
            SelectLossButton(nSelectNum);
            if (!READ_SUB_LABEL(nSelectNum)) {
                MessageBox.Show("Detil to endter list");
                return;
            }
            lblSubLoss.Text = LossInputLabel[nSelectNum - 1];
            tclLOSS.SelectedIndex = 1;
            lblLoss.Text = "No Detail to endter list";
        }
        private void btnSubInput_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Name == "btnLossSubInput1") nSelectSubNum = 0;
            else if (btn.Name == "btnLossSubInput2") nSelectSubNum = 1;
            else if (btn.Name == "btnLossSubInput3") nSelectSubNum = 2;
            else if (btn.Name == "btnLossSubInput4") nSelectSubNum = 3;
            else if (btn.Name == "btnLossSubInput5") nSelectSubNum = 4;
            else if (btn.Name == "btnLossSubInput6") nSelectSubNum = 5;
            else if (btn.Name == "btnLossSubInput7") nSelectSubNum = 6;
            else if (btn.Name == "btnLossSubInput8") nSelectSubNum = 7;
            else if (btn.Name == "btnLossSubInput9") nSelectSubNum = 8;
            else if (btn.Name == "btnLossSubInput10") nSelectSubNum = 9;
            else if (btn.Name == "btnLossSubInput11") nSelectSubNum = 10;
            else if (btn.Name == "btnLossSubInput12") nSelectSubNum = 11;
            else if (btn.Name == "btnLossSubInput13") nSelectSubNum = 12;
            else if (btn.Name == "btnLossSubInput14") nSelectSubNum = 13;
            else if (btn.Name == "btnLossSubInput15") nSelectSubNum = 14;
            else return;
            nSelectSubNum += 1;
            lbSELECT.Text = nSelectNum.ToString() + "/" + nSelectSubNum.ToString();
            SelectLossInputMessage = btn.Text;
            lblLoss.Text = "Loss Of Input";
            tclLOSS.SelectedIndex = 0;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (nSelectNum < 0 || nSelectSubNum < 0)
            {
                MessageBox.Show("Not select !");
                return;
            }
            TackEnd = Environment.TickCount;
            Tack = (TackEnd - TackStart) / 1000;
            Hide();
            F.SecsGem.SenEvent_ReportLossState(nSelectNum.ToString(), nSelectSubNum.ToString());
            string sTACK = DATA_.cMATH.IntToTime((long)Tack);
            string sTime = string.Format("{0:00}", DateTime.Now.Hour) + ":" + string.Format("{0:00}", DateTime.Now.Minute) + ":" + string.Format("{0:00}", DateTime.Now.Second);
            string sFileName = LossInputLabel[nSelectNum - 1] + ".txt";
            LogWR_.SaveLossDetailLog(sFileName, "[" + sTime + "] " + /*LossInputMessage[nSelectSubNum - 1]*/SelectLossInputMessage + ", " + sTACK);
            LogWR_.SaveLossReport(LossInputLabel[nSelectNum - 1] + "," + SelectLossInputMessage + "," + sTACK, "");

            CBit.Is[CBit.LossClick] = true;
            if (F.GEMStop.nSelectNum == 5 && F.GEMStop.nSelectSubNum == 2) {
                CInt.Is[CInt.ChipSizeInspectionDelayTime] = 0;
                CBit.Is[CBit.ChipSizeInspectionStop] = true;
            }
            if (F.GEMStop.nSelectNum == 7 && F.GEMStop.nSelectSubNum == 1 || F.GEMStop.nSelectNum == 7 && F.GEMStop.nSelectSubNum == 3) {
                CBit.Is[CBit.LossReportCleaning] = true;
            }
            TOWER.Send_MESSTOP(LossInputLabel[nSelectNum - 1]);
        }
    }
}