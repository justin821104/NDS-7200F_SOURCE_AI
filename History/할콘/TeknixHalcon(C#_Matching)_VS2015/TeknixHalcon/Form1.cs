using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using HalconDotNet;

namespace TeknixHalcon
{
    public partial class Form1 : Form
    {
        HObject m_hImage;
        HTuple m_height, m_width, m_ModelID;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HTuple WindowID = hWindowControl1.HalconWindow;

            OpenFileDialog file = new OpenFileDialog();
            if (file.ShowDialog() == DialogResult.OK)
            {
                string path = file.FileName;
                HOperatorSet.ReadImage(out m_hImage, path);

                //Window에 이미지 사이즈에 맞게 Display 하기 위한 코드
                HOperatorSet.GetImageSize(m_hImage, out m_width, out m_height);
                HOperatorSet.SetPart(WindowID, -1, -1, m_height, m_width);
                HOperatorSet.DispObj(m_hImage, WindowID);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            HTuple WindowID = hWindowControl1.HalconWindow;
            HTuple Row1, Col1, Row2, Col2;
            HObject ModelRegion, ModelImage;

            hWindowControl1.Focus();

            HOperatorSet.GenEmptyObj(out ModelRegion);
            HOperatorSet.GenEmptyObj(out ModelImage);

            HOperatorSet.SetColor(WindowID, "green");
            HOperatorSet.SetDraw(WindowID, "margin");
            HOperatorSet.DispObj(m_hImage, WindowID);

            HOperatorSet.SetTposition(WindowID, 10, 10);
            HOperatorSet.WriteString(WindowID, "모델 영역을 설정한 후 마우스 오른쪽 버튼으로 완료하십시요!!");

            //모델 영역 설정
            HOperatorSet.DrawRectangle1(WindowID, out Row1, out Col1, out Row2, out Col2);
            HOperatorSet.GenRectangle1(out ModelRegion, Row1, Col1, Row2, Col2);

            //모델 생성
            HOperatorSet.ReduceDomain(m_hImage, ModelRegion, out ModelImage);
            HOperatorSet.CreateShapeModel(ModelImage, "auto", (new HTuple(0)).TupleRad(), (new HTuple(360)).TupleRad(), "auto", "auto", 
                                                                "use_polarity", "auto", "auto", out m_ModelID);

            HOperatorSet.SetColor(WindowID, "red");
            HOperatorSet.DispObj(m_hImage, WindowID);
            HOperatorSet.SetTposition(WindowID, 10, 10);
            HOperatorSet.WriteString(WindowID, "모델 생성이 완료되었습니다!!");
            HOperatorSet.DispObj(ModelRegion, WindowID);

            ModelRegion.Dispose();
            ModelImage.Dispose();
            

        }

        private void ModelFind_Click(object sender, EventArgs e)
        {
            HTuple WindowID = hWindowControl1.HalconWindow;
            HTuple WindowID2 = hWindowControl2.HalconWindow;
            HTuple ModelRow, ModelCol, ModelAngle, ModelScore;

            HObject ModelContours, AffineTransContours;

            HTuple HomMat2D, StandScore;

            HOperatorSet.GenEmptyObj(out ModelContours);
            HOperatorSet.GenEmptyObj(out AffineTransContours);

            //Text에 설정한 Score값 받아서 적용
            StandScore = StandScoreV.Text;
            StandScore = StandScore.TupleNumber();

            //모델 찾기
            HOperatorSet.FindShapeModel(m_hImage, m_ModelID, (new HTuple(0)).TupleRad(), (new HTuple(360)).TupleRad(), StandScore, 1, 0, "least_squares", 0, 0.7,
                                        out ModelRow, out ModelCol, out ModelAngle, out ModelScore);

            //결과 디스플레이
            if (ModelScore.TupleLength() == 0)
            {
                HOperatorSet.SetColor(WindowID, "red");
                HOperatorSet.DispObj(m_hImage, WindowID);
                HOperatorSet.SetTposition(WindowID, 10, 10);
                HOperatorSet.WriteString(WindowID, "모델 찾기를 실패하였습니다.!!");
            }
            else
            {
                HOperatorSet.GetShapeModelContours(out ModelContours, m_ModelID, 1);
                HOperatorSet.VectorAngleToRigid(0, 0, 0, ModelRow, ModelCol, ModelAngle, out HomMat2D);
                HOperatorSet.AffineTransContourXld(ModelContours, out AffineTransContours, HomMat2D);
                HOperatorSet.SetColor(WindowID, "green");
                HOperatorSet.DispObj(m_hImage, WindowID);
                HOperatorSet.DispObj(AffineTransContours, WindowID);
                HOperatorSet.SetTposition(WindowID, 10, 10);
                HOperatorSet.WriteString(WindowID, "모델 찾기를 성공하였습니다.!!");
                ResultScore.Text = Convert.ToString(ModelScore[0].D);
            }

            HOperatorSet.DispObj(ModelContours, WindowID2);

            ModelContours.Dispose();
            AffineTransContours.Dispose();

        }

        private void Exit_Click(object sender, EventArgs e)
        {
            HOperatorSet.ClearShapeModel(m_ModelID);
            Application.Exit();
        }
    }
}
