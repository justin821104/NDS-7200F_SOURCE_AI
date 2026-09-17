using freeLicence;
using HalconDotNet;
using LIB_.DEFINE;
using LIB_.SubFROMLib;
using Object;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;


public class SUBFRM_
{
    public static ErrorList gErrList = new ErrorList();
    public static ErrorPopUp gErrPopUp = new ErrorPopUp();
    public static InitialStatus gIni = new InitialStatus();
    public static InputBox gInputBox = new InputBox();
    public static IOCheck gIOCheck = new IOCheck();
    public static IOView gIO = new IOView();
    public static KEYBOARD gKeyboard = new KEYBOARD();
    public static LOG gLOG = new LOG();
    public static Login gLogin = new Login();
    public static LoginChangePassWord gLogChangePwd = new LoginChangePassWord();
    public static LoginRegister gLogInRegister = new LoginRegister();
    public static ManualRepeat gManualRepeat = new ManualRepeat();
    public static MessageBoxView gMSGBOX = new MessageBoxView();
    public static MonIO gMonIO = new MonIO();
    public static MonMotion gMonMT = new MonMotion();
    public static MTPosTeaching gMTPosTeching = new MTPosTeaching();
    public static MTPosTeachingData gMTPosTechingData = new MTPosTeachingData();
    public static MTSelect gMTSelect = new MTSelect();
    public static PM gPM = new PM();
    public static SleepMode gSM = new SleepMode();
    public static SoftLimitSetting gSoftLimit = new SoftLimitSetting();
    public static Splash gSplash = new Splash();
    public static TENKEY gTENKEY = new TENKEY();
    public static ThreadInfo gThreadInfo = new ThreadInfo();
    public static UserID gUserID = new UserID();
    public static UserReqister gUserReqister = new UserReqister();
    public static VENDER gVENDER = new VENDER();
}

public class DATA_
{
    public static mMATH cMATH = new mMATH();
    public static SPC_ cSPC = new SPC_();

    public static int iDay = DateTime.Now.Day;
    public static string MCVer = "20.1202";
    public static string MCName = string.Empty;

    public static string MCHalconVer = ""; // 12.0 / 20.0
    public static string MCNum = ""; // <-4 / 5-> 
    public static string MCIOVer = "AZIN"; // AZIN / T1 

    static public string strMasterID = "NEON"; //로그인 마스터 ID
    static public string strMasterPassWord = "N8740"; //로그인 마스터 PASSWORD
    public static string sDEVICE_ID = string.Empty;

    public static Class1 Dll_ = new Class1();
    public static string sPath = string.Empty;
    public static MOTION_INFO MTStatu;
    public static eShift IsSHIFT = eShift.Three;   // 교대근무 확인 변수 (1:교대 없음, 2:2교대(주/야간조), 3:3교대조)
    public static int START_HOUR = 6;    //시작조 첫 시간.

    public static int nEqpState = 2; // public enum value_equipment_state : int { run = 1, idle = 2 , stop = 3, down = 4 }

    public static int VacLowLimit           = 0;    // 작업테이블/클리너테이블 진공 확인 최소값 (작업 테이블)
    public static int StageVacCheckLimit    = 0;    // 테이블 척 진공 리미트 값!
    public static int SpinnerVacLimit       = 0;    // 스피너 테이블 진공 리미트 값!
    public static bool bStage1BarChekVac    = false; // 테이블1 소재 유무 확인 진공 비트 (t:유 / f:무)
    public static bool bStage2BarChekVac    = false; // 테이블2 소재 유무 확인 진공 비트 (t:유 / f:무)
    public static bool[] bStageBarChkVac    = { bStage1BarChekVac, bStage2BarChekVac };

    // 소재 사이즈 정보
    public static double StandardSmallBarW = 117; //모터: y축 방향 / 카메라: 상/하
    public static double StandardSmallBarH = 147; //모터: x축 방향 / 카메라: 좌/우
    public static double StandardLargeBarW = 193; //모터: y축 방향 / 카메라: 상/하
    public static double StandardLargeBarH = 232; //모터: x축 방향 / 카메라: 좌/우
    public static double SmallBarX; //W (Y축) -> y
    public static double SmallBarY; //H (X축) -> x
    public static double LargeBarX; //W (Y축)
    public static double LargeBarY; //H (X축)

    public static double Gradient   = 1.068; //Math.Round(1 / 0.936, 3);   // 기울기 값 (1mm = 0.365V)

    public static int SPLASH_PROGRESS = 0;
    public static string SPLASH_STATUS = string.Empty;

    public static string mTenkeyResult;                     // Tenkey 화면 동적생성으로 바꾸면서 Return 문자열 담을 전역변수
    public static string mKeyBoardResult;                   // Keyboard 화면 동적생성으로 바꾸면서 Return 문자열 전역변수.
    public static bool bTenkeyCencel = false;

    public static int MCLanguage;
    public static string safetymodepassword;                //안전모드 진행시 패스워드
    public static bool gExit;                               // 프로그램 유무
    public static string sJobName;                          // 현재 DEVICE 명
    public static string sGroupName;                        // 현재 GROUP 명
    public static string sLastDevice;                       // 현재 GROPU + DEVICE 명
    public static string sCurrJobName;                      // 현재 디바이스 경로
    public static string sCurrVisionName;                   // 현재 비전 경로
    public static string sCurrProcessName;                  // 현재 다이싱 공정 RECIPE 경로
    public static string sCurLotID;                         // 현재 LOT ID
    public static string[] RecipeList;                      // GROUP 안 레스피 리스트

    public static string RecipeMode;                        // RECIPE ID 기종 구분
    public static string RecipeThickness;                   // RECIPE ID 두께 정보

    public static bool AcsLotvalidation = false;    // lot validetion 요청 플러그
    public static bool EqpRecipeChangeError = false;
    public static bool SuccessRecipeChange = false;    // recipe 변경 성공 플러그

    //OP 스위치
    public static bool bPushStart = false;   // START S/W 눌림(기억)
    public static bool bPushStop = false;   // STOP S/W 눌림(기억)
    public static bool bPushInitial = false;   // INITIAL S/W 눌림(기억)
    public static bool bPushReset = false;   // RESET S/W 눌림(기억)
    public static bool bPushEms = false;   // 비상정지 S/W 눌림(기억)
    public static bool bPushStop_Rec = false;   // STOP S/W 눌림(기억) 0.5초 유지
    public static bool bBD = false;    // BOARD 유무 (T:무/F:유)
    public static bool bMOT = false;    // MOT 파일.
    public static bool bJobMiss = false;    // 잡파일 오픈 상태 확인 
    public static bool bDRYRUN = false;    // 드라이-런 플래그(ONLY-main)
    public static bool bNotSAW = false;    // 임의 테스트 saw 인터페이스 안하고 드라이-런 하려고
    public static bool bNotPLC = false;    // 임의 테스트 PLC 인터페이스 안하고 드라이-런 하려고
    public static bool bMF = false;    // 메뉴얼 실행 플러그
    public static bool bManualVisionImeage = false;    // 메뉴얼 비전 이미지 저장
    public static bool bWF = false;    // 경고 메세지 플러그
    public static bool bMAINT = false;    // 메인트 설정 플러그
    public static bool bDoorOpen = false;    // 도어 열림 상태 확인 플러그
    public static bool bDoorLock = false;    // 도어락 ON 상태 확인 플러그 
    public static bool bAutoBackUp = false;    // RECIPE 변경시 백업 확인 플러그
    public static bool bOnERROR = false;    // 에러발생 플래그
    public static bool bOnWARNING = false;    // 워닝 플래그
    public static bool bErrNotSave = false;    // 메뉴얼 동작 중 발생한 에러 로그 기록 안함.
    public static bool bAllHomeComplete = false;    // 전체 홈 동작 실행
    public static bool bInitialComplete = false;    // 초기화 완료됨
    public static bool bEndInitial = false;    // 초기화 완료 메세지 뷰어
    public static bool bViewConfirm = false;    // 워닝 메세지 VIEW
    public static bool bViewInitialStatus = false;    // 초기화 상태 VIEW
    public static bool bBzSTOP = false;    // 부져 OFF 비트
    public static bool bWaitProduct = false;    // 제품대기 5분 지났을 경우
    public static bool bOVER_5MINUTE = false;    // 에러 발생수 4분 지났을 경우
    public static bool bSTART_INTRK_CHK = false;    // 자동 운전시 인터록 확인 
    public static bool bMANUAL_REPEAT = false;    // 메뉴얼 반복 동작 플러그 
    public static bool bLotEnd = false;    // LOT-END 플러그
    public static bool bLotEndProcess = false;    // LOT-END 처리 플러그
    public static bool bDressingMode = false;    // DRESSING MODE 플러그
    public static bool bKerfImage = false;    // 노트북 커프 이미지 view
    public static bool bHirLineCheck_SP1 = false;    // 헤어라인 스핀들 1 확인 (TRUE = 확인 필요 / FALSE = 확인 필요 없음)
    public static bool bHirLineCheck_SP2 = false;    // 헤어라인 스핀들 2 확인 (TRUE = 확인 필요 / FALSE = 확인 필요 없음)

    // 디버깅 중 로그 확인 용도
    public static bool DebugChuctNon = false;
    public static bool DebugLDStacker = false;
    public static bool DebugDicing = false;

    public static bool monitoring_2sec = false;
    public static bool monitoring_5sec = false;


