using Object;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class PM : Form
    {
        public Stopwatch tSTAMP = Stopwatch.StartNew();
        string strElapsedTime = string.Empty;
        public bool bView = false;

        Control ctl;
        private bool bLOCK = false;
        private bool IsFIRST = false;
        double dVAL = 0;
        private string OldVal = string.Empty;
        public bool bCANCLE = false;

        public PM()
        {
            InitializeComponent();
        }

        public void RD_PM()
        {
            txtSAFETY_PASSWORK.Text = "";
            tmrPM.Enabled = true;
            pnlLockState.BackColor = Color.FromArgb(64, 64, 64);
            txtSAFETY_PASSWORK.PasswordChar = default;
            this.ShowDialog();
        }
        private void TimerPM_Tick(object sender, EventArgs e)
        {
            if (bLOCK)
            {
                dTxtElap.Visible = true;
                strElapsedTime = String.Format("{0:00}", tSTAMP.Elapsed.Hours) + ":";
                strElapsedTime += (String.Format("{0:00}", tSTAMP.Elapsed.Minutes) + ":");
                strElapsedTime += (String.Format("{0:00}", tSTAMP.Elapsed.Seconds));
                dTxtElap.DigitText = strElapsedTime;
                pnlLockState.BackColor = Color.FromArgb(255, 10, 10);
                txtSAFETY_PASSWORK.PasswordChar = '*';
            }
            else
            {
                dTxtElap.Visible = false;
                pnlLockState.BackColor = Color.FromArgb(64, 64, 64);
            }
        }
        private void Close_Click(object sender, EventArgs e)
        {
            string msg;
            if (!bLOCK)
            {
                msg = DATA_.MCLanguage == (int)eLanguage.Korea ? "안전모드 패스워드 먼저 설정 하셔야 합니다.!" : "Loto mode password setting.";
                MessageBox.Show(msg);
                return;
            }
            if (txtSAFETY_PASSWORK.Text != DATA_.safetymodepassword)
            {
                msg = DATA_.MCLanguage == (int)eLanguage.Korea ? "안전모드 설정 패스워드가 틀립니다!" : "The password is Not correct.";
                MessageBox.Show(msg);
                return;
            } //22. 1006 HK.PARK 추가
            bLOCK = false;
            tmrPM.Enabled = false;
            dTxtElap.Visible = false;
            Visible = false;
        }

        private void TENKEY_NUMBER_CLICK(object sender, EventArgs e)
        {
            ctl = (Button)sender;
            if (bLOCK) txtSAFETY_PASSWORK.PasswordChar = '*';
            else txtSAFETY_PASSWORK.PasswordChar = default;

            if (!IsFIRST)
            {
                txtSAFETY_PASSWORK.Text = ctl.Text;
                IsFIRST = true;
                DATA_.mKeyBoardResult = txtSAFETY_PASSWORK.Text;
                return;
            }
            if (ctl.Text == ".")
            {
                if (txtSAFETY_PASSWORK.Text.IndexOf(".") >= 0) return;
            }
            if (txtSAFETY_PASSWORK.Text == "0" && ctl.Text == "0") return;
            txtSAFETY_PASSWORK.Text += ctl.Text;
            //DATA_.safetymodepassword = txtSAFETY_PASSWORK.Text;
        }

        private void Value_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != ETC.cspCr) return;
            KEYPAD_CLICK(swEnter, EventArgs.Empty);
        }

        private void KEYPAD_CLICK(object sender, EventArgs e)
        {
            ctl = (Button)sender;
            dVAL = 0;

            if (ctl.Name == "swSign")
            {
                try
                {
                    dVAL = double.Parse(txtSAFETY_PASSWORK.Text);
                    dVAL = -dVAL;
                    txtSAFETY_PASSWORK.Text = dVAL.ToString();
                    DATA_.safetymodepassword = txtSAFETY_PASSWORK.Text;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("fTENKEY -> swSign_Click Fail !" + ETC.NewLine + ex.ToString());
                    return;
                }
            }
            else if (ctl.Name == "swBack")
            {
                if (txtSAFETY_PASSWORK.Text == "") return;
                txtSAFETY_PASSWORK.Text = Microsoft.VisualBasic.Strings.Left(txtSAFETY_PASSWORK.Text, txtSAFETY_PASSWORK.Text.Length - 1);
                DATA_.safetymodepassword = txtSAFETY_PASSWORK.Text;
            }
            else if (ctl.Name == "swClear")
            {
                txtSAFETY_PASSWORK.Text = "";
                txtSAFETY_PASSWORK.Focus();
            }
            else if (ctl.Name == "swCancel")
            {
                txtSAFETY_PASSWORK.Text = "";
            }
            else if (ctl.Name == "swEnter")
            {
                try
                {
                    if (txtSAFETY_PASSWORK.Text == "")
                    {
                        MessageBox.Show("You need to enter your password.");
                        return;
                    }
                    dVAL = double.Parse(txtSAFETY_PASSWORK.Text);
                    if (!bLOCK)
                    {
                        bLOCK = true;
                        DATA_.safetymodepassword = txtSAFETY_PASSWORK.Text;
                        tSTAMP.Restart();
                        txtSAFETY_PASSWORK.Text = "";
                    }
                    else
                    {

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("fTENKEY -> swEnter_Click Fail !" + ETC.NewLine + ex.ToString());
                    return;
                }
            }
        }
    }
}