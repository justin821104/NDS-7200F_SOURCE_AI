using LIB_.DEFINE;
using Object;

namespace NDS_7200E.MODULE
{
    public class INTERLOCK : DATA_
    {
        #region "인터락 하드웨어"
        static public void SpindleZSafety()
        {
            if (bBD) { }
            else
            {
                if (CBit.Is[CBit.Sp1NonContactRun] || CBit.Is[CBit.Sp1ChuckContactRun])
                {
                    CAXM.AxmMoveEStop(CM.SpindleZ1);
                }
                if (CBit.Is[CBit.Sp2NonContactRun] || CBit.Is[CBit.Sp2ChuckContactRun])
                {
                    CAXM.AxmMoveEStop(CM.SpindleZ2);
                }
                if (CBit.Is[CBit.Sp1NonContactRun] || CBit.Is[CBit.Sp1ChuckContactRun])
                {
                    UTIL_.DELAY(100);
                    LAB_.DirectStartMove(CM.SpindleZ1, 0, 100, "(Inerlock)SpindleZSafety", true);
                    CBit.Check(CBit.Sp1ChuckContactRun);
                }
                if (CBit.Is[CBit.Sp2NonContactRun] || CBit.Is[CBit.Sp2ChuckContactRun])
                {
                    UTIL_.DELAY(100);
                    LAB_.DirectStartMove(CM.SpindleZ2, 0, 100, "(Inerlock)SpindleZSafety", true);
                    CBit.Check(CBit.Sp2ChuckContactRun);
                }
                if (CBit.Is[CBit.Sp1NonContactRun])
                {
                    UTIL_.DELAY(100);
                    while (CM.STS[CM.SpindleZ1].bBusy) UTIL_.DELAY(1);
                    if (CM.STS[CM.SpindleZ1].CurrentPosition < CM.DATA[CM.SpindleZ1, CM.pRdy].Pos + 3)
                    {
                        CDO.Is[CDO.SPINDLE1_NCS_COVER_OPEN] = false;
                        CDO.Is[CDO.SPINDLE1_NCS_COVER_CLOSE] = true;
                        CDO.Is[CDO.SPINDLE1_WHEEL_COVER_OPEN] = false;
                        CDO.Is[CDO.SPINDLE1_WHEEL_COVER_CLOSE] = true;
                    }
                    CBit.Is[CBit.Sp1NonContactRun] = false;
                }
                if (CBit.Is[CBit.Sp2NonContactRun])
                {
                    UTIL_.DELAY(100);
                    while (CM.STS[CM.SpindleZ2].bBusy) UTIL_.DELAY(1);
                    if (CM.STS[CM.SpindleZ2].CurrentPosition < CM.DATA[CM.SpindleZ2, CM.pRdy].Pos + 3)
                    {
                        CDO.Is[CDO.SPINDLE2_NCS_COVER_OPEN] = false;
                        CDO.Is[CDO.SPINDLE2_NCS_COVER_CLOSE] = true;
                        CDO.Is[CDO.SPINDLE2_WHEEL_COVER_OPEN] = false;
                        CDO.Is[CDO.SPINDLE2_WHEEL_COVER_CLOSE] = true;
                    }
                    CBit.Is[CBit.Sp2NonContactRun] = false;
                }
            }
        }
        #endregion "인터락 하드웨어"

        #region "스핀들 인터락 위치확인"
        static public bool ChkInterlockPos_SP1()
        {
            if ((CMC.Is[CMC.Spindle1CwMaxPos] - CM.STS[CM.SpindleY2].CurrentPosition - CM.STS[CM.SpindleY1].CurrentPosition) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                return false;
            }
            return true;
        } //SPINDLE1 기준 현재 위치로 스핀들 1/2 서로간의 안전 위치 확인
        static public bool ChkInterlockPos_SP2()
        {
            if ((CMC.Is[CMC.Spindle2CwMaxPos] - CM.STS[CM.SpindleY1].CurrentPosition - CM.STS[CM.SpindleY2].CurrentPosition) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                return false;
            }
            return true;
        } //SPINDLE2 기준 현재 위치로 스핀들 1/2 서로간의 안전 위치 확인

