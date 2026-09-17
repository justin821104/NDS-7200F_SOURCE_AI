using LIB_.DEFINE;
using Object;

namespace NDS_7200E.SYSTEM
{
    public class CWarnning : DATA_
    {
        public void Run()
        {
            while (true)
            {
                if (gExit) return;
                UTIL_.DELAY(100);

                for (int i = 0; i < CW.ConfirmUser.Length; i++)
                {
                    if (!CW.ConfirmUser[i].useable) continue;
                    CW.ConfirmUser[i].num = i;
                    Set_ConfirmMessage(i);

                    if (CW.ConfirmUser[i].AfterReset && eMCStatus != eMachineStatus.ERRSTOP && bOnERROR) continue;
                    CW.ConfirmG = CW.ConfirmUser[i];
                    
                    LogWR_.SaveLogWarning(i, CW.ConfirmG.msg, "WARNNING");
                    //string temp = "null";
                    //if (CW.ConfirmG.msg != null) {
                    //    string[] lines = CW.ConfirmG.msg.Split('\n');
                    //    for (int n = 0; n < lines.Length; n++) {
                    //        temp += lines[n] + " ";
                    //    }
                    //}
                    //CW.ConfirmG.logs = temp;
                    //LogWR_.SaveMarsLog(CW.ConfirmG.thread, eLogTYPE.WAR, temp, "WARNNING");

                    UTIL_.DELAY(150);
                    bViewConfirm = true;
                    while (CW.ConfirmG.useable)
                    {
                        UTIL_.DELAY(20);
                        if (gExit) return;
                        if (!CW.ConfirmUser[i].useable && CW.ConfirmUser[i].TypeOk) CW.ConfirmG.useable = false;
                    }
                    CW.ConfirmUser[i] = CW.ConfirmG;
                }
            }
        }

