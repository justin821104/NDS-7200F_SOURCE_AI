using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIB_.DEFINE
{
    public class CWT
    {
        public const int Cnt = 11;
        public static string[] Name = new string[Cnt];

        public static double[] Offset = new double[Cnt];
        public static double[] Value = new double[Cnt];
        public static double[] Water = new double[Cnt];

        public static bool[] Is = new bool[Cnt];    // 현재 입력 상태  
        public static bool[] Max = new bool[Cnt];

        public static double[] SetMax = new double[Cnt];
        public static double[] Set = new double[Cnt];

        public static double[] OldMax = new double[Cnt];
        public static double[] Old = new double[Cnt];

        public static int[] Input = new int[] {
                                                CDI.SPINDLE1_WATER_CURTAIN_WATER, CDI.SPINDLE1_NCS_WATER,
                                                CDI.SPINDLE1_DICING_NOZZLE_WATER, CDI.SPINDLE1_BLADE_CLEAN_WATER,   CDI.SPINDLE1_COOLING_WATER,
                                                CDI.SPINDLE2_WATER_CURTAIN_WATER, CDI.SPINDLE2_NCS_WATER,
                                                CDI.SPINDLE2_DICING_NOZZLE_WATER, CDI.SPINDLE2_BLADE_CLEAN_WATER,   CDI.SPINDLE2_COOLING_WATER,
                                                CDI.NOZZLE_WATER_WATER
        };// 워터 input 리스트

        public const short SP1_WATER_CURTAIN = 0;
        public const short SP1_NCS_WATER = 1;

        public const short SP1_DICING_NOZZLE_WATER = 2;
        public const short SP1_BLADE_CLEAN_WATER = 3;
        public const short SP1_COOLING_WATER = 4;

        public const short SP2_WATER_CURTAIN = 5;
        public const short SP2_NCS_WATER = 6;

        public const short SP2_DICING_NOZZLE_WATER = 7;
        public const short SP2_BLADE_CLEAN_WATER = 8;
        public const short SP2_COOLING_WATER = 9;

        public const short NOZZLE_WATER = 10;

        //ARRAY
        public static int[] BladeCleanWater = { SP1_BLADE_CLEAN_WATER, SP2_BLADE_CLEAN_WATER };
        public static int[] DicingNozzleWater = { SP1_DICING_NOZZLE_WATER, SP2_DICING_NOZZLE_WATER };
        public static int[] SpindleCoolingWater = { SP1_COOLING_WATER, SP2_COOLING_WATER };
    } //워터 값 정의
}