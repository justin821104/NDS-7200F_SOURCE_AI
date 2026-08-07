using Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIB_.DEFINE
{
    public class CDO : DATA_
    {
#if !_7200F && _7200E
        public const int Cnt            = 639;
        public static bool OldVersion   = true;
        public static bool DC22         = false;
#else
#if !_7200F
        public static bool DC22         = true; //22호기만 314출력이 312, 314출력이 312임
#else
        public static bool DC22         = false;
#endif
        public const int Cnt            = 160;
        public static bool OldVersion   = false;
#endif
        public static int OutLastNum; // 입력 마지막 번호.  
        public const int CntTowerLamp   = 3; //타워램프 색상 개수 (1:빨강/2:노랑/3:초록/4:파랑)

        public static bool[] Is             = new bool[Cnt]; //현재 출력 상태
        public static bool[] Old            = new bool[Cnt]; //앞전 출력 상태
        public static stIO[] Chk            = new stIO[Cnt];

        public static string[] Name         = new string[Cnt];

#if !_7200F && _7200E
        public static int[] ModNum          = new int[] { 1 };                          // 출력 모듈 번호
        public static int[] Module          = new int[] { 1, 1, 1, 1, 1, 1, 1, 1 };     // 출력 모듈 번호
        public static int[] Offset          = new int[] { 0, 1, 2, 3, 4, 5, 6, 7 };     // 출력 옵셋 번호
        public static int[] LastNum         = new int[] { 127 };                        // 출력 모듈의 마지막 입력값 넘버
        public static int[] aOut1           = new int[] { O_B1_A0, O_STAGE1_WORK_VCM, O_AI16_0_A0, O_AI16_1_A0 };
        public static int[] aOut2           = new int[] { O_B1_B0, O_STAGE1_WORK_BLOW, O_AI16_0_B0, O_AI16_1_B0 };
#else
        public static int[] ModNum          = new int[] { 4, 5, 6, 7, 8 };                        // 출력 모듈 번호
        public static int[] Module          = new int[] { 4, 4, 5, 5, 6, 6, 7, 7, 8, 8 };         // 출력 모듈 번호
        public static int[] Offset          = new int[] { 0, 1, 0, 1, 0, 1, 0, 1, 0, 1 };         // 출력 옵셋 번호
        public static int[] LastNum         = new int[] { 31, 63, 95, 127, 159 };               // 출력 모듈의 마지막 입력값 넘버
        public static int[] aOut1;
        public static int[] aOut2;
#endif

        public static short[] DOOR          = new short[] { FRAME_DOOR_LOCK, FRAM_FRONT_DOOR_LOCK };
        public static short[] SpindleDoor   = new short[] { SPINDLE_DOOR_CLOSE };
        public static short[] ACMT          = new short[] { };
        public static short[] BZ            = new short[] { TOWER_BZ_ERROR, TOWER_BZ_END };

        public static bool[] arrDoor;
        public static bool[] arrSpindleDoor;


        // '(MODULE #4 - OFFSET #0  Y0000(0) ~ Y000F(15))-------------------------------------------------
        public const int MAIN_POWER                         = 0;    //Y0000 HANDLE ON/OFF SWITCH LED
        public const int PC_POWER                           = 1;    //Y0001 PC POWER SWITCH LED
        public const int MACHINE_READY                      = 2;    //Y0002 MACHINE READY LAMP
        public const int SPINDLE1_READY                     = 3;    //Y0003 SPINDLE #1 READY LAMP
        public const int SPINDLE2_READY                     = 4;    //Y0004 SPINDLE #2 READY LAMP
        public const int SAFETY_RESET                       = 5;    //Y0005 SAFETY RESET
        public const int TABLE1_CHUCK_CONTACK               = 6;    //Y0006 TABLE #1 CHUCK CONTACT CHECK SIGNAL
        public const int TABLE2_CHUCK_CONTACK               = 7;    //Y0007 TABLE #2 CHUCK CONTACT CHECK SIGNAL
        public const int SPINDLE1_CARBON_CHECK              = 8;    //Y0008 SPINDLE #1 CARBON CHECK SIGNAL
        public const int SPINDLE2_CARBON_CHECK              = 9;    //Y0009 SPINDLE #2 CARBON CHECK SIGNAL
        public const int SPINDLE1_POWER                     = 10;   //Y000A SPINDLE #1 POWER ON/OFF SIGNAL
        public const int SPINDLE2_POWER                     = 11;   //Y000B SPINDLE #2 POWER ON/OFF SIGNAL
        public const int SERVO_MAIN_POSER                   = 12;   //Y000C SERVO MAIN POWER ON.OFF SIGNAL
        public const int STAGE_DD_YOKOKAWWA_POWER_RESET     = 13;   //Y000D YOKOKAWA TH1/TH2 AXIS CONTROL PWER RESET SIGNAL //20161012 phk 추가                         = 13;
        public const int TABLE1_CHUCK_CONTACT_GROUND        = 14;   //Y000E TABLE #1 CHUCK CONTACT GROUND SIGNAL
        public const int TABLE2_CHUCK_CONTACT_GROUND        = 15;   //Y000F TABLE #2 CHUCK CONTACT GROUND SIGNAL

        // '(MODULE #4 - OFFSET #1 Y0100(16) Y010F(31))-------------------------------------------------
        public const int TOWER_RED                          = 16;   //Y0100 TOWER LAMP LED : RED
        public const int TOWER_YELLOW                       = 17;   //Y0101 TOWER LAMP LED : YELLOW
        public const int TOWER_GREEN                        = 18;   //Y0102 TOWER LAMP LED : GREEN
        public const int TOWER_BZ_ERROR                     = 19;   //Y0103 TOWER BUZZER : ERROR
        public const int TOWER_BZ_END                       = 20;   //Y0104 TOWER BUZZER : END
        public const int o0105                              = 21;   //Y0105
        public const int o0106                              = 22;   //Y0106
        public const int o0107                              = 23;   //Y0107
        public const int MACHINE_TOP_LAMP                   = 24;   //Y0108 FLUORESCENT LIGHT ON/OFF SIGNAL - TOP
        public const int MACHINE_SPLINDLE_LAMP              = 25;   //Y0109 FLUORESCENT LIGHT ON/OFF SIGNAL - SPINDLE DOOR
        public const int MACHINE_BTM_LAMP                   = 26;   //Y010A FLUORESCENT LIGHT ON/OFF SIGNAL - BOTTOM
        public const int o010B                              = 27;   //Y010B
        public const int FRAM_FRONT_DOOR_LOCK               = 28;   //Y010C STACKER DO0R LOCK //211120 PHK 추가 SAMPLE INSPECTION 기능으로 STACKER 쪽 도어만 OPEN 해야 함.
        public const int FRAME_DOOR_LOCK                    = 29;   //Y010D FRAME DOOR LOCK 기존 Y010B 이였음!
        public const int SPINDLE_DOOR_CLOSE                 = 30;   //Y010E SPINDLE DOOR OPEN/CLOSE SIGNAL (T:CLOSE/F:OPEN)
        public const int SAFETY_MODE_SWITCH_LOCK            = 31;   //Y010F SAFETY MODE SWITCH LOCK SIGNAL 25.0125 HK.PARK 신규 추가됨! 용도 확인 필요!!

        // '(MODULE #5 - OFFSET #0  Y0200(32) ~ Y020F(47))-------------------------------------------------
        public const int SPINDLE_CASE_AIR                   = 32;   //Y0200 SPINDEL CASE AIR SOL (상시온) -> 24.01.09 구형 설비 차단기 문제로 다이싱 중에는 off 다이싱 중이 아닐때만 상시 온으로 변경
        public const int ULD_PKR_AIRSHOWER                  = 33;   //Y0201 UNLOADING AIR SHOWER SOL 
        public const int SPINDLE_DOOR_CLEAN_WATER           = 34;   //Y0202 SPINDLE DOOR CLEAN WATER SOL //스핀들 문짝 사이드 물 ? (상시온) -> 24.01.09 구형 설비 차단기 문제로 다이싱 중에는 off 다이싱 중이 아닐때만 상시 온으로 변경
        public const int WATER_CASE_DRAIN_WATER             = 35;   //Y0203 WATER CASE DRAIN WATER SOL //물 배출 라인 물 ? 청소용? (런 또는 메뉴얼 동작시에만 ON)
        public const int SPINDLE_BODY_CLEAN_AIR             = 36;   //Y0204 SPINDLE BODY CLEAN AIR SOL //스핀들 1/2 바디 에어 솔 (상시 온) -> 24.01.09 구형 설비 차단기 문제로 다이싱 중에는 off 다이싱 중이 아닐때만 상시 온으로 변경
        public const int SPINDLE1_WATER_JET_WATER           = 37;   //Y0205 SPINDLE #1 WATER JET WATER SOL  //스핀들1 워터젯 워터 (물과 에어 같이 동작해야함)
        public const int o0206                              = 38;   //Y0206 
        public const int SPINDLE2_WATER_JET_WATER           = 39;   //Y0207 SPINDLE #2 WATER JET WATER SOL //스핀들2 워터젯 워터 (물과 에어 같이 동작 해야 함)
        public const int o0208                              = 40;   //Y0208 
        public const int ULDPkrUp                           = 41;   //Y0209 UNLOADER PICKER UP  -> 25.1212 HK.PARK IO 추가 됨 
        public const int ULDPkrDn                           = 42;   //Y020A UNLOADER PICKER DOWN    -> 25.1212 HK.PARK IO 추가 됨
        public const int LDPicker_BackVacuum                = 43;   //Y020B LOADER PICKER BACK VACUUM
        public const int LDPicker_Vacuum1                   = 44;   //Y020C LOADING PICKER VACUUM SOL #1
        public const int o020D                              = 45;   //Y020D 
        public const int ULDPicker_Vacuum1                  = 46;   //Y020E UNLOADING PICKER VACUUM SOL #1   -> 25.1212 HK.PARK 이설비부터 삭제됨!
        public const int ULDPicker_Vacuum2                  = 47;   //Y020F UNLOADING PICKER VACUUM SOL #2   -> 25.0125 HK.PARK 신규 추가됨! -> 25.1212 HK.PARK 이설비부터 삭제됨!

        // '(MODULE #5 - OFFSET #1 Y0300(48) ~ Y030F(63))-------------------------------------------------
        public const int SPINDLE1_NCS_COVER_OPEN            = 48;   //Y0300 SPINDLE #1 NCS COVER OPEN SOL  
        public const int SPINDLE1_NCS_COVER_CLOSE           = 49;   //Y0301 SPINDLE #1 NCS COVER CLSE SOL
        public const int SPINDLE1_WHEEL_COVER_OPEN          = 50;   //Y0302 SPINDLE #1 WHEEL COVER OPEN SOL
        public const int SPINDLE1_WHEEL_COVER_CLOSE         = 51;   //Y0303 SPINDLE #1 WHEEL COVER CLOSE SOL
        public const int STAGE1_AIR_CURTAIN                 = 52;   //Y0304 STAGE #1 AIR CURTAIN ON/OFF SOL // 작업 테이블 1번 다이싱 투입 부 에어 (가공중 on / 미가공 off)
        public const int STAGE1_WATER_CURTAIN               = 53;   //Y0305 STAGE #1 WATER CURTAIN ON/OFF SOL // 작업 테이블 1번 다이싱 투입 부 물 // (가공중엔 run - on / 미가공 off)
        public const int SPINDLE1_WHEEL_COVER_WATER         = 54;   //Y0306 SPINDLE #1 WHEEL COVER WATER SOL //run - on
        public const int SPINDLE1_LOCK_AIR                  = 55;   //Y0307 SPINDLE #1 LOCK AIR SOL // 스핀들 회전 축 락! (락시 회전 하면 안됨/ 회전 중 락 하면 안됨!)
        public const int SPINDLE1_NCS_AIR_BLOW              = 56;   //Y0308 SPINDLE #1 NCS AIR BLOW SOL //스핀들 1 논콘텍 에어
        public const int SPINDLE1_NCS_WATER                 = 57;   //Y0309 SPINDLE #1 NCS WATER SOL //스핀들 1 논콘텍 물 // auto run 커버 닫히면 항시 on -> 커버 열리면 t초 후 off 후 air(ncs air blow on (t초 on 후 off)) -> stop 커버 닫혀있으면 on / 열려있으면 off 
        public const int SPINDLE1_SETUP_BLOW                = 58;   //Y030A SPINDLE #1 SET-UP BLOW SOL // ?? (척 콘텍 때만 on)
        public const int SPINDLE1_WATER_JET_AIR             = 59;   //Y030B SPINDLE #1 WATER JET AIR SOL //blade 가공 중 on/ 미가공 중엔 off
        public const int o030C                              = 60;   //Y030C //구형설비(SPINDLE1_WATER_JET_WATER SOL 여기있음)  26.0115 HK.PARK -> 22호기는 314출력이 312임... 왠지 모름.
        public const int SPINDLE1_DICING_NOZZLE_WATER       = 61;   //Y030D SPINDLE #1 DICIN NOZZLE WATER SOL //60번 동일
        public const int SPINDLE1_BLADE_CLEAN_WATER         = 62;   //Y030E SPINDLE #1 BLADE CLEAN WATER SOL //60번 동일
        public const int o030F                              = 63;   //Y030F 

        // '(MODULE #6 - OFFSET #0  Y0400(64) ~ Y040F(79))-------------------------------------------------
        public const int SPINDLE2_NCS_COVER_OPEN            = 64;   //Y0400 SPINDEL #2 NCS COVER OPEN SOL
        public const int SPINDLE2_NCS_COVER_CLOSE           = 65;   //Y0401 SPINDEL #2 NCS COVER CLOSE SOL
        public const int SPINDLE2_WHEEL_COVER_OPEN          = 66;   //Y0402 SPINDEL #2 WHEEL COVER OPEN SOL
        public const int SPINDLE2_WHEEL_COVER_CLOSE         = 67;   //Y0403 SPINDEL #2 WHEEL COVER CLOSE SOL
        public const int STAGE2_AIR_CURTAIN                 = 68;   //Y0404 STAGE #2 AIR CURTAIN ON/OFF SOL
        public const int STAGE2_WATER_CURTAIN               = 69;   //Y0405 STAGE #2 WATER CURTAIN ON/OFF SOL
        public const int SPINDLE2_WHEEL_COVER_WATER         = 70;   //Y0406 SPINDEL #2 WATER COVER WATER SOL
        public const int SPINDLE2_LOCK_AIR                  = 71;   //Y0407 SPINDEL #2 LOCK AIR SOL
        public const int SPINDLE2_NCS_AIR_BLOW              = 72;   //Y0408 SPINDEL #2 NCS AIR SOL
        public const int SPINDLE2_NCS_WATER                 = 73;   //Y0409 SPINDEL #2 NCS WATER SOL
        public const int SPINDLE2_SETUP_BLOW                = 74;   //Y040A SPINDEL #2 SET-UP BLOW SOL
        public const int SPINDLE2_WATER_JET_AIR             = 75;   //Y040B SPINDEL #2 WATER JET AIR SOL
        public const int o040C                              = 76;   //Y040C //구형설비(SPINDLE2_WATER_JET_WATER SOL 여기있음) 26.0115 HK.PARK  -> 22호기는 414출력이 412임... 왠지 모름.
        public const int SPINDLE2_DICING_NOZZLE_WATER       = 77;   //Y040D SPINDEL #2 DICING NOZZLE WATER SOL
        public const int SPINDLE2_BLADE_CLEAN_WATER         = 78;   //Y040E SPINDEL #2 BLADE CLEAN WATER SOL
        public const int o040F                              = 79;   //Y040F 

        // '(MODULE #6 - OFFSET #1 Y0500(80) ~ Y050F(95))-------------------------------------------------
        public const int CAM1_SHUTTER_CLOSE                 = 80;   //Y0500 CAMERA #1 SHUTTER CLOSE SOL 
        public const int CAM1_SHUTTER_OPEN                  = 81;   //Y0501 CAMERA #1 SHUTTER OPEN SOL
        public const int CAM1_VISION_BLOW                   = 82;   //Y0502 CAMERA #1 VISION BLOW SOL
        public const int CAM2_SHUTTER_OPEN                  = 83;   //Y0503 CAMERA #2 SHUTTER OPEN SOL
        public const int CAM2_SHUTTER_CLOSE                 = 84;   //Y0504 CAMERA #2 SHUTTER CLOSE SOL
        public const int CAM2_VISION_BLOW                   = 85;   //Y0505 CAMERA #2 VISION BLOW SOL
        public const int o0506                              = 86;   //Y0506 사용안함!! 26.0115 HK.PARK => MAPPING LOW CAM AIR-BLOW ??? -> 25.1212 HK.PARK 신규 추가
        public const int ALING_VISION_CAM_AIR_CURTAIN       = 87;   //Y0507 AIGN VISION CAMERA AIR CURTAIN (항시 on)
        public const int ALING_VISION_BLOW                  = 88;   //Y0508 AIGN VISION TRAIN AIRBLOW  
        public const int BrushUp                            = 89;   //Y0509 BRUSH UP (ULD PKR CLEANING 용도) 25.12.12 HK.PARK 신규 추가  
        public const int BrushDn                            = 90;   //YO50A BRUSH DN (ULD PKR CLEANING 용도) 25.12.12 HK.PARK 신규 추가
        public const int SPINNER_AIR_BLOW                   = 91;   //Y050B SPINNER BLOW AIR SOAIL (노즐 에어)
        public const int SPINNER_UP                         = 92;   //Y050C SPINNER UP SOL  -> 25.1212 설비부터 스피너 테이블 업다운 삭제됨
        public const int SPINNER_DN                         = 93;   //Y050D SPINNER DOWN SOL    -> 25.1212 설비부터 스피너 테이블 업다운 삭제됨
        public const int NOZZLE_WATER_ZET_AIR               = 94;   //Y050E NOZZLE WATER ZET AIR SOL  (노즐 워터 에어)
        public const int NOZZLE_WATER_ZET_WATER             = 95;   //Y050F NOZZLE WATER ZET WATER SOL (노즐 워터)

#if !_7200F && _7200E
        // (MODULE #7 - OFFSET #0 Y0600(96) ~ Y060F(111))-------------------------------------------------
        public const int STAGE1_WORK1_VCM           = 96;   //Y600 STAGE1 WORK VACUUM SOL   => 구형 23,24,47호기 사용 중!
        public const int STAGE1_WORK2_VCM           = 97;   //Y601 STAGE1 CHECK VACUUM SOL  => 구형 47호기 사용 중! Y602 -> Y601로 변경됨. 나중에 47호기 작업 진행시 반드시 확인 필요!
        public const int STAGE2_WORK1_VCM           = 98;   //Y602 STAGE2 WORK VACUUM SOL   => 26.0115 HK.PARK 추가함
        public const int STAGE2_WORK2_VCM           = 99;   //Y603 STAGE2 CHUCK VACUUM SOL  => 26.0115 HK.PARK 추가함
        public const int SPINNER_WORK_VCM           = 100;  //Y604 구형은 사용안함
        public const int STAGE1_WORK_BLOW           = 101;  //Y605 STAGE1 WORK PURGE SOL    => 구형 47호기 사용 중! Y601 -> Y605로 변경됨. 나중에서 47호기 작업 진행 할 경우 601번을 605번으로 변경 반드시 필요!! 26.0115 HK.PARK 변경 후 체크 요함!
        public const int STAGE2_WORK_BLOW           = 102;  //Y606 STAGE2 WORK PURGE SOL    => 26.0115 HK.PARK 추가함
        public const int SPINNER_WORK_BLOW          = 103;  //Y607 구형은 사용안함
        public const int WATER_CASE_WATER_1         = 104;  //Y608 STAGE #1 WATER JET WATER SOL  //작업 테이블1 바닥 물 ? -> Y0205 에서 이동함 26.0115 hk.park
        public const int WATER_CASE_BLOW_1          = 105;  //Y609 STAGE #1 WATER JET AIR SOL //작업 테이블1 바닥 에어 -> Y0206 에서 이동함 26.0115 hk.park
        public const int WATER_CASE_WATER_3         = 106;  //Y60A STAGE #2 WATER JET WATER SOL //작업 테이블 2 바닥 물 ? -> Y0207 에서 이동함 26.0115 hk.park
        public const int WATER_CASE_BLOW_3          = 107;  //Y60B STAGE #2 WATER JET AIR SOL //작업 테이블 2 바닥 에어 -> Y0208 에서 이동함 26.0115 hk.park
        public const int WATER_CASE_WATER_2         = 108;  //Y60C 없음  
        public const int WATER_CASE_BLOW_2          = 109;  //Y6OD 없음 
        public const int WarpageBlow                = 110;  //Y60E WARPAGE BLOW
        public const int o060F                      = 111;  //Y60F

        //구형 23,24,47은 없음!!
        // (MOUDLE #7 - OFFSET #1 Y0700(112) ~ Y070F(127))-------------------------------------------------
        public const int WATER_CASE_LOCK            = 112;   //(96) Y600 WATER CASE LOCK
        public const int WATER_CASE_UNLOCK          = 113;   //(97) Y601 WATER CASE UNLOCK
        public const int WaterCaseAirCurtainKnife1  = 114;   //(98) Y602 WATER CASE AIR-CURTAIN KNIFE 1    -> 25.1212 HK.PARK 신규 추가됨 
        public const int WaterCaseAirCurtainKnife2  = 115;   //(99) Y603 WATER CASE AIR-CURTAIN KNIFE 2    -> 25.1212 HK.PARK 신규 추가됨 
        public const int o0704                      = 116;  //(100) Y604 WATER CASE BLOW #1 (다이싱 중에서는 에어만 사용, 다이싱 중이 아닌 상태에서는 항시 물만) // 25.0425 설비 부터 STAGE1 AIR NKIFE 로 변경됨 HK.PARK -> INFO_AIR_CURTAIN.TXT 파일에서 사용 유무 확인 
        public const int o0705                      = 117;  //(101) Y605 WATER CASE BLOW #2 // 25.0425 설비 부터 STAGE2 AIR NKIFE 로 변경됨
        public const int o0706                      = 118;  //(102) Y606 WATER CASE BLOW #3 // 25.0425 설비 부터 SPINNER SUCTION (스피너 동작 때문 ON 그외에는 OFF) -> INFO_SPINNER_SUCTION.TXT 파일에서 사용 유무 확인
        public const int o0707                      = 119;  //(103) Y607 WATER CASE WATER #1 // 테이블 바닥 워터 1
        public const int o0708                      = 120;  //(104) Y608 WATER CSSE WATER #2 // 테이블 바닥 워터 2
        public const int o0709                      = 121;  //(105) Y609 WATER CASE WATER #3 // 테이블 바닥 워터 3
        public const int MappingCam_ShutterClose    = 122;  //(106) Y610 맵핑 카메라 셔터 클로우즈
        public const int MappingCam_ShutterOpen     = 123;  //(107) Y611 맵핑 카메라 셔터 오픈
        public const int NCS_AirBlow1               = 124;  //(108) Y612 NCS AIR-BLOW1    -> 25.1212 HK.PARK 신규 추가됨
        public const int NCS_AirBlow2               = 125;  //(109) Y613 NCS AIR-BLOW2    -> 25.1212 HK.PARK 신규 추가됨
        public const int o070E                      = 126;  //(110) Y60E WARPAGE BLOW
        public const int SCALE_BLOW                 = 127;  //(111) Y60F SCALE BLOW 25.0125 HK.PARK 신규 추가됨! 용도 확인 필요!! 

        #region >> T1 아날로그 모듈 (128~639)
        // 아날로그 모듈 1 (12 BIT) (CH당 15접점사용 [10,11]/[26,27] 128~255)
        public const int O_B1_A0                            = 138;
        public const int O_B1_B0                            = 139;

        public const int O_B1_A1                            = 154;
        public const int O_B1_B1                            = 155;

        public const int O_B1_A2                            = 170;
        public const int O_B1_B2                            = 171;

        public const int O_B1_A3                            = 186;
        public const int O_B1_B3                            = 187;

        public const int O_B1_A4                            = 202;
        public const int O_B1_B4                            = 203;

        public const int O_B1_A5                            = 218;
        public const int O_B1_B5                            = 219;

        public const int O_B1_A6                            = 234;
        public const int O_B1_B6                            = 235;

        public const int O_B1_A7                            = 250;
        public const int O_B1_B7                            = 251;

        // 아날로그 모듈 2 (12 BIT) 256~383
        public const int O_STAGE1_WORK_VCM                  = 266;
        public const int O_STAGE1_WORK_BLOW                 = 267;

        public const int O_STAGE1_CHUCK_VCM                 = 282;
        public const int O_B2_B1                            = 283;

        public const int O_STAGE2_WORK_VCM                  = 298;
        public const int O_STAGE2_WORK_BLOW                 = 299;

        public const int O_STAGE2_CHUCK_VCM                 = 314;
        public const int O_B2_B3                            = 315;

        public const int O_SPINNER_WORK_VCM                 = 330;
        public const int O_SPINNER_WORK_BLOW                = 331;

        public const int O_B2_A5                            = 346;
        public const int O_B2_B5                            = 347;

        public const int O_B2_A6                            = 362;
        public const int O_B2_B6                            = 363;

        public const int O_B2_A7                            = 378;
        public const int O_B2_B7                            = 379;

        // 아날로그 모듈 3 (16 BIT) 384~511
        public const int O_AI16_0_A0                        = 394;
        public const int O_AI16_0_B0                        = 395;

        public const int O_AI16_0_A1                        = 410;
        public const int O_AI16_0_B1                        = 411;

        public const int O_AI16_0_A2                        = 426;
        public const int O_AI16_0_B2                        = 427;

        public const int O_AI16_0_A3                        = 442;
        public const int O_AI16_0_B3                        = 443;

        public const int O_AI16_0_A4                        = 458;
        public const int O_AI16_0_B4                        = 459;

        public const int O_AI16_0_A5                        = 474;
        public const int O_AI16_0_B5                        = 475;

        public const int O_AI16_0_A6                        = 490;
        public const int O_AI16_0_B6                        = 491;

        public const int O_AI16_0_A7                        = 506;
        public const int O_AI16_0_B7                        = 507;

        public const int O_AI16_0_8V                        = 510;
        public const int O_AI16_0_5V                        = 511;

        // 아날로그 모듈 4 (16 BIT) 512~639
        public const int O_AI16_1_A0                        = 522;
        public const int O_AI16_1_B0                        = 523;

        public const int O_AI16_1_A1                        = 538;
        public const int O_AI16_1_B1                        = 539;

        public const int O_AI16_1_A2                        = 554;
        public const int O_AI16_1_B2                        = 555;

        public const int O_AI16_1_A3                        = 570;
        public const int O_AI16_1_B3                        = 571;

        public const int O_AI16_1_A4                        = 586;
        public const int O_AI16_1_B4                        = 587;

        public const int O_AI16_1_A5                        = 602;
        public const int O_AI16_1_B5                        = 603;

        public const int O_AI16_1_A6                        = 618;
        public const int O_AI16_1_B6                        = 619;

        public const int O_AI16_1_A7                        = 634;
        public const int O_AI16_1_B7                        = 635;

        public const int O_AI16_1_8V                        = 638;
        public const int O_AI16_1_5V                        = 639;
        #endregion <<  T1 아날로그 모듈
#else
        // (MODULE #7 - OFFSET #0 Y0600(96) ~ Y060F(111))-------------------------------------------------
        public const int WATER_CASE_LOCK                    = 96;   //Y600 WATER CASE LOCK
        public const int WATER_CASE_UNLOCK                  = 97;   //Y601 WATER CASE UNLOCK
        public const int WaterCaseAirCurtainKnife1          = 98;   //Y602 WATER CASE AIR-CURTAIN KNIFE 1    -> 25.1212 HK.PARK 신규 추가됨 
        public const int WaterCaseAirCurtainKnife2          = 99;   //Y603 WATER CASE AIR-CURTAIN KNIFE 2    -> 25.1212 HK.PARK 신규 추가됨 
        public const int WATER_CASE_BLOW_1                  = 100;  //Y604 WATER CASE BLOW #1 (다이싱 중에서는 에어만 사용, 다이싱 중이 아닌 상태에서는 항시 물만) // 25.0425 설비 부터 STAGE1 AIR NKIFE 로 변경됨 HK.PARK -> INFO_AIR_CURTAIN.TXT 파일에서 사용 유무 확인 
        public const int WATER_CASE_BLOW_2                  = 101;  //Y605 WATER CASE BLOW #2 // 25.0425 설비 부터 STAGE2 AIR NKIFE 로 변경됨
        public const int WATER_CASE_BLOW_3                  = 102;  //Y606 WATER CASE BLOW #3 // 25.0425 설비 부터 SPINNER SUCTION (스피너 동작 때문 ON 그외에는 OFF) -> INFO_SPINNER_SUCTION.TXT 파일에서 사용 유무 확인
        public const int WATER_CASE_WATER_1                 = 103;  //Y607 WATER CASE WATER #1 // 테이블 바닥 워터 1
        public const int WATER_CASE_WATER_2                 = 104;  //Y608 WATER CSSE WATER #2 // 테이블 바닥 워터 2
        public const int WATER_CASE_WATER_3                 = 105;  //Y609 WATER CASE WATER #3 // 테이블 바닥 워터 3
        public const int MappingCam_ShutterClose            = 106;  //Y610 맵핑 카메라 셔터 클로우즈
        public const int MappingCam_ShutterOpen             = 107;  //Y611 맵핑 카메라 셔터 오픈
        public const int NCS_AirBlow1                       = 108;  //Y612 NCS AIR-BLOW1    -> 25.1212 HK.PARK 신규 추가됨
        public const int NCS_AirBlow2                       = 109;  //Y613 NCS AIR-BLOW2    -> 25.1212 HK.PARK 신규 추가됨
        public const int o060E                              = 110;  //Y60E 
        public const int SCALE_BLOW                         = 111;  //Y60F SCALE BLOW 25.0125 HK.PARK 신규 추가됨! 용도 확인 필요!! 

        // (MOUDLE #7 - OFFSET #1 Y0700(112) ~ Y070F(127))-------------------------------------------------
        public const int STAGE1_WORK1_VCM                   = 112;  //Y700 STAGE1 WORK1 VAC 
        public const int STAGE1_WORK2_VCM                   = 113;  //Y701 STAGE1 WORK2 VAC
        public const int STAGE2_WORK1_VCM                   = 114;  //Y702 STAGE2 WORK1 VAC
        public const int STAGE2_WORK2_VCM                   = 115;  //Y703 STAGE2 WORK2 VAC
        public const int SPINNER_WORK_VCM                   = 116;  //Y704 SPINNER WORK VAC
        public const int o0705                              = 117;  //Y705
        public const int o0706                              = 118;  //Y706
        public const int o0707                              = 119;  //Y707
        public const int STAGE1_WORK_BLOW                   = 120;  //Y708 STAGE1 WORK BLOW
        public const int o0709                              = 121;  //Y709
        public const int STAGE2_WORK_BLOW                   = 122;  //Y70A STAGE2 WORK BLOW
        public const int o070B                              = 123;  //Y70B
        public const int SPINNER_WORK_BLOW                  = 124;  //Y70C SPINNER WORK BLOW
        public const int o070D                              = 125;  //Y70D
        public const int o070E                              = 126;  //Y70E
        public const int o070F                              = 127;  //Y70F

        //(MOUDLE #8 - OFFSET #0 Y0800(128) ~ Y080F(143))
        public const int o0800 = 128;
        public const int o0801 = 129;
        public const int o0802 = 130;
        public const int o0803 = 131;
        public const int o0804 = 132;
        public const int o0805 = 133;
        public const int o0806 = 134;
        public const int o0807 = 135;
        public const int o0808 = 136;
        public const int o0809 = 137;
        public const int o080A = 138;
        public const int o080B = 139;
        public const int o080C = 140;
        public const int o080D = 141;
        public const int o080E = 142;
        public const int o080F = 143;

        //(MOUDLE #8 - OFFSET #1 Y0900(144) ~ Y090F(159))
        public const int o0900 = 144;
        public const int o0901 = 145;
        public const int o0902 = 146;
        public const int o0903 = 147;
        public const int o0904 = 148;
        public const int o0905 = 149;
        public const int o0906 = 150;
        public const int o0907 = 151;
        public const int o0908 = 152;
        public const int o0909 = 153;
        public const int o090A = 154;
        public const int o090B = 155;
        public const int o090C = 156;
        public const int o090D = 157;
        public const int o090E = 158;
        public const int o090F = 159;
#endif

        //ARRAY
        public static int[] StageAddAirCurtain      = { WATER_CASE_BLOW_1, WATER_CASE_BLOW_2 };
        public static int[] StageAirCurtain         = { STAGE1_AIR_CURTAIN, STAGE2_AIR_CURTAIN };
        public static int[] StageWaterCurtain       = { STAGE1_WATER_CURTAIN, STAGE2_WATER_CURTAIN };
        public static int[] CamShutterOpen          = { CAM1_SHUTTER_OPEN, CAM2_SHUTTER_OPEN };
        public static int[] CamShutterClose         = { CAM1_SHUTTER_CLOSE, CAM2_SHUTTER_CLOSE };
        public static int[] CamVisionBlow           = { CAM1_VISION_BLOW, CAM2_VISION_BLOW };
        public static int[] NCSCoverOpen            = { SPINDLE1_NCS_COVER_OPEN, SPINDLE2_NCS_COVER_OPEN };
        public static int[] NCSCoverClose           = { SPINDLE1_NCS_COVER_CLOSE, SPINDLE2_NCS_COVER_CLOSE };
        public static int[] WheelCoverOpen          = { SPINDLE1_WHEEL_COVER_OPEN, SPINDLE2_WHEEL_COVER_OPEN };
        public static int[] WheelCoverClose         = { SPINDLE1_WHEEL_COVER_CLOSE, SPINDLE2_WHEEL_COVER_CLOSE };
        public static int[] SpindleNozzleWater      = { SPINDLE1_DICING_NOZZLE_WATER, SPINDLE2_DICING_NOZZLE_WATER };

        public static int[] SpindleWaterJigWater    = { SPINDLE1_WATER_JET_WATER, SPINDLE2_WATER_JET_WATER };
        public static int[] SpindleWaterJetAir      = { SPINDLE1_WATER_JET_AIR, SPINDLE2_WATER_JET_AIR };

        public static int[] SpindleBladeCleanWater  = { SPINDLE1_BLADE_CLEAN_WATER, SPINDLE2_BLADE_CLEAN_WATER };
        public static int[] SpindleWheelCoverWater  = { SPINDLE1_WHEEL_COVER_WATER, SPINDLE2_WHEEL_COVER_WATER };
        public static int[] SpindleLockAir          = { SPINDLE1_LOCK_AIR, SPINDLE2_LOCK_AIR };
        public static int[] StageWork1Vac           = { STAGE1_WORK1_VCM, STAGE2_WORK1_VCM };
        public static int[] StageWork2Vac           = { STAGE1_WORK2_VCM, STAGE2_WORK2_VCM };
        public static int[] StageWorkBlow           = { STAGE1_WORK_BLOW, STAGE2_WORK_BLOW };
        public static int[] SpindleNCSWater         = { SPINDLE1_NCS_WATER, SPINDLE2_NCS_WATER };
        public static int[] SpindleNCSAirBlow       = { SPINDLE1_NCS_AIR_BLOW, SPINDLE2_NCS_AIR_BLOW };
        public static int[] SpindleSetupBlow        = { SPINDLE1_SETUP_BLOW, SPINDLE2_SETUP_BLOW };
        public static int[] StageChckContactGround  = { TABLE1_CHUCK_CONTACT_GROUND, TABLE2_CHUCK_CONTACT_GROUND };
        public static int[] SpindleCarbonCheck      = { SPINDLE1_CARBON_CHECK, SPINDLE2_CARBON_CHECK };
        public static int[] TableChuckContact       = { TABLE1_CHUCK_CONTACK, TABLE2_CHUCK_CONTACK };

        public static void Set(int iThread, short nOut, bool bState, string comment) {
            LogWR_.SaveMarsLog(iThread, eLogTYPE.FNC, comment, "OUT");
            LAB_.BitOut(nOut, bState);
        }
        public static void Reverse(int nOutNum, bool bFlog = true) {
            if (Is[nOutNum] = bFlog) {
                Is[nOutNum] = !bFlog;
                UTIL_.DELAY(100);
            }
        }

        public static void StopAcMotor() {
            if (ACMT == null) return;
            for (int i = 0; i < ACMT.Length; i++) Is[ACMT[i]] = false;
        }

        public static void SetTowerLamp(bool bRed, bool bYellow, bool bGreen, bool bBlue) {
            if (TOWER_RED >= 0) Is[TOWER_RED] = bRed;
            if (TOWER_YELLOW >= 0) Is[TOWER_YELLOW] = bYellow;
            if (TOWER_GREEN >= 0) Is[TOWER_GREEN] = bGreen;
            //BLUE 램프 없음~
        }
        public static void BZOff() {
            if (BZ == null) return;
            for (int i = 0; i < BZ.Length; i++) { Is[BZ[i]] = false; }
        }

        static public void ResetSpindleDoorLock() {
            if (arrSpindleDoor == null) return;
            for (int i = 0; i < arrSpindleDoor.Length; i++) Is[SpindleDoor[i]] = false;
            UTIL_.DELAY(500);
        }
        static public void SetSpindleDoorLock() {
            if (arrSpindleDoor == null) return;
            for (int i = 0; i < arrSpindleDoor.Length; i++) Is[SpindleDoor[i]] = true;
            UTIL_.DELAY(500);
        }

        public static void ResetDoorLock() {
            if (arrDoor == null) return;
            for (int i = 0; i < arrDoor.Length; i++) Is[DOOR[i]] = false;
            mDOOR_LOCK = false;
        }
        public static void SetDoorLock() {
            if (arrDoor == null) return;
            if (mDOOR_SKIP) return;

            for (int i = 0; i < arrDoor.Length; i++) Is[DOOR[i]] = true;
            UTIL_.DELAY(500);
            mDOOR_LOCK = true;
            CBit.Is[CBit.WaitSampleInspectionDoorOpen] = false;
        }

        public static void SetStageVacState() {
#if !_7200F && _7200E
             Is[O_STAGE1_WORK_VCM] = Is[STAGE1_WORK1_VCM];
             Is[O_STAGE1_CHUCK_VCM] = Is[STAGE1_WORK2_VCM];
             Is[O_STAGE1_WORK_BLOW] = Is[STAGE1_WORK_BLOW];
                                                            
             Is[O_STAGE2_WORK_VCM]  = Is[STAGE2_WORK1_VCM];
             Is[O_STAGE2_CHUCK_VCM] = Is[STAGE2_WORK2_VCM];
             Is[O_STAGE2_WORK_BLOW] = Is[STAGE2_WORK_BLOW];
#endif
        }
        public static void SetSpinnerVacState() {
#if !_7200F && _7200E
            Is[O_SPINNER_WORK_VCM]  = Is[SPINNER_WORK_VCM];
            Is[O_SPINNER_WORK_BLOW] = Is[SPINNER_WORK_BLOW];
#endif
        }
        public static void SetDC22() {
#if !_7200F && !_7200E
                Is[o030C] = Is[SPINDLE1_BLADE_CLEAN_WATER];
                Is[o040C] = Is[SPINDLE2_BLADE_CLEAN_WATER];
#endif
        }
    }
}