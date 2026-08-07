using LIB_.DEFINE;
using LIB_.SubFROMLib;
using NDS_7200E.MODULE;
using NDS_7200E.SEQ;
using Object;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
//GEM OCX 9.2버전 엔비아소프트 라이센서 버그 있음 최신 또는 5.4버전으로 해야함!!!

namespace NDS_7200E.FORMS
{
    public partial class FRMSecsGem : Form
    {
        int mon2sec = 0, mon5sec = 0;

        int SendAcs = 0;
        bool bFirst = true;
        public delegate void LogaddDelegate(string strMsg);
        public void AddLog(string strMsg)
        {
            if (this.InvokeRequired)
            { //임보크 처리 필요
                LogaddDelegate addLog = new LogaddDelegate(AddLog);
                this.Invoke(addLog, new object[] { strMsg });
            }
            else
            {
                lbxLog.Items.Add(strMsg);
                if (lbxLog.Items.Count > 50) lbxLog.Items.RemoveAt(0);
                lbxLog.SetSelected(lbxLog.Items.Count - 1, true);
            }
        }

        public HostMSG m_fHostMSG;
        public CTForm m_pCTPPSelected;
        public CTForm m_pCTValidation;
        public CTForm m_pCTTrackIn;

        public FRMSecsGem()
        {
            InitializeComponent();

            SVID.IniSvidValue();
            // ----------- DEFAULT SETTING ---------------------//
            CMES.bConnected = false;
            CMES.m_nControlState = (uint)ControlState.Offline;
            CMES.m_nPrevControlState = (uint)ControlState.Offline;
            CMES.m_nDefaultControlState = (uint)ControlState.Remote; // remote //offline //RMSON;

            CMES.ecvalue.m_nCommReqeustTimeout = 5;

            CMES.ecvalue.m_nDeviceID = 0;
            CMES.ecvalue.m_nRetry = 3;    //1
            CMES.ecvalue.m_nLinkInterval = 30;   //60;
            CMES.ecvalue.m_nPort = 7000;
            CMES.ecvalue.m_nT3 = 45;   //15;
            CMES.ecvalue.m_nT5 = 10;   //5;
            CMES.ecvalue.m_nT6 = 5;    //6;
            CMES.ecvalue.m_nT7 = 10;   //7;
            CMES.ecvalue.m_nT8 = 6;    //8;
            CMES.ecvalue.m_strIP = "127.0.0.1";
            CMES.ecvalue.m_strMODE = "PASSIVE";
            CMES.ecvalue.m_nCTTime = 10;
            CMES.ecvalue.m_nDefaultCommState = 1;    // COMM ENABLED=1

            CMES.m_nEqState = (int)EquipmentState.Idle;     //2 : Idle
            CMES.m_nPrevControlState = (int)EquipmentState.Idle;     //5 : RUN, 6 : DOWN
            CMES.m_szModelName = "NDS7200";
            CMES.m_szSoftRev = "1.0.0.0";
            CMES.m_nTimeFormat = 1;                                            //-------------------------------------------------//

            bFirst = true;
            ReadConfigFile();
        }

        public void GemStart()
        {
            ReadConfigFile();	                                            //GEM.INI에서 통신관련 설정을 불러 옴
            CMES.m_nTraceAdd = 1;

            AddSVID();			//SVID 추가
            AddCEID();			//CEID[EVENT] 추가
            AddECID();			//ECID 추가
            AddALID();			//ALID[ALARM] 추가
            //2017 06 01
            m_gem.SetLogFile(PATH_.LogMES + "\\GEM.LOG", 1);		//LOG 저장 경로 설정 //PATH_.LogMES + "\\GEM.LOG"
            m_gem.SetLogRetention(30);					        //LOG 저장 일수 설정
            m_gem.SetFormatFile("FORMAT.SML");			    //FORMAT 화일 설정
            m_gem.SetFormatCheck(1);					            //FORMAT CHECK 유/무 설정

            //////////////////////////////////////////////////////
            //			기본 통신관련 파라미터 설정		
            //			GEM.INI에서 읽어들인 내용 적용
            m_gem.DeviceID = (short)CMES.ecvalue.m_nDeviceID;
            m_gem.IP = CMES.ecvalue.m_strIP;
            m_gem.Port = (short)CMES.ecvalue.m_nPort;
            m_gem.Retry = (short)CMES.ecvalue.m_nRetry;
            m_gem.LinkTestInterval = (short)CMES.ecvalue.m_nLinkInterval;
            m_gem.T3 = (short)CMES.ecvalue.m_nT3;
            m_gem.T5 = (short)CMES.ecvalue.m_nT5;
            m_gem.T6 = (short)CMES.ecvalue.m_nT6;
            m_gem.T7 = (short)CMES.ecvalue.m_nT7;
            m_gem.T8 = (short)CMES.ecvalue.m_nT8;
            m_gem.HostMode = false;
            m_gem.PassiveMode = true;

            //////////////////////////////////////////////////////
            //m_editCTTime.Text = m_nCTTime.ToString();
            /*
            //////////////////////////////////////////////////////
            //		SPOOL 관련 설정
            if (SPOOLINFO.bSpoolEnabled) m_gem.EnableSpooling();
            else m_gem.DisableSpooling();
            if (SPOOLINFO.bSpoolOverwrite) m_gem.EnableSpoolOverWrite();
            else m_gem.DisableSpoolOverWrite();

            m_gem.SetMaxSpoolCount((short)SPOOLINFO.nMaxSpoolSize);
            m_gem.SetMaxSpoolTransmit((short)SPOOLINFO.nMaxSpoolTransmit);
            */

            m_gem.DisableSpooling();

            //////////////////////////////////////////////////////
            m_gem.EstablishCommRetryTimer = (short)CMES.ecvalue.m_nCommReqeustTimeout;

            m_gem.SetModelName(CMES.m_szModelName); //GEM.INI에서 읽어 들인 Model Name
            m_gem.SetSoftwareRev(CMES.m_szSoftRev); //GEM.INI에서 읽어 들인 Software Revision

            if (CMES.m_nTimeFormat == 0) m_gem.SetTimeFormat(12); //Timeformat 설정 12자리
            else if (CMES.m_nTimeFormat == 1) m_gem.SetTimeFormat(16); //Timeformat 설정 16자리
            m_gem.SetTimeFormat(16);

            //////////////////////////////////////////////////////////////////////////
            //		GEM드라이버에서 자동으로 응답하는 것을 막아줌 직접처리

            m_gem.DisableAutoReply(7, 19);
            m_gem.DisableAutoReply(7, 23);  // 22.1226 HK.PARK 시나리오변경으로 추가됨!
            m_gem.DisableAutoReply(7, 25);  // 

            //m_gem.DisableAutoReply()
            /////////////////////////////////////////////////////////////////////////
            //		S2F41(REMOTE COMMAND)의 경우 상황에 따라 GEM함수 혹은 자체 처리
            m_gem.DisableAutoReply(2, 41);	// REMOTECOMMAND AUTOREPLY DISABLE

            /////////////////////////////////////////////////////////////////////////
            //		각종 ID의 Format 설정
            //		54 = U4, 52 = U2, 51 = U1
            m_gem.SetFormatCodeALID(54);
            m_gem.SetFormatCodeCEID(54);
            m_gem.SetFormatCodeDATAID(54);
            m_gem.SetFormatCodeECID(54);
            m_gem.SetFormatCodeRPTID(54);
            m_gem.SetFormatCodeSVID(54);
            m_gem.SetFormatCodeTRACEID(54);

            ///////////////////////////////////////////////////////////////////////
            //				Remote Command 를 미리 추가 해 주어야 함
            /*
            m_gem.AddRemoteCommand("START");
            m_gem.AddRemoteCommand("STOP");
            m_gem.AddRemoteCommand("PPSELECT");
            m_gem.AddRemoteCommand("PP-SELECT");

            m_gem.AddRemoteCommand("LOCAL");
            m_gem.AddRemoteCommand("REMOTE");
             * 
             * 
            const string mes_info_reply         = "MES_INFO_REPLY";
            const string lot_info               = "LOT_INFO";
            const string lot_confirm            = "LOT_CONFIRM";
            const string lot_confirm_result     = "LOT_CONFIRM_RESULT";
            const string lot_cancel_result      = "LOT_CANCEL_RESULT";
            const string send_remote_control    = "SEND_REMOTECONTROL";
            const string consumable_set_result  = "CONSUMABLE_SET_RESULT";
            const string durable_set_result     = "DURABLE_SET_RESULT";
            * 
            */

            /* ++++++++++++++++++++++++++++++++++++++++++++++++++++++++ */
            m_gem.AddRemoteCommand(RCMD.pp_select);
            m_gem.AddRemoteCommand(RCMD.req_lot_trackin);
            m_gem.AddRemoteCommand(RCMD.cancel);
            m_gem.AddRemoteCommand(RCMD.req_loss_window);

            //>>22.1208 HK.PARK RCMD 변수는 있는데 왜 AddRemoteCommand 안한거지 ? why?? --?
            m_gem.AddRemoteCommand(RCMD.lot_validation);
            m_gem.AddRemoteCommand(RCMD.control_remote);
            m_gem.AddRemoteCommand(RCMD.control_local);
            m_gem.AddRemoteCommand(RCMD.control_offline);
            //<<

            /* ++++++++++++++++++++++++++++++++++++++++++++++++++++++++ */

            //////////////////////////////
            //		Start전 Config파일에 Setting 정보를 써줌
            WriteConfigFile();
            try
            {
                short nGemStart = m_gem.Start();
                if (nGemStart == 0)
                {
                    m_gem.EnableCommunication();
                    CMES.m_nRequestControl = (uint)ControlState.Manual;
                    labelConnectstate.Text = "DISCONNECTED";
                    //labelConnectstate.BackColor = Color.Green;
                    m_gem.GoOnlineLocal();
                    btnStop.Enabled = true;
                    btnStart.Enabled = false;
                    btnStart.BackColor = Color.Silver;
                    btnStop.BackColor = Color.White;
                    AddLog("GEM PROCESS STARTED");
                }
            }
            catch (Exception)
            {
                m_gem.Stop();
                CMES.bConnected = false;

                labelControlstate.Text = "OFFLINE";
                labelControlstate.BackColor = Color.Red;
                btnStop.Enabled = false;
                btnStart.Enabled = true;
                btnStop.BackColor = Color.Silver;
                btnStart.BackColor = Color.White;
                labelConnectstate.Text = "DISCONNECTED";
                labelConnectstate.BackColor = Color.Red;
                AddLog("GEM PROCESS STOPPED");
            }
            ////////////////////////////////////////////////////////////////////////// JobConfirm을 사용하지 않는다.
        }