    public static int InfoMappingLens = 0;    // 맴핑 카메라 렌즈 정보 (HighScale:0 [저배율 카메라 1개만 사용] / LowHighScale:1 [])
    public static int InfoMappingCamLight = 0;    // 맵핑 카메라 조명 (다솔:0 / 테크닉스:1)
    public static int InfoSpindleCamCenterLight = 0;    // 스핀들 카메라 센터 조명 사용 유무 (0:미사용 / 1: 사용)
    public static int InfoStageThEncoder = 0;    // 테이블 TH축 엔코더 유무 (0:요고가와 DD 앤코더 피드팩 안됨 / 1:야스카와 DD 앤코더 피트팩 받음)
    public static int InfoTempAndPowerMetter = 0;    // 설비 온도계 및 전력계 통신 모듈 유무 (0:없음 / 1:있음)
    public static int InfoSpindleCreshContact = 0;    // 설비 스핀들 Y축 출돌방지 접점 (0:A접점 / 1:B접점)
    public static int InfoKerfMaesure = 0;    // KERF 측정 사용 설비 확인 (0:미사용/1:사용)
    public static int InfoRecipeHairline = 0;    // 레스피 변경 시 헤어라인 셋팅 모드 (0:파라메타 셋팅 / 1:항시 사용)
    public static int InfoMappingCamShutter = 0;    // 맵핑 카메라 셔터 유무 (0:없음, 1:있음)
    public static int InfoCam = 0;    // 카메라 정보 (0:imi, 1:sentech)
    public static int InfoSafetyMode = 0;    // SAFETY MODE SWITCH 사용 유무 (0:미사용/1:사용)
    public static int InfoPowerMeter = 0;    // 전력계 (0:기존 / 1:이더켓)
    public static int InfoWaterCase = 0;    // 워터 케이스 (0:미사용 / 1:사용)
    public static int InfoAirCurtain = 0;    // 테이블 에어 커튼 (0;미설치 / 1:설치)
    public static int InfoSpinnerSuction = 0;    // SPINNER SUCTION (0:미설치 / 1:설치)

    public static int[] StandardCleaningCnt = new int[6];

    public static long lCPUSpeed = 0;    // 
    public static long lTimeInitialStartTime = 0;    //

    public static bool mAIR_SKIP;                           //장비 에어 상태 확인 스킵
    public static bool mTRIP_SKIP;                          // CP 트립 상태 확인 스킵
    public static bool mDOOR_SKIP;                          // 도어 스킵.
    public static bool mDOOR_OPEN;                          // 현재 도어 상태.
    public static bool mDOOR_LOCK;                          // 도어 락 상태.
    public static bool mAREA_SKIP;                          // 에어리어 스킵
    public static bool mLEAK_SKIP;                          // 누수 에러 스킵
    public static bool mTeachChanged;                       // n축의 티칭값이 변경 상태
    public static int mCurTeachMotor;                       // 현재 선택된 모터 번호.
    public static bool mNotTeachSave;                       // 파라메타 로그 저장 사용 유무. 

    public static string sSystemMessage = string.Empty; // 시스템 메세지
    public static string sLOG = string.Empty; // 로그
    public static string sINIT = string.Empty; // 초기화 메세지

    public static double dRunRate; // 런-가동율 버퍼

    public static eMachineStatus eMCStatus = eMachineStatus.NONE;  //장비 상태
    public static eLogLevel eLoginLevel = eLogLevel.Null;       //로그인 레벨 상태
    public static eLogLevel eLoginLevelBuffer = eLogLevel.Null;       //로그인 레벨 버퍼
    public static eMainLevel eLevelMainSw = eMainLevel.Null;      //메인 스위치 눌린 상태
    public static eMainLevel eOldLevelMainSw = eMainLevel.Null;      //앞전 메인 스위치 눌린 상태

    static public eKeyboardLevel LevelKeyboard = eKeyboardLevel.LogIn; //KEYBOARD LEVEL (로그인 스위치/RECIPE NAME)
    static public int LoginRegister_Label = 0; //작업 관리자 라벨 클릭 상태

    public static stPassword stPassWord;                    //로그인 패스워드
    public static stLOGInfo mLOG;                           // 통합 로그
    public static stInfoMANUAL iMANUAL;                     // 메뉴얼 실행 정보

    public static stSPC oSPC, dateSPC;
    public static stSPC viewSPC;

    public static Label lbDumy = new Label();
    public static Button btDumy = new Button();

    public static stTackTime TactTime;

    public static string CuttingZOffsetSavePassword = "";

    public static void IniOnlyCheckArray()
    {
        if (CDI.DOOR != null) Array.Resize(ref CDI.arrDoor, CDI.DOOR.Length);
        if (CDO.DOOR != null) Array.Resize(ref CDO.arrDoor, CDO.DOOR.Length);
        if (CDI.SpindleDoor != null) Array.Resize(ref CDI.arrSpindleDoor, CDI.SpindleDoor.Length);
        if (CDO.SpindleDoor != null) Array.Resize(ref CDO.arrSpindleDoor, CDO.SpindleDoor.Length);
        if (CDI.AEAR != null) Array.Resize(ref CDI.arrAearSENSOR, CDI.AEAR.Length);
        if (CDI.EMO != null) Array.Resize(ref CDI.arrEMO, CDI.EMO.Length);
        if (CDI.MC != null) Array.Resize(ref CDI.arrMC, CDI.MC.Length);
        if (CDI.TRIP != null) Array.Resize(ref CDI.arrTRIP, CDI.TRIP.Length);
        if (CDI.AIR != null) Array.Resize(ref CDI.arrAIR, CDI.AIR.Length);
        if (CAI.MaxAir != null) Array.Resize(ref CAI.arrMaxAIR, CAI.MaxAir.Length);
        if (CDI.Leak != null) Array.Resize(ref CDI.arrLeak, CDI.Leak.Length);
    }

    public const int Memory = 300;  // 메모리 버퍼 개수.
    public static void IniMemory()
    {
        for (int i = 0; i < Memory; i++)
        {
            CStr.Is[i] = string.Empty;
            CInt.Is[i] = 0;
            CDbl.Is[i] = 0;
            CBit.Is[i] = false;
        }
    }

    public static string USER_ID = string.Empty;
    public static string USER_NAME = string.Empty;
    public static int IndexUserID = 0;
    public static sUSER_INFO[] USER = new sUSER_INFO[100];
    public static void ClearUser()
    {
        for (int i = 0; i < USER.Length; i++)
        {
            USER[i].ID = "";
            USER[i].Name = "";
            USER[i].Password = "";
        }
    }

    #region "배열"
    //스레드 관련
    public const int THREAD = 22;   // 스레드 개수 = 21
    public static string[] ThreadName = new string[THREAD];
    public static Thread[] mcTH = new Thread[THREAD + 1];
    public static bool[] UseThread = new bool[THREAD + 1];
    public static stThreadInfo[] LogThread = new stThreadInfo[THREAD + 1];
    public static short[] mSTEP = new short[THREAD + 1];
    public static double[] mT = new double[THREAD + 1];
    public static Stopwatch[] tSeqTack = new Stopwatch[THREAD];
    public static int[] thSeqThrad;
    public static int[] thNotSeqThread;
    public static void IniThreadLog()
    {
        for (int i = 0; i < THREAD; i++)
        {
            LogThread[i].pfLogic = new stThreadFunctionInfo();
            LogThread[i].pfAction = new stThreadFunctionInfo();

            LogThread[i].Logic = "";
            LogThread[i].Action = "";
            LogThread[i].Wait = "";
        }
    }

    //TENKEY 관련.
    public static bool mKeyInputEnd;
    public static bool[] mKeyPress = new bool[200];
    public static String mKeyResult = "0";
    static public String mBuf_KEY = "00";
    public static short TENK_NUM = 0;

    public static void SetCommand(string s, string s1)
    {
        mBuf_KEY = s;// "";
        mKeyResult = s1;// "000";
    }
    public static bool Decodekey()
    {
        if (mBuf_KEY.Length > 1)
        {
            mBuf_KEY = mBuf_KEY.Trim();
            if (mBuf_KEY.Length >= 3)
            {
                mBuf_KEY = mBuf_KEY.Substring(mBuf_KEY.Length - 3, 3);
                LogWR_.DebugPrint(Convert.ToString(mBuf_KEY));
                return true;
            }
        }
        return false;
    }

    //타워램프
    public static int LampStatus = 0; //타워 램프 셋팅 장비 모드 선택
    public static string[] DataTowerStatus = new string[8]; //RUN,STOP,INI,LOTEND,ERROR,MANUAL,LOT-END,WARNING
    public static string[] BackupTowerStatus = new string[8];
    public static long TW_TIME = 0;

    public static bool mCheckFlag = false;
    public static bool TW_RED = false;
    public static bool TW_YELLOW = false;
    public static bool TW_GREEN = false;
    public static bool TW_BLUE = false;

    //장비 관련 
    public static string[] C_CODE = new string[50];           //유닛 상태 색상.
    public static stInfoSeq[] SeqData = new stInfoSeq[99];        //구간별 자재 정보

    public static int[] nStep = new int[100];
    #endregion "배열"   
}

public class FDC
{
    public const int Cnt                = 36; // FDC DATA LIST 36 -> 44
    public static sFDC_DATA[] DATA_FDC  = new sFDC_DATA[Cnt]; 
    public static string[] Name         = new string[Cnt];
    public static int[] Svid            = new int[Cnt];

