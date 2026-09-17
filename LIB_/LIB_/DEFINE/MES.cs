using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LIB_.DEFINE
{
    //======================================================
    public enum EquipmentState : int { Run = 1, Idle = 2, Stop = 3, Down = 4 }
    public enum RMS : int { Off = 0, On = 1 }
    public enum EES : int { Off = 0, On = 1 }
    public enum SubEquipmentID : int { MainEquipment = 0, SubEquipment = 1 }
    public enum ControlType : int { Stop = 0, Start = 1 }
    //======================================================
    public enum KitDekit : int { Dekit = 0, Kit = 1 }
    public enum UpperLower : int { Lower = 0, Upper = 1 }
    public enum HMIProgram : int { Off = 0, On = 1 }
    public enum AlarmCode : int { Clear = 0, Occur = 1 }
    //======================================================
    public enum ProductType : int { Product = 1, PreProduct = 2 }
    public enum ControlState : int { Offline = 0, Manual = 1, TrackIn = 2,  /*rmson,RMSON,remote*/Remote = 3 }
    //===============================================

    public class CMES
    {
        public static FileInfo fi = new FileInfo(Application.ExecutablePath);

        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(String section, String key, String def, StringBuilder retVal, int size, String filePath); // GetIniValue 를 위해
        public static String GetIniValue(String Section, String Key, String iniPath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(Section, Key, "", temp, 255, iniPath);
            return temp.ToString();
        }

        [DllImport("kernel32.dll")]
        private static extern long WritePrivateProfileString(String section, String key, String val, String filePath); // SetIniValue를 위해
        public static void SetIniValue(String Section, String Key, String Value, String iniPath)
        {
            WritePrivateProfileString(Section, Key, Value, iniPath);
        }

        public static bool bConnected = false;
        public static string m_szModelName;
        public static string m_szSoftRev;
        public static uint m_nTimeFormat;   // 0, 1

        public static uint m_nIdleTime;
        public static uint m_nTraceAdd;

        public const string m_strMexp = "S02F41";

        public static EcidValue_ ecvalue; //HSMS PARAM (ECID VARIABLES)
        public static SvidValue_ svvalue; //PARAM (SVID VARIABLES)
        public static CPValue_ cpvalue;

        public static bool bProductMode;

        public static uint m_nEqState;
        ////////////Control State/////////
        public static uint m_nControlState;
        public static uint m_nPrevControlState;
        public static uint m_nDefaultControlState;
        public static uint m_nRequestControl;

        public static string ErrID;
        public static bool bErrName;
        public static bool bErrReset;

        public static string FDCList = string.Empty;

        // 레스피
        public static bool bExistGroup = false;
        public static bool bExistRecipe = false;
        public static string m_GetPpid = "";
        public static string m_strCurrentRecipe;

        public static string m_strCenterOffsetLotId;
        public static string m_strReadLotId = "";
        public static uint m_bSelectedRecipe;

        public static string m_strProductModel;
        public static string m_strPpId;

        public static string strPPID, strLOTID, strCSTID, strPORTID, strReasonCode, strMapInfo;
        public static string strCancelReason;
    }

    public class ECID
    {
        public const int ESTABLISH_TIMEOUT = 3000;

        public const int PORT_ID = 3001;
        public const int DEVICEID = 3002;

        public const int T3 = 3003;
        public const int T5 = 3005;
        public const int T6 = 3006;
        public const int T7 = 3007;
        public const int T8 = 3008;

        public const int LINKTEST = 3009;
        public const int RETRY = 3010;

        public const int CONVERSATION_TIMEOUT = 3011;

        public const int DEFAULT_COMM_STATE = 3013;
        public const int DEFAULT_CONTROL_STATE = 3012;

        //=================================================
        public const string HSMS = "HSMS";
        public const string HSMS_PORT = "PORT";
        public const string HSMS_DEVICEID = "DEVICEID";
        public const string HSMS_LINKTEST = "LINKTEST";
        public const string HSMS_RETRY = "RETRY";
        public const string HSMS_T3 = "T3";
        public const string HSMS_T5 = "T5";
        public const string HSMS_T6 = "T6";
        public const string HSMS_T7 = "T7";
        public const string HSMS_T8 = "T8";
    }
    public struct EcidValue_
    {
        public uint m_nDeviceID;
        public uint m_nRetry;
        public uint m_nLinkInterval;
        public uint m_nPort;
        public uint m_nT3;
        public uint m_nT5;
        public uint m_nT6;
        public uint m_nT7;
        public uint m_nT8;
        public uint m_nCTTime;
        public string m_strIP;
        public string m_strMODE;
        public uint m_nIdleTime;

        public uint m_nTraceAdd;

        public uint m_nTimeFormat; // 0, 1
        public uint m_nDefaultCommState;
        public uint m_nCommReqeustTimeout;
    }

    public class SVID
    {
        public const int online_state       = 1;  // communicaition state
        public const int ees_mode           = 2;
        public const int equipment_state    = 3;  // process state - 1.run 2.idle, 3.stop(작업자 정지), 4.subber stop(알람 정지)
        public const int userid             = 4;  // 작업자 사번
        public const int lotid              = 5;
        public const int product_model      = 6;  // 기종 정보 (rcmd : pp-select, cpname : productmode 정보)

        public const int recipeid           = 11;
        public const int current_recipeid   = 12; // 현재 설비 레스피

        public const int materialid_1       = 21; // 브레이드1 id 
        public const int materialid_2       = 22; // 블레이드2 id
        public const int materialid_kit     = 23;
        public const int materialid_dekit   = 24;

        public const int materialid_1_count = 31; // 스핀들1 가공 카운터
        public const int materialid_2_count = 32; // 스핀들2 가공 카운터
        public const int lossstate          = 33; // LOSS 보고
        public const int production_type    = 34; // 1.양산 2.시양산
        public const int bar_process_lotid  = 35; // BAR INDEX ?? 투입 개수??

        public const int dcol_id            = 200;  // st 고정
        public const int dcol_value         = 201;  // (bar당 칩수 * 1000) / 배출 시간 , 소수점 4자리까지 
        public const int dcol_type          = 398;  // cycle time

        public const int clock              = 1012;

        public const int sp1_current        = 2000; // 현재 RPM
        public const int sp2_current        = 2001;
        public const int drive_air          = 2002; // 에어 값
        public const int blow_air1          = 2003;
        public const int blow_air2          = 2004;
        public const int spindle_air        = 2005;
        public const int work_vacuum        = 2006; // 제품 진공 값
        public const int clean_vacuum       = 2007;
        public const int sp1_water_cooling  = 2008; //
        public const int sp1_water_cutting  = 2009;

        public const int sp2_water_cooling  = 2011;
        public const int sp2_water_cutting  = 2012;

        public const int water_curtain      = 2014;
        public const int cleaner_spin_nozzle = 2015;

        public const int water_nc_nozzle1 = 2017;
        public const int water_nc_nozzle2 = 2018;

        public const int torque_x1 = 2023;
        public const int torque_y1 = 2024;
        public const int torque_y2 = 2025;
        public const int torque_z1 = 2026;
        public const int torque_z2 = 2027;
        public const int torque_x2 = 2028;

        //================ DCOL SVID =========================================
        public const int blade_sp1_id = 3000;
        public const int blade_sp2_id = 3001;

        public const int spindle_rpm1 = 3002;
        public const int spindle_rpm2 = 3003;
        public const int blade_height1 = 3004;
        public const int blade_height2 = 3005;
        public const int exposure1 = 3006;
        public const int exposure2 = 3007;
        public const int life_count1 = 3008;
        public const int life_count2 = 3009;
        public const int life_length1 = 3010;
        public const int life_length2 = 3011;
        public const int cooling_water_mileage1 = 3050;
        public const int cooling_water_mileage2 = 3051;

        public static void IniValue()
        {
            CMES.svvalue.userid = "";
            CMES.svvalue.username = "";
            CMES.svvalue.lotid = "";
            CMES.svvalue.product_model = "";
            CMES.svvalue.recipeid = "";
            CMES.svvalue.materialid_1 = "";
            CMES.svvalue.materialid_2 = "";

            CMES.svvalue.materialid_kit = "";
            CMES.svvalue.materialid_dekit = "";

            CMES.svvalue.materialid_1_count = "";
            CMES.svvalue.materialid_2_count = "";
            CMES.svvalue.lossstate = "";
            CMES.svvalue.production_type = "";
        }
    }
    public struct SvidValue_
    {
        public string online_state;
        public string ees_mode;
        public string equipment_state;
        public string userid;
        public string username;
        public string lotid;
        public string product_model;
        public string recipeid;
        public string materialid_1;
        public string materialid_2;

        public string materialid_kit;
        public string materialid_dekit;

        public string materialid_1_count;
        public string materialid_2_count;
        public string lossstate;
        public string production_type;

        public string clock;


        //================ DCOL SVID =========================================
        public string blade_sp1_id;
        public string spindle_rpm1;
        public string spindle_rpm2;
        public string blade_height1;
        public string blade_sp2_id;
        public string blade_height2;
        public string exposure1;
        public string exposure2;
        public string life_count1;
        public string life_count2;
        public string life_length1;
        public string life_length2;
        public string cooling_water_mileage1;
        public string cooling_water_mileage2;
        public string dicing_water_mileage1;
        public string dicing_water_mileage2;
    }

    public class CEID
    {
        public const int report_equipment_state = 1;    // EQUIPMENT STATE CHANGE
        public const int report_loss_state = 2;    // 유실 화면에서 확인 버튼 클릭시 이벤트 발생
        public const int change_userid = 3;    // 작업자 변경 완료 시점 이벤트 발생
        public const int read_lot = 11;   // 작업자 화면에서 VALIDATION 버튼 클릭시 이벤트 발생
        public const int ready_lot = 12;   // 작업관리 화면에서 TRACK-IN 버튼 클ㄹ기시 이벤트 발생
        public const int lot_start = 21;   // 첫번째 바가 투입되는 시점 (LOT별 한번만 발생)
        public const int lot_end = 22;   // 작업자 판단 LOT 종료 버튼 (LOT별 한번만 발생)
        public const int process_start = 31;   // 첫번째 바가 블레이딩 시작하는 시점 (LOT별 한번만 발생)
        public const int process_end = 32;   // 설비의 마지막 바가 블래이딩 완료되는 시점 (LOT별 한번만 발생)
        public const int bar_process_start = 41;   // 바 블레이딩 시작하는 시점  
        public const int bar_process_end = 42;   // BAR PROCESS END
        public const int kit_material = 51;   // 블레이드 장착 (블레이드별 이벤트 발생)
        public const int dekit_material = 52;   // 블레이드 탈착 (블레이드별 이벤트 발생)
        public const int data_collection = 61;   // BAR DATA COLLECTION (PAR PROCESS END 이벤트 발생 전)
                                                 // REPORT_DATA_COLLECTION -> REPORT_END_PRODUCT(이벤트 순서)
        public const int production_type = 71;   // 양산/시양산 버튼 클릭시 이벤트 발생
        public const int pp_selected = 81;   // RCMD PP-SELECT 처리 후 RECIPE LOADING 이후 이벤트 발생
        public const int job_cancel = 91;   // RCMD CANCEL 처리 후 이벤트 발생
        public const int change_control_state = 101;  // CONTROL STATE CHANGE
    }

    public class RCMD
    {
        public const string pp_select = "PP-SELECT";
        public const string req_lot_trackin = "TRACK-IN";
        public const string cancel = "CANCEL";
        public const string req_loss_window = "ACTIVATE-LOSS";
        public const string lot_validation = "LOT-VALIDATION";
        /*
        public const string control_remote  = "REMOTE";
        public const string control_local   = "LOCAL";
        public const string control_offline = "OFFLINE";
        */
        public const string control_remote = "RMSON";
        public const string control_local = "RMSOFF";
        public const string control_offline = "OFFLINE";
    }
    public class CPNAME
    {
        public const string lotno = "LOTID";
        public const string ppid = "PPID";
        public const string product = "PRODUCTMODEL";
        public const string activate = "ACTIVATE"; // true : activate , false : Deactivate
    }
    public struct CPValue_
    {
        public string lotno;
        public string ppid;
        public string product;
        public string activate;
        public string eesmode;    // 치공구
    }
}