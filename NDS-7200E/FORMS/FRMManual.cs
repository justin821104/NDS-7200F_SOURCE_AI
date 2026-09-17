using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.RESOURCE;
using NDS_7200E.SEQ;
using NDS_7200E.SYSTEM;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class FRMManual : Form
    {
        bool SpindleReview; //
        string sStandardData = "";
        string sStandardData1 = "";
        string sStandardData2 = "";
        Button BTN;
        int nTag;
        readonly RadioButton[] Relative;
        Button btn;
        double dDISTANCE = 0.0;
        bool OLD_STAGE_STATE = false;
        readonly string[] mStr_InfoContact = { "FUNCTION NAME", "BLADE STATES (Non)", "BLADE STATE(Chuck)", "STANDARD EXPOSURE", "START POS", "CURRENT POS", "END POS", "CHUCK CON RESULT", "NON CON RESULT 1", "NON CON RESULT 2", "NON CON AVERAGE", "CHUCK-NON NON RESULT", "CHUCK-NON CHUCK RESULT", "CHUCK-NON ZERO SET", "RPM", "Non Volt" };
        readonly Color[] mColor_Infocontact = { Color.PowderBlue, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LightPink, Color.LawnGreen, Color.LawnGreen };

        private readonly double[] Speed = new double[8];
        private readonly double[] Position = new double[8];

        private readonly double[] PkrSpeed = new double[8];
        private readonly double[] PkrPosition = new double[8];

        private readonly double[] CleanerSpeed = new double[2];
        private readonly double[] CleanerPosition = new double[2];

        public FRMManual()
        {
            InitializeComponent();

            Relative = new RadioButton[] { rdoRelative, rdoPkRelative, rdoCleanerRelative };

            for (int i = 0; i < Speed.Length; i++) { Speed[i] = 30; }
            for (int i = 0; i < PkrSpeed.Length; i++) { PkrSpeed[i] = 30; }
            for (int i = 0; i < CleanerSpeed.Length; i++) { CleanerSpeed[i] = 30; }

            btnFrameDoor.TabIndex = MN.SpindleDoorLU;
            btnLamp.TabIndex = MN.Lamp;

            rbtnAll.Checked = true;

            #region >> STAGE <<
            btnX1.TabIndex = CM.TableX1;
            btnT1.TabIndex = CM.TableT1;
            btnX2.TabIndex = CM.TableX2;
            btnT2.TabIndex = CM.TableT2;
            btnY1.TabIndex = CM.SpindleY1;
            btnY2.TabIndex = CM.SpindleY2;
            btnZ1.TabIndex = CM.SpindleZ1;
            btnZ2.TabIndex = CM.SpindleZ2;

            lblStage0.TabIndex = CDI.TABLE1_CHUCK_CONTACT;
            lblStage1.TabIndex = CDI.AI_STAGE1_WORK_VAC;
            lblStage2.TabIndex = CDI.TABLE2_CHUCK_CONTACT;
            lblStage3.TabIndex = CDI.AI_STAGE2_WORK_VAC;

            btnSpindleDoorCleanWater.TabIndex = CDO.SPINDLE_DOOR_CLEAN_WATER;
            lblStageOut2.TabIndex = CDO.SPINDLE_DOOR_CLEAN_WATER;
            btnWaterCaseDrainWater.TabIndex = CDO.WATER_CASE_DRAIN_WATER;
            lblStageOut3.TabIndex = CDO.WATER_CASE_DRAIN_WATER;
            btnStageChuck.TabIndex = CDO.STAGE1_WORK2_VCM;
            lblStageOut10.TabIndex = CDO.STAGE1_WORK2_VCM;
            btnStageWaterJetWater.TabIndex = CDO.SPINDLE1_WATER_JET_WATER;
            lblStageOut5.TabIndex = CDO.SPINDLE1_WATER_JET_WATER;
            btnStageWaterJetAir.TabIndex = CDO.SPINDLE1_WATER_JET_AIR;
            lblStageOut6.TabIndex = CDO.SPINDLE1_WATER_JET_AIR;
            btnStageWaterCurtain.TabIndex = CDO.STAGE1_WATER_CURTAIN;
            lblStageOut1.TabIndex = CDO.STAGE1_WATER_CURTAIN;
            btnStageAirCurtain.TabIndex = CDO.STAGE1_AIR_CURTAIN;
            lblStageOut4.TabIndex = CDO.STAGE1_AIR_CURTAIN;
            btnStageVac.TabIndex = MN.Stage1_Vac;
            lblStageOut7.TabIndex = CDO.STAGE1_WORK1_VCM;
            btnStageRjt.TabIndex = MN.Stage1_Blow;
            lblStageOut9.TabIndex = CDO.STAGE1_WORK_BLOW;

            btnMappingCamAirBlow.TabIndex = MN.MappingCamAirBlow;
            btnStageLDPos.TabIndex = MN.StageLoadingUnloadngPos;
            btnStageCenterMappingCam.TabIndex = MN.MappingCamStageCenterPos;
            btnStageCenterSpindleCam.TabIndex = MN.Spindle1CamStageCenterPos;
            btnStageSpindle2CamPos.TabIndex = MN.Spindle2CamStageCenterPos;

            btnStageCleanRun.TabIndex = MN.StageChuckCleanning;
            btnSpindleReady.TabIndex = MN.SpindleReadyPos;

            btnSlipContackStartPos.TabIndex = MN.SlipSensorContactStartPos; //
            btnNonContackStartPos.TabIndex = MN.SpindleNonContackStartPos;
            btnStage0ChuckContackStartPos.TabIndex = MN.Stage0DegChckContackStartPos;
            btnStage90ChuckContackStartPos.TabIndex = MN.Stage90DegChckContackStartPos;

            btnSelectX1.Checked = true;
            MOVE_LASER_MEASURE_LOCATION.TabIndex = MN.SlipSensorContactStartPos;
            GET_STAGE_AVERAGE.TabIndex = MN.StageChuckAverage;
            #endregion
            #region >> SPINDLE <<
            lblSpindleOut6.TabIndex = CDO.ALING_VISION_BLOW;
            btnSpindleCaseAir.TabIndex = CDO.SPINDLE_CASE_AIR;
            lblSpindleOut0.TabIndex = CDO.CAM1_SHUTTER_CLOSE; //CAM2_SHUTTER_CLOSE
            lblSpindleOut1.TabIndex = CDO.CAM1_SHUTTER_OPEN;  //CAM2_SHUTTER_OPEN
            lblSpindleOut2.TabIndex = CDO.SPINDLE1_NCS_COVER_OPEN; //SPINDLE2_NCS_COVER_OPEN
            lblSpindleOut3.TabIndex = CDO.SPINDLE1_NCS_COVER_CLOSE; //SPINDLE2_NCS_COVER_CLOSE
            lblSpindleOut4.TabIndex = CDO.CAM1_VISION_BLOW; //CAM2_VISION_BLOW
            lblSpindleOut5.TabIndex = CDO.STAGE1_WATER_CURTAIN; //STAGE2_WATER_CURTAIN
            lblSpindleOut7.TabIndex = CDO.SPINDLE1_WHEEL_COVER_OPEN; //SPINDLE2_WHEEL_COVER_OPEN
            lblSpindleOut8.TabIndex = CDO.SPINDLE1_WHEEL_COVER_CLOSE; //SPINDLE2_WHEEL_COVER_CLOSE
            lblSpindleOut9.TabIndex = CDO.SPINDLE1_WHEEL_COVER_WATER; //SPINDLE2_WHEEL_COVER_WATER
            lblSpindleOut11.TabIndex = CDO.SPINDLE1_NCS_WATER; //SPINDLE2_NCS_WATER
            lblSpindleOut12.TabIndex = CDO.SPINDLE1_BLADE_CLEAN_WATER; //SPINDLE2_BLADE_CLEAN_WATER
            lblSpindleOut13.TabIndex = CDO.SPINDLE1_DICING_NOZZLE_WATER; //SPINDLE2_DICING_NOZZLE_WATER
            lblSpindleOut14.TabIndex = CDO.STAGE1_AIR_CURTAIN; //STAGE2_AIR_CURTAIN
            lblSpindleOut15.TabIndex = CDO.SPINDLE1_WATER_JET_AIR; //SPINDLE2_WATER_JET_AIR
            lblSpindleOut16.TabIndex = CDO.SPINDLE1_SETUP_BLOW; //SPINDLE2_SETUP_BLOW
            lblSpindleOut17.TabIndex = CDO.SPINDLE1_NCS_AIR_BLOW; //SPINDLE2_NCS_AIR_BLOW
            lblSpindleOut18.TabIndex = CDO.SPINDLE1_LOCK_AIR; //SPINDLE2_LOCK_AIR
            lblSpindleOut19.TabIndex = CDO.SPINDLE_CASE_AIR;

            btnSpCamAirBlow.TabIndex = CDO.CAM1_VISION_BLOW; //CAM2_VISION_BLOW
            btnSpAirCurtainOnOff.TabIndex = CDO.STAGE1_AIR_CURTAIN; //STAGE2_AIR_CURTAIN
            btnSpLockAir.TabIndex = CDO.SPINDLE1_LOCK_AIR; //SPINDLE2_LOCK_AIR
            btnSpWaterCurtainOnOff.TabIndex = CDO.STAGE1_WATER_CURTAIN; //STAGE2_WATER_CURTAIN
            btnSpWheelCoverWater.TabIndex = CDO.SPINDLE1_WHEEL_COVER_WATER; //SPINDLE2_WHEEL_COVER_WATER
            btnSpNCSAirBlow.TabIndex = CDO.SPINDLE1_NCS_AIR_BLOW; //SPINDLE2_NCS_AIR_BLOW
            btnSpNCSWater.TabIndex = CDO.SPINDLE1_NCS_WATER; //SPINDLE2_NCS_WATER
            btnSpSetUpBlow.TabIndex = CDO.SPINDLE1_SETUP_BLOW; //SPINDLE2_SETUP_BLOW
            btnSpWaterJetAir.TabIndex = CDO.SPINDLE1_WATER_JET_AIR; //SPINDLE2_WATER_JET_AIR
            btnSpDicingNozzleWater.TabIndex = CDO.SPINDLE1_DICING_NOZZLE_WATER; //SPINDLE2_DICING_NOZZLE_WATER
            btnSpBladeCleanWater.TabIndex = CDO.SPINDLE1_BLADE_CLEAN_WATER; //SPINDLE2_BLADE_CLEAN_WATER

            lblSpindle0.TabIndex = CDI.SPINDLE1_NCS_COVER_OPEN; // SPINDLE2_NCS_COVER_OPEN
            lblSpindle1.TabIndex = CDI.SPINDLE1_NCS_COVER_CLOSE; // SPINDLE2_NCS_COVER_CLOSE
            lblSpindle2.TabIndex = CDI.SPINDLE1_WHEEL_COVER_OPEN; // SPINDLE2_WHEEL_COVER_OPEN
            lblSpindle3.TabIndex = CDI.SPINDLE1_WHEEL_COVER_CLOSE; // SPINDLE2_WHEEL_COVER_CLOSE
            lblSpindle4.TabIndex = CDI.SPINDLE1_BLADE_CLEAN_WATER; // SPINDLE2_BLADE_CLEAN_WATER
            lblSpindle5.TabIndex = CDI.SPINDLE1_COOLING_WATER; // SPINDLE2_COOLING_WATER

            btnSpCamShutterFwdBwd.TabIndex = MN.SpindleCamShutterFB;
            btnSpNCSCoverOP.TabIndex = MN.SpindleNCSCover;
            btnSpWheelCoverOC.TabIndex = MN.SpindleWheelCover;
            btnSpWheelCoverOC_SP1.TabIndex = MN.Spindle1WheelCover;
            btnSpWheelCoverOC_SP2.TabIndex = MN.Spindle2WheelCover;
            #endregion
            #region >> PICKER <<
            btnLDStacker.TabIndex = CM.LDStacker;
            btnULDStacker.TabIndex = CM.ULDStacker;
            btnLDY.TabIndex = CM.LDPkY;
            btnLDZ.TabIndex = CM.LDPkZ;
            btnULDY.TabIndex = CM.ULDPkY;
            btnULDZ.TabIndex = CM.ULDPkZ;
            btnAlignY.TabIndex = CM.AlignY;
            btnAlignZ.TabIndex = CM.AlignZ;

            lblPicker4.TabIndex = CDI.LDStecker_Top;
            lblPicker5.TabIndex = CDI.LDStecker_BTM;
            lblPicker6.TabIndex = CDI.ULDStecker_TOP;
            lblPicker7.TabIndex = CDI.ULDStecker_BTM;
            lblPicker0.TabIndex = CDI.LDPicker_Material_Chk1;
            lblPicker1.TabIndex = CDI.i020D;
            lblPicker2.TabIndex = CDI.ULDPicker_Material_Chk1;
            lblPicker3.TabIndex = CDI.i020F;

            btnLDPkrVac1.TabIndex = CDO.LDPicker_Vacuum1;
            lblPickerOut0.TabIndex = CDO.LDPicker_Vacuum1;
            btnLDPkrBlow.TabIndex = CDO.LDPicker_BackVacuum;
            lblPickerOut4.TabIndex = CDO.LDPicker_BackVacuum;
            btnULDPkrVac1.TabIndex = CDO.ULDPicker_Vacuum1;
            lblPickerOut2.TabIndex = CDO.ULDPicker_Vacuum1;
            lblPickerOut5.TabIndex = CDO.ULDPkrUp;
            lblPickerOut6.TabIndex = CDO.ULDPkrDn;

            btnLDStckReadyPosMove.TabIndex = MN.LDStackerReady;
            btnLDStckFilmChkMove.TabIndex = MN.LDStackerSheetChecking;
            btnLDStckLoadingChkMove.TabIndex = MN.LDStackerSheetLoading;

            btnULDStckReadyPosMove.TabIndex = MN.ULDStackerReady;
            btnULDStckFilmChkMove.TabIndex = MN.ULDStackerSheetChecking;
            btnULDStckUnloadingChkMove.TabIndex = MN.ULDStackerSheetUnloading;

            btnMappingCamZReadyPosMove.TabIndex = MN.MappingZAixsReady;

            btnLDPkrLDStackerPickupPos.TabIndex = MN.LDPkrStackerPic;
            btnLDPkrPreAlignCamPos.TabIndex = MN.LDPkrPreeAlign;
            btnLDPkr2eaCheckPos.TabIndex = MN.LDPkr2eaCheck;
            btnLDPkrStage1PlacePos.TabIndex = MN.LDPkrStage1Plc;
            btnLDPkrStage2PlacePos.TabIndex = MN.LDPkrStage2Plc;
            btnLDPkrZUp.TabIndex = MN.LDPkrZReady;
            btnLDPkrZDown.TabIndex = MN.LDPkrZDown;

            btnULDPkrStage1PickupPos.TabIndex = MN.ULDPkrStage1Pic;
            btnULDPkrStage2PickupPos.TabIndex = MN.ULDPkrStage2Pic;
            btnULDPkrSpinnerTablePlacePos.TabIndex = MN.ULDPkrSpinnerPicPlc;
            btnULDPkrULDStackerPlace.TabIndex = MN.ULDPkrStackerPlc;
            btnULDPkrZUp.TabIndex = MN.ULDPkrZReady;
            btnULDPkrDown.TabIndex = MN.ULDPkrZDown;

            btnULDPkrMagneticUD.TabIndex = MN.ULDPkrMagneticUD;

            btnLDPkrLDStackerPickupOneCycle.TabIndex = MN.LDPkrPickUpTest;
            btnLDSheetPreAlignTest.TabIndex = MN.PreAlignTest;

            btnMappingCamShutterOC.TabIndex = MN.MappingCamShower;

            btnSelectLDStacker.Checked = true;
            #endregion
            #region >> CLEANER <<
            btnNozzle.TabIndex = CM.Nozzle;
            btnSpinner.TabIndex = CM.Spinner;

            lblCleaner0.TabIndex = CDI.SPINNER_UP;
            lblCleaner1.TabIndex = CDI.SPINNER_DN;
            lblCleaner2.TabIndex = CDI.NOZZLE_WATER_WATER;
            lblCleaner3.TabIndex = CDI.AI_SPINDLE_WORK_VAC;

            lblCleanerOut0.TabIndex = CDO.SPINNER_WORK_VCM;
            lblCleanerOut1.TabIndex = CDO.ULD_PKR_AIRSHOWER;
            lblCleanerOut2.TabIndex = CDO.SPINNER_AIR_BLOW;
            lblCleanerOut3.TabIndex = CDO.NOZZLE_WATER_ZET_AIR;
            lblCleanerOut4.TabIndex = CDO.NOZZLE_WATER_ZET_WATER;
            lblCleanerOut5.TabIndex = CDO.SPINNER_UP;
            lblCleanerOut6.TabIndex = CDO.SPINNER_DN;
            lblCleanerOut7.TabIndex = CDO.SPINNER_WORK_BLOW;
            lblCleanerOut8.TabIndex = CDO.BrushUp;
            lblCleanerOut9.TabIndex = CDO.BrushDn;

            btnSpinnerUpDown.TabIndex = MN.SpinnerTableUD;
            btnSpinnerAirBlow.TabIndex = CDO.SPINNER_AIR_BLOW;
            btnNozzleWaterZetAir.TabIndex = CDO.NOZZLE_WATER_ZET_AIR;
            btnCleannecrAirBlow.TabIndex = CDO.ULD_PKR_AIRSHOWER;
            btnSpinnerTableVac.TabIndex = MN.SpinnerTableVac;
            btnSpinnerTableBlow.TabIndex = MN.SpinnerTableBlow;
            btnNozzleWaterZetWater.TabIndex = CDO.NOZZLE_WATER_ZET_WATER;
            btnSpinnerThReadyPos.TabIndex = MN.SpinnerRady;
            btnNozzleThReadyPos.TabIndex = MN.NozzleReady;
            btnNozzleThSpinnerTableCenterPos.TabIndex = MN.NozzleSpinnerCenter;
            btnCycleRun_CleannerRun.TabIndex = MN.CleaningRun;
            btnCleanerStageCleanningCycleRun.TabIndex = MN.CleanerStageCleanRun;
            btnULDPkBrushUD.TabIndex = MN.ULDPkBrush;

            btnSelectNozzle.Checked = true;
            #endregion
            #region >> DICING <<
            btnSpindleZAllReadyPos.TabIndex = MN.ContackSpindleZReady;
            btnInverter1Com.TabIndex = MN.ComOpenInverter1;
            btnInverter2Com.TabIndex = MN.ComOpenInverter2;
            btnSp1Send.TabIndex = MN.DataReadingInverter1;
            btnSp2Send.TabIndex = MN.DataReadingInverter2;

            btnNonContactRun.TabIndex = MN.RunNonContack;
            btnChuckContactRun.TabIndex = MN.RunChuckContack;
            btnChuckNonContactRun.TabIndex = MN.RunChuckNonContack;
            btnNonContactRepeatCnt.TabIndex = MN.RunRepeatNonContact;
            btnCheckIOverCut.TabIndex = MN.RunCheckOverCut;

            LBL_LASER_MEASURE_INI_POS.TabIndex = CMC.LaserMeasureSt1ZPos;
            LBL_ST_ZERO_VOLT.TabIndex = CMC.LaserMeasureSt1ZeroVolt;

            LBL_LASER_STAGE_AVER_X.TabIndex = CMC.StageLaserCalPitchX;
            LBL_LASER_STAGE_AVER_Y.TabIndex = CMC.StageLaserCalPitchY;
            LBL_STAGE_AVERAGE.TabIndex = CMC.St1ChuckAverage;

            lbxRepeatNonContact.Items.Clear();
            #endregion
            #region >> UNIT <<
            btnCycleRun_LDStackerLoading.TabIndex = MN.LDStackerRunSheetLoading;
            btnMappingCamAlignCycleRun.TabIndex = MN.MappingCamCuttingAlign;
            btnStageCycleRun.TabIndex = MN.RunSawing;
            btnStageChuckCleanningCycleRun.TabIndex = MN.RunChuckCleanning;
            btnStageBarCleanningCycleRun.TabIndex = MN.RunBarCleanning;
            btnuULDPkrBarCleanningCycleRun.TabIndex = MN.RunULDPkBarCleaning;
            btnCycleRun_ULDStackerLoading.TabIndex = MN.ULDStackerRunSheetUnloading;
            btnCycleRun_LDPkr_St1_Place.TabIndex = MN.LDPkrPickUpAndStagePlace;
            btnCycleRun_ULDPkr_St1_CleanerPlace.TabIndex = MN.ULDPkrStagePickUpAndPlace;
            btnCycleRun_ULDPkr_Cleaner_ULDPlace.TabIndex = MN.ULDPkrPickUpAndULDPlace;
            #endregion
        }

        public void AddNonContactResultMessage(string Result)
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        lbxRepeatNonContact.Items.Add(Result);
                    });
                }
                else
                {
                    lbxRepeatNonContact.BeginUpdate();
                    if (lbxRepeatNonContact.Items.Count > 100) lbxRepeatNonContact.Items.RemoveAt(0);
                    ListViewItem lvi = new ListViewItem(DateTime.Now.ToString("HH:mm:ss.ff"));
                    lbxRepeatNonContact.Items.Add(lvi);
                    lbxRepeatNonContact.EndUpdate();
                }
            }
            catch (Exception e)
            {
                LogWR_.DebugPrint("[FRMManual-AddNonContactResultMessage] " + e.Message);
            }
        }

        public void SetTextLanguage()
        {
            swStop.Text = Str.STOP;
            btnSpindleDoor.Text = Str.SPINDLE_DOOR;
            btnFrameDoor.Text = Str.FRAME_DOOR;
            btnLamp.Text = Str.LIGHT;

            gbxHomeStage.Text = Str.gbxHome;
            gbxHomePicker.Text = Str.gbxHome;
            gbxHomeCleaner.Text = Str.gbxHome;
            rdoAbsolute.Text = Str.rdoAbsolute;
            rdoRelative.Text = Str.rdoRelative;
            rdoPkAbsolute.Text = Str.rdoAbsolute;
            rdoPkRelative.Text = Str.rdoRelative;
            rdoCleanerAbsolute.Text = Str.rdoAbsolute;
            rdoCleanerRelative.Text = Str.rdoRelative;
            btnStageMove.Text = Str.MOVE;
            btnStop.Text = Str.STOP;
            btnPkMove.Text = Str.MOVE;
            btnPkStop.Text = Str.STOP;
            btnCleanerMove.Text = Str.MOVE;
            btnCleanerStop.Text = Str.STOP;

            gbxSelectStage.Text = Str.gbxSelectStage;
            gbxSelectSpindle.Text = Str.gbxSelectSpindle;
            rdoStage_1.Text = Str.STAGE1;
            rdoStage_2.Text = Str.STAGE2;
            rdoSpindle_1.Text = Str.SPINDLE1;
            rdoSpindle_2.Text = Str.SPINDLE2;

            GBX_CONTACT.Text = Str.CONTACT;
            GBX_SELECT_SPINDLE.Text = Str.gbxSelectSpindle;
            GBX_SELECT_STAGE.Text = Str.gbxSelectStage;
            rbtnSpindle1.Text = Str.SPINDLE1;
            rbtnSpindle2.Text = Str.SPINDLE2;
            rbtnST1.Text = Str.STAGE1;
            rbtnST2.Text = Str.STAGE2;

            gbxSelectDicingSpindle.Text = Str.gbxSelectStage;
            rdoStage1.Text = Str.STAGE1;
            rdoStage2.Text = Str.STAGE2;

            btnCycleRun_LDStackerLoading.Text = Str.btnCycleRun_LDStackerLoading;
            btnCycleRun_ULDStackerLoading.Text = Str.btnCycleRun_ULDStackerLoading;
            btnCycleRun_LDPkr_St1_Place.Text = Str.btnCycleRun_LDPkr_St1_Place;
            btnMappingCamAlignCycleRun.Text = Str.btnMappingCamAlignCycleRun;
            btnStageCycleRun.Text = Str.btnStageCycleRun;
            btnCycleRun_ULDPkr_St1_CleanerPlace.Text = Str.btnCycleRun_ULDPkr_St1_CleanerPlace;
            btnCycleRun_CleannerRun.Text = Str.btnCycleRun_CleannerRun;
            btnCycleRun_ULDPkr_Cleaner_ULDPlace.Text = Str.btnCycleRun_ULDPkr_Cleaner_ULDPlace;
            btnStageChuckCleanningCycleRun.Text = Str.btnStageChuckCleanningCycleRun;
            btnStageBarCleanningCycleRun.Text = Str.btnStageBarCleanningCycleRun;

            btnSpindleZAllReadyPos.Text = Str.btnSpindleZAllReadyPos;
            btnNonContactRun.Text = Str.btnNonContactRun;
            btnChuckContactRun.Text = Str.btnChuckContactRun;
            btnChuckNonContactRun.Text = Str.btnChuckNonContactRun;
            btnSt1ChuckContactCntReset.Text = Str.btnSt1ChuckContactCntReset;
            btnSt2ChuckContactCntReset.Text = Str.btnSt2ChuckContactCntReset;
            btnChangeBlade.Text = Str.btnChangeBlade;
            btnCheckIOverCut.Text = Str.btnCheckIOverCut;
            gbxInverterIn.Text = Str.INVERTER;
            btnINVERTER1_POWER.Text = Str.btnINVERTER1_POWER;
            btnINVERTER2_POWER.Text = Str.btnINVERTER2_POWER;
            btnInverter1Com.Text = Str.btnInverter1Com;
            btnInverter2Com.Text = Str.btnInverter2Com;
            btnSpindle1_Run.Text = Str.btnSpindle1_Run;
            btnSpindle2_Run.Text = Str.btnSpindle2_Run;
            btnSp1Send.Text = Str.SEND;
            btnSp2Send.Text = Str.SEND;

            SAVE_LASER_CHUCK_CAL_PITCH.Text = Str.SAVE;
            SAVE_STAGE_AVERAGE.Text = Str.SAVE;
            SAVE_LASER_GRADIENT.Text = Str.SAVE;
            SAVE_LASER_MEASURE_LOCATION.Text = Str.SAVE;
            MOVE_LASER_MEASURE_LOCATION.Text = Str.MOVE;

            gbxStage1Sensor.Text = Str.SENSOR;
            gbxSpindleSensor.Text = Str.SENSOR;
            gbxStackerSensor.Text = Str.SENSOR;
            gbxCleaner_Sensor.Text = Str.SENSOR;
            swRepeat.Text = Str.swRepeat;

            lbStageMove.Text = Str.MOVE;
            lbPickerMove.Text = Str.MOVE;
            lbCleanerMove.Text = Str.MOVE;

            btnStageLDPos.Text = Str.btnStageLDPos;
            btnStageCenterMappingCam.Text = Str.btnStageCenterMappingCam;
            btnStageCenterSpindleCam.Text = Str.btnStageCenterSpindleCam;
            btnStageSpindle2CamPos.Text = Str.btnStageSpindle2CamPos;
            btnStageCleanRun.Text = Str.btnStageCleanRun;
            btnSpindleReady.Text = Str.btnSpindleReady;
            btnSlipContackStartPos.Text = Str.btnSlipContackStartPos;
            btnNonContackStartPos.Text = Str.btnNonContackStartPos;
            btnStage0ChuckContackStartPos.Text = Str.btnStage0ChuckContackStartPos;
            btnStage90ChuckContackStartPos.Text = Str.btnStage90ChuckContackStartPos;

            btnLDPkrLDStackerPickupOneCycle.Text = Str.btnLDPkrLDStackerPickupOneCycle;
            btnLDSheetPreAlignTest.Text = Str.btnLDSheetPreAlignTest;

            btnLDStckReadyPosMove.Text = Str.btnLDStckReadyPosMove;
            btnLDStckFilmChkMove.Text = Str.btnLDStckFilmChkMove;
            btnLDStckLoadingChkMove.Text = Str.btnLDStckLoadingChkMove;
            btnULDStckReadyPosMove.Text = Str.btnULDStckReadyPosMove;
            btnULDStckFilmChkMove.Text = Str.btnULDStckFilmChkMove;
            btnULDStckUnloadingChkMove.Text = Str.btnULDStckUnloadingChkMove;

            btnLDPkrLDStackerPickupPos.Text = Str.btnLDPkrLDStackerPickupPos;
            btnLDPkrPreAlignCamPos.Text = Str.btnLDPkrPreAlignCamPos;
            btnLDPkr2eaCheckPos.Text = Str.btnLDPkr2eaCheckPos;
            btnLDPkrStage1PlacePos.Text = Str.btnLDPkrStage1PlacePos;
            btnLDPkrStage2PlacePos.Text = Str.btnLDPkrStage2PlacePos;
            btnLDPkrZUp.Text = Str.btnLDPkrZUp;
            btnLDPkrZDown.Text = Str.btnLDPkrZDown;

            btnULDPkrStage1PickupPos.Text = Str.btnULDPkrStage1PickupPos;
            btnULDPkrStage2PickupPos.Text = Str.btnULDPkrStage2PickupPos;
            btnULDPkrSpinnerTablePlacePos.Text = Str.btnULDPkrSpinnerTablePlacePos;
            btnULDPkrULDStackerPlace.Text = Str.btnULDPkrULDStackerPlace;
            btnULDPkrZUp.Text = Str.btnULDPkrZUp;
            btnULDPkrDown.Text = Str.btnULDPkrDown;

            btnSpinnerThReadyPos.Text = Str.btnSpinnerThReadyPos;
            btnNozzleThReadyPos.Text = Str.btnNozzleThReadyPos;
            btnNozzleThSpinnerTableCenterPos.Text = Str.btnNozzleThSpinnerTableCenterPos;

            btnSpinnerUpDown.Text = Str.btnSpinnerUpDown;
            btnSpinnerAirBlow.Text = Str.btnSpinnerAirBlow;
            btnNozzleWaterZetAir.Text = Str.btnNozzleWaterZetAir;
            btnCleannecrAirBlow.Text = Str.btnCleannecrAirBlow;
            btnSpinnerTableVac.Text = Str.btnSpinnerTableVac;
            btnSpinnerTableBlow.Text = Str.btnSpinnerTableBlow;
            btnNozzleWaterZetWater.Text = Str.btnNozzleWaterZetWater;

            btnLDPkrVac1.Text = Str.btnLDPkrVac1;
            btnLDPkrBlow.Text = Str.btnLDPkrBlow;
            btnULDPkrVac1.Text = Str.btnULDPkrVac1;

            btnStageChuck.Text = Str.btnStageChuck;
            btnStageVac.Text = Str.btnStageVac;
            btnStageRjt.Text = Str.btnStageRjt;
            btnStageAirCurtain.Text = Str.btnStageAirCurtain;
            btnStageWaterJetAir.Text = Str.btnStageWaterJetAir;
            btnSpindleDoorCleanWater.Text = Str.btnSpindleDoorCleanWater;
            btnStageWaterJetWater.Text = Str.btnStageWaterJetWater;
            btnWaterCaseDrainWater.Text = Str.btnWaterCaseDrainWater;
            btnStageWaterCurtain.Text = Str.btnStageWaterCurtain;

            btnSpNCSCoverOP.Text = Str.btnSpNCSCoverOP;
            btnSpNCSWater.Text = Str.btnSpNCSWater;
            btnSpNCSAirBlow.Text = Str.btnSpNCSAirBlow;
            btnSpWaterCurtainOnOff.Text = Str.btnSpWaterCurtainOnOff;
            btnSpWheelCoverOC.Text = Str.btnSpWheelCoverOC;
            btnSpWheelCoverWater.Text = Str.btnSpWheelCoverWater;
            btnSpSetUpBlow.Text = Str.btnSpSetUpBlow;
            btnSpBladeCleanWater.Text = Str.btnSpBladeCleanWater;
            btnSpDicingNozzleWater.Text = Str.btnSpDicingNozzleWater;
            btnSpAirCurtainOnOff.Text = Str.btnSpAirCurtainOnOff;
            btnSpWaterJetAir.Text = Str.btnSpWaterJetAir;
            btnSpindleCaseAir.Text = Str.btnSpindleCaseAir;
            btnSpLockAir.Text = Str.btnSpLockAir;
        }

        public void Ini()
        {
            if (DEF.ManualPage < 0) SCREEN_CHAGE(swMenaul_0, EventArgs.Empty);

            CInt.Is[CInt.ManualRepeatDelay] = Convert.ToInt32(editREPEAT_TIME.Text);
            lbSpeed.Text = CMC.Is[CMC.ManualRunRate].ToString();
            ChkBladeFirstResult.Checked = false;

            chSp1Con.SetItemChecked(0, Colibri.m_ControlWord[(int)eINVERTER.SP1].SwitchOn == 1 ? true : false);
            chSp1Con.SetItemChecked(1, Colibri.m_ControlWord[(int)eINVERTER.SP1].EnableVoltage == 1 ? true : false);
            chSp1Con.SetItemChecked(2, Colibri.m_ControlWord[(int)eINVERTER.SP1].QuickStop == 1 ? true : false);
            chSp1Con.SetItemChecked(3, Colibri.m_ControlWord[(int)eINVERTER.SP1].EnableOperation == 1 ? true : false);
            chSp1Con.SetItemChecked(4, Colibri.m_ControlWord[(int)eINVERTER.SP1].Mode0 == 1 ? true : false);
            chSp1Con.SetItemChecked(5, Colibri.m_ControlWord[(int)eINVERTER.SP1].Mode1 == 1 ? true : false);
            chSp1Con.SetItemChecked(6, Colibri.m_ControlWord[(int)eINVERTER.SP1].Mode2 == 1 ? true : false);
            chSp1Con.SetItemChecked(7, Colibri.m_ControlWord[(int)eINVERTER.SP1].FaultReset == 1 ? true : false);
            chSp1Con.SetItemChecked(8, Colibri.m_ControlWord[(int)eINVERTER.SP1].Hold == 1 ? true : false);
            chSp1Con.SetItemChecked(9, Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved9 == 1 ? true : false);
            chSp1Con.SetItemChecked(10, Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved10 == 1 ? true : false);
            chSp1Con.SetItemChecked(11, Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved11 == 1 ? true : false);
            chSp1Con.SetItemChecked(12, Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved12 == 1 ? true : false);
            chSp1Con.SetItemChecked(13, Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved13 == 1 ? true : false);
            chSp1Con.SetItemChecked(14, Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved14 == 1 ? true : false);
            chSp1Con.SetItemChecked(15, Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved15 == 1 ? true : false);

            chSp2Con.SetItemChecked(0, Colibri.m_ControlWord[(int)eINVERTER.SP2].SwitchOn == 1 ? true : false);
            chSp2Con.SetItemChecked(1, Colibri.m_ControlWord[(int)eINVERTER.SP2].EnableVoltage == 1 ? true : false);
            chSp2Con.SetItemChecked(2, Colibri.m_ControlWord[(int)eINVERTER.SP2].QuickStop == 1 ? true : false);
            chSp2Con.SetItemChecked(3, Colibri.m_ControlWord[(int)eINVERTER.SP2].EnableOperation == 1 ? true : false);
            chSp2Con.SetItemChecked(4, Colibri.m_ControlWord[(int)eINVERTER.SP2].Mode0 == 1 ? true : false);
            chSp2Con.SetItemChecked(5, Colibri.m_ControlWord[(int)eINVERTER.SP2].Mode1 == 1 ? true : false);
            chSp2Con.SetItemChecked(6, Colibri.m_ControlWord[(int)eINVERTER.SP2].Mode2 == 1 ? true : false);
            chSp2Con.SetItemChecked(7, Colibri.m_ControlWord[(int)eINVERTER.SP2].FaultReset == 1 ? true : false);
            chSp2Con.SetItemChecked(8, Colibri.m_ControlWord[(int)eINVERTER.SP2].Hold == 1 ? true : false);
            chSp2Con.SetItemChecked(9, Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved9 == 1 ? true : false);
            chSp2Con.SetItemChecked(10, Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved10 == 1 ? true : false);
            chSp2Con.SetItemChecked(11, Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved11 == 1 ? true : false);
            chSp2Con.SetItemChecked(12, Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved12 == 1 ? true : false);
            chSp2Con.SetItemChecked(13, Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved13 == 1 ? true : false);
            chSp2Con.SetItemChecked(14, Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved14 == 1 ? true : false);
            chSp2Con.SetItemChecked(15, Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved15 == 1 ? true : false);

            //SAFETY MODE SWITCH 추가됨
            btnFrameDoor.Visible = DATA_.InfoSafetyMode == (int)eUSE.Use ? false : true;

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();


            if (CMC.Is[CMC.UseSpinnerTableUpDn] == (int)eUSE.NotUse) {
                btnSpinnerUpDown.Visible = false;
                lblCleanerOut5.Visible = false;
                lblCleanerOut6.Visible = false;
            }
            else {
                btnSpinnerUpDown.Visible = true;
                lblCleanerOut5.Visible = true;
                lblCleanerOut6.Visible = true;
            }

            BtnAutoMeasureZeroPos.Enabled = false;
            PARA_VIEW();
            F.Manual.timer.Enabled = true;
            F.Manual.Show();
        }

        public void PARA_VIEW()
        {
            LBL_LASER_MEASURE_INI_POS.Text = CMC.Is[LBL_LASER_MEASURE_INI_POS.TabIndex].ToString();
            LBL_ST_ZERO_VOLT.Text = CMC.Is[LBL_ST_ZERO_VOLT.TabIndex].ToString();
            LBL_GRADIENT.Text = DATA_.Gradient.ToString();

            LBL_LASER_STAGE_AVER_X.Text = CMC.Is[LBL_LASER_STAGE_AVER_X.TabIndex].ToString();
            LBL_LASER_STAGE_AVER_Y.Text = CMC.Is[LBL_LASER_STAGE_AVER_Y.TabIndex].ToString();
            LBL_STAGE_AVERAGE.Text = CMC.Is[LBL_STAGE_AVERAGE.TabIndex].ToString();
        }

        private void LBL_MCPara_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string msg = CMC.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, false);
            lbl.BackColor = Color.White;

            double dVAL = double.Parse(lbl.Text);
            if (lbl.TabIndex == CMC.LaserMeasureSt1ZeroVolt)
            {
                FileWR_.WriteMCPara(CMC.LaserMeasureSt1ZeroVolt, dVAL);
            }
            if (lbl.TabIndex == CMC.LaserMeasureSt2ZeroVolt)
            {
                FileWR_.WriteMCPara(CMC.LaserMeasureSt2ZeroVolt, dVAL);
            }
        }

        private void LBL_DATA_PARA_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string MSG = lbl.Tag.ToString();
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(MSG, ref lbl, false);
            lbl.BackColor = Color.White;
        }

        private void FRMManual_Activated(object sender, EventArgs e)
        {
            CInt.Is[CInt.ManualRepeatDelay] = Convert.ToInt32(editREPEAT_TIME.Text);
            lbSpeed.Text = CMC.Is[CMC.ManualRunRate].ToString();
            ChkBladeFirstResult.Checked = false;
        }

        private void editREPEAT_TIME_DoubleClick(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            int NewVALUE = (int)UTIL_.OpenKeypad("REPEAT TIME", Convert.ToDouble(editREPEAT_TIME.Text), false);
            CInt.Is[CInt.ManualRepeatDelay] = NewVALUE;
            lbl.BackColor = Color.White;
            editREPEAT_TIME.Text = NewVALUE.ToString();
        }
        private void LBL_NONCONTACT_REPEAT_CNT_DoubleClick(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            double NewVALUE = UTIL_.OpenKeypad("NON-CONTACT REPEAT COUNT", Convert.ToDouble(LBL_NonContatRepeatCnt.Text), false);
            if (NewVALUE > 50)
            {
                DATA_.iMANUAL.Message = DATA_.MCLanguage == (int)eLanguage.Korea ? "50회 이상  할 수 없습니다 !" : "REPEAT SETTING COUNT 1~50";
                MessageBox.Show(DATA_.iMANUAL.Message);
                NewVALUE = 1;
            }
            lbl.BackColor = Color.White;
            LBL_NonContatRepeatCnt.Text = NewVALUE.ToString();
        }

        private void lbSpeed_DoubleClick(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            double NewVALUE = UTIL_.OpenKeypad("MANUAL SPEED RATE", CMC.Is[CMC.ManualRunRate], false);
            lbl.BackColor = Color.SlateBlue;
            try
            {
                double dSPD = NewVALUE;
                if (dSPD > 100)
                {
                    UTIL_.PrintMassage("값은 100을 넘을 수 없습니다 !" + ETC.CrLf + "MAX VALUE IS 100 !", false, true);
                    return;
                }
                if (dSPD < 1)
                {
                    UTIL_.PrintMassage("잘못된 입력입니다." + ETC.CrLf + "BAD INPUT", false, true);
                    return;
                }
                FileWR_.WriteMCPara(CMC.ManualRunRate, dSPD);
                lbSpeed.Text = CMC.Is[CMC.ManualRunRate].ToString();
            }
            catch (Exception Exp)
            {
                LogWR_.SaveLogException("FRMManual->lbSpeed_DoubleClick", Exp);
                UTIL_.PrintMassage("잘못된 입력입니다!" + ETC.CrLf + "BAD INTPUT !", false, true);
            }
        }

        private void swRepeat_Click(object sender, EventArgs e)
        {
            SUBFRM_.gManualRepeat.sMSG = DATA_.iMANUAL.Label;
            SUBFRM_.gManualRepeat.INI_();
        }

        public void CHK_SPINDLE_ZONE()
        {
            btnSpWheelCoverO_SP1.BackColor = CDO.Is[CDO.SPINDLE1_WHEEL_COVER_OPEN] ? Color.Red : Color.DarkRed;
            btnSpWheelCoverO_SP2.BackColor = CDO.Is[CDO.SPINDLE2_WHEEL_COVER_OPEN] ? Color.Red : Color.DarkRed;
            btnSpWheelCoverC_SP1.BackColor = CDO.Is[CDO.SPINDLE1_WHEEL_COVER_CLOSE] ? Color.Red : Color.DarkRed;
            btnSpWheelCoverC_SP2.BackColor = CDO.Is[CDO.SPINDLE2_WHEEL_COVER_CLOSE] ? Color.Red : Color.DarkRed;

            //FUNCTION
            lblComSp1.BackColor = Iverter.m_IsOpen[(int)eINVERTER.SP1] == true ? Color.Lime : Color.Green;
            lblComSp2.BackColor = Iverter.m_IsOpen[(int)eINVERTER.SP2] == true ? Color.Lime : Color.Green;

            lblDicingOut0.BackColor = CDO.Is[CDO.SPINDLE1_POWER] ? Color.Red : Color.DarkRed;
            lblDicingOut1.BackColor = CDO.Is[CDO.SPINDLE2_POWER] ? Color.Red : Color.DarkRed;

            btnChangeBlade.Enabled = !Iverter.GetState((int)eINVERTER.SP1) && !Iverter.GetState((int)eINVERTER.SP2) ? true : false;

            dDISTANCE = rbtnST1.Checked ? CDbl.Is[CDbl.CurLaserDistanceSt1] : CDbl.Is[CDbl.CurLaserDistanceSt2];
            lbLaserSensorValue.Text = "LASER SENSOR VALUE(V / mm) : " + CAI.Volt[CAI.LASER_SENSOR].ToString("N3") + "V / " + dDISTANCE.ToString() + "mm [Align Z-Axis CPos : " + CM.STS[CM.AlignZ].CurrentPosition.ToString() + "]";
            LBL_LASER_MEASURE_INI_POS.TabIndex = rbtnST1.Checked ? CMC.LaserMeasureSt1ZPos : CMC.LaserMeasureSt2ZPos;
            laSTAGE_LASER_MEASURE_ZERO_SET_POS.Text = rbtnST1.Checked ? "- STAGE1 MEASUREMENT ZERO POSITION (mm)" : "- STAGE2 MEASUREMENT ZERO POSITION (mm)";
            LBL_ST_ZERO_VOLT.TabIndex = rbtnST1.Checked ? CMC.LaserMeasureSt1ZeroVolt : CMC.LaserMeasureSt2ZeroVolt;
            string infoZeroVolt = rbtnST1.Checked ? "- STAGE1 MEASURE ZERO POS OFFSET VOLT (V) = " + CMC.Is[CMC.LaserMeasureSt1ZeroVolt].ToString() : "- STAGE2 MEASURE ZERO POS OFFSET VOLT (V) = " + CMC.Is[CMC.LaserMeasureSt2ZeroVolt].ToString();
            laSTAGE_MEASURE_ZERO_POS_OFFSET_VOLT.Text = infoZeroVolt + " [Gradient : " + DATA_.Gradient.ToString() + "]";

            LBL_STAGE_AVERAGE.TabIndex = rbtnST1.Checked ? CMC.St1ChuckAverage : CMC.St2ChuckAverage;
            lbStage_Average.Text = rbtnST1.Checked ? "- STAGE1 AVERAGE (mm)" : "- STAGE2 AVERAGE (mm)";

            if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Chuck)
            {
                btnNonContactRun.Enabled = false;
                btnChuckNonContactRun.Enabled = false;
            }
            else
            {
                btnNonContactRun.Enabled = true;
                btnChuckNonContactRun.Enabled = true;
            }

            btnSpindle1_Run.BackColor = Iverter.GetState((int)eINVERTER.SP1) ? Color.Lime : Color.White;
            btnSpindle2_Run.BackColor = Iverter.GetState((int)eINVERTER.SP2) ? Color.Lime : Color.White;

            if (!CDO.Is[CDO.SPINDLE1_POWER]) btnSp1Send.Enabled = false;
            else btnSp1Send.Enabled = Iverter.m_IsOpen[(int)eINVERTER.SP1] && CBit.Is[CBit.Sp1COM] ? false : true;
            if (!CDO.Is[CDO.SPINDLE2_POWER]) btnSp2Send.Enabled = false;
            else btnSp2Send.Enabled = Iverter.m_IsOpen[(int)eINVERTER.SP2] && CBit.Is[CBit.Sp2COM] ? false : true;

            btnSpindle1_Run.Enabled = CDO.Is[CDO.SPINDLE1_POWER] && !btnSp1Send.Enabled ? true : false;
            btnSpindle2_Run.Enabled = CDO.Is[CDO.SPINDLE2_POWER] && !btnSp2Send.Enabled ? true : false;

            lbSp1ActRpm.Text = "SP1 ACT RPM : " + Iverter.mConvActRPM[(int)eINVERTER.SP1].ToString();
            lbSp2ActRpm.Text = "SP2 ACT RPM : " + Iverter.mConvActRPM[(int)eINVERTER.SP2].ToString();
            lbSp1ActCurrent.Text = "SP1 ACT CUR : " + Iverter.mConvActCurrent[(int)eINVERTER.SP1].ToString();
            lbSp2ActCurrent.Text = "SP2 ACT CUR : " + Iverter.mConvActCurrent[(int)eINVERTER.SP2].ToString();
            lbSp1DrvError.Text = "SP1 Drv ERROR : " + Iverter.m_ushError[(int)eINVERTER.SP1].ToString();
            lbSp2DrvError.Text = "SP2 Drv ERROR : " + Iverter.m_ushError[(int)eINVERTER.SP2].ToString();

            if (SpindleReview) return;
            chSp1Status.SetItemChecked(0, Colibri.mRecData[(int)eINVERTER.SP1].con.ReadyToSwitchOn == 1 ? true : false);
            chSp1Status.SetItemChecked(1, Colibri.mRecData[(int)eINVERTER.SP1].con.SwitchedOn == 1 ? true : false);
            chSp1Status.SetItemChecked(2, Colibri.mRecData[(int)eINVERTER.SP1].con.OperationEnabled == 1 ? true : false);
            chSp1Status.SetItemChecked(3, Colibri.mRecData[(int)eINVERTER.SP1].con.Fault == 1 ? true : false);
            chSp1Status.SetItemChecked(4, Colibri.mRecData[(int)eINVERTER.SP1].con.VoltageEnabled == 1 ? true : false);
            chSp1Status.SetItemChecked(5, Colibri.mRecData[(int)eINVERTER.SP1].con.QuickStop == 1 ? true : false);
            chSp1Status.SetItemChecked(6, Colibri.mRecData[(int)eINVERTER.SP1].con.SwitchOnDisabled == 1 ? true : false);
            chSp1Status.SetItemChecked(7, Colibri.mRecData[(int)eINVERTER.SP1].con.Warning == 1 ? true : false);
            chSp1Status.SetItemChecked(8, Colibri.mRecData[(int)eINVERTER.SP1].con.Reserved == 1 ? true : false);
            chSp1Status.SetItemChecked(9, Colibri.mRecData[(int)eINVERTER.SP1].con.Remote == 1 ? true : false);
            chSp1Status.SetItemChecked(10, Colibri.mRecData[(int)eINVERTER.SP1].con.TargetReached == 1 ? true : false);
            chSp1Status.SetItemChecked(11, Colibri.mRecData[(int)eINVERTER.SP1].con.InternalLimitActive == 1 ? true : false);
            chSp1Status.SetItemChecked(12, Colibri.mRecData[(int)eINVERTER.SP1].con.SpeedZero == 1 ? true : false);
            chSp1Status.SetItemChecked(13, Colibri.mRecData[(int)eINVERTER.SP1].con.MaxTargetTorqueReached == 1 ? true : false);
            chSp1Status.SetItemChecked(14, Colibri.mRecData[(int)eINVERTER.SP1].con.Reserved14 == 1 ? true : false);
            chSp1Status.SetItemChecked(15, Colibri.mRecData[(int)eINVERTER.SP1].con.Reserved15 == 1 ? true : false);

            chSp2Status.SetItemChecked(0, Colibri.mRecData[(int)eINVERTER.SP2].con.ReadyToSwitchOn == 1 ? true : false);
            chSp2Status.SetItemChecked(1, Colibri.mRecData[(int)eINVERTER.SP2].con.SwitchedOn == 1 ? true : false);
            chSp2Status.SetItemChecked(2, Colibri.mRecData[(int)eINVERTER.SP2].con.OperationEnabled == 1 ? true : false);
            chSp2Status.SetItemChecked(3, Colibri.mRecData[(int)eINVERTER.SP2].con.Fault == 1 ? true : false);
            chSp2Status.SetItemChecked(4, Colibri.mRecData[(int)eINVERTER.SP2].con.VoltageEnabled == 1 ? true : false);
            chSp2Status.SetItemChecked(5, Colibri.mRecData[(int)eINVERTER.SP2].con.QuickStop == 1 ? true : false);
            chSp2Status.SetItemChecked(6, Colibri.mRecData[(int)eINVERTER.SP2].con.SwitchOnDisabled == 1 ? true : false);
            chSp2Status.SetItemChecked(7, Colibri.mRecData[(int)eINVERTER.SP2].con.Warning == 1 ? true : false);
            chSp2Status.SetItemChecked(8, Colibri.mRecData[(int)eINVERTER.SP2].con.Reserved == 1 ? true : false);
            chSp2Status.SetItemChecked(9, Colibri.mRecData[(int)eINVERTER.SP2].con.Remote == 1 ? true : false);
            chSp2Status.SetItemChecked(10, Colibri.mRecData[(int)eINVERTER.SP2].con.TargetReached == 1 ? true : false);
            chSp2Status.SetItemChecked(11, Colibri.mRecData[(int)eINVERTER.SP2].con.InternalLimitActive == 1 ? true : false);
            chSp2Status.SetItemChecked(12, Colibri.mRecData[(int)eINVERTER.SP2].con.SpeedZero == 1 ? true : false);
            chSp2Status.SetItemChecked(13, Colibri.mRecData[(int)eINVERTER.SP2].con.MaxTargetTorqueReached == 1 ? true : false);
            chSp2Status.SetItemChecked(14, Colibri.mRecData[(int)eINVERTER.SP2].con.Reserved14 == 1 ? true : false);
            chSp2Status.SetItemChecked(15, Colibri.mRecData[(int)eINVERTER.SP2].con.Reserved15 == 1 ? true : false);

            Colibri.m_ControlWord[(int)eINVERTER.SP1].SwitchOn = (byte)(chSp1Con.GetItemChecked(0) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].EnableVoltage = (byte)(chSp1Con.GetItemChecked(1) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].QuickStop = (byte)(chSp1Con.GetItemChecked(2) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].EnableOperation = (byte)(chSp1Con.GetItemChecked(3) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Mode0 = (byte)(chSp1Con.GetItemChecked(4) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Mode1 = (byte)(chSp1Con.GetItemChecked(5) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Mode2 = (byte)(chSp1Con.GetItemChecked(6) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].FaultReset = (byte)(chSp1Con.GetItemChecked(7) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Hold = (byte)(chSp1Con.GetItemChecked(8) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved9 = (byte)(chSp1Con.GetItemChecked(9) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved10 = (byte)(chSp1Con.GetItemChecked(10) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved11 = (byte)(chSp1Con.GetItemChecked(11) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved12 = (byte)(chSp1Con.GetItemChecked(12) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved13 = (byte)(chSp1Con.GetItemChecked(13) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved14 = (byte)(chSp1Con.GetItemChecked(14) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP1].Reserved15 = (byte)(chSp1Con.GetItemChecked(15) == true ? 0x01 : 0x00);

            Colibri.m_ControlWord[(int)eINVERTER.SP2].SwitchOn = (byte)(chSp2Con.GetItemChecked(0) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].EnableVoltage = (byte)(chSp2Con.GetItemChecked(1) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].QuickStop = (byte)(chSp2Con.GetItemChecked(2) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].EnableOperation = (byte)(chSp2Con.GetItemChecked(3) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Mode0 = (byte)(chSp2Con.GetItemChecked(4) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Mode1 = (byte)(chSp2Con.GetItemChecked(5) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Mode2 = (byte)(chSp2Con.GetItemChecked(6) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].FaultReset = (byte)(chSp2Con.GetItemChecked(7) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Hold = (byte)(chSp2Con.GetItemChecked(8) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved9 = (byte)(chSp2Con.GetItemChecked(9) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved10 = (byte)(chSp2Con.GetItemChecked(10) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved11 = (byte)(chSp2Con.GetItemChecked(11) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved12 = (byte)(chSp2Con.GetItemChecked(12) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved13 = (byte)(chSp2Con.GetItemChecked(13) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved14 = (byte)(chSp2Con.GetItemChecked(14) == true ? 0x01 : 0x00);
            Colibri.m_ControlWord[(int)eINVERTER.SP2].Reserved15 = (byte)(chSp2Con.GetItemChecked(15) == true ? 0x01 : 0x00);

            int nST = rbtnST1.Checked ? 0 : 1;
            //BLADE STATES (NON)
            GRD_INFO_CONTACT[1, 1].Value = BLADE_.NonStatus[(int)eSpindle.Sp1] == (int)eBladeState.Use ? "USE" : "NEW";
            GRD_INFO_CONTACT[2, 1].Value = BLADE_.NonStatus[(int)eSpindle.Sp2] == (int)eBladeState.Use ? "USE" : "NEW";
            //BLADE STAGE (CHUCK)
            GRD_INFO_CONTACT[1, 2].Value = BLADE_.SP1ChuckStatus[nST] == (int)eBladeState.Use ? "USE" : "NEW";
            GRD_INFO_CONTACT[2, 2].Value = BLADE_.SP2ChuckStatus[nST] == (int)eBladeState.Use ? "USE" : "NEW"; ;
            //STANDARD EXPOSURE 
            GRD_INFO_CONTACT[1, 3].Value = BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000") + " / " + CDbl.Is[CDbl.CurExposureSp1].ToString("0.000");
            GRD_INFO_CONTACT[2, 3].Value = BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000") + " / " + CDbl.Is[CDbl.CurExposureSp2].ToString("0.000");
            if (BLADE_.UseExposure[(int)eSpindle.Sp1] > CDbl.Is[CDbl.CurExposureSp1]) GRD_INFO_CONTACT[1, 3].Style.BackColor = Color.Red;
            else GRD_INFO_CONTACT[1, 3].Style.BackColor = Color.White;
            if (BLADE_.UseExposure[(int)eSpindle.Sp2] > CDbl.Is[CDbl.CurExposureSp2]) GRD_INFO_CONTACT[2, 3].Style.BackColor = Color.Red;
            else GRD_INFO_CONTACT[2, 3].Style.BackColor = Color.White;

            GRD_INFO_CONTACT[1, 4].Value = CDbl.Is[CDbl.Sp1ContactStart].ToString("0.000");
            GRD_INFO_CONTACT[2, 4].Value = CDbl.Is[CDbl.Sp2ContactStart].ToString("0.000");

            GRD_INFO_CONTACT[1, 5].Value = CM.STS[CM.SpindleZ1].CurrentPosition == 0 ? "0" : CM.STS[CM.SpindleZ1].CurrentPosition.ToString("0.000");
            GRD_INFO_CONTACT[2, 5].Value = CM.STS[CM.SpindleZ2].CurrentPosition == 0 ? "0" : CM.STS[CM.SpindleZ2].CurrentPosition.ToString("0.000");

            GRD_INFO_CONTACT[1, 6].Value = CDbl.Is[CDbl.Sp1ContactEnd] == 0 ? "0" : CDbl.Is[CDbl.Sp1ContactEnd].ToString("0.000");
            GRD_INFO_CONTACT[2, 6].Value = CDbl.Is[CDbl.Sp2ContactEnd] == 0 ? "0" : CDbl.Is[CDbl.Sp2ContactEnd].ToString("0.000");

            //CHUCK RESULT
            GRD_INFO_CONTACT[1, 7].Value = CMC.Is[CMC.Sp1ChuckContackResult[nST]] == 0 ? "0" : CMC.Is[CMC.Sp1ChuckContackResult[nST]].ToString("0.000");
            GRD_INFO_CONTACT[2, 7].Value = CMC.Is[CMC.Sp2ChuckContackResult[nST]] == 0 ? "0" : CMC.Is[CMC.Sp2ChuckContackResult[nST]].ToString("0.000");

            GRD_INFO_CONTACT[1, 8].Value = CDbl.Is[CDbl.Sp1NonSensing1] == 0 ? "0" : CDbl.Is[CDbl.Sp1NonSensing1].ToString("0.000");
            GRD_INFO_CONTACT[2, 8].Value = CDbl.Is[CDbl.Sp2NonSensing1] == 0 ? "0" : CDbl.Is[CDbl.Sp2NonSensing1].ToString("0.000");

            GRD_INFO_CONTACT[1, 9].Value = CDbl.Is[CDbl.Sp1NonSensing2] == 0 ? "0" : CDbl.Is[CDbl.Sp1NonSensing2].ToString("0.000");
            GRD_INFO_CONTACT[2, 9].Value = CDbl.Is[CDbl.Sp2NonSensing2] == 0 ? "0" : CDbl.Is[CDbl.Sp2NonSensing2].ToString("0.000");

            GRD_INFO_CONTACT[1, 10].Value = CMC.Is[CMC.SP1NonContactResult].ToString("0.000");
            GRD_INFO_CONTACT[2, 10].Value = CMC.Is[CMC.SP2NonContactResult].ToString("0.000");

            //CHUCK-NON NON RESULT
            GRD_INFO_CONTACT[1, 11].Value = CDbl.Is[CDbl.Sp1ChuckNonNonResultPos[nST]] == 0 ? "0" : CDbl.Is[CDbl.Sp1ChuckNonNonResultPos[nST]].ToString("0.000");
            GRD_INFO_CONTACT[2, 11].Value = CDbl.Is[CDbl.Sp2ChuckNonNonResultPos[nST]] == 0 ? "0" : CDbl.Is[CDbl.Sp2ChuckNonNonResultPos[nST]].ToString("0.000");

            //CHUCK-NON CHUCK RESULT
            GRD_INFO_CONTACT[1, 12].Value = CDbl.Is[CDbl.Sp1ChuckNonChuckResultPos[nST]] == 0 ? "0" : CDbl.Is[CDbl.Sp1ChuckNonChuckResultPos[nST]].ToString("0.000");
            GRD_INFO_CONTACT[2, 12].Value = CDbl.Is[CDbl.Sp2ChuckNonChuckResultPos[nST]] == 0 ? "0" : CDbl.Is[CDbl.Sp2ChuckNonChuckResultPos[nST]].ToString("0.000");

            //CHUCK-NON ZERO SET
            GRD_INFO_CONTACT[1, 13].Value = CMC.Is[CMC.Sp1NonChuckZeroSet[nST]] == 0 ? "0" : CMC.Is[CMC.Sp1NonChuckZeroSet[nST]].ToString("0.000");
            GRD_INFO_CONTACT[2, 13].Value = CMC.Is[CMC.Sp2NonChuckZeroSet[nST]] == 0 ? "0" : CMC.Is[CMC.Sp2NonChuckZeroSet[nST]].ToString("0.000");

            GRD_INFO_CONTACT[1, 14].Value = Iverter.mConvActRPM[(int)eINVERTER.SP1].ToString();
            GRD_INFO_CONTACT[2, 14].Value = Iverter.mConvActRPM[(int)eINVERTER.SP2].ToString();

            GRD_INFO_CONTACT[1, 15].Value = CAI.Conv[CAI.SP1_NCS].ToString();
            GRD_INFO_CONTACT[2, 15].Value = CAI.Conv[CAI.SP2_NCS].ToString();

            LBL_CHUCKCONTACT_TOTAL_COUNT.Text = "TOP : O ~ " + CInt.Is[CInt.TotalChuckContactCnt].ToString() + ETC.CrLf +
                                                "BTM : " + CInt.Is[CInt.TotalChuckContactCnt].ToString() + " ~ " + (CInt.Is[CInt.TotalChuckContactCnt] * 2).ToString();
            LBL_ST1_CHUCK_CONTACT_COUNT.Text = "STAGE 1 : " + CInt.Is[CInt.ChuckContactCnt1].ToString();
            LBL_ST2_CHUCK_CONTACT_COUNT.Text = "STAGE 2 : " + CInt.Is[CInt.ChuckContactCnt2].ToString();

            sStandardData = "*BLADE CURRENT DATA*" + ETC.CrLf +
                            "SPINDLE1 OD : " + CDbl.Is[CDbl.Sp1BladeOD].ToString() + ETC.CrLf +
                            "SPINDLE2 OD : " + CDbl.Is[CDbl.Sp2BladeOD].ToString() + ETC.CrLf +
                            "FLANGE OD : " + CDbl.Is[CDbl.FlangeOD].ToString();

            sStandardData1 = "-SPINDLE1 BLADE DATA-" + ETC.CrLf +
                            "SP1 NON RESULT : " + CMC.Is[CMC.SP1NonContactResult].ToString() + ETC.CrLf +
                            "SP1-ST1 CHUCK RESULT : " + CMC.Is[CMC.SP1St1ChuckContactResult].ToString() + ETC.CrLf +
                            "SP1-ST2 CHUCK RESULT : " + CMC.Is[CMC.SP1St2ChuckContactResult].ToString();
            //SP1ST1ChuckNon_NonResultPos
            sStandardData2 = "-SPINDLE2 BLADE DATA-" + ETC.CrLf +
                            "SP2 NON RESULT : " + CMC.Is[CMC.SP2NonContactResult].ToString() + ETC.CrLf +
                            "SP2-ST1 CHUCK RESULT : " + CMC.Is[CMC.SP2St1ChuckContactResult].ToString() + ETC.CrLf +
                            "SP2-ST2 CHUCK RESULT : " + CMC.Is[CMC.SP2St2ChuckContactResult].ToString();

            lblStandardBladeData.Text = sStandardData + "" + ETC.CrLf + "" + ETC.CrLf + sStandardData1 + "" + ETC.CrLf + "" + ETC.CrLf + sStandardData2;

            btnSt1ChuckContactCntReset.Enabled = true;
            btnSt2ChuckContactCntReset.Enabled = true;

            lbChuckContack_St1.BackColor = CDI.Is[CDI.TABLE1_CHUCK_CONTACT] ? Color.Lime : Color.DarkGreen;
            lbChuckContack_St2.BackColor = CDI.Is[CDI.TABLE2_CHUCK_CONTACT] ? Color.Lime : Color.DarkGreen;
            lbContack_St1.BackColor = CDO.Is[CDO.TABLE1_CHUCK_CONTACK] ? Color.Red : Color.DarkRed;
            lbContack_St2.BackColor = CDO.Is[CDO.TABLE2_CHUCK_CONTACK] ? Color.Red : Color.DarkRed;
            lbContackGround_St1.BackColor = CDO.Is[CDO.TABLE1_CHUCK_CONTACT_GROUND] ? Color.Red : Color.DarkRed;
            lbContackGround_St2.BackColor = CDO.Is[CDO.TABLE2_CHUCK_CONTACT_GROUND] ? Color.Red : Color.DarkRed;

            lbSP1_NCS_1.BackColor = CDI.Is[CDI.SP1_NCS_OK] ? Color.Lime : Color.DarkGreen;
            lbSP1_NCS_2.BackColor = CDI.Is[CDI.SP1_NCS_NG] ? Color.Lime : Color.DarkGreen;
            lbSP2_NCS_1.BackColor = CDI.Is[CDI.SP2_NCS_OK] ? Color.Lime : Color.DarkGreen;
            lbSP2_NCS_2.BackColor = CDI.Is[CDI.SP2_NCS_NG] ? Color.Lime : Color.DarkGreen;

            lSp1_NonOkSensingBit.BackColor = CBit.Is[CBit.Sp1_NonSensing] ? Color.Red : Color.DarkRed;
            lSp2_NonOkSensingBit.BackColor = CBit.Is[CBit.Sp2_NonSensing] ? Color.Red : Color.DarkRed;

            if (CBit.Is[CBit.ChuckNonContectInterlock]) {
                btnNonContactRun.Enabled = false;
                btnChuckContactRun.Enabled = false;
            }
            else {
                btnNonContactRun.Enabled = true;
                btnChuckContactRun.Enabled = true;
            }

            if (CBit.Is[CBit.FRMManualReView] || (OLD_STAGE_STATE != rbtnST1.Checked)) {
                OLD_STAGE_STATE = rbtnST1.Checked;
                CBit.Is[CBit.FRMManualReView] = false;
                PARA_VIEW();
            }
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            if (tabMENU.SelectedIndex == 0) {
                if (tabMANUAL.SelectedIndex == 0) {
                    #region >>STAGE
                    if (CM.STS[CM.TableX1].bAlram) btnX1.BackColor = Color.Red;
                    else if (CM.STS[CM.TableX1].bHomeComplete) btnX1.BackColor = Color.Yellow;
                    else btnX1.BackColor = Color.DimGray;

                    if (CM.STS[CM.TableT1].bAlram) btnT1.BackColor = Color.Red;
                    else if (CM.STS[CM.TableT1].bHomeComplete) btnT1.BackColor = Color.Yellow;
                    else btnT1.BackColor = Color.DimGray;

                    if (CM.STS[CM.TableX2].bAlram) btnX2.BackColor = Color.Red;
                    else if (CM.STS[CM.TableX2].bHomeComplete) btnX2.BackColor = Color.Yellow;
                    else btnX2.BackColor = Color.DimGray;

                    if (CM.STS[CM.TableT2].bAlram) btnT2.BackColor = Color.Red;
                    else if (CM.STS[CM.TableT2].bHomeComplete) btnT2.BackColor = Color.Yellow;
                    else btnT2.BackColor = Color.DimGray;

                    if (CM.STS[CM.SpindleY1].bAlram) btnY1.BackColor = Color.Red;
                    else if (CM.STS[CM.SpindleY1].bHomeComplete) btnY1.BackColor = Color.Yellow;
                    else btnY1.BackColor = Color.DimGray;

                    if (CM.STS[CM.SpindleY2].bAlram) btnY2.BackColor = Color.Red;
                    else if (CM.STS[CM.SpindleY2].bHomeComplete) btnY2.BackColor = Color.Yellow;
                    else btnY2.BackColor = Color.DimGray;

                    if (CM.STS[CM.SpindleZ1].bAlram) btnZ1.BackColor = Color.Red;
                    else if (CM.STS[CM.SpindleZ1].bHomeComplete) btnZ1.BackColor = Color.Yellow;
                    else btnZ1.BackColor = Color.DimGray;

                    if (CM.STS[CM.SpindleZ2].bAlram) btnZ2.BackColor = Color.Red;
                    else if (CM.STS[CM.SpindleZ2].bHomeComplete) btnZ2.BackColor = Color.Yellow;
                    else btnZ2.BackColor = Color.DimGray;

                    btnSelectX1.BackColor = btnSelectX1.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectT1.BackColor = btnSelectT1.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectX2.BackColor = btnSelectX2.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectT2.BackColor = btnSelectT2.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectY1.BackColor = btnSelectY1.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectY2.BackColor = btnSelectY2.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectZ1.BackColor = btnSelectZ1.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectZ2.BackColor = btnSelectZ2.Checked ? Color.OliveDrab : Color.DimGray;

                    lbCommandX1.Text = CM.STS[CM.TableX1].CurrentPosition.ToString() + " mm";
                    lbCommandT1.Text = CM.STS[CM.TableT1].CurrentPosition.ToString() + " mm";
                    lbCommandX2.Text = CM.STS[CM.TableX2].CurrentPosition.ToString() + " mm";
                    lbCommandT2.Text = CM.STS[CM.TableT2].CurrentPosition.ToString() + " mm";
                    lbCommandY1.Text = CM.STS[CM.SpindleY1].CurrentPosition.ToString() + " mm";
                    lbCommandY2.Text = CM.STS[CM.SpindleY2].CurrentPosition.ToString() + " mm";
                    lbCommandZ1.Text = CM.STS[CM.SpindleZ1].CurrentPosition.ToString() + " mm";
                    lbCommandZ2.Text = CM.STS[CM.SpindleZ2].CurrentPosition.ToString() + " mm";

                    lbSpeedX1.Text = Speed[0].ToString() + " mm/s";
                    lbSpeedT1.Text = Speed[1].ToString() + " deg/s";
                    lbSpeedX2.Text = Speed[2].ToString() + " mm/s";
                    lbSpeedT2.Text = Speed[3].ToString() + " deg/s";
                    lbSpeedY1.Text = Speed[4].ToString() + " mm/s";
                    lbSpeedY2.Text = Speed[5].ToString() + " mm/s";
                    lbSpeedZ1.Text = Speed[6].ToString() + " mm/s";
                    lbSpeedZ2.Text = Speed[7].ToString() + " mm/s";

                    lbDistanceX1.Text = Position[0].ToString() + " mm";
                    lbDistanceT1.Text = Position[1].ToString() + " deg";
                    lbDistanceX2.Text = Position[2].ToString() + " mm";
                    lbDistanceT2.Text = Position[3].ToString() + " deg";
                    lbDistanceY1.Text = Position[4].ToString() + " mm";
                    lbDistanceY2.Text = Position[5].ToString() + " mm";
                    lbDistanceZ1.Text = Position[6].ToString() + " mm";
                    lbDistanceZ2.Text = Position[7].ToString() + " mm";

                    btnStageChuck.Visible = true;
                    lblStageOut10.Visible = true;

                    for (int i = 0; i < 4; i++)
                    {
                        Label pLblStage = Controls.Find("lblStage" + i.ToString(), true).FirstOrDefault() as Label;
                        if (pLblStage != null)
                            if (int.TryParse(pLblStage.TabIndex.ToString(), out nTag)) { pLblStage.BackColor = CDI.Is[nTag] == true ? Color.LawnGreen : Color.OliveDrab; }
                    }
                    for (int i = 0; i < 13; i++)
                    {
                        Label plblStageOut = Controls.Find("lblStageOut" + i.ToString(), true).FirstOrDefault() as Label;
                        if (plblStageOut != null)
                            if (int.TryParse(plblStageOut.TabIndex.ToString(), out nTag)) { plblStageOut.BackColor = CDO.Is[nTag] == true ? Color.Red : Color.DarkRed; }
                    }
                    #endregion

                    #region >>SPINDLE
                    for (int i = 0; i < 6; i++)
                    {
                        Label pLblSpindle = Controls.Find("lblSpindle" + i.ToString(), true).FirstOrDefault() as Label;
                        if (pLblSpindle != null)
                        {
                            if (int.TryParse(pLblSpindle.TabIndex.ToString(), out nTag)) { pLblSpindle.BackColor = CDI.Is[nTag] == true ? Color.LawnGreen : Color.OliveDrab; }
                        }
                    }
                    for (int i = 0; i < 20; i++)
                    {
                        Label plblSpindleOut = Controls.Find("lblSpindleOut" + i.ToString(), true).FirstOrDefault() as Label;
                        if (plblSpindleOut != null)
                        {
                            if (int.TryParse(plblSpindleOut.TabIndex.ToString(), out nTag)) { plblSpindleOut.BackColor = CDO.Is[nTag] == true ? Color.Red : Color.DarkRed; }
                        }
                    }
                    #endregion
                }
                else if (tabMANUAL.SelectedIndex == 1) {
                    #region >>PICKER
                    if (CM.STS[CM.LDStacker].bAlram) btnLDStacker.BackColor = Color.Red;
                    else if (CM.STS[CM.LDStacker].bHomeComplete) btnLDStacker.BackColor = Color.Yellow;
                    else btnLDStacker.BackColor = Color.DimGray;

                    if (CM.STS[CM.ULDStacker].bAlram) btnULDStacker.BackColor = Color.Red;
                    else if (CM.STS[CM.ULDStacker].bHomeComplete) btnULDStacker.BackColor = Color.Yellow;
                    else btnULDStacker.BackColor = Color.DimGray;

                    if (CM.STS[CM.LDPkY].bAlram) btnLDY.BackColor = Color.Red;
                    else if (CM.STS[CM.LDPkY].bHomeComplete) btnLDY.BackColor = Color.Yellow;
                    else btnLDY.BackColor = Color.DimGray;

                    if (CM.STS[CM.LDPkZ].bAlram) btnLDZ.BackColor = Color.Red;
                    else if (CM.STS[CM.LDPkZ].bHomeComplete) btnLDZ.BackColor = Color.Yellow;
                    else btnLDZ.BackColor = Color.DimGray;

                    if (CM.STS[CM.ULDPkY].bAlram) btnULDY.BackColor = Color.Red;
                    else if (CM.STS[CM.ULDPkY].bHomeComplete) btnULDY.BackColor = Color.Yellow;
                    else btnULDY.BackColor = Color.DimGray;

                    if (CM.STS[CM.ULDPkZ].bAlram) btnULDZ.BackColor = Color.Red;
                    else if (CM.STS[CM.ULDPkZ].bHomeComplete) btnULDZ.BackColor = Color.Yellow;
                    else btnULDZ.BackColor = Color.DimGray;

                    if (CM.STS[CM.AlignY].bAlram) btnAlignY.BackColor = Color.Red;
                    else if (CM.STS[CM.AlignY].bHomeComplete) btnAlignY.BackColor = Color.Yellow;
                    else btnAlignY.BackColor = Color.DimGray;

                    if (CM.STS[CM.AlignZ].bAlram) btnAlignZ.BackColor = Color.Red;
                    else if (CM.STS[CM.AlignZ].bHomeComplete) btnAlignZ.BackColor = Color.Yellow;
                    else btnAlignZ.BackColor = Color.DimGray;


                    btnSelectLDStacker.BackColor = btnSelectLDStacker.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectULDStacker.BackColor = btnSelectULDStacker.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectLDY.BackColor = btnSelectLDY.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectLDZ.BackColor = btnSelectLDZ.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectULDY.BackColor = btnSelectULDY.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectULDZ.BackColor = btnSelectULDZ.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectAlingY.BackColor = btnSelectAlingY.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectAlingZ.BackColor = btnSelectAlingZ.Checked ? Color.OliveDrab : Color.DimGray;

                    lbCommandLDStack.Text = CM.STS[CM.LDStacker].CurrentPosition.ToString() + " mm";
                    lbCommandULDStack.Text = CM.STS[CM.ULDStacker].CurrentPosition.ToString() + " mm";
                    lbCommandLDY.Text = CM.STS[CM.LDPkY].CurrentPosition.ToString() + " mm";
                    lbCommandLDZ.Text = CM.STS[CM.LDPkZ].CurrentPosition.ToString() + " mm";
                    lbCommandULDY.Text = CM.STS[CM.ULDPkY].CurrentPosition.ToString() + " mm";
                    lbCommandULDZ.Text = CM.STS[CM.ULDPkZ].CurrentPosition.ToString() + " mm";
                    lbCommandAlignY.Text = CM.STS[CM.AlignY].CurrentPosition.ToString() + " mm";
                    lbCommandAlignZ.Text = CM.STS[CM.AlignZ].CurrentPosition.ToString() + " mm";

                    lbSpeedLDStacker.Text = PkrSpeed[0].ToString() + " mm/s";
                    lbSpeedULDStacker.Text = PkrSpeed[1].ToString() + " mm/s";
                    lbSpeedLDY.Text = PkrSpeed[2].ToString() + " mm/s";
                    lbSpeedLDZ.Text = PkrSpeed[3].ToString() + " mm/s";
                    lbSpeedULDY.Text = PkrSpeed[4].ToString() + " mm/s";
                    lbSpeedULDZ.Text = PkrSpeed[5].ToString() + " mm/s";
                    lbSpeedAlignY.Text = PkrSpeed[6].ToString() + " mm/s";
                    lbSpeedAlignZ.Text = PkrSpeed[7].ToString() + " mm/s";

                    lbDistanceLDStacker.Text = PkrPosition[0].ToString() + " mm";
                    lbDistanceULDStacker.Text = PkrPosition[1].ToString() + " mm";
                    lbDistanceLDY.Text = PkrPosition[2].ToString() + " mm";
                    lbDistanceLDZ.Text = PkrPosition[3].ToString() + " mm";
                    lbDistanceULDY.Text = PkrPosition[4].ToString() + " mm";
                    lbDistanceULDZ.Text = PkrPosition[5].ToString() + " mm";
                    lbDistanceAlignY.Text = PkrPosition[6].ToString() + " mm";
                    lbDistanceAlignZ.Text = PkrPosition[7].ToString() + " mm";

                    for (int i = 0; i < 8; i++)
                    {
                        Label pLblPicker = Controls.Find("lblPicker" + i.ToString(), true).FirstOrDefault() as Label;
                        if (pLblPicker != null)
                        {
                            if (int.TryParse(pLblPicker.TabIndex.ToString(), out nTag)) { pLblPicker.BackColor = CDI.Is[nTag] == true ? Color.LawnGreen : Color.OliveDrab; }
                        }
                    }
                    for (int i = 0; i < 7; i++)
                    {
                        Label plblPickerOut = Controls.Find("lblPickerOut" + i.ToString(), true).FirstOrDefault() as Label;
                        if (plblPickerOut != null)
                        {
                            if (int.TryParse(plblPickerOut.TabIndex.ToString(), out nTag)) { plblPickerOut.BackColor = CDO.Is[nTag] == true ? Color.Red : Color.DarkRed; }
                        }
                    }
                    lbMappingCamShutterO.BackColor = CDO.Is[CDO.MappingCam_ShutterOpen] ? Color.Red : Color.DarkRed;
                    lbMappingCamShutterC.BackColor = CDO.Is[CDO.MappingCam_ShutterClose] ? Color.Red : Color.DarkRed;

                    btnMappingCamShutterOC.Enabled = (CM.DATA[CM.AlignZ, CM.pRdy].Pos + 3) < CM.STS[CM.AlignZ].CurrentPosition ? false : true;
                    #endregion
                }
                else if (tabMANUAL.SelectedIndex == 2) {
                    #region >>CLEANER
                    if (CM.STS[CM.Nozzle].bAlram) btnNozzle.BackColor = Color.Red;
                    else if (CM.STS[CM.Nozzle].bHomeComplete) btnNozzle.BackColor = Color.Yellow;
                    else btnNozzle.BackColor = Color.DimGray;

                    if (CM.STS[CM.Spinner].bAlram) btnSpinner.BackColor = Color.Red;
                    else if (CM.STS[CM.Spinner].bHomeComplete) btnSpinner.BackColor = Color.Yellow;
                    else btnSpinner.BackColor = Color.DimGray;

                    btnSelectNozzle.BackColor = btnSelectNozzle.Checked ? Color.OliveDrab : Color.DimGray;
                    btnSelectSpinner.BackColor = btnSelectSpinner.Checked ? Color.OliveDrab : Color.DimGray;

                    lbCommandNozzle.Text = CM.STS[CM.Nozzle].CurrentPosition.ToString() + " mm";
                    lbCommandSpinner.Text = CM.STS[CM.Spinner].CurrentPosition.ToString() + " mm";

                    lbSpeedNozzle.Text = CleanerSpeed[0].ToString() + " mm/s";
                    lbSpeedSpinner.Text = CleanerSpeed[1].ToString() + " mm/s";

                    lbDistanceNozzle.Text = CleanerPosition[0].ToString() + " mm";
                    lbDistanceSpinner.Text = CleanerPosition[1].ToString() + " mm";

                    for (int i = 0; i < 4; i++)
                    {
                        Label pLblCleaner = Controls.Find("lblCleaner" + i.ToString(), true).FirstOrDefault() as Label;
                        if (pLblCleaner != null)
                        {
                            if (int.TryParse(pLblCleaner.TabIndex.ToString(), out nTag)) { pLblCleaner.BackColor = CDI.Is[nTag] == true ? Color.LawnGreen : Color.OliveDrab; }
                        }
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        Label plblCleanerOut = Controls.Find("lblCleanerOut" + i.ToString(), true).FirstOrDefault() as Label;
                        if (plblCleanerOut != null)
                        {
                            if (int.TryParse(plblCleanerOut.TabIndex.ToString(), out nTag)) { plblCleanerOut.BackColor = CDO.Is[nTag] == true ? Color.Red : Color.DarkRed; }
                        }
                    }
                    #endregion
                }
            } //AXIS
            else if (tabMENU.SelectedIndex == 1) {
                #region >DICING
                CHK_SPINDLE_ZONE();
                lbProbe1.Text = CDbl.Is[CDbl.Probe_1].ToString();
                #endregion

                #region >>UNIT
                lblCycleRunMessgeView.Text = CStr.Is[CStr.ManualCycleRunMeesge] == "" || CStr.Is[CStr.ManualCycleRunMeesge] == null ? "CYCLE RUN STATE" : CStr.Is[CStr.ManualCycleRunMeesge];
                lblCleannerCount.Text = "Count = " + SPINNER_.Data.Step.ToString() + " / " + SPINNER_.Data.Total.ToString();
                #endregion
            } //HANDLER

            #region >>PANEL
            btnLamp.BackColor = CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] ? Color.Lime : Color.Black; // 20170118
            btnFrameDoor.BackColor = (CDI.Is[CDI.FRAME_DOOR_CLOSE_1] && CDI.Is[CDI.FRAME_DOOR_CLOSE_2] && CDI.Is[CDI.FRAME_DOOR_CLOSE_3] && CDI.Is[CDI.FRAME_DOOR_CLOSE_4] && CDI.Is[CDI.FRAME_DOOR_CLOSE_5] && CDI.Is[CDI.FRAME_DOOR_CLOSE_6] && CDI.Is[CDI.FRAME_DOOR_CLOSE_7] && CDO.Is[CDO.FRAME_DOOR_LOCK]) ? Color.Lime : Color.Black;
            btnSpindleDoor.BackColor = (CDO.Is[CDO.SPINDLE_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE]) ? Color.Lime : Color.Black;
            BTN_PM.BackColor = CBit.Is[CBit.PMMode] ? Color.Lime : Color.Black;
            #endregion
        }
        private void SelectCheckStage_Click(object sender, EventArgs e)
        {
            if (rdoStage_1.Checked)
            {
                btnStageChuck.TabIndex = CDO.STAGE1_WORK2_VCM;
                lblStageOut10.TabIndex = CDO.STAGE1_WORK2_VCM;
                btnStageWaterJetWater.TabIndex = CDO.SPINDLE1_WATER_JET_WATER;
                lblStageOut5.TabIndex = CDO.SPINDLE1_WATER_JET_WATER;
                btnStageWaterJetAir.TabIndex = CDO.SPINDLE1_WATER_JET_AIR;
                lblStageOut6.TabIndex = CDO.SPINDLE1_WATER_JET_AIR;
                btnStageWaterCurtain.TabIndex = CDO.STAGE1_WATER_CURTAIN;
                lblStageOut1.TabIndex = CDO.STAGE1_WATER_CURTAIN;
                btnStageAirCurtain.TabIndex = CDO.STAGE1_AIR_CURTAIN;
                lblStageOut4.TabIndex = CDO.STAGE1_AIR_CURTAIN;
                btnStageVac.TabIndex = MN.Stage1_Vac;
                lblStageOut7.TabIndex = CDO.STAGE1_WORK1_VCM;
                btnStageRjt.TabIndex = MN.Stage1_Blow;
                lblStageOut9.TabIndex = CDO.STAGE1_WORK_BLOW;
            }
            else
            {
                btnStageChuck.TabIndex = CDO.STAGE2_WORK2_VCM;
                lblStageOut10.TabIndex = CDO.STAGE2_WORK2_VCM;
                btnStageWaterJetWater.TabIndex = CDO.SPINDLE2_WATER_JET_WATER;
                lblStageOut5.TabIndex = CDO.SPINDLE2_WATER_JET_WATER;
                btnStageWaterJetAir.TabIndex = CDO.SPINDLE2_WATER_JET_AIR;
                lblStageOut6.TabIndex = CDO.SPINDLE2_WATER_JET_AIR;
                btnStageWaterCurtain.TabIndex = CDO.STAGE2_WATER_CURTAIN;
                lblStageOut1.TabIndex = CDO.STAGE2_WATER_CURTAIN;
                btnStageAirCurtain.TabIndex = CDO.STAGE2_AIR_CURTAIN;
                lblStageOut4.TabIndex = CDO.STAGE2_AIR_CURTAIN;
                btnStageVac.TabIndex = MN.Stage2_Vac;
                lblStageOut7.TabIndex = CDO.STAGE2_WORK1_VCM;
                btnStageRjt.TabIndex = MN.Stage2_Blow;
                lblStageOut9.TabIndex = CDO.STAGE2_WORK_BLOW;
            }
        }
        private void SelectCheckSpindle_Click(object sender, EventArgs e)
        {
            if (rdoSpindle_1.Checked)
            {
                lblSpindleOut0.TabIndex = CDO.CAM1_SHUTTER_CLOSE; //CAM2_SHUTTER_CLOSE
                lblSpindleOut1.TabIndex = CDO.CAM1_SHUTTER_OPEN;  //CAM2_SHUTTER_OPEN
                lblSpindleOut2.TabIndex = CDO.SPINDLE1_NCS_COVER_OPEN; //SPINDLE2_NCS_COVER_OPEN
                lblSpindleOut3.TabIndex = CDO.SPINDLE1_NCS_COVER_CLOSE; //SPINDLE2_NCS_COVER_CLOSE
                lblSpindleOut4.TabIndex = CDO.CAM1_VISION_BLOW; //CAM2_VISION_BLOW
                lblSpindleOut5.TabIndex = CDO.STAGE1_WATER_CURTAIN; //STAGE2_WATER_CURTAIN
                lblSpindleOut7.TabIndex = CDO.SPINDLE1_WHEEL_COVER_OPEN; //SPINDLE2_WHEEL_COVER_OPEN
                lblSpindleOut8.TabIndex = CDO.SPINDLE1_WHEEL_COVER_CLOSE; //SPINDLE2_WHEEL_COVER_CLOSE
                lblSpindleOut9.TabIndex = CDO.SPINDLE1_WHEEL_COVER_WATER; //SPINDLE2_WHEEL_COVER_WATER
                lblSpindleOut11.TabIndex = CDO.SPINDLE1_NCS_WATER; //SPINDLE2_NCS_WATER
                lblSpindleOut12.TabIndex = CDO.SPINDLE1_BLADE_CLEAN_WATER; //SPINDLE2_BLADE_CLEAN_WATER
                lblSpindleOut13.TabIndex = CDO.SPINDLE1_DICING_NOZZLE_WATER; //SPINDLE2_DICING_NOZZLE_WATER
                lblSpindleOut14.TabIndex = CDO.STAGE1_AIR_CURTAIN; //STAGE2_AIR_CURTAIN
                lblSpindleOut15.TabIndex = CDO.SPINDLE1_WATER_JET_AIR; //SPINDLE2_WATER_JET_AIR
                lblSpindleOut16.TabIndex = CDO.SPINDLE1_SETUP_BLOW; //SPINDLE2_SETUP_BLOW
                lblSpindleOut17.TabIndex = CDO.SPINDLE1_NCS_AIR_BLOW; //SPINDLE2_NCS_AIR_BLOW
                lblSpindleOut18.TabIndex = CDO.SPINDLE1_LOCK_AIR; //SPINDLE2_LOCK_AIR

                btnSpCamAirBlow.TabIndex = CDO.CAM1_VISION_BLOW; //CAM2_VISION_BLOW
                btnSpAirCurtainOnOff.TabIndex = CDO.STAGE1_AIR_CURTAIN; //STAGE2_AIR_CURTAIN
                btnSpLockAir.TabIndex = CDO.SPINDLE1_LOCK_AIR; //SPINDLE2_LOCK_AIR
                btnSpWaterCurtainOnOff.TabIndex = CDO.STAGE1_WATER_CURTAIN; //STAGE2_WATER_CURTAIN
                btnSpWheelCoverWater.TabIndex = CDO.SPINDLE1_WHEEL_COVER_WATER; //SPINDLE2_WHEEL_COVER_WATER
                btnSpNCSAirBlow.TabIndex = CDO.SPINDLE1_NCS_AIR_BLOW; //SPINDLE2_NCS_AIR_BLOW
                btnSpNCSWater.TabIndex = CDO.SPINDLE1_NCS_WATER; //SPINDLE2_NCS_WATER
                btnSpSetUpBlow.TabIndex = CDO.SPINDLE1_SETUP_BLOW; //SPINDLE2_SETUP_BLOW
                btnSpWaterJetAir.TabIndex = CDO.SPINDLE1_WATER_JET_AIR; //SPINDLE2_WATER_JET_AIR
                btnSpDicingNozzleWater.TabIndex = CDO.SPINDLE1_DICING_NOZZLE_WATER; //SPINDLE2_DICING_NOZZLE_WATER
                btnSpBladeCleanWater.TabIndex = CDO.SPINDLE1_BLADE_CLEAN_WATER; //SPINDLE2_BLADE_CLEAN_WATER

                lblSpindle0.TabIndex = CDI.SPINDLE1_NCS_COVER_OPEN; // SPINDLE2_NCS_COVER_OPEN
                lblSpindle1.TabIndex = CDI.SPINDLE1_NCS_COVER_CLOSE; // SPINDLE2_NCS_COVER_CLOSE
                lblSpindle2.TabIndex = CDI.SPINDLE1_WHEEL_COVER_OPEN; // SPINDLE2_WHEEL_COVER_OPEN
                lblSpindle3.TabIndex = CDI.SPINDLE1_WHEEL_COVER_CLOSE; // SPINDLE2_WHEEL_COVER_CLOSE
                lblSpindle4.TabIndex = CDI.SPINDLE1_BLADE_CLEAN_WATER; // SPINDLE2_BLADE_CLEAN_WATER
                lblSpindle5.TabIndex = CDI.SPINDLE1_COOLING_WATER; // SPINDLE2_COOLING_WATER
            }
            else
            {
                lblSpindleOut0.TabIndex = CDO.CAM2_SHUTTER_CLOSE;
                lblSpindleOut1.TabIndex = CDO.CAM2_SHUTTER_OPEN;
                lblSpindleOut2.TabIndex = CDO.SPINDLE2_NCS_COVER_OPEN;
                lblSpindleOut3.TabIndex = CDO.SPINDLE2_NCS_COVER_CLOSE;
                lblSpindleOut4.TabIndex = CDO.CAM2_VISION_BLOW;
                lblSpindleOut5.TabIndex = CDO.STAGE2_WATER_CURTAIN;
                lblSpindleOut7.TabIndex = CDO.SPINDLE2_WHEEL_COVER_OPEN;
                lblSpindleOut8.TabIndex = CDO.SPINDLE2_WHEEL_COVER_CLOSE;
                lblSpindleOut9.TabIndex = CDO.SPINDLE2_WHEEL_COVER_WATER;
                lblSpindleOut11.TabIndex = CDO.SPINDLE2_NCS_WATER;
                lblSpindleOut12.TabIndex = CDO.SPINDLE2_BLADE_CLEAN_WATER;
                lblSpindleOut13.TabIndex = CDO.SPINDLE2_DICING_NOZZLE_WATER;
                lblSpindleOut14.TabIndex = CDO.STAGE2_AIR_CURTAIN;
                lblSpindleOut15.TabIndex = CDO.SPINDLE2_WATER_JET_AIR;
                lblSpindleOut16.TabIndex = CDO.SPINDLE2_SETUP_BLOW;
                lblSpindleOut17.TabIndex = CDO.SPINDLE2_NCS_AIR_BLOW;
                lblSpindleOut18.TabIndex = CDO.SPINDLE2_LOCK_AIR;

                btnSpCamAirBlow.TabIndex = CDO.CAM2_VISION_BLOW;
                btnSpAirCurtainOnOff.TabIndex = CDO.STAGE2_AIR_CURTAIN;
                btnSpLockAir.TabIndex = CDO.SPINDLE2_LOCK_AIR;
                btnSpWaterCurtainOnOff.TabIndex = CDO.STAGE2_WATER_CURTAIN;
                btnSpWheelCoverWater.TabIndex = CDO.SPINDLE2_WHEEL_COVER_WATER;
                btnSpNCSAirBlow.TabIndex = CDO.SPINDLE2_NCS_AIR_BLOW;
                btnSpNCSWater.TabIndex = CDO.SPINDLE2_NCS_WATER;
                btnSpSetUpBlow.TabIndex = CDO.SPINDLE2_SETUP_BLOW;
                btnSpWaterJetAir.TabIndex = CDO.SPINDLE2_WATER_JET_AIR;
                btnSpDicingNozzleWater.TabIndex = CDO.SPINDLE2_DICING_NOZZLE_WATER;
                btnSpBladeCleanWater.TabIndex = CDO.SPINDLE2_BLADE_CLEAN_WATER;

                lblSpindle0.TabIndex = CDI.SPINDLE2_NCS_COVER_OPEN;
                lblSpindle1.TabIndex = CDI.SPINDLE2_NCS_COVER_CLOSE;
                lblSpindle2.TabIndex = CDI.SPINDLE2_WHEEL_COVER_OPEN;
                lblSpindle3.TabIndex = CDI.SPINDLE2_WHEEL_COVER_CLOSE;
                lblSpindle4.TabIndex = CDI.SPINDLE2_BLADE_CLEAN_WATER;
                lblSpindle5.TabIndex = CDI.SPINDLE2_COOLING_WATER;
            }
        }

        private void Output_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.DRY || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;
            BTN = (Button)sender;
            int output = BTN.TabIndex;
            DATA_.iMANUAL.Message = "[" + CDO.Name[output] + " ] Excute Manual Action ? ";
            if (!cbkNotMSG.Checked)
                if (!UTIL_.PrintMassage(DATA_.iMANUAL.Message, false, false)) return;

            if (!UTIL_.ChkDoor() || !UTIL_.ChkSpindleDoor())
            {
                CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                return;
            }
            if (output == CDO.SPINDLE1_LOCK_AIR)
            {
                if (!CDO.Is[output])
                {
                    if (Iverter.GetState((int)eINVERTER.SP1)) return;
                }
            }
            if (output == CDO.SPINDLE2_LOCK_AIR)
            {
                if (!CDO.Is[output])
                {
                    if (Iverter.GetState((int)eINVERTER.SP2)) return;
                }
            }
            CDO.Is[output] = !CDO.Is[output];
        }

        private void swManual_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.DRY || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;
            Button btn = (Button)sender;
            int iNum = btn.TabIndex;
            string name = "";
            string[] sArr = btn.Text.Split('\n');
            string[] mTemp;
            if (btn.Name == "btnStageVac") {
                if (btn.TabIndex == MN.Stage1_Vac && CBit.Is[CBit.St1DicingStart]) return;
                else if (btn.TabIndex == MN.Stage2_Vac && CBit.Is[CBit.St2DicingStart]) return;
            }
            else {
                if (btn.Name != "btnNonContactRun") {
                    if (btn.Name == "btnChuckContactRun" || btn.Name == "btnChuckNonContactRun") {
                        if ((CBit.Is[CBit.RunWarpage[(int)eTable.Stage1]] && rbtnST1.Checked) || (CBit.Is[CBit.RunWarpage[(int)eTable.Stage2]] && rbtnST2.Checked)) return;
                    }
                }
            }
            if (iNum == MN.RunNonContack || iNum == MN.RunChuckContack) {
                if (ChkBladeFirstResult.Checked) {
                    string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "*블레이드 기준 데이터 (초기값) 변경*" : "Blade First Data Change";
                    name = sLmsg;
                }
            }

            for (int i = 0; i < sArr.Length; i++) {
                mTemp = sArr[i].Split('\r');
                for (int j = 0; j < mTemp.Length; j++) { name += mTemp[j]; }
            }
            DATA_.iMANUAL.Message = "[ " + name + " ] Excute Manual Action ? ";

            if (btn.Name == "btnCheckIOverCut") {
                string sOverCut;
                if (rbtnST1.Checked) sOverCut = "[STAGE1";
                else sOverCut = "[STAGE2";

                if (rbtnSpindle1.Checked) sOverCut += "/SPINDLE1] ";
                else if (rbtnSpindle2.Checked) sOverCut += "/SPINDLE2] ";
                else sOverCut += "/SPINDLE ALL] ";
                DATA_.iMANUAL.Message = DATA_.MCLanguage == (int)eLanguage.Korea ? sOverCut + "과절단 체크 테스트 진행 하시겠습니까 ?" : sOverCut + "Do you want to proceed with the overcut check ?";
            }
            if (!cbkNotMSG.Checked) { if (!UTIL_.PrintMassage(DATA_.iMANUAL.Message, false, false)) return; }
            DATA_.iMANUAL.Label = name;
            DATA_.iMANUAL.bBUTTON = true;
            DATA_.iMANUAL.bLABEL = false;

            switch (iNum) {
                case MN.SpindleDoorLU:
                    if (!CDO.Is[CDO.SPINDLE_DOOR_CLOSE]) {
                        CDO.ResetSpindleDoorLock();
                        iNum = -1;
                    }
                    break;

                case MN.SpindleCamShutterFB:
                case MN.SpindleNCSCover:
                case MN.SpindleWheelCover:
                case MN.SpindleReadyPos:
                    DATA_.iMANUAL.int_1 = rdoSpindle_1.Checked ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
                    break;

                case MN.StageLoadingUnloadngPos:
                case MN.StageChuckCleanning:
                case MN.MappingCamStageCenterPos:
                case MN.Spindle1CamStageCenterPos:
                case MN.Spindle2CamStageCenterPos:
                    DATA_.iMANUAL.int_1 = rdoStage_1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
                    break;

                //CYCLE RUN TEST
                case MN.LDPkrPickUpAndStagePlace:
                case MN.ULDPkrStagePickUpAndPlace:
                case MN.ULDPkrPickUpAndULDPlace:
                    DATA_.iMANUAL.int_1 = rdoStage1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
                    break;

                case MN.SpindleNonContackStartPos:
                case MN.Stage0DegChckContackStartPos:
                case MN.Stage90DegChckContackStartPos:
                    DATA_.iMANUAL.int_1 = rdoStage_1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
                    DATA_.iMANUAL.int_2 = rdoSpindle_1.Checked ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
                    break;

                case MN.SlipSensorContactStartPos:
                case MN.StageChuckAverage:
                    if (btn.Name == "btnSlipContackStartPos") {
                        DATA_.iMANUAL.int_1 = rdoStage_1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
                    }
                    else {
                        DATA_.iMANUAL.int_1 = rbtnST1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
                    }
                    DATA_.iMANUAL.int_2 = rdoSpindle_1.Checked ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
                    break;

                case MN.RunRepeatNonContact:
                    lbxRepeatNonContact.Items.Clear();
                    DATA_.iMANUAL.int_1 = int.Parse(LBL_NonContatRepeatCnt.Text);
                    if (rbtnSpindle1.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp1;
                    else if (rbtnSpindle2.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp2;
                    else DATA_.iMANUAL.int_2 = (int)eContact.All;
                    break;

                case MN.RunNonContack: //논-콘텍
                    if (rbtnSpindle1.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp1;
                    else if (rbtnSpindle2.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp2;
                    else DATA_.iMANUAL.int_2 = (int)eContact.All;
                    DATA_.iMANUAL.bool_1 = ChkBladeFirstResult.Checked;
                    if (ChkBladeFirstResult.Checked) CBit.Is[CBit.ChuckNonContectInterlock] = false;
                    ChkBladeFirstResult.Checked = false;
                    break;

                case MN.RunChuckContack: //척-콘텍
                    if (rbtnSpindle1.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp1;
                    else if (rbtnSpindle2.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp2;
                    else DATA_.iMANUAL.int_2 = (int)eContact.All;

                    if (rbtnST1.Checked) DATA_.iMANUAL.int_3 = (int)eTable.Stage1;
                    else DATA_.iMANUAL.int_3 = (int)eTable.Stage2;

                    DATA_.iMANUAL.bool_1 = ChkBladeFirstResult.Checked;
                    if (ChkBladeFirstResult.Checked) CBit.Is[CBit.ChuckNonContectInterlock] = false;
                    ChkBladeFirstResult.Checked = false;
                    break;

                case MN.RunChuckNonContack: //척-논 콘텍 
                    if (rbtnSpindle1.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp1;
                    else if (rbtnSpindle2.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp2;
                    else DATA_.iMANUAL.int_2 = (int)eContact.All;

                    if (rbtnST1.Checked) DATA_.iMANUAL.int_3 = (int)eTable.Stage1;
                    else DATA_.iMANUAL.int_3 = (int)eTable.Stage2;

                    DATA_.iMANUAL.bool_1 = ChkBladeFirstResult.Checked;
                    if (ChkBladeFirstResult.Checked) CBit.Is[CBit.ChuckNonContectInterlock] = false;
                    ChkBladeFirstResult.Checked = false;
                    break;

                case MN.RunCheckOverCut:
                    if (rbtnST1.Checked) DATA_.iMANUAL.int_1 = (int)eTable.Stage1;
                    else DATA_.iMANUAL.int_1 = (int)eTable.Stage2;

                    if (rbtnSpindle1.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp1;
                    else if (rbtnSpindle2.Checked) DATA_.iMANUAL.int_2 = (int)eContact.Sp2;
                    else DATA_.iMANUAL.int_2 = (int)eContact.All;
                    break;

                case MN.MappingCamCuttingAlign:
                case MN.RunChuckCleanning:
                case MN.RunBarCleanning:
                    if (rdoStage1.Checked) DATA_.iMANUAL.int_2 = (int)eTable.Stage1;
                    else DATA_.iMANUAL.int_2 = (int)eTable.Stage2;
                    break;

                case MN.RunSawing:
                    if (rdoStage1.Checked) DATA_.iMANUAL.int_2 = (int)eTable.Stage1;
                    else DATA_.iMANUAL.int_2 = (int)eTable.Stage2;
                    break;

                default:
                    break;
            }
            UTIL_.RunManual(iNum, DATA_.iMANUAL.Label);
            try { SUBFRM_.gManualRepeat.lbManualName.Text = name; }
            catch (Exception ex) { LogWR_.SaveLogException("FRMManual->swManual_Click", ex); }
            LogWR_.SaveLogManual(name, "MANUAL-RUN");
        }

        private void Homming_Click(object sender, EventArgs e)
        {
            if (!UTIL_.PrintMassage("이 동작은 (HOME) 인터락이 걸려 있지 않습니다. 진행 하시겠습니까 ?" + ETC.CrLf + "This behavior is dongerous. Excute ?", false, false)) return;
            BTN = (Button)sender;
            switch (BTN.TabIndex)
            {
                default:
                    if (BTN.TabIndex == CM.SpindleY1)
                    {
                        if (!CM.STS[CM.SpindleZ1].bHomeComplete)
                        {
                            UTIL_.PrintMassage("SPINDLE Z1 HOME CHECK." + ETC.CrLf + "FIRST SPINDLE Z1 HOME", false, true);
                            return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                        }
                        if (CM.STS[CM.SpindleZ1].CurrentPosition > CM.DATA[CM.SpindleZ1, CM.pRdy].Pos + 1)
                        {
                            UTIL_.PrintMassage("SPINDLE Z1 LOCATION CHECK." + ETC.CrLf + "FIRST SPINDLE Z1 HOME", false, true);
                            return; // z축 대기 위치보다 낮게 있으면 y축 홈 잡을 수 없습니다. z축 먼저 홈 잡고 진행하셔야 합니다.
                        }
                    }
                    if (BTN.TabIndex == CM.SpindleY2)
                    {
                        if (!CM.STS[CM.SpindleZ2].bHomeComplete)
                        {
                            UTIL_.PrintMassage("SPINDLE Z2 HOME CHECK." + ETC.CrLf + "FIRST SPINDLE Z2 HOME", false, true);
                            return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                        }
                        if (CM.STS[CM.SpindleZ2].CurrentPosition > CM.DATA[CM.SpindleZ2, CM.pRdy].Pos + 1)
                        {
                            UTIL_.PrintMassage("SPINDLE Z2 LOCATION CHECK." + ETC.CrLf + "FIRST SPINDLE Z2 HOME", false, true);
                            return;
                        }
                    }
                    if (BTN.TabIndex == CM.LDPkY)
                    {
                        if (!CM.STS[CM.LDPkZ].bHomeComplete)
                        {
                            UTIL_.PrintMassage("LOADER PICKER Z HOME CHECK." + ETC.CrLf + "FIRST LOADER PICKER Z HOME", false, true);
                            return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                        }
                        if (CM.STS[CM.LDPkZ].CurrentPosition > CM.DATA[CM.LDPkZ, CM.pRdy].Pos + 1)
                        {
                            UTIL_.PrintMassage("LOADER PICKER Z LOCATION CHECK." + ETC.CrLf + "FIRST LOADER PICKER Z HOME", false, true);
                            return;
                        }
                    }
                    if (BTN.TabIndex == CM.ULDPkY)
                    {
                        if (!CM.STS[CM.ULDPkZ].bHomeComplete)
                        {
                            UTIL_.PrintMassage("UNLOADER PICKER Z HOME CHECK." + ETC.CrLf + "FIRST UNLOADER PICKER Z HOME", false, true);
                            return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                        }
                        if (CM.STS[CM.ULDPkZ].CurrentPosition > CM.DATA[CM.ULDPkZ, CM.pRdy].Pos + 1)
                        {
                            UTIL_.PrintMassage("UNLOADER PICKER Z LOCATION CHECK." + ETC.CrLf + "FIRST UNLOADER PICKER Z HOME", false, true);
                            return;
                        }
                    }
                    if (BTN.TabIndex == CM.AlignY)
                    {
                        if (!CM.STS[CM.AlignZ].bHomeComplete)
                        {
                            UTIL_.PrintMassage("MAPPING ALIGN Z HOME CHECK." + ETC.CrLf + "FIRST MAPPING ALIGN Z HOME", false, true);
                            return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                        }
                        if (CM.STS[CM.AlignZ].CurrentPosition > CM.DATA[CM.AlignZ, CM.pRdy].Pos + 5)
                        {
                            UTIL_.PrintMassage("MAPPING ALIGN Z LOCATION CHECK." + ETC.CrLf + "FIRST MAPPING ALIGN Z HOME", false, true);
                            return;
                        }
                    }

                    LogWR_.SaveLogOperate("[FRMmanual] " + CM.Name[BTN.TabIndex] + " HOME", "SET");
                    LAB_.MT_HOME(BTN.TabIndex);
                    break;
            }
        }

        private void StageConfigurationLabel_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            double dValue;
            switch ((sender as Label).Name)
            {
                case "lbSpeedX1":
                    dValue = Speed[0];
                    Speed[0] = UTIL_.OpenKeypad("STAGE X1 MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedT1":
                    dValue = Speed[1];
                    Speed[1] = UTIL_.OpenKeypad("STAGE T1 MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedX2":
                    dValue = Speed[2];
                    Speed[2] = UTIL_.OpenKeypad("STAGE X2 MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedT2":
                    dValue = Speed[3];
                    Speed[3] = UTIL_.OpenKeypad("STAGE T2 MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedY1":
                    dValue = Speed[4];
                    Speed[4] = UTIL_.OpenKeypad("SPINDLE Y1 MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedY2":
                    dValue = Speed[5];
                    Speed[5] = UTIL_.OpenKeypad("SPINDLE Y2 MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedZ1":
                    dValue = Speed[6];
                    Speed[6] = UTIL_.OpenKeypad("SPINDLE Z1 MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedZ2":
                    dValue = Speed[7];
                    Speed[7] = UTIL_.OpenKeypad("SPINDLE Z2 MOTOR SPEED", dValue, false);
                    break;

                case "lbDistanceX1":
                    dValue = Position[0];
                    Position[0] = UTIL_.OpenKeypad("STAGE X1 DISTANCE", dValue, false);
                    break;
                case "lbDistanceT1":
                    dValue = Position[1];
                    Position[1] = UTIL_.OpenKeypad("STAGE T1 DISTANCE", dValue, false);
                    break;
                case "lbDistanceX2":
                    dValue = Position[2];
                    Position[2] = UTIL_.OpenKeypad("STAGE X2 DISTANCE", dValue, false);
                    break;
                case "lbDistanceT2":
                    dValue = Position[3];
                    Position[3] = UTIL_.OpenKeypad("STAGE T2 DISTANCE", dValue, false);
                    break;
                case "lbDistanceY1":
                    dValue = Position[4];
                    Position[4] = UTIL_.OpenKeypad("SPINDLE Y1 DISTANCE", dValue, false);
                    break;
                case "lbDistanceY2":
                    dValue = Position[5];
                    Position[5] = UTIL_.OpenKeypad("SPINDLE Y2 DISTANCE", dValue, false);
                    break;
                case "lbDistanceZ1":
                    dValue = Position[6];
                    Position[6] = UTIL_.OpenKeypad("SPINDLE Z1 DISTANCE", dValue, false);
                    break;
                case "lbDistanceZ2":
                    dValue = Position[7];
                    Position[7] = UTIL_.OpenKeypad("SPINDLE Z2 DISTANCE", dValue, false);
                    break;
            }
            lbl.BackColor = Color.White;
        }
        private void PickerConfigurationLabel_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            double dValue;
            switch ((sender as Label).Name)
            {
                case "lbSpeedLDStacker":
                    dValue = PkrSpeed[0];
                    PkrSpeed[0] = UTIL_.OpenKeypad("LD STACKER Z MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedULDStacker":
                    dValue = PkrSpeed[1];
                    PkrSpeed[1] = UTIL_.OpenKeypad("ULD STACKER Z MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedLDY":
                    dValue = PkrSpeed[2];
                    PkrSpeed[2] = UTIL_.OpenKeypad("LOADER PICKER Y MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedLDZ":
                    dValue = PkrSpeed[3];
                    PkrSpeed[3] = UTIL_.OpenKeypad("LOADER PICKER Z MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedULDY":
                    dValue = PkrSpeed[4];
                    PkrSpeed[4] = UTIL_.OpenKeypad("UNLOADER PICKER Y MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedULDZ":
                    dValue = PkrSpeed[5];
                    PkrSpeed[5] = UTIL_.OpenKeypad("UNLOADER PICKER Z MOTOR SPEED", dValue, false);
                    break;

                case "lbDistanceLDStacker":
                    dValue = PkrPosition[0];
                    PkrPosition[0] = UTIL_.OpenKeypad("LD STACKER Z DISTANCE", dValue, false);
                    break;
                case "lbDistanceULDStacker":
                    dValue = PkrPosition[1];
                    PkrPosition[1] = UTIL_.OpenKeypad("ULD STACKER Z DISTANCE", dValue, false);
                    break;
                case "lbDistanceLDY":
                    dValue = PkrPosition[2];
                    PkrPosition[2] = UTIL_.OpenKeypad("LOADER PICKER Y DISTANCE", dValue, false);
                    break;
                case "lbDistanceLDZ":
                    dValue = PkrPosition[3];
                    PkrPosition[3] = UTIL_.OpenKeypad("LOADER PICKER Z DISTANCE", dValue, false);
                    break;
                case "lbDistanceULDY":
                    dValue = PkrPosition[4];
                    PkrPosition[4] = UTIL_.OpenKeypad("UNLOADER PICKER Y DISTANCE", dValue, false);
                    break;
                case "lbDistanceULDZ":
                    dValue = PkrPosition[5];
                    PkrPosition[5] = UTIL_.OpenKeypad("UNLOADER PICKER Z DISTANCE", dValue, false);
                    break;
                case "lbDistanceAlignY":
                    dValue = PkrPosition[6];
                    PkrPosition[6] = UTIL_.OpenKeypad("ALING Y DISTANCE", dValue, false);
                    break;
                case "lbDistanceAlignZ":
                    dValue = PkrPosition[7];
                    PkrPosition[7] = UTIL_.OpenKeypad("ALING Z DISTANCE", dValue, false);
                    break;
            }
            lbl.BackColor = Color.White;
        }
        private void CleanerConfigurationLabel_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            double dValue;
            switch ((sender as Label).Name)
            {
                case "lbSpeedNozzle":
                    dValue = CleanerSpeed[0];
                    CleanerSpeed[0] = UTIL_.OpenKeypad("NOZZLE MOTOR SPEED", dValue, false);
                    break;
                case "lbSpeedSpinner":
                    dValue = CleanerSpeed[1];
                    CleanerSpeed[1] = UTIL_.OpenKeypad("SPINNER MOTOR SPEED", dValue, false);
                    break;

                case "lbDistanceNozzle":
                    dValue = CleanerPosition[0];
                    CleanerPosition[0] = UTIL_.OpenKeypad("NOZZLE DISTANCE", dValue, false);
                    break;
                case "lbDistanceSpinner":
                    dValue = CleanerPosition[1];
                    CleanerPosition[1] = UTIL_.OpenKeypad("SPINNER DISTANCE", dValue, false);
                    break;
            }
            lbl.BackColor = Color.White;
        }

        private void StageAxisSelect_Click(object sender, EventArgs e)
        {
            CheckBox cbx = (CheckBox)sender;
            btnSelectX1.Checked = false;
            btnSelectT1.Checked = false;
            btnSelectX2.Checked = false;
            btnSelectT2.Checked = false;
            btnSelectY1.Checked = false;
            btnSelectY2.Checked = false;
            btnSelectZ1.Checked = false;
            btnSelectZ2.Checked = false;
            cbx.Checked = true;
        }
        private void PickerAxisSelect_Click(object sender, EventArgs e)
        {
            CheckBox cbx = (CheckBox)sender;
            btnSelectLDStacker.Checked = false;
            btnSelectULDStacker.Checked = false;
            btnSelectLDY.Checked = false;
            btnSelectLDZ.Checked = false;
            btnSelectULDY.Checked = false;
            btnSelectULDZ.Checked = false;
            btnSelectAlingY.Checked = false;
            btnSelectAlingZ.Checked = false;
            cbx.Checked = true;
        }
        private void CleanerAxisSelect_Click(object sender, EventArgs e)
        {
            CheckBox cbx = (CheckBox)sender;
            btnSelectNozzle.Checked = false;
            btnSelectSpinner.Checked = false;
            cbx.Checked = true;
        }

        private void btnZero_Click(object sedner, EventArgs e)
        {
            if (!MitutoyoEhController.IsOpen) return;
            MitutoyoEhController.SetZero("00"); // CR00전송
        }

        private void AutoMeasure_LazerZeroPos(object sender, EventArgs e) {
            DATA_.iMANUAL.Message = rbtnST1.Checked ? "STAGE1" : "STAGE2";
            DATA_.iMANUAL.Message += " LASER ZERO POINT AUTO-MEASURE ?";
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Message, false, false)) return;
            
            DATA_.iMANUAL.int_1 = rbtnST1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
            UTIL_.RunManual(MN.AutoMeasure_LaserZeroPos, "AUTO-MEASURE LASER-ZERO POSITION");
            BtnAutoMeasureZeroPos.Enabled = true;
        }
        private void Set_AutoMaesureLaserZero(object sender, EventArgs e) {
            DATA_.iMANUAL.Message = rdoStage_1.Checked ? "STAGE1" : "STAGE2";
            DATA_.iMANUAL.Message += " LASER ZERO AXIS POSITION ?";
            if (!UTIL_.PrintMassage("SAVE " + DATA_.iMANUAL.Message, false, false)) return;

            //CMC.LaserMeasureSt1ZPos & CMC.LaserMeasureSt2ZPos
            LBL_LASER_MEASURE_INI_POS.Text = LAB_.GetCMDPos(CM.AlignZ).ToString();
            double dVAL = double.Parse(LBL_LASER_MEASURE_INI_POS.Text);
            FileWR_.WriteMCPara(LBL_LASER_MEASURE_INI_POS.TabIndex, dVAL);
            BtnAutoMeasureZeroPos.Enabled = false;
        }
        private void PitchMove_AlignZ(object sender, EventArgs e) {
            BTN = (Button)sender;
            double pitch_move = double.Parse(cbPitch.Text);
            if (BTN.Name == "btnAlignZPitchUp") {
                LAB_.PitchCw(CM.AlignZ, 5, pitch_move); //volt up +pitch
            } //volt up 
            if (BTN.Name == "btnAlignZPitchDn") {
                LAB_.PitchCcw(CM.AlignZ, 5, pitch_move); //volt down -pitch
            } //volt down
        }
        private void Move_MouseUp(object sender, MouseEventArgs e) {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            BTN = (Button)sender;
            if (Relative[BTN.TabIndex].Checked) return;
        }
        private void Move_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            BTN = (Button)sender;
            int nSelectMt = 0;
            double dDist = 0.0;
            double dSpd = 0.0;
            //MT_PITCH
            if (BTN.Name == "btnStageMove") {
                if (btnSelectX1.Checked) {
                    dSpd = Speed[0];
                    dDist = Position[0];
                    nSelectMt = CM.TableX1;
                }
                if (btnSelectT1.Checked) {
                    dSpd = Speed[1];
                    dDist = Position[1];
                    nSelectMt = CM.TableT1;
                }
                if (btnSelectX2.Checked) {
                    dSpd = Speed[2];
                    dDist = Position[2];
                    nSelectMt = CM.TableX2;
                }
                if (btnSelectT2.Checked)
                {
                    dSpd = Speed[3];
                    dDist = Position[3];
                    nSelectMt = CM.TableT2;
                }
                if (btnSelectY1.Checked) {
                    dSpd = Speed[4];
                    dDist = Position[4];
                    nSelectMt = CM.SpindleY1;
                    if (!CM.STS[CM.SpindleZ1].bHomeComplete) {
                        UTIL_.PrintMassage("SPINDLE Z1 HOME CHECK." + ETC.CrLf + "FIRST SPINDLE Z1 HOME", false, true);
                        return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                    }
                    if (CM.STS[CM.SpindleZ1].CurrentPosition > CM.DATA[CM.SpindleZ1, CM.pRdy].Pos + 1) {
                        UTIL_.PrintMassage("SPINDLE Z1 LOCATION CHECK." + ETC.CrLf + "FIRST SPINDLE Z1 HOME", false, true);
                        return; // z축 대기 위치보다 낮게 있으면 y축 홈 잡을 수 없습니다. z축 먼저 홈 잡고 진행하셔야 합니다.
                    }
                }
                if (btnSelectY2.Checked) {
                    dSpd = Speed[5];
                    dDist = Position[5];
                    nSelectMt = CM.SpindleY2;
                    if (BTN.TabIndex == CM.SpindleY2) {
                        if (!CM.STS[CM.SpindleZ2].bHomeComplete) {
                            UTIL_.PrintMassage("SPINDLE Z2 HOME CHECK." + ETC.CrLf + "FIRST SPINDLE Z2 HOME", false, true);
                            return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                        }
                        if (CM.STS[CM.SpindleZ2].CurrentPosition > CM.DATA[CM.SpindleZ2, CM.pRdy].Pos + 1) {
                            UTIL_.PrintMassage("SPINDLE Z2 LOCATION CHECK." + ETC.CrLf + "FIRST SPINDLE Z2 HOME", false, true);
                            return;
                        }
                    }
                }
                if (btnSelectZ1.Checked) {
                    dSpd = Speed[6];
                    dDist = Position[6];
                    nSelectMt = CM.SpindleZ1;
                }
                if (btnSelectZ2.Checked) {
                    dSpd = Speed[7];
                    dDist = Position[7];
                    nSelectMt = CM.SpindleZ2;
                }
            }
            if (BTN.Name == "btnPkMove") {
                if (btnSelectLDStacker.Checked) {
                    dSpd = PkrSpeed[0];
                    dDist = PkrPosition[0];
                    nSelectMt = CM.LDStacker;
                }
                if (btnSelectULDStacker.Checked) {
                    dSpd = PkrSpeed[1];
                    dDist = PkrPosition[1];
                    nSelectMt = CM.ULDStacker;
                }
                if (btnSelectLDY.Checked) {
                    dSpd = PkrSpeed[2];
                    dDist = PkrPosition[2];
                    nSelectMt = CM.LDPkY;
                    if (!CM.STS[CM.LDPkZ].bHomeComplete) {
                        UTIL_.PrintMassage("LOADER PICKER Z HOME CHECK." + ETC.CrLf + "FIRST LOADER PICKER Z HOME", false, true);
                        return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                    }
                    if (CM.STS[CM.LDPkZ].CurrentPosition > CM.DATA[CM.LDPkZ, CM.pRdy].Pos + 1) {
                        UTIL_.PrintMassage("LOADER PICKER Z LOCATION CHECK." + ETC.CrLf + "FIRST LOADER PICKER Z HOME", false, true);
                        return;
                    }
                }
                if (btnSelectLDZ.Checked) {
                    dSpd = PkrSpeed[3];
                    dDist = PkrPosition[3];
                    nSelectMt = CM.LDPkZ;
                }
                if (btnSelectULDY.Checked) {
                    dSpd = PkrSpeed[4];
                    dDist = PkrPosition[4];
                    nSelectMt = CM.ULDPkY;
                    if (!CM.STS[CM.ULDPkZ].bHomeComplete) {
                        UTIL_.PrintMassage("UNLOADER PICKER Z HOME CHECK." + ETC.CrLf + "FIRST UNLOADER PICKER Z HOME", false, true);
                        return; // Z축 홈 동작 먼저 진행 후 Y축 홈 잡으셔야 합니다.
                    }
                    if (CM.STS[CM.ULDPkZ].CurrentPosition > CM.DATA[CM.ULDPkZ, CM.pRdy].Pos + 1) {
                        UTIL_.PrintMassage("UNLOADER PICKER Z LOCATION CHECK." + ETC.CrLf + "FIRST UNLOADER PICKER Z HOME", false, true);
                        return;
                    }
                }
                if (btnSelectULDZ.Checked) {
                    dSpd = PkrSpeed[5];
                    dDist = PkrPosition[5];
                    nSelectMt = CM.ULDPkZ;
                }
                if (btnSelectAlingY.Checked) {
                    dSpd = PkrSpeed[6];
                    dDist = PkrPosition[6];
                    nSelectMt = CM.AlignY;
                }
                if (btnSelectAlingZ.Checked) {
                    dSpd = PkrSpeed[7];
                    dDist = PkrPosition[7];
                    nSelectMt = CM.AlignZ;
                }
            }
            if (BTN.Name == "btnCleanerMove") {
                if (btnSelectNozzle.Checked) {
                    dSpd = CleanerSpeed[0];
                    dDist = CleanerPosition[0];
                    nSelectMt = CM.Nozzle;
                }
                if (btnSelectSpinner.Checked) {
                    dSpd = CleanerSpeed[1];
                    dDist = CleanerPosition[1];
                    nSelectMt = CM.Spinner;
                }
            }

            DATA_.iMANUAL.bool_1 = Relative[BTN.TabIndex].Checked;
            DATA_.iMANUAL.int_1 = nSelectMt;
            DATA_.iMANUAL.double_1 = dSpd;
            DATA_.iMANUAL.double_2 = dDist;
            UTIL_.RunManual(MN.ManualAxisMove, "AXIS MOVE");
        }

        private void btnINVERTER_POWER_OnOffClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Name == "btnINVERTER1_POWER")
            {
                if (CDO.Is[CDO.SPINDLE1_POWER])
                {
                    string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "스핀들1 인버터 전원을 끄시겠습니까 ?" : "SPINDLE1 INVERTER POWER OFF ?";
                    if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
                    CDO.Is[CDO.SPINDLE1_POWER] = false;
                    Iverter.SetComSpinlde_Close(eINVERTER.SP1);
                }
                else
                {
                    CDO.Is[CDO.SPINDLE1_POWER] = true;
                    UTIL_.Sleep_Sec(5);
                    Iverter.SetCommSpindle1();
                }
                Iverter.ClearSendBuffer((int)eINVERTER.SP1);
                Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eSpindle.Sp1]);
                if (CDO.Is[CDO.SPINDLE1_POWER]) Iverter.Send((int)eINVERTER.SP1);
            }
            else if (btn.Name == "btnINVERTER2_POWER")
            {
                if (CDO.Is[CDO.SPINDLE2_POWER])
                {
                    string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "스핀들2 인버터 전원을 끄시겠습니까 ?" : "SPINDLE2 INVERTER POWER OFF ?";
                    if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
                    CDO.Is[CDO.SPINDLE2_POWER] = false;
                    Iverter.SetComSpinlde_Close(eINVERTER.SP2);
                }
                else
                {
                    CDO.Is[CDO.SPINDLE2_POWER] = true;
                    UTIL_.Sleep_Sec(5);
                    Iverter.SetCommSpindle2();
                }
                Iverter.ClearSendBuffer((int)eINVERTER.SP2);
                Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Standard, ref BLADE_.dSetRpm[(int)eSpindle.Sp2]);
                if (CDO.Is[CDO.SPINDLE2_POWER]) Iverter.Send((int)eINVERTER.SP2);
            }
        }

        private void swInverterRun_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            SpindleReview = true;
            if (btn.Name == "btnSpindle1_Run")
            {
                if (Iverter.GetState((int)eINVERTER.SP1))
                { //READY 상태 
                    Iverter.Spindle((int)eINVERTER.SP1, stSP.Stop);
                }
                else
                {
                    if (CDO.Is[CDO.SPINDLE1_LOCK_AIR])
                    {
                        CDO.Is[CDO.SPINDLE1_LOCK_AIR] = false;
                        UTIL_.DELAY(100);
                    }
                    if (!CBASIC.SpindleDoorLock(T.Manual, "ManualSpindleDoorLock")) return;
                    Iverter.Spindle((int)eINVERTER.SP1, stSP.Run);
                    UTIL_.DELAY(1500);
                }
            }
            else if (btn.Name == "btnSpindle2_Run")
            {
                if (Iverter.GetState((int)eINVERTER.SP2))
                {
                    Iverter.Spindle((int)eINVERTER.SP2, stSP.Stop);
                }
                else
                {
                    if (CDO.Is[CDO.SPINDLE2_LOCK_AIR])
                    {
                        CDO.Is[CDO.SPINDLE2_LOCK_AIR] = false;
                        UTIL_.DELAY(100);
                    }
                    if (!CBASIC.SpindleDoorLock(T.Manual, "ManualSpindleDoorLock")) return;
                    Iverter.Spindle((int)eINVERTER.SP2, stSP.Run);
                    UTIL_.DELAY(1500);
                }
            }
            Ini();
            SpindleReview = false;
        }

        private void FRMManual_FormClosing(object sender, FormClosingEventArgs e) { DEF.ProNonMSGEvent -= AddNonContactResultMessage; }

        private void FRMManual_Load(object sender, EventArgs e)
        {
            GRD_INFO_CONTACT.RowCount = mStr_InfoContact.Length;
            for (int i = 0; i < GRD_INFO_CONTACT.RowCount; i++)
            {
                GRD_INFO_CONTACT[0, i].Value = mStr_InfoContact[i];
                GRD_INFO_CONTACT[0, i].Style.BackColor = mColor_Infocontact[i];
            }
            GRD_INFO_CONTACT[1, 0].Value = "SPINDLE 1";
            GRD_INFO_CONTACT[2, 0].Value = "SPINDLE 2";
            GRD_INFO_CONTACT[1, 0].Style.BackColor = Color.GreenYellow;
            GRD_INFO_CONTACT[2, 0].Style.BackColor = Color.GreenYellow;

            tabMENU.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabMANUAL.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabHandlerUnit.DrawMode = TabDrawMode.OwnerDrawFixed;

            DEF.ProNonMSGEvent += AddNonContactResultMessage;

            if (DATA_.InfoMappingCamShutter == (int)eUSE.NotUse)
            {
                lbMappingCamShutterO.Visible = false;
                lbMappingCamShutterC.Visible = false;
                btnMappingCamShutterOC.Visible = false;
            }

            if (DATA_.InfoWaterCase == (int)eUSE.NotUse) btnWaterCaseDoor.Visible = false;
        }

        private void swStop_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtStop] = false; }
        private void swStop_MouseDown(object sender, MouseEventArgs e)
        {
            CDI.Is[CDI.VtStop] = true;
            CBit.Is[CBit.ManualCleanStop] = true;
            CInt.Is[CInt.OffNumber] = CDI.VtStop;
            F.Auto.tmrOffStopBit.Enabled = true;
            CDO.ResetDoorLock();

            CBit.Check(CBit.DisAutoComplate);
            CBit.Check(CBit.DisBladeLife);
            if (DATA_.eMCStatus == eMachineStatus.USERSTOP || DATA_.eMCStatus == eMachineStatus.ERRSTOP || DATA_.eMCStatus == eMachineStatus.READYSTOP)
            {
                TOWER.Send_IDLE();
            }
        }

        private void btnChuckTactCountReset(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.TabIndex == 0) {
                if (!UTIL_.PrintMassage("Stage1 CHUCK-CONTACT COUNT RESET ?)", false, false)) return;
            }
            else { 
                if (!UTIL_.PrintMassage("Stage2 CHUCK-CONTACT COUNT RESET ?)", false, false)) return;
            }
            if (btn.Name == "btnSt1ChuckContactCntReset")
            {
                CInt.Is[CInt.ChuckContactCnt1] = 0;
                LogWR_.SaveLogOperate("[FRMManual] STAGE1 CHUCK-CONTACT COUNT RESET", "SET");
            }
            else
            {
                CInt.Is[CInt.ChuckContactCnt2] = 0;
                LogWR_.SaveLogOperate("[FRMManual] STAGE2 CHUCK-CONTACT COUNT RESET", "SET");
            }
        }

        void RESET_SCREEN()
        {
            for (int i = 0; i < 6; i++)
            {
                if (Controls.Find("swMenaul_" + i.ToString(), true).FirstOrDefault() is Button nBtn) nBtn.BackColor = Color.DimGray;
            }
        }
        void SCREEN_VIEW(int nPage)
        {
            RESET_SCREEN();
            if (Controls.Find("swMenaul_" + nPage.ToString(), true).FirstOrDefault() is Button nBtn) nBtn.BackColor = Color.Green;
            MENU.SelectedIndex = nPage;
        }
        private void SCREEN_CHAGE(object sender, EventArgs e)
        {
            BTN = sender as Button;
            DEF.ManualPage = Convert.ToInt32(BTN.Tag);
            SCREEN_VIEW(DEF.ManualPage);
        }

        private void swLamp_Click(object sender, EventArgs e) { CBASIC.MachineLamp(!CDO.Is[CDO.MACHINE_TOP_LAMP]); }

        private void swSpindleDoor_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            btn = (Button)sender;
            if (btn.Name == "btnSpindleDoor")
            {
                if (!CDO.Is[CDO.SPINDLE_DOOR_CLOSE])
                {
                    if (!CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] || !CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE])
                    {
                        CW.Title = DATA_.MCLanguage == (int)eLanguage.Korea ? "스핀들 도어 열려 있습니다 !" : "SPINDLE DOOR IS OPEN ";
                        CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                        return;
                    }
                    LAB_.BitOut(CDO.SPINDLE_DOOR_CLOSE, true); //LOCK
                }
                else
                {
                    if (!Iverter.GetState((int)eINVERTER.SP1) && !Iverter.GetState((int)eINVERTER.SP2))
                    {
                        //SAFETY MODE SWITCH 상태 확인 !
                        if (!UTIL_.ChkSafetyModeState()) return;
                        CDO.Is[CDO.SPINDLE_DOOR_CLOSE] = false; //UNLOCK
                    }
                    else MessageBox.Show("NOT STOP STATE SPINDLE !");
                }
            }
            else
            {
                if (CDO.Is[CDO.FRAME_DOOR_LOCK] == false)
                {
                    if (!CBASIC.ChkFrameDoor())
                    {
                        CW.Title = DATA_.MCLanguage == (int)eLanguage.Korea ? "프레임 도어 열려 있습니다 !" : "FRAME DOOR IS OPEN ";
                        CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                        return;
                    }
                    CDO.SetDoorLock();
                }
                else
                {
                    CDO.ResetDoorLock();
                }
            }
        }
        private void swWaterCaseDoor_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            if (CDO.Is[CDO.WATER_CASE_LOCK]) {
                CBASIC.WaterCaseDoor(T.Manual, false, "Manual water case door unlock");
            }
            else {
                CBASIC.WaterCaseDoor(T.Manual, true, "Manual water case door lock");
            }
        }

        private void btnChangeBlade_Click(object sender, EventArgs e)
        {
            if (DATA_.bMF || DATA_.eMCStatus == eMachineStatus.AUTO) return;
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "블레이드 교체 하시겠습니까 ?" : "CHANGE BLADE ?";
            if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
            Iverter.Spindle((int)eINVERTER.SP1, stSP.Stop);
            Iverter.Spindle((int)eINVERTER.SP2, stSP.Stop);
            if (!CBASIC.MoveStageReady(T.Manual, "Manual_MoveAllStageReadyPos")) return;
            if (Iverter.GetState((int)eINVERTER.SP1) || Iverter.GetState((int)eINVERTER.SP2)) UTIL_.DELAY(1500);
            else UTIL_.DELAY(500);
            CBASIC.StageAirWater(eTable.Stage1, false, false);
            CBASIC.StageAirWater(eTable.Stage2, false, false);
            CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] = true;

            //SAFETY MODE SWITCH 상태 확인 !
            if (!UTIL_.ChkSafetyModeState()) return;

            CBit.Is[CBit.BladeChangeView] = true;
            F.BladeChange.TeachingView();
            F.BladeChange.Show();
            F.BladeChange.BringToFront();
            F.BladeChange.timer.Enabled = true;
        }

        private void tabMENU_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabMENU.SelectedIndex)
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
            string tabName = this.tabMENU.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }

        private void tabMANUAL_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabMANUAL.SelectedIndex)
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
            string tabName = this.tabMANUAL.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }

        private void tabHandlerUnit_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabHandlerUnit.SelectedIndex)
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
            string tabName = this.tabHandlerUnit.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }

        private void SAVE_LASER_MEASURE_LOCATION_Click(object sender, EventArgs e)
        {
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "레이져 센서 ZERO SETTING 위치 값 저장 하시겠습니까 ?" : "SAVE LASER ZERO SET POSITION ?";
            if (!UTIL_.PrintMassage(sLmsg, false, false)) {
                PARA_VIEW();
                return;
            }
            //CMC.LaserMeasureSt1ZPos & CMC.LaserMeasureSt2ZPos
            double dVAL = double.Parse(LBL_LASER_MEASURE_INI_POS.Text);
            FileWR_.WriteMCPara(LBL_LASER_MEASURE_INI_POS.TabIndex, dVAL);
        }

        private void SAVE_LASER_GRADIENT_Click(object sender, EventArgs e)
        {
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "레이져 두께 측정 시 기울기 값 저장 하시겠습니까 ?" : "SAVE LASER MEASUREMENT GRAIENT VALUE ?";
            if (!UTIL_.PrintMassage(sLmsg, false, false)) {
                PARA_VIEW();
                return;
            }
            double dVAL = double.Parse(LBL_GRADIENT.Text);
            FileWR_.SaveGradient(dVAL);
            if (DATA_.Gradient != dVAL) {
                double dOLD = DATA_.Gradient;
                LogWR_.SaveChangeData("GradientValue", dOLD.ToString(), dVAL.ToString());
            }
            DATA_.Gradient = dVAL;
        }

        private void SAVE_LASER_STAGE_CHUCK_AVER_PTICH_Click(object sender, EventArgs e)
        {
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "레이져 센서 테이블 척 평균 값 측정 이송 피치 값 저장 하시겠습니까 ?" : "SAVE LASER CHUCK MEASUREMENT PITCH VALUE ?";
            if (!UTIL_.PrintMassage(sLmsg, false, false))
            {
                PARA_VIEW();
                return;
            }
            double dVAL = double.Parse(LBL_LASER_STAGE_AVER_X.Text);
            FileWR_.WriteMCPara(LBL_LASER_STAGE_AVER_X.TabIndex, dVAL);
            dVAL = double.Parse(LBL_LASER_STAGE_AVER_Y.Text);
            FileWR_.WriteMCPara(LBL_LASER_STAGE_AVER_Y.TabIndex, dVAL);
        }

        private void SAVE_LASER_CHUCK_AVERAGE_Click(object sender, EventArgs e)
        {
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "레이져 센서 테이블 척 평균 값 저장 하시겠습니까 ?" : "SAVE LASER CHUCK MEARUSER AVERAGE VALUE ?";
            if (!UTIL_.PrintMassage(sLmsg, false, false))
            {
                PARA_VIEW();
                return;
            }
            double dVAL = double.Parse(LBL_STAGE_AVERAGE.Text);
            FileWR_.WriteMCPara(LBL_STAGE_AVERAGE.TabIndex, dVAL);
        }

        private void BTN_PM_Click(object sender, EventArgs e)
        {
            if (!CBit.Is[CBit.PMMode])
            {
                if (CBit.Is[CBit.St1DicingStart] || CBit.Is[CBit.St2DicingStart])
                {
                    MessageBox.Show("PM mode cannot be set during dicing operation. !");
                    return;
                }
            }
            CBit.Is[CBit.PMMode] = !CBit.Is[CBit.PMMode];
        }

        private void GET_ST_MEASURE_FIRST_VOLT_Click(object sender, EventArgs e)
        {
            int nPARA = rbtnST1.Checked ? CMC.LaserMeasureSt1ZeroVolt : CMC.LaserMeasureSt2ZeroVolt;
            double dVoltValue = CAI.Volt[CAI.LASER_SENSOR];
            FileWR_.WriteMCPara(nPARA, dVoltValue);
        }
    }
}