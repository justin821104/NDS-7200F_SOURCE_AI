using LIB_.RESOURCE;
using Object;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public delegate void EventUserIDHandler_();

    public partial class UserID : Form
    {
        public event EventUserIDHandler_ SEND_CHANGE_USER_ID;

        public UserID()
        {
            InitializeComponent();

            CLOSE.Click += (sender, e) => FormClose();
            OK.Click += (sender, e) => ChangeID();
        }
        void FormClose() { Hide(); }
        void ChangeID()
        {
            if (USER_ID.Text == "")
            {
                MessageBox.Show("USER ID 선택 하셔야 합니다!");
                return;
            }
            if (USER_ID.SelectedIndex < 0)
            {
                MessageBox.Show("USER ID 다시 선택 하십시오!");
                return;
            }
            //if (UTIL_.INPUT_MESSAGE("USER ID", "USER ID 변경!", "", true) != DATA_.USER[USER_ID.SelectedIndex].Password){
            //    MessageBox.Show("패스워드가 틀립니다!");
            //    return;
            //}
            if (DATA_.USER[USER_ID.SelectedIndex].Password != USER_PASSWORD.Text)
            {
                MessageBox.Show("패스워드가 틀립니다!");
                return;
            }
            DATA_.USER_ID = DATA_.USER[USER_ID.SelectedIndex].ID;
            DATA_.USER_NAME = DATA_.USER[USER_ID.SelectedIndex].Name;
            SEND_CHANGE_USER_ID();
            Hide();
        }

        public void Initailize_View()
        {
            USER_ID.Items.Clear();
            for (int i = 0; i < DATA_.IndexUserID; i++)
            {
                USER_ID.Items.Add(DATA_.USER[i].ID);
            }
            USER_PASSWORD.Text = "";

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            ShowDialog();
            Left = 0;
            BringToFront();
        }
        public void SetTextLanguage()
        {
            lbUserIDSelect.Text = Str.SELECT_USER_ID;
            lbUSERID.Text = Str.USERID;
            lbPASSWORD.Text = Str.PASSWORD;
            CLOSE.Text = Str.CANCEL;
            OK.Text = Str.OK;
        }
    }
}