    public const int Spindle1_RPM_Curr = 0;
    public const int Spindle2_RPM_Curr = 1;
    public const int Drive_Air = 2;
    public const int Blow1_Air = 3;
    public const int Blow2_Air = 4;
    public const int Spindle_Air = 5;
    public const int Work_Vacuum = 6;
    public const int Clean_Vacuum = 7;
    public const int SP1_WaterCooling = 8;
    public const int Sp1_WaterCutting = 9;
    public const int SP2_WaterCooling = 10;
    public const int Sp2_WaterCutting = 11;
    public const int Water_Curtain = 12;
    public const int Cleaner_SpinNozzle = 13;
    public const int Water_NC_Nozzle1 = 14;
    public const int Water_NC_Nozzle2 = 15;

    public const int Torque_X1_Axis = 16;
    public const int Torque_X2_Axis = 17;
    public const int Torques_Y1_Axis = 18;
    public const int Torques_Y2_Axis = 19;
    public const int Torques_Z1_Axis = 20;
    public const int Torques_Z2_Axis = 21;
    public const int BLADE_SP1_ID = 22;
    public const int BLADE_SP2_ID = 23;
    public const int SPINDLE_RPM1 = 24;
    public const int SPINDLE_RPM2 = 25;
    public const int BLADE_HEIGHT1 = 26;
    public const int BLADE_HEIGHT2 = 27;
    public const int EXPOSURE1 = 28;
    public const int EXPOSURE2 = 29;
    public const int LIFE_COUNT1 = 30;
    public const int LIFE_COUNT2 = 31;
    public const int LIFE_LENGTH1 = 32;
    public const int LIFE_LENGTH2 = 33;
    public const int COOLING_WATER_MILEAGE1 = 34;
    public const int COOLING_WATER_MILEAGE2 = 35;

    public static void ClearFDCData()
    {
        for (int i = 0; i < DATA_FDC.Length; i++)
        {
            DATA_FDC[i].Low = "";
            DATA_FDC[i].High = "";
            DATA_FDC[i].Value = "";
        }
    }
    public static void Label()
    {
        Name[Spindle1_RPM_Curr] = "SPINDLE1 CURRENT RPM";
        Name[Spindle2_RPM_Curr] = "SPINDLE2 CURRENT RPM";
        Name[Drive_Air] = CAI.Name[CAI.DIRVE_AIR];
        Name[Blow1_Air] = CAI.Name[CAI.BLOW_AIR1];
        Name[Blow2_Air] = CAI.Name[CAI.BLOW_AIR2];
        Name[Spindle_Air] = CAI.Name[CAI.SPINDLE_AIR];
        Name[Work_Vacuum] = "WORK VACUUM";//CAI.Name[CAI.STAGE1_WORK_VAC];
        Name[Clean_Vacuum] = CAI.Name[CAI.SPINDLE_WORK_VAC];
        Name[SP1_WaterCooling] = CWT.Name[CWT.SP1_COOLING_WATER];
        Name[Sp1_WaterCutting] = CWT.Name[CWT.SP1_DICING_NOZZLE_WATER];
        Name[SP2_WaterCooling] = CWT.Name[CWT.SP2_COOLING_WATER];
        Name[Sp2_WaterCutting] = CWT.Name[CWT.SP2_DICING_NOZZLE_WATER];
        Name[Water_Curtain] = CWT.Name[CWT.SP1_WATER_CURTAIN];
        Name[Cleaner_SpinNozzle] = CWT.Name[CWT.NOZZLE_WATER];
        Name[Water_NC_Nozzle1] = CWT.Name[CWT.SP1_NCS_WATER];
        Name[Water_NC_Nozzle2] = CWT.Name[CWT.SP2_NCS_WATER];
        Name[Torque_X1_Axis] = CM.Name[CM.TableX1] + " TORQUE";
        Name[Torque_X2_Axis] = CM.Name[CM.TableX2] + " TORQUE";
        Name[Torques_Y1_Axis] = CM.Name[CM.SpindleY1] + " TORQUE";
        Name[Torques_Y2_Axis] = CM.Name[CM.SpindleY2] + " TORQUE";
        Name[Torques_Z1_Axis] = CM.Name[CM.SpindleZ1] + " TORQUE";
        Name[Torques_Z2_Axis] = CM.Name[CM.SpindleZ2] + " TORQUE";
        Name[BLADE_SP1_ID] = "SPINDLE1 BLADE ID";
        Name[BLADE_SP2_ID] = "SPINDLE2 BLADE ID";
        Name[SPINDLE_RPM1] = "SPINDLE2 SET RPM";
        Name[SPINDLE_RPM2] = "SPINDLE2 SET RPM";
        Name[BLADE_HEIGHT1] = CMD.Name[CMD.DepthZ1];
        Name[BLADE_HEIGHT2] = CMD.Name[CMD.DepthZ2];
        Name[EXPOSURE1] = "SPINDLE1 BLADE CHANGE CURRENT EXPOSURE";
        Name[EXPOSURE2] = "SPINDLE1 BLADE CHANGE CURRENT EXPOSURE";
        Name[LIFE_COUNT1] = CDbl.Name[CDbl.MileafeSP1Cnt];
        Name[LIFE_COUNT2] = CDbl.Name[CDbl.MileafeSP2Cnt];
        Name[LIFE_LENGTH1] = CDbl.Name[CDbl.MileafeSp1Length];
        Name[LIFE_LENGTH2] = CDbl.Name[CDbl.MileafeSp2Length];
        Name[COOLING_WATER_MILEAGE1] = CWT.Name[CWT.SP1_COOLING_WATER];
        Name[COOLING_WATER_MILEAGE2] = CWT.Name[CWT.SP2_COOLING_WATER];

        Svid[Spindle1_RPM_Curr] = SVID.sp1_current;
        Svid[Spindle2_RPM_Curr] = SVID.sp2_current;
        Svid[Drive_Air] = SVID.drive_air;
        Svid[Blow1_Air] = SVID.blow_air1;
        Svid[Blow2_Air] = SVID.blow_air2;
        Svid[Spindle_Air] = SVID.spindle_air;
        Svid[Work_Vacuum] = SVID.work_vacuum;

        Svid[Clean_Vacuum] = SVID.clean_vacuum;
        Svid[SP1_WaterCooling] = SVID.sp1_water_cooling;
        Svid[Sp1_WaterCutting] = SVID.sp1_water_cutting;
        Svid[SP2_WaterCooling] = SVID.sp2_water_cooling;
        Svid[Sp2_WaterCutting] = SVID.sp2_water_cutting;
        Svid[Water_Curtain] = SVID.water_curtain;
        Svid[Cleaner_SpinNozzle] = SVID.cleaner_spin_nozzle;
        Svid[Water_NC_Nozzle1] = SVID.water_nc_nozzle1;
        Svid[Water_NC_Nozzle2] = SVID.water_nc_nozzle2;
        Svid[Torque_X1_Axis] = SVID.torque_x1;
        Svid[Torque_X2_Axis] = SVID.torque_x2;
        Svid[Torques_Y1_Axis] = SVID.torque_y1;
        Svid[Torques_Y2_Axis] = SVID.torque_y2;
        Svid[Torques_Z1_Axis] = SVID.torque_z1;
        Svid[Torques_Z2_Axis] = SVID.torque_z2;
        Svid[BLADE_SP1_ID] = SVID.blade_sp1_id;
        Svid[BLADE_SP2_ID] = SVID.blade_sp2_id;
        Svid[SPINDLE_RPM1] = SVID.spindle_rpm1;
        Svid[SPINDLE_RPM2] = SVID.spindle_rpm2;
        Svid[BLADE_HEIGHT1] = SVID.blade_height1;
        Svid[BLADE_HEIGHT2] = SVID.blade_height2;
        Svid[EXPOSURE1] = SVID.exposure1;
        Svid[EXPOSURE2] = SVID.exposure2;
        Svid[LIFE_COUNT1] = SVID.life_count1;
        Svid[LIFE_COUNT2] = SVID.life_count2;
        Svid[LIFE_LENGTH1] = SVID.life_length1;
        Svid[LIFE_LENGTH2] = SVID.life_length2;
        Svid[COOLING_WATER_MILEAGE1] = SVID.cooling_water_mileage1;
        Svid[COOLING_WATER_MILEAGE2] = SVID.cooling_water_mileage2;
    }
}

public class LOT
{
    public static bool bStart   = false;
    public static string ID     = string.Empty;

    public static int Cnt = 0;
    public static int EndCnt = 0;

