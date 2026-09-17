using LIB_.RESOURCE;
using Object;
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class UserReqister : Form
    {
        int mCol, mRow = 0;
        int nSelectUserID = -1;
        DataGridView dgv = null;

        public UserReqister()
        {
            InitializeComponent();

            btnClose.Click += (sender, e) => FrmClose();
            ADD_INFO_CLEAR.Click += (sender, e) => AddClear();
            ADD_INFO_USER.Click += (sender, e) => Register();
            DEL_INFO_USER.Click += (sender, e) => DellInfoUser();
            MODIFY_INFO_USER.Click += (sender, e) => Correction();
        }
        void FrmClose()
        {
            Hide();
        }
        void SetTextLanguage()
        {
            lbNewUserID.Text = Str.USERID;
            lbCorrectUserID.Text = Str.USERID;
            lbNewUserName.Text = Str.USER_NAME;
            lbCorrectUserName.Text = Str.USER_NAME;
            ADD_INFO_CLEAR.Text = Str.CLEAR;
            ADD_INFO_USER.Text = Str.ADD;
            lbNewUserPassword.Text = Str.PASSWORD;
            lbNewUserPasswordConfirm.Text = Str.CONFIRM;
            GBX_USER_CORRECT.Text = Str.GBX_USER_CORRECT;
            DEL_INFO_USER.Text = Str.DEL;
            MODIFY_INFO_USER.Text = Str.MODIFY_INFO_USER;
            btnClose.Text = Str.CLOSE;
        }

        bool CheckUserID(string id)
        {
            for (int i = 0; i < DATA_.USER.Length; i++)
            {
                if (DATA_.USER[i].ID == null || DATA_.USER[i].ID == "") continue;
                if (DATA_.USER[i].ID == id) return false;
            }
            return true;
        }
        bool FullCheck()
        {
            for (int i = 0; i < DATA_.USER.Length; i++)
            {
                if (DATA_.USER[i].ID == null || DATA_.USER[i].ID == "")
                    return false;
            }
            return true;
        }
        bool AddUserID(string sID, string sName, string sPassword)
        {
            for (int i = 0; i < DATA_.USER.Length; i++)
            {
                if (DATA_.USER[i].ID == null || DATA_.USER[i].ID == "")
                {
                    DATA_.USER[i].ID = sID;
                    DATA_.USER[i].Name = sName;
                    DATA_.USER[i].Password = sPassword;
                    return false;
                }
            }
            return false;
        }
        void Register()
        {
            if (ADD_USER_ID.Text == "")
            {
                MessageBox.Show("WRITE USER ID !");
                return;
            }
            if (ADD_USER_NAME.Text == "")
            {
                MessageBox.Show("WRITE USER NAME !");
                return;
            }
            if (!CheckUserID(ADD_USER_ID.Text))
            {
                MessageBox.Show("동일한 USER ID가 존재 합니다!");
                return;
            }
            if (ADD_USER_PASSWORD.Text == "")
            {
                MessageBox.Show("WRITE PASSWORD !");
                return;
            }
            if (ADD_USER_COFIRM.Text == "")
            {
                MessageBox.Show("WRITE COFIRM !");
                return;
            }
            if (ADD_USER_PASSWORD.Text != ADD_USER_COFIRM.Text)
            {
                MessageBox.Show("PASSWORD REGISTRATION FAILED !" + ETC.CrLf + "PASSWORD DO NOT MATCH !");
                return;
            }
            if (FullCheck())
            {
                MessageBox.Show("USER ID를 100개 이상 등록 할 수 없습니다!" + ETC.CrLf + "기존에 있는 USER ID 삭제 후 신규 USER ID 등록 하셔야합니다.");
                return;
            }

            bool bRTN = AddUserID(ADD_USER_ID.Text, ADD_USER_NAME.Text, ADD_USER_PASSWORD.Text);
            FileWR_.WriteUser();
            FileWR_.ReadUser();
            ViewInfoUserList();
            AddClear();
            DATA_.IndexUserID++;
            MessageBox.Show("SECCUSS!");
        }

        void DellInfoUser()
        {
            bool bRTN = false;
            if (nSelectUserID < 0)
            {
                MessageBox.Show("삭제 할 유닛 정보를 클릭하셔야 합니다!");
                return;
            }
            if (UTIL_.InputMessage("USER 수정", "USER 정보 삭제 !", "", true, ref bRTN) != DATA_.USER[nSelectUserID].Password)
            {
                MessageBox.Show("패스워드가 틀립니다!");
                return;
            }
            if (DATA_.USER_ID == DATA_.USER[nSelectUserID].ID)
            {
                MessageBox.Show("현재 등록된 사용자 ID 입니다!" + ETC.NewLine + "USER ID 변경 후 삭제 하셔야 합니다.");
                return;
            }
            DATA_.USER[nSelectUserID].ID = "";
            DATA_.USER[nSelectUserID].Name = "";
            DATA_.USER[nSelectUserID].Password = "";

            FileWR_.WriteUser();
            FileWR_.ReadUser();
            ViewInfoUserList();
            ModifyClear();
            MessageBox.Show("삭제 되었습니다!");
        }
        void Correction()
        {
            bool bRTN = false;
            if (nSelectUserID < 0)
            {
                MessageBox.Show("수정 할 유닛 정보를 클릭하셔야 합니다!");
                return;
            }
            if (UTIL_.InputMessage("USER 수정", "USER 정보 변경 !", "", true, ref bRTN) != DATA_.USER[nSelectUserID].Password)
            {
                MessageBox.Show("패스워드가 틀립니다!");
                return;
            }
            if (DATA_.USER_ID == DATA_.USER[nSelectUserID].ID)
            {
                MessageBox.Show("현재 등록된 사용자 ID 입니다!" + ETC.NewLine + "USER ID 변경 후 수정 하셔야 합니다.");
                return;
            }

            string sOLD_ID = DATA_.USER[nSelectUserID].ID;
            DATA_.USER[nSelectUserID].ID = MODIFY_USER_ID.Text;
            DATA_.USER[nSelectUserID].Name = MODIFY_USER_NAME.Text;
            FileWR_.WriteUser();
            FileWR_.ReadUser();
            ViewInfoUserList();
            ModifyClear();
            MessageBox.Show("수정 되었습니다!");
        }

        void ModifyClear()
        {
            MODIFY_USER_ID.Text = "";
            MODIFY_USER_NAME.Text = "";
            UTIL_.ClearGridSelected(ref GRD_UESR_LIST);
            nSelectUserID = -1;
        }
        void AddClear()
        {
            ADD_USER_ID.Text = "";
            ADD_USER_NAME.Text = "";
            ADD_USER_PASSWORD.Text = "";
            ADD_USER_COFIRM.Text = "";
        }
        public void Initailize_View()
        {
            AddClear();
            ModifyClear();
            ViewInfoUserList();
            nSelectUserID = -1;

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            Left = 0;
            ShowDialog();
            BringToFront();
        }

        void ViewInfoUserList()
        {
            DataGridViewRow row;
            try
            {
                string[] sLine = File.ReadAllText(PATH_.UserID).Split(ETC.CrLf);
                if ((sLine.Length - 1) <= 0) return;

                GRD_UESR_LIST.RowCount = sLine.Length - 1;
                for (int i = 0; i < sLine.Length; i++)
                {
                    sLine[i] = sLine[i].Replace("\n", "");
                    sLine[i] = sLine[i].Replace("\r", "");
                    string[] sRslt = sLine[i].Split(',');
                    if (sRslt.Length > 2)
                    {
                        GRD_UESR_LIST.Rows[i].Cells[0].Value = (i + 1).ToString();
                        GRD_UESR_LIST.Rows[i].Cells[1].Value = DATA_.USER[i].ID;
                        GRD_UESR_LIST.Rows[i].Cells[2].Value = DATA_.USER[i].Name;
                        row = GRD_UESR_LIST.Rows[i];
                        row.Height = 40;
                    }
                }
                UTIL_.ClearGridSelected(ref GRD_UESR_LIST);
            }
            catch (Exception e)
            {
                LogWR_.SaveLogException("USER ID LIST VIEW FAIL", e);
                MessageBox.Show("NOT FILE USE ID LIST !");
            }
        }

        private void GRD_UESR_LIST_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgv = (DataGridView)sender;
            UTIL_.GetGridNumber(dgv, ref mCol, ref mRow);
            if (DATA_.eMCStatus == eMachineStatus.AUTO || mRow < 0 || mCol <= 0)
            {
                UTIL_.ClearGridSelected(ref dgv);
                return;
            }
            nSelectUserID = mRow;
            MODIFY_USER_ID.Text = DATA_.USER[nSelectUserID].ID;
            MODIFY_USER_NAME.Text = DATA_.USER[nSelectUserID].Name;
        }
    }
}