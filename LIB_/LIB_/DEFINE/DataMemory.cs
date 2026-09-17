using Object;

namespace LIB_.DEFINE
{
    public class CStr
    {
        public static string[] Name = new string[DATA_.Memory];
        public static string[] Is   = new string[DATA_.Memory];

        public const int Warn                       = 0;    // 워닝문구들
        public const int FromErrNameText            = 1;    // 메인폼 에러 텍스트박스 내용.
        public const int ManualCycleRunMeesge       = 2;    // 사이클 런닝 메세지
        public const int AlignNumber                = 3;    // 스테이지 얼라인 정보.
        public const int WarpageMeasure             = 4;    // 두께 측정 시 메세지
        public const int InfoCutSp1                 = 5;    // 스핀들1 컷팅 정보
        public const int InfoCutSp2                 = 6;    // 스핀들2 컷팅 정보
        public const int CurStageLaserDistance      = 7;    // 현재 선택 테이블 레이져 측정 거리
        public const int LogCutMath                 = 8;    // 컷팅 연산 로그
        public const int GetCutNumber               = 9;    // 로그 기록으로 변경 !! HK.PARK
        public const int KerfErrMessage             = 10;   // 커프 측정 에러 내용!
        public const int MSDC_ID                    = 11;   // MSDC ID 
        public const int MSDC_MONTHLY               = 12;   // MSDC MONTHLY 확인 시작 시간
        public const int MSDC_WEEKLY                = 13;   // MSDC WEEKLY 확인 시작 시간
        public const int MSDC_DAILY                 = 14;   // MSDC DAILY 확인 시작 시간

        public const int Path_IndexOffset           = 15;   // 센터 옵셋 로그 저장 경로
        public const int Log_IndexOffset            = 16;   // 센터 옵셋 로그 버퍼

        public const int Ch1Poin1                   = 17;
        public const int Ch1Poin2                   = 18;
        public const int Ch1Center1                 = 19;
        public const int Ch1Center2                 = 20;
        public const int Ch1CenterOffset            = 21;

        public const int Ch2Poin1                   = 22;
        public const int Ch2Poin2                   = 23;
        public const int Ch2Center1                 = 24;
        public const int Ch2Center2                 = 25;
        public const int Ch2CenterOffset            = 26;

        public const int Blade1_IndexOffsetStart    = 27;
        public const int Blade2_IndexOffsetStart    = 28;
        public const int Blade1_IndexOffsetEnd      = 29;
        public const int Blade2_IndexOffsetEnd      = 30;

        public const int WaitRPM                    = 31;   // iverter.waitrpm 함수 수치 확인 

        //ACS 값
        public const int ACS_INTERLOCK              = 32;
        public const int ACS_REQUEST                = 33;   // ACS에서 LOT-VALIDATION 응답 결과값 버퍼 변수. (0=대기, 1=레시피변경 요청, 2=NG)
        public const int ACS_REQUEST_TIME           = 34;
        public const int ACS_LOT                    = 35;
        public const int ACS_MODEL                  = 36;
        public const int ACS_PPID                   = 37;
        public const int ACS_RECIPE_ID              = 38;
        public const int ACS_RECIPE_VALUE           = 39;
        public const int ACS_MESSAGE                = 40;
        public const int ACS_PARA                   = 41;
        public const int ACS_PARA_VALUE             = 42;

        //EQP 값
        public const int EQP_REQUEST                = 43;   //REDY = 0(대기상태), 요청 = 1, SUCCESS = 2(레스피 변경 완료), ERROR = 3(변경 중 에러 발생)
        public const int EQP_LOTVALIDATION          = 44;   // READY = 0(대기 상태), 1=요청, 2=성공, 3=NG
        public const int EQP_MESSAGE                = 45;

        public const int ACS_STATE                  = 46;
        public const int ACS_LOSS                   = 47;

        public const int SawingWaterErrMesage       = 48;

        public const int OPVisionDisplyMoveInfo     = 49;
        public const int MappingInspectionNum       = 50;

        static public void Label() {
            Name[Warn]                      = "Warn";
            Name[FromErrNameText]           = "FromErrNameText";
            Name[ManualCycleRunMeesge]      = "ManualCycleRunMeesge";
            Name[AlignNumber]               = "AlingNumber";
            Name[WarpageMeasure]            = "WarpageMeasure";
            Name[InfoCutSp1]                = "InfoSp1Cutting";
            Name[InfoCutSp2]                = "InfoSp2Cutting";
            Name[CurStageLaserDistance]     = "LaserMeasureDistance";
            Name[LogCutMath]                = "CuttingMathLog";
            Name[GetCutNumber]              = "GetCuttingNumber";
            Name[KerfErrMessage]            = "KerfError";
            Name[MSDC_ID]                   = "MSDC ID";
            Name[MSDC_MONTHLY]              = "MSDC MONTHLY";
            Name[MSDC_WEEKLY]               = "MSDC WEEKLY";
            Name[MSDC_DAILY]                = "MSDC DAILY";

            Name[Path_IndexOffset]          = "PathIndexOffset";
            Name[Log_IndexOffset]           = "LogIndexOffset";

            Name[Ch1Poin1]                  = "Ch1Point1";
            Name[Ch1Poin2]                  = "Ch1Point2";
            Name[Ch1Center1]                = "Ch1Center1";
            Name[Ch1Center2]                = "Ch1Center2";
            Name[Ch1CenterOffset]           = "Ch1CenterOffset";

            Name[Ch2Poin1]                  = "Ch2Point1";
            Name[Ch2Poin2]                  = "Ch2Point2";
            Name[Ch2Center1]                = "Ch2Center1";
            Name[Ch2Center2]                = "Ch2Center2";
            Name[Ch2CenterOffset]           = "Ch2CenterOffset";

            Name[Blade1_IndexOffsetStart]   = "Blade1IndexOffsetStart";
            Name[Blade2_IndexOffsetStart]   = "Blade2IndexOffsetStart";
            Name[Blade1_IndexOffsetEnd]     = "Blade1IndexOffsetEnd";
            Name[Blade2_IndexOffsetEnd]     = "Blade2IndexOffsetEnd";

            Name[WaitRPM]                   = "WaitRpm";

            Name[ACS_INTERLOCK]             = "ACSInterlock";
            Name[ACS_REQUEST]               = "ACSRequest";
            Name[ACS_REQUEST_TIME]          = "ACSRequestTime";
            Name[ACS_LOT]                   = "ACSLot";
            Name[ACS_MODEL]                 = "ACSModel";
            Name[ACS_PPID]                  = "ACS PPID";
            Name[ACS_RECIPE_ID]             = "ACSRecipeID";
            Name[ACS_RECIPE_VALUE]          = "ACSRecipeValue";
            Name[ACS_MESSAGE]               = "ACSMessage";
            Name[ACS_PARA]                  = "ACSPara";
            Name[ACS_PARA_VALUE]            = "ACSParaValue";

            Name[EQP_REQUEST]               = "EQPRequest";
            Name[EQP_LOTVALIDATION]         = "EQPLotValidation";
            Name[EQP_MESSAGE]               = "EQPMessage";

            Name[ACS_STATE]                 = "ACSState";
            Name[ACS_LOSS]                  = "ACSLoss";
        }
    }

    public class CInt : DATA_
    {
        public static string[] Name = new string[Memory];
        public static int[] Is = new int[Memory];

        public const int OffNumber                      = 0;    // 자동 OFF 할 스위치 번호(OP PANAL 스위치)
        public const int InCnt                          = 1;    // 자재 투입 개수
        public const int OutCnt                         = 2;    // 자재 배출 개수
        public const int CurMappingCh                   = 3;    // 현재 맵핑 얼라인 채널.
        public const int ErrorCount                     = 4;    // 24시간 기준 error 개수.
        public const int TimeIntrkChk                   = 5;    // 정지 상태에서 인터록 변경확인을 위해.
        public const int DressingCurCnt                 = 6;    // 드레싱 모드 중 현재 다이싱 커팅 수량
        public const int DressingTotalCnt               = 7;    // 선택 드레싱 모드 총 다이싱 커팅 수량
        public const int Sp1Send                        = 8;    // 스핀들1 통신 상태 확인 카운트
        public const int Sp2Send                        = 9;    // 스핀들2 통신 상태 확인 카운트
        public const int LDStackerWarnning              = 10;   // 로더 스태커 공급 경고음!
        public const int ManualRepeatDelay              = 11;   // 메뉴얼 반복 실행 시 대기 시간
        public const int CurDicingChannel               = 12;   // 현재 가공 채널
        public const int SawingCnt1                     = 13;   // 현재 작업 테이블1 쏘잉 카운터
        public const int SawingCnt2                     = 14;   // 현재 작업 테이블2 쏘잉 카운터
        public const int Sp1ComSendCnt                  = 15;   // 스핀들1 통신 보낸 횟수
        public const int Sp2ComSendCnt                  = 16;   // 스핀들2 통신 보낸 횟수
        public const int ChuckContactCnt1               = 17;   // 스테이즈1 척-콘텍 카운터 (1초마다 자동 저장)
        public const int ChuckContactCnt2               = 18;   // 스테이즈2 척-콘텍 카운터 
        public const int TotalChuckContactCnt           = 19;   // 거리 대비 척-콘텍 TOTAL 카운터 
        public const int CurGroup1                      = 20;   // 스테이즈1 다이싱 현재 진행 그룹 번호
        public const int CurCh1                         = 21;   // 스테이즈1 다이싱 현재 진행 채널 번호
        public const int SawStartNum1                   = 22;   // 스테이즈1 쏘잉 시작 번호
        public const int CurGroup2                      = 23;   // 스테이즈2 다이싱 현재 진행 그룹 번호
        public const int CurCh2                         = 24;   // 스테이즈2 다이싱 현재 진행 채널 번호
        public const int SawStartNum2                   = 25;   // 스테이즈2 쏘잉 시작 카운터
        public const int ManualUseSelectCh              = 26;   // 메뉴얼 컷팅 현채널 번호.
        public const int Sp1SawCnt                      = 27;   // 스핀들1 쏘잉 횟수 
        public const int Sp2SawCnt                      = 28;   // 스핀들2 쏘잉 횟수
        public const int SampleInspectionCnt            = 29;   // 현재 자재 언로더 수량 확인
        public const int CurSlitStage                   = 30;   // 현재 슬립컷 측정 테이블 번호
        public const int CurSlitCh                      = 31;   // 현재 슬립컷 측정 채널 번호
        public const int CurSlitCut                     = 32;   // 현재 슬립컷 측정 cutting 라인
        public const int CurSlitMeasureIndex            = 33;   // 현재 슬립컷 측정 x방향 인덱스
        public const int AutoRunOPModeCheckTime         = 34;   // OP에서 설비 RUN 진행시 t초 후에 OP로 자동 전환 플러그