    public static PANEL_INFO[] Info = new PANEL_INFO[DATA_.THREAD];
    public static void SendInfo(int give, int get) {
        Info[get].Barcode           = Info[give].Barcode;
        Info[get].Index             = Info[give].Index;

        Info[get].LoadingStart      = Info[give].LoadingStart;
        Info[get].LoadingEnd        = Info[give].LoadingEnd;
        Info[get].LoadingTact       = Info[give].LoadingTact;

        Info[get].AlignmentStart    = Info[give].AlignmentStart;
        Info[get].AlignmentEnd      = Info[give].AlignmentEnd;
        Info[get].AlignmentTact     = Info[give].AlignmentTact;

        Info[get].Ch1CutStart       = Info[give].Ch1CutStart;
        Info[get].Ch1CutEnd         = Info[give].Ch1CutEnd;
        Info[get].Ch1CutTact        = Info[give].Ch1CutTact;

        Info[get].Ch2CutStart       = Info[give].Ch2CutStart;
        Info[get].Ch2CutEnd         = Info[give].Ch2CutEnd;
        Info[get].Ch2CutTact        = Info[give].Ch2CutTact;

        Info[get].BarCleaningStart  = Info[give].BarCleaningStart;
        Info[get].BarCleaningEnd    = Info[give].BarCleaningEnd;
        Info[get].BarCleaningTact   = Info[give].BarCleaningTact;

        Info[get].EjectStart        = Info[give].EjectStart;
        Info[get].EjectEnd          = Info[give].EjectEnd;
        Info[get].EjectTact         = Info[give].EjectTact;

        Info[get].TactTime          = Info[give].TactTime;
        Info[get].ST                = Info[give].ST;
    }
    public static void ResetInfo(int th) {
        Info[th].Barcode = "";
        Info[th].Index = 0;

        Info[th].LoadingStart = "";
        Info[th].LoadingEnd = "";
        Info[th].LoadingTact = "";

        Info[th].AlignmentStart = "";
        Info[th].AlignmentEnd = "";
        Info[th].AlignmentTact = "";

        Info[th].Ch1CutStart = "";
        Info[th].Ch1CutEnd = "";
        Info[th].Ch1CutTact = "";

        Info[th].Ch2CutStart = "";
        Info[th].Ch2CutEnd = "";
        Info[th].Ch2CutTact = "";

        Info[th].BarCleaningStart = "";
        Info[th].BarCleaningEnd = "";
        Info[th].BarCleaningTact = "";

        Info[th].EjectStart = "";
        Info[th].EjectEnd = "";
        Info[th].EjectTact = "";

        Info[th].TactTime = "";
        Info[th].ST = "";
    }
    public static void ClearInfo() {
        for (int n = 0; n < Info.Length; n++) {
            Info[n].Barcode = "";
            Info[n].Index = 0;

            Info[n].LoadingStart = "";
            Info[n].LoadingEnd = "";
            Info[n].LoadingTact = "";

            Info[n].AlignmentStart = "";
            Info[n].AlignmentEnd = "";
            Info[n].AlignmentTact = "";

            Info[n].Ch1CutStart = "";
            Info[n].Ch1CutEnd = "";
            Info[n].Ch1CutTact = "";

            Info[n].Ch2CutStart = "";
            Info[n].Ch2CutEnd = "";
            Info[n].Ch2CutTact = "";

            Info[n].BarCleaningStart = "";
            Info[n].BarCleaningEnd = "";
            Info[n].BarCleaningTact = "";

            Info[n].EjectStart = "";
            Info[n].EjectEnd = "";
            Info[n].EjectTact = "";

            Info[n].TactTime = "";
            Info[n].ST = "";
        }
    }

    public static sLOT_INFO[] Finish = new sLOT_INFO[10]; //완료 LOT 정보
    public static void ClearFinishLot()
    {
        for (int i = 0; i < Finish.Length; i++)
        {
            Finish[i].WorkScope = ""; //대기,진행,완료,강제완료
            Finish[i].LotID = "";
            Finish[i].RecipeID = "";
            Finish[i].Product = "";
            Finish[i].Segment = "";
            Finish[i].Qty = 0;
            Finish[i].FilmNo = "";
            Finish[i].Result = "";
            Finish[i].Message = "";
            Finish[i].WorkSizeX = 0.0;
            Finish[i].WorkSizeY = 0.0;
            Finish[i].TrimBeforeThick = "";
            Finish[i].TrimBeforeThickUSL = "";
            Finish[i].TrimBeforeThickLSL = "";
            Finish[i].CurrentStrips = "";
            Finish[i].MagazineCnt = 0;
            Finish[i].SubMatunitQty = 0;
            Finish[i].WorkSort = "";
            Finish[i].MgzID = "";
            Finish[i].JigID = "";
            Finish[i].DispatchYN = "";
            Finish[i].FirstLotID = "";
            Finish[i].InfoYM = "";
            Finish[i].DispatchCode = "";
            Finish[i].DispatchNotFollowing = "";
            Finish[i].DispatchInfo = "";
            Finish[i].ErrorCode = "";
            Finish[i].InCnt = 0;
            Finish[i].OutCnt = 0;
            Finish[i].CurCnt = 0;
            Finish[i].PassCnt = 0;
            Finish[i].DurableID = "";
            Finish[i].ConsumableID = "";
            Finish[i].BarNo = "";
            Finish[i].PanelNo = "";
            Finish[i].SubLotNo = ";";
        }
        EndCnt = 0;
    }
    public static void FinishLot(bool bFLAG)
    {
        for (int i = 0; i < Finish.Length; i++)
        {
            if (i >= (Finish.Length - 1))
            {
                Finish[(Finish.Length - 1) - i] = Work[0];
                Finish[(Finish.Length - 1) - i].WorkScope = bFLAG ? "강제완료" : "완료";
            }
            else Finish[(Finish.Length - 1) - i] = Finish[(Finish.Length - 2) - i];
        }
        for (int i = 0; i < Work.Length; i++)
        {
            if (i >= (Work.Length - 1)) ClearWorkLot(i);
            else Work[i] = Work[i + 1];
        }
        Cnt -= 1;
        if (EndCnt >= 10) EndCnt = 10;
        else EndCnt++;
    }

    public static sLOT_INFO[] Work = new sLOT_INFO[15]; //진행 LOT 정보
    public static void ClearWorkLot(int nIndex)
    {
        Work[nIndex].WorkScope = ""; //대기,진행,완료,강제완료
        Work[nIndex].LotID = "";
        Work[nIndex].RecipeID = "";
        Work[nIndex].Product = "";
        Work[nIndex].Segment = "";
        Work[nIndex].Qty = 0;
        Work[nIndex].FilmNo = "";
        Work[nIndex].Result = "";
        Work[nIndex].Message = "";
        Work[nIndex].WorkSizeX = 0.0;
        Work[nIndex].WorkSizeY = 0.0;
        Work[nIndex].TrimBeforeThick = "";
        Work[nIndex].TrimBeforeThickUSL = "";
        Work[nIndex].TrimBeforeThickLSL = "";
        Work[nIndex].CurrentStrips = "";
        Work[nIndex].MagazineCnt = 0;
        Work[nIndex].SubMatunitQty = 0;
        Work[nIndex].WorkSort = "";
        Work[nIndex].MgzID = "";
        Work[nIndex].JigID = "";
        Work[nIndex].DispatchYN = "";
        Work[nIndex].FirstLotID = "";
        Work[nIndex].InfoYM = "";
        Work[nIndex].DispatchCode = "";
        Work[nIndex].DispatchNotFollowing = "";
        Work[nIndex].DispatchInfo = "";
        Work[nIndex].ErrorCode = "";
        Work[nIndex].InCnt = 0;
        Work[nIndex].OutCnt = 0;
        Work[nIndex].CurCnt = 0;
        Work[nIndex].PassCnt = 0;
        Work[nIndex].DurableID = "";
        Work[nIndex].ConsumableID = "";
        Work[nIndex].BarNo = "";
        Work[nIndex].PanelNo = "";
        Work[nIndex].SubLotNo = "";
    }
    public static void ClearWorkLot()
    {
        for (int i = 0; i < Work.Length; i++)
        {
            ClearWorkLot(i);
        }
        Cnt = 0;
    }
    public static void Set(int nIdx)
    {
        Work[nIdx] = Get;
        Work[nIdx].WorkSort = "본 LOT"; //MES_FIRST == 0 ? "본 LOT" : "선행 LOT";
    }

    public static sLOT_INFO Get = new sLOT_INFO(); //MES에서 받은 LOT 정보
    public static void ClearGetLot()
    {
        Get.WorkScope = ""; //대기,진행,완료,강제완료
        Get.LotID = "";
        Get.RecipeID = "";
        Get.Product = "";
        Get.Segment = "";
        Get.Qty = 0;
        Get.FilmNo = "";
        Get.Result = "";
        Get.Message = "";
        Get.WorkSizeX = 0.0;
        Get.WorkSizeY = 0.0;
        Get.TrimBeforeThick = "";
        Get.TrimBeforeThickUSL = "";
        Get.TrimBeforeThickLSL = "";
        Get.CurrentStrips = "";
        Get.MagazineCnt = 0;
        Get.SubMatunitQty = 0;
        Get.WorkSort = "";
        Get.MgzID = "";
        Get.JigID = "";
        Get.DispatchYN = "";
        Get.FirstLotID = "";
        Get.InfoYM = "";
        Get.DispatchCode = "";
        Get.DispatchNotFollowing = "";
        Get.DispatchInfo = "";
        Get.ErrorCode = "";
        Get.InCnt = 0;
        Get.OutCnt = 0;
        Get.CurCnt = 0;
        Get.PassCnt = 0;
        Get.DurableID = "";
        Get.ConsumableID = "";
        Get.BarNo = "";
        Get.PanelNo = "";
        Get.SubLotNo = "";
    }

    public static sLOT_INFO CancelLot = new sLOT_INFO(); //MES 취소
    public static void CancelSorting()
    {
        int nIndex = 0;
        for (int i = 0; i < Work.Length; i++)
        {
            if (Work[i].LotID == "" || Work[nIndex].LotID != CancelLot.LotID)
            {
                if (i == (Work.Length - 1)) ClearWorkLot(i);
                continue;
            }
            if (i == 0) Work[nIndex] = Work[i + 1];
            else Work[nIndex] = Work[i];
            nIndex++;
        }
    }