        static public void Set_ConfirmMessage(int num)
        {
            string sLmsg;
            switch (num)
            {
                case CW.JobMiss:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "존재하지 않는 JOB 파일입니다." : "JOB FILE DOES NOT EXIST." + "PLEASE OPEN JOB";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.AllHomeFail:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "장비초기화에 실패하였습니다." : "INITIALIZE FAIL !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                //SpindleHairlineCheck
                case CW.LoadStack_Empty:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "공급 스택 쉬트 없음" : "Loading Stack Sheet Empty !" + ETC.NewLine + "STACKER SUPPLY BUTTON CLICK!";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.SafetyMode_NotManual:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "안전모드 스위치 티칭으로 전환 후 사용 하셔야 합니다." : "You must use the safe mode switch after switching to teaching !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.SafetyMode_NotAuto:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "안전모드 스위치 오토로 전환 후 사용 하셔야 합니다." : "You must use the safe mode switch after switching to auto !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.ChkDoor:
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.EndInitial:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "초기화 완료 되었습니다" : "INITIALIZE COMPLETE";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.ManualNotComplete:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "매뉴얼 동작 실패 하였습니다" : "Manual Run Not Finish";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.BladeUseCycleParaNotMatch:
                case CW.ManualRunFail:
                case CW.Intk_MappingCamZMove:
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.RunningMassage:
                case CW.Sheet_Vanish:
                    CW.ConfirmUser[num].msg = CStr.Is[CStr.Warn];
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.RunningMassage_Ok:
                case CW.StageSheetCheck:
                    CW.ConfirmUser[num].msg = CStr.Is[CStr.Warn];
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.LDPkrPreAlignFail:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "프리 얼라인 에러 발생 !" + ETC.CrLf + "Yes : 재검사 / No : 다음 동작 진행" : "PRE ALIGN FAIL !" + ETC.CrLf + "Yes : RE-INSPECTION / No : PASS";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.PickUpCleanerTableFail:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "스피너 테이블 쉬트 픽업 실패" + ETC.NewLine + "(YES = 다시 픽업 / NO = 스피너 테이블 쉬트 제거 후 스피너 테이블 진공 출력 OFF 후 진행)" : "SPINNER TABLE SHEET PICK-UP FAIL" + ETC.NewLine + "(YES = REPICK-UP /  NO = REMOVE SPINNER TABLE SHEET (SPINNDER TABLE VACUUM OUTPUT OFF))";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.CuttingLineInspection:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "컷팅 라인 검사" : "CUTTING LINE INSPECTION !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.LotEndProcess:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "LOT-END 진행 하시겠습니까 ?" + ETC.NewLine + "YES = LOT-END 처리 / NO = 소재 공급 요청" : "Do you want to proceed with the LOT-END ?" + ETC.NewLine + "YES : PROCESSING LOT-END. / NO : MATERIAL SUPPLY REQUEST.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;
                case CW.WorkEnd:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "LOT-END 작업 완료함" : "LOT-END Complete";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;

                case CW.JobCancelStage1:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "다이싱 테이블1 작업 취소 되었습니다. (테이블 위에 자재 제거 하시고 진공 SOL' OFF 후 다시 실행 하십시오.)" : "STAGE1 JOB CANCEL !(Restart after stage1 vacuum off)";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.JobCancelStage2:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "다이싱 테이블2 작업 취소 되었습니다. (테이블 위에 자재 제거 하시고 진공 SOL' OFF 후 다시 실행 하십시오.)" : "STAGE2 JOB CANCEL !(Restart after stage2 vacuum off)";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.ULDStackerDonwUpFail:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "언로더 스태커 TOP 감지 센서 감지 못하였습니다! " + ETC.NewLine + CM.Name[CM.ULDStacker] + " - > " + CM.PosName[CM.ULDStacker, CM.pTopChecking] + " 위치 확인 바랍니다. 해당 위치에서 언로더 스태커 TOP 센서 감지 되어 있어야 합니다." : "Unloader stacker Sheet top sensor not detected !" + ETC.NewLine + CM.Name[CM.ULDStacker] + " - > " + CM.PosName[CM.ULDStacker, CM.pTopChecking] + " location check!";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.LDPkr_SheetVanish:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "로더 피커 쉬트 중간에 사라짐 ! " + ETC.NewLine + "YES : 다시 확인 후 진행 / NO : 쉬트 다시 공급" : "Loading picker sheet vanish !" + ETC.NewLine + "YES : RECHECK / NO : RE-SUPPLY THE SHEET ";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.ULDPkr_SheetVanish:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "언로더 피커 쉬트 중간에 사라짐 ! " + ETC.NewLine + "YES : 다시 확인 후 진행 / NO : 쉬트 다시 공급" : "Loading picker sheet vanish !" + ETC.NewLine + "YES : RECHECK / NO : RE-SUPPLY THE SHEET ";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.CLEANER_SheetVanish:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "클리너 작업 중 쉬트 사라짐 ! " + ETC.NewLine + "YES : 다시 확인 후 진행 / NO : 쉬트 제거 (작업 취소) 후 진행" : "Cleaner table sheet vanish !" + ETC.NewLine + "YES : RECHECK / NO : REMOVE THE SHEET AND RUN AGAIN (CLEAN JOB CANCEL).";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.SpindleHairlineCheck:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "맵핑 카메라와 스핀들 카메라 헤어라인 확인 후 진행 하셔야 합니다." : "You must proceed after checking the hairline of the mapping cam and spindle cam !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.NotUseMappingCam:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "맵핑 카메라 스킵 상태 입니다 !" + ETC.NewLine + "YSE : 스킨 상태로 구동 / NO : 정지" : "NOT USE MAPPING ALIGN CAM !" + ETC.NewLine + "YES : MACHINE RUN / NO : MACHINE STOP ";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.DryRunMode:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "설비 드라이-런 모드 상태 입니다 !" + ETC.NewLine + "YES : 드라이-런 구동 / NO : 정지" : "DRY-RUN MODE !" + ETC.NewLine + "YES : MACHINE RUN / NO : MACHINE STOP ";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = false;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.NotUseMappingAlign:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "맵핑 얼라인 사용으로 저장 변경 후 진행 합니다. !" : "AUTO MAPPING ALING PARAMETER USE CHANGE !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.SelectDryRun:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "오버레이터 모드에서 드라이-런 구동 할 수 없습니다.." : "CAN NOT MACHINE RUN !" + ETC.NewLine + "DRY RUN MODE !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.ChuckNonResultInterlock:
                case CW.StageAngleSpecOut:
                    CW.ConfirmUser[num].msg = CStr.Is[CStr.Warn];
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.QualityChipSizeInspection:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "설비 칩사이즈 검사 정지시간이 오버 되었습니다." : "Quality - ChipSizeInspection !" + ETC.NewLine + "PLEASE CHECK THE CHIP SIZCE INSPECTION !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;

                case CW.NotAIEngineConfigFile:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "AI 엔진 config.ini 파일이 존재 하지 않습니다. AI 사용할 수 없습니다." : "AI ENGINE config.ini FILE DOES NOT EXIST !" + ETC.NewLine + "NOT AVAILABLE !";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;
                case CW.AIEngineProcessImageFiled:
                    CW.ConfirmUser[num].msg = CStr.Is[CStr.Warn];
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.SlitMeasureResultFail:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "소재 측정시 0값과 같거나 작은 값이 측정 되었습니다 !" : "BAR MEASURE RESULT FAIL! ";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;

                case CW.CleanerTableBarCheck:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "클리너 테이블 소재 있다고 판단함 테이블 위에 소재 제거 하십시오!" : "CLEANER TABLE BAR CHECK ! (TABLE REMOVE BAR!)";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;

                case CW.BladeUseCycleCheckFail:
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;

                case CW.BladeThicknessCheckNG:
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.Intk_ExposureSp1:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "스핀들1 EXPOSURE 값 확인 바랍니다. !" + ETC.NewLine + "실제 사용 가능 EXPOSURE값 보다 리미트 EXPOSURE 값 이 큽니다. " : "SPINDLE1 EXPOSURE VALUE CHECK (INTERLOCK CHECK)";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;

                case CW.Intk_ExposureSp2:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "스핀들2 EXPOSURE 값 확인 바랍니다. !" + ETC.NewLine + "실제 사용 가능 EXPOSURE값 보다 리미트 EXPOSURE 값 이 큽니다. " : "SPINDLE2 EXPOSURE VALUE CHECK (INTERLOCK CHECK)";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_END;
                    break;

                case CW.SkipStage1:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "작업 테이블 1 사용 할 수 없습니다. 작업 테이블1 스킵 후 진행 바랍니다." + ETC.NewLine + "현재 작업테이블1 X축 또는 T축 모터 스킵 상태 입니다." : "STAGE1 NOT USE. WORK STAGE1 SKIP !" + ETC.NewLine + "SKIP THE WORK STAGE1 BEFORE RUNNING.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.SkipStage2:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "작업 테이블 2 사용 할 수 없습니다. 작업 테이블2 스킵 후 진행 바랍니다." + ETC.NewLine + "현재 작업테이블2 X축 또는 T축 모터 스킵 상태 입니다." : "STAGE2 NOT USE. WORK STAGE1 SKIP !" + ETC.NewLine + "SKIP THE WORK STAGE2 BEFORE RUNNING.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.NotUseSpindle1:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "스핀들1 사용 할 수 없습니다. 다이싱 레스피 확인 바랍니다." + ETC.NewLine + "현재 스핀들1 Y축 또는 Z축 모터 스킵 상태 입니다." : "SPINDLE1 NOT USE. DICING RECIPE CHECKING !" + ETC.NewLine + "YOU HAVE TO SET THE CUTTING MODE IN DICING RECIPE AND RUN IT AGAIN.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.NotUseSpindle2:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "스핀들2 사용 할 수 없습니다. 다이싱 레스피 확인 바랍니다." + ETC.NewLine + "현재 스핀들2 Y축 또는 Z축 모터 스킵 상태 입니다." : "SPINDLE2 NOT USE. DICING RECIPE CHECKING !" + ETC.NewLine + "YOU HAVE TO SET THE CUTTING MODE IN DICING RECIPE AND RUN IT AGAIN.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.SkipCleaner:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "클리너 사용 할 수 없습니다. 클리너 스킵 후 진행 바랍니다." + ETC.NewLine + "현재 노즐 모터와 스피너 모터 스킵 상태입니다." : "CLANER NOT USE. CLANER SKIP" + ETC.NewLine + "SKIP THE CLEANER BEFORE RUNNING.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.SkipLDStacker:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "로더 스태커축 미사용 선택 되어 있어 구동 할 수 없습니다." + ETC.NewLine + "모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다." : "THE MACHINE CANNOT BE DRIVEN WITH THE LOADER STACKER AXIS DISABLED SELECTION." + ETC.NewLine + "THIS MOTOR IS NOT IN USE.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.SkipULDStacker:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "언로더 스태커축 미사용 선택 되어 있어 구동 할 수 없습니다." + ETC.NewLine + "모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다." : "THE MACHINE CANNOT BE DRIVEN WITH THE UNLOADER STACKER AXIS DISABLED SELECTION." + ETC.NewLine + "THIS MOTOR IS NOT IN USE.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.SkipAlign:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "맵핑 카메라축 미사용 선택 되어 있어 구동 할 수 없습니다." + ETC.NewLine + "모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다." : "THE MACHINE CANNOT BE DRIVEN WITH THE MAPPING ALIGN AXIS DISABLED SELECTION." + ETC.NewLine + "THIS MOTOR IS NOT IN USE.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.SkipLDPicker:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "로더피커축 미사용 선택 되어 있어 구동 할 수 없습니다." + ETC.NewLine + "모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다." : "THE MACHINE CANNOT BE DRIVEN WITH THE LOADER PICKER AXIS DISABLED SELECTION." + ETC.NewLine + "THIS MOTOR IS NOT IN USE.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                case CW.SkipULDPicker:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "언로더피커축 미사용 선택 되어 있어 구동 할 수 없습니다." + ETC.NewLine + "모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다." : "THE MACHINE CANNOT BE DRIVEN WITH THE UNLOADER PICKER AXIS DISABLED SELECTION." + ETC.NewLine + "THIS MOTOR IS NOT IN USE.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;

                case CW.ReCheckLoadingBar:
                    sLmsg = MCLanguage == (int)eLanguage.Korea ? "로더 스태커 상부 바 유무 센서 감지 못했는데 픽업 진행." + ETC.NewLine + "스태커 상부 바 센서 상태 확인 바랍니다.!" : "CHECK LOADER PICKER BAR PIC-UP." + ETC.NewLine + "CHECK STACKER TOP BAR CHECK SENSOR.";
                    CW.ConfirmUser[num].msg = sLmsg;
                    CW.ConfirmUser[num].TypeOk = true;
                    CW.ConfirmUser[num].AfterReset = false;
                    CW.ConfirmUser[num].bz = CDO.TOWER_BZ_ERROR;
                    break;
                default:
                    break;
            }
        }
    }
}