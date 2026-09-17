using System;

namespace Object
{

    public enum MonitorItem {
        MachineNo = 0,
        LoaderPicker,
        Stage1_Mapping,
        Stage2_Mapping,
        Stage1_Saw,
        Stage2_Saw,
        Ch1,
        Ch2,
        UnloaderPicker,
        CleanerTable,
        Blow1, //blow1 air 값.
        Blow2,
        SpindleAir,
        Work1_Vacuum, //작업테이블1 진공
        Work2_Vacuum,
        PickerVacuum,
        Spindle1_CoolingWaterLevel,
        Spindle2_CoolingWaterLevel,
        BladeThickness, // 소재 두께
        SP1_BladeThickness,
        SP2_BladeThickness,
        LFeedSpeed, //ch1 가공 스피드
        WFeedSpeed,
        LBladeRotationalSpeed,  // 이거모야?
        WBladeRotationalSpeed,
        Spindle1_Rpm,
        Spindle2_Rpm,
        Spindle1_BladeHeight,
        Spindle2_BladeHeight,
        CleanerTableVacuum,
        Stage1Spindle1_ZOffset,
        Stage1Spindle2_ZOffset,
        Stage2Spindle1_ZOffset,
        Stage2Spindle2_ZOffset,
        Spindle1_ManualBladeDown_ea,
        Spindle1_ManualBladeDown_um,
        Spindle2_ManualBladeDown_ea,
        Spindle2_ManualBladeDown_um,
        Spindle1_ManualBladeDown_ea_Ch2,
        Spindle1_ManualBladeDown_um_Ch2,
        Spindle2_ManualBladeDown_ea_Ch2,
        Spindle2_ManualBladeDown_um_Ch2,

        Stage1_IndexOffset,
        Stage1_YOffset,
        Stage2_IndexOffset,
        Stage2_YOffset,
        Stage1_IndexOffset_Ch2,
        Stage1_YOffset_Ch2,
        Stage2_IndexOffset_Ch2,
        Stage2_YOffset_Ch2,

        BarInfomation,

        Spindle1_HairlineValue,
        Spindle2_HairlineValue,
        Spindle1_NCS_Measurement_Value,
        Spindle2_NCS_Measurement_Value,

        CH1_SelectSpindle,
        CH2_SelectSpindle,
        UseStage,
    }

    public enum eProduct
    {
        SmallBar = 0,   //9-NINE BAR 
        LargeBar = 1,   //QUAD BAR
    }
    public enum eDetail
    {
        BladeNonContact = 0,
        BladeChuckContact = 1,

        Stage1 = 2,
        Stage2 = 3,

        Machine = 4,
    }
    public enum eTact
    {
        Spinner = 0,
        CleanerTable = 1,
    }

    public enum ePara
    {
        Com = 0,
        Recipe = 1
    }

    public enum eJogMode
    {
        Pitch = 0,
        Jog = 1
    }

    public enum eStatus
    {
        None = 10,
        Empty = 0, //없음.
        Mark = 1, //GOOD.
        NG = 2, //NG (사이즈 불량)
        Fail = 3, //불량 (X MARK)
        X_Mark = 3,//불량 (X MARK)

        PicFail = 4, //픽업 실패
        Working = 5, //작업 중
        Worked = 6, //작업 완료
        First = 7, //INSPECTION 검사 유닛 
        Second = 8, //INSPECTION 검사 유닛
    }

    public enum eContackMode
    {
        CuttingBefore = 0, //컷팅 전에 실행
        CuttingAfter = 1, //컷팅 완료 후 실행(해당 채널 작업 완료하고..)
        Use = 2, //조건되면 바로 실행(현재 컷팅 중이 라인만 하고)
        Chanual = 3, //채널 컷팅 완료 후 실행   
        NotUse = 4
    }

    public enum eMeasureOption
    {
        Measure = 0,
        Manual = 1 // 레스피에 있는 필름 + 소재 두께로 가공!
    }

    public enum eDicingMode
    {
        Dual = 0, // 스테이지 다이싱 spindle 두개로 작업
        Single = 1 // 스테이지 다이싱 spindle 한개로 작업 
    }