    public static RTN_LOT_CANCEL ReturnCancel = new RTN_LOT_CANCEL(); //취소시 리턴값
    public static void ClearReturnLotCancel()
    {
        ReturnCancel.LotNo = "";
        ReturnCancel.Return = "";
        ReturnCancel.Message = "";
    }

    public static void IniCenterOffsetBuffer()
    {
        CStr.Is[CStr.Ch1Poin1] = "";
        CStr.Is[CStr.Ch1Poin2] = "";
        CStr.Is[CStr.Ch1Center1] = "";
        CStr.Is[CStr.Ch1Center2] = "";
        CStr.Is[CStr.Ch1CenterOffset] = "";

        CStr.Is[CStr.Ch2Poin1] = "";
        CStr.Is[CStr.Ch2Poin2] = "";
        CStr.Is[CStr.Ch2Center1] = "";
        CStr.Is[CStr.Ch2Center2] = "";
        CStr.Is[CStr.Ch2CenterOffset] = "";
    }
    //IndexOffset 로그 관련
    public static void IniIndexOffset(string LotID)
    {
        string strPath = LogWR_.GetDirNameDate(PATH_.PathIndexOffset) + string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + "_" + LotID + ".csv";//".log";
        CStr.Is[CStr.Path_IndexOffset] = strPath;
        IniCenterOffsetBuffer();
        SetBlade();
    }
    public static void SetBlade(bool Flog = true)
    {
        if (Flog)
        {
            CStr.Is[CStr.Log_IndexOffset] = "";
            CStr.Is[CStr.Blade1_IndexOffsetStart] = BLADE_.UseExposure[(int)eSpindle.Sp1].ToString();
            CStr.Is[CStr.Blade2_IndexOffsetStart] = BLADE_.UseExposure[(int)eSpindle.Sp2].ToString();
            CBit.Is[CBit.LotStart] = true;
        }
        else
        {
            CStr.Is[CStr.Blade1_IndexOffsetEnd] = BLADE_.UseExposure[(int)eSpindle.Sp1].ToString();
            CStr.Is[CStr.Blade2_IndexOffsetEnd] = BLADE_.UseExposure[(int)eSpindle.Sp2].ToString();
        }
    }
    public static void WriteLotWorkingInfo(double Ch1Point1, double Ch1Point2, double Ch1CP1, double Ch1CP2, double Ch1Offset,
        double Ch2Point1, double Ch2Point2, double Ch2CP1, double Ch2CP2, double Ch2Offset, double Ch1YIndexOffset, double Ch2IndexOffset)
    {
        if (CBit.Is[CBit.LotStart])
        {
            CStr.Is[CStr.Log_IndexOffset] += CMES.svvalue.lotid + '\t' + DATA_.sJobName + '\t' +
                                            Ch1Point1.ToString("N3") + '\t' + Ch1Point2.ToString("N4") + '\t' + Ch1CP1.ToString("N4") + '\t' + Ch1CP2.ToString("N4") + '\t' + Ch1Offset.ToString("N4") + '\t' +
                                            Ch2Point1.ToString("N3") + '\t' + Ch2Point2.ToString("N4") + '\t' + Ch2CP1.ToString("N4") + '\t' + Ch2CP2.ToString("N4") + '\t' + Ch2Offset.ToString("N4") + ETC.NewLine;
        }
    }
    public static void SaveLotWorkingInfo()
    {
        CStr.Is[CStr.Log_IndexOffset] += ETC.NewLine + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch1 Point1 Offset" + '\t' + CStr.Is[CStr.Ch1Poin1] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch1 Point2 Offset" + '\t' + CStr.Is[CStr.Ch1Poin2] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch1 Center 1P" + '\t' + CStr.Is[CStr.Ch1Center1] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch1 Center 2P" + '\t' + CStr.Is[CStr.Ch1Center2] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch1 Center Offset" + '\t' + CStr.Is[CStr.Ch1CenterOffset] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch2 Point1 Offset" + '\t' + CStr.Is[CStr.Ch2Poin1] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch2 Point2 Offset" + '\t' + CStr.Is[CStr.Ch2Poin2] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch2 Center 1P" + '\t' + CStr.Is[CStr.Ch2Center1] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch2 Center 2P" + '\t' + CStr.Is[CStr.Ch2Center2] + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "Ch2 Center Offset" + '\t' + CStr.Is[CStr.Ch2CenterOffset] + ETC.NewLine;

        CStr.Is[CStr.Log_IndexOffset] += ETC.NewLine + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "SpindleZ1" + '\t' + CStr.Is[CStr.Blade1_IndexOffsetStart] + '\t' + CStr.Is[CStr.Blade1_IndexOffsetEnd] + '\t' + (double.Parse(CStr.Is[CStr.Blade1_IndexOffsetEnd]) - double.Parse(CStr.Is[CStr.Blade1_IndexOffsetStart])).ToString() + ETC.NewLine;
        CStr.Is[CStr.Log_IndexOffset] += "SpindleZ2" + '\t' + CStr.Is[CStr.Blade2_IndexOffsetStart] + '\t' + CStr.Is[CStr.Blade2_IndexOffsetEnd] + '\t' + (double.Parse(CStr.Is[CStr.Blade2_IndexOffsetEnd]) - double.Parse(CStr.Is[CStr.Blade2_IndexOffsetStart])).ToString() + ETC.NewLine;

        if (CStr.Is[CStr.Path_IndexOffset] != "")
        {
            string strTitle = "LOT" + '\t' + "MODEL" + '\t' + "CH1 POINT1" + '\t' + "CH1 POINT2" + '\t' + "CH1 CP1" + '\t' + "CH1 CP2" + '\t' + "CH1 OFFSET" + '\t' +
                                                                "CH2 POINT1" + '\t' + "CH2 POINT2" + '\t' + "CH2 CP1" + '\t' + "CH2 CP2" + '\t' + "CH2 OFFSET" + ETC.NewLine;
            string strLogResult = strTitle + CStr.Is[CStr.Log_IndexOffset];
            FILE_.WRL_File(CStr.Is[CStr.Path_IndexOffset], strLogResult, true);
        }
        CStr.Is[CStr.Path_IndexOffset] = "";
    }
}

public class MSDC
{
    public const int Cnt = 13;
    public static stMSDC[] Get = new stMSDC[Cnt];
    public static stMSDC[] Old = new stMSDC[Cnt];
    public static stMSDC_Log[] Log = new stMSDC_Log[Cnt];

    public static string[] CheckData = new string[Cnt];
    public static string[] CheckID = new string[Cnt];

    public static bool DailyTest = false;
    public static bool WeeklyTest = false;
    public static bool MonthlyTest = false;
    public static DayOfWeek[] DailyWeek = new DayOfWeek[Cnt];

    public static bool View = false; // MSDC 화면 VIEWER

    public static bool Teaching = false;

    public static bool Checking = false;
    public static bool[] Ok = new bool[Cnt];
    public static bool[] Ng = new bool[Cnt];

    public static void Ini()
    {
        for (int n = 0; n < Get.Length; n++)
        {
            CheckData[n] = "";
            CheckID[n] = "";
        }
        DailyTest = false;
        WeeklyTest = false;
        MonthlyTest = false;
        DailyWeek = new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday };
    }
}

public class DICING_
{ //수량 0부터
    public const int cntStage = 2; //작업 테이블 2개
    public const int cntGroup = 4; //그룹 4개
    public const int cntCh = 8; //채널 8개
    public const int cntMaxCut = 999; //채널단 컷 팅 맥스 수량

    public static int GroupCnt;                 // 현재 레스피 다이싱 그룹 개수
    public static int ChannelCnt;               // 현재 레스피 다이싱 채널 개수
    public static bool[] SkipGroup = new bool[cntGroup]; //다이싱 그룹 스킵
    public static bool OldSkipGroup;

    public static int curStage = 0;
    public static int curGroup = 0;
    public static int curCh = 0;

    public static eContact CurDiveUseSpindle = eContact.All;

    public static double[] Sp1AutoDownPitch = new double[8]; //채널 8개까지만
    public static double[] Sp2AutoDownPitch = new double[8]; //채널 8개까지만
    public static int[] AutoDownPitchAmpling = new int[8];
    public static bool[] UseAutoDownPitch = new bool[8];
    public static void IniAutoDownPitch()
    {
        for (int n = 0; n < Sp1AutoDownPitch.Length; n++)
        {
            Sp1AutoDownPitch[n] = 0.0;
            Sp2AutoDownPitch[n] = 0.0;
            AutoDownPitchAmpling[n] = 0;
            UseAutoDownPitch[n] = false;
        }
    }

    public static stInfoDicing[] Saw = new stInfoDicing[cntCh]; // 현재 선택된 블레이드 (Z1,Z2)
    public static stInfoDicing OldSaw;
    public static stInfoDisingPos[,,] Pos = new stInfoDisingPos[cntStage, cntGroup, cntCh]; //다이싱 각각의 그룹안에 채널들 얼라인 위치
    public static stInfoDisingPos OldPos;
    public static sDicingResult Result = new sDicingResult();

    public static stSlitData[,,] Slit = new stSlitData[cntStage, cntGroup, cntCh];

    public static int[,] DualCutMode = new int[cntStage, cntCh];
    public static bool[,] DualSafeOverLoad = new bool[cntStage, cntCh]; //false; //두얼 컷 안전거리 보다 자재 보다 클 경우

