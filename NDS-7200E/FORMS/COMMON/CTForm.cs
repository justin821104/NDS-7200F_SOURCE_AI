using LIB_.DEFINE;
using Object;
using System;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class CTForm : Form
    {
        public FRMSecsGem m_fGem;

        public uint m_nCTTime;
        public uint m_nCountCt;

        public string m_strReadLotId;
        public string m_strRecipe;
        public string m_strMEXP;
        public string m_strEDID;

        //2017 06 01
        public bool m_bShow;

        public CTForm(FRMSecsGem m_fGem)
        {
            InitializeComponent();

            btn_Ok.Visible = false;

            m_bShow = false;

            this.m_fGem = m_fGem;
            m_nCountCt = 0;
            timer_sendS9F13.Interval = 1 * 1000;
            timer_sendS9F13.Enabled = false;

            Hide();
        }

        private void timer_sendS9F13_Tick(object sender, EventArgs e)
        {
            m_nCountCt++;
            if (m_nCountCt >= m_nCTTime)
            {
                m_fGem.Send9F13(m_strMEXP, m_strEDID);

                m_nCountCt = 0;
                timer_sendS9F13.Enabled = false;

                lbl_CtTime.Text = "";
                Hide();

                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "EES 메세지 응답 시간 오버 되었습니다. !" : "EES Time Out !";
                if (!CMES.bExistGroup)
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "EES 그룹명 잘못 내려 받았습니다.. !" : "EES RECIEVER GROUP NAME NOT SAME ! (EES CHECK)";
                }
                else if (!CMES.bExistRecipe)
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "EES 레스피명 잘못 내려 받았습니다.. !" : "EES RECIEVER RECIPE NAME NOT SAME ! (EES CHECK)";
                }
                if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
            }
            lbl_CtTime.Text = (m_nCTTime - m_nCountCt).ToString();
        }

        public void SetShow(uint nCtTime, string strReadLotId, string strRecipe, string strMEXP, string strEDID)
        {
            timer_sendS9F13.Enabled = false;

            m_nCTTime = nCtTime;

            m_strReadLotId = strReadLotId;
            m_strRecipe = strRecipe;
            m_strMEXP = strMEXP;
            m_strEDID = strEDID;

            lbl_ReadLot.Text = strReadLotId;
            lbl_Recipe.Text = strRecipe;
            lbl_Mexp.Text = strMEXP;
            lbl_Edid.Text = strEDID;

            btn_Ok.Visible = false;

            timer_sendS9F13.Enabled = true;

            //2017 06 01
            if (!m_bShow)
            {
                Show();
                m_bShow = true;
            }
            else
            {
                //
            }
        }

        private void btn_Ok_Click(object sender, EventArgs e) { SetHide(); }

        public void SetHide()
        {
            m_nCountCt = 0;
            timer_sendS9F13.Enabled = false;
            lbl_CtTime.Text = "";

            Hide();
            //2017 06 01
            m_bShow = false;
        }
    }
}