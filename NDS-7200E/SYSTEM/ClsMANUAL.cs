using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.SEQ;
using NDS_7200E.VISION;
using Object;
using System;
using System.Diagnostics;
using System.Drawing;

namespace NDS_7200E.SYSTEM
{
    public class MN
    {
        #region >> ETC
        public const int Lamp = 30;
        public const int SpindleDoorLU = 31;   //스핀들 도어 락/언락
        public const int ComOpenInverter1 = 32;
        public const int ComOpenInverter2 = 33;
        public const int DataReadingInverter1 = 34;
        public const int DataReadingInverter2 = 35;
        public const int ManualAxisMove = 36;
        #endregion

        #region >> LOADER/UNLOADER STACKER
        public const int LDStackerReady = 100;
        public const int LDStackerSheetChecking = 101;
        public const int LDStackerSheetLoading = 102;
        public const int LDStackerRunSheetLoading = 103;

        public const int ULDStackerReady = 150;
        public const int ULDStackerSheetChecking = 151;
        public const int ULDStackerSheetUnloading = 152;
        public const int ULDStackerRunSheetUnloading = 153;
        #endregion

        #region >> LOADER/UNLOADER PICKER
        public const int LDPkrZReady = 200;
        public const int LDPkrZDown = 201;
        public const int LDPkrStackerPic = 202;
        public const int LDPkrPreeAlign = 203;
        public const int LDPkrStage1Plc = 204;
        public const int LDPkrStage2Plc = 205;
        public const int LDPkr2eaCheck = 206;
        public const int LDPkrPickUpTest = 207;
        public const int PreAlignTest = 208;
        public const int LDPkrPreAlignTrainPos = 209;
        public const int LDPkrPickUpAndStagePlace = 210;

        public const int ULDPkrZReady = 250;
        public const int ULDPkrZDown = 251;
        public const int ULDPkrStage1Pic = 252;
        public const int ULDPkrStage2Pic = 253;
        public const int ULDPkrSpinnerPicPlc = 254;
        public const int ULDPkrStackerPlc = 255;
        public const int ULDPkrStagePickUpAndPlace = 256;
        public const int ULDPkrPickUpAndULDPlace = 257;

        public const int ULDPkrMagneticUD = 258;

        #endregion

        #region >> STAGE/SPINDLE
        public const int SpindleCamShutterFB = 300;
        public const int SpindleNCSCover = 301;
        public const int SpindleWheelCover = 302;
        public const int Spindle1WheelCover = 303;
        public const int Spindle2WheelCover = 304;

        public const int Stage1_Vac = 305;
        public const int Stage2_Vac = 306;
        public const int Stage1_Blow = 307;
        public const int Stage2_Blow = 308;

        public const int StageChuckAverage = 309;

        public const int StageLoadingUnloadngPos = 350;
        public const int MappingCamStageCenterPos = 351;
        public const int Spindle1CamStageCenterPos = 352;
        public const int Spindle2CamStageCenterPos = 353;

        public const int Stage0DegChckContackStartPos = 354;
        public const int Stage90DegChckContackStartPos = 355;
        public const int SlipSensorContactStartPos = 356;

        public const int SpindleReadyPos = 357;
        public const int SpindleNonContackStartPos = 358;
        public const int ContackSpindleZReady = 359;

        public const int AutoMeasure_LaserZeroPos = 360;
        #endregion

        #region >> MAPPING
        public const int MappingCamAirBlow = 400;
        
        public const int MappingCamShower = 402;
        public const int MappingCamDoorOpen = 403;

        public const int MoveMarkPosition = 450;
        public const int MoveStageCenter = 451;
        public const int MoveMappingCamView = 452;
        public const int MoveMappingCamCheckPoint = 453;
        public const int MappingZAixsReady = 454;
        #endregion

        #region >> CLEANER
        public const int SpinnerTableUD = 500;
        public const int SpinnerTableVac = 501;
        public const int SpinnerTableBlow = 502;
        public const int SpinnerRady = 503;
        public const int NozzleReady = 504;
        public const int NozzleSpinnerCenter = 505;
        public const int CleaningRun = 506;
        public const int CleanerStageCleanRun = 507;
        public const int ULDPkBrush     = 508;
        #endregion >> CLEANER

        public const int StageCenter = 904;
        public const int CamZFocus = 905;
        public const int CamZAutoFocus = 906;
        public const int AlignMarkCenter = 908;
        public const int VisionFind = 909;
        public const int MoveAlingPoint = 1000;
        public const int RunAngleAlign = 1001;
        public const int Run1DCal = 1002;
        public const int RunNonContack = 1003;
        public const int RunChuckContack = 1004;
        public const int RunChuckNonContack = 1005;
        public const int HairLineCutting = 1006;

        public const int RunCheckOverCut = 1008;
        public const int RunChuckCleanning = 1009;
        public const int MappingCamCuttingAlign = 1010;
        public const int RunSawing = 1011;

        public const int SpindleComPortTest = 1013; // 스핀들 통신 테스트 ??  hk.park 어디서 동작 하는지 확인 필요 ??
        public const int Sheet2eaCheckAutoSetting = 1014;
        public const int StageChuckCleanning = 1015;
        public const int RunBarCleanning = 1016;
        public const int RunRepeatNonContact = 1017;
        public const int RunULDPkBarCleaning = 1018;

        public const int SheetPickUpPreAlignPlace = 1019;

        public const int MappingCamMarkView = 1025;
        public const int SpindleCamMarkView = 1026;

        public const int SpindleCamLineView = 1029;

        public const int MappingCamCuttingLineView = 1035;

        public const int RunLaser0PointPos      = 1036;
        public const int RunWarpageSensorCenter = 1037;

        public const int RunWarpageSensorCenter1 = 1039;
        public const int CurMappingCamCuttingLine = 1040;
        public const int CurSp1CamCuttingLine = 1041;
        public const int CurSp2CamCuttingLine = 1042;
        public const int AutoCamCal = 1043;
        public const int ManualKerfMeasurement = 1044;

        public const int TestMappingCamTrain = 1100;

    }

    public class CMANUAL : DATA_
    {
        readonly int th = T.Manual;
        private Stopwatch tStampManual;
        private Stopwatch tStampManualOption;

        public void Run()
        {
            bMF = false;
            while (true)
            {
                UTIL_.DELAY(100);
                if (gExit) return;
                if (eMCStatus == eMachineStatus.DRY || eMCStatus == eMachineStatus.AUTO || !bMF) continue;
                if (bMAINT)
                {
                    bMF = false;
                    continue;
                }
                if (!mDOOR_SKIP)
                {
                    bool DoorUnlock = false;
                    for (int i = 0; i < CDO.DOOR.Length; i++)
                    {
                        if (!CDO.Is[CDO.DOOR[i]]) DoorUnlock = true;
                    }
                    if (DoorUnlock)
                    {
                        CDO.SetDoorLock();
                        UTIL_.DELAY(100);
                    }
                }

                if (!UTIL_.ChkDoor() || !UTIL_.ChkSpindleDoor())
                {
                    CW.View(T.Manual, CW.ChkDoor, true, false, CW.Title);
                    TOWER.Send_WARNING(CW.Title);
                    if (iMANUAL.Num == 0)
                    {
                        CDI.Is[CDI.VtStop] = true;
                        UTIL_.DELAY(100);
                        CBit.Is[CBit.InitFail] = true;
                    }
                    CDO.ResetDoorLock();
                    bMF = false;
                    continue;
                }

                LogWR_.SaveLogManual(iMANUAL.Num.ToString() + " = " + iMANUAL.Label, "MANUAL-RUN");
                dRunRate = CMC.Is[CMC.ManualRunRate];
                TOWER.Send_IDLE();
                switch (iMANUAL.Num)
                {
                    #region HOME
                    case 0: // ALL HOME
                        CM.IniStstusCmd();
                        CBit.Is[CBit.MCError] = false;
                        DEF.AddMessage(th, "INITIALIZE START !");
                        if (bBD) {
                            LAB_.AllSvOn();
                            for (int i = 0; i < CM.Cnt; i++) {
                                CM.STS[i].SimulationPos = 0.00;
                                CM.STS[i].bHomeComplete = true;
                            }
                            bAllHomeComplete = true;
                            for (int i = 0; i < THREAD; i++) {
                                UseThread[i] = true;
                            }
                            if (!GoMotorReadyPosition()) {
                                CBit.Is[CBit.InitFail] = true;
                                break;
                            }
                            CBit.Ini();  //BIT 메모리중 시퀀스에 관련된 부분 CLEAR 
                            UTIL_.DELAY(77);
                            CBASIC.ResetSawingCount();
                            CBit.Is[CBit.FirstAutoRun] = true;
                            CBit.Is[CBit.FirstStart] = true;
                            LogWR_.Reset_ProcessStage();
                            bInitialComplete = true;
                            break;
                        }
                        Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Standard, ref BLADE_.dSetRpm[0]);
                        Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Standard, ref BLADE_.dSetRpm[1]);
                        ChkWater();

                        DEF.AddMessage(th, "CHECK INITIAL SENSOR !");
                        if (!ChkInitialSensor()) {
                            CW.View(th, CW.ProductRemove);
                            TOWER.Send_WARNING(CW.ConfirmUser[CW.ProductRemove].msg);
                            CBit.Is[CBit.InitFail] = true;
                            break;
                        }
                        CBit.Is[CBit.JogMove] = false;
                        DEF.AddMessage(th, "MACHINE INITIALIZE !");
                        if (!MachineInitialize()) {
                            CBit.Is[CBit.InitFail] = true;
                            break;
                        }
                        DEF.AddMessage(th, "SET 1D DATA !");
                        LAB_.Servo(CM.AlignY, 0);
                        LAB_.Servo(CM.SpindleY1, 0);
                        LAB_.Servo(CM.SpindleY2, 0);
                        UTIL_.DELAY(100);
                        int[] iMt = { CM.AlignY, CM.SpindleY1, CM.SpindleY2 };
                        for (int i = 0; i < iMt.Length; i++) {
                            LogWR_.Load1DData(iMt[i]); //1D 보정 데이터 적용 
                            UTIL_.DELAY(7);
                        }
                        LAB_.AllSvOn();
                        UTIL_.DELAY(100);

                        if (CMC.Is[CMC.ManualRunRate] > 90) CMC.Is[CMC.ManualRunRate] = 80;
                        DEF.AddMessage(th, "MOTION RADY POSITION");
                        if (!GoMotorReadyPosition()) {
                            CBit.Is[CBit.InitFail] = true;
                            break;
                        }
                        DEF.AddMessage(th, "SET SPINDLE");
                        CDO.Is[CDO.SPINDLE1_LOCK_AIR] = false;
                        CDO.Is[CDO.SPINDLE2_LOCK_AIR] = false;
                        UTIL_.DELAY(100);
                        Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Standard, ref BLADE_.dSetRpm[0]);
                        Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Standard, ref BLADE_.dSetRpm[1]);

                        CBit.Ini();  //BIT 메모리중 시퀀스에 관련된 부분 CLEAR 
                        CBASIC.ResetSawingCount();
                        CBit.Is[CBit.FirstAutoRun] = true;
                        CBit.Is[CBit.FirstStart] = true;
                        DICING_.IniAutoDownPitch();
                        LogWR_.Reset_ProcessStage();
                        DEF.AddMessage(th, "INITIALIZE SUCCESS !");
                        bInitialComplete = true;
                        break;
                    #endregion

                    #region "SYSTEM FUNCTION's [10 ~ 99]"
                    case MN.Lamp:
                        CBASIC.MachineLamp(!CDO.Is[CDO.MACHINE_TOP_LAMP]);
                        break;

                    case MN.SpindleDoorLU:
                        if (CDO.Is[CDO.SPINDLE_DOOR_CLOSE])
                        {
                            if ((Iverter.GetBusy((int)eINVERTER.SP1)) || (Iverter.GetBusy((int)eINVERTER.SP2))) break;
                            CDO.ResetSpindleDoorLock();
                        }
                        else
                        {
                            CDO.SetSpindleDoorLock();
                            UTIL_.DELAY(500);
                            if (!UTIL_.ChkSpindleDoor()) CDO.ResetSpindleDoorLock();
                        }
                        break;

                    case MN.ComOpenInverter1:
                        if (!Iverter.m_IsOpen[(int)eINVERTER.SP1]) Iverter.SetCommSpindle1();
                        else Iverter.SetComSpinlde_Close(eINVERTER.SP1);
                        break;
                    case MN.ComOpenInverter2:
                        if (!Iverter.m_IsOpen[(int)eINVERTER.SP2]) Iverter.SetCommSpindle2();
                        else Iverter.SetComSpinlde_Close(eINVERTER.SP2);
                        break;

                    case MN.DataReadingInverter1:
                        if (Iverter.m_IsOpen[(int)eINVERTER.SP1]) Iverter.Send((int)eINVERTER.SP1);
                        break;
                    case MN.DataReadingInverter2:
                        if (Iverter.m_IsOpen[(int)eINVERTER.SP2]) Iverter.Send((int)eINVERTER.SP2);
                        break;

                    case MN.ManualAxisMove:
                        if (iMANUAL.bool_1) {
                            LAB_.ManualPitch(iMANUAL.int_1, iMANUAL.double_1, iMANUAL.double_2);
                        }
                        else {
                            LAB_.ManualJog(iMANUAL.int_1, iMANUAL.double_1, iMANUAL.double_2);
                        }
                        break;
                    #endregion "SYSTEM FUNCTION's [10 ~ 99]"

                    #region "로더 스태커 [100~149]"
                    case MN.LDStackerReady:
                        if (!C.LDStacker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDStackerZReadyPos")) break;
                        break;
                    case MN.LDStackerSheetChecking:
                        C.LDStacker.SheetLoadingChecking(T.Manual, "MANUAL LOADER SHEET CHECK DOWN");
                        break;
                    case MN.LDStackerSheetLoading:
                        C.LDStacker.SheetLoadingTop(T.Manual, "MANUAL LOADER STACKER SHEET LOADING");
                        break;

                    case MN.LDStackerRunSheetLoading: //쉬트 로딩 1 CYCLE RUN
                        if (0 != C.LDStacker.ChkBar("STACKER SHEET CHECKING")) break;
                        C.LDStacker.PrepareFilm("쉬트 공급");
                        break;
                    #endregion "로더 스태커 [100~149]"

                    #region "언로더 스태커 [150 ~ 199]"
                    case MN.ULDStackerReady:
                        C.ULDStacker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDStackerReadyPos");
                        break;
                    case MN.ULDStackerSheetChecking:
                        C.ULDStacker.SheetChecking(th, "[MANUAL] 언로더 스태커 쉬트 유무 확인 위치로 이송");
                        break;
                    case MN.ULDStackerSheetUnloading:
                        iMANUAL.int_1 = C.ULDStacker.SheetTop(th, "언로더 스태커 쉬트 배출 위치로 이송");
                        if (iMANUAL.int_1 == 0)
                        {
                            C.ULDStacker.SheetUnloading(th, "언로더 쉬트 살짝 다운");
                        }
                        break;

                    case MN.ULDStackerRunSheetUnloading: // 언로더 쉬트 언로딩 1 CYCLE RUN
                        C.ULDStacker.PrepareSheet("[MANUAL] ULD STACKER SHEET PLACE READY");
                        break;
                    #endregion "언로더 스태커 [150 ~ 199]"

                    #region "피커 [200 ~ 299]"
                    case MN.LDPkrZReady:
                        C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos");
                        break;
                    case MN.LDPkrZDown:
                        if (CM.DATA[CM.LDPkY, CM.pPic_LD].bPOS) C.LDPicker.MoveZ(th, CM.pPic_LD, "", "Manual_MoveLDPkrZLDStackerPicUpPos");
                        else if (CM.DATA[CM.LDPkY, CM.pCenterPreCam].bPOS) C.LDPicker.MoveZ(th, CM.pCenterPreCam, "", "Manual_MoveLDPkrZPreAlignCenterPos");
                        else if (CM.DATA[CM.LDPkY, CM.pPlc_Stage1].bPOS) C.LDPicker.MoveZ(th, CM.pPlc_Stage1, "", "Manual_MoveLDPkrZStage1PlacePos");
                        else if (CM.DATA[CM.LDPkY, CM.pPlc_Stage2].bPOS) C.LDPicker.MoveZ(th, CM.pPlc_Stage2, "", "Manual_MoveLDPkrZStage2PlacePos");
                        else if (CM.DATA[CM.LDPkY, CM.pSheetCheck].bPOS) C.LDPicker.MoveZ(th, CM.pSheetCheck, "", "Manual_MoveLDPkrZSheet2eaCheckPos");
                        break;

                    case MN.LDPkrStackerPic:
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.MoveY(th, CM.pPic_LD, "", "Manual_MoveLDPkrYLDStackerPicUpPos")) break;
                        break;

