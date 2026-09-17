using LIB_.DEFINE;
using Object;
using System.IO;

public class PATH_
{
#if _7200F
    public const string sDLL                            = "[NDS-7200F ver3.0x86]";
#else
#if _7200E
    public const string sDLL                            = "[NDS-7200E ver1.0x86]";
#else
    public const string sDLL                            = "[NDS-7200E ver2.0x86]";
#endif
#endif
    public static string LOCATION = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\";

    public const string COMPANY                         = "NEONTECH";
    public const string MACHINE_NAME                    = "NDS-7200E";
    public const string EXE_NAME                        = "NDS-7200E";

    //기본 폴더 
    public const string BACKUP_FOLDER                   = "D:\\BACKUP\\";
    public static string PathStanderdRecipe             = "D:\\RecipeSystem\\";
    public static string PathSeqLog                     = "D:\\MonitoringSystem\\";
    public static string PathLog                        = "D:\\Log\\";
    public static string PathDetailLog                  = PathLog + "Detail\\";
    public static string PathIndexOffset                = PathLog + "IndexOffset\\";

    public const string STANDARD                        = "D:\\WORK\\OUTPUT\\" + COMPANY + "\\";
    public const string PROJECT                         = STANDARD + MACHINE_NAME + "\\";

    public const string DATA                            = PROJECT + "DATA\\";   // 모델(RECIPE) 파라메타 폴더

    public const string GROUP                           = DATA + "GROUP\\";     // 설비 레스피 그룹 폴더
    public const string VISION                          = DATA + "VISION\\";    // 비전(RECIPE) 파라메타 폴더
    public const string DEVICE                          = DATA + "DEVICE\\";    // 설비 다이싱 관련 레스피 그룹 폴더

    public const string SYSTEM                          = PROJECT + "SYSTEM\\"; // 공통(MACHINE) 파라메타 폴더
    public const string InfoLABEL                       = PROJECT + "LAVEL\\";  // UI 라벨 (MOTOR, IO, PARAMETER 등등 라벨) 폴더 
    public const string MCLOG                           = PROJECT + "MCLOG\\";  // 설비 로그 경로 (
    public const string LOG                             = PROJECT + "LOG\\";    // 로그 저장 폴더
    public const string IMAGE                           = PROJECT + "IMAGE\\";
    public const string IMAGE_TEST                      = PROJECT + "ImageTest\\";

    public const string ErrLOG                          = "ERRORLOG\\";
    public const string ErrDefineFoler                  = PROJECT + "ERRORDEFINE\\";
    public const string ErrDEFINE                       = PROJECT + "ERRORDEFINE\\ERRNAME.ini";     //

    //MES
    public static string PPID                           = PROJECT + "PPID\\";
    public static string LotInfo                        = PROJECT + "LOTINFO\\LOTINFO_BACKUP.txt";

    //ABS 삼성 전기 요청
    public static string EESPara                        = "D:\\EES\\";
    public static string ACS                            = EESPara + "ACS.ini";
    public static string EQP                            = EESPara + "EQP.ini";
    public static string FDC                            = EESPara + "FDC.ini";
    public static string ACSPara                        = EESPara + "ACSPARA.ini";
    public static string LogAcsPara                     = EESPara + "LOG\\";
    public static string Monitoring                     = EESPara + "MONITORING.ini";
    public static string BarTact                        = EESPara + "TactInfo.ini";

    public static string Write_Monitoring               = "";
    public static string ProcessTact                    = EESPara + "TACT\\";
    public static string LogProcessTact                 = "";

    //AI 삼성 전기 요청.
    public static string AIPara                         = PROJECT + "config.ini"; // AI 엔진이 위치한 폴더 기준으로 config.ini 파일 경로 설정
    public static bool CheckAIPara() {
        if (CMC.Is[CMC.UseAI] == (int)eUSE.Use) {
            if (!File.Exists(AIPara)) {
                CW.View(-1, CW.NotAIEngineConfigFile);
                return false;
            }
        }
        return true;
    }

