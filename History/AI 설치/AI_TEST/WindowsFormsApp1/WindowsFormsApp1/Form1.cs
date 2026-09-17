using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;

// PictureBox 가로 크기 350px로 고정할 때.
// 다이싱 카메라 이미지 사이즈 -> 1440 * 1080 (4:3비율)
// UI 가로 : 350px
// UI 세로 : 350 * (1080 / 1440) = 262.5px (263px)
// 축소 비율 (secale factor) : 350 / 1440 = 0.243055 (약 24.3%)
namespace WindowsFormsApp1
{
    public partial class Form1 : Form {
        public string openPath = "";

        private Pen crosshairPen = new Pen(Color.Red, 1);   // 십자선 색상 및 두께 설정
        private Rectangle _rectToDraw; // 그릴 사각형의 영역을 저장할 변수

        public int imgCnt = 0;
        public string[] runImageFiles;

        public int AutoRun = 0; // 0:stop / 1:run / 2:next
        public bool bStop = false;
        public double resolution_x = 0;
        public double resolution_y = 0;
        public double scaleX = 0;
        public double scaleY = 0;
        public static string returnX, returnY;
        public static double PitchX, PitchY;
        public static int bResult = 0; // 0:null, 1:ok, 2:ng
        public static bool Occurrences = false; //1개 이상 감지시 true

        public Stopwatch swTact = new Stopwatch();
        public static string TactTime = "";
        public Form1() {
            InitializeComponent();

            lbRstPoint.Text     = "";
            lbScale.Text        = "";
            lbResize.Text       = "";
            lbWidthRange.Text   = "";
            lbHightRange.Text   = "";
            lbResolution.Text   = "";
            pbxOrigImage.Paint  += OrigImage_Paint;
            pbxOutImage.Paint   += OutImage_Paint;

            btRun.Enabled = true;
            btStop.Enabled = false;
            btNext.Enabled = !ChkAutoRun.Checked;
            btBefore.Enabled = !ChkAutoRun.Checked;

            FileLoad();
            swTact.Start();
        }

        void InfoImage() {
            resolution_x = Math.Round(double.Parse(txFOV_X.Text) / double.Parse(txWidth.Text), 4);
            resolution_y = Math.Round(double.Parse(txFOV_Y.Text) / double.Parse(txHight.Text), 4);
            lbResolution.Text = "Res' X : " + resolution_x.ToString() + '\n' + "Res' Y : " + resolution_y.ToString();

            double markRoi_x    = double.Parse(txMarkWidth.Text);
            double markRoi_y    = double.Parse(txMarkHight.Text);
            double searchRoi_x  = double.Parse(txSearchWidth.Text);
            double searchRoi_y  = double.Parse(txSearchHight.Text);
            double width_min    = ((searchRoi_x / 2) - (markRoi_x / 2)) * -1;
            double width_max    = ((searchRoi_x / 2) - (markRoi_x / 2));
            double hight_min    = ((searchRoi_y / 2) - (markRoi_y / 2)) * -1;
            double hight_max    = ((searchRoi_y / 2) - (markRoi_y / 2));
            lbWidthRange.Text   = width_min.ToString() + "~" + width_max.ToString();
            lbHightRange.Text   = hight_min.ToString() + "~" + hight_max.ToString(); 
        }
        private void button1_Click(object sender, EventArgs e) {
            //swTact.Restart(); // [Tact Time 측정 시작]

            InfoImage();
            //FileLoad(); 
            RunAIEngine(); 
        }
        void RunAIEngine() => EdgeDL_Create(); // ai engine 생성.

        public int verbosity;
        public byte inferType;
        public byte retType;
        public byte channels;
        public uint height;
        public uint width;
        public byte batch;
        public uint tcp_timeout_ms;
        public byte input_type;
        public string model_path = "";
        public string Grabber1IP = "127.0.0.1";
        public uint Grabber1Port = 100;
        public static string Grabber1ImgPath = @"D:\grabber1\";
        public IntPtr edge = IntPtr.Zero;

