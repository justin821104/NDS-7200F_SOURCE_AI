using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO.Ports;

namespace NCS_1100
{
    public enum eLedOperateState    { ALARM = 0, IDLE, RUN, OFTEN_CHECK };


    // LED LAMP Communication Thread Class
    public class LedCorrespond
    {
        #region [[ 상수.
        private const String STX     = "02";
        private const String ETX     = "03";                
        private const String INSERT  = "84";
        private const String BUZZER  = "87";
        private const String LED_ON  = "02860a0050004f0057003d003100f603";
        private const String LED_OFF = "02860a0050004f0057003d003000f503";
        #endregion ]] 상수.

        private String PortName = "COM1";
        public SerialPort sPort;

        private eLedOperateState LedOperateState;

        private volatile bool _shoudStop;
        private Thread LedCommThread = null;

        public void DoLedCommunication()
        {
            do
            {
                Check_OperateState();

                Thread.Sleep(10000);
            }
            while (! _shoudStop);

            cDefine.DebugLog.Write_Log("LedComm Thread Terminated!");
        }

        public void RequestStop()
        {
            _shoudStop = true;
        }

        public void Constructor()
        {
            LedCommThread = new Thread(this.DoLedCommunication);
            LedCommThread.Start();
        }

        public void Destructor()
        {
            this.RequestStop();

            if (LedCommThread != null)
            {
                LedCommThread.Abort();
                LedCommThread.Join();
                LedCommThread = null;            
            }

            this.PortClose();
        }

        private void Check_OperateState()
        {
            switch (LedOperateState)
            {
                case eLedOperateState.RUN:
                    Send_RunStatus();
                    break;
                case eLedOperateState.OFTEN_CHECK:
                    Send_OftenCheck();
                    break;

                case eLedOperateState.ALARM:
                case eLedOperateState.IDLE:
                default:
                    // Do Nothing!
                    break;
            }
        }

        #region [[ LED 운영 상태 설정.
        public void Set_OperateState(eLedOperateState ledOperateState)
        {
            LedOperateState = ledOperateState;
        }

        public eLedOperateState Get_OperateState()
        {
            return LedOperateState;
        }
        #endregion [[ LED 운영 상태 설정.

        #region [[ 포트 설정.
        public void Set_PortName(String strPortName)
        {
            PortName = strPortName;   
        }

        public bool PortOpen()
        {
            try
            { 
                if (null == sPort)
                {
                    sPort = new SerialPort();
                    sPort.PortName =  PortName;
                    sPort.BaudRate = 115200;
                    sPort.StopBits = StopBits.One;
                    sPort.DataBits = 8;
                    sPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
                    sPort.Open();
                    return true;
                }               
                return false;                
            }
            catch (SystemException ex)
            {
                return false;
            }          
        }

        public bool PortClose()
        {
            try
            {
                if (null != sPort)
                {
                    if (sPort.IsOpen)
                    {
                        sPort.Close();
                        sPort.Dispose();
                        sPort = null;
                        return true;
                    }                 
                }                
                return false;                
            }
            catch (SystemException ex)
            {
                return false;
            }
        }
        #endregion ]] 포트 설정.

        #region [[ 체크섬 및 유니코드 변환.
        private string getCheckSum(string str)
        {       
            string input = "";
            string hex = "";
            string resultHex = "";
            int chkSum = 0;        
            int ioop = (str.Length / 2);       
            //들어온 16진수값을 10진수(정수)로 변환하여 값을 다 더한다.
            for (int i = 0; i < ioop; i++)
            {
                input = str.Substring((i*2), 2);
                chkSum = chkSum + Convert.ToInt32(input, 16);
            }
            //총합의 값을 16진수로 다시 변환한뒤 총합의 마지막 2자리를 반환한다.
            hex = String.Format("{0:X}", (int)chkSum);                        
            resultHex = hex.Substring(hex.Length - 2, 2);
        
            return resultHex;
        }

        private string getStringToUnicode(string str)
        {
            StringBuilder ret = new StringBuilder();
            string input = str;
            // 유니코드 문자 배열을 생성한다.
            char[] values = input.ToCharArray();
            foreach (char _char in values)
            {
                // 한글 필터링
                if (char.GetUnicodeCategory(_char) == System.Globalization.UnicodeCategory.OtherLetter)
                {           
                    int value = Convert.ToInt32(_char);           
                    string hex = String.Format("{0:X}", value);                
                    //16진수의 두자리 앞뒤를 변경해줘야 한다.
                    string tempHex = hex.Substring(2, 2) + hex.Substring(0, 2);                               
                    ret.Append((tempHex));
                }
                else
                {  
                    //영문은 4자리 16진수로 변경후 두자리 앞뒤를 변경함.
                    int value = Convert.ToInt32(_char);           
                    string hex = String.Format("{0:X4}", value);
                    string tempHex = hex.Substring(2, 2) + hex.Substring(0, 2);                               
                    ret.Append(tempHex);
                }
            }
            return ret.ToString();
        }
        #endregion ]] 체크섬 및 유니코드 변환.

