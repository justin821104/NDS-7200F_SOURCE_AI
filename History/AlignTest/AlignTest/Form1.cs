using System;
using System.Windows.Forms;

namespace AlignTest
{
    public partial class Form1 : Form
    {
        dxy dxyPkgSize;
        double dPkgTeachY;
        dxy dxyTeachEdge1;
        dxy dxyTeachEdge2;
        dxy dxyTeachMotor1;
        dxy dxyTeachMotor2;
        double dTeachDistY;
        double dTeachAngle;
        dxy dxyPkgTeachCenterZeroDeg;
        dxy dxyPkgTeachCenterRotateDeg;

        dxy dxyNewEdge1;
        dxy dxyNewEdge2;
        dxy dxyNewMotor1;
        dxy dxyNewMotor2;
        double dNewDistY;
        double dNewAngle;
        dxy dxyPkgNewCenterZeroDeg;
        dxy dxyPkgNewCenterRotateDeg;

        dxy dxyFinalAlign;
        double dFinalAngle;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnTeachPkgCalc_Click(object sender, EventArgs e)
        {
            dxyPkgSize = new dxy(Convert.ToDouble(txtPkgSizeX.Text), Convert.ToDouble(txtPkgSizeY.Text));
            dPkgTeachY = Convert.ToDouble(txtPkgTeachY.Text);

            dxyTeachEdge1 = new dxy(Convert.ToDouble(txtTeachFindEdgeX1.Text), Convert.ToDouble(txtTeachFindEdgeY1.Text));
            dxyTeachEdge2 = new dxy(Convert.ToDouble(txtTeachFindEdgeX2.Text), Convert.ToDouble(txtTeachFindEdgeY2.Text));

            //티칭 시 찾은 Edge Offset에 모터좌표계를 대입한다. X는 모터가 없으니 화면중심을 0 으로 한다.  
            dxyTeachMotor1.x = 0 + dxyTeachEdge1.x;
            dxyTeachMotor1.y = dPkgTeachY - (dxyPkgSize.y / 2) + dxyTeachEdge1.y;
            txtAlignPos1.Text = dxyTeachMotor1.y.ToString("F3");
            
            dxyTeachMotor2.x = 0 + dxyTeachEdge2.x;
            dxyTeachMotor2.y = dPkgTeachY + (dxyPkgSize.y / 2) + dxyTeachEdge2.y;
            txtAlignPos2.Text = dxyTeachMotor2.y.ToString("F3");

            //거리계산
            dTeachDistY = GetDistance(dxyTeachMotor1, dxyTeachMotor2);
            //시계방향이 + 각도기준
            dTeachAngle = GetAngle(dxyTeachMotor1, dxyTeachMotor2);

            //티칭Edge 1번 모터좌표를 기준으로 자재의 중심 계산, 먼저 회전 안된 중심위치       
            dxyPkgTeachCenterZeroDeg.x = dxyTeachMotor1.x + (dxyPkgSize.x / 2); //X방향은 카메라로 볼수 없으므로 설정한 자재사이즈 이용
            dxyPkgTeachCenterZeroDeg.y = dxyTeachMotor1.y + (dTeachDistY / 2); // 카메라로 측정한  Y 방향 길이로 적용

            //각도를 적용하여 0도기준의 중심이 회전 후 변화된 위치를 계산
            //* 이 중심이 새로운자재 투입 시 Reference가 되는 중요한 값!!        
            dxyPkgTeachCenterRotateDeg = GetRotateTranslateXy(dxyTeachMotor1, dxyPkgTeachCenterZeroDeg, dxyTeachMotor1, dTeachAngle);

            txtTeachPkgCenX.Text = dxyPkgTeachCenterRotateDeg.x.ToString("F3");
            txtTeachPkgCenY.Text = dxyPkgTeachCenterRotateDeg.y.ToString("F3");
            txtTeachPkgAngle.Text = dTeachAngle.ToString("F3");
        } // 티칭정보 적용!...


