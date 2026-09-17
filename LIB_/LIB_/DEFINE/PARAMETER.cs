using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIB_.DEFINE
{
    public class CMC
    {
        public const int Cnt = 500; // 공통 파라메타 버퍼 개수.
        public static double[] Is = new double[Cnt];
        public static string[] Name = new string[Cnt];

        public const int ManualRunRate = 0;    // 매뉴얼 동작시 가동율 , %
        public const int RunRate = 1;    // 자동운전시 가동율, %`
        public const int LogSaveSkip = 2;    // 가동로그 저장안함,1(USE)/0(NOT USE)
        public const int SkipStage1 = 3;    // 다이싱 테이블1 스킵 유무
        public const int SkipStage2 = 4;    // 다이싱 테이블1 스킵 유무
        public const int UseCleaner = 5;    // 클리너 스킵 유무 - 클리너 테이블 바 클리닝
        public const int UsePreAlign = 6;    // 프리얼라인 스킵 유무
        public const int UseMappingAlign = 7;    // 맵핑 얼라인 스킵 유무
        public const int SelectContack = 8;    // 콘텍 사용 선택 TRUE : NON-CONTACK , FALSE : CHUCK-CONTACK
        public const int UseThicknessMEasure = 9;    // 쉬트 2매 감지 센서 스킵 유무
        public const int UseMappingLowScaleCam = 10;   // 맵핑 얼라인 저배율 카메라 스킵 유무 26.0902 HK.PARK 현재 사용 안함
        public const int DirectMoveDeley = 11;   // 다이렉트 무브 함수 명령 실행 후 대기 시간 0초면 77msec, 100 이상이면 77msec  변경! 25.0117 HK.PARK 추가
        public const int BzOffTime = 12;   // Buzzer Off Time, Sec
        public const int BlickTime = 13;   // 타워램프 깜박임 시, Sec
        public const int LDPkPickUpDelay = 14;   // 로더 피커 픽업 대기 시간
        public const int LDPkPleceDelay = 15;   // 로더 피커 플레이스 대기 시간
        public const int ULDPkPickUpDelay = 16;   // 언로더 피커 픽업 대기 시간
        public const int ULDPkPlaceDelay = 17;   // 언로더 피커 플레이스 대기 시간
        public const int StageVacOnDelay = 18;   // 작업 테이블 진공 ON 대기 시간
        public const int StageRejectDelay = 19;   // 작업 테이블 파기 유지 시간
        public const int StandardRPM = 20;   // SPINDLE 속도, rpm 
        public const int WaterOnDelayTime = 21;   // 다이싱 가공 전 WATER ON DELAY 시간, msec
        public const int SpindleZDicingReadyPitch = 22;   // 다이싱 가공 대기 피치 (스테이즈 0점 위치에서의 피치-해당피치까진 빨리 내려감
        public const int CleanerTableVacOnDelay = 23;   // 클리너 테이블 진공 ON 대기 시간
        public const int CleanerTableRejectDelay = 24;   // 클리너 테이블 파기 유지 시간
        public const int GrapDelay = 25;   // 비전 영상 그랩 대기 시간
        public const int ComCamLamp = 26;   // 조명 콘트롤러 통신 COM 포트
        public const int NozzleMovedDelay = 27;   // nozzle move end delay msec
        public const int ComSpindleInverter1 = 28;   // 스핀들1 인버터 
        public const int ComSpindleInverter2 = 29;   // 스핀들2 인버터
        public const int UseSafetyMode = 30;   // 안전 스위치 모드 사용 유무 (2025년도 설비부터 추가됨)
        public const int UseCenterOffsetLogView = 31;   // 소재 센터 옵셋 적용 시 lot-end 후 로그 뷰어 사용 유무
        public const int UseDoorOpenScreen = 32;   // 도어 오픈 시 스크린 락 (0:미사용 1:사용)
        public const int PreAlignCamFovX = 33;   // 프리얼라인 카메라 FOV X 피치
        public const int PreAlignCamFovY = 34;   // 프리얼라인 카메라 FOV Y 피치
        public const int ThAlignStartX = 35;   // theta 얼라인 테스트 시작 X 위치
        public const int ThAlignStartY = 36;   // theta 얼라인 테스트 시작 Y 위치
        public const int ThAlignStartT = 37;   // theta 얼라인 테스트 시작 T 위치
        public const int ThAlignStartZ = 38;   // theta 얼라인 테스트 시작 Z 위치
        public const int ThAlignEndX = 39;   // theta 얼라인 테스트 끝 X 위치
        public const int ThAlignEndY = 40;   // theta 얼라인 테스트 끝 Y 위치
        public const int ThAlignEndT = 41;   // theta 얼라인 테스트 끝 T 위치
        public const int ThAlignEndZ = 42;   // theta 얼라인 테스트 끝 Z 위치
        public const int CuttingAutoDownInterlockPitch = 43;   // 런닝 중 오토 다운 (메뉴얼 다운) 안전 피치(해당 피치 이상 내려 가면 안됨.)
        public const int ChuckCenterInterlock = 44;   // 척센터값 입력 인터락 거리(mm)  // 22.0917 확인 필요! HK.PARK SET-UP창 INTERLOCK 5,8번 동일하게 들어가 있음???
        public const int Cal1DMarkPitch = 45;   // 1D 보정 마스터 글라스 피치, mm
        public const int Cal1DMarkCount = 46;   // 1D 보정 마스터 글라스 개수, ea
        public const int Spindle1CwMaxPos = 47;   // 스핀들1 MAX 위치
        public const int Spindle2CwMaxPos = 48;   // 스핀들2 MAX 위치
        public const int SpindleSefetyPitch = 49;   // 스핀들1/2 안전 거리 
        public const int Cal1DMappingCamYSt1Start = 50;   // 매핑 카메라 작업테이블 1 보정 시작 위치
        public const int Cal1DMappingCamZSt1Start = 51;
        public const int Cal1DSp1CamYSt1Start = 52;   // 스핀들1 카메라 작업 테이블 1 보정 시작 위치
        public const int Cal1DSp1CamZSt1Start = 53;
        public const int Cal1DSp2CamYSt1Start = 54;   // 스핀들2 카메라 작업 테이블 1 보정 시작 위치
        public const int Cal1DSp2CamZSt1Start = 55;
        public const int Cal1DMappingCamYSt2Start = 56;   // 매핑 카메라 작업 테이블 2 보정 시작 위치
        public const int Cal1DMappingCamZSt2Start = 57;
        public const int Cal1DSp1CamYSt2Start = 58;   // 스핀들1 카메라 작업 테이블 2 보정 시작 위치
        public const int Cal1DSp1CamZSt2Start = 59;
        public const int Cal1DSp2CamYSt2Start = 60;   // 스핀들2 카메라 작업 테이블 2 보정 시작 위치
        public const int Cal1DSp2CamZSt2Start = 61;
        public const int Cal1DSt1XMappingCamStart = 62;   // 매핑 카메라 작업 테이블 1 보정 시작 위치
        public const int Cal1DSt1ThMappingCamStart = 63;
        public const int Cal1DSt1XSp1CamStart = 64;   // 스핀들1 카메라 작업 테이블 1 보정 시작 위치
        public const int Cal1DSt1ThSp1CamStart = 65;
        public const int Cal1DSt1XSp2CamStart = 66;   // 스핀들2 카메라 작업 테이블 1 보정 시작 위치
        public const int Cal1DSt1ThSp2CamStart = 67;
        public const int Cal1DSt2XMappingCamStart = 68;   // 매핑 카메라 작업 테이블 2 보정 시작 위치
        public const int Cal1DSt2ThMappingCamStart = 69;
        public const int Cal1DSt2XSp1CamStart = 70;   // 스핀들1 카메라 작업 테이블 2 보정 시작 위치
        public const int Cal1DSt2ThSp1CamStart = 71;
        public const int Cal1DSt2XSp2CamStart = 72;   // 스핀들2 카메라 작업 테이블 2 보정 시작 위치
        public const int Cal1DSt2ThSp2CamStart = 73;
        public const int Sp1CamFovX = 74;   // 스핀들1 카메라 FOV X 피치
        public const int Sp1CamFovY = 75;   // 스핀들1 카메라 FOV Y 피치
        public const int Sp2CamFovX = 76;   // 스핀들2 카메라 FOV X 피치
        public const int Sp2CamFovY = 77;   // 스핀들2 카메라 FOV Y 피치
        public const int AngleSpec = 78;   // 두점의 THETA 스팩
        public const int HairLineSettingInterlock = 79;   // 스핀들 컷팅 라인과 카메라 간격 Y 인터락 피치 (mm) (헤어라인 셋팅시 Y값 인터락)
        public const int SP1St1ChuckContactResult = 80;   // 척- 콘텍 결과 값.
        public const int SP1St2ChuckContactResult = 81;
        public const int SP2St1ChuckContactResult = 82;
        public const int SP2St2ChuckContactResult = 83;
        public const int SP1NonContactResult = 84;   // 논-콘텍 결과 값
        public const int SP2NonContactResult = 85;
        public const int SP1NonSt1ChuckZeroSet = 86;   // 논-콘텍과 척-콘텍 간의 편차 제로 셋팅 값
        public const int SP1NonSt2ChuckZeroSet = 87;
        public const int SP2NonSt1ChuckZeroSet = 88;
        public const int SP2NonSt2ChuckZeroSet = 89;
        public const int MappingLowCamFovX = 90;   // 맵핑 저배율 카메라 FOV X 피치
        public const int MappingLowCamFovY = 91;   // 맵핑 저배율 카메라 FOV Y 피치
        public const int MappingCamFovX = 92;   // 맵핑 카메라 FOV X 피치
        public const int MappingCamFovY = 93;   // 맵핑 카메라 FOV Y 피치
        public const int ComCamLampT = 94;   // 테크닉스 컨포트 
        public const int HairLineCutDepth = 95;   // HAIR LINE DEPTH
        public const int HairLineCutXPitch = 96;   // HAIR LINE X DIR PITCH
        public const int HairLineCutXSpeed = 97;   // HAIR LINE X DIR SPEED
        public const int BeforPressingChuckWaterCleanCnt = 98;   // 소재 로딩전 스테이지 세척 물 횟수
        public const int BeforPressingChuckAirCleanCnt = 99;   // 소재 로딩전 스테이지 세척 에어 횟수
        public const int PatternErrCount = 100;  // 패턴 매칭 에러 발생시 REPEAT COUNTER
        public const int PatternErrPitchX = 101;  // 패턴 매칭 에러 발생시 REPEAT MATCH PITCH X
        public const int PatternErrPitchY = 102;  // 패턴 매칭 에러 발생시 REPEAT MATCH PITCH Y
        
        public const int StackerRepeatCount = 104;  // 스태커 반복 회수 (count)
        public const int StanderdSindleMountOD = 105;  // 기준 스핀들 마운트 외경 (플렌즈 외경) 0:49.5 / 1:46.8
        public const int StanderdBladeOD = 106;  // 기준 블레이드 OD 값 (블레이드 NEW 콘텍시 Z축 시작 위치 자동 변환 하려고!!)
        public const int StanderdSP1NonResult = 107;  // 기준 스핀들1 논-콘텍 결과값
        public const int StanderdSp1St1ChuckResult = 108;  // 기준 스핀들1 작업테이블1 척-콘텍 결과값
        public const int StanderdSp1St2ChuckResult = 109;
        public const int StanderdSP2NonResult = 110;  // 기준 스핀들2 논-콘텍 결과값
        public const int StanderdSp2St1ChuckResult = 111;  // 기준 스핀들2 작업테이블1 척-콘텍 결과값
        public const int StanderdSp2St2ChuckResult = 112;
        public const int Sp1St1ChuckOffset = 113;  // 기준 스핀들1 작업테이블1 척-콘텍 결과 옵셋값
        public const int Sp1St2ChuckOffset = 114;
        public const int Sp2St1ChuckOffset = 115;  // 기준 스핀들2 작업테이블1 척-콘텍 결과 옵셋값
        public const int Sp2St2ChuckOffset = 116;
        public const int TowerComPort = 117;  // 경광등 컴포트 (COM)
        public const int UseTower = 118;  // 경광등 사용 유무
        public const int InverterSendCnt = 119;  // 인버터 send 횟수 확인.
        public const int UseTowerMTBI = 120;  // 경광등 MTBI 표시 사용 유무
        public const int UseLeakWarningBuzzer = 121;  // 리크 경고 부져 사용 유무
        public const int UseThIndexOffset = 122;  // TH 인텍스 옵셋 사용 유무
        public const int LDPkrPicBarUpDownCount = 123;  // 로더 피커 바 픽업 후 업다운 반복 회수
        public const int LDPkrPicBarUpDownSpeed = 124;  // 로더 피커 바 픽업 후 업다운 반복 속도
        public const int SpindleRpmReachTime = 125;  // 스핀들 rpm 도달 확인 시간
        public const int UseMappingMarkCenterCheck = 126;  // 맵핑 카메라 마크 xy 센터 위치 검사 확인 사용 유무 
        public const int MappingMarkCenterCheckRepeat = 127;  // 맵핑 카메라 마크 xy 센터 위치 검사 반복 회수
        public const int LDPickPicUpDelay = 128;  // 로더 피커 자재 픽업 후 대기 시간 (msec)
        public const int AfterPressingChuckWaterCleanCnt = 129;  // 소재 작업 후 스테이지 세척 물 횟수
        public const int AfterPressingChuckAirCleanCnt = 130;  // 소재 작업 후 스테이지 세척 에어 횟수
        public const int AfterPressingChuckWater_Air1 = 131;  // 소재 작업 후 스테이즈 세척 물 사용 시 에어 커튼 1 사용 여부 
        public const int AfterPressingChuckWater_Air2 = 132;  // 소재 작업 후 스테이즈 세척 물 사용 시 에어 커튼 2 사용 여부 
        
        public const int Sp1CamCutLineDistanceX = 135;  // 스핀들1 카메라와 컷팅 라인간의 X거리 -> STAGE1
        public const int Sp1CamCutLineDistanceY = 136;  // 스핀들1 카메라와 컷팅 라인간의 Y거리 -> STAGE1
        public const int Sp2CamCutLineDistanceX = 137;  // 스핀들2 카메라와 컷팅 라인간의 X거리 -> STAGE1
        public const int Sp2CamCutLineDistanceY = 138;  // 스핀들2 카메라와 컷팅 라인간의 Y거리 -> STAGE1
        public const int Sp1CamMappingCamDistanceX = 139;  // 스핀들1 카메라와 맵핑 카메라간의 X 거리 (컷팅 라인 기준으로)
        public const int Sp1CamMappingCamDistanceY = 140;  // 스핀들1 카메라와 맵핑 카메라간의 Y 거리
        public const int Sp2CamMappingCamDistanceX = 141;  // 스핀들2 카메라와 맵핑 카메라간의 X 거리
        public const int Sp2CamMappingCamDistanceY = 142;  // 스핀들2 카메라와 맵핑 카메라간의 Y 거리
        public const int MappingHighLowScaleCamDistanceX = 143;  // 맵핑 저배율 카메라와 고배율 카메라간의 X 거리
        public const int MappingHighLowScaleCamDistanceY = 144;
        public const int MappingHighLowScaleCamDistanceZ = 145;
        public const int MappingCamST1FocusPos = 146;  //맵핑 카메라 작업테이블1 포커스 위치(Z축) 
        public const int MappingCamST2FocusPos = 147;
        public const int SP1CamST1FocusPos = 148;
        public const int SP1CamST2FocusPos = 149;
        public const int SP2CamST1FocusPos = 150;
        public const int SP2CamST2FocusPos = 151;
        public const int MappingCameraSt1SP1Offset = 152;  //매핑카메라 기준으로 St1 SP1 포커스 옵셋거리
        public const int MappingCameraSt1SP2Offset = 153;  //매핑카메라 기준으로 St1 SP2 포커스 옵셋거리
        public const int MappingCameraSt2SP1Offset = 154;  //매핑카메라 기준으로 St2 SP1 포커스 옵셋거리
        public const int MappingCameraSt2SP2Offset = 155;  //매핑카메라 기준으로 St2 SP2 포커스 옵셋거리
        public const int SP1ST1_ContactDownPos = 156; //척-콘택시 해당 위치 이상 내려 가면 안됨 해당 위치까지 왔으면 알람
        public const int SP1ST2_ContactDownPos = 157;
        public const int SP2ST1_ContactDownPos = 158;
        public const int SP2ST2_ContactDownPos = 159;
        public const int ChuckContactSpeed = 160; //척-콘텍 콘텍 속도
        public const int ChuckContactPitch = 161; //척-콘텍 피치
        public const int ChuckContactDistance = 162; //척-콘텍 거리
        public const int UseChuckContactStartPitch = 163; //사용 블레이드(USE) 척 콘텍 시작 피치 (콘텍 위치로 부터 떨어진 피치) (mm)
        public const int SP1NonContactDownPos = 164;  // 논-콘텍시 해당 위치 이상 내리면 안됨 해당 위치까지 왔으면 알람
        public const int SP2NonContactDownPos = 165;
        
        public const int SP1RepeatMaxOverPitch = 169;  // 스핀들 1 최대 반복 편차(mm)
        public const int SP2RepeatMaxOverPitch = 170;
        public const int SPStartBuffer = 171;  // 스핀들 센싱 후  업 피치 (시작 위치)(mm)
        public const int NocContackSearchSpd = 172;  // 스핀들 NCS SEARCH 속도(mm/sec)
        public const int NonContackWaterDelay = 173;  // 논 콘텍 워터 ON 대기 시간 (msec)
        public const int NonContackAirDelay = 174;  // 논 콘텍 에어 ON 대기 시간 (msec)
        public const int SP1Repeat1Retry = 175;  // 스핀들 1 최소 반복 편차(mm)
        public const int SP2Repeat1Retry = 176;
        public const int SP1Repeat12Retry = 177;  // 스핀들 1 1,2회 반복 편차(mm)
        public const int SP2Repeat12Retry = 178;
        public const int WorkedCleanCnt = 179;  // 다이싱 작업 완료 후 소재 에어 클리너 반복 회수 (count)
        public const int UseChkOverCutting = 180;  // 오버 컷 체크 사용 유무 
        public const int WorkedWaterCleanCnt = 181;  // 다이싱 작업 완료 후 소재 워터 클리너 반복 회수 (count)
        public const int WorkedWater_Air1 = 182;  // 다이싱 작업 완료 후 소재 클린 물 사용 시 에어 커튼 1 사용 여부 
        public const int WorkedWater_Air2 = 183;  // 다이싱 작업 완료 후 소재 클린 물 사용 시 에어 커튼 2 사용 여부 
        public const int WarpageSensorMappingCamOffsetX = 184;  // 어페이지 체크 센서와 맵핑 카메라 옵셋 피치 X (mm)
        public const int WarpageSensorMappingCamOffsetY = 185;  // 어페이지 체크 센서와 맵핑 카메라 옵셋 피치 Y (mm)

        public const int WarpageSt1ContackEndPos = 186;  // 어페이지 센서 테이블1 콘텍 END  위치 (mm)
        public const int WarpageSt2ContackEndPos = 187;  // 어페이지 센서 테이블2 콘텍 END  위치 (mm)
        public const int WarpageContackSpd = 188;  // 어페이지 센서 콘텍 속도 (mm/sec)
        
        public const int UseVacuumLimitNotWirte     = 189;  // 척테이블 최소값 무조건 30으로 진행 유무
        public const int kerfMeasureSpec = 190;  // 커프 측정 커프 폭 스팩 (±mm)
        public const int KerfMeasureFiltering = 191;  // 커프 측정 이미지 필터링 사용 유무 (1:사용 / 0:미사용)
        public const int SPUseStartUpPitch = 192;  // NON-CONTACT USE시 START UP PITCH (mm)
        public const int SpinnerHomeEndDelay = 193;  // 스피너 작업 완료 후 home 완료 후 대기 시간 (msec)
        public const int SpinnerReadyEndDelay = 194;  // 스피너 작업 완료 후 대기 위치 이송 후 대기시간 (msec)
        public const int ULDPkPickUpOffsetPitch = 195;  // 언로더 피커 자재 픽업 시 업 피치 (mm)
        public const int SetBladeExposure = 196;  // 블레이드 exposure 값 설정 (0:공통 common/1:개별 individual)
        public const int ComBladeExposureValue = 197;  // 블레이드 exposure 공통 값 (mm)
        public const int AutoRunningLoginModeCheckTime = 198;  // 설비 구동 중에 로그인 master면 operator로 자동 전환되는 시간 (msec)
        public const int SpComPortState = 199;  // 스핀들 통신 상태 실시간 확인 (1:ERROR / 0:NOT ERROR)
        public const int Sp1St1CuttingOffset = 200;  // 다이싱 테이블1 커팅시 스핀들1 Z축 옵셋 피치 (mm)
        public const int Sp2St1CuttingOffset = 201;  // 다이싱 테이블1 커팅시 스핀들2 Z축 옵셋 피치 (mm)
        public const int Sp1St2CuttingOffset = 202;  // 다이싱 테이블2 커팅시 스핀들1 Z축 옵셋 피치 (mm)
        public const int Sp2St2CuttingOffset = 203;  // 다이싱 테이블2 커팅시 스핀들2 Z축 옵셋 피치 (mm)
        public const int SlitCutSp1St1CuttingOffset = 204;  // [두께측정 커팅 모드] 다이싱 테이블1 커팅시 스핀들1 Z축 옵셋 피치 (mm)
        public const int SlitCutSp2St1CuttingOffset = 205;  // [두께측정 커팅 모드] 다이싱 테이블1 커팅시 스핀들2 Z축 옵셋 피치 (mm)
        public const int SlitCutSp1St2CuttingOffset = 206;  // [두께측정 커팅 모드] 다이싱 테이블2 커팅시 스핀들1 Z축 옵셋 피치 (mm)
        public const int SlitCutSp2St2CuttingOffset = 207;  // [두께측정 커팅 모드] 다이싱 테이블2 커팅시 스핀들2 Z축 옵셋 피치 (mm)
        public const int OverCutCheckOffsetZ1 = 208;  // [과절단] SIG CHECK Z1 OFFSET
        public const int OverCutCheckOffsetZ2 = 209;  // [과절단] SIG CHECK Z2 OFFSET
        public const int OverCutCheckDelay = 210;  // [과절단] SIG CHECK DELAY TIME
        public const int StX1_CheckPointPos = 211;  // 맵핑 카메라 작업 테이블 X1축 기준점 위치 (mm) 
        public const int StT1_CheckPointPos = 212;  // 맵핑 카메라 작업 테이블 T1축 기준점 위치 (mm) 
        public const int StX2_CheckPointPos = 213;  // 맵핑 카메라 작업 테이블 X2축 기준점 위치 (mm)
        public const int StT2_CheckPointPos = 214;  // 맵핑 카메라 작업 테이블 T2축 기준점 위치 (mm)
        public const int UseStagePlaceSheetCheck = 215;  // 작업 테이블 로더 피커 쉬트 플레이스 전 진공 확인 유무 (0:미사용/1:사용)
        public const int SpinnerMaxSpeed = 216;  // 스피너 max 속도 (rpm)
        public const int LaserSensorOffsetVolt = 217;  // 레이져 센서 편차 옵셋 값 (V)
        public const int LaserMeasureSt1ZPos = 218;  // 레이져 두께 측정 STAGE1 ZERO SET Z 위치 (mm)
        public const int LaserMeasureSt1ZeroVolt = 219;  // 레이져 STAGE1 ZERO CONTACT 값 (V)
        public const int LaserMeasureSt2ZeroVolt = 220;  // 레이져 STAGE2 ZERO CONTACT 값 (V)
        public const int UseWorkVacuumLimitNotWirte = 221;  // 작업테이블 최소값 무조건 30으로 진행 유무

        public const int MeasureDelay = 223;  // 모션 이송 후 측정 대기 시간 (msec)
        public const int MeausreMovingSpdX = 224;  // 두께 측정 위치 이송 축 X 속도 (mm/sec)
        public const int MeausreMovingSpdY = 225;  // 두께 측정 위치 이송 축 Y 속도 (mm/sec)
        public const int LaserMeasureSt2ZPos = 226;  // 레이져 두께 측정 STAGE2 ZERO SET Z 위치 (mm)

        public const int TempComPort = 229;  // 온도계 통신 포트 (COM)
        public const int PowerMeterComPort = 230;  // 전력계 통신 포트 (COM)
        public const int VisionAlignShortMovingSpd = 231;  // 맵핑 카메라 얼라인 짧은 거리 이송 속도 (mm/sec)
        public const int VisionAlignLongMovingSpd = 232;  // 맵핑 카메라 얼라인 긴 거리 이송 속도 (mm/sec)
        public const int UseChuckContactWheelCoverOpen = 233;  // 척-콘텍 시 휠 커버 OPEN 사용 유무 (0:미사용/1:사용)
        public const int UseYIndexOffset = 234;  // Y 인덱스 옵셋값 사용 유무 (0:미사용/1:사용)
        public const int MMI_RunColor = 235;  // MMI RUN 색상 설정.
        public const int MMI_IdleColor = 236;  // MMI IDLE 색상 설정
        public const int MMI_ErrColor = 237;  // MMI ERROR 색상 설정
        public const int MeasureStartEndMargin = 238;  // 두께 측정 라인 시작/끝 위치 마진 (mm)
        public const int UseMeasureOption = 239;  // 두께 측정 옵션 (0:레이셔 센서 측정/1:필름+소재 두께 정보)
        public const int Sp1CamSt2_CutLineDistanceX = 240;  // 스핀들1 카메라와 컷팅 라인간의 X거리 -> STAGE2
        public const int Sp1CamSt2_CutLineDistanceY = 241;  // 스핀들1 카메라와 컷팅 라인간의 Y거리 -> STAGE2
        public const int Sp2St2_CamCutLineDistanceX = 242;  // 스핀들2 카메라와 컷팅 라인간의 X거리 -> STAGE2
        public const int Sp2St2_CamCutLineDistanceY = 243;  // 스핀들2 카메라와 컷팅 라인간의 Y거리 -> STAGE2
        public const int UseBeforCleanTableCleanning = 244;  // 작업 전 클리너 테이블 세척 사용 유무 (0:미사용/1:사용)
        public const int UseMSDCAutoClose = 245;   // MSDC 확인 완료 후 FORM CLOSE (0:MANUAL / 1:AUTO)
        public const int UseSecussImageSave = 246;  // OK 이미지 저장 여부 (0:미저장/1:저장)
        public const int UseFailImageSave = 247;  // NG 이미지 저장 여부 (0:미저장/1:저장)
        public const int ChuckNonResultInterlockPitch = 248;  // 척-논 결과값 인터락 피치 (mm)
        public const int TrainAngleSpec = 249;  // 마크 이미지 th 스팩 각도
        public const int UseLogPostion = 250;  // 모터 이송 위치 로그 사용 유무 (0:미사용 / 1:사용)
        public const int ManualAlignPontYInterlockPitch = 251;  // 메뉴얼 얼라인 1/2 포인트 Y 인터락 피치 (mm) 
        public const int StageCleanningAngle = 252;  // 테이블 세척 각도 STAGE CLEANNING ANGLE (± ˚)
        public const int UseSpnidleCrashInterlock = 253;  // 스핀들 충돌 위치 확인 인터락 사용 유무 (0미사용/1사용)
        public const int StageLaserCalPitchX = 254;  // 레이져 센서 테이블 척 CAL' X 피치
        public const int StageLaserCalPitchY = 255;  // 레이져 센서 테이블 척 CAL' Y 피치
        public const int St1ChuckAverage = 256;  // 테이블1 레이져 척 평단 평균 값
        public const int St2ChuckAverage = 257;  // 테이블2 레이져 척 평단 평균 값
        public const int UseChuckAverage = 258;  // 테이블 레이져 기준 값 척 평단 평균 값으로 사용 유무
        public const int LaserMeasureInterlockThicness = 259;  // 레이져 두께 측정 인터락 최대 값 (mm)
        public const int LaserMeasureInterlockMinThicness = 260;  // 레이져 두께 측정 인터락 최소 값 (mm)
        public const int UseLaserMeasureInterlockChecking = 261;  // 레이져 두께 측정 인터락 사용 유무 (0:미사용/1:사용)
        
        public const int CheckChipSizeInspectionDelayTime = 263;  // 칩사이즈 검사 정지 시 설비 다운 대기 시간 (msec)
        public const int KerfCheckLineLimitRange = 264;  // 커프 폭 확인 라인 리미트 범위 (mm) 만약 값 0이면 0.005로 확인 함!
        public const int ULDPkrBarCleanningRepeatCnt = 265;  // 언로더 피커 소재 크리닝 회수 (cnt)
        public const int ULDPkrBarCleanningSpeed = 266;  // 언로더 피커 소재 크리닝 속도 (mm/sec)
        public const int CamCalibrationPitch    = 267;  // 카메라 켈리브레이션 피치 (mm)
        public const int PreAlignCamPixelX      = 268;  // 프리얼라인 카메라 X 픽셀 (pxl)
        public const int PreAlignCamPixelY      = 269;  // 프리얼라인 카메라 Y 픽셀 (pxl)
        public const int MappingCamPixelX       = 270;  // 맵핑 카메라 X 픽셀 (pxl)
        public const int MappingCamPixelY       = 271;  // 맵핑 카메라 Y 픽셀 (pxl)
        public const int SpindleCamPixelX       = 272;  // 스핀들 카메라 X 픽셀 (pxl)
        public const int SpindleCamPixelY       = 273;  // 스핀들 카메라 Y 픽셀 (pxl)
        public const int PreAlignCamResolutionX = 274;  // 프리얼라인 카메라 X 픽셀 분해능 (mm/pxl)
        public const int PreAlignCamResolutionY = 275;  // 프리얼라인 카메라 Y 픽셀 분해능 (mm/pxl)
        public const int MappingCamResolutionX  = 276;  // 맵핑 카메라 X 픽셀 분해능 (mm/pxl)
        public const int MappingCamResolutionY  = 277;  // 맵핑 카메라 Y 픽셀 분해능 (mm/pxl)
        public const int Sp1CamResolutionX      = 278;  // 스핀들1 카메라 X 픽셀 분해능 (mm/pxl)
        public const int Sp1CamResolutionY      = 279;  // 스핀들1 카메라 Y 픽셀 분해능 (mm/pxl)
        public const int Sp2CamResolutionX      = 280;  // 스핀들2 카메라 X 픽셀 분해능 (mm/pxl)
        public const int Sp2CamResolutionY      = 281;  // 스핀들2 카메라 Y 픽셀 분해능 (mm/pxl)
        public const int MappingLCamResolutionX = 282;  // 맵핑L 카메라 X 픽셀 분해능 (mm/pxl)
        public const int MappingLCamResolutionY = 283;  // 맵핑L 카메라 Y 픽셀 분해능 (mm/pxl)
        public const int PreAlignCamCalibrationPitch = 284;  // 프리얼라인 켈리브레이션 피치 (mm)
        public const int PreAlignTrainAngleSpec = 285;  // 프리얼라인 마크 등록 각도 스팩 (± ˚)
        
        public const int UseBeforeStageCleaning = 287;  // 작업 전 척 크리닝 사용 유무
        public const int UseAfterStageCleaning = 288;  // 작업 후 척 크리닝 사용 유무
        public const int UseMSDC = 289;  // MSDC 모드 사용 유무
        public const int UesRecipeChageHairlineChecking = 290;  // recipe 변경 시 헤어라인 확인 기능 사용 유무 (0:skip, 1:use)
        public const int UseBladeUseCycle = 291;  // 블레이드 사용 주기 데이터로 인터락 확인 사용 유무 (0:not use, 1:use)
        public const int UsePicUpBeforeSensorChecking = 292;  // 피커 소재 픽업 전 소재 유무 센서 확인 사용 유무 (0skip, 1use)
        public const int ChkStageWaterCurtain = 293;  // 작업 테이블 워터 사용 모드 (0:SAWWING 시에 - -> +로 이송 시 에만 동작 / 1:설비 RUN 중 항시 ON)
        public const int UseLeakAlarm = 294;  // 설비 누수 알람 사용 유무 (0:skip / 1:use)
        public const int ULDPkrBarCleanedRepeatCnt = 295;  // 언로더 피커 소재 크리닝 회수 (cnt)
        public const int UseULDPkrBeforeCleaner = 296;  // 언로더 피커 바 클리닝 전 에러 샤워 사용 유무
        public const int UseULDPkrAfterCleaner = 297;  // 클리너 스킵 유무 - 언로더 피커 바 클리닝 후 에러 샤워 사용 유무
        public const int UseMachineExposureInterlock = 298;  // 설비 익스포져 인터락 확인 사용 유무 (0:not use, 1:use)
        public const int OptionPreAlignFind = 299;  // 프리 얼라인 검사 모드 (0:NCC, 1:EdageFind)
        public const int PreAlignCamCenterLineWidthOffsetX = 300;  // 프리 얼라인 센터 라인 WIDTH 옵셋 X(픽셀)
        public const int EdageFindBlob = 301;  // 프리 얼라인 엣지파인드 검사 시 블롬 옵션 사용 유무
        public const int CalSpeedX = 302;  // 1D 켈리브레이션 X축 속도 (msec)
        public const int CalSpeedY = 303;  // 1D 켈리브레이션 Y축 속도 (msec) 
        public const int CalSpeedZ = 304;  // 1D 켈리브레이션 Z축 속도 (msec)
        public const int UseCalMutiCutCount = 305;  // 멀티 컷팅 시 자동 전체 수량 연산 사용 (0:skip / 1:use)
        public const int UseCleanerTableBarChecking = 306;  // 클린 테이블 작업 전 테이블 자재 확인 사용 (0:skip / 1:use)
        public const int Use3PointAngleCheck = 307;  // 소재 3점 앵글 확인 인터락 사용 (0:skip / 1:use)
        public const int Angle3PointSpec = 308;  // 소재 3점 앵글 90도 스팩 ()
        public const int UseWaterCaseDoorCheck = 309;  // 워터 케이스 도어 확인 센서 체크 사용 유무 (0:skip / 1:use)
        public const int CalFindDelay = 310;   // 1D 켈리브레이션 FIND 대기시간 (msec)
        public const int BeforPressingChuckWater_Air1 = 311;  // 소재 작업 전 스테이즈 세척 물 사용 시 에어 커튼 1 사용 여부 
        public const int BeforPressingChuckWater_Air2 = 312;  // 소재 작업 전 스테이즈 세척 물 사용 시 에어 커튼 2 사용 여부 
        public const int BeforePressingChuckAir1 = 313;  // 소재 작업 전 스테이즈 세척 에어 사용 시 에어 커튼 1 사용 여부
        public const int BeforePressingChuckAir2 = 314;  // 소재 작업 전 스테이즈 세척 에어 사용 시 에어 커튼 2 사용 여부
        public const int AfterPressingChuckAir1 = 315;  // 소재 작업 후 스테이지 세척 에어 사용 시 에어 커튼 1 사용 여부
        public const int AfterPressingChuckAir2 = 316;  // 소재 작업 후 스테이지 세척 에어 사용 시 에어 커튼 2 사용 여부
        public const int WorkedAir1 = 317;  // 다이싱 작업 완료 후 소재 클린 에어 사용 시 에어 커튼 1 사용 여부
        public const int WorkedAir2 = 318;  // 다이싱 작업 완료 후 소재 클린 에어 사용 시 에어 커튼 2 사용 여부
        public const int SleepMode = 319;  // 슬립 모드 0이면 확인 안함 (sec)
        public const int UseChuckNonOffsetZero = 320;  // 척-논 콘텍 후 옵셋 0 값 적용 사용유무 
        public const int SpindleZOffsetPLimit = 321;  // 스핀들 z축 옵셋 +리미트 값
        public const int SpindleZOffsetNLimit = 322;  // 스핀들 z축 옵셋 -리미트 값
        public const int UseFirstSawZPosChecking = 323;  // 바의 첫컷팅 전에 컷팅 위치와 척콘텍 위치보다 크면 인터락 사용 유무 
        public const int SawingDownInterlockOffset = 324;  // 첫장 다이싱 다운 위치 인터락 옵셋 피치 
        public const int CenterOffsetMinimum = 325;  // 센터 옵셋 옵셋 값 최소값 -0.06 
        public const int CenterOffsetMaximum = 326;  // 센터 옵셋 옵셋 값 최대값 0.06

        public const int ContactRetryPLimit = 327;  // UI 티칭 인터락 - 콘텍 리트라이 + 값 인터락
        public const int ContactRetryNLimit = 328;  // UI 티칭 인터락 - 콘텍 리트라이 - 값 인터락
        public const int RepeatInterlock = 329;  // UI 티칭 인터락 - 1st/2st 리피트 인터락  

        public const int UseBladeChangeNCSWaterOn = 330;  // 블레이드 체인지 중에 NSC 워터 항시 온!
        public const int UseACS = 331;  // acs write 사용 유무
        public const int UseAwaysErrBuzzerOn = 332;
        public const int UseACSParaWrite = 333;

        public const int UseAirOnBeforeNonContactCoverOpen = 335;  // 논콘텍 커버 오픈 전 에어 사용 유무

        public const int NonBeforeCoverOpenAirOnTime = 336;

        public const int PreAlignSearchRoiW_L = 337;  // 프리 얼라인 확대바 ROI - WIDTH (PIXEL)
        public const int PreAlignSearchRoiH_L = 338;  // 프리 얼라인 확대바 ROI - HEIGHT (PIXEL)
        public const int PreAlignSearchRoiOffsetX_L = 339;  // 프리 얼라인 확대바 검사 ROI 옵셋 X

        public const int PreAlignStage1_OffsetX1_L = 340;  // 프리 얼라인 확대바 테이블1 옵셋 X1
        public const int PreAlignStage1_OffsetY1_L = 341;  // 프리 얼라인 확대바 테이블1 옵셋 Y1
        public const int PreAlignStage1_OffsetX2_L = 342;  // 프리 얼라인 확대바 테이블1 옵셋 X2
        public const int PreAlignStage1_OffsetY2_L = 343;  // 프리 얼라인 확대바 테이블1 옵셋 Y2

        public const int PreAlignStage2_OffsetX1_L = 344;  // 프리 얼라인 확대바 테이블2 옵셋 X1
        public const int PreAlignStage2_OffsetY1_L = 345;  // 프리 얼라인 확대바 테이블2 옵셋 Y1
        public const int PreAlignStage2_OffsetX2_L = 346;  // 프리 얼라인 확대바 테이블2 옵셋 X2
        public const int PreAlignStage2_OffsetY2_L = 347;  // 프리 얼라인 확대바 테이블2 옵셋 Y2


        public const int PreAlignSearchRoiW_S = 350;  // 프리 얼라인 소형바 ROI - WIDTH (PIXEL)
        public const int PreAlignSearchRoiH_S = 351;  // 프리 얼라인 소형바 ROI - HEIGHT (PIXEL)
        public const int PreAlignSearchRoiOffsetX_S = 352;  // 프리 얼라인 소형바 검사 ROI 옵셋 X

        public const int PreAlignStage1_OffsetX1_S = 353;  // 프리 얼라인 소형바 테이블1 옵셋 X1 (검사값 - 옵셋값) = 실제값!!!
        public const int PreAlignStage1_OffsetY1_S = 354;  // 프리 얼라인 소형바 테이블1 옵셋 Y1
        public const int PreAlignStage1_OffsetX2_S = 355;  // 프리 얼라인 소형바 테이블1 옵셋 X2
        public const int PreAlignStage1_OffsetY2_S = 356;  // 프리 얼라인 소형바 테이블1 옵셋 Y2

        public const int PreAlignStage2_OffsetX1_S = 357;  // 프리 얼라인 소형바 테이블2 옵셋 X1
        public const int PreAlignStage2_OffsetY1_S = 358;  // 프리 얼라인 소형바 테이블2 옵셋 Y1
        public const int PreAlignStage2_OffsetX2_S = 359;  // 프리 얼라인 소형바 테이블2 옵셋 X2
        public const int PreAlignStage2_OffsetY2_S = 360;  // 프리 얼라인 소형바 테이블2 옵셋 Y2

        public const int PreAlignOffsetT_Limit = 361;  // 프리 얼라인 옵셋 T 리미트값
        public const int PreAlignOffsetX_MLimit = 362;  // 프리 얼라인 옵셋 x -리미트값
        public const int PreAlignOffsetX_PLimit = 363;  // 프리 얼라인 옵셋 x +리미트값
        public const int PreAlignOffsetY_MLimit = 364;  // 프리 얼라인 옵셋 y -리미트값
        public const int PreAlignOffsetY_PLimit = 365;  // 프리 얼라인 옵셋 y +리미트값

        public const int PreAlignStage1_MC_OffsetX = 366;  // 프리 얼라인 - 작업 테이블1 기구 옵셋 X
        public const int PreAlignStage1_MC_OffsetY = 367;  // 프리 얼라인 - 작업 테이블1 기구 옵셋 Y
        public const int PreAlignStage2_MC_OffsetX = 368;  // 프리 얼라인 - 작업 테이블2 기구 옵셋 X
        public const int PreAlignStage2_MC_OffsetY = 369;  // 프리 얼라인 - 작업 테이블2 기구 옵셋 Y

        public const int UseMovingErrorOneMoreCheck         = 370;  // 모터구동에러 한번 더 확인 사용 !
        
        public const int WarningRunDownDelayTime            = 372;  // 워닝 대기 시간 - mathcing fail 후 


        public const int PreAlignLightS                     = 373;  // 프리얼라인 조명 공통으로 변경 25.1126 hk.park
        public const int PreAlignLightC                     = 374;  // 프리얼라인 조명 공통으로 변경 25.1126 hk.park

        public const int ULDPkrRepeatCnt                    = 375;  // 언로더 피커 클리닝 반복 회수 
        public const int UseSpinnerTableUpDn                = 376;  //  스피너 테이블 업/다운 실린더 사용 유무 (25.1212 HK.PARK 스피너 실린더 제거됨 - 언로더 피커 Z축 다운으로 변경!)
        public const int UseULDPkCleaning                   = 377;  // 언로더 피커 클리닝 사용 유무
        public const int UseULDPkMagneticCylinder           = 378;  // 언로더 피커 마그네틱 실린더 사용 유무 

        public const int UsePreAlignLight16                 = 379;  // 프리얼라인 채널 16번 변경 사용 유무
        public const int UseRunDown_NotBar                  = 380;  // 런다운 확인 - 소재 없이 10분경과시 설비 강제 정지!
        public const int UseMappingLowCam                   = 381;  // 맵핑 저배율 카메라 얼라인 사용 유무 
        public const int UseMappingCamDoorManual            = 382;  // 맵핑 카메라 도어 수동 모드 (false : 자동 기존 방식 / true : 수동 조그 및 피치 이송 시 OPEN 후 이송 (+방향만)) 

        public const int ElectricBoxTempCheckValue          = 383;  // 전장박스 온도값 확인

        public const int PreAlignCamMarkRoiW                = 384;  //프리 얼라인 ROI - WIDTH (PIXEL) 
        public const int PreAlignCamMarkRoiH                = 385;  //프리 얼라인 ROI - HEIGHT (PIXEL)
        public const int PreAlignMarkRoiOffsetX             = 386;  // 프리 얼라인 트레인 ROI 옵셋 X

        public const int RunDownCheckTime                   = 387;  // 런-다운 현상 확인 시간 (sec) 

        public const int UseLDPkrVacuumCheck                = 388;  // 로더 피커 진공 센서 확인 사용 유무 

        public const int UseNonContactCleanTrayCheck        = 389;  // 논-콘텍 크린 에러 한번더 확인 사용 유무
        public const int NonContactCleanTrayOnOffTime       = 390;  // 논-콘텍 크린 에러 한번더 확인 에어 on/off 대기 시간
        public const int NonContactCleanTrayOnOffRepeat     = 391;  // 논-콘텍 크린 에러 한번더 확인 에어 on/off 반복 회수

        public const int UseCheckRearTimeDoorState          = 392;  // 도어 오픈 상태 실시간 확인 !
        public const int SelectWaterErr                     = 393;  // 다이싱 워터 알람 T:WARNNING / F:ERROR

        public const int UseIndexParaAutoSave               = 394;  // 신축성 값 자동 저장. 
        public const int IndexAutoSaveBackUpDataCount       = 395;  // 신축성 자동 저장 시 백업 데이터 회수 (MAX 10회) - 0이면 사용 안함!
        public const int IndexAutoSaveParaOffsetPitch       = 396;  // 신축성 자동 저장 시 확인 데이터에서 +/- 옵셋 값!

        public const int UseCleanInfoAutoChange             = 397;  // lot-validation 후 크리닝 정보 기본값으로 자동 변경.

        public const int AutoFocusGrapDelay                 = 398;

        public const int UseAI                              = 399;  // ai engine 사용 유무 

        public const int MappingCamLSearchRoiW              = 400; // 맵핑 얼라인 로우 ROI - WIDTH (PIXEL) 공통으로 변경!
        public const int MappingCamLSearchRoiH              = 401; // 맵핑 얼라인 로우 ROI - HEIGHT (PIXEL) 공통으로 변경!

        public const int UseASC_AddPara                     = 402;  // asc 1028,1029,1030 rms 값 추가.
        public const int UseBladeThicknessCheck             = 403;  // 설비 Start 전에 블레이드 두께 정보 확인 사용 유무.

        public const int UseAI_SideMarkCheck                = 404;  // ai engine 사용시 사이드에 걸린 마크 fov 화면으로 이송/
        public const int AI_SideMarkCheckPixel              = 405;  // ai engine 사용시 사이드에 걸린 마크 확인 피치 

        public const int MitutoyoControllerComPort          = 406;  // 두께측정 모듈 통신 포트

        public static int[] PreAlignMCOffsetX = { PreAlignStage1_MC_OffsetX, PreAlignStage2_MC_OffsetX };
        public static int[] PreAlignMCOffsetY = { PreAlignStage1_MC_OffsetY, PreAlignStage2_MC_OffsetY };

        public static int[] PreAlignOffset_SX1 = { PreAlignStage1_OffsetX1_S, PreAlignStage2_OffsetX1_S };
        public static int[] PreAlignOffset_SY1 = { PreAlignStage1_OffsetY1_S, PreAlignStage2_OffsetY1_S };
        public static int[] PreAlignOffset_SX2 = { PreAlignStage1_OffsetX2_S, PreAlignStage2_OffsetX2_S };
        public static int[] PreAlignOffset_SY2 = { PreAlignStage1_OffsetY2_S, PreAlignStage2_OffsetY2_S };

        public static int[] PreAlignOffset_LX1 = { PreAlignStage1_OffsetX1_L, PreAlignStage2_OffsetX1_L };
        public static int[] PreAlignOffset_LY1 = { PreAlignStage1_OffsetY1_L, PreAlignStage2_OffsetY1_L };
        public static int[] PreAlignOffset_LX2 = { PreAlignStage1_OffsetX2_L, PreAlignStage2_OffsetX2_L };
        public static int[] PreAlignOffset_LY2 = { PreAlignStage1_OffsetY2_L, PreAlignStage2_OffsetY2_L };

        //ARRAY
        public static int[] VanderUse = {
            LogSaveSkip, SpComPortState, UseSafetyMode, UseSpnidleCrashInterlock, UseWaterCaseDoorCheck,
            UseLogPostion, UsePreAlignLight16, UseMappingMarkCenterCheck, Use3PointAngleCheck
        };
        public static int[] Use                             = { LogSaveSkip, SkipStage1, SkipStage2, UseCleaner, UsePreAlign,
                                                                UseMappingAlign, UseMappingLowScaleCam, UseThicknessMEasure, SelectContack, UseChkOverCutting,
                                                                SpComPortState, SetBladeExposure, UseStagePlaceSheetCheck, UseBeforCleanTableCleanning, UseSecussImageSave,
                                                                UseFailImageSave, UseLogPostion, UseSpnidleCrashInterlock, UseChuckAverage, UseLaserMeasureInterlockChecking,
                                                                UseBeforeStageCleaning, UseAfterStageCleaning, UseMSDC, UesRecipeChageHairlineChecking, UseBladeUseCycle,
                                                                UsePicUpBeforeSensorChecking, ChkStageWaterCurtain, UseLeakAlarm, UseULDPkrAfterCleaner, UseULDPkrBeforeCleaner,
                                                                UseMachineExposureInterlock, UseChuckContactWheelCoverOpen, UseCalMutiCutCount, UseMSDCAutoClose, UseCenterOffsetLogView,
                                                                UseSafetyMode, UseDoorOpenScreen, UseCleanerTableBarChecking, UseLeakWarningBuzzer, UseThIndexOffset,
                                                                UseMappingMarkCenterCheck, Use3PointAngleCheck, UseWaterCaseDoorCheck, UseChuckNonOffsetZero, UseFirstSawZPosChecking,
                                                                UseYIndexOffset, UseBladeChangeNCSWaterOn, UseACS, UseAwaysErrBuzzerOn, UseACSParaWrite, 
                                                                UseSpinnerTableUpDn, UseULDPkCleaning, UseULDPkMagneticCylinder, UsePreAlignLight16, UseRunDown_NotBar,
                                                                UseMappingLowCam, UseMappingCamDoorManual, UseLDPkrVacuumCheck, UseNonContactCleanTrayCheck, UseCheckRearTimeDoorState,
                                                                SelectWaterErr, UseIndexParaAutoSave, UseCleanInfoAutoChange, UseAI, UseASC_AddPara,
                                                                UseBladeThicknessCheck, UseAI_SideMarkCheck
        };
        public static int[] Delay = { LDPkPickUpDelay, LDPkPleceDelay, ULDPkPickUpDelay, ULDPkPlaceDelay, StageVacOnDelay,
                                                                StageRejectDelay, CleanerTableVacOnDelay, CleanerTableRejectDelay, GrapDelay, SpinnerHomeEndDelay,
                                                                SpinnerReadyEndDelay, AutoRunningLoginModeCheckTime, CheckChipSizeInspectionDelayTime, DirectMoveDeley, NozzleMovedDelay,
                                                                SpindleRpmReachTime, LDPickPicUpDelay, SleepMode, NonContactCleanTrayOnOffTime,
        };
        public static int[] ComPort = { ComCamLamp, ComSpindleInverter1, ComSpindleInverter2, ComCamLampT, TempComPort,
                                                                PowerMeterComPort, MitutoyoControllerComPort, 
        };
        public static int[] Repeat = { StackerRepeatCount, InverterSendCnt, BeforPressingChuckWaterCleanCnt, BeforPressingChuckAirCleanCnt, WorkedCleanCnt,
                                                                ULDPkrBarCleanningRepeatCnt, ULDPkrBarCleanedRepeatCnt, LDPkrPicBarUpDownCount, LDPkrPicBarUpDownSpeed, MappingMarkCenterCheckRepeat,
                                                                AfterPressingChuckWaterCleanCnt, AfterPressingChuckAirCleanCnt, WorkedWaterCleanCnt, ULDPkrRepeatCnt, NonContactCleanTrayOnOffRepeat,
                                                                IndexAutoSaveBackUpDataCount,
        };
        public static int[] CamFOV = { PreAlignCamFovX, PreAlignCamFovY, MappingLowCamFovX, MappingLowCamFovY, MappingCamFovX,
                                                                MappingCamFovY, Sp1CamFovX, Sp1CamFovY, Sp2CamFovX, Sp2CamFovY,
                                                                CamCalibrationPitch, PreAlignCamPixelX, PreAlignCamPixelY, MappingCamPixelX, MappingCamPixelY,
                                                                SpindleCamPixelX, SpindleCamPixelY, PreAlignCamCalibrationPitch
        };
        public static int[] Interlock = { Spindle1CwMaxPos, Spindle2CwMaxPos, SpindleSefetyPitch, HairLineSettingInterlock, CuttingAutoDownInterlockPitch,
                                                                ChuckCenterInterlock, ChuckNonResultInterlockPitch, ManualAlignPontYInterlockPitch,
                                                                LaserMeasureInterlockThicness, LaserMeasureInterlockMinThicness, KerfCheckLineLimitRange, PreAlignTrainAngleSpec,
                                                                SpinnerMaxSpeed, Angle3PointSpec, CenterOffsetMinimum,
                                                                CenterOffsetMaximum, PreAlignOffsetT_Limit, PreAlignOffsetX_MLimit, PreAlignOffsetX_PLimit, PreAlignOffsetY_MLimit,
                                                                PreAlignOffsetY_PLimit, PreAlignStage1_MC_OffsetX, PreAlignStage1_MC_OffsetY, PreAlignStage2_MC_OffsetX, PreAlignStage2_MC_OffsetY,
                                                                ElectricBoxTempCheckValue, IndexAutoSaveParaOffsetPitch, AI_SideMarkCheckPixel
        };
        public static int[] Distance = { Sp1CamCutLineDistanceX, Sp1CamCutLineDistanceY, Sp2CamCutLineDistanceX, Sp2CamCutLineDistanceY, Sp1CamMappingCamDistanceX,
                                                                Sp1CamMappingCamDistanceY, Sp2CamMappingCamDistanceX, Sp2CamMappingCamDistanceY, MappingHighLowScaleCamDistanceX, MappingHighLowScaleCamDistanceY,
                                                                MappingHighLowScaleCamDistanceZ, Sp1CamSt2_CutLineDistanceX, Sp1CamSt2_CutLineDistanceY, Sp2St2_CamCutLineDistanceX, Sp2St2_CamCutLineDistanceY
        };
        public static int[] Focus = { MappingCamST1FocusPos, MappingCamST2FocusPos, SP1CamST1FocusPos, SP1CamST2FocusPos, SP2CamST1FocusPos,
                                                                SP2CamST2FocusPos, MappingCameraSt1SP1Offset, MappingCameraSt1SP2Offset, MappingCameraSt2SP1Offset, MappingCameraSt2SP2Offset
        };
        public static int[] Spindle = { StanderdSP1NonResult, StanderdSp1St1ChuckResult, StanderdSp1St2ChuckResult, StanderdSP2NonResult, StanderdSp2St1ChuckResult,
                                                                StanderdSp2St2ChuckResult, ComBladeExposureValue, StandardRPM
        };
        public static int[] WarpageContack = { WarpageSt1ContackEndPos, WarpageSt2ContackEndPos, WarpageContackSpd };
        public static int[] Chuck = { SP1ST1_ContactDownPos, SP1ST2_ContactDownPos, SP2ST1_ContactDownPos, SP2ST2_ContactDownPos, ChuckContactSpeed,
                                                                ChuckContactPitch, ChuckContactDistance, UseChuckContactStartPitch, OverCutCheckOffsetZ1, OverCutCheckOffsetZ2,
                                                                OverCutCheckDelay
        };
        public static int[] Non = { SP1NonContactDownPos, SP2NonContactDownPos,
                                                                SP1RepeatMaxOverPitch, SP2RepeatMaxOverPitch, SPUseStartUpPitch, NocContackSearchSpd, NonContackWaterDelay,
                                                                NonContackAirDelay, SP1Repeat1Retry, SP2Repeat1Retry, SP1Repeat12Retry, SP2Repeat12Retry,
                                                                SPStartBuffer, NonBeforeCoverOpenAirOnTime
        };
        //
        public static int[] CleanInfo = { BeforPressingChuckWaterCleanCnt, BeforPressingChuckAirCleanCnt, AfterPressingChuckWaterCleanCnt, AfterPressingChuckAirCleanCnt, WorkedWaterCleanCnt, WorkedCleanCnt };

        public static int[] Warpage = { MeasureDelay, MeausreMovingSpdX, MeausreMovingSpdY, MeasureStartEndMargin };
        public static int[] OpWarpage = { WarpageSensorMappingCamOffsetX, WarpageSensorMappingCamOffsetY };


        public static int[] ChuckAverage = { St1ChuckAverage, St2ChuckAverage };
        public static int[] Sp1CuttingOffset = { Sp1St1CuttingOffset, Sp1St2CuttingOffset };
        public static int[] Sp2CuttingOffset = { Sp2St1CuttingOffset, Sp2St2CuttingOffset };
        public static int[] WarpageSp1CuttingOffset = { SlitCutSp1St1CuttingOffset, SlitCutSp1St2CuttingOffset };
        public static int[] WarpageSp2CuttingOffset = { SlitCutSp2St1CuttingOffset, SlitCutSp2St2CuttingOffset };
        public static int[] StanderdSpindleNon = { StanderdSP1NonResult, StanderdSP2NonResult };
        public static int[] NonContackResult = { SP1NonContactResult, SP2NonContactResult };

        public static int[] Sp1ChuckContackResult = { SP1St1ChuckContactResult, SP1St2ChuckContactResult };
        public static int[] Sp2ChuckContackResult = { SP2St1ChuckContactResult, SP2St2ChuckContactResult };
        public static int[] Sp1ContackOffset = { Sp1St1ChuckOffset, Sp1St2ChuckOffset };
        public static int[] Sp2ContackOffset = { Sp2St1ChuckOffset, Sp2St2ChuckOffset };
        public static int[] Sp1NonChuckZeroSet = { SP1NonSt1ChuckZeroSet, SP1NonSt2ChuckZeroSet };
        public static int[] Sp2NonChuckZeroSet = { SP2NonSt1ChuckZeroSet, SP2NonSt2ChuckZeroSet };
        public static int[] St1ChuckContactResult = { SP1St1ChuckContactResult, SP2St1ChuckContactResult };
        public static int[] St2ChuckContactResult = { SP1St2ChuckContactResult, SP2St2ChuckContactResult };
        public static int[] SpindleSt1Chuck = { StanderdSp1St1ChuckResult, StanderdSp2St1ChuckResult };
        public static int[] SpindleSt2Chuck = { StanderdSp1St2ChuckResult, StanderdSp2St2ChuckResult };
        public static int[] SpingleSt1ContactDownPos = { SP1ST1_ContactDownPos, SP2ST1_ContactDownPos };
        public static int[] SpinldeSt2ContactDownPos = { SP1ST2_ContactDownPos, SP2ST2_ContactDownPos };
        public static int[] MappingCamStageFocusPos = { MappingCamST1FocusPos, MappingCamST2FocusPos };
        public static int[] Sp1StageFocusPos = { SP1CamST1FocusPos, SP1CamST2FocusPos };
        public static int[] Sp2StageFocusPos = { SP2CamST1FocusPos, SP2CamST2FocusPos };
        public static int[] Cal1DMappingCamStXStartPos = { Cal1DSt1XMappingCamStart, Cal1DSt2XMappingCamStart };
        public static int[] Cal1DMappingCamYStStartPos = { Cal1DMappingCamYSt1Start, Cal1DMappingCamYSt2Start };
        public static int[] Cal1DMappingCamZStStartPos = { Cal1DMappingCamZSt1Start, Cal1DMappingCamZSt2Start };
        public static int[] Cal1DMappingCamStTStartPos = { Cal1DSt1ThMappingCamStart, Cal1DSt2ThMappingCamStart };
        public static int[] Cal1DSP1CamStXStartPos = { Cal1DSt1XSp1CamStart, Cal1DSt2XSp1CamStart };
        public static int[] Cal1DSP1CamYStStartPos = { Cal1DSp1CamYSt1Start, Cal1DSp1CamYSt2Start };
        public static int[] Cal1DSP1CamZStStartPos = { Cal1DSp1CamZSt1Start, Cal1DSp1CamZSt2Start };
        public static int[] Cal1DSP1CamStTStartPos = { Cal1DSt1ThSp1CamStart, Cal1DSt2ThSp1CamStart };
        public static int[] Cal1DSP2CamStXStartPos = { Cal1DSt1XSp2CamStart, Cal1DSt2XSp2CamStart };
        public static int[] Cal1DSP2CamYStStartPos = { Cal1DSp2CamYSt1Start, Cal1DSp2CamYSt2Start };
        public static int[] Cal1DSP2CamZStStartPos = { Cal1DSp2CamZSt1Start, Cal1DSp2CamZSt2Start };
        public static int[] Cal1DSP2CamStTStartPos = { Cal1DSt1ThSp2CamStart, Cal1DSt2ThSp2CamStart };
        public static int[] Cal1DSt1StartPosX = { Cal1DSt1XMappingCamStart, Cal1DSt1XSp1CamStart, Cal1DSt1XSp2CamStart };
        public static int[] Cal1DSt1StartPosY = { Cal1DMappingCamYSt1Start, Cal1DSp1CamYSt1Start, Cal1DSp2CamYSt1Start };
        public static int[] Cal1DSt1StartPosZ = { Cal1DMappingCamZSt1Start, Cal1DSp1CamZSt1Start, Cal1DSp2CamZSt1Start };
        public static int[] Cal1DSt1StartPosT = { Cal1DSt1ThMappingCamStart, Cal1DSt1ThSp1CamStart, Cal1DSt1ThSp2CamStart };
        public static int[] Cal1DSt2StartPosX = { Cal1DSt2XMappingCamStart, Cal1DSt2XSp1CamStart, Cal1DSt2XSp2CamStart };
        public static int[] Cal1DSt2StartPosY = { Cal1DMappingCamYSt2Start, Cal1DSp1CamYSt2Start, Cal1DSp2CamYSt2Start };
        public static int[] Cal1DSt2StartPosZ = { Cal1DMappingCamZSt2Start, Cal1DSp1CamZSt2Start, Cal1DSp2CamZSt2Start };
        public static int[] Cal1DSt2StartPosT = { Cal1DSt2ThMappingCamStart, Cal1DSt2ThSp1CamStart, Cal1DSt2ThSp2CamStart };
        public static int[] StageSp1CamCutLineDistanceX = { Sp1CamCutLineDistanceX, Sp1CamSt2_CutLineDistanceX };
        public static int[] StageSp1CamCutLineDistanceY = { Sp1CamCutLineDistanceY, Sp1CamSt2_CutLineDistanceY };
        public static int[] StageSp2CamCutLineDistanceX = { Sp2CamCutLineDistanceX, Sp2St2_CamCutLineDistanceX };
        public static int[] StageSp2CamCutLineDistanceY = { Sp2CamCutLineDistanceY, Sp2St2_CamCutLineDistanceY };
        public static int[] St1SpindleCamCutLineDistanceY = { Sp1CamCutLineDistanceY, Sp2CamCutLineDistanceY };
        public static int[] St2SpindleCamCutLineDistanceY = { Sp1CamSt2_CutLineDistanceY, Sp2St2_CamCutLineDistanceY };
        public static int[] MappingSp1CamStageFocusOffsetZ = { MappingCameraSt1SP1Offset, MappingCameraSt2SP1Offset };
        public static int[] MappingSp2CamStageFocusOffsetZ = { MappingCameraSt1SP2Offset, MappingCameraSt2SP2Offset };
        public static int[] SpindleNonContactDownPos = { SP1NonContactDownPos, SP2NonContactDownPos };
        public static int[] SpindleRepeat12Retry = { SP1Repeat12Retry, SP2Repeat12Retry };
        public static int[] WarpageContackEndPos            = { WarpageSt1ContackEndPos, WarpageSt2ContackEndPos };
        public static int[] CuttingOffset = { Sp1St1CuttingOffset, Sp2St1CuttingOffset, Sp1St2CuttingOffset, Sp2St2CuttingOffset, SlitCutSp1St1CuttingOffset,
                                                                SlitCutSp2St1CuttingOffset, SlitCutSp1St2CuttingOffset, SlitCutSp2St2CuttingOffset, Sp1St1ChuckOffset, Sp1St2ChuckOffset,
                                                                Sp2St1ChuckOffset, Sp2St2ChuckOffset };
        public static int[] SpRepeat1Retry = { SP1Repeat1Retry, SP2Repeat1Retry };
        public static int[] SpRepeatMaxOverPitch = { SP1RepeatMaxOverPitch, SP2RepeatMaxOverPitch };
        public static int[] OverCutCheckOffsetZ = { OverCutCheckOffsetZ1, OverCutCheckOffsetZ2 };
        public static int[] CheckPointX = { StX1_CheckPointPos, StX2_CheckPointPos };
        public static int[] CheckPointT = { StT1_CheckPointPos, StT2_CheckPointPos };
        public static int[] LaserMeasureZeroSetZPos = { LaserMeasureSt1ZPos, LaserMeasureSt2ZPos };
        public static int[] SkipStage = { SkipStage1, SkipStage2 };
    }
    public class CMD
    {
        public const int Cnt = 1600; // 개별 파라메타 버퍼 개수.
        public static double[] Is = new double[Cnt];
        public static string[] Name = new string[Cnt];

        //장비 개별 파라메타 (0 ~ 200)
        public const int SelectProductSize = 3;    // 자재 종료 선택 (0:소형바(9-NINE BAR) / 1:확대바(QUAD BAR))
        public const int FileThickness = 4;    // 필름 두께, mm
        public const int ProductThickness = 5;    // 자재 두께, mm
        public const int CutTurn = 6;    // 커팅 방향 (0:정방향 / 1:역방향)
        public const int ProcessContackMode = 7;    // 공정 중 콘텍 모드 0:컷팅 작업 전 1:컷팅 작업 후 2:조건되면 3:사용안함, select
        public const int ProcessContackCondition = 8;    // 공정 중 콘텍 조건 0:Z1 기준 1:Z2 기준 2:Z1 OR Z2 3:Z1 AND Z2    (WHY?? 프로그램 안되어 있음!! 210222 HK)
        public const int ProcessContackZ1Length = 9;    // 공정 중 Z1 콘텍 컷팅 거리, MM
        public const int ProcessContackZ1Count = 10;   // 공정 중 Z1 콘텍 컷팅 횟수, count
        public const int ProcessContackZ2Length = 11;   // 공정 중 Z2 콘텍 컷팅 거리, M
        public const int ProcessContackZ2Count = 12;   // 공정 중 Z2 콘텍 컷팅 횟수, count

        public const int RpmZ1 = 19;   // Z1 스핀들 공정 속도, RPM
        public const int RpmZ2 = 20;   // Z2 스핀들 공정 속도, RPM
        public const int DepthZ1 = 21;   // Z1 컷팅 DEPTH, mm
        public const int DepthZ2 = 22;   // Z2 컷팅 DEPTH, mm
        public const int StartMarginZ1 = 23;   // Z1 컷팅 시작 마진, mm
        public const int StartMarginZ2 = 24;   // Z2 컷팅 시작 마진, mm
        public const int EndMarginZ1 = 25;   // Z1 컷팅 끝 마진, mm
        public const int EndMarginZ2 = 26;   // Z2 컷팅 끝 마진, mm
        public const int SlowDownPitchZ1 = 27;   // Z1 컷팅 저속 다운 피치, mm
        public const int SlowDownPitchZ2 = 28;   // Z2 컷팅 저속 다운 피치, mm
        public const int SlowDownZSpeed = 29;   // 컷팅 저속 다운 속도, mm/sec

        public const int UseCenterIndexOffsetData = 35;   // 소재 센터 인덱스 옵셋값 적용 유무
        public const int UseCneterIndexOffset = 36;   // 소재 센터 인덱스 옵셋값 사용 유무 (0:NotUse / 1:Use)
        public const int WarpageDepthZ1 = 37;   // Z1 어페이지 측정 모드에서 컷팅 DEPTH, (mm)
        public const int WarpageDepthZ2 = 38;   // Z2 어페이지 측정 모드에서 컷팅 DEPTH, (mm) 
        public const int AutoManualBladeDownPitch = 39;   // 메뉴얼 다운 시 피치 오토 연산 사용 유무 (0:NotUse / 1:Use)

        public const int MappingVisionPoint = 41;   // , Select (0:NO / 1:1 POINT / 2:ALL / 3:TOP BTM)
        public const int SpCamStandardMarkSerching = 42;   // 가공전 스핀들 카메라로 기준마크 SERACHING (0USE/1FIRST/2ALL)
        public const int MappingCamAutoFocus = 43;   // 맵핑 카메라 오토 포커스 사용 유무 (0:NOT USE / 1:USE)
        public const int ElasticityMinusLimit = 44;   // 인덱스 얼라인 후 쉬트 신축성 +/- 리미트 값 mm
        public const int ElasticityPlusLimit = 45;   // 인덱스 얼라인 후 쉬트 신축성 +리미트 값 mm
        public const int AutoFocusIndex = 46;   // 오토 포커스 거리
        public const int AutoFocusStep = 47;   // 오토 포커스 스텝 
        
        public const int FirstMarkCheck = 49;   // 첫 마크 인지 확인 사용 유무 (0:NotUse / 1:Use) 
        public const int LDSheetOverPitch = 50;   // 로더 투입 쉬트 한매 이상 감지 센서 Over Pitch %. 
        public const int SheetPitch = 51;   // 로더 투입 쉬트 Pitch (mm)
        public const int St1CleanStartPos = 52;   // 작업테이블 1 클린 시작 위치 (mm)
        public const int St2CleanStartPos = 53;   // 작업테이블 2 클린 시작 위치 (mm)
        public const int SheetCleanDistion = 54;   // 작업테이블 클린 거리 (mm)
        public const int SheetCleanSpeed = 55;   // 작업테이블 클린 속도 (mm/sec)

        public const int SpindleAutoDressingDir = 61;   // 공정 중 자동 드레싱 가공방향, Count

        public const int SampleInspectionCnt = 68;   // 샘플링 검사 주기 (유관 검사 주기)
        public const int UseWarpage = 69;  // 어페이지 체크 사용 유무 (0:Not Use/1:Use)
        public const int WarpageMode = 70;  // 어페이지 체크 모드 (0:9포인트 평균/1:컷 라인 보간제어)

        public const int OptionLineMode = 72;   // 어페이지 라인 측정 모드 옵션 (0:보간제어 / 1:평균값)

        public const int MappingAlignMinThreshold = 77;   // 맵핑 얼라인 Threshold Min 값
        public const int MappingAlignMaxThreshold = 78;   // 맵핑 얼라인 Threshold Max 값
        public const int PreAlignSearchRoiOffsetX = 79;   // 프리 얼라인 검사 ROI 옵셋 X

        public const int SlitMeasureX = 81;   // 슬릿 컷 측정 X방향(ch2) 수량
        public const int SlitMeasureY = 82;   // 슬릿 컷 측정 Y방향(ch1) 수량
        public const int SlitMeaureFirstSkipCnt = 83;   // 슬릿 컷 측정 첫번째 줄 스킨 수량 
        public const int SlitMeaureLastSkipCnt = 84;   // 슬릿 컷 측정 마지막 줄 스킨 수량

        public const int KerfMeasureSt1_ZPos = 87;   // 테이블1번 커프 측정 맵핑 카메라 Z축 위치
        public const int KerfMeasureSt2_ZPos = 88;   // 테이블2번 커프 측정 맵핑 카메라 z축 위치

        public const int AutoElasticityMinusLimit   = 89;   // 채널1 인덱스 얼라인 후 쉬트 신축성 +/- 리미트 값 mm
        public const int AutoElasticityPlusLimit    = 90;   // 채널1 인덱스 얼라인 후 쉬트 신축성 +리미트 값 mm

        public const int AutoElasticityMinusLimitCh2    = 91;   // 채널2 인덱스 얼라인 후 쉬트 신축성 +/- 리미트 값 mm
        public const int AutoElasticityPlusLimitCh2     = 92;   // 채널2 인덱스 얼라인 후 쉬트 신축성 +리미트 값 mm


        //비전 개별 파라메타
        public const int KerfMeasureHeight = 100;  // 커프 측정 높이
        public const int KerfMeasureWidth = 101;  // 커프 측정 길이
        public const int KerfMeasureSamplingStep = 102;  // 커프 측정 포인트 샘플링 갯수
        public const int KerfMeasureThreshold = 103;  // 커프 측정 임계값
        public const int KerfMeasureTransition = 104;  // 커프 측정 방향(0: "negative" 밝은->어두운 / 1: "positive" 어두운 -> 밝은)
        public const int KerfToleranceMin = 105;  // 커프 측정 Chipping 최소값
        public const int KerfToleranceMax = 106;  // 커프 측정 Chipping 최대값
        public const int KerfMeasureSmoothing = 107;  // 커프 측정 Smoothing(평활값)
        public const int MappingKerfLightS1 = 109;  // 맵핑 커프 조명값. 사이드1 W
        public const int MappingKerfLightS2 = 111;  // 맵핑 커프 조명값. 사이드2 W
        public const int MappingKerfLightC = 113;  // 맵핑 커프 조명값. 동축 
        public const int MappingKerfLightS = 115;  // 맵핑 커프 조명값. 사이드 
        public const int MappingCamKerfRoiW = 116;  // 맵핑 커프 ROI Width
        public const int MappingCamKerfRoiH = 117;  // 맵핑 커프 ROI Height
        public const int KerfMeasureMethod = 118;  // 커프 측정 방식(0: Old 기존 / 1: New 새로운)
        public const int KerfMeasurePoint = 119;  // 커프 측정 라인(0: Min값 / 1: Max값)
        public const int KerfMinMaxAvePesent = 120;  // 커프 측축 최소 또는 최대 값 연산 퍼센트


        //비전 개별 파라메타 (201 ~ 1600) (여유 ch 20)
        public const int Sp1CamMatchRate = 201;  //스핀들1 카메라 매칭률                     
        public const int Sp2CamMatchRate = 221;  //스핀들2 카메라 매칭률  
        public const int MappingCamMatchRate = 241;  //맵핑 카메라 매칭률  
        public const int PreAligCamMatchRate = 261;  //프리얼라인 카메라 매칭률 

        public const int Sp1LightC = 281;  //스핀들1 얼라인 동축 조명값 
        public const int Sp2LightC = 301;  //스핀들2 얼라인 동축 조명값 
        public const int MappingLightC = 321;  //맵핑 얼라인 동축 조명값 
        public const int PreAlignLightC = 341;  //프리얼라인 조명값. 1 

        public const int Sp1LightS = 361;  //스핀들1 얼라인 사이드 조명값  
        public const int Sp2LightS = 381;  //스핀들2 얼라인 사이드 조명값 
        public const int MappingLightS = 401;  //맵핑 얼라인 사이드 조명값 
        public const int PreAlignLightS = 421;  //프리얼라인 조명값. 2  

        public const int CenterOffsetMatchRate = 441;  //맵핑 카메라 센터옵셋 매칭률
        public const int CenterOffsetLightC = 461;  //맵핑 카메라 센터옵셋 동축 조명값
        public const int CenterOffsetLightS = 481;  //맵핑 카메라 센터옵셋 사이드 조명값
        public const int CenterOffsetMatchMode = 501;  //맵핑 카메라 센터옵셋 매칭모드
        //521
        //541
        public const int Sp1CamSearchRoiW = 561;  // 스핀들1 얼라인 ROI - WIDTH (PIXEL)
        public const int Sp1CamSearchRoiH = 581;  // 스핀들1 얼라인 ROI - HEIGHT (PIXEL)
        //601
        //621
        public const int Sp2CamSearchRoiW = 641;  // 스핀들2 얼라인 ROI - WIDTH (PIXEL)
        public const int Sp2CamSearchRoiH = 661;  // 스핀들2 얼라인 ROI - HEIGHT (PIXEL)

        public const int CenterOffsetSearchRoiW = 681;  // 맵핑 센터옵셋 ROI - WIDTH (PIXEL)
        public const int CenterOffsetSearchRoiH = 701;  // 맵핑 센터옵셋 ROI - HEIGHT (PIXEL)

        public const int MappingCamSearchRoiW = 721;  // 맵핑 얼라인 ROI - WIDTH (PIXEL)
        public const int MappingCamSearchRoiH = 741;  // 맵핑 얼라인 ROI - HEIGHT (PIXEL)
        //761
        //781
        
        //801
        //821

        //841
        //861
        public const int Sp1CamMarkRoiW                 = 881;  // 스핀들1 얼라인 ROI - WIDTH (PIXEL)
        public const int Sp1CamMarkRoiH                 = 901;  // 스핀들1 얼라인 ROI - HEIGHT (PIXEL)
        //921
        //941
        public const int Sp2CamMarkRoiW                 = 961;  // 스핀들2 얼라인 ROI - WIDTH (PIXEL)
        public const int Sp2CamMarkRoiH                 = 981;  // 스핀들2 얼라인 ROI - HEIGHT (PIXEL)

        public const int CenterOffsetMarkRoiW           = 1001; // 맵핑 센터옵셋 ROI - WIDTH (PIXEL)
        public const int CenterOffsetMarkRoiH           = 1021; // 맵핑 센터옵셋 ROI - HEIGHT (PIXEL)

        public const int MappingCamMarkRoiW             = 1041; // 맵핑 얼라인 ROI - WIDTH (PIXEL)
        public const int MappingCamMarkRoiH             = 1061; // 맵핑 얼라인 ROI - HEIGHT (PIXEL)
        //1081
        //1001
        
        //1121
        //1141

        public const int Sp1CamMatchMode                = 1161; // 스핀들1 카메라 매칭모드     NCC = 0, ShapeALL = 1, ShapeGray = 2, ShapeLong = 3, ShapeNew = 4, EdageFind = 5        
        public const int Sp2CamMatchMode                = 1181; // 스핀들2 카메라 매칭모드  
        public const int MappingCamMatchMode            = 1201; // 맵핑 카메라 매칭모드 
        public const int PreAligCamMatchMode            = 1221; // 프리얼라인 카메라 매칭모드 
        public const int MappingCamLMatchMode           = 1241; // 맵핑 카메라 매칭모드 

        public const int MappingCamLSearchRoiW          = 1261; // 맵핑 얼라인 로우 ROI - WIDTH (PIXEL)
        public const int MappingCamLSearchRoiH          = 1281; // 맵핑 얼라인 로우 ROI - HEIGHT (PIXEL)

        public const int MappingCamLMarkRoiW            = 1301; // 맵핑 얼라인 로우 ROI - WIDTH (PIXEL)
        public const int MappingCamLMarkRoiH            = 1321; // 맵핑 얼라인 로우 ROI - HEIGHT (PIXEL)

        public const int MappingCamLMatchRate           = 1341; //맵핑 카메라 매칭률  
        public const int MappingLLightC                 = 1361; //맵핑 얼라인 조명값.동축      
        public const int MappingLLightS                 = 1381; //맵핑 얼라인 조명값. 사이드 

        //1401부터 사용 가능
        public const int MappingLMarkInspectionMode     = 1401; // 저배율 카메라 검사 채널1 옵션
        public const int MappingLMarkInspectionMode_Ch2 = 1421; // 저배율 카메라 검사 채널2 옵션

        //ARRAY
        public static int[] StageCleanStartPos = { St1CleanStartPos, St2CleanStartPos };
        public static int[] ContackLength = { ProcessContackZ1Length, ProcessContackZ2Length };
        public static int[] ContackCnt = { ProcessContackZ1Count, ProcessContackZ2Count };
        public static int[] StartMargine = { StartMarginZ1, StartMarginZ2 };
        public static int[] EndMargine = { EndMarginZ1, EndMarginZ2 };
        public static int[] Depth = { DepthZ1, DepthZ2 };
        public static int[] WapageDepth = { WarpageDepthZ1, WarpageDepthZ2 };
        public static int[] SpindleRPM = { RpmZ1, RpmZ2 };
        public static int[] KerfMeasureZPos = { KerfMeasureSt1_ZPos, KerfMeasureSt2_ZPos };
    }
}