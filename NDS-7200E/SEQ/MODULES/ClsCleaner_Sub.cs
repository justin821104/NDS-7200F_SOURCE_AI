using LIB_.DEFINE;
using Object;
using System;

namespace NDS_7200E.SEQ
{
    public class CCleaner_Sub : CBASIC
    {
        private readonly int th = T.CleanerSub;
        private long RunTime = 0;
        private short StepSub = new short();
        private int StepDelay = 0;

        public void RUN() {
            mSTEP[th] = 0;
            while (true) {
                if (gExit) return;
                UTIL_.DELAY(10);
                if (CBit.Is[CBit.CleanWork]) {
                    Setting_CycleStop(true);
                    CleanerRunning();
                } // 클리너 공정 
                if (!CBit.Is[CBit.CleanWork] && CBit.Is[CBit.CleannerStageClean]) {
                    Setting_CycleStop(true);
                    StageCleanning();
                } // 클리너 테이블 크린
            }
        }

        public void CleanerRunning() {
            CBit.Set(th, CBit.ManualCleanStop, false, CBit.CleanWorkErr, false);
            while (CBit.Is[CBit.CleanWork]) {
                switch (mSTEP[th]) {
                    case 0:
                        if (InfoSpinnerSuction == (int)eUSE.Use) CDO.Is[CDO.WATER_CASE_BLOW_3] = true;
                        LAB_.OverrideMove(CM.Spinner, CM.DATA[CM.Spinner, CM.pRdy].Spd, 9000);
                        mT[th] = 77 + Environment.TickCount;
                        break;

                    case 2:
                        if (mT[th] > Environment.TickCount) return;
                        StepSub = 0;
                        break;

                    case 10:
                        for (int i = 0; i < SPINNER_.Data.Total; i++) {
                            SPINNER_.Data.Step = i + 1;
                            bool NoolzzleNotmove = false;
                            double dRPM = CMC.Is[CMC.SpinnerMaxSpeed] < SPINNER_.Data.Turn[i] ? CMC.Is[CMC.SpinnerMaxSpeed] : SPINNER_.Data.Turn[i];
                            RunTime = Environment.TickCount + (long)(SPINNER_.Data.Time[i] * 1000);
                            LogWR_.DebugPrint(i.ToString() + " / " + SPINNER_.Data.Turn[i] + " / " + SPINNER_.Data.Time[i].ToString());
                            stMoveInfo mInfo = CM.GetMoveInfo(CM.Nozzle, CM.pCleanStageCenter);
                            CDbl.Is[CDbl.NozzleSpeed] = mInfo.Spd;
                            LAB_.SetOverrideVel(CM.Spinner, Math.Truncate(dRPM / 0.1667));
                            if (SPINNER_.Data.Mode[i] == (int)eSpinner.Dry) RUN_NOZZLE(true, false);
                            else if (SPINNER_.Data.Mode[i] == (int)eSpinner.Wash) RUN_NOZZLE(false, true);
                            else if (SPINNER_.Data.Mode[i] == (int)eSpinner.Rinse) RUN_NOZZLE(true, true);
                            else {
                                RUN_NOZZLE(false, false);
                                NoolzzleNotmove = true;
                                LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                            }
                            if (!NoolzzleNotmove) {
                                int nNozzleDelay = CMC.Is[CMC.NozzleMovedDelay] < 50 ? 50 : (int)CMC.Is[CMC.NozzleMovedDelay];
                                while (Environment.TickCount < RunTime) {
                                    switch (StepSub) {
                                        case 0:
                                            while (/*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) UTIL_.DELAY(10);
                                            CDbl.Is[CDbl.NozzleMove] = mInfo.Pos + SPINNER_.Data.Nozzle[i];
                                            if (CDbl.Is[CDbl.NozzleMove] > 90) CDbl.Is[CDbl.NozzleMove] = 90;
                                            LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                                            LAB_.DirectStartMove(CM.Nozzle, CDbl.Is[CDbl.NozzleMove], CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)CleanerRunning", false);
                                            break;
                                        case 2:
                                            while (/*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) UTIL_.DELAY(10);
                                            StepDelay = nNozzleDelay + Environment.TickCount;
                                            break;
                                        case 4:
                                            while (StepDelay > Environment.TickCount) UTIL_.DELAY(10);
                                            CDbl.Is[CDbl.NozzleMove] = mInfo.Pos - SPINNER_.Data.Nozzle[i];
                                            if (CDbl.Is[CDbl.NozzleMove] < 0) CDbl.Is[CDbl.NozzleMove] = 0;
                                            LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                                            LAB_.DirectStartMove(CM.Nozzle, CDbl.Is[CDbl.NozzleMove], CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)CleanerRunning", false);
                                            break;
                                        case 6:
                                            while (/*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) UTIL_.DELAY(10);
                                            StepDelay = nNozzleDelay + Environment.TickCount;
                                            break;
                                        case 8:
                                            while (StepDelay > Environment.TickCount) UTIL_.DELAY(10);
                                            StepSub = -1;
                                            break;
                                        default: break;
                                    }
                                    StepSub += 1;
                                    if (!CDI.Is[CDI.AI_SPINDLE_WORK_VAC] && !bDRYRUN) {
                                        CE.On(CE.eCleanVacuumOver);
                                        CBit.Set(th, CBit.CleanWork, false, CBit.CleanWorkErr, true);
                                        mSTEP[th] = 0;
                                        LAB_.SStop(CM.Spinner, "ClsCleaner -> RUN_SPINNER");
                                        Setting_CycleStop(false);
                                        RUN_NOZZLE(false, false);
                                        return;
                                    }
                                    if (CBit.Is[CBit.ManualCleanStop]) {
                                        RUN_NOZZLE(false, false);
                                        LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                                        LAB_.DirectStartMove(CM.Nozzle, 0, CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)CleanerRunning", false);
                                        mSTEP[th] = 0;
                                        LAB_.SStop(CM.Spinner, "ClsCleaner -> RUN_SPINNER");
                                        CBit.Set(th, CBit.CleanWork, false, CBit.ManualCleanStop, false);
                                        Setting_CycleStop(false);
                                        RUN_NOZZLE(false, false);
                                        return;
                                    } //매뉴얼 정지
                                }
                            }
                            else {
                                while (Environment.TickCount < RunTime) UTIL_.DELAY(10);
                            }
                            if (!CDI.Is[CDI.AI_SPINDLE_WORK_VAC] && !bDRYRUN) {
                                CE.On(CE.eCleanVacuumOver);
                                CBit.Set(th, CBit.CleanWork, false, CBit.CleanWorkErr, true);
                                mSTEP[th] = 0;
                                LAB_.SStop(CM.Spinner, "ClsCleaner -> RUN_SPINNER");
                                Setting_CycleStop(false);
                                RUN_NOZZLE(false, false);
                                return;
                            }
                            StepSub = 0;
                            RUN_NOZZLE(false, false);
                        }
                        Setting_CycleStop(false); // 20170118
                        LAB_.SStop(CM.Spinner, "ClsCleaner -> RUN_SPINNER");
                        break;

                    case 20:
                        if (/*CM.STS[CM.Spinner].bBusy*/LAB_.Rdy(CM.Spinner) || /*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) return;
                        break;

                    case 22:
                        LAB_.DirectStartMove(CM.Nozzle, 0, CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)CleanerRunning", false);
                        break;

                    case 100:
                        if (InfoSpinnerSuction == (int)eUSE.Use) CDO.Is[CDO.WATER_CASE_BLOW_3] = false;
                        CBit.Set(th, CBit.CleanWork, false, CBit.CleanWorkErr, false);
                        RUN_NOZZLE(false, false);
                        Setting_CycleStop(false);
                        mSTEP[th] = 0;
                        return;

                    case 1000: //혹시 모르는 무한루프 확인. 
                        mSTEP[th] = 0;
                        return;
                    default: break;
                }
                mSTEP[th] += 1;
            }
        }
        public void StageCleanning() {
            CBit.Set(th, CBit.ManualCleanStop, false, CBit.CleanWorkErr, false);
            while (CBit.Is[CBit.CleannerStageClean]) {
                switch (mSTEP[th]) {
                    case 0:
                        LAB_.OverrideMove(CM.Spinner, CM.DATA[CM.Spinner, CM.pRdy].Spd, 9000);
                        mT[th] = 77 + Environment.TickCount;
                        break;

                    case 2:
                        if (mT[th] > Environment.TickCount) return;
                        StepSub = 0;
                        break;

                    case 10:
                        for (int n = 0; n < SPINNER_.CntBuffer; n++) {
                            bool NoolzzleNotmove = false;
                            double dRPM = CMC.Is[CMC.SpinnerMaxSpeed] < SPINNER_.BeforClean.Turn[n] ? CMC.Is[CMC.SpinnerMaxSpeed] : SPINNER_.BeforClean.Turn[n];
                            RunTime = Environment.TickCount + (long)(SPINNER_.BeforClean.Time[n] * 1000);
                            LogWR_.DebugPrint(n.ToString() + " / " + SPINNER_.BeforClean.Turn[n] + " / " + SPINNER_.BeforClean.Time[n].ToString());
                            stMoveInfo mInfo = CM.GetMoveInfo(CM.Nozzle, CM.pCleanStageCenter);
                            CDbl.Is[CDbl.NozzleSpeed] = mInfo.Spd;
                            LAB_.SetOverrideVel(CM.Spinner, Math.Truncate(dRPM / 0.1667));
                            if (SPINNER_.BeforClean.Mode[n] == (int)eSpinner.Dry) RUN_NOZZLE(true, false);
                            else if (SPINNER_.BeforClean.Mode[n] == (int)eSpinner.Wash) RUN_NOZZLE(false, true);
                            else if (SPINNER_.BeforClean.Mode[n] == (int)eSpinner.Rinse) RUN_NOZZLE(true, true);
                            else {
                                RUN_NOZZLE(false, false);
                                NoolzzleNotmove = true;
                                LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                            }
                            if (!NoolzzleNotmove) {
                                while (Environment.TickCount < RunTime) {
                                    switch (StepSub) {
                                        case 0:
                                            while (/*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) UTIL_.DELAY(10);
                                            CDbl.Is[CDbl.NozzleMove] = mInfo.Pos + SPINNER_.BeforClean.Nozzle[n];
                                            if (CDbl.Is[CDbl.NozzleMove] > 90) CDbl.Is[CDbl.NozzleMove] = 90;
                                            LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                                            LAB_.DirectStartMove(CM.Nozzle, CDbl.Is[CDbl.NozzleMove], CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)StageCleanning", false);
                                            break;
                                        case 2:
                                            while (/*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) UTIL_.DELAY(10);
                                            StepDelay = 100 + Environment.TickCount;
                                            break;
                                        case 4:
                                            while (StepDelay > Environment.TickCount) UTIL_.DELAY(10);
                                            CDbl.Is[CDbl.NozzleMove] = mInfo.Pos - SPINNER_.BeforClean.Nozzle[n];
                                            if (CDbl.Is[CDbl.NozzleMove] < 0) CDbl.Is[CDbl.NozzleMove] = 0;
                                            LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                                            LAB_.DirectStartMove(CM.Nozzle, CDbl.Is[CDbl.NozzleMove], CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)StageCleanning", false);
                                            break;
                                        case 6:
                                            while (/*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) UTIL_.DELAY(10);
                                            StepDelay = 100 + Environment.TickCount;
                                            break;
                                        case 8:
                                            while (StepDelay > Environment.TickCount) UTIL_.DELAY(10);
                                            StepSub = -1;
                                            break;
                                        default: break;
                                    }
                                    StepSub += 1;
                                    if (CBit.Is[CBit.ManualCleanStop]) {
                                        RUN_NOZZLE(false, false);
                                        LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                                        LAB_.DirectStartMove(CM.Nozzle, 0, CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)StageCleanning", false);
                                        LAB_.SStop(CM.Spinner, "ClsCleaner -> RUN_SPINNER");
                                        CBit.Set(th, CBit.CleannerStageClean, false, CBit.ManualCleanStop, false);
                                        Setting_CycleStop(false);
                                        RUN_NOZZLE(false, false);
                                        mSTEP[th] = 0;
                                        return;
                                    } //매뉴얼 정지
                                }
                                LAB_.EStop(CM.Nozzle, "NOZZLE AXIS STOP", true);
                            } //노즐 움직임
                            else
                            {
                                while (Environment.TickCount < RunTime) UTIL_.DELAY(1);
                            } //노즐 안움직이고 스피너 테이블만 회전
                            StepSub = 0;
                            RUN_NOZZLE(false, false);
                        }
                        Setting_CycleStop(false); // 20170118
                        LAB_.SStop(CM.Spinner, "ClsCleaner -> StageCleanning");
                        break;
                    case 20:
                        if (/*CM.STS[CM.Spinner].bBusy*/LAB_.Rdy(CM.Spinner) || /*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) return;
                        break;

                    case 22:
                        LAB_.DirectStartMove(CM.Nozzle, 0, CDbl.Is[CDbl.NozzleSpeed], "(ClsCleaner_Sub)StageCleanning", false);
                        break;

                    case 100:
                        if (/*CM.STS[CM.Spinner].bBusy*/LAB_.Rdy(CM.Spinner) || /*CM.STS[CM.Nozzle].bBusy*/LAB_.Rdy(CM.Nozzle)) return;
                        CBit.Set(th, CBit.CleannerStageClean, false, CBit.CleanWorkErr, false);
                        RUN_NOZZLE(false, false);
                        Setting_CycleStop(false);
                        mSTEP[th] = 0;
                        return;

                    case 1000: //혹시 모르는 무한루프 확인. 
                        mSTEP[th] = 0;
                        return;
                    default: break;
                }
                mSTEP[th] += 1;
            }
        }

        public void RUN_NOZZLE(bool bDRY, bool bWASH)
        {
            CDO.Is[CDO.SPINNER_AIR_BLOW] = bDRY;
            CDO.Is[CDO.NOZZLE_WATER_ZET_AIR] = bWASH;
            CDO.Is[CDO.NOZZLE_WATER_ZET_WATER] = bWASH;
        } // 클리너 노즐 IO 출력 함수
        public void Setting_CycleStop(bool bFlag)
        {
            CM.OPTION[CM.Nozzle].DontStop = bFlag;
            CM.OPTION[CM.Spinner].DontStop = bFlag;
        }
    }
}