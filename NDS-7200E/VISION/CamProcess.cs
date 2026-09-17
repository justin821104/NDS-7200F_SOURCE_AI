using HalconDotNet;
using LIB_.DEFINE;
using Object;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NDS_7200E.VISION
{
    public class CamProcess : DATA_
    {
        public static bool bConnected = false;
        public delegate void procAddMSGEvent(string XPos, string YPos, string Angle, string Score, string Result);
        public static event procAddMSGEvent ProMSGEvent;

        static HObject NOReginTemp = null;
        static HObject CropImage = null;
        static int MaskSaveMode = 0;
        static dxy R1, R2;

        public static void Init()
        { //함수 초기화 
            int iNotDraw1, iNotDraw2, iNotDraw3, iNotDraw4;
            for (int i = 0; i < VISION_.BtSize.Length; i++)
            {
                VISION_.BtSize[i].cx = 0;
                VISION_.BtSize[i].cy = 0;
                VISION_.BtSize[i].x1 = 0;
                VISION_.BtSize[i].y1 = 0;
                VISION_.BtSize[i].x2 = 0;
                VISION_.BtSize[i].y2 = 0;
                VISION_.BtSize[i].Width = 0;
                VISION_.BtSize[i].Hight = 0;
                VISION_.BtSize[i].isNotDraw = false;

                iNotDraw1 = (int)DisplayButton.CutLIne_M;
                iNotDraw2 = (int)DisplayButton.CutLine_Up;
                iNotDraw3 = (int)DisplayButton.CutLine_Down;
                iNotDraw4 = (int)DisplayButton.CutLIne_D;

                if ((iNotDraw1 == i) || (iNotDraw2 == i) || (iNotDraw3 == i) || (iNotDraw4 == i))
                {
                    VISION_.BtSize[i].isNotDraw = true;
                }
                VISION_.BtSize[i].Caption = "";
                VISION_.BtSize[i].Number = 0;
            }
            VISION_.AllOption.NowCh = 1;
            VISION_.AllOption.NowPi = 1;
            VISION_.AllOption.NowLine = 0;

            for (int iPi = 0; iPi < DICING_.cntGroup; iPi++)
            {
                for (int iCh = 0; iCh < DICING_.cntCh; iCh++)
                {
                    VISION_.AllOption.ChOption[iPi, iCh] = new VISION_.Ch_option();
                    VISION_.AllOption.ChOption[iPi, iCh].Total_line = 0;
                    VISION_.AllOption.ChOption[iPi, iCh].Angle = 0;
                    for (int i = 0; i < VISION_.MaxLine; i++)
                    {
                        VISION_.AllOption.ChOption[iPi, iCh].Line_Color[i] = 0;
                    }
                }
            }
            VISION_.BtSize[(int)DisplayButton.HairLine_D].Number = 1;

            foreach (eCAM item in Enum.GetValues(typeof(eCAM)))
            { //카메라 별 초기옵션 적용 
                int icamera = (int)item;
                switch (item)
                {
                    case eCAM.Mapping:
                        VISION_.Data[icamera].DrawButton = 1;
                        VISION_.Data[icamera].DrawCenter = 1;
                        break;
                    case eCAM.Spindle1:
                        VISION_.Data[icamera].DrawButton = 1;
                        VISION_.Data[icamera].DrawCenter = 1;
                        break;
                    case eCAM.Spindle2:
                        VISION_.Data[icamera].DrawButton = 1;
                        VISION_.Data[icamera].DrawCenter = 1;
                        break;
                    case eCAM.PreAlign:
                        VISION_.Data[icamera].DrawButton = 0;
                        VISION_.Data[icamera].DrawCenter = 1;
                        break;
                    case eCAM.MappingLow:
                        VISION_.Data[icamera].DrawButton = 1;
                        VISION_.Data[icamera].DrawCenter = 1;
                        break;
                    default:
                        break;
                }
            }
            //   Button_Area_Init(ImageSize_Width, ImageSize_Hight);
            try
            {
                HOperatorSet.WaitSeconds(0.01);
                VISION_.LicenseCheck = 1;
                C.Cam.Set_GigECamera(); // 기가 이더넷 카메라 초기화
                bConnected = true;
            }
            catch (HalconException HDevExpDefaultException)
            {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                VISION_.LicenseCheck = 0;
                LogWR_.SaveLogException("CamProcess->Init Fail <ERR" + Errnumber + ">", HDevExpDefaultException);
            }
        } // 카메라 초기화 함수!. 

        public static void AddPatternResult(string x, string y, string angle, string score, string result)
        {
            try
            {
                ProMSGEvent?.Invoke(x, y, angle, score, result);
            }
            catch (Exception EX)
            {
                LogWR_.SaveLogException("[modCAMProcess] AddPatternResult FAIL!", EX);
            }
        }

#if _HALCON_12
        static public void Set_WindowsID(IntPtr MappingHalconID, HTuple MappingLHalconID, HTuple PreAlignHalconID, HTuple Spindle1HalconID, HTuple Spindle2HalconID, bool NoDraw){ //화일 데이터에서 셋팅데이터 변경 
            VISION_.Data[(int)eCAM.Mapping].WindowsHandle = MappingHalconID;
            VISION_.Data[(int)eCAM.MappingLow].WindowsHandle = MappingLHalconID;
            VISION_.Data[(int)eCAM.PreAlign].WindowsHandle = PreAlignHalconID;
            VISION_.Data[(int)eCAM.Spindle1].WindowsHandle = Spindle1HalconID;
            VISION_.Data[(int)eCAM.Spindle2].WindowsHandle = Spindle2HalconID;

            if (NoDraw){
                VISION_.Data[(int)eCAM.Mapping].DrawButton = 0;
                VISION_.Data[(int)eCAM.MappingLow].DrawButton = 0;
                VISION_.Data[(int)eCAM.Spindle1].DrawButton = 0;
                VISION_.Data[(int)eCAM.Spindle2].DrawButton = 0;
            }
            else{
                VISION_.Data[(int)eCAM.Mapping].DrawButton = 1;
                VISION_.Data[(int)eCAM.MappingLow].DrawButton = 1;
                VISION_.Data[(int)eCAM.Spindle1].DrawButton = 1;
                VISION_.Data[(int)eCAM.Spindle2].DrawButton = 1;
            }
        }
#else
        static public void Set_WindowsID(HTuple MappingHalconID, HTuple MappingLHalconID, HTuple PreAlignHalconID, HTuple Spindle1HalconID, HTuple Spindle2HalconID, bool NoDraw)
        { //화일 데이터에서 셋팅데이터 변경 
            VISION_.Data[(int)eCAM.Mapping].WindowsHandle = MappingHalconID;
            VISION_.Data[(int)eCAM.MappingLow].WindowsHandle = MappingLHalconID;
            VISION_.Data[(int)eCAM.PreAlign].WindowsHandle = PreAlignHalconID;
            VISION_.Data[(int)eCAM.Spindle1].WindowsHandle = Spindle1HalconID;
            VISION_.Data[(int)eCAM.Spindle2].WindowsHandle = Spindle2HalconID;

            if (NoDraw) {
                VISION_.Data[(int)eCAM.Mapping].DrawButton = 0;
                VISION_.Data[(int)eCAM.MappingLow].DrawButton = 0;
                VISION_.Data[(int)eCAM.Spindle1].DrawButton = 0;
                VISION_.Data[(int)eCAM.Spindle2].DrawButton = 0;
            }
            else {
                VISION_.Data[(int)eCAM.Mapping].DrawButton = 1;
                VISION_.Data[(int)eCAM.MappingLow].DrawButton = 1;
                VISION_.Data[(int)eCAM.Spindle1].DrawButton = 1;
                VISION_.Data[(int)eCAM.Spindle2].DrawButton = 1;
            }
        }
#endif
        static void IniTrainData(int nCamNum) {
            VISION_.Data[nCamNum].GetAngle = 0;
            VISION_.Data[nCamNum].GetFind = 0;
            VISION_.Data[nCamNum].GetScore = 0;
            VISION_.Data[nCamNum].GetTime = 0;
            VISION_.Data[nCamNum].GetX = 0;
            VISION_.Data[nCamNum].GetY = 0;
        }

        static public void Set_size(int Cameranumber, int mode, int Width, int Height) {
            if (VISION_.LicenseCheck == 0) return;
            //mode = 0:Pattern, 1:Search, 2:KerfCheck, 3:CenterOffsetPattern, 4:CenterOffsetSearch
            int imageWidth, imageHeight;
            if (Cameranumber == (int)eCAM.PreAlign) UTIL_.DELAY(1);
            try {
                imageWidth = (int)VISION_.Data[Cameranumber].ImageWidth;
                imageHeight = (int)VISION_.Data[Cameranumber].ImageHeight;
                HTuple Row1 = 0, Col1 = 0, Row2 = 0, Col2 = 0;
                if (Height > imageHeight) Height = imageHeight;
                if (Width > imageWidth) Width = imageWidth;
                if (Height < 0) Height = 50;
                if (Width < 0) Width = 50;
                if (Height > 0) {
                    Row1 = (imageHeight / 2) - (Height / 2);
                    Row2 = (imageHeight / 2) + (Height / 2);
                }
                if (Width > 0) {
                    Col1 = (imageWidth / 2) - (Width / 2);
                    Col2 = (imageWidth / 2) + (Width / 2);
                }

                if (mode == 0) { //패턴 등록 영역 
                    int OffsetX = 0, OffsetY = 0;
                    if (Cameranumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함 
                        OffsetX = (((int)(CMC.Is[CMC.PreAlignCamPixelX] / 2) - (int)CDbl.Is[CDbl.PreAlignStandardOffsetX]) * -1) + VISION_.PreAlignMakrOffset.x;
                        OffsetY = 0;
                    }
                    if (Height > 0) {
                        VISION_.Data[Cameranumber].Pattern.SizeY = Height;
                        VISION_.Data[Cameranumber].Pattern.Row1 = Row1 + OffsetY;
                        VISION_.Data[Cameranumber].Pattern.Row2 = Row2 + OffsetY;
                    }
                    if (Width > 0) {
                        VISION_.Data[Cameranumber].Pattern.SizeX = Width;
                        VISION_.Data[Cameranumber].Pattern.Col1 = Col1 + OffsetX;
                        VISION_.Data[Cameranumber].Pattern.Col2 = Col2 + OffsetX;
                    }
                }
                else if (mode == 1) { //패턴 찾는 영역 
                    int OffsetX = 0, OffsetY = 0;
                    if (Cameranumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함 
                        OffsetX = (((int)(CMC.Is[CMC.PreAlignCamPixelX] / 2) - (int)CDbl.Is[CDbl.PreAlignStandardOffsetX]) * -1) + VISION_.PreAlignSearchOffset.x;
                        OffsetY = 0;// VISION_.PreAlignSearchOffset.y;
                    }
                    if (Height > 0) {
                        VISION_.Data[Cameranumber].Search.SizeY = Height;
                        VISION_.Data[Cameranumber].Search.Row1 = Row1 + OffsetY;
                        VISION_.Data[Cameranumber].Search.Row2 = Row2 + OffsetY;
                    }
                    if (Width > 0) {
                        VISION_.Data[Cameranumber].Search.SizeX = Width;
                        VISION_.Data[Cameranumber].Search.Col1 = Col1 + OffsetX;
                        VISION_.Data[Cameranumber].Search.Col2 = Col2 + OffsetX;
                    }
                }
                else if (mode == 2) { // 커프 측정 영역 
                    if (Height > 0) {
                        VISION_.Data[Cameranumber].KerfCheck.SizeY = Height;
                        VISION_.Data[Cameranumber].KerfCheck.Row1 = Row1;
                        VISION_.Data[Cameranumber].KerfCheck.Row2 = Row2;
                    }
                    if (Width > 0) {
                        VISION_.Data[Cameranumber].KerfCheck.SizeX = Width;
                        VISION_.Data[Cameranumber].KerfCheck.Col1 = Col1;
                        VISION_.Data[Cameranumber].KerfCheck.Col2 = Col2;
                    }
                }
                else if (mode == 3) { //센터옵셋 패턴 등록 영역 
                    if (Height > 0) {
                        VISION_.Data[Cameranumber].CenterOffsetPattern.SizeY = Height;
                        VISION_.Data[Cameranumber].CenterOffsetPattern.Row1 = Row1;
                        VISION_.Data[Cameranumber].CenterOffsetPattern.Row2 = Row2;
                    }
                    if (Width > 0) {
                        VISION_.Data[Cameranumber].CenterOffsetPattern.SizeX = Width;
                        VISION_.Data[Cameranumber].CenterOffsetPattern.Col1 = Col1;
                        VISION_.Data[Cameranumber].CenterOffsetPattern.Col2 = Col2;
                    }
                }
                else if (mode == 4) { //센터옵셋 패턴 찾는 영역
                    if (Height > 0) {
                        VISION_.Data[Cameranumber].CenterOffsetSearch.SizeY = Height;
                        VISION_.Data[Cameranumber].CenterOffsetSearch.Row1 = Row1; VISION_.Data[Cameranumber].CenterOffsetSearch.Row2 = Row2;
                    }
                    if (Width > 0) {
                        VISION_.Data[Cameranumber].CenterOffsetSearch.SizeX = Width;
                        VISION_.Data[Cameranumber].CenterOffsetSearch.Col1 = Col1;
                        VISION_.Data[Cameranumber].CenterOffsetSearch.Col2 = Col2;
                    }
                }
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("modHALCON", "Set_size" + Errnumber);
            }
        }

        static public void Set_Disp_Image(eCAM Camera) { // 이미지 디스플레이 
            int inumber = (int)Camera;
            HTuple WindowsID;
            if (VISION_.LicenseCheck == 0) return;
            HObject OrginImage = null;
            WindowsID = VISION_.Data[inumber].WindowsHandle;
#if _HALCON_12
            if (WindowsID != 0) {
#else
            if (WindowsID != null) {
#endif
                try {
                    HTuple Width, Height;
                    if (VISION_.GrabImage[inumber] == null) return;
                    HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage); // 원본 이미지          
                    HOperatorSet.SetSystem("clip_region", "false"); //리젼 해상도 제한없이 생성
                    HOperatorSet.GetImageSize(OrginImage, out Width, out Height);
                    HOperatorSet.SetPart(WindowsID, 0, 0, Height, Width);
                    HOperatorSet.SetDraw(WindowsID, "margin");
                    if (eCAM.PreAlign == (eCAM)inumber) {
                        //HOperatorSet.MirrorImage(OrginImage, out OrginImage, "row"); // 이미지 상하반전 251107
                    }
                    HOperatorSet.SetSystem("flush_graphic", "false");
                    HOperatorSet.DispObj(OrginImage, WindowsID);
                    HTuple Row1, Col1, Row2, Col2;

                    if (VISION_.Data[inumber].DrawCutline == 1) { //컷라인 영역에 표시 
                        Cutline_draw(WindowsID, Width, Height);
                    }
                    else {
                        #region 조건에 따른 영역 그리기 
                        if (VISION_.Data[inumber].DrawButton == 1) { //버튼 영역을 그리면 표시 
                            Button_draw(WindowsID, Width, Height);
                        }
                        if (VISION_.Data[inumber].Pattern.View) { //패턴 등록 영역 표시 
                            Row1 = VISION_.Data[inumber].Pattern.Row1;
                            Row2 = VISION_.Data[inumber].Pattern.Row2;
                            Col1 = VISION_.Data[inumber].Pattern.Col1;
                            Col2 = VISION_.Data[inumber].Pattern.Col2;
                            HObject AreaRegion = null;
                            HOperatorSet.GenEmptyObj(out AreaRegion);
                            HOperatorSet.GenRectangle1(out AreaRegion, Row1, Col1, Row2, Col2);
                            HOperatorSet.SetColor(WindowsID, "red");
                            if (inumber == (int)eCAM.PreAlign) {
                                HOperatorSet.SetColor(WindowsID, "red");
                                HTuple MarkWidth = Row2 - Row1, MarkHeight = Col2 - Col1;
                                HOperatorSet.DispLine(WindowsID, Row1 + (MarkWidth / 2), Col1, Row1 + (MarkWidth / 2), Col2);
                                HOperatorSet.DispLine(WindowsID, Row1, Col1 + (MarkHeight / 2), Row2, Col1 + (MarkHeight / 2));
                            }
                            HOperatorSet.DispObj(AreaRegion, WindowsID);
                            AreaRegion.Dispose();
                        }
                        if (VISION_.Data[inumber].Search.View) { //패턴 찾는 영역 표시 
                            Row1 = VISION_.Data[inumber].Search.Row1;
                            Row2 = VISION_.Data[inumber].Search.Row2;
                            Col1 = VISION_.Data[inumber].Search.Col1;
                            Col2 = VISION_.Data[inumber].Search.Col2;
                            if (inumber == (int)eCAM.PreAlign) Col2 = VISION_.Data[inumber].Search.Col2; // /2;
                            HObject AreaRegion = null;
                            HOperatorSet.GenEmptyObj(out AreaRegion);
                            HOperatorSet.GenRectangle1(out AreaRegion, Row1, Col1, Row2, Col2);
                            HOperatorSet.SetColor(WindowsID, "blue");
                            HOperatorSet.DispObj(AreaRegion, WindowsID);
                            AreaRegion.Dispose();
                        }
                        if (VISION_.Data[inumber].KerfCheck.View) { // 커프 찾기 영역 표시
                            Row1 = VISION_.Data[inumber].KerfCheck.Row1;
                            Row2 = VISION_.Data[inumber].KerfCheck.Row2;
                            Col1 = VISION_.Data[inumber].KerfCheck.Col1;
                            Col2 = VISION_.Data[inumber].KerfCheck.Col2;
                            HObject AreaRegion = null;
                            HOperatorSet.GenEmptyObj(out AreaRegion);
                            HOperatorSet.GenRectangle1(out AreaRegion, Row1, Col1, Row2, Col2);
                            HOperatorSet.SetColor(WindowsID, "blue");
                            HOperatorSet.DispObj(AreaRegion, WindowsID);
                            AreaRegion.Dispose();
                        }
                        if (VISION_.Data[inumber].CenterOffsetPattern.View) { // 센터 옵셋 패턴 등록 표시 영역
                            Row1 = VISION_.Data[inumber].CenterOffsetPattern.Row1;
                            Row2 = VISION_.Data[inumber].CenterOffsetPattern.Row2;
                            Col1 = VISION_.Data[inumber].CenterOffsetPattern.Col1;
                            Col2 = VISION_.Data[inumber].CenterOffsetPattern.Col2;
                            HObject AreaRegion = null;
                            HOperatorSet.GenEmptyObj(out AreaRegion);
                            HOperatorSet.GenRectangle1(out AreaRegion, Row1, Col1, Row2, Col2);
                            HOperatorSet.SetColor(WindowsID, "blue");
                            HOperatorSet.DispObj(AreaRegion, WindowsID);
                            AreaRegion.Dispose();
                        }
                        if (VISION_.Data[inumber].CenterOffsetSearch.View) { // 센터 옵셋 찾기 영역
                            Row1 = VISION_.Data[inumber].CenterOffsetSearch.Row1;
                            Row2 = VISION_.Data[inumber].CenterOffsetSearch.Row2;
                            Col1 = VISION_.Data[inumber].CenterOffsetSearch.Col1;
                            Col2 = VISION_.Data[inumber].CenterOffsetSearch.Col2;
                            HObject AreaRegion = null;
                            HOperatorSet.GenEmptyObj(out AreaRegion);
                            HOperatorSet.GenRectangle1(out AreaRegion, Row1, Col1, Row2, Col2);
                            HOperatorSet.SetColor(WindowsID, "blue");
                            HOperatorSet.DispObj(AreaRegion, WindowsID);
                            AreaRegion.Dispose();
                        }
                        if (VISION_.Data[inumber].DrawCenter == 1) { //센터을 그리면 표시 
                            HTuple RadtoDeg;
                            HOperatorSet.TupleDeg(0, out RadtoDeg);
                            HOperatorSet.SetColor(WindowsID, "red");
                            if (inumber == (int)eCAM.PreAlign) {
                                HOperatorSet.DispCross(WindowsID, Height / 2, Width / 2, Width, RadtoDeg);
                                HOperatorSet.SetColor(WindowsID, "green");
                                if (0 != CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX]) {
                                    HOperatorSet.DispLine(WindowsID, 0, (Width / 2) + CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX], Height, (Width / 2) + CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX]);
                                }
                                HOperatorSet.DispLine(WindowsID, 0, (Width / 2) + (CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX] - CDbl.Is[CDbl.PreAlignCamProductHalfPixelX]), Height, (Width / 2) + (CMC.Is[CMC.PreAlignCamCenterLineWidthOffsetX] - CDbl.Is[CDbl.PreAlignCamProductHalfPixelX]));
                            }
                            else {
                                HOperatorSet.DispCross(WindowsID, Height / 2, Width / 2, Height / 2, RadtoDeg);
                                
                                #region "격자 표시"
                                double PixcelX = (double)Width / (VISION_.Data[inumber].FovX == 0 ? 1 : VISION_.Data[inumber].FovX);
                                double PixcelY = (double)Height / (VISION_.Data[inumber].FovY == 0 ? 1 : VISION_.Data[inumber].FovY);
                                double Range = Height / 2;
                                double CenterRow = (Height / 2);
                                double CenterCol = (Width / 2);
                                HObject GridRegion, LineRegion = null;
                                HObject ExpTmpOutVar_0 = null; ;
                                double DisplayGap = 0.1;
                                double DisplayHGap = 0.5;
                                double DisplayPitch;
                                double YmovePoint = 0;
                                double YLinePoint = 0;
                                double XmovePoint = 0;
                                double XLinePoint = 0;
                                bool LineMax = true;
                                HOperatorSet.GenEmptyObj(out LineRegion);
                                HOperatorSet.GenEmptyObj(out GridRegion);

                                if (inumber == (int)eCAM.MappingLow) {
                                    // 저배율일 때 1mm 간격으로 눈금 표시
                                    DisplayGap = 0.5;
                                    DisplayHGap = 2.5;
                                } 
                                while (LineMax) {
                                    YmovePoint += DisplayGap;
                                    YLinePoint = PixcelY * YmovePoint;
                                    DisplayPitch = 10;
                                    if (YmovePoint == DisplayHGap) DisplayPitch = 20;

                                    // 파란 눈금 폭 줄이는 비율
                                    if (inumber == (int)eCAM.MappingLow) DisplayPitch *= 0.5; 

                                    // 세로 방향 
                                    Row1 = CenterRow - YLinePoint;
                                    Row2 = CenterRow - YLinePoint;
                                    Col1 = CenterCol - DisplayPitch;
                                    Col2 = CenterCol + DisplayPitch;
                                    HOperatorSet.GenRegionLine(out LineRegion, Row1, Col1, Row2, Col2);
                                    HOperatorSet.ConcatObj(GridRegion, LineRegion, out ExpTmpOutVar_0);
                                    GridRegion.Dispose();
                                    GridRegion = ExpTmpOutVar_0;
                                    Row1 = CenterRow + YLinePoint;
                                    Row2 = CenterRow + YLinePoint;
                                    Col1 = CenterCol - DisplayPitch;
                                    Col2 = CenterCol + DisplayPitch;
                                    HOperatorSet.GenRegionLine(out LineRegion, Row1, Col1, Row2, Col2);
                                    HOperatorSet.ConcatObj(GridRegion, LineRegion, out ExpTmpOutVar_0);
                                    GridRegion.Dispose();
                                    GridRegion = ExpTmpOutVar_0;

                                    XmovePoint += DisplayGap;
                                    XLinePoint = PixcelX * XmovePoint;

                                    // 가로 방향 
                                    Row1 = CenterRow - DisplayPitch;
                                    Row2 = CenterRow + DisplayPitch;
                                    Col1 = CenterCol - XLinePoint;
                                    Col2 = CenterCol - XLinePoint;
                                    HOperatorSet.GenRegionLine(out LineRegion, Row1, Col1, Row2, Col2);
                                    HOperatorSet.ConcatObj(GridRegion, LineRegion, out ExpTmpOutVar_0);
                                    GridRegion.Dispose();
                                    GridRegion = ExpTmpOutVar_0;
                                    Row1 = CenterRow - DisplayPitch;
                                    Row2 = CenterRow + DisplayPitch;
                                    Col1 = CenterCol + XLinePoint;
                                    Col2 = CenterCol + XLinePoint;
                                    HOperatorSet.GenRegionLine(out LineRegion, Row1, Col1, Row2, Col2);
                                    HOperatorSet.ConcatObj(GridRegion, LineRegion, out ExpTmpOutVar_0);
                                    GridRegion.Dispose();
                                    GridRegion = ExpTmpOutVar_0;
                                    double limitMm = inumber == (int)eCAM.MappingLow ? 7.0 : 0.7; // 종료 limit
                                    if (YmovePoint > limitMm || XmovePoint > limitMm) LineMax = false;
                                }
                                HOperatorSet.SetColor(WindowsID, "blue");
                                HOperatorSet.SetDraw(WindowsID, "margin");
                                HOperatorSet.DispObj(GridRegion, WindowsID);
                                LineRegion.Dispose();
                                GridRegion.Dispose();
                                ExpTmpOutVar_0.Dispose();
                                #endregion "격자 표시"
                            }
                        }
                        if (VISION_.BtSize[(int)DisplayButton.Chuck_D].Number == 1) { //척 맵 표시 
                            const int ChuckSzie = 400;
                            Row1 = (Height / 2) - ChuckSzie;
                            Row2 = (Height / 2) + ChuckSzie;
                            Col1 = (Width / 2) - ChuckSzie;
                            Col2 = (Width / 2) + ChuckSzie;
                            HObject AreaRegion = null;
                            HOperatorSet.GenEmptyObj(out AreaRegion);
                            HOperatorSet.GenRectangle1(out AreaRegion, Row1, Col1, Row2, Col2);
                            HOperatorSet.SetColor(WindowsID, "yellow");
                            HOperatorSet.DispObj(AreaRegion, WindowsID);
                            AreaRegion.Dispose();
                        }
                        if (VISION_.BtSize[(int)DisplayButton.HairLine_D].Number == 1) { //헤어라인 표시  
                            if (inumber != (int)eCAM.PreAlign) {
                                double PixcelX = (double)Width / (VISION_.Data[inumber].FovX == 0 ? 1 : VISION_.Data[inumber].FovX);
                                double PixcelY = (double)Height / (VISION_.Data[inumber].FovY == 0 ? 1 : VISION_.Data[inumber].FovY);
                                Row1 = (Height / 2);
                                Row2 = (Height / 2);
                                Col1 = (Width / 7);
                                Col2 = Width - (Width / 7);
                                HObject AreaRegionC = null;
                                HOperatorSet.GenEmptyObj(out AreaRegionC);
                                HOperatorSet.GenRegionLine(out AreaRegionC, Row1, Col1, Row2, Col2);
                                HOperatorSet.SetColor(WindowsID, "red");
                                HOperatorSet.DispObj(AreaRegionC, WindowsID);

                                Row1 = (Height / 2) - ((VISION_.Data[inumber].Hairline / 2) * PixcelY);  //22.1206 hk.park 확인 필요~
                                Row2 = (Height / 2) - ((VISION_.Data[inumber].Hairline / 2) * PixcelY);
                                Col1 = (Width / 7);
                                Col2 = Width - (Width / 7);
                                HObject AreaRegionT = null;
                                HOperatorSet.GenEmptyObj(out AreaRegionT);
                                HOperatorSet.SetLineStyle(WindowsID, (new HTuple(10)).TupleConcat(20));//라인 스타일 점선 
                                HOperatorSet.GenRegionLine(out AreaRegionT, Row1, Col1, Row2, Col2);
                                HOperatorSet.SetColor(WindowsID, "red");
                                HOperatorSet.DispObj(AreaRegionT, WindowsID);

                                Row1 = (Height / 2) + ((VISION_.Data[inumber].Hairline / 2) * PixcelY);
                                Row2 = (Height / 2) + ((VISION_.Data[inumber].Hairline / 2) * PixcelY);
                                Col1 = (Width / 7);
                                Col2 = Width - (Width / 7);
                                HObject AreaRegionB = null;
                                HOperatorSet.GenEmptyObj(out AreaRegionB);
                                HOperatorSet.GenRegionLine(out AreaRegionB, Row1, Col1, Row2, Col2);
                                HOperatorSet.SetColor(WindowsID, "red");
                                HOperatorSet.DispObj(AreaRegionB, WindowsID);
                                HOperatorSet.SetLineStyle(WindowsID, new HTuple()); //라인 스타일 초기화  

                                AreaRegionC.Dispose();
                                AreaRegionT.Dispose();
                                AreaRegionB.Dispose();
                            }
                        }
                        #endregion 조건에 따른 영역 그리기 
                    }
                    HOperatorSet.SetColor(WindowsID, "red");
                    HOperatorSet.SetTposition(WindowsID, 10, 10);
                    HOperatorSet.WriteString(WindowsID, Camera.ToString());

                    HOperatorSet.SetSystem("flush_graphic", "true");
                    HOperatorSet.DispCircle(WindowsID, -1, -1, 0);
                    OrginImage.Dispose();
                    VISION_.Data[inumber].GetDispCheck = false;
                }
                catch (HalconException HDevExpDefaultException) {
                    int Errnumber = HDevExpDefaultException.GetErrorCode();
                    if (OrginImage != null) OrginImage.Dispose();
                    System.Diagnostics.Trace.WriteLine("modHALCON", "Set_Disp_Image" + Errnumber);
                }
                catch (Exception ex) { LogWR_.DebugPrint("Halcon -> " + ex.ToString(), true); }
            }
        } // 이미지 디스플레이

        static public void Set_Pattern(int mode, string Filename, int ch, int Option = 0)
        { //모델 등록 명령 - Option 센터옵셋 얼라인 마크 추가로 인하여 맵핑 카메라1개에서 roi 크기가 따로라 추가함 25.0522 HK.PARK
            int icamera = VISION_.SelectCamera;
            VISION_.Data[icamera].FileName = Filename;
            C.Cam.Grab_Live(false);
            C.Cam.Get_image(icamera);

            if(CMC.Is[CMC.UseAI] == (int)eUSE.Use && icamera == (int)eCAM.Mapping) {
                AIEngine.SaveInputImage(icamera, ch);
            }

            if (mode == (int)eFindMode.NCC) Set_NccModel(icamera, Option);
            if ((mode == (int)eFindMode.ShapeALL) || (mode == (int)eFindMode.ShapeGray) || (mode == (int)eFindMode.ShapeLong) || (mode == (int)eFindMode.ShapeNew)) Set_ShapeModel(icamera, mode - 1, Option);
            C.Cam.Grab_Live_reserve(1000);
        } // 이미지 트레인 함수 (등록함수)

        static public void Set_MaskFilter_Threshold(HTuple DisplayWindowsID, int ThresholdMin, int ThresholdMax, int Closing, int Opening)
        {//이미지 필터링 
            HObject ModeThreshold, ModeClosing, ModeOpening;
            HObject ModeConnection, ModeSelect, Binimage;
            HObject RegionBorder, ModeRegion;
            HTuple hv_preMin = new HTuple(), hv_preMax = new HTuple();
            HTuple hv_preRange = new HTuple(), hv_Min = new HTuple();

            HTuple Width, Height;
            int iMin = ThresholdMin;
            int iMax = ThresholdMax;
            if (iMin > iMax) iMin = iMax;    //min max보다 클수 없다  
            if (Closing == 0) Closing = 1;
            if (Opening == 0) Opening = 1;

            Grab_MaskImage(DisplayWindowsID);
            HOperatorSet.MinMaxGray(CropImage, CropImage, 20, out hv_preMin, out hv_preMax, out hv_preRange);
            // HOperatorSet.Threshold(SerachImage, out ho_preRegion, hv_preMin, 255);

            HOperatorSet.GetImageSize(CropImage, out Width, out Height);
            HOperatorSet.Threshold(CropImage, out ModeThreshold, iMin, iMax);

            HOperatorSet.ClosingCircle(ModeThreshold, out ModeClosing, Closing);
            HOperatorSet.OpeningCircle(ModeClosing, out ModeOpening, Opening);
            HOperatorSet.Connection(ModeOpening, out ModeConnection);
            HOperatorSet.SelectShapeStd(ModeConnection, out ModeSelect, "max_area", 70);

            HOperatorSet.RegionToBin(ModeSelect, out Binimage, 200, 100, Width, Height);
            HOperatorSet.Boundary(ModeSelect, out RegionBorder, "inner");
            HOperatorSet.DilationRectangle1(RegionBorder, out ModeRegion, 10, 10);
            HOperatorSet.ReduceDomain(Binimage, ModeRegion, out CropImage);

            HOperatorSet.SetColor(DisplayWindowsID, "red");
            HOperatorSet.SetDraw(DisplayWindowsID, "fill");
            HOperatorSet.DispObj(CropImage, DisplayWindowsID);

            ModeThreshold.Dispose();
            ModeClosing.Dispose();
            ModeOpening.Dispose();
            ModeConnection.Dispose();
            ModeSelect.Dispose();
            Binimage.Dispose();
            RegionBorder.Dispose();
            ModeRegion.Dispose();
        }

        static public void Set_MaskPattern(int mode, string Filename)
        { //모델 등록 명령 
            MaskSaveMode = mode;
            int icamera = VISION_.SelectCamera;
            VISION_.Data[icamera].FileName = Filename;
            C.Cam.Grab_Live(false);
            C.Cam.Get_image(icamera);
        }

        static public void Set_MaskNccWrite(HObject image, int Cameranumber)
        {
            HTuple Width, Height;
            HTuple hv_Orgin_area, hv_Orgin_row, hv_Orgin_col;
            HTuple m_ModelID;
            HObject ho_Image_COPY_INP_TMP;
            try {
                ho_Image_COPY_INP_TMP = image.CopyObj(1, -1);
                HOperatorSet.AreaCenter(ho_Image_COPY_INP_TMP, out hv_Orgin_area, out hv_Orgin_row, out hv_Orgin_col);
                HOperatorSet.GetImageSize(ho_Image_COPY_INP_TMP, out Width, out Height);

                HOperatorSet.CreateNccModel(ho_Image_COPY_INP_TMP, "auto", (new HTuple(0)).TupleRad(), (new HTuple(10)).TupleRad(), "auto", "use_polarity", out m_ModelID);
                HOperatorSet.SetNccModelOrigin(m_ModelID, (Height / 2) - hv_Orgin_row, (Width / 2) - hv_Orgin_col);
                HOperatorSet.WriteNccModel(m_ModelID, VISION_.Data[Cameranumber].FileName + ".ncm");
                HOperatorSet.WriteImage(ho_Image_COPY_INP_TMP, "jpg", 0, VISION_.Data[Cameranumber].FileName + ".jpg");
                HOperatorSet.ClearNccModel(m_ModelID);
                ho_Image_COPY_INP_TMP.Dispose();
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("Halcon", "Set_MaskNccWrite <Train Fail> " + Errnumber); //20161014 pkh 추가
            }
        } // NCC 마스크 설정

        static public void Set_MaskShapeWrite(HObject ModelImage, int Cameranumber, int mode, HTuple WindowsID) {
            HObject SlectedXLD = null, ho_edges = null, ho_dumpImage = null, ho_saveImage = null, ho_ModelContours = null;
            HTuple EdgesCount = 0;
            HTuple hv_Length;
            HTuple m_ModelID;
            HTuple Width, Height;
            HTuple hv_Orgin_area, hv_Orgin_row, hv_Orgin_col;
            HObject ho_Image_COPY_INP_TMP;
            ho_Image_COPY_INP_TMP = ModelImage.CopyObj(1, -1);

            int inumber = Cameranumber;
            double dAngle = inumber == (int)eCAM.PreAlign ? CMC.Is[CMC.PreAlignTrainAngleSpec] : CMC.Is[CMC.TrainAngleSpec];
            double MinAngle = dAngle == 0 ? 5 : dAngle;
            double MaxAngle = MinAngle * 2;

            HOperatorSet.AreaCenter(ho_Image_COPY_INP_TMP, out hv_Orgin_area, out hv_Orgin_row, out hv_Orgin_col);
            HOperatorSet.GetImageSize(ho_Image_COPY_INP_TMP, out Width, out Height);

            if (mode == 0) { //전체 엣지를 찾는다 
                HOperatorSet.EdgesSubPix(ho_Image_COPY_INP_TMP, out SlectedXLD, "canny", 5, 20, 40);
                HOperatorSet.CountObj(SlectedXLD, out EdgesCount);
            }
            else if (mode == 1) {//가장긴 엣지를 찾는다 
                HOperatorSet.EdgesSubPix(ho_Image_COPY_INP_TMP, out ho_edges, "canny", 5, 20, 40);

                //여러개의 Edge가 추출된다면 그 중 가장 긴 Edge를 선택
                HOperatorSet.LengthXld(ho_edges, out hv_Length);
                try {
                    HOperatorSet.SelectShapeXld(ho_edges, out SlectedXLD, "contlength", "and", hv_Length.TupleMax()[0], hv_Length.TupleMax()[0]);
                    HOperatorSet.CountObj(SlectedXLD, out EdgesCount);
                }
                catch (Exception e) {
                    LogWR_.SaveLogException("", e);
                }
                if (ho_edges != null) ho_edges.Dispose();
            }
            if (EdgesCount > 0) {
                if (mode == 0 || mode == 1) {
                    HOperatorSet.CreateScaledShapeModelXld(SlectedXLD, "auto", (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), "auto", 0.9, 1.1, "auto", "auto",
                        "ignore_local_polarity", 5, out m_ModelID);
                }
                else {
                    HOperatorSet.CreateScaledShapeModel(SlectedXLD, "auto", (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), "auto", 0.9, 1.1, "auto", "auto",
                               "ignore_global_polarity", "auto", "auto", out m_ModelID);
                    HOperatorSet.GetShapeModelContours(out ho_ModelContours, m_ModelID, 1);
                }
                HOperatorSet.SetShapeModelOrigin(m_ModelID, hv_Orgin_row - (Height / 2), (Width / 2) - hv_Orgin_col);
                HOperatorSet.WriteShapeModel(m_ModelID, VISION_.Data[inumber].FileName + ".shm");
                HOperatorSet.ClearShapeModel(m_ModelID);
                HOperatorSet.SetDraw(WindowsID, "margin");
                HOperatorSet.SetColor(WindowsID, "green");
                HOperatorSet.DispObj(SlectedXLD, WindowsID);
                HOperatorSet.DumpWindowImage(out ho_dumpImage, WindowsID);
                HOperatorSet.CropDomain(ho_dumpImage, out ho_saveImage);
                HOperatorSet.WriteImage(ho_saveImage, "jpg", 0, VISION_.Data[inumber].FileName + ".jpg");
            }
            if (SlectedXLD != null) SlectedXLD.Dispose();
            ho_Image_COPY_INP_TMP.Dispose();
            if (ho_dumpImage != null) ho_dumpImage.Dispose();
            if (ho_saveImage != null) ho_saveImage.Dispose();
        }

        static public void Set_MaskSave(HTuple DisplayWindowsID) { //마스크한 이미지 저장 
            HObject ho_ImageReduced = null, Region_reversal, ho_RegionDifference = null;
            HTuple Width, Height, CountReturn;
            HTuple WindowsID;
            WindowsID = DisplayWindowsID;
            int icamera = VISION_.SelectCamera;
            int PatternMode = MaskSaveMode;

            // 211020 JWY 마스크 엣지 모드 설정
            if (icamera == 0) {
                PatternMode = 2;
            }
            HOperatorSet.CountObj(CropImage, out CountReturn);
            if (CountReturn > 0) {  // 획득한 이미지가 있을떄 
                HOperatorSet.GetImageSize(CropImage, out Width, out Height);
                HOperatorSet.GenRectangle1(out Region_reversal, 0, 0, Height, Width);

                HOperatorSet.Difference(Region_reversal, NOReginTemp, out ho_RegionDifference);
                HOperatorSet.ReduceDomain(CropImage, ho_RegionDifference, out ho_ImageReduced);
                switch (PatternMode) {
                    case 0: //NCC
                        Set_MaskNccWrite(ho_ImageReduced, icamera);
                        break;

                    case 1: //SHAPE 전체 엣지 
                        Set_MaskShapeWrite(ho_ImageReduced, icamera, 0, WindowsID);
                        break;

                    case 2: //SHAPE 긴 엣지
                        Set_MaskShapeWrite(ho_ImageReduced, icamera, 1, WindowsID);
                        break;
                }
                HOperatorSet.ClearWindow(WindowsID);
                HOperatorSet.GenEmptyObj(out CropImage);
                HOperatorSet.GenEmptyObj(out NOReginTemp);
                ho_ImageReduced.Dispose();
                Region_reversal.Dispose();
                ho_RegionDifference.Dispose();
            }
        }

        static public void Set_NccModel(int inumber, int option = 0)
        { //NCC 등록 - Option 센터옵셋 얼라인 마크 추가로 인하여 맵핑 카메라1개에서 roi 크기가 따로라 추가함 25.0522 HK.PARK
            if (VISION_.LicenseCheck == 0) return;
            HObject ModeRegion, ModelImage, OrginImage, SaveImage;
            HTuple m_ModelID, Row1, Row2, Col1, Col2;

            if (option == 0) {
                Row1 = VISION_.Data[inumber].Pattern.Row1;
                Row2 = VISION_.Data[inumber].Pattern.Row2;
                Col1 = VISION_.Data[inumber].Pattern.Col1;
                Col2 = VISION_.Data[inumber].Pattern.Col2;
            }
            else {
                Row1 = VISION_.Data[inumber].CenterOffsetPattern.Row1;
                Row2 = VISION_.Data[inumber].CenterOffsetPattern.Row2;
                Col1 = VISION_.Data[inumber].CenterOffsetPattern.Col1;
                Col2 = VISION_.Data[inumber].CenterOffsetPattern.Col2;
            }
            double dAngle = inumber == (int)eCAM.PreAlign ? CMC.Is[CMC.PreAlignTrainAngleSpec] : CMC.Is[CMC.TrainAngleSpec];
            double MinAngle = dAngle == 0 ? 5 : dAngle;
            double MaxAngle = MinAngle * 2;

            try {
                HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage); // 원본 이미지 

                //트레인
                HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); // 트레인 등록 이미지 영역 
                HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out ModelImage);
                HOperatorSet.CropDomain(ModelImage, out SaveImage);

                HOperatorSet.CreateNccModel(SaveImage, /*3*/"auto", (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), "auto", "use_polarity", out m_ModelID);
                HOperatorSet.WriteImage(SaveImage, "jpg", 0, VISION_.Data[inumber].FileName + ".jpg");
                HOperatorSet.WriteNccModel(m_ModelID, VISION_.Data[inumber].FileName + ".ncm");
                HOperatorSet.ClearNccModel(m_ModelID);

                ModeRegion.Dispose();
                ModelImage.Dispose();
                OrginImage.Dispose();
                SaveImage.Dispose();
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("Halcon", "Set_NccModel <Train Fail> " + Errnumber); //20161014 pkh 추가
            }
        }

        static public void Set_ShapeModel(int inumber, int mode, int option = 0)
        { //Shape 등록 - Option 센터옵셋 얼라인 마크 추가로 인하여 맵핑 카메라1개에서 roi 크기가 따로라 추가함 25.0522 HK.PARK
            if (VISION_.LicenseCheck == 0) return;
            HObject ModeImageClosing, ModeRegion = null, ModelImage = null, OrginImage, SlectedXLD = null, ho_regionOpening = null, ho_ConnectedRegions = null, ho_SelectedRegions = null, ho_RegionBorder = null, ho_ModelRegion2 = null,
                ho_ModelImage = null, ho_BinImage = null, ho_Region = null, ho_edges = null, ho_dumpImage = null, ho_saveImage = null, ho_ModelContours = null, ho_DispModelRegion = null, ho_ContoursAffinTrans = null,
                ho_RegionOpening = null, ho_RegionFillUp = null;
            HTuple WRow, WCol, Wwidth, WHeight, DownScaleX, DownScaleY, hv_Length, hv_LongestLineIndex;
            HTuple ImageWidth, ImageHeight, ho_ModelRegionArea, ho_RefRow, ho_RefColumn, ho_HomMat2D;
            HTuple m_ModelID, Row1, Row2, Col1, Col2;
            HTuple Modelrow = null, Modelcol = null;

            if (option == 0) {
                Row1 = VISION_.Data[inumber].Pattern.Row1;
                Row2 = VISION_.Data[inumber].Pattern.Row2;
                Col1 = VISION_.Data[inumber].Pattern.Col1;
                Col2 = VISION_.Data[inumber].Pattern.Col2;
            }
            else {
                Row1 = VISION_.Data[inumber].CenterOffsetPattern.Row1;
                Row2 = VISION_.Data[inumber].CenterOffsetPattern.Row2;
                Col1 = VISION_.Data[inumber].CenterOffsetPattern.Col1;
                Col2 = VISION_.Data[inumber].CenterOffsetPattern.Col2;
            }

            HTuple EdgesCount = 0;
            HTuple GrayEdgesCount = 0;
            double dAngle = inumber == (int)eCAM.PreAlign ? CMC.Is[CMC.PreAlignTrainAngleSpec] : CMC.Is[CMC.TrainAngleSpec];
            double MinAngle = dAngle == 0 ? 5 : dAngle;
            double MaxAngle = MinAngle * 2;

            try {
                HTuple WindowsID = VISION_.Data[inumber].WindowsHandle;
                HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage); // 원본 이미지 
                HOperatorSet.GetImageSize(OrginImage, out ImageWidth, out ImageHeight);
                if (mode == 0) {
                    HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 등록 영역 
                    HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out ModelImage);
                    HOperatorSet.EdgesSubPix(ModelImage, out SlectedXLD, "canny", 5, 20, 40); //5,5,20 //이미지에서 엣지 포인트를 추출한다
                    HOperatorSet.CountObj(SlectedXLD, out EdgesCount);
                } //전체 엣지를 찾는다
                else if (mode == 1) {
                    HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 등록 영역 
                    HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out ModelImage);
                    HOperatorSet.EdgesSubPix(ModelImage, out ho_edges, "canny", 5, 20, 40);  //5,5,20
                    HOperatorSet.CountObj(ho_edges, out EdgesCount);

                    HOperatorSet.LengthXld(ho_edges, out hv_Length); //여러개의 Edge가 추출된다면 그 중 가장 긴 Edge를 선택
                    hv_LongestLineIndex = (((hv_Length.TupleSortIndex())).TupleSelect((new HTuple(hv_Length.TupleLength())) - 1)) + 1;
                    HOperatorSet.SelectObj(ho_edges, out SlectedXLD, hv_LongestLineIndex);
                    HOperatorSet.CountObj(SlectedXLD, out EdgesCount);
                } // 가장긴 엣지를 찾는다 
                else if (mode == 2) {
                    HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 등록 영역 
                    HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out ModelImage);
                    if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && inumber == (int)eCAM.Mapping) {
                        HOperatorSet.Threshold(ModelImage, out ho_Region, 250, 255); //235 / 255
                    }
                    else {
                        HOperatorSet.GrayClosingRect(ModelImage, out ModeImageClosing, 7, 7);
                        HOperatorSet.Threshold(ModeImageClosing, out ho_Region, 250, 255); //235 / 255
                    } 
                    HOperatorSet.SetSystem("store_empty_region", "false"); //리젼이 없으면  www0이 반환 되도록 설정
                    HOperatorSet.CountObj(ho_Region, out EdgesCount);
                    
                    if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && inumber == (int)eCAM.Mapping) { }
                    else {
                        if (EdgesCount > 0) {
                            HOperatorSet.OpeningRectangle1(ho_Region, out ho_regionOpening, 10, 10); //7,7
                            HOperatorSet.Connection(ho_regionOpening, out ho_ConnectedRegions);
                            HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions, "max_area", 70);
                            HOperatorSet.CountObj(ho_SelectedRegions, out GrayEdgesCount);
                            HOperatorSet.Boundary(ho_SelectedRegions, out ho_RegionBorder, "inner");
                            HOperatorSet.DilationRectangle1(ho_RegionBorder, out ho_ModelRegion2, 10, 10);
                            HOperatorSet.RegionToBin(ho_SelectedRegions, out ho_BinImage, 200, 100, ImageWidth, ImageHeight);
                            HOperatorSet.ReduceDomain(ho_BinImage, ho_ModelRegion2, out ho_ModelImage);
                            HOperatorSet.CountObj(OrginImage, out EdgesCount);
                        }
                    }
                } // GRAY 영역에서 엣지를 추출
                else {
                    HOperatorSet.Threshold(OrginImage, out ho_Region, 200, 255); //220, 255
                    HOperatorSet.SetSystem("store_empty_region", "false"); //리젼이 없으면  www0이 반환 되도록 설정
                    HOperatorSet.CountObj(ho_Region, out EdgesCount);
                    if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && inumber == (int)eCAM.Mapping) { }
                    else {
                        if (GrayEdgesCount > 0) {
                            HOperatorSet.OpeningCircle(ho_Region, out ho_RegionOpening, 5.5);
                            HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                            HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(200)).TupleConcat(200), (new HTuple(300).TupleConcat(300)));
                            HOperatorSet.FillUp(ho_SelectedRegions, out ho_RegionFillUp);
                            HOperatorSet.RegionToBin(ho_RegionFillUp, out ho_BinImage, 255, 0, ImageWidth, ImageHeight);
                            HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 등록 영역 
                            HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out ModelImage);
                            HOperatorSet.CountObj(OrginImage, out EdgesCount);
                        }
                    }
                } //23.0110 HK.PARK 신규 등록

                if (EdgesCount > 0) {
                    if (mode == 0 || mode == 1) {
                        HOperatorSet.DispObj(SlectedXLD, WindowsID);
                        HOperatorSet.CreateScaledShapeModelXld(SlectedXLD, "auto", (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), "auto", 0.9, 1.1, "auto", "auto",
                                  "ignore_local_polarity", 5, out m_ModelID);
                    }
                    else if (mode == 2) { // 얼라인 카메라 
                        //HOperatorSet.ReduceDomain(ModelImage, ho_Region, out ho_ModelImage);
                        HOperatorSet.CreateScaledShapeModel(ModelImage, "auto", (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), "auto", 0.9, 1.1, "auto", "auto",
                                "ignore_global_polarity", "auto", "auto", out m_ModelID);
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, m_ModelID, 1);
                    }
                    else {
                        HOperatorSet.CreateShapeModel(ModelImage, 6, (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), "auto", "auto",
                            "use_polarity", "auto", 1, out m_ModelID);
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, m_ModelID, 1);
                    }
                    HOperatorSet.WriteShapeModel(m_ModelID, VISION_.Data[inumber].FileName + ".shm");
                    HOperatorSet.ClearShapeModel(m_ModelID);
                    HOperatorSet.SetDraw(WindowsID, "margin");
                    HOperatorSet.SetColor(WindowsID, "green");
                    if (mode == 0 || mode == 1) {
                        HOperatorSet.DispObj(SlectedXLD, WindowsID);
                    }
                    else if (mode == 2) {
                        HOperatorSet.GenRegionContourXld(ho_ModelContours, out ho_DispModelRegion, "filled");
                        HTuple refRow, refCol, area;
                        HOperatorSet.AreaCenter(ModeRegion, out area, out refRow, out refCol);

                        HTuple homMat2D;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, refRow, refCol, 0, out homMat2D);
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans, homMat2D);
                        HOperatorSet.DispObj(ho_ContoursAffinTrans, WindowsID);
                        //HOperatorSet.MoveRegion(ho_DispModelRegion, out ho_ContoursAffinTrans, ImageHeight/2, ImageWidth/2);
                        //HOperatorSet.DispObj(ho_ContoursAffinTrans, WindowsID);
                    }
                    else {
                        HOperatorSet.AreaCenter(ModeRegion, out ho_ModelRegionArea, out ho_RefRow, out ho_RefColumn);
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, ho_RefRow, ho_RefColumn, 0, out ho_HomMat2D);
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans, ho_HomMat2D);
                        HOperatorSet.DispObj(ho_ContoursAffinTrans, WindowsID);
                    }
                    HOperatorSet.DumpWindowImage(out ho_dumpImage, WindowsID);
                    HOperatorSet.GetWindowExtents(WindowsID, out WRow, out WCol, out Wwidth, out WHeight); //윈도우 정보 
                    DownScaleX = (double)Wwidth / ((double)ImageWidth == 0 ? 1 : (double)ImageWidth);
                    DownScaleY = (double)WHeight / ((double)ImageHeight == 0 ? 1 : (double)ImageHeight);
                    HOperatorSet.GenRectangle1(out ModeRegion, Row1 * DownScaleY, Col1 * DownScaleX, Row2 * DownScaleY, Col2 * DownScaleX); //윈도우 기준 패턴 등록 영역 
                    HOperatorSet.ReduceDomain(ho_dumpImage, ModeRegion, out ModelImage);
                    HOperatorSet.CropDomain(ModelImage, out ho_saveImage);
                    HOperatorSet.WriteImage(ho_saveImage, "jpg", 0, VISION_.Data[inumber].FileName + ".jpg");
                    if (m_ModelID != null) {
                        HOperatorSet.ClearShapeModel(m_ModelID);
                    }
                    ModeRegion.Dispose();
                    ho_saveImage.Dispose();
                    ho_dumpImage.Dispose();
                }
                //ModelImage.Dispose();
                OrginImage.Dispose();
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("modHALCON", "Set_ShapeModel" + Errnumber); //20161014 pkh 추가
            }
        }

        static public bool Get_Find(int nTh, int mode, int iCam, int ch, ref dxyt ResultPitch, bool bImageSave, int option = 0) {
            //모델 찾기 명령  // mode NCC = 0 (패턴매칭), ShapeALL = 1 (엣지매칭), ShapeLong = 2(엣지매칭)   ch = 현재 채널번호 등록된 패턴이름 때문에 // option 센터옵셋 얼라인 마크 추가로 인하여 맵핑 카메라1개에서 roi 크기가 따로라 추가함 25.0522 HK.PARK
            int icamera = iCam;
            int Choffset = 1;
            C.Cam.Grab_Live(false);
            string fn = PATH_.VISION + sGroupName + "\\" + sJobName;
            VISION_.Data[icamera].FileName = fn + icamera.ToString() + ch.ToString();
            if (iCam == (int)eCAM.PreAlign && VISION_.PreAlignType == (int)ePreAlign.Second) {
                VISION_.Data[icamera].FileName += "_1";
            }
            #region >> 조명
            if ((int)eCAM.Mapping == icamera) {
                if (option == 0) {
                    if (InfoMappingCamLight == (int)eLightType.T) {
                        LightingController.SetLightValue(eCamLight.Mapping_C, (int)CMD.Is[CMD.MappingLightC + (ch * Choffset)]);
                    }
                    else {
                        LightingController.SetLight(eCamLight.Mapping_C, (int)CMD.Is[CMD.MappingLightC + (ch * Choffset)], false, 0);
                        LightingController.SetLight(eCamLight.Mapping_S, (int)CMD.Is[CMD.MappingLightS + (ch * Choffset)], false, 0);
                        LightingController.SetLight(eCamLight.MappingKerf1, 0, false, 0);
                        LightingController.SetLight(eCamLight.MappingCamKerf2, 0, false, 0);
                    }
                }
                else {
                    LightingController.SetLight(eCamLight.Mapping_C, (int)CMD.Is[CMD.CenterOffsetLightC + (ch * Choffset)], false, 0);
                    LightingController.SetLight(eCamLight.Mapping_S, (int)CMD.Is[CMD.CenterOffsetLightS + (ch * Choffset)], false, 0);
                    LightingController.SetLight(eCamLight.MappingKerf1, 0, false, 0);
                    LightingController.SetLight(eCamLight.MappingCamKerf2, 0, false, 0);
                }
            }
            if ((int)eCAM.MappingLow == icamera) {
                if (InfoMappingCamLight == (int)eLightType.T) {
                    LightingController.SetLightValue(eCamLight.MappingL_C, (int)CMD.Is[CMD.MappingLLightC + (ch * Choffset)]);
                }
                else {
                    LightingController.SetLight(eCamLight.MappingL_C, (int)CMD.Is[CMD.MappingLLightC + (ch * Choffset)], false, 0);
                    LightingController.SetLight(eCamLight.MappingL_S, (int)CMD.Is[CMD.MappingLLightS + (ch * Choffset)], false, 0);
                }
            }
            if ((int)eCAM.Spindle1 == icamera) {
                LightingController.SetLight(eCamLight.Spindle1_C, (int)CMD.Is[CMD.Sp1LightC + (ch * Choffset)], false, 0);
                LightingController.SetLight(eCamLight.Spindle1_S, (int)CMD.Is[CMD.Sp1LightS + (ch * Choffset)], false, 0);
            }
            if ((int)eCAM.Spindle2 == icamera) {
                LightingController.SetLight(eCamLight.Spindle2_C, (int)CMD.Is[CMD.Sp2LightC + (ch * Choffset)], false, 0);
                LightingController.SetLight(eCamLight.Spindle2_S, (int)CMD.Is[CMD.Sp2LightS + (ch * Choffset)], false, 0);
            }
            if ((int)eCAM.PreAlign == icamera) { //프리얼라인 값은 채널이 고정 
                CBit.Is[CBit.FreeAlignLive] = false;
                //mode = (int)eFindMode.ShapeALL;
                ch = 0;
                LightingController.SetLight(eCamLight.PreAlign1, (int)CMC.Is[CMC.PreAlignLightC]/*CMD.Is[CMD.PreAlignLightC + (ch * Choffset)]*/, false, 0);
                LightingController.SetLight(eCamLight.PreAlign2, (int)CMC.Is[CMC.PreAlignLightS]/*CMD.Is[CMD.PreAlignLightS + (ch * Choffset)]*/, false, 0);
            }
            #endregion << 조명

            RecipetoSetting_ChChange(ch); //매칭전에 필요파라미터 전달 
            UTIL_.DELAY((int)CMC.Is[CMC.GrapDelay]);
            if (mode == (int)eFindMode.NCC) Get_Find_Ncc(icamera, ch);
            if ((mode == (int)eFindMode.ShapeALL) || (mode == (int)eFindMode.ShapeGray) || (mode == (int)eFindMode.ShapeLong) || (mode == (int)eFindMode.ShapeNew)) Get_Find_Shape(icamera, mode, ch);
            if (mode == (int)eFindMode.EdageFind) {
                if (CMC.Is[CMC.EdageFindBlob] == (int)eUSE.Use) Get_Find_Edge_Threshold(icamera);
                else Get_Find_Edge(icamera);
            }
            ResultPitch.x = VISION_.Data[icamera].GetX;
            ResultPitch.y = VISION_.Data[icamera].GetY;
            ResultPitch.t = VISION_.Data[icamera].GetAngle;

            if (VISION_.Data[icamera].GetFind == 1) { //매칭 성공 
                AddPatternResult(VISION_.Data[icamera].GetX.ToString("0.000"), VISION_.Data[icamera].GetY.ToString("0.000"), VISION_.Data[icamera].GetAngle.ToString("0.00"), VISION_.Data[icamera].GetScore.ToString("00"), "OK");
                string smsg = "X=" + VISION_.Data[icamera].GetX.ToString("0.000") +
                              " Y=" + VISION_.Data[icamera].GetY.ToString("0.000") +
                              " Sc=" + VISION_.Data[icamera].GetScore.ToString("0");
                F.Operator.ADD_TRACEVisionMessage(smsg);
                C.Cam.FindimageDisplay();
                if ((int)eCAM.PreAlign == icamera) C.Cam.Grab_Live_reserve(3000);
                else {
                    if (bMF) { //수동 작엄중 
                        if (CBit.Is[CBit.ManaulVisionAlign] || CBit.Is[CBit.Manual1DRunning]) C.Cam.Grab_Live_reserve(2000);
                        else C.Cam.Grab_Live_reserve(1000, true);
                    }
                    else if (CBit.Is[CBit.Stage1MappingRun] || CBit.Is[CBit.Stage2MappingRun]) C.Cam.Grab_Live_reserve(2000); //자동 작업시
                    else C.Cam.Grab_Live_reserve(1000, true); // 수동 테스트

                    if (CMC.Is[CMC.UseSecussImageSave] == (int)eUSE.Use && bImageSave)
                    { //나중에 auto run 때문 저장으로 변경!
                        try {
                            if (VISION_.GrabImage[icamera] != null) {
                                if ((int)eCAM.PreAlign != icamera) {
                                    string sT = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
                                    string sPahtFn = LogWR_.GetDirNameDate(PATH_.LogSecussImage) + sT + "_OK IMAGE_" + mode.ToString() + "_" + sGroupName + "_" + sJobName + ".jpg";
                                    HOperatorSet.WriteImage(VISION_.GrabImage[icamera], "jpg", 0, sPahtFn);
                                }
                            }
                        }
                        catch (Exception EX) {
                            string ss = "";
                            if (nTh < 0) { }
                            else ss = ThreadName[nTh] + "_";
                            LogWR_.SaveLogException(ss + "SECUSS IMAGE SAVE FAIL", EX);
                        }
                    } // FIND 이미지 저장
                }
                return true;
            } //FIND SECUSS!
            else {
                if (CMC.Is[CMC.UseFailImageSave] == (int)eUSE.Use && bImageSave)
                { //나중에 auto run 때문 저장으로 변경!
                    try {
                        if (VISION_.GrabImage[icamera] != null) {
                            if ((int)eCAM.PreAlign != icamera) {
                                string sT = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
                                string sPahtFn = LogWR_.GetDirNameDate(PATH_.LogFailImage) + sT + "_NG IMAGE_" + mode.ToString() + "_" + sGroupName + "_" + sJobName + ".jpg";
                                HOperatorSet.WriteImage(VISION_.GrabImage[icamera], "jpg", 0, sPahtFn);
                            }
                        }
                    }
                    catch (Exception EX) {
                        LogWR_.SaveLogException("FAIL IMAGE SAVE FAIL", EX);
                    }
                }
            } //FIND FAIL!

            if ((int)eCAM.PreAlign == icamera) C.Cam.Grab_Live_reserve(3000);
            else {
                if ((eMCStatus == eMachineStatus.AUTO) && (bMF)) C.Cam.Grab_Live_reserve(2000);
                else C.Cam.Grab_Live_reserve(1500);
            }
            if (VISION_.Data[VISION_.SelectCamera].GetFind == -1) { //파일없음 
                AddPatternResult(VISION_.Data[icamera].GetX.ToString("0.000"), VISION_.Data[icamera].GetY.ToString("0.000"), VISION_.Data[icamera].GetAngle.ToString("0.00"), VISION_.Data[icamera].GetScore.ToString("00"), "No File");
                return false;
            }
            if (VISION_.Data[VISION_.SelectCamera].GetFind == 0) { //매칭 실패 
                AddPatternResult(VISION_.Data[icamera].GetX.ToString("0.000"), VISION_.Data[icamera].GetY.ToString("0.000"), VISION_.Data[icamera].GetAngle.ToString("0.00"), VISION_.Data[icamera].GetScore.ToString("00"), "Fail");
                return false;
            }
            return false;
        } // matching

        static public void Get_Find_Ncc(int inumber, int ch, int option = 0) { 
            // NCC 찾기 - Option 센터옵셋 얼라인 마크 추가로 인하여 맵핑 카메라1개에서 roi 크기가 따로라 추가함 25.0522 HK.PARK
            if (VISION_.LicenseCheck == 0) return;
            HTuple col_p = 50;
            HTuple row_p = 50;
            string Dsiplaymsg;
            double dAngle = inumber == (int)eCAM.PreAlign ? CMC.Is[CMC.PreAlignTrainAngleSpec] : CMC.Is[CMC.TrainAngleSpec];
            double MinAngle = dAngle == 0 ? 5 : dAngle;
            double MaxAngle = MinAngle * 2;
            int numMatches;

            IniTrainData(inumber);
            C.Cam.Grab_Live(false);
            C.Cam.Get_image(inumber);

            //AI 엔진 사용 유무에 따라
            if(CMC.Is[CMC.UseAI] == (int)eUSE.Use && inumber == (int)eCAM.Mapping) {
                AIEngine.SaveInputImage(inumber, ch);
            }

            HTuple WindowsID = VISION_.Data[inumber].WindowsHandle;
            string strfilepath = VISION_.Data[inumber].FileName + ".ncm";   //   화일 경로 
            FileInfo isfile = new FileInfo(strfilepath);
            if (isfile.Exists == false) { // 화일이 없다 
#if _HALCON_12
                if (WindowsID != 0) {
#else
                if (WindowsID != null) {
#endif
                    HOperatorSet.SetColor(WindowsID, "red");
                    Dsiplaymsg = "Not Image Train ! ";
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                }
                VISION_.Data[inumber].GetFind = -1;
                return;
            }

            // 저배율 사용 확인
            if (InfoMappingLens == (int)eSelectLens.LowScale) numMatches = 0; // 찾을 갯수 설정(0: 해당스코어 이상 모든 마크 찾아짐, 1~n: 갯수 이하로 찾아짐)
            else numMatches = 1;    // 그 외엔 1개만 찾도록

            try {
                HTuple m_ModelID;
                HObject ModeRegion, SerachImage, OrginImage, FindModelRegion = null, FindModelCross = null, ho_Imagepart;
                HTuple FindRow_Y, FindCol_X, Find_Angle, Find_Score, Findtime_Start, Findtime_End;
                HTuple hv_Area, hv_ModRow, hv_ModCol, hv_HomMat2D;
                HTuple ImageWidth, ImageHeight, MinScore, Row1, Row2, Col1, Col2;
                if (option == 0) {
                    MinScore = (double)VISION_.Data[inumber].Score / 100;
                    Row1 = VISION_.Data[inumber].Search.Row1;
                    Row2 = VISION_.Data[inumber].Search.Row2;
                    Col1 = VISION_.Data[inumber].Search.Col1;
                    Col2 = VISION_.Data[inumber].Search.Col2;
                }
                else {
                    MinScore = (double)VISION_.Data[inumber].CenterOffsetScroe / 100;
                    Row1 = VISION_.Data[inumber].CenterOffsetSearch.Row1;
                    Row2 = VISION_.Data[inumber].CenterOffsetSearch.Row2;
                    Col1 = VISION_.Data[inumber].CenterOffsetSearch.Col1;
                    Col2 = VISION_.Data[inumber].CenterOffsetSearch.Col2;
                }
                HOperatorSet.CountSeconds(out Findtime_Start);
                if (inumber == (int)eCAM.PreAlign)
                { // 이미지가 커서 조건을 변경해야함
                    Col2 = VISION_.Data[inumber].Search.Col2; /// 2;
                }
                HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage);     // IMAGE GRAB
                HOperatorSet.GetImageSize(OrginImage, out ImageWidth, out ImageHeight); // GRAB IMAGE SIZE
                HOperatorSet.ReadNccModel(strfilepath, out m_ModelID);                  // TRAIN IMAGE 가져오기
#if _HALCON_12
                if (WindowsID != 0) {
#else
                if (WindowsID != null) {
#endif
                    HOperatorSet.SetPart(WindowsID, 0, 0, ImageHeight, ImageWidth);
                    HOperatorSet.SetDraw(WindowsID, "margin");
                    if (eCAM.PreAlign == (eCAM)inumber) {
                        //HOperatorSet.MirrorImage(OrginImage, out OrginImage, "row"); // 이미지 상하반전 251107
                    }
                    HOperatorSet.DispObj(OrginImage, WindowsID);
                }
                HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); // SEARCH ROI (패턴 찾는 영역)
                HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out SerachImage);
                HOperatorSet.AreaCenter(ModeRegion, out hv_Area, out hv_ModRow, out hv_ModCol);
                HOperatorSet.CropDomain(SerachImage, out ho_Imagepart);

                HOperatorSet.FindNccModel(ho_Imagepart, m_ModelID, (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), MinScore,
                    numMatches, 0.5, "true", 0, out FindRow_Y, out FindCol_X, out Find_Angle, out Find_Score);
                FindRow_Y += Row1;
                FindCol_X += Col1;

                HOperatorSet.SetSystem("clip_region", "false");

                if (InfoMappingLens == (int)eSelectLens.LowScale) {
                    if (inumber == (int)eCAM.MappingLow && FindRow_Y.Length != 0) {
                        //저배율 검사 함수 추가 
                        int selectOption = (int)CMD.Is[CMD.MappingLMarkInspectionMode];
                        int index = SelectMarkIndex(FindRow_Y, FindCol_X, Find_Score, selectOption); // 임시조치

                        //해당 인덱스 Row Col Angle Score 결과값에 입력
                        FindRow_Y = FindRow_Y[index];
                        FindCol_X = FindCol_X[index];
                        Find_Angle = Find_Angle[index];
                        Find_Score = Find_Score[index];
                    }
                }

                //결과 디스플레이
                if (Find_Score.TupleLength() != 0) { //모델 디스플레이 부분
                    HOperatorSet.GenCrossContourXld(out FindModelCross, FindRow_Y, FindCol_X, 55, Find_Angle);
                    HTuple RadtoDeg;
                    HOperatorSet.TupleDeg(Find_Angle, out RadtoDeg);
                    double Train_angle = RadtoDeg;
                    //if (prMACHINE[MC.TrainAngleSpec] < Math.Abs(Train_angle)) goto TrainAngleFail;

#if _HALCON_12
                    if (WindowsID != 0) {
#else
                    if (WindowsID != null) {
#endif
                        HOperatorSet.SetColor(WindowsID, "red");
                        HOperatorSet.DispObj(FindModelCross, WindowsID);
                    }

                    HObject MoRegion;
                    HTuple MoRow, MoCol, MoArea, MoRow1, MoRow2, MoCol1, MoCol2;
                    if (option == 0) {
                        MoRow1 = VISION_.Data[inumber].Pattern.Row1;
                        MoRow2 = VISION_.Data[inumber].Pattern.Row2;
                        MoCol1 = VISION_.Data[inumber].Pattern.Col1;
                        MoCol2 = VISION_.Data[inumber].Pattern.Col2;
                    }
                    else {
                        MoRow1 = VISION_.Data[inumber].Pattern.Row1;
                        MoRow2 = VISION_.Data[inumber].Pattern.Row2;
                        MoCol1 = VISION_.Data[inumber].Pattern.Col1;
                        MoCol2 = VISION_.Data[inumber].Pattern.Col2;
                    }
                    HOperatorSet.GenRectangle1(out MoRegion, MoRow1, MoCol1, MoRow2, MoCol2); //패턴 찾은 결과 영역 
                    HOperatorSet.AreaCenter(MoRegion, out MoArea, out MoRow, out MoCol);

                    HOperatorSet.VectorAngleToRigid(MoRow, MoCol, 0, FindRow_Y, FindCol_X, Find_Angle, out hv_HomMat2D);
                    HOperatorSet.AffineTransRegion(MoRegion, out FindModelRegion, hv_HomMat2D, "false");
                    HOperatorSet.GenCrossContourXld(out FindModelCross, FindRow_Y, FindCol_X, 60, Find_Angle);

                    //HOperatorSet.DispObj(FindModelRegion, WindowsID); //임시 디스플레이
                    //HOperatorSet.DispObj(FindModelCross, WindowsID); //임시 디스플레이

                    double HalfResultX = FindCol_X - hv_ModCol; // 이미지 중심 기준 오차값 픽셀 
                    double PixcelResolutionX = VISION_.Data[inumber].FovX / ImageWidth;
                    if (inumber == (int)eCAM.PreAlign) {
                        VISION_.Data[inumber].GetPxelX = FindCol_X;
                        VISION_.Data[inumber].PixelOffsetX = (int)VISION_.Data[inumber].GetPxelX - (int)CDbl.Is[CDbl.PreAlignCamProductStandardPX];
                        VISION_.Data[inumber].GetX = double.Parse(string.Format("{0:0.000}", (double)(FindCol_X * PixcelResolutionX)));
                        VISION_.Data[inumber].GetOffsetX = double.Parse(string.Format("{0:0.000}", (double)(VISION_.Data[inumber].PixelOffsetX * PixcelResolutionX)));
                    }
                    else {
                        VISION_.Data[inumber].GetPxelX = FindCol_X;
                        VISION_.Data[inumber].PixelOffsetX = (int)HalfResultX;
                        VISION_.Data[inumber].GetX = double.Parse(string.Format("{0:0.000}", (HalfResultX * PixcelResolutionX)));
                    }

                    double HalfResultY = 0;
                    double PixcelResolutionY = VISION_.Data[inumber].FovY / ImageHeight;
                    if (inumber == (int)eCAM.Spindle2) HalfResultY = FindRow_Y - hv_ModRow;
                    else HalfResultY = hv_ModRow - FindRow_Y; // 이미지 중심 기준 오차값 픽셀 
                    if (inumber == (int)eCAM.PreAlign) {
                        VISION_.Data[inumber].GetPxelY = FindRow_Y;
                        VISION_.Data[inumber].PixelOffsetY = (int)CDbl.Is[CDbl.PreAlignCamProductStandardPY] - (int)VISION_.Data[inumber].GetPxelY;
                        VISION_.Data[inumber].GetY = double.Parse(string.Format("{0:0.000}", (double)(FindRow_Y * PixcelResolutionY)));
                        VISION_.Data[inumber].GetOffsetY = double.Parse(string.Format("{0:0.000}", (double)(VISION_.Data[inumber].PixelOffsetY * PixcelResolutionY)));
                    }
                    else {
                        VISION_.Data[inumber].GetPxelY = FindRow_Y;
                        VISION_.Data[inumber].PixelOffsetY = (int)HalfResultY;
                        VISION_.Data[inumber].GetY = double.Parse(string.Format("{0:0.000}", (HalfResultY * PixcelResolutionY)));
                    }

                    VISION_.Data[inumber].GetAngle = double.Parse(string.Format("{0:0.000}", (RadtoDeg).ToString()));
                    VISION_.Data[inumber].GetScore = double.Parse(string.Format("{0:0}", (Find_Score * 100).ToString()));
                    VISION_.Data[inumber].GetFind = 1;

                    HObject ModelImage, SaveImage;
                    HOperatorSet.ReduceDomain(OrginImage, FindModelRegion, out ModelImage);
                    HOperatorSet.CropDomain(ModelImage, out SaveImage);
                    HOperatorSet.CopyImage(SaveImage, out VISION_.Data[inumber].GetFindImage);
#if _HALCON_12
                    if (WindowsID != 0) {
#else
                    if (WindowsID != null) {
#endif
                        HOperatorSet.SetColor(WindowsID, "red");
                        HOperatorSet.DispObj(FindModelCross, WindowsID);
                        //HOperatorSet.DispObj(FindModelRegion, WindowsID);
                    }
#if _HALCON_12
#else
                    Find_Angle.Dispose();
#endif
                    FindModelRegion.Dispose();
                    FindModelCross.Dispose();
                    ModelImage.Dispose();
                    ho_Imagepart.Dispose();
                    SaveImage.Dispose();
                    MoRegion.Dispose();
                }
                else { }

                if (option == 0) {
                    Row1 = VISION_.Data[inumber].Search.Row1;
                    Row2 = VISION_.Data[inumber].Search.Row2;
                    Col1 = VISION_.Data[inumber].Search.Col1;
                    Col2 = VISION_.Data[inumber].Search.Col2;
                }
                else {
                    Row1 = VISION_.Data[inumber].CenterOffsetSearch.Row1;
                    Row2 = VISION_.Data[inumber].CenterOffsetSearch.Row2;
                    Col1 = VISION_.Data[inumber].CenterOffsetSearch.Col1;
                    Col2 = VISION_.Data[inumber].CenterOffsetSearch.Col2;
                }
                HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 찾는 영역 
#if _HALCON_12
                if (WindowsID != 0) {
#else
                if (WindowsID != null) {
#endif
                    HOperatorSet.SetColor(WindowsID, "blue");
                    HOperatorSet.DispObj(ModeRegion, WindowsID);
                }
                HOperatorSet.ClearNccModel(m_ModelID);
                HOperatorSet.CountSeconds(out Findtime_End);
                VISION_.Data[inumber].GetTime = Findtime_Start - Findtime_End;
                ModeRegion.Dispose();
                SerachImage.Dispose();
                OrginImage.Dispose();
#if _HALCON_12
                if (WindowsID != 0) {
#else
                ImageWidth.Dispose();
                ImageHeight.Dispose();
                if (WindowsID != null) {
#endif
                    int row_sp = 40;
                    if (inumber == (int)eCAM.PreAlign) row_sp = 100;
                    HOperatorSet.SetColor(WindowsID, "red");
                    Dsiplaymsg = "X : " + VISION_.Data[inumber].GetX.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    row_p += row_sp;
                    Dsiplaymsg = "Y : " + VISION_.Data[inumber].GetY.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    row_p += row_sp;
                    Dsiplaymsg = "Angle : " + VISION_.Data[inumber].GetAngle.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    row_p += row_sp;
                    Dsiplaymsg = "Score : " + VISION_.Data[inumber].GetScore.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    row_p += row_sp;
                    Dsiplaymsg = "Time : " + VISION_.Data[inumber].GetTime.ToString("0.00");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                }
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("modHALCON", "Get_Find_Ncc" + Errnumber);
            }
        }

        static public void Get_Find_Shape(int inumber, int imode, int ch, int option = 0) { 
            //Shape 찾기 - Option 센터옵셋 얼라인 마크 추가로 인하여 맵핑 카메라1개에서 roi 크기가 따로라 추가함 25.0522 HK.PARK    
            if (VISION_.LicenseCheck == 0) return;
            HTuple m_ModelID = null;
            HTuple col_p = 50;
            HTuple row_p = 50;
            string Dsiplaymsg;
            double dAngle = inumber == (int)eCAM.PreAlign ? CMC.Is[CMC.PreAlignTrainAngleSpec] : CMC.Is[CMC.TrainAngleSpec];
            double MinAngle = dAngle == 0 ? 5 : dAngle;
            double MaxAngle = MinAngle * 2;
            int numMatches = 1;

            IniTrainData(inumber);
            C.Cam.Grab_Live(false);
            if (inumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함 
                UTIL_.DELAY(500);
                C.Cam.Get_image(inumber);
            }
            C.Cam.Get_image(inumber);

            //AI 엔진 사용 유무에 따라
            if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && inumber == (int)eCAM.Mapping) {
                AIEngine.SaveInputImage(inumber, ch);
            }

            HTuple WindowsID = VISION_.Data[inumber].WindowsHandle;
            HObject ModeRegion = null, SerachImage = null, OrginImage = null, FindModelRegion = null, FindModelCross = null, ModelContours = null;
            HTuple Row1, Col1, Row2, Col2;
            HTuple Find_ModelRow = new HTuple(), Find_ModelCol = new HTuple(), Find_ModelAngle = new HTuple(), Find_ModelScale = new HTuple(), Find_ModelScore = new HTuple();
            HTuple Findtime_Start, Findtime_End;
            HTuple hv_Area, hv_ModRow, hv_ModCol, hv_HomMat2D = new HTuple();
            HTuple ImageWidth, ImageHeight;
            HTuple hv_HomMat2DIdentity = new HTuple(), hv_HomMat2DRotate = new HTuple();

            string strfilepath = VISION_.Data[inumber].FileName + ".shm";   //   화일 경로 
            FileInfo isfile = new FileInfo(strfilepath);
            if (isfile.Exists == false) { // 화일이 없다 
#if _HALCON_12
                if (WindowsID != 0) {
#else
                if (WindowsID != null) {
#endif
                    HOperatorSet.SetColor(WindowsID, "red");
                    Dsiplaymsg = "No File ! ";
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                }
                VISION_.Data[inumber].GetFind = -1;
                return;
            }

            // 저배율 사용 확인
            if (InfoMappingLens == (int)eSelectLens.LowScale) numMatches = 0; // 찾을 갯수 설정(0: 해당스코어 이상 모든 마크 찾아짐, 1~n: 갯수 이하로 찾아짐)
            else numMatches = 1;    // 그 외엔 1개만 찾도록

            if (inumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함
                Row1 = VISION_.Data[inumber].Search.Row1;
                Row2 = VISION_.Data[inumber].Search.Row2;
                Col1 = VISION_.Data[inumber].Search.Col1;
                Col2 = VISION_.Data[inumber].Search.Col2 / 2;
                HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 찾는 영역 
                HOperatorSet.AreaCenter(ModeRegion, out hv_Area, out hv_ModRow, out hv_ModCol);
                HOperatorSet.SetDraw(WindowsID, "margin");
                HOperatorSet.DispObj(ModeRegion, WindowsID);
                //Row1 = VISION_.Data[inumber].Search.Row1;
                //Row2 = VISION_.Data[inumber].Search.Row2 / 2;
                //Col1 = VISION_.Data[inumber].Search.Col1;
                //Col2 = VISION_.Data[inumber].Search.Col2 / 2;
                //if (Row1 < Row2) HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 찾는 영역 
                //else HOperatorSet.GenRectangle1(out ModeRegion, Row2, Col1, Row1, Col2); //패턴 찾는 영역 
            }
            else {
                if (inumber == (int)eCAM.Mapping && option == 1) {
                    Row1 = VISION_.Data[inumber].CenterOffsetSearch.Row1;
                    Row2 = VISION_.Data[inumber].CenterOffsetSearch.Row2;
                    Col1 = VISION_.Data[inumber].CenterOffsetSearch.Col1;
                    Col2 = VISION_.Data[inumber].CenterOffsetSearch.Col2;
                }
                else {
                    Row1 = VISION_.Data[inumber].Search.Row1;
                    Row2 = VISION_.Data[inumber].Search.Row2;
                    Col1 = VISION_.Data[inumber].Search.Col1;
                    Col2 = VISION_.Data[inumber].Search.Col2;
                }
                HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 찾는 영역 
                HOperatorSet.AreaCenter(ModeRegion, out hv_Area, out hv_ModRow, out hv_ModCol);
            }
            try {
                HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage); // 원본 이미지 
                HOperatorSet.CountSeconds(out Findtime_Start);
                HOperatorSet.GetImageSize(OrginImage, out ImageWidth, out ImageHeight);
#if _HALCON_12
                if (WindowsID != 0) {
#else
                if (WindowsID != null) {
#endif
                    HOperatorSet.SetPart(WindowsID, 0, 0, ImageHeight, ImageWidth);
                    HOperatorSet.SetDraw(WindowsID, "margin");
                    HOperatorSet.DispObj(OrginImage, WindowsID);
                }

                HOperatorSet.ReadShapeModel(strfilepath, out m_ModelID);
                HTuple MinScore = (double)VISION_.Data[inumber].Score / 100;
                HOperatorSet.GetShapeModelContours(out ModelContours, m_ModelID, 1);

                if (inumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함 
                    HTuple hv_preMin = new HTuple(), hv_preMax = new HTuple();
                    HTuple hv_preRange = new HTuple(), hv_Min = new HTuple();
                    HTuple hv_Max = new HTuple(), hv_Range = new HTuple();
                    HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out SerachImage);
                    HOperatorSet.FindScaledShapeModel(SerachImage, m_ModelID, (new HTuple(-MinAngle)).TupleRad(), (new HTuple(MaxAngle)).TupleRad(), 0.9, 1.1, MinScore,
                    numMatches, 0.5, "interpolation", 0, 0.5, out Find_ModelRow, out Find_ModelCol, out Find_ModelAngle, out Find_ModelScale, out Find_ModelScore);
                }
                else { //이미지 필터링
                    if (imode == 1 || imode == 2) {
                        HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out SerachImage);
                        HOperatorSet.FindScaledShapeModel(SerachImage, m_ModelID, (new HTuple(-5)).TupleRad(), (new HTuple(10)).TupleRad(), 0.9, 1.1, MinScore, numMatches, 0.5,
                            "least_squares", 0, 0.9, out Find_ModelRow, out Find_ModelCol, out Find_ModelAngle, out Find_ModelScale, out Find_ModelScore);
                    }
                    else if (imode == 3) {
                        HTuple hv_preMin = new HTuple(), hv_preMax = new HTuple(), hv_preRange = new HTuple();
                        HTuple hv_Min = new HTuple(), hv_Max = new HTuple(), hv_Range = new HTuple();
                        HTuple hv_Equal = new HTuple(), vh_concat = new HTuple();
                        HObject ho_SelectedRegions = null, ho_ImageScaled = null, ho_ImageClosing = null, ho_ImageOpening = null, ho_ImageEmphasize = null;

                        if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && inumber == (int)eCAM.Mapping) {
                            HOperatorSet.TupleConcat("least_squares", "max_deformation 3", out vh_concat);
                            HOperatorSet.FindScaledShapeModel(OrginImage, m_ModelID, (new HTuple(-5)).TupleRad(), (new HTuple(10)).TupleRad(), 0.9, 1.1, MinScore, numMatches, 0,
                                vh_concat, 0, 0.5, out Find_ModelRow, out Find_ModelCol, out Find_ModelAngle, out Find_ModelScale, out Find_ModelScore); 
                        }
                        else {
                            HOperatorSet.MinMaxGray(OrginImage, OrginImage, 50, out hv_preMin, out hv_preMax, out hv_preRange);
                            //if (prMODEL[PR.MappingAlignMinThreshold] <= 0 || prMODEL[PR.MappingAlignMaxThreshold] <= 0 || prMODEL[PR.MappingAlignMinThreshold] >= 250 || prMODEL[PR.MappingAlignMaxThreshold] > 255){
                            if (hv_preMin < 100) hv_preMin = 100;
                            HOperatorSet.Threshold(OrginImage, out ho_SelectedRegions, hv_preMin - 100, 255);
                            //}
                            //else{
                            //    HOperatorSet.Threshold(OrginImage, out ho_SelectedRegions, prMODEL[PR.MappingAlignMinThreshold], prMODEL[PR.MappingAlignMaxThreshold]);
                            //}
                            HOperatorSet.MinMaxGray(ho_SelectedRegions, OrginImage, 5, out hv_Min, out hv_Max, out hv_Range);
                            HOperatorSet.TupleEqual(hv_Min, hv_Max, out hv_Equal);
                            if (hv_Equal)
                            {
                                HOperatorSet.MinMaxGray(ho_SelectedRegions, OrginImage, 0, out hv_Min, out hv_Max, out hv_Range);
                            }
                            Scale_image_range(OrginImage, out ho_ImageScaled, hv_Min, hv_Max);
                            HOperatorSet.GrayClosingRect(ho_ImageScaled, out ho_ImageClosing, 5, 5); //7,7
                            HOperatorSet.GrayOpeningRect(ho_ImageClosing, out ho_ImageOpening, 7, 7);
                            HOperatorSet.Emphasize(ho_ImageOpening, out ho_ImageEmphasize, 7, 7, 1); //10,10,1
                            HOperatorSet.ReduceDomain(ho_ImageEmphasize, ModeRegion, out SerachImage);
                            HOperatorSet.TupleConcat("least_squares", "max_deformation 3", out vh_concat);
                            HOperatorSet.FindScaledShapeModel(/*SerachImage*/ho_ImageEmphasize, m_ModelID, (new HTuple(-5)).TupleRad(), (new HTuple(10)).TupleRad(), 0.9, 1.1, MinScore, numMatches, 0,
                                vh_concat, 0, 0.5, out Find_ModelRow, out Find_ModelCol, out Find_ModelAngle, out Find_ModelScale, out Find_ModelScore);
                        } 
                    }
                    else {
                        HTuple vh_concat = new HTuple();
                        HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out SerachImage);
                        HOperatorSet.TupleConcat("least_squares", "max_deformation 3", out vh_concat);
                        HOperatorSet.FindShapeModel(SerachImage, m_ModelID, (new HTuple(-5)).TupleRad(), (new HTuple(10)).TupleRad(), MinScore, numMatches, 0.5, vh_concat, 0, 0.5,
                            out Find_ModelRow, out Find_ModelCol, out Find_ModelAngle, out Find_ModelScore);
                    }
                }

                if (InfoMappingLens == (int)eSelectLens.LowScale) {
                    if (inumber == (int)eCAM.MappingLow && Find_ModelRow.Length != 0) {
                        //저배율 검사 함수 추가 
                        int selectOption = (int)CMD.Is[CMD.MappingLMarkInspectionMode];
                        int index = SelectMarkIndex(Find_ModelRow, Find_ModelCol, Find_ModelScore, selectOption); // 임시조치

                        //해당 인덱스 Row Col Angle Score 결과값에 입력
                        Find_ModelRow = Find_ModelRow[index];
                        Find_ModelCol = Find_ModelCol[index];
                        Find_ModelAngle = Find_ModelAngle[index];
                        Find_ModelScore = Find_ModelScore[index];
                    }
                } //_LowCam

                int iCrossSize = 50;
                //결과 디스플레이
                if (Find_ModelScore.TupleLength() != 0) { //모델 디스플레이 부분
                    if (inumber == (int)eCAM.Mapping && option == 1) {
                        Row1 = VISION_.Data[inumber].CenterOffsetPattern.Row1;
                        Row2 = VISION_.Data[inumber].CenterOffsetPattern.Row2;
                        Col1 = VISION_.Data[inumber].CenterOffsetPattern.Col1;
                        Col2 = VISION_.Data[inumber].CenterOffsetPattern.Col2;
                    }
                    else {
                        Row1 = VISION_.Data[inumber].Pattern.Row1;
                        Row2 = VISION_.Data[inumber].Pattern.Row2;
                        Col1 = VISION_.Data[inumber].Pattern.Col1;
                        Col2 = VISION_.Data[inumber].Pattern.Col2;
                    }
                    HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 찾은 결과 영역 

                    HObject FindModelXld = null;
                    HOperatorSet.GenEmptyObj(out FindModelXld);
                    HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                    HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, Find_ModelAngle, 0, 0, out hv_HomMat2DRotate);
                    HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, Find_ModelRow, Find_ModelCol, out hv_HomMat2D);
                    HOperatorSet.AffineTransContourXld(ModelContours, out FindModelXld, hv_HomMat2D);
                    HOperatorSet.SetColor(WindowsID, "blue");
                    HOperatorSet.DispObj(FindModelXld, WindowsID);

                    if (inumber == (int)eCAM.PreAlign) {
                        double Height = ((VISION_.Data[inumber].Pattern.Row2 - VISION_.Data[inumber].Pattern.Row1) / 1);
                        double Width = (VISION_.Data[inumber].Pattern.Col2 - VISION_.Data[inumber].Pattern.Col1) / 2;
                        Height = 10;
                        Width = 10;
                        Row1 = Find_ModelRow - Height;
                        Row2 = Find_ModelRow + Height;
                        Col1 = Find_ModelCol - Width;
                        Col2 = Find_ModelCol + Width;

                        // HTuple hv_MeasureHandle = null;
                        // HTuple hv_ColumnEdgeFirst = null, hv_RowEdgeFirst = null, hv_PinWidth = null, hv_PinDistance = null;
                        HTuple hv_Phi = (new HTuple(90)).TupleRad();
                        // HObject ModeRegion1;
                        // double MeaWidth = (VISION_.Data[inumber].Pattern.Col2 - VISION_.Data[inumber].Pattern.Col1) / 8;

                        // HOperatorSet.GenRectangle2(out ModeRegion1, Find_ModelRow, Col1 + MeaWidth, hv_Phi, Height, MeaWidth / 2);
                        // HOperatorSet.GenMeasureRectangle2(Find_ModelRow, Col1 + MeaWidth, hv_Phi, Height, MeaWidth / 2, ImageWidth, ImageHeight, "nearest_neighbor", out hv_MeasureHandle);
                        // HOperatorSet.MeasurePos(OrginImage, hv_MeasureHandle, 1, 30, "all", "first", out hv_RowEdgeFirst, out hv_ColumnEdgeFirst, out hv_PinWidth, out hv_PinDistance);

#if _HALCON_12
                        if (WindowsID != 0) {
#else
                        if (WindowsID != null) {
#endif
                            HOperatorSet.SetColor(WindowsID, "blue");
                            // HOperatorSet.DispObj(ModeRegion1, WindowsID);
                            HOperatorSet.DispCross(WindowsID, Find_ModelRow, Find_ModelCol, 50, 0);
                        }
                        // HOperatorSet.CloseMeasure(hv_MeasureHandle);
                        // ModeRegion1.Dispose();
                        // if (hv_RowEdgeFirst.TupleLength() == 0){
                        //    VISION_.Data[inumber].GetFind = 0;
                        //    FindModelXld.Dispose();
                        //    SerachImage.Dispose();
                        //    OrginImage.Dispose();
                        //    HOperatorSet.ClearShapeModel(m_ModelID);
                        //    return;
                        // }
                        iCrossSize = 500;
                        // ind_ModelRow = hv_RowEdgeFirst + (ProductHeight / 2);
                    }
                    HOperatorSet.VectorAngleToRigid(hv_ModRow, hv_ModCol, 0, Find_ModelRow, Find_ModelCol, Find_ModelAngle, out hv_HomMat2D);
                    HOperatorSet.AffineTransRegion(ModeRegion, out FindModelRegion, hv_HomMat2D, "false");
                    HOperatorSet.GenCrossContourXld(out FindModelCross, Find_ModelRow, Find_ModelCol, iCrossSize, Find_ModelAngle);

                    double HalfResultX = 0;
                    if (inumber == (int)eCAM.PreAlign) HalfResultX = hv_ModCol - Find_ModelCol; // 이미지 중심 기준 오차값 픽셀 
                    else HalfResultX = Find_ModelCol - hv_ModCol; // 이미지 중심 기준 오차값 픽셀 
                    double PixceltommX = VISION_.Data[inumber].FovX / ImageWidth;
                    VISION_.Data[inumber].GetX = double.Parse(string.Format("{0:0.000}", (HalfResultX * PixceltommX))) /*Math.Floor(((HalfResultX * PixceltommX)/3)/.001)*.001*/ ;
                    VISION_.Data[inumber].GetPxelX = Find_ModelCol;

                    double HalfResultY = 0;
                    if (inumber == (int)eCAM.Spindle2) HalfResultY = Find_ModelRow - hv_ModRow;
                    else HalfResultY = hv_ModRow - Find_ModelRow; // 이미지 중심 기준 오차값 픽셀 
                    double PixceltommY = VISION_.Data[inumber].FovY / ImageHeight;
                    VISION_.Data[inumber].GetY = double.Parse(string.Format("{0:0.000}", (HalfResultY * PixceltommY))); // Math.Floor(((HalfResultY * PixceltommY) / 3) / .001) * .001;
                    VISION_.Data[inumber].GetPxelY = Find_ModelRow;

                    HTuple RadtoDeg;
                    HOperatorSet.TupleDeg(Find_ModelAngle, out RadtoDeg);  //?? {0.0520275372602608} -> {2.98095830347258} WHY??
                    VISION_.Data[inumber].GetAngle = double.Parse(string.Format("{0:0.000}", (RadtoDeg).ToString())); // Math.Floor(((double)(RadtoDeg) / 3) / .001) * .001;
                    VISION_.Data[inumber].GetScore = double.Parse(string.Format("{0:0}", (Find_ModelScore * 100).ToString()));  // Find_ModelScore * 100;
                    VISION_.Data[inumber].GetFind = 1;

                    HObject ModelImage, SaveImage;
                    HOperatorSet.ReduceDomain(OrginImage, FindModelRegion, out ModelImage);
                    HOperatorSet.CropDomain(ModelImage, out SaveImage);
                    HOperatorSet.CopyImage(SaveImage, out VISION_.Data[inumber].GetFindImage);

#if _HALCON_12
                    if (WindowsID != 0) {
#else
                    if (WindowsID != null) {
#endif
                        HOperatorSet.SetColor(WindowsID, "red");
                        HOperatorSet.DispObj(FindModelCross, WindowsID);
                        HOperatorSet.DispObj(FindModelXld, WindowsID);
                        HOperatorSet.SetColor(WindowsID, "green");
                        if (inumber != (int)eCAM.PreAlign) HOperatorSet.DispObj(FindModelRegion, WindowsID);
                    }
                    FindModelRegion.Dispose();
                    FindModelXld.Dispose();
                    FindModelCross.Dispose();
                    ModelImage.Dispose();
                    SaveImage.Dispose();
                }
                else {
                    VISION_.Data[inumber].GetFind = 0;
                }

                if (inumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함 
                    Row1 = VISION_.Data[inumber].Search.Row1;
                    Row2 = VISION_.Data[inumber].Search.Row2;
                    Col1 = VISION_.Data[inumber].Search.Col1;
                    Col2 = VISION_.Data[inumber].Search.Col2;
                }
                else {
                    //mapping cam 일 경우 기존 얼라인 마크 인지 아니면 센터 옵셋 마크 인지 확인 필요!!
                    if (inumber == (int)eCAM.Mapping && option == 1) {
                        Row1 = VISION_.Data[inumber].CenterOffsetSearch.Row1;
                        Row2 = VISION_.Data[inumber].CenterOffsetSearch.Row2;
                        Col1 = VISION_.Data[inumber].CenterOffsetSearch.Col1;
                        Col2 = VISION_.Data[inumber].CenterOffsetSearch.Col2;
                    }
                    else {
                        Row1 = VISION_.Data[inumber].Search.Row1;
                        Row2 = VISION_.Data[inumber].Search.Row2;
                        Col1 = VISION_.Data[inumber].Search.Col1;
                        Col2 = VISION_.Data[inumber].Search.Col2;
                    }
                }
                HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 찾는 영역 
#if _HALCON_12
                if (WindowsID != 0) {
#else
                if (WindowsID != null) {
#endif
                    HOperatorSet.SetColor(WindowsID, "blue");
                    HOperatorSet.DispObj(ModeRegion, WindowsID);
                }
                HOperatorSet.ClearShapeModel(m_ModelID);
                HOperatorSet.CountSeconds(out Findtime_End);
                VISION_.Data[inumber].GetTime = Findtime_Start - Findtime_End;

                ModeRegion.Dispose();
                //SerachImage.Dispose();
                OrginImage.Dispose();
                ModelContours.Dispose();

#if _HALCON_12
                if (WindowsID != 0) {
#else
                if (WindowsID != null) {
#endif
                    HOperatorSet.SetColor(WindowsID, "red");
                    Dsiplaymsg = "X : " + VISION_.Data[inumber].GetX.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Y : " + VISION_.Data[inumber].GetY.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Angle : " + VISION_.Data[inumber].GetAngle.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Score : " + VISION_.Data[inumber].GetScore.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Time : " + VISION_.Data[inumber].GetTime.ToString("0.00");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                }
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("modHALCON", "Get_Find_Shape" + Errnumber);
                if (m_ModelID != null) HOperatorSet.ClearShapeModel(m_ModelID);
                if (OrginImage != null) OrginImage.Dispose();
            }
        }

        static int SelectMarkIndex(HTuple rows, HTuple cols, HTuple scores, int option) {
            int selectIdx = 0; // 선택할 인덱스
            int count = rows.Length;
            int tolerance = 15; // 같은 열로 볼(?) 허용 오차
            double minCol = cols.TupleMin().D; // BottomLeft-> 최소 X 값
            double maxCol = cols.TupleMax().D; // BottomRight-> 최대 X 값

            switch (option) {
                case 0:
                    // Row 최대
                    selectIdx = rows.TupleFind(rows.TupleMax());
                    break;

                case 1:
                    double bestRow = double.MinValue;
                    for (int i = 0; i < count; i++) {
                        // 가장 왼쪽 열 그룹 추출
                        if (Math.Abs(cols[i].D - minCol) <= tolerance) {
                            if (rows[i].D > bestRow) {
                                // 현재 y 값 보다 크면 가장 큰 y값으로 설정 후 인덱스로 설정
                                bestRow = rows[i].D;
                                selectIdx = i;
                            }
                        }
                    }
                    break;

                case 2:
                    bestRow = double.MinValue;

                    for (int i = 0; i < count; i++) {
                        // 가장 오른쪽 열 그룹 추출
                        if (Math.Abs(cols[i].D - maxCol) <= tolerance) {
                            if (rows[i].D > bestRow) {
                                // 현재 y 값 보다 크면 가장 큰 y값으로 설정 후 인덱스로 설정
                                bestRow = rows[i].D;
                                selectIdx = i;
                            }
                        }
                    }
                    break;
                case 3:
                    // 가장 높은 Score 선택
                    selectIdx = scores.TupleFind(scores.TupleMax());
                    break;
            }

            return selectIdx;
        }

        static public void Get_Find_Edge_Threshold(int inumber) { // Edge 찾기
            if (VISION_.LicenseCheck == 0) return;
            #region Variables
            // Local iconic variables 
            HObject ho_Image, ho_Rectangle1, ho_ImageReduced;
            HObject ho_Region, ho_ConnectedRegions, ho_SelectedRegions;
            HObject ho_Rectangle, ho_ResultVerticalContour, ho_ResultHorizontalContour;
            HObject ho_Contour, ho_Cross, ho_CrossResult;
            HObject OrginImage;
            // Local control variables
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_WindowHandle = new HTuple();
            HTuple hv_RectangleRow1 = new HTuple(), hv_RectangleCol1 = new HTuple();
            HTuple hv_RectangleRow2 = new HTuple(), hv_RectangleCol2 = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_LineRow1 = new HTuple();
            HTuple hv_LineColumn1 = new HTuple(), hv_LineRow2 = new HTuple();
            HTuple hv_LineColumn2 = new HTuple(), hv_NumMeasures = new HTuple();
            HTuple hv_MeasureLength1 = new HTuple(), hv_MeasureLength2 = new HTuple();
            HTuple hv_MeasureDistance = new HTuple(), hv_MeasureThreshold = new HTuple();
            HTuple hv_MeasureScore = new HTuple(), hv_MeasureSelect = new HTuple();
            HTuple hv_Measuretransition = new HTuple(), hv_MetrologyHandle = new HTuple();
            HTuple hv_Index = new HTuple(), hv_Parameter = new HTuple();
            HTuple hv_MRow = new HTuple(), hv_MColumn = new HTuple();
            HTuple hv_RowBegin = new HTuple(), hv_ColBegin = new HTuple();
            HTuple hv_RowEnd = new HTuple(), hv_ColEnd = new HTuple();
            HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
            HTuple hv_RowBegin2 = new HTuple(), hv_ColBegin2 = new HTuple();
            HTuple hv_RowEnd2 = new HTuple(), hv_ColEnd2 = new HTuple();
            HTuple hv_Nr1 = new HTuple(), hv_Nc1 = new HTuple(), hv_Dist1 = new HTuple();
            HTuple hv_RowIntersect1 = new HTuple(), hv_ColumnIntersect1 = new HTuple();
            HTuple hv_IsOverlapping1 = new HTuple(), hv_Threshold = new HTuple();
            HTuple Findtime_Start = new HTuple(), Findtime_End = new HTuple();
            HTuple ImageWidth = new HTuple(), ImageHeight = new HTuple();
            HTuple WindowsID = new HTuple(), col_p = new HTuple(), row_p = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ResultVerticalContour);
            HOperatorSet.GenEmptyObj(out ho_ResultHorizontalContour);
            HOperatorSet.GenEmptyObj(out ho_Contour);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_CrossResult);
            HOperatorSet.GenEmptyObj(out OrginImage);

            bool IsFlip = false;
            string Dsiplaymsg;
            #endregion
            WindowsID = VISION_.Data[inumber].WindowsHandle;
            col_p = 50;
            row_p = 50;
            // 타입에 따라 라인게이지 위치 변동
            if (VISION_.PreAlignType == (int)ePreAlign.First) IsFlip = true;
            else IsFlip = false;
            IniTrainData(inumber);
            C.Cam.Grab_Live(false);
            if (inumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함 
                UTIL_.DELAY(500);
                C.Cam.Get_image(inumber);
#if _HALCON_12
#else
                hv_RectangleRow1.Dispose();
                hv_RectangleCol1.Dispose();
                hv_RectangleRow2.Dispose();
                hv_RectangleCol2.Dispose();
#endif
                hv_RectangleRow1 = VISION_.Data[inumber].Search.Row1;
                hv_RectangleCol1 = VISION_.Data[inumber].Search.Col1;
                hv_RectangleRow2 = VISION_.Data[inumber].Search.Row2;
                hv_RectangleCol2 = VISION_.Data[inumber].Search.Col2;
                /*hv_RectangleRow1.Dispose();
                hv_RectangleRow1 = 700;
                hv_RectangleCol1.Dispose();
                hv_RectangleCol1 = 400;
                hv_RectangleRow2.Dispose();
                hv_RectangleRow2 = 1800;
                hv_RectangleCol2.Dispose();
                hv_RectangleCol2 = 1900;*/
                //패턴 찾는 영역
                HOperatorSet.GenRectangle1(out ho_Rectangle1, hv_RectangleRow1, hv_RectangleCol1, hv_RectangleRow2, hv_RectangleCol2);
            }
            try {
                HOperatorSet.CountSeconds(out Findtime_Start);
                HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage); // 원본 이미지 
                // 테스트용---------
                //ho_Image.Dispose();
                //HOperatorSet.ReadImage(out ho_Image, "D:/2. 회사/1. 프로젝트/03. 2023/06. NDS-7200F/SOURCE/NDS-7200F_SOURCE/History/프리얼라인 이미지/1.jpg");
                //HOperatorSet.CopyImage(ho_Image, out OrginImage); // 원본 이미지
                ////------------------
                ho_Image = OrginImage;
                ///
                HOperatorSet.GetImageSize(OrginImage, out ImageWidth, out ImageHeight);
                ho_ImageReduced.Dispose();
                // 검색영역만큼 이미지 잘라서 검사
                HOperatorSet.ReduceDomain(OrginImage, ho_Rectangle1, out ho_ImageReduced);
                ho_Region.Dispose();
                hv_Threshold = 80;
                // 소재 찾는 threshold
                HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, 0, hv_Threshold); // 40
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                // 가장 큰 사각형
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions, "max_area", 70);
#if _HALCON_12
#else
                hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
