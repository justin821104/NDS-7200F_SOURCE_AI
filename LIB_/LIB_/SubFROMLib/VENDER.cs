using LIB_.DEFINE;
using Object;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class VENDER : Form
    {
        Control ctlsender;
        DataGridView dgv;
        Button btn;
        int mCol, mRow = 0;
        bool[] Buf_enableHome = new bool[100];
        TextBox[] WaterOffset;
        TextBox[] WarkClean;
        bool bWorkVacInterlock  = false;    // 작업테이블 진공 인터락.
        bool bStageVacInterlock = false; //chuck table vacuum interlock
        JCS.ToggleSwitch[] ChkUse;

        public VENDER()
        {
            InitializeComponent();

            swClose.Click += (sender, e) => { CLOSE(); };
            gridBool.DoubleClick += (sender, e) => { BOOL_(gridBool); };
            gridLong.DoubleClick += (sender, e) => { LONG_(gridLong); };
            gridFloat.DoubleClick += (sender, e) => { FLOAT_(gridFloat); };
            gridInterlock.DoubleClick += (sender, e) => { INTERLOCK_(gridInterlock); };
            gridThread.DoubleClick += (sender, e) => { THREAD_(gridThread); };
            gridMotor.DoubleClick += (sender, e) => { MTHOME_(gridMotor); };

            WaterOffset = new TextBox[] { TXT_WATER_OFFSET_0, TXT_WATER_OFFSET_1, TXT_WATER_OFFSET_2, TXT_WATER_OFFSET_3, TXT_WATER_OFFSET_4, TXT_WATER_OFFSET_5, TXT_WATER_OFFSET_6, TXT_WATER_OFFSET_7, TXT_WATER_OFFSET_8, TXT_WATER_OFFSET_9, TXT_WATER_OFFSET_10 };
            WarkClean = new TextBox[] { txChuckWaterCleaningRpeatCntBefore, txChuckAirCleaningRpeatCntBefore, txChuckWaterCleaningRpeatCntAfter, txChuckAirCleaningRpeatCntAfter, SheetWaterCleanRepeatCnt, SheetAirCleanRepeatCnt };

            ChkUse = new JCS.ToggleSwitch[] {
                ChkUse0, ChkUse11, ChkUse38, ChkUse20, ChkUse45, 
                ChkUse19, ChkUse56, ChkUse43, ChkUse44
            };
            for (int i = 0; i < ChkUse.Length; i++) {
                ChkUse[i].TabIndex = CMC.VanderUse[i];
            }
        }

        void GET_COLROW(DataGridView g)
        {
            mCol = g.CurrentCell.ColumnIndex;
            mRow = g.CurrentRow.Index;
        }

        public void CLOSE() {
            DATA_.eLoginLevel = DATA_.eLoginLevelBuffer;
            tmrVender.Enabled = false;
            this.Hide();
        }

        public void INI() {
            for (int n = 0; n < CM.enableHome.Length; n++) Buf_enableHome[n] = CM.enableHome[n];
            GRID_VIEW();
            OPTION_VIEW();

            TXT_OPTION_2.Visible    = CMC.Is[CMC.UseWorkVacuumLimitNotWirte] == (int)eUSE.Use ? false : true;
            bWorkVacInterlock       = CMC.Is[CMC.UseWorkVacuumLimitNotWirte] == (int)eUSE.Use ? true : false;

            TXT_OPTION_3.Visible    = CMC.Is[CMC.UseVacuumLimitNotWirte] == (int)eUSE.Use ? false : true;
            bStageVacInterlock      = CMC.Is[CMC.UseVacuumLimitNotWirte] == (int)eUSE.Use ? true : false;

            tmrVender.Enabled = true;
            Show();
            BringToFront();
        }

        void GRID_VIEW()
        {
            gridBool.RowCount = DATA_.Memory;
            gridLong.RowCount = DATA_.Memory;
            gridFloat.RowCount = DATA_.Memory;
            gridString.RowCount = DATA_.Memory;

            gridInterlock.RowCount = CE.Intk;
            gridError.RowCount = CE.Cnt;
            gridThread.RowCount = DATA_.THREAD;
            gridMotor.RowCount = CM.Cnt;
            for (short i = 0; i < DATA_.Memory; i++)
            {
                gridBool.Rows[i].Cells[0].Value = i.ToString();
                gridBool.Rows[i].Cells[1].Value = CBit.Name[i];

                gridLong.Rows[i].Cells[0].Value = i.ToString();
                gridLong.Rows[i].Cells[1].Value = CInt.Name[i];

                gridFloat.Rows[i].Cells[0].Value = i.ToString();
                gridFloat.Rows[i].Cells[1].Value = CDbl.Name[i];

                gridString.Rows[i].Cells[0].Value = i.ToString();
                gridString.Rows[i].Cells[1].Value = CStr.Name[i];
            }
            for (int i = 0; i < CE.Intk; i++)
            {
                gridInterlock.Rows[i].Cells[0].Value = i.ToString();
                gridInterlock.Rows[i].Cells[1].Value = CE.IntkName[i];
            }
            for (int i = 0; i < CE.Cnt; i++)
            {
                gridError.Rows[i].Cells[0].Value = i.ToString();
                gridError.Rows[i].Cells[1].Value = CE.Name[i];
            }
            for (int i = 0; i < DATA_.THREAD; i++)
            {
                gridThread.Rows[i].Cells[0].Value = i.ToString();
                gridThread.Rows[i].Cells[1].Value = DATA_.ThreadName[i];
            }
            for (int i = 0; i < CM.Cnt; i++)
            {
                gridMotor.Rows[i].Cells[0].Value = i.ToString();
                gridMotor.Rows[i].Cells[1].Value = CM.Name[i];
            }
        }
        void OPTION_VIEW()
        {
            tbxWarningRunDownDelayTime.Text     = CMC.Is[CMC.WarningRunDownDelayTime].ToString();
            tbxRunDownCheckTime.Text            = CMC.Is[CMC.RunDownCheckTime].ToString();

            TXT_OPTION_1.Text                   = DATA_.START_HOUR.ToString();

            DATA_.VacLowLimit                   = CMC.Is[CMC.UseWorkVacuumLimitNotWirte] == (int)eUSE.Use ? 30 : DATA_.VacLowLimit;
            lbVacLimitValue.ForeColor           = CMC.Is[CMC.UseWorkVacuumLimitNotWirte] == (int)eUSE.Use ? Color.Red : Color.Black;
            lbVacLimitValue.Text                = CMC.Is[CMC.UseWorkVacuumLimitNotWirte] == (int)eUSE.NotUse ? "- WORK VACUUM LIMIT VALUE" : "- WORK VACUUM LIMIT VALUE INTERLOCK " + DATA_.VacLowLimit.ToString() + "!";
            TXT_OPTION_2.Visible                = CMC.Is[CMC.UseWorkVacuumLimitNotWirte] == (int)eUSE.Use ? false : true;
            TXT_OPTION_2.Text                   = DATA_.VacLowLimit.ToString();

            DATA_.StageVacCheckLimit            = CMC.Is[CMC.UseVacuumLimitNotWirte] == (int)eUSE.Use ? 30 : DATA_.StageVacCheckLimit;
            lbStageVacLimitValue.ForeColor      = CMC.Is[CMC.UseVacuumLimitNotWirte] == (int)eUSE.Use ? Color.Red : Color.Black; //TXT_OPTION_2
            lbStageVacLimitValue.Text           = CMC.Is[CMC.UseVacuumLimitNotWirte] == (int)eUSE.NotUse ? "- CHUCK VACUUM LIMIT VALUE" : "- CHUCK VACUUM LIMIT VALUE INTERLOCK " + DATA_.StageVacCheckLimit.ToString() + "!";
            TXT_OPTION_3.Visible                = CMC.Is[CMC.UseVacuumLimitNotWirte] == (int)eUSE.Use ? false : true;
            TXT_OPTION_3.Text                   = DATA_.StageVacCheckLimit.ToString();

            TXT_OPTION_4.Text                   = DATA_.SpinnerVacLimit.ToString();

            txSpindleZOffsetPLimit.Text         = CMC.Is[CMC.SpindleZOffsetPLimit].ToString();
            txSpindleZOffsetNLimit.Text         = CMC.Is[CMC.SpindleZOffsetNLimit].ToString();

            txChuckContactInterlockOffset.Text  = CMC.Is[CMC.SawingDownInterlockOffset].ToString();

            for (int n = 0; n < CWT.Cnt; n++) {
                WaterOffset[n].Text = CWT.Offset[n].ToString();
            }

            txContactRetryPLimit.Text = CMC.Is[CMC.ContactRetryPLimit].ToString();
            txContactRetryNLimit.Text = CMC.Is[CMC.ContactRetryNLimit].ToString();
            txRepeatInterlock.Text = CMC.Is[CMC.RepeatInterlock].ToString();
        
            for (int n = 0; n < DATA_.StandardCleaningCnt.Length; n++){
                WarkClean[n].Text = DATA_.StandardCleaningCnt[n].ToString();
            }

            LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT.Text = CMD.Is[CMD.AutoElasticityMinusLimit].ToString();
            LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT.Text = CMD.Is[CMD.AutoElasticityPlusLimit].ToString();
            LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT_CH2.Text = CMD.Is[CMD.AutoElasticityMinusLimitCh2].ToString();
            LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT_CH2.Text = CMD.Is[CMD.AutoElasticityPlusLimitCh2].ToString();

            LBL_ST1_ZERO_VOLT.Text = CMC.Is[CMC.LaserMeasureSt1ZeroVolt].ToString();
            LBL_ST2_ZERO_VOLT.Text = CMC.Is[CMC.LaserMeasureSt2ZeroVolt].ToString();
            LBL_GRADIENT.Text = DATA_.Gradient.ToString();

            for (int i = 0; i < ChkUse.Length; i++) {
                ChkUse[i].Checked = CMC.Is[CMC.VanderUse[i]] == 1 ? true : false;
            }
            ChkProbeTest.Checked = CBit.Is[CBit.ProbeMeasureMode];
        }

        void VIEW_THREAD()
        {
            for (short i = 0; i < DATA_.THREAD; i++)
            {
                gridThread.Rows[i].Cells[2].Value = DATA_.LogThread[i].thSts;
                gridThread.Rows[i].Cells[3].Value = DATA_.UseThread[i].ToString();
            }
        }
        public void THREAD_(object sender)
        {
            dgv = (DataGridView)sender;
            GET_COLROW(dgv);
            int num = dgv.CurrentRow.Index;
            DATA_.UseThread[num] = !DATA_.UseThread[num];
        }
        private void THREAD_Click(object sender, EventArgs e)
        {
            btn = (Button)sender;
            for (short i = 0; i < DATA_.THREAD; i++) DATA_.UseThread[i] = btn.Name == "swThAllUse" ? true : false;
        }

        void VIEW_MTHOME()
        {
            for (short i = 0; i < CM.Cnt; i++)
            {
                if (/*CM.enableHome[i]*/Buf_enableHome[i]) gridMotor.Rows[i].Cells[2].Value = "EV";
                else gridMotor.Rows[i].Cells[2].Value = "DIS";
            }
        }
        public void MTHOME_(object sender)
        {
            dgv = (DataGridView)sender;
            GET_COLROW(dgv);
            int num = dgv.CurrentRow.Index;
            //CM.enableHome[num]   = !CM.enableHome[num];
            Buf_enableHome[num] = !Buf_enableHome[num];
        }
        private void HOME_Click(object sender, EventArgs e)
        {
            btn = (Button)sender;
            for (short i = 0; i < CM.Cnt; i++)
            {
                //CM.enableHome[i] = btn.Name == "swAllUse" ? true : false;
                Buf_enableHome[i] = btn.Name == "swAllUse" ? true : false;
            }
        }

        void VIEW_BOOL() { for (short i = 0; i < DATA_.Memory; i++) gridBool.Rows[i].Cells[2].Value = CBit.Is[i].ToString(); }
        public void BOOL_(object sender)
        {
            dgv = (DataGridView)sender;
            GET_COLROW(dgv);
            int num = dgv.CurrentRow.Index;
            CBit.Is[num] = !CBit.Is[num];
        }

        void VIEW_LONG() { for (short i = 0; i < DATA_.Memory; i++) gridLong.Rows[i].Cells[2].Value = CInt.Is[i].ToString(); }
        public void LONG_(object sender)
        {
            dgv = (DataGridView)sender;
            GET_COLROW(dgv);
            if (mRow < 0) return;
            if (mCol == 2)
            {
                string s = dgv.Rows[mRow].Cells[1].Value.ToString();
                UTIL_.OpenKeypad_Grid(s, ref dgv, false);
                CInt.Is[mRow] = int.Parse(dgv.Rows[mRow].Cells[2].Value.ToString());
            }
        }

        void VIEW_FLOAT() { for (short i = 0; i < DATA_.Memory; i++) gridFloat.Rows[i].Cells[2].Value = CDbl.Is[i].ToString(); }
        public void FLOAT_(object sender)
        {
            dgv = (DataGridView)sender;
            GET_COLROW(dgv);
            if (mRow < 0) return;
            if (mCol == 2)
            {
                string s = dgv.Rows[mRow].Cells[1].Value.ToString();
                UTIL_.OpenKeypad_Grid(s, ref dgv, false);
                CDbl.Is[mRow] = int.Parse(dgv.Rows[mRow].Cells[2].Value.ToString());
            }
        }

        void VIEW_INTERLOCK() { for (short i = 0; i < CE.Intk; i++) gridInterlock.Rows[i].Cells[2].Value = CE.bINTRK[i].ToString(); }
        public void INTERLOCK_(object sender)
        {
            dgv = (DataGridView)sender;
            GET_COLROW(dgv);

        }

        private void BTN_MOTOR_TEACHING_Click(object sender, EventArgs e) { //400, 510
            SUBFRM_.gMTSelect.Width = 400;
            SUBFRM_.gMTSelect.Height = 510;
            SUBFRM_.gMTSelect.Show();
            SUBFRM_.gMTSelect.Left = 0;
            SUBFRM_.gMTSelect.BringToFront();
            SUBFRM_.gMTSelect.tmrMTSELECT.Enabled = true;
            DATA_.mCurTeachMotor = -1;
        }

        private void TimerVender_Tick(object sender, EventArgs e)
        {
            if (DATA_.eLoginLevel != eLogLevel.SOFT)
            {
                Hide();
                tmrVender.Enabled = false;
                return;
            }

            if (tabMain.SelectedIndex == 0)
            {
                if (tabMemory.SelectedIndex == 0) VIEW_BOOL();
                else if (tabMemory.SelectedIndex == 1) VIEW_LONG();
                else if (tabMemory.SelectedIndex == 2) VIEW_FLOAT();
                else if (tabMemory.SelectedIndex == 3) VIEW_INTERLOCK();
            }
            else if (tabMain.SelectedIndex == 1) VIEW_THREAD();
            else if (tabMain.SelectedIndex == 2) VIEW_MTHOME();
        }

        private void ChkSawInterface_Click(object sender, EventArgs e) { DATA_.bNotSAW = !DATA_.bNotSAW; }
        private void ChkPLCInterface_Click(object sender, EventArgs e) { DATA_.bNotPLC = !DATA_.bNotPLC; }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            OPTION_VIEW();
        }

        private void BTN_SAVE_WARNING_DELAY_Click(object sender, EventArgs e) {
            double old = CMC.Is[CMC.WarningRunDownDelayTime];
            double old1 = CMC.Is[CMC.RunDownCheckTime];
            try {
                double val = double.Parse(tbxWarningRunDownDelayTime.Text);
                FileWR_.WriteMCPara(CMC.WarningRunDownDelayTime, val);

                val = double.Parse(tbxRunDownCheckTime.Text);
                FileWR_.WriteMCPara(CMC.RunDownCheckTime, val);
            }
            catch {
                tbxWarningRunDownDelayTime.Text = old.ToString();
                tbxRunDownCheckTime.Text = old1.ToString();
            }
        }
        private void BTN_SAVE_OPTION1_Click(object sender, EventArgs e)
        {
            int nVAL;
            try {
                nVAL = int.Parse(TXT_OPTION_1.Text);
                if (nVAL == 24) nVAL = 0;
                FileWR_.SaveSPCResetTime(nVAL);
            }
            catch {
                TXT_OPTION_1.Text = DATA_.START_HOUR.ToString();
            }
            OPTION_VIEW();
        }
        private void BTN_SAVE_OPTION2_Click(object sender, EventArgs e) {
            int nVAL;
            try {
                nVAL = bWorkVacInterlock ? 1 : 0;
                FileWR_.WriteMCPara(CMC.UseWorkVacuumLimitNotWirte, nVAL);

                if (CMC.Is[CMC.UseWorkVacuumLimitNotWirte] == (int)eUSE.Use) {
                    nVAL = 30;
                    bWorkVacInterlock = true;
                }
                else {
                    nVAL = int.Parse(TXT_OPTION_2.Text);
                    if (nVAL < 30) nVAL = 30;
                }
                FileWR_.SaveVacLowLimit(nVAL);
            }
            catch {
                TXT_OPTION_2.Text = DATA_.VacLowLimit.ToString();
            }
            OPTION_VIEW();
        }
        private void BTN_SAVE_OPTION3_Click(object sender, EventArgs e) {
            int nVAL;
            try {
                nVAL = bStageVacInterlock ? 1 : 0;
                FileWR_.WriteMCPara(CMC.UseVacuumLimitNotWirte, nVAL);

                if (CMC.Is[CMC.UseVacuumLimitNotWirte] == (int)eUSE.Use) {
                    nVAL = 30;
                    bStageVacInterlock = true;
                }
                else {
                    nVAL = int.Parse(TXT_OPTION_3.Text);
                    if (nVAL < 30) nVAL = 30;
                }
                FileWR_.SaveStageBarCheckVacLimit(nVAL);
            }
            catch {
                TXT_OPTION_3.Text = DATA_.StageVacCheckLimit.ToString();
            }
            OPTION_VIEW();
        }
        private void BTN_SAVE_OPTION4_Click(object sender, EventArgs e) {
            int value;
            try {
                value = int.Parse(TXT_OPTION_4.Text);
                if (value < 5) value = 5;
                FileWR_.SaveSpinnerVacLimit(value);
            }
            catch {
                TXT_OPTION_4.Text = DATA_.SpinnerVacLimit.ToString();
            }
            OPTION_VIEW();
        }

        private void BTN_SAVE_OPTION5_Click(object sender, EventArgs e)
        {
            double oldP = CMC.Is[CMC.SpindleZOffsetPLimit];
            double oldN = CMC.Is[CMC.SpindleZOffsetNLimit];
            try
            {
                double newP = double.Parse(txSpindleZOffsetPLimit.Text);
                double newN = double.Parse(txSpindleZOffsetNLimit.Text);
                FileWR_.WriteMCPara(CMC.SpindleZOffsetPLimit, newP);
                FileWR_.WriteMCPara(CMC.SpindleZOffsetNLimit, newN);
            }
            catch
            {
                txSpindleZOffsetPLimit.Text = oldP.ToString();
                txSpindleZOffsetNLimit.Text = oldN.ToString();
            }
        }
        private void BTN_SAVE_OPTION6_Click(object sender, EventArgs e)
        {
            double oldvalue = CMC.Is[CMC.SawingDownInterlockOffset];
            try
            {
                double newvalue = double.Parse(txChuckContactInterlockOffset.Text);
                FileWR_.WriteMCPara(CMC.SawingDownInterlockOffset, newvalue);
            }
            catch
            {
                txChuckContactInterlockOffset.Text = oldvalue.ToString();
            }
        }
        private void BTN_SAVE_OPTION7_Click(object sender, EventArgs e) {
            double[] oldvalue = new double[CWT.Cnt];
            for (int n = 0; n < CWT.Cnt; n++) {
                oldvalue[n] = CWT.Offset[n];
            }
            try {
                for (int n = 0; n < WaterOffset.Length; n++) {
                    CWT.Offset[n] = double.Parse(WaterOffset[n].Text);
                }
                FileWR_.SaveWaterOffset();
                FileWR_.LoadWaterOffset();
            }
            catch {
                for (int n = 0; n < WaterOffset.Length; n++) {
                    WaterOffset[n].Text = oldvalue[n].ToString();
                }
            }
        }
        private void BTN_SAVE_OPTION9_Click(object sender, EventArgs e) {
            double oldvalue1 = CMC.Is[CMC.ContactRetryPLimit];
            double oldvalue2 = CMC.Is[CMC.ContactRetryNLimit];
            double oldvalue3 = CMC.Is[CMC.RepeatInterlock];
            try {
                double newvalue = double.Parse(txContactRetryPLimit.Text);
                FileWR_.WriteMCPara(CMC.ContactRetryPLimit, newvalue);
                oldvalue1 = CMC.Is[CMC.ContactRetryPLimit];
                newvalue = double.Parse(txContactRetryNLimit.Text);
                FileWR_.WriteMCPara(CMC.ContactRetryNLimit, newvalue);
                oldvalue2 = CMC.Is[CMC.ContactRetryNLimit];
                newvalue = double.Parse(txRepeatInterlock.Text);
                FileWR_.WriteMCPara(CMC.RepeatInterlock, newvalue);
            }
            catch {
                txContactRetryPLimit.Text = oldvalue1.ToString();
                txContactRetryNLimit.Text = oldvalue2.ToString();
                txRepeatInterlock.Text = oldvalue3.ToString();
            }
        }
        private void BTN_SAVE_OPTION10_Click(object sender, EventArgs e) {
            int[] backUpData = new int[DATA_.StandardCleaningCnt.Length];
            for (int n = 0; n < DATA_.StandardCleaningCnt.Length; n++) {
                backUpData[n] = DATA_.StandardCleaningCnt[n];
            }
            try { 
                for (int n = 0; n < WarkClean.Length; n++) {
                    DATA_.StandardCleaningCnt[n] = int.Parse(WarkClean[n].Text);
                }
            }
            catch {
                for (int n = 0; n < WarkClean.Length; n++) {
                    WarkClean[n].Text = DATA_.StandardCleaningCnt[n].ToString();
                }
            }
            FileWR_.SaveCheckCleanInfo();
            FileWR_.LoadChuckCleanInfo();
        }
        private void BTN_SAVE_OPTION11_Click(object sender, EventArgs e) {
            try {
                double m = double.Parse(LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT.Text);
                double p = double.Parse(LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT.Text);
                FileWR_.WriteMDLPara(CMD.AutoElasticityMinusLimit, m);
                FileWR_.WriteMDLPara(CMD.AutoElasticityPlusLimit, p);
                m = double.Parse(LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT_CH2.Text);
                p = double.Parse(LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT_CH2.Text);
                FileWR_.WriteMDLPara(CMD.AutoElasticityMinusLimitCh2, m);
                FileWR_.WriteMDLPara(CMD.AutoElasticityPlusLimitCh2, p);
            }
            catch {
                LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT.Text      = CMD.Is[CMD.AutoElasticityPlusLimit].ToString();
                LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT.Text      = CMD.Is[CMD.AutoElasticityMinusLimit].ToString();
                LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT_CH2.Text  = CMD.Is[CMD.AutoElasticityPlusLimitCh2].ToString();
                LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT_CH2.Text  = CMD.Is[CMD.AutoElasticityMinusLimitCh2].ToString();
            }
        }
        private void BTN_SAVE_OPTION12_Click(object sender, EventArgs e) {
            try {
                double stage1LazerVolt  = double.Parse(LBL_ST1_ZERO_VOLT.Text);
                double stage2LazerVolt  = double.Parse(LBL_ST2_ZERO_VOLT.Text);
                double gradient         = double.Parse(LBL_GRADIENT.Text);
                FileWR_.WriteMCPara(CMC.LaserMeasureSt1ZeroVolt, stage1LazerVolt);
                FileWR_.WriteMCPara(CMC.LaserMeasureSt2ZeroVolt, stage2LazerVolt);

                //DEF.Gradient.ToString();
                double dVAL = double.Parse(LBL_GRADIENT.Text);
                FileWR_.SaveGradient(dVAL);
                if (DATA_.Gradient != dVAL) {
                    double dOLD = DATA_.Gradient;
                    LogWR_.SaveChangeData("GradientValue", dOLD.ToString(), dVAL.ToString());
                }
                DATA_.Gradient = dVAL;
            }
            catch {
                LBL_ST1_ZERO_VOLT.Text = CMC.Is[CMC.LaserMeasureSt1ZeroVolt].ToString();
                LBL_ST2_ZERO_VOLT.Text = CMC.Is[CMC.LaserMeasureSt2ZeroVolt].ToString();
                LBL_GRADIENT.Text = DATA_.Gradient.ToString();
            }
        }

        private void BTN_SAVE_OPTION13_Click(object sender, EventArgs e) {
            for (int i = 0; i < ChkUse.Length; i++) {
                FileWR_.WriteMCPara(ChkUse[i].TabIndex, ChkUse[i].Checked ? 1 : 0);
            }

            ChkProbeTest.Checked = false;     // 임시 26.0909 HK.PARK 우선 프로브 센서 안됨 무조건 FALSE
            FileWR_.WriteProbeMeasureMode(ChkProbeTest.Checked ? 1 : 0);
            OPTION_VIEW();
        }

        private void Save_SkipHome_Click(object sender, EventArgs e)
        {
            for (int m = 0; m < CM.enableHome.Length; m++)
            {
                if (CM.enableHome[m] != Buf_enableHome[m])
                {
                    DATA_.bInitialComplete = false;
                }
                CM.enableHome[m] = Buf_enableHome[m];
            }//만약 값 변경 되었으면 전체 초기화 진행!
            FileWR_.WriteSkipMotor();
            for (short i = 0; i < CM.Cnt; i++)
            {
                if (CM.enableHome[i]) gridMotor.Rows[i].Cells[2].Value = "EV";
                else gridMotor.Rows[i].Cells[2].Value = "DIS";
            }
        }
        private void OptionWorkVacLimiValue(object sender, EventArgs e) {
            bWorkVacInterlock = !bWorkVacInterlock;
            lbVacLimitValue.ForeColor = bWorkVacInterlock ? Color.Red : Color.Black;
        }
        private void OptionVacuumLimitValue(object sender, EventArgs e)
        {
            bStageVacInterlock = !bStageVacInterlock;
            lbStageVacLimitValue.ForeColor = bStageVacInterlock ? Color.Red : Color.Black;
        }

        private void VENDER_CLICK(object sender, EventArgs e)
        {
            ctlsender = sender as Button;
            if (ctlsender.Name == "swIoMon") SUBFRM_.gMonIO.INI_();
            if (ctlsender.Name == "swMotorMon") SUBFRM_.gMonMT.INI_();
            if (ctlsender.Name == "swIO_CHECK") SUBFRM_.gIOCheck.INI_();
            if (ctlsender.Name == "btMTSOFT") SUBFRM_.gSoftLimit.INI_();
            if (ctlsender.Name == "swThreadMon") SUBFRM_.gThreadInfo.SET_ACTION();
        }
    }
}