    //설비 옵션 파라메타 경로
    public const string InfoMappingCamLens              = PROJECT + "INFO_MAPPING_LENS.TXT";            // 설비 맵핑 얼라인 카메라 렌즈 정보 0:LOW , 1:LOW/HIGH
    public const string InfoDicing                      = PROJECT + "INFO_DICING.TXT";                  // 설비 다이싱 선택 정보 0:ONLY DUAL , 1:SINGLE / DUAL
    public const string InfoNonContact                  = PROJECT + "INFO_NON_CONTACT.TXT";             // 논콘텍 모드 정보 0:ANALOG , 1:DIGITAL
    public const string InfoMappingCamLight             = PROJECT + "INFO_MAPPING_CAM_LIGHT.TXT";       // 맵핑 카메라 조명 정보 0:다솔 , 1:테크닉스
    public const string InfoSpindleCamCenterLight       = PROJECT + "INFO_SPINDLE_CENTER_LIGHT.TXT";    // 스핀들 카메라 센터 조명 사용 유무 0:미사용, 1:사용
    public const string InfoStageTh                     = PROJECT + "INFO_STAGE_TH.TXT";                // 다이싱 테이블 th 축 정보 0:요꼬가와 dd 엔코더 없음, 1:야스카와 dd 엔코더 사용
    public const string InfoMachineVersion              = PROJECT + "MACHINE_VERSION.TXT";              // 설비 버전 관리 
    public const string InfoTempAndPowerMeter           = PROJECT + "INFO_TEMP AND POWER METER.TXT";    // 온도계 및 전력계 통신 사용 유무 0:통신 모듈 없음, 1: 통신 모듈 있음
    public const string InfoSpindleCreshContact         = PROJECT + "INFO SPINDLE CRESH CONTACT.TXT";   // 스핀들 Y축 충돌감지 센서 접점 0:A접점, 1:B접점
    public const string InfoMachineHistory              = PROJECT + "INFO_MACHINE_HISTORY.TXT";         // 설비 이력
    public const string InfoFDCList                     = PROJECT + "FILE_FDC.TXT";                     // FDC 리스트 
    public const string InfoKerfMeasure                 = PROJECT + "INFO_KERF_MEASURE.TXT";            // KERF 측정 사용 설비 확인 (0:사용 안함, 1:사용)
    public const string InfoChangeRecipeHirlineCheck    = PROJECT + "INFO_CHECK_HAIRLINE.TXT";          // 레스피 변경 시 헤어라인 검사 기능 항시 사용 (0:SETTING 가능하게 / 1:언제나 확인 모드)
    public const string InfoMappingShutter              = PROJECT + "INFO_MAPPING_SHUTTER.TXT";         // 설비 맵핑 카메라 셔터 유무 확인 (0:없음, 1:있음)
    public const string InfoCam                         = PROJECT + "INFO_CAM.TXT";                     // 카메라 
    public const string InfoSafetyMode                  = PROJECT + "INFO_SAFETY.TXT";
    public const string InfoPowerMeter                  = PROJECT + "INFO_POWERMETER.TXT";              // 전력계 종류 0:기존, 1:gems7100(TCP)
    public const string InfoWaterCase                   = PROJECT + "INFO_WATER_CASE.TXT";              // 워터 케이스 사용 유무 (0:NOT USE 1:USE)
    public const string InfoAirCurtain                  = PROJECT + "INFO_AIR_CURTAIN.TXT";             // 테이블 에어 커튼 사용 유무 (0:NOT USE 1:USE)
    public const string InfoSpinnerSuction              = PROJECT + "INFO_SPINNER_SUCTION.TXT";         // SPINNER SUCTION 사용 유무 (0:NOT USE 1:USE)

    public const string InfoProbMeasure                 = PROJECT + "INFO_PROBE_MEASURE.TXT";