#endif
                // 가장 맞는 직사각형
                HOperatorSet.SmallestRectangle2(ho_SelectedRegions, out hv_Row, out hv_Column, out hv_Phi, out hv_Length1, out hv_Length2);
                ho_Rectangle.Dispose();
                // 찾은 사각형으로 사각형 생성(중심 x, 중심 y, 긴반지름, 짧은반지름)
                HOperatorSet.GenRectangle2(out ho_Rectangle, hv_Row, hv_Column, hv_Phi, hv_Length1, hv_Length2);
                // 찾은 사각형 없을 시, 검사 종료
                if ((double)hv_Row == 0) {
                    VISION_.Data[inumber].GetFind = 0;
                    return;
                }

                // 라인게이지 위치 설정
#if _HALCON_12
#else
                hv_LineRow1.Dispose();
                hv_LineColumn1.Dispose();
                hv_LineRow2.Dispose();
                hv_LineColumn2.Dispose();
#endif
                if (IsFlip) {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineRow1 = new HTuple();
                        hv_LineRow1 = hv_LineRow1.TupleConcat(hv_Row + hv_Length1);
                        hv_LineRow1 = hv_LineRow1.TupleConcat(hv_Row + hv_Length1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineColumn1 = new HTuple();
                        hv_LineColumn1 = hv_LineColumn1.TupleConcat(hv_Column - hv_Length2);
                        hv_LineColumn1 = hv_LineColumn1.TupleConcat(hv_Column + hv_Length2);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineRow2 = new HTuple();
                        hv_LineRow2 = hv_LineRow2.TupleConcat(hv_Row - hv_Length1);
                        hv_LineRow2 = hv_LineRow2.TupleConcat(hv_Row + hv_Length1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineColumn2 = new HTuple();
                        hv_LineColumn2 = hv_LineColumn2.TupleConcat(hv_Column - hv_Length2);
                        hv_LineColumn2 = hv_LineColumn2.TupleConcat(hv_Column - hv_Length2);
                    }
                }
                else {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineRow1 = new HTuple();
                        hv_LineRow1 = hv_LineRow1.TupleConcat(hv_Row + hv_Length2);
                        hv_LineRow1 = hv_LineRow1.TupleConcat(hv_Row - hv_Length2);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineColumn1 = new HTuple();
                        hv_LineColumn1 = hv_LineColumn1.TupleConcat(hv_Column - hv_Length1);
                        hv_LineColumn1 = hv_LineColumn1.TupleConcat(hv_Column - hv_Length1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineRow2 = new HTuple();
                        hv_LineRow2 = hv_LineRow2.TupleConcat(hv_Row - hv_Length2);
                        hv_LineRow2 = hv_LineRow2.TupleConcat(hv_Row - hv_Length2);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineColumn2 = new HTuple();
                        hv_LineColumn2 = hv_LineColumn2.TupleConcat(hv_Column - hv_Length1);
                        hv_LineColumn2 = hv_LineColumn2.TupleConcat(hv_Column + hv_Length1);
                    }
                }
                // LineGauge 설정
#if _HALCON_12
#else
                hv_NumMeasures.Dispose();
                hv_MeasureLength1.Dispose();
                hv_MeasureLength2.Dispose();
                hv_MeasureDistance.Dispose();
                hv_MeasureThreshold.Dispose();
                hv_MeasureScore.Dispose();
                hv_MeasureSelect.Dispose();
                hv_Measuretransition.Dispose();
#endif
                hv_NumMeasures = 50;
                hv_MeasureLength1 = 100;
                hv_MeasureLength2 = 5;
                hv_MeasureDistance = 10;
                hv_MeasureThreshold = 40;//20;
                hv_MeasureScore = 0.5;
                hv_MeasureSelect = "first";
                hv_Measuretransition = "negative";

#if _HALCON_12
#else
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
#endif
                // Metrology Model 생성 및 이미지 사이즈 설정
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, ImageWidth, ImageHeight);
                // 라인 Metrology Model 추가
                HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineRow1, hv_LineColumn1, hv_LineRow2, hv_LineColumn2,
                    hv_MeasureLength1, hv_MeasureLength2, 1, hv_MeasureThreshold, new HTuple(), new HTuple(), out hv_Index);

                //Metrology Model 설정
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", hv_NumMeasures);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances", 1);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_distance", hv_MeasureDistance);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_threshold", hv_MeasureThreshold);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", hv_MeasureScore);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", hv_MeasureSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", hv_Measuretransition);

                // Metrology Model 적용
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

