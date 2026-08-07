using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.RESOURCE;
using NDS_7200E.SEQ;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class FRMDevice : Form
    {
        readonly string[] mStr_CTQ = new string[] { "PARAMETER NAME", "DATA UNIT", "LSL", "TARGET", "USL", "VALUE" };

        private RadioButton[] ChDicing;      //= new RadioButton[DICING_.cntChannel];
        DataGridView grd;
        Control ctlSender;
        RadioButton rbtn;
        Button BTN;
        Label[] WarpageLabel;
        Label[] Warpage;

        int mCol, mRow = 0;
        double mWidth;
        short mfrmindex = 0;
        string mSubItem, mSelectedItem, mSelctedItem_BLADE, mSelctedItem_DICING, mSelectedItem_DICING_ALIGN_POSITION, mSelctedItem_DRESSING, mSelctedItem_SPINNER, mSelectedItme_;
        bool DeleteFolder = false;
        int InfoBladeClick, InfoSpinnerClick, InfoDreccingClick;
        public string[] arrInfoBlade = new string[7];
        public string bufferSpinnerID = "";
        public string bufferSpinnerTotal = "";
        public string[] arrSpinnerMODE = new string[10];
        public string[] arrSpinnerNOZZLE = new string[10];
        public string[] arrSpinnerTIME = new string[10];
        public string[] arrSpinnerTURN = new string[10];
        //20161011 phk 추가 ->
        public int[] sameSpinnerMode = new int[10];
        public double[] sameSpinnerNozle = new double[10];
        public int[] sameSpinnerTime = new int[10];
        public double[] sameSpinnerTurn = new double[10];
        //20161011 phk 추가 <-
        public string bufferDessingID = "";
        public string bufferDessingCnt = "";
        public string[] arrDessingSpeed = new string[20];
        public string[] arrDessingCount = new string[20];
        //20161011 phk 추가 ->
        public double[] sameDessingSpeed = new double[20];
        public int[] sameDessingCount = new int[20];
        //20161011 phk 추가 <-    
        private int iChannel = -1;
        public bool bVIEW = false;

        public bool FirstBladeUseCycleGrid = true;
        public bool ClickBladeList = false; //블레이드 사용주기 값 변경 확인!
        public int SelectBladeList = -1;

        public FRMDevice()
        {
            InitializeComponent();
            IniGrids();

            ChDicing = new RadioButton[] { rbnCH_1, rbnCH_2, rbnCH_3, rbnCH_4, rbnCH_5, rbnCH_6, rbnCH_7, rbnCH_8 };

            //RECIPE PARAMETER NUMBER!
            lbFILM_THICKNESS.TabIndex = CMD.FileThickness;
            lbPRODUCT_THICKNESS.TabIndex = CMD.ProductThickness;
            CHK_SELECT_BAR_INFO.TabIndex = CMD.SelectProductSize;
            lbSTANDARD_SPINDLE_RPM.TabIndex = CMC.StandardRPM;
            lbZ1_CUTTING_LENGTH.TabIndex = CMD.ProcessContackZ1Length;
            lbZ1_CUTTING_COUNT.TabIndex = CMD.ProcessContackZ1Count;
            lbZ2_CUTTING_LENGTH.TabIndex = CMD.ProcessContackZ2Length;
            lbZ2_CUTTING_COUNT.TabIndex = CMD.ProcessContackZ2Count;
            CHK_AutoManualBladeDownPitch.TabIndex = CMD.AutoManualBladeDownPitch;
            ChkCenterIndexOffset.TabIndex = CMD.UseCneterIndexOffset;
            ChkCenterIndexOffsetData.TabIndex = CMD.UseCenterIndexOffsetData;
            CHK_MOVING_ERR_ONE_MORE_CHECK.TabIndex = CMC.UseMovingErrorOneMoreCheck;
            
            WarpageLabel = new Label[] { lbWarpage11, lbWarpage12, lbWarpage13, lbWarpage16 };
            Warpage = new Label[] { lblWarpage11, lblWarpage12, lblWarpage13, lblWarpage16 };
            for (int i = 0; i < WarpageLabel.Length; i++)
            {
                WarpageLabel[i].TabIndex = CMC.Warpage[i];
                Warpage[i].TabIndex = CMC.Warpage[i];
            }
            ChkWarpage0.TabIndex = CMD.UseWarpage;
            ChkWarpage1.TabIndex = CMD.WarpageMode;
            ChkWarpage2.TabIndex = CMD.OptionLineMode;
            ChkWarpage3.TabIndex = CMC.UseMeasureOption;
            ChkCutTurn.TabIndex = CMD.CutTurn;
            lbWarpage5.TabIndex = CMD.SlitMeasureY;
            lblWarpage5.TabIndex = CMD.SlitMeasureY;
            lbWarpage6.TabIndex = CMD.SlitMeasureX;
            lblWarpage6.TabIndex = CMD.SlitMeasureX;
            lbWarpage9.TabIndex = CMD.SlitMeaureFirstSkipCnt;
            lblWarpage9.TabIndex = CMD.SlitMeaureFirstSkipCnt;
            lbWarpage10.TabIndex = CMD.SlitMeaureLastSkipCnt;
            lblWarpage10.TabIndex = CMD.SlitMeaureLastSkipCnt;
        }

        public void SetTextLanguage()
        {
            swDevice_1.Text = Str.swDevice_1;
            swDevice_0.Text = Str.swDevice_0;
            WriteUserID.Text = Str.WriteUserID;

            BTN_ADD_DICING.Text = Str.SAVE;
            btnSAVE.Text = Str.SAVE;
            btnSAVE_1.Text = Str.SAVE;

            btnOPEN.Text = Str.btnOPEN;
            btnSaveAs.Text = Str.btnSaveAs;
            btnDEL.Text = Str.btnDEL;
            btnNEWFOLDER.Text = Str.btnNEWFOLDER;

            btnLanguage.Text = Str.btnLanguage;
            lbLANGUAGE.Text = Str.lbLANGUAGE;

            lblInfoFilm.Text = Str.lblInfoFilm;
            lbFilmThickness.Text = Str.lbFilmThickness;
            lbBarThickness.Text = Str.lbBarThickness;
            lbFilmSize.Text = Str.lbFilmSize;

            lblInfoProcess.Text = Str.lblInfoProcess;
            lbStandardRPM.Text = Str.lbStandardRPM;
            lblRunningBladeCount.Text = Str.lblRunningBladeCount;
            lblRunBladeContactMode.Text = Str.MODE;
            lblRunBladeContactSelect.Text = Str.SELECT;

            lblMMISetting.Text = Str.lblMMISetting;
            lblRunBladeContactSp1Length.Text = Str.lblRunBladeContactSp1Length;
            lblRunBladeContactSp2Length.Text = Str.lblRunBladeContactSp2Length;
            lblRunBladeContactSp1Count.Text = Str.lblRunBladeContactSp1Count;
            lblRunBladeContactSp2Count.Text = Str.lblRunBladeContactSp2Count;

            lblSlitCutInfo.Text = Str.lblSlitCutInfo;
            lbUseWarpage0.Text = Str.lbUseWarpage0;
            lbUseWarpage1.Text = Str.lbUseWarpage1;
            lbUseWarpage2.Text = Str.lbUseWarpage2;
            lbWarpage5.Text = Str.lbWarpage5;
            lbWarpage6.Text = Str.lbWarpage6;
            lbWarpage9.Text = Str.lbWarpage9;
            lbWarpage10.Text = Str.lbWarpage10;
            lbWarpage11.Text = Str.lbWarpage11;
            lbWarpage12.Text = Str.lbWarpage12;
            lbWarpage13.Text = Str.lbWarpage13;
            lbWarpage16.Text = Str.lbWarpage16;

            btnSELECT_BLADE_DELL.Text = Str.DEL;
            btnSELECT_DESSING_DELL.Text = Str.DEL;
            btnSELECT_SPINNER_DELL.Text = Str.DEL;

            btnADD_SPINNER.Text = Str.ADD;
            btnAddDESSING.Text = Str.ADD;
            btnADD_BLADE.Text = Str.ADD;

            btnSELECT_BLADE_Z1.Text = Str.btnSELECT_BLADE_Z1;
            btnSELECT_BLADE_Z2.Text = Str.btnSELECT_BLADE_Z2;
            btnSELECT_DESSING.Text = Str.btnSELECT_DESSING;
            btnSELECT_SPINNER.Text = Str.btnSELECT_SPINNER;


            lbChannelTurn.Text = Str.lbChannelTurn;
            lbCenterIndexOffsetUseOrNot.Text = Str.lbCenterIndexOffsetUseOrNot;
            LBL_WATER_ON_DELAY.Text = Str.LBL_WATER_ON_DELAY;
            lbCutZDicingReadyPitch.Text = Str.lbCutZDicingReadyPitch;
            lbSpec0.Text = Str.lbSpec0;
            lbSpec1.Text = Str.lbSpec1;
            LBL_SPINDLE_SLOWDOWN_SPEED.Text = Str.LBL_SPINDLE_SLOWDOWN_SPEED;
            lbKerfMeasureSpecRange.Text = Str.lbKerfMeasureSpecRange;
            lbSampleInspectionCount.Text = Str.lbSampleInspectionCount;

            lbPoint.Text = Str.lbPoint;
            lbSpCamSearch.Text = Str.lbSpCamSearch;
            lbAutoFocus.Text = Str.lbAutoFocus;
            lbFirstPoint.Text = Str.lbFirstPoint;
            lbFocusIndex.Text = Str.lbFocusIndex;
            lbFocusStep.Text = Str.lbFocusStep;
            lbIndexCcwLimit.Text = Str.lbIndexCcwLimit;
            lbIndexCwLimit.Text = Str.lbIndexCwLimit;
            lbShort.Text = Str.lbShort;
            lbLong.Text = Str.lbLong;
            lbPatternRepeatCnt.Text = Str.lbPatternRepeatCnt;
            lbPatternRepeatPitchX.Text = Str.lbPatternRepeatPitchX;
            lbPatternRepeatPitchY.Text = Str.lbPatternRepeatPitchY;
            
            LBL_GROUP_CNT.Text = Str.LBL_GROUP_CNT;
            LBL_CHANNEL_CNT.Text = Str.LBL_CHANNEL_CNT;
            LBL_GROUP_SKIP.Text = Str.LBL_GROUP_SKIP;
            rbnCH_1.Text = Str.rbnCH_1;
            rbnCH_2.Text = Str.rbnCH_2;
            rbnCH_3.Text = Str.rbnCH_3;
            rbnCH_4.Text = Str.rbnCH_4;
            rbnCH_5.Text = Str.rbnCH_5;
            rbnCH_6.Text = Str.rbnCH_6;
            rbnCH_7.Text = Str.rbnCH_7;
            rbnCH_8.Text = Str.rbnCH_8;
            GBX_CHANNEL_SPEED.Text = Str.GBX_CHANNEL_SPEED;
            GBX_CUT_LINE_SKIP.Text = Str.GBX_CUT_LINE_SKIP;
            GBX_CUT_LINE_ADD.Text = Str.GBX_CUT_LINE_ADD;
            GBX_KER_LINE_PITCH.Text = Str.GBX_KER_LINE_PITCH;
            GBX_CUT_PARAMETER.Text = Str.GBX_CUT_PARAMETER;
            GBX_CUTTING_LINE_CHECK.Text = Str.GBX_CUTTING_LINE_CHECK;
            GBX_CHANNEL_OFFSET.Text = Str.GBX_CHANNEL_OFFSET;
            
            LBL_FIRST_LINE.Text = Str.FIRST_LINE;
            LBL_LAST_LINE.Text = Str.LAST_LINE;
            ChkChannalSkip.Text = Str.ChkChannalSkip;

            lbFirstAddLine.Text = Str.FIRST_LINE;
            lbLastAddLine.Text = Str.LAST_LINE;
            lbKerfLineViewPitch.Text = Str.PITCH;

            LBL_CUT_MODE.Text = Str.MODE;
            LBL_CUT_DIR.Text = Str.DIR;
            LBL_CUT_SPEED.Text = Str.SPEED;
            LBL_CUT_PITCH.Text = Str.CUT_PITCH;

            LBL_CUT_Align_jump.Text = Str.LBL_CUT_Align_jump;
            LBL_CUT_TOTAL_CNT.Text = Str.LBL_CUT_TOTAL_CNT;
            lbDicingDistance.Text = Str.lbDicingDistance;
            lbCuttingLineChecIndex.Text = Str.LINE;

            lbSPEC.Text = Str.lbSPEC;
            lbThickness.Text = Str.lbThickness;
            lbLifeLines.Text = Str.lbLifeLines;
            lbLifeLength.Text = Str.lbLifeLength;
            lbBladeExpousre.Text = Str.lbBladeExpousre;
            lbBladeType.Text = Str.TYPE;
        }

        private void IniGrids()
        {
            gridBladeList.RowCount = 20;
            gridBladeList.AllowUserToResizeColumns = false;
            gridBladeList.RowTemplate.Height = 47;

            grdCurrentBlade.RowCount = 2;
            grdCurrentBlade.AllowUserToResizeColumns = false;
            grdCurrentBlade.RowTemplate.Height = 40;

            gridSpinnerList.RowCount = 20;
            gridSpinnerList.AllowUserToResizeColumns = false;
            gridSpinnerList.RowTemplate.Height = 47;

            gridDressingList.RowCount = 20;
            gridDressingList.AllowUserToResizeColumns = false;
            gridDressingList.RowTemplate.Height = 47;

            gridDESSING.RowCount = 10;
            gridDESSING.AllowUserToResizeColumns = false;
            gridDESSING.RowTemplate.Height = 53;

            grdStandardDicingSetting.RowCount = 2;
            grdStandardDicingSetting.AllowUserToResizeColumns = false;
            grdStandardDicingSetting.RowTemplate.Height = 35;
            grdStandardDicingSetting.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Regular);

            DGV_SKIP_GROUP.RowCount = 1;
            DGV_SKIP_GROUP.AllowUserToResizeColumns = false;
            DGV_SKIP_GROUP.RowTemplate.Height = Convert.ToInt16(DGV_SKIP_GROUP.Height);
        }
        public void IniGridBladeUseCycle()
        {
            DBV_BladeDetail.RowCount = BLADE_.CntUseCycleAllList;
            DBV_BladeDetail.ColumnCount = BLADE_.BladeUseCycleTitle.Length;
            DBV_BladeDetail.EnableHeadersVisualStyles = false;
            for (int i = 0; i < BLADE_.BladeUseCycleTitle.Length; i++)
            {
                DBV_BladeDetail.Columns[i].HeaderCell.Style.BackColor = Color.FromArgb(192, 192, 192);
                if (i == 0) DBV_BladeDetail.Columns[i].Width = 90;
                else if (i == 1 || i == 2) DBV_BladeDetail.Columns[i].Width = 122;
                else DBV_BladeDetail.Columns[i].Width = 63;
            }
            for (int i = 0; i < BLADE_.BladeUseCycleTitle.Length; i++)
            {
                DBV_BladeDetail.Columns[i].HeaderText = BLADE_.BladeUseCycleTitle[i]; //열 제목!
                DBV_BladeDetail.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; //제목 정렬
                DBV_BladeDetail.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //내용 정렬
                DBV_BladeDetail.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable; //컬럼 정렬
                DBV_BladeDetail.Columns[i].Resizable = DataGridViewTriState.False;
            }
            DBV_BladeDetail.AllowUserToResizeColumns = false;
            DBV_BladeDetail.RowTemplate.Height = 40; //47            
            DBV_BladeDetail.ClearSelection();

            DBVModifyBladeTitle.RowCount = 1;
            for (int n = 0; n < 3; n++)
            {
                DBVModifyBladeTitle.Columns[n].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; //제목 정렬
                DBVModifyBladeTitle.Columns[n].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //내용 정렬
                DBVModifyBladeTitle.Columns[n].SortMode = DataGridViewColumnSortMode.NotSortable; //컬럼 정렬
                DBVModifyBladeTitle.Columns[n].Resizable = DataGridViewTriState.False;
            }
            DBVModifyBladeTitle.AllowUserToResizeColumns = false;
            DBVModifyBladeTitle.RowTemplate.Height = 40;
            DBVModifyBladeTitle.ClearSelection();

            DBVModifyBarTickness.RowCount = 1;
            if (BLADE_.BladeUseCycleTitle.Length - 3 > 1)
            {
                DBVModifyBarTickness.ColumnCount = BLADE_.BladeUseCycleTitle.Length - 3;
                for (int i = 0; i < DBVModifyBarTickness.ColumnCount; i++)
                {
                    DBVModifyBarTickness.Columns[i].Width = 63;
                    DBVModifyBarTickness.Columns[i].HeaderText = BLADE_.BladeUseCycleTitle[i + 3]; //열 제목!
                    DBVModifyBarTickness.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; //제목 정렬
                    DBVModifyBarTickness.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //내용 정렬
                    DBVModifyBarTickness.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable; //컬럼 정렬
                    DBVModifyBarTickness.Columns[i].Resizable = DataGridViewTriState.False;
                }
            }
            DBVModifyBarTickness.AllowUserToResizeColumns = false;
            DBVModifyBarTickness.RowTemplate.Height = 40;
            DBVModifyBarTickness.ClearSelection();
        }

        public void IniBladeText()
        {
            if (FirstBladeUseCycleGrid)
            {
                FirstBladeUseCycleGrid = false;
                IniGridBladeUseCycle();
            }
            txtBLADE_SPEC.Text = "";
            lbBLADE_OD.Text = "";
            lbBLADE_THICKNESS.Text = "";
            lbBLADE_LIFTLINES.Text = "";
            lbBLADE_LINELENGTH.Text = "";
            lbBLADE_EXPOSURE.Text = "";
            cbBLADE_TYPE.SelectedIndex = 0;

            TXT_BLADE_USE_CYCLE_MODEL.Text = "";
            TXT_BLADE_USE_CYCLE_BLADE_OD.Text = "";
            CBX_BLADE_USE_CYCLE_FLANGE_OD.SelectedIndex = 0;

            gridBladeList.ClearSelection();
            lblCLICK_SPEC.Text = "";

            try
            {
                for (int i = 0; i < BLADE_.CntUseCycleAllList; i++)
                {
                    DBV_BladeDetail[0, i].Value = BLADE_.AllUseCycle[i].Model;
                    DBV_BladeDetail[1, i].Value = BLADE_.AllUseCycle[i].BladeOD;
                    DBV_BladeDetail[2, i].Value = BLADE_.AllUseCycle[i].FlangeOD;
                    for (int y = 0; y < BLADE_.CntBarThickness; y++)
                    {
                        DBV_BladeDetail[3 + y, i].Value = BLADE_.AllUseCycle[i].BarThickness[y];
                    }
                }
                DBV_BladeDetail.AllowUserToResizeColumns = false;
                DBV_BladeDetail.RowTemplate.Height = 40; //47      
                DBV_BladeDetail.ClearSelection();

                DBVModifyBladeTitle.Rows.Clear();
                DBVModifyBladeTitle.RowCount = 1;
                for (int n = 0; n < 3; n++)
                {
                    DBVModifyBladeTitle.Columns[n].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; //제목 정렬
                    DBVModifyBladeTitle.Columns[n].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //내용 정렬
                    DBVModifyBladeTitle.Columns[n].SortMode = DataGridViewColumnSortMode.NotSortable; //컬럼 정렬
                    DBVModifyBladeTitle.Columns[n].Resizable = DataGridViewTriState.False;
                }
                DBVModifyBladeTitle.AllowUserToResizeColumns = false;
                DBVModifyBladeTitle.RowTemplate.Height = 40;
                DBVModifyBladeTitle.ClearSelection();

                DBVModifyBarTickness.Rows.Clear();
                DBVModifyBarTickness.RowCount = 1;
                DBVModifyBarTickness.AllowUserToResizeColumns = false;
                if (BLADE_.BladeUseCycleTitle.Length - 3 > 1)
                {
                    DBVModifyBarTickness.ColumnCount = BLADE_.BladeUseCycleTitle.Length - 3;
                    for (int i = 0; i < DBVModifyBarTickness.ColumnCount; i++)
                    {
                        DBVModifyBarTickness.Columns[i].Width = 63;

                        DBVModifyBarTickness.Columns[i].HeaderText = BLADE_.BladeUseCycleTitle[i + 3]; //열 제목!
                        DBVModifyBarTickness.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; //제목 정렬
                        DBVModifyBarTickness.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //내용 정렬
                        DBVModifyBarTickness.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable; //컬럼 정렬
                        DBVModifyBarTickness.Columns[i].Resizable = DataGridViewTriState.False;
                    }
                }
                DBVModifyBarTickness.AllowUserToResizeColumns = false;
                DBVModifyBarTickness.RowTemplate.Height = 40;
                DBVModifyBarTickness.ClearSelection();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            // 블레이드 사용 주기 선택 버그 클리어
            BLADE_.SelectUseCycle.Model = "";
            BLADE_.SelectUseCycle.BladeOD = 0;
            BLADE_.SelectUseCycle.FlangeOD = 0;
            for (int n = 0; n < BLADE_.SelectUseCycle.BarThickness.Length; n++)
            {
                BLADE_.SelectUseCycle.BarThickness[n] = 0;
            }

            grdCurrentBlade.Rows.Clear();
            grdCurrentBlade.RowCount = 2;
            grdCurrentBlade[0, 0].Value = "Z1";
            grdCurrentBlade[0, 1].Value = "Z2";
            grdCurrentBlade.ClearSelection();
            grdCurrentBlade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdCurrentBlade.MultiSelect = false;
        }
        public void IniSpinnerText()
        {
            txtADD_SPINNER_ID.Text = "";
            txtADD_SPINNER_TOTAL.Text = "";
            ComboBox[] SpinnerMode = { cbxSPINNER_MODE_0, cbxSPINNER_MODE_1, cbxSPINNER_MODE_2, cbxSPINNER_MODE_3, cbxSPINNER_MODE_4, cbxSPINNER_MODE_5, cbxSPINNER_MODE_6, cbxSPINNER_MODE_7, cbxSPINNER_MODE_8, cbxSPINNER_MODE_9 };
            Label[] SpinnerNozzle = { lblSPINNER_NOZZLE_0, lblSPINNER_NOZZLE_1, lblSPINNER_NOZZLE_2, lblSPINNER_NOZZLE_3, lblSPINNER_NOZZLE_4, lblSPINNER_NOZZLE_5, lblSPINNER_NOZZLE_6, lblSPINNER_NOZZLE_7, lblSPINNER_NOZZLE_8, lblSPINNER_NOZZLE_9 };
            Label[] SpinnerTime = { lblSPINNER_TIME_0, lblSPINNER_TIME_1, lblSPINNER_TIME_2, lblSPINNER_TIME_3, lblSPINNER_TIME_4, lblSPINNER_TIME_5, lblSPINNER_TIME_6, lblSPINNER_TIME_7, lblSPINNER_TIME_8, lblSPINNER_TIME_9 };
            Label[] SpinnerRotate = { lblSPINNER_ROTATE_0, lblSPINNER_ROTATE_1, lblSPINNER_ROTATE_2, lblSPINNER_ROTATE_3, lblSPINNER_ROTATE_4, lblSPINNER_ROTATE_5, lblSPINNER_ROTATE_6, lblSPINNER_ROTATE_7, lblSPINNER_ROTATE_8, lblSPINNER_ROTATE_9 };
            for (int i = 0; i < SPINNER_.CntBuffer; i++)
            {
                SpinnerMode[i].SelectedIndex = 0;
                SpinnerNozzle[i].Text = "";
                SpinnerTime[i].Text = "";
                SpinnerRotate[i].Text = "";
            }
            lblCLICK_SPINNER.Text = "";
            lblCURRENT_SPINNER_ID.Text = "";
            lblCURRENT_SPINNER_TOTAL.Text = "";
        }
        public void IniDessingText()
        {
            lblCLICK_DESSING_ID.Text = "";
            gridDressingList.ClearSelection();

            lblCURRENT_DRESSING_ID.Text = "";
            lblCURRENT_DRESSING_TOTAL.Text = "";

            txtDESSING_ID.Text = "";
            txtDESSING_TOTAL.Text = "";
            gridDESSING.Rows.Clear();
            gridDESSING.RowCount = 10;
            for (int i = 0; i < gridDESSING.RowCount; i++)
            {
                gridDESSING.Rows[i].Cells[0].Value = (i + 1).ToString();
                gridDESSING.Rows[i].Cells[3].Value = (i + 11).ToString();
                //드레싱 데이터
                gridDESSING.Rows[i].Cells[1].Value = "";
                gridDESSING.Rows[i].Cells[2].Value = "";
                gridDESSING.Rows[i].Cells[4].Value = "";
                gridDESSING.Rows[i].Cells[5].Value = "";
            }
            gridDESSING.ClearSelection();
        }
        public void IniDicingText()
        {
            grdStandardDicingSetting.Rows.Clear();
            grdStandardDicingSetting.RowCount = 2;
            grdStandardDicingSetting.Rows[0].Cells[0].Value = "SPINDEL Z1";
            grdStandardDicingSetting.Rows[1].Cells[0].Value = "SPINDEL Z2";
            grdStandardDicingSetting.ClearSelection();
        }

        public bool ChkNullString(string str)
        {
            if (str == "" || str == null) return false;
            return true;
        }

        private void SET_GRD(DataGridView grd, int col, int row, string[] LBL)
        {
            grd.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grd.RowCount = row;
            for (short K = 0; K <= col; K++) grd[K, 0].Value = /*mStr_g1*/LBL[K];
        }

        public void FRM_LOAD()
        {
            if (DATA_.sCurrJobName != null) { lbl_DEVICE.Text = "CURRENT DEVICE : " + DATA_.sCurrJobName; }

            //Location 80, 221 //Size 383, 259
            UTIL_.SetFrame(groupBox1, false, 80, 221, 383, 259);
            Get_WorkGroup();

            CBX_GROUP_CNT.Items.Clear();
            for (int i = 0; i < DICING_.cntGroup; i++) { CBX_GROUP_CNT.Items.Add(i + 1); }
            CBX_CHANNEL_CNT.Items.Clear();
            for (int i = 0; i < DICING_.cntCh; i++) { CBX_CHANNEL_CNT.Items.Add(i + 1); }

            IniBladeText();
            IniDessingText();
            IniSpinnerText();
            IniDessingText();
            Refresh_SkipGrid();
            IniDicingText();
            Refresh_InfoGrid();

            DeviceDataView();
            READ_WARPAGE();
            ReadBarInfo();
        }
        public void INI()
        {
            if (DEF.DevicePage < 0) SCREEN_CHAGE(swDevice_0, EventArgs.Empty);
            if (iChannel < 0)
            {
                TabChannel_CLICK(this.rbnCH_1, System.EventArgs.Empty);
            }
            WriteUserID.Visible = DATA_.eLoginLevel >= eLogLevel.ADMIN ? true : false;
            FRM_LOAD();
            Refresh_InfoDicingRecipe(iChannel);

            SET_GRD(dgvCTQPARA, 5, 9, mStr_CTQ);
            Refresh_CTQ();

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            //현재 등록 되어 있는 클리너 조건 디스플레이
            GetSpinnnerData();

            F.Device.bVIEW = true;
            F.Device.timer.Enabled = true;
            F.Device.Show();
        }

        private void FRMDevice_Load(object sender, EventArgs e)
        {
            tclDEVICE.DrawMode = TabDrawMode.OwnerDrawFixed;
            tclRECIPE.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabBLADE.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabDESSING.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabSPINNER.DrawMode = TabDrawMode.OwnerDrawFixed;
        }

        #region "디바이스 데이터"
        private void FRAME_SET(short i, string s)
        {
            mfrmindex = i;
            groupBox1.Text = s;
            textBox1.Clear();
            UTIL_.SetFrame(groupBox1, true, 80, 221, 383, 259);
        }

        public void Get_WorkGroup()
        {
            listBox1.Items.Clear();
            string[] s = Directory.GetDirectories(PATH_.GROUP);
            for (int i = 0; i <= s.Length - 1; i++)
            {
                string[] sArr = s[i].Split('\\');
                int gNum = sArr.Length - 1;
                listBox1.Items.Add(sArr[/*7*/gNum].Trim());
            }
            listBox1.EndUpdate();
        }
        public void Get_WorkRecipe(string recipe)
        {
            listView1.Items.Clear();
            string[] s = Directory.GetFiles(PATH_.GROUP + recipe);
            if (s.Length == 0 || recipe == null)
            {
                if (DeleteFolder) Get_WorkGroup();
                return;
            }
            for (int i = 0; i <= s.Length - 1; i++)
            {
                string[] sArr = s[i].Split('\\');
                int iArr = sArr.Length - 1;
                listView1.Items.Add(sArr[/*8*/iArr].Trim());
            }
            listView1.EndUpdate();
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listBox1.SelectedIndex == -1) return;
                mSubItem = listBox1.SelectedItems[0].ToString().Trim();
                mSelectedItem = "";
                mSelctedItem_BLADE = "";
                mSelctedItem_DICING = "";
                mSelctedItem_DRESSING = "";
                mSelctedItem_SPINNER = "";
                lblWorkGroup.Text = "WORK GROUP" + ETC.CrLf + "[Select : " + mSubItem + "]";
                Get_WorkRecipe(mSubItem);
            }
            catch (Exception err) { MessageBox.Show("WORK GROUP 속성 변경 에러 (listbox1_SelectedUndexChanged) " + err.ToString()); }
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedIndices.Count <= 0) return;
                mSelectedItem = listView1.SelectedItems[0].Text;
                string[] sArr = mSelectedItem.Split('.');
                mSelctedItem_BLADE = sArr[0] + "_BLADE";
                mSelctedItem_DICING = sArr[0] + "_DICING";
                mSelectedItem_DICING_ALIGN_POSITION = sArr[0] + "_DICING_ALIGN_POSITION";
                mSelctedItem_DRESSING = sArr[0] + "_DRESSING";
                mSelctedItem_SPINNER = sArr[0] + "_SPINNER";
                mSelectedItme_ = sArr[0];
                lblWorkRecipe.Text = "WORK RECIPE" + ETC.CrLf + "[Select : " + mSelectedItem + "]";
            }
            catch (Exception err) { MessageBox.Show("WORK RECIP 속성 변경 에러 (listView1_SelectedIndexChanged) " + err.ToString()); }
        }

        public bool Get_SomeWorkGroup(string NewGroupName)
        {
            string[] s = Directory.GetDirectories(PATH_.GROUP);
            for (int i = 0; i <= s.Length - 1; i++)
            {
                string[] sArr = s[i].Split('\\');
                int gNum = sArr.Length - 1;
                if (NewGroupName == sArr[gNum]) return false;
            }
            return true;
        } //동일한 GROUP 이름 있는지 확인
        public bool Get_SomeWorkRecipe(string recipe, string NewRecipeName)
        {
            string[] s = Directory.GetFiles(PATH_.GROUP + recipe);
            for (int i = 0; i <= s.Length - 1; i++)
            {
                string[] sArr = s[i].Split('\\');
                int iARR = sArr.Length - 1;
                string sTemp = sArr[iARR].Replace(".job", "");
                if (NewRecipeName == sTemp) return false;
            }
            return true;
        } //동일한 JOB 이름 있는지 확인
        private void swDEVICE_CLICK(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            if (ctlSender.Name == "btnNewMake")
            {
                try
                {
                    if (string.IsNullOrEmpty(textBox1.Text))
                    {
                        string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "공백은 허용하지 않습니다 !" : "Space Not";
                        MessageBox.Show(sLmsg);
                        return;
                    }
                    string NewName = textBox1.Text;
                    if (mfrmindex == 0)
                    {
                        if (mSubItem == "" || mSubItem == null)
                        {
                            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "WORK GROUP 리스트를 먼저 선택하셔야 합니다 !" : "WORK GROUP List Select !";
                            MessageBox.Show(sLmsg);
                            textBox1.Text = "";
                            groupBox1.Visible = false;
                            return;
                        }
                        if (!Get_SomeWorkRecipe(mSubItem, NewName))
                        {
                            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "동일한 잡파일명이 있습니다." : "Same Job Name Err!";
                            MessageBox.Show(sLmsg);
                            textBox1.Text = "";
                            return;
                        }

                        if (DATA_.sJobName == "" || DATA_.sJobName == null)
                        {
                            DATA_.sCurrJobName = PATH_.GROUP + mSubItem + "\\" + NewName + ".job";
                            FileWR_.WR_NewJobFile();
                            FILE_.WR_File(PATH_.CurrJOB, DATA_.sCurrJobName, false);
                        } //잡파일 오픈 안되어 있음.
                        else
                        {
                            //모델 파라메타
                            string fn = DATA_.sCurrJobName;
                            string newfn = PATH_.GROUP + mSubItem + "\\" + NewName + ".job";
                            File.Copy(fn, newfn);

                            //공정 파라메타
                            File.Copy(PATH_.DEVICE + DATA_.sGroupName + "\\" + DATA_.sJobName + "_BLADE.TXT", PATH_.DEVICE + mSubItem + "\\" + NewName + "_BLADE.TXT");
                            File.Copy(PATH_.DEVICE + DATA_.sGroupName + "\\" + DATA_.sJobName + "_DICING.TXT", PATH_.DEVICE + mSubItem + "\\" + NewName + "_DICING.TXT");
                            File.Copy(PATH_.DEVICE + DATA_.sGroupName + "\\" + DATA_.sJobName + "_DRESSING.TXT", PATH_.DEVICE + mSubItem + "\\" + NewName + "_DRESSING.TXT");
                            File.Copy(PATH_.DEVICE + DATA_.sGroupName + "\\" + DATA_.sJobName + "_SPINNER.TXT", PATH_.DEVICE + mSubItem + "\\" + NewName + "_SPINNER.TXT");
                            File.Copy(PATH_.DEVICE + DATA_.sGroupName + "\\" + DATA_.sJobName + "_DICING_ALIGN_POSITION.TXT", PATH_.DEVICE + mSubItem + "\\" + NewName + "_DICING_ALIGN_POSITION.TXT");  //MASTER  

                            //비전 파라메타
                            fn = DATA_.sGroupName + "_" + DATA_.sJobName;
                            newfn = NewName;
                            Set_RecipeCopy(newfn, PATH_.VISION);  //폴더복사        
                            //비전 매칭 파라메타 - 
                            //File.Copy(mVar.pathVieion + mStr.var[mStr.msGroupName] + "\\" + mStr.var[mStr.msJobName] + "_SPINDLE1_MATCH.bmp", mVar.pathRecipe + mSubItem + "\\" + NewName + "_SPINDLE1_MATCH.bmp");
                            //File.Copy(mVar.pathVieion + mStr.var[mStr.msGroupName] + "\\" + mStr.var[mStr.msJobName] + "_SPINDLE2_MATCH.bmp", mVar.pathRecipe + mSubItem + "\\" + NewName + "_SPINDLE2_MATCH.bmp");
                            //File.Copy(mVar.pathVieion + mStr.var[mStr.msGroupName] + "\\" + mStr.var[mStr.msJobName] + "_MAPPING_MATCH.bmp", mVar.pathRecipe + mSubItem + "\\" + NewName + "_MAPPING_MATCH.bmp");
                        }
                        Get_WorkRecipe(mSubItem);
                        string sLmsg1 = DATA_.MCLanguage == (int)eLanguage.Korea ? "신규 디바이스 파일 추가 완료함" : "MAKE NEW DEVICE FILE !";
                        MessageBox.Show(sLmsg1);
                        LogWR_.SaveChangeData("MAKE NEW DEVICE FILE -> GROUP FOLDER = " + mSubItem + " / DEVICE FILE", "", NewName, false);
                    } //make recipe !
                    else
                    {
                        if (!Get_SomeWorkGroup(NewName))
                        {
                            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "동일한 GROUP명이 있습니다." : "Same GROUP Name Err!";
                            MessageBox.Show(sLmsg);
                            textBox1.Text = "";
                            return;
                        }
                        Directory.CreateDirectory(PATH_.GROUP + NewName);
                        Directory.CreateDirectory(PATH_.DEVICE + NewName);
                        Directory.CreateDirectory(PATH_.VISION + NewName);
                        Get_WorkGroup();
                        LogWR_.SaveLogOperate("[DEVICE] MAKE NEW DEVICE GROUP FOLDER -> " + NewName, "SET");
                        LogWR_.SaveChangeData("MKE NEW GROUP FOLDER", "", NewName, false);
                        string sLmsg1 = DATA_.MCLanguage == (int)eLanguage.Korea ? "신규 그룹 폴더 추가 완료함" : "MKE NEW GROUP FOLDER";
                        MessageBox.Show(sLmsg1);
                    } //make group !
                    groupBox1.Visible = false;
                }
                catch (Exception er) { MessageBox.Show(er.Message); }
            }
            else if (ctlSender.Name == "btnOPEN") {
                try {
                    if (listView1.SelectedIndices.Count <= 0) return;

                    string SelectGroup = mSubItem.Trim();
                    string SelectRecipe = mSelectedItem.Substring(0, mSelectedItem.Length - 4);
                    string ComparisonRecipe = SelectGroup + "/" + SelectRecipe;

                    string OldGroupName = DATA_.sGroupName;
                    string OldCurrJobName = DATA_.sCurrJobName;
                    string OldJobName = DATA_.sJobName;
                    string ComparisonOldRecipe = OldGroupName + "/" + OldJobName;

                    if (ComparisonOldRecipe == ComparisonRecipe) return; //동일한 잡.
                    DATA_.sCurrJobName = PATH_.GROUP + mSubItem.Trim() + "\\" + mSelectedItem.Trim();
                    DATA_.sCurrProcessName = PATH_.DEVICE + mSubItem.Trim() + "\\" + SelectRecipe;

                    Get_RecipeChange();
                    Refresh_InfoDicingRecipe(iChannel);

                    DEF.AddMessage(T.Op, "DEVCIE Job Changed (" + ComparisonOldRecipe + " -> " + ComparisonRecipe + ")");
                    LogWR_.SaveLogOperate("[DEVICE] OPEN JOB -> " + DATA_.sCurrJobName, "SET");
                    LogWR_.SaveChangeData("RECIPE CHANGE (DEVICE)", ComparisonOldRecipe, DATA_.sCurrJobName);
                    if (CMC.Is[CMC.UesRecipeChageHairlineChecking] == (int)eUSE.Use) {
                        CBit.Is[CBit.ChkSt1_Sp1CamHirLine] = false;
                        CBit.Is[CBit.ChkSt2_Sp1CamHirLine] = false;
                        CBit.Is[CBit.ChkSt1_Sp2CamHirLine] = false;
                        CBit.Is[CBit.ChkSt2_Sp2CamHirLine] = false;
                    }
                    F.Auto.GetPreAlignTrainImage();

                    FileWR_.PathUseBladeCycleData();
                    FileWR_.ReadUseBladeCycleData();
                    IniBladeText();
                    if (CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use) {
                        string rtnmessage = "";
                        if (!DEF.GetBladeUseCycle(ref rtnmessage)) {
                            CW.View(T.Manual, CW.BladeUseCycleCheckFail, "Recipe and blade use cycle parameter do not match !" + ETC.NewLine + rtnmessage);
                        }
                    } //블레이드 사용 주기로 판단한다면....
                    GetSpinnnerData(); //현재 등록 되어 있는 클리너 조건 디스플레이
                    DEF.PreAlignStandardRoi();
                    LogWR_.MachineRecipe();
                    LogWR_.GetBladeThickness();
                    MessageBox.Show("Device Change Complete");
                }
                catch (Exception ErrMSG) { MessageBox.Show(ErrMSG.ToString()); }
            }
            else if (ctlSender.Name == "btnDEL")
            {
                try
                {
                    string s = DATA_.sCurrJobName;
                    string[] sArr = s.Split('\\');
                    string mCheckGroup = sArr[0];
                    string mCheckLastRecipe = sArr[8];
                    string mGroup = mSubItem;
                    string mRecipe = mSelectedItem;

                    if (mCheckLastRecipe == mRecipe)
                    {
                        MessageBox.Show("OPen DEVICE Not Del!");
                        return;
                    }
                    if (mCheckGroup == mGroup && (mRecipe == "" || mRecipe == null))
                    {
                        MessageBox.Show("OPen GROUP Not Del!");
                        return;
                    }
                    if (mSelectedItem == null || mSelectedItem == "")
                    {
                        if (DialogResult.OK == MessageBox.Show(mGroup + " Group Folder Delete ?", "Select", MessageBoxButtons.OKCancel))
                        {
                            //삭제 전 D: 백업? 
                            Directory.Delete(PATH_.GROUP + mSubItem, true);
                            Directory.Delete(PATH_.DEVICE + mSubItem, true);
                            Directory.Delete(PATH_.VISION + mSubItem, true);
                            DeleteFolder = true;
                            LogWR_.SaveLogOperate("[DEVICE] DELL DEVICE GROUP FOLDER -> " + mSubItem, "SET");
                            LogWR_.SaveChangeData("DELL DEVICE GROUP FOLDER", "", mSubItem, false);
                            mSubItem = "";
                            MessageBox.Show("DELL DEVICE GROUP FOLDER !");
                        }
                    } //폴더 삭제
                    else
                    {
                        //삭제 전 D: 백업?
                        if (DialogResult.OK == MessageBox.Show(mRecipe + " Device Delete ?", "Select", MessageBoxButtons.OKCancel))
                        {
                            //Device 폴더
                            File.Delete(PATH_.GROUP + mSubItem + "\\" + mSelectedItem);
                            //Group 폴더
                            File.Delete(PATH_.DEVICE + mSubItem + "\\" + mSelctedItem_BLADE + ".TXT");
                            File.Delete(PATH_.DEVICE + mSubItem + "\\" + mSelctedItem_DICING + ".TXT");
                            File.Delete(PATH_.DEVICE + mSubItem + "\\" + mSelectedItem_DICING_ALIGN_POSITION + ".TXT");
                            File.Delete(PATH_.DEVICE + mSubItem + "\\" + mSelctedItem_DRESSING + ".TXT");
                            File.Delete(PATH_.DEVICE + mSubItem + "\\" + mSelctedItem_SPINNER + ".TXT");
                            //Vision 폴더
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "00.jpg");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "00.ncm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "00.shm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "01.jpg");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "01.ncm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "01.shm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "10.jpg");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "10.ncm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "10.shm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "11.jpg");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "11.ncm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "11.shm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "20.jpg");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "20.ncm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "20.shm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "21.jpg");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "21.ncm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "21.shm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "30.jpg");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "30.ncm");
                            File.Delete(PATH_.VISION + mSubItem + "\\" + mSelectedItme_ + "30.shm");

                            string[] strArray = mSelectedItem.Split('.');
                            if (Directory.Exists(PATH_.VISION + mGroup + "_" + strArray[0]))
                                Directory.Delete(PATH_.VISION + mGroup + "_" + strArray[0], true);
                            LogWR_.SaveLogOperate("[DEVICE] DELL DEVICE JOB FILE -> " + mSelectedItem, "SET");
                            LogWR_.SaveChangeData("DELL DEVICE JOB FILE", "", mSelectedItem, false);
                            mSelectedItem = "";
                            MessageBox.Show("DELL DEVICE JOB !");
                        }
                    } //디바이스 삭제 
                    Get_WorkRecipe(mSubItem);
                    DeleteFolder = false;
                }
                catch (Exception err) { MessageBox.Show(err.ToString()); }
            }
            else if (ctlSender.Name == "btnNEWFOLDER") { FRAME_SET(1, "NEW GROUP"); }
            else if (ctlSender.Name == "btnSaveAs") { FRAME_SET(0, "NEW RECIPE"); }
            else if (ctlSender.Name == "btnNewReturn") { groupBox1.Visible = false; }
        }

        public void Get_RecipeChange()
        {
            if (DATA_.eMCStatus == Object.eMachineStatus.AUTO) return;
            //recipe open !
            CBASIC.ResetSawingCount();
            FileWR_.GetDicingTotalCount();
            FILE_.WR_File(PATH_.CurrJOB, DATA_.sCurrJobName, false);

            SUBFRM_.gMTPosTechingData.Hide();
            SUBFRM_.gMTPosTechingData.tmrMTPositionTeachingData.Enabled = false;

            if (!FileWR_.CHK_JOB_FILE()) { DATA_.bJobMiss = true; }
            else
            {
                FileWR_.LD_JOB_FILE();
                //비전 파일 읽기.
            } // 파라메타 읽기.
            IniBladeText();
            IniSpinnerText();
            IniDessingText();
            Refresh_SkipGrid();
            Refresh_InfoGrid();
            DeviceDataView();
            READ_WARPAGE();
            ReadBarInfo();

        }
        private bool Set_RecipeCopy(string name_New, string nPath)
        {
            try
            {
                string PathName;
                int Camnumber;
                string NewName;
                for (int j = 0; j < (int)eCAM.MappingLow + 1; j++)
                {
                    for (int i = 0; i < DICING_.cntCh; i++)
                    {
                        Camnumber = j;
                        PathName = nPath + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + i.ToString() + ".jpg";
                        NewName = nPath + mSubItem + "\\" + name_New + Camnumber.ToString() + i.ToString() + ".jpg";
                        if (File.Exists(PathName))
                        {
                            File.Copy(PathName, NewName);
                        }
                        PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + i.ToString() + ".ncm";
                        NewName = nPath + "\\" + mSubItem + "\\" + name_New + Camnumber.ToString() + i.ToString() + ".ncm";
                        if (File.Exists(PathName))
                        {
                            File.Copy(PathName, NewName);
                        }
                        PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + i.ToString() + ".shm";
                        NewName = nPath + "\\" + mSubItem + "\\" + name_New + Camnumber.ToString() + i.ToString() + ".shm";
                        if (File.Exists(PathName))
                        {
                            File.Copy(PathName, NewName);
                        }
                    }
                }
                return true;
            }
            catch (Exception err)
            {
                MessageBox.Show(err.ToString());
                return false;
            }
        }// 파일 폴더 복사

        public bool Set_MappingCopy(int ch) {
            try {
                //  string nPath = mVar.pathData +  "Vision";
                string PathName;
                int Camnumber;
                string NewName;

                Camnumber = (int)eCAM.Mapping;
                PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".jpg";
                Camnumber = (int)eCAM.Spindle1;
                NewName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".jpg";
                if (File.Exists(NewName)) File.Delete(NewName);
                if (File.Exists(PathName)) File.Copy(PathName, NewName);

                Camnumber = (int)eCAM.Mapping;
                PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".ncm";
                Camnumber = (int)eCAM.Spindle1;
                NewName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".ncm";
                if (File.Exists(NewName)) File.Delete(NewName);
                if (File.Exists(PathName)) File.Copy(PathName, NewName);

                Camnumber = (int)eCAM.Mapping;
                PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".shm";
                Camnumber = (int)eCAM.Spindle1;
                NewName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".shm";
                if (File.Exists(NewName)) File.Delete(NewName);
                if (File.Exists(PathName)) File.Copy(PathName, NewName);

                Camnumber = (int)eCAM.Mapping;
                PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".jpg";
                Camnumber = (int)eCAM.Spindle2;
                NewName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".jpg";
                if (File.Exists(NewName)) File.Delete(NewName);
                if (File.Exists(PathName)) File.Copy(PathName, NewName);

                Camnumber = (int)eCAM.Mapping;
                PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".ncm";
                Camnumber = (int)eCAM.Spindle2;
                NewName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".ncm";
                if (File.Exists(NewName)) File.Delete(NewName);
                if (File.Exists(PathName)) File.Copy(PathName, NewName);

                Camnumber = (int)eCAM.Mapping;
                PathName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".shm";
                Camnumber = (int)eCAM.Spindle2;
                NewName = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName + Camnumber.ToString() + ch.ToString() + ".shm";
                if (File.Exists(NewName)) File.Delete(NewName);
                if (File.Exists(PathName)) File.Copy(PathName, NewName);
                return true;
            }
            catch (Exception err) {
                MessageBox.Show(err.ToString());
                return false;
            }
        }// 파일 폴더 복사

        private void btnLanguage_Click(object sender, EventArgs e)
        {
            int iSelect = cbxLanguage.SelectedIndex;
            int OldState = DATA_.MCLanguage;
            DATA_.MCLanguage = iSelect;
            FileWR_.SAVE_LANGUAGE();
            if (OldState != iSelect)
            {
                FileWR_.Read_InputLabel();
                FileWR_.Read_OutputLabel();
                FileWR_.Read_MachineParaLabel();
                FileWR_.Read_ModelParaLabel();
                FileWR_.Read_MotorLabel();
                FileWR_.Read_PostionLabel();
                FileWR_.Read_ErrorLabel();
                FileWR_.Read_InterlockErrorLabel();

                LogWR_.SaveChangeData("LANGUAGE CHANGE", OldState.ToString(), iSelect.ToString());
            }
        }
        public void DeviceDataView()
        {
            cbxLanguage.SelectedIndex = DATA_.MCLanguage;
            lbSTANDARD_SPINDLE_RPM.Text = CMC.Is[CMC.StandardRPM].ToString();
            lbFILM_THICKNESS.Text = CMD.Is[CMD.FileThickness].ToString();
            lbPRODUCT_THICKNESS.Text = CMD.Is[CMD.ProductThickness].ToString();
            CHK_SELECT_BAR_INFO.Checked = CMD.Is[CHK_SELECT_BAR_INFO.TabIndex] == 1 ? true : false;

            cbxCONTACK_MODE.SelectedIndex = (int)CMD.Is[CMD.ProcessContackMode];
            cbxCONTACK_SELECT.SelectedIndex = (int)CMD.Is[CMD.ProcessContackCondition];
            lbZ1_CUTTING_LENGTH.Text = CMD.Is[CMD.ProcessContackZ1Length].ToString();
            lbZ1_CUTTING_COUNT.Text = CMD.Is[CMD.ProcessContackZ1Count].ToString();
            lbZ2_CUTTING_LENGTH.Text = CMD.Is[CMD.ProcessContackZ2Length].ToString();
            lbZ2_CUTTING_COUNT.Text = CMD.Is[CMD.ProcessContackZ2Count].ToString();

            CHK_AutoManualBladeDownPitch.Checked = CMD.Is[CHK_AutoManualBladeDownPitch.TabIndex] == 1 ? true : false; //CMD.AutoManualBladeDownPitch;
            ChkCenterIndexOffset.Checked = CMD.Is[CMD.UseCneterIndexOffset] == 1 ? true : false;
            ChkCenterIndexOffsetData.Checked = CMD.Is[CMD.UseCenterIndexOffsetData] == 1 ? true : false;

            cbMMICOLOR.SelectedIndex = (int)CMC.Is[CMC.MMI_RunColor];
            cbMMI_IDLE_COLOR.SelectedIndex = (int)CMC.Is[CMC.MMI_IdleColor];
            cbMMI_ERROR_COLOR.SelectedIndex = (int)CMC.Is[CMC.MMI_ErrColor];

            CHK_MOVING_ERR_ONE_MORE_CHECK.Checked = CMC.Is[CMC.UseMovingErrorOneMoreCheck] == 1 ? true : false;
        }

        public void READ_WARPAGE()
        {
            for (int i = 0; i < Warpage.Length; i++)
            {
                Warpage[i].Text = CMC.Is[CMC.Warpage[i]].ToString();
            }
            ChkWarpage0.Checked = CMD.Is[ChkWarpage0.TabIndex] == 1 ? true : false;
            ChkWarpage1.Checked = CMD.Is[ChkWarpage1.TabIndex] == 1 ? true : false;
            ChkWarpage2.Checked = CMD.Is[ChkWarpage2.TabIndex] == 1 ? true : false;
            ChkWarpage3.Checked = CMC.Is[ChkWarpage3.TabIndex] == 1 ? true : false;

            lblWarpage5.Text = CMD.Is[lblWarpage5.TabIndex].ToString();
            lblWarpage6.Text = CMD.Is[lblWarpage6.TabIndex].ToString();

            lblWarpage9.Text = CMD.Is[lblWarpage9.TabIndex].ToString();
            lblWarpage10.Text = CMD.Is[lblWarpage10.TabIndex].ToString();
        }

        public void ReadBarInfo() {
            lbSmallBar_X.Text = DATA_.SmallBarX.ToString();
            lbSmallBar_Y.Text = DATA_.SmallBarY.ToString();
            lbLargeBar_X.Text = DATA_.LargeBarX.ToString();
            lbLargeBar_Y.Text = DATA_.LargeBarY.ToString();
        }
        #endregion "디바이스 데이터"

        #region "DEVICE TAB SELECT"
        void RESET_SCREEN()
        {
            for (int i = 0; i < 6; i++)
            {
                if (Controls.Find("swDevice_" + i.ToString(), true).FirstOrDefault() is Button nBtn) nBtn.BackColor = Color.DimGray;
            }
        }
        void SCREEN_VIEW(int nPage)
        {
            RESET_SCREEN();
            if (Controls.Find("swDevice_" + nPage.ToString(), true).FirstOrDefault() is Button nBtn) nBtn.BackColor = Color.Green;
            tcDevicePage.SelectedIndex = nPage;
        }
        private void SCREEN_CHAGE(object sender, EventArgs e)
        {
            BTN = sender as Button;
            DEF.DevicePage = Convert.ToInt32(BTN.Tag);
            SCREEN_VIEW(DEF.DevicePage);
        }
        #endregion "DEVICE TAB SELECT"

        private void btnSAVE_Click(object sender, EventArgs e)
        {
            if (DATA_.eLoginLevel == eLogLevel.OP || DATA_.eMCStatus == eMachineStatus.AUTO) return;

            DATA_.iMANUAL.dRESULT = double.Parse(lbSTANDARD_SPINDLE_RPM.Text);
            Iverter.InterlockRPM(ref DATA_.iMANUAL.dRESULT);
            FileWR_.WR_MCPara(CMC.StandardRPM, DATA_.iMANUAL.dRESULT);
            Iverter.mRefPRM[(int)eSpindle.Sp1] = CMC.Is[CMC.StandardRPM];
            Iverter.mRefPRM[(int)eSpindle.Sp2] = CMC.Is[CMC.StandardRPM];
            FileWR_.WR_MDLPara(CMD.FileThickness, Convert.ToDouble(lbFILM_THICKNESS.Text));
            FileWR_.WR_MDLPara(CMD.ProductThickness, Convert.ToDouble(lbPRODUCT_THICKNESS.Text));
            FileWR_.WR_MDLPara(CHK_SELECT_BAR_INFO.TabIndex, CHK_SELECT_BAR_INFO.Checked ? 1 : 0);
            FileWR_.WR_MDLPara(CMD.ProcessContackMode, cbxCONTACK_MODE.SelectedIndex);
            FileWR_.WR_MDLPara(CMD.ProcessContackCondition, cbxCONTACK_SELECT.SelectedIndex);
            FileWR_.WR_MDLPara(CMD.ProcessContackZ1Length, Convert.ToDouble(lbZ1_CUTTING_LENGTH.Text));
            FileWR_.WR_MDLPara(CMD.ProcessContackZ1Count, Convert.ToDouble(lbZ1_CUTTING_COUNT.Text));
            FileWR_.WR_MDLPara(CMD.ProcessContackZ2Length, Convert.ToDouble(lbZ2_CUTTING_LENGTH.Text));
            FileWR_.WR_MDLPara(CMD.ProcessContackZ2Count, Convert.ToDouble(lbZ2_CUTTING_COUNT.Text));

            FileWR_.WR_MCPara(CMC.MMI_RunColor, cbMMICOLOR.SelectedIndex);
            FileWR_.WR_MCPara(CMC.MMI_IdleColor, cbMMI_IDLE_COLOR.SelectedIndex);
            FileWR_.WR_MCPara(CMC.MMI_ErrColor, cbMMI_ERROR_COLOR.SelectedIndex);

            FileWR_.WR_MCPara(CMC.UseMovingErrorOneMoreCheck, CHK_MOVING_ERR_ONE_MORE_CHECK.Checked ? 1 : 0);
            
            double dSX, dSY, dLX, dLY;
            try {
                dSX = double.Parse(lbSmallBar_X.Text);
                dSY = double.Parse(lbSmallBar_Y.Text);
                dLX = double.Parse(lbLargeBar_X.Text);
                dLY = double.Parse(lbLargeBar_Y.Text);
                FileWR_.SAVE_BAR_SIZE(dSX, dSY, dLX, dLY);
                FileWR_.LOAD_BAR_SIZE();
            }
            catch {
                lbSmallBar_X.Text = DATA_.SmallBarX.ToString();
                lbSmallBar_Y.Text = DATA_.SmallBarY.ToString();
                lbLargeBar_X.Text = DATA_.LargeBarX.ToString();
                lbLargeBar_Y.Text = DATA_.LargeBarY.ToString();
            }

            DEF.PreAlignStandardRoi();
            DeviceDataView();
            ReadBarInfo();
            C.LDPicker.GetPreAlignSearchRoi(); // pre-align 때문에 소형바, 확대바 search roi 값 가져옴!!
            MessageBox.Show("Save Device Data");
        }
        private void btnSAVE1_Click(object sender, EventArgs e)
        {
            if (DATA_.eLoginLevel == eLogLevel.OP) return;
            for (int i = 0; i < Warpage.Length; i++)
            {
                FileWR_.WR_MCPara(Warpage[i].TabIndex, double.Parse(Warpage[i].Text));
            }
            FileWR_.WR_MDLPara(ChkWarpage0.TabIndex, ChkWarpage0.Checked ? 1 : 0);
            FileWR_.WR_MDLPara(ChkWarpage1.TabIndex, ChkWarpage1.Checked ? 1 : 0);
            FileWR_.WR_MDLPara(ChkWarpage2.TabIndex, ChkWarpage2.Checked ? 1 : 0);
            FileWR_.WR_MCPara(ChkWarpage3.TabIndex, ChkWarpage3.Checked ? 1 : 0);
            FileWR_.WR_MDLPara(lblWarpage5.TabIndex, int.Parse(lblWarpage5.Text));
            FileWR_.WR_MDLPara(lblWarpage6.TabIndex, int.Parse(lblWarpage6.Text));
            FileWR_.WR_MDLPara(lblWarpage9.TabIndex, int.Parse(lblWarpage9.Text));
            FileWR_.WR_MDLPara(lblWarpage10.TabIndex, int.Parse(lblWarpage10.Text));
            MessageBox.Show("Save Device Data");
        }

        public void Reset_SelectGrid()
        {
            gridBladeList.ClearSelection();
            DBV_BladeDetail.ClearSelection();
            DBVModifyBarTickness.ClearSelection();
            gridDESSING.ClearSelection();
            gridDressingList.ClearSelection();
            gridSpinnerList.ClearSelection();
            grdStandardDicingSetting.ClearSelection();

            BLADE_.Select.Spec = "";
            BLADE_.SelectUseCycle.Model = "";
            BLADE_.SelectUseCycle.BladeOD = 0;
            BLADE_.SelectUseCycle.FlangeOD = 0;
            for (int n = 0; n < BLADE_.SelectUseCycle.BarThickness.Length; n++)
            {
                BLADE_.SelectUseCycle.BarThickness[n] = 0;
            }

            SPINNER_.Select.ID = "";
            DRESSING_.Select.ID = "";

            DGV_SKIP_GROUP.ClearSelection();
        }
        public void Refresh_InfoGrid()
        {
            try
            {
                gridBladeList.Rows.Clear();
                gridBladeList.RowCount = BLADE_.CntList;
                for (int i = 0; i < BLADE_.CntList; i++)
                {
                    gridBladeList.Rows[i].Cells[0].Value = BLADE_.List[i].Spec;
                    gridBladeList.Rows[i].Cells[1].Value = BLADE_.List[i].Type == 0 ? "HUB" : "HUBLESS";
                    gridBladeList.Rows[i].Cells[2].Value = BLADE_.List[i].OD.ToString();
                    gridBladeList.Rows[i].Cells[3].Value = BLADE_.List[i].Thickness.ToString();
                    gridBladeList.Rows[i].Cells[4].Value = BLADE_.List[i].TotalCount.ToString();
                    gridBladeList.Rows[i].Cells[5].Value = BLADE_.List[i].TotalLength.ToString();
                    gridBladeList.Rows[i].Cells[6].Value = BLADE_.List[i].Exposure.ToString();
                }

                for (int i = 0; i < 2; i++)
                {
                    if (BLADE_.Data[i].Spec == "" || BLADE_.Data[i].Spec == null)
                    {
                        grdCurrentBlade.Rows[i].Cells[0].Value = "SPINDLE " + (i + 1).ToString();
                        grdCurrentBlade.Rows[i].Cells[1].Value = "NOT SELECT";
                        grdCurrentBlade.Rows[i].Cells[2].Value = "-";
                        grdCurrentBlade.Rows[i].Cells[3].Value = "-";
                        grdCurrentBlade.Rows[i].Cells[4].Value = "-";
                        grdCurrentBlade.Rows[i].Cells[5].Value = "-";
                        grdCurrentBlade.Rows[i].Cells[6].Value = "-";
                        grdCurrentBlade.Rows[i].Cells[7].Value = "-";
                    }
                    else
                    {
                        grdCurrentBlade.Rows[i].Cells[0].Value = "SPINDLE " + (i + 1).ToString();
                        grdCurrentBlade.Rows[i].Cells[1].Value = BLADE_.Data[i].Spec;
                        grdCurrentBlade.Rows[i].Cells[2].Value = BLADE_.Data[i].OD.ToString();
                        grdCurrentBlade.Rows[i].Cells[3].Value = BLADE_.Data[i].Thickness.ToString();
                        grdCurrentBlade.Rows[i].Cells[4].Value = BLADE_.Data[i].TotalCount.ToString();
                        grdCurrentBlade.Rows[i].Cells[5].Value = BLADE_.Data[i].TotalLength.ToString();
                        grdCurrentBlade.Rows[i].Cells[6].Value = BLADE_.Data[i].Exposure.ToString();
                        grdCurrentBlade.Rows[i].Cells[7].Value = BLADE_.Data[i].Barcode;
                    }
                }
            }
            catch (Exception exp) { MessageBox.Show("Blade Data Load Fail " + exp.ToString()); }
            try
            {
                for (int i = 0; i < BLADE_.CntUseCycleAllList; i++)
                {
                    DBV_BladeDetail[0, i].Value = BLADE_.AllUseCycle[i].Model;
                    DBV_BladeDetail[1, i].Value = BLADE_.AllUseCycle[i].BladeOD;
                    DBV_BladeDetail[2, i].Value = BLADE_.AllUseCycle[i].FlangeOD;
                    for (int y = 0; y < BLADE_.CntBarThickness; y++)
                    {
                        DBV_BladeDetail[3 + y, i].Value = BLADE_.AllUseCycle[i].BarThickness[y];
                    }
                }
                DBV_BladeDetail.AllowUserToResizeColumns = false;
                DBV_BladeDetail.RowTemplate.Height = 40; //47      
                DBV_BladeDetail.ClearSelection();

                DBVModifyBladeTitle.Rows.Clear();
                DBVModifyBladeTitle.RowCount = 1;
                DBVModifyBladeTitle.AllowUserToResizeColumns = false;
                for (int n = 0; n < 3; n++)
                {
                    DBVModifyBladeTitle.Columns[n].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; //제목 정렬
                    DBVModifyBladeTitle.Columns[n].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //내용 정렬
                    DBVModifyBladeTitle.Columns[n].SortMode = DataGridViewColumnSortMode.NotSortable; //컬럼 정렬
                    DBVModifyBladeTitle.Columns[n].Resizable = DataGridViewTriState.False;
                }
                DBVModifyBladeTitle.AllowUserToResizeColumns = false;
                DBVModifyBladeTitle.RowTemplate.Height = 40;
                DBVModifyBladeTitle.ClearSelection();

                DBVModifyBarTickness.Rows.Clear();
                DBVModifyBarTickness.RowCount = 1;
                DBVModifyBarTickness.AllowUserToResizeColumns = false;
                if (BLADE_.BladeUseCycleTitle.Length - 3 > 1)
                {
                    DBVModifyBarTickness.ColumnCount = BLADE_.BladeUseCycleTitle.Length - 3;
                    for (int i = 0; i < DBVModifyBarTickness.ColumnCount; i++)
                    {
                        DBVModifyBarTickness.Columns[i].Width = 63;

                        DBVModifyBarTickness.Columns[i].HeaderText = BLADE_.BladeUseCycleTitle[i + 3]; //열 제목!
                        DBVModifyBarTickness.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; //제목 정렬
                        DBVModifyBarTickness.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //내용 정렬
                        DBVModifyBarTickness.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable; //컬럼 정렬
                        DBVModifyBarTickness.Columns[i].Resizable = DataGridViewTriState.False;
                    }
                }
                DBVModifyBarTickness.AllowUserToResizeColumns = false;
                DBVModifyBarTickness.RowTemplate.Height = 40;
                DBVModifyBarTickness.ClearSelection();
            }
            catch (Exception exp) { MessageBox.Show("Blade Use Cycle Data Load Fail " + exp.ToString()); }

            try
            {
                gridSpinnerList.Rows.Clear();
                gridSpinnerList.RowCount = SPINNER_.CntList;
                for (int i = 0; i < SPINNER_.CntList; i++)
                {
                    gridSpinnerList.Rows[i].Cells[0].Value = SPINNER_.List[i].ID;
                    gridSpinnerList.Rows[i].Cells[1].Value = SPINNER_.List[i].Total;
                }
                if (SPINNER_.Data.ID == "" || SPINNER_.Data.ID == null)
                {
                    lblCURRENT_SPINNER_ID.Text = "NULL";
                    lblCURRENT_SPINNER_TOTAL.Text = "NULL";
                }
                else
                {
                    lblCURRENT_SPINNER_ID.Text = SPINNER_.Data.ID;
                    lblCURRENT_SPINNER_TOTAL.Text = SPINNER_.Data.Total.ToString();
                }
            }
            catch (Exception exp) { MessageBox.Show("Cleaner Data Load Fail " + exp.ToString()); }
            try
            {
                gridDressingList.Rows.Clear();
                gridDressingList.RowCount = DRESSING_.CntList;
                for (int i = 0; i < DRESSING_.CntList; i++)
                {
                    gridDressingList.Rows[i].Cells[0].Value = DRESSING_.List[i].ID;
                    gridDressingList.Rows[i].Cells[1].Value = DRESSING_.List[i].Total.ToString();
                }
                gridDESSING.Rows.Clear();
                gridDESSING.RowCount = 10;
                for (int i = 0; i < gridDESSING.RowCount; i++)
                {
                    gridDESSING.Rows[i].Cells[0].Value = (i + 1).ToString();
                    gridDESSING.Rows[i].Cells[3].Value = (i + 11).ToString();
                }
                if (DRESSING_.Data.ID == "" || DRESSING_.Data.ID == null)
                {
                    lblCURRENT_DRESSING_ID.Text = "NULL";
                    lblCURRENT_DRESSING_TOTAL.Text = "NULL";
                }
                else
                {
                    lblCURRENT_DRESSING_ID.Text = DRESSING_.Data.ID;
                    if (DRESSING_.Data.Total > 20)
                    {
                        UTIL_.DELAY(10);
                    }
                    lblCURRENT_DRESSING_TOTAL.Text = DRESSING_.Data.Total.ToString();
                }
            }
            catch (Exception exp) { MessageBox.Show("Dressing Data Load Fail " + exp.ToString()); }
            try
            {
                grdStandardDicingSetting.Rows.Clear();
                grdStandardDicingSetting.RowCount = 2;
                for (int i = 0; i < 2; i++)
                {
                    grdStandardDicingSetting.Rows[i].Cells[0].Value = "SPINDEL Z" + (i + 1);
                    grdStandardDicingSetting.Rows[i].Cells[1].Value = CMD.Is[CMD.RpmZ1 + i];
                    grdStandardDicingSetting.Rows[i].Cells[2].Value = CMD.Is[CMD.DepthZ1 + i];
                    grdStandardDicingSetting.Rows[i].Cells[3].Value = CMD.Is[CMD.StartMarginZ1 + i];
                    grdStandardDicingSetting.Rows[i].Cells[4].Value = CMD.Is[CMD.EndMarginZ1 + i];
                    grdStandardDicingSetting.Rows[i].Cells[5].Value = CMD.Is[CMD.WarpageDepthZ1 + i];
                }
                ChkCutTurn.Checked = CMD.Is[CMD.CutTurn] == (int)eCutTurn.Bwd ? true : false;
                LBL_Z_CUTTING_READY_PITCH.Text = CMC.Is[CMC.SpindleZDicingReadyPitch].ToString();
                LBL_Z_SPEED_OVERRIDE.Text = CMD.Is[CMD.SlowDownZSpeed].ToString();
                LBL_KERF_MEASUREMENT_SPEC.Text = CMC.Is[CMC.kerfMeasureSpec].ToString();
                LBL_WATER_DELAY.Text = CMC.Is[CMC.WaterOnDelayTime].ToString();
                lblSpec0.Text = CMC.Is[CMC.AngleSpec].ToString();
                lblSpec1.Text = CMC.Is[CMC.TrainAngleSpec].ToString();

                CBX_MAPPING_VISION_POINT.SelectedIndex = Convert.ToInt32(CMD.Is[CMD.MappingVisionPoint]);
                CBX_VISION_SP_FIRST_LINE_SEARCH.SelectedIndex = Convert.ToInt32(CMD.Is[CMD.SpCamStandardMarkSerching]);
                CBX_MAPPING_VISION_FOCUS.SelectedIndex = Convert.ToInt32(CMD.Is[CMD.MappingCamAutoFocus]);
                CBX_FIRST_Point.SelectedIndex = Convert.ToInt32(CMD.Is[CMD.FirstMarkCheck]);

                LBL_VISION_MAPPING_INDEX_M_LIMIT.Text = CMD.Is[CMD.ElasticityMinusLimit].ToString();
                LBL_VISION_MAPPING_INDEX_P_LIMIT.Text = CMD.Is[CMD.ElasticityPlusLimit].ToString();

                LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT.Text      = CMD.Is[CMD.AutoElasticityMinusLimit].ToString();
                LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT.Text      = CMD.Is[CMD.AutoElasticityPlusLimit].ToString();
                LBL_VISION_MAPPING_AUTO_INDEX_M_LIMIT_CH2.Text  = CMD.Is[CMD.AutoElasticityMinusLimitCh2].ToString();
                LBL_VISION_MAPPING_AUTO_INDEX_P_LIMIT_CH2.Text  = CMD.Is[CMD.AutoElasticityPlusLimitCh2].ToString();


                LBL_VISION_FOCUS_INDEX.Text = CMD.Is[CMD.AutoFocusIndex].ToString();
                LBL_VISION_FOCUS_STEP.Text = CMD.Is[CMD.AutoFocusStep].ToString();

                LBL_ALIGN_SHORT_MOVE_SPEED.Text = CMC.Is[CMC.VisionAlignShortMovingSpd].ToString();
                LBL_ALIGN_LONG_MOVE_SPEED.Text = CMC.Is[CMC.VisionAlignLongMovingSpd].ToString();

                lblPatternError_Count.Text = CMC.Is[CMC.PatternErrCount].ToString();
                lblPatternError_PitchX.Text = CMC.Is[CMC.PatternErrPitchX].ToString();
                lblPatternError_PitchY.Text = CMC.Is[CMC.PatternErrPitchY].ToString();
                
                lblSampleInspectionCnt.Text = CMD.Is[CMD.SampleInspectionCnt].ToString();
                lblAutoFocusGrapDelay.Text = CMC.Is[CMC.AutoFocusGrapDelay].ToString();
            }
            catch (Exception exp) { MessageBox.Show("Dicing Data Load Fail " + exp.ToString()); }
            Reset_SelectGrid();
        }

        public void Refresh_SkipGrid()
        {
            CBX_GROUP_CNT.SelectedIndex = DICING_.GroupCnt;
            CBX_CHANNEL_CNT.SelectedIndex = DICING_.ChannelCnt;

            DGV_SKIP_GROUP.Rows.Clear();
            DGV_SKIP_GROUP.RowCount = 1;
            mWidth = (DGV_SKIP_GROUP.Width - 5) / (DICING_.GroupCnt + 1);
            DGV_SKIP_GROUP.ColumnCount = DICING_.GroupCnt + 1;
            for (int i = 0; i < DICING_.GroupCnt + 1; i++)
            {
                DataGridViewColumn column = DGV_SKIP_GROUP.Columns[i];
                column.Width = Convert.ToInt16(mWidth);
                DGV_SKIP_GROUP.Rows[0].Cells[i].Value = "GROUP " + (i + 1).ToString();
                UTIL_.SetGridColor(DGV_SKIP_GROUP, 0, i, DICING_.SkipGroup[i] ? Color.Lime : Color.Red);
            }

            for (int i = 0; i < DICING_.cntCh; i++)
            {
                if (i <= DICING_.ChannelCnt) ChDicing[i].Visible = true;
                else ChDicing[i].Visible = false;
            }
        }

        public void Refresh_InfoDicingRecipe(int index)
        {
            LBL_CH_Z1_RPM.Text = DICING_.Saw[index].Z1_RPM.ToString();
            LBL_CH_Z2_RPM.Text = DICING_.Saw[index].Z2_RPM.ToString();
            LBL_CUT_SKIP_FIRST_LINE.Text = DICING_.Saw[index].SkipFirst.ToString();
            LBL_CUT_SKIP_LAST_LINE.Text = DICING_.Saw[index].SkipLast.ToString();
            ChkChannalSkip.Checked = DICING_.Saw[index].AllSkip;

            LBL_CUT_ADD_FIRST_LINE.Text = DICING_.Saw[index].AddFirst.ToString();
            LBL_CUT_ADD_LAST_LINE.Text = DICING_.Saw[index].AddLast.ToString();

            CMB_CH_PARA_MODE.SelectedIndex = DICING_.Saw[index].Mode;
            CMB_CH_PARA_DIR.SelectedIndex = DICING_.Saw[index].Dir;
            LBL_CH_PARA_SPEED.Text = DICING_.Saw[index].Speed.ToString();
            LBL_CH_PARA_CUTTING_PITCH.Text = DICING_.Saw[index].Pitch.ToString();
            LBL_CH_PARA_CUTTING_PITCH_INDEX.Text = DICING_.Saw[index].CuttingLine.ToString();
            LBL_CH_PARA_Align_Jump.Text = DICING_.Saw[index].AlingJump.ToString();
            LBL_CH_PARA_DICING_DISTANCE.Text = DICING_.Saw[index].Ditance.ToString();
            LBL_CH_PARA_TOTALCUTLINE.Text = DICING_.Saw[index].Total.ToString();
            ChkMutiCuttingMode.Checked = DICING_.Saw[index].MutiCutMode;
            LBL_CH_PARA_CUTTING_SECOND_PITCH.Text = DICING_.Saw[index].SecondCuttingPitch.ToString();
            LBL_CH_PARA_CUTTING_SECOND_PITCH_INDEX.Text = DICING_.Saw[index].SecondCuttingLine.ToString();

            LBL_INSPCTION_LINE.Text = DICING_.Saw[index].InspectionLine.ToString();
            LBL_KERF_LINE_VIEW_PITCH.Text = DICING_.Saw[index].KerfLineViewPitch.ToString();

            lbZ1_MANUAL_BLADE_COUNT.Text = DICING_.Saw[index].ManualDownIndexZ1.ToString();
            lbZ2_MANUAL_BLADE_COUNT.Text = DICING_.Saw[index].ManualDownIndexZ2.ToString();
            cbxZ1_MANUAL_BLADE_DOWN_PITCH.SelectedIndex = DICING_.Saw[index].ManualDownPitchZ1;
            cbxZ2_MANUAL_BLADE_DOWN_PITCH.SelectedIndex = DICING_.Saw[index].ManualDownPitchZ2;

            LBL_CH_Yoffset.Text = DICING_.Saw[index].YOffset1.ToString();
            LBL_CH_Yoffset2.Text = DICING_.Saw[index].YOffset2.ToString();
            LBL_CH_Y2offset.Text = DICING_.Saw[index].YIndexOffset1.ToString();
            LBL_CH_Y2offset2.Text = DICING_.Saw[index].YIndexOffset2.ToString();

            CMB_CENTER_ALIGN_COUNT.SelectedIndex = DICING_.Saw[index].CenterAlignCount;
            LBL_CENTER_ALIGN_INDEX_1.Text = DICING_.Saw[index].CenterAlignIndex[0].ToString();
            LBL_CENTER_ALIGN_INDEX_2.Text = DICING_.Saw[index].CenterAlignIndex[1].ToString();
            LBL_CENTER_ALIGN_INDEX_3.Text = DICING_.Saw[index].CenterAlignIndex[2].ToString();
            LBL_CENTER_ALIGN_INDEX_4.Text = DICING_.Saw[index].CenterAlignIndex[3].ToString();
            LBL_CENTER_ALIGN_INDEX_5.Text = DICING_.Saw[index].CenterAlignIndex[4].ToString();

            Reset_SelectGrid();
        }

        public void Refresh_CTQ() {
            string[] sLine = CMES.FDCList.Split(ETC.CrLf);
            if (sLine.Length > 0) {
                dgvCTQPARA.RowCount = FDC.DATA_FDC.Length + 1;  //sLine.Length + 1;
                for (int i = 0; i < FDC.DATA_FDC.Length/*dgvCTQPARA.RowCount*//*sLine.Length*/; i++) {
                    if (sLine.Length - 1 < i) continue;
                    sLine[i] = sLine[i].Replace("\r", "");
                    string[] sRslt = sLine[i].Split('\t');
                    if (sRslt.Length < 3) continue;
                    dgvCTQPARA[0, 1 + i].Value = sRslt[1];
                    dgvCTQPARA[1, 1 + i].Value = sRslt[2];
                    dgvCTQPARA[5, 1 + i].Value = sRslt[3];
                    dgvCTQPARA[3, 1 + i].Value = FDC.DATA_FDC[i].Value;
                }
            }
        }

        #region "블레이드 데이터"
        private void gridBladeList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mRow < 0)
            {
                Reset_SelectGrid();
                return;
            }
            InfoBladeClick = mRow;
            BLADE_.Select.Spec = gridBladeList[0, mRow].Value.ToString();
            BLADE_.Select.Type = gridBladeList[1, mRow].Value.ToString() == "HUB" ? 0 : 1;
            BLADE_.Select.OD = Convert.ToDouble(gridBladeList[2, mRow].Value);
            BLADE_.Select.Thickness = Convert.ToDouble(gridBladeList[3, mRow].Value);
            BLADE_.Select.TotalCount = (int)(Convert.ToDouble(gridBladeList[4, mRow].Value));
            BLADE_.Select.TotalLength = Convert.ToDouble(gridBladeList[5, mRow].Value);
            BLADE_.Select.Exposure = Convert.ToDouble(gridBladeList[6, mRow].Value);
        }
        private void gridBladeList_DoubleClick(object sender, EventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mRow < 0)
            {
                Reset_SelectGrid();
                return;
            }
            txtBLADE_SPEC.Text = gridBladeList.Rows[mRow].Cells[0].Value.ToString();
            cbBLADE_TYPE.SelectedIndex = gridBladeList.Rows[mRow].Cells[1].Value.ToString() == "HUB" ? 0 : 1;
            lbBLADE_OD.Text = gridBladeList.Rows[mRow].Cells[2].Value.ToString();
            lbBLADE_THICKNESS.Text = gridBladeList.Rows[mRow].Cells[3].Value.ToString();
            lbBLADE_LIFTLINES.Text = gridBladeList.Rows[mRow].Cells[4].Value.ToString();
            lbBLADE_LINELENGTH.Text = gridBladeList.Rows[mRow].Cells[5].Value.ToString();
            lbBLADE_EXPOSURE.Text = gridBladeList.Rows[mRow].Cells[6].Value.ToString();
        }
        private void swBLADE_SETTING_CLICK(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            string sLmsg;
            if (ctlSender.Name == "btnADD_BLADE")
            {
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드를 추가하시겠습니까?" : "Would you like to add blade?";
                if (!(UTIL_.PrintMassage(sLmsg, false, false))) return;
                if (!ChkNullString(txtBLADE_SPEC.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 사양을 입력 하셔야 합니다." : "Please enter blade spec.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (!ChkNullString(lbBLADE_OD.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 OD을 입력 하셔야 합니다." : "Please enter blade OD.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (!ChkNullString(lbBLADE_THICKNESS.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 두께를 입력 하셔야 합니다." : "Please enter blade thickness.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (!ChkNullString(lbBLADE_LIFTLINES.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 최대 라인 수 입력 하셔야 합니다." : "Please enter blade Life Line.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (!ChkNullString(lbBLADE_LINELENGTH.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 최대 라인 거리를 입력 하셔야 합니다." : "Please enter blade Life Length.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (!ChkNullString(lbBLADE_EXPOSURE.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 마모량을 입력 하셔야 합니다." : "Please enter blade exposure.";
                    MessageBox.Show(sLmsg);
                    return;
                }

                //22.1207 HK.PARK BLADE ADD DATA MIN/MAX INTERLOCK 추가 
                try
                {
                    double BDVALUE = double.Parse(lbBLADE_THICKNESS.Text); // 0.1/1.5
                    if (BDVALUE < 0.1) lbBLADE_THICKNESS.Text = "0.1";
                    else if (BDVALUE > 1.5) lbBLADE_THICKNESS.Text = "1.5";

                    BDVALUE = double.Parse(lbBLADE_EXPOSURE.Text); // 0.1/4
                    if (BDVALUE < 0.1) lbBLADE_EXPOSURE.Text = "0.1";
                    else if (BDVALUE > 4) lbBLADE_EXPOSURE.Text = "4";

                    BDVALUE = double.Parse(lbBLADE_LIFTLINES.Text);
                    if (BDVALUE < 0) lbBLADE_LIFTLINES.Text = "0";
                    else if (BDVALUE > 99999) lbBLADE_LIFTLINES.Text = "99999";

                    BDVALUE = double.Parse(lbBLADE_LINELENGTH.Text);
                    if (BDVALUE < 0) lbBLADE_LINELENGTH.Text = "0";
                    else if (BDVALUE > 99999) lbBLADE_LINELENGTH.Text = "99999";
                }
                catch (Exception ex)
                {
                    LogWR_.SaveLogException("FRMDevice->swBLADE_SETTING_CLICK->ADD BLADE FAIL ! ", ex);
                    return;
                }

                arrInfoBlade[0] = txtBLADE_SPEC.Text + ",";
                arrInfoBlade[1] = cbBLADE_TYPE.Text + ",";
                arrInfoBlade[2] = lbBLADE_OD.Text + ",";
                arrInfoBlade[3] = lbBLADE_THICKNESS.Text + ",";
                arrInfoBlade[4] = lbBLADE_LIFTLINES.Text + ",";
                arrInfoBlade[5] = lbBLADE_LINELENGTH.Text + ",";
                arrInfoBlade[6] = lbBLADE_EXPOSURE.Text;
                string SumArrInfoBlade = "";
                for (int i = 0; i < 7; i++) { SumArrInfoBlade += arrInfoBlade[i]; }

                bool bChk_SomeSpec = false;
                for (int i = 0; i < BLADE_.CntList; i++)
                {
                    if (txtBLADE_SPEC.Text == BLADE_.List[i].Spec) bChk_SomeSpec = true;
                }
                if (bChk_SomeSpec)
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "동일한 블레이드가 있습니다" : "Same blade spec Err!";
                    DialogResult result = MessageBox.Show(sLmsg, "Add Blade!", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (result != DialogResult.Yes) return;
                    if (FileWR_.Write_BladeParaChange(arrInfoBlade[0], SumArrInfoBlade)) MessageBox.Show("Balde Change");
                } //동일한 BLADE 있을 경우 (무시하고 데이터 저장할지 취소 할지)
                else
                {
                    if (FileWR_.Write_NewBlade(arrInfoBlade[0], SumArrInfoBlade)) MessageBox.Show("New Balde Add");
                } //신규 BLADE 저장
            } // 신규 블레이드 등록
            else if (ctlSender.Name == "btnSELECT_BLADE_Z1")
            {
                if (!(UTIL_.PrintMassage("Z1 Balde Change?", false, false))) return;
                if (BLADE_.Select.Spec == "" || BLADE_.Select.Spec == null)
                {
                    MessageBox.Show("Blade Data Select !");
                    return;
                }

                BLADE_.Select.Barcode = "";
                FileWR_.Write_BladePara((int)eSpindle.Sp1);
                FileWR_.Read_Blade();
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non)
                {
                    BLADE_.NonStatus[(int)eSpindle.Sp1] = (int)eBladeState.New;
                }
                else
                {
                    BLADE_.SP1ChuckStatus[(int)eTable.Stage1] = (int)eBladeState.New;
                    BLADE_.SP1ChuckStatus[(int)eTable.Stage2] = (int)eBladeState.New;
                }
                BLADE_.UseCnt[(int)eSpindle.Sp1] = 0;
                BLADE_.UseLength[(int)eSpindle.Sp1] = 0;
                F.SecsGem.Blade_Del(eSpindle.Sp1, BLADE_.Data[(int)eSpindle.Sp1].Spec);
                F.SecsGem.Blade_NEW((int)eSpindle.Sp1, BLADE_.Data[(int)eSpindle.Sp1].Spec);
                MessageBox.Show("Blade 1 Change Complete");
            } // SPINDLE1에 블레이드 장착
            else if (ctlSender.Name == "btnSELECT_BLADE_Z2")
            {
                if (!(UTIL_.PrintMassage("Z2 Balde Change?", false, false))) return;
                if (BLADE_.Select.Spec == "" || BLADE_.Select.Spec == null)
                {
                    MessageBox.Show("Blade Data Select !");
                    return;
                }

                BLADE_.Select.Barcode = "";
                FileWR_.Write_BladePara((int)eSpindle.Sp2);
                FileWR_.Read_Blade();
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non)
                {
                    BLADE_.NonStatus[(int)eSpindle.Sp2] = (int)eBladeState.New;
                }
                else
                {
                    BLADE_.SP2ChuckStatus[(int)eTable.Stage1] = (int)eBladeState.New;
                    BLADE_.SP2ChuckStatus[(int)eTable.Stage2] = (int)eBladeState.New;
                }
                BLADE_.UseCnt[(int)eSpindle.Sp2] = 0;
                BLADE_.UseLength[(int)eSpindle.Sp2] = 0;
                F.SecsGem.Blade_Del(eSpindle.Sp2, BLADE_.Data[(int)eSpindle.Sp2].Spec);
                F.SecsGem.Blade_NEW(eSpindle.Sp2, BLADE_.Data[(int)eSpindle.Sp2].Spec);
                MessageBox.Show("Blade 2 Change Complete");
            } // SPINDLE2에 블레이드 장착
            else if (ctlSender.Name == "btnSELECT_BLADE_DELL")
            {
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 정보를 삭제 하시겠습니까?" : "Are you sure you want to delete the blade infomation?";
                if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
                if (lblCLICK_SPEC.Text == "" || lblCLICK_SPEC.Text == null)
                {
                    MessageBox.Show("Blade Data Select !");
                    return;
                }
                if (FileWR_.Delete_BladePara(InfoBladeClick, lblCLICK_SPEC.Text)) MessageBox.Show("Delete Blade List");
            } //선택된 블레이드 정보 삭제
            else if (ctlSender.Name == "btnADD_BLADE_USE_CYCLE")
            {
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 사용 주기를 추가하시겠습니까?" : "Would you like to add blade use cycle?";
                if (!(UTIL_.PrintMassage(sLmsg, false, false))) return;
                if (!ChkNullString(TXT_BLADE_USE_CYCLE_MODEL.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "기종을 입력 하셔야 합니다." : "Please enter model.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (!ChkNullString(TXT_BLADE_USE_CYCLE_BLADE_OD.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 OD을 입력 하셔야 합니다." : "Please enter blade OD.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (!ChkNullString(CBX_BLADE_USE_CYCLE_FLANGE_OD.Text))
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "플렌지 OD을 입력 하셔야 합니다." : "Please enter flange OD.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                bool bSomeModel = false;
                bool bSomeBladeOD = false;
                bool bSomeFlangeOD = false;
                for (int i = 0; i < BLADE_.CntUseCycleAllList; i++)
                {
                    if (TXT_BLADE_USE_CYCLE_MODEL.Text == BLADE_.AllUseCycle[i].Model) bSomeModel = true;
                    if (TXT_BLADE_USE_CYCLE_BLADE_OD.Text == BLADE_.AllUseCycle[i].BladeOD.ToString()) bSomeBladeOD = true;
                    if (CBX_BLADE_USE_CYCLE_FLANGE_OD.Text == BLADE_.AllUseCycle[i].FlangeOD.ToString()) bSomeFlangeOD = true;
                    if (bSomeModel && bSomeBladeOD && bSomeFlangeOD) break;
                    else
                    {
                        bSomeModel = false;
                        bSomeBladeOD = false;
                        bSomeFlangeOD = false;
                    }
                }

                if (bSomeModel && bSomeBladeOD && bSomeFlangeOD)
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "동일한 기종의 블레이드와 플렌지 외경 값 가지고 있습니다" : "Same blade use cycle model and blade OD, flangeOD !";
                    MessageBox.Show(sLmsg);
                    return;
                } //동일한 기종 있을 경우 (무시하고 데이터 저장할지 취소 할지)
                else
                {
                    if (FileWR_.Wrtie_NewBladeUseCycle(TXT_BLADE_USE_CYCLE_MODEL.Text, TXT_BLADE_USE_CYCLE_BLADE_OD.Text, CBX_BLADE_USE_CYCLE_FLANGE_OD.Text)) MessageBox.Show("New blade use cycle add");
                    FirstBladeUseCycleGrid = true;
                } // 신규 블레이드 사용 주기 등록
            }
            else if (ctlSender.Name == "btnSELECT_BLADE_USE_CYCLE_MODIFY")
            {
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? lblCLICK_SPEC.Text + " 블레이드 사용 주기 정보를 수정 하시겠습니까?" : "Are you sure you want to modify the " + lblCLICK_SPEC.Text + " blade use cycle infomation?";
                if (!(UTIL_.PrintMassage(sLmsg, false, false))) return;
                if (!ClickBladeList)
                {
                    MessageBox.Show("Blade use cycle Data Select !");
                    return;
                }

                bool bChagePara = false;
                //변경 파라메타 유무 확인
                for (int n = 0; n < BLADE_.CntBarThickness; n++)
                {
                    if (BLADE_.SelectUseCycle.BarThickness[n] != BLADE_.AllUseCycle[SelectBladeList].BarThickness[n])
                    {
                        BLADE_.AllUseCycle[SelectBladeList].BarThickness[n] = BLADE_.SelectUseCycle.BarThickness[n];
                        bChagePara = true;
                    }
                }

                if (bChagePara)
                {
                    FileWR_.Modify_BladeUseCycle();
                    if (CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use)
                    {
                        string rtnmessage = "";
                        if (!DEF.GetBladeUseCycle(ref rtnmessage))
                        {
                            CW.View(T.Manual, CW.BladeUseCycleCheckFail, "Recipe and blade use cycle parameter do not match !" + ETC.NewLine + rtnmessage);
                        }
                    } //블레이드 사용 주기로 판단한다면....
                    MessageBox.Show("Succss modify !");
                }
                ViewDBVModify();
                ClickBladeList = false;
            }
            BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
            FileWR_.Read_BladeLabel();
            FileWR_.ReadUseBladeCycleData();
            IniBladeText();
            Refresh_InfoGrid();
        }

        private void DBV_BladeDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView DGV = sender as DataGridView;
            if (DGV.CurrentCell == null || DGV.CurrentRow == null)
            {
                DBV_BladeDetail.ClearSelection();
                return;
            }
            int nRow = DGV.CurrentRow.Index;
            if (nRow < 0)
            {
                DBV_BladeDetail.ClearSelection();
                return;
            }
            SelectBladeList = nRow;
            BLADE_.SelectUseCycle.Model = BLADE_.AllUseCycle[SelectBladeList].Model;
            BLADE_.SelectUseCycle.BladeOD = BLADE_.AllUseCycle[SelectBladeList].BladeOD;
            BLADE_.SelectUseCycle.FlangeOD = BLADE_.AllUseCycle[SelectBladeList].FlangeOD;
            for (int n = 0; n < BLADE_.CntBarThickness; n++)
            {
                BLADE_.SelectUseCycle.BarThickness[n] = BLADE_.AllUseCycle[SelectBladeList].BarThickness[n];
            }
            ViewDBVModify();
            ClickBladeList = true;
        }
        void ViewDBVModify()
        {
            DBVModifyBladeTitle.Rows[0].Cells[0].Value = BLADE_.SelectUseCycle.Model;
            DBVModifyBladeTitle.Rows[0].Cells[1].Value = BLADE_.SelectUseCycle.BladeOD;
            DBVModifyBladeTitle.Rows[0].Cells[2].Value = BLADE_.SelectUseCycle.FlangeOD;
            DBVModifyBarTickness.RowCount = 1;
            for (int n = 0; n < DBVModifyBarTickness.ColumnCount; n++)
            {
                DBVModifyBarTickness.Rows[0].Cells[n].Value = BLADE_.SelectUseCycle.BarThickness[n].ToString();
            }
            DBVModifyBladeTitle.ClearSelection();
            DBVModifyBarTickness.ClearSelection();
        }

        private void DBVModifyBarTickness_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView DGV = sender as DataGridView;
            if (DGV.CurrentCell == null || DGV.CurrentRow == null)
            {
                DBV_BladeDetail.ClearSelection();
                return;
            }
            int nCol = DGV.CurrentCell.ColumnIndex;
            int nRow = DGV.CurrentRow.Index;
            if (nRow < 0 || nCol < 0 || !ClickBladeList)
            {
                DBVModifyBarTickness.ClearSelection();
                return;
            }
            string msg = DBVModifyBladeTitle.Rows[0].Cells[0].Value.ToString() + " -> " + DBVModifyBarTickness.Columns[nCol].HeaderText;
            UTIL_.OpenKeypad_Grid(msg, ref DGV, true);
            UTIL_.ClearGridSelected(ref DGV);
            if (!DATA_.bTenkeyCencel)
            {
                BLADE_.SelectUseCycle.BarThickness[nCol] = double.Parse(DATA_.mTenkeyResult);
            }
        }
        #endregion "블레이드 데이터"

        #region "클리너 데이터"
        public void GetSpinnnerData()
        {
            txtADD_SPINNER_ID.Text = SPINNER_.Data.ID;
            txtADD_SPINNER_TOTAL.Text = SPINNER_.Data.Total.ToString();

            ComboBox[] SpinnerMode = { cbxSPINNER_MODE_0, cbxSPINNER_MODE_1, cbxSPINNER_MODE_2, cbxSPINNER_MODE_3, cbxSPINNER_MODE_4, cbxSPINNER_MODE_5, cbxSPINNER_MODE_6, cbxSPINNER_MODE_7, cbxSPINNER_MODE_8, cbxSPINNER_MODE_9 };
            Label[] SpinnerNozzle = { lblSPINNER_NOZZLE_0, lblSPINNER_NOZZLE_1, lblSPINNER_NOZZLE_2, lblSPINNER_NOZZLE_3, lblSPINNER_NOZZLE_4, lblSPINNER_NOZZLE_5, lblSPINNER_NOZZLE_6, lblSPINNER_NOZZLE_7, lblSPINNER_NOZZLE_8, lblSPINNER_NOZZLE_9 };
            Label[] SpinnerTime = { lblSPINNER_TIME_0, lblSPINNER_TIME_1, lblSPINNER_TIME_2, lblSPINNER_TIME_3, lblSPINNER_TIME_4, lblSPINNER_TIME_5, lblSPINNER_TIME_6, lblSPINNER_TIME_7, lblSPINNER_TIME_8, lblSPINNER_TIME_9 };
            Label[] SpnnerRotate = { lblSPINNER_ROTATE_0, lblSPINNER_ROTATE_1, lblSPINNER_ROTATE_2, lblSPINNER_ROTATE_3, lblSPINNER_ROTATE_4, lblSPINNER_ROTATE_5, lblSPINNER_ROTATE_6, lblSPINNER_ROTATE_7, lblSPINNER_ROTATE_8, lblSPINNER_ROTATE_9 };
            for (int i = 0; i < SPINNER_.CntBuffer; i++)
            {
                SpinnerMode[i].SelectedIndex = SPINNER_.Data.Mode[i];
                SpinnerNozzle[i].Text = SPINNER_.Data.Nozzle[i] == 0 ? "" : SPINNER_.Data.Nozzle[i].ToString();
                SpinnerTime[i].Text = SPINNER_.Data.Time[i] == 0 ? "" : SPINNER_.Data.Time[i].ToString();
                SpnnerRotate[i].Text = SPINNER_.Data.Turn[i] == 0 ? "" : SPINNER_.Data.Turn[i].ToString();
            }
        }
        private void gridSpinnerList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mRow < 0)
            {
                Reset_SelectGrid();
                return;
            }
            InfoSpinnerClick = mRow;
            SPINNER_.Select.ID = SPINNER_.List[mRow].ID;
            SPINNER_.Select.Total = SPINNER_.List[mRow].Total;
            for (int i = 0; i < SPINNER_.CntBuffer; i++)
            {
                SPINNER_.Select.Mode[i] = SPINNER_.List[mRow].Mode[i];
                SPINNER_.Select.Nozzle[i] = SPINNER_.List[mRow].Nozzle[i];
                SPINNER_.Select.Time[i] = SPINNER_.List[mRow].Time[i];
                SPINNER_.Select.Turn[i] = SPINNER_.List[mRow].Turn[i];
            }
        }
        private void gridSpinnerList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mRow < 0)
            {
                Reset_SelectGrid();
                return;
            }

            ComboBox[] SpinnerMode = { cbxSPINNER_MODE_0, cbxSPINNER_MODE_1, cbxSPINNER_MODE_2, cbxSPINNER_MODE_3, cbxSPINNER_MODE_4, cbxSPINNER_MODE_5, cbxSPINNER_MODE_6, cbxSPINNER_MODE_7, cbxSPINNER_MODE_8, cbxSPINNER_MODE_9 };
            Label[] SpinnerNozzle = { lblSPINNER_NOZZLE_0, lblSPINNER_NOZZLE_1, lblSPINNER_NOZZLE_2, lblSPINNER_NOZZLE_3, lblSPINNER_NOZZLE_4, lblSPINNER_NOZZLE_5, lblSPINNER_NOZZLE_6, lblSPINNER_NOZZLE_7, lblSPINNER_NOZZLE_8, lblSPINNER_NOZZLE_9 };
            Label[] SpinnerTime = { lblSPINNER_TIME_0, lblSPINNER_TIME_1, lblSPINNER_TIME_2, lblSPINNER_TIME_3, lblSPINNER_TIME_4, lblSPINNER_TIME_5, lblSPINNER_TIME_6, lblSPINNER_TIME_7, lblSPINNER_TIME_8, lblSPINNER_TIME_9 };
            Label[] SpnnerRotate = { lblSPINNER_ROTATE_0, lblSPINNER_ROTATE_1, lblSPINNER_ROTATE_2, lblSPINNER_ROTATE_3, lblSPINNER_ROTATE_4, lblSPINNER_ROTATE_5, lblSPINNER_ROTATE_6, lblSPINNER_ROTATE_7, lblSPINNER_ROTATE_8, lblSPINNER_ROTATE_9 };

            txtADD_SPINNER_ID.Text = SPINNER_.Select.ID;
            txtADD_SPINNER_TOTAL.Text = SPINNER_.Select.Total.ToString();
            for (int i = 0; i < SPINNER_.CntBuffer; i++)
            {
                SpinnerMode[i].SelectedIndex = SPINNER_.Select.Mode[i];
                SpinnerNozzle[i].Text = SPINNER_.Select.Nozzle[i] == 0 ? "" : SPINNER_.Select.Nozzle[i].ToString();
                SpinnerTime[i].Text = SPINNER_.Select.Time[i] == 0 ? "" : SPINNER_.Select.Time[i].ToString();
                SpnnerRotate[i].Text = SPINNER_.Select.Turn[i] == 0 ? "" : SPINNER_.Select.Turn[i].ToString();
            }
        }

        private void swSPINNER_SETTING_CLICK(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            if (DATA_.eLoginLevel == (int)eLogLevel.OP) return;
            ComboBox[] sMODE = { cbxSPINNER_MODE_0, cbxSPINNER_MODE_1, cbxSPINNER_MODE_2, cbxSPINNER_MODE_3, cbxSPINNER_MODE_4, cbxSPINNER_MODE_5, cbxSPINNER_MODE_6, cbxSPINNER_MODE_7, cbxSPINNER_MODE_8, cbxSPINNER_MODE_9 };
            Label[] sNOZZLE = { lblSPINNER_NOZZLE_0, lblSPINNER_NOZZLE_1, lblSPINNER_NOZZLE_2, lblSPINNER_NOZZLE_3, lblSPINNER_NOZZLE_4, lblSPINNER_NOZZLE_5, lblSPINNER_NOZZLE_6, lblSPINNER_NOZZLE_7, lblSPINNER_NOZZLE_8, lblSPINNER_NOZZLE_9 };
            Label[] sTIME = { lblSPINNER_TIME_0, lblSPINNER_TIME_1, lblSPINNER_TIME_2, lblSPINNER_TIME_3, lblSPINNER_TIME_4, lblSPINNER_TIME_5, lblSPINNER_TIME_6, lblSPINNER_TIME_7, lblSPINNER_TIME_8, lblSPINNER_TIME_9 };
            Label[] sROTATE = { lblSPINNER_ROTATE_0, lblSPINNER_ROTATE_1, lblSPINNER_ROTATE_2, lblSPINNER_ROTATE_3, lblSPINNER_ROTATE_4, lblSPINNER_ROTATE_5, lblSPINNER_ROTATE_6, lblSPINNER_ROTATE_7, lblSPINNER_ROTATE_8, lblSPINNER_ROTATE_9 };

            if (ctlSender.Name == "btnADD_SPINNER")
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "클리너 정보를 추가하시겠습니까?" : "Would you like to add spinner ?";
                if (!(UTIL_.PrintMassage(sLmsg, false, false))) return;
                if (txtADD_SPINNER_ID.Text == "" || txtADD_SPINNER_ID.Text == null)
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "클리너 ID를 입력 하셔야 합니다." : "Please enter spinner ID.";
                    MessageBox.Show(sLmsg);
                    return;
                }
                if (txtADD_SPINNER_TOTAL.Text == "" || txtADD_SPINNER_TOTAL.Text == null)
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "클리너 Total 회수를 입력 하셔야 합니다." : "Please enter total counter.";
                    MessageBox.Show(sLmsg);
                    return;
                }

                int nTotal;
                try
                {
                    nTotal = int.Parse(txtADD_SPINNER_TOTAL.Text);
                    if (/*DRESSING_.CurData.TOTAL*/ (10 - 1) < nTotal)
                    {
                        MessageBox.Show("TOTAL COUNT INPUT FAIL !");
                        return;
                    }
                }
                catch (Exception es)
                {
                    MessageBox.Show("TOTAL COUNT INPUT FAIL !" + ETC.NewLine + es.ToString());
                    return;
                }

                bool bChk_SomeID = false;
                for (int i = 0; i < SPINNER_.CntList; i++)
                {
                    if (txtADD_SPINNER_ID.Text == SPINNER_.List[i].ID) bChk_SomeID = true;
                }
                bufferSpinnerID = txtADD_SPINNER_ID.Text;
                bufferSpinnerTotal = txtADD_SPINNER_TOTAL.Text;
                for (int i = 0; i < 10; i++)
                {
                    arrSpinnerMODE[i] = Convert.ToString(sMODE[i].SelectedIndex) + ",";
                    sameSpinnerMode[i] = sMODE[i].SelectedIndex; //20161011 phk 추가 <-
                    arrSpinnerNOZZLE[i] = sNOZZLE[i].Text == "" ? "0," : sNOZZLE[i].Text + ",";
                    sameSpinnerNozle[i] = sNOZZLE[i].Text == "" ? 0 : double.Parse(sNOZZLE[i].Text); //20161011 phk 추가 <-
                    arrSpinnerTIME[i] = sTIME[i].Text == "" ? "0," : sTIME[i].Text + ",";
                    sameSpinnerTime[i] = sTIME[i].Text == "" ? 0 : int.Parse(sTIME[i].Text); //20161011 phk 추가 <-
                    arrSpinnerTURN[i] = sROTATE[i].Text == "" ? "0," : sROTATE[i].Text + ",";
                    sameSpinnerTurn[i] = sROTATE[i].Text == "" ? 0 : int.Parse(sROTATE[i].Text); //20161011 phk 추가 <-
                }
                string OldDate = "";
                string addData = bufferSpinnerID + "," + bufferSpinnerTotal + ",";
                for (int i = 0; i < 10; i++) { addData += Convert.ToString(arrSpinnerMODE[i]); }
                for (int i = 0; i < 10; i++) { addData += arrSpinnerNOZZLE[i]; }
                for (int i = 0; i < 10; i++) { addData += arrSpinnerTIME[i]; }
                for (int i = 0; i < 10; i++) { addData += arrSpinnerTURN[i]; }
                if (bChk_SomeID)
                {
                    sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "동일한 클리너ID가 있습니다. 클리너 정보를 변경하시겠습니까?" : "Same Claener ID Err!";
                    DialogResult result = MessageBox.Show(sLmsg, "Add Cleaner!", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (result != DialogResult.Yes) return;

                    //20161011 phk 추가 ->
                    SPINNER_.Select.ID = bufferSpinnerID;
                    SPINNER_.Select.Total = int.Parse(bufferSpinnerTotal);
                    for (int i = 0; i < 10; i++)
                    {
                        SPINNER_.Select.Mode[i] = sameSpinnerMode[i];
                        SPINNER_.Select.Nozzle[i] = sameSpinnerNozle[i];
                        SPINNER_.Select.Time[i] = sameSpinnerTime[i];
                        SPINNER_.Select.Turn[i] = sameSpinnerTurn[i];
                    }
                    //20161011 phk 추가 <-

                    int iNum = 0;
                    string[] strTemp = new string[999];
                    StreamReader sr = new StreamReader(PATH_.InfoSpinner, Encoding.GetEncoding("euc-kr"));
                    while (sr.Peek() != -1)
                    {
                        string mStr = sr.ReadLine();
                        string[] sSub = mStr.Split(',');
                        if (bufferSpinnerID == sSub[0]) OldDate = mStr;
                        if (bufferSpinnerID == sSub[0]) strTemp[iNum] = addData;
                        else strTemp[iNum] = mStr;
                        iNum++;
                    }
                    sr.Close();
                    StreamWriter sw = new StreamWriter(PATH_.InfoSpinner);
                    for (int i = 0; i < iNum; i++) { sw.WriteLine(strTemp[i]); }
                    sw.Close();

                    FileWR_.Wrtie_SpinnerData();
                    FileWR_.Read_SpinnerData();
                    LogWR_.SaveChangeData("(SpinnerDataChangeID " + bufferSpinnerID + ")OldData", OldDate, addData);
                    MessageBox.Show("Data Change");
                } //동일한 클리너 있을 경우   
                else
                {
                    if (FileWR_.Write_NewSpinner(bufferSpinnerID, addData)) MessageBox.Show("Add Spinner list!");
                } //신규 클리너 저장
                MessageBox.Show("Add Spinner list!");
            }
            else if (ctlSender.Name == "btnSELECT_SPINNER")
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "클리너 조건을 변경 하시겠습니까?" : "Change Claener Data ?";
                if (!(UTIL_.PrintMassage(sLmsg, false, false))) return;
                if (SPINNER_.Select.ID == "" || SPINNER_.Select.ID == null)
                {
                    MessageBox.Show("Select Cleaner Data!");
                    return;
                }
                FileWR_.Wrtie_SpinnerData();
                FileWR_.Read_SpinnerData();
                LogWR_.SaveChangeData("(SpinnerDataChange)Spec", "", SPINNER_.Data.ID, false);
                MessageBox.Show("Change Spinner");
            }
            else if (ctlSender.Name == "btnSELECT_SPINNER_DELL")
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "클리너 정보를 삭제 하시겠습니까?" : "Are you sure you want to delete the spinner infomation?";
                if (!(UTIL_.PrintMassage(sLmsg, false, false))) return;
                if (lblCLICK_SPINNER.Text == "" || lblCLICK_SPINNER.Text == null)
                {
                    MessageBox.Show("Select Cleaner Data !");
                    return;
                }
                if (SPINNER_.Data.ID == lblCLICK_SPINNER.Text)
                {
                    MessageBox.Show("Select Cleaner Data Err !");
                    return;
                }

                if (FileWR_.Delete_SpinnerData(InfoSpinnerClick, lblCLICK_SPINNER.Text)) MessageBox.Show("Cleaner Data Del");
            }
            FileWR_.Read_AllSpinnerData();
            IniSpinnerText();
            Refresh_InfoGrid();
        }

        public void Select_Spinner_Label(ref Label SelectLabel, string meg)
        {
            SelectLabel.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(meg, ref SelectLabel, false);
            SelectLabel.BackColor = Color.White;
        }
        private void lblSpinner_Nozzle_Click(object sender, EventArgs e)
        {
            var ctlSender = sender as Label;
            string msg = "SPINNER NOZZLE WORK " + Convert.ToString(ctlSender.TabIndex + 1);
            Select_Spinner_Label(ref ctlSender, msg);
        }
        private void lblSpinnner_Time_Click(object sender, EventArgs e)
        {
            var ctlSender = sender as Label;
            string msg = "SPINNER TIME WORK " + Convert.ToString(ctlSender.TabIndex + 1);
            Select_Spinner_Label(ref ctlSender, msg);
        }
        private void lblSpinner_Rotate_Click(object sender, EventArgs e)
        {
            var ctlSender = sender as Label;
            string msg = "SPINNER RATATE WORK " + Convert.ToString(ctlSender.TabIndex + 1);
            Select_Spinner_Label(ref ctlSender, msg);
        }
        #endregion "클리너 데이터"

        #region "드레싱 데이터"
        private void gridDressingList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mRow < 0)
            {
                Reset_SelectGrid();
                return;
            }
            InfoDreccingClick = mRow;
            DRESSING_.Select.ID = DRESSING_.List[InfoDreccingClick].ID;
            DRESSING_.Select.Total = DRESSING_.List[InfoDreccingClick].Total;
            for (int j = 0; j < DRESSING_.CntBuffer; j++)
            {
                DRESSING_.Select.Speed[j] = DRESSING_.List[InfoDreccingClick].Speed[j];
                DRESSING_.Select.Count[j] = DRESSING_.List[InfoDreccingClick].Count[j];
            }
            lblCLICK_DESSING_ID.Text = DRESSING_.Select.ID;
        }

        private void gridDressingList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mRow < 0)
            {
                Reset_SelectGrid();
                return;
            }
            txtDESSING_ID.Text = DRESSING_.Select.ID;
            txtDESSING_TOTAL.Text = DRESSING_.Select.Total.ToString();
            for (int i = 0; i < gridDESSING.RowCount; i++)
            {
                gridDESSING.Rows[i].Cells[1].Value = DRESSING_.Select.Speed[i] == 0 ? "" : DRESSING_.Select.Speed[i].ToString();
                gridDESSING.Rows[i].Cells[2].Value = DRESSING_.Select.Speed[i] == 0 ? "" : DRESSING_.Select.Count[i].ToString();

                gridDESSING.Rows[i].Cells[4].Value = DRESSING_.Select.Speed[10 + i] == 0 ? "" : DRESSING_.Select.Speed[10 + i].ToString();
                gridDESSING.Rows[i].Cells[5].Value = DRESSING_.Select.Speed[10 + i] == 0 ? "" : DRESSING_.Select.Count[10 + i].ToString();
            }
        }

        private void swDRESSING_SETTING_CLICK(object sender, EventArgs e)
        {
            ctlSender = (Button)sender;
            if (ctlSender.Name == "btnAddDESSING")
            {
                if (!(UTIL_.PrintMassage("드레싱 정보를 추가하시겠습니까?" + ETC.CrLf + "Would you like to add dressing?", false, false))) return;
                if (txtDESSING_ID.Text == "" || txtDESSING_ID.Text == null)
                {
                    MessageBox.Show("Please enter dressing ID." + ETC.CrLf + "(드레싱 ID를 입력 하셔야 합니다.)");
                    return;
                }
                if (txtDESSING_TOTAL.Text == "" || txtDESSING_TOTAL.Text == null)
                {
                    MessageBox.Show("Please enter total counter." + ETC.CrLf + "(드레싱 Total 회수를 입력 하셔야 합니다.)");
                    return;
                }
                int nTotal;
                try
                {
                    nTotal = int.Parse(txtDESSING_TOTAL.Text);
                    if (DRESSING_.Data.Total < nTotal)
                    {
                        txtDESSING_TOTAL.Text = DRESSING_.Data.Total.ToString();
                        MessageBox.Show("TOTAL COUNT INPUT FAIL !");
                        return;
                    }
                    if (nTotal > 20)
                    {
                        txtDESSING_TOTAL.Text = DRESSING_.Data.Total.ToString();
                        MessageBox.Show("TOTAL COUNT INPUT FAIL (MAX VALUE = 20)!");
                        return;
                    }
                }
                catch (Exception rr)
                {
                    MessageBox.Show("TOTAL COUNT INPUT FAIL !" + ETC.NewLine + rr.ToString());
                    return;
                }

                bool bChk_SomeID = false;
                for (int i = 0; i < DRESSING_.CntList; i++) { if (txtDESSING_ID.Text == DRESSING_.List[i].ID) bChk_SomeID = true; }
                bufferDessingID = txtDESSING_ID.Text;
                bufferDessingCnt = (txtDESSING_TOTAL.Text == null || txtDESSING_TOTAL.Text == "") ? "0" : txtDESSING_TOTAL.Text;
                for (int i = 0; i < 10; i++)
                {
                    arrDessingSpeed[i] = (Convert.ToString(gridDESSING.Rows[i].Cells[1].Value) == null || Convert.ToString(gridDESSING.Rows[i].Cells[1].Value) == "") ? "0," : gridDESSING.Rows[i].Cells[1].Value.ToString() + ",";
                    arrDessingCount[i] = (Convert.ToString(gridDESSING.Rows[i].Cells[2].Value) == null || Convert.ToString(gridDESSING.Rows[i].Cells[2].Value) == "") ? "0," : gridDESSING.Rows[i].Cells[2].Value.ToString() + ",";
                    arrDessingSpeed[10 + i] = (Convert.ToString(gridDESSING.Rows[i].Cells[4].Value) == null || Convert.ToString(gridDESSING.Rows[i].Cells[4].Value) == "") ? "0," : gridDESSING.Rows[i].Cells[4].Value.ToString() + ",";
                    arrDessingCount[10 + i] = (Convert.ToString(gridDESSING.Rows[i].Cells[5].Value) == null || Convert.ToString(gridDESSING.Rows[i].Cells[5].Value) == "") ? "0," : gridDESSING.Rows[i].Cells[5].Value.ToString() + ",";
                }
                string addData = bufferDessingID + "," + bufferDessingCnt + ",";
                for (int i = 0; i < 20; i++) { addData += arrDessingSpeed[i]; }
                for (int i = 0; i < 20; i++) { addData += arrDessingCount[i]; }
                if (bChk_SomeID)
                {
                    DialogResult result = MessageBox.Show("동일한 드레싱ID가 있습니다. 드레싱 정보를 변경하시겠습니까?", "Add Blade!", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (result != DialogResult.Yes) return;
                    if (FileWR_.Write_DressingParaChange(bufferDessingID, addData)) MessageBox.Show("기존 드레싱 데이터 변경");
                } //동일한 드레싱 있을 경우
                else
                {
                    if (FileWR_.Write_NewDressing(bufferDessingID, addData)) MessageBox.Show("신규 드레싱 데이터 추가");
                } //신규 드레싱 저장
            }
            else if (ctlSender.Name == "btnSELECT_DESSING")
            {
                if (!(UTIL_.PrintMassage("드레싱 조건을 변경 하시겠습니까?", false, false))) return;
                if (DRESSING_.Select.ID == "" || DRESSING_.Select.ID == null)
                {
                    MessageBox.Show("드레싱 정보를 먼저 선택 하셔야 합니다 !");
                    return;
                }
                FileWR_.Write_DressingPara();
                FileWR_.Read_Dressing();
                LogWR_.SaveChangeData("(DRESSING DATA CHANGE)ID", "", DRESSING_.Select.ID, false);
                MessageBox.Show("Change Dressing Process");
            }
            else if (ctlSender.Name == "btnSELECT_DESSING_DELL")
            {
                if (!(UTIL_.PrintMassage("드레싱 정보를 삭제 하시겠습니까?" + ETC.CrLf + "Are you sure you want to delete the dressing infomation?", false, false))) return;
                if (lblCLICK_DESSING_ID.Text == "" || lblCLICK_DESSING_ID.Text == null)
                {
                    MessageBox.Show("드레싱 정보를 먼저 선택하셔야 합니다 !");
                    return;
                }
                if (DRESSING_.Data.ID == lblCLICK_DESSING_ID.Text)
                {
                    MessageBox.Show("현재 선택되어 있는 드레싱 레스피는 삭제 할 수 없습니다. !");
                    return;
                }
                if (FileWR_.Delete_DressingPara(lblCLICK_DESSING_ID.Text, InfoDreccingClick)) MessageBox.Show("Delete Dressing List !");
            }
            FileWR_.Read_DressingLabel();
            IniDessingText();
            Refresh_InfoGrid();
        }

        private void gridDESSING_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mCol == 0 || mCol == 3)
            {
                Reset_SelectGrid();
                return;
            }
            string msg = "DRESSING SPEED VLAUE";
            if (mCol == 2 || mCol == 5) msg = "DRESSING ROTATE COUNT";
            UTIL_.OpenKeypad_Grid(msg, ref grd, false);
            Reset_SelectGrid();
        }
        #endregion "드레싱 데이터"

        #region "다이싱 데이터"
        private void TabChannel_CLICK(object sender, EventArgs e)
        {
            rbnCH_1.ForeColor = Color.WhiteSmoke;
            rbnCH_2.ForeColor = Color.WhiteSmoke;
            rbnCH_3.ForeColor = Color.WhiteSmoke;
            rbnCH_4.ForeColor = Color.WhiteSmoke;
            rbnCH_5.ForeColor = Color.WhiteSmoke;
            rbnCH_6.ForeColor = Color.WhiteSmoke;
            rbnCH_7.ForeColor = Color.WhiteSmoke;
            rbnCH_8.ForeColor = Color.WhiteSmoke;

            rbtn = sender as RadioButton;
            iChannel = (int)rbtn.TabIndex;
            rbtn.ForeColor = Color.Yellow;
            GBX_RECIPE_DATA.Text = "CHANNEL " + (iChannel + 1).ToString();

            Refresh_InfoDicingRecipe(iChannel);
        }

        private void grdStandardDicingSetting_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            if (mCol < 1 || mRow < 0)
            {
                Reset_SelectGrid();
                return;
            }

            int iParaNum;
            if (mCol == 1) iParaNum = CMD.RpmZ1 + mRow;
            else if (mCol == 2) iParaNum = CMD.DepthZ1 + mRow;
            else if (mCol == 3) iParaNum = CMD.StartMarginZ1 + mRow;
            else if (mCol == 4) iParaNum = CMD.EndMarginZ1 + mRow;
            //else if (mCol == 5) iParaNum = CMD.SlowDownPitchZ1 + mRow;
            else if (mCol == 5) iParaNum = CMD.WarpageDepthZ1 + mRow;
            else return;
            string msg = CMD.Name[iParaNum];
            UTIL_.OpenKeypad_Grid(msg, ref grd, false);
            Reset_SelectGrid();
        }
        private void DGV_SKIP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = sender as DataGridView;
            UTIL_.GetGridNumber(grd, ref mCol, ref mRow);
            Color clr = UTIL_.GetGridColor(grd, mRow, mCol);
            UTIL_.SetGridColor(grd, mRow, mCol, clr == Color.Lime ? Color.Red : Color.Lime);
            Reset_SelectGrid();
        }

        private void tclDEVICE_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tclDEVICE.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal); //기존 e.Bounds, SystemColors.Control, SystemColors.Control, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
                bshFore = Brushes.Blue; //기존 Brushes.Black
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White); //기존 SystemColors.Control
                bshFore = new SolidBrush(Color.Black);
            }
            string tabName = this.tclDEVICE.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

