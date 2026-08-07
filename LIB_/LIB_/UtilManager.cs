using LIB_.DEFINE;
using LIB_.SubFROMLib;
using Object;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

public class UTIL_ : DATA_
{
    public delegate void DeleAddException(string sErr);
    public static event DeleAddException DeleException = null;

    //public static DateTime DELAY(int ms)
    //{
    //    if (ms <= 0) return DateTime.Now;
    //    Thread.Sleep(ms);
    //    return DateTime.Now;
    //}
    //public static void Sleep_Sec(double t)
    //{
    //    for (int i = 0; i < t * 100; i++)
    //    {
    //        Thread.Sleep(10);
    //    }
    //}
    //public static void Sleep_mSec(double t)
    //{
    //    for (int i = 0; i < t; i++)
    //    {
    //        Thread.Sleep(100);
    //    }
    //}

    public static DateTime DELAY(int ms)
    {
        if (ms <= 0) return DateTime.Now;
        Thread.Sleep(ms);

        //try {
        //    if (gExit) return DateTime.Now;
        //    int elapesd = 0;
        //    int step = 1; // 1ms 단위로 끊어서 체크
        //    while (elapesd < ms){
        //        if (gExit) break;
        //        Thread.Sleep(step);
        //        elapesd += step;
        //    }
        //}
        //catch { }

        //for (int n = 0; n < ms - 1; n++) {
        //    if (gExit) return DateTime.Now;
        //    Thread.Sleep(1);
        //}
        return DateTime.Now;
    }
    public static void Sleep_Sec(double t)
    {
        //bool exit = false;
        //for (int i = 0; i < t * 100; i++){
        //    if (gExit) break;
        //    int elapesd = 0;
        //    int step = 1; // 1ms 단위로 끊어서 체크
        //    while (elapesd < (10 - 1)) {
        //        if (gExit) {
        //            exit = true;
        //            break;
        //        }
        //        Thread.Sleep(step);
        //        elapesd += step;
        //    }
        //    if (exit) break;
        //}

        //for (int i = 0; i < t * 100; i++)
        //{
        //    if (gExit) break;
        //    Thread.Sleep(10);
        //}

        if (t <= 0) t = 1;
        Thread.Sleep((int)(1000 * t));
    }
    public static void Sleep_mSec(double t)
    {
        //bool exit = false;
        //for (int i = 0; i < t; i++){
        //    if (gExit) break;
        //    int elapesd = 0;
        //    int step = 1; // 1ms 단위로 끊어서 체크
        //    while (elapesd < (100 - 1)) {
        //        if (gExit) {
        //            exit = true;
        //            break;
        //        }
        //        Thread.Sleep(step);
        //        elapesd += step;
        //    }
        //    if (exit) break;
        //}
        for (int i = 0; i < t; i++)
        {
            Thread.Sleep(100);
        }
    }