#if _HALCON_12
#else
                hv_Parameter.Dispose();
                hv_MRow.Dispose(); hv_MColumn.Dispose();
#endif
                // Metrology Object 결과
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type", "all_param", out hv_Parameter);
                // 추출 라인 결과(세로)
                ho_ResultVerticalContour.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_ResultVerticalContour, hv_MetrologyHandle, 0, "all", 1.5);
                // 추출 라인 결과(가로)
                ho_ResultHorizontalContour.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_ResultHorizontalContour, hv_MetrologyHandle, 1, "all", 1.5);
                // 측정 영역, 엣지 위치 결과 포인트들(Box, Point)
                ho_Contour.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_Contour, hv_MetrologyHandle, "all", "all", out hv_MRow, out hv_MColumn);
                // 포인트들 없을 시, 검사 종료
                if (hv_MRow.Length == 0 || hv_MColumn.Length == 0) {
                    VISION_.Data[inumber].GetFind = 0;
                    return;
                }
                // 포인트 크로스 생성
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_MRow, hv_MColumn, 6, (new HTuple(45)).TupleRad());
                }
#if _HALCON_12
#else
                hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                hv_RowBegin2.Dispose(); hv_ColBegin2.Dispose(); hv_RowEnd2.Dispose(); hv_ColEnd2.Dispose(); hv_Nr1.Dispose(); hv_Nc1.Dispose(); hv_Dist1.Dispose();
                hv_RowIntersect1.Dispose(); hv_ColumnIntersect1.Dispose(); hv_IsOverlapping1.Dispose();
