using LIB_.DEFINE;
using Object;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LIB_.SubFROMLib
{
    public partial class MTPosTeachingData : Form
    {
        Label lb    = null;
        public int numAxis = 0, numPos = 0;
        public double pos = 0, spd = 0, acl = 0, dcl = 0, dVelue = 0;
        public int movTime = 0, Delay = 0;
        public bool bFIRST = false;
        double dOffset = 0;
        double newvalue = 0;
        string sMassege = string.Empty;
        double dCMDPOS = 0;
        double dPitch = 0;

        public MTPosTeachingData(){
            InitializeComponent();
        }
        
        public void INI_(){
            lbMotorName.Text    = "[ MOTOR ] " + CM.Name[numAxis];
            lbPosName.Text      = " [POSITION ] " + CM.PosName[numAxis, numPos];

            pos                 = CM.DATA[numAxis, numPos].Pos;
            spd                 = CM.DATA[numAxis, numPos].Spd;
            acl                 = CM.DATA[numAxis, numPos].Acc;
            dcl                 = CM.DATA[numAxis, numPos].Dec;
            movTime             = CM.DATA[numAxis, numPos].MoveTime;
            Delay               = CM.DATA[numAxis, numPos].Delay;

            lbPosition.Text     = pos.ToString();
            lbSpeed.Text        = spd.ToString();
            lbAccel.Text        = Convert.ToString(acl);
            lbDeccel.Text       = Convert.ToString(dcl);
            lbTime.Text         = string.Format("{0:0}", movTime);
            lbDelay.Text        = string.Format("{0:0}", Delay);

            editMinus.Text      = string.Format("{0:0.000}", CM.TeachingLimit[numAxis, numPos].PosNLimit);
            editPlus.Text       = string.Format("{0:0.000}", CM.TeachingLimit[numAxis, numPos].PosPLimit);
            cbEnable.Checked    = CM.TeachingLimit[numAxis, numPos].Enable;

            if (!bFIRST){
                bFIRST = true;
                tmrMTPositionTeachingData.Enabled = true;
                Show();
            }
        }
        
        private void Apply_Click(object sender, EventArgs e){
            if (UTIL_.PrintMassage("Do you want to change the teaching range setting value ?" + ETC.NewLine + "티칭 범위 설정값을 변경 하시겠습니까 ?", false, false)) return;

            CM.TeachingLimit[numAxis, numPos].PosNLimit = double.Parse(editMinus.Text);
            CM.TeachingLimit[numAxis, numPos].PosPLimit = double.Parse(editPlus.Text);
            CM.TeachingLimit[numAxis, numPos].Enable = cbEnable.Checked;
            FileWR_.WriteTeachingLimit(numAxis, numPos);
        }

        private void RMove_Click(object sender, EventArgs e){
            dPitch = double.Parse(edit_RMove.Text);
            if (Math.Abs(dPitch) > 100){
                UTIL_.PrintMassage("NOT MORE THAN ± 100mm !" + ETC.CrLf + "거리 값이 너무 큽니다. (± 100mm 이상 설정 불가)", false, true);
                return;
            }
            if (LAB_.Busy(numAxis)) return;

            dCMDPOS     = LAB_.GetCMDPos(numAxis);
            dPitch      = dCMDPOS + dPitch;
            uint uRTM   = LAB_.StartMove(numAxis, dPitch, 50);
            if (uRTM != 0){
                LAB_.SStop(numAxis, "fMTPosTeachingData -> swRMove = FAIL !");
                UTIL_.PrintMassage("PITCH MOVING FAIL !" + ETC.NewLine + "정상 이동 하지 못하였습니다.", false, true);
            }
        }

        private void Info_Click(object sender, EventArgs e){
            //545, 220 -> 545, 157 // 545, 200 -> 545, 147
            if (Height == 157){
                if (DATA_.eLoginLevel < eLogLevel.ADMIN) return;
                Height = 200;
            }
            else Height = 147;
            Width = 545;
        }

        private void Close_Click(object sender, EventArgs e){
            bFIRST = false;
            tmrMTPositionTeachingData.Enabled = false;
            this.Hide();
        }

        private void MTPosTeachingData_Load(object sender, EventArgs e){
            //545, 220 -> 545, 157 // 545, 200 -> 545, 147
            Width = 545;
            Height = 147;
            bFIRST = false;
        }

        private void TimerMTPositionTeachingData_Tick(object sender, EventArgs e){
            Top = SUBFRM_.gMTPosTeching.Top + SUBFRM_.gMTPosTeching.Height;
            Left = SUBFRM_.gMTPosTeching.Left + 7;
            if (DATA_.eLoginLevel <= eLogLevel.ADMIN) panRange.Enabled = true;
            else panRange.Enabled = false;
        }

        private void Save_Click(object sender, EventArgs e){
            if (!UTIL_.PrintMassage("CHANGE SETTING MOTION DATA?" + ETC.NewLine + "모터 설정값을 변경 하시겠습니까 ?", false, false)) return;
            SAVE_MTDATA();
            //SetForegroundWindow(cDEF.fMain.Handle);
        }

        private void CurrentSet_Click(object sender, EventArgs e){
            if (!CM.STS[numAxis].bHomeComplete){
                UTIL_.PrintMassage("MOTOR IS NOT HOME" + ETC.NewLine + "원점 작업이 안되어 있습니다 !", false, false);
                return;
            }
            if (!UTIL_.PrintMassage("SAVE CURRENT POSITION ?" + ETC.NewLine + "현 위치로 티칭 하시겠습니까 ?", false, false)) return;
            pos = LAB_.GetActPos(numAxis);
            if ((pos > CM.TeachingLimit[numAxis, numPos].PosPLimit || pos < CM.TeachingLimit[numAxis, numPos].PosNLimit) && CM.TeachingLimit[numAxis, numPos].Enable){
                UTIL_.PrintMassage("Position setting is beyond the setting range." + ETC.NewLine + "설정범위를 초과한 티칭입니다.", true, true);
                return;
            }
            lbPosition.Text = pos.ToString();
            SAVE_MTDATA();
        }

        private void OffsetTeach_Click(object sender, EventArgs e){
            if (!UTIL_.PrintMassage("CHANGE SETTING POSITION ?" + ETC.NewLine + "현 위치값을 변경 하시겠습니까 ?", false, false)) return;
            dOffset = double.Parse(editOffset.Text);
            pos = CM.DATA[numAxis, numPos].Pos + dOffset;
            lbPosition.Text = pos.ToString();
            SAVE_MTDATA();
        }
        
        private void MT_Data_Click(object sender, EventArgs e){
            lb              = (Label)sender;
            lb.BackColor    = Color.YellowGreen;
            newvalue = 0;
            sMassege = string.Empty;
            try { 
                switch (lb.Name){
                    case "lbPosition":
                        newvalue    = UTIL_.OpenKeypad(CM.PosName[numAxis, numPos], CM.DATA[numAxis, numPos].Pos, true);
                        if ((newvalue > CM.TeachingLimit[numAxis, numPos].PosPLimit || newvalue < CM.TeachingLimit[numAxis, numPos].PosNLimit) && CM.TeachingLimit[numAxis, numPos].Enable){
                            UTIL_.PrintMassage("Position setting is beyond the setting range." + ETC.NewLine + "설정범위를 초과한 티칭입니다.", true, true);
                            return;
                        }
                        pos         = newvalue;
                        sMassege = pos.ToString();
                        break;
                    case "lbSpeed":
                        newvalue    = UTIL_.OpenKeypad(CM.PosName[numAxis, numPos], CM.DATA[numAxis, numPos].Spd, false);
                        spd         = newvalue;
                        sMassege = spd.ToString();
                        break;
                    case "lbAccel":
                        newvalue    = UTIL_.OpenKeypad(CM.PosName[numAxis, numPos], CM.DATA[numAxis, numPos].Acc, false);
                        acl         = newvalue;
                        sMassege = acl.ToString();
                        break;
                    case "lbDeccel":
                        newvalue    = UTIL_.OpenKeypad(CM.PosName[numAxis, numPos], CM.DATA[numAxis, numPos].Dec, false);
                        dcl         = newvalue;
                        sMassege = dcl.ToString();
                        break;
                    case "lbTime":
                        newvalue    = UTIL_.OpenKeypad(CM.PosName[numAxis, numPos], CM.DATA[numAxis, numPos].MoveTime, false);
                        movTime     = (int)newvalue;
                        sMassege = movTime.ToString();
                        break;
                    case "lbDelay":
                        newvalue    = UTIL_.OpenKeypad(CM.PosName[numAxis, numPos], CM.DATA[numAxis, numPos].Delay, false);
                        Delay       = (int)newvalue;
                        sMassege = Delay.ToString();
                        break;
                }
                lb.BackColor    = Color.White;
                lb.Text         = sMassege;
            }
            catch (Exception ex){
                MessageBox.Show("fMTPosTeachingData -> " + lb.Name + ETC.NewLine + ex.ToString());
                lb.BackColor = Color.White;
            }
        }

        void SAVE_MTDATA(){
            CM.OLD = CM.DATA[numAxis, numPos]; //변경 전 데이터
            CM.DATA[numAxis, numPos].Pos       = pos;
            CM.DATA[numAxis, numPos].Spd       = spd;
            CM.DATA[numAxis, numPos].Acc       = acl;
            CM.DATA[numAxis, numPos].Dec       = dcl;
            CM.DATA[numAxis, numPos].MoveTime  = movTime;
            CM.DATA[numAxis, numPos].Delay     = Delay;

            CM.SAVE = CM.DATA[numAxis, numPos];   // 변경 후 데이터
            FileWR_.WriteMTData(numAxis, numPos);
        }
    }
}