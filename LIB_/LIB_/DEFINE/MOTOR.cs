using Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIB_.DEFINE
{
    public class CM
    {
        public const int TriggerCnt = 4;

        /// <summary>
        /// [EXE - NDS-7200E]
        /// ver 1.0 = NDS-7200E 3대 구형 23,24,47호기 설비
        /// ver 2.0 = NDS-7200E 1대 모디파이 22호기 설비 모터 라벨이 추후 설비만 맞지 않음!
        /// ver 3.0 = NDS-7200F 52호기부터
        /// </summary>
#if _7200F
        /// <summary>
        /// VER 3.0 //52호기부터 동일 ~ 단, 52,53호기 할콘 12.0버전임.  54호기부터 18.1버전 동일 !
        /// MOTOR 수량 : 19개
        /// AZIN ADDRESS : 0 ~ 18
        /// MOTION TYPE : PCIe-MLIII
        /// </summary>
        public const int Cnt = 19;
        public static bool OldVersion = false;
#else
#if _7200E
        /// <summary>
        /// VER 1.0 //구형 3대 (23,24,47 호기)
        /// MOTOR 수량 18개
        /// AZIN ADDRESS : 0 ~ 20
        /// MOTOR ADDRESS : 1 ~ 21
        /// MOTION TYPE : PCI-N804 / PCIe-MLII
        /// etc :
        /// 0~3(4) - MOTOR [TABLE T1,TABLE T2,LD STACKER Z, ULD STACKER Z]
        /// 4~7(1) - MOTOR [ALIGN CAM Z], SPARE3
        /// 8~20(13) - MOTOR [TABLE X1,TABLE X2,SPINDLE Y1,SPIDNLE Y2,SPINDLE Z1,SPINDLE Z2,LD PKR Y,ULD PKR Y,LD PKR Z,ULD PKR Z,NOZZLE,SPINNER,ALIGN CAM Y]
        /// INPUT, OUTPUT, ANALOG : T1 MODULE
        /// </summary>
        public const int Cnt = 21; // 모터 수량 + 1
        public static bool OldVersion = true;
#else
        /// <summary>
        /// VER 2.0 //모디파이 22호기만 
        /// MOTOR 수량 19개
        /// AZIN ADDRESS : 0 ~ 21
        /// MOTION TYPE : PCI-N804 / PCIe-MLIII 
        /// etc :
        /// 0~3 - MOTOR [TABLE T1,TABLE T2,LD STACKER Z, ULD STACKER Z]
        /// 4~7 - SPARE
        /// 8~21 - MOTOR
        /// </summary>
        public const int Cnt = 22; // 모터 수량 + 1 (0 ~ 20) 모터 개수 (실제 모터 개수 = 18 축, 아진 spare 4축 (총 축수 = 
        public const bool OldVersion = false;
#endif
#endif

        public const int POS = 22;   // 위치값 버퍼 개수
        public const int ComPos = 10;   // 공통 위치값 버퍼 개수
        public const int IndPos = 10;   // 개별 위치값 버퍼 개수

        public static string[] Name = new string[Cnt];
        public static string[,] PosName = new string[Cnt, POS];

        static public int[] ComCNT = new int[Cnt]; //공통 위치값 개수 (현재 지정된 개수 확인)
        static public int[] IndCnt = new int[Cnt]; //개별 위치값 개수 (현재 지정된 개수 확인)

        public static stMoveInfo[,] DATA = new stMoveInfo[100, 50];
        public static stMoveInfo SAVE;
        public static stMoveInfo OLD;

        public static stMotorTeachingLimit[,] TeachingLimit = new stMotorTeachingLimit[100, 50];
        public static stMotorTeachingLimit OldTeachingLimit;

        public static stMotorSoftData[] SoftData = new stMotorSoftData[100];
        public static stMotorSoftData OldSoftData;

        public static stMotionStatus[] STS = new stMotionStatus[100];
        public static stMotorCMD[] CMD = new stMotorCMD[100];
        public static stMotorCheck[] CHK = new stMotorCheck[100];
        public static stMotorOption[] OPTION = new stMotorOption[100];


        public static int[] Axis1D = new int[] { AlignY, SpindleY1, SpindleY2 };
        public static double[] Start1D = new double[Axis1D.Length];
        public static int[] Ratio = new int[7] {
                                                                AlignY,
                                                                TableX1, TableX2,
                                                                SpindleY1 , SpindleY2, SpindleZ1, SpindleZ2
        };
#if _7200F
        public static int[] SPARE;
#else //52호기부터는 펄스 카드 없음
#if _7200E
        public static int[] SPARE = new int[3] { mSpare1, mSpare2, mSpare3 };
#else //23,24,47 맵핑 카메라 z축 스태핑 모터임
        public static int[] SPARE   = new int[4] { mSpare, mSpare1, mSpare2, mSpare3 };
#endif //22호기는 8축 펄스 카드 중에 뒤에 4개축 사용안함
#endif

#if !_7200F && _7200E
        public static int[] NotEncoder = new int[5] {
                                LDStacker, ULDStacker, AlignZ,
                                TableT1, TableT2
        };  // 23,24,47호기 로더/언로더 스태커, 맵핑 카메라 z축 스텝핑 모터, 테이블 T1/2번은 요코가와 DD 근데. 엔코더 없음.
#else
#if !_7200F
        public static int[] NotEncoder = new int[2] { 
                                LDStacker, ULDStacker
        }; //22호기 dd 야스카와로 변경, 맵핑 z축 아스카와로 변경
#else
        public static int[] NotEncoder; // 52호기부터는 전부 야스카와
#endif
#endif //모든축 야스카와로 변경

        public static int[] CurrentHome;
        public static int[] RingCount = { Spinner }; // 24.1114 HK.PARK SPINNER RING COUNT 변경!

        public static bool[] enableHome = new bool[100];
        public static int[] tmReset = new int[100];
        public static int[] tmHome = new int[100];
        public static int[] tmHomeZero = new int[100];
        public static bool[] bHomeZero = new bool[100];

        public static string GROUP_0_NAME = "STACKER";
        public static string GROUP_1_NAME = "PICKER";
        public static string GROUP_2_NAME = "MAPPING CAM";
        public static string GROUP_3_NAME = "WORK";
        public static string GROUP_4_NAME = "SPINNER";

        public static int[] GROUP_0 = new int[] { LDStacker, ULDStacker };
        public static int[] GROUP_1 = new int[] { LDPkY, LDPkZ, ULDPkY, ULDPkZ };
        public static int[] GROUP_2 = new int[] { AlignY, AlignZ };
        public static int[] GROUP_3 = new int[] { TableX1, TableT1, TableX2, TableT2, SpindleY1, SpindleZ1, SpindleY2, SpindleZ2 };
        public static int[] GROUP_4 = new int[] { Nozzle, Spinner };

        //STAGE1 SKIP -> TableT1, TableX1
        //STAGE2 SKIP -> TableT2, TableX2
        //SPINDLE1 SKIP -> SpindleY1, SpindleZ1
        //SPINDLE2 SKIP -> SpindleY2, SpindleZ2
        //CLENAER SKIP -> Nozzle, Spinner 
#region "모터 정의"
#if _7200F
        //MECHA III
        public const int TableT1                = 0;
        public const int TableT2                = 1;
        public const int LDStacker              = 2;
        public const int ULDStacker             = 3;
        public const int TableX1                = 4;
        public const int TableX2                = 5;
        public const int SpindleZ1              = 6;
        public const int SpindleZ2              = 7;
        public const int SpindleY1              = 8;
        public const int SpindleY2              = 9;
        public const int LDPkY                  = 10;
        public const int ULDPkY                 = 11;
        public const int LDPkZ                  = 12;
        public const int ULDPkZ                 = 13;
        public const int Nozzle                 = 14;
        public const int Spinner                = 15;
        public const int AlignY                 = 16;   // Mapping align cam
        public const int AlignZ                 = 17;   // Mapping align cam
#else //52호기부터~
        //PULSE
        public const int TableT1                = 0;
        public const int TableT2                = 1;
        public const int LDStacker              = 2; //7.3266/50000
        public const int ULDStacker             = 3; //7.3266/50000
#if _7200E
        public const int AlignZ                 = 4; 
        public const int mSpare1                = 5; 
        public const int mSpare2                = 6;
        public const int mSpare3                = 7;

        //MECHA II
        public const int TableX1                = 8;
        public const int TableX2                = 9;
        public const int SpindleZ1              = 10;//12;
        public const int SpindleZ2              = 11;//13;
        public const int SpindleY1              = 12;//10; //보간 제어 때문에 축번호 변경됨! (210316 HK)
        public const int SpindleY2              = 13;//11;
        public const int LDPkY                  = 14;
        public const int ULDPkY                 = 15;
        public const int LDPkZ                  = 16;
        public const int ULDPkZ                 = 17;
        public const int Nozzle                 = 18;
        public const int Spinner                = 19;
        public const int AlignY                 = 20;   // Mapping align cam
#else
        public const int mSpare                 = 4; //7.3266/50000
        public const int mSpare1                = 5; //7.3266/50000
        public const int mSpare2                = 6;
        public const int mSpare3                = 7;

        //MECHA III
        public const int TableX1                = 8;
        public const int TableX2                = 9;
        public const int SpindleZ1              = 10;//12;
        public const int SpindleZ2              = 11;//13;
        public const int SpindleY1              = 12;//10; //보간 제어 때문에 축번호 변경됨! (210316 HK)
        public const int SpindleY2              = 13;//11;
        public const int LDPkY                  = 14;
        public const int ULDPkY                 = 15;
        public const int LDPkZ                  = 16;
        public const int ULDPkZ                 = 17;
        public const int Nozzle                 = 18;
        public const int Spinner                = 19;
        public const int AlignY                 = 20;   // Mapping align cam
        public const int AlignZ                 = 21;   // Mapping align cam
#endif //DC23,24,47
#endif //DC22

        //ARRAY
        public static int[] SpindleY            = { SpindleY1, SpindleY2 };
        public static int[] SpindleZ            = { SpindleZ1, SpindleZ2 };
        public static int[] StageX              = { TableX1, TableX2 };
        public static int[] StageT              = { TableT1, TableT2 };
#endregion "모터 정의"

#region "모터 위치 정의"
        //' ---------- 모든 모터 공통 위치
        public const int pRdy                           = 0; // 대기 위치
        public const int pCAL_                          = 21; // 연산 포지션.

        //' ---------- 로더/언로더 스태커 모터
        public const int pBtmChecking                   = 1; // 스태커 하단 감지 센서 위치
        public const int pTopChecking                   = 2; // 스태커 상단 감지 센서 위치

        //' ---------- 로더 피커 모터
        public const int pPic_LD                        = 1; // 로더 스태커 픽업 위치
        public const int pCenterPreCam                  = 2; // 프리 얼라인 존 센터 위치
        public const int pPlc_Stage1                    = 3; // 작업 테이블 1 플레이스 위치
        public const int pPlc_Stage2                    = 4; // 작업 테이블 2 플레이스 위치
        public const int pSheetCheck                    = 5; // 로딩 쉬트 투입 체크 위치 //2매 감지 확인 센서

        //' ---------- 언로더 피커 모터
        public const int pPic_Stage1                    = 1; // 작업 테이블 1 픽업 위치
        public const int pPic_Stage2                    = 2; // 작업 테이블 2 픽업 위치
        public const int pPicPlc_Cleaner                = 3; // 클리너 테이블 픽업/플레이스 위치
        public const int pPlc_ULD                       = 4; // 언로더 스태커 플레이스 위치
        public const int pCleaningStart                 = 5; // 소재 크리링 시작 위치
        public const int pCleaningEnd                   = 6; // 소재 크리링 끝 위치
        //25.1212 HK.PARK 추가! 
        public const int pULDPkCleaningStart            = 7;   // 언로더 피커 크리닝 시작 위치
        public const int pULDPkCleaningEnd              = 8;   // 언로더 피커 크리닝 끝 위치

        //' ---------- 스테이즈 1/2 모터
        public const int pLoadingUnloading              = 1; // 쉬트 로딩/언로딩 내려놓은 위치
        public const int pMappingCam_StageCenter        = 2; // 맵핑 카메라 스테이즈 센터 위치
        public const int pSpindle1Cam_StageCenter       = 3; // 스핀들1 카메라 스테이즈 센터 위치
        public const int pSpindle2Cam_StageCenter       = 4; // 스핀들2 카메라 스테이즈 센터 위치
        public const int pSpindleCheckConteck0          = 5; // 스핀들 1/2 척-콘텍 1번 시작 위치
        public const int pSpindleCheckConteck1          = 6; // 스핀들 1/2 척-콘텍 2번 시작 위치
        public const int pSpindleDressing               = 7; // 스핀들 1/2 드레싱보드 시작 위치
        public const int pWarpageCheckContack           = 8; // WARPAGE 센서 척-콘텍 위치

        //' ---------- 스핀들 1/2 모터 , 맵핑 얼라인 모터
        public const int pStage1_Center                 = 1;    // 스테이즈(작업 테이블)1 센터 위치
        public const int pStage2_Center                 = 2;    // 스테이즈(작업 테이블)2 센터 위치
        //스핀들 1/2 모터만 해당함.
        public const int pNonConteck                    = 3;    //스핀들 논-콘텍 위치 
        public const int pStage1CheckConteck0           = 4;    // 스테이즈1 스핀들 척-콘텍 0도 시작 위치
        public const int pStage2CheckConteck0           = 5;    // 스테이즈2 스핀들 척-콘텍 0도 시작 위치
        public const int pStage1CheckConteck1           = 6;    // 스테이즈1 스핀들 척-콘텍 90도 시작 위치
        public const int pStage2CheckConteck1           = 7;    // 스테이즈2 스핀들 척-콘텍 90도 시작 위치
        public const int pStage1DressingSPStart         = 8;    // 스테이즈1 드레싱보드 시작 위치
        public const int pStage2DressingSPStart         = 9;    // 스테이즈2 드레싱보드 시작 위치
        //맵핑 얼라인 모터만 해당함.
        public const int pStage1_WarpageSensorContack   = 3;    // 스테이즈1 WARPAGE 센서 척-콘텍 위치
        public const int pStage2_WarpageSensorContack   = 4;    // 스테이즈2 WARPAGE 센서 척-콘텍 위치
        public const int pStage1_CheckPoint             = 5;    // 스테이즈1 기준점 위치
        public const int pStage2_CheckPoint             = 6;    // 스테이즈2 기준점 위치

        //' ---------- 노즐 모터
        public const int pCleanStageCenter = 1; // 클리너 테이블 중심 위치

        //ARRAY
        public static int[] PlcStage                    = { pPlc_Stage1, pPlc_Stage2 };
        public static int[] PicStage                    = { pPic_Stage1, pPic_Stage2 };
        public static int[] StageCenter                 = { pStage1_Center, pStage2_Center };
        public static int[] Stage0DegChuckContck        = { pStage1CheckConteck0, pStage2CheckConteck0 };
        public static int[] Stage90DegChuckContack      = { pStage1CheckConteck1, pStage2CheckConteck1 };
        public static int[] StageWarpageChontack        = { pStage1_WarpageSensorContack, pStage2_WarpageSensorContack };
        public static int[] SpindleCamStageCenter       = { pSpindle1Cam_StageCenter, pSpindle2Cam_StageCenter };
        public static int[] StageCheckPoint             = { pStage1_CheckPoint, pStage2_CheckPoint };
#endregion "모터 위치 정의"

#region >> FUNCTION
        public static void IniHomeBuffer() {
            for (int i = 0; i < Cnt; i++) {
                STS[i].bErrHome = false;
                STS[i].bHomeComplete = false;
            }
        }
        public static void IniStstusCmd() {
            for (int i = 0; i < Cnt; i++) {
                STS[i].Status = "";
                STS[i].strHome = "";
                STS[i].strMove = "";
                STS[i].strStop = "";
                STS[i].strOther = "";
            }
        }
        public static void ClearCheckMoving(int m, stMoveInfo mv) {
            CHK[m].axis = m;
            CHK[m].posBegin = LAB_.GetActPos(m);
            CHK[m].pos = mv.Pos;
            CHK[m].spd = mv.Spd;
            CHK[m].acc = mv.Acc;
            CHK[m].dcc = mv.Dec;
            CHK[m].time = mv.MoveTime;
            CHK[m].sLog = "";
            CHK[m].errLog = "";
            CHK[m].fLog = "";
            CHK[m].sTime = Environment.TickCount;
            CHK[m].eTime = Environment.TickCount;
            CHK[m].timeStop = Environment.TickCount;
            CHK[m].coment = "";
            CHK[m].OnBusy = false;
            CHK[m].posStop = -1;
            CHK[m].cmd = "";
            CHK[m].sts = "";
            CHK[m].onlyStart = false;
            CHK[m].noChange = false;
            CHK[m].Ev = "";
            CHK[m].rslt = "";
        }

        public static bool IsNotEncoder(int m) {
            if (NotEncoder == null) return false;
            for (int i = 0; i < NotEncoder.Length; i++) if (m == CM.NotEncoder[i]) return true;
            return false;
        }
        public static bool IsNot(int m) {
            if (SPARE == null) return false;
            for (int i = 0; i < SPARE.Length; i++) if (m == CM.SPARE[i]) return true;
            return false;
        }
        public static bool IsNotServoRatio(int m) {
            if (Ratio == null) return false;
            for (int i = 0; i < Ratio.Length; i++) if (m == CM.Ratio[i]) return true;
            return false;
        }

        public static string GetMoveResult(int m) {
            string s = "(" + Name[m] + ")" + ETC.CrLf;
            s += "CMD = " + CHK[m].cmd + ETC.CrLf;
            s += "COMENT = " + CHK[m].coment + ETC.CrLf;

            s += "========================================================" + ETC.CrLf + ETC.CrLf;
            s += "POS = " + string.Format("{0:0.000}", CHK[m].pos) + ETC.CrLf;
            s += "SPEED = " + string.Format("{0:0.000}", CHK[m].spd) + ETC.CrLf;
            s += "ACC = " + CHK[m].acc.ToString() + ETC.CrLf;
            s += "DCC = " + CHK[m].dcc.ToString() + ETC.CrLf;
            s += "MOVETIME = " + CHK[m].time.ToString() + ETC.CrLf;
            s += "TOLLER = " + string.Format("{0:0.000}", CHK[m].toller) + ETC.CrLf;
            s += "MOVE-ONLY = " + CHK[m].onlyStart.ToString() + ETC.CrLf;
            s += "NO-CHANGE = " + CHK[m].noChange.ToString() + ETC.CrLf;

            s += "========================================================" + ETC.CrLf + ETC.CrLf;
            s += "POS-BEGIN = " + string.Format("{0:0.000}", CHK[m].posBegin) + ETC.CrLf;
            s += "POS-END = " + string.Format("{0:0.000}", CHK[m].posStop) + ETC.CrLf;
            s += "POS-GAP = " + string.Format("{0:0.000}", CHK[m].posGap) + ETC.CrLf;
            s += "OnBusy = " + CHK[m].time.ToString() + ETC.CrLf;
            s += "RUN-TIME = " + CHK[m].rTime.ToString() + ETC.CrLf;

            s += "========================================================" + ETC.CrLf + ETC.CrLf;
            s += "ERROR = " + CHK[m].errLog + ETC.CrLf;
            s += "STATUS = " + CHK[m].sts + ETC.CrLf;
            s += "EVENT = " + CHK[m].Ev + ETC.CrLf;
            return s;
        }

        public static void SetMoveInfoRaw(int m, int GET_POS, int SET_POS) { DATA[m, SET_POS] = DATA[m, GET_POS]; }

        public static double GetPosData(int axis, int ipos) { return DATA[axis, ipos].Pos; } // 모타 데이타값

        public static stMoveInfo GetMoveInfo(int m, int pos) {
            stMoveInfo mv = DATA[m, pos];
            if (pos == pCAL_) mv.MoveTime = 10000;
            return mv;
        } //해당 모터 정보 구조체 가져옴.

        public static void GetMoveInfo(int[] m, int[] p, ref double dSPD, ref double dACC, ref double dDEC, ref int tm) {
            dSPD = 0; dACC = 0; dDEC = 0; tm = 0;
            for (int i = 0; i < m.Length; i++) {
                if (dSPD < DATA[m[i], p[i]].Spd) dSPD = DATA[m[i], p[i]].Spd;
                if (dACC < DATA[m[i], p[i]].Acc) dACC = DATA[m[i], p[i]].Acc;
                if (dDEC < DATA[m[i], p[i]].Dec) dDEC = DATA[m[i], p[i]].Dec;
                if (tm < DATA[m[i], p[i]].MoveTime) tm = DATA[m[i], p[i]].MoveTime;
            }
        }
        public static void GetMoveInfoRaw(int m, int p, ref double pos, ref double spd, ref double acc, ref double dcc, ref int tm) {
            pos = DATA[m, p].Pos;
            spd = DATA[m, p].Spd;
            acc = DATA[m, p].Acc;
            dcc = DATA[m, p].Dec;
            tm = DATA[m, p].MoveTime;
        }
        public static void GetPosXYInfo(int mX, int mY, int pX, int pY, ref dxy dXY) {
            dXY.x = DATA[mX, pX].Pos;
            dXY.y = DATA[mY, pY].Pos;
        }
        public static void GetPosXYZInfo(int mX, int mY, int mZ, int pX, int pY, int pZ, ref dxyz dXYZ) {
            dXYZ.x = DATA[mX, pX].Pos;
            dXYZ.y = DATA[mY, pY].Pos;
            dXYZ.z = DATA[mZ, pZ].Pos;
        }
        public static void GetPosXYTInfo(int mX, int mY, int mT, int pX, int pY, int pT, ref dxyt dXYT) {
            dXYT.x = DATA[mX, pX].Pos;
            dXYT.y = DATA[mY, pY].Pos;
            dXYT.t = DATA[mT, pT].Pos;
        }
        public static void GetPosXYZTInfo(int mX, int mY, int mZ, int mT, int pX, int pY, int pZ, int pT, ref dxyzt dXYZT) {
            dXYZT.x = DATA[mX, pX].Pos;
            dXYZT.y = DATA[mY, pY].Pos;
            dXYZT.z = DATA[mZ, pZ].Pos;
            dXYZT.t = DATA[mT, pT].Pos;
        }
        public static void GetPosXYInfo(double dX, double dY, ref dxy dXY) {
            dXY.x = dX;
            dXY.y = dY;
        }
        public static void GetPosXYZInfo(double dX, double dY, double dZ, ref dxyz dXYZ) {
            dXYZ.x = dX;
            dXYZ.y = dY;
            dXYZ.z = dZ;
        }
        public static void GetPosXYTInfo(double dX, double dY, double dT, ref dxyt dXYT) {
            dXYT.x = dX;
            dXYT.y = dY;
            dXYT.t = dT;
        }
        public static void GetPosXYZTInfo(double dX, double dY, double dZ, double dT, ref dxyzt dXYZT) {
            dXYZT.x = dX;
            dXYZT.y = dY;
            dXYZT.z = dZ;
            dXYZT.t = dT;
        }
        public static void GetPosXYInfo(double dX, double dY, ref double rX, ref double rY) {
            rX = dX;
            rY = dY;
        }
        public static void GetPosXYZInfo(double dX, double dY, double dZ, ref double rX, ref double rY, ref double rZ) {
            rX = dX;
            rY = dY;
            rZ = dZ;
        }
        public static void GetPosXYTInfo(double dX, double dY, double dT, ref double rX, ref double rY, ref double rT) {
            rX = dX;
            rY = dY;
            rT = dT;
        }
        public static void GetPosXYZTInfo(double dX, double dY, double dZ, double dT, ref double rX, ref double rY, ref double rZ, ref double rT) {
            rX = dX;
            rY = dY;
            rZ = dZ;
            rT = dT;
        }

        public static eCOMP ChkCurrPos(int m, double chkPos = 0) {
            double cp = 0;
            CAXM.AxmStatusGetCmdPos(m, ref cp);

            if (!STS[m].bHomeComplete) return eCOMP.NotHome;
            if (Math.Abs(cp - chkPos) < 0.1) return eCOMP.Same;
            if (cp > (chkPos + 0.5)) return eCOMP.Plus;
            return eCOMP.Minus;
        }
        public static eCOMP ChkTeachPos(int m, int ChkPosNum) {
            double cp = 0;
            double dp = DATA[m, ChkPosNum].Pos;
            CAXM.AxmStatusGetCmdPos(m, ref cp);

            if (!STS[m].bHomeComplete) return eCOMP.NotHome;
            if (Math.Abs(cp - dp) < 0.2) return eCOMP.Same;
            if (cp > (dp + 0.5)) return eCOMP.Plus;
            return eCOMP.Minus;
        }
        public static eCOMP ChkTeachPos(int m, int ChkPosNum, double ChkRange) {
            double chk = ChkRange <= 0 ? 0.2 : ChkRange;
            double cp = 0;
            double dp = DATA[m, ChkPosNum].Pos;
            CAXM.AxmStatusGetCmdPos(m, ref cp);

            if (!STS[m].bHomeComplete) return eCOMP.NotHome;
            if (Math.Abs(cp - dp) < chk) return eCOMP.Same;
            if (cp > (dp + 0.5)) return eCOMP.Plus;
            return eCOMP.Minus;
        }
        public static bool ChkPosRange(int m, int ChkPosNum, double Range)
        {
            double cp = STS[m].CurrentPosition;
            double nPos = DATA[m, ChkPosNum].Pos - Range;
            double pPos = DATA[m, ChkPosNum].Pos + Range;

            if (nPos < cp && cp < pPos) return true;
            return false;
        }

        public static bool ChkBetweenTwoLocation(int m, double location1, double location2)
        {
            double cp = STS[m].CurrentPosition;
            double p1 = location1;
            double p2 = location2;
            if (location2 < location1)
            {
                p1 = location2;
                p2 = location1;
            }
            if (p1 < cp && cp < p2) return true;
            return false;
        } // 현재 모터 위치가 두 위치 사이에 있는지 확인

        public static bool ChkTwoAxisLocation(int m1, int m2, int p1, int p2)
        {
            if (ChkTeachPos(m1, p1) == (int)eCOMP.Same && ChkTeachPos(m2, p2) == (int)eCOMP.Same) return true;
            return false;
        } // 두 모터 위치 확인
#endregion << FUNCTION
    } // 모터 관련 정의   
}