#endif
                // 결과 라인의 시작, 종료 포인트 추출(세로)
                HOperatorSet.FitLineContourXld(ho_ResultVerticalContour, "tukey", -1, 0, 5, 2,
                    out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr, out hv_Nc, out hv_Dist);
                // 결과 라인의 시작, 종료 포인트 추출(가로)
                HOperatorSet.FitLineContourXld(ho_ResultHorizontalContour, "tukey", -1, 0, 5, 2,
                    out hv_RowBegin2, out hv_ColBegin2, out hv_RowEnd2, out hv_ColEnd2, out hv_Nr1, out hv_Nc1, out hv_Dist1);
                // 라인 결과 없을 시, 검사 종료
                if (hv_RowBegin.Length == 0 || hv_RowBegin2.Length == 0) {
                    VISION_.Data[inumber].GetFind = 0;
                    return;
                }
                // 교차점 추출
                HOperatorSet.IntersectionLines(hv_RowBegin, hv_ColBegin, hv_RowEnd, hv_ColEnd, hv_RowBegin2, hv_ColBegin2, hv_RowEnd2, hv_ColEnd2,
                    out hv_RowIntersect1, out hv_ColumnIntersect1, out hv_IsOverlapping1);
                // 교차점 크로스 생성
                ho_CrossResult.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_CrossResult, hv_RowIntersect1, hv_ColumnIntersect1, 30, 0);
                HOperatorSet.CountSeconds(out Findtime_End);
                VISION_.Data[inumber].GetTime = Findtime_End - Findtime_Start;

                double PixceltommX = VISION_.Data[inumber].FovX / ImageWidth;
                VISION_.Data[inumber].GetPxelX = hv_ColumnIntersect1;
                VISION_.Data[inumber].PixelOffsetX = (int)VISION_.Data[inumber].GetPxelX - (int)CDbl.Is[CDbl.PreAlignCamProductStandardPX];
                VISION_.Data[inumber].GetX = double.Parse(string.Format("{0:0.000}", (double)(hv_ColumnIntersect1 * PixceltommX)));
                VISION_.Data[inumber].GetOffsetX = double.Parse(string.Format("{0:0.000}", (double)(VISION_.Data[inumber].PixelOffsetX * PixceltommX)));

                double PixceltommY = VISION_.Data[inumber].FovY / ImageHeight;
                VISION_.Data[inumber].GetPxelY = hv_RowIntersect1;
                VISION_.Data[inumber].PixelOffsetY = (int)CDbl.Is[CDbl.PreAlignCamProductStandardPY] - (int)VISION_.Data[inumber].GetPxelY;
                VISION_.Data[inumber].GetY = double.Parse(string.Format("{0:0.000}", (double)(hv_RowIntersect1 * PixceltommY)));
                VISION_.Data[inumber].GetOffsetY = double.Parse(string.Format("{0:0.000}", (double)(VISION_.Data[inumber].PixelOffsetY * PixceltommY)));

                VISION_.Data[inumber].GetFind = 1;
                if (WindowsID != null) {// 결과 디스플레이
                    HOperatorSet.DispObj(ho_Image, WindowsID);
                    HOperatorSet.SetLineWidth(WindowsID, 1);
                    HOperatorSet.SetColor(WindowsID, "yellow");
                    HOperatorSet.DispObj(ho_Contour, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "green");
                    HOperatorSet.DispObj(ho_Cross, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "blue");
                    HOperatorSet.DispObj(ho_CrossResult, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "red");
                    HOperatorSet.DispObj(ho_ResultVerticalContour, WindowsID);
                    HOperatorSet.DispObj(ho_ResultHorizontalContour, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "red");
                    Dsiplaymsg = "X : " + VISION_.Data[inumber].GetX.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Y : " + VISION_.Data[inumber].GetY.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Time : " + VISION_.Data[inumber].GetTime.ToString("0.00");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                }
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                //System.Diagnostics.Trace.WriteLine("modHALCON", "Get_Find_Edge" + Errnumber);
                MessageBox.Show("modHALCON" + Errnumber + HDevExpDefaultException.ToString(), "Get_Find_Edge");
                if (hv_MetrologyHandle != null) HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                if (OrginImage != null) OrginImage.Dispose();
            }
            finally {
                ho_Rectangle1.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_Rectangle.Dispose();
                ho_ResultVerticalContour.Dispose();
                ho_ResultHorizontalContour.Dispose();
                ho_Contour.Dispose();
                ho_Cross.Dispose();
                ho_CrossResult.Dispose();
#if _HALCON_12
#else
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_WindowHandle.Dispose();
                hv_RectangleRow1.Dispose();
                hv_RectangleCol1.Dispose();
                hv_RectangleRow2.Dispose();
                hv_RectangleCol2.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_LineRow1.Dispose();
                hv_LineColumn1.Dispose();
                hv_LineRow2.Dispose();
                hv_LineColumn2.Dispose();
                hv_NumMeasures.Dispose();
                hv_MeasureLength1.Dispose();
                hv_MeasureLength2.Dispose();
                hv_MeasureDistance.Dispose();
                hv_MeasureThreshold.Dispose();
                hv_MeasureScore.Dispose();
                hv_MeasureSelect.Dispose();
                hv_Measuretransition.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_Parameter.Dispose();
                hv_MRow.Dispose();
                hv_MColumn.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_RowBegin2.Dispose();
                hv_ColBegin2.Dispose();
                hv_RowEnd2.Dispose();
                hv_ColEnd2.Dispose();
                hv_Nr1.Dispose();
                hv_Nc1.Dispose();
                hv_Dist1.Dispose();
                hv_RowIntersect1.Dispose();
                hv_ColumnIntersect1.Dispose();
                hv_IsOverlapping1.Dispose();
#endif
            }
        }

        static public void Get_Find_Edge(int inumber) { // Edge 찾기
            if (VISION_.LicenseCheck == 0) return;
            #region Variables
            // Local iconic variables
            HObject ho_Image = null, ho_Rectangle = null, ho_ResultVerticalContour = null;
            HObject ho_VerticalBoxContour = null, ho_VerticalPointCross = null;
            HObject ho_ResultHorizontalContour = null, ho_HorizontalBoxContour = null;
            HObject ho_HorizontalPointCross = null, ho_CrossResult = null, OrginImage = null;
            // Local control variables 
            HTuple hv_ImageFiles = new HTuple(), hv_Index1 = new HTuple();
            HTuple hv_Split = new HTuple();
            HTuple hv_Substrings = new HTuple(), hv_Indices = new HTuple();
            HTuple hv_RectangleRow1 = new HTuple(), hv_RectangleCol1 = new HTuple();
            HTuple hv_RectangleRow2 = new HTuple(), hv_RectangleCol2 = new HTuple();
            HTuple hv_NumMeasures = new HTuple(), hv_MeasureLength1 = new HTuple();
            HTuple hv_MeasureLength2 = new HTuple(), hv_MeasureDistance = new HTuple();
            HTuple hv_MeasureThreshold = new HTuple(), hv_MeasureScore = new HTuple();
            HTuple hv_MeasureSelect = new HTuple(), hv_Measuretransition = new HTuple();
            HTuple hv_LineVerticalRow1 = new HTuple(), hv_LineVerticalColumn1 = new HTuple();
            HTuple hv_LineVerticalRow2 = new HTuple(), hv_LineVerticalColumn2 = new HTuple();
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Parameter = new HTuple(), hv_RowBegin = new HTuple();
            HTuple hv_ColBegin = new HTuple(), hv_RowEnd = new HTuple();
            HTuple hv_ColEnd = new HTuple(), hv_Nr = new HTuple();
            HTuple hv_Nc = new HTuple(), hv_Dist = new HTuple(), hv_MRow = new HTuple();
            HTuple hv_MColumn = new HTuple();
            HTuple hv_LineHorizontalRow1 = new HTuple(), hv_LineHorizontalColumn1 = new HTuple();
            HTuple hv_LineHorizontalRow2 = new HTuple(), hv_LineHorizontalColumn2 = new HTuple();
            HTuple hv_RowBegin2 = new HTuple(), hv_ColBegin2 = new HTuple();
            HTuple hv_RowEnd2 = new HTuple(), hv_ColEnd2 = new HTuple();
            HTuple hv_RowIntersect1 = new HTuple(), hv_ColumnIntersect1 = new HTuple();
            HTuple hv_IsOverlapping1 = new HTuple();
            HTuple Findtime_Start = new HTuple(), Findtime_End = new HTuple();
            HTuple ImageWidth = new HTuple(), ImageHeight = new HTuple();
            HTuple WindowsID = new HTuple(), col_p = new HTuple(), row_p = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ResultVerticalContour);
            HOperatorSet.GenEmptyObj(out ho_VerticalBoxContour);
            HOperatorSet.GenEmptyObj(out ho_VerticalPointCross);
            HOperatorSet.GenEmptyObj(out ho_ResultHorizontalContour);
            HOperatorSet.GenEmptyObj(out ho_HorizontalBoxContour);
            HOperatorSet.GenEmptyObj(out ho_HorizontalPointCross);
            HOperatorSet.GenEmptyObj(out ho_CrossResult);
            HOperatorSet.GenEmptyObj(out OrginImage);

            bool IsFlip = false;
            string Dsiplaymsg;
            #endregion
            WindowsID = VISION_.Data[inumber].WindowsHandle;
            col_p = 50;
            row_p = 50;
            // 타입에 따라 라인게이지 위치 변동
            if (VISION_.PreAlignType == (int)ePreAlign.First) IsFlip = true;
            else IsFlip = false;
            IniTrainData(inumber);
            C.Cam.Grab_Live(false);
            if (inumber == (int)eCAM.PreAlign) { // 이미지가 커서 조건을 변경해야함 
                UTIL_.DELAY(500);
                C.Cam.Get_image(inumber);
#if _HALCON_12
#else
                hv_RectangleRow1.Dispose();
                hv_RectangleCol1.Dispose();
                hv_RectangleRow2.Dispose();
                hv_RectangleCol2.Dispose();
#endif
                hv_RectangleRow1 = VISION_.Data[inumber].Search.Row1;
                hv_RectangleCol1 = VISION_.Data[inumber].Search.Col1;
                hv_RectangleRow2 = VISION_.Data[inumber].Search.Row2;
                hv_RectangleCol2 = VISION_.Data[inumber].Search.Col2;
                /*hv_RectangleRow1.Dispose();
                hv_RectangleRow1 = 700;
                hv_RectangleCol1.Dispose();
                hv_RectangleCol1 = 400;
                hv_RectangleRow2.Dispose();
                hv_RectangleRow2 = 1800;
                hv_RectangleCol2.Dispose();
                hv_RectangleCol2 = 1900;*/
                //패턴 찾는 영역
                HOperatorSet.GenRectangle1(out ho_Rectangle, hv_RectangleRow1, hv_RectangleCol1, hv_RectangleRow2, hv_RectangleCol2);
            }
            try {
                HOperatorSet.CountSeconds(out Findtime_Start);
                HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage); // 원본 이미지 
                // 테스트용---------
                //ho_Image.Dispose();
                //HOperatorSet.ReadImage(out ho_Image, "D:/2. 회사/1. 프로젝트/03. 2023/06. NDS-7200F/SOURCE/NDS-7200F_SOURCE/History/프리얼라인 이미지/1.jpg");
                //HOperatorSet.CopyImage(ho_Image, out OrginImage); // 원본 이미지
                ////------------------
                ho_Image = OrginImage;
                ///
                HOperatorSet.GetImageSize(OrginImage, out ImageWidth, out ImageHeight);