    static public void IniList()
    {
        for (int i = 0; i < cntGroup; i++)
        {
            SkipGroup[i] = false;
        }
        Ini(0, true);
    }
    public static void Ini(int index, bool First = false)
    {
        for (int i = index; i < cntCh; i++)
        {
            Saw[i].Z1_RPM = 0;
            Saw[i].Z2_RPM = 0;
            Saw[i].SkipFirst = 0;
            Saw[i].SkipLast = 0;
            Saw[i].AddFirst = 0;
            Saw[i].AddLast = 0;
            Saw[i].Mode = 0;
            Saw[i].Dir = 0;
            Saw[i].Speed = 0;
            Saw[i].Pitch = 0;

            Saw[i].MutiCutMode = false;
            Saw[i].CuttingLine = 0;
            Saw[i].SecondCuttingPitch = 0;
            Saw[i].SecondCuttingLine = 0;

            Saw[i].Total = 0;
            Saw[i].Ditance = 0;
            Saw[i].InspectionLine = 0;

            Saw[i].ManualDownIndexZ1 = 0;
            Saw[i].ManualDownIndexZ2 = 0;
            Saw[i].ManualDownPitchZ1 = 0;
            Saw[i].ManualDownPitchZ2 = 0;

            Saw[i].YOffset1 = 0;
            Saw[i].YOffset2 = 0;

            Saw[i].YIndexOffset1 = 0;
            Saw[i].YIndexOffset2 = 0;

            Saw[i].AllSkip = false;

            Saw[i].KerfLineViewPitch = 0;

            Saw[i].CenterAlignCount = 0;
            if (First) Saw[i].CenterAlignIndex = new int[5];
            for (int n = 0; n < 5; n++)
            {
                Saw[i].CenterAlignIndex[n] = 0;
            }
        }
        for (int s = 0; s < cntStage; s++)
        {
            for (int g = 0; g < cntGroup; g++)
            {
                for (int c = 0; c < cntCh; c++)
                {
                    Slit[s, g, c].X = new double[200, 200];
                    Slit[s, g, c].Y = new double[200];
                    Slit[s, g, c].Z = new double[200];
                    Slit[s, g, c].Thickness = new double[200, 200];
                    Slit[s, g, c].max = 0;
                    Slit[s, g, c].min = 0;
                    Slit[s, g, c].Average = 0;
                    Slit[s, g, c].XPitch = 0;
                }
            }
        }
    }

    public static void IniSlitData(int nSTAGE)
    {
        for (int g = 0; g < cntGroup; g++)
        {
            for (int c = 0; c < cntCh; c++)
            {
                for (int y = 0; y < 200; y++)
                {
                    Slit[nSTAGE, g, c].Y[y] = 0;
                    Slit[nSTAGE, g, c].Z[y] = 0;
                    for (int x = 0; x < 200; x++)
                    {
                        Slit[nSTAGE, g, c].X[x, y] = 0;
                        Slit[nSTAGE, g, c].Thickness[x, y] = 0;
                    }
                }
                Slit[nSTAGE, g, c].max = 0;
                Slit[nSTAGE, g, c].min = 0;
                Slit[nSTAGE, g, c].Average = 0;
                Slit[nSTAGE, g, c].XPitch = 0;
            }
        }

        CBit.Is[CBit.RunWarpage[nSTAGE]] = true;
        CInt.Is[CInt.CurSlitStage] = nSTAGE;
    }

    public static void IniAlignPos()
    {
        for (int i = 0; i < cntStage; i++)
        {
            for (int j = 0; j < cntGroup; j++)
            {
                for (int z = 0; z < cntCh; z++)
                {
                    Pos[i, j, z].X = new double[cntStage];
                    Pos[i, j, z].Y = new double[cntStage];
                    Pos[i, j, z].Z = new double[cntStage];
                    Pos[i, j, z].T = new double[cntStage];
                }
            }
        }
    }

    public static void ResetResult()
    {
        Result.Standard = new SpindleAxis[cntStage, cntGroup, cntCh, 999];
        Result.Sp1 = new SpindleAxis[cntStage, cntGroup, cntCh, 999];
        Result.Sp2 = new SpindleAxis[cntStage, cntGroup, cntCh, 999];
        Result.Offset = new SpindleAxis[cntStage, cntGroup, cntCh, 999];
        Result.Cut = new DualCutCnt[cntStage, cntGroup, cntCh];

        ResetDicingOffset((int)eTable.Stage1, true);
        ResetDicingOffset((int)eTable.Stage2, true);
    }

    public static void ResetDicingOffset(int stage, bool bFirst = false)
    {
        for (int g = 0; g < cntGroup; g++) {
            for (int c = 0; c < cntCh; c++) {
                if (bFirst) {
                    Result.Cut[stage, g, c].LowPoint1 = new dxyzt();
                    Result.Cut[stage, g, c].LowPoint2 = new dxyzt();
                    Result.Cut[stage, g, c].LowP1Start = new dxyz();
                    Result.Cut[stage, g, c].LowP2Start = new dxyz();

                    Result.Cut[stage, g, c].Point1 = new dxyzt();
                    Result.Cut[stage, g, c].Point2 = new dxyzt();
                    Result.Cut[stage, g, c].Point3 = new dxyzt();
                    Result.Cut[stage, g, c].Point4 = new dxyzt();

                    Result.Cut[stage, g, c].P1Start = new dxyz();
                    Result.Cut[stage, g, c].P2Start = new dxyz();
                    Result.Cut[stage, g, c].P1End = new dxyz();
                    Result.Cut[stage, g, c].P2End = new dxyz();

                    Result.Cut[stage, g, c].Standard = new dxyt();

                    Result.Cut[stage, g, c].AllTop = new dxyz[999];
                    Result.Cut[stage, g, c].AllBtm = new dxyz[999];
                    Result.Cut[stage, g, c].AllT = new double[999];

                    Result.Cut[stage, g, c].TopCenter = new dxy[5];
                    Result.Cut[stage, g, c].BtmCenter = new dxy[5];
                    Result.Cut[stage, g, c].TopCenterAve = new dxy();
                    Result.Cut[stage, g, c].BtmCenterAve = new dxy();
                }

                for (int n = 0; n < 999; n++)
                {
                    Result.Cut[stage, g, c].AllTop[n].x = 0;
                    Result.Cut[stage, g, c].AllTop[n].y = 0;
                    Result.Cut[stage, g, c].AllBtm[n].x = 0;
                    Result.Cut[stage, g, c].AllBtm[n].y = 0;
                    Result.Cut[stage, g, c].AllT[n] = 0;
                }

                Result.Cut[stage, g, c].TopLength = 0;
                Result.Cut[stage, g, c].BtmLength = 0;
                Result.Cut[stage, g, c].OffsetY = 0;
                Result.Cut[stage, g, c].IndexOffsetY = 0;

                for (int n = 0; n < 5; n++)
                {
                    Result.Cut[stage, g, c].TopCenter[n].x = 0;
                    Result.Cut[stage, g, c].TopCenter[n].y = 0;
                    Result.Cut[stage, g, c].BtmCenter[n].x = 0;
                    Result.Cut[stage, g, c].BtmCenter[n].y = 0;
                }
                Result.Cut[stage, g, c].TopCenterAve.x = 0;
                Result.Cut[stage, g, c].TopCenterAve.y = 0;
                Result.Cut[stage, g, c].BtmCenterAve.x = 0;
                Result.Cut[stage, g, c].BtmCenterAve.y = 0;

                Result.Cut[stage, g, c].CenterIndexOffset = 0;
                Result.Cut[stage, g, c].CenterYOffset = 0;
            }
        }
    }
}

public class BLADE_
{
    public const int Cnt = 2; //스핀들 수량
    public static double[] dSetRpm = new double[Cnt]; // 설정 스핀들 회전 속도 
    static public stSPStatus[] Sts = new stSPStatus[Cnt]; // 스핀들 상태
    public const int mMaxRpm = 60000; // 스핀들 회전 최대 속도
    public const int mMinRpm = 6000; // 스핀듣 회전 최소 속도
    public const int mInterlockRpm = 50000; // 스핀들 회전 인터락 속도

    //과거
    static public stInfoBlade Select; // 선택한 블레이트 정보 (CLICK 확인 용도)
    static public stInfoBlade[] Data = new stInfoBlade[2]; // 현재 선택된 블레이드 (Z1,Z2)
    static public stInfoBlade[] List = new stInfoBlade[999]; // 블레이드 리스트
    static public int CntList = 0;  // 저장된 blade 리스트 수량 (열(Column))

    //UseBladeCycle
    public static string CurBladeUseCycleFile = ""; // 현재 usebladecycle 경로 
    public static int RowBladeUesCycle = 0; // 행 개수 (TOTAL 행 개수)
    public static int ColBladeUesCycle = 0; // 열 개수 (TOTAL 열 개수)
    public static int CntUseCycleAllList = 0; // 존재 개수
    public static int CntBarThickness = 0; // 소재 두께 정보 수량 (행(Row)) 

    public static string[] BladeUseCycleTitle;      // UseBladeCycle 상단 라벨명
    public static string[] CurBladeUseCycleTitle;   // 
    public static string[] BladeUseCycleList = new string[999];

    public static stInfoBladeUseCycle SelectUseCycle; // 선택한 블레이트 정보 (CLICK 확인 용도)
    public static stInfoBladeUseCycle[] UseCycle = new stInfoBladeUseCycle[2]; // 현재 블레이드 모델 리스트
    public static stInfoBladeUseCycle[] AllUseCycle = new stInfoBladeUseCycle[999]; // 블레이드 리스트