        public void SetRealTimeData()
        {
            m_gem.SetCurrentStatusValue(SVID.materialid_1_count, BLADE_.Data[(int)eSpindle.Sp1].CurCount.ToString());
            m_gem.SetCurrentStatusValue(SVID.materialid_2_count, BLADE_.Data[(int)eSpindle.Sp2].CurCount.ToString());
            m_gem.SetCurrentStatusValue(SVID.sp1_current, BLADE_.Sts[(int)eSpindle.Sp1].ActCur.ToString());
            m_gem.SetCurrentStatusValue(SVID.sp2_current, BLADE_.Sts[(int)eSpindle.Sp2].ActCur.ToString());
            m_gem.SetCurrentStatusValue(SVID.drive_air, CAI.Measure[CAI.DIRVE_AIR].ToString());
            m_gem.SetCurrentStatusValue(SVID.blow_air1, CAI.Measure[CAI.BLOW_AIR1].ToString());
            m_gem.SetCurrentStatusValue(SVID.blow_air2, CAI.Measure[CAI.BLOW_AIR2].ToString());
            m_gem.SetCurrentStatusValue(SVID.spindle_air, CAI.Measure[CAI.SPINDLE_AIR].ToString());

            if (CBit.Is[CBit.St1DicingStart])
            {
                m_gem.SetCurrentStatusValue(SVID.work_vacuum, CAI.Measure[CAI.STAGE1_WORK_VAC].ToString());
            }
            else if (CBit.Is[CBit.St2DicingStart])
            {
                m_gem.SetCurrentStatusValue(SVID.work_vacuum, CAI.Measure[CAI.STAGE2_WORK_VAC].ToString());
            }

            m_gem.SetCurrentStatusValue(SVID.clean_vacuum, CAI.Measure[CAI.SPINDLE_WORK_VAC].ToString());
            m_gem.SetCurrentStatusValue(SVID.sp1_water_cooling, CWT.Water[CWT.SP1_COOLING_WATER].ToString());
            m_gem.SetCurrentStatusValue(SVID.sp1_water_cutting, CWT.Water[CWT.SP1_DICING_NOZZLE_WATER].ToString());
            m_gem.SetCurrentStatusValue(SVID.sp2_water_cooling, CWT.Water[CWT.SP2_COOLING_WATER].ToString());
            m_gem.SetCurrentStatusValue(SVID.sp2_water_cutting, CWT.Water[CWT.SP2_DICING_NOZZLE_WATER].ToString());
            m_gem.SetCurrentStatusValue(SVID.water_curtain, CWT.Water[CWT.SP1_WATER_CURTAIN].ToString());
            m_gem.SetCurrentStatusValue(SVID.cleaner_spin_nozzle, CWT.Water[CWT.NOZZLE_WATER].ToString());
            m_gem.SetCurrentStatusValue(SVID.water_nc_nozzle1, CWT.Water[CWT.SP1_NCS_WATER].ToString()); //Water_NC_Nozzle1
            m_gem.SetCurrentStatusValue(SVID.water_nc_nozzle2, CWT.Water[CWT.SP2_NCS_WATER].ToString()); //Water_NC_Nozzle2
            m_gem.SetCurrentStatusValue(SVID.torque_x1, CM.STS[CM.TableX1].CurrentRatio.ToString());
            m_gem.SetCurrentStatusValue(SVID.torque_x2, CM.STS[CM.TableX2].CurrentRatio.ToString());
            m_gem.SetCurrentStatusValue(SVID.torque_y1, CM.STS[CM.SpindleY1].CurrentRatio.ToString());
            m_gem.SetCurrentStatusValue(SVID.torque_y2, CM.STS[CM.SpindleY2].CurrentRatio.ToString());
            m_gem.SetCurrentStatusValue(SVID.torque_z1, CM.STS[CM.SpindleZ1].CurrentRatio.ToString());
            m_gem.SetCurrentStatusValue(SVID.torque_z2, CM.STS[CM.SpindleZ2].CurrentRatio.ToString());
            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

            //FDC DISPLAY
            FDC.DATA_FDC[FDC.Spindle1_RPM_Curr].Value = BLADE_.Sts[(int)eSpindle.Sp1].ActCur.ToString();
            FDC.DATA_FDC[FDC.Spindle2_RPM_Curr].Value = BLADE_.Sts[(int)eSpindle.Sp2].ActCur.ToString();
            FDC.DATA_FDC[FDC.Drive_Air].Value = CAI.Measure[CAI.DIRVE_AIR].ToString();
            FDC.DATA_FDC[FDC.Blow1_Air].Value = CAI.Measure[CAI.BLOW_AIR1].ToString();
            FDC.DATA_FDC[FDC.Blow2_Air].Value = CAI.Measure[CAI.BLOW_AIR2].ToString();
            FDC.DATA_FDC[FDC.Spindle_Air].Value = CAI.Measure[CAI.SPINDLE_AIR].ToString();

            if (CBit.Is[CBit.St1DicingStart])
            {
                FDC.DATA_FDC[FDC.Work_Vacuum].Value = CAI.Measure[CAI.STAGE1_WORK_VAC].ToString();
            }
            else if (CBit.Is[CBit.St2DicingStart])
            {
                FDC.DATA_FDC[FDC.Work_Vacuum].Value = CAI.Measure[CAI.STAGE2_WORK_VAC].ToString();
            }

            FDC.DATA_FDC[FDC.Clean_Vacuum].Value = CAI.Measure[CAI.SPINDLE_WORK_VAC].ToString();
            FDC.DATA_FDC[FDC.SP1_WaterCooling].Value = CWT.Water[CWT.SP1_COOLING_WATER].ToString();
            FDC.DATA_FDC[FDC.Sp1_WaterCutting].Value = CWT.Water[CWT.SP1_DICING_NOZZLE_WATER].ToString();
            FDC.DATA_FDC[FDC.SP2_WaterCooling].Value = CWT.Water[CWT.SP2_COOLING_WATER].ToString();
            FDC.DATA_FDC[FDC.Sp2_WaterCutting].Value = CWT.Water[CWT.SP2_DICING_NOZZLE_WATER].ToString();
            FDC.DATA_FDC[FDC.Water_Curtain].Value = CWT.Water[CWT.SP1_WATER_CURTAIN].ToString();
            FDC.DATA_FDC[FDC.Cleaner_SpinNozzle].Value = CWT.Water[CWT.NOZZLE_WATER].ToString();
            FDC.DATA_FDC[FDC.Water_NC_Nozzle1].Value = CWT.Water[CWT.SP1_NCS_WATER].ToString();
            FDC.DATA_FDC[FDC.Water_NC_Nozzle2].Value = CWT.Water[CWT.SP2_NCS_WATER].ToString();
            FDC.DATA_FDC[FDC.Torque_X1_Axis].Value = CM.STS[CM.TableX1].CurrentRatio.ToString();
            FDC.DATA_FDC[FDC.Torque_X2_Axis].Value = CM.STS[CM.TableX2].CurrentRatio.ToString();
            FDC.DATA_FDC[FDC.Torques_Y1_Axis].Value = CM.STS[CM.SpindleY1].CurrentRatio.ToString();
            FDC.DATA_FDC[FDC.Torques_Y2_Axis].Value = CM.STS[CM.SpindleY2].CurrentRatio.ToString();
            FDC.DATA_FDC[FDC.Torques_Z1_Axis].Value = CM.STS[CM.SpindleZ1].CurrentRatio.ToString();
            FDC.DATA_FDC[FDC.Torques_Z2_Axis].Value = CM.STS[CM.SpindleZ2].CurrentRatio.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (CBit.Check(CBit.MesSendFirstAutoRun)) Lot_Start();  // 1초 단위로 VID에 시간 설정
            LBL_USER_ID.Text = CMES.svvalue.userid;
            LBL_USER_NAME.Text = CMES.svvalue.username;

            SetDcolData();
            SetRealTimeData();
            if (SendAcs >= 300) {
                SendAcs = 0;
                if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.WRITE_EES_FDC();
            } // 1sec = 180초에 1번 
            SendAcs++;


            btn_product_mode1.BackColor = CMES.bProductMode ? Color.Green : Color.White;
            btn_product_mode2.BackColor = CMES.bProductMode ? Color.White : Color.Green;

            lIP.Text = m_gem.IP;
            lPORT.Text = m_gem.Port.ToString();
            btn_offline_data.Enabled = (DATA_.eLoginLevel > eLogLevel.ENG) ? true : false;

            if (CBit.Check(CBit.MesSendLotend)) Process_End();
            if (CBit.Is[CBit.MesWaitLotend]) btn_lotend.BackColor = Color.Green;

            if (DATA_.eMCStatus == eMachineStatus.AUTO) SetProcessState((int)EquipmentState.Run);
            else if ((DATA_.eMCStatus == eMachineStatus.EMSSTOP) || (DATA_.eMCStatus == eMachineStatus.ERRSTOP) || (DATA_.eMCStatus == eMachineStatus.READYSTOP))
            {
                if (CMES.bErrReset) SetProcessState((int)EquipmentState.Idle);
                else if (!DATA_.bInitialComplete) SetProcessState((int)EquipmentState.Idle);
                else SetProcessState((int)EquipmentState.Down);
            }
            else if ((DATA_.eMCStatus == eMachineStatus.USERSTOP)) SetProcessState((int)EquipmentState.Stop);
            else SetProcessState((int)EquipmentState.Idle);

            string strTIME = "";
            DateTime now = DateTime.Now;
            if (CMES.m_nTimeFormat == 0)
            {
                strTIME = now.ToString("yyyy") + now.ToString("MM") + now.ToString("dd") + now.ToString("HH") + now.ToString("mm") + now.ToString("ss");
                strTIME = strTIME.Substring(2, strTIME.Length - 2);
            }
            else if (CMES.m_nTimeFormat == 1)
            {
                strTIME = now.ToString("yyyy") + now.ToString("MM") + now.ToString("dd") + now.ToString("HH") + now.ToString("mm") + now.ToString("ss") + "00";
            }
            m_gem.SetCurrentStatusValue(SVID.clock, strTIME);
            lIP.BackColor =  CMES.bConnected ? Color.LemonChiffon : Color.MistyRose;
            lbLotStart.BackColor = CBit.Is[CBit.LotStart] ? Color.Lime : Color.White;
            btn_centeroffset_log.Enabled = !CBit.Is[CBit.LotStart];

            if ((labelControlstate.Text == "ONLINE/TRACKIN" || labelControlstate.Text == "ONLINE/RMSON") && bFirst) {
                bFirst = false;
                AddSVID();          //SVID 추가
                AddCEID();          //CEID[EVENT] 추가
                AddECID();          //ECID 추가
                AddALID();			//ALID[ALARM] 추가
            }

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) {
                labelConnectstate.Visible = false;
                labelControlstate.Visible = false;
                AcsControlstate.Visible = true;
                AcsControlstate.Text = CStr.Is[CStr.ACS_STATE] == "0" ? "OFF-LINE" : "ON-LINE";
                AcsControlstate.BackColor = CStr.Is[CStr.ACS_STATE] == "0" ? Color.Red : Color.Lime;

                tabLotid.Text = CStr.Is[CStr.ACS_LOT];
                tabModel.Text = CStr.Is[CStr.ACS_MODEL];
                tabRecipe.Text = CStr.Is[CStr.ACS_PPID];
                tabStarttime.Text = CStr.Is[CStr.ACS_REQUEST_TIME];

                btnRemote.Visible = false;
                btnLocal.Visible = false;
                btn_offline_data.Visible = false;
                btn_RequestLotTrackIn.Visible = false;

                if (DATA_.eMCStatus == eMachineStatus.AUTO) tabState.Text = "Run";
                else if (DATA_.bOnERROR) tabState.Text = "Down";
                else tabState.Text = "";

                btn_readlot.Enabled = true;
            }
            else {
                labelConnectstate.Visible = true;
                labelControlstate.Visible = true;
                AcsControlstate.Visible = false;

                btnRemote.Visible = true;
                btnLocal.Visible = true;
                btn_offline_data.Visible = true;
                btn_RequestLotTrackIn.Visible = true;
            } 
            MointoringValue(); //삼성요청 1초에 반복씩 호출
        }
        public void MointoringValue() {
            if (DATA_.eMCStatus != eMachineStatus.AUTO) {
                lb2Sec.BackColor = Color.White;
                lb5Sec.BackColor = Color.White;
                mon2sec = 0;
                mon5sec = 0;
                return;
            }

            if (mon2sec >= 1) {
                mon2sec = 0;
                DATA_.monitoring_2sec = !DATA_.monitoring_2sec;
                if (CBit.Is[CBit.LDPkrMask]) {
                    LogWR_.MonitoringPara(MonitorItem.PickerVacuum, CAI.Measure[CAI.LD_PKR_VAC].ToString());
                } // 로더 피커 진행
                else {
                    LogWR_.MonitoringPara(MonitorItem.PickerVacuum, "");
                }

                if (CBit.Is[CBit.ULDPkrMask]) { } //언로더 피커 진행

                if (CBit.Is[CBit.Stage1Mask]) {  } //작업테이블1 진행
                if (CBit.Is[CBit.St1DicingRunning]) {
                    LogWR_.MonitoringPara(MonitorItem.Spindle1_CoolingWaterLevel, CWT.Water[CWT.SP1_COOLING_WATER].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Spindle2_CoolingWaterLevel, CWT.Water[CWT.SP2_COOLING_WATER].ToString());

                    LogWR_.MonitoringPara(MonitorItem.Blow1, CAI.Measure[CAI.BLOW_AIR1].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Blow2, CAI.Measure[CAI.BLOW_AIR2].ToString());
                    LogWR_.MonitoringPara(MonitorItem.SpindleAir, CAI.Measure[CAI.SPINDLE_AIR].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Work1_Vacuum, CAI.Measure[CAI.STAGE1_WORK_VAC].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Spindle1_Rpm, Iverter.mConvActRPM[(int)eSpindle.Sp1].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Spindle2_Rpm, Iverter.mConvActRPM[(int)eSpindle.Sp2].ToString());
                } //작업테이블1 다이싱 진행
                else {
                    LogWR_.MonitoringPara(MonitorItem.Work1_Vacuum, "");
                }

                if (CBit.Is[CBit.Stage2Mask]) { } //작업테이블2 진행
                if (CBit.Is[CBit.St2DicingRunning]) {
                    LogWR_.MonitoringPara(MonitorItem.Spindle1_CoolingWaterLevel, CWT.Water[CWT.SP1_COOLING_WATER].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Spindle2_CoolingWaterLevel, CWT.Water[CWT.SP2_COOLING_WATER].ToString());

                    LogWR_.MonitoringPara(MonitorItem.Blow1, CAI.Measure[CAI.BLOW_AIR1].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Blow2, CAI.Measure[CAI.BLOW_AIR2].ToString());
                    LogWR_.MonitoringPara(MonitorItem.SpindleAir, CAI.Measure[CAI.SPINDLE_AIR].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Work2_Vacuum, CAI.Measure[CAI.STAGE2_WORK_VAC].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Spindle1_Rpm, Iverter.mConvActRPM[(int)eSpindle.Sp1].ToString());
                    LogWR_.MonitoringPara(MonitorItem.Spindle2_Rpm, Iverter.mConvActRPM[(int)eSpindle.Sp2].ToString());
                } //작업테이블2 다이싱 진행
                else {
                    LogWR_.MonitoringPara(MonitorItem.Work2_Vacuum, "");
                }

                if (CBit.Is[CBit.CleanerTableCleaning]) {
                    LogWR_.MonitoringPara(MonitorItem.CleanerTableVacuum, CAI.Measure[CAI.SPINDLE_WORK_VAC].ToString());
                } //클리너 테이블 작업 진행
                else {
                    LogWR_.MonitoringPara(MonitorItem.CleanerTableVacuum, "");
                }
            }
            else mon2sec++;

            if (mon5sec >= 4) {
                mon5sec = 0;
                DATA_.monitoring_5sec = !DATA_.monitoring_5sec;
            
            }
            else mon5sec++;

            lb2Sec.BackColor = DATA_.monitoring_2sec ? Color.Lime : Color.White;
            lb5Sec.BackColor = DATA_.monitoring_5sec ? Color.Lime : Color.White;
        }

        private void timer_Gemstart_Tick(object sender, EventArgs e)
        {
            timer_Gemstart.Enabled = false;
            GemStart();
        }

        public void ReadConfigFile()
        {
            string strValue;
            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_PORT, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nPort = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_DEVICEID, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nDeviceID = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_T3, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nT3 = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_T5, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nT5 = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_T6, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nT6 = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_T7, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nT7 = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_T8, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nT8 = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_LINKTEST, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nLinkInterval = uint.Parse(strValue);

            strValue = CMES.GetIniValue(ECID.HSMS, ECID.HSMS_RETRY, CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nRetry = uint.Parse(strValue);

            CMES.ecvalue.m_strIP = CMES.GetIniValue(ECID.HSMS, "IP", CMES.fi.Directory.FullName + @"\GEM.INI");

            CMES.ecvalue.m_strMODE = CMES.GetIniValue(ECID.HSMS, "MODE", CMES.fi.Directory.FullName + @"\GEM.INI");

            strValue = CMES.GetIniValue(ECID.HSMS, "CTTIME", CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nCTTime = uint.Parse(strValue);

            strValue = CMES.GetIniValue("GEM", "DefaultCommState", CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nDefaultCommState = uint.Parse(strValue);

            strValue = CMES.GetIniValue("GEM", "DefaultControlState", CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "")
            {
                if (strValue == "OFFLINE") CMES.m_nDefaultControlState = (uint)ControlState.Offline;
                else if (strValue == "LOCAL") CMES.m_nDefaultControlState = (uint)ControlState.Manual;
                else if (strValue == "LOCAL") CMES.m_nDefaultControlState = (uint)ControlState.TrackIn;
                else if (strValue == "REMOTE") CMES.m_nDefaultControlState = (uint)ControlState.Remote;
            }

            strValue = CMES.GetIniValue("GEM", "CommRequestTimeout", CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.ecvalue.m_nCommReqeustTimeout = uint.Parse(strValue);

            CMES.m_szModelName = CMES.GetIniValue("GEM", "MDLN", CMES.fi.Directory.FullName + @"\GEM.INI");
            CMES.m_szSoftRev = CMES.GetIniValue("GEM", "SOFTREV", CMES.fi.Directory.FullName + @"\GEM.INI");

            strValue = CMES.GetIniValue("GEM", "TimeFormat", CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.m_nTimeFormat = uint.Parse(strValue);

            strValue = CMES.GetIniValue("GEM", "IdleTime", CMES.fi.Directory.FullName + @"\GEM.INI");
            if (strValue != "") CMES.m_nIdleTime = uint.Parse(strValue);
        }

        public void WriteConfigFile()
        {
            string strValue;
            strValue = CMES.ecvalue.m_nPort.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_PORT, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");

            strValue = CMES.ecvalue.m_nDeviceID.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_DEVICEID, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");

            strValue = CMES.ecvalue.m_nT3.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_T3, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.T3, strValue);

            strValue = CMES.ecvalue.m_nT5.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_T5, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.T5, strValue);

            strValue = CMES.ecvalue.m_nT6.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_T6, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.T6, strValue);

            strValue = CMES.ecvalue.m_nT7.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_T7, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.T7, strValue);

            strValue = CMES.ecvalue.m_nT8.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_T8, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.T8, strValue);

            strValue = CMES.ecvalue.m_nLinkInterval.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_LINKTEST, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.LINKTEST, strValue);

