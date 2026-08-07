using LIB_.DEFINE;
using NDS_7200E.MODULE;
using Object;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace NDS_7200E.FORMS.SETUP
{
    public partial class FrmSensor : Form
    {
        private readonly Label[] Door;
        private readonly Label[] Leak;
        int Leak0_On = 0, Leak0_Off = 0, Leak1_On = 0, Leak1_Off = 0, Leak2_On = 0, Leak2_Off = 0, Leak3_On = 0, Leak3_Off = 0, Leak4_On = 0, Leak4_Off = 0, Leak5_On = 0, Leak5_Off = 0;
        int[] LeakOn;
        int[] LeakOff;

        public FrmSensor()
        {
            InitializeComponent();

            btnClose.Click += (sender, e) => CLOSE_();

            Door = new Label[] { DOOR_CLOSE_1, DOOR_CLOSE_2, DOOR_CLOSE_3, DOOR_CLOSE_4, DOOR_CLOSE_5, DOOR_CLOSE_6, DOOR_CLOSE_7,
                                DOOR_CLOSE_8, DOOR_CLOSE_9
            };
            Leak = new Label[] { X0110, X0111, X0112, X0113, X0114, X0115 };
            LeakOn = new int[] { Leak0_On, Leak1_On, Leak2_On, Leak3_On, Leak4_On, Leak5_On };
            LeakOff = new int[] { Leak0_Off, Leak1_Off, Leak2_Off, Leak3_Off, Leak4_Off, Leak5_Off };
        }

        public void INI()
        {
            tabControl1.SelectedTab = tabPage1;
            timer.Enabled = true;
            this.Show();
        }

        private void CLOSE_()
        {
            timer.Enabled = false;
            Hide();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = false;
            INVOKE();
            timer.Enabled = true;
        }
        void INVOKE()
        {
            lblAi1_0.Text = CAI.Measure[CAI.DIRVE_AIR].ToString("0.000");
            lblAi1_0.BackColor = CDI.Is[CDI.AI_DRIVE_AIR] ? Color.LightGray : Color.Red;
            lblAi1_1.Text = CAI.Measure[CAI.BLOW_AIR1].ToString("0.000");
            lblAi1_1.BackColor = CDI.Is[CDI.AI_BLOW_AIR1] ? Color.LightGray : Color.Red;
            lblAi1_2.Text = CAI.Measure[CAI.BLOW_AIR2].ToString("0.000");
            lblAi1_2.BackColor = CDI.Is[CDI.AI_BLOW_AIR2] ? Color.LightGray : Color.Red;
            lblAi1_3.Text = CAI.Measure[CAI.SPINDLE_AIR].ToString("0.000");
            lblAi1_3.BackColor = CDI.Is[CDI.AI_SPINDLE_AIR] ? Color.LightGray : Color.Red;

            lblAi1_4.Text = CAI.Measure[CAI.PICKER_FLOW].ToString("0.000");
            lblAi1_4.BackColor = CDI.Is[CDI.AI_PICKER_FLOW] ? Color.LightGray : Color.Red;
            lblAi1_5.Text = CAI.Measure[CAI.BLOW_AIR1_FLOW].ToString("0.000");
            lblAi1_5.BackColor = CDI.Is[CDI.AI_BLOW_AIR1_FLOW] ? Color.LightGray : Color.Red;
            lblAi1_6.Text = CAI.Measure[CAI.BLOW_AIR2_FLOW].ToString("0.000");
            lblAi1_6.BackColor = CDI.Is[CDI.AI_BLOW_AIR2_FLOW] ? Color.LightGray : Color.Red;
            lblAi1_7.Text = CAI.Measure[CAI.PICKER_AIR].ToString("0.000");
            lblAi1_7.BackColor = CDI.Is[CDI.AI_PICKER_AIR] ? Color.LightGray : Color.Red;

            lblAi2_0.Text = CAI.Measure[CAI.STAGE1_WORK_VAC].ToString("0.000");
            lblAi2_0.BackColor = CDI.Is[CDI.AI_STAGE1_WORK_VAC] ? Color.LightGray : Color.Red;
            lblAi2_2.Text = CAI.Measure[CAI.STAGE2_WORK_VAC].ToString("0.000");
            lblAi2_2.BackColor = CDI.Is[CDI.AI_STAGE2_WORK_VAC] ? Color.LightGray : Color.Red;
            lblAi2_4.Text = CAI.Measure[CAI.SPINDLE_WORK_VAC].ToString("0.000");
            lblAi2_4.BackColor = CDI.Is[CDI.AI_SPINDLE_WORK_VAC] ? Color.LightGray : Color.Red;
            lblAi2_5.Text = CAI.Measure[CAI.DRIVE_AIR_FLOW].ToString("0.000");
            lblAi2_5.BackColor = CDI.Is[CDI.AI_DRIVE_AIR_FLOW] ? Color.LightGray : Color.Red;
            lblAi2_6.Text = CAI.Value[CAI.SPINDLE1_WATER].ToString();
            lblAi2_6.BackColor = CDI.Is[CDI.AI_SPINDLE1_WATER_FLOW] ? Color.LightGray : Color.Red;
            lblAi2_7.Text = CAI.Value[CAI.SPINDLE2_WATER].ToString();
            lblAi2_7.BackColor = CDI.Is[CDI.AI_SPINDLE2_WATER_FLOW] ? Color.LightGray : Color.Red;

            lblAi3_0.Text = CAI.Value[CAI.SP1_NCS].ToString();
            lblAi3_1.Text = CAI.Value[CAI.SP2_NCS].ToString();
            lblAi3_3.Text = CAI.Conv[CAI.ChkMATERIAL_2EA].ToString() + "/" + CAI.Value[CAI.ChkMATERIAL_2EA].ToString();

            lblAi4_0.Text = CAI.Measure[CAI.LD_PKR_VAC].ToString();
            lblAi4_0.BackColor = CDI.Is[CDI.AI_LD_PK_VAC] ? Color.Lime : Color.LightGray;

            lblWater_0.Text = CWT.Water[CWT.SP1_WATER_CURTAIN].ToString(); //CURTAIN WATER #1
            lblWater_0.BackColor = CWT.Is[CWT.SP1_WATER_CURTAIN] ? Color.LightGray : Color.Red;
            lbWater_0.BackColor = CDI.Is[CWT.Input[CWT.SP1_WATER_CURTAIN]] ? Color.Lime : Color.DarkGreen;

            lblWater_1.Text = CWT.Water[CWT.SP1_NCS_WATER].ToString(); //NCS WATER #1
            lblWater_1.BackColor = CWT.Is[CWT.SP1_NCS_WATER] ? Color.LightGray : Color.Red;
            lbWater_1.BackColor = CDI.Is[CWT.Input[CWT.SP1_NCS_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_3.Text = CWT.Water[CWT.SP1_DICING_NOZZLE_WATER].ToString(); //DICING WATER #1
            lblWater_3.BackColor = CWT.Is[CWT.SP1_DICING_NOZZLE_WATER] ? Color.LightGray : Color.Red;
            lbWater_3.BackColor = CDI.Is[CWT.Input[CWT.SP1_DICING_NOZZLE_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_4.Text = CWT.Water[CWT.SP1_BLADE_CLEAN_WATER].ToString(); //BLADE CLAEN WATER #1
            lblWater_4.BackColor = CWT.Is[CWT.SP1_BLADE_CLEAN_WATER] ? Color.LightGray : Color.Red;
            lbWater_4.BackColor = CDI.Is[CWT.Input[CWT.SP1_BLADE_CLEAN_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_5.Text = CWT.Water[CWT.SP1_COOLING_WATER].ToString(); //COOL WATER #1
            lblWater_5.BackColor = CWT.Is[CWT.SP1_COOLING_WATER] ? Color.LightGray : Color.Red;
            lbWater_5.BackColor = CDI.Is[CWT.Input[CWT.SP1_COOLING_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_6.Text = CWT.Water[CWT.SP2_WATER_CURTAIN].ToString(); //CURTAIN WATER #2
            lblWater_6.BackColor = CWT.Is[CWT.SP2_WATER_CURTAIN] ? Color.LightGray : Color.Red;
            lbWater_6.BackColor = CDI.Is[CWT.Input[CWT.SP2_WATER_CURTAIN]] ? Color.Lime : Color.DarkGreen;

            lblWater_7.Text = CWT.Water[CWT.SP2_NCS_WATER].ToString(); //NCS WATER #2
            lblWater_7.BackColor = CWT.Is[CWT.SP2_NCS_WATER] ? Color.LightGray : Color.Red;
            lbWater_7.BackColor = CDI.Is[CWT.Input[CWT.SP2_NCS_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_9.Text = CWT.Water[CWT.SP2_DICING_NOZZLE_WATER].ToString(); //DICING WATER #2
            lblWater_9.BackColor = CWT.Is[CWT.SP2_DICING_NOZZLE_WATER] ? Color.LightGray : Color.Red;
            lbWater_9.BackColor = CDI.Is[CWT.Input[CWT.SP2_DICING_NOZZLE_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_10.Text = CWT.Water[CWT.SP2_BLADE_CLEAN_WATER].ToString(); //BLADE CLAEN WATER #2
            lblWater_10.BackColor = CWT.Is[CWT.SP2_BLADE_CLEAN_WATER] ? Color.LightGray : Color.Red;
            lbWater_10.BackColor = CDI.Is[CWT.Input[CWT.SP2_BLADE_CLEAN_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_11.Text = CWT.Water[CWT.SP2_COOLING_WATER].ToString(); //COOL WATER #2
            lblWater_11.BackColor = CWT.Is[CWT.SP2_COOLING_WATER] ? Color.LightGray : Color.Red;
            lbWater_11.BackColor = CDI.Is[CWT.Input[CWT.SP2_COOLING_WATER]] ? Color.Lime : Color.DarkGreen;

            lblWater_12.Text = CWT.Water[CWT.NOZZLE_WATER].ToString(); //NOZZLE WATER
            lblWater_12.BackColor = CWT.Is[CWT.NOZZLE_WATER] ? Color.LightGray : Color.Red;
            lbWater_12.BackColor = CDI.Is[CWT.Input[CWT.NOZZLE_WATER]] ? Color.Lime : Color.DarkGreen;

            lbSpindleRpm1.Text = Math.Ceiling(Iverter.mConvActRPM[(int)eSpindle.Sp1]) + "/" + BLADE_.Sts[(int)eSpindle.Sp1].RefSpd;
            lbSpindleRpm2.Text = Math.Ceiling(Iverter.mConvActRPM[(int)eSpindle.Sp2]) + "/" + BLADE_.Sts[(int)eSpindle.Sp2].RefSpd;
            lbSpindleCurrent1.Text = BLADE_.Sts[(int)eSpindle.Sp1].ActCur.ToString();
            lbSpindleCurrent2.Text = BLADE_.Sts[(int)eSpindle.Sp2].ActCur.ToString();

            lblRatio_0.Text = CM.STS[CM.TableX1].CurrentRatio.ToString();
            lblRatio_1.Text = CM.STS[CM.TableX2].CurrentRatio.ToString();
            lblRatio_2.Text = CM.STS[CM.SpindleY1].CurrentRatio.ToString();
            lblRatio_3.Text = CM.STS[CM.SpindleY2].CurrentRatio.ToString();
            lblRatio_4.Text = CM.STS[CM.SpindleZ1].CurrentRatio.ToString();
            lblRatio_5.Text = CM.STS[CM.SpindleZ2].CurrentRatio.ToString();

            x200.BackColor = CDI.Is[CDI.FRAME_DOOR_CLOSE_1] ? Color.Lime : Color.White;
            x201.BackColor = CDI.Is[CDI.FRAME_DOOR_CLOSE_2] ? Color.Lime : Color.White;
            x202.BackColor = CDI.Is[CDI.FRAME_DOOR_CLOSE_3] ? Color.Lime : Color.White;
            x203.BackColor = CDI.Is[CDI.FRAME_DOOR_CLOSE_4] ? Color.Lime : Color.White;
            x204.BackColor = CDI.Is[CDI.FRAME_DOOR_CLOSE_5] ? Color.Lime : Color.White;
            x205.BackColor = CDI.Is[CDI.FRAME_DOOR_CLOSE_6] ? Color.Lime : Color.White;
            x206.BackColor = CDI.Is[CDI.FRAME_DOOR_CLOSE_7] ? Color.Lime : Color.White;
            o10C.BackColor = CDO.Is[CDO.FRAM_FRONT_DOOR_LOCK] ? Color.Red : Color.White;
            o10D.BackColor = CDO.Is[CDO.FRAME_DOOR_LOCK] ? Color.Red : Color.White;

            x110.BackColor = CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR_SIDE] ? Color.Lime : Color.White;
            x111.BackColor = CDI.Is[CDI.LEAK_SENSOR_STAGE_WATER_TABLE] ? Color.Lime : Color.White;
            x112.BackColor = CDI.Is[CDI.LEAK_SENSOR_X1_UNDER] ? Color.Lime : Color.White;
            x113.BackColor = CDI.Is[CDI.LEAK_SENSOR_STAGE_REAR] ? Color.Lime : Color.White;
            x114.BackColor = CDI.Is[CDI.LEAK_SENSOR_X2_UNDER] ? Color.Lime : Color.White;
            x115.BackColor = CDI.Is[CDI.LEAK_SENSOR_SPINNER_TABLE] ? Color.Lime : Color.White;

            o205.BackColor = CDO.Is[CDO.SPINDLE1_WATER_JET_WATER] ? Color.Red : Color.White;
            o306.BackColor = CDO.Is[CDO.SPINDLE1_WHEEL_COVER_WATER] ? Color.Red : Color.White;
            o30E.BackColor = CDO.Is[CDO.SPINDLE1_BLADE_CLEAN_WATER] ? Color.Red : Color.White;
            o30D.BackColor = CDO.Is[CDO.SPINDLE1_DICING_NOZZLE_WATER] ? Color.Red : Color.White;
            o304.BackColor = CDO.Is[CDO.STAGE1_AIR_CURTAIN] ? Color.Red : Color.White;
            o30B.BackColor = CDO.Is[CDO.SPINDLE1_WATER_JET_AIR] ? Color.Red : Color.White;
            o501.BackColor = CDO.Is[CDO.CAM1_SHUTTER_OPEN] ? Color.Red : Color.White;
            o500.BackColor = CDO.Is[CDO.CAM1_SHUTTER_CLOSE] ? Color.Red : Color.White;
            o502.BackColor = CDO.Is[CDO.CAM1_VISION_BLOW] ? Color.Red : Color.White;

            o207.BackColor = CDO.Is[CDO.SPINDLE2_WATER_JET_WATER] ? Color.Red : Color.White;
            o406.BackColor = CDO.Is[CDO.SPINDLE2_WHEEL_COVER_WATER] ? Color.Red : Color.White;
            o40E.BackColor = CDO.Is[CDO.SPINDLE2_BLADE_CLEAN_WATER] ? Color.Red : Color.White;
            o40D.BackColor = CDO.Is[CDO.SPINDLE2_DICING_NOZZLE_WATER] ? Color.Red : Color.White;
            o404.BackColor = CDO.Is[CDO.STAGE2_AIR_CURTAIN] ? Color.Red : Color.White;
            o40B.BackColor = CDO.Is[CDO.SPINDLE2_WATER_JET_AIR] ? Color.Red : Color.White;
            o503.BackColor = CDO.Is[CDO.CAM2_SHUTTER_OPEN] ? Color.Red : Color.White;
            o504.BackColor = CDO.Is[CDO.CAM2_SHUTTER_CLOSE] ? Color.Red : Color.White;
            o505.BackColor = CDO.Is[CDO.CAM2_VISION_BLOW] ? Color.Red : Color.White;

            LBL_SAMPLE_INSPECTION.Text = CInt.Is[CInt.SampleInspectionCnt].ToString("0000") + " / " + CMD.Is[CMD.SampleInspectionCnt].ToString("0000");
            LBL_DRESSING_COUNT.Text = CInt.Is[CInt.DressingCurCnt].ToString() + "/" + CInt.Is[CInt.DressingTotalCnt].ToString() + ETC.NewLine + "SPD = " + CDbl.Is[CDbl.DressingSpd].ToString();

            x302.BackColor = CDI.Is[CDI.SPINDLE1_WHEEL_COVER_OPEN] ? Color.Lime : Color.White;
            x303.BackColor = CDI.Is[CDI.SPINDLE1_WHEEL_COVER_CLOSE] ? Color.Lime : Color.White;
            o302.BackColor = CDO.Is[CDO.SPINDLE1_WHEEL_COVER_OPEN] ? Color.Red : Color.White;
            o303.BackColor = CDO.Is[CDO.SPINDLE1_WHEEL_COVER_CLOSE] ? Color.Red : Color.White;
            x300.BackColor = CDI.Is[CDI.SPINDLE1_NCS_COVER_OPEN] ? Color.Lime : Color.White;
            x301.BackColor = CDI.Is[CDI.SPINDLE1_NCS_COVER_CLOSE] ? Color.Lime : Color.White;
            o300.BackColor = CDO.Is[CDO.SPINDLE1_NCS_COVER_OPEN] ? Color.Red : Color.White;
            o301.BackColor = CDO.Is[CDO.SPINDLE1_NCS_COVER_CLOSE] ? Color.Red : Color.White;

            x402.BackColor = CDI.Is[CDI.SPINDLE2_WHEEL_COVER_OPEN] ? Color.Lime : Color.White;
            x403.BackColor = CDI.Is[CDI.SPINDLE2_WHEEL_COVER_CLOSE] ? Color.Lime : Color.White;
            o402.BackColor = CDO.Is[CDO.SPINDLE2_WHEEL_COVER_OPEN] ? Color.Red : Color.White;
            o403.BackColor = CDO.Is[CDO.SPINDLE2_WHEEL_COVER_CLOSE] ? Color.Red : Color.White;
            x400.BackColor = CDI.Is[CDI.SPINDLE2_NCS_COVER_OPEN] ? Color.Lime : Color.White;
            x401.BackColor = CDI.Is[CDI.SPINDLE2_NCS_COVER_CLOSE] ? Color.Lime : Color.White;
            o400.BackColor = CDO.Is[CDO.SPINDLE2_NCS_COVER_OPEN] ? Color.Red : Color.White;
            o401.BackColor = CDO.Is[CDO.SPINDLE2_NCS_COVER_CLOSE] ? Color.Red : Color.White;

            LBL_LASER_VOLT.Text = CAI.Volt[CAI.LASER_SENSOR].ToString();
            LBL_LASER_SENSOR_VOLT_OFFSET.Text = CMC.Is[CMC.LaserSensorOffsetVolt].ToString();
            LBL_STAGE1_THICKNESS.Text = CDbl.Is[CDbl.CurLaserDistanceSt1].ToString();
            LBL_STAGE2_THICKNESS.Text = CDbl.Is[CDbl.CurLaserDistanceSt2].ToString();

            LB_ST1_SP1_CENTER_Y.Text = CDbl.Is[CDbl.St1Sp1CenterY].ToString();
            LB_ST1_SP2_CENTER_Y.Text = CDbl.Is[CDbl.St1Sp2CenterY].ToString();
            LB_ST1_MAP_CENTER_Y.Text = CDbl.Is[CDbl.St1MappingCenterY].ToString();

            LB_ST2_SP1_CENTER_Y.Text = CDbl.Is[CDbl.St2Sp1CenterY].ToString();
            LB_ST2_SP2_CENTER_Y.Text = CDbl.Is[CDbl.St2Sp2CenterY].ToString();
            LB_ST2_MAP_CENTER_Y.Text = CDbl.Is[CDbl.St2MappingCenterY].ToString();

            LB_ST1_MAP_OFFSET_Y1.Text = CDbl.Is[CDbl.St1MappingCamOffsetY1].ToString();
            LB_ST1_MAP_OFFSET_Y2.Text = CDbl.Is[CDbl.St1MappingCamOffsetY2].ToString();
            LB_ST2_MAP_OFFSET_Y1.Text = CDbl.Is[CDbl.St2MappingCamOffsetY1].ToString();
            LB_ST2_MAP_OFFSET_Y2.Text = CDbl.Is[CDbl.St2MappingCamOffsetY2].ToString();

            LB_ST1_SP1_BLADE_Y.Text = CDbl.Is[CDbl.St1Sp1CamBladeOffsetY].ToString();
            LB_ST1_SP2_BLADE_Y.Text = CDbl.Is[CDbl.St1Sp2CamBladeOffsetY].ToString();
            LB_ST2_SP1_BLADE_Y.Text = CDbl.Is[CDbl.St2Sp1CamBladeOffsetY].ToString();
            LB_ST2_SP2_BLADE_Y.Text = CDbl.Is[CDbl.St2Sp2CamBladeOffsetY].ToString();

            if (DATA_.InfoTempAndPowerMetter == (int)eUSE.Use)
            {
                LBL_TEMP.Enabled = true;
                LBL_POWER.Enabled = true;

                LBL_TEMP.Text = ComElectronic.Temperature.ToString() + ETC.NewLine + ComElectronic.Humidity.ToString();
                if (DATA_.InfoPowerMeter == (int)eUSE.Use)
                {
                    LBL_POWER.Text = PowerMeter.Volt.ToString() + "/" + PowerMeter.Current.ToString() + "/" + PowerMeter.Power.ToString() + "/" + PowerMeter.Wh.ToString();
                }
                else
                {
                    LBL_POWER.Text = ComEOCR.PhaseCurrentR.ToString() + "/" + ComEOCR.PhaseCurrentS.ToString() + "/" + ComEOCR.PhaseCurrentT.ToString();
                }
                LB_TEMP.BackColor = CBit.Is[CBit.TempRs232] ? Color.Red : Color.DarkRed;
                LB_POWER.BackColor = CBit.Is[CBit.PowerRs232] ? Color.Red : Color.DarkRed;
            }
            else
            {
                LBL_TEMP.Enabled = false;
                LBL_POWER.Enabled = false;

                LBL_TEMP.Text = "NOT USE";
                LBL_POWER.Text = "NOT USE";
                LB_TEMP.BackColor = Color.DarkRed;
                LB_POWER.BackColor = Color.DarkRed;
            }

            for (int n = 0; n < Door.Length; n++)
            {
                Door[n].BackColor = CDI.Is[CDI.DoorScreen[n]] ? Color.Lime : Color.White;
            }
            Blink();
        }
        void Blink()
        {
            for (int n = 0; n < CDI.Leak.Length; n++)
            {
                if (CDI.Is[CDI.Leak[n]])
                {
                    if (LeakOff[n] > 2)
                    {
                        if (LeakOn[n] > 2)
                        {
                            LeakOn[n] = 0;
                            LeakOff[n] = 0;
                        }
                        else
                        {
                            Leak[n].Visible = true;
                            LeakOn[n]++;
                        }
                    }
                    else
                    {
                        Leak[n].Visible = false;
                        LeakOff[n]++;
                    }
                }
                else Leak[n].Visible = false;
            }
        }

        private void FrmSensor_Load(object sender, EventArgs e)
        {
            x200.Text = CDI.Name[CDI.FRAME_DOOR_CLOSE_1];
            x201.Text = CDI.Name[CDI.FRAME_DOOR_CLOSE_2];
            x202.Text = CDI.Name[CDI.FRAME_DOOR_CLOSE_3];
            x203.Text = CDI.Name[CDI.FRAME_DOOR_CLOSE_4];
            x204.Text = CDI.Name[CDI.FRAME_DOOR_CLOSE_5];
            x205.Text = CDI.Name[CDI.FRAME_DOOR_CLOSE_6];
            x206.Text = CDI.Name[CDI.FRAME_DOOR_CLOSE_7];
            o10C.Text = CDO.Name[CDO.FRAM_FRONT_DOOR_LOCK];
            o10D.Text = CDO.Name[CDO.FRAME_DOOR_LOCK];

            x110.Text = CDI.Name[CDI.LEAK_SENSOR_STAGE_REAR_SIDE];
            x111.Text = CDI.Name[CDI.LEAK_SENSOR_STAGE_WATER_TABLE];
            x112.Text = CDI.Name[CDI.LEAK_SENSOR_X1_UNDER];
            x113.Text = CDI.Name[CDI.LEAK_SENSOR_STAGE_REAR];
            x114.Text = CDI.Name[CDI.LEAK_SENSOR_X2_UNDER];
            x115.Text = CDI.Name[CDI.LEAK_SENSOR_SPINNER_TABLE];

            o205.Text = CDO.Name[CDO.SPINDLE1_WATER_JET_WATER];
            o306.Text = CDO.Name[CDO.SPINDLE1_WHEEL_COVER_WATER];
            o30E.Text = CDO.Name[CDO.SPINDLE1_BLADE_CLEAN_WATER];
            o30D.Text = CDO.Name[CDO.SPINDLE1_DICING_NOZZLE_WATER];
            o304.Text = CDO.Name[CDO.STAGE1_AIR_CURTAIN];
            o30B.Text = CDO.Name[CDO.SPINDLE1_WATER_JET_AIR];
            o501.Text = CDO.Name[CDO.CAM1_SHUTTER_OPEN];
            o500.Text = CDO.Name[CDO.CAM1_SHUTTER_CLOSE];
            o502.Text = CDO.Name[CDO.CAM1_VISION_BLOW];

            o207.Text = CDO.Name[CDO.SPINDLE2_WATER_JET_WATER];
            o406.Text = CDO.Name[CDO.SPINDLE2_WHEEL_COVER_WATER];
            o40E.Text = CDO.Name[CDO.SPINDLE2_BLADE_CLEAN_WATER];
            o40D.Text = CDO.Name[CDO.SPINDLE2_DICING_NOZZLE_WATER];
            o404.Text = CDO.Name[CDO.STAGE2_AIR_CURTAIN];
            o40B.Text = CDO.Name[CDO.SPINDLE2_WATER_JET_AIR];
            o503.Text = CDO.Name[CDO.CAM2_SHUTTER_OPEN];
            o504.Text = CDO.Name[CDO.CAM2_SHUTTER_CLOSE];
            o505.Text = CDO.Name[CDO.CAM2_VISION_BLOW];

            x302.Text = CDI.Name[CDI.SPINDLE1_WHEEL_COVER_OPEN];
            x303.Text = CDI.Name[CDI.SPINDLE1_WHEEL_COVER_CLOSE];
            o302.Text = CDO.Name[CDO.SPINDLE1_WHEEL_COVER_OPEN];
            o303.Text = CDO.Name[CDO.SPINDLE1_WHEEL_COVER_CLOSE];
            x300.Text = CDI.Name[CDI.SPINDLE1_NCS_COVER_OPEN];
            x301.Text = CDI.Name[CDI.SPINDLE1_NCS_COVER_CLOSE];
            o300.Text = CDO.Name[CDO.SPINDLE1_NCS_COVER_OPEN];
            o301.Text = CDO.Name[CDO.SPINDLE1_NCS_COVER_CLOSE];

            x402.Text = CDI.Name[CDI.SPINDLE2_WHEEL_COVER_OPEN];
            x403.Text = CDI.Name[CDI.SPINDLE2_WHEEL_COVER_CLOSE];
            o402.Text = CDO.Name[CDO.SPINDLE2_WHEEL_COVER_OPEN];
            o403.Text = CDO.Name[CDO.SPINDLE2_WHEEL_COVER_CLOSE];
            x400.Text = CDI.Name[CDI.SPINDLE2_NCS_COVER_OPEN];
            x401.Text = CDI.Name[CDI.SPINDLE2_NCS_COVER_CLOSE];
            o400.Text = CDO.Name[CDO.SPINDLE2_NCS_COVER_OPEN];
            o401.Text = CDO.Name[CDO.SPINDLE2_NCS_COVER_CLOSE];
        }
    }
}