#if _HALCON_12
#else
                hv_NumMeasures.Dispose();
                hv_MeasureLength1.Dispose();
                hv_MeasureLength2.Dispose();
                hv_MeasureDistance.Dispose();
                hv_MeasureThreshold.Dispose();
                hv_MeasureScore.Dispose();
                hv_MeasureSelect.Dispose();
                hv_Measuretransition.Dispose();

                hv_LineVerticalRow1.Dispose();
                hv_LineVerticalColumn1.Dispose();
                hv_LineVerticalRow2.Dispose();
                hv_LineVerticalColumn2.Dispose();
#endif
                hv_NumMeasures = 100; // 포인트 개수 100
                hv_MeasureLength1 = 50; // 세로 검사 roi 거리 50
                hv_MeasureLength2 = 5; // 가로 검사 roi 거리 5
                hv_MeasureDistance = 5; // 검사 roi 간격
                hv_MeasureThreshold = 20;  // 파라메타로??? 나중에 확인 필요! (23.1206 HK.PARK)
                hv_MeasureScore = 0.2;
                hv_MeasureSelect = "first";
                hv_Measuretransition = "negative";

                hv_LineVerticalRow1 = new HTuple(hv_RectangleRow2);
                hv_LineVerticalColumn1 = new HTuple(hv_RectangleCol1);
                hv_LineVerticalRow2 = new HTuple(hv_RectangleRow1);
                hv_LineVerticalColumn2 = new HTuple(hv_RectangleCol1);
                while (true)
                {
                    HTuple ExpTmpLocalVar_LineVerticalRow1 = new HTuple(hv_LineVerticalRow1);
#if _HALCON_12
#else
                    hv_LineVerticalRow1.Dispose();
#endif
                    hv_LineVerticalRow1 = ExpTmpLocalVar_LineVerticalRow1;
                    HTuple ExpTmpLocalVar_LineVerticalColumn1 = new HTuple(hv_LineVerticalColumn1);
#if _HALCON_12
#else
                    hv_LineVerticalColumn1.Dispose();
#endif
                    hv_LineVerticalColumn1 = ExpTmpLocalVar_LineVerticalColumn1;
                    HTuple ExpTmpLocalVar_LineVerticalRow2 = new HTuple(hv_LineVerticalRow2);
#if _HALCON_12
#else
                    hv_LineVerticalRow2.Dispose();
#endif
                    hv_LineVerticalRow2 = ExpTmpLocalVar_LineVerticalRow2;
                    HTuple ExpTmpLocalVar_LineVerticalColumn2 = new HTuple(hv_LineVerticalColumn2);
#if _HALCON_12
#else
                    hv_LineVerticalColumn2.Dispose();
#endif
                    hv_LineVerticalColumn2 = ExpTmpLocalVar_LineVerticalColumn2;
                    if (hv_LineVerticalColumn1 >= hv_RectangleCol2) break;
                    //HOperatorSet.DispLine(hv_WindowHandle, hv_LineVerticalRow1, hv_LineVerticalColumn1, hv_LineVerticalRow2, hv_LineVerticalColumn2);

#if _HALCON_12
#else
                    hv_MetrologyHandle.Dispose();
                    hv_Index.Dispose();
                    hv_Parameter.Dispose();
                    hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                    hv_MRow.Dispose(); hv_MColumn.Dispose();
#endif
                    HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, ImageWidth, ImageHeight);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineVerticalRow1, hv_LineVerticalColumn1, hv_LineVerticalRow2, hv_LineVerticalColumn2, hv_MeasureLength1, hv_MeasureLength2, 1, hv_MeasureThreshold, new HTuple(), new HTuple(), out hv_Index);
                    //Metrology 설정
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", hv_NumMeasures);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_instances", 1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_distance", hv_MeasureDistance);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_threshold", hv_MeasureThreshold);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", hv_MeasureScore);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", hv_MeasureSelect);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", hv_Measuretransition);
                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type", "all_param", out hv_Parameter);
                    ho_ResultVerticalContour.Dispose();
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_ResultVerticalContour, hv_MetrologyHandle, "all", "all", 1.5);
                    HOperatorSet.FitLineContourXld(ho_ResultVerticalContour, "tukey", -1, 0, 5, 2, out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr, out hv_Nc, out hv_Dist);
                    ho_VerticalBoxContour.Dispose();
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_VerticalBoxContour, hv_MetrologyHandle, "all", "all", out hv_MRow, out hv_MColumn);
                    ho_VerticalPointCross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_VerticalPointCross, hv_MRow, hv_MColumn, 6, (new HTuple(45)).TupleRad());
                    if (hv_RowBegin.Length != 0) break;
                    hv_LineVerticalColumn1 += 10;
                    hv_LineVerticalColumn2 += 10;
                }
#if _HALCON_12
#else
                hv_LineHorizontalRow1.Dispose();
                hv_LineHorizontalColumn1.Dispose();
                hv_LineHorizontalRow2.Dispose();
                hv_LineHorizontalColumn2.Dispose();
#endif
                if (IsFlip) {
                    hv_LineHorizontalRow1 = new HTuple(hv_RectangleRow2);
                    hv_LineHorizontalColumn1 = new HTuple(hv_RectangleCol2);
                    hv_LineHorizontalRow2 = new HTuple(hv_RectangleRow2);
                    hv_LineHorizontalColumn2 = new HTuple(hv_RectangleCol1);
                    while (true) {
                        HTuple ExpTmpLocalVar_LineHorizontalRow1 = new HTuple(hv_LineHorizontalRow1);
#if _HALCON_12
#else
                        hv_LineHorizontalRow1.Dispose();
#endif
                        hv_LineHorizontalRow1 = ExpTmpLocalVar_LineHorizontalRow1;
                        HTuple ExpTmpLocalVar_LineHorizontalColumn1 = new HTuple(hv_LineHorizontalColumn1);
#if _HALCON_12
#else
                        hv_LineHorizontalColumn1.Dispose();
#endif
                        hv_LineHorizontalColumn1 = ExpTmpLocalVar_LineHorizontalColumn1;
                        HTuple ExpTmpLocalVar_LineHorizontalRow2 = new HTuple(hv_LineHorizontalRow2);
#if _HALCON_12
#else
                        hv_LineHorizontalRow2.Dispose();
#endif
                        hv_LineHorizontalRow2 = ExpTmpLocalVar_LineHorizontalRow2;
                        HTuple ExpTmpLocalVar_LineHorizontalColumn2 = new HTuple(hv_LineHorizontalColumn2);
#if _HALCON_12
#else
                        hv_LineHorizontalColumn2.Dispose();
#endif
                        hv_LineHorizontalColumn2 = ExpTmpLocalVar_LineHorizontalColumn2;
                        if (hv_LineHorizontalRow1 <= hv_RectangleRow1) break;
                        //HOperatorSet.DispLine(hv_WindowHandle, hv_LineHorizontalRow1, hv_LineHorizontalColumn1, hv_LineHorizontalRow2, hv_LineHorizontalColumn2);

#if _HALCON_12
#else
                        hv_MetrologyHandle.Dispose();
                        hv_Index.Dispose();
                        hv_Parameter.Dispose();
                        hv_MRow.Dispose(); hv_MColumn.Dispose();
                        hv_RowBegin2.Dispose(); hv_ColBegin2.Dispose(); hv_RowEnd2.Dispose(); hv_ColEnd2.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
#endif
                        HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                        HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, ImageWidth, ImageHeight);
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineHorizontalRow1, hv_LineHorizontalColumn1, hv_LineHorizontalRow2, hv_LineHorizontalColumn2, hv_MeasureLength1, hv_MeasureLength2, 1, hv_MeasureThreshold, new HTuple(), new HTuple(), out hv_Index);
                        //Metrology 설정
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", hv_NumMeasures);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_instances", 1);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_distance", hv_MeasureDistance);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_threshold", hv_MeasureThreshold);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", hv_MeasureScore);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", hv_MeasureSelect);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", hv_Measuretransition);
                        HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                        HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type", "all_param", out hv_Parameter);
                        ho_ResultHorizontalContour.Dispose();
                        HOperatorSet.GetMetrologyObjectResultContour(out ho_ResultHorizontalContour, hv_MetrologyHandle, "all", "all", 1.5);
                        ho_HorizontalBoxContour.Dispose();
                        HOperatorSet.GetMetrologyObjectMeasures(out ho_HorizontalBoxContour, hv_MetrologyHandle, "all", "all", out hv_MRow, out hv_MColumn);
                        HOperatorSet.FitLineContourXld(ho_ResultHorizontalContour, "tukey", -1, 0, 5, 2, out hv_RowBegin2, out hv_ColBegin2, out hv_RowEnd2, out hv_ColEnd2, out hv_Nr, out hv_Nc, out hv_Dist);
                        ho_HorizontalPointCross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_HorizontalPointCross, hv_MRow, hv_MColumn, 6, (new HTuple(45)).TupleRad());
                        if (hv_RowBegin2.Length != 0) break;
                        hv_LineHorizontalRow1 -= 10;
                        hv_LineHorizontalRow2 -= 10;
                    }
                }
                else {
                    hv_LineHorizontalRow1 = new HTuple(hv_RectangleRow1);
                    hv_LineHorizontalColumn1 = new HTuple(hv_RectangleCol1);
                    hv_LineHorizontalRow2 = new HTuple(hv_RectangleRow1);
                    hv_LineHorizontalColumn2 = new HTuple(hv_RectangleCol2);
                    while (true) {
                        HTuple ExpTmpLocalVar_LineHorizontalRow1 = new HTuple(hv_LineHorizontalRow1);
#if _HALCON_12
#else
                        hv_LineHorizontalRow1.Dispose();
#endif
                        hv_LineHorizontalRow1 = ExpTmpLocalVar_LineHorizontalRow1;
                        HTuple ExpTmpLocalVar_LineHorizontalColumn1 = new HTuple(hv_LineHorizontalColumn1);
#if _HALCON_12
#else
                        hv_LineHorizontalColumn1.Dispose();
#endif
                        hv_LineHorizontalColumn1 = ExpTmpLocalVar_LineHorizontalColumn1;
                        HTuple ExpTmpLocalVar_LineHorizontalRow2 = new HTuple(hv_LineHorizontalRow2);
#if _HALCON_12
#else
                        hv_LineHorizontalRow2.Dispose();
#endif
                        hv_LineHorizontalRow2 = ExpTmpLocalVar_LineHorizontalRow2;
                        HTuple ExpTmpLocalVar_LineHorizontalColumn2 = new HTuple(hv_LineHorizontalColumn2);
#if _HALCON_12
#else
                        hv_LineHorizontalColumn2.Dispose();
#endif
                        hv_LineHorizontalColumn2 = ExpTmpLocalVar_LineHorizontalColumn2;
                        if (hv_LineHorizontalRow1 >= hv_RectangleRow2) break;
                        //HOperatorSet.DispLine(hv_WindowHandle, hv_LineHorizontalRow1, hv_LineHorizontalColumn1, hv_LineHorizontalRow2, hv_LineHorizontalColumn2);
#if _HALCON_12
#else
                        hv_MetrologyHandle.Dispose();
                        hv_Index.Dispose();
                        hv_Parameter.Dispose();
                        hv_RowBegin2.Dispose(); hv_ColBegin2.Dispose(); hv_RowEnd2.Dispose(); hv_ColEnd2.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                        hv_MRow.Dispose(); hv_MColumn.Dispose();
#endif
                        HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                        HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, ImageWidth, ImageHeight);
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineHorizontalRow1, hv_LineHorizontalColumn1, hv_LineHorizontalRow2, hv_LineHorizontalColumn2, hv_MeasureLength1, hv_MeasureLength2, 1, hv_MeasureThreshold, new HTuple(), new HTuple(), out hv_Index);
                        //Metrology 설정
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", hv_NumMeasures);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_instances", 1);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_distance", hv_MeasureDistance);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_threshold", hv_MeasureThreshold);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", hv_MeasureScore);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", hv_MeasureSelect);
                        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", hv_Measuretransition);
                        HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                        HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type", "all_param", out hv_Parameter);
                        ho_ResultHorizontalContour.Dispose();
                        HOperatorSet.GetMetrologyObjectResultContour(out ho_ResultHorizontalContour, hv_MetrologyHandle, "all", "all", 1.5);
                        HOperatorSet.FitLineContourXld(ho_ResultHorizontalContour, "tukey", -1, 0, 5, 2, out hv_RowBegin2, out hv_ColBegin2, out hv_RowEnd2, out hv_ColEnd2, out hv_Nr, out hv_Nc, out hv_Dist);
                        ho_HorizontalBoxContour.Dispose();
                        HOperatorSet.GetMetrologyObjectMeasures(out ho_HorizontalBoxContour, hv_MetrologyHandle, "all", "all", out hv_MRow, out hv_MColumn);
                        ho_HorizontalPointCross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_HorizontalPointCross, hv_MRow, hv_MColumn, 6, (new HTuple(45)).TupleRad());
                        if (hv_RowBegin2.Length != 0) break;
                        hv_LineHorizontalRow1 += 10;
                        hv_LineHorizontalRow2 += 10;
                    }
                }
                if (hv_RowBegin.Length == 0 && hv_RowBegin2.Length == 0) {
                    VISION_.Data[inumber].GetFind = 0;
                    if (bMF) MessageBox.Show("All edge lines were not found, Check the measurement parameters.");
                    return;
                }
                else if (hv_RowBegin.Length == 0) {
                    VISION_.Data[inumber].GetFind = 0;
                    if (bMF) MessageBox.Show("Vertical edge lines were not found, Check the measurement parameters.");
                    return;
                }
                else if (hv_RowBegin2.Length == 0) {
                    VISION_.Data[inumber].GetFind = 0;
                    if (bMF) MessageBox.Show("Horizontal edge lines were not found, Check the measurement parameters.");
                    return;
                }
#if _HALCON_12
#else
                hv_RowIntersect1.Dispose(); hv_ColumnIntersect1.Dispose(); hv_IsOverlapping1.Dispose();