        private void btnNewPkgCalc_Click(object sender, EventArgs e)
        {
            dxyNewEdge1 = new dxy(Convert.ToDouble(txtNewFindEdgeX1.Text), Convert.ToDouble(txtNewFindEdgeY1.Text));
            dxyNewEdge2 = new dxy(Convert.ToDouble(txtNewFindEdgeX2.Text), Convert.ToDouble(txtNewFindEdgeY2.Text));

            //티칭 시 찾은 Edge Offset에 모터좌표계를 대입한다. X는 모터가 없으니 화면중심을 0 으로 한다.  
            dxyNewMotor1.x = 0 + dxyNewEdge1.x;
            dxyNewMotor1.y = dPkgTeachY - (dxyPkgSize.y / 2) + dxyNewEdge1.y;

            dxyNewMotor2.x = 0 + dxyNewEdge2.x;
            dxyNewMotor2.y = dPkgTeachY + (dxyPkgSize.y / 2) + dxyNewEdge2.y;

            //거리계산
            dNewDistY = GetDistance(dxyNewMotor1, dxyNewMotor2);
            //시계방향이 + 각도기준
            dNewAngle = GetAngle(dxyNewMotor1, dxyNewMotor2);

            //새로운자재 Edge 1번 모터좌표를 기준으로 자재의 중심 계산, 먼저 회전 안된 중심위치       
            dxyPkgNewCenterZeroDeg.x = dxyNewMotor1.x + (dxyPkgSize.x / 2); //X방향은 카메라로 볼수 없으므로 설정한 자재사이즈 이용
            dxyPkgNewCenterZeroDeg.y = dxyNewMotor1.y + (dNewDistY / 2); // 카메라로 측정한  Y 방향 길이로 적용

            //각도를 적용하여 0도기준의 중심이 회전 후 변화된 위치를 계산            
            dxyPkgNewCenterRotateDeg = GetRotateTranslateXy(dxyNewMotor1, dxyPkgNewCenterZeroDeg, dxyNewMotor1, dNewAngle);
            txtNewPkgCenX.Text = dxyPkgNewCenterRotateDeg.x.ToString("F3");
            txtNewPkgCenY.Text = dxyPkgNewCenterRotateDeg.y.ToString("F3");
            txtNewPkgAngle.Text = dNewAngle.ToString("F3");

            dFinalAngle = dTeachAngle - dNewAngle;
            dxyFinalAlign = GetRotateTranslateXy(dxyPkgTeachCenterRotateDeg, dxyPkgTeachCenterRotateDeg, dxyPkgNewCenterRotateDeg, dFinalAngle);

            dxy dxyOffset;
            dxyOffset.x = dxyPkgTeachCenterRotateDeg.x - dxyPkgNewCenterRotateDeg.x;
            dxyOffset.y = dxyPkgTeachCenterRotateDeg.y - dxyPkgNewCenterRotateDeg.y;

            txtFinalX.Text = dxyOffset.x.ToString("F3");
            txtFinalY.Text = dxyOffset.y.ToString("F3");
            txtFinalT.Text = dFinalAngle.ToString("F3");

            // 비교 hk.park
            OldOffset();
        } // 새로운 자재 offset 계산

        //각도계산
        public static double GetAngle(dxy dxyStart, dxy dxyEnd)
        {
            double dLenX = Math.Abs(dxyEnd.x - dxyStart.x);
            double dLenY = Math.Abs(dxyEnd.y - dxyStart.y);

            double dY = 0;
            double dX = 0;
            double dA = 0;

            if (dLenX > dLenY) {
                //X가 장변
                if (dxyStart.x < dxyEnd.x) {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyEnd.x - dxyStart.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                }
                else {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyStart.x - dxyEnd.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                    dA *= -1;
                }
            }
            else if (dLenX < dLenY) {
                //Y가 장변
                if (dxyStart.y < dxyEnd.y) {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyEnd.x - dxyStart.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                    dA = dA - 90;
                }
                else {
                    dY = dxyEnd.y - dxyStart.y;
                    dX = dxyEnd.x - dxyStart.x;
                    dA = Math.Atan2(dY, dX) * (180 / Math.PI);
                    dA = -90 - dA;
                    dA *= -1;
                }
            } 
            return dA;
        }

        //거리계산
        public static double GetDistance(dxy ptStart, dxy ptEnd)
        {
            double dDist = 0.0;

            dDist = Math.Sqrt(
                                ((ptEnd.x - ptStart.x) * (ptEnd.x - ptStart.x)) +
                                ((ptEnd.y - ptStart.y) * (ptEnd.y - ptStart.y))
                             );

            return dDist;
        }