    public enum eCuttingMode
    {
        Z1 = 0,
        Z2 = 1,
        Dual = 2,
    } // 다이싱 컷팅 모드

    public enum eSpindle
    {
        Sp1 = 0,
        Sp2 = 1
    }
    public enum eINVERTER
    {
        SP1 = 0,
        SP2 = 1
    }

    public enum eBladeState
    {
        New = 0,
        Use = 1
    } // 블레이드 상태 교환하거나 RECIPE 변경시 무조건 NEW로 변경 (NEW이면 설비 가공

    public enum eSpinner
    {
        Not = 0,
        Wash = 1,
        Dry = 2,
        Tunr = 3,
        Rinse = 4
    } // 세척 모드

    public enum eTable
    {
        Stage1 = 0,
        Stage2 = 1,
        All = 2
    }
    public enum ePk {
        LD = 0,
        ULD = 1,
    }

    public enum eChkInterlock
    {
        Full = 0,
        Auto = 1,
        Initial = 2,
        Manual = 3,
        Not
    }

    public enum eWarpage
    {
        Point = 0, //9포인트 평균
        Line = 1   //라인  보간 제어
    }
    public enum eWarpageOption
    {
        Inter = 0, //보간제어 컷팅
        Aver = 1 // 평균값 컷팅
    }

    public enum eSpCam
    { //0USE/1FIRST/2ALL
        Use = 0,
        First = 1,
        All = 2
    }

    public enum eCutTurn
    {
        Fwd = 0, //정방향
        Bwd = 1 //역방향
    }

    public enum eChuckClean
    {
        Before = 0,
        After = 1,
        Manaul = 2
    }

    public enum eUSE : int
    {
        NotUse = 0,
        Use = 1,

        Skip = 1,

        Sawing = 0,
        Always = 1,

        Error = 0, 
        Warning = 1,
    }

    public enum eSpindleCresh
    {
        A = 0,
        B = 1
    }

    public enum eShift
    {
        Nut = 1,
        Two,
        Three
    }

    public enum eSawingDir
    {
        Down = 0,   //ui - up??
        Up = 1,     //ui - down??
        Repeat = 2
    }

    public enum eContact
    {
        Sp1 = 0,
        Sp2 = 1,
        All = 2
    }
    public enum eSelectContact
    {
        Non = 1,
        Chuck = 0
    }

    public enum eKeyboardLevel
    {
        LogIn = 0,
        Manager = 1,
        Loginregister = 2,
        DeviceName = 3,
        GroupName = 4
    }
    public enum eLoginRegisterLevel
    {
        NewID = 0,
        NewPassword = 1,
        NewName = 2,

        ChangeID = 3,
        ChangePassword = 4,
        ChangeNewPassward = 5,

        Dell_ID = 6
    }

    public enum eRPM
    {
        Standard = 0,
        Dicing = 1
    }

    #region "MACHINE ENUM"
    public enum eLanguage
    {
        Korea = 0,
        English = 1
    }

    [Flags]
    public enum eWarResult
    {
        Yes = 0,
        No = 1,
        Ok = 2
    }

    /// <summary>
    /// 장비 상태
    /// NONE        = 최초 상태
    /// WAITRUN     = 초기화 끝나고 런-대기 상태
    /// DRY         = 드라이-런 상태
    /// AUTO        = 런 상태
    /// USERSTOP    = 사용자가 STOP SW' 눌려서 정지 상태
    /// ERRSTOP     = 오토런 중 에러 발생 후 정지 상태
    /// EMSSTOP     = 비상 정지 눌려서 정지 상태
    /// READYSTOP   = 파워 공급 스위치를 누르면 발생되는 상태
    /// INITIAL     = 장비 초기화 진행 중인 상태
    /// </summary>
    [Flags]
    public enum eMachineStatus
    {
        NONE = 0,
        WAITRUN,
        DRY,
        AUTO,
        USERSTOP,
        ERRSTOP,
        EMSSTOP,
        READYSTOP,
        INITIAL
    }

