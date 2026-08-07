using LIB_.DEFINE;
using NDS_7200E.RESOURCE;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class FRMMTTeaching : Form
    {
        public bool bVIEW = false;
        public int SelectStageXAxis = CM.TableX1;
        public int SelectStageTAxis = CM.TableT1;
        public int SelectSpindleYAxis = CM.SpindleY1;
        public int SelectSpindleZAxis = CM.SpindleZ1;
        Label[] lbLDStackPos;
        Label[] lbULDStackPos;
        Label[] lbLDPkPosY;
        Label[] lbLDPkPosZ;
        Label[] lbULDPkPosY;
        Label[] lbULDPkPosZ;
        Label[] lbAlignPosY;
        Label[] lbAlignPosZ;
        Label[] lbStagePosX;
        Label[] lbStagePosT;
        Label[] lbSpindlePosY;
        Label[] lbSpindlePosZ;
        Label[] lbSpinnerPos;
        Label[] lbNozllePos;
        Button BTN;
        Label LBL;

        public FRMMTTeaching()
        {
            InitializeComponent();

            #region >> LD STACKER
            btnLDJogCCW.TabIndex = CM.LDStacker;
            btnLDJogCW.TabIndex = CM.LDStacker;
            btnLDStackerSvOn.TabIndex = CM.LDStacker;

            lbLDStackPos = new Label[] { lbLDStacker_0, lbLDStacker_1, lbLDStacker_2 };
            lbLDStacker_0.TabIndex = CM.pRdy;
            lbLDStacker_1.TabIndex = CM.pBtmChecking;
            lbLDStacker_2.TabIndex = CM.pTopChecking;
            #endregion
            #region >> ULD STACKER
            btnULDJogCCW.TabIndex = CM.ULDStacker;
            btnULDJogCW.TabIndex = CM.ULDStacker;
            btnULDStackerSvOn.TabIndex = CM.ULDStacker;

            lbULDStackPos = new Label[] { lbULDStacker_0, lbULDStacker_1, lbULDStacker_2 };
            lbULDStacker_0.TabIndex = CM.pRdy;
            lbULDStacker_1.TabIndex = CM.pBtmChecking;
            lbULDStacker_2.TabIndex = CM.pTopChecking;
            #endregion
            #region >> LD PICKER
            btnLDPkYJogCCW.TabIndex = CM.LDPkY;
            btnLDPkYJogCW.TabIndex = CM.LDPkY;
            btnLDPkZJogCCW.TabIndex = CM.LDPkZ;
            btnLDPkZJogCW.TabIndex = CM.LDPkZ;
            btnLDPkYSvOn.TabIndex = CM.LDPkY;
            btnLDPkZSvOn.TabIndex = CM.LDPkZ;

            lbLDPkPosY = new Label[] { lbLDPkrX_0, lbLDPkrX_1, lbLDPkrX_2, lbLDPkrX_3, lbLDPkrX_4, lbLDPkrX_5 };
            lbLDPkPosZ = new Label[] { lbLDPkrZ_0, lbLDPkrZ_1, lbLDPkrZ_2, lbLDPkrZ_3, lbLDPkrZ_4, lbLDPkrZ_5 };

            lbLDPkrX_0.TabIndex = CM.pRdy; lbLDPkrZ_0.TabIndex = CM.pRdy;
            lbLDPkrX_1.TabIndex = CM.pPic_LD; lbLDPkrZ_1.TabIndex = CM.pPic_LD;
            lbLDPkrX_2.TabIndex = CM.pSheetCheck; lbLDPkrZ_2.TabIndex = CM.pSheetCheck;
            lbLDPkrX_3.TabIndex = CM.pCenterPreCam; lbLDPkrZ_3.TabIndex = CM.pCenterPreCam;
            lbLDPkrX_4.TabIndex = CM.pPlc_Stage1; lbLDPkrZ_4.TabIndex = CM.pPlc_Stage1;
            lbLDPkrX_5.TabIndex = CM.pPlc_Stage2; lbLDPkrZ_5.TabIndex = CM.pPlc_Stage2;
            #endregion
            #region >> ULD PICKER
            btnULDPkYJogCCW.TabIndex = CM.ULDPkY;
            btnULDPkYJogCW.TabIndex = CM.ULDPkY;
            btnULDPkZJogCCW.TabIndex = CM.ULDPkZ;
            btnULDPkZJogCW.TabIndex = CM.ULDPkZ;
            btnULDPkYSvOn.TabIndex = CM.ULDPkY;
            btnULDPkZSvOn.TabIndex = CM.ULDPkZ;

            lbULDPkPosY = new Label[] { lbULDPkrX_0, lbULDPkrX_1, lbULDPkrX_2, lbULDPkrX_3, lbULDPkrX_4, lbULDPkrX_5, lbULDPkrX_6, lbULDPkrX_7, lbULDPkrX_8 };
            lbULDPkPosZ = new Label[] { lbULDPkrZ_0, lbULDPkrZ_1, lbULDPkrZ_2, lbULDPkrZ_3, lbULDPkrZ_4, lbULDPkrZ_5, lbULDPkrZ_6, lbULDPkrZ_7, lbULDPkrZ_8 };

            lbULDPkrX_0.TabIndex = CM.pRdy;                 lbULDPkrZ_0.TabIndex = CM.pRdy;
            lbULDPkrX_1.TabIndex = CM.pPic_Stage1;          lbULDPkrZ_1.TabIndex = CM.pPic_Stage1;
            lbULDPkrX_2.TabIndex = CM.pPic_Stage2;          lbULDPkrZ_2.TabIndex = CM.pPic_Stage2;
            lbULDPkrX_3.TabIndex = CM.pPicPlc_Cleaner;      lbULDPkrZ_3.TabIndex = CM.pPicPlc_Cleaner;
            lbULDPkrX_4.TabIndex = CM.pPlc_ULD;             lbULDPkrZ_4.TabIndex = CM.pPlc_ULD;
            lbULDPkrX_5.TabIndex = CM.pCleaningStart;       lbULDPkrZ_5.TabIndex = CM.pCleaningStart;
            lbULDPkrX_6.TabIndex = CM.pCleaningEnd;         lbULDPkrZ_6.TabIndex = CM.pCleaningEnd;
            lbULDPkrX_7.TabIndex = CM.pULDPkCleaningStart;  lbULDPkrZ_7.TabIndex = CM.pULDPkCleaningStart;
            lbULDPkrX_8.TabIndex = CM.pULDPkCleaningEnd;    lbULDPkrZ_8.TabIndex = CM.pULDPkCleaningEnd;

            lblUnloaderPickerPickUpOffsetUpPitch.TabIndex = CMC.ULDPkPickUpOffsetPitch;
            lblUnloaderPickerBarCleanningSpeed.TabIndex = CMC.ULDPkrBarCleanningSpeed;
            #endregion
            #region >> MAPPING ALIGN
            btnAlignYJogCCW.TabIndex = CM.AlignY;
            btnAlignYJogCW.TabIndex = CM.AlignY;
            btnAlignZJogCCW.TabIndex = CM.AlignZ;
            btnAlignZJogCW.TabIndex = CM.AlignZ;
            btnAlignYSvOn.TabIndex = CM.AlignY;
            btnAlignZSvOn.TabIndex = CM.AlignZ;

            lbAlignPosY = new Label[] { lbMappingAlignY_0, lbMappingAlignY_1, lbMappingAlignY_2, lbMappingAlignY_3, lbMappingAlignY_4, lbMappingAlignY_5, lbMappingAlignY_6 };
            lbAlignPosZ = new Label[] { lbMappingAlignZ_0, lbMappingAlignZ_1, lbMappingAlignZ_2, lbMappingAlignZ_3, lbMappingAlignZ_4, lbMappingAlignZ_5, lbMappingAlignZ_6 };

            lbMappingAlignY_0.TabIndex = CM.pRdy; lbMappingAlignZ_0.TabIndex = CM.pRdy;
            lbMappingAlignY_1.TabIndex = CM.pStage1_Center; lbMappingAlignZ_1.TabIndex = CM.pStage1_Center;
            lbMappingAlignY_2.TabIndex = CM.pStage2_Center; lbMappingAlignZ_2.TabIndex = CM.pStage2_Center;
            lbMappingAlignY_3.TabIndex = CM.pStage1_WarpageSensorContack; lbMappingAlignZ_3.TabIndex = CM.pStage1_WarpageSensorContack;
            lbMappingAlignY_4.TabIndex = CM.pStage2_WarpageSensorContack; lbMappingAlignZ_4.TabIndex = CM.pStage2_WarpageSensorContack;
            lbMappingAlignY_5.TabIndex = CM.pStage1_CheckPoint; lbMappingAlignZ_5.TabIndex = CM.pStage1_CheckPoint;
            lbMappingAlignY_6.TabIndex = CM.pStage2_CheckPoint; lbMappingAlignZ_6.TabIndex = CM.pStage2_CheckPoint;
            #endregion
            #region >> STAGE
            btnStageTJogCCW.TabIndex = SelectStageTAxis;
            btnStageTJogCW.TabIndex = SelectStageTAxis;
            btnStageXJogCCW.TabIndex = SelectStageXAxis;
            btnStageXJogCW.TabIndex = SelectStageXAxis;
            btnStageTSvOn.TabIndex = SelectStageTAxis;
            btnStageXSvOn.TabIndex = SelectStageXAxis;

            lbStagePosX = new Label[] { lbStageX_0, lbStageX_1, lbStageX_2, lbStageX_3, lbStageX_4, lbStageX_5, lbStageX_6, lbStageX_7, lbStageX_8 };
            lbStagePosT = new Label[] { lbStageT_0, lbStageT_1, lbStageT_2, lbStageT_3, lbStageT_4, lbStageT_5, lbStageT_6, lbStageT_7, lbStageT_8 };

            lbStageX_0.TabIndex = CM.pRdy; lbStageT_0.TabIndex = CM.pRdy;
            lbStageX_1.TabIndex = CM.pLoadingUnloading; lbStageT_1.TabIndex = CM.pLoadingUnloading;
            lbStageX_2.TabIndex = CM.pMappingCam_StageCenter; lbStageT_2.TabIndex = CM.pMappingCam_StageCenter;
            lbStageX_3.TabIndex = CM.pSpindle1Cam_StageCenter; lbStageT_3.TabIndex = CM.pSpindle1Cam_StageCenter;
            lbStageX_4.TabIndex = CM.pSpindle2Cam_StageCenter; lbStageT_4.TabIndex = CM.pSpindle2Cam_StageCenter;
            lbStageX_5.TabIndex = CM.pSpindleCheckConteck0; lbStageT_5.TabIndex = CM.pSpindleCheckConteck0;
            lbStageX_6.TabIndex = CM.pSpindleCheckConteck1; lbStageT_6.TabIndex = CM.pSpindleCheckConteck1;
            lbStageX_7.TabIndex = CM.pSpindleDressing; lbStageT_7.TabIndex = CM.pSpindleDressing;
            lbStageX_8.TabIndex = CM.pWarpageCheckContack; lbStageT_8.TabIndex = CM.pWarpageCheckContack;

            lbOptionParaStageX_0.TabIndex = CMC.StX1_CheckPointPos;
            lbOptionParaStageT_0.TabIndex = CMC.StT1_CheckPointPos;

            lbOptionParaSpindleZ_0.TabIndex = CMC.StanderdBladeOD;
            #endregion
            #region >> SPINDLE
            btnSpindleYJogCCW.TabIndex = SelectSpindleYAxis;
            btnSpindleYJogCW.TabIndex = SelectSpindleYAxis;
            btnSpindleZJogCCW.TabIndex = SelectSpindleZAxis;
            btnSpindleZJogCW.TabIndex = SelectSpindleZAxis;
            btnSpindleYSvOn.TabIndex = SelectSpindleYAxis;
            btnSpindleZSvOn.TabIndex = SelectSpindleZAxis;

            lbSpindlePosY = new Label[] { lbSpindleY_0, lbSpindleY_1, lbSpindleY_2, lbSpindleY_3, lbSpindleY_4, lbSpindleY_5, lbSpindleY_6, lbSpindleY_7, lbSpindleY_8, lbSpindleY_9 };
            lbSpindlePosZ = new Label[] { lbSpindleZ_0, lbSpindleZ_1, lbSpindleZ_2, lbSpindleZ_3, lbSpindleZ_4, lbSpindleZ_5, lbSpindleZ_6, lbSpindleZ_7, lbSpindleZ_8, lbSpindleZ_9 };

            lbSpindleY_0.TabIndex = CM.pRdy; lbSpindleZ_0.TabIndex = CM.pRdy;
            lbSpindleY_1.TabIndex = CM.pStage1_Center; lbSpindleZ_1.TabIndex = CM.pStage1_Center;
            lbSpindleY_2.TabIndex = CM.pStage2_Center; lbSpindleZ_2.TabIndex = CM.pStage2_Center;
            lbSpindleY_3.TabIndex = CM.pNonConteck; lbSpindleZ_3.TabIndex = CM.pNonConteck;
            lbSpindleY_4.TabIndex = CM.pStage1CheckConteck0; lbSpindleZ_4.TabIndex = CM.pStage1CheckConteck0;
            lbSpindleY_5.TabIndex = CM.pStage2CheckConteck0; lbSpindleZ_5.TabIndex = CM.pStage2CheckConteck0;
            lbSpindleY_6.TabIndex = CM.pStage1CheckConteck1; lbSpindleZ_6.TabIndex = CM.pStage1CheckConteck1;
            lbSpindleY_7.TabIndex = CM.pStage2CheckConteck1; lbSpindleZ_7.TabIndex = CM.pStage2CheckConteck1;
            lbSpindleY_8.TabIndex = CM.pStage1DressingSPStart; lbSpindleZ_8.TabIndex = CM.pStage1DressingSPStart;
            lbSpindleY_9.TabIndex = CM.pStage2DressingSPStart; lbSpindleZ_9.TabIndex = CM.pStage2DressingSPStart;
            #endregion
            #region >> CLEANER
            btnSpinnerJogCCW.TabIndex = CM.Spinner;
            btnSpinnerJogCW.TabIndex = CM.Spinner;
            btnNozzleJogCCW.TabIndex = CM.Nozzle;
            btnNozzleJogCW.TabIndex = CM.Nozzle;
            btnSpinnerSvOn.TabIndex = CM.Spinner;
            btnNozzleSvOn.TabIndex = CM.Nozzle;

            lbSpinnerPos = new Label[] { lbSpinner_0 };
            lbNozllePos = new Label[] { lbNozzle_0, lbNozzle_1 };

            lbSpinner_0.TabIndex = CM.pRdy;

            lbNozzle_0.TabIndex = CM.pRdy;
            lbNozzle_1.TabIndex = CM.pCleanStageCenter;
            #endregion
        }

        public void SetAxis()
        {
            SelectStageXAxis = rdoStage_1.Checked ? CM.TableX1 : CM.TableX2;
            SelectStageTAxis = rdoStage_1.Checked ? CM.TableT1 : CM.TableT2;
            lbOptionParaStageX_0.TabIndex = rdoStage_1.Checked ? CMC.StX1_CheckPointPos : CMC.StX2_CheckPointPos;
            lbOptionParaStageT_0.TabIndex = rdoStage_1.Checked ? CMC.StT1_CheckPointPos : CMC.StT2_CheckPointPos;

            SelectSpindleYAxis = rdoSpindle_1.Checked ? CM.SpindleY1 : CM.SpindleY2;
            SelectSpindleZAxis = rdoSpindle_1.Checked ? CM.SpindleZ1 : CM.SpindleZ2;

            btnStageTJogCCW.TabIndex = SelectStageTAxis;
            btnStageTJogCW.TabIndex = SelectStageTAxis;
            btnStageXJogCCW.TabIndex = SelectStageXAxis;
            btnStageXJogCW.TabIndex = SelectStageXAxis;
            btnStageTSvOn.TabIndex = SelectStageTAxis;
            btnStageXSvOn.TabIndex = SelectStageXAxis;

            btnSpindleYJogCCW.TabIndex = SelectSpindleYAxis;
            btnSpindleYJogCW.TabIndex = SelectSpindleYAxis;
            btnSpindleZJogCCW.TabIndex = SelectSpindleZAxis;
            btnSpindleZJogCW.TabIndex = SelectSpindleZAxis;
            btnSpindleYSvOn.TabIndex = SelectSpindleYAxis;
            btnSpindleZSvOn.TabIndex = SelectSpindleZAxis;

            TeachView();
        }
        private void SelectAxis_Click(object sender, EventArgs e) { SetAxis(); }

        private void swStop_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtStop] = false; }
        private void swStop_MouseDown(object sender, MouseEventArgs e)
        {
            CDI.Is[CDI.VtStop] = true;
            CBit.Is[CBit.ManualCleanStop] = true;
            CInt.Is[CInt.OffNumber] = CDI.VtStop;
            F.Auto.tmrOffStopBit.Enabled = true;
        }

        private void FRMMTTeaching_Activated(object sender, EventArgs e) { TeachView(); }
        private void FRMMTTeaching_Load(object sender, EventArgs e)
        {
            INI();
            tclMTTeaching.DrawMode = TabDrawMode.OwnerDrawFixed;
        }

        public void SetTextLanguage()
        {
            swStop.Text = Str.STOP;
            btnSave.Text = Str.SAVE;

            gbxJogSpd.Text = Str.gbxJogSpd;
            rbnJogSpd_Low.Text = Str.rbnJogSpd_Low;
            rbnJogSpd_Middle.Text = Str.rbnJogSpd_Middle;
            rbnJogSpd_High.Text = Str.rbnJogSpd_High;
            CHK_USE_INC.Text = Str.CHK_USE_INC;
            swMotorSelect.Text = Str.swMotorSelect;

            gbxLDStacker.Text = Str.gbxLDStacker;
            gbxULDStacker.Text = Str.gbxULDStacker;
            gbxLDPicker.Text = Str.gbxLDPicker;
            gbxULDPicker.Text = Str.gbxULDPicker;
            gbxStage.Text = Str.gbxStage;
            gbxSpindle.Text = Str.gbxSpindle;
            gbxMappingCam.Text = Str.gbxMappingCam;
            gbxSpinner.Text = Str.gbxSpinner;
            gbxNozzle.Text = Str.gbxNozzle;
            gbxSelectStage.Text = Str.gbxSelectStage;
            gbxSelectSpindle.Text = Str.gbxSelectSpindle;
            rdoStage_1.Text = Str.STAGE1;
            rdoStage_2.Text = Str.STAGE2;
            rdoSpindle_1.Text = Str.SPINDLE1;
            rdoSpindle_2.Text = Str.SPINDLE2;

            lbJobStackerAxis.Text = Str.lbJobStackerAxis;
            lbJobLoaderPickerAxis.Text = Str.lbJobLoaderPickerAxis;
            lbJobULDPickerAxis.Text = Str.lbJobULDPickerAxis;
            lbJobMappingCamAxis.Text = Str.lbJobMappingCamAxis;
            lbJobStageAxis.Text = Str.lbJobStageAxis;
            lbJobSpindleAxis.Text = Str.lbJobSpindleAxis;
            lbJobSpinnerAxis.Text = Str.lbJobSpinnerAxis;
            lbJobNozzleAxis.Text = Str.lbJobNozzleAxis;

            lblLDPkr_0.Text = Str.lblLDPkr_0;
            lblLDPkr_1.Text = Str.lblLDPkr_1;
            lblLDPkr_2.Text = Str.lblLDPkr_2;
            lblLDPkr_3.Text = Str.lblLDPkr_3;
            lblLDPkr_4.Text = Str.lblLDPkr_4;
            lblLDPkr_5.Text = Str.lblLDPkr_5;
            lblLDStacker_0.Text = Str.lblLDStacker_0;
            lblLDStacker_1.Text = Str.lblLDStacker_1;
            lblLDStacker_2.Text = Str.lblLDStacker_2;
            lblULDPkr_0.Text = Str.lblULDPkr_0;
            lblULDPkr_1.Text = Str.lblULDPkr_1;
            lblULDPkr_2.Text = Str.lblULDPkr_2;
            lblULDPkr_3.Text = Str.lblULDPkr_3;
            lblULDPkr_4.Text = Str.lblULDPkr_4;
            lblULDPkr_5.Text = Str.lblULDPkr_5;
            lblULDPkr_6.Text = Str.lblULDPkr_6;
            lblULDStacker_0.Text = Str.lblULDStacker_0;
            lblULDStacker_1.Text = Str.lblULDStacker_1;
            lblULDStacker_2.Text = Str.lblULDStacker_2;

            lblNozzle_0.Text = Str.lblNozzle_0;
            lblNozzle_1.Text = Str.lblNozzle_1;
            lblSpinner_0.Text = Str.lblSpinner_0;

            lblStage_0.Text = Str.lblStage_0;
            lblStage_1.Text = Str.lblStage_1;
            lblStage_2.Text = Str.lblStage_2;
            lblStage_3.Text = Str.lblStage_3;
            lblStage_4.Text = Str.lblStage_4;
            lblStage_5.Text = Str.lblStage_5;
            lblStage_6.Text = Str.lblStage_6;
            lblStage_7.Text = Str.lblStage_7;
            lblStage_8.Text = Str.lblStage_8;
            lblSpindle_0.Text = Str.lblSpindle_0;
            lblSpindle_1.Text = Str.lblSpindle_1;
            lblSpindle_2.Text = Str.lblSpindle_2;
            lblSpindle_3.Text = Str.lblSpindle_3;
            lblSpindle_4.Text = Str.lblSpindle_4;
            lblSpindle_5.Text = Str.lblSpindle_5;
            lblSpindle_6.Text = Str.lblSpindle_6;
            lblSpindle_7.Text = Str.lblSpindle_7;
            lblSpindle_8.Text = Str.lblSpindle_8;
            lblSpindle_9.Text = Str.lblSpindle_9;

            lblMappingAlign_0.Text = Str.lblMappingAlign_0;
            lblMappingAlign_1.Text = Str.lblMappingAlign_1;
            lblMappingAlign_2.Text = Str.lblMappingAlign_2;
            lblMappingAlign_3.Text = Str.lblMappingAlign_3;
            lblMappingAlign_4.Text = Str.lblMappingAlign_4;
            lblMappingAlign_5.Text = Str.lblMappingAlign_5;
            lblMappingAlign_6.Text = Str.lblMappingAlign_6;

        }

        public void INI()
        {
            TeachView();
            SetAxis();

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            F.MT.bVIEW = true;
            F.MT.timer.Enabled = true;
            F.MT.Show();
        }
        private void swMotorSelect_Click(object sender, EventArgs e) { UTIL_.ViewMotorSelect(); }

        public void TeachView()
        {
            lbLDStacker_0.Text = CM.DATA[CM.LDStacker, lbLDStacker_0.TabIndex].Pos.ToString("N3");
            lbLDStacker_1.Text = CM.DATA[CM.LDStacker, lbLDStacker_1.TabIndex].Pos.ToString("N3");
            lbLDStacker_2.Text = CM.DATA[CM.LDStacker, lbLDStacker_2.TabIndex].Pos.ToString("N3");

            lbULDStacker_0.Text = CM.DATA[CM.ULDStacker, lbULDStacker_0.TabIndex].Pos.ToString("N3");
            lbULDStacker_1.Text = CM.DATA[CM.ULDStacker, lbULDStacker_1.TabIndex].Pos.ToString("N3");
            lbULDStacker_2.Text = CM.DATA[CM.ULDStacker, lbULDStacker_2.TabIndex].Pos.ToString("N3");

            lbLDPkrX_0.Text = CM.DATA[CM.LDPkY, lbLDPkrX_0.TabIndex].Pos.ToString("N3");
            lbLDPkrZ_0.Text = CM.DATA[CM.LDPkZ, lbLDPkrZ_0.TabIndex].Pos.ToString("N3");
            lbLDPkrX_1.Text = CM.DATA[CM.LDPkY, lbLDPkrX_1.TabIndex].Pos.ToString("N3");
            lbLDPkrZ_1.Text = CM.DATA[CM.LDPkZ, lbLDPkrZ_1.TabIndex].Pos.ToString("N3");
            lbLDPkrX_2.Text = CM.DATA[CM.LDPkY, lbLDPkrX_2.TabIndex].Pos.ToString("N3");
            lbLDPkrZ_2.Text = CM.DATA[CM.LDPkZ, lbLDPkrZ_2.TabIndex].Pos.ToString("N3");
            lbLDPkrX_3.Text = CM.DATA[CM.LDPkY, lbLDPkrX_3.TabIndex].Pos.ToString("N3");
            lbLDPkrZ_3.Text = CM.DATA[CM.LDPkZ, lbLDPkrZ_3.TabIndex].Pos.ToString("N3");
            lbLDPkrX_4.Text = CM.DATA[CM.LDPkY, lbLDPkrX_4.TabIndex].Pos.ToString("N3");
            lbLDPkrZ_4.Text = CM.DATA[CM.LDPkZ, lbLDPkrZ_4.TabIndex].Pos.ToString("N3");
            lbLDPkrX_5.Text = CM.DATA[CM.LDPkY, lbLDPkrX_5.TabIndex].Pos.ToString("N3");
            lbLDPkrZ_5.Text = CM.DATA[CM.LDPkZ, lbLDPkrZ_5.TabIndex].Pos.ToString("N3");

            lbULDPkrX_0.Text = CM.DATA[CM.ULDPkY, lbULDPkrX_0.TabIndex].Pos.ToString("N3");
            lbULDPkrX_1.Text = CM.DATA[CM.ULDPkY, lbULDPkrX_1.TabIndex].Pos.ToString("N3");
            lbULDPkrX_2.Text = CM.DATA[CM.ULDPkY, lbULDPkrX_2.TabIndex].Pos.ToString("N3");
            lbULDPkrX_3.Text = CM.DATA[CM.ULDPkY, lbULDPkrX_3.TabIndex].Pos.ToString("N3");
            lbULDPkrX_4.Text = CM.DATA[CM.ULDPkY, lbULDPkrX_4.TabIndex].Pos.ToString("N3");
            lbULDPkrX_5.Text = CM.DATA[CM.ULDPkY, lbULDPkrZ_5.TabIndex].Pos.ToString("N3");
            lbULDPkrX_6.Text = CM.DATA[CM.ULDPkY, lbULDPkrZ_6.TabIndex].Pos.ToString("N3");
            lbULDPkrX_7.Text = CM.DATA[CM.ULDPkY, lbULDPkrZ_7.TabIndex].Pos.ToString("N3");
            lbULDPkrX_8.Text = CM.DATA[CM.ULDPkY, lbULDPkrZ_8.TabIndex].Pos.ToString("N3");

            lbULDPkrZ_0.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_0.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_1.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_1.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_2.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_2.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_3.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_3.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_4.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_4.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_5.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_5.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_6.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_6.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_7.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_7.TabIndex].Pos.ToString("N3");
            lbULDPkrZ_8.Text = CM.DATA[CM.ULDPkZ, lbULDPkrZ_8.TabIndex].Pos.ToString("N3");

            lblUnloaderPickerPickUpOffsetUpPitch.Text = CMC.Is[CMC.ULDPkPickUpOffsetPitch].ToString("N3");
            lblUnloaderPickerBarCleanningSpeed.Text = CMC.Is[CMC.ULDPkrBarCleanningSpeed].ToString("N3");

            lbMappingAlignY_0.Text = CM.DATA[CM.AlignY, lbMappingAlignY_0.TabIndex].Pos.ToString("N3");
            lbMappingAlignZ_0.Text = CM.DATA[CM.AlignZ, lbMappingAlignZ_0.TabIndex].Pos.ToString("N3");
            lbMappingAlignY_1.Text = CM.DATA[CM.AlignY, lbMappingAlignY_1.TabIndex].Pos.ToString("N3");
            lbMappingAlignZ_1.Text = CM.DATA[CM.AlignZ, lbMappingAlignZ_1.TabIndex].Pos.ToString("N3");
            lbMappingAlignY_2.Text = CM.DATA[CM.AlignY, lbMappingAlignY_2.TabIndex].Pos.ToString("N3");
            lbMappingAlignZ_2.Text = CM.DATA[CM.AlignZ, lbMappingAlignZ_2.TabIndex].Pos.ToString("N3");
            lbMappingAlignY_3.Text = CM.DATA[CM.AlignY, lbMappingAlignY_3.TabIndex].Pos.ToString("N3");
            lbMappingAlignZ_3.Text = CM.DATA[CM.AlignZ, lbMappingAlignZ_3.TabIndex].Pos.ToString("N3");
            lbMappingAlignY_4.Text = CM.DATA[CM.AlignY, lbMappingAlignY_4.TabIndex].Pos.ToString("N3");
            lbMappingAlignZ_4.Text = CM.DATA[CM.AlignZ, lbMappingAlignZ_4.TabIndex].Pos.ToString("N3");
            lbMappingAlignY_5.Text = CM.DATA[CM.AlignY, lbMappingAlignY_5.TabIndex].Pos.ToString("N3");
            lbMappingAlignZ_5.Text = CM.DATA[CM.AlignZ, lbMappingAlignZ_5.TabIndex].Pos.ToString("N3");
            lbMappingAlignY_6.Text = CM.DATA[CM.AlignY, lbMappingAlignY_6.TabIndex].Pos.ToString("N3");
            lbMappingAlignZ_6.Text = CM.DATA[CM.AlignZ, lbMappingAlignZ_6.TabIndex].Pos.ToString("N3");


            lbStageX_0.Text = CM.DATA[SelectStageXAxis, lbStageX_0.TabIndex].Pos.ToString("N3");
            lbStageT_0.Text = CM.DATA[SelectStageTAxis, lbStageT_0.TabIndex].Pos.ToString("N3");
            lbStageX_1.Text = CM.DATA[SelectStageXAxis, lbStageX_1.TabIndex].Pos.ToString("N3");
            lbStageT_1.Text = CM.DATA[SelectStageTAxis, lbStageT_1.TabIndex].Pos.ToString("N3");
            lbStageX_2.Text = CM.DATA[SelectStageXAxis, lbStageX_2.TabIndex].Pos.ToString("N3");
            lbStageT_2.Text = CM.DATA[SelectStageTAxis, lbStageT_2.TabIndex].Pos.ToString("N3");
            lbStageX_3.Text = CM.DATA[SelectStageXAxis, lbStageX_3.TabIndex].Pos.ToString("N3");
            lbStageT_3.Text = CM.DATA[SelectStageTAxis, lbStageT_3.TabIndex].Pos.ToString("N3");
            lbStageX_4.Text = CM.DATA[SelectStageXAxis, lbStageX_4.TabIndex].Pos.ToString("N3");
            lbStageT_4.Text = CM.DATA[SelectStageTAxis, lbStageT_4.TabIndex].Pos.ToString("N3");
            lbStageX_5.Text = CM.DATA[SelectStageXAxis, lbStageX_5.TabIndex].Pos.ToString("N3");
            lbStageT_5.Text = CM.DATA[SelectStageTAxis, lbStageT_5.TabIndex].Pos.ToString("N3");
            lbStageX_6.Text = CM.DATA[SelectStageXAxis, lbStageX_6.TabIndex].Pos.ToString("N3");
            lbStageT_6.Text = CM.DATA[SelectStageTAxis, lbStageT_6.TabIndex].Pos.ToString("N3");
            lbStageX_7.Text = CM.DATA[SelectStageXAxis, lbStageX_7.TabIndex].Pos.ToString("N3");
            lbStageT_7.Text = CM.DATA[SelectStageTAxis, lbStageT_7.TabIndex].Pos.ToString("N3");
            lbStageX_8.Text = CM.DATA[SelectStageXAxis, lbStageX_8.TabIndex].Pos.ToString("N3");
            lbStageT_8.Text = CM.DATA[SelectStageTAxis, lbStageT_8.TabIndex].Pos.ToString("N3");

            lbOptionParaStageX_0.Text = CMC.Is[lbOptionParaStageX_0.TabIndex].ToString("N3");
            lbOptionParaStageT_0.Text = CMC.Is[lbOptionParaStageT_0.TabIndex].ToString("N3");

            lbSpindleY_0.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_0.TabIndex].Pos.ToString("N3");
            lbSpindleZ_0.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_0.TabIndex].Pos.ToString("N3");
            lbSpindleY_1.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_1.TabIndex].Pos.ToString("N3");
            lbSpindleZ_1.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_1.TabIndex].Pos.ToString("N3");
            lbSpindleY_2.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_2.TabIndex].Pos.ToString("N3");
            lbSpindleZ_2.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_2.TabIndex].Pos.ToString("N3");
            lbSpindleY_3.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_3.TabIndex].Pos.ToString("N3");
            lbSpindleZ_3.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_3.TabIndex].Pos.ToString("N3");
            lbSpindleY_4.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_4.TabIndex].Pos.ToString("N3");
            lbSpindleZ_4.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_4.TabIndex].Pos.ToString("N3");
            lbSpindleY_5.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_5.TabIndex].Pos.ToString("N3");
            lbSpindleZ_5.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_5.TabIndex].Pos.ToString("N3");
            lbSpindleY_6.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_6.TabIndex].Pos.ToString("N3");
            lbSpindleZ_6.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_6.TabIndex].Pos.ToString("N3");
            lbSpindleY_7.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_7.TabIndex].Pos.ToString("N3");
            lbSpindleZ_7.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_7.TabIndex].Pos.ToString("N3");
            lbSpindleY_8.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_8.TabIndex].Pos.ToString("N3");
            lbSpindleZ_8.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_8.TabIndex].Pos.ToString("N3");
            lbSpindleY_9.Text = CM.DATA[SelectSpindleYAxis, lbSpindleY_9.TabIndex].Pos.ToString("N3");
            lbSpindleZ_9.Text = CM.DATA[SelectSpindleZAxis, lbSpindleZ_9.TabIndex].Pos.ToString("N3");

            lbOptionParaSpindleZ_0.Text = CMC.Is[lbOptionParaSpindleZ_0.TabIndex].ToString("N3");

            lbSpinner_0.Text = CM.DATA[CM.Spinner, lbSpinner_0.TabIndex].Pos.ToString("N3");

            lbNozzle_0.Text = CM.DATA[CM.Nozzle, lbNozzle_0.TabIndex].Pos.ToString("N3");
            lbNozzle_1.Text = CM.DATA[CM.Nozzle, lbNozzle_1.TabIndex].Pos.ToString("N3");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "위치값을 저장 하시겠습니까 ?" : "SAVE SETTING POSITION?";
            if (!UTIL_.PrintMassage(sLmsg, false, false)) return;

            FileWR_.SaveMotorPos(CM.LDStacker, lbLDStacker_0.TabIndex, double.Parse(lbLDStacker_0.Text));
            FileWR_.SaveMotorPos(CM.LDStacker, lbLDStacker_1.TabIndex, double.Parse(lbLDStacker_1.Text));
            FileWR_.SaveMotorPos(CM.LDStacker, lbLDStacker_2.TabIndex, double.Parse(lbLDStacker_2.Text));

            FileWR_.SaveMotorPos(CM.ULDStacker, lbULDStacker_0.TabIndex, double.Parse(lbULDStacker_0.Text));
            FileWR_.SaveMotorPos(CM.ULDStacker, lbULDStacker_1.TabIndex, double.Parse(lbULDStacker_1.Text));
            FileWR_.SaveMotorPos(CM.ULDStacker, lbULDStacker_2.TabIndex, double.Parse(lbULDStacker_2.Text));

            FileWR_.SaveMotorPos(CM.LDPkY, lbLDPkrX_0.TabIndex, double.Parse(lbLDPkrX_0.Text));
            FileWR_.SaveMotorPos(CM.LDPkZ, lbLDPkrZ_0.TabIndex, double.Parse(lbLDPkrZ_0.Text));
            FileWR_.SaveMotorPos(CM.LDPkY, lbLDPkrX_1.TabIndex, double.Parse(lbLDPkrX_1.Text));
            FileWR_.SaveMotorPos(CM.LDPkZ, lbLDPkrZ_1.TabIndex, double.Parse(lbLDPkrZ_1.Text));
            FileWR_.SaveMotorPos(CM.LDPkY, lbLDPkrX_2.TabIndex, double.Parse(lbLDPkrX_2.Text));
            FileWR_.SaveMotorPos(CM.LDPkZ, lbLDPkrZ_2.TabIndex, double.Parse(lbLDPkrZ_2.Text));
            FileWR_.SaveMotorPos(CM.LDPkY, lbLDPkrX_3.TabIndex, double.Parse(lbLDPkrX_3.Text));
            FileWR_.SaveMotorPos(CM.LDPkZ, lbLDPkrZ_3.TabIndex, double.Parse(lbLDPkrZ_3.Text));
            FileWR_.SaveMotorPos(CM.LDPkY, lbLDPkrX_4.TabIndex, double.Parse(lbLDPkrX_4.Text));
            FileWR_.SaveMotorPos(CM.LDPkZ, lbLDPkrZ_4.TabIndex, double.Parse(lbLDPkrZ_4.Text));
            FileWR_.SaveMotorPos(CM.LDPkY, lbLDPkrX_5.TabIndex, double.Parse(lbLDPkrX_5.Text));
            FileWR_.SaveMotorPos(CM.LDPkZ, lbLDPkrZ_5.TabIndex, double.Parse(lbLDPkrZ_5.Text));

            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_0.TabIndex, double.Parse(lbULDPkrX_0.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_1.TabIndex, double.Parse(lbULDPkrX_1.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_2.TabIndex, double.Parse(lbULDPkrX_2.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_3.TabIndex, double.Parse(lbULDPkrX_3.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_4.TabIndex, double.Parse(lbULDPkrX_4.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_5.TabIndex, double.Parse(lbULDPkrX_5.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_6.TabIndex, double.Parse(lbULDPkrX_6.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_7.TabIndex, double.Parse(lbULDPkrX_7.Text));
            FileWR_.SaveMotorPos(CM.ULDPkY, lbULDPkrX_8.TabIndex, double.Parse(lbULDPkrX_8.Text));

            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_0.TabIndex, double.Parse(lbULDPkrZ_0.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_1.TabIndex, double.Parse(lbULDPkrZ_1.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_2.TabIndex, double.Parse(lbULDPkrZ_2.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_3.TabIndex, double.Parse(lbULDPkrZ_3.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_4.TabIndex, double.Parse(lbULDPkrZ_4.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_5.TabIndex, double.Parse(lbULDPkrZ_5.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_6.TabIndex, double.Parse(lbULDPkrZ_6.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_7.TabIndex, double.Parse(lbULDPkrZ_7.Text));
            FileWR_.SaveMotorPos(CM.ULDPkZ, lbULDPkrZ_8.TabIndex, double.Parse(lbULDPkrZ_8.Text));

            FileWR_.Write_MachinePara(CMC.ULDPkPickUpOffsetPitch, double.Parse(lblUnloaderPickerPickUpOffsetUpPitch.Text));
            FileWR_.Write_MachinePara(CMC.ULDPkrBarCleanningSpeed, double.Parse(lblUnloaderPickerBarCleanningSpeed.Text));

            FileWR_.SaveMotorPos(CM.AlignY, lbMappingAlignY_0.TabIndex, double.Parse(lbMappingAlignY_0.Text));
            FileWR_.SaveMotorPos(CM.AlignZ, lbMappingAlignZ_0.TabIndex, double.Parse(lbMappingAlignZ_0.Text));
            FileWR_.SaveMotorPos(CM.AlignY, lbMappingAlignY_1.TabIndex, double.Parse(lbMappingAlignY_1.Text));
            FileWR_.SaveMotorPos(CM.AlignZ, lbMappingAlignZ_1.TabIndex, double.Parse(lbMappingAlignZ_1.Text));
            FileWR_.SaveMotorPos(CM.AlignY, lbMappingAlignY_2.TabIndex, double.Parse(lbMappingAlignY_2.Text));
            FileWR_.SaveMotorPos(CM.AlignZ, lbMappingAlignZ_2.TabIndex, double.Parse(lbMappingAlignZ_2.Text));
            FileWR_.SaveMotorPos(CM.AlignY, lbMappingAlignY_3.TabIndex, double.Parse(lbMappingAlignY_3.Text));
            FileWR_.SaveMotorPos(CM.AlignZ, lbMappingAlignZ_3.TabIndex, double.Parse(lbMappingAlignZ_3.Text));
            FileWR_.SaveMotorPos(CM.AlignY, lbMappingAlignY_4.TabIndex, double.Parse(lbMappingAlignY_4.Text));
            FileWR_.SaveMotorPos(CM.AlignZ, lbMappingAlignZ_4.TabIndex, double.Parse(lbMappingAlignZ_4.Text));
            FileWR_.SaveMotorPos(CM.AlignY, lbMappingAlignY_5.TabIndex, double.Parse(lbMappingAlignY_5.Text));
            FileWR_.SaveMotorPos(CM.AlignZ, lbMappingAlignZ_5.TabIndex, double.Parse(lbMappingAlignZ_5.Text));
            FileWR_.SaveMotorPos(CM.AlignY, lbMappingAlignY_6.TabIndex, double.Parse(lbMappingAlignY_6.Text));
            FileWR_.SaveMotorPos(CM.AlignZ, lbMappingAlignZ_6.TabIndex, double.Parse(lbMappingAlignZ_6.Text));

            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_0.TabIndex, double.Parse(lbStageX_0.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_0.TabIndex, double.Parse(lbStageT_0.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_1.TabIndex, double.Parse(lbStageX_1.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_1.TabIndex, double.Parse(lbStageT_1.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_2.TabIndex, double.Parse(lbStageX_2.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_2.TabIndex, double.Parse(lbStageT_2.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_3.TabIndex, double.Parse(lbStageX_3.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_3.TabIndex, double.Parse(lbStageT_3.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_4.TabIndex, double.Parse(lbStageX_4.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_4.TabIndex, double.Parse(lbStageT_4.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_5.TabIndex, double.Parse(lbStageX_5.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_5.TabIndex, double.Parse(lbStageT_5.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_6.TabIndex, double.Parse(lbStageX_6.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_6.TabIndex, double.Parse(lbStageT_6.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_7.TabIndex, double.Parse(lbStageX_7.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_7.TabIndex, double.Parse(lbStageT_7.Text));
            FileWR_.SaveMotorPos(SelectStageXAxis, lbStageX_8.TabIndex, double.Parse(lbStageX_8.Text));
            FileWR_.SaveMotorPos(SelectStageTAxis, lbStageT_8.TabIndex, double.Parse(lbStageT_8.Text));

            FileWR_.Write_MachinePara(lbOptionParaStageX_0.TabIndex, double.Parse(lbOptionParaStageX_0.Text));
            FileWR_.Write_MachinePara(lbOptionParaStageT_0.TabIndex, double.Parse(lbOptionParaStageT_0.Text));

            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_0.TabIndex, double.Parse(lbSpindleY_0.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_0.TabIndex, double.Parse(lbSpindleZ_0.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_1.TabIndex, double.Parse(lbSpindleY_1.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_1.TabIndex, double.Parse(lbSpindleZ_1.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_2.TabIndex, double.Parse(lbSpindleY_2.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_2.TabIndex, double.Parse(lbSpindleZ_2.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_3.TabIndex, double.Parse(lbSpindleY_3.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_3.TabIndex, double.Parse(lbSpindleZ_3.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_4.TabIndex, double.Parse(lbSpindleY_4.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_4.TabIndex, double.Parse(lbSpindleZ_4.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_5.TabIndex, double.Parse(lbSpindleY_5.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_5.TabIndex, double.Parse(lbSpindleZ_5.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_6.TabIndex, double.Parse(lbSpindleY_6.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_6.TabIndex, double.Parse(lbSpindleZ_6.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_7.TabIndex, double.Parse(lbSpindleY_7.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_7.TabIndex, double.Parse(lbSpindleZ_7.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_8.TabIndex, double.Parse(lbSpindleY_8.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_8.TabIndex, double.Parse(lbSpindleZ_8.Text));
            FileWR_.SaveMotorPos(SelectSpindleYAxis, lbSpindleY_9.TabIndex, double.Parse(lbSpindleY_9.Text));
            FileWR_.SaveMotorPos(SelectSpindleZAxis, lbSpindleZ_9.TabIndex, double.Parse(lbSpindleZ_9.Text));

            FileWR_.Write_MachinePara(lbOptionParaSpindleZ_0.TabIndex, double.Parse(lbOptionParaSpindleZ_0.Text));

            FileWR_.SaveMotorPos(CM.Spinner, lbSpinner_0.TabIndex, double.Parse(lbSpinner_0.Text));

            FileWR_.SaveMotorPos(CM.Nozzle, lbNozzle_0.TabIndex, double.Parse(lbNozzle_0.Text));
            FileWR_.SaveMotorPos(CM.Nozzle, lbNozzle_1.TabIndex, double.Parse(lbNozzle_1.Text));
        }

        private void GetLDStackerCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[CM.LDStacker, lbLDStackPos[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbLDStackPos[BTN.TabIndex].Text = CM.STS[CM.LDStacker].CurrentPosition.ToString("N3");
        }
        private void GetULDStackerCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[CM.ULDStacker, lbULDStackPos[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbULDStackPos[BTN.TabIndex].Text = CM.STS[CM.ULDStacker].CurrentPosition.ToString("N3");
        }
        private void GetLDPkCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[CM.LDPkY, lbLDPkPosY[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbLDPkPosY[BTN.TabIndex].Text = CM.STS[CM.LDPkY].CurrentPosition.ToString("N3");
            lbLDPkPosZ[BTN.TabIndex].Text = CM.STS[CM.LDPkZ].CurrentPosition.ToString("N3");
        }
        private void GetULDCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[CM.ULDPkY, lbULDPkPosY[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbULDPkPosY[BTN.TabIndex].Text = CM.STS[CM.ULDPkY].CurrentPosition.ToString("N3");
            lbULDPkPosZ[BTN.TabIndex].Text = CM.STS[CM.ULDPkZ].CurrentPosition.ToString("N3");
        }
        private void GetMappingAlignCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[CM.AlignY, lbAlignPosY[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbAlignPosY[BTN.TabIndex].Text = CM.STS[CM.AlignY].CurrentPosition.ToString("N3");
            lbAlignPosZ[BTN.TabIndex].Text = CM.STS[CM.AlignZ].CurrentPosition.ToString("N3");
        }
        private void GetStageCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[SelectStageXAxis, lbStagePosX[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbStagePosX[BTN.TabIndex].Text = CM.STS[SelectStageXAxis].CurrentPosition.ToString("N3");
            lbStagePosT[BTN.TabIndex].Text = CM.STS[SelectStageTAxis].CurrentPosition.ToString("N3");
        }
        private void GetOptionParaStageCurPos_Click(object sender, EventArgs e)
        {
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CMC.Name[lbOptionParaStageX_0.TabIndex] + "/" + CMC.Name[lbOptionParaStageT_0.TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbOptionParaStageX_0.Text = CM.STS[SelectStageXAxis].CurrentPosition.ToString("N3");
            lbOptionParaStageT_0.Text = CM.STS[SelectStageTAxis].CurrentPosition.ToString("N3");
        }
        private void GetSpindleCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[SelectSpindleYAxis, lbSpindlePosY[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbSpindlePosY[BTN.TabIndex].Text = CM.STS[SelectSpindleYAxis].CurrentPosition.ToString("N3");
            lbSpindlePosZ[BTN.TabIndex].Text = CM.STS[SelectSpindleZAxis].CurrentPosition.ToString("N3");
        }
        private void GetSpinnerCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[CM.Spinner, lbSpinnerPos[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbSpinnerPos[BTN.TabIndex].Text = CM.STS[CM.Spinner].CurrentPosition.ToString("N3");
        }
        private void GetNozzleCurPos_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.Label = "Get current position ?" + ETC.NewLine + CM.PosName[CM.Nozzle, lbNozllePos[BTN.TabIndex].TabIndex];
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Label, false, false)) return;
            lbNozllePos[BTN.TabIndex].Text = CM.STS[CM.Nozzle].CurrentPosition.ToString("N3");
        }

        private void MotorPosition_DoubleClick(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string msg = "MOTOR POSITION";
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, true);
            lbl.BackColor = Color.White;
        }

        private void LBL_MCPara_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string msg = CMC.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, true);
            lbl.BackColor = Color.White;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;
            if (tclMTTeaching.SelectedIndex == 0)
            {
                #region >> PICKER <<
                lbLDStacker.Text = CM.STS[CM.LDStacker].CurrentPosition.ToString("N3");
                lbULDStacker.Text = CM.STS[CM.ULDStacker].CurrentPosition.ToString("N3");
                lbLDPkY.Text = CM.STS[CM.LDPkY].CurrentPosition.ToString("N3");
                lbLDPkZ.Text = CM.STS[CM.LDPkZ].CurrentPosition.ToString("N3");
                lbULDPkY.Text = CM.STS[CM.ULDPkY].CurrentPosition.ToString("N3");
                lbULDPkZ.Text = CM.STS[CM.ULDPkZ].CurrentPosition.ToString("N3");

                btnLDStackerSvOn.BackColor = CM.STS[CM.LDStacker].bSvOn == true ? Color.LightYellow : Color.White;
                btnULDStackerSvOn.BackColor = CM.STS[CM.ULDStacker].bSvOn == true ? Color.LightYellow : Color.White;
                btnLDPkYSvOn.BackColor = CM.STS[CM.LDPkY].bSvOn == true ? Color.LightYellow : Color.White;
                btnLDPkZSvOn.BackColor = CM.STS[CM.LDPkZ].bSvOn == true ? Color.LightYellow : Color.White;
                btnULDPkYSvOn.BackColor = CM.STS[CM.ULDPkY].bSvOn == true ? Color.LightYellow : Color.White;
                btnULDPkZSvOn.BackColor = CM.STS[CM.ULDPkZ].bSvOn == true ? Color.LightYellow : Color.White;

                lblLDStackerLimitN.BackColor = CM.STS[CM.LDStacker].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblLDStackerLimitP.BackColor = CM.STS[CM.LDStacker].bSensorCW == true ? Color.Red : Color.Maroon;
                lblLDStackerBusy.BackColor = CM.STS[CM.LDStacker].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblLDStackerAlarm.BackColor = CM.STS[CM.LDStacker].bAlram == true ? Color.Red : Color.Maroon;

                lblULDStackerLimitN.BackColor = CM.STS[CM.ULDStacker].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblULDStackerLimitP.BackColor = CM.STS[CM.ULDStacker].bSensorCW == true ? Color.Red : Color.Maroon;
                lblULDStackerBusy.BackColor = CM.STS[CM.ULDStacker].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblULDStackerAlarm.BackColor = CM.STS[CM.ULDStacker].bAlram == true ? Color.Red : Color.Maroon;

                lblLDPkYLimitN.BackColor = CM.STS[CM.LDPkY].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblLDPkYLimitP.BackColor = CM.STS[CM.LDPkY].bSensorCW == true ? Color.Red : Color.Maroon;
                lblLDPkYBusy.BackColor = CM.STS[CM.LDPkY].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblLDPkYAlarm.BackColor = CM.STS[CM.LDPkY].bAlram == true ? Color.Red : Color.Maroon;

                lblLDPkZLimitN.BackColor = CM.STS[CM.LDPkZ].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblLDPkZLimitP.BackColor = CM.STS[CM.LDPkZ].bSensorCW == true ? Color.Red : Color.Maroon;
                lblLDPkZBusy.BackColor = CM.STS[CM.LDPkZ].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblLDPkZAlarm.BackColor = CM.STS[CM.LDPkZ].bAlram == true ? Color.Red : Color.Maroon;

                lblULDPkYLimitN.BackColor = CM.STS[CM.ULDPkY].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblULDPkYLimitP.BackColor = CM.STS[CM.ULDPkY].bSensorCW == true ? Color.Red : Color.Maroon;
                lblULDPkYBusy.BackColor = CM.STS[CM.ULDPkY].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblULDPkYAlarm.BackColor = CM.STS[CM.ULDPkY].bAlram == true ? Color.Red : Color.Maroon;

                lblULDPkZLimitN.BackColor = CM.STS[CM.ULDPkZ].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblULDPkZLimitP.BackColor = CM.STS[CM.ULDPkZ].bSensorCW == true ? Color.Red : Color.Maroon;
                lblULDPkZBusy.BackColor = CM.STS[CM.ULDPkZ].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblULDPkZAlarm.BackColor = CM.STS[CM.ULDPkZ].bAlram == true ? Color.Red : Color.Maroon;
                #endregion
            }
            else if (tclMTTeaching.SelectedIndex == 1)
            {
                #region >> STAGE <<
                lbCurAlignY.Text = CM.STS[CM.AlignY].CurrentPosition.ToString("N3");
                lbCurAlignZ.Text = CM.STS[CM.AlignZ].CurrentPosition.ToString("N3");
                lbCurStageT.Text = CM.STS[SelectStageTAxis].CurrentPosition.ToString("N3");
                lbCurStageX.Text = CM.STS[SelectStageXAxis].CurrentPosition.ToString("N3");
                lbSpindleY.Text = CM.STS[SelectSpindleYAxis].CurrentPosition.ToString("N3");
                lbSpindleZ.Text = CM.STS[SelectSpindleZAxis].CurrentPosition.ToString("N3");

                btnAlignYSvOn.BackColor = CM.STS[CM.AlignY].bSvOn == true ? Color.LightYellow : Color.White;
                btnAlignZSvOn.BackColor = CM.STS[CM.AlignZ].bSvOn == true ? Color.LightYellow : Color.White;
                btnStageTSvOn.BackColor = CM.STS[SelectStageTAxis].bSvOn == true ? Color.LightYellow : Color.White;
                btnStageXSvOn.BackColor = CM.STS[SelectStageXAxis].bSvOn == true ? Color.LightYellow : Color.White;
                btnSpindleYSvOn.BackColor = CM.STS[SelectSpindleYAxis].bSvOn == true ? Color.LightYellow : Color.White;
                btnSpindleZSvOn.BackColor = CM.STS[SelectSpindleZAxis].bSvOn == true ? Color.LightYellow : Color.White;

                lblAlignYLimitN.BackColor = CM.STS[CM.AlignY].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblAlignYLimitP.BackColor = CM.STS[CM.AlignY].bSensorCW == true ? Color.Red : Color.Maroon;
                lblAlignYBusy.BackColor = CM.STS[CM.AlignY].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblAlignYAlarm.BackColor = CM.STS[CM.AlignY].bAlram == true ? Color.Red : Color.Maroon;

                lblAlignZLimitN.BackColor = CM.STS[CM.AlignZ].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblAlignZLimitP.BackColor = CM.STS[CM.AlignZ].bSensorCW == true ? Color.Red : Color.Maroon;
                lblAlignZBusy.BackColor = CM.STS[CM.AlignZ].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblAlignZAlarm.BackColor = CM.STS[CM.AlignZ].bAlram == true ? Color.Red : Color.Maroon;

                lblStageTLimitN.BackColor = CM.STS[SelectStageTAxis].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblStageTLimitP.BackColor = CM.STS[SelectStageTAxis].bSensorCW == true ? Color.Red : Color.Maroon;
                lblStageTBusy.BackColor = CM.STS[SelectStageTAxis].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblStageTAlarm.BackColor = CM.STS[SelectStageTAxis].bAlram == true ? Color.Red : Color.Maroon;

                lblStageXLimitN.BackColor = CM.STS[SelectStageXAxis].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblStageXLimitP.BackColor = CM.STS[SelectStageXAxis].bSensorCW == true ? Color.Red : Color.Maroon;
                lblStageXBusy.BackColor = CM.STS[SelectStageXAxis].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblStageXAlarm.BackColor = CM.STS[SelectStageXAxis].bAlram == true ? Color.Red : Color.Maroon;

                lblSpindleYLimitN.BackColor = CM.STS[SelectSpindleYAxis].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblSpindleYLimitP.BackColor = CM.STS[SelectSpindleYAxis].bSensorCW == true ? Color.Red : Color.Maroon;
                lblSpindleYBusy.BackColor = CM.STS[SelectSpindleYAxis].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblSpindleYAlarm.BackColor = CM.STS[SelectSpindleYAxis].bAlram == true ? Color.Red : Color.Maroon;

                lblSpindleZLimitN.BackColor = CM.STS[SelectSpindleZAxis].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblSpindleZLimitP.BackColor = CM.STS[SelectSpindleZAxis].bSensorCW == true ? Color.Red : Color.Maroon;
                lblSpindleZBusy.BackColor = CM.STS[SelectSpindleZAxis].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblSpindleZAlarm.BackColor = CM.STS[SelectSpindleZAxis].bAlram == true ? Color.Red : Color.Maroon;

                lStageCheckX.Text = lbOptionParaStageX_0.TabIndex.ToString();
                lStageCheckT.Text = lbOptionParaStageT_0.TabIndex.ToString();

                LB_BLADE_OD.Text = SelectSpindleZAxis == CM.SpindleZ1 ? "CUR BLADE OD : " + CDbl.Is[CDbl.Sp1BladeOD].ToString() : "CUR BLADE OD : " + CDbl.Is[CDbl.Sp2BladeOD].ToString();
                #endregion
            }
            else if (tclMTTeaching.SelectedIndex == 2)
            {
                #region >> CLEANER <<
                lbCurSpinner.Text = CM.STS[CM.Spinner].CurrentPosition.ToString("N3");
                lbCurNozzle.Text = CM.STS[CM.Nozzle].CurrentPosition.ToString("N3");

                btnSpinnerSvOn.BackColor = CM.STS[CM.Spinner].bSvOn == true ? Color.LightYellow : Color.White;
                btnNozzleSvOn.BackColor = CM.STS[CM.Nozzle].bSvOn == true ? Color.LightYellow : Color.White;

                lblSpinnerLimitN.BackColor = CM.STS[CM.Spinner].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblSpinnerLimitP.BackColor = CM.STS[CM.Spinner].bSensorCW == true ? Color.Red : Color.Maroon;
                lblSpinnerBusy.BackColor = CM.STS[CM.Spinner].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblSpinnerAlarm.BackColor = CM.STS[CM.Spinner].bAlram == true ? Color.Red : Color.Maroon;

                lblNozzleLimitN.BackColor = CM.STS[CM.Spinner].bSensorCCW == true ? Color.Red : Color.Maroon;
                lblNozzleLimitP.BackColor = CM.STS[CM.Spinner].bSensorCW == true ? Color.Red : Color.Maroon;
                lblNozzleBusy.BackColor = CM.STS[CM.Spinner].bBusy == true ? Color.Lime : Color.OliveDrab;
                lblNozzleAlarm.BackColor = CM.STS[CM.Spinner].bAlram == true ? Color.Red : Color.Maroon;
                #endregion
            }

            swMotorSelect.Visible = DATA_.eLoginLevel <= eLogLevel.OP ? false : true;
            gbxJogOptionPkr.Visible = DATA_.eLoginLevel <= eLogLevel.OP ? false : true;
            gbxJogOptionStage.Visible = DATA_.eLoginLevel <= eLogLevel.OP ? false : true;
            gbxJogOptionCleanning.Visible = DATA_.eLoginLevel <= eLogLevel.OP ? false : true;
            if (bVIEW)
            {
                bVIEW = false;
                if (DATA_.eLoginLevel == eLogLevel.OP) VIEW(false);
                else VIEW(true);
            }
            timer.Enabled = true;
        }

        void VIEW(bool bFLOG)
        {
            gbxLDStacker.Enabled = bFLOG;
            gbxULDStacker.Enabled = bFLOG;
            gbxLDPicker.Enabled = bFLOG;
            gbxULDPicker.Enabled = bFLOG;
            lblUnloaderPickerPickUpOffsetUpPitch.Enabled = bFLOG;
            gbxJogOptionPkr.Enabled = bFLOG;
            gbxStage.Enabled = bFLOG;
            gbxSpindle.Enabled = bFLOG;
            gbxMappingCam.Enabled = bFLOG;
            gbxJogOptionStage.Enabled = bFLOG;
            gbxSpinner.Enabled = bFLOG;
            gbxNozzle.Enabled = bFLOG;
            gbxJogOptionCleanning.Enabled = bFLOG;
            gbxJogSpd.Enabled = bFLOG;
            swMotorSelect.Enabled = bFLOG;
            btnSave.Enabled = bFLOG;
        }

        private void OffsetPitchValue_DoubleClick(object sender, EventArgs e)
        {
            LBL = (Label)sender;
            LBL.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label("RELATIVE MOVING PITCH", ref LBL, true);
            LBL.BackColor = Color.White;
        }

        private void JogOptionPitch_Click(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            DATA_.iMANUAL.double_1 = double.Parse(lbl_IncPitch.Text) + double.Parse(BTN.Tag.ToString());
            if (DATA_.iMANUAL.double_1 < 0) DATA_.iMANUAL.double_1 = 0;
            lbl_IncPitch.Text = DATA_.iMANUAL.double_1.ToString();
        }

        private void JogStop_MouseUp_Click(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF || CHK_USE_INC.Checked) return;
            BTN = (Button)sender;
            LAB_.SStop(BTN.TabIndex, "FormManual -> OnMouseUp_Click");
        }

        double GetJogSpeed(int m)
        {
            double dSpd = 0;
            if (rbnJogSpd_High.Checked) dSpd = CM.SoftData[m].JogHighSpd;
            if (rbnJogSpd_Middle.Checked) dSpd = CM.SoftData[m].JogMiddleSpd;
            if (rbnJogSpd_Low.Checked) dSpd = CM.SoftData[m].JogLowSpd;
            return dSpd;
        }
        private void JogCcw_MouseDown_Click(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            BTN = (Button)sender;
            double dSpd = GetJogSpeed(BTN.TabIndex);
            DATA_.iMANUAL.double_1 = Math.Abs(double.Parse(lbl_IncPitch.Text));

            if (CHK_USE_INC.Checked) LAB_.PitchCcw(BTN.TabIndex, dSpd, DATA_.iMANUAL.double_1);
            else LAB_.JogCcw(BTN.TabIndex, dSpd);
        }

        private void JogCw_MouseDown_Click(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            BTN = (Button)sender;
            double dSpd = GetJogSpeed(BTN.TabIndex);
            DATA_.iMANUAL.double_1 = Math.Abs(double.Parse(lbl_IncPitch.Text));

            if (CHK_USE_INC.Checked) LAB_.PitchCw(BTN.TabIndex, dSpd, DATA_.iMANUAL.double_1);
            else LAB_.JogCw(BTN.TabIndex, dSpd);
        }

        private void SERVO_OF_CLICK(object sender, EventArgs e)
        {
            BTN = (Button)sender;
            if (CM.STS[BTN.TabIndex].bSvOn) LAB_.SvOff(BTN.TabIndex);
            else LAB_.SvOn(BTN.TabIndex);
        }

        private void tclMTTeaching_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tclMTTeaching.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal); //기존 e.Bounds, SystemColors.Control, SystemColors.Control, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
                bshFore = Brushes.Blue; //기존 Brushes.Black
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White); // 기존 SystemColors.Control
                bshFore = new SolidBrush(Color.Black);
            }
            string tabName = this.tclMTTeaching.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }
    }
}