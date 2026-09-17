using Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIB_.DEFINE
{
    public class CW : DATA_
    {
        public static stCONFIRM[] ConfirmUser = new stCONFIRM[100];
        public static stCONFIRM ConfirmG = new stCONFIRM();
        public static string msg;
        public static string Title;

        #region "경고상수"
        public const int JobMiss                    = 0;    // 잡파일 존재 하지 않습니다.  
        public const int ProductRemove              = 1;    // 장비내 제품제거 요청
        public const int AllHomeFail                = 2;    // 초기화 실패
        public const int ChkDoor                    = 3;    // Door Chk 실패
        public const int EndInitial                 = 4;    // 초기화 완료
        public const int ManualNotComplete          = 5;    // 매뉴얼 동작이 끝나지 않았습니다.
        public const int ManualRunFail              = 6;    // 매뉴얼 동작 중 실패 발생.
        public const int WorkEnd                    = 7;   // Work Finish ' 설정수량의 작업이 완료되었습니다.
        public const int LotEndProcess              = 8;    // LOT-END 진행 

        public const int Intk_MappingCamZMove       = 9;    //  맵핑 카메라 조그 및 피치 CW 방향 이송 전에 맵핑 카메라 셔터 오픈 상태 확인!

        public const int SafetyMode_NotManual       = 10;   // safety mode teaching 모드 전환 후 사용 하셔야 합니다.
        public const int RunningMassage_Ok          = 11;   // 로더 쉬트 2장 감지 센서 셋팅 실패 하였습니다.
        public const int SafetyMode_NotAuto         = 12;   // safety mode auto 모드 전환 후 사용 하셔야 합니다.
        public const int Intk_ExposureSp1           = 13;   // 스핀들1 EXPOSURE 인터락 
        public const int Intk_ExposureSp2           = 14;   // 스핀들2 EXPOSURE 인터락 

        public const int DryRunMode                 = 15;   // 설비 드라이-런 모드 상태 입니다. (YES : 드라이-런 구동 / NO : 정지)
        public const int SelectDryRun               = 16;   // 오버레이터 모드에서 드라이-런 구동 할 수 없습니다.
        public const int NotUseMappingCam           = 17;   // 맵핑 카메라 스킵 상태 입니다. (YES : 스킨 상태로 구동 / NO : 정지)
        public const int NotUseMappingAlign         = 18;   // 오버레이터 모드에서 맵핑 얼라인 스킵상태 구동 할 수 없습니다.
        public const int SpindleHairlineCheck       = 19;   // 맵핑 카메라와 스핀들 카메라 헤어라인 확인 후 진행 하셔야 합니다. 

        public const int ChuckNonResultInterlock    = 20;   // 척-논 콘텍 결과값 인터락 피치 오버 됨!
        public const int BladeUseCycleCheckFail     = 21;   // 블레이드 사용 주기 확인 바랍니다. (레스피와 파라메타 서로 일치하지 않습니다.)

        public const int NotUseSpindle1             = 22;   // 스핀들1 사용 할 수 없습니다. 현재 스핀들1 Y축 또는 Z축 모터 스킵 상태 입니다. 
        public const int NotUseSpindle2             = 23;   // 스핀들2 사용 할 수 없습니다. 현재 스핀들2 Y축 또는 Z축 모터 스킵 상태 입니다. 
        public const int SkipCleaner                = 24;   // 클리너 사용 할 수 없습니다. 현재 노즐 모터와 스피너 모터 스킵 상태입니다. 
        public const int SkipLDStacker              = 25;   // 로더 스태커축 미사용 선택 되어 있어 구동 할 수 없습니다. 모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다.
        public const int SkipULDStacker             = 26;   // 언로더 스태커축 미사용 선택 되어 있어 구동 할 수 없습니다. 모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다.
        public const int SkipAlign                  = 27;   // 맵핑 얼라인축 미사용 선택 되어 있어 구동 할 수 없습니다. 모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다.
        public const int SkipLDPicker               = 28;   // 로더 피커축 미사용 선택 되어 있어 구동 할 수 없습니다. 모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다.
        public const int SkipULDPicker              = 29;   // 언로더 스태커축 미사용 선택 되어 있어 구동 할 수 없습니다. 모터 스킵 상태 미활성화 후 다시 진행 하셔야 합니다.
        public const int SkipStage1                 = 30;   // 작업 테이블 1 사용 할 수 없습니다. 현재 작업테이블1 X축 또는 T축 모터 스킵 상태 입니다.
        public const int SkipStage2                 = 31;   // 작업 테이블 2 사용 할 수 없습니다. 현재 작업테이블1 X축 또는 T축 모터 스킵 상태 입니다.
        public const int QualityChipSizeInspection  = 32;   // Quality - ChipSizeInspection 설비 확인 바랍니다.

        public const int NotAIEngineConfigFile      = 33;   // ai engine config.ini file does not exist. not available. 사용할 수 없습니다. 
        public const int AIEngineProcessImageFiled  = 34;   // ai 엔지 프로세스 이미지 실패 - add ai return error message 

        public const int BladeThicknessCheckNG      = 35;   // 현재 장착되어 있는 블레이드 상태 확인 (블레이드 두께 일치 하지 않습니다.)

        public const int BladeUseCycleParaNotMatch  = 36;   // 


        // ↓↓↓↓↓↓↓↓↓↓↓↓  여기부터 프로젝트별 경고선언
        public const int LoadStack_Empty            = 50;   // Loading Stack Sheet Empty  // 공급스택 쉬트 없음 -> // 
        public const int RunningMassage             = 51;   // 런닝 중 메세지 물어봄.
        
        public const int CuttingLineInspection      = 52;   // 컷팅 라인 검사
        public const int JobCancelStage1            = 53;   // STAGE1 JOB CANCEL ! (Restart after stage1 vacuum off)
        public const int JobCancelStage2            = 54;   // STAGE2 JOB CANCEL ! (Restart after stage2 vacuum off)
        
        public const int ULDStackerDonwUpFail       = 55;   // 언로더 스태커 OPEN-CYCLE 동작 실패 
        public const int LDPkr_SheetVanish          = 56;   // 쉬트 중간에 사라짐 (T:다시 확인 후 진행 / F:쉬트 다시 공급) 
        public const int ULDPkr_SheetVanish         = 57;   // 쉬트 중간에 사라짐 (T:다시 확인 후 진행 / F:쉬트 다시 공급)

        public const int CLEANER_SheetVanish        = 58;   // 클린 작업 진행 쉬트 사라짐 (T:다시 확인 후 진행 / F:쉬트 제거 (클린 작업 취소))
        public const int Sheet_Vanish               = 59;   // 쉬트 사라짐 (로더 피커/언로더 피커/스테이즈1,2/스피너 테이블 진공 센서 확인) (YES:쉬트 유무 다시 확인 / NO:쉬트 없음)
        public const int StageSheetCheck            = 60;   // 스테이즈 쉬트 플레이스 전 스테이즈 진공 감지 됨 (테이블 확인 바랍니다.)
        public const int StageAngleSpecOut          = 61;   // 테이블 첫번째/두번째 얼라인 마크 th 값 스팩 오버 됨!
        public const int SlitMeasureResultFail      = 62;   // 소재 측정시 0값과 같거나 작은 값이 측정 되었습니다 !
        public const int CleanerTableBarCheck       = 63;   // 클리너 테이블 소재 있다고 판단함 테이블 위에 소재 제거 하십시오!
        public const int LDPkrPreAlignFail          = 64;   //"프리 얼라인 에러 발생 ! (Yes : 재검사 / No : 다음 동작 진행)";  
        public const int PickUpCleanerTableFail     = 65;   //"스피너 테이블 쉬트 픽업 실패" + ETC.NewLine + "(YES = 다시 픽업 / NO = 스피너 테이블 쉬트 제거 후 스피너 테이블 진공 출력 OFF 후 진행)" 
        public const int SawingDistance             = 66;   // 다이싱 거리값 오류 발생 다이싱 파라메타 거리 값 확인 또는 얼라인 마크 1/2포인트 위치 확인 필요합니다. 
        public const int ReCheckLoadingBar          = 67;   // 로더 스태커 상부 바 유무 센서 감지 못했는데 픽업 진행 하려고 함. 스태커 상부 바 센서 상태 확인 바랍니다.!
        #endregion "경고상수"

        public static void Ini() {
            for (int i = 0; i < ConfirmUser.Length; i++) {
                ConfirmUser[i].useable = false;
                ConfirmUser[i].process = false;
            }
        }

        public static void Set(int iThread, int num, bool bState) {
            ConfirmUser[num].useable = bState;
            ConfirmUser[num].thread = iThread;
            bWF = true;
        }
        public static void View(int iThread, int num) {
            ConfirmUser[num].useable = true;
            ConfirmUser[num].thread = iThread;
            bWF = true;
        }
        public static void View(int iThread, int num, string msg) {
            ConfirmUser[num].msg = msg;
            ConfirmUser[num].useable = true;
            ConfirmUser[num].thread = iThread;
            bWF = true;
        }
        public static void View(int iThread, int num, bool TypeOk, bool AfterReset, string msg) {
            ConfirmUser[num].msg = msg;
            ConfirmUser[num].TypeOk = TypeOk;
            ConfirmUser[num].AfterReset = AfterReset;
            ConfirmUser[num].useable = true;
            ConfirmUser[num].thread = iThread;
            bWF = true;
        }
        public static void View(int iThread, int num, int SelectAxis, int group, int channal, bool centerOffset = false, bool lowCam = false) {
            ConfirmUser[num].Group = group;
            ConfirmUser[num].Channal = channal;
            ConfirmUser[num].MoveAxisX = SelectAxis;
            ConfirmUser[num].MoveAxisT = SelectAxis == CM.TableX1 ? CM.TableT1 : CM.TableT2;
            ConfirmUser[num].MoveAxisY = CM.AlignY;
            ConfirmUser[num].MoveOK = true;
            ConfirmUser[num].CenterOffsetMark = centerOffset;
            ConfirmUser[num].LowCam = lowCam;
            ConfirmUser[num].useable = true;
            ConfirmUser[num].thread = iThread;
            bWF = true;
        }
        public static void View(int iThread, int num, int SelectAxisX, int SelectAxisY, int group, int channal, bool centerOffset = false, bool lowCam = false) {
            ConfirmUser[num].Group = group;
            ConfirmUser[num].Channal = channal;
            ConfirmUser[num].MoveAxisX = SelectAxisX;
            ConfirmUser[num].MoveAxisT = SelectAxisX == CM.TableX1 ? CM.TableT1 : CM.TableT2;
            ConfirmUser[num].MoveAxisY = SelectAxisY;
            ConfirmUser[num].MoveOK = true;
            ConfirmUser[num].CenterOffsetMark = centerOffset;
            ConfirmUser[num].LowCam = lowCam;
            ConfirmUser[num].useable = true;
            ConfirmUser[num].thread = iThread;
            bWF = true;
        }
    }

    public class CE : DATA_
    {
        public const int Cnt = 1000; // 설비 에러 버퍼 개수.
        public const int Intk = 1000; // 설비 인터락 버퍼 개수.
        public const int RecErr = 10;   // 에러 기록 DB를 위한 변수.

        public static string[] Name = new string[Cnt];
        public static string[] ErrTitle_1 = new string[Cnt];
        public static string[] ErrTitle_2 = new string[Cnt];
        public static string[] IntkName = new string[Intk];

        public static string[] NameKr = new string[Cnt];
        public static string[] NameEn = new string[Cnt];

        public static string editErrName = string.Empty;
        public static string editErrTitle_1 = string.Empty;
        public static string editErrTitle_2 = string.Empty;

        static public int[] MMI_COLOR = new int[Cnt];
        static public bool[] var = new bool[Cnt];
        static public bool[] Intrk = new bool[Cnt];

        public static bool[] Is = new bool[Cnt];
        public static bool[] bINTRK = new bool[Intk];
        public static stErrInfo[] ErrINFO = new stErrInfo[Cnt];

        public static short[] EMO = new short[] { eEMO_1, eEMO_2, eEMO_3, eEMO_4 };
        public static short[] DOOR = new short[] { eFrameDoor_1, eFrameDoor_2, eFrameDoor_3, eFrameDoor_4, eFrameDoor_5, eFrameDoor_6, eFrameDoor_7 };
        public static short[] SpindleDoor = new short[] { eSpindle_RightDoor, eSpindle_LeftDoor, eSpindle_DoorFwdFail };
        public static short[] AEAR = new short[] { };
        public static short[] TRIP = new short[] { eUPSPowerTip, eSp1_CPTip, eSp2_CPTip, eServo1_CPTip, eServo2_CPTip, eServo3_CPTip, eStepping_CPTip, eFAN_CPTip };
        public static short[] AIR = new short[] { eDriveAir, eBlowAir1, eBlowAir2, eSpindleAir, ePickerAir };
        public static short[] MC = new short[] { eSp1_MCPowerFail, eSp2_MCPoewrFail, eServo1_MainPowerFail, eServo2_MainPowerFail };
        public static short[] MaxAir = new short[] { eMaxDriverAir, eMaxBlowAir1, eMaxBlowAir2, eMaxSpindleAir, eMaxPickerAir };
        public static short[] Leak = new short[] { emsLeakSensor_RearSide, emsLeakSensor_StageWater, emsLeakSensor_Stage1Under, emsLeakSensor_Rear, emsLeakSensor_Stage2Under, emsLeakSensor_Spinner };

        public static int eMTEnd;
        public const int eMTBegin = 0;
        public const int eMTGap = 10;
        #region "모션 에러 정의"
        public const int eLimitP        = 0;    // +LIMIT(CW) ERROR
        public const int eLimitM        = 1;    // -LIMIT(CCW) ERROR
        public const int eNotHome       = 2;    // 원점 복귀 미실시 (원점 실행)
        public const int eCmdActNotSame = 3;    // CMD/ACT 값 불일치
        public const int eNotStop       = 4;    // 모터 정지 안됨
        public const int eTimeOver      = 5;    // 이동시간 초과 ERROR
        public const int eSVOff         = 6;    // SV-OFF 됨
        public const int eALARM         = 7;    // 서보알람
        public const int eMotMOVE       = 8;    // MOTOR MOVE ERROR
        public const int eHOME          = 9;    // HOME SEARCH ERROR
        #endregion "모션 에러 정의"

        //0~210까지는 모터 관련 알람임으로 300부터 시작함.//
        public const int eErrBegin          = 300; //시스템 에러 시작 번호
        #region "시스템 에러 정의"
        public const int ePreRunPgm                 = Cnt - 1; // ' 프로그램 다중실행중
        public const int eAllHOME                   = Cnt - 2; // 장비 초기화 도중 에러 발생.
        public const int eNotAllHOME                = Cnt - 3; // 장비 초기화 안되어 있음.

        public const int eEMO_1                         = eErrBegin + 0;    //EMO 1 눌림 (X0000)
        public const int eEMO_2                         = eErrBegin + 1;    //EMO 2 눌림 (X0001)
        public const int eEMO_3                         = eErrBegin + 2;    //EMO 3 눌림 (X0002)
        public const int eEMO_4                         = eErrBegin + 3;    //EMO 4 눌림 (X0003)
        public const int eHandlerPower                  = eErrBegin + 4;    //핸들러 전원 상태 확인 (X0004)
        public const int eSp1_MCPowerFail               = eErrBegin + 5;   // 스핀들 1 전원 차단됨 (X000C)
        public const int eSp2_MCPoewrFail               = eErrBegin + 6;   // 스핀들 2 전원 차단됨 (X000D)
        public const int eServo1_MainPowerFail          = eErrBegin + 7;   // 서보팩 1 전원 차단됨 (X000A)
        public const int eServo2_MainPowerFail          = eErrBegin + 8;   // 서보팩 2 전원 차단됨 (XOOOB)
        public const int eMaxSpindleAir                 = eErrBegin + 9;   // 설비 스핀들 에어 맥스값 오버
        public const int eMaxPickerAir                  = eErrBegin + 10;   // 설비 피커 에어 맥스값 오버
        public const int eUPSPowerTip                   = eErrBegin + 11;   // UPS 전원 ELCB 끊어짐. (X0100)
        public const int eSp1_CPTip                     = eErrBegin + 12;   // 스핀들 1 전원 CP 끊어짐. (X0101)
        public const int eSp2_CPTip                     = eErrBegin + 13;   // 스핀들 2 전원 CP 끊어짐. (X0102)
        public const int eServo1_CPTip                  = eErrBegin + 14;   // 서보 드리이버 전원 CP 끊어짐. (X0103)
        public const int eServo2_CPTip                  = eErrBegin + 15;   // 서보 드라이버 전원 CP 끊어짐. (X0104)
        public const int eServo3_CPTip                  = eErrBegin + 16;   // 서보 드라이버 전원 CP 끊어짐. (X0105)
        public const int eStepping_CPTip                = eErrBegin + 17;   // 스탭핑 드라이버 전원 CP 끊어짐. (X0106)
        public const int eFAN_CPTip                     = eErrBegin + 18;   // 팬 전원 CP 끊어짐. (X0107)
        public const int eDriveAir                      = eErrBegin + 19;   // 설비 드라이브 에어 다운 
        public const int eBlowAir1                      = eErrBegin + 20;   // 설비 블로우 에어1 다운
        public const int eBlowAir2                      = eErrBegin + 21;   // 설비 블로우 에어2 다운
        public const int eSpindleAir                    = eErrBegin + 22;   // 설비 스핀들 에어 다운
        public const int eBlowAir3                      = eErrBegin + 23;   // 설비 블로우 에어3 다운
        public const int eMaxDriverAir                  = eErrBegin + 24;   // 설비 드라이브 에어 맥스값 오버
        public const int eMaxBlowAir1                   = eErrBegin + 25;   // 설비 블로우 에러1 맥스값 오버
        public const int eMaxBlowAir2                   = eErrBegin + 26;   // 설비 블로우 에러2 맥스값 오버
        public const int eFrameDoor_1                   = eErrBegin + 27;   // 프레임 도어 1번 열림 (X0200)
        public const int eFrameDoor_2                   = eErrBegin + 28;   // 프레임 도어 2번 열림 (X0201)
        public const int eFrameDoor_3                   = eErrBegin + 29;   // 프레임 도어 3번 열림 (X0202)
        public const int eFrameDoor_4                   = eErrBegin + 30;   // 프레임 도어 4번 열림 (X0203)
        public const int eFrameDoor_5                   = eErrBegin + 31;   // 프레임 도어 5번 열림 (X0204)
        public const int eFrameDoor_6                   = eErrBegin + 32;   // 프레임 도어 6번 열림 (X0205)
        public const int eFrameDoor_7                   = eErrBegin + 33;   // 프레임 도어 7번 열림 (X0206)
        public const int eSpindle_LeftDoor              = eErrBegin + 34;   // 스핀들 도어 왼쪽 열림 (X0207)
        public const int eSpindle_RightDoor             = eErrBegin + 35;   // 스핀들 도어 오른쪽 열림 (X0208)
        public const int eSpindle_DoorFwdFail           = eErrBegin + 36;   // 스핀들 도어락 실린더 전진 실패 (X0209)
        public const int eSpindle_DoorBwdFail           = eErrBegin + 37;   // 스핀들 도어락 실린더 후진 실패 (X020A)
        public const int ePickerAir                     = eErrBegin + 38;   // 설비 피커 에어 다운
        public const int eLDPkrFilmCheck1Fail           = eErrBegin + 39;   // 로더 피커 소재진공 감지 하지 못 했습니다. X0212 센서 확인 바랍니다.
        public const int eULDPkrFilmCheck1Fail          = eErrBegin + 40;   // 언로더 피커 필름 감지 센서 감지 실패 (X020E)
        public const int eSp1_NCSCoverOpenFail          = eErrBegin + 41;   // 스핀들 1 논-콘텍 커버 열림 실패 (X0300)
        public const int eSp1_NCSCoverCloseFail         = eErrBegin + 42;   // 스핀들 1 논-콘텍 커버 닫힘 실패 (X0301)
        public const int eSp1_WheelCoverOpenFail        = eErrBegin + 43;   // 스핀들 1 휠 커버 열림 실패 (X0302)
        public const int eSp1_WheelCoverCloseFail       = eErrBegin + 44;   // 스핀들 1 휠 커버 닫힘 실패 (X0303)
        public const int eSp1_DicingNozzleWaterFail     = eErrBegin + 45;   // 스핀들1 다이싱 노즐 유랑 알람 (X030D)
        public const int eSp1_BladeCleanWaterFail       = eErrBegin + 46;   // 스핀들1 블레이드 클린 유랑 알람 (X030E)
        public const int eSp1_CoolingWaterFail          = eErrBegin + 47;   // 스핀들1 냉각수 유랑 알람 (X030F)
        public const int eSp2_NCSCoverOpenFail          = eErrBegin + 48;   // 스핀들 2 논-콘텍 커버 열림 실패 (X0400)
        public const int eSp2_NCSCoverCloseFail         = eErrBegin + 49;   // 스핀들 2 논-콘텍 커버 닫힘 실패 (X0401)
        public const int eSp2_WheelCoverOpenFail        = eErrBegin + 50;   // 스핀들 2 휠 커버 열림 실패 (X0402)
        public const int eSp2_WheelCoverCloseFail       = eErrBegin + 51;   // 스핀들 2 휠 커버 닫힘 실패 (X0403)
        public const int eSp1_CoolingWaterMax_Fail      = eErrBegin + 52;   // 스핀들1 냉각수 유량 맥스 알람
        public const int eSp2_CoolingWaterMax_Fail      = eErrBegin + 53;   // 스핀들2 냉각수 유량 맥스 알람 
        public const int eSp1_BladeCleanWaterMax_Fail   = eErrBegin + 54;   // 스핀들1 블레이드 클린 유량 맥스 알람 
        public const int eSp2_BladeCleanWaterMax_Fail   = eErrBegin + 55;   // 스핀들2 블레이드 클린 유량 맥스 알람
        public const int eSp2_DicingNozzleWaterFail     = eErrBegin + 56;   // 스핀들2 다이싱 노즐 유랑 알람 (X040D)
        public const int eSp2_BladeCleanWaterFail       = eErrBegin + 57;   // 스핀들2 블레이드 클린 유랑 알람(X040E)
        public const int eSp2_CoolingWaterFail          = eErrBegin + 58;   // 스핀들2 냉각수 유랑 알람 (X040F)
        public const int eCam1_ShutterFwdFail           = eErrBegin + 59;   // 카메라 1번 셔터 전진 실패 (X0500)
        public const int eCam1_ShutterBwdFail           = eErrBegin + 60;   // 카메라 1번 셔터 후진 실패 (X0501)
        public const int eCam2_ShutterFwdFail           = eErrBegin + 61;   // 카메라 2번 셔터 전진 실패 (X0503)
        public const int eCam2_ShutterBwdFail           = eErrBegin + 62;   // 카메라 2번 셔터 후진 실패 (X0504)
        public const int eSp1_DicingNozzleWaterMax_Fail = eErrBegin + 63;   // 스핀들1 다이싱 노즐 유량 맥스 알람 
        public const int eSp2_DicingNozzleWaterMax_Fail = eErrBegin + 64;   // 스핀들2 다이싱 노즐 유량 맥스 알람
        public const int eLDStacker_TopCheckFail        = eErrBegin + 65;   // 로더 스태커 TOP 필름 감지 실패 (X0508) 
        public const int eSpinnerUpFail                 = eErrBegin + 66;   // 스피너 테이블 실린더 상승 실패 (X050C) 
        public const int eSpinnerDnFail                 = eErrBegin + 67;   // 스피너 테이블 실린더 하강 실패 (X050D)
        public const int eULDStacker_BtmCheckTimeOver   = eErrBegin + 68;   // 언로더 스태커 하부 센서 감지 타임아웃 알람
        public const int eULDStacker_TopCheckTimeOver   = eErrBegin + 69;   // 언로더 스태커 상부 센서 감지 타임 아수 알람
        public const int eULDStacker_MoveTimeOver       = eErrBegin + 70;  // 언로더 스태커 모터 이송 타임 오버 되었습니다.
        public const int eSpinnerThFirstPositionFail    = eErrBegin + 71;  // 스피너 TH축 초기 위치 이송 중에 에러 발생 하였습니다. 리셋 후 다시 실행 하세요.
        public const int eThisknessMeasuremetFail       = eErrBegin + 72;  // 두께 측정 한장 이상 감지됨 로더 피커 확인 후 피커에 쉬트 있으면 제거 하셔야 합니다.
        public const int eStage1TopPatternMatchingFail  = eErrBegin + 73;  // 작업테이블1 쉬트 상부 마크 매칭 실패 하였습니다. 위치 다시 등록 후 실행 하셔야 합니다.
        public const int sStage2TopPatternMatchingFail  = eErrBegin + 74;  // 작업테이블2 쉬트 상부 마크 매칭 실패 하였습니다. 위치 다시 등록 후 실행 하셔야 합니다.         
        public const int eStage1BtmPatternMatchingFail  = eErrBegin + 75;  // 작업테이블1 쉬트 하부 마크 매칭 실패 하였습니다. 위치 다시 등록 후 실행 하셔야 합니다.
        public const int sStage2BtmPatternMatchingFail  = eErrBegin + 76;  // 작업테이블2 쉬트 하부 마크 매칭 실패 하였습니다. 위치 다시 등록 후 실행 하셔야 합니다.         
        public const int sStage1TopLastMarkMatchingFail = eErrBegin + 77;  // 작업테이블1 상부 마지막 마크 매칭 실패 하였습니다. 채널 위칭 확인 후 다시 실행 하십시오.
        public const int sStage1BtmLastMarkMatchingFail = eErrBegin + 78;  // 작업테이블1 하부 마지막 마크 매칭 실패 하였습니다. 채널 위칭 확인 후 다시 실행 하십시오.
        public const int sStage2TopLastMarkMatchingFail = eErrBegin + 79;  // 작업테이블2 상부 마지막 마크 매칭 실패 하였습니다. 채널 위칭 확인 후 다시 실행 하십시오.
        public const int sStage2BtmLastMarkMatchingFail = eErrBegin + 80;  // 작업테이블2 하부 마지막 마크 매칭 실패 하였습니다. 채널 위칭 확인 후 다시 실행 하십시오.
        public const int ePreAlignFail                  = eErrBegin + 81;  // 프리얼라인 실패 하였습니다. 중간에 자재 사라짐!
        public const int eStage1VacuumOver              = eErrBegin + 82;  // 스테이지1번 진공압력 이상에러 진공상태를 체크후 재 시작하시오
        public const int eStage2VacuumOver              = eErrBegin + 83;  // 스테이지2번 진공압력 이상에러 진공상태를 체크후 재 시작하시오
        public const int sStage1TopLastMarkLimitOver    = eErrBegin + 84;  // 작업테이블1 상부 마지막 마크 옵셋리미트를 벗어났습니다. 채널 위치 확인 후 다시 실행 하십시오.
        public const int sStage1BtmLastMarkLimitOver    = eErrBegin + 85;  // 작업테이블1 하부 마지막 마크 옵셋리미트를 벗어났습니다. 채널 위치 확인 후 다시 실행 하십시오.
        public const int sStage2TopLastMarkLimitOver    = eErrBegin + 86;  // 작업테이블2 상부 마지막 마크 옵셋리미트를 벗어났습니다. 채널 위치 확인 후 다시 실행 하십시오.
        public const int sStage2BtmLastMarkLimitOver    = eErrBegin + 87;  // 작업테이블2 하부 마지막 마크 옵셋리미트를 벗어났습니다. 채널 위치 확인 후 다시 실행 하십시오.
        public const int eCleanVacuumOver               = eErrBegin + 88;  // 클리너 진공압력 이상에러 진공상태를 체크후 재 시작하시오
        public const int eCleanerTableVacOn             = eErrBegin + 89;  // 클리너 테이블 진공 OFF 안되어 있습니다. 클리너 테이블 진공 OFF 하시고 실행 하십시오.
        public const int eULDPkrVacOn                   = eErrBegin + 90;  // 언로더 피커 진공 OFF 안되어 있습니다. 언로더 피커 진공 OFF 하시고 실행 하십시오. 
        public const int sMainSpindleAirErr             = eErrBegin + 91;  // 메인 스핀들에어 에러
        public const int sSp1LifeOver                   = eErrBegin + 92;  // 스핀들1 수명 도달. 교체하시오
        public const int sSp2LifeOver                   = eErrBegin + 93;  // 스핀들2 수명 도달. 교체하시오
        public const int MappingCam_ShutterClose        = eErrBegin + 94;  // 맵핑 카메라 셔터 클로우즈 실패 하였습니다.
        public const int MappingCam_ShutterOpen         = eErrBegin + 95;  // 맵핑 카메라 셔터 오픈 실패 하였습니다.
        public const int WaterCaseDoorCheck             = eErrBegin + 96;   // 워터 케이스 도어 열려 있습니다.
        public const int WaterCaseLock                  = eErrBegin + 97;   // 워터 케이스 도어 락 실패 하였습니다.
        public const int WaterCaseUnlock                = eErrBegin + 98;   // 워터 케이스 도어 언락 실패 하였습니다.

        public const int ULDPkrUp                       = eErrBegin + 99;   // 언로더 피커 마그네틱 실린더 업 실패 하였습니다. 
        public const int ULDPkrDn                       = eErrBegin + 100;  // 언로더 피커 마그네틱 실린더 다운 실패 하였습니다. 

        //ARRAY
        public static int[] CamShutterFwd                   = { eCam1_ShutterFwdFail, eCam2_ShutterFwdFail };
        public static int[] CamShutterBwd                   = { eCam1_ShutterBwdFail, eCam2_ShutterBwdFail };
        public static int[] NCSCoverOpen                    = { eSp1_NCSCoverOpenFail, eSp2_NCSCoverOpenFail };
        public static int[] NCSCoverClose                   = { eSp1_NCSCoverCloseFail, eSp2_NCSCoverCloseFail };
        public static int[] WheelCoverOpen                  = { eSp1_WheelCoverOpenFail, eSp2_WheelCoverOpenFail };
        public static int[] WheelCoverClose                 = { eSp1_WheelCoverCloseFail, eSp2_WheelCoverCloseFail };
        public static int[] SpindleBladeCleanWater          = { eSp1_BladeCleanWaterFail, eSp2_BladeCleanWaterFail };
        public static int[] SpindleBladeCleanMaxWater       = { eSp1_BladeCleanWaterMax_Fail, eSp2_BladeCleanWaterMax_Fail };
        public static int[] SpindleDicingNozzleWater        = { eSp1_DicingNozzleWaterFail, eSp2_DicingNozzleWaterFail };
        public static int[] SpinldeDicingNozzleMaxWater     = { eSp1_DicingNozzleWaterMax_Fail, eSp2_DicingNozzleWaterMax_Fail };
        public static int[] StageVacFail                    = { eStage1VacuumOver, eStage2VacuumOver };
        public static int[] StageTopMatchingFail            = { eStage1TopPatternMatchingFail, sStage2TopPatternMatchingFail };
        public static int[] StageBtmMatchingFail            = { eStage1BtmPatternMatchingFail, sStage2BtmPatternMatchingFail };
        public static int[] StageTopLastMarkMatchingFail    = { sStage1TopLastMarkMatchingFail, sStage2TopLastMarkMatchingFail };
        public static int[] StageTopLastMarkLimitOver       = { sStage1TopLastMarkLimitOver, sStage2TopLastMarkLimitOver };
        public static int[] StageBtmLastMarkMatchingFail    = { sStage1BtmLastMarkMatchingFail, sStage2BtmLastMarkMatchingFail };
        public static int[] StageBtmLastMarkLimitOver       = { sStage1BtmLastMarkLimitOver, sStage2BtmLastMarkLimitOver };
        public static int[] SpindleCoolingWaterFail         = { eSp1_CoolingWaterFail, eSp2_CoolingWaterFail };
        public static int[] SpindleCoolinWaaterMaxFail      = { eSp1_CoolingWaterMax_Fail, eSp2_CoolingWaterMax_Fail };
        #endregion "시스템 에러 정의"

        public const int eEMSBegin = eErrBegin + 200; // 인터락 에러 시작 번호 (300 + 200)
        #region "인터락 에러 정의"
        public const int emsLDPkrLDStackerNotMove               = eEMSBegin + 0;    // 로더 피커 Y축 로더 스택커 픽업 위치로 이송 할 수 없습니다. 언로더 피커 Z축 대기 위치로 이송 후 다시 진행 하셔야 합니다.
        public const int emsLDPkrZNotReady                      = eEMSBegin + 1;    // 로더 피커 Y축 구동 할 수 없습니다. 로더 피커 Z축 대기 위치로 이송 후 다시 진행 하셔야 합니다.
        public const int emsULDPkrZNotReady                     = eEMSBegin + 2;    // 언로더 피커 Y축 구동 할 수 없습니다. 언로더 피커 Z축 대기 위치로 이송 후 다시 진행 하셔야 합니다.
        public const int emsSp1ZNotReady                        = eEMSBegin + 3;    // 스핀들1 Y축 구동 할 수 없습니다. 스핀들 1번 Z축 대기 위치로 이송 후 다시 진행 하셔야 합니다.
        public const int emsSp2ZNotReady                        = eEMSBegin + 4;    // 스핀들2 Y축 구동 할 수 없습니다. 스핀들 2번 Z축 대기 위치로 이송 후 다시 진행 하셔야 합니다.
        public const int emsLDStckerNotLoading                  = eEMSBegin + 5;    // 로딩 피커 다운 되어 있을 때 로딩 스태커 로딩 할 수 없습니다. 
        public const int emsULDStckerNotUnloading               = eEMSBegin + 6;    // 언로딩 피커 다운 되어 있을 때 언로딩 스태커 언로딩 할 수 없습니다. 
        public const int emsLDPreAlignPos                       = eEMSBegin + 7;    // 현재 로더 피커 프리얼라인 위치에 있어 언로더 피커 언로딩 스태커 다운 할 수 없습니다.
        public const int emsLDStage1Pos                         = eEMSBegin + 8;    // 현재 로더 피커 작업테이블 1 위치에 있어 언로더 피커 작업 테이블 1 다운 할 수 없습니다.
        public const int emsLDStage2Pos                         = eEMSBegin + 9;    // 현재 로더 피커 작업테이블 2 위치에 있어 언로더 피커 작업 테이블 2 다운 할 수 없습니다.
        public const int emsULDULDStackerPos                    = eEMSBegin + 10;   // 언로더 피커 언로딩 스태커 위치에서 피커 Z축 대기 위치에 있지 않습니다. 로더 피커 구동 할 수 없습니다.
        public const int emsULDStage1Pos                        = eEMSBegin + 11;   // 언로더 피커 작업 테이블 1 위치에서 피커 Z축 대기 위치에 있지 않습니다. 로더 피커 구동 할 수 없습니다.
        public const int emsULDStage2Pos                        = eEMSBegin + 12;   // 언로더 피커 작업 테이블 2 위치에서 피커 Z축 대기 위치에 있지 않습니다. 로더 피커 구동 할 수 없습니다.
        public const int emsSp1NotRdy_NotMoveStage              = eEMSBegin + 13;   // 스핀들1 대기 위치에 있어야 스핀들1 작업 테이블 1번 또는 2번 위치로 이송 할 수 있습니다.
        public const int emsSp1NotMoveStage2Center              = eEMSBegin + 14;   // 스핀들2 작업테이블 2번 위치 부근에 있어서 스핀들1 작업 테이블 2번 위치로 이송 할 수 없습니다.
        public const int emsSp2NotRdy_NotMoveStage              = eEMSBegin + 15;   // 스핀들1 대기 위치에 있어야 스핀들2 작업 테이블 1번 또는 2번 위치로 이송 할 수 없습니다.
        public const int emsSp2NotMoveStage1Center              = eEMSBegin + 16;   // 스핀들1 작업테이블 1번 위치 부근에 있어서 스핀들2 작업 테이블 1번 위치로 이송 할 수 없습니다. 
        public const int emsStage1NotReady                      = eEMSBegin + 17;   // 작업테이블 1번 대기/로딩/언로딩 위치로 이송하시려면 로더 피커또는 언로더 피커 대기 위치에 있어야 이송 가능합니다.
        public const int emsStage2NotReady                      = eEMSBegin + 18;   // 작업테이블 2번 대기/로딩/언로딩 위치로 이송하시려면 로더 피커또는 언로더 피커 대기 위치에 있어야 이송 가능합니다.
        public const int emsSp1ZNotRdy_NotMoveSt1Center         = eEMSBegin + 19;   // 작업테이블 1번 스핀들 센터 위치로 이송 하시려면 스핀들 Z축 대기 위치에 있어야 합니다.
        public const int emsSp1ZnotRdy_NotMoveSt2Center         = eEMSBegin + 20;   // 작업테이블 2번 스핀들1 센터 위치로 이송 하시려면 스핀들 Z축 대기 위치에 있어야 합니다.    
        public const int emsPkrZNotRdy_NotMoveSt1               = eEMSBegin + 21;   // 작업테이블 1 구동 할 수 없습니다. 피커 Z축 대기 위치에 있어야 합니다.
        public const int emsStage2NotMoveMappingPosToLoadingPos = eEMSBegin + 22;   // 작업테이블 2 구동 할 수 없습니다. 피커 Z축 대기 위치에 있어야 합니다.
        public const int emsStage1NotMoveSpindlePosToMappingPos = eEMSBegin + 23;   // 작업테이블 1 맵핑 얼라인 위치에서 스핀들 작업 위치로 이송 할 수 없습니다. 스핀들 Z축 대기 위치에 있어야 합니다.
        public const int emsStage2NotMoveSpindlePosToMappingPos = eEMSBegin + 24;   // 작업테이블 2 맵핑 얼라인 위치에서 스핀들 작업 위치로 이송 할 수 없습니다. 스핀들 Z축 대기 위치에 있어야 합니다.
        public const int emsNozzleNotReady                      = eEMSBegin + 25;   // 노즐 대기 위치에 있지 않습니다. 대기 위치로 보내주세요.
        public const int emsSpinnerNotDown                      = eEMSBegin + 26;   // 스피너 테이블 실린더 다운 상태에 있지 않습니다. 실린더 다운해 주세요.
        public const int emsSpinnerNotUp                        = eEMSBegin + 27;   // 언로더 피커 Z축 대기 위치에 있어야 스피너 테이블 실린더 상승 할 수 있습니다.
        public const int emsULDPkrNotCleanerPickAndPlace        = eEMSBegin + 28;   // 클리너 존에 내려놓거나 잡아가려면 클리너 테이블 실린더 업 상태여야 합니다.
        public const int emsSpindle1NotNonConteckDownMove       = eEMSBegin + 29;   // 스핀들1 축 논-콘텍 다운 하시려면 논-콘텍 커버 열려 있어야 합니다.
        public const int emsSpindle2NotNonConteckDownMove       = eEMSBegin + 30;   // 스핀들2 축 논-콘텍 다운 하시려면 논-콘텍 커버 열려 있어야 합니다.
        public const int emsChkSpindleCrashSensor               = eEMSBegin + 31;   // 스핀들 Y축 충돌 센서 감지되었습니다. 스핀들 Y축 위치 및 충돌 센서 확인 바랍니다.
        public const int emsChkLDPkrYHome                       = eEMSBegin + 32;   // 로더 피커 Y축 홈 동작 시 피커 Z축 높이가 너무 낮습니다. Z축 대기 위치로 이송 후 홈 동작 바랍니다.
        public const int emsChkULDPkrYHome                      = eEMSBegin + 33;   // 언로더 피커 Y축 홈 동작 시 피커 Z축 높이가 너무 낮습니다. Z축 대기 위치로 이송 후 홈 동작 바랍니다.
        public const int emsChkSpindle1YHome                    = eEMSBegin + 34;   // 스핀들1 Y축 홈 동작 시 스핀들1 Z축 높이가 너무 낮습니다. Z축 대기 뒤이로 이송 후 홈 동작 바랍니다.
        public const int emsChkSpindle2YHome                    = eEMSBegin + 35;   // 스핀들2 Y축 홈 동작 시 스핀들1 Z축 높이가 너무 낮습니다. Z축 대기 뒤이로 이송 후 홈 동작 바랍니다.
        public const int emsSpindle1_RunFail                    = eEMSBegin + 36;   // 스핀들1 런닝 할 수 있는 조건이 아닙니다. 스핀들 락에어 OFF 하셔야합니다.
        public const int emsSpindle2_RunFail                    = eEMSBegin + 37;   // 스핀들2 런닝 할 수 있는 조건이 아닙니다. 스핀들 락에어 OFF 하셔야합니다.
        public const int emsSP1_RunningOverTime                 = eEMSBegin + 38;   // 스핀들1 런닝 후 RPM 도달 시간 오버 됨. 스핀들 회전 상태 확인 바랍니다.
        public const int emsSP2_RunningOverTime                 = eEMSBegin + 39;   // 스핀들2 런닝 후 RPM 도달 시간 오버 됨. 스핀들 회전 상태 확인 바랍니다.
        public const int emsSP1NonContactFail                   = eEMSBegin + 40;   // 스핀들1 논-콘텍 실패 하였습니다. 다시 실행 하십시오.
        public const int emsSP2NonContactFail                   = eEMSBegin + 41;   // 스핀들2 논-콘텍 실패 하였습니다. 다시 실행 하십시오.
        public const int emsSPNonContactFail                    = eEMSBegin + 42;   // 스핀들 논-콘텍 실패 하였습니다. 다시 실행 하십시오.
        public const int emsStage1BreackDownAlarm               = eEMSBegin + 43;   // 작업테이블 1 단선 알람 
        public const int emsStage2BreackDownAlarm               = eEMSBegin + 44;   // 작업테이블 2 단선 알람 
        public const int emsStage1ChuckContackFullCount         = eEMSBegin + 45;   // 작업 테이블 1 척-콘텍 카운터 완료 되었습니다. 리셋 후 다시 실행하셔야 합니다.
        public const int emsStage2ChuckContackFullCount         = eEMSBegin + 46;   // 작업 테이블 2 척-콘텍 카운터 완료 되었습니다. 리셋 후 다시 실행하셔야 합니다.
        public const int emsSp1CarbonBrushAlarm                 = eEMSBegin + 47;   // 스핀들1 카본 브러쉬 알람
        public const int emsSp2CarbonBrushAlarm                 = eEMSBegin + 48;   // 스핀들2 카본 브러쉬 알람
        public const int emsSpindleCarbonBrushAlarm             = eEMSBegin + 49;   // 스핀들1/2 카본 브러쉬 알람
        public const int emsSP1NonContactSensorAlarm            = eEMSBegin + 50;   // 스핀들1 논콘텍 센서 오염되었습니다. 확인 바랍니다.
        public const int emsSP2NonContactSensorAlarm            = eEMSBegin + 51;   // 스핀들2 논콘텍 센서 오염되었습니다. 확인 바랍니다.
        public const int emsSPNonContactSensorAlarm             = eEMSBegin + 52;   // 논콘텍 센서 오염되었습니다. 확인 바랍니다.
        public const int emsSP1Z_NonContactCurverCrash          = eEMSBegin + 53;   // 스핀들 대기 위치에 있어야 논콘텍 커버 OPEN 하거나 CLOSE 할 수 있습니다. 
        public const int emsSP2Z_NonContactCurverCrash          = eEMSBegin + 54;   // 스핀들 대기 위치에 있어야 논콘텍 커버 OPEN 하거나 CLOSE 할 수 있습니다. 
        public const int emsSP1Z_ChuckContactDownPosFial        = eEMSBegin + 55;   // 스핀들1 척-콘텍 인터락 다운위치까지 도달하였는데 콘텍 하지 못했습니다.
        public const int emsSP2Z_ChuckContactDownPosFial        = eEMSBegin + 56;   // 스핀들2 척-콘텍 인터락 다운위치까지 도달하였는데 콘텍 하지 못했습니다.
        public const int emsSP1Z_NonContactResultOverF          = eEMSBegin + 57;   // 스핀들1 논콘텍 이전 값과 현재 논콘텍 값 최대 결과값 편차가 허용치를 벗어납니다. 
        public const int emsSP2Z_NonContactResultOverF          = eEMSBegin + 58;   // 스핀들2 논콘텍 이전 값과 현재 논콘텍 값 최대 결과값 편차가 허용치를 벗어납니다.  
        public const int emsSP1Z_NonContactResultOverR          = eEMSBegin + 59;   // 스핀들1 논콘텍 이전 값과 현재 논콘텍 값 최소 결과값 편차가 허용치를 벗어납니다. 
        public const int emsSP2Z_NonContactResultOverR          = eEMSBegin + 60;   // 스핀들2 논콘텍 이전 값과 현재 논콘텍 값 최소 결과값 편차가 허용치를 벗어납니다.  
        public const int emsSP1Z_NonContact12Over               = eEMSBegin + 61;   // 스핀들1 논콘텍 1,2 회 결과값이 허용치를 벗어납니다. 
        public const int emsSP2Z_NonContact12Over               = eEMSBegin + 62;   // 스핀들2 논콘텍 1,2 회 결과값이 허용치를 벗어납니다.  
        public const int emsSp1NcsCoverOpen                     = eEMSBegin + 63;   // 스핀들1 NCS 커버가 열려 있습니다. NCS 커버 닫고 진행하셔야 합니다. 
        public const int emsSp2NcsCoverOpen                     = eEMSBegin + 64;   // 스핀들2 NCS 커버가 열려 있습니다. NCS 커버 닫고 진행하셔야 합니다.
        public const int emsStage1JobCancel_StageVacNotOff      = eEMSBegin + 65;   // 테이블1 소재 제거 후 진공 off 하셔야 합니다. 
        public const int emsStage2JobCancel_StageVacNotOff      = eEMSBegin + 66;   // 테이블2 소재 제거 후 진공 off 하셔야 합니다.
        public const int emsStage1DicingDistanceZero            = eEMSBegin + 67;   // 테이블1 소재 컷팅 거리 0이거나 0값보다 작음.
        public const int emsStage2DicingDistanceZero            = eEMSBegin + 68;   // 테이블2 소재 컷팅 거리 0이거나 0값보다 작음.
        public const int emsStage1DicingSpeedZero               = eEMSBegin + 69;   // 테이블1 소재 컷팅 속도 0이거나 0값보다 작음.
        public const int emsStage2DicingSpeedZero               = eEMSBegin + 70;   // 테이블2 소재 컷팅 속도 0이거나 0값보다 작음.
        public const int emsSp1BladeStateNotUse                 = eEMSBegin + 71;   // 스핀들1 블레이드 상태 new 상태에서 구동 할 수 없습니다. 논-콘텍 진행 후 다시 진행 하십시오.
        public const int emsSp2BladeStateNotUse                 = eEMSBegin + 72;   // 스핀들2 블레이드 상태 new 상태에서 구동 할 수 없습니다. 논-콘텍 진행 후 다시 진행 하십시오.
        public const int emsSp1ComPort                          = eEMSBegin + 73;   // 스핀들1 통신 상태 확인 바랍니다. 중간에 통신 끊어짐 발생!
        public const int emsSp2ComPort                          = eEMSBegin + 74;   // 스핀들2 통신 상태 확인 바랍니다. 중간에 통신 끊어짐 발생!
        public const int emsSp1Stage1BladeStateNotUse           = eEMSBegin + 75;   // 스핀들1 브레이드 상태 new 상태에서 구동 할 수 없습니다. 스테이즈 1 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsSp2Stage1BladeStateNotUse           = eEMSBegin + 76;   // 스핀들2 브레이드 상태 new 상태에서 구동 할 수 없습니다. 스테이즈 1 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsSp1Stage2BladeStateNotUse           = eEMSBegin + 77;   // 스핀들1 브레이드 상태 new 상태에서 구동 할 수 없습니다. 스테이즈 2 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsSp2Stage2BladeStateNotUse           = eEMSBegin + 78;   // 스핀들2 브레이드 상태 new 상태에서 구동 할 수 없습니다. 스테이즈 2 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsOvercutSp1Stage1BladeStateNotUse    = eEMSBegin + 79;   // 과절단 확인 진행 전 스핀들1/스테이즈1 브레이드 상태 new 상태 구동 할 수 없습니다. 스테이즈 1 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsOvercutSp2Stage1BladeStateNotUse    = eEMSBegin + 80;   // 과절단 확인 진행 전 스핀들2/스테이즈1 브레이드 상태 new 상태에서 구동 할 수 없습니다. 스테이즈 1 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsOvercutSp1Stage2BladeStateNotUse    = eEMSBegin + 81;   // 과절단 확인 진행 전 스핀들1/스테이즈2 브레이드 상태 new 상태에서 구동 할 수 없습니다. 스테이즈 2 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsOvercutSp2Stage2BladeStateNotUse    = eEMSBegin + 82;   // 과절단 확인 진행 전 스핀들2/스테이즈2 브레이드 상태 new 상태에서 구동 할 수 없습니다. 스테이즈 2 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsOvercutSp12Stage1BladeStateNotUse   = eEMSBegin + 83;   // 과절단 확인 진행 전 스핀들 1/2 스테이즈1 브레이드 상태 NEW 상태에서 구동 할 수 없습니다. 스테이즐 1 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsOvercutSp12Stage2BladeStateNotUse   = eEMSBegin + 84;   // 과절단 확인 진행 전 스핀들 1/2 스테이즈2 브레이드 상태 NEW 상태에서 구동 할 수 없습니다. 스테이즐 2 척-콘텍 진행 후 다시 진행 하십시오.
        public const int emsStage1OvercutCheck                  = eEMSBegin + 85;   // 스테이즈1 과절단 확인 알람 발생 하였습니다. 척-콘텍 다시 실행 하시고 진행 하셔야합니다.
        public const int emsStage2OvercutCheck                  = eEMSBegin + 86;   // 스테이즈2 과절단 확인 알람 발생 하였습니다. 척-콘텍 다시 실행 하시고 진행 하셔야합니다.
        public const int emsNonContactSp1CwLimitSensing         = eEMSBegin + 87;   // 논-콘텍 진행 중 스핀들 Z1축 리미트 센서 감지 되어 Z축 상승합. 논-콘텍 END 위치에서 +리미트 센서 상태 확인 바랍니다.  
        public const int emsNonContactSp2CwLimitSensing         = eEMSBegin + 88;   // 논-콘텍 진행 중 스핀들 Z2축 리미트 센서 감지 되어 Z축 상승합. 논-콘텍 END 위치에서 +리미트 센서 상태 확인 바랍니다.  
        public const int emsNonContactZAxisCwLimitSensing       = eEMSBegin + 89;   // 논-콘텍 진행 중 스핀들 Z축 리미트 센서 감지 되어 Z축 상승합. 논-콘텍 END 위치에서 +리미트 센서 상태 확인 바랍니다.  
        public const int emsSpinnerTableVacOn                   = eEMSBegin + 90;   // 스피너 테이블 진공 출력 OFF 하셔야 합니다.
        public const int emsStage1VacOn                         = eEMSBegin + 91;   // 작업 테이블1 진공 출력 OFF 하셔야 합니다.
        public const int emsStage2VacOn                         = eEMSBegin + 92;   // 작업 테이블2 진공 출력 OFF 하셔야 합니다.
        public const int emsSp1Sp2Interlock_Sp1Err              = eEMSBegin + 93;   // 스핀들 1/2 구동 위치가 서로 충돌 조건 입니다. 위치 확인 바랍니다.
        public const int emsSp1Sp2Interlock_Sp2Err              = eEMSBegin + 94;   // 스핀들 1/2 구동 위치가 서로 충돌 조건 입니다. 위치 확인 바랍니다.
        public const int emsSp1InterlockMaxPosOver              = eEMSBegin + 95;   // 스핀들 1 구동 맥스 인터락 위치 보다 큽니다. 위치 확인 바랍니다.
        public const int emsSp2InterlockMaxPosOver              = eEMSBegin + 96;   // 스핀들 2 구동 맥스 인터락 위치 보다 큽니다. 위치 확인 바랍니다.
        public const int emsSp1ContectPosInterlockMaxOver       = eEMSBegin + 97;   // 스핀들1 척콘텍 위치 이송 중 구동 맥스 인터락 위치 보다 큼. 콘텍 카운터 확인 바랍니다.
        public const int emsSp2ContectPosInterlockMaxOver       = eEMSBegin + 98;   // 스핀들2 척콘텍 위치 이송 중 구동 맥스 인터락 위치 보다 큼. 콘텍 카운터 확인 바랍니다.
        public const int emsSp1Sp2ContectposInterlock_Sp1Err    = eEMSBegin + 99;   // 스핀들1 척콘텍 위치 이송 중 스핀들 1/2 구동 위치가 서로 충돌 조건 입니다. 위치 확인 바랍니다.
        public const int emsSp1Sp2ContectposInterlock_Sp2Err    = eEMSBegin + 100;  // 스핀들2 척콘텍 위치 이송 중 스핀들 1/2 구동 위치가 서로 충돌 조건 입니다. 위치 확인 바랍니다.
        public const int emsLaserMeasureMaxThicknessSpecOver    = eEMSBegin + 101;  // 레이져 두께 측정값 최대값 스팩 오버 됨 다시 측정 합니다. 스테이즈 상태 확인 바랍니다.
        public const int emsLaserMeasureMinThicknessSpecOver    = eEMSBegin + 102;  // 레이져 두께 측정값 최소값 스팩 오버 됨 다시 측정 합니다. 스테이즈 상태 확인 바랍니다.
        public const int emsULDPkrPicUpBeforeCheckingFail       = eEMSBegin + 103;  // 언로더 피커 픽업 전 자재 유무 센서 감지되어 있습니다. 피커 상태 확인 바랍니다.
        public const int emsLeakSensor_StageWater               = eEMSBegin + 104;  // 설비 누수 발생 하였습니다. X010B LEAK SENSOR 1 (STAGE WATER TABLE)
        public const int emsLeakSensor_Stage1Under              = eEMSBegin + 105;  // 설비 누수 발생 하였습니다. X010C LEAK SENSOR 2 (X1 UNDER)
        public const int emsLeakSensor_Rear                     = eEMSBegin + 106;  // 설비 누수 발생 하였습니다. X010D LEAK SENSOR 3 (STAGE REAR)
        public const int emsLeakSensor_Stage2Under              = eEMSBegin + 107;  // 설비 누수 발생 하였습니다. X010E LEAK SENSOR 4 (X2 UNDER)
        public const int emsLeakSensor_RearSide                 = eEMSBegin + 108;  // 설비 누수 발생 하였습니다. X010A LEAK SENSOR 0 (STAGE REAR SIDE)
        public const int emsLeakSensor_Spinner                  = eEMSBegin + 109;  // 설비 누수 발생 하였습니다. X010F LEAK SENSOR 5 (SPINNER TABLE)
        public const int emsSp1ZNotMove_NCSCoverNotOpen         = eEMSBegin + 110;  // 스핀들 1 Z축 구동 할 수 업습니다. NCS 커버 오픈 되어 있지 않습니다. 
        public const int emsSp2ZNotMove_NCSCoverNotOpen         = eEMSBegin + 111;  // 스핀들 2 Z축 구동 할 수 업습니다. NCS 커버 오픈 되어 있지 않습니다. 
        public const int emsSp1ZNotMove_WheelCoverNotOpen       = eEMSBegin + 112;  // 스핀들 1 Z축 구동 할 수 업습니다. 휠 커버 오픈 되어 있지 않습니다. 
        public const int emsSp2ZNotMove_WheelCoverNotOpen       = eEMSBegin + 113;  // 스핀들 2 Z축 구동 할 수 업습니다. 휠 커버 오픈 되어 있지 않습니다. 
        public const int emsMutiCuttingParaSettingFail          = eEMSBegin + 114;  // 멀티 컷 등록 오류 TOTAL CUTTING 수량과 멀티 컷 등록 수량 일치하지 않습니다. 
        public const int emsULDPkrYNotMoveCleanerTableZPosDown  = eEMSBegin + 115;  // 언로더 피커 Y축 구동 할 수 없습니다. 언로더 피커 Z축 바 크린 위치보다 낮게 있습니다. 대기 위치로 이송 후 다시 진행 하셔야 합니다. // 25.0117 HK.PARK 추가 바 클린에서 할때 하강 위치에서 바로 이송하려고
        public const int emsSafetyModeStateChecking             = eEMSBegin + 116;  // 설비 구동 중이는 safety mode auto 상태로 전환 하셔야 합니다 !
        public const int emsCheckStage1SawingDistance           = eEMSBegin + 117;  // 작업 테이블1 다이싱 거리 측정 값 오류 발생 하였습니다. 다이싱 거리 파라메타 확인 및 얼라인 마크 1/2포인트 확인 바랍니다. 
        public const int emsCheckStage2SawingDistance           = eEMSBegin + 118;  // 작업 테이블2 다이싱 거리 측정 값 오류 발생 하였습니다. 다이싱 거리 파라메타 확인 및 얼라인 마크 1/2포인트 확인 바랍니다. 
        public const int emsSp1InverterError                    = eEMSBegin + 119;  // 스핀들1 인버터 에러 발생 하였습니다. 인버터 상태 확인 바랍니다.
        public const int emsSp2InverterError                    = eEMSBegin + 120;  // 스핀들2 인버터 에러 발생 하였습니다. 인버터 상태 확인 바랍니다.
        public const int emsStage1MarkOffsetFail                = eEMSBegin + 121;  // 작업 테이블1 얼라인 마크 센터 x/y 옵셋 검사 실패.
        public const int emsStage2MarkOffsetFail                = eEMSBegin + 122;  // 작업 테이블1 얼라인 마크 센터 x/y 옵셋 검사 실패.
        public const int emsStage1Bar3PointAngleFail            = eEMSBegin + 123;  // 작업 테이블1 소재 3점 90도 앵글 스팩 오버 되었습니다. 
        public const int emsStage2Bar3PointAngleFail            = eEMSBegin + 124;  // 작업 테이블2 소재 3점 90도 앵글 스팩 오버 되었습니다. 
        public const int emsStage1LastPointAngleFail            = eEMSBegin + 125;  // 작업 테이블1 3/4포인트 앵글 값 오버 되었습니다.
        public const int emsStage2LastPointAngleFail            = eEMSBegin + 126;  // 작업 테이블2 3/4포인트 앵글 값 오버 되었습니다.
        public const int emsNonContactSensorSearchingFail       = eEMSBegin + 127;  // 논 콘텍 센서 감지 이송 중 센서 감지 못하였습니다. 다시 논콘텍 진행 해야 합니다. 

        public const int emsLDPkZNotPicLDStackerPos             = eEMSBegin + 128;  // 로더 피커 Z축 로더 스태커에서 픽업 할 수 없습니다. 로더 피커 Y축 로더 스태커 위치에 있는지 확인 바랍닏다.
        public const int emsLDPkZNotPlcStage1Pos                = eEMSBegin + 129;  // 로더 피커 Z축 작업 테이블1 플레이스 할 수 없습니다. 로더 피커 Y축 작업 테이블1 위치에 있는지 확인 바랍니다. 
        public const int emsLDPkZNotPlcStage2Pos                = eEMSBegin + 130;  // 로더 피커 Z축 작업 테이블2 플레이스 할 수 없습니다. 로더 피커 Y축 작업 테이블2 위치에 있는지 확인 바랍니다. 
        public const int emsLDPkZNotPlcStage1LDPos              = eEMSBegin + 131;  // 로더 피커 Z축 작업 테이블1 플레이스 할 수 없습니다. 작업 테이블1 X축 로더 위치에 있는지 확인 바랍니다. 
        public const int emsLDPkZNotPlcStage2LDPos              = eEMSBegin + 132;  // 로더 피커 Z축 작업 테이블2 플레이스 할 수 없습니다. 작업 테이블2 X축 로더 위치에 있는지 확인 바랍니다. 
        public const int emsLDPkrZNotPlcULDPkrYStage1           = eEMSBegin + 133;  // 로더 피커 Z축 작업 테이블1 플레이스 할 수 없습니다. 언로더 피커 Y축 작업 테이블1 위치에 존재 합니다.
        public const int emsLDPkrZNotPlcULDPkrYStage2           = eEMSBegin + 134;  // 로더 피커 Z축 작업 테이블2 플레이스 할 수 없습니다. 언로더 피커 Y축 작업 테이블2 위치에 존재 합니다.

        public const int emsULDPkZNotPicStage1Pos               = eEMSBegin + 135;  // 언로더 피커 Z축 작업 테이블1 픽업 할 수 없습니다. 언로더 피커 Y축 작업 테이블1 픽업 위치에 있는지 확인 바랍니다.
        public const int emsULDPkZNotPicStage2Pos               = eEMSBegin + 136;  // 언로더 피커 Z축 작업 테이블2 픽업 할 수 없습니다. 언로더 피커 Y축 작업 테이블2 픽업 위치에 있는지 화인 바랍니다.
        public const int emsULDPkZNotPicStage1ULDPos            = eEMSBegin + 137;  // 언로더 피커 Z축 작업 테이블1 픽업 할 수 없습니다. 작업 테이블1 X축 언로더 위치에 있는지 확인 바랍니다. 
        public const int emsULDPkZNotPicStage2ULDPos            = eEMSBegin + 138;  // 언로더 피커 Z축 작업 테이블2 픽업 할 수 없습니다. 작업 테이블2 X축 언로더 위치에 있는지 확인 바랍니다. 
        public const int emsULDPkZNotPicPlcCleanerPos           = eEMSBegin + 139;  // 언로더 피커 Z축 클리너 테이블 픽앤 플레이스 할 수 없습니다. 언로더 피커 클리너 테이블 위치에 있는지 확인 바랍니다.
        public const int emsULDPkZNotPlcULDStacker              = eEMSBegin + 140;  // 언로더 피커 Z축 언로더 스태커 플레이스 할 수 없습니다. 언로더 피커 Y축 언로더 스태커 위치에 있는지 확인 바랍니다.
        public const int emsULDPkrZNotPicLDPkrYStage1           = eEMSBegin + 141;  // 언로더 피커 Z축 작업 테이블1 픽업 할 수 없습니다. 로더 피커 Y축 작업 테이블1 위치에 존재 합니다. 
        public const int emsULDPkrZNotPicLDPkrYStage2           = eEMSBegin + 142;  // 언로더 피커 Z축 작업 테이블2 픽업 할 수 없습니다. 로더 피커 Y축 작업 테이블2 위치에 존재 합니다. 
        public const int emsULDPkrZNotPlcLDPkrULDStacker        = eEMSBegin + 143;  // 언로더 피커 Z축 언로더 스태커 플레이스 할 수 없습니다. 로더 피커 Y축 언로더 스태커 위치에 존재 합니다.

        public const int emsStage1SpZ1_PosOverCutData           = eEMSBegin + 144;  // 작업테이블1번에서 스핀들1 z축 다이싱 다운 위치가 척-콘텍 위치보다 큽니다. 콘텍 확인 바랍니다.
        public const int emsStage1SpZ2_PosOverCutData           = eEMSBegin + 145;  // 작업테이블1번에서 스핀들2 z축 다이싱 다운 위치가 척-콘텍 위치보다 큽니다. 콘텍 확인 바랍니다. 
        public const int emsStage2SpZ1_PosOverCutData           = eEMSBegin + 146;  // 작업테이블2번에서 스핀들1 z축 다이싱 다운 위치가 척-콘텍 위치보다 큽니다. 콘텍 확인 바랍니다.
        public const int emsStage2SpZ2_PosOverCutData           = eEMSBegin + 147;  // 작업테이블2번에서 스핀들1 z축 다이싱 다운 위치가 척-콘텍 위치보다 큽니다. 콘텍 확인 바랍니다.

        public const int emsPreAlignFail                        = eEMSBegin + 148;  // 프리얼라인 싶패하였습니다.

        public const int emsStage1PicUpFail                     = eEMSBegin + 149;  // 언로더 피커 작업테이블1에서 바 픽업 실패 하였습니다. 다시 픽업 진행.
        public const int emsStage2PicUpFail                     = eEMSBegin + 150;  // 언로더 피커 작업테이블2에서 바 픽업 실패 하였습니다. 다시 픽업 진행.

        public const int emsSpinnerSheetVanish                  = eEMSBegin + 151;  // 스피너 테이블 진공값 다운되었습니다. 소재 유무 다시 확인.

        public const int emsLDPkrPicUpFail                      = eEMSBegin + 152;  // 로드 피커 픽업 실패. X020C LOADING PICKER MATERIAL CHECK #1 계속 감지 되어 있습니다.
        public const int emsULDPkrPicUpFail                     = eEMSBegin + 153;  // 언로드 피커 픽업 전 소재 감시 센서 ON 되어 있음. X020E UNLOADING PICKER MATERIAL CHECK #1

        public const int emsSpinnerTableHomingFail              = eEMSBegin + 154;  // 스피너테이블 홈 진행 응답 시간 오버되었습니다. 스피너 테이블 상태 확인 후 다시 진행 하셔야 합니다. 

        public const int emsNotInputImageFolder                 = eEMSBegin + 155;  // [AI ENGINE] INPUT IMAGE FOLDER 존재 하지 않습니다. 'D:\\grabber1\\' 폴더 없습니다. 확인 필요.
        public const int emsNotInputImageFile                   = eEMSBegin + 156;  // [AI ENGINE] INPUT IMAGE 폴더 안에 이미지 파일 존재 하지 않습니다. 'D:\\grabber1\\' 이미지 유무 확인 필요.
        public const int emsEdgeDL_CreateFiled                  = eEMSBegin + 157;  // [AI ENGINE] EdgeDL 생성 실패 하였습니다. 

        //ARRAY
        public static int[] emsStageNotReady                    = { emsStage1NotReady, emsStage2NotReady };
        public static int[] emsStageNotMoveMappingToLoadingPos  = { emsPkrZNotRdy_NotMoveSt1, emsStage2NotMoveMappingPosToLoadingPos };
        public static int[] emsStageNotMoveSpindleToMappingPos  = { emsStage1NotMoveSpindlePosToMappingPos, emsStage2NotMoveSpindlePosToMappingPos };
        public static int[] emsStageNotSpindleCenter            = { emsSp1ZNotRdy_NotMoveSt1Center, emsSp1ZnotRdy_NotMoveSt2Center };
        public static int[] emsSpindleZNotReady                 = { emsSp1ZNotReady, emsSp2ZNotReady };
        public static int[] emsSpindleNotNonConteckDown         = { emsSpindle1NotNonConteckDownMove, emsSpindle2NotNonConteckDownMove };
        public static int[] emsSpNotRdy_NotMoveStage            = { emsSp1NotRdy_NotMoveStage, emsSp2NotRdy_NotMoveStage };
        public static int[] emsSpindleNotStagePos               = { emsSp1NotMoveStage2Center, emsSp2NotMoveStage1Center };
        public static int[] emsNCSCoverCrash                    = { emsSP1Z_NonContactCurverCrash, emsSP2Z_NonContactCurverCrash };
        public static int[] emsStageChuckContackFullcount       = { emsStage1ChuckContackFullCount, emsStage2ChuckContackFullCount };
        public static int[] emsSPRunningOverTime                = { emsSP1_RunningOverTime, emsSP2_RunningOverTime };
        public static int[] emsSpindleRunFail                   = { emsSpindle1_RunFail, emsSpindle2_RunFail };
        public static int[] emsStageBreackDown                  = { emsStage1BreackDownAlarm, emsStage2BreackDownAlarm };
        public static int[] emsSpindleChuckContackDownFail      = { emsSP1Z_ChuckContactDownPosFial, emsSP2Z_ChuckContactDownPosFial };
        public static int[] emsNonContackAlarm                  = { emsSP1NonContactSensorAlarm, emsSP2NonContactSensorAlarm, emsSPNonContactSensorAlarm };
        public static int[] emsSpindleZNonContact12Over         = { emsSP1Z_NonContact12Over, emsSP2Z_NonContact12Over };
        public static int[] emsStageDicingDistanceZero          = { emsStage1DicingDistanceZero, emsStage2DicingDistanceZero };
        public static int[] emsStageDicingSpeedZero             = { emsStage1DicingSpeedZero, emsStage2DicingSpeedZero };
        public static int[] emsSpZNonContactResultOverF         = { emsSP1Z_NonContactResultOverF, emsSP2Z_NonContactResultOverF };
        public static int[] emsSpZNonContactResultOverR         = { emsSP1Z_NonContactResultOverR, emsSP2Z_NonContactResultOverR };
        public static int[] emsOvercutSpStage1BladeStateNotUse  = { emsOvercutSp1Stage1BladeStateNotUse, emsOvercutSp2Stage1BladeStateNotUse };
        public static int[] emsOvercutSpStage2BladeStateNotUse  = { emsOvercutSp1Stage2BladeStateNotUse, emsOvercutSp2Stage2BladeStateNotUse };
        public static int[] emsOvercutSp12StageBladeStateNotUse = { emsOvercutSp12Stage1BladeStateNotUse, emsOvercutSp12Stage2BladeStateNotUse };
        public static int[] emsStageOvercutCheck                = { emsStage1OvercutCheck, emsStage2OvercutCheck };
        public static int[] emsNonContactCwLimitSensing         = { emsNonContactSp1CwLimitSensing, emsNonContactSp2CwLimitSensing };
        public static int[] emsNonContactFail                   = { emsSP1NonContactFail, emsSP2NonContactFail };
        public static int[] emsStageVacOn                       = { emsStage1VacOn, emsStage2VacOn };
        public static int[] emsSpCarbonBrushAlarm               = { emsSp1CarbonBrushAlarm, emsSp2CarbonBrushAlarm };
        public static int[] emsCheckSawingDistance              = { emsCheckStage1SawingDistance, emsCheckStage2SawingDistance };
        public static int[] emsInverterError                    = { emsSp1InverterError, emsSp2InverterError };
        public static int[] emsMarkOffsetFail                   = { emsStage1MarkOffsetFail, emsStage2MarkOffsetFail };
        public static int[] emsBar3PointAngleFail               = { emsStage1Bar3PointAngleFail, emsStage2Bar3PointAngleFail };
        public static int[] emsLastPointAngleFail               = { emsStage1LastPointAngleFail, emsStage2LastPointAngleFail };
        public static int[] emsLDPkZNotPlcStage1                = { emsLDPkZNotPlcStage1Pos, emsLDPkZNotPlcStage1LDPos, emsLDPkrZNotPlcULDPkrYStage1 };
        public static int[] emsLDPkZNotPlcStage2                = { emsLDPkZNotPlcStage2Pos, emsLDPkZNotPlcStage2LDPos, emsLDPkrZNotPlcULDPkrYStage2 };
        public static int[] emsULDPkZNotPicStage1               = { emsULDPkZNotPicStage1Pos, emsULDPkZNotPicStage1ULDPos, emsULDPkrZNotPicLDPkrYStage1 };
        public static int[] emsULDPkZNotPicStage2               = { emsULDPkZNotPicStage2Pos, emsULDPkZNotPicStage2ULDPos, emsULDPkrZNotPicLDPkrYStage2 };
        public static int[] emsULDPkZNotPicPlcCleaner           = { emsULDPkrNotCleanerPickAndPlace, emsULDPkZNotPicPlcCleanerPos };
        public static int[] emsULDPkZNotPlcULD                  = { emsULDPkZNotPlcULDStacker, emsULDPkrZNotPlcLDPkrULDStacker };

        public static int[] emsStageSpZ1_PosOverCutData             = { emsStage1SpZ1_PosOverCutData, emsStage2SpZ1_PosOverCutData };
        public static int[] emsStageSpZ2_PosOverCutData             = { emsStage1SpZ2_PosOverCutData, emsStage2SpZ2_PosOverCutData };

        public static int[] emsSpZNotMove_NCSCoverNotOpen = { emsSp1ZNotMove_NCSCoverNotOpen, emsSp2ZNotMove_NCSCoverNotOpen };

        public static int[] emsStagePicUpFail = { emsStage1PicUpFail, emsStage2PicUpFail };
        #endregion "인터락 에러 정의"

        #region >> FUNCTION
        public static string GetName(int iERR)
        {
            try
            {
                string sERR = Name[iERR];
                return sERR;
            }
            catch (Exception ex) { LogWR_.SaveLogException("mUTIL -> GET_ERROR_NAME", ex); }
            return "";
        }
        public static string GetTitle1(int iERR)
        {
            try
            {
                string sERR = ErrTitle_1[iERR];
                return sERR;
            }
            catch (Exception ex) { LogWR_.SaveLogException("mUTIL -> GET_ERROR_TITLE_1", ex); }
            return "";
        }
        public static string GetTitle2(int iERR)
        {
            try
            {
                string sERR = ErrTitle_2[iERR];
                return sERR;
            }
            catch (Exception ex) { LogWR_.SaveLogException("mUTIL -> GET_ERROR_TITLE_2", ex); }
            return "";
        }
        public static void OnMessage(int Num, string Message, int Delay = 100)
        {
            Name[Num] = Message;
            Is[Num] = true;
            CDO.StopAcMotor();
            UTIL_.DELAY(Delay);
        }
        public static void OnExcept(string message, int delay = 100)
        {
            int eNUM = Cnt;
            Name[eNUM] = message;
            Is[eNUM] = true;
            CDO.StopAcMotor();
            UTIL_.DELAY(delay);
        }

        public static bool CheckHome(int mt)
        {
            switch (mt)
            {
                case CM.LDPkY:
                    if (OnEMS(emsChkLDPkrYHome, true)) return false;
                    break;
                case CM.ULDPkY:
                    if (OnEMS(emsChkULDPkrYHome, true)) return false;
                    break;

                case CM.SpindleY1:
                    if (OnEMS(emsChkSpindle1YHome, true)) return false;
                    break;
                case CM.SpindleY2:
                    if (OnEMS(emsChkSpindle2YHome, true)) return false;
                    break;
                default: break;
            }
            return true;
        }
        public static double CheckCwJog(int m, double spd)
        {
            switch (m)
            {
                case CM.SpindleY1:
                case CM.SpindleY2:
                    // 충돌 센서 on 시 + 방향 조그 금지
                    // 안전 거리 이하면 + 방향 조그 금지
                    // 스핀들 Z축 척콘텍 위치에서 +10 위보다 낮으면 구동 금지
                    if (OnEMS(emsChkSpindleCrashSensor, true)) return -1;
                    break;
                default: break;
            }
            return spd;
        }
        public static double CheckCcwJog(int m, double spd)
        {
            switch (m)
            {
                case CM.SpindleY1:
                    // 스핀들 Z축 척콘텍 위치에서 +10 위보다 낮으면 구동 금지
                    break;
                case CM.SpindleY2:
                    // 스핀들 Z축 척콘텍 위치에서 +10 위보다 낮으면 구동 금지
                    break;
                default: break;
            }
            return spd;
        }

        public static bool OnEMS(int errNum, bool withError)
        {
            if (bINTRK[errNum - eEMSBegin])
            {
                UTIL_.DELAY(100);
                if (bINTRK[errNum - eEMSBegin])
                {
                    if (withError) CE.On(errNum);
                    return true; // 인터락 조건  구동 금지!!!!!
                } // 혹시 몰라 재확인
            }
            return false; // 정상 괜찮음.
        }
        public static bool OnInterlock(int iNUM, bool WithError)
        {
            if (bINTRK[iNUM - eEMSBegin])
            {
                if (bINTRK[iNUM - eEMSBegin])
                {
                    if (WithError) CE.On(iNUM);
                    return true; // 인터락 발생 구동 금지
                }
            }
            return false; // 정상
        }
        public static bool OnInterlock(int iNUM, eChkInterlock CHK)
        {
            if (bINTRK[iNUM - eEMSBegin])
            {
                if (bINTRK[iNUM - eEMSBegin])
                {
                    if (eChkInterlock.Full == CHK) CE.On(iNUM);
                    return true; // 인터락 발생 구동 금지
                }
            }
            return false;   // 정상
        }

        public static int Check()
        {
            for (int i = 0; i < Cnt; i++)
            {
                if (Is[i]) return i;
            }
            return -1;
        }
        public static void Clear() {
            for (int i = 0; i < Cnt; i++) {
                if (Is[i]) {
                    if (eLoginLevel >= ErrINFO[i].rstLevel) {
                        if (Is[i]) {
                            // MES 에러 보고
                            //SUBFRM_.gSecsGem.OnAlarmClear(i);

                        }
                        Is[i] = false;
                    }
                }
            }
            bOnERROR = false;
            CDO.BZOff();
        }

        public static void OnErrMotion(int m, int kind, int OnERR_DELAY = 150)  => On(eMTBegin + (eMTGap * m) + kind, OnERR_DELAY);
        public static void On(int num, int OnErrDelay = 100) {
            if (!Is[num]) {
                //mes alarm 보고
                //SUBFRM_.gSecsGem.OnAlarmSet(num);
            }
            Is[num] = true;
            CDO.StopAcMotor();
            UTIL_.DELAY(OnErrDelay);
            LogWR_.SaveMarsLog(-1, eLogTYPE.ALM, "ERR " + num.ToString() + " " + GetName(num), "ERROR");
        }
        #endregion << FUNCTION
    }
}