    /// <summary>
    /// 로그인 레벨 상태
    /// Null    = null 상태
    /// OP      = 오퍼레이터 상태
    /// ENG     = 엔지니어 상태 (관리자)
    /// ADMIN   = 마스트 (메인급 관리자)
    /// SOFT    = 개발자
    /// </summary>
    [Flags]
    public enum eLogLevel
    {
        Null = -99,
        OP = 0,
        ENG,
        ADMIN,
        SOFT
    }

    /// <summary>
    /// 메인 스위치 눌린 상태
    /// Null    = null 상태
    /// LOGIN   = 로그인 스위치 눌린 상태
    /// AUTO = 오토창 스위치 눌린 상태
    /// MOTION = 모터 파라메타 티칭 스위치 눌린 상태
    /// VISION = 비전 파라메타 티칭 스위치 눌린 상태
    /// DEVICE = 레스피 변경 스위치 눌린 상태
    /// MANUALRUN = 메뉴얼-런 스위치 눌린 상태
    /// LOGVIEW = 로그 뷰어 스위치 눌린 상태
    /// IOVIEW = IO 뷰어 스위치 눌린 상태
    /// SETTING = 셋팅 파라메타 스위치 눌린 상태
    /// CALBRATION = 켈리브레이션 스위치 눌린 상태
    /// MAP - 맵핑 눌린 상태
    /// OPTION = 옵션 스위치 눌린 상태
    /// </summary>
    [Flags]
    public enum eMainLevel
    {
        Null = -99,

        LOGIN = 0,
        AUTO,
        MOTION,
        VISION,
        DEVICE,
        MANUALRUN,
        LOGVIEW,
        IOVIEW,
        SETTING,
        CALIBRATION,
        MAP,
        TENKEY,
        OPTION,

        OPERATOR
    }

    /// <summary>
    /// 위치 편차 상태 확인.
    /// </summary>
    [Flags]
    public enum eCOMP
    {
        Same = 0,
        Plus,
        Minus,
        NotHome
    }

    /// <summary>
    /// 함수 리터 값.
    /// </summary>
    [Flags]
    public enum eRTN
    {
        Fail = 0,                   // 구동 실패
        Sucess,                     // 구동 성공
        Busy,                       // 구동 중
        Null,                       // 결과 없음
        EMS,                        // 인터록 발생
        PushStop,                   // STOP 정지
        ErrStop,                    // 에러 정지 

        DoorOpen = 10,              // 도어 열림
        PlusLimit,                  // 플러스 리미트 감지
        MinusLimit,                 // 마이너스 리미트 감지
        Lose,                       // 유실됨
        NotMove,                    // 이송 할 수 없음.
        JobCancel,                  // 작업 취소

        TimeOver = 30,              // 시간 초과
        Exception,                  // 예외발생 종료

        NotDataFile = 50,           // FILE 없음.
        ResponseOverTime,           // 응답시간 오버
        WrittingFail,               // 결과 쓰기 실패
        ReadingDataFail,            // 검사 결과 값 오류
        IndexFail,                  // 결과 인덱스 오버됨
        NGOverCnt,                  // INSPECTION NG OVER COUNT
        ThreadNotMatch,             // 스레드 번호 불일치 (잘못된 함수 호출)

        NotModule = 100,            // IO 모듈 번호 없음.
        MotionLib_Fail,             // 모션 라이브러리 리턴값 실패
        ErrOutModule,               // OUTPUT 모듈 통신 에러.
        ErrInMoudle,                // INTPUT 모듈 통신 에러.

        Vanish,                     // 사라짐
        OverCut,                    // 과절단 확인 알람
        StageContactCntOver,        // 테이블 척 콘텍 카운터 오버됨
        Breaking,                   // 단선 알람
        CarbonBrushAlarm,           // 카본 브러쉬 알람
        BladeStateFail              // 블레이드 상태 NEW라 FAIL
    }