        public const int St1Sp1Cut                      = 35;
        public const int St1Sp2Cut                      = 36;
        public const int St2Sp1Cut                      = 37;
        public const int St2Sp2Cut                      = 38;
        public const int St1Sp1CurCut                   = 39;
        public const int St1Sp2CurCut                   = 40;
        public const int St2Sp1CurCut                   = 41;
        public const int St2Sp2CurCut                   = 42;
        public const int ChipSizeInspectionDelayTime    = 43;   // 칩 사이즈 검사 POP-UP 후 t초 후 까지 무음답이면 경고로 부져 낌
        public const int Sp1AutoDownChkCnt              = 44;
        public const int Sp2AutoDownChkCnt              = 45;
        public const int LogErrNum                      = 46;   // 삼성전기 알람 로그 위한 현재 발생 알람 번호 
        public const int CntSleepMode                   = 47;   // 슬립 모드

        public const int OneDay_InCnt                   = 48;
        public const int OneDay_OutCnt                  = 49;

        public const int RunDownCheckCnt                = 50;   // run-down 소재 없는데 설비 run 상태 확인 

        public const int MonRunDownCnt                  = 51;
        public const int BeforeCheckOutputCnt           = 52;

        public const int RunningCout                    = 53;   // 설비 오토 런닝 확인 시간 sec count 


        public const int IndexAutoSaveBackUpDataCnt     = 216;  // 신축성 auto 저장 모드 백업 데이트 획득 횟수


        #region //array
        public static int[] CurPi = { CurGroup1, CurGroup2 };
        public static int[] CurCh = { CurCh1, CurCh2 };
        public static int[] CurSawCnt = { SawStartNum1, SawStartNum2 };
        public static int[] ChuckContackCnt = { ChuckContactCnt1, ChuckContactCnt2 };
        public static int[] SawingCnt = { SawingCnt1, SawingCnt2 };
        #endregion //array

        static public void Label()
        {
            Name[OffNumber]                     = "OffNumber";
            Name[InCnt]                         = "InputCount";
            Name[OutCnt]                        = "OutputCount";
            Name[CurMappingCh]                  = "CurMappingChanal";
            Name[ErrorCount]                    = "Error count";
            Name[TimeIntrkChk]                  = "TimeIntrkChk";
            Name[DressingCurCnt]                = "DressingCurCnt";
            Name[DressingTotalCnt]              = "DressingTotalCnt";
            Name[Sp1Send]                       = "Sp1 SendMonitoring";
            Name[Sp2Send]                       = "Sp2 SendMonitoring";
            Name[LDStackerWarnning]             = "LDStackerWar";
            Name[ManualRepeatDelay]             = "ManualRepeatDelayTime";
            Name[CurDicingChannel]              = "CurrentDicingCh";
            Name[SawingCnt1]                    = "Stage1 SawingCnt";
            Name[SawingCnt2]                    = "Stage2 SawingCnt";
            Name[Sp1ComSendCnt]                 = "Sp1ComSendCnt";
            Name[Sp2ComSendCnt]                 = "Sp2ComSendCnt";
            Name[ChuckContactCnt1]              = "Stage1ChuckContactCnt";
            Name[ChuckContactCnt2]              = "Stage2ChuckContactCnt";
            Name[TotalChuckContactCnt]          = "TotalChuckContactCnt";
            Name[CurGroup1]                     = "Stage1 CurGroupCnt";
            Name[CurCh1]                        = "Stage1 CurChannelCnt";
            Name[SawStartNum1]                  = "Stage1 SawStartNum";
            Name[CurGroup2]                     = "Stage2 CurGroupCnt";
            Name[CurCh2]                        = "Stage2 CurChannelCnt";
            Name[SawStartNum2]                  = "Stage2 SawStartNum";
            Name[ManualUseSelectCh]             = "ManualUseSelectCh";
            Name[Sp1SawCnt]                     = "Sp1 SawingCnt";
            Name[Sp2SawCnt]                     = "Sp2 SawingCnt";
            Name[SampleInspectionCnt]           = "SampleInspectionCnt";
            Name[CurSlitStage]                  = "WarpageMeasureStage";
            Name[CurSlitCh]                     = "WarpageMeasureCh";
            Name[CurSlitCut]                    = "WarpageMeasureCut";
            Name[CurSlitMeasureIndex]           = "WarpageMeasureX";
            Name[AutoRunOPModeCheckTime]        = "AutoRunOpModeCheckTime";
            Name[St1Sp1Cut]                     = "Stage1 Sp1Cut";
            Name[St1Sp2Cut]                     = "Stage1 Sp2Cut";
            Name[St2Sp1Cut]                     = "Stage2 Sp1Cut";
            Name[St2Sp2Cut]                     = "Stage2 Sp2Cut";
            Name[St1Sp1CurCut]                  = "Stage1 Sp1CurCut";
            Name[St1Sp2CurCut]                  = "Stage1 Sp2CurCut";
            Name[St2Sp1CurCut]                  = "Stage2 Sp1CurCut";
            Name[St2Sp2CurCut]                  = "Stage2 Sp2CurCut";
            Name[ChipSizeInspectionDelayTime]   = "ChipInspectionCheckDelayTime";
            Name[Sp1AutoDownChkCnt]             = "Sp1 AutoDownCheckCnt";
            Name[Sp2AutoDownChkCnt]             = "Sp2 AutoDownCheckCnt";
            Name[LogErrNum]                     = "LogErrNum";   // 삼성전기 알람 로그 위한 현재 발생 알람 번호 
            Name[CntSleepMode]                  = "SleepModeCnt";
            Name[OneDay_InCnt]                  = "OneDayInCnt";
            Name[OneDay_OutCnt]                 = "OneDayOutCnt";
            Name[RunDownCheckCnt]               = "RunDownCheckCnt";
            Name[MonRunDownCnt]                 = "MonRunDownCnt";
            Name[BeforeCheckOutputCnt]          = "BeforeCheckOutputCnt";
        } // 정수 메모리 이름 MMI용도 나만 알고 있으면 됨.
    } // 정수 메모리 

    public class CDbl
    {
        public static string[] Name = new string[DATA_.Memory];
        public static double[] Is   = new double[DATA_.Memory];

        public const int TactTimeStart                      = 0;    // ONE CYCLE TIME START TIME
        public const int TactTimeEnd                        = 1;    // ONE CYCLE TIME END TIME
        public const int TimeCycle                          = 2;    // ONE CYCLE TIME
        public const int UPH                                = 3;    // 시간당 생산량  UPH = (3600 / CycleTime(sec)) * 처리 수량
        public const int DressingSpd                        = 4;    // 드레싱 모드 속도
        public const int ContactCycleTime                   = 5;    // 콘텍 택타임
        public const int AlignVisionCycleTime               = 6;    // 맵칭 얼라인 택타임
        public const int St1DicingCycleTime                 = 7;    // 테이블1 다이싱 택타임
        public const int St2DicingCycleTime                 = 8;    // 테이블2 다이싱 택타임
        public const int CleanerCycleTime                   = 9;    // 클리너 택타임
        public const int LDPkrCycleTime                     = 10;   // 로더 피커 사이클 타임
        public const int ULDPkrCycleTime                    = 11;   // 언로더 피커 사이클 타임
        public const int LDStackerCycleTime                 = 12;   // 로더 스태커 사이클 타임
        public const int ULDStackerCycleTime                = 13;   // 언로더 스태커 사이클 타임  
        public const int CurLaserDistanceSt1                = 14;   // 테이블1 레이져 측정 거리 (mm)
        public const int CurLaserDistanceSt2                = 15;   // 테이블2 레이져 측정 거리 (mm)
        public const int MeasureCycleTime                   = 16;   // 자재 측정 사이클 타임 (sec) 
        public const int SlitCutMeasureOneCycleTime         = 17;   // 자재 한줄 측정 시간 (sec)
        public const int ProductSizeX                       = 18;   // 자재 사이즈 (mm)
        public const int ProductSizeY                       = 19;   // 자재 사이즈 (mm)

        public const int PreAlignStandardOffsetX            = 20;   // 프리얼라인 Search/Mark Roi X(w) 기준 위치!
        public const int PreAlignStandardOffsetY            = 21;   // 프리얼라인 Search/Mark Roi Y(h) 기준 위치!
        public const int PreAlignCamProductCenterOffsetX    = 22;
        public const int PreAlignCamProductCenterOffsetY    = 23;

        public const int PreAlignCamProductHalfPixelX       = 24;
        public const int PreAlignCamProductStandardPX       = 25;
        public const int PreAlignCamProductStandardPY       = 26;
        public const int PreAlignBarCenterPxlX              = 27;
        public const int PreAlignBarCenterPosY              = 28;
        public const int PreAlienBarStartPosY               = 29;
        public const int PreAlienBarEndPosY                 = 30;
        public const int PreAlignInspBarCenterPosY          = 31;
        public const int PreAlienInspBarStartPosY           = 32;
        public const int PreAlienInspBarEndPosY             = 33;

        public const int Top2PointAngle                     = 34;   // 상부 2점의 각도 확인
        public const int Btm2PointAngle                     = 35;   // 하부 2점의 각도 확인
        public const int TopBtmAngle                        = 36;   // 상/하부 각도 확인 
        public const int Angle3Point                        = 37;   // 3점의 각도 확인 

        public const int Stage1_MarkOffsetX                 = 38;
        public const int Stage1_MarkOffsetY                 = 39;
        public const int Stage2_MarkOffsetX                 = 40;
        public const int Stage2_MarkOffsetY                 = 41;

        public const int ManualCycleTime                    = 42;
        public const int ManualCycleOptionTime              = 43;

        public const int STTact                             = 44;

        public const int RMS_Spinble1BladeThickness         = 45;   //
        public const int RMS_Spinble2BladeThickness         = 46;   //

        public const int BarRunCycle                        = 47;
        public const int BarNotRunTime                      = 48;