    //현재 Exposure 값 
    public static double[] GetThickness = new double[Cnt];  // 스핀들 EXPOSURE 값.
    public static int[] NonStatus = new int[Cnt];     // 스핀들 논-콘텍 상태.
    public static int[] SP1ChuckStatus = new int[2];       // 스핀들1 척-콘텍 스테이즈 블레이드 상태 (CHUCK)
    public static int[] SP2ChuckStatus = new int[2];       // 스핀들2 척-콘텍 스테이즈 블레이드 상태 (CHUCK)
    public static int[] UseCnt = new int[Cnt];     // 현재 블레이드 사용 횟수 (1초마다 자동 저장, 블레이드 교환 시 리셋)
    public static double[] UseLength = new double[Cnt];  // 현재 블레이드 사용 거리 (1초마다 자동 저장, 블레이드 교환 시 리셋)
    public static double[] UseExposure = new double[Cnt];  // 현재 블레이드 사용 마모량 (1초마다 자동 저장, 블레이드 교환 시 리셋 후 블레이드 0점 위치 잡아야함)
    public static double[] OldUseExposure = new double[Cnt];

    public static void ResetBladeMileafe(eSpindle spindle) {
        if (eSpindle.Sp1 == spindle) {
            CDbl.Is[CDbl.MileafeSP1Cnt] = 0;
            CDbl.Is[CDbl.MileafeSp1Length] = 0;
        }
        if (eSpindle.Sp2 == spindle) {
            CDbl.Is[CDbl.MileafeSP2Cnt] = 0;
            CDbl.Is[CDbl.MileafeSp2Length] = 0;
        }
        SaveToolUseInfo();
    }

    public static void LoadToolUseInfo() {
        try {
            string[] s = File.ReadAllText(PATH_.ToolUseDATA).Split(',');
            int Count = s.Length;
            BLADE_.UseLength[(int)eSpindle.Sp1] = double.Parse(s[0]);
            BLADE_.UseExposure[(int)eSpindle.Sp1] = double.Parse(s[1]);
            BLADE_.UseCnt[(int)eSpindle.Sp1] = int.Parse(s[2]);
            BLADE_.UseLength[(int)eSpindle.Sp2] = double.Parse(s[3]);
            BLADE_.UseExposure[(int)eSpindle.Sp2] = double.Parse(s[4]);
            BLADE_.UseCnt[(int)eSpindle.Sp2] = int.Parse(s[5]);
            CInt.Is[CInt.ChuckContactCnt1] = int.Parse(s[6]);
            CInt.Is[CInt.ChuckContactCnt2] = int.Parse(s[7]);
            BLADE_.NonStatus[(int)eSpindle.Sp1] = int.Parse(s[8]);
            BLADE_.NonStatus[(int)eSpindle.Sp2] = int.Parse(s[9]);

            // 스핀들1 척-콘텍 후 논-콘텍 후 논-콘택 결과 
            CDbl.Is[CDbl.Sp1St1ChuckNon_NonResult] = double.Parse(s[10]);
            CDbl.Is[CDbl.Sp2St1ChuckNon_NonResult] = double.Parse(s[11]);
            CDbl.Is[CDbl.Sp1St2ChuckNon_NonResult] = double.Parse(s[12]);
            CDbl.Is[CDbl.Sp2St2ChuckNon_NonResult] = double.Parse(s[13]);
            CDbl.Is[CDbl.Sp1St1ChuckNon_ChuckResult] = double.Parse(s[14]);
            CDbl.Is[CDbl.Sp2St1ChuckNon_ChuckResult] = double.Parse(s[15]);
            CDbl.Is[CDbl.Sp1St2ChuckNon_ChuckResult] = double.Parse(s[16]);
            CDbl.Is[CDbl.Sp2St2ChuckNon_ChuckResult] = double.Parse(s[17]);
            CDbl.Is[CDbl.Sp1RunAutoDnPitch] = double.Parse(s[18]);
            CDbl.Is[CDbl.Sp2RunAutoDnPitch] = double.Parse(s[19]);
            CDbl.Is[CDbl.MileafeSP1Cnt] = double.Parse(s[20]);
            CDbl.Is[CDbl.MileafeSp1Length] = double.Parse(s[21]);
            CDbl.Is[CDbl.MileafeSP2Cnt] = double.Parse(s[22]);
            CDbl.Is[CDbl.MileafeSp2Length] = double.Parse(s[23]);
            BLADE_.SP1ChuckStatus[(int)eTable.Stage1] = int.Parse(s[24]);
            BLADE_.SP1ChuckStatus[(int)eTable.Stage2] = int.Parse(s[25]);
            BLADE_.SP2ChuckStatus[(int)eTable.Stage1] = int.Parse(s[26]);
            BLADE_.SP2ChuckStatus[(int)eTable.Stage2] = int.Parse(s[27]);
        }
        catch (Exception Exp) {
            LogWR_.SaveLogException("modCONST->LoadTOOLUSE", Exp);
            MessageBox.Show("READ ANALOG LABEL FAIL !" + ETC.NewLine + Exp.ToString());
        }
    }
    public static void SaveToolUseInfo() 
    {
        string s = BLADE_.UseLength[(int)eSpindle.Sp1].ToString() + ",";
        s += BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000") + ",";
        s += BLADE_.UseCnt[(int)eSpindle.Sp1].ToString() + ",";
        s += BLADE_.UseLength[(int)eSpindle.Sp2].ToString() + ",";
        s += BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000") + ",";
        s += BLADE_.UseCnt[(int)eSpindle.Sp2].ToString() + ",";
        s += CInt.Is[CInt.ChuckContactCnt1].ToString() + ",";
        s += CInt.Is[CInt.ChuckContactCnt2].ToString() + ",";

        s += BLADE_.NonStatus[(int)eSpindle.Sp1].ToString() + ",";
        s += BLADE_.NonStatus[(int)eSpindle.Sp2].ToString() + ",";

        // 스핀들1 척-콘텍 후 논-콘텍 후 논-콘택 결과 
        s += CDbl.Is[CDbl.Sp1St1ChuckNon_NonResult].ToString() + ",";
        s += CDbl.Is[CDbl.Sp2St1ChuckNon_NonResult].ToString() + ",";
        s += CDbl.Is[CDbl.Sp1St2ChuckNon_NonResult].ToString() + ",";
        s += CDbl.Is[CDbl.Sp2St2ChuckNon_NonResult].ToString() + ",";

        s += CDbl.Is[CDbl.Sp1St1ChuckNon_ChuckResult].ToString() + ",";
        s += CDbl.Is[CDbl.Sp2St1ChuckNon_ChuckResult].ToString() + ",";
        s += CDbl.Is[CDbl.Sp1St2ChuckNon_ChuckResult].ToString() + ",";
        s += CDbl.Is[CDbl.Sp2St2ChuckNon_ChuckResult].ToString() + ",";

        s += CDbl.Is[CDbl.Sp1RunAutoDnPitch].ToString() + ",";
        s += CDbl.Is[CDbl.Sp2RunAutoDnPitch].ToString() + ",";

        s += CDbl.Is[CDbl.MileafeSP1Cnt].ToString() + ",";
        s += CDbl.Is[CDbl.MileafeSp1Length].ToString() + ",";
        s += CDbl.Is[CDbl.MileafeSP2Cnt].ToString() + ",";
        s += CDbl.Is[CDbl.MileafeSp2Length].ToString() + ",";

        s += BLADE_.SP1ChuckStatus[(int)eTable.Stage1].ToString() + ",";
        s += BLADE_.SP1ChuckStatus[(int)eTable.Stage2].ToString() + ",";

        s += BLADE_.SP2ChuckStatus[(int)eTable.Stage1].ToString() + ",";
        s += BLADE_.SP2ChuckStatus[(int)eTable.Stage2].ToString() + ",";

        if (s.Length <= 27) return;
        try { FILE_.WR_File(PATH_.ToolUseDATA, s, false); }
        catch (Exception Exp) { LogWR_.SaveLogException("modCONST->SaveTOOLUSE", Exp); }
    }
}

public class SPINNER_
{
    public const int CntBuffer = 10; //세척 버퍼
    public static stInfoSpinner Select;
    public static stInfoSpinner Data;
    public static stInfoSpinner[] List = new stInfoSpinner[999];
    public static int CntList;

    public static stInfoSpinner BeforClean;

    public static void Ini()
    {
        BeforClean.Mode = new int[CntBuffer];
        BeforClean.Nozzle = new double[CntBuffer];
        BeforClean.Time = new int[CntBuffer];
        BeforClean.Turn = new double[CntBuffer];

        Select.Mode = new int[CntBuffer];
        Select.Nozzle = new double[CntBuffer];
        Select.Time = new int[CntBuffer];
        Select.Turn = new double[CntBuffer];

        Data.Mode = new int[CntBuffer];
        Data.Nozzle = new double[CntBuffer];
        Data.Time = new int[CntBuffer];
        Data.Turn = new double[CntBuffer];

        for (int i = 0; i < List.Length; i++)
        {
            List[i].Mode = new int[CntBuffer];
            List[i].Nozzle = new double[CntBuffer];
            List[i].Time = new int[CntBuffer];
            List[i].Turn = new double[CntBuffer];
        }
    }
}

public class DRESSING_
{
    public const int CntBuffer = 20; //드레싱 버퍼

    public static stDessingList Select; // 선택한 드레싱 정보 (CLICK 확인 용도)
    public static stDessingList Data; // 현재 선택된 드레싱 정보 
    public static stDessingList[] List = new stDessingList[999];
    public static int CntList; // 저장된 DESSING 리스트 수량.

