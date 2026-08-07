using HalconDotNet;
using LIB_.DEFINE;
using NDS_7200E.MODULE;
using NDS_7200E.RESOURCE;
using NDS_7200E.SEQ;
using NDS_7200E.SYSTEM;
using NDS_7200E.VISION;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using Object;

namespace NDS_7200E.FORMS
{
    public partial class FrmCalibration2D : Form
    {
        private enum HeatmapMode
        {
            Total,
            OffsetX,
            OffsetY
        }

        private CancellationTokenSource _cts;
        private CalibrationMap2D _map;
        private CalibrationRunner _runner;
        private ShapeModelMarkFinder _markFinder;
        private IStageController _stage;

        private HeatmapMode _heatmapMode = HeatmapMode.Total;
        private int _selectedIx = -1;
        private int _selectedIy = -1;

        private Bitmap _vectorMapBitmap;
        private float _vectorScale = 15.0f;

        public FrmCalibration2D()
        {
            InitializeComponent();
            InitializeDefaultValues();
        }

        private void InitializeDefaultValues()
        {
            // 시작 초기화 부분
            txtStartX.Text = "0";
            txtStartY.Text = "0";
            txtEndX.Text = "10";
            txtEndY.Text = "10";
            txtPitch.Text = "1.0";
            txtCenterRow.Text = "512";
            txtCenterCol.Text = "640";
            txtMmPerPixelX.Text = "0.005";
            txtMmPerPixelY.Text = "0.005";
            txtTargetX.Text = "5.3";
            txtTargetY.Text = "6.8";
            chkSnakeScan.Checked = true;
            chkDryRun.Checked = true;
            btnStop.Enabled = false;
            btnSaveCsv.Enabled = false;
            lblStatus.Text = "Ready";
            lblCorrection.Text = "Correction Result";
            _heatmapMode = HeatmapMode.Total;
            _selectedIx = -1;
            _selectedIy = -1;
            lblSelectedPointInfo.Text = "Selected Point Info";
            pictureBoxHeatmap.MouseClick += pictureBoxHeatmap_MouseClick;
            _vectorScale = 15.0f;
            lblVectorInfo.Text = "Vector Map Info";
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                double startX = ParseDouble(txtStartX.Text);
                double startY = ParseDouble(txtStartY.Text);
                double endX = ParseDouble(txtEndX.Text);
                double endY = ParseDouble(txtEndY.Text);
                double pitch = ParseDouble(txtPitch.Text);
                double centerRow = ParseDouble(txtCenterRow.Text);
                double centerCol = ParseDouble(txtCenterCol.Text);
                double mmPerPixelX = ParseDouble(txtMmPerPixelX.Text);
                double mmPerPixelY = ParseDouble(txtMmPerPixelY.Text);

                _map = new CalibrationMap2D(startX, startY, endX, endY, pitch);
                _cts = new CancellationTokenSource();
                // Stage 설정
                _stage = new StageController();

                // 2D 변환 값 설정
                var transform = new CameraTransform2D
                {
                    CenterRow = centerRow,
                    CenterCol = centerCol,
                    M11 = mmPerPixelX,
                    M12 = 0.0,
                    M21 = 0.0,
                    M22 = mmPerPixelY
                };

                if (chkDryRun.Checked)
                {
                    _markFinder = new ShapeModelMarkFinder(transform, true);
                }
                else
                {
                    //if (string.IsNullOrWhiteSpace(txtModelPath.Text) || !File.Exists(txtModelPath.Text))
                    //    throw new InvalidOperationException("Shape Model 파일 경로를 확인하세요.");
                    
                    // Shape Model 초기화
                    _markFinder = new ShapeModelMarkFinder(transform, false);
                    
                    //_markFinder.LoadShapeModel(txtModelPath.Text);
                }

                _runner = new CalibrationRunner(_stage, _markFinder)
                {
                    UseSnakeScan = chkSnakeScan.Checked
                };

                // 이벤트 연결
                _runner.LogUpdated += Runner_LogUpdated;
                _runner.StatusUpdated += Runner_StatusUpdated;
                _runner.PointMeasured += Runner_PointMeasured;
                _runner.RunCompleted += Runner_RunCompleted;

                listBoxLog.Items.Clear();
                SetUiRunning(true);
                AppendLog($"Calibration Start : {_map.CountX} x {_map.CountY}");

                // 시작
                await Task.Run(() => _runner.Run(_map, _cts.Token));
            }
            catch (OperationCanceledException)
            {
                AppendLog("작업이 취소되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiRunning(false);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            _runner?.RequestStop();

            // 라이브 재시작
            C.Cam.Grab_Live_reserve(1000);
        }

        private void btnSaveCsv_Click(object sender, EventArgs e)
        {
            // CSV 저장부
            if (_map == null)
            {
                MessageBox.Show("저장할 Calibration 데이터가 없습니다.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files|*.csv";
                sfd.FileName = "Calibration2D.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    CalibrationFileIO.SaveCsv(_map, sfd.FileName);
                    MessageBox.Show("저장 완료");
                }
            }
        }

        private void btnLoadModel_Click(object sender, EventArgs e)
        {
            // Shape Model Load(사용 x) 
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "HALCON Shape Model|*.shm;*.sfm|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                    txtModelPath.Text = ofd.FileName;
            }
        }

        private void btnTestCorrection_Click(object sender, EventArgs e)
        {
            if (_map == null)
            {
                MessageBox.Show("먼저 Calibration CSV를 Load 하거나 Calibration을 실행하세요.");
                return;
            }

            // 사용자가 입력한 값 = 실제 모터 절대 좌표
            double targetAbsX = ParseDouble(txtTargetX.Text);
            double targetAbsY = ParseDouble(txtTargetY.Text);

            // 절대좌표 -> Calibration Map 기준 상대좌표
            double targetRelX = targetAbsX - _map.OriginX;
            double targetRelY = targetAbsY - _map.OriginY;

            // 보정좌표 변환
            if (CalibrationInterpolator.TryGetCorrectedCommand(_map, targetRelX, targetRelY, out double correctedRelX, out double correctedRelY, out string reason))
            {
                double moveAbsX = _map.OriginX + correctedRelX;
                double moveAbsY = _map.OriginY + correctedRelY;

                lblCorrection.Text =
                    $"Target Abs = ({targetAbsX:F3}, {targetAbsY:F3})\n" +
                    $"Target Rel = ({targetRelX:F3}, {targetRelY:F3})\n" +
                    $"Corrected Rel = ({correctedRelX:F3}, {correctedRelY:F3})\n" +
                    $"Move Abs = ({moveAbsX:F3}, {moveAbsY:F3})";
            }
            else
            {
                lblCorrection.Text =
                    $"Correction Fail : {reason}\n" +
                    $"Target Abs = ({targetAbsX:F3}, {targetAbsY:F3})\n" +
                    $"Target Rel = ({targetRelX:F3}, {targetRelY:F3})";
            }
        }

