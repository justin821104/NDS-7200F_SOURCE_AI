using System;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class HostMSG : Form
    {
        public FRMSecsGem m_fGem;

        public HostMSG(FRMSecsGem m_fGem)
        {
            InitializeComponent();
            this.m_fGem = m_fGem;

            Show();
        }

        private void m_btOK_Click(object sender, EventArgs e) => Hide(); 

        private void HostMSG_Load(object sender, EventArgs e) => Show(); 

        public void ShowMessage(string[] strArray)
        {
            string strMessage = string.Join(((char)13).ToString(), strArray);
            labelMessage.Text = strMessage;
            Show();
        }
    }
}