using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using HalconDotNet;

namespace TimeOut
{
    
    public partial class Form1 : Form
    {
        HObject ho_Image = null, ho_Image1 = null;
        HTuple hv_AcqHandle = new HTuple(), hv_Exception = new HTuple();
        HTuple HALCONWindowID1 = new HTuple(), HALCONWindowID = new HTuple(), hv_FileHandle1 = new HTuple(), hv_FileHandle2 = new HTuple();
        Thread GrabThread, GrabThread1;
        HTuple hv_AcqHandle1 = new HTuple();

        HTuple hv_Second = null, hv_Minute = null, hv_Hour = null;
        HTuple hv_Day = null, hv_YDay = null, hv_Month = null;
        HTuple hv_Year = null, hv_MSecond = null, Count = null;

        HTuple hv_Second1 = null, hv_Minute1 = null, hv_Hour1 = null;
        HTuple hv_Day1 = null, hv_YDay1 = null, hv_Month1 = null;
        HTuple hv_Year1 = null, hv_MSecond1 = null, Count1 = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive",
        -1, "default", -1, "false", "default", "cc988be815e2_SONY_XCGCG510C", 0, -1, out hv_AcqHandle);
            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "TriggerMode", "On");
            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "TriggerSource", "Software");
            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "grab_timeout", 1000);
            HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
            HOperatorSet.OpenFile("C:/Users/RND PC/Desktop/TimeOut(software)/log.txt", "append", out hv_FileHandle1);

        //    HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive",
        //-1, "default", -1, "false", "default", "cc988be81674_SONY_XCGCG510C", 0, -1, out hv_AcqHandle1);
        //    HOperatorSet.SetFramegrabberParam(hv_AcqHandle1, "TriggerMode", "On");
        //    HOperatorSet.SetFramegrabberParam(hv_AcqHandle1, "TriggerSource", "Line3");
        //    HOperatorSet.SetFramegrabberParam(hv_AcqHandle1, "grab_timeout", 1000);
        //    HOperatorSet.GrabImageStart(hv_AcqHandle1, -1);
        //    HOperatorSet.OpenFile("C:/Users/RND PC/Desktop/GigE Test/log1.txt", "append", out hv_FileHandle2);

            MessageBox.Show("카메라 연결 완료");

        }
        private void button3_Click(object sender, EventArgs e)
        {
            GrabThread.Abort();
            HOperatorSet.CloseFramegrabber(hv_AcqHandle);
            HOperatorSet.WaitSeconds(0.5);
            hv_AcqHandle.Dispose();

            //GrabThread1.Abort();
            //HOperatorSet.CloseFramegrabber(hv_AcqHandle1);
            //HOperatorSet.WaitSeconds(0.5);
            //hv_AcqHandle1.Dispose();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            GrabThread = new Thread(Grab);
            GrabThread.Start();

            //GrabThread1 = new Thread(Grab1);
            //GrabThread1.Start();
        }
        public void Grab()
        {
            HALCONWindowID = hWindowControl1.HalconWindow;
            HOperatorSet.GenEmptyObj(out ho_Image);
            Count = 0;
            HOperatorSet.SetPart(HALCONWindowID, 0, 0, 2048 - 1, 2448 - 1);
            while (true)
            {
                try
                {
                    HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "TriggerSoftware", 1);
                    HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle, -1);
                    //HOperatorSet.WaitSeconds(0.005);
                    HOperatorSet.DispObj(ho_Image, HALCONWindowID);
                    Count = 0;
                }
                catch (HalconException HDevExpDefaultException1)
                {
                    Count = Count +  1;
                    HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute, out hv_Hour, out hv_Day, out hv_YDay, out hv_Month, out hv_Year);
                    HOperatorSet.FwriteString(hv_FileHandle1, ((((((((Count + "::::") + hv_Day + ":") + hv_Hour) + ":") + hv_Minute) + ":") + hv_Second) + ":") + hv_MSecond + "\n");
                }

                if (Count == 5)
                {
                    while(true){
                        try
                        {
                            HOperatorSet.CloseFramegrabber(hv_AcqHandle);
                            HOperatorSet.WaitSeconds(0.5);
                            hv_AcqHandle.Dispose();
                            HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute, out hv_Hour, out hv_Day, out hv_YDay, out hv_Month, out hv_Year);
                            HOperatorSet.FwriteString(hv_FileHandle1, (((((((hv_Day + ":") + hv_Hour) + ":") + hv_Minute) + ":") + hv_Second) + ":") + hv_MSecond + " : Reconnecting..." + "\n");
                            HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive",
                            -1, "default", -1, "false", "default", "cc988be815e2_SONY_XCGCG510C", 0, -1, out hv_AcqHandle);
                            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "TriggerMode", "On");
                            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "TriggerSource", "Software");
                            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "grab_timeout", 1000);
                            HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                            HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute, out hv_Hour, out hv_Day, out hv_YDay, out hv_Month, out hv_Year);
                            HOperatorSet.FwriteString(hv_FileHandle1, (((((((hv_Day + ":") + hv_Hour) + ":") + hv_Minute) + ":") + hv_Second) + ":") + hv_MSecond + " : Succesed Reconnect!" + "\n");
                            Count = 0;
                            break;
                        }
                        catch (HalconException Error){ }
                    }
                    
                }
            }

        }
        public void Grab1()
        {
            HALCONWindowID1 = hWindowControl2.HalconWindow;
            HOperatorSet.GenEmptyObj(out ho_Image1);
            Count1 = 0;
            HOperatorSet.SetPart(HALCONWindowID1, 0, 0, 2048 - 1, 2448 - 1);
            while (true)
            {
                try
                {
                    HOperatorSet.GrabImageAsync(out ho_Image1, hv_AcqHandle1, -1);
                    HOperatorSet.WaitSeconds(0.005);
                    HOperatorSet.DispObj(ho_Image1, HALCONWindowID1);
                    Count1 = 0;
                }
                catch (HalconException HDevExpDefaultException1)
                {
                    Count1 = Count1 + 1;
                    HOperatorSet.GetSystemTime(out hv_MSecond1, out hv_Second1, out hv_Minute1, out hv_Hour1, out hv_Day1, out hv_YDay1, out hv_Month1, out hv_Year1);
                    HOperatorSet.FwriteString(hv_FileHandle2, (((((((hv_Day1 + ":") + hv_Hour1) + ":") + hv_Minute1) + ":") + hv_Second1) + ":") + hv_MSecond1 + "\n");
                }

                if (Count1 == 10)
                {
                    while (true)
                    {
                        try
                        {
                            HOperatorSet.CloseFramegrabber(hv_AcqHandle1);
                            HOperatorSet.WaitSeconds(0.5);
                            hv_AcqHandle1.Dispose();
                            HOperatorSet.GetSystemTime(out hv_MSecond1, out hv_Second1, out hv_Minute1, out hv_Hour1, out hv_Day1, out hv_YDay1, out hv_Month1, out hv_Year1);
                            HOperatorSet.FwriteString(hv_FileHandle2, (((((((hv_Day1 + ":") + hv_Hour1) + ":") + hv_Minute1) + ":") + hv_Second1) + ":") + hv_MSecond1 + " : Reconnecting..." + "\n");
                            HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", "cc988be81674_SONY_XCGCG510C", 0, -1, out hv_AcqHandle1);
                            HOperatorSet.SetFramegrabberParam(hv_AcqHandle1, "TriggerMode", "On");
                            HOperatorSet.SetFramegrabberParam(hv_AcqHandle1, "TriggerSource", "Line3");
                            HOperatorSet.SetFramegrabberParam(hv_AcqHandle1, "grab_timeout", 1000);
                            HOperatorSet.GrabImageStart(hv_AcqHandle1, -1);
                            HOperatorSet.GetSystemTime(out hv_MSecond1, out hv_Second1, out hv_Minute1, out hv_Hour1, out hv_Day1, out hv_YDay1, out hv_Month1, out hv_Year1);
                            HOperatorSet.FwriteString(hv_FileHandle2, (((((((hv_Day1 + ":") + hv_Hour1) + ":") + hv_Minute1) + ":") + hv_Second1) + ":") + hv_MSecond1 + " : Succesed Reconnect!" + "\n");
                            Count1 = 0;
                            break;
                        }
                        catch (HalconException Error) { }
                    }

                }
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }
    }
}
