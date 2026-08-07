using LIB_.DEFINE;
using Object;
using System;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class ErrorPopUp : Form
    {
        public long sTime = 0, eTime = 0;
        int iERR = 0;

        public ErrorPopUp()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            tmrError.Enabled = false;
            CDO.BZOff();
            Hide();
        }

        private void ErrorPopUp_FormClosing(object sender, FormClosingEventArgs e) => tmrError.Enabled = false;

        private void TimerError_Tick(object sender, EventArgs e)
        {
            if (!DATA_.bOnERROR)
            {
                tmrError.Enabled = false;
                Hide();
            }
        }

        public void VIEW_ERROR_POPUP()
        {
            //745, 240
            Width = 745;
            Height = 240;

            tmrError.Enabled = true;
            Show();
            iERR = CE.Check();
            lTitle.Text         = "E." + iERR.ToString("000");
            lErrorCause.Text    = CE.GetName(iERR);
            lErrorAction.Text   = CE.GetTitle1(iERR);

            lbSubError.Text = DATA_.MCLanguage == (int)eLanguage.Korea ? CE.NameEn[iERR] : CE.NameKr[iERR];
        }
    }
}