        //----------------------------------------- 50부터 사용자 영역
        public const int St1DistanceX                       = 50;   // 스테이즈1 가공 길이
        public const int St2DistanceX                       = 51;   // 스테이즈2 가공 길이
        public const int St1SawSpd                          = 52;   // 스테이즈1 가공 속도
        public const int St2SawSpd                          = 53;   // 스테이즈2 가공 속도
        public const int Sp1ContactStart                    = 54;   // 스핀들1 콘텍 시작 위치
        public const int Sp2ContactStart                    = 55;   // 스핀들2 콘텍 시작 위치
        public const int Sp1ContactEnd                      = 56;   // 스핀들1 콘텍 완료 위치
        public const int Sp2ContactEnd                      = 57;   // 스핀들2 콘텍 완료 위치
        public const int Sp1NonSensing1                     = 58;   // 스핀들1 논-콘텍 첫번째 센싱 위치
        public const int Sp2NonSensing1                     = 59;   // 스핀들2 논-콘텍 첫번째 센싱 위치
        public const int Sp1NonSensing2                     = 60;   // 스핀들1 논-콘텍 두번째 센싱 위치
        public const int Sp2NonSensing2                     = 61;   // 스핀들2 논-콘텍 두번째 센싱 위치
        public const int Sp1St1ChuckNon_NonResult           = 62;   // 스핀들1 테이블1 척/논-콘텍 후 논-콘택 결과 위치 
        public const int Sp2St1ChuckNon_NonResult           = 63;
        public const int Sp1St2ChuckNon_NonResult           = 64;
        public const int Sp2St2ChuckNon_NonResult           = 65;
        public const int Sp1St1ChuckNon_ChuckResult         = 66;   // 스핀들1 테이블1 척/논-콘텍 후 척-콘텍 결과 위치
        public const int Sp2St1ChuckNon_ChuckResult         = 67;
        public const int Sp1St2ChuckNon_ChuckResult         = 68;
        public const int Sp2St2ChuckNon_ChuckResult         = 69;
        public const int FilmCenterX                        = 70;   // 스테이즈 안착 된 필름 중심 위치 X
        public const int FilmCenterY                        = 71;   // 스테이즈 안착 된 필름 중심 위치 Y
        public const int FilmCenterT                        = 72;   // 스테이즈 안착 된 필름 중심 위치 T
        public const int WarpagePitchX                      = 73;   // 어페이지 측정 X 라인 피치
        public const int WarpagePitchY                      = 74;   // 어페이지 측정 Y 라인 피치 
        public const int WarpageStartX                      = 75;   // 어페이지 검사 시작위치
        public const int WarpageStartY                      = 76;   // 어페이지 검사 시작 위치
        public const int FilmDitance                        = 77;   // 필름 길이
        public const int Sp1HairLineWidth                   = 78;   // Spindle1 HairLineWidth
        public const int Sp2HairLineWidth                   = 79;   // Spindle2 HairLineWidth

        public const int Sp1RunAutoDnPitch                  = 80;   // 스핀들 다이싱 가공 중 자동 다운 피치 (블레이드 마모량에 따라 누적) -> 정리 보류!
        public const int Sp2RunAutoDnPitch                  = 81;   // 스핀들 다이싱 가공 중 자동 다운 피치

        public const int TopLastMarkX                       = 82;   // 쉬트 TOP 마지막 위치 X 결과값.
        public const int BtmLasstMarkX                      = 83;   // 쉬트 BTM 마지막 위치 X 결과값.
        public const int MarkTopLength                      = 84;   // 쉬트 TOP 위치 신축성  
        public const int MarkBtmLength                      = 85;   // 쉬트 BTM 위치 신축성
        public const int Sp1Contact                         = 86;   // 스핀들1 콘텍 위치 
        public const int Sp2Contact                         = 87;   // 스핀들2 콘텍 위치
        public const int Sp1HairLineY                       = 88;   // 스핀들1 헤어라인 동작 후 스핀들 기준 Y 위치 버퍼
        public const int Sp2HairLineY                       = 89;   // 스핀들2 헤어라인 동작 후 스핀들 기중 Y 위치 버퍼
        public const int Sp1CenterZeroX                     = 90;   // 스핀들1 카메라 기준 제로 값
        public const int Sp1CenterZeroY                     = 91;   // 스핀들1 카메라 기준 제로 값            
        public const int Sp2CenterZeroX                     = 92;   // 스핀들2 카메라 기준 제로 값
        public const int Sp2CenterZeroY                     = 93;   // 스핀들2 카메라 기준 제로 값            
        public const int St1Sp1FirstLineX                   = 94;   // 스테이지1 스핀들1 카메라 초기 체크 패턴위치 X값
        public const int St1Sp1FirstLineY                   = 95;   // 스테이지1 스핀들1 카메라 초기 체크 패턴위치 Y값
        public const int St1Sp2FirstLineX                   = 96;   // 스테이지1 스핀들2 카메라 초기 체크 패턴위치 X값
        public const int St1Sp2FirstLineY                   = 97;   // 스테이지1 스핀들2 카메라 초기 체크 패턴위치 Y값
        public const int St2Sp1FirstLineX                   = 98;   // 스테이지2 스핀들1 카메라 초기 체크 패턴위치 X값
        public const int St2Sp1FirstLineY                   = 99;   // 스테이지2 스핀들1 카메라 초기 체크 패턴위치 Y값
        public const int St2Sp2FirstLineX                   = 100;  // 스테이지2 스핀들2 카메라 초기 체크 패턴위치 X값
        public const int St2Sp2FirstLineY                   = 101;  // 스테이지2 스핀들2 카메라 초기 체크 패턴위치 Y값
        public const int St1SpFirstLineT                    = 102;  // 스테이지1 스핀들 카메라 초기 체크 패턴위치 Th값
        public const int St2SpFirstLineT                    = 103;  // 스테이지1 스핀들 카메라 초기 체크 패턴위치 th값
        public const int MileafeSP1Cnt                      = 104;  // 스핀들1 누적카운터 
        public const int MileafeSP2Cnt                      = 105;  // 스핀들2 누적카운터 
        public const int MileafeSp1Length                   = 106;  // 스핀들1 누적거리
        public const int MileafeSp2Length                   = 107;  // 스핀들2 누적거리
        public const int St1MappingY1Offset                 = 108;  // 스테이지1 매핑 카메라 와 스핀들1 옵셋거리
        public const int St1MappingY2Offset                 = 109;  // 스테이지1 매핑 카메라 와 스핀들2 옵셋거리
        public const int St2MappingY1Offset                 = 110;  // 스테이지2 매핑 카메라 와 스핀들1 옵셋거리
        public const int St2MappingY2Offset                 = 111;  // 스테이지2 매핑 카메라 와 스핀들2 옵셋거리

        public const int St1OneTimeChageVac                 = 112;  // 테이블1 한사이클 진공 변경 값 (한 사이클 후 원복)
        public const int St2OneTimeChageVac                 = 113;  // 테이블2 한사이클 진공 변경 값 (한 사이클 후 원복)
        public const int CurExposureSp1                     = 114;  // 스핀들1 블레이드 EXPOSURE 값 (버퍼용도)
        public const int CurExposureSp2                     = 115;  // 스핀들2 블레이드 EXPOSURE 값 (버퍼용도)
        public const int St1SawingStart                     = 116;  // 테이블1 쏘잉 시작 X 위치
        public const int St2SawingStart                     = 117;  // 테이블2 쏘잉 시작 X 위치
        public const int SlitEndX                           = 118;  // 슬립 X 방향 측정 마지막 위치 (마진 적용 위치)
        public const int St1Sp1CenterY                      = 119;  // 스핀들1 카메라 테이블1 중심 Y 위치
        public const int St1Sp2CenterY                      = 120;  // 스핀들2 카메라 테이블1 중심 Y 위치
        public const int St1MappingCenterY                  = 121;  // 맵핑 카메라 테이블1 중심 Y 위치
        public const int St2MappingCenterY                  = 122;  // 맵핑 카메라 테이블2 중심 Y 위치
        public const int St2Sp1CenterY                      = 123;  // 스핀들1 카메라 테이블2 중심 Y 위치
        public const int St2Sp2CenterY                      = 124;  // 스핀들2 카메라 테이블2 중심 Y 위치

        public const int St1MappingCamOffsetY1              = 125;
        public const int St1MappingCamOffsetY2              = 126;
        public const int St2MappingCamOffsetY1              = 127;
        public const int St2MappingCamOffsetY2              = 128;
        public const int St1Sp1CamBladeOffsetY              = 129;
        public const int St1Sp2CamBladeOffsetY              = 130;
        public const int St2Sp1CamBladeOffsetY              = 131;
        public const int St2Sp2CamBladeOffsetY              = 132;

        public const int BufChuckNonResult                  = 133;  // 논콘텍 값과 척콘텍 값 편차.
        public const int St1TopMarkLength                   = 134;
        public const int St1BtmMarkLength                   = 135;
        public const int St2TopMarkLength                   = 136;
        public const int St2BtmMarkLength                   = 137;
        public const int MarkLength                         = 138;  // 
        public const int YIndexOffset                       = 139; //
        public const int CenterIndexOffset                  = 140;
        public const int TIndexOffset                       = 141;

        public const int NozzleSpeed                        = 142;  // 노즐 구동 속도 (mm/sec)
        public const int NozzleMove                         = 143;  // 노즐 위치 (mm)
        public const int FlangeOD                           = 144;  // 스핀들 블렌즈 외경 (49.5 / 46.8) 두 종료 있음! -> 49.5로 하드 코딩 기존에 first 위치를 49.5로 하드 코딩 해서 나머지 설비들 때문에!
        public const int Sp1BladeOD                         = 145;  // 스핀들1 블레이드 외경값 
        public const int Sp2BladeOD                         = 146;  // 스핀들2 블레이드 외경값 
        public const int RearFlangeOD                       = 147;  // 스핀들 블렌즈 외경 (49.5 / 46.8) 두 종료 있음!
        public const int IntkBufExposure                    = 149;
        public const int IntkExposureSp1                    = 150;  // 인터락 
        public const int IntkExposureSp2                    = 151;  // 인터락 
        public const int ExposureConsumptionSp1             = 152;  // 스핀들1 블레이드 EXPOSURE 사용량 (버퍼용도)
        public const int ExposureConsumptionSp2             = 153;  // 스핀들2 블레이드 EXPOSURE 사용량 (버퍼용도)
        public const int Sp1AutoDownPitch                   = 154;
        public const int Sp2AutoDownPitch                   = 155;
        public const int Consumption                        = 156;
        public const int OneCutPitch                        = 157;

        public const int PreAlignSearchRoiW                 = 158;  // 버퍼 프리얼라인 검사 영역 w 
        public const int PreAlignSearchRoiH                 = 159;  // 버퍼 프리얼라인 검사 영역 h
        public const int PreAlignSearchRoiOffsetX           = 160;  // 버퍼 프리얼라인 검사 영역 x offset