#endif
                HOperatorSet.IntersectionLines(hv_RowBegin, hv_ColBegin, hv_RowEnd, hv_ColEnd, hv_RowBegin2, hv_ColBegin2, hv_RowEnd2, hv_ColEnd2, out hv_RowIntersect1, out hv_ColumnIntersect1, out hv_IsOverlapping1);
                ho_CrossResult.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_CrossResult, hv_RowIntersect1, hv_ColumnIntersect1, 30, 0);
                HOperatorSet.CountSeconds(out Findtime_End);
                VISION_.Data[inumber].GetTime = Findtime_End - Findtime_Start;

                double PixcelResolutionX = VISION_.Data[inumber].FovX / ImageWidth;
                VISION_.Data[inumber].GetPxelX = hv_ColumnIntersect1;
                VISION_.Data[inumber].PixelOffsetX = (int)VISION_.Data[inumber].GetPxelX - (int)CDbl.Is[CDbl.PreAlignCamProductStandardPX];
                //VISION_.Data[inumber].GetX          = double.Parse(string.Format("{0:0.000}", (double)(hv_ColumnIntersect1 * PixcelResolutionX)));
                VISION_.Data[inumber].GetOffsetX = double.Parse(string.Format("{0:0.000}", (double)(VISION_.Data[inumber].PixelOffsetX * PixcelResolutionX)));
                VISION_.Data[inumber].GetX = VISION_.Data[inumber].GetOffsetX;

                double PixcelResolutionY = VISION_.Data[inumber].FovY / ImageHeight;
                VISION_.Data[inumber].GetPxelY = hv_RowIntersect1;
                VISION_.Data[inumber].PixelOffsetY = (int)CDbl.Is[CDbl.PreAlignCamProductStandardPY] - (int)VISION_.Data[inumber].GetPxelY;
                //VISION_.Data[inumber].GetY          = double.Parse(string.Format("{0:0.000}", (double)(hv_RowIntersect1 * PixcelResolutionY)));
                VISION_.Data[inumber].GetOffsetY = double.Parse(string.Format("{0:0.000}", (double)(VISION_.Data[inumber].PixelOffsetY * PixcelResolutionY)));
                VISION_.Data[inumber].GetY = VISION_.Data[inumber].GetOffsetY;

                VISION_.Data[inumber].GetFind = 1;
                if (WindowsID != null) {// 결과 디스플레이
                    HOperatorSet.DispObj(ho_Image, WindowsID);
                    HOperatorSet.SetLineWidth(WindowsID, 1);
                    HOperatorSet.SetColor(WindowsID, "yellow");
                    //HOperatorSet.DispObj(ho_VerticalBoxContour, WindowsID);
                    //HOperatorSet.DispObj(ho_HorizontalBoxContour, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "green");
                    HOperatorSet.DispObj(ho_VerticalPointCross, WindowsID);
                    HOperatorSet.DispObj(ho_HorizontalPointCross, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "blue");
                    HOperatorSet.DispObj(ho_CrossResult, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "red");
                    HOperatorSet.DispObj(ho_ResultVerticalContour, WindowsID);
                    HOperatorSet.DispObj(ho_ResultHorizontalContour, WindowsID);
                    HOperatorSet.SetColor(WindowsID, "red");
                    Dsiplaymsg = "X : " + VISION_.Data[inumber].GetX.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Y : " + VISION_.Data[inumber].GetY.ToString("0.000");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                    if (inumber == (int)eCAM.PreAlign) row_p += 100;
                    else row_p += 30;
                    Dsiplaymsg = "Time : " + VISION_.Data[inumber].GetTime.ToString("0.00");
                    HOperatorSet.SetTposition(WindowsID, row_p, col_p);
                    HOperatorSet.WriteString(WindowsID, Dsiplaymsg);
                }
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                //System.Diagnostics.Trace.WriteLine("modHALCON", "Get_Find_Edge" + Errnumber);
                MessageBox.Show("modHALCON" + Errnumber + HDevExpDefaultException.ToString(), "Get_Find_Edge");
                if (hv_MetrologyHandle != null) HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                if (OrginImage != null) OrginImage.Dispose();
            }
            finally {
                ho_Image.Dispose();
                ho_Rectangle.Dispose();
                ho_ResultVerticalContour.Dispose();
                ho_VerticalBoxContour.Dispose();
                ho_VerticalPointCross.Dispose();
                ho_ResultHorizontalContour.Dispose();
                ho_HorizontalBoxContour.Dispose();
                ho_HorizontalPointCross.Dispose();
                ho_CrossResult.Dispose();
                OrginImage.Dispose();
#if _HALCON_12
#else
                hv_ImageFiles.Dispose();
                hv_Index1.Dispose();
                hv_Split.Dispose();
                hv_Substrings.Dispose();
                hv_Indices.Dispose();
                hv_RectangleRow1.Dispose();
                hv_RectangleCol1.Dispose();
                hv_RectangleRow2.Dispose();
                hv_RectangleCol2.Dispose();
                hv_NumMeasures.Dispose();
                hv_MeasureLength1.Dispose();
                hv_MeasureLength2.Dispose();
                hv_MeasureDistance.Dispose();
                hv_MeasureThreshold.Dispose();
                hv_MeasureScore.Dispose();
                hv_MeasureSelect.Dispose();
                hv_Measuretransition.Dispose();
                hv_LineVerticalRow1.Dispose();
                hv_LineVerticalColumn1.Dispose();
                hv_LineVerticalRow2.Dispose();
                hv_LineVerticalColumn2.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_Parameter.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_MRow.Dispose();
                hv_MColumn.Dispose();
                hv_LineHorizontalRow1.Dispose();
                hv_LineHorizontalColumn1.Dispose();
                hv_LineHorizontalRow2.Dispose();
                hv_LineHorizontalColumn2.Dispose();
                hv_RowBegin2.Dispose();
                hv_ColBegin2.Dispose();
                hv_RowEnd2.Dispose();
                hv_ColEnd2.Dispose();
                hv_RowIntersect1.Dispose();
                hv_ColumnIntersect1.Dispose();
                hv_IsOverlapping1.Dispose();
#endif
            }
        }

        static public bool Get_Find(int nTh, int mode, int iCam, int ch, ref dxyzt ResultPitch, bool bImageSave, int option = 0) {
            //모델 찾기 명령  // mode NCC = 0 (패턴매칭), ShapeALL = 1 (엣지매칭), ShapeLong = 2(엣지매칭)   ch = 현재 채널번호 등록된 패턴이름 때문에 , option = 맵핑 카메라에서 center offset 마크면 1 (250522 hk.park 추가)
            int icamera = iCam;
            int Choffset = 1;
            C.Cam.Grab_Live(false);
            string fn = PATH_.VISION + sGroupName + "\\" + sJobName;
            if (option == 0) VISION_.Data[icamera].FileName = fn + icamera.ToString() + ch.ToString();
            else VISION_.Data[icamera].FileName = fn + icamera.ToString() + "CenterOffset" + ch.ToString();

            //AI 엔진 사용 유무에 따라 find 모델 파일이름 변경
            if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && iCam == (int)eCAM.Mapping)
                VISION_.Data[icamera].FileName = fn + icamera.ToString() + ch.ToString() + "_AI";

            if (iCam == (int)eCAM.PreAlign && VISION_.PreAlignType == (int)ePreAlign.Second) VISION_.Data[icamera].FileName += "_1";
            #region >> 조명
            if ((int)eCAM.Mapping == icamera) {
                if (option == 0) {
                    if (InfoMappingCamLight == (int)eLightType.T) {
                        LightingController.SetLightValue(eCamLight.Mapping_C, (int)CMD.Is[CMD.MappingLightC + (ch * Choffset)]);
                    }
                    else {
                        LightingController.SetLight(eCamLight.Mapping_C, (int)CMD.Is[CMD.MappingLightC + (ch * Choffset)], false, 0);
                        LightingController.SetLight(eCamLight.Mapping_S, (int)CMD.Is[CMD.MappingLightS + (ch * Choffset)], false, 0);
                        LightingController.SetLight(eCamLight.MappingKerf1, 0, false, 0);
                        LightingController.SetLight(eCamLight.MappingCamKerf2, 0, false, 0);
                    }
                }
                else {
                    LightingController.SetLight(eCamLight.Mapping_C, (int)CMD.Is[CMD.CenterOffsetLightC + (ch * Choffset)], false, 0);
                    LightingController.SetLight(eCamLight.Mapping_S, (int)CMD.Is[CMD.CenterOffsetLightS + (ch * Choffset)], false, 0);
                    LightingController.SetLight(eCamLight.MappingKerf1, 0, false, 0);
                    LightingController.SetLight(eCamLight.MappingCamKerf2, 0, false, 0);
                }
            }
            if ((int)eCAM.MappingLow == icamera) {
                if (InfoMappingCamLight == (int)eLightType.T) {
                    LightingController.SetLightValue(eCamLight.MappingL_C, (int)CMD.Is[CMD.MappingLLightC + (ch * Choffset)]);
                }
                else {
                    LightingController.SetLight(eCamLight.MappingL_C, (int)CMD.Is[CMD.MappingLLightC + (ch * Choffset)], false, 0);
                    LightingController.SetLight(eCamLight.MappingL_S, (int)CMD.Is[CMD.MappingLLightS + (ch * Choffset)], false, 0);
                }
            }
            if ((int)eCAM.Spindle1 == icamera) {
                LightingController.SetLight(eCamLight.Spindle1_C, (int)CMD.Is[CMD.Sp1LightC + (ch * Choffset)], false, 0);
                LightingController.SetLight(eCamLight.Spindle1_S, (int)CMD.Is[CMD.Sp1LightS + (ch * Choffset)], false, 0);
            }
            if ((int)eCAM.Spindle2 == icamera) {
                LightingController.SetLight(eCamLight.Spindle2_C, (int)CMD.Is[CMD.Sp2LightC + (ch * Choffset)], false, 0);
                LightingController.SetLight(eCamLight.Spindle2_S, (int)CMD.Is[CMD.Sp2LightS + (ch * Choffset)], false, 0);
            }
            if ((int)eCAM.PreAlign == icamera) { //프리얼라인 값은 채널이 고정 
                CBit.Is[CBit.FreeAlignLive] = false;
                //mode = (int)eFindMode.ShapeALL;
                ch = 0;
                LightingController.SetLight(eCamLight.PreAlign1, (int)CMC.Is[CMC.PreAlignLightC]/*CMD.Is[CMD.PreAlignLightC + (ch * Choffset)]*/, false, 0);
                LightingController.SetLight(eCamLight.PreAlign2, (int)CMC.Is[CMC.PreAlignLightS]/*CMD.Is[CMD.PreAlignLightS + (ch * Choffset)]*/, false, 0);
            }
            #endregion << 조명

            RecipetoSetting_ChChange(ch); //매칭전에 필요파라미터 전달 
            UTIL_.DELAY((int)CMC.Is[CMC.GrapDelay]);
            if (mode == (int)eFindMode.NCC) Get_Find_Ncc(icamera, ch);
            if ((mode == (int)eFindMode.ShapeALL) || (mode == (int)eFindMode.ShapeGray) || (mode == (int)eFindMode.ShapeLong) || (mode == (int)eFindMode.ShapeNew)) Get_Find_Shape(icamera, mode, ch);
            if (mode == (int)eFindMode.EdageFind) {
                if (CMC.Is[CMC.EdageFindBlob] == (int)eUSE.Use) Get_Find_Edge_Threshold(icamera);
                else                                            Get_Find_Edge(icamera);
            }
            ResultPitch.x = VISION_.Data[icamera].GetX;
            ResultPitch.y = VISION_.Data[icamera].GetY;
            ResultPitch.t = VISION_.Data[icamera].GetAngle;

            if (VISION_.Data[icamera].GetFind == 1) { //매칭 성공 
                AddPatternResult(VISION_.Data[icamera].GetX.ToString("0.000"), VISION_.Data[icamera].GetY.ToString("0.000"), VISION_.Data[icamera].GetAngle.ToString("0.00"), VISION_.Data[icamera].GetScore.ToString("00"), "OK");
                string smsg = "X=" + VISION_.Data[icamera].GetX.ToString("0.000") +
                              " Y=" + VISION_.Data[icamera].GetY.ToString("0.000") +
                              " Sc=" + VISION_.Data[icamera].GetScore.ToString("0");
                F.Operator.ADD_TRACEVisionMessage(smsg);
                FindimageDisplay();
                if ((int)eCAM.PreAlign == icamera) {
                    C.Cam.Grab_Live_reserve(3000);
                }
                else {
                    if (bMF) { //수동 작엄중 
                        if (CBit.Is[CBit.ManaulVisionAlign] || CBit.Is[CBit.Manual1DRunning]) C.Cam.Grab_Live_reserve(2000);
                        else C.Cam.Grab_Live_reserve(1000, true);
                    }
                    else if (CBit.Is[CBit.Stage1MappingRun] || CBit.Is[CBit.Stage2MappingRun]) C.Cam.Grab_Live_reserve(2000); //자동 작업시
                    else C.Cam.Grab_Live_reserve(1000, true); // 수동 테스트

                    if (CMC.Is[CMC.UseSecussImageSave] == (int)eUSE.Use && bImageSave)
                    { //나중에 auto run 때문 저장으로 변경!
                        try {
                            if (VISION_.GrabImage[icamera] != null) {
                                if ((int)eCAM.PreAlign != icamera) {
                                    string sT = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
                                    string sPahtFn = LogWR_.GetDirNameDate(PATH_.LogSecussImage) + sT + "_OK IMAGE_" + mode.ToString() + "_" + sGroupName + "_" + sJobName + ".jpg";
                                    HOperatorSet.WriteImage(VISION_.GrabImage[icamera], "jpg", 0, sPahtFn);
                                }
                            }
                        }
                        catch (Exception EX) {
                            string ss = "";
                            if (nTh < 0) { }
                            else ss = ThreadName[nTh] + "_";
                            LogWR_.SaveLogException(ss + "SECUSS IMAGE SAVE FAIL", EX);
                        }
                    } // FIND 이미지 저장
                }
                return true;
            } //FIND SECUSS!
            else {
                if (CMC.Is[CMC.UseFailImageSave] == (int)eUSE.Use && bImageSave)
                { //나중에 auto run 때문 저장으로 변경!
                    try {
                        if (VISION_.GrabImage[icamera] != null) {
                            if ((int)eCAM.PreAlign != icamera) {
                                string sT = string.Format("{0:00}", DateTime.Now.Hour) + string.Format("{0:00}", DateTime.Now.Minute) + string.Format("{0:00}", DateTime.Now.Second);
                                string sPahtFn = LogWR_.GetDirNameDate(PATH_.LogFailImage) + sT + "_NG IMAGE_" + mode.ToString() + "_" + sGroupName + "_" + sJobName + ".jpg";
                                HOperatorSet.WriteImage(VISION_.GrabImage[icamera], "jpg", 0, sPahtFn);
                            }
                        }
                    }
                    catch (Exception EX) {
                        LogWR_.SaveLogException("FAIL IMAGE SAVE FAIL", EX);
                    }
                }
            } //FIND FAIL!

            if ((int)eCAM.PreAlign == icamera) C.Cam.Grab_Live_reserve(3000);
            else {
                if ((eMCStatus == eMachineStatus.AUTO) && (bMF)) C.Cam.Grab_Live_reserve(2000);
                else C.Cam.Grab_Live_reserve(1500);
            }
            if (VISION_.Data[VISION_.SelectCamera].GetFind == -1) { //파일없음 
                AddPatternResult(VISION_.Data[icamera].GetX.ToString("0.000"), VISION_.Data[icamera].GetY.ToString("0.000"), VISION_.Data[icamera].GetAngle.ToString("0.00"), VISION_.Data[icamera].GetScore.ToString("00"), "No File");
                return false;
            }
            if (VISION_.Data[VISION_.SelectCamera].GetFind == 0) { //매칭 실패 
                AddPatternResult(VISION_.Data[icamera].GetX.ToString("0.000"), VISION_.Data[icamera].GetY.ToString("0.000"), VISION_.Data[icamera].GetAngle.ToString("0.00"), VISION_.Data[icamera].GetScore.ToString("00"), "Fail");
                return false;
            }
            return false;
        } // matching

        static public double Get_Focus(int inumber, int option = 0) { //포커스 값 가져오기 - 
            HObject ModeRegion, SerachImage, OrginImage = null, EdgeAmplitude;
            HTuple Row1, Col1, Row2, Col2;
            HTuple ImageWidth, ImageHeight;
            //HTuple WindowsID;
            HTuple hv_Mean = 0, hv_Deniation;
            try {
                VISION_.Data[inumber].Grab = true;
                VISION_.Data[inumber].Live = false;
                if (inumber == (int)eCAM.Mapping && option == 1) {
                    Row1 = VISION_.Data[inumber].CenterOffsetPattern.Row1;
                    Row2 = VISION_.Data[inumber].CenterOffsetPattern.Row2;
                    Col1 = VISION_.Data[inumber].CenterOffsetPattern.Col1;
                    Col2 = VISION_.Data[inumber].CenterOffsetPattern.Col2;
                }
                else {
                    Row1 = VISION_.Data[inumber].Pattern.Row1;
                    Row2 = VISION_.Data[inumber].Pattern.Row2;
                    Col1 = VISION_.Data[inumber].Pattern.Col1;
                    Col2 = VISION_.Data[inumber].Pattern.Col2;
                }
                //  mVar.cCAM_sub.Get_image(inumber); //최신 이미지 가져오기 
                while (VISION_.Data[inumber].Grab) {
                    UTIL_.DELAY(5);
                }
                HOperatorSet.CopyImage(VISION_.GrabImage[inumber], out OrginImage); // 원본 이미지 
                if (OrginImage != null) {
                    HOperatorSet.GetImageSize(OrginImage, out ImageWidth, out ImageHeight);
                    HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //패턴 찾은 결과 영역 
                    HOperatorSet.ReduceDomain(OrginImage, ModeRegion, out SerachImage);
                    HOperatorSet.SobelAmp(SerachImage, out EdgeAmplitude, "sum_abs", 3);
                    HOperatorSet.Intensity(SerachImage, EdgeAmplitude, out hv_Mean, out hv_Deniation);
                    ModeRegion.Dispose();
                    SerachImage.Dispose();
                    OrginImage.Dispose();
                    EdgeAmplitude.Dispose();
                }
                return hv_Mean;
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("modHALCON", "WriteImage" + Errnumber);
                return 0;
            }
        }

        static private void FindimageDisplay() {
            int icamera = VISION_.SelectCamera;
            string Filename = "";
            switch (icamera) {
                case (int)eCAM.Mapping:
                    Filename = "1F";
                    break;
                case (int)eCAM.Spindle1:
                    Filename = "2F";
                    break;
                case (int)eCAM.Spindle2:
                    Filename = "3F";
                    break;
                case (int)eCAM.PreAlign:
                    if (VISION_.PreAlignType == (int)ePreAlign.First) Filename = "4F";
                    else Filename = "4S";
                    break;
                case (int)eCAM.MappingLow:
                    Filename = "0F";
                    break;
            }
            int nFailCnt = 0;
            bool bImgView = true;
            string strfilepath = PATH_.IMAGE + Filename + ".jpg";   //   화일 경로 
            if (VISION_.Data[icamera].GetFindImage != null) {
                try {
                    HOperatorSet.WriteImage(VISION_.Data[icamera].GetFindImage, "jpg", 0, strfilepath);
                ReView:
                    if ((int)eCAM.Mapping == icamera) bImgView = F.Auto.VisionFindImage(icamera, strfilepath); // 맵핑 카메라에서 할콘 이미지 저장 할때 잡고 있어 VIEW 못함!
                    if ((int)eCAM.Spindle1 == icamera) bImgView = F.Auto.VisionFindImage(icamera, strfilepath);
                    if ((int)eCAM.Spindle2 == icamera) bImgView = F.Auto.VisionFindImage(icamera, strfilepath);
                    if ((int)eCAM.PreAlign == icamera) bImgView = F.Auto.VisionFindImage(icamera, strfilepath);
                    if (nFailCnt < 1 && !bImgView) {
                        nFailCnt++;
                        UTIL_.DELAY(77);
                        if (!bImgView) goto ReView;
                    }
                }
                catch (Exception ex) {
                    LogWR_.SaveLogException("CamProcess->FindimageDisplay Fail !", ex);
                }
            }
            else {
                if ((int)eCAM.Mapping == icamera) F.Auto.VisionFindImage(icamera, strfilepath);
                if ((int)eCAM.Spindle1 == icamera) F.Auto.VisionFindImage(icamera, strfilepath);
                if ((int)eCAM.Spindle2 == icamera) F.Auto.VisionFindImage(icamera, strfilepath);
                if ((int)eCAM.PreAlign == icamera) F.Auto.VisionFindImage(icamera, strfilepath);
            }
        }

        static public void Grab_MaskImage(HTuple DisplayWindowsID) { //마스크 기본 이미지를 불러오기 
            int nRepeat = 0;
            int inumber = VISION_.SelectCamera;
            HObject ModeRegion, ModelImage = null;
            HTuple Row1, Col1, Row2, Col2;
            HTuple WindowsID;
            HTuple Width, Height;

            WindowsID = DisplayWindowsID;
            // Teknix
            //WindowsID = F.Operator.hWindowMask.HalconID;
            //WindowsID = F.Operator.hWindowMask.HalconWindow;

            Row1 = VISION_.Data[inumber].Pattern.Row1;
            Row2 = VISION_.Data[inumber].Pattern.Row2;
            Col1 = VISION_.Data[inumber].Pattern.Col1;
            Col2 = VISION_.Data[inumber].Pattern.Col2;

        ReCheck:
            try {
                HOperatorSet.GenEmptyObj(out ModeRegion);
                HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2); //영역  

                C.Cam.Grab_Live(false);
                System.Diagnostics.Debug.WriteLine("라이브 정지");
                //모델 생성
                if (VISION_.GrabImage[inumber] == null) return;
                HOperatorSet.ReduceDomain(VISION_.GrabImage[inumber], ModeRegion, out ModelImage);
                HOperatorSet.CropDomain(ModelImage, out CropImage);
                HOperatorSet.GetImageSize(CropImage, out Width, out Height);
                HOperatorSet.SetPart(WindowsID, -1, -1, Height, Width);

                HOperatorSet.DispObj(CropImage, WindowsID);
                ModeRegion.Dispose();
                ModelImage.Dispose();
            }
            catch (Exception e) {
                LogWR_.SaveLogException("Grab_MaskImage Fail", e);
                if (nRepeat < 2) {
                    UTIL_.DELAY(100);
                    nRepeat++;
                    goto ReCheck;
                }
                UTIL_.DELAY(1);
            }
            C.Cam.Grab_Live_reserve(100);
            System.Diagnostics.Debug.WriteLine("재 라이브 시작");
            HOperatorSet.GenEmptyObj(out NOReginTemp);
        }

        static public void Add_MaskRegion(HTuple DisplayWindowsID) { //마스크 영역 설정하기  
            HTuple WindowsID;
            HTuple Row1, Col1, Row2, Col2;
            HObject ModeRegion;
            WindowsID = DisplayWindowsID;
            HOperatorSet.SetDraw(WindowsID, "fill");
            HOperatorSet.SetColor(WindowsID, "red");
            HOperatorSet.DrawRectangle1(WindowsID, out Row1, out Col1, out Row2, out Col2);

            if (Row1 == null) return;
            HOperatorSet.GenRectangle1(out ModeRegion, Row1, Col1, Row2, Col2);

            HObject ExpTmpOutVar_0;
            HOperatorSet.ConcatObj(NOReginTemp, ModeRegion, out ExpTmpOutVar_0);
            NOReginTemp.Dispose();
            NOReginTemp = ExpTmpOutVar_0;
            HOperatorSet.DispObj(NOReginTemp, WindowsID);
            ModeRegion.Dispose();
        }

        static public void RecipetoSetting_ChChange(int Ch) {//화일 데이터에서 셋팅데이터 변경 
            int Pattern = 0;
            int Search = 1;
            int KerfCheck = 2;
            int CenterOffsetPattern = 3;
            int CenterOffsetSearch = 4;

            int Camnumber = (int)eCAM.Mapping;
            VISION_.Data[Camnumber].Search.SizeX = (int)CMD.Is[CMD.MappingCamSearchRoiW + Ch];
            VISION_.Data[Camnumber].Search.SizeY = (int)CMD.Is[CMD.MappingCamSearchRoiH + Ch];
            VISION_.Data[Camnumber].Pattern.SizeX = (int)CMD.Is[CMD.MappingCamMarkRoiW + Ch];
            VISION_.Data[Camnumber].Pattern.SizeY = (int)CMD.Is[CMD.MappingCamMarkRoiH + Ch];
            VISION_.Data[Camnumber].Score = (int)CMD.Is[CMD.MappingCamMatchRate + Ch];
            VISION_.Data[Camnumber].KerfCheck.SizeX = (int)CMD.Is[CMD.MappingCamKerfRoiW];
            VISION_.Data[Camnumber].KerfCheck.SizeY = (int)CMD.Is[CMD.MappingCamKerfRoiH];
            Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            Set_size(Camnumber, KerfCheck, VISION_.Data[Camnumber].KerfCheck.SizeX, VISION_.Data[Camnumber].KerfCheck.SizeY);
            VISION_.Data[Camnumber].FovX = CMC.Is[CMC.MappingCamFovX];
            VISION_.Data[Camnumber].FovY = CMC.Is[CMC.MappingCamFovY];

            VISION_.Data[Camnumber].CenterOffsetSearch.SizeX = (int)CMD.Is[CMD.CenterOffsetSearchRoiW + Ch];
            VISION_.Data[Camnumber].CenterOffsetSearch.SizeY = (int)CMD.Is[CMD.CenterOffsetSearchRoiH + Ch];
            VISION_.Data[Camnumber].CenterOffsetPattern.SizeX = (int)CMD.Is[CMD.CenterOffsetMarkRoiW + Ch];
            VISION_.Data[Camnumber].CenterOffsetPattern.SizeY = (int)CMD.Is[CMD.CenterOffsetMarkRoiH + Ch];
            VISION_.Data[Camnumber].CenterOffsetScroe = (int)CMD.Is[CMD.CenterOffsetMatchRate + Ch];
            Set_size(Camnumber, CenterOffsetPattern, VISION_.Data[Camnumber].CenterOffsetPattern.SizeX, VISION_.Data[Camnumber].CenterOffsetPattern.SizeY);
            Set_size(Camnumber, CenterOffsetSearch, VISION_.Data[Camnumber].CenterOffsetSearch.SizeX, VISION_.Data[Camnumber].CenterOffsetSearch.SizeY);
            VISION_.Data[Camnumber].FovX = CMC.Is[CMC.MappingCamFovX];
            VISION_.Data[Camnumber].FovY = CMC.Is[CMC.MappingCamFovY];

            Camnumber = (int)eCAM.MappingLow;
            VISION_.Data[Camnumber].Search.SizeX = (int)CMC.Is[CMC.MappingCamLSearchRoiW]; //(int)CMD.Is[CMD.MappingCamLSearchRoiW + Ch];
            VISION_.Data[Camnumber].Search.SizeY = (int)CMC.Is[CMC.MappingCamLSearchRoiH]; //(int)CMD.Is[CMD.MappingCamLSearchRoiH + Ch];
            VISION_.Data[Camnumber].Pattern.SizeX = (int)CMD.Is[CMD.MappingCamLMarkRoiW + Ch];
            VISION_.Data[Camnumber].Pattern.SizeY = (int)CMD.Is[CMD.MappingCamLMarkRoiH + Ch];
            VISION_.Data[Camnumber].Score = (int)CMD.Is[CMD.MappingCamLMatchRate + Ch];
            Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            VISION_.Data[Camnumber].FovX = CMC.Is[CMC.MappingLowCamFovX];
            VISION_.Data[Camnumber].FovY = CMC.Is[CMC.MappingLowCamFovY];

            Camnumber = (int)eCAM.Spindle1;
            VISION_.Data[Camnumber].Search.SizeX = (int)CMD.Is[CMD.Sp1CamSearchRoiW + Ch];
            VISION_.Data[Camnumber].Search.SizeY = (int)CMD.Is[CMD.Sp1CamSearchRoiH + Ch];
            VISION_.Data[Camnumber].Pattern.SizeX = (int)CMD.Is[CMD.Sp1CamMarkRoiW + Ch];
            VISION_.Data[Camnumber].Pattern.SizeY = (int)CMD.Is[CMD.Sp1CamMarkRoiH + Ch];
            VISION_.Data[Camnumber].Score = (int)CMD.Is[CMD.Sp1CamMatchRate + Ch];
            Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            VISION_.Data[Camnumber].FovX = CMC.Is[CMC.Sp1CamFovX];
            VISION_.Data[Camnumber].FovY = CMC.Is[CMC.Sp1CamFovY];

            Camnumber = (int)eCAM.Spindle2;
            VISION_.Data[Camnumber].Search.SizeX = (int)CMD.Is[CMD.Sp2CamSearchRoiW + Ch];
            VISION_.Data[Camnumber].Search.SizeY = (int)CMD.Is[CMD.Sp2CamSearchRoiH + Ch];
            VISION_.Data[Camnumber].Pattern.SizeX = (int)CMD.Is[CMD.Sp2CamMarkRoiW + Ch];
            VISION_.Data[Camnumber].Pattern.SizeY = (int)CMD.Is[CMD.Sp2CamMarkRoiH + Ch];
            VISION_.Data[Camnumber].Score = (int)CMD.Is[CMD.Sp2CamMatchRate + Ch];
            Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            VISION_.Data[Camnumber].FovX = CMC.Is[CMC.Sp2CamFovX];
            VISION_.Data[Camnumber].FovY = CMC.Is[CMC.Sp2CamFovY];

            Camnumber = (int)eCAM.PreAlign;
            VISION_.Data[Camnumber].Search.SizeX = (int)CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? (int)CMC.Is[CMC.PreAlignSearchRoiW_S] : (int)CMC.Is[CMC.PreAlignSearchRoiW_L]; //(int)CMD.Is[CMD.PreAlignCamSearchRoiW + Ch];
            VISION_.Data[Camnumber].Search.SizeY = (int)CMD.Is[CMD.SelectProductSize] == (int)eProduct.SmallBar ? (int)CMC.Is[CMC.PreAlignSearchRoiH_S] : (int)CMC.Is[CMC.PreAlignSearchRoiH_L]; //(int)CMD.Is[CMD.PreAlignCamSearchRoiH + Ch];
            VISION_.Data[Camnumber].Pattern.SizeX = (int)CMC.Is[CMC.PreAlignCamMarkRoiW]/*CMD.Is[CMD.PreAlignCamMarkRoiW + Ch]*/;
            VISION_.Data[Camnumber].Pattern.SizeY = (int)CMC.Is[CMC.PreAlignCamMarkRoiH]/*CMD.Is[CMD.PreAlignCamMarkRoiH + Ch]*/;
            VISION_.Data[Camnumber].Score = (int)CMD.Is[CMD.PreAligCamMatchRate + Ch];
            Set_size(Camnumber, Pattern, VISION_.Data[Camnumber].Pattern.SizeX, VISION_.Data[Camnumber].Pattern.SizeY);
            Set_size(Camnumber, Search, VISION_.Data[Camnumber].Search.SizeX, VISION_.Data[Camnumber].Search.SizeY);
            VISION_.Data[Camnumber].FovX = CMC.Is[CMC.PreAlignCamFovX];
            VISION_.Data[Camnumber].FovY = CMC.Is[CMC.PreAlignCamFovY];
        }

        public static void KerfLight(int nNUMBER) {
            if (nNUMBER == (int)eCAM.Mapping) {
                if (InfoMappingCamLight == (int)eLightType.T) {
                    LightingController.SetLightValue(eCamLight.Mapping_C, (int)CMD.Is[CMD.MappingKerfLightC]);
                }
                else {
                    LightingController.SetLight(eCamLight.Mapping_C, (int)CMD.Is[CMD.MappingKerfLightC], false, 0);
                    LightingController.SetLight(eCamLight.Mapping_S, (int)CMD.Is[CMD.MappingKerfLightS], false, 0);
                    LightingController.SetLight(eCamLight.MappingKerf1, (int)CMD.Is[CMD.MappingKerfLightS2], false, 0);
                    LightingController.SetLight(eCamLight.MappingCamKerf2, (int)CMD.Is[CMD.MappingKerfLightS1], false, 0);
                }
            }
            UTIL_.DELAY((int)CMC.Is[CMC.GrapDelay]);
        }

        static public bool KerfCheckOld(int inumber) {
            int ch = 0, index;
            double pixelmm = 0.0, centerOffset = 0.0, kerfSize = 0.0;

            #region >>Halcon Variables
            HTuple hv_Height = null, hv_Width = null;
            HTuple hv_WindowHandle = null, hv_MeasureWidthNum = null;
            HTuple hv_MeasureHeight = null, hv_MeasureWidth = null, hv_MeasureThreshold = null;
            HTuple hv_Transition = null, hv_Select = null;
            HTuple hv_RoiX1 = null, hv_RoiY1 = null, hv_RoiX2 = null;
            HTuple hv_RoiY2 = null, hv_Area = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
            HTuple hv_WHValue = new HTuple(), hv_TopRow = new HTuple();
            HTuple hv_TopCol = new HTuple(), hv_TopPhi = new HTuple();
            HTuple hv_TopLength1 = new HTuple(), hv_TopLength2 = new HTuple();
            HTuple hv_AllTopRows = new HTuple(), hv_AllTopCols = new HTuple();
            HTuple hv_Index = new HTuple(), hv_j = new HTuple(), hv_MeasureHandle = new HTuple();
            HTuple hv_TopRowEdge = new HTuple(), hv_TopColEdge = new HTuple();
            HTuple hv_TopAmplitude = new HTuple(), hv_Distance = new HTuple();
            HTuple hv_BottomRow = new HTuple(), hv_BottomCol = new HTuple();
            HTuple hv_BottomPhi = new HTuple(), hv_BottomLength1 = new HTuple();
            HTuple hv_BottomLength2 = new HTuple(), hv_AllBottomRows = new HTuple();
            HTuple hv_AllBottomCols = new HTuple(), hv_BottomRowEdge = new HTuple();
            HTuple hv_BottomColEdge = new HTuple(), hv_BottomAmplitude = new HTuple();
            HTuple hv_SortingPercent = new HTuple();
            HTuple hv_TopMin = new HTuple(), hv_TopMax = new HTuple(), hv_TopMean = new HTuple(), hv_TopMinMaxAve = new HTuple(), hv_TopUpMean = new HTuple(), hv_TopDnMean = new HTuple();
            HTuple hv_BtmMin = new HTuple(), hv_BtmMax = new HTuple(), hv_BtmMean = new HTuple(), hv_BtmMinMaxAve = new HTuple(), hv_BtmUpMean = new HTuple(), hv_BtmDnMean = new HTuple();
            HTuple hv_DisMin = new HTuple(), hv_DisMax = new HTuple(), hv_DisMean = new HTuple(), hv_DisMinMaxAve = new HTuple(), hv_DisMaxAve = new HTuple(), hv_DisMinAve = new HTuple();
            HTuple hv_TopResult = new HTuple(), hv_BtmResult = new HTuple();

            HTuple hv_IndicesTop = new HTuple(), hv_IndicesBottom = new HTuple(), hv_TopResultRow = new HTuple();
            HTuple hv_TopResultCol = new HTuple(), hv_BottomResultRow = new HTuple();
            HTuple hv_BottomResultCol = new HTuple(), hv_ResultDistance = new HTuple();
            HTuple hv_CenterOffset = new HTuple(); HTuple hv_Font = new HTuple();

            HObject ho_Image, ho_ROI_0 = null, ho_ImageReduced = null;
            HObject ho_Region = null, ho_RegionOpening1 = null, ho_RegionClosing = null;
            HObject ho_RegionFillUp = null, ho_RegionOpening = null, ho_ConnectedRegions = null;
            HObject ho_SelectedRegions = null, ho_SortedRegions = null;
            HObject ho_Rectangle2 = null, ho_RegionUnion = null, ho_RegionDilation1 = null;
            HObject ho_Rectangle = null, ho_RegionErosion = null, ho_RegionDilation = null;
            HObject ho_Partitioned = null, ho_ObjectSelected1 = null, ho_Partitioned1 = null;
            HObject ho_Rectangle1 = null, ho_ObjectSelected2 = null, ho_Partitioned2 = null;
            HObject ho_TopResultCross = null, ho_BottomResultCross = null;
            HObject ho_AllTopCross = null, ho_AllBottomCross = null, ho_Center = null;
            HObject ho_DistanceCenter = null, ho_TopLine = null, ho_BottomLine = null;
            HObject ho_KerfCenterLine = null;

            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_ROI_0);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SortedRegions);
            HOperatorSet.GenEmptyObj(out ho_Rectangle2);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation1);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_RegionErosion);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_Partitioned);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected1);
            HOperatorSet.GenEmptyObj(out ho_Partitioned1);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected2);
            HOperatorSet.GenEmptyObj(out ho_Partitioned2);
            HOperatorSet.GenEmptyObj(out ho_TopResultCross);
            HOperatorSet.GenEmptyObj(out ho_BottomResultCross);
            HOperatorSet.GenEmptyObj(out ho_AllTopCross);
            HOperatorSet.GenEmptyObj(out ho_AllBottomCross);
            HOperatorSet.GenEmptyObj(out ho_Center);
            HOperatorSet.GenEmptyObj(out ho_DistanceCenter);
            HOperatorSet.GenEmptyObj(out ho_TopLine);
            HOperatorSet.GenEmptyObj(out ho_BottomLine);
            HOperatorSet.GenEmptyObj(out ho_KerfCenterLine);
            #endregion <<Halcon Variables
            KerfLight(inumber);

            VISION_.Data[inumber].Live = false;
            VISION_.Data[inumber].Grab = false;
            C.Cam.Get_image(inumber);
            ho_Image = VISION_.GrabImage[inumber];
            hv_WindowHandle = VISION_.Data[inumber].WindowsHandle;
            hv_Height = VISION_.Data[inumber].ImageHeight;
            hv_Width = VISION_.Data[inumber].ImageWidth;
            pixelmm = VISION_.Data[inumber].FovY / (double)hv_Height;

            //HOperatorSet.ReadImage(out ho_Image, "C:\\Users\\woonyeong\\Desktop\\Kerf\\7200F_NEW\\0.jpg");
            //HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

            RecipetoSetting_ChChange(ch);
            //측정할 ROI 
            hv_MeasureWidthNum = 100;
            hv_MeasureWidth = CMD.Is[CMD.KerfMeasureWidth];
            hv_MeasureHeight = CMD.Is[CMD.KerfMeasureHeight];

            //Measure Parameter
            hv_MeasureThreshold = CMD.Is[CMD.KerfMeasureThreshold];
            hv_Transition = "negative"; //"all"; //"all", "negative", "positive"
            hv_Select = "last"; //"all", "first", "last"

            //Search ROI 크기
            if (VISION_.Data[inumber].KerfCheck.SizeX == 0) {
                hv_RoiX1 = 0;
                hv_RoiY1 = 0;
                hv_RoiX2 = hv_Width;
                hv_RoiY2 = hv_Height;
            }
            else {
                hv_RoiX1 = hv_Width / 2 - VISION_.Data[inumber].KerfCheck.SizeX / 2;
                hv_RoiY1 = hv_Height / 2 - VISION_.Data[inumber].KerfCheck.SizeY / 2;
                hv_RoiX2 = hv_Width / 2 + VISION_.Data[inumber].KerfCheck.SizeX / 2;
                hv_RoiY2 = hv_Height / 2 + VISION_.Data[inumber].KerfCheck.SizeY / 2;
            }

            try {
                HOperatorSet.GetFont(hv_WindowHandle, out hv_Font);
                ho_ROI_0.Dispose();
                HOperatorSet.GenRectangle1(out ho_ROI_0, hv_RoiY1, hv_RoiX1, hv_RoiY2, hv_RoiX2); //search roi
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_ROI_0, out ho_ImageReduced);
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, 10, 60);
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening1, 2, 2);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening1, out ho_RegionClosing, 5, 5);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_RegionClosing, out ho_RegionFillUp);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionFillUp, out ho_RegionOpening, 30.5, 20.5);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area", "and", 20000, 999999999); //50000, 999999999
                HOperatorSet.AreaCenter(ho_SelectedRegions, out hv_Area, out hv_Row, out hv_Column);
                ho_SortedRegions.Dispose();
                HOperatorSet.SortRegion(ho_SelectedRegions, out ho_SortedRegions, "character", "true", "row");
                HOperatorSet.SmallestRectangle1(ho_SortedRegions, out hv_Row1, out hv_Column1, out hv_Row2, out hv_Column2); //검사 영역 col(x), row(y) 크기 값 가져옴

                //measure 진행 시 제한할 이미지 ROI
                ho_Rectangle2.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle2, hv_Row1, hv_Column1, hv_Row2, hv_Column2);
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_Rectangle2, out ho_RegionUnion);
                ho_RegionDilation1.Dispose();
                HOperatorSet.DilationRectangle1(ho_RegionUnion, out ho_RegionDilation1, 1, 100);

                //measure 진행 ROI
                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Row1, hv_Column1, hv_Row2, hv_Column2);
                ho_RegionErosion.Dispose();
                HOperatorSet.ErosionRectangle1(ho_Rectangle, out ho_RegionErosion, 100.5, 1);
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_RegionErosion, out ho_RegionDilation, 1, 150.5);
                HOperatorSet.RegionFeatures(ho_RegionDilation, (new HTuple("width")).TupleConcat("height"), out hv_WHValue);
                ho_Partitioned.Dispose();
                HOperatorSet.PartitionRectangle(ho_RegionDilation, out ho_Partitioned, hv_WHValue.TupleSelect(0), (hv_WHValue.TupleSelect(1)) / 2);

                //top line measure
                ho_ObjectSelected1.Dispose();
                HOperatorSet.SelectObj(ho_Partitioned, out ho_ObjectSelected1, 1);
                ho_Partitioned1.Dispose();
                HOperatorSet.PartitionRectangle(ho_ObjectSelected1, out ho_Partitioned1, (hv_WHValue.TupleSelect(0)) / hv_MeasureWidthNum, hv_WHValue.TupleSelect(1));
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Intersection(ho_Partitioned1, ho_RegionDilation1, out ExpTmpOutVar_0);
                    ho_Partitioned1.Dispose();
                    ho_Partitioned1 = ExpTmpOutVar_0;
                }
                HOperatorSet.SmallestRectangle2(ho_Partitioned1, out hv_TopRow, out hv_TopCol, out hv_TopPhi, out hv_TopLength1, out hv_TopLength2);

                hv_AllTopRows = new HTuple();
                hv_AllTopCols = new HTuple();
                index = hv_TopRow.Length;
                for (int n = 0; n < index - 1; n++) {
                    ho_Rectangle1.Dispose();
                    HOperatorSet.GenRectangle2(out ho_Rectangle1, hv_TopRow.TupleSelect(n), hv_TopCol.TupleSelect(n), hv_TopPhi.TupleSelect(n) + 3.14, hv_MeasureHeight, hv_MeasureWidth);
                    //
                    //HOperatorSet.SetColor(hv_WindowHandle, "yellow");
                    //HOperatorSet.DispObj(ho_Rectangle1, hv_WindowHandle);
                    //    
                    HOperatorSet.GenMeasureRectangle2(hv_TopRow.TupleSelect(n), hv_TopCol.TupleSelect(n), hv_TopPhi.TupleSelect(n) + 3.14, hv_MeasureHeight, hv_MeasureWidth, hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                    HOperatorSet.MeasurePos(ho_Image, hv_MeasureHandle, 1, hv_MeasureThreshold, hv_Transition, hv_Select, out hv_TopRowEdge, out hv_TopColEdge, out hv_TopAmplitude, out hv_Distance);
                    HOperatorSet.TupleConcat(hv_AllTopRows, hv_TopRowEdge, out hv_AllTopRows);
                    HOperatorSet.TupleConcat(hv_AllTopCols, hv_TopColEdge, out hv_AllTopCols);
                    HOperatorSet.CloseMeasure(hv_MeasureHandle);
                }
                HOperatorSet.TupleSortIndex(hv_AllTopRows, out hv_IndicesTop);

                //bottom line measure
                ho_ObjectSelected2.Dispose();
                HOperatorSet.SelectObj(ho_Partitioned, out ho_ObjectSelected2, 2);
                ho_Partitioned2.Dispose();
                HOperatorSet.PartitionRectangle(ho_ObjectSelected2, out ho_Partitioned2, (hv_WHValue.TupleSelect(0)) / hv_MeasureWidthNum, hv_WHValue.TupleSelect(1));
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Intersection(ho_Partitioned2, ho_RegionDilation1, out ExpTmpOutVar_0);
                    ho_Partitioned2.Dispose();
                    ho_Partitioned2 = ExpTmpOutVar_0;
                }
                HOperatorSet.SmallestRectangle2(ho_Partitioned2, out hv_BottomRow, out hv_BottomCol, out hv_BottomPhi, out hv_BottomLength1, out hv_BottomLength2);

                hv_AllBottomRows = new HTuple();
                hv_AllBottomCols = new HTuple();
                index = hv_BottomRow.Length;
                for (int n = 0; n < index - 1; n++) {
                    ho_Rectangle1.Dispose();
                    HOperatorSet.GenRectangle2(out ho_Rectangle1, hv_BottomRow.TupleSelect(n), hv_BottomCol.TupleSelect(n), hv_BottomPhi.TupleSelect(n), hv_MeasureHeight, hv_MeasureWidth);
                    HOperatorSet.GenMeasureRectangle2(hv_BottomRow.TupleSelect(n), hv_BottomCol.TupleSelect(n), hv_BottomPhi.TupleSelect(n), hv_MeasureHeight, hv_MeasureWidth, hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                    HOperatorSet.MeasurePos(ho_Image, hv_MeasureHandle, 1, hv_MeasureThreshold, hv_Transition, hv_Select, out hv_BottomRowEdge, out hv_BottomColEdge, out hv_BottomAmplitude, out hv_Distance);
                    HOperatorSet.TupleConcat(hv_AllBottomRows, hv_BottomRowEdge, out hv_AllBottomRows);
                    HOperatorSet.TupleConcat(hv_AllBottomCols, hv_BottomColEdge, out hv_AllBottomCols);
                    HOperatorSet.CloseMeasure(hv_MeasureHandle);
                }
                HOperatorSet.TupleSortIndex(hv_AllBottomRows, out hv_IndicesBottom);

                //top line point 
                if (hv_AllTopRows.Length == 0) {
                    CStr.Is[CStr.KerfErrMessage] = MCLanguage == (int)eLanguage.Korea ? "상부 라인 찾지 못했습니다!" : "CAN'T FIND THE TOP LINE !";
                    return false;
                }
                //SortingPercent
                if (CMD.Is[CMD.KerfMinMaxAvePesent] <= 0) hv_SortingPercent = (new HTuple(((new HTuple(hv_AllTopRows.TupleLength())) - 1) * 0.1)).TupleInt(); //0.1;
                else if (CMD.Is[CMD.KerfMinMaxAvePesent] >= 90) hv_SortingPercent = (new HTuple(((new HTuple(hv_AllTopRows.TupleLength())) - 1) * 0.9)).TupleInt(); //0.9;
                else hv_SortingPercent = (new HTuple(((new HTuple(hv_AllTopRows.TupleLength())) - 1) * (CMD.Is[CMD.KerfMinMaxAvePesent] / 100))).TupleInt(); // prMODEL[PR.KerfMinMaxAvePesent] / 100;

                HOperatorSet.TupleMax(hv_AllTopRows, out hv_TopMax);    //검사 포인트 최대값
                HOperatorSet.TupleMin(hv_AllTopRows, out hv_TopMin);    //검사 포인트 최소값
                HOperatorSet.TupleMean(hv_AllTopRows, out hv_TopMean);  //검사 포인트 평균값
                hv_TopMinMaxAve = (hv_TopMin.TupleConcat(hv_TopMax)).TupleMean();   //검사 포인트 최대값,최소값의 중심값
                hv_TopUpMean = ((((hv_AllTopRows.TupleSort())).TupleSelectRange(0, hv_SortingPercent))).TupleMean(); ; //((hv_AllTopRows.TupleSort()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최대값 평균 퍼센트의 평균값
                hv_TopDnMean = (((hv_AllTopRows.TupleSort()).TupleInverse()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최소값 평균 퍼센트의 평균값

                //btm line point 
                if (hv_AllBottomRows.Length == 0) {
                    CStr.Is[CStr.KerfErrMessage] = MCLanguage == (int)eLanguage.Korea ? "하부 라인 찾지 못했습니다!" : "CAN'T FIND THE BOTTOM LINE !";
                    return false;
                }
                //SortingPercent
                if (CMD.Is[CMD.KerfMinMaxAvePesent] <= 0) hv_SortingPercent = (new HTuple(((new HTuple(hv_AllBottomRows.TupleLength())) - 1) * 0.1)).TupleInt(); //0.1;
                else if (CMD.Is[CMD.KerfMinMaxAvePesent] >= 90) hv_SortingPercent = (new HTuple(((new HTuple(hv_AllBottomRows.TupleLength())) - 1) * 0.9)).TupleInt(); //0.9;
                else hv_SortingPercent = (new HTuple(((new HTuple(hv_AllBottomRows.TupleLength())) - 1) * (CMD.Is[CMD.KerfMinMaxAvePesent] / 100))).TupleInt(); // prMODEL[PR.KerfMinMaxAvePesent] / 100;

                HOperatorSet.TupleMax(hv_AllBottomRows, out hv_BtmMax);    //검사 포인트 최대값
                HOperatorSet.TupleMin(hv_AllBottomRows, out hv_BtmMin);    //검사 포인트 최소값
                HOperatorSet.TupleMean(hv_AllBottomRows, out hv_BtmMean);  //검사 포인트 평균값
                hv_BtmMinMaxAve = (hv_BtmMin.TupleConcat(hv_BtmMax)).TupleMean();   //검사 포인트 최대값,최소값의 중심값
                hv_BtmUpMean = ((hv_AllBottomRows.TupleSort()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최대값 평균 퍼센트의 평균값
                hv_BtmDnMean = (((hv_AllBottomRows.TupleSort()).TupleInverse()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최소값 평균 퍼센트의 평균값

                //거리 계산
                HOperatorSet.DistancePp(hv_TopMax, 100, hv_BtmMin, 100, out hv_DisMin);
                HOperatorSet.DistancePp(hv_TopMin, 100, hv_BtmMax, 100, out hv_DisMax);
                HOperatorSet.DistancePp(hv_TopMean, 100, hv_BtmMean, 100, out hv_DisMean);
                HOperatorSet.DistancePp(hv_TopMinMaxAve, 100, hv_BtmMinMaxAve, 100, out hv_DisMinMaxAve);
                HOperatorSet.DistancePp(hv_TopUpMean, 100, hv_BtmDnMean, 100, out hv_DisMaxAve);
                HOperatorSet.DistancePp(hv_TopDnMean, 100, hv_BtmUpMean, 100, out hv_DisMinAve);

                if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Min) {
                    hv_TopResult = hv_TopMax;
                    hv_BtmResult = hv_BtmMin;
                }
                else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Max) {
                    hv_TopResult = hv_TopMin;
                    hv_BtmResult = hv_BtmMax;
                }
                else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Mean) {
                    hv_TopResult = hv_TopMinMaxAve;
                    hv_BtmResult = hv_BtmMinMaxAve;
                }
                else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.MaxMean) {
                    hv_TopResult = hv_TopUpMean;
                    hv_BtmResult = hv_BtmDnMean;
                }
                else {
                    hv_TopResult = hv_TopDnMean;
                    hv_BtmResult = hv_BtmUpMean;
                }

                hv_TopResultRow = hv_TopResult;
                hv_TopResultCol = hv_AllTopCols.TupleSelect(hv_IndicesTop.TupleSelect((new HTuple(hv_IndicesTop.TupleLength())) - 1));
                hv_BottomResultRow = hv_BtmResult;
                hv_BottomResultCol = hv_AllBottomCols.TupleSelect(hv_IndicesBottom.TupleSelect(0));
                ho_TopResultCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_TopResultCross, hv_TopResultRow, hv_TopResultCol, 15, (new HTuple(45)).TupleRad());
                ho_BottomResultCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_BottomResultCross, hv_BottomResultRow, hv_BottomResultCol, 15, (new HTuple(45)).TupleRad());
                HOperatorSet.DistancePp(hv_TopResultRow, 100, hv_BottomResultRow, 100, out hv_ResultDistance);
                HOperatorSet.DistancePp(hv_Height / 2, 100, hv_TopResultRow + (hv_ResultDistance / 2), 100, out hv_CenterOffset);

                // 결과값!
                centerOffset = Math.Round((double)(hv_CenterOffset.TupleReal()), 5);
                kerfSize = Math.Round((double)(hv_ResultDistance.TupleReal()), 5);
                VISION_.Data[inumber].kerfTopMin = hv_TopMin;
                VISION_.Data[inumber].kerfTopMax = hv_TopMax;
                VISION_.Data[inumber].kerfTopMean = hv_TopMean;
                VISION_.Data[inumber].kerfTopMinMaxMean = hv_TopMinMaxAve;
                VISION_.Data[inumber].kerfTopUpMean = hv_TopUpMean;
                VISION_.Data[inumber].kerfTopDnMean = hv_TopDnMean;
                VISION_.Data[inumber].kerfBottomMin = hv_BtmMin;
                VISION_.Data[inumber].kerfBottomMax = hv_BtmMax;
                VISION_.Data[inumber].kerfBottomMean = hv_BtmMean;
                VISION_.Data[inumber].kerfBottomMinMaxMean = hv_BtmMinMaxAve;
                VISION_.Data[inumber].kerfBottomUpMean = hv_BtmUpMean;
                VISION_.Data[inumber].kerfBottomDnMean = hv_BtmDnMean;
                VISION_.Data[inumber].kerfMinSize = Math.Round((double)(hv_DisMin * pixelmm), 4); //Math.Round(minSize, 3);
                VISION_.Data[inumber].kerfMaxSize = Math.Round((double)(hv_DisMax * pixelmm), 4);
                VISION_.Data[inumber].kerfMean = Math.Round((double)(hv_DisMean * pixelmm), 4);
                VISION_.Data[inumber].kerfMinMaxMean = Math.Round((double)(hv_DisMinMaxAve * pixelmm), 4);
                VISION_.Data[inumber].kerfMaxMean = Math.Round((double)(hv_DisMaxAve * pixelmm), 4);
                VISION_.Data[inumber].kerfMinMean = Math.Round((double)(hv_DisMinAve * pixelmm), 4);

                //OPTION MIN/MAX 폭의 중간 값으로 디스플레이하려고! 22.0915 HK.PARK
                //if (prMODEL[PR.KerfMeasurePoint] == (int)eKERF.MEAN){
                //    iMANUAL.dRESULT = VISION_.Data[inumber].kerfMinSize + ((VISION_.Data[inumber].kerfMaxSize - VISION_.Data[inumber].kerfMinSize) / 2);
                //    VISION_.Data[inumber].kerfSize = iMANUAL.dRESULT;
                //}
                //else{
                VISION_.Data[inumber].kerfSize = Math.Truncate((kerfSize * pixelmm) * 1000) / 1000; //Math.Round(kerfSize * pixelmm, 3);
                //}

                VISION_.Data[inumber].kerfCenterOffset = Math.Truncate((centerOffset * pixelmm) * 1000) / 1000; //Math.Round(centerOffset * pixelmm, 3);

                //측정된 모든 포인트, 라인 디스플레이
                ho_AllTopCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_AllTopCross, hv_AllTopRows, hv_AllTopCols, 6, 0);
                ho_AllBottomCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_AllBottomCross, hv_AllBottomRows, hv_AllBottomCols, 6, 0);
                ho_Center.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Center, hv_Height / 2, hv_Width / 2, 20, 0);
                ho_DistanceCenter.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_DistanceCenter, hv_TopResultRow + (hv_ResultDistance / 2), hv_Width / 2, 20, 0);
                ho_TopLine.Dispose();
                HOperatorSet.GenRegionLine(out ho_TopLine, hv_TopResultRow, 0, hv_TopResultRow, hv_Width);
                ho_BottomLine.Dispose();
                HOperatorSet.GenRegionLine(out ho_BottomLine, hv_BottomResultRow, 0, hv_BottomResultRow, hv_Width);
                ho_KerfCenterLine.Dispose();
                HOperatorSet.GenRegionLine(out ho_KerfCenterLine, hv_TopResultRow + (hv_ResultDistance / 2), 0, hv_TopResultRow + (hv_ResultDistance / 2), hv_Width);

                for (int i = 0; i < 3; i++) {
#if _HALCON_12
                    if (i == 1) hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconID;
                    if (i == 2)  hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconID;
#else
                    if (i == 1) hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconWindow;
                    if (i == 2) hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconWindow;
#endif
                    HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_Height - 1, hv_Width - 1);
                    HOperatorSet.DispObj(ho_Image, hv_WindowHandle);
                    HOperatorSet.SetDraw(hv_WindowHandle, "margin");
                    HOperatorSet.SetLineWidth(hv_WindowHandle, 1);
                    HOperatorSet.SetColor(hv_WindowHandle, "green");
                    HOperatorSet.DispObj(ho_AllTopCross, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_AllBottomCross, hv_WindowHandle);
                    HOperatorSet.SetColor(hv_WindowHandle, "blue");
                    HOperatorSet.SetLineWidth(hv_WindowHandle, 2);
                    HOperatorSet.DispObj(ho_TopLine, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_BottomLine, hv_WindowHandle);
                    HOperatorSet.SetColor(hv_WindowHandle, "red");
                    //HOperatorSet.DispObj(ho_TopResultCross, hv_WindowHandle);
                    //HOperatorSet.DispObj(ho_BottomResultCross, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_DistanceCenter, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_KerfCenterLine, hv_WindowHandle);
                    HOperatorSet.SetLineWidth(hv_WindowHandle, 1);
                    HOperatorSet.SetColor(hv_WindowHandle, "yellow");
                    HOperatorSet.DispObj(ho_Center, hv_WindowHandle);

                    HOperatorSet.SetColor(hv_WindowHandle, "blue");