    public enum eLogTYPE
    {
        PRS = 0,    //[PROCESS ] EVENT RECORD ABOUT PROCESS PROGRESS : PROCESS STANT/END
        TRN = 1,    //[TRANSFER] TRANSPORTATION OF PRODUCTS OR MATERIALS AMONG PROCESSES : MOTION
        FNC = 2,    //[FUNCTION] MINIMUM UNIT OF EQUIPMENT MOTIONS : FWD/BWD, UP/DOWN, ON/OFF, PUSH/PULL, BARCODE, etc,,
        EVT = 3,    //[EVENT   ] SIMPLE SET VALUE THAT DOENS NOT HAVE START/END : TEMPERATURE SET, PID, SET etc
        ALM = 4,    //[ALARM   ] LOG OF ALARM THAT RINGS 

        WAR = 5,    //[WARNING ] WARNING MEESSAGE
    }
    #endregion "MACHINE ENUM"

    #region "VISION ENUM"
    public enum eCAM
    {
        Mapping = 0, Spindle1 = 1, Spindle2 = 2, PreAlign = 3, MappingLow = 4 //저배울 카메라 (Option cam 7200 -> 저배율 카메라 추가!)
    }

    public enum e1DState {
        MappingStage1 = 0,    // 맵핑 카메라 테이블1 1D 보정
        MappingStage2 = 1,    // 맵핑 카메라 테이블2 1D 보정
        Spindle1Stage1 = 2,    // 스핀들1 테이블1 1D 보정
        Spindle1Stage2 = 3,    // 스핀들1 테이블2 1D 보정
        Spindle2Stage1 = 4,    // 스핀들2 테이블1 1D 보정
        Spindle2Stage2 = 5,    // 스핀들2 테이블1 1D 보정
    }// 1D 보정 시 기준 테이블 

    public enum VisionResult
    {
        OK = 0, NG = 1
    }

    public enum DisplayButton
    {
        JogH_U = 1, JogL_U, JogT_U, JogH_D, JogL_D, JogT_D,
        JogH_L = 7, JogL_L, JogT_L, JogH_R, JogL_R, JogT_R,
        CutLIne_D = 13, CutLIne_M, Chuck_D, HairLine_D, Teach_D,
        CutLine_Up = 18, CutLine_Down
    }

    public enum eLightType
    {
        D = 0,  //다솔 조명
        T = 1   //테그닉스 조명
    }

    //MappingL_C = 1, MappingL_S = 0, Mapping_C = 3, Mapping_S = 2,
    //MappingKerfL1 = 14, MappingKerf1 = 16, MappingKerfL2 = 15, MappingCamKerf2 = 17,
    //Spindle1_C = 5, Spindle1_S = 4, Spindle2_C = 7, Spindle2_S = 6,
    //PreAlign1 = 12, PreAlign2 = 13,
    public enum eCamLight
    {
        MappingL_C = 9, MappingL_S = 10, Mapping_C = 6, Mapping_S = 7,
        MappingKerf1 = 2, MappingCamKerf2 = 4,
        Spindle1_C = 11, Spindle1_S = 5, Spindle2_C = 12, Spindle2_S = 3,
        PreAlign1 = 1, PreAlign2 = 8, PreAlign = 16, 
    } // 92호기 프리얼라인 조명 이상 1,8 0인데도 조명 값 나옴. 16번 임시 조치 !

    public enum eKERF
    {
        Min = 0,
        Max = 1,
        Mean = 2,
        MaxMean = 3,
        MinMean = 4
    }

    public enum eSelectLens
    {
        HighScale = 0, //고배율 1개만 사용
        LowScale = 1  //저배율 추가 2개 사용 (Option cam)
    }

    public enum eFindMode
    {
        NCC = 0, ShapeALL = 1, ShapeGray = 2, ShapeLong = 3, ShapeNew = 4, EdageFind = 5
    }

    public enum eOptionPreAlign
    {
        NCC = 0, EdageFind = 1
    }

    public enum eAlign
    {
        Skip = 0,
        All = 1,
        TopBtm = 2
    }

    public enum ePreAlign
    {
        First = 0,
        Second = 1
    }
    #endregion "VISION ENUM"
}