        public const int PreAlign_OffsetX1                  = 161;  // 버퍼 프리얼라인 기준점 옵셋1 x     
        public const int PreAlign_OffsetY1                  = 162;  // 버퍼 프리얼라인 기준점 옵셋1 y
        public const int PreAlign_OffsetX2                  = 163;  // 버퍼 프리얼라인 기준점 옵셋2 x     
        public const int PreAlign_OffsetY2                  = 164;  // 버퍼 프리얼라인 기준점 옵셋2 y

        public const int AiMarkCenterPixel_X                = 165;  // ai engine 사용 마크 중심 위치 x
        public const int AiMarkCenterPixel_Y                = 166;  // ai engine 사용 마크 중심 위치 y
        public const int AiMarkCenter_X                     = 165;
        public const int AiMarkCenter_Y                     = 166;

        public const int Probe_1                            = 167;
        public const int Probe_2                            = 168;


        #region //ARRAY
        public static int[] BladeOD = { Sp1BladeOD, Sp2BladeOD };
        public static int[] Sp1CamCenterY = { St1Sp1CenterY, St2Sp1CenterY };
        public static int[] Sp2CamCenterY = { St1Sp2CenterY, St2Sp2CenterY };
        public static int[] MappingCenterY = { St1MappingCenterY, St2MappingCenterY };
        public static int[] MappingCamOffsetY1 = { St1MappingCamOffsetY1, St2MappingCamOffsetY1 };
        public static int[] MappingCamOffsetY2 = { St1MappingCamOffsetY2, St2MappingCamOffsetY2 };
        public static int[] Sp1CamBladeOffsetY = { St1Sp1CamBladeOffsetY, St2Sp1CamBladeOffsetY };
        public static int[] Sp2CamBladeOffsetY = { St1Sp2CamBladeOffsetY, St2Sp2CamBladeOffsetY };
        public static int[] TopLength = { St1TopMarkLength, St2TopMarkLength };
        public static int[] BTMLength = { St1BtmMarkLength, St2BtmMarkLength };

        public static int[] MarkOffsetX = { Stage1_MarkOffsetX, Stage2_MarkOffsetX };
        public static int[] MarkOffsetY = { Stage1_MarkOffsetY, Stage2_MarkOffsetY };

        public static int[] SawDistance = { St1DistanceX, St2DistanceX };                               // 다이싱 거리
        public static int[] SawSpeed = { St1SawSpd, St2SawSpd };                                     // 다이싱 속도
        public static int[] ContactStart = { Sp1ContactStart, Sp2ContactStart };                         // 스핀들 콘텍 시작 위치
        public static int[] ContactEndPos = { Sp1ContactEnd, Sp2ContactEnd };                             // 스핀들 콘텍 완료 위치
        public static int[] NonContactFirstPos = { Sp1NonSensing1, Sp2NonSensing1 };                           // 스핀들 논-콘텍 첫번째 센싱 위치
        public static int[] NonContactSecondPos = { Sp1NonSensing2, Sp2NonSensing2 };                           // 스핀들 논-콘텍 두번째 센싱 위치
        public static int[] Sp1ChuckNonNonResultPos = { Sp1St1ChuckNon_NonResult, Sp1St2ChuckNon_NonResult };       // 스핀들1 척/논-콘텍 후 논-콘택 결과 위치 
        public static int[] Sp2ChuckNonNonResultPos = { Sp2St1ChuckNon_NonResult, Sp2St2ChuckNon_NonResult };       // 스핀들2 척/논-콘텍 후 논-콘텍 결과 위치
        public static int[] Sp1ChuckNonChuckResultPos = { Sp1St1ChuckNon_ChuckResult, Sp1St2ChuckNon_ChuckResult };   // 스핀들1 척/논-콘텍 후 척-콘텍 결과 위치
        public static int[] Sp2ChuckNonChuckResultPos = { Sp2St1ChuckNon_ChuckResult, Sp2St2ChuckNon_ChuckResult };   // 스핀들2 척/논-콘텍 후 척-콘텍 결과 위치
        public static int[] SpindleAutoDownPitch = { Sp1RunAutoDnPitch, Sp2RunAutoDnPitch };                     // 스핀들 다이싱 가공 중 자동 다운 피치
        public static int[] HairLinePosY = { Sp1HairLineY, Sp2HairLineY };                               // 헤어라인 동작 후 스핀들 기준 Y 위치 버퍼
        public static int[] Sp1FirstLineX = { St1Sp1FirstLineX, St2Sp1FirstLineX };                       // 스핀들1 카메라 초기 체크 패턴위치 X값
        public static int[] Sp2FirstLineX = { St1Sp2FirstLineX, St2Sp2FirstLineX };                       // 스핀들2 카메라 초기 체크 패턴위치 X값
        public static int[] Sp1FirstLineY = { St1Sp1FirstLineY, St2Sp1FirstLineY };                       // 스핀들1 카메라 초기 체크 패턴위치 Y값
        public static int[] Sp2FirstLineY = { St1Sp2FirstLineY, St2Sp2FirstLineY };                       // 스핀들2 카메라 초기 체크 패턴위치 Y값
        public static int[] MileafeCnt = { MileafeSP1Cnt, MileafeSP2Cnt };                             // 스핀들 누적 카운터 
        public static int[] MileafeLength = { MileafeSp1Length, MileafeSp2Length };                       // 스핀들 누적 거리
        public static int[] OneTimeChageVac = { St1OneTimeChageVac, St2OneTimeChageVac };                   // 테이블 한사이클 진공 변경 값 (한 사이클 후 원복)

        public static int[] StageFirstLineT = { St1SpFirstLineT, St2SpFirstLineT };
        public static int[] MappingY1Offset = { St1MappingY1Offset, St2MappingY1Offset };
        public static int[] MappingY2Offset = { St1MappingY2Offset, St2MappingY2Offset };
        public static int[] LaserDistanceStage = { CurLaserDistanceSt1, CurLaserDistanceSt2 };                 // 레이져 측정 거리
        public static int[] ExposureConsumption = { ExposureConsumptionSp1, ExposureConsumptionSp2 };
        public static int[] AutoDownPitch = { Sp1AutoDownPitch, Sp2AutoDownPitch };
        #endregion //ARRAY

