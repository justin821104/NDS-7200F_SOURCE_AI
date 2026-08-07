using HalconDotNet;
using LIB_.DEFINE;
using NDS_7200E.SYSTEM;
using Object;
using System;
using System.IO;

namespace NDS_7200E.VISION
{
    public class CCAM
    {
        public bool LiveReserve = false;                                               //라이브 모드 예약 체크 
        public DateTime LiveStartTime;                                                //라이브 모드 시작되는 시간 
        public int StageNumber;
        public static bool[] NoConnectImage = new bool[Enum.GetNames(typeof(eCAM)).Length];
        private int DisplayWindwosWidth;
        private int DisplayWindwosHeight;
        private int mtX, mtY;
        public int mtT = 0;
        public int mtZ = 0;
        int[] MovingAxis;
        public bool AutoPageCheck = false;
        public int NotDisplyCount = 0;

        static class Constants
        {
            public const int MAX_CAM = 5;
        }

        public void VisionDisp() {
            if (VISION_.Data[(int)eCAM.Mapping].Live || VISION_.Data[(int)eCAM.Mapping].Grab) {
                VISION_.Data[(int)eCAM.Mapping].GetDispCheck = true;
                Get_image((int)eCAM.Mapping);
                if (VISION_.Data[(int)eCAM.Mapping].WindowsHandle != null) {
                    CamProcess.Set_Disp_Image(eCAM.Mapping);
                }
                VISION_.Data[(int)eCAM.Mapping].Grab = false;
            }
            if (VISION_.Data[(int)eCAM.MappingLow].Live || VISION_.Data[(int)eCAM.MappingLow].Grab) {
                VISION_.Data[(int)eCAM.MappingLow].GetDispCheck = true;
                Get_image((int)eCAM.MappingLow);
                if (VISION_.Data[(int)eCAM.MappingLow].WindowsHandle != null) {
                    CamProcess.Set_Disp_Image(eCAM.MappingLow);
                }
                VISION_.Data[(int)eCAM.MappingLow].Grab = false;
            }
            if (VISION_.Data[(int)eCAM.Spindle1].Live || VISION_.Data[(int)eCAM.Spindle1].Grab) {
                VISION_.Data[(int)eCAM.Spindle1].GetDispCheck = true;
                Get_image((int)eCAM.Spindle1);
                if (VISION_.Data[(int)eCAM.Spindle1].WindowsHandle != null) {
                    CamProcess.Set_Disp_Image(eCAM.Spindle1);
                }
                VISION_.Data[(int)eCAM.Spindle1].Grab = false;
            }
            if (VISION_.Data[(int)eCAM.Spindle2].Live || VISION_.Data[(int)eCAM.Spindle2].Grab) {
                VISION_.Data[(int)eCAM.Spindle2].GetDispCheck = true;
                Get_image((int)eCAM.Spindle2);
                if (VISION_.Data[(int)eCAM.Spindle2].WindowsHandle != null) {
                    CamProcess.Set_Disp_Image(eCAM.Spindle2);
                }
                VISION_.Data[(int)eCAM.Spindle2].Grab = false;
            }
            if (VISION_.Data[(int)eCAM.PreAlign].Live || VISION_.Data[(int)eCAM.PreAlign].Grab) {
                VISION_.Data[(int)eCAM.PreAlign].GetDispCheck = true;
                if (CBit.Is[CBit.FreeAlignLive])
                    Get_image((int)eCAM.PreAlign);
                if (VISION_.Data[(int)eCAM.PreAlign].WindowsHandle != null)
                    CamProcess.Set_Disp_Image(eCAM.PreAlign);

                VISION_.Data[(int)eCAM.PreAlign].Grab = false;
            }

            if (LiveReserve) {
                if (DATA_.bMF) {//수동 작엄중
                    if (CBit.Is[CBit.ManaulVisionAlign]) {
                        if (CW.ConfirmUser[CW.RunningMassage].useable) { } // 얼라인중에 에러창이면 실시간 변경 가능 
                        else return; //실시간 화면 변경 불가 텍타임 증가 때문에 
                    }
                    if (CBit.Is[CBit.Manual1DRunning]) return; // 1D 보정시 실시간 화면 정지 
                }
                else {//자동 작업시 
                    if (CBit.Is[CBit.Stage1MappingRun] || CBit.Is[CBit.Stage2MappingRun]) {
                        if (CW.ConfirmUser[CW.RunningMassage].useable) { } // 얼라인중에 에러창이면 실시간 변경 가능 
                        else { //실시간 화면 변경 불가 텍타임 증가 때문에
                            if (DATA_.eMCStatus == eMachineStatus.WAITRUN || DATA_.eMCStatus == eMachineStatus.USERSTOP || DATA_.eMCStatus == eMachineStatus.ERRSTOP) { }
                            else return;
                        }
                    }
                }
                if (DateTime.Now > LiveStartTime) {
                    LiveReserve = false;
                    VISION_.Data[VISION_.SelectCamera].Live = true;
                }  // 라이브 FALSE 되어 있으면 t초 후에 라이브 TRUE 됨
            }
        }