        static public bool ChkSP1TargetPosInterlock_SP1(double TargetPos)
        {
            if ((CMC.Is[CMC.Spindle1CwMaxPos] - CM.STS[CM.SpindleY2].CurrentPosition - TargetPos) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                return false;
            }
            return true;
        } //SPINDLE1 기준 SPINDLE1 이송 할 위치가 안전 위치인지 확인.
        static public bool ChkSP2TargetPosInterlock_SP2(double TargetPos)
        {
            if ((CMC.Is[CMC.Spindle2CwMaxPos] - CM.STS[CM.SpindleY1].CurrentPosition - TargetPos) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                return false;
            }
            return true;
        } //SPINDLE2 기준 SPINDLE2 이송 할 위치가 안전 위치인지 확인.

        static public bool ChkSP1SP2TargetPosInterlock_SP1(double SP1_TargetPos, double SP2_TargetPos)
        {
            if ((CMC.Is[CMC.Spindle1CwMaxPos] - SP2_TargetPos - SP1_TargetPos) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                return false;
            }
            return true;
        }
        static public bool ChkSP1SP2TargetPosInterlock_SP2(double SP1_TargetPos1, double SP2_TargetPos)
        {
            if ((CMC.Is[CMC.Spindle2CwMaxPos] - SP1_TargetPos1 - SP2_TargetPos) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                return false;
            }
            return true;
        }

        static public double ChkSP1SP2TargetPosInterlock_SP2Move(double SP1_TargetPos1, double SP2_TargetPos)
        {
            if ((CMC.Is[CMC.Spindle2CwMaxPos] - SP1_TargetPos1 - SP2_TargetPos) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                double SettingMovePoint = CMC.Is[CMC.Spindle1CwMaxPos] - SP1_TargetPos1;
                if (SettingMovePoint < 0) SettingMovePoint = 0;
                return SettingMovePoint;
            }
            return SP2_TargetPos;
        }

        static public double ChkSP2SP1TargetPosInterlock_SP1Move(double SP1_TargetPos1, double SP2_TargetPos)
        {
            if ((CMC.Is[CMC.Spindle1CwMaxPos] - SP2_TargetPos - SP1_TargetPos1) < CMC.Is[CMC.SpindleSefetyPitch])
            {
                double SettingMovePoint = CMC.Is[CMC.Spindle2CwMaxPos] - SP2_TargetPos;
                if (SettingMovePoint < 0) SettingMovePoint = 0;
                return SettingMovePoint;
            }
            return SP1_TargetPos1;
        }

        static public double SPZMoveInterLockCheck(int iStage, int iSpindle, double Zmove, bool bMappingZAxis = false)
        {
            int[] iNonContact = { CMC.SP1NonContactResult, CMC.SP2NonContactResult };
            int[] iSt1OffsetPitch = { CMC.SP1NonSt1ChuckZeroSet, CMC.SP2NonSt1ChuckZeroSet };
            int[] iSt1ChuckContact = { CMC.SP1St1ChuckContactResult, CMC.SP2St1ChuckContactResult };
            int[] iSt2OffsetPitch = { CMC.SP1NonSt2ChuckZeroSet, CMC.SP2NonSt2ChuckZeroSet };
            int[] iSt2ChuckContact = { CMC.SP1St2ChuckContactResult, CMC.SP2St2ChuckContactResult };
            double dContactPos;
            double dSafetyPos;
            //(int)enmINVERTER.SPINDLE1
            if (iStage == (int)eTable.Stage1)
            {
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non)
                { //논콘텍
                    dContactPos = CMC.Is[iNonContact[iSpindle]] - CMC.Is[iSt1OffsetPitch[iSpindle]];
                } //논-콘텍
                else
                {
                    dContactPos = CMC.Is[iSt1ChuckContact[iSpindle]];
                } //척-콘텍
            }
            else
            {
                if (CMC.Is[CMC.SelectContack] == (int)eSelectContact.Non)
                { //논콘텍
                    dContactPos = CMC.Is[iNonContact[iSpindle]] - CMC.Is[iSt2OffsetPitch[iSpindle]];
                } //논-콘텍
                else
                {
                    dContactPos = CMC.Is[iSt2ChuckContact[iSpindle]];
                } //척-콘텍                              
            }
            dSafetyPos = dContactPos - (CMD.Is[CMD.FileThickness] + CMD.Is[CMD.ProductThickness]); //콘텍 높이에서 자재 +필리픔 두께 