        static public void Label()
        {
            Name[TactTimeStart] = "StartTime";
            Name[TactTimeEnd] = "OneCycleEndTime";
            Name[TimeCycle] = "OneCycleTact";
            Name[UPH] = "UPH";
            Name[DressingSpd] = "DressingSpeed";
            Name[ContactCycleTime] = "ContactCycleTime";
            Name[AlignVisionCycleTime] = "AlignVisionCycleTime";
            Name[St1DicingCycleTime] = "Stage1DicingCycleTime";
            Name[St2DicingCycleTime] = "Stage2DicingCycleTime";
            Name[CleanerCycleTime] = "CleanerCycleTime";
            Name[LDPkrCycleTime] = "LDPkTact";
            Name[ULDPkrCycleTime] = "ULDPkTact";
            Name[LDStackerCycleTime] = "LDStackerTact";
            Name[ULDStackerCycleTime] = "ULDStackerTact";
            Name[CurLaserDistanceSt1] = "Stage1 LaserMeasureDistance";
            Name[CurLaserDistanceSt2] = "Stage2 LaserMeasureDistance";
            Name[MeasureCycleTime] = "SlitCutMeasureOneBarCycleTime";
            Name[SlitCutMeasureOneCycleTime] = "SlitCutMeasureOneCycleTime";
            Name[ProductSizeX] = "ProductSizeX";
            Name[ProductSizeY] = "ProductSizeY";

            Name[PreAlignStandardOffsetX] = "PreAlignCamStandardPixelX";
            Name[PreAlignStandardOffsetY] = "PreAlignCamStandardPixelY";
            Name[PreAlignCamProductCenterOffsetX] = "PreAlignCamStandardX";
            Name[PreAlignCamProductCenterOffsetY] = "PreAlignCamStandardY";

            Name[PreAlignCamProductHalfPixelX] = "PreAlignCamProductHalfPixelX";
            Name[PreAlignCamProductStandardPX] = "PreAlignCamProductStandardPX";
            Name[PreAlignCamProductStandardPY] = "PreAlignCamProductStandardPY";
            Name[PreAlignBarCenterPxlX] = "PreAlignBarCenterPxlX";
            Name[PreAlignBarCenterPosY] = "PreAlignBarCenterPosY";
            Name[PreAlienBarStartPosY] = "PreAlienBarStartPosY";
            Name[PreAlienBarEndPosY] = "PreAlienBarEndPosY";
            Name[PreAlignInspBarCenterPosY] = "PreAlignInspBarCenterPosY";
            Name[PreAlienInspBarStartPosY] = "PreAlienInspBarStartPosY";
            Name[PreAlienInspBarEndPosY] = "PreAlienInspBarEndPosY";

            Name[Top2PointAngle] = "Top2PointAngle";
            Name[Btm2PointAngle] = "Btm2PointAngle";
            Name[TopBtmAngle] = "TopBtmAngle";
            Name[Angle3Point] = "Angle3Point";

            Name[Stage1_MarkOffsetX] = "Stage1MarkOffsetX";
            Name[Stage1_MarkOffsetY] = "Stage1MarkOffsetY";
            Name[Stage2_MarkOffsetX] = "Stage2MarkOffsetX";
            Name[Stage2_MarkOffsetY] = "Stage2MarkOffsetY";

            Name[ManualCycleTime] = "ManualCycleTime";
            Name[ManualCycleOptionTime] = "ManualCycleOptionTime";

            //--------------------------------------- 50부터 사용자 영역]
            Name[St1DistanceX] = "St1DistanceX";
            Name[St2DistanceX] = "St2DistanceX";
            Name[St1SawSpd] = "Stage1 Saw Speed";
            Name[St2SawSpd] = "Stage2 Saw Speed";
            Name[Sp1ContactStart] = "SP1ContactStartPos";
            Name[Sp2ContactStart] = "SP2ContactStartPos";
            Name[Sp1ContactEnd] = "SP1ContactEndPos";
            Name[Sp2ContactEnd] = "SP2ContactEndPos";
            Name[Sp1NonSensing1] = "SP1NonSensing1Pos";
            Name[Sp2NonSensing1] = "SP2NonSensing1Pos";
            Name[Sp1NonSensing2] = "SP1NonSensing2Pos";
            Name[Sp2NonSensing2] = "SP2NonSensing2Pos";
            Name[Sp1St1ChuckNon_NonResult] = "SP1ST1ChuckNon_NonResultPos";
            Name[Sp2St1ChuckNon_NonResult] = "SP2ST1ChuckNon_NonResultPos";
            Name[Sp1St2ChuckNon_NonResult] = "SP1ST2ChuckNon_NonResultPos";
            Name[Sp2St2ChuckNon_NonResult] = "SP2ST2ChuckNon_NonResultPos";
            Name[Sp1St1ChuckNon_ChuckResult] = "SP1ST1ChuckNon_ChuckResultPos";
            Name[Sp2St1ChuckNon_ChuckResult] = "SP2ST1ChuckNon_ChuckResultPos";
            Name[Sp1St2ChuckNon_ChuckResult] = "SP1ST2ChuckNon_ChuckResultPos";
            Name[Sp2St2ChuckNon_ChuckResult] = "SP2ST2ChuckNon_ChuckResultPos";
            Name[FilmCenterX] = "FilmCenterX";
            Name[FilmCenterY] = "FilmCenterY";
            Name[FilmCenterT] = "FilmCenterT";
            Name[WarpagePitchX] = "WarpagePitchX";
            Name[WarpagePitchY] = "WarpagePitchY";
            Name[WarpageStartX] = "WarpageStartX";
            Name[WarpageStartY] = "WarpageStartY";
            Name[FilmDitance] = "FilmDitance";
            Name[Sp1HairLineWidth] = "Sp1HairLineWidth";
            Name[Sp2HairLineWidth] = "Sp2HairLineWidth";

            Name[Sp1RunAutoDnPitch] = "Sp1AutoDnPitch";
            Name[Sp2RunAutoDnPitch] = "Sp2AutoDnPitch";

            Name[TopLastMarkX] = "TopLastMarkX";
            Name[BtmLasstMarkX] = "BtmLasstMarkX";
            Name[MarkTopLength] = "MarkTopLength";
            Name[MarkBtmLength] = "MarkBtmLength";
            Name[Sp1Contact] = "Sp1ContactPos";
            Name[Sp2Contact] = "Sp2ContactPos";
            Name[Sp1HairLineY] = "Sp1HairLineY";
            Name[Sp2HairLineY] = "Sp2HairLineY";
            Name[Sp1CenterZeroX] = "Sp1CenterZeroX";
            Name[Sp1CenterZeroY] = "Sp1CenterZeroY";
            Name[Sp2CenterZeroX] = "Sp2CenterZeroX";
            Name[Sp2CenterZeroY] = "Sp2CenterZeroY";
            Name[St1Sp1FirstLineX] = "St1Sp1FirstLineX";
            Name[St1Sp1FirstLineY] = "St1Sp1FirstLineY";
            Name[St1Sp2FirstLineX] = "St1Sp2FirstLineX";
            Name[St1Sp2FirstLineY] = "St1Sp2FirstLineY";
            Name[St2Sp1FirstLineX] = "St2Sp1FirstLineX";
            Name[St2Sp1FirstLineY] = "St2Sp1FirstLineY";
            Name[St2Sp2FirstLineX] = "St2Sp2FirstLineX";
            Name[St2Sp2FirstLineY] = "St2Sp2FirstLineY";
            Name[St1SpFirstLineT] = "St1SpFirstLineT";
            Name[St2SpFirstLineT] = "St2SpFirstLineT";
            Name[MileafeSP1Cnt] = "MileafeSp1Cnt";
            Name[MileafeSP2Cnt] = "MileafeSp2Cnt";
            Name[MileafeSp1Length] = "MileafeSp1Length";
            Name[MileafeSp2Length] = "MileafeSp2Length";
            Name[St1MappingY1Offset] = "St1 MappingY1Offset";
            Name[St1MappingY2Offset] = "St1 MappingY2Offset";
            Name[St2MappingY1Offset] = "St2 MappingY1Offset";
            Name[St2MappingY2Offset] = "St2 MappingY2Offset";

            Name[St1OneTimeChageVac] = "St1 OndTimeChangeVac";
            Name[St2OneTimeChageVac] = "St2 OndTimeChangeVac";
            Name[CurExposureSp1] = "Sp1 BladeExposure";
            Name[CurExposureSp2] = "Sp2 BladeExposure";
            Name[St1SawingStart] = "St1 SawingStartPos";
            Name[St2SawingStart] = "St2 SawingStartPos";
            Name[SlitEndX] = "SlipXEndPos";
            Name[St1Sp1CenterY] = "St1 Sp1 CenterY";
            Name[St1Sp2CenterY] = "St1 Sp2 CenterY";
            Name[St1MappingCenterY] = "St1 Mapping CenterY";
            Name[St2MappingCenterY] = "St2MappingCenterY";
            Name[St2Sp1CenterY] = "St2 Sp1 CenterY";
            Name[St2Sp2CenterY] = "St2 Sp2 CenterY";

            Name[St1MappingCamOffsetY1] = "St1 MappingCam OffsetY1";
            Name[St1MappingCamOffsetY2] = "St1 MappingCam OffsetY2";
            Name[St2MappingCamOffsetY1] = "St2 MappingCam OffsetY1";
            Name[St2MappingCamOffsetY2] = "St2 MappingCam OffsetY2";
            Name[St1Sp1CamBladeOffsetY] = "St1 Sp1Cam BladeOffsetY";
            Name[St1Sp2CamBladeOffsetY] = "St1 Sp2Cam BladeOffsetY";
            Name[St2Sp1CamBladeOffsetY] = "St2 Sp1Cam BladeOffsetY";
            Name[St2Sp2CamBladeOffsetY] = "St2 Sp2Cam BladeOffsetY";

            Name[BufChuckNonResult] = "BufChuckNonResultPos";
            Name[St1TopMarkLength] = "St1 TopMarkLength";
            Name[St1BtmMarkLength] = "St1 BtmMarkLength";
            Name[St2TopMarkLength] = "St2 TopMarkLength";
            Name[St2BtmMarkLength] = "St2 BtmMarkLength";
            Name[MarkLength] = "MarkLength";
            Name[YIndexOffset] = "YIndexOffset";
            Name[CenterIndexOffset] = "CenterIndexOffset";
            Name[TIndexOffset] = "TIndexOffset";

            Name[NozzleSpeed] = "NozzleMoveSpd";
            Name[NozzleMove] = "NozzleMovePos";
            Name[FlangeOD] = "FlangeOD";
            Name[Sp1BladeOD] = "Sp1BladeOD";
            Name[Sp2BladeOD] = "Sp2BladeOD";
            Name[RearFlangeOD] = "RearFlangeOD";
            Name[IntkBufExposure] = "IntkBufExposure";
            Name[IntkExposureSp1] = "IntkExposureSp1";
            Name[IntkExposureSp2] = "IntkExposureSp2";
            Name[ExposureConsumptionSp1] = "ExposureConsumptionSp1";
            Name[ExposureConsumptionSp2] = "ExposureConsumptionSp2";
            Name[Sp1AutoDownPitch] = "Sp1AutoDownPitch";
            Name[Sp2AutoDownPitch] = "Sp2AutoDownPitch";
            Name[Consumption] = "Consumption";
            Name[OneCutPitch] = "OneCutPitch";

            Name[PreAlignSearchRoiW] = "PreAlignSearchRoiW";
            Name[PreAlignSearchRoiH] = "PreAlignSearchRoiH";
            Name[PreAlignSearchRoiOffsetX] = "PreAlignSearchRoiOffsetX";

            Name[PreAlign_OffsetX1] = "PreAlign_OffsetX1";
            Name[PreAlign_OffsetY1] = "PreAlign_OffsetY1";
            Name[PreAlign_OffsetX2] = "PreAlign_OffsetX2";
            Name[PreAlign_OffsetY2] = "PreAlign_OffsetY2";

        } // 실수 메모리 이름 MMI용도 나만 알고 있으면 됨.
    }

    public class CBit : DATA_
    {
        public static string[] Name = new string[Memory];
        public static bool[] Is     = new bool[Memory];

        //----------------------------------------- 비트메모리 0 ~ 49 [시스템 프로그램 영역]
        public const int FirstStart                     = 0;    // 전체 초기화 및 lot-end 후 start 버튼 클릭시!
        public const int PushStop                       = 1;    // STOP S/W 눌림(기억)
        public const int PushStart                      = 2;    // START S/W 눌림(기억)
        public const int PushInitial                    = 3;    // INITIAL S/W 눌림(기억)
        public const int PushReset                      = 4;    // RESET S/W 눌림(기억)
        public const int PushEms                        = 5;    // 비상정지 S/W 눌림(기억)
        public const int PushStopRec                    = 6;    // STOP S/W 눌림(기억) 0.5초 유지
        public const int InitFail                       = 7;    // 초기화 실패
        public const int LotEnd                         = 8;    // Lot-End 플래그
        public const int EndInitial                     = 9;    // 초기화 완료 비트
        public const int FrmTeachingView1               = 10;   // 두께측정 테스트 - 바 두께 확인 비트 
        public const int ManualFlagCancel               = 11;   // 매뉴얼 실행 취소
        public const int ManualSpdReal                  = 12;   // 매뉴얼 동작시 실제 속도로 구동
        public const int LoadingStop                    = 13;   // 로딩 스태커 투입 중지.
        public const int MCRunIntrkChk                  = 14;   // 자동운전시 인터락 상태 확인 후 시작
        public const int Sp1Rs232                       = 15;   // 스핀들1 통신 상태 확인 플러그
        public const int Sp2Rs232                       = 16;   // 스핀들2 통신 상태 확인 플로그
        public const int Sp1COM                         = 17;   // 스핀들1 통신 끊김 확인.
        public const int Sp2COM                         = 18;   // 스핀들2 통신 끊김 확인.
        public const int UseBladeAutoDown               = 19;   // 블레이드 마모도 앞전 값 현재값 확인 다운 피치 결과 조건 확인
        public const int AlignReview                    = 20;   // 두점 얼라인 테스트 결과 값 화면 갱신
        public const int BladeChangeView                = 21;   // 블레이드 교체 view (스핀들 에어락 때문에);
        public const int ManualUseSelectCh              = 22;   // 메뉴얼 채널 선택 사용 기능.
        public const int Manual1DStop                   = 23;   // 매뉴얼 1D 보정중 정지
        public const int Manual1DFirst                  = 24;   // 매뉴얼 1D 보정 시작위치
        public const int Manual1DClose                  = 25;   // 매뉴얼 1D 종료
        public const int Manual1DRunning                = 26;   // 매뉴얼 1D 진행중 
        public const int FRMManualReView                = 27;   // 테이블 평탄 확인 플러그
        public const int Sp1Send                        = 28;
        public const int Sp2Send                        = 29;
        public const int OneCycleRun                    = 30;   // BLADE CHANGE OPEN CYCLE RUN
        public const int PMMode                         = 31;   // PM 모드 플러그
        public const int ToStop                         = 32;   // CONTACT 중에는 완료 후 STOP으로
        public const int TempRs232                      = 33;
        public const int PowerRs232                     = 34;
        public const int ZUp                            = 35;   // *확인 필요 함!!!!! HK.PARK*
        public const int ChkMesFirstAutoRun             = 36;   // 자동 작업 처음 시작시 체크비트 MES용 
        public const int MesSendFirstAutoRun            = 37;   // 자동 작업 처음 시작시 체크비트 MES용보고
        public const int MesSendLotend                  = 38;   // 작업완료 체크비트 MES용보고 
        public const int MesWaitLotend                  = 39;   // 작업완료 체크비트 MES용보고 버튼 색상  
        public const int EESLotValidation               = 40;   // EES lot validation 완료시
        public const int EESTrackin                     = 41;   // EES trackin 완료시 
        public const int EESFirstErr                    = 42;   // EES 에러 최초보고 1회용 비트
        public const int BladeBuzzerReset               = 43;   // 블레이드 교환 부져 리셋 플러그
        public const int halconlicense                  = 44;   // 할콘 라이센스 에러 
        public const int LotStart                       = 45;   // LOT 시작 
        public const int Sp1_NonSensing                 = 46;   // 스핀들1 논콘텍 센서 감지 확인
        public const int Sp2_NonSensing                 = 47;   // 스핀들2 논콘텍 센서 감지 확인
        public const int GemStopView                    = 48;   // LOSS VIEWER 활성화
        public const int ASCReading                     = 49;
        public const int ASCTestRecipeChange            = 50;
        public const int LossInterface                  = 51;   // acs 에서 loss 보고  
        public const int RemoteControl                  = 52;   // 원격 조작 중...   
        public const int MCError                        = 53;   // 설비 에러 발생 확인 비트!.
        public const int EQ_NotWork                     = 54;   // 설비 더이상 작업 진행 확인 플로그 (T: 작업 안하고 있음 / F: 작업 진행 중!)
        public const int WriteRunDownLog                = 55;   // 런다운 발생시 로그 기록! 시간때 확인 용도
        public const int RunContact                     = 56;   // 런다운 콘텍중에 발생했는지 확인 용도.
        public const int LossClick                      = 57;   // loss 진행 상태.

