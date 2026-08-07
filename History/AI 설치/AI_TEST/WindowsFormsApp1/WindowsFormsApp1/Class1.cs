using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace WindowsFormsApp1
{
    public enum ErrorCode : byte
        {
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

        public static class ErrorMessages
        {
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


            public static string GetMessage(ErrorCode code)
            {
                return Map.TryGetValue(code, out var msg)
                ? msg
                : "Unknown error";
            }
        }


        internal static class EdgeDL
        {           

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
        static class EdgeConstants
        {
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
   }