        public static string Grabber1TestPath = @"D:\grabber1_test\";
        public static string Grabber1OutImgPath = @"D:\grabber1_out\";
        public void FileLoad() {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini"); // AI 엔진이 위치한 폴더 기준으로 config.ini 파일 경로 설정
            string rootFile = Path.GetFullPath(Path.Combine(filePath, "..", "..", "..", "config.ini"));
            if (!File.Exists(rootFile)) {
                throw new Exception("config.ini not found: " + rootFile);
            }

            classIniControl ini = new classIniControl(rootFile);
            verbosity = ini.ReadInteger("Log", "verbosity", 0);
            string aaa = ini.ReadString("Task_type", "infer_type", "0"); // 케릭터파일
            inferType = (byte)aaa[0];
            string bbb = ini.ReadString("Output", "ret_type", "0");
            retType =  (byte)bbb[0];
            string ccc = ini.ReadString("Model", "channels", "0");
            channels = 1;// (byte)ccc[0];  (int)
            height = Convert.ToUInt32(ini.ReadInteger("Model", "height", 0));
            width = Convert.ToUInt32(ini.ReadInteger("Model", "width", 0));
            string ddd = ini.ReadString("Model", "batch", "0");
            batch = (byte)ddd[0];
            tcp_timeout_ms = Convert.ToUInt32(ini.ReadInteger("Input", "tcp_timeout_ms", 0));
            //var aaa = ini.ReadString("Input", "input_type", "0");
            //input_type = byte.Parse(aaa);
            model_path = ini.ReadString("Model", "model_path", "");
            Grabber1IP = ini.ReadString("Grabber1", "ip", "");
            Grabber1Port = Convert.ToUInt32(ini.ReadInteger("Grabber1", "port", 0));
            //Grabber1ImgPath = ini.ReadString("Log", "grabber1", "");
        }

        public void EdgeDL_Create() {
            swTact.Restart(); // [Tact Time 측정 시작]
            ushort _port = Convert.ToUInt16(Grabber1Port);
            edge = EdgeDL.EdgeDL_Create(Grabber1IP,
            _port,
            inferType,
            retType,
            channels,
            height,
            width,
            batch,
            tcp_timeout_ms);

            //ushort _port2 = Convert.ToUInt16(5206);
            //IntPtr edge2 = EdgeDL.EdgeDL_Create(Grabber1IP,
            //_port,
            //inferType,
            //retType,
            //channels,
            //height,
            //width,
            //batch,
            //tcp_timeout_ms);

            if (edge == IntPtr.Zero) {
                Console.WriteLine("EdgeDL_Createfailed");
                return;
            }

            if (input_type == EdgeConstants.MODEL_UPDATE) {
                ErrorCode ret = EdgeDL.EdgeDL_ModelUpdate(edge, model_path, EdgeConstants.MODEL_UPDATE);
                Console.WriteLine("Model_updatereturncode:" + ret.ToString());
                Console.WriteLine("Itmaytakeextrafewminutesforenginecreation.\nDuringthattime, servermay notrespond.");
                //  return;
            }

            //Grabber1ImgPath = "D:\\grabber1\\";
            //Grabber1TestPath = @"D:\grabber1_test\";
            //Grabber1OutImgPath = @"D:\grabber1_out\";

            Thread.Sleep(55);

            ProcessImages(inferType,
                Grabber1ImgPath,
                "grabber1-out",
                edge,
                verbosity,
                retType,
                height,
                width,
                batch);
            EdgeDL.EdgeDL_Destroy(edge);

        }