        public const int JobResetWriteSkip              = 58;   // 작업 취소 버튼 클릭 시 1장에 대한 ct 기록 스킵 하려고

        public const int ComProbe                       = 59;   // 프로브 콘트롤러 통신 연결 상태!
        public const int AutoProbeReading               = 60;   // 프로브 값 오토 리딩!
        public const int ProbeMeasureMode               = 61;   // 두께 측정 프로브 테스트 진행 !

        //--------------------------------------- 비트메모리 100 ~ x [사용자 영역]
        public const int LDStackerMask                  = 100; // 필름 로딩 픽업 요청
        public const int LDStackerSupply                = 101; // 필름 투입 요청     
        public const int ULDStackerEmpty                = 102; // 필름 배출 플레이스 요청
        public const int ULDStackerSupply               = 103; // 필름 배출 요청
        public const int CleannerStageClean             = 104;  // 클리너 테이블 크린 작업 진행
        public const int CleanStageInReq                = 105; // spinner clean 쉬트 공급
        public const int CleanStageMask                 = 106; // SPINNER CLEAN WAFER 쉬트 있음.
        public const int CleanStageExhust               = 107; // SPINDER CLEAN WAFER PICKUP 요청
        public const int CleanWork                      = 108; // CLEAN 공정 작업 
        public const int CleanWorkErr                   = 109; // CLEAN 공정 작업중 에러 발생대기  
        public const int LDPkrLoading                   = 110; // 로딩 피커 쉬트 공급 중 - 두께 측정 및 프리 얼라인 진행 중일 경우 ON (언로더 피커 쉬트 언로더 스태커에 내려 놓으면 안됨)
        public const int ULDPkrUnloding                 = 111; // 언로딩 피커 쉬트 배출 중 
        public const int LDPkrMask                      = 112; // 피커 자재 물고 잇음.
        public const int ULDPkrMask                     = 113; // 언로더 피커 쉬트 유무

        public const int Stage1SheetInReq               = 114; // 작업테이블 1 쉬트 공급
        public const int Stage1SheetOutReq              = 115; // 작업테이블 1 쉬트 배출
        public const int Stage2SheetInReq               = 116; // 작업테이블 2 쉬트 공급
        public const int Stage2SheetOutReq              = 117; // 작업테이블 2 쉬트 배출
        public const int Stage1Mask                     = 118; // 작업테이블1 웨이퍼 있음.
        public const int Stage2Mask                     = 119; // 작업테이블2 웨이퍼 있음.       
        public const int Stage1MappingRun               = 120; // 작업테이블 1 맵핑 얼라인 작업 중
        public const int Stage2MappingRun               = 121; // 작업테이블 2 맵핑 얼라인 작업 중
        public const int Sp1NonContactRun               = 122; // 스핀들1 논콘텍 중인지 확인 플러그
        public const int Sp2NonContactRun               = 123; // 스핀들2 논콘텍 중인지 확인 플러그
        public const int Sp1ChuckContactRun             = 124; // 척콘텍 중인지 확인 함수.
        public const int Sp2ChuckContactRun             = 125; // 척콘텍 중인지 확인 함수.
        public const int ContactState                   = 126; // 
        public const int St1DicingRunning               = 127; // 작업 테이블 1 다이싱 작업 중.
        public const int St2DicingRunning               = 128; // 작업 테이블 2 다이싱 작업 중. 
        public const int St1DicingStart                 = 129; // 다이싱 시작하는지 확인. 
        public const int St2DicingStart                 = 130; // 

        public const int ChkSpindleRecovery             = 131;  // [ChkSpindleRecovery] 스핀들 가공 회수 확인 => FALSE = 스핀들1 더 가공 / TRUE = 스핀들2 더 가공 (스킵 가공에 문제 발생하여 우선 sp1이 무조건 많이 컷팅 추후 버그 수정 예정)
        public const int MappingReCheckFlog             = 132;  // 맵핑 검사 중에 설비 정지 또는 에러 발생 했을 경우 ! 다시 측정함. 

        public const int St1DicingCycleRun              = 133;
        public const int St2DicingCycleRun              = 134;
        public const int St1Dicing                      = 135;
        public const int St2Dicing                      = 136;
        public const int HairlineSuccess                = 137; //헤어라인 동작 완료함.
        public const int St1JobReset                    = 138; //작업 테이블 1 다이싱 작업 취소
        public const int St2JobReset                    = 139; //작업 테이블 2 다이싱 작업 취소
        public const int St1DirectSpindleUp             = 140; //스핀들 급상승.
        public const int St2DirectSpindleUp             = 141; //스핀들 급상승.
        public const int CutStopSp1Cam                  = 142; //일시정지시 카메라 전환 
        public const int CutStopSp2Cam                  = 143; //일시정지시 카메라 전환 
        public const int LDStackerDicingWait            = 144; // [블레이드 사용량 오버 더이상 자재 투입 일시 정지] 다이싱 작업중에는 로더 스텍을 대기 한다 
        public const int MappingCam                     = 145; // 매핑 얼라인 고배율 카메라 전환 
        public const int St1ChuckCenterAutoCheck        = 146; //스테이지1 척 센터 자동 측정 비트 
        public const int St2ChuckCenterAutoCheck        = 147; //스테이지2 척 센터 자동 측정 비트 
        public const int FirstAutoRun                   = 148; // 자동 작업 처음 시작시 체크비트  
        public const int LDStackerNoProduct             = 149; // 로더 피커 소재 없음 체크 비트 
        public const int ManualCleanStop                = 150; //매뉴얼 클리너 정지 비트 
        public const int CleanerTableCleaning           = 151;  // 클리너 테이블 새척 작업 진행

        public const int MappingLCam                    = 152; //매핑 얼라인 저배율 카메라 전환 
        public const int FreeAlignLive                  = 153; //프리 얼라인 라이브 비트 
        public const int St1ChuckCenterWater            = 154; //스테이지1 척 센터 자동 측정 비트 물 
        public const int St2ChuckCenterWater            = 155; //스테이지2 척 센터 자동 측정 비트 물
        public const int ManaulVisionAlign              = 156; // 매뉴얼 비젼 얼라인 작업중 
        public const int St2FirstAutoRun                = 157; // 자동 작업 처음 시작시 체크비트 스테이지2번 동작시 
        public const int MappingWait                    = 158; // 매핑 카메라 대기중
        public const int St1MappingWait                 = 159; // 매핑 카메라 대기중 스테이지1
        public const int St2MappingWait                 = 160; // 매핑 카메라 대기중 스테이지2

        public const int SawingStop                     = 161;  // 쏘잉 중에 설비 정지됨!

        public const int Sp1DressCutContact             = 162; // 드레싱 컷팅후 콘텍 1 
        public const int Sp2DressCutContact             = 163; // 드레싱 컷팅후 콘텍 2 
        public const int ChipSizeInspectionStop         = 164;  // 칩사이즈검사를 위한 설비 정지

        public const int LDPkrLoadingSt1                = 165;  // 로딩 피커 테이블1 쉬트 공급 중 - 작업 테이블1에 쉬트 내려 놓고 있는 중 (언로더 피커 작업 테이블1에서 가져 가거나 언로더 스태커에 내려 놓으면 안됨!)
        public const int LDPkrLoadingSt2                = 166;  // 로딩 피커 테이블2 쉬트 공급 중 - 작업 테이블2에 쉬트 내려 놓고 있는 중 (언로더 피커 작업 테이블 1,2에서 가져 가나 언도러 스태커에 네려 놓으면 안됨!)
        public const int ULDPkrUnlodingSt1              = 167;  // 언로딩 피커 작업 테이블1 쉬트 배출 중 
        public const int ULDPkrUnlodingSt2              = 168;  // 언로딩 피커 작업 테이블2 쉬트 배출 중
        public const int St1ChuckClean                  = 169;  // 스테이지1 척 크리닝 
        public const int St2ChuckClean                  = 170;  // 스테이지2 척 크리닝
        public const int SampleInspectionView           = 171;  // 샘플 검사 활성화 화면 !