#if true    // <--- 여기를 true 로 변경하면 텍스트의 좌우를 뒤집지 않음
            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
#else
            recTab = new Rectangle(0, 0, recTab.Width, recTab.Height);
            Bitmap bitmap = new Bitmap(e.Bounds.Width, e.Bounds.Height);
            Graphics g = Graphics.FromImage(bitmap);
            g.Clear(BackColor);        // <--- 여기에 원하는 배경색상을 지정
            g.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
            bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
            e.Graphics.DrawImage(bitmap, e.Bounds.X + 1, e.Bounds.Y);   // +1 안해주면 왼쪽에서 짤림
            g.Dispose();
            bitmap.Dispose();
#endif
        }
        private void tclRECIPE_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tclRECIPE.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal);
                bshFore = Brushes.Blue;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White);
                bshFore = new SolidBrush(Color.Black);
            }
            string tabName = this.tclRECIPE.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }
        private void tabBLADE_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabBLADE.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal);
                bshFore = Brushes.Blue;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White);
                bshFore = new SolidBrush(Color.Black);
            }
            string tabName = this.tabBLADE.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }
        private void tabDESSING_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabDESSING.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal);
                bshFore = Brushes.Blue;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White);
                bshFore = new SolidBrush(Color.Black);
            }
            string tabName = this.tabDESSING.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }
        private void tabSPINNER_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabSPINNER.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal);
                bshFore = Brushes.Blue;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White);
                bshFore = new SolidBrush(Color.Black);
            }
            string tabName = this.tabSPINNER.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }

        private void WriteUserID_Click(object sender, EventArgs e) { SUBFRM_.gUserReqister.Initailize_View(); }

        private void TXT_CH_DICING_PARA_CLICK(object sender, EventArgs e)
        {
            string[] sName = { "SPINDLE 1 RPM", "SPINDLE 2 PRM", "FIRST LINE SKIP", "LAST LINE SKIP", "CUTTING X SPEED",
                                "CUTTING PITCH", "CUTTING TOTAL COUNT" , "ALIGN OPTION - INDEX -LIMIT", "ALIGN OPTION - INDEX +LIMIT" ,"SPINDLE CAM OPTION - INDEX - LIMIT",
                                "SPINDLE CAM OPTION - INDEX + LIMIT", "DICING X DISTANCE", "Y Offset" , "Y Index Offset", "Vision_low_x1" ,
                                "Vision_low_y1", "Vision_low_x2","Vision_low_y2", "Align Jump", "Inspection Cutting Line",
                                "FIRST LINE ADD", "LAST LINE ADD", "Stage2 Y Offset", "Stage2 Y Index Offset", "Kerf measure X axis pich",
                                "SPINDLE Z1 MANUAL BLADE DOWN INDEX", "SPINDLE Z2 MANUAL BLADE DOWN INDEX", "CUTTING PITCH LINE", "CUTTING SECOND PITCH", "CUTTING SECOND PITCH LINE",
                                "Y Index Offset Stage2", "Y Index Offset Stage2", "CENTER ALIGN COUNT", "CENTER ALIGN INDEX 1", "CENTER ALIGN INDEX 2",
                                "CENTER ALIGN INDEX 3", "CENTER ALIGN INDEX 4", "CENTER ALIGN INDEX 5"
            };
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            double dOldValue = double.Parse(lbl.Text);
            UTIL_.OpenKeypad_Label(sName[lbl.TabIndex], ref lbl, false);
            lbl.BackColor = Color.White;

            if (lbl.Name == "LBL_CH_PARA_TOTALCUTLINE")
            {
                if (300 < double.Parse(lbl.Text))
                {
                    MessageBox.Show("Can't enter a value than 300 !");
                    lbl.Text = dOldValue.ToString();
                }
            }
        }

        public int FindSelectCh()
        {
            for (int n = 0; n < ChDicing.Length; n++)
            {
                if (ChDicing[n].Checked) return n;
            }
            return -1;
        }

        private void bCuttingCount_Click(object sender, EventArgs e)
        {
            int nMutiCut1 = int.Parse(LBL_CH_PARA_CUTTING_PITCH_INDEX.Text);
            int nMutiCut2 = int.Parse(LBL_CH_PARA_CUTTING_SECOND_PITCH_INDEX.Text);
            int nTotalCut = nMutiCut1 + (nMutiCut2 * 2);
            LBL_CH_PARA_TOTALCUTLINE.Text = nTotalCut.ToString();
        }

        private void BTN_ADD_DICING_Click(object sender, EventArgs e)
        {
            //DICING OPTION DATA
            int[] iNumPara1 = { CMD.RpmZ1, CMD.DepthZ1, CMD.StartMarginZ1, CMD.EndMarginZ1, CMD.WarpageDepthZ1 };
            int[] iNumPara2 = { CMD.RpmZ2, CMD.DepthZ2, CMD.StartMarginZ2, CMD.EndMarginZ2, CMD.WarpageDepthZ2 };
            for (int i = 0; i < iNumPara1.Length; i++) {
                if (i == 0) {
                    DATA_.iMANUAL.double_1 = Convert.ToDouble(grdStandardDicingSetting.Rows[0].Cells[i + 1].Value);
                    DATA_.iMANUAL.double_2 = Convert.ToDouble(grdStandardDicingSetting.Rows[1].Cells[i + 1].Value);
                    Iverter.InterlockRPM(ref DATA_.iMANUAL.double_1, ref DATA_.iMANUAL.double_2);
                    grdStandardDicingSetting.Rows[0].Cells[i + 1].Value = DATA_.iMANUAL.double_1.ToString();
                    grdStandardDicingSetting.Rows[1].Cells[i + 1].Value = DATA_.iMANUAL.double_2.ToString();
                }
                DATA_.iMANUAL.double_3 = Convert.ToDouble(grdStandardDicingSetting.Rows[0].Cells[i + 1].Value);
                DATA_.iMANUAL.double_4 = Convert.ToDouble(grdStandardDicingSetting.Rows[1].Cells[i + 1].Value);
                if (iNumPara1[i] == CMD.DepthZ1) {
                    if (DATA_.iMANUAL.double_3 <= 0) DATA_.iMANUAL.double_3 = CMD.Is[iNumPara1[i]];
                    if (DATA_.iMANUAL.double_4 <= 0) DATA_.iMANUAL.double_4 = CMD.Is[iNumPara2[i]];
                }
                if (iNumPara1[i] == CMD.WarpageDepthZ1) {
                    if (DATA_.iMANUAL.double_3 > CMD.Is[CMD.ProductThickness]) DATA_.iMANUAL.double_3 = CMD.Is[iNumPara1[i]];
                    if (DATA_.iMANUAL.double_4 > CMD.Is[CMD.ProductThickness]) DATA_.iMANUAL.double_4 = CMD.Is[iNumPara2[i]];
                }
                FileWR_.WR_MDLPara(iNumPara1[i], DATA_.iMANUAL.double_3);
                FileWR_.WR_MDLPara(iNumPara2[i], DATA_.iMANUAL.double_4);
            }

            DATA_.iMANUAL.int_1 = ChkCutTurn.Checked ? (int)eCutTurn.Bwd : (int)eCutTurn.Fwd;
            FileWR_.WR_MDLPara(CMD.CutTurn, DATA_.iMANUAL.int_1);

            FileWR_.WR_MCPara(CMC.TrainAngleSpec, Convert.ToDouble(lblSpec1.Text));
            FileWR_.WR_MCPara(CMC.WaterOnDelayTime, double.Parse(LBL_WATER_DELAY.Text));
            FileWR_.WR_MCPara(CMC.SpindleZDicingReadyPitch, Convert.ToDouble(LBL_Z_CUTTING_READY_PITCH.Text));
            FileWR_.WR_MCPara(CMC.AngleSpec, Convert.ToDouble(lblSpec0.Text));
            FileWR_.WR_MDLPara(CHK_AutoManualBladeDownPitch.TabIndex, CHK_AutoManualBladeDownPitch.Checked ? 1 : 0);
            FileWR_.WR_MDLPara(ChkCenterIndexOffset.TabIndex, ChkCenterIndexOffset.Checked ? 1 : 0);
            FileWR_.WR_MDLPara(ChkCenterIndexOffsetData.TabIndex, ChkCenterIndexOffsetData.Checked ? 1 : 0);
            FileWR_.WR_MDLPara(CMD.SlowDownZSpeed, Convert.ToDouble(LBL_Z_SPEED_OVERRIDE.Text));
            FileWR_.WR_MCPara(CMC.kerfMeasureSpec, Convert.ToDouble(LBL_KERF_MEASUREMENT_SPEC.Text));
            FileWR_.WR_MDLPara(CMD.SampleInspectionCnt, double.Parse(lblSampleInspectionCnt.Text));
            FileWR_.WR_MCPara(CMC.AutoFocusGrapDelay, Convert.ToDouble(lblAutoFocusGrapDelay.Text));

            // MAPPING ALIGN OPTION 
            FileWR_.WR_MDLPara(CMD.MappingVisionPoint, CBX_MAPPING_VISION_POINT.SelectedIndex);
            FileWR_.WR_MDLPara(CMD.SpCamStandardMarkSerching, CBX_VISION_SP_FIRST_LINE_SEARCH.SelectedIndex);
            FileWR_.WR_MDLPara(CMD.MappingCamAutoFocus, CBX_MAPPING_VISION_FOCUS.SelectedIndex);
            FileWR_.WR_MDLPara(CMD.FirstMarkCheck, CBX_FIRST_Point.SelectedIndex);
            FileWR_.WR_MDLPara(CMD.AutoFocusIndex, double.Parse(LBL_VISION_FOCUS_INDEX.Text));
            FileWR_.WR_MDLPara(CMD.AutoFocusStep, double.Parse(LBL_VISION_FOCUS_STEP.Text));
            FileWR_.WR_MDLPara(CMD.ElasticityMinusLimit, double.Parse(LBL_VISION_MAPPING_INDEX_M_LIMIT.Text));
            FileWR_.WR_MDLPara(CMD.ElasticityPlusLimit, double.Parse(LBL_VISION_MAPPING_INDEX_P_LIMIT.Text));

            // ALIGN MOVE SPEED
            FileWR_.WR_MCPara(CMC.VisionAlignShortMovingSpd, double.Parse(LBL_ALIGN_SHORT_MOVE_SPEED.Text));
            FileWR_.WR_MCPara(CMC.VisionAlignLongMovingSpd, double.Parse(LBL_ALIGN_LONG_MOVE_SPEED.Text));

            //PATTERN ERR REPEAT
            FileWR_.WR_MCPara(CMC.PatternErrCount, double.Parse(lblPatternError_Count.Text));
            FileWR_.WR_MCPara(CMC.PatternErrPitchX, double.Parse(lblPatternError_PitchX.Text));
            FileWR_.WR_MCPara(CMC.PatternErrPitchY, double.Parse(lblPatternError_PitchY.Text));
            
            //DICING RECIPE--------------------------------------->>
            bool bRecipe = false;
            if (CBX_GROUP_CNT.SelectedIndex != DICING_.GroupCnt) {
                LogWR_.SaveChangeData("(DicingRecipe)UseGroupCountIndex", DICING_.GroupCnt.ToString(), CBX_GROUP_CNT.SelectedIndex.ToString());
                DICING_.GroupCnt = CBX_GROUP_CNT.SelectedIndex;
                FileWR_.Write_DicingGroup();
                bRecipe = true;
            }
            if (CBX_CHANNEL_CNT.SelectedIndex != DICING_.ChannelCnt) {
                LogWR_.SaveChangeData("(DicingRecipe)UseGroupCountIndex", DICING_.ChannelCnt.ToString(), CBX_CHANNEL_CNT.SelectedIndex.ToString());
                DICING_.ChannelCnt = CBX_CHANNEL_CNT.SelectedIndex;
                FileWR_.Write_DicingChanal();
                int CheckCh = FindSelectCh();
                if (CheckCh < 0) ChDicing[0].Checked = true;
                else {
                    if (CBX_CHANNEL_CNT.SelectedIndex < CheckCh) {
                        ChDicing[0].Checked = true;
                        TabChannel_CLICK(ChDicing[0], System.EventArgs.Empty);
                    }
                }
                bRecipe = true;
            }
            if (bRecipe) Refresh_SkipGrid();

            //SKIP SETTING
            Color clr;
            for (int i = 0; i < DICING_.cntGroup; i++) {
                if (i <= DICING_.GroupCnt) {
                    clr = UTIL_.GetGridColor(DGV_SKIP_GROUP, 0, i);
                    DICING_.OldSkipGroup = DICING_.SkipGroup[i];
                    DICING_.SkipGroup[i] = clr == Color.Lime ? true : false;
                    FileWR_.Wrtie_DicingSkipGroup(i);
                }
                else DICING_.SkipGroup[i] = false;
            }
            for (int i = 0; i < DICING_.cntCh; i++) {
                if (i <= DICING_.ChannelCnt) {
                    if (i == iChannel) {
                        DICING_.OldSaw = DICING_.Saw[iChannel];
                        //SPINDLE RPM
                        DATA_.iMANUAL.double_1 = Convert.ToDouble(LBL_CH_Z1_RPM.Text);
                        DATA_.iMANUAL.double_2 = Convert.ToDouble(LBL_CH_Z2_RPM.Text);
                        Iverter.InterlockRPM(ref DATA_.iMANUAL.double_1, ref DATA_.iMANUAL.double_2);
                        LBL_CH_Z1_RPM.Text = DATA_.iMANUAL.double_1.ToString();
                        LBL_CH_Z2_RPM.Text = DATA_.iMANUAL.double_2.ToString();
                        DICING_.Saw[iChannel].Z1_RPM = Convert.ToDouble(LBL_CH_Z1_RPM.Text);
                        DICING_.Saw[iChannel].Z2_RPM = Convert.ToDouble(LBL_CH_Z2_RPM.Text);
                        //CUT LINE SKIP
                        DICING_.Saw[iChannel].SkipFirst = Convert.ToInt16(LBL_CUT_SKIP_FIRST_LINE.Text);
                        DICING_.Saw[iChannel].SkipLast = int.Parse(LBL_CUT_SKIP_LAST_LINE.Text);
                        DICING_.Saw[iChannel].AllSkip = ChkChannalSkip.Checked;
                        //CUT LINE ADD
                        DICING_.Saw[iChannel].AddFirst = int.Parse(LBL_CUT_ADD_FIRST_LINE.Text);
                        DICING_.Saw[iChannel].AddLast = int.Parse(LBL_CUT_ADD_LAST_LINE.Text);
                        //CUTTING PARAMETER
                        DICING_.Saw[iChannel].Mode = CMB_CH_PARA_MODE.SelectedIndex;
                        DICING_.Saw[iChannel].Dir = CMB_CH_PARA_DIR.SelectedIndex;
                        DICING_.Saw[iChannel].Speed = double.Parse(LBL_CH_PARA_SPEED.Text);
                        DICING_.Saw[iChannel].Pitch = double.Parse(LBL_CH_PARA_CUTTING_PITCH.Text);
                        DICING_.Saw[iChannel].CuttingLine = int.Parse(LBL_CH_PARA_CUTTING_PITCH_INDEX.Text);
                        DICING_.Saw[iChannel].AlingJump = int.Parse(LBL_CH_PARA_Align_Jump.Text);
                        DICING_.Saw[iChannel].Ditance = double.Parse(LBL_CH_PARA_DICING_DISTANCE.Text);
                        DICING_.Saw[iChannel].Total = int.Parse(LBL_CH_PARA_TOTALCUTLINE.Text);
                        DICING_.Saw[iChannel].MutiCutMode = ChkMutiCuttingMode.Checked;
                        DICING_.Saw[iChannel].SecondCuttingPitch = double.Parse(LBL_CH_PARA_CUTTING_SECOND_PITCH.Text);
                        DICING_.Saw[iChannel].SecondCuttingLine = int.Parse(LBL_CH_PARA_CUTTING_SECOND_PITCH_INDEX.Text);
                        ////MutiCuttingMode일 경우 total 수량 확인 인터락 ! -> 자동 연산하여 입력으로 변경
                        if (DICING_.Saw[iChannel].MutiCutMode) {
                            int nMutiCut1 = DICING_.Saw[iChannel].CuttingLine;
                            int nMutiCut2 = DICING_.Saw[iChannel].SecondCuttingLine;
                            int nTotalCut = nMutiCut1 + (nMutiCut2 * 2);
                            //if (int.Parse(LBL_CH_PARA_TOTALCUTLINE.Text) != nTotalCut){
                            //    // muti cutting 수량 확인 후 다시 저장 바랍니다!.
                            //    string ChkMutiCutCount = DATA_.MCLanguage == (int)eLanguage.KOREA ? "멀티 컷팅 모드에서 컷팅 전체 수량 일치 하지 않습니다. 다시 확인 후 저장 하셔야 합니다. !" : "Not save muti-cut mode total cutting count fail !";
                            //    MessageBox.Show(ChkMutiCutCount);
                            //    return;
                            //}
                            if (CMC.Is[CMC.UseCalMutiCutCount] == (int)eUSE.Use) {
                                LBL_CH_PARA_TOTALCUTLINE.Text = nTotalCut.ToString();
                            }
                        }
                        //CUTTING LINE CHECK
                        DICING_.Saw[iChannel].InspectionLine = Convert.ToInt16(LBL_INSPCTION_LINE.Text);  //HK 추가 190516 -> 채널별 컷팅 라인 검사 기능
                        //KERF LINE VIEW PITCH
                        DICING_.Saw[iChannel].KerfLineViewPitch = Convert.ToDouble(LBL_KERF_LINE_VIEW_PITCH.Text);
                        //MANUAL BLADE DOWN
                        DICING_.Saw[iChannel].ManualDownIndexZ1 = int.Parse(lbZ1_MANUAL_BLADE_COUNT.Text);
                        DICING_.Saw[iChannel].ManualDownIndexZ2 = int.Parse(lbZ2_MANUAL_BLADE_COUNT.Text);
                        DICING_.Saw[iChannel].ManualDownPitchZ1 = cbxZ1_MANUAL_BLADE_DOWN_PITCH.SelectedIndex;
                        DICING_.Saw[iChannel].ManualDownPitchZ2 = cbxZ2_MANUAL_BLADE_DOWN_PITCH.SelectedIndex;
                        //ALIGN OFFSET
                        DICING_.Saw[iChannel].YOffset1 = double.Parse(LBL_CH_Yoffset.Text);
                        DICING_.Saw[iChannel].YOffset2 = double.Parse(LBL_CH_Yoffset2.Text);
                        DICING_.Saw[iChannel].YIndexOffset1 = double.Parse(LBL_CH_Y2offset.Text);
                        DICING_.Saw[iChannel].YIndexOffset2 = double.Parse(LBL_CH_Y2offset2.Text);
                        //CENTER ALIGN
                        DICING_.Saw[iChannel].CenterAlignCount = CMB_CENTER_ALIGN_COUNT.SelectedIndex;
                        DICING_.Saw[iChannel].CenterAlignIndex[0] = int.Parse(LBL_CENTER_ALIGN_INDEX_1.Text);
                        DICING_.Saw[iChannel].CenterAlignIndex[1] = int.Parse(LBL_CENTER_ALIGN_INDEX_2.Text);
                        DICING_.Saw[iChannel].CenterAlignIndex[2] = int.Parse(LBL_CENTER_ALIGN_INDEX_3.Text);
                        DICING_.Saw[iChannel].CenterAlignIndex[3] = int.Parse(LBL_CENTER_ALIGN_INDEX_4.Text);
                        DICING_.Saw[iChannel].CenterAlignIndex[4] = int.Parse(LBL_CENTER_ALIGN_INDEX_5.Text);

                    }
                }
            }
            FileWR_.Write_DicingData(iChannel);
            FileWR_.Read_DicingData();
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "다이싱 데이터 저장 완료" : "Save Dicing Data";
            MessageBox.Show(sLmsg);

            IniDicingText();
            Refresh_InfoGrid();
            FileWR_.GetDicingTotalCount();
            LogWR_.InfoDicingChanelPara();
        }
        #endregion "다이싱 데이터"

        private void NewBladeData_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            DEF.TenKeyOption = true;
            string msg = (string)lbl.Tag;
            UTIL_.OpenKeypad_Label(msg, ref lbl, DEF.TenKeyOption);
        }

        private void ClickEvent_OpenTenkey(object sender, EventArgs e) {
            Label lbl = (Label)sender;
            DEF.TenKeyOption = true;
            string msg = lbl.Tag.ToString();
            UTIL_.OpenKeypad_Label(msg, ref lbl, DEF.TenKeyOption);
        }

        private void ParaData_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            DEF.TenKeyOption = true;
            string msg;
            if (lbl.Tag.ToString() == "MC") msg = CMC.Name[lbl.TabIndex];
            else msg = CMD.Name[lbl.TabIndex];

            UTIL_.OpenKeypad_Label(msg, ref lbl, DEF.TenKeyOption);
            if (lbl.Name == "lblWarpage2")
            {
                if (50 < int.Parse(lbl.Text))
                {
                    MessageBox.Show("Index quantity is 8 or more, no input!");
                    lbl.Text = "50";
                }
                else if (0 >= int.Parse(lbl.Text))
                {
                    MessageBox.Show("Can't enter a value less than 2!");
                    lbl.Text = "2";
                }
            }
            if (lbl.Name == "lblWarpage5")
            {
                if (3 > int.Parse(lbl.Text))
                {
                    MessageBox.Show("MAEASURE Y DIR COUNT MIN = 3 / MAX = DICING SAW CUTTING COUNT");
                    lbl.Text = "3";
                }
            }
            if (lbl.Name == "lblWarpage6")
            {
                if (2 > int.Parse(lbl.Text))
                {
                    MessageBox.Show("MAEASURE X DIR COUNT MIN = 2");
                    lbl.Text = "2";
                }
                if (200 < int.Parse(lbl.Text))
                {
                    MessageBox.Show("MAEASURE X DIR COUNT MAX = 200");
                    lbl.Text = "200";
                }
            }
        }

        private void LBL_MDLPara_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string msg = CMD.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, false);
            lbl.BackColor = Color.White;
        }
        private void LBL_MCPara_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string msg = CMC.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, false);
            try
            {
                double dPara = 0;
                if (lbl.Name == "LBL_Z_CUTTING_READY_PITCH")
                {
                    dPara = double.Parse(lbl.Text);
                    if (dPara < 3)
                    {
                        lbl.Text = "3";
                        MessageBox.Show("Z CUTTING READY PITCH MIN VALUE = 3 !!");
                    }
                }
                if (lbl.Name == "lblSpec0")
                {
                    dPara = double.Parse(lbl.Text);
                    if (dPara > 0.5)
                    {
                        lbl.Text = "0.5";
                        MessageBox.Show("Th spec max value = 0.5 !!");
                    }
                }
                if (lbl.Name == "lblSpec1")
                {
                    dPara = double.Parse(lbl.Text);
                    if (dPara > 5)
                    {
                        lbl.Text = "5";
                        MessageBox.Show("Mark Align image th spec max value = 5 !!");
                    }
                }
            }
            catch (Exception ex)
            {
                LogWR_.SaveLogException("FRMDevice MCPara Fail", ex);
                lbl.BackColor = Color.White;
            }
            lbl.BackColor = Color.White;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;
            TEXT_SIZE.Text = CDbl.Is[CDbl.ProductSizeX].ToString() + "/" + CDbl.Is[CDbl.ProductSizeY].ToString();
            lblCLICK_SPEC.Text = BLADE_.Select.Spec;
            lblCLICK_SPINNER.Text = SPINNER_.Select.ID;
            lblCLICK_DESSING_ID.Text = DRESSING_.Select.ID;

            ChkWarpage3.Visible = eLogLevel.ENG < DATA_.eLoginLevel ? true : false;
            if (bVIEW)
            {
                if (DATA_.eLoginLevel == eLogLevel.OP) VIEW(false);
                else VIEW(true);
                bVIEW = false;
            }
            if (iChannel >= 0)
            {
                LBL_CH_PARA_CUTTING_PITCH_INDEX.Enabled = DICING_.Saw[iChannel].MutiCutMode ? true : false;
                LBL_CH_PARA_CUTTING_SECOND_PITCH.Enabled = DICING_.Saw[iChannel].MutiCutMode ? true : false;
                LBL_CH_PARA_CUTTING_SECOND_PITCH_INDEX.Enabled = DICING_.Saw[iChannel].MutiCutMode ? true : false;
                bCuttingCount.Enabled = DICING_.Saw[iChannel].MutiCutMode ? true : false;
            }
            if (DICING_.Saw[iChannel].MutiCutMode)
            {
                lCutLength.Text = (DICING_.Saw[iChannel].Pitch + (DICING_.Saw[iChannel].SecondCuttingPitch * DICING_.Saw[iChannel].SecondCuttingLine) + (DICING_.Saw[iChannel].Pitch * DICING_.Saw[iChannel].SecondCuttingLine)).ToString();
            }
            else
            {
                lCutLength.Text = (DICING_.Saw[iChannel].Pitch * DICING_.Saw[iChannel].Total).ToString();
            }

            lbBladeUseCycleFileName.Text = BLADE_.CurBladeUseCycleFile;
            DisplayFDC();
            timer.Enabled = true;
        }
        void DisplayFDC()
        {
            try
            {
                if (dgvCTQPARA.RowCount > 0)
                {
                    for (int i = 0; i < dgvCTQPARA.RowCount - 1; i++)
                    {
                        dgvCTQPARA[3, 1 + i].Value = FDC.DATA_FDC[i].Value;
                    }
                }
            }
            catch { }
        }
        void VIEW(bool bFLOG)
        {
            //다이싱 CUTTING MODE는 모든 사용자 가능하게
            GBX_DICING_OPTION.Enabled = bFLOG;
            groupBox3.Enabled = bFLOG;
            groupBox5.Enabled = bFLOG;

            GBX_DICING_RECIPE.Enabled = true;
            GBX_CHANNEL_SPEED.Enabled = bFLOG;
            GBX_CUT_LINE_SKIP.Enabled = bFLOG;
            GBX_CUT_LINE_ADD.Enabled = bFLOG;
            GBX_CUTTING_LINE_CHECK.Enabled = bFLOG;
            GBX_CHANNEL_OFFSET.Enabled = bFLOG;
            CMB_CH_PARA_DIR.Enabled = bFLOG;
            LBL_CH_PARA_SPEED.Enabled = bFLOG;
            LBL_CH_PARA_CUTTING_PITCH.Enabled = bFLOG;
            LBL_CH_PARA_Align_Jump.Enabled = bFLOG;
            LBL_CH_PARA_TOTALCUTLINE.Enabled = bFLOG;
            LBL_CH_PARA_DICING_DISTANCE.Enabled = bFLOG;

            //블레이드 변경은 모든 사용 가능하게
            groupBox8.Enabled = true;
            gridBladeList.Enabled = true;
            grdCurrentBlade.Enabled = true;

            DBV_BladeDetail.Enabled = true;
            DBVModifyBarTickness.Enabled = true;

            gridDESSING.Enabled = bFLOG;
            gridDressingList.Enabled = bFLOG;

            lblCURRENT_DRESSING_ID.Enabled = bFLOG;
            lblCURRENT_DRESSING_TOTAL.Enabled = bFLOG;

            txtADD_SPINNER_ID.Enabled = bFLOG;
            txtADD_SPINNER_TOTAL.Enabled = bFLOG;
            pnlADD_SPINNER.Enabled = bFLOG;

            gridSpinnerList.Enabled = bFLOG;

            tclRECIPE.Enabled = bFLOG;

            btnSaveAs.Enabled = bFLOG;
            btnDEL.Enabled = bFLOG;
            btnNEWFOLDER.Enabled = bFLOG;
        }
    }
}