        public void Run() {
            //CamProcess.Init(); //카메라 초기화 
            while (true) {
                if (DATA_.gExit) return;
                UTIL_.DELAY(18);
                if (!CamProcess.bConnected) continue;
                VisionDisp();
            }
        }

        public void Mouse_Area(HalconDotNet.HWindowControl hwindowh1, int X, int Y) { //화면 영역에 따른 이벤트 확인 
            int ButtonArea = 0;
            HTuple Row1, Col1, Row2, Col2;
            int RealX, RealY;
            int HalfX, HalfY;
            HTuple Width, Height;

            //Width = 1340; / Height = 1040;
            Width = VISION_.Data[VISION_.SelectCamera].ImageWidth;
            Height = VISION_.Data[VISION_.SelectCamera].ImageHeight;

            RealX = (int)(X * ((double)Width / hwindowh1.Width));
            RealY = (int)(Y * ((double)Height / hwindowh1.Height));
            DisplayWindwosWidth = hwindowh1.Width;
            DisplayWindwosHeight = hwindowh1.Height;

            for (int i = 1; i < VISION_.BtSize.Length; i++) {
                if (VISION_.BtSize[i].isNotDraw == false) { // 해당영역이 표기될때 
                    Row1 = VISION_.BtSize[i].y1;
                    Col1 = VISION_.BtSize[i].x1;
                    Row2 = VISION_.BtSize[i].y2;
                    Col2 = VISION_.BtSize[i].x2;

                    if ((Col1 < RealX) && (RealX < Col2) && (Row1 < RealY) && (RealY < Row2)) {
                        if (VISION_.BtSize[(int)DisplayButton.Chuck_D].Number == 1)
                        { //척 모양이 표시될떄는 척 모양만 선택할수 있음 
                            if ((int)DisplayButton.Chuck_D == i) {
                                ButtonArea = i;
                                break;
                            }
                        }
                        else {
                            ButtonArea = i;
                            break;
                        }
                    }
                }
            }
            HalfX = (hwindowh1.Width / 2) - X;
            HalfY = (hwindowh1.Height / 2) - Y;
            Mouse_Events_on(ButtonArea, HalfX, HalfY);
        }
        private void Mouse_Events_on(int EventNumber, int MotionX, int MotionY) {
            DisplayButton EventButton;
            EventButton = (DisplayButton)EventNumber;
            int icamera = VISION_.SelectCamera;
            if (icamera == (int)eCAM.Mapping || icamera == (int)eCAM.MappingLow) {
                mtY = CM.AlignY;
                mtZ = CM.AlignZ;
            }
            else if (icamera == (int)eCAM.Spindle1) {
                mtY = CM.SpindleY1;
                mtZ = CM.SpindleZ1;
            }
            else if (icamera == (int)eCAM.Spindle2) {
                mtY = CM.SpindleY2;
                mtZ = CM.SpindleZ2;
            }
            else return;

            StageNumber = DICING_.curStage;
            if (StageNumber == 0) {
                mtX = CM.TableX1;
                mtT = CM.TableT1;
            }
            else if (StageNumber == 1) {
                mtX = CM.TableX2;
                mtT = CM.TableT2;
            }

            double PitchOffset = 0;
            switch (VISION_.BtSize[(int)DisplayButton.Teach_D].Number) {
                case 0:
                    PitchOffset = 0.001; //SubStr = "0.001";
                    break;
                case 1:
                    PitchOffset = 0.003; //SubStr = "0.003";
                    break;
                case 2:
                    PitchOffset = 0.005; //SubStr = "0.005";
                    break;
                case 3:
                    PitchOffset = 0.010; //SubStr = "0.010";
                    break;
            }
            if (AutoPageCheck) { //자동화면에서는 동작시 티칭 동작만 가능 
                EventButton = 0;
            }

            switch (EventButton) {
                case DisplayButton.JogH_U: // 고속 상
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtY;
                    if (icamera == (int)eCAM.Spindle2) LAB_.JogCcw(mtY, CM.SoftData[mtY].JogMiddleSpd);
                    else LAB_.JogCw(mtY, CM.SoftData[mtY].JogMiddleSpd);
                    break;
                case DisplayButton.JogL_U: // 저속 상
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtY;
                    if (icamera == (int)eCAM.Spindle2) LAB_.JogCcw(mtY, CM.SoftData[mtY].JogLowSpd);
                    else LAB_.JogCw(mtY, CM.SoftData[mtY].JogLowSpd);
                    break;
                case DisplayButton.JogT_U: // 티칭 상 
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    if (icamera == (int)eCAM.Spindle2) LAB_.PitchCcw(mtY, CM.SoftData[mtY].JogLowSpd, PitchOffset);
                    else LAB_.PitchCw(mtY, CM.SoftData[mtY].JogLowSpd, PitchOffset);
                    break;
                case DisplayButton.JogH_D: // 고속 하
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtY;
                    if (icamera == (int)eCAM.Spindle2) LAB_.JogCw(mtY, CM.SoftData[mtY].JogMiddleSpd);
                    else LAB_.JogCcw(mtY, CM.SoftData[mtY].JogMiddleSpd);
                    break;
                case DisplayButton.JogL_D: // 저속 하
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtY;
                    if (icamera == (int)eCAM.Spindle2) LAB_.JogCw(mtY, CM.SoftData[mtY].JogLowSpd);
                    else LAB_.JogCcw(mtY, CM.SoftData[mtY].JogLowSpd);
                    break;
                case DisplayButton.JogT_D: // 티칭 하
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    if (icamera == (int)eCAM.Spindle2) LAB_.PitchCw(mtY, CM.SoftData[mtY].JogLowSpd, PitchOffset);
                    else LAB_.PitchCcw(mtY, CM.SoftData[mtY].JogLowSpd, PitchOffset);
                    break;
                case DisplayButton.JogH_L: // 고속 좌
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtX;
                    LAB_.JogCcw(mtX, CM.SoftData[mtX].JogMiddleSpd);
                    break;
                case DisplayButton.JogL_L: // 저속 좌
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtX;
                    LAB_.JogCcw(mtX, CM.SoftData[mtX].JogLowSpd);
                    break;
                case DisplayButton.JogT_L: // 티칭 좌
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    LAB_.PitchCcw(mtX, CM.SoftData[mtX].JogLowSpd, PitchOffset);
                    break;
                case DisplayButton.JogH_R: // 고속 우
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtX;
                    LAB_.JogCw(mtX, CM.SoftData[mtX].JogMiddleSpd);
                    break;
                case DisplayButton.JogL_R: // 저속 우
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    MovingAxis = new int[1];
                    MovingAxis[0] = mtX;
                    LAB_.JogCw(mtX, CM.SoftData[mtX].JogLowSpd);
                    break;
                case DisplayButton.JogT_R: // 티칭 우
                    if ((DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.bMF) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    LAB_.PitchCw(mtX, CM.SoftData[mtX].JogLowSpd, PitchOffset);
                    break;
                case DisplayButton.CutLIne_D: //컷팅 라인 표시 
                    if (VISION_.BtSize[EventNumber].Number == 0) {
                        VISION_.BtSize[(int)DisplayButton.CutLine_Up].isNotDraw = true;
                        VISION_.BtSize[(int)DisplayButton.CutLine_Down].isNotDraw = true;
                        VISION_.BtSize[(int)DisplayButton.CutLIne_M].isNotDraw = true;
                        VISION_.BtSize[(int)DisplayButton.CutLIne_D].Number = 1;
                    }
                    else {
                        VISION_.BtSize[(int)DisplayButton.CutLine_Up].isNotDraw = false;
                        VISION_.BtSize[(int)DisplayButton.CutLine_Down].isNotDraw = false;
                        VISION_.BtSize[(int)DisplayButton.CutLIne_M].isNotDraw = false;
                        VISION_.BtSize[(int)DisplayButton.CutLIne_D].Number = 0;
                    }
                    break;
                case DisplayButton.CutLIne_M:
                    break;
                case DisplayButton.Chuck_D:
                    if (VISION_.BtSize[EventNumber].Number == 0) {
                        VISION_.BtSize[EventNumber].Number = 1;
                    }
                    else {
                        VISION_.BtSize[EventNumber].Number = 0;
                    }
                    break;
                case DisplayButton.HairLine_D:
                    if (VISION_.BtSize[EventNumber].Number == 0) {
                        VISION_.BtSize[EventNumber].Number = 1;
                    }
                    else {
                        VISION_.BtSize[EventNumber].Number = 0;
                    }
                    break;
                case DisplayButton.Teach_D:
                    VISION_.BtSize[EventNumber].Number++;
                    if (VISION_.BtSize[EventNumber].Number > 3) {
                        VISION_.BtSize[EventNumber].Number = 0;
                    }
                    break;
                case DisplayButton.CutLine_Up:
                    break;
                case DisplayButton.CutLine_Down:
                    break;
                default: //비전 화면 터치 위치 이송 
                    if (DATA_.bMF && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                    double mmtoPixcelX;
                    double mmtoPixcelY;
                    if (VISION_.BtSize[(int)DisplayButton.Chuck_D].Number == 1) { // 디스플레이 위치 이동
                        mmtoPixcelX = VISION_.Data[icamera].AniRadiusX / 360;
                        mmtoPixcelY = VISION_.Data[icamera].AniRadiusY / 360;
                        double minLimit = -(360 / 2);
                        double maxLimit = (360 / 2);
                        if (MotionX < minLimit) MotionX = (int)minLimit;
                        if (MotionX > maxLimit) MotionX = (int)maxLimit;
                        if (MotionY < minLimit) MotionY = (int)minLimit;
                        if (MotionY > maxLimit) MotionY = (int)maxLimit;
                    }
                    else { // 화면 이동 
                        mmtoPixcelX = VISION_.Data[icamera].FovX / DisplayWindwosWidth;
                        mmtoPixcelY = VISION_.Data[icamera].FovY / DisplayWindwosHeight;
                    } //화면 터치 이송
                    double MovePositionX = mmtoPixcelX * MotionX;
                    double MovePositionY = mmtoPixcelY * MotionY;
                    if (VISION_.BtSize[(int)DisplayButton.Chuck_D].Number == 1) { } // 절대위치 이동
                    else { // 상대 위치 이동 
                        if ((DATA_.eMCStatus == eMachineStatus.AUTO) && !CW.ConfirmUser[CW.RunningMassage].useable) return;
                        int[] arrMT = new int[2];
                        double[] PitchPos = new double[2];
                        double[] arrSpd = new double[2];
                        int[] arrDir = new int[2];

                        arrMT[0] = mtX;
                        arrMT[1] = mtY;
                        arrDir[0] = 0;
                        arrDir[1] = 0;

                        arrSpd[0] = CM.SoftData[mtX].JogMiddleSpd;
                        arrSpd[1] = CM.SoftData[mtY].JogMiddleSpd;
                        if (icamera == (int)eCAM.Spindle2) {
                            PitchPos[0] = MovePositionX;
                            PitchPos[1] = MovePositionY;
                        }
                        else {
                            PitchPos[0] = MovePositionX;
                            PitchPos[1] = -MovePositionY;
                        }
                        CStr.Is[CStr.OPVisionDisplyMoveInfo] = "DisPlyMove X:" + (Math.Round(PitchPos[0], 3)).ToString() + "/" + arrSpd[0].ToString() + " Y:" + (Math.Round(PitchPos[1], 3)).ToString() + "/" + arrSpd[1].ToString();
                        LAB_.MutiPitch(arrMT, arrSpd, PitchPos, arrDir);
                    }
                    break;
            }
        }

        public void Mouse_Events_off() {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            string s = "";
            if (MovingAxis == null) return;
            for (int i = 0; i < MovingAxis.Length; i++) {
                LAB_.SStop(MovingAxis[i], "ClsCAM -> Mouse_Events_off");
                LAB_.SStop(MovingAxis[i], "ClsCAM -> Mouse_Events_off");
                s += CM.Name[MovingAxis[i]] + "/" + string.Format("{0:0.000}", CM.STS[MovingAxis[i]].CurrentPosition) + "mm" + " | ";
            }
            LogWR_.SaveLogManual(s, "DISPLY-MOVE EVENT 0FF");
        }

        public void Set_GigECamera() {
            if (VISION_.LicenseCheck == 0) return;
            string CamName = "";
            HTuple hv_AcqHandle;
            HOperatorSet.SetSystem("clip_region", "false"); //리젼 해상도 제한없이 생성 
            try { HOperatorSet.CloseAllFramegrabbers(); }
            catch (Exception ep) { LogWR_.DebugPrint(ep.ToString(), true); }
            for (int loop = 0; loop < NoConnectImage.Length; loop++) {
                NoConnectImage[loop] = true;
            }
            for (int Iindex = 0; Iindex < Constants.MAX_CAM; Iindex++) {
                if (/*CMC.Is[CMC.UseMappingLowScaleCam] == (int)eUSE.NotUse*/DATA_.InfoMappingLens == (int)eSelectLens.HighScale && Iindex == (int)eCAM.MappingLow) continue;
                try {
                    switch (Iindex) {
                        case (int)eCAM.Mapping:
                            CamName = "CAM1";
                            break;
                        case (int)eCAM.Spindle1:
                            CamName = "CAM2";
                            break;
                        case (int)eCAM.Spindle2:
                            CamName = "CAM3";
                            break;
                        case (int)eCAM.PreAlign:
                            CamName = "CAM4";
                            break;
                        case (int)eCAM.MappingLow:
                            CamName = "CAM5";
                            break;
                    }
#if _HALCON_12
                    HOperatorSet.OpenFramegrabber("GigEVision", 0, 0, 0, 0, 0, 0, "default", -1, "default", -1, "false", "default", CamName, 0, -1, out hv_AcqHandle);
#else
                    HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "default", -1, "default", -1, "false", "default", CamName, 0, -1, out hv_AcqHandle);
#endif
                    NoConnectImage[Iindex] = false;
                    VISION_.Data[Iindex].CamConnect = true;
                    VISION_.Data[Iindex].GrabberHandle = hv_AcqHandle;
                    HTuple Imagewidth, Imageheight;
                    HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "image_width", out Imagewidth);
                    HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "image_height", out Imageheight);
                    VISION_.Data[Iindex].ImageWidth = Imagewidth;
                    VISION_.Data[Iindex].ImageHeight = Imageheight;
                }
                catch (Exception exp) {
                    System.Diagnostics.Trace.WriteLine("modCAM", "Set_GigECamera" + exp.Message); //20161014 pkh 추가
                    LogWR_.SaveLogException("ClsCAM -> Set_GigECamera Fail [" + CamName + "]", exp);
                    VISION_.Data[Iindex].CamConnect = false;
                }
            }
        }

