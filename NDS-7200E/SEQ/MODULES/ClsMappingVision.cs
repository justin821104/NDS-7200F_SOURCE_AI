using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System;
using System.Diagnostics;

namespace NDS_7200E.SEQ
{
    public class CMappingVision : CBASIC
    {
        private readonly int th = T.Mapping;
        public int _aiSideMarkCheckCnt = 0;
        public int iCnt = 0;
        public int nRepeat = 0;
        private int WarningDelayCnt = 0;

        public dxy Center;

        public dxyt CurPos;
        public double CurTh = 0;

        public dxyt markSideMovePos;

        double tAngle = 0;
        public dxyt RetayP1;    // 재확인 POINT1 위치값
        public dxyt RetayP2;    // 재확인 POINT2 위치값
        public double RetayT = 0;

        public bool UseLowCam = false;

        private double[] Offsetpoint1 = new double[1000]; //y
        private double[] Offsetpoint2 = new double[1000];
        private double[] OffsetTpoint = new double[1000];

        public bool ReCheckAngle = false;

        public void IniBuffer(eTable nSTAGE) {
            CurPos.x = 0;
            CurPos.y = 0;
            CurTh = 0;
            RetayP1.x = 0;
            RetayP1.y = 0;
            RetayP1.t = 0;
            RetayP2.x = 0;
            RetayP2.y = 0;
            RetayP2.t = 0;
            RetayT = 0;

            markSideMovePos.x = 0;
            markSideMovePos.y = 0;
            markSideMovePos.t = 0;

            Center.x = CM.DATA[CM.StageX[(int)nSTAGE], CM.pMappingCam_StageCenter].Pos;
            Center.y = CM.DATA[CM.AlignY, CM.StageCenter[(int)nSTAGE]].Pos;
            SetSpindleRPM();
            DICING_.ResetDicingOffset((int)nSTAGE);
            CBit.Set(th, CBit.OptionPatternMatchNotRepeat, false);
        }
        public void IniData() {
            CDbl.Is[CDbl.MarkTopLength] = 0;
            CDbl.Is[CDbl.MarkBtmLength] = 0;
            for (int n = 0; n < Offsetpoint1.Length; n++) {
                Offsetpoint1[n] = 0;
                Offsetpoint2[n] = 0;
                OffsetTpoint[n] = 0;
            }
        }

        void SetSpindleRPM() {
            Iverter.mRefPRM[(int)eINVERTER.SP1] = CMD.Is[CMD.RpmZ1];
            Iverter.mRefPRM[(int)eINVERTER.SP2] = CMD.Is[CMD.RpmZ2];
        }
        public void SetWarnningLabel(eTable nSTAGE) {
            WarningDelayCnt = 0;
            if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "현재 위치를 얼라인 마크 중심 위치로 입력 하시겠습니까 ? [" + nSTAGE.ToString() + "]" + ETC.NewLine + "YES : 얼라인 마크 중심 위치 입력 / NO : 알람 발생 후 재검사 진행";
            else CStr.Is[CStr.Warn] = "Do you want to enter current position as the matching mark center location ? [" + nSTAGE.ToString() + "]" + ETC.NewLine + "YES : Register as mark center location / NO : Re-inspection after alarm occurs";
        }
        public void SetWarnningDistance(eTable nStage, int nCh, double dDistance) {
            WarningDelayCnt = 0;
            if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "다이싱 거리값 오류 발생 다이싱 파라메타 거리 값 확인 또는 얼라인 마크 1/2포인트 위치 확인 필요합니다. [" + nStage.ToString() + " 현재 측정 거리 : " + dDistance.ToString() + " ( 티칭 : " + DICING_.Saw[nCh].Ditance.ToString() + ")]" + ETC.NewLine + "YES : 다시 얼라인 진행 / NO : 정지";
            else CStr.Is[CStr.Warn] = "Dicing distance value error occur Dicing parameter check or mark align 1/2 point position check is required. [" + nStage.ToString() + "Current measure distance : " + dDistance.ToString() + " ( para : " + DICING_.Saw[nCh].Ditance.ToString() + ")]" + ETC.NewLine + "YES : RE-ALIGN / NO : STOP";
        }
        public void SetWarnningMarkOffset(eTable nStage) {
            WarningDelayCnt = 0;
            if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = "얼라인 마크 XY 센터 확인 검사 실패 마크 중심 위치로 입력 하시겠습니까 ? [" + nStage.ToString() + "]" + ETC.NewLine + "YES : 얼라인 마크 중심 위치 입력 / NO : 재검사 진행";
            else CStr.Is[CStr.Warn] = "Check the alignment mark XY center failed Do you want to enter the center position of the mark ? [" + nStage.ToString() + "]" + ETC.NewLine + "YES : Enter alignment mark center position / NO : Retest alignment mark";
        }
        
        public void RUN()
        {
            while (true) {
                UTIL_.DELAY(10);
                if (gExit) return;
                if (eMCStatus != eMachineStatus.AUTO) continue;
                CStr.Is[CStr.MappingInspectionNum] = "-";
                AirCurtain(true);
                if (CBit.Is[CBit.Stage1MappingRun] && !CBit.Is[CBit.St2MappingWait]) {
                    CBit.Set(th, CBit.ManaulVisionAlign, false, "[MANUAL] MANUAL SHEET VISION ALIGN WORK FLOG OFF");
                    LOT.SendInfo(T.Stage1, th);
                    StageMapping(eTable.Stage1, "Stage1Mapping");
                }
                else if (CBit.Is[CBit.Stage2MappingRun] && !CBit.Is[CBit.St1MappingWait]) {
                    CBit.Set(th, CBit.ManaulVisionAlign, false, "[MANUAL] MANUAL SHEET VISION ALIGN WORK FLOG OFF");
                    LOT.SendInfo(T.Stage2, th);
                    StageMapping(eTable.Stage2, "Stage2Mapping");
                }
            }
        }

