using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.RESOURCE;
using NDS_7200E.SYSTEM;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace NDS_7200E.FORMS
{
    public partial class FRMSetting : Form
    {
        readonly string[] mStr_g1 = new string[] { "INDEX", "CUR(VOLT)", "CUR(%)", "CUR(UNIT)", "MAX", "MIN", "UNIT" };
        readonly string[] mStr_w1 = new string[] { "INDEX", "CUR(L/min)", "MAX(L/min)", "MIN(L/min)" };
        readonly string[] mStr_COMMBO = new string[] { "ANALOG 1", "ANALOG 2", "ANALOG 3", "ANALOG 4", "WATER" };
        DataGridView grd;
        
        Label[] UseLabel;
        JCS.ToggleSwitch[] ChkUse;
        Label[] DelayLabel;
        Label[] Delay;
        Label[] ComPortLabel;
        Label[] ComPort;
        Label[] RepeatLabel;
        Label[] Repeat;
        Label[] FovLabel;
        Label[] Fov;
        Label[] InterlockLabel;
        Label[] Interlock;
        Label[] DistanceLabel;
        Label[] Distance;
        Label[] FocusLabel;
        Label[] CamFocus;
        Label[] SpindleLabel;
        Label[] Spindle;
        Label[] WarpageContack;
        Label[] ChuckLabel;
        Label[] Chuck;
        Label[] NonLabel;
        Label[] Non;
        Label[] CuttingOffset;

        ComboBox[] BeforeCleanTableCleanningMode = null;
        Label[] BeforeCleanTableCleanningNozzle = null;
        Label[] BeforeCleanTableCleanningTime = null;
        Label[] BeforeCleanTableCleanningRotate = null;

        int mCol, mRow = 0;
        double Thickness = 0;
        double dPercent = 0;
        bool bVIEW = false;

        //private MitutoyoEhController _communicator;

        public FRMSetting()
        {
            InitializeComponent();

            btnAutoSheetThickness.TabIndex = MN.Sheet2eaCheckAutoSetting;

            UseLabel = new Label[] { lbUse0, lbUse1, lbUse2, lbUse3, lbUse4, lbUse5, lbUse6, lbUse8, lbUse9, lbUse10, lbUse11, lbUse12, lbUse13, lbUse15, lbUse17, lbUse18, lbUse19, lbUse20, lbUse21, lbUse22, lbUse23, lbUse24, lbUse25, lbUse26, lbUse27, lbUse28, lbUse29, lbUse30, lbUse31, lbUse32, lbUse33, lbUse34, lbUse35, lbUse36, lbUse37, lbUse38, lbUse39, lbUse40, lbUse41, lbUse42, lbUse43, lbUse44, lbUse45, lbUse46, lbUse47, lbUse48, lbUse49, lbUse50, lbUse51, lbUse52, lbUse53, lbUse54, lbUse55, lbUse56, lbUse57, lbUse58, lbUse59, lbUse60, lbUse61, lbUse62, lbUse63, lbUse64, lbUse65, lbUse66, lbUse67, lbUse68, lbUse69 };
            ChkUse = new JCS.ToggleSwitch[] { ChkUse0, ChkUse1, ChkUse2, ChkUse3, ChkUse4,
                                              ChkUse5, ChkUse6, ChkUse8, ChkUse9, ChkUse10,
                                              ChkUse11, ChkUse12, ChkUse13, ChkUse15, ChkUse17,
                                              ChkUse18, ChkUse19, ChkUse20, ChkUse21, ChkUse22,
                                              ChkUse23, ChkUse24, ChkUse25, ChkUse26, ChkUse27,
                                              ChkUse28, ChkUse29, ChkUse30, ChkUse31, ChkUse32,
                                              ChkUse33, ChkUse34, ChkUse35, ChkUse36, ChkUse37,
                                              ChkUse38, ChkUse39, ChkUse40, ChkUse41, ChkUse42,
                                              ChkUse43, ChkUse44, ChkUse45, ChkUse46, ChkUse47,
                                              ChkUse48, ChkUse49, ChkUse50, ChkUse51, ChkUse52,
                                              ChkUse53, ChkUse54, ChkUse55, ChkUse56, ChkUse57,
                                              ChkUse58, ChkUse59, ChkUse60, ChkUse61, ChkUse62,
                                              ChkUse63, ChkUse64, ChkUse65, ChkUse66, ChkUse67,
                                              ChkUse68, ChkUse69
            };
            for (int i = 0; i < UseLabel.Length; i++) {
                UseLabel[i].TabIndex = CMC.Use[i];
                ChkUse[i].TabIndex = CMC.Use[i];
            }
            ChkAirOnBeforeCoverOpen.TabIndex = CMC.UseAirOnBeforeNonContactCoverOpen;

            DelayLabel = new Label[] { lbDelay0, lbDelay1, lbDelay2, lbDelay3, lbDelay4, lbDelay5, lbDelay6, lbDelay7, lbDelay8, lbDelay9, lbDelay10, lbDelay11, lbDelay12, lbDelay13, lbDelay14, lbDelay15, lbDelay16, lbDelay17, lbDelay18 };
            Delay = new Label[] { lblDelay0, lblDelay1, lblDelay2, lblDelay3, lblDelay4, lblDelay5, lblDelay6, lblDelay7, lblDelay8, lblDelay9, 
                                  lblDelay10, lblDelay11, lblDelay12, lblDelay13, lblDelay14, lblDelay15, lblDelay16, lblDelay17, lblDelay18 };
            for (int i = 0; i < DelayLabel.Length; i++) {
                DelayLabel[i].TabIndex = CMC.Delay[i];
                Delay[i].TabIndex = CMC.Delay[i];
            }

            ComPortLabel = new Label[] { lbCom0, lbCom2, lbCom3, lbCom4, lbCom5, lbCom6, lbCom7 };
            ComPort = new Label[] { lblCom0, lblCom2, lblCom3, lblCom4, lblCom5, lblCom6, lblCom7 };
            for (int i = 0; i < ComPortLabel.Length; i++) {
                ComPortLabel[i].TabIndex = CMC.ComPort[i];
                ComPort[i].TabIndex = CMC.ComPort[i];
            }

            RepeatLabel = new Label[] { lbRepeat0, lbRepeat1, lbRepeat2, lbRepeat3, lbRepeat4, lbRepeat5, lbRepeat6, lbRepeat7, lbRepeat8, lbRepeat9, lbRepeat10, lbRepeat11, lbRepeat12, lbRepeat13, lbRepeat14, lbRepeat15 };
            Repeat = new Label[] { lblRepeat0, lblRepeat1, lblRepeat2, lblRepeat3, lblRepeat4,
                                   lblRepeat5, lblRepeat6, lblRepeat7, lblRepeat8, lblRepeat9,
                                   lblRepeat10, lblRepeat11, lblRepeat12, lblRepeat13, lblRepeat14,
                                   lblRepeat15 };
            for (int i = 0; i < RepeatLabel.Length; i++) {
                RepeatLabel[i].TabIndex = CMC.Repeat[i];
                Repeat[i].TabIndex = CMC.Repeat[i];
            }

            FovLabel = new Label[] { lbFOV0, lbFOV1, lbFOV2, lbFOV3, lbFOV4, lbFOV5, lbFOV6, lbFOV7, lbFOV8, lbFOV9, lbFOV10, lbFOV11, lbFOV12, lbFOV13, lbFOV14, lbFOV15, lbFOV16, lbFOV17 };
            Fov = new Label[] { lblFOV0, lblFOV1, lblFOV2, lblFOV3, lblFOV4, lblFOV5, lblFOV6, lblFOV7, lblFOV8, lblFOV9, lblFOV10, lblFOV11, lblFOV12, lblFOV13, lblFOV14, lblFOV15, lblFOV16, lblFOV17 };
            for (int i = 0; i < FovLabel.Length; i++) {
                FovLabel[i].TabIndex = CMC.CamFOV[i];
                Fov[i].TabIndex = CMC.CamFOV[i];
            }
            LBL_VISION_FOCUS_INDEX.TabIndex = CMD.AutoFocusIndex;
            LBL_VISION_FOCUS_STEP.TabIndex = CMD.AutoFocusStep;

            InterlockLabel = new Label[] { lbInterlock0, lbInterlock1, lbInterlock2, lbInterlock3, lbInterlock4, lbInterlock5, lbInterlock9, lbInterlock10, lbInterlock11, lbInterlock12, lbInterlock14, lbInterlock15, lbInterlock18, lbInterlock19, lbInterlock20, lbInterlock21, lbInterlock22, lbInterlock23, lbInterlock24, lbInterlock25, lbInterlock26, lbInterlock27, lbInterlock28, lbInterlock29, lbInterlock30, lbInterlock31, lbInterlock32, lbInterlock33 };
            Interlock = new Label[] { lblInterlock0, lblInterlock1, lblInterlock2, lblInterlock3, lblInterlock4,
                                            lblInterlock5, lblInterlock9, lblInterlock10,
                                            lblInterlock11, lblInterlock12, lblInterlock14, lblInterlock15,
                                            lblInterlock18, lblInterlock19, lblInterlock20,
                                            lblInterlock21, lblInterlock22, lblInterlock23, lblInterlock24, lblInterlock25,
                                            lblInterlock26, lblInterlock27, lblInterlock28, lblInterlock29, lblInterlock30,
                                            lblInterlock31, lblInterlock32, lblInterlock33
                                        };
            for (int i = 0; i < InterlockLabel.Length; i++) {
                InterlockLabel[i].TabIndex = CMC.Interlock[i];
                Interlock[i].TabIndex = CMC.Interlock[i];
            }

            DistanceLabel = new Label[] { lbDistance0, lbDistance1, lbDistance2, lbDistance3, lbDistance4, lbDistance5, lbDistance6, lbDistance7, lbDistance8, lbDistance9, lbDistance10, lbDistance11, lbDistance12, lbDistance13, lbDistance14 };
            Distance = new Label[] { lblDistance0, lblDistance1, lblDistance2, lblDistance3, lblDistance4, lblDistance5, lblDistance6, lblDistance7, lblDistance8, lblDistance9, lblDistance10, lblDistance11, lblDistance12, lblDistance13, lblDistance14 };
            for (int i = 0; i < DistanceLabel.Length; i++) {
                DistanceLabel[i].TabIndex = CMC.Distance[i];
                Distance[i].TabIndex = CMC.Distance[i];
            }

            FocusLabel = new Label[] { lbFocus0, lbFocus1, lbFocus2, lbFocus3, lbFocus4, lbFocus5, lbFocus6, lbFocus7, lbFocus8, lbFocus9 };
            CamFocus = new Label[] { lblFocus0, lblFocus1, lblFocus2, lblFocus3, lblFocus4, lblFocus5, lblFocus6, lblFocus7, lblFocus8, lblFocus9 };
            for (int i = 0; i < FocusLabel.Length; i++) {
                FocusLabel[i].TabIndex = CMC.Focus[i];
                CamFocus[i].TabIndex = CMC.Focus[i];
            }

            SpindleLabel = new Label[] { lbSpindle2, lbSpindle3, lbSpindle4, lbSpindle5, lbSpindle6, lbSpindle7, lbSpindle13, lbSpindle14 };
            Spindle = new Label[] { lblSpindle2, lblSpindle3, lblSpindle4, lblSpindle5, lblSpindle6, lblSpindle7, lblSpindle13, lblSpindle14 };
            for (int i = 0; i < SpindleLabel.Length; i++) {
                SpindleLabel[i].TabIndex = CMC.Spindle[i];
                Spindle[i].TabIndex = CMC.Spindle[i];
            }

            WarpageContack = new Label[] { lblWarpageContack0, lblWarpageContack1, lblWarpageContack2 };
            for (int i = 0; i < WarpageContack.Length; i++) {
                WarpageContack[i].TabIndex = CMC.WarpageContack[i];
            }

            ChuckLabel = new Label[] { lbChuckContack0, lbChuckContack1, lbChuckContack2, lbChuckContack3, lbChuckContack4, lbChuckContack5, lbChuckContack6, lbChuckContack7, lbChuckContack8, lbChuckContack9, lbChuckContack10 };
            Chuck = new Label[] { lblChuckContack0, lblChuckContack1, lblChuckContack2, lblChuckContack3, lblChuckContack4, lblChuckContack5, lblChuckContack6, lblChuckContack7, lblChuckContack8, lblChuckContack9, lblChuckContack10 };
            for (int i = 0; i < ChuckLabel.Length; i++) {
                ChuckLabel[i].TabIndex = CMC.Chuck[i];
                Chuck[i].TabIndex = CMC.Chuck[i];
            }

            NonLabel = new Label[] { lbNonContack0, lbNonContack1, lbNonContack5, lbNonContack6, lbNonContack7, lbNonContack8, lbNonContack9, lbNonContack10, lbNonContack11, lbNonContack12, lbNonContack13, lbNonContack14, lbNonContack15, lbNonContack17 };
            Non = new Label[] { lblNonContack0, lblNonContack1,
                                        lblNonContack5, lblNonContack6, lblNonContack7, lblNonContack8, lblNonContack9,
                                        lblNonContack10, lblNonContack11, lblNonContack12, lblNonContack13, lblNonContack14,
                                        lblNonContack15, lblNonContack17
            };
            for (int i = 0; i < NonLabel.Length; i++) {
                NonLabel[i].TabIndex = CMC.Non[i];
                Non[i].TabIndex = CMC.Non[i];
            }

            CuttingOffset = new Label[] { CuttingOffset0, CuttingOffset1, CuttingOffset2, CuttingOffset3, CuttingOffset4,
                                          CuttingOffset5, CuttingOffset6, CuttingOffset7, lblSpindle8, lblSpindle9,
                                          lblSpindle10, lblSpindle11 };
            for (int i = 0; i < CuttingOffset.Length; i++) {
                CuttingOffset[i].TabIndex = CMC.CuttingOffset[i];
            }

            BeforeCleanTableCleanningMode = new ComboBox[] { cbxWORKED_CLEAN_MODE_0, cbxWORKED_CLEAN_MODE_1, cbxWORKED_CLEAN_MODE_2 };
            BeforeCleanTableCleanningNozzle = new Label[] { lblWORKED_CLEAN_NOZZLE_0, lblWORKED_CLEAN_NOZZLE_1, lblWORKED_CLEAN_NOZZLE_2 };
            BeforeCleanTableCleanningTime = new Label[] { lblWORKED_CLEAN_TIME_0, lblWORKED_CLEAN_TIME_1, lblWORKED_CLEAN_TIME_2 };
            BeforeCleanTableCleanningRotate = new Label[] { lblWORKED_CLEAN_ROTATE_0, lblWORKED_CLEAN_ROTATE_1, lblWORKED_CLEAN_ROTATE_2 };

            lbCom4.Visible = DATA_.InfoMappingCamLight == (int)eLightType.T ? true : false;
            lblCom4.Visible = DATA_.InfoMappingCamLight == (int)eLightType.T ? true : false;

            //_communicator = new MitutoyoEhController();
        }

        public void SetTextLanguage()
        {
            GBX_NON_CONTACT.Text = Str.GBX_NON_CONTACT;
            GBX_SPINDLE.Text = Str.GBX_SPINDLE;
            GBX_CHUCK_CONTACT.Text = Str.GBX_CHUCK_CONTACT;
            GBX_STAGE_CHUCK_CLEAN.Text = Str.GBX_STAGE_CHUCK_CLEAN;
            GBX_CAMERA.Text = Str.GBX_CAMERA;
            GBX_DISTANCE_BETWEEN_CAMERAS.Text = Str.GBX_DISTANCE_BETWEEN_CAMERAS;
            GBX_FOCUS.Text = Str.GBX_FOCUS;
            GBX_CUTTING_OFFSET.Text = Str.GBX_CUTTING_OFFSET;
            GBX_INTERLOCK.Text = Str.GBX_INTERLOCK;
            GBX_REPEAT.Text = Str.GBX_REPEAT;
            GBX_SET_DELAY_TIME_PARA.Text = Str.GBX_SET_DELAY_TIME_PARA;
            gbxSheetSetting.Text = Str.gbxSheetSetting;
            GBX_SET_ANALOG.Text = Str.GBX_SET_ANALOG;
            GBX_BEFORE_CLEAN_TABLE_CLEANNING.Text = Str.GBX_BEFORE_CLEAN_TABLE_CLEANNING;
            GBX_TOWER_LAMP.Text = Str.GBX_TOWER_LAMP;
            GBX_COMPORT.Text = Str.GBX_COMPORT;
            GBX_SLIT_CHUCK_CONTACT.Text = Str.GBX_SLIT_CHUCK_CONTACT;

            btnSaveDicing.Text = Str.SAVE;
            btnSaveCamera.Text = Str.SAVE;
            btnSaveCuttingOffset.Text = Str.SAVE;
            btnSaveSystem.Text = Str.SAVE;
            btnAnalogSave.Text = Str.SAVE;
            btnSaveSensor.Text = Str.SAVE;
            btnSaveUtil.Text = Str.SAVE;

            lbNonContack0.Text = Str.lbNonContack0;
            lbNonContack1.Text = Str.lbNonContack1;
            
            lbNonContack5.Text = Str.lbNonContack5;
            lbNonContack6.Text = Str.lbNonContack6;
            lbNonContack15.Text = Str.lbNonContack15;
            lbNonContack7.Text = Str.lbNonContack7;
            lbNonContack8.Text = Str.lbNonContack8;
            
            lbNonContack9.Text = Str.lbNonContack9;
            lbNonContack10.Text = Str.lbNonContack10;
            lbNonContack11.Text = Str.lbNonContack11;
            lbNonContack12.Text = Str.lbNonContack12;
            lbNonContack13.Text = Str.lbNonContack13;
            lbNonContack14.Text = Str.lbNonContack14;

            lbStageChuckClean0.Text = Str.lbStageChuckClean0;
            lbStageChuckClean1.Text = Str.lbStageChuckClean1;
            lbStageChuckClean2.Text = Str.lbStageChuckClean2;
            lbStageChuckClean3.Text = Str.lbStageChuckClean3;
            lbStageChuckClean4.Text = Str.lbStageChuckClean4;

            lbWarpageContack0.Text = Str.lbWarpageContack0;
            lbWarpageContack1.Text = Str.lbWarpageContack1;
            lbWarpageContack2.Text = Str.lbWarpageContack2;

            lbSpindle0.Text = Str.lbSpindle0;
            lbSpindle2.Text = Str.lbSpindle2;
            lbSpindle3.Text = Str.lbSpindle3;
            lbSpindle4.Text = Str.lbSpindle4;
            lbSpindle5.Text = Str.lbSpindle5;
            lbSpindle6.Text = Str.lbSpindle6;
            lbSpindle7.Text = Str.lbSpindle7;
            lbSpindle13.Text = Str.lbSpindle13;

            lbChuckContack0.Text = Str.lbChuckContack0;
            lbChuckContack1.Text = Str.lbChuckContack1;
            lbChuckContack2.Text = Str.lbChuckContack2;
            lbChuckContack3.Text = Str.lbChuckContack3;
            lbChuckContack4.Text = Str.lbChuckContack4;
            lbChuckContack5.Text = Str.lbChuckContack5;
            lbChuckContack6.Text = Str.lbChuckContack6;
            lbChuckContack7.Text = Str.lbChuckContack7;
            lbChuckContack8.Text = Str.lbChuckContack8;
            lbChuckContack9.Text = Str.lbChuckContack9;
            lbChuckContack10.Text = Str.lbChuckContack10;

            lbFOV0.Text = Str.lbFOV0;
            lbFOV1.Text = Str.lbFOV1;
            lbFOV2.Text = Str.lbFOV2;
            lbFOV3.Text = Str.lbFOV3;
            lbFOV4.Text = Str.lbFOV4;
            lbFOV5.Text = Str.lbFOV5;
            lbFOV6.Text = Str.lbFOV6;
            lbFOV7.Text = Str.lbFOV7;
            lbFOV8.Text = Str.lbFOV8;
            lbFOV9.Text = Str.lbFOV9;
            lbFOV11.Text = Str.lbFOV11;
            lbFOV12.Text = Str.lbFOV12;
            lbFOV13.Text = Str.lbFOV13;
            lbFOV14.Text = Str.lbFOV14;
            lbFOV15.Text = Str.lbFOV15;
            lbFOV16.Text = Str.lbFOV16;
            lbFOV10.Text = Str.lbFOV10;
            lbFOV17.Text = Str.lbFOV17;

            lbDistance0.Text = Str.lbDistance0;
            lbDistance1.Text = Str.lbDistance1;
            lbDistance2.Text = Str.lbDistance2;
            lbDistance3.Text = Str.lbDistance3;
            lbDistance11.Text = Str.lbDistance11;
            lbDistance12.Text = Str.lbDistance12;
            lbDistance13.Text = Str.lbDistance13;
            lbDistance14.Text = Str.lbDistance14;
            lbDistance4.Text = Str.lbDistance4;
            lbDistance5.Text = Str.lbDistance5;
            lbDistance6.Text = Str.lbDistance6;
            lbDistance7.Text = Str.lbDistance7;
            lbDistance8.Text = Str.lbDistance8;
            lbDistance9.Text = Str.lbDistance9;
            lbDistance10.Text = Str.lbDistance10;

            lbFocus0.Text = Str.lbFocus0;
            lbFocus1.Text = Str.lbFocus1;
            lbFocus2.Text = Str.lbFocus2;
            lbFocus3.Text = Str.lbFocus3;
            lbFocus4.Text = Str.lbFocus4;
            lbFocus5.Text = Str.lbFocus5;
            lbFocus6.Text = Str.lbFocus6;
            lbFocus7.Text = Str.lbFocus7;
            lbFocus8.Text = Str.lbFocus8;
            lbFocus9.Text = Str.lbFocus9;

            lbSpindle8.Text = Str.lbSpindle8;
            lbSpindle10.Text = Str.lbSpindle10;
            lbSpindle9.Text = Str.lbSpindle9;
            lbSpindle11.Text = Str.lbSpindle11;
            lCuttingOffset0.Text = Str.lCuttingOffset0;
            lCuttingOffset1.Text = Str.lCuttingOffset1;
            lCuttingOffset2.Text = Str.lCuttingOffset2;
            lCuttingOffset3.Text = Str.lCuttingOffset3;
            lCuttingOffset4.Text = Str.lCuttingOffset4;
            lCuttingOffset5.Text = Str.lCuttingOffset5;
            lCuttingOffset6.Text = Str.lCuttingOffset6;
            lCuttingOffset7.Text = Str.lCuttingOffset7;

            lbRepeat0.Text = Str.lbRepeat0;
            lbRepeat1.Text = Str.lbRepeat1;
            lbRepeat2.Text = Str.lbRepeat2;
            lbRepeat3.Text = Str.lbRepeat3;
            lbRepeat4.Text = Str.lbRepeat4;
            lbRepeat5.Text = Str.lbRepeat5;
            lbRepeat6.Text = Str.lbRepeat6;

            lbRepeat10.Text = Str.lbRepeat10;
            lbRepeat11.Text = Str.lbRepeat11;
            lbRepeat12.Text = Str.lbRepeat12;

            lbInterlock0.Text = Str.lbInterlock0;
            lbInterlock1.Text = Str.lbInterlock1;
            lbInterlock10.Text = Str.lbInterlock10;
            lbInterlock11.Text = Str.lbInterlock11;
            lbInterlock12.Text = Str.lbInterlock12;
            
            lbInterlock2.Text = Str.lbInterlock2;
            lbInterlock3.Text = Str.lbInterlock3;
            lbInterlock4.Text = Str.lbInterlock4;
            lbInterlock5.Text = Str.lbInterlock5;
            
            lbInterlock9.Text = Str.lbInterlock9;
            lbInterlock14.Text = Str.lbInterlock14;
            lbInterlock15.Text = Str.lbInterlock15;
            
            lbDelay0.Text = Str.lbDelay0;
            lbDelay1.Text = Str.lbDelay1;
            lbDelay2.Text = Str.lbDelay2;
            lbDelay3.Text = Str.lbDelay3;
            lbDelay4.Text = Str.lbDelay4;
            lbDelay5.Text = Str.lbDelay5;
            lbDelay6.Text = Str.lbDelay6;
            lbDelay7.Text = Str.lbDelay7;
            lbDelay8.Text = Str.lbDelay8;
            lbDelay9.Text = Str.lbDelay9;
            lbDelay10.Text = Str.lbDelay10;
            lbDelay11.Text = Str.lbDelay11;
            lbDelay12.Text = Str.lbDelay12;

            lbMachineName.Text = Str.lbMachineName;
            lbTowerCom.Text = Str.lbTowerCom;
            btnComPort.Text = Str.btnComPort;
            btnLampOn.Text = Str.btnLampOn;
            btnLampOff.Text = Str.btnLampOff;

            lbCom0.Text = Str.lbCom0;
            lbCom4.Text = Str.lbCom4;
            lbCom2.Text = Str.lbCom2;
            lbCom3.Text = Str.lbCom3;
            lbCom5.Text = Str.lbCom5;
            lbCom6.Text = Str.lbCom6;

            lbUse0.Text = Str.lbUse0;
            lbUse1.Text = Str.lbUse1;
            lbUse2.Text = Str.lbUse2;
            lbUse3.Text = Str.lbUse3;
            lbUse4.Text = Str.lbUse4;
            lbUse9.Text = Str.lbUse9;
            lbUse10.Text = Str.lbUse10;
            lbUse11.Text = Str.lbUse11;
            lbUse12.Text = Str.lbUse12;
            lbUse13.Text = Str.lbUse13;
            lbUse15.Text = Str.lbUse15;
            lbUse17.Text = Str.lbUse17;
            lbUse18.Text = Str.lbUse18;
            lbUse19.Text = Str.lbUse19;
            lbUse20.Text = Str.lbUse20;
            lbUse21.Text = Str.lbUse21;
            lbUse22.Text = Str.lbUse22;
            lbUse5.Text = Str.lbUse5;
            lbUse8.Text = Str.lbUse8;
            lbUse6.Text = Str.lbUse6;
            lbUse26.Text = Str.lbUse26;
            lbUse27.Text = Str.lbUse27;
            lbUse28.Text = Str.lbUse28;
        }

        public void Ini()
        {
            comboBox1.Items.Clear();
            for (short K = 0; K <= mStr_COMMBO.Length - 1; K++) comboBox1.Items.Add(mStr_COMMBO[K]);
            SET_GRD(dgvANALOG_1, 6, 9, mStr_g1); //AI MODULE 0
            SET_GRD(dgvANALOG_2, 6, 9, mStr_g1); //AI MODULE 0
            SET_GRD(dgvANALOG_3, 6, 9, mStr_g1); //AI MODULE 1
            SET_GRD(dgvANALOG_4, 6, 9, mStr_g1); //AI MOUDLE 1
            SET_GRD(dgvWater, 3, 12, mStr_w1); //Water

            for (short m = 0; m <= 7; m++)
            {
                dgvANALOG_1[4, m + 1].Value = CAI.SetMax[m];
                dgvANALOG_1[5, m + 1].Value = CAI.Set[m];
                dgvANALOG_2[4, m + 1].Value = CAI.SetMax[m + 8];
                dgvANALOG_2[5, m + 1].Value = CAI.Set[m + 8];
                dgvANALOG_3[4, m + 1].Value = CAI.SetMax[m + 16];
                dgvANALOG_3[5, m + 1].Value = CAI.Set[m + 16];
                dgvANALOG_4[4, m + 1].Value = CAI.SetMax[m + 24];
                dgvANALOG_4[5, m + 1].Value = CAI.Set[m + 24];
            }
            for (short m = 0; m < CWT.Cnt; m++)
            {
                dgvWater[2, m + 1].Value = CWT.SetMax[m];
                dgvWater[3, m + 1].Value = CWT.Set[m];
            }

            txtMCNAME.Text = DATA_.MCName;
            lblCOMPORT.Text = CMC.Is[CMC.TowerComPort].ToString();
            ChkMTBIVewer.Checked = CMC.Is[CMC.UseTowerMTBI] == 1 ? true : false;
            cbxUseTowerLamp.Checked = CMC.Is[CMC.UseTower] == 1 ? true : false;
            cbxCurComPort.Items.Clear();
            string[] s;
            s = System.IO.Ports.SerialPort.GetPortNames();
            for (int i = 0; i < s.Length; i++)
            {
                cbxCurComPort.Items.Add(s[i]);
            }
            READ_BEFORE_CLENATABLE_CLEANNING_DATA();
            READ_USE();
            READ_DELAY();
            READ_COMPORT();
            READ_REPEAT();
            READ_FOV();
            READ_INTERLOCK();
            READ_DISTANCE();
            READ_FOCUS();
            READ_SPINDLE();
            READ_WARPAGE_CONTACK();
            READ_CHUCK();
            READ_NON();
            READ_TOWER();
            READ_PARA();
            READ_AI_DATA();

            if (DATA_.eLoginLevel < eLogLevel.ADMIN)
            {
                lbUse8.Visible = false;
                ChkUse8.Visible = false;
            }
            else
            {
                lbUse8.Visible = true;
                ChkUse8.Visible = true;
            }

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();

            if (DATA_.InfoRecipeHairline == (int)eUSE.Use) ChkUse26.Enabled = false;
            else ChkUse26.Enabled = true;

            if (DATA_.InfoAirCurtain == (int)eUSE.Use)
            {
                ChkBeforeChuckCleanAir2.Visible = true;
                ChkBeforeChuckCleanAirOpton2.Visible = true;
                ChkAfterChuckCleanAir2.Visible = true;
                ChkAfterChuckCleanAirOption2.Visible = true;
                ChkBarCleanAir2.Visible = true;
                ChkBarCleanAirOption2.Visible = true;
            }

            bVIEW = true;
            timer.Enabled = true;
            Show();
        }

        public void READ_AI_DATA()
        {
            dgvANALOG_1.DefaultCellStyle.ForeColor = Color.Black;
            dgvANALOG_1.DefaultCellStyle.BackColor = Color.White;
            dgvANALOG_2.DefaultCellStyle.ForeColor = Color.Black;
            dgvANALOG_2.DefaultCellStyle.BackColor = Color.White;
            dgvANALOG_3.DefaultCellStyle.ForeColor = Color.Black;
            dgvANALOG_3.DefaultCellStyle.BackColor = Color.White;
            dgvANALOG_4.DefaultCellStyle.ForeColor = Color.Black;
            dgvANALOG_4.DefaultCellStyle.BackColor = Color.White;
            dgvWater.DefaultCellStyle.ForeColor = Color.Black;
            dgvWater.DefaultCellStyle.BackColor = Color.White;

            dgvANALOG_1.ClearSelection();
            dgvANALOG_2.ClearSelection();
            dgvANALOG_3.ClearSelection();
            dgvANALOG_4.ClearSelection();
            dgvWater.ClearSelection();

            for (short m = 0; m <= 7; m++)
            {
                dgvANALOG_1[4, m + 1].Value = CAI.SetMax[m];
                dgvANALOG_1[5, m + 1].Value = CAI.Set[m];
                dgvANALOG_2[4, m + 1].Value = CAI.SetMax[m + 8];
                dgvANALOG_2[5, m + 1].Value = CAI.Set[m + 8];
                dgvANALOG_3[4, m + 1].Value = CAI.SetMax[m + 16];
                dgvANALOG_3[5, m + 1].Value = CAI.Set[m + 16];
                dgvANALOG_4[4, m + 1].Value = CAI.SetMax[m + 24];
                dgvANALOG_4[5, m + 1].Value = CAI.Set[m + 24];
            }
            for (short m = 0; m < CWT.Cnt; m++)
            {
                dgvWater[2, m + 1].Value = CWT.SetMax[m];
                dgvWater[3, m + 1].Value = CWT.Set[m];
            }
        }

        public void READ_BEFORE_CLENATABLE_CLEANNING_DATA()
        {
            for (int i = 0; i < BeforeCleanTableCleanningMode.Length; i++)
            {
                BeforeCleanTableCleanningMode[i].SelectedIndex = SPINNER_.BeforClean.Mode[i];
                BeforeCleanTableCleanningNozzle[i].Text = SPINNER_.BeforClean.Nozzle[i].ToString();
                BeforeCleanTableCleanningTime[i].Text = SPINNER_.BeforClean.Time[i].ToString();
                BeforeCleanTableCleanningRotate[i].Text = SPINNER_.BeforClean.Turn[i].ToString();
            }
        }
        public void READ_USE()
        {
            for (int i = 0; i < ChkUse.Length; i++) {
                ChkUse[i].Checked = CMC.Is[CMC.Use[i]] == 1 ? true : false;
            }
            C.LDPicker.LightPreAlign();
        }
        public void READ_DELAY()
        {
            for (int i = 0; i < Delay.Length; i++)
            {
                Delay[i].Text = CMC.Is[CMC.Delay[i]].ToString();
            }
        }
        public void READ_COMPORT()
        {
            for (int i = 0; i < ComPort.Length; i++)
            {
                ComPort[i].Text = CMC.Is[CMC.ComPort[i]].ToString();
            }
        }
        public void READ_REPEAT()
        {
            for (int i = 0; i < Repeat.Length; i++)
            {
                Repeat[i].Text = CMC.Is[CMC.Repeat[i]].ToString();
            }
            READ_REPEAT_OPTION();
        }
        public void READ_REPEAT_OPTION()
        {
            ChkBeforeChuckCleanAir1.Checked = CMC.Is[CMC.BeforPressingChuckWater_Air1] == 1 ? true : false;
            ChkBeforeChuckCleanAir2.Checked = CMC.Is[CMC.BeforPressingChuckWater_Air2] == 1 ? true : false;
            ChkBeforeChuckCleanAirOpton1.Checked = CMC.Is[CMC.BeforePressingChuckAir1] == 1 ? true : false;
            ChkBeforeChuckCleanAirOpton2.Checked = CMC.Is[CMC.BeforePressingChuckAir2] == 1 ? true : false;

            ChkAfterChuckCleanAir1.Checked = CMC.Is[CMC.AfterPressingChuckWater_Air1] == 1 ? true : false;
            ChkAfterChuckCleanAir2.Checked = CMC.Is[CMC.AfterPressingChuckWater_Air2] == 1 ? true : false;
            ChkAfterChuckCleanAirOption1.Checked = CMC.Is[CMC.AfterPressingChuckAir1] == 1 ? true : false;
            ChkAfterChuckCleanAirOption2.Checked = CMC.Is[CMC.AfterPressingChuckAir2] == 1 ? true : false;

            ChkBarCleanAir1.Checked = CMC.Is[CMC.WorkedWater_Air1] == 1 ? true : false;
            ChkBarCleanAir2.Checked = CMC.Is[CMC.WorkedWater_Air2] == 1 ? true : false;
            ChkBarCleanAirOption1.Checked = CMC.Is[CMC.WorkedAir1] == 1 ? true : false;
            ChkBarCleanAirOption2.Checked = CMC.Is[CMC.WorkedAir2] == 1 ? true : false;
        }
        public void READ_FOV()
        {
            for (int i = 0; i < Fov.Length; i++)
            {
                Fov[i].Text = CMC.Is[CMC.CamFOV[i]].ToString();
            }
            
            LBL_VISION_FOCUS_INDEX.Text = CMD.Is[CMD.AutoFocusIndex].ToString();
            LBL_VISION_FOCUS_STEP.Text  = CMD.Is[CMD.AutoFocusStep].ToString();
        }
        public void READ_INTERLOCK()
        {
            for (int i = 0; i < Interlock.Length; i++)
            {
                Interlock[i].Text = CMC.Is[CMC.Interlock[i]].ToString();
            }
        }
        public void READ_DISTANCE()
        {
            for (int i = 0; i < Distance.Length; i++)
            {
                Distance[i].Text = CMC.Is[CMC.Distance[i]].ToString();
            }
        }
        public void READ_FOCUS()
        {
            for (int i = 0; i < CamFocus.Length; i++)
            {
                CamFocus[i].Text = CMC.Is[CMC.Focus[i]].ToString();
            }
        }
        public void READ_SPINDLE()
        {
            for (int i = 0; i < Spindle.Length; i++)
            {
                Spindle[i].Text = CMC.Is[CMC.Spindle[i]].ToString();
            }
            if (CMC.Is[CMC.StanderdSindleMountOD] == 1) RBN_FLANGE_468.Checked = true;
            else RBN_FLANGE_495.Checked = true;
        }
        public void READ_WARPAGE_CONTACK()
        {
            for (int i = 0; i < WarpageContack.Length; i++)
            {
                WarpageContack[i].Text = CMC.Is[CMC.WarpageContack[i]].ToString();
            }
        }
        public void READ_CHUCK()
        {
            for (int i = 0; i < Chuck.Length; i++)
            {
                Chuck[i].Text = CMC.Is[CMC.Chuck[i]].ToString();
            }
        }
        public void READ_NON()
        {
            for (int i = 0; i < Non.Length; i++)
            {
                Non[i].Text = CMC.Is[CMC.Non[i]].ToString();
            }
            ChkAirOnBeforeCoverOpen.Checked = CMC.Is[CMC.UseAirOnBeforeNonContactCoverOpen] == 1 ? true : false;
        }
        public void READ_PARA()
        {
            lbl_SlitMeasurementLaserSensorOffsetVolt.Text = CMC.Is[CMC.LaserSensorOffsetVolt].ToString();
            lbl_OverPitch.Text = CMD.Is[CMD.LDSheetOverPitch].ToString();
            lbl_Sheet1ThicknessSet.Text = CMD.Is[CMD.SheetPitch].ToString();
            lblStage1_CleanStartPos.Text = CMD.Is[CMD.St1CleanStartPos].ToString();
            lblStage2_CleanStartPos.Text = CMD.Is[CMD.St2CleanStartPos].ToString();
            lblStageCleanDistance.Text = CMD.Is[CMD.SheetCleanDistion].ToString();
            lblSheetCleanSpeed.Text = CMD.Is[CMD.SheetCleanSpeed].ToString();
            lblStageCleanAngle.Text = CMC.Is[CMC.StageCleanningAngle].ToString();

            READ_CUTTING_Z_OFFSET_PARA();
        }
        public void READ_CUTTING_Z_OFFSET_PARA()
        {
            for (int i = 0; i < CuttingOffset.Length; i++)
            {
                CuttingOffset[i].Text = CMC.Is[CMC.CuttingOffset[i]].ToString();
            }
        }
        public void READ_TOWER()
        {
            lblBLINKTIME.Text = CMC.Is[CMC.BlickTime].ToString();
            lblBUZZERTIME.Text = CMC.Is[CMC.BzOffTime].ToString();
        }

        private void SET_GRD(DataGridView grd, int col, int row, string[] LBL)
        {
            grd.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grd.RowCount = row;
            for (short K = 0; K <= col; K++) grd[K, 0].Value = /*mStr_g1*/LBL[K];
        }

        private void EditingControl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == Convert.ToChar(Keys.Back))) e.Handled = true;
            grd.EditingControl.KeyPress -= new KeyPressEventHandler(EditingControl_KeyPress);
        }

        private void GET_COL_ROW(DataGridView g)
        {
            mCol = g.CurrentCell.ColumnIndex;
            mRow = g.CurrentRow.Index;
        }

        private void btnSetMaxAnalog_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Space Err.");
                return;
            }
            try
            {
                double i = Convert.ToDouble(textBox1.Text);
            }
            catch (Exception e1)
            {
                MessageBox.Show(e1.Message);
                return;
            }

            //max 값
            if (comboBox1.SelectedIndex == 4)
            {
                grd = dgvWater;
                for (short m = 0; m <= 12; m++) grd[2, m + 1].Value = textBox1.Text;
            } //물
            else
            {
                if (comboBox1.SelectedIndex == 0) grd = dgvANALOG_1;
                else if (comboBox1.SelectedIndex == 1) grd = dgvANALOG_2;
                else if (comboBox1.SelectedIndex == 2) grd = dgvANALOG_3;
                else if (comboBox1.SelectedIndex == 3) grd = dgvANALOG_4;

                for (short m = 0; m <= 7; m++)
                {
                    grd[4, m + 1].Value = textBox1.Text;
                }
            } //진공
            ANALOG_VALUE_SAVE();
        }
        private void btnSetAnalog_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Space Err.");
                return;
            }
            try
            {
                double i = Convert.ToDouble(textBox1.Text);
            }
            catch (Exception e1)
            {
                MessageBox.Show(e1.Message);
                return;
            }

            //min 값 
            if (comboBox1.SelectedIndex == 4)
            {
                grd = dgvWater;
                for (short m = 0; m < CWT.Cnt; m++) grd[3, m + 1].Value = textBox1.Text;
            } //물
            else
            {
                if (comboBox1.SelectedIndex == 0) grd = dgvANALOG_1;
                else if (comboBox1.SelectedIndex == 1) grd = dgvANALOG_2;
                else if (comboBox1.SelectedIndex == 2) grd = dgvANALOG_3;
                else if (comboBox1.SelectedIndex == 3) grd = dgvANALOG_4;

                for (short m = 0; m <= 7; m++)
                {
                    grd[5, m + 1].Value = textBox1.Text;
                }
            } //진공
            ANALOG_VALUE_SAVE();
        }

        private void btnAnalogSave_Click(object sender, EventArgs e) { ANALOG_VALUE_SAVE(); }
        private void ANALOG_VALUE_SAVE()
        {
            //저장 유무 확인
            double dMax, dVAC;
            try {
                for (short m = 0; m <= 7; m++) {
                    //ch1
                    CAI.SetMax[m]   = IS_NUMBER(Convert.ToString(dgvANALOG_1[4, m + 1].Value));
                    CAI.Set[m]      = IS_NUMBER(Convert.ToString(dgvANALOG_1[5, m + 1].Value));

                    //ch2
                    dVAC = IS_NUMBER(Convert.ToString(dgvANALOG_2[5, m + 1].Value));
                    dMax = IS_NUMBER(Convert.ToString(dgvANALOG_2[4, m + 1].Value));
                    if (m == 0 || m == 2) {
                        if (dVAC < DATA_.VacLowLimit) {
                            CW.View(T.Manual, CW.ManualRunFail, "VACUUM VALUE CAN BE SET ONLY ABOVE " + DATA_.VacLowLimit.ToString() + " kpa !");
                            READ_AI_DATA();
                            return;
                        }
                    } //작업테이블 진공값 최소 값 확인 
                    else if (m == 1 || m == 3) {
                        if (/*dMax > DATA_.StageVacCheckLimit || */dVAC < DATA_.StageVacCheckLimit) {
                            CW.View(T.Manual, CW.ManualRunFail, "VACUUM VALUE CAN BE SET ONLY ABOVE " + DATA_.StageVacCheckLimit.ToString() + " kpa !");
                            READ_AI_DATA();
                            return;
                        }
                    } //척 진공값 최소 값 확인
                    else if (m == 4) {
                        if (dVAC < DATA_.SpinnerVacLimit) {
                            CW.View(T.Manual, CW.ManualRunFail, "VACUUM VALUE CAN BE SET ONLY ABOVE " + DATA_.SpinnerVacLimit.ToString() + " kpa !");
                            READ_AI_DATA();
                            return;
                        }
                    } //스피너 테이블 진공값 최소값 확인

                    CAI.SetMax[m + 8]   = IS_NUMBER(Convert.ToString(dgvANALOG_2[4, m + 1].Value));
                    CAI.Set[m + 8]      = IS_NUMBER(Convert.ToString(dgvANALOG_2[5, m + 1].Value));

                    //ch3
                    CAI.SetMax[m + 16]  = IS_NUMBER(Convert.ToString(dgvANALOG_3[4, m + 1].Value));
                    CAI.Set[m + 16]     = IS_NUMBER(Convert.ToString(dgvANALOG_3[5, m + 1].Value));
                    CAI.SetMax[m + 24]  = IS_NUMBER(Convert.ToString(dgvANALOG_4[4, m + 1].Value));
                    CAI.Set[m + 24]     = IS_NUMBER(Convert.ToString(dgvANALOG_4[5, m + 1].Value));
                }

                CWT.Old = CWT.Set;
                for (short m = 0; m < CWT.Cnt; m++) {
                    CWT.SetMax[m] = IS_NUMBER(Convert.ToString(dgvWater[2, m + 1].Value));
                    CWT.Set[m] = IS_NUMBER(Convert.ToString(dgvWater[3, m + 1].Value));
                }

                FileWR_.WriteMaxWater();
                FileWR_.WriteWater();
                FileWR_.WriteMaxAnalog();
                FileWR_.WriteAnalog();
                FileWR_.WriteMCPara(CMC.LaserSensorOffsetVolt, double.Parse(lbl_SlitMeasurementLaserSensorOffsetVolt.Text));
                MessageBox.Show("Save Complete");
                return;
            }
            catch (Exception ere)
            {
                MessageBox.Show(ere.Message);
                return;
            }
        }

        private double IS_NUMBER(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            try
            {
                double i = Convert.ToDouble(s);
                return i;
            }
            catch (Exception e)
            {
                MessageBox.Show(s + " " + e.Message);
                return 1;
            }
        }

        private void SHOW_GRD(DataGridView grd, short index, short offset)
        {
            if (dgvANALOG_2 == grd && (index == 1 || index == 3))
            {
                grd[0, index + 1].Value = CAI.Name[index + offset]; //index;
                grd[1, index + 1].Value = CAI.Volt[index + offset - 1]; //volt
                grd[2, index + 1].Value = CAI.Value[index + offset - 1]; //Cur %
                grd[3, index + 1].Value = CAI.Measure[index + offset - 1]; //MPa
                grd[6, index + 1].Value = CAI.Unit[index + offset - 1]; //Unit 단위
            }
            else
            {
                grd[0, index + 1].Value = CAI.Name[index + offset]; //index;
                grd[1, index + 1].Value = CAI.Volt[index + offset]; //volt
                grd[2, index + 1].Value = CAI.Value[index + offset]; //Cur %
                grd[3, index + 1].Value = CAI.Measure[index + offset]; //MPa
                grd[6, index + 1].Value = CAI.Unit[index + offset]; //Unit 단위
            }
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;
            lbSpeed.Text = "SPEED " + CMC.Is[CMC.RunRate].ToString() + " %";

            for (short m = 0; m <= 7; m++)
            {
                SHOW_GRD(dgvANALOG_1, m, 0);//0 8 16 24 32 40
                SHOW_GRD(dgvANALOG_2, m, 8);
                SHOW_GRD(dgvANALOG_3, m, 16);
                SHOW_GRD(dgvANALOG_4, m, 24);
            }
            for (short m = 0; m < CWT.Cnt; m++)
            {
                dgvWater[0, m + 1].Value = CWT.Name[m]; //index;
                dgvWater[1, m + 1].Value = CWT.Water[m];
            }

            foreach (Control mControl in GBX_SET_ANALOG.Controls)
            {
                if (mControl.GetType().Name == "Button")
                {
                    //mControl.ForeColor = mVar. mDO[mControl.TabIndex] ? Color.DarkGreen : Color.Black;
                }
            }

            Thickness = CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness];
            dPercent = (Thickness * CMD.Is[CMD.LDSheetOverPitch]) / 100;
            lbl_Sheet_Thickness.Text = "*RECIPE Date(Film) + Product thickness : " + ETC.CrLf + Thickness.ToString() + " mm (+" + dPercent + ")";
            lblAi3_7.Text = CAI.Conv[CAI.ChkMATERIAL_2EA].ToString() + "/" + CAI.Value[CAI.ChkMATERIAL_2EA].ToString();

            if (CBit.Check(CBit.FrmTeachingView1)) lbl_Sheet1ThicknessSet.Text = DATA_.iMANUAL.double_1.ToString();
            if (TOWER.sSERIAL != null) btnComPort.BackColor = TOWER.sSERIAL.IsOpen ? Color.Lime : Color.White;
            else btnComPort.BackColor = Color.White;

            BTN_MSDC_PARA.Visible = DATA_.eLoginLevel >= eLogLevel.ADMIN ? true : false;
            ChkUse25.Enabled = DATA_.eLoginLevel >= eLogLevel.ADMIN ? true : false;
            ChkUse30.Enabled = DATA_.eLoginLevel >= eLogLevel.ADMIN ? true : false;

            lbProbe1.Text = CDbl.Is[CDbl.Probe_1].ToString();

            BTN_MITUTOYO_COM_PORT.BackColor = MitutoyoEhController.IsOpen ? Color.Lime : Color.White;
            BTN_MITUTOYO_READ.Enabled = true;

            BTN_MITUTOYO_COM_PORT.Enabled = CBit.Is[CBit.ProbeMeasureMode];
            BTN_MITUTOYO_READ.Enabled = CBit.Is[CBit.ProbeMeasureMode];
            btnAutoReading.Enabled = CBit.Is[CBit.ProbeMeasureMode];
            btnZero.Enabled = CBit.Is[CBit.ProbeMeasureMode];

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
            GBX_STAGE_CHUCK_CLEAN.Enabled = bFLOG;
            GBX_CHUCK_CONTACT.Enabled = bFLOG;
            GBX_SPINDLE.Enabled = bFLOG;
            GBX_SLIT_CHUCK_CONTACT.Enabled = bFLOG;
            GBX_NON_CONTACT.Enabled = bFLOG;
            GBX_CAMERA.Enabled = bFLOG;
            GBX_DISTANCE_BETWEEN_CAMERAS.Enabled = bFLOG;
            GBX_FOCUS.Enabled = bFLOG;
            GBX_INTERLOCK.Enabled = bFLOG;
            GBX_REPEAT.Enabled = bFLOG;
            GBX_CUTTING_OFFSET.Enabled = bFLOG;
            GBX_SET_DELAY_TIME_PARA.Enabled = bFLOG;
            gbxSheetSetting.Enabled = bFLOG;
            
            SetTabPageEnable(tabPage7, bFLOG);

            GBX_TOWER_LAMP.Enabled = bFLOG;
            GBX_COMPORT.Enabled = bFLOG;
        }
        void SetTabPageEnable(TabPage page, bool enabled) {
            foreach (Control ctrl in page.Controls)
            {
                ctrl.Enabled = enabled;
                if (ctrl.HasChildren)
                {
                    SetTabPageEnabledRecursive(ctrl, enabled);
                }
            }
        }
        void SetTabPageEnabledRecursive(Control parent, bool enabled)
        {
            foreach (Control ctrl in parent.Controls){
                ctrl.Enabled = enabled;
                if (ctrl.HasChildren)
                {
                    SetTabPageEnabledRecursive(ctrl, enabled);
                }
            }
        }

        private void swRED_CLICK(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            int index = Convert.ToInt16(Btn.Tag);
            btn_Red0.UseCompatibleTextRendering = index == 0 ? true : false; //ON
            btn_Red1.UseCompatibleTextRendering = index == 1 ? true : false; //BLICK
            btn_Red2.UseCompatibleTextRendering = index == 2 ? true : false; //OFF
            DATA_.BackupTowerStatus[DATA_.LampStatus] = Convert.ToString(index) + DATA_.BackupTowerStatus[DATA_.LampStatus].Substring(1, 2);
        }
        private void swYELLOW_CLICK(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            int index = Convert.ToInt16(Btn.Tag);
            btn_Yellow0.UseCompatibleTextRendering = index == 0 ? true : false;
            btn_Yellow1.UseCompatibleTextRendering = index == 1 ? true : false;
            btn_Yellow2.UseCompatibleTextRendering = index == 2 ? true : false;
            DATA_.BackupTowerStatus[DATA_.LampStatus] = DATA_.BackupTowerStatus[DATA_.LampStatus].Substring(0, 1) + Convert.ToString(index) + DATA_.BackupTowerStatus[DATA_.LampStatus].Substring(2, 1);
        }
        private void swGREEN_CLICK(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            int index = Convert.ToInt16(Btn.Tag);
            btn_Green0.UseCompatibleTextRendering = index == 0 ? true : false;
            btn_Green1.UseCompatibleTextRendering = index == 1 ? true : false;
            btn_Green2.UseCompatibleTextRendering = index == 2 ? true : false;
            DATA_.BackupTowerStatus[DATA_.LampStatus] = DATA_.BackupTowerStatus[DATA_.LampStatus].Substring(0, 2) + Convert.ToString(index);
        }
        private void setTowerTime_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            if (lbl.Name == "lblBLINKTIME")
            {
                lbl.BackColor = Color.Lime;
                UTIL_.OpenKeypad_Label("BLIKE TIME", ref lbl, false);
                lbl.BackColor = Color.White;
            }
            else if (lbl.Name == "lblBUZZERTIME")
            {
                lbl.BackColor = Color.Lime;
                UTIL_.OpenKeypad_Label("BUZZER TIME", ref lbl, false);
                lbl.BackColor = Color.White;
            }
        }
        private void rdoTowerMode_Click(object sender, EventArgs e)
        {
            RadioButton rbtn = (RadioButton)sender;
            int index = Convert.ToInt16(rbtn.Tag);
            DATA_.LampStatus = index;

            int[] iRES = new int[3];
            for (int i = 0; i < 3; i++)
            {
                iRES[i] = Convert.ToInt16(DATA_.DataTowerStatus[index].Substring(i, 1));
                switch (i)
                {
                    case 0:
                        btn_Red0.UseCompatibleTextRendering = iRES[i] == 0 ? true : false;
                        btn_Red0.BackColor = iRES[i] == 0 ? Color.Red : Color.White;
                        btn_Red1.UseCompatibleTextRendering = iRES[i] == 1 ? true : false;
                        btn_Red1.BackColor = iRES[i] == 1 ? Color.Red : Color.White;
                        btn_Red2.UseCompatibleTextRendering = iRES[i] == 2 ? true : false;
                        btn_Red2.BackColor = iRES[i] == 2 ? Color.Red : Color.White;
                        break;
                    case 1:
                        btn_Yellow0.UseCompatibleTextRendering = iRES[i] == 0 ? true : false;
                        btn_Yellow0.BackColor = iRES[i] == 0 ? Color.Yellow : Color.White;
                        btn_Yellow1.UseCompatibleTextRendering = iRES[i] == 1 ? true : false;
                        btn_Yellow1.BackColor = iRES[i] == 1 ? Color.Yellow : Color.White;
                        btn_Yellow2.UseCompatibleTextRendering = iRES[i] == 2 ? true : false;
                        btn_Yellow2.BackColor = iRES[i] == 2 ? Color.Yellow : Color.White;
                        break;
                    case 2:
                        btn_Green0.UseCompatibleTextRendering = iRES[i] == 0 ? true : false;
                        btn_Green0.BackColor = iRES[i] == 0 ? Color.Green : Color.White;
                        btn_Green1.UseCompatibleTextRendering = iRES[i] == 1 ? true : false;
                        btn_Green1.BackColor = iRES[i] == 1 ? Color.Green : Color.White;
                        btn_Green2.UseCompatibleTextRendering = iRES[i] == 2 ? true : false;
                        btn_Green2.BackColor = iRES[i] == 2 ? Color.Green : Color.White;
                        break;
                }
            }
        }

        private void btnSaveDicing_Click(object sender, EventArgs e)
        {
            //GBX_STAGE_CHUCK_CLEAN
            FileWR_.WriteMDLPara(CMD.St1CleanStartPos, double.Parse(lblStage1_CleanStartPos.Text));
            FileWR_.WriteMDLPara(CMD.St2CleanStartPos, double.Parse(lblStage2_CleanStartPos.Text));
            FileWR_.WriteMDLPara(CMD.SheetCleanDistion, double.Parse(lblStageCleanDistance.Text));
            FileWR_.WriteMDLPara(CMD.SheetCleanSpeed, double.Parse(lblSheetCleanSpeed.Text));
            FileWR_.WriteMCPara(CMC.StageCleanningAngle, double.Parse(lblStageCleanAngle.Text));

            //GBX_SLIT_CHUCK_CONTACT
            for (int i = 0; i < WarpageContack.Length; i++)
            {
                FileWR_.WriteMCPara(WarpageContack[i].TabIndex, double.Parse(WarpageContack[i].Text));
            }
            //GBX_CHUCK_CONTACT
            for (int i = 0; i < Chuck.Length; i++)
            {
                FileWR_.WriteMCPara(Chuck[i].TabIndex, double.Parse(Chuck[i].Text));
            }
            //GBX_SPINDLE
            for (int i = 0; i < Spindle.Length; i++)
            {
                FileWR_.WriteMCPara(Spindle[i].TabIndex, double.Parse(Spindle[i].Text));
            }
            int nSelect = RBN_FLANGE_495.Checked ? 0 : 1;
            FileWR_.WriteMCPara(CMC.StanderdSindleMountOD, nSelect);

            if (CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.Use)
            {
                string rtnmessage = "";
                if (!DEF.GetBladeUseCycle(ref rtnmessage))
                {
                    ChkUse27.Checked = false;
                    MessageBox.Show(rtnmessage + ETC.NewLine + "설비 레시피와 블레이드 사용주기 파라메타 먼저 확인 후 선택 하십시오." + ETC.NewLine + "First machine recipe and blade use cycle parameter checking !");
                }
            } // 블레이드 사용 주기로 선택 시 

            //GBX_NON_CONTACT
            for (int i = 0; i < Non.Length; i++)
            {
                FileWR_.WriteMCPara(Non[i].TabIndex, double.Parse(Non[i].Text));
            }

            nSelect = ChkAirOnBeforeCoverOpen.Checked ? 1 : 0;
            FileWR_.WriteMCPara(CMC.UseAirOnBeforeNonContactCoverOpen, nSelect);


            MessageBox.Show("Save dicing para group data !");
        }
        private void btnSaveCamera_Click(object sender, EventArgs e)
        {
            //GBX_CAMERA
            for (int i = 0; i < Fov.Length; i++)
            {
                FileWR_.WriteMCPara(Fov[i].TabIndex, double.Parse(Fov[i].Text));
            }
            FileWR_.WriteMDLPara(LBL_VISION_FOCUS_INDEX.TabIndex, double.Parse(LBL_VISION_FOCUS_INDEX.Text));
            FileWR_.WriteMDLPara(LBL_VISION_FOCUS_STEP.TabIndex, double.Parse(LBL_VISION_FOCUS_STEP.Text));

            //GBX_DISTANCE_BETWEEN_CAMERAS
            for (int i = 0; i < Distance.Length; i++)
            {
                FileWR_.WriteMCPara(Distance[i].TabIndex, double.Parse(Distance[i].Text));
            }
            //GBX_FOCUS
            for (int i = 0; i < CamFocus.Length; i++)
            {
                FileWR_.WriteMCPara(CamFocus[i].TabIndex, double.Parse(CamFocus[i].Text));
            }

            MessageBox.Show("Save camere para group data !");
        }
        private void btnSaveCuttingOffset_Click(object sender, EventArgs e)
        {
            bool bRTN = false;
            SUBFRM_.gInputBox.sRESULT = "";
            if (UTIL_.InputMessage("KING", "Write Cutting Z offset svae password !", "", true, ref bRTN) != DATA_.CuttingZOffsetSavePassword)
            {
                MessageBox.Show("NOT SAME CUTTING Z OFFSET SAVE PASSWORD !" + ETC.NewLine + "RE-CHECK PASSWORD !");
                READ_CUTTING_Z_OFFSET_PARA();
                return;
            }
            //GBX_CUTTING_OFFSET
            for (int i = 0; i < CuttingOffset.Length; i++)
            {
                FileWR_.WriteMCPara(CuttingOffset[i].TabIndex, double.Parse(CuttingOffset[i].Text));
            }
            MessageBox.Show("Save cutting z offset para !");
        } // 
        private void btnSaveSystem_Click(object sender, EventArgs e)
        {
            //GBX_REPEAT
            for (int i = 0; i < Repeat.Length; i++)
            {
                if (i == 9) LogWR_.DebugPrint("");
                int nBuf = Convert.ToInt32(double.Parse(Repeat[i].Text));
                FileWR_.WriteMCPara(Repeat[i].TabIndex, nBuf);
            }
            FileWR_.WriteMCPara(CMC.BeforPressingChuckWater_Air1, ChkBeforeChuckCleanAir1.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.BeforPressingChuckWater_Air2, ChkBeforeChuckCleanAir2.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.BeforePressingChuckAir1, ChkBeforeChuckCleanAirOpton1.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.BeforePressingChuckAir2, ChkBeforeChuckCleanAirOpton2.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.AfterPressingChuckWater_Air1, ChkAfterChuckCleanAir1.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.AfterPressingChuckWater_Air2, ChkAfterChuckCleanAir2.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.AfterPressingChuckAir1, ChkAfterChuckCleanAirOption1.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.AfterPressingChuckAir2, ChkAfterChuckCleanAirOption2.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.WorkedWater_Air1, ChkBarCleanAir1.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.WorkedWater_Air2, ChkBarCleanAir2.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.WorkedAir1, ChkBarCleanAirOption1.Checked ? 1 : 0);
            FileWR_.WriteMCPara(CMC.WorkedAir2, ChkBarCleanAirOption2.Checked ? 1 : 0);
            READ_REPEAT();

            //GBX_BEFORE_CLEAN_TABLE_CLEANNING
            int nMode, nTime;
            double dNozzle, dTurn;
            for (int n = 0; n < BeforeCleanTableCleanningMode.Length; n++)
            {
                nMode = BeforeCleanTableCleanningMode[n].SelectedIndex < 0 ? 0 : BeforeCleanTableCleanningMode[n].SelectedIndex;
                dNozzle = BeforeCleanTableCleanningNozzle[n].Text == "" ? 0 : double.Parse(BeforeCleanTableCleanningNozzle[n].Text);
                nTime = BeforeCleanTableCleanningTime[n].Text == "" ? 0 : int.Parse(BeforeCleanTableCleanningTime[n].Text);
                dTurn = BeforeCleanTableCleanningRotate[n].Text == "" ? 0 : double.Parse(BeforeCleanTableCleanningRotate[n].Text);
                FileWR_.WriteCleanData(n, nMode, dNozzle, nTime, dTurn);
            }
            READ_BEFORE_CLENATABLE_CLEANNING_DATA();

            MessageBox.Show("Save system para group data !");
        }
        private void btnSaveSensor_Click(object sender, EventArgs e)
        {
            //GBX_SET_DELAY_TIME_PARA
            for (int i = 0; i < Delay.Length; i++)
            {
                FileWR_.WriteMCPara(Delay[i].TabIndex, double.Parse(Delay[i].Text));
            }
            //gbxSheetSetting
            FileWR_.WriteMDLPara(CMD.LDSheetOverPitch, double.Parse(lbl_OverPitch.Text));
            FileWR_.WriteMDLPara(CMD.SheetPitch, double.Parse(lbl_Sheet1ThicknessSet.Text));

            MessageBox.Show("Save sensor para group data !");
        }
        private void btnSaveUtil_Click(object sender, EventArgs e)
        {
            if (ChkUse[1].Checked && ChkUse[2].Checked) {
                MessageBox.Show("Can't save.!" + ETC.NewLine + "Table 1 and Table 2 cannot be skipped.");
                READ_USE();
                return;
            }
            DATA_.iMANUAL.int_1 = ChkUse9.Checked ? 1 : 0;
            if (DATA_.iMANUAL.int_1 != (int)CMC.Is[CMC.SelectContack]) {
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non) {
                    BLADE_.NonStatus[(int)eSpindle.Sp1] = (int)eBladeState.New;
                    BLADE_.NonStatus[(int)eSpindle.Sp2] = (int)eBladeState.New;
                }
                else {
                    BLADE_.SP1ChuckStatus[(int)eTable.Stage1] = (int)eBladeState.New;
                    BLADE_.SP1ChuckStatus[(int)eTable.Stage2] = (int)eBladeState.New;
                    BLADE_.SP2ChuckStatus[(int)eTable.Stage1] = (int)eBladeState.New;
                    BLADE_.SP2ChuckStatus[(int)eTable.Stage2] = (int)eBladeState.New;
                }
                BLADE_.SaveToolUseInfo(); //DEF.SaveToolUse();
            }

            if (ChkUse27.Checked && CMC.Is[CMC.UseBladeUseCycle] == (int)eUSE.NotUse) {
                string rtnmessage = "";
                if (!DEF.GetBladeUseCycle(ref rtnmessage)) {
                    ChkUse27.Checked = false;
                    MessageBox.Show(rtnmessage + ETC.NewLine + "설비 레시피와 블레이드 사용주기 파라메타 먼저 확인 후 선택 하십시오." + ETC.NewLine + "First machine recipe and blade use cycle parameter checking !");
                }
            } // 블레이드 사용 주기로 선택 시 

            bool dIndexState = CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use ? true : false;
            for (int i = 0; i < ChkUse.Length; i++) {
                FileWR_.WriteMCPara(ChkUse[i].TabIndex, ChkUse[i].Checked ? 1 : 0);
            }
            if (!dIndexState && CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use) DEF.SetIndexBackupData();
            LogWR_.GetBladeThickness();
            READ_USE();
            MessageBox.Show("Save util para group data !");
        }
        private void btn_TowerLampSave_Click(object sender, EventArgs e) {
            string[] Arr = { "TOWER RUN", "TOPWER STOP", "TOWER INI", "TOWER WAIT-RUN", "TOWER ERROR", "TOWER MANUAL" };
            for (int i = 0; i < 5; i++) {
                if (DATA_.DataTowerStatus[i] != DATA_.BackupTowerStatus[i]) {
                    LogWR_.SaveChangeData(Arr[i], DATA_.DataTowerStatus[i], DATA_.BackupTowerStatus[i]);
                }
                DATA_.DataTowerStatus[i] = DATA_.BackupTowerStatus[i];
            }
            FileWR_.WriteMCPara(CMC.BlickTime, Convert.ToDouble(lblBLINKTIME.Text));
            FileWR_.WriteMCPara(CMC.BzOffTime, Convert.ToDouble(lblBUZZERTIME.Text));
            FileWR_.WriteTowerLamp();
            MessageBox.Show("Save TowerLamp Data file!");
        }
        private void btnSaveEtc_Click(object sender, EventArgs e) {
            //GBX_TOWER_LAMP
            FileWR_.WriteMCName(txtMCNAME.Text);
            FileWR_.WriteMCPara(CMC.TowerComPort, double.Parse(lblCOMPORT.Text));
            DATA_.iMANUAL.double_1 = cbxUseTowerLamp.Checked ? 1 : 0;
            FileWR_.WriteMCPara(CMC.UseTower, DATA_.iMANUAL.double_1);
            DATA_.iMANUAL.double_1 = ChkMTBIVewer.Checked ? 1 : 0;
            FileWR_.WriteMCPara(CMC.UseTowerMTBI, DATA_.iMANUAL.double_1);

            //GBX_COMPORT
            for (int i = 0; i < ComPort.Length; i++) {
                FileWR_.WriteMCPara(ComPort[i].TabIndex, int.Parse(ComPort[i].Text));
            }
            READ_COMPORT();

            //GBX_INTERLOCK
            for (int i = 0; i < Interlock.Length; i++) {
                FileWR_.WriteMCPara(Interlock[i].TabIndex, double.Parse(Interlock[i].Text));
            }
            READ_INTERLOCK();
        }


        private void LBL_MDLPara_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string msg = CMD.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, false);
            if (lbl.Name == "lblWarpage2")
            {
                if (8 < int.Parse(lbl.Text))
                {
                    MessageBox.Show("Index quantity is 8 or more, no input!");
                    lbl.Text = "8";
                }
                else if (0 >= int.Parse(lbl.Text))
                {
                    MessageBox.Show("Can't enter a value less than 1!");
                    lbl.Text = "1";
                }
            }
            lbl.BackColor = Color.White;
        }
        private void LBL_MCPara_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            string msg = CMC.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, false);

            if (lbl.Name == lblNonContack5.Name || lbl.Name == lblNonContack6.Name) {
                if (CMC.Is[CMC.ContactRetryPLimit] < double.Parse(lbl.Text)) {
                    MessageBox.Show("VALUE MAX VLAUE SPEC OVER ! (MAX : " + CMC.Is[CMC.ContactRetryPLimit].ToString() + ")");
                    lbl.Text = CMC.Is[lbl.TabIndex].ToString();
                }
            }
            if (lbl.Name == lblNonContack11.Name || lbl.Name == lblNonContack12.Name) {
                if (CMC.Is[CMC.ContactRetryNLimit] > double.Parse(lbl.Text)) {
                    MessageBox.Show("VALUE MIN VLAUE OVER ! (MIN : " + CMC.Is[CMC.ContactRetryNLimit].ToString() + ")");
                    lbl.Text = CMC.Is[lbl.TabIndex].ToString();
                }
            }
            if (lbl.Name == lblNonContack13.Name || lbl.Name == lblNonContack14.Name) {
                if (CMC.Is[CMC.RepeatInterlock] < double.Parse(lbl.Text)) {
                    MessageBox.Show("VALUE SPEC OVER ! (SPEC : " + CMC.Is[CMC.RepeatInterlock].ToString() + ")");
                    lbl.Text = CMC.Is[lbl.TabIndex].ToString();
                }
            }

            if (lbl.Name == lblDelay15.Name) {
                if (3000 > int.Parse(lbl.Text)) {
                    MessageBox.Show("VALUE MIN VLAUE OVER ! (MIN 3000)");
                    lbl.Text = "3000";
                }
            }

            if (lbl.Name == lblRepeat2.Name || lbl.Name == lblRepeat3.Name || lbl.Name == lblRepeat10.Name || lbl.Name == lblRepeat11.Name || lbl.Name == lblRepeat12.Name || lbl.Name == lblRepeat4.Name) {
                if (0 >= int.Parse(lbl.Text)) {
                    MessageBox.Show("WORK TABLE CLEANING COUNT CHECK ! (MIN SPEC COUNT : 1)");
                    lbl.Text = CMC.Is[lbl.TabIndex].ToString();
                }
            }

            if (lbl.Name == lblRepeat15.Name) {
                if (10 < int.Parse(lbl.Text)) {
                    MessageBox.Show("신축성 PARA AUTO-SAVE BACKUP DATA COUNT OVER ! (MAX SPEC COUNT : 10)");
                    lbl.Text = CMC.Is[lbl.TabIndex].ToString();
                }
            }

            if (lbl.Name == lblSpindle8.Name || lbl.Name == lblSpindle10.Name || lbl.Name == lblSpindle9.Name || lbl.Name == lblSpindle11.Name ||
                lbl.Name == CuttingOffset0.Name || lbl.Name == CuttingOffset1.Name || lbl.Name == CuttingOffset2.Name || lbl.Name == CuttingOffset3.Name ||
                lbl.Name == CuttingOffset4.Name || lbl.Name == CuttingOffset5.Name || lbl.Name == CuttingOffset6.Name || lbl.Name == CuttingOffset7.Name)
            {
                int paraNum = -1;
                for (int i = 0; i < CuttingOffset.Length; i++) {
                    if (CuttingOffset[i].Name == lbl.Name) {
                        paraNum = CuttingOffset[i].TabIndex;
                    }
                }
                if (CMC.Is[CMC.SpindleZOffsetPLimit] < double.Parse(lbl.Text)) {
                    MessageBox.Show("MAX VALUE OVER ! (MAX : " + CMC.Is[CMC.SpindleZOffsetPLimit].ToString() + ")");
                    if (paraNum > -1) lbl.Text = CMC.Is[paraNum].ToString();
                    else lbl.Text = CMC.Is[CMC.SpindleZOffsetPLimit].ToString();
                }
                if (-CMC.Is[CMC.SpindleZOffsetNLimit] > double.Parse(lbl.Text)) {
                    MessageBox.Show("MIN VALUE OVER ! (MIN : -" + CMC.Is[CMC.SpindleZOffsetNLimit].ToString() + ")");
                    if (paraNum > -1) lbl.Text = CMC.Is[paraNum].ToString();
                    else lbl.Text = (-CMC.Is[CMC.SpindleZOffsetPLimit]).ToString();
                }
            } // 25.0522 LEE 요청
            lbl.BackColor = Color.White;
        }

        private void swManualRunTest_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.DRY || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;

            Button btn = (Button)sender;
            int iNum = btn.TabIndex;
            string ss = btn.Text;
            string name = "";
            string[] sArr = ss.Split('\n');
            string[] mTemp;
            for (int i = 0; i < sArr.Length; i++)
            {
                mTemp = sArr[i].Split('\r');
                for (int j = 0; j < mTemp.Length; j++) { name += mTemp[j]; }
            }
            DATA_.iMANUAL.Message = "[ " + name + " ] Excute Manual Action ? ";
            if (!UTIL_.PrintMassage(DATA_.iMANUAL.Message, false, false)) return;
            DATA_.iMANUAL.Label = name;
            DATA_.iMANUAL.bBUTTON = true;
            DATA_.iMANUAL.bLABEL = false;

            switch (iNum)
            {
                case MN.Sheet2eaCheckAutoSetting:
                    DATA_.iMANUAL.double_1 = double.Parse(lbl_Sheet1ThicknessSet.Text);
                    CBit.Is[CBit.FrmTeachingView1] = false;
                    break;
                default:
                    break;
            }

            UTIL_.RunManual(iNum, DATA_.iMANUAL.Label);
            try { SUBFRM_.gManualRepeat.lbManualName.Text = name; }
            catch (Exception ex) { LogWR_.SaveLogException("FRMManual->swManual_Click", ex); }

            LogWR_.SaveLogManual(name, "MANUAL-RUN");
        }

        private void btnComPort_Click(object sender, EventArgs e)
        {
            if (TOWER.sSERIAL == null) return;
            if (!TOWER.sSERIAL.IsOpen) TOWER.PortOpen();
            else TOWER.PortClose();
        }

        private void dgvVACUUM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            grd = (DataGridView)sender;
            if (DATA_.eLoginLevel == eLogLevel.OP)
            {
                grd.ClearSelection();
                return;
            }
            if (grd.Name == "dgvANALOG_1") GET_COL_ROW(dgvANALOG_1);
            else if (grd.Name == "dgvANALOG_2") GET_COL_ROW(dgvANALOG_2);
            else if (grd.Name == "dgvANALOG_3") GET_COL_ROW(dgvANALOG_3);
            else if (grd.Name == "dgvANALOG_4") GET_COL_ROW(dgvANALOG_4);
            else if (grd.Name == "dgvWater") GET_COL_ROW(dgvWater);

            if (grd.Name == "dgvWater")
            {
                if ((mCol == 2 || mCol == 3) && mRow > 0)
                {
                    DATA_.iMANUAL.Message = grd.Rows[mRow].Cells[0].Value.ToString();
                    UTIL_.OpenKeypad_Grid(DATA_.iMANUAL.Message, ref grd, false);
                }
            }
            else
            {
                if ((mCol == 4 || mCol == 5) && mRow > 0)
                {
                    if (grd.Name == "dgvANALOG_2" && (mRow == 1 || mRow == 2 || mRow == 3 || mRow == 4))
                    {
                    }
                    else
                    {
                        DATA_.iMANUAL.Message = grd.Rows[mRow].Cells[0].Value.ToString();
                        UTIL_.OpenKeypad_Grid(DATA_.iMANUAL.Message, ref grd, false);
                    }
                }
            }

            grd.ClearSelection();
        }

        private void lbSpeed_DoubleClick(object sender, EventArgs e)
        {
            if ((int)DATA_.eLoginLevel < (int)eLogLevel.ENG) return;
            double NewVALUE = UTIL_.OpenKeypad("SPEED RATE", CMC.Is[CMC.RunRate], false);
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

                if (CMC.Is[CMC.RunRate] != dSPD) { LogWR_.SaveChangeData(CMC.Name[CMC.RunRate] + "(MC)", CMC.Is[CMC.RunRate].ToString(), dSPD.ToString()); }
                CMC.Is[CMC.RunRate] = dSPD;
                DATA_.dRunRate = CMC.Is[CMC.RunRate];
                FileWR_.WriteMCPara(CMC.RunRate, dSPD);
            }
            catch (Exception Exp)
            {
                LogWR_.SaveLogException("FRMMain->lbSpeed_DoubleClick", Exp);
                UTIL_.PrintMassage("잘못된 입력입니다!" + ETC.CrLf + "BAD INTPUT !", false, true);
            }
        }

        private void btnTestMeasure_Click(object sender, EventArgs e)
        {
            double Thickness = CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness];
            double dPercent = (Thickness * CMD.Is[CMD.LDSheetOverPitch]) / 100;
            double dOverPitch = CMD.Is[CMD.SheetPitch] + dPercent;
            if (CAI.Volt[CAI.ChkMATERIAL_2EA] >= 5.0 || CAI.Conv[CAI.ChkMATERIAL_2EA] > dOverPitch) MessageBox.Show("FAIL");
            else MessageBox.Show("SUCCESS");
        }

        private void FRMSetting_Load(object sender, EventArgs e)
        {
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;

            if (DATA_.InfoMappingLens == (int)eSelectLens.HighScale)
            {
                lbDistance8.Visible = false;
                lblDistance8.Visible = false;
                lbDistance9.Visible = false;
                lblDistance9.Visible = false;
                lbDistance10.Visible = false;
                lblDistance10.Visible = false;
                
                lbFOV2.Visible = false;
                lblFOV2.Visible = false;
                lbFOV3.Visible = false;
                lblFOV3.Visible = false;
            }

            // 이제 사용안함!! HK.PARK 25.12
            lbUse6.Visible = false;
            ChkUse6.Visible = false;
        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabControl1.SelectedIndex)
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
            string tabName = this.tabControl1.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }

        private void BEFORE_CLEAN_TABLE_CLEAN_PARA_CLICK(object sender, EventArgs e)
        {
            Label lbl = sender as Label;
            string SMGS = GBX_BEFORE_CLEAN_TABLE_CLEANNING.Text + " " + lbl.Tag.ToString();
            DEF.TenKeyOption = true;
            UTIL_.OpenKeypad_Label(SMGS, ref lbl, DEF.TenKeyOption);
        }

        private void BTN_MSDC_PARA_Click(object sender, EventArgs e)
        {
            F.MSDN.SetAction(true);
        }

        private void BTN_MITUTOYO_COM_PORT_Click(object sender, EventArgs e)
        {
            if (!MitutoyoEhController.IsOpen) {
                string port = "COM" + Convert.ToInt16(CMC.Is[CMC.MitutoyoControllerComPort]).ToString();
                MitutoyoEhController.Close();
                if (MitutoyoEhController.Open(port)) {
                    BTN_MITUTOYO_COM_PORT.BackColor = Color.Lime;
                }
            }
            else {
                BTN_MITUTOYO_COM_PORT.BackColor = Color.White;
            }
        }

        private void BTN_MITUTOYO_READ_Click(object sender, EventArgs e)
        {
            if (!MitutoyoEhController.IsOpen) return;
            MitutoyoEhController.ReadData("01");
        }
        private void btnAutoReading_Click(object sender, EventArgs e) {
            if (!MitutoyoEhController.IsOpen) {
                CBit.Is[CBit.AutoProbeReading] = false;
                return;
            }
            CBit.Is[CBit.AutoProbeReading] = !CBit.Is[CBit.AutoProbeReading];
            if (!CBit.Is[CBit.AutoProbeReading]) {
                MitutoyoEhController._isWaitingResponse = false; // 자동 읽기 중지 시 응답 대기 플래그 초기화
                BTN_MITUTOYO_READ.Enabled = true;
            }
            else BTN_MITUTOYO_READ.Enabled = false;
        }
        private void btnZero_Click(object sedner, EventArgs e) {
            if (!MitutoyoEhController.IsOpen) return;
            MitutoyoEhController.SetZero("00"); // CR00전송
        }

        private void btnLamp_Click(object sender, EventArgs e)
        {
            if (!TOWER.sSERIAL.IsOpen)
            {
                MessageBox.Show("COM PORT NOT OPEN !");
                return;
            }
            Button btn = (Button)sender;
            if (btn.Name == "btnLampOn") TOWER.Send_LedON();
            else TOWER.Send_LedOFF();
        }
    }
}