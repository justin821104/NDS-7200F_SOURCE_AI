using HalconDotNet;
using LIB_.DEFINE;
using Object;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace NDS_7200E.VISION
{
    public enum ErrorCode : byte {
        Inference_success = 0,
        Model_Download_failed = 1,
        Model_Load_failed = 2,
        Model_Inference_failed = 3,
        Model_downloaded = 4,
        Model_loaded = 5,
        Model_updated = 6,
        Input_img_shape_wrong = 7,
        Input_img_shape_correct = 8,
        Inference_done = 9,
        Input_Type_wrong = 10,
        Model_path_Invalid = 11,
        Postprocessing_Done = 12,
        Infer_type_wrong = 13,
        Image_waiting = 14,
        tcp_socket_timeout = 15
    }

    public static class ErrorMessages {
        public static readonly Dictionary<ErrorCode, string> Map =
            new Dictionary<ErrorCode, string>
            {
             { ErrorCode.Model_Download_failed, "Model download failed" },
             { ErrorCode.Model_Load_failed,  "Model load failed" },
             { ErrorCode.Model_Inference_failed, "Model inference failed" },
             { ErrorCode.Model_downloaded, "Failed in model Loading but Model downloaded success" },
             { ErrorCode.Model_loaded,"Failed in Model inference but Model loaded success" },
             { ErrorCode.Model_updated,"Model replaced" },
             { ErrorCode.Input_img_shape_wrong, "Input image shape wrong" },
             { ErrorCode.Input_img_shape_correct, "Input image shape correct" },
             { ErrorCode.Inference_done,     "Inference done" },
             { ErrorCode.Postprocessing_Done, "Postprocessing done" },
             { ErrorCode.Inference_success, "Inference success status" },
             { ErrorCode.Input_Type_wrong, "Input type wrong"},
             { ErrorCode.Model_path_Invalid,"model path is incorrect...!!!" },
             { ErrorCode.Infer_type_wrong, "model inference type is incorrect...!!!" },
             { ErrorCode.Image_waiting, "Batch image waiting..." },
             { ErrorCode.tcp_socket_timeout, "TCP socket timeout..."}
            };

        public static string GetMessage(ErrorCode code) {
            return Map.TryGetValue(code, out var msg) ? msg : "Unknown error";
        }
    }

    internal static class EdgeDL {
        const string DLL = "EdgeDLL.dll";
        // ============================
        // Create / Destroy
        // ============================
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern IntPtr EdgeDL_Create(
            string ip,
            ushort port,
            byte infer_type,
            byte ret_type,
            byte channels,
            uint height,
            uint width,
            byte batch,
            uint tcp_timeout_ms
        );
        //Inference 혹은 ModelUpdate에 활용하기 위한 객체 생성자
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void EdgeDL_Destroy(IntPtr handle);
        // ============================
        // Inference
        // ============================
        //예시에서는instance를 한 개만 생성하지만 TBSC에 대하여
        //하나, SmallChip에 대하여 하나 총 두개를 각각의 config.ini
        //에맞게생성해서활용해주시면될거같습니다.
        //더이상해당객체가필요없어질때호출할파괴자
        // Segmentation
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern ErrorCode EdgeDL_Inference_Segmentation(
                IntPtr handle,
                IntPtr imageBuffer,
                IntPtr centroidBuffer,
                ref int centroidCount,
                IntPtr maskBuffer,
                int maskBufferSize,
                byte isEdge
            );
        //Code example(EdgeAI.cs)

        // Segmentation
        //[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        //public static extern ErrorCode EdgeDL_Inference_Segmentation(
        //IntPtr handle,
        //IntPtr imageBuffer,
        //IntPtr centroidBuffer,
        //ref int centroidCount,
        //IntPtr maskBuffer,
        //int maskBufferSize,
        //byte isEdge
        //);
        //EdgeDL_Create로 생성한 객체를 활용하여
        //Inference를 하기 위한 함수
        //해당코드사용X

        // ============================
        // Model update
        // ============================
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern ErrorCode EdgeDL_ModelUpdate(
        IntPtr handle,
        string modelPath,
        byte inferType
        );

        //EdgeDL_Create로 생성한 객체를 활용하여
        //Model Update를 하기 위한 함수
        // ============================
        // Error
        // ============================
        //[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        //public static extern IntPtr EdgeDL_GetError(byte errorCode);

    }

    static class EdgeConstants {
        public const byte SEGMENTATION_INFR = (byte)'0';
        public const byte CLASSIFICATION_INFR = (byte)'1';
        public const byte SEGMENTATION_WITH_CLASIFICATION = (byte)'2';
        public const byte CENTROID = (byte)'0';
        public const byte MODEL_UPDATE = (byte)'M';
        public const byte INFERENCE = (byte)'I';
    }

    //[StructLayout(LayoutKind.Sequential)]
    //public unsafe struct ClassificationRet
    //{
    //    public uint predict_id;
    //    public uint probability_count;
    //    public fixed float probabilities[10];
    //}

    //internal class _EdgeAI
    //{
    //}


    public class AIEngine
    {
        public static int verbosity;
        public static byte inferType;
        public static byte retType;
        public static byte channels;
        public static uint height;
        public static uint width;
        public static byte batch;
        public static uint tcp_timeout_ms;
        public static byte input_type;
        public static string model_path = "";
        public static string Grabber1IP = "127.0.0.1";
        public static uint Grabber1Port = 100;
        public static string Grabber1ImgPath = @"D:\grabber1\";
        public static IntPtr edge = IntPtr.Zero;

        public static string Grabber1TestPath = @"D:\grabber1_test\";
        public static string Grabber1OutImgPath = @"D:\grabber1_out\";

        public static int GrabResult = 0; // 0:null, 1:ok, 2:ng
        public static bool Occurrences = false; //1개 이상 감지시 true
        

        public static bool Ini(bool first = false) {
            if (first) {
                if (!Directory.Exists(Grabber1ImgPath)) Directory.CreateDirectory(Grabber1ImgPath);
                if (!Directory.Exists(Grabber1TestPath)) Directory.CreateDirectory(Grabber1TestPath);
                if (!Directory.Exists(Grabber1OutImgPath)) Directory.CreateDirectory(Grabber1OutImgPath);
            }

            bool rtnBit = PATH_.CheckAIPara();
            if (rtnBit) {
                classIniControl ini = new classIniControl(PATH_.AIPara);
                verbosity = ini.ReadInteger("Log", "verbosity", 0);
                string aaa = ini.ReadString("Task_type", "infer_type", "0"); // 케릭터파일
                inferType = (byte)aaa[0];
                string bbb = ini.ReadString("Output", "ret_type", "0");
                retType = (byte)bbb[0];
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
            return rtnBit;
        }

        public static bool SaveInputImage(int cam, int ch) {
            if (CMC.Is[CMC.UseAI] == (int)eUSE.Use && cam == (int)eCAM.Mapping) {
                string targetFolder = Grabber1ImgPath;
                if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder); // 폴더가 없으면 생성
                                                                                              // 폴더 내 모든 파일 삭제 (초기화)
                DirectoryInfo di = new DirectoryInfo(targetFolder);
                foreach (FileInfo file in di.GetFiles()) {
                    file.Delete();
                }
                string savePath = targetFolder + "InputImage.jpg";
                HOperatorSet.WriteImage(VISION_.GrabImage[cam], "jpg", 0, savePath); 
                EdgeDL_Create(cam, ch);
            }
            return true;
        }

        public static bool EdgeDL_Create(int cam, int ch) {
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
                //Console.WriteLine("EdgeDL_Createfailed");
                CE.On(CE.emsEdgeDL_CreateFiled, 300);
                return false;
            }

            if (input_type == EdgeConstants.MODEL_UPDATE) {
                ErrorCode ret = EdgeDL.EdgeDL_ModelUpdate(edge, model_path, EdgeConstants.MODEL_UPDATE);
                Console.WriteLine("Model_updatereturncode:" + ret.ToString());
                Console.WriteLine("Itmaytakeextrafewminutesforenginecreation.\nDuringthattime, servermay notrespond.");
                
                string warningMessage = "Model_updatereturncode:" + ret.ToString();
                if (DATA_.MCLanguage == (int)eLanguage.Korea)   CStr.Is[CStr.Warn] = "AI엔진 모델 업데이트 진행 비트 활성화 되어 AI엔진 상태 확인 후 다시 진행 하셔야 합니다. " + ETC.CrLf + warningMessage;
                else                                            CStr.Is[CStr.Warn] = "THE AI ENGINE MODEL UPDATE BIT IS ACTIVATED." + ETC.CrLf + warningMessage;

                return false;
            }

            bool rtnImage = ProcessImages(cam, inferType, Grabber1ImgPath, "grabber1-out",
                edge,
                verbosity, retType, height, width, batch, ch);
            EdgeDL.EdgeDL_Destroy(edge);
            return rtnImage;
        }

        public static bool ProcessImages(int cam, byte inferType, string imgPath, string outputFolder, 
                                            IntPtr edgeHandle, 
                                            int verbosity, byte retType, uint height, uint width, uint batch, int ch) {
            Directory.CreateDirectory(/*outputFolder*/Grabber1OutImgPath);
            //int sizeWidth = (int)VISION_.Data[cam].FovX;
            //int sizeHight = (int)VISION_.Data[cam].FovY;
            int sizeWidth = (int)VISION_.Data[cam].ImageWidth;
            int sizeHeight = (int)VISION_.Data[cam].ImageHeight;
            double scale_X = sizeWidth / width;
            double scale_Y = sizeHeight / height;

            CBit.Is[CBit.AiMarkPitchMove] = false;
            GrabResult = 0;
            Occurrences = false;
            //imgpath 폴더 안에 아무것도 없으면 에러!
            if (Directory.Exists(imgPath)) {
                string[] files = Directory.GetFiles(imgPath);
                if (files.Length > 0) { } // 파일 존재함.
                else {
                    CE.On(CE.emsNotInputImageFile, 300);
                    return false;
                } //  파일 없음.
            } //폴더 존재 확인
            else {
                CE.On(CE.emsNotInputImageFolder, 300);
                return false;
            } // 폴더 없음.


            foreach (var file in Directory.GetFiles(imgPath)) {
                ErrorCode err = ErrorCode.Inference_success;
                var img = Cv2.ImRead(file, ImreadModes.Grayscale);
                {
                    if (img.Empty()) {
                        if (verbosity > 0) { 
                            Console.WriteLine($"[ERROR] Could not load {file}");
                            CE.On(CE.emsNotInputImageFile, 300);
                            return false;
                        }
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
                            if (Cv2.CountNonZero(mask) <= 0) { //<=
                                GrabResult = 2;
                                Console.WriteLine(ErrorMessages.GetMessage(err));
                                continue;
                            } // 이미지 필터링 못함.
                            else {
                                if (verbosity >= 1) {
                                    GrabResult = 1;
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

                                    // 닷넷 프레임 워크 최신 버전이면 이걸로...
                                    //unsafe {
                                    //    int* c = (int*)centroidBuf;
                                    //    for (int i = 0; i < centroidCount; i += 2)
                                    //        Console.WriteLine($"{Path.GetFileName(file)}, {c[i]}, {c[i + 1]}");
                                    //}

                                    // 닷넷 프레임 워크 버전이 낮아서 이걸로...
                                    int[] managedArray = new int[centroidCount];
                                    Marshal.Copy(centroidBuf, managedArray, 0, centroidCount);
                                    for (int i = 0; i < managedArray.Length; i += 2) {
                                        cnt++;
                                        Console.WriteLine($"{managedArray[i]}, {managedArray[i + 1]}");
                                        double x = managedArray[i];
                                        double y = managedArray[i + 1];
                                        Console.WriteLine($"{x}, {y}");

                                        // Offset 및 Scaling 계산
                                        double rtnX = x - half_x;
                                        double rtnY = y - half_y;
                                        double scaledX = rtnX * scale_X;
                                        double scaledY = rtnY * scale_Y;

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
                                    string xOffset = string.Join(",", xOffsetList); // ai engine image size center point를 중심으로 x옵셋
                                    string yOffset = string.Join(",", yOffsetList); // ai engine image size center point를 중심으로 y옵셋
                                    string returnX = string.Join(",", returnXList); // machine cam size center  point를 중심으로 x옵셋
                                    string returnY = string.Join(",", returnYList); // machine cam size center  point를 중심으로 y옵셋
                                    string[] items_x = returnX.Split(',');
                                    string[] items_y = returnY.Split(',');


                                    if (items_x.Length > 1) {
                                        Occurrences = true; // 1개 이상이면.
                                        CDbl.Is[CDbl.AiMarkCenterPixel_X] = Math.Round(double.Parse(items_x[0]), 3);
                                        CDbl.Is[CDbl.AiMarkCenterPixel_Y] = Math.Round(double.Parse(items_y[0]), 3);
                                    }
                                    else {
                                        if (returnX == "" || returnY == "") goto passNotReturnValue;
                                        CDbl.Is[CDbl.AiMarkCenterPixel_X] = Math.Round(double.Parse(returnX), 3);
                                        CDbl.Is[CDbl.AiMarkCenterPixel_Y] = Math.Round(double.Parse(returnY), 3);
                                    }
                                    CBit.Is[CBit.AiMarkPitchMove] = IsMarkOutSide(cam, ch);

                                    double resolution_x = VISION_.Data[cam].FovX / VISION_.Data[cam].ImageWidth;
                                    double resolution_y = VISION_.Data[cam].FovY / VISION_.Data[cam].ImageHeight;
                                    CDbl.Is[CDbl.AiMarkCenter_X] = Math.Round(CDbl.Is[CDbl.AiMarkCenterPixel_X] * resolution_x, 4);
                                    CDbl.Is[CDbl.AiMarkCenter_Y] = Math.Round(CDbl.Is[CDbl.AiMarkCenterPixel_Y] * resolution_y, 4);
                                }
                            passNotReturnValue:
                                if (verbosity >= 1 && retType != EdgeConstants.CENTROID) {

                                    Cv2.ImWrite(
                                    Path.Combine(outputFolder, Path.GetFileName(file)), mask); // 480 * 640 이미지 (필터링된 이미지) 
                                    Cv2.Resize(mask, resized, new OpenCvSharp.Size(sizeWidth, sizeHeight), 0, 0, InterpolationFlags.Nearest); // 480 * 640 필터링된 이미지를 원복이미지 사이즈로 변경!
                                    dPath = filteringFolder + "FilteringImage.jpg";
                                    bool rtnCopy = Cv2.ImWrite(dPath, resized); // 필터링된 480*640 -> 원본 사이즈로 변환 이미지 확인 위해 복사.

                                    // 복사할 대상 폴더 경로. 
                                    string targetFolder = Grabber1OutImgPath;
                                    if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder); // 폴더가 없으면 생성
                                    //pbxOutImage.Image?.Dispose();

                                    // 폴더 내 모든 파일 삭제 (초기화)
                                    DirectoryInfo di = new DirectoryInfo(targetFolder);
                                    foreach (FileInfo fi in di.GetFiles()) {
                                        fi.Delete();
                                    }

                                    rtnCopy = Cv2.ImWrite(targetFolder + "outImg.jpg", resized);

                                    dPath = filteringFolder + "Resized.jpg"; // 축소된 이미지
                                    var img2 = Cv2.ImRead(dPath, ImreadModes.Grayscale);
                                    var resized2 = new Mat();
                                    Cv2.Resize(img2, resized2, new OpenCvSharp.Size(sizeWidth, sizeHeight), 0, 0, InterpolationFlags.Nearest); // 원복 축소한 이미지를 원복 이미지로 변경. (확인 용도)

                                    dPath = filteringFolder + "Restoration.jpg"; // 축소된 이미지 다시 원복 이미지 확인 위해 복사. restoration
                                    rtnCopy = Cv2.ImWrite(dPath, resized2);


                                    // 기존 이미지가 있다면 메모리 해제
                                    //pbxOutImage.Image?.Dispose();
                                    //pbxOutImage.Image = Image.FromFile(targetFolder + "outImg.jpg"); // 이미지 로드

                                    // 보기 좋게 비율 유지 설정
                                    //pbxOutImage.SizeMode = PictureBoxSizeMode.Zoom;


                                    // 입력 이미지(필터링 이미지) 폴더 내 모든 파일 삭제 (초기화) - 만약에 동일 이미지 다시 검사할 수 있을거 같아서 추가함.
                                    DirectoryInfo inputImg = new DirectoryInfo(imgPath);
                                    foreach (FileInfo InputFile in inputImg.GetFiles()) {
                                        InputFile.Delete();
                                    }

                                    //할콘 이미지 버퍼에 넣어야 함.!
                                    byte[] buf = new byte[resized.Rows * resized.Cols];
                                    Marshal.Copy(resized.Data, buf, 0, buf.Length);

                                    IntPtr ptr = Marshal.AllocHGlobal(buf.Length);

                                    try {
                                        Marshal.Copy(buf, 0, ptr, buf.Length);

                                        HObject hoImage;
                                        HOperatorSet.GenImage1(out hoImage, "byte", resized.Width, resized.Height,ptr);
                                        int inumber = (int)eCAM.Mapping;
                                        VISION_.GrabImage[inumber] = hoImage;

                                        if (VISION_.Data[inumber].WindowsHandle != null) {
                                            CamProcess.Set_Disp_Image(eCAM.Mapping);
                                        }
                                    }
                                    finally {
                                        Marshal.FreeHGlobal(ptr);
                                    }
                                }
                            }
                            Marshal.FreeHGlobal(centroidBuf);
                        }
                    }
                }
            }
            return true;
        }

        public static bool IsMarkOutSide(int cam, int ch)
        {
            if (CMC.Is[CMC.UseAI_SideMarkCheck] == (int)eUSE.NotUse) return false;

            int fovX = (int)VISION_.Data[cam].ImageWidth;
            int fovY = (int)VISION_.Data[cam].ImageHeight;
            int markRoiX = (int)CMD.Is[CMD.MappingCamMarkRoiW + ch];
            int markRoiY = (int)CMD.Is[CMD.MappingCamMarkRoiH + ch];
            int searchRoiX = (int)CMD.Is[CMD.MappingCamSearchRoiW + ch];
            int searchRoiY = (int)CMD.Is[CMD.MappingCamSearchRoiH + ch];
            int offsetPixel = (int)CMC.Is[CMC.AI_SideMarkCheckPixel];

            //full image에서 확인 
            int limitX = (int)(fovX / 2) - (int)((markRoiX / 2) + offsetPixel);
            int limitY = (int)(fovY / 2) - (int)((markRoiY / 2) + offsetPixel);
            //search roi에서 확인 
            limitX = (int)(searchRoiX / 2) - (int)((markRoiX / 2) + offsetPixel);
            limitY = (int)(searchRoiY / 2) - (int)((markRoiY / 2) + offsetPixel);

            return Math.Abs(CDbl.Is[CDbl.AiMarkCenterPixel_X]) > limitX || Math.Abs(CDbl.Is[CDbl.AiMarkCenterPixel_Y]) > limitY;
        }
    }

    public class classIniControl {
        private string _Filename;
        #region Win API (DLL)
        // ---- ini 파일 의 읽고 쓰기를 위한 API 함수 선언 ----
        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(    // ini Read 함수
                    string section,
                    string key,
                    string def,
                    StringBuilder retVal,
                    int size,
                    string filePath);
        [DllImport("kernel32.dll")]
        private static extern long WritePrivateProfileString(  // ini Write 함수
                    string section,
                    string key,
                    string val,
                    string filePath);
        #endregion

        public classIniControl(string fname) {
            _Filename = fname;
        }

        #region 쓰기 읽기 함수들..(Read??? , Write???)
        /// string 쓰기
        public void WriteString(string section, string key, string value) {
            WritePrivateProfileString(section, key, value, _Filename);
        }
        /// string 읽어 오기
        public String ReadString(string section, string key, string defvalue) {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue, temp, 255, _Filename);
            return temp.ToString();
        }

        /// integer 쓰기
        public void WriteInteger(string section, string key, int value) {
            WritePrivateProfileString(section, key, value.ToString(), _Filename);
        }

        /// integer 읽어 오기
        public int ReadInteger(string section, string key, int defvalue) {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue.ToString(), temp, 255, _Filename);
            try {
                return int.Parse(temp.ToString());
            }
            catch {
                return defvalue;
            }
        }

        /// bool 쓰기
        public void WriteBoolean(string section, string key, bool Value) {
            WritePrivateProfileString(section, key, Value.ToString(), _Filename);
        }

        /// Boolean 읽어 오기
        public Boolean ReadBoolean(string section, string key, bool defvalue) {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue.ToString(), temp, 255, _Filename);
            try {
                return bool.Parse(temp.ToString());
            }
            catch {
                return defvalue;
            }
        }

        /// Float 쓰기
        public void WriteDouble(string section, string key, double Value) {
            WritePrivateProfileString(section, key, Value.ToString(), _Filename);
        }

        /// Float 읽어 오기
        public double ReadDouble(string section, string key, double defvalue) {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(section, key, defvalue.ToString(), temp, 255, _Filename);
            try {
                return double.Parse(temp.ToString());
            }
            catch {
                return defvalue;
            }
        }
        #endregion //쓰기 읽기 함수들 끝

        #region  Property

        public string FileName {
            get { return _Filename; }
            set { _Filename = value; }
        }
        #endregion
    }
}