        #region [[ Led Controller 통신.

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            // 응답 관련 처리 (광고를 연속적으로 추가하는 경우는 응답을 체크후 진행하는게 좋음.)
            sPort = (SerialPort)sender;
            string indata = sPort.ReadExisting();
        
            Console.Write(indata);  
        }

        private void sendLedController(string hexStr, bool notStx = false)
        {
            string strLength = "";
            string strLengthData = "";
            string checkSumMsg = "";
            string result_CheckSumMsg = "";
            string sendMsg = "";

            if (notStx == false)
            {            
                //16진수 4자리수로 반환
                strLength = String.Format("{0:X4}", (int)(hexStr.Length / 2));
                //반환된 16진수값의 위치변환 (뒤 2자리와, 앞 2자리)
                strLengthData = strLength.Substring(2, 2) + strLength.Substring(0, 2);
                checkSumMsg = STX + INSERT + strLengthData + hexStr;
                result_CheckSumMsg = getCheckSum(checkSumMsg);
                sendMsg = checkSumMsg + result_CheckSumMsg + ETX;
            }
            else
            {
                sendMsg = hexStr;
            }

            byte[] sendBytes = new byte[sendMsg.Length / 2];

            for (int i = 0; i < sendBytes.Length; i++)
            {
                sendBytes[i] = Convert.ToByte(sendMsg.Substring(i*2, 2), 16);
            }

            sPort.Write(sendBytes, 0, sendBytes.Length);
        }

        public void Send_FeepOFF()
        {
            if (sPort == null)
                return;

            if (sPort.IsOpen == false)
                return;

            string hexStr = "";
            string strLength = "";
            string strLengthData = "";
            string checkSumMsg = "";
            string result_CheckSumMsg = "";
            string sendMsg = "";
            
            //System.Threading.Thread.Sleep(200);

            hexStr = getStringToUnicode("BUZ=0");

            //16진수 4자리수로 반환
            strLength = String.Format("{0:X4}", (int)(hexStr.Length / 2));
            //반환된 16진수값의 위치변환 (뒤 2자리와, 앞 2자리)
            strLengthData = strLength.Substring(2, 2) + strLength.Substring(0, 2);

            checkSumMsg = STX + BUZZER + strLengthData + hexStr;
            result_CheckSumMsg = getCheckSum(checkSumMsg);
            sendMsg = checkSumMsg + result_CheckSumMsg + ETX;

            byte[] sendBytes = new byte[sendMsg.Length / 2];

            for (int i = 0; i < sendBytes.Length; i++)
            {
                sendBytes[i] = Convert.ToByte(sendMsg.Substring(i*2, 2), 16);
            }

            sPort.Write(sendBytes, 0, sendBytes.Length);
        }