    //SYSTEM PARA(공통)
    public const string ANALOG                          = SYSTEM + "AI_V.TXT";                  // 아날로그 데이터 (T1)
    public const string MotFILE                         = SYSTEM + "AjinMotion.mot";            // 아진 MOT 데이터
    public const string BarSzie                         = SYSTEM + "BarSize.txt";
    public const string WaterOffset                     = SYSTEM + "WaterOffset.txt";
    public const string BeforeCleanTableCleanData       = SYSTEM + "BEFORE_CLEANTABLE_CLEANNING.txt"; //
    public const string InfoBlade                       = SYSTEM + "BLADELIST.csv";
    public const string COUNT                           = SYSTEM + "COUNT.TXT";                 // 현재 생산 수량 저장
    public const string CurrJOB                         = SYSTEM + "CURRJOB.TXT";               // 잡파일명.
    public const string CuttingZOffsetParaPassword      = SYSTEM + "CuttingOffsetZPara.TXT";    //컷팅 옵셋 값 저장 패스워드 
    public const string InfoDressing                    = SYSTEM + "DRESSINGLIST.csv";
    public const string Gradient                        = SYSTEM + "Gradient.txt";
    public const string InfoINPUT                       = SYSTEM + "IOInfo_In.TXT";             // 체크 IO 입력 정보
    public const string InfoOUTPUT                      = SYSTEM + "IOInfo_Out.TXT";            // 체크 IO 출력 정보
    public const string PASSWORD                        = SYSTEM + "PASSWORD.TXT";              // 로그인 패스워드
    public const string Language                        = SYSTEM + "LANGUAGE.txt";              //시스템 언어 선택
    public const string TOWERLAMP                       = SYSTEM + "LAMP.TXT";                  // 시스템 타워램프 파라메타
    public const string SOFTLIMIT                       = SYSTEM + "MTSOFT.ini";                //"SOFTLIMIT.TXT";             // 소프트 리미트 값 
    public const string COMMON                          = SYSTEM + "MCPARAMETER.ini";           //"COMMON.TXT";                // 공통 데이터
    public const string MTData                          = SYSTEM + "MTDATA.ini";              // 공통 모터 파라메타
    public const string MaxANALOG                       = SYSTEM + "MAX_AI_V.TXT";              // 아날로그 맥스 데이터
    public const string MachineName                     = SYSTEM + "MCNAME.txt";
    public const string MaxWater                        = SYSTEM + "MaxWater.txt";              // 시스템 맥스 워터 세팅 값 
    public const string InfoMSDC                        = SYSTEM + "MSDC.txt";
    public const string MSDC_LOG                        = SYSTEM + "MSDC_LOG.txt";  // MSDC 이전 확인 로그
    public const string RemoteControl                   = SYSTEM + "REMOTE_CONTROL.ini";        // MMI 원격제어 사용 유무 데이터
    public const string ResetTime                       = SYSTEM + "SPCResetTime.txt";
    public const string InfoSpinner                     = SYSTEM + "SPINNERLIST.csv";
    public const string StageBarChekVacLowLimit         = SYSTEM + "StageBarCheckVacuumLimit.txt";
    public const string MotorSkip                       = SYSTEM + "SKIP MOTOR.TXT";            // 모터 사용 스킵!
    public const string InfoBladeUseCycle               = SYSTEM + "UseBladeCycle.csv"; // 엑셀파일
    public const string InfoSlitBladeUseCyle            = SYSTEM + "UseBladeCycle_Slit.csv"; //엑셀 파일
    public const string UNIT_COLOR                      = SYSTEM + "UNIT_COLOR.TXT";            // 유닛 상태 색상
    public const string ToolUseDATA                     = SYSTEM + "USEDATA.TXT";               // 수량 저장 버퍼  
    public const string UserID                          = SYSTEM + "USERID.TXT";                // USER ID 리스트
    public const string VacLowLimit                     = SYSTEM + "VacuumLimit.txt";
    public const string Water                           = SYSTEM + "Water.txt";                 // 시스템 워터 세팅 값
    public const string OneDayCountBuff                 = SYSTEM + "OneDayCountBuffset.txt";    // 하루 생산 수량 버퍼 ! 
    public const string SpinnerVacLowLimit              = SYSTEM + "SpinnerVacLimi.txt";
    public const string Def_ChuckCleanerRepeatCnt       = SYSTEM + "ChuckCleaningInfo.txt";
    //LABEL  
#if _7200F
    public const string MTName                          = InfoLABEL + "MOTOR_NEW.csv";      //"MT.TXT";        // MOTOR 리스트
    public const string POSName                         = InfoLABEL + "MTPOSITION_NEW.csv";
#else
#if _7200E
    public const string MTName                          = InfoLABEL + "MOTOR_OLD.csv";      //"MT.TXT";        // MOTOR 리스트
    public const string POSName                         = InfoLABEL + "MTPOSITION_OLD.csv";
#else
    public const string MTName                          = InfoLABEL + "MOTOR.csv";          //"MT.TXT";        // MOTOR 리스트
    public const string POSName                         = InfoLABEL + "MTPOSITION.csv";
#endif
#endif
    public const string inputLabel                      = InfoLABEL + "INPUT.csv";          //"INPUT.TXT";     // INPUT 리스트
#if !_7200F && _7200E
    public const string outputLabel                     = InfoLABEL + "OUTPUT_OLD.csv";     //"OUTPUT.TXT";    // OUTPUT 리스트
#else
    public const string outputLabel                     = InfoLABEL + "OUTPUT.csv";         //"OUTPUT.TXT";    // OUTPUT 리스트
#endif
    