#if _HALCON_12
                    HOperatorSet.SetFont(hv_WindowHandle, "-Arial-20-*-*-*-*-1-");
#else
                    HOperatorSet.SetFont(hv_WindowHandle, "Tahoma-Bold-15");
#endif
                    HOperatorSet.SetTposition(hv_WindowHandle, 10, 10);
                    HOperatorSet.WriteString(hv_WindowHandle, "CenterOffsetY : " + VISION_.Data[inumber].kerfCenterOffset);
                    HOperatorSet.SetTposition(hv_WindowHandle, 70, 10);
                    HOperatorSet.WriteString(hv_WindowHandle, "KerfSize : " + VISION_.Data[inumber].kerfSize);
                    HOperatorSet.SetFont(hv_WindowHandle, hv_Font);
                }
                C.Cam.Grab_Live_reserve(100);
                if (Math.Abs(VISION_.Data[inumber].kerfSize - BLADE_.Data[(int)eSpindle.Sp1].Thickness) > CMC.Is[CMC.kerfMeasureSpec]) {
                    CStr.Is[CStr.KerfErrMessage] = MCLanguage == (int)eLanguage.Korea ? "커프 폭 스팩 오버 되었습니다 ! " + ETC.NewLine + "(SPE : " + BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString() + " +/- " + VISION_.Data[inumber].kerfSize.ToString() + " = " + VISION_.Data[inumber].kerfSize.ToString() + ")" : "KERF SPEC OVER !" + ETC.NewLine + "(SPE : " + BLADE_.Data[(int)eSpindle.Sp1].Thickness.ToString() + " +/- " + VISION_.Data[inumber].kerfSize.ToString() + " = " + VISION_.Data[inumber].kerfSize.ToString() + ")";
                    return false;
                }
                return true;
            }
            catch (HalconException HDevExpDefaultException) {
                C.Cam.Grab_Live_reserve(100);
                LogWR_.SaveLogException("KerfCheckOld Fail", HDevExpDefaultException);
                CStr.Is[CStr.KerfErrMessage] = MCLanguage == (int)eLanguage.Korea ? "할콘 버그 발생 하였습니다." + ETC.NewLine + HDevExpDefaultException.Message : "HALCON KERF LINE FIND BUG !" + ETC.NewLine + HDevExpDefaultException.Message;
                #region >>Halcon Variables Dispose
                /*
                ho_Image.Dispose();
                ho_ROI_0.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionClosing.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_SortedRegions.Dispose();
                ho_Rectangle2.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionDilation1.Dispose();
                ho_Rectangle.Dispose();
                ho_RegionErosion.Dispose();
                ho_RegionDilation.Dispose();
                ho_Partitioned.Dispose();
                ho_ObjectSelected1.Dispose();
                ho_Partitioned1.Dispose();
                ho_Rectangle1.Dispose();
                ho_ObjectSelected2.Dispose();
                ho_Partitioned2.Dispose();
                ho_TopResultCross.Dispose();
                ho_BottomResultCross.Dispose();
                ho_AllTopCross.Dispose();
                ho_AllBottomCross.Dispose();
                ho_Center.Dispose();
                ho_DistanceCenter.Dispose();
                ho_TopLine.Dispose();
                ho_BottomLine.Dispose();
                */
                #endregion <<Halcon Variables Dispose
                return false;
            }
            finally {
                #region >>Halcon Variables Dispose
                ho_Image.Dispose();
                ho_ROI_0.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionClosing.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_SortedRegions.Dispose();
                ho_Rectangle2.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionDilation1.Dispose();
                ho_Rectangle.Dispose();
                ho_RegionErosion.Dispose();
                ho_RegionDilation.Dispose();
                ho_Partitioned.Dispose();
                ho_ObjectSelected1.Dispose();
                ho_Partitioned1.Dispose();
                ho_Rectangle1.Dispose();
                ho_ObjectSelected2.Dispose();
                ho_Partitioned2.Dispose();
                ho_TopResultCross.Dispose();
                ho_BottomResultCross.Dispose();
                ho_AllTopCross.Dispose();
                ho_AllBottomCross.Dispose();
                ho_Center.Dispose();
                ho_DistanceCenter.Dispose();
                ho_TopLine.Dispose();
                ho_BottomLine.Dispose();
                ho_KerfCenterLine.Dispose();
                #endregion <<Halcon Variables Dispose
            }
        }

        static public bool KerfCheckMetrology(int inumber) { //0331.23 JWY
            int ch = 0;
            double pixelmm = 0.0, centerOffset = 0.0, kerfSize = 0.0;

            #region >>Halcon Variables
            // Local iconic variables 
            HObject ho_Image = null, ho_ImaAmp = null, ho_ImaDir = null;
            HObject ho_Region = null, ho_RegionClosing = null, ho_RegionOpening = null;
            HObject ho_BinImage = null, ho_Box_Contours = null, ho_Cross = null;
            HObject ho_BtmResultPoint = null, ho_BtmResultLine = null, ho_Box_Contours2 = null, ho_Cross2 = null;
            HObject ho_TopResultPoint = null, ho_TopResultLine = null;
            HObject ho_CenterPoint = null, ho_KerfCenterPoint = null, ho_KerfCenterLine = null;
            HObject ho_EdgeAmplitude = null, ho_ImageScaled = null;
            HObject ho_ImageBandpass = null, ho_Lines = null, ho_ConnectedRegions = null, ho_ObjectSelected = null;

            // Local control variables 
            HTuple hv_ImageFiles = new HTuple(), hv_MeasureLength1 = new HTuple();
            HTuple hv_MeasureLength2 = new HTuple(), hv_SamplingStep = new HTuple();
            HTuple hv_MeasureThreshold = new HTuple(), hv_MeasureSmoothing = new HTuple();
            HTuple hv_KerfToleranceMin = new HTuple(), hv_kerfToleranceMax = new HTuple();
            HTuple hv_i = new HTuple(), hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_BtmRow1 = new HTuple(), hv_BtmCol1 = new HTuple();
            HTuple hv_BtmRow2 = new HTuple(), hv_BtmCol2 = new HTuple();
            HTuple hv_TopRow1 = new HTuple(), hv_TopCol1 = new HTuple();
            HTuple hv_TopRow2 = new HTuple(), hv_TopCol2 = new HTuple();
            HTuple hv_WindowHandle = new HTuple();
            HTuple hv_Index1 = new HTuple(), hv_MetrologyHandle = new HTuple();
            HTuple hv_Index = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_Number = new HTuple();
            HTuple hv_Length = new HTuple();
            HTuple hv_MetrologyHandle2 = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Number1 = new HTuple();
            HTuple hv_Length2 = new HTuple();
            HTuple hv_MmPp = new HTuple();

            HTuple hv_SortingPercent = new HTuple();
            HTuple hv_TopMin = new HTuple(), hv_TopMax = new HTuple(), hv_TopMean = new HTuple(), hv_TopMinMaxAve = new HTuple(), hv_TopUpMean = new HTuple(), hv_TopDnMean = new HTuple();
            HTuple hv_BtmMin = new HTuple(), hv_BtmMax = new HTuple(), hv_BtmMean = new HTuple(), hv_BtmMinMaxAve = new HTuple(), hv_BtmUpMean = new HTuple(), hv_BtmDnMean = new HTuple();
            HTuple hv_DisMin = new HTuple(), hv_DisMax = new HTuple(), hv_DisMean = new HTuple(), hv_DisMinMaxAve = new HTuple(), hv_DisMaxAve = new HTuple(), hv_DisMinAve = new HTuple();
            HTuple hv_TopResult = new HTuple(), hv_BtmResult = new HTuple();

            HTuple hv_IndicesTop = new HTuple(), hv_IndicesBtm = new HTuple(), hv_TopResultRow = new HTuple();
            HTuple hv_TopResultCol = new HTuple(), hv_BottomResultRow = new HTuple();
            HTuple hv_BottomResultCol = new HTuple(), hv_ResultDistance = new HTuple();
            HTuple hv_CenterOffset = new HTuple(); HTuple hv_Font = new HTuple();

            HObject ho_TopResultCross = null, ho_BottomResultCross = null;

            HObject ho_AllTopCross = null, ho_AllBottomCross = null, ho_Center = null;
            HObject ho_DistanceCenter = null, ho_TopLine = null, ho_BottomLine = null;

            HTuple hv_MinSize = new HTuple(), hv_KerfSize = new HTuple();
            HTuple hv_MaxSiz = new HTuple();
            HTuple hv_Ave = new HTuple();
            HTuple hv_KerfCenter = new HTuple();
            HTuple hv_Exception = new HTuple();
            HTuple hv_Min = new HTuple(), hv_Max = new HTuple(), hv_Range = new HTuple();
            HTuple hv_Area = new HTuple(), hv_Row = new HTuple(), hv_Column = new HTuple(), hv_Indices = new HTuple(), hv_Inverted = new HTuple();


            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_ImaAmp);
            HOperatorSet.GenEmptyObj(out ho_ImaDir);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_BinImage);
            HOperatorSet.GenEmptyObj(out ho_Box_Contours);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_BtmResultPoint);
            HOperatorSet.GenEmptyObj(out ho_BtmResultLine);
            HOperatorSet.GenEmptyObj(out ho_Box_Contours2);
            HOperatorSet.GenEmptyObj(out ho_Cross2);
            HOperatorSet.GenEmptyObj(out ho_TopResultPoint);
            HOperatorSet.GenEmptyObj(out ho_TopResultLine);
            HOperatorSet.GenEmptyObj(out ho_CenterPoint);
            HOperatorSet.GenEmptyObj(out ho_KerfCenterPoint);
            HOperatorSet.GenEmptyObj(out ho_KerfCenterLine);
            HOperatorSet.GenEmptyObj(out ho_EdgeAmplitude);
            HOperatorSet.GenEmptyObj(out ho_ImageScaled);

            HOperatorSet.GenEmptyObj(out ho_TopResultCross);
            HOperatorSet.GenEmptyObj(out ho_BottomResultCross);

            HOperatorSet.GenEmptyObj(out ho_AllTopCross);
            HOperatorSet.GenEmptyObj(out ho_AllBottomCross);
            HOperatorSet.GenEmptyObj(out ho_Center);
            HOperatorSet.GenEmptyObj(out ho_DistanceCenter);
            HOperatorSet.GenEmptyObj(out ho_TopLine);
            HOperatorSet.GenEmptyObj(out ho_BottomLine);
            HOperatorSet.GenEmptyObj(out ho_ImageBandpass);
            HOperatorSet.GenEmptyObj(out ho_Lines);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
            #endregion <<Halcon Variables
            KerfLight(inumber);

            //C.Cam.Grab_Live(false);
            VISION_.Data[inumber].Live = false;
            VISION_.Data[inumber].Grab = false;
            C.Cam.Get_image(inumber);
            ho_Image = VISION_.GrabImage[inumber];
            hv_WindowHandle = VISION_.Data[inumber].WindowsHandle;
            hv_Height = VISION_.Data[inumber].ImageHeight;
            hv_Width = VISION_.Data[inumber].ImageWidth;
            pixelmm = VISION_.Data[inumber].FovY / (double)hv_Height;

            RecipetoSetting_ChChange(ch);
            hv_MeasureLength1 = CMD.Is[CMD.KerfMeasureHeight];  //측정 Height
            hv_MeasureLength2 = CMD.Is[CMD.KerfMeasureWidth];   //측정 Width
            hv_SamplingStep = 10;
            hv_MeasureThreshold = CMD.Is[CMD.KerfMeasureThreshold];
            hv_MeasureSmoothing = 5.5;

#if _HALCON_12
#else
            hv_BtmRow1.Dispose();
            hv_BtmCol1.Dispose();
            hv_BtmRow2.Dispose();
            hv_BtmCol2.Dispose();

            hv_TopRow1.Dispose();
            hv_TopCol1.Dispose();
            hv_TopRow2.Dispose();
            hv_TopCol2.Dispose();
#endif

            // Bottom ROI
            hv_BtmRow1 = hv_Height / 2;
            hv_BtmRow2 = hv_Height / 2;
            if (VISION_.Data[inumber].KerfCheck.SizeX == 0) {
                hv_BtmCol1 = (hv_Width / 2) - 50;
                hv_BtmCol2 = (hv_Width / 2) + 50;
            }
            else {
                hv_BtmCol1 = (hv_Width / 2) - (VISION_.Data[inumber].KerfCheck.SizeX / 2);
                hv_BtmCol2 = (hv_Width / 2) + (VISION_.Data[inumber].KerfCheck.SizeX / 2);
            }

            // Top ROI
            hv_TopRow1 = hv_Height / 2;
            hv_TopRow2 = hv_Height / 2;
            if (VISION_.Data[inumber].KerfCheck.SizeX == 0) {
                hv_TopCol1 = (hv_Width / 2) + 50;
                hv_TopCol2 = (hv_Width / 2) - 50;
            }
            else {
                hv_TopCol1 = (hv_Width / 2) + (VISION_.Data[inumber].KerfCheck.SizeX / 2);
                hv_TopCol2 = (hv_Width / 2) - (VISION_.Data[inumber].KerfCheck.SizeX / 2);
            }

            try {
                HOperatorSet.GetFont(hv_WindowHandle, out hv_Font);

#if _HALCON_12
#else
                hv_Min.Dispose();   // 22.0830 HK.PARK
                hv_Max.Dispose();   // 22.0830 HK.PARK
                hv_Range.Dispose(); // 22.0830 HK.PARK
#endif
                // 이미지 필터링
                /*
                HOperatorSet.SobelAmp(ho_Image, out ho_EdgeAmplitude, "sum_abs", 3);
                HOperatorSet.MinMaxGray(ho_EdgeAmplitude, ho_EdgeAmplitude, 0, out hv_Min, out hv_Max, out hv_Range);
                Scale_image_range(ho_EdgeAmplitude, out ho_ImageScaled, hv_Min, hv_Max);
                HOperatorSet.Threshold(ho_ImageScaled, out ho_Region, 30, 255);
                HOperatorSet.ClosingCircle(ho_Region, out ho_RegionClosing, 20);
                HOperatorSet.RegionToBin(ho_RegionClosing, out ho_BinImage, 200, 50, hv_Width, hv_Height);
                */
                HOperatorSet.BandpassImage(ho_Image, out ho_ImageBandpass, "lines");
                HOperatorSet.Threshold(ho_ImageBandpass, out ho_Lines, 150, 255);
                HOperatorSet.ClosingRectangle1(ho_Lines, out ho_RegionClosing, 50, 10);
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions);
                HOperatorSet.AreaCenter(ho_ConnectedRegions, out hv_Area, out hv_Row, out hv_Column);
                HOperatorSet.TupleSortIndex(hv_Area, out hv_Indices);
                HOperatorSet.TupleInverse(hv_Indices, out hv_Inverted);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_ObjectSelected, (hv_Inverted.TupleSelectRange(0, 1)) + 1);
                }
                HOperatorSet.RegionToBin(ho_ObjectSelected, out ho_BinImage, 200, 50, hv_Width, hv_Height);

                //라인 유형의 계측 개체를 계측 모델에 추가, 직사각형 측정영역 준비
                for (hv_Index1 = 0; (int)hv_Index1 <= 1000; hv_Index1 = (int)hv_Index1 + 1) {
                    HTuple ExpTmpLocalVar_BottomBeginRow = (hv_BtmRow1 + hv_Index1) + 10;
                    if (ExpTmpLocalVar_BottomBeginRow >= hv_Height) break;
#if _HALCON_12
#else
                    hv_BtmRow1.Dispose();
                    hv_BtmRow2.Dispose();
                    hv_MetrologyHandle.Dispose();
                    hv_Index.Dispose();
#endif
                    hv_BtmRow1 = ExpTmpLocalVar_BottomBeginRow.Clone();
                    HTuple ExpTmpLocalVar_BottomEndRow = (hv_BtmRow2 + hv_Index1) + 10;
                    hv_BtmRow2 = ExpTmpLocalVar_BottomEndRow.Clone();

                    //계측모델의 측정 영역 내부 가장자리를 찾고 결과 가장자리 위치에 맞춤(최적으로) <Bottom Line>
                    HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle,
                        hv_BtmRow1, hv_BtmCol1, hv_BtmRow2, hv_BtmCol2, hv_MeasureLength1, hv_MeasureLength2,
                        hv_MeasureSmoothing, hv_MeasureThreshold, "measure_distance", hv_SamplingStep, out hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", "positive");
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select", "first");
                    HOperatorSet.ApplyMetrologyModel(ho_BinImage, hv_MetrologyHandle);

                    //결과 윤곽 추출
                    ho_Box_Contours.Dispose();
#if _HALCON_12
#else
                    hv_Row2.Dispose();
                    hv_Column2.Dispose();
                    hv_Number.Dispose();
                    hv_Length.Dispose();
#endif
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_Box_Contours, hv_MetrologyHandle, "all", "all", out hv_Row2, out hv_Column2);
                    if (hv_MetrologyHandle != null) HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                    HOperatorSet.CountObj(ho_Box_Contours, out hv_Number);
                    HOperatorSet.TupleLength(hv_Row2, out hv_Length);
                    if ((int)(new HTuple(((hv_Number * 0.7)).TupleLess(hv_Length))) != 0) {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_Row2, hv_Column2, 6, 0.785398);
#if _HALCON_12
#else
                        ho_BtmResultPoint.Dispose();
                        ho_BtmResultLine.Dispose();
#endif
                        if (CMD.Is[CMD.KerfMinMaxAvePesent] <= 0) hv_SortingPercent = (new HTuple(((new HTuple(hv_Row2.TupleLength())) - 1) * 0.1)).TupleInt();
                        else if (CMD.Is[CMD.KerfMinMaxAvePesent] >= 90) hv_SortingPercent = (new HTuple(((new HTuple(hv_Row2.TupleLength())) - 1) * 0.9)).TupleInt();
                        else hv_SortingPercent = (new HTuple(((new HTuple(hv_Row2.TupleLength())) - 1) * (CMD.Is[CMD.KerfMinMaxAvePesent] / 100))).TupleInt();
                        HOperatorSet.TupleMax(hv_Row2, out hv_BtmMax);    //검사 포인트 최대값
                        HOperatorSet.TupleMin(hv_Row2, out hv_BtmMin);    //검사 포인트 최소값
                        HOperatorSet.TupleMean(hv_Row2, out hv_BtmMean);  //검사 포인트 평균값
                        hv_BtmMinMaxAve = (hv_BtmMin.TupleConcat(hv_BtmMax)).TupleMean();   //검사 포인트 최대값,최소값의 중심값
                        hv_BtmUpMean = ((hv_Row2.TupleSort()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최대값 평균 퍼센트의 평균값
                        hv_BtmDnMean = (((hv_Row2.TupleSort()).TupleInverse()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최소값 평균 퍼센트의 평균값
                        HOperatorSet.TupleSortIndex(hv_Row2, out hv_IndicesBtm);

                        if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Min) hv_BtmResult = hv_BtmMin;
                        else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Max) hv_BtmResult = hv_BtmMax;
                        else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Mean) hv_BtmResult = hv_BtmMean;
                        else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.MaxMean) hv_BtmResult = hv_BtmDnMean;
                        else hv_BtmResult = hv_BtmUpMean;

                        HOperatorSet.GenCrossContourXld(out ho_BtmResultPoint, hv_BtmResult, hv_Column2.TupleSelect(0), 20, 0.785398);
                        HOperatorSet.GenRegionLine(out ho_BtmResultLine, hv_BtmResult, 0, hv_Row2.TupleSelect(0), hv_Width);
                        break;
                    }
                }
                if (hv_Number * 0.7 > hv_Length) {
                    for (int k = 0; k < 3; k++) {
#if _HALCON_12
                        if (k == 1) hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconID;
                        if (k == 2) hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconID;
#else
                        if (k == 1) hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconWindow;
                        if (k == 2) hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconWindow;
#endif
                        HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_Height - 1, hv_Width - 1);
                        HOperatorSet.DispObj(VISION_.GrabImage[inumber], hv_WindowHandle);
                        HOperatorSet.SetColor(hv_WindowHandle, "red");
#if _HALCON_12
                    	HOperatorSet.SetFont(hv_WindowHandle, "-Arial-20-*-*-*-*-1-");
#else
                        HOperatorSet.SetFont(hv_WindowHandle, "Tahoma-Bold-15");
#endif
                        HOperatorSet.SetTposition(hv_WindowHandle, 10, 10);
                        HOperatorSet.WriteString(hv_WindowHandle, "커프 측정 실패");
                        HOperatorSet.SetFont(hv_WindowHandle, hv_Font);
                    }
                    return false;
                }

                for (hv_Index1 = 0; (int)hv_Index1 <= 1000; hv_Index1 = (int)hv_Index1 + 1) {
                    HTuple ExpTmpLocalVar_TopBeginRow = (hv_TopRow1 - hv_Index1) - 10;
                    if (ExpTmpLocalVar_TopBeginRow <= 1) break;
#if _HALCON_12
#else
                    hv_TopRow1.Dispose();
                    hv_TopRow2.Dispose();
                    hv_MetrologyHandle2.Dispose();
                    hv_Index.Dispose();
#endif
                    hv_TopRow1 = ExpTmpLocalVar_TopBeginRow.Clone();
                    HTuple ExpTmpLocalVar_TopEndRow = (hv_TopRow2 - hv_Index1) - 10;
                    hv_TopRow2 = ExpTmpLocalVar_TopEndRow.Clone();

                    //계측모델의 측정 영역 내부 가장자리를 찾고 결과 가장자리 위치에 맞춤(최적으로) <Top Line>
                    HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle2);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle2, hv_Width, hv_Height);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle2,
                        hv_TopRow1, hv_TopCol1, hv_TopRow2, hv_TopCol2, hv_MeasureLength1, hv_MeasureLength2,
                        hv_MeasureSmoothing, hv_MeasureThreshold, "measure_distance", hv_SamplingStep, out hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle2, "all", "measure_transition", "positive");
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle2, hv_Index, "measure_select", "first");
                    HOperatorSet.ApplyMetrologyModel(ho_BinImage, hv_MetrologyHandle2);

                    //결과 윤곽 추출
                    ho_Box_Contours2.Dispose();
