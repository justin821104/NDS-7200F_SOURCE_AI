using HalconDotNet;
using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.RESOURCE;
using NDS_7200E.SEQ;
using NDS_7200E.SYSTEM;
using NDS_7200E.VISION;
using Object;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace NDS_7200E.FORMS
{
    public partial class FRMOperator : Form
    {
        public delegate void delEventChart(double XPoint, double YPoint, int Mode);

        //이미지 트레인 테스트
        public int nTestImageCnt = 0;
        public bool nTestImage = false;
        public string[] nTestImageFile;
        public bool nTestFind = false;

        public bool PreAlignOffsetView = false;

        //DataGridView grd;
        Button btn;
        Label lb;
        ComboBox Cbx;
        readonly Label[] Warpage;
        readonly RadioButton[] OptionFreeAlign;

        public string sMappingLCamView = "MappingCaml";
        public string sMappingCamView = "MappingCam";
        public string sSpindle1CamView = "Spindle1Cam";
        public string sSpindle2CamView = "Spindle2Cam";

        private dxy dHairlineRefPos = new dxy();
        bool bTeaching = false;

        int iValue = 0;
        double dValue = 0;
        double[] dArrValue = new double[4];

        public int[] iBufferScore = new int[5];
        public int[] iBufferMode = new int[5];
        public int[] iBufferLight = new int[18];

        public int iBufferCenterOffsetScore = 50;
        public int[] iBufferCenterOffsetLight = new int[18];
        public int iBufferCenterOffsetMode = 0;

        public int iBufferMarkInspectionMode = 0;
        public int iBufferMarkInspectionMode_Ch2 = 0;

        int iBufferCh = 0;

        string[] mStr_SET_CUTTING = { "FUNCTION NAME", "SPINDLE SPEED (rpm)", "CUTTING COUNT (ea)", "DICING CUTTING X AXIS SPEED (mm/sec)", "BLADE EXPOSURE (mm)", "BLADE WIDTH (Cnt/M)", "CONTACT CYCLE", "BLADE HEIGHT (mm)" };
        string[] mStr_SET_CUTTING_KOR = { "FUNCTION NAME", "스핀들 속도 (rpm)", "컷팅 수량 (ea)", "다이싱 컷팅 X 가공 속도 (mm/sec)", "블레이드 익스포져 (mm)", "BLADE WIDTH (Cnt/M)", "콘텍 사이클", "블레이드 높이 (mm)" };
        Color[] mColor_SET_CUTTING = { Color.PowderBlue, Color.LawnGreen, Color.LawnGreen, Color.LawnGreen, Color.LightPink, Color.LightPink, Color.LightPink, Color.LawnGreen };

        int SelectCam;
        double InfoSPY = 0;
        double InfoSPZ = 0;
        double InfoSTX = 0;
        double InfoSTTh = 0;

        int mtCurX = 0;
        int mtCurY = 0;
        int mtCurZ = 0;
        int mtCurTh = 0;

        double dPosCX = 0;
        double dPosCY = 0;
        int[] StageXPosNum = { CM.pMappingCam_StageCenter, CM.pSpindle1Cam_StageCenter, CM.pSpindle2Cam_StageCenter };
        int[] CamYPosNum = { CM.pStage1_Center, CM.pStage2_Center };

        int iOldNumStage = -1;
        int iOldNumCam = -1;

        bool bChangeTeaching;
        bool bVisionView;

        int CalY = 0;
        int Get1DAxis = 0;
        Series sVisionOK;
        Series sVisionNG;

        int i1DState = 0;

        string sInfoAxisStates = "";

        public double dHairline_X = 0;
        public double dHairline_Y = 0;

        int iSelectHairLineSpindle = 0;
        
        int LowPointX       = 0;    // reset stage x축
        double dLowPointX   = 0;    // reset x축 현재 위치
        double dLowPointY   = 0;    // reset y축 현재 위치
        double dLowPointZ   = 0;    // reset z축 현재 위치

        int CurJogAxis = -1;

        bool iRetryHairLine1 = false;
        bool iRetryHairLine2 = false;

        double dMappingCamSt1Sp1_Standard = 0;
        double dMappingCamSt1Sp2_Standard = 0;
        double dMappingCamSt2Sp1_Standard = 0;
        double dMappingCamSt2Sp2_Standard = 0;

        public bool bVIEW = false;
        public int nJogMode = (int)eJogMode.Pitch;

        public HWindowControl hWindowDisplayKerf;

        public FRMOperator()
        {
            InitializeComponent();

            Warpage = new Label[] { lblWarpage2, lblWarpage3 };
            for (int i = 0; i < Warpage.Length; i++) {
                Warpage[i].TabIndex = CMC.OpWarpage[i];
            }

            lblLowPointX1.TabIndex = CMC.MappingHighLowScaleCamDistanceX;
            lblLowPointY1.TabIndex = CMC.MappingHighLowScaleCamDistanceY;
            lblLowPointZ1.TabIndex = CMC.MappingHighLowScaleCamDistanceZ;

            btnMAPPINGCAM_AIRBLOW.TabIndex = MN.MappingCamAirBlow;
            btnMAPPINGCAM_AIRBLOW2.TabIndex = MN.MappingCamAirBlow;

            btnStageCenterPos.TabIndex = MN.MoveStageCenter;
            btnMoveFirstMarkPos.TabIndex = MN.MoveMarkPosition;
            btnMoveSecondMarkPos.TabIndex = MN.MoveMarkPosition;
            btnMoveLowcamera.TabIndex = MN.MoveMappingCamView;
            btnMoveHighcamera.TabIndex = MN.MoveMappingCamView;

            btnMappingStandardPosition.TabIndex = MN.CamZFocus;
            btnSpindle1StandardPosition.TabIndex = MN.CamZFocus;
            btnSpindle2StandardPosition.TabIndex = MN.CamZFocus;

            btnMappingLAutoFocus.TabIndex = MN.CamZAutoFocus;
            btnMappingAutoFocus.TabIndex = MN.CamZAutoFocus;
            btnSpindle1AutoFocus.TabIndex = MN.CamZAutoFocus;
            btnSpindle2AutoFocus.TabIndex = MN.CamZAutoFocus;

            btnMappingCamShuterOpen.TabIndex = MN.MappingCamDoorOpen;

            btnLDULDPosition.TabIndex = MN.StageLoadingUnloadngPos;
            btnStage1Vac.TabIndex = MN.Stage1_Vac;
            btnStage2Vac.TabIndex = MN.Stage2_Vac;

            btnMoveStageCenterPos.TabIndex = MN.StageCenter;

            btnMappingCamFirstMarkCenter.TabIndex = MN.AlignMarkCenter;
            btnMappingCamSecondMarkCenter.TabIndex = MN.AlignMarkCenter;
            btnGoMappingLMkPos0.TabIndex = MN.AlignMarkCenter;
            btnGoMappingMkPos0.TabIndex = MN.AlignMarkCenter;
            btnGoCenterOffsetMkPos0.TabIndex = MN.AlignMarkCenter;
            btnSP1VisionGoReq.TabIndex = MN.AlignMarkCenter;
            btnSP2Vision_GoReg.TabIndex = MN.AlignMarkCenter;

            btnThetaStartPos.TabIndex = MN.MoveAlingPoint;
            btnThetaEndPos.TabIndex = MN.MoveAlingPoint;
            btnThetaTest.TabIndex = MN.RunAngleAlign;

            btnHairLineCutting.TabIndex = MN.HairLineCutting;
            btnMappingCamAirblow.TabIndex = MN.MappingCamAirBlow;
            btnMappingCamCheckPoint.TabIndex = MN.MoveMappingCamCheckPoint;

            btnPreAlignTest.TabIndex = MN.SheetPickUpPreAlignPlace;
            btnMappingCamAlignCycleRun.TabIndex = MN.MappingCamCuttingAlign;
            btnStageCycleRun.TabIndex = MN.RunSawing;

            btnMappingCamMarkView.TabIndex = MN.MappingCamMarkView;
            btnSPCamMarkView.TabIndex = MN.SpindleCamMarkView;

            btnSP1Move.TabIndex = MN.SpindleCamLineView;
            btnSP2Move.TabIndex = MN.SpindleCamLineView;
            btnMappingcamera.TabIndex = MN.MappingCamCuttingLineView;

            BTN_MAPPING_CAM_CURRENT_DICING_LINE.TabIndex = MN.CurMappingCamCuttingLine;
            BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.TabIndex = MN.CurSp1CamCuttingLine;
            BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.TabIndex = MN.CurSp2CamCuttingLine;

            btnLaserSensorCenter.TabIndex       = MN.RunLaser0PointPos;
            btnWarpageSensorCenter.TabIndex     = MN.RunWarpageSensorCenter;
            btnWarpageSensorCenter1.TabIndex    = MN.RunWarpageSensorCenter1;

            btnStageCycleRun.TabIndex = MN.RunSawing;

            btnMappingLAutoCalibration.TabIndex = MN.AutoCamCal;
            btnMappingAutoCalibation.TabIndex = MN.AutoCamCal;
            btnSpindle1AutoCalibration.TabIndex = MN.AutoCamCal;
            btnSpindle2AutoCalibration.TabIndex = MN.AutoCamCal;
            btPreAlignAutoCalibration.TabIndex = MN.AutoCamCal;

            cbxSelectStage.SelectedIndex = 0;
            cbxSelectCAM.SelectedIndex = 0;

            lbInfoAxisStates.Text = "";
            lbInfoVisionStates.Text = "";

            btnMovePreAlignFind1Pos.TabIndex = MN.LDPkrPreAlignTrainPos;
            btnMovePreAlignFind2Pos.TabIndex = MN.LDPkrPreAlignTrainPos;
            btnTestPreAlign.TabIndex = MN.PreAlignTest;

            btn1DStartPosition.TabIndex = MN.Run1DCal;
            btn1DStartRun.TabIndex = MN.Run1DCal;

            btnMovePreAlignCenterPos.TabIndex = MN.LDPkrPreeAlign;

            LB_KERF_MEASURE_Z_POS.TabIndex = CMD.KerfMeasureSt1_ZPos;
            btnKerfCheck1.TabIndex = MN.ManualKerfMeasurement;

            lblKerfMeasureHeight.TabIndex = CMD.KerfMeasureHeight;
            lblKerfMeasureWidth.TabIndex = CMD.KerfMeasureWidth;
            lblKerfSamplingStep.TabIndex = CMD.KerfMeasureSamplingStep;
            lblKerfMeasureThreshold.TabIndex = CMD.KerfMeasureThreshold;
            lblKerfChippingTolMin.TabIndex = CMD.KerfToleranceMin;
            lblKerfChippingTolMax.TabIndex = CMD.KerfToleranceMax;
            lblKerfMeasureSmoothing.TabIndex = CMD.KerfMeasureSmoothing;
            chkUseImageFiltering.TabIndex = CMC.KerfMeasureFiltering;
            lblKerfMinMaxAvePesent.TabIndex = CMD.KerfMinMaxAvePesent;

            OptionFreeAlign = new RadioButton[] { RBPreAlignNcc, RBPreAlignEdageFind };
            RBPreAlignNcc.TabIndex = CMC.OptionPreAlignFind;
            RBPreAlignEdageFind.TabIndex = CMC.OptionPreAlignFind;
            CHK_BLOB.TabIndex = CMC.EdageFindBlob;

#if _TEKNIX
            lbMappingLKerfMkLight0.Visible  = false;
            nuMappingLKerfMkLight0.Visible  = false;
            lbMappingLMkSLight0.Visible     = false;
            nuMappingLMkSLight0.Visible     = false;
            lbMappingLKerfMkSLight0.Visible = false;
            nuMappingLKerfMkSLight0.Visible = false;

            lbMappingKerfMkLight0.Visible   = false;
            nuMappingKerfMkLight0.Visible   = false;
            lbMappingCamSLight.Visible      = false;
            nuMappingMkSLight0.Visible      = false;
            lbMappingCamKerfSLight.Visible  = false;
            nuMappingKerfMkSLight0.Visible  = false;
#else
            lbMappingLMkSLight0.Visible = true;
            nuMappingLMkSLight0.Visible = true;

            lbMappingKerfMkLight0.Visible = true;
            nuMappingKerfMkLight0.Visible = true;
            lbMappingCamSLight.Visible = true;
            nuMappingMkSLight0.Visible = true;
            lbMappingCamKerfSLight.Visible = true;
            nuMappingKerfMkSLight0.Visible = true;
#endif


            btn2DCalibration.Visible = false;   // 잠시 보류 추후 이여서 작업 진행 예정 HK.PARK
        }

        public void SetTextLanguage() {
            swStop.Text = Str.STOP;
            lblSPINDLE_DOOR_OC.Text = Str.SPINDLE_DOOR;
            lblDOOR_OC.Text = Str.FRAME_DOOR;
            btnMachineLamp.Text = Str.LIGHT;

            btnLDULDPosition.Text = Str.STAGE_LDULDPosition;
            btnStage1Vac.Text = Str.Stage1Vac;
            btnStage2Vac.Text = Str.Stage2Vac;
            btnSaveImage.Text = Str.btnSaveImage;
            
            btnOpeiotn_0.Text = Str.btnOpeiotn_0;
            btnOpeiotn_1.Text = Str.btnOpeiotn_1;
            btnOpeiotn_2.Text = Str.btnOpeiotn_2;
            btnOpeiotn_3.Text = Str.btnOpeiotn_3;

            btnMarkROI.Text = Str.MASK;
            btnMaskImageFilterApply.Text = Str.APPLY;
            btnMaskSave.Text = Str.SAVE;
            btnMaskClose.Text = Str.swCLOSE;

            btnStageCenterPos.Text = Str.btnStageCenterPos;
            btnMappingCamFirstMarkCenter.Text = Str.btnMappingCamMarkCenter;
            btnMappingCamMarkFirstPos_Set.Text = Str.btnMappingCamMarkPos_Set;
            btnMappingCamSecondMarkCenter.Text = Str.btnMappingCamMarkCenter;
            btnMappingCamMarkSecondPos_Set.Text = Str.btnMappingCamMarkPos_Set;
            btnMoveFirstMarkPos.Text = Str.btnMoveFirstMarkPos;
            btnMoveSecondMarkPos.Text = Str.btnMoveSecondMarkPos;

            btnSave_Warpage.Text = Str.SAVE;
            btnVision1D.Text = Str.btnVision1D;
            gbxStageThTestStart.Text = Str.gbxStageThTestStart;

            btnMappingLSchRoiAtch0.Text = Str.SEARCH_ROI;
            btnMappingLMkRoiAtch0.Text = Str.TRAIN_ROI;
            btnMappingLMkRoiReg0.Text = Str.TRAIN;
            btnMappingLmaskMkRoiReg0.Text = Str.MASK;
            btnGoMappingLMkPos0.Text = Str.GO_REG;
            btnFindMappingLMk0.Text = Str.FIND;
            lbMappingLCamScore.Text = Str.SCORE;
            lbMappingLCamCenterLight.Text = Str.CENTER_LIGHT;
            lbMappingLMkSLight0.Text = Str.SIDE_LIGHT;
            lbMappingLCamMatchingMode.Text = Str.MATCHING_MODE;
            lbMappingLCamSearchWidth.Text = Str.SEARCH_WIDTH;
            lbMappingLCamSearchHeight.Text = Str.SEARCH_HEIGHT;
            lbMappingLCamMarkWidth.Text = Str.MARK_WIDTH;
            lbMappingLCamMarkHeight.Text = Str.MARK_HEIGHT;

            btnMappingSchRoiAtch0.Text = Str.SEARCH_ROI;
            btnMappingMkRoiAtch0.Text = Str.TRAIN_ROI;
            btnMappingMkRoiReg0.Text = Str.TRAIN;
            btnMappingmaskMkRoiReg0.Text = Str.MASK;
            btnGoMappingMkPos0.Text = Str.GO_REG;
            btnFindMappingMk0.Text = Str.FIND;
            btnMappingKerfCheckRoiAtch0.Text = Str.KERF_SEARCH_ROI;
            lbMappingCamScore.Text = Str.SCORE;
            lbMappingCamCenterL.Text = Str.CENTER_LIGHT;
            lbMappingCamSLight.Text = Str.SIDE_LIGHT;
            lbMappingKerfMkLight0.Text = Str.KERF_L_LIGHT;
            lbMappingCamKerfSLight.Text = Str.KERF_R_LIGHT;
            CHK_MAPPING_KERF_LIGHT.Text = Str.CHECK_KERF_LIGHT;
            lbMappingCamMatchingMode.Text = Str.MATCHING_MODE;
            lbMappingCamSearchWidth.Text = Str.SEARCH_WIDTH_HEIGHT;
            lbMappingCamMarkWidth.Text = Str.MARK_WIDTH_HEIGHT;
            lbKerfCheckWidth.Text = Str.KERF_WIDTH_HEIGHT;

            btnCenterOffsetSchRoiAtch0.Text = Str.SEARCH_ROI;
            btnCenterOffsetMkRoiAtch0.Text = Str.TRAIN_ROI;
            btnCenterOffsetMkRoiReg0.Text = Str.TRAIN;
            btnCenterOffsetMaskMkRoiReg0.Text = Str.MASK;
            btnGoCenterOffsetMkPos0.Text = Str.GO_REG;
            btnFindCenterOffsetMk0.Text = Str.FIND;
            lbCenterOffsetScore.Text = Str.SCORE;
            lbCenterOffsetCenterL.Text = Str.CENTER_LIGHT;
            lbCenterOffsetSLight.Text = Str.SIDE_LIGHT;
            lbCenterOffsetMatchingMode.Text = Str.MATCHING_MODE;
            lbCenterOffsetSearchWidth.Text = Str.SEARCH_WIDTH_HEIGHT;
            lbCenterOffsetMarkWidth.Text = Str.MARK_WIDTH_HEIGHT;

            btnSpindle1SchRoiAtch0.Text = Str.SEARCH_ROI;
            btnSpindle1MkRoiAtch0.Text = Str.TRAIN_ROI;
            btnSpindle1MkRoiReg0.Text = Str.TRAIN;
            btnSpindle1maskMkRoiReg0.Text = Str.MASK;
            btnSP1VisionGoReq.Text = Str.GO_REG;
            btnFindSpindle1Mk0.Text = Str.FIND;
            lbSp1CamScore.Text = Str.SCORE;
            lblSP1SLighting.Text = Str.SIDE_LIGHT;
            lblSP1CLighting.Text = Str.CENTER_LIGHT;
            lblSP1MatchingMode.Text = Str.MATCHING_MODE;
            lbSp1CamWidth.Text = Str.SEARCH_WIDTH;
            lbSp1CamHeight.Text = Str.SEARCH_HEIGHT;
            lblSP1RefRectWidth.Text = Str.MARK_WIDTH;
            lblSP1RectHeight.Text = Str.MARK_HEIGHT;

            btnSpindle2SchRoiAtch0.Text = Str.SEARCH_ROI;
            btnSpindle2MkRoiAtch0.Text = Str.TRAIN_ROI;
            btnSpindle2MkRoiReg0.Text = Str.TRAIN;
            btnSpindle2maskMkRoiReg0.Text = Str.MASK;
            btnSP2Vision_GoReg.Text = Str.GO_REG;
            btnFindSpindle2Mk0.Text = Str.FIND;
            lbSp2CamScore.Text = Str.SCORE;
            lbSp2CamSideL.Text = Str.SIDE_LIGHT;
            lbSp2CamCenterL.Text = Str.CENTER_LIGHT;
            lbSp2MatchingMode.Text = Str.MATCHING_MODE;
            lbSp2SearchWidth.Text = Str.SEARCH_WIDTH;
            lbSp2SearchHeight.Text = Str.SEARCH_HEIGHT;
            lbSp2MarkWidth.Text = Str.MARK_WIDTH;
            lbSp2MarkHeight.Text = Str.MARK_HEIGHT;

            btnMovePreAlignFind1Pos.Text = Str.btnMovePreAlignFind1Pos;
            btnMovePreAlignFind2Pos.Text = Str.btnMovePreAlignFind2Pos;

            btnPreAlignSchRoiAtch0.Text = Str.SEARCH_ROI;
            btnPreAlignMkRoiAtch0.Text = Str.TRAIN_ROI;
            btnPrealignMkRoiReg0.Text = Str.btnPrealignMkRoiReg0;
            btnPrealignMkRoiReg1.Text = Str.btnPrealignMkRoiReg1;
            btnFindPreAlingMk0.Text = Str.btnFindPreAlingMk0;
            btnFindPreAlingMk1.Text = Str.btnFindPreAlingMk1;
            lbPreAlignScore.Text = Str.SCORE;
            lbPreAlignLightL.Text = Str.LEFT_LIGHT;
            lbPreAlignLightR.Text = Str.RIGHT_LIGTH;

            gCamera.Text = Str.CAMERA;
            rbnMappingCam.Text = Str.MAPPING;
            rbnSpindle1Cam.Text = Str.SPINDLE1;
            rbnSpindle2Cam.Text = Str.SPINDLE2;
            btnMoveStageCenterPos.Text = Str.btnMoveStageCenterPos;
            btnSetCamStageCenterPos.Text = Str.btnSetCamStageCenterPos;
            
            btnThetaStart_Set.Text = Str.btnThetaStart_Set;
            btnThetaEnd_Set.Text = Str.btnThetaEnd_Set;
            btnThetaStartPos.Text = Str.btnThetaStartPos;
            btnThetaEndPos.Text = Str.btnThetaEndPos;
            btnThetaTest.Text = Str.btnThetaTest;

            swClose.Text = Str.swCLOSE;
            btn1DStartPosition.Text = Str.btn1DStartPosition;
            btn1DStartRun.Text = Str.btn1DStartRun;
            btn1DStartStop.Text = Str.btn1DStartStop;
            btn1DAxisStop.Text = Str.btn1DAxisStop;

            btnMappingLAutoFocus.Text = Str.AUTO_FOCUS;
            btnMAPPINGCAM_AIRBLOW2.Text = Str.CAM_AIRBLOW;
            btnMappingLAutoCalibration.Text = Str.CALIBRATION;
            btnMappingLCamPara_SAVE.Text = Str.SAVE;

            btnMappingAutoFocus.Text = Str.AUTO_FOCUS;
            btnMappingStandardPosition.Text = Str.STANDARD_FOCUS;
            btnMAPPINGCAM_AIRBLOW.Text = Str.CAM_AIRBLOW;
            btnMappingAutoCalibation.Text = Str.CALIBRATION;
            btnMappingCamPara_SAVE.Text = Str.SAVE;

            btnSpindle1AutoFocus.Text = Str.AUTO_FOCUS;
            btnSpindle1StandardPosition.Text = Str.STANDARD_FOCUS;
            btnSpindle1AutoCalibration.Text = Str.CALIBRATION;
            btnSpindle1CamPara_SAVE.Text = Str.SAVE;

            btnSpindle2AutoFocus.Text = Str.AUTO_FOCUS;
            btnSpindle2StandardPosition.Text = Str.STANDARD_FOCUS;
            btnSpindle2AutoCalibration.Text = Str.CALIBRATION;
            btnSpindle2CamPara_SAVE.Text = Str.SAVE;

            btnPreAlignLive.Text = Str.CAM_LIVE;
            btnTestPreAlign.Text = Str.PRE_ALIGN;
            btPreAlignAutoCalibration.Text = Str.CALIBRATION;
            btnPreAlignCamPara_SAVE.Text = Str.SAVE;

            GBX_SPEED.Text = Str.SPEED;
            rbtnHigh.Text = Str.rbnJogSpd_High;
            rbtnMid.Text = Str.rbnJogSpd_Middle;
            rbtnShow.Text = Str.rbnJogSpd_Low;

            btnPreAlignTest.Text = Str.btnPreAlignTest;
            btnMappingCamAlignCycleRun.Text = Str.btnMappingCamAlignCycleRun;
            btnStageCycleRun.Text = Str.btnStageCycleRun;
            btnManualJob.Text = Str.JOB_CENCEL;

            lbMappingCamSlitSensorDistanceX.Text = Str.lbMappingCamSlitSensorDistanceX;
            lbMappingCamSlitSensorDistanceY.Text = Str.lbMappingCamSlitSensorDistanceY;

            btnWarpageSensorCenter1.Text = Str.btnWarpageSensorCenter1;
            btnWarpageSensorCenter.Text = Str.btnWarpageSensorCenter;

            lbSelectCam.Text = Str.lbSelectCam;
            lbSelectStage.Text = Str.gbxSelectStage;
            lbPITCH.Text = Str.PITCH;
            lbMARKCNT.Text = Str.lbMARKCNT;

            lb1DStartX.Text = Str.lb1DStartX;
            lb1DStartY.Text = Str.lb1DStartY;
            lb1DStartZ.Text = Str.lb1DStartZ;
            lb1DStartT.Text = Str.lb1DStartT;

            lb1DCalibrationDataHGraph.Text = Str.lb1DCalibrationDataHGraph;
            lb1DCalibrationDatView.Text = Str.lb1DCalibrationDatView;

            gbxSetBladeTeaching.Text = Str.gbxSetBladeTeaching;
            lbBLADE_CUT_HEIGHT.Text = Str.lbBLADE_CUT_HEIGHT;
            lbDicingCuttingXDirWidth.Text = Str.lbDicingCuttingXDirWidth;
            lbDicingSpeed.Text = Str.lbDicingSpeed;
            lbHirlineCutSpindleRPM.Text = Str.lbHirlineCutSpindleRPM;

            gbxSpindle1CamPitch.Text = Str.gbxSpindle1CamPitch;
            gbxSpindle2CamPitch.Text = Str.gbxSpindle2CamPitch;

            btnSetSpindle1AndCamPitch.Text = Str.HIRLINE_CORRECTION;
            btnSetSpindle2AndCamPitch.Text = Str.HIRLINE_CORRECTION;

            lblHairLineWidth.Text = Str.lblHairLineWidth;
            editSelectHairLineWidth.Text = Str.editSelectHairLineWidth;

            btnMappingCameraSave.Text = Str.SAVE;
            btnMappingCameraReset.Text = Str.btnMappingCameraReset;

            gbxSelectDicingSpindle.Text = Str.SPINDLE;
            btnHairLineCutting.Text = Str.btnHairLineCutting;

            btnSPCamMarkView.Text = Str.btnSPCamMarkView;
            btnMappingCamMarkView.Text = Str.btnMappingCamMarkView;
            btnMappingCamCheckPoint.Text = Str.btnMappingCamCheckPoint;
            btnMappingCamAirblow.Text = Str.btnMappingCamAirblow;

            BTN_MAPPING_CAM_CURRENT_DICING_LINE.Text = Str.BTN_MAPPING_CAM_CURRENT_DICING_LINE;
            BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Text = Str.BTN_SPINDLE1_CAM_CURRENT_DICING_LINE;
            BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Text = Str.BTN_SPINDLE2_CAM_CURRENT_DICING_LINE;
            btnKerfCheck.Text = Str.btnKerfCheck;

            btnDressingMode.Text = Str.btnDressingMode;
            btnKerfCheck1.Text = Str.btnKerfCheck1;
            btnSP1Move.Text = Str.btnSP1Move;
            btnMappingcamera.Text = Str.btnMappingcamera;
            btnSP2Move.Text = Str.btnSP2Move;
            lbKerfMeasurePitchX.Text = Str.lbKerfMeasurePitchX;
        }

        public void CurMT() {
            if (SelectCam == (int)eCAM.Mapping || SelectCam == (int)eCAM.MappingLow) {
                mtCurY = CM.AlignY;
                mtCurZ = CM.AlignZ;
            }
            else if (SelectCam == (int)eCAM.Spindle1) {
                mtCurY = CM.SpindleY1;
                mtCurZ = CM.SpindleZ1;
            }
            else if (SelectCam == (int)eCAM.Spindle2) {
                mtCurY = CM.SpindleY2;
                mtCurZ = CM.SpindleZ2;
            }
            mtCurX  = DICING_.curStage == (int)eTable.Stage1 ? CM.TableX1 : CM.TableX2;
            mtCurTh = DICING_.curStage == (int)eTable.Stage1 ? CM.TableT1 : CM.TableT2;
        } //현재 모터 정보

        #region "OP SWITCH"
        private void Stop_MouseDown(object sender, MouseEventArgs e)
        {
            CDI.Is[CDI.VtStop] = true;
            CInt.Is[CInt.OffNumber] = CDI.VtStop;
            F.Auto.tmrOffStopBit.Enabled = true;

            CBit.Check(CBit.DisAutoComplate);
            CBit.Check(CBit.DisBladeLife);
            if (DATA_.eMCStatus == eMachineStatus.USERSTOP || DATA_.eMCStatus == eMachineStatus.ERRSTOP || DATA_.eMCStatus == eMachineStatus.READYSTOP) TOWER.Send_IDLE();
            if (DATA_.eMCStatus == eMachineStatus.WAITRUN || DATA_.eMCStatus == eMachineStatus.USERSTOP || DATA_.eMCStatus == eMachineStatus.READYSTOP)
            {
                if (CMES.bConnected) CBit.Is[CBit.GemStopView] = true; //F.GEMStop.INI();
            }
        }
        private void Stop_MouseUp(object sender, MouseEventArgs e) { CDI.Is[CDI.VtStop] = false; }

        void RESET_SCREEN()
        {
            for (int i = 0; i < 6; i++)
            {
                if (Controls.Find("btnOpeiotn_" + i.ToString(), true).FirstOrDefault() is Button nBtn) nBtn.ForeColor = Color.White;
            }
        }
        void SCREEN_VIEW(int nPage)
        {
            RESET_SCREEN();
            if (Controls.Find("btnOpeiotn_" + nPage.ToString(), true).FirstOrDefault() is Button nBtn) nBtn.ForeColor = Color.Lime;
            tclOption.SelectedIndex = nPage;
        }
        private void Option_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            DEF.OperatorPage = int.Parse(btn.Tag.ToString());
            SCREEN_VIEW(DEF.OperatorPage);

            CStr.Is[CStr.OPVisionDisplyMoveInfo] = "";
        }
        #endregion "OP SWITCH"

        public void FRMOperator_View() {
            lblSpindle1AndCamPitch_Y.Text = CMC.Is[CMC.StageSp1CamCutLineDistanceY[DICING_.curStage]].ToString();
            lblSpindle2AndCamPitch_Y.Text = CMC.Is[CMC.StageSp2CamCutLineDistanceY[DICING_.curStage]].ToString();

            //SET DICING
            lblSetBladeCutDepth.Text = CMC.Is[CMC.HairLineCutDepth].ToString();
            lblSetBladeDicingCuttingX_Pitch.Text = CMC.Is[CMC.HairLineCutXPitch].ToString();
            lblSetBladeDicingCuttingX_Speed.Text = CMC.Is[CMC.HairLineCutXSpeed].ToString();
            lblSetBladeSpindleSpeed.Text = "0";

            //SET KERF DATA
            lblKerfMeasureHeight.Text = CMD.Is[CMD.KerfMeasureHeight].ToString();
            lblKerfMeasureWidth.Text = CMD.Is[CMD.KerfMeasureWidth].ToString();
            lblKerfSamplingStep.Text = CMD.Is[CMD.KerfMeasureSamplingStep].ToString();
            lblKerfMeasureThreshold.Text = CMD.Is[CMD.KerfMeasureThreshold].ToString();
            lblKerfChippingTolMin.Text = CMD.Is[CMD.KerfToleranceMin].ToString();
            lblKerfChippingTolMax.Text = CMD.Is[CMD.KerfToleranceMax].ToString();
            lblKerfMeasureSmoothing.Text = CMD.Is[CMD.KerfMeasureSmoothing].ToString();
            chkUseImageFiltering.Checked = CMC.Is[CMC.KerfMeasureFiltering] == 1 ? true : false;
            lblKerfMinMaxAvePesent.Text = CMD.Is[CMD.KerfMinMaxAvePesent].ToString();
            LB_KERF_MEASURE_Z_POS.Text = CMD.Is[CMD.KerfMeasureZPos[DICING_.curStage]].ToString();
        }

        public void ReadPara() {
            lblLowPointX1.Text = CMC.Is[CMC.MappingHighLowScaleCamDistanceX].ToString();
            lblLowPointY1.Text = CMC.Is[CMC.MappingHighLowScaleCamDistanceY].ToString();
            lblLowPointZ1.Text = CMC.Is[CMC.MappingHighLowScaleCamDistanceZ].ToString();

        }

        public void READ_WARPAGE() {
            for (int i = 0; i < Warpage.Length; i++) {
                Warpage[i].Text = CMC.Is[CMC.OpWarpage[i]].ToString();
            }
        }

        private void HairLine_View(double dWidth) { VISION_.SetHairline_Change(dWidth); }

        private void LBL_MCPara_Click(object sender, EventArgs e) {
            Label lbl = (Label)sender;
            string msg = CMC.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, true);
            lbl.BackColor = Color.White;
        }
        private void LBL_MDLPara_Click(object sender, EventArgs e) {
            Label lbl = (Label)sender;
            string msg = CMD.Name[lbl.TabIndex];
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, true);
            lbl.BackColor = Color.White;
        }

        private void Save_Click(object sender, EventArgs e) {
            btn = (Button)sender;
            if (btn.Name == "btnSave_Warpage") {
                for (int i = 0; i < Warpage.Length; i++) {
                    FileWR_.WriteMCPara(Warpage[i].TabIndex, double.Parse(Warpage[i].Text));
                }
                MessageBox.Show("Save warpage check data !");
            }
        }

        public void INI() {
            pCAM5.Visible = DATA_.InfoMappingLens == (int)eSelectLens.HighScale ? false : true;

            if (DEF.OperatorPage < 0) Option_Click(btnOpeiotn_0, EventArgs.Empty);
            GetPreAlginOffsetTabIndex();
            CStr.Is[CStr.WarpageMeasure] = "";
            btnJogMode.TabIndex = nJogMode;
            btnJogMode.Text = nJogMode == (int)eJogMode.Pitch ? "PITCH" : "JOG";
            OptionData_View();
            FRMOperator_View();
            ReadPara();
            READ_WARPAGE();
            btnSetSpindle1AndCamPitch.Enabled = false;
            btnSetSpindle2AndCamPitch.Enabled = false;
            lbl1DPitch.Text = CMC.Is[CMC.Cal1DMarkPitch].ToString();
            lbl1DMarkCount.Text = CMC.Is[CMC.Cal1DMarkCount].ToString();

            lCalSpeedX.Text = CMC.Is[CMC.CalSpeedX].ToString();
            lCalSpeedY.Text = CMC.Is[CMC.CalSpeedY].ToString();
            lCalSpeedZ.Text = CMC.Is[CMC.CalSpeedZ].ToString();
            lCalFindDelay.Text = CMC.Is[CMC.CalFindDelay].ToString();

            bChangeTeaching = true;
            bVIEW = true;
            Visible = true;
            tmrOperator.Enabled = true;
            tmrVision.Enabled = true;
            CDbl.Is[CDbl.Sp1HairLineWidth] = BLADE_.Data[(int)eSpindle.Sp1].Thickness;
            CDbl.Is[CDbl.Sp2HairLineWidth] = BLADE_.Data[(int)eSpindle.Sp2].Thickness;
            VisionWindows();
            cbKerfMeasureMethod.SelectedIndex = (int)CMD.Is[CMD.KerfMeasureMethod] > cbKerfMeasureMethod.Items.Count ? 2 : (int)CMD.Is[CMD.KerfMeasureMethod];

            if ((CBit.Is[CBit.St1DicingRunning] || CBit.Is[CBit.St1DicingStart]) && DATA_.eMCStatus != eMachineStatus.AUTO) {
                DICING_.curStage = (int)eTable.Stage1;
                DICING_.curCh = CInt.Is[CInt.CurCh1];
            }
            else if ((CBit.Is[CBit.St2DicingRunning] || CBit.Is[CBit.St2DicingStart]) && DATA_.eMCStatus != eMachineStatus.AUTO) {
                DICING_.curStage = (int)eTable.Stage2;
                DICING_.curCh = CInt.Is[CInt.CurCh2];
            }
            else if (DATA_.eMCStatus == eMachineStatus.AUTO && CW.ConfirmUser[CW.RunningMassage].useable) {
                if (CBit.Is[CBit.Stage1MappingRun]) DICING_.curStage = (int)eTable.Stage1;
                else if (CBit.Is[CBit.Stage2MappingRun]) DICING_.curStage = (int)eTable.Stage2;
            }
            LB_KERF_MEASURE_Z_POS.TabIndex = CMD.KerfMeasureZPos[DICING_.curStage];
            label55.Text = DATA_.MCLanguage == (int)eLanguage.Korea ? "- 테이블" + (DICING_.curStage + 1).ToString() + " 커프측정 Z축 위치" : "- ST" + (DICING_.curStage + 1).ToString() + " KERF MEASURE Z POS";
            LB_KERF_MEASURE_X_PITCH.Text = DICING_.Saw[DICING_.curCh].KerfLineViewPitch.ToString();

            btnMappingLAutoCalibration.Visible = DATA_.eLoginLevel > eLogLevel.ENG ? true : false;
            btnMappingAutoCalibation.Visible = DATA_.eLoginLevel > eLogLevel.ENG ? true : false;
            btnSpindle1AutoCalibration.Visible = DATA_.eLoginLevel > eLogLevel.ENG ? true : false;
            btnSpindle2AutoCalibration.Visible = DATA_.eLoginLevel > eLogLevel.ENG ? true : false;
            btPreAlignAutoCalibration.Visible = DATA_.eLoginLevel > eLogLevel.ENG ? true : false;
            btnCamIni.Visible = DATA_.eLoginLevel > eLogLevel.ENG ? true : false;

            CBX_UseAI.Visible = CMC.Is[CMC.UseAI] == (int)eUSE.Use ? true : false;
            BTN_AIEngine_Grab.Visible = CMC.Is[CMC.UseAI] == (int)eUSE.Use ? true : false;
            BTN_AIEngine_Grab_1.Visible = CMC.Is[CMC.UseAI] == (int)eUSE.Use ? true : false;
            BTN_AIEngine_Grab_2.Visible = CMC.Is[CMC.UseAI] == (int)eUSE.Use ? true : false;
            
            //SAFETY MODE SWITCH 추가됨
            lblDOOR_OC.Visible = DATA_.InfoSafetyMode == (int)eUSE.Use ? false : true;
            btnLowcameraPointInput1.Enabled = false;

            btnMappingCamShuterOpen.Visible = CMC.Is[CMC.UseMappingCamDoorManual] == (int)eUSE.Use ? true : false;

            CStr.Is[CStr.OPVisionDisplyMoveInfo] = "";

            if (DATA_.MCLanguage == (int)eLanguage.Korea) Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            else Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            SetTextLanguage();
            C.LDPicker.GetPreAlignSearchRoi(); // pre-align 때문에 소형바, 확대바 search roi 값 가져옴!!

            btnWarpageSensorCenter.Enabled = false;
            btnWarpageSensorCenter1.Enabled = false;
        }
        public void GetPreAlginOffsetTabIndex()
        {
            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar)
            {
                if (IniPreAlign_Stage1.Checked)
                {
                    lbPreAlignP1_X.TabIndex = CMC.PreAlignStage1_OffsetX1_S;
                    lbPreAlignP1_Y.TabIndex = CMC.PreAlignStage1_OffsetY1_S;
                    lbPreAlignP2_X.TabIndex = CMC.PreAlignStage1_OffsetX2_S;
                    lbPreAlignP2_Y.TabIndex = CMC.PreAlignStage1_OffsetY2_S;
                }
                else
                {
                    lbPreAlignP1_X.TabIndex = CMC.PreAlignStage2_OffsetX1_S;
                    lbPreAlignP1_Y.TabIndex = CMC.PreAlignStage2_OffsetY1_S;
                    lbPreAlignP2_X.TabIndex = CMC.PreAlignStage2_OffsetX2_S;
                    lbPreAlignP2_Y.TabIndex = CMC.PreAlignStage2_OffsetY2_S;
                }
            }
            else
            {
                if (IniPreAlign_Stage1.Checked)
                {
                    lbPreAlignP1_X.TabIndex = CMC.PreAlignStage1_OffsetX1_L;
                    lbPreAlignP1_Y.TabIndex = CMC.PreAlignStage1_OffsetY1_L;
                    lbPreAlignP2_X.TabIndex = CMC.PreAlignStage1_OffsetX2_L;
                    lbPreAlignP2_Y.TabIndex = CMC.PreAlignStage1_OffsetY2_L;
                }
                else
                {
                    lbPreAlignP1_X.TabIndex = CMC.PreAlignStage2_OffsetX1_L;
                    lbPreAlignP1_Y.TabIndex = CMC.PreAlignStage2_OffsetY1_L;
                    lbPreAlignP2_X.TabIndex = CMC.PreAlignStage2_OffsetX2_L;
                    lbPreAlignP2_Y.TabIndex = CMC.PreAlignStage2_OffsetY2_L;
                }
            }
            OptionData_View();
        }
        private void FRMOperator_Load(object sender, EventArgs e)
        {
            DICING_.curStage = (int)eTable.Stage1;
            btnChkStage.Text = "STAGE 1";
            DICING_.curGroup = 0;
            DICING_.curCh = 0;
            gbxGr.Text = "PI (" + (DICING_.curGroup + 1).ToString() + ")";
            gbxCh.Text = "CH (" + (DICING_.curCh + 1).ToString() + ")";
            if (CBit.Is[CBit.ManualUseSelectCh]) btnSelectSkipChannel.Text = "Now Ch";
            else btnSelectSkipChannel.Text = "All Ch";
            HWindowCreate(); //할콘 윈도우 생성 
            OptionData_View();
            FRMOperator_View();

            GRD_INFO_SET_CUTTING.RowCount = 8;
            for (int i = 0; i < GRD_INFO_SET_CUTTING.RowCount; i++) {
                GRD_INFO_SET_CUTTING[0, i].Value = DATA_.MCLanguage == (int)eLanguage.Korea ? mStr_SET_CUTTING_KOR[i] : mStr_SET_CUTTING[i];
                GRD_INFO_SET_CUTTING[0, i].Style.BackColor = mColor_SET_CUTTING[i];
            }
            GRD_INFO_SET_CUTTING[1, 0].Style.BackColor = Color.LightSeaGreen;
            GRD_INFO_SET_CUTTING[2, 0].Style.BackColor = Color.LightSeaGreen;
            GRD_INFO_SET_CUTTING[1, 0].Value = "SPINDLE 1";
            GRD_INFO_SET_CUTTING[2, 0].Value = "SPINDLE 2";

            tabCAM.SelectedTab = tabCAM.TabPages["MappingCam"];
            if (/*CMC.Is[CMC.UseMappingLowScaleCam] == (int)eUSE.NotUse*/DATA_.InfoMappingLens == (int)eSelectLens.HighScale) tabCAM.TabPages.Remove(MappingCaml); // 매핑카메라 스킵시 모드 선택은 0만 됨 
            if (rdoSpindel1.Checked) HairLine_View(CDbl.Is[CDbl.Sp1HairLineWidth]);
            else HairLine_View(CDbl.Is[CDbl.Sp2HairLineWidth]);

            btnSetSpindle1AndCamPitch.Enabled = false;
            btnSetSpindle2AndCamPitch.Enabled = false;

            HKefImageCreate();

            tabCAM.DrawMode = TabDrawMode.OwnerDrawFixed;
            tbMappingOption.DrawMode = TabDrawMode.OwnerDrawFixed;

            if (DATA_.InfoSpindleCamCenterLight == (int)eUSE.NotUse) {
                lblSP1CLighting.Visible = false;
                nuSpindle1MkLight0.Visible = false;
                lbSp2CamCenterL.Visible = false;
                nuSpindle2MkLight0.Visible = false;
            }
            if (DATA_.InfoMappingLens == (int)eSelectLens.HighScale) {
                btnMoveLowcamera.Visible = false;
                btnMoveHighcamera.Visible = false;
                GBX_LOW1_POINT_OFFSET.Visible = false;
            } //맵핑 카메라 고배율 렌즈 하나뿐이 없을 경우 
            if (DATA_.InfoKerfMaesure == (int)eUSE.NotUse) {
                tabCAM.TabPages.Remove(KerfImage);
                lbMappingKerfMkLight0.Visible = false;
                nuMappingKerfMkLight0.Visible = false;
                lbMappingCamKerfSLight.Visible = false;
                nuMappingKerfMkSLight0.Visible = false;
                CHK_MAPPING_KERF_LIGHT.Visible = false;
                btnMappingKerfCheckRoiAtch0.Visible = false;
                lbKerfCheckWidth.Visible = false;
                numMappingKerfCheckX.Visible = false;
                numMappingKerfCheckY.Visible = false;
                btnKerfCheck.Visible = false;
                label55.Visible = false;
                LB_KERF_MEASURE_Z_POS.Visible = false;
                GET_KERF_MEASURE_Z.Visible = false;
                lbKerfMeasurePitchX.Visible = false;
                LB_KERF_MEASURE_X_PITCH.Visible = false;
                btnKerfCheck1.Visible = false;
            }
            // SEARCH ROI MAX SETTING.
            if (DATA_.InfoCam == 0) {
                numMappingLSearchX.Maximum = 1250;
                numMappingLSearchY.Maximum = 950;
                numMappingSearchX.Maximum = 1250;
                numMappingSearchY.Maximum = 950;
                numCenterOffsetSearchX.Maximum = 1250;
                numCenterOffsetSearchY.Maximum = 950;
                numSpindle1SearchX.Maximum = 1250;
                numSpindle1SearchY.Maximum = 950;
                numSpindle2SearchX.Maximum = 1250;
                numSpindle2SearchY.Maximum = 950;

                numPreAlignSearchX.Maximum = 3800;
                numPreAlignSearchY.Maximum = 2700;
            }
            else {
                numMappingLSearchX.Maximum = 1400;
                numMappingLSearchY.Maximum = 1050;
                numMappingSearchX.Maximum = 1400;
                numMappingSearchY.Maximum = 1050;
                numCenterOffsetSearchX.Maximum = 1400;
                numCenterOffsetSearchY.Maximum = 1050;
                numSpindle1SearchX.Maximum = 1400;
                numSpindle1SearchY.Maximum = 1050;
                numSpindle2SearchX.Maximum = 1400;
                numSpindle2SearchY.Maximum = 1050;

                numPreAlignSearchX.Maximum = 3950;
                numPreAlignSearchY.Maximum = 2950;
            }

            //IMAGE 테스트 
            BTN_INI_IMAGE.Visible               = !VISION_.Data[(int)eCAM.Mapping].CamConnect;
            BTN_FIRST_IMAGE.Visible             = !VISION_.Data[(int)eCAM.Mapping].CamConnect;
            BTN_TEST_IMAGE_BEFORE.Visible       = !VISION_.Data[(int)eCAM.Mapping].CamConnect;
            BTN_TEST_IMAGE_NEXT.Visible         = !VISION_.Data[(int)eCAM.Mapping].CamConnect;
            BTN_TEST_IMAGE_AUTO_FIND.Visible    = !VISION_.Data[(int)eCAM.Mapping].CamConnect;
            //
        }

        public void VisionWindows()
        {
#if _HALCON_12
            CamProcess.Set_WindowsID(
                F.Operator.hWindowDisplay.HalconID, F.Operator.hWindowDisplay.HalconID, F.Operator.hWindowDisplay.HalconID,
                F.Operator.hWindowDisplay.HalconID, F.Operator.hWindowDisplay.HalconID, false);
#else
            CamProcess.Set_WindowsID(
               F.Operator.hWindowDisplay.HalconWindow, F.Operator.hWindowDisplay.HalconWindow, F.Operator.hWindowDisplay.HalconWindow,
               F.Operator.hWindowDisplay.HalconWindow, F.Operator.hWindowDisplay.HalconWindow, false);
#endif
        }

        private void FRMOperator_Activated(object sender, EventArgs e)
        {
            Option_Click(this.btnOpeiotn_0, EventArgs.Empty);
            OptionData_View();
            FRMOperator_View();
            btnSetSpindle1AndCamPitch.Enabled = false;
            btnSetSpindle2AndCamPitch.Enabled = false;
        }

        private void DoubleClickEvent_Resolution(object sender, EventArgs e)
        {
            Label lb = sender as Label;
            string temp;
            string[] arr;
            double value = 0.0;
            if (lb.Name == "lbCappingLCamRelution") {

            }
            if (lb.Name == "lbMappingCamResolution") {
                //temp = lb.Text;
                //arr = temp.Split('/');
                //value = double.Parse(arr[0]);
                //UTIL_.OpenKeypad("Mapping Cam Resolution", value, true);
                //FileWR_.WR_MCPara(CMC.MappingCamResolutionX, value);
                //FileWR_.WR_MCPara(CMC.MappingCamResolutionY, value);
            }
            if (lb.Name == "lbSp1CamResolution") {
                //Math.Round(CMC.Is[CMC.Sp1CamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.Sp1CamResolutionY], 4).ToString();

            }
            if (lb.Name == "lbSp2CamResolution") {
                // Math.Round(CMC.Is[CMC.Sp2CamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.Sp2CamResolutionY], 4).ToString();

            }
            if (lb.Name == "lbPreAlignCamResolution") {
                temp = lb.Text;
                arr = temp.Split('/');
                value = double.Parse(arr[0]);
                value = UTIL_.OpenKeypad("Mapping Cam Resolution", value, true);
                FileWR_.WriteMCPara(CMC.PreAlignCamResolutionX, value);
                FileWR_.WriteMCPara(CMC.PreAlignCamResolutionY, value);
            }
        }

        public void ADD_TRACEVisionMessage(string msg)
        {
            try
            {
                if (msg == "" || msg == null) return;
                this.Invoke((MethodInvoker)delegate ()
                {
                    string strWrite = msg;
                    lbInfoVisionStates.Text = msg;
                });
            }
            catch (Exception ex)
            {
                LogWR_.DebugPrint("[FRMOperator-ADD_TRACEVisionMessage] " + ex.Message);
            }
        }

        private void SetMappingAlignPosition_Click(object sender, EventArgs e) {
            if (SelectCam == (int)eCAM.Spindle1 || SelectCam == (int)eCAM.Spindle2 || SelectCam == (int)eCAM.PreAlign || DATA_.bMF) return;
            btn = (Button)sender;
            string msg = "STAGE " + (DICING_.curStage + 1).ToString() + " GROUP " + (DICING_.curGroup + 1).ToString() + " CHANNAL " + (DICING_.curCh + 1).ToString();
            string[] sName = { msg + " FIRST MARK POSTION", msg + " SENCOND MARK POSITION" };
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "를 현재 위치값으로 저장하겠습니까?" : "SAVE CURRENT POSITION";
            string sMSG = sName[btn.TabIndex] + sLmsg;
            if (!UTIL_.PrintMassage(sMSG, false, false)) return;

            CurMT();
            if (SelectCam == (int)eCAM.MappingLow) { //저배율 시에는 
                dPosCX = CM.DATA[mtCurX, StageXPosNum[(int)eCAM.Mapping]].Pos;
                dPosCY = CM.DATA[mtCurY, CamYPosNum[DICING_.curStage]].Pos;
            }
            else {
                dPosCX = CM.DATA[mtCurX, StageXPosNum[SelectCam]].Pos;
                dPosCY = CM.DATA[mtCurY, CamYPosNum[DICING_.curStage]].Pos;
            }
            //dxyt Offset = DEF.BufPreAlign; 25.1228 HK.PARK - 삭제 필요없음!
            double LensOffsetX = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceX] : 0;
            double LensOffsetY = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceY] : 0;
            double LensOffsetZ = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceZ] : 0;

            double dMartX = DICING_.curStage == 0 ? CM.STS[CM.TableX1].CurrentPosition : CM.STS[CM.TableX2].CurrentPosition;
            double dMartY = CM.STS[CM.AlignY].CurrentPosition;
            double dMartT = DICING_.curStage == 0 ? CM.STS[CM.TableT1].CurrentPosition : CM.STS[CM.TableT2].CurrentPosition;
            double dMartZ = CM.STS[CM.AlignZ].CurrentPosition - LensOffsetZ;
            dArrValue[0] = dPosCX - (dMartX - LensOffsetX); //- Offset.x; //센터에서 X방향 피치값. 25.1228 HK.PARK - 삭제 필요없음!
            dArrValue[1] = dPosCY - (dMartY - LensOffsetY); //- Offset.y; //센터에서 Y방향 피치값.
            int nIDX = btn.Name == "btnMappingCamMarkFirstPos_Set" ? 0 : 1;
            DICING_.OldPos = DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh];

            if (DICING_.curCh == 0) {
                if (nIDX == 1) {
                    double ChkAngle = DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].T[0] - dMartT;
                    if (5 < Math.Abs(ChkAngle)) {
                        sMSG = "1 POINT AND 2 POINT ANGLE ±10 OVER " + ETC.NewLine + "SAVE CURRENT POSITION ?";
                        if (!UTIL_.PrintMassage(sMSG, false, false, true)) return;
                    }
                }
                if (30 > Math.Abs(DICING_.Pos[DICING_.curStage, DICING_.curGroup, 1].T[nIDX] - dMartT)) {
                    sMSG = "CH1 AND CH2 ANLGE CHECK" + ETC.NewLine + "SAVE CURRENT POSITION ?";
                    if (!UTIL_.PrintMassage(sMSG, false, false, true)) return;
                }
            }
            else if (DICING_.curCh == 1) {
                if (nIDX == 1) {
                    double ChkAngle = DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].T[0] - dMartT;
                    if (5 < Math.Abs(ChkAngle)) {
                        sMSG = "1 POINT AND 2 POINT ANGLE ±10 OVER" + sLmsg;
                        if (!UTIL_.PrintMassage(sMSG, false, false, true)) return;
                    }
                }
                if (30 > Math.Abs(DICING_.Pos[DICING_.curStage, DICING_.curGroup, 0].T[nIDX] - dMartT)) {
                    sMSG = "CH1 AND CH2 ANLGE CHECK" + ETC.NewLine + "SAVE CURRENT POSITION ?";
                    if (!UTIL_.PrintMassage(sMSG, false, false, true)) return;
                }
            }

            string sMESSSAGE = "";
            bool bResult = FileWR_.WriteSwingPostion(nIDX, dArrValue[0], dArrValue[1], dMartZ, dMartT, ref sMESSSAGE);
            if (!bResult) {
                MessageBox.Show(sMESSSAGE);
                return;
            }
            FileWR_.WriteSwingAlign();
            bTeaching = true;
        }

        private void SetCamStageCenterPos_Click(object sender, EventArgs e)
        {
            string msg = "STAGE " + (DICING_.curStage + 1).ToString();
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "중심 위치를 현재 위치값으로 저장하겠습니까?" : "SAVE CURRENT POSITION";
            string sMsg;
            if (rbnMappingCam.Checked)
            {
                sMsg = "[MAPPING CAM]" + msg + sLmsg;
                if (!UTIL_.PrintMassage(sMsg, false, false)) return;
                FileWR_.SaveMotorPos(CM.StageX[DICING_.curStage], CM.pMappingCam_StageCenter, CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition);
                FileWR_.SaveMotorPos(CM.StageT[DICING_.curStage], CM.pMappingCam_StageCenter, CM.STS[CM.StageT[DICING_.curStage]].CurrentPosition);
                FileWR_.SaveMotorPos(CM.AlignY, CM.StageCenter[DICING_.curStage], CM.STS[CM.AlignY].CurrentPosition);
                FileWR_.SaveMotorPos(CM.AlignZ, CM.StageCenter[DICING_.curStage], CM.STS[CM.AlignZ].CurrentPosition);
            }
            else if (rbnSpindle1Cam.Checked)
            {
                sMsg = "[SPINDLE1 CAM]" + msg + sLmsg;
                if (!UTIL_.PrintMassage(sMsg, false, false)) return;
                FileWR_.SaveMotorPos(CM.StageX[DICING_.curStage], CM.pSpindle1Cam_StageCenter, CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition);
                FileWR_.SaveMotorPos(CM.StageT[DICING_.curStage], CM.pSpindle1Cam_StageCenter, CM.STS[CM.StageT[DICING_.curStage]].CurrentPosition);
                FileWR_.SaveMotorPos(CM.SpindleY1, CM.StageCenter[DICING_.curStage], CM.STS[CM.SpindleY1].CurrentPosition);
                FileWR_.SaveMotorPos(CM.SpindleZ1, CM.StageCenter[DICING_.curStage], CM.STS[CM.SpindleZ1].CurrentPosition);
            }
            else
            {
                sMsg = "[SPINDLE2 CAM]" + msg + sLmsg;
                if (!UTIL_.PrintMassage(sMsg, false, false)) return;
                FileWR_.SaveMotorPos(CM.StageX[DICING_.curStage], CM.pSpindle2Cam_StageCenter, CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition);
                FileWR_.SaveMotorPos(CM.StageT[DICING_.curStage], CM.pSpindle2Cam_StageCenter, CM.STS[CM.StageT[DICING_.curStage]].CurrentPosition);
                FileWR_.SaveMotorPos(CM.SpindleY2, CM.StageCenter[DICING_.curStage], CM.STS[CM.SpindleY2].CurrentPosition);
                FileWR_.SaveMotorPos(CM.SpindleZ2, CM.StageCenter[DICING_.curStage], CM.STS[CM.SpindleZ2].CurrentPosition);
            }
        }

        private void tmrOperator_Tick(object sender, EventArgs e)
        {
            tmrOperator.Interval = 10;
            lbVISION.Text = CBit.Is[CBit.halconlicense] ? DATA_.MCHalconVer : "VISION LICENES FAIL!";
            lbVISION.BackColor = CBit.Is[CBit.halconlicense] ? Color.LawnGreen : Color.IndianRed; //(Orange:Red)

            if (DATA_.InfoMappingLens == (int)eSelectLens.HighScale && SelectCam == (int)eCAM.MappingLow) SelectCam = (int)eCAM.Mapping;
            if (DICING_.curStage == (int)eTable.Stage1) btnChkStage.Text = DATA_.MCLanguage == (int)eLanguage.Korea ? "테이블1" : "STAGE1";
            else btnChkStage.Text = DATA_.MCLanguage == (int)eLanguage.Korea ? "테이블2" : "STAGE2";

            btnMachineLamp.ForeColor = CDO.Is[CDO.MACHINE_SPLINDLE_LAMP] == true ? Color.Lime : Color.White; // 20170118
            lblDOOR_OC.BackColor = (CDO.Is[CDO.SPINDLE_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_DOOR_LOCK_FWD] && CDO.Is[CDO.FRAME_DOOR_LOCK]) ? Color.Lime : Color.Black; // 20170118
            btnPreAlignLive.BackColor = CBit.Is[CBit.FreeAlignLive] == true ? Color.Lime : Color.White;
            if ((SelectCam == (int)eCAM.Mapping) || (SelectCam == (int)eCAM.MappingLow) || (SelectCam == (int)eCAM.PreAlign)) {
                if (gbxCh.Text != "CH (" + (DICING_.curCh + 1).ToString() + ")")
                    gbxCh.Text = "CH (" + (DICING_.curCh + 1).ToString() + ")";
                if (gbxGr.Text != "PI (" + (DICING_.curGroup + 1).ToString() + ")")
                    gbxGr.Text = "PI (" + (DICING_.curGroup + 1).ToString() + ")";
            }
            else {
                if (CBit.Is[CBit.DicingStart[DICING_.curStage]]) {
                    if (gbxCh.Text != "CH (" + (CInt.Is[CInt.CurCh[DICING_.curStage]] + 1).ToString() + ")")
                        gbxCh.Text = "CH (" + (CInt.Is[CInt.CurCh[DICING_.curStage]] + 1).ToString() + ")";
                    if (gbxGr.Text != "PI (" + (CInt.Is[CInt.CurCh[DICING_.curStage]] + 1).ToString() + ")")
                        gbxGr.Text = "PI (" + (CInt.Is[CInt.CurCh[DICING_.curStage]] + 1).ToString() + ")";
                }
                else {
                    if (gbxCh.Text != "CH (" + (DICING_.curCh + 1).ToString() + ")")
                        gbxCh.Text = "CH (" + (DICING_.curCh + 1).ToString() + ")";
                    if (gbxGr.Text != "PI (" + (DICING_.curGroup + 1).ToString() + ")")
                        gbxGr.Text = "PI (" + (DICING_.curGroup + 1).ToString() + ")";
                }
            }

            if (CBit.Is[CBit.St1DicingRunning] || CBit.Is[CBit.St2DicingRunning]) {
                BTN_MAPPING_CAM_CURRENT_DICING_LINE.Enabled = true;
                if (CBit.Is[CBit.St1DicingRunning]) {
                    if (DICING_.DualCutMode[(int)eTable.Stage1, CInt.Is[CInt.CurCh1]] == (int)eCuttingMode.Dual) {
                        BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Enabled = true;
                        BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Enabled = true;
                    }
                    else if (DICING_.DualCutMode[(int)eTable.Stage1, CInt.Is[CInt.CurCh1]] == (int)eCuttingMode.Z1) {
                        BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Enabled = true;
                        BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Enabled = false;
                    }
                    else {
                        BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Enabled = false;
                        BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Enabled = true;
                    }
                }
                else {
                    if (DICING_.DualCutMode[(int)eTable.Stage2, CInt.Is[CInt.CurCh2]] == (int)eCuttingMode.Dual) {
                        BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Enabled = true;
                        BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Enabled = true;
                    }
                    else if (DICING_.DualCutMode[(int)eTable.Stage2, CInt.Is[CInt.CurCh2]] == (int)eCuttingMode.Z1) {
                        BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Enabled = true;
                        BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Enabled = false;
                    }
                    else {
                        BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Enabled = false;
                        BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Enabled = true;
                    }
                }
            }
            else {
                BTN_MAPPING_CAM_CURRENT_DICING_LINE.Enabled = false;
                BTN_SPINDLE1_CAM_CURRENT_DICING_LINE.Enabled = false;
                BTN_SPINDLE2_CAM_CURRENT_DICING_LINE.Enabled = false;
            }

            btnStageCycleRun.Enabled = true;
            btnManualJob.Enabled = true;
            if (DICING_.curStage == (int)eTable.Stage1) {
                btnPreAlignTest.Enabled = CBit.Is[CBit.St1DicingStart] ? false : true;
                btnMappingCamAlignCycleRun.Enabled = CBit.Is[CBit.St1DicingStart] ? false : true;
            }
            else {
                btnPreAlignTest.Enabled = CBit.Is[CBit.St2DicingStart] ? false : true;
                btnMappingCamAlignCycleRun.Enabled = CBit.Is[CBit.St2DicingStart] ? false : true;
            }

            lal_MapCnumber.Visible = CBit.Is[CBit.MappingCam];
            if (CBit.Is[CBit.MappingCam]) lal_MapCnumber.Text = CStr.Is[CStr.AlignNumber];

            if (DICING_.curStage == (int)eTable.Stage1) {
                if (CBit.Is[CBit.St1DicingStart]) {
                    if (DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z1) {
                        btnSP1Move.Enabled = true;
                        btnSP2Move.Enabled = false;
                        if (CBit.Is[CBit.St1Dicing]) {//가공중에 디스플레이
                            lal_Sp1number.Text = "0~" + (DICING_.Saw[CInt.Is[CInt.CurCh1]].Total + +DICING_.Saw[CInt.Is[CInt.CurCh1]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddLast - 1).ToString();
                        }
                        else {
                            lal_Sp1number.Text = "0~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1).ToString();
                        }
                        if (lal_Sp1numberCut.Text != CInt.Is[CInt.Sp1SawCnt].ToString()) {
                            lblSP1ViewCnt.Text = CInt.Is[CInt.Sp1SawCnt].ToString();
                            lblMappingViewCnt.Text = lblSP1ViewCnt.Text;
                        }
                        lal_Sp1numberCut.Text = CInt.Is[CInt.Sp1SawCnt].ToString();
                    }
                    else if (DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z2) {
                        btnSP1Move.Enabled = false;
                        btnSP2Move.Enabled = true;
                        if (CBit.Is[CBit.St1Dicing]) {//가공중에 디스플레이 
                            lal_Sp2number.Text = "0~" + (DICING_.Saw[CInt.Is[CInt.CurCh1]].Total + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh1]].AddLast - 1).ToString();
                        }
                        else {
                            lal_Sp2number.Text = "0~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1).ToString();
                        }
                        if (lal_Sp2numberCut.Text != CInt.Is[CInt.Sp2SawCnt].ToString()) {
                            lblSP2ViewCnt.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                        }
                        lal_Sp2numberCut.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                    }
                    else { //듀얼 가공중 
                        btnSP1Move.Enabled = true;
                        btnSP2Move.Enabled = true;
                        if (CBit.Is[CBit.St1Dicing]) { //가공중에 디스플레이 
                            lal_Sp1number.Text = DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP1End - 1);
                            lal_Sp2number.Text = DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, CInt.Is[CInt.CurGroup1], CInt.Is[CInt.CurCh1]].SP2End - 1);
                        }
                        else {
                            lal_Sp1number.Text = DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP1End - 1);
                            lal_Sp2number.Text = DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage1, DICING_.curGroup, DICING_.curCh].SP2End - 1);
                        }
                        if (lal_Sp1numberCut.Text != CInt.Is[CInt.Sp1SawCnt].ToString()) {
                            lblSP1ViewCnt.Text = CInt.Is[CInt.Sp1SawCnt].ToString();
                        }
                        if (lal_Sp2numberCut.Text != CInt.Is[CInt.Sp2SawCnt].ToString()) {
                            lblSP2ViewCnt.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                        }
                        lal_Sp1numberCut.Text = CInt.Is[CInt.Sp1SawCnt].ToString();
                        lal_Sp2numberCut.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                    }
                }
                else {
                    btnSP1Move.Enabled = false;
                    btnSP2Move.Enabled = false;
                }
            }
            else {
                if (CBit.Is[CBit.St2DicingStart]) {
                    if (DICING_.DualCutMode[(int)eTable.Stage2, DICING_.curCh] == (int)eCuttingMode.Z1) {
                        btnSP1Move.Enabled = true;
                        btnSP2Move.Enabled = false;
                        if (CBit.Is[CBit.St2Dicing]) {//가공중에 디스플레이 
                            lal_Sp1number.Text = "1~" + (DICING_.Saw[CInt.Is[CInt.CurCh2]].Total + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddLast).ToString();
                        }
                        else {
                            lal_Sp1number.Text = "1~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast).ToString();
                        }
                        if (lal_Sp1numberCut.Text != CInt.Is[CInt.Sp1SawCnt].ToString()) {
                            lblSP1ViewCnt.Text = CInt.Is[CInt.Sp1SawCnt].ToString();
                        }
                        lal_Sp1numberCut.Text = CInt.Is[CInt.Sp1SawCnt].ToString();
                    }
                    else if (DICING_.DualCutMode[(int)eTable.Stage2, DICING_.curCh] == (int)eCuttingMode.Z2) {
                        btnSP1Move.Enabled = false;
                        btnSP2Move.Enabled = true;
                        if (CBit.Is[CBit.St2Dicing]) {//가공중에 디스플레이 
                            lal_Sp2number.Text = "1~" + (DICING_.Saw[CInt.Is[CInt.CurCh2]].Total + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddFirst + DICING_.Saw[CInt.Is[CInt.CurCh2]].AddLast).ToString();
                        }
                        else {
                            lal_Sp2number.Text = "1~" + (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast).ToString();
                        }
                        if (lal_Sp2numberCut.Text != CInt.Is[CInt.Sp2SawCnt].ToString()) {
                            lblSP2ViewCnt.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                        }
                        lal_Sp2numberCut.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                    }
                    else {
                        btnSP1Move.Enabled = true;
                        btnSP2Move.Enabled = true;
                        if (CBit.Is[CBit.St2Dicing]) { //가공중에 디스플레이 
                            lal_Sp1number.Text = DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP1End - 1);
                            lal_Sp2number.Text = DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, CInt.Is[CInt.CurGroup2], CInt.Is[CInt.CurCh2]].SP2End - 1);
                        }
                        else {
                            lal_Sp1number.Text = DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP1Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP1End - 1);
                            lal_Sp2number.Text = DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP2Start.ToString() + "~" + (DICING_.Result.Cut[(int)eTable.Stage2, DICING_.curGroup, DICING_.curCh].SP2End - 1);
                        }
                        if (lal_Sp1numberCut.Text != CInt.Is[CInt.Sp1SawCnt].ToString()) {
                            lblSP1ViewCnt.Text = CInt.Is[CInt.Sp1SawCnt].ToString();
                        }
                        if (lal_Sp2numberCut.Text != CInt.Is[CInt.Sp2SawCnt].ToString()) {
                            lblSP2ViewCnt.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                        }
                        lal_Sp1numberCut.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                        lal_Sp2numberCut.Text = CInt.Is[CInt.Sp2SawCnt].ToString();
                    }
                }
                else {
                    btnSP1Move.Enabled = false;
                    btnSP2Move.Enabled = false;
                }
            }

            btnKerfCheck1.Enabled = btnSP1Move.Enabled || btnSP2Move.Enabled ? true : false;

            lblCurRPM.Text = "SP1 : " + Math.Ceiling(Iverter.mConvActRPM[(int)eINVERTER.SP1]) + ETC.CrLf + "SP2 : " + Math.Ceiling(Iverter.mConvActRPM[(int)eINVERTER.SP2]);

            if (DICING_.curStage == (int)eTable.Stage1) {
                lblXCurPos.Text = CM.STS[CM.TableX1].CurrentPosition.ToString();
                lblT_CurPos.Text = CM.STS[CM.TableT1].CurrentPosition.ToString();
                lblXRefPos.Text = string.Format("{0:0.###}", CM.STS[CM.TableX1].CurrentPosition - DEF.dXYTZRefPos.X);
                lblT_RefPos.Text = string.Format("{0:0.###}", CM.STS[CM.TableT1].CurrentPosition - DEF.dXYTZRefPos.T);
            } //작업테이블 1번
            else {
                lblXCurPos.Text = CM.STS[CM.TableX2].CurrentPosition.ToString();
                lblT_CurPos.Text = CM.STS[CM.TableT2].CurrentPosition.ToString();
                lblXRefPos.Text = string.Format("{0:0.###}", CM.STS[CM.TableX2].CurrentPosition - DEF.dXYTZRefPos.X);
                lblT_RefPos.Text = string.Format("{0:0.###}", CM.STS[CM.TableT2].CurrentPosition - DEF.dXYTZRefPos.T);
            } //작업테이블 2번
            lblSP1Y_CurPos.Text = CM.STS[CM.SpindleY1].CurrentPosition.ToString();
            lblSP2Y_CurPos.Text = CM.STS[CM.SpindleY2].CurrentPosition.ToString();
            lblSP1Z_CurPos.Text = CM.STS[CM.SpindleZ1].CurrentPosition.ToString();
            lblSP2Z_CurPos.Text = CM.STS[CM.SpindleZ2].CurrentPosition.ToString();
            lblMappingY_CurPos.Text = CM.STS[CM.AlignY].CurrentPosition.ToString();
            lblMappingZ_CurPos.Text = CM.STS[CM.AlignZ].CurrentPosition.ToString();

            lblSP1Y_RefPos.Text = string.Format("{0:0.###}", (CM.STS[CM.SpindleY1].CurrentPosition - DEF.dXYTZRefPos.Y1));
            lblSP2Y_RefPos.Text = string.Format("{0:0.###}", (CM.STS[CM.SpindleY2].CurrentPosition - DEF.dXYTZRefPos.Y2));
            lblSP1Z_RefPos.Text = string.Format("{0:0.###}", (CM.STS[CM.SpindleZ1].CurrentPosition - DEF.dXYTZRefPos.Z1));
            lblSP2Z_RefPos.Text = string.Format("{0:0.###}", (CM.STS[CM.SpindleZ2].CurrentPosition - DEF.dXYTZRefPos.Z2));
            lblMappingY_RefPos.Text = string.Format("{0:0.###}", (CM.STS[CM.AlignY].CurrentPosition - DEF.dXYTZRefPos.Y3));
            lblMappingZ_RefPos.Text = string.Format("{0:0.###}", (CM.STS[CM.AlignZ].CurrentPosition - DEF.dXYTZRefPos.Z3));

            if (bTeaching) {
                bTeaching = false;
                OptionData_View();
                CurMT();
                if (SelectCam < 3) dPosCX = CM.DATA[mtCurX, StageXPosNum[SelectCam]].Pos; //
                dPosCY = CM.DATA[mtCurY, CamYPosNum[DICING_.curStage]].Pos;
                dArrValue[0] = dPosCX - DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].X[0];
                dArrValue[1] = dPosCY - DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Y[0];

                dArrValue[2] = dPosCX - DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].X[1];
                dArrValue[3] = dPosCY - DICING_.Pos[DICING_.curStage, DICING_.curGroup, DICING_.curCh].Y[1];
            }
            LBL_MAPPINGCAM_AIRBLOW.BackColor = CDO.Is[CDO.ALING_VISION_BLOW] == true ? Color.Red : Color.DarkRed;
            LBL_MAPPINGCAM_AIRBLOW1.BackColor = CDO.Is[CDO.ALING_VISION_BLOW] == true ? Color.Red : Color.DarkRed;

            mtCurX = DICING_.curStage == (int)eTable.Stage1 ? CM.TableX1 : CM.TableX2;
            mtCurTh = DICING_.curStage == (int)eTable.Stage1 ? CM.TableT1 : CM.TableT2;
            InfoSTX = DICING_.curStage == (int)eTable.Stage1 ? CM.STS[mtCurX].CurrentPosition : CM.STS[mtCurX].CurrentPosition;
            InfoSTTh = DICING_.curStage == (int)eTable.Stage1 ? CM.STS[mtCurTh].CurrentPosition : CM.STS[mtCurTh].CurrentPosition;
            if (DICING_.curStage == (int)eTable.Stage1) sInfoAxisStates = "ST1 X: " + InfoSTX.ToString() + " / ST1 TH: " + InfoSTTh.ToString();
            else sInfoAxisStates = "ST2 X: " + InfoSTX.ToString() + " / ST2 TH: " + InfoSTTh.ToString();

            if (SelectCam == (int)eCAM.Mapping) {
                mtCurY = CM.AlignY;
                mtCurZ = CM.AlignZ;
                InfoSPY = CM.STS[mtCurY].CurrentPosition;
                InfoSPZ = CM.STS[mtCurZ].CurrentPosition;
                sInfoAxisStates = sInfoAxisStates + " / MP Y: " + InfoSPY.ToString() + " / MP Z: " + InfoSPZ.ToString();
            }
            else if (SelectCam == (int)eCAM.MappingLow) {
                mtCurY = CM.AlignY;
                mtCurZ = CM.AlignZ;
                InfoSPY = CM.STS[mtCurY].CurrentPosition;
                InfoSPZ = CM.STS[mtCurZ].CurrentPosition;
                sInfoAxisStates = sInfoAxisStates + " / MP Y: " + InfoSPY.ToString() + " / MP Z: " + InfoSPZ.ToString();
            }
            else if (SelectCam == (int)eCAM.Spindle1) {
                mtCurY = CM.SpindleY1;
                mtCurZ = CM.SpindleZ1;
                InfoSPY = CM.STS[mtCurY].CurrentPosition;
                InfoSPZ = CM.STS[mtCurZ].CurrentPosition;
                Math.Ceiling(Iverter.mConvActRPM[(int)eINVERTER.SP1]);
                sInfoAxisStates = sInfoAxisStates + " / SP1 Y: " + InfoSPY.ToString() + " / SP1 Z: " + InfoSPZ.ToString();
            }
            else if (SelectCam == (int)eCAM.Spindle2) {
                mtCurY = CM.SpindleY2;
                mtCurZ = CM.SpindleZ2;
                InfoSPY = CM.STS[mtCurY].CurrentPosition;
                InfoSPZ = CM.STS[mtCurZ].CurrentPosition;
                Math.Ceiling(Iverter.mConvActRPM[(int)eINVERTER.SP2]);
                sInfoAxisStates = sInfoAxisStates + " / SP2 Y: " + InfoSPY.ToString() + " / SP2 Z: " + InfoSPZ.ToString();
            }
            else {
                //선택 되어 있는 스핀들 상태 보여줘야함.
            }
            lbInfoAxisStates.Text = sInfoAxisStates;

            lblHairLine_Width.Text = rdoSpindel1.Checked ? CDbl.Is[CDbl.Sp1HairLineWidth].ToString() : CDbl.Is[CDbl.Sp2HairLineWidth].ToString();
            LB_HAIRLINE_VALUE.Text = rdoSpindel1.Checked ? CDbl.Is[CDbl.Sp1HairLineWidth].ToString() : CDbl.Is[CDbl.Sp2HairLineWidth].ToString();
            lblSetBladeSpindleSpeed.Text = rdoSpindel1.Checked ? CMD.Is[CMD.RpmZ1].ToString() : CMD.Is[CMD.RpmZ2].ToString();
            double OffsetX, OffsetY, Standard, OffsetZ;
            if (rdoSpindel1.Checked) {
                HairLine_View(CDbl.Is[CDbl.Sp1HairLineWidth]);
                lblMappingStanrdPositionX.Text = CM.DATA[CM.StageX[DICING_.curStage], CM.pSpindle1Cam_StageCenter].Pos.ToString("0.0000");
                lblMappingStanrdPositionY.Text = CM.DATA[CM.SpindleY1, CM.StageCenter[DICING_.curStage]].Pos.ToString("0.0000");

                OffsetX = CDbl.Is[CDbl.Sp1CenterZeroX] - CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition;
                OffsetY = CDbl.Is[CDbl.Sp1CenterZeroY] - CM.STS[CM.SpindleY1].CurrentPosition;
                Standard = DICING_.curStage == (int)eTable.Stage1 ? dMappingCamSt1Sp1_Standard : dMappingCamSt2Sp1_Standard;
                OffsetZ = CM.STS[CM.SpindleZ1].CurrentPosition - Standard;
            }
            else {
                HairLine_View(CDbl.Is[CDbl.Sp2HairLineWidth]);
                lblMappingStanrdPositionX.Text = CM.DATA[CM.StageX[DICING_.curStage], CM.pSpindle2Cam_StageCenter].Pos.ToString("0.0000");
                lblMappingStanrdPositionY.Text = CM.DATA[CM.SpindleY2, CM.StageCenter[DICING_.curStage]].Pos.ToString("0.0000");

                OffsetX = CDbl.Is[CDbl.Sp2CenterZeroX] - CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition;
                OffsetY = CDbl.Is[CDbl.Sp2CenterZeroY] - CM.STS[CM.SpindleY2].CurrentPosition;
                Standard = DICING_.curStage == (int)eTable.Stage1 ? dMappingCamSt1Sp2_Standard : dMappingCamSt2Sp2_Standard;
                OffsetZ = CM.STS[CM.SpindleZ2].CurrentPosition - Standard;
            }
            lblMappingStanrdPositionZ.Text = Standard.ToString("0.000");
            lblMappingStanrdOffsetX.Text = OffsetX.ToString("0.0000");
            lblMappingStanrdOffsetY.Text = OffsetY.ToString("0.0000");
            lblMappingStanrdOffsetZ.Text = OffsetZ.ToString("0.000");

            if (CBit.Check(CBit.AlignReview)) FRMOperator_View();

            lblST1.Text = "STAGE1 - [GROUP] : " + (CInt.Is[CInt.CurGroup1] + 1).ToString("0") + " ; [CHANNEL] : " + (CInt.Is[CInt.CurCh1] + 1).ToString("0");
            lblST2.Text = "STAGE2 - [GROUP] : " + (CInt.Is[CInt.CurGroup2] + 1).ToString("0") + " ; [CHANNEL] : " + (CInt.Is[CInt.CurCh2] + 1).ToString("0");

            if (CBit.Is[CBit.HairlineSuccess]) {
                if (SelectCam == (int)eCAM.Spindle1) {
                    btnSetSpindle1AndCamPitch.Enabled = true;
                    btnSetSpindle2AndCamPitch.Enabled = false;
                    dHairlineRefPos.y = CDbl.Is[CDbl.Sp1HairLineY];
                    lblSpindle1YRef.Text = string.Format("{0:0.###}", (dHairlineRefPos.y - CM.STS[CM.SpindleY1].CurrentPosition) - CMC.Is[CMC.StageSp1CamCutLineDistanceY[DICING_.curStage]]);
                    lblSpindle2YRef.Text = "0";
                }
                else if (SelectCam == (int)eCAM.Spindle2) {
                    btnSetSpindle1AndCamPitch.Enabled = false;
                    btnSetSpindle2AndCamPitch.Enabled = true;
                    dHairlineRefPos.y = CDbl.Is[CDbl.Sp2HairLineY];
                    lblSpindle2YRef.Text = string.Format("{0:0.###}", (dHairlineRefPos.y - CM.STS[CM.SpindleY2].CurrentPosition) - CMC.Is[CMC.StageSp2CamCutLineDistanceY[DICING_.curStage]]);
                    lblSpindle1YRef.Text = "0";
                }
                else {
                    btnSetSpindle1AndCamPitch.Enabled = false;
                    btnSetSpindle2AndCamPitch.Enabled = false;
                    lblSpindle1YRef.Text = "0";
                    lblSpindle2YRef.Text = "0";
                }
            }
            else {
                btnSetSpindle1AndCamPitch.Enabled = false;
                btnSetSpindle2AndCamPitch.Enabled = false;
                lblSpindle1YRef.Text = "0";
                lblSpindle2YRef.Text = "0";
            }

            if (CBit.Check(CBit.MappingCam)) {
                CBit.Is[CBit.MappingLCam] = false;
                CBit.Is[CBit.CutStopSp1Cam] = false;
                CBit.Is[CBit.CutStopSp2Cam] = false;
                VISION_.SelectCamera = (int)eCAM.Mapping;
                C.Cam.Grab_Live(true);
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sMappingCamView];//카메라 매핑 기준으로 보기
            }
            else if (CBit.Check(CBit.MappingLCam)) {
                CBit.Is[CBit.MappingCam] = false;
                CBit.Is[CBit.CutStopSp1Cam] = false;
                CBit.Is[CBit.CutStopSp2Cam] = false;
                VISION_.SelectCamera = (int)eCAM.MappingLow;
                C.Cam.Grab_Live(true);
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sMappingLCamView];//카메라 매핑 기준으로 보기
            }
            else if (CBit.Is[CBit.CutStopSp1Cam] && !CBit.Is[CBit.Stage1MappingRun] && !CBit.Is[CBit.Stage2MappingRun]) {
                CBit.Is[CBit.CutStopSp1Cam] = false;
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sSpindle1CamView];//카메라 스핀들1 기준으로 보기
            }
            else if (CBit.Is[CBit.CutStopSp2Cam] && !CBit.Is[CBit.Stage1MappingRun] && !CBit.Is[CBit.Stage2MappingRun]) {
                CBit.Is[CBit.CutStopSp2Cam] = false;
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sSpindle2CamView];//카메라 스핀들2 기준으로 보기
            }
            else if (CBit.Is[CBit.CutStopSp1Cam] && CBit.Is[CBit.St1ChuckCenterAutoCheck]) {
                CBit.Is[CBit.CutStopSp1Cam] = false;
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sSpindle1CamView];//카메라 스핀들1 기준으로 보기
            }
            else if (CBit.Is[CBit.CutStopSp2Cam] && CBit.Is[CBit.St2ChuckCenterAutoCheck]) {
                CBit.Is[CBit.CutStopSp2Cam] = false;
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sSpindle2CamView];//카메라 스핀들2 기준으로 보기
            }
            else if (CBit.Is[CBit.CutStopSp1Cam] && CBit.Is[CBit.SpindleHairLineVew]) {
                CBit.Is[CBit.CutStopSp1Cam] = false;
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sSpindle1CamView];//카메라 스핀들1 기준으로 보기
            }
            else if (CBit.Is[CBit.CutStopSp2Cam] && CBit.Is[CBit.SpindleHairLineVew]) {
                CBit.Is[CBit.CutStopSp2Cam] = false;
                F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sSpindle2CamView];//카메라 스핀들1 기준으로 보기
            }
            lblSP2ViewCnt.Visible = true;

            lbWarpageCheck.BackColor = Color.White;
            CStr.Is[CStr.CurStageLaserDistance] = DICING_.curStage == (int)eTable.Stage1 ? CDbl.Is[CDbl.CurLaserDistanceSt1].ToString("N3") : CDbl.Is[CDbl.CurLaserDistanceSt2].ToString("N3");
            lbWarpageCheck.Text = CAI.Volt[CAI.LASER_SENSOR].ToString("N3") + "/" + CStr.Is[CStr.CurStageLaserDistance];

            lbProbe1.Text = CDbl.Is[CDbl.Probe_1].ToString();

            btnStage1Vac.ForeColor = CDO.Is[CDO.STAGE1_WORK2_VCM] ? Color.Lime : Color.White;
            btnStage2Vac.ForeColor = CDO.Is[CDO.STAGE2_WORK2_VCM] ? Color.Lime : Color.White;

            lblWarpageMeasureInfo.Text = "[SLIT MEASURE INFO] STAGE: " + (CInt.Is[CInt.CurSlitStage] + 1).ToString() + " / CH: " + (CInt.Is[CInt.CurSlitCh] + 1).ToString() + " / CUT: " + (CInt.Is[CInt.CurSlitCut] + 1).ToString() + " / MEASURE: " + (CInt.Is[CInt.CurSlitMeasureIndex] + 1).ToString();

            lblDOOR_OC.BackColor = (CDI.Is[CDI.FRAME_DOOR_CLOSE_1] && CDI.Is[CDI.FRAME_DOOR_CLOSE_2] && CDI.Is[CDI.FRAME_DOOR_CLOSE_3] && CDI.Is[CDI.FRAME_DOOR_CLOSE_4] && CDI.Is[CDI.FRAME_DOOR_CLOSE_5] && CDI.Is[CDI.FRAME_DOOR_CLOSE_6] && CDI.Is[CDI.FRAME_DOOR_CLOSE_7] && CDO.Is[CDO.FRAME_DOOR_LOCK]) ? Color.Lime : Color.Black;
            lblSPINDLE_DOOR_OC.BackColor = (CDO.Is[CDO.SPINDLE_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE]) ? Color.Lime : Color.Black;

            LB_YOFFSET.Text = "Y Offset = " + CDbl.Is[CDbl.MarkTopLength].ToString("0.0000") + " / " + CDbl.Is[CDbl.MarkBtmLength].ToString("0.0000");

            lbDRESSING_MODE.Visible = DATA_.bDressingMode;
            btnDressingMode.BackColor = DATA_.bDressingMode ? Color.DarkRed : Color.DimGray;
            lbDressingCnt.Visible = DATA_.bDressingMode;
            lbDressingCnt.Text = CInt.Is[CInt.DressingCurCnt].ToString() + "/" + CInt.Is[CInt.DressingTotalCnt].ToString() + " [SPD = " + CDbl.Is[CDbl.DressingSpd].ToString() + "]";

            if (!VISION_.Data[(int)eCAM.Mapping].CamConnect) { //KERF IMAGE  TEST
                if (tabCAM.SelectedIndex == 5) DATA_.bKerfImage = true;
                else DATA_.bKerfImage = false;
            }
            else DATA_.bKerfImage = false;

            lbVER.Text = DEF.MCVersion + "_" + DEF.MCMemo;

            LStageState.Text = "S" + (DICING_.curStage + 1).ToString() + "/G" + CInt.Is[CInt.CurPi[DICING_.curStage]].ToString() + "/C" + CInt.Is[CInt.CurCh[DICING_.curStage]].ToString() + "/" + CInt.Is[CInt.CurSawCnt[DICING_.curStage]].ToString();

            LBL_CUT_NUMBER.Text = DICING_.Result.Cut[DICING_.curStage, DICING_.curGroup, DICING_.curCh].SP1Start.ToString() + "/" + DICING_.Result.Cut[DICING_.curStage, DICING_.curGroup, DICING_.curCh].SP1End.ToString() + "/" + DICING_.Result.Cut[DICING_.curStage, DICING_.curGroup, DICING_.curCh].SP2Start.ToString() + "/" + DICING_.Result.Cut[DICING_.curStage, DICING_.curGroup, DICING_.curCh].SP2End.ToString();
            btnMappingCamAirblow.BackColor = CDO.Is[CDO.ALING_VISION_BLOW] ? Color.Lime : Color.DimGray;

            lbPreAlignResult.Visible = CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use ? true : false;
            if (CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use) {
                lbPreAlignResult.Text = "PRALIGN RESULT" + ETC.NewLine + "X: " + DEF.PreAlignResult.x.ToString() + ETC.NewLine + "Y: " + DEF.PreAlignResult.y.ToString() + ETC.NewLine + "T: " + DEF.PreAlignResult.t.ToString();
            }
            //
            lbCappingLCamRelution.Text          = Math.Round(CMC.Is[CMC.MappingLCamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.MappingLCamResolutionY], 4).ToString();
            lbMappingCamResolution.Text         = Math.Round(CMC.Is[CMC.MappingCamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.MappingCamResolutionY], 4).ToString();
            lbCenterOffsetCamResolution.Text    = Math.Round(CMC.Is[CMC.MappingCamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.MappingCamResolutionY], 4).ToString();
            lbSp1CamResolution.Text             = Math.Round(CMC.Is[CMC.Sp1CamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.Sp1CamResolutionY], 4).ToString();
            lbSp2CamResolution.Text             = Math.Round(CMC.Is[CMC.Sp2CamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.Sp2CamResolutionY], 4).ToString();
            lbPreAlignCamResolution.Text        = Math.Round(CMC.Is[CMC.PreAlignCamResolutionX], 4).ToString() + " / " + Math.Round(CMC.Is[CMC.PreAlignCamResolutionY], 4).ToString();
            LB_CENTER_OFFSET_XY.Text            = CDbl.Is[CDbl.PreAlignCamProductCenterOffsetX].ToString() + ETC.NewLine + CDbl.Is[CDbl.PreAlignCamProductCenterOffsetY].ToString(); //+ CM.DATA[CM.mLDPkrY, CM.pPreAlign_Center].Pos.ToString();
            lbPreAlignProductStandardPixel.Text = CDbl.Is[CDbl.PreAlignCamProductStandardPX].ToString() + ETC.NewLine + CDbl.Is[CDbl.PreAlignCamProductStandardPY].ToString();
            lbPreAlignOffsetResult.Text         = "(" + VISION_.Data[(int)eCAM.PreAlign].PixelOffsetX.ToString() + ") " + VISION_.Data[(int)eCAM.PreAlign].GetOffsetX.ToString() + ETC.NewLine +
                                                  "(" + VISION_.Data[(int)eCAM.PreAlign].PixelOffsetY.ToString() + ") " + VISION_.Data[(int)eCAM.PreAlign].GetOffsetY.ToString();

            LBAXTPOS.Text = "POS = (" + CDbl.Is[CDbl.PreAlienBarStartPosY].ToString() + ", " + CDbl.Is[CDbl.PreAlignBarCenterPosY].ToString() + ", " + CDbl.Is[CDbl.PreAlienBarEndPosY].ToString() + ")[" + (CDbl.Is[CDbl.PreAlienBarEndPosY] - CDbl.Is[CDbl.PreAlienBarStartPosY]).ToString() + "] (" +
                CDbl.Is[CDbl.PreAlienInspBarStartPosY] + ", " + CDbl.Is[CDbl.PreAlignInspBarCenterPosY].ToString() + ", " + CDbl.Is[CDbl.PreAlienInspBarEndPosY].ToString() + ")[" + (CDbl.Is[CDbl.PreAlienInspBarEndPosY] - CDbl.Is[CDbl.PreAlienInspBarStartPosY]).ToString() + "]";

            lb3PointAngle.Text = "3 POINT ANGLE : " + CDbl.Is[CDbl.Angle3Point].ToString("N3");
            lbTopBtmAngle.Text = "TOP/BTM LINE ANGLE" + ETC.NewLine + CDbl.Is[CDbl.Top2PointAngle].ToString("N3") + "/" + CDbl.Is[CDbl.Btm2PointAngle].ToString("N3");
            lbTopBtmAngle_1.Text = "TOP/BTM ANGLE : " + CDbl.Is[CDbl.TopBtmAngle].ToString("N3");

            pCAM1.BackColor = VISION_.Data[0].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM2.BackColor = VISION_.Data[1].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM3.BackColor = VISION_.Data[2].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM4.BackColor = VISION_.Data[3].CamConnect ? Color.Lime : Color.DarkGreen;
            pCAM5.BackColor = VISION_.Data[4].CamConnect ? Color.Lime : Color.DarkGreen;

            TACT.Text = CDbl.Is[CDbl.ManualCycleTime].ToString() + " (" + CDbl.Is[CDbl.ManualCycleOptionTime].ToString() + ")";

            label9.Text = "W:" + CDbl.Is[CDbl.PreAlignSearchRoiW].ToString() + '\n' +
                "H:" + CDbl.Is[CDbl.PreAlignSearchRoiH].ToString() + '\n' +
                "OX:" + CDbl.Is[CDbl.PreAlignSearchRoiOffsetX].ToString();

            lbBarEndPoint.Text = CDbl.Is[CDbl.PreAlignStandardOffsetX].ToString() + "/" + CDbl.Is[CDbl.PreAlignStandardOffsetY].ToString();

            LB_OFFSET.Text = "OFFSET_XYT = " + DEF.PreAlignResult.x.ToString("F3") + " , " + DEF.PreAlignResult.y.ToString("F3") + " , " + DEF.PreAlignResult.t.ToString("F3") + '\n' +
                "(" + DEF.GetPreAlign1.x.ToString("F3") + "," + DEF.GetPreAlign1.y.ToString("F3") + "/" + DEF.GetPreAlign2.x.ToString("F3") + "," + DEF.GetPreAlign2.y.ToString("F3") + ")" + '\n' +
                "Ref Center : " + DEF.TeachingCenter.x.ToString("F3") + "," + DEF.TeachingCenter.y.ToString("F3") + "," + DEF.TeachingCenter.t.ToString("F3") + '\n' + 
                "Bar center : " + DEF.BarCenter.x.ToString("F3") + "," + DEF.BarCenter.y.ToString("F3") + "," + DEF.BarCenter.t.ToString("F3");

            if (PreAlignOffsetView) {
                PreAlignOffsetView = false;
                OptionData_View();
            }

            LB_BAR_INFO.Text = CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? "SMALL BAR" : "LARGE BAR";
            lbPreAlign.BackColor = CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use ? Color.Lime : Color.DarkOliveGreen;

            btnLowcameraPointReset1.Enabled = SelectCam == (int)eCAM.MappingLow;

            lbAIEngine.ForeColor = CMC.Is[CMC.UseAI] == (int)eUSE.Use ? Color.Lime : Color.White;

            lbVisionDisplayMoveInfo.Text = CStr.Is[CStr.OPVisionDisplyMoveInfo];

            lbAiEngineCenterMove.BackColor = CBit.Is[CBit.AiMarkPitchMove] ? Color.Lime : Color.DarkOliveGreen;

            lbTestProbe.Visible = CBit.Is[CBit.ProbeMeasureMode];

            button1.Visible = false; // OP 테스트 버튼!!
            if (bVIEW) bVIEW = false;
        }

        private void ManualAlign_ThetaAlignTest_Click(object sender, EventArgs e)
        {
            if (DATA_.bMF) return;
            btn = (Button)sender;
            int mtY;
            int mtZ;
            double LensOffsetX = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceX] : 0;
            double LensOffsetY = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceY] : 0;

            if (SelectCam == (int)eCAM.Mapping || SelectCam == (int)eCAM.MappingLow)
            {
                mtY = CM.AlignY;
                mtZ = CM.AlignZ;
            }
            else if (SelectCam == (int)eCAM.Spindle1)
            {
                mtY = CM.SpindleY1;
                mtZ = CM.SpindleZ1;
            }
            else if (SelectCam == (int)eCAM.Spindle2)
            {
                mtY = CM.SpindleY2;
                mtZ = CM.SpindleZ2;
            }
            else
            {
                string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "프리얼라인 카메라에서는 얼라인 테스트 할 수 없습니다 !" : "You can not perform an alignment test on a pre-aligned camera!";
                MessageBox.Show(sLmsg);
                return;
            }

            if (btn.Name == "btnThetaStart_Set")
            {
                FileWR_.WriteMCPara(CMC.ThAlignStartX, CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition + LensOffsetX);
                FileWR_.WriteMCPara(CMC.ThAlignStartY, CM.STS[mtY].CurrentPosition + LensOffsetY);
                FileWR_.WriteMCPara(CMC.ThAlignStartT, CM.STS[CM.StageT[DICING_.curStage]].CurrentPosition);
                FileWR_.WriteMCPara(CMC.ThAlignStartZ, CM.STS[mtZ].CurrentPosition);
            }
            else if (btn.Name == "btnThetaEnd_Set")
            {
                FileWR_.WriteMCPara(CMC.ThAlignEndX, CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition + LensOffsetX);
                FileWR_.WriteMCPara(CMC.ThAlignEndY, CM.STS[mtY].CurrentPosition + LensOffsetY);
                FileWR_.WriteMCPara(CMC.ThAlignEndT, CM.STS[CM.StageT[DICING_.curStage]].CurrentPosition);
                FileWR_.WriteMCPara(CMC.ThAlignEndZ, CM.STS[mtZ].CurrentPosition);
            }
        }

        private void View_1DCalibration_Click(object sender, EventArgs e)
        {
            OPTION_MANUAL_ALIGN.SelectedIndex = 1;
            tmr1DCal.Enabled = true;
        } // 1D 보정 테이블 테스트

        private void btnIniReference_Click(object sender, EventArgs e)
        {
            if (DICING_.curStage == (int)eTable.Stage1)
            {
                DEF.dXYTZRefPos.X = CM.STS[CM.TableX1].CurrentPosition;
                DEF.dXYTZRefPos.T = CM.STS[CM.TableT1].CurrentPosition;
            }
            else
            {
                DEF.dXYTZRefPos.X = CM.STS[CM.TableX2].CurrentPosition;
                DEF.dXYTZRefPos.T = CM.STS[CM.TableT2].CurrentPosition;
            }
            DEF.dXYTZRefPos.Y1 = CM.STS[CM.SpindleY1].CurrentPosition;
            DEF.dXYTZRefPos.Y2 = CM.STS[CM.SpindleY2].CurrentPosition;
            DEF.dXYTZRefPos.Y3 = CM.STS[CM.AlignY].CurrentPosition;
            DEF.dXYTZRefPos.Z1 = CM.STS[CM.SpindleZ1].CurrentPosition;
            DEF.dXYTZRefPos.Z2 = CM.STS[CM.SpindleZ2].CurrentPosition;
            DEF.dXYTZRefPos.Z3 = CM.STS[CM.AlignZ].CurrentPosition;
        }

        private void lblInfoHairLineCutPosition_Click(object sender, EventArgs e)
        {
            string[] sName = { "BLADE CUT DEPTH", "DICING CUTTING X DIR LENGTH", "DICING CUTTING X DIR SPEED" };
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            int iNum = int.Parse(lbl.Tag.ToString());
            UTIL_.OpenKeypad_Label(sName[iNum], ref lbl, false);
            lbl.BackColor = Color.White;
            FileWR_.WriteMCPara(lbl.TabIndex, double.Parse(lbl.Text));
        }

        private void swManual_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.DRY || DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) return;
            Button btn = (Button)sender;
            int iNum = btn.TabIndex;
            string ss = btn.Text;
            string name = "";
            string[] sArr = ss.Split('\n');
            string[] mTemp;
            for (int i = 0; i < sArr.Length; i++) {
                mTemp = sArr[i].Split('\r');
                for (int j = 0; j < mTemp.Length; j++) { name += mTemp[j]; }
            }
            DATA_.iMANUAL.Label = name;
            DATA_.iMANUAL.bBUTTON = true;
            DATA_.iMANUAL.bLABEL = false; 
            if (btn.Name == "btnMappingLAutoCalibration" || btn.Name == "btnMappingAutoCalibation" || btn.Name == "btnSpindle1AutoCalibration" || btn.Name == "btnSpindle2AutoCalibration") {
                // cal 진행 여부 메시지 추가!!!
                string msg = btn.Tag.ToString();
                if (!UTIL_.PrintMassage(msg, false, false)) return;
            }
            DEF.manualBackColor = Color.LightGray;
            switch (iNum)
            {
                case MN.StageLoadingUnloadngPos:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    break;

                case MN.MoveMarkPosition:
                    C.Cam.Grab_Live(true);
                    if (SelectCam == (int)eCAM.MappingLow) { } //저배율 시에는 
                    else {
                        tabCAM.SelectedTab = tabCAM.TabPages[sMappingCamView];
                        SelectCam = (int)eCAM.Mapping;
                    }
                    if (btn.Name == "btnMoveFirstMarkPos") DATA_.iMANUAL.bool_1 = true;
                    else DATA_.iMANUAL.bool_1 = false;
                    DATA_.iMANUAL.int_1 = SelectCam;
                    btnWarpageSensorCenter.Enabled = false;
                    btnWarpageSensorCenter1.Enabled = false;
                    break;
                case MN.MoveStageCenter:
                    C.Cam.Grab_Live(true);
                    DATA_.iMANUAL.int_1 = SelectCam;
                    break;
                case MN.MoveMappingCamView:
                    C.Cam.Grab_Live(true);
                    if (btn.Name == "btnMoveLowcamera") {
                        SelectCam = (int)eCAM.MappingLow;
                        DATA_.iMANUAL.int_1 = SelectCam;
                        tabCAM.SelectedTab = tabCAM.TabPages[sMappingLCamView];
                    }
                    else {
                        SelectCam = (int)eCAM.Mapping;
                        DATA_.iMANUAL.int_1 = SelectCam;
                        tabCAM.SelectedTab = tabCAM.TabPages[sMappingCamView];
                    }
                    break;

                case MN.StageCenter:
                    if (rbnMappingCam.Checked) DATA_.iMANUAL.int_1 = (int)eCAM.Mapping;
                    else if (rbnSpindle1Cam.Checked) DATA_.iMANUAL.int_1 = (int)eCAM.Spindle1;
                    else DATA_.iMANUAL.int_1 = (int)eCAM.Spindle2;
                    DATA_.iMANUAL.int_2 = DICING_.curStage;
                    btnWarpageSensorCenter.Enabled = false;
                    btnWarpageSensorCenter1.Enabled = false;
                    break;
                case MN.CamZFocus:
                case MN.CamZAutoFocus: // 카메라 Z AXIS AutoFocus
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    DATA_.iMANUAL.int_2 = DICING_.curGroup;
                    DATA_.iMANUAL.int_3 = DICING_.curCh;
                    DATA_.iMANUAL.int_4 = SelectCam;
                    DATA_.iMANUAL.int_5 = (SelectCam == (int)eCAM.Mapping && tbMappingOption.SelectedTab == tbMappingOption.TabPages["CenterOffsetMark"]) ? 1 : 0;
                    break;

                case MN.AlignMarkCenter:
                    if (btn.Name == "btnGoMappingMkPos0") CHK_MAPPING_KERF_LIGHT.Checked = false;
                    DATA_.iMANUAL.int_2 = SelectCam;
                    DATA_.iMANUAL.int_3 = DICING_.curStage;
                    DATA_.iMANUAL.int_4 = DICING_.curCh;
                    DATA_.iMANUAL.int_5 = btn.Name == "btnGoCenterOffsetMkPos0" ? 1 : 0;
                    break;

                case MN.MoveAlingPoint:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    DATA_.iMANUAL.iMT1 = mtCurY;
                    DATA_.iMANUAL.iMT2 = mtCurZ;
                    DATA_.iMANUAL.bool_1 = true;

                    double OffsetX = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceX] : 0;
                    double OffsetY = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceY] : 0;
                    double OffsetZ = SelectCam == (int)eCAM.MappingLow ? CMC.Is[CMC.MappingHighLowScaleCamDistanceZ] : 0;
                    if (btn.Name == "btnThetaStartPos") {
                        DATA_.iMANUAL.double_1 = CMC.Is[CMC.ThAlignStartX] - OffsetX;
                        DATA_.iMANUAL.double_2 = CMC.Is[CMC.ThAlignStartY] - OffsetY;
                        DATA_.iMANUAL.double_3 = CMC.Is[CMC.ThAlignStartZ] - OffsetZ;
                        DATA_.iMANUAL.double_4 = CMC.Is[CMC.ThAlignStartT];
                    }
                    else {
                        DATA_.iMANUAL.double_1 = CMC.Is[CMC.ThAlignEndX] - OffsetX;
                        DATA_.iMANUAL.double_2 = CMC.Is[CMC.ThAlignEndY] - OffsetY;
                        CMC.Is[CMC.ThAlignEndT] = CMC.Is[CMC.ThAlignStartT];
                        DATA_.iMANUAL.double_3 = CMC.Is[CMC.ThAlignEndZ] - OffsetZ;
                        DATA_.iMANUAL.double_4 = CMC.Is[CMC.ThAlignEndT];
                    }
                    break;
                case MN.RunAngleAlign:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    DATA_.iMANUAL.int_2 = VISION_.SelectCamera; //(int)enmCAM.MappingCam; 
                    DATA_.iMANUAL.int_3 = int.Parse(tbtRepeatCnt.Text);
                    DATA_.iMANUAL.int_4 = DICING_.curCh;
                    DATA_.iMANUAL.bool_1 = cbx2PointAlign.Checked; //true;
                    break;

                case MN.Run1DCal:
                    if (btn.Name == "btn1DStartPosition") {
                        CBit.Is[CBit.Manual1DClose] = true;
                        CBit.Is[CBit.Manual1DFirst] = true;
                        CBit.Is[CBit.Manual1DStop] = false;
                        CBit.Is[CBit.Manual1DRunning] = false;
                    }
                    if (btn.Name == "btn1DStartRun") {
                        if (CBit.Check(CBit.Manual1DStop)) return;
                        CBit.Is[CBit.Manual1DRunning] = true;
                        CBit.Is[CBit.Manual1DFirst] = false;
                        CBit.Check(CBit.Manual1DClose);
                    }
                    DATA_.iMANUAL.int_2 = cbxSelectStage.SelectedIndex; // InfoDicing.currStageNum; 
                    DATA_.iMANUAL.int_3 = cbxSelectCAM.SelectedIndex;
                    Set_ChartInit();
                    break;

                case MN.HairLineCutting:
                    if (!(SelectCam == (int)eCAM.Spindle1) && !(SelectCam == (int)eCAM.Spindle2)) {
                        DATA_.iMANUAL.Message = DATA_.MCLanguage == (int)eLanguage.Korea ? "카메라 선택이 되어 있지 않습니다 ! (스핀들 카메라 선택 후 진행 하셔야 합니다.)" : "Camera is not selected! (Choose a spindle camera for hairline operation!)";
                        MessageBox.Show(DATA_.iMANUAL.Message);
                        return;
                    }
                    if (rdoSpindel1.Checked) {
                        if (SelectCam != (int)eCAM.Spindle1) {
                            DATA_.iMANUAL.Message = DATA_.MCLanguage == (int)eLanguage.Korea ? "스핀들 1 카메라 선택 후 진행 하셔야 합니다." : "Spindle1 camera is not selected!";
                            MessageBox.Show(DATA_.iMANUAL.Message);
                            return;
                        }
                        iSelectHairLineSpindle = (int)eSpindle.Sp1;
                    }
                    else {
                        if (SelectCam != (int)eCAM.Spindle2) {
                            DATA_.iMANUAL.Message = DATA_.MCLanguage == (int)eLanguage.Korea ? "스핀들 2 카메라 선택 후 진행 하셔야 합니다." : "Spindle2 camera is not selected!";
                            MessageBox.Show(DATA_.iMANUAL.Message);
                            return;
                        }
                        iSelectHairLineSpindle = (int)eSpindle.Sp2;
                    }
                    CurMT();
                    DATA_.iMANUAL.int_2 = SelectCam; //InfoDicing.currStageNum;
                    DATA_.iMANUAL.int_3 = DICING_.curStage;
                    DATA_.iMANUAL.int_4 = iSelectHairLineSpindle;
                    DATA_.iMANUAL.double_1 = double.Parse(lblSetBladeSpindleSpeed.Text);
                    CMC.Is[CMC.HairLineCutXPitch] = double.Parse(lblSetBladeDicingCuttingX_Pitch.Text);
                    CMC.Is[CMC.HairLineCutXSpeed] = double.Parse(lblSetBladeDicingCuttingX_Speed.Text);
                    CMC.Is[CMC.HairLineCutDepth] = double.Parse(lblSetBladeCutDepth.Text);
                    break;

                case MN.MappingCamCuttingAlign://1010:
                    if (!DATA_.bBD && (DICING_.curStage == (int)eTable.Stage1) && (!CDI.Is[CDI.AI_STAGE1_WORK_VAC])) {
                        CE.On(CE.eStage1VacuumOver);
                        return;
                    }
                    if (!DATA_.bBD && (DICING_.curStage == (int)eTable.Stage2) && (!CDI.Is[CDI.AI_STAGE2_WORK_VAC])) {
                        CE.On(CE.eStage2VacuumOver);
                        return;
                    }
                    F.Operator.tabCAM.SelectedTab = tabCAM.TabPages[sMappingCamView]; //얼라인시 매핑카메라로 하기 
                    CInt.Is[CInt.ManualUseSelectCh] = DICING_.curCh;
                    DATA_.iMANUAL.int_2 = DICING_.curStage;
                    break;

                case MN.RunSawing://1011:
                    DATA_.iMANUAL.int_2 = DICING_.curStage;
                    CInt.Is[CInt.ManualUseSelectCh] = DICING_.curCh;
                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.NotUse) {
                        DATA_.iMANUAL.Message = "Vision Skip Manual Align ? ";
                        if (!UTIL_.PrintMassage(DATA_.iMANUAL.Message, false, false)) return;
                    }// 비전스킵

                    if (!DATA_.bBD && CDO.Is[CDO.StageWork1Vac[DICING_.curStage]] && !CDI.Is[CDI.StageWorkVac[DICING_.curStage]]) {
                        CE.On(CE.StageVacFail[DICING_.curStage]);
                        return;
                    }
                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use && CMD.Is[CMD.SpCamStandardMarkSerching] == (int)eSpCam.All) {
                        CBit.Is[CBit.ChuckCenterAutoCheck[DICING_.curStage]] = true;
                    }
                    break;

                case MN.SheetPickUpPreAlignPlace: //1019:
                    DATA_.iMANUAL.int_2 = DICING_.curStage;
                    if (DICING_.curStage == (int)eTable.Stage1) {
                        if (CDO.Is[CDO.STAGE1_WORK1_VCM] && CDI.Is[CDI.AI_STAGE1_WORK_VAC]) {
                            CE.On(CE.eStage1VacuumOver);
                            return;
                        }
                    }
                    if (DICING_.curStage == (int)eTable.Stage2) {
                        if (CDO.Is[CDO.STAGE2_WORK1_VCM] && CDI.Is[CDI.AI_STAGE2_WORK_VAC]) {
                            CE.On(CE.eStage2VacuumOver);
                            return;
                        }
                    }
                    break;

                case MN.MoveMappingCamCheckPoint:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    DATA_.iMANUAL.int_2 = (int)eCAM.Mapping;
                    DATA_.iMANUAL.bool_1 = ChkUseMappingCamCheckPointZAxisMove.Checked;
                    tabCAM.SelectedTab = tabCAM.TabPages[sMappingCamView];
                    break;
                case MN.MappingCamMarkView:
                    if (SelectCam == (int)eCAM.PreAlign || SelectCam == (int)eCAM.MappingLow) return;
                    DATA_.iMANUAL.int_1 = SelectCam; // 보고 있는 카메라 
                    DATA_.iMANUAL.int_2 = DICING_.curStage;
                    DATA_.iMANUAL.int_3 = (int)eCAM.Mapping;
                    DATA_.iMANUAL.int_4 = DICING_.GroupCnt;
                    DATA_.iMANUAL.int_5 = DICING_.curCh;
                    DATA_.iMANUAL.int_6 = rdoSpindel1.Checked ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
                    tabCAM.SelectedTab = tabCAM.TabPages[sMappingCamView];
                    break;
                case MN.SpindleCamMarkView:
                    if (SelectCam == (int)eCAM.PreAlign || SelectCam == (int)eCAM.MappingLow) return;
                    if (tabCAM.SelectedTab == tabCAM.TabPages[sMappingCamView])
                        Camera_Position_Reset(); //스핀들 위치 이송하기전에 위치가 매핑카메라 H이면 제로 리셋 

                    DATA_.iMANUAL.int_1 = SelectCam; // 보고 있는 카메라 
                    DATA_.iMANUAL.int_2 = DICING_.curStage;
                    DATA_.iMANUAL.int_3 = rdoSpindel1.Checked ? (int)eCAM.Spindle1 : (int)eCAM.Spindle2;
                    DATA_.iMANUAL.int_4 = DICING_.GroupCnt;
                    DATA_.iMANUAL.int_5 = DICING_.curCh;
                    DATA_.iMANUAL.int_6 = rdoSpindel1.Checked ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
                    tabCAM.SelectedTab = rdoSpindel1.Checked ? tabCAM.TabPages[sSpindle1CamView] : tabCAM.TabPages[sSpindle2CamView];
                    break;

                case MN.SpindleCamLineView:
                    DATA_.iMANUAL.int_1 = DICING_.curGroup;
                    if ((SelectCam == (int)eCAM.Mapping) || (SelectCam == (int)eCAM.MappingLow) || (SelectCam == (int)eCAM.PreAlign))
                        DATA_.iMANUAL.int_2 = DICING_.curCh;
                    else {
                        if ((DICING_.curStage == (int)eTable.Stage1) && CBit.Is[CBit.St1DicingStart]) DATA_.iMANUAL.int_2 = CInt.Is[CInt.CurCh1];
                        else if ((DICING_.curStage == (int)eTable.Stage2) && CBit.Is[CBit.St2DicingStart]) DATA_.iMANUAL.int_2 = CInt.Is[CInt.CurCh2];
                        else DATA_.iMANUAL.int_2 = DICING_.curCh;
                    }
                    DATA_.iMANUAL.int_3 = btn.Name == "btnSP1Move" ? int.Parse(lblSP1ViewCnt.Text) : int.Parse(lblSP2ViewCnt.Text);
                    DATA_.iMANUAL.int_4 = btn.Name == "btnSP1Move" ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
                    DATA_.iMANUAL.int_5 = (int)eDicingMode.Dual;

                    if (DICING_.curStage == (int)eTable.Stage1) {
                        if (DICING_.DualCutMode[(int)eTable.Stage1, DATA_.iMANUAL.int_2] == (int)eCuttingMode.Z1 || DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z2) {
                            if (DATA_.iMANUAL.int_3 > DICING_.Saw[DATA_.iMANUAL.int_2].Total + DICING_.Saw[DATA_.iMANUAL.int_2].AddFirst + DICING_.Saw[DATA_.iMANUAL.int_2].AddLast - 1) return;
                        }
                        else {
                            if (DATA_.iMANUAL.int_4 == (int)eSpindle.Sp1) {
                                if (!(DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP1Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP1End - 1 >= DATA_.iMANUAL.int_3)) return;
                            }
                            else {
                                if (!(DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP2Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP2End - 1 >= DATA_.iMANUAL.int_3)) return;
                            }
                        }
                        DATA_.iMANUAL.int_6 = DICING_.DualCutMode[(int)eTable.Stage1, DATA_.iMANUAL.int_2];
                    }
                    else {
                        if (DICING_.DualCutMode[(int)eTable.Stage1, DATA_.iMANUAL.int_2] == (int)eCuttingMode.Z1 || DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z2) {
                            if (DATA_.iMANUAL.int_3 > DICING_.Saw[DATA_.iMANUAL.int_2].Total + DICING_.Saw[DATA_.iMANUAL.int_2].AddFirst + DICING_.Saw[DATA_.iMANUAL.int_2].AddLast - 1) return;
                        }
                        else {
                            if (DATA_.iMANUAL.int_4 == (int)eSpindle.Sp1) {
                                if (!(DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP1Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP1End - 1 >= DATA_.iMANUAL.int_3)) return;
                            }
                            else {
                                if (!(DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP2Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2].SP2End - 1 >= DATA_.iMANUAL.int_3)) return;
                            }
                        }
                        DATA_.iMANUAL.int_6 = DICING_.DualCutMode[(int)eTable.Stage1, DATA_.iMANUAL.int_2];
                    }
                    if (DATA_.iMANUAL.int_4 == (int)eSpindle.Sp1) {
                        CBit.Is[CBit.CutStopSp1Cam] = true;
                        iSelectHairLineSpindle = (int)eSpindle.Sp1;
                    }
                    else {
                        CBit.Is[CBit.CutStopSp2Cam] = true;
                        iSelectHairLineSpindle = (int)eSpindle.Sp2;
                    }
                    CBit.Is[CBit.HairlineSuccess] = true;
                    break;

                case MN.MappingCamCuttingLineView:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    DATA_.iMANUAL.int_2 = DICING_.curCh;
                    DATA_.iMANUAL.int_3 = int.Parse(lblMappingViewCnt.Text);
                    if (DATA_.iMANUAL.int_3 < 0) {
                        MessageBox.Show("You must enter a mapping counter.");
                        return;
                    }
                    if (DATA_.iMANUAL.int_3 > (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1)) {
                        DATA_.iMANUAL.int_3 = (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1);
                        lblMappingViewCnt.Text = DATA_.iMANUAL.int_3.ToString();
                    }
                    DATA_.iMANUAL.bool_1 = chkMappingLineCenterView.Checked;
                    CBit.Is[CBit.MappingCam] = true;
                    break;

                case MN.ManualKerfMeasurement:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    DATA_.iMANUAL.int_2 = DICING_.curCh;
                    DATA_.iMANUAL.int_3 = int.Parse(lblSP1ViewCnt.Text);
                    DATA_.iMANUAL.int_4 = int.Parse(lblSP2ViewCnt.Text);
                    DATA_.iMANUAL.int_5 = SelectCam;
                    if (DATA_.iMANUAL.int_3 > (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1) || DATA_.iMANUAL.int_4 > (DICING_.Saw[DICING_.curCh].Total + DICING_.Saw[DICING_.curCh].AddFirst + DICING_.Saw[DICING_.curCh].AddLast - 1))
                    {
                        MessageBox.Show("You must enter a cutting line counter.");
                        return;
                    }
                    if (SelectCam == (int)eCAM.Mapping) CHK_MAPPING_KERF_LIGHT.Checked = true;
                    break;

                case MN.CurMappingCamCuttingLine:
                case MN.CurSp1CamCuttingLine:
                case MN.CurSp2CamCuttingLine:
                    if (CBit.Is[CBit.St1DicingRunning])
                    {
                        DATA_.iMANUAL.int_1 = (int)eTable.Stage1;
                        DATA_.iMANUAL.int_2 = CInt.Is[CInt.CurCh1];
                        if (iNum == MN.CurMappingCamCuttingLine)
                        {
                            if (rdoSpindel1.Checked) DATA_.iMANUAL.int_3 = CInt.Is[CInt.St1Sp1CurCut];
                            else DATA_.iMANUAL.int_3 = CInt.Is[CInt.St1Sp2CurCut];
                        }
                        else if (iNum == MN.CurSp1CamCuttingLine) DATA_.iMANUAL.int_3 = CInt.Is[CInt.St1Sp1CurCut];
                        else DATA_.iMANUAL.int_3 = CInt.Is[CInt.St1Sp2CurCut];
                    }
                    else if (CBit.Is[CBit.St2DicingRunning])
                    {
                        DATA_.iMANUAL.int_1 = (int)eTable.Stage2;
                        DATA_.iMANUAL.int_2 = CInt.Is[CInt.CurCh2];
                        if (iNum == MN.CurMappingCamCuttingLine)
                        {
                            if (rdoSpindel1.Checked) DATA_.iMANUAL.int_3 = CInt.Is[CInt.St2Sp1CurCut];
                            else DATA_.iMANUAL.int_3 = CInt.Is[CInt.St2Sp2CurCut];
                        }
                        else if (iNum == MN.CurSp1CamCuttingLine) DATA_.iMANUAL.int_3 = CInt.Is[CInt.St2Sp1CurCut];
                        else DATA_.iMANUAL.int_3 = CInt.Is[CInt.St2Sp2CurCut];
                    }
                    else break;

                    DATA_.iMANUAL.int_5 = DICING_.DualCutMode[DATA_.iMANUAL.int_1, DATA_.iMANUAL.int_2];
                    if (iNum == MN.CurMappingCamCuttingLine)
                    {
                        if (rdoSpindel1.Checked) DATA_.iMANUAL.int_4 = (int)eSpindle.Sp1;
                        else DATA_.iMANUAL.int_4 = (int)eSpindle.Sp2;
                        tabCAM.SelectedTab = tabCAM.TabPages[sMappingCamView];
                    }
                    else if (iNum == MN.CurSp1CamCuttingLine)
                    {
                        DATA_.iMANUAL.int_4 = (int)eSpindle.Sp1;
                        tabCAM.SelectedTab = tabCAM.TabPages[sSpindle1CamView];
                        CBit.Is[CBit.HairlineSuccess] = true;
                    }
                    else
                    {
                        DATA_.iMANUAL.int_4 = (int)eSpindle.Sp2;
                        tabCAM.SelectedTab = tabCAM.TabPages[sSpindle2CamView];
                        CBit.Is[CBit.HairlineSuccess] = true;
                    }
                    break;

                case MN.RunLaser0PointPos:
                case MN.RunWarpageSensorCenter:
                case MN.RunWarpageSensorCenter1:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    btnWarpageSensorCenter.Enabled = true;
                    btnWarpageSensorCenter1.Enabled = true;
                    break;

                case MN.AutoCamCal:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    if (btn.Name == "btnMappingLAutoCalibration")   DATA_.iMANUAL.int_2 = (int)eCAM.MappingLow;
                    if (btn.Name == "btnMappingAutoCalibation")     DATA_.iMANUAL.int_2 = (int)eCAM.Mapping;
                    if (btn.Name == "btnSpindle1AutoCalibration")   DATA_.iMANUAL.int_2 = (int)eCAM.Spindle1;
                    if (btn.Name == "btnSpindle2AutoCalibration")   DATA_.iMANUAL.int_2 = (int)eCAM.Spindle2;
                    if (btn.Name == "btPreAlignAutoCalibration")    DATA_.iMANUAL.int_2 = (int)eCAM.PreAlign;
                    DATA_.iMANUAL.int_3 = DICING_.curCh;
                    break;

                case MN.LDPkrPreAlignTrainPos:
                    if (btn.Name == "btnMovePreAlignFind1Pos") DATA_.iMANUAL.strSelect = "first";
                    if (btn.Name == "btnMovePreAlignFind2Pos") DATA_.iMANUAL.strSelect = "second";
                    break;


                case MN.PreAlignTest:
                    DATA_.iMANUAL.int_1 = DICING_.curStage;
                    break;

                default: break;
            }
            UTIL_.RunManual(iNum, DATA_.iMANUAL.Label);
            try { SUBFRM_.gManualRepeat.lbManualName.Text = name; }
            catch (Exception ex) { LogWR_.SaveLogException("FRMManual->swManual_Click", ex); }

            LogWR_.SaveLogManual(name, "MANUAL-RUN");
        }

        private void lblNumLineView_Click(object sender, EventArgs e)
        {
            string[] sName = { "SPINDLE1 LINE", "SPINDLE2 LINE", "MAPPING CAM" };
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            int iNum = int.Parse(lbl.Tag.ToString());
            UTIL_.OpenKeypad_Label(sName[iNum], ref lbl, false);
            lbl.BackColor = Color.White;
        }

        private void btnLineView_Click(object sender, EventArgs e)
        {
            if (DATA_.bMF) return;
            btn = (Button)sender;
            int iNum = btn.TabIndex;
            DATA_.iMANUAL.int_1 = DICING_.curGroup;
            LogWR_.DebugPrint("CUR CHANAL = " + DICING_.curCh.ToString());

            if ((SelectCam == (int)eCAM.Mapping) || (SelectCam == (int)eCAM.MappingLow) || (SelectCam == (int)eCAM.PreAlign))
                DATA_.iMANUAL.int_2 = DICING_.curCh;
            else
            {
                if ((DICING_.curStage == (int)eTable.Stage1) && CBit.Is[CBit.St1DicingStart]) DATA_.iMANUAL.int_2 = CInt.Is[CInt.CurCh1];
                else if ((DICING_.curStage == (int)eTable.Stage2) && CBit.Is[CBit.St2DicingStart]) DATA_.iMANUAL.int_2 = CInt.Is[CInt.CurCh2];
                else DATA_.iMANUAL.int_2 = DICING_.curCh;
            }
            long nowCh = DATA_.iMANUAL.int_2;
            DATA_.iMANUAL.int_3 = btn.Name == "btnSP1Move" ? int.Parse(lblSP1ViewCnt.Text) : int.Parse(lblSP2ViewCnt.Text);
            DATA_.iMANUAL.int_4 = btn.Name == "btnSP1Move" ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
            DATA_.iMANUAL.int_5 = (int)eDicingMode.Dual;
            LogWR_.DebugPrint("CUR STAGE NUM = " + DICING_.curStage.ToString() + " CH = " + nowCh.ToString());
            if (DICING_.curStage == (int)eTable.Stage1)
            {
                if (DICING_.DualCutMode[(int)eTable.Stage1, nowCh] == (int)eCuttingMode.Z1 || DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z2)
                {
                    if (DATA_.iMANUAL.int_3 > DICING_.Saw[nowCh].Total + DICING_.Saw[nowCh].AddFirst + DICING_.Saw[nowCh].AddLast - 1) return;
                }
                else
                {
                    if (DATA_.iMANUAL.int_4 == (int)eSpindle.Sp1)
                    {
                        if (!(DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, nowCh].SP1Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, nowCh].SP1End - 1 >= DATA_.iMANUAL.int_3)) return;
                    }
                    else
                    {
                        if (!(DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, nowCh].SP2Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage1, DATA_.iMANUAL.int_1, nowCh].SP2End - 1 >= DATA_.iMANUAL.int_3)) return;
                    }
                }
                DATA_.iMANUAL.int_6 = DICING_.DualCutMode[(int)eTable.Stage1, nowCh];
            }
            else
            {
                if (DICING_.DualCutMode[(int)eTable.Stage1, nowCh] == (int)eCuttingMode.Z1 || DICING_.DualCutMode[(int)eTable.Stage1, DICING_.curCh] == (int)eCuttingMode.Z2)
                {
                    if (DATA_.iMANUAL.int_3 > DICING_.Saw[nowCh].Total + DICING_.Saw[nowCh].AddFirst + DICING_.Saw[nowCh].AddLast - 1) return;
                }
                else
                {
                    if (DATA_.iMANUAL.int_4 == (int)eSpindle.Sp1)
                    {
                        if (!(DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, nowCh].SP1Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, nowCh].SP1End - 1 >= DATA_.iMANUAL.int_3)) return;
                    }
                    else
                    {
                        if (!(DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, nowCh].SP2Start <= DATA_.iMANUAL.int_3 && DICING_.Result.Cut[(int)eTable.Stage2, DATA_.iMANUAL.int_1, nowCh].SP2End - 1 >= DATA_.iMANUAL.int_3)) return;
                    }
                }
                DATA_.iMANUAL.int_6 = DICING_.DualCutMode[(int)eTable.Stage2, nowCh];
            }
            if (DATA_.iMANUAL.int_4 == (int)eSpindle.Sp1)
            {
                CBit.Is[CBit.CutStopSp1Cam] = true;
                iSelectHairLineSpindle = (int)eSpindle.Sp1;
            }
            else
            {
                CBit.Is[CBit.CutStopSp2Cam] = true;
                iSelectHairLineSpindle = (int)eSpindle.Sp2;
            }
            CBit.Is[CBit.HairlineSuccess] = true;
            btn.BackColor = Color.Lime; ;
            UTIL_.RunManual(iNum, "[btnLineView_Click] HAIRLINE VIEW");
            btn.BackColor = Color.White; ;
        }

        public void SoftMTSpeed(int mt, ref double Spd)
        {
            if (rbtnHigh.Checked) Spd = CM.SoftData[mt].JogHighSpd;
            else if (rbtnMid.Checked) Spd = CM.SoftData[mt].JogMiddleSpd;
            else Spd = CM.SoftData[mt].JogLowSpd;
        }
        private void btnMTStop_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            CurMT();
            CAXM.AxmMoveEStop(mtCurX);
            CAXM.AxmMoveEStop(mtCurZ);
            CAXM.AxmMoveEStop(mtCurY);
            CAXM.AxmMoveEStop(mtCurTh);
        }
        private void swJogMoveStop_MoseUp(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || nJogMode == (int)eJogMode.Pitch) return;
            LAB_.SStop(CurJogAxis, "FRMMTSelect -> swJog_MouseUp");
        }

        private void btnJogZCcw_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            CurJogAxis = mtCurZ;
            if (!CM.STS[mtCurZ].bSvOn) return;
            double JogSpd = CM.SoftData[mtCurZ].JogLowSpd;
            if (JogSpd > 10) JogSpd = 10;
            double PitchPos = double.Parse(lblZPitch.Text);
            if (PitchPos > 5) PitchPos = 5;
            lblZPitch.Text = PitchPos.ToString();
            if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCcw(mtCurZ, JogSpd, PitchPos);
            else LAB_.JogCcw(mtCurZ, JogSpd);
        }
        private void btnJogZCw_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            CurJogAxis = mtCurZ;
            if (!CM.STS[mtCurZ].bSvOn) return;
            double dCamPosZ = CM.STS[mtCurZ].CurrentPosition;
            if ((mtCurZ == CM.SpindleZ1) || (mtCurZ == CM.SpindleZ2)) {
                int nSP = mtCurZ == CM.SpindleZ1 ? (int)eSpindle.Sp1 : (int)eSpindle.Sp2;
                dCamPosZ = INTERLOCK.SPZMoveInterLockCheck(DICING_.curStage, nSP, dCamPosZ);
                if (dCamPosZ < CM.STS[mtCurZ].CurrentPosition) return; //안전 인터락 
            }

            double JogSpd = CM.SoftData[mtCurZ].JogLowSpd;
            if (JogSpd > 10) JogSpd = 10;
            double PitchPos = double.Parse(lblZPitch.Text);
            if (PitchPos > 5) PitchPos = 5;
            lblZPitch.Text = PitchPos.ToString();
            if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCw(mtCurZ, JogSpd, PitchPos);
            else LAB_.JogCw(mtCurZ, JogSpd);
        }
        private void btnJogYCCW_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            CurMT();
            CurJogAxis = mtCurX;
            if (!CM.STS[mtCurX].bSvOn) return;
            double JogSpd = 0;
            SoftMTSpeed(mtCurX, ref JogSpd);
            double PitchPos = double.Parse(lblXPitch.Text);
            if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCcw(mtCurX, JogSpd, PitchPos);
            else LAB_.JogCcw(mtCurX, JogSpd);
        }
        private void btnJogYCW_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            CurMT();
            CurJogAxis = mtCurX;
            if (!CM.STS[mtCurX].bSvOn) return;
            double JogSpd = 0;
            SoftMTSpeed(mtCurX, ref JogSpd);
            double PitchPos = double.Parse(lblXPitch.Text);
            if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCw(mtCurX, JogSpd, PitchPos);
            else LAB_.JogCw(mtCurX, JogSpd);
        }
        private void btnJogXCW_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            Teaching_YMove(true);
        }
        private void tnJogXCCW_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            Teaching_YMove(false);
        }
        private void Teaching_YMove(bool Up)
        {
            CurMT();
            CurJogAxis = mtCurY;
            if (!CM.STS[mtCurY].bSvOn) return;
            double JogSpd = 0;
            SoftMTSpeed(mtCurY, ref JogSpd);
            double PitchPos = double.Parse(lblYPitch.Text);

            if (Up == true) {
                if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCw(mtCurY, JogSpd, PitchPos); // 피치 이송 명령
                else LAB_.JogCw(mtCurY, JogSpd);
            }
            else {
                if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCcw(mtCurY, JogSpd, PitchPos);
                else LAB_.JogCcw(mtCurY, JogSpd);
            }
        }
        private void btnJogTCCW_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            CurMT();
            CurJogAxis = mtCurTh;
            if (!CM.STS[mtCurTh].bSvOn) return;
            double JogSpd = 0;
            SoftMTSpeed(mtCurTh, ref JogSpd);
            double PitchPos = double.Parse(lblTPitch.Text);
            if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCcw(mtCurTh, JogSpd, PitchPos);
            else LAB_.JogCcw(mtCurTh, JogSpd);
        }
        private void btnJogTCW_MouseDown(object sender, MouseEventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            CurMT();
            CurJogAxis = mtCurTh;
            if (!CM.STS[mtCurTh].bSvOn) return;
            double JogSpd = 0;
            SoftMTSpeed(mtCurTh, ref JogSpd);
            double PitchPos = double.Parse(lblTPitch.Text);
            if (nJogMode == (int)eJogMode.Pitch) LAB_.PitchCw(mtCurTh, JogSpd, PitchPos);
            else LAB_.JogCw(mtCurTh, JogSpd);
        }

        private void lblIndexPitch_Click(object sender, EventArgs e)
        {
            string[] sName = { "X INDEX", "Y INDEX", "T INDEX", "Z INDEX" };
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(sName[lbl.TabIndex], ref lbl, false);
            lbl.BackColor = Color.White;
        }

        private void rdoSpindel_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSpindel1.Checked) HairLine_View(CDbl.Is[CDbl.Sp1HairLineWidth]);
            else HairLine_View(CDbl.Is[CDbl.Sp2HairLineWidth]);
        }

        private void btnChkStage_Click(object sender, EventArgs e)
        {
            if (DICING_.curStage == (int)eTable.Stage1) DICING_.curStage = (int)eTable.Stage2;
            else DICING_.curStage = (int)eTable.Stage1;
            LB_KERF_MEASURE_Z_POS.TabIndex = CMD.KerfMeasureZPos[DICING_.curStage];
            label55.Text = DATA_.MCLanguage == (int)eLanguage.Korea ? "- 테이블" + (DICING_.curStage + 1).ToString() + " 커프측정 Z축 위치" : "- ST" + (DICING_.curStage + 1).ToString() + " KERF MEASURE Z POS";
            btnWarpageSensorCenter.Enabled = false;
            btnWarpageSensorCenter1.Enabled = false;
            FRMOperator_View();
        }
        private void btnChannelSelect(object sender, EventArgs e)
        {
            btn = (Button)sender;
            if (btn.Name == "btnChDn")
            {
                if (DICING_.curCh > 0) DICING_.curCh -= 1;
            }
            else
            {
                if (DICING_.ChannelCnt - 1 >= DICING_.curCh) DICING_.curCh += 1;
            }
            OptionData_View();
        }
        private void btnGroupSelect(object sender, EventArgs e)
        {
            btn = (Button)sender;
            if (btn.Name == "btnGrDn")
            {
                if (DICING_.curGroup > 0) DICING_.curGroup -= 1;
            }
            else
            {
                if (DICING_.GroupCnt - 1 >= DICING_.curGroup) DICING_.curGroup += 1;
            }
        }

        private void btnSetCamBladePitch_Click(object sender, EventArgs e)
        {
            btn = (Button)sender;
            string sManual = "HairLine Change ? ";
            if (!UTIL_.PrintMassage(sManual, false, false)) return;

            double dOverPitch;
            if (btn.Name == "btnSetSpindle1AndCamPitch")
            {
                dHairline_Y = CDbl.Is[CDbl.Sp1HairLineY];
                dOverPitch = double.Parse(string.Format("{0:0.###}", (dHairline_Y - CM.STS[CM.SpindleY1].CurrentPosition)));
                dOverPitch -= CMC.Is[CMC.StageSp1CamCutLineDistanceY[DICING_.curStage]];
                if (Math.Abs(dOverPitch) > Math.Abs(CMC.Is[CMC.HairLineSettingInterlock]))
                {
                    MessageBox.Show("Setting Input range exceeded !");
                    return;
                }
                dValue = CMC.Is[CMC.StageSp1CamCutLineDistanceY[DICING_.curStage]] + dOverPitch;
                FileWR_.WriteMachinePara(CMC.StageSp1CamCutLineDistanceY[DICING_.curStage], dValue);
                dHairline_Y = CM.STS[CM.SpindleY1].CurrentPosition;

                if (DICING_.curStage == (int)eTable.Stage1) CBit.Is[CBit.ChkSt1_Sp1CamHirLine] = true;
                else CBit.Is[CBit.ChkSt2_Sp1CamHirLine] = true;
            } //SPINLDE1 BLADE <->SPINDLE1 CAM Y 피치만 수정
            else if (btn.Name == "btnSetSpindle2AndCamPitch")
            {
                dHairline_Y = CDbl.Is[CDbl.Sp2HairLineY];
                dOverPitch = double.Parse(string.Format("{0:0.###}", (CM.STS[CM.SpindleY2].CurrentPosition - dHairline_Y)));
                dOverPitch += CMC.Is[CMC.StageSp2CamCutLineDistanceY[DICING_.curStage]];
                if (Math.Abs(dOverPitch) > Math.Abs(CMC.Is[CMC.HairLineSettingInterlock]))
                {
                    MessageBox.Show("Setting Input range exceeded !");
                    return;
                }
                if (btn.Name == "btnSetSpindle2AndCamPitch") dValue = CMC.Is[CMC.StageSp2CamCutLineDistanceY[DICING_.curStage]] - dOverPitch;
                else dValue = CMC.Is[CMC.StageSp2CamCutLineDistanceY[DICING_.curStage]] - (dOverPitch / 2); // 컷팅중 헤어라인 보정시 보정에 절반만 적용
                FileWR_.WriteMachinePara(CMC.StageSp2CamCutLineDistanceY[DICING_.curStage], dValue);
                dHairline_Y = CM.STS[CM.SpindleY2].CurrentPosition;// 중복 옵셋 적용 방지

                if (DICING_.curStage == (int)eTable.Stage1) CBit.Is[CBit.ChkSt1_Sp2CamHirLine] = true;
                else CBit.Is[CBit.ChkSt2_Sp2CamHirLine] = true;
            }
            CBit.Is[CBit.HairlineSuccess] = false;
            FRMOperator_View();
        }

        private void btnLamp_Click(object sender, EventArgs e) { CBASIC.MachineLamp(!CDO.Is[CDO.MACHINE_TOP_LAMP]); }

        private void btnSelectChannel_Click(object sender, EventArgs e)
        {
            CBit.Is[CBit.ManualUseSelectCh] = !CBit.Is[CBit.ManualUseSelectCh];
            if (CBit.Is[CBit.ManualUseSelectCh])
            {
                btnSelectSkipChannel.Text = "Now Ch";
                CInt.Is[CInt.ManualUseSelectCh] = DICING_.curCh;
            }
            else btnSelectSkipChannel.Text = "All Ch";
        }

        private void btnManualJob_Click(object sender, EventArgs e)
        {
            if (DATA_.bMF) return;
            string msg = "STAGE " + (DICING_.curStage + 1).ToString();
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "현재 메뉴얼 컷팅 중이 작업 취소하시하겠습니까?" : "MANAUL JOB CENCEL?";
            if (!UTIL_.PrintMassage(msg + sLmsg, false, false)) return;

            if (DICING_.curStage == (int)eTable.Stage1)
            {
                CBit.Is[CBit.St1JobReset] = false;
                CBit.Is[CBit.St1DicingStart] = false;
                CBit.Is[CBit.St1ChkOverCutting] = false;
                CBit.Is[CBit.St1RunWarpage] = false;
            }
            else
            {
                CBit.Is[CBit.St2JobReset] = false;
                CBit.Is[CBit.St2DicingStart] = false;
                CBit.Is[CBit.St2ChkOverCutting] = false;
                CBit.Is[CBit.St2RunWarpage] = false;
            }
            CBit.Is[CBit.LDStackerDicingWait] = false;
            CBit.Is[CBit.ManualFlagCancel] = true;
        }

        #region "비전 함수's"
        HWindowControl hWindowDisplay;
        HWindowControl hWindowMask;
        HWindowControl hKerfImage;

        private void HWindowCreate()
        {
            if (CheckFunc() == false)
            {
                hWindowDisplay = new HWindowControl();
                pnlVISIONVIEW.Controls.Add(hWindowDisplay);
                hWindowDisplay.BackColor = Color.Black;
                hWindowDisplay.BorderColor = Color.Black;
                hWindowDisplay.ImagePart = new Rectangle(0, 0, 640, 480);
                hWindowDisplay.Location = new Point(0, 2);
                hWindowDisplay.Name = "hWindowDisplay";
                hWindowDisplay.Size = new Size(640, 480);
                hWindowDisplay.TabIndex = 0;
                hWindowDisplay.WindowSize = new Size(640, 480);
                hWindowDisplay.MouseDown += new MouseEventHandler(hWindowDisplay_MouseDown);
                hWindowDisplay.MouseUp += new MouseEventHandler(hWindowDisplay_MouseUp);

                hWindowMask = new HWindowControl();
                pnlHwindow.Controls.Add(hWindowMask);
                hWindowMask.BackColor = Color.Black;
                hWindowMask.BorderColor = Color.Black;
                hWindowMask.ImagePart = new Rectangle(0, 0, 320, 240);
                hWindowMask.Location = new Point(0, 2);
                hWindowMask.Name = "hWindowMask";
                hWindowMask.Size = new Size(320, 340);
                hWindowMask.TabIndex = 0;
                hWindowMask.WindowSize = new Size(320, 240);
            }
        }

        private void HKefImageCreate()
        {
            if (CheckFunc() == false)
            {
                hKerfImage = new HWindowControl();
                hWindowDisplayKerf = new HWindowControl();
                pnlVISIONVIEW.Controls.Add(hKerfImage);
                pKerfResult.Controls.Add(hWindowDisplayKerf);
                hKerfImage.BackColor = Color.Black;
                hKerfImage.BorderColor = Color.Black;
                hKerfImage.ImagePart = new Rectangle(0, 0, 640, 480);
                hKerfImage.Location = new Point(0, 2);
                hKerfImage.Name = "hKerfImage";
                hKerfImage.Size = new Size(640, 480);
                hKerfImage.TabIndex = 0;
                hKerfImage.WindowSize = new Size(640, 480);
                //hWindowDisplay.MouseDown += new MouseEventHandler(hWindowDisplay_MouseDown);
                hWindowDisplayKerf.BackColor = Color.Black;
                hWindowDisplayKerf.BorderColor = Color.Black;
                hWindowDisplayKerf.ImagePart = new Rectangle(0, 0, 435, 285);
                hWindowDisplayKerf.Location = new Point(0, 2);
                hWindowDisplayKerf.Name = "hWindowDisplay";
                hWindowDisplayKerf.Size = new Size(435, 285);
                hWindowDisplayKerf.TabIndex = 0;
                hWindowDisplayKerf.WindowSize = new Size(435, 285);
            }
        }

        private static bool CheckFunc()
        {
            try
            {
                HOperatorSet.WaitSeconds(0.001);
            }
            catch (HOperatorException)
            {
                return true; // 라이센스 에러 
            }
            return false;
        }

        private void tmrVision_Tick(object sender, EventArgs e)
        {
            iBufferCh = DICING_.curCh;
            if (tabCAM.SelectedTab == tabCAM.TabPages["MappingCam"] || tabCAM.SelectedTab == tabCAM.TabPages["KerfImage"])
            {
                btnMoveLowcamera.Enabled = true;
                btnMoveHighcamera.Enabled = false;
                VisionView((int)eCAM.Mapping);
                btnHairLineCutting.Enabled = true;
                SelectCam = (int)eCAM.Mapping;
                gbxSelectDicingSpindle.Visible = true;
            }
            else if (tabCAM.SelectedTab == tabCAM.TabPages["MappingCaml"])
            {
                btnMoveLowcamera.Enabled = false;
                btnMoveHighcamera.Enabled = true;
                VisionView((int)eCAM.MappingLow);
                btnHairLineCutting.Enabled = true;
                SelectCam = (int)eCAM.MappingLow;
                gbxSelectDicingSpindle.Visible = true;
            }
            else if (tabCAM.SelectedTab == tabCAM.TabPages["Spindle1Cam"])
            {
                VisionView((int)eCAM.Spindle1);
                btnHairLineCutting.Enabled = true;
                SelectCam = (int)eCAM.Spindle1;
                gbxSelectDicingSpindle.Visible = true;
            }
            else if (tabCAM.SelectedTab == tabCAM.TabPages["Spindle2Cam"])
            {
                VisionView((int)eCAM.Spindle2);
                btnHairLineCutting.Enabled = true;
                SelectCam = (int)eCAM.Spindle2;
                gbxSelectDicingSpindle.Visible = true;
            }
            else if (tabCAM.SelectedTab == tabCAM.TabPages["PreAlignCam"])
            {
                VisionView((int)eCAM.PreAlign);
                btnHairLineCutting.Enabled = false;
                SelectCam = (int)eCAM.PreAlign;
                gbxSelectDicingSpindle.Visible = false;
            }
            else
            { //모터 이송창
                CurAxis.Text = "Cur. " + CM.Name[mtCurX] + " / " + CM.Name[mtCurY] + " / " + CM.Name[mtCurTh] + " / " + CM.Name[mtCurZ];
                lbJogAxis.Text = CurJogAxis.ToString();
            }

            btnMappingMkRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Mapping].Pattern.View ? Color.Green : SystemColors.ButtonFace;
            btnMappingSchRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Mapping].Search.View ? Color.Green : SystemColors.ButtonFace;
            btnMappingKerfCheckRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Mapping].KerfCheck.View ? Color.Green : SystemColors.ButtonFace;
            btnCenterOffsetMkRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Mapping].CenterOffsetPattern.View ? Color.Green : SystemColors.ButtonFace;
            btnCenterOffsetSchRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Mapping].CenterOffsetSearch.View ? Color.Green : SystemColors.ButtonFace;
            btnSpindle1MkRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Spindle1].Pattern.View ? Color.Green : SystemColors.ButtonFace;
            btnMappingLMkRoiAtch0.BackColor = VISION_.Data[(int)eCAM.MappingLow].Pattern.View ? Color.Green : SystemColors.ButtonFace;
            btnMappingLSchRoiAtch0.BackColor = VISION_.Data[(int)eCAM.MappingLow].Search.View ? Color.Green : SystemColors.ButtonFace;
            btnSpindle1MkRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Spindle1].Pattern.View ? Color.Green : SystemColors.ButtonFace;
            btnSpindle1SchRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Spindle1].Search.View ? Color.Green : SystemColors.ButtonFace;
            btnSpindle2MkRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Spindle2].Pattern.View ? Color.Green : SystemColors.ButtonFace;
            btnSpindle2SchRoiAtch0.BackColor = VISION_.Data[(int)eCAM.Spindle2].Search.View ? Color.Green : SystemColors.ButtonFace;
            btnPreAlignMkRoiAtch0.BackColor = VISION_.Data[(int)eCAM.PreAlign].Pattern.View ? Color.Green : SystemColors.ButtonFace;
            btnPreAlignSchRoiAtch0.BackColor = VISION_.Data[(int)eCAM.PreAlign].Search.View ? Color.Green : SystemColors.ButtonFace;

            GRD_INFO_SET_CUTTING[1, 1].Value = Math.Ceiling(Iverter.mConvActRPM[(int)eINVERTER.SP1]);
            GRD_INFO_SET_CUTTING[2, 1].Value = Math.Ceiling(Iverter.mConvActRPM[(int)eINVERTER.SP2]);

            GRD_INFO_SET_CUTTING[1, 2].Value = CInt.Is[CInt.Sp1SawCnt].ToString() + "/" + CStr.Is[CStr.InfoCutSp1];
            GRD_INFO_SET_CUTTING[2, 2].Value = CInt.Is[CInt.Sp2SawCnt].ToString() + "/" + CStr.Is[CStr.InfoCutSp2];

            //"DING CUTTING X AXIS SPEED (mm/sec)"
            GRD_INFO_SET_CUTTING[1, 3].Value = DICING_.curStage == (int)eTable.Stage1 ? CDbl.Is[CDbl.St1SawSpd].ToString() : CDbl.Is[CDbl.St2SawSpd].ToString();
            GRD_INFO_SET_CUTTING[2, 3].Value = DICING_.curStage == (int)eTable.Stage1 ? CDbl.Is[CDbl.St1SawSpd].ToString() : CDbl.Is[CDbl.St2SawSpd].ToString();

            //"BLADE 누적 소모량 (mm)"
            GRD_INFO_SET_CUTTING[1, 4].Value = BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000") + " / " + CDbl.Is[CDbl.CurExposureSp1].ToString("0.000");
            GRD_INFO_SET_CUTTING[2, 4].Value = BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000") + " / " + CDbl.Is[CDbl.CurExposureSp2].ToString("0.000");
            GRD_INFO_SET_CUTTING[1, 4].Style.BackColor = (BLADE_.UseExposure[(int)eSpindle.Sp1] > CDbl.Is[CDbl.CurExposureSp1]) ? Color.Red : Color.White;
            GRD_INFO_SET_CUTTING[2, 4].Style.BackColor = (BLADE_.UseExposure[(int)eSpindle.Sp2] > CDbl.Is[CDbl.CurExposureSp2]) ? Color.Red : Color.White;

            GRD_INFO_SET_CUTTING[1, 5].Value = (CDbl.Is[CDbl.MileafeSP1Cnt]).ToString("0") + "/" + (CDbl.Is[CDbl.MileafeSp1Length] / 1000).ToString("0.000");
            GRD_INFO_SET_CUTTING[2, 5].Value = (CDbl.Is[CDbl.MileafeSP2Cnt]).ToString("0") + "/" + (CDbl.Is[CDbl.MileafeSp2Length] / 1000).ToString("0.000");
            GRD_INFO_SET_CUTTING[1, 5].Style.BackColor = (CDbl.Is[CDbl.MileafeSp1Length] / 1000 > BLADE_.Data[(int)eSpindle.Sp1].TotalLength) ? Color.Red : Color.White;
            GRD_INFO_SET_CUTTING[2, 5].Style.BackColor = (CDbl.Is[CDbl.MileafeSp2Length] / 1000 > BLADE_.Data[(int)eSpindle.Sp2].TotalLength) ? Color.Red : Color.White;

            //"CONTACK 주기 (SET)"
            GRD_INFO_SET_CUTTING[1, 6].Value = CMD.Is[CMD.ProcessContackZ1Count].ToString();
            GRD_INFO_SET_CUTTING[2, 6].Value = CMD.Is[CMD.ProcessContackZ2Count].ToString();

            //가공깊이 
            GRD_INFO_SET_CUTTING[1, 7].Value = CDbl.Is[CDbl.Sp1RunAutoDnPitch].ToString() + "/" + CMD.Is[CMD.DepthZ1].ToString();
            GRD_INFO_SET_CUTTING[2, 7].Value = CDbl.Is[CDbl.Sp2RunAutoDnPitch].ToString() + "/" + CMD.Is[CMD.DepthZ2].ToString();

            nuMappingKerfMkLight0.Enabled = CHK_MAPPING_KERF_LIGHT.Checked;
            nuMappingKerfMkSLight0.Enabled = CHK_MAPPING_KERF_LIGHT.Checked;
            btnKerfCheck.Enabled = (SelectCam == (int)eCAM.Mapping || SelectCam == (int)eCAM.MappingLow) ? true : false;
        }

        public void VisionView(int nCam)
        {
            if (nCam == (int)eCAM.PreAlign)
            {// 얼라인 카메라
                if (VISION_.SelectCamera != (int)eCAM.PreAlign)
                {
                    VISION_.SelectCamera = (int)eCAM.PreAlign;
                    C.Cam.Grab_Live(true);
                }
            }
            else if (nCam == (int)eCAM.Mapping)
            {//맵핑 카메라
                if (VISION_.SelectCamera != (int)eCAM.Mapping)
                {
                    VISION_.SelectCamera = (int)eCAM.Mapping;
                    C.Cam.Grab_Live(true);
                }
                VISION_.SelectCamera = (int)eCAM.Mapping;
            }
            else if (nCam == (int)eCAM.MappingLow)
            {//맵핑 카메라
                if (VISION_.SelectCamera != (int)eCAM.MappingLow)
                {
                    VISION_.SelectCamera = (int)eCAM.MappingLow;
                    C.Cam.Grab_Live(true);
                }
                VISION_.SelectCamera = (int)eCAM.MappingLow;
            }
            else if (nCam == (int)eCAM.Spindle1)
            {//스핀들1 카메라
                if (VISION_.SelectCamera != (int)eCAM.Spindle1)
                {
                    VISION_.SelectCamera = (int)eCAM.Spindle1;
                    C.Cam.Grab_Live(true);
                }
                VISION_.SelectCamera = (int)eCAM.Spindle1;
            }
            else if (nCam == (int)eCAM.Spindle2)
            {//스핀들2 카메라
                if (VISION_.SelectCamera != (int)eCAM.Spindle2)
                {
                    VISION_.SelectCamera = (int)eCAM.Spindle2;
                    C.Cam.Grab_Live(true);
                }
            }
        }
        public void OptionData_View()
        {
            iBufferCh = DICING_.curCh;
            int ch = iBufferCh;
            int Choffset = 1;
            if (ch > DICING_.cntCh) return;

            CamProcess.RecipetoSetting_ChChange(ch); // 레시피 데이터를 비젼 테이터에 적용
            TrainImageLoad(ch); //등록된 이미지 표시 

            #region >> MAPPING CAM DATA
            iValue = (int)CMD.Is[CMD.MappingCamMatchRate + (ch * Choffset)] > (int)nuMappingMkScore0.Maximum ? (int)nuMappingMkScore0.Maximum : (int)CMD.Is[CMD.MappingCamMatchRate + (ch * Choffset)];
            nuMappingMkScore0.Value = iValue;
            iBufferScore[(int)eCAM.Mapping] = (int)nuMappingMkScore0.Value;
            if (!CHK_MAPPING_KERF_LIGHT.Checked)
            {
                iValue = (int)CMD.Is[CMD.MappingLightC + (ch * Choffset)] > (int)nuMappingMkLight0.Maximum ? (int)nuMappingMkLight0.Maximum : (int)CMD.Is[CMD.MappingLightC + (ch * Choffset)];
                nuMappingMkLight0.Value = iValue;
                iBufferLight[(int)eCamLight.Mapping_C] = (int)CMD.Is[CMD.MappingLightC + (ch * Choffset)];
                iValue = (int)CMD.Is[CMD.MappingLightS + (ch * Choffset)] > (int)nuMappingMkSLight0.Maximum ? (int)nuMappingMkSLight0.Maximum : (int)CMD.Is[CMD.MappingLightS + (ch * Choffset)];
                nuMappingMkSLight0.Value = iValue;
                iBufferLight[(int)eCamLight.Mapping_S] = (int)CMD.Is[CMD.MappingLightS + (ch * Choffset)];

                nuMappingKerfMkSLight0.Value = 0;
                iBufferLight[(int)eCamLight.MappingKerf1] = (int)nuMappingKerfMkSLight0.Value;
                nuMappingKerfMkLight0.Value = 0;
                iBufferLight[(int)eCamLight.MappingCamKerf2] = (int)nuMappingKerfMkLight0.Value;
            }
            else
            {
                iValue = (int)CMD.Is[CMD.MappingKerfLightC] > (int)nuMappingMkLight0.Maximum ? (int)nuMappingMkLight0.Maximum : (int)CMD.Is[CMD.MappingKerfLightC];
                nuMappingMkLight0.Value = iValue;
                iBufferLight[(int)eCamLight.Mapping_C] = (int)nuMappingMkLight0.Value;
                iValue = (int)CMD.Is[CMD.MappingKerfLightS] > (int)nuMappingMkSLight0.Maximum ? (int)nuMappingMkSLight0.Maximum : (int)CMD.Is[CMD.MappingKerfLightS];
                nuMappingMkSLight0.Value = iValue;
                iBufferLight[(int)eCamLight.Mapping_S] = (int)CMD.Is[CMD.MappingKerfLightS];

                iValue = (int)CMD.Is[CMD.MappingKerfLightS1] > (int)nuMappingKerfMkSLight0.Maximum ? (int)nuMappingKerfMkSLight0.Maximum : (int)CMD.Is[CMD.MappingKerfLightS1];
                nuMappingKerfMkSLight0.Value = iValue;
                iBufferLight[(int)eCamLight.MappingKerf1] = (int)nuMappingKerfMkSLight0.Value;
                iValue = (int)CMD.Is[CMD.MappingKerfLightS2] > (int)nuMappingKerfMkLight0.Maximum ? (int)nuMappingKerfMkLight0.Maximum : (int)CMD.Is[CMD.MappingKerfLightS2];
                nuMappingKerfMkLight0.Value = iValue;
                iBufferLight[(int)eCamLight.MappingCamKerf2] = (int)CMD.Is[CMD.MappingKerfLightS2];
            }

            int nTVALUE = (int)CMD.Is[CMD.MappingCamSearchRoiW + (ch * Choffset)];
            if (numMappingSearchX.Maximum < nTVALUE) numMappingSearchX.Value = numMappingSearchX.Maximum;
            else numMappingSearchX.Value = nTVALUE;
            nTVALUE = (int)CMD.Is[CMD.MappingCamSearchRoiH + (ch * Choffset)];
            if (numMappingSearchY.Maximum < nTVALUE) numMappingSearchY.Value = numMappingSearchY.Maximum;
            else numMappingSearchY.Value = nTVALUE;

            iValue = (int)CMD.Is[CMD.MappingCamMarkRoiW + (ch * Choffset)] > (int)numMappingMarkX.Maximum ? (int)numMappingMarkX.Maximum : (int)CMD.Is[CMD.MappingCamMarkRoiW + (ch * Choffset)];
            numMappingMarkX.Value = iValue;
            iValue = (int)CMD.Is[CMD.MappingCamMarkRoiH + (ch * Choffset)] > (int)numMappingMarkY.Maximum ? (int)numMappingMarkY.Maximum : (int)CMD.Is[CMD.MappingCamMarkRoiH + (ch * Choffset)];
            numMappingMarkY.Value = iValue;
            iValue = (int)CMD.Is[CMD.MappingCamKerfRoiW] > (int)numMappingKerfCheckX.Maximum ? (int)numMappingKerfCheckX.Maximum : (int)CMD.Is[CMD.MappingCamKerfRoiW];
            numMappingKerfCheckX.Value = iValue;
            iValue = (int)CMD.Is[CMD.MappingCamKerfRoiH] > (int)numMappingKerfCheckY.Maximum ? (int)numMappingKerfCheckY.Maximum : (int)CMD.Is[CMD.MappingCamKerfRoiH];
            numMappingKerfCheckY.Value = iValue;
            #endregion << MAPPING CAM DATA

            #region >> MAPPING CENTER OFFSET DATA
            iValue = (int)CMD.Is[CMD.CenterOffsetMatchRate + (ch * Choffset)] > (int)nuCenterOffsetMkScore0.Maximum ? (int)nuCenterOffsetMkScore0.Maximum : (int)CMD.Is[CMD.CenterOffsetMatchRate + (ch * Choffset)];
            nuCenterOffsetMkScore0.Value = iValue;
            iBufferCenterOffsetScore = (int)CMD.Is[CMD.CenterOffsetMatchRate + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.CenterOffsetLightC + (ch * Choffset)] > (int)nuCenterOffsetMkLight0.Maximum ? (int)nuCenterOffsetMkLight0.Maximum : (int)CMD.Is[CMD.CenterOffsetLightC + (ch * Choffset)];
            nuCenterOffsetMkLight0.Value = iValue;
            iBufferCenterOffsetLight[(int)eCamLight.Mapping_C] = (int)CMD.Is[CMD.CenterOffsetLightC + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.CenterOffsetLightS + (ch * Choffset)] > (int)nuCenterOffsetMkSLight0.Maximum ? (int)nuCenterOffsetMkSLight0.Maximum : (int)CMD.Is[CMD.CenterOffsetLightS + (ch * Choffset)];
            nuCenterOffsetMkSLight0.Value = iValue;
            iBufferCenterOffsetLight[(int)eCamLight.Mapping_S] = (int)CMD.Is[CMD.CenterOffsetLightS + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.CenterOffsetSearchRoiW + (ch * Choffset)] > (int)numCenterOffsetSearchX.Maximum ? (int)numCenterOffsetSearchX.Maximum : (int)CMD.Is[CMD.CenterOffsetSearchRoiW + (ch * Choffset)];
            numCenterOffsetSearchX.Value = iValue;
            iValue = (int)CMD.Is[CMD.CenterOffsetSearchRoiH + (ch * Choffset)] > (int)numCenterOffsetSearchY.Maximum ? (int)numCenterOffsetSearchY.Maximum : (int)CMD.Is[CMD.CenterOffsetSearchRoiH + (ch * Choffset)];
            numCenterOffsetSearchY.Value = iValue;

            iValue = (int)CMD.Is[CMD.CenterOffsetMarkRoiW + (ch * Choffset)] > (int)numCenterOffsetMarkX.Maximum ? (int)numCenterOffsetMarkX.Value : (int)CMD.Is[CMD.CenterOffsetMarkRoiW + (ch * Choffset)];
            numCenterOffsetMarkX.Value = iValue;
            iValue = (int)CMD.Is[CMD.CenterOffsetMarkRoiH + (ch * Choffset)] > (int)numCenterOffsetMarkY.Maximum ? (int)numCenterOffsetMarkY.Value : (int)CMD.Is[CMD.CenterOffsetMarkRoiH + (ch * Choffset)];
            numCenterOffsetMarkY.Value = iValue;
            #endregion << MAPPING CENTER OFFSET DATA

            #region >> MAPPING LOW CAM DATA -> InfoMappingLens == (int)eSelectLens.LowScale 이면 사용!!! hk.park
            iValue = (int)CMD.Is[CMD.MappingCamLMatchRate + (ch * Choffset)] > (int)nuMappingLMkScore0.Maximum ? (int)nuMappingLMkScore0.Maximum : (int)CMD.Is[CMD.MappingCamLMatchRate + (ch * Choffset)];
            nuMappingLMkScore0.Value = iValue;
            iBufferScore[(int)eCAM.MappingLow] = (int)CMD.Is[CMD.MappingCamLMatchRate + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.MappingLLightC + (ch * Choffset)] > (int)nuMappingLMkLight0.Maximum ? (int)nuMappingLMkLight0.Value : (int)CMD.Is[CMD.MappingLLightC + (ch * Choffset)];
            nuMappingLMkLight0.Value = iValue;
            iBufferLight[(int)eCamLight.MappingL_C] = (int)CMD.Is[CMD.MappingLLightC + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.MappingLLightS + (ch * Choffset)] > (int)nuMappingLMkSLight0.Maximum ? (int)nuMappingLMkSLight0.Value : (int)CMD.Is[CMD.MappingLLightS + (ch * Choffset)];
            nuMappingLMkSLight0.Value = iValue;
            iBufferLight[(int)eCamLight.MappingL_S] = (int)CMD.Is[CMD.MappingLLightS + (ch * Choffset)];

            nTVALUE = (int)CMC.Is[CMC.MappingCamLSearchRoiW]; //(int)CMD.Is[CMD.MappingCamLSearchRoiW + (ch * Choffset)];
            if (numMappingLSearchX.Maximum < nTVALUE) numMappingLSearchX.Value = numMappingLSearchX.Maximum;
            else numMappingLSearchX.Value = nTVALUE;
            nTVALUE = (int)CMC.Is[CMC.MappingCamLSearchRoiH]; //(int)CMD.Is[CMD.MappingCamLSearchRoiH + (ch * Choffset)];
            if (numMappingLSearchY.Maximum < nTVALUE) numMappingLSearchY.Value = numMappingLSearchY.Maximum;
            else numMappingLSearchY.Value = nTVALUE;

            iValue = (int)CMD.Is[CMD.MappingCamLMarkRoiW + (ch * Choffset)] > (int)numMappingLMarkX.Maximum ? (int)numMappingLMarkX.Value : (int)CMD.Is[CMD.MappingCamLMarkRoiW + (ch * Choffset)];
            numMappingLMarkX.Value = iValue;
            iValue = (int)CMD.Is[CMD.MappingCamLMarkRoiH + (ch * Choffset)] > (int)numMappingLMarkY.Maximum ? (int)numMappingLMarkY.Value : (int)CMD.Is[CMD.MappingCamLMarkRoiH + (ch * Choffset)];
            numMappingLMarkY.Value = iValue;
            #endregion << MAPPING LOW CAM DATA (7200 사용하지 않음)

            #region >> SPINDLE1 CAM DATA
            iValue = (int)CMD.Is[CMD.Sp1CamMatchRate + (ch * Choffset)] > (int)nuSpindle1MkScore0.Maximum ? (int)nuSpindle1MkScore0.Value : (int)CMD.Is[CMD.Sp1CamMatchRate + (ch * Choffset)];
            nuSpindle1MkScore0.Value = iValue;
            iBufferScore[(int)eCAM.Spindle1] = (int)CMD.Is[CMD.Sp1CamMatchRate + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.Sp1LightC + (ch * Choffset)] > (int)nuSpindle1MkLight0.Maximum ? (int)nuSpindle1MkLight0.Value : (int)CMD.Is[CMD.Sp1LightC + (ch * Choffset)];
            nuSpindle1MkLight0.Value = iValue;
            iBufferLight[(int)eCamLight.Spindle1_C] = (int)CMD.Is[CMD.Sp1LightC + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.Sp1LightS + (ch * Choffset)] > (int)nuSpindle1MkSLight0.Maximum ? (int)nuSpindle1MkSLight0.Value : (int)CMD.Is[CMD.Sp1LightS + (ch * Choffset)];
            nuSpindle1MkSLight0.Value = iValue;
            iBufferLight[(int)eCamLight.Spindle1_S] = (int)CMD.Is[CMD.Sp1LightS + (ch * Choffset)];

            nTVALUE = (int)CMD.Is[CMD.Sp1CamSearchRoiW + (ch * Choffset)];
            if (numSpindle1SearchX.Maximum < nTVALUE) numSpindle1SearchX.Value = numSpindle1SearchX.Maximum;
            else numSpindle1SearchX.Value = nTVALUE;
            nTVALUE = (int)CMD.Is[CMD.Sp1CamSearchRoiH + (ch * Choffset)];
            if (numSpindle1SearchY.Maximum < nTVALUE) numSpindle1SearchY.Value = numSpindle1SearchY.Maximum;
            else numSpindle1SearchY.Value = nTVALUE;

            iValue = (int)CMD.Is[CMD.Sp1CamMarkRoiW + (ch * Choffset)] > (int)numSpindle1MarkX.Maximum ? (int)numSpindle1MarkX.Value : (int)CMD.Is[CMD.Sp1CamMarkRoiW + (ch * Choffset)];
            numSpindle1MarkX.Value = iValue;
            iValue = (int)CMD.Is[CMD.Sp1CamMarkRoiH + (ch * Choffset)] > (int)numSpindle1MarkY.Maximum ? (int)numSpindle1MarkY.Value : (int)CMD.Is[CMD.Sp1CamMarkRoiH + (ch * Choffset)];
            numSpindle1MarkY.Value = iValue;
            #endregion << SPINDLE1 CAM DATA

            #region >> SPINDLE2 CAM DATA
            iValue = (int)CMD.Is[CMD.Sp2CamMatchRate + (ch * Choffset)] > (int)nuSpindle2MkScore0.Maximum ? (int)nuSpindle2MkScore0.Value : (int)CMD.Is[CMD.Sp2CamMatchRate + (ch * Choffset)];
            nuSpindle2MkScore0.Value = iValue;
            iBufferScore[(int)eCAM.Spindle2] = (int)CMD.Is[CMD.Sp2CamMatchRate + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.Sp2LightC + (ch * Choffset)] > (int)nuSpindle2MkLight0.Maximum ? (int)nuSpindle2MkLight0.Value : (int)CMD.Is[CMD.Sp2LightC + (ch * Choffset)];
            nuSpindle2MkLight0.Value = iValue;
            iBufferLight[(int)eCamLight.Spindle2_C] = (int)CMD.Is[CMD.Sp2LightC + (ch * Choffset)];

            iValue = (int)CMD.Is[CMD.Sp2LightS + (ch * Choffset)] > (int)nuSpindle2MkSLight0.Maximum ? (int)nuSpindle2MkSLight0.Value : (int)CMD.Is[CMD.Sp2LightS + (ch * Choffset)];
            nuSpindle2MkSLight0.Value = iValue;
            iBufferLight[(int)eCamLight.Spindle2_S] = (int)CMD.Is[CMD.Sp2LightS + (ch * Choffset)];

            nTVALUE = (int)CMD.Is[CMD.Sp2CamSearchRoiW + (ch * Choffset)];
            if (numSpindle2SearchX.Maximum < nTVALUE) numSpindle2SearchX.Value = numSpindle2SearchX.Maximum;
            else numSpindle2SearchX.Value = nTVALUE;
            nTVALUE = (int)CMD.Is[CMD.Sp2CamSearchRoiH + (ch * Choffset)];
            if (numSpindle2SearchY.Maximum < nTVALUE) numSpindle2SearchY.Value = numSpindle2SearchY.Maximum;
            else numSpindle2SearchY.Value = nTVALUE;

            iValue = (int)CMD.Is[CMD.Sp2CamMarkRoiW + (ch * Choffset)] > (int)numSpindle2MarkX.Maximum ? (int)numSpindle2MarkX.Value : (int)CMD.Is[CMD.Sp2CamMarkRoiW + (ch * Choffset)];
            numSpindle2MarkX.Value = iValue;
            iValue = (int)CMD.Is[CMD.Sp2CamMarkRoiH + (ch * Choffset)] > (int)numSpindle2MarkY.Maximum ? (int)numSpindle2MarkY.Value : (int)CMD.Is[CMD.Sp2CamMarkRoiH + (ch * Choffset)];
            numSpindle2MarkY.Value = iValue;
            #endregion << SPINDLE1 CAM DATA

            #region >> PRE-ALIGN DATA
            OptionFreeAlign[(int)CMC.Is[CMC.OptionPreAlignFind]].Checked = true;
            CHK_BLOB.Checked = CMC.Is[CMC.EdageFindBlob] == (int)eUSE.Use ? true : false;

            iValue = (int)CMD.Is[CMD.PreAligCamMatchRate] > (int)nuPreAlignMkScore0.Maximum ? (int)nuPreAlignMkScore0.Value : (int)CMD.Is[CMD.PreAligCamMatchRate];
            nuPreAlignMkScore0.Value = iValue;
            iBufferScore[(int)eCAM.PreAlign] = (int)CMD.Is[CMD.PreAligCamMatchRate];

            iValue = (int)CMC.Is[CMC.PreAlignLightC] > (int)nuPrealignMkLight0.Maximum ? (int)nuPrealignMkLight0.Value : (int)CMC.Is[CMC.PreAlignLightC];
            nuPrealignMkLight0.Value = iValue;
            iBufferLight[(int)eCamLight.PreAlign1] = (int)CMC.Is[CMC.PreAlignLightC];

            iValue = (int)CMC.Is[CMC.PreAlignLightS] > (int)nuPrealignMkSLight0.Maximum ? (int)nuPrealignMkSLight0.Value : (int)CMC.Is[CMC.PreAlignLightS];
            nuPrealignMkSLight0.Value = iValue;
            iBufferLight[(int)eCamLight.PreAlign2] = (int)CMC.Is[CMC.PreAlignLightS];

            //iValue = (int)VISION_.PreAlignMakrOffset.x > (int)numPreAlignMarkOffsetX.Maximum ? (int)numPreAlignMarkOffsetX.Value : (int)VISION_.PreAlignMakrOffset.x;
            iValue = (int)/*CMD.Is[CMD.PreAlignMarkRoiOffsetX]*/CMC.Is[CMC.PreAlignMarkRoiOffsetX] > (int)numPreAlignMarkOffsetX.Maximum ? (int)numPreAlignMarkOffsetX.Value : (int)/*CMD.Is[CMD.PreAlignMarkRoiOffsetX]*/CMC.Is[CMC.PreAlignMarkRoiOffsetX];
            numPreAlignMarkOffsetX.Value = iValue;

            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                VISION_.PreAlignSearchOffset.x = (int)CMC.Is[CMC.PreAlignSearchRoiOffsetX_S];
            }
            else {
                VISION_.PreAlignSearchOffset.x = (int)CMC.Is[CMC.PreAlignSearchRoiOffsetX_L];
            }
            iValue = (int)VISION_.PreAlignSearchOffset.x > (int)numPreAlignSearchOffsetX.Maximum ? (int)numPreAlignSearchOffsetX.Value : (int)VISION_.PreAlignSearchOffset.x;
            numPreAlignSearchOffsetX.Value = iValue;

            lbPreAlignP1_X.Text = CMC.Is[lbPreAlignP1_X.TabIndex].ToString();
            lbPreAlignP1_Y.Text = CMC.Is[lbPreAlignP1_Y.TabIndex].ToString();
            lbPreAlignP2_X.Text = CMC.Is[lbPreAlignP2_X.TabIndex].ToString();
            lbPreAlignP2_Y.Text = CMC.Is[lbPreAlignP2_Y.TabIndex].ToString();


            CBXMappingVisionMode.SelectedIndex = (int)CMD.Is[CMD.MappingCamMatchMode + (ch * Choffset)];
            iBufferMode[(int)eCAM.Mapping] = CBXMappingVisionMode.SelectedIndex;

            //CBXCenterOffsetVisionMode
            int modecount = CBXCenterOffsetVisionMode.Items.Count - 1;
            CBXCenterOffsetVisionMode.SelectedIndex = (int)CMD.Is[CMD.CenterOffsetMatchMode] > modecount ? 0 : (int)CMD.Is[CMD.CenterOffsetMatchMode];
            iBufferCenterOffsetMode = CBXCenterOffsetVisionMode.SelectedIndex;

            modecount = CBXMappingLMarkInspectionMode.Items.Count - 1;
            CBXMappingLMarkInspectionMode.SelectedIndex = (int)CMD.Is[CMD.MappingLMarkInspectionMode] > modecount ? 0 : (int)CMD.Is[CMD.MappingLMarkInspectionMode];
            iBufferMarkInspectionMode = CBXMappingLMarkInspectionMode.SelectedIndex;

            modecount = CBXMappingLMarkInspectionMode_Ch2.Items.Count - 1;
            CBXMappingLMarkInspectionMode_Ch2.SelectedIndex = (int)CMD.Is[CMD.MappingLMarkInspectionMode_Ch2] > modecount ? 0 : (int)CMD.Is[CMD.MappingLMarkInspectionMode_Ch2];
            iBufferMarkInspectionMode_Ch2 = CBXMappingLMarkInspectionMode_Ch2.SelectedIndex;

            CBXMappingLVisionMode.SelectedIndex = (int)CMD.Is[CMD.MappingCamLMatchMode + (ch * Choffset)];
            iBufferMode[(int)eCAM.MappingLow] = CBXMappingLVisionMode.SelectedIndex;

            CBXSpindle1VisionMode.SelectedIndex = (int)CMD.Is[CMD.Sp1CamMatchMode + (ch * Choffset)];
            iBufferMode[(int)eCAM.Spindle1] = CBXSpindle1VisionMode.SelectedIndex;

            CBXSpindle2VisionMode.SelectedIndex = (int)CMD.Is[CMD.Sp2CamMatchMode + (ch * Choffset)];
            iBufferMode[(int)eCAM.Spindle2] = CBXSpindle2VisionMode.SelectedIndex;

            iValue = (int)CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX] > (int)numPreAlignCenterLineWidthOffset.Maximum ? (int)numPreAlignCenterLineWidthOffset.Value : (int)CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX];
            numPreAlignCenterLineWidthOffset.Value = iValue;

            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                iValue = (int)CMC.Is[CMC.PreAlignSearchRoiW_S] > (int)numPreAlignSearchX.Maximum ? (int)numPreAlignSearchX.Value : (int)CMC.Is[CMC.PreAlignSearchRoiW_S];
            }
            else {
                iValue = (int)CMC.Is[CMC.PreAlignSearchRoiW_L] > (int)numPreAlignSearchX.Maximum ? (int)numPreAlignSearchX.Value : (int)CMC.Is[CMC.PreAlignSearchRoiW_L];
            }
            numPreAlignSearchX.Value = iValue;

            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                iValue = (int)CMC.Is[CMC.PreAlignSearchRoiH_S] > (int)numPreAlignSearchY.Maximum ? (int)numPreAlignSearchY.Value : (int)CMC.Is[CMC.PreAlignSearchRoiH_S];
            }
            else {
                iValue = (int)CMC.Is[CMC.PreAlignSearchRoiH_L] > (int)numPreAlignSearchY.Maximum ? (int)numPreAlignSearchY.Value : (int)CMC.Is[CMC.PreAlignSearchRoiH_L];
            }
            numPreAlignSearchY.Value = iValue;

            iValue = (int)/*CMD.Is[CMD.PreAlignCamMarkRoiW]*/CMC.Is[CMC.PreAlignCamMarkRoiW] > (int)numPreAlignMarkX.Maximum ? (int)numPreAlignMarkX.Value : (int)/*CMD.Is[CMD.PreAlignCamMarkRoiW]*/CMC.Is[CMC.PreAlignCamMarkRoiW];
            numPreAlignMarkX.Value = iValue;

            iValue = (int)/*CMD.Is[CMD.PreAlignCamMarkRoiH]*/CMC.Is[CMC.PreAlignCamMarkRoiH] > (int)numPreAlignMarkY.Maximum ? (int)numPreAlignMarkY.Value : (int)/*CMD.Is[CMD.PreAlignCamMarkRoiH]*/CMC.Is[CMC.PreAlignCamMarkRoiH];
            numPreAlignMarkY.Value = iValue;
            #endregion << PRE-ALIGN DATA

            LB_KERF_MEASURE_X_PITCH.Text = DICING_.Saw[DICING_.curCh].KerfLineViewPitch.ToString();
            if (DATA_.InfoMappingLens == (int)eSelectLens.HighScale) {  // 매핑카메라 저배율 스킵 시  
                btnMoveLowcamera.Visible = false;
                btnMoveHighcamera.Visible = false;
            }
        }

        private void nuMappingMkScore0_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown pNUM = (NumericUpDown)sender;
            if (pNUM.Name == "nuMappingMkScore0") iBufferScore[(int)eCAM.Mapping] = (int)pNUM.Value;
            if (pNUM.Name == "nuSpindle1MkScore0") iBufferScore[(int)eCAM.Spindle1] = (int)pNUM.Value;
            if (pNUM.Name == "nuSpindle2MkScore0") iBufferScore[(int)eCAM.Spindle2] = (int)pNUM.Value;
            if (pNUM.Name == "nuPreAlignMkScore0") iBufferScore[(int)eCAM.PreAlign] = (int)pNUM.Value;
            if (pNUM.Name == "nuMappingLMkScore0") iBufferScore[(int)eCAM.MappingLow] = (int)pNUM.Value;
            if (pNUM.Name == "nuCenterOffsetMkScore0") iBufferCenterOffsetScore = (int)pNUM.Value;
        }

        private void Score_MouseDoudleClick(object sender, MouseEventArgs e)
        {
            NumericUpDown pNUM = (NumericUpDown)sender;
            string sTitle = "";
            if (pNUM.Name == "nuMappingLMkScore0") sTitle = "MAPPING L CAM MATCHING SCORE";
            if (pNUM.Name == "nuMappingMkScore0") sTitle = "MAPPING CAM MATCHING SCORE";
            if (pNUM.Name == "nuSpindle1MkScore0") sTitle = "SPINDLE1 CAM MATCHING SCORE";
            if (pNUM.Name == "nuSpindle2MkScore0") sTitle = "SPINDLE2 CAM MATCHING SCORE";
            if (pNUM.Name == "nuPreAlignMkScore0") sTitle = "PRE-ALIGN CAM MATCHING SCORE";
            if (pNUM.Name == "nuCenterOffsetMkScore0") sTitle = "CENTER OOFSET SCORE";
            if (sTitle == "") return;

            pNUM.BackColor = Color.Lime;
            UTIL_.OpenKeypad_NumericUpDown(sTitle, ref pNUM, true);
            pNUM.BackColor = Color.White;
            if (pNUM.Name == "nuMappingLMkScore0") iBufferScore[(int)eCAM.MappingLow] = (int)pNUM.Value;
            if (pNUM.Name == "nuMappingMkScore0") iBufferScore[(int)eCAM.Mapping] = (int)pNUM.Value;
            if (pNUM.Name == "nuSpindle1MkScore0") iBufferScore[(int)eCAM.Spindle1] = (int)pNUM.Value;
            if (pNUM.Name == "nuSpindle2MkScore0") iBufferScore[(int)eCAM.Spindle2] = (int)pNUM.Value;
            if (pNUM.Name == "nuPreAlignMkScore0") iBufferScore[(int)eCAM.PreAlign] = (int)pNUM.Value;
            if (pNUM.Name == "nuCenterOffsetMkScore0") iBufferCenterOffsetScore = (int)pNUM.Value;
        }

        private void nuMappingMkLight0_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown pNUM = (NumericUpDown)sender;
            //nuMappingLMkLight0
            if (tbMappingOption.SelectedTab == tbMappingOption.TabPages["AlignMark"]) {
                if (pNUM.Name == "nuMappingMkLight0") {
                    if (DATA_.InfoMappingCamLight == (int)eLightType.T) {
                        LightingController.SetLightValue(eCamLight.Mapping_C, (int)pNUM.Value);
                    } //TEKNIX 조명
                    else {
                        LightingController.SetLight(eCamLight.Mapping_C, (int)pNUM.Value, false, 0);
                    } //다솔 조명
                    iBufferLight[(int)eCamLight.Mapping_C] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuMappingMkSLight0") {
                    LightingController.SetLight(eCamLight.Mapping_S, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.Mapping_S] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuMappingKerfMkLight0") {
                    if (CHK_MAPPING_KERF_LIGHT.Checked) {
                        LightingController.SetLight(eCamLight.MappingKerf1, (int)pNUM.Value, false, 0);
                    }
                    else {
                        LightingController.SetLight(eCamLight.MappingKerf1, 0, false, 0);
                    }
                    iBufferLight[(int)eCamLight.MappingKerf1] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuMappingKerfMkSLight0") {
                    if (CHK_MAPPING_KERF_LIGHT.Checked) {
                        LightingController.SetLight(eCamLight.MappingCamKerf2, (int)pNUM.Value, false, 0);
                    }
                    else {
                        LightingController.SetLight(eCamLight.MappingCamKerf2, 0, false, 0);
                    }
                    iBufferLight[(int)eCamLight.MappingCamKerf2] = (int)pNUM.Value;
                }
            } //align mark (맵핑 얼라인 마크)
            else {
                if (pNUM.Name == "nuCenterOffsetMkLight0") {
                    LightingController.SetLight(eCamLight.Mapping_C, (int)pNUM.Value, false, 0);
                    iBufferCenterOffsetLight[(int)eCamLight.Mapping_C] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuCenterOffsetMkSLight0") {
                    LightingController.SetLight(eCamLight.Mapping_S, (int)pNUM.Value, false, 0);
                    iBufferCenterOffsetLight[(int)eCamLight.Mapping_C] = (int)pNUM.Value;
                }
            } //center offset mark (추가)

            if (pNUM.Name == "nuMappingLMkLight0") {
                if (/*CMC.Is[CMC.UseMappingLowScaleCam] == (int)eUSE.Use*/DATA_.InfoMappingLens == (int)eSelectLens.LowScale) {
                    if (DATA_.InfoMappingCamLight == (int)eLightType.T) {
                        LightingController.SetLightValue(eCamLight.MappingL_C, (int)pNUM.Value);
                    } // 테크닉스 조명
                    else {
                        LightingController.SetLight(eCamLight.MappingL_C, (int)pNUM.Value, false, 0);
                    } // 다솔 조명
                    iBufferLight[(int)eCamLight.MappingL_C] = (int)pNUM.Value;
                }
            }
            if (pNUM.Name == "nuMappingLMkSLight0") {
                LightingController.SetLight(eCamLight.MappingL_S, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.MappingL_S] = (int)pNUM.Value;
            }
            if (pNUM.Name == "nuMappingLMkLight1") {
                LightingController.SetLight(eCamLight.MappingL_C, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.MappingL_C] = (int)pNUM.Value;
            }
            if (pNUM.Name == "nuMappingLMkSLight1") {
                LightingController.SetLight(eCamLight.MappingL_S, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.MappingL_S] = (int)pNUM.Value;
            }

            if (pNUM.Name == "nuSpindle1MkLight0") {
                LightingController.SetLight(eCamLight.Spindle1_C, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.Spindle1_C] = (int)pNUM.Value;
            }
            if (pNUM.Name == "nuSpindle1MkSLight0") {
                LightingController.SetLight(eCamLight.Spindle1_S, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.Spindle1_S] = (int)pNUM.Value;
            }
            if (pNUM.Name == "nuSpindle2MkLight0") {
                LightingController.SetLight(eCamLight.Spindle2_C, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.Spindle2_C] = (int)pNUM.Value;
            }
            if (pNUM.Name == "nuSpindle2MkSLight0") {
                LightingController.SetLight(eCamLight.Spindle2_S, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.Spindle2_S] = (int)pNUM.Value;
            }
            if (pNUM.Name == "nuPrealignMkLight0") {
                LightingController.SetLight(eCamLight.PreAlign1, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.PreAlign1] = (int)pNUM.Value;
            }
            if (pNUM.Name == "nuPrealignMkSLight0") {
                LightingController.SetLight(eCamLight.PreAlign2, (int)pNUM.Value, false, 0);
                iBufferLight[(int)eCamLight.PreAlign2] = (int)pNUM.Value;
            }
        }

        private void Light_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            NumericUpDown pNUM = (NumericUpDown)sender;
            string sTitle = "";

            if (pNUM.Name == "nuMappingLMkLight0") sTitle = "MAPPING L CAM CENTER LIGHT";
            if (pNUM.Name == "nuMappingLMkSLight0") sTitle = "MAPPING L CAM SIDE LIGHT";
            if (pNUM.Name == "nuMappingLIRMkSLight0") sTitle = "MAPPING L CAM IR LIGHT";
            if (pNUM.Name == "nuMappingLKerfMkLight0") sTitle = "MAPPING L CAM KERF LEFT LIGHT";
            if (pNUM.Name == "nuMappingLKerfMkSLight0") sTitle = "MAPPING L CAM KERF RIGHT LIGHT";
            if (pNUM.Name == "nuMappingMkLight0") sTitle = "MAPPING CAM CENTER LIGHT";
            if (pNUM.Name == "nuMappingMkSLight0") sTitle = "MAPPING CAM SIDE LIGHT";
            if (pNUM.Name == "nuMappingIRMkSLight0") sTitle = "MAPPING CAM IR LIGHT";
            if (pNUM.Name == "nuMappingKerfMkLight0") sTitle = "MAPPING CAM KERF LEFT LIGHT";
            if (pNUM.Name == "nuMappingKerfMkSLight0") sTitle = "MAPPING CAM KERF RIGHT LIGHT";
            if (pNUM.Name == "nuCenterOffsetMkLight0") sTitle = "MAPPING CAM CENTER OFFSET CENTER LIGHT";
            if (pNUM.Name == "nuCenterOffsetMkSLight0") sTitle = "MAPPING CAM CENTER OFFSET SIDE LIGHT";
            if (pNUM.Name == "nuSpindle1MkSLight0") sTitle = "SPINDLE1 CAM SIDE LIGHT";
            if (pNUM.Name == "nuSpindle1MkLight0") sTitle = "SPINDLE1 CAM CENTER LIGHT";
            if (pNUM.Name == "nuSpindle1IRMkSLight0") sTitle = "SPINDLE1 CAM IF LIGHT";
            if (pNUM.Name == "nuSpindle2MkSLight0") sTitle = "SPINDLE2 CAM SIDE LIGHT";
            if (pNUM.Name == "nuSpindle2MkLight0") sTitle = "SPINDLE2 CAM CENTER LIGHT";
            if (pNUM.Name == "nuSpindle2IRMkSLight0") sTitle = "SPINDLE2 CAM IF LIGHT";
            if (pNUM.Name == "nuPrealignMkLight0") sTitle = "PRE-ALIGN CAM LEFT LIGHT";
            if (pNUM.Name == "nuPrealignMkSLight0") sTitle = "PRE-ALIGN CAM RIGHT LIGHT";
            if (sTitle == "") return;

            pNUM.BackColor = Color.Lime;
            int sOldValue = (int)pNUM.Value;
            UTIL_.OpenKeypad_NumericUpDown(sTitle, ref pNUM, true);
            pNUM.BackColor = Color.White;
            try {
                if (sOldValue < 0 || sOldValue > 255) {
                    MessageBox.Show("LIGHT VALUE SET FAIL !" + ETC.NewLine + "SETTING VALUE = 0 ~ 255");
                    pNUM.Value = sOldValue;
                    return;
                }

                if (pNUM.Name == "nuMappingLMkLight0") {
                    if (/*CMC.Is[CMC.UseMappingLowScaleCam] == (int)eUSE.Use*/DATA_.InfoMappingLens == (int)eSelectLens.LowScale) {
                        if (DATA_.InfoMappingCamLight == (int)eLightType.T) LightingController.SetLightValue(eCamLight.MappingL_C, (int)pNUM.Value); // 테크닉스 조명
                        else LightingController.SetLight(eCamLight.MappingL_C, (int)pNUM.Value, false, 0); // 다솔 조명
                        iBufferLight[(int)eCamLight.MappingL_C] = (int)pNUM.Value;
                    }
                }
                if (pNUM.Name == "nuMappingLMkSLight0") {
                    LightingController.SetLight(eCamLight.MappingL_S, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.MappingL_S] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuMappingMkLight0") {
                    if (DATA_.InfoMappingCamLight == (int)eLightType.T) LightingController.SetLightValue(eCamLight.Mapping_C, (int)pNUM.Value); //TEKNIX 조명
                    else LightingController.SetLight(eCamLight.Mapping_C, (int)pNUM.Value, false, 0); //다솔 조명
                    iBufferLight[(int)eCamLight.Mapping_C] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuMappingMkSLight0") {
                    LightingController.SetLight(eCamLight.Mapping_S, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.Mapping_S] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuMappingKerfMkLight0") {
                    LightingController.SetLight(eCamLight.MappingKerf1, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.MappingKerf1] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuMappingKerfMkSLight0") {
                    LightingController.SetLight(eCamLight.MappingCamKerf2, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.MappingCamKerf2] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuCenterOffsetMkLight0") {
                    LightingController.SetLight(eCamLight.Mapping_C, (int)pNUM.Value, false, 0); //다솔 조명
                    iBufferCenterOffsetLight[(int)eCamLight.Mapping_C] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuCenterOffsetMkLight0") {
                    LightingController.SetLight(eCamLight.Mapping_S, (int)pNUM.Value, false, 0);
                    iBufferCenterOffsetLight[(int)eCamLight.Mapping_S] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuSpindle1MkSLight0") {
                    LightingController.SetLight(eCamLight.Spindle1_S, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.Spindle1_S] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuSpindle1MkLight0") {
                    LightingController.SetLight(eCamLight.Spindle1_C, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.Spindle1_C] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuSpindle2MkSLight0") {
                    LightingController.SetLight(eCamLight.Spindle2_S, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.Spindle2_S] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuSpindle2MkLight0") {
                    LightingController.SetLight(eCamLight.Spindle2_C, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.Spindle2_C] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuPrealignMkLight0") {
                    LightingController.SetLight(eCamLight.PreAlign1, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.PreAlign1] = (int)pNUM.Value;
                }
                if (pNUM.Name == "nuPrealignMkSLight0") {
                    LightingController.SetLight(eCamLight.PreAlign2, (int)pNUM.Value, false, 0);
                    iBufferLight[(int)eCamLight.PreAlign2] = (int)pNUM.Value;
                }
            }
            catch (Exception EX) {
                MessageBox.Show("SET LIGHT VALUE FAIL !" + ETC.NewLine + EX.Message);
                LogWR_.SaveLogException("FRMOperator -> Light_MouseDoubleClick fail", EX);
                pNUM.Value = sOldValue;
            }
        }

        private void numMappingTSizeRectX_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown pNUM = (NumericUpDown)sender;
            int Pattern = 0;
            int Search = 1;
            int KerfCheck = 2;
            int CenterOffsetPattern = 3;
            int CenterOffsetSearch = 4;

            int Camnumber = (int)eCAM.Mapping;
            if (pNUM.Name == "numMappingSearchX")
            {
                VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numMappingSearchY")
            {
                VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numMappingMarkX")
            {
                VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }
            if (pNUM.Name == "numMappingMarkY")
            {
                VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }
            if (pNUM.Name == "numMappingKerfCheckX")
            {
                VISION_.Data[Camnumber].KerfCheck.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, KerfCheck, VISION_.Data[Camnumber].KerfCheck.SizeX, VISION_.Data[Camnumber].KerfCheck.SizeY);
            }
            if (pNUM.Name == "numMappingKerfCheckY")
            {
                VISION_.Data[Camnumber].KerfCheck.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, KerfCheck, VISION_.Data[Camnumber].KerfCheck.SizeX, VISION_.Data[Camnumber].KerfCheck.SizeY);
            }
            if (pNUM.Name == "numCenterOffsetSearchX")
            {
                VISION_.Data[Camnumber].CenterOffsetSearch.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, CenterOffsetSearch, VISION_.Data[Camnumber].CenterOffsetSearch.SizeX, VISION_.Data[Camnumber].CenterOffsetSearch.SizeY);
            }
            if (pNUM.Name == "numCenterOffsetSearchY")
            {
                VISION_.Data[Camnumber].CenterOffsetSearch.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, CenterOffsetSearch, VISION_.Data[Camnumber].CenterOffsetSearch.SizeX, VISION_.Data[Camnumber].CenterOffsetSearch.SizeY);
            }
            if (pNUM.Name == "numCenterOffsetMarkX")
            {
                VISION_.Data[Camnumber].CenterOffsetPattern.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, CenterOffsetPattern, VISION_.Data[Camnumber].CenterOffsetPattern.SizeX, VISION_.Data[Camnumber].CenterOffsetPattern.SizeY);
            }
            if (pNUM.Name == "numCenterOffsetMarkY")
            {
                VISION_.Data[Camnumber].CenterOffsetPattern.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, CenterOffsetPattern, VISION_.Data[Camnumber].CenterOffsetPattern.SizeX, VISION_.Data[Camnumber].CenterOffsetPattern.SizeY);
            }

            Camnumber = (int)eCAM.MappingLow;
            if (pNUM.Name == "numMappingLSearchX")
            {
                VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numMappingLSearchY")
            {
                VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numMappingLMarkX")
            {
                VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }
            if (pNUM.Name == "numMappingLMarkY")
            {
                VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }

            Camnumber = (int)eCAM.Spindle1;
            if (pNUM.Name == "numSpindle1SearchX")
            {
                VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numSpindle1SearchY")
            {
                VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numSpindle1MarkX")
            {
                VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }
            if (pNUM.Name == "numSpindle1MarkY")
            {
                VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }

            Camnumber = (int)eCAM.Spindle2;
            if (pNUM.Name == "numSpindle2SearchX")
            {
                VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numSpindle2SearchY")
            {
                VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numSpindle2MarkX")
            {
                VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }
            if (pNUM.Name == "numSpindle2MarkY")
            {
                VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }

            Camnumber = (int)eCAM.PreAlign;
            if (pNUM.Name == "numPreAlignSearchX")
            {
                VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numPreAlignSearchY")
            {
                VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            }
            if (pNUM.Name == "numPreAlignMarkX")
            {
                VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }
            if (pNUM.Name == "numPreAlignMarkY")
            {
                VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            }
        }

        private void RoiSize_MouseDownClick(object sender, MouseEventArgs e)
        {
            NumericUpDown pNUM = (NumericUpDown)sender;
            string sTitle = "";
            int Pattern = 0;
            int Search = 1;
            int KerfCheck = 2;
            int CenterOffsetPattern = 3;
            int CenterOffsetSearch = 4;
            int Camnumber;

            if (pNUM.Name == "numMappingLSearchX") sTitle = "MAPPING L CAM SEARCH ROI X";
            if (pNUM.Name == "numMappingLSearchY") sTitle = "MAPPING L CAM SEARCH ROI Y";
            if (pNUM.Name == "numMappingLMarkX") sTitle = "MAPPING L CAM TRAIN ROI X";
            if (pNUM.Name == "numMappingLMarkY") sTitle = "MAPPNIG L CAM TRAIN ROI Y";
            if (pNUM.Name == "numMappingSearchX") sTitle = "MAPPING CAM SEARCH ROI X";
            if (pNUM.Name == "numMappingSearchY") sTitle = "MAPPING CAM SEARCH ROI Y";
            if (pNUM.Name == "numMappingMarkX") sTitle = "MAPPING CAM TRAIN ROI X";
            if (pNUM.Name == "numMappingMarkY") sTitle = "MAPPING CAM TRAIN ROI Y";
            if (pNUM.Name == "numMappingKerfCheckX") sTitle = "MAPPING CAM KERF MEASURE ROI X";
            if (pNUM.Name == "numMappingKerfCheckY") sTitle = "MAPPING CAM KERF MEASURE ROI Y";
            if (pNUM.Name == "numCenterOffsetSearchX") sTitle = "MAPPING CAM CENTER OFFSET SEARCH ROI X";
            if (pNUM.Name == "numCenterOffsetSearchY") sTitle = "MAPPING CAM CENTER OFFSET SEARCH ROI Y";
            if (pNUM.Name == "numCenterOffsetMarkX") sTitle = "MAPPING CAM CENTER OFFSET TRAIN ROI X";
            if (pNUM.Name == "numCenterOffsetMarkY") sTitle = "MAPPING CAM CENTER OFFSET TRAIN ROI Y";
            if (pNUM.Name == "numSpindle1SearchX") sTitle = "SPINDLE1 CAM SEARCH ROI X";
            if (pNUM.Name == "numSpindle1SearchY") sTitle = "SPINDLE1 CAM SEARCH ROI Y";
            if (pNUM.Name == "numSpindle1MarkX") sTitle = "SPINDLE1 CAM TRAIN ROI X";
            if (pNUM.Name == "numSpindle1MarkY") sTitle = "SPINDLE1 CAM TRAIN ROI Y";
            if (pNUM.Name == "numSpindle2SearchX") sTitle = "SPINDLE2 CAM SEARCH ROI X";
            if (pNUM.Name == "numSpindle2SearchY") sTitle = "SPINDLE2 CAM SEARCH ROI Y";
            if (pNUM.Name == "numSpindle2MarkX") sTitle = "SPINDLE2 CAM TRAIN ROI X";
            if (pNUM.Name == "numSpindle2MarkY") sTitle = "SPINDLE2 CAM TRAIN ROI Y";
            if (pNUM.Name == "numPreAlignSearchX") sTitle = "PRE-ALIGN CAM SEARCH ROI X";
            if (pNUM.Name == "numPreAlignSearchY") sTitle = "PRE-ALIGN CAM SEARCH ROI Y";
            if (pNUM.Name == "numPreAlignMarkX") sTitle = "PRE-ALIGN CAM TRAIN ROI X";
            if (pNUM.Name == "numPreAlignMarkY") sTitle = "PRE-ALING CAM TRAIN ROI Y";
            if (sTitle == "") return;

            pNUM.BackColor = Color.Lime;
            int sOldValue = (int)pNUM.Value;
            UTIL_.OpenKeypad_NumericUpDown(sTitle, ref pNUM, true);
            pNUM.BackColor = Color.White;
            try
            {
                Camnumber = (int)eCAM.MappingLow;
                if (pNUM.Name == "numMappingLSearchX")
                {
                    VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numMappingLSearchY")
                {
                    VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numMappingLMarkX")
                {
                    VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }
                if (pNUM.Name == "numMappingLMarkY")
                {
                    VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }

                Camnumber = (int)eCAM.Mapping;
                if (pNUM.Name == "numMappingSearchX")
                {
                    VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numMappingSearchY")
                {
                    VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numMappingMarkX")
                {
                    VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }
                if (pNUM.Name == "numMappingMarkY")
                {
                    VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }
                if (pNUM.Name == "numMappingKerfCheckX")
                {
                    VISION_.Data[Camnumber].KerfCheck.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, KerfCheck, VISION_.Data[Camnumber].KerfCheck.SizeX, VISION_.Data[Camnumber].KerfCheck.SizeY);
                }
                if (pNUM.Name == "numMappingKerfCheckY")
                {
                    VISION_.Data[Camnumber].KerfCheck.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, KerfCheck, VISION_.Data[Camnumber].KerfCheck.SizeX, VISION_.Data[Camnumber].KerfCheck.SizeY);
                }
                if (pNUM.Name == "numCenterOffsetSearchX")
                {
                    VISION_.Data[Camnumber].CenterOffsetSearch.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, CenterOffsetSearch, VISION_.Data[Camnumber].CenterOffsetSearch.SizeX, VISION_.Data[Camnumber].CenterOffsetSearch.SizeY);
                }
                if (pNUM.Name == "numCenterOffsetSearchY")
                {
                    VISION_.Data[Camnumber].CenterOffsetSearch.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, CenterOffsetSearch, VISION_.Data[Camnumber].CenterOffsetSearch.SizeX, VISION_.Data[Camnumber].CenterOffsetSearch.SizeY);
                }
                if (pNUM.Name == "numCenterOffsetMarkX")
                {
                    VISION_.Data[Camnumber].CenterOffsetPattern.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, CenterOffsetPattern, VISION_.Data[Camnumber].CenterOffsetPattern.SizeX, VISION_.Data[Camnumber].CenterOffsetPattern.SizeY);
                }
                if (pNUM.Name == "numCenterOffsetMarkY")
                {
                    VISION_.Data[Camnumber].CenterOffsetPattern.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, CenterOffsetPattern, VISION_.Data[Camnumber].CenterOffsetPattern.SizeX, VISION_.Data[Camnumber].CenterOffsetPattern.SizeY);
                }

                Camnumber = (int)eCAM.Spindle1;
                if (pNUM.Name == "numSpindle1SearchX")
                {
                    VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numSpindle1SearchY")
                {
                    VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numSpindle1MarkX")
                {
                    VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }
                if (pNUM.Name == "numSpindle1MarkY")
                {
                    VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }

                Camnumber = (int)eCAM.Spindle2;
                if (pNUM.Name == "numSpindle2SearchX")
                {
                    VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numSpindle2SearchY")
                {
                    VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numSpindle2MarkX")
                {
                    VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }
                if (pNUM.Name == "numSpindle2MarkY")
                {
                    VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }

                Camnumber = (int)eCAM.PreAlign;
                if (pNUM.Name == "numPreAlignSearchX")
                {
                    VISION_.Data[Camnumber].Search.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numPreAlignSearchY")
                {
                    VISION_.Data[Camnumber].Search.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
                }
                if (pNUM.Name == "numPreAlignMarkX")
                {
                    VISION_.Data[Camnumber].Pattern.SizeX = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }
                if (pNUM.Name == "numPreAlignMarkY")
                {
                    VISION_.Data[Camnumber].Pattern.SizeY = (int)pNUM.Value;
                    CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
                }
            }
            catch (Exception EX)
            {
                MessageBox.Show("SET ROI SIZE VALUE FAIL !" + ETC.NewLine + EX.Message);
                LogWR_.SaveLogException("FRMOperator -> RoiSize_MouseDownClick fail", EX);
                pNUM.Value = sOldValue;
            }
        }

        private void swSERARCH_ROI_CLICK(object sender, EventArgs e) { //비전 SREARCH ROI 저장
            btn = sender as Button;
            int Camnumber = 0;
            //버퍼 가지고 있다가. REG 클릭 하면 저장
            if (btn.Name == "btnMappingSchRoiAtch0") Camnumber = (int)eCAM.Mapping;
            else if (btn.Name == "btnSpindle1SchRoiAtch0") Camnumber = (int)eCAM.Spindle1;
            else if (btn.Name == "btnSpindle2SchRoiAtch0") Camnumber = (int)eCAM.Spindle2;
            else if (btn.Name == "btnPreAlignSchRoiAtch0") Camnumber = (int)eCAM.PreAlign;
            else if (btn.Name == "btnMappingLSchRoiAtch0") Camnumber = (int)eCAM.MappingLow;

            if (VISION_.Data[Camnumber].Search.View) VISION_.Data[Camnumber].Search.View = false;
            else VISION_.Data[Camnumber].Search.View = true;

            if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && Camnumber == (int)eCAM.Mapping) {
                CamProcess.Set_Disp_Image(eCAM.Mapping);
            }
        }

        private void swMASKTRAIN_CLICK(object sender, EventArgs e)
        {
            btn = sender as Button;
            string fn = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName;
            string PathName = "";
            int Camnumber = 0;
            int ch = iBufferCh;
            int mode = 0;

            if (btn.Name == "btnMappingmaskMkRoiReg0")
            {
                Camnumber = (int)eCAM.Mapping;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[(int)eCAM.Mapping];
                TXT_MaskThreshold_min.Text = CMD.Is[CMD.MappingAlignMinThreshold].ToString();
                TXT_MaskThreshold_max.Text = CMD.Is[CMD.MappingAlignMaxThreshold].ToString();
            }
            else if (btn.Name == "btnCenterOffsetMaskMkRoiReg0")
            {
                Camnumber = (int)eCAM.Mapping;
                PathName = Camnumber.ToString() + "CenterOffset" + ch.ToString();
                mode = iBufferCenterOffsetMode;
            }
            else if (btn.Name == "btnMappingLmaskMkRoiReg0")
            {
                Camnumber = (int)eCAM.MappingLow;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[(int)eCAM.MappingLow];
            }
            else if (btn.Name == "btnSpindle1maskMkRoiReg0")
            {
                Camnumber = (int)eCAM.Spindle1;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[(int)eCAM.Spindle1];
            }
            else if (btn.Name == "btnSpindle2maskMkRoiReg0")
            {
                Camnumber = (int)eCAM.Spindle2;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[(int)eCAM.Spindle2];
            }
            else if (btn.Name == "btnPrealignmaskMkRoiReg0")
            {
                Camnumber = (int)eCAM.PreAlign;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = (int)eFindMode.ShapeALL;
            }
            string strPath = fn + PathName;
            CamProcess.Set_MaskPattern(mode, strPath);
#if HALCON_12
            CamProcess.Grab_MaskImage(hWindowMask.HalconID);
#else
            CamProcess.Grab_MaskImage(hWindowMask.HalconWindow);
#endif
            pnlMaskSetting.Location = new Point(153, 65);
            pnlMaskSetting.Visible = true;
        }

        private void swMASKMODE_CLICK(object sender, EventArgs e)
        {
            Cbx = sender as ComboBox;
            int Camnumber = 0;

            if (Cbx.Name == "CBXMappingVisionMode") Camnumber = (int)eCAM.Mapping;
            else if (Cbx.Name == "CBXSpindle1VisionMode") Camnumber = (int)eCAM.Spindle1;
            else if (Cbx.Name == "CBXSpindle2VisionMode") Camnumber = (int)eCAM.Spindle2;
            else if (Cbx.Name == "CBXMappingLVisionMode") Camnumber = (int)eCAM.MappingLow;
            else if (Cbx.Name == "CBXCenterOffsetVisionMode")
            {
                iBufferCenterOffsetMode = Cbx.SelectedIndex;
                return;
            }
            iBufferMode[Camnumber] = Cbx.SelectedIndex;
            int ch = iBufferCh;
            TrainImageLoad(ch);
        }

        private void swMARK_Find_CLICK(object sender, EventArgs e)
        {
            btn = sender as Button;
            if (DATA_.bMF) return;

            int option = 0; //1이면 center offset 
            int mode = (int)eFindMode.NCC;
            int ch = iBufferCh;

            if (CHK_MAPPING_KERF_LIGHT.Checked)
            {
                CHK_MAPPING_KERF_LIGHT.Checked = false;
                ChkKerfLighting(CHK_MAPPING_KERF_LIGHT, EventArgs.Empty);
            }

            DATA_.iMANUAL.bool_1 = false;
            if (btn.Name == "btnFindMappingMk0")
            {
                CHK_MAPPING_KERF_LIGHT.Checked = false;
                VISION_.Data[(int)eCAM.Mapping].Score = iBufferScore[(int)eCAM.Mapping];
                mode = iBufferMode[(int)eCAM.Mapping];
            }
            else if (btn.Name == "btnFindMappingLMk0")
            {
                VISION_.Data[(int)eCAM.MappingLow].Score = iBufferScore[(int)eCAM.MappingLow];
                mode = iBufferMode[(int)eCAM.MappingLow];
            }
            else if (btn.Name == "btnFindCenterOffsetMk0")
            {
                VISION_.Data[(int)eCAM.Mapping].CenterOffsetScroe = iBufferCenterOffsetScore;
                mode = iBufferCenterOffsetMode;
                option = 1; // 
            }
            else if (btn.Name == "btnFindSpindle1Mk0")
            {
                VISION_.Data[(int)eCAM.Spindle1].Score = iBufferScore[(int)eCAM.Spindle1];
                mode = iBufferMode[(int)eCAM.Spindle1];
            }
            else if (btn.Name == "btnFindSpindle2Mk0")
            {
                VISION_.Data[(int)eCAM.Spindle2].Score = iBufferScore[(int)eCAM.Spindle2];
                mode = iBufferMode[(int)eCAM.Spindle2];
            }
            else if (btn.Name == "btnFindPreAlingMk0")
            {
                VISION_.Data[(int)eCAM.PreAlign].Score = iBufferScore[(int)eCAM.PreAlign];
                VISION_.PreAlignType = (int)ePreAlign.First;
                ch = 0;
                //mode = (int)eFindMode.ShapeALL ;
                if (CMC.Is[CMC.OptionPreAlignFind] == (int)eOptionPreAlign.NCC) mode = (int)eFindMode.NCC;
                else mode = (int)eFindMode.EdageFind;

                DATA_.iMANUAL.bool_1 = checkBox1.Checked;
                DATA_.iMANUAL.int_5 = IniPreAlign_Stage1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
                DATA_.iMANUAL.int_6 = 0;
            }
            else if (btn.Name == "btnFindPreAlingMk1")
            {
                VISION_.Data[(int)eCAM.PreAlign].Score = iBufferScore[(int)eCAM.PreAlign];
                VISION_.PreAlignType = (int)ePreAlign.Second;
                ch = 0;
                //mode = (int)eFindMode.ShapeALL ;
                if (CMC.Is[CMC.OptionPreAlignFind] == (int)eOptionPreAlign.NCC) mode = (int)eFindMode.NCC;
                else mode = (int)eFindMode.EdageFind;
                DATA_.iMANUAL.bool_1 = checkBox1.Checked;
                DATA_.iMANUAL.int_5 = IniPreAlign_Stage1.Checked ? (int)eTable.Stage1 : (int)eTable.Stage2;
                DATA_.iMANUAL.int_6 = 1;
            }
            checkBox1.Checked = false;

            DATA_.bManualVisionImeage = true; //매뉴얼 비젼 이미지 저장 
            DATA_.iMANUAL.int_1 = mode;
            DATA_.iMANUAL.int_2 = SelectCam;
            DATA_.iMANUAL.int_3 = ch;
            DATA_.iMANUAL.int_4 = option;   //1이면 center offset 
            UTIL_.RunManual(MN.VisionFind, "VISION FIND TEST");
        }

        private void swMARK_ROI_CLICK(object sender, EventArgs e)
        {
            btn = sender as Button;
            int Camnumber = 0;
            //버퍼 가지고 있다가. TRAIN 클릭 하면 저장
            if (btn.Name == "btnMappingMkRoiAtch0") Camnumber = (int)eCAM.Mapping;
            else if (btn.Name == "btnSpindle1MkRoiAtch0") Camnumber = (int)eCAM.Spindle1;
            else if (btn.Name == "btnSpindle2MkRoiAtch0") Camnumber = (int)eCAM.Spindle2;
            else if (btn.Name == "btnPreAlignMkRoiAtch0") Camnumber = (int)eCAM.PreAlign;
            else if (btn.Name == "btnMappingLMkRoiAtch0") Camnumber = (int)eCAM.MappingLow;

            if (VISION_.Data[Camnumber].Pattern.View) VISION_.Data[Camnumber].Pattern.View = false;
            else VISION_.Data[Camnumber].Pattern.View = true;

            if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && Camnumber == (int)eCAM.Mapping) {
                CamProcess.Set_Disp_Image(eCAM.Mapping);
            }
        }

        private void swSEARCH_ROI_REG_CLICK(object sender, EventArgs e)
        {
            btn = sender as Button;
            //SEARCH ROI 저장
            if (btn.Name == "btnMappingSchRoiReg0") {
                if (btnMappingSchRoiReg0.BackColor == Color.White) btnMappingSchRoiReg0.BackColor = Color.Green;
                else btnMappingSchRoiReg0.BackColor = Color.White;
            }
        }

        private void swTRAIN_CLICK(object sender, EventArgs e)
        {
            btn = sender as Button;
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "MATCH 영상을 트레인 하겠습니까?" : "Pattern Save?";

            string sMSG = sLmsg;
            if (!UTIL_.PrintMassage(sMSG, false, false)) return;
            //트레인
            string PathName = "";
            string fn = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName;
            int ch = iBufferCh;
            int Camnumber = 0;
            int mode = 0;
            int option = 0; //1이면 center offset 
            bool isAllcheck = false;

            if (btn.Name == "btnMappingMkRoiReg0") {
                Camnumber = (int)eCAM.Mapping;
                if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && Camnumber == (int)eCAM.Mapping)
                    PathName = Camnumber.ToString() + ch.ToString() + "_AI";
                else
                    PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[Camnumber];
                if (btnMappingSchRoiReg0.BackColor == Color.Green) {
                    btnMappingSchRoiReg0.BackColor = Color.White;
                    isAllcheck = true;
                }
            }
            else if (btn.Name == "btnCenterOffsetMkRoiReg0") {
                Camnumber = (int)eCAM.Mapping;
                PathName = Camnumber.ToString() + "CenterOffset" + ch.ToString();
                mode = iBufferCenterOffsetMode;
                option = 1;
            }
            else if (btn.Name == "btnMappingLMkRoiReg0") {
                Camnumber = (int)eCAM.MappingLow;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[Camnumber];
            }
            else if (btn.Name == "btnSpindle1MkRoiReg0") {
                Camnumber = (int)eCAM.Spindle1;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[Camnumber];
            }
            else if (btn.Name == "btnSpindle2MkRoiReg0") {
                Camnumber = (int)eCAM.Spindle2;
                PathName = Camnumber.ToString() + ch.ToString();
                mode = iBufferMode[Camnumber];
            }
            else if (btn.Name == "btnPrealignMkRoiReg0") {
                if (!RBPreAlignNcc.Checked) return;
                if (CBit.Check(CBit.FreeAlignLive)) UTIL_.DELAY(100);
                ch = 0; //프리얼라인 값은 채널이 고정 
                Camnumber = (int)eCAM.PreAlign;
                PathName = Camnumber.ToString() + ch.ToString();
                //mode = (int)eFindMode.ShapeLong ;
                mode = (int)eFindMode.NCC;
            }
            else if (btn.Name == "btnPrealignMkRoiReg1") {
                if (!RBPreAlignNcc.Checked) return;
                if (CBit.Check(CBit.FreeAlignLive)) UTIL_.DELAY(100);
                ch = 0; //프리얼라인 값은 채널이 고정 
                Camnumber = (int)eCAM.PreAlign;
                PathName = Camnumber.ToString() + ch.ToString() + "_1";
                //mode = (int)eFindMode.ShapeLong ;
                mode = (int)eFindMode.NCC;
            }

            string strPath = fn + PathName;
            CamProcess.Set_Pattern(mode, strPath, DICING_.curCh, option);
            if (isAllcheck) { F.Device.SetMappingCopy(ch); }
            TrainImageLoad(ch); //등록된 이미지 표시 
            if (btn.Name == "btnPrealignMkRoiReg0") {
                VISION_.PreAlignType = (int)ePreAlign.First;
                if (!CamProcess.Get_Find(T.Manual, mode, Camnumber, ch, ref DEF.RstMaching, false)) {
                    MessageBox.Show("PRE-ALING TRAIN FAIL !");
                    return;
                }
            }
            if (btn.Name == "btnPrealignMkRoiReg1") {
                VISION_.PreAlignType = (int)ePreAlign.Second;
                if (!CamProcess.Get_Find(T.Manual, mode, Camnumber, ch, ref DEF.RstMaching, false)) {
                    MessageBox.Show("PRE-ALING TRAIN FAIL !");
                    return;
                }
            }
        }

        private void swCAM_PARA_CLICK(object sender, EventArgs e)
        {
            btn = sender as Button;
            int ch = iBufferCh;
            int Camnumber;
            int Choffset = 1;
            string message = DATA_.MCLanguage == (int)eLanguage.Korea ? "VISION 파라메타 저장 하겠습니까?" : "SAVE VISION PARAMETER?";
            if (!UTIL_.PrintMassage(message, false, false)) return;

            if (btn.Name == "btnMappingCamPara_SAVE") { //고배율 
                Camnumber = (int)eCAM.Mapping;
                if (tbMappingOption.SelectedTab == tbMappingOption.TabPages["AlignMark"]) {
                    FileWR_.WriteMDLPara(CMD.MappingCamMatchRate + (ch * Choffset), Convert.ToInt32(nuMappingMkScore0.Value));
                    if (CHK_MAPPING_KERF_LIGHT.Checked) {
                        FileWR_.WriteMDLPara(CMD.MappingKerfLightC, Convert.ToInt32(nuMappingMkLight0.Value));
                        FileWR_.WriteMDLPara(CMD.MappingKerfLightS, Convert.ToInt32(nuMappingMkSLight0.Value));
                        FileWR_.WriteMDLPara(CMD.MappingKerfLightS1, Convert.ToInt32(nuMappingKerfMkSLight0.Value));
                        FileWR_.WriteMDLPara(CMD.MappingKerfLightS2, Convert.ToInt32(nuMappingKerfMkLight0.Value));
                    }
                    else {
                        FileWR_.WriteMDLPara(CMD.MappingLightC + (ch * Choffset), Convert.ToInt32(nuMappingMkLight0.Value));
                        FileWR_.WriteMDLPara(CMD.MappingLightS + (ch * Choffset), Convert.ToInt32(nuMappingMkSLight0.Value));
                    }
                    FileWR_.WriteMDLPara(CMD.MappingCamSearchRoiW + (ch * Choffset), Convert.ToInt32(numMappingSearchX.Value));
                    FileWR_.WriteMDLPara(CMD.MappingCamSearchRoiH + (ch * Choffset), Convert.ToInt32(numMappingSearchY.Value));
                    FileWR_.WriteMDLPara(CMD.MappingCamMarkRoiW + (ch * Choffset), Convert.ToInt32(numMappingMarkX.Value));
                    FileWR_.WriteMDLPara(CMD.MappingCamMarkRoiH + (ch * Choffset), Convert.ToInt32(numMappingMarkY.Value));
                    FileWR_.WriteMDLPara(CMD.MappingCamMatchMode + (ch * Choffset), iBufferMode[Camnumber]);
                    FileWR_.WriteMDLPara(CMD.MappingCamKerfRoiW, Convert.ToInt32(numMappingKerfCheckX.Value));
                    FileWR_.WriteMDLPara(CMD.MappingCamKerfRoiH, Convert.ToInt32(numMappingKerfCheckY.Value));
                } //align mark 탭
                else {
                    FileWR_.WriteMDLPara(CMD.CenterOffsetMatchRate + (ch * Choffset), Convert.ToInt32(nuCenterOffsetMkScore0.Value));
                    FileWR_.WriteMDLPara(CMD.CenterOffsetLightC + (ch * Choffset), Convert.ToInt32(nuCenterOffsetMkLight0.Value));
                    FileWR_.WriteMDLPara(CMD.CenterOffsetLightS + (ch * Choffset), Convert.ToInt32(nuCenterOffsetMkSLight0.Value));
                    FileWR_.WriteMDLPara(CMD.CenterOffsetSearchRoiW + (ch * Choffset), Convert.ToInt32(numCenterOffsetSearchX.Value));
                    FileWR_.WriteMDLPara(CMD.CenterOffsetSearchRoiH + (ch * Choffset), Convert.ToInt32(numCenterOffsetSearchY.Value));
                    FileWR_.WriteMDLPara(CMD.CenterOffsetMarkRoiW + (ch * Choffset), Convert.ToInt32(numCenterOffsetMarkX.Value));
                    FileWR_.WriteMDLPara(CMD.CenterOffsetMarkRoiH + (ch * Choffset), Convert.ToInt32(numCenterOffsetMarkY.Value));
                    FileWR_.WriteMDLPara(CMD.CenterOffsetMatchMode + (ch * Choffset), iBufferCenterOffsetMode);
                } //centeroffset mark 탭
            }
            else if (btn.Name == "btnMappingLCamPara_SAVE") { //저배율 (7200에서는 사용 안하는 카메라!)
                Camnumber = (int)eCAM.MappingLow;
                FileWR_.WriteMDLPara(CMD.MappingCamLMatchRate + (ch * Choffset), Convert.ToInt32(nuMappingLMkScore0.Value));
                FileWR_.WriteMDLPara(CMD.MappingLLightC + (ch * Choffset), Convert.ToInt32(nuMappingLMkLight0.Value));
                FileWR_.WriteMDLPara(CMD.MappingLLightS + (ch * Choffset), Convert.ToInt32(nuMappingLMkSLight0.Value));
                //FileWR_.WriteMDLPara(CMD.MappingCamLSearchRoiW + (ch * Choffset), Convert.ToInt32(numMappingLSearchX.Value));
                //FileWR_.WriteMDLPara(CMD.MappingCamLSearchRoiH + (ch * Choffset), Convert.ToInt32(numMappingLSearchY.Value));
                FileWR_.WriteMCPara(CMC.MappingCamLSearchRoiW, Convert.ToInt32(numMappingLSearchX.Value));
                FileWR_.WriteMCPara(CMC.MappingCamLSearchRoiH, Convert.ToInt32(numMappingLSearchY.Value));
                FileWR_.WriteMDLPara(CMD.MappingCamLMarkRoiW + (ch * Choffset), Convert.ToInt32(numMappingLMarkX.Value));
                FileWR_.WriteMDLPara(CMD.MappingCamLMarkRoiH + (ch * Choffset), Convert.ToInt32(numMappingLMarkY.Value));
                FileWR_.WriteMDLPara(CMD.MappingCamLMatchMode + (ch * Choffset), iBufferMode[Camnumber]);
                FileWR_.WriteMDLPara(CMD.MappingLMarkInspectionMode + (ch * Choffset), iBufferMarkInspectionMode);
            } // (7200에서는 사용 안하는 카메라!)
            else if (btn.Name == "btnSpindle1CamPara_SAVE") {
                Camnumber = (int)eCAM.Spindle1;
                FileWR_.WriteMDLPara(CMD.Sp1CamMatchRate + (ch * Choffset), Convert.ToInt32(nuSpindle1MkScore0.Value));
                FileWR_.WriteMDLPara(CMD.Sp1LightC + (ch * Choffset), Convert.ToInt32(nuSpindle1MkLight0.Value));
                FileWR_.WriteMDLPara(CMD.Sp1LightS + (ch * Choffset), Convert.ToInt32(nuSpindle1MkSLight0.Value));
                FileWR_.WriteMDLPara(CMD.Sp1CamSearchRoiW + (ch * Choffset), Convert.ToInt32(numSpindle1SearchX.Value));
                FileWR_.WriteMDLPara(CMD.Sp1CamSearchRoiH + (ch * Choffset), Convert.ToInt32(numSpindle1SearchY.Value));
                FileWR_.WriteMDLPara(CMD.Sp1CamMarkRoiW + (ch * Choffset), Convert.ToInt32(numSpindle1MarkX.Value));
                FileWR_.WriteMDLPara(CMD.Sp1CamMarkRoiH + (ch * Choffset), Convert.ToInt32(numSpindle1MarkY.Value));
                FileWR_.WriteMDLPara(CMD.Sp1CamMatchMode + (ch * Choffset), iBufferMode[Camnumber]);
            }
            else if (btn.Name == "btnSpindle2CamPara_SAVE") {
                Camnumber = (int)eCAM.Spindle2;
                FileWR_.WriteMDLPara(CMD.Sp2CamMatchRate + (ch * Choffset), Convert.ToInt32(nuSpindle2MkScore0.Value));
                FileWR_.WriteMDLPara(CMD.Sp2LightC + (ch * Choffset), Convert.ToInt32(nuSpindle2MkLight0.Value));
                FileWR_.WriteMDLPara(CMD.Sp2LightS + (ch * Choffset), Convert.ToInt32(nuSpindle2MkSLight0.Value));
                FileWR_.WriteMDLPara(CMD.Sp2CamSearchRoiW + (ch * Choffset), Convert.ToInt32(numSpindle2SearchX.Value));
                FileWR_.WriteMDLPara(CMD.Sp2CamSearchRoiH + (ch * Choffset), Convert.ToInt32(numSpindle2SearchY.Value));
                FileWR_.WriteMDLPara(CMD.Sp2CamMarkRoiW + (ch * Choffset), Convert.ToInt32(numSpindle2MarkX.Value));
                FileWR_.WriteMDLPara(CMD.Sp2CamMarkRoiH + (ch * Choffset), Convert.ToInt32(numSpindle2MarkY.Value));
                FileWR_.WriteMDLPara(CMD.Sp2CamMatchMode + (ch * Choffset), iBufferMode[Camnumber]);
            }
            else if (btn.Name == "btnPreAlignCamPara_SAVE") {
                ch = 0; //프리얼라인 값은 채널이 고정 
                FileWR_.WriteMDLPara(CMD.PreAligCamMatchRate + (ch * Choffset), Convert.ToInt32(nuPreAlignMkScore0.Value));
                FileWR_.WriteMCPara(CMC.PreAlignLightC, Convert.ToInt32(nuPrealignMkLight0.Value));
                FileWR_.WriteMCPara(CMC.PreAlignLightS, Convert.ToInt32(nuPrealignMkSLight0.Value));
                FileWR_.WriteParameter(OptionFreeAlign);
                FileWR_.WriteParameter(CHK_BLOB);
                FileWR_.WriteMCPara(CMC.PreAlignCamCenterLineWidthOffsetX + (ch * Choffset), (int)numPreAlignCenterLineWidthOffset.Value);

                DATA_.iMANUAL.int_1 = (int)(CMC.Is[CMC.PreAlignCamPixelX] / 2);
                DATA_.iMANUAL.int_2 = (int)(numPreAlignSearchX.Value / 2) + Math.Abs((int)numPreAlignSearchOffsetX.Value);
                if (DATA_.iMANUAL.int_1 < DATA_.iMANUAL.int_2) {
                    DATA_.iMANUAL.int_3 = Math.Abs(DATA_.iMANUAL.int_1 - DATA_.iMANUAL.int_2);
                    if ((int)numPreAlignSearchOffsetX.Value > 0)
                        DATA_.iMANUAL.int_4 = (int)numPreAlignSearchOffsetX.Value - DATA_.iMANUAL.int_3; //+
                    else
                        DATA_.iMANUAL.int_4 = (int)numPreAlignSearchOffsetX.Value + DATA_.iMANUAL.int_3; //-

                    if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiW_S, (int)numPreAlignSearchX.Value);
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiOffsetX_S, DATA_.iMANUAL.int_4);
                    }
                    else {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiW_L, (int)numPreAlignSearchX.Value);
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiOffsetX_L, DATA_.iMANUAL.int_4);
                    }
                    numPreAlignSearchOffsetX.Value = (int)DATA_.iMANUAL.int_4;
                }
                else {
                    if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiW_S, (int)numPreAlignSearchX.Value);
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiOffsetX_S, (int)numPreAlignSearchOffsetX.Value);
                    }
                    else {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiW_L, (int)numPreAlignSearchX.Value);
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiOffsetX_L, (int)numPreAlignSearchOffsetX.Value);
                    }
                }

                DATA_.iMANUAL.int_1 = (int)(CMC.Is[CMC.PreAlignCamPixelY] / 2);
                DATA_.iMANUAL.int_2 = (int)numPreAlignSearchY.Value / 2;
                if (DATA_.iMANUAL.int_1 < DATA_.iMANUAL.int_2) {
                    DATA_.iMANUAL.int_3 = Math.Abs(DATA_.iMANUAL.int_1 - DATA_.iMANUAL.int_2);
                    if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiH_S, (int)numPreAlignSearchY.Value);
                    }
                    else {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiH_L, (int)numPreAlignSearchY.Value);
                    }
                }
                else {
                    if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiH_S, (int)numPreAlignSearchY.Value);
                    }
                    else {
                        FileWR_.WriteMCPara(CMC.PreAlignSearchRoiH_L, (int)numPreAlignSearchY.Value);
                    }
                }

                if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                    if (CMC.Is[CMC.PreAlignSearchRoiW_S] <= (int)numPreAlignMarkX.Value)
                        if ((int)CMC.Is[CMC.PreAlignSearchRoiW_S] <= 50) numPreAlignMarkX.Value = (int)CMC.Is[CMC.PreAlignSearchRoiW_S];
                        else numPreAlignMarkX.Value = (int)CMC.Is[CMC.PreAlignSearchRoiW_S] - 50;
                }
                else {
                    if (CMC.Is[CMC.PreAlignSearchRoiW_L] <= (int)numPreAlignMarkX.Value) {
                        if (CMC.Is[CMC.PreAlignSearchRoiW_L] > 50) {
                            numPreAlignMarkX.Value = (int)CMC.Is[CMC.PreAlignSearchRoiW_L] - 50;
                        }
                    }
                }

                //FileWR_.WR_MDLPara(CMD.PreAlignCamMarkRoiW + (ch * Choffset), (int)numPreAlignMarkX.Value);
                FileWR_.WriteMCPara(CMC.PreAlignCamMarkRoiW, (int)numPreAlignMarkX.Value);

                if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                    if (CMC.Is[CMC.PreAlignSearchRoiH_S] <= (int)numPreAlignMarkY.Value)
                        if ((int)CMC.Is[CMC.PreAlignSearchRoiH_S] <= 50) numPreAlignMarkY.Value = (int)CMC.Is[CMC.PreAlignSearchRoiH_S];
                        else numPreAlignMarkY.Value = (int)CMC.Is[CMC.PreAlignSearchRoiH_S] - 50;
                }
                else {
                    if (CMC.Is[CMC.PreAlignSearchRoiH_L] <= (int)numPreAlignMarkY.Value) {
                        if ((int)CMC.Is[CMC.PreAlignSearchRoiH_L] > 50) {
                            numPreAlignMarkY.Value = (int)CMC.Is[CMC.PreAlignSearchRoiH_L] - 50;
                        }
                    }
                }

                //FileWR_.WR_MDLPara(CMD.PreAlignCamMarkRoiH + (ch * Choffset), (int)numPreAlignMarkY.Value);
                FileWR_.WriteMCPara(CMC.PreAlignCamMarkRoiH, (int)numPreAlignMarkY.Value);

                DATA_.iMANUAL.int_1 = (int)(CMC.Is[CMC.PreAlignCamPixelX] / 2);
                DATA_.iMANUAL.int_2 = (int)((int)numPreAlignMarkX.Value / 2) + Math.Abs((int)numPreAlignMarkOffsetX.Value);
                if (DATA_.iMANUAL.int_1 < DATA_.iMANUAL.int_2) {
                    DATA_.iMANUAL.int_3 = Math.Abs(DATA_.iMANUAL.int_1 - DATA_.iMANUAL.int_2);
                    if ((int)numPreAlignMarkOffsetX.Value > 0)
                        DATA_.iMANUAL.int_4 = (int)numPreAlignMarkOffsetX.Value - DATA_.iMANUAL.int_3; //+
                    else
                        DATA_.iMANUAL.int_4 = (int)numPreAlignMarkOffsetX.Value + DATA_.iMANUAL.int_3; //-

                    //FileWR_.WR_MDLPara(CMD.PreAlignMarkRoiOffsetX, DATA_.iMANUAL.int_4);
                    FileWR_.WriteMCPara(CMC.PreAlignMarkRoiOffsetX, DATA_.iMANUAL.int_4);
                    numPreAlignMarkOffsetX.Value = DATA_.iMANUAL.int_4;
                }
                else {
                    //FileWR_.WR_MDLPara(CMD.PreAlignMarkRoiOffsetX, (int)numPreAlignMarkOffsetX.Value);
                    FileWR_.WriteMCPara(CMC.PreAlignMarkRoiOffsetX, (int)numPreAlignMarkOffsetX.Value);
                }

                //offset x/y
                if (IniPreAlign_Stage1.Checked) {
                    if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX1_S, double.Parse(lbPreAlignP1_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY1_S, double.Parse(lbPreAlignP1_Y.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX2_S, double.Parse(lbPreAlignP2_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY2_S, double.Parse(lbPreAlignP2_Y.Text));
                    }
                    else {
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX1_L, double.Parse(lbPreAlignP1_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY1_L, double.Parse(lbPreAlignP1_Y.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX2_L, double.Parse(lbPreAlignP2_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY2_L, double.Parse(lbPreAlignP2_Y.Text));
                    }
                }
                else {
                    if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX1_S, double.Parse(lbPreAlignP1_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY1_S, double.Parse(lbPreAlignP1_Y.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX2_S, double.Parse(lbPreAlignP2_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY2_S, double.Parse(lbPreAlignP2_Y.Text));
                    }
                    else {
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX1_L, double.Parse(lbPreAlignP1_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY1_L, double.Parse(lbPreAlignP1_Y.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX2_L, double.Parse(lbPreAlignP2_X.Text));
                        FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY2_L, double.Parse(lbPreAlignP2_Y.Text));
                    }
                }

                DEF.PreAlignStandardRoi();
                C.LDPicker.GetPreAlignSearchRoi(); // pre-align 때문에 소형바, 확대바 search roi 값 가져옴!!
                F.Auto.GetPreAlignTrainImage();
            }
            OptionData_View();
        }

        private void TrainImageLoad(int ch)
        {
            string fn = PATH_.VISION + DATA_.sGroupName + "\\" + DATA_.sJobName;
            int Camnumber = (int)eCAM.Mapping;
            string PathName;
            if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && Camnumber == (int)eCAM.Mapping) {
                PathName = Camnumber.ToString() + ch.ToString() + "_AI.jpg";
            }
            else {  
                PathName = Camnumber.ToString() + ch.ToString() + ".jpg";
            }
            string strPath = fn + PathName;
            FileInfo isfile = new FileInfo(strPath);
            if (isfile.Exists)
            {
                using (FileStream fsIn = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    pbxTrainMappingImage.Image = bitmap;
                    pbxTrainMappingImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    pbxTrainMappingImage.Invalidate();
                    fsIn.Close();
                }
            }
            else pbxTrainMappingImage.Image = null;

            PathName = Camnumber.ToString() + "CenterOffset" + ch.ToString() + ".jpg";
            strPath = fn + PathName;
            isfile = new FileInfo(strPath);
            if (isfile.Exists)
            {
                using (FileStream fsIn = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    pbxTrainCenterOffsetImage.Image = bitmap;
                    pbxTrainCenterOffsetImage.Invalidate();
                    fsIn.Close();
                }
            }
            else pbxTrainCenterOffsetImage.Image = null;

            Camnumber = (int)eCAM.MappingLow;
            PathName = Camnumber.ToString() + ch.ToString() + ".jpg";
            strPath = fn + PathName;
            isfile = new FileInfo(strPath);
            if (isfile.Exists)
            {
                using (FileStream fsIn = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    pbxTrainMappingLImage.Image = bitmap;
                    pbxTrainMappingLImage.Invalidate();
                    fsIn.Close();
                }
            }
            else pbxTrainMappingLImage.Image = null;

            Camnumber = (int)eCAM.Spindle1;
            PathName = Camnumber.ToString() + ch.ToString() + ".jpg";
            strPath = fn + PathName;
            isfile = new FileInfo(strPath);
            if (isfile.Exists)
            {
                using (FileStream fsIn = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    pbxTrainSpindle1Image.Image = bitmap;
                    pbxTrainSpindle1Image.Invalidate();
                    fsIn.Close();
                }
            }
            else pbxTrainSpindle1Image.Image = null;

            Camnumber = (int)eCAM.Spindle2;
            PathName = Camnumber.ToString() + ch.ToString() + ".jpg";
            strPath = fn + PathName;
            isfile = new FileInfo(strPath);
            if (isfile.Exists)
            {
                using (FileStream fsIn = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    pbxTrainSpindle2Image.Image = bitmap;
                    pbxTrainSpindle2Image.Invalidate();
                    fsIn.Close();
                }
            }
            else pbxTrainSpindle2Image.Image = null;

            ch = 0; // 프리 얼라인은 채널이 0으로 고정 
            Camnumber = (int)eCAM.PreAlign;
            PathName = Camnumber.ToString() + ch.ToString() + ".jpg";
            strPath = fn + PathName;
            isfile = new FileInfo(strPath);
            if (isfile.Exists)
            {
                using (FileStream fsIn = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    pbxTrainPrealignImage.Image = bitmap;
                    pbxTrainPrealignImage.Invalidate();
                    fsIn.Close();
                }
            }
            else pbxTrainPrealignImage.Image = null;

            ch = 0;
            Camnumber = (int)eCAM.PreAlign;
            PathName = Camnumber.ToString() + ch.ToString() + "_1.jpg";
            strPath = fn + PathName;
            isfile = new FileInfo(strPath);
            if (isfile.Exists)
            {
                using (FileStream fsIn = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Image source = Image.FromStream(fsIn);
                    Bitmap bitmap = new Bitmap(source);
                    pbxTrainPrealignImage1.Image = bitmap;
                    pbxTrainPrealignImage1.Invalidate();
                    fsIn.Close();
                }
            }
            else pbxTrainPrealignImage1.Image = null;
        }

        private void hWindowDisplay_MouseDown(object sender, MouseEventArgs e)
        {
            int icamera = VISION_.SelectCamera;
            if (icamera == (int)eCAM.Mapping && CW.ConfirmUser[CW.RunningMassage].MoveOK && DATA_.eLoginLevel <= eLogLevel.OP) C.Cam.AutoPageCheck = true; //22.1222 HK.PARK 수정
            C.Cam.Mouse_Area(hWindowDisplay, e.X, e.Y);
            C.Cam.AutoPageCheck = false;
        }

        private void hWindowDisplay_MouseUp(object sender, MouseEventArgs e) { C.Cam.Mouse_Events_off(); }

        private void btnMarkROI_Click(object sender, EventArgs e) { CamProcess.Add_MaskRegion(hWindowMask.HalconID); }

        private void btnMaskImageFilterApply_Click(object sender, EventArgs e)
        {
            try
            {
                int MinThreshold = int.Parse(TXT_MaskThreshold_min.Text);
                int MaxThreshold = int.Parse(TXT_MaskThreshold_max.Text);
                if (MinThreshold >= MaxThreshold)
                {
                    MessageBox.Show("THRESHOLD MIN 값이 MAX 값보다 같거나 클 수 없습니다 !");
                    return;
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("값 입력 잘못 하였습니다." + ETC.NewLine + E.Message);
                return;
            }

            int.TryParse(TXT_MaskThreshold_min.Text, out int ThresholdMin);
            int.TryParse(TXT_MaskThreshold_max.Text, out int ThresholdMax);
            int.TryParse(TXT_MaskClosing.Text, out int Closing);
            int.TryParse(TXT_MaskOpening.Text, out int Opening);
#if HALCON_12
            CamProcess.Set_MaskFilter_Threshold(hWindowMask.HalconID, ThresholdMin , ThresholdMax , Closing , Opening);
#else
            CamProcess.Set_MaskFilter_Threshold(hWindowMask.HalconWindow, ThresholdMin, ThresholdMax, Closing, Opening);
#endif
        }

        private void btnMaskSave_Click(object sender, EventArgs e)
        {
            int ch = iBufferCh;
            try
            {
                if (int.Parse(TXT_MaskThreshold_min.Text) >= int.Parse(TXT_MaskThreshold_max.Text))
                {
                    MessageBox.Show("THRESHOLD MIN 값이 MAX 값보다 같거나 클 수 없습니다 !");
                    return;
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("값 입력 잘못 하였습니다." + ETC.NewLine + E.Message);
                return;
            }
            FileWR_.WriteMDLPara(CMD.MappingAlignMinThreshold, Convert.ToDouble(TXT_MaskThreshold_min.Text));
            FileWR_.WriteMDLPara(CMD.MappingAlignMaxThreshold, Convert.ToDouble(TXT_MaskThreshold_max.Text));


#if HALCON_12
            CamProcess.Set_MaskSave(hWindowMask.HalconID);
#else
            CamProcess.Set_MaskSave(hWindowMask.HalconWindow);
#endif
            pnlMaskSetting.Visible = false;
            TrainImageLoad(ch); //등록된 이미지 표시 
        }

        private void btnMaskClose_Click(object sender, EventArgs e)
        {
            int ch = iBufferCh;
            pnlMaskSetting.Visible = false;
            TrainImageLoad(ch); //등록된 이미지 표시 
        }
        #endregion "비전 함수's"

        private void btnMappingCameraSave_Click(object sender, EventArgs e)
        {
            if (!(VISION_.SelectCamera == (int)eCAM.Spindle1) && !(VISION_.SelectCamera == (int)eCAM.Spindle2)) return;

            string[] sCam = { "Mapping Cam", "Spindle1 Cam", "Spindle2 Cam", "PreAlign Cam" };
            string[] sStage = { "STAGE 1", "STAGE 2" };
            int iSelectStage = DICING_.curStage;
            string msg = "[" + sCam[SelectCam] + "] TABLE : " + sStage[iSelectStage];
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "센터간격을 수정 하시겠습니다. ?" : "Center Position Change ?";
            msg += sLmsg;
            if (!UTIL_.PrintMassage(msg, false, false)) return;

            int mtX = DICING_.curStage == (int)eTable.Stage1 ? CM.TableX1 : CM.TableX2;
            int mtY = rdoSpindel1.Checked == true ? CM.SpindleY1 : CM.SpindleY2;
            int DataPoint = DICING_.curStage == (int)eTable.Stage1 ? CM.pStage1_Center : CM.pStage2_Center;

            int[] iZ1Camera = { CMC.MappingCameraSt1SP1Offset, CMC.MappingCameraSt2SP1Offset };
            int[] iZ2Camera = { CMC.MappingCameraSt1SP2Offset, CMC.MappingCameraSt2SP2Offset };

            if (rdoSpindel1.Checked)
            {
                if ((CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(CM.STS[mtX].CurrentPosition - (CDbl.Is[CDbl.Sp1CenterZeroX]))) ||
                     (CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(CM.STS[mtY].CurrentPosition - (CDbl.Is[CDbl.Sp1CenterZeroY]))))
                {
                    MessageBox.Show("Setting Input range exceeded !");
                    return;
                }
                double SP1OffsetX = CM.DATA[mtX, CM.pSpindle1Cam_StageCenter].Pos + (CM.STS[mtX].CurrentPosition - CDbl.Is[CDbl.Sp1CenterZeroX]);
                double SP1OffsetY = CM.DATA[mtY, DataPoint].Pos + (CM.STS[mtY].CurrentPosition - CDbl.Is[CDbl.Sp1CenterZeroY]);

                CM.OLD = CM.DATA[mtX, CM.pSpindle1Cam_StageCenter];
                CM.DATA[mtX, CM.pSpindle1Cam_StageCenter].Pos = double.Parse(string.Format("{0:0.0000}", SP1OffsetX));
                FileWR_.WriteMTData(mtX, CM.pSpindle1Cam_StageCenter);

                CM.OLD = CM.DATA[mtY, DataPoint];
                CM.DATA[mtY, DataPoint].Pos = double.Parse(string.Format("{0:0.0000}", SP1OffsetY));
                FileWR_.WriteMTData(mtY, DataPoint);

                FileWR_.WriteMachinePara(iZ1Camera[DICING_.curStage], double.Parse(string.Format("{0:0.0000}", (lblMappingStanrdOffsetZ.Text))));
            }
            else
            {
                if ((CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(CM.STS[mtX].CurrentPosition - CDbl.Is[CDbl.Sp2CenterZeroX])) ||
                     (CMC.Is[CMC.ChuckCenterInterlock] < Math.Abs(CM.STS[mtY].CurrentPosition - CDbl.Is[CDbl.Sp2CenterZeroY])))
                {
                    MessageBox.Show("Setting Input range exceeded !");
                    return;
                }
                double SP2OffsetX = CM.DATA[mtX, CM.pSpindle2Cam_StageCenter].Pos + (CM.STS[mtX].CurrentPosition - (CDbl.Is[CDbl.Sp2CenterZeroX]));
                double SP2OffsetY = CM.DATA[mtY, DataPoint].Pos + (CM.STS[mtY].CurrentPosition - (CDbl.Is[CDbl.Sp2CenterZeroY]));

                CM.OLD = CM.DATA[mtX, CM.pSpindle2Cam_StageCenter];
                CM.DATA[mtX, CM.pSpindle2Cam_StageCenter].Pos = double.Parse(string.Format("{0:0.0000}", (SP2OffsetX)));
                FileWR_.WriteMTData(mtX, CM.pSpindle2Cam_StageCenter);

                CM.OLD = CM.DATA[mtY, DataPoint];
                CM.DATA[mtY, DataPoint].Pos = double.Parse(string.Format("{0:0.0000}", (SP2OffsetY)));
                FileWR_.WriteMTData(mtY, DataPoint);

                FileWR_.WriteMachinePara(iZ2Camera[DICING_.curStage], double.Parse(string.Format("{0:0.0000}", (lblMappingStanrdOffsetZ.Text))));
            }
        }

        private void btnMappingCameraReset_Click(object sender, EventArgs e) { Camera_Position_Reset(); }

        private void Camera_Position_Reset()
        {
            if (VISION_.SelectCamera != (int)eCAM.Mapping) return;

            double dCamStageCenterY = 0;
            double dDicingStageCenterY = 0;
            double dDicingStageCenterX;

            int mtY = rdoSpindel1.Checked == true ? CM.SpindleY1 : CM.SpindleY2;
            double dCamStageCenterX = CM.DATA[CM.StageX[DICING_.curStage], CM.pMappingCam_StageCenter].Pos;

            if (DICING_.curStage == (int)eTable.Stage1)
            { //(X8/TH0)
                dCamStageCenterY = CM.DATA[CM.AlignY, CM.pStage1_Center].Pos;
                dDicingStageCenterY = CM.DATA[mtY, CM.pStage1_Center].Pos;
                if (rdoSpindel1.Checked) dMappingCamSt1Sp1_Standard = CM.STS[CM.AlignZ].CurrentPosition; // Sp1 선택
                else dMappingCamSt1Sp2_Standard = CM.STS[CM.AlignZ].CurrentPosition;
            }
            else if (DICING_.curStage == (int)eTable.Stage2)
            { //(X9/TH1)
                dCamStageCenterY = CM.DATA[CM.AlignY, CM.pStage2_Center].Pos;
                dDicingStageCenterY = CM.DATA[mtY, CM.pStage2_Center].Pos;
                if (rdoSpindel1.Checked) dMappingCamSt2Sp1_Standard = CM.STS[CM.AlignZ].CurrentPosition; // Sp1 선택
                else dMappingCamSt2Sp2_Standard = CM.STS[CM.AlignZ].CurrentPosition;
            }

            if (rdoSpindel1.Checked)
            {
                dDicingStageCenterX = CM.DATA[CM.StageX[DICING_.curStage], CM.pSpindle1Cam_StageCenter].Pos;
                CDbl.Is[CDbl.Sp1CenterZeroX] = CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition + (dDicingStageCenterX - dCamStageCenterX);
                CDbl.Is[CDbl.Sp1CenterZeroY] = CM.STS[CM.AlignY].CurrentPosition + (dDicingStageCenterY - dCamStageCenterY);
            }
            else
            {
                dDicingStageCenterX = CM.DATA[CM.StageX[DICING_.curStage], CM.pSpindle2Cam_StageCenter].Pos;
                CDbl.Is[CDbl.Sp2CenterZeroX] = CM.STS[CM.StageX[DICING_.curStage]].CurrentPosition + (dDicingStageCenterX - dCamStageCenterX);
                CDbl.Is[CDbl.Sp2CenterZeroY] = dDicingStageCenterY - (CM.STS[CM.AlignY].CurrentPosition - dCamStageCenterY);
            }
        }

        private void lblDOOR_OC_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL || DATA_.bMF) return;
            lb = (Label)sender;

            if (lb.Name == "lblSPINDLE_DOOR_OC") {
                if (!CDO.Is[CDO.SPINDLE_DOOR_CLOSE]) {
                    if (!CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] || !CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE]) {
                        CW.Title = DATA_.MCLanguage == (int)eLanguage.Korea ? "스핀들 도어 열려 있습니다 !" : "SPINDLE DOOR IS OPEN ";
                        CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                        return;
                    }
                    LAB_.BitOut(CDO.SPINDLE_DOOR_CLOSE, true); //LOCK
                }
                else {
                    if (!Iverter.GetState((int)eINVERTER.SP1) && !Iverter.GetState((int)eINVERTER.SP2)) {
                        //SAFETY MODE SWITCH 상태 확인 !
                        if (!UTIL_.ChkSafetyModeState()) return;
                        CDO.Is[CDO.SPINDLE_DOOR_CLOSE] = false; //UNLOCK
                    }
                    else MessageBox.Show("NOT STOP STATE SPINDLE !");
                }
            }
            else {
                if (CDO.Is[CDO.FRAME_DOOR_LOCK] == false) {
                    if (!CBASIC.ChkFrameDoor()) {
                        CW.Title = DATA_.MCLanguage == (int)eLanguage.Korea ? "프레임 도어 열려 있습니다 !" : "FRAME DOOR IS OPEN ";
                        CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                        return;
                    }
                    CDO.SetDoorLock();
                }
                else {
                    CDO.ResetDoorLock();
                }
            }
        }

        
        private void btnPreAlignLive_Click(object sender, EventArgs e) { CBit.Is[CBit.FreeAlignLive] = !CBit.Is[CBit.FreeAlignLive]; }

        private void numPreAlignMarkOffsetX_ValueChanged(object sender, EventArgs e)
        {
            VISION_.PreAlignMakrOffset.x = (int)numPreAlignMarkOffsetX.Value;

            int Camnumber = (int)eCAM.PreAlign;
            int Pattern = 0;
            CamProcess.Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
        }

        private void numPreAlignSearchOffsetX_ValueChanged(object sender, EventArgs e)
        {
            VISION_.PreAlignSearchOffset.x = (int)numPreAlignSearchOffsetX.Value;

            int Camnumber = (int)eCAM.PreAlign;
            int Search = 1;
            CamProcess.Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
        }

        private void btnHairLineGrow_MouseDown(object sender, MouseEventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Name == "btnHairLineGrow") HairLineMove(true); //-
            else HairLineMove(false); //+
        }

        private void HairLineMove(bool bUpmove)
        {
            double dPitch = double.Parse(cbHiarLineWidth.Text); //DATA_.IsDOUBLE[D.Sp1HairLineWidth]
            double dRANGE = CMC.Is[CMC.KerfCheckLineLimitRange] <= 0 ? 0.005 : CMC.Is[CMC.KerfCheckLineLimitRange];
            if (bUpmove)
            {
                if (rdoSpindel1.Checked)
                {
                    if (BLADE_.Data[0].Thickness + dRANGE <= CDbl.Is[CDbl.Sp1HairLineWidth]) return;
                    CDbl.Is[CDbl.Sp1HairLineWidth] += dPitch;
                    if (CDbl.Is[CDbl.Sp1HairLineWidth] < 0) CDbl.Is[CDbl.Sp1HairLineWidth] = 0;
                }
                else
                {
                    if (BLADE_.Data[1].Thickness + dRANGE <= CDbl.Is[CDbl.Sp2HairLineWidth]) return;
                    CDbl.Is[CDbl.Sp2HairLineWidth] += dPitch;
                    if (CDbl.Is[CDbl.Sp2HairLineWidth] < 0) CDbl.Is[CDbl.Sp2HairLineWidth] = 0;
                }
                iRetryHairLine1 = true;
            }
            else
            {
                if (rdoSpindel1.Checked)
                {
                    if (BLADE_.Data[0].Thickness - dRANGE >= CDbl.Is[CDbl.Sp1HairLineWidth]) return;
                    CDbl.Is[CDbl.Sp1HairLineWidth] -= dPitch;
                }
                else
                {
                    if (BLADE_.Data[1].Thickness - dRANGE >= CDbl.Is[CDbl.Sp2HairLineWidth]) return;
                    CDbl.Is[CDbl.Sp2HairLineWidth] -= dPitch;
                }
                iRetryHairLine2 = true;
            }
            if (rdoSpindel1.Checked) HairLine_View(CDbl.Is[CDbl.Sp1HairLineWidth]);
            else HairLine_View(CDbl.Is[CDbl.Sp2HairLineWidth]);
        }

        private void btnHairLineGrow_MouseUp(object sender, MouseEventArgs e)
        {
            iRetryHairLine1 = false;
            iRetryHairLine2 = false;
        }

        private void tmrRetry_Tick(object sender, EventArgs e)
        {
            if (iRetryHairLine1) {
                iRetryHairLine1 = false;
                HairLineMove(true);
            }
            if (iRetryHairLine2) {
                iRetryHairLine2 = false;
                HairLineMove(false);
            }
        }

        private void btnLowcameraPointReset1_Click(object sender, EventArgs e) {
            if (SelectCam != (int)eCAM.MappingLow) {
                return;
            } // 맵핑 저배율 선택에서만 적용!
            LowPointX   = DICING_.curStage == (int)eTable.Stage1 ? CM.TableX1 : CM.TableX2;
            dLowPointX  = CM.STS[LowPointX].CurrentPosition;
            dLowPointY  = CM.STS[CM.AlignY].CurrentPosition;
            dLowPointZ  = CM.STS[CM.AlignZ].CurrentPosition;
            btnLowcameraPointInput1.Enabled = true;
        }
        private void btnLowcameraPointInput1_Click(object sender, EventArgs e) {
            if (SelectCam == (int)eCAM.PreAlign || SelectCam == (int)eCAM.Spindle1 || SelectCam == (int)eCAM.Spindle1 || SelectCam == (int)eCAM.MappingLow) { 
                return; 
            } // 맵핑 고배율 선택에서만 적용!
            btn = (Button)sender;
            string sName = "Mapping cam low-high offset pitch";
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? " 값 저장하겠습니까?" : " Save ?";
            string sMSG = sName + sLmsg;
            if (!UTIL_.PrintMassage(sMSG, false, false)) return;
            CurMT(); 
            if (LowPointX != mtCurX) {
                sMSG = DATA_.MCLanguage == (int)eLanguage.Korea ? "맵핑 저배율 리셋 테이블과 현재 테이블이 다릅니다 ! (다시 셋팅 하셔야 합니다.)" : "The current table is not the same as the mapping low cam reset table !! (Resetting !)";
                MessageBox.Show(sMSG);
                return;
            }
            double dHighPointX = CM.STS[mtCurX].CurrentPosition;
            double dHighPointY = CM.STS[CM.AlignY].CurrentPosition;
            double dHighPointZ = CM.STS[CM.AlignZ].CurrentPosition;

            double offsetX = Math.Round(dLowPointX - dHighPointX, 4);
            double offsetY = Math.Round(dLowPointY - dHighPointY, 4);
            double offsetZ = Math.Round(dLowPointZ - dHighPointZ, 4);

            FileWR_.WriteMCPara(CMC.MappingHighLowScaleCamDistanceX, offsetX);
            FileWR_.WriteMCPara(CMC.MappingHighLowScaleCamDistanceY, offsetY);
            FileWR_.WriteMCPara(CMC.MappingHighLowScaleCamDistanceZ, offsetZ);

            ReadPara();
            btnLowcameraPointInput1.Enabled = false;
        }

        private void btnJogMode_Click(object sender, EventArgs e)
        {
            btn = (Button)sender;
            if (btn.TabIndex == (int)eJogMode.Pitch)
                nJogMode = (int)eJogMode.Jog;
            else
                nJogMode = (int)eJogMode.Pitch;

            btnJogMode.TabIndex = nJogMode;
            btnJogMode.Text = nJogMode == (int)eJogMode.Pitch ? "PITCH" : "JOG";
        }

        public void Set_ChartInit()
        {  //차트 초기화 
            cht1DChart.Series.Clear(); //default series를 삭제한다.
            sVisionOK = cht1DChart.Series.Add("OK"); //새로운 series 생성
            cht1DChart.Series["OK"].Color = System.Drawing.Color.Blue;
            sVisionNG = cht1DChart.Series.Add("NG"); //새로운 series 생성
            cht1DChart.Series["NG"].Color = System.Drawing.Color.Red;
            cht1DChart.Series["OK"].IsVisibleInLegend = false;
            cht1DChart.Series["NG"].IsVisibleInLegend = false;
            lstTrace.Items.Clear();
            sVisionOK.ChartType = SeriesChartType.Point; //그래프 모양을 '점'으로 지정
            sVisionNG.ChartType = SeriesChartType.Point; //그래프 모양을 '점'으로 지정
        }

        public void Set_ChartPoint(double XPoint, double YPoint, int Mode)
        { // 차트 포인트 입력  
            if (this.InvokeRequired)
            {
                delEventChart AddData_ = new delEventChart(Set_ChartPoint);
                this.Invoke(AddData_, new object[] { XPoint, YPoint, Mode });
                return;
            }
            lstTrace.Items.Add("Count: " + XPoint.ToString("0") + " Y: " + YPoint.ToString("0.000"));
            lstTrace.SelectedIndex = lstTrace.Items.Count - 1;

            if (Mode == (int)VisionResult.OK) sVisionOK.Points.AddXY(XPoint, YPoint);
            else if (Mode == (int)VisionResult.NG) sVisionNG.Points.AddXY(XPoint, YPoint);
        }

        private void SelectInddexChange(object sender, EventArgs e)
        {
            if (iOldNumStage != cbxSelectStage.SelectedIndex)
            {
                iOldNumStage = cbxSelectStage.SelectedIndex;
                bChangeTeaching = true;
                bVisionView = true;
                //FrmDataView();
            }
            if (iOldNumCam != cbxSelectCAM.SelectedIndex)
            {
                iOldNumCam = cbxSelectCAM.SelectedIndex;
                bChangeTeaching = true;
                bVisionView = true;
                //FrmDataView();
            }
        }

        private void lbl1DPitch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string msg = "";
            Label lbl = (Label)sender;
            if (lbl.Name == "lbl1DPitch") msg = "1D 보정 피치값 ";
            else if (lbl.Name == "lbl1DMarkCount") msg = "1D 보정 회수 ";
            lbl.BackColor = Color.Lime;
            double dPos = double.Parse(lbl.Text);
            UTIL_.OpenKeypad_Label("1D 보정 티칭값-" + msg, ref lbl, true);
            lbl.BackColor = Color.White;
            if (dPos != double.Parse(lbl.Text)) btnMarkSetting_Set.Enabled = true;
        }

        private void lblStartPosTeaching(object sender, MouseEventArgs e)
        {
            string msg = "";
            Label lbl = (Label)sender;
            if (lbl.Name == "lblStartXPos") msg = "X 위치 ";
            else if (lbl.Name == "lblStartYPos") msg = "Y 위치 ";
            else if (lbl.Name == "lblStartZPos") msg = "Z  위치 ";
            else if (lbl.Name == "lblStartThPos") msg = "TH 위치 ";
            lbl.BackColor = Color.Lime;
            double dPos = double.Parse(lbl.Text);
            UTIL_.OpenKeypad_Label("1D 보정 시작위치-" + msg, ref lbl, true);
            lbl.BackColor = Color.White;
            if (dPos != double.Parse(lbl.Text)) btnMarkSetting_Set.Enabled = true;
        }

        private void CalSpeedDoubleClick(object sender, EventArgs e)
        {
            string msg;
            Label lbl = (Label)sender;
            if (lbl.Name == "lCalSpeedX")
            {
                msg = "1D X-AXIS SPEED ";
                DATA_.iMANUAL.int_1 = CMC.CalSpeedX;
            }
            else if (lbl.Name == "lCalSpeedY")
            {
                msg = "1D Y-AXIS SPEED ";
                DATA_.iMANUAL.int_1 = CMC.CalSpeedY;
            }
            else if (lbl.Name == "lCalSpeedZ")
            {
                msg = "1D Z-AXIS SPEED ";
                DATA_.iMANUAL.int_1 = CMC.CalSpeedZ;
            }
            else if (lbl.Name == "lCalFindDelay")
            {
                msg = "1D FIND DELAY ";
                DATA_.iMANUAL.int_1 = CMC.CalFindDelay;
            }
            else return;

            lbl.BackColor = Color.Lime;
            UTIL_.OpenKeypad_Label(msg, ref lbl, true);
            if (DATA_.iMANUAL.int_1 == CMC.CalFindDelay)
            {
                dValue = double.Parse(lbl.Text);
                dValue = Convert.ToInt32(dValue);
            }
            else
            {
                dValue = double.Parse(lbl.Text);
            }
            FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);
            lbl.BackColor = Color.White;

        }

        private void btnMarkSetting_Set_Click(object sender, EventArgs e)
        {
            if (!UTIL_.PrintMassage("MARK SETTING 값 변경 하시겠습니까 ?" + ETC.CrLf + "(SAVE PARAMETER ?)", false, false)) return;
            dValue = double.Parse(lbl1DPitch.Text);
            DATA_.iMANUAL.int_1 = (int)CMC.Cal1DMarkPitch;
            FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);

            dValue = double.Parse(lbl1DMarkCount.Text);
            DATA_.iMANUAL.int_1 = (int)CMC.Cal1DMarkCount;
            FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);
            btnMarkSetting_Set.Enabled = false;
        }

        private void btn1DStartPosition_Get_Click(object sender, EventArgs e)
        {
            string MSG = cbxSelectStage.SelectedIndex == 0 ? "STAGE 1 의" : "STAGE 2 의";
            if (cbxSelectCAM.SelectedIndex == 0) MSG += " MAPPING CAM에 1D 보정 시작 위치 값을 현재 모터 좌표 값으로 가져오시겠습니까 ?";
            else if (cbxSelectCAM.SelectedIndex == 1) MSG += " SPINDLE1 CAM에 1D 보정 시작 위치 값을 현재 모터 좌표 값으로 가져오시겠습니까 ?";
            else MSG += " SPINDLE2 CAM에 1D 보정 시작 위치 값을 현재 모터 좌표 값으로 가져오시겠습니까 ?";

            if (!UTIL_.PrintMassage(MSG + ETC.CrLf + "(READ CURRENT POSTIION ?)", false, false)) return;
            if (cbxSelectStage.SelectedIndex == 0)
            { // 스테이즈 1번 x/th
                lblStartXPos.Text = Convert.ToString(CM.STS[CM.TableX1].CurrentPosition);
                lblStartThPos.Text = Convert.ToString(CM.STS[CM.TableT1].CurrentPosition);
            }
            else
            { // 스테이즈 2번 x/th
                lblStartXPos.Text = Convert.ToString(CM.STS[CM.TableX2].CurrentPosition);
                lblStartThPos.Text = Convert.ToString(CM.STS[CM.TableT2].CurrentPosition);
            }

            if (cbxSelectCAM.SelectedIndex == 0)
            { // mapping cam y/z
                lblStartYPos.Text = Convert.ToString(CM.STS[CM.AlignY].CurrentPosition);
                lblStartZPos.Text = Convert.ToString(CM.STS[CM.AlignZ].CurrentPosition);
            }
            else if (cbxSelectCAM.SelectedIndex == 1)
            { // sp1 y/z
                lblStartYPos.Text = Convert.ToString(CM.STS[CM.SpindleY1].CurrentPosition);
                lblStartZPos.Text = Convert.ToString(CM.STS[CM.SpindleZ1].CurrentPosition);
            }
            else
            { // sp2 y/z
                lblStartYPos.Text = Convert.ToString(CM.STS[CM.SpindleY2].CurrentPosition);
                lblStartZPos.Text = Convert.ToString(CM.STS[CM.SpindleZ2].CurrentPosition);
            }
        }

        private void btn1DStartPosition_Set_Click(object sender, EventArgs e)
        {
            string MSG = cbxSelectStage.SelectedIndex == 0 ? "STAGE 1 의" : "STAGE 2 의";
            if (cbxSelectCAM.SelectedIndex == 0) MSG += " MAPPING CAM에 1D 보정 시작 위치 값을 저장 하시겠습니까 ?";
            else if (cbxSelectCAM.SelectedIndex == 1) MSG += " SPINDLE1 CAM에 1D 보정 시작 위치 값을 저장 하시겠습니까 ?";
            else MSG += " SPINDLE2 CAM에 1D 보정 시작 위치 값을 저장 하시겠습니까 ?";

            if (!UTIL_.PrintMassage(MSG + ETC.CrLf + "(SAVE PARAMETER ?)", false, false)) return;

            int Select1DCam = cbxSelectCAM.SelectedIndex; // 0: mapping cam y/z, 1: spindle1 cam y/z, 2: spindle2 cam y/z
            if (cbxSelectStage.SelectedIndex == 0)
            { // 스테이즈 1번 x/th
                dValue = double.Parse(lblStartXPos.Text);
                DATA_.iMANUAL.int_1 = (int)CMC.Cal1DSt1StartPosX[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);

                dValue = double.Parse(lblStartYPos.Text);
                DATA_.iMANUAL.int_1 = CMC.Cal1DSt1StartPosY[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);

                dValue = double.Parse(lblStartZPos.Text);
                DATA_.iMANUAL.int_1 = CMC.Cal1DSt1StartPosZ[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);

                dValue = double.Parse(lblStartThPos.Text);
                DATA_.iMANUAL.int_1 = CMC.Cal1DSt1StartPosT[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);
            }
            else
            { // 스테이즈 2번 x/th
                dValue = double.Parse(lblStartXPos.Text);
                DATA_.iMANUAL.int_1 = (int)CMC.Cal1DSt2StartPosX[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);

                dValue = double.Parse(lblStartYPos.Text);
                DATA_.iMANUAL.int_1 = CMC.Cal1DSt2StartPosY[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);

                dValue = double.Parse(lblStartZPos.Text);
                DATA_.iMANUAL.int_1 = CMC.Cal1DSt2StartPosZ[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);

                dValue = double.Parse(lblStartThPos.Text);
                DATA_.iMANUAL.int_1 = CMC.Cal1DSt2StartPosT[Select1DCam];
                FileWR_.WriteMachinePara(DATA_.iMANUAL.int_1, dValue);
            }
        }

        private void btn1DAxisStop_Click(object sender, EventArgs e)
        {
            if (!UTIL_.PrintMassage("해당축 1D보정 적용여부를 변경 하시겠습니까 ?" + ETC.CrLf + "(1D Correction Change ?)", false, false)) return;

            int axis = 0;
            if ((i1DState == (int)e1DState.MappingStage1) || (i1DState == (int)e1DState.MappingStage2)) axis = CM.AlignY;
            else if ((i1DState == (int)e1DState.Spindle1Stage1) || (i1DState == (int)e1DState.Spindle1Stage2)) axis = CM.SpindleY1;
            else if ((i1DState == (int)e1DState.Spindle2Stage1) || (i1DState == (int)e1DState.Spindle2Stage2)) axis = CM.SpindleY2;
            LAB_.ResetComprmsation(axis);
        }

        private void sw1DStop_Click(object sender, EventArgs e)
        {
            CBit.Is[CBit.Manual1DStop] = true;
            CBit.Is[CBit.Manual1DFirst] = false;
            CBit.Is[CBit.Manual1DRunning] = false;
        }

        private void swClose_Click(object sender, EventArgs e)
        {
            CBit.Is[CBit.Manual1DFirst] = false;
            CBit.Is[CBit.Manual1DStop] = false;
            CBit.Is[CBit.Manual1DClose] = true;
            CBit.Is[CBit.Manual1DRunning] = false;
            tmr1DCal.Enabled = false;
            OPTION_MANUAL_ALIGN.SelectedIndex = 0;
        }

        private void tmr1DCal_Tick(object sender, EventArgs e)
        {
            if (cbxSelectCAM.SelectedIndex == 0) CalY = CM.AlignY;
            else if (cbxSelectCAM.SelectedIndex == 1) CalY = CM.SpindleY1;
            else if (cbxSelectCAM.SelectedIndex == 2) CalY = CM.SpindleY2;
            lbl_offsetgap.Text = string.Format("{0:0.000}", CM.STS[CalY].CurrentGap);

            if (bVisionView)
            {
                bVisionView = false;
                if (cbxSelectCAM.SelectedIndex == 0) F.Operator.tabCAM.SelectedTab = F.Operator.tabCAM.TabPages[F.Operator.sMappingCamView];
                if (cbxSelectCAM.SelectedIndex == 1) F.Operator.tabCAM.SelectedTab = F.Operator.tabCAM.TabPages[F.Operator.sSpindle1CamView];
                if (cbxSelectCAM.SelectedIndex == 2) F.Operator.tabCAM.SelectedTab = F.Operator.tabCAM.TabPages[F.Operator.sSpindle2CamView];
            }

            if (bChangeTeaching)
            {
                bChangeTeaching = false;
                int Set1DCam = cbxSelectCAM.SelectedIndex; // 0:  mapping cam y/z , 1: spindle1 cam y/z, 2: spindle2 cam y/z
                if (cbxSelectStage.SelectedIndex == 0)
                { //stage 1 x/th
                    lblStartXPos.Text = CMC.Is[CMC.Cal1DSt1StartPosX[Set1DCam]].ToString();
                    lblStartYPos.Text = CMC.Is[CMC.Cal1DSt1StartPosY[Set1DCam]].ToString();
                    lblStartZPos.Text = CMC.Is[CMC.Cal1DSt1StartPosZ[Set1DCam]].ToString();
                    lblStartThPos.Text = CMC.Is[CMC.Cal1DSt1StartPosT[Set1DCam]].ToString();
                }
                else
                { //stage 2 x/th
                    lblStartXPos.Text = CMC.Is[CMC.Cal1DSt2StartPosX[Set1DCam]].ToString();
                    lblStartYPos.Text = CMC.Is[CMC.Cal1DSt2StartPosY[Set1DCam]].ToString();
                    lblStartZPos.Text = CMC.Is[CMC.Cal1DSt2StartPosZ[Set1DCam]].ToString();
                    lblStartThPos.Text = CMC.Is[CMC.Cal1DSt2StartPosT[Set1DCam]].ToString();
                }
            }
            if (cbxSelectCAM.SelectedIndex == 0)
            {
                if (cbxSelectStage.SelectedIndex == 0) i1DState = (int)e1DState.MappingStage1;
                else if (cbxSelectStage.SelectedIndex == 1) i1DState = (int)e1DState.MappingStage2;
            }
            else if (cbxSelectCAM.SelectedIndex == 1)
            {
                if (cbxSelectStage.SelectedIndex == 0) i1DState = (int)e1DState.Spindle1Stage1;
                else if (cbxSelectStage.SelectedIndex == 1) i1DState = (int)e1DState.Spindle1Stage2;
            }
            else if (cbxSelectCAM.SelectedIndex == 2)
            {
                if (cbxSelectStage.SelectedIndex == 0) i1DState = (int)e1DState.Spindle2Stage1;
                else if (cbxSelectStage.SelectedIndex == 1) i1DState = (int)e1DState.Spindle2Stage2;
            }

            if ((i1DState == (int)e1DState.MappingStage1) || (i1DState == (int)e1DState.MappingStage2)) Get1DAxis = CM.AlignY;
            else if ((i1DState == (int)e1DState.Spindle1Stage1) || (i1DState == (int)e1DState.Spindle1Stage2)) Get1DAxis = CM.SpindleY1;
            else if ((i1DState == (int)e1DState.Spindle2Stage1) || (i1DState == (int)e1DState.Spindle2Stage2)) Get1DAxis = CM.SpindleY2;

            SELECT_1D_AXIS.Text = Get1DAxis.ToString();

            if (LAB_.GetComprmsation(Get1DAxis)) btn1DAxisStop.BackColor = Color.Green;  //
            else btn1DAxisStop.BackColor = Color.Red;    //보정값 없는 상태
        }

        private void Save_CurImage(object sender, EventArgs e)
        {
            if (DATA_.bMF) return;
            btn = (Button)sender;
            if (!UTIL_.PrintMassage("현재 이미지 저장 하시겠습니까 ?" + ETC.CrLf + "(Save current image ?)", false, false)) return;
            if (svImage.ShowDialog() == DialogResult.Cancel) return;

            string SavePath = svImage.FileName + ".jpg";
            if (VISION_.GrabImage[VISION_.SelectCamera] != null) {
                UTIL_.DELAY(500);
                try {
                    HOperatorSet.WriteImage(VISION_.GrabImage[VISION_.SelectCamera], "jpg", 0, SavePath);
                }
                catch (Exception EX)
                {
                    LogWR_.SaveLogException("VISION IMAGE SAVE FAIL", EX);
                }
            }
        }

        private void chkUseImageFiltering_CheckedChanged(object sender, EventArgs e)
        {
            int nValue = chkUseImageFiltering.Checked == true ? 1 : 0;
            FileWR_.WriteMCPara(CMC.KerfMeasureFiltering, nValue);
        }

        private void lblKerfCheckPara_Click(object sender, EventArgs e)
        {
            string[] sName = { "KERF MEASURE HEIGHT", "KERF MEASURE WIDTH", "KERF SAMPLING STEP", "KERF MEASURE THRESHOLD", "KERF MEASURE TRANSITION", "KERF CHIPPING TOL MIN", "KERF CHIPPING TOL MAX", "KERF MEASURE SMOOTHING", "KERF MIN/MAX  MEAN PESENT", "KERF MEASURE Z POS" };
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            int iNum = int.Parse(lbl.Tag.ToString());
            UTIL_.OpenKeypad_Label(sName[iNum], ref lbl, false);
            lbl.BackColor = Color.White;
            FileWR_.WriteMDLPara(lbl.TabIndex, double.Parse(lbl.Text));
            FRMOperator_View();
        }

        private void btnKerfCheck_Click(object sender, EventArgs e)
        {
            // MappingCam = 0, Spindle1Cam = 1, Spindle2Cam = 2, PreAlignCam = 3, MappingCamL = 4
            bool kerfResult;
            if (SelectCam == (int)eCAM.Mapping) CHK_MAPPING_KERF_LIGHT.Checked = true;
            C.Mapping.AirBlow(true);
            if (!CHK_MAPPING_KERF_LIGHT.Checked)
            {
                CHK_MAPPING_KERF_LIGHT.Checked = true;
                ChkKerfLighting(CHK_MAPPING_KERF_LIGHT, EventArgs.Empty);
            }
            UTIL_.DELAY(1000);
            VISION_.Data[(int)eCAM.Mapping].Live = false;
            VISION_.Data[(int)eCAM.Mapping].Grab = false;
            kerfResult = CBASIC.KerfResult(SelectCam, cbKerfMeasureMethod.SelectedIndex); //커프 측정 
            VISION_.SelectCamera = (int)eCAM.Mapping;
            C.Cam.Grab_Live(true);

            if (!kerfResult)
            {
                C.Mapping.AirBlow(false);
                CW.View(T.Manual, CW.ManualRunFail, CStr.Is[CStr.KerfErrMessage]);
                return;
            }
            if (chkUseMoveOffset.Checked)
            {
                LAB_.Pitch(mtCurY, 5, (VISION_.Data[SelectCam].kerfCenterOffset * -1));
                UTIL_.DELAY(100);
                kerfResult = CBASIC.KerfResult(SelectCam, (int)CMD.Is[CMD.KerfMeasureMethod]);
            }
            tabCAM.SelectedIndex = 5;
            C.Mapping.AirBlow(false);
            if (!kerfResult)
            {
                CW.View(T.Manual, CW.ManualRunFail, "BTM LINE KERF MEASUREMENT FAIL!" + ETC.NewLine + "Please check the kerf width.");
                return;
            }
            CW.View(T.Manual, CW.ManualRunFail, "CURRENT KERF SIZE : " + VISION_.Data[SelectCam].kerfSize.ToString() + " <" + VISION_.Data[SelectCam].kerfCenterOffset.ToString() + ">");
        }

        private void cbKerfMeasureTransition_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbKerfMeasureTransition.SelectedIndex == 0) CMD.Is[CMD.KerfToleranceMin] = 0;
            else CMD.Is[CMD.KerfToleranceMin] = 1;
            ComboBox cb = (ComboBox)sender;
            FileWR_.WriteMDLPara(cb.TabIndex, int.Parse(cb.SelectedIndex.ToString()));
        }

        private void ChkKerfLighting(object sender, EventArgs e) { OptionData_View(); }

        private void swKERFCHECK_ROI_CLICK(object sender, EventArgs e)
        {
            if (VISION_.Data[(int)eCAM.Mapping].KerfCheck.View) VISION_.Data[(int)eCAM.Mapping].KerfCheck.View = false;
            else VISION_.Data[(int)eCAM.Mapping].KerfCheck.View = true;
        }

        private void cbKerfMeasureMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            int nKerfSelectedIndex;
            if (cbKerfMeasureMethod.SelectedIndex == 0) nKerfSelectedIndex = 0;
            else if (cbKerfMeasureMethod.SelectedIndex == 1) nKerfSelectedIndex = 1;
            else nKerfSelectedIndex = 2;
            FileWR_.WriteMDLPara(CMD.KerfMeasureMethod, nKerfSelectedIndex);
        }

        private void cbKerfMeasurePoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            int nKerfSelectedIndex;
            if (cbKerfMeasurePoint.SelectedIndex == 0) nKerfSelectedIndex = (int)eKERF.Min;
            else if (cbKerfMeasurePoint.SelectedIndex == 1) nKerfSelectedIndex = (int)eKERF.Max;
            else if (cbKerfMeasurePoint.SelectedIndex == 2) nKerfSelectedIndex = (int)eKERF.Mean;
            else if (cbKerfMeasurePoint.SelectedIndex == 3) nKerfSelectedIndex = (int)eKERF.MaxMean;
            else nKerfSelectedIndex = (int)eKERF.MinMean;
            FileWR_.WriteMDLPara(CMD.KerfMeasurePoint, nKerfSelectedIndex);
        }

        private void swCenterOffsetSchRoiAtch0_Click(object sender, EventArgs e)
        {
            VISION_.Data[(int)eCAM.Mapping].CenterOffsetSearch.View = !VISION_.Data[(int)eCAM.Mapping].CenterOffsetSearch.View;
        }
        private void swCenterOffsetMkRoiAtch0_Click(object sender, EventArgs e)
        {
            VISION_.Data[(int)eCAM.Mapping].CenterOffsetPattern.View = !VISION_.Data[(int)eCAM.Mapping].CenterOffsetPattern.View;
        }

        private void btnDressingMode_Click(object sender, EventArgs e)
        {
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "드레싱 모드 실행 하시겠습니까 ?" : "Do you want to run dressing mode?";
            if (!DATA_.bDressingMode)
            {
                if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
            }
            if (DRESSING_.Data.ID == "" || DRESSING_.Data.ID == null)
            {
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "선택된 드레싱 ID가 없습니다." : "No dressing ID selected.";
                MessageBox.Show(sLmsg);
                return;
            }
            //동일한 ID 있는지 확인!
            int nDressingIDList = DRESSING_.CntList;
            int nDressingListCnt = 0;
            bool bDressingID = false;
            for (int n = 0; n < nDressingIDList; n++)
            {
                if (DRESSING_.Data.ID == DRESSING_.List[n].ID)
                {
                    nDressingListCnt = DRESSING_.List[n].Total;
                    bDressingID = true;
                }
            }
            if (!bDressingID)
            {
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "선택된 드레싱 ID가 드레싱 LIST 항목에 없습니다. (드레싱 등록 다시 하셔야 합니다!)" : "The current dressing ID is not in the dressing list. (You have to register dressing  ID again !)";
                MessageBox.Show(sLmsg);
                return;
            }
            if (DRESSING_.Data.Total > nDressingListCnt)
            {
                sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "선택된 드레싱 ID 의 TOATL 입력 값이 잘못 되어있습니다. (드레싱 등록 다시 하셔야 합니다!)" : "The count input of the selected dressing ID is incorrect.. (You have to register dressing  ID again !)";
                MessageBox.Show(sLmsg);
                return;
            }

            CInt.Is[CInt.DressingCurCnt] = 0;
            CInt.Is[CInt.DressingTotalCnt] = 0;
            for (int i = 0; i < DRESSING_.Data.Total; i++)
            {
                CInt.Is[CInt.DressingTotalCnt] += DRESSING_.Data.Count[i];
            }
            DATA_.bDressingMode = !DATA_.bDressingMode;
        }

        private void TEST_Click(object sender, EventArgs e)
        {
            CBASIC.DressingState();
        }

        private void tabCAM_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            if (e.Index == this.tabCAM.SelectedIndex)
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
            string tabName = this.tabCAM.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat(StringFormatFlags.NoClip);
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;
            e.Graphics.FillRectangle(bshBack, e.Bounds);
            Rectangle recTab = e.Bounds;

            recTab = new Rectangle(recTab.X, recTab.Y + 4, recTab.Width, recTab.Height - 4);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);
        }

        private void tbMappingOption_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage tPage = tbMappingOption.TabPages[e.Index];
            Rectangle tRect = tbMappingOption.GetTabRect(e.Index);
            Font fntTab = new Font("Segoe UI", 8, FontStyle.Regular);
            Brush textBrush = tPage.Tag is Brush b ? b : Brushes.Black;

            if (e.Index == tbMappingOption.SelectedIndex)
            {
                Brush bshBack = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.LightSkyBlue, Color.LightGreen, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal);
                e.Graphics.FillRectangle(bshBack, e.Bounds);
            }
            else
            {
                Color backColor = Color.LightGray;
                using (SolidBrush backBrush = new SolidBrush(backColor)) { e.Graphics.FillRectangle(backBrush, tRect); }
            }

            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            e.Graphics.DrawString(
                tPage.Text,
                fntTab,
                textBrush,
                tRect,
                sf
            );
        }

        private void GET_KERF_MEASURE_Z_Click(object sender, EventArgs e)
        {
            string sLmsg = DATA_.MCLanguage == (int)eLanguage.Korea ? "현재 맵핑 카메라 Z축 위치를 커프 측정 위치로 저장 하시겠습니까 ?" : "SAVE CURRENT MAPPING Z AXIS POSTION (KERF MAESURMENT)?";
            if (!UTIL_.PrintMassage(sLmsg, false, false)) return;
            double CPos = CM.STS[CM.AlignZ].CurrentPosition;
            FileWR_.WriteMDLPara(CMD.KerfMeasureZPos[DICING_.curStage], CPos);
        }

        private void KEY_PAD_CLICK(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.BackColor = Color.Lime;
            string sName = lbl.Tag.ToString();
            UTIL_.OpenKeypad_Label(sName, ref lbl, false);
            lbl.BackColor = Color.White;

            if (lbl.Name == "LB_KERF_MEASURE_X_PITCH")
            {
                DICING_.OldSaw = DICING_.Saw[DICING_.curCh];
                DICING_.Saw[DICING_.curCh].KerfLineViewPitch = Convert.ToDouble(LB_KERF_MEASURE_X_PITCH.Text);
                FileWR_.WriteDicingData(DICING_.curCh);
                FileWR_.ReadDicingData();
            }
        }

        private void BTN_INI_IMAGE_Click(object sender, EventArgs e) {
            string strfilepath = PATH_.IMAGE_TEST + "INI\\" + "1.jpg"; //PATH_.IMAGE + "1.jpg";   //   화일 경로 
            FileInfo isfile = new FileInfo(strfilepath);
            if (isfile.Exists == true) {
                HOperatorSet.ReadImage(out VISION_.GrabImage[(int)eCAM.Mapping], strfilepath);
                if (CCAM.NoConnectImage[(int)eCAM.Mapping]) {
                    CCAM.NoConnectImage[(int)eCAM.Mapping] = false;
                    HTuple Imagewidth, Imageheight;
                    HOperatorSet.GetImageSize(VISION_.GrabImage[(int)eCAM.Mapping], out Imagewidth, out Imageheight);
                    VISION_.Data[(int)eCAM.Mapping].ImageWidth = Imagewidth;
                    VISION_.Data[(int)eCAM.Mapping].ImageHeight = Imageheight;
                }
            }
        }
        private void BTN_FIRST_IMAGE_Click(object sender, EventArgs e) {
            int cnt = 0;
            int idx = 0;
            try {
                if (Directory.Exists(PATH_.IMAGE_TEST)) {
                    DirectoryInfo d = new DirectoryInfo(PATH_.IMAGE_TEST);
                    cnt = d.GetFiles().Length;
                }
            }
            catch {; }
            nTestImageFile = new string[cnt];
            DirectoryInfo di = new DirectoryInfo(PATH_.IMAGE_TEST);
            foreach (FileInfo fi in di.GetFiles()) {
                if (fi.Extension.ToLower().CompareTo(".jpg") == 0) {
                    string FileNameOnly = fi.Name.Substring(0, fi.Name.Length - 4);
                    string FullFileName = fi.FullName;
                    nTestImageFile[idx] = FileNameOnly;
                    idx++;
                }
            }
            if (cnt <= 0) {
                nTestImage = false;
                BTN_TEST_IMAGE_BEFORE.Visible = false;
                BTN_TEST_IMAGE_NEXT.Visible = false;
                BTN_TEST_IMAGE_AUTO_FIND.Visible = false;
                nTestFind = false;
                return;
            }
            nTestImageCnt = 0;
            nTestImage = true;
            BTN_TEST_IMAGE_BEFORE.Visible = true;
            BTN_TEST_IMAGE_NEXT.Visible = true;
            BTN_TEST_IMAGE_AUTO_FIND.Visible = true;
            //이미지 호출!
            CCAM.TestImageView(nTestImageFile[nTestImageCnt]);
        }

        private void BTN_TEST_IMAGE_Click(object sender, EventArgs e) {
            if (nTestFind) return;
            btn = (Button)sender;

            if (btn.Name == "BTN_TEST_IMAGE_BEFORE") {
                if (nTestImageCnt <= 0) return;
                nTestImageCnt--;
                CCAM.TestImageView(nTestImageFile[nTestImageCnt]);
            } //-
            if (btn.Name == "BTN_TEST_IMAGE_NEXT") {
                if (nTestImageCnt >= nTestImageFile.Length - 1) return;
                nTestImageCnt++;
                CCAM.TestImageView(nTestImageFile[nTestImageCnt]);
            } //+

            if (btn.Name == "BTN_TEST_IMAGE_AUTO_FIND") {
                nTestFind = true;
                DATA_.iMANUAL.int_1 = iBufferCh;
                RunTestImageFind();
            }
        }
        public void RunTestImageFind()
        {
            UTIL_.RunManual(MN.TestMappingCamTrain, "MAPPING CAM TRAIN TEST");
        }

        private void IniCam_Click(object sender, EventArgs e) { CamProcess.Init(); } // 카메라 최기화

        void SetMappingCamLightController()
        {
            if (tbMappingOption.SelectedTab == tbMappingOption.TabPages["AlignMark"])
            {
                LightingController.SetLight(eCamLight.Mapping_C, (int)nuMappingMkLight0.Value, false, 0);
                iBufferLight[(int)eCamLight.Mapping_C] = (int)nuMappingMkLight0.Value;
                UTIL_.DELAY(18);
                LightingController.SetLight(eCamLight.Mapping_S, (int)nuMappingMkSLight0.Value, false, 0);
                iBufferLight[(int)eCamLight.Mapping_S] = (int)nuMappingMkSLight0.Value;
            }
            else
            {
                LightingController.SetLight(eCamLight.Mapping_C, (int)nuCenterOffsetMkLight0.Value, false, 0);
                iBufferCenterOffsetLight[(int)eCamLight.Mapping_C] = (int)nuCenterOffsetMkLight0.Value;
                UTIL_.DELAY(18);
                LightingController.SetLight(eCamLight.Mapping_S, (int)nuCenterOffsetMkSLight0.Value, false, 0);
                iBufferCenterOffsetLight[(int)eCamLight.Mapping_C] = (int)nuCenterOffsetMkSLight0.Value;
            }
        }
        private void tabCAM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabCAM.SelectedTab == tabCAM.TabPages["MappingCam"])
            {
                SetMappingCamLightController();
            }
        } // 탭 변경 할때마다 확인 하려고!/

        private void tbMappingOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetMappingCamLightController();
            OptionData_View();
        } // 탭 변경 할 떄마다 확인 하려고!

        private void IniPreAlign_Stage2_CheckedChanged(object sender, EventArgs e)
        {
            GetPreAlginOffsetTabIndex();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //double size = 0, ref1_x = 0, ref1_y = 0, ref2_x = 0, ref2_y = 0;
            //DEF.GetStageRef(eTable.Stage1, ref size, ref ref1_x, ref ref1_y, ref ref2_x, ref ref2_y);
            //
            //double meas1_x = -1.193;
            //double meas1_y = -0.464;
            //double meas2_x = 0.398;
            //double meas2_y = -3.181;
            //
            //double p1_x = meas1_x - ref1_x;
            //double p1_y = meas1_y - ref1_y;
            //double p2_x = meas2_x - ref2_x;
            //double p2_y = meas2_y = ref2_y;
            //
            //double c_pos_x = 0;
            //double c_pos_y = CM.DATA[CM.LDPkY, CM.pCenterPreCam].Pos;
            //double p1_pos_x = 0;
            //double p1_pos_y = c_pos_y - (size / 2);
            //double p2_pos_x = 0;
            //double p2_pos_y = c_pos_y + (size / 2);
            //
            //
            //Point2 pos1 = new Point2(p1_pos_x, p1_pos_y);       // 좌상단 검사 위치
            //Point2 pos2 = new Point2(p2_pos_x, p2_pos_y);      // 우상단 검사 위치
            //Point2 meas1 = new Point2(p1_x, p1_y);   // 좌상단 비전 offset
            //Point2 meas2 = new Point2(p2_x, p2_y); // 우상단 비전 offset
            //Point2 ref1 = new Point2(p1_pos_x, p1_pos_y);       // 기준 좌상단
            //Point2 ref2 = new Point2(p2_pos_x, p2_pos_y);      // 기준 우상단
            //Point2 center = new Point2(c_pos_x, c_pos_y);  // 피커 회전 중심
            //
            //ComputeCorrection(meas1, meas2, pos1, pos2, ref1, ref2, center);

        }
        /// <summary>
        /// 2포인트 비전 기반 X,Y,T 보정 계산 (피커 기준)
        /// </summary>
        /// <param name="meas1">좌상단 비전 측정값 (FOV 중심 대비 offset)</param>
        /// <param name="meas2">우상단 비전 측정값 (FOV 중심 대비 offset)</param>
        /// <param name="pos1">좌상단 검사 위치 (피커 이동 위치)</param>
        /// <param name="pos2">우상단 검사 위치 (피커 이동 위치)</param>
        /// <param name="ref1">기준 좌상단 위치</param>
        /// <param name="ref2">기준 우상단 위치</param>
        /// <param name="center">피커 회전 중심</param>
        public static void ComputeCorrection(Point2 meas1, Point2 meas2,
                                             Point2 pos1, Point2 pos2,
                                             Point2 ref1, Point2 ref2,
                                             Point2 center)
        {
            // 1️⃣ 측정 포인트를 전역좌표계로 변환 (검사위치 + 측정 오차)
            Point2 p1 = new Point2(pos1.X + meas1.X, pos1.Y + meas1.Y);
            Point2 p2 = new Point2(pos2.X + meas2.X, pos2.Y + meas2.Y);

            // 2️⃣ 각도 계산
            double thetaMeas = Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);
            double thetaRef = Math.Atan2(ref2.Y - ref1.Y, ref2.X - ref1.X);
            double dT = (thetaRef - thetaMeas) * 180.0 / Math.PI;  // deg

            // 3️⃣ 중심점 계산
            Point2 cMeas = new Point2((p1.X + p2.X) / 2.0, (p1.Y + p2.Y) / 2.0);
            Point2 cRef = new Point2((ref1.X + ref2.X) / 2.0, (ref1.Y + ref2.Y) / 2.0);

            // 4️⃣ 회전 중심 기준 상대 좌표
            double relX = cMeas.X - center.X;
            double relY = cMeas.Y - center.Y;

            // 5️⃣ 회전 보정 (회전 후 중심 위치)
            double rad = -dT * Math.PI / 180.0;   // 반시계(-), 시계(+) 규칙 적용
            double cosT = Math.Cos(rad);
            double sinT = Math.Sin(rad);

            double rotX = center.X + (cosT * relX - sinT * relY);
            double rotY = center.Y + (sinT * relX + cosT * relY);

            // 6️⃣ 이동 보정
            double dX = cRef.X - rotX;
            double dY = cRef.Y - rotY;

            //Debug.Print($"보정값 => ΔX = {dX:F3} mm, ΔY = {dY:F3} mm, ΔT = {dT:F3} deg");
            LogWR_.DebugPrint($"보정값 => ΔX = {dX:F3} mm, ΔY = {dY:F3} mm, ΔT = {dT:F3} deg");
        }

        private void CBXMappingLMarkInspectionMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cbx = sender as ComboBox;
            iBufferMarkInspectionMode = Cbx.SelectedIndex;
        }

        private void btn2DCalibration_Click(object sender, EventArgs e) {
            Form frm = F.Calibration2D;
            if (frm == null || frm.IsDisposed) {
                frm = new FrmCalibration2D();
            }

            frm.Show();
            frm.BringToFront();
        }

        private void BTN_AIEngine_Grab_Click(object sender, EventArgs e) {
            int icamera = VISION_.SelectCamera;
            if (icamera != (int)eCAM.Mapping) return;
            
            //라이브 off
            C.Cam.Grab_Live(false);
            //grab 
            C.Cam.Get_image(icamera);
            //aiengine
            AIEngine.SaveInputImage(icamera, DICING_.curCh);
        }

        private void CBX_UseAI_CheckedChanged(object sender, EventArgs e)
        {
            // TEST  
            //if (CBX_UseAI.Checked) CMC.Is[CMC.UseAI] = (int)eUSE.Use;
            //else CMC.Is[CMC.UseAI] = (int)eUSE.NotUse;
            //
            //int ch = iBufferCh;
            //TrainImageLoad(ch);
        }

        private void lbAiEngineCenterMove_DoubleClick(object sender, EventArgs e) => CBit.Is[CBit.AiMarkPitchMove] = false;
    }
}