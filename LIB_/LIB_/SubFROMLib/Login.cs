using LIB_.RESOURCE;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public delegate void EventHandler_OPEN();

    public partial class Login : Form
    {
        public event EventHandler_OPEN EVENT_OPEN;

        Control ctl = null;
        string sPassWord = string.Empty;
        string sVersionInfo = string.Empty;

        public Login()
        {
            InitializeComponent();
        }

        public void SetTextLanguage()
        {
            btn_Opp.Text = Str.OPERATOR;
            btn_Maint.Text = Str.ENGINEER;
            btn_Master.Text = Str.MASTER;
            BTN_LOGIN.Text = Str.LOG_IN;
            BTN_PasswordChenge.Text = Str.ChangePassword;
        }

        public void INI()
        {
            DATA_.eLoginLevelBuffer     = eLogLevel.Null;
            txtPassWord.Text            = string.Empty;
            sPassWord                   = string.Empty;
            lbVer.Text                  = DATA_.MCVer;
            LBL_HALCON.Text             = "HALCON. " + DATA_.MCHalconVer;
            LBL_MC.Text                 = "MACHINE " + DATA_.MCNum;
            LBL_IO_MODULE.Text          = "IO MODULE. " + DATA_.MCIOVer;
            sVersionInfo                = DATA_.InfoMappingLens == (int)eSelectLens.HighScale ? "USE LOW LENZ" : "USE LOW AND HIGH  LENZ";
            LBL_INFO_MAPPING_CAM.Text   = "MAPPING CAM INFO. " + sVersionInfo;
            sVersionInfo                = "NON-CONTACT = DIGITER SIGNAL";
            LBL_INFO_CONTACT.Text       = "CONTACT INFO. " + sVersionInfo;
            /// 0:다솔 조명 콘트롤러
            /// 1:테크닉스 조명 콘트롤러
            sVersionInfo                = DATA_.InfoMappingCamLight == 0 ? "D사 / " : "TEKNIS / ";
            sVersionInfo                += DATA_.InfoSpindleCamCenterLight == 0 ? "NOT USE SPINDLE CENTER LED." : "USE SPINDLE CENTER LED."; /// 스핀들 카메라 동축 센터 조명 확인
            LBL_INFO_LED_CONTROLOR.Text = sVersionInfo;
            /// 테이블 TH축 확인
            /// 0:요코가와 DD 엔코더 피드팩 안됨
            /// 1:야스카와 DD 엔코더 피드랙 사용
            sVersionInfo = DATA_.InfoStageThEncoder == 0 ? "YOKOGAWA DD" : "YASKAWA DD";
            LBL_INFO_TABLE_TH.Text      = "TABLE DD MOTOR INFO. " + sVersionInfo;

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            tmrLogin.Enabled = true;
            Show();
            BringToFront();
        }

        private void LogInLevel_CLICK(object sender, EventArgs e)
        {
            ctl = (Button)sender;
            try
            {
                if (ctl.Name == "btn_Opp") DATA_.eLoginLevelBuffer = eLogLevel.OP;
                else if (ctl.Name == "btn_Maint") DATA_.eLoginLevelBuffer = eLogLevel.ENG;
                else if (ctl.Name == "btn_Master") DATA_.eLoginLevelBuffer = eLogLevel.ADMIN;
                else DATA_.eLoginLevelBuffer = eLogLevel.Null;
            }
            catch (Exception ex) { MessageBox.Show("SELECT LOGIN LEVEL CLICK FAIL ! (LoginLevel_Click)" + ETC.NewLine + ex.ToString()); }
        }

        void LoginClick()
        {
            DATA_.eLoginLevel = DATA_.eLoginLevelBuffer;
            DATA_.eLevelMainSw = eMainLevel.AUTO;
            LogWR_.SaveLogOperate("[LOG-IN] " + DATA_.eLoginLevel.ToString(), "SET", LogWR_.eEventLog.USER_LOGIN, true);
            EVENT_OPEN();
        }

        private void LOGIN_CLICK(object sender, EventArgs e)
        {
            ctl = (Button)sender;
            try
            {
                if (ctl.Name == "BTN_LOGIN")
                {
                    sPassWord = txtPassWord.Text;
                    if (DATA_.eLoginLevelBuffer == eLogLevel.OP) LoginClick();
                    else if (DATA_.eLoginLevelBuffer == eLogLevel.ENG)
                    {
                        if (DATA_.stPassWord.ENG == sPassWord) LoginClick();
                        else if (DATA_.stPassWord.ENG == null)
                        {
                            if ("" == sPassWord) LoginClick();
                        }
                        else MessageBox.Show("Enter enginner mode password again !" + ETC.CrLf + "PASSWORD FAIL !");
                    }
                    else if (DATA_.eLoginLevelBuffer == eLogLevel.ADMIN)
                    {
                        if (DATA_.stPassWord.SUP == sPassWord) LoginClick();
                        else if (DATA_.stPassWord.SUP == null)
                        {
                            if ("" == sPassWord) LoginClick();
                        }
                        else MessageBox.Show("Enter Master mode password aggin !" + ETC.CrLf + "PASSWORD FAIL !");
                    }
                }
                else if (ctl.Name == "BTN_PasswordChenge")
                {
                    if (DATA_.eLoginLevelBuffer == eLogLevel.OP || DATA_.eLoginLevelBuffer == eLogLevel.ENG || DATA_.eLoginLevelBuffer == eLogLevel.ADMIN) SUBFRM_.gLogChangePwd.INI(PATH_.PASSWORD);
                    else MessageBox.Show("Select login !");
                }
            }
            catch (Exception ex) { MessageBox.Show("LOGIN CLICK FAIL ! (LOGIN_CLICK)" + ETC.NewLine + ex.ToString()); }
        }

        private void PassWord_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != ETC.cspCr) return;
            LOGIN_CLICK(this.BTN_LOGIN, System.EventArgs.Empty);
        }

        private void TimerLogin_Tick(object sender, EventArgs e)
        {
            btn_Opp.BackColor = DATA_.eLoginLevelBuffer == eLogLevel.OP ? Color.LightGoldenrodYellow : Color.White;
            btn_Maint.BackColor = DATA_.eLoginLevelBuffer == eLogLevel.ENG ? Color.LightGoldenrodYellow : Color.White;
            btn_Master.BackColor = DATA_.eLoginLevelBuffer == eLogLevel.ADMIN ? Color.LightGoldenrodYellow : Color.White;

            if (DATA_.eLoginLevelBuffer == eLogLevel.OP || DATA_.eLoginLevelBuffer == eLogLevel.ENG || DATA_.eLoginLevelBuffer == eLogLevel.ADMIN) BTN_PasswordChenge.Enabled = true;
            else BTN_PasswordChenge.Enabled = false;

            if (DATA_.eLoginLevelBuffer == eLogLevel.ENG || DATA_.eLoginLevelBuffer == eLogLevel.ADMIN) BTN_PasswordChenge.Enabled = true;
            else BTN_PasswordChenge.Enabled = false;
        }
    }
}