        public const int FirstWaterCheck                = 173;  // 처음 유량 CHECK시 대기 시간 주려고
        public const int AutoChuckCheck                 = 174;  // 오토 척 CHECK 진행
        public const int Sp1CamShutterOpen              = 175;  // 스핀들1 카메라 셔터 
        public const int Sp2CamShutterOpen              = 176;
        public const int St1ChkOverCutting              = 177;  // 과절단 체크 (STAGE1)
        public const int St2ChkOverCutting              = 178;  // 과절단 체크 (STAGE2)
        public const int ChanelContackMode              = 179;  // 다이싱 모드 채널 설정시
        public const int St1OneTimeChangeVacValue       = 180;
        public const int St2OneTimeChangeVacValue       = 181;
        public const int StageVacValueReView            = 182;
        public const int St1RunWarpage                  = 183;
        public const int St2RunWarpage                  = 184;

        public const int Ch1Sawing                      = 185;
        public const int Ch2Sawing                      = 186;

        public const int OneClick                       = 187;
        public const int MasterJog                      = 188;
        public const int ChkSt1_Sp1CamHirLine           = 189;  //헤어라인 check (true = check함 / fase = check 해야 함)
        public const int ChkSt1_Sp2CamHirLine           = 190;
        public const int ChkSt2_Sp1CamHirLine           = 191;
        public const int ChkSt2_Sp2CamHirLine           = 192;
        public const int DisSampleInspection            = 193;
        public const int DisAutoComplate                = 194;
        public const int DisWarnning                    = 195;
        public const int DisBladeLife                   = 196;
        public const int JogMove                        = 197; // 현재 조그 구동 중
        public const int WaitSampleInspectionDoorOpen   = 198;
        public const int SampleInspectionDoorOpen       = 199;  // 문열었음
        public const int OptionPatternMatchNotRepeat    = 200;  // 패턴매칭 에러 발생으로 마크 이상하여 repeat search 할수 없을 경우 무조건 1회만 검사 option
        public const int ViewFrmSampleInspection        = 201;
        public const int DualSp1Skip                    = 202;
        public const int DualSp2Skip                    = 203;
        public const int ReCheckMappingAlign            = 204;
        public const int SpindleHairLineVew             = 205;
        public const int ChuckNonContectInterlock       = 206;  // 척-논 콘텍 인터락 발생 경우 non, chuck contact 스위치 사라짐 플로그
        public const int LossReportCleaning             = 207;  // LOSS REPORT 클리닝 클릭 시 SPIDLE STOP 
        public const int DisLoadingStop                 = 208;  // 더이상 공급 자재 없는 상태에서 로딩 정지 상태임 경광등에 표시함 !
        public const int DisLoaderStackerStop           = 209;  // lot-end proces 메시져 후 이여서 진행 할 경우에 로더 스태커 공급 대기 중이면 경광등 표시함 ! 
        public const int DisLoaderStackerSupply         = 210;  // loader stacker 에서 자재 공급 
        public const int BitSleepMode                   = 211;  // 슬립 모드 활성화 !
        public const int BeforeNonCoverOpen_AirOn       = 212;  // 논콘텍 커버 오픈 전에 NCS AIR BLOW ON 실행 버튼!

        public const int Sp1NonContactCleanCheck        = 213;
        public const int Sp2NonContactCleanCheck        = 214;

        public const int SawingWaterErr                 = 215;

        public const int IndexAutoSaveMode              = 216;  // 신축성 auto 저장 모드 실행 확인 플러그

        public const int AiMarkPitchMove                = 217;  // ai engine 마크 중심위치로 이송 플로그

        // 모니터링! 
        public const int MonLDPkr       = 217;
        public const int MonContact     = 218;
        public const int MonCleaning    = 219;

        #region array
        public static int[] StageSheetInReq         = { Stage1SheetInReq, Stage2SheetInReq };
        public static int[] StageMask               = { Stage1Mask, Stage2Mask };
        public static int[] DicingStart             = { St1DicingStart, St2DicingStart };
        public static int[] StageWork               = { St1DicingRunning, St2DicingRunning };
        public static int[] Dicing                  = { St1Dicing, St2Dicing };
        public static int[] Sawing                  = { St1DicingCycleRun, St2DicingCycleRun };
        public static int[] JobCancel               = { St1JobReset, St2JobReset };
        public static int[] StageMapping            = { Stage1MappingRun, Stage2MappingRun };
        public static int[] StageMappingWait        = { St1MappingWait, St2MappingWait };
        public static int[] ChuckClean              = { St1ChuckClean, St2ChuckClean };
        public static int[] DressingContack         = { Sp1DressCutContact, Sp2DressCutContact };
        public static int[] SpindleZUp              = { St1DirectSpindleUp, St2DirectSpindleUp };
        public static int[] RunSpindleChuckContact  = { Sp1ChuckContactRun, Sp2ChuckContactRun };
        public static int[] RunNonContact           = { Sp1NonContactRun, Sp2NonContactRun };
        public static int[] ChkOverCut              = { St1ChkOverCutting, St2ChkOverCutting };
        public static int[] ChuckCenterAutoCheck    = { St1ChuckCenterAutoCheck, St2ChuckCenterAutoCheck };
        public static int[] ChuckCenterWater        = { St1ChuckCenterWater, St2ChuckCenterWater };
        public static int[] OneTimeChangeVacValue   = { St1OneTimeChangeVacValue, St2OneTimeChangeVacValue };
        public static int[] RunWarpage              = { St1RunWarpage, St2RunWarpage };
        public static int[] SpCamShutterOpen        = { Sp1CamShutterOpen, Sp2CamShutterOpen };
        public static int[] StageSheetOutReq        = { Stage1SheetOutReq, Stage2SheetOutReq };
        public static int[] LDPkrLoadingStage       = { LDPkrLoadingSt1, LDPkrLoadingSt2 };
        public static int[] ULDPkrUnlodingStage     = { ULDPkrUnlodingSt1, ULDPkrUnlodingSt2 };
        public static int[] NonSensing              = { Sp1_NonSensing, Sp2_NonSensing };

        public static int[] NonContactCleanCheck    = { Sp1NonContactCleanCheck, Sp2NonContactCleanCheck };
        #endregion array

