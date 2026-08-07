 using Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIB_.DEFINE
{
    public class CDI
    {
#if !_7200F && _7200E
        public const int Cnt                = 624 + 5; // +5는 프로그램 가상 스위치 번호임!
        public static bool OldVersion       = true;
#else
        public const int Cnt                = 160 + 5;
        public static bool OldVersion       = false;
#endif
        public static int InLastNum; // 입력 마지막 번호.  

        public static bool[] Is             = new bool[Cnt]; //현재 입력 상태
        public static stIO[] Chk            = new stIO[Cnt];
        public static string[] Name         = new string[Cnt];

#if !_7200F && _7200E
        public static int[] ModNum          = new int[] { 0 };                          // 입력 모듈 번호 
        public static int[] Module          = new int[] { 0, 0, 0, 0, 0, 0, 0, 0 };     // 입력 모듈 번호 
        public static int[] Offset          = new int[] { 0, 1, 2, 3, 4, 5, 6, 7 };     // 입력 옵셋 번호
        public static int[] LastNum         = new int[] { 127 };                        // 입력 모듈의 마지막 입력값 넘버
#else
        public static int[] ModNum          = new int[] { 0, 1, 2, 3 };                        // 입력 모듈 번호 
        public static int[] Module          = new int[] { 0, 0, 1, 1, 2, 2, 3, 3 };            // 입력 모듈 번호 -> Module     = new int[] { 0, 0, 0, 0, 0, 0, 0, 0 };
        public static int[] Offset          = new int[] { 0, 1, 0, 1, 0, 1, 0, 1 };            // 입력 옵셋 번호
        public static int[] LastNum         = new int[] { 31, 63, 95, 127 };                   // 입력 모듈의 마지막 입력값 넘버
#endif

        public static short[] EMO           = new short[] { EMO_SW1, EMO_SW2, EMO_SW3, EMO_SW4 };
        public static short[] DOOR          = new short[] { FRAME_DOOR_CLOSE_1, FRAME_DOOR_CLOSE_2, FRAME_DOOR_CLOSE_3, FRAME_DOOR_CLOSE_4, FRAME_DOOR_CLOSE_5, FRAME_DOOR_CLOSE_6, FRAME_DOOR_CLOSE_7 };
        public static short[] SpindleDoor   = new short[] { SPINDLE_RIGHT_DOOR_CLOSE, SPINDLE_LEFT_DOOR_CLOSE, SPINDLE_DOOR_LOCK_FWD };
        public static short[] DoorScreen    = new short[] { FRAME_DOOR_CLOSE_1, FRAME_DOOR_CLOSE_2, FRAME_DOOR_CLOSE_3, FRAME_DOOR_CLOSE_4, FRAME_DOOR_CLOSE_5, FRAME_DOOR_CLOSE_6, FRAME_DOOR_CLOSE_7, SPINDLE_RIGHT_DOOR_CLOSE, SPINDLE_LEFT_DOOR_CLOSE };

        public static short[] AEAR          = new short[] { };
        public static short[] TRIP          = new short[] { UPS_POWER, SPINDLE1_CP, SPINDLE2_CP, SERVO1_CP, SERVO2_CP, SERVO3_CP, STEPPING_CP, FAN_POWER_CP };
        public static short[] AIR           = new short[] { AI_DRIVE_AIR, AI_BLOW_AIR1, AI_BLOW_AIR2, AI_SPINDLE_AIR, AI_PICKER_AIR };
        public static short[] MC            = new short[] { SPINDLE1_POWER, SPINDLE2_POWER, SERVO1_POWER, SERVO2_POWER };
        public static short[] Leak          = new short[] { LEAK_SENSOR_STAGE_REAR_SIDE, LEAK_SENSOR_STAGE_WATER_TABLE, LEAK_SENSOR_X1_UNDER, LEAK_SENSOR_STAGE_REAR, LEAK_SENSOR_X2_UNDER, LEAK_SENSOR_SPINNER_TABLE };

        public static bool[] arrDoor;
        public static bool[] arrSpindleDoor;
        public static bool[] arrAearSENSOR;
        public static bool[] arrEMO;
        public static bool[] arrMC;
        public static bool[] arrTRIP;
        public static bool[] arrAIR;
        public static bool[] arrLeak;

        static public List<uint>[] mod_vac = new List<uint>[16];

        // '-------------------------------------------------가상 키
        public const int VtReset                        = Cnt - 1;
        public const int VtInitial                      = Cnt - 2;
        public const int VtStart                        = Cnt - 3;
        public const int VtStop                         = Cnt - 4;
        public const int VtEms                          = Cnt - 5;

        //(MODULE #0 - OFFSET #0  X0000(0) ~ X000F(15))
        public const int EMO_SW1                        = 0;    //X0000 EMO SWITCH #1
        public const int EMO_SW2                        = 1;    //X0001 EMO SWITCH #2
        public const int EMO_SW3                        = 2;    //X0002 EMO SWITCH #3
        public const int EMO_SW4                        = 3;    //X0003 EMO SW ITCH #4
        public const int MAIN_POWER                     = 4;    //X0004 HANDLE(SERVO POWER) ON/OFF SIGNAL
        public const int TEACH_MODE                     = 5;    //X0005 TEACH MODE SELECT SIGAL 25.0125 HK.PARK 신규 추가됨! 용도 확인 필요!!
        public const int TABLE1_CHUCK_CONTACT           = 6;    //X0006 TABLE #1 CHUCK CONTACT OK
        public const int TABLE2_CHUCK_CONTACT           = 7;    //X0007 TABLE #2 CHUCK CONTACT OK
        public const int SPINDLE1_CARBON_BRUSH_CHECK    = 8;    //X0008 SPINDLE #1 CARBON BRUSH CHECK OK
        public const int SPINDLE2_CARBON_BRUSH_CHECK    = 9;    //X0009 SPINDLE #2 CARBON BRUSH CHECK OK
        public const int SERVO1_POWER                   = 10;   //X000A SERVO #1 POWER MC OK
        public const int SERVO2_POWER                   = 11;   //X000B SERVO #2 POWER MC OK
        public const int SPINDLE1_POWER                 = 12;   //X000C SPINDLE #1 POWER MC OK 
        public const int SPINDLE2_POWER                 = 13;   //X000D SPINDLE #2 POWER MC OK
        public const int i00E                           = 14;   //X000E
        public const int i00F                           = 15;   //X000F 

        //(MODULE #0 - OFFSET #1 X0100(16) X010F(31))
        public const int UPS_POWER                      = 16;   //X0100 UPS POWER ELCB TRIP
        public const int SPINDLE1_CP                    = 17;   //X0101 SPINDLE #1 POWER CP TRIP
        public const int SPINDLE2_CP                    = 18;   //X0102 SPINDLE #2 POWER CP TRIP
        public const int SERVO1_CP                      = 19;   //X0103 SERVO #1 MAIN POWER CP TRIP
        public const int SERVO2_CP                      = 20;   //X0104 SERVO #2 MAIN POWER CP TRIP
        public const int SERVO3_CP                      = 21;   //X0105 SERVO #3 MAIN POWER CP TRIP
        public const int STEPPING_CP                    = 22;   //X0106 STEPPING MAIN POWER CP TRIP
        public const int FAN_POWER_CP                   = 23;   //X0107 FAN POWER CP TRIP
        public const int SERVO_CONTROL_POWER_CP         = 24;   //X0108 SERVO CONTROL POWER CP TRIP
        public const int i0109                          = 25;   //X0109
        public const int LEAK_SENSOR_STAGE_REAR_SIDE    = 26;   //X010A LEAK SENSOR 0 (110 STAGE REAR SIDE) => 구형 23,24,47호기 없음! 그냥 무시해도 됨! 26.0115 HK.PARK
        public const int LEAK_SENSOR_STAGE_WATER_TABLE  = 27;   //X010B LEAK SENSOR 1 (111 STAGE WATER TABLE)
        public const int LEAK_SENSOR_X1_UNDER           = 28;   //X010C LEAK SENSOR 2 (112 X1 UNDER)
        public const int LEAK_SENSOR_STAGE_REAR         = 29;   //X010D LEAK SENSOR 3 (113 STAGE REAR)
        public const int LEAK_SENSOR_X2_UNDER           = 30;   //X010E LEAK SENSOR 4 (114 X2 UNDER)
        public const int LEAK_SENSOR_SPINNER_TABLE      = 31;   //X010F LEAK SENSOR 5 (115 SPINNER TABLE) => 구형 23,24,47호기 없음! 그냥 무시 해도 됨 ! 26.0115 HK.PARK

        //(MODULE #1 - OFFSET #0  X0200(32) ~ X020F(47))
        public const int FRAME_DOOR_CLOSE_1             = 32;   //X0200 FRAME DOOR CLOSE CHECK #1
        public const int FRAME_DOOR_CLOSE_2             = 33;   //X0201 FRAME DOOR CLOSE CHECK #2
        public const int FRAME_DOOR_CLOSE_3             = 34;   //X0202 FRAME DOOR CLOSE CHECK #3
        public const int FRAME_DOOR_CLOSE_4             = 35;   //X0203 FRAME DOOR CLOSE CHECK #4
        public const int FRAME_DOOR_CLOSE_5             = 36;   //X0204 FRAME DOOR CLOSE CHECK #5
        public const int FRAME_DOOR_CLOSE_6             = 37;   //X0205 FRAME DOOR CLOSE CHECK #6
        public const int FRAME_DOOR_CLOSE_7             = 38;   //X0206 FRAME DOOR CLOSE CHECK #7
        public const int SPINDLE_RIGHT_DOOR_CLOSE       = 39;   //X0207 SPINDLE RIGHT DOOR CLOSE CHECK
        public const int SPINDLE_LEFT_DOOR_CLOSE        = 40;   //X0208 SPINDLE LEFT DOOR CLOSE CHECK
        public const int SPINDLE_DOOR_LOCK_FWD          = 41;   //X0209 SPINDLE DOOR LOCK CYLINDER FORWARD CHECK
        public const int LOADING_AREA                   = 42;   //X020A LOADING AREA SENSOR 25.0125 HK.PARK 신규 추가됨! 용도 확인 필요!!
        public const int WaterCaseDoorCheck             = 43;   //X020B WATER CASE DOOR  CHECK SENSOR 25.0404 HK.PARK 추가 
        public const int LDPicker_Material_Chk1         = 44;   //X020C LOADING PICKER MATERIAL CHECK #1
        public const int i020D                          = 45;   //X020D
        public const int ULDPicker_Material_Chk1        = 46;   //X020E UNLOADING PICKER MATERIAL CHECK #1
        public const int i020F                          = 47;   //X020F

        //(MODULE #1 - OFFSET #1 X0300(48) ~ X030F(63))
        public const int SPINDLE1_NCS_COVER_OPEN        = 48;   //X0300 SPINDLE #1 NCS COVER OPEN CHECK
        public const int SPINDLE1_NCS_COVER_CLOSE       = 49;   //X0301 SPINDLE #1 NCS COVER CLOSE CHECK
        public const int SPINDLE1_WHEEL_COVER_OPEN      = 50;   //X0302 SPINDLE #1 WHEEL COVER OPEN CHECK
        public const int SPINDLE1_WHEEL_COVER_CLOSE     = 51;   //X0303 SPINDLE #1 WHEEL COVER CLOSE CHECK
        public const int i0304                          = 52;   //X0304
        public const int SPINDLE1_WATER_CURTAIN_WATER   = 53;   //X0305 SPINDLE #1 WATER CURTAIN WATER SENSOR 
        public const int i0306                          = 54;   //X0306
        public const int i0307                          = 55;   //X0307
        public const int i0308                          = 56;   //X0308
        public const int SPINDLE1_NCS_WATER             = 57;   //X0309 SPINDLE #1 NCS WATER SENSOR
        public const int i030A                          = 58;   //X030A
        public const int i030B                          = 59;   //X030B 
        public const int i030C                          = 60;   //X030C 
        public const int SPINDLE1_DICING_NOZZLE_WATER   = 61;   //X030D SPINDLE #1 DICING NOZZLE WATER SENSOR
        public const int SPINDLE1_BLADE_CLEAN_WATER     = 62;   //X030E SPINDLE #1 BLADE CLEAN WATER SENSOR
        public const int SPINDLE1_COOLING_WATER         = 63;   //X030F SPINDLE #1 COOLING WATER SENSOR

        //(MODULE #2 - OFFSET #0  X0400(64) ~ X040F(79))
        public const int SPINDLE2_NCS_COVER_OPEN        = 64;   //X0400 SPINDLE #2 NCS COVER OPEN CHECK
        public const int SPINDLE2_NCS_COVER_CLOSE       = 65;   //X0401 SPINDLE #2 NCS COVER CLOSE CHECK
        public const int SPINDLE2_WHEEL_COVER_OPEN      = 66;   //X0402 SPINDLE #2 WHEEL COVER OPEN CHECK
        public const int SPINDLE2_WHEEL_COVER_CLOSE     = 67;   //X0403 SPINDLE #2 WHEEL COVER CLOSE CHECK
        public const int i0404                          = 68;   //X0404
        public const int SPINDLE2_WATER_CURTAIN_WATER   = 69;   //X0405 SPINDLE #2 WATER CURTAIN WATER SENSOR
        public const int i0406                          = 70;   //X0406
        public const int i0407                          = 71;   //X0407
        public const int i0408                          = 72;   //X0408
        public const int SPINDLE2_NCS_WATER             = 73;   //X0409 SPINDLE #2 NCS WATER SENSOR
        public const int i040A                          = 74;   //X040A
        public const int i040B                          = 75;   //X040B 
        public const int i040C                          = 76;   //X040C
        public const int SPINDLE2_DICING_NOZZLE_WATER   = 77;   //X040D SPINDLE #2 DICING NOZZLE WATER SENSOR
        public const int SPINDLE2_BLADE_CLEAN_WATER     = 78;   //X040E SPINDLE #2 BLADE CLEAN WATER SENSOR
        public const int SPINDLE2_COOLING_WATER         = 79;   //X040F SPINDLE #2 COOLING WATER SENSOR

        //(MODULE #2 - OFFSET #1 X0500(80) ~ X050F(95))
        public const int SHUTTER_CLOSE_SP1              = 80;   //X0500 SPINDLE1 SHUTTER CLOSE 
        public const int SHUTTER_OPEN_SP1               = 81;   //X0501 SPINDLE1 SHUTTER OPEN
        public const int i0502                          = 82;
        public const int SHUTTER_CLOSE_SP2              = 83;   //X0503 SPINDLE2 SHUTTER CLOSE
        public const int SHUTTER_OPEN_SP2               = 84;   //X0504 SPINDLE2 SHUTTER OPEN
        public const int ULDPkrUp                       = 85;   //X0505 UNLOADER PICKER UP  -> 25.1212 HK.PARK IO 추가 됨
        public const int ULDPkrDn                       = 86;   //X0506 UNLOADER PICKER DOWN    -> 25.1212 HK.PARK IO 추가 됨
        public const int SPINDLE_CRESH                  = 87;   //X0507 Y-AXIS COLLISION CHECK SENSOR
        public const int ULDStecker_TOP                 = 88;   //X0508 UNLOADER MATERIAL HEIGHT CHECK SENSOR
        public const int ULDStecker_BTM                 = 89;   //X0509 UNLOADER MATERIAL CHECK SENSOR
        public const int LDStecker_Top                  = 90;   //X050A LOADER MATERIAL HEIGHT CHECK SENSOR
        public const int LDStecker_BTM                  = 91;   //X050B LOADER MATERIAL CHECK SENSOR
        public const int SPINNER_UP                     = 92;   //X050C SPINNER UP CHECK    -> 25.1212 HK.PARK 이설비부터 스피너 테이블 업/다운 삭제 됨 !
        public const int SPINNER_DN                     = 93;   //X050D SPINNER DOWN CHECK  -> 25.1212 HK.PARK 이설비부터 스피너 테이블 업/다운 삭제 됨 !
        public const int i050E                          = 94;   //X050E
        public const int NOZZLE_WATER_WATER             = 95;   //X050F NOZZLE WATER WATER SENSOR

        //(MODULE #3 - OFFSET #0 X0600(96) ~ X060F(111))
        public const int WATER_CASE_LOCK                = 96;   //X0600 워터 케이스 락
        public const int WATER_CASE_UNLOCK              = 97;   //X0601 워터 케이스 언락
        public const int i0602                          = 98;   //X0602 
        public const int i0603                          = 99;   //X0603
        public const int i0604                          = 100;  //X0604
        public const int i0605                          = 101;  //X0605
        public const int i0606                          = 102;  //X0606
        public const int i0607                          = 103;  //X0607
        public const int i0608                          = 104;  //X0608
        public const int i0609                          = 105;  //X0609
        public const int MappingCam_ShutterClose        = 106;  //X060A 맵핑 카메라 셔터 클로우즈
        public const int MappingCam_ShutterOpen         = 107;  //X060B 맵핑 카메라 셔터 오픈
        public const int i060C                          = 108;  //X060C
        public const int i060D                          = 109;  //X060D
        public const int i060E                          = 110;  //X060E
        public const int i060F                          = 111;  //X060F

        //(MOUDLE #3 - OFFSET #1 X0700(112) ~ X070F(127))
        public const int SP1_NCS_OK                     = 112;  //X0700 SPINDLE 1 NCS OK
        public const int SP1_NCS_NG                     = 113;  //X0701 SPINDLE 1 NCS NG
        public const int SP2_NCS_OK                     = 114;  //X0702 SPINDLE 2 NCS OK
        public const int SP2_NCS_NG                     = 115;  //X0703 SPINDLE 2 NCS NG
        public const int i0704                          = 116;  //X0704
        public const int i0705                          = 117;  //X0705
        public const int i0706                          = 118;  //X0706
        public const int i0707                          = 119;  //X0707
        public const int i0708                          = 120;  //X0708
        public const int i0709                          = 121;  //X0709
        public const int i070A                          = 122;  //X070A
        public const int i070B                          = 123;  //X070B
        public const int i070C                          = 124;  //X070C
        public const int i070D                          = 125;  //X070D
        public const int RESET                          = 126;  //X070E 임시 리셋 스위치
        public const int i070F                          = 127;  //X070F

#if !_7200F && _7200E
        // 아날로그 T1 모듈 0 (128 ~ 255)
        public const int AI_DRIVE_AIR                   = 128;  // [AD 00] DRIVE AIR (1~5V / 0.1~1.05 Mpa)
        public const int AI_BLOW_AIR1                   = 144;  // [AD 01] BLOW AIR 1 (1~5V / 0.1~1.05 Mpa)
        public const int AI_BLOW_AIR2                   = 160;  // [AD 02] BLOW AIR 2 (1~5V / 0.1~1.05 Mpa)
        public const int AI_SPINDLE_AIR                 = 176;  // [AD 03] SPINDLE AIR (1~5V / 0.1~1.05 Mpa)
        public const int AI_PICKER_FLOW                 = 192;  // [AD 04] PICKER VACUUM FLOW (1~5V / 0~1 Mpa)
        public const int AI_BLOW_AIR1_FLOW              = 208;  // [AD 05] BLOW AIR 1 FLOW METER //20161012 phk 추가 (1~5V / 0.1~1.05 Mpa)
        public const int AI_BLOW_AIR2_FLOW              = 224;  // [AD 06] BLOW AIR 2 FLOW METER //20161012 phk 추가 (1~5V / 0.1~1.05 Mpa)
        public const int AI_PICKER_AIR                  = 240;  // [AD 07] BLOW AIR 3 (PICKER VACUUM) //20161012 phk 추가 (1~5V / 0.1~1.05 Mpa)

        //아날로그 T1 모듈 1 (256 ~ 383)
        public const int AI_STAGE1_WORK_VAC             = 256;  // [AD 08] STAGE 1 WORK VACUUM (0.05~5V / 0~100Kpa)
        public const int AI_STAGE1_CHUCK_VAC            = 272;  // [AD 09] STAGE 1 CHUCK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_STAGE2_WORK_VAC             = 288;  // [AD 10] STAGE 2 WORK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_STAGE2_CHUCK_VAC            = 304;  // [AD 11] STAGE 2 CHUCK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_SPINDLE_WORK_VAC            = 320;  // [AD 12] SPINNER WORK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_DRIVE_AIR_FLOW              = 336;  // [AD 13] DRIVE AIR FLOW METER //20161012 phk 추가 (1~5V / -50Kpa~0.75Mpa)
        public const int AI_SPINDLE1_WATER_FLOW         = 352;  // [AD 14] SPINDLE 1 WATER FLOW METER //20161012 phk 추가 (1~5V / 0.2 ~ 2)
        public const int AI_SPINDLE2_WATER_FLOW         = 368;  // [AD 15] SPINDLE 2 WATER FLOW METER //20161012 phk 추가 (1~5V / 0.2 ~ 2)

        //아날로그 모듈 2 (384 ~ 511)
        public const int AI_SP1_NCS                     = 384;  // [AD 16] SPINDLE 1 NCS  
        public const int AI_SP2_NCS                     = 400;  // [AD 17] SPINDLE 2 NCS
        public const int Al_SPINDLE_Air_FLOW            = 416;  // [AD 18] I_Al_SPINDLE_Air_FLOW
        public const int AI_SHEET_2EA_CHECK             = 432;  // [AD 19] I_AI_SHEET_2EA_CHECK (0~5V / )
        public const int Al_Dressing_St1Sp1             = 448;  // [AD 20] Dressing ST1 SP1 
        public const int Al_Dressing_St1Sp2             = 464;  // [AD 21] Dressing ST1 SP2 
        public const int Al_Dressing_St2Sp1             = 480;  // [AD 22] Dressing ST2 SP1 
        public const int Al_Dressing_St2Sp2             = 496;  // [AD 23] Dressing ST2 SP2 

        //아날로그 모듈 1 (512 ~ 639)
        public const int AI_LD_PK_VAC                   = 512;  // [AD 24]
        public const int Al16_10                        = 528;  // [AD 25] 
        public const int Al16_11                        = 544;  // [AD 26]
        public const int Al16_12                        = 560;  // [AD 27] 
        public const int Al16_13                        = 576;  // [AD 28] 
        public const int Al16_14                        = 592;  // [AD 29] 
        public const int Al16_15                        = 608;  // [AD 30] 
        public const int Al16_16                        = 624;  // [AD 31] 
#else
        // 아날로그 모듈 0 (128 ~ 135)
        public const int AI_DRIVE_AIR                   = 128;  // [AD 00] DRIVE AIR (1~5V / 0.1~1.05 Mpa)
        public const int AI_BLOW_AIR1                   = 129;  // [AD 01] BLOW AIR 1 (1~5V / 0.1~1.05 Mpa)
        public const int AI_BLOW_AIR2                   = 130;  // [AD 02] BLOW AIR 2 (1~5V / 0.1~1.05 Mpa)
        public const int AI_SPINDLE_AIR                 = 131;  // [AD 03] SPINDLE AIR (1~5V / 0.1~1.05 Mpa)
        public const int AI_PICKER_FLOW                 = 132;  // [AD 04] PICKER VACUUM FLOW (1~5V / 0~1 Mpa)
        public const int AI_BLOW_AIR1_FLOW              = 133;  // [AD 05] BLOW AIR 1 FLOW METER //20161012 phk 추가 (1~5V / 0.1~1.05 Mpa)
        public const int AI_BLOW_AIR2_FLOW              = 134;  // [AD 06] BLOW AIR 2 FLOW METER //20161012 phk 추가 (1~5V / 0.1~1.05 Mpa)
        public const int AI_PICKER_AIR                  = 135;  // [AD 07] BLOW AIR 3 (PICKER VACUUM) //20161012 phk 추가 (1~5V / 0.1~1.05 Mpa)

        //아날로그 모듈 0 (136 ~ 143)
        public const int AI_STAGE1_WORK_VAC             = 136;  // [AD 08] STAGE 1 WORK VACUUM (0.05~5V / 0~100Kpa)
        public const int AI_STAGE1_CHUCK_VAC            = 137;  // [AD 09] STAGE 1 CHUCK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_STAGE2_WORK_VAC             = 138;  // [AD 10] STAGE 2 WORK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_STAGE2_CHUCK_VAC            = 139;  // [AD 11] STAGE 2 CHUCK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_SPINDLE_WORK_VAC            = 140;  // [AD 12] SPINNER WORK VACUUM  (0.05~5V / 0~100Kpa)
        public const int AI_DRIVE_AIR_FLOW              = 141;  // [AD 13] DRIVE AIR FLOW METER //20161012 phk 추가 (1~5V / -50Kpa~0.75Mpa)
        public const int AI_SPINDLE1_WATER_FLOW         = 142;  // [AD 14] SPINDLE 1 WATER FLOW METER //20161012 phk 추가 (1~5V / 0.2 ~ 2)
        public const int AI_SPINDLE2_WATER_FLOW         = 143;  // [AD 15] SPINDLE 2 WATER FLOW METER //20161012 phk 추가 (1~5V / 0.2 ~ 2)

        //아날로그 모듈 1 (144 ~ 151)
        public const int AI_SP1_NCS                     = 144;  // [AD 16] SPINDLE 1 NCS  
        public const int AI_SP2_NCS                     = 145;  // [AD 17] SPINDLE 2 NCS
        public const int Al_SPINDLE_Air_FLOW            = 146;  // [AD 18] I_Al_SPINDLE_Air_FLOW
        public const int AI_SHEET_2EA_CHECK             = 147;  // [AD 19] I_AI_SHEET_2EA_CHECK (0~5V / )
        public const int a020                           = 148;  // [AD 20] 
        public const int a021                           = 149;  // [AD 21] 
        public const int a022                           = 150;  // [AD 22] 
        public const int a023                           = 151;  // [AD 23] 

        //아날로그 모듈 1 (152 ~ 159)
        public const int AI_LD_PK_VAC                   = 152;  // [AD 24] LOADER PICKER VACUUM
        public const int a025                           = 153;  // [AD 25] 
        public const int a026                           = 154;  // [AD 26]
        public const int a027                           = 155;  // [AD 27] 
        public const int a028                           = 156;  // [AD 28] 
        public const int a029                           = 157;  // [AD 29] 
        public const int a030                           = 158;  // [AD 30] 
        public const int a031                           = 159;  // [AD 31] 
#endif

        //ARRAY
        public static int[] Null = { };
        public static int[] NCSCoverOpen = { SPINDLE1_NCS_COVER_OPEN, SPINDLE2_NCS_COVER_OPEN };
        public static int[] NCSCoverClose = { SPINDLE1_NCS_COVER_CLOSE, SPINDLE2_NCS_COVER_CLOSE };
        public static int[] WheelCoverOpen = { SPINDLE1_WHEEL_COVER_OPEN, SPINDLE2_WHEEL_COVER_OPEN };
        public static int[] WheelCoverClose = { SPINDLE1_WHEEL_COVER_CLOSE, SPINDLE2_WHEEL_COVER_CLOSE };
        public static int[] StageWorkVac = { AI_STAGE1_WORK_VAC, AI_STAGE2_WORK_VAC };
        public static int[] StageChuckContck = { TABLE1_CHUCK_CONTACT, TABLE2_CHUCK_CONTACT };
        public static int[] SpindleCarbonBrushCheck = { SPINDLE1_CARBON_BRUSH_CHECK, SPINDLE2_CARBON_BRUSH_CHECK };
        public static int[] SpindleNCS_OK = { SP1_NCS_OK, SP2_NCS_OK };
        public static int[] SpindleNCS_NG = { SP1_NCS_NG, SP2_NCS_NG };
        public static int[] MSDC_FRAME_DOOR = { FRAME_DOOR_CLOSE_1, FRAME_DOOR_CLOSE_2, FRAME_DOOR_CLOSE_3, FRAME_DOOR_CLOSE_4, FRAME_DOOR_CLOSE_5, FRAME_DOOR_CLOSE_6, FRAME_DOOR_CLOSE_7, EMO_SW1, EMO_SW2, EMO_SW3, EMO_SW4, SPINDLE_RIGHT_DOOR_CLOSE, SPINDLE_LEFT_DOOR_CLOSE };

        public static int[] SPINDLE_BLADE_CLEAN_WATER = { SPINDLE1_BLADE_CLEAN_WATER, SPINDLE2_BLADE_CLEAN_WATER };
        public static int[] SPINDLE_DICING_NOZZLE_WATER = { SPINDLE1_DICING_NOZZLE_WATER, SPINDLE2_DICING_NOZZLE_WATER };
    }
}