    /// <summary>
    /// 이미지 박스 투명하게!
    /// </summary>
    /// <param name="imgData"></param>
    /// <param name="fOpacityvalue"></param>
    /// <returns></returns>
    public static Bitmap ChangeOpacity(Image imgData, float fOpacityvalue) {
        Bitmap bmpTmp = new Bitmap(imgData.Width, imgData.Height);

        Graphics gp = Graphics.FromImage(bmpTmp);
        ColorMatrix clrMatrix = new ColorMatrix {
            Matrix33 = fOpacityvalue
        }; //투명도 설정
        ImageAttributes imgAttribute = new ImageAttributes();
        imgAttribute.SetColorMatrix(clrMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

        gp.DrawImage(imgData, new Rectangle(0, 0, bmpTmp.Width, bmpTmp.Height), 0, 0, imgData.Width, imgData.Height, GraphicsUnit.Pixel, imgAttribute);
        gp.Dispose();
        return bmpTmp;
    }

    public static bool WaitWarning(int iTH, int nWarning, string comment)
    {
        DELAY(1);
        string s = "[WARNING " + nWarning.ToString() + "] " + CW.ConfirmUser[nWarning].msg + " / " + comment + " = ";
        if (CW.ConfirmUser[nWarning].useable)
        {
            if (iTH > 0) LogThread[iTH].Wait = s + "WAIT";
            return true;
        }
        if (iTH > 0) LogThread[iTH].Wait = s + "END";
        return false;
    }

    public static bool WaitInput(int iTH, int nINPUT, bool bSTS, string comment)
    {
        if (bDRYRUN && bMF) return false;
        DELAY(1);
        string s = "[INPUT " + nINPUT.ToString() + "] " + CDI.Name[nINPUT] + " " + CDI.Is[nINPUT].ToString() + " == " + bSTS.ToString() + " / " + comment + " = ";
        if (CDI.Is[nINPUT] == bSTS)
        {
            LogThread[iTH].Wait = s + "WAIT";
            return true;
        }
        LogThread[iTH].Wait = s + "END";
        return false;
    }

    public static bool WaitBit(int iTH, int nBIT, bool bSTS, string comment)
    {
        DELAY(1);
        string s = "[BIT " + nBIT.ToString() + "] " + CBit.Name[nBIT] + " " + CBit.Is[nBIT].ToString() + " == " + bSTS.ToString() + " / " + comment + " = ";
        if (CBit.Is[nBIT] == bSTS)
        {
            LogThread[iTH].Wait = s + "WAIT";
            return true;
        }
        LogThread[iTH].Wait = s + "END";
        return false;
    }
    public static bool WaitBit(int iTH, int nBIT1, int nBIT2, bool bSTS1, bool bSTS2, string comment, bool bAND)
    {
        DELAY(1);
        string sFunc = bAND ? "&&" : "||";
        string s = "[BIT " + nBIT1.ToString() + "] " + CBit.Name[nBIT1] + " " + CBit.Is[nBIT1].ToString() + " == " + bSTS1.ToString()
                    + " " + sFunc + " [" + nBIT2.ToString() + "] " + CBit.Name[nBIT2] + " " + CBit.Is[nBIT2].ToString() + " == " + bSTS2.ToString()
                    + " / " + comment + " = ";

        if (bAND)
        {
            if ((CBit.Is[nBIT1] == bSTS1) && (CBit.Is[nBIT2] == bSTS2))
            {
                LogThread[iTH].Wait = s + "WAIT";
                return true;
            }
        }
        else
        {
            if ((CBit.Is[nBIT1] == bSTS1) || (CBit.Is[nBIT2] == bSTS2))
            {
                LogThread[iTH].Wait = s + "WAIT";
                return true;
            }
        }
        LogThread[iTH].Wait = s + "END";
        return false;
    }
    public static bool WaitBit(int iTH, int nBIT1, int nBIT2, int nBIT3, bool bSTS1, bool bSTS2, bool bSTS3, string comment, bool bAND)
    {
        DELAY(1);
        string sFunc = bAND ? "&&" : "||";
        string s = "[" + nBIT1.ToString() + "] " + CBit.Name[nBIT1] + " " + CBit.Is[nBIT1].ToString() + " == " + bSTS1.ToString()
                    + " " + sFunc + " [" + nBIT2.ToString() + "] " + CBit.Name[nBIT2] + " " + CBit.Is[nBIT2].ToString() + " == " + bSTS2.ToString()
                    + " " + sFunc + " [" + nBIT3.ToString() + "] " + CBit.Name[nBIT3] + " " + CBit.Is[nBIT3].ToString() + " == " + bSTS3.ToString()
                    + " / " + comment + " = ";

        if (bAND)
        {
            if ((CBit.Is[nBIT1] == bSTS1) && (CBit.Is[nBIT2] == bSTS2) && (CBit.Is[nBIT3] == bSTS3))
            {
                LogThread[iTH].Wait = s + "WAIT";
                return true;
            }
        }
        else
        {
            if ((CBit.Is[nBIT1] == bSTS1) || (CBit.Is[nBIT2] == bSTS2) || (CBit.Is[nBIT3] == bSTS3))
            {
                LogThread[iTH].Wait = s + "WAIT";
                return true;
            }
        }
        LogThread[iTH].Wait = s + "END";
        return false;
    }

    public static bool NotCheckThread(int nTH)
    {
        if (thNotSeqThread == null) return false;
        for (int i = 0; i < thNotSeqThread.Length; i++)
        {
            if (nTH == thNotSeqThread[i]) return true;
        }
        return false;
    }
    public static bool CheckSeqThread(int nTh)
    {
        if (thSeqThrad == null) return false;
        for (int i = 0; i < thSeqThrad.Length; i++)
        {
            if (nTh == thSeqThrad[i]) return true;
        }
        return false;
    }
    public static bool GetThreadState(int t, ThreadState thState)
    {
        if (mcTH[t] == null) return false;
        if ((mcTH[t].ThreadState & thState) == thState) return true;
        return false;
    }
    public static void GetInfoThread(int nTHEAD)
    {
        int i = nTHEAD;
        LogThread[i].Use = UseThread[i];
        if (GetThreadState(nTHEAD, ThreadState.Aborted)) LogThread[i].thSts = "Aborted";
        if (GetThreadState(nTHEAD, ThreadState.AbortRequested)) LogThread[i].thSts = "AbortRequested";
        if (GetThreadState(nTHEAD, ThreadState.Background)) LogThread[i].thSts = "Background";
        if (GetThreadState(nTHEAD, ThreadState.Running)) LogThread[i].thSts = "Running";
        if (GetThreadState(nTHEAD, ThreadState.Stopped)) LogThread[i].thSts = "Stopped";
        if (GetThreadState(nTHEAD, ThreadState.StopRequested)) LogThread[i].thSts = "StopRequested";
        if (GetThreadState(nTHEAD, ThreadState.Suspended)) LogThread[i].thSts = "Suspended";
        if (GetThreadState(nTHEAD, ThreadState.SuspendRequested)) LogThread[i].thSts = "SuspendRequested";
        if (GetThreadState(nTHEAD, ThreadState.Unstarted)) LogThread[i].thSts = "Unstarted";
        if (GetThreadState(nTHEAD, ThreadState.WaitSleepJoin)) LogThread[i].thSts = "WaitSleepJoin";
    }

    public static void RUN_THREAD(ref Thread t, ThreadStart ts)
    {
        t = new Thread(new ThreadStart(ts));
        //t.IsBackground = true;
        t.Start();
    }
    public static void MAKE_THRAED(ref Thread t, ThreadStart ts)
    {
        t = new Thread(new ThreadStart(ts));
        //t.IsBackground = true;
    }
    public static bool RECREATE_THREAD(ref Thread t, ThreadStart ts)
    {
        if (t != null) t.Abort(); //삭제후 다시
        t = new Thread(new ThreadStart(ts));
        //t.IsBackground = true;
        t.Start();
        return true;
    }

    public static void RunManual(int num, string sMassage) {
        if (bMF) return;
        if (CStr.Is[CStr.ACS_INTERLOCK] == "1") {
            string sLmsg = MCLanguage == (int)eLanguage.Korea ? "ACS 인터락 상태 입니다." + ETC.NewLine + "ACS 제어 신호 상태 확인 바랍니다." : "ACS SYSTEM INTERLOCK STATE." + ETC.NewLine + "PLEASE CHECK THE STATUS OF THE ACS CONTROL SIGNAL.";
            PrintMassage(sLmsg, false, true);
            return;
        }
        iMANUAL.Num = num;
        iMANUAL.Label = sMassage;
        bMF = true;
    }
    public static bool RunManual(int num, string strLabel, bool bManualView)
    {
        if (bManualView)
            if (!PrintMassage("[ " + strLabel + " ] Excute Manual Axtion ? ", false, false)) return false;

        iMANUAL.Num = num;
        iMANUAL.Label = strLabel;
        try
        {
            SUBFRM_.gManualRepeat.lbManualName.Text = strLabel;
            RunManual(num, strLabel);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Manual Running Fail !" + ETC.NewLine + ex.ToString());
            LogWR_.SaveLogException("RunManaul_Click Fail [" + num + "]", ex);
        }
        return true;
    }
    public static void RunRepaeatManual(int n1, int n2)
    {
        RunManual(n1, iMANUAL.Label);
        DELAY(CInt.Is[CInt.ManualRepeatDelay]);
        RunManual(n2, iMANUAL.Label);
        DELAY(CInt.Is[CInt.ManualRepeatDelay]);
    }

    public static void CheckDevice(ref string GetGroup, ref string GetLastDivce)
    {
        GetGroup = string.Empty;
        GetLastDivce = string.Empty;
        if (sCurrJobName == null || sCurrJobName == "") return;
        string[] ArrPathCurJog = sCurrJobName.Split('\\');
        GetGroup = ArrPathCurJog[6];
        GetLastDivce = ArrPathCurJog[7];
    }

    public static void SetFrame(Label l, bool b, int X, int Y, int W, int H)
    {
        l.Visible = b;
        l.Location = new Point(X, Y);
        l.Size = new Size(W, H);
        l.BringToFront();
    }
    public static void SetFrame(Panel p, bool b, int X, int Y, int W, int H)
    {
        p.Visible = b;
        p.Location = new Point(X, Y);
        p.Size = new Size(W, H);
        p.BringToFront();
    }
    public static void SetFrame(PictureBox pbx, bool b, int x, int y, int w, int h) {
        pbx.Visible = b;
        pbx.Location = new Point(x, y);
        pbx.Size = new Size(w, h);
        pbx.BringToFront();
    }
    public static void SetFrame(GroupBox g, bool b, int x, int y, int w, int h)
    {
        g.Visible = b;
        g.Location = new Point(x, y);
        g.Size = new Size(w, h);
        g.BringToFront();
    }
    public static void SetGridData(DataGridView dgv, int mt)
    {
        for (int i = 0; i < dgv.RowCount; i++)
        {
            dgv.Rows[i].Cells[2].Value = CM.DATA[mt, int.Parse(dgv.Rows[i].Cells[0].Value.ToString())].Pos;
        }
    }
    public static void SetGridData(DataGridView dgv, int mt1, int mt2)
    {
        for (int i = 0; i < dgv.RowCount; i++)
        {
            dgv.Rows[i].Cells[2].Value = CM.DATA[mt1, int.Parse(dgv.Rows[i].Cells[0].Value.ToString())].Pos;
            dgv.Rows[i].Cells[3].Value = CM.DATA[mt2, int.Parse(dgv.Rows[i].Cells[0].Value.ToString())].Pos;
        }
    }
    public static void SetGridData(DataGridView dgv, int row, int mt, int index)
    {
        dgv[2 + index, row].Value = CM.STS[mt].CurrentPosition; //LAB_.GET_ACTPOS(mt);
    }
    public static void SetGridColor(object GRID, int r, int c, Color col)
    {
        DataGridView g = GRID as DataGridView;
        if (g.Rows[r].Cells[c].Style.BackColor != col) g.Rows[r].Cells[c].Style.BackColor = col;
    }
    public static void SetGridColor(DataGridView g, int row, int cell, Color cCOLOR)
    {
        if (g.Rows[row].Cells[cell].Style.BackColor != cCOLOR) g.Rows[row].Cells[cell].Style.BackColor = cCOLOR;
    }
    public static Color GetGridColor(DataGridView g, int row, int cell)
    {
        Color clr = g.Rows[row].Cells[cell].Style.BackColor;
        return clr;
    }
    public static string GetGridItem(DataGridView g, int iRow, int iCel)
    {
        if (g.Rows[iRow].Cells[iCel].Value == null) return "";
        string s = g.Rows[iRow].Cells[iCel].Value.ToString();
        return s;
    }
    public static void GetGridNumber(DataGridView g, ref int Col, ref int Row)
    {
        if (g.CurrentCell == null || g.CurrentRow == null) return;
        Col = g.CurrentCell.ColumnIndex;
        Row = g.CurrentRow.Index;
    }
    public static void SetGridDraw(ref DataGridView g, int CntX, int CntY, int OrgWidth, int OrgHeight)
    {
        int width = 0;
        int height = 0;
        try
        {
            width = OrgWidth / CntX;
            height = OrgHeight / CntY;  //(int)Math.Round((double)OrgHeight / CntY);//

            g.RowCount = CntY;
            g.ColumnCount = CntX;
        }
        catch (Exception ex)
        {
            MessageBox.Show("[mUTIL] SET_GRID_DRAW FAIL (" + g.Name + ")" + ETC.NewLine + ex.ToString());
            LogWR_.SaveLogException("[mUTIL] SET_GRID_DRAW FAIL (" + g.Name + ")", ex);
        }
        for (int i = 0; i < CntY; i++)
        {
            g.Rows[i].Height = height;
        }
        for (int i = 0; i < CntX; i++)
        {
            g.Columns[i].Width = width;
            g.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            g.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        g.Columns[CntX - 1].SortMode = DataGridViewColumnSortMode.NotSortable;

        g.Width = width * CntX;
        g.Height = height * CntY + 3;
        g.ClearSelection();
    }
    public static void ClearGridSelected(ref DataGridView g)
    {
        for (int i = 0; i < g.RowCount; i++)
        {
            for (int j = 0; j < g.ColumnCount; j++) g.Rows[i].Cells[j].Selected = false;
        }
        g.ClearSelection();
    }

    public static void MCGrid(DataGridView grd, int[] iMCPara, ref int iHeight)
    {
        DataGridViewRow row;
        iHeight = 3;
        grd.Rows.Clear();
        grd.RowCount = iMCPara.Length;
        try
        {
            for (int i = 0; i < iMCPara.Length; i++)
            {
                grd[0, i].Value = iMCPara[i].ToString();
                grd[1, i].Value = CMC.Name[iMCPara[i]];
                grd[2, i].Value = CMC.Is[iMCPara[i]];
                row = grd.Rows[i];
                row.Height = 30;
                iHeight += row.Height;
            }
            //grd.AllowUserToAddRows      = false;
            //grd.AllowUserToDeleteRows   = false;
            //grd.AllowUserToOrderColumns = true;
            //grd.ReadOnly = true;
            //grd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            //grd.AllowUserToResizeColumns = false;
            //grd.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            //grd.AllowUserToResizeRows = false;
            //grd.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            ClearGridSelected(ref grd);
            grd.Height = iHeight;
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
    }
    public static void MDGrid(DataGridView grd, int[] iMDPara, ref int iHeight)
    {
        DataGridViewRow row;
        iHeight = 3;
        grd.Rows.Clear();
        grd.RowCount = iMDPara.Length;
        try
        {
            for (int i = 0; i < iMDPara.Length; i++)
            {
                grd[0, i].Value = iMDPara[i].ToString();
                grd[1, i].Value = CMD.Name[iMDPara[i]];
                grd[2, i].Value = CMD.Is[iMDPara[i]];
                row = grd.Rows[i];
                row.Height = 30;
                iHeight += row.Height;
            }
            ClearGridSelected(ref grd);
            grd.Height = iHeight;
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
    }

    public static void GetGridMotorData(DataGridView g, int row, ref int posnum, ref double[] posdata)
    {
        posnum = int.Parse(g[0, row].Value.ToString());
        for (int i = 0; i < posdata.Length; i++)
            posdata[i] = double.Parse(g[2 + i, row].Value.ToString());
    }
    public static bool ClearGridMotorSelected(DataGridView g, int Row, double[] posdata)
    {
        bool bRtn = true;
        double dvalue;
        for (int i = 0; i < posdata.Length; i++)
        {
            dvalue = Convert.ToDouble(g[2 + i, Row].Value);
            if (dvalue != posdata[i]) bRtn = false;
        }
        ClearGridSelected(ref g);
        return bRtn;
    }

    public static void PosGrid(DataGridView grd, int mt, int[] pos, ref int iHeight)
    {
        DataGridViewRow row;
        iHeight = 3 + 26;
        grd.Rows.Clear();
        grd.RowCount = pos.Length;
        try
        {
            for (int i = 0; i < pos.Length; i++)
            {
                grd[0, i].Value = pos[i].ToString();
                grd[1, i].Value = CM.PosName[mt, pos[i]];
                grd[2, i].Value = CM.DATA[mt, pos[i]].Pos;
                grd[3, i].Value = "GET";
                grd[4, i].Value = "GO";
                row = grd.Rows[i];
                row.Height = 30;
                iHeight += row.Height;
            }
            ClearGridSelected(ref grd);
            grd.Height = iHeight;
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
    }
    public static void PosGrid(DataGridView grd, int mt1, int mt2, int[] pos, ref int iHeight)
    {
        DataGridViewRow row;
        iHeight = 3 + 26;
        grd.Rows.Clear();
        grd.RowCount = pos.Length;
        try
        {
            for (int i = 0; i < pos.Length; i++)
            {
                grd[0, i].Value = pos[i].ToString();
                grd[1, i].Value = CM.PosName[mt1, pos[i]];
                grd[2, i].Value = CM.DATA[mt1, pos[i]].Pos;
                grd[3, i].Value = CM.DATA[mt2, pos[i]].Pos;
                grd[4, i].Value = "GET";
                grd[5, i].Value = "GET";
                grd[6, i].Value = "GO";
                grd[7, i].Value = "GO";
                row = grd.Rows[i];
                row.Height = 30;
                iHeight += row.Height;
            }
            ClearGridSelected(ref grd);
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
    }
    public static void PosGrid(DataGridView grd, int mt1, int mt2, int mt3, int[] pos, ref int height)
    {
        DataGridViewRow row;
        height = 3 + 26;
        grd.Rows.Clear();
        grd.RowCount = pos.Length;
        try
        {
            for (int i = 0; i < pos.Length; i++)
            {
                grd[0, i].Value = pos[i].ToString();
                grd[1, i].Value = CM.PosName[mt1, pos[i]];
                grd[2, i].Value = CM.DATA[mt1, pos[i]].Pos;
                grd[3, i].Value = CM.DATA[mt2, pos[i]].Pos;
                grd[4, i].Value = CM.DATA[mt3, pos[i]].Pos;
                grd[5, i].Value = "GET";
                grd[6, i].Value = "GET";
                grd[7, i].Value = "GET";
                grd[8, i].Value = "GO";
                grd[9, i].Value = "GO";
                grd[10, i].Value = "GO";
                row = grd.Rows[i];
                row.Height = 30;
                height += row.Height;
            }
            ClearGridSelected(ref grd);
            grd.Height = height;
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
    }
    public static void PosGridOption(DataGridView grd, int mt1, int mt2, int[] pos, ref int iHeight)
    {
        DataGridViewRow row;
        iHeight = 3 + 26;
        grd.Rows.Clear();
        grd.RowCount = pos.Length;
        try
        {
            for (int i = 0; i < pos.Length; i++)
            {
                grd[0, i].Value = pos[i].ToString();
                grd[1, i].Value = CM.PosName[mt1, pos[i]];
                grd[2, i].Value = CM.DATA[mt1, pos[i]].Pos;
                grd[3, i].Value = CM.DATA[mt2, pos[i]].Pos;
                grd[4, i].Value = "GET";
                grd[5, i].Value = "GET";
                grd[6, i].Value = "GO";
                row = grd.Rows[i];
                row.Height = 30;
                iHeight += row.Height;
            }
            ClearGridSelected(ref grd);
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
    }
    public static void MakePickerVac(DataGridView dgv, int RowCnt)
    {
        string[] sLabel = new string[] { "INDEX", "CUR", "SET" };

        dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.RowCount = RowCnt;
        dgv.DefaultCellStyle.ForeColor = Color.Black;
        dgv.DefaultCellStyle.BackColor = Color.White;
        for (int i = 0; i < 3; i++) dgv[i, 0].Value = sLabel[i];
    }
    public static void MakePickerOffset(DataGridView dgv, int rowcnt)
    {
        string[] mStrPkrOffset = new string[] { "DIR", "PK 1", "PK 2", "PK 3", "PK 4", "PK 5", "PK 6", "PK 7", "PK 8" };

        dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.RowCount = rowcnt;
        dgv.DefaultCellStyle.ForeColor = Color.Black;
        dgv.DefaultCellStyle.BackColor = Color.White;
        for (int i = 0; i < 9; i++) dgv[i, 0].Value = mStrPkrOffset[i];
    }
    public static bool CurPkPosition(int mt, int pos)
    {
        if (2 < Math.Abs(CM.STS[mt].CurrentPosition - CM.DATA[mt, pos].Pos)) return false;
        return true;
    }

    public static void ViewMotorSelect() {
        if (!SUBFRM_.gMTSelect.IsDisposed) { }
        else { SUBFRM_.gMTSelect = new MTSelect(); }
        //400, 510
        SUBFRM_.gMTSelect.Width = 400;
        SUBFRM_.gMTSelect.Height = 510;
        SUBFRM_.gMTSelect.Show();
        SUBFRM_.gMTSelect.Left = 0;
        SUBFRM_.gMTSelect.BringToFront();
        SUBFRM_.gMTSelect.tmrMTSELECT.Enabled = true;
        mCurTeachMotor = -1;
    }

    public static bool MTCEP(int m, int p)
    {
        if (CM.STS[m].bAlram && CM.enableHome[m]) return false;
        if (bBD) return true;
        if (CM.STS[m].CurrentPosition != 0 && Math.Abs(CM.STS[m].CurrentPosition - CM.DATA[m, p].Pos) < 0.1) return true;
        else return false;
    }

    public static bool CurrentLocationHome(int m)
    {
        bool bFLAG = false;
        if (CM.CurrentHome == null) return false;
        for (int i = 0; i < CM.CurrentHome.Length; i++)
        {
            if (m == CM.CurrentHome[i])
            {
                bFLAG = true;
                break;
            }
        }
        if (!bFLAG) return false;
        WRAP_.SET_POSZERO(m, 10);
        CM.STS[m].bHomeComplete = true;
        return true;
    }

    public static bool SystemMessage(int nERR, bool b)
    {
        sSystemMessage += DateTime.Now.ToString() + " ▶ " + "<" + nERR.ToString() + ">" + CE.Name[nERR] + ETC.CrLf;
        CDI.Is[CDI.VtStop] = true;
        //try{
        //    string sLOG = DateTime.Now.ToString() + " ▶ " + " < " + nERR.ToString() + " > " + ErrName[nERR];
        //    mLogWR.SaveLogSystem(sLOG, "");
        //}
        //catch (Exception ex){
        //    mLogWR.SaveLogException("mUTIL -> SYSTEM_MESSAGE()", ex);
        //}
        return b;
    }

    public static string InputMessage(string sTITLE, string sSUBJECT, string dfit, bool bPASSWORD, ref bool bRETURN)
    {
        if (bPASSWORD) SUBFRM_.gInputBox.editInput.PasswordChar = '*';
        SUBFRM_.gInputBox.Text = sTITLE;
        SUBFRM_.gInputBox.lbTitle.Text = sSUBJECT;
        SUBFRM_.gInputBox.editInput.Text = dfit;
        SUBFRM_.gInputBox.bRESULT = false;
        SUBFRM_.gInputBox.ShowDialog();
        bRETURN = SUBFRM_.gInputBox.bRESULT;
        return SUBFRM_.gInputBox.sRESULT;
    }
    public static bool PrintMassage(string Message, bool bDefault, bool bTypeOK, bool ChageColor = false)
    {
        try
        {
            if (SUBFRM_.gMSGBOX.Visible)
            {
                CW.View(-1, CW.ManualRunFail);
                return false;
            }
            //517, 187
            SUBFRM_.gMSGBOX.Width = 517;
            SUBFRM_.gMSGBOX.Height = 187;
            if (bTypeOK)
            {
                SUBFRM_.gMSGBOX.swOk.Visible = true;
                SUBFRM_.gMSGBOX.swYes.Visible = false;
                SUBFRM_.gMSGBOX.swNo.Visible = false;
            }
            else
            {
                SUBFRM_.gMSGBOX.swOk.Visible = false;
                SUBFRM_.gMSGBOX.swYes.Visible = true;
                SUBFRM_.gMSGBOX.swNo.Visible = true;
            }
            if (ChageColor)
            {
                SUBFRM_.gMSGBOX.editMsg.BackColor = Color.Red;
                SUBFRM_.gMSGBOX.editMsg.ForeColor = Color.Black;
            }
            else
            {
                SUBFRM_.gMSGBOX.editMsg.BackColor = Color.Black;
                SUBFRM_.gMSGBOX.editMsg.ForeColor = Color.Yellow;
            }
            SUBFRM_.gMSGBOX.bDEFAULT = bDefault;
            SUBFRM_.gMSGBOX.editMsg.Text = Message;
            LogWR_.SaveLogPrintMessage(Message, "MESSAGE-BOX");
            DialogResult dr = SUBFRM_.gMSGBOX.ShowDialog();
            if (dr == DialogResult.Yes || dr == DialogResult.OK) return true;
        }
        catch (Exception e)
        {
            //MessageBox.Show(e.ToString() + "PRINT_MESSAGE FAIL !");
            DeleException?.Invoke("PRINT_MESSAGE FAIL" + "\n\n" + e.Message);
            //if (DeleException != null)
            //    DeleException("PRINT_MESSAGE FAIL" + "\n\n" + e.Message);
        }
        return false;
    }

    public static void OpenKeyBoard(ref Label lblDmy, string sTitle)
    {
        SUBFRM_.gKeyboard.Text = "SELECT [" + sTitle + "]";
        SUBFRM_.gKeyboard.Ini();
        lblDmy.Text = DATA_.mKeyBoardResult;
    }

    public static double OpenKeypad(string sTitle, double dValue, bool bOption)
    {
        SUBFRM_.gTENKEY.Text = "KEYPAD [" + sTitle + "]";
        SUBFRM_.gTENKEY.bOPTION = bOption;
        SUBFRM_.gTENKEY.TXT_MINUS.Visible = bOption;
        SUBFRM_.gTENKEY.editValue.Text = dValue.ToString();
        SUBFRM_.gTENKEY.INI();
        return double.Parse(mTenkeyResult);
    }
    public static void OpenKeypad_Label(string sTitle, ref Label lbDmy, bool bOption)
    {
        lbDmy.BackColor = Color.Lime;
        SUBFRM_.gTENKEY.Text = "KEYPAD [" + sTitle + "]";
        SUBFRM_.gTENKEY.bOPTION = bOption;
        SUBFRM_.gTENKEY.TXT_MINUS.Visible = bOption;
        SUBFRM_.gTENKEY.editValue.Text = lbDmy.Text;
        SUBFRM_.gTENKEY.INI();
        lbDmy.BackColor = Color.White;
        lbDmy.Text = mTenkeyResult;
    }
    public static void OpenKeypad_Label(string sTitle, ref Label lbDmy, bool bOption, Color CBackClock)
    {
        lbDmy.BackColor = Color.Lime;
        SUBFRM_.gTENKEY.Text = "KEYPAD [" + sTitle + "]";
        SUBFRM_.gTENKEY.bOPTION = bOption;
        SUBFRM_.gTENKEY.TXT_MINUS.Visible = bOption;
        SUBFRM_.gTENKEY.editValue.Text = lbDmy.Text;
        SUBFRM_.gTENKEY.INI();
        lbDmy.BackColor = CBackClock;
        lbDmy.Text = mTenkeyResult;
    }

    public static void OpenKeypad_Text(string sTitle, ref TextBox txDmy, bool bOption)
    {
        SUBFRM_.gTENKEY.Text = "KEYPAD [" + sTitle + "]";
        SUBFRM_.gTENKEY.bOPTION = bOption;
        SUBFRM_.gTENKEY.TXT_MINUS.Visible = bOption;
        SUBFRM_.gTENKEY.editValue.Text = txDmy.Text;
        SUBFRM_.gTENKEY.INI();
        txDmy.Text = mTenkeyResult;
    }
    public static void OpenKeypad_NumericUpDown(string sTitle, ref NumericUpDown nudDmy, bool bOption)
    {
        SUBFRM_.gTENKEY.Text = "KEYPAD [" + sTitle + "]";
        SUBFRM_.gTENKEY.bOPTION = bOption;
        SUBFRM_.gTENKEY.TXT_MINUS.Visible = bOption;
        SUBFRM_.gTENKEY.editValue.Text = nudDmy.Text;
        SUBFRM_.gTENKEY.INI();
        nudDmy.Text = mTenkeyResult;
    }

    public static void SetGridItem(ref DataGridView g, int iRow, int iCel, string sVal)
    {
        string val = sVal.ToString();
        g.Rows[iRow].Cells[iCel].Value = val;
    }
    public static void OpenKeypad_Grid(string sTitle, ref DataGridView gDmy, bool bOption)
    {
        int row = gDmy.CurrentCell.RowIndex;
        int cel = gDmy.CurrentCell.ColumnIndex;
        SUBFRM_.gTENKEY.Text = "KEYPAD [" + sTitle + "]";
        SUBFRM_.gTENKEY.bOPTION = bOption;
        SUBFRM_.gTENKEY.TXT_MINUS.Visible = bOption;
        SUBFRM_.gTENKEY.editValue.Text = GetGridItem(gDmy, row, cel);
        SUBFRM_.gTENKEY.INI();
        SetGridItem(ref gDmy, row, cel, mTenkeyResult);
    }

    public static void ScenCheckSensing()
    {
        if (bBD) return;
        int iNUM;
        eRTN eRETURN = eRTN.Null;

        if (CDI.DOOR != null)
        {
            for (int i = 0; i < CDI.DOOR.Length; i++)
            {
                iNUM = CDI.DOOR[i];
                CDI.arrDoor[i] = LAB_.GetInput(iNUM, ref eRETURN);
            }
        }
        if (CDI.SpindleDoor != null)
        {
            for (int i = 0; i < CDI.SpindleDoor.Length; i++)
            {
                iNUM = CDI.SpindleDoor[i];
                CDI.arrSpindleDoor[i] = LAB_.GetInput(iNUM, ref eRETURN);
            }
        }

        if (CDI.AEAR != null)
        {
            for (int i = 0; i < CDI.AEAR.Length; i++)
            {
                iNUM = CDI.AEAR[i];
                CDI.arrAearSENSOR[i] = LAB_.GetInput(iNUM, ref eRETURN);
            }
        }
        if (CDI.EMO != null)
        {
            for (int i = 0; i < CDI.EMO.Length; i++)
            {
                iNUM = CDI.EMO[i];
                CDI.arrEMO[i] = LAB_.GetInput(iNUM, ref eRETURN);
            }
        }
        if (CDI.TRIP != null)
        {
            for (int i = 0; i < CDI.TRIP.Length; i++)
            {
                iNUM = CDI.TRIP[i];
                CDI.arrTRIP[i] = LAB_.GetInput(iNUM, ref eRETURN);
            }
        }
        if (CDI.MC != null)
        {
            for (int i = 0; i < CDI.MC.Length; i++)
            {
                iNUM = CDI.MC[i];
                CDI.arrMC[i] = LAB_.GetInput(iNUM, ref eRETURN);
            }
        }
        if (CDI.AIR != null)
        {
            for (int i = 0; i < CDI.AIR.Length; i++)
            {
                iNUM = CDI.AIR[i];
                CDI.arrAIR[i] = CDI.Is[iNUM];//LAB_.GET_INPUT(iNUM, eRETURN);
            }
        }
        if (CAI.MaxAir != null)
        {
            for (int i = 0; i < CAI.MaxAir.Length; i++)
            {
                iNUM = CAI.MaxAir[i];
                CAI.arrMaxAIR[i] = CAI.Max[iNUM];
            }
        }
        if (CDI.Leak != null)
        {
            for (int i = 0; i < CDI.Leak.Length; i++)
            {
                iNUM = CDI.Leak[i];
                CDI.arrLeak[i] = LAB_.GetInput(iNUM, ref eRETURN);
            }
        }
    }
    public static bool ChkAear()
    {
        if (bBD || CDI.AEAR == null) return true;
        for (int i = 0; i < CDI.AEAR.Length; i++)
        {
            if (!CDI.arrAearSENSOR[i])
            {
                WRAP_.MT_ALL_STOP(true, "COMMON_->CHK_ARAR" + ETC.NewLine + "AEAR. PUCH");
                CE.On(CE.AEAR[i]);
                return false;
            }
        }
        return true;
    }
    public static bool ChkWaterCase()
    {
        if (bBD || CMC.Is[CMC.UseWaterCaseDoorCheck] == (int)eUSE.NotUse) return true;
        if (CDI.Is[CDI.WaterCaseDoorCheck])
        {
            CE.On(CE.WaterCaseDoorCheck);
            return false;
        }
        return true;
    }
    public static bool ChkCrash()
    {
        if (bBD) return true;
        if (InfoSpindleCreshContact == (int)eSpindleCresh.A)
        {
            if (CDI.Is[CDI.SPINDLE_CRESH]) CE.On(CE.emsChkSpindleCrashSensor);
        }
        else
        {
            if (!CDI.Is[CDI.SPINDLE_CRESH]) CE.On(CE.emsChkSpindleCrashSensor);
        }
        return true;
    }
    public static bool ChkEMO()
    {
        if (bBD || CDI.EMO == null) return true;
        for (int i = 0; i < CDI.EMO.Length; i++)
        {
            if (!CDI.arrEMO[i])
            {
                WRAP_.MT_ALL_STOP(true, "COMMON_->CHK_EMO" + ETC.NewLine + "EMO. PUCH");
                CE.On(CE.EMO[i]);
                return false;
            }
        }
        return true;
    }
    public static bool RearTimeChkDoor() {
        if (bBD || CDI.DOOR == null || CMC.Is[CMC.UseCheckRearTimeDoorState] == (int)eUSE.NotUse) return true;
        if (eMCStatus == eMachineStatus.AUTO || eMCStatus == eMachineStatus.INITIAL) { 
            for (int n = 0; n < CDI.DOOR.Length; n++) {
                if (!CDI.arrDoor[n]) {
                    if (CDI.FRAME_DOOR_CLOSE_6 == CDI.DOOR[n]) {
                        if (!CBit.Is[CBit.DisSampleInspection]) {
                            WRAP_.MT_ALL_STOP(true, "COMMON_->ChkDoor" + ETC.NewLine + "DoorOpen. PUCH");
                            CE.On(CE.DOOR[n]);
                            return false;
                        }
                    }
                    else {
                        WRAP_.MT_ALL_STOP(true, "COMMON_->ChkDoor" + ETC.NewLine + "DoorOpen. PUCH");
                        CE.On(CE.DOOR[n]);
                        return false;
                    }
                }
            }
        }
        return true;
    }
    public static bool ChkMC()
    {
        if (bBD || CDI.MC == null) return true;
        for (int i = 0; i < CDI.MC.Length; i++)
        {
            if (!CDI.arrMC[i])
            {
                WRAP_.MT_ALL_STOP(true, "COMMON_->CHK_MC" + ETC.NewLine + "MC. PUCH");
                CE.On(CE.MC[i]);
                return false;
            }
        }
        return true;
    }
    public static bool ChkTrip()
    {
        if (bBD || mTRIP_SKIP || CDI.TRIP == null) return true;
        for (int i = 0; i < CDI.TRIP.Length; i++)
        {
            if (!CDI.arrTRIP[i])
            {
                WRAP_.MT_ALL_STOP(true, "COMMON_->CHK_TRIP" + ETC.NewLine + "TRIP. PUCH");
                CE.On(CE.TRIP[i]);
                return false;
            }
        }
        return true;
    }
    public static bool ChkAir()
    {
        if (bBD || mAIR_SKIP || (CDI.AIR == null)) return true;
        for (int i = 0; i < CDI.AIR.Length; i++)
        {
            if (!CDI.arrAIR[i])
            {
                WRAP_.MT_ALL_STOP(true, "COMMON_ -> CHK_AIR" + ETC.NewLine + "AIR. PUCH");
                CE.On(CE.AIR[i]);
                return false;
            }
        }
        return true;
    }
    public static bool ChkMaxAir()
    {
        if (bBD || mAIR_SKIP || (CDI.AIR == null)) return true;
        for (int i = 0; i < CAI.MaxAir.Length; i++)
        {
            if (CAI.arrMaxAIR[i])
            {
                WRAP_.MT_ALL_STOP(true, "COMMON_ -> CHK_MAX_AIR" + ETC.NewLine + "AIR. PUCH");
                CE.On(CE.MaxAir[i]);
                return false;
            }
        }
        return true;
    }
    public static bool ChkLeak()
    {
        if (mLEAK_SKIP || bBD || (CDI.Leak == null)) return true;
        for (int i = 0; i < CDI.Leak.Length; i++)
        {
            if (CDI.arrLeak[i])
            {
                WRAP_.MT_ALL_STOP(true, "COMMON_ -> CHK_LEAK" + ETC.NewLine + "LEAK. PUCH");
                CE.On(CE.Leak[i]);
                return false;
            }
        }
        return true;
    }

    public static bool ChkSpindleDoor()
    {
        if (bBD || CDO.arrSpindleDoor == null) return true;

        if (CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] && CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE] && !CDI.Is[CDI.SPINDLE_DOOR_LOCK_FWD])
        {
            LAB_.BitOut(CDO.SPINDLE_DOOR_CLOSE, true);
            DELAY(500);
            ScenCheckSensing();
        } // 문은 닫혀 있으나 도어 락 실린더 전진 되어 있지 않으면 한번 락 하고 다시 검사!

        for (int i = 0; i < CDI.arrSpindleDoor.Length; i++)
        {
            if (!CDI.arrSpindleDoor[i])
            {
                CW.msg = CDI.Name[CDI.SpindleDoor[i]].ToString();
                mDOOR_OPEN = true;
                CW.Title = "SPINDLE DOOR CHECK FAIL" + ETC.NewLine + CW.msg;
                return false;
            }
        }
        return true;
    }
    public static bool ChkSpindleDoorSenser()
    {
        if (bBD) return true;
        if (!CDI.Is[CDI.SPINDLE_RIGHT_DOOR_CLOSE] || !CDI.Is[CDI.SPINDLE_LEFT_DOOR_CLOSE]) return false;
        return true;
    }
    public static bool ChkDoorSensor()
    {
        if (bBD || CDI.arrDoor == null) return true;
        for (int i = 0; i < CDI.arrDoor.Length; i++)
        {
            if (!CDI.arrDoor[i]) return false;
        }
        return true;
    }
    public static bool ChkDoor()
    {
        if (mDOOR_SKIP || bBD || CDI.arrDoor == null) return true;
        for (int i = 0; i < CDI.arrDoor.Length; i++)
        {
            if (!mDOOR_LOCK) break;
            if (!CDI.arrDoor[i])
            {
                CW.msg = CDI.Name[CDI.DOOR[i]].ToString();
                mDOOR_OPEN = true;
                CW.Title = "DOOR CHECK FAIL" + ETC.NewLine + CW.msg;
                return false;
            }
        }
        return true;
    }

    public static bool ChkSafetyModeState(bool bWarnning = true)
    {
        if (InfoSafetyMode == (int)eUSE.NotUse) return true;
        if (!CDI.Is[CDI.TEACH_MODE]) {
            if (bWarnning)  CW.View(-1, CW.SafetyMode_NotAuto); //SafetyMode_NotManual
            return false;
        }
        return true;
    }

    public static void ChkTowerLamp()
    {
        int nFLAG = 0; //0:RUN, 1:STOP, 2:INI, 3:WAITRUN, 4:ERROR, 5:MANUAL-RUN, 6:LOT-END, 7:WARNNIG
        bool bRES = false;

        if (eMCStatus == eMachineStatus.AUTO && !bLotEnd && !bWF) nFLAG = 0;
        else if (eMCStatus == eMachineStatus.USERSTOP || eMCStatus == eMachineStatus.NONE) nFLAG = 1;
        else if (eMCStatus == eMachineStatus.INITIAL) nFLAG = 2;
        else if (eMCStatus == eMachineStatus.WAITRUN && !bMF && !bWF) nFLAG = 3;
        else if (eMCStatus == eMachineStatus.EMSSTOP || eMCStatus == eMachineStatus.ERRSTOP || eMCStatus == eMachineStatus.READYSTOP) nFLAG = 4;
        else if (bMF) nFLAG = 5;
        else if (bLotEnd) nFLAG = 6;
        else if (bWF) nFLAG = 7;

        for (int i = 0; i < CDO.CntTowerLamp; i++)
        {
            if (BackupTowerStatus[nFLAG] == null || BackupTowerStatus[nFLAG] == "") continue;
            switch (Convert.ToInt16(BackupTowerStatus[nFLAG].Substring(i, 1)))
            {
                case 0:
                    bRES = true;
                    break;
                case 1:
                    bRES = mCheckFlag;
                    break;
                case 2:
                    bRES = false;
                    break;
            }
            switch (i)
            {
                case 0:
                    TW_RED = bRES;
                    break;
                case 1:
                    TW_YELLOW = bRES;
                    break;
                case 2:
                    TW_GREEN = bRES;
                    break;
                case 3:
                    TW_BLUE = bRES;
                    break;
            }
        }
        CDO.SetTowerLamp(TW_RED, TW_YELLOW, TW_GREEN, TW_BLUE);
    }

    public static void SetDoubleBuffered(Control control)
    {
        // set instance non-public property with name "DoubleBuffered" to true
        typeof(Control).InvokeMember("DoubleBuffered",
            BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
            null, control, new object[] { true });
    }

    /// <summary>
    /// Design Mode에서 실행 중인지
    /// UserConrol 안에 UserControl을 또 사용한다면 DesignMode가 정상 인식되지 않는다
    /// https://support.microsoft.com/ko-kr/kb/839202
    /// </summary>
    public static bool IsInDesigner
    {
        get { return (System.Reflection.Assembly.GetEntryAssembly() == null); }
    }
}