    public const string MCName                          = InfoLABEL + "MCNAME.csv";         //"MC_NAME.TXT";   // 장비 파라메타 리스트
    public const string MDName                          = InfoLABEL + "MDLNAME.csv";        //"MD_NAME.TXT";   // 모델 파라메타 리스트
    public const string AnalogName                      = InfoLABEL + "ANALOGNAME.TXT";     // 아날로그 리스트
    public const string WarningName                     = InfoLABEL + "WARNING.TXT";        // 워닝 리스트
    public const string SystemError                     = InfoLABEL + "ERRORLIST.csv";      // 시스템 에러 리스트
    public const string InterlockError                  = InfoLABEL + "INTERLOCKLIST.csv";  // 인터락 에러 리스트
    public const string WaterName                       = InfoLABEL + "WATERNAME.TXT";

    public const string LogAppEVENT                     = LOG + "APPLICATIONEVENT\\";
    public const string LogBlade                        = LOG + "BLADE\\";
    public const string LogCount                        = LOG + "COUTN\\";
    public const string LogCutMath                      = LOG + "CUTMATH\\";
    public const string LogDanger                       = LOG + "DANGER\\"; //치명적 문제 확인 로그
    public const string LogEVENT                        = LOG + "EVENT\\";
    public const string LogEXCEPTION                    = LOG + "EXCEPTION\\";
    public const string LogImage                        = LOG + "IMAGE\\";
    public const string LogLossDetail                   = LOG + "LOSSDETAIL\\";
    public const string LogProcMANUAL                   = LOG + "MANUALRUN\\";
    public const string LogMapping                      = LOG + "MAPPING\\";
    public const string LogMappingCam                   = LOG + "MAPPING CAM\\";
    public const string LogMEASURE                      = LOG + "MEASURE\\";
    public const string LogMES                          = LOG + "MES\\";
    public const string LogMotionERR                    = LOG + "MOTIONERROR\\";
    public const string LogMovingPosErr                 = LOG + "MOVE POS ERR\\";
    public const string LogMovingERR                    = LOG + "MOVINGERROR\\";
    public const string LogMovePosNotSame               = LOG + "MOVE POS NOT SAME\\";
    public const string LogFailImage                    = LOG + "NG_IMAGE\\";   // 동일함
    public const string LogSecussImage                  = LOG + "OK_IMAGE\\";   // 용량 너무 큰 나중에 자동 삭제 한달로 변경!
    public const string LogPRINTMESSAGE                 = LOG + "PRINT MESSAGE\\";
    public const string ProcesInfoData                  = LOG + "ProcessInfoData\\";    // 설비 데이터 값
    public const string LogSawingInfo                   = LOG + "SAWING INFO\\";
    public const string LogSawingData                   = LOG + "SAWING LOCATION\\";
    public const string LogRearCuttingMoving            = LOG + "SAWING MOVE\\";
    public const string LogSlitData                     = LOG + "SLITDATA\\";
    public const string LogSPC                          = LOG + "SPC\\";
    public const string LogSpindleCam                   = LOG + "SPINDLE CAM\\";
    public const string LogVisionWriteFailData          = LOG + "VISION WRITE FAIL\\";
    public const string LogWARNING                      = LOG + "WARNING\\";
    public const string LogYOffset                      = LOG + "Y OFFSET\\";
    public const string LogCenterOffset                 = LOG + "CENTER OFFSET\\";
    public const string LogRearTimeCenterOffset         = LOG + "CENTER OFFSET REAR TIEM SAVE\\";
    public const string LogLossReport                   = LOG + "LOSS REPORT\\";
    public const string LogTowerMessage                 = LOG + "TOWER MESSAGE\\";
    public const string LogACS                          = LOG + "ASC\\";
    public const string LogOneDayCount                  = LOG + "ONE DAY COUNT\\";
    public const string LogUnloadnig                    = LOG + "UNLOADING\\";
    public const string LogContact                      = LOG + "CONTACT\\";
    public const string LogMonRunDown                   = LOG + "MonRunDown\\";
    public const string LogMonRunProductOut             = LOG + "MonRunProductOut\\";
    public const string LogRemote                       = LOG + "REMOTE\\";
    public const string LogStageCenter                  = LOG + "CheckStageCenter\\";
    public const string LogMonitoring                   = LOG + "MONITORING\\";
    public const string LogGemScenario                  = LOG + "GemScenario\\";

