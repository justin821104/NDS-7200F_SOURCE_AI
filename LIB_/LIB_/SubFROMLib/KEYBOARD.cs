using Microsoft.VisualBasic.FileIO;
using Object;
using System;
using System.IO;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public delegate void EventHandler_LOG_OPEN();

    public partial class KEYBOARD : Form
    {
        public event EventHandler_LOG_OPEN EVENT_OPEN;
        Control ctlSender;

        public int iSelectNum = 0;
        public int iSearchIndex = 0;

        public string FindPassword = "";
        public string FindLevel = "";

        bool bTopText = true; //ID/RECIPE TEXT
        bool bBtmText = false; //PASSWORD TEXT
        public bool bFIRST = false;
        public KEYBOARD()
        {
            InitializeComponent();

            #region >> KEY PUSH
            txtID.Click += (sender, e) => ClickLabel(txtID);
            txtPASSWORD.Click += (sender, e) => ClickLabel(txtPASSWORD);

            PB0.Click += (sender, e) => EventKey((byte)Keys.D0);
            PB1.Click += (sender, e) => EventKey((byte)Keys.D1);
            PB2.Click += (sender, e) => EventKey((byte)Keys.D2);
            PB3.Click += (sender, e) => EventKey((byte)Keys.D3);
            PB4.Click += (sender, e) => EventKey((byte)Keys.D4);
            PB5.Click += (sender, e) => EventKey((byte)Keys.D5);
            PB6.Click += (sender, e) => EventKey((byte)Keys.D6);
            PB7.Click += (sender, e) => EventKey((byte)Keys.D7);
            PB8.Click += (sender, e) => EventKey((byte)Keys.D8);
            PB9.Click += (sender, e) => EventKey((byte)Keys.D9);

            PBQ.Click += (sender, e) => EventKey((byte)Keys.Q);
            PBW.Click += (sender, e) => EventKey((byte)Keys.W);
            PBE.Click += (sender, e) => EventKey((byte)Keys.E);
            PBR.Click += (sender, e) => EventKey((byte)Keys.R);
            PBT.Click += (sender, e) => EventKey((byte)Keys.T);
            PBY.Click += (sender, e) => EventKey((byte)Keys.Y);
            PBU.Click += (sender, e) => EventKey((byte)Keys.U);
            PBI.Click += (sender, e) => EventKey((byte)Keys.I);
            PBO.Click += (sender, e) => EventKey((byte)Keys.O);
            PBP.Click += (sender, e) => EventKey((byte)Keys.P);

            PBOem2.Click += (sender, e) => EventKey((byte)Keys.OemMinus);
            PBBackSpace.Click += (sender, e) => EventKey((byte)Keys.Back);
            PBCapsLook.Click += (sender, e) => EventKey((byte)Keys.CapsLock);
            PBOem10.Click += (sender, e) => EventKey((byte)Keys.OemPeriod);
            PBSpace.Click += (sender, e) => EventKey((byte)Keys.Space);

            btnRETURN.Click += (sender, e) => KeyboardEvent(btnRETURN);
            PBEnter.Click += (sender, e) => KeyboardEvent(PBEnter);
            #endregion
        }

        public void Ini()
        {
            this.Top = 0;
            this.Left = 1270 - this.Width;
            txtID.Text = "";
            txtPASSWORD.Text = "";
            if (DATA_.LevelKeyboard == eKeyboardLevel.LogIn || DATA_.LevelKeyboard == eKeyboardLevel.Manager)
            {
                if (DATA_.LevelKeyboard == eKeyboardLevel.LogIn) this.Text = "LOGIN";
                else if (DATA_.LevelKeyboard == eKeyboardLevel.Manager) this.Text = "USER MANAGER";
                lblID.Text = "USER ID";
                lblPassWord.Visible = true;
                txtPASSWORD.Visible = true;
            }
            else if (DATA_.LevelKeyboard == eKeyboardLevel.DeviceName || DATA_.LevelKeyboard == eKeyboardLevel.GroupName)
            {
                if (DATA_.LevelKeyboard == eKeyboardLevel.DeviceName) this.Text = "RECIPE NAME";
                else if (DATA_.LevelKeyboard == eKeyboardLevel.GroupName) this.Text = "GROUP NAME";
                lblID.Text = "RECIPE";
                lblPassWord.Visible = false;
                txtPASSWORD.Visible = false;
            }
            else if (DATA_.LevelKeyboard == eKeyboardLevel.Loginregister)
            {
                lblID.Text = "REGISTER";
                lblPassWord.Visible = false;
                txtPASSWORD.Visible = false;
            }
            bFIRST = true;
            ShowDialog();
        }

        public void ClickLabel(object sender)
        {
            ctlSender = (TextBox)sender;

            if (ctlSender.Name == "txtID")
            {
                bTopText = true;
                bBtmText = false;
            }
            else
            {
                bTopText = false;
                bBtmText = true;
            }
        }


        void ViewText()
        {
            if (bTopText) txtID.Focus();
            if (bBtmText) txtPASSWORD.Focus();
        }
        public void EventKey(byte mkey)
        {
            ViewText();
            Win32API_.keybd_event((byte)mkey, 0, 0, 0);
            Win32API_.keybd_event((byte)mkey, 0, 0x02, 0);
        }

        public int SearchINDEX(ref int findindex, string strPath, string FindID)
        {
            int iSelIndx = 0;
            findindex = 0;
            try
            {
                if (!(File.Exists(strPath))) return -9; //경로 없음.
                TextFieldParser ps = new TextFieldParser(strPath);
                ps.Delimiters = new string[] { "," };
                while (!ps.EndOfData)
                {
                    string[] Row1 = ps.ReadFields();
                    for (int i = 0; i < Row1.Length; i++)
                    {
                        if (Row1[0] == FindID)
                        {
                            findindex = iSelIndx;
                            FindPassword = Row1[1];
                            FindLevel = Row1[2];
                            return 0; //ID 찾음.
                        }
                    }
                    iSelIndx++;
                }
                return 99; //ID 없음.
            }
            catch (Exception ex)
            {
                LogWR_.DebugPrint("FRMKeyboard->SearchINDEX " + ex.Message);
                return -99; //에외처리.
            }
        } //Login ID 찾기. (99 = 동일 ID 없음, 0 = 동일한 ID 있음(정상), -9 = 파일없음 , -99 = 예외처리 에러 발생)

        public void CloseView()
        {
            txtID.Text = "";
            txtPASSWORD.Text = "";
            this.Hide();
        }
        public void Login()
        {
            DATA_.eLoginLevel = DATA_.eLoginLevelBuffer;
            DATA_.eLevelMainSw = eMainLevel.AUTO;
            LogWR_.SaveLogOperate("[LOG-IN] " + DATA_.eLoginLevel.ToString(), "SET", LogWR_.eEventLog.USER_LOGIN, true);
            EVENT_OPEN();

            //mVar.fmAuto.VisionWindows();
            //mVar.fmAuto.ADD_TRACE("LOGIN !");
            //mVar.fmSecsGem.UserID_Change(txtID.Text);
        }
        public void KeyboardEvent(object sender)
        {
            ctlSender = (Button)sender;

            if (ctlSender.Name == "btnRETURN")
            {
                CloseView();
            }
            if (ctlSender.Name == "PBEnter")
            {
                if (DATA_.LevelKeyboard == eKeyboardLevel.DeviceName || DATA_.LevelKeyboard == eKeyboardLevel.GroupName)
                {
                    if (txtID.Text == null || txtID.Text == "")
                    {
                        UTIL_.PrintMassage("TEXT를 입력하세요." + ETC.CrLf + "Please enter your ID", false, false);
                        return;
                    }
                }
                else if (DATA_.LevelKeyboard == eKeyboardLevel.Loginregister)
                {
                    string strVal;
                    try
                    {
                        strVal = Convert.ToString(txtID.Text);
                        DATA_.mKeyBoardResult = strVal;
                    }
                    catch (Exception ex)
                    {
                        LogWR_.DebugPrint("FRMKeyboard->PBEnter_Click " + ex.Message);
                        return;
                    }
                    txtID.Text = "";
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    if (txtID.Text == null || txtID.Text == "")
                    {
                        UTIL_.PrintMassage("ID를 입력하세요." + ETC.CrLf + "Please enter your ID", false, false);
                        return;
                    }
                    if (DATA_.strMasterID == (string)txtID.Text)
                    { //마스터 ID
                        if (DATA_.strMasterPassWord != (string)txtPASSWORD.Text)
                        {
                            UTIL_.PrintMassage("비밀번호가 동일하지 않습니다." + ETC.CrLf + "The password is not the same.", false, true);
                            return;
                        }
                        DATA_.eLoginLevel = eLogLevel.SOFT;
                    }
                    else
                    { //
                        iSearchIndex = SearchINDEX(ref iSelectNum, PATH_.PASSWORD, (string)txtID.Text);
                        if (iSearchIndex == -9)
                        {
                            UTIL_.PrintMassage("The file doens not exist." + ETC.CrLf + "파일이 존재하지 않습니다 !", false, true);
                            return;
                        }
                        else if (iSearchIndex == -99)
                        {
                            UTIL_.PrintMassage("Faile to read file." + ETC.CrLf + "파일을 읽지 못했습니다 !", false, true);
                            return;
                        }
                        else if (iSearchIndex == 99)
                        {
                            UTIL_.PrintMassage("No ID." + ETC.CrLf + "ID가 존재 하지 않습니다 !", false, true);
                            return;
                        }
                        if (FindPassword != (string)txtPASSWORD.Text)
                        {
                            UTIL_.PrintMassage("The password is not the same." + ETC.CrLf + "비밀번호가 동일하지 않습니다 !", false, true);
                            return;
                        }

                        if (FindLevel == "OPERATOR") { DATA_.eLoginLevel = eLogLevel.OP; }
                        else if (FindLevel == "ENGINEER") { DATA_.eLoginLevel = eLogLevel.ENG; }
                        else if (FindLevel == "MASTER") { DATA_.eLoginLevel = eLogLevel.ADMIN; ; }
                    }

                    if (DATA_.LevelKeyboard == (int)eKeyboardLevel.LogIn) Login(); // AUTO 화면으로...
                    else if (DATA_.LevelKeyboard == eKeyboardLevel.Manager)
                    { // LOGIN REGISTER로...
                        if (!((int)DATA_.eLoginLevel >= (int)eLogLevel.ENG))
                        {
                            UTIL_.PrintMassage("권한이 없습니다." + ETC.CrLf + "You do not have permission.", false, true);
                            return;
                        }
                        SUBFRM_.gLogInRegister.IniForm();
                        SUBFRM_.gLogInRegister.Show();
                        LogWR_.AddMessage(3, "LOGIN REGISTER VIEW !");
                    }
                }
                CloseView();
            }
        }
    }
}