                    case MN.LDPkrPreeAlign:
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.MoveY(th, CM.pCenterPreCam, "", "Manual_MoveLDPkrYPreAlignPos")) break;
                        break;

                    case MN.LDPkrStage1Plc:
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.MoveY(th, CM.pPlc_Stage1, "", "Manual_MoveLDPkrYStage1PlacePos")) break;
                        break;

                    case MN.LDPkrStage2Plc:
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.MoveY(th, CM.pPlc_Stage2, "", "Manual_MoveLDPkrYStage2PlacePos")) break;
                        break;

                    case MN.LDPkr2eaCheck:
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        C.LDPicker.MoveY(th, CM.pSheetCheck, "", "Manual_MoveLDPkrYSheet2eaCheckPos");
                        break;

                    case MN.ULDPkrZReady:
                        C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos");
                        break;
                    case MN.ULDPkrZDown:
                        if (CM.DATA[CM.ULDPkY, CM.pPic_Stage1].bPOS) C.ULDPicker.MoveZ(th, CM.pPic_Stage1, "", "Manual_MoveULDPkrZStage1PlacePos");
                        else if (CM.DATA[CM.ULDPkY, CM.pPic_Stage2].bPOS) C.ULDPicker.MoveZ(th, CM.pPic_Stage2, "", "Manual_MoveULDPkrZStage2PlacePos");
                        else if (CM.DATA[CM.ULDPkY, CM.pPicPlc_Cleaner].bPOS) C.ULDPicker.MoveZ(th, CM.pPicPlc_Cleaner, "", "Manual_MoveULDPkrZCleanerTablePicAndPlacePos");
                        else if (CM.DATA[CM.ULDPkY, CM.pPlc_ULD].bPOS) C.ULDPicker.MoveZ(th, CM.pPlc_ULD, "", "Manul_MoveULDPkrZULDStackerSheetPlacePos");
                        break;

                    case MN.ULDPkrStage1Pic:
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (!C.ULDPicker.MoveY(th, CM.pPic_Stage1, "", "Manual_MoveULDPkrYStage1PicUpPos")) break;
                        break;

                    case MN.ULDPkrStage2Pic:
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (!C.ULDPicker.MoveY(th, CM.pPic_Stage2, "", "Manual_MoveULDPkrYStage2PicUpPos")) break;
                        break;

                    case MN.ULDPkrSpinnerPicPlc:
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (!C.ULDPicker.MoveY(th, CM.pPicPlc_Cleaner, "", "Manual_MoveULDPkrYCleanerTableSheetPicAndPlacePos")) break;
                        break;

                    case MN.ULDPkrStackerPlc:
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (!C.ULDPicker.MoveY(th, CM.pPlc_ULD, "", "Manual_MoveULDPkrYULDStackerSheetPlacePos")) break;
                        break;

                    case MN.ULDPkrMagneticUD:
                        if (CDO.Is[CDO.ULDPkrUp] || CDI.Is[CDI.ULDPkrUp])
                            C.ULDPicker.MagneticDn(th, "Manual_ULDPkrMagneticDown");
                        else
                            C.ULDPicker.MagneticUp(th, "Manual_ULDPkrMagneticUp");
                        break;

                    //CYCLE RUN >> CLASS에서 호출로 수정 예정
                    case MN.LDPkrPickUpTest: // 로더 피커 로딩 스태커 픽업 CYCLE RUN
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (CDI.Is[CDI.LDPicker_Material_Chk1])
                        {
                            break;
                        }
                        C.LDPicker.Vac(false);
                        if (!C.LDPicker.MoveY(th, CM.pPic_LD, "", "Manual_MoveLDPkrYLDStackerPicUpPos")) break;
                        if (CDI.Is[CDI.LDStecker_Top])
                        {//로더 스태커 쉬트 투입 위치에 있나 확인
                            if (!C.LDPicker.MoveZ(th, CM.pPic_LD, "", "Manual_MoveLDPkrZLDStackerPicUpPos")) break;
                            C.LDPicker.Vac(true);
                            C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos");
                        }
                        else
                        { //로더 스태커 쉬트 없음. 
                            CW.View(T.Manual, CW.ManualRunFail, "LOADER STACKER BAR NOT SUPPLY!" + ETC.NewLine + "로더 스태커 쉬트 공급 되어 있지 않습니다.");
                        }
                        break;

                    case MN.PreAlignTest: //프리 얼라인 테스트
                        CStr.Is[CStr.ManualCycleRunMeesge] = MCLanguage == (int)eLanguage.Korea ? "로더 쉬트 프리 얼라인 테스트 시작 !" : "LOADER SHEET PRE-ALIGN TEST START !";
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!CDI.Is[CDI.LDPicker_Material_Chk1] && !bBD)
                        {
                            CW.Title = "로더 피커 소재 없음!";
                            CW.View(T.Manual, CW.ManualRunFail, "LOADER PICKER NOT SEARCH BAR!" + ETC.NewLine + "로더 피커 소재 없음.");
                            break;
                        }

                        iMANUAL.bRESULT = C.LDPicker.PreAlign("[TEST] SHEET PRE-ALIGN");
                        if (iMANUAL.bRESULT && CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use)
                        {
                            if (iMANUAL.int_1 == (int)eTable.Stage1)
                            {
                                //C.LDPicker.GetAlignOffset(eTable.Stage1);
                                C.LDPicker.GetAlignOffset_2(eTable.Stage1);
                            }
                            else
                            {
                                //C.LDPicker.GetAlignOffset(eTable.Stage2);
                                C.LDPicker.GetAlignOffset_2(eTable.Stage2);
                            }
                        }


                        if (iMANUAL.bRESULT)
                            CStr.Is[CStr.ManualCycleRunMeesge] = MCLanguage == (int)eLanguage.Korea ? "로더 쉬트 프리 얼라인 테스트 완료 !" : "LOADER SHEET PRE-ALIGN TEST COMPLETED !";
                        else
                            CStr.Is[CStr.ManualCycleRunMeesge] = MCLanguage == (int)eLanguage.Korea ? "로더 쉬트 프리 얼라인 테스트 실패 !" : "LOADER SHEET PRE-ALIGN TEST FAILED !";
                        break;

                    case MN.LDPkrPreAlignTrainPos:
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!CDI.Is[CDI.LDPicker_Material_Chk1])
                        {
                            CW.View(T.Manual, CW.ManualRunFail, "LOADER STACKER BAR NOT SUPPLY!" + ETC.NewLine + "로더 스태커 쉬트 공급 되어 있지 않습니다.");
                            break;
                        }
                        if (iMANUAL.strSelect == "first") iMANUAL.cmd = "offset=-" + (CDbl.Is[CDbl.ProductSizeX] / 2).ToString();
                        else iMANUAL.cmd = "offset=" + (CDbl.Is[CDbl.ProductSizeX] / 2).ToString();
                        C.LDPicker.MoveXZ(th, CM.pCenterPreCam, iMANUAL.cmd, "Manual_MoveLDPkrXZPreAlignPos");
                        break;

                    case MN.LDPkrPickUpAndStagePlace: //로더 스태커에서 
                        CStr.Is[CStr.ManualCycleRunMeesge] = "LOADER STACKER SHEET PICK-UP !";
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (CDI.Is[CDI.LDPicker_Material_Chk1]) {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "LOADER PICKER SHEET CHECK !";
                            C.LDPicker.Vac(true);
                            goto LDStackerPass;
                        }
                        C.LDPicker.Vac(false);
                        if (!WRAP_.Input(CDI.LDStecker_Top)) {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "로더 스태커에 쉬트 없음 로딩 스태커 쉬트 투입 !";
                            if (0 != C.LDStacker.ChkBar("STACKER SHEET CHECKING")) {
                                CStr.Is[CStr.ManualCycleRunMeesge] = "로딩 스태커 쉬트 유무 확인 실패!";
                                break;
                            }
                            if (0 != C.LDStacker.PrepareFilm("쉬트 공급")) {
                                CStr.Is[CStr.ManualCycleRunMeesge] = "로딩 스태커 쉬트 투입 실패!";
                                break;
                            }
                        }
                        if (!C.LDPicker.MoveY(th, CM.pPic_LD, "", "Manual_MoveLDPkrYLDStackerPicUpPos")) break;
                        if (!C.LDPicker.MoveZ(th, CM.pPic_LD, "", "Manual_MoveLDPkrZLDStackerPicUpPos")) break;
                        C.LDPicker.Vac(true);
                        if (!C.LDPicker.MoveZ(th, CM.pPic_LD, "offset=-10", "MoveLDPkrZUpPos")) break;
                        if (!CDI.Is[CDI.LDPicker_Material_Chk1]) {
                            double LDStackerZ = CM.STS[CM.LDStacker].CurrentPosition;
                            if (!C.LDStacker.MoveZ(th, LDStackerZ, 0.5, "LDStacker current position add 0.5 pitch")) break;
                            if (!C.LDPicker.MoveZ(th, CM.pPic_LD, "", "Manual_MoveLDPkrZLDStackerPicUpPos")) break;
                            C.LDPicker.Vac(true);
                        } // 감지 못했으면 
                        if (CMC.Is[CMC.LDPkrPicBarUpDownCount] > 0) {
                            if (CDI.Is[CDI.LDPicker_Material_Chk1]) {
                                double dDnPos = CM.DATA[CM.LDPkZ, CM.pPic_LD].Pos - 10;
                                double dUpPos = CM.DATA[CM.LDPkZ, CM.pPic_LD].Pos - 20;
                                double dSpeed = CMC.Is[CMC.LDPkrPicBarUpDownSpeed] > 10 ? CMC.Is[CMC.LDPkrPicBarUpDownSpeed] : 10;
                                if (dUpPos > CM.DATA[CM.LDPkZ, CM.pPic_LD].Pos) dUpPos = CM.DATA[CM.LDPkZ, CM.pPic_LD].Pos;
                                CM.DATA[CM.LDPkZ, CM.pCAL_].Pos = dDnPos;
                                CM.DATA[CM.LDPkZ, CM.pCAL_].Spd = dSpeed;
                                CM.DATA[CM.LDPkZ, CM.pCAL_].Acc = dSpeed * 10;
                                CM.DATA[CM.LDPkZ, CM.pCAL_].Dec = dSpeed * 10;
                                CM.DATA[CM.LDPkZ, CM.pCAL_].MoveTime = 10000;
                                for (int n = 0; n < (int)CMC.Is[CMC.LDPkrPicBarUpDownCount]; n++) {
                                    CM.DATA[CM.LDPkZ, CM.pCAL_].Pos = dDnPos;
                                    if (!C.LDPicker.MoveZ(th, CM.pCAL_, "", "BarChecking Down")) break;
                                    CM.DATA[CM.LDPkZ, CM.pCAL_].Pos = dUpPos;
                                    if (!C.LDPicker.MoveZ(th, CM.pCAL_, "", "BarChecking Up")) break;
                                }
                            }
                        } // 2매 이상 픽업 해서 털기 추가함.
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        UTIL_.DELAY((int)CMC.Is[CMC.LDPickPicUpDelay]);
                    LDStackerPass:
                        if (!CDI.Is[CDI.LDPicker_Material_Chk1]) {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "로더 피커 쉬트 유무 확인 센서 감지 안됨 !";
                            break;
                        }
                        if (!C.LDPicker.ThisknessMeasuremet("[MANUAL] SHEET 2EA MEASURE")) {
                            CE.On(CE.eThisknessMeasuremetFail);
                            break;
                        } // 소재 2매 감지 확인 !!
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        CBASIC.StageVac(iMANUAL.int_1, true);
                        if (CDI.Is[CDI.StageWorkVac[iMANUAL.int_1]]) {
                            CBASIC.StageVac(iMANUAL.int_1, false);
                            CStr.Is[CStr.ManualCycleRunMeesge] = "작업 테이블 쉬트 감지 됨 !";
                            break;
                        }
                        CBASIC.StageVac(iMANUAL.int_1, false);
                        if (!C.LDPicker.PreAlign("[MANUAL] SHEET PRE-ALIGN")) break; // 프리얼라인 !!
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pLoadingUnloading, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "LDPos")) break;
                        if (!CBASIC.MoveSheetLoading(th, (eTable)iMANUAL.int_1, DEF.PreAlignResult, "Manual_MoveSheetLoadingTo" + ((eTable)iMANUAL.int_1).ToString() + "(AddPreAlign)")) break; //"Move" + "SheetLoadingTo" + ((eTable)nStage).ToString() + "(AddPreAlign)"
                        if (!C.LDPicker.MoveZ(th, CM.PlcStage[iMANUAL.int_1], "", "Manual_MoveLDPkrZ" + ((eTable)iMANUAL.int_1).ToString() + "PlacePos")) break;
                        CBASIC.StageVac(iMANUAL.int_1, true);
                        C.LDPicker.Vac(false);
                        UTIL_.DELAY(777);
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        C.LDPicker.MoveY(th, CM.pRdy, "", "Manual_MoveLDPkrYReadyPos");
                        CStr.Is[CStr.ManualCycleRunMeesge] = "로더 스태커에서 픽업 후 작업 테이블 플레이스 완료함";
                        break;

                    case MN.ULDPkrStagePickUpAndPlace:
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (CDI.Is[CDI.ULDPicker_Material_Chk1])
                        {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "언로더 피커 쉬트 유무 확인 센서 감지";
                            goto UnitPK_PLACE;
                        }

                        CBASIC.StageVac(iMANUAL.int_1, true);
                        if (!C.ULDPicker.MoveY(th, CM.PicStage[iMANUAL.int_1], "", "Manual_MoveULDPkrYStage" + (iMANUAL.int_1 + 1) + "PicUpPos")) break;
                        UTIL_.DELAY(iMANUAL.int_2);
                        if (!CDI.Is[CDI.StageWorkVac[iMANUAL.int_1]])
                        {
                            CBASIC.StageVac(iMANUAL.int_1, false);
                            if (MCLanguage == (int)eLanguage.Korea) iMANUAL.Message = "작업 테이블 1번 쉬트 감지 진공 센서 감지 못함! (소재 없음)";
                            else iMANUAL.Message = "WORK TABEL1 VACUUM SENSOR NOT DETECTED! (NO SHEET)";
                            CW.View(th, CW.ManualRunFail, iMANUAL.Message);
                            break;
                        }
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pLoadingUnloading, "", "", "Manual_MoveStage" + (iMANUAL.int_1 + 1) + "ULDPos")) break;
                        if (!C.ULDPicker.MoveZ(th, CM.PicStage[iMANUAL.int_1], "", "Manual_MoveULDPkrZStage1PlacePos")) break;
                        if (!C.ULDPicker.Vac(true)) break;
                        C.ULDPicker.TableBlow(CM.PicStage[iMANUAL.int_1], true);
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        C.ULDPicker.TableBlow(CM.PicStage[iMANUAL.int_1], false);
                        if (!CDI.Is[CDI.ULDPicker_Material_Chk1])
                        {
                            if (MCLanguage == (int)eLanguage.Korea) iMANUAL.Message = "언로더 피커 쉬트 유무 확인 센서 감지 못함! (픽업 못함)";
                            else iMANUAL.Message = "UNLOADER PICKER SHEET CHECK SENSOR NOT DETECTED! (PickUp Miss)";
                            CW.View(th, CW.ManualRunFail, iMANUAL.Message);
                            break;
                        }
                    UnitPK_PLACE:
                        if (!C.ULDPicker.MoveY(th, CM.pPicPlc_Cleaner, "", "Manual_MoveULDPkrYCleanerTableSheetPlacePos")) break;
                        C.Cleaner.Vacuum(true, false);
                        C.ULDPicker.TableBlow(CM.PicStage[iMANUAL.int_1], true);
                        if (CDI.Is[CDI.AI_SPINDLE_WORK_VAC])
                        {
                            C.Cleaner.Vacuum(false, false);
                            if (MCLanguage == (int)eLanguage.Korea) iMANUAL.Message = "클리너 테이블 쉬트 감지 됨! (테이블에 소재 있음)";
                            else iMANUAL.Message = "SHEET IS DETECTED ON THE CLEANER TABLE! (Can't Place)";
                            CW.View(th, CW.ManualRunFail, iMANUAL.Message);
                            break;
                        }
                        C.Cleaner.Vacuum(false, false);
                        UTIL_.DELAY(1000);
                        if (!C.Cleaner.MoveSpinnerReady(th, "Manual_MoveSpinnerReadyPos")) break;
                        if (!C.Cleaner.SpinnerUp(th, "Manual_SpinnerTableUp")) break;
                        if (!C.ULDPicker.MoveZ(th, CM.pPicPlc_Cleaner, "", "Manual_MoveULDPkrZCleanerTableSheetPlacePos")) break;
                        C.Cleaner.Vacuum(true, false);
                        if (!C.ULDPicker.Vac(false)) break;
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (!C.Cleaner.SpinnerDn(th, "Manual_SpinnerTableDown")) break;
                        C.ULDPicker.MoveY(th, CM.pRdy, "", "Manual_MoveULDPkrYReadyPos");
                        CStr.Is[CStr.ManualCycleRunMeesge] = "작업 테이블 " + (iMANUAL.int_1 + 1).ToString() + "번 픽업 후 클리너 테이블에 플레이스 완료함";
                        break;

                    case MN.ULDPkrPickUpAndULDPlace:
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (CDI.Is[CDI.ULDPicker_Material_Chk1])
                        {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "언로더 피커 쉬트 유무 확인 센서 감지됨 !";
                            goto ULDStackerPlace;
                        }
                        if (!C.ULDPicker.MoveY(th, CM.pPicPlc_Cleaner, "", "Manual_MoveUDLPkrYCleanerTableSheetPicUpPos")) break;
                        C.Cleaner.Table_Vac(true);
                        if (!CDI.Is[CDI.AI_SPINDLE_WORK_VAC])
                        {
                            C.Cleaner.Vacuum(false, false);
                            if (MCLanguage == (int)eLanguage.Korea) iMANUAL.Message = "클리너 테이블 쉬트 감지 됨! (픽업 못함)";
                            else iMANUAL.Message = "SHEET IS DETECTED ON THE CLEANER TABLE! (Can't PickUp)";
                            CW.View(th, CW.ManualRunFail, iMANUAL.Message);
                            break;
                        }
                        if (!C.Cleaner.MoveSpinnerReady(th, "Manual_MoveSpinnerReadyPos")) break;
                        if (!C.Cleaner.SpinnerUp(th, "Manual_SpinnerTableUp")) break;
                        if (!C.ULDPicker.MoveZ(th, CM.pPicPlc_Cleaner, "", "Manual_MoveULDPkrZCleanerTableSheetPicUpPos")) break;
                        if (!C.ULDPicker.Vac(true)) break;
                        C.Cleaner.Table_Blow(true);
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        if (!CDI.Is[CDI.ULDPicker_Material_Chk1])
                        {
                            if (MCLanguage == (int)eLanguage.Korea) iMANUAL.Message = "언로더 피커 쉬트 유무 확인 센서 감지 안됨! (픽업 실패)";
                            else iMANUAL.Message = "UNLOADER PICKER SHEET PICK-UP FAIL!";
                            CW.View(th, CW.ManualRunFail, iMANUAL.Message);
                            break;
                        }
                    ULDStackerPlace:
                        if (!C.ULDPicker.MoveY(th, CM.pPlc_ULD, "", "Manual_MoveUDLPkrYULDStackerSheetPlacePos")) break;
                        if (!WRAP_.Input(CDI.ULDStecker_TOP))
                        {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "언로더 스태커에 쉬트 배출 대기 상태 아님 !";
                            if (0 != C.ULDStacker.PrepareSheet("[MANUAL] ULD STACKER SHEET READY"))
                            {
                                CStr.Is[CStr.ManualCycleRunMeesge] = "언로딩 스태커 쉬트 투입 실패!";
                                CW.View(th, CW.ManualRunFail, CStr.Is[CStr.ManualCycleRunMeesge]);
                                break;
                            }
                        }
                        if (!C.ULDPicker.MoveZ(th, CM.pPlc_ULD, "", "Manual_MoveULDPkrZULDStackerSheetPlacePos")) break;
                        if (!C.ULDPicker.Vac(false)) break;
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveULDPkrZReadyPos")) break;
                        C.ULDPicker.MoveY(th, CM.pPic_Stage1, "", "Manual_MoveULDPkrYStage1PicUpPos");
                        CStr.Is[CStr.ManualCycleRunMeesge] = "클리너 테이블에 픽업 후 언로더 스태커로 배출 완료함";
                        break;
                    #endregion "피커 [200 ~ 299]"

                    #region "WORK STAGE [300 ~ 499]"
                    case MN.MappingCamAirBlow:
                        C.Mapping.AirBlow(!CDO.Is[CDO.ALING_VISION_BLOW]);
                        break;

                    case MN.MappingCamShower:
                        if (CDI.Is[CDI.MappingCam_ShutterOpen]) C.Mapping.CamShutter(th, "Manual_MappingCamShutterClose", stBIT.Close);
                        else C.Mapping.CamShutter(th, "Manual_MappingCamShutterOpen", stBIT.Open);
                        break;
                    case MN.MappingCamDoorOpen:
                        if (!CDI.Is[CDI.MappingCam_ShutterOpen]) {
                            C.Mapping.CamShutter(th, "Manual_MappingCamShutterOpen", stBIT.Open);
                        }
                        break;

                    case MN.SpindleCamShutterFB:
                        if (CDO.Is[CDO.CamShutterOpen[iMANUAL.int_1]]) CBASIC.CloseCamShutter(th, (eSpindle)iMANUAL.int_1, "Manual_CamShutterClose");
                        else CBASIC.OpenCamShutter(th, (eSpindle)iMANUAL.int_1, "Manual_CamShutterOpen");
                        break;

                    case MN.SpindleNCSCover:
                        if (CDO.Is[CDO.NCSCoverOpen[iMANUAL.int_1]]) CBASIC.CloseNCSCover(th, (eSpindle)iMANUAL.int_1, "Manual_NCSCoverClose");
                        else CBASIC.OpenNCSCover(th, (eSpindle)iMANUAL.int_1, "Manual_NCSCoverOpen");
                        break;

                    case MN.SpindleWheelCover:
                        if (CDO.Is[CDO.WheelCoverOpen[iMANUAL.int_1]]) CBASIC.CloseWheelCover(th, (eSpindle)iMANUAL.int_1, "Manual_WheelCoverClose");
                        else CBASIC.OpenWheelCover(th, (eSpindle)iMANUAL.int_1, "Manual_WheelCoverOpen");
                        break;
                    case MN.Spindle1WheelCover:
                        if (CDO.Is[CDO.WheelCoverOpen[(int)eSpindle.Sp1]]) CBASIC.CloseWheelCover(th, eSpindle.Sp1, "Manual_SP1WheelCoverCloes");
                        else CBASIC.OpenWheelCover(th, eSpindle.Sp1, "Manual_SP1WheelCoverOpen");
                        break;
                    case MN.Spindle2WheelCover:
                        if (CDO.Is[CDO.WheelCoverOpen[(int)eSpindle.Sp2]]) CBASIC.CloseWheelCover(th, eSpindle.Sp2, "Manual_SP2WheelCoverClose");
                        else CBASIC.OpenWheelCover(th, eSpindle.Sp2, "Manual_SP2WheelCoverOpen");
                        break;

                    case MN.MappingCamStageCenterPos:
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                        if (!C.Mapping.MoveY(th, CM.StageCenter[iMANUAL.int_1], "", "Manual_MoveStage" + (iMANUAL.int_1 + 1).ToString() + "CenterPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pMappingCam_StageCenter, "", "", "Manual_MoveMappingCam" + ((eTable)iMANUAL.int_1).ToString() + "CenterPos")) break;
                        C.Mapping.MoveZ(th, CM.StageCenter[iMANUAL.int_1], "", "Manual_MoveMappingCamZStage" + (iMANUAL.int_1 + 1).ToString() + "CenterPos");
                        break;
                    case MN.Spindle1CamStageCenterPos:
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pSpindle1Cam_StageCenter, "", "", "Manual_MoveSP1Cam" + ((eTable)iMANUAL.int_1).ToString() + "CenterPos")) break;
                        if (eTable.Stage1 == (eTable)iMANUAL.int_1) CBASIC.MoveSpindle(th, eSpindle.Sp1, CM.pStage1_Center, "Manual_MoveSp1YZStage1CenterPos");
                        else CBASIC.MoveSpindle(th, eSpindle.Sp1, CM.pStage2_Center, "Manual_MoveSp1YZStage2CenterPos");
                        break;
                    case MN.Spindle2CamStageCenterPos:
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pSpindle2Cam_StageCenter, "", "", "Manual_MoveSP2Cam" + ((eTable)iMANUAL.int_1).ToString() + "CenterPos")) break;
                        if (eTable.Stage1 == (eTable)iMANUAL.int_1) CBASIC.MoveSpindle(th, eSpindle.Sp2, CM.pStage1_Center, "Manual_MoveSp2YZStage1CenterPos");
                        else CBASIC.MoveSpindle(th, eSpindle.Sp2, CM.pStage2_Center, "Manual_MoveSp2YZStage2CenetrPos");
                        break;

                    case MN.StageLoadingUnloadngPos:
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pLoadingUnloading, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "LDPos");
                        break;

                    case MN.SpindleReadyPos:
                        if (!CBASIC.MoveSpindleZ(th, eSpindle.Sp1, CM.pRdy, "Manual_Sp1ZReadyPos")) break;
                        CBASIC.MoveSpindle(th, eSpindle.Sp1, CM.pRdy, "Manual_Sp1YZReadyPos");
                        break;

                    case MN.Stage1_Vac: //STAGE1 VACUUM ON/OFF
                        if (!CDO.Is[CDO.STAGE1_WORK1_VCM])
                        {
                            CBASIC.IniAlgnResult();
                            CBASIC.StageVac((int)eTable.Stage1, true);
                        }
                        else CBASIC.StageVac((int)eTable.Stage1, false);
                        break;
                    case MN.Stage2_Vac: //STAGE2 VACUUM ON/OFF
                        if (!CDO.Is[CDO.STAGE2_WORK1_VCM])
                        {
                            CBASIC.IniAlgnResult();
                            CBASIC.StageVac((int)eTable.Stage2, true);
                        }
                        else CBASIC.StageVac((int)eTable.Stage2, false);
                        break;
                    case MN.Stage1_Blow: //STAGE1 REJECT ON/OFF
                        CBASIC.StageBlow((int)eTable.Stage1, !CDO.Is[CDO.STAGE1_WORK_BLOW], false);
                        break;
                    case MN.Stage2_Blow: //STAGE2 REJECT ON/OFF
                        CBASIC.StageBlow((int)eTable.Stage2, !CDO.Is[CDO.STAGE2_WORK_BLOW], false);
                        break;

                    case MN.SpindleNonContackStartPos:
                        if (!CBASIC.MoveSpindleZ(th, (eSpindle)iMANUAL.int_2, CM.pRdy, "Manual_Move" + ((eSpindle)iMANUAL.int_2).ToString() + "ZReadyPos")) break;
                        if (!CBASIC.MoveSpindleY(th, (eSpindle)iMANUAL.int_2, CM.pNonConteck, "Manual_Move" + ((eSpindle)iMANUAL.int_2).ToString() + "YNonContactPos")) break;
                        CBASIC.MoveSpindleZ(th, (eSpindle)iMANUAL.int_2, CM.pNonConteck, "Manual_Move" + ((eSpindle)iMANUAL.int_2).ToString() + "ZNonContactStartPos");
                        break;

                    case MN.Stage0DegChckContackStartPos: //FIRST LINE
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        if (eSpindle.Sp1 == (eSpindle)iMANUAL.int_2)
                        {
                            if (!CBASIC.MoveSpindleY(th, eSpindle.Sp2, CM.pRdy, "MoveSp2YReadyPos")) break;
                        }
                        else
                        {
                            if (!CBASIC.MoveSpindleY(th, eSpindle.Sp1, CM.pRdy, "MoveSp1YReadyPos")) break;
                        }
                        if (!CBASIC.MoveSpindleY(th, (eSpindle)iMANUAL.int_2, CM.Stage0DegChuckContck[iMANUAL.int_1], "Manual_Move" + ((eSpindle)iMANUAL.int_2).ToString() + "Y" + ((eTable)iMANUAL.int_1).ToString() + "_0DegCheckContactStartPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pSpindleCheckConteck0, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "ChuckContactFirstLinePos")) break;
                        CBASIC.MoveSpindleZ(th, (eSpindle)iMANUAL.int_2, CM.Stage0DegChuckContck[iMANUAL.int_1], "Manual_Move" + ((eSpindle)iMANUAL.int_2).ToString() + "Z" + ((eTable)iMANUAL.int_1).ToString() + "_0DegCheckContackStartPos");
                        break;

                    case MN.Stage90DegChckContackStartPos:
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        if (eSpindle.Sp1 == (eSpindle)iMANUAL.int_2) {
                            if (!CBASIC.MoveSpindleY(th, eSpindle.Sp2, CM.pRdy, "MoveSp2YReadyPos")) break;
                        }
                        else {
                            if (!CBASIC.MoveSpindleY(th, eSpindle.Sp1, CM.pRdy, "MoveSp1YReadyPos")) break;
                        }
                        if (!CBASIC.MoveSpindleY(th, (eSpindle)iMANUAL.int_2, CM.Stage90DegChuckContack[iMANUAL.int_1], "Manual_Move" + ((eSpindle)iMANUAL.int_2).ToString() + "Y" + ((eTable)iMANUAL.int_1).ToString() + "_90DegCheckContactPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pSpindleCheckConteck1, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "CheckContactSecondLinePos")) break;
                        CBASIC.MoveSpindleZ(th, (eSpindle)iMANUAL.int_2, CM.Stage90DegChuckContack[iMANUAL.int_1], "Manual_Move" + ((eSpindle)iMANUAL.int_2).ToString() + "Z" + ((eTable)iMANUAL.int_1).ToString() + "_90DegCheckContactStartPos");
                        break;

                    case MN.SlipSensorContactStartPos:
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        C.Mapping.AirBlow(false);
                        if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pWarpageCheckContack, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "XTWarpageModuleContactPos")) break;
                        if (!C.Mapping.MoveY(th, CM.StageWarpageChontack[iMANUAL.int_1], "", "Manual_MoveMappingCamY" + ((eTable)iMANUAL.int_1).ToString() + "WarpageContactPos")) break;
                        CM.DATA[CM.AlignZ, CM.pCAL_].Pos = (eTable)iMANUAL.int_1 == eTable.Stage1 ? CMC.Is[CMC.LaserMeasureSt1ZPos] : CMC.Is[CMC.LaserMeasureSt2ZPos];
                        CM.DATA[CM.AlignZ, CM.pCAL_].Spd = CM.DATA[CM.AlignZ, CM.StageWarpageChontack[iMANUAL.int_1]].Spd;
                        CM.DATA[CM.AlignZ, CM.pCAL_].Acc = CM.DATA[CM.AlignZ, CM.StageWarpageChontack[iMANUAL.int_1]].Acc;
                        CM.DATA[CM.AlignZ, CM.pCAL_].Dec = CM.DATA[CM.AlignZ, CM.StageWarpageChontack[iMANUAL.int_1]].Dec;
                        if (!C.Mapping.MoveZ(th, CM.pCAL_, "", "Manual_MoveMappingCamZ" + ((eTable)iMANUAL.int_1).ToString() + "LaserSensorZeroPos")) break;
                        break;
                    case MN.AutoMeasure_LaserZeroPos:
                        C.Mapping.AirBlow(true);
                        if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pWarpageCheckContack, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "XTWarpageModuleContactPos")) break;
                        if (!C.Mapping.MoveY(th, CM.StageWarpageChontack[iMANUAL.int_1], "", "Manual_MoveMappingCamY" + ((eTable)iMANUAL.int_1).ToString() + "WarpageContactPos")) break;
                        CM.DATA[CM.AlignZ, CM.pCAL_].Pos = (eTable)iMANUAL.int_1 == eTable.Stage1 ? CMC.Is[CMC.LaserMeasureSt1ZPos] : CMC.Is[CMC.LaserMeasureSt2ZPos];
                        CM.DATA[CM.AlignZ, CM.pCAL_].Spd = CM.DATA[CM.AlignZ, CM.StageWarpageChontack[iMANUAL.int_1]].Spd;
                        CM.DATA[CM.AlignZ, CM.pCAL_].Acc = CM.DATA[CM.AlignZ, CM.StageWarpageChontack[iMANUAL.int_1]].Acc;
                        CM.DATA[CM.AlignZ, CM.pCAL_].Dec = CM.DATA[CM.AlignZ, CM.StageWarpageChontack[iMANUAL.int_1]].Dec;
                        if (!C.Mapping.MoveZ(th, CM.pCAL_, "", "Manual_MoveMappingCamZ" + ((eTable)iMANUAL.int_1).ToString() + "LaserSensorZeroPos")) break;
                        C.Mapping.AirBlow(false);

                        double  ZeroVolt = (eTable)iMANUAL.int_1 == eTable.Stage1 ? CMC.Is[CMC.LaserMeasureSt1ZeroVolt] : CMC.Is[CMC.LaserMeasureSt2ZeroVolt];
                        double zeroCheckPitch = 0.5;
                        bool bOk = false;
                        for (int n = 0; n < 30; n++) {
                            UTIL_.DELAY(500);
                            CDO.Is[CDO.MappingCam_ShutterOpen] = true;
                            CDO.Is[CDO.MappingCam_ShutterClose] = false;
                            double dVoltValue = CAI.Volt[CAI.LASER_SENSOR];
                            if ((Math.Round(ZeroVolt, 2) + 1) < Math.Round(dVoltValue, 2)) {
                                LAB_.PitchCcw(CM.AlignZ, 5, zeroCheckPitch); //volt down -pitch
                            } //3 < cur (max 5.5) = volt down 
                            else if ((Math.Round(ZeroVolt, 2) - 1) > Math.Round(dVoltValue, 2)) {
                                LAB_.PitchCw(CM.AlignZ, 5, zeroCheckPitch);  //volt up +pitch 
                            } //3 > cur (max 5.5) = volt up
                            else {
                                bOk = true;
                                break;
                            }
                        }
                        if (!bOk) {
                            CW.View(T.Manual, CW.ManualRunFail, ((eTable)iMANUAL.int_1).ToString() + " Laser 0 point measure fail !");
                            break;
                        }

                        zeroCheckPitch = 0.1;
                        for (int n = 0; n < 10; n++) {
                            UTIL_.DELAY(500);
                            CDO.Is[CDO.MappingCam_ShutterOpen] = true;
                            CDO.Is[CDO.MappingCam_ShutterClose] = false;
                            double dVoltValue = CAI.Volt[CAI.LASER_SENSOR];
                            if ((Math.Round(ZeroVolt, 2) + 0.2) < Math.Round(dVoltValue, 2)) {
                                LAB_.PitchCcw(CM.AlignZ, 5, zeroCheckPitch); //volt down -pitch
                            } //3 < cur (max 5.5) = volt down 
                            else if ((Math.Round(ZeroVolt, 2) - 0.2) > Math.Round(dVoltValue, 2)) {
                                LAB_.PitchCw(CM.AlignZ, 5, zeroCheckPitch);  //volt up +pitch 
                            } //3 > cur (max 5.5) = volt up
                            else {
                                bOk = true;
                                break;
                            }
                        }
                        if (!bOk) {
                            CW.View(T.Manual, CW.ManualRunFail, ((eTable)iMANUAL.int_1).ToString() + " Laser 0 point measure fail !");
                            break;
                        }

                        //last
                        zeroCheckPitch = 0.03;
                        for (int n = 0; n < 10; n++) {
                            UTIL_.DELAY(500);
                            CDO.Is[CDO.MappingCam_ShutterOpen] = true;
                            CDO.Is[CDO.MappingCam_ShutterClose] = false;
                            double dVoltValue = CAI.Volt[CAI.LASER_SENSOR];
                            if (Math.Round(ZeroVolt, 2) > Math.Round(dVoltValue, 2)) {
                                LAB_.PitchCw(CM.AlignZ, 5, zeroCheckPitch); //volt down
                            } // 기준 볼트보다 크면... 소수점1자리까지 비교함. volt down
                            else if (Math.Round(ZeroVolt, 2) < Math.Round(dVoltValue, 2)) {
                                LAB_.PitchCcw(CM.AlignZ, 5, zeroCheckPitch); //volt up
                            } // 기준 볼트보다 작으면... 소수점1자리까지 비교함. volt up
                            else {
                                CW.View(T.Manual, CW.ManualRunFail, ((eTable)iMANUAL.int_1).ToString() + " Laser 0 point measure secuss !");
                                bOk = true;
                                break; //패스
                            }
                        } 
                        if (!bOk) {
                            CW.View(T.Manual, CW.ManualRunFail, ((eTable)iMANUAL.int_1).ToString() + " Laser 0 point measure fail !");
                        }
                        break;

                    case MN.StageChuckAverage:
                        if (!C.Mapping.MoveStageCenter(th, "first", "Manual_MoveMappingCamStage" + (iMANUAL.int_1 + 1).ToString() + "Pos", (int)eCAM.Mapping, iMANUAL.int_1)) break;
                        if (!CBASIC.MoveMeasureStageCenter(th, "Manual_MoveMappingCamLocation->WarpageSensor" + ((eTable)iMANUAL.int_1).ToString() + "CenterPos", iMANUAL.int_1, false)) break;
                        UTIL_.DELAY(100);
                        double[] LMeasure = new double[9];
                        double StartX = CM.STS[CM.StageX[iMANUAL.int_1]].CurrentPosition - CMC.Is[CMC.StageLaserCalPitchX];
                        double StartY = CM.STS[CM.AlignY].CurrentPosition - CMC.Is[CMC.StageLaserCalPitchY];
                        double StartZ = CMC.Is[CMC.LaserMeasureZeroSetZPos[iMANUAL.int_1]];
                        int nIDX = 0;
                        for (int y = 0; y < 3; y++)
                        {
                            for (int x = 0; x < 3; x++)
                            {
                                double PitchX = CMC.Is[CMC.StageLaserCalPitchX] * x;
                                double PitchY = CMC.Is[CMC.StageLaserCalPitchY] * y;
                                double MovingX = StartX + PitchX;
                                double MovingY = StartY + PitchY;
                                if (!CBASIC.MoveStageChuckMeasure(th, "Move" + ((eTable)iMANUAL.int_1).ToString() + "CheckFlatnessCheck", iMANUAL.int_1, MovingX, MovingY, StartZ)) break;
                                UTIL_.DELAY(333);
                                LMeasure[nIDX] = CDbl.Is[CDbl.LaserDistanceStage[iMANUAL.int_1]];
                                LogWR_.SaveMeasireDataLog("(" + ((eTable)iMANUAL.int_1).ToString() + " CHUCK MEASURE) X = " + x.ToString() + " / Y = " + y.ToString() + " MEASURE = " + LMeasure[nIDX].ToString(), "");
                                nIDX++;
                            }
                        }
                        if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                        double ChuckMin = 0;
                        double ChuckMax = 0;
                        double ChuckAverage = 0;
                        cMATH.IsGetArrMaxMinValue(LMeasure, ref ChuckMax, ref ChuckMin, ref ChuckAverage);
                        LogWR_.SaveMeasireDataLog("(" + ((eTable)iMANUAL.int_1).ToString() + " CHUCK MEASURE) MIN = " + ChuckMin.ToString() + " / MAX = " + ChuckMax.ToString() + " Average = " + ChuckAverage.ToString(), "");
                        FileWR_.WriteMCPara(CMC.ChuckAverage[iMANUAL.int_1], ChuckAverage);
                        CBit.Is[CBit.FRMManualReView] = true;
                        break;

                    case MN.ContackSpindleZReady: //SPINDLE 1/2 Z READY 
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        CBASIC.CloseSpindleNCSCover(th, "Manual_NCSCoverClose");
                        CBASIC.CloesSpindleWheelCover(th, "Manual_WheelCoverClose");
                        break;
                    #endregion "WORK STAGE [300 ~ 499]"

                    #region "맵핑 얼라인[500 ~ 599]"
                    case MN.MoveMarkPosition:
                        if (iMANUAL.int_1 == (int)eCAM.Spindle1) {
                            if (!CBASIC.MoveSpindleZ(th, eSpindle.Sp2, CM.pRdy, "Manual_MoveSp2ZReadyPos")) break;
                            if (!CBASIC.MoveSpindle(th, eSpindle.Sp2, CM.pRdy, "Manual_MoveSp2YZReadyPos")) break;
                        }
                        else if (iMANUAL.int_1 == (int)eCAM.Spindle2) {
                            if (!CBASIC.MoveSpindleZ(th, eSpindle.Sp1, CM.pRdy, "Manual_MoveSp1ZReadyPos")) break;
                            if (!CBASIC.MoveSpindle(th, eSpindle.Sp1, CM.pRdy, "Manual_MoveSp1YZReadyPos")) break;
                        }
                        CBASIC.MoveCamMark(th, "MaveStage" + (DICING_.curStage + 1).ToString() + "MarkPos", iMANUAL.int_1, DICING_.curStage, DICING_.curGroup, DICING_.curCh, iMANUAL.bool_1);
                        break;
                    case MN.MoveStageCenter:
                        C.Mapping.MoveStageCenter(th, "first", "Manual_Move" + ((eCAM)iMANUAL.int_1).ToString() + "Stage" + (DICING_.curStage + 1).ToString() + "CenterPos", iMANUAL.int_1, DICING_.curStage);
                        break;
                    case MN.MoveMappingCamView:
                        CBASIC.MoveCamLens(th, "Manual_MoveCamLenPos", iMANUAL.int_1, DICING_.curStage);
                        break;
                    #endregion "맵핑 얼라인[500 ~ 599]"

                    #region "세척 [600 ~ 699]"
                    case MN.SpinnerTableUD:
                        if (CDO.Is[CDO.SPINNER_UP] || CDI.Is[CDI.SPINNER_UP])
                            C.Cleaner.SpinnerDn(th, "Manual_SpinnerTableDown");
                        else
                            C.Cleaner.SpinnerUp(th, "Manual_SpinnerTableUp");
                        break;

                    case MN.SpinnerRady:
                        C.Cleaner.MoveSpinnerReady(th, "Manual_MoveSpinnerReadyPos");
                        break;
                    case MN.NozzleReady:
                        C.Cleaner.MoveNozzle(th, CM.pRdy, "Manual_MoveNozzleReadyPos");
                        break;
                    case MN.NozzleSpinnerCenter:
                        C.Cleaner.MoveNozzle(th, CM.pCleanStageCenter, "Manual_MoveNozzleCleanerTableCenterPos");
                        break;
                    case MN.SpinnerTableVac:
                        if (CDO.Is[CDO.SPINNER_WORK_VCM]) C.Cleaner.Table_Vac(false);
                        else C.Cleaner.Table_Vac(true);
                        break;
                    case MN.CleaningRun: // 클리너 작업 레시피 런 CYCLE RUN
                        if (!CDI.Is[CDI.AI_SPINDLE_WORK_VAC] && !bDRYRUN)
                        {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "CLEANER TABLE VACUUM FAIL !";
                            CW.View(th, CW.ManualRunFail, CStr.Is[CStr.ManualCycleRunMeesge]);
                            break;
                        }
                        if (bMF) CStr.Is[CStr.ManualCycleRunMeesge] = MCLanguage == (int)eLanguage.Korea ? "클리너 사이클 런 시작" : "CLEANER CYCLE START !";
                        C.Cleaner.RunSpinner("MANUAL SHEET CLEANNING");
                        break;
                    case MN.CleanerStageCleanRun: //클리너 테이블 크린 런
                                                  //진공 ON 후 클리너 테이블 상태 확인!
                        C.Cleaner.Table_Vac(true);
                        if (CDI.Is[CDI.AI_SPINDLE_WORK_VAC])
                        {
                            C.Cleaner.Vacuum(false, false);
                            CStr.Is[CStr.ManualCycleRunMeesge] = "CLEANER TABLE CLEANNING WORKING FAIL !" + ETC.NewLine + "TABLE VACUUM CHECK!";
                            CW.View(th, CW.ManualRunFail, CStr.Is[CStr.ManualCycleRunMeesge]);
                            break;
                        }
                        C.Cleaner.Table_Blow(true);
                        C.Cleaner.RunTableCleanning("MANUAL CLEANER TABLE CLEANNING");
                        break;

                    case MN.SpinnerTableBlow:
                        if (CDO.Is[CDO.SPINNER_WORK_BLOW]) C.Cleaner.Table_Blow(false);
                        else C.Cleaner.Table_Blow(true);
                        break;

                    case MN.ULDPkBrush:
                        if (CDO.Is[CDO.BrushUp]) C.Cleaner.Brush(false);
                        else C.Cleaner.Brush(true);
                        break;
                    #endregion "세척 [400 ~ 499]"

                    #region "기타 매뉴얼 이송 [900 ~ 999]
                    case MN.StageCenter:
                        if (iMANUAL.int_1 == (int)eCAM.Mapping)
                        {
                            if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                            if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_2, CM.pMappingCam_StageCenter, "", "", "Manual_MoveMappingCam" + ((eTable)iMANUAL.int_2).ToString() + "CenterPos")) break;
                            C.Mapping.MoveXZ(th, CM.StageCenter[iMANUAL.int_2], "", "Manual_MoveMappingCamXZ" + ((eTable)iMANUAL.int_2).ToString() + "CanterPos");
                        }
                        else
                        {
                            if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                            if (iMANUAL.int_1 == (int)eCAM.Spindle1)
                            {
                                iMANUAL.int_3 = (int)eSpindle.Sp1;
                                if (!CBASIC.MoveSpindleY(th, eSpindle.Sp2, CM.pRdy, "Manual_MoveSP2YAxisReadyPos")) break;
                            }
                            else
                            {
                                iMANUAL.int_3 = (int)eSpindle.Sp2;
                                if (!CBASIC.MoveSpindleY(th, eSpindle.Sp1, CM.pRdy, "Manual_MoveSP1YAxisReadyPos")) break;
                            }
                            if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_2, CM.SpindleCamStageCenter[iMANUAL.int_3], "", "", "Manual_MoveSPCam" + ((eTable)iMANUAL.int_2).ToString() + "CenterPos")) break;
                            CBASIC.MoveSpindle(th, (eSpindle)iMANUAL.int_3, CM.StageCenter[iMANUAL.int_2], "Manual_MoveSp1YZ_" + ((eTable)iMANUAL.int_2).ToString() + "CenterPos");
                        }
                        break;

                    case MN.CamZFocus: // 카메라 Z AXIS STANDARD FOCUS POSTION
                        CBASIC.MoveCamStandardFouce(th, "Manual_" + ((eTable)iMANUAL.int_1).ToString() + "/" + ((eCAM)iMANUAL.int_4).ToString() + "StandardFocusPos", iMANUAL.int_1, iMANUAL.int_4);
                        break;
                    case MN.CamZAutoFocus: // 카메라 Z AXIS AutoFocus
                        CBASIC.MoveCamAutoFouce(th, "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "[GROUP=" + iMANUAL.int_2.ToString() + "CHANEL=" + iMANUAL.int_3.ToString() + "]" + ((eCAM)iMANUAL.int_4).ToString() + "AutoFocusPos", iMANUAL.int_1, iMANUAL.int_2, iMANUAL.int_3, iMANUAL.int_4, iMANUAL.int_5);
                        break;

                    case MN.AlignMarkCenter: //25.0522 center offset 마크로는 할 수 없음! hk.park
                        iMANUAL.iMT1 = CM.AlignY;
                        if (iMANUAL.int_2 == (int)eCAM.Spindle1)        iMANUAL.iMT1 = CM.SpindleY1;
                        else if (iMANUAL.int_2 == (int)eCAM.Spindle2)   iMANUAL.iMT1 = CM.SpindleY2;
                        int Changeindex = 0;
                        switch (iMANUAL.int_2) {
                            case (int)eCAM.Spindle1:    Changeindex = 0; break;
                            case (int)eCAM.Spindle2:    Changeindex = 1; break;
                            case (int)eCAM.Mapping:     Changeindex = 2; break;
                            case (int)eCAM.PreAlign:    Changeindex = 3; break;
                            case (int)eCAM.MappingLow:  Changeindex = 4; break;
                        }
                        int nParaNum = CMD.Sp1CamMatchMode + (Changeindex * 20) + iMANUAL.int_4;
                        int nOffset = iMANUAL.int_5;
                        int _aiSideCheckCnt = 0;
                    RecheckSideMark:
                        if (!CamProcess.Get_Find(th, (int)CMD.Is[nParaNum], iMANUAL.int_2, iMANUAL.int_4, ref DEF.RstMaching, false, nOffset)) {
                            if (iMANUAL.int_2 == (int)eCAM.Mapping && iMANUAL.iMT1 == CM.AlignY && CBit.Is[CBit.AiMarkPitchMove] && _aiSideCheckCnt == 0) {
                                _aiSideCheckCnt++;
                                dxyt markMovePos;
                                markMovePos.x = LAB_.GetActPos(CM.StageX[iMANUAL.int_3]); // + CDbl.Is[CDbl.AiMarkCenter_X];
                                markMovePos.y = LAB_.GetActPos(CM.AlignY); // + CDbl.Is[CDbl.AiMarkCenter_Y];
                                markMovePos.t = LAB_.GetActPos(CM.StageT[iMANUAL.int_3]);

                                markMovePos.x += CDbl.Is[CDbl.AiMarkCenter_X];
                                markMovePos.y -= CDbl.Is[CDbl.AiMarkCenter_Y];

                                if (!C.Mapping.Move_CamMuti(th, "", "AI SIDE MARK MOVING X:" + CDbl.Is[CDbl.AiMarkCenter_X].ToString() + " Y:" + CDbl.Is[CDbl.AiMarkCenter_Y].ToString(), CM.StageX[iMANUAL.int_3], CM.AlignY, CM.StageT[iMANUAL.int_3], markMovePos.x, markMovePos.y, markMovePos.t)) break;
                                goto RecheckSideMark;
                            }
                            break;
                        }
                        DEF.RstMaching.t = CM.STS[CM.StageT[iMANUAL.int_3]].CmdPosition;
                        double dPosY = CM.STS[iMANUAL.iMT1].CurrentPosition + DEF.RstMaching.y;
                        double dPosX = CM.STS[CM.StageX[iMANUAL.int_3]].CurrentPosition + DEF.RstMaching.x;
                        double dPosT = CM.STS[CM.StageT[iMANUAL.int_3]].CurrentPosition;
                        CBASIC.CamMarkMove(th, "Move" + ((eCAM)iMANUAL.int_2).ToString() + ((eTable)iMANUAL.int_3).ToString() + " MarkCenterPos", CM.StageX[iMANUAL.int_3], iMANUAL.iMT1, CM.StageT[iMANUAL.int_3], dPosX, dPosY, dPosT);
                        break;

                    case MN.VisionFind:
                        if (CamProcess.Get_Find(T.Manual, iMANUAL.int_1, iMANUAL.int_2, iMANUAL.int_3, ref DEF.RstMaching, false, iMANUAL.int_4)) {
                            if (VISION_.Data[iMANUAL.int_2].GetScore >= 95) {
                                LogWR_.SaveLogDetailMatching(eDetail.Machine, (eCAM)iMANUAL.int_2, VISION_.Data[iMANUAL.int_2].GetScore.ToString());
                            }

                            if (iMANUAL.bool_1) {
                                if (iMANUAL.int_2 == (int)eCAM.PreAlign) {
                                    if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                                        if (iMANUAL.int_5 == (int)eTable.Stage1) {
                                            if (iMANUAL.int_6 == 0) {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX1_S, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY1_S, DEF.RstMaching.y);
                                            } //point1
                                            else {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX2_S, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY2_S, DEF.RstMaching.y);
                                            } //point2
                                        } //stage1
                                        else {
                                            if (iMANUAL.int_6 == 0) {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX1_S, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY1_S, DEF.RstMaching.y);
                                            } //point1
                                            else {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX2_S, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY2_S, DEF.RstMaching.y);
                                            } //point2
                                        } //stage2
                                    } //소형바
                                    else {
                                        if (iMANUAL.int_5 == (int)eTable.Stage1) {
                                            if (iMANUAL.int_6 == 0) {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX1_L, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY1_L, DEF.RstMaching.y);
                                            } //point1
                                            else {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetX2_L, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage1_OffsetY2_L, DEF.RstMaching.y);
                                            } //point2
                                        } //stage1
                                        else {
                                            if (iMANUAL.int_6 == 0) {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX1_L, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY1_L, DEF.RstMaching.y);
                                            } //point1
                                            else {
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetX2_L, DEF.RstMaching.x);
                                                FileWR_.WriteMCPara(CMC.PreAlignStage2_OffsetY2_L, DEF.RstMaching.y);
                                            } //point2
                                        } //stage2
                                    } //확대바
                                    F.Operator.PreAlignOffsetView = true;
                                }
                            }
                        }
                        break;
                    #endregion "기타 매뉴얼 이송 [900 ~ 999]

                    #region "기타 옵션 기능 [1000~ n]"
                    case MN.MoveAlingPoint: //Theta Align Test Position Move
                        if (iMANUAL.iMT1 == CM.SpindleY1) //스핀들 2번 대기 위치로 이송 안전하게
                            if (!CBASIC.MoveSpindle(th, eSpindle.Sp2, CM.pRdy, "MoveSp2YZReadyPos")) break;
                        if (iMANUAL.iMT1 == CM.SpindleY2) //스핀들 1번 대기 위치로 이송 안전하게
                            if (!CBASIC.MoveSpindle(th, eSpindle.Sp1, CM.pRdy, "MoveSp1YZReadyPos")) break;

                        CBASIC.MoveTwoPointAlignTest(th, "Manual", iMANUAL.int_1, iMANUAL.iMT1, iMANUAL.iMT2, iMANUAL.double_1, iMANUAL.double_2, iMANUAL.double_3, iMANUAL.double_4);
                        break;

                    case MN.RunAngleAlign: //Theta Align Test Run
                        if (0 != RunThetaAlignTest(th, "VisionAlignTest", iMANUAL.int_1, iMANUAL.int_2, iMANUAL.int_4, iMANUAL.bool_1, iMANUAL.int_3)) {
                            UTIL_.PrintMassage("1/2 POINT LOCATION SET RETRAY !" + ETC.NewLine + "ALIGN INTERLOCK PITCH !", false, true);
                            break;
                        }
                        break;

                    case MN.Run1DCal: //1D 보정 작업 RUN
                        Run1DCorrection(th, "(1DCompensate)", iMANUAL.int_2, iMANUAL.int_3);
                        break;

                    case MN.RunRepeatNonContact:
                        if (iMANUAL.int_1 <= 0)
                        {
                            CW.Title = MCLanguage == (int)eLanguage.Korea ? "논콘텍 반복 회수 0보다 큰값이여야 합니다." : "NON-CONTACT REPEAT COUNT INPUT FAIL !";
                            CW.View(th, CW.ManualRunFail, CW.Title);
                            break;
                        }
                        DEF.IniRepeatNonValue();
                        for (int i = 0; i < iMANUAL.int_1; i++)
                        {
                            iMANUAL.bool_1 = CBASIC.GetNonContact(th, ((eContact)iMANUAL.int_2).ToString() + "NonContact", iMANUAL.int_2, false, false);
                            if (!iMANUAL.bool_1) break;
                            if (iMANUAL.int_2 == (int)eContact.Sp1)
                            {
                                iMANUAL.sRESULT = (i + 1) + ". SPDINLE1 RESULT = " + CMC.Is[CMC.SP1NonContactResult].ToString() + ETC.NewLine;
                                DEF.Sp1_RepeatNonContactValue[i] = CMC.Is[CMC.SP1NonContactResult];
                                DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                            }
                            else if (iMANUAL.int_2 == (int)eContact.Sp2)
                            {
                                iMANUAL.sRESULT = (i + 1) + ". SPDINLE2 RESULT = " + CMC.Is[CMC.SP2NonContactResult].ToString() + ETC.NewLine;
                                DEF.Sp2_RepeatNonContactValue[i] = CMC.Is[CMC.SP2NonContactResult];
                                DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                            }
                            else
                            {
                                iMANUAL.sRESULT = (i + 1) + ". SPDINLE1 RESULT = " + CMC.Is[CMC.SP1NonContactResult].ToString() + ETC.NewLine;
                                DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                                iMANUAL.sRESULT = (i + 1) + ". SPDINLE2 RESULT = " + CMC.Is[CMC.SP2NonContactResult].ToString() + ETC.NewLine;
                                DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                                DEF.Sp1_RepeatNonContactValue[i] = CMC.Is[CMC.SP1NonContactResult];
                                DEF.Sp2_RepeatNonContactValue[i] = CMC.Is[CMC.SP2NonContactResult];
                            }
                        }
                        //min / max / ave / 
                        DEF.AddNonContactRepeatResult("");
                        if (iMANUAL.int_2 == (int)eContact.Sp1)
                        {
                            cMATH.IsGetArrMinMaxAve(DEF.Sp1_RepeatNonContactValue, iMANUAL.int_1, ref iMANUAL.double_1, ref iMANUAL.double_2, ref iMANUAL.double_3);
                            iMANUAL.sRESULT = "SPINDLE 1" + ETC.NewLine + "MAX:" + iMANUAL.double_1.ToString() + " / MIN:" + iMANUAL.double_2.ToString() + " / AVE:" + iMANUAL.double_3.ToString() + ETC.NewLine;
                            DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                        }
                        else if (iMANUAL.int_2 == (int)eContact.Sp2)
                        {
                            cMATH.IsGetArrMinMaxAve(DEF.Sp2_RepeatNonContactValue, iMANUAL.int_1, ref iMANUAL.double_1, ref iMANUAL.double_2, ref iMANUAL.double_3);
                            iMANUAL.sRESULT = "SPINDLE 2" + ETC.NewLine + "MAX:" + iMANUAL.double_1.ToString() + " / MIN:" + iMANUAL.double_2.ToString() + " / AVE:" + iMANUAL.double_3.ToString() + ETC.NewLine;
                            DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                        }
                        else
                        {
                            cMATH.IsGetArrMinMaxAve(DEF.Sp1_RepeatNonContactValue, iMANUAL.int_1, ref iMANUAL.double_1, ref iMANUAL.double_2, ref iMANUAL.double_3);
                            iMANUAL.sRESULT = "SPINDLE 1" + ETC.NewLine + "MAX:" + iMANUAL.double_1.ToString() + " / MIN:" + iMANUAL.double_2.ToString() + " / AVE:" + iMANUAL.double_3.ToString() + ETC.NewLine;
                            DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                            cMATH.IsGetArrMinMaxAve(DEF.Sp2_RepeatNonContactValue, iMANUAL.int_1, ref iMANUAL.double_1, ref iMANUAL.double_2, ref iMANUAL.double_3);
                            iMANUAL.sRESULT = "SPINDLE 2" + ETC.NewLine + "MAX:" + iMANUAL.double_1.ToString() + " / MIN:" + iMANUAL.double_2.ToString() + " / AVE:" + iMANUAL.double_3.ToString() + ETC.NewLine;
                            DEF.AddNonContactRepeatResult(iMANUAL.sRESULT);
                        }
                        break;

                    case MN.RunNonContack: //논-콘텍 RUN
                        CBASIC.GetNonContact(th, ((eContact)iMANUAL.int_2).ToString() + "NonContact", iMANUAL.int_2, iMANUAL.bool_1, false);
                        break;

                    case MN.RunChuckContack: //척-콘텍 RUN
                        CBASIC.GetChuckContact(th, ((eContact)iMANUAL.int_2).ToString() + "ChuckContact", iMANUAL.int_3, iMANUAL.int_2, iMANUAL.bool_1, false);
                        break;

                    case MN.RunChuckNonContack: // 척-논 콘텍 RUN
                        if (!CBASIC.GetChuckContact(th, ((eContact)iMANUAL.int_2).ToString() + "ChuckContact", iMANUAL.int_3, iMANUAL.int_2, iMANUAL.bool_1, true)) break;
                        if (!CBASIC.GetNonContact(th, ((eContact)iMANUAL.int_2).ToString() + "NonContact", iMANUAL.int_2, iMANUAL.bool_1, true)) break;
                        if (iMANUAL.int_3 == (int)eTable.Stage1)
                        { //작업테이블 1번
                            if (iMANUAL.int_2 == (int)eContact.Sp1 || iMANUAL.int_2 == (int)eContact.All)
                            {
                                CDbl.Is[CDbl.BufChuckNonResult] = CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.SP1St1ChuckContactResult];
                                if (!iMANUAL.bool_1)
                                {
                                    if (CMC.Is[CMC.ChuckNonResultInterlockPitch] < Math.Abs(CDbl.Is[CDbl.BufChuckNonResult] - CMC.Is[CMC.SP1NonSt1ChuckZeroSet]))
                                    {
                                        if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "테이블1 스핀들1 척-논 콘텍 결과값이 인터락 스팩에서 오버되었습니다!" + ETC.NewLine + "인터락 스팩 (+/- mm): " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | 이전 값 : " + CMC.Is[CMC.SP1NonSt1ChuckZeroSet].ToString() + " -> 측정 결과 : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        else CStr.Is[CStr.Warn] = "STAGE1 SPINDLE1 CHUCK-NON RESULT VALUE INTERLOCK SPEC OVER !" + ETC.NewLine + "INTERLOCK SPEC (+/- mm) : " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | OLD VALUE : " + CMC.Is[CMC.SP1NonSt1ChuckZeroSet].ToString() + " -> NEW VALUE : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        CW.View(th, CW.ChuckNonResultInterlock);
                                        CBit.Is[CBit.ChuckNonContectInterlock] = true;
                                        break;
                                    }
                                }
                                if (FileWR_.WriteMCPara(CMC.SP1NonSt1ChuckZeroSet, CDbl.Is[CDbl.BufChuckNonResult]))
                                {
                                    LogWR_.SaveMeasireDataLog("Spindle1-Stage1 ChuckNon NonRsult : " + CDbl.Is[CDbl.Sp1St1ChuckNon_NonResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP1NonContactResult].ToString("0.000"), "PARA");
                                    LogWR_.SaveMeasireDataLog("Spindle1-Stage1 ChuckNon ChuckRsult : " + CDbl.Is[CDbl.Sp1St1ChuckNon_ChuckResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP1St1ChuckContactResult].ToString("0.000"), "PARA");

                                    CDbl.Is[CDbl.Sp1St1ChuckNon_NonResult] = CMC.Is[CMC.SP1NonContactResult];
                                    CDbl.Is[CDbl.Sp1St1ChuckNon_ChuckResult] = CMC.Is[CMC.SP1St1ChuckContactResult];
                                }
                            }
                            if (iMANUAL.int_2 == (int)eContact.Sp2 || iMANUAL.int_2 == (int)eContact.All)
                            {
                                CDbl.Is[CDbl.BufChuckNonResult] = CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.SP2St1ChuckContactResult];
                                if (!iMANUAL.bool_1)
                                {
                                    if (CMC.Is[CMC.ChuckNonResultInterlockPitch] < Math.Abs(CDbl.Is[CDbl.BufChuckNonResult] - CMC.Is[CMC.SP2NonSt1ChuckZeroSet]))
                                    {
                                        if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "테이블1 스핀들2 척-논 콘텍 결과값이 인터락 스팩에서 오버되었습니다!" + ETC.NewLine + "인터락 스팩 (+/- mm): " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | 이전 값 : " + CMC.Is[CMC.SP2NonSt1ChuckZeroSet].ToString() + " -> 측정 결과 : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        else CStr.Is[CStr.Warn] = "STAGE1 SPINDLE2 CHUCK-NON RESULT VALUE INTERLOCK SPEC OVER !" + ETC.NewLine + "INTERLOCK SPEC (+/- mm) : " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | OLD VALUE : " + CMC.Is[CMC.SP2NonSt1ChuckZeroSet].ToString() + " -> NEW VALUE : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        CW.View(th, CW.ChuckNonResultInterlock);
                                        CBit.Is[CBit.ChuckNonContectInterlock] = true;
                                        break;
                                    }
                                }
                                if (FileWR_.WriteMCPara(CMC.SP2NonSt1ChuckZeroSet, CDbl.Is[CDbl.BufChuckNonResult]))
                                {
                                    LogWR_.SaveMeasireDataLog("Spindle2-Stage1 ChuckNon NonRsult : " + CDbl.Is[CDbl.Sp2St1ChuckNon_NonResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP2NonContactResult].ToString("0.000"), "PARA");
                                    LogWR_.SaveMeasireDataLog("Spindle2-Stage1 ChuckNon ChuckRsult : " + CDbl.Is[CDbl.Sp2St1ChuckNon_ChuckResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP2St1ChuckContactResult].ToString("0.000"), "PARA");

                                    CDbl.Is[CDbl.Sp2St1ChuckNon_NonResult] = CMC.Is[CMC.SP2NonContactResult];
                                    CDbl.Is[CDbl.Sp2St1ChuckNon_ChuckResult] = CMC.Is[CMC.SP2St1ChuckContactResult];
                                }
                            }
                            if (iMANUAL.int_2 > (int)eContact.All || iMANUAL.int_2 < (int)eContact.Sp1)
                            {
                                if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "척-논 콘텍 다시 진행 하십시오!";
                                else CStr.Is[CStr.Warn] = "CHUCK-NON CONTACT RE-TRAY !";
                                CW.View(th, CW.ChuckNonResultInterlock);
                                CBit.Is[CBit.ChuckNonContectInterlock] = true;
                                break;
                            }

                            // offset 0으로 25.0522 LEE 요청!
                            if (CMC.Is[CMC.UseChuckNonOffsetZero] == (int)eUSE.Use)
                            {
                                if (iMANUAL.int_2 < (int)eContact.Sp1)
                                {
                                    FileWR_.WriteMCPara(CMC.Sp1St1ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp1St1CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp1St1CuttingOffset, 0);
                                } //spindle 1만 진행
                                else if (iMANUAL.int_2 == (int)eContact.Sp2)
                                {
                                    FileWR_.WriteMCPara(CMC.Sp2St1ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp2St1CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp2St1CuttingOffset, 0);
                                } //spindle 2만 진행 
                                else
                                {
                                    FileWR_.WriteMCPara(CMC.Sp1St1ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp1St1CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp1St1CuttingOffset, 0);

                                    FileWR_.WriteMCPara(CMC.Sp2St1ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp2St1CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp2St1CuttingOffset, 0);
                                } //spindle 1/2 모두 진행
                            }
                        }
                        else
                        { //작업 테이블 2번
                            if (iMANUAL.int_2 == (int)eContact.Sp1 || iMANUAL.int_2 == (int)eContact.All)
                            {
                                CDbl.Is[CDbl.BufChuckNonResult] = CMC.Is[CMC.SP1NonContactResult] - CMC.Is[CMC.SP1St2ChuckContactResult];
                                if (!iMANUAL.bool_1)
                                {
                                    if (CMC.Is[CMC.ChuckNonResultInterlockPitch] < Math.Abs(CDbl.Is[CDbl.BufChuckNonResult] - CMC.Is[CMC.SP1NonSt2ChuckZeroSet]))
                                    {
                                        if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "테이블2 스핀들1 척-논 콘텍 결과값이 인터락 스팩에서 오버되었습니다!" + ETC.NewLine + "인터락 스팩 (+/- mm): " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | 이전 값 : " + CMC.Is[CMC.SP1NonSt2ChuckZeroSet].ToString() + " -> 측정 결과 : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        else CStr.Is[CStr.Warn] = "STAGE2 SPINDLE1 CHUCK-NON RESULT VALUE INTERLOCK SPEC OVER !" + ETC.NewLine + "INTERLOCK SPEC (+/- mm) : " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | OLD VALUE : " + CMC.Is[CMC.SP1NonSt2ChuckZeroSet].ToString() + " -> NEW VALUE : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        CW.View(th, CW.ChuckNonResultInterlock);
                                        CBit.Is[CBit.ChuckNonContectInterlock] = true;
                                        break;
                                    }
                                }
                                if (FileWR_.WriteMCPara(CMC.SP1NonSt2ChuckZeroSet, CDbl.Is[CDbl.BufChuckNonResult]))
                                {
                                    LogWR_.SaveMeasireDataLog("Spindle1-Stage2 ChuckNon NonRsult : " + CDbl.Is[CDbl.Sp1St2ChuckNon_NonResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP1NonContactResult].ToString("0.000"), "PARA");
                                    LogWR_.SaveMeasireDataLog("Spindle1-Stage2 ChuckNon ChuckRsult : " + CDbl.Is[CDbl.Sp1St2ChuckNon_ChuckResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP1St2ChuckContactResult].ToString("0.000"), "PARA");

                                    CDbl.Is[CDbl.Sp1St2ChuckNon_NonResult] = CMC.Is[CMC.SP1NonContactResult];
                                    CDbl.Is[CDbl.Sp1St2ChuckNon_ChuckResult] = CMC.Is[CMC.SP1St2ChuckContactResult];
                                }
                            }
                            if (iMANUAL.int_2 == (int)eContact.Sp2 || iMANUAL.int_2 == (int)eContact.All)
                            {
                                CDbl.Is[CDbl.BufChuckNonResult] = CMC.Is[CMC.SP2NonContactResult] - CMC.Is[CMC.SP2St2ChuckContactResult];
                                if (!iMANUAL.bool_1)
                                {
                                    if (CMC.Is[CMC.ChuckNonResultInterlockPitch] < Math.Abs(CDbl.Is[CDbl.BufChuckNonResult] - CMC.Is[CMC.SP2NonSt2ChuckZeroSet]))
                                    {
                                        if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "테이블2 스핀들2 척-논 콘텍 결과값이 인터락 스팩에서 오버되었습니다!" + ETC.NewLine + "인터락 스팩 (+/- mm): " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | 이전 값 : " + CMC.Is[CMC.SP2NonSt2ChuckZeroSet].ToString() + " -> 측정 결과 : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        else CStr.Is[CStr.Warn] = "STAGE2 SPINDLE2 CHUCK-NON RESULT VALUE INTERLOCK SPEC OVER !" + ETC.NewLine + "INTERLOCK SPEC (+/- mm) : " + CMC.Is[CMC.ChuckNonResultInterlockPitch].ToString() + " | OLD VALUE : " + CMC.Is[CMC.SP2NonSt2ChuckZeroSet].ToString() + " -> NEW VALUE : " + CDbl.Is[CDbl.BufChuckNonResult].ToString();
                                        CW.View(th, CW.ChuckNonResultInterlock);
                                        CBit.Is[CBit.ChuckNonContectInterlock] = true;
                                        break;
                                    }
                                }
                                if (FileWR_.WriteMCPara(CMC.SP2NonSt2ChuckZeroSet, CDbl.Is[CDbl.BufChuckNonResult]))
                                {
                                    LogWR_.SaveMeasireDataLog("Spindle2-Stage2 ChuckNon NonRsult : " + CDbl.Is[CDbl.Sp2St2ChuckNon_NonResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP2NonContactResult].ToString("0.000"), "PARA");
                                    LogWR_.SaveMeasireDataLog("Spindle2-Stage2 ChuckNon ChuckRsult : " + CDbl.Is[CDbl.Sp2St2ChuckNon_ChuckResult].ToString("0.000") + " -> " + CMC.Is[CMC.SP2St2ChuckContactResult].ToString("0.000"), "PARA");

                                    CDbl.Is[CDbl.Sp2St2ChuckNon_NonResult] = CMC.Is[CMC.SP2NonContactResult];
                                    CDbl.Is[CDbl.Sp2St2ChuckNon_ChuckResult] = CMC.Is[CMC.SP2St2ChuckContactResult];
                                }
                            }
                            if (iMANUAL.int_2 > (int)eContact.All || iMANUAL.int_2 < (int)eContact.Sp1)
                            {
                                if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "척-논 콘텍 다시 진행 하십시오!";
                                else CStr.Is[CStr.Warn] = "CHUCK-NON CONTACT RE-TRAY !";
                                CW.View(th, CW.ChuckNonResultInterlock);
                                CBit.Is[CBit.ChuckNonContectInterlock] = true;
                                break;
                            }

                            // offset 0으로 25.0522 LEE 요청!
                            if (CMC.Is[CMC.UseChuckNonOffsetZero] == (int)eUSE.Use)
                            {
                                if (iMANUAL.int_2 < (int)eContact.Sp1)
                                {
                                    FileWR_.WriteMCPara(CMC.Sp1St2ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp1St2CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp1St2CuttingOffset, 0);
                                } //spindle 1만 진행
                                else if (iMANUAL.int_2 == (int)eContact.Sp2)
                                {
                                    FileWR_.WriteMCPara(CMC.Sp2St2ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp2St2CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp2St2CuttingOffset, 0);
                                } //spindle 2만 진행 
                                else
                                {
                                    FileWR_.WriteMCPara(CMC.Sp1St2ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp1St2CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp1St2CuttingOffset, 0);

                                    FileWR_.WriteMCPara(CMC.Sp2St2ChuckOffset, 0);
                                    FileWR_.WriteMCPara(CMC.Sp2St2CuttingOffset, 0);
                                    FileWR_.WriteMCPara(CMC.SlitCutSp2St2CuttingOffset, 0);
                                } //spindle 1/2 모두 진행   
                            }
                        }
                        CBit.Is[CBit.ChuckNonContectInterlock] = false;
                        break;

                    case MN.RunCheckOverCut:
                        CBASIC.CheckOverCutting(th, "(Manual=Stage" + (iMANUAL.int_1 + 1).ToString() + " OverCuttingCheck)", iMANUAL.int_1, iMANUAL.int_2);
                        break;

                    case MN.HairLineCutting: // HAIR LINE CUTTING
                        iMANUAL.iMT1 = CM.AlignY;
                        iMANUAL.iMT2 = CM.AlignZ;
                        if (iMANUAL.int_2 == (int)eCAM.Spindle1)
                        {
                            iMANUAL.iMT1 = CM.SpindleY1;
                            iMANUAL.iMT2 = CM.SpindleZ1;
                        }
                        else if (iMANUAL.int_2 == (int)eCAM.Spindle2)
                        {
                            iMANUAL.iMT1 = CM.SpindleY2;
                            iMANUAL.iMT2 = CM.SpindleZ2;
                        }
                        if (!CBASIC.ChkSpindleState()) break;
                        ManulHairLineCutting(th, "(HairlineCutting)", iMANUAL.int_2, iMANUAL.int_3, iMANUAL.int_4, iMANUAL.iMT1, iMANUAL.iMT2, CM.StageX[iMANUAL.int_3], CM.SpindleY[iMANUAL.int_4], CM.SpindleZ[iMANUAL.int_4], CM.StageT[iMANUAL.int_3], iMANUAL.double_1); //  소재 컷팅!
                        break;

                    case MN.MappingCamCuttingAlign: //매핑 얼라인 테스트  ->mB.var[mB.mbManualUseSelectCh]
                        CStr.Is[CStr.ManualCycleRunMeesge] = CM.Name[iMANUAL.int_2] + " 맵핑 작업 시작!";
                        CBit.Is[CBit.ManaulVisionAlign] = true;
                        if (0 == C.Mapping.StageMapping((eTable)iMANUAL.int_2, "")) { }
                        CBit.Is[CBit.ManaulVisionAlign] = false;
                        CStr.Is[CStr.ManualCycleRunMeesge] = CM.Name[iMANUAL.int_2] + " 맵핑 작업 완료!";
                        break;

                    case MN.RunSawing: //작업테이블 다이싱 테스트
                        tStampManual = Stopwatch.StartNew();
                        if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.NotUse) {//맵핑 얼라인 사용 스킵이면 
                            CW.View(th, CW.NotUseMappingCam);
                            while (UTIL_.WaitWarning(T.Manual, CW.NotUseMappingCam, "맵핑 카메라 스킨 상태로 설비 진행 여부")) ;
                            if (CW.ConfirmUser[CW.NotUseMappingCam].result) { } // yes = run 진행
                            else break; //stop
                        }

                        if (!CBASIC.ChkSpindleState()) break;
                        CBit.Is[CBit.ManaulVisionAlign] = true;
                        if (!bDRYRUN)
                        {
                            CBASIC.StageVac(iMANUAL.int_2, true);
                            if (!bBD && !CDI.Is[CDI.StageWorkVac[iMANUAL.int_2]])
                            {
                                CE.On(CE.StageVacFail[iMANUAL.int_2]);
                                break;
                            }
                        }

                        if (!CBit.Is[CBit.DicingStart[iMANUAL.int_2]])
                        {
                            CStr.Is[CStr.ManualCycleRunMeesge] = CM.Name[iMANUAL.int_2] + " 메뉴얼 다이싱 시작!";
                            if (0 != C.Mapping.StageMapping((eTable)iMANUAL.int_2, "메뉴얼 맵핑 카메라 얼라인 작업"))
                            {
                                CBit.Is[CBit.ManaulVisionAlign] = false;
                                break;
                            }
                            CBit.Is[CBit.ManaulVisionAlign] = false;
                            CStr.Is[CStr.ManualCycleRunMeesge] = CM.Name[iMANUAL.int_2] + " 메뉴얼 얼라인 작업 완료!";
                        }
                        tStampManualOption = Stopwatch.StartNew();
                        if (iMANUAL.int_2 == (int)eTable.Stage1) C.Stage1.AttachInsp("테이블1 메뉴얼 다이싱 작업");
                        else C.Stage2.AttachInsp("테이블2 메뉴얼 다이싱 작업");
                        tStampManualOption.Stop();
                        tStampManual.Stop();
                        CDbl.Is[CDbl.ManualCycleOptionTime] = tStampManualOption.ElapsedMilliseconds / 1000;
                        CDbl.Is[CDbl.ManualCycleTime] = tStampManual.ElapsedMilliseconds / 1000;
                        break;

                    case MN.RunChuckCleanning:
                        //해당 테이블에서 피커 다운 상태 인지 스핀들 Z축 대기 위치 인지 확인 필요!
                        if (CM.STS[CM.SpindleZ1].CurrentPosition > CM.DATA[CM.SpindleZ1, CM.pRdy].Pos + 5)
                        {
                            UTIL_.PrintMassage("NOT LOCATION SPINDLE1 Z AXIS READY POSITION !", false, true);
                            break;
                        }
                        if (CM.STS[CM.SpindleZ2].CurrentPosition > CM.DATA[CM.SpindleZ2, CM.pRdy].Pos + 5)
                        {
                            UTIL_.PrintMassage("NOT LOCATION SPINDLE2 Z AXIS READY POSITION !", false, true);
                            break;
                        }
                        CBASIC.ChuckCleanning(th, (eTable)iMANUAL.int_2, /*eChuckClean.Manaul*/eChuckClean.Before);
                        CBASIC.MoveStage(th, (eTable)iMANUAL.int_2, CM.pLoadingUnloading, "", "", "Manual_MoveStage" + (iMANUAL.int_2 + 1).ToString() + "LDPos");
                        break;
                    case MN.RunBarCleanning:
                        //해당 테이블에서 피커 다운 상태 인지 스핀들 Z축 대기 위치 인지 확인 필요!
                        if (CM.STS[CM.SpindleZ1].CurrentPosition > CM.DATA[CM.SpindleZ1, CM.pRdy].Pos + 5)
                        {
                            UTIL_.PrintMassage("NOT LOCATION SPINDLE1 Z AXIS READY POSITION !", false, true);
                            break;
                        }
                        if (CM.STS[CM.SpindleZ2].CurrentPosition > CM.DATA[CM.SpindleZ2, CM.pRdy].Pos + 5)
                        {
                            UTIL_.PrintMassage("NOT LOCATION SPINDLE2 Z AXIS READY POSITION !", false, true);
                            break;
                        }
                        CBASIC.WorkedSheetCleanning(th, (eTable)iMANUAL.int_2);
                        CBASIC.MoveStage(th, (eTable)iMANUAL.int_2, CM.pLoadingUnloading, "", "", "Manual_MoveStage" + (iMANUAL.int_2 + 1).ToString() + "LDPos");
                        break;
                    case MN.RunULDPkBarCleaning:
                        if (CM.STS[CM.LDPkY].CurrentPosition > CM.DATA[CM.LDPkY, CM.pCenterPreCam].Pos + 5)
                        {
                            UTIL_.PrintMassage("NOT LOCATION LOADER PICKER Y AXIS READY POSITION !", false, true);
                            break;
                        }
                        if (CMC.Is[CMC.UseULDPkrBeforeCleaner] == (int)eUSE.Use)
                        {
                            C.ULDPicker.ULDPkrAirShower(true);
                            for (int i = 0; i < CMC.Is[CMC.ULDPkrBarCleanningRepeatCnt]; i++)
                            {
                                string cmds = i == 0 ? "" : "spd=" + CMC.Is[CMC.ULDPkrBarCleanningSpeed].ToString();
                                if (!C.ULDPicker.MoveY(th, CM.pCleaningStart, cmds, "MoveULDPkrYBarCleanningStartPos")) break;
                                if (!C.ULDPicker.MoveZ(th, CM.pCleaningStart, "", "MoveULDPkrZBarCleanningStartPos")) break;
                                cmds = "spd=" + CMC.Is[CMC.ULDPkrBarCleanningSpeed].ToString();
                                if (!C.ULDPicker.MoveY(th, CM.pCleaningEnd, cmds, "MoveULDPkrYBarCleanningEndPos")) break;
                            }
                        }
                        C.ULDPicker.ULDPkrAirShower(false);
                        if (!C.ULDPicker.MoveZ(th, CM.pRdy, "", "MoveULDPkrZReadyPos")) break;
                        if (!C.ULDPicker.MoveY(th, CM.pRdy, "", "MoveULDPkrYReadyPos")) break;
                        break;

                    case MN.SpindleComPortTest: //스핀들 통신 테스트
                        while (true)
                        {
                            if (CBit.Is[CBit.PushStop]) break; // 정지 스위치 눌림.
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Standard, ref BLADE_.dSetRpm[0]);
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Standard, ref BLADE_.dSetRpm[1]);
                            for (int i = 0; i < 60; i++)
                            {
                                UTIL_.DELAY(700); //Sleep_Sec(1);
                                if (CBit.Is[CBit.PushStop]) break; // 정지 스위치 눌림.
                            }
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP1, (int)eRPM.Dicing, ref BLADE_.dSetRpm[0]);
                            Iverter.Change_SpindleSpeed((int)eINVERTER.SP2, (int)eRPM.Dicing, ref BLADE_.dSetRpm[1]);
                            for (int i = 0; i < 12; i++)
                            {
                                UTIL_.DELAY(700); //Sleep_Sec(1);
                                if (CBit.Is[CBit.PushStop]) break; // 정지 스위치 눌림.
                            }
                        }
                        break;

                    case MN.Sheet2eaCheckAutoSetting://로딩 쉬트 두매 감지 셋팅
                        CStr.Is[CStr.ManualCycleRunMeesge] = "로더 스태커에서 픽업 !";
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (CDI.Is[CDI.LDPicker_Material_Chk1]) goto LDSheetOk;
                        C.LDPicker.Vac(false);
                        if (!WRAP_.Input(CDI.LDStecker_Top)) {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "로더 스태커에 쉬트 없음 로딩 스태커 쉬트 투입 !";
                            if (0 != C.LDStacker.ChkBar("STACKER SHEET CHECKING")) {
                                CStr.Is[CStr.ManualCycleRunMeesge] = "로딩 스태커 쉬트 유무 확인 실패!";
                                break;
                            }
                            if (0 != C.LDStacker.PrepareFilm("쉬트 공급")) {
                                CStr.Is[CStr.ManualCycleRunMeesge] = "로딩 스태커 쉬트 투입 실패!";
                                break;
                            }
                        }
                        if (!C.LDPicker.MoveY(th, CM.pPic_LD, "", "Manual_MoveLDPkrYLDStackerPicUpPos")) break;
                        if (!C.LDPicker.MoveZ(th, CM.pPic_LD, "", "Manual_MoveLDPkrZLDStackerPicUpPos")) break;
                        LDSheetOk:
                        C.LDPicker.Vac(true);
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.MoveXZ(th, CM.pSheetCheck, "", "Manual_MoveLDPkrXZ Sheet2eaCheckPos")) break;
                        UTIL_.DELAY(1000);
                        bool eError = false;
                        if (CAI.Volt[CAI.ChkMATERIAL_2EA] >= 5.0) eError = true; // 에러5.2V 같거나 크면.
                        else iMANUAL.dRESULT = CAI.Conv[CAI.ChkMATERIAL_2EA];

                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.MoveY(th, CM.pPic_LD, "", "Manual_MoveLDPkrYLDStackerPicUpPos")) break;
                        if (!C.LDPicker.MoveZ(th, CM.pPic_LD, "", "Manual_MoveLDPkrZLDStackerPicUpPos")) break;
                        C.LDPicker.Vac(false);
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (eError) {
                            if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "로더 쉬트 2장 감지 셋팅 실패 하였습니다. 감지 센서 확인 바랍니다.";
                            else CStr.Is[CStr.Warn] = "Two sheets detection sensor is done shooet 2." + ETC.CrLf + "Please check the sensor.";
                            CW.View(th, CW.RunningMassage_Ok);
                        } // 측정 실패
                        else {
                            iMANUAL.double_1 = iMANUAL.dRESULT;
                            CBit.Is[CBit.FrmTeachingView1] = true;
                        }
                        break;

                    case MN.StageChuckCleanning: //작업테이블 세척
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        if (!CBASIC.MoveStageCleanStartPos(th, (eTable)iMANUAL.int_1, "", "Manual_MoveStage1CleanStartPos")) break;
                        if (!CBASIC.MoveStageCleanning(th, (eTable)iMANUAL.int_1, "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "CleanningPos")) break;
                        CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pLoadingUnloading, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "ULDPos");
                        break;

                    case MN.SheetPickUpPreAlignPlace: // 프리얼라인 테스트
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (CDI.Is[CDI.LDPicker_Material_Chk1])
                        {
                            goto LDPkrPickupOk;
                        }
                        C.LDPicker.Vac(false);
                        if (!WRAP_.Input(CDI.LDStecker_Top))
                        {
                            CStr.Is[CStr.ManualCycleRunMeesge] = "로더 스태커에 쉬트 없음 로딩 스태커 쉬트 투입 !";
                            if (0 != C.LDStacker.ChkBar("STACKER SHEET CHECKING"))
                            {
                                break;
                            }
                            if (0 != C.LDStacker.PrepareFilm("쉬트 공급"))
                            {
                                break;
                            }
                        }
                        if (!C.LDPicker.MoveY(th, CM.pPic_LD, "", "Manual_MoveLDPkrYLDStackerPicUpPos")) break;
                        if (!C.LDPicker.MoveZ(th, CM.pPic_LD, "", "Manual_MoveLDPkrZLDStackerPicUpPos")) break;
                        LDPkrPickupOk:
                        C.LDPicker.Vac(true);
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.ThisknessMeasuremet("[MANUAL] SHEET 2EA MEASURE"))
                        {
                            CE.On(CE.eThisknessMeasuremetFail);
                            break;
                        }
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!C.LDPicker.PreAlign("[MANUAL] SHEET PRE-ALIGN")) break;
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_2, CM.pLoadingUnloading, "", "", "Manual_Move" + ((eTable)iMANUAL.int_2).ToString() + "LDPos")) break;
                        //C.LDPicker.CheckPreAlignResult((eTable)iMANUAL.int_2);
                        //C.LDPicker.GetAlignOffset((eTable)iMANUAL.int_2);
                        C.LDPicker.GetAlignOffset_2((eTable)iMANUAL.int_2);
                        if (!CBASIC.MoveSheetLoading(th, (eTable)iMANUAL.int_2, DEF.PreAlignResult, "Manual_MoveSheetLoading" + ((eTable)iMANUAL.int_2).ToString() + "(AddPreAlign)")) break;
                        if (!C.LDPicker.MoveZ(th, CM.PlcStage[iMANUAL.int_2], "", "Manual_MoveLDPkrZ" + ((eTable)iMANUAL.int_2).ToString() + "PlacePos")) break;
                        CBASIC.StageVac(iMANUAL.int_2, true);
                        C.LDPicker.Vac(false);
                        UTIL_.DELAY(777);
                        if (!C.LDPicker.MoveZ(th, CM.pRdy, "", "Manual_MoveLDPkrZReadyPos")) break;
                        C.LDPicker.MoveY(th, CM.pRdy, "", "Manual_MoveLDPkrYReadyPos");
                        break;

                    case MN.MoveMappingCamCheckPoint: //맵핑 카메라 기준점 위치 보기
                        MappingCamCheckPointView(th, "MANUAL_MappingCam" + ((eTable)iMANUAL.int_1).ToString() + "CheckPointView", iMANUAL.int_1, iMANUAL.bool_1);
                        break;

                    case MN.MappingZAixsReady:
                        C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos");
                        break;

                    case MN.MappingCamMarkView: //맵핑 카메라로 라인 보기
                        if ((iMANUAL.int_1 == (int)eCAM.Mapping) || (iMANUAL.int_1 == (int)eCAM.MappingLow)) iMANUAL.iMT1 = CM.AlignY;
                        else if (iMANUAL.int_1 == (int)eCAM.Spindle1) iMANUAL.iMT1 = CM.SpindleY1;
                        else iMANUAL.iMT1 = CM.SpindleY2;

                        if (iMANUAL.int_3 == (int)eCAM.Mapping || (iMANUAL.int_1 == (int)eCAM.MappingLow)) iMANUAL.iMT2 = CM.AlignZ;
                        else if (iMANUAL.int_3 == (int)eCAM.Spindle1) iMANUAL.iMT2 = CM.SpindleZ1;
                        else iMANUAL.iMT2 = CM.SpindleZ2;

                        iMANUAL.nRESULT = ManualDicingSpindleCamMarkView(th, "(MappingCamMarkView) HairlineViewer", iMANUAL.int_1, iMANUAL.int_3, iMANUAL.int_2, iMANUAL.int_4, iMANUAL.int_5, iMANUAL.int_6, CM.AlignY, CM.StageX[iMANUAL.int_2], iMANUAL.iMT1, iMANUAL.iMT2, CM.StageT[iMANUAL.int_2]);
                        if (iMANUAL.nRESULT == -1)
                        {
                            CW.View(th, CW.ManualRunFail, iMANUAL.Message + " move fail !");
                        }
                        break;

                    case MN.SpindleCamMarkView://스핀들 카메라로 라인 보기
                        if (iMANUAL.int_1 == (int)eCAM.Mapping) iMANUAL.iMT1 = CM.AlignY;
                        else if (iMANUAL.int_1 == (int)eCAM.Spindle1) iMANUAL.iMT1 = CM.SpindleY1;
                        else iMANUAL.iMT1 = CM.SpindleY2;

                        if (iMANUAL.int_3 == (int)eCAM.Mapping) iMANUAL.iMT2 = CM.AlignZ;
                        else if (iMANUAL.int_3 == (int)eCAM.Spindle1) iMANUAL.iMT2 = CM.SpindleZ1;
                        else iMANUAL.iMT2 = CM.SpindleZ2;

                        CBit.Is[CBit.SpindleHairLineVew] = true;
                        iMANUAL.nRESULT = ManualDicingSpindleCamMarkView(th, "(SpindleCamMarkView) HairlineViewer", iMANUAL.int_1, iMANUAL.int_3, iMANUAL.int_2, iMANUAL.int_4, iMANUAL.int_5, iMANUAL.int_6, CM.SpindleY[iMANUAL.int_6], CM.StageX[iMANUAL.int_2], iMANUAL.iMT1, iMANUAL.iMT2, CM.StageT[iMANUAL.int_2]);
                        CBASIC.SpindleCamShutterOpen();
                        if (iMANUAL.nRESULT == -1)
                        {
                            CW.View(th, CW.ManualRunFail, iMANUAL.Message + " move fail !");
                        }
                        break;

                    case MN.SpindleCamLineView: //마크 위치로 카메라 이송/ int_1:그룹, int_2:채널, int_3:컷인덱스, int_4:스핀들, int_5: 다이싱모드(싱글,더블), int_6: 컷팅모드
                    case MN.CurSp1CamCuttingLine:
                    case MN.CurSp2CamCuttingLine:
                        int iCamVewIndex = iMANUAL.int_3;
                        iMANUAL.iMT1 = iMANUAL.int_4 == (int)eSpindle.Sp1 ? CM.SpindleY1 : CM.SpindleY2;
                        iMANUAL.iMT2 = iMANUAL.int_4 == (int)eSpindle.Sp1 ? CM.SpindleZ1 : CM.SpindleZ2;
                        int[] iZ1Camera = { CMC.MappingCameraSt1SP1Offset, CMC.MappingCameraSt2SP1Offset };
                        int[] iZ2Camera = { CMC.MappingCameraSt1SP2Offset, CMC.MappingCameraSt2SP2Offset };
                        double dCamPosX, dCamPosY, dCamPosT, dCamPosZ;

                        CBit.Is[CBit.SpindleHairLineVew] = true;
                        //int_5 = dual
                        //if (iMANUAL.int_5 == (int)eCuttingMode.Z1) {
                        //    dCamPosX = DICING_.Result.Sp1[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].x;
                        //    dCamPosY = DICING_.Result.Sp1[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].y;
                        //    dCamPosT = DICING_.Result.Sp1[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].t;
                        //    dCamPosZ = DICING_.Pos[DICING_.curStage, 0, iMANUAL.int_2].Z[0] + CMC.Is[iZ1Camera[DICING_.curStage]];// 20170118
                        //}
                        //else if (iMANUAL.int_5 == (int)eCuttingMode.Z2) {
                        //    dCamPosX = DICING_.Result.Sp2[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].x;
                        //    dCamPosY = DICING_.Result.Sp2[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].y;
                        //    dCamPosT = DICING_.Result.Sp2[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].t;
                        //    dCamPosZ = DICING_.Pos[DICING_.curStage, 0, iMANUAL.int_2].Z[0] + CMC.Is[iZ2Camera[DICING_.curStage]];
                        //}
                        //else {
                        if (iMANUAL.int_4 == (int)eSpindle.Sp1)
                        {
                            dCamPosX = DICING_.Result.Sp1[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].x;
                            dCamPosY = DICING_.Result.Sp1[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].y;
                            dCamPosT = DICING_.Result.Sp1[DICING_.curStage, 0, iMANUAL.int_2, iCamVewIndex].t;
                            dCamPosZ = DICING_.Pos[DICING_.curStage, 0, iMANUAL.int_2].Z[0] + CMC.Is[iZ1Camera[DICING_.curStage]];
                        }
                        else
                        {
                            int SP2CamIndex = iCamVewIndex - DICING_.Result.Cut[DICING_.curStage, iMANUAL.int_1, iMANUAL.int_2].SP2Start;
                            dCamPosX = DICING_.Result.Sp2[DICING_.curStage, 0, iMANUAL.int_2, SP2CamIndex].x;
                            dCamPosY = DICING_.Result.Sp2[DICING_.curStage, 0, iMANUAL.int_2, SP2CamIndex].y;
                            dCamPosT = DICING_.Result.Sp2[DICING_.curStage, 0, iMANUAL.int_2, SP2CamIndex].t;
                            dCamPosZ = DICING_.Pos[DICING_.curStage, 0, iMANUAL.int_2].Z[0] + CMC.Is[iZ2Camera[DICING_.curStage]];
                        }
                        //}

                        if (iMANUAL.int_4 == (int)eSpindle.Sp1)
                        {
                            dCamPosX -= CMC.Is[CMC.StageSp1CamCutLineDistanceX[DICING_.curStage]];
                            if (DICING_.curStage == (int)eTable.Stage1) dCamPosY += CDbl.Is[CDbl.St1MappingY1Offset];
                            else if (DICING_.curStage == (int)eTable.Stage2) dCamPosY += CDbl.Is[CDbl.St2MappingY1Offset];

                            if (!CBASIC.MoveSpindle(th, eSpindle.Sp2, CM.pRdy, "MoveSp2YZReadyPos")) break;
                            dCamPosZ = INTERLOCK.SPZMoveInterLockCheck(DICING_.curStage, iMANUAL.int_4, dCamPosZ);
                        }
                        else
                        {
                            dCamPosX -= CMC.Is[CMC.StageSp2CamCutLineDistanceX[DICING_.curStage]];
                            if (DICING_.curStage == (int)eTable.Stage1) dCamPosY += CDbl.Is[CDbl.St1MappingY2Offset];
                            else if (DICING_.curStage == (int)eTable.Stage2) dCamPosY += CDbl.Is[CDbl.St2MappingY2Offset];

                            if (!CBASIC.MoveSpindle(th, eSpindle.Sp1, CM.pRdy, "MoveSp1YZReadyPos")) break;
                            dCamPosZ = INTERLOCK.SPZMoveInterLockCheck(DICING_.curStage, iMANUAL.int_4, dCamPosZ);
                        }
                        if (!CBASIC.MoveCamView(th, "Manual_Stage" + (DICING_.curStage + 1).ToString() + CM.Name[iMANUAL.iMT1] + "CamCutLineViewPos", CM.StageX[iMANUAL.int_1], iMANUAL.iMT1, iMANUAL.iMT2, CM.StageT[iMANUAL.int_1], dCamPosX, dCamPosY, dCamPosZ, dCamPosT)) break;
                        CDO.Is[CDO.StageWaterCurtain[DICING_.curStage]] = false;
                        UTIL_.DELAY(100);
                        CBASIC.OpenCamShutter(th, (eSpindle)iMANUAL.int_4, "Manual_CamShutterOpen");
                        break;

                    case MN.MappingCamCuttingLineView: //매핑카메라 컷팅위치 이송 
                        dCamPosX = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].x;
                        if (iMANUAL.bool_1)
                        {
                            iMANUAL.double_1 = DICING_.Saw[iMANUAL.int_2].KerfLineViewPitch;
                            dCamPosX += iMANUAL.double_1;
                        }
                        dCamPosY = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].y + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].y;
                        dCamPosT = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].t + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].t;
                        dCamPosZ = DICING_.Pos[iMANUAL.int_1, 0, iMANUAL.int_2].Z[0];// 20170118
                        if (!CBASIC.MoveCamView(th, "Manual_Stage" + (iMANUAL.int_1 + 1).ToString() + "MappingCamCutLineViewPos", CM.StageX[iMANUAL.int_1], CM.AlignY, CM.AlignZ, CM.StageT[iMANUAL.int_1], dCamPosX, dCamPosY, dCamPosZ, dCamPosT)) break;
                        break;

                    case MN.ManualKerfMeasurement:
                        if (DICING_.DualCutMode[iMANUAL.int_1, iMANUAL.int_2] == (int)eCuttingMode.Z1)
                        {
                            iMANUAL.bool_1 = true;
                            iMANUAL.bool_2 = false;
                        }//sp1
                        else if (DICING_.DualCutMode[iMANUAL.int_1, iMANUAL.int_2] == (int)eCuttingMode.Z2)
                        {
                            iMANUAL.bool_1 = false;
                            iMANUAL.bool_2 = true;
                        }//sp2
                        else
                        {
                            iMANUAL.bool_1 = true;
                            iMANUAL.bool_2 = true;
                        }//sp1/2

                        iMANUAL.double_1 = DICING_.Saw[iMANUAL.int_2].KerfLineViewPitch;
                        if (!C.Mapping.CheckMappingCamShutter(th, "Manual_MappingCamShutterOpen")) break;
                        C.Mapping.AirBlow(true);
                        if (iMANUAL.bool_1)
                        {
                            dCamPosX = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].x + iMANUAL.double_1;
                            dCamPosY = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].y + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].y;
                            dCamPosT = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].t + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].t;
                            dCamPosZ = CMD.Is[CMD.KerfMeasureZPos[iMANUAL.int_1]];
                            if (!CBASIC.MoveCamView(th, "Manual_Stage" + (iMANUAL.int_1 + 1).ToString() + "MappingCamCutLineViewPos", CM.StageX[iMANUAL.int_1], CM.AlignY, CM.AlignZ, CM.StageT[iMANUAL.int_1], dCamPosX, dCamPosY, dCamPosZ, dCamPosT)) break;
                            UTIL_.DELAY(1000);
                            iMANUAL.bool_3 = CBASIC.KerfResult(iMANUAL.int_5, (int)CMD.Is[CMD.KerfMeasureMethod]); //커프 측정 
                            if (!iMANUAL.bool_3) {
                                C.Mapping.AirBlow(false);
                                CW.View(th, CW.ManualRunFail, CStr.Is[CStr.KerfErrMessage]);
                                break;
                            }
                            iMANUAL.Message = "SPINDLE1 KERF SIZE : " + VISION_.Data[iMANUAL.int_5].kerfSize.ToString() + " <" + VISION_.Data[iMANUAL.int_5].kerfCenterOffset.ToString() + ">" + ETC.NewLine;
                        }
                        if (iMANUAL.bool_2) {
                            dCamPosX = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_4].x + iMANUAL.double_1;
                            dCamPosY = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_4].y + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_4].y;
                            dCamPosT = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_4].t + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_4].t;
                            dCamPosZ = CMD.Is[CMD.KerfMeasureZPos[iMANUAL.int_1]];
                            if (!CBASIC.MoveCamView(th, "Manual_Stage" + (iMANUAL.int_1 + 1).ToString() + "MappingCamCutLineViewPos", CM.StageX[iMANUAL.int_1], CM.AlignY, CM.AlignZ, CM.StageT[iMANUAL.int_1], dCamPosX, dCamPosY, dCamPosZ, dCamPosT)) break;
                            UTIL_.DELAY(1500);
                            iMANUAL.bool_3 = CBASIC.KerfResult(iMANUAL.int_5, (int)CMD.Is[CMD.KerfMeasureMethod]); //커프 측정 
                            if (!iMANUAL.bool_3) {
                                C.Mapping.AirBlow(false);
                                CW.View(th, CW.ManualRunFail, CStr.Is[CStr.KerfErrMessage]);
                                break;
                            }
                            iMANUAL.Message += "SPINDLE2 KERF SIZE : " + VISION_.Data[iMANUAL.int_5].kerfSize.ToString() + " <" + VISION_.Data[iMANUAL.int_5].kerfCenterOffset.ToString() + ">" + ETC.NewLine;
                        }
                        CW.View(th, CW.ManualRunFail, iMANUAL.Message);
                        break;

                    case MN.CurMappingCamCuttingLine:
                        dCamPosX = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].x;
                        dCamPosY = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].y + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].y;
                        dCamPosT = DICING_.Result.Standard[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].t + DICING_.Result.Offset[iMANUAL.int_1, 0, iMANUAL.int_2, iMANUAL.int_3].t;
                        dCamPosZ = DICING_.Pos[iMANUAL.int_1, 0, iMANUAL.int_2].Z[0];
                        if (!CBASIC.MoveCamView(th, "Manual_Stage" + (iMANUAL.int_1 + 1).ToString() + "MappingCamCutLineViewPos", CM.StageX[iMANUAL.int_1], CM.AlignY, CM.AlignZ, CM.StageT[iMANUAL.int_1], dCamPosX, dCamPosY, dCamPosZ, dCamPosT)) break;
                        break;

                    case MN.RunLaser0PointPos:
                        if (!CBASIC.MoveSpindleZRdy(th, "Manual_MoveAllSpZReadyPos")) break;
                        if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                        if (!CBASIC.MoveStage(th, (eTable)iMANUAL.int_1, CM.pWarpageCheckContack, "", "", "Manual_Move" + ((eTable)iMANUAL.int_1).ToString() + "XTWarpageModuleContactPos")) break;
                        if (!C.Mapping.MoveY(th, CM.StageWarpageChontack[iMANUAL.int_1], "", "Manual_MoveMappingCamY" + ((eTable)iMANUAL.int_1).ToString() + "WarpageContactPos")) break;
                        break;
                    case MN.RunWarpageSensorCenter: //현재 프로브가 보는 위치로 맵핑 카메라 이송
                        if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                        if (!CBASIC.MoveMeasureStageCenter(th, "Manual_MoveWarpageSensorLocation->MappingCam" + ((eTable)iMANUAL.int_1).ToString() + "CenterPos", iMANUAL.int_1)) break;
                        break;
                    case MN.RunWarpageSensorCenter1: //현재 맵핑 카메라가 보는 위치로 프로브 이송
                        if (!C.Mapping.MoveZ(th, CM.pRdy, "", "Manual_MoveMappingCamZReadyPos")) break;
                        if (!CBASIC.MoveMeasureStageCenter(th, "Manual_MappingCamLocation->WarpageSensor" + ((eTable)iMANUAL.int_1).ToString() + "CenterPos", iMANUAL.int_1, false)) break;
                        break;

                    case MN.AutoCamCal: //int_1 = 테이블 축, int_2 = 카메라 축, int_3 = 채널.
                        if (iMANUAL.int_2 == (int)eCAM.MappingLow || iMANUAL.int_2 == (int)eCAM.Mapping) iMANUAL.iMT1 = CM.AlignY;
                        if (iMANUAL.int_2 == (int)eCAM.Spindle1) iMANUAL.iMT1 = CM.SpindleY1;
                        if (iMANUAL.int_2 == (int)eCAM.Spindle2) iMANUAL.iMT1 = CM.SpindleY2;
                        if (iMANUAL.int_2 == (int)eCAM.PreAlign) {
                            iMANUAL.iMT1 = CM.LDPkY;
                            iMANUAL.int_3 = 0; // 프리얼라인 축이면 무조건 1(0)번 TRAIN으로 CAL'
                        }
                        iMANUAL.iMT2 = iMANUAL.int_1 == (int)eTable.Stage1 ? CM.TableX1 : CM.TableX2;
                        iMANUAL.PosXY_1.x = CM.STS[iMANUAL.iMT2].CurrentPosition; //X AXIS
                        iMANUAL.PosXY_1.y = CM.STS[iMANUAL.iMT1].CurrentPosition; //Y AXIS
                        if (iMANUAL.int_2 == (int)eCAM.PreAlign) iMANUAL.double_1 = CMC.Is[CMC.PreAlignCamCalibrationPitch] / 2;
                        else iMANUAL.double_1 = CMC.Is[CMC.CamCalibrationPitch] / 2;

                        //Y방향 CAL
                        if (!CBASIC.MoveCamCal(th, iMANUAL.iMT1, iMANUAL.iMT2, (iMANUAL.PosXY_1.y - iMANUAL.double_1), iMANUAL.PosXY_1.x, "", "MoveCalibrationFirstXPos")) break;
                        if (0 != CBASIC.MatchResult(th, iMANUAL.int_2, iMANUAL.int_3, ref DEF.MappingAlign, false)) break;
                        iMANUAL.PosXY_2.x = VISION_.Data[iMANUAL.int_2].GetPxelX;
                        iMANUAL.PosXY_2.y = VISION_.Data[iMANUAL.int_2].GetPxelY;
                        if (!CBASIC.MoveCamCal(th, iMANUAL.iMT1, iMANUAL.iMT2, (iMANUAL.PosXY_1.y + iMANUAL.double_1), iMANUAL.PosXY_1.x, "", "MoveCalibrationSecondXPos")) break;
                        if (0 != CBASIC.MatchResult(th, iMANUAL.int_2, iMANUAL.int_3, ref DEF.MappingAlign, false)) break;
                        iMANUAL.PosXY_3.x = VISION_.Data[iMANUAL.int_2].GetPxelX;
                        iMANUAL.PosXY_3.y = VISION_.Data[iMANUAL.int_2].GetPxelY;

                        //Y방향 픽셀 분해능 계산
                        if (iMANUAL.int_2 == (int)eCAM.PreAlign)
                            iMANUAL.double_2 = CMC.Is[CMC.PreAlignCamCalibrationPitch] / Math.Abs(iMANUAL.PosXY_2.y - iMANUAL.PosXY_3.y);
                        else
                            iMANUAL.double_2 = CMC.Is[CMC.CamCalibrationPitch] / Math.Abs(iMANUAL.PosXY_2.y - iMANUAL.PosXY_3.y);

                        if (iMANUAL.int_2 == (int)eCAM.MappingLow) {
                            FileWR_.WriteMCPara(CMC.MappingLCamResolutionY, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.MappingCamPixelY] * CMC.Is[CMC.MappingLCamResolutionY]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.MappingLowCamFovY, iMANUAL.dRESULT);
                        }
                        if (iMANUAL.int_2 == (int)eCAM.Mapping) {
                            FileWR_.WriteMCPara(CMC.MappingCamResolutionY, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.MappingCamPixelY] * CMC.Is[CMC.MappingCamResolutionY]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.MappingCamFovY, iMANUAL.dRESULT);
                        }
                        if (iMANUAL.int_2 == (int)eCAM.Spindle1) {
                            FileWR_.WriteMCPara(CMC.Sp1CamResolutionY, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.SpindleCamPixelY] * CMC.Is[CMC.Sp1CamResolutionY]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.Sp1CamFovY, iMANUAL.dRESULT);
                        }
                        if (iMANUAL.int_2 == (int)eCAM.Spindle2) {
                            FileWR_.WriteMCPara(CMC.Sp2CamResolutionY, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.SpindleCamPixelY] * CMC.Is[CMC.Sp2CamResolutionY]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.Sp2CamFovY, iMANUAL.dRESULT);
                        }
                        if (iMANUAL.int_2 == (int)eCAM.PreAlign) {
                            FileWR_.WriteMCPara(CMC.PreAlignCamResolutionY, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.PreAlignCamPixelY] * CMC.Is[CMC.PreAlignCamResolutionY]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.PreAlignCamFovY, iMANUAL.dRESULT);
                        }

                        //X방향 CAL
                        if (iMANUAL.int_2 == (int)eCAM.PreAlign) {
                            FileWR_.WriteMCPara(CMC.PreAlignCamResolutionX, CMC.Is[CMC.PreAlignCamResolutionY]);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.PreAlignCamPixelX] * CMC.Is[CMC.PreAlignCamResolutionX]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.PreAlignCamFovX, iMANUAL.dRESULT);
                            break; //프리 얼라인은 X 축없음
                        }
                        if (!CBASIC.MoveCamCal(th, iMANUAL.iMT1, iMANUAL.iMT2, iMANUAL.PosXY_1.y, (iMANUAL.PosXY_1.x - iMANUAL.double_1), "", "MoveCalibrationFirstYPos")) break;
                        if (0 != CBASIC.MatchResult(th, iMANUAL.int_2, iMANUAL.int_3, ref DEF.MappingAlign, false)) break;
                        iMANUAL.PosXY_2.x = VISION_.Data[iMANUAL.int_2].GetPxelX;
                        iMANUAL.PosXY_2.y = VISION_.Data[iMANUAL.int_2].GetPxelY;
                        if (!CBASIC.MoveCamCal(th, iMANUAL.iMT1, iMANUAL.iMT2, iMANUAL.PosXY_1.y, (iMANUAL.PosXY_1.x + iMANUAL.double_1), "", "MoveCalibrationSecondYPos")) break;
                        if (0 != CBASIC.MatchResult(th, iMANUAL.int_2, iMANUAL.int_3, ref DEF.MappingAlign, false)) break;
                        iMANUAL.PosXY_3.x = VISION_.Data[iMANUAL.int_2].GetPxelX;
                        iMANUAL.PosXY_3.y = VISION_.Data[iMANUAL.int_2].GetPxelY;

                        //X방향 픽셀 분해능 계산
                        iMANUAL.double_2 = Math.Round((CMC.Is[CMC.CamCalibrationPitch] / Math.Abs(iMANUAL.PosXY_2.x - iMANUAL.PosXY_3.x)), 4);
                        if (iMANUAL.int_2 == (int)eCAM.MappingLow) {
                            FileWR_.WriteMCPara(CMC.MappingLCamResolutionX, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.MappingCamPixelX] * CMC.Is[CMC.MappingLCamResolutionX]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.MappingLowCamFovX, iMANUAL.dRESULT);
                        }
                        if (iMANUAL.int_2 == (int)eCAM.Mapping) {
                            FileWR_.WriteMCPara(CMC.MappingCamResolutionX, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.MappingCamPixelX] * CMC.Is[CMC.MappingCamResolutionX]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.MappingCamFovX, iMANUAL.dRESULT);
                        }
                        if (iMANUAL.int_2 == (int)eCAM.Spindle1) {
                            FileWR_.WriteMCPara(CMC.Sp1CamResolutionX, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.SpindleCamPixelX] * CMC.Is[CMC.Sp1CamResolutionX]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.Sp1CamFovX, iMANUAL.dRESULT);
                        }
                        if (iMANUAL.int_2 == (int)eCAM.Spindle2) {
                            FileWR_.WriteMCPara(CMC.Sp2CamResolutionX, iMANUAL.double_2);
                            iMANUAL.dRESULT = Math.Truncate((CMC.Is[CMC.SpindleCamPixelX] * CMC.Is[CMC.Sp2CamResolutionX]) * 100000) / 100000;
                            FileWR_.WriteMCPara(CMC.Sp2CamFovX, iMANUAL.dRESULT);
                        }
                        break;

                    case MN.TestMappingCamTrain:
                        dxyzt TestXYT = new dxyzt();
                        while (F.Operator.nTestFind)
                        {
                            for (int n = F.Operator.nTestImageCnt; n < F.Operator.nTestImageFile.Length; n++)
                            {
                                //정지 버튼 클릭 시 탈출
                                if (CBit.Is[CBit.PushStop])
                                {
                                    F.Operator.nTestFind = false;
                                    break;
                                }
                                CCAM.TestImageView(F.Operator.nTestImageFile[F.Operator.nTestImageCnt]);
                                UTIL_.DELAY(500);
                                CBASIC.MatchResult(T.Manual, (int)eCAM.Mapping, iMANUAL.int_1, ref TestXYT, true);
                                UTIL_.DELAY(500);
                                F.Operator.nTestImageCnt++;
                            }
                            F.Operator.nTestFind = false;
                            break;
                        }
                        break;
                        #endregion "기타 옵션 기능 [1000~ n]"
                }
                UTIL_.DELAY(100);
                TOWER.Send_IDLE();
                bMF = false;
                CDO.ResetDoorLock();
                try
                {
                    if (iMANUAL.Num != 0 && iMANUAL.bLABEL) { DEF.manuallbSW.BackColor = Color.FromArgb(135, 135, 135); } //135, 135, 135
                    else if (iMANUAL.Num != 0 && iMANUAL.bBUTTON) { DEF.manualbtSW.BackColor = DEF.manualBackColor  /*Color.FromArgb(135, 135, 135)*/; }
                }
                catch (Exception Exp) { LogWR_.SaveLogException("ClsMANUAL->Run (" + iMANUAL.Num.ToString() + ")", Exp); }
                iMANUAL.bLABEL = false;
                iMANUAL.bBUTTON = false;
            }
        }

        #region "홈-동작"
        public bool ChkWater()
        {
            CBASIC.DicingWaterStatus((int)eSpindle.Sp1, false, false);
            CBASIC.DicingWaterStatus((int)eSpindle.Sp2, false, false);
            CBASIC.AllStage_WaterOff();
            return true;
        }
        public bool ChkInitialSensor() {
            bool bFlog = true;
            CW.ConfirmUser[CW.ProductRemove].msg = "";
            if (!CBASIC.AllVac(true)) {
                bFlog = false;
                CW.ConfirmUser[CW.ProductRemove].msg += "Check vacuum. all vacuum on check fail.";
            }
            if (!bDRYRUN) {
                if (CDI.Is[CDI.AI_STAGE1_WORK_VAC]) {
                    //bFlog = false;
                    //mWarn.Confirm_User[mWarn.cfProductRemove].msg += "Inital Sensor Fail : Stage1 Sheet Checking <AD 08>";
                }
                if (CDI.Is[CDI.AI_STAGE2_WORK_VAC]) {
                    //bFlog = false;
                    //mWarn.Confirm_User[mWarn.cfProductRemove].msg += "Inital Sensor Fail : Stage2 Sheet Checking <AD 10>";
                }
                if (CDI.Is[CDI.AI_SPINDLE_WORK_VAC]) {
                    //bFlog = false;
                    //mWarn.Confirm_User[mWarn.cfProductRemove].msg += "Inital Sensor Fail : Spinner Stage Sheet Checking <AD 12>";
                }
            }
            if (!CBASIC.AllVac(false)) {
                bFlog = false;
                CW.ConfirmUser[CW.ProductRemove].msg += "Check vacuum. all vacuum off check fail.";
            }
            return bFlog;
        } // 전체 홈 시작 전 센서 상태 확인.

        public bool InitialCylinder()
        {
            if (!C.Cleaner.SpinnerDn(th, "Init_SpinnerTableDown")) return false;
            if (!CBASIC.CloseCamShutter(th, "Init_CamShutterClose")) return false;
            return true;
        } // 모터 홈 잡기 전에 실린더 초기화
        public bool Initial_2stCyindler()
        {
            if (!CBASIC.CloseSpindleNCSCover(th, "InitSpindleNCSCoverClose")) return false;
            if (!CBASIC.CloesSpindleWheelCover(th, "InitSpindleWheelCoverClose")) return false;
            return true;
        } // 1차 모터 홈 잡고 피해야 할 실린더 있으면.

        public bool MachineInitialize() {
            DEF.AddMessage(th, "INITIAL CYLINDER !");
            if (!InitialCylinder()) return false;

            bAllHomeComplete = false;
            bInitialComplete = false;
            for (int i = 0; i < THREAD; i++) {
                UseThread[i] = true;
            } //디버깅 완료 후 쓰레드 활성화.
            for (int i = 0; i < CM.Cnt; i++) {
                CM.STS[i].bErrHome = false;
            }
            for (int i = 0; i < CM.Cnt; i++) {
                CM.STS[i].bHomeComplete = false;
            }
            LAB_.AllAlarmClear();
            UTIL_.DELAY(1000);
            for (int i = 0; i < CM.Cnt; i++) {
                if (CM.STS[i].bAlram && CM.enableHome[i]) {
                    CE.OnErrMotion(i, CE.eALARM);
                    LogWR_.AddLog("INITIALIZE : " + i.ToString() + " AXIS ALARM");
                    return false;
                }
            }
            LAB_.AllSvOn();
            DEF.AddMessage(th, "HOME FIRST !");
            if (!HOME_1st()) return false;
            DEF.AddMessage(th, "INITIAL SECOND CYLINDER !");
            if (!Initial_2stCyindler()) return false;

            //>>TEST 22.0830 HK.PARK
            if (CDI.Is[CDI.LDPicker_Material_Chk1]) { // 피커에 자재 있음!
                C.LDPicker.Vacuum(true, false);
            }
            DEF.AddMessage(th, "HOME SECOND !");
            if (!HOME_2nd()) return false;
            bAllHomeComplete = true;
            return true;
        }

        public bool HOME_1st()
        {
            if (eMCStatus != eMachineStatus.INITIAL) return false;
            LogWR_.AddLog("INITIALIZE : HOME_1st() START");
            int[] HOMELIST = {
                                  CM.AlignZ, CM.LDStacker, CM.ULDStacker,
                                  CM.SpindleZ1, CM.SpindleZ2, CM.LDPkZ, CM.ULDPkZ
                            };
            int cntHOME = HOMELIST.Length;
            for (int i = 0; i < cntHOME; i++)
            {
                CM.STS[HOMELIST[i]].strHome = "HOMMING...";
                LAB_.MT_HOME(HOMELIST[i]);
            }
            UTIL_.DELAY(1000);
            for (int i = 0; i < cntHOME; i++)
            {
                if (!CM.enableHome[HOMELIST[i]]) continue;
                if (!WRAP_.WAIT_HOME(HOMELIST[i])) return false;
            }
            UTIL_.DELAY(100);
            LogWR_.AddLog("INITIALIZE : HOME_1st() SUCCESS");
            return true;
        }
        public bool HOME_2nd()
        {
            if (eMCStatus != eMachineStatus.INITIAL) return false;
            LogWR_.AddLog("INITIALIZE : HOME_2st() START");
            int[] HOMELIST = {
                                CM.TableT1, CM.TableT2, CM.TableX1, CM.TableX2,
                                CM.SpindleY1, CM.SpindleY2, CM.AlignY, CM.Nozzle, CM.Spinner,
                                CM.LDPkY, CM.ULDPkY
                              };
            int cntHOME = HOMELIST.Length;
            for (int i = 0; i < cntHOME; i++)
            {
                if ((CM.AlignY == i) || (CM.SpindleY1 == i) || (CM.SpindleY2 == i)) CAXM.AxmCompensationEnable(i, 0);
                CM.STS[HOMELIST[i]].strHome = "HOMMING...";
                if (i == CM.Nozzle || i == CM.Spinner) UTIL_.DELAY(1);
                LAB_.MT_HOME(HOMELIST[i]);
            }
            UTIL_.DELAY(1000);
            for (int i = 0; i < cntHOME; i++)
            {
                if (!CM.enableHome[HOMELIST[i]]) continue; // 홈 스킵
                if (!WRAP_.WAIT_HOME(HOMELIST[i])) return false;
            }
            UTIL_.DELAY(100);
            LogWR_.AddLog("INITIALIZE : HOME_2st() SUCCESS");
            return true;
        }

        public bool GoMotorReadyPosition()
        {
            if (!MoveAllReadyPosition(th, "(MANAUL)ALL AXIS READY POSITION")) return false;
            if (!C.Cleaner.SpinnerUp(th, "Manual_SpinnerTableUp")) return false;
            return true;
        }

        public bool MoveAllReadyPosition(int tn, string comment)
        {
            if (!CBASIC.ChkRunMode(tn)) return false;
            int[] axis = { CM.LDStacker, CM.ULDStacker, CM.LDPkY, CM.LDPkZ, CM.ULDPkY, CM.ULDPkZ, CM.AlignY, CM.AlignZ, CM.TableX1, CM.TableT1, CM.TableX2, CM.TableT2, CM.SpindleY1, CM.SpindleZ1, CM.SpindleY2, CM.SpindleZ2, CM.Nozzle, CM.Spinner };

            //if (!CM.enableHome[CM.Spinner] && !CM.enableHome[CM.Nozzle]){
            //    axis = new int[] { CM.LDStacker, CM.ULDStacker, CM.LDPkY, CM.LDPkZ, CM.ULDPkY, CM.ULDPkZ, CM.AlignY, CM.AlignZ, CM.TableX1, CM.TableT1, CM.TableX2, CM.TableT2, CM.SpindleY1, CM.SpindleZ1, CM.SpindleY2, CM.SpindleZ2 };
            //}
            //else if (!CM.enableHome[CM.Spinner]){
            //    axis = new int[] { CM.LDStacker, CM.ULDStacker, CM.LDPkY, CM.LDPkZ, CM.ULDPkY, CM.ULDPkZ, CM.AlignY, CM.AlignZ, CM.TableX1, CM.TableT1, CM.TableX2, CM.TableT2, CM.SpindleY1, CM.SpindleZ1, CM.SpindleY2, CM.SpindleZ2, CM.Nozzle };
            //}
            //else if (!CM.enableHome[CM.Nozzle]){
            //    axis = new int[] { CM.LDStacker, CM.ULDStacker, CM.LDPkY, CM.LDPkZ, CM.ULDPkY, CM.ULDPkZ, CM.AlignY, CM.AlignZ, CM.TableX1, CM.TableT1, CM.TableX2, CM.TableT2, CM.SpindleY1, CM.SpindleZ1, CM.SpindleY2, CM.SpindleZ2, CM.Spinner };
            //}

            int[] pos = new int[axis.Length];
            double[] Toller = new double[axis.Length];
            bool[] OnlyStart = new bool[axis.Length];
            bool[] NoChange = new bool[axis.Length];
            bool[] DontStop = new bool[axis.Length];
            string[] cmds = new string[axis.Length];
            for (int i = 0; i < axis.Length; i++)
            {
                pos[i] = CM.pRdy;
                Toller[i] = 0.01;
                OnlyStart[i] = false;
                NoChange[i] = false;
                DontStop[i] = false;
                cmds[i] = "";
            }

            string sLocation = LogWR_.LogPos(axis, pos, "(ClsMANUAL)MoveAllReadyPosition");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, Toller, OnlyStart, NoChange, DontStop, cmds, sLog)) return false;
            C.Mapping.CamShutter(stBIT.Close);
            return true;
        }
        #endregion "홈-동작"

        public int RunThetaAlignTest(int tn, string comment, int iStage, int iCam, int iCh, bool bAlingMode, int iRepeatCnt)
        {
            //25.0522 center offset mark로는 할 수 없음. hk.park
            DEF.AddMessage(tn, comment);
            //두포인트 THETA ALIGN 검증 함수
            if (CMC.Is[CMC.ManualAlignPontYInterlockPitch] <= Math.Abs(CMC.Is[CMC.ThAlignStartY] - CMC.Is[CMC.ThAlignEndY]) || 1 >= Math.Abs(CMC.Is[CMC.ThAlignStartX] - CMC.Is[CMC.ThAlignEndX])) return -1;
            dxy CenterPos;
            double RtnTh;
            if ((iCam == (int)eCAM.Mapping) || (iCam == (int)eCAM.MappingLow))
            {
                iMANUAL.iMT1 = CM.AlignY;
                iMANUAL.iMT2 = CM.AlignZ;
                CenterPos.y = CM.DATA[CM.AlignY, CM.StageCenter[iStage]].Pos;
                CenterPos.x = CM.DATA[CM.StageX[iStage], CM.pMappingCam_StageCenter].Pos;
            }
            else if (iCam == (int)eCAM.Spindle1)
            {
                iMANUAL.iMT1 = CM.SpindleY1;
                iMANUAL.iMT2 = CM.SpindleZ1;
                CenterPos.y = CM.DATA[CM.SpindleY1, CM.StageCenter[iStage]].Pos;
                CenterPos.x = CM.DATA[CM.StageX[iStage], CM.pSpindle1Cam_StageCenter].Pos;
            }
            else
            {
                iMANUAL.iMT1 = CM.SpindleY2;
                iMANUAL.iMT2 = CM.SpindleZ2;
                CenterPos.y = CM.DATA[CM.SpindleY2, CM.StageCenter[iStage]].Pos;
                CenterPos.x = CM.DATA[CM.StageX[iStage], CM.pSpindle2Cam_StageCenter].Pos;
            }

            if (CM.AlignZ == iMANUAL.iMT2)
            {
                if (!C.Mapping.CheckMappingCamShutter(tn, "RunThetaAlignTest_MappingCamShutterOpen")) return -1;
            }
            double StartX, StartY, EndX, EndY;
            dxyz RtnResultStart = new dxyz();
            dxyz RtnResultEnd = new dxyz();
            double RtnResult_T = 0;
            iRepeatCnt = iRepeatCnt <= 0 ? 1 : iRepeatCnt;
            int StepIndex = 0;
            switch (iCam)
            {
                case (int)eCAM.Mapping:
                    StepIndex = 2;
                    break;
                case (int)eCAM.Spindle1:
                    StepIndex = 0;
                    break;
                case (int)eCAM.Spindle2:
                    StepIndex = 1;
                    break;
                case (int)eCAM.MappingLow:
                    StepIndex = 3;
                    break;
            }
            int nParaNum = CMD.Sp1CamMatchMode + (StepIndex * 20) + iCh;
            for (int i = 0; i < iRepeatCnt; i++)
            {
                VISION_.SelectCamera = iCam;
                if (bAlingMode)
                { //첫번째 마크 위치로 가서 매칭
                    if (!CBASIC.MoveTwoPointAlignTest(th, "Manual_MoveTowPointAlignTestFirstPos", iStage, iMANUAL.iMT1, iMANUAL.iMT2, CMC.Is[CMC.ThAlignStartX], CMC.Is[CMC.ThAlignStartY], CMC.Is[CMC.ThAlignStartZ], CMC.Is[CMC.ThAlignStartT])) return -1;
                    if (!CamProcess.Get_Find(tn, (int)CMD.Is[nParaNum], iCam, iCh, ref DEF.RstMaching, false)) break;
                }
                StartX = bAlingMode ? (DEF.RstMaching.x + CMC.Is[CMC.ThAlignStartX]) : CMC.Is[CMC.ThAlignStartX];
                StartY = bAlingMode ? (DEF.RstMaching.y + CMC.Is[CMC.ThAlignStartY]) : CMC.Is[CMC.ThAlignStartY];
                CMC.Is[CMC.ThAlignEndT] = CMC.Is[CMC.ThAlignStartT];
                if (bAlingMode)
                { //두번째 마크 위치로 가서 매칭
                    if (!CBASIC.MoveTwoPointAlignTest(th, "Manual_MoveTowPointAlignTestSecendPos", iStage, iMANUAL.iMT1, iMANUAL.iMT2, CMC.Is[CMC.ThAlignEndX], CMC.Is[CMC.ThAlignEndY], CMC.Is[CMC.ThAlignEndZ], CMC.Is[CMC.ThAlignEndT])) return -1;
                    if (!CamProcess.Get_Find(tn, (int)CMD.Is[nParaNum], iCam, iCh, ref DEF.RstMaching, false)) break;
                }
                EndX = bAlingMode == true ? (DEF.RstMaching.x + CMC.Is[CMC.ThAlignEndX]) : CMC.Is[CMC.ThAlignEndX];
                EndY = bAlingMode == true ? (DEF.RstMaching.y + CMC.Is[CMC.ThAlignEndY]) : CMC.Is[CMC.ThAlignEndY];

                bool SP2AlignCheck = false;
                if (iCam == (int)eCAM.Spindle2) SP2AlignCheck = true;

                cMATH.GetAlignment(StartX, StartY, EndX, EndY, CMC.Is[CMC.ThAlignStartT], CenterPos, ref RtnResultStart, ref RtnResultEnd, ref RtnResult_T, SP2AlignCheck); //THETA 값 구하기///회전변환
                if (bAlingMode)
                { //회전 변화 적용한 첫번째 위치로 가서 매칭
                    if (!CBASIC.MoveTwoPointAlignTest(th, "Manual_MoveTowPointAlignTestFirstPos", iStage, iMANUAL.iMT1, iMANUAL.iMT2, RtnResultStart.x, RtnResultStart.y, CMC.Is[CMC.ThAlignStartZ], RtnResult_T)) return -1;
                    if (!CamProcess.Get_Find(tn, (int)CMD.Is[CMD.Sp1CamMatchMode + iCam], iCam, iCh, ref DEF.RstMaching, false)) break;
                }
                StartX = bAlingMode == true ? (DEF.RstMaching.x + RtnResultStart.x) : RtnResultStart.x;
                StartY = bAlingMode == true ? (DEF.RstMaching.y + RtnResultStart.y) : RtnResultStart.y;

                if (bAlingMode)
                { //회전 변화 적용한 두번째 위치로 가서 매칭 
                    if (!CBASIC.MoveTwoPointAlignTest(th, "Manual_MoveTowPointAlignTestSecendPos", iStage, iMANUAL.iMT1, iMANUAL.iMT2, RtnResultEnd.x, RtnResultEnd.y, CMC.Is[CMC.ThAlignEndZ], RtnResult_T)) return -1;
                    if (!CamProcess.Get_Find(tn, (int)CMD.Is[CMD.Sp1CamMatchMode + iCam], iCam, iCh, ref DEF.RstMaching, false)) break;
                }
                EndX = bAlingMode == true ? (DEF.RstMaching.x + RtnResultEnd.x) : RtnResultEnd.x;
                EndY = bAlingMode == true ? (DEF.RstMaching.y + RtnResultEnd.y) : RtnResultEnd.y;

                RtnTh = cMATH.GetAlignment(StartX, StartY, EndX, EndY, RtnResult_T, CenterPos, ref RtnResultStart, ref RtnResultEnd, ref RtnResult_T, SP2AlignCheck); //THETA 값 구하기///회전변환   
                if (bAlingMode)
                {
                    if (CMC.Is[CMC.AngleSpec] > Math.Abs(RtnTh)) break;
                    else Debug.Print("RunThetaAlignTest Th result = " + RtnTh.ToString());
                }
                //성공이면 탈출 실패면 REPEAT COUNT 만큼 재실행 함.
                int[] iNumPara = { CMC.ThAlignStartX, CMC.ThAlignStartY, CMC.ThAlignEndX, CMC.ThAlignEndY, CMC.ThAlignStartT, CMC.ThAlignEndT };
                double[] dArrValue = new double[iNumPara.Length];
                dArrValue[0] = RtnResultStart.x;
                dArrValue[1] = RtnResultStart.y;
                dArrValue[2] = RtnResultEnd.x;
                dArrValue[3] = RtnResultEnd.y;
                dArrValue[4] = RtnResult_T;
                dArrValue[5] = RtnResult_T;
                for (int j = 0; j < iNumPara.Length; j++)
                {
                    FileWR_.WriteMCPara(iNumPara[j], dArrValue[j]);
                }
                CBit.Is[CBit.AlignReview] = true;
            }
            return 0;
        }

        public int Run1DCorrection(int tn, string comment, int iStage, int iCam)
        {
            double[] dRelativePosition = new double[1000];
            double[] dCorrection = new double[1000];

            string sFileName = string.Empty;
            double dFirstXpos = 0;
            double dFirstYpos = 0;
            double dFirstZpos = 0;
            double dFirstTpos = 0;
            int i1DState = 0;
            string sTime = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
            string sResult;

            if (iCam == (int)eCAM.Mapping)
            {
                sFileName = "MappingCam";
                iMANUAL.iMT1 = CM.AlignY;
                iMANUAL.iMT2 = CM.AlignZ;
                dFirstXpos = CMC.Is[CMC.Cal1DMappingCamStXStartPos[iStage]];
                dFirstYpos = CMC.Is[CMC.Cal1DMappingCamYStStartPos[iStage]];
                dFirstZpos = CMC.Is[CMC.Cal1DMappingCamZStStartPos[iStage]];
                dFirstTpos = CMC.Is[CMC.Cal1DMappingCamStTStartPos[iStage]];
                i1DState = iStage == (int)eTable.Stage1 ? (int)e1DState.MappingStage1 : (int)e1DState.MappingStage2;
                if (!C.Mapping.CheckMappingCamShutter(tn, "Run1DCorrection_MappingCamShutterOpen")) return -1;
            }
            else if (iCam == (int)eCAM.Spindle1)
            {
                if (!CBASIC.MoveSpindle(tn, eSpindle.Sp2, CM.pRdy, comment + "MoveSp2YZReadyPos")) return -2;
                sFileName = "Spindle1Cam";
                iMANUAL.iMT1 = CM.SpindleY1;
                iMANUAL.iMT2 = CM.SpindleZ1;
                dFirstXpos = CMC.Is[CMC.Cal1DSP1CamStXStartPos[iStage]];
                dFirstYpos = CMC.Is[CMC.Cal1DSP1CamYStStartPos[iStage]];
                dFirstZpos = CMC.Is[CMC.Cal1DSP1CamZStStartPos[iStage]];
                dFirstTpos = CMC.Is[CMC.Cal1DSP1CamStTStartPos[iStage]];
                i1DState = iStage == (int)eTable.Stage1 ? (int)e1DState.Spindle1Stage1 : (int)e1DState.Spindle1Stage2;
            }
            else if (iCam == (int)eCAM.Spindle2)
            {
                if (!CBASIC.MoveSpindle(tn, eSpindle.Sp1, CM.pRdy, comment + "MoveSp2YZReadyPos")) return -2;
                sFileName = "Spindle2Cam";
                iMANUAL.iMT1 = CM.SpindleY2;
                iMANUAL.iMT2 = CM.SpindleZ2;
                dFirstXpos = CMC.Is[CMC.Cal1DSP2CamStXStartPos[iStage]];
                dFirstYpos = CMC.Is[CMC.Cal1DSP2CamYStStartPos[iStage]];
                dFirstZpos = CMC.Is[CMC.Cal1DSP2CamZStStartPos[iStage]];
                dFirstTpos = CMC.Is[CMC.Cal1DSP2CamStTStartPos[iStage]];
                i1DState = iStage == (int)eTable.Stage1 ? (int)e1DState.Spindle2Stage1 : (int)e1DState.Spindle2Stage2;
            }

            if (dFirstYpos < 0)
            {
                if (!UTIL_.PrintMassage("1D 보정시 시작위치는 0보다 크게 하시오 !", false, true)) return 0;
            }

            sFileName = sFileName + "_" + ((eTable)iStage).ToString() + "_보정 시작 위치_" + sTime + ".txt";
            for (int i = 0; i < CMC.Is[CMC.Cal1DMarkCount]; i++)
            {
                int Checkmode = 0;
                dRelativePosition[i] = i * CMC.Is[CMC.Cal1DMarkPitch];
                if (!CBASIC.MoveCamView(tn, comment + "Manual_MoveStage" + (iStage + 1).ToString() + CM.Name[iMANUAL.iMT1] + "Cam_1DMarkViewPos", CM.StageX[iStage], iMANUAL.iMT1, iMANUAL.iMT2, CM.StageT[iStage], dFirstXpos, dFirstYpos + (i * CMC.Is[CMC.Cal1DMarkPitch]), dFirstZpos, dFirstTpos, true)) return -1;
                if (CBit.Is[CBit.Manual1DFirst]) return 0; // 초기위치 이송 

                while (UTIL_.WaitBit(tn, CBit.Manual1DStop, true, "일시정지면 대기")) ;
                if (CBit.Is[CBit.Manual1DClose]) break;
                CBit.Is[CBit.Manual1DRunning] = true;
                UTIL_.DELAY((int)CMC.Is[CMC.CalFindDelay]);
                if (0 != CBASIC.MatchResult(tn, iCam, DICING_.curCh, ref DEF.RstMaching, false)) Checkmode = 1;

                LogWR_.DebugPrint("[1D] Count / " + i.ToString() + " / MOVE Y" + iMANUAL.iMT1.ToString() + " / Offset Y" + DEF.RstMaching.y.ToString(), true);
                dCorrection[i] = DEF.RstMaching.y;
                F.Operator.Set_ChartPoint(i, DEF.RstMaching.y, Checkmode);

                sResult = "Y " + i.ToString("000") + " : " + DEF.RstMaching.y.ToString("0.000");
                //sResult = "X : " + dResultX.ToString("0.000") + etc.cspTab + "Y : " + dResultY.ToString("0.000") + etc.cspTab + "TH : " + dResultT.ToString("0.000");
                LogWR_.SaveLog_1DData(sFileName, sResult);
                if (CBit.Check(CBit.Manual1DStop)) return 0;
            }
            if (CBit.Check(CBit.Manual1DClose))
            {
                CBit.Is[CBit.Manual1DRunning] = false;
                if (CBit.Is[CBit.Manual1DFirst])
                {
                    if (!CBASIC.MoveCamView(tn, comment + "Manual_MoveStage" + (iStage + 1).ToString() + CM.Name[iMANUAL.iMT1] + "Cam_1DMarkViewPos", CM.StageX[iStage], iMANUAL.iMT1, iMANUAL.iMT2, CM.StageT[iStage], dFirstXpos, dFirstYpos + (0 * CMC.Is[CMC.Cal1DMarkPitch]), dFirstZpos, dFirstTpos, true)) return -1;
                }
                return 0;
            }
            if (!LAB_.GetComprmsation(iMANUAL.iMT1)) // 해당 축에 매핑이 선택이 안될때만 저장
                LogWR_.Save1DData(i1DState, iMANUAL.iMT1, (int)CMC.Is[CMC.Cal1DMarkCount], dFirstYpos, dRelativePosition, dCorrection); //1D보정값 저장 

            CBit.Is[CBit.Manual1DRunning] = false;
            return 0;
        }

        public int ManulHairLineCutting(int tn, string comment, int iCam, int iStage, int iSpindle, int mtCamY, int mtCamZ, int mtX, int mtY, int mtZ, int mtTh, double dSpindleRPM)
        {
            //현재 보고 있는 카메라 위치 
            double dFirstX = CM.STS[mtX].CurrentPosition;
            double dFirstY = CM.STS[mtCamY].CurrentPosition;
            double dFirstZ = CM.STS[mtCamZ].CurrentPosition;
            double dFirstT = CM.STS[mtTh].CurrentPosition;
            //다이싱Z 가공 높이
            double dDicingCutZRdy = CMC.Is[CMC.SpindleZDicingReadyPitch] <= 0 ? 10 : CMC.Is[CMC.SpindleZDicingReadyPitch];
            double dDicingCutZ;

            double dCamStageCenterX, dCamStageCenterY; //현재 보고 테이블의 센터 위치 
            double dDicingStageCenterX, dDicingStageCenterY;

            double[] dConTact = new double[2];
            double dDicingStartX, dDicingStartY;

            double dHirLineOffsetX;
            double dHirLineOffsetY;
            double isDepth = CMC.Is[CMC.HairLineCutDepth] <= 0.005 ? 1 : CMC.Is[CMC.HairLineCutDepth]; //헤어라인 뎁스
            double isCutPitch = CMC.Is[CMC.HairLineCutXPitch] <= 0 ? 5 : CMC.Is[CMC.HairLineCutXPitch];
            double isCutSpd = CMC.Is[CMC.HairLineCutXSpeed] <= 0 ? 10 : CMC.Is[CMC.HairLineCutXSpeed];
            double isCutDownSpd = CMD.Is[CMD.SlowDownZSpeed] <= 0 ? 10 : CMD.Is[CMD.SlowDownZSpeed];

            CBASIC.StageVac(iStage, true);
            //n초 대기 후 테이블 진공 센서 확인 ?
            if (!CDI.Is[CDI.StageWorkVac[iStage]])
            {
                //UTIL_.OnERROR(E.StageVacFail[iStage], 500);
                //return -1;
            }

            //현재 보고 있는 카메라 Y/Z Aixs 데이터
            if (iCam == (int)eCAM.Mapping)
            { //(Y20/Z4)
                dCamStageCenterX = CM.DATA[mtX, CM.pMappingCam_StageCenter].Pos;
            }
            else if (iCam == (int)eCAM.Spindle1)
            { //(Y10/Z12)
                dCamStageCenterX = CM.DATA[mtX, CM.pSpindle1Cam_StageCenter].Pos;
                if (!CBASIC.CloseCamShutter(tn, eSpindle.Sp1, comment + "CamShutterClose")) return -1;
            }
            else if (iCam == (int)eCAM.Spindle2)
            { //(Y22/Z13)
                dCamStageCenterX = CM.DATA[mtX, CM.pSpindle2Cam_StageCenter].Pos;
                if (!CBASIC.CloseCamShutter(tn, eSpindle.Sp2, comment + "CamShutterClose")) return -1;
            }
            else return -1;

            //현재 보고 있는 카메라 작업테이블 X/TH 데이터
            dCamStageCenterY = CM.DATA[mtCamY, CM.StageCenter[iStage]].Pos;
            dDicingStageCenterY = CM.DATA[mtY, CM.StageCenter[iStage]].Pos;

            //가공 SPINDLE Y/Z AXIS 데이터
            eCuttingMode sCuttingMode = iSpindle == (int)eSpindle.Sp1 ? eCuttingMode.Z1 : eCuttingMode.Z2;
            CBASIC.GetContactPos((eTable)iStage, (int)sCuttingMode, ref dConTact[0], ref dConTact[1]);
            dDicingCutZRdy = dConTact[iSpindle] - dDicingCutZRdy;
            if (iSpindle == (int)eSpindle.Sp1)
            { //(Y10/Z12)
                dDicingStageCenterX = CM.DATA[mtX, CM.pSpindle1Cam_StageCenter].Pos;
                dHirLineOffsetX = CMC.Is[CMC.StageSp1CamCutLineDistanceX[iStage]];
                dHirLineOffsetY = CMC.Is[CMC.StageSp1CamCutLineDistanceY[iStage]];
                if (iCam == (int)eCAM.Mapping)
                {
                    dDicingStartY = dFirstY + (dDicingStageCenterY - dCamStageCenterY) + dHirLineOffsetY; // 가공 시작 위치 Y
                }
                else
                {
                    dDicingStartY = dFirstY + (dDicingStageCenterY - dCamStageCenterY) + dHirLineOffsetY; // 가공 시작 위치 Y
                }
                if (!CBASIC.MoveSpindle(tn, eSpindle.Sp2, CM.pRdy, comment + "MoveSp2YZReadyPos")) return -2;
                dDicingCutZ = dConTact[iSpindle] - isDepth + CMC.Is[CMC.Sp1ContackOffset[iStage]];
            }
            else if (iSpindle == (int)eSpindle.Sp2)
            { //(Y11/Z13)               
                dDicingStageCenterX = CM.DATA[mtX, CM.pSpindle2Cam_StageCenter].Pos;
                dHirLineOffsetX = CMC.Is[CMC.StageSp2CamCutLineDistanceX[iStage]];
                dHirLineOffsetY = CMC.Is[CMC.StageSp2CamCutLineDistanceY[iStage]];
                if (iCam == (int)eCAM.Mapping)
                {
                    dDicingStartY = dDicingStageCenterY - (dFirstY - dCamStageCenterY) + dHirLineOffsetY;
                }
                else
                {
                    dDicingStartY = dFirstY + (dDicingStageCenterY - dCamStageCenterY) + dHirLineOffsetY;
                }
                if (!CBASIC.MoveSpindle(tn, eSpindle.Sp1, CM.pRdy, comment + "MoveSp1YZReadyPos")) return -2;
                dDicingCutZ = dConTact[iSpindle] - isDepth + CMC.Is[CMC.Sp2ContackOffset[iStage]];
            }
            else return -1;

            double dStartMagine = CMD.Is[CMD.StartMargine[iSpindle]];
            dDicingStartX = dFirstX + (dDicingStageCenterX - dCamStageCenterX) + dHirLineOffsetX - dStartMagine;  // 가공 시작 위치 X
            Iverter.Change_SpindleSpeed(iSpindle, (int)eRPM.Dicing, ref BLADE_.dSetRpm[iSpindle]); ////스핀들 회전
            if (!Iverter.ChkSpindleDicingRPM(iSpindle, dSpindleRPM, ref BLADE_.dSetRpm[iSpindle]))
            {
                return -1;
            } //스핀들 회전 상태 확인0
            UTIL_.DELAY(1000);
            LogWR_.DebugPrint("[HAIRLINE]" + ((eCAM)iCam).ToString() + "Cam " + ((eTable)iStage).ToString() + "/" + ((eSpindle)iSpindle).ToString() +
                "/DicingStartX=" + dDicingStartX.ToString() + "/DicingStartY=" + dDicingStartY.ToString() + "/DicingZRdy=" + dDicingCutZRdy.ToString() + "/DicingZ=" + dDicingCutZ.ToString() + "/Contact=" + dConTact.ToString(), true);

            if (!CBASIC.MoveCamView(tn, comment + "Manual_Move" + ((eTable)iStage).ToString() + CM.Name[mtCamY] + "CamHairlineViewPos", mtX, mtY, mtZ, mtTh, dDicingStartX, dDicingStartY, dDicingCutZRdy, dFirstT)) return -1;
            if (!CBASIC.DicingWaterStatus(iSpindle, true, false)) return -1;
            if (!CBASIC.MoveSpindleZ(tn, comment + "MoveSp" + (iSpindle + 1).ToString() + "ZCuttingDown", iSpindle, dDicingCutZ, isCutDownSpd)) return -1;
            //헤어라인컷은 무조건 다운컷으로 
            double dHairLineStartPos = CM.STS[mtX].CurrentPosition;
            double dEndMagine = CMD.Is[CMD.EndMargine[iSpindle]];
            if (!CBASIC.MoveStageDicingWorking(tn, comment + "MoveStage" + (iStage + 1).ToString(), (int)eDicingMode.Single, iStage, iSpindle, dHairLineStartPos, isCutPitch, isCutSpd, dEndMagine, (int)eSawingDir.Up)) return -1;
            if (!CBASIC.MoveSpindleZRdy(tn, comment + "MoveAllSpZReadyPos")) return -1;

            Iverter.Change_SpindleSpeed(iSpindle, (int)eRPM.Standard, ref BLADE_.dSetRpm[iSpindle]);
            CBASIC.DicingWaterStatus(iSpindle, false, false);
            if (iCam == (int)eCAM.Mapping)
            { //(Y20/Z4)     //맵핑 카메라 초기 위치 이송 
                C.Mapping.AirBlow(true);
            }
            else if (iCam == (int)eCAM.Spindle1)
            { //(Y10/Z12) //스핀들1 카메라 초기 위치 이송
                if (!CBASIC.OpenCamShutter(tn, eSpindle.Sp1, comment + "CamShutterOpen")) return -1;
            }
            else if (iCam == (int)eCAM.Spindle2)
            { //(Y11/Z13) //스핀즐2 카메라 초기 위치 이송
                if (!CBASIC.OpenCamShutter(tn, eSpindle.Sp2, comment + "CamShutterOpen")) return -1;
            }
            if (!CBASIC.MoveCamView(tn, comment + "Manual_Move" + ((eTable)iStage).ToString() + CM.Name[mtCamY] + "CamHairlineViewPos", mtX, mtCamY, mtCamZ, mtTh, dFirstX, dFirstY, dFirstZ, dFirstT)) return -1;
            CDbl.Is[CDbl.HairLinePosY[iSpindle]] = dDicingStartY;
            CBit.Is[CBit.HairlineSuccess] = true;
            return 0;
        }

        public int MappingCamCheckPointView(int tn, string comment, int iStage, bool bZMove)
        {
            //SPINDLE Z축 인터락?
            int x = iStage == (int)eTable.Stage1 ? CM.TableX1 : CM.TableX2;
            int t = iStage == (int)eTable.Stage1 ? CM.TableT1 : CM.TableT2;
            double dStageX = CMC.Is[CMC.CheckPointX[iStage]];
            double dStageT = CMC.Is[CMC.CheckPointT[iStage]];
            double dCamY = CM.DATA[CM.AlignY, CM.StageCheckPoint[iStage]].Pos;
            double dCamZ = CM.STS[CM.AlignZ].CurrentPosition;

            if (!C.Mapping.CheckMappingCamShutter(tn, comment + "MappingCamShutterOpen")) return -1;
            if (!CBASIC.MoveCamView(tn, comment + "_MoveStage" + (iStage + 1).ToString() + "MappingCamCheckPointViewPos", x, CM.AlignY, CM.AlignZ, t, dStageX, dCamY, dCamZ, dStageT)) return -1;
            if (bZMove)
            {
                if (!C.Mapping.MoveZ(tn, CM.StageCheckPoint[iStage], "", comment + "_Move" + ((eTable)iStage).ToString() + "MappingCamZCheckPointPos")) return -1;
            }
            return 0;
        }

        public int ManualDicingSpindleCamMarkView(int tn, string comment, int iCam, int iViewCam, int iStage, int iGroup, int ich, int iSpindle, int mtCamY, int mtX, int mtY, int mtZ, int mtT)
        {
            double dCamStageCenterX, dCamStageCenterY; //현재 보고 테이블의 센터 위치 
            double dDicingStageCenterX, dDicingStageCenterY;
            double dDicingCamX, dDicingCamY, dDicingCamZ, dDicingCamT;
            double dFirstX = CM.STS[mtX].CurrentPosition;   //현재 보고 있는 카메라 위치 
            double dFirstY = CM.STS[mtY].CurrentPosition;
            double dFocusPos = DICING_.Pos[iStage, iGroup, ich].Z[0];
            double dFocusOffset = 0;
            double LensOffsetX = CMC.Is[CMC.MappingHighLowScaleCamDistanceX];
            double LensOffsetY = CMC.Is[CMC.MappingHighLowScaleCamDistanceY];
            double LensOffsetZ = 0;
            bool bMappingZ = false;
            if (!CBit.Is[CBit.St1DicingStart] && !CBit.Is[CBit.St2DicingStart])
            {
                dFocusPos = CM.STS[CM.AlignZ].CurrentPosition; // 매핑 카메라 기준 카메라 위치
            }

            //현재 보고 있는 카메라 Y/Z Aixs 데이터
            if (iCam == (int)eCAM.Mapping) dCamStageCenterX = CM.DATA[mtX, CM.pMappingCam_StageCenter].Pos;
            else if (iCam == (int)eCAM.MappingLow) dCamStageCenterX = CM.DATA[mtX, CM.pMappingCam_StageCenter].Pos;
            else if (iCam == (int)eCAM.Spindle1) dCamStageCenterX = CM.DATA[mtX, CM.pSpindle1Cam_StageCenter].Pos;
            else if (iCam == (int)eCAM.Spindle2) dCamStageCenterX = CM.DATA[mtX, CM.pSpindle2Cam_StageCenter].Pos;
            else return -1;

            //현재 보고 있는 카메라 작업테이블 X/TH 데이터
            if (iStage == (int)eTable.Stage1)
            { //(X8/TH0)
                dCamStageCenterY = CM.DATA[mtCamY, CM.pStage1_Center].Pos;
                dDicingStageCenterY = CM.DATA[mtY, CM.pStage1_Center].Pos;
                dDicingCamT = CM.STS[CM.TableT1].CurrentPosition;
            }
            else if (iStage == (int)eTable.Stage2)
            { //(X9/TH1)
                dCamStageCenterY = CM.DATA[mtCamY, CM.pStage2_Center].Pos;
                dDicingStageCenterY = CM.DATA[mtY, CM.pStage2_Center].Pos;
                dDicingCamT = CM.STS[CM.TableT2].CurrentPosition;
            }
            else return -1;

            if (iViewCam == (int)eCAM.Mapping)
            { //이동하려는 카메라 조건 
                dDicingStageCenterX = CM.DATA[mtX, CM.pMappingCam_StageCenter].Pos;
                if (iSpindle == ((int)eSpindle.Sp1))
                {
                    dDicingCamY = dFirstY + (dCamStageCenterY - dDicingStageCenterY);
                }
                else
                {
                    if (iCam == iViewCam) dDicingCamY = dFirstY - (dDicingStageCenterY - dCamStageCenterY);
                    else dDicingCamY = dDicingStageCenterY - (dFirstY - dCamStageCenterY);
                }
                bMappingZ = true;
                if (!C.Mapping.CheckMappingCamShutter(tn, comment + "MappingCamShutterOpen")) return -1;
            }
            else if (iViewCam == (int)eCAM.MappingLow)
            { //이동하려는 카메라 조건 
                dDicingStageCenterX = CM.DATA[mtX, CM.pMappingCam_StageCenter].Pos + LensOffsetX;
                if (iSpindle == ((int)eSpindle.Sp1))
                {
                    dDicingCamY = dFirstY + (dCamStageCenterY - dDicingStageCenterY) + LensOffsetY;
                }
                else
                {
                    if (iCam == iViewCam) dDicingCamY = dFirstY - (dDicingStageCenterY - dCamStageCenterY) + LensOffsetY;
                    else dDicingCamY = dDicingStageCenterY - (dFirstY - dCamStageCenterY) + LensOffsetY;
                }
                if (!C.Mapping.CheckMappingCamShutter(tn, comment + "MappingCamShutterOpen")) return -1;
            }
            else if (iViewCam == (int)eCAM.Spindle1)
            {
                dFocusOffset = CMC.Is[CMC.MappingSp1CamStageFocusOffsetZ[iStage]];
                dDicingStageCenterX = CM.DATA[mtX, CM.pSpindle1Cam_StageCenter].Pos;
                dDicingCamY = dFirstY + (dCamStageCenterY - dDicingStageCenterY);
                if (!CBASIC.MoveSpindle(tn, eSpindle.Sp2, CM.pRdy, comment + "MoveSp2YZReadyPos")) return -2;
            }
            else
            { //Spindle2Cam
                dFocusOffset = CMC.Is[CMC.MappingSp2CamStageFocusOffsetZ[iStage]];
                dDicingStageCenterX = CM.DATA[mtX, CM.pSpindle2Cam_StageCenter].Pos;
                if (iSpindle == ((int)eSpindle.Sp1))
                {
                    dDicingCamY = dFirstY + (dCamStageCenterY - dDicingStageCenterY);
                }
                else
                {
                    if (iCam == iViewCam) dDicingCamY = dFirstY - (dDicingStageCenterY - dCamStageCenterY);
                    else dDicingCamY = dDicingStageCenterY - (dFirstY - dCamStageCenterY);
                }
                if (!CBASIC.MoveSpindle(tn, eSpindle.Sp1, CM.pRdy, comment + "MoveSp1YZReadyPos")) return -2;
            }

            if (iViewCam == (int)eCAM.MappingLow) LensOffsetZ = CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];
            dDicingCamZ = dFocusPos + dFocusOffset + LensOffsetZ;

            if (iSpindle == ((int)eSpindle.Sp1)) dDicingCamZ = INTERLOCK.SPZMoveInterLockCheck(iStage, iSpindle, dDicingCamZ, bMappingZ);
            else if (iSpindle == ((int)eSpindle.Sp2)) dDicingCamZ = INTERLOCK.SPZMoveInterLockCheck(iStage, iSpindle, dDicingCamZ, bMappingZ);

            dDicingCamX = dFirstX + (dDicingStageCenterX - dCamStageCenterX);
            LogWR_.DebugPrint("[HAIRLINE]" + ((eCAM)iCam).ToString() + "Cam " + ((eTable)iStage).ToString() + "/" + ((eSpindle)iSpindle).ToString() + "/DicingStartXPos=" + dDicingCamX.ToString() + "/DicingStartYPos=" + dDicingCamY.ToString(), true);
            LogWR_.DebugPrint("CurrentViewCam " + (eCAM)iViewCam + "_Move" + CM.Name[mtY] + "=FirstYPos=" + dFirstY.ToString() + ",CamStageCenterY=" + dCamStageCenterY.ToString() + ",DicingStageCenterY=" + dDicingStageCenterY.ToString() + ",DicingCamY=" + dDicingCamY.ToString(), true);

            double dZPos = dDicingCamZ;
            //if (mtZ != CM.AlignZ)  dZPos = CM.DATA[mtZ, CM.pRdy].Pos; //25.0131 HK.PARK WHY?? 

            if (CM.SoftData[mtX].CcwSoftLimit > dDicingCamX || CM.SoftData[mtX].CwSoftLimit <= dDicingCamX)
            {
                iMANUAL.Message = CM.Name[mtX] + " POSITION SOFT LIMIT OVER !" + ETC.NewLine + "RECHECK !";
                return -1;
            }
            if (CM.SoftData[mtCamY].CcwSoftLimit > dDicingCamY || CM.SoftData[mtCamY].CwSoftLimit <= dDicingCamY)
            {
                iMANUAL.Message = CM.Name[mtCamY] + " POSITION SOFT LIMIT OVER !" + ETC.NewLine + "RECHECK !";
                return -1;
            }
            if (CM.SoftData[mtZ].CcwSoftLimit > dZPos || CM.SoftData[mtZ].CwSoftLimit <= dZPos)
            {
                iMANUAL.Message = CM.Name[mtZ] + " POSITION SOFT LIMIT OVER !" + ETC.NewLine + "RECHECK !";
                return -1;
            }
            if (CM.SoftData[mtT].CcwSoftLimit > dDicingCamT || CM.SoftData[mtT].CwSoftLimit <= dDicingCamT)
            {
                iMANUAL.Message = CM.Name[mtT] + " POSITION SOFT LIIT OVER !" + ETC.NewLine + "RECHECK !";
                return -1;
            }

            if (!CBASIC.MoveCamView(tn, comment + "Move" + ((eTable)iStage).ToString() + CM.Name[mtCamY] + "CamMarkViewPos", mtX, mtCamY, mtZ, mtT, dDicingCamX, dDicingCamY, dZPos, dDicingCamT))
            {
                iMANUAL.Message = "NOT MOVING !";
                return -1;
            }
            if (mtZ != CM.AlignZ)
            {
                if (!CBASIC.MoveSpindleZ(tn, comment + "MoveSp" + (iSpindle + 1).ToString() + "Z", iSpindle, dDicingCamZ, 100))
                {
                    iMANUAL.Message = "NOT MOVING !";
                    return -1;
                }
            }
            return 0;
        }
    }
}