    public static string[] aPath_DEL_LOGs = {
                                                                LogAppEVENT, LogBlade, LogCount, LogCutMath, LogDanger,
                                                                LogEVENT, LogEXCEPTION, LogImage, LogLossDetail, LogProcMANUAL, 
                                                                LogMapping, LogMappingCam, LogMEASURE, LogMotionERR, LogMovingPosErr, 
                                                                LogMovingERR, LogFailImage, LogSecussImage, LogPRINTMESSAGE, ProcesInfoData, 
                                                                LogSawingInfo, LogSawingData, LogRearCuttingMoving, LogSlitData, LogSPC, 
                                                                LogSpindleCam, LogVisionWriteFailData, LogWARNING, LogYOffset, LogCenterOffset, 
                                                                LogRearTimeCenterOffset, LogLossReport, LogMovePosNotSame, LogTowerMessage, LogACS,
                                                                LogOneDayCount, LogUnloadnig, LogContact, LogMonRunDown, LogRemote, LogMonRunProductOut,
                                                                LogStageCenter, LogMonitoring, LogGemScenario,
                                                                ProcessTact
                                                            };
    public static string[] sPath_DEL_LOGs_ONE_MONTH = {

                                                            };
    public static void MakeFolders()
    {
        if (!Directory.Exists(PathStanderdRecipe)) Directory.CreateDirectory(PathStanderdRecipe);
        if (!Directory.Exists(PathSeqLog)) Directory.CreateDirectory(PathSeqLog);
        if (!Directory.Exists(PathLog)) Directory.CreateDirectory(PathLog);
        if (!Directory.Exists(PathDetailLog)) Directory.CreateDirectory(PathDetailLog);
        if (!Directory.Exists(PathIndexOffset)) Directory.CreateDirectory(PathIndexOffset);
        if (!Directory.Exists(PROJECT)) Directory.CreateDirectory(PROJECT);
        if (!Directory.Exists(DATA)) Directory.CreateDirectory(DATA);
        if (!Directory.Exists(SYSTEM)) Directory.CreateDirectory(SYSTEM);
        if (!Directory.Exists(MCLOG)) Directory.CreateDirectory(MCLOG);
        if (!Directory.Exists(LOG)) Directory.CreateDirectory(LOG);
        if (!Directory.Exists(IMAGE_TEST)) Directory.CreateDirectory(IMAGE_TEST);
        if (!Directory.Exists(InfoLABEL)) Directory.CreateDirectory(InfoLABEL);
        if (!Directory.Exists(GROUP)) Directory.CreateDirectory(GROUP);
        if (!Directory.Exists(VISION)) Directory.CreateDirectory(VISION);
        if (!Directory.Exists(DEVICE)) Directory.CreateDirectory(DEVICE);
        if (!Directory.Exists(ErrDefineFoler)) Directory.CreateDirectory(ErrDefineFoler);
        if (!Directory.Exists(LogMEASURE)) Directory.CreateDirectory(LogMEASURE);
        if (!Directory.Exists(LogYOffset)) Directory.CreateDirectory(LogYOffset);
        if (!Directory.Exists(LogCenterOffset)) Directory.CreateDirectory(LogCenterOffset);
        if (!Directory.Exists(LogRearTimeCenterOffset)) Directory.CreateDirectory(LogRearTimeCenterOffset);
        if (!Directory.Exists(LogLossReport)) Directory.CreateDirectory(LogLossReport);
        if (!Directory.Exists(LogTowerMessage)) Directory.CreateDirectory(LogTowerMessage);
        if (!Directory.Exists(LogPRINTMESSAGE)) Directory.CreateDirectory(LogPRINTMESSAGE);
        if (!Directory.Exists(LogWARNING)) Directory.CreateDirectory(LogWARNING);
        if (!Directory.Exists(ProcesInfoData)) Directory.CreateDirectory(ProcesInfoData);
        if (!Directory.Exists(LogCount)) Directory.CreateDirectory(LogCount);
        if (!Directory.Exists(LogVisionWriteFailData)) Directory.CreateDirectory(LogVisionWriteFailData);
        if (!Directory.Exists(LogBlade)) Directory.CreateDirectory(LogBlade);
        if (!Directory.Exists(LogMapping)) Directory.CreateDirectory(LogMapping);
        if (!Directory.Exists(LogMappingCam)) Directory.CreateDirectory(LogMappingCam);
        if (!Directory.Exists(LogSpindleCam)) Directory.CreateDirectory(LogSpindleCam);
        if (!Directory.Exists(LogLossDetail)) Directory.CreateDirectory(LogLossDetail);
        if (!Directory.Exists(LogSecussImage)) Directory.CreateDirectory(LogSecussImage);
        if (!Directory.Exists(LogFailImage)) Directory.CreateDirectory(LogFailImage);
        if (!Directory.Exists(LogSlitData)) Directory.CreateDirectory(LogSlitData);
        if (!Directory.Exists(LogCutMath)) Directory.CreateDirectory(LogCutMath);
        if (!Directory.Exists(LogMovingPosErr)) Directory.CreateDirectory(LogMovingPosErr);
        if (!Directory.Exists(LogSawingData)) Directory.CreateDirectory(LogSawingData);
        if (!Directory.Exists(LogDanger)) Directory.CreateDirectory(LogDanger);
        if (!Directory.Exists(LogSawingInfo)) Directory.CreateDirectory(LogSawingInfo);
        if (!Directory.Exists(LogRearCuttingMoving)) Directory.CreateDirectory(LogRearCuttingMoving);
        if (!Directory.Exists(LogSPC)) Directory.CreateDirectory(LogSPC);
        if (!Directory.Exists(LogEXCEPTION)) Directory.CreateDirectory(LogEXCEPTION);
        if (!Directory.Exists(LogEVENT)) Directory.CreateDirectory(LogEVENT);
        if (!Directory.Exists(LogAppEVENT)) Directory.CreateDirectory(LogAppEVENT);
        if (!Directory.Exists(LogMovingERR)) Directory.CreateDirectory(LogMovingERR);
        if (!Directory.Exists(LogMotionERR)) Directory.CreateDirectory(LogMotionERR);
        if (!Directory.Exists(LogMovePosNotSame)) Directory.CreateDirectory(LogMovePosNotSame);
        if (!Directory.Exists(LogProcMANUAL)) Directory.CreateDirectory(LogProcMANUAL);
        if (!Directory.Exists(LogImage)) Directory.CreateDirectory(LogImage);
        if (!Directory.Exists(PPID)) Directory.CreateDirectory(PPID);
        if (!Directory.Exists(EESPara)) Directory.CreateDirectory(EESPara);
        if (!Directory.Exists(LogAcsPara)) Directory.CreateDirectory(LogAcsPara);
        if (!Directory.Exists(LogACS)) Directory.CreateDirectory(LogACS);
        if (!Directory.Exists(LogOneDayCount)) Directory.CreateDirectory(LogOneDayCount);
        if (!Directory.Exists(LogUnloadnig)) Directory.CreateDirectory(LogUnloadnig);
        if (!Directory.Exists(LogRemote)) Directory.CreateDirectory(LogRemote);
    }
}