        public void Send_RunStatus()
        {
            if (sPort == null)
                return;

            if (sPort.IsOpen == false)
                return;

            string sSendData = "";

            Set_OperateState(eLedOperateState.RUN);

            System.Threading.Thread.Sleep(200);

            switch ((eLedDisplayMode)cDefine.sSetupData.LedDisplayMode)
            {
                #region Origin
                //case eLedDisplayMode.NORNAL:
                //default:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,TXT=$f01$c03" + ClassVersionDataManager.GetCustomerMachineNum()
                //             + ",LNE=2,YSZ=1,TXT=$f01$c03" + "RUN"
                //             + ",LNE=3,YSZ=1,FIX=0,TXT=$f01$c03" + "H/0:" + ClassProcessUtil.GetRate(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                //             + ",LNE=4,YSZ=1,FIX=0,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + (cDefine.sMTBI.Alarm == 0 ? ClassProcessUtil.IntToMin(cDefine.sMTBI.Running) : ClassProcessUtil.IntToMin(cDefine.sMTBI.Running / cDefine.sMTBI.Alarm)) + "Min";

                //    sendLedController(getStringToUnicode(sSendData));

                //    System.Threading.Thread.Sleep(200);

                //    sSendData = "RST=0,BTH=2,LNE=1,YSZ=1"
                //              + ",LNE=2,YSZ=1,TXT=$f01$c03" + "MTBI:"
                //              + ",LNE=3,YSZ=1,TXT=$f01$c03" + (cDefine.sMTBI.Alarm == 0 ? ClassProcessUtil.IntToMin(cDefine.sMTBI.Running) : ClassProcessUtil.IntToMin(cDefine.sMTBI.Running / cDefine.sMTBI.Alarm)) + "Min";                      

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;

                //case eLedDisplayMode.SIMPLE:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,TXT=$f01$c03" + ClassVersionDataManager.GetCustomerMachineNum()
                //             + ",LNE=2,YSZ=1,TXT=$f01$c03" + "RUN"
                //             + ",LNE=3,YSZ=1,FIX=0,TXT=$f01$c03" + "H/0:" + ClassProcessUtil.GetRate(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running);

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;
                #endregion

                case eLedDisplayMode.MTBI_1:
                default:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + "TOR:" + ClassProcessUtil.GetRate_Numeric(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                              + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));

                    // 기종 명, Bar Size 추가.
                    System.Threading.Thread.Sleep(300);

                    sSendData = "RST=0,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + (cDefine.cSystem.Model == null ? "" : cDefine.cSystem.Model).ToString();
                              //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + cDefine.sRecipeIndex[(int)eCh.X].BarSize.ToString("F0") + "X" + cDefine.sRecipeIndex[(int)eCh.Y].BarSize.ToString("F0");

                    sendLedController(getStringToUnicode(sSendData));
                    break;

                case eLedDisplayMode.MTBI_2:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + "TOR:" + ClassProcessUtil.GetRate_Numeric(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                              + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + ClassProcessUtil.Get_MTBI_2(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));

                    // 기종 명, Bar Size 추가.
                    System.Threading.Thread.Sleep(200);

                    sSendData = "RST=0,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + (cDefine.cSystem.Model == null ? "" : cDefine.cSystem.Model).ToString();
                              //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + cDefine.sRecipeIndex[(int)eCh.X].BarSize.ToString("F0") + "X" + cDefine.sRecipeIndex[(int)eCh.Y].BarSize.ToString("F0");

                    sendLedController(getStringToUnicode(sSendData));
                    //
                    break;

                case eLedDisplayMode.SIMPLE:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum();
                    //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + "RUN"
                    //+ ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + "TOR:" + ClassProcessUtil.GetRate(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                    //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));
                    break;
            }
        }

        public void Send_OftenCheck()
        {
            if (sPort == null)
                return;

            if (sPort.IsOpen == false)
                return;

            string sSendData = "";

            System.Threading.Thread.Sleep(200);

            switch ((eLedDisplayMode)cDefine.sSetupData.LedDisplayMode)
            {
                #region Origin
                //case eLedDisplayMode.NORNAL:
                //default:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,EFF=070607060706,TXT=$f01$c03" + ClassVersionDataManager.GetCustomerMachineNum()
                //             + ",LNE=2,YSZ=1,TXT=$f01$c03" + "RUN"
                //             + ",LNE=3,YSZ=1,FIX=0,TXT=$f01$c03" + "H/0:" + ClassProcessUtil.GetRate(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                //             + ",LNE=4,YSZ=1,FIX=0,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + (cDefine.sMTBI.Alarm == 0 ? ClassProcessUtil.IntToMin(cDefine.sMTBI.Running) : ClassProcessUtil.IntToMin(cDefine.sMTBI.Running / cDefine.sMTBI.Alarm)) + "Min";

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;

                //case eLedDisplayMode.SIMPLE:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,EFF=070607060706,TXT=$f01$c03" + ClassVersionDataManager.GetCustomerMachineNum()
                //             + ",LNE=2,YSZ=1,TXT=$f01$c03" + "RUN"
                //             + ",LNE=3,YSZ=1,FIX=0,TXT=$f01$c03" + "H/0:" + ClassProcessUtil.GetRate(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running);

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;
                #endregion

                case eLedDisplayMode.MTBI_1:
                default:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,EFF=070607060706,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                             //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                             + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + "TOR:" + ClassProcessUtil.GetRate_Numeric(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                             + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));

                    // 기종 명, Bar Size 추가.
                    System.Threading.Thread.Sleep(200);

                    sSendData = "RST=0,BTH=2,LNE=1,YSZ=2,FIX=1,EFF=070607060706,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + (cDefine.cSystem.Model == null ? "" : cDefine.cSystem.Model).ToString();
                              //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + cDefine.sRecipeIndex[(int)eCh.X].BarSize.ToString("F0") + "X" + cDefine.sRecipeIndex[(int)eCh.Y].BarSize.ToString("F0");

                    sendLedController(getStringToUnicode(sSendData));
                    //
                    break;

                case eLedDisplayMode.MTBI_2:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,EFF=070607060706,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                             //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                             + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + "TOR:" + ClassProcessUtil.GetRate_Numeric(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                             + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + ClassProcessUtil.Get_MTBI_2(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));

                    // 기종 명, Bar Size 추가.
                    System.Threading.Thread.Sleep(200);

                    sSendData = "RST=0,BTH=2,LNE=1,YSZ=2,FIX=1,EFF=070607060706,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + (cDefine.cSystem.Model == null ? "" : cDefine.cSystem.Model).ToString();
                              //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + cDefine.sRecipeIndex[(int)eCh.X].BarSize.ToString("F0") + "X" + cDefine.sRecipeIndex[(int)eCh.Y].BarSize.ToString("F0");

                    sendLedController(getStringToUnicode(sSendData));
                    //

                    break;

                case eLedDisplayMode.SIMPLE:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,EFF=070607060706,TXT=$f00$c25" + ClassVersionDataManager.GetCustomerMachineNum();
                    //+ ",LNE=2,YSZ=1,TXT=$f01$c03" + "RUN"
                    //+ ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c03" + "TOR:" + ClassProcessUtil.GetRate(cDefine.sOperatingTime.MachineOn, cDefine.sOperatingTime.Running)
                    //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c03" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));
                    break;
            }
        }

        public void Send_IdleStatus()
        {
            if (sPort == null)
                return;

            if (sPort.IsOpen == false)
                return;

            string sSendData = "";

            Set_OperateState(eLedOperateState.IDLE);
            
            System.Threading.Thread.Sleep(200);

            switch ((eLedDisplayMode)cDefine.sSetupData.LedDisplayMode)
            {
                #region Origin
                //case eLedDisplayMode.NORNAL:
                //default:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,TXT=$f01$c02" + ClassVersionDataManager.GetCustomerMachineNum()
                //             + ",LNE=2,YSZ=1,TXT=$f01$c02" + "IDLE"
                //             + ",LNE=3,YSZ=1,TXT=$f01$c02"
                //             + ",LNE=4,YSZ=1,SPD=3,DLY=2,TXT=$f01$c02" + "MTBI:" + (cDefine.sMTBI.Alarm == 0 ? ClassProcessUtil.IntToMin(cDefine.sMTBI.Running) : ClassProcessUtil.IntToMin(cDefine.sMTBI.Running / cDefine.sMTBI.Alarm)) + "Min";

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;

                //case eLedDisplayMode.SIMPLE:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,TXT=$f01$c02" + ClassVersionDataManager.GetCustomerMachineNum()
                //             + ",LNE=2,YSZ=1,TXT=$f01$c02" + "IDLE"
                //             + ",LNE=3,YSZ=1,TXT=$f01$c02";

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;
                #endregion

                case eLedDisplayMode.MTBI_1:
                default:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c24" + ClassVersionDataManager.GetCustomerMachineNum()
                             //+ ",LNE=2,YSZ=1,FIX=1,TXT=$f01$c02" + ""
                             + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c02" + GetLossStateString()
                             + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c02" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));

                    // 기종 명, Bar Size 추가.
                    System.Threading.Thread.Sleep(200);

                    sSendData = "RST=0,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c24" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,FIX=1,TXT=$f01$c02" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c02" + (cDefine.cSystem.Model == null ? "" : cDefine.cSystem.Model).ToString();
                              //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c02" + cDefine.sRecipeIndex[(int)eCh.X].BarSize.ToString("F0") + "X" + cDefine.sRecipeIndex[(int)eCh.Y].BarSize.ToString("F0");

                    sendLedController(getStringToUnicode(sSendData));
                    //
                    break;

                case eLedDisplayMode.MTBI_2:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c24" + ClassVersionDataManager.GetCustomerMachineNum()
                             //+ ",LNE=2,YSZ=1,TXT=$f01$c02" + ""
                             + ",LNE=3,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c02" + GetLossStateString()
                             + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c02" + "MTBI:" + ClassProcessUtil.Get_MTBI_2();// + "Min";

                    sendLedController(getStringToUnicode(sSendData));

                    // 기종 명, Bar Size 추가.
                    System.Threading.Thread.Sleep(200);

                    sSendData = "RST=0,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c24" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,TXT=$f01$c02" + ""
                              + ",LNE=3,YSZ=1,FIX=1,TXT=$f01$c02" + (cDefine.cSystem.Model == null ? "" : cDefine.cSystem.Model).ToString();
                              //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c02" + cDefine.sRecipeIndex[(int)eCh.X].BarSize.ToString("F0") + "X" + cDefine.sRecipeIndex[(int)eCh.Y].BarSize.ToString("F0");

                    sendLedController(getStringToUnicode(sSendData));
                    //
                    break;

                case eLedDisplayMode.SIMPLE:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c24" + ClassVersionDataManager.GetCustomerMachineNum();
                    //+ ",LNE=2,YSZ=1,FIX=0,TXT=$f01$c02" + "IDLE"
                    //+ ",LNE=3,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c02"
                    //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c02" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));
                    break;
            }
        }

        public void Send_AlarmStatus(string sErrorMessage)
        {
            if (sPort == null)
                return;

            if (sPort.IsOpen == false)
                return;

            string sSendData = "";

            Set_OperateState(eLedOperateState.ALARM);

            System.Threading.Thread.Sleep(200);

            switch ((eLedDisplayMode)cDefine.sSetupData.LedDisplayMode)
            {
                #region Origin
                //case eLedDisplayMode.NORNAL:
                //default:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,TXT=$f01$c01" + ClassVersionDataManager.GetCustomerMachineNum()
                //              + ",LNE=2,YSZ=1,EFF=050005010500,TXT=$f01$c01" + "ALARM"
                //              + ",LNE=3,YSZ=1,EFF=040004000400,SPD=1,DLY=0,TXT=$f01$c01" + sErrorMessage
                //              + ",LNE=4,YSZ=1,SPD=3,DLY=2,TXT=$f01$c01" + "MTBI:" + (cDefine.sMTBI.Alarm == 0 ? ClassProcessUtil.IntToMin(cDefine.sMTBI.Running) : ClassProcessUtil.IntToMin(cDefine.sMTBI.Running / cDefine.sMTBI.Alarm)) + "Min";

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;

                //case eLedDisplayMode.SIMPLE:
                //    sSendData = "RST=1,BTH=2,LNE=1,YSZ=1,TXT=$f01$c01" + ClassVersionDataManager.GetCustomerMachineNum()
                //              + ",LNE=2,YSZ=1,EFF=050005010500,TXT=$f01$c01" + "ALARM"
                //              + ",LNE=3,YSZ=1,EFF=040004000400,SPD=1,DLY=0,TXT=$f01$c01" + sErrorMessage;

                //    sendLedController(getStringToUnicode(sSendData));
                //    break;
                #endregion

                case eLedDisplayMode.MTBI_1:
                default:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c23" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,EFF=050005010500,TXT=$f01$c01" + ""
                              + ",LNE=3,YSZ=1,FIX=0,EFF=040004000400,SPD=1,DLY=0,TXT=$f01$c01" + sErrorMessage
                              + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c01" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));
                    break;

                case eLedDisplayMode.MTBI_2:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c23" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,EFF=050005010500,TXT=$f01$c01" + ""
                              + ",LNE=3,YSZ=1,FIX=0,EFF=040004000400,SPD=1,DLY=0,TXT=$f01$c01" + sErrorMessage
                              + ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c01" + "MTBI:" + ClassProcessUtil.Get_MTBI_2(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));
                    break;

                case eLedDisplayMode.SIMPLE:
                    sSendData = "RST=1,BTH=2,LNE=1,YSZ=2,FIX=1,TXT=$f00$c23" + ClassVersionDataManager.GetCustomerMachineNum()
                              //+ ",LNE=2,YSZ=1,EFF=050005010500,TXT=$f01$c01" + ""
                              + ",LNE=3,YSZ=1,FIX=0,EFF=040004000400,SPD=1,DLY=0,TXT=$f01$c01" + sErrorMessage;
                    //+ ",LNE=4,YSZ=1,FIX=1,SPD=3,DLY=2,TXT=$f01$c01" + "MTBI:" + ClassProcessUtil.Get_MTBI_1(); //  + "Min"

                    sendLedController(getStringToUnicode(sSendData));
                    break;
            }
        }
        #endregion [[ Led Controller 통신.

        #region [[ 유실 사유 string 반환.
        public static string GetLossStateString()
        {
            int LossStateNum = Convert.ToInt16(ClassGem.sMCIDVALUE[Convert.ToInt16(enmMCID.MCID_PROCESS_LOSS_STATE)]);

            return ClassLoss.LossText[LossStateNum];
        }
        #endregion ]] 유실 사유 string 반환.
    }
}
