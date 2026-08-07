using LIB_.DEFINE;
using Object;

namespace NDS_7200E.SYSTEM
{
    public class CMANUAL_REPEAT : DATA_
    {
        public void Run()
        {
            while (true)
            {
                if (gExit) return;
                UTIL_.DELAY(100);
                if (!bMANUAL_REPEAT) continue;
                if (eMCStatus == eMachineStatus.DRY || eMCStatus == eMachineStatus.AUTO) continue;

                int num1 = iMANUAL.Num;
                int num2 = GetSecondNumber(num1);
                if (num2 < 1) continue;

                while (bMANUAL_REPEAT)
                {
                    UTIL_.RunManual(num1, "REPEAT_" + iMANUAL.Label);
                    while (bMF) UTIL_.DELAY(10);
                    if (eMCStatus == eMachineStatus.AUTO) break;

                    UTIL_.DELAY(CInt.Is[CInt.ManualRepeatDelay]);
                    UTIL_.RunManual(num2, "REPEAT_" + iMANUAL.Label);
                    while (bMF) UTIL_.DELAY(10);
                    if (eMCStatus == eMachineStatus.AUTO) break;
                    UTIL_.DELAY(CInt.Is[CInt.ManualRepeatDelay]);
                }
            }
        }

        private int GetSecondNumber(int n)
        {
            int[] num_1 = { 328, 330, 353, 355, 600, 300, 303, 311, 310, 312, 313, 314, 315, 316, 317, 318, 319, 320, 321, 322, 323, 324, 325, 326, 327, 602, 603, 604, 302, 305, 306, 340, 341, 342, 343, 344, 345, 346, 347, 348, 349, 350, 351, 352, 328, 330, 353, 355, 332, 357 };
            int[] num_2 = { 329, 331, 354, 356, 601, 301, 304, 311, 310, 312, 313, 314, 315, 316, 317, 318, 319, 320, 321, 322, 323, 324, 325, 326, 327, 602, 603, 604, 302, 305, 306, 340, 341, 342, 343, 344, 345, 346, 347, 348, 349, 350, 351, 352, 329, 331, 354, 356, 332, 357 };
            for (int jyt = 0; jyt < num_1.Length; jyt++)
            {
                if (n == num_1[jyt]) return num_2[jyt];
            }
            for (int jyt = 0; jyt < num_1.Length; jyt++)
            {
                if (n == num_2[jyt]) return num_1[jyt];
            }
            return -1;
        }
    }
}