        public void ProcessImages(byte inferType, string imgPath, string outputFolder,
            IntPtr edgeHandle, int verbosity, byte retType, uint height, uint width, uint batch)
        {
            Directory.CreateDirectory(/*outputFolder*/Grabber1OutImgPath);
            Occurrences = false;
            scaleX = double.Parse(txWidth.Text) / width;
            scaleY = double.Parse(txHight.Text) / height;
            lbScale.Text = scaleX.ToString() + " : " + scaleY.ToString();
            lbResize.Text = "WIDTH : " + width.ToString() + '\n' + "HEIGHT : " + height.ToString();
            int sizeWidth = int.Parse(txWidth.Text);
            int sizeHight = int.Parse(txHight.Text);
            foreach (var file in Directory.GetFiles(imgPath)) {
                ErrorCode err = ErrorCode.Inference_success;
                var img = Cv2.ImRead(file, ImreadModes.Grayscale);
                {
                    if (img.Empty()) {
                        if (verbosity > 0)
                            Console.WriteLine($"[ERROR] Could not load {file}");

                        Thread.Sleep(500);
                        continue;
                    }
                    //if (inferType == EdgeConstants.CLASSIFICATION_INFR) {
                    //    //미사용 부분
                    //    continue;
                    //}
                    
                    //-------------------------
                    // Segmentation
                    //-------------------------                    
                    using (var resized = new Mat()) {
                        Cv2.Resize(img, resized, new OpenCvSharp.Size(width, height), 0, 0, InterpolationFlags.Nearest);

                        string filteringFolder = Grabber1TestPath; 
                        if (!Directory.Exists(filteringFolder)) Directory.CreateDirectory(filteringFolder); // 폴더가 없으면 생성

                        string dPath = filteringFolder + "Resized.jpg"; // 이미지 축소 상태 확인 용도!
                        bool aaa = Cv2.ImWrite(dPath, resized); 
                        int maxCentroids = 128;
                        int centroidCount = maxCentroids;
                        IntPtr centroidBuf = Marshal.AllocHGlobal(sizeof(int) * maxCentroids);
                        byte isEdge = inferType == EdgeConstants.SEGMENTATION_WITH_CLASIFICATION ? (byte)'1' : (byte)'0';

                        using (var mask = new Mat((int)height, (int)width, MatType.CV_8UC1)) {
                            err = EdgeDL.EdgeDL_Inference_Segmentation(edgeHandle, resized.Data, centroidBuf, ref centroidCount,
                                    mask.Data, mask.Rows * mask.Cols, isEdge);

                            int cnt = 0;
                            if (Cv2.CountNonZero(mask) < 0) {
                                Console.WriteLine(ErrorMessages.GetMessage(err));
                                bResult = 2;
                                lbRstPoint.Text = "NG";

                                swTact.Stop();
                                TactTime = $"Tact : {swTact.Elapsed.TotalSeconds:F3} sec"; // $"Tact Time: {swTact.Elapsed.TotalMilliseconds:F1} ms";

                                //intput 이미지 그대로 출력.
                                if (pbxOrigImage.Image != null) {
                                    if (pbxOutImage.Image != null) {
                                        pbxOutImage.Image.Dispose();
                                        pbxOutImage.Image = null;
                                    }
                                    pbxOutImage.Image = (Image)pbxOrigImage.Image.Clone();
                                }

                                pbxOutImage.Invalidate();   // ★ [추가] Paint 이벤트를 강제로 호출하여 십자선을 다시 그림
                                Thread.Sleep(500);
                                continue;
                            } // 검사 결과 NG
                            else if (centroidCount == 0) {
                                bResult = 2;
                                lbRstPoint.Text = "NG";

                                swTact.Stop();
                                TactTime = $"Tact : {swTact.Elapsed.TotalSeconds:F3} sec"; // $"Tact Time: {swTact.Elapsed.TotalMilliseconds:F1} ms";

                                //intput 이미지 그대로 출력.
                                if (pbxOrigImage.Image != null) {
                                    if (pbxOutImage.Image != null) { 
                                        pbxOutImage.Image.Dispose();
                                        pbxOutImage.Image = null;
                                    }
                                    pbxOutImage.Image = (Image)pbxOrigImage.Image.Clone();
                                }

                                pbxOutImage.Invalidate();   // ★ [추가] Paint 이벤트를 강제로 호출하여 십자선을 다시 그림
                                Thread.Sleep(500);
                                continue;
                            }
                            else {
                                bResult = 1;
                                if (verbosity >= 1) {  // 닷넷 프레임 워크 버전이 낮아서 이걸로...
                                    int[] managedArray = new int[centroidCount];
                                    Marshal.Copy(centroidBuf, managedArray, 0, centroidCount);
                                    // Center 좌표값.
                                    double half_x = width / 2;
                                    double half_y = height / 2;
                                    // 결과를 담을 리스트/문자열 저장용 객체 생성
                                    List<string> xList = new List<string>();
                                    List<string> yList = new List<string>();
                                    List<string> xOffsetList = new List<string>();
                                    List<string> yOffsetList = new List<string>();
                                    List<string> returnXList = new List<string>();
                                    List<string> returnYList = new List<string>();

                                    for (int i = 0; i < managedArray.Length; i += 2) {
                                        cnt++;
                                        double x = managedArray[i];
                                        double y = managedArray[i + 1];
                                        Console.WriteLine($"{x}, {y}");

                                        // Offset 및 Scaling 계산
                                        double rtnX = x - half_x;
                                        double rtnY = y - half_y;
                                        double scaledX = rtnX * scaleX;
                                        double scaledY = rtnY * scaleY;

                                        // 리스트에 추가
                                        xList.Add(x.ToString());
                                        yList.Add(y.ToString());
                                        xOffsetList.Add(rtnX.ToString());
                                        yOffsetList.Add(rtnY.ToString());
                                        returnXList.Add(scaledX.ToString());
                                        returnYList.Add(scaledY.ToString());
                                    }

                                    // string.Join을 활용해 쉼표(,)로 연결된 문자열 생성
                                    string xPoint = string.Join(",", xList);
                                    string yPoint = string.Join(",", yList);
                                    string xOffset = string.Join(",", xOffsetList);
                                    string yOffset = string.Join(",", yOffsetList);
                                    returnX = string.Join(",", returnXList);
                                    returnY = string.Join(",", returnYList);


                                    string[] items_x = returnX.Split(',');
                                    string[] items_y = returnY.Split(',');
                                    if (items_x.Length > 1) {
                                        Occurrences = true; // 1개 이상이면.
                                        PitchX = Math.Round(double.Parse(items_x[0]) * resolution_x, 4);
                                        PitchY = Math.Round(double.Parse(items_y[0]) * resolution_y, 4);
                                    }
                                    else {
                                        PitchX = Math.Round(double.Parse(returnX) * resolution_x, 4);
                                        PitchY = Math.Round(double.Parse(returnY) * resolution_y, 4);
                                    }

                                    lbRstPoint.Text = $"OK [ COUNT:{cnt:D2} / X:{xPoint} / Y:{yPoint} ]\n" + '\n' +
                                                      $"Offset X:{xOffset} / Offset Y:{yOffset}\n" +
                                                      $"Return X:{returnX} / Return Y:{returnY}";

                                    // 닷넷 프레임 워크 최신 버전이면 이걸로...
                                    //unsafe {
                                    //    int* c = (int*)centroidBuf;
                                    //    for (int i = 0; i < centroidCount; i += 2)
                                    //        Console.WriteLine($"{Path.GetFileName(file)}, {c[i]}, {c[i + 1]}");
                                    //} 
                                } // 검사 결과 OK

                                if (verbosity >= 1 && retType != EdgeConstants.CENTROID) {
                                    Cv2.ImWrite(
                                    Path.Combine(outputFolder, Path.GetFileName(file)), mask); // 480 * 640 이미지 (필터링된 이미지) 
                                    Cv2.Resize(mask, resized, new OpenCvSharp.Size(sizeWidth, sizeHight), 0, 0, InterpolationFlags.Nearest); // 480 * 640 필터링된 이미지를 원복이미지 사이즈로 변경!
                                    dPath = filteringFolder + "FilteringImage.jpg";
                                    bool rtnCopy = Cv2.ImWrite(dPath, resized); // 필터링된 480*640 -> 원본 사이즈로 변환 이미지 확인 위해 복사.

                                    // 복사할 대상 폴더 경로. 
                                    string targetFolder = Grabber1OutImgPath;
                                    if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder); // 폴더가 없으면 생성
                                    pbxOutImage.Image?.Dispose();

                                    // 폴더 내 모든 파일 삭제 (초기화)
                                    DirectoryInfo di = new DirectoryInfo(targetFolder);
                                    foreach (FileInfo fi in di.GetFiles()) {
                                        fi.Delete();
                                    }

                                    rtnCopy = Cv2.ImWrite(targetFolder + "outImg.jpg", resized);

                                    dPath = filteringFolder + "Resized.jpg"; // 축소된 이미지
                                    var img2 = Cv2.ImRead(dPath, ImreadModes.Grayscale);
                                    var resized2 = new Mat();
                                    Cv2.Resize(img2, resized2, new OpenCvSharp.Size(sizeWidth, sizeHight), 0, 0, InterpolationFlags.Nearest); // 원복 축소한 이미지를 원복 이미지로 변경. (확인 용도)

                                    dPath = filteringFolder + "Restoration.jpg"; // 축소된 이미지 다시 원복 이미지 확인 위해 복사. restoration
                                    rtnCopy = Cv2.ImWrite(dPath, resized2);

                                    // 기존 이미지가 있다면 메모리 해제
                                    pbxOutImage.Image?.Dispose();
                                    pbxOutImage.Image = Image.FromFile(targetFolder + "outImg.jpg"); // 이미지 로드

                                    // 보기 좋게 비율 유지 설정
                                    pbxOutImage.SizeMode = PictureBoxSizeMode.Zoom;

                                    swTact.Stop();
                                    TactTime = $"Tact : {swTact.Elapsed.TotalSeconds:F3} sec"; // $"Tact Time: {swTact.Elapsed.TotalMilliseconds:F1} ms";
                                }
                            }
                            Marshal.FreeHGlobal(centroidBuf);
                        }

                        // 테스트용 대기 (UI 화면 확인용 200ms 지연)
                        int RefreshDelay = 500;
                        if (Occurrences) RefreshDelay = 1000;
                        Thread.Sleep(RefreshDelay);
                    }
                }
            }
        }

