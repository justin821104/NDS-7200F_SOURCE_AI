using System;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class MessageBoxView : Form
    {
        Control ctlSender = null;
        public bool bRESULT = false;
        public bool bDEFAULT = false;

        public MessageBoxView()
        {
            InitializeComponent();
        }

        public void RD_MESSGEBOX()
        {
            ShowDialog();
            if (bDEFAULT) swYes.Focus();
            else swNo.Focus();
        }

        private void Msg_Click(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            if (ctlSender.Name == "swYes") this.DialogResult = DialogResult.Yes;
            else if (ctlSender.Name == "swOk") this.DialogResult = DialogResult.OK;
            else if (ctlSender.Name == "swNo") this.DialogResult = DialogResult.No;
            this.Close();
        }

        private void MassageBox_Load(object sender, EventArgs e)
        {
            // 화면 중심으로 폼 뜨게 변경 요청함 - 241014 sonny
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            //int screenHeight = Screen.PrimaryScreen.Bounds.Height;
            int formX = (screenWidth / 2); //- (Width / 2); //(screenWidth - Width) / 2;
                                           //int formY = (screenHeight - Height); //(screenHeight - Height) / 2;

            Top = 10;
            Left = formX;
        }
    }
}