using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public struct Point2 { public double X, Y; public Point2(double x, double y) { X = x; Y = y; } }

    public class CLDPicker : CBASIC {
        private readonly int th = T.LDPicker;
        private Stopwatch tStamp;
        private eTable isLDStage;
        public bool PreAlignOk = false;
        public int PicCheckCnt = 0;
       
        public void RUN() {
            while (true) {
                UTIL_.DELAY(10);
                if (gExit) return;
                if (eMCStatus != eMachineStatus.AUTO) continue;
                while (UTIL_.WaitBit(th, CBit.LoadingStop, true, "SHEET LOADING STOP")) ;

                Tact();
                Proc_WaferPkr("LOADER PICKER SHEET PICK AND PLACE");
                Tact(false);
            }
        } // 로더 피커 메인 스레드

        public int Proc_WaferPkr(string comment) {
            LogClass(th, comment, "START");
            PicCheckCnt = 0;
        RetryLoading:
            while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
            while (UTIL_.WaitBit(th, CBit.LDStackerMask, false, "WAIT - LOADER SHEET WAITING FOR SUPPLY")) ;
            LOT.Info[th].Index = LOT.Info[T.LDStacker].Index;
            LOT.SendInfo(T.LDStacker, th);
            LOT.Info[th].LoadingStart = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            while (!PickUp("SheetPickUp")) {
                CBit.Set(th, CBit.LDStackerMask, false, "RETRAY - LOADER PICK-UP FAIL - LOADER STACKER SHEET RETRY SUPPLY REQUEST");
                goto RetryLoading;
            } 
            PicCheckCnt++;
            if (CBit.Is[CBit.ChkMesFirstAutoRun] && (CInt.Is[CInt.InCnt] == 0 || CInt.Is[CInt.InCnt] == 1)) {
                CBit.Set(th, CBit.MesSendFirstAutoRun, true, "MES 시작시 초기 동작 체크");
                CBit.Is[CBit.ChkMesFirstAutoRun] = false;
                UTIL_.DELAY(1000);
            }
            F.SecsGem.BarProcess_Start();
            CBit.Set(th, CBit.LDPkrMask, CBit.LDStackerMask, true, false, "FINISH - LOADER PICKER SHEET PICK-UP");
            CBit.Is[CBit.MonLDPkr] = true;
            while (UTIL_.WaitBit(th, CBit.LDStackerDicingWait, true, "WAIT - BLADE LIFE OVER WARNNING!")) ;
        LoadingSheetFail:
            while (UTIL_.WaitBit(th, CBit.ULDPkrUnloding, true, "WAIT - UNLOADER PICKER MOVING")) ;
            CBit.Set(th, CBit.LDPkrLoading, true, "LOADER PICKER MOVING FLOG ON - WORK SHEET THISKNESS MEASURE AND PRE ALIGN");
            if (!ThisknessMeasuremet("SHEET THISKNESS MEASUREMENT")) {
                while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
                CE.On(CE.eThisknessMeasuremetFail);
                CBit.Set(th, CBit.LDPkrLoading, CBit.LDPkrMask, false, false, "SHEET 2ex CHECK FAIL. RETRAY LOADER PICKER SHEET PICK-UP PROCESS");
                if (!CDI.Is[CDI.LDPicker_Material_Chk1]) goto RetryLoading; //소재 없으면 처음부터 다시 픽업 하려 감                
                goto LoadingSheetFail; //두매 감지 다시 측정하려 감
            }
            if (!PreAlign("SHEET PRE-ALIGN")) goto RetryLoading;
         RePlace:
            if (!CBit.Is[CBit.Stage1SheetInReq] && !CBit.Is[CBit.Stage2SheetInReq]) { //작업 테이블1/2 받을 준비 안되어 있으면 대기 위치로 이송하여 대기 (안그러면 충돌)
                while (!MoveY(th, CM.pRdy, "", "MoveLDPkrYReadyPos")) ;
                CBit.Set(th, CBit.LDPkrLoading, false, "LOADER PICKER MOVING FLOG OFF - WORK SHEET THISKNESS MEASURE AND PRE ALIGN");
                while (UTIL_.WaitBit(th, CBit.Stage1SheetInReq, CBit.Stage2SheetInReq, false, false, "WAIT - WORK TABLE REQUST SIGNAL ON", stBIT.AND)) ;
            }
            if (CBit.Is[CBit.Stage1SheetInReq]) isLDStage = eTable.Stage1;
            else isLDStage = eTable.Stage2;
            while (UTIL_.WaitBit(th, CBit.ULDPkrUnloding, true, "WAIT - UNLOADER PICKER MOVING")) ;
            CBit.Set(th, CBit.LDPkrLoading, true, "LOADER PICKER MOVING FLOG ON - PLACE TABLE");
            CBit.Set(th, CBit.LDPkrLoadingStage[(int)isLDStage], true, "LOADER PICKER PLACE MOVING FLOG ON - PLACE TABLE" + ((int)isLDStage + 1).ToString());

            if ((CMD.Is[CMD.SpCamStandardMarkSerching] == (int)eSpCam.First) && CBit.Is[CBit.FirstAutoRun]) {
                CBit.Set(th, CBit.FirstAutoRun, false);
                CBit.Set(th, CBit.St1ChuckCenterAutoCheck, true, CBit.St2FirstAutoRun, true);
            }
            if (CMD.Is[CMD.SpCamStandardMarkSerching] == (int)eSpCam.All) {
                CBit.Set(th, CBit.FirstAutoRun, false, CBit.MappingWait, true);
            }
            if (CMC.Is[CMC.SkipStage[(int)isLDStage]] == (int)eUSE.Skip) {
                CBit.Set(th, CBit.StageSheetInReq[(int)isLDStage], false, "SKIP - STAGE" + ((int)isLDStage + 1).ToString() + " TABLE NOT USE");
                goto RePlace;
            }

            while (!MoveY(th, CM.PlcStage[(int)isLDStage], "", "MoveLDPkrYStage" + ((int)isLDStage + 1).ToString() + "PlacePos")) ;
            if (!Place("SheetPlace" + isLDStage.ToString(), (int)isLDStage)) goto RetryLoading;
            LOT.Info[th].LoadingEnd = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            TimeSpan LDTact = DateTime.Parse(LOT.Info[th].LoadingEnd) - DateTime.Parse(LOT.Info[th].LoadingStart);
            LOT.Info[th].LoadingTact = LDTact.ToString(@"hh\:mm\:ss\.fff");
            if (CDO.Is[CDO.StageWork1Vac[(int)isLDStage]]) {
                //F.SecsGem.BarProcess_Start();
                CBit.Set(th, CBit.StageSheetInReq[(int)isLDStage], false, "STAGE" + ((int)isLDStage + 1).ToString() + " SHEET SUPPLY COMPLETE");
            }
            LogWR_.SaveRunProductOut("[" + CInt.Is[CInt.RunningCout].ToString() + "] Product-In !", "");

            bool LifeCheck = true;
            if (!CheckExposure(false)) LifeCheck = false; //블레이드 사용량 오버시 다음 소재 투입 금지
            if (!LifeCheck) CBit.Is[CBit.LDStackerDicingWait] = true; // 다이싱 1,2번 스테이지에 소재 있으면 더이상 로더 피커 들기 금지 

            while (!MoveY(th, CM.pRdy, "", "MoveLDPkrYReadyPos")) ;
            CBit.Set(th, CBit.LDPkrLoading, false, "LOADER PICKER SHEET SUPPLY COMPETE");
            CBit.Set(th, CBit.LDPkrLoadingStage[(int)isLDStage], CBit.LDPkrMask, false, false, "LOADER PICKER PLACE MOVING FLOG OFF - PLACE TABLE" + ((int)isLDStage + 1).ToString() + "SHEET SUPPLY COMPETE");
            if (!LifeCheck) {
                if (CBit.Is[CBit.Stage1SheetInReq] && CBit.Is[CBit.Stage2SheetInReq]) {
                    if (CheckExposure(true)) UTIL_.DELAY(10);
                } // 다이싱 1,2번 스테이지에 소재 없으면 블레이드 알람                   
            }
            PicCheckCnt = 0;
            LogClass(th, comment, "END");
            return 0;
        } //로더 피커 SEQ 함수

        public bool PickUp(string comment) {
            if (CDI.Is[CDI.LDPicker_Material_Chk1] && !bDRYRUN) {
                Vac(true);
                while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                //VACUUM 센서 확인 필요!!! - 26.0123 HK.PARK (구형은 진공 센서 없음! - 그래서 옵션 처리 사용 유무로...) 
                if (CMC.Is[CMC.UseLDPkrVacuumCheck] == (int)eUSE.Use) {
                    if (!CDI.Is[CDI.AI_LD_PK_VAC]) {
                        if (PicCheckCnt >= 2) {
                            CE.On(CE.emsLDPkrPicUpFail);
                            PicCheckCnt = 0;
                            UTIL_.DELAY(500);
                            return false;
                        }
                    }
                }
                else {
                    if (PicCheckCnt >= 2) {
                        CE.On(CE.emsLDPkrPicUpFail);
                        PicCheckCnt = 0;
                        UTIL_.DELAY(500);
                        return false;
                    }
                }
                goto PICKUP_PASS;
            } //픽업 하려고 하는데 피커 쉬트 감지 하고 있음! (여기서 픽업 못했는데 계속 로더 피커 바 유무 센서가 들어와있으면 무한루프 발생함!!!) - 26.0123
            LogClass(th, comment, "START", true);
            int RetrayCnt = Convert.ToInt32(CMC.Is[CMC.StackerRepeatCount] - 1);
            if (RetrayCnt < 1) RetrayCnt = 1;
            for (int i = 0; i < RetrayCnt; i++) {
                while (!MoveZ(th, CM.pPic_LD, "", "MoveLDPkrZLDStackerPicUpPos")) ;
                Vac(true);
                while (!MoveZ(th, CM.pPic_LD, "offset=-10", "MoveLDPkrZUpPos")) ;
                if (CDI.Is[CDI.LDPicker_Material_Chk1]) break;
                else {
                    if (bDRYRUN) break;
                    // 로더 스태커 현재 위치에서 +0.5mm씩 up함.
                    double LDStackerZ = CM.STS[CM.LDStacker].CurrentPosition;
                    while (!C.LDStacker.MoveZ(th, LDStackerZ, 0.5, "LDStacker current position add 0.5 pitch")) ;
                }
            }
            if (CMC.Is[CMC.LDPkrPicBarUpDownCount] > 0) {
                while (!MoveZ(th, CM.pPic_LD, "offset=-10", "MoveLDPkrZUpPos")) ;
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
                        while (!MoveZ(th, CM.pCAL_, "", "BarChecking Down")) ;
                        CM.DATA[CM.LDPkZ, CM.pCAL_].Pos = dUpPos;
                        while (!MoveZ(th, CM.pCAL_, "", "BarChecking Up")) ;
                    }
                }
            } // 2매 이상 픽업 해서 털기 추가함.
            while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
            UTIL_.DELAY((int)CMC.Is[CMC.LDPickPicUpDelay]);

        PICKUP_PASS:
            if (!CDI.Is[CDI.LDPicker_Material_Chk1] && !bDRYRUN) { //잡았는지 확인
                //LogClass(th, comment, "FAIL", true);
                CE.On(CE.eLDPkrFilmCheck1Fail);
                return false;
            }
            //LOT.SendInfo(T.LDStacker, th); // 전체를 전달하면 안됨! 바코드 추가되면 바코드만!
            LogClass(th, comment, "END", true);
            return true;
        }//로더 피커 픽업 동작 함수

        public bool Place(string comment, int nStage) {
            LogClass(th, comment, "START", true);
        ReCheck_Sheet:
            if (!CDI.Is[CDI.LDPicker_Material_Chk1]) {
                if (!bDRYRUN) {
                    int delayCnt = 0;
                    int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                    CW.View(th, CW.LDPkr_SheetVanish);
                    ChkWarnning("Loading picker sheet vanish !"); 
                    while (UTIL_.WaitWarning(th, CW.LDPkr_SheetVanish, "SHEET 중간에 사라짐")) {
                        if (eMCStatus == eMachineStatus.AUTO) {
                            if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                if (WaitingTime <= delayCnt) {
                                    if (CW.ConfirmUser[CW.LDPkr_SheetVanish].useable) { 
                                        DEF.SetWarningEvent(eWarResult.Yes);
                                        UTIL_.DELAY(500);
                                        CE.On(CE.eLDPkrFilmCheck1Fail);
                                        goto ReCheck_Sheet;
                                    }
                                }
                                delayCnt++;
                            }
                        }
                    };
                    ChkWarnningReset();
                    if (CW.ConfirmUser[CW.LDPkr_SheetVanish].result) goto ReCheck_Sheet;
                    else {
                        CBit.Is[CBit.MonLDPkr] = false;
                        while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                        while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
                        CBit.Set(th, CBit.LDPkrLoading, CBit.LDPkrMask, false, false, "LOADER PICKER MOVING FLOG OFF");
                        LogClass(th, comment, "END", true); //FAIL -> END 변경 쉘록로그에서 에러 발생함 !
                        return false;
                    }
                }
            }
            GetAlignOffset_2((eTable)nStage);
        ReCheckStage:
            while (!MoveSheetLoading(th, (eTable)nStage, DEF.PreAlignResult, "MoveSheetLoadingTo" + ((eTable)nStage).ToString() + "(AddPreAlign)")) ;
            if (CMC.Is[CMC.UseStagePlaceSheetCheck] == (int)eUSE.Use) {
                StageVac(nStage, true);
                if (bStageBarChkVac[nStage]) {
                    StageVac(nStage, false);
                    if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = ((eTable)nStage).ToString() + " SHEET 공급 전 테이블 진공 센서 감지 테이블 위 쉬트 제거 하십시오.";
                    else CStr.Is[CStr.Warn] = ((eTable)nStage).ToString() + " VACUUM SENSOR SENSING SHEET REJECT";
                    CW.View(th, CW.StageSheetCheck);
                    ChkWarnning(CStr.Is[CStr.Warn]);
                    int delayCnt = 0;
                    int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                    while (UTIL_.WaitWarning(th, CW.StageSheetCheck, "LOADER PICKER PLACE 전 작업테이블 진공 센서 감지됨")) {
                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                            if (WaitingTime <= delayCnt) {
                                if (CW.ConfirmUser[CW.StageSheetCheck].useable) {
                                    DEF.SetWarningEvent(eWarResult.Ok);
                                    UTIL_.DELAY(100);
                                }
                            }
                            delayCnt++; //1msec
                        }
                    };
                    ChkWarnningReset();
                    goto ReCheckStage;
                }
                StageVac(nStage, false);
            }
            while (!MoveZ(th, CM.PlcStage[nStage], "", "MoveLDPkrZ" + ((eTable)nStage).ToString() + "PlacePos")) ;
            CBit.Is[CBit.MonLDPkr] = false;
            StageVac(nStage, true); 
            Vac(false);
            while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
            eDetail eStage = nStage == (int)eTable.Stage1 ? eDetail.Stage1 : eDetail.Stage2;
            LogWR_.SaveLogDetailStageVac(eStage, "Load", CAI.Measure[CAI.StageWorkVac[nStage]].ToString("N3")); //로그 추가
        ReTrayChecking:
            if (!bDRYRUN) {
                if (!CDO.Is[CDO.StageWork1Vac[nStage]] || !CDI.Is[CDI.StageWorkVac[nStage]]) {
                    CE.On(CE.StageVacFail[nStage]);
                    goto ReTrayChecking;
                }
            }
            while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
            LogClass(th, comment, "END", true);
            return true;
        }//로더 피커 플레이스 동작 함수

        public bool ThisknessMeasuremet(string comment) {
            if (CMC.Is[CMC.UseThicknessMEasure] == (int)eUSE.NotUse || bDRYRUN) return true;
            DEF.AddMessage(th, comment);
            while (!MoveXZ(th, CM.pSheetCheck, "", "MoveLDPkrXZSheet2eaCheckPos")) ;
            if (bDRYRUN) return true;
            UTIL_.DELAY(500);
            double Thickness = CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness];
            double dPercent = (Thickness * CMD.Is[CMD.LDSheetOverPitch]) / 100;
            double dOverPitch = CMD.Is[CMD.SheetPitch] + dPercent;
            if (CAI.Volt[CAI.ChkMATERIAL_2EA] >= 5.0 || CAI.Conv[CAI.ChkMATERIAL_2EA] > dOverPitch) return false;
            return true;
        } //두께 측정 동작 함수

        public void LightPreAlign() {
            if (CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use) {
                VISION.LightingController.SetLight(eCamLight.PreAlign1, (int)CMC.Is[CMC.PreAlignLightC], false, 0);
                VISION.LightingController.SetLight(eCamLight.PreAlign2, (int)CMC.Is[CMC.PreAlignLightS], false, 0);
            }
            else {
                VISION.LightingController.SetLight(eCamLight.PreAlign1, 0, false, 0);
                VISION.LightingController.SetLight(eCamLight.PreAlign2, 0, false, 0);
            }
        }
        public void GetAlignOffset_2(eTable stage) {
            if (CMC.Is[CMC.UsePreAlign] == (int)eUSE.Use && PreAlignOk) DEF.GetPkgCal(stage);
            else {
                DEF.PreAlignResult.x = 0;
                DEF.PreAlignResult.y = 0;
                DEF.PreAlignResult.t = 0;
            }
        }
        public bool PreAlign(string comment) {
            IniPreAlignValue(); //NEW!
            if (bDRYRUN || (CMC.Is[CMC.UsePreAlign] == (int)eUSE.NotUse)) {
                while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                return true;
            }
            DEF.AddMessage(th, comment);

            //NEW
            if (!CDI.Is[CDI.LDPicker_Material_Chk1]) { //소재 없으면 스택커로 가서 파 다시 픽업
                while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
                CBit.Set(th, CBit.LDPkrLoading, CBit.LDPkrMask, false, false, "LOADER PICKER MOVING FLOG OFF");
                return false;
            }
            
        Retray1:
            int WarDelayCnt = 0;
            int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);

            string cmds = "offset=-" + (CDbl.Is[CDbl.ProductSizeX] / 2).ToString();
            while (!MoveXZ(th, CM.pCenterPreCam, cmds, "MoveLDPkrXZPreAlignPos1")) ;
            if (!FindPreAlign(th, ePreAlign.First, ref DEF.PreAlign, ref DEF.PreAlingPxl)) {
                if (!CDI.Is[CDI.LDPicker_Material_Chk1]) { //소재 없으면 처음부터
                    while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                    while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
                    CBit.Set(th, CBit.LDPkrLoading, CBit.LDPkrMask, false, false, "LOADER PICKER MOVING FLOG OFF");
                    CE.On(CE.ePreAlignFail);//에러 추가 중간에 소재 사라짐 확인 후 구동!
                    return false;
                }
                CW.View(th, CW.LDPkrPreAlignFail);
                ChkWarnning("PRE ALIGN FAIL!");
                while (UTIL_.WaitWarning(th, CW.LDPkrPreAlignFail, "프리 얼라인 에러")) {
                    if (eMCStatus == eMachineStatus.AUTO) {
                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                            if (WaitingTime <= WarDelayCnt) {
                                if (CW.ConfirmUser[CW.LDPkrPreAlignFail].useable) {
                                    DEF.SetWarningEvent(eWarResult.Yes);
                                    UTIL_.DELAY(500);
                                    CE.On(CE.emsPreAlignFail);
                                }
                            }
                            WarDelayCnt++;
                        }
                    }
                };
                ChkWarnningReset();
                if (bMF) return false;
                if (!CW.ConfirmUser[CW.LDPkrPreAlignFail].result) {
                    IniPreAlignValue();
                    goto NextMove;
                }
                goto Retray1;
            }
            DEF.PreAlign1.x = Math.Round(0 + DEF.PreAlign.x, 4);
            DEF.PreAlign1.y = Math.Round(LAB_.GetActPos(CM.LDPkY) + DEF.PreAlign.y, 4);
            DEF.PreAlign1.t = Math.Round(0 + DEF.PreAlign.t, 4);
            DEF.PreAlign1Pxl.x = DEF.PreAlingPxl.x;

            DEF.GetPreAlign1.x = Math.Round(DEF.PreAlign.x, 4);
            DEF.GetPreAlign1.y = Math.Round(DEF.PreAlign.y, 4);
            DEF.GetPreAlign1.t = Math.Round(DEF.PreAlign.t, 4);
            DEF.GetPreAlignPos1_Y = LAB_.GetActPos(CM.LDPkY);

        Retray2:
            WarDelayCnt = 0;
            if (!CDI.Is[CDI.LDPicker_Material_Chk1]) { //소재 없으면 스택커로 가서 파 다시 픽업
                while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
                CBit.Set(th, CBit.LDPkrLoading, CBit.LDPkrMask, false, false, "LOADER PICKER MOVING FLOG OFF");
                return false;
            }
            cmds = "offset=" + (CDbl.Is[CDbl.ProductSizeX] / 2).ToString();
            while (!MoveXZ(th, CM.pCenterPreCam, cmds, "MoveLDPkrXZPreAlignPos2")) ;
            if (!FindPreAlign(th, ePreAlign.Second, ref DEF.PreAlign, ref DEF.PreAlingPxl)) {
                if (!CDI.Is[CDI.LDPicker_Material_Chk1]) { //중간에 소재 사라짐
                    while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
                    while (!MoveY(th, CM.pPic_LD, "", "MoveLDPkrYLDStackerPicUpPos")) ;
                    CBit.Set(th, CBit.LDPkrLoading, CBit.LDPkrMask, false, false, "LOADER PICKER MOVING FLOG OFF");
                    CE.On(CE.ePreAlignFail);//에러 추가 중간에 소재 사라짐 확인 후 구동!
                    return false;
                }
                CW.View(th, CW.LDPkrPreAlignFail);
                ChkWarnning("PRE ALIGN FAIL!");
                while (UTIL_.WaitWarning(th, CW.LDPkrPreAlignFail, "프리 얼라인 에러")) {
                    if (eMCStatus == eMachineStatus.AUTO) {
                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                            if (WaitingTime <= WarDelayCnt) {
                                if (CW.ConfirmUser[CW.LDPkrPreAlignFail].useable) {
                                    DEF.SetWarningEvent(eWarResult.Yes);
                                    UTIL_.DELAY(500);
                                    CE.On(CE.emsPreAlignFail);
                                }
                            }
                            WarDelayCnt++;
                        }
                    }
                };
                ChkWarnningReset();
                if (bMF) return false;
                if (!CW.ConfirmUser[CW.LDPkrPreAlignFail].result) {
                    IniPreAlignValue();
                    goto NextMove;
                }
                goto Retray2;
            }
            DEF.PreAlign2.x = Math.Round(0 + DEF.PreAlign.x, 4);
            DEF.PreAlign2.y = Math.Round(LAB_.GetActPos(CM.LDPkY) + DEF.PreAlign.y, 4);
            DEF.PreAlign2.t = Math.Round(0 + DEF.PreAlign.t, 4);
            DEF.PreAlign2Pxl.x = DEF.PreAlingPxl.x;

            DEF.GetPreAlign2.x = Math.Round(DEF.PreAlign.x, 4);
            DEF.GetPreAlign2.y = Math.Round(DEF.PreAlign.y, 4);
            DEF.GetPreAlign2.t = Math.Round(DEF.PreAlign.t, 4);
            DEF.GetPreAlignPos2_Y = LAB_.GetActPos(CM.LDPkY);

            PreAlignOk = true;
        NextMove:
            while (!MoveZ(th, CM.pRdy, "", "MoveLDPkrZReadyPos")) ;
            return true;
        } // 프리 얼라인 동작 함수

        #region MODULE
        public void Tact(bool bStart = true) {
            if (bStart) {
                tStamp = Stopwatch.StartNew();
                LogClass(th, "LOADING PICKER SHEET PICK AND PLACE", "START");
            }
            else {
                tStamp.Stop();
                CDbl.Is[CDbl.LDPkrCycleTime] = tStamp.ElapsedMilliseconds / 1000;
                LogClass(th, "LOADING PICKER SHEET PICK AND PLACE [TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");
            }
        }

        public void IniPreAlignValue() {
            DEF.PreAlign.x = 0;
            DEF.PreAlign.y = 0;
            DEF.PreAlign.t = 0;
            DEF.PreAlingPxl.x = 0;
            DEF.PreAlingPxl.y = 0;

            DEF.PreAlign1.x = 0;
            DEF.PreAlign1.y = 0;
            DEF.PreAlign1.t = 0;
            DEF.PreAlign1Pxl.x = 0;
            DEF.PreAlign1Pxl.y = 0;

            DEF.PreAlign2.x = 0;
            DEF.PreAlign2.y = 0;
            DEF.PreAlign2.t = 0;
            DEF.PreAlign2Pxl.x = 0;
            DEF.PreAlign2Pxl.y = 0;

            DEF.PreAlignStart.x = 0;
            DEF.PreAlignStart.y = 0;
            DEF.PreAlignStart.t = 0;

            DEF.PreAlignEnd.x = 0;
            DEF.PreAlignEnd.y = 0;
            DEF.PreAlignEnd.t = 0;

            DEF.PreAlignResult.x = 0;
            DEF.PreAlignResult.y = 0;
            DEF.PreAlignResult.t = 0;

            DEF.GetPreAlign1.x = 0;
            DEF.GetPreAlign1.y = 0;
            DEF.GetPreAlign1.t = 0;

            DEF.GetPreAlign2.x = 0;
            DEF.GetPreAlign2.y = 0;
            DEF.GetPreAlign2.t = 0;

            DEF.GetPreAlignPos1_Y = 0;
            DEF.GetPreAlignPos2_Y = 0;

            PreAlignOk = false;
        }

        public void GetPreAlignSearchRoi() {
            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                CDbl.Is[CDbl.PreAlignSearchRoiW] = CMC.Is[CMC.PreAlignSearchRoiW_S];
                CDbl.Is[CDbl.PreAlignSearchRoiH] = CMC.Is[CMC.PreAlignSearchRoiH_S];
                CDbl.Is[CDbl.PreAlignSearchRoiOffsetX] = CMC.Is[CMC.PreAlignSearchRoiOffsetX_S];
            }
            else {
                CDbl.Is[CDbl.PreAlignSearchRoiW] = CMC.Is[CMC.PreAlignSearchRoiW_L];
                CDbl.Is[CDbl.PreAlignSearchRoiH] = CMC.Is[CMC.PreAlignSearchRoiH_L];
                CDbl.Is[CDbl.PreAlignSearchRoiOffsetX] = CMC.Is[CMC.PreAlignSearchRoiOffsetX_L];
            }
        }
        public void GetPreAlignOffsetValue(eTable stage) {
            if (CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar) {
                CDbl.Is[CDbl.PreAlign_OffsetX1] = CMC.Is[CMC.PreAlignOffset_SX1[(int)stage]];
                CDbl.Is[CDbl.PreAlign_OffsetY1] = CMC.Is[CMC.PreAlignOffset_SY1[(int)stage]];
                CDbl.Is[CDbl.PreAlign_OffsetX2] = CMC.Is[CMC.PreAlignOffset_SX2[(int)stage]];
                CDbl.Is[CDbl.PreAlign_OffsetY2] = CMC.Is[CMC.PreAlignOffset_SY2[(int)stage]];
            }
            else {
                CDbl.Is[CDbl.PreAlign_OffsetX1] = CMC.Is[CMC.PreAlignOffset_LX1[(int)stage]];
                CDbl.Is[CDbl.PreAlign_OffsetY1] = CMC.Is[CMC.PreAlignOffset_LY1[(int)stage]];
                CDbl.Is[CDbl.PreAlign_OffsetX2] = CMC.Is[CMC.PreAlignOffset_LX2[(int)stage]];
                CDbl.Is[CDbl.PreAlign_OffsetY2] = CMC.Is[CMC.PreAlignOffset_LY2[(int)stage]];
            }
        }

        public void Vacuum(bool Vac, bool Blow) {
            CDO.Is[CDO.LDPicker_Vacuum1] = Vac;
            CDO.Is[CDO.LDPicker_BackVacuum] = Blow;
        }
        public bool Vac(bool iFLAG) {
            int nDelay = iFLAG ? (int)CMC.Is[CMC.LDPkPickUpDelay] : (int)CMC.Is[CMC.LDPkPleceDelay];
            Vacuum(iFLAG, !iFLAG);
            UTIL_.DELAY(nDelay);
            CDO.Is[CDO.LDPicker_BackVacuum] = false;
            return true;
        } //피커 진공 동작 함수

        public bool MoveZ(int tn, int p, string cmd, string comment) {
            if (!ChkRunMode(tn)) return false;

            if (p == CM.pPlc_Stage1 && !bBD) {
                if (!INTERLOCK.Check(CE.emsLDPkZNotPlcStage1, true)) return false;
            }
            if (p == CM.pPlc_Stage2 && !bBD) {
                if (!INTERLOCK.Check(CE.emsLDPkZNotPlcStage2, true)) return false;
            }

            string sLocation = LogWR_.LogPos(CM.LDPkZ, p, "(ClsLDPicker)MoveZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.LDPkZ, p, 0.01, false, false, false, cmd, sLog)) return false;
            return true;
        }
        public bool MoveY(int tn, int p, string cmd, string comment) {
            if (!ChkRunMode(tn)) return false;
            if (!INTERLOCK.Check(CE.emsLDPkrZNotReady, true)) return false;
            while (UTIL_.WaitBit(th, CBit.WaitSampleInspectionDoorOpen, true, "SAMPLE INSPECTION CHECKING!! WAIT!!")) ;

            if (p == CM.pPic_LD) {
                if (CM.ChkTeachPos(CM.LDPkY, CM.pPic_LD) != eCOMP.Same) {
                    if (!INTERLOCK.Check(CE.emsLDPkrLDStackerNotMove, true)) return false;
                }
            }
            if (p == CM.pSheetCheck) {
                int[] arrEms2 = { CE.emsULDULDStackerPos, CE.emsULDStage1Pos };
                if (CM.ChkTeachPos(CM.LDPkY, CM.pSheetCheck) != eCOMP.Same) {
                    if (CM.ChkTeachPos(CM.LDPkY, CM.pSheetCheck) == eCOMP.Minus) {
                        if (!INTERLOCK.Check(CE.emsULDULDStackerPos, true)) return false;
                    }
                    if ((CM.ChkTeachPos(CM.LDPkY, CM.pSheetCheck) == eCOMP.Plus && CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Minus) || (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Same || CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Plus)) {
                        if (!INTERLOCK.Check(arrEms2, true)) return false;
                    }
                } //동일 위치 아닐 경우 
            }
            if (p == CM.pCenterPreCam) {
                int[] arrEms2 = { CE.emsULDULDStackerPos, CE.emsULDStage1Pos };
                if (CM.ChkTeachPos(CM.LDPkY, CM.pCenterPreCam) != eCOMP.Same) {
                    if (CM.ChkTeachPos(CM.LDPkY, CM.pCenterPreCam) == eCOMP.Minus) {
                        if (!INTERLOCK.Check(CE.emsULDULDStackerPos, true)) return false;
                    }
                    if ((CM.ChkTeachPos(CM.LDPkY, CM.pCenterPreCam) == eCOMP.Plus && CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Minus) || (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Same || CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Plus)) {
                        if (!INTERLOCK.Check(arrEms2, true)) return false;
                    }
                } //동일 위치 아닐 경우 
            }
            if (p == CM.pPlc_Stage1) {
                int[] arrEms1 = { CE.emsULDULDStackerPos, CE.emsULDStage1Pos };
                if (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage1) != eCOMP.Same) {
                    if (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage1) == eCOMP.Minus) {
                        if (!INTERLOCK.Check(arrEms1, true)) return false;
                    } //작업 테이블 1 위치보다 작으면
                    else if (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage1) == eCOMP.Plus) {
                        if (!INTERLOCK.Check(CE.emsULDStage1Pos, true)) return false;
                    } //작업 테이블 1 위치보다 크면
                }
            }
            if (p == CM.pPlc_Stage2) {
                int[] arrEms1 = { CE.emsULDULDStackerPos, CE.emsULDStage1Pos, CE.emsULDStage2Pos };
                if (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) != eCOMP.Same) {
                    if (!CM.ChkPosRange(CM.ULDPkY, CM.pPicPlc_Cleaner, 150)) {
                        if (!INTERLOCK.Check(arrEms1, true)) return false;
                    }
                }
            }

            string sLocation = LogWR_.LogPos(CM.LDPkY, p, "(ClsLDPicker)MoveY");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.LDPkY, p, 0.01, false, false, false, cmd, sLog)) return false;
            return true;
        }
        public bool MoveXZ(int tn, int p, string cmd, string comment) {
            if (!ChkRunMode(tn)) return false;
            while (UTIL_.WaitBit(tn, CBit.WaitSampleInspectionDoorOpen, true, "SAMPLE INSPECTION CHECKING!! WAIT!!")) ;

            if (p == CM.pCenterPreCam || p == CM.pSheetCheck) {
                int[] arrEms1 = { CE.emsULDULDStackerPos, CE.emsULDStage1Pos };
                if (CM.ChkTeachPos(CM.LDPkY, p) != eCOMP.Same) {
                    if (CM.ChkTeachPos(CM.LDPkY, p) == eCOMP.Minus) {
                        if (!INTERLOCK.Check(CE.emsULDULDStackerPos, true)) return false;
                    }
                    if ((CM.ChkTeachPos(CM.LDPkY, p) == eCOMP.Plus && CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Minus) || (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Same || CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2) == eCOMP.Plus)) {
                        if (!INTERLOCK.Check(arrEms1, true)) return false;
                    }
                }
            }

            int[] axis = { CM.LDPkY, CM.LDPkZ };
            int[] pos = { p, p };
            double[] toller = { 0.05, 0.05 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { cmd, "" };
            string sLocation = LogWR_.LogPos(axis, pos, "(ClsLDPicker)MoveXZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        #endregion MODULE
    }
}