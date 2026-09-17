using HalconDotNet;
using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Object
{
    #region "MACHINE STRUCT"

    //인버터 관련 구조체
    public struct stControlWord
    {
        public byte SwitchOn;
        public byte EnableVoltage;
        public byte QuickStop;
        public byte EnableOperation;
        public byte Mode0;
        public byte Mode1;
        public byte Mode2;
        public byte FaultReset;
        public byte Hold;
        public byte Reserved9;
        public byte Reserved10;
        public byte Reserved11;
        public byte Reserved12;
        public byte Reserved13;
        public byte Reserved14;
        public byte Reserved15;
    } //인버터 워드 값
    public struct stStatusWord
    {
        public ushort ReadyToSwitchOn;
        public ushort SwitchedOn;
        public ushort OperationEnabled;
        public ushort Fault;
        public ushort VoltageEnabled;
        public ushort QuickStop;
        public ushort SwitchOnDisabled;
        public ushort Warning;
        public ushort Reserved;
        public ushort Remote;
        public ushort TargetReached;
        public ushort InternalLimitActive;
        public ushort SpeedZero;
        public ushort MaxTargetTorqueReached;
        public ushort Reserved14;
        public ushort Reserved15;
    } // 인버터 상태 값.
    public struct stDNC8RecvData
    {
        public byte Zero;
        public byte Length;
        public byte Dest;
        public byte Source;
        public byte Cmd;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] PDO_Header;
        public stStatusWord con;
        public ushort Refspeed;
        public ushort Reserved3;
        public ushort Reserved4;
        public byte checksum;
    }
    public struct stDNC8TransData
    {
        public byte Zero;
        public byte Length;
        public byte Dest;
        public byte Source;
        public byte Cmd;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] PDO_Header;
        public stControlWord con;
        public byte Refspeed;
        public byte Reserved3;
        public byte Reserved4;
        public sbyte checksum;
    }
    public struct stSPStatus
    {
        public bool bAlram;             // 알람 상태
        public bool bInposition;        // 인포지션
        public bool bSvOn;              // 서보 온 출력상태
        public bool bReady;             // 서보레디
        public bool bBusy;              // 모타가 움직이고 있는중임
        public bool bErrMove;           // 이동중 에러발생
        public double CurrentSpd;       // 모타의 현재 속도
        public bool bPort;              // 컴포트 상태 확인
        public double ActCur;           // 부하량
        public double RefSpd;           // 셋팅된 속도
        public ushort CmdSpeed;         //인버터에 보낼 속도 지정
    }
    public struct stSP
    {
        public const bool Run = true;
        public const bool Stop = false;
    }
    public struct stBIT
    {
        public const bool Fwd = true;
        public const bool Bwd = false;

        public const bool Open = true;
        public const bool Close = false;

        public const bool Left = true;
        public const bool Right = false;

        public const bool Lock = true;
        public const bool Unlock = false;

        public const bool On = true;
        public const bool Off = false;

        public const bool Search = true;
        public const bool NotSearch = false;

        public const bool Sensing = true;
        public const bool NotSensing = false;

        public const bool Cam = true;
        public const bool NotCam = false;

        public const bool UnitOffset = true;
        public const bool NotUnitOffset = false;

        public const bool Home = true;
        public const bool Rotate = false;

        public const bool Up = true;
        public const bool Down = false;

        public const bool Loader = true;
        public const bool NotLoader = false;

        public const bool Conveyor = true;
        public const bool Stacker = false;

        public const bool AND = true;
        public const bool OR = false;

        public const bool Delay = true;
        public const bool NotDelay = false;

        public const bool Work = true;
        public const bool Worked = false;
    }
    public struct stTackTime
    {
        public long sUph, eUph, cntUph;
        public long tmNow, tmOld;
        public long iDay;
    }
    /// <summary>
    /// 설비 패스워드 구조체
    /// OP      = 오퍼레이터 패스워드
    /// ENG     = 엔지니어 패스워드
    /// SUP     = 관리자 패스워드
    /// SOFT    = 개발자 패스워드
    /// </summary>
    public struct stPassword
    {
        public string OP;
        public string ENG;
        public string SUP;
        public string SOFT;
    }

    /// <summary>
    /// 쓰레드 정보
    /// </summary>
    public struct stThreadInfo
    {
        public stThreadFunctionInfo pfLogic;
        public stThreadFunctionInfo pfAction;

        public bool Use;                // 스레드 사용 유무
        public string thSts;            // 스레드 상태
        public string Logic, Action;    // 현재 실행중인 로직/액션
        public string Wait;             // 대기 상태
    }
    public struct stThreadFunctionInfo
    {
        public string sTime, eTime;
    }

    /// <summary>
    /// 로그 정보 
    /// </summary>
    public struct stLOGInfo
    {
        public string Exception;       // 예외처리 로그
        public string ParaEvent;       // RECIPE(PARAMETER) 변경 로그
        public string Manual;          // 메뉴얼 동작 로그
        public string Operate;         // 설비 이벤트 로그
        public string WarnMsg;         // 경고 메세지 발생시 로그
        public string PringMsg;        // 메세지 발생시 로그
        public string Measure;         //
        public string SawingInfo;
        public string MovePosErr;
        public string Danger;
        public string SawingMoving;
        public string YOffset;
        public string CenterOffsetData;
        public string LossReport;
        public string ToewrMessage;
        public string ACS;
        public string Remote;
        public string OneDayCount;
        public string UnloadingInfo;
        public string Contact;
        public string RunDown;
        public string RunProductOut;
        public string StageCenter;

        public string MonitoringLog;    // 삼성전자
        public string Sherlock;         // 삼성전기 sherlock log 

        public string RemoteScenario; // gem remote 시나리오.
    }

    /// <summary>
    /// SPC
    /// </summary>
    public struct stSPC
    {
        public string WorkTime;      // 조업시간 (장비 ON 시간)
        public string RunTime;       // 가동시간 (런닝[RUN] 시간)
        public string StopTime;      // 정지시간 (정지[IDLE] 시간) 
        public string PauseTime;     // 순간정지시간(에러타임[ERROR])
        public string ErrorTime;     // 고장시간(에러발생후 5분[ERROR])
        public string RunWaitTime;   // 가동대기시간 (런닝 중 대기 시간)
        public string RunDownTime;   // 런-다운시간 (런닝 중 가동대기후 5분)
        public string PauseCount;    // 순간정지횟수

        public int nWorkTime;
        public int nRunTime;
        public int nStopTime;
        public int nPauseTime;
        public int nErrorTime;
        public int nRunWaitTime;
        public int nRunDownTime;
        public int nPauseCount;
        public int nTotalProduct;

        public int nContinueRunTime;
    }

    /// <summary>
    /// 에러 관련
    /// </summary>
    public struct stErrInfo
    {
        public int kind;            // 에러종류
        public eLogLevel rstLevel;  //= enmLOG_LEVEL.lvNull; // 해제 레벨
        public bool enRec;           // 기록여부
    }

    public struct stERR
    {
        public int ErrorNumber;
        public string BeginTime;
        public string EndTime;
        public bool use;
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct stInfoSeq
    {
        public string Barcode;
        public string TrackInTime;
        public string TrackOutTime;
    }

    //FDC 정보
    public struct sFDC_DATA
    {
        public string Low;
        public string High;
        public string Value;
    }
    //USER 정보
    public struct sUSER_INFO
    {
        public string ID;
        public string Name;
        public string Password;
    }
    //LOT 정보
    public struct sLOT_INFO
    {
        public int nNUM;            //번호
        public string WorkScope;    //작업 구분

        public string LotID;                //LOT ID
        public string RecipeID;             //RECIPE ID
        public string Product;              //관리번호 (기종)
        public string Segment;              //공정
        public int Qty;                     //수량
        public string FilmNo;               //필름 번호
        public string Result;               //0:OK, 1:NG
        public string Message;              //MES MESSAGE
        public double WorkSizeX;            //사이즈X
        public double WorkSizeY;            //사이즈Y
        public string TrimBeforeThick;      //두께정보
        public string TrimBeforeThickUSL;   //두께 상한값
        public string TrimBeforeThickLSL;   //두께 하한값
        public string CurrentStrips;        //
        public int MagazineCnt;             //매거진 수량
        public int SubMatunitQty;           //MES 수량
        public int LoadingCount;            //투입 매수
        public int ExceptCount;             //제외 매수
        public int UnloadingCount;          //배출 매수
        public string WorkSort;             //작업 종류

        public string MgzID;               //매거진 ID
        public string JigID;               //지그 ID

        public string DispatchYN;           //Dispetch여부
        public string FirstLotID;           //우선순위 LOT
        public string InfoYM;               //변경점 정보 입력 여부

        public string DispatchCode;         //DISPATCH CODE
        public string DispatchNotFollowing; //DISPATCH 미준수 사유
        public string DispatchInfo;         //변경점 정보 확인

        public string ErrorCode;

        public int InCnt; //panel 투입 수량
        public int OutCnt; //panel 배출 수량
        public int CurCnt; //배출 수량과 동일
        public int PassCnt; //제외 매수

        public string DurableID; //치공구 ID
        public string ConsumableID; //자재 ID

        public string BarNo;
        public string PanelNo;
        public string SubLotNo;
    }
    public struct RTN_LOT_CANCEL
    {
        public string LotNo;
        public string Return;
        public string Message;
    }
    public struct PANEL_INFO {
        public int Index;                   //PANEL 수량
        public string Barcode;              //바코드

        public string LoadingStart;
        public string LoadingEnd;
        public string LoadingTact;

        public string AlignmentStart;
        public string AlignmentEnd;
        public string AlignmentTact;

        public string Ch1CutStart;
        public string Ch1CutEnd;
        public string Ch1CutTact;

        public string Ch2CutStart;
        public string Ch2CutEnd;
        public string Ch2CutTact;

        public string BarCleaningStart;
        public string BarCleaningEnd;
        public string BarCleaningTact;

        public string EjectStart;
        public string EjectEnd;
        public string EjectTact;

        public string TactTime;
        public string ST;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct stMSDC_Log
    {
        public string ID;
        public string CheckTime;
    }
    public struct stMSDC
    {
        public int Monthly;         //1~12 (월 1일)
        public int Weekly;          //1~7
        public int CheckTime;       //0~23 (시)
        public int Daily;           //0~23 (시)
        public int ExecTime;     //CHECK TIME (sec)
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct sDicingResult
    {
        public SpindleAxis[,,,] Standard;   // 맵핑 카메라 기준 다이싱 작업 데이터 버퍼 [stage, group, channel, cutindex]
        public SpindleAxis[,,,] Sp1;        // 스핀들1 작업 다이싱 작업 테이블 데이터 [stage, group, channel, cutindex]
        public SpindleAxis[,,,] Sp2;        // 스핀들2 작업 다이싱 작업 테이블 데이터 [stage, group, channel, cutindex]
        public SpindleAxis[,,,] Offset;     // 맵핑 카메라 쉬트 검사 신축성 옵셋값. [stage, group, channel, cutindex]
        public DualCutCnt[,,] Cut;          // 컷팅 수량 정보 버퍼 [stage, ch] -> [stage, group, channel]
    }

    public struct stInfoDicing
    {
        public double Z1_RPM;
        public double Z2_RPM;
        public int SkipFirst;    // 시작 스킵 컷팅 인덱스 (cnt)
        public int SkipLast;     // 끝 스킵 컷팅 인덱스 (cnt)
        public bool AllSkip;     // 해당 채널 컷팅 전체 스킵 
        public int AddFirst;     // 시작 컷팅 추가 인덱스 (cnt)
        public int AddLast;      // 끝 컷팅 추가 인덱스 (cnt)
        public int Mode;        // 0:Z1 , 1:Z2, 2:DUAL
        public int Dir;         // 0:DOWN, 1:UP, 2:REPEAT
        public double Speed;    // SAWING SPEED (mm/sec)
        public double Pitch;    // SAW INDEX PITCH (mm)

        //240709 추가
        public bool MutiCutMode;    // 멀티컷팅 모드 사용 유무 (4040 소재)
        public int CuttingLine;
        public double SecondCuttingPitch;
        public int SecondCuttingLine;

        public int AlingJump;
        public double Ditance;      // SAWING 거리

        public int Total;        // 전체 컷팅 수량
        public int InspectionLine; // 소재 컷팅 
        public double KerfLineViewPitch;

        //MANUAL BLADE DOWN 기능
        public int ManualDownIndexZ1;
        public int ManualDownIndexZ2;
        public int ManualDownPitchZ1; //0~9 => 0.001 ~ 0.01!!  >> (CMD.Is[CMD.Sp1AutoDownPitch1] + 1) / 1000;
        public int ManualDownPitchZ2;

        public double YOffset1; //STAGE1 Y SHEET OFFSET - CUTTING LINE SHIFT OFFSET CUT PITCH STAGE1
        public double YOffset2; //STAGE2 Y SHEET OFFSET - CUTTING LINE SHIFT OFFSET CUT PITCH STAGE2

        public double YIndexOffset1; //STAGE1 Y INDEX OFFSET - CUTTING LINE INDEX OFFSET PITCH STAGE1
        public double YIndexOffset2; //CUTTING LINE INDEX OFFSET PITCH STAGE2

        //CENTER ALIGN
        public int CenterAlignCount;
        public int[] CenterAlignIndex; // index number로 변경!
    }
    public struct stInfoDisingPos
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public double[] X;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public double[] Y;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public double[] Z;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public double[] T;
    }


    public struct stSlitData
    { // 
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 200)]
        public double[,] X; // STAGE X방향 Z POS
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 200)]
        public double[] Y; // MEASURE Y방향 Y POS
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 200)]
        public double[] Z; // MEASURE Z POS
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 200)]
        public double[,] Thickness; // 자재 두께 (X,Y)

        public double min; // warpage 측정 값 중 min값
        public double max; // warpage 측정 값 중 max 값
        public double Average; // warpage 측정 평균 값
        public double XPitch; // x방향 측정 피치
    }

    public struct stInfoBlade
    {
        public string Spec; // 사양
        public int Type; // 종류 0=HUB ,1=HUBLESS
        public double OD; // 블레이드 외경 (v)
        public double Thickness; // 블레이드 두께
        public int TotalCount; // 최대 사용 개수
        public double TotalLength; // 최대 사용 거리
        public double Exposure; // 최대 소모량 (v)
        public string Barcode; //바코드
        public int CurCount; //현재 사용 개수
        public double CurLength; // 현재 사용 거리
        public double CurExposure; // 현재 소모량
    }

    /// <summary>
    /// stInfoBladeUseCycle 리스트 추가 될 경우
    /// </summary>
    public struct stInfoBladeUseCycle
    {
        public string Model;    // 기종
        public double BladeOD;  //블레이드 OD
        public double FlangeOD; //플랜지 OD
        public double[] BarThickness; //소재 두께별 익스포져값
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct stInfoSpinner
    {
        public string ID;
        public int Total;
        public int Step;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = SPINNER_.CntBuffer)]
        public int[] Mode; // 세척 종류 0="", 1=WASH ,2=DRY ,3=TURN ,4=RINSE .5=(null)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = SPINNER_.CntBuffer)]
        public double[] Nozzle; // NOZZLE
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = SPINNER_.CntBuffer)]
        public int[] Time; // TIME
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = SPINNER_.CntBuffer)]
        public double[] Turn; // TURN
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct stDessingList
    {
        public string ID;
        public int Total;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = DRESSING_.CntBuffer)]
        public double[] Speed;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = DRESSING_.CntBuffer)]
        public int[] Count;
    }

    #endregion "MACHINE STRUCT"
    public struct TrinArea
    {
        public int SizeX;
        public int SizeY;
        public int Row1;
        public int Row2;
        public int Col1;
        public int Col2;
        public bool View;
    }


    public struct BtnSize
    {
        public int cx;
        public int cy;
        public int x1;
        public int y1;
        public int x2;
        public int y2;
        public int Width;
        public int Hight;
        public bool isNotDraw;
        public string Caption;
        public int Number;
    } //버튼 사이즈 구조체

    public struct Bt_VisionData
    {//비젼 구조체 
        public int Score;
        public int CenterOffsetScroe; //25.0525 HK.PARK 추가
        public string FileName;
        public int Cam;
        public TrinArea Pattern;
        public TrinArea Search;
        public TrinArea KerfCheck;
        public TrinArea CenterOffsetPattern; //25.0525 HK.PARK 추가
        public TrinArea CenterOffsetSearch;

        public double FovX;
        public double FovY;
        public double AniRadiusX; //네비게이션 영역값
        public double AniRadiusY; //네비게이션 영역값
        public double Hairline;

        public double GetPxelX; //22.0823 HK.PARK 찾은 마크 픽셀 값
        public double GetPxelY;
        public int PixelOffsetX; //23.1206 HK.PARK 프리얼라인 소재 기준 픽셀에서 찾은 위치 옵셋값
        public int PixelOffsetY;
        public double GetX;
        public double GetY;
        public double GetOffsetX;
        public double GetOffsetY;
        public double GetScore;
        public double GetAngle;
        public double GetTime;
        public double GetFind;
        public HObject GetFindImage;
        public HTuple WindowsHandle; // 이미지 디스플레이 핸들 
        public HTuple GrabberHandle; // 보드 연결 핸들 
        public bool CamConnect;
        public bool GetDispCheck; // 라이브 모드에서 이미지 드로잉 체크 
        public double ImageWidth;
        public double ImageHeight;

        public int DrawCutline; // 컷라인 영역에 표시 
        public int DrawButton; // 이미지 영역에 버튼 표시 
        public int DrawCenter; // 센터 영역에 표시 
        public bool Live; //라이브 모드 
        public bool Grab; //그렙 모드 

        public double kerfTopMin;
        public double kerfTopMax;
        public double kerfTopMean;
        public double kerfTopMinMaxMean;
        public double kerfTopUpMean;
        public double kerfTopDnMean;

        public double kerfBottomMin;
        public double kerfBottomMax;
        public double kerfBottomMean;
        public double kerfBottomMinMaxMean;
        public double kerfBottomUpMean;
        public double kerfBottomDnMean;

        public double kerfMinSize;
        public double kerfMaxSize;
        public double kerfMean;
        public double kerfMinMaxMean;
        public double kerfMaxMean;
        public double kerfMinMean;
        public double kerfSize;
        public double kerfCenterOffset;
    }
    #region VISION STRUCT

    #endregion

    #region "MOTION STRUCT"
    /// <summary>
    /// 모션 이송 정보 구조체
    /// </summary>
    public struct stMoveInfo
    {
        public int axis, slave;        // 축번호, 보조축 번호
        public double Pos, Spd, Acc, Dec; //위치, 속도, 가속도, 감속도
        public int MoveTime, Delay; //이송 오버 시간(msec), 이송 후 대기 (msec)
        public double rMove; // 상대 좌표 플래그
        public double OldPos;

        public bool bPOS;
        public bool bMINUS;
        public bool bPLUS;

        public string cmd, comment; // 특수 명령, 참고 주석
    }

    /// <summary>
    /// 모션 상태 확인 구조체 
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stMotionStatus
    {
        public bool bAlram;                         // 서보알람 상태
        public bool bInposition;                    // 인포지션
        public bool bSvOn;                          // 서보 온 출력상태
        public bool bReady;                         // 서보레디
        public bool bDone;                          // 드라이버 상태
        public bool bSensorCW;                      // +리미트 센서 상태
        public bool bSensorCCW;                     // -리미트 센서 상태
        public bool bSensorHome;                    // 홈 센서 상태
        public bool bEMO;                           // 비상 정지
        public bool bBusy;                          // 모타가 움직이고 있는중임
        public bool bMoving;                        // 모타가 포지션 이동중임
        public bool bMoveComplete;                  // 위치이동 완료
        public bool bHomming;                       // 모타가 홈서치 동작중임
        public bool bHomeComplete;                  // 원점복귀 완료

        public bool bErrMove;                       // 이동중 에러발생
        public bool bErrTime;                       // 시간초과 에러발생
        public bool bErrHome;                       // 홈서치중 에러발생
        public bool bErrCwLimit;                    // CW리미트감지 에러발생
        public bool bErrCCwLimit;                   // CCW리미트감지 에러발생
        public bool bErrSwLimitP;                   // +방향 SW리미트감지 에러발생
        public bool bErrSwLimitM;                   // -방향 SW리미트감지 에러발생
        public bool bErrSVAlarm;                    // 서보드라이버 알람발생 에러
        public bool bErrParam;                      // 모타파라미터(s/w) 설정에러

        public double SimulationPos;                // 시뮬레이션 현재 위치 (노트북에서 테스트 진행 할 경우!)
        public string SimulationDir;                // 시뮬레이션 구동 방향 ("+"/ "-")

        public double CurrentPosition;              // 모타의 현재위치
        public double CurrentGap;                   // 모타의 1D보정시 갭
        public double CmdPosition;                  // CMD 위치
        public double CurrentRatio;                 // 모터 현재 부하율 
        public double CurrentSpeed;                 // 모터의 현재 속도

        public bool[] thisPosition;                 // 현재 위치에 있음.

        public string Status;                       // 마지막 구동명령

        public string strHome;                      // 홈 문자열
        public string strMove;                      // 구동 문자열
        public string strStop;                      // 정지명령 문자열
        public string strOther;                     //

        public double dCurSpeed;                    // 모터 현재 속도
    }

    /// <summary>
    /// 구동 명령 구조체 
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stMotorCMD
    {
        public bool CMDJogPitchCw;                  // CW 방향으로 피치 이동
        public bool CMDJogPitchCcw;                 // CCW 방향으로 피치 이동
        public bool CMDJogCW;                       // CW방향으로 조그이동 명령
        public bool CMDJogCCW;                      // CCW방향으로 조그이동 명령
        public bool CMDRMove;                       // 상대좌표 이동명령
        public bool CMDMove;                        // 절대좌표 이동명령
        public bool CMDHome;                        // 홈명령
        public bool CMDEStop;                       // 서보 급정지 명령
        public bool CMDErrorClear;                  // 모든 에러리셋
        public bool CMDReset;                       // 드라이버 에러리셋
        public bool spdNoChange;                    // 가동율 적용안함.
    }

    /// <summary>
    /// 
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stMotorCheck
    {
        public int axis;                            // 축번호
        public double pos, spd, acc, dcc;           // 이송
        public int time;                            // 이송 시간
        public string sLog, errLog, fLog;           // 시작/에러/종료 로그
        public long sTime, eTime, timeStop, rTime;  // 시작/종료/중단 시간
        public string coment;                       // 코멘트
        public bool OnBusy;                         // 비지 발생
        public double posBegin, posStop, posGap;    // 목표위치값/중단위치값
        public string cmd;
        public double toller;                       // 위치편차값
        public bool onlyStart, noChange;            // 정지 후 확인 안함 /구동 속도 가동율 X
        public string sts;                          // 구동 진행 상태
        public string Ev;                           // 정지/ 에러 발생 (외부 이벤트)
        public string rslt;                         // 이동 결과
    }

    /// <summary>
    /// 모션 구동 옵션 기능 
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stMotorOption
    {
        public bool SpeedNoChange;                  // 구동 속도 변환 안함.
        public bool DontStop;                       // CYCLE STOP 조건(일시정지 기능 안함)
        public double posTarget;                    // 
    }

    /// <summary>
    /// 모션 소프트 리미트 데이터
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stMotorSoftData
    {
        public double CwSoftLimit;
        public double CcwSoftLimit;
        public double MaxPitch;

        public double MinSpd;
        public double MaxSpd;

        public double MinAcc;
        public double MaxAcc;
        public double MinDec;
        public double MaxDec;

        public double JogHighSpd;
        public double JogMiddleSpd;
        public double JogLowSpd;

        public double ShortLength;
        public double ShortSpeed;
    }

    /// <summary>
    /// 모터 티칭값 리미트 설정
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stMotorTeachingLimit
    {
        public double PosPLimit, PosNLimit;
        public bool Enable;
    }

    /// <summary>
    /// IO 옵션 기능 
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stIO
    {
        public bool ContactB;   // A접점이면 TRUE;
        public bool Checked;    // 체크 완료면 TRUE;
        public bool Virtual;    // 가상 IO면 TRUE;
    }

    /// <summary>
    /// WARNNING MESSAGE 정의
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stCONFIRM
    {
        public int num;         // 경고메시지 번호
        public string msg;      // 경고메시지명
        public bool useable;
        public bool result;
        public bool process;
        public bool AfterReset;
        public int bz;
        public int[] AllBzNum;
        public bool TypeOk;
        public bool MoveOK;
        public int Group;
        public int Channal;
        public int MoveAxisY;
        public int MoveAxisX;
        public int MoveAxisT;
        public bool CenterOffsetMark; // 해당 마크가 센터 옵셋 마크인지 확인 25.0523 hk.park 
        public bool LowCam; // 저배율 카메라로 검사 유무 25.1224 hk.park

        public bool isShowEmptPocket;
        public int thread; // 발생 쓰레드 번호!
    }

    /// <summary>
    /// 메뉴얼 상태 확인 구조체 
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct stInfoMANUAL
    {
        public int Num;     // 메뉴얼 실행 번호

        public string[] Arr;
        public string Label;
        public string Message;

        public string strSelect; //
        public string cmd;  //  

        public int nRESULT;
        public bool bRESULT;
        public double dRESULT;
        public string sRESULT;

        public bool bLABEL;
        public bool bBUTTON;

        public int iMT1;
        public int iMT2;
        public int iMT3;
        public int iMT4;

        public int int_1;
        public int int_2;
        public int int_3;
        public int int_4;
        public int int_5;
        public int int_6;

        public bool bool_1;
        public bool bool_2;
        public bool bool_3;
        public bool bool_4;

        public double double_1;
        public double double_2;
        public double double_3;
        public double double_4;

        public dxy PosXY_1;
        public dxy PosXY_2;
        public dxy PosXY_3;

        public bool Option;
    }
    #endregion "MOTION STRUCT"

    #region "MATH STRUCT"
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SpindleAxis
    {
        public double x, y, t, y2;
        public int dir;
        public bool cut;
    }

    [Flags]
    public enum eCntMode
    {
        Half = 0, AddSp1, AddSp2
    } // 가공정보 0:반반 / 1:SP1 더 컷팅(정방향) / 2:SP2 더 컷팅 (역방향)

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct DualCutCnt
    {
        public int SP1Start, SP1End, SP2Start, SP2End;
        public int CountMode; // spindle 가공 정보 = 0:반반, 1:sp1 더 컷팅, 2:sp2 더 컷팅

        public dxyzt LowPoint1; // 저배율 1포인트 위치
        public dxyzt LowPoint2; // 저배율 2포인트 위치
        public dxyz LowP1Start; // 저배율 1포인트 시작 위치값
        public dxyz LowP2Start; // 저배율 2포인트 시작 위치값
        public double LowPointT;
        public double LowCamT;

        public dxyzt Point1; // 1포인트 위치
        public dxyzt Point2; // 2포인트 위치
        public dxyzt Point3; // 1포인트 끝위치
        public dxyzt Point4; // 2포인트 끝위치

        public dxyz P1Start; // 1포인트 시작 위치값
        public dxyz P2Start; // 2포인트 시작 위치값
        public dxyz P1End;   // 1포인트 끝 위치값
        public dxyz P2End;   // 2포인트 끝 위치값
        public double PointT;

        public double TopBtmAngle;  // 3,4위치에 대한 앵글값!

        public dxyt Standard;   // 다이싱 위치 연산 기준 값 (1포인트 시작 위치임)
        public double Distance; // 쏘잉 거리 (1포인트/2포인트 마크 간격)

        //전체 얼라인 마크 검사시 위치값.
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 999)]
        public dxyz[] AllTop;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 999)]
        public dxyz[] AllBtm;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 999)]
        public double[] AllT;

        //신축성 인덱스옵셋
        public double TopLength, BtmLength, OffsetY; //
        public double IndexOffsetY;

        //신축성 Center Offset
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
        public dxy[] TopCenter; //옵셋 값
        public dxy TopCenterAve; //cp1

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
        public dxy[] BtmCenter; //옵셋 값
        public dxy BtmCenterAve; //cp2

        public double CenterIndexOffset;
        public double CenterYOffset;
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MATRIX3X3
    {
        public double m11, m12, m13;
        public double m21, m22, m23;
        public double m31, m32, m33;

        //생성자에서 초기화
        public MATRIX3X3(double d11, double d12, double d13, double d21, double d22, double d23, double d31, double d32, double d33)
        {
            this.m11 = d11;
            this.m12 = d12;
            this.m13 = d13;
            this.m21 = d21;
            this.m22 = d22;
            this.m23 = d23;
            this.m31 = d31;
            this.m32 = d32;
            this.m33 = d33;
        }
    };

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct dxy
    {
        public double x;
        public double y;

        public dxy(double dX, double dY)
        {
            x = dX;
            y = dY;
        }

        public dxy(dxy xy)
        {
            x = xy.x;
            y = xy.y;
        }

        public bool IsSamePoint(dxy xy, double dLimitSame = 0.001)
        {
            if (Math.Abs(x - xy.x) > dLimitSame) return false;
            if (Math.Abs(y - xy.y) > dLimitSame) return false;
            return true;
        }
    };

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ixy
    {
        public int x;
        public int y;
        public ixy(int ix, int iy)
        {
            x = ix;
            y = iy;
        }
        public ixy(ixy xy)
        {
            x = xy.x;
            y = xy.y;
        }
        public bool IsSamePoint(ixy xy, int iLimitSame = 0)
        {
            if (Math.Abs(x - xy.x) > iLimitSame) return false;
            if (Math.Abs(y - xy.y) > iLimitSame) return false;
            return true;
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct RefAxis
    {
        public double X;
        public double T;
        public double Y1;
        public double Y2;
        public double Y3;
        public double Z1;
        public double Z2;
        public double Z3;
        public double X1;
        public double T1;
        public double X2;
        public double T2;
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct dxyz
    {
        public double x;
        public double y;
        public double z;
    };

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct dxyzt
    {
        public double x;
        public double y;
        public double z;
        public double t;
    };

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct dxyt
    {
        public double x;
        public double y;
        public double t;
    };
    #endregion "MATH STRUCT"
}