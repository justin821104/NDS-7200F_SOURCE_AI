//[참조]C:\Program Files\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.0\Microsoft.VisualBasic.dll
using Microsoft.VisualBasic.FileIO;
using Object;
using System;
using System.IO;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class LoginRegister : Form
    {
        public string sRegister = string.Empty;
        public string sADD = string.Empty;
        public string sDELL = string.Empty;
        public string sCHANGE = string.Empty;
        public string sPASS = string.Empty;
        public string sNewPASS = string.Empty;
        public int iIndex = 0;

        Control ctlSender;

        public LoginRegister()
        {
            InitializeComponent();
        }

        public void IniForm()
        {
            timer.Enabled = true;

            //1077, 413
            this.Width = 1077;
            this.Height = 413;

            lblNEW_ID.Text = "";
            lblNEW_NAME.Text = "";
            lblNEW_PASSWORD.Text = "";

            lblCHANGE_ID.Text = "";
            lblCHANGE_NEW_PASSWORD.Text = "";
            lblCHANGE_PASSWORD.Text = "";

            lblDELL_ID.Text = "";
            cbxNEW_LAVEL.SelectedIndex = 0;

            Refresh_GRID();
        }
        public void Refresh_GRID()
        {
            try
            {
                Grid_LogRegister.Rows.Clear();
                if (!File.Exists(PATH_.PASSWORD))
                {
                    UTIL_.PrintMassage("The file does not exist." + ETC.CrLf + "파일이 존재하지 않습니다 !", false, true);
                    return;
                }
                TextFieldParser ps = new TextFieldParser(PATH_.PASSWORD);
                ps.Delimiters = new string[] { "," };
                sRegister = "";
                while (!ps.EndOfData)
                {
                    string[] Row1 = ps.ReadFields();
                    Grid_LogRegister.Rows.Add(Row1);
                    for (int i = 0; i < Row1.Length; i++)
                    {
                        sRegister += (Row1[i] + ",");
                    }
                    sRegister += ETC.NewLine;
                }
                ps.Close();
            }
            catch (Exception ex)
            {
                LogWR_.DebugPrint("FRMLoginRegister->IniForm " + ex.Message);
            }
        }

        private void swCLOSE_Click(object sender, EventArgs e)
        {
            timer.Enabled = false;
            SUBFRM_.gKeyboard.Hide();
            this.Hide();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;

            timer.Enabled = true;
        }

        private void LOGIN_REGISTER_LAVEL_CLICK(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string Title = "";
            if (lbl.Name == "lblNEW_ID") { DATA_.LoginRegister_Label = (int)eLoginRegisterLevel.NewID; Title = "NEW ID"; }
            else if (lbl.Name == "lblNEW_PASSWORD") { DATA_.LoginRegister_Label = (int)eLoginRegisterLevel.NewPassword; Title = "NEW PASSWORD"; }
            else if (lbl.Name == "lblNEW_NAME") { DATA_.LoginRegister_Label = (int)eLoginRegisterLevel.NewName; Title = "NEW NAME"; }

            else if (lbl.Name == "lblCHANGE_ID") { DATA_.LoginRegister_Label = (int)eLoginRegisterLevel.ChangeID; Title = "CHANGE ID"; }
            else if (lbl.Name == "lblCHANGE_PASSWORD") { DATA_.LoginRegister_Label = (int)eLoginRegisterLevel.ChangePassword; Title = "CHANGE PASSWORD"; }
            else if (lbl.Name == "lblCHANGE_NEW_PASSWORD") { DATA_.LoginRegister_Label = (int)eLoginRegisterLevel.ChangeNewPassward; Title = "CHANGE NEW PASSWORD"; }

            else if (lbl.Name == "lblDELL_ID") { DATA_.LoginRegister_Label = (int)eLoginRegisterLevel.Dell_ID; Title = "DELL ID"; }

            DATA_.LevelKeyboard = eKeyboardLevel.Loginregister;
            UTIL_.OpenKeyBoard(ref lbl, "LOGIN REGISTER = " + Title);
        }

        bool CHK_ID(string sID, ref int INDEX)
        {
            string[] TEMP = sRegister.Split('\n');
            string[] LIST;
            for (int i = 0; i < TEMP.Length; i++)
            {
                LIST = TEMP[i].Split(',');
                if (sID == LIST[0])
                {
                    INDEX = i;
                    return true;
                }
            }
            return false;
        }
        private void swLOGIN_REGISTER_CLICK(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;

            if (ctlSender.Name == "swADD")
            {
                sADD = lblNEW_ID.Text + ",";
                sADD = (sADD + lblNEW_PASSWORD.Text + ",");
                sADD = (sADD + cbxNEW_LAVEL.Text + ",");
                sADD = (sADD + lblNEW_NAME.Text + "," + ETC.NewLine);
                FILE_.WR_File(PATH_.PASSWORD, sRegister + sADD, false);

                lblNEW_ID.Text = "";
                lblNEW_PASSWORD.Text = "";
                lblNEW_NAME.Text = "";
                sADD = "";
                Refresh_GRID();
            }
            else if (ctlSender.Name == "swDELL")
            {
                sDELL = lblDELL_ID.Text;
                if (!CHK_ID(sDELL, ref iIndex))
                {
                    MessageBox.Show("No same ID found !");
                    return;
                }
                string[] TEMP = sRegister.Split('\n');
                sADD = "";
                for (int i = 0; i < TEMP.Length; i++)
                {
                    if (i == iIndex) continue;
                    sADD = sADD + TEMP[i] + "\n";
                }
                FILE_.WR_File(PATH_.PASSWORD, sADD, false);
                lblDELL_ID.Text = "";
                sADD = "";
                Refresh_GRID();
            }
            else if (ctlSender.Name == "swCHANGE")
            {
                if (!CHK_ID(lblCHANGE_ID.Text, ref iIndex))
                {
                    MessageBox.Show("No same ID found !");
                    return;
                }
                sADD = "";
                string sChangePass = "";
                string[] TEMP = sRegister.Split('\n');
                for (int i = 0; i < TEMP.Length; i++)
                {
                    if (i == iIndex)
                    {
                        string[] sPassChange = TEMP[i].Split(',');
                        if (lblCHANGE_PASSWORD.Text != sPassChange[1])
                        {
                            MessageBox.Show("No same Password !");
                            return;
                        }
                        else if (lblCHANGE_NEW_PASSWORD.Text == sPassChange[1])
                        {
                            MessageBox.Show("The password is the same!");
                            return;
                        }
                        for (int j = 0; j < sPassChange.Length; j++)
                        {
                            if (j == 1)
                            {
                                sChangePass = sChangePass + lblCHANGE_NEW_PASSWORD.Text + ",";
                            }
                            else
                            {
                                if (j == sPassChange.Length - 1)
                                    sChangePass = sChangePass + sPassChange[j];
                                else
                                    sChangePass = sChangePass + sPassChange[j] + ",";
                            }
                        }
                        sADD = sADD + sChangePass + "\n";
                    }
                    else
                    {
                        sADD = sADD + TEMP[i] + "\n";
                    }
                }
                FILE_.WR_File(PATH_.PASSWORD, sADD, false);
                Refresh_GRID();
                lblCHANGE_ID.Text = "";
                lblCHANGE_PASSWORD.Text = "";
                lblCHANGE_NEW_PASSWORD.Text = "";
                sADD = "";
            }
        }
    }
}