            if (Zmove > dSafetyPos && !bMappingZAxis) Zmove = dSafetyPos;
            if (bMappingZAxis)
            {
                if (Zmove > CM.SoftData[CM.AlignZ].CwSoftLimit)
                {
                    Zmove = CM.SoftData[CM.AlignZ].CwSoftLimit;
                }
            }
            return Zmove;
        }
        #endregion "스핀들 인터락 위치확인"

        static public void INTRK(int numBit, bool sts) { CE.bINTRK[numBit - CE.eEMSBegin] = sts; }

        static public void State()
        {
            if (InfoSpindleCreshContact == (int)eSpindleCresh.A)
            {
                if (CDI.Is[CDI.SPINDLE_CRESH] && !bBD) INTRK(CE.emsChkSpindleCrashSensor, true);
                else INTRK(CE.emsChkSpindleCrashSensor, false);
            }
            else
            {
                if (!CDI.Is[CDI.SPINDLE_CRESH] && !bBD) INTRK(CE.emsChkSpindleCrashSensor, true);
                else INTRK(CE.emsChkSpindleCrashSensor, false);
            }

            //피커 Z축 높이 하드 코딩 어짜피 피커 높이는 고정이니 기구 다시 설계 전까진...
            if (CM.ChkCurrPos(CM.LDPkZ, 34) == eCOMP.Plus) INTRK(CE.emsChkLDPkrYHome, true);
            else INTRK(CE.emsChkLDPkrYHome, false);
            if (CM.ChkCurrPos(CM.ULDPkZ, 114.5) == eCOMP.Plus) INTRK(CE.emsChkULDPkrYHome, true);
            else INTRK(CE.emsChkULDPkrYHome, false);

            //척-콘텍은 위치는 STAGE1로 비교 어짜피 콘텍 위치 - 10mm 임으로
            if (CM.ChkCurrPos(CM.SpindleZ1, CMC.Is[CMC.SP1St1ChuckContactResult] - 10) == eCOMP.Plus) INTRK(CE.emsChkSpindle1YHome, true);
            else INTRK(CE.emsChkSpindle1YHome, false);
            if (CM.ChkCurrPos(CM.SpindleZ2, CMC.Is[CMC.SP2St1ChuckContactResult] - 10) == eCOMP.Plus) INTRK(CE.emsChkSpindle2YHome, true);
            else INTRK(CE.emsChkSpindle2YHome, false);

            if (CM.ChkTeachPos(CM.LDPkZ, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsLDPkrZNotReady, true);
            else INTRK(CE.emsLDPkrZNotReady, false);

            if (CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) == eCOMP.Plus)
            {
                INTRK(CE.emsULDPkrZNotReady, true);
                if (CM.ChkPosRange(CM.ULDPkY, CM.pPlc_ULD, 150)) INTRK(CE.emsULDULDStackerPos, true);
                else INTRK(CE.emsULDULDStackerPos, false);
                if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage1, 150)) INTRK(CE.emsULDStage1Pos, true);
                else INTRK(CE.emsULDStage1Pos, false);
                if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage2, 150)) INTRK(CE.emsULDStage2Pos, true);
                else INTRK(CE.emsULDStage2Pos, false);
            }
            else
            {
                INTRK(CE.emsULDPkrZNotReady, false);
                INTRK(CE.emsULDULDStackerPos, false);
                INTRK(CE.emsULDStage1Pos, false);
                INTRK(CE.emsULDStage2Pos, false);
            }

            if (CM.ChkTeachPos(CM.SpindleZ1, CM.pRdy) == eCOMP.Plus)
            {
                INTRK(CE.emsSp1ZNotReady, true);
                INTRK(CE.emsSP1Z_NonContactCurverCrash, true);
            }
            else
            {
                INTRK(CE.emsSp1ZNotReady, false);
                INTRK(CE.emsSP1Z_NonContactCurverCrash, false);
            }
            if (CM.ChkTeachPos(CM.SpindleZ2, CM.pRdy) == eCOMP.Plus)
            {
                INTRK(CE.emsSp2ZNotReady, true);
                INTRK(CE.emsSP2Z_NonContactCurverCrash, true);
            }
            else
            {
                INTRK(CE.emsSp2ZNotReady, false);
                INTRK(CE.emsSP2Z_NonContactCurverCrash, false);
            }
            if (CM.ChkPosRange(CM.LDPkY, CM.pCenterPreCam, 150)) INTRK(CE.emsLDPreAlignPos, true);
            else INTRK(CE.emsLDPreAlignPos, false);

            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage1, 150)) INTRK(CE.emsLDStage1Pos, true);
            else INTRK(CE.emsLDStage1Pos, false);

            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage2, 150)) INTRK(CE.emsLDStage2Pos, true);
            else INTRK(CE.emsLDStage2Pos, false);


            if (CM.ChkTeachPos(CM.LDPkY, CM.pLoadingUnloading) == eCOMP.Same)
            {
                if (CM.ChkTeachPos(CM.LDPkZ, CM.pLoadingUnloading) == eCOMP.Same || CM.ChkTeachPos(CM.LDPkZ, CM.pLoadingUnloading) == eCOMP.Plus) INTRK(CE.emsLDStckerNotLoading, true);
                else INTRK(CE.emsLDStckerNotLoading, false);
            }
            else INTRK(CE.emsLDStckerNotLoading, false);

            if (CM.ChkTeachPos(CM.ULDPkY, CM.pLoadingUnloading) == eCOMP.Same)
            {
                if (CM.ChkTeachPos(CM.ULDPkZ, CM.pLoadingUnloading) == eCOMP.Same || CM.ChkTeachPos(CM.LDPkZ, CM.pLoadingUnloading) == eCOMP.Plus) INTRK(CE.emsULDStckerNotUnloading, true);
                else INTRK(CE.emsULDStckerNotUnloading, false);
            }
            else INTRK(CE.emsULDStckerNotUnloading, false);

            if (CM.ChkTeachPos(CM.SpindleY2, CM.pRdy) != eCOMP.Same)
            {
                if (CM.ChkPosRange(CM.SpindleY2, CM.pStage1_Center, 130)) INTRK(CE.emsSp1NotRdy_NotMoveStage, true);
                else INTRK(CE.emsSp1NotRdy_NotMoveStage, false);
                if (CM.ChkPosRange(CM.SpindleY2, CM.pStage2_Center, 130)) INTRK(CE.emsSp1NotMoveStage2Center, true);
                else INTRK(CE.emsSp1NotMoveStage2Center, false);
            }
            else
            {
                INTRK(CE.emsSp1NotRdy_NotMoveStage, false);
                INTRK(CE.emsSp1NotMoveStage2Center, false);
            } //대기위치에 있음.

            if (CM.ChkTeachPos(CM.SpindleY1, CM.pRdy) != eCOMP.Same)
            {
                if (CM.ChkPosRange(CM.SpindleY1, CM.pStage2_Center, 130)) INTRK(CE.emsSp2NotRdy_NotMoveStage, true);
                else INTRK(CE.emsSp2NotRdy_NotMoveStage, false);
                if (CM.ChkPosRange(CM.SpindleY1, CM.pStage1_Center, 130)) INTRK(CE.emsSp2NotMoveStage1Center, true);
                else INTRK(CE.emsSp2NotMoveStage1Center, false);
            }
            else
            {
                INTRK(CE.emsSp2NotRdy_NotMoveStage, false);
                INTRK(CE.emsSp2NotMoveStage1Center, false);
            } //대기위치에 있음.

            //SPINNER 인터록 확인 !!
            if (CM.ChkTeachPos(CM.Nozzle, CM.pRdy) != eCOMP.Same) INTRK(CE.emsNozzleNotReady, true);
            else INTRK(CE.emsNozzleNotReady, false);

            if (CM.ChkPosRange(CM.ULDPkY, CM.pPicPlc_Cleaner, 150)) {
                if (CM.ChkTeachPos(CM.ULDPkZ, /*CM.pRdy*/CM.pCleaningStart) == eCOMP.Plus) INTRK(CE.emsSpinnerNotUp, true);
                else INTRK(CE.emsSpinnerNotUp, false);
            }
            else INTRK(CE.emsSpinnerNotUp, false);

            //25.1217 HK.PARK 스피너 테이블 up/dpwn 실린더 사용 유무 확인 추가
            if (CMC.Is[CMC.UseSpinnerTableUpDn] == (int)eUSE.NotUse) {
                INTRK(CE.emsSpinnerNotDown, false);
            }
            else {
                if (!CDI.Is[CDI.SPINNER_DN] && !bBD) INTRK(CE.emsSpinnerNotDown, true);
                else INTRK(CE.emsSpinnerNotDown, false);
            }

            //25.1217 HK.PARK 스피너 테이블 up/dpwn 실린더 사용 유무 확인 추가
            if (CMC.Is[CMC.UseSpinnerTableUpDn] == (int)eUSE.NotUse) {
                INTRK(CE.emsULDPkrNotCleanerPickAndPlace, false);
            }
            else {
                if (!CDI.Is[CDI.SPINNER_UP] && !bBD) INTRK(CE.emsULDPkrNotCleanerPickAndPlace, true);
                else INTRK(CE.emsULDPkrNotCleanerPickAndPlace, false);
            }

            if (!CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] || !CDO.Is[CDO.SPINDLE1_NCS_COVER_OPEN]) INTRK(CE.emsSpindle1NotNonConteckDownMove, true);
            else INTRK(CE.emsSpindle1NotNonConteckDownMove, false);

            if (!CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] || !CDO.Is[CDO.SPINDLE2_NCS_COVER_OPEN]) INTRK(CE.emsSpindle2NotNonConteckDownMove, true);
            else INTRK(CE.emsSpindle2NotNonConteckDownMove, false);

            //작업 테이블 인터록 !!
            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage1, 130) || CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage1, 130))
            {
                if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage1, 130) && CM.ChkTeachPos(CM.LDPkZ, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsStage1NotReady, true);
                //else if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage1, 130) && CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) == eCOMP.Plus)  INTRK(CE.emsStage1NotReady, true);
                else if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage1, 130) && (CM.DATA[CM.ULDPkZ, CM.pPic_Stage1].Pos - 5 < CM.STS[CM.ULDPkZ].CurrentPosition)) INTRK(CE.emsStage1NotReady, true);
                else INTRK(CE.emsStage1NotReady, false);
            }
            else INTRK(CE.emsStage1NotReady, false);

            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage2, 130) || CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage2, 130))
            {
                if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage2, 130) && CM.ChkTeachPos(CM.LDPkZ, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsStage2NotReady, true);
                else if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage2, 130) && (CM.DATA[CM.ULDPkZ, CM.pPic_Stage2].Pos - 5 < CM.STS[CM.ULDPkZ].CurrentPosition)) INTRK(CE.emsStage2NotReady, true);
                else INTRK(CE.emsStage2NotReady, false);
            }
            else INTRK(CE.emsStage2NotReady, false);

            if (CM.ChkPosRange(CM.SpindleY1, CM.pStage1_Center, 130) || CM.ChkPosRange(CM.SpindleY2, CM.pStage1_Center, 130))
            {
                if (CM.ChkPosRange(CM.SpindleY1, CM.pStage1_Center, 130) && CM.ChkTeachPos(CM.SpindleZ1, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsSp1ZNotRdy_NotMoveSt1Center, true);
                else if (CM.ChkPosRange(CM.SpindleY2, CM.pStage1_Center, 130) && CM.ChkTeachPos(CM.SpindleZ2, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsSp1ZNotRdy_NotMoveSt1Center, true);
                else INTRK(CE.emsSp1ZNotRdy_NotMoveSt1Center, false);
            }
            else INTRK(CE.emsSp1ZNotRdy_NotMoveSt1Center, false);

            if (CM.ChkPosRange(CM.SpindleY1, CM.pStage2_Center, 130) || CM.ChkPosRange(CM.SpindleY2, CM.pStage2_Center, 130))
            {
                if (CM.ChkPosRange(CM.SpindleY1, CM.pStage2_Center, 130) && CM.ChkTeachPos(CM.SpindleZ1, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsSp1ZnotRdy_NotMoveSt2Center, true);
                else if (CM.ChkPosRange(CM.SpindleY2, CM.pStage2_Center, 130) && CM.ChkTeachPos(CM.SpindleZ2, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsSp1ZnotRdy_NotMoveSt2Center, true);
                else INTRK(CE.emsSp1ZnotRdy_NotMoveSt2Center, false);
            }
            else INTRK(CE.emsSp1ZnotRdy_NotMoveSt2Center, false);

            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage1, 130) || CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage1, 130))
            {
                if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage1, 130))
                {
                    if (CM.ChkTeachPos(CM.LDPkZ, CM.pRdy) != eCOMP.Same) INTRK(CE.emsPkrZNotRdy_NotMoveSt1, true);
                    else INTRK(CE.emsPkrZNotRdy_NotMoveSt1, false);
                }
                else if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage1, 130))
                {
                    if (CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) != eCOMP.Same) INTRK(CE.emsPkrZNotRdy_NotMoveSt1, true);
                    else INTRK(CE.emsPkrZNotRdy_NotMoveSt1, false);
                }
                else INTRK(CE.emsPkrZNotRdy_NotMoveSt1, false);
            }
            else INTRK(CE.emsPkrZNotRdy_NotMoveSt1, false);

            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage2, 130) || CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage2, 130))
            {
                if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage2, 130))
                {
                    if (CM.ChkTeachPos(CM.LDPkZ, CM.pRdy) != eCOMP.Same) INTRK(CE.emsStage2NotMoveMappingPosToLoadingPos, true);
                    else INTRK(CE.emsStage2NotMoveMappingPosToLoadingPos, false);
                }
                else if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage2, 130))
                {
                    if (CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) != eCOMP.Same) INTRK(CE.emsStage2NotMoveMappingPosToLoadingPos, true);
                    else INTRK(CE.emsStage2NotMoveMappingPosToLoadingPos, false);
                }
                else INTRK(CE.emsStage2NotMoveMappingPosToLoadingPos, false);
            }
            else INTRK(CE.emsStage2NotMoveMappingPosToLoadingPos, false);

            //스핀들위치에서 맵핑위치 또는 로딩/언로딩/대기 위치로 이송시
            if (CM.ChkPosRange(CM.TableX1, CM.pSpindle1Cam_StageCenter, 130))
            {
                if (CM.ChkPosRange(CM.SpindleY1, CM.pStage1_Center, 130))
                {
                    if (CM.ChkTeachPos(CM.SpindleZ1, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsStage1NotMoveSpindlePosToMappingPos, true);
                    else INTRK(CE.emsStage1NotMoveSpindlePosToMappingPos, false);
                }
                else if (CM.ChkPosRange(CM.SpindleY2, CM.pStage1_Center, 130))
                {
                    if (CM.ChkTeachPos(CM.SpindleZ2, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsStage1NotMoveSpindlePosToMappingPos, true);
                    else INTRK(CE.emsStage1NotMoveSpindlePosToMappingPos, false);
                }
                else INTRK(CE.emsStage1NotMoveSpindlePosToMappingPos, false);
            }
            else INTRK(CE.emsStage1NotMoveSpindlePosToMappingPos, false);

            if (CM.ChkPosRange(CM.TableX2, CM.pSpindle1Cam_StageCenter, 130))
            {
                if (CM.ChkPosRange(CM.SpindleY1, CM.pStage2_Center, 130))
                {
                    if (CM.ChkTeachPos(CM.SpindleZ1, CM.pRdy) != eCOMP.Same) INTRK(CE.emsStage2NotMoveSpindlePosToMappingPos, true);
                    else INTRK(CE.emsStage2NotMoveSpindlePosToMappingPos, false);
                }
                else if (CM.ChkPosRange(CM.SpindleY2, CM.pStage2_Center, 130))
                {
                    if (CM.ChkTeachPos(CM.SpindleZ2, CM.pRdy) != eCOMP.Same) INTRK(CE.emsStage2NotMoveSpindlePosToMappingPos, true);
                    else INTRK(CE.emsStage2NotMoveSpindlePosToMappingPos, false);
                }
                else INTRK(CE.emsStage2NotMoveSpindlePosToMappingPos, false);
            }
            else INTRK(CE.emsStage2NotMoveSpindlePosToMappingPos, false);

            //확인 필요 !!
            if (CM.ChkTeachPos(CM.LDPkY, CM.pCenterPreCam) == eCOMP.Plus)
            {
                if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage1, 150))
                {
                    if (CM.ChkTeachPos(CM.ULDPkY, CM.pPic_Stage1) == eCOMP.Plus)
                    {
                        if (CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsLDPkrLDStackerNotMove, true);
                        else INTRK(CE.emsLDPkrLDStackerNotMove, false);
                    }
                } //로더 피커 작업 테이블2 위치에 존자함.
                else if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage2, 150))
                {
                    if (CM.ChkTeachPos(CM.ULDPkY, CM.pPic_Stage2) == eCOMP.Plus)
                    {
                        if (CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) == eCOMP.Plus) INTRK(CE.emsLDPkrLDStackerNotMove, true);
                        else INTRK(CE.emsLDPkrLDStackerNotMove, false);
                    }
                } //로더 피커 작업테이블2 위치에 존재함
                else INTRK(CE.emsLDPkrLDStackerNotMove, false);
            }
            else INTRK(CE.emsLDPkrLDStackerNotMove, false);

            //emsLDPkZNotPicLDStackerPos = eEMSBegin + 128;  // 로더 피커 Z축 로더 스태커에서 픽업 할 수 없습니다. 로더 피커 Y축 로더 스태커 위치에 있는지 확인 바랍닏다.
            if (CM.ChkTeachPos(CM.LDPkY, CM.pPic_LD) != eCOMP.Same) INTRK(CE.emsLDPkZNotPicLDStackerPos, true);
            else INTRK(CE.emsLDPkZNotPicLDStackerPos, false);
            //emsLDPkZNotPlcStage1Pos = eEMSBegin + 129;  // 로더 피커 Z축 작업 테이블1 플레이스 할 수 없습니다. 로더 피커 Y축 작업 테이블1 위치에 있는지 확인 바랍니다. 
            if (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage1, 10) != eCOMP.Same) INTRK(CE.emsLDPkZNotPlcStage1Pos, true);
            else INTRK(CE.emsLDPkZNotPlcStage1Pos, false);
            //emsLDPkZNotPlcStage2Pos = eEMSBegin + 130;  // 로더 피커 Z축 작업 테이블2 플레이스 할 수 없습니다. 로더 피커 Y축 작업 테이블2 위치에 있는지 확인 바랍니다.
            if (CM.ChkTeachPos(CM.LDPkY, CM.pPlc_Stage2, 10) != eCOMP.Same) INTRK(CE.emsLDPkZNotPlcStage2Pos, true);
            else INTRK(CE.emsLDPkZNotPlcStage2Pos, false);
            //emsLDPkZNotPlcStage1LDPos = eEMSBegin + 131;  // 로더 피커 Z축 작업 테이블1 플레이스 할 수 없습니다. 작업 테이블1 X축 로더 위치에 있는지 확인 바랍니다.
            if (CM.ChkTeachPos(CM.TableX1, CM.pLoadingUnloading, 10) != eCOMP.Same) INTRK(CE.emsLDPkZNotPlcStage1LDPos, true);
            else INTRK(CE.emsLDPkZNotPlcStage1LDPos, false);
            //emsLDPkZNotPlcStage2LDPos = eEMSBegin + 132;  // 로더 피커 Z축 작업 테이블2 플레이스 할 수 없습니다. 작업 테이블2 X축 로더 위치에 있는지 확인 바랍니다. 
            if (CM.ChkTeachPos(CM.TableX2, CM.pLoadingUnloading, 10) != eCOMP.Same) INTRK(CE.emsLDPkZNotPlcStage2LDPos, true);
            else INTRK(CE.emsLDPkZNotPlcStage2LDPos, false);
            //emsULDPkZNotPicStage1Pos = eEMSBegin + 133;  // 언로더 피커 Z축 작업 테이블1 픽업 할 수 없습니다. 언로더 피커 Y축 작업 테이블1 픽업 위치에 있는지 확인 바랍니다.
            if (CM.ChkTeachPos(CM.ULDPkY, CM.pPic_Stage1) != eCOMP.Same) INTRK(CE.emsULDPkZNotPicStage1Pos, true);
            else INTRK(CE.emsULDPkZNotPicStage1Pos, false);
            //emsULDPkZNotPicStage2Pos = eEMSBegin + 134;  // 언로더 피커 Z축 작업 테이블2 픽업 할 수 없습니다. 언로더 피커 Y축 작업 테이블2 픽업 위치에 있는지 화인 바랍니다.
            if (CM.ChkTeachPos(CM.ULDPkY, CM.pPic_Stage2) != eCOMP.Same) INTRK(CE.emsULDPkZNotPicStage2Pos, true);
            else INTRK(CE.emsULDPkZNotPicStage2Pos, false);
            //emsULDPkZNotPicStage1ULDPos = eEMSBegin + 135;  // 언로더 피커 Z축 작업 테이블1 픽업 할 수 없습니다. 작업 테이블1 X축 언로더 위치에 있는지 확인 바랍니다. 
            if (CM.ChkTeachPos(CM.TableX1, CM.pLoadingUnloading) != eCOMP.Same) INTRK(CE.emsULDPkZNotPicStage1ULDPos, true);
            else INTRK(CE.emsULDPkZNotPicStage1ULDPos, false);
            //emsULDPkZNotPicStage2ULDPos = eEMSBegin + 136;  // 언로더 피커 Z축 작업 테이블2 픽업 할 수 없습니다. 작업 테이블2 X축 언로더 위치에 있는지 확인 바랍니다. 
            if (CM.ChkTeachPos(CM.TableX2, CM.pLoadingUnloading) != eCOMP.Same) INTRK(CE.emsULDPkZNotPicStage2ULDPos, true);
            else INTRK(CE.emsULDPkZNotPicStage2ULDPos, false);
            //emsULDPkZNotPlcULDStacker = eEMSBegin + 139;  // 언로더 피커 Z축 언로더 스태커 플레이스 할 수 없습니다. 언로더 피커 Y축 언로더 스태커 위치에 있는지 확인 바랍니다.
            if (CM.ChkTeachPos(CM.ULDPkY, CM.pPlc_ULD) != eCOMP.Same) INTRK(CE.emsULDPkZNotPlcULDStacker, true);
            else INTRK(CE.emsULDPkZNotPlcULDStacker, false);

            if (CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) == eCOMP.Plus)
            {
                if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage1, 200)) INTRK(CE.emsLDPkrZNotPlcULDPkrYStage1, true);
                else INTRK(CE.emsLDPkrZNotPlcULDPkrYStage1, false);
            }
            else INTRK(CE.emsLDPkrZNotPlcULDPkrYStage1, false);

            if (CM.ChkTeachPos(CM.ULDPkZ, CM.pRdy) == eCOMP.Plus)
            {
                if (CM.ChkPosRange(CM.ULDPkY, CM.pPic_Stage2, 200)) INTRK(CE.emsLDPkrZNotPlcULDPkrYStage2, true);
                else INTRK(CE.emsLDPkrZNotPlcULDPkrYStage2, false);
            }
            else INTRK(CE.emsLDPkrZNotPlcULDPkrYStage2, false);

            //emsULDPkrZNotPicLDPkrYStage1 = eEMSBegin + 142;  // 언로더 피커 Z축 작업 테이블1 픽업 할 수 없습니다. 로더 피커 Y축 작업 테이블1 위치에 존재 합니다. 
            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage1, 200)) INTRK(CE.emsULDPkrZNotPicLDPkrYStage1, true);
            else INTRK(CE.emsULDPkrZNotPicLDPkrYStage1, false);
            //emsULDPkrZNotPicLDPkrYStage2 = eEMSBegin + 143;  // 언로더 피커 Z축 작업 테이블2 픽업 할 수 없습니다. 로더 피커 Y축 작업 테이블2 위치에 존재 합니다. 
            if (CM.ChkPosRange(CM.LDPkY, CM.pPlc_Stage2, 200)) INTRK(CE.emsULDPkrZNotPicLDPkrYStage2, true);
            else INTRK(CE.emsULDPkrZNotPicLDPkrYStage2, false);
            //emsULDPkrZNotPlcLDPkrULDStacker = eEMSBegin + 144;  // 언로더 피커 Z축 언로더 스태커 플레이스 할 수 없습니다. 로더 피커 Y축 언로더 스태커 위치에 존재 합니다.
            //로더 피커 2매 감지 위치보다크고 작업 테이블 - 200 위치 보다 작으면 인터락
            if (CM.ChkBetweenTwoLocation(CM.LDPkY, CM.DATA[CM.LDPkY, CM.pSheetCheck].Pos, CM.DATA[CM.LDPkY, CM.pPlc_Stage1].Pos - 100)) INTRK(CE.emsULDPkrZNotPlcLDPkrULDStacker, true);
            else INTRK(CE.emsULDPkrZNotPlcLDPkrULDStacker, false);
        }

        public static bool Check(int[] errNum, bool withError)
        {
            State();
            bool RtnEMS = true;
            for (int i = 0; i < errNum.Length; i++)
            {
                if (CE.OnEMS(errNum[i], withError))
                {
                    UTIL_.SystemMessage(errNum[i], false);
                    RtnEMS = false;
                }
            }
            return RtnEMS;
        }
        public static bool Check(int errNum, bool withError)
        {
            if (errNum < 0) return true;
            State();
            if (CE.OnEMS(errNum, withError))
            {
                UTIL_.SystemMessage(errNum, false);
                return false;
            }
            return true;
        }
    }
}