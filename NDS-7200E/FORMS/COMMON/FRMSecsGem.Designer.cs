namespace NDS_7200E.FORMS
{
    partial class FRMSecsGem
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRMSecsGem));
            this.m_gem = new AxEZGEMLib.AxEZGEM();
            this.labelControlstate = new System.Windows.Forms.Label();
            this.labelConnectstate = new System.Windows.Forms.Label();
            this.lPORT = new System.Windows.Forms.Label();
            this.lIP = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnRemote = new System.Windows.Forms.Button();
            this.btnOffline = new System.Windows.Forms.Button();
            this.btnLocal = new System.Windows.Forms.Button();
            this.gbTerminalMsg = new System.Windows.Forms.GroupBox();
            this.lbxLog = new System.Windows.Forms.ListBox();
            this.timer_Gemstart = new System.Windows.Forms.Timer(this.components);
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lbLotStart = new System.Windows.Forms.Label();
            this.btn_centeroffset_log = new System.Windows.Forms.Button();
            this.tb_readlotid = new System.Windows.Forms.TextBox();
            this.btn_RequestLotTrackIn = new System.Windows.Forms.Button();
            this.btn_readlot = new System.Windows.Forms.Button();
            this.btn_offline_data = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabLotid = new System.Windows.Forms.TextBox();
            this.tabModel = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tabState = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabRecipe = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tabStarttime = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_ees_prc_state = new System.Windows.Forms.Label();
            this.btn_Manual_loss = new System.Windows.Forms.Button();
            this.btn_lotend = new System.Windows.Forms.Button();
            this.btn_product_mode1 = new System.Windows.Forms.Button();
            this.btn_product_mode2 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BTN_CHANGE_USER_ID = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.LBL_USER_NAME = new System.Windows.Forms.Label();
            this.LBL_USER_ID = new System.Windows.Forms.Label();
            this.AcsControlstate = new System.Windows.Forms.Label();
            this.lb2Sec = new System.Windows.Forms.Label();
            this.lb5Sec = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.m_gem)).BeginInit();
            this.gbTerminalMsg.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // m_gem
            // 
            this.m_gem.Enabled = true;
            this.m_gem.Location = new System.Drawing.Point(321, 316);
            this.m_gem.Name = "m_gem";
            this.m_gem.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("m_gem.OcxState")));
            this.m_gem.Size = new System.Drawing.Size(55, 37);
            this.m_gem.TabIndex = 851;
            this.m_gem.Visible = false;
            this.m_gem.OnConnected += new System.EventHandler(this.m_gem_OnConnected);
            this.m_gem.OnDisconnected += new System.EventHandler(this.m_gem_OnDisconnected);
            this.m_gem.OnDateTimeSetRequest += new AxEZGEMLib._DEZGEMEvents_OnDateTimeSetRequestEventHandler(this.m_gem_OnDateTimeSetRequest);
            this.m_gem.OnEstablishCommRequest += new AxEZGEMLib._DEZGEMEvents_OnEstablishCommRequestEventHandler(this.m_gem_OnEstablishCommRequest);
            this.m_gem.OnOnlineRequest += new AxEZGEMLib._DEZGEMEvents_OnOnlineRequestEventHandler(this.m_gem_OnOnlineRequest);
            this.m_gem.OnOfflineRequest += new AxEZGEMLib._DEZGEMEvents_OnOfflineRequestEventHandler(this.m_gem_OnOfflineRequest);
            this.m_gem.OnRemoteCommand += new AxEZGEMLib._DEZGEMEvents_OnRemoteCommandEventHandler(this.m_gem_OnRemoteCommand);
            this.m_gem.OnNewEquipConst += new AxEZGEMLib._DEZGEMEvents_OnNewEquipConstEventHandler(this.m_gem_OnNewEquipConst);
            this.m_gem.OnCommEstablished += new System.EventHandler(this.m_gem_OnCommEstablished);
            this.m_gem.OnTerminalMessageSingle += new AxEZGEMLib._DEZGEMEvents_OnTerminalMessageSingleEventHandler(this.m_gem_OnTerminalMessageSingle);
            this.m_gem.OnTerminalMessageMulti += new AxEZGEMLib._DEZGEMEvents_OnTerminalMessageMultiEventHandler(this.m_gem_OnTerminalMessageMulti);
            this.m_gem.OnMsgRequested += new AxEZGEMLib._DEZGEMEvents_OnMsgRequestedEventHandler(this.m_gem_OnMsgRequested);
            this.m_gem.OnOnlineLocal += new System.EventHandler(this.m_gem_OnOnlineLocal);
            this.m_gem.OnOnlineRemote += new System.EventHandler(this.m_gem_OnOnlineRemote);
            this.m_gem.OnSecsMsgIn += new AxEZGEMLib._DEZGEMEvents_OnSecsMsgInEventHandler(this.m_gem_OnSecsMsgIn);
            this.m_gem.OnSecsMsgOut += new AxEZGEMLib._DEZGEMEvents_OnSecsMsgOutEventHandler(this.m_gem_OnSecsMsgOut);
            // 
            // labelControlstate
            // 
            this.labelControlstate.BackColor = System.Drawing.Color.White;
            this.labelControlstate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelControlstate.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControlstate.ForeColor = System.Drawing.Color.Black;
            this.labelControlstate.Location = new System.Drawing.Point(1, 43);
            this.labelControlstate.Name = "labelControlstate";
            this.labelControlstate.Size = new System.Drawing.Size(124, 22);
            this.labelControlstate.TabIndex = 858;
            this.labelControlstate.Text = "OFFLINE";
            this.labelControlstate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelConnectstate
            // 
            this.labelConnectstate.BackColor = System.Drawing.Color.White;
            this.labelConnectstate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelConnectstate.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelConnectstate.ForeColor = System.Drawing.Color.Black;
            this.labelConnectstate.Location = new System.Drawing.Point(1, 22);
            this.labelConnectstate.Name = "labelConnectstate";
            this.labelConnectstate.Size = new System.Drawing.Size(124, 22);
            this.labelConnectstate.TabIndex = 856;
            this.labelConnectstate.Text = "NOT CONNECTED";
            this.labelConnectstate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lPORT
            // 
            this.lPORT.BackColor = System.Drawing.Color.White;
            this.lPORT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lPORT.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lPORT.ForeColor = System.Drawing.Color.Black;
            this.lPORT.Location = new System.Drawing.Point(412, 258);
            this.lPORT.Name = "lPORT";
            this.lPORT.Size = new System.Drawing.Size(86, 21);
            this.lPORT.TabIndex = 855;
            this.lPORT.Tag = "24";
            this.lPORT.Text = "5100";
            this.lPORT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lIP
            // 
            this.lIP.BackColor = System.Drawing.Color.LemonChiffon;
            this.lIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lIP.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lIP.ForeColor = System.Drawing.Color.Black;
            this.lIP.Location = new System.Drawing.Point(253, 258);
            this.lIP.Name = "lIP";
            this.lIP.Size = new System.Drawing.Size(160, 21);
            this.lIP.TabIndex = 853;
            this.lIP.Tag = "24";
            this.lIP.Text = "192.168.100.117";
            this.lIP.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.White;
            this.btnStop.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.ForeColor = System.Drawing.Color.Black;
            this.btnStop.Location = new System.Drawing.Point(80, 313);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(78, 33);
            this.btnStop.TabIndex = 860;
            this.btnStop.Text = "STOP";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Visible = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.White;
            this.btnStart.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.ForeColor = System.Drawing.Color.Black;
            this.btnStart.Location = new System.Drawing.Point(2, 313);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(78, 33);
            this.btnStart.TabIndex = 859;
            this.btnStart.Text = "START";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Visible = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnRemote
            // 
            this.btnRemote.BackColor = System.Drawing.Color.White;
            this.btnRemote.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemote.ForeColor = System.Drawing.Color.Black;
            this.btnRemote.Location = new System.Drawing.Point(3, 2);
            this.btnRemote.Name = "btnRemote";
            this.btnRemote.Size = new System.Drawing.Size(98, 37);
            this.btnRemote.TabIndex = 862;
            this.btnRemote.Text = "RMS\r\n(REMOTE)";
            this.btnRemote.UseVisualStyleBackColor = false;
            this.btnRemote.Click += new System.EventHandler(this.btnRemote_Click);
            // 
            // btnOffline
            // 
            this.btnOffline.BackColor = System.Drawing.Color.White;
            this.btnOffline.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOffline.ForeColor = System.Drawing.Color.Black;
            this.btnOffline.Location = new System.Drawing.Point(159, 313);
            this.btnOffline.Name = "btnOffline";
            this.btnOffline.Size = new System.Drawing.Size(78, 33);
            this.btnOffline.TabIndex = 861;
            this.btnOffline.Text = "OFFLINE";
            this.btnOffline.UseVisualStyleBackColor = false;
            this.btnOffline.Visible = false;
            this.btnOffline.Click += new System.EventHandler(this.btnOffline_Click);
            // 
            // btnLocal
            // 
            this.btnLocal.BackColor = System.Drawing.Color.White;
            this.btnLocal.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLocal.ForeColor = System.Drawing.Color.Black;
            this.btnLocal.Location = new System.Drawing.Point(101, 2);
            this.btnLocal.Name = "btnLocal";
            this.btnLocal.Size = new System.Drawing.Size(98, 37);
            this.btnLocal.TabIndex = 863;
            this.btnLocal.Text = "TRACKIN";
            this.btnLocal.UseVisualStyleBackColor = false;
            this.btnLocal.Click += new System.EventHandler(this.btnLocal_Click);
            // 
            // gbTerminalMsg
            // 
            this.gbTerminalMsg.Controls.Add(this.lbxLog);
            this.gbTerminalMsg.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTerminalMsg.ForeColor = System.Drawing.Color.Black;
            this.gbTerminalMsg.Location = new System.Drawing.Point(127, 23);
            this.gbTerminalMsg.Name = "gbTerminalMsg";
            this.gbTerminalMsg.Size = new System.Drawing.Size(371, 63);
            this.gbTerminalMsg.TabIndex = 864;
            this.gbTerminalMsg.TabStop = false;
            this.gbTerminalMsg.Text = "Log";
            // 
            // lbxLog
            // 
            this.lbxLog.FormattingEnabled = true;
            this.lbxLog.Location = new System.Drawing.Point(3, 14);
            this.lbxLog.Name = "lbxLog";
            this.lbxLog.Size = new System.Drawing.Size(363, 43);
            this.lbxLog.TabIndex = 0;
            // 
            // timer_Gemstart
            // 
            this.timer_Gemstart.Interval = 10000;
            this.timer_Gemstart.Tick += new System.EventHandler(this.timer_Gemstart_Tick);
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.Transparent;
            this.groupBox5.Controls.Add(this.lbLotStart);
            this.groupBox5.Controls.Add(this.btn_centeroffset_log);
            this.groupBox5.Controls.Add(this.tb_readlotid);
            this.groupBox5.Controls.Add(this.btn_RequestLotTrackIn);
            this.groupBox5.Controls.Add(this.btn_readlot);
            this.groupBox5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(2, 131);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(496, 86);
            this.groupBox5.TabIndex = 866;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "LOT ID";
            // 
            // lbLotStart
            // 
            this.lbLotStart.BackColor = System.Drawing.Color.White;
            this.lbLotStart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbLotStart.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLotStart.ForeColor = System.Drawing.Color.Black;
            this.lbLotStart.Location = new System.Drawing.Point(3, 47);
            this.lbLotStart.Name = "lbLotStart";
            this.lbLotStart.Size = new System.Drawing.Size(46, 36);
            this.lbLotStart.TabIndex = 896;
            this.lbLotStart.Text = "LOT";
            this.lbLotStart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_centeroffset_log
            // 
            this.btn_centeroffset_log.BackColor = System.Drawing.Color.White;
            this.btn_centeroffset_log.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_centeroffset_log.Location = new System.Drawing.Point(49, 47);
            this.btn_centeroffset_log.Name = "btn_centeroffset_log";
            this.btn_centeroffset_log.Size = new System.Drawing.Size(444, 36);
            this.btn_centeroffset_log.TabIndex = 3;
            this.btn_centeroffset_log.Text = "[LOT END LOG VIEWER] CENTER OFFSET LOG";
            this.btn_centeroffset_log.UseVisualStyleBackColor = false;
            this.btn_centeroffset_log.Click += new System.EventHandler(this.btn_center_offset_log_Click);
            // 
            // tb_readlotid
            // 
            this.tb_readlotid.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_readlotid.Location = new System.Drawing.Point(4, 13);
            this.tb_readlotid.Name = "tb_readlotid";
            this.tb_readlotid.Size = new System.Drawing.Size(251, 27);
            this.tb_readlotid.TabIndex = 0;
            // 
            // btn_RequestLotTrackIn
            // 
            this.btn_RequestLotTrackIn.BackColor = System.Drawing.Color.White;
            this.btn_RequestLotTrackIn.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_RequestLotTrackIn.Location = new System.Drawing.Point(375, 8);
            this.btn_RequestLotTrackIn.Name = "btn_RequestLotTrackIn";
            this.btn_RequestLotTrackIn.Size = new System.Drawing.Size(119, 39);
            this.btn_RequestLotTrackIn.TabIndex = 2;
            this.btn_RequestLotTrackIn.Text = "LOT\r\nTACK-IN";
            this.btn_RequestLotTrackIn.UseVisualStyleBackColor = false;
            this.btn_RequestLotTrackIn.Click += new System.EventHandler(this.btn_RequestLotTrackIn_Click);
            // 
            // btn_readlot
            // 
            this.btn_readlot.BackColor = System.Drawing.Color.White;
            this.btn_readlot.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_readlot.Location = new System.Drawing.Point(257, 8);
            this.btn_readlot.Name = "btn_readlot";
            this.btn_readlot.Size = new System.Drawing.Size(119, 39);
            this.btn_readlot.TabIndex = 1;
            this.btn_readlot.Text = "LOT VALIDATION";
            this.btn_readlot.UseVisualStyleBackColor = false;
            this.btn_readlot.Click += new System.EventHandler(this.btn_readlot_Click);
            // 
            // btn_offline_data
            // 
            this.btn_offline_data.BackColor = System.Drawing.Color.White;
            this.btn_offline_data.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_offline_data.ForeColor = System.Drawing.Color.Black;
            this.btn_offline_data.Location = new System.Drawing.Point(199, 2);
            this.btn_offline_data.Name = "btn_offline_data";
            this.btn_offline_data.Size = new System.Drawing.Size(98, 37);
            this.btn_offline_data.TabIndex = 868;
            this.btn_offline_data.Text = "OFFLINE";
            this.btn_offline_data.UseVisualStyleBackColor = false;
            this.btn_offline_data.Click += new System.EventHandler(this.btn_offline_data_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(243, 314);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(70, 27);
            this.button1.TabIndex = 869;
            this.button1.Text = "LOT TEST";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(2, 218);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 21);
            this.label1.TabIndex = 870;
            this.label1.Text = "LOTID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabLotid
            // 
            this.tabLotid.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabLotid.Location = new System.Drawing.Point(70, 218);
            this.tabLotid.Name = "tabLotid";
            this.tabLotid.ReadOnly = true;
            this.tabLotid.Size = new System.Drawing.Size(182, 21);
            this.tabLotid.TabIndex = 871;
            // 
            // tabModel
            // 
            this.tabModel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabModel.Location = new System.Drawing.Point(321, 218);
            this.tabModel.Name = "tabModel";
            this.tabModel.ReadOnly = true;
            this.tabModel.Size = new System.Drawing.Size(177, 21);
            this.tabModel.TabIndex = 873;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(253, 218);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 21);
            this.label2.TabIndex = 872;
            this.label2.Text = "MODEL";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabState
            // 
            this.tabState.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabState.Location = new System.Drawing.Point(321, 238);
            this.tabState.Name = "tabState";
            this.tabState.ReadOnly = true;
            this.tabState.Size = new System.Drawing.Size(177, 21);
            this.tabState.TabIndex = 877;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(253, 238);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 21);
            this.label3.TabIndex = 876;
            this.label3.Text = "STATE";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabRecipe
            // 
            this.tabRecipe.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabRecipe.Location = new System.Drawing.Point(70, 238);
            this.tabRecipe.Name = "tabRecipe";
            this.tabRecipe.ReadOnly = true;
            this.tabRecipe.Size = new System.Drawing.Size(182, 21);
            this.tabRecipe.TabIndex = 875;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(2, 238);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 21);
            this.label4.TabIndex = 874;
            this.label4.Text = "RECIPE";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabStarttime
            // 
            this.tabStarttime.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabStarttime.Location = new System.Drawing.Point(70, 258);
            this.tabStarttime.Name = "tabStarttime";
            this.tabStarttime.ReadOnly = true;
            this.tabStarttime.Size = new System.Drawing.Size(182, 21);
            this.tabStarttime.TabIndex = 879;
            this.tabStarttime.TextChanged += new System.EventHandler(this.tabStarttime_TextChanged);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(2, 258);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 21);
            this.label5.TabIndex = 878;
            this.label5.Text = "START TIME";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ees_prc_state
            // 
            this.lbl_ees_prc_state.BackColor = System.Drawing.Color.White;
            this.lbl_ees_prc_state.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_ees_prc_state.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ees_prc_state.ForeColor = System.Drawing.Color.Black;
            this.lbl_ees_prc_state.Location = new System.Drawing.Point(1, 1);
            this.lbl_ees_prc_state.Name = "lbl_ees_prc_state";
            this.lbl_ees_prc_state.Size = new System.Drawing.Size(124, 22);
            this.lbl_ees_prc_state.TabIndex = 880;
            this.lbl_ees_prc_state.Text = "SUDDEN STOP";
            this.lbl_ees_prc_state.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Manual_loss
            // 
            this.btn_Manual_loss.BackColor = System.Drawing.Color.White;
            this.btn_Manual_loss.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Manual_loss.Location = new System.Drawing.Point(168, 279);
            this.btn_Manual_loss.Name = "btn_Manual_loss";
            this.btn_Manual_loss.Size = new System.Drawing.Size(167, 34);
            this.btn_Manual_loss.TabIndex = 881;
            this.btn_Manual_loss.Text = "MANUAL LOSS";
            this.btn_Manual_loss.UseVisualStyleBackColor = false;
            this.btn_Manual_loss.Click += new System.EventHandler(this.btn_Manual_loss_Click);
            // 
            // btn_lotend
            // 
            this.btn_lotend.BackColor = System.Drawing.Color.White;
            this.btn_lotend.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_lotend.Location = new System.Drawing.Point(1, 279);
            this.btn_lotend.Name = "btn_lotend";
            this.btn_lotend.Size = new System.Drawing.Size(167, 34);
            this.btn_lotend.TabIndex = 882;
            this.btn_lotend.Text = "LOT END";
            this.btn_lotend.UseVisualStyleBackColor = false;
            this.btn_lotend.Click += new System.EventHandler(this.btn_lotend_Click);
            // 
            // btn_product_mode1
            // 
            this.btn_product_mode1.BackColor = System.Drawing.Color.White;
            this.btn_product_mode1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_product_mode1.Location = new System.Drawing.Point(297, 2);
            this.btn_product_mode1.Name = "btn_product_mode1";
            this.btn_product_mode1.Size = new System.Drawing.Size(98, 37);
            this.btn_product_mode1.TabIndex = 883;
            this.btn_product_mode1.Text = "PRODUCT";
            this.btn_product_mode1.UseVisualStyleBackColor = false;
            this.btn_product_mode1.Click += new System.EventHandler(this.btn_product_mode1_Click);
            // 
            // btn_product_mode2
            // 
            this.btn_product_mode2.BackColor = System.Drawing.Color.White;
            this.btn_product_mode2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_product_mode2.Location = new System.Drawing.Point(395, 2);
            this.btn_product_mode2.Name = "btn_product_mode2";
            this.btn_product_mode2.Size = new System.Drawing.Size(98, 37);
            this.btn_product_mode2.TabIndex = 884;
            this.btn_product_mode2.Text = "SAMPLING";
            this.btn_product_mode2.UseVisualStyleBackColor = false;
            this.btn_product_mode2.Click += new System.EventHandler(this.btn_product_mode2_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.btnLocal);
            this.panel1.Controls.Add(this.btnRemote);
            this.panel1.Controls.Add(this.btn_product_mode2);
            this.panel1.Controls.Add(this.btn_offline_data);
            this.panel1.Controls.Add(this.btn_product_mode1);
            this.panel1.Location = new System.Drawing.Point(2, 88);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(496, 42);
            this.panel1.TabIndex = 885;
            // 
            // BTN_CHANGE_USER_ID
            // 
            this.BTN_CHANGE_USER_ID.BackColor = System.Drawing.Color.White;
            this.BTN_CHANGE_USER_ID.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CHANGE_USER_ID.Location = new System.Drawing.Point(335, 279);
            this.BTN_CHANGE_USER_ID.Name = "BTN_CHANGE_USER_ID";
            this.BTN_CHANGE_USER_ID.Size = new System.Drawing.Size(165, 34);
            this.BTN_CHANGE_USER_ID.TabIndex = 891;
            this.BTN_CHANGE_USER_ID.Text = "CHANGE USER ID";
            this.BTN_CHANGE_USER_ID.UseVisualStyleBackColor = false;
            this.BTN_CHANGE_USER_ID.Click += new System.EventHandler(this.BTN_CHANGE_USER_ID_Click);
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.DimGray;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(306, 1);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(66, 21);
            this.label9.TabIndex = 895;
            this.label9.Text = "USER NAME";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.DimGray;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(126, 1);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 21);
            this.label8.TabIndex = 894;
            this.label8.Text = "USER ID";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LBL_USER_NAME
            // 
            this.LBL_USER_NAME.BackColor = System.Drawing.Color.White;
            this.LBL_USER_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBL_USER_NAME.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_USER_NAME.ForeColor = System.Drawing.Color.Black;
            this.LBL_USER_NAME.Location = new System.Drawing.Point(372, 1);
            this.LBL_USER_NAME.Name = "LBL_USER_NAME";
            this.LBL_USER_NAME.Size = new System.Drawing.Size(128, 21);
            this.LBL_USER_NAME.TabIndex = 893;
            this.LBL_USER_NAME.Text = "USER NAME";
            this.LBL_USER_NAME.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LBL_USER_NAME.DoubleClick += new System.EventHandler(this.LBL_USER_NAME_DoubleClick);
            // 
            // LBL_USER_ID
            // 
            this.LBL_USER_ID.BackColor = System.Drawing.Color.White;
            this.LBL_USER_ID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBL_USER_ID.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_USER_ID.ForeColor = System.Drawing.Color.Black;
            this.LBL_USER_ID.Location = new System.Drawing.Point(183, 1);
            this.LBL_USER_ID.Name = "LBL_USER_ID";
            this.LBL_USER_ID.Size = new System.Drawing.Size(123, 21);
            this.LBL_USER_ID.TabIndex = 892;
            this.LBL_USER_ID.Text = "USER ID";
            this.LBL_USER_ID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LBL_USER_ID.DoubleClick += new System.EventHandler(this.LBL_USER_ID_DoubleClick);
            // 
            // AcsControlstate
            // 
            this.AcsControlstate.BackColor = System.Drawing.Color.White;
            this.AcsControlstate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AcsControlstate.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AcsControlstate.ForeColor = System.Drawing.Color.Black;
            this.AcsControlstate.Location = new System.Drawing.Point(1, 64);
            this.AcsControlstate.Name = "AcsControlstate";
            this.AcsControlstate.Size = new System.Drawing.Size(124, 22);
            this.AcsControlstate.TabIndex = 896;
            this.AcsControlstate.Text = "OFFLINE";
            this.AcsControlstate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb2Sec
            // 
            this.lb2Sec.BackColor = System.Drawing.Color.White;
            this.lb2Sec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb2Sec.Location = new System.Drawing.Point(255, 260);
            this.lb2Sec.Name = "lb2Sec";
            this.lb2Sec.Size = new System.Drawing.Size(9, 9);
            this.lb2Sec.TabIndex = 897;
            this.lb2Sec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb5Sec
            // 
            this.lb5Sec.BackColor = System.Drawing.Color.White;
            this.lb5Sec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb5Sec.Location = new System.Drawing.Point(255, 268);
            this.lb5Sec.Name = "lb5Sec";
            this.lb5Sec.Size = new System.Drawing.Size(9, 9);
            this.lb5Sec.TabIndex = 898;
            this.lb5Sec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FRMSecsGem
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Silver;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(503, 316);
            this.ControlBox = false;
            this.Controls.Add(this.lb5Sec);
            this.Controls.Add(this.lb2Sec);
            this.Controls.Add(this.AcsControlstate);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.LBL_USER_NAME);
            this.Controls.Add(this.LBL_USER_ID);
            this.Controls.Add(this.BTN_CHANGE_USER_ID);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_lotend);
            this.Controls.Add(this.btn_Manual_loss);
            this.Controls.Add(this.lbl_ees_prc_state);
            this.Controls.Add(this.tabStarttime);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tabState);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tabRecipe);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tabModel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tabLotid);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.gbTerminalMsg);
            this.Controls.Add(this.btnOffline);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.labelControlstate);
            this.Controls.Add(this.labelConnectstate);
            this.Controls.Add(this.lPORT);
            this.Controls.Add(this.lIP);
            this.Controls.Add(this.m_gem);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRMSecsGem";
            this.Text = "FRMSecsGem";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FRMSecsGem_FormClosed);
            this.Load += new System.EventHandler(this.FRMSecsGem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.m_gem)).EndInit();
            this.gbTerminalMsg.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public AxEZGEMLib.AxEZGEM m_gem;
        internal System.Windows.Forms.Label labelControlstate;
        internal System.Windows.Forms.Label labelConnectstate;
        private System.Windows.Forms.Label lPORT;
        private System.Windows.Forms.Label lIP;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRemote;
        private System.Windows.Forms.Button btnOffline;
        private System.Windows.Forms.Button btnLocal;
        private System.Windows.Forms.GroupBox gbTerminalMsg;
        private System.Windows.Forms.Timer timer_Gemstart;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_RequestLotTrackIn;
        private System.Windows.Forms.Button btn_readlot;
        private System.Windows.Forms.TextBox tb_readlotid;
        private System.Windows.Forms.Button btn_offline_data;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tabLotid;
        private System.Windows.Forms.TextBox tabModel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tabState;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tabRecipe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tabStarttime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox lbxLog;
        internal System.Windows.Forms.Label lbl_ees_prc_state;
        private System.Windows.Forms.Button btn_Manual_loss;
        private System.Windows.Forms.Button btn_lotend;
        private System.Windows.Forms.Button btn_product_mode1;
        private System.Windows.Forms.Button btn_product_mode2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BTN_CHANGE_USER_ID;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label LBL_USER_NAME;
        internal System.Windows.Forms.Label LBL_USER_ID;
        internal System.Windows.Forms.Label lbLotStart;
        private System.Windows.Forms.Button btn_centeroffset_log;
        internal System.Windows.Forms.Label AcsControlstate;
        private System.Windows.Forms.Label lb2Sec;
        private System.Windows.Forms.Label lb5Sec;
    }
}