        // PictureBox가 다시 그려질 때 실행되는 이벤트.
        private void OutImage_Paint(object sender, PaintEventArgs e) {
            Graphics g = e.Graphics;
            if (cbCrossLine.Checked) {
                // PictureBox 중앙 좌표 계산
                int centerX = pbxOutImage.Width / 2;
                int centerY = pbxOutImage.Height / 2;

                // 1. 전체 화면을 관통하는 십자선
                g.DrawLine(crosshairPen, centerX, 0, centerX, pbxOutImage.Height); // 세로선
                g.DrawLine(crosshairPen, 0, centerY, pbxOutImage.Width, centerY);  // 가로선

                /* 
                // 2. 만약 중앙 근처에만 짧게 표시하고 싶다면 아래 주석을 사용하세요.
                // 십자선 길이를 조절하고 싶다면 사용 (전체 영역은 0부터 Width/Height까지)
                int lineLength = 20; // 중앙에서부터의 길이를 지정하려면 사용 (예: 20px)
                g.DrawLine(crosshairPen, centerX - lineLength, centerY, centerX + lineLength, centerY);
                g.DrawLine(crosshairPen, centerX, centerY - lineLength, centerX, centerY + lineLength);
                */
            } // 십자선 그리기.
            if (ChkSearchRoi.Checked) {
                _rectToDraw = new Rectangle();

                // 화면 정중앙 좌표 계산
                int centerX = pbxOutImage.Width / 2;
                int centerY = pbxOutImage.Height / 2;

                // 중앙을 기준으로 사각형의 좌상단(X, Y) 좌표 계산
                int rectWidth = (int)(double.Parse(txSearchWidth.Text) / scaleX);
                int rectHeight = (int)(double.Parse(txSearchHight.Text) / scaleY);

                int rectX = centerX - (rectWidth / 2);
                int rectY = centerY - (rectHeight / 2);

                // 사각형 영역 생성
                Rectangle centerRect = new Rectangle(rectX, rectY, rectWidth, rectHeight);
                // 붉은색, 두께 2px 펜으로 그리기
                using (Pen pen = new Pen(Color.Blue, 1)) {
                    g.DrawRectangle(pen, centerRect);
                }
            } // serach roi 그리기.

            // 결과에 따른 글자 색상 지정 (OK는 녹색/파란색, NG는 빨간색)
            Brush textBrush = bResult == 1 ? Brushes.Lime : Brushes.Red;
            string inspectionResult = bResult == 1 ? "OK" : "NG";
            if (Occurrences) {
                textBrush = Brushes.Yellow;
                inspectionResult = "OCCURRENCES";
            }
            if (bResult != 0) {
                // 폰트 설정 (폰트명, 크기, 스타일)
                using (Font font = new Font("Arial", 28, FontStyle.Bold))
                {
                    // 좌상단 여백 (x: 5, y: 5) 위치에 텍스트 그리기
                    g.DrawString(inspectionResult, font, textBrush, new PointF(3, 3));
                }
                if (bResult == 1) {
                    string point = "X:" + PitchX.ToString() + " / Y:" + PitchY.ToString();
                    using (Font font = new Font("Arial", 9, FontStyle.Regular)) {
                        g.DrawString(point, font, textBrush, new PointF(10, 55));
                    }

                    using (Font font = new Font("Arial", 8, FontStyle.Regular)) {
                        g.DrawString(TactTime, font, textBrush, new PointF(10, 70));
                    }
                }
            }
        }

