using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace NDS_7200E.FORMS.COMMON
{
    public partial class ACSRecipeChange : Form
    {
        public Stopwatch tSTAMP = Stopwatch.StartNew();
        string strElapsedTime = string.Empty;
        public bool bViewer = false;
        public ACSRecipeChange()
        {
            InitializeComponent();
        }

        public void ViewrChnage()
        {
            //bViewer = true;
            //TACS.Enabled = true;
            //this.ShowDialog();

            //LogWR_.READ_EES_ACS_LOT_VALIDATION();
            //LogWR_.ACS_RECIPE_CHANGE();
            //DoClose();
        }
        public void DoClose()
        {
            tSTAMP.Stop();
            bViewer = false;
            TACS.Enabled = false;
            Hide();
        }

        private void TACS_Tick(object sender, EventArgs e)
        {
            strElapsedTime = String.Format("{0:00}", tSTAMP.Elapsed.Hours) + ":";
            strElapsedTime += (String.Format("{0:00}", tSTAMP.Elapsed.Minutes) + ":");
            strElapsedTime += (String.Format("{0:00}", tSTAMP.Elapsed.Seconds));
            dTxtElap.DigitText = strElapsedTime;
        }
    }
    public class ACSRecipe
    {
        public static ACSRecipeChange UI = new ACSRecipeChange();
    }
}
