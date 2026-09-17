using LIB_.DEFINE;
using System;
using System.IO.Ports;
using System.Text;

/// <summary>
/// Mitutoyo EH 시리즈 측정기와 RS232 통신을 위한 컨트롤러 클래스
/// EH-102Z 모델
/// </summary>
namespace NDS_7200E.MODULE
{
    public class MitutoyoEhController
    {
        private static SerialPort _serialPort;
        public static bool _isWaitingResponse = false; // 응답 대기 상태 플래그
                                                // 수신 데이터 및 에러 전달용 이벤트
        public static event Action<string> DataReceived;
        public static event Action<string> ErrorOccurred;

        public static double[] probeValue = new double[2];
        public static bool _readProbeValue = false;

        public static bool IsOpen => _serialPort != null && _serialPort.IsOpen;

        public static void Close()
        {
            if (_serialPort != null) {
                if (_serialPort.IsOpen) {
                    _serialPort.DataReceived -= OnSerialDataReceived;
                    _serialPort.Close();
                }
                _serialPort.Dispose();
                _serialPort = null;
            }
        }
        public static bool Open(string portName, int baudRate = 9600, int dataBits = 7, Parity parity = Parity.Even, StopBits stopBits = StopBits.Two)
        {
            try {
                if (IsOpen) Close();
                _serialPort = new SerialPort
                {
                    PortName = portName,
                    BaudRate = baudRate,
                    DataBits = dataBits,
                    Parity = parity,
                    StopBits = stopBits, // 매뉴얼 표기: Stop bit 2
                    Handshake = Handshake.None,
                    NewLine = "\r\n",    // 매뉴얼 표기: CRLF
                    Encoding = Encoding.ASCII,
                    ReadTimeout = 1000,
                    WriteTimeout = 1000
                };
                // 비동기 수신 이벤트 등록.
                _serialPort.DataReceived += OnSerialDataReceived;
                _serialPort.Open();
                return true;
            }
            catch (Exception ex) {
                ErrorOccurred?.Invoke($"Error opening serial port: {ex.Message}");
            }
            return false;
        }

        /// <summary>
        /// 명령어 전송 (CRLF 자동 추가)
        /// </summary>
        public static void SendCommand(string command)
        {
            if (!IsOpen) {
                ErrorOccurred?.Invoke("포트가 열려있지 않습니다.");
                return;
            }
            try {
                _serialPort.WriteLine(command);
            }
            catch (Exception ex) {
                ErrorOccurred?.Invoke($"전송 실패: {ex.Message}");
            }
        }

        private static readonly StringBuilder _receiveBuffer = new StringBuilder();
        /// <summary>
        /// 수신 데이터 핸들러
        /// </summary>
        private static void OnSerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try {
                if (_serialPort != null && _serialPort.IsOpen) {
                    // ReadLine() 대신 버퍼에 있는 데이터를 즉시 읽어옴 (타임아웃 발생 없음)
                    string incomingData = _serialPort.ReadExisting();
                    _receiveBuffer.Append(incomingData);

                    // 데이터 수신 완료 여부 확인 (\r 또는 \n 포함 시)
                    string currentBuffer = _receiveBuffer.ToString();
                    if (currentBuffer.Contains("\r") || currentBuffer.Contains("\n")) {
                        string trimmedData = currentBuffer.Trim();
                        _receiveBuffer.Clear(); // 처리 후 버퍼 비우기

                        if (!string.IsNullOrEmpty(trimmedData)) {
                            DataReceived?.Invoke(trimmedData);

                            string[] tempValue = trimmedData.Split(',');
                            if (tempValue.Length > 1) {
                                if ("GN01" == tempValue[0] && _readProbeValue) {
                                    probeValue[0] = double.Parse(tempValue[1]);
                                    CDbl.Is[CDbl.Probe_1] = probeValue[0];
                                }
                                if ("GN02" == tempValue[0] && _readProbeValue) {
                                    probeValue[1] = double.Parse(tempValue[1]);
                                    CDbl.Is[CDbl.Probe_2] = probeValue[0];
                                }
                                _readProbeValue = false;
                            }
                        }
                        _isWaitingResponse = false; // 응답 수신 완료 표시
                    }
                }
            }
            catch (Exception ex) {
                ErrorOccurred?.Invoke($"수신 에러: {ex.Message}");
            }
        }

        #region 매뉴얼 전용 명령어 래퍼 함수들
        public static void ReadData(string ch = "00")
        {
            if (ch == "01" || ch == "01") _readProbeValue = true;
            SendCommand($"GA{ch}");
        } // GA: 측정값 읽기 (CELL "00"=전체, "01"=PROBE A, "02"=PROBE B, "03"=PROBE A + PROBE B, "04"=PROBE A - PROBE B)
        public static void SetZero(string ch = "00") => SendCommand($"CR{ch}");                // CR: Zero Setting (영점 조절)
        public static void SwitchToCurrentValue(string ch = "00") => SendCommand($"CN{ch}");   // CN: 현재값 측정 모드 전환
        public static void SwitchToMaxValue(string ch = "00") => SendCommand($"CX{ch}");       // CX: 최대값(Max) 측정 모드 전환
        public static void SwitchToMinValue(string ch = "00") => SendCommand($"CM{ch}");       // CM: 최소값(Min) 측정 모드 전환
        public static void SwitchToTirValue(string ch = "00") => SendCommand($"CW{ch}");       // CW: TIR 측정 모드 전환
        public static void ClearPeak(string ch = "00") => SendCommand($"CL{ch}");              // CL: Peak 값 클리어
        public static void ClearStandby(string ch = "00") => SendCommand($"CS{ch}");           // CS: Stand-by 상태 해제
        public static void CheckHoldStatus(string ch = "01") => SendCommand($"CK{ch}");        // CK: HOLD 상태 확인
        #endregion

        public static void GetProbeA(string ch = "01") => ReadData(ch);
        public static void GetProbeB(string ch = "02") => ReadData(ch);
        public static void ErrClear(string ch) => ClearStandby(ch);
    }
}