        public int StageMapping(eTable nSTAGE, string comment) {
            LogClass(th, comment, "START");
            IniBuffer(nSTAGE);
            Stopwatch tStamp = Stopwatch.StartNew();
        ReStartAlign:
            AirBlow(true);
            nRepeat = CBit.Is[CBit.OptionPatternMatchNotRepeat] ? 0 : (int)CMC.Is[CMC.PatternErrCount]; //옵션 활성화 되면 align repeat 1회만
            DICING_.curStage = (int)nSTAGE;
            CBit.Set(th, CBit.MappingCam, true, "맵핑 카메라 고배율 전환 플러그 ON");
            LogSherlock(th, nSTAGE.ToString() + "MarkAlign", "START");
            LOT.Info[th].AlignmentStart = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            for (int g = 0; g < DICING_.GroupCnt + 1; g++) {
                int SetChannelCount = DICING_.ChannelCnt + 1;
                if (CMD.Is[CMD.UseCneterIndexOffset] == (int)eUSE.Use && CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.TopBtm) {
                    if (!cMATH.IsEven(SetChannelCount)) {
                        if (SetChannelCount == 1) {
                            if (DICING_.Saw[1].CenterAlignCount > 0) SetChannelCount++;
                        } //chanel 1번 사용 중!
                        else SetChannelCount++;
                    } // 홀수 채널이면 +1 
                }// 센터 얼라인 옵셋 적용 이면 무조건 짝수로 맵핑 검사함.
                for (int c = 0; c < SetChannelCount; c++) {
                    CInt.Is[CInt.CurMappingCh] = c;
                    if (!bBD && !bDRYRUN && !CDI.Is[CDI.StageWorkVac[(int)nSTAGE]]) {
                        CE.On(CE.StageVacFail[(int)nSTAGE]);
                        if (bMF) return -1;
                        if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                        goto ReStartAlign;
                    } // 맵핑 얼라인 전에 테이블 진공 상태 확인 !
                    if (DICING_.Saw[c].AllSkip) continue; // 25.0118 HK.PARK 센터 옵셋 기능 추가로 나중에 센터 옵셋 사용하면서 top/btm 얼라인 검사시에서만 스킵 무시하고 진행 으로 변경 필요!!!
                    if (bMF && CBit.Is[CBit.ManualUseSelectCh]) {
                        if (CInt.Is[CInt.ManualUseSelectCh] != c) {
                            if (CMD.Is[CMD.UseCneterIndexOffset] != (int)eUSE.Use) {
                                continue;
                            }
                        } // 센터 옵셋 기능 OFF 면서 TOP/BTM 얼라인 아니면 
                    } // 메뉴얼 컷팅일 경우 진행 채널 확인!
                    ReCheckAngle = false;
                    double StageYOffset = nSTAGE == eTable.Stage1 ? DICING_.Saw[c].YOffset1 : DICING_.Saw[c].YOffset2;

                ReCheckMutiCutting:
                    if (DICING_.Saw[c].MutiCutMode) {
                        if (DICING_.Saw[c].CuttingLine * (DICING_.Saw[c].SecondCuttingLine + 1) != DICING_.Saw[c].Total) {
                            CE.On(CE.emsMutiCuttingParaSettingFail);
                            if (bMF) return -1;
                            goto ReCheckMutiCutting;
                        }
                    } // 멀티 컷 모드 일 경우 TOTAL 컷팅 수량 CHECK 인터락 개념!

                    UseLowCam = false;
                    #region >> 저배율 카메라 (저배율 카메라 검사)
                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use && CMD.Is[CMD.MappingVisionPoint] != (int)eAlign.Skip) {
                        if (InfoMappingLens == (int)eSelectLens.LowScale && CMC.Is[CMC.UseMappingLowCam] == (int)eUSE.Use ) { //저배율 카메라(7200 사용 안함)
                            CBit.Set(th, CBit.MappingCam, CBit.MappingLCam, false, true, "맵핑 카메라 고배율 전환 플러그 OFF/ 맵핑 카메라 저배율 전환 플러그 ON");
                            #region >> 1포인트 얼라인 <<
                            while (!MoveMappingCamMark(th, comment + "MoveLowScaleGroup" + g.ToString() + "Chanel" + c.ToString() + "FirstPos", (int)eCAM.MappingLow, (int)nSTAGE, g, c, true)) ; // 첫번째 미크 위치 이송
                            //while (!MoveCamAutoFouce(th, "MoveMappingLowCamStandardFocusPos_AutoFouce", (int)nSTAGE, g, c, (int)eCAM.MappingLow)) ;
                            if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                            if (0 != MatchResult(th, (int)eCAM.MappingLow, c, ref DEF.MappingAlign, true)) {
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                while (!MoveMappingCamMark(th, comment + "MoveLowScaleGroup" + g.ToString() + "Chanel" + c.ToString() + "FirstPos", (int)eCAM.MappingLow, (int)nSTAGE, g, c, true)) ;
                                SetWarnningLabel(nSTAGE);
                                ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?", false, true);
                                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                
                                while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 마크 매칭 실패")) {
                                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                            if (WaitingTime <= WarningDelayCnt) {
                                                if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                    if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                    else {
                                                        DEF.SetWarningEvent(eWarResult.No);
                                                        UTIL_.DELAY(100);
                                                    }
                                                }
                                            }
                                            WarningDelayCnt++;
                                        }
                                };
                                ChkWarnningReset();
                                if (CW.ConfirmUser[CW.RunningMassage].result) {
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint1.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint1.y = CM.STS[CM.AlignY].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint1.z = CM.STS[CM.AlignZ].CurrentPosition;
                                    goto Pass_1PointLowAlign;
                                } //YES (메뉴얼로 마크 센터 위치 티칭함)
                                else {
                                    CE.On(CE.StageTopMatchingFail[(int)nSTAGE]);
                                    if (bMF) return -1;
                                    if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                    goto ReStartAlign;
                                } //NO (에러 정지 처음부터 다시 측정)
                            } // 좌상단 마크 저배율 카메라 검사 
                            if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                            GetXYTCurrentPosAddOffsetPitch((int)eCAM.MappingLow, (int)nSTAGE, DEF.MappingAlign, ref DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint1);
                        #endregion >> 1포인트 얼라인 <<

                        Pass_1PointLowAlign:
                            #region >> 2포인트 얼라인 <<
                            while (!MoveMappingCamMark(th, comment + "MoveLowScaleGroup" + g.ToString() + "Chanel" + c.ToString() + "SecondPos", (int)eCAM.MappingLow, (int)nSTAGE, g, c, false)) ; // 두번재 마크 위치 이송
                            //while (!MoveCamAutoFouce(th, "MoveMappingLowCamStandardFocusPos_AutoFouce", (int)nSTAGE, g, c, (int)eCAM.MappingLow)) ;
                            if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                            if (0 != MatchResult(th, (int)eCAM.MappingLow, c, ref DEF.MappingAlign, true)) {
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                while (!MoveMappingCamMark(th, comment + "MoveLowScaleGroup" + g.ToString() + "Chanel" + c.ToString() + "SecondPos", (int)eCAM.MappingLow, (int)nSTAGE, g, c, false)) ;
                                SetWarnningLabel(nSTAGE);
                                ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?", false, true);
                                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 마크 매칭 실패")) {
                                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                            if (WaitingTime <= WarningDelayCnt) {
                                                if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                    if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                    else {
                                                        DEF.SetWarningEvent(eWarResult.No);
                                                        UTIL_.DELAY(100);
                                                    }
                                                }
                                            }
                                            WarningDelayCnt++;
                                        }
                                    };
                                ChkWarnningReset();
                                if (CW.ConfirmUser[CW.RunningMassage].result) {
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint2.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint2.y = CM.STS[CM.AlignY].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint2.z = CM.STS[CM.AlignZ].CurrentPosition;
                                    goto Pass_2PointLowAlign;
                                } //YES
                                else {
                                    CE.On(CE.StageBtmMatchingFail[(int)nSTAGE]);
                                    if (bMF) return -1;
                                    if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                    goto ReStartAlign;
                                } //NO
                            } // 좌하단 마크 저배율 카메라 검사
                            if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                            GetXYTCurrentPosAddOffsetPitch((int)eCAM.MappingLow, (int)nSTAGE, DEF.MappingAlign, ref DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint2);
                        #endregion >> 2포인트 얼라인 <<

                        Pass_2PointLowAlign:
                            CurTh = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;
                            cMATH.GetAlignment(DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint1.x, DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint1.y, DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint2.x, DICING_.Result.Cut[(int)nSTAGE, g, c].LowPoint2.y, CurTh, Center, ref DICING_.Result.Cut[(int)nSTAGE, g, c].LowP1Start, ref DICING_.Result.Cut[(int)nSTAGE, g, c].LowP2Start, ref DICING_.Result.Cut[(int)nSTAGE, g, c].LowPointT, false);
                            DICING_.Result.Cut[(int)nSTAGE, g, c].LowCamT = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;//DICING_.Result.Cut[(int)nSTAGE, g, c].PointT;
                            UseLowCam = true;
                            CBit.Set(th, CBit.MappingCam, true, "맵핑 카메라 고배율 전환 플러그 ON");
                        } 
                    }
                    #endregion >> 저배율 카메라 (저배율 카메라 검사)

                    #region >> 고배율 카메라
                    IniData();
                    while (!MoveMappingCamMark(th, comment + "MoveGroup" + g.ToString() + "Chanel" + c.ToString() + "FirstMarkPos", (int)eCAM.Mapping, (int)nSTAGE, g, c, true, UseLowCam)) ; //1번 마크 위치로 이송
                    if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.NotUse || CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.Skip) {
                        DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                        DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y = CM.STS[CM.AlignY].CurrentPosition;
                        DICING_.Result.Cut[(int)nSTAGE, g, c].PointT = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;
                    } // 맵핑 얼라인 1번 마크 스킵 (현재 위치)
                    else {
                        #region >> 1포인트 얼라인 <<
                        CStr.Is[CStr.MappingInspectionNum] = "P1";
                        //while (!MoveCamAutoFouce(th, (nSTAGE).ToString() + "MoveMappingCamStandardFocusPos_AutoFouce", (int)nSTAGE, g, c, (int)eCAM.Mapping)) ;
                        iCnt = 0;
                        _aiSideMarkCheckCnt = 0;
                    ReMatch_CamTop:
                        if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                        //AI ENGINE 활성화 상태 확인 후 LIVE = FALSE, GRAP
                        if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true)) {
                            if (CBit.Check(CBit.ReCheckMappingAlign) || CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                            if (CBit.Is[CBit.AiMarkPitchMove] && _aiSideMarkCheckCnt == 0) {
                                _aiSideMarkCheckCnt++;
                                GetMatchingCurPos(eCAM.Mapping, nSTAGE, ref markSideMovePos);
                                markSideMovePos.x += CDbl.Is[CDbl.AiMarkCenter_X];
                                markSideMovePos.y -= CDbl.Is[CDbl.AiMarkCenter_Y];
                                while (!Move_CamMuti(th, "", "MOVE ALIGN FIRST MARK SIDE CHECK", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], markSideMovePos.x, markSideMovePos.y, markSideMovePos.t)) ;
                                goto ReMatch_CamTop;
                            }
                            if (iCnt > nRepeat) {
                                while (!MoveMappingCamMark(th, comment + "MoveGroup" + g.ToString() + "Chanel" + c.ToString() + "FirstMarkPos", (int)eCAM.Mapping, (int)nSTAGE, g, c, true, UseLowCam)) ;
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                SetWarnningLabel(nSTAGE);
                                ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?");
                                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                //라이브 활성화!
                                while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 마크 매칭 실패")) {
                                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                        if (WaitingTime <= WarningDelayCnt) {
                                            if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                else {
                                                    DEF.SetWarningEvent(eWarResult.No);
                                                    UTIL_.DELAY(100);
                                                }
                                            }
                                        } 
                                        WarningDelayCnt++;
                                    }
                                }; // 1포인트 얼라인 못찾아서 경고 발생시 t초 후에 설비 정지!
                                ChkWarnningReset();
                                if (CW.ConfirmUser[CW.RunningMassage].result) {
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.y = CM.STS[CM.AlignY].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.z = CM.STS[CM.AlignZ].CurrentPosition;
                                    goto Check_TopFirstLine;
                                } // 작업자 수동으로 마크 위치 등록!
                                else {
                                    CE.On(CE.StageTopMatchingFail[(int)nSTAGE]);
                                    if (bMF) return -1;
                                    if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                    goto ReStartAlign;
                                } // 에러처리 처음 부터 다시 검사
                            }
                            if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                            GetMatchingCurPos(eCAM.Mapping, nSTAGE, ref CurPos);
                            cMATH.W_Err_Position(ref CurPos.x, ref CurPos.y, iCnt + 1, CMC.Is[CMC.PatternErrPitchX], CMC.Is[CMC.PatternErrPitchY]);
                            while (!Move_CamMuti(th, "", "MOVE ALIGN MARK FISRT RCHECK POS <" + iCnt.ToString() + "(" + nRepeat.ToString() + ")>", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], CurPos.x, CurPos.y, CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition)) ;
                            iCnt++;
                            goto ReMatch_CamTop;
                        } // 1 POINT MARK FIND
                        if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                        GetXYTCurrentPosAddOffsetPitch((int)eCAM.Mapping, (int)nSTAGE, DEF.MappingAlign, ref DICING_.Result.Cut[(int)nSTAGE, g, c].Point1); // 현재 위치가 1POINT 위치
                    Check_TopFirstLine:
                        if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                        if (CMD.Is[CMD.FirstMarkCheck] == (int)eUSE.Use) {
                            if (!bBD) { // 노트북 TEST 용도 
                                while (!MoveCamRefPos(th, "", "MoveCheckAlignmentMark(TopFirstMarkChecking)", (int)nSTAGE, DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.x, DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.y - DICING_.Saw[c].Pitch)) ;
                                if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                                if (0 == MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, false)) {
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.y = CM.STS[CM.AlignY].CurrentPosition + DEF.MappingAlign.y;
                                    goto Check_TopFirstLine; // 아래 마크 더 존재하여 다시 한피치 이송 후 검사하려 이송 
                                }
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                            }
                        } // 1번 마크 첫 얼라인 마크 인지 한 피치 이송 후  확인 !
                        #endregion >> 1포인트 얼라인 <<
                    } //  맵핑 얼라인 1번 마크 검사

                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.NotUse || CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.Skip) { // 맵핑 얼라인 스킵!
                        DICING_.Result.Cut[(int)nSTAGE, g, c].Standard.x = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x;
                        DICING_.Result.Cut[(int)nSTAGE, g, c].Standard.y = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + StageYOffset;
                        DICING_.Result.Cut[(int)nSTAGE, g, c].Standard.t = DICING_.Result.Cut[(int)nSTAGE, g, c].PointT;
                        GetMarkPosition((int)eCAM.Mapping, (int)nSTAGE, g, c, false, ref DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start);
                        WorkingTable((int)nSTAGE, g, c, DICING_.Result.Cut[(int)nSTAGE, g, c].Standard, 0, true, "SkipMappingAlign_GetSawingPosition");
                    } // 맵핑 얼라인 2번 마크 스킵 (현재 위치)!
                    else {
                        #region >> 2포인트 얼라인 <<
                        CStr.Is[CStr.MappingInspectionNum] = "P2";
                        while (!MoveMappingCamMark(th, comment + "MoveGroup" + g.ToString() + "Chanel" + c.ToString() + "SecondMarkPos", (int)eCAM.Mapping, (int)nSTAGE, g, c, false, UseLowCam)) ; //2번
                        //while (!MoveCamAutoFouce(th, (nSTAGE).ToString() + "MoveMappingCamStandardFocusPos_AutoFouce", (int)nSTAGE, g, c, (int)eCAM.Mapping)) ;
                        iCnt = 0;
                        _aiSideMarkCheckCnt = 0;
                    ReMatch_CamBtm:
                        if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                        if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true)) {
                            if (CBit.Check(CBit.ReCheckMappingAlign) || CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                            if (CBit.Is[CBit.AiMarkPitchMove] && _aiSideMarkCheckCnt == 0) {
                                _aiSideMarkCheckCnt++;
                                GetMatchingCurPos(eCAM.Mapping, nSTAGE, ref markSideMovePos);
                                markSideMovePos.x += CDbl.Is[CDbl.AiMarkCenter_X];
                                markSideMovePos.y -= CDbl.Is[CDbl.AiMarkCenter_Y];
                                while (!Move_CamMuti(th, "", "MOVE ALIGN SECOND MARK SIDE CHECK", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], markSideMovePos.x, markSideMovePos.y, markSideMovePos.t)) ;
                                goto ReMatch_CamBtm;
                            }
                            if (iCnt > nRepeat) {
                                while (!MoveMappingCamMark(th, comment + "MoveGroup" + g.ToString() + "Chanel" + c.ToString() + "SecondMarkPos", (int)eCAM.Mapping, (int)nSTAGE, g, c, false, UseLowCam)) ;
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                SetWarnningLabel(nSTAGE);
                                ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?");
                                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 마크 매칭 실패")) {
                                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                        if (WaitingTime <= WarningDelayCnt) {
                                            if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                else {
                                                    DEF.SetWarningEvent(eWarResult.No);
                                                    UTIL_.DELAY(100);
                                                }
                                            }
                                        }
                                        WarningDelayCnt++;
                                    }
                                }; // 2포인트 얼라인 못찾아서 경고 발생시 t초 후에 설비 정지!
                                ChkWarnningReset();
                                if (CW.ConfirmUser[CW.RunningMassage].result) {
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.y = CM.STS[CM.AlignY].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.z = CM.STS[CM.AlignZ].CurrentPosition;
                                    goto Check_BtmFirstLine; // 마크 수동 셋팅
                                } // 작업자 수동으로 마크 위치 등록!
                                else {
                                    CE.On(CE.StageBtmMatchingFail[(int)nSTAGE]);
                                    if (bMF) return -1;
                                    if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                    goto ReStartAlign;
                                } // 에러처리 처음 부터 다시 검사
                            }
                            if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                            GetMatchingCurPos(eCAM.Mapping, nSTAGE, ref CurPos);
                            cMATH.W_Err_Position(ref CurPos.x, ref CurPos.y, iCnt + 1, CMC.Is[CMC.PatternErrPitchX], CMC.Is[CMC.PatternErrPitchY]);
                            while (!Move_CamMuti(th, "", "MOVE ALIGN MARK FIRST CHECK POS <" + iCnt.ToString() + "(" + nRepeat.ToString() + ")>", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], CurPos.x, CurPos.y, CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition)) ;
                            iCnt++;
                            goto ReMatch_CamBtm;
                        }
                        if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                        GetXYTCurrentPosAddOffsetPitch((int)eCAM.Mapping, (int)nSTAGE, DEF.MappingAlign, ref DICING_.Result.Cut[(int)nSTAGE, g, c].Point2); // 현재 위치가 2POINT 위치
                    Check_BtmFirstLine:
                        if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                        if (CMD.Is[CMD.FirstMarkCheck] == (int)eUSE.Use) {
                            if (!bBD) {
                                while (!MoveCamRefPos(th, "", "MoveCheckAlignmentMark(BottomFirstMarkChecking)", (int)nSTAGE, DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.x, DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.y - DICING_.Saw[c].Pitch)) ;
                                if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                                if (0 == MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, false)) {
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.y = CM.STS[CM.AlignY].CurrentPosition + DEF.MappingAlign.y;
                                    goto Check_BtmFirstLine; // 아래 마크 더 존재하여 다시 한피치 이송 후 검사하려 이송
                                }
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                            }
                        } // 2번 마크 첫 얼라인 마크 인지 한 피치 이송 후  확인 !
                        #endregion >> 2포인트 얼라인 <<

                        CurTh = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;
                        tAngle = cMATH.GetAlignment(DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.x, DICING_.Result.Cut[(int)nSTAGE, g, c].Point1.y, DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.x, DICING_.Result.Cut[(int)nSTAGE, g, c].Point2.y, CurTh, Center, ref DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start, ref DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start, ref DICING_.Result.Cut[(int)nSTAGE, g, c].PointT, false);
                        if (Math.Abs(tAngle) > CMC.Is[CMC.AngleSpec]) {
                            if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                            if (!ChkThetaAlign(th, "(AngleSpec-Out - Repeat angle inspection)", (int)eCAM.Mapping, g, c, CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start, DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start, DICING_.Result.Cut[(int)nSTAGE, g, c].PointT, Center,
                                ref RetayP1, ref RetayP2, ref RetayT))
                            {
                                if (MCLanguage == (int)eLanguage.Korea) CStr.Is[CStr.Warn] = nSTAGE.ToString() + "의 채널 " + (c + 1).ToString() + " 첫번째 얼라인 마크와 두번째 얼라인 마크 앵글 스팩 오버 됨 !";
                                else CStr.Is[CStr.Warn] = nSTAGE.ToString() + " CHANEL " + (c + 1).ToString() + " FIRST MARK AND SENCOND MARK ALIGN ANGLE SPEC OUT !";
                                CW.View(th, CW.StageAngleSpecOut);
                                ChkWarnning(CStr.Is[CStr.Warn]);
                                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                WarningDelayCnt = 0;
                                while (UTIL_.WaitWarning(th, CW.StageAngleSpecOut, "얼라인 TH 스팩 오버 됨")) {
                                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                        if (WaitingTime <= WarningDelayCnt) {
                                            if (CW.ConfirmUser[CW.StageAngleSpecOut].useable) {
                                                if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                else {
                                                    DEF.SetWarningEvent(eWarResult.Ok);
                                                    UTIL_.DELAY(100);
                                                }
                                            }
                                        }
                                        WarningDelayCnt++;
                                    }
                                };
                                ChkWarnningReset();
                                if (bMF) return -1;
                                if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                goto ReStartAlign; //;
                            }
                            //1/2 포인트 위치
                            DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x = RetayP1.x;
                            DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y = RetayP1.y;
                            DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x = RetayP2.x;
                            DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y = RetayP2.y;
                            DICING_.Result.Cut[(int)nSTAGE, g, c].PointT = RetayT;
                        } // 1/2 POINT 앵글 확인 

                        //앵글 검증 완료 후 2포인트  x/y 옵셋
                        double xpos = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                        double ypos = CM.STS[CM.AlignY].CurrentPosition;
                    ReCheckXYOffset:
                        if (CMC.Is[CMC.UseMappingMarkCenterCheck] == (int)eUSE.Use) {
                            bool bOk = false;
                            int ChkMarkCneter = CMC.Is[CMC.MappingMarkCenterCheckRepeat] <= 0 ? 1 : (int)CMC.Is[CMC.MappingMarkCenterCheckRepeat];
                            for (int n = 0; n < ChkMarkCneter; n++) {
                            Retest_MarkAlign:
                                if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true)) {
                                    if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                    SetWarnningMarkOffset(nSTAGE);
                                    ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Check the alignment mark XY center failed Do you want to enter the center position of the mark ?");
                                    while (CW.ConfirmUser[CW.RunningMassage].useable) UTIL_.DELAY(1);
                                    ChkWarnningReset();
                                    if (CW.ConfirmUser[CW.RunningMassage].result) {
                                        double OffsetX = Math.Round(RetayP2.x - CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition);
                                        double OffsetY = Math.Round(RetayP2.y - CM.STS[CM.AlignY].CurrentPosition);
                                        CDbl.Is[CDbl.MarkOffsetX[(int)nSTAGE]] = OffsetX;
                                        CDbl.Is[CDbl.MarkOffsetY[(int)nSTAGE]] = OffsetY;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x += OffsetX;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y += OffsetY;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x += OffsetX;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y += OffsetY;
                                        bOk = true;
                                        break;
                                    }
                                    else goto Retest_MarkAlign;
                                }
                                else {
                                    if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                    if (Math.Abs(DEF.MappingAlign.x) > 0.005 || Math.Abs(DEF.MappingAlign.y) > 0.005) {
                                        double Xpos = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                        double Ypos = CM.STS[CM.AlignY].CurrentPosition;
                                        while (!MoveCamRefPos(th, "", "MoveCheckMarkCenter", (int)nSTAGE, (Xpos + DEF.MappingAlign.x), (Ypos + DEF.MappingAlign.y))) ;
                                    }
                                    else {
                                        double OffsetX = Math.Round(RetayP2.x - CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition, 4);
                                        double OffsetY = Math.Round(RetayP2.y - CM.STS[CM.AlignY].CurrentPosition, 4);
                                        CDbl.Is[CDbl.MarkOffsetX[(int)nSTAGE]] = OffsetX;
                                        CDbl.Is[CDbl.MarkOffsetY[(int)nSTAGE]] = OffsetY;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x += OffsetX;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y += OffsetY;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x += OffsetX;
                                        DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y += OffsetY;
                                        bOk = true;
                                        break;
                                    }
                                }
                            }
                            if (!bOk) {
                                CE.On(CE.emsMarkOffsetFail[(int)nSTAGE], 500);
                                while (!MoveCamRefPos(th, "", "MoveBtmAlignMarkPos", (int)nSTAGE, xpos, ypos)) ;
                                if (bMF) return -1;
                                goto ReCheckXYOffset;
                            }
                            LogWR_.SaveYOffsetDataLog("[" + nSTAGE.ToString() + " Ch" + (c + 1).ToString() + "] MARK XY CENTER OFFSET X : " + CDbl.Is[CDbl.MarkOffsetX[(int)nSTAGE]].ToString() + " / Y : " + CDbl.Is[CDbl.MarkOffsetY[(int)nSTAGE]].ToString(), "");
                        } //x,y 위치 확인

                        if (c == 0) {
                            CDbl.Is[CDbl.Sp1FirstLineX[(int)nSTAGE]] = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x + (CM.DATA[CM.StageX[(int)nSTAGE], CM.pSpindle1Cam_StageCenter].Pos - CM.DATA[CM.StageX[(int)nSTAGE], CM.pMappingCam_StageCenter].Pos);
                            CDbl.Is[CDbl.Sp1FirstLineY[(int)nSTAGE]] = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + (CM.DATA[CM.SpindleY1, CM.StageCenter[(int)nSTAGE]].Pos - CM.DATA[CM.AlignY, CM.StageCenter[(int)nSTAGE]].Pos);
                        }
                        DICING_.Result.Cut[(int)nSTAGE, g, c].Standard.x = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x;
                        DICING_.Result.Cut[(int)nSTAGE, g, c].Standard.y = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + StageYOffset;
                        DICING_.Result.Cut[(int)nSTAGE, g, c].Standard.t = DICING_.Result.Cut[(int)nSTAGE, g, c].PointT;
                        DICING_.Result.Cut[(int)nSTAGE, g, c].Distance = Math.Abs(DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x - DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x);
                        if (DICING_.Result.Cut[(int)nSTAGE, g, c].Distance < (DICING_.Saw[c].Ditance - 30)) {
                            SetWarnningDistance(nSTAGE, c, DICING_.Result.Cut[(int)nSTAGE, g, c].Distance);
                            ChkWarnning(th, CW.SawingDistance, CStr.Is[CStr.Warn]);
                            WarningDelayCnt = 0;
                            int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                            while (CW.ConfirmUser[CW.SawingDistance].useable) {
                                UTIL_.DELAY(1);
                                if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                    if (WaitingTime <= WarningDelayCnt) {
                                        if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                            if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                            else {
                                                DEF.SetWarningEvent(eWarResult.No);
                                                UTIL_.DELAY(100);
                                            }
                                        }
                                    }
                                    WarningDelayCnt++;
                                }
                            }
                            ChkWarnningReset();
                            if (CW.ConfirmUser[CW.SawingDistance].result) { }
                            else {
                                CE.On(CE.emsCheckSawingDistance[(int)nSTAGE], 500);
                                if (bMF) return -1;
                            }
                            goto ReCheckMutiCutting;
                        } // 쏘잉 거리 확인 

                        // SAWING 좌표값 
                        if (CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.All) { //ALL
                            int nAdd = 0, nStart, nEnd = 0;
                            double dCutPosX, dCutPosY = 0;
                            double MutiCutLenge = 0;
                            for (int nline = 0; nline < DICING_.Saw[c].Total; nline++) {
                                CStr.Is[CStr.AlignNumber] = nline.ToString() + " / " + DICING_.Saw[c].Total.ToString();
                                if (DICING_.Saw[c].AlingJump > 1) { // 얼라인 블럭 넣기
                                    nAdd = DICING_.Saw[c].AlingJump - 1 + nline;
                                    if (nAdd > DICING_.Saw[c].Total) nAdd = DICING_.Saw[c].Total - 1;
                                    nStart = nline - 1; // 그룹 시작
                                    nline = nAdd;
                                    nEnd = nline; // 그룹 끝
                                }
                                else nStart = nline;

                                // DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start -> StandardPos.y 로 변경 해야 하는거 아닌가?? 위에 StageYOffset 있는데???
                                double dMarkPitch = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + (DICING_.Saw[c].Pitch * nline) + Offsetpoint1[nStart];
                                if (DICING_.Saw[c].MutiCutMode) {
                                    double cutpitch = cMATH.IsEven(nline) ? DICING_.Saw[c].SecondCuttingPitch : DICING_.Saw[c].Pitch;
                                    if (nline != 0) MutiCutLenge += cutpitch;
                                    dMarkPitch = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + MutiCutLenge + Offsetpoint1[nStart];
                                }

                                #region >> NEXT 1 POINT PROCESS <<
                                while (!Move_CamMuti(th, "", "1 POINT PITCH MOVE [DIR Y]", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x, dMarkPitch, DICING_.Result.Cut[(int)nSTAGE, g, c].PointT)) ;
                                CStr.Is[CStr.MappingInspectionNum] = "A" + nline.ToString() + "_P1";
                                if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                                if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true)) {
                                    if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                    SetWarnningLabel(nSTAGE);
                                    ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?");
                                    int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                    while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 마크 매칭 실패")) {
                                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                            if (WaitingTime <= WarningDelayCnt) {
                                                if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                    if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                    else {
                                                        DEF.SetWarningEvent(eWarResult.No);
                                                        UTIL_.DELAY(100);
                                                    }
                                                }
                                            }
                                            WarningDelayCnt++;
                                        }
                                    };
                                    ChkWarnningReset();
                                    if (CW.ConfirmUser[CW.RunningMassage].result) {
                                        CDbl.Is[CDbl.TopLastMarkX] = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                        if (nAdd > 0) {
                                            double dOffsetY = DEF.MappingAlign.y / (nEnd - nStart);
                                            for (int loop = nStart + 1; loop <= nEnd; loop++) {
                                                Offsetpoint1[loop] = Offsetpoint1[nStart] + ((loop - nStart) * dOffsetY);
                                            }
                                        }
                                        else Offsetpoint1[nline] = CM.STS[CM.AlignY].CurrentPosition - dMarkPitch; // 개별 보정
                                        dCutPosY = CM.STS[CM.AlignY].CurrentPosition;
                                    } // 매뉴얼 셋팅
                                    else {
                                        CE.On(CE.StageTopMatchingFail[(int)nSTAGE]);
                                        if (bMF) return -1;
                                        if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                        goto ReStartAlign;
                                    } // 좌상단 마크 확인 실패
                                }
                                else {
                                    if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                    CDbl.Is[CDbl.TopLastMarkX] = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    if (nAdd > 0) {
                                        double dOffsetY = DEF.MappingAlign.y / (nEnd - nStart);
                                        for (int loop = nStart + 1; loop <= nEnd; loop++) {
                                            Offsetpoint1[loop] = Offsetpoint1[nStart] + ((loop - nStart) * dOffsetY);
                                        }
                                    }
                                    else Offsetpoint1[nline] = DEF.MappingAlign.y; // 상대위치
                                    dCutPosY = CM.STS[CM.AlignY].CurrentPosition + DEF.MappingAlign.y;
                                } // 1 포인트 마크 확인
                                #endregion >> NEXT 1 POINT PROCESS <<
                                #region >> NEXT 2 POINT PROCESS <<
                                while (!Move_CamMuti(th, "", "2 POINT PITCH MOVE [DIR Y]", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x, dMarkPitch, DICING_.Result.Cut[(int)nSTAGE, g, c].PointT)) ;
                                CStr.Is[CStr.MappingInspectionNum] = "A" + nline.ToString() + "_P2"; 
                                if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                                if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true)) {
                                    if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                    SetWarnningLabel(nSTAGE);
                                    ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?");
                                    int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                    while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 마크 매칭 실패")) {
                                        if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                            if (WaitingTime <= WarningDelayCnt) {
                                                if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                    if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                    else {
                                                        DEF.SetWarningEvent(eWarResult.No);
                                                        UTIL_.DELAY(100);
                                                    }
                                                }
                                            }
                                            WarningDelayCnt++;
                                        }
                                    };
                                    ChkWarnningReset();
                                    if (CW.ConfirmUser[CW.RunningMassage].result) {
                                        CDbl.Is[CDbl.BtmLasstMarkX] = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                        if (nAdd > 0) {
                                            double dOffsetY = (CM.STS[CM.AlignY].CurrentPosition - dMarkPitch) / (nEnd - nStart);
                                            for (int loop = nStart + 1; loop <= nEnd; loop++) {
                                                Offsetpoint2[loop] = Offsetpoint1[nStart] + ((loop - nStart) * dOffsetY);
                                            }
                                        }
                                        else Offsetpoint2[nline] = CM.STS[CM.AlignY].CurrentPosition - dMarkPitch;
                                    } // 매뉴얼 셋팅
                                    else {
                                        CE.On(CE.StageBtmMatchingFail[(int)nSTAGE]);
                                        if (bMF) return -1;
                                        if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                        goto ReStartAlign;
                                    } // 좌하단 마크 확인 실패
                                }
                                else {
                                    if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                    CDbl.Is[CDbl.BtmLasstMarkX] = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    if (nAdd > 0) {
                                        double dOffsetY = DEF.MappingAlign.y / (nEnd - nStart);
                                        for (int loop = nStart + 1; loop <= nEnd; loop++) {
                                            Offsetpoint2[loop] = Offsetpoint1[nStart] + ((loop - nStart + 1) * dOffsetY);
                                        }
                                    }
                                    else Offsetpoint2[nline] = DEF.MappingAlign.y; // 상대위치 // 개별 보정
                                } // 2 포인트 마크 확인
                                #endregion >> NEXT 2 POINT PROCESS <<

                                CurTh = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;
                                tAngle = cMATH.GetAlignment(CDbl.Is[CDbl.TopLastMarkX], dMarkPitch + Offsetpoint1[nStart], CDbl.Is[CDbl.BtmLasstMarkX], dMarkPitch + Offsetpoint2[nStart], CurTh, Center, ref DICING_.Result.Cut[(int)nSTAGE, g, c].AllTop[nline], ref DICING_.Result.Cut[(int)nSTAGE, g, c].AllBtm[nline], ref DICING_.Result.Cut[(int)nSTAGE, g, c].AllT[nline], false);
                                if (nAdd > 0) {
                                    for (int loop = nStart + 1; loop <= nEnd; loop++) {
                                        OffsetTpoint[loop] = tAngle;
                                    }
                                }
                                else OffsetTpoint[nline] = tAngle; // 개별 보정
                            }
                            dCutPosX = CDbl.Is[CDbl.TopLastMarkX];
                            if (c == 0) {
                                CDbl.Is[CDbl.Sp2FirstLineX[(int)nSTAGE]] = dCutPosX + (CM.DATA[CM.StageX[(int)nSTAGE], CM.pSpindle2Cam_StageCenter].Pos - CM.DATA[CM.StageX[(int)nSTAGE], CM.pMappingCam_StageCenter].Pos);
                                CDbl.Is[CDbl.Sp2FirstLineY[(int)nSTAGE]] = CM.DATA[CM.AlignY, CM.StageCenter[(int)nSTAGE]].Pos - (dCutPosY - CM.DATA[CM.SpindleY2, CM.StageCenter[(int)nSTAGE]].Pos);
                                CDbl.Is[CDbl.StageFirstLineT[(int)nSTAGE]] = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;
                            }
                            if (!ChkAngle(tAngle)) {
                                CE.On(CE.emsLastPointAngleFail[(int)nSTAGE], 300);
                                if (bMF) return -1;
                                goto ReStartAlign;
                            }
                            WorkingTable((int)nSTAGE, g, c, DICING_.Result.Cut[(int)nSTAGE, g, c].Standard, tAngle, false, "AllMappingAlign_GetSawingPosition");
                        } // ALL ALIGN
                        else if (CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.TopBtm) { // TOP/BOTTOM 
                            dxy TopPos;
                            dxy BtmPos;
                            #region >> END POSITION 1 POINT PROCESS <<
                            CStr.Is[CStr.MappingInspectionNum] = "P3";
                            double dLastMarkPitch = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + (DICING_.Saw[c].Pitch * (DICING_.Saw[c].Total - 1));
                            if (DICING_.Saw[c].MutiCutMode) {
                                dLastMarkPitch = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + (DICING_.Saw[c].Pitch + (DICING_.Saw[c].SecondCuttingPitch * DICING_.Saw[c].SecondCuttingLine) + (DICING_.Saw[c].Pitch * DICING_.Saw[c].SecondCuttingLine));
                            } // 24.1114 HK.PARK 추가 멀티 컷팅 추가됨 !
                            while (!Move_CamMuti(th, "", "FIRST LINE LAST MARK POSITION 검사하려 이송[Y방향]", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x, dLastMarkPitch, DICING_.Result.Cut[(int)nSTAGE, g, c].PointT)) ;
                            if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                            //while (!MoveCamAutoFouce(th, "MoveMappingCamStandardFocusPos_AutoFouce", (int)nSTAGE, g, c, (int)eCAM.Mapping)) ;
                            if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                            if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true)) {
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                SetWarnningLabel(nSTAGE);
                                ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?");
                                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 마크 매칭 실패")) {
                                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                        if (WaitingTime <= WarningDelayCnt) {
                                            if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                else {
                                                    DEF.SetWarningEvent(eWarResult.No);
                                                    UTIL_.DELAY(100);
                                                }
                                            }
                                        }
                                        WarningDelayCnt++;
                                    }
                                };
                                ChkWarnningReset();
                                if (CW.ConfirmUser[CW.RunningMassage].result) {
                                    CDbl.Is[CDbl.TopLastMarkX] = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    TopPos.y = CM.STS[CM.AlignY].CurrentPosition;
                                    CDbl.Is[CDbl.MarkTopLength] = TopPos.y - dLastMarkPitch;

                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point3.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point3.y = CM.STS[CM.AlignY].CurrentPosition;
                                } // 매뉴얼 셋팅
                                else {
                                    CE.On(CE.StageTopLastMarkMatchingFail[(int)nSTAGE]);
                                    if (bMF) return -1;
                                    if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                    goto ReStartAlign;
                                } // 좌상단 마지막 마크 확인 실패
                            }
                            else {
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                CDbl.Is[CDbl.TopLastMarkX]  = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition + DEF.MappingAlign.x;
                                CDbl.Is[CDbl.MarkTopLength] = DEF.MappingAlign.y; // 상대위치
                                TopPos.y = CM.STS[CM.AlignY].CurrentPosition + DEF.MappingAlign.y;
                                DICING_.Result.Cut[(int)nSTAGE, g, c].Point3.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition + DEF.MappingAlign.x;
                                DICING_.Result.Cut[(int)nSTAGE, g, c].Point3.y = CM.STS[CM.AlignY].CurrentPosition + DEF.MappingAlign.y;
                            } // 좌상단 마지막 마크 확인
                            TopPos.x = CDbl.Is[CDbl.TopLastMarkX];
                            if (!ChkSheetSize(CDbl.Is[CDbl.MarkTopLength], c)) {
                                CE.On(CE.StageTopLastMarkLimitOver[(int)nSTAGE]);
                                if (bMF) return -1;
                                goto ReStartAlign;
                            } // 좌상단 쉬트 신축성 확인
                            //세점의 각도 확인 인터락 용도 -> btm, top, lasttop
                            CDbl.Is[CDbl.Angle3Point] = cMATH.CalculateAngle(DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x, DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y, DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x, DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y, TopPos.x, TopPos.y);
                            if (CMC.Is[CMC.Use3PointAngleCheck] == (int)eUSE.Use) {
                                if (CMC.Is[CMC.Angle3PointSpec] < Math.Abs(CDbl.Is[CDbl.Angle3Point] - 90)) {
                                    CE.On(CE.emsBar3PointAngleFail[(int)nSTAGE], 300);
                                    if (bMF) return -1;
                                    goto ReStartAlign;
                                } // 25.0325 HK.PARK 나중에 추가 90도 값 확인 후
                            }
                            CDbl.Is[CDbl.Top2PointAngle] = cMATH.GetAngle(DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x, DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y, TopPos.x, TopPos.y);
                            DICING_.Result.Cut[(int)nSTAGE, g, c].TopLength = Math.Round(CDbl.Is[CDbl.MarkTopLength], 3);
                            #endregion >> END POSITION 1 POINT PROCESS <<

                            #region >> END POSITION 2 POINT PROCESS <<
                            CStr.Is[CStr.MappingInspectionNum] = "P4";
                            dLastMarkPitch = DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y + (DICING_.Saw[c].Pitch * (DICING_.Saw[c].Total - 1));
                            if (DICING_.Saw[c].MutiCutMode) {
                                dLastMarkPitch = DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y + (DICING_.Saw[c].Pitch + (DICING_.Saw[c].SecondCuttingPitch * DICING_.Saw[c].SecondCuttingLine) + (DICING_.Saw[c].Pitch * DICING_.Saw[c].SecondCuttingLine));
                            } // 24.1114 HK.PARK 추가 멀티 컷팅 추가됨 !
                            while (!Move_CamMuti(th, "", "LAST LINE LAST MARK POSITION 검사하려 이송", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x, dLastMarkPitch, DICING_.Result.Cut[(int)nSTAGE, g, c].PointT)) ;
                            if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
                            //while (!MoveCamAutoFouce(th, "MoveMappingCamStandardFocusPos_AutoFouce", (int)nSTAGE, g, c, (int)eCAM.Mapping)) ;
                            if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                            if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true)) {
                                if (CBit.Check(CBit.ReCheckMappingAlign) || CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                SetWarnningLabel(nSTAGE);
                                ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Limit Err Now position Mark ?");
                                int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 매칭 실패")) {
                                    if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                        if (WaitingTime <= WarningDelayCnt) {
                                            if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                else {
                                                    DEF.SetWarningEvent(eWarResult.No);
                                                    UTIL_.DELAY(100);
                                                }
                                            }
                                        }
                                        WarningDelayCnt++;
                                    }
                                };
                                ChkWarnningReset();
                                if (CW.ConfirmUser[CW.RunningMassage].result) {
                                    CDbl.Is[CDbl.BtmLasstMarkX] = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    BtmPos.y = CM.STS[CM.AlignY].CurrentPosition;
                                    CDbl.Is[CDbl.MarkBtmLength] = BtmPos.y - dLastMarkPitch;

                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point4.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                    DICING_.Result.Cut[(int)nSTAGE, g, c].Point4.y = CM.STS[CM.AlignY].CurrentPosition;
                                } // 매뉴얼 셋팅
                                else {
                                    CE.On(CE.StageBtmLastMarkMatchingFail[(int)nSTAGE]);
                                    if (bMF) return -1;
                                    if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                    goto ReStartAlign;
                                } // 실패 배출?
                            } // 좌하단 마크 찾기 실패
                            else {
                                if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                CDbl.Is[CDbl.BtmLasstMarkX] = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition + DEF.MappingAlign.x;
                                CDbl.Is[CDbl.MarkBtmLength] = DEF.MappingAlign.y;
                                BtmPos.y = CM.STS[CM.AlignY].CurrentPosition + CDbl.Is[CDbl.MarkBtmLength];

                                DICING_.Result.Cut[(int)nSTAGE, g, c].Point4.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition + DEF.MappingAlign.x;
                                DICING_.Result.Cut[(int)nSTAGE, g, c].Point4.y = CM.STS[CM.AlignY].CurrentPosition + DEF.MappingAlign.y;
                            } // 좌하단 마크 확인
                            if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                            BtmPos.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                            if (!ChkSheetSize(CDbl.Is[CDbl.MarkBtmLength], c)) {
                                CE.On(CE.StageBtmLastMarkLimitOver[(int)nSTAGE]);
                                if (bMF) return -1;
                                goto ReStartAlign;
                            } // 좌하단 쉬축성 확인
                            #endregion >> END POSITION 2 POINT PROCESS <<

                            #region >> StageCenter Check
                            ChkStageCenter(nSTAGE, DICING_.Result.Cut[(int)nSTAGE, g, c].Point1, DICING_.Result.Cut[(int)nSTAGE, g, c].Point2, DICING_.Result.Cut[(int)nSTAGE, g, c].Point3, DICING_.Result.Cut[(int)nSTAGE, g, c].Point4);
                            #endregion << StageCenter Check

                            #region >> AutoSave Index Para
                            if (CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use) {
                                if (eMCStatus == eMachineStatus.AUTO && CBit.Is[CBit.IndexAutoSaveMode]) {
                                    double minValue = CDbl.Is[CDbl.MarkTopLength] < CDbl.Is[CDbl.MarkBtmLength] ? CDbl.Is[CDbl.MarkTopLength] : CDbl.Is[CDbl.MarkBtmLength];
                                    double maxValue = CDbl.Is[CDbl.MarkTopLength] > CDbl.Is[CDbl.MarkBtmLength] ? CDbl.Is[CDbl.MarkTopLength] : CDbl.Is[CDbl.MarkBtmLength];
                                    double aveValue = Math.Round(minValue + ((maxValue - minValue) / 2), 3);
                                    if (c == 0) {
                                        DEF.IndexBackUpDataCh1[CInt.Is[CInt.IndexAutoSaveBackUpDataCnt]] = aveValue; //CDbl.Is[CDbl.MarkBtmLength]; //CDbl.Is[CDbl.MarkTopLength]
                                    } //ch1
                                    else {
                                        DEF.IndexBackUpDataCh2[CInt.Is[CInt.IndexAutoSaveBackUpDataCnt]] = aveValue; //CDbl.Is[CDbl.MarkBtmLength]; //CDbl.Is[CDbl.MarkTopLength]
                                    } //ch2
                                    if (CInt.Is[CInt.IndexAutoSaveBackUpDataCnt] >= CMC.Is[CMC.IndexAutoSaveBackUpDataCount]) {
                                        cMATH.IsGetSelectArrMaxMinValue(DEF.IndexBackUpDataCh1, (int)CMC.Is[CMC.IndexAutoSaveBackUpDataCount], ref DEF.IndexAutoSaveMaxCh1, ref DEF.IndexAutoSaveMinCh1, ref DEF.IndexAutoSaveAveCh1);
                                        cMATH.IsGetSelectArrMaxMinValue(DEF.IndexBackUpDataCh2, (int)CMC.Is[CMC.IndexAutoSaveBackUpDataCount], ref DEF.IndexAutoSaveMaxCh2, ref DEF.IndexAutoSaveMinCh2, ref DEF.IndexAutoSaveAveCh2);
                                        DEF.IndexMinCh1 = Math.Round(DEF.IndexAutoSaveAveCh1 - CMC.Is[CMC.IndexAutoSaveParaOffsetPitch], 3);
                                        DEF.IndexMaxCh1 = Math.Round(DEF.IndexAutoSaveAveCh1 + CMC.Is[CMC.IndexAutoSaveParaOffsetPitch], 3);
                                        DEF.IndexMinCh2 = Math.Round(DEF.IndexAutoSaveAveCh2 - CMC.Is[CMC.IndexAutoSaveParaOffsetPitch], 3);
                                        DEF.IndexMaxCh2 = Math.Round(DEF.IndexAutoSaveAveCh2 + CMC.Is[CMC.IndexAutoSaveParaOffsetPitch], 3);

                                        FileWR_.WriteMDLPara(CMD.AutoElasticityMinusLimit, DEF.IndexMinCh1);
                                        FileWR_.WriteMDLPara(CMD.AutoElasticityPlusLimit, DEF.IndexMaxCh1);
                                        FileWR_.WriteMDLPara(CMD.AutoElasticityMinusLimitCh2, DEF.IndexMinCh2);
                                        FileWR_.WriteMDLPara(CMD.AutoElasticityPlusLimitCh2, DEF.IndexMaxCh2);

                                        LogWR_.SaveYOffsetDataLog("CH1 INDEX AVE : " + DEF.IndexAutoSaveAveCh1.ToString() + " [CH1 MIN : " + DEF.IndexMinCh1.ToString() + " MAX : " + DEF.IndexMaxCh1.ToString() + "] / CH2 INDEX AVE : " + DEF.IndexAutoSaveAveCh2.ToString() + " [CH2 MIN : " + DEF.IndexMinCh2.ToString() + " MAX : " + DEF.IndexMaxCh2.ToString() + "]", "");
                                        CBit.Is[CBit.IndexAutoSaveMode] = false;
                                        DEF.IniIndexBackUpData();
                                    } //0,1,2,3,4,5,6,7,8,9 > 10개
                                } // 신축성 리미트 파라 자동 저장!
                            }
                            else CBit.Is[CBit.IndexAutoSaveMode] = false;
                            #endregion << AutoSave Index Para

                            #region >> 끝위치 각도 틀어짐 PROCESS <<
                            if (c == 0) {
                                CDbl.Is[CDbl.Sp2FirstLineX[(int)nSTAGE]] = TopPos.x + (CM.DATA[CM.StageX[(int)nSTAGE], CM.pSpindle2Cam_StageCenter].Pos - CM.DATA[CM.StageX[(int)nSTAGE], CM.pMappingCam_StageCenter].Pos);
                                CDbl.Is[CDbl.Sp2FirstLineY[(int)nSTAGE]] = CM.DATA[CM.SpindleY2, CM.StageCenter[(int)nSTAGE]].Pos - (TopPos.y - CM.DATA[CM.AlignY, CM.StageCenter[(int)nSTAGE]].Pos);
                                CDbl.Is[CDbl.StageFirstLineT[(int)nSTAGE]] = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;
                            }
                            //TOP LINE MARK TH 값
                            CurTh = CM.STS[CM.StageT[(int)nSTAGE]].CurrentPosition;
                            CDbl.Is[CDbl.Btm2PointAngle] = cMATH.GetAngle(DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x, DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y, BtmPos.x, BtmPos.y);
                            CDbl.Is[CDbl.TopBtmAngle] = cMATH.GetAlignment(TopPos.x, TopPos.y, BtmPos.x, BtmPos.y, CurTh, Center, ref DICING_.Result.Cut[(int)nSTAGE, g, c].P1End, ref DICING_.Result.Cut[(int)nSTAGE, g, c].P2End, ref DICING_.Result.Cut[(int)nSTAGE, g, c].PointT, false);
                            LogWR_.SaveMeasireDataLog(nSTAGE.ToString() + "-TX:" + TopPos.x.ToString() + "/TY:" + TopPos.y.ToString() + "/BX:" + BtmPos.x.ToString() + "/BY:" + BtmPos.y.ToString() + "/CT:" + CurTh.ToString() + "/CX:" + Center.x.ToString() + "/CY:" + Center.y.ToString(), "");
                            LogWR_.SaveMeasireDataLog("RP1_X:" + DICING_.Result.Cut[(int)nSTAGE, g, c].P1End.x.ToString() + "/RP1_Y:" + DICING_.Result.Cut[(int)nSTAGE, g, c].P1End.y.ToString() + "/RP2_X:" + DICING_.Result.Cut[(int)nSTAGE, g, c].P2End.x.ToString() + "/RP2_Y:" + DICING_.Result.Cut[(int)nSTAGE, g, c].P2End.y.ToString() + "/RT:" + DICING_.Result.Cut[(int)nSTAGE, g, c].PointT.ToString() + "/신축성" + (Math.Round(CDbl.Is[CDbl.TopBtmAngle], 3)), "");
                            LogWR_.SaveMeasireDataLog("3P_Angle:" + (Math.Round(CDbl.Is[CDbl.Angle3Point], 3)).ToString() + "/TopLineAngle:" + (Math.Round(CDbl.Is[CDbl.Top2PointAngle], 3)).ToString() + "/BtmLineAngle:" + (Math.Round(CDbl.Is[CDbl.Btm2PointAngle], 3)).ToString() + "/LastTopBtmAngle:" + (Math.Round(CDbl.Is[CDbl.TopBtmAngle], 3)).ToString(), "");
                            DICING_.Result.Cut[(int)nSTAGE, g, c].TopBtmAngle = Math.Round(CDbl.Is[CDbl.TopBtmAngle], 3);
                            DICING_.Result.Cut[(int)nSTAGE, g, c].BtmLength = Math.Round(CDbl.Is[CDbl.MarkBtmLength], 3);
                            if (CMD.Is[CMD.UseCneterIndexOffset] == (int)eUSE.Use) {
                                int CenterOfffsetCh = c;
                                bool bFirst = true; // true : ch1 / false : ch2
                                if (!cMATH.IsEven(CenterOfffsetCh)) CenterOfffsetCh -= 1;
                                else {
                                    CenterOfffsetCh += 1;
                                    bFirst = false;
                                }
                                if (DICING_.Saw[c].CenterAlignCount > 0) {
                                    double CenterOffsetPosY, TopCenterOffsetX = 0, TopCenterOffsetY = 0, BtmCenterOffsetX = 0, BtmCenterOffsetY = 0;
                                    dxy CurCenter;
                                    for (int n = 0; n < DICING_.Saw[c].CenterAlignCount; n++) {
                                        CenterOffsetPosY = DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.y + (DICING_.Saw[c].CenterAlignIndex[n] * DICING_.Saw[c].Pitch);
                                        while (!Move_CamMuti(th, "", "TOP LINE CENTER MARK POSITION 검사하려 이송", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], DICING_.Result.Cut[(int)nSTAGE, g, c].P1Start.x, CenterOffsetPosY, DICING_.Result.Cut[(int)nSTAGE, g, c].PointT)) ;
                                        CurCenter.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                        CurCenter.y = CM.STS[CM.AlignY].CurrentPosition;
                                        if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true, 1)) {
                                            if (CBit.Check(CBit.ReCheckMappingAlign) || CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                            SetWarnningLabel(nSTAGE);
                                            ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?");
                                            int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                            while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 매칭 실패")) {
                                                if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                                    if (WaitingTime <= WarningDelayCnt) {
                                                        if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                            if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                            else {
                                                                DEF.SetWarningEvent(eWarResult.No);
                                                                UTIL_.DELAY(100);
                                                            }
                                                        }
                                                    }
                                                    WarningDelayCnt++;
                                                }
                                            };
                                            ChkWarnningReset();
                                            if (CW.ConfirmUser[CW.RunningMassage].result) {
                                                DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].x = Math.Round(CurCenter.x - CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition, 4);
                                                DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].y = Math.Round(CurCenter.y - CM.STS[CM.AlignY].CurrentPosition, 4);
                                            } // 매뉴얼 셋팅
                                            else {
                                                CE.On(CE.StageBtmLastMarkMatchingFail[(int)nSTAGE]);
                                                if (bMF) return -1;
                                                if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                                goto ReStartAlign;
                                            } // 실패 배출?
                                        } // 마크 검사 실패
                                        else {
                                            if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                            DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].x = Math.Round(DEF.MappingAlign.x, 4);
                                            DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].y = Math.Round(DEF.MappingAlign.y, 4);
                                        }
                                        TopCenterOffsetX += DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].x;
                                        TopCenterOffsetY += DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].y;
                                        LogWR_.SaveYOffsetDataLog("[" + nSTAGE.ToString() + "/Ch" + (CenterOfffsetCh + 1).ToString() + "] 1P CenterOffset " + (n + 1).ToString() + " : " + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].x.ToString() + "/" + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenter[n].y.ToString(), "");
                                    } // top 라인 
                                    for (int n = 0; n < DICING_.Saw[c].CenterAlignCount; n++) {
                                        CenterOffsetPosY = DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.y + (DICING_.Saw[c].CenterAlignIndex[n] * DICING_.Saw[c].Pitch);
                                        while (!Move_CamMuti(th, "", "BTM LINE CENTER MARK POSITION 검사하려 이송", CM.StageX[(int)nSTAGE], CM.AlignY, CM.StageT[(int)nSTAGE], DICING_.Result.Cut[(int)nSTAGE, g, c].P2Start.x, CenterOffsetPosY, DICING_.Result.Cut[(int)nSTAGE, g, c].PointT)) ;
                                        CurCenter.x = CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition;
                                        CurCenter.y = CM.STS[CM.AlignY].CurrentPosition;
                                        if (0 != MatchResult(th, (int)eCAM.Mapping, c, ref DEF.MappingAlign, true, 1)) {
                                            if (CBit.Check(CBit.ReCheckMappingAlign) || CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                            SetWarnningLabel(nSTAGE);
                                            ChkWarnningMappingAlign(th, CW.RunningMassage, nSTAGE, g, c, "Do you want to enter current position as the matching mark center location ?");
                                            int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                            while (UTIL_.WaitWarning(th, CW.RunningMassage, "얼라인 매칭 실패")) {
                                                if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                                    if (WaitingTime <= WarningDelayCnt) {
                                                        if (CW.ConfirmUser[CW.RunningMassage].useable) {
                                                            if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                            else {
                                                                DEF.SetWarningEvent(eWarResult.No);
                                                                UTIL_.DELAY(100);
                                                            }
                                                        }
                                                    }
                                                    WarningDelayCnt++;
                                                }
                                            };
                                            ChkWarnningReset();
                                            if (CW.ConfirmUser[CW.RunningMassage].result) {
                                                DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].x = Math.Round(CurCenter.x - CM.STS[CM.StageX[(int)nSTAGE]].CurrentPosition, 4);
                                                DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].y = Math.Round(CurCenter.y - CM.STS[CM.AlignY].CurrentPosition, 4);
                                            } // 매뉴얼 셋팅
                                            else {
                                                CE.On(CE.StageBtmLastMarkMatchingFail[(int)nSTAGE]);
                                                if (bMF) return -1;
                                                if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                                                goto ReStartAlign;
                                            } // 실패 배출?
                                        } // 마크 검사 실패
                                        else {
                                            if (CBit.Check(CBit.MappingReCheckFlog)) goto ReStartAlign;
                                            DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].x = Math.Round(DEF.MappingAlign.x, 4);
                                            DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].y = Math.Round(DEF.MappingAlign.y, 4);
                                        }
                                        BtmCenterOffsetX += DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].x;
                                        BtmCenterOffsetY += DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].y;
                                        LogWR_.SaveYOffsetDataLog("[" + nSTAGE.ToString() + "/Ch" + (CenterOfffsetCh + 1).ToString() + "] 2P CenterOffset " + (n + 1).ToString() + " : " + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].x.ToString() + "/" + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenter[n].y.ToString(), "");
                                    } // btm 라인 

                                    double dCenterYOffset;
                                    double dCenterIndexOffset;
                                    if (bFirst) {
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.x = Math.Round(-(BtmCenterOffsetX / DICING_.Saw[c].CenterAlignCount), 4); //top x
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.y = Math.Round(BtmCenterOffsetY / DICING_.Saw[c].CenterAlignCount, 4); //top y
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.x = Math.Round(TopCenterOffsetX / DICING_.Saw[c].CenterAlignCount, 4); //btm x
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.y = Math.Round(TopCenterOffsetY / DICING_.Saw[c].CenterAlignCount, 4); //btm y 
                                    } //ch1
                                    else {
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.x = Math.Round(TopCenterOffsetX / DICING_.Saw[c].CenterAlignCount, 4); //top x
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.y = Math.Round(TopCenterOffsetY / DICING_.Saw[c].CenterAlignCount, 4); //top y
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.x = Math.Round(-(BtmCenterOffsetX / DICING_.Saw[c].CenterAlignCount), 4); //btm x
                                        DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.y = Math.Round(BtmCenterOffsetY / DICING_.Saw[c].CenterAlignCount, 4); //btm y
                                    } //ch2
                                    dCenterYOffset = Math.Round(-DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.x / 2, 4);
                                    dCenterIndexOffset = Math.Round(-dCenterYOffset + (DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.x / 2), 4); //Math.Round(-(DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.x / 2) + (DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.x / 2), 4);
                                    if (CMC.Is[CMC.CenterOffsetMinimum] != 0) {
                                        if (dCenterYOffset < CMC.Is[CMC.CenterOffsetMinimum]) dCenterYOffset = CMC.Is[CMC.CenterOffsetMinimum];
                                        if (dCenterIndexOffset < CMC.Is[CMC.CenterOffsetMinimum]) dCenterIndexOffset = CMC.Is[CMC.CenterOffsetMinimum];
                                    }
                                    if (CMC.Is[CMC.CenterOffsetMaximum] != 0) {
                                        if (dCenterYOffset > CMC.Is[CMC.CenterOffsetMaximum]) dCenterYOffset = CMC.Is[CMC.CenterOffsetMaximum];
                                        if (dCenterIndexOffset > CMC.Is[CMC.CenterOffsetMaximum]) dCenterIndexOffset = CMC.Is[CMC.CenterOffsetMaximum];
                                    }
                                    DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].CenterYOffset = dCenterYOffset;
                                    DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].CenterIndexOffset = dCenterIndexOffset; //Math.Round(-dCenterYOffset + (DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.x / 2), 4); //Math.Round(-(DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.x / 2) + (DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.x / 2), 4);
                                    LogWR_.SaveYOffsetDataLog("[" + nSTAGE.ToString() + "/Ch" + (CenterOfffsetCh + 1).ToString() + "] 1P Center Ave : " + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.x.ToString() + "/" + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].TopCenterAve.y.ToString(), "");
                                    LogWR_.SaveYOffsetDataLog("[" + nSTAGE.ToString() + "/Ch" + (CenterOfffsetCh + 1).ToString() + "] 2P Center Ave : " + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.x.ToString() + "/" + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].BtmCenterAve.y.ToString(), "");
                                    LogWR_.SaveYOffsetDataLog("[" + nSTAGE.ToString() + "/Ch" + (CenterOfffsetCh + 1).ToString() + "] Center Index Offset : " + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].CenterIndexOffset.ToString() + "/ Center YOffset : " + DICING_.Result.Cut[(int)nSTAGE, g, CenterOfffsetCh].CenterYOffset.ToString(), "");
                                }
                            } //CENTER OFFSET 기능 적용!
                            #endregion >> 끝위치 각도 틀어짐 PROCESS <<
                        } // TOP/BOTTOM 
                    } //ALIGN USE!
                    #endregion >> 고배율 카메라
                } //CHANEL
                if (CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use && eMCStatus == eMachineStatus.AUTO && CBit.Is[CBit.IndexAutoSaveMode]) {
                    CInt.Is[CInt.IndexAutoSaveBackUpDataCnt]++;
                }
            } //GROUP
            LOT.Info[th].AlignmentEnd = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            // 다이싱 컷팅 위치 연산 
            #region >> TOP/BTM 얼라인 모드에서만 다이싱 컷팅 위치 연산
            for (int g = 0; g < DICING_.GroupCnt + 1; g++) {
                for (int c = 0; c < DICING_.ChannelCnt + 1; c++) {
                    if (DICING_.Saw[c].AllSkip) continue;
                    if (bMF && CBit.Is[CBit.ManualUseSelectCh]) {
                        if (CInt.Is[CInt.ManualUseSelectCh] != c) continue;
                    } // 메뉴얼 컷팅일 경우 진행 채널 확인!
                    if (CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.TopBtm && CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use) {
                        if (!ChkAngle(DICING_.Result.Cut[(int)nSTAGE, g, c].TopBtmAngle)) {
                            CE.On(CE.emsLastPointAngleFail[(int)nSTAGE], 300);
                            if (bMF) return -1;
                            goto ReStartAlign;
                        }
                        WorkingTable((int)nSTAGE, g, c, DICING_.Result.Cut[(int)nSTAGE, g, c].Standard, DICING_.Result.Cut[(int)nSTAGE, g, c].TopBtmAngle, true, "TopBtmMappingAlign_GetSawingPosition"); //현재 검사 CH 얼라인 후 CUTTING 자리 확인
                    } // TOP/BTM 얼라인 모드에서만 센터 옵셋 적용 !
                }
                if (CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.TopBtm) {
                    LOT.WriteLotWorkingInfo(DICING_.Result.Cut[(int)nSTAGE, g, 0].TopLength, DICING_.Result.Cut[(int)nSTAGE, g, 0].BtmLength, DICING_.Result.Cut[(int)nSTAGE, g, 0].TopCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 0].BtmCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 0].CenterYOffset,
                        DICING_.Result.Cut[(int)nSTAGE, g, 1].TopLength, DICING_.Result.Cut[(int)nSTAGE, g, 1].BtmLength, DICING_.Result.Cut[(int)nSTAGE, g, 1].TopCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 1].BtmCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 1].CenterYOffset, DICING_.Result.Cut[(int)nSTAGE, g, 0].CenterIndexOffset, DICING_.Result.Cut[(int)nSTAGE, g, 1].CenterIndexOffset);

                    //실시간 저장함.
                    LogWR_.SaveCenterOffsetLog(DICING_.Result.Cut[(int)nSTAGE, g, 0].TopLength, DICING_.Result.Cut[(int)nSTAGE, g, 0].BtmLength, DICING_.Result.Cut[(int)nSTAGE, g, 0].TopCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 0].BtmCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 0].CenterYOffset,
                                               DICING_.Result.Cut[(int)nSTAGE, g, 1].TopLength, DICING_.Result.Cut[(int)nSTAGE, g, 1].BtmLength, DICING_.Result.Cut[(int)nSTAGE, g, 1].TopCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 1].BtmCenterAve.x, DICING_.Result.Cut[(int)nSTAGE, g, 1].CenterYOffset,
                                               BLADE_.UseExposure[(int)eSpindle.Sp1], BLADE_.UseExposure[(int)eSpindle.Sp2], DICING_.Result.Cut[(int)nSTAGE, g, 0].CenterIndexOffset, DICING_.Result.Cut[(int)nSTAGE, g, 1].CenterIndexOffset, "");
                } //
            }
        #endregion << TOP/BTM 얼라인 모드에서만  다이싱 컷팅 위치 연사
        ReMeasure:
            if (0 != WarpageChecking(nSTAGE, "WARPAGE MEASHREMENT")) {
                if (CBit.Is[CBit.JobCancel[(int)nSTAGE]]) goto JobCancel;
                goto ReMeasure;
            } // 슬립 컷팅 사용 시 
        JobCancel:
            AirBlow(false);
            LogSherlock(th, nSTAGE.ToString() + "MarkAlign", "END");
            while (!C.Mapping.MoveZ(th, CM.pRdy, "", "MoveMappingCamZReadyPos")) ;
            if (CBit.Check(CBit.ReCheckMappingAlign)) goto ReStartAlign;
            if (CMD.Is[CMD.SpCamStandardMarkSerching] == (int)eSpCam.All && CBit.Is[CBit.MappingWait]) {
                CBit.Set(th, CBit.StageMappingWait[(int)nSTAGE], true, (nSTAGE).ToString() + " SPINDLE CAMERA STANDARD MARK 검사 활성화 맵-핑 얼라인 작업 대기 플러그 ON");
            }
            CBit.Set(th, CBit.MappingWait, false, "MAPPING 검사 대기 플러그 OFF");
            tStamp.Stop();
            CDbl.Is[CDbl.AlignVisionCycleTime] = tStamp.ElapsedMilliseconds / 1000;
            LOT.Info[th].AlignmentTact = TimeSpan.FromMilliseconds(tStamp.ElapsedMilliseconds).ToString(@"hh\:mm\:ss\.fff");
            GetDualDicingData(nSTAGE);
            WorkDualDicingCuttingMode((int)nSTAGE);
            LOT.SendInfo(th, nSTAGE == 0 ? T.Stage1 : T.Stage2);
            CBit.Set(th, CBit.StageMapping[(int)nSTAGE], false); // 맵핑 작업 완료!
            LogClass(th, comment + "[TACK = " + tStamp.ElapsedMilliseconds.ToString() + " msec / " + tStamp.Elapsed.ToString() + " sec]", "END");
            return 0;
        }

        #region MODULE
        public void GetMatchingCurPos(eCAM nCAM, eTable nSTAGE, ref dxyt GetPos) {
            int mCY = CM.AlignY;
            if (nCAM == eCAM.Spindle1) mCY = CM.SpindleY1;
            else if (nCAM == eCAM.Spindle2) mCY = CM.SpindleY2;
            GetPos.x = LAB_.GetActPos(CM.StageX[(int)nSTAGE]);
            GetPos.t = LAB_.GetActPos(CM.StageT[(int)nSTAGE]);
            GetPos.y = LAB_.GetActPos(mCY);
        } //현재 위치값 가지고 오는 함수.
        public void GetXYTCurrentPosAddOffsetPitch(int isCAM, int isSTAGE, dxyzt dOffset, ref dxyzt GetPos) {
            int mCY = CM.AlignY;
            int mCZ = CM.AlignZ;
            if (isCAM == (int)eCAM.Spindle1) {
                mCY = CM.SpindleY1;
                mCZ = CM.SpindleZ1;
            }
            else if (isCAM == (int)eCAM.Spindle2) {
                mCY = CM.SpindleY2;
                mCZ = CM.SpindleZ2;
            }
            GetPos.x = LAB_.GetActPos(CM.StageX[isSTAGE]) + dOffset.x;
            GetPos.y = LAB_.GetActPos(mCY) + dOffset.y;
            GetPos.z = LAB_.GetActPos(mCZ);
            GetPos.t = LAB_.GetActPos(CM.StageT[isSTAGE]) + dOffset.t;
        } //현재 위치에서 비전 결과값 환산하는 함수

        public bool ChkSheetSize(double dSheetLength, int Ch) {
            CDbl.Is[CDbl.MarkLength] = dSheetLength;
            double minusLimit = CMD.Is[CMD.ElasticityMinusLimit];
            double plusLimit = CMD.Is[CMD.ElasticityPlusLimit];
            if (CMC.Is[CMC.UseIndexParaAutoSave] == (int)eUSE.Use) {
                if (Ch == 0) {
                    minusLimit  = CMD.Is[CMD.AutoElasticityMinusLimit];
                    plusLimit   = CMD.Is[CMD.AutoElasticityPlusLimit];
                }
                else {
                    minusLimit  = CMD.Is[CMD.AutoElasticityMinusLimitCh2];
                    plusLimit   = CMD.Is[CMD.AutoElasticityPlusLimitCh2];
                }
            }
            if ((minusLimit > dSheetLength) || (plusLimit < dSheetLength)) return false;
            return true;
        } // 자재 사이즈 확인 
        public bool ChkAngle(double t) {
            if (Math.Abs(t) > 1) return false;
            return true;
        }
        public bool ChkStageCenter(eTable stage, dxyzt point1, dxyzt point2, dxyzt point3, dxyzt point4) {
            double stageCenterX = CM.DATA[CM.StageX[(int)stage], CM.pMappingCam_StageCenter].Pos;
            double stageCenterY = CM.DATA[CM.AlignY, CM.StageCenter[(int)stage]].Pos;
            double barCenterX   = point2.x - point1.x;
            double barCenterY   = point3.y - point1.y;
            double OffsetX      = barCenterX - stageCenterX;
            double OffsetY      = barCenterY - stageCenterY;

            LogWR_.SaveStageCenter(stage.ToString() + " Center X : " + stageCenterX.ToString() + " / Center Y : " + stageCenterY.ToString() + " / Bar Cetner X : " + barCenterX.ToString() + " / Bar Center Y : " + barCenterY.ToString() + " / Offset X : " + OffsetX.ToString() + " / Offset Y : " + OffsetY.ToString(), "");
            return true;
        }

        public int WorkingTable(int iStage, int iGroup, int iCh, dxyt StartPos, double tAngle, bool bVision, string comment)
        {
            double IndexOffset = iStage == (int)eTable.Stage1 ? DICING_.Saw[iCh].YIndexOffset1 : DICING_.Saw[iCh].YIndexOffset2;
            double YIndexOffset = Math.Round(((DICING_.Result.Cut[iStage, iGroup, iCh].TopLength + DICING_.Result.Cut[iStage, iGroup, iCh].BtmLength) / 2) + IndexOffset, 4);
            double YIndexPitch = DICING_.Saw[iCh].Total - 1 == 0 ? 0 : YIndexOffset / (DICING_.Saw[iCh].Total + DICING_.Saw[iCh].AddFirst + DICING_.Saw[iCh].AddLast - 1);
            double TIndexPitch = DICING_.Saw[iCh].Total - 1 == 0 ? 0 : tAngle / (DICING_.Saw[iCh].Total + DICING_.Saw[iCh].AddFirst + DICING_.Saw[iCh].AddLast - 1);
            bool bUseYOffset = true; //CMC.Is[CMC.UseYIndexOffset] == (int)eUSE.Use ? true : false;
            bool bUseThOffset = true; //CMC.Is[CMC.UseThIndexOffset] == (int)eUSE.Use ? true : false;
            if (!bUseYOffset) YIndexOffset = 0; // y 인덱스 옵셋 사용 안함.
            if (!bUseThOffset) TIndexPitch = 0; // th 인덱스 옵셋 사용 안함.
            double CenterYOffset = 0;
            CDbl.Is[CDbl.YIndexOffset] = Math.Round(YIndexOffset, 4);
            CDbl.Is[CDbl.CenterIndexOffset] = DICING_.Result.Cut[iStage, iGroup, iCh].CenterIndexOffset;
            CDbl.Is[CDbl.TIndexOffset] = Math.Round(tAngle, 4);
            if (CMD.Is[CMD.MappingVisionPoint] == (int)eAlign.TopBtm && CMD.Is[CMD.UseCneterIndexOffset] == (int)eUSE.Use && CMD.Is[CMD.UseCenterIndexOffsetData] == (int)eUSE.Use) {
                CenterYOffset = DICING_.Result.Cut[iStage, iGroup, iCh].CenterYOffset;
                YIndexOffset = Math.Round(YIndexOffset + DICING_.Result.Cut[iStage, iGroup, iCh].CenterIndexOffset, 4);
                YIndexPitch = DICING_.Saw[iCh].Total - 1 == 0 ? 0 : YIndexOffset / (DICING_.Saw[iCh].Total + DICING_.Saw[iCh].AddFirst + DICING_.Saw[iCh].AddLast - 1);
                StartPos.y += CenterYOffset;
            } //TOP/BTM 얼라인 모드 중에 CENTER OFFSET 적용 이면 

            string sLOG = comment + ETC.NewLine
                                + "Stage" + ETC.cspTab + iStage.ToString() + ETC.cspTab + "Group" + ETC.cspTab + iGroup.ToString() + ETC.cspTab + "Channel" + ETC.cspTab + iCh.ToString() + ETC.NewLine
                                + "Cut" + ETC.cspTab + DICING_.Saw[iCh].Total.ToString() + ETC.cspTab + "First Add" + ETC.cspTab + DICING_.Saw[iCh].AddFirst.ToString() + ETC.cspTab + "Last Add" + ETC.cspTab + DICING_.Saw[iCh].AddLast.ToString() + ETC.NewLine
                                + "Top" + ETC.cspTab + DICING_.Result.Cut[iStage, iGroup, iCh].TopLength.ToString() + ETC.cspTab + "Btm" + ETC.cspTab + DICING_.Result.Cut[iStage, iGroup, iCh].BtmLength.ToString() + ETC.cspTab + "ParaOffsetY" + ETC.cspTab + IndexOffset.ToString() + ETC.NewLine
                                + "신축성 Y" + ETC.cspTab + YIndexOffset.ToString() + ETC.cspTab + "OffsetY " + ETC.cspTab + YIndexPitch.ToString() + ETC.cspTab + "신축성 T" + ETC.cspTab + tAngle.ToString() + ETC.cspTab + "OffsetT " + ETC.cspTab + TIndexPitch.ToString() + ETC.cspTab + bUseThOffset.ToString() + ETC.NewLine
                                + "CenterYOffset" + ETC.cspTab + CenterYOffset.ToString() + ETC.cspTab + "CenterIndexOffset" + ETC.cspTab + DICING_.Result.Cut[iStage, iGroup, iCh].CenterIndexOffset.ToString() + ETC.NewLine;

            LogWR_.SaveYOffsetDataLog("[STAGE" + (iStage + 1).ToString() + "] 1 POINT CALIBRATION NUMBER : " + DICING_.Saw[iCh].Total.ToString() + "/ OFFSET : " + DICING_.Result.Cut[iStage, iGroup, iCh].TopLength.ToString(), "");
            LogWR_.SaveYOffsetDataLog("[STAGE" + (iStage + 1).ToString() + "] 2 POINT CALIBRATION NUMBER : " + DICING_.Saw[iCh].Total.ToString() + "/ OFFSET : " + DICING_.Result.Cut[iStage, iGroup, iCh].BtmLength.ToString(), "");
            DICING_.Result.Cut[iStage, iGroup, iCh].OffsetY = YIndexOffset;
            DICING_.Result.Cut[iStage, iGroup, iCh].IndexOffsetY = YIndexPitch;

            CDbl.Is[CDbl.TopLength[iStage]] = DICING_.Result.Cut[iStage, iGroup, iCh].TopLength;
            CDbl.Is[CDbl.BTMLength[iStage]] = DICING_.Result.Cut[iStage, iGroup, iCh].BtmLength;

            Offsetpoint1[0] = 0;
            Offsetpoint2[0] = 0;
            OffsetTpoint[0] = 0;
            //ADD CUTTING 220507 HK.PARK 얼라인 마크에서 라인 추가 기능
            if (DICING_.Saw[iCh].AddFirst > 0) {
                for (int n = 0; n < DICING_.Saw[iCh].AddFirst; n++) {
                    StartPos.y -= DICING_.Saw[iCh].Pitch;
                }
            }

            double MutiCutLenge = 0;
            for (int p = 0; p < DICING_.Saw[iCh].Total + DICING_.Saw[iCh].AddFirst + DICING_.Saw[iCh].AddLast; p++) {
                if (DICING_.Saw[iCh].MutiCutMode) {
                    double cutpitch = cMATH.IsEven(p) ? DICING_.Saw[iCh].SecondCuttingPitch : DICING_.Saw[iCh].Pitch;
                    if (p == 0) MutiCutLenge = 0;
                    else MutiCutLenge += cutpitch;
                    DICING_.Result.Standard[iStage, iGroup, iCh, p].y = StartPos.y + MutiCutLenge;
                }
                else DICING_.Result.Standard[iStage, iGroup, iCh, p].y = StartPos.y + (p * DICING_.Saw[iCh].Pitch);
                DICING_.Result.Standard[iStage, iGroup, iCh, p].x = StartPos.x;
                DICING_.Result.Standard[iStage, iGroup, iCh, p].t = StartPos.t;
                if (!bVision) { //매컷 라인 보정V시
                    DICING_.Result.Offset[iStage, iGroup, iCh, p].y = (Offsetpoint1[p] + Offsetpoint2[p]) / 2;
                    DICING_.Result.Offset[iStage, iGroup, iCh, p].t = OffsetTpoint[p];
                }
                else { // 시작 끝 위치 인식후 N보정시 
                    DICING_.Result.Offset[iStage, iGroup, iCh, p].y = YIndexPitch * p;
                    DICING_.Result.Offset[iStage, iGroup, iCh, p].t = TIndexPitch * p;
                }
                sLOG += p.ToString("000") + ETC.cspTab + "Y" + ETC.cspTab + DICING_.Result.Standard[iStage, iGroup, iCh, p].y.ToString("0.000") + ETC.cspTab + "X" + ETC.cspTab + DICING_.Result.Standard[iStage, iGroup, iCh, p].x.ToString("0.000") + ETC.cspTab + "T" + ETC.cspTab +
                    DICING_.Result.Standard[iStage, iGroup, iCh, p].t.ToString("0.000") + ETC.cspTab + "Offset Y" + ETC.cspTab + DICING_.Result.Offset[iStage, iGroup, iCh, p].y.ToString() + ETC.cspTab + "Offset T" + ETC.cspTab + DICING_.Result.Offset[iStage, iGroup, iCh, p].t.ToString() + ETC.NewLine;
            }
            LogWR_.SaveLogSheetMappingCamPos(iCh, sLOG, ((eTable)iStage).ToString());
            return 0;
        } // 다이싱 위치 연산

        public void GetSlitMeauserData(eTable nSTAGE, int nG, int nC, int IdxX, int FirstY, int CurY, int OldY, ref string DataLog) {
            if (FirstY == CurY) {
                for (int y = 0; y <= CurY; y++) {
                    for (int x = 0; x < IdxX; x++) {
                        DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, y] = DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, CurY];
                        DataLog += "X" + ETC.cspTab + x.ToString() + ETC.cspTab + "Y" + ETC.cspTab + y.ToString() + ETC.cspTab + "THICKNESS" + ETC.cspTab + DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, y].ToString() + ETC.NewLine;
                    }
                }
            } //첫 두께 측정 라인
            else {
                double dGradient;
                for (int x = 0; x < IdxX; x++) {
                    int nEndY = OldY;
                    dGradient = (DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, CurY] - DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, nEndY]) / (DICING_.Slit[(int)nSTAGE, nG, nC].Y[CurY] - DICING_.Slit[(int)nSTAGE, nG, nC].Y[nEndY]);
                    DataLog += "GRADIENT" + ETC.cspTab + dGradient.ToString() + ETC.NewLine;
                    DataLog += "THICKNESS" + ETC.cspTab + x.ToString() + "|" + CurY.ToString() + ETC.cspTab + DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, CurY].ToString() + ETC.cspTab + "THICKNESS" + ETC.cspTab + x.ToString() + "|" + nEndY.ToString() + ETC.cspTab + DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, nEndY].ToString() + ETC.cspTab + "Y" + ETC.cspTab + CurY.ToString() + ETC.cspTab + DICING_.Slit[(int)nSTAGE, nG, nC].Y[CurY].ToString() + ETC.cspTab + "Y" + ETC.cspTab + nEndY.ToString() + ETC.cspTab + DICING_.Slit[(int)nSTAGE, nG, nC].Y[nEndY].ToString() + ETC.NewLine;
                    for (int y = nEndY; y < CurY; y++) {
                        if (y == nEndY || y == CurY) continue;
                        DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, y] = DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, y - 1] + (dGradient * (DICING_.Slit[(int)nSTAGE, nG, nC].Y[y] - DICING_.Slit[(int)nSTAGE, nG, nC].Y[y - 1]));
                        DataLog += "X" + ETC.cspTab + x.ToString() + ETC.cspTab + "Y" + ETC.cspTab + y.ToString() + ETC.cspTab + "THICKNESS" + ETC.cspTab + DICING_.Slit[(int)nSTAGE, nG, nC].Thickness[x, y].ToString() + ETC.NewLine;
                    }
                }
            } //중간 중간 두께 측정 라인
        }
        public int WarpageChecking(eTable nSTAGE, string comment) {
        RetryMeasure:
            if (CMD.Is[CMD.UseWarpage] != (int)eUSE.Use || CBit.Is[CBit.JobCancel[(int)nSTAGE]]) return 0;
            string LogSlit = "STAGE" + ((int)nSTAGE).ToString() + ETC.cspTab;
            if (CMD.Is[CMD.WarpageMode] == (int)eWarpage.Point) {
                LogSlit += "9 POINT" + ETC.NewLine;
                DEF.AddMessage(th, comment + " [9 POINT]");
            }
            else {
                LogSlit += "SELECT LINE" + ETC.NewLine;
                DEF.AddMessage(th, comment + " [CUT LINE]");
            }
            CamAir(false);
            DICING_.IniSlitData((int)nSTAGE);
            double MeasureStart = Environment.TickCount;
            double OneMeasureStart = 0;
            for (int g = 0; g < DICING_.GroupCnt + 1; g++) {
                for (int c = 0; c < DICING_.ChannelCnt + 1; c++) {
                    if (bMF) {
                        if (CBit.Is[CBit.ManualUseSelectCh])
                            if (CInt.Is[CInt.ManualUseSelectCh] != c) continue;
                    }
                    CInt.Is[CInt.CurSlitCh] = c;
                    CDbl.Is[CDbl.FilmCenterT] = DICING_.Result.Standard[(int)nSTAGE, g, c, 0].t;
                    CDbl.Is[CDbl.FilmDitance] = Math.Abs((CM.DATA[CM.StageX[(int)nSTAGE], CM.pMappingCam_StageCenter].Pos - DICING_.Pos[(int)nSTAGE, g, c].X[0]) - (CM.DATA[CM.StageX[(int)nSTAGE], CM.pMappingCam_StageCenter].Pos - DICING_.Pos[(int)nSTAGE, g, c].X[1]));
                    CDbl.Is[CDbl.FilmCenterX] = DICING_.Result.Standard[(int)nSTAGE, g, c, 0].x + (CDbl.Is[CDbl.FilmDitance] / 2);

                    int SlitXCnt = (200 < CMD.Is[CMD.SlitMeasureX]) ? 200 : (int)CMD.Is[CMD.SlitMeasureX];
                    int SlitYCnt = DICING_.Saw[c].Total < CMD.Is[CMD.SlitMeasureY] ? DICING_.Saw[c].Total : (int)CMD.Is[CMD.SlitMeasureY];
                    int nIndexCntX = CMD.Is[CMD.WarpageMode] == (int)eWarpage.Point ? 3 : SlitXCnt;
                    int nIndexCntY = CMD.Is[CMD.WarpageMode] == (int)eWarpage.Point ? 3 : SlitYCnt;
                    //int nBuf = (int)CMD.Is[CMD.SlitMeaureFirstSkipCnt] == 0 ? 0 : 1;
                    int nFirstIdxY = (int)CMD.Is[CMD.SlitMeaureFirstSkipCnt];// + nBuf;
                    int nBuf = (int)CMD.Is[CMD.SlitMeaureLastSkipCnt] == 0 ? 0 : 1;
                    int nLastIdxY = DICING_.Saw[c].Total - (int)CMD.Is[CMD.SlitMeaureLastSkipCnt] - nBuf;
                    int nLMeasureCnt = nFirstIdxY;
                    int nOldMeasureCnt = 0;
                    int nPitchCnt = 0;
                    if (nIndexCntY > 2) {
                        nPitchCnt = (int)(((nLastIdxY - nFirstIdxY) + 1) / (nIndexCntY));
                    }
                    double MeasureZPos;
                    double SawDistance = DICING_.Saw[c].Ditance;
                    if (CMC.Is[CMC.UseMappingAlign] == (int)eUSE.Use || CMD.Is[CMD.MappingVisionPoint] != (int)eAlign.Skip) {
                        SawDistance = DICING_.Result.Cut[(int)nSTAGE, g, c].Distance;
                    }
                    CDbl.Is[CDbl.WarpageStartX] = cMATH.SawCuttingStartPosition(DICING_.Result.Standard[(int)nSTAGE, g, c, 0].x, SawDistance, CMD.Is[CMD.StartMarginZ1], (int)eSawingDir.Up);
                    CDbl.Is[CDbl.WarpageStartX] = CDbl.Is[CDbl.WarpageStartX] + CMC.Is[CMC.MeasureStartEndMargin];
                    CDbl.Is[CDbl.SlitEndX] = DICING_.Result.Standard[(int)nSTAGE, g, c, 0].x + CDbl.Is[CDbl.FilmDitance] - CMC.Is[CMC.MeasureStartEndMargin];
                    CDbl.Is[CDbl.WarpagePitchX] = Math.Round(Math.Abs(CDbl.Is[CDbl.WarpageStartX] - CDbl.Is[CDbl.SlitEndX]) / (nIndexCntX - 1), 3);
                    if (DICING_.Saw[c].Total <= nIndexCntY) nPitchCnt = 1;

                    LogSlit += "X" + ETC.cspTab + SlitXCnt.ToString() + ETC.NewLine +
                               "Y" + ETC.cspTab + SlitYCnt.ToString() + ETC.NewLine +
                               "PITCH CNT" + ETC.cspTab + nPitchCnt.ToString() + ETC.NewLine;

                    for (int y = 0; y < DICING_.Saw[c].Total; y++) {
                        DICING_.Slit[(int)nSTAGE, g, c].Y[y] = Math.Round(DICING_.Result.Standard[(int)nSTAGE, g, c, y].y, 3);
                        for (int x = 0; x < nIndexCntX; x++) {
                            if (x == 0)                     DICING_.Slit[(int)nSTAGE, g, c].X[x, y] = CDbl.Is[CDbl.WarpageStartX];
                            else if (x == nIndexCntX - 1)   DICING_.Slit[(int)nSTAGE, g, c].X[x, y] = CDbl.Is[CDbl.SlitEndX];
                            else                            DICING_.Slit[(int)nSTAGE, g, c].X[x, y] = Math.Round(CDbl.Is[CDbl.WarpageStartX] + (CDbl.Is[CDbl.WarpagePitchX] * x), 3);

                            Math.Round(DICING_.Slit[(int)nSTAGE, g, c].Z[y] = CMC.Is[CMC.LaserMeasureZeroSetZPos[(int)nSTAGE]], 3);
                        } //x-axis location data

                        if (y == nFirstIdxY || y == nLastIdxY || y == nLMeasureCnt) {
                            CInt.Is[CInt.CurSlitCut] = y; //현재 y방향 번호
                            nLMeasureCnt = y + nPitchCnt;
                            for (int x = 0; x < nIndexCntX; x++) {
                                CInt.Is[CInt.CurSlitMeasureIndex] = x; //현재 x방향(테이블) 라인 번호 
                                if (x == 1 && y == nFirstIdxY) OneMeasureStart = Environment.TickCount;
                                if (CBit.Check(CBit.ReCheckMappingAlign)) return -1;
                                while (!MoveMeasureXYTZ(th, "MoveLaserSensor" + (x + 1).ToString() + "PointPos", (int)nSTAGE, DICING_.Slit[(int)nSTAGE, g, c].X[x, y], DICING_.Slit[(int)nSTAGE, g, c].Y[y], CDbl.Is[CDbl.FilmCenterT], DICING_.Slit[(int)nSTAGE, g, c].Z[y])) End(10);
                                //laser measurement!
                                MeasureZPos = LAB_.GetActPos(CM.AlignZ);
                                if (CMC.Is[CMC.UseMeasureOption] == (int)eMeasureOption.Manual) {
                                    DICING_.Slit[(int)nSTAGE, g, c].Thickness[x, y] = CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness];
                                }
                                else {
                                    if (CMC.Is[CMC.UseLaserMeasureInterlockChecking] == (int)eUSE.Use) {
                                        if (CDbl.Is[CDbl.LaserDistanceStage[(int)nSTAGE]] > CMC.Is[CMC.LaserMeasureInterlockThicness]) {
                                            CE.On(CE.emsLaserMeasureMaxThicknessSpecOver);
                                            CBit.Set(th, CBit.ReCheckMappingAlign, true);
                                            goto MeasureInterlockError;
                                        }
                                        else if (CDbl.Is[CDbl.LaserDistanceStage[(int)nSTAGE]] < CMC.Is[CMC.LaserMeasureInterlockMinThicness]) {
                                            CE.On(CE.emsLaserMeasureMinThicknessSpecOver);
                                            CBit.Set(th, CBit.ReCheckMappingAlign, true);
                                            goto MeasureInterlockError;
                                        }
                                    }

                                    if (bBD) {
                                        DICING_.Slit[(int)nSTAGE, g, c].Thickness[x, y] = 1;
                                    } // 노트북에서 테스트 하려고.
                                    else {
                                        DICING_.Slit[(int)nSTAGE, g, c].Thickness[x, y] = CDbl.Is[CDbl.LaserDistanceStage[(int)nSTAGE]];
                                    }
                                    if (DICING_.Slit[(int)nSTAGE, g, c].Thickness[x, y] <= 0) {
                                        CW.View(th, CW.SlitMeasureResultFail);
                                        int WaitingTime = (int)(CMC.Is[CMC.WarningRunDownDelayTime] * 1000);
                                        WarningDelayCnt = 0;
                                        while (UTIL_.WaitWarning(th, CW.SlitMeasureResultFail, "슬립컷 측정 값 0값보다 작거나 같아서 확인 필요!")) {
                                            if (CMC.Is[CMC.WarningRunDownDelayTime] > 0) {
                                                if (WaitingTime <= WarningDelayCnt) {
                                                    if (CW.ConfirmUser[CW.SlitMeasureResultFail].useable) {
                                                        if (CheckSawing()) UTIL_.DELAY(500); // 다이싱 중이거나 콘텍 중이면 
                                                        else {
                                                            DEF.SetWarningEvent(eWarResult.Ok);
                                                            UTIL_.DELAY(100);
                                                        }
                                                    }
                                                }
                                                WarningDelayCnt++;
                                            }
                                        };
                                        goto RetryMeasure;
                                    }
                                }
                                //laser measurement!
                                if (x == 1 && y == nFirstIdxY) CDbl.Is[CDbl.SlitCutMeasureOneCycleTime] = (Environment.TickCount - OneMeasureStart) / 1000;
                                LogWR_.SaveMeasireDataLog(nSTAGE.ToString() + " WARPAGE MEASUREMENT [" + x.ToString() + "] = " + MeasureZPos.ToString() + "/" + DICING_.Slit[(int)nSTAGE, g, c].Thickness[x, y].ToString(), "");
                            MeasureInterlockError:
                                if (CBit.Check(CBit.ReCheckMappingAlign)) return -1;
                            }
                            GetSlitMeauserData(nSTAGE, g, c, nIndexCntX, nFirstIdxY, y, nOldMeasureCnt, ref LogSlit);
                            nOldMeasureCnt = y;
                            if (CBit.Check(CBit.ReCheckMappingAlign)) return -1;
                        }
                    }
                    if (CMD.Is[CMD.SlitMeaureLastSkipCnt] > 0) {
                        LogSlit += "LAST SKIP LINE" + ETC.NewLine;
                        for (int sy = nLastIdxY; sy < DICING_.Saw[c].Total + DICING_.Saw[c].AddFirst + DICING_.Saw[c].AddLast; sy++) {
                            for (int sx = 0; sx < nIndexCntX; sx++) {
                                DICING_.Slit[(int)nSTAGE, g, c].Thickness[sx, sy] = DICING_.Slit[(int)nSTAGE, g, c].Thickness[sx, nLastIdxY];
                                LogSlit += "X" + ETC.cspTab + sx.ToString() + ETC.cspTab + "Y" + ETC.cspTab + sy.ToString() + ETC.cspTab + "THICKNESS" + ETC.cspTab + DICING_.Slit[(int)nSTAGE, g, c].Thickness[sx, sy].ToString() + ETC.NewLine;
                            }
                        }
                    }
                    cMATH.IsGetArrMaxMinAveValue(DICING_.Slit[(int)nSTAGE, g, c].Thickness, ref DICING_.Slit[(int)nSTAGE, g, c].max, ref DICING_.Slit[(int)nSTAGE, g, c].min, ref DICING_.Slit[(int)nSTAGE, g, c].Average);
                    DICING_.Slit[(int)nSTAGE, g, c].XPitch = CDbl.Is[CDbl.WarpagePitchX];
                    LogWR_.SaveMeasireDataLog(nSTAGE.ToString() + " POINT WARPAGE MIN = " + DICING_.Slit[(int)nSTAGE, g, c].min.ToString() + " MAX = " + DICING_.Slit[(int)nSTAGE, g, c].max.ToString() + " AVE = " + DICING_.Slit[(int)nSTAGE, g, c].Average.ToString() + " / CYCLE-TIME = " + CDbl.Is[CDbl.MeasureCycleTime].ToString(), "MC");
                    LogWR_.SaveLogSlitData(LogSlit, nSTAGE.ToString());
                }
            }
            CDbl.Is[CDbl.MeasureCycleTime] = (Environment.TickCount - MeasureStart) / 1000;
            AirCurtain(true);
            while (!C.Mapping.MoveZ(th, CM.pRdy, "", "MoveMappingCamZReadyPos")) ;
            CBit.Set(th, CBit.RunWarpage[(int)nSTAGE], false);
            return 0;
        }

        public void AirBlow(bool bFLOG) { CDO.Is[CDO.ALING_VISION_BLOW] = bFLOG; }
        public void AirCurtain(bool bFLOG) { CDO.Is[CDO.ALING_VISION_CAM_AIR_CURTAIN] = bFLOG; }
        public void CamAir(bool bFlog)
        {
            CDO.Is[CDO.ALING_VISION_BLOW] = bFlog;
            CDO.Is[CDO.ALING_VISION_CAM_AIR_CURTAIN] = bFlog;
        }

        public void CamShutter(bool bFLOG) {
            CDO.Is[CDO.MappingCam_ShutterOpen] = bFLOG;
            CDO.Is[CDO.MappingCam_ShutterClose] = !bFLOG;
        }
        public bool CamShutter(int tn, string comment, bool bFLOG) {
            if (InfoMappingCamShutter == (int)eUSE.NotUse) return true;
            if (bFLOG == stBIT.Open) {
                CamShutter(true);
                if (!CDO.OldVersion) {
                    if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.MappingCam_ShutterOpen, CDI.MappingCam_ShutterOpen, CDI.MappingCam_ShutterClose, CDO.MappingCam_ShutterOpen, CDO.MappingCam_ShutterClose, 100, comment)) return false;
                }
            } // open
            else {
                if (CM.DATA[CM.AlignZ, CM.pRdy].Pos + 5 < CM.STS[CM.AlignZ].CurrentPosition) {
                    if (!MoveZ(tn, CM.pRdy, "", comment + "MoveMappingCamZReadyPos")) return false;
                }
                CamShutter(false);
                if (!CDO.OldVersion) {
                    if (eRTN.Sucess != WRAP_.RunCylinder(tn, CE.MappingCam_ShutterClose, CDI.MappingCam_ShutterClose, CDI.MappingCam_ShutterOpen, CDO.MappingCam_ShutterClose, CDO.MappingCam_ShutterOpen, 100, comment)) return false;
                }
            } // close
            return true;
        }
        public bool CheckMappingCamShutter(int tn, string comment) {
            if (InfoMappingCamShutter == (int)eUSE.Use) {
                if (!CDI.Is[CDI.MappingCam_ShutterOpen] || !CDO.Is[CDO.MappingCam_ShutterOpen]) {
                    if (!CamShutter(tn, comment, stBIT.Open)) return false;
                }
            }
            return true;
        }

        public bool MoveZ(int tn, int nPos, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (!C.Mapping.CheckMappingCamShutter(tn, "MoveZ_MappingCamShutterOpen")) return false;

            string sLocation = LogWR_.LogPos(CM.AlignZ, nPos, "(ClsMappingVision)MoveZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.AlignZ, nPos, 0.05, false, false, false, cmd, sLog)) return false;
            if (nPos == CM.pRdy) CamShutter(stBIT.Close);
            return true;
        }
        public bool MoveY(int tn, int nPos, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;

            string sLocation = LogWR_.LogPos(CM.AlignY, nPos, "(ClsMappingVision)MoveY");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MOVE(tn, CM.AlignY, nPos, 0.05, false, false, false, cmd, sLog)) return false;
            return true;
        }
        public bool MoveXZ(int tn, int nPos, string cmd, string comment)
        {
            if (!ChkRunMode(tn)) return false;
            if (!C.Mapping.CheckMappingCamShutter(tn, "MoveXZ_MappingCamShutterOpen")) return false;

            int[] axis = { CM.AlignY, CM.AlignZ };
            int[] pos = { nPos, nPos };
            double[] toller = { 0.05, 0.05 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { cmd, "" };

            string sLocation = LogWR_.LogPos(axis, pos, "(ClsMappingVision)MoveXZ");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, axis, pos, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            if (nPos == CM.pRdy) CamShutter(stBIT.Close);
            return true;
        }
        public bool MoveStageCenter(int tn, string cmd, string comment, int iCam, int iStage)
        {
            if (!ChkRunMode(tn)) return false;
            //스테이즈 로더/언로더 위치에서 피커 다운되어 있으면 인터락 처리
            //스테이즈 spindle 위치에서 spindle z 다운되어 있으면 인터락 처리 

            stMoveInfo[] ms = new stMoveInfo[4];
            int[] mt = new int[4];
            double[] toller = { 0.01, 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false, false };
            bool[] bNoChange = { false, false, false, false };
            bool[] bDontStop = { false, false, false, false };
            string[] cmds = { cmd, "", "", "" };
            double LensOffsetX = 0;
            double LensOffsetY = 0;
            double LensOffsetZ = 0;

            if (iCam == (int)eCAM.MappingLow) {
                LensOffsetX = CMC.Is[CMC.MappingHighLowScaleCamDistanceX];
                LensOffsetY = CMC.Is[CMC.MappingHighLowScaleCamDistanceY];
                LensOffsetZ = CMC.Is[CMC.MappingHighLowScaleCamDistanceZ];
            }

            mt[0] = CM.AlignY;
            mt[1] = CM.AlignZ;
            mt[2] = CM.StageX[iStage];
            mt[3] = CM.StageT[iStage];

            ms[0] = CM.GetMoveInfo(mt[0], iStage == 0 ? CM.pStage1_Center : CM.pStage2_Center);
            ms[1] = CM.GetMoveInfo(mt[1], iStage == 0 ? CM.pStage1_Center : CM.pStage2_Center);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pMappingCam_StageCenter);
            ms[3] = CM.GetMoveInfo(mt[3], CM.pMappingCam_StageCenter);

            ms[0].Pos += LensOffsetY;
            ms[1].Pos += LensOffsetZ;
            ms[2].Pos += LensOffsetX;

            if (!C.Mapping.CheckMappingCamShutter(tn, "MoveStageCenter_MappingCamShutterOpen")) return false;
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsMappingVision)MoveStageCenter");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        public bool MoveCamRefPos(int tn, string cmd, string comment, int isStage, double dXPos, double dYPos)
        {
            if (!ChkRunMode(tn)) return false;

            stMoveInfo[] ms = new stMoveInfo[2];
            int[] mt = new int[2];
            double[] toller = { 0.01, 0.01 };
            bool[] bOnlyStart = { false, false };
            bool[] bNoChange = { false, false };
            bool[] bDontStop = { false, false };
            string[] cmds = { cmd, "" };

            mt[0] = CM.StageX[isStage];
            mt[1] = CM.AlignY;

            ms[0] = CM.GetMoveInfo(mt[0], CM.pCAL_);
            ms[1] = CM.GetMoveInfo(mt[1], CM.pCAL_);

            ms[0].Pos = dXPos;
            ms[1].Pos = dYPos;

            ms[0].Spd = 10;
            ms[1].Spd = 10;

            ms[0].Acc = ms[0].Spd * 7;
            ms[1].Acc = ms[1].Spd * 7;

            ms[0].Dec = ms[1].Spd * 7;
            ms[1].Dec = ms[1].Spd * 7;

            if (CBit.Is[CBit.ReCheckMappingAlign]) return true;
            string sLocation = LogWR_.LogPos(mt, ms, "(ClsMappingVision)MoveCamRefPos");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
        public bool Move_CamMuti(int tn, string cmd, string comment, int mtX, int mtY, int mtT, double mtXPos, double mtYPos, double mtTPos)
        {
            if (!ChkRunMode(tn)) return false;
            stMoveInfo[] ms = new stMoveInfo[3];
            int[] mt = new int[3];
            double[] toller = { 0.01, 0.01, 0.01 };
            bool[] bOnlyStart = { false, false, false };
            bool[] bNoChange = { false, false, false };
            bool[] bDontStop = { false, false, false };
            string[] cmds = { cmd, "", "" };

            mt[0] = mtX;
            mt[1] = mtY;
            mt[2] = mtT;

            ms[0] = CM.GetMoveInfo(mt[0], CM.pCAL_);
            ms[1] = CM.GetMoveInfo(mt[1], CM.pCAL_);
            ms[2] = CM.GetMoveInfo(mt[2], CM.pCAL_);

            ms[0].Pos = mtXPos;
            ms[1].Pos = mtYPos;
            ms[2].Pos = mtTPos;

            double mvXSpd = CMC.Is[CMC.VisionAlignLongMovingSpd] < 50 ? 200 : CMC.Is[CMC.VisionAlignLongMovingSpd];
            double mvYSpd = CMC.Is[CMC.VisionAlignLongMovingSpd] < 50 ? 200 : CMC.Is[CMC.VisionAlignLongMovingSpd];
            if (20 > Math.Abs(ms[0].Pos - CM.STS[mt[0]].CurrentPosition)) mvXSpd = CMC.Is[CMC.VisionAlignShortMovingSpd] < 100 ? 50 : CMC.Is[CMC.VisionAlignShortMovingSpd];
            if (20 > Math.Abs(ms[1].Pos - CM.STS[mt[1]].CurrentPosition)) mvYSpd = CMC.Is[CMC.VisionAlignShortMovingSpd] < 100 ? 50 : CMC.Is[CMC.VisionAlignShortMovingSpd];
            double mvTSpd = mvXSpd / 2;

            ms[0].Spd = mvXSpd;
            ms[1].Spd = mvYSpd;
            ms[2].Spd = mvTSpd;

            ms[0].Acc = mvXSpd * 7;
            ms[1].Acc = mvYSpd * 7;
            ms[2].Acc = mvTSpd * 7;

            ms[0].Dec = mvXSpd * 7;
            ms[1].Dec = mvYSpd * 7;
            ms[2].Dec = mvTSpd * 7;

            if (CBit.Is[CBit.ReCheckMappingAlign]) return true;
            string sLocation = LogWR_.LogPos(mt, ms, "[ClsMappingVision]Move_CamMuti");
            string sLog = comment + sLocation;
            if (eRTN.Sucess != WRAP_.MUTI_MOVE(tn, mt, ms, toller, bOnlyStart, bNoChange, bDontStop, cmds, sLog)) return false;
            return true;
        }
#endregion MODULE
    }
}