        private void numVectorScale_ValueChanged(object sender, EventArgs e)
        {
            _vectorScale = (float)numVectorScale.Value;
            UpdateVectorMap();
        }

        private void VectorOption_CheckedChanged(object sender, EventArgs e)
        {
            UpdateVectorMap();
        }

        private void Runner_LogUpdated(string msg)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Runner_LogUpdated), msg);
                return;
            }

            AppendLog(msg);
        }

        private void Runner_StatusUpdated(string msg)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Runner_StatusUpdated), msg);
                return;
            }

            lblStatus.Text = msg;
        }

        private void Runner_PointMeasured(CalibPoint2D point)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<CalibPoint2D>(Runner_PointMeasured), point);
                return;
            }

            lblCurrentPoint.Text =
                $"[{point.IndexX}, {point.IndexY}]  Cmd=({point.CmdX:F3}, {point.CmdY:F3})  " +
                $"Real=({point.RealX:F3}, {point.RealY:F3})  Offset=({point.OffsetX:F4}, {point.OffsetY:F4})  " +
                $"Valid={point.Valid}  Msg={point.Message}";

            UpdateHeatmap();
            UpdateVectorMap();
        }

        private void Runner_RunCompleted()
        {
            // 완료 함수
            if (InvokeRequired)
            {
                BeginInvoke(new Action(Runner_RunCompleted));
                return;
            }

            // 업데이트 맵 UI
            UpdateHeatmap();
            UpdateVectorMap();

            AppendLog("Calibration Completed");
            btnSaveCsv.Enabled = true;
        }

        private void UpdateVectorMap()
        {
            try
            {
                if (_map == null) return;
                if (pictureBoxVectorMap.Width <= 0 || pictureBoxVectorMap.Height <= 0) return;

                int w = pictureBoxVectorMap.Width;
                int h = pictureBoxVectorMap.Height;

                Bitmap bmp = new Bitmap(w, h);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.Clear(Color.FromArgb(8, 12, 24));

                    DrawVectorGrid(g, w, h);
                    DrawVectorField(g, w, h);
                    DrawVectorLegend(g, w, h);
                }

                if (pictureBoxVectorMap.Image != null)
                    pictureBoxVectorMap.Image.Dispose();

                pictureBoxVectorMap.Image = bmp;
                pictureBoxVectorMap.Refresh();

                if (_vectorMapBitmap != null)
                    _vectorMapBitmap.Dispose();

                _vectorMapBitmap = (Bitmap)bmp.Clone();

                UpdateVectorInfo();
            }
            catch (Exception ex)
            {
                AppendLog("UpdateVectorMap Error: " + ex.Message);
            }
        }

        private void DrawVectorGrid(Graphics g, int w, int h)
        {
            if (_map.CountX <= 1 || _map.CountY <= 1) return;

            float sx = (float)(w - 20) / (_map.CountX - 1);
            float sy = (float)(h - 20) / (_map.CountY - 1);

            using (Pen pen = new Pen(Color.FromArgb(45, 120, 180, 255), 1))
            {
                for (int ix = 0; ix < _map.CountX; ix++)
                {
                    float x = 10 + ix * sx;
                    g.DrawLine(pen, x, 10, x, h - 10);
                }

                for (int iy = 0; iy < _map.CountY; iy++)
                {
                    float y = h - 10 - iy * sy;
                    g.DrawLine(pen, 10, y, w - 10, y);
                }
            }
        }

        private void DrawVectorField(Graphics g, int w, int h)
        {
            if (_map.CountX <= 1 || _map.CountY <= 1) return;

            float sx = (float)(w - 20) / (_map.CountX - 1);
            float sy = (float)(h - 20) / (_map.CountY - 1);

            using (Pen totalPen = new Pen(Color.Magenta, 1.6f))
            using (Pen xPen = new Pen(Color.DeepPink, 1.2f))
            using (Pen yPen = new Pen(Color.DodgerBlue, 1.2f))
            using (SolidBrush pointBrush = new SolidBrush(Color.White))
            using (SolidBrush selectBrush = new SolidBrush(Color.Yellow))
            {
                totalPen.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 5);
                xPen.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 5);
                yPen.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 5);

                xPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                yPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

                for (int iy = 0; iy < _map.CountY; iy++)
                {
                    for (int ix = 0; ix < _map.CountX; ix++)
                    {
                        var p = _map.Points[ix, iy];
                        if (!p.Valid) continue;

                        float x0 = 10 + ix * sx;
                        float y0 = h - 10 - iy * sy;

                        g.FillEllipse(pointBrush, x0 - 2, y0 - 2, 4, 4);

                        float dx = (float)(p.OffsetX * _vectorScale * 100.0);
                        float dy = (float)(p.OffsetY * _vectorScale * 100.0);

                        float x1 = x0 + dx;
                        float y1 = y0 - dy;

                        if (chkShowTotalVector.Checked)
                        {
                            g.DrawLine(totalPen, x0, y0, x1, y1);
                        }

                        if (chkShowXVector.Checked)
                        {
                            g.DrawLine(xPen, x0, y0, x0 + dx, y0);
                        }

                        if (chkShowYVector.Checked)
                        {
                            g.DrawLine(yPen, x0, y0, x0, y0 - dy);
                        }

                        if (ix == _selectedIx && iy == _selectedIy)
                        {
                            g.FillEllipse(selectBrush, x0 - 4, y0 - 4, 8, 8);
                            using (Pen selectPen = new Pen(Color.Yellow, 2))
                            {
                                g.DrawEllipse(selectPen, x0 - 7, y0 - 7, 14, 14);
                            }
                        }
                    }
                }
            }
        }

        private void DrawVectorLegend(Graphics g, int w, int h)
        {
            int y = h - 22;

            using (Font font = new Font("Segoe UI", 8f))
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            using (Pen totalPen = new Pen(Color.Magenta, 2f))
            using (Pen xPen = new Pen(Color.DeepPink, 2f))
            using (Pen yPen = new Pen(Color.DodgerBlue, 2f))
            {
                xPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                yPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

                g.FillEllipse(whiteBrush, 10, y + 3, 6, 6);
                g.DrawString("Target", font, whiteBrush, 22, y);

                g.DrawLine(xPen, 90, y + 6, 120, y + 6);
                g.DrawString("X Error", font, whiteBrush, 126, y);

                g.DrawLine(yPen, 210, y + 6, 240, y + 6);
                g.DrawString("Y Error", font, whiteBrush, 246, y);

                g.DrawLine(totalPen, 330, y + 6, 360, y + 6);
                g.DrawString("Total Vector", font, whiteBrush, 366, y);

                string scaleText = $"x {_vectorScale:0} SCALE";
                SizeF size = g.MeasureString(scaleText, font);
                g.DrawString(scaleText, font, whiteBrush, w - size.Width - 8, 6);
            }
        }

        private void UpdateVectorInfo()
        {
            if (_map == null)
            {
                lblVectorInfo.Text = "Vector Map Info";
                return;
            }

            int validCount = 0;
            double maxMag = 0.0;

            for (int iy = 0; iy < _map.CountY; iy++)
            {
                for (int ix = 0; ix < _map.CountX; ix++)
                {
                    var p = _map.Points[ix, iy];
                    if (!p.Valid) continue;

                    validCount++;
                    double mag = Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY);
                    if (mag > maxMag)
                        maxMag = mag;
                }
            }

            lblVectorInfo.Text = $"Valid={validCount}  Scale={_vectorScale:0}x  Max Vector Error={maxMag:F4} mm";
        }

        private void pictureBoxVectorMap_MouseClick(object sender, MouseEventArgs e)
        {
            if (_map == null) return;
            if (_map.CountX <= 1 || _map.CountY <= 1) return;

            float sx = (float)(pictureBoxVectorMap.Width - 20) / (_map.CountX - 1);
            float sy = (float)(pictureBoxVectorMap.Height - 20) / (_map.CountY - 1);

            int ix = (int)Math.Round((e.X - 10) / sx);
            int iy = (int)Math.Round((_map.CountY - 1) - ((e.Y - 10) / sy));

            ix = Math.Max(0, Math.Min(_map.CountX - 1, ix));
            iy = Math.Max(0, Math.Min(_map.CountY - 1, iy));

            _selectedIx = ix;
            _selectedIy = iy;

            var p = _map.Points[ix, iy];

            lblSelectedPointInfo.Text =
                $"Selected Index = ({ix}, {iy}){Environment.NewLine}" +
                $"Cmd = ({p.CmdX:F3}, {p.CmdY:F3}){Environment.NewLine}" +
                $"Real = ({p.RealX:F3}, {p.RealY:F3}){Environment.NewLine}" +
                $"OffsetX = {p.OffsetX:F6} mm{Environment.NewLine}" +
                $"OffsetY = {p.OffsetY:F6} mm{Environment.NewLine}" +
                $"Total Error = {Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY):F6} mm{Environment.NewLine}" +
                $"Valid = {p.Valid}{Environment.NewLine}" +
                $"Message = {p.Message}";

            UpdateHeatmap();
            UpdateVectorMap();
            UpdateZoomView();
        }

        private void AppendLog(string message)
        {
            string text = $"{DateTime.Now:HH:mm:ss}  {message}";
            listBoxLog.Items.Add(text);
            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
        }

        private void SetUiRunning(bool isRunning)
        {
            btnStart.Enabled = !isRunning;
            btnStop.Enabled = isRunning;
            btnSaveCsv.Enabled = !isRunning && _map != null;
            btnLoadModel.Enabled = !isRunning;
        }

        private static double ParseDouble(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new Exception("숫자 입력값이 비어 있습니다.");

            text = text.Trim();

            // 한국식 소수점 입력 대응
            text = text.Replace(',', '.');

            if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                throw new Exception($"숫자 형식이 올바르지 않습니다: {text}");

            return value;
        }

        private void UpdateHeatmap()
        {
            try
            {
                if (_map == null) return;
                if (pictureBoxHeatmap.Width <= 0 || pictureBoxHeatmap.Height <= 0) return;

                int w = pictureBoxHeatmap.Width;
                int h = pictureBoxHeatmap.Height;

                Bitmap bmp = new Bitmap(w, h);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Black);

                    double maxValue = 0.0;

                    for (int y = 0; y < _map.CountY; y++)
                    {
                        for (int x = 0; x < _map.CountX; x++)
                        {
                            var p = _map.Points[x, y];
                            if (!p.Valid) continue;

                            double value;
                            switch (_heatmapMode)
                            {
                                case HeatmapMode.OffsetX:
                                    value = Math.Abs(p.OffsetX);
                                    break;
                                case HeatmapMode.OffsetY:
                                    value = Math.Abs(p.OffsetY);
                                    break;
                                default:
                                    value = Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY);
                                    break;
                            }

                            if (value > maxValue)
                                maxValue = value;
                        }
                    }

                    if (maxValue <= 0.0)
                        maxValue = 1.0;

                    float cellW = (float)w / _map.CountX;
                    float cellH = (float)h / _map.CountY;

                    for (int iy = 0; iy < _map.CountY; iy++)
                    {
                        for (int ix = 0; ix < _map.CountX; ix++)
                        {
                            var p = _map.Points[ix, iy];

                            int x = (int)(ix * cellW);
                            int y = (int)(iy * cellH);
                            int cw = Math.Max(1, (int)Math.Ceiling(cellW));
                            int ch = Math.Max(1, (int)Math.Ceiling(cellH));

                            Rectangle rect = new Rectangle(x, y, cw, ch);

                            Color color;

                            if (!p.Valid)
                            {
                                color = Color.Gray;
                            }
                            else
                            {
                                double value = Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY);
                                color = GetMagnitudeHeatColor(value, maxValue);
                            }

                            using (SolidBrush brush = new SolidBrush(color))
                            {
                                g.FillRectangle(brush, rect);
                            }

                            using (Pen pen = new Pen(Color.FromArgb(50, Color.White)))
                            {
                                g.DrawRectangle(pen, rect);
                            }
                        }
                    }

                    if (_selectedIx >= 0 && _selectedIy >= 0)
                    {
                        using (Pen pen = new Pen(Color.White, 2))
                        {
                            g.DrawRectangle(
                                pen,
                                _selectedIx * cellW,
                                _selectedIy * cellH,
                                Math.Max(1, cellW),
                                Math.Max(1, cellH));
                        }
                    }

                    using (Pen pen = new Pen(Color.White))
                    {
                        g.DrawRectangle(pen, 0, 0, w - 1, h - 1);
                    }
                }

                if (pictureBoxHeatmap.Image != null)
                    pictureBoxHeatmap.Image.Dispose();

                pictureBoxHeatmap.Image = bmp;
                pictureBoxHeatmap.Refresh();

                UpdateLegend();
                UpdateZoomView();
            }
            catch (Exception ex)
            {
                AppendLog("UpdateHeatmap Error : " + ex.Message);
            }
        }

        private void UpdateLegend()
        {
            if (_map == null)
            {
                lblHeatmapInfo.Text = "Heatmap Info";
                return;
            }

            int validCount = 0;
            int invalidCount = 0;

            double maxMag = 0.0;
            double sumMag = 0.0;

            for (int iy = 0; iy < _map.CountY; iy++)
            {
                for (int ix = 0; ix < _map.CountX; ix++)
                {
                    var p = _map.Points[ix, iy];

                    if (!p.Valid)
                    {
                        invalidCount++;
                        continue;
                    }

                    validCount++;

                    double mag = Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY);
                    sumMag += mag;

                    if (mag > maxMag)
                        maxMag = mag;
                }
            }

            double avgMag = validCount > 0 ? sumMag / validCount : 0.0;

            string modeText;
            switch (_heatmapMode)
            {
                case HeatmapMode.OffsetX:
                    modeText = "Offset X";
                    break;

                case HeatmapMode.OffsetY:
                    modeText = "Offset Y";
                    break;

                default:
                    modeText = "Total Error";
                    break;
            }

            lblHeatmapInfo.Text =
                $"Mode={modeText}  Valid={validCount}  Invalid={invalidCount}  Avg Error={avgMag:F4} mm  Max Error={maxMag:F4} mm";
        }

        private Color GetMagnitudeHeatColor(double value, double maxValue)
        {
            double ratio = maxValue <= 0 ? 0 : value / maxValue;
            ratio = Math.Max(0.0, Math.Min(1.0, ratio));

            int r = (int)(255 * ratio);
            int g = (int)(255 * (1.0 - Math.Abs(ratio - 0.5) * 2.0));
            int b = (int)(255 * (1.0 - ratio));

            return Color.FromArgb(r, g, b);
        }

        private Color GetSignedHeatColor(double value, double maxAbs)
        {
            if (maxAbs <= 0) maxAbs = 1.0;

            double ratio = Math.Max(-1.0, Math.Min(1.0, value / maxAbs));

            if (ratio < 0)
            {
                double t = (ratio + 1.0); // -1 ~ 0 -> 0 ~ 1
                return InterpolateColor(Color.Blue, Color.White, t);
            }
            else
            {
                double t = ratio; // 0 ~ 1
                return InterpolateColor(Color.White, Color.Red, t);
            }
        }

        private Color InterpolateColor(Color a, Color b, double t)
        {
            int r = (int)(a.R + (b.R - a.R) * t);
            int g = (int)(a.G + (b.G - a.G) * t);
            int b2 = (int)(a.B + (b.B - a.B) * t);
            return Color.FromArgb(r, g, b2);
        }

        private void HeatmapMode_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTotalError.Checked)
                _heatmapMode = HeatmapMode.Total;
            else if (rdoOffsetX.Checked)
                _heatmapMode = HeatmapMode.OffsetX;
            else if (rdoOffsetY.Checked)
                _heatmapMode = HeatmapMode.OffsetY;

            UpdateHeatmap();
        }

        private void pictureBoxHeatmap_MouseClick(object sender, MouseEventArgs e)
        {
            if (_map == null) return;
            if (pictureBoxHeatmap.Width <= 0 || pictureBoxHeatmap.Height <= 0) return;

            _selectedIx = Math.Min(_map.CountX - 1,
                Math.Max(0, (int)(e.X / (double)pictureBoxHeatmap.Width * _map.CountX)));

            _selectedIy = Math.Min(_map.CountY - 1,
                Math.Max(0, (int)(e.Y / (double)pictureBoxHeatmap.Height * _map.CountY)));

            var p = _map.Points[_selectedIx, _selectedIy];

            lblSelectedPointInfo.Text =
                $"Selected Index = ({_selectedIx}, {_selectedIy}){Environment.NewLine}" +
                $"Cmd = ({p.CmdX:F3}, {p.CmdY:F3}){Environment.NewLine}" +
                $"Real = ({p.RealX:F3}, {p.RealY:F3}){Environment.NewLine}" +
                $"OffsetX = {p.OffsetX:F6} mm{Environment.NewLine}" +
                $"OffsetY = {p.OffsetY:F6} mm{Environment.NewLine}" +
                $"Total Error = {Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY):F6} mm{Environment.NewLine}" +
                $"Valid = {p.Valid}{Environment.NewLine}" +
                $"Message = {p.Message}";

            UpdateHeatmap();
        }

        private void UpdateZoomView()
        {
            if (_map == null || _selectedIx < 0 || _selectedIy < 0)
            {
                if (pictureBoxZoom.Image != null)
                {
                    pictureBoxZoom.Image.Dispose();
                    pictureBoxZoom.Image = null;
                }
                return;
            }

            int zoomW = pictureBoxZoom.Width;
            int zoomH = pictureBoxZoom.Height;

            Bitmap bmp = new Bitmap(zoomW, zoomH);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Black);

                int radius = 3;
                int startX = Math.Max(0, _selectedIx - radius);
                int endX = Math.Min(_map.CountX - 1, _selectedIx + radius);
                int startY = Math.Max(0, _selectedIy - radius);
                int endY = Math.Min(_map.CountY - 1, _selectedIy + radius);

                int localCountX = endX - startX + 1;
                int localCountY = endY - startY + 1;

                float cellW = (float)zoomW / localCountX;
                float cellH = (float)zoomH / localCountY;

                double maxAbs = 0.0;
                double maxTotal = 0.0;

                for (int y = startY; y <= endY; y++)
                {
                    for (int x = startX; x <= endX; x++)
                    {
                        var p = _map.Points[x, y];
                        if (!p.Valid) continue;

                        double total = Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY);
                        double absX = Math.Abs(p.OffsetX);
                        double absY = Math.Abs(p.OffsetY);

                        if (total > maxTotal) maxTotal = total;
                        if (absX > maxAbs) maxAbs = absX;
                        if (absY > maxAbs) maxAbs = absY;
                    }
                }

                if (maxTotal <= 0) maxTotal = 1.0;
                if (maxAbs <= 0) maxAbs = 1.0;

                for (int y = startY; y <= endY; y++)
                {
                    for (int x = startX; x <= endX; x++)
                    {
                        var p = _map.Points[x, y];
                        int localX = x - startX;
                        int localY = y - startY;

                        RectangleF rect = new RectangleF(localX * cellW, localY * cellH, cellW, cellH);

                        Color color;
                        if (!p.Valid)
                        {
                            color = Color.Gray;
                        }
                        else
                        {
                            switch (_heatmapMode)
                            {
                                case HeatmapMode.OffsetX:
                                    color = GetSignedHeatColor(p.OffsetX, maxAbs);
                                    break;

                                case HeatmapMode.OffsetY:
                                    color = GetSignedHeatColor(p.OffsetY, maxAbs);
                                    break;

                                default:
                                    double total = Math.Sqrt(p.OffsetX * p.OffsetX + p.OffsetY * p.OffsetY);
                                    color = GetMagnitudeHeatColor(total, maxTotal);
                                    break;
                            }
                        }

                        using (Brush b = new SolidBrush(color))
                        {
                            g.FillRectangle(b, rect);
                        }

                        using (Pen gridPen = new Pen(Color.FromArgb(120, Color.Black)))
                        {
                            g.DrawRectangle(gridPen, rect.X, rect.Y, rect.Width, rect.Height);
                        }

                        if (x == _selectedIx && y == _selectedIy)
                        {
                            using (Pen selPen = new Pen(Color.White, 3))
                            {
                                g.DrawRectangle(selPen, rect.X, rect.Y, rect.Width, rect.Height);
                            }
                        }

                        using (Font f = new Font("Segoe UI", 8F))
                        using (Brush textBrush = new SolidBrush(Color.White))
                        {
                            string text = $"({x},{y})";
                            g.DrawString(text, f, textBrush, rect.X + 2, rect.Y + 2);
                        }
                    }
                }
            }

            if (pictureBoxZoom.Image != null)
                pictureBoxZoom.Image.Dispose();

            pictureBoxZoom.Image = bmp;
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            // Load 2D CSV File
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV Files|*.csv";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _map = CalibrationFileIO.LoadCsv(ofd.FileName);

                    txtStartX.Text = _map.StartX.ToString("F3");
                    txtStartY.Text = _map.StartY.ToString("F3");
                    txtEndX.Text = _map.EndX.ToString("F3");
                    txtEndY.Text = _map.EndY.ToString("F3");
                    txtPitch.Text = _map.Pitch.ToString("F3");

                    lblCorrection.Text = $"CSV Loaded / Origin=({_map.OriginX:F3}, {_map.OriginY:F3})";

                    UpdateHeatmap();
                    UpdateVectorMap();

                    MessageBox.Show("Calibration CSV Load 완료");
                }
            }
        }

        private void btnMoveCorrected_Click(object sender, EventArgs e)
        {
            // 보정좌표로 이동하는 함수

            if (_map == null)
            {
                MessageBox.Show("먼저 Calibration CSV를 Load 하거나 Calibration을 실행하세요.");
                return;
            }

            // 사용자가 입력한 값 = 실제 모터 절대 좌표
            double targetAbsX = ParseDouble(txtTargetX.Text);
            double targetAbsY = ParseDouble(txtTargetY.Text);

            // 절대좌표 -> Calibration Map 기준 상대좌표
            double targetRelX = targetAbsX - _map.OriginX;
            double targetRelY = targetAbsY - _map.OriginY;

            if (!CalibrationInterpolator.TryGetCorrectedCommand(_map, targetRelX, targetRelY, out double correctedRelX, out double correctedRelY, out string reason))
            {
                MessageBox.Show(
                    $"Correction Fail : {reason}\n\n" +
                    $"Target Abs = ({targetAbsX:F3}, {targetAbsY:F3})\n" +
                    $"Target Rel = ({targetRelX:F3}, {targetRelY:F3})\n" +
                    $"Map Range X = {_map.StartX:F3} ~ {_map.EndX:F3}\n" +
                    $"Map Range Y = {_map.StartY:F3} ~ {_map.EndY:F3}",
                    "Correction Fail",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 보정된 상대좌표 -> 실제 모터 절대좌표
            double moveAbsX = _map.OriginX + correctedRelX;
            double moveAbsY = _map.OriginY + correctedRelY;

            DialogResult result = MessageBox.Show(
                $"Target Abs = ({targetAbsX:F3}, {targetAbsY:F3})\n" +
                $"Target Rel = ({targetRelX:F3}, {targetRelY:F3})\n\n" +
                $"Corrected Rel = ({correctedRelX:F3}, {correctedRelY:F3})\n" +
                $"Move Abs = ({moveAbsX:F3}, {moveAbsY:F3})\n\n" +
                $"보정 좌표로 이동하시겠습니까?",
                "Move Corrected Position",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if (_stage == null)
                _stage = new StageController();

            // 이동함수 
            if (!_stage.MoveXY(moveAbsX, moveAbsY))
            {
                MessageBox.Show("Move Fail");
                return;
            }

            if (!_stage.WaitSettled(500))
            {
                MessageBox.Show("Move Settled Fail");
                return;
            }

            lblCorrection.Text =
                $"Move Complete\n" +
                $"Target Abs = ({targetAbsX:F3}, {targetAbsY:F3})\n" +
                $"Target Rel = ({targetRelX:F3}, {targetRelY:F3})\n" +
                $"Move Abs = ({moveAbsX:F3}, {moveAbsY:F3})";
        }

        public struct CalibPoint2D
        {
            public int IndexX;
            public int IndexY;
            public double CmdX;
            public double CmdY;
            public double RealX;
            public double RealY;
            public double OffsetX;
            public double OffsetY;
            public bool Valid;
            public string Message;
        }

        public class CalibrationMap2D
        {
            public int CountX { get; }
            public int CountY { get; }
            public double Pitch { get; }
            public double StartX { get; }
            public double StartY { get; }

            public double EndX => StartX + (CountX - 1) * Pitch;
            public double EndY => StartY + (CountY - 1) * Pitch;

            public double OriginX { get; set; }
            public double OriginY { get; set; }

            public CalibPoint2D[,] Points { get; }

            public CalibrationMap2D(double startX, double startY, double endX, double endY, double pitch)
            {
                if (pitch <= 0)
                    throw new ArgumentException("Pitch must be greater than zero.");
                if (endX < startX || endY < startY)
                    throw new ArgumentException("End position must be greater than or equal to Start position.");

                StartX = startX;
                StartY = startY;
                Pitch = pitch;
                CountX = (int)Math.Round((endX - startX) / pitch) + 1;
                CountY = (int)Math.Round((endY - startY) / pitch) + 1;
                Points = new CalibPoint2D[CountX, CountY];
            }

            public double GetCmdX(int ix) => StartX + ix * Pitch;
            public double GetCmdY(int iy) => StartY + iy * Pitch;
        }

        public interface IStageController
        {
            bool MoveXY(double x, double y);
            bool WaitSettled(int timeoutMs);
            double GetCurrentX();
            double GetCurrentY();
            void Stop();
        }

        public class StageController : IStageController
        {
            private double _x;
            private double _y;
            private bool _stopRequested;

            public bool MoveXY(double x, double y)
            {
                // 실제 축 이동
                if (_stopRequested)
                    return false;

                

                Thread.Sleep(25);
                _x = x;
                _y = y;
                return true;
            }

            public bool WaitSettled(int timeoutMs)
            {
                // inposition 확인
                if (_stopRequested)
                    return false;

                

                Thread.Sleep(Math.Min(timeoutMs, 30));
                return true;
            }

            public double GetCurrentX()
            {
                // 실제 모터 current 값 반환

                return _x; 
            }
            public double GetCurrentY()
            {
                // 실제 모터 current 값 반환

                return _y;
            }

            public void Stop()
            {
                _stopRequested = true;
            }
        }

        public class CameraTransform2D
        {
            public double M11 { get; set; }
            public double M12 { get; set; }
            public double M21 { get; set; }
            public double M22 { get; set; }
            public double CenterRow { get; set; }
            public double CenterCol { get; set; }

            public void PixelToStageDelta(double row, double col, out double dx, out double dy)
            {
                double u = col - CenterCol;
                double v = row - CenterRow;

                //픽셀 오차를 실제 스테이지 이동량으로 변환
                dx = M11 * u + M12 * v;
                dy = M21 * u + M22 * v;
            }
        }

        public class ShapeModelMarkFinder
        {
            private readonly CameraTransform2D _transform;
            private readonly bool _dryRun;
            private HTuple _modelId = new HTuple();
            private readonly Random _random = new Random();

            public ShapeModelMarkFinder(CameraTransform2D transform, bool dryRun)
            {
                _transform = transform;
                _dryRun = dryRun;
            }

            public void LoadShapeModel(string filePath)
            {
                if (_modelId != null && _modelId.Length > 0)
                {
                    try { HOperatorSet.ClearShapeModel(_modelId); } catch { }
                }

                HOperatorSet.ReadShapeModel(filePath, out _modelId);
            }

            public bool TryMeasureStagePosition(IStageController stage, out double realX, out double realY, out string message)
            {
                // Mark Matching 진행 함수
                realX = 0;
                realY = 0;
                message = string.Empty;

                if (_dryRun)
                {
                    double cmdX = stage.GetCurrentX();
                    double cmdY = stage.GetCurrentY();
                    double ex = 0.0020 * cmdX + 0.0005 * cmdY + (_random.NextDouble() - 0.5) * 0.0020;
                    double ey = -0.0004 * cmdX + 0.0015 * cmdY + (_random.NextDouble() - 0.5) * 0.0020;

                    realX = cmdX + ex;
                    realY = cmdY + ey;
                    message = "DryRun";
                    return true;
                }

                HTuple row = null;
                HTuple col = null;
                HTuple angle = null;
                HTuple score = null;

                try
                {
                    //이미지 Grab
                    //image = GrabImage();

                    // Matching 부분
                    dxyzt rMaching = new dxyzt(); //얼라인 결과 값 // ref DEF.RstMaching
                    int ch = CInt.Is[CInt.CurMappingCh] > 1 ? 0 : CInt.Is[CInt.CurMappingCh];
                    int SelectCam = (int)eCAM.Mapping;
                    if (CW.ConfirmG.LowCam) SelectCam = (int)eCAM.MappingLow;
                    int option = CW.ConfirmG.CenterOffsetMark ? 1 : 0;
                    if (CW.ConfirmG.MoveAxisY == CM.SpindleY1) SelectCam = (int)eCAM.Spindle1;
                    if (CW.ConfirmG.MoveAxisY == CM.SpindleY2) SelectCam = (int)eCAM.Spindle2;
                    CBASIC.MatchResult(T.Manual, SelectCam, ch, ref rMaching, true, option);

                    //HOperatorSet.FindShapeModel(image, _modelId, 0, new HTuple(360).TupleRad(), 0.8, 1, 0.5, "least_squares",
                    //    0, 0.7, out row, out col, out angle, out score);
                    //if (row == null || row.Length < 1)
                    //{
                    //    message = "Mark not found";
                    //    return false;
                    //}
                    //
                    //double markRow = row[0].D;
                    //double markCol = col[0].D;
                    //
                    //_transform.PixelToStageDelta(markRow, markCol, out double dx, out double dy);

                    realX = stage.GetCurrentX() + rMaching.x;
                    realY = stage.GetCurrentY() + rMaching.y;
                    //message = $"Score={score[0].D:F3}";
                    message = $"Match X={rMaching.x:F4}, Y={rMaching.y:F4}";
                    return true;
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                    return false;
                }
                finally {
#if _HALCON_12
                    row = null;
                    col = null;
                    angle = null;
                    score = null;
#else
                    row?.Dispose();
                    col?.Dispose();
                    angle?.Dispose();
                    score?.Dispose();
#endif
                }
            }

            private HObject GrabImage()
            {
                // 사용 X 
                C.Cam.Get_image((int)eCAM.Mapping);

                HOperatorSet.GenEmptyObj(out HObject image);
                HOperatorSet.CopyImage(VISION_.GrabImage[(int)eCAM.Mapping], out image);
                return image;
            }
        }

        public class CalibrationRunner
        {
            private readonly IStageController _stage;
            private readonly ShapeModelMarkFinder _markFinder;
            private bool _stopRequested;

            private double _originX;
            private double _originY;

            public bool UseSnakeScan { get; set; } = true;

            public event Action<string> LogUpdated;
            public event Action<string> StatusUpdated;
            public event Action<CalibPoint2D> PointMeasured;
            public event Action RunCompleted;

            public CalibrationRunner(IStageController stage, ShapeModelMarkFinder markFinder)
            {
                _stage = stage;
                _markFinder = markFinder;
            }

            public void RequestStop()
            {
                _stopRequested = true;
                _stage.Stop();
            }

            public void Run(CalibrationMap2D map, CancellationToken token)
            {
                // 실제 동작 함수
                _stopRequested = false;

                try
                {
                    // Calibration 시작 전 라이브 정지
                    C.Cam.Grab_Live(false);

                    _originX = _stage.GetCurrentX();
                    _originY = _stage.GetCurrentY();

                    map.OriginX = _originX;
                    map.OriginY = _originY;

                    LogUpdated?.Invoke($"Origin Set -> X={_originX:F3}, Y={_originY:F3}");

                    int total = map.CountX * map.CountY;
                    int current = 0;

                    for (int iy = 0; iy < map.CountY; iy++)
                    {
                        if (token.IsCancellationRequested)
                            break;

                        if (_stopRequested)
                            break;

                        IEnumerable<int> xSeq = Enumerable.Range(0, map.CountX);

                        if (UseSnakeScan && (iy % 2 == 1))
                            xSeq = xSeq.Reverse();

                        foreach (int ix in xSeq)
                        {
                            if (token.IsCancellationRequested)
                                break;

                            if (_stopRequested)
                                break;

                            current++;

                            CalibPoint2D point = MeasurePoint(map, ix, iy);

                            PointMeasured?.Invoke(point);

                            StatusUpdated?.Invoke(
                                $"[{current}/{total}] " +
                                $"({point.IndexX}, {point.IndexY})");
                        }
                    }

                    RunCompleted?.Invoke();
                }
                catch (Exception ex)
                {
                    LogUpdated?.Invoke($"Calibration Exception : {ex.Message}");
                }
                finally
                {
                    // Calibration 종료 시 라이브 재시작
                    C.Cam.Grab_Live_reserve(1000);

                    LogUpdated?.Invoke("Camera Live Restart");
                }
            }

            private CalibPoint2D MeasurePoint(CalibrationMap2D map, int ix, int iy)
            {
                // Cmd는 Calibration Map 기준 상대좌표
                double cmdX = map.GetCmdX(ix);
                double cmdY = map.GetCmdY(iy);

                // 실제 모터 이동 좌표는 현재 원점 + 상대좌표
                double moveX = _originX + cmdX;
                double moveY = _originY + cmdY;

                CalibPoint2D point = new CalibPoint2D
                {
                    IndexX = ix,
                    IndexY = iy,
                    CmdX = cmdX,
                    CmdY = cmdY,
                    Valid = false,
                    Message = string.Empty
                };

                try
                {
                    LogUpdated?.Invoke($"Move -> ({ix}, {iy}) Cmd=({cmdX:F3}, {cmdY:F3}) Move=({moveX:F3}, {moveY:F3})");

                    // 이동
                    if (!_stage.MoveXY(moveX, moveY))
                    {
                        point.Message = "Move Fail";
                        map.Points[ix, iy] = point;
                        return point;
                    }

                    // 인포지션 확인
                    if (!_stage.WaitSettled(500))
                    {
                        point.Message = "Wait Settled Fail";
                        map.Points[ix, iy] = point;
                        return point;
                    }

                    // 매칭 검사 실행
                    if (_markFinder.TryMeasureStagePosition(_stage, out double realX, out double realY, out string message))
                    {
                        point.RealX = realX;
                        point.RealY = realY;

                        // 실제 위치 오차 = 비전으로 계산한 실제 위치 - 실제 이동 명령 위치
                        point.OffsetX = realX - moveX;
                        point.OffsetY = realY - moveY;

                        point.Valid = true;
                        point.Message = message;
                    }
                    else
                    {
                        point.Message = message;
                    }

                    map.Points[ix, iy] = point;
                    return point;
                }
                catch (Exception ex)
                {
                    point.Message = ex.Message;
                    map.Points[ix, iy] = point;
                    return point;
                }
            }
        }

        public static class CalibrationInterpolator
        {
            public static bool TryGetCorrectedCommand(CalibrationMap2D map, double targetX, double targetY, out double correctedX, out double correctedY, out string reason)
            {
                // 기본값은 입력 목표 좌표 그대로 설정
                correctedX = targetX;
                correctedY = targetY;
                reason = string.Empty;

                // Calibration Map의 최대 범위 계산
                double maxX = map.StartX + (map.CountX - 1) * map.Pitch;
                double maxY = map.StartY + (map.CountY - 1) * map.Pitch;

                // 목표 좌표가 Calibration Map 범위를 벗어나면 실패
                if (targetX < map.StartX || targetX > maxX || targetY < map.StartY || targetY > maxY)
                {
                    reason = "Target out of range";
                    return false;
                }

                // 목표 좌표가 Grid 상 몇 번째 위치인지 계산
                double fxRaw = (targetX - map.StartX) / map.Pitch;
                double fyRaw = (targetY - map.StartY) / map.Pitch;

                // 현재 좌표 기준 주변 4개 Grid Index 계산
                int x0 = (int)Math.Floor(fxRaw);
                int y0 = (int)Math.Floor(fyRaw);
                int x1 = Math.Min(x0 + 1, map.CountX - 1);
                int y1 = Math.Min(y0 + 1, map.CountY - 1);

                // Grid 내부에서의 상대 위치 비율 계산
                double fx = fxRaw - x0;
                double fy = fyRaw - y0;

                // 주변 4개 Calibration Point 가져오기
                CalibPoint2D p00 = map.Points[x0, y0];
                CalibPoint2D p10 = map.Points[x1, y0];
                CalibPoint2D p01 = map.Points[x0, y1];
                CalibPoint2D p11 = map.Points[x1, y1];

                // 주변 Point 중 하나라도 유효하지 않으면 보정 불가
                if (!p00.Valid || !p10.Valid || !p01.Valid || !p11.Valid)
                {
                    reason = "Neighbor point invalid";
                    return false;
                }

                // Bilinear Interpolation 으로 X Offset 계산
                double offsetX =
                    p00.OffsetX * (1 - fx) * (1 - fy) +
                    p10.OffsetX * fx * (1 - fy) +
                    p01.OffsetX * (1 - fx) * fy +
                    p11.OffsetX * fx * fy;

                double offsetY =
                    p00.OffsetY * (1 - fx) * (1 - fy) +
                    p10.OffsetY * fx * (1 - fy) +
                    p01.OffsetY * (1 - fx) * fy +
                    p11.OffsetY * fx * fy;

                // 최종 보정 좌표 계산
                // +offset, -offset 방향 확인 필요
                correctedX = targetX - offsetX;
                correctedY = targetY - offsetY;
                return true;
            }
        }

        public static class CalibrationFileIO
        {
            public static void SaveCsv(CalibrationMap2D map, string filePath)
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    sw.WriteLine("#CALIBRATION_2D_CSV_VERSION=1");
                    sw.WriteLine($"#CREATED={DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    sw.WriteLine($"#START_X={map.StartX.ToString("F6", CultureInfo.InvariantCulture)}");
                    sw.WriteLine($"#START_Y={map.StartY.ToString("F6", CultureInfo.InvariantCulture)}");
                    sw.WriteLine($"#END_X={map.EndX.ToString("F6", CultureInfo.InvariantCulture)}");
                    sw.WriteLine($"#END_Y={map.EndY.ToString("F6", CultureInfo.InvariantCulture)}");
                    sw.WriteLine($"#PITCH={map.Pitch.ToString("F6", CultureInfo.InvariantCulture)}");
                    sw.WriteLine($"#COUNT_X={map.CountX}");
                    sw.WriteLine($"#COUNT_Y={map.CountY}");
                    sw.WriteLine($"#ORIGIN_X={map.OriginX.ToString("F6", CultureInfo.InvariantCulture)}");
                    sw.WriteLine($"#ORIGIN_Y={map.OriginY.ToString("F6", CultureInfo.InvariantCulture)}");
                    sw.WriteLine("#DATA_BEGIN");
                    sw.WriteLine("IndexX,IndexY,CmdX,CmdY,RealX,RealY,OffsetX,OffsetY,Valid,Message");

                    for (int iy = 0; iy < map.CountY; iy++)
                    {
                        for (int ix = 0; ix < map.CountX; ix++)
                        {
                            CalibPoint2D p = map.Points[ix, iy];

                            sw.WriteLine(string.Join(",",
                                p.IndexX.ToString(CultureInfo.InvariantCulture),
                                p.IndexY.ToString(CultureInfo.InvariantCulture),
                                p.CmdX.ToString("F6", CultureInfo.InvariantCulture),
                                p.CmdY.ToString("F6", CultureInfo.InvariantCulture),
                                p.RealX.ToString("F6", CultureInfo.InvariantCulture),
                                p.RealY.ToString("F6", CultureInfo.InvariantCulture),
                                p.OffsetX.ToString("F6", CultureInfo.InvariantCulture),
                                p.OffsetY.ToString("F6", CultureInfo.InvariantCulture),
                                p.Valid ? "1" : "0",
                                EscapeCsv(p.Message)));
                        }
                    }

                    sw.WriteLine("#DATA_END");
                }
            }

            public static CalibrationMap2D LoadCsv(string filePath)
            {
                string[] lines = File.ReadAllLines(filePath);

                Dictionary<string, string> header = new Dictionary<string, string>();
                int dataHeaderIndex = -1;

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (line.StartsWith("#"))
                    {
                        if (line.Contains("="))
                        {
                            int eq = line.IndexOf('=');
                            string key = line.Substring(1, eq - 1).Trim();
                            string value = line.Substring(eq + 1).Trim();
                            header[key] = value;
                        }

                        continue;
                    }

                    if (line.StartsWith("IndexX", StringComparison.OrdinalIgnoreCase))
                    {
                        dataHeaderIndex = i;
                        break;
                    }
                }

                if (dataHeaderIndex < 0)
                    throw new Exception("CSV 데이터 헤더를 찾을 수 없습니다.");

                double startX = GetHeaderDouble(header, "START_X");
                double startY = GetHeaderDouble(header, "START_Y");
                double endX = GetHeaderDouble(header, "END_X");
                double endY = GetHeaderDouble(header, "END_Y");
                double pitch = GetHeaderDouble(header, "PITCH");

                CalibrationMap2D map = new CalibrationMap2D(startX, startY, endX, endY, pitch);

                map.OriginX = GetHeaderDouble(header, "ORIGIN_X", 0.0);
                map.OriginY = GetHeaderDouble(header, "ORIGIN_Y", 0.0);

                for (int i = dataHeaderIndex + 1; i < lines.Length; i++)
                {
                    string line = lines[i];

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (line.StartsWith("#DATA_END"))
                        break;

                    string[] cols = SplitCsvLine(line);

                    if (cols.Length < 9)
                        continue;

                    int ix = int.Parse(cols[0], CultureInfo.InvariantCulture);
                    int iy = int.Parse(cols[1], CultureInfo.InvariantCulture);

                    if (ix < 0 || ix >= map.CountX || iy < 0 || iy >= map.CountY)
                        continue;

                    CalibPoint2D p = new CalibPoint2D
                    {
                        IndexX = ix,
                        IndexY = iy,
                        CmdX = double.Parse(cols[2], CultureInfo.InvariantCulture),
                        CmdY = double.Parse(cols[3], CultureInfo.InvariantCulture),
                        RealX = double.Parse(cols[4], CultureInfo.InvariantCulture),
                        RealY = double.Parse(cols[5], CultureInfo.InvariantCulture),
                        OffsetX = double.Parse(cols[6], CultureInfo.InvariantCulture),
                        OffsetY = double.Parse(cols[7], CultureInfo.InvariantCulture),
                        Valid = cols[8] == "1",
                        Message = cols.Length > 9 ? cols[9] : string.Empty
                    };

                    map.Points[ix, iy] = p;
                }

                return map;
            }

            private static double GetHeaderDouble(Dictionary<string, string> header, string key, double defaultValue = double.NaN)
            {
                if (!header.TryGetValue(key, out string value))
                {
                    if (!double.IsNaN(defaultValue))
                        return defaultValue;

                    throw new Exception($"CSV Header 누락: {key}");
                }

                return double.Parse(value, CultureInfo.InvariantCulture);
            }

            private static string EscapeCsv(string text)
            {
                if (string.IsNullOrEmpty(text))
                    return string.Empty;

                if (text.Contains(",") || text.Contains("\"") || text.Contains("\n"))
                    return $"\"{text.Replace("\"", "\"\"")}\"";

                return text;
            }

            private static string[] SplitCsvLine(string line)
            {
                List<string> result = new List<string>();
                bool inQuotes = false;
                string cur = "";

                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];

                    if (c == '\"')
                    {
                        if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                        {
                            cur += '\"';
                            i++;
                        }
                        else
                        {
                            inQuotes = !inQuotes;
                        }
                    }
                    else if (c == ',' && !inQuotes)
                    {
                        result.Add(cur);
                        cur = "";
                    }
                    else
                    {
                        cur += c;
                    }
                }

                result.Add(cur);
                return result.ToArray();
            }
        }
    }
}