#if _HALCON_12
#else
                    hv_Row1.Dispose();
                    hv_Column1.Dispose();
                    hv_Number1.Dispose();
                    hv_Length2.Dispose();
#endif
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_Box_Contours2, hv_MetrologyHandle2, "all", "all", out hv_Row1, out hv_Column1);
                    if (hv_MetrologyHandle2 != null) HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle2);
                    HOperatorSet.CountObj(ho_Box_Contours2, out hv_Number1);
                    HOperatorSet.TupleLength(hv_Row1, out hv_Length2);
                    if ((int)(new HTuple(((hv_Number1 * 0.7)).TupleLess(hv_Length2))) != 0) {
                        ho_Cross2.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross2, hv_Row1, hv_Column1, 6, 0.785398);
#if _HALCON_12
#else
                        ho_TopResultPoint.Dispose();
                        ho_TopResultLine.Dispose();
#endif
                        if (CMD.Is[CMD.KerfMinMaxAvePesent] <= 0) hv_SortingPercent = (new HTuple(((new HTuple(hv_Row1.TupleLength())) - 1) * 0.1)).TupleInt();
                        else if (CMD.Is[CMD.KerfMinMaxAvePesent] >= 90) hv_SortingPercent = (new HTuple(((new HTuple(hv_Row1.TupleLength())) - 1) * 0.9)).TupleInt();
                        else hv_SortingPercent = (new HTuple(((new HTuple(hv_Row1.TupleLength())) - 1) * (CMD.Is[CMD.KerfMinMaxAvePesent] / 100))).TupleInt();
                        HOperatorSet.TupleMax(hv_Row1, out hv_TopMax);    //검사 포인트 최대값
                        HOperatorSet.TupleMin(hv_Row1, out hv_TopMin);    //검사 포인트 최소값
                        HOperatorSet.TupleMean(hv_Row1, out hv_TopMean);  //검사 포인트 평균값
                        hv_TopMinMaxAve = (hv_TopMin.TupleConcat(hv_TopMax)).TupleMean();   //검사 포인트 최대값,최소값의 중심값
                        hv_TopUpMean = ((hv_Row1.TupleSort()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최대값 평균 퍼센트의 평균값
                        hv_TopDnMean = (((hv_Row1.TupleSort()).TupleInverse()).TupleSelectRange(0, hv_SortingPercent)).TupleMean(); //검사 포인트 최소값 평균 퍼센트의 평균값
                        HOperatorSet.TupleSortIndex(hv_Row1, out hv_IndicesTop);

                        if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Min) hv_TopResult = hv_TopMin;
                        else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Max) hv_TopResult = hv_TopMax;
                        else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.Mean) hv_TopResult = hv_TopMean;
                        else if (CMD.Is[CMD.KerfMeasurePoint] == (int)eKERF.MaxMean) hv_TopResult = hv_TopDnMean;
                        else hv_TopResult = hv_TopUpMean;

                        HOperatorSet.GenCrossContourXld(out ho_TopResultPoint, hv_TopResult, hv_Column1.TupleSelect(0), 20, 0.785398);
                        HOperatorSet.GenRegionLine(out ho_TopResultLine, hv_TopResult, 0, hv_TopResult, hv_Width);
                        break;
                    }
                }
                if (hv_Number1 * 0.7 > hv_Length2) {
                    for (int k = 0; k < 3; k++) {
#if _HALCON_12
                        if (k == 1) hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconID;
                        if (k == 2) hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconID;
#else
                        if (k == 1) hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconWindow;
                        if (k == 2) hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconWindow;
#endif
                        HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_Height - 1, hv_Width - 1);
                        HOperatorSet.DispObj(VISION_.GrabImage[inumber], hv_WindowHandle);
                        HOperatorSet.SetColor(hv_WindowHandle, "red");
#if _HALCON_12
                    	HOperatorSet.SetFont(hv_WindowHandle, "-Arial-20-*-*-*-*-1-");
#else
                        HOperatorSet.SetFont(hv_WindowHandle, "Tahoma-Bold-15");
#endif
                        HOperatorSet.SetTposition(hv_WindowHandle, 10, 10);
                        HOperatorSet.WriteString(hv_WindowHandle, "커프 측정 실패");
                        HOperatorSet.SetFont(hv_WindowHandle, hv_Font);
                    }
                    return false;
                }

                //거리 계산
                HOperatorSet.DistancePp(hv_TopMax, 100, hv_BtmMin, 100, out hv_DisMin);
                HOperatorSet.DistancePp(hv_TopMin, 100, hv_BtmMax, 100, out hv_DisMax);
                HOperatorSet.DistancePp(hv_TopMean, 100, hv_BtmMean, 100, out hv_DisMean);
                HOperatorSet.DistancePp(hv_TopMinMaxAve, 100, hv_BtmMinMaxAve, 100, out hv_DisMinMaxAve);
                HOperatorSet.DistancePp(hv_TopUpMean, 100, hv_BtmDnMean, 100, out hv_DisMaxAve);
                HOperatorSet.DistancePp(hv_TopDnMean, 100, hv_BtmUpMean, 100, out hv_DisMinAve);

                hv_TopResultRow = hv_TopResult;
                hv_TopResultCol = hv_Column1.TupleSelect(hv_IndicesTop.TupleSelect((new HTuple(hv_IndicesTop.TupleLength())) - 1));
                hv_BottomResultRow = hv_BtmResult;
                hv_BottomResultCol = hv_Column2.TupleSelect(hv_IndicesBtm.TupleSelect(0));
                ho_TopResultCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_TopResultCross, hv_TopResultRow, hv_TopResultCol, 15, (new HTuple(45)).TupleRad());
                ho_BottomResultCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_BottomResultCross, hv_BottomResultRow, hv_BottomResultCol, 15, (new HTuple(45)).TupleRad());
                HOperatorSet.DistancePp(hv_TopResultRow, 100, hv_BottomResultRow, 100, out hv_ResultDistance);
                HOperatorSet.DistancePp(hv_Height / 2, 100, hv_TopResultRow + (hv_ResultDistance / 2), 100, out hv_CenterOffset);

                // 결과값!
                centerOffset = hv_CenterOffset.TupleReal();
                kerfSize = hv_ResultDistance.TupleReal();
                VISION_.Data[inumber].kerfTopMin = hv_TopMin;
                VISION_.Data[inumber].kerfTopMax = hv_TopMax;
                VISION_.Data[inumber].kerfTopMean = hv_TopMean;
                VISION_.Data[inumber].kerfTopMinMaxMean = hv_TopMinMaxAve;
                VISION_.Data[inumber].kerfTopUpMean = hv_TopUpMean;
                VISION_.Data[inumber].kerfTopDnMean = hv_TopDnMean;
                VISION_.Data[inumber].kerfBottomMin = hv_BtmMin;
                VISION_.Data[inumber].kerfBottomMax = hv_BtmMax;
                VISION_.Data[inumber].kerfBottomMean = hv_BtmMean;
                VISION_.Data[inumber].kerfBottomMinMaxMean = hv_BtmMinMaxAve;
                VISION_.Data[inumber].kerfBottomUpMean = hv_BtmUpMean;
                VISION_.Data[inumber].kerfBottomDnMean = hv_BtmDnMean;
                VISION_.Data[inumber].kerfMinSize = Math.Round((double)(hv_DisMin * pixelmm), 4); //Math.Round(minSize, 3);
                VISION_.Data[inumber].kerfMaxSize = Math.Round((double)(hv_DisMax * pixelmm), 4);
                VISION_.Data[inumber].kerfMean = Math.Round((double)(hv_DisMean * pixelmm), 4);
                VISION_.Data[inumber].kerfMinMaxMean = Math.Round((double)(hv_DisMinMaxAve * pixelmm), 4);
                VISION_.Data[inumber].kerfMaxMean = Math.Round((double)(hv_DisMaxAve * pixelmm), 4);
                VISION_.Data[inumber].kerfMinMean = Math.Round((double)(hv_DisMinAve * pixelmm), 4);
                VISION_.Data[inumber].kerfSize = Math.Truncate((kerfSize * pixelmm) * 1000) / 1000; //Math.Round(kerfSize * pixelmm, 3);
                VISION_.Data[inumber].kerfCenterOffset = Math.Truncate((centerOffset * pixelmm) * 1000) / 1000; //Math.Round(centerOffset * pixelmm, 3);

                //측정된 모든 포인트, 라인 디스플레이
                ho_AllTopCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_AllTopCross, hv_Row1, hv_Column1, 6, 0);
                ho_AllBottomCross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_AllBottomCross, hv_Row2, hv_Column2, 6, 0);
                ho_Center.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Center, hv_Height / 2, hv_Width / 2, 20, 0);
                ho_DistanceCenter.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_DistanceCenter, hv_TopResultRow + (hv_ResultDistance / 2), hv_Width / 2, 20, 0);
                ho_TopLine.Dispose();
                HOperatorSet.GenRegionLine(out ho_TopLine, hv_TopResultRow, 0, hv_TopResultRow, hv_Width);
                ho_BottomLine.Dispose();
                HOperatorSet.GenRegionLine(out ho_BottomLine, hv_BottomResultRow, 0, hv_BottomResultRow, hv_Width);
                ho_KerfCenterLine.Dispose();
                HOperatorSet.GenRegionLine(out ho_KerfCenterLine, hv_TopResultRow + (hv_ResultDistance / 2), 0, hv_TopResultRow + (hv_ResultDistance / 2), hv_Width);
                #region Display
                for (int k = 0; k < 3; k++) {
                    if (k == 1) {
#if _HALCON_12
						hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconID;
#else
                        hv_WindowHandle = F.Auto.hWindowDisplayKerf.HalconWindow;
#endif
                    }
                    if (k == 2) {
#if _HALCON_12
						hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconID;
#else
                        hv_WindowHandle = F.Operator.hWindowDisplayKerf.HalconWindow;
#endif
                    }
                    HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_Height - 1, hv_Width - 1);
                    HOperatorSet.DispObj(ho_Image, hv_WindowHandle);
                    HOperatorSet.SetDraw(hv_WindowHandle, "margin");
                    HOperatorSet.SetLineWidth(hv_WindowHandle, 1);
                    HOperatorSet.SetColor(hv_WindowHandle, "green");
                    HOperatorSet.DispObj(ho_AllTopCross, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_AllBottomCross, hv_WindowHandle);
                    HOperatorSet.SetColor(hv_WindowHandle, "blue");
                    HOperatorSet.SetLineWidth(hv_WindowHandle, 2);
                    HOperatorSet.DispObj(ho_TopLine, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_BottomLine, hv_WindowHandle);
                    HOperatorSet.SetColor(hv_WindowHandle, "red");
                    //HOperatorSet.DispObj(ho_TopResultCross, hv_WindowHandle);
                    //HOperatorSet.DispObj(ho_BottomResultCross, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_DistanceCenter, hv_WindowHandle);
                    HOperatorSet.DispObj(ho_KerfCenterLine, hv_WindowHandle);
                    HOperatorSet.SetLineWidth(hv_WindowHandle, 1);
                    HOperatorSet.SetColor(hv_WindowHandle, "yellow");
                    HOperatorSet.DispObj(ho_Center, hv_WindowHandle);

                    HOperatorSet.SetColor(hv_WindowHandle, "blue");
#if _HALCON_12
                    HOperatorSet.SetFont(hv_WindowHandle, "-Arial-20-*-*-*-*-1-");
#else
                    HOperatorSet.SetFont(hv_WindowHandle, "Tahoma-Bold-15");
#endif
                    HOperatorSet.SetTposition(hv_WindowHandle, 10, 10);
                    HOperatorSet.WriteString(hv_WindowHandle, "CenterOffsetY : " + VISION_.Data[inumber].kerfCenterOffset);
                    HOperatorSet.SetTposition(hv_WindowHandle, 70, 10);
                    HOperatorSet.WriteString(hv_WindowHandle, "KerfSize : " + VISION_.Data[inumber].kerfSize);
                    HOperatorSet.SetFont(hv_WindowHandle, hv_Font);
                }
                HOperatorSet.SetFont(hv_WindowHandle, hv_Font);
                #endregion
                C.Cam.Grab_Live_reserve(100);
                if (Math.Abs(VISION_.Data[inumber].kerfSize - BLADE_.Data[(int)eSpindle.Sp1].Thickness) > CMC.Is[CMC.kerfMeasureSpec]) return false;
                return true;
            }
            catch (HalconException HDevExpDefaultException) {
                C.Cam.Grab_Live_reserve(100);
                LogWR_.SaveLogException("", HDevExpDefaultException);
                CStr.Is[CStr.KerfErrMessage] = MCLanguage == (int)eLanguage.Korea ? "할콘 버그 발생 하였습니다." + ETC.NewLine + HDevExpDefaultException.Message : "HALCON KERF LINE FIND BUG !" + ETC.NewLine + HDevExpDefaultException.Message;
                return false;
            }

            finally {
                #region Dispose
                ho_Image.Dispose();
                ho_ImaAmp.Dispose();
                ho_ImaDir.Dispose();
                ho_Region.Dispose();
                ho_RegionClosing.Dispose();
                ho_RegionOpening.Dispose();
                ho_BinImage.Dispose();
                ho_Box_Contours.Dispose();
                ho_Cross.Dispose();
                ho_BtmResultPoint.Dispose();
                ho_BtmResultLine.Dispose();
                ho_Box_Contours2.Dispose();
                ho_Cross2.Dispose();
                ho_TopResultPoint.Dispose();
                ho_TopResultLine.Dispose();
                ho_CenterPoint.Dispose();
                ho_KerfCenterPoint.Dispose();
                ho_KerfCenterLine.Dispose();
#if _HALCON_12
#else
                hv_ImageFiles.Dispose();
                hv_MeasureLength1.Dispose();
                hv_MeasureLength2.Dispose();
                hv_SamplingStep.Dispose();
                hv_MeasureThreshold.Dispose();
                hv_MeasureSmoothing.Dispose();
                hv_KerfToleranceMin.Dispose();
                hv_kerfToleranceMax.Dispose();
                hv_i.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_BtmRow1.Dispose();
                hv_BtmCol1.Dispose();
                hv_BtmRow2.Dispose();
                hv_BtmCol2.Dispose();
                hv_TopRow1.Dispose();
                hv_TopCol1.Dispose();
                hv_TopRow2.Dispose();
                hv_TopCol2.Dispose();
                //hv_WindowHandle.Dispose();
                hv_Index1.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Number.Dispose();
                hv_Length.Dispose();
                hv_MetrologyHandle2.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Number1.Dispose();
                hv_Length2.Dispose();
                hv_TopMax.Dispose();
                hv_MmPp.Dispose();
                hv_MinSize.Dispose();
                hv_MaxSiz.Dispose();
                hv_KerfSize.Dispose();
                hv_KerfCenter.Dispose();
                hv_CenterOffset.Dispose();
                hv_Exception.Dispose();
#endif
                #endregion
            }
        }

        public static void ScreenCopy(int width, int height) {
            string strfilepath = PATH_.IMAGE + "Kerf.jpg";
            // 화면 크기만큼의 Bitmap 생성
            using (Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                // Bitmap 이미지 변경을 위해 Graphics 객체 생성
                using (Graphics gr = Graphics.FromImage(bmp))
                {
                    // 화면을 그대로 카피해서 Bitmap 메모리에 저장
                    gr.CopyFromScreen(4, 22, 0, 0, bmp.Size);
                }
                // Bitmap 데이타를 파일로 저장
                bmp.Save(strfilepath, System.Drawing.Imaging.ImageFormat.Jpeg);
            }
            F.Auto.VisionKerfImage(0, strfilepath);
        }

        static public void WriteImage(HObject ModelImage, int Cmanera) {
            if (!bManualVisionImeage) return;
            HObject ho_Image_COPY_INP_TMP;
            ho_Image_COPY_INP_TMP = ModelImage.CopyObj(1, -1);
            try {
                bManualVisionImeage = false;
                string Filepath = "";
                string s = "";
                s += string.Format("{0:00}", DateTime.Now.Hour) + "_" + string.Format("{0:00}", DateTime.Now.Minute)
                  + "_" + string.Format("{0:00}", DateTime.Now.Second) + "_" + string.Format("{0:00}", DateTime.Now.Millisecond);
                Filepath = LogWR_.GetDirNameDate(PATH_.LogImage) + s + "IMAGE" + Cmanera; //일별 폴더 생성 

                HOperatorSet.WriteImage(ModelImage, "jpg", 0, Filepath);
                ho_Image_COPY_INP_TMP.Dispose();
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                ho_Image_COPY_INP_TMP.Dispose();
                System.Diagnostics.Trace.WriteLine("modHALCON", "WriteImage" + Errnumber);
            }
        }

        static public void Scale_image_range(HObject ho_Image, out HObject ho_ImageScaled, HTuple hv_Min, HTuple hv_Max) {
            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];
            HObject ho_SelectedChannel = null, ho_LowerRegion = null;
            HObject ho_UpperRegion = null;
            HObject ho_Image_COPY_INP_TMP;
            ho_Image_COPY_INP_TMP = ho_Image.CopyObj(1, -1);
            HTuple hv_LowerLimit = new HTuple(), hv_UpperLimit = new HTuple();
            HTuple hv_Mult = null, hv_Add = null, hv_Channels = null;
            HTuple hv_Index = null, hv_MinGray = new HTuple(), hv_MaxGray = new HTuple();
            HTuple hv_Range = new HTuple();
            HTuple hv_Max_COPY_INP_TMP = hv_Max.Clone();
            HTuple hv_Min_COPY_INP_TMP = hv_Min.Clone();

            HOperatorSet.GenEmptyObj(out ho_ImageScaled);
            HOperatorSet.GenEmptyObj(out ho_SelectedChannel);
            HOperatorSet.GenEmptyObj(out ho_LowerRegion);
            HOperatorSet.GenEmptyObj(out ho_UpperRegion);

            try {
                if ((int)(new HTuple((new HTuple(hv_Min_COPY_INP_TMP.TupleLength())).TupleEqual(2))) != 0) {
                    hv_LowerLimit = hv_Min_COPY_INP_TMP.TupleSelect(1);
                    hv_Min_COPY_INP_TMP = hv_Min_COPY_INP_TMP.TupleSelect(0);
                }
                else hv_LowerLimit = 0.0;

                if ((int)(new HTuple((new HTuple(hv_Max_COPY_INP_TMP.TupleLength())).TupleEqual(2))) != 0) {
                    hv_UpperLimit = hv_Max_COPY_INP_TMP.TupleSelect(1);
                    hv_Max_COPY_INP_TMP = hv_Max_COPY_INP_TMP.TupleSelect(0);
                }
                else hv_UpperLimit = 255.0;

                hv_Mult = (((hv_UpperLimit - hv_LowerLimit)).TupleReal()) / (hv_Max_COPY_INP_TMP - hv_Min_COPY_INP_TMP);
                hv_Add = ((-hv_Mult) * hv_Min_COPY_INP_TMP) + hv_LowerLimit;
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ScaleImage(ho_Image_COPY_INP_TMP, out ExpTmpOutVar_0, hv_Mult,
                        hv_Add);
                    ho_Image_COPY_INP_TMP.Dispose();
                    ho_Image_COPY_INP_TMP = ExpTmpOutVar_0;
                }
                HOperatorSet.CountChannels(ho_Image_COPY_INP_TMP, out hv_Channels);
                HTuple end_val48 = hv_Channels;
                HTuple step_val48 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val48, step_val48); hv_Index = hv_Index.TupleAdd(step_val48)) {
                    ho_SelectedChannel.Dispose();
                    HOperatorSet.AccessChannel(ho_Image_COPY_INP_TMP, out ho_SelectedChannel, hv_Index);
                    HOperatorSet.MinMaxGray(ho_SelectedChannel, ho_SelectedChannel, 0, out hv_MinGray, out hv_MaxGray, out hv_Range);
                    ho_LowerRegion.Dispose();
                    HOperatorSet.Threshold(ho_SelectedChannel, out ho_LowerRegion, ((hv_MinGray.TupleConcat(hv_LowerLimit))).TupleMin(), hv_LowerLimit);
                    ho_UpperRegion.Dispose();
                    HOperatorSet.Threshold(ho_SelectedChannel, out ho_UpperRegion, hv_UpperLimit, ((hv_UpperLimit.TupleConcat(hv_MaxGray))).TupleMax());
                    {
                        HObject ExpTmpOutVar_0 = new HObject();
                        ExpTmpOutVar_0.Dispose();
                        HOperatorSet.PaintRegion(ho_LowerRegion, ho_SelectedChannel, out ExpTmpOutVar_0, hv_LowerLimit, "fill");
                        ho_SelectedChannel.Dispose();
                        ho_SelectedChannel = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0 = new HObject();
                        ExpTmpOutVar_0.Dispose();
                        HOperatorSet.PaintRegion(ho_UpperRegion, ho_SelectedChannel, out ExpTmpOutVar_0, hv_UpperLimit, "fill");
                        ho_SelectedChannel.Dispose();
                        ho_SelectedChannel = ExpTmpOutVar_0;
                    }
                    if ((int)(new HTuple(hv_Index.TupleEqual(1))) != 0) {
                        ho_ImageScaled.Dispose();
                        HOperatorSet.CopyObj(ho_SelectedChannel, out ho_ImageScaled, 1, 1);
                    }
                    else {
                        {
                            HObject ExpTmpOutVar_0 = new HObject();
                            ExpTmpOutVar_0.Dispose();
                            HOperatorSet.AppendChannel(ho_ImageScaled, ho_SelectedChannel, out ExpTmpOutVar_0);
                            ho_ImageScaled.Dispose();
                            ho_ImageScaled = ExpTmpOutVar_0;
                        }
                    }
                }
                ho_Image_COPY_INP_TMP.Dispose();
                ho_SelectedChannel.Dispose();
                ho_LowerRegion.Dispose();
                ho_UpperRegion.Dispose();
                return;
            }
            catch (HalconException HDevExpDefaultException) {
                ho_Image_COPY_INP_TMP.Dispose();
                ho_SelectedChannel.Dispose();
                ho_LowerRegion.Dispose();
                ho_UpperRegion.Dispose();

                throw HDevExpDefaultException;
            }
        }

        static public void Button_draw(HTuple WindowsID, int width, int Height) {
            if (VISION_.LicenseCheck == 0) return;
            HObject SquareRegion, ButtonRegion = null;
            HObject ExpTmpOutVar_0;
            HTuple Row1, Col1, Row2, Col2;
            int irow_offset, icol_offset;
            try {
                HOperatorSet.GenEmptyObj(out ButtonRegion);
                HOperatorSet.GenEmptyObj(out SquareRegion);
                HOperatorSet.SetColor(WindowsID, "green");
                HOperatorSet.SetDraw(WindowsID, "margin");

                VISION_.ButtonAreaInit(width, Height); // 버튼 영역 갱신 
                for (int i = 1; i < VISION_.BtSize.Length; i++) {
                    if (VISION_.BtSize[i].isNotDraw == false) {
                        Row1 = VISION_.BtSize[i].y1;
                        Col1 = VISION_.BtSize[i].x1;
                        Row2 = VISION_.BtSize[i].y2;
                        Col2 = VISION_.BtSize[i].x2;

                        HOperatorSet.GenRectangle1(out SquareRegion, Row1, Col1, Row2, Col2);
                        HOperatorSet.ConcatObj(ButtonRegion, SquareRegion, out ExpTmpOutVar_0);
                        ButtonRegion.Dispose();
                        ButtonRegion = ExpTmpOutVar_0;

                        irow_offset = VISION_.BtSize[i].cy - 10;
                        icol_offset = VISION_.BtSize[i].cx - (VISION_.BtSize[i].Caption.Length / 2) * 15;
                        HOperatorSet.SetColor(WindowsID, "green");
                        HOperatorSet.SetTposition(WindowsID, irow_offset, icol_offset);
                        HOperatorSet.WriteString(WindowsID, VISION_.BtSize[i].Caption);
                        if (i == (int)DisplayButton.Teach_D) {
                            string SubStr = "";
                            switch (VISION_.BtSize[(int)DisplayButton.Teach_D].Number) {
                                case 0:
                                    SubStr = "0.001";
                                    break;
                                case 1:
                                    SubStr = "0.003";
                                    break;
                                case 2:
                                    SubStr = "0.005";
                                    break;
                                case 3:
                                    SubStr = "0.010";
                                    break;
                            }
                            irow_offset = VISION_.BtSize[i].cy - 40;
                            icol_offset = VISION_.BtSize[i].cx - (SubStr.Length / 2) * 15;
                            HOperatorSet.SetTposition(WindowsID, irow_offset, icol_offset);
                            HOperatorSet.WriteString(WindowsID, SubStr);
                        }
                    }
                }
                HOperatorSet.DispObj(ButtonRegion, WindowsID);
                ButtonRegion.Dispose();
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("modHALCON", "Button_draw" + Errnumber);
            }
        }

        static public void Cutline_draw(HTuple WindowsID, int width, int Height) {
            if (VISION_.LicenseCheck == 0) return;
            HObject SquareRegion;
            HTuple Row1, Col1, Row2, Col2;
            int[] LoopOrder = new int[DICING_.cntCh];
            try {
                HOperatorSet.GenEmptyObj(out SquareRegion);
                HOperatorSet.SetColor(WindowsID, "light gray");
                HOperatorSet.SetDraw(WindowsID, "fill");
                Row1 = 0;
                Col1 = 0;
                Row2 = Height;
                Col2 = width;
                HOperatorSet.GenRectangle1(out SquareRegion, Row1, Col1, Row2, Col2);
                HOperatorSet.DispObj(SquareRegion, WindowsID);

                bool firstCheck = false;
                for (int loop = 0; loop < DICING_.cntCh; loop++) {
                    if (loop == VISION_.AllOption.NowCh) firstCheck = true;
                    if (firstCheck) LoopOrder[loop] = loop + 1;
                    else LoopOrder[loop] = loop;
                }
                LoopOrder[DICING_.cntCh - 1] = VISION_.AllOption.NowCh;

                double DrawSizeX = (width * 0.7) / 2;
                double DrawSizeY = (Height * 0.7) / 2;
                double YFristPoint = ((double)Height / 2) + DrawSizeY;
                double XFristLeft = ((double)width / 2) - DrawSizeX;
                double XFristRight = ((double)width / 2) + DrawSizeX;
                int DrawIndex;
                for (int loop = 0; loop < DICING_.cntCh; loop++) {
                    DrawIndex = LoopOrder[loop];
                    int TotalLine = VISION_.AllOption.ChOption[VISION_.AllOption.NowPi, DrawIndex].Total_line;
                    if (TotalLine <= 0) continue;
                    double IndexOffset = (DrawSizeY * 2) / TotalLine;
                    int angle = (int)VISION_.AllOption.ChOption[VISION_.AllOption.NowPi, VISION_.AllOption.NowCh].Angle -
                        (int)VISION_.AllOption.ChOption[VISION_.AllOption.NowPi, DrawIndex].Angle;
                    for (int Loopin = 0; Loopin < TotalLine; Loopin++) {
                        double X1 = XFristLeft;
                        double X2 = XFristRight;
                        double Y = YFristPoint - ((Loopin + 1) * IndexOffset);
                        cMATH.LineAngle(X1, X2, Y, Y, angle, width, Height, ref R1, ref R2);
                        int ColorNumber = VISION_.AllOption.ChOption[VISION_.AllOption.NowPi, DrawIndex].Line_Color[Loopin];
                        string ColorSelect = "black";
                        #region 선 색상 선택 
                        switch (ColorNumber) {
                            case 0:
                                ColorSelect = "black"; //미컷팅
                                break;
                            case 1:
                                ColorSelect = "yellow"; //Y1 컷팅
                                break;
                            case 2:
                                ColorSelect = "blue"; //y2 컷팅
                                break;
                            case 3:
                                ColorSelect = "yellow green"; //Y1 컷팅완료 채널
                                break;
                            case 4:
                                ColorSelect = "cornflower blue"; //Y2 컷팅완료 채널
                                break;
                            case 5:
                                ColorSelect = "red";
                                break;
                            case 6:
                                ColorSelect = "green";
                                break;
                            case 7:
                                ColorSelect = "orange red";// 현재 컷팅라인 표시
                                break;
                            case 8:
                                ColorSelect = "cyan";
                                break;
                        }
                        #endregion
                        HOperatorSet.SetColor(WindowsID, ColorSelect);
                        HOperatorSet.SetLineWidth(WindowsID, 2);
                        HOperatorSet.SetDraw(WindowsID, "margin");
                        HObject LineRegion;
                        HOperatorSet.GenRegionLine(out LineRegion, R1.y, R1.x, R2.y, R2.x);
                        HOperatorSet.DispObj(LineRegion, WindowsID);
                        LineRegion.Dispose();
                    }
                }
                HOperatorSet.SetLineWidth(WindowsID, 1);
            }
            catch (HalconException HDevExpDefaultException) {
                int Errnumber = HDevExpDefaultException.GetErrorCode();
                System.Diagnostics.Trace.WriteLine("modHALCON", "Cutline_draw" + Errnumber);
            }
        }
    }
}