        public void Get_image(int inumber) {
            if (VISION_.LicenseCheck == 0) return;
            if (VISION_.Data[inumber].CamConnect == true) {
                try {
                    if (VISION_.GrabImage[inumber] != null) VISION_.GrabImage[inumber].Dispose();
                    if (VISION_.Data[inumber].Live == true) {  // 라이브 모드 
                        HOperatorSet.GrabImageAsync(out VISION_.GrabImage[inumber], VISION_.Data[inumber].GrabberHandle, -1);
                        //HOperatorSet.GrabImage(out VISION_.GrabImage[inumber], VISION_.Data[inumber].GrabberHandle);
                    }
                    else {  // 그렙 모드 
                        //HOperatorSet.GrabImage(out GrabBuffer[inumber], InfoVision.VisionData[inumber].GrabberHandle);
                        HOperatorSet.GrabImage(out VISION_.GrabImage[inumber], VISION_.Data[inumber].GrabberHandle);
                    }
                    //HOperatorSet.CopyImage(GrabBuffer[inumber], out InfoVision.GrabImage[inumber]);
                    //GrabBuffer[inumber].Dispose();
                    NotDisplyCount = 0;
                }
                catch (Exception exp) {
                    LogWR_.SaveLogException("Vision->Grab Fail [CH " + inumber.ToString() + "]", exp);
                    NotDisplyCount++;
                }
                if (NotDisplyCount > 5) {
                    try {
                        string CamName = "";
                        if (inumber == (int)eCAM.Mapping) CamName = "CAM1";
                        if (inumber == (int)eCAM.Spindle1) CamName = "CAM2";
                        if (inumber == (int)eCAM.Spindle2) CamName = "CAM3";
                        if (inumber == (int)eCAM.PreAlign) CamName = "CAM4";
                        if (inumber == (int)eCAM.MappingLow) CamName = "CAM5";

                        HOperatorSet.CloseFramegrabber(VISION_.Data[inumber].GrabberHandle);
                        HOperatorSet.WaitSeconds(0.5);
                        VISION_.Data[inumber].GrabberHandle = null;
#if _HALCON_12
                         HOperatorSet.OpenFramegrabber("GigEVision", 0, 0, 0, 0, 0, 0, "default", -1, "default", -1, "false", "default", CamName, 0, -1, out VISION_.Data[inumber].GrabberHandle);
#else
                        HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "default", -1, "default", -1, "false", "default", CamName, 0, -1, out VISION_.Data[inumber].GrabberHandle);
#endif
                        //HOperatorSet.SetFramegrabberParam(VISION_.Data[inumber].GrabberHandle, "TriggerMode", "On");
                        //HOperatorSet.SetFramegrabberParam(VISION_.Data[inumber].GrabberHandle, "TriggerSource", "Line3");
                        //HOperatorSet.SetFramegrabberParam(VISION_.Data[inumber].GrabberHandle, "grab_timeout", 1000);
                        //if (VISION_.Data[inumber].Live == true) HOperatorSet.GrabImageStart(VISION_.Data[inumber].GrabberHandle, -1);

                        VisionDisp();
                        NotDisplyCount = 0;
                    }
                    catch (HalconException Error) {
                        LogWR_.SaveLogException("Vision->Grab Fail RESTART" + inumber.ToString(), Error);
                    }
                }
            }
            else { //카메라 연결이 안되면 지정된 폴더 이미지를 디스플레이 
                if (inumber == (int)eCAM.Mapping) {
                    if (F.Operator.nTestImage) return;
                }
                string strpath = System.Reflection.Assembly.GetExecutingAssembly().Location;      // 실행중인 EXE 화일 경로 획득 
                //string strdirectory = Path.GetDirectoryName(strpath);                   // 실행중인 화일 디렉토리       
                string Filename = "";
                switch (inumber) {
                    case (int)eCAM.Mapping:
                        Filename = "1";
                        if (DATA_.bKerfImage) Filename = "6";
                        break;
                    case (int)eCAM.Spindle1:
                        Filename = "2";
                        break;
                    case (int)eCAM.Spindle2:
                        Filename = "3";
                        break;
                    case (int)eCAM.PreAlign:
                        Filename = "4";
                        if (DATA_.bMF && MN.PreAlignTest == DATA_.iMANUAL.Num) {

                        }
                        break;
                    case (int)eCAM.MappingLow:
                        Filename = "0";
                        break;
                }
                string strfilepath = PATH_.IMAGE + Filename + ".jpg";   //   화일 경로 
                FileInfo isfile = new FileInfo(strfilepath);
                if (isfile.Exists == true) {
                    HOperatorSet.ReadImage(out VISION_.GrabImage[inumber], strfilepath);
                    if (NoConnectImage[inumber] == true) {
                        NoConnectImage[inumber] = false;
                        HTuple Imagewidth, Imageheight;
                        HOperatorSet.GetImageSize(VISION_.GrabImage[inumber], out Imagewidth, out Imageheight);
                        VISION_.Data[inumber].ImageWidth = Imagewidth;
                        VISION_.Data[inumber].ImageHeight = Imageheight;
                    }
                }
            }
        }

        public void FindimageDisplay() {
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

        public static void TestImageView(string sFile) {
            if (VISION_.Data[(int)eCAM.Mapping].CamConnect) return;
            string strfilepath = PATH_.IMAGE_TEST + sFile + ".jpg";   //   화일 경로 
            FileInfo isfile = new FileInfo(strfilepath);
            if (isfile.Exists == true) {
                HOperatorSet.ReadImage(out VISION_.GrabImage[(int)eCAM.Mapping], strfilepath);
                if (NoConnectImage[(int)eCAM.Mapping]) {
                    NoConnectImage[(int)eCAM.Mapping] = false;
                    HTuple Imagewidth, Imageheight;
                    HOperatorSet.GetImageSize(VISION_.GrabImage[(int)eCAM.Mapping], out Imagewidth, out Imageheight);
                    VISION_.Data[(int)eCAM.Mapping].ImageWidth = Imagewidth;
                    VISION_.Data[(int)eCAM.Mapping].ImageHeight = Imageheight;
                }
            }
            if (VISION_.Data[(int)eCAM.Mapping].WindowsHandle != null) {
                CamProcess.Set_Disp_Image(eCAM.Mapping);
            }
            VISION_.Data[(int)eCAM.Mapping].Grab = false;
        }

        public void Grab_Live(bool Live) {
            if (VISION_.LicenseCheck == 0) return;
            foreach (eCAM item in Enum.GetValues(typeof(eCAM))) { //카메라 별 적용 
                int icamera = (int)item;
                switch (item) {
                    case eCAM.Mapping:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.Spindle1:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.Spindle2:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.PreAlign:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.MappingLow:
                        VISION_.Data[icamera].Live = false;
                        break;
                    default:
                        break;
                }
                if (icamera == VISION_.SelectCamera) {
                    VISION_.Data[icamera].Live = Live;
                }
            }
        }

        public void Grab_shot() {
            if (VISION_.LicenseCheck == 0) return;

            foreach (eCAM item in Enum.GetValues(typeof(eCAM))) { //카메라 별 적용 
                int icamera = (int)item;
                switch (item) {
                    case eCAM.Mapping:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.Spindle1:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.Spindle2:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.PreAlign:
                        VISION_.Data[icamera].Live = false;
                        break;
                    case eCAM.MappingLow:
                        VISION_.Data[icamera].Live = false;
                        break;
                    default:
                        break;
                }
                if (icamera == VISION_.SelectCamera) {
                    VISION_.Data[icamera].Grab = true;
                }
            }
        }

        public void Grab_Live_reserve(int mssecTIme, bool bDelay = false) { //설정된 시간이후 라이브 상태 전환 1000 은 1초 
            if (bDelay) UTIL_.DELAY(500);
            //InfoVision.VisionData[icamera].Camera_Live = false;
            LiveReserve = true;
            LiveStartTime = DateTime.Now.AddMilliseconds(mssecTIme);
        }
    }
}