        private void BTN_OPEN_IMAGE_Click(object sender, EventArgs e) {
            using (OpenFileDialog ofd = new OpenFileDialog()){
                // 1. 기본 설정
                ofd.Title = "이미지 불러오기";
                ofd.Filter = "JPG Files (*.jpg;*.jpeg)|*.jpg;*.jpeg|All Files (*.*)|*.*";

                // 2. 대화 상자 실행 및 확인 버튼 클릭 시
                if (ofd.ShowDialog() == DialogResult.OK) {
                    try {
                        // 기존 이미지가 있다면 메모리 해제
                        pbxOrigImage.Image?.Dispose();
                        pbxOrigImage.Image = Image.FromFile(ofd.FileName); // 이미지 로드

                        // 복사할 대상 폴더 경로. 
                        string targetFolder = Grabber1ImgPath;
                        if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder); // 폴더가 없으면 생성

                        // 폴더 내 모든 파일 삭제 (초기화)
                        DirectoryInfo di = new DirectoryInfo(targetFolder);
                        foreach (FileInfo file in di.GetFiles()) {
                            file.Delete();
                        }

                        // 파일 이름과 대상 경로 설정 후 복사.
                        string fileName = Path.GetFileName(ofd.FileName);
                        string destPath = Path.Combine(targetFolder, fileName);
                        File.Copy(ofd.FileName, destPath, true);
                        openPath = fileName;

                        // 보기 좋게 비율 유지 설정
                        pbxOrigImage.SizeMode = PictureBoxSizeMode.Zoom;
                        pbxOrigImage.Invalidate(); // ★ [추가] Paint 이벤트를 강제로 호출하여 십자선을 다시 그림
                    }
                    catch (Exception ex) {
                        MessageBox.Show("이미지를 읽을 수 없습니다: " + ex.Message);
                    }
                }
            }
        }

        public void RunTestImageFolder() {
            //// 1. 실행파일 경로 기준 'TestImage' 폴더 경로 조합
            //string testFolderPath = Path.Combine(Application.StartupPath, "TestImage");
            //if (!Directory.Exists(testFolderPath)) {
            //    MessageBox.Show($"폴더가 존재하지 않습니다:\n{testFolderPath}");
            //    goto StopEvent; //return;
            //} // 폴더 존재 여부 확인
            //
            //// 대소문자 구문 없이 .jpg, .jpeg, .png, .bmp 파일을 모두 탐색
            //string[] imageFiles = Directory.GetFiles(testFolderPath, "*.*", SearchOption.TopDirectoryOnly)
            //    .Where(file => file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
            //                   file.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
            //                   file.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
            //                   file.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
            //    .ToArray();

            if (runImageFiles.Length <= 0) {
                MessageBox.Show("폴더 내에 이미지 파일이 없습니다."); 
                goto StopEvent; //return;
            }
        AutoContinue:
            // 3. for문으로 이미지 반복 처리
            for (int i = imgCnt; i < runImageFiles.Length; i++) {
                imgCnt = i; // i >= runImageFiles.Length ? 0 : i + 1;
                string filePath = runImageFiles[i];

                try {
                    // [A] WinForms PictureBox에 로드 (기존 메모리 해제 필수)
                    pbxOrigImage.Image?.Dispose();

                    // File.OpenRead를 통해 파일 잠금(Lock) 없이 이미지 로드
                    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        pbxOrigImage.Image = Image.FromStream(stream);
                    }
                    pbxOrigImage.SizeMode = PictureBoxSizeMode.Zoom;

                    // 복사할 대상 폴더 경로. 
                    string targetFolder = Grabber1ImgPath;
                    if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder); // 폴더가 없으면 생성

                    // 폴더 내 모든 파일 삭제 (초기화)
                    DirectoryInfo di = new DirectoryInfo(targetFolder);
                    foreach (FileInfo file in di.GetFiles()) {
                        file.Delete();
                    }

                    // 파일 이름과 대상 경로 설정 후 복사.
                    string fileName = Path.GetFileName(filePath);
                    string destPath = Path.Combine(targetFolder, fileName);
                    File.Copy(filePath, destPath, true);
                    openPath = fileName;

                    // UI 강제 갱신 ★ (핵심)
                    pbxOrigImage.Invalidate(); // or Refresh()
                    pbxOrigImage.Update();     // 강제로 즉시 그리기 명령 수행
                    Application.DoEvents();    // UI 메시지 큐 즉시 처리 (화면 갱신)
                }
                catch (Exception ex) {
                    Console.WriteLine($"파일 처리 중 오류 발생 ({filePath}): {ex.Message}");
                }
                RunAIEngine();
                Thread.Sleep(50);

                if (bStop) goto StopEvent;
                if (!ChkAutoRun.Checked) goto NextEvent;
            }
            if (ChkAutoRun.Checked) {
                imgCnt = 0;
                goto AutoContinue;
            }
        StopEvent:
            AutoRun = 0;
            button2_Click(this, EventArgs.Empty);
        NextEvent:
            return;
        }

        private void tmr_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            lbTime.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            lbImgCnt.Text = imgCnt.ToString("000");
            if (AutoRun == 0) lbStatus.Text = "STOP";
            if (AutoRun == 1) lbStatus.Text = "RUN";
            if (AutoRun == 2) lbStatus.Text = "CONTINUE";
            lbStatus.ForeColor = AutoRun == 1 || AutoRun == 2 ? Color.Lime : Color.Black;
            ChkAutoRun.Enabled = AutoRun == 1 || AutoRun == 2 ? false :  true;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bStop = AutoRun == 1 ? true : false;
            if (!bStop) {
                AutoRun = 0;
                btBefore.Enabled = false;
                btNext.Enabled = false;
            }
            btRun.Enabled = true;
            btStop.Enabled = false;    
        }


        private void btNext_Click(object sender, EventArgs e)
        {
            imgCnt = imgCnt >= runImageFiles.Length ? imgCnt : imgCnt + 1;
            RunTestImageFolder();
        }

        private void btBefore_Click(object sender, EventArgs e)
        {
            imgCnt = imgCnt <= 0 ? 0 : imgCnt - 1;
            RunTestImageFolder();
        }

        private void btRun_Click(object sender, EventArgs e) {
            InfoImage();

            // 1. 실행파일 경로 기준 'TestImage' 폴더 경로 조합
            string testFolderPath = Path.Combine(Application.StartupPath, "TestImage");
            if (!Directory.Exists(testFolderPath)) {
                MessageBox.Show($"폴더가 존재하지 않습니다:\n{testFolderPath}");
                return;
            } // 폴더 존재 여부 확인

            // 대소문자 구문 없이 .jpg, .jpeg, .png, .bmp 파일을 모두 탐색
            //string[] imageFiles
            runImageFiles = Directory.GetFiles(testFolderPath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(file => file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                               file.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                               file.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                               file.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            imgCnt = 0;
            bStop = false;

            AutoRun = ChkAutoRun.Checked ? 1 : 2; 
            btRun.Enabled = false;
            btStop.Enabled = true;
            btNext.Enabled = !ChkAutoRun.Checked;
            btBefore.Enabled = !ChkAutoRun.Checked;

            RunTestImageFolder();
        }

        private void OrigImage_Paint(object sender, PaintEventArgs e) {
            Graphics g = e.Graphics;

            if (cbCrossLine.Checked) {
                // PictureBox 중앙 좌표 계산
                int centerX = pbxOrigImage.Width / 2;
                int centerY = pbxOrigImage.Height / 2;

                // 1. 전체 화면을 관통하는 십자선
                g.DrawLine(crosshairPen, centerX, 0, centerX, pbxOrigImage.Height); // 세로선
                g.DrawLine(crosshairPen, 0, centerY, pbxOrigImage.Width, centerY);  // 가로선

                /* 
                // 2. 만약 중앙 근처에만 짧게 표시하고 싶다면 아래 주석을 사용하세요.
                // 십자선 길이를 조절하고 싶다면 사용 (전체 영역은 0부터 Width/Height까지)
                int lineLength = 20; // 중앙에서부터의 길이를 지정하려면 사용 (예: 20px)
                g.DrawLine(crosshairPen, centerX - lineLength, centerY, centerX + lineLength, centerY);
                g.DrawLine(crosshairPen, centerX, centerY - lineLength, centerX, centerY + lineLength);
                */
            }

            //openPath
            Brush textBrush = Brushes.Blue;
            using (Font font = new Font("Arial", 9, FontStyle.Bold))
            {
                g.DrawString(openPath, font, textBrush, new PointF(5, 5));
            }

        }
    }
}
