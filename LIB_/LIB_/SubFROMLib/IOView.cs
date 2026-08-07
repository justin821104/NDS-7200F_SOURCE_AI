using LIB_.DEFINE;
using LIB_.RESOURCE;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class IOView : Form
    {
        Label mIn_Label, mOut_Label;
        Control ctlsender;
        short mCH_IN, mCH_OUT = 0;
        short nNUM = 0;

        //if (mDATA.eLoginLevel == eLogLevel.OP)    
        //if (mDATA.eLoginLevel == eLogLevel.ENG)   
        //if (mDATA.eLoginLevel == eLogLevel.ADMIN) 
        //if (mDATA.eLoginLevel == eLogLevel.SOFT)  


        public IOView()
        {
            InitializeComponent();
        }

        public void SetTextLanguage()
        {
            frm_IN.Text = Str.frm_IN;
            frm_OUT.Text = Str.frm_OUT;
            GBX_SELECT_IN.Text = Str.GBX_SELECT_IN;
            GBX_SELECT_OUT.Text = Str.GBX_SELECT_OUT;
        }

        public void INI()
        {
            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            tmrIO.Enabled = true;
            Show();
            BringToFront();
        }

        void DEFINE_LABEL(Label L, int i, string s)
        {
            L.BorderStyle = BorderStyle.FixedSingle;
            L.TextAlign = ContentAlignment.MiddleLeft;
            L.Font = new Font("Tahoma", 8, FontStyle.Regular); //Tahoma, 9pt, style=Bold
            L.Tag = i;
            L.Name = s;
            L.Size = new Size(455, 42);
        }

        void BTN_CLICK(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            ctlsender = (Label)sender;
            nNUM = (short)(Convert.ToInt16(ctlsender.Tag) + Convert.ToInt16(mCH_OUT * 16));
            if (CDO.SPINDLE_DOOR_CLOSE == nNUM)
            {
                if (!CDO.Is[nNUM] == false)
                {
                    //if (!Iverter.GetState((int)eINVERTER.SP1) && !Iverter.GetState((int)eINVERTER.SP2)) {}
                    if (BLADE_.Sts[(int)eSpindle.Sp1].bBusy || BLADE_.Sts[(int)eSpindle.Sp2].bBusy)
                    {
                        MessageBox.Show("Spindle door cannot be opened.");
                        return;
                    }
                }
            }
            if (CDO.SPINDLE1_LOCK_AIR == nNUM)
            {
                if (!CDO.Is[nNUM] == true)
                {
                    if (BLADE_.Sts[(int)eSpindle.Sp1].bBusy)
                    {
                        MessageBox.Show("Spindle1 rotation! Cannot on Spindle1 lock air!");
                        return;
                    }
                }
            }
            if (CDO.SPINDLE2_LOCK_AIR == nNUM)
            {
                if (!CDO.Is[nNUM] == true)
                {
                    if (BLADE_.Sts[(int)eSpindle.Sp2].bBusy)
                    {
                        MessageBox.Show("Spindle2 rotation! Cannot on Spindle2 lock air!");
                        return;
                    }
                }
            }
            SET_OUTPUT(nNUM, !CDO.Is[nNUM]);
        }
        void SET_OUTPUT(short n, bool b)
        {
            if (DATA_.eLoginLevel <= eLogLevel.OP || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            LAB_.BitOut(n, b);
        }

        private void IOView_Load(object sender, EventArgs e)
        {
            SET_LABEL();
            GET_LABEL(0, 0);
            GET_LABEL(0, 1);

            rbnIN_0.Checked = true;
            rbnOUT_0.Checked = true;
            tmrIO.Enabled = true;
            lblLABEL.Text = ProductVersion;
        }

        void SET_LABEL()
        {
            for (short i = 0; i < 16; i++)
            {
                mIn_Label = new Label()
                {
                    Location = new Point(8, 10 + (49 * i)),
                    ForeColor = Color.Black
                };
                DEFINE_LABEL(mIn_Label, i, "LABEL" + i);
                pnlIN.Controls.Add(mIn_Label);

                mOut_Label = new Label()
                {
                    Location = new Point(8, 10 + (49 * i)),
                    ForeColor = Color.Black
                };
                DEFINE_LABEL(mOut_Label, i, "LABEL" + i);
                pnlOUT.Controls.Add(mOut_Label);
                mOut_Label.Click += new EventHandler(BTN_CLICK);
            }
        }

        void GET_LABEL(short i, short j)
        {
            if (j == 0)
            {
                mCH_IN = i;
                foreach (Control mControl in pnlIN.Controls)
                {
                    //    if (mControl.GetType().Name == "Label") mControl.Text = mDATA.InputName[Convert.ToInt16(mControl.Tag) + (i * 16)] == null ? "NOTHING" : mDATA.InputName[Convert.ToInt16(mControl.Tag) + (i * 16)];
                    if (mControl.GetType().Name == "Label") mControl.Text = CDI.Name[Convert.ToInt16(mControl.Tag) + (i * 16)] ?? "NOTHING";
                }
            }
            else
            {
                mCH_OUT = i;
                foreach (Control mControl in pnlOUT.Controls)
                {
                    if (mControl.GetType().Name == "Label") mControl.Text = CDO.Name[Convert.ToInt16(mControl.Tag) + (i * 16)] ?? "NOTHING";
                }
            }
        }

        private void TimerIO_Tick(object sender, EventArgs e)
        {
            foreach (Control mControl in pnlIN.Controls)
            {
                if (mControl.GetType().Name == "Label") mControl.BackColor = (CDI.Is[Convert.ToInt16(mControl.Tag) + (mCH_IN * 16)] ? /*Color.Aquamarine*/Color.Lime : Color.White/*Color.FromArgb(0, 0, 60)*/);
            }

            foreach (Control mControl in pnlOUT.Controls)
            {
                if (mControl.GetType().Name == "Label") mControl.BackColor = (CDO.Is[Convert.ToInt16(mControl.Tag) + (mCH_OUT * 16)] ? /*Color.LightSalmon*/Color.Red : Color.White/*Color.FromArgb(0, 0, 60)*/);
            }
        }

        private void OUT_0_CheckedChanged(object sender, EventArgs e)
        {
            ctlsender = (RadioButton)sender;
            GET_LABEL(Convert.ToInt16(ctlsender.TabIndex), 1);
        }
        private void IN_0_CheckedChanged(object sender, EventArgs e)
        {
            ctlsender = (RadioButton)sender;
            GET_LABEL(Convert.ToInt16(ctlsender.TabIndex), 0);
        }
    }
}