        /// <summary>
        /// 티칭된 유닛의 중심과 Target을 입력받고, 새로운 자재의 중심을 입력받아 새로운 자재의 Target 위치를 구한다.
        /// 중심위치(Pivot)를 구하여 계산해야한다.
        /// </summary>
        /// <param name="dxyTeachCenter"></param>
        /// <param name="dxyTeachTarget"></param>
        /// <param name="dxyNewCenter"></param>
        /// <param name="deg"></param>
        /// <returns></returns>
        public static dxy GetRotateTranslateXy(dxy dxyTeachCenter, dxy dxyTeachTarget, dxy dxyNewCenter, double deg)
        {
            // 기존 자재 중심
            double oldCenterX = dxyTeachCenter.x;
            double oldCenterY = dxyTeachCenter.y;

            // 기존 유닛 위치
            double unitX = dxyTeachTarget.x;
            double unitY = dxyTeachTarget.y;

            // 새로운 자재 중심
            double newCenterX = dxyNewCenter.x;
            double newCenterY = dxyNewCenter.y;

            // 회전 각도 (도 -> 라디안)
            double angleDeg = deg;
            double angleRad = angleDeg * Math.PI / 180.0;

            // 기존 유닛의 상대 좌표 (자재 기준)
            double relativeX = unitX - oldCenterX;
            double relativeY = unitY - oldCenterY;

            // 회전 적용 (시계 방향 = 음수)
            double rotatedX = relativeX * Math.Cos(angleRad) - relativeY * Math.Sin(angleRad);
            double rotatedY = relativeX * Math.Sin(angleRad) + relativeY * Math.Cos(angleRad);

            // 새 자재 중심 기준 유닛 위치
            double newUnitX = newCenterX + rotatedX;
            double newUnitY = newCenterY + rotatedY;

            return new dxy(newUnitX, newUnitY);
        }
    
        // 기준에 적용한 얼라인 옵셋 
        public void OldOffset() {
            //기준좌표 (reference) 좌상단 0,0 : 우상단 0,자재 사이즈
            double xr1 = 0, yr1 = 0;
            double xr2 = 0, yr2 = double.Parse(txtPkgSizeY.Text);

            //오차값 (테이블 중심에 자재 안착하고 역으로 픽업해서 프리얼라인에서 측정한 좌상단,우상단 기준 피치값)
            double s_ax = double.Parse(txtTeachFindEdgeX1.Text);
            double s_ay = double.Parse(txtTeachFindEdgeY1.Text);
            double s_bx = double.Parse(txtTeachFindEdgeX2.Text);
            double s_by = double.Parse(txtTeachFindEdgeY2.Text);

            //스태커에서 자재 픽업하고 프리얼라인에서 좌상단, 우상단 피치값
            double m_ax = double.Parse(txtNewFindEdgeX1.Text);
            double m_ay = double.Parse(txtNewFindEdgeY1.Text);
            double m_bx = double.Parse(txtNewFindEdgeX2.Text);
            double m_by = double.Parse(txtNewFindEdgeY2.Text);

            //중심점에서 틀어진 피치 값 = 스태커에서 픽업한 피치 - 테이블 중심 기준 피치 
            double o_ax = m_ax - s_ax;
            double o_ay = m_ay - s_ay;
            double o_bx = m_bx - s_bx;
            double o_by = m_by - s_by;

            //측정값 (measured)
            double xm1 = xr1 + o_ax;
            double ym1 = yr1 + o_ay;
            double xm2 = xr2 + o_bx;
            double ym2 = yr2 + o_by;

            //기준각도 (라디안)
            double thetaRef = Math.Atan2(yr2 - yr1, xr2 - xr1);
            //측정각도 (라디안)
            double thetaMeas = Math.Atan2(ym2 - ym1, xm2 - xm1);
            //회전각도 차이(도 단위)
            double tOffset = Math.Round((thetaMeas - thetaRef) * 180.0 / Math.PI, 4);

            //중심점계산
            double refCx = (xr1 + xr2) / 2;
            double refCy = (yr1 + yr2) / 2;
            double measCx = (xm1 + xm2) / 2;
            double measCy = (ym1 + ym2) / 2;

            //옵셋값 
            double xOffset = Math.Round(measCx - refCx, 3) * -1;
            double yOffset = Math.Round(measCy - refCy, 3);

            txtOffsetX.Text = xOffset.ToString("F3");
            txtOffsetY.Text = yOffset.ToString("F3");
            txtOffsetT.Text = (tOffset * -1).ToString("F3");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    public struct dxy
    {
        public double x;
        public double y;

        public dxy(double dX, double dY)
        {
            x = dX;
            y = dY;
        }

        public dxy(dxy xy)
        {
            x = xy.x;
            y = xy.y;
        }
    }
}