        static public void Label() {
            //----------------------------------------- 비트메모리 0 ~ 99
            Name[FirstStart]                    = "FirstStartOn";
            Name[PushStop]                      = "PushStop";
            Name[PushStart]                     = "PushStart";
            Name[PushInitial]                   = "PushInitial";
            Name[PushReset]                     = "PushReset";
            Name[PushEms]                       = "PushEms";
            Name[PushStopRec]                   = "PushStopRec";
            Name[InitFail]                      = "InitFail";
            Name[LotEnd]                        = "LOT END";
            Name[EndInitial]                    = "END INITIAL";
            Name[FrmTeachingView1]              = "BarThicknessCheck";
            Name[ManualFlagCancel]              = "ManualFlagCancel";
            Name[ManualSpdReal]                 = "ManalSpeed";
            Name[LoadingStop]                   = "LoadingStop";
            Name[MCRunIntrkChk]                 = "StartInterlockCheck";
            Name[Sp1Rs232]                      = "Spindle1 InterfaceCheck";
            Name[Sp2Rs232]                      = "Spindle2 InterfaceCheck";
            Name[Sp1COM]                        = "Spindle1 ComPortCheck";
            Name[Sp2COM]                        = "Spindle2 ComPrtCheck";
            Name[UseBladeAutoDown]              = "BladeAutoDownFlog";
            Name[AlignReview]                   = "ManualAlign";
            Name[BladeChangeView]               = "BladeChangeView";
            Name[ManualUseSelectCh]             = "ManualUseSelectChanel";
            Name[Manual1DStop]                  = "1D Stop";
            Name[Manual1DFirst]                 = "1D FirstStart";
            Name[Manual1DClose]                 = "1D Close";
            Name[Manual1DRunning]               = "1D Runing";
            Name[FRMManualReView]               = "StageChuckAverageFlog";
            Name[Sp1Send]                       = "Spindle1 SendMessage";
            Name[Sp2Send]                       = "Spindle2 SendMessage";
            Name[OneCycleRun]                   = "OneCycleRun";
            Name[PMMode]                        = "PM Mode";
            Name[ToStop]                        = "TO Stop";
            Name[TempRs232]                     = "TempMetterInterface";
            Name[PowerRs232]                    = "PowerMetterInterface";
            Name[ZUp]                           = "Z UP";
            Name[ChkMesFirstAutoRun]            = "CheckMES_FirstAutoRun";
            Name[MesSendFirstAutoRun]           = "MESSend_FirstAutoRun";
            Name[MesSendLotend]                 = "MESSend_LotEnd";
            Name[MesWaitLotend]                 = "MESSend_WaitLotEnd";
            Name[EESLotValidation]              = "EES_LotValidation";
            Name[EESTrackin]                    = "EES TrackIn";
            Name[EESFirstErr]                   = "EES ErrorReport";
            Name[BladeBuzzerReset]              = "BladeBuzzerReset";
            Name[halconlicense]                 = "HalconLicense";
            Name[LotStart]                      = "LotStart";
            Name[Sp1_NonSensing]                = "Sp1NonSensing";
            Name[Sp2_NonSensing]                = "Sp2NonSensing";
            Name[GemStopView]                   = "LossReportViewer";
            Name[ASCReading]                    = "ACSInterface";
            Name[ASCTestRecipeChange]           = "ACSRecipeChangeFlog";
            Name[LossInterface]                 = "ACSLossReport";
            Name[RemoteControl]                 = "RemoteControl";
            Name[MCError]                       = "MachineErrorState";
            Name[EQ_NotWork]                    = "EQ CheckWork";

            //------------------------------------- 비트메모리 100 ~ [사용자 영역]
            Name[LDStackerMask]                 = "LDStacker_Mask";
            Name[LDStackerSupply]               = "LDStacker_Supply";
            Name[ULDStackerEmpty]               = "ULDStacker_Empty";
            Name[ULDStackerSupply]              = "ULDStacker_Supply";
            Name[CleannerStageClean]            = "StageClanning";
            Name[CleanStageInReq]               = "CleanStageInReq";
            Name[CleanStageMask]                = "CleanStageMASK";
            Name[CleanStageExhust]              = "CleanStageExhust";
            Name[CleanWork]                     = "CleanWork";
            Name[CleanWorkErr]                  = "Clean Working Error";
            Name[LDPkrLoading]                  = "LDPickerLoading";
            Name[ULDPkrUnloding]                = "ULDPickerUnloding";
            Name[LDPkrMask]                     = "LDPkrMask";
            Name[ULDPkrMask]                    = "ULDPkrMask";
            Name[Stage1SheetInReq]              = "Stage1_SheetInReq";
            Name[Stage1SheetOutReq]             = "Stage1_SheetOutReq";
            Name[Stage2SheetInReq]              = "Stage2_SheetInReq";
            Name[Stage2SheetOutReq]             = "Stage2_SheetOutReq";
            Name[Stage1Mask]                    = "Stage1Mask";
            Name[Stage2Mask]                    = "Stage2Mask";
            Name[Stage1MappingRun]              = "Stage1_MappingRun";
            Name[Stage2MappingRun]              = "Stage2_MappingRun";
            Name[Sp1NonContactRun]              = "SP1_NonContactRun";
            Name[Sp2NonContactRun]              = "SP2_NonContactRun";
            Name[Sp1ChuckContactRun]            = "SP1_ChuckContactRun";
            Name[Sp2ChuckContactRun]            = "SP2_ChuckContactRun";
            Name[ContactState]                  = "ContactState";
            Name[St1DicingRunning]              = "Stage1_DicingRunning";
            Name[St2DicingRunning]              = "Stage2_DicingRunning";
            Name[St1DicingStart]                = "Statge1_DicingStart";
            Name[St2DicingStart]                = "Statge2_DicingStart";
            Name[ChkSpindleRecovery]            = "Check Spindle Recovery";
            Name[MappingReCheckFlog]            = "MappingAlignReCheck";
            Name[St1DicingCycleRun]             = "Stage1DicingCycleRun";
            Name[St2DicingCycleRun]             = "Stage2DicingCycleRun";
            Name[St1Dicing]                     = "Stage1_Dicing";
            Name[St2Dicing]                     = "Stage2_Dicing";
            Name[HairlineSuccess]               = "HairlineSuccess";
            Name[St1JobReset]                   = "ST1_JobReset";
            Name[St2JobReset]                   = "ST2_JobReset";
            Name[St1DirectSpindleUp]            = "ST1DirectSpindleUp";
            Name[St2DirectSpindleUp]            = "ST2DirectSpindleUp";
            Name[CutStopSp1Cam]                 = "SawingStopSp1Cam";
            Name[CutStopSp2Cam]                 = "SawingStopSp2Cam";
            Name[LDStackerDicingWait]           = "LDStackerDicingWait";
            Name[MappingCam]                    = "MappingCamera";
            Name[St1ChuckCenterAutoCheck]       = "St1ChuckCenterAutoCheck";
            Name[St2ChuckCenterAutoCheck]       = "St2ChuckCenterAutoCheck";
            Name[FirstAutoRun]                  = "FirstAutoRun";
            Name[LDStackerNoProduct]            = "LDStacker_NoProduct";
            Name[ManualCleanStop]               = "ManualCleanStop";
            Name[CleanerTableCleaning]          = "CleanerTableCleaning";
            Name[MappingLCam]                   = "MappingLowCam";
            Name[FreeAlignLive]                 = "FreeAlignLive";
            Name[St1ChuckCenterWater]           = "St1ChuckCenterWater";
            Name[St2ChuckCenterWater]           = "St2ChuckCenterWater";
            Name[ManaulVisionAlign]             = "ManaulVisionAlign";
            Name[St2FirstAutoRun]               = "FirstAutoRunStage2";
            Name[MappingWait]                   = "MappingWait";
            Name[St1MappingWait]                = "MappingWait_Stage1";
            Name[St2MappingWait]                = "MappingWait_Stage2";

            Name[Sp1DressCutContact]            = "DressCutContact_SP1";
            Name[Sp2DressCutContact]            = "DressCutContact_SP2";
            Name[ChipSizeInspectionStop]        = "ChipSizeInspectionStop";
            Name[LDPkrLoadingSt1]               = "LDPkLoadingStage1";
            Name[LDPkrLoadingSt2]               = "LDPkLoadingStage2";
            Name[ULDPkrUnlodingSt1]             = "ULDPkUnloadingStage1";
            Name[ULDPkrUnlodingSt2]             = "ULDPkUnloadingStage2";
            Name[St1ChuckClean]                 = "St1ChuckClean";
            Name[St2ChuckClean]                 = "St2ChuckClean";
            Name[SampleInspectionView]          = "SampleInspectionView";

            Name[FirstWaterCheck]               = "FirstWaterCheck";
            Name[AutoChuckCheck]                = "AutoChuckCheck";
            Name[Sp1CamShutterOpen]             = "Sp1CamShutterOpen";
            Name[Sp2CamShutterOpen]             = "Sp2CamShutterOpen";
            Name[St1ChkOverCutting]             = "ChkOverCuttingStage1";
            Name[St2ChkOverCutting]             = "ChkOverCuttingStage2";
            Name[ChanelContackMode]             = "ChanelContackMode";
            Name[St1OneTimeChangeVacValue]      = "Stage1_OneTimeChangeVacValue";
            Name[St2OneTimeChangeVacValue]      = "Stage2_OneTimeChangeVacValue";
            Name[StageVacValueReView]           = "StageVacValueReView";
            Name[St1RunWarpage]                 = "RunWarpageStage1";
            Name[St2RunWarpage]                 = "RunWarpageStage2";

            Name[OneClick]                      = "OneClick";
            Name[MasterJog]                     = "MasterJog";
            Name[ChkSt1_Sp1CamHirLine]          = "ChkSt1_Sp1CamHirLine"; //헤어라인 check (true = check함 / fase = check 해야 함)
            Name[ChkSt1_Sp2CamHirLine]          = "ChkSt1_Sp2CamHirLine";
            Name[ChkSt2_Sp1CamHirLine]          = "ChkSt2_Sp1CamHirLine";
            Name[ChkSt2_Sp2CamHirLine]          = "ChkSt2_Sp2CamHirLine";
            Name[DisSampleInspection]           = "DisSampleInspection";
            Name[DisAutoComplate]               = "DisAutoComplate";
            Name[DisWarnning]                   = "DisWarnning";
            Name[DisBladeLife]                  = "DisBladeLife";
            Name[JogMove]                       = "JogMoveFlog";
            Name[WaitSampleInspectionDoorOpen]  = "WaitSampleInspectionDoorOpen";
            Name[SampleInspectionDoorOpen]      = "SampleInspectionDoorOpen";
            Name[OptionPatternMatchNotRepeat]   = "OptionPatternMAtchNotRepeat";
            Name[ViewFrmSampleInspection]       = "ViewFrmSampleInspection";
            Name[DualSp1Skip]                   = "DualSp1Skip";
            Name[DualSp2Skip]                   = "DualSp2Skip";
            Name[ReCheckMappingAlign]           = "ReCheckMappingAlign";
            Name[SpindleHairLineVew]            = "SpindleHairlineView";
            Name[ChuckNonContectInterlock]      = "ChuckNonContactInterlock";
            Name[LossReportCleaning]            = "LossReportFrmClose";
            Name[DisLoadingStop]                = "DisLoadingStop";
            Name[DisLoaderStackerStop]          = "DisLDStackerStop";
            Name[DisLoaderStackerSupply]        = "DisLDStackerSupply";
            Name[BitSleepMode]                  = "SleepModeFlog";
            Name[BeforeNonCoverOpen_AirOn]      = "BeforeNonContactOpenAirOn";
        } //비트 메모리 이름 MMI용도 나만 알고 있으면됨.

        public static void Ini()
        {
            for (int i = 100; i < DATA_.Memory; i++)
            {
                Is[i] = false;
            }
        } //BIT 메모리중 시퀀스에 관련된 부분 CLEAR 

        public static bool Check(int nBit, bool bFlog = true, int th = -1) {
            if (Is[nBit] == bFlog) {
                Is[nBit] = !bFlog;
                string sState = !bFlog ? "On" : "Off";
                LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "BIT" + nBit.ToString() + " " + Name[nBit] + " = " + Is[nBit].ToString() + " [" + eMCStatus.ToString() + "]", sState);
                return true;
            }
            return false;
        }

        public static void Set(int iThread, int nBit1, int nBit2, bool bState1, bool bState2, string comment, bool CheckManaulRun = true) {
            if (bMF && CheckManaulRun) return;
            bool notLog1 = Is[nBit1] == bState1 ? true : false;
            bool notLog2 = Is[nBit2] == bState2 ? true : false;
            Is[nBit1] = bState1;
            Is[nBit2] = bState2;

            string sState = bState1 ? "On" : "Off";
            if (!notLog1) LogWR_.SaveMarsLog(iThread, eLogTYPE.EVT, comment + " (BIT" + nBit1.ToString() + " " + Name[nBit1] + " = " + Is[nBit1].ToString() + ")", sState);
            sState = bState2 ? "On" : "Off";
            if (!notLog2) LogWR_.SaveMarsLog(iThread, eLogTYPE.EVT, comment + " (BIT" + nBit2.ToString() + " " + Name[nBit2] + " = " + Is[nBit2].ToString() + ")", sState);
        }
        public static void Set(int iThread, int nBit, bool bState, string comment, bool CheckManualRun = true) {
            if (bMF && CheckManualRun) return;
            bool notLog = Is[nBit] == bState ? true : false;
            Is[nBit] = bState;
            if (!notLog) {
                string sState = bState ? "On" : "Off";
                LogWR_.SaveMarsLog(iThread, eLogTYPE.EVT, comment + " (BIT" + nBit.ToString() + " " + Name[nBit] + " = " + Is[nBit].ToString() + ")", sState);
            }
        }
        
        public static void Set(int th, int index, bool state) {
            bool notLog = Is[index] == state ? true : false;
            Is[index] = state;
            if (!notLog) {
                string sState = state ? "On" : "Off";
                LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "BIT" + index.ToString() + " " + Name[index] + " = " + Is[index].ToString() + " [" + eMCStatus.ToString() + "]", sState);
            }
        }
        public static void Set(int th, int index1, bool state1, int index2, bool state2) {
            bool notLog1 = Is[index1] == state1 ? true : false;
            bool notLog2 = Is[index2] == state2 ? true : false;

            Is[index1] = state1;
            Is[index2] = state2;
            string sState = state1 ? "On" : "Off";
            if (!notLog1) LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "BIT" + index1.ToString() + " " + Name[index1] + " = " + Is[index1].ToString() + " [" + eMCStatus.ToString() + "]", sState);

            sState = state2 ? "On" : "Off";
            if (!notLog2) LogWR_.SaveMarsLog(th, eLogTYPE.EVT, "BIT" + index2.ToString() + " " + Name[index2] + " = " + Is[index2].ToString() + " [" + eMCStatus.ToString() + "]", sState);
        }
    }
}