            strValue = CMES.ecvalue.m_nRetry.ToString();
            CMES.SetIniValue(ECID.HSMS, ECID.HSMS_RETRY, strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.RETRY, strValue);

            CMES.SetIniValue(ECID.HSMS, "IP", CMES.ecvalue.m_strIP, CMES.fi.Directory.FullName + @"\GEM.INI");

            CMES.SetIniValue(ECID.HSMS, "MODE", CMES.ecvalue.m_strMODE, CMES.fi.Directory.FullName + @"\GEM.INI");

            strValue = CMES.ecvalue.m_nCTTime.ToString();
            CMES.SetIniValue(ECID.HSMS, "CTTIME", strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.CONVERSATION_TIMEOUT, strValue);

            strValue = CMES.ecvalue.m_nDefaultCommState.ToString();
            CMES.SetIniValue("GEM", "DefaultCommState", strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.DEFAULT_COMM_STATE, strValue);

            if (CMES.m_nDefaultControlState == (uint)ControlState.Offline) CMES.SetIniValue("GEM", "DefaultControlState", "OFFLINE", CMES.fi.Directory.FullName + @"\GEM.INI");
            else if (CMES.m_nDefaultControlState == (uint)ControlState.Manual) CMES.SetIniValue("GEM", "DefaultControlState", "MANUAL", CMES.fi.Directory.FullName + @"\GEM.INI");
            else if (CMES.m_nDefaultControlState == (uint)ControlState.TrackIn) CMES.SetIniValue("GEM", "DefaultControlState", "TRACKIN", CMES.fi.Directory.FullName + @"\GEM.INI");
            else if (CMES.m_nDefaultControlState == (uint)ControlState.Remote) CMES.SetIniValue("GEM", "DefaultControlState", "RMSON", CMES.fi.Directory.FullName + @"\GEM.INI");
            strValue = CMES.m_nDefaultControlState.ToString();
            m_gem.SetEquipConstValue(ECID.DEFAULT_CONTROL_STATE, strValue);