    public static void Ini()
    {
        Select.Speed = new double[CntBuffer];
        Select.Count = new int[CntBuffer];
        Data.Speed = new double[CntBuffer];
        Data.Count = new int[CntBuffer];
        for (int i = 0; i < 999; i++)
        {
            List[i].Speed = new double[CntBuffer];
            List[i].Count = new int[CntBuffer];
        }
    }
}

public class VISION_
{
    public const int ImageSize_Width = 1024;
    public const int ImageSize_Hight = 768;
    public static int SelectCamera = 0;                              //  사용중인 카메라                                                         
    public static int LicenseCheck = 0;                                                     // 비젼 라이센스 
    public static int AlignCh = 0;                                                          //얼라인 채널 
    public const int MaxLine = 1000;

    public static int PreAlignType = 0;    //0:첫번째 트레인 마크, 1: 두변째 프리얼라인 마크
    public static ixy PreAlignMakrOffset;
    public static ixy PreAlignSearchOffset;

    public static Bt_VisionData[] Data = new Bt_VisionData[Enum.GetNames(typeof(eCAM)).Length];
    public static HObject[] GrabImage = new HObject[Enum.GetNames(typeof(eCAM)).Length]; //카메라 이미지 
    public static BtnSize[] BtSize = new BtnSize[Enum.GetNames(typeof(DisplayButton)).Length + 1];

    public class Ch_option
    { // 비젼 채널에 필요한 데이터 
        public int Total_line;
        public double Angle;
        public int[] Line_Color = new int[MaxLine];
    }

    public static All_option AllOption = new All_option();
    public class All_option
    { // 비젼 전체 데이터 
        public Ch_option[,] ChOption = new Ch_option[DICING_.cntGroup, DICING_.cntCh];
        public int NowLine;
        public int NowCh;
        public int NowPi;
    }


    public static string[] Display = {
            "","High", "Low", "Step", "High", "Low", "Step",
            "High", "Low", "Step", "High", "Low", "Step",
            "View", "Move", "Chuck" , "Line", "mm", "Up",
            "Down"
        };
    public static void ButtonAreaInit(int width, int Height)
    { //비젼 버튼 영역 초기화 
      // 1.Y+ 고속     2.Y+ 중속     3.Y+ 티칭
      // 4.Y- 고속     5.Y- 중속     6.Y- 티칭
      // 7.X- 고속     8.X- 중속     9.X- 티칭
      //10.X+ 고속    11.X+ 중속     12.Y+ 티칭
      //13.컷표시     14.컷라인이송  15.척표시
      //16.헤어라인   17.티칭거리    18.컷라인 상승
      //19.컷라인하강
        int Button_Width = 7;
        int WidthSize = (int)width / Button_Width;
        int HightSize = (int)Height / Button_Width;
        //int BoxW = -50;
        int BoxH = -HightSize;

        #region 전체 배열중 상단 버튼
        for (int i = 1; i < Button_Width + 1; i++)
        {
            int number = 0;
            switch (i)
            {
                case 1:
                    number = 13;
                    break;
                case 2:
                    number = 14;
                    break;
                case 3:
                    number = 1;
                    break;
                case 4:
                    number = 2;
                    break;
                case 5:
                    number = 3;
                    break;
                case 7:
                    number = 15;
                    break;
            }
            if (number != 0)
            {
                if (i == 1)
                {
                    BtSize[number].cx = (int)(i * (WidthSize / 2));
                }
                else
                {
                    BtSize[number].cx = (int)((i * WidthSize) - (WidthSize / 2));
                }
                BtSize[number].cy = (int)((HightSize / 2));
                BtSize[number].x1 = (int)((BtSize[number].cx) - (WidthSize / 2));
                BtSize[number].x2 = (int)((BtSize[number].cx) + (WidthSize / 2));
                BtSize[number].y1 = (int)((BtSize[number].cy) - (HightSize / 2));
                BtSize[number].y2 = (int)((BtSize[number].cy) + (HightSize / 2));
                BtSize[number].Width = Math.Abs(BtSize[number].x2 - BtSize[number].x1);
                BtSize[number].Hight = Math.Abs(BtSize[number].y2 - BtSize[number].y1);
                BtSize[number].Caption = Display[number];
            }
        }
        #endregion

        #region 전체 배열중 하단 버튼
        for (int i = 1; i < Button_Width + 1; i++)
        {
            int number = 0;
            switch (i)
            {
                case 1:
                    number = 16;
                    break;
                case 2:
                    number = 17;
                    break;
                case 3:
                    number = 4;
                    break;
                case 4:
                    number = 5;
                    break;
                case 5:
                    number = 6;
                    break;
                case 6:
                    number = 18;
                    break;
                case 7:
                    number = 19;
                    break;
            }
            if (number != 0)
            {
                if (i == 1)
                {
                    BtSize[number].cx = (int)(i * (WidthSize / 2));
                }
                else
                {
                    BtSize[number].cx = (int)((i * WidthSize) - (WidthSize / 2));
                }
                BtSize[number].cy = (int)(Height - (HightSize / 2));
                BtSize[number].x1 = (int)((BtSize[number].cx) - (WidthSize / 2));
                BtSize[number].x2 = (int)((BtSize[number].cx) + (WidthSize / 2));
                BtSize[number].y1 = (int)((BtSize[number].cy) - (HightSize / 2));
                BtSize[number].y2 = (int)((BtSize[number].cy) + (HightSize / 2));
                BtSize[number].Width = Math.Abs(BtSize[number].x2 - BtSize[number].x1);
                BtSize[number].Hight = Math.Abs(BtSize[number].y2 - BtSize[number].y1);
                BtSize[number].Caption = Display[number];
            }
        }
        #endregion

        #region 전체 배열중 좌측 버튼
        for (int i = 1; i < Button_Width + 1; i++)
        {
            int number = 0;
            switch (i)
            {
                case 1:
                    number = 7;
                    break;
                case 2:
                    number = 8;
                    break;
                case 3:
                    number = 9;
                    break;
            }
            if (number != 0)
            {
                BtSize[number].cx = (int)((WidthSize / 2));
                BtSize[number].cy = (int)((i * HightSize) + (HightSize / 2)) - BoxH;
                BtSize[number].x1 = (int)((BtSize[number].cx) - (WidthSize / 2));
                BtSize[number].x2 = (int)((BtSize[number].cx) + (WidthSize / 2));
                BtSize[number].y1 = (int)((BtSize[number].cy) - (HightSize / 2));
                BtSize[number].y2 = (int)((BtSize[number].cy) + (HightSize / 2));
                BtSize[number].Width = Math.Abs(BtSize[number].x2 - BtSize[number].x1);
                BtSize[number].Hight = Math.Abs(BtSize[number].y2 - BtSize[number].y1);
                BtSize[number].Caption = Display[number];
            }
        }
        #endregion

        #region 전체 배열중 우측 버튼
        for (int i = 1; i < Button_Width + 1; i++)
        {
            int number = 0;
            switch (i)
            {
                case 1:
                    number = 10;
                    break;
                case 2:
                    number = 11;
                    break;
                case 3:
                    number = 12;
                    break;
            }
            if (number != 0)
            {
                BtSize[number].cx = (int)(width - (WidthSize / 2));
                BtSize[number].cy = (int)((i * HightSize) + (HightSize / 2)) - BoxH;
                BtSize[number].x1 = (int)((BtSize[number].cx) - (WidthSize / 2));
                BtSize[number].x2 = (int)((BtSize[number].cx) + (WidthSize / 2));
                BtSize[number].y1 = (int)((BtSize[number].cy) - (HightSize / 2));
                BtSize[number].y2 = (int)((BtSize[number].cy) + (HightSize / 2));
                BtSize[number].Width = Math.Abs(BtSize[number].x2 - BtSize[number].x1);
                BtSize[number].Hight = Math.Abs(BtSize[number].y2 - BtSize[number].y1);
                BtSize[number].Caption = Display[number];
            }
        }
        #endregion
    }

    static public void SetHairline_Change(double kerf)
    { //화일데이터에서 셋팅데이터 변경 
        Data[(int)eCAM.Mapping].Hairline = kerf;
        Data[(int)eCAM.Spindle1].Hairline = kerf;
        Data[(int)eCAM.Spindle2].Hairline = kerf;
        Data[(int)eCAM.MappingLow].Hairline = kerf;
    }
}

public static class MMI
{
    public static IntPtr handle;
    public static uint WM_USER_NEONTECH = 2022;
    public static int iRemoteControlUse;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr FindWindow([MarshalAs(UnmanagedType.LPStr)]string strClassName, [MarshalAs(UnmanagedType.LPTStr)]string strWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr PostMessage(IntPtr hwnd, uint wMsg, int wParam, int lParam);

    [DllImport("kernel32.dll")]
    public static extern void CloseHandle(IntPtr hObject);

    #region "MMI Remote Control 데이터 읽고 쓰기"

    static public void ReadRemoteControlData()
    {
        MMI.iRemoteControlUse = FILE_.RDInt(PATH_.RemoteControl, "DATA", "REMOTE CONTROL USE_", 1);
    }
    static public void WriteRemoteControlData()
    {
        FILE_.WRInt(PATH_.RemoteControl, "DATA", "REMOTE CONTROL USE_", MMI.iRemoteControlUse);
    }
    #endregion "MMI Remote Control 데이터 읽고 쓰기"
}