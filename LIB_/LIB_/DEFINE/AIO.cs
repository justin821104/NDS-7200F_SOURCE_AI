using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIB_.DEFINE
{
    public class CAI
    {
        public static List<uint>[] mREAD_WORD   = new List<uint>[100]; //아날로그 워드 값

        public const int Cnt                    = 32;
        public static string[] Name             = new string[Cnt];  //아날로그 이름
        public static string[] Unit             = new string[Cnt];  //아날로그 사용 단위

        public static double[] Get              = new double[Cnt];
        public static double[] Volt             = new double[Cnt];
        public static double[] Measure          = new double[Cnt];
        public static double[] Value            = new double[Cnt];
        public static double[] SetConversion    = new double[Cnt];
        public static double[] Conv             = new double[Cnt];

        public static bool[] Max                = new bool[Cnt];

        public static double[] SetMax           = new double[Cnt];
        public static double[] Set              = new double[Cnt]; //셋팅 아날로그 값(%)


#if !_7200F && _7200E
        //2,3 모듈 12bit / 4,5 모듈 16bit
        public static int[] ModNum              = new int[] { 2, 3, 4/*, 5*/ };
        public static int[] Offset              = new int[] { 0, 1, 2, 3, 4, 5, 6, 7 };
        public static int[] Input               = new int[] { CDI.AI_DRIVE_AIR, CDI.AI_STAGE1_WORK_VAC, CDI.AI_SP1_NCS, CDI.AI_LD_PK_VAC };
        public static bool AIO_T1               = true;
#else
        public static int[] ModNum              = new int[] { 0, 1 };
        public static int[] Offset              = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 0, 1, 2, 3, 4, 5, 6, 7 };
        public static int[] Input;
        public static bool AIO_T1               = false;
#endif
        public static int[] Ch                  = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31 };

        public static short[] MaxAir            = new short[] { DIRVE_AIR, BLOW_AIR1, BLOW_AIR2, SPINDLE_AIR, PICKER_AIR };
        public static bool[] arrMaxAIR;

        public const short DIRVE_AIR            = 0;    // CH0-0 
        public const short BLOW_AIR1            = 1;    // CH0-1
        public const short BLOW_AIR2            = 2;    // CH0-2
        public const short SPINDLE_AIR          = 3;    // CH0-3
        public const short PICKER_FLOW          = 4;    // CH0-4
        public const short BLOW_AIR1_FLOW       = 5;    // CH0-5
        public const short BLOW_AIR2_FLOW       = 6;    // CH0-6
        public const short PICKER_AIR           = 7;    // CH0-7

        public const short STAGE1_WORK_VAC      = 8;    // CH0-8
        public const short STAGE1_CHUCK_VAC     = 9;    // CH0-9
        public const short STAGE2_WORK_VAC      = 10;   // CH0-10
        public const short STAGE2_CHUCK_VAC     = 11;   // CH0-11
        public const short SPINDLE_WORK_VAC     = 12;   // CH0-12
        public const short DRIVE_AIR_FLOW       = 13;   // CH0-13
        public const short SPINDLE1_WATER       = 14;   // CH0-14
        public const short SPINDLE2_WATER       = 15;   // CH0-15

        public const short SP1_NCS              = 16;   // CH1-0
        public const short SP2_NCS              = 17;   // CH1-1
        public const short SPINDLE_AIR_FLOW     = 18;   // CH1-2
        public const short ChkMATERIAL_2EA      = 19;   // CH1-3
        public const short a20                  = 20;   // CH1-4
        public const short a21                  = 21;   // CH1-5
        public const short a22                  = 22;   // CH1-6
        public const short a23                  = 23;   // CH1-7

        public const short LD_PKR_VAC           = 24;   // CH1-8
        public const short a25                  = 25;   // CH1-9
        public const short a26                  = 26;   // CH1-10
        public const short a27                  = 27;   // CH1-11
        public const short a28                  = 28;   // CH1-12
        public const short a29                  = 29;   // CH1-13
        public const short a30                  = 30;   // CH1-14
        public const short LASER_SENSOR         = 31;   // CH1-15

        //ARRAY
        public static int[] SpindleNCS          = { SP1_NCS, SP2_NCS };
        public static int[] StageWorkVac                                                                                                                                                                                                                                                                                                                  = { STAGE1_WORK_VAC, STAGE2_WORK_VAC };
    } //아날로그 값 정의
}