            strValue = CMES.ecvalue.m_nCommReqeustTimeout.ToString();
            CMES.SetIniValue("GEM", "CommRequestTimeout", strValue, CMES.fi.Directory.FullName + @"\GEM.INI");
            m_gem.SetEquipConstValue(ECID.ESTABLISH_TIMEOUT, strValue);
        }

        public void AddSVID()
        {
            string filePath = CMES.fi.Directory.FullName + @"\FILE_SVID.txt";
            FileInfo isfile = new FileInfo(filePath);
            if (isfile.Exists == true)
            {
                using (FileStream fsIn = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (StreamReader sr = new StreamReader(fsIn))
                    {
                        while (sr.Peek() > -1)
                        {
                            string input = sr.ReadLine();
                            char[] Separators = new char[] { '\t' };
                            string[] SplitNum = input.Split(Separators, StringSplitOptions.RemoveEmptyEntries);

                            bool b = m_gem.AddSVID(Convert.ToInt32(SplitNum[0]), SplitNum[1], SplitNum[2], "");
                            LogWR_.DebugPrint("SVID " + Convert.ToInt32(SplitNum[0]) + " " + SplitNum[1] + " " + SplitNum[2], true);
                            //if (!b) MessageBox.Show("DDD");
                        }
                        sr.Close();
                    }
                    fsIn.Close();
                }
            }
            m_gem.SetCurrentStatusValue(SVID.current_recipeid, DATA_.sJobName); //22.1026 HK.PARK -> EES 그룹에 변경 요청 DATA_.sGroupName + "//" + DATA_.sJobName 대기 중
            m_gem.SetCurrentStatusValue(SVID.materialid_1, BLADE_.Data[(int)eSpindle.Sp1].Spec);
            m_gem.SetCurrentStatusValue(SVID.materialid_2, BLADE_.Data[(int)eSpindle.Sp2].Spec);
            m_gem.SetCurrentStatusValue(SVID.userid, CMES.svvalue.userid);
        }
        public void AddCEID()
        {
            string filePath = CMES.fi.Directory.FullName + @"\FILE_CEID.txt";
            FileInfo isfile = new FileInfo(filePath);
            if (isfile.Exists == true)
            {
                using (FileStream fsIn = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (StreamReader sr = new StreamReader(fsIn))
                    {
                        while (sr.Peek() > -1)
                        {
                            string input = sr.ReadLine();
                            char[] Separators = new char[] { '\t' };
                            string[] SplitNum = input.Split(Separators, StringSplitOptions.RemoveEmptyEntries);

                            m_gem.AddCEID(int.Parse(SplitNum[0]), SplitNum[1], "");
                            LogWR_.DebugPrint("CEID " + Convert.ToInt32(SplitNum[0]) + " " + SplitNum[1], true);
                        }
                        sr.Close();
                    }
                    fsIn.Close();
                }
            }
        }
        public void AddECID()
        {
            m_gem.AddECID(ECID.ESTABLISH_TIMEOUT, "EstablishCommTimeOut", "", "U2");
            m_gem.SetEquipConstRange(ECID.ESTABLISH_TIMEOUT, "1", "60");
            m_gem.SetEquipConstValue(ECID.ESTABLISH_TIMEOUT, CMES.ecvalue.m_nCommReqeustTimeout.ToString());

            m_gem.AddECID(ECID.PORT_ID, "PortNumber", "", "A");
            m_gem.SetEquipConstRange(ECID.PORT_ID, "2001", "9999");
            m_gem.SetEquipConstValue(ECID.PORT_ID, CMES.ecvalue.m_nPort.ToString());
            //m_editPort.Text = m_nPort.ToString();

            m_gem.AddECID(ECID.DEVICEID, "DeviceID", "", "A");
            m_gem.SetEquipConstRange(ECID.DEVICEID, "0", "255");
            m_gem.SetEquipConstValue(ECID.DEVICEID, CMES.ecvalue.m_nDeviceID.ToString());
            //m_editDevid.Text = m_nDeviceID.ToString();

            m_gem.AddECID(ECID.T3, "T3 Timeout", "second", "U1");
            m_gem.SetEquipConstRange(ECID.T3, "1", "120");
            m_gem.SetEquipConstValue(ECID.T3, CMES.ecvalue.m_nT3.ToString());
            //m_editT3.Text = m_nT3.ToString();

            m_gem.AddECID(ECID.T5, "T5 Timeout", "second", "U1");
            m_gem.SetEquipConstRange(ECID.T5, "1", "240");
            m_gem.SetEquipConstValue(ECID.T5, CMES.ecvalue.m_nT5.ToString());
            //m_editT5.Text = m_nT5.ToString();

            m_gem.AddECID(ECID.T6, "T6 Timeout", "second", "U1");
            m_gem.SetEquipConstRange(ECID.T6, "1", "240");
            m_gem.SetEquipConstValue(ECID.T6, CMES.ecvalue.m_nT6.ToString());
            //m_editT6.Text = m_nT6.ToString();

            m_gem.AddECID(ECID.T7, "T7 Timeout", "second", "U1");
            m_gem.SetEquipConstRange(ECID.T7, "1", "240");
            m_gem.SetEquipConstValue(ECID.T7, CMES.ecvalue.m_nT7.ToString());
            //m_editT7.Text = m_nT7.ToString();

            m_gem.AddECID(ECID.T8, "T8 Timeout", "second", "U1");
            m_gem.SetEquipConstRange(ECID.T8, "1", "120");
            m_gem.SetEquipConstValue(ECID.T8, CMES.ecvalue.m_nT8.ToString());
            //m_editT8.Text = m_nT8.ToString();

            m_gem.AddECID(ECID.CONVERSATION_TIMEOUT, "ConversationTimeout", "", "U1");  // CT Time을 Setting
            m_gem.SetEquipConstRange(ECID.CONVERSATION_TIMEOUT, "1", "60");
            m_gem.SetEquipConstValue(ECID.CONVERSATION_TIMEOUT, CMES.ecvalue.m_nCTTime.ToString());

            m_gem.AddECID(ECID.LINKTEST, "LinkTestInterVal", "second", "U1");
            m_gem.SetEquipConstRange(ECID.LINKTEST, "0", "240");
            m_gem.SetEquipConstValue(ECID.LINKTEST, CMES.ecvalue.m_nLinkInterval.ToString());
            //m_editLinkTest.Text = m_nLinkInterval.ToString();

            m_gem.AddECID(ECID.RETRY, "RetryLimit", "Count", "U1");
            m_gem.SetEquipConstRange(ECID.RETRY, "0", "3");
            m_gem.SetEquipConstValue(ECID.RETRY, CMES.ecvalue.m_nRetry.ToString());
            //m_editRetry.Text = m_nRetry.ToString();

            m_gem.AddECID(ECID.DEFAULT_COMM_STATE, "DefaultCommState", "", "U1");
            m_gem.SetEquipConstRange(ECID.DEFAULT_COMM_STATE, "0", "5");
            if (CMES.ecvalue.m_nDefaultCommState == 0) m_gem.SetEquipConstValue(ECID.DEFAULT_COMM_STATE, "1");
            else if (CMES.ecvalue.m_nDefaultCommState == 1) m_gem.SetEquipConstValue(ECID.DEFAULT_COMM_STATE, "3");

            m_gem.AddECID(ECID.DEFAULT_CONTROL_STATE, "DefaultControlState", "", "U1");
            m_gem.SetEquipConstRange(ECID.DEFAULT_CONTROL_STATE, "0", "4");
            m_gem.SetEquipConstValue(ECID.DEFAULT_CONTROL_STATE, CMES.m_nDefaultControlState.ToString());
        }
        public void AddALID()
        {
            string filePath = CMES.fi.Directory.FullName + @"\FILE_ALARM.txt";
            FileInfo isfile = new FileInfo(filePath);
            if (isfile.Exists == true)
            {
                using (FileStream fsIn = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (StreamReader sr = new StreamReader(fsIn))
                    {
                        while (sr.Peek() > -1)
                        {
                            string input = sr.ReadLine();
                            char[] Separators = new char[] { '\t' };
                            string[] SplitNum = input.Split(Separators, StringSplitOptions.RemoveEmptyEntries);

                            m_gem.AddAlarmID(int.Parse(SplitNum[0]), SplitNum[2], SplitNum[1]); // ALID, ptr, strALCD
                        }
                        sr.Close();
                    }
                    fsIn.Close();
                }
            }
        }

        public void AddLossList()
        {
            //string filePath = fileinfo.Directory.FullName + @"\FILE_LOSS.txt";
            //string[] lineOfContents = File.ReadAllLines(filePath, Encoding.Default);

            //m_pLossReport.AddLossString("이유를 선택하시오.");
            //foreach (var line in lineOfContents)
            //{
            //    string[] tokens = line.Split('\n');
            //    m_pLossReport.AddLossString(tokens[0]);
            //}
        }

        public void OnS7F1W(int lMsgId)
        {
            ///////////  Process Program load inquired(PPI)
            string strPPID = "";
            int nLength = 0;
            short nPPGNT = 0x01;

            m_gem.GetListItemOpen(lMsgId);
            //GetAsciiItem((long)lMsgId, strPPID);	//Device Name을 strPPID에 담아 줌
            m_gem.GetAsciiItem(lMsgId, ref strPPID);
            m_gem.GetU2Item(lMsgId, ref nLength);
            m_gem.GetListItemClose(lMsgId);

            AddLog(strPPID);

            int rMsgId = m_gem.CreateReplyMsg(lMsgId);

            m_gem.AddBinaryItem(rMsgId, ref nPPGNT, 1);

            ///////// PPGNT의 응답값 /////////////////
            // 0 : OK
            // 1 : Already Have
            // 2 : No space
            // 3 : Invalid PPID
            // 4 : Busy, try Later
            // 5 : Will not accept

            m_gem.SendMsg(rMsgId);
        }

        public void OnS7F3W(int lMsgId)
        {
            ///////////  Process Program Send(PPS)
            string strPPID = "";
            short nACKC7 = 0x03;
            string strFilename;

            m_gem.GetListItemOpen(lMsgId);
            //GetAsciiItem((long)lMsgId, strPPID);	//Device Name을 strPPID에 담아 줌

            m_gem.GetAsciiItem(lMsgId, ref strPPID);

            strFilename = strPPID + ".rcp";
            m_gem.GetFileBinaryItem(lMsgId, strFilename);

            m_gem.GetListItemClose(lMsgId);

            AddLog(strPPID);

            int rMsgId = m_gem.CreateReplyMsg(lMsgId);

            m_gem.AddBinaryItem(rMsgId, ref nACKC7, 1);

            ///////// ACKC7의 응답값 /////////////////
            // 0 : Accepted
            // 1 : Permission not granted
            // 2 : Length error
            // 3 : Matrix overflow
            // 4 : PPID not found
            // 5 : Mode unsupported
            // 6 : Command will be performed

            m_gem.SendMsg(rMsgId);
        }

        //	20100701 
        //	Process Program Reqeust에 대한 응답 작성 부분
        public void OnS7F5W(int lMsgId)
        {
            string strPPID = "";
            m_gem.GetAsciiItem(lMsgId, ref strPPID);

            //strPPID에 들어 있는 Device Name으로 해당 Device에 대한 파일 생성하여 그 Path Name을 반한하는 함수를 만들어서 사용
            string strPathName = strPPID + ".rcp";

            //S7F6을 생성하는 부분
            int rMsgId = m_gem.CreateReplyMsg(lMsgId);

            m_gem.OpenListItem(rMsgId);
            if (strPathName != "")		//해당 DeviceFile 이 존재 하면 추가 없다면 추가 하지 않음
            {
                m_gem.AddAsciiItem(rMsgId, strPPID, strPPID.Length);
                m_gem.AddFileBinaryItem(rMsgId, strPathName);	//File PathName을 기반으로 파일을 추가 함
            }
            m_gem.CloseListItem(rMsgId);
            m_gem.SendMsg(rMsgId);			//Host로 S7F6 전송
        }

        public void SetProcessState(int nState)    //이장비의 상태를 보고하기 위한 함수로 장비의 상태가 변할때마다 호출하여 이벤트를 발생시켜야 한다. (2: Idle 5: run 6:정지)
        {
            if (btnStart.Enabled) return;
            if (CMES.m_nEqState != (uint)nState)
            { //변경 보고
                CMES.m_nEqState = (uint)nState;
                m_gem.SetCurrentStatusValue(SVID.equipment_state, nState.ToString());
                switch (nState)
                {
                    case (int)EquipmentState.Run:
                        lbl_ees_prc_state.Text = "RUN";
                        lbl_ees_prc_state.BackColor = Color.Green;
                        break;
                    case (int)EquipmentState.Stop:
                        lbl_ees_prc_state.Text = "STOP";
                        lbl_ees_prc_state.BackColor = Color.Orange;
                        break;
                    case (int)EquipmentState.Idle:
                        lbl_ees_prc_state.Text = "IDLE";
                        lbl_ees_prc_state.BackColor = Color.Yellow;
                        break;
                    case (int)EquipmentState.Down:
                        lbl_ees_prc_state.Text = "SUDDEN STOP";
                        lbl_ees_prc_state.BackColor = Color.Red;
                        break;
                }
                m_gem.SendEventReport(CEID.report_equipment_state);

                if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.EQP_Status(nState.ToString()); //Run = 1, Idle = 2, Stop = 3, Down = 4
            }
            DATA_.nEqpState = nState;
        }

        public void GetAsciiItem(long lMsgId, string strBuff)
        {
            int nSize = m_gem.GetAsciiItem((int)lMsgId, ref strBuff);
        }

        public void OnS7F19W(int lMsgId)
        {
            //20100701
            //listPPID는 전역 변수 입니다. Host로 부터 Recipe ID List Request 가 왔으므로 해당 Recipe List를 전송해야 합니다.
            //이 함수를 타는 시점에 listPPID에 Recipe List를 Update 하는 부분을 추가 해 두면 됩니다.

            List<string> listPPID = new List<string>();
            string filePath = PATH_.GROUP + "EES";
            DirectoryInfo Info = new DirectoryInfo(filePath);
            if (Info.Exists)
            {
                string[] fileEntries = Directory.GetFiles(filePath, "*.job");
                foreach (string file in fileEntries)
                    listPPID.Add(Path.GetFileName(file));
            }
            else
            {
                int nMsgId = m_gem.CreateReplyMsg(lMsgId);

                m_gem.OpenListItem(nMsgId);
                m_gem.CloseListItem(nMsgId);
                m_gem.SendMsg(nMsgId);
                return;
            }

            int nCount = listPPID.Count;
            /// 현재 장비에 저장된 Recipe목록을 Host로 보내는 부분
            int rMsgId = m_gem.CreateReplyMsg(lMsgId);
            m_gem.OpenListItem(rMsgId);
            for (int i = 0; i < nCount; i++)
            {
                CMES.strPPID = listPPID[i];
                CMES.strPPID = CMES.strPPID.Substring(0, CMES.strPPID.Length - 4);
                m_gem.AddAsciiItem(rMsgId, CMES.strPPID, CMES.strPPID.Length);
                AddLog(CMES.strPPID);
            }
            m_gem.CloseListItem(rMsgId);
            m_gem.SendMsg(rMsgId);

            listPPID.Clear();
        }
        public void OnS7F23W(int lMsgId)
        {
            string strPpid = "";
            string strCcode = "";
            string strId = "";
            string strVid = "";
            int nCntCcode, nCntOfParam;
            short nAck = 0x000;

            m_gem.GetListItemOpen(lMsgId);
            {
                m_gem.GetAsciiItem(lMsgId, ref strPpid);
                m_gem.GetAsciiItem(lMsgId, ref CMES.m_szModelName);
                m_gem.GetAsciiItem(lMsgId, ref CMES.m_szSoftRev);
                nCntCcode = m_gem.GetListItemOpen(lMsgId);
                {
                    for (int i = 0; i < nCntCcode; i++)
                    {
                        m_gem.GetListItemOpen(lMsgId);
                        {
                            m_gem.GetAsciiItem(lMsgId, ref strCcode);
                            AddLog("CCODE=" + strCcode);
                            nCntOfParam = m_gem.GetListItemOpen(lMsgId);
                            for (int j = 0; j < nCntOfParam; j++)
                            {
                                m_gem.GetListItemOpen(lMsgId);
                                {
                                    m_gem.GetAsciiItem(lMsgId, ref strId);
                                    m_gem.GetAsciiItem(lMsgId, ref strVid);
                                    if (strId == "000_000001") CMES.m_GetPpid = strVid;
                                }
                                m_gem.GetListItemClose(lMsgId);
                            }
                            m_gem.GetListItemClose(lMsgId);
                        }
                        m_gem.GetListItemClose(lMsgId);
                    }
                }
                m_gem.GetListItemClose(lMsgId);
            }
            m_gem.GetListItemClose(lMsgId);

            int nMsgId = m_gem.CreateReplyMsg(lMsgId);
            m_gem.AddBinaryItem(nMsgId, ref nAck, 1);
            m_gem.SendMsg(nMsgId);
        }
        public void OnS7F25W(int lMsgId)
        {
            string strPpid = "";
            string filePath;
            string filePath_G = "";
            string filePath_D = "";

            m_gem.GetAsciiItem(lMsgId, ref strPpid);
            if (CMES.m_GetPpid == "") CMES.bExistGroup = false;
            else
            {
                string[] sLine = CMES.m_GetPpid.Split('/');
                if (sLine.Length > 1)
                {
                    filePath = PATH_.GROUP + sLine[0] + "\\";
                    if (Directory.Exists(filePath))
                    {
                        LogWR_.DebugPrint("그룹 폴더 있음");
                        CMES.bExistGroup = true;
                    }
                    else
                    {
                        LogWR_.DebugPrint("그룹 폴더 없는딩?");
                        CMES.bExistGroup = false;
                    }

                    filePath_G = filePath + sLine[1] + ".job";
                    filePath_D = PATH_.DEVICE + sLine[0] + "\\" + sLine[1];
                    if (File.Exists(filePath_G))
                    {
                        LogWR_.DebugPrint("레스피 폴더 있음");
                        CMES.bExistRecipe = true;   // This path is a file
                    }
                    else
                    {
                        LogWR_.DebugPrint("레스피 없는딩?");
                        CMES.bExistRecipe = false;
                    }
                }
                else CMES.bExistGroup = false;


                int rMsgId = m_gem.CreateReplyMsg(lMsgId);
                m_gem.OpenListItem(rMsgId);
                m_gem.AddAsciiItem(rMsgId, strPpid, strPpid.Length);
                m_gem.AddAsciiItem(rMsgId, CMES.m_szModelName, CMES.m_szModelName.Length);
                m_gem.AddAsciiItem(rMsgId, CMES.m_szSoftRev, CMES.m_szSoftRev.Length);
                m_gem.OpenListItem(rMsgId);
                if (CMES.bExistGroup && CMES.bExistRecipe)
                {
                    int nCcode = 1;
                    string strCcode = "000_000001";
                    string strCParam = CMES.m_GetPpid;

                    //string[] lineOfContents = File.ReadAllLines(filePath_G, Encoding.Default);
                    //foreach (var line in lineOfContents){
                    //    string[] tokens = line.Split('=');
                    //    if(tokens.Length == 2 ){
                    //        if (strCcode == "")     strCcode = tokens[0];
                    //        else                    strCcode = strCcode + ";" + tokens[0];
                    //
                    //        if (strCParam == "")    strCParam = tokens[1];
                    //        else                    strCParam = strCParam + ";" + tokens[1];
                    //    }
                    //}

                    string OldGroupName = DATA_.sGroupName;
                    //string OldCurrJobName = DATA_.sCurrJobName;
                    string OldJobName = DATA_.sJobName;
                    string CheckOldRecipe = OldGroupName + "/" + OldJobName;

                    if (CMES.m_GetPpid == CheckOldRecipe) { }//동일한거임!
                    else
                    {
                        DATA_.sCurrJobName = filePath_G;
                        DATA_.sCurrProcessName = filePath_D;

                        //recipe open !
                        CBASIC.ResetSawingCount();
                        FileWR_.GetDicingTotalCount();
                        FILE_.WR_File(PATH_.CurrJOB, DATA_.sCurrJobName, false);
                        FileWR_.LD_JOB_FILE();

                        DEF.AddMessage(T.Op, "EES -> Job Changed (" + CheckOldRecipe + " -> " + CMES.m_GetPpid + ")");
                        LogWR_.SaveLogOperate("[GEM] OPEN JOB -> " + DATA_.sCurrJobName, "SET");
                        LogWR_.SaveChangeData("RECIPE CHANGE (EES)", CheckOldRecipe, DATA_.sCurrJobName);
                        if (CMC.Is[CMC.UesRecipeChageHairlineChecking] == (int)eUSE.Use)
                        {
                            CBit.Is[CBit.ChkSt1_Sp1CamHirLine] = false;
                            CBit.Is[CBit.ChkSt2_Sp1CamHirLine] = false;
                            CBit.Is[CBit.ChkSt1_Sp2CamHirLine] = false;
                            CBit.Is[CBit.ChkSt2_Sp2CamHirLine] = false;
                        }
                        F.Auto.GetPreAlignTrainImage();
                    }//레스피 오픈!

                    m_gem.OpenListItem(rMsgId);
                    m_gem.AddU2Item(rMsgId, ref nCcode, 1);
                    m_gem.OpenListItem(rMsgId);
                    m_gem.AddAsciiItem(rMsgId, strCcode, strCcode.Length);
                    m_gem.AddAsciiItem(rMsgId, strCParam, strCParam.Length);
                    m_gem.CloseListItem(rMsgId);
                    m_gem.CloseListItem(rMsgId);
                }
                else
                {
                    int nCcode = 1;
                    string strCcode = "000_000001";
                    string strCParam = DATA_.sGroupName + "/" + DATA_.sJobName;
                    m_gem.OpenListItem(rMsgId);
                    m_gem.AddU2Item(rMsgId, ref nCcode, 1);
                    m_gem.OpenListItem(rMsgId);
                    m_gem.AddAsciiItem(rMsgId, strCcode, strCcode.Length);
                    m_gem.AddAsciiItem(rMsgId, strCParam, strCParam.Length);
                    m_gem.CloseListItem(rMsgId);
                    m_gem.CloseListItem(rMsgId);
                }
                m_gem.CloseListItem(rMsgId);
                m_gem.CloseListItem(rMsgId);
                m_gem.SendMsg(rMsgId);
            }


            // 22.0223 HK.PARK 삭제 - S7F23으로 VID 받은 값으로 RECIPE 변경으로 시나리오 변경됨!
            //string filePath = PATH_.GROUP + "EES" ;
            //System.IO.DirectoryInfo Info = new System.IO.DirectoryInfo(filePath);
            //if (Info.Exists){
            //}
            //else{
            //    int nMsgId = m_gem.CreateReplyMsg(lMsgId);
            //
            //    m_gem.OpenListItem(nMsgId);
            //    m_gem.AddAsciiItem(nMsgId, strPpid, strPpid.Length);
            //    m_gem.AddAsciiItem(nMsgId, m_szModelName,m_szModelName.Length);
            //    m_gem.AddAsciiItem(nMsgId, m_szSoftRev, m_szSoftRev.Length);
            //
            //    m_gem.OpenListItem(nMsgId);
            //    m_gem.CloseListItem(nMsgId);
            //    m_gem.CloseListItem(nMsgId);
            //    m_gem.SendMsg(nMsgId);
            //    return;
            //} //그룹 폴더 확인!
            //
            //if (File.Exists(filePath + "\\" + strPpid + ".job")){
            //    // This path is a file
            //    CMES.bExistRecipe = true;  
            //}
            //else{
            //    CMES.bExistRecipe = false; 
            //}
            //
            //int rMsgId = m_gem.CreateReplyMsg(lMsgId);
            //m_gem.OpenListItem(rMsgId);
            //m_gem.AddAsciiItem(rMsgId, strPpid, strPpid.Length);
            //m_gem.AddAsciiItem(rMsgId, m_szModelName,m_szModelName.Length);
            //m_gem.AddAsciiItem(rMsgId, m_szSoftRev, m_szSoftRev.Length);
            //m_gem.OpenListItem(rMsgId);
            //if (CMES.bExistRecipe) {
            //    int nCcode = 1;
            //    string strCcode = "";
            //    string strCParam = "";
            //
            //    string[] lineOfContents = File.ReadAllLines(filePath+ "\\" + strPpid + ".job", Encoding.Default);
            //    foreach (var line in lineOfContents){
            //        string[] tokens = line.Split('=');
            //        if(tokens.Length == 2 ){
            //            if (strCcode == "")     strCcode = tokens[0];
            //            else                    strCcode = strCcode + ";" + tokens[0];
            //
            //            if (strCParam == "")    strCParam = tokens[1];
            //            else                    strCParam = strCParam + ";" + tokens[1];
            //        }
            //    }
            //
            //    m_gem.OpenListItem(rMsgId);
            //    m_gem.AddU2Item(rMsgId, ref nCcode, 1);
            //    m_gem.OpenListItem(rMsgId);
            //    m_gem.AddAsciiItem(rMsgId, strCcode, strCcode.Length);
            //    m_gem.AddAsciiItem(rMsgId, strCParam, strCParam.Length);        
            //    m_gem.CloseListItem(rMsgId);
            //    m_gem.CloseListItem(rMsgId);
            //}
            //m_gem.CloseListItem(rMsgId);
            //m_gem.CloseListItem(rMsgId);
            //m_gem.SendMsg(rMsgId);
        }

        public void OnS1F15W(int lMsgId)
        {
            short nAck = 0x00;
            int rMsgId = m_gem.CreateReplyMsg(lMsgId);
            if (CMES.m_nControlState != (uint)ControlState.Manual && CMES.m_nControlState != (uint)ControlState.TrackIn && CMES.m_nControlState != (uint)ControlState.Remote)
                nAck = 0x02; // 이미 오프라인

            m_gem.AddBinaryItem(rMsgId, ref nAck, 1);
            m_gem.SendMsg(rMsgId);
            if (nAck != 0x00) return;

            CMES.m_nPrevControlState = CMES.m_nControlState;
            CMES.m_nControlState = (uint)ControlState.Offline;
            m_gem.SetCurrentStatusValue(SVID.online_state, CMES.m_nControlState.ToString());
            m_gem.SendEventReport(CEID.change_control_state);
            m_gem.GoOffline();

            labelControlstate.Text = "OFFLINE";

            btnOffline.Enabled = false;
            btnLocal.Enabled = true;
            btnRemote.Enabled = true;
            LogWR_.MesControlState(CMES.m_nControlState);
        }

        public void OnS2F41(int lMsgId)
        {
            string strRCMD = "", strCPName = "", strCPValue = "";
            short nHcAck = 0;
            short nCpAck;

            List<string> listCpName = new List<string>();
            List<string> listCpValue = new List<string>();
            List<short> listCpAck = new List<short>();

            string strLotId = "", strPpId = "", strProductModel = "", strActivate = "";
            m_gem.GetListItemOpen(lMsgId);
            m_gem.GetAsciiItem(lMsgId, ref strRCMD);

            int nCnt = m_gem.GetListItemOpen(lMsgId);
            for (int i = 0; i < nCnt; i++)
            {
                m_gem.GetListItemOpen(lMsgId);
                m_gem.GetAsciiItem(lMsgId, ref strCPName);
                m_gem.GetAsciiItem(lMsgId, ref strCPValue);

                m_gem.GetListItemClose(lMsgId);

                if (strCPName == CPNAME.lotno) strLotId = strCPValue;
                else if (strCPName == CPNAME.ppid) strPpId = strCPValue;
                else if (strCPName == CPNAME.product) strProductModel = strCPValue;
                else if (strCPName == CPNAME.activate) strActivate = strCPValue;
                else
                {
                    nCpAck = 1;
                    listCpName.Add(strCPName);
                    listCpValue.Add(strCPValue);
                    listCpAck.Add(nCpAck);
                    nHcAck = 3;
                }
            }
            m_gem.GetListItemClose(lMsgId);
            m_gem.GetListItemClose(lMsgId);

            if (nHcAck != 0)
            {
                string[] arrCpName = listCpName.ToArray();
                string[] arrCpValue = listCpValue.ToArray();
                short[] arrCpAck = listCpAck.ToArray();
                SendS2F42(lMsgId, nHcAck, arrCpName, arrCpValue, arrCpAck);
                return;
            }

            if (strRCMD == RCMD.pp_select)
            {
                OnPPSelected(lMsgId, strLotId, strPpId, strProductModel);
                //SendS2F42_NoCp()
            }
            else if (strRCMD == RCMD.lot_validation)
            {
                OnLotValidation(lMsgId, strLotId, strPpId, strProductModel);
            }
            else if (strRCMD == RCMD.req_lot_trackin)
            {
                OnLotTrackIn(lMsgId, strLotId, strPpId, strProductModel);
            }
            else if (strRCMD == RCMD.req_loss_window)
            {
                nHcAck = 0;
                if (strActivate.ToUpper() == "TRUE")
                {
                    if (F.GEMStop.Visible == true) nHcAck = 5;
                    F.GEMStop.INI(); //F.GEMStop.Show();
                }
                else if (strActivate.ToUpper() == "FALSE")
                {
                    if (F.GEMStop.Visible == false) nHcAck = 5;
                    F.GEMStop.Hide();
                }
                SendS2F42_NoCp(lMsgId, nHcAck);
            }
            else if (strRCMD == RCMD.cancel)
            {
                //=================================
                CBit.Is[CBit.EESTrackin] = false;
                if (tb_readlotid.Text == "")
                {
                    nHcAck = 0x05;
                    SendS2F42_NoCp(lMsgId, nHcAck);
                }
                else
                {
                    m_pCTPPSelected.SetHide();
                    m_pCTTrackIn.SetHide();
                    m_pCTValidation.SetHide();

                    SendS2F42_NoCp(lMsgId, nHcAck);

                    //================================
                    // 정보 초기화 ===================

                    tb_readlotid.Text = "";

                    m_gem.SendEventReport(CEID.job_cancel);

                    tb_readlotid.Text = "";
                    CMES.svvalue.lotid = "";
                    m_gem.SetCurrentStatusValue(SVID.lotid, CMES.svvalue.lotid);

                    CMES.svvalue.recipeid = "";
                    m_gem.SetCurrentStatusValue(SVID.recipeid, CMES.svvalue.recipeid);

                    CMES.svvalue.product_model = "";
                    m_gem.SetCurrentStatusValue(SVID.product_model, CMES.svvalue.product_model);

                    //=====
                    tb_readlotid.Text = "";
                    tabLotid.Text = "";
                    tabRecipe.Text = "";
                    tabModel.Text = "";
                    tabState.Text = "";
                    if (CMES.m_nControlState == (uint)ControlState.Remote)
                    {
                        btn_readlot.Enabled = true;
                        btn_RequestLotTrackIn.Enabled = false;
                    }
                    else if (CMES.m_nControlState == (uint)ControlState.TrackIn)
                    {
                        btn_readlot.Enabled = false;
                        btn_RequestLotTrackIn.Enabled = true;
                    }
                    //====
                }
            }
            else if (strRCMD == RCMD.control_remote)
            {
                if (CMES.m_nControlState == (uint)ControlState.Remote) nHcAck = 5;

                SendS2F42_NoCp(lMsgId, nHcAck);
                if (nHcAck == 0)
                {
                    CMES.m_nRequestControl = (uint)ControlState.Remote;
                    if (CMES.m_nControlState == (uint)ControlState.TrackIn) SetControlState((uint)ControlState.Remote);
                    m_gem.GoOnlineRemote();
                }
                return;
            }
            else if (strRCMD == RCMD.control_local)
            {
                if (CMES.m_nControlState == (uint)ControlState.TrackIn) nHcAck = 5;
                SendS2F42_NoCp(lMsgId, nHcAck);

                if (nHcAck == 0)
                {
                    CMES.m_nRequestControl = (uint)ControlState.TrackIn;
                    if (CMES.m_nControlState == (uint)ControlState.Remote) SetControlState((uint)ControlState.TrackIn);
                    m_gem.GoOnlineRemote();
                }
                return;
            }
            else if (strRCMD == RCMD.control_offline)
            {
                if (CMES.m_nControlState == (uint)ControlState.Manual) nHcAck = 5;

                SendS2F42_NoCp(lMsgId, nHcAck);
                if (nHcAck == 0)
                {
                    CMES.m_nRequestControl = (uint)ControlState.Manual;
                    SetControlState((uint)ControlState.Manual);
                    m_gem.GoOnlineLocal();
                }
                return;
            }
            else
            {
                nHcAck = 1;
                SendS2F42_NoCp(lMsgId, nHcAck);
            }
        }

        public void SetControlState(uint nControl)
        {
            if (CMES.m_nControlState != nControl)
            {
                CMES.m_nPrevControlState = CMES.m_nControlState;
                CMES.m_nControlState = nControl;

                m_gem.SetCurrentStatusValue(SVID.online_state, CMES.m_nControlState.ToString());
                m_gem.SetCurrentStatusValue(SVID.ees_mode, CMES.m_nControlState.ToString());
                //m_gem.SendEventReport(CEID.change_control_state);
            }

            if (CMES.m_nControlState == (uint)ControlState.Offline)
            {
                labelControlstate.Text = "OFFLINE";

                btnOffline.Enabled = false;
                btn_offline_data.Enabled = true;
                btnLocal.Enabled = true;
                btnRemote.Enabled = true;
                labelControlstate.BackColor = Color.Red;
                m_gem.GoOffline();

                btnOffline.BackColor = Color.Green;
                btnLocal.BackColor = Color.White;
                btnRemote.BackColor = Color.White;
            }
            else if (CMES.m_nControlState == (uint)ControlState.Manual)
            {
                labelControlstate.Text = "OFFLINE";
                labelControlstate.BackColor = Color.Orange;

                btnOffline.Enabled = true;
                btn_offline_data.Enabled = false;
                btnLocal.Enabled = true;
                btnRemote.Enabled = true;
                btn_readlot.Enabled = true;
                btn_RequestLotTrackIn.Enabled = false;
                tb_readlotid.Text = "";
                tabLotid.Text = "";
                tabRecipe.Text = "";
                tabModel.Text = "";
                tabState.Text = "";
                m_gem.GoOnlineLocal();
                CBit.Is[CBit.MesWaitLotend] = false;
                CBit.Is[CBit.EESTrackin] = false;

                btn_offline_data.BackColor = Color.Green;
                btnLocal.BackColor = Color.White;
                btnRemote.BackColor = Color.White;
                //
            }
            else if (CMES.m_nControlState == (uint)ControlState.TrackIn)
            {
                labelControlstate.Text = "ONLINE/TRACKIN";
                labelControlstate.BackColor = Color.Yellow;

                btnOffline.Enabled = true;
                btn_offline_data.Enabled = true;
                btnLocal.Enabled = false;
                btnRemote.Enabled = true;

                btn_offline_data.BackColor = Color.White;
                btnLocal.BackColor = Color.Green;
                btnRemote.BackColor = Color.White;

                m_gem.GoOnlineRemote();
            }
            else if (CMES.m_nControlState == (uint)ControlState.Remote)
            {
                labelControlstate.Text = "ONLINE/RMSON";
                labelControlstate.BackColor = Color.Green;
                btnOffline.Enabled = true;
                btn_offline_data.Enabled = true;
                btnLocal.Enabled = true;
                btnRemote.Enabled = false;

                btn_offline_data.BackColor = Color.White;
                btnLocal.BackColor = Color.White;
                btnRemote.BackColor = Color.Green;

                m_gem.GoOnlineRemote();
            }
            m_gem.SendEventReport(CEID.change_control_state);
            SetButtonControl(CMES.m_nControlState);
            LogWR_.MesControlState(CMES.m_nControlState);
        }

        public void OnPPSelected(int lMsgId, string strLotId, string strPpId, string strProductModel)
        {
            short nHcAck = 0, nCpAck;
            List<string> listCpName = new List<string>();
            List<string> listCpValue = new List<string>();
            List<short> listCpAck = new List<short>();

            string filePath = PATH_.GROUP + "EES";  //22.1026 HK.PARK -> EES 그룹에 변경 요청 string filePath = PATH_.GROUP; 수정 대기 중
            DirectoryInfo Info = new DirectoryInfo(filePath);
            if (File.Exists(filePath + "\\" + strPpId + ".job")) CMES.bExistRecipe = true;  // This path is a file 
            else CMES.bExistRecipe = false;

            if (!CMES.bExistRecipe)
            {
                nHcAck = 3;
                nCpAck = 1;
                listCpName.Add(CPNAME.ppid);
                listCpValue.Add(strPpId);
                listCpAck.Add(nCpAck);
            }
            else
            {
                if (CMES.m_bSelectedRecipe == 1)
                {
                    if (strPpId != CMES.m_strCurrentRecipe)
                    {
                        nHcAck = 3;
                        nCpAck = 1;
                        listCpName.Add(CPNAME.ppid);
                        listCpValue.Add(strPpId);
                        listCpAck.Add(nCpAck);
                    }
                }
            }

            if (strLotId != CMES.m_strReadLotId)
            {
                nHcAck = 3;
                nCpAck = 1;
                listCpName.Add(CPNAME.lotno);
                listCpValue.Add(strLotId);
                listCpAck.Add(nCpAck);
            }

            if (nHcAck == 0)
            {
                CMES.m_strCurrentRecipe = strPpId;
                SendS2F42_NoCp(lMsgId, nHcAck);
                string filePath_G = PATH_.GROUP + "EES" + "\\" + strPpId + ".job";    //22.1026 HK.PARK -> EES 그룹에 변경 요청 string filePath_G = PATH_.GROUP + strPpId +".job"; 수정 대기 중
                string filePath_D = PATH_.DEVICE + "EES" + "\\" + strPpId;           //22.1026 HK.PARK -> EES 그룹에 변경 요청 string filePath_D = PATH_.DEVICE + strPpId; 수정 대기 중
                DATA_.sCurrJobName = filePath_G;
                DATA_.sCurrProcessName = filePath_D;
                if (!FileWR_.CHK_JOB_FILE()) DATA_.bJobMiss = true;
                else FileWR_.LD_JOB_FILE();
                //  mVar.fmDevice.Get_RecipeChange();
            }
            else
            {
                string[] arrCpName = listCpName.ToArray();
                string[] arrCpValue = listCpValue.ToArray();
                short[] arrCpAck = listCpAck.ToArray();
                SendS2F42(lMsgId, nHcAck, arrCpName, arrCpValue, arrCpAck);
                return;
            }

            m_pCTPPSelected.SetHide();
            if (nHcAck == 0)
            {
                //==============================================================
                CMES.svvalue.product_model = strProductModel;
                m_gem.SetCurrentStatusValue(SVID.product_model, CMES.svvalue.product_model);

                CMES.svvalue.recipeid = CMES.m_strCurrentRecipe;
                m_gem.SetCurrentStatusValue(SVID.recipeid, CMES.svvalue.recipeid);
                m_gem.SendEventReport(CEID.pp_selected);

                //==============================================
                m_pCTPPSelected.SetHide();
                m_pCTValidation.SetShow(CMES.ecvalue.m_nCTTime, CMES.m_strReadLotId, CMES.m_strCurrentRecipe, CMES.m_strMexp, RCMD.lot_validation);
                //==============================================
            }
        }

        public void OnLotValidation(int lMsgId, string strLotId, string strPpId, string strProductModel)
        {
            short nHcAck = 0, nCpAck;
            List<string> listCpName = new List<string>();
            List<string> listCpValue = new List<string>();
            List<short> listCpAck = new List<short>();
            if (CMES.m_bSelectedRecipe == 1)
            {
                if (strPpId != CMES.m_strCurrentRecipe)
                {
                    nHcAck = 3;
                    nCpAck = 1;
                    listCpName.Add(CPNAME.ppid);
                    listCpValue.Add(strPpId);
                    listCpAck.Add(nCpAck);
                }
            }

            if (CMES.m_strReadLotId != strLotId)
            {
                nHcAck = 3;
                nCpAck = 1;
                listCpName.Add(CPNAME.lotno);
                listCpValue.Add(strPpId);
                listCpAck.Add(nCpAck);
            }

            if (nHcAck == 0)
            {
                CMES.m_strCurrentRecipe = strPpId;

                //==============================================================
                CMES.svvalue.recipeid = CMES.m_strCurrentRecipe;
                //m_gem.SetCurrentStatusValue(svid_recipeid, svvalue.recipeid);
                //m_gem.SendEventReport((int)eNumCeid.pp_selected);
                //==============================================
                m_pCTValidation.SetHide();
                //==============================================
                SendS2F42_NoCp(lMsgId, nHcAck);

                SetButtonLotTrackIn();
                CBit.Is[CBit.EESLotValidation] = true;
            }
            else
            {
                m_pCTValidation.SetHide();
                string[] arrCpName = listCpName.ToArray();
                string[] arrCpValue = listCpValue.ToArray();
                short[] arrCpAck = listCpAck.ToArray();
                SendS2F42(lMsgId, nHcAck, arrCpName, arrCpValue, arrCpAck);
            }
        }

        public void OnLotTrackIn(int lMsgId, string strLotId, string strPpId, string strProductModel)
        {
            short nHcAck = 0, nCpAck;
            List<string> listCpName = new List<string>();
            List<string> listCpValue = new List<string>();
            List<short> listCpAck = new List<short>();

            if (CMES.m_bSelectedRecipe == 1)
            {
                if (strPpId != CMES.m_strCurrentRecipe)
                {
                    nHcAck = 3;
                    nCpAck = 1;
                    listCpName.Add(CPNAME.ppid);
                    listCpValue.Add(strPpId);
                    listCpAck.Add(nCpAck);
                }
            }

            if (CMES.m_strReadLotId != strLotId)
            {
                nHcAck = 3;
                nCpAck = 1;
                listCpName.Add(CPNAME.lotno);
                listCpValue.Add(strPpId);
                listCpAck.Add(nCpAck);
            }

            if (nHcAck == 0)
            {
                m_pCTTrackIn.SetHide();
                //==============================================
                SendS2F42_NoCp(lMsgId, nHcAck);
                SetButtonLotTrackIn();

                CMES.svvalue.lotid = strLotId;
                CMES.svvalue.product_model = strProductModel;
                tabLotid.Text = strLotId;
                tabRecipe.Text = strPpId;
                tabModel.Text = strProductModel;
                tabState.Text = "Wait";

                btn_readlot.Enabled = false;
                btn_RequestLotTrackIn.Enabled = false;

                m_gem.SetCurrentStatusValue(SVID.lotid, CMES.svvalue.lotid);
                m_gem.SetCurrentStatusValue(SVID.product_model, CMES.svvalue.product_model);
                //==== lot 등록 ================================
                CBit.Is[CBit.EESTrackin] = true;

                //==============================================
            }
            else
            {
                m_pCTTrackIn.SetHide();
                string[] arrCpName = listCpName.ToArray();
                string[] arrCpValue = listCpValue.ToArray();
                short[] arrCpAck = listCpAck.ToArray();
                tabLotid.Text = "";
                tabRecipe.Text = "";
                tabModel.Text = "";
                tabState.Text = "";

                SendS2F42(lMsgId, nHcAck, arrCpName, arrCpValue, arrCpAck);
            }
            //btn_readlot.Enabled = true;
        }
        public void SetButtonValidation()
        {
            btn_RequestLotTrackIn.Enabled = false;
            btn_readlot.Enabled = true;
        }

        public void SetButtonLotTrackIn()
        {
            btn_RequestLotTrackIn.Enabled = true;
            btn_readlot.Enabled = false;

            //=========================

            //=========================

        }

        public void Send9F13(string strMEXP, string strEDID)
        {
            int lMsgId = m_gem.CreateMsg(9, 13, 0);
            m_gem.OpenListItem(lMsgId);

            m_gem.AddAsciiItem(lMsgId, strMEXP, strMEXP.Length);
            m_gem.AddAsciiItem(lMsgId, strEDID, strEDID.Length);

            m_gem.CloseListItem(lMsgId);
            m_gem.SendMsg(lMsgId);
        }

        public void SendS2F42_NoCp(int lMsgId, short nHcAck)
        {
            int rMsgid = m_gem.CreateReplyMsg(lMsgId);

            m_gem.OpenListItem(rMsgid);

            m_gem.AddBinaryItem(rMsgid, ref nHcAck, 1);
            m_gem.OpenListItem(rMsgid);


            m_gem.CloseListItem(rMsgid);
            m_gem.CloseListItem(rMsgid);

            m_gem.SendMsg(rMsgid);
        }
        public void SendS2F42(int lMsgId, short nHcAck, string[] arrCpName, string[] arrCpValue, short[] arrCpAck)
        {
            int rMsgid = m_gem.CreateReplyMsg(lMsgId);

            m_gem.OpenListItem(rMsgid);

            m_gem.AddBinaryItem(rMsgid, ref nHcAck, 1);
            m_gem.OpenListItem(rMsgid);

            for (int i = 0; i < arrCpName.Length; i++)
            {
                m_gem.OpenListItem(rMsgid);
                string strname = arrCpName[i];
                m_gem.AddAsciiItem(rMsgid, strname, strname.Length);
                m_gem.AddBinaryItem(rMsgid, ref arrCpAck[i], 1);
                m_gem.CloseListItem(rMsgid);
            }
            m_gem.CloseListItem(rMsgid);
            m_gem.CloseListItem(rMsgid);

            m_gem.SendMsg(rMsgid);
        }

        private void FRMSecsGem_Load(object sender, EventArgs e)
        {
            CMES.m_nEqState = 0; //(uint)value_equipment_state.idle;

            //현재 selected 된 레시피가 있는 경우
            CMES.m_strCurrentRecipe = "";
            CMES.m_strReadLotId = "";
            CMES.m_strProductModel = "";
            CMES.m_strPpId = "";
            CMES.m_bSelectedRecipe = 0;

            //m_pLossReport = new FormLossReport(this);
            //m_pLossReport.Hide();

            m_fHostMSG = new HostMSG(this);
            m_fHostMSG.Hide();

            m_pCTPPSelected = new CTForm(this);
            m_pCTPPSelected.Hide();

            m_pCTValidation = new CTForm(this);
            m_pCTValidation.Hide();

            m_pCTTrackIn = new CTForm(this);
            m_pCTTrackIn.Hide();

            //HostMSG m_fHostMSG 

            AddLossList();
            timer_Gemstart.Enabled = true;
            timer1.Enabled = true;
            CMES.bProductMode = true;
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) {
                LogWR_.AcsProductionType(((int)ProductType.Product).ToString());
            }

            CBit.Is[CBit.EESTrackin] = false;
            btn_readlot.ForeColor = Color.Black;
            btn_RequestLotTrackIn.ForeColor = Color.Black;
            labelControlstate.BackColor = Color.Red;
            labelConnectstate.BackColor = Color.Red;
            label1.ForeColor = Color.Black;
            label2.ForeColor = Color.Black;
            label3.ForeColor = Color.Black;
            label4.ForeColor = Color.Black;
            label5.ForeColor = Color.Black;
            btn_Manual_loss.ForeColor = Color.Black;
            btn_lotend.ForeColor = Color.Black;
            btn_product_mode1.ForeColor = Color.Black;
            btn_product_mode2.ForeColor = Color.Black;

            //이벤트 등록
            SUBFRM_.gUserID.SEND_CHANGE_USER_ID += new EventUserIDHandler_(GET_USER_ID);
        }

        public void SetDcolData()
        {
            CMES.svvalue.blade_sp1_id = BLADE_.Data[(int)eSpindle.Sp1].Spec;
            CMES.svvalue.blade_sp2_id = BLADE_.Data[(int)eSpindle.Sp2].Spec;

            CMES.svvalue.spindle_rpm1 = string.Format("{0}", Iverter.mRefPRM[(int)eSpindle.Sp1]);
            CMES.svvalue.blade_height1 = CMD.Is[CMD.DepthZ1].ToString("0.000"); // string.Format("{0.000}", mPara.prModel[mPara.prZ1_DEPTH]);
            CMES.svvalue.exposure1 = BLADE_.UseExposure[(int)eSpindle.Sp1].ToString("0.000");
            CMES.svvalue.life_count1 = CDbl.Is[CDbl.MileafeSP1Cnt].ToString("0");
            CMES.svvalue.life_length1 = (CDbl.Is[CDbl.MileafeSp1Length] / 1000).ToString("0.000");
            CMES.svvalue.cooling_water_mileage1 = CWT.Water[CWT.SP1_COOLING_WATER].ToString();//string.Format("{0}", 0);
            CMES.svvalue.dicing_water_mileage1 = CWT.Water[CWT.SP1_DICING_NOZZLE_WATER].ToString(); //string.Format("{0}", 0);

            CMES.svvalue.spindle_rpm2 = string.Format("{0}", Iverter.mRefPRM[(int)eSpindle.Sp2]);
            CMES.svvalue.blade_height2 = CMD.Is[CMD.DepthZ2].ToString("0.000");
            CMES.svvalue.exposure2 = BLADE_.UseExposure[(int)eSpindle.Sp2].ToString("0.000");
            CMES.svvalue.life_count2 = CDbl.Is[CDbl.MileafeSP2Cnt].ToString("0");
            CMES.svvalue.life_length2 = (CDbl.Is[CDbl.MileafeSp2Length] / 1000).ToString("0.000");
            CMES.svvalue.cooling_water_mileage2 = CWT.Water[CWT.SP2_COOLING_WATER].ToString(); //string.Format("{0}", 0);
            CMES.svvalue.dicing_water_mileage2 = CWT.Water[CWT.SP2_DICING_NOZZLE_WATER].ToString(); //string.Format("{0}", 0);

            m_gem.SetCurrentStatusValue(SVID.blade_sp1_id, CMES.svvalue.blade_sp1_id);
            m_gem.SetCurrentStatusValue(SVID.blade_sp2_id, CMES.svvalue.blade_sp2_id);
            m_gem.SetCurrentStatusValue(SVID.spindle_rpm1, CMES.svvalue.spindle_rpm1);
            m_gem.SetCurrentStatusValue(SVID.spindle_rpm2, CMES.svvalue.spindle_rpm2);
            m_gem.SetCurrentStatusValue(SVID.blade_height1, CMES.svvalue.blade_height1);
            m_gem.SetCurrentStatusValue(SVID.blade_height2, CMES.svvalue.blade_height2);
            m_gem.SetCurrentStatusValue(SVID.exposure1, CMES.svvalue.exposure1);
            m_gem.SetCurrentStatusValue(SVID.exposure2, CMES.svvalue.exposure2);
            m_gem.SetCurrentStatusValue(SVID.life_count1, CMES.svvalue.life_count1);
            m_gem.SetCurrentStatusValue(SVID.life_count2, CMES.svvalue.life_count2);
            m_gem.SetCurrentStatusValue(SVID.life_length1, CMES.svvalue.life_length1);
            m_gem.SetCurrentStatusValue(SVID.life_length2, CMES.svvalue.life_length2);
            m_gem.SetCurrentStatusValue(SVID.cooling_water_mileage1, CMES.svvalue.cooling_water_mileage1);
            m_gem.SetCurrentStatusValue(SVID.cooling_water_mileage2, CMES.svvalue.cooling_water_mileage2);

            //FDC DISPLAY 
            FDC.DATA_FDC[FDC.BLADE_SP1_ID].Value = CMES.svvalue.blade_sp1_id;
            FDC.DATA_FDC[FDC.BLADE_SP2_ID].Value = CMES.svvalue.blade_sp2_id;
            FDC.DATA_FDC[FDC.SPINDLE_RPM1].Value = CMES.svvalue.spindle_rpm1;
            FDC.DATA_FDC[FDC.SPINDLE_RPM2].Value = CMES.svvalue.spindle_rpm2;
            FDC.DATA_FDC[FDC.BLADE_HEIGHT1].Value = CMES.svvalue.blade_height1;
            FDC.DATA_FDC[FDC.BLADE_HEIGHT2].Value = CMES.svvalue.blade_height2;
            FDC.DATA_FDC[FDC.EXPOSURE1].Value = CMES.svvalue.exposure1;
            FDC.DATA_FDC[FDC.EXPOSURE2].Value = CMES.svvalue.exposure2;
            FDC.DATA_FDC[FDC.LIFE_COUNT1].Value = CMES.svvalue.life_count1;
            FDC.DATA_FDC[FDC.LIFE_COUNT2].Value = CMES.svvalue.life_count2;
            FDC.DATA_FDC[FDC.LIFE_LENGTH1].Value = CMES.svvalue.life_length1;
            FDC.DATA_FDC[FDC.LIFE_LENGTH2].Value = CMES.svvalue.life_length2;
            FDC.DATA_FDC[FDC.COOLING_WATER_MILEAGE1].Value = CMES.svvalue.cooling_water_mileage1;
            FDC.DATA_FDC[FDC.COOLING_WATER_MILEAGE2].Value = CMES.svvalue.cooling_water_mileage2;
        }

        public void SetProcessState(uint nProcessState)
        {
            if (CMES.m_nEqState != nProcessState)
            {
                CMES.m_nEqState = nProcessState;
                CMES.svvalue.equipment_state = CMES.m_nEqState.ToString();
                m_gem.SetCurrentStatusValue(SVID.equipment_state, CMES.svvalue.equipment_state);
                m_gem.SendEventReport(CEID.report_equipment_state);
            }

            //btnIDLE.Enabled = true;
            //btnRUN.Enabled = true;
            //btnSTOP.Enabled = true;
            //btnDOWN.Enabled = true;

            //if( nProcessState == (uint)value_equipment_state.idle ) btnIDLE.Enabled = false;
            //else if (nProcessState == (uint)value_equipment_state.run) btnRUN.Enabled = false;
            //else if (nProcessState == (uint)value_equipment_state.stop) btnSTOP.Enabled = false;
            //else if (nProcessState == (uint)value_equipment_state.down) btnDOWN.Enabled = false;
        }

        public void SetButtonControl(uint nControl)
        {
            if (nControl == (uint)ControlState.Remote)
            {
                btn_readlot.Enabled = true;
                //       btn_readlot.Enabled = true;
                btn_RequestLotTrackIn.Enabled = false;
            }
            else if (nControl == (uint)ControlState.TrackIn)
            {
                //     btn_readlot.Enabled = false;
                btn_readlot.Enabled = false;
                btn_RequestLotTrackIn.Enabled = true;
            }
            else if (nControl == (uint)ControlState.Manual)
            {
                //    btn_readlot.Enabled = false;
                btn_readlot.Enabled = false;
                btn_RequestLotTrackIn.Enabled = false;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            GemStart();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            m_gem.Stop();

            labelControlstate.Text = "OFFLINE";
            labelControlstate.BackColor = Color.Red;
            CMES.bConnected = false;

            btnStop.Enabled = false;
            btnStart.Enabled = true;
            btnStop.BackColor = Color.Silver;
            btnStart.BackColor = Color.White;
            labelConnectstate.Text = "DISCONNECTED";
            labelConnectstate.BackColor = Color.Red;
            AddLog("GEM PROCESS STOPPED");
        }

        private void btnOffline_Click(object sender, EventArgs e)
        {
            SetControlState((uint)ControlState.Offline);
            m_gem.GoOffline();
        }

        private void btnRemote_Click(object sender, EventArgs e)
        {
            CMES.m_nRequestControl = (uint)ControlState.Remote;
            if (CMES.m_nControlState == (uint)ControlState.TrackIn)
            {
                SetControlState((uint)ControlState.Remote);
            }
            else
            {
                m_gem.GoOnlineRemote();
            }
            tb_readlotid.Focus();
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use)
            {
                CMES.m_nControlState = (uint)ControlState.Remote;
                LogWR_.MesControlState(CMES.m_nControlState);
                btnRemote.BackColor = Color.Lime;
                btnLocal.BackColor = Color.White;
                btn_offline_data.BackColor = Color.White;
            }
        }

        private void btnLocal_Click(object sender, EventArgs e)
        {
            CMES.m_nRequestControl = (uint)ControlState.TrackIn;
            if (CMES.m_nControlState == (uint)ControlState.Remote)
            {
                SetControlState((uint)ControlState.TrackIn);
            }
            else
            {
                m_gem.GoOnlineRemote();
            }
            tb_readlotid.Focus();

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use)
            {
                CMES.m_nControlState = (uint)ControlState.TrackIn;
                LogWR_.MesControlState(CMES.m_nControlState);
                btnRemote.BackColor = Color.White;
                btnLocal.BackColor = Color.Lime;
                btn_offline_data.BackColor = Color.White;
            }
        }

        private void btn_offline_data_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            bool bRTN = false;
            //엔지니어 페스워드 입력 창 뷰어 //DATA_.stPassWord.ENG == sPassWord
            string sInputPassword = UTIL_.InputMessage("OFFLINE", "Engeener access area (LOG-IN ENGEENER PASSWORD) !", "", true, ref bRTN);
            if (sInputPassword != /*"123"*/DATA_.stPassWord.ENG)
            {
                MessageBox.Show("ENGEENER PASSWORD FAIL");
                return;
            }

            if (!UTIL_.PrintMassage("OFF Line Mode Change?", false, false)) return;
            m_pCTPPSelected.SetHide();
            m_pCTTrackIn.SetHide();
            m_pCTValidation.SetHide();
            CMES.m_nRequestControl = (uint)ControlState.Manual;
            m_gem.GoOnlineLocal();

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use)
            {
                CMES.m_nControlState = (uint)ControlState.Manual;
                LogWR_.MesControlState(CMES.m_nControlState);
                btnRemote.BackColor = Color.White;
                btnLocal.BackColor = Color.White;
                btn_offline_data.BackColor = Color.Lime;
            }
        }

        private void btn_center_offset_log_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            if (tb_readlotid.Text == "")
            {
                MessageBox.Show("YOU MUST ENTER CENTER OFFSET LOG LOT-ID !");
                return;
            }
            if (CMD.Is[CMD.UseCneterIndexOffset] == (int)eUSE.NotUse)
            {
                MessageBox.Show("CENTER INDEX OFFSET MEASURE NOT SAVE !");
                return;
            }

            // 만약 오프라인 상태이면 추후에 25.0520 HK.PARK
            if (!CMES.bConnected || CMES.m_nControlState == (uint)ControlState.Offline)
            {
                //CMES.svvalue.lotid =  tb_readlotid.Text;
            }// GEM Connect 안되어 있거나 상태 거나 GEM Offline status
            CMES.m_strCenterOffsetLotId = tb_readlotid.Text;
            LOT.IniIndexOffset(CMES.m_strCenterOffsetLotId);
        }
        private void btn_readlot_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO) return;
            if (tabState.Text != "" || tb_readlotid.Text == "")
            {
                MessageBox.Show("YOU MUST ENTER LOT-ID !");
                return;
            }
            string strReadlot = tb_readlotid.Text;
            strReadlot.Replace(" ", "");
            strReadlot.ToUpper();
            CMES.m_strReadLotId = strReadlot;
            m_gem.SetCurrentStatusValue(SVID.lotid, strReadlot);
            m_gem.SendEventReport(CEID.read_lot);

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use)
            {
                DATA_.SuccessRecipeChange = false;
                LogWR_.SetEqpResult("0", "");
                DATA_.AcsLotvalidation = true;
                LogWR_.ChangeLotID();
                LogWR_.ChangeLotValidation("1");
            }

            if (labelControlstate.Text != "OFFLINE")
            {
                m_pCTPPSelected.SetShow(CMES.ecvalue.m_nCTTime, strReadlot, "", "S02F41", RCMD.pp_select);
            }
            if (!CMES.bConnected && !CBit.Is[CBit.LotStart])
            {
                CMES.svvalue.lotid = strReadlot;
            }
            //LOT.IniIndexOffset(CMES.m_strReadLotId);

        }

        private void btn_RequestLotTrackIn_Click(object sender, EventArgs e)
        {
            if (tabState.Text != "")
            {
                MessageBox.Show("NOT CONNECTING GEM !");
                return;
            }
            if (tb_readlotid.Text == "")
            {
                MessageBox.Show("NOT WRITE LOT ID !");
                return;
            }

            CMES.svvalue.lotid = tb_readlotid.Text;
            CMES.m_strReadLotId = CMES.svvalue.lotid;
            m_gem.SetCurrentStatusValue(SVID.lotid, CMES.svvalue.lotid);
            m_gem.SendEventReport(CEID.ready_lot);

            m_pCTTrackIn.SetShow(CMES.ecvalue.m_nCTTime, CMES.m_strReadLotId, CMES.m_strCurrentRecipe, "S02F41", RCMD.req_lot_trackin);

            //추후에 25.0520 HK.PARK
            //offline TRACK IN 정상인지 확인 후 LotStart bit true !!
            if (CMES.bConnected)
            {
                if (CMD.Is[CMD.UseCneterIndexOffset] == (int)eUSE.Use)
                {
                    if (CMES.m_nControlState != (uint)ControlState.Offline && !CBit.Is[CBit.LotStart])
                    {
                        CBit.Is[CBit.LotStart] = true; //자동 TRUE!
                    }
                }
            }// GEM 연결 중이면 !

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use)
            {
                DATA_.SuccessRecipeChange = false;
                LogWR_.SetEqpResult("0", "");
                DATA_.AcsLotvalidation = true;
                LogWR_.ChangeLotID();
                LogWR_.ChangeLotValidation("1");
            }
        }

        private void m_gem_OnCommEstablished(object sender, EventArgs e)
        {

        }

        private void m_gem_OnConnected(object sender, EventArgs e)
        {
            //=======================
            m_gem.SetCurrentStatusValue(SVID.current_recipeid, DATA_.sJobName); //22.1026 HK.PARK -> EES 그룹에 변경 요청 DATA_.sGroupName + "//" + DATA_.sJobName 대기 중 
            m_gem.SetCurrentStatusValue(SVID.materialid_1, BLADE_.Data[(int)eSpindle.Sp1].Spec);
            m_gem.SetCurrentStatusValue(SVID.materialid_2, BLADE_.Data[(int)eSpindle.Sp2].Spec);
            m_gem.SetCurrentStatusValue(SVID.userid, CMES.svvalue.userid);
            //==========================

            labelConnectstate.Text = "CONNECTED";
            labelConnectstate.BackColor = Color.Green;
            CMES.bConnected = true;

            CMES.m_nRequestControl = (uint)ControlState.Manual;
            m_gem.GoOnlineLocal();
        }

        private void m_gem_OnDateTimeSetRequest(object sender, AxEZGEMLib._DEZGEMEvents_OnDateTimeSetRequestEvent e)
        {
            int lMsgId = e.lMsgId;
            string strNewDateTime = e.strNewDateTime;
            m_gem.AcceptAndSetNewDateTime(lMsgId, strNewDateTime);		// 실제로 SYSTEM시간이 바뀜.
        }

        private void m_gem_OnDisconnected(object sender, EventArgs e)
        {
            labelControlstate.Text = "OFFLINE";
            labelControlstate.BackColor = Color.Red;
            labelConnectstate.Text = "NOT CONNECTED";
            labelConnectstate.BackColor = Color.Red;
            CMES.bConnected = false;
            CMES.m_nControlState = (uint)ControlState.Manual;
            CMES.m_nRequestControl = (uint)ControlState.Manual;
            m_gem.SetCurrentStatusValue(SVID.online_state, CMES.m_nControlState.ToString());
            LogWR_.MesControlState(CMES.m_nControlState);
        }

        private void m_gem_OnMsgRequested(object sender, AxEZGEMLib._DEZGEMEvents_OnMsgRequestedEvent e)
        {
            int lMsgId = e.lMsgId;

            short nStream = 0;
            short nFunction = 0;
            short nWbit = 0;
            int lLength = 0;

            m_gem.GetMsgInfo(lMsgId, ref nStream, ref nFunction, ref nWbit, ref lLength);

            if (nStream == 7 && nFunction == 19)
            {
                OnS7F19W(lMsgId);			//S7F19 따로 처리 현재 선택된 Recipe 요청(HOST)
            }
            else if (nStream == 7 && nFunction == 23)
            {
                OnS7F23W(lMsgId);       //22.1226 HK.PARK RCMD:PP-SELECT() 삭제되고 추가됨 SLIT CUTTTING 모드 추가로 인하여 시나리오 변경됨!
            }
            else if (nStream == 7 && nFunction == 25)
            {
                OnS7F25W(lMsgId);		//20100701		S7F5 따로 처리 HOST에서 Recipe선택
            }
            else if (nStream == 1 && nFunction == 15)
            { //OFF-LINE 요청
                OnS1F15W(lMsgId);
            }
            else if (nStream == 2 && nFunction == 41)
            {
                OnS2F41(lMsgId);
            }
            else
            {
                m_gem.CloseMsg(lMsgId);
            }
        }

        private void m_gem_OnNewEquipConst(object sender, AxEZGEMLib._DEZGEMEvents_OnNewEquipConstEvent e)
        {
            int nCount = e.nCount;
            int lMsgId = e.lMsgId;

            for (int i = 0; i < nCount; i++)
            {
                int ECID = m_gem.GetNewEquipConst(lMsgId, (short)i);
                string strValue = m_gem.GetNewEquipConstValue(lMsgId, (short)i);

                switch (ECID)
                {
                    case 3002: CMES.ecvalue.m_nT3 = uint.Parse(strValue); break;
                    case 3003: CMES.ecvalue.m_nT5 = uint.Parse(strValue); break;
                    case 3004: CMES.ecvalue.m_nT6 = uint.Parse(strValue); break;
                    case 3005: CMES.ecvalue.m_nT7 = uint.Parse(strValue); break;
                    case 3006: CMES.ecvalue.m_nT8 = uint.Parse(strValue); break;
                    case 3008: CMES.ecvalue.m_nLinkInterval = uint.Parse(strValue); break;
                    case 3009: CMES.ecvalue.m_nRetry = uint.Parse(strValue); break;
                    case 3010: CMES.ecvalue.m_nDefaultCommState = uint.Parse(strValue); break;
                    case 3011: CMES.m_nDefaultControlState = uint.Parse(strValue); break;
                    case 3001: CMES.ecvalue.m_nCommReqeustTimeout = uint.Parse(strValue); break;

                    case 3016:
                        CMES.m_nTimeFormat = uint.Parse(strValue);
                        if (CMES.m_nTimeFormat == 0) CMES.m_nTimeFormat = 0;
                        else if (CMES.m_nTimeFormat == 1) CMES.m_nTimeFormat = 1;
                        break;
                    case 3100:
                        CMES.m_nIdleTime = uint.Parse(strValue);
                        break;
                    case 3018:
                        CMES.ecvalue.m_nPort = uint.Parse(strValue);
                        break;
                    case 3019:
                        CMES.ecvalue.m_nDeviceID = uint.Parse(strValue);
                        break;
                }
            }
            m_gem.AcceptNewEquipConst(lMsgId);

            WriteConfigFile();

            m_gem.Port = (short)CMES.ecvalue.m_nPort;
            m_gem.DeviceID = (short)CMES.ecvalue.m_nDeviceID;
            m_gem.T3 = (short)CMES.ecvalue.m_nT3;
            m_gem.T5 = (short)CMES.ecvalue.m_nT5;
            m_gem.T6 = (short)CMES.ecvalue.m_nT6;
            m_gem.T7 = (short)CMES.ecvalue.m_nT7;
            m_gem.T8 = (short)CMES.ecvalue.m_nT8;
            m_gem.LinkTestInterval = (short)CMES.ecvalue.m_nLinkInterval;
            m_gem.Retry = (short)CMES.ecvalue.m_nRetry;
            m_gem.SetModelName(CMES.m_szModelName);
            m_gem.SetSoftwareRev(CMES.m_szSoftRev);

            m_gem.EstablishCommRetryTimer = (short)CMES.ecvalue.m_nCommReqeustTimeout;

            if (CMES.m_nTimeFormat == 0) m_gem.SetTimeFormat(12);
            else if (CMES.m_nTimeFormat == 1) m_gem.SetTimeFormat(16);
        }

        private void m_gem_OnOfflineRequest(object sender, AxEZGEMLib._DEZGEMEvents_OnOfflineRequestEvent e)
        {
            CMES.m_nPrevControlState = CMES.m_nControlState;
            CMES.m_nControlState = (uint)ControlState.Offline;

            SetControlState(CMES.m_nControlState);

            labelControlstate.Text = "OFFLINE";

            btnOffline.Enabled = false;
            btn_offline_data.Enabled = true;
            btnLocal.Enabled = true;
            btnRemote.Enabled = true;
            LogWR_.MesControlState(CMES.m_nControlState);
        }

        private void m_gem_OnOnlineLocal(object sender, EventArgs e) { SetControlState((uint)ControlState.Manual); }

        private void m_gem_OnOnlineRemote(object sender, EventArgs e)
        {
            if (CMES.m_nRequestControl == (uint)ControlState.TrackIn) SetControlState(CMES.m_nRequestControl);
            else if (CMES.m_nRequestControl == (uint)ControlState.Remote) SetControlState(CMES.m_nRequestControl);
        }

        private void m_gem_OnOnlineRequest(object sender, AxEZGEMLib._DEZGEMEvents_OnOnlineRequestEvent e)
        {
            int lMsgId = e.lMsgId;

            if (CMES.m_nControlState == (uint)ControlState.Offline)
            {
                m_gem.AcceptOnlineRequest(lMsgId);

                if (CMES.m_nPrevControlState == (uint)ControlState.Remote) SetControlState(CMES.m_nPrevControlState);
                else if (CMES.m_nPrevControlState == (uint)ControlState.TrackIn) SetControlState(CMES.m_nPrevControlState);
                else if (CMES.m_nPrevControlState == (uint)ControlState.Manual) SetControlState(CMES.m_nPrevControlState);
            }
            else
            {
                m_gem.DenyOnlineRequest(lMsgId);
            }
            LogWR_.MesControlState(CMES.m_nControlState);
        }

        private void m_gem_OnRemoteCommand(object sender, AxEZGEMLib._DEZGEMEvents_OnRemoteCommandEvent e)
        {
            //////////////////////////////////////////////////////////////////
            //				REMOTE COMMAND
            //		Remote Command 는 Start시 미리 등록 되어야 함
            //		등록되지 않은 상태에서는 해당 함수를 타지 않고 자동으로 Nack처리 됨

            int nParamCount = e.nParamCount;
            int lMsgId = e.lMsgId;
            string strCommand = e.strCommand; //rcmd 
            string strParamName, strParamValue;
            short nAck = 0x00;  // 응답코드

            for (int i = 0; i < nParamCount; i++)
            {
                strParamName = m_gem.GetRemoteCommandParamName(lMsgId, strCommand, (short)i);
                strParamValue = m_gem.GetRemoteCommandParamValue(lMsgId, strCommand, (short)i);

                ///////////////////
                if (strParamName == CPNAME.lotno) CMES.cpvalue.lotno = strParamValue;
                else if (strParamName == CPNAME.product) CMES.cpvalue.lotno = strParamValue;
                else if (strParamName == CPNAME.activate) CMES.cpvalue.activate = strParamValue;
                else nAck = 0x03;
            }
            if (nAck == 0x03)
            {
                m_gem.ReplyRemoteCommand(e.lMsgId, strCommand, nAck);
                return;
            }

            if (strCommand == RCMD.pp_select)
            {

            }
            else if (strCommand == RCMD.req_lot_trackin)
            {

            }
            else if (strCommand == RCMD.req_loss_window)
            {
                //   m_pLossReport.Show();
            }
            m_gem.ReplyRemoteCommand(lMsgId, strCommand, nAck);
        }

        private void m_gem_OnSecsMsgIn(object sender, AxEZGEMLib._DEZGEMEvents_OnSecsMsgInEvent e)
        {
            string strLog;
            short nStream, nFunction, nWbit;
            nStream = e.nStream;
            nFunction = e.nFunction;
            nWbit = e.nWbit;
            DateTime now;
            now = DateTime.Now;

            strLog = /* now.ToString("yyyy") + "-" + now.ToString("MM") + "-" + now.ToString("dd") + " " + */ now.ToString("HH") + ":" + now.ToString("mm") + ":" + now.ToString("ss") + " (HOST->EQ) S" + nStream.ToString() + "F" + nFunction.ToString();
            if (nWbit == 1)
            {
                strLog += "W";
            }
            AddLog(strLog);
        }

        private void m_gem_OnSecsMsgOut(object sender, AxEZGEMLib._DEZGEMEvents_OnSecsMsgOutEvent e)
        {
            string strLog;
            short nStream, nFunction, nWbit;
            nStream = e.nStream;
            nFunction = e.nFunction;
            nWbit = e.nWbit;
            DateTime now;
            now = DateTime.Now;

            strLog = /* now.ToString("yyyy") + "-" + now.ToString("MM") + "-" + now.ToString("dd") + " " + */ now.ToString("HH") + ":" + now.ToString("mm") + ":" + now.ToString("ss") + " (HOST<-EQ) S" + nStream.ToString() + "F" + nFunction.ToString();
            if (nWbit == 1)
            {
                strLog += "W";
            }
            AddLog(strLog);
        }

        private void m_gem_OnTerminalMessageMulti(object sender, AxEZGEMLib._DEZGEMEvents_OnTerminalMessageMultiEvent e)
        {
            int lMsgId = e.lMsgId;
            int nCount = e.nCount;
            string strMsg;

            AddLog("■ TERMINAL MESSAGE FROM HOST : ");

            List<string> stringList = new List<string>();
            for (int i = 0; i < nCount; i++)
            {
                strMsg = m_gem.GetTerminalMessageMulti(lMsgId, (short)i);
                AddLog(strMsg);
                stringList.Add(strMsg);
            }

            m_gem.AcceptTerminalMessage(lMsgId);

            string[] strArray = stringList.ToArray();
            //strMsg = string.Join(((char)13).ToString(), strArray);
            m_fHostMSG.ShowMessage(strArray);
            //m_fHostMSG.Show();
            //stringList = null;
            // strArray = null;
            //delete stringArray;
        }

        private void m_gem_OnTerminalMessageSingle(object sender, AxEZGEMLib._DEZGEMEvents_OnTerminalMessageSingleEvent e)
        {
            int lMsgId = e.lMsgId;
            string strMsg = e.strMsg;

            m_gem.AcceptTerminalMessage(lMsgId);
            AddLog("■ TERMINAL MESSAGE FROM HOST : ");
            AddLog(strMsg);

            string[] strArray = { strMsg };
            m_fHostMSG.ShowMessage(strArray);
        }

        private void FRMSecsGem_FormClosed(object sender, FormClosedEventArgs e)
        {
            m_gem.Stop();
            //이벤트 삭제
            SUBFRM_.gUserID.SEND_CHANGE_USER_ID -= new EventUserIDHandler_(GET_USER_ID);
        }

        public void Blade_NEW(eSpindle spindle, string strSpec)
        {
            if (spindle == eSpindle.Sp1)
            { //1번 블레이드 장착 
                AddLog("Blade1 instell : " + strSpec);
                CMES.svvalue.materialid_1 = strSpec;
                m_gem.SetCurrentStatusValue(SVID.materialid_1, CMES.svvalue.materialid_1);
                CMES.svvalue.materialid_kit = strSpec;
                m_gem.SetCurrentStatusValue(SVID.materialid_kit, CMES.svvalue.materialid_kit);
                m_gem.SendEventReport(CEID.kit_material);
            }
            else
            {//2번 블레이드 장착 
                AddLog("Blade2 instell : " + strSpec);
                CMES.svvalue.materialid_2 = strSpec;
                m_gem.SetCurrentStatusValue(SVID.materialid_2, CMES.svvalue.materialid_2);
                CMES.svvalue.materialid_kit = strSpec;
                m_gem.SetCurrentStatusValue(SVID.materialid_kit, CMES.svvalue.materialid_kit);
                m_gem.SendEventReport(CEID.kit_material);
            }
        }

        public void Blade_Del(eSpindle spindle, string strSpec)
        {
            if (spindle == eSpindle.Sp1)
            {
                AddLog("Blade1 Remove : " + strSpec);
                strSpec = m_gem.GetCurrentStatusValue(SVID.materialid_1);
                //m_gem.SetCurrentStatusValue(svid_materialid_1, svvalue.materialid_1);

                CMES.svvalue.materialid_dekit = strSpec;
                m_gem.SetCurrentStatusValue(SVID.materialid_dekit, CMES.svvalue.materialid_dekit);
                AddLog("Blade1 Remove : " + strSpec + " ok");

                CMES.svvalue.materialid_1 = "";
                m_gem.SetCurrentStatusValue(SVID.materialid_1, CMES.svvalue.materialid_1);
                m_gem.SendEventReport(CEID.dekit_material);
            } //1번 블레이드 탈착 
            else
            {
                AddLog("Blade2 Remove : " + strSpec);

                strSpec = m_gem.GetCurrentStatusValue(SVID.materialid_2);
                //m_gem.SetCurrentStatusValue(svid_materialid_2, svvalue.materialid_2);
                CMES.svvalue.materialid_dekit = strSpec;
                m_gem.SetCurrentStatusValue(SVID.materialid_dekit, CMES.svvalue.materialid_dekit);
                AddLog("Blade2 Remove : " + strSpec + " ok");

                CMES.svvalue.materialid_2 = "";
                m_gem.SetCurrentStatusValue(SVID.materialid_2, CMES.svvalue.materialid_2);
                m_gem.SendEventReport(CEID.dekit_material);
            } //2번 블레이드 탈착 
        }

        public void GET_USER_ID()
        {
            CMES.svvalue.userid = DATA_.USER_ID;
            CMES.svvalue.username = DATA_.USER_NAME;
            m_gem.SetCurrentStatusValue(SVID.userid, CMES.svvalue.userid);
            m_gem.SendEventReport(CEID.change_userid);

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.ChangeUserID();
        }

        public void Lot_Start()
        { // 초기 한번만 
            m_gem.SetCurrentStatusValue(SVID.product_model, CMES.svvalue.product_model);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.NotUse) tabState.Text = "Run";
            tabStarttime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm");
            m_gem.SetCurrentStatusValue(SVID.lotid, CMES.svvalue.lotid);
            m_gem.SendEventReport(CEID.lot_start);

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.LotStart(tabStarttime.Text);
            Process_Start();//초기에 시작
        }

        public void Process_Start()
        { //초기에 시작
            m_gem.SendEventReport(CEID.process_start);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.ProcessStart();
        }

        public void BarProcess_Start()
        { //소재 투입떄 마다 
            string strBarId, strLotId;
            strLotId = m_gem.GetCurrentStatusValue(SVID.lotid);
            strBarId = strLotId + "#" + CInt.Is[CInt.InCnt].ToString();
            m_gem.SetCurrentStatusValue(SVID.bar_process_lotid, strBarId);
            m_gem.SendEventReport(CEID.bar_process_start);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.InBar();
        }

        public void BarProcess_End()
        { //소재 끝날떄 마다 
            SetDcolData();
            m_gem.SendEventReport(CEID.data_collection);

            string strBarId, strLotId;
            strLotId = m_gem.GetCurrentStatusValue(SVID.lotid);
            strBarId = strLotId + "#" + CInt.Is[CInt.OutCnt].ToString();
            m_gem.SetCurrentStatusValue(SVID.bar_process_lotid, strBarId);
            m_gem.SendEventReport(CEID.bar_process_end);

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.OutBar();
        }

        public void Process_End()
        {
            m_gem.SendEventReport(CEID.process_end);
            //DATA_.IsBIT[B.EES_Trackin] = false; //22.0526 HK.PARK 아직 LOT이 안끝났는데... TRAC IN FLAG OFF??

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.ProcessEnd();
        } //소재 언로딩 보고

        public void Lot_End()
        {
            btn_readlot.Enabled = true;
            btn_RequestLotTrackIn.Enabled = true;

            m_gem.SetCurrentStatusValue(SVID.lotid, CMES.svvalue.lotid);
            m_gem.SendEventReport(CEID.lot_end);
            CBit.Is[CBit.EESLotValidation] = false;
            CBit.Is[CBit.EESTrackin] = false;
            CInt.Is[CInt.OutCnt] = 0;
            tabState.Text = "";
            tb_readlotid.Text = "";

            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.LotEnd();
        } //LOT END 보고

        public void SenEvent_ReportLossState(string strLossValue, string subLossValue)
        {
            CMES.svvalue.lossstate = strLossValue;
            m_gem.SetCurrentStatusValue(SVID.lossstate, CMES.svvalue.lossstate);
            m_gem.SendEventReport(CEID.report_loss_state);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.LossReport(strLossValue, subLossValue);
        } //LOSS 정지 보고

        private void button1_Click(object sender, EventArgs e)
        {
            Lot_Start();
            Process_Start();//초기에 시작
            BarProcess_Start(); //소재 투입떄 마다 
            BarProcess_End(); //소재 끝날떄 마다 
            Process_End();//종료시 
            Lot_End(); // 종료시
        }

        private void m_gem_OnEstablishCommRequest(object sender, AxEZGEMLib._DEZGEMEvents_OnEstablishCommRequestEvent e)
        {

        }

        private void LBL_USER_ID_DoubleClick(object sender, EventArgs e)
        {
            bool bRTN = false;
            SUBFRM_.gInputBox.sRESULT = "";
            CMES.svvalue.userid = UTIL_.InputMessage("USER ID", "WRITE USER ID !", "", false, ref bRTN);
        }

        private void LBL_USER_NAME_DoubleClick(object sender, EventArgs e)
        {
            bool bRTN = false;
            SUBFRM_.gInputBox.sRESULT = "";
            CMES.svvalue.username = UTIL_.InputMessage("USER NAME", "WRITE USER NAME !", "", false, ref bRTN);
        }

        private void BTN_CHANGE_USER_ID_Click(object sender, EventArgs e)
        {
            if (DATA_.eMCStatus == eMachineStatus.AUTO || DATA_.eMCStatus == eMachineStatus.INITIAL) return;
            SUBFRM_.gUserID.Initailize_View();
        }

        public void Err_On(string ErrID)
        {
            if (ErrID == "") return;
            string strALID = ErrID;
            CMES.ErrID = ErrID;
            CMES.bErrReset = false;

            if (!CMES.bConnected)
            {
                CMES.bErrName = true;
                if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.SetAlarm("1," + ErrID.ToString());
                return;
            }
            int nALID = Convert.ToInt32(strALID);
            short nALCD = m_gem.GetAlarmCode(nALID);
            string strALTX = m_gem.GetAlarmText(nALID);
            string strALCD = nALCD.ToString();

            nALCD = (short)(0x80 + nALCD);
            CMES.bErrName = true;
            m_gem.SendAlarmReport(nALID, nALCD);
            AddLog("ErrorOn Altx = " + strALTX);
            AddLog("ErrorOn Alcd = " + strALCD);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.SetAlarm("1," + ErrID.ToString());
        }

        public void Err_Reset()
        {
            if (CMES.ErrID == "") return;
            string strALID = CMES.ErrID;
            int nALID = Convert.ToInt32(strALID);
            if (!CMES.bConnected)
            {
                if (CMES.bErrName)
                {
                    CMES.bErrReset = true;
                    if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.SetAlarm("0,-");
                }
                CMES.bErrName = false;
                return;
            }

            short nALCD = m_gem.GetAlarmCode(nALID);
            string strALTX = m_gem.GetAlarmText(nALID);
            if (CMES.bErrName)
            {
                CMES.bErrReset = true;
                m_gem.SendAlarmReport(nALID, 0x00);
                AddLog("ErrorReset Altx = " + strALTX);
                AddLog("ErrorReset Alcd = " + nALCD.ToString());
                if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) LogWR_.SetAlarm("0,-");
            }
            CMES.bErrName = false;
        }

        private void btn_Manual_loss_Click(object sender, EventArgs e) { F.GEMStop.INI(); }

        private void btn_lotend_Click(object sender, EventArgs e)
        {
            if (CBit.Check(CBit.MesWaitLotend)) {
                Process_End();
                btn_lotend.BackColor = Color.White;
                Lot_End();
            }
        }

        private void btn_product_mode1_Click(object sender, EventArgs e)
        {
            if (CMES.bProductMode) return;
            CMES.bProductMode = true;
            m_gem.SetCurrentStatusValue(SVID.production_type, ((int)ProductType.Product).ToString());
            m_gem.SendEventReport(CEID.production_type);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use)
            {
                LogWR_.AcsProductionType(((int)ProductType.Product).ToString());
            }
        } // product

        private void btn_product_mode2_Click(object sender, EventArgs e)
        {
            if (!CMES.bProductMode) return;
            CMES.bProductMode = false;
            m_gem.SetCurrentStatusValue(SVID.production_type, ((int)ProductType.PreProduct).ToString());
            m_gem.SendEventReport(CEID.production_type);
            if (CMC.Is[CMC.UseACS] == (int)eUSE.Use) {
                LogWR_.AcsProductionType(((int)ProductType.PreProduct).ToString());
            }
        } // sampling

        private void tabStarttime_TextChanged(object sender, EventArgs e)
        {

        }
    }
}