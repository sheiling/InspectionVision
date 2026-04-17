using System;
using System.Drawing;
using System.Windows.Forms;
using HalconDotNet;

using System.Threading.Tasks;
using Yoga.Frame;
using Yoga.Tools;
using Yoga.Common;
using System.Linq;
using System.Data;
using System.IO;
using System.Collections.Generic;
using System.Net;
using System.Media;
using System.IO.Compression;

using System.Threading;
using System.Diagnostics;
using Yoga.Camera;
using Yoga.ImageControl;
using System.ComponentModel;
using GlassDemo;
using Yoga.TCP;
using Yoga.PLC;
using System.Runtime.InteropServices;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Yoga;
using System.Security.Cryptography;
using Microsoft.VisualBasic;
using System.Net.NetworkInformation;
using Yoga.wingtech;
using Yoga.Common.FileAct;
using System.Text.RegularExpressions;
using System.IO.Ports;
using System.Net.Sockets;
using System.Net;
//using MEStest1;

namespace Yoga.Units
{
    public partial class AutoUnit : UserControl
    {

        FrmMain mainframe;
        public FormCalibration frmCalib;
        public Form9pCalib frm9PCalib;
        private Dictionary<int, CameraShow> CameraShowUnitDic = new Dictionary<int, CameraShow>();
        public delegate void showImageHandler(ImageEventArgs e);
        private int ngImageCount;
        private bool bShowFullWnd = false;//窗口是否全屏显示
        private CameraBase cameraSelect;
        //public static wingtech.WMI WebReferences;
        string thePicPath = " ";
        public bool FOUND_NG_ALL = true;

        public bool FOUND_NG_mes = false;

        private CtrlCardBase cardItem = null;
        private int currentSettingIndex = 1;
        //创建一个空表
        DataTable dtResult = new DataTable();
        DataTable dtResultShow = new DataTable();
        DataTable dtCCDResult = new DataTable();
        int cameraCount;
        HImage[] CurrentImgArrary;
        AutoResetEvent[] dealMREventArray;
        private bool bIsTestMode = true;
        bool[] runningResultArray;
        bool[] bVideoTest = new bool[8];

        private object PLCSendLock = new object();//线程对象


        int ok_count = 0, ng_count = 0;
        bool[] g_bIsOk = new bool[8] { true, true, true, true, true, true, true, true };//单个相机是否OK
        bool g_bFinalIsOk = true;//总体是否OK
        TableLayoutPanel tabPanel;
        private string strPath = Environment.CurrentDirectory + "\\CodeSave.ini";
        private List<string> codesave;
        private Thread runThread = null;
        private bool proisrun = false;
        private int thekong = 0;

        private Socket clientSocket_1;
        private Socket clientSocket_2;
        private Socket clientSocket_3;
        private Socket clientSocket_4;
        public int i = 0;
        private static byte[] result = new byte[1024];
        private string code1;
        private string code2;
        private string code3;
        private string code4;

        private string codeUSE1;
        private string codeUSE2;
        private string codeUSE3;
        private string codeUSE4;

        private string code01;
        private string code02;
        private string code03;
        private string code04;

        private string code11;
        private string code12;
        private string code13;
        private string code14;

        private bool nocode1 = false;
        private bool nocode2 = false;
        private bool nocode3 = false;
        private bool nocode4 = false;

        private bool USEfisrt = true;
        private bool PUSHfisrt = true;

        HImage theimage1;
        HImage theimage2;
        HImage theimageS1;
        HImage theimageS2;
        private bool MesEnable = true;
        public static string szPcbSN;
        //List<string> listMesSN = new List<string>();


        //InovanceModbusTcp modbusTcp = new InovanceModbusTcp();
        //InovanceModbusTcp modbusTcp2 = new InovanceModbusTcp();
        public FormPLC plcFrm = null;
        public LightCtr lightFrm = null;
        public MESTest mestestFrm = null;
        public FrmSCADATest scadaFrm = null;
        public Form1 mesFrm = null;

        #region D盘内存容量检查
        public bool CheckDisk()
        {
            long totalSize = 0;
            string str_HardDiskName = "D:\\";
            System.IO.DriveInfo[] drives = System.IO.DriveInfo.GetDrives();
            foreach (System.IO.DriveInfo drive in drives)
            {
                if (drive.Name == str_HardDiskName)
                {
                    totalSize = drive.TotalFreeSpace / (1024 * 1024 * 1024);
                    if (totalSize <= 10)//小于10GB
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        #endregion
        public AutoUnit() { }
        #region 构造函数
        public AutoUnit(FrmMain mainframe)
        {
            if (CheckDisk())
            {
                MessageBox.Show("D盘存储空间已不足,请清理后再运行本程序");
                return;
            }

            //             string ss = "?机智将d";
            //             string sss = ss.Substring(1, ss.Length - 2);
            //string ss = RegisterHelper.getRNum();//2233785G9C4E4766EG8M2GE8


            InitializeComponent();
            this.mainframe = mainframe;
            //Util.MessageEvent += SetNotifyMessage(e1.Message, e1.bColor);

            Util.MessageEvent += (s, e1) => { SetNotifyMessage(e1.Message, e1.bColor); };
            CameraManger.CameraInitFinishEvent += BaslerCameraManger_CameraInitFinishEvent;
            cameraCount = IniStatus.Instance.CamearCount;
            this.splitContainer1.SplitterDistance = this.splitContainer1.Width * 3 / 4;

            CurrentImgArrary = new HImage[cameraCount];

            dealMREventArray = new AutoResetEvent[cameraCount];

            runningResultArray = new bool[cameraCount];

            SetNotifyMessage("程序启动中..." + DateTime.Now.ToString());


            if (cameraCount > 4)
            {
                tabPanel = tableLayoutPanelMax8;
            }
            else
            {
                tabPanel = tableLayoutPanelHWnd;
            }
            if (cameraCount == 1)
            {
                //groupBoxCameraSelect.Visible = false;
            }


            string path = Environment.CurrentDirectory + "\\project";

            FileInfo fi = new FileInfo(path);
            if (!fi.Directory.Exists)
            {
                fi.Directory.Create();
            }

            openProjectFileDialog.InitialDirectory = path;//

            saveProjectFileDialog.InitialDirectory = path;


            for (int i = 0; i < bVideoTest.Length; i++) bVideoTest[i] = false;


            string str11 = INIOperation.INIGetStringValue(Environment.CurrentDirectory + "\\user.ini", "CheckBox", "GuoZhan", null);
            if (str11 == "true" || str11 == "True")
            {
                CheckBoxGuoZhan.Checked = true;
            }
            else
            {
                CheckBoxGuoZhan.Checked = false;
            }


            if (IniHelper.SaveSetIni.Read("相机启用", "ccd1") == "")
            {
                bCCDIsUSE[0] = true;
            }
            else
            {
                bCCDIsUSE[0] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd1"));
            }
            if (IniHelper.SaveSetIni.Read("相机启用", "ccd2") == "")
            {
                bCCDIsUSE[1] = true;
            }
            else
            {
                bCCDIsUSE[1] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd2"));
            }
            if (IniHelper.SaveSetIni.Read("相机启用", "ccd3") == "")
            {
                bCCDIsUSE[2] = true;
            }
            else
            {
                bCCDIsUSE[2] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd3"));
            }
            if (IniHelper.SaveSetIni.Read("相机启用", "ccd4") == "")
            {
                bCCDIsUSE[3] = true;
            }
            else
            {
                bCCDIsUSE[3] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd4"));
            }
            if (IniHelper.SaveSetIni.Read("相机启用", "ccd5") == "")
            {
                bCCDIsUSE[4] = true;
            }
            else
            {
                bCCDIsUSE[4] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd5"));
            }
            if (IniHelper.SaveSetIni.Read("相机启用", "ccd6") == "")
            {
                bCCDIsUSE[5] = true;
            }
            else
            {
                bCCDIsUSE[5] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd6"));
            }
            if (IniHelper.SaveSetIni.Read("相机启用", "ccd7") == "")
            {
                bCCDIsUSE[6] = true;
            }
            else
            {
                bCCDIsUSE[6] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd7"));
            }
            if (IniHelper.SaveSetIni.Read("相机启用", "ccd8") == "")
            {
                bCCDIsUSE[7] = true;
            }
            else
            {
                bCCDIsUSE[7] = Convert.ToBoolean(IniHelper.SaveSetIni.Read("相机启用", "ccd8"));
            }

            checkB_ccd1.Checked = bCCDIsUSE[0];
            checkB_ccd2.Checked = bCCDIsUSE[1];
            checkB_ccd3.Checked = bCCDIsUSE[2];
            checkB_ccd4.Checked = bCCDIsUSE[3];
            checkB_ccd5.Checked = bCCDIsUSE[4];
            checkB_ccd6.Checked = bCCDIsUSE[5];
            checkB_ccd7.Checked = bCCDIsUSE[6];
            checkB_ccd8.Checked = bCCDIsUSE[7];
            //StatusManger.Instance.InvocModbus[0] = new InovanceModbusTcp("192.168.1.13", 502, 0, 1);
            //StatusManger.Instance.InvocModbus[1] = new InovanceModbusTcp("192.168.1.12", 502, 1, 2);
        }
        #endregion


        public void InitDgvShow(JobStation sta = JobStation.左工位)
        {
            //             SetNotifyMessage("0000000000");

            tabPanel.BringToFront();
            tabPanel.Dock = DockStyle.Fill;
            CameraShowUnitDic.Clear();
            this.tabPanel.Controls.Clear();
            panelDgvTools.Controls.Clear();

            for (int i = 0; i < cameraCount; i++)
            {
                CurrentImgArrary[i] = new HImage();
                runningResultArray[i] = false;
                dealMREventArray[i] = new AutoResetEvent(true);
                CameraShow showUnit = new CameraShow();
                showUnit.Init(i + 1);
                showUnit.ImageDoubleClickEvent += HwndDbClickEvent;
                showUnit.DgvTool.DataSource = ToolsFactory.GetToolBindingList(i + 1);
                CameraShowUnitDic.Add(i + 1, showUnit);
                showUnit.DgvTool.Refresh();

                if (cameraCount < 7)
                {
                    tabPanel.RowCount = 2;
                }
                if (cameraCount < 5)//小于4个相机的处理
                {
                    switch (i + 1)
                    {
                        case 1:
                            btnCamera1.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 0);
                            if (cameraCount == 2)
                            {
                                tabPanel.SetRowSpan(showUnit.HWndUnit, 2);
                            }
                            break;
                        case 2:
                            btnCamera2.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 0);
                            if (cameraCount == 2)
                            {
                                tabPanel.SetRowSpan(showUnit.HWndUnit, 2);
                            }
                            break;
                        case 3:
                            btnCamera3.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 1);
                            break;
                        case 4:
                            btnCamera4.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 1);
                            break;
                        default:
                            break;
                    }
                }
                else//大于4个相机的处理
                {
                    switch (i + 1)
                    {
                        case 1:
                            btnCamera1.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 0);
                            break;
                        case 2:
                            btnCamera2.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 0);
                            break;
                        case 3:
                            btnCamera3.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 2, 0);
                            break;
                        case 4:
                            btnCamera4.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 1);
                            break;
                        case 5:
                            btnCamera5.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 1);
                            break;
                        case 6:
                            btnCamera6.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 2, 1);
                            break;
                        case 7:
                            btnCamera7.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 2);
                            break;
                        case 8:
                            btnCamera8.Visible = true;
                            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 2);
                            break;
                        default:
                            break;
                    }
                }
            }

            panelDgvTools.Controls.Add(CameraShowUnitDic[1].DgvTool);

            CameraShowUnitDic[1].InitDgvShow();
        }


        private delegate void CameraInitFinishDelegate(object sender, EventArgs e);
        private void BaslerCameraManger_CameraInitFinishEvent(object sender, EventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new CameraInitFinishDelegate(BaslerCameraManger_CameraInitFinishEvent), new object[] { sender, e });
                return;
            }
            foreach (var item in CameraManger.CameraDic)
            {
                Thread.Sleep(20);
                item.Value.ImageEvent += Camera_ImageEvent;
            }
            if (CameraManger.CameraDic.ContainsKey(1))
            {
                cameraSelect = CameraManger.CameraDic[1];
                txtCurrentCamera.Text = string.Format("相机{0}", 1);
            }
            tabPanel.Dock = DockStyle.Fill;
        }


        public int cam_count = 0;

        private void Camera_ImageEvent(object sender, ImageEventArgs e)
        {

            //视频模式下不大量显示收到数据
            if (e.Command != Command.Video)
            {
                //watchCCDOneShotTm.Stop();
                //TimeSpan tm = watchCCDOneShotTm.Elapsed;
                //watchCCDOneShotTm.Reset();
                SetNotifyMessage(string.Format("相机{0}收到图像", e.CameraIndex));
                cam_count = e.CameraIndex;

            }
            //等待10s则图像处理超时
            if (dealMREventArray[e.CameraIndex - 1].WaitOne(10000) == false)
            {
                string message = string.Format("相机{0}图像处理超时,新图像被丢弃", e.CameraIndex);
                SetNotifyMessage(message);
                Util.WriteLog(this.GetType(), message);
                //图像被抛弃,直接释放返0
                e.CameraImage.Dispose();
                return;
            }

            if (e.CameraIndex > cameraCount)
            {
                SetNotifyMessage(string.Format("相机{0}收到图像,与相机总数不符!!", e.CameraIndex));
                return;
            }

            showImageHandler showImage = new showImageHandler(ShowImage);
            this.BeginInvoke(showImage, new object[] { e });
        }
        /// <summary>
        /// 显示来自相机的图像
        /// </summary>
        /// <param name="imageData"></param>
        /// <param name="command"></param>
        private void ShowImage(ImageEventArgs e)
        {
            //Common.Util.Notify("ShowImage..."+ e.CameraIndex.ToString());

            {
                if (e.CameraImage != null && e.CameraImage.IsInitialized())
                {
                    string cameraInfo = CameraManger.CameraDic[e.CameraIndex].GetCameraAcqInfo();
                    CameraShowUnitDic[e.CameraIndex].HWndUnit.CameraMessage = string.Format(
                       "相机{0} {1}", e.CameraIndex, cameraInfo);



                    if (CurrentImgArrary[e.CameraIndex - 1] != null && CurrentImgArrary[e.CameraIndex - 1].IsInitialized())
                    {
                        CurrentImgArrary[e.CameraIndex - 1].Dispose();
                    }

                    //if(EasyMath.hMap.IsInitialized())
                    //{
                    //    CurrentImgArrary[e.CameraIndex - 1] = e.CameraImage.MapImage(EasyMath.hMap);

                    //}
                    //else
                    //e.CameraImage = e.CameraImage.MedianImage("circle", 4, "mirrored");
                    {
                        CurrentImgArrary[e.CameraIndex - 1] = e.CameraImage;
                    }

                    //显示图像
                    HWndCtrl hWndCtrl = CameraShowUnitDic[e.CameraIndex].HWndUnit.HWndCtrl;



                    hWndCtrl.ClearList();
                    hWndCtrl.AddIconicVar(e.CameraImage);
                    hWndCtrl.Repaint();
                }

                if (e.Command >= Command.拍照位置1)
                {
                    //运行模式b
                    RunningImage(e, bIsTestMode);
                }

                if (e.Command == Command.Test && StatusManger.Instance.RuningStatus != RuningStatus.系统异常)
                {
                    //运行模式
                    RunningImage(e, false);
                }
                else if (e.Command == Command.Video && (bVideoTest[e.CameraIndex - 1] || (btnTestContinus.Text == "连续测试中")))
                {
                    //视频模式
                    RunningImage(e, bVideoTest[e.CameraIndex - 1] ? false : true);
                }

                else if (((e.Command == Command.OnShot) || (e.Command == Command.Calib)) && StatusManger.Instance.RuningStatus != RuningStatus.系统异常)
                {
                    //标定模式
                    RunningImage(e, true);
                }
                else
                {
                    //显示完成后如果没有其他处理就直接知识可以再次接受图像
                    dealMREventArray[e.CameraIndex - 1].Set();
                }
            }
        }
        #region 通知消息显示

        private delegate void SetNotifyMessageDelegate(string message, bool bRed);
        /// <summary>显示来自通信处理的消息</summary>
        /// <param name="message">要显示的消息</param>
        private void SetNotifyMessage(string message, bool bRed = false)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new SetNotifyMessageDelegate(SetNotifyMessage), new object[] { message, bRed });
                return;
            }
            DataGridViewRowCollection rows = dataGridViewMessage.Rows;

            // 1行追加+
            rows.Add();

            // 最終行
            DataGridViewCellCollection cells = rows[rows.Count - 1].Cells;

            cells["columnDateTime"].Value = DateTime.Now.ToString("HH:mm:ss:fff");
            cells["columnMessage"].Value = message;

            // 指定件数を超過したら先頭行を削除
            if (rows.Count > 1000)
            {
                rows.RemoveAt(0);
            }

            if (bRed)
            {
                int nn = dataGridViewMessage.CurrentCell.RowIndex;
                if (nn + 1 < rows.Count)
                {
                    dataGridViewMessage.Rows[nn + 1].DefaultCellStyle.ForeColor = Color.OrangeRed;
                }
            }
            if (rows.Count > 0)
                dataGridViewMessage.CurrentCell = this.dataGridViewMessage.Rows[rows.Count - 1].Cells[0];
        }
        #endregion

        private void button1_Click_1(object sender, EventArgs e)
        {
            dataGridViewMessage.Rows.Clear();
        }
        /// <summary>
        /// 用户登录表示这个控件是否使能
        /// </summary>
        /// <param name="isLogin"></param>
        public void LoginSetting(bool isLogin)
        {
            this.groupBoxUserSetting.Enabled = isLogin;
            this.btnDeleteResult.Enabled = isLogin;
            //this.btnRun.Enabled = isLogin;
            this.btn_quit.Enabled = isLogin;
            this.panelDgvTools.Enabled = isLogin;
            mainframe.设置ToolStripMenuItem.Enabled = isLogin;
            mainframe.文件ToolStripMenuItem.Enabled = isLogin;
            mainframe.button_save_file.Enabled = isLogin;
            mainframe.button_camera_set.Enabled = isLogin;

        }
        private void LoadProject()
        {
            try
            {
                //txtCurrentProjectPath.Text = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                //ToolBase.LoadParameter();
                InitResultTablte();
                IniStatus.curjobname = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                showTestmode.Text = IniStatus.curjobname;
                SetNotifyMessage("IniStatus.curjobname：" + IniStatus.curjobname);
                Util.writelogsss("IniStatus.curjobname：" + IniStatus.curjobname);
                foreach (var item in CameraManger.CameraDic)
                {
                    Tools.CameraPram cameraPram = Tools.ToolsFactory.GetCameraPram(item.Key);
                    if (IniHelper.SaveSetIni.Read($"{item.Key}", "曝光") == "")
                    {
                        item.Value.ShuterCur = (long)3900;
                    }
                    else
                    {
                        item.Value.ShuterCur = Convert.ToInt64(IniHelper.SaveSetIni.Read($"{item.Key}", "曝光"));
                    }
                    if (IniHelper.SaveSetIni.Read($"{item.Key}", "增益") == "")
                    {
                        item.Value.GainCur = (double)0;
                    }
                    else
                    {
                        item.Value.GainCur = Convert.ToDouble(IniHelper.SaveSetIni.Read($"{item.Key}", "增益"));
                    }
                    if (IniHelper.SaveSetIni.Read($"{item.Key}", "触发延时") == "")
                    {
                        item.Value.TriggerDelayAbs = (double)10;
                    }
                    else
                    {
                        item.Value.TriggerDelayAbs = Convert.ToDouble(IniHelper.SaveSetIni.Read($"{item.Key}", "触发延时"));
                    }
                    if (IniHelper.SaveSetIni.Read($"{item.Key}", "触发防抖") == "")
                    {
                        item.Value.LineDebouncerTimeAbs = (double)0;
                    }
                    else
                    {
                        item.Value.LineDebouncerTimeAbs = Convert.ToDouble(IniHelper.SaveSetIni.Read($"{item.Key}", "触发防抖"));
                    }
                    if (IniHelper.SaveSetIni.Read($"{item.Key}", "输出延时") == "")
                    {
                        item.Value.OutLineTime = (double)0;
                    }
                    else
                    {
                        item.Value.OutLineTime = Convert.ToDouble(IniHelper.SaveSetIni.Read($"{item.Key}", "输出延时"));
                    }
                    //if (IniHelper.SaveSetIni.Read($"{item.Key}", "图片角度") == "")
                    //{
                    //    item.Value.ImageAngle = (ImageAngle)Enum.Parse(typeof(ImageAngle),0, "图片角度"));
                    //}
                    //else
                    //{
                    //    item.Value.ImageAngle = (ImageAngle)Enum.Parse(typeof(ImageAngle),IniHelper.SaveSetIni.Read($"{item.Key}", "图片角度"));
                    //}
                    //if (IniHelper.SaveSetIni.Read($"{item.Key}", "相机使用状态") == "")
                    //{
                    //    item.Value.UseFlag = (double)0;
                    //}
                    //else
                    //{
                    //    item.Value.UseFlag = Convert.ToInt64(IniHelper.SaveSetIni.Read($"{item.Key}", "相机使用状态"));
                    //}
                    //List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(cameraSelect.CameraIndex);

                    // item.Value.ShuterCur = cameraPram.Shutter;
                    //item.Value.GainCur = cameraPram.Gain;
                    //item.Value.TriggerDelayAbs = cameraPram.TriggerDelayAbs;
                    //item.Value.LineDebouncerTimeAbs = cameraPram.LineDebouncerTimeAbs;
                    //item.Value.OutLineTime = cameraPram.OutLineTime;
                    //item.Value.ImageAngle = cameraPram.ImageAngle;
                    //item.Value.UseFlag = cameraPram.UseFlag;
                    Thread.Sleep(10);
                }

                //ToolsFactory.GtPos.Glass2MoWidth = -13.5;
                //ToolsFactory.GtPos.Glass2MoHeight = 77.5;

                InitDgvShow();
                InitBtnLayersVisible();
                //ToolsFactory.DevParam[1].glass2MoWidth = 43.57;
                //ToolsFactory.DevParam[1].glass2MoHeight = 47.57;

                //                 double x2 = 0.0,y2 = 0.0;
                //                 EasyMath.CaluNewXY(965.86, 1292.17,  ToolsFactory.GtPos.Glass2MoWidth, ToolsFactory.GtPos.Glass2MoHeight, 0.1721, ref x2, ref y2);

                ChangeSize(-1);
                if (CameraManger.CameraDic.Count > 0)
                {
                    Common.Util.Notify("相机参数设置完成");
                }

                //ng_count = ok_count = 0;
                ng_count = IniStatus.thengnum;
                ok_count = IniStatus.theoknum;

                DgvResultShow();
                //mainframe.Frame_Show.FrameConfig.RefushSetting();
                //                 mainframe.使用工位1ToolStripMenuItem.Checked = Tools.ToolsFactory.ListbStationEnable[0];
                //                 mainframe.使用工位2ToolStripMenuItem.Checked = Tools.ToolsFactory.ListbStationEnable[1];


                //mainframe.左右共用ToolStripMenuItem.Checked = (Tools.ToolsFactory.UseToolsMode == Tools.tgUseToolsMode.左右共用);

                //mainframe.左右分开ToolStripMenuItem.Checked = (Tools.ToolsFactory.UseToolsMode == Tools.tgUseToolsMode.左右分开);

                //if (Tools.tgUseToolsMode.左右分开 == Tools.ToolsFactory.UseToolsMode)
                //{
                //    mainframe.使用工位1ToolStripMenuItem.Visible = mainframe.使用工位2ToolStripMenuItem.Visible = true;
                //    mainframe.使用工位1ToolStripMenuItem.Checked = true;
                //}
                //else
                //{
                //    mainframe.使用工位1ToolStripMenuItem.Visible = mainframe.使用工位2ToolStripMenuItem.Visible = false;
                //}
                //int[] nn = new int[2] {1,2};
            }

            catch (Exception ex)
            {
                Common.Util.WriteLog(this.GetType(), ex);
                StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                Common.Util.Notify("项目加载异常--" + ex.Message);
            }
            try
            {
                if (null != plcFrm)
                {
                    //plcFrm.Dowload2PLC();
                }

                if (Tools.ToolsFactory.Rs232Param.Use)
                {
                    //PLC.PanasonicSerial.Instance.InitSerial();
                    //PLC.PanasonicSerial.Instance.ModbusTcpEvent += OnReceveModBusDataProc;

                    //PLC.PanasonicSerial.Instance.WriteDT("D2400", "D2409",Tools.ToolsFactory.Rs232Param.PlcData);
                }
                StatusManger.Instance.RuningStatus = RuningStatus.等待运行;
            }
            catch (Exception ex)
            {
                Common.Util.WriteLog(this.GetType(), ex);
                StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                Common.Util.Notify("plc通信异常");
            }

            UserSetting.Instance.SaveSetting();
        }

        private void InitResultTablte()
        {
            dtResult.Columns.Clear();
            //dtResult.Columns.Add("相机", typeof(string));

            dtResult.Columns.Add("良品", typeof(string));
            dtResult.Columns.Add("不良品", typeof(string));
            dtResult.Columns.Add("总数", typeof(string));


            dtResultShow = dtResult.Clone();
            dtResultShow.Rows.Clear();
            //for (int i = 0; i < IniStatus.Instance.CamearCount; i++)
            {
                DataRow dr = dtResultShow.NewRow();
                dr["良品"] = 0;
                dr["不良品"] = 0;
                dr["总数"] = 0;
                //dr["相机"] = "相机" + (i + 1);

                dtResultShow.Rows.Add(dr);
            }
            dgvResultShow.DataSource = dtResultShow;

            dgvResultShow.AllowUserToResizeColumns = false;
            dgvResultShow.AllowUserToResizeRows = false;
            dgvResultShow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResultShow.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            dgvResultShow.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResultShow.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            dgvResultShow.Columns[0].Frozen = true;

            dgvResultShow.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResultShow.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            dgvResultShow.Columns[1].Frozen = true;

            dgvResultShow.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResultShow.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;


            dgvResultShow.Columns[0].Width = 125;
            dgvResultShow.Columns[1].Width = 125;
            dgvResultShow.Columns[2].Width = 100;

        }


        /// <summary>
        /// 
        /// </summary>
        private int DoSendCCDData2Inovance(int ccdIdx, int x, int y, int r)
        {
            int nret = -1;
            int idx = 0;
            if (3 == ccdIdx || 4 == ccdIdx)//3,4号相机InvocModbus索引号为1
                idx = 1;

            if (1 == ccdIdx || 3 == ccdIdx)
            {
                StatusManger.Instance.InvocModbus[idx].Write(x, 1172);
                StatusManger.Instance.InvocModbus[idx].Write(y, 1168);
                StatusManger.Instance.InvocModbus[idx].Write(r, 1176);
            }
            else
            {
                StatusManger.Instance.InvocModbus[idx].Write(x, 1174);
                StatusManger.Instance.InvocModbus[idx].Write(y, 1170);
                StatusManger.Instance.InvocModbus[idx].Write(r, 1178);
            }
            return nret;
        }

        private void DoSendNgCmdToInovance(JobStation jobsta, Command cmd)
        {
        }


        // bool[] bCCDIsUsed = new bool[8];
        Stopwatch watchCCDOneShotTm = new Stopwatch();
        public void OnReceveModBusDataProc(object sender, ModbusEventArgs e)
        {

            int cmd = e.modcmd;//拍照的序号eg:1,2,3
            int addr = e.nStartAddr;//地址

            try
            {
                if (!proisrun)
                {
                    //this.serialPort1.Write("SA0100SB0100SC0100SD0100#");
                    Thread.Sleep(100);

                    //Thread.Sleep(100);
                }
                thekong = 0;
                proisrun = true;
            }
            catch (Exception ex)
            {
                //Common.Util.writelogsss(ex.Message);
                Util.writelogsss("OnReceveModBusDataProc抛出异常" + ex.Message);

            }

            listMesSN1.Clear();
            listMesSN2.Clear();
            listMesSN3.Clear();
            listMesSN4.Clear();


            dicMesSN1.Clear();
            dicMesSN2.Clear();
            dicMesSN3.Clear();
            dicMesSN4.Clear();

            if (CameraManger.CameraDic.Count > 0)
            {
                SetNotifyMessage("CameraManger.CameraDic.Count:" + CameraManger.CameraDic.Count.ToString());

                for (int i = 0; i < CameraManger.CameraDic.Count; i++)//采集4张图像
                {
                    Util.writelogsss("bCCDIsUSE[i]-" + i.ToString() + ":" + bCCDIsUSE[i].ToString());//bCCDIsUSE[i]=true
                    SetNotifyMessage("bCCDIsUSE[i]-" + i.ToString() + ":" + bCCDIsUSE[i].ToString());

                    if (bCCDIsUSE[i])//相机是否启用
                    {
                        // bCCDIsUsed[i] = false;
                        //SetNotifyMessage("bCCDIsUsed:" + i.ToString());

                        //if (0 == cmd)
                        {
                            //  g_bFinalIsOk = g_bIsOk[i] = true;
                            // g_bIsOk[i] = true;
                            bShowResult = false;
                            SetNotifyMessage("ToolsDic:" + i.ToString());

                            //foreach (var item in ToolsFactory.ToolsDic[i + 1])
                            //{
                            //    item.IsRuned = false;
                            //}
                        }
                        //SetNotifyMessage("cmd:" + cmd.ToString() + "Shutter:" + CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                        //if (item.ShotNo == 1)
                        {
                            g_bIsOk[i] = true;
                            //  bCCDIsUsed[i] = true;
                            List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                            //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[(int)(cmd)].Shutter;
                            //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[(int)(cmd - 1)].Gain;
                            //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":CameraManger.CameraDic.Count:" + CameraManger.CameraDic.Count.ToString() + ",行数880", Color.Red);
                            SetNotifyMessage("CameraManger.CameraDic.Count:" + CameraManger.CameraDic.Count.ToString());
                            SetNotifyMessage("cmd:" + cmd.ToString() + "Shutter:" + i.ToString());
                            //触发拍照
                            CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1);


                            //break;
                        }


                        Thread.Sleep(200);
                    }


                }
            }

            else
            {
                SetNotifyMessage("无可用的相机", true);
                outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3276132761,13" + ",行数901", Color.Red);
                lock(PLCSendLock)
                {
                    plcFrm.sendSingle("3276132761", 13);

                }
            }

            //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":hReceiveDataEvent.Set" + ",行数905", Color.Red);
            //plcFrm.hReceiveDataEvent.Set();
            #region

            //SetNotifyMessage("PLC recv :" + cmd.ToString());
            //if (CameraManger.CameraDic.Count > 0)
            //{
            //    for (int i = 0; i < CameraManger.CameraDic.Count; i++)
            //    {
            //        bCCDIsUsed[i] = false;
            //        //SetNotifyMessage("bCCDIsUsed:" + i.ToString());

            //        if (0 == cmd)
            //        {
            //            g_bFinalIsOk = g_bIsOk[i] = true;
            //            bShowResult = false;
            //            SetNotifyMessage("ToolsDic:" + i.ToString());

            //            foreach (var item in ToolsFactory.ToolsDic[i+1])
            //            {
            //                item.IsRuned = false;
            //            }
            //        }
            //        //SetNotifyMessage("cmd:" + cmd.ToString() + "Shutter:" + CameraManger.CameraDic[i + 1].ShuterCur.ToString());

            //        foreach (var item in ToolsFactory.ToolsDic[i + 1])
            //        {
            //            if (item.ShotNo == 1)
            //            {
            //                g_bIsOk[i] = true;
            //                bCCDIsUsed[i] = true;
            //                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i+1);

            //                //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[(int)(cmd )].Shutter;
            //                //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[(int)(cmd - 1)].Gain;

            //                SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ i.ToString());
            //                //CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + cmd - 1);


            //                break;
            //            }
            //        }
            //    }
            //}
            //else SetNotifyMessage("无可用的相机", true);
            #endregion

        }
        /// <summary>
        /// 读码器读码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void OnReceveModBusDataProc2(object sender, ModbusEventArgs e)
        {
            Thread.Sleep(500);
            int cmd = e.modcmd;//拍照的序号eg:1,2,3
            int addr = e.nStartAddr;//地址

            try
            {
                ////发送运行指令start 网口发送send
                //string sendMessage = "start";
                //Util.writelogsss("向读码器1：" + addr.ToString());
                //SetNotifyMessage("向读码器1：" + addr.ToString());
                //clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
                //Util.writelogsss("向读码器1发送消息：" + sendMessage);
                ////通过clientSocket接收数据  
                //int receiveLength = clientSocket_1.Receive(result);
                //code1 = Encoding.ASCII.GetString(result, 0, receiveLength);
                //Util.writelogsss("接收读码器1条码：" + code1);
                //txt_code1.Text = code1;
                //lbl_code1State.Text = "未过站";
                //lbl_code1State.BackColor = Color.Transparent;
                //lbl_code1State.ForeColor = Color.Black;





                //clientSocket_3.Send(Encoding.ASCII.GetBytes(sendMessage));
                //Util.writelogsss("向读码器3发送消息：" + sendMessage);
                ////通过clientSocket接收数据  
                //int receiveLength3 = clientSocket_3.Receive(result);
                //code2 = Encoding.ASCII.GetString(result, 0, receiveLength3);
                //Util.writelogsss("接收读码器2条码：" + code2);
                //txt_code2.Text = code2;
                //lbl_code2State.Text = "未过站";
                //lbl_code2State.BackColor = Color.Transparent;
                //lbl_code2State.ForeColor = Color.Black;


                //clientSocket_4.Send(Encoding.ASCII.GetBytes(sendMessage));
                //Util.writelogsss("向读码器3发送消息：" + sendMessage);
                ////通过clientSocket接收数据  
                //int receiveLength4 = clientSocket_4.Receive(result);
                //code3 = Encoding.ASCII.GetString(result, 0, receiveLength4);
                //Util.writelogsss("接收读码器3条码：" + code3);
                //txt_code3.Text = code3;
                //lbl_code3State.Text = "未过站";
                //lbl_code3State.BackColor = Color.Transparent;
                //lbl_code3State.ForeColor = Color.Black;

                //clientSocket_2.Send(Encoding.ASCII.GetBytes(sendMessage));
                //Util.writelogsss("向读码器4发送消息：" + sendMessage);
                ////通过clientSocket接收数据  
                //int receiveLength2 = clientSocket_2.Receive(result);
                //code4 = Encoding.ASCII.GetString(result, 0, receiveLength2);
                //Util.writelogsss("接收读码器4条码：" + code4);
                //txt_code4.Text = code4;
                //lbl_code4State.Text = "未过站";
                //lbl_code4State.BackColor = Color.Transparent;
                //lbl_code4State.ForeColor = Color.Black;
                //SetNotifyMessage("接收读码器1条码：" + code1);
                //SetNotifyMessage("接收读码器2条码：" + code2);
                //SetNotifyMessage("接收读码器3条码：" + code3);
                //SetNotifyMessage("接收读码器4条码：" + code4);

                ////g_bFinalIsOk = true;
                //if (code1 == "NoRead")
                //{
                //    g_bFinalIsOk = false;
                //}
                g_bFinalIsOk = true;


                lock (PLCSendLock)
                {
                    plcFrm.sendSingle("3272132721", g_bFinalIsOk ? 2 : 12);
                    Util.writelogsss("3272132721：" + (g_bFinalIsOk ? 2 : 12));
                    //g_bFinalIsOk = true;
                    //if (code2 == "NoRead")
                    //{
                    //    g_bFinalIsOk = false;
                    //}
                    plcFrm.sendSingle("3272232722", g_bFinalIsOk ? 2 : 12);
                    Util.writelogsss("3272232722：" + (g_bFinalIsOk ? 2 : 12));

                    //g_bFinalIsOk = true;
                    //if (code3 == "NoRead")
                    //{
                    //    g_bFinalIsOk = false;
                    //}
                    plcFrm.sendSingle("3272332723", g_bFinalIsOk ? 2 : 12);
                    Util.writelogsss("3272332723：" + (g_bFinalIsOk ? 2 : 12));

                    //g_bFinalIsOk = true;
                    //if (code4 == "NoRead")
                    //{
                    //    g_bFinalIsOk = false;
                    //}
                    plcFrm.sendSingle("3272432724", g_bFinalIsOk ? 2 : 12);
                    Util.writelogsss("3272432724：" + (g_bFinalIsOk ? 2 : 12));

                    //g_bFinalIsOk = true;
                    //if (code1 == "NoRead" || code2 == "NoRead" || code3 == "NoRead" || code4 == "NoRead")
                    //{
                    //    g_bFinalIsOk = false;
                    //}
                    int nval = g_bFinalIsOk ? 2 : 12;
                    plcFrm.sendSingle("3276032760", 2);
                }

        
                //if(PUSHfisrt)
                //{
                //    code01 = code1;
                //    code02 = code2;
                //    code03 = code3;
                //    code04 = code4;

                //    PUSHfisrt = false;

                //}
                //else
                //{
                //    code11 = code1;
                //    code12 = code2;
                //    code13 = code3;
                //    code14 = code4;

                //    PUSHfisrt = true;
                //}



                plcFrm.hReceiveDataEvent2.Set();

                //Util.writelogsss("plcFrm.hReceiveDataEvent2.Set()");


                //if (!proisrun)
                //{
                //    //this.serialPort1.Write("SA0100SB0100SC0100SD0100#");
                //    Thread.Sleep(100);

                //    //Thread.Sleep(100);
                //}
                //thekong = 0;
                //proisrun = true;
            }
            catch (Exception ex)
            {
                lock (PLCSendLock)
                {
                    plcFrm.sendSingle("3276032760", 12);

                }

                //Common.Util.writelogsss(ex.Message);
                Util.writelogsss("OnReceveModBusDataProc抛出异常" + ex.Message);

            }




        }
        /// <summary>
        /// 皮带状态读取
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        public void MESupLoadState(Label label)
        {
            if (label.InvokeRequired)
            {
                this.Invoke(new Action(() => {
                    if (MESEnable)
                    {
                        if (!FOUND_NG_ALL)
                        {
                            label.Text = "过站成功";
                            label.BackColor = Color.Green;
                            label.ForeColor = Color.White;
                        }
                        else
                        {
                            label.Text = "过站失败";
                            label.BackColor = Color.Red;
                            label.ForeColor = Color.White;
                        }
                    }
                    else
                    {
                        label.Text = "MES不过站";
                        label.BackColor = Color.Transparent;
                        label.ForeColor = Color.Black;
                    }
                }));
            }
            else
            {
                if (MESEnable)
                {
                    if (!FOUND_NG_ALL)
                    {
                        label.Text = "过站成功";
                        label.BackColor = Color.Green;
                        label.ForeColor = Color.White;
                    }
                    else
                    {
                        label.Text = "过站失败";
                        label.BackColor = Color.Red;
                        label.ForeColor = Color.White;
                    }
                }
                else
                {
                    label.Text = "MES不过站";
                    label.BackColor = Color.Transparent;
                    label.ForeColor = Color.Black;
                }
            }
           

        }
        int index = 0;
        /// <summary>
        /// 发送相机结果
        /// </summary>
        /// <param name="ccdIdx">索引到的相机号1234</param>
        /// <param name="g_bFinalIsOk">采集图像查找模版是否ok</param>
        /// <param name="ccdflag"></param>
        /// <returns></returns>
        private bool DoSendCCDResult2Inovance(int ccdIdx, bool g_bFinalIsOk, int ccdflag = 0)
        {
            //这个方法会进来4次
            //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":ccdIdx:" +ccdIdx.ToString()+ ",行数1132", Color.Red);
            //g_bFinalIsOk = true;
            if (1 == ccdIdx && bCCDIsUSE[0] == true)//相机索引==1，
            {
                bCCDIsRuned[0] = true;
            }
            if (2 == ccdIdx && bCCDIsUSE[1] == true)
            {
                bCCDIsRuned[1] = true;
            }
            if (3 == ccdIdx && bCCDIsUSE[2] == true)
            {
                bCCDIsRuned[2] = true;
            }
            if (4 == ccdIdx && bCCDIsUSE[3] == true)
            {
                bCCDIsRuned[3] = true;
            }
            if (5 == ccdIdx && bCCDIsUSE[4] == true)
            {
                bCCDIsRuned[4] = true;
            }
            if (6 == ccdIdx && bCCDIsUSE[5] == true)
            {
                bCCDIsRuned[5] = true;
            }
            if (7 == ccdIdx && bCCDIsUSE[6] == true)
            {
                bCCDIsRuned[6] = true;
            }
            bool therrrr = bCCDIsRuned[0];
            for (int i = 0; i < cameraCount; i++)
            {
                therrrr = therrrr && bCCDIsRuned[i];
            }


            if (therrrr)
            {
                //plcFrm.hReceiveDataEvent.Set();

                for (int i = 0; i < cameraCount; i++)
                {
                    bCCDIsRuned[i] = false;
                }
                for (int i = 0; i < cameraCount; i++)
                {
                    if (!g_bIsOk[i])
                    {
                        g_bFinalIsOk = false;
                        break;
                    }
                }

                bShowResult = true;

                try
                {
                    if (g_bFinalIsOk)//
                    {
                        #region MyRegion
                        timer_Send_Keys.Enabled = true;
                        try
                        {

                            dicMesSN1 = dicMesSN1.OrderBy(d => d.Key).ToDictionary(k => k.Key, v => v.Value);
                            // string thesss = "";
                            foreach (var d in dicMesSN1)
                            {
                                listMesSN1.Add(d.Value);
                                // thesss += d.Value + ",";
                                //writelogsss("listMesSN :" + d.Value);

                            }
                            dicMesSN2 = dicMesSN2.OrderBy(d => d.Key).ToDictionary(k => k.Key, v => v.Value);
                            // string thesss = "";
                            foreach (var d in dicMesSN2)
                            {
                                listMesSN2.Add(d.Value);
                                // thesss += d.Value + ",";
                                //writelogsss("listMesSN :" + d.Value);

                            }

                            dicMesSN3 = dicMesSN3.OrderBy(d => d.Key).ToDictionary(k => k.Key, v => v.Value);
                            // string thesss = "";
                            foreach (var d in dicMesSN3)
                            {
                                listMesSN3.Add(d.Value);
                                // thesss += d.Value + ",";
                                //writelogsss("listMesSN :" + d.Value);

                            }


                            dicMesSN4 = dicMesSN4.OrderBy(d => d.Key).ToDictionary(k => k.Key, v => v.Value);
                            // string thesss = "";
                            foreach (var d in dicMesSN4)
                            {
                                listMesSN4.Add(d.Value);
                                // thesss += d.Value + ",";
                                //writelogsss("listMesSN :" + d.Value);

                            }
                            //if (cbx_hedui_bendi.Checked)
                            //{
                            //    dicMesSN2 = dicMesSN2.OrderBy(d => d.Key).ToDictionary(k => k.Key, v => v.Value);
                            //    // string thesss = "";
                            //    foreach (var d in dicMesSN2)
                            //    {
                            //        listMesSN2.Add(d.Value);
                            //        // thesss += d.Value + ",";
                            //        //writelogsss("listMesSN :" + d.Value);

                            //    }
                            //}


                        }
                        catch (Exception ex)
                        {
                            //g_bFinalIsOk = false;

                            writelogsss(ex.Message);
                            SetNotifyMessage(ex.Message);
                            //label10.ForeColor = Color.Red;
                            //label10.Text = "MES发送异常";
                        }
                        #endregion
                    }
                    #region 保存图像
                    string SN = "";
                    DateTime dt1 = DateTime.Now;
                    SN = dt1.ToString("HH_mm_ss_fff");


                    codeUSE1 = "NoRead";
                    codeUSE2 = "NoRead";
                    codeUSE3 = "NoRead";
                    codeUSE4 = "NoRead";


                    if (dicMesSN1.ContainsKey(1))
                    {
                        //SN = dicMesSN[1];
                        if (dicMesSN1[1].Length > 6)
                        {
                            codeUSE1 = dicMesSN1[1];
                            nocode1 = false;

                        }
                        else
                        {

                            nocode1 = true;
                        }
                        Util.writelogsss("dicMesSN1[1]：" + dicMesSN1[1]);

                    }

                    if (dicMesSN2.ContainsKey(1))
                    {
                        //SN = dicMesSN[1];
                        if (dicMesSN2[1].Length > 6)
                        {
                            codeUSE2 = dicMesSN2[1];
                            nocode2 = false;

                        }
                        else
                        {
                            nocode2 = true;

                        }
                        Util.writelogsss("dicMesSN2[1]：" + dicMesSN2[1]);

                    }

                    if (dicMesSN3.ContainsKey(1))
                    {
                        //SN = dicMesSN[1];
                        if (dicMesSN3[1].Length > 6)
                        {
                            codeUSE3 = dicMesSN3[1];
                            nocode3 = false;

                        }
                        else
                        {
                            nocode3 = true;

                        }
                        Util.writelogsss("dicMesSN3[1]：" + dicMesSN3[1]);

                    }
                    if (dicMesSN4.ContainsKey(1))
                    {
                        //SN = dicMesSN[1];
                        if (dicMesSN4[1].Length > 6)
                        {
                            codeUSE4 = dicMesSN4[1];
                            nocode4 = false;

                        }
                        else
                        {
                            nocode4 = true;
                            //codeUSE4 == "NoRead"
                        }
                        Util.writelogsss("dicMesSN4[1]：" + dicMesSN4[1]);

                    }

                    SetNotifyMessage(SN);
                    IniStatus.codevalue = SN;
                    for (int i = 0; i < cameraCount; i++)
                    {
                        Save2DImage(i + 1, SN, g_bIsOk[i]);//保存图像到d盘
                        //保存图像到服务器
                        if (IniStatus.Instance.IsServerEnable)
                        {
                            Util.writelogsss(DateTime.Now.ToString("HH:mm:ss") + ":准备将图片上传服务器");

                            //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":准备将图片上传服务器", Color.Black);
                        }
                        else
                        {
                            Util.writelogsss(DateTime.Now.ToString("HH:mm:ss") + ":图片保存服务器未打开，不进行图片上传服务器");

                            //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":图片保存服务器未打开，不进行图片上传服务器", Color.Black);
                        }

                    }
                    txt_code1.Text = codeUSE1;
                    txt_code2.Text = codeUSE2;
                    txt_code3.Text = codeUSE3;

                    txt_code4.Text = codeUSE4;


                    #endregion
                    //CCD1Rgelust();
                    //CCD2Rgelust();
                    //CCD3Rgelust();
                    //CCD4Rgelust();

                    // isOk = g_bFinalIsOk;
                    #region 核对数据
                    try
                    {
                        //bendi_heidui();

                    }
                    catch (Exception ex)
                    {


                        writelogsss(" bendi_heidui();" + ex.Message);
                        SetNotifyMessage(" bendi_heidui();" + ex.Message);
                        //label10.ForeColor = Color.Red;
                        //label10.Text = "MES发送异常";
                    }
                    #endregion

                    #region 显示数据
                    //try
                    //{
                    //    if (!codesave.Contains(SN))
                    //    {
                    //        //if (isOk) ok_count++;
                    //        //else ng_count3d++;
                    //        //if (bCCDIsRuned[0] && bCCDIsRuned[1] && bCCDIsRuned[1] && bCCDIsRuned[0])
                    //        if (g_bFinalIsOk) ok_count++;
                    //        else ng_count++;

                    //        DgvResultShow();



                    //        if (codesave.Count > 200)
                    //        {
                    //            codesave.RemoveAt(0);
                    //        }
                    //        codesave.Add(SN);

                    //        File.WriteAllLines(strPath, codesave);

                    //    }

                    //}
                    //catch (Exception ex)
                    //{


                    //    writelogsss(ex.Message);
                    //    SetNotifyMessage(ex.Message);
                    //    //label10.ForeColor = Color.Red;
                    //    //label10.Text = "MES发送异常";
                    //}
                    #endregion

                    try
                    {

                        if (g_bFinalIsOk)
                        {
                            SoundPlayer soundp = new SoundPlayer("pass.wav");
                            soundp.Play();
                        }
                        else
                        {

                            SoundPlayer soundp = new SoundPlayer("NG.wav");
                            soundp.Play();
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("上传失败：" + ex.ToString());
                        writelogsss("MES发送异常：" + ex.Message);
                        SetNotifyMessage("MES发送异常：" + ex.Message);


                    }

                    listMesSN1.Clear();
                    listMesSN2.Clear();
                    listMesSN3.Clear();
                    listMesSN4.Clear();


                    dicMesSN1.Clear();
                    dicMesSN2.Clear();
                    dicMesSN3.Clear();
                    dicMesSN4.Clear();


                    DgvResultShow();

                    //Thread.Sleep(1000);
                    //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":i的值" + i.ToString(), Color.Black);
                    bool upLoadRuset1 = false;
                    bool upLoadRuset2 = false;
                    bool upLoadRuset3 = false;
                    bool upLoadRuset4 = false;

                    //if (USEfisrt)
                    //{
                    //    codeUSE1 = code01;
                    //    codeUSE2 = code02;
                    //    codeUSE3 = code03;
                    //    codeUSE4 = code04;

                    //    USEfisrt = false;

                    //}
                    //else
                    //{
                    //    codeUSE1 = code11;
                    //    codeUSE2 = code12;
                    //    codeUSE3 = code13;
                    //    codeUSE4 = code14;

                    //    USEfisrt = true;
                    //}



                    #region 图像1上传mes与发信号
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":相机1", Color.Black);
                    if (g_bIsOk[0])
                    {
                        ok_count++;

                        if (codeUSE1 == "NoRead")
                        {
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测条码1NG，不上传MES", Color.Red);
                            SetNotifyMessage("检测条码1NG，不上传MES");

                            lock(PLCSendLock)
                            {
                                plcFrm.sendSingle("3273132731", 13);

                            }
                            Util.writelogsss("3273132731---13" + "检测条码1NG，不上传MES");
                        }
                        else
                        {
                            SetNotifyMessage("检测图像1ok，准备上传MES");
                            //Util.writelogsss("3273132731---3" + "检测图像1ok，准备上传MES");
                            //上传code
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像1ok，准备上传MES", Color.Black);

                            FOUND_NG_ALL = true;
                            send_logo111(codeUSE1);
                            //MESupLoadState(lbl_code1State);
                            if (MESEnable)
                            {
                                if (!FOUND_NG_ALL)
                                {
                                    lbl_code1State.Text = "过站成功";
                                    lbl_code1State.BackColor = Color.Green;
                                    lbl_code1State.ForeColor = Color.White;
                                }
                                else
                                {
                                    lbl_code1State.Text = "过站失败";
                                    lbl_code1State.BackColor = Color.Red;
                                    lbl_code1State.ForeColor = Color.White;
                                }
                            }
                            else
                            {
                                lbl_code1State.Text = "MES不过站";
                                lbl_code1State.BackColor = Color.Transparent;
                                lbl_code1State.ForeColor = Color.Black;
                            }


                            lock (PLCSendLock)
                            {
                                if (MESEnable)
                                {
                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":FOUND_NG_ALL---" + FOUND_NG_ALL.ToString(), Color.Black);
                                    if (!FOUND_NG_ALL)
                                    {
                                        Util.writelogsss("3273132731, 3");

                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273132731,3", Color.Green);
                                        //Util.writelogsss("plcFrm.sendSingle" + ":3273132731,3");

                                        plcFrm.sendSingle("3273132731", 3);//3273132731


                                    }
                                    else
                                    {
                                        Util.writelogsss("3273132731, 13");

                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273132731,13", Color.Red);
                                        plcFrm.sendSingle("3273132731", 13);//3273132731


                                    }
                                }
                                else
                                {
                                    Util.writelogsss("3273132731, 3");

                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273132731,3", Color.Green);
                                    plcFrm.sendSingle("3273132731", 3);


                                }
                            }

                        }
                        upLoadRuset1 = true;
                    }
                    else
                    {

                        send_logoNG(codeUSE1);
                        if (!FOUND_NG_mes && !nocode1)
                        {
                            ng_count++;

                        }
                        lbl_code1State.Text = "MES不过站";
                        lbl_code1State.BackColor = Color.Transparent;
                        lbl_code1State.ForeColor = Color.Black;

                        DgvResultShow();
                        SetNotifyMessage("检测图像1NG，不上传MES");
                        Util.writelogsss("3273132731---13" + "检测图像1NG，不上传MES");
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273132731, 13", Color.Red);
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像1NG，不上传MES", Color.Red);

                        plcFrm.sendSingle("3273132731", 13);
                        upLoadRuset1 = true;
                    }
                    //plcFrm.hReceiveDataEvent.Set();
                    //Util.writelogsss("plcFrm.sendSingle(nval);信号发送完成");
                    #endregion

                    #region 图像2上传mes与发信号
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":相机2", Color.Black);
                    if (g_bIsOk[1])
                    {
                        ok_count++;
                        if (codeUSE2 == "NoRead")
                        {
                            SetNotifyMessage("检测条码2NG，不上传MES");
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测条码2NG，不上传MES", Color.Red);
                            plcFrm.sendSingle("3273232732", 13);
                        }
                        else
                        {
                            SetNotifyMessage("检测图像2ok，准备上传MES");
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像2ok，准备上传MES", Color.Black);
                            //上传code
                            FOUND_NG_ALL = true;

                            send_logo111(codeUSE2);
                            //MESupLoadState(lbl_code2State);

                            if (MESEnable)
                            {
                                if (!FOUND_NG_ALL)
                                {
                                    lbl_code2State.Text = "过站成功";
                                    lbl_code2State.BackColor = Color.Green;
                                    lbl_code2State.ForeColor = Color.White;
                                }
                                else
                                {
                                    lbl_code2State.Text = "过站失败";
                                    lbl_code2State.BackColor = Color.Red;
                                    lbl_code2State.ForeColor = Color.White;
                                }
                            }
                            else
                            {
                                lbl_code2State.Text = "MES不过站";
                                lbl_code2State.BackColor = Color.Transparent;
                                lbl_code2State.ForeColor = Color.Black;
                            }

                            lock (PLCSendLock)
                            {
                                if (MESEnable)
                                {
                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":FOUND_NG_ALL---" + FOUND_NG_ALL.ToString(), Color.Black);

                                    if (!FOUND_NG_ALL)
                                    {
                                        Util.writelogsss("3273232732, 3");


                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273232732,3", Color.Green);
                                        SetNotifyMessage("发送3273232732, 3");
                                        plcFrm.sendSingle("3273232732", 3);

                                    }
                                    else
                                    {
                                        Util.writelogsss("3273232732, 13");

                                        SetNotifyMessage("发送3273232732, 13", true);
                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273232732,13", Color.Red);
                                        plcFrm.sendSingle("3273232732", 13);

                                    }
                                }
                                else
                                {
                                    Util.writelogsss("3273232732, 3");

                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273232732,3", Color.Green);
                                    plcFrm.sendSingle("3273232732", 3);

                                }
                            }

                        }
                        upLoadRuset2 = true;
                    }
                    else
                    {
                        send_logoNG(codeUSE2);
                        if (!FOUND_NG_mes && !nocode2)
                        {
                            ng_count++;

                        }
                        lbl_code2State.Text = "MES不过站";
                        lbl_code2State.BackColor = Color.Transparent;
                        lbl_code2State.ForeColor = Color.Black;

                        SetNotifyMessage("检测图像2NG，不上传MES");
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273232732, 13", Color.Red);
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像2NG，不上传MES", Color.Red);


                        plcFrm.sendSingle("3273232732", 13);
                        upLoadRuset2 = true;

                    }
                    //plcFrm.hReceiveDataEvent.Set();
                    //Util.writelogsss("plcFrm.sendSingle(nval);信号发送完成");
                    #endregion

                    #region 图像3上传mes与发信号
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":相机3", Color.Black);
                    if (g_bIsOk[2])
                    {
                        ok_count++;

                        if (codeUSE3 == "NoRead")
                        {
                            //Util.writelogsss("3273232732, 13");

                            SetNotifyMessage("检测条码3NG，不上传MES");
                            Util.writelogsss("检测条码3NG");
                            plcFrm.sendSingle("3273332733", 13);

                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + "检测条码3NG，不上传MES", Color.Red);
                        }
                        else
                        {
                            SetNotifyMessage("检测图像3ok，准备上传MES");
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像3ok，准备上传MES", Color.Black);

                            //上传code

                            FOUND_NG_ALL = true;

                            send_logo111(codeUSE3);
                            //MESupLoadState(lbl_code3State);

                            if (MESEnable)
                            {
                                if (!FOUND_NG_ALL)
                                {
                                    lbl_code3State.Text = "过站成功";
                                    lbl_code3State.BackColor = Color.Green;
                                    lbl_code3State.ForeColor = Color.White;
                                }
                                else
                                {
                                    lbl_code3State.Text = "过站失败";
                                    lbl_code3State.BackColor = Color.Red;
                                    lbl_code3State.ForeColor = Color.White;
                                }
                            }
                            else
                            {
                                lbl_code3State.Text = "MES不过站";
                                lbl_code3State.BackColor = Color.Transparent;
                                lbl_code3State.ForeColor = Color.Black;
                            }


                            lock (PLCSendLock)
                            {
                                if (MESEnable)
                                {
                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":FOUND_NG_ALL---" + FOUND_NG_ALL.ToString(), Color.Black);
                                    if (!FOUND_NG_ALL)
                                    {
                                        Util.writelogsss("3273232733, 3");

                                        SetNotifyMessage("发送3273332733, 3");
                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273332733,3", Color.Green);
                                        plcFrm.sendSingle("3273332733", 3);

                                    }
                                    else
                                    {
                                        Util.writelogsss("3273232733, 13");

                                        SetNotifyMessage("发送3273332733, 13", true);
                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273332733,13", Color.Red);
                                        plcFrm.sendSingle("3273332733", 13);


                                    }
                                }
                                else
                                {
                                    Util.writelogsss("3273232733, 3");

                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273332733,3", Color.Green);
                                    plcFrm.sendSingle("3273332733", 3);
                                }
                            }



                        }
                        upLoadRuset3 = true;
                    }
                    else
                    {
                        //Util.writelogsss("3273232733, 3");
                        send_logoNG(codeUSE3);
                        if (!FOUND_NG_mes && !nocode3)
                        {
                            ng_count++;

                        }

                        lbl_code3State.Text = "MES不过站";
                        lbl_code3State.BackColor = Color.Transparent;
                        lbl_code3State.ForeColor = Color.Black;

                        SetNotifyMessage("检测图像3NG，不上传MES");
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273332733,13", Color.Red);

                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像3NG，不上传MES", Color.Red);
                        plcFrm.sendSingle("3273332733", 13);
                        upLoadRuset3 = true;
                    }
                    //Util.writelogsss("plcFrm.sendSingle(nval);信号发送完成");
                    #endregion

                    #region 图像4上传mes与发信号
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":相机4", Color.Black);
                    if (g_bIsOk[3])
                    {
                        ok_count++;

                        if (codeUSE4 == "NoRead")
                        {

                            Util.writelogsss("3273232734, 13");

                            SetNotifyMessage("检测条码4NG，不上传MES");
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273432734,13", Color.Red);
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测条码4NG，不上传MES", Color.Red);


                            plcFrm.sendSingle("3273432734", 13);


                        }
                        else
                        {
                            //上传code
                            SetNotifyMessage("检测图像4ok，准备上传MES");
                            outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像4ok，准备上传MES", Color.Black);
                            FOUND_NG_ALL = true;

                            send_logo111(codeUSE4);
                            //MESupLoadState(lbl_code4State);

                            if (MESEnable)
                            {
                                if (!FOUND_NG_ALL)
                                {
                                    lbl_code4State.Text = "过站成功";
                                    lbl_code4State.BackColor = Color.Green;
                                    lbl_code4State.ForeColor = Color.White;
                                }
                                else
                                {
                                    lbl_code4State.Text = "过站失败";
                                    lbl_code4State.BackColor = Color.Red;
                                    lbl_code4State.ForeColor = Color.White;
                                }
                            }
                            else
                            {
                                lbl_code4State.Text = "MES不过站";
                                lbl_code4State.BackColor = Color.Transparent;
                                lbl_code4State.ForeColor = Color.Black;
                            }


                            lock (PLCSendLock)
                            {
                                if (MESEnable)
                                {
                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":FOUND_NG_ALL---" + FOUND_NG_ALL.ToString(), Color.Black);
                                    if (!FOUND_NG_ALL)
                                    {

                                        Util.writelogsss("发送3273432734, 3");

                                        SetNotifyMessage("发送3273432734, 3");
                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273432734,3", Color.Green);
                                        plcFrm.sendSingle("3273432734", 3);

                                    }
                                    else
                                    {
                                        Util.writelogsss("3273232734, 13");

                                        SetNotifyMessage("发送3273432734, 13", true);
                                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273432734,13", Color.Red);
                                        plcFrm.sendSingle("3273432734", 13);

                                    }
                                }
                                else
                                {
                                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273432734,3", Color.Green);
                                    Util.writelogsss("3273232734, 3");

                                    plcFrm.sendSingle("3273432734", 3);
                                }
                            }

                        }
                        upLoadRuset4 = true;

                    }
                    else
                    {
                        send_logoNG(codeUSE4);
                        if (!FOUND_NG_mes && !nocode4)
                        {
                            ng_count++;

                        }
                        lbl_code4State.Text = "MES不过站";
                        lbl_code4State.BackColor = Color.Transparent;
                        lbl_code4State.ForeColor = Color.Black;


                        Util.writelogsss("检测图像4NG，不上传MES");
                        SetNotifyMessage("检测图像4NG，不上传MES");
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3273432734,13", Color.Red);

                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":检测图像4NG，不上传MES", Color.Red);
                        //SetNotifyMessage("检测NG，不上传MES");
                        plcFrm.sendSingle("3273432734", 13);
                        upLoadRuset4 = true;
                    }

                    DgvResultShow();

                    #endregion

                    if (upLoadRuset1 && upLoadRuset2 && upLoadRuset3 && upLoadRuset4)
                    {
                        int nval = g_bFinalIsOk ? 3 : 13;
                        //if (g_bIsOk[3] && g_bIsOk[2] && g_bIsOk[1] && g_bIsOk[0])
                        //{
                        //    nval = 3;
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3276132761," + nval.ToString() + ",1601行", Color.Black);

                        //}
                        //else
                        //{
                        //nval = 13;
                        //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3276132761," + nval.ToString() + ",1607行", Color.Red);

                        //}
                        //Thread.Sleep(100);
                        lock (PLCSendLock)
                        {
                            plcFrm.sendSingle("3276132761", nval);

                        }
                        Util.writelogsss("3276132761---" + nval.ToString());
                        outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":hReceiveDataEvent.Set" + ",行数1613", Color.Red);
                        plcFrm.hReceiveDataEvent.Set();
                        Util.writelogsss("plcFrm.sendSingle(3276132761--)" + nval.ToString() + "信号发送完成");
                    }


                }
                catch (Exception ex)
                {

                    listMesSN2.Clear();
                    listMesSN.Clear();
                    dicMesSN.Clear();
                    dicMesSN2.Clear();
                    g_bFinalIsOk = false;
                    int nval = g_bFinalIsOk ? 3 : 13;
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":3276132761," + nval.ToString() + ",1626行", Color.Red);
                    //Thread.Sleep(100);
                    plcFrm.sendSingle("3276132761", nval);
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":hReceiveDataEvent.Set" + ",行数1630", Color.Red);
                    Util.writelogsss(":hReceiveDataEvent.Set" + ",行数1630");
                    plcFrm.hReceiveDataEvent.Set();

                    writelogsss(ex.Message);
                    SetNotifyMessage(ex.Message);
                    //label10.ForeColor = Color.Red;
                    //label10.Text = "MES发送异常";
                }
            }
            return true;
        }

        #region NONE
        //else if (bCCDIsUsed[0]&&r==cameraCount)
        //{
        //    if (1 == ccdIdx)
        //    {

        //        int nval = isOk ? 1 : 2;

        //        plcFrm.sendSingle(nval);
        //        Util.Notify("发送结果" + nval);



        //    }
        //    else SetNotifyMessage("相机拍照序号不匹配-" + ccdIdx.ToString(), true);
        //}
        //else if (bCCDIsUsed[1]&&r==cameraCount)
        //{
        //    if (2 == ccdIdx)
        //    {
        //        int nval = isOk ? 1 : 2;

        //        plcFrm.sendSingle(nval);
        //        Util.Notify("发送结果" + nval);
        //    }
        //    else SetNotifyMessage("相机拍照序号不匹配-" + ccdIdx.ToString(), true);
        //}
        //if (null != plcFrm)
        //{
        //    Thread.Sleep(600);
        //    plcFrm.sendSingle(1);


        //}  
        #endregion

        /// <summary>
        /// 保存2d图像到本地
        /// </summary>
        /// <param name="theinx">相机索引号</param>
        /// <param name="codes">条码值</param>
        /// <param name="there">当前采集图像是否ok</param>
        private void Save2DImage(int theinx, string codes, bool there)
        {
            //theimage2d = CameraShowUnitDic[4].HWndUnit.HWndCtrl.getWndImage();
            //theimage2dS = CameraShowUnitDic[4].HWndUnit.HWndCtrl.DumpWindows();
            DateTime dt1 = DateTime.Now;
            string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
            try
            {
                Util.writelogsss("开始保存2D图");

                string NGsubImagePath = "";

                string NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
"\\NgImage" + "\\" + codes + "\\相机" + theinx.ToString() + "\\";

                NGImagePath += NGsubImagePath;
                //imageData.CameraImage.WriteImage("tiff", 0, NGImagePath + timeNow + ".tiff");
                if (!there)//采集图像ng就保存ng图像
                {
                    SaveImage(NGImagePath + codes + "_" + dt1.ToString("HHmmssfff") + ".jpg", theinx, 0);

                }

                //string NGImagePath2 = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\" + codes + "\\相机" + theinx.ToString() + "\\";
                string NGImagePath2 = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\" + codes + "\\";

                NGImagePath2 += NGsubImagePath;
                string imagename = codes + "_" + dt1.ToString("HHmmssfff") + "_" + theinx.ToString() + ".jpg";
                //string imagename = codes + "_" + dt1.ToString("HHmmssfff") + ".jpg";

                NGImagePath2 += imagename;
                Util.writelogsss("上传图片路径：" + NGImagePath2);
                //保存整体图像1234
                SaveImage(NGImagePath2, theinx, 1);
                Thread.Sleep(30);
                Util.writelogsss("上传图片名称：" + imagename);
                //if (1 == theinx)
                //{
                //    Image memory = new Bitmap(this.Width, this.Height);
                //    Graphics g = Graphics.FromImage(memory);
                //    g.CopyFromScreen(this.Left, this.Top, 0, 0, new Size(this.Width, this.Height)); //这里是截屏核心代码

                //    //string ss = btn_sn.Text;
                //    //if (ss.Contains("/"))
                //    //{
                //    //    ss = ss.Replace("/", "");
                //    //}
                //    //string FilePath = Module1.way + ":\\错误图片\\" + DateTime.Now.ToString("yyyyMMdd") + "\\" + ss + "_" + tm + ".JPEG";
                //    //memory.Save(FilePath);
                //    memory.Save(NGImagePath2);


                //    if (IniStatus.ftpchoose == "true")
                //    {
                //        UploadECCInvoice_Intranet(NGImagePath2, imagename);
                //    }
                //}
                if (IniStatus.ftpchoose == "true")//如果采用ftp上传
                {
                    UploadECCInvoice_Intranet(NGImagePath2, imagename);
                }
                if (IniStatus.sharedchoose == "true")//采用共享上传
                {
                    UploadECCInvoice_IntranetShared(NGImagePath2, imagename);
                }
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("相机{0}异常图像保存异常", theinx));
            }
        }
        /// <summary>
        /// 保存2d图像到服务器
        /// </summary>
        /// <param name="theinx">相机索引号</param>
        /// <param name="codes">条码值</param>
        /// <param name="there">当前采集图像是否ok</param>
        //        private void Save2DImageInServer(int theinx, string codes, bool there)
        //        {
        //            //theimage2d = CameraShowUnitDic[4].HWndUnit.HWndCtrl.getWndImage();
        //            //theimage2dS = CameraShowUnitDic[4].HWndUnit.HWndCtrl.DumpWindows();
        //            DateTime dt1 = DateTime.Now;
        //            string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
        //            try
        //            {
        //                Util.writelogsss("开始保存2D图");

        //                string NGsubImagePath = "";

        //                string NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
        //"\\NgImage" + "\\" + codes + "\\相机" + theinx.ToString() + "\\";

        //                NGImagePath += NGsubImagePath;
        //                //imageData.CameraImage.WriteImage("tiff", 0, NGImagePath + timeNow + ".tiff");
        //                if (!there)//采集图像ng就保存ng图像
        //                {
        //                    SaveImage(NGImagePath + codes + "_" + dt1.ToString("HHmmssfff") + ".jpg", theinx, 0);

        //                }

        //                //string NGImagePath2 = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\" + codes + "\\相机" + theinx.ToString() + "\\";
        //                string NGImagePath2 = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\" + codes + "\\";

        //                NGImagePath2 += NGsubImagePath;
        //                string imagename = codes + "_" + dt1.ToString("HHmmssfff") + "_" + theinx.ToString() + ".jpg";
        //                //string imagename = codes + "_" + dt1.ToString("HHmmssfff") + ".jpg";

        //                NGImagePath2 += imagename;
        //                Util.writelogsss("上传图片路径：" + NGImagePath2);
        //                //保存整体图像1234
        //                SaveImage(NGImagePath2, theinx, 1);
        //                Thread.Sleep(30);
        //                Util.writelogsss("上传图片名称：" + imagename);
        //                //if (1 == theinx)
        //                //{
        //                //    Image memory = new Bitmap(this.Width, this.Height);
        //                //    Graphics g = Graphics.FromImage(memory);
        //                //    g.CopyFromScreen(this.Left, this.Top, 0, 0, new Size(this.Width, this.Height)); //这里是截屏核心代码

        //                //    //string ss = btn_sn.Text;
        //                //    //if (ss.Contains("/"))
        //                //    //{
        //                //    //    ss = ss.Replace("/", "");
        //                //    //}
        //                //    //string FilePath = Module1.way + ":\\错误图片\\" + DateTime.Now.ToString("yyyyMMdd") + "\\" + ss + "_" + tm + ".JPEG";
        //                //    //memory.Save(FilePath);
        //                //    memory.Save(NGImagePath2);


        //                //    if (IniStatus.ftpchoose == "true")
        //                //    {
        //                //        UploadECCInvoice_Intranet(NGImagePath2, imagename);
        //                //    }
        //                //}
        //                if (IniStatus.ftpchoose == "true")
        //                {
        //                    UploadECCInvoice_Intranet(NGImagePath2, imagename);
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Util.writelogsss(ex.Message);
        //                SetNotifyMessage(string.Format("相机{0}异常图像保存异常", theinx));
        //            }
        //        }
        private void SaveImage(string files, int cameraIndex, int showng)
        {
            //DateTime dt1 = DateTime.Now;
            //string timeNow = dt1.ToString("HH_mm_ss_fff");
            //string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);

            //            string ImagePath = "D:\\生产图片\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
            //"\\" + jobsta.ToString()+"\\"+ timeNow+ files+ ".png";


            //SaveImage(NGImagePath + timeNow + ".png", imageData.CameraIndex);

            FileInfo fi = new FileInfo(files);
            if (!fi.Directory.Exists)
            {
                fi.Directory.Create();
            }

            if (CurrentImgArrary[cameraIndex - 1] == null || CurrentImgArrary[cameraIndex - 1].IsInitialized() == false)
            {
                SetNotifyMessage("图片保存失败，当前相机无图像数据 ");
                //return;
            }
            //if((null == hImg) ||(false== hImg.IsInitialized()))
            //{
            //    SetNotifyMessage("SaveImage当前相机无图像数据 ");
            //    return;
            //}
            //HImage imgSave = CurrentImgArrary[cameraIndex - 1].CopyImage();
            //HImage imgSave = CameraShowUnitDic[currentSettingIndex].HWndUnit.HWndCtrl.getWndImage();

            HImage imgSave = CameraShowUnitDic[cameraIndex].HWndUnit.HWndCtrl.getWndImage();

            if (showng > 0)//窗体图像
            {
                imgSave = CameraShowUnitDic[cameraIndex].HWndUnit.HWndCtrl.DumpWindows();

            }

            Task.Run(() =>
            {
                string s = Path.GetDirectoryName(files);
                //Common.FileAct.FileManger.DeleteOverflowFile(Path.GetDirectoryName(files), ngImageCount);
                imgSave.WriteImage("jpeg", 0, files);


                imgSave.Dispose();
            });
        }

        private void bendi_heidui()
        {
            if (cbx_hedui_bendi.Checked)
            {

                bool IsOK_Hedui_x = true; //默认OK
                try
                {
                    //=========================================================
                    int Int_Check_Base = (int)Txt_Check_Base.Value;
                    int Int_Check_Compare_1 = (int)Txt_Check_Compare_1.Value;
                    int Int_Check_Compare_2 = (int)Txt_Check_Compare_2.Value;
                    int Int_Check_Compare_3 = (int)Txt_Check_Compare_3.Value;
                    int Int_Check_Compare_4 = (int)Txt_Check_Compare_4.Value;
                    int Int_Check_Compare_5 = (int)Txt_Check_Compare_5.Value;
                    int Int_Check_Compare_6 = (int)Txt_Check_Compare_6.Value;
                    List<int> ListInt_Check_Compare = new List<int>();
                    if (Int_Check_Compare_1 > 0)
                    {
                        ListInt_Check_Compare.Add(Int_Check_Compare_1);

                    }
                    if (Int_Check_Compare_2 > 0)
                    {
                        ListInt_Check_Compare.Add(Int_Check_Compare_2);

                    }
                    if (Int_Check_Compare_3 > 0)
                    {
                        ListInt_Check_Compare.Add(Int_Check_Compare_3);

                    }
                    if (Int_Check_Compare_4 > 0)
                    {
                        ListInt_Check_Compare.Add(Int_Check_Compare_4);

                    }
                    if (Int_Check_Compare_5 > 0)
                    {
                        ListInt_Check_Compare.Add(Int_Check_Compare_5);

                    }
                    if (Int_Check_Compare_6 > 0)
                    {
                        ListInt_Check_Compare.Add(Int_Check_Compare_6);

                    }
                    //ListInt_Check_Compare.Add(Int_Check_Compare_1);

                    //ListInt_Check_Compare.Add(Int_Check_Compare_2);
                    //ListInt_Check_Compare.Add(Int_Check_Compare_3);
                    //ListInt_Check_Compare.Add(Int_Check_Compare_4);
                    //ListInt_Check_Compare.Add(Int_Check_Compare_5);
                    //ListInt_Check_Compare.Add(Int_Check_Compare_6);
                    //

                    int Int_NumMark = listMesSN2.Count; //最后一行为空不允许使用
                    if (Int_Check_Base == 0)
                    {
                        //基准为0不进行核对
                        IsOK_Hedui_x = true;
                        //Module1.outmsg(RichTextBox_guocheng, Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "自核对默认成功：基准选择项为第0行，不进行核对", Color.Black);
                        //Module1.writelog("自核对默认成功：基准选择为0行，不进行核对");
                    }
                    else if (Int_Check_Base > Int_NumMark)
                    {
                        //基准选择项超出列表范围不进行核对
                        IsOK_Hedui_x = true;
                        //Module1.outmsg(RichTextBox_guocheng, Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "自核对默认成功：基准选择项超出列表范围，不进行核对", Color.Black);
                        //Module1.writelog("自核对默认成功：基准选择项超出列表范围，不进行核对");
                    }
                    else
                    {
                        string Str_List_x = "";
                        for (int i = 1; i <= (ListInt_Check_Compare.Count); i++)
                        {
                            Str_List_x += System.Convert.ToString(ListInt_Check_Compare[i - 1].ToString());
                        }
                        //Module1.writelog("准备核对项列表为：" + Str_List_x);
                        writelogsss("准备核对项列表为：" + Str_List_x);
                        SetNotifyMessage("准备核对项列表为：" + Str_List_x);
                        //基准不为0进行核对
                        for (int i = 1; i <= (ListInt_Check_Compare.Count); i++)
                        {
                            //=========================================================================
                            //第二行及以后都和第一行一样则OK，否则NG
                            if (ListInt_Check_Compare[i - 1] <= (Int_NumMark + 1) && ListInt_Check_Compare[i - 1] > 0)
                            {
                                //=======================================
                                //第二行及以后都和第一行一样则OK，否则NG
                                string Str_Value_1_x = "";
                                string Str_Value_i_x = "";
                                if (nud_len_hou.Value == 0)
                                {
                                    //Str_Value_1_x = System.Convert.ToString(DataGridView_ma.Rows[Int_Check_Base - 1].Cells[2].Value);
                                    //Str_Value_i_x = System.Convert.ToString(DataGridView_ma.Rows[System.Convert.ToInt32(ListInt_Check_Compare[i - 1] - 1)].Cells[2].Value);
                                    Str_Value_1_x = System.Convert.ToString(listMesSN2[Int_Check_Base - 1]);
                                    Str_Value_i_x = System.Convert.ToString(listMesSN2[ListInt_Check_Compare[i - 1] - 1]);
                                    writelogsss("准备核对基准为：" + Str_Value_1_x);
                                    SetNotifyMessage("准备核对项为：" + Str_Value_i_x);

                                }
                                else
                                {
                                    int lll = 0;
                                    try
                                    {
                                        //lll = DataGridView_ma.Rows[Int_Check_Base - 1].Cells[2].Value.ToString().Length;
                                        lll = listMesSN2[Int_Check_Base - 1].Length;

                                    }
                                    catch (Exception)
                                    {

                                    }

                                    if (nud_len_hou.Value > lll)
                                    {
                                        nud_len_hou.Value = lll;
                                    }

                                    //Str_Value_1_x = Strings.Right(System.Convert.ToString(DataGridView_ma.Rows[Int_Check_Base - 1].Cells[2].Value), (int)nud_len_hou.Value);
                                    //Str_Value_i_x = Strings.Right(System.Convert.ToString(DataGridView_ma.Rows[System.Convert.ToInt32(ListInt_Check_Compare[i - 1] - 1)].Cells[2].Value), (int)nud_len_hou.Value);
                                    Str_Value_1_x = Strings.Right(listMesSN2[Int_Check_Base - 1], (int)nud_len_hou.Value);
                                    Str_Value_i_x = Strings.Right(listMesSN2[ListInt_Check_Compare[i - 1] - 1], (int)nud_len_hou.Value);
                                }

                                if (Str_Value_i_x.Trim() != "") //最后一行且空的不比对
                                {
                                    if (Str_Value_1_x != Str_Value_i_x)
                                    {
                                        //核对NG
                                        IsOK_Hedui_x = false;
                                        g_bFinalIsOk = false;
                                        //Module1.writelog("自核对失败，失败比较项：" + i.ToString() + "：" + Str_Value_i_x + " = NG");
                                        //Module1.outmsg(RichTextBox_guocheng, Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + ("自核对失败，失败比较项：" + i.ToString() + "：" + Str_Value_i_x + " = NG"), Color.Red);
                                        writelogsss("自核对失败，失败比较项：" + i.ToString() + "：" + Str_Value_i_x + " = NG");
                                        SetNotifyMessage("自核对失败，失败比较项：" + i.ToString() + "：" + Str_Value_i_x + " = NG", true);

                                    }
                                    else
                                    {
                                        //Module1.outmsg(RichTextBox_guocheng, Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + ("自核对项" + i.ToString() + "：" + Str_Value_i_x + " = OK"), Color.Green);

                                        //Module1.writelog("自核对项" + i.ToString() + "：" + Str_Value_i_x + " = OK");
                                        writelogsss("自核对项" + i.ToString() + "：" + Str_Value_i_x + " = OK");
                                        SetNotifyMessage("自核对项" + i.ToString() + "：" + Str_Value_i_x + " = OK");

                                    }
                                }
                                //=======================================
                            }
                            else
                            {
                                //=======================================说明
                                if (ListInt_Check_Compare[i - 1] > (Int_NumMark))
                                {
                                    //选择项目超过上限此核对项不进行核对
                                    //Module1.writelog("核对项" + i.ToString() + "OK：超出列表行数上限不进行核对");
                                    writelogsss("核对项" + i.ToString() + "OK：超出列表行数上限不进行核对");
                                    SetNotifyMessage("核对项" + i.ToString() + "OK：超出列表行数上限不进行核对");

                                }
                                if (ListInt_Check_Compare[i - 1] == 0)
                                {
                                    //选择项目超过上限此核对项不进行核对
                                    //Module1.writelog("核对项" + i.ToString() + "OK：核对行为0不进行核对");
                                    writelogsss("核对项" + i.ToString() + "OK：核对行为0不进行核对");
                                    SetNotifyMessage("核对项" + i.ToString() + "OK：核对行为0不进行核对");
                                }
                                //=======================================
                            }
                            //=========================================================================
                        }
                    }
                }
                catch (Exception ex)
                {
                    //核对NG
                    IsOK_Hedui_x = false;
                    //FOUND_NG_ALL = true;
                    g_bFinalIsOk = false;
                    writelogsss("自核对失败：" + ex.ToString());
                    SetNotifyMessage("自核对失败：" + ex.ToString(), true);
                    //Module1.writelog("自核对失败：" + ex.ToString());
                    //Module1.outmsg(RichTextBox_guocheng, Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + ("自核对失败：" + ex.ToString()), Color.Red);
                }
            }
        }

        List<string> listRunToolItem = new List<string>();
        //double avgAngle = 0.0;
        //int runCount = 0;
        //bool bSaveImage = false;
        HTuple qx = new HTuple();
        HTuple qy = new HTuple();
        //double takepartDefaultX;//
        //double takepartDefaultY;//
        HImage[] hCamImage = new HImage[8];//缓存四次拍照的8张图像

        tagPos2[] curDetachPartPos = new tagPos2[4];

        bool bShowResult = false;
        bool[] bCCDIsRuned = new bool[8] { false, false, false, false, false, false, false, false };

        public static bool[] bCCDIsUSE = new bool[8] { true, true, true, true, true, true, true, true };

        Dictionary<int, string> dicMesSN = new Dictionary<int, string>();



        Dictionary<int, string> dicMesSN1 = new Dictionary<int, string>();

        Dictionary<int, string> dicMesSN2 = new Dictionary<int, string>();

        Dictionary<int, string> dicMesSN3 = new Dictionary<int, string>();
        Dictionary<int, string> dicMesSN4 = new Dictionary<int, string>();


        //Dictionary<int, string> dicMesSN2 = new Dictionary<int, string>();
        List<string> listMesSN = new List<string>();

        List<string> listMesSN1 = new List<string>();

        List<string> listMesSN2 = new List<string>();
        List<string> listMesSN3 = new List<string>();
        List<string> listMesSN4 = new List<string>();

        /// <summary>
        /// 使用异步方式对比图像
        /// </summary>
        /// 
        private async void RunningImage(ImageEventArgs imageData, bool isTest)
        {
            try
            {
                //如果这个图像数据类中的相机图像不为空并且如果这个图标对象已初始化则返回true
                if (imageData.CameraImage != null && imageData.CameraImage.IsInitialized())
                {
                    HTuple start = null, end = null;

                    HOperatorSet.CountSeconds(out start);//计时开始

                    HTuple toolStart = new HTuple(), toolEnd = new HTuple();//工具计时

                    listRunToolItem.Clear();

                    StatusManger statusManger = StatusManger.Instance;
                    statusManger.RuningStatus = RuningStatus.图像检测中;//运行状态
                    runningResultArray[imageData.CameraIndex - 1] = false;//运行结果数组相机索引赋值false
                    g_bIsOk[imageData.CameraIndex - 1] = true;//采集图像是否ok相机索引赋值为true

                    DateTime dt = DateTime.Now;
                    string timeNow = dt.ToString("HH_mm_ss_fff");//小时分钟秒
                    string dayNow = dt.ToString("yyyy_MM_dd");//年月日
                    string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);//当前项目名
                    //int nidx  = 0;

                    //await Task.Run(() =>
                    //{

                    //});
                    int idxxx = imageData.CameraIndex;

                    HOperatorSet.CountSeconds(out toolStart);//工具运行时间开始
                    {
                        //toobase 工具父类的集合从tools设备中索引相机号   就是当前相机所用到的图像使用工具
                        BindingList<ToolBase> toobase = ToolsFactory.ToolsDic[imageData.CameraIndex];
                        foreach (var item in ToolsFactory.ToolsDic[imageData.CameraIndex])
                        {
                            try
                            {
                                if (item is IToolRun && item.Enable)//如果这个item是工具运行状态并且工具使能
                                {
                                    if ((btnTestContinus.Text == "连续测试中"))//如果这个控件是连续测试中就让他一直测试
                                    {
                                        item.Run(imageData.CameraImage);//使用工具去运行图像数据类中的相机图像
                                    }
                                    else//不是连续测试中
                                    {
                                        //bSaveImage = false;
                                        if (item.ShotNo == imageData.Command - Command.拍照位置1 + 1)//如果相机索引号等于图像数据中command-拍照位置1+1
                                        {
                                            item.IsRuned = true;//工具是否运行为true
                                            item.Run(imageData.CameraImage);//工具运行索引到的图像
                                            g_bIsOk[imageData.CameraIndex - 1] &= item.IsOk;//采集索引的ok赋值当前的工具是否ok
                                            g_bFinalIsOk &= g_bIsOk[imageData.CameraIndex - 1];//采集查找到的ok赋值采集索引的ok
                                            #region 1维码
                                            if (item is Tools.Code1D.Code1DTool)//1维码
                                            {
                                                Tools.Code1D.Code1DTool code1DTool = item as Tools.Code1D.Code1DTool;
                                                if (code1DTool.IsUseMes)
                                                {
                                                    switch (idxxx)
                                                    {
                                                        case 1:
                                                            //btnOpenProject_Click(sender, e);
                                                            if (!dicMesSN1.ContainsKey(code1DTool.mes_no))
                                                            {
                                                                dicMesSN1.Add(code1DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }

                                                            break;
                                                        case 2:
                                                            //btnSaveTool_Click(sender, e);
                                                            if (!dicMesSN2.ContainsKey(code1DTool.mes_no))
                                                            {
                                                                dicMesSN2.Add(code1DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }
                                                            break;
                                                        case 3:

                                                            //btnSaveProjectAs_Click(sender, e);
                                                            if (!dicMesSN3.ContainsKey(code1DTool.mes_no))
                                                            {
                                                                dicMesSN3.Add(code1DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }
                                                            break;
                                                        case 4:
                                                            //btnCameraSetting_Click(sender, e);
                                                            if (!dicMesSN4.ContainsKey(code1DTool.mes_no))
                                                            {
                                                                dicMesSN4.Add(code1DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }
                                                            break;
                                                    }


                                                    //if (!dicMesSN.ContainsKey(code1DTool.mes_no))
                                                    //{
                                                    //    dicMesSN.Add(code1DTool.mes_no, item.Result);
                                                    //}
                                                    //else
                                                    //{
                                                    //    SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                    //}
                                                }
                                                //if (!dicMesSN2.ContainsKey(code1DTool.mes_no))
                                                //{
                                                //    dicMesSN2.Add(code1DTool.mes_no, item.Result);
                                                //}
                                                //else
                                                //{
                                                //    //SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                //}

                                            }
                                            #endregion
                                            #region 2维码
                                            if (item is Tools.Code2D.Code2DTool)//2维码
                                            {
                                                Tools.Code2D.Code2DTool code2DTool = item as Tools.Code2D.Code2DTool;


                                                if (code2DTool.IsUseMes)
                                                {
                                                    switch (idxxx)
                                                    {
                                                        case 1:
                                                            //btnOpenProject_Click(sender, e);
                                                            if (!dicMesSN1.ContainsKey(code2DTool.mes_no))
                                                            {
                                                                dicMesSN1.Add(code2DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }

                                                            break;
                                                        case 2:
                                                            //btnSaveTool_Click(sender, e);
                                                            if (!dicMesSN2.ContainsKey(code2DTool.mes_no))
                                                            {
                                                                dicMesSN2.Add(code2DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }
                                                            break;
                                                        case 3:

                                                            //btnSaveProjectAs_Click(sender, e);
                                                            if (!dicMesSN3.ContainsKey(code2DTool.mes_no))
                                                            {
                                                                dicMesSN3.Add(code2DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }
                                                            break;
                                                        case 4:
                                                            //btnCameraSetting_Click(sender, e);
                                                            if (!dicMesSN4.ContainsKey(code2DTool.mes_no))
                                                            {
                                                                dicMesSN4.Add(code2DTool.mes_no, item.Result);
                                                            }
                                                            else
                                                            {
                                                                SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                            }
                                                            break;
                                                    }

                                                    //if (!dicMesSN.ContainsKey(code2DTool.mes_no))
                                                    //{
                                                    //    dicMesSN.Add(code2DTool.mes_no, item.Result);
                                                    //}
                                                    //else
                                                    //{
                                                    //    SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                    //}
                                                }

                                                //if (!dicMesSN2.ContainsKey(code2DTool.mes_no))
                                                //{
                                                //    dicMesSN2.Add(code2DTool.mes_no, item.Result);
                                                //}
                                                //else
                                                //{
                                                //    //SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                //}


                                            }
                                            #endregion
                                            #region OCR字符识别
                                            if (item is Tools.OCR.OCRTool)//OCR字符识别
                                            {
                                                Tools.OCR.OCRTool theocrtool = item as Tools.OCR.OCRTool;
                                                if (theocrtool.IsUseMes)
                                                {
                                                    if (!dicMesSN.ContainsKey(theocrtool.mes_no))
                                                    {
                                                        dicMesSN.Add(theocrtool.mes_no, item.Result);
                                                    }
                                                    else
                                                    {
                                                        SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                    }
                                                }
                                                //if (!dicMesSN2.ContainsKey(theocrtool.mes_no))
                                                //{
                                                //    dicMesSN2.Add(theocrtool.mes_no, item.Result);
                                                //}
                                                //else
                                                //{
                                                //    //SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                //}
                                            }
                                            #endregion
                                        }

                                        //else item.IsRuned = false;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Util.WriteLog(this.GetType(), ex);

                                //cardItem.OnSetPos(imageData.CameraIndex, new tagPos2(0.0, 0.0, 0.0, 0.0));//是否?要加锁

                                g_bIsOk[imageData.CameraIndex - 1] = g_bFinalIsOk = false;
                                Util.Notify(item.Name + "运行异常" /*+ ex.Message*/);
                            }
                            //如果这个是运行的并且采集图像位置==当前位置  显示用时，工具的结果ok or ng   工具结果string文字
                            if (item.IsRuned && (item.ShotNo == imageData.Command - Command.拍照位置1 + 1))
                                SetNotifyMessage(string.Format("{0}用时:{1:f2}ms,结果:{2}/{3}", item.Name, item.ExecutionTime, item.IsOk ? "OK" : "NG", item.Result), !item.IsOk);
                        }
                    }




                    HOperatorSet.CountSeconds(out toolEnd);

                    /////////////////////////////////////////////
                    //FLG:
                    watch.Stop();
                    TimeSpan tm = watch.Elapsed;
                    //SetNotifyMessage("用时" + tm.TotalMilliseconds.ToString());
                    watch.Reset();
                    double toolTime = (toolEnd - toolStart) * 1000.0;

                    showFinalsResult(imageData);//显示图像查找结果


                    g_bFinalIsOk = ShowResult(imageData, toolTime);




                    DoSendCCDResult2Inovance(imageData.CameraIndex, g_bFinalIsOk, 0);


                    // DoSendCCDResult2Inovance(imageData.CameraIndex, g_bIsOk[imageData.CameraIndex - 1], 0);




                    //cardItem.OnCCDFinish(imageData.CameraIndex);

                    //SetNotifyMessage(string.Format("相机{0}图像处理完成用时{1:f2}ms", imageData.CameraIndex, toolTime));
                    //结果判断及显示



                    DateTime dt1 = DateTime.Now;
                    //如果结果异常就保存图像
                    //if (runningResultArray[imageData.CameraIndex - 1] == false)
                    if (false == g_bIsOk[imageData.CameraIndex - 1])
                    //if(bSaveImage)
                    {
                        try
                        {
                            string NGsubImagePath = "";

                            string NGImagePath = "D:\\生产图片\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
         "\\NgImage" + "\\相机" + imageData.CameraIndex + "\\";

                            NGImagePath += NGsubImagePath;
                            SaveImage(NGImagePath + timeNow + ".png", imageData.CameraIndex);
                        }
                        catch (Exception ex)
                        {
                            Util.WriteLog(this.GetType(), ex);
                            SetNotifyMessage(string.Format("相机{0}异常图像保存异常", imageData.CameraIndex));
                        }
                    }
                    //                     if (statusManger.IsChecker && chkInChecking.Checked)
                    //                     {
                    //string path1 = "D:\\data\\" + project +
                    //  "\\点检\\";
                    ////pictureUnit1.ShowScreenshots(path1 + timeNow + ".jpg");
                    //statusManger.IsChecker = false;
                    //chkInChecking.Checked = false;
                    //mainframe.Frame_Dock.LoginSetting(false);
                    //SetNotifyMessage("点检完成");
                    //                     }

                    if (isTest)
                    {
                        statusManger.RuningStatus = RuningStatus.等待运行;
                    }

                    //           string path = "D:\\生产图片\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
                    //"\\运行数据" + "\\"+ project+"_相机" + imageData.CameraIndex+".csv";

                    //           //string path = string.Format("D:\\data\\{0}\\{1}\\{2}\\{3}\\运行数据\\{3}_相机{4}_{5}.csv", dt1.Year,dt1.Month,dt1.Day,project, imageData.CameraIndex, dayNow);

                    //           int index = imageData.CameraIndex - 1;
                    //           SaveResult(index, path);
                    HOperatorSet.CountSeconds(out end);//

                    double runTime = (end - start) * 1000.0;
                    //SetNotifyMessage(string.Format("相机{0}运行完成,用时{1:f2}ms", imageData.CameraIndex, runTime));
                }
                else
                {
                    SetNotifyMessage(string.Format("相机{0}图像数据为空", imageData.CameraIndex));
                }
            }
            catch (Exception ex)
            {
                Util.WriteLog(this.GetType(), ex);
                SetNotifyMessage(string.Format("图像处理异常"));
                plcFrm.hReceiveDataEvent.Set();


            }
            finally
            {
                //指示可以来图像处理
                dealMREventArray[imageData.CameraIndex - 1].Set();
            }
        }


        private void SaveResult(int index, string path)
        {
            dtResult.Rows.Clear();

            try
            {
                DataRow dr = dtResult.NewRow();
                dr["时间"] = dtResultShow.Rows[index]["时间"]; //通过名称赋值
                dr["相机"] = dtResultShow.Rows[index]["相机"];
                dr["正常计数"] = dtResultShow.Rows[index]["正常计数"];
                dr["失败计数"] = dtResultShow.Rows[index]["失败计数"];
                dr["异常率"] = dtResultShow.Rows[index]["异常率"];
                dr["节拍时间"] = dtResultShow.Rows[index]["节拍时间"];

                dtResult.Rows.Add(dr);
                Common.FileAct.CsvFiles.AppendWriteCSV(dtResult, path);
            }
            catch (Exception ex)
            {
                Util.WriteLog(this.GetType(), ex);
                SetNotifyMessage(string.Format("运行结果保存出现异常"));
            }
        }

        private void writelogsss(object s)
        {
            try
            {
                //string iniPath = Environment.CurrentDirectory + "\\user.ini";

                StreamWriter fs = default(StreamWriter);
                fs = new StreamWriter(Environment.CurrentDirectory + "\\log\\" + " 运行数据" + DateTime.Now.ToString("yyyy-MM-dd") + ".log", true);
                fs.WriteLine("[" + string.Format(DateTime.Now.ToString("HH:mm:ss:fff") + "]----->>") + s);
                //fs.WriteLine(s);

                fs.Flush();
                fs.Close();
            }
            catch (Exception)
            {

            }

        }
        private string Post(string methodName, string jsonParas)
        {
            #region 
            try
            {
                ////string _ErpUrl = "http://192.168.1.105:8080/api/warehouseManagement/stereo";
                // string _ErpUrl = "http://10.120.2.30:8080/WMI.ASMX";//这是新的地址
                string strURL = methodName;
                string result = "";
                //创建一个HTTP请求  
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strURL);
                //Post请求方式  
                request.Method = "POST";

                request.Timeout = 80000;
                //内容类型
                request.ContentType = "application/json";

                string paraUrlCoded = string.Empty;


                byte[] payload = Encoding.UTF8.GetBytes(jsonParas);

                request.ContentLength = payload.Length;

                using (Stream reqStream = request.GetRequestStream())
                {
                    reqStream.Write(payload, 0, payload.Length);

                    reqStream.Close();
                }

                HttpWebResponse resp = (HttpWebResponse)request.GetResponse();

                Stream stream = resp.GetResponseStream();

                //获取响应内容
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    result = reader.ReadToEnd();
                }

                return result;
            }
            catch (Exception ex)
            {
                writelogsss("POST异常：" + ex.Message);
                return "post异常";

            }
            #endregion
        }


        //public static string yanzheng(string szUser, string szPassword, string szDatabase, string zhanghao, string mima)
        //{
        //    string re = "";

        //    try
        //    {

        //        string str1 = "{" + System.Convert.ToString(Strings.Chr(34)) + ("user" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szUser + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("password" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szPassword + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("method" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + ("MES_BA_WI6013" + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("servername" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szDatabase + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("methodparameter" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + "{" + ("\\" + Strings.Chr(34)) + "Account" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + zhanghao.ToString() + ("\\" + Strings.Chr(34)) + "," + ("\\" + Strings.Chr(34)) + "Password" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + mima.ToString() + ("\\" + Strings.Chr(34)) + ("}" + Strings.Chr(34)) + "}";
        //        //Util.Notify(str1);
        //        Util.writelogsss(str1);

        //        string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //        Util.Notify(str11);

        //        //string str2 = WebReferences.WMI01(str11);
        //        Util.Notify(str2);
        //        Util.writelogsss(str2);

        //        if (str2.Contains("true"))
        //        {
        //            string str12 = "{" + System.Convert.ToString(Strings.Chr(34)) + ("user" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szUser + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("password" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szPassword + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("method" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + ("MES_BA_WI6014" + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("servername" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szDatabase + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("methodparameter" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + "{" + ("\\" + Strings.Chr(34)) + "Account" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + zhanghao.ToString() + ("\\" + Strings.Chr(34)) + "," + ("\\" + Strings.Chr(34)) + "FormName" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + "GCheckGiftBox" + ("\\" + Strings.Chr(34)) + "," + ("\\" + Strings.Chr(34)) + "Auth" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + "query" + ("\\" + Strings.Chr(34)) + ("}" + Strings.Chr(34)) + "}";
        //            Util.Notify(str12);
        //            Util.writelogsss(str12);

        //            string str13 = AES256_Encrypt(str12, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            Util.Notify(str13);
        //            Util.writelogsss(str13);

        //            string str14 = WebReferences.WMI01(str13);
        //            Util.Notify(str14);
        //            Util.writelogsss(str14);

        //            if (str14.Contains("true"))
        //            {

        //                re = str14;
        //                return re;
        //            }
        //            else
        //            {
        //                MessageBox.Show("账号权限验证失败=" + str14);
        //                re = str14;
        //                return re;

        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("账号密码验证失败=" + str2);
        //            re = str2;
        //            return re;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("账号密码验证失败=" + ex.Message);
        //        Util.Notify(ex.Message);
        //        re = ex.Message;
        //        return re;
        //    }

        //    return re;
        //}
        /// <summary>
        /// 显示查找结果
        /// </summary>
        /// <param name="imageData">图像数据</param>
        private void showFinalsResult(ImageEventArgs imageData)
        {
            bool bRunFinish = true;

            int ncount = ToolsFactory.ToolsDic.Count;//工具总数量
            int ncount1 = ToolsFactory.ToolsDic[imageData.CameraIndex].Count;//索引到相机的工具数量

            if (bShowResult)
            {
                //SetNotifyMessage("1111");
                return;
            }

            for (int i = 0; i < ToolsFactory.ToolsDic.Count; i++)
            {
                foreach (var item in ToolsFactory.ToolsDic[i + 1])
                {
                    if (item.Enable && !item.IsRuned)
                    {
                        bRunFinish = false;
                        break;
                    }
                }
            }


            if (bRunFinish)
            {

            }
        }

        private void DgvResultShow()
        {
            DataRow dr = dtResultShow.Rows[0];

            int total = ok_count + ng_count;
            if (total > 0)
            {
                double okPercent = 100 * ok_count / (double)total;
                dr["良品"] = ok_count.ToString() + " (" + okPercent.ToString("f2") + "%)";
                dr["不良品"] = ng_count.ToString() + " (" + (100 - okPercent).ToString("f2") + "%)";
                dr["总数"] = total.ToString();
            }
            else
            {
                dr["良品"] = ok_count.ToString();
                dr["不良品"] = ng_count.ToString();
                dr["总数"] = total.ToString();
                dgvResultShow.Refresh();
            }


        }
        private bool ShowResult(ImageEventArgs imageData, double time)
        {
            bool rrrrrr = true;
            try
            {
                HWndCtrl hWndCtrl = CameraShowUnitDic[imageData.CameraIndex].HWndUnit.HWndCtrl;

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
                hWndCtrl.AddIconicVar(imageData.CameraImage);

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "red");
                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                int idx = imageData.CameraIndex - 1;
                foreach (var item in ToolsFactory.ToolsDic[imageData.CameraIndex])
                {
                    if (item.IsRuned)
                    {
                        if ((item.ShotNo == imageData.Command - Command.拍照位置1 + 1))
                        {
                            item.ShowResult(hWndCtrl);
                            if (item.Message != null && item.Message.Length > 0)
                            {
                                SetNotifyMessage(string.Format("工具{0}_{1}", item.Name, item.Message));
                            }
                        }
                        //else
                        //    SetNotifyMessage(item.Name+" fail",true);
                    }
                }


                HWndMessage message = null;
                //if (bRunFinish)
                {
                    ToolBase toolErr = ToolsFactory.ToolsDic[imageData.CameraIndex].ToList().Find(
                        x => x.IsOk == false && x is IToolRun);


                    if (g_bIsOk[imageData.CameraIndex - 1])
                    {
                        runningResultArray[imageData.CameraIndex - 1] = true;
                        message = new HWndMessage("OK", hWndCtrl.ImageHeight - 800, hWndCtrl.ImageWidth - 1000, 50, "green");
                        //message = new HWndMessage("OK", 40, 20, 140, "green");

                        //ok_count++;
                    }
                    else
                    {
                        runningResultArray[imageData.CameraIndex - 1] = false;
                        //ng_count++;
                        //dr["不良品"] = ng.ToString();

                        //if (StatusManger.Instance.IsInterlocking && CameraManger.CameraDic.ContainsKey(imageData.CameraIndex))
                        //{
                        //   CameraManger.CameraDic[imageData.CameraIndex].Output();
                        //}
                        //SetNotifyMessage(string.Format("工具{0}图像处理检测到异常", toolErr.Name),true);
                        message = new HWndMessage("NG", hWndCtrl.ImageHeight - 800, hWndCtrl.ImageWidth - 1000, 50, "red");
                        g_bFinalIsOk = false;
                        rrrrrr = false;
                        //message = new HWndMessage("NG", 40, 20, 140, "red");
                    }
                    hWndCtrl.AddIconicVar(message);

                    //plcFrm.hReceiveDataEvent.Set();
                    //Util.Notify("等待产品...");
                }
                hWndCtrl.ResetWindow();

                hWndCtrl.Repaint();

                UpdateDgvColor(imageData.CameraIndex);
                CameraShowUnitDic[imageData.CameraIndex].DgvTool.Refresh();
                return rrrrrr;
            }

            catch (Exception ex)
            {
                Util.WriteLog(this.GetType(), ex);
                SetNotifyMessage(string.Format("相机{0}图像数据显示异常", imageData.CameraIndex));
                return rrrrrr;
            }
        }


        private void UpdateDgvColor(int settingKey)
        {
            DataGridView dgvTools = CameraShowUnitDic[settingKey].DgvTool;
            //dgvTools.Refresh();

            int count = dgvTools.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                if (ToolsFactory.ToolsDic[settingKey][i].IsOk || (ToolsFactory.ToolsDic[settingKey][i] is IToolRun) == false)
                {
                    dgvTools.Rows[i].Cells["IsOk"].Style.BackColor = System.Drawing.Color.Green;
                }
                else
                {
                    dgvTools.Rows[i].Cells["IsOk"].Style.BackColor = System.Drawing.Color.Red;
                }
            }
        }

        private void SaveImage(string files, int cameraIndex)
        {
            //DateTime dt1 = DateTime.Now;
            //string timeNow = dt1.ToString("HH_mm_ss_fff");
            //string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);

            //            string ImagePath = "D:\\生产图片\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
            //"\\" + jobsta.ToString()+"\\"+ timeNow+ files+ ".png";


            //SaveImage(NGImagePath + timeNow + ".png", imageData.CameraIndex);

            FileInfo fi = new FileInfo(files);
            if (!fi.Directory.Exists)
            {
                fi.Directory.Create();
            }

            if (CurrentImgArrary[cameraIndex - 1] == null || CurrentImgArrary[cameraIndex - 1].IsInitialized() == false)
            {
                SetNotifyMessage("图片保存失败，当前相机无图像数据 ");
                //return;
            }
            //if((null == hImg) ||(false== hImg.IsInitialized()))
            //{
            //    SetNotifyMessage("SaveImage当前相机无图像数据 ");
            //    return;
            //}
            //HImage imgSave = CurrentImgArrary[cameraIndex - 1].CopyImage();
            //HImage imgSave = CameraShowUnitDic[currentSettingIndex].HWndUnit.HWndCtrl.getWndImage();
            HImage imgSave = CameraShowUnitDic[cameraIndex].HWndUnit.HWndCtrl.getWndImage();
            Task.Run(() =>
            {
                string s = Path.GetDirectoryName(files);
                Common.FileAct.FileManger.DeleteOverflowFile(Path.GetDirectoryName(files), ngImageCount);
                imgSave.WriteImage("png", 0, files);
                imgSave.Dispose();
            });
        }

        private void ChangeSize(int index)
        {
            //txtCurrentCamera.Text = "无";
            if (index == -1)
            {
                foreach (var item in CameraShowUnitDic.Values)
                {
                    item.HWndUnit.Parent = tabPanel;
                }

                tabPanel.BringToFront();
                tabPanel.Dock = DockStyle.Fill;
                panelHWndMax.Dock = DockStyle.None;

                //显示刷新
                foreach (var item in CameraShowUnitDic.Values)
                {
                    item.HWndUnit.HWndCtrl.Repaint();
                }
            }
            else
            {
                if (CameraShowUnitDic.ContainsKey(index) == false)
                {
                    MessageBox.Show("相机未初始化", "提示",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                currentSettingIndex = index;
                this.tabPanel.Controls.Remove(CameraShowUnitDic[index].HWndUnit);
                CameraShowUnitDic[index].HWndUnit.Parent = panelHWndMax;

                panelHWndMax.BringToFront();
                CameraShowUnitDic[index].HWndUnit.BringToFront();
                panelHWndMax.Dock = DockStyle.Fill;
                tabPanel.Dock = DockStyle.None;
                if (CameraManger.CameraDic.ContainsKey(index))
                {
                    cameraSelect = CameraManger.CameraDic[index];
                }
                //工具设置
                panelDgvTools.Controls.Clear();
                if (ToolsFactory.ToolsDic.ContainsKey(index) == false)
                {
                    SetNotifyMessage("ToolsFactory.ToolsDic.ContainsKey(index):" + index.ToString());
                    BindingList<ToolBase> tool = new BindingList<ToolBase>();
                    ToolsFactory.ToolsDic.Add(index, tool);
                }
                CameraShowUnitDic[index].DgvTool.DataSource = ToolsFactory.ToolsDic[index];
                panelDgvTools.Controls.Add(CameraShowUnitDic[index].DgvTool);
                UpdateDgvColor(index);

                CameraShowUnitDic[index].InitDgvShow();
                foreach (var item in CameraShowUnitDic.Values)
                {
                    item.HWndUnit.HWndCtrl.Repaint();
                }
            }
            txtCurrentCamera.Text = string.Format("相机{0}", currentSettingIndex);
        }

        #region 窗体控件响应
        private async void AutoUnit_Load(object sender, EventArgs e)
        {
            StatusManger statusManger = StatusManger.Instance;
            statusManger.RuningStatus = RuningStatus.初始化;
            Control.CheckForIllegalCrossThreadCalls = false;
            //dataGridViewMessage.DefaultCellStyle.BackColor = System.Drawing.Color.DarkSlateBlue;
            //dataGridViewMessage.DefaultCellStyle.ForeColor = Color.White;
            Util.writelogsss("软件启动-------------------------------------------------------------");
            //mes初始化
            //INI_MES();



            //Control.CheckForIllegalCrossThreadCalls = false;

            //if (true)
            //{
                try
                {
                    IniStatus.hqmes = new hq_mes();
                    string text = IniStatus.hqmes.init();
                    if (text.Contains("ok_"))
                    {
                        SetNotifyMessage("MES链接成功");
                        Util.writelogsss("MES链接成功");
                        btn_mesState.BackColor = Color.Green;
                        btn_mesState.Text = "MES在线";
                    }
                    else if (text.Contains("ngngng_"))
                    {
                        SetNotifyMessage("MES链接失败");
                        Util.writelogsss("MES链接失败");
                        btn_mesState.BackColor = Color.Red;
                        btn_mesState.Text = "MES离线";
                    }
                }
                catch (Exception ex)
                {
                    SetNotifyMessage("IniStatus.hqmes：" +ex.ToString(), true);
                    Util.writelogsss("IniStatus.hqmes：" + ex.ToString());
                }
            //}

            //UNINI_MES();



            //int[] nn;                                //
            //nn = new int[5] { 30, 32, 40, 25, 35 };
            //string s = string.Join(",", nn);
            //Debug.WriteLine(s);

            //byte[] vals = { 0x01, 0xAA, 0xB1, 0xDC, 0x10, 0xDD };
            //string str = BitConverter.ToString(vals);
            //str = BitConverter.ToString(vals).Replace("-", "");
            //Console.WriteLine(str)
            timer_Send_Keys.Interval = 100;
            ToolBase.SetSystem();

            dataGridViewMessage.AllowUserToResizeRows = false;

            for (int i = 0; i < 4; i++)
            {
                curDetachPartPos[i] = new tagPos2();
            }

            //FileSecRetHelper.EncryptFile("D:\\test", "D:\\加密");
            //FileSecRetHelper.DecryptFile("D:\\加密", "D:\\解密");

            //EasyMath.CalculateMM2XXY(0.00, 0.00, 1.00,ref x1, ref x2, ref y1);

            bool isLogin = false;
#if DEBUG
            //isLogin = true;
            StatusManger.Instance.IsLogin = true;
#endif
            
            LoginSetting(isLogin);  //窗体加载时用户权限默认赋值为false，部分控件不使能
            int width = (int)(dataGridViewMessage.Width / 4);
            dataGridViewMessage.Columns[0].Width = width;

            ngImageCount = IniStatus.Instance.NgImageCount;

            comboBox_CamShotPos.SelectedIndex = 0;

#if !DEBUG
            //string key = "";
            //key = Common.RegisterHelper.getMNum();
            //if (UserSetting.Instance.SoftKey == null || UserSetting.Instance.SoftKey != key)
            //{
            //    if (UserSetting.Instance.SoftKey == null)
            //    {
            //        MessageBox.Show("验证码错误", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //        //      Common.Util.Notify("验证码错误");
            //    }
            //    else
            //    {
            //        // MessageBox.Show(str, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //    frmRegistered registered = new frmRegistered();
            //    registered.ShowDialog();
            //}
            //if (UserSetting.Instance.SoftKey == null || UserSetting.Instance.SoftKey != key)
            //{
            //    // 终止此进程并为基础操作系统提供指定的退出代码。
            //    System.Environment.Exit(1);
            //}

#endif
            Util.writelogsss("cameraCount：" + cameraCount.ToString());
            Thread.Sleep(100);
            //打开相机
            await Task.Run(() =>
            {
                try
                {
                    // int cameraCount = IniStatus.Instance.CamearCount;
                    if (CameraManger.Open())
                    {

                        Util.writelogsss("CameraManger.Open()");
                        List<int> cameraList = new List<int>();
                        for (int i = 0; i < cameraCount; i++)
                        {
                            cameraList.Add(i + 1);
                        }
                        Dictionary<int, CameraBase> cameraDic = CameraManger.CameraDic;
                        foreach (var item in cameraList)
                        {
                            if (cameraDic.ContainsKey(item) == false)
                            {
                                StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                                Common.Util.Notify("相机序号设置异常", true);
                                //return;
                            }
                        }
                        if (cameraDic.Count == cameraCount)
                        {
                            Common.Util.Notify("相机初始化完成");
                            // mainframe.button_camera_set.Enabled = true;

                        }
                    }
                    else
                    {
                        StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                        Common.Util.Notify("相机打开失败", true);
                    }
                }
                catch (Exception ex)
                {
                    Common.Util.WriteLog(this.GetType(), ex);
                    StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                    Common.Util.Notify("相机打开出现异常" + ex.Message);
                    Util.writelogsss("相机打开出现异常:" + ex.Message);

                }

                try
                {
                    IOSerial.Instance.Rs232Param = UserSetting.Instance.IoRs232Param;
                    if (UserSetting.Instance.IoRs232Param.Use)
                    {
                        IOSerial.Instance.InitSerial();
                    }
                }
                catch (Exception ex)
                {
                    Common.Util.WriteLog(this.GetType(), ex);
                    StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                    Common.Util.Notify("io输出串口打开异常");
                }

            });

            LoadProject();

            try
            {
                //IniStatus.rea
                IniStatus.Instance.ReadJOBINI();
                if (IniStatus.bendiheiduichoose == "true")
                {
                    cbx_hedui_bendi.CheckState = CheckState.Checked;
                }
                else
                {
                    cbx_hedui_bendi.CheckState = CheckState.Unchecked;

                }
                if (IniStatus.bangdingchoose == "true")
                {
                    checkBox2.CheckState = CheckState.Checked;
                }
                else
                {
                    checkBox2.CheckState = CheckState.Unchecked;

                }
                if (IniStatus.ftpchoose == "true")
                {
                    cbx_pic_ftp.CheckState = CheckState.Checked;
                }
                else
                {
                    cbx_pic_ftp.CheckState = CheckState.Unchecked;

                }
                if (IniStatus.sharedchoose == "true")
                {
                    cbx_pic_shared.CheckState = CheckState.Checked;
                }
                else
                {
                    cbx_pic_shared.CheckState = CheckState.Unchecked;
                }
                nud_len_hou.Value = IniStatus.num_len_hou;

                Txt_Check_Base.Value = IniStatus.Int_Txt_Check_Base;
                Txt_Check_Compare_1.Value = IniStatus.Int_Txt_Check_Compare_1;
                Txt_Check_Compare_2.Value = IniStatus.Int_Txt_Check_Compare_2;
                Txt_Check_Compare_3.Value = IniStatus.Int_Txt_Check_Compare_3;
                Txt_Check_Compare_4.Value = IniStatus.Int_Txt_Check_Compare_4;
                Txt_Check_Compare_5.Value = IniStatus.Int_Txt_Check_Compare_5;
                Txt_Check_Compare_6.Value = IniStatus.Int_Txt_Check_Compare_6;


            }
            catch (Exception ex)
            {
                MessageBox.Show("读取作业设置异常：" + ex.ToString());
            }


            try
            {
                ////IniStatus.writelog("New wingtech.WMI----实例化");
                //WebReferences = new wingtech.WMI();
                ////ListBox1.Items.Add("服务器地址-" + IniStatus.WebReferences.Url.ToString());
                ////IniStatus.writelog("服务器地址-" + IniStatus.WebReferences.Url.ToString());
                //Common.Util.Notify("实例化服务器地址-" + WebReferences.Url.ToString());

            }
            catch (Exception ex)
            {
                MessageBox.Show("连接数据库失败：" + ex.ToString());
            }

            try
            {
                string[] lines = File.ReadAllLines(strPath, System.Text.Encoding.Default);
                //Global.Log.Write(lines[0] + "," + lines[3]);

                //List<>
                codesave = new List<string>(lines);

            }
            catch (Exception ex)
            {
                MessageBox.Show("codesave：" + ex.ToString());
            }


            try
            {
                IPAddress ip_1 = IPAddress.Parse("192.168.19.12");
                clientSocket_1 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket_1.Connect(new IPEndPoint(ip_1, 900)); //配置服务器IP与端口  
                //Console.WriteLine("连接服务器成功");
                Util.writelogsss("连接读码器1成功");

            }
            catch
            {
                //Console.WriteLine("连接服务器失败，请按回车键退出！");
                Util.writelogsss("连接读码器1失败");

                //return;
            }



            try
            {
                IPAddress ip_2 = IPAddress.Parse("192.168.18.12");
                clientSocket_2 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket_2.Connect(new IPEndPoint(ip_2, 1000)); //配置服务器IP与端口  
                //Console.WriteLine("连接服务器成功");
                Util.writelogsss("连接读码器2成功");
                SetNotifyMessage("连接读码器2成功");
            }
            catch
            {
                //Console.WriteLine("连接服务器失败，请按回车键退出！");
                Util.writelogsss("连接读码器2失败");
                SetNotifyMessage("连接读码器2失败");

                //return;
            }

            try
            {
                IPAddress ip_3 = IPAddress.Parse("192.168.17.12");
                clientSocket_3 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket_3.Connect(new IPEndPoint(ip_3, 1100)); //配置服务器IP与端口  
                //Console.WriteLine("连接服务器成功");
                Util.writelogsss("连接读码器3成功");
                SetNotifyMessage("连接读码器3成功");
            }
            catch
            {
                //Console.WriteLine("连接服务器失败，请按回车键退出！");
                Util.writelogsss("连接读码器3失败");
                SetNotifyMessage("连接读码器3失败");

                //return;
            }


            try
            {
                IPAddress ip_4 = IPAddress.Parse("192.168.16.12");
                clientSocket_4 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket_4.Connect(new IPEndPoint(ip_4, 1200)); //配置服务器IP与端口  
                //Console.WriteLine("连接服务器成功");
                Util.writelogsss("连接读码器4成功");
                SetNotifyMessage("连接读码器4成功");
            }
            catch
            {
                //Console.WriteLine("连接服务器失败，请按回车键退出！");
                Util.writelogsss("连接读码器4失败");
                SetNotifyMessage("连接读码器4失败");

                //return;
            }


            try
            {
                string iniPath = Environment.CurrentDirectory + "\\JobFiles\\" + IniStatus.curjobname + ".ini";


                for (int i = 1; i <= 4; i++)
                {
                    //IniStatus.light_value1[i] = IniStatus.GetINI("light1", System.Convert.ToString(i), "", IniStatus.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
                    //IniStatus.light_value1[i] = INIOperation.INIGetStringValue(iniPath, "light1", System.Convert.ToString(i), null);


                    //while (IniStatus.light_value1[i].Length < 3)
                    //{
                    //    IniStatus.light_value1[i] = "0" + IniStatus.light_value1[i];
                    //}

                    //IniStatus.light_value12[i] = INIOperation.INIGetStringValue(iniPath, "light12", System.Convert.ToString(i), null);

                    //IniStatus.light_value12[i] = IniStatus.GetINI("light12", System.Convert.ToString(i), "", IniStatus.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
                    //while (IniStatus.light_value12[i].Length < 3)
                    //{
                    //    IniStatus.light_value12[i] = "0" + IniStatus.light_value12[i];
                    //}


                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("light：" + ex.ToString());
            }



            try
            {
                IniStatus.rs232_light = new System.IO.Ports.SerialPort(IniStatus.com_light, 19200, Parity.None, 8, StopBits.One);
                //IniStatus.rs232_light = new System.IO.Ports.SerialPort(IniStatus.com_light, 9600, Parity.None, 8, StopBits.One);
                IniStatus.rs232_light.Encoding = System.Text.Encoding.ASCII;

                if (!IniStatus.rs232_light.IsOpen)
                {
                    IniStatus.rs232_light.Open();
                    IniStatus.rs232_light.ReceivedBytesThreshold = 2; //设置引发事件的门限值
                    try
                    {
                        open_light1();//打开光源
                    }
                    catch
                    {

                    }
                }
                else
                {
                    Interaction.MsgBox("光源控制器1端口打开错误！", MsgBoxStyle.Critical, null);
                }

            }
            catch (Exception)
            {
                Util.writelogsss("光源控制器1端口打开错误");
                SetNotifyMessage("光源控制器1端口打开错误");
            }

            try
            {

                IniStatus.rs232_light2 = new System.IO.Ports.SerialPort(IniStatus.com_light2, 9600, Parity.None, 8, StopBits.One);
                IniStatus.rs232_light2.Encoding = System.Text.Encoding.ASCII;

                if (!IniStatus.rs232_light2.IsOpen)
                {
                    IniStatus.rs232_light2.Open();
                    IniStatus.rs232_light2.ReceivedBytesThreshold = 2; //设置引发事件的门限值
                    try
                    {
                        open_light12();
                    }
                    catch (Exception)
                    {

                    }
                }
                else
                {
                    Interaction.MsgBox("光源控制器2端口打开错误！", MsgBoxStyle.Critical, null);
                }

            }
            catch (Exception)
            {

            }


            //try
            //{
            //    runThread = new Thread(new ParameterizedThreadStart(LightProc));
            //    runThread.IsBackground = true;
            //    runThread.Start();
            //    this.serialPort1 = new System.IO.Ports.SerialPort("COM3", 19200, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
            //    //this.serialPort2 = new System.IO.Ports.SerialPort("COM4", 19200, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
            //    serialPort1.Open();
            //    //serialPort2.Open();

            //    Thread.Sleep(100);

            //    //this.serialPort1.Write("SA0100SB0100SC0100SD0100#");
            //    Thread.Sleep(100);

            //    //Thread.Sleep(100);
            //}
            //catch (Exception ex)
            //{
            //    //Common.Util.writelogsss(ex.Message);
            //    Util.writelogsss(ex.Message);

            //}


            //InitDgvShow();
            //ChangeSize(1);
            timerInit.Enabled = true;
            //getMacAddress();

            //bangdingMes();


        }
        private void LightProc(object o)
        {



            while (true)
            {
                thekong++;

                //if (proisrun)
                //{
                //    thekong = 0;
                //    proisrun = false;
                //}
                if (thekong >= 12000 && proisrun)
                {
                    //this.serialPort1.Write("SA0000SB0000SC0000SD0000#");
                    Thread.Sleep(100);
                    //this.serialPort2.Write("SA0000SB0000SC0000SD0000#");
                    //Thread.Sleep(100);
                    thekong = 12000;
                    proisrun = false;

                }
                Thread.Sleep(100);

            }
        }
        private void open_light1()
        {
            //string date1 = "SA" + IniStatus.light_value1[1] + "1#SB" + IniStatus.light_value1[2] + "1#SC" + IniStatus.light_value1[3] + "1#SD" + IniStatus.light_value1[4] + "1#";

            //IniStatus.rs232_light.Write(date1);

            try
            {
                IniStatus.rs232_light.Write("SA" + IniStatus.light_value1[1] + "#SB" + IniStatus.light_value1[2] + "#SC" + IniStatus.light_value1[3] + "#SD" + IniStatus.light_value1[4] + "#");
                Thread.Sleep(100);
                IniStatus.rs232_light.Write("SA" + IniStatus.light_value1[1] + "SB" + IniStatus.light_value1[2] + "SC" + IniStatus.light_value1[3] + "SD" + IniStatus.light_value1[4] + "#");
                Thread.Sleep(100);

                //string[] light_v2 = new string[10];
                //for (i = 1; i <= 4; i++)
                //{
                //    if (IniStatus.light_value1[i].Length > 3)
                //    {
                //        light_v2[i] = Strings.Right(IniStatus.light_value1[i], 3);

                //    }

                //}

                //IniStatus.rs232_light.Write("S" + light_v2[1] + "T" + light_v2[2] + "T" + light_v2[3] + "T" + light_v2[4] + "T" + "C#");
                Thread.Sleep(50);

                //IniStatus.rs232_light.Write("SA0000#SB0000#SC0000#SD0000#");
                //Thread.Sleep(50);


                //for (i = 1; i <= 4; i++)
                //{
                //    if (IniStatus.light_value1[i].Length > 3)
                //    {
                //        light_v2[i] = Strings.Right(IniStatus.light_value1[i], 3);

                //    }
                //if (light_value1(i).Length > 3)
                //{
                //    light_v2(i) = Strings.Right(light_value1(i), 3);
                //}

                //}

                //IniStatus.rs232_light.Write("S000T000T000T000T" + "C#");
                //Thread.Sleep(50);


            }
            catch (Exception ex)
            {
            }
        }
        private void open_light12()
        {
            string date1 = "SA" + IniStatus.light_value12[1] + "1#SB" + IniStatus.light_value12[2] + "1#SC" + IniStatus.light_value12[3] + "1#SD" + IniStatus.light_value12[4] + "1#";

            IniStatus.rs232_light2.Write(date1);
        }

        public static string SearchMidString(string s, string s1, string s2)
        {
            try
            {
                //获取搜索到的数目
                int n1 = 0;
                int n2 = 0;
                n1 = s.IndexOf(s1, 0) + s1.Length;
                //开始位置
                n2 = s.IndexOf(s2, n1);
                //结束位置
                return s.Substring(n1, n2 - n1);
                //取搜索的条数，用结束的位置-开始的位置,并返回
            }
            catch (Exception)
            {
                return "";
            }
        }
        public void InitBtnLayersVisible()
        {
            //bool bEnabled = (FitMode.FitSides == ToolsFactory.DevParam[0].fitmode);

            //button_glass3.Enabled = bEnabled;
            //button_glass4.Enabled = bEnabled;
            //button_mo3.Enabled = bEnabled;
            //button_mo4.Enabled = bEnabled;

        }
        private void btnCameraSetting_Click(object sender, EventArgs e)
        {
            if (cameraSelect == null)
            {
                MessageBox.Show("当前无相机选择/当前相机未连接", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(cameraSelect.CameraIndex);
            //List<CameraPram> listCameraPram2 = ToolsFactory.GetCameraPramsList2(cameraSelect.CameraIndex);

            frmCameraSetting settingForm = new frmCameraSetting(cameraSelect, listCameraPram);
            DialogResult result = settingForm.ShowDialog();
            //CameraPram cameraPram = Tools.ToolsFactory.GetCameraPram(cameraSelect.CameraIndex);
            if (result == DialogResult.OK)
            {
                listCameraPram = settingForm.listCameraPram;
                //listCameraPram2 = settingForm.listCameraPram2;
                //cameraPram.Shutter = cameraSelect.ShuterCur;
                //cameraPram.Gain = cameraSelect.GainCur;
                //cameraPram.TriggerDelayAbs = cameraSelect.TriggerDelayAbs;
                //cameraPram.LineDebouncerTimeAbs = cameraSelect.LineDebouncerTimeAbs;
                //cameraPram.OutLineTime = cameraSelect.OutLineTime;
                //cameraPram.ImageAngle = cameraSelect.ImageAngle;
                //cameraPram.UseFlag = cameraSelect.UseFlag;
                //camera1.SetExtTrigger();



                try
                {
                    foreach (var item in CameraManger.CameraDic)
                    {
                        Tools.CameraPram cameraPram = Tools.ToolsFactory.GetCameraPram(item.Key);
                        IniHelper.SaveSetIni.Write($"{item.Key}", "曝光", $"{item.Value.ShuterCur}");
                        IniHelper.SaveSetIni.Write($"{item.Key}", "增益", $"{item.Value.GainCur}");
                        IniHelper.SaveSetIni.Write($"{item.Key}", "触发延时", $"{item.Value.TriggerDelayAbs}");
                        IniHelper.SaveSetIni.Write($"{item.Key}", "触发防抖", $"{item.Value.LineDebouncerTimeAbs}");
                        IniHelper.SaveSetIni.Write($"{item.Key}", "输出延时", $"{item.Value.OutLineTime}");
                        //IniHelper.SaveSetIni.Write($"{item.Key}", "图片角度", $"{item.Value.ImageAngle}");
                        //IniHelper.SaveSetIni.Write($"{item.Key}", "相机使用状态", $"{item.Value.UseFlag}");
                    }
                    ToolsFactory.SaveTools(UserSetting.Instance.ProjectPath);
                    UserSetting.Instance.SaveSetting();
                    SetNotifyMessage(string.Format("相机设置已保存"));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("保存失败:" + ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                //                 cameraSelect.ShuterCur = cameraPram.Shutter;
                //                 cameraSelect.GainCur = cameraPram.Gain;
                // 
                //                 cameraSelect.TriggerDelayAbs = cameraPram.TriggerDelayAbs;
                //                 cameraSelect.LineDebouncerTimeAbs = cameraPram.LineDebouncerTimeAbs;
                //                 cameraSelect.OutLineTime = cameraPram.OutLineTime;
                //                 cameraSelect.ImageAngle = cameraPram.ImageAngle;
                // 
                //                 cameraSelect.UseFlag = cameraPram.UseFlag;
                //camera1.SetExtTrigger();
            }
        }
        private void btnTest_Click(object sender, EventArgs e)
        {
            HWndCtrl hWndctrl = CameraShowUnitDic[currentSettingIndex].HWndUnit.HWndCtrl;

            //if (CurrentImgArrary[currentSettingIndex - 1] == null ||
            //  CurrentImgArrary[currentSettingIndex - 1].IsInitialized() == false)
            //{
            //    MessageBox.Show("当前相机无图像数据", "提示",
            //    MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}

            if (null == hWndctrl.getWndImage())
            {
                MessageBox.Show("当前相机无图像数据", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = comboBox_CamShotPos.SelectedIndex;

            ImageEventArgs imageData = new ImageEventArgs(Command.拍照位置1 + idx, hWndctrl.getWndImage(), currentSettingIndex);

            StopCameraContinuousShot();
            g_bFinalIsOk = g_bIsOk[currentSettingIndex - 1] = true;
            foreach (var item in ToolsFactory.ToolsDic[currentSettingIndex])
            {
                item.IsRuned = false;
            }
            bShowResult = false;
            RunningImage(imageData, true);
        }
        private void btnTestContinus_Click(object sender, EventArgs e)
        {
            if (btnTestContinus.BackColor == System.Drawing.SystemColors.Control)
            {
                btnTestContinus.BackColor = Color.LimeGreen;
                btnTestContinus.Text = "连续测试中";
            }
            else
            {
                btnTestContinus.BackColor = System.Drawing.SystemColors.Control;
                btnTestContinus.Text = "连续测试";
            }
        }

        private void btnOpenImage_Click(object sender, EventArgs e)
        {
            if (openImageFileDialog.ShowDialog() == DialogResult.OK)
            {
                string file = openImageFileDialog.FileName;

                CurrentImgArrary[currentSettingIndex - 1] = new HImage(file);
                //if(EasyMath.hMap.IsInitialized())
                //{
                //    CurrentImgArrary[currentSettingIndex - 1] =  CurrentImgArrary[currentSettingIndex - 1].MapImage(EasyMath.hMap);
                //}

                HWndCtrl hWndctrl = CameraShowUnitDic[currentSettingIndex].HWndUnit.HWndCtrl;
                hWndctrl.ClearList();
                hWndctrl.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
                hWndctrl.AddIconicVar(CurrentImgArrary[currentSettingIndex - 1]);
                hWndctrl.Repaint();
            }
        }
        private void btnContinuousShot_Click(object sender, EventArgs e)
        {

            if (cameraSelect == null)
            {
                MessageBox.Show("相机未连接 ", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cameraSelect.IsLink == false)
            {
                CameraPram cameraPram = ToolsFactory.GetCameraPram(cameraSelect.CameraIndex);

                if (cameraSelect.Open())
                {
                    cameraSelect.ShuterCur = cameraPram.Shutter;
                    cameraSelect.GainCur = cameraPram.Gain;
                    cameraSelect.TriggerDelayAbs = cameraPram.TriggerDelayAbs;
                    cameraSelect.LineDebouncerTimeAbs = cameraPram.LineDebouncerTimeAbs;
                    cameraSelect.OutLineTime = cameraPram.OutLineTime;
                    cameraSelect.ImageAngle = cameraPram.ImageAngle;
                    cameraSelect.UseFlag = cameraPram.UseFlag;
                }
                if (cameraSelect.IsLink == false)
                {
                    MessageBox.Show("相机未连接 ", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            //修改关联的运行按钮状态
            //btnRun.Text = "运行";
            //btnRun.BackColor = SystemColors.Control;

            foreach (var item in CameraManger.CameraDic.Values)
            {
                if (item.IsContinuousShot && item.CameraIndex != cameraSelect.CameraIndex)
                {
                    item.ContinuousShotStop();
                }
            }

            List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(cameraSelect.CameraIndex);

            int idx = comboBox_CamShotPos.SelectedIndex;

            // cameraSelect.ShuterCur = listCameraPram[idx].Shutter;
            // cameraSelect.GainCur = listCameraPram[idx].Gain;


            if (cameraSelect.IsContinuousShot)
            {
                btnContinuousShot.Text = "连续采集";
                cameraSelect.ContinuousShotStop();
            }
            else
            {
                btnContinuousShot.Text = "停止采集";
                cameraSelect.ContinuousShot();
            }

            // cameraSelect.OneShot(Command.OnShot);
        }


        public void btnAddTool_Click(object sender, EventArgs e)
        {
            frmToolSelect select = new frmToolSelect(currentSettingIndex);
            DialogResult result = select.ShowDialog();
            if (result == DialogResult.OK)
            {
                CameraShowUnitDic[currentSettingIndex].DgvTool.Refresh();
                InitResultTablte();
            }
        }

        private void btnDeleteTool_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("是否删除当前工具? ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result != DialogResult.Yes)
            {
                return;
            }

            InitResultTablte();
            if (CameraShowUnitDic[currentSettingIndex].DgvTool.Rows.Count < 1)
            {
                return;
            }
            int index = CameraShowUnitDic[currentSettingIndex].DgvTool.CurrentRow.Index;

            ToolsFactory.DeleteTool(currentSettingIndex, index);
            CameraShowUnitDic[currentSettingIndex].DgvTool.Refresh();
            InitResultTablte();
        }

        private async void btnSaveTool_Click(object sender, EventArgs e)
        {
            string message = "";
            bool ok = false;
            await Task.Run(() =>
            {
                try
                {
                    // LoginSetting(false);
                    ToolsFactory.SaveTools(UserSetting.Instance.ProjectPath);
                    ok = true;
                }
                catch (Exception ex)
                {
                    Util.WriteLog(this.GetType(), ex);
                    message = ex.Message;
                }
            });
            if (ok)
            {
                UserSetting.Instance.SaveSetting();
                //InitResultTablte();
                LoginSetting(true);

                MessageBox.Show("数据保存成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            mainframe.button_save_file.Enabled = true;
        }
        private async void btnSaveProjectAs_Click(object sender, EventArgs e)
        {
            string files;

            if (saveProjectFileDialog.ShowDialog() == DialogResult.OK)
            {
                files = saveProjectFileDialog.FileName;
                await Task.Run(() =>
                {
                    try
                    {
                        // LoginSetting(false);

                        ToolsFactory.SaveTools(files);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("保存失败:" + ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                });
                UserSetting.Instance.ProjectPath = files;
                LoadProject();
                LoginSetting(true);

            }/* if */
        }
        public void menuClick(object sender, EventArgs e)
        {
            ToolStripItem item = sender as ToolStripItem;

            switch (item.Text)
            {
                case "打开工程":
                    btnOpenProject_Click(sender, e);
                    break;
                case "保存工程":
                    btnSaveTool_Click(sender, e);
                    break;
                case "另存为":

                    btnSaveProjectAs_Click(sender, e);

                    break;
                case "相机设置":
                    btnCameraSetting_Click(sender, e);
                    break;
            }

        }

        public void HwndDbClickEvent(object sender, MouseDbdownEventArgs e)
        {
            if (1 == e.dbIdx)
            {
                for (int i = 0; i < CameraShowUnitDic.Count; i++)
                {
                    if (sender == CameraShowUnitDic[i + 1].HWndUnit.HWndCtrl)
                    {
                        if (bShowFullWnd)
                        {
                            bShowFullWnd = false;
                            ChangeSize(-1);
                        }
                        else
                        {
                            bShowFullWnd = true;
                            ChangeSize(i + 1);
                        }
                    }
                }

            }
        }
        public void MenuViewClick(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;

            switch (item.Name)
            {
                case "btnCamera1":
                    ChangeSize(1);
                    break;
                case "btnCamera2":
                    ChangeSize(2);
                    break;
                case "btnCamera3":
                    ChangeSize(3);
                    break;
                case "btnCamera4":
                    ChangeSize(4);
                    break;
                case "btnCamera5":
                    ChangeSize(5);
                    break;
                case "btnCamera6":
                    ChangeSize(6);
                    break;
                case "btnCamera7":
                    ChangeSize(7);
                    break;
                case "btnCamera8":
                    ChangeSize(8);
                    break;
                case "btnCameraAll":
                    ChangeSize(-1);
                    break;
                default:
                    break;
            }

        }

        private void btnOpenProject_Click(object sender, EventArgs e)
        {
            string files;
            if (openProjectFileDialog.ShowDialog() == DialogResult.OK)
            {
                files = openProjectFileDialog.FileName;

                UserSetting.Instance.ProjectPath = files;
                LoadProject();

            }
        }

        public void btnDeleteResult_Click(object sender, EventArgs e)
        {
            //if (StatusManger.Instance.IsChecker == false)
            //{
            //    MessageBox.Show("点检模式下才能清除数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}
            DialogResult result = MessageBox.Show("是否清除统计结果", "提示",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result != DialogResult.OK)
            {
                return;
            }

            try
            {
                DateTime dt = DateTime.Now;
                string timeNow = dt.ToString();
                string dayNow = dt.ToString("yyyy_MM_dd");
                string project = System.IO.Path.GetFileNameWithoutExtension
                    (UserSetting.Instance.ProjectPath);

                for (int i = 0; i < dtResultShow.Rows.Count; i++)
                {
                    string files = string.Format("D:\\data\\{0}\\清零保存\\{0}_相机{1}_{2}.csv", project, i + 1, dayNow);
                    SaveResult(i, files);
                }

                InitResultTablte();
            }
            catch (Exception ex)
            {
                Util.WriteLog(this.GetType(), ex);
                SetNotifyMessage(string.Format("运行结果保存出现异常"));
            }

        }

        public void OnClose()
        {
            //StatusManger.Instance.InvocModbus[0].Close();
            //StatusManger.Instance.InvocModbus[1].Close();


            try
            {

                foreach (var item in CameraManger.CameraDic.Values)
                {
                    if (item.IsLink)//
                    {
                        if (item.IsContinuousShot)
                        {
                            item.ContinuousShotStop();
                        }
                    }
                }

                Thread.Sleep(500);
                CameraManger.Close();


            }
            catch (Exception ex)
            {
                Util.writelogsss("CameraManger.Close:" + ex.ToString());
            }

            try
            {

                IniStatus.hqmes.uninit();

                Util.writelogsss("MES成功释放");
            }
            catch (Exception ex)
            {
                Util.writelogsss("MES释放失败hqmes.uninit()" + ex.ToString());
            }

            string iniPath = Environment.CurrentDirectory + "\\user.ini";

            INIOperation.INIWriteValue(iniPath, "database", "FpWOName", IniStatus.szFpWOName);
            INIOperation.INIWriteValue(iniPath, "database", "Line", IniStatus.LineName);
            INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount", ng_count.ToString());
            INIOperation.INIWriteValue(iniPath, "setting", "okImageCount", ok_count.ToString());
            //modbusTcp.Close();
            //cardItem.CloseCard();
        }

        private void btn_quit_Click(object sender, EventArgs e)
        {
            //OnClose();
            mainframe.Close();
        }
        private void btnInterlocking_Click(object sender, EventArgs e)
        {
            //StatusManger status = StatusManger.Instance;
            //if (status.IsInterlocking)
            //{
            //    status.IsInterlocking = false;
            //    btn_quit.BackColor = SystemColors.Control;
            //    btn_quit.Text = "联机";
            //}
            //else
            //{
            //    status.IsInterlocking = true;
            //    btn_quit.BackColor = Color.Green;
            //    btn_quit.Text = "联机中";
            //}
        }


        private void btnRun_Click(object sender, EventArgs e)
        {
            StatusManger status = StatusManger.Instance;
            if (CameraManger.CameraDic == null)
            {
                MessageBox.Show("相机个数异常,无法开始", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            StopCameraContinuousShot();
            StatusManger.Instance.InvocModbus[0].EnableReceiveDataEvent();
            StatusManger.Instance.InvocModbus[1].EnableReceiveDataEvent();

            return;
            // 
            //             int isExtIndex = CameraManger.CameraDic.ToList().FindIndex(x => x.Value.IsExtTrigger);
            //             bool isExtFlage = false;
            //             if (isExtIndex > -1)
            //             {
            //                 isExtFlage = true;
            //             }
            //             if (isExtFlage)
            //             {
            //                 foreach (var item in CameraManger.CameraDic.Values)
            //                 {
            //                     item.ContinuousShotStop();
            //                 }
            // 
            //                 btnRun.Text = "运行";
            //                 btnRun.BackColor = SystemColors.Control;
            //                 status.RuningStatus = RuningStatus.等待运行;
            //             }
            //             else
            //             {
            //                 foreach (var item in CameraManger.CameraDic.Values)
            //                 {
            //                     if (item.UseFlag)
            //                     {
            //                         item.SetExtTrigger();
            //                     }
            //                 }
            // 
            //                 for (int i = 0; i < cameraCount; i++)
            //                 {
            //                     int key = i + 1;
            //                     if (CameraManger.CameraDic.ContainsKey(key))
            //                     {
            //                         if (CameraManger.CameraDic[key].UseFlag)
            //                         {
            //                             ShowMessage(key, "等待触发");
            //                         }
            //                         else
            //                         {
            //                             ShowMessage(key, "未使用");
            //                         }
            //                     }
            //                     else
            //                     {
            //                         ShowMessage(key, "未连接");
            //                     }
            //                 }


            //CameraBase camera = CameraManger.CameraDic.ToList().Find(x => x.IsExtTrigger == true)

            //CameraBase camera1 = null;

            //foreach (var item in CameraManger.CameraDic.Values.ToList())
            //{

            //    if (true == item.IsExtTrigger)
            //    {
            //        camera1 = item;
            //        break;
            //    }
            //}

            //                IMatching matchingTool = ToolsFactory.ToolsDic[0].ToList().Find(
            //x => (x.Name == x.GetToolType()))) ;

            //CameraBase camera = CameraManger.CameraDic.Values.ToList().Find(x => x.IsExtTrigger == true);

            //if (camera != null)
            //{
            //    btnRun.Text = "运行中";
            //    btnRun.BackColor = Color.Green;
            //    status.RuningStatus = RuningStatus.等待产品;
            //}
            //else
            //{
            //    SetNotifyMessage(string.Format("无正在运行相机"));
            //}
            //             }
        }


        /// <summary>
        /// 获取MAC
        /// </summary>
        /// <returns></returns>
        public static string GetMacByNetworkInterface()
        {
            try
            {
                NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
                foreach (NetworkInterface ni in interfaces)
                {
                    return BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes());
                }
            }
            catch (Exception)
            {
            }
            return "00-00-00-00-00-00";
        }

        /// <summary>
        /// AES256加密
        /// </summary>
        /// <param name="encryptStr">明文</param>
        /// <param name="key">密钥</param>
        /// <returns></returns>
        public static string AES256_Encrypt(string encryptStr, string key)
        {
            byte[] keyArray = UTF8Encoding.UTF8.GetBytes(key);
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(encryptStr);
            RijndaelManaged rDel = new RijndaelManaged();
            rDel.Key = keyArray;
            rDel.Mode = CipherMode.ECB;
            rDel.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = rDel.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        //private void bangdingMes()
        //{


        //    //方法描述: 根据电脑主机名和 MAC，获取当前机台所属的站点名称、站点 ID、线 体请求参数,MES_BA_WI6027 用户名：固定为 sys  密码：固定为 sysuser 方法名称：MES_BA_WI6027
        //    //客户名称：如 OPPO、HONOR

        //    try
        //    {
        //        string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //            + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6028" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //            + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "baj_c02\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";

        //        //ListBox1.Items.Add("绑定-str1-" + str1);
        //        SetNotifyMessage("服务器地址：//10.120.2.30:8088/WMI.asmx" + "绑定-str1-" + str1);
        //        Util.writelogsss("服务器地址：//10.120.2.30:8088/WMI.asmx" + "绑定-str1-" + str1);

        //        string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //        //ListBox1.Items.Add("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);
        //        SetNotifyMessage("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);
        //        Util.writelogsss("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);


        //        string str2 = WebReferences.WMI01(str11);
        //        //ListBox1.Items.Add("绑定-str2-WebReferences.WMI01(str11)--" + str2);
        //        //SetNotifyMessage("绑定-str2-WebReferences.WMI01(str11)--" + str2);
        //        //Util.writelogsss("绑定-str2-WebReferences.WMI01(str11)--" + str2);

        //        //ListBox1.Items.Add("绑定-str2-前三十位数--" + Strings.Left(str2, 30));

        //        SetNotifyMessage("绑定-str2-前三十位数--" + str2.Substring(0, 30));
        //        Util.writelogsss("绑定-str2-前三十位数--" + str2.Substring(0, 30));

        //        string ss = "";
        //        //ss = "{" & Chr(34) & "state" & Chr(34) & ":" & Chr(34) & "true" & Chr(34) & "," & Chr(34) & "content" & Chr(34) & ":" & Chr(34) & "{" & Chr(34) & "BAJ_MO" & Chr(34) & ":" & Chr(34) & "[{" _
        //        //    & Chr(34) & "baj_n01" & Chr(34) & ":" & Chr(34) & "314" & Chr(34) & "," _
        //        //     & Chr(34) & "baj_c02" & Chr(34) & ":" & Chr(34) & "100000201316" & Chr(34) & "," _
        //        //      & Chr(34) & "baj_c03" & Chr(34) & ":" & Chr(34) & "K91813DA1_1_GOLD_CK" & Chr(34) & "," _
        //        //       & Chr(34) & "baj_c04" & Chr(34) & ":" & Chr(34) & "0" & Chr(34) & "," _
        //        //        & Chr(34) & "baj_c05" & Chr(34) & ":" & Chr(34) & "813QZ4??????????" & Chr(34) & "," _
        //        //         & Chr(34) & "baj_c06" & Chr(34) & ":" & Chr(34) & "0" & Chr(34) & "," _
        //        //          & Chr(34) & "baj_c07" & Chr(34) & ":" & Chr(34) & "" & Chr(34) & "," _
        //        //           & Chr(34) & "baj_c08" & Chr(34) & ":" & Chr(34) & "GOLD" & Chr(34) & "," _
        //        //            & Chr(34) & "baj_c9" & Chr(34) & ":" & "," _
        //        //             & Chr(34) & "baj_c10" & Chr(34) & ":" & Chr(34) & "SW_K91813DA1_20180913212948_prd_stable_fvcs_rebuilt_stable" & Chr(34) & "," _
        //        //              & Chr(34) & "baj_c11" & Chr(34) & ":" & Chr(34) & "2000" & Chr(34) & ","

        //        //If InStr(ss, "true") Then
        //        //    testModel = ss.Substring(InStrRev(ss, "baj_c03") + 10, 20)
        //        //    testModel = testModel.Replace(Chr(34), "")
        //        //    testModel = testModel.Replace(",", "")

        //        //    ' testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
        //        //    ListBox1.Items.Add("testModel-" & testModel)
        //        //    writelog("testModel-" & testModel)
        //        //End If


        //        ss = str2.Substring(0, 400);
        //        if (ss.Contains("true"))
        //        {
        //            //ListBox1.Items.Add("绑定-str2包含true");
        //            SetNotifyMessage("绑定-str2包含true");
        //            Util.writelogsss("绑定-str2包含true");

        //            IniStatus.testModel = ss.Substring(System.Convert.ToInt32(Strings.InStrRev(ss, "baj_c03", -1, (Microsoft.VisualBasic.CompareMethod)0) + 10), 20);
        //            //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
        //            //ListBox1.Items.Add("绑定-testModel-提取第一步：baj_c03" + IniStatus.testModel);
        //            SetNotifyMessage("绑定-testModel-提取第一步：baj_c03" + IniStatus.testModel);
        //            Util.writelogsss("绑定-testModel-提取第一步：baj_c03" + IniStatus.testModel);

        //            IniStatus.testModel = IniStatus.testModel.Replace('\u0022', '\0');
        //            //ListBox1.Items.Add("绑定-testModel-提取第二步：去掉影号" + Module1.testModel);
        //            SetNotifyMessage("绑定-testModel-提取第二步：去掉影号" + IniStatus.testModel);
        //            Util.writelogsss("绑定-testModel-提取第二步：去掉影号" + IniStatus.testModel);

        //            IniStatus.testModel = IniStatus.testModel.Replace(",", "");
        //            IniStatus.testModel = IniStatus.testModel.Replace(" ", "");
        //            IniStatus.testModel = IniStatus.testModel.Trim();
        //            string pattern = "[A-Za-z0-9_ -]";
        //            MatchCollection listss = Regex.Matches(IniStatus.testModel, pattern);
        //            string theee = "";
        //            foreach (var v in listss)
        //            {
        //                theee += v.ToString();
        //            }
        //            IniStatus.testModel = theee;
        //            showTestmode.Text = IniStatus.testModel;
        //            GongdanNow.Text = IniStatus.szFpWOName;
        //            //ListBox1.Items.Add("绑定-testModel-提取第三步：去掉，" + Module1.testModel);
        //            SetNotifyMessage("绑定-testModel-提取第三步：去掉，" + IniStatus.testModel);
        //            Util.writelogsss("绑定-testModel-提取第三步：去掉，" + IniStatus.testModel);

        //            //ListBox1.Items.Add("绑定-testModel-" + Module1.testModel);
        //            SetNotifyMessage("绑定-testModel-" + IniStatus.testModel);
        //            Util.writelogsss("绑定-testModel-" + IniStatus.testModel);
        //            label10.ForeColor = Color.Green;
        //            label10.Text = "工单-" + IniStatus.szFpWOName + "  绑定-" + IniStatus.testModel + "成功";
        //        }
        //        else
        //        {
        //            //ListBox1.Items.Add("绑定-str2不包含true");
        //            SetNotifyMessage("绑定-str2不包含true");
        //            Util.writelogsss("绑定-str2不包含true");
        //            label10.ForeColor = Color.Red;
        //            label10.Text = "工单-" + IniStatus.szFpWOName + "  绑定失败";
        //        }
        //        string thecurr = "";
        //        if (IniStatus.currentstation2 != "0000")
        //        {
        //            thecurr = IniStatus.currentstation2;
        //        }
        //        else if (IniStatus.currentstation != "0000")
        //        {
        //            thecurr = IniStatus.currentstation;
        //        }
        //        else
        //        {
        //            thecurr = IniStatus.currentstation3;
        //        }


        //        string str3 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //        + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6026" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //        + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "bag_c01\\" + "\u0022" + ":\\" + "\u0022" + thecurr + "\\" + "\u0022" + "," + "\\" + "\u0022" + "baj_c02\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //        //ListBox1.Items.Add("str3-" + str3);
        //        SetNotifyMessage("绑定-str3-" + str3);
        //        Util.writelogsss("绑定-str3-" + str3);

        //        string str4 = AES256_Encrypt(str3, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //        //ListBox1.Items.Add("str4-AES256_Encrypt(str3, a7x3qsz12edc45tgfrbi67yhnmju89i9)-" + str4);
        //        SetNotifyMessage("绑定-str4-AES256_Encrypt(str3, a7x3qsz12edc45tgfrbi67yhnmju89i9)-" + str4);
        //        Util.writelogsss("绑定-str4-AES256_Encrypt(str3, a7x3qsz12edc45tgfrbi67yhnmju89i9)-" + str4);

        //        string str6 = WebReferences.WMI01(str4);
        //        //ListBox1.Items.Add("绑定-str6- WebReferences.WMI01(str4)-" + str6);
        //        SetNotifyMessage("绑定-str6- WebReferences.WMI01(str4)-" + str6);
        //        Util.writelogsss("绑定-str6- WebReferences.WMI01(str4)-" + str6);

        //        string strkeypartlist = "";

        //        //str6 = "{" & Chr(34) & "state" & Chr(34) & ":" & Chr(34) & "true" & Chr(34) & "," & Chr(34) & "content" & Chr(34) & ":" & Chr(34) & "{" & Chr(34) & "BAJ_MO" & Chr(34) & ":" & Chr(34) & "[{" _
        //        //    & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "sssss" & Chr(34) & "," _
        //        //    & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //    & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Imi_1" & Chr(34) & "," _
        //        //     & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "02" & Chr(34) & "," _
        //        //       & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "Imei_1" & Chr(34) & "," _
        //        //    & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //    & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Imi_1" & Chr(34) & "," _
        //        //     & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
        //        //      & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "GiftBoxMaterial1" & Chr(34) & "," _
        //        //          & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //          & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //       & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
        //        //        & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "OperationGuide" & Chr(34) & "," _
        //        //        & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //        & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //         & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
        //        //          & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "Guarantee" & Chr(34) & "," _
        //        //          & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //          & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
        //        //           & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
        //        //            & Chr(34) & "ba6_c03" & Chr(34) & ":" & "," _
        //        //             & Chr(34) & "baj_c10" & Chr(34) & ":" & Chr(34) & "SW_K91813DA1_20180913212948_prd_stable_fvcs_rebuilt_stable" & Chr(34) & "," _
        //        //              & Chr(34) & "baj_c11" & Chr(34) & ":" & Chr(34) & "2000" & Chr(34) & ","



        //        string ss1 = "";
        //        if (str6.IndexOf("true") + 1 > 0)
        //        {
        //            IniStatus.keypartlistnum = 0;
        //            //ListBox1.Items.Add("绑定-keypartlistnum-" + System.Convert.ToString(Module1.keypartlistnum));
        //            SetNotifyMessage("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));
        //            Util.writelogsss("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));

        //            while (true)
        //            {
        //                if (str6.IndexOf("bai_c03") + 1 > 0)
        //                {
        //                    strkeypartlist = str6.Substring(str6.IndexOf("bai_c03") + 10, 20);
        //                    Util.writelogsss("绑定-strkeypartlist-" + strkeypartlist);

        //                    strkeypartlist = strkeypartlist.Substring(0, Strings.InStrRev(strkeypartlist, ",", -1, (Microsoft.VisualBasic.CompareMethod)0) - 2);
        //                    Util.writelogsss("绑定-strkeypartlist-" + strkeypartlist);

        //                    try
        //                    {
        //                        strkeypartlist = strkeypartlist.Replace('\u0022', '\0');
        //                        strkeypartlist = strkeypartlist.Trim();
        //                    }
        //                    catch (Exception)
        //                    {

        //                    }

        //                    string strkeypartlist11 = strkeypartlist.Remove(0, 1);
        //                    //ListBox1.Items.Add("绑定-strkeypartlist-" + strkeypartlist);
        //                    SetNotifyMessage("绑定-strkeypartlist11-" + strkeypartlist11);
        //                    Util.writelogsss("绑定-strkeypartlist-" + strkeypartlist);

        //                    Util.writelogsss("绑定-strkeypartlist11-" + strkeypartlist11);

        //                    ss1 = str6.Substring(str6.IndexOf("bai_c05") + 10, 3);
        //                    //ListBox1.Items.Add("绑定-是否-" + ss1);
        //                    SetNotifyMessage("绑定-是否-" + ss1);
        //                    Util.writelogsss("绑定-是否-" + ss1);

        //                    if (ss1.IndexOf("02") + 1 > 0)
        //                    {
        //                        str6 = str6.Substring(System.Convert.ToInt32(str6.IndexOf("bai_c05") + 11), str6.Length - (str6.IndexOf("bai_c05") + 1) - 10);
        //                        //ListBox1.Items.Add("绑定-str6-" + str6);
        //                        SetNotifyMessage("绑定-str6-" + str6);
        //                        Util.writelogsss("绑定-str6-" + str6);

        //                    }
        //                    else
        //                    {
        //                        IniStatus.keypartlistnum++;
        //                        //ListBox1.Items.Add("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));
        //                        SetNotifyMessage("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));
        //                        Util.writelogsss("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));

        //                        //strkeypartlist = str6.Substring(InStr(str6, "bai_c03") + 10, 20)
        //                        //strkeypartlist = strkeypartlist.Substring(0, InStrRev(strkeypartlist, ",") - 2)
        //                        IniStatus.keypartlist[IniStatus.keypartlistnum] = strkeypartlist11;
        //                        str6 = str6.Substring(str6.IndexOf("bai_c05") + 11, str6.Length - (str6.IndexOf("bai_c05") + 1) - 10);
        //                        //ListBox1.Items.Add("绑定-str6-" + str6);
        //                        SetNotifyMessage("绑定-str6-" + str6);
        //                        Util.writelogsss("绑定-str6-" + str6);

        //                    }
        //                }
        //                else
        //                {
        //                    break;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        label10.ForeColor = Color.Red;
        //        label10.Text = "工单-" + IniStatus.szFpWOName + "绑定-异常-" + ex.Message;
        //        //ListBox1.Items.Add("绑定-异常-" + ex.Message);
        //        SetNotifyMessage("绑定-异常-" + ex.Message);
        //    }
        //}
        //private void tiaomagongdan2()
        //{
        //    //found_ng_raoma = false;

        //    try
        //    {
        //        //if (cbx_bangding.Checked || cbx_hedui.Checked || cbx_guozhan.Checked)
        //        if (true)
        //        {
        //            SetNotifyMessage("根据条码获取工单----");
        //            //ListBox1.Items.Add("根据条码获取工单----");

        //            string strlogo = IniStatus.codevalue;
        //            SetNotifyMessage("条码----" + strlogo);
        //            string theFPSN = "";

        //            string str00 = "{" + '\u0022' + "user" + '\u0022' + ":" + '\u0022' + IniStatus.user + '\u0022' + "," + '\u0022' + "password" + '\u0022' + ":" + '\u0022' + IniStatus.password2 + '\u0022' + ","
        //                + '\u0022' + "method" + '\u0022' + ":" + '\u0022' + "MES_AS_WI1032" + '\u0022' + "," + '\u0022' + "servername" + '\u0022' + ":" + '\u0022' + IniStatus.Database + '\u0022' + ","
        //                + '\u0022' + "methodparameter" + '\u0022' + ":" + '\u0022' + "{\\" + '\u0022' + "KP_NM\\" + '\u0022' + ":\\" + '\u0022' + "PcbSN" + "\\" + '\u0022' + ",\\" + '\u0022' + "KP_Value\\" + '\u0022'
        //                + ":\\" + '\u0022' + "" + "\\" + '\u0022' + ",\\" + '\u0022' + "PSN\\" + '\u0022'
        //                + ":\\" + '\u0022' + strlogo + "\\" + '\u0022' + ",\\" + '\u0022' + "S_NM\\" + '\u0022'
        //                + ":\\" + '\u0022' + "LinkKeyPart1" + "\\" + '\u0022' + "}" + '\u0022' + "}";
        //            SetNotifyMessage("根据条码获取Fpsn-str00----" + str00);

        //            string str01 = AES256_Encrypt(str00, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            SetNotifyMessage("根据条码获取Fpsn-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);
        //            //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            string str02 = WebReferences.WMI01(str01);
        //            SetNotifyMessage("根据条码获取Fpsn-  WebReferences.WMI01(str01)----" + str02);

        //            //提取工单信息
        //            //gongdan = str2.Substring(System.Convert.ToInt32(InStrRev(str2, "BAJ_MO") + 10), 200);

        //            theFPSN = str02.Substring(System.Convert.ToInt32(Strings.InStrRev(str02, "KP_Value", -1, (Microsoft.VisualBasic.CompareMethod)0) + 1), 60);

        //            //Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0)
        //            //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
        //            SetNotifyMessage("根据条码获取Fpsn-  " + theFPSN);

        //            theFPSN = SearchMidString(theFPSN, "_Value", "KP_PN");
        //            SetNotifyMessage("根据条码获取Fpsn-  " + theFPSN);

        //            theFPSN = theFPSN.Replace(System.Convert.ToString('\u0022'), "");

        //            theFPSN = theFPSN.Replace(",", "");
        //            theFPSN = theFPSN.Replace(" ", "");
        //            theFPSN = theFPSN.Replace(":", "");

        //            theFPSN = theFPSN.Trim();
        //            theFPSN = IniStatus.codevalue;
        //            SetNotifyMessage("根据条码获取最终Fpsn：  " + theFPSN);
        //            //FpSN

        //            if (str02.IndexOf("true") + 1 > 0)
        //            {

        //                //ListBox1.Items.Add("条码----" + strlogo);
        //                //{"user":"sys","password":"sysuser","method":"MES_PA_WI101T","servername":"SAM","methodparameter":"{\"BarCodeType\":\"Imei_1\",\"BarCode\":\"359234090000086\"}"}

        //                string str1 = "{" + '\u0022' + "user" + '\u0022' + ":" + '\u0022' + IniStatus.user + '\u0022' + "," + '\u0022' + "password" + '\u0022' + ":" + '\u0022' + IniStatus.password2 + '\u0022' + ","
        //                + '\u0022' + "method" + '\u0022' + ":" + '\u0022' + "MES_PA_WI101T" + '\u0022' + "," + '\u0022' + "servername" + '\u0022' + ":" + '\u0022' + IniStatus.Database + '\u0022' + ","
        //                + '\u0022' + "methodparameter" + '\u0022' + ":" + '\u0022' + "{\\" + '\u0022' + "BarCodeType\\" + '\u0022' + ":\\" + '\u0022' + "PcbSN" + "\\" + '\u0022' + ",\\" + '\u0022' + "BarCode\\" + '\u0022'
        //                + ":\\" + '\u0022' + theFPSN + "\\" + '\u0022' + "}" + '\u0022' + "}";
        //                SetNotifyMessage("根据条码获取工单-str1----" + str1);
        //                //ListBox1.Items.Add("根据条码获取工单-str1----" + str1);

        //                string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                SetNotifyMessage("根据条码获取工单-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9）----" + str11);
        //                //ListBox1.Items.Add("根据条码获取工单-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9）----" + str11);

        //                string str2 = System.Convert.ToString(WebReferences.WMI01(str11));
        //                SetNotifyMessage("根据条码获取工单- WebReferences.WMI01(str11)----" + str2.Substring(0, 100));
        //                //ListBox1.Items.Add("根据条码获取工单- WebReferences.WMI01(str11)----" + str2);

        //                //提取工单信息
        //                string gongdan = "";
        //                //gongdan = str2.Substring(System.Convert.ToInt32(InStrRev(str2, "BAJ_MO") + 10), 200);

        //                gongdan = str2.Substring(System.Convert.ToInt32(Strings.InStrRev(str2, "BAJ_MO", -1, (Microsoft.VisualBasic.CompareMethod)0) + 10), 200);
        //                //Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0)
        //                //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
        //                gongdan = SearchMidString(gongdan, "baj_c02", "baj_c03");
        //                gongdan = gongdan.Replace(System.Convert.ToString('\u0022'), "");

        //                gongdan = gongdan.Replace(",", "");
        //                gongdan = gongdan.Replace(" ", "");
        //                gongdan = gongdan.Replace(":", "");

        //                gongdan = gongdan.Trim();
        //                ///'''''''

        //                SetNotifyMessage("当前工单-" + IniStatus.szFpWOName);
        //                //ListBox1.Items.Add("当前工单-" + gongdan);

        //                SetNotifyMessage("获取工单-" + gongdan);
        //                //ListBox1.Items.Add("获取工单-" + gongdan);

        //                if (gongdan == IniStatus.szFpWOName)
        //                {

        //                    SetNotifyMessage("工单一致，继续作业-");
        //                    //ListBox1.Items.Add("工单一致，继续作业-");

        //                }
        //                else
        //                {
        //                    //found_ng1 = true;
        //                    IniStatus.szFpWOName = gongdan;
        //                    //TextBox4.Text = IniStatus.szFpWOName;
        //                    //testModel = "";
        //                    GongdanNow.Text = IniStatus.szFpWOName;
        //                    //lbl_gd.Text = IniStatus.szFpWOName;

        //                    SetNotifyMessage("工单不同，切换工单-");
        //                    //ListBox1.Items.Add("工单不同，准备切换工单-");
        //                    //try
        //                    //{
        //                    //    SetNotifyMessage("根据工单" + gongdan + "重新获取信息-");
        //                    //    //ListBox1.Items.Add("根据工单" + gongdan + "重新获取信息-");
        //                    //    ini_gongdan(gongdan);
        //                    //    writelog("根据工单" + gongdan + "获得model-" + testModel);
        //                    //    ListBox1.Items.Add("根据工单" + gongdan + "获得model-" + testModel);

        //                    //    writelog("查询是否模板" + testModel + "已存在");
        //                    //    ListBox1.Items.Add("查询是否模板" + testModel + "已存在");

        //                    //    if ((new Microsoft.VisualBasic.Devices.ServerComputer()).FileSystem.FileExists(strFilePath + "JobFiles\\" + testModel + ".vpp"))
        //                    //    {
        //                    //        writelog("模板" + testModel + "存在，准备打开");
        //                    //        ListBox1.Items.Add("模板" + testModel + "存在，准备打开");

        //                    //        try
        //                    //        {
        //                    //            //testModel = "S87567AA1_WL"
        //                    //            mToolGroup.Dispose();
        //                    //            Form1.TextBox1.Text = "作业正在打开，请耐心等待。。。";
        //                    //            Form1.Show();
        //                    //            Form1.TopMost = true;

        //                    //            try
        //                    //            {
        //                    //                mToolGroup = (CogToolGroup)(CogSerializer.LoadObjectFromFile(strFilePath + "JobFiles\\" + testModel + ".vpp"));
        //                    //                lastJob = testModel;

        //                    //                initool();
        //                    //                loadtoolA();
        //                    //                loadtoolB();
        //                    //                loadtoolC();
        //                    //                loadtoolD();
        //                    //                loadtoolE();
        //                    //                loadtoolF();
        //                    //                loadtoolG();
        //                    //                WritePrivateProfileString("LastJobName", "JobName", lastJob, strFilePath + "JobFiles\\Job.ini");
        //                    //                //在界面上显示当前作业名称
        //                    //                curjobname.Text = lastJob;
        //                    //                Form1.Dispose();
        //                    //                writelog("模板" + testModel + "打开成功");
        //                    //                ListBox1.Items.Add("模板" + testModel + "打开成功");

        //                    //            }
        //                    //            catch (Exception ex)
        //                    //            {
        //                    //                ListBox1.Items.Add(ex.Message);
        //                    //                writelog(ex.Message);
        //                    //                writelog("模板" + testModel + "打开失败-" + ex.Message);
        //                    //                ListBox1.Items.Add("模板" + testModel + "打开失败-" + ex.Message);

        //                    //                MessageBox.Show(ex.Message);

        //                    //            }

        //                    //        }
        //                    //        catch (Exception ex)
        //                    //        {
        //                    //            lastJob = curjobname.Text;
        //                    //            SetNotifyMessage("模板" + testModel + "打开失败-" + ex.Message);
        //                    //            MessageBox.Show("下载失败");
        //                    //            Form1.Dispose();
        //                    //        }

        //                    //    }
        //                    //    else
        //                    //    {
        //                    //        found_ng1 = true;
        //                    //        SetNotifyMessage("模板" + testModel + "不存在，请创建模板");
        //                    //        //ListBox1.Items.Add("模板" + testModel + "不存在，请创建模板");
        //                    //        MessageBox.Show("模板" + testModel + "不存在，请创建模板");
        //                    //    }
        //                    //}
        //                    //catch (Exception)
        //                    //{

        //                    //}
        //                }
        //            }
        //            else
        //            {
        //                SetNotifyMessage("根据条码获取Fpsn-失败  " + theFPSN);

        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        SetNotifyMessage("根据条码获取工单-ex----" + ex.Message);
        //        //ListBox1.Items.Add("根据条码获取工单-ex----" + ex.Message);
        //        //found_ng1 = true;
        //    }
        //}
        //private void shangchuanMes()
        //{
        //    string strlogo = "";
        //    try
        //    {
        //        //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
        //        strlogo = IniStatus.codevalue;

        //        SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
        //        Util.writelogsss("LOGO过站-strlogo----" + strlogo);

        //        //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

        //    }
        //    catch (Exception)
        //    {
        //        SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
        //        Util.writelogsss("LOGO过站-strlogo----未选择第几个条码过站");

        //        //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
        //    }

        //    //TextBox2.Text = strlogo;
        //    if (strlogo != "" && IniStatus.lianji == true)
        //    {

        //        SetNotifyMessage("LOGO过站-开始上传");
        //        Util.writelogsss("LOGO过站-开始上传");

        //        //ListBox1.Items.Add("LOGO过站-开始上传");
        //        try
        //        {
        //            string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.user + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.password2 + "\u0022" + ","
        //                + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI1014" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.Database + "\u0022" + ","
        //                + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022"
        //                + ":\\" + "\u0022" + IniStatus.PcbSN + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //            SetNotifyMessage("LOGO过站-str1 = " + str1);
        //            Util.writelogsss("LOGO过站-str1 = " + str1);

        //            //ListBox1.Items.Add("LOGO过站-str1 = " + str1);
        //            string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            SetNotifyMessage("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            Util.writelogsss("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

        //            //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            string str2 = WebReferences.WMI01(str11);
        //            SetNotifyMessage("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
        //            Util.writelogsss("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);

        //            //ListBox1.Items.Add("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
        //            if (str2.IndexOf("true") + 1 > 0)
        //            {
        //                string str3 = str2.Substring(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8, str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);
        //                SetNotifyMessage("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
        //                Util.writelogsss("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

        //                //ListBox1.Items.Add("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
        //                //6)MES_BA_WI6011   // 查询站点是否可以过站
        //                string str4 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method"
        //                    + "\u0022" + ":" + "\u0022" + "MES_BA_WI6011" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter"
        //                    + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "Stationid\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.currentstation + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + str3 + "\\" + "\u0022" + ",\\" + "\u0022" + "Mo\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //                SetNotifyMessage("LOGO过站-str4 = " + str4);
        //                Util.writelogsss("LOGO过站-str4 = " + str4);

        //                //ListBox1.Items.Add("LOGO过站-str4 = " + str4);
        //                str4 = AES256_Encrypt(str4, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                SetNotifyMessage("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
        //                Util.writelogsss("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);

        //                //ListBox1.Items.Add("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
        //                string str5 = WebReferences.WMI01(str4);
        //                SetNotifyMessage("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
        //                Util.writelogsss("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);

        //                //ListBox1.Items.Add("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
        //                if (str5.IndexOf("true") + 1 > 0)
        //                {
        //                    //lbl_Status.BackColor = Color.White
        //                    //lbl_Status.Text = "前站成功"
        //                    //7)MES_BA_WI6041   // 将数据提交到数据库中

        //                    IniStatus.szflag = "pass";
        //                    IniStatus.szResult = "ok";

        //                    string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6041" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "snresult" + "\u0022" + ":{" + "\u0022" + "BtMac" + "\u0022" + ":" + "\u0022" + "BtMac" + "\u0022" + "," + "\u0022" + "ChipId" + "\u0022" + ":" + "\u0022" + "ChipId" + "\u0022" + "," + "\u0022" + "CustSN" + "\u0022" + ":" + "\u0022" + "CustSN" + "\u0022" + "," + "\u0022" + "FpSN" + "\u0022" + ":" + "\u0022" + "FpSN" + "\u0022" + "," + "\u0022" + "Imei_1" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_2" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_3" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Imei_4" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "LanMac" + "\u0022" + ":" + "\u0022" + "LanMac" + "\u0022" + "," + "\u0022" + "MEID" + "\u0022" + ":" + "\u0022" + "MEID" + "\u0022" + "," + "\u0022" + "NetCode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Wifi2Mac" + "\u0022" + ":" + "\u0022" + "Wifi2Mac" + "\u0022" + "," + "\u0022" + "WifiMac" + "\u0022" + ":" + "\u0022" + "WifiMac" + "\u0022" + "," + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + "ZW3224LP2J" + "\u0022" + "}," + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + str3 + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + IniStatus.currentstation + "\u0022" + "," + "\u0022" + "testStationName" + "\u0022" + ":" + "\u0022" + IniStatus.currentstationName + "\u0022" + "," + "\u0022" + "linename"
        //                    + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + "Upgrade_V5.0.0.1" + "\u0022" + "}," + "\u0022" + "itemresult" + "\u0022" + ":[{" + "\u0022" + "testCondition" + "\u0022" + ":" + "\u0022" + "testCondition1" + "\u0022" + "," + "\u0022" + "testItem" + "\u0022" + ":" + "\u0022" + "testItem1" + "\u0022" + "," + "\u0022" + "testResult" + "\u0022" + ":" + "\u0022" + "testResult1" + "\u0022" + "," + "\u0022" + "testUpperLimit" + "\u0022" + ":" + "\u0022" + "testUpperLimit1" + "\u0022" + "," + "\u0022" + "testLowerLimit" + "\u0022" + ":" + "\u0022" + "testLowerLimit1" + "\u0022" + "," + "\u0022" + "testFlag" + "\u0022" + ":" + "\u0022" + "testFlag1" + "\u0022" + "}]," + "\u0022" + "specialList" + "\u0022" + ":[{" + "\u0022" + "GiftBoxWeight" + "\u0022" + ":" + "\u0022" + "0.1" + "\u0022" + "}]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult
        //                    + "\u0022" + "}}";
        //                    SetNotifyMessage("LOGO过站-str6 = " + str6);
        //                    Util.writelogsss("LOGO过站-str6 = " + str6);

        //                    //ListBox1.Items.Add("LOGO过站-str6 = " + str6);
        //                    string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                    //SetNotifyMessage("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
        //                    //Util.writelogsss("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

        //                    //ListBox1.Items.Add("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
        //                    string str8 = WebReferences.WMI01(str7);
        //                    SetNotifyMessage("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
        //                    Util.writelogsss("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);

        //                    //ListBox1.Items.Add("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
        //                    if (str8.IndexOf("true") + 1 > 0)
        //                    {

        //                        //lbl_Status.Text = "PASS";
        //                        //lbl_Status.ForeColor = Color.Green;
        //                        //lbl_show_guozhan.Text = "PASS";
        //                        //lbl_show_guozhan.ForeColor = Color.Green;

        //                        //Module1.writelog("LOGO过站-上传结果----PASS");
        //                        //ListBox1.Items.Add("LOGO过站-上传结果----PASS");
        //                        //过站状态.BackColor = Color.Green;
        //                        //lbl_show_guozhan.BackColor = Color.White;
        //                        label10.ForeColor = Color.Green;
        //                        label10.Text = str8;

        //                        //button5.BackColor = Color.Green;
        //                        //button5.Text = "Mes已过站";

        //                        //SoundPlayer soundp = new SoundPlayer("pass.wav");
        //                        //soundp.Play();

        //                    }
        //                    else
        //                    {
        //                        //Module1.found_ng4 = true;

        //                        //lbl_Status.ForeColor = Color.Red;
        //                        SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
        //                        Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

        //                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                        str8 = str8.Substring(str8.IndexOf("content") + 11, str8.Length - (str8.IndexOf("content") + 1) - 13);
        //                        //lbl_Status.Text = str8;
        //                        //lbl_show_guozhan.Text = str8;
        //                        //lbl_show_guozhan.ForeColor = Color.Red;
        //                        //过站状态.BackColor = Color.Red;
        //                        //lbl_show_guozhan.BackColor = Color.White;

        //                        label10.ForeColor = Color.Red;
        //                        label10.Text = str8;

        //                        SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
        //                        Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

        //                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                        //button5.BackColor = Color.Red;
        //                        //button5.Text = "Mes未过站";

        //                        //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //                        //soundp.Play();
        //                    }
        //                }
        //                else
        //                {
        //                    //Module1.found_ng_qian = true;
        //                    //Module1.found_ng4 = true;

        //                    //lbl_Status.ForeColor = Color.Red;
        //                    SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
        //                    Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

        //                    //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
        //                    str5 = str5.Substring(str5.IndexOf("content") + 11, str5.Length - (str5.IndexOf("content") + 1) - 13);
        //                    //lbl_Status.Text = str5;
        //                    //lbl_show_guozhan.Text = str5;
        //                    //lbl_show_guozhan.ForeColor = Color.Red;
        //                    //过站状态.BackColor = Color.Red;
        //                    //lbl_show_guozhan.BackColor = Color.White;
        //                    label10.ForeColor = Color.Red;
        //                    label10.Text = str5;
        //                    SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
        //                    Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

        //                    //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
        //                    //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                    //button5.BackColor = Color.Red;
        //                    //button5.Text = "Mes未过站";

        //                    //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //                    //soundp.Play();
        //                }

        //            }
        //            else
        //            {
        //                //Module1.found_ng4 = true;

        //                //lbl_Status.ForeColor = Color.Red;
        //                //lbl_Status.Text = str2;
        //                //lbl_show_guozhan.Text = str2;
        //                //lbl_show_guozhan.ForeColor = Color.Red;
        //                //过站状态.BackColor = Color.Red;
        //                //lbl_show_guozhan.BackColor = Color.White;

        //                SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
        //                Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

        //                //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
        //                str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
        //                SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
        //                Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

        //                label10.ForeColor = Color.Red;
        //                label10.Text = str2;
        //                //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
        //                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                //button5.BackColor = Color.Red;
        //                //button5.Text = "Mes未过站";

        //                //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //                //soundp.Play();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            //Module1.found_ng4 = true;

        //            SetNotifyMessage("LOGO过站-----" + ex.Message);
        //            Util.writelogsss("LOGO过站-----" + ex.Message);

        //            //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
        //            label10.ForeColor = Color.Red;
        //            label10.Text = ex.Message;
        //            //lbl_Status.ForeColor = Color.Red;
        //            //lbl_Status.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.ForeColor = Color.Red;
        //            //过站状态.BackColor = Color.Red;
        //            //lbl_show_guozhan.BackColor = Color.White;
        //            //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //            //button5.BackColor = Color.Red;
        //            //button5.Text = "Mes未过站";

        //            //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //            //soundp.Play();
        //        }

        //    }
        //    else
        //    {

        //        //lbl_Status.ForeColor = Color.Red;
        //        //lbl_Status.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.ForeColor = Color.Red;
        //        //过站状态.BackColor = Color.Red;
        //        //lbl_show_guozhan.BackColor = Color.White;

        //        //Module1.found_ng4 = true;
        //    }
        //}


        //方法描述:根据电脑主机名和 MAC，获取当前机台所属的站点名称、站点 ID、线
        // 体请求参数: 用户名 szUser，密码 szPassword，方法名称szDatabase，客户名称； mac地址，电脑名
        //private void getMacAddress()
        //{
        //    string strlogo = "";
        //    try
        //    {
        //        //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);

        //        strlogo = IniStatus.codevalue;

        //        SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
        //        Util.writelogsss("LOGO过站-strlogo----" + strlogo);

        //        //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

        //    }
        //    catch (Exception)
        //    {
        //        SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
        //        Util.writelogsss("LOGO过站-strlogo----未选择第几个条码过站");

        //        //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
        //    }

        //    //TextBox2.Text = strlogo;
        //    if (strlogo != "" && IniStatus.lianji == true)
        //    {

        //        SetNotifyMessage("LOGO过站-开始上传");
        //        Util.writelogsss("LOGO过站-开始上传");

        //        //ListBox1.Items.Add("LOGO过站-开始上传");
        //        try
        //        {

        //            //string strlogo = IniStatus.codevalue;
        //            SetNotifyMessage("条码----" + strlogo);
        //            Util.writelogsss("条码----" + strlogo);

        //            string theFPSN = "";
        //            string str00 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //                + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6027" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //                + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "PSN\\" + "\u0022" + ":\\" + "\u0022" + "" + "\\" + "\u0022" + ",\\" + "\u0022" + "mac\\" + "\u0022" + ":\\" + "\u0022"
        //                + "8C:EC:4B:C8:55:DC"
        //            + "\\" + "\u0022" + ",\\" + "\u0022" + "hostName\\" + "\u0022" + ":\\" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //            //string str00 = "{" + '\u0022' + "user" + '\u0022' + ":" + '\u0022' + IniStatus.szUser + '\u0022' + "," + '\u0022' + "password" + '\u0022' + ":" + '\u0022' + IniStatus.szPassword + '\u0022' + ","
        //            //    + '\u0022' + "method" + '\u0022' + ":" + '\u0022' + "MES_AS_WI1032" + '\u0022' + "," + '\u0022' + "servername" + '\u0022' + ":" + '\u0022' + IniStatus.szDatabase + '\u0022' + ","
        //            //    + '\u0022' + "methodparameter" + '\u0022' + ":" + '\u0022' + "{\\" + '\u0022' + "KP_NM\\" + '\u0022' + ":\\" + '\u0022' + IniStatus.szPcbSN + "\\" + '\u0022' + ",\\" + '\u0022' + "KP_Value\\" + '\u0022'
        //            //    + ":\\" + '\u0022' + strlogo + "\\" + '\u0022' + ",\\" + '\u0022' + "PSN\\" + '\u0022'
        //            //    + ":\\" + '\u0022' + "" + "\\" + '\u0022' + ",\\" + '\u0022' + "S_NM\\" + '\u0022'
        //            //    + ":\\" + '\u0022' + "LinkKeyPart1" + "\\" + '\u0022' + "}" + '\u0022' + "}";
        //            SetNotifyMessage("获取线体----" + str00);
        //            Util.writelogsss("获取线体----" + str00);

        //            string str01 = AES256_Encrypt(str00, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            SetNotifyMessage("获取线体-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);
        //            Util.writelogsss("获取线体-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);

        //            //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            string str02 = WebReferences.WMI01(str01);
        //            SetNotifyMessage("获取线体-  WebReferences.WMI01(str01)----" + str02);
        //            Util.writelogsss("获取线体-  WebReferences.WMI01(str01)----" + str02);
        //            if (str02.Contains("true"))
        //            {
        //                string xianti = "";
        //                xianti = SearchMidString(str02, "Line", "UserDatabase");
        //                SetNotifyMessage("获取线体-  " + xianti);
        //                Util.writelogsss("获取线体：  " + xianti);

        //                xianti = xianti.Replace(System.Convert.ToString('\u0022'), "");

        //                xianti = xianti.Replace(",", "");
        //                xianti = xianti.Replace(" ", "");
        //                xianti = xianti.Replace(":", "");
        //                IniStatus.LineName = xianti.Trim();
        //                SetNotifyMessage("获取线体-  " + IniStatus.LineName);
        //                Util.writelogsss("获取线体：  " + IniStatus.LineName);

        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            //Module1.found_ng4 = true;
        //            g_bFinalIsOk = false;

        //            SetNotifyMessage("获取线体-----" + ex.Message);
        //            Util.writelogsss("获取线体-----" + ex.Message);

        //            //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
        //            label10.ForeColor = Color.Red;
        //            label10.Text = ex.Message;
        //            //lbl_Status.ForeColor = Color.Red;
        //            //lbl_Status.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.ForeColor = Color.Red;
        //            //过站状态.BackColor = Color.Red;
        //            //lbl_show_guozhan.BackColor = Color.White;
        //            //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //            //label10.BackColor = Color.Black ;
        //            //label10.Text = "Mes未过站";

        //            //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //            //soundp.Play();
        //        }

        //    }
        //    else
        //    {

        //        //lbl_Status.ForeColor = Color.Red;
        //        //lbl_Status.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.ForeColor = Color.Red;
        //        //过站状态.BackColor = Color.Red;
        //        //lbl_show_guozhan.BackColor = Color.White;

        //        //Module1.found_ng4 = true;
        //    }
        //}

        //private void shangchuanMesShell(int thetag)
        //{
        //    string strlogo = "";
        //    try
        //    {
        //        //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
        //        strlogo = IniStatus.codevalue;

        //        SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
        //        Util.writelogsss("LOGO过站-strlogo----" + strlogo);

        //        //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

        //    }
        //    catch (Exception)
        //    {
        //        SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
        //        Util.writelogsss("LOGO过站-strlogo----未选择第几个条码过站");

        //        //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
        //    }

        //    //TextBox2.Text = strlogo;
        //    if (strlogo != "" && IniStatus.lianji == true)
        //    {

        //        SetNotifyMessage("LOGO过站-开始上传");
        //        Util.writelogsss("LOGO过站-开始上传");

        //        //ListBox1.Items.Add("LOGO过站-开始上传");
        //        try
        //        {

        //            //string strlogo = IniStatus.codevalue;
        //            SetNotifyMessage("条码----" + strlogo);
        //            Util.writelogsss("条码----" + strlogo);

        //            string theFPSN = "";
        //            //账户，密码，方法名称，IMEI,识别条码结果
        //            string str00 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //                + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI101F" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //                + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "PSN\\" + "\u0022" + ":\\" + "\u0022" + "" + "\\" + "\u0022" + ",\\" + "\u0022" + "S_NM\\" + "\u0022" + ":\\" + "\u0022"
        //                + "" + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //            //string str00 = "{" + '\u0022' + "user" + '\u0022' + ":" + '\u0022' + IniStatus.szUser + '\u0022' + "," + '\u0022' + "password" + '\u0022' + ":" + '\u0022' + IniStatus.szPassword + '\u0022' + ","
        //            //    + '\u0022' + "method" + '\u0022' + ":" + '\u0022' + "MES_AS_WI1032" + '\u0022' + "," + '\u0022' + "servername" + '\u0022' + ":" + '\u0022' + IniStatus.szDatabase + '\u0022' + ","
        //            //    + '\u0022' + "methodparameter" + '\u0022' + ":" + '\u0022' + "{\\" + '\u0022' + "KP_NM\\" + '\u0022' + ":\\" + '\u0022' + IniStatus.szPcbSN + "\\" + '\u0022' + ",\\" + '\u0022' + "KP_Value\\" + '\u0022'
        //            //    + ":\\" + '\u0022' + strlogo + "\\" + '\u0022' + ",\\" + '\u0022' + "PSN\\" + '\u0022'
        //            //    + ":\\" + '\u0022' + "" + "\\" + '\u0022' + ",\\" + '\u0022' + "S_NM\\" + '\u0022'
        //            //    + ":\\" + '\u0022' + "LinkKeyPart1" + "\\" + '\u0022' + "}" + '\u0022' + "}";
        //            SetNotifyMessage("根据条码获取PSN-str00----" + str00);
        //            Util.writelogsss("根据条码获取PSN-str00----" + str00);

        //            string str01 = AES256_Encrypt(str00, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            SetNotifyMessage("根据条码获取PSN-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);
        //            Util.writelogsss("根据条码获取PSN-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);

        //            //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            string str02 = WebReferences.WMI01(str01);
        //            SetNotifyMessage("根据条码获取PSN-  WebReferences.WMI01(str01)----" + str02);
        //            Util.writelogsss("根据条码获取PSN-  WebReferences.WMI01(str01)----" + str02);

        //            string str2 = str02;

        //            JObject jsonObject = JObject.Parse(str02);


        //            JArray contentArray = (JArray)jsonObject["content"];

        //            theFPSN = (string)contentArray[0]["PcbSN"];



        //            //theFPSN = IniStatus.codevalue;
        //            SetNotifyMessage("根据条码获取PSN：  " + theFPSN);
        //            Util.writelogsss("根据条码获取PSN：  " + theFPSN);











        //            //string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //            //    + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI1014" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //            //    + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022"
        //            //    + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //            //SetNotifyMessage("LOGO过站-str1 = " + str1);
        //            //Util.writelogsss("LOGO过站-str1 = " + str1);

        //            ////ListBox1.Items.Add("LOGO过站-str1 = " + str1);
        //            //string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            //SetNotifyMessage("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            //Util.writelogsss("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

        //            ////ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            //string str2 = WebReferences.WMI01(str11);
        //            //SetNotifyMessage("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
        //            //Util.writelogsss("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);

        //            //ListBox1.Items.Add("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
        //            if (str2.IndexOf("true") + 1 > 0)
        //            {
        //                string thestationid = "";
        //                string thestationname = "";

        //                if (thetag == 1)
        //                {
        //                    thestationid = IniStatus.currentstation;
        //                    thestationname = IniStatus.currentstationName;

        //                }
        //                if (thetag == 3)
        //                {
        //                    thestationid = IniStatus.currentstation3;
        //                    thestationname = IniStatus.currentstationName3;

        //                }
        //                //string str3 = str2.Substring(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8, str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);
        //                //SetNotifyMessage("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
        //                //Util.writelogsss("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

        //                //ListBox1.Items.Add("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
        //                //6)MES_BA_WI6011   // 查询站点是否可以过站
        //                string str4 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method"
        //                    + "\u0022" + ":" + "\u0022" + "MES_BA_WI6011" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter"
        //                    + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "Stationid\\" + "\u0022" + ":\\" + "\u0022" + thestationid + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + theFPSN + "\\" + "\u0022" + ",\\" + "\u0022" + "Mo\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //                SetNotifyMessage("LOGO过站-str4 = " + str4);
        //                Util.writelogsss("LOGO过站-str4 = " + str4);

        //                //ListBox1.Items.Add("LOGO过站-str4 = " + str4);
        //                str4 = AES256_Encrypt(str4, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                SetNotifyMessage("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
        //                Util.writelogsss("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);

        //                //ListBox1.Items.Add("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
        //                string str5 = WebReferences.WMI01(str4);
        //                SetNotifyMessage("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
        //                Util.writelogsss("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);

        //                //ListBox1.Items.Add("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
        //                if (str5.IndexOf("true") + 1 > 0)
        //                {
        //                    //lbl_Status.BackColor = Color.White
        //                    //lbl_Status.Text = "前站成功"
        //                    //7)MES_BA_WI6041   // 将数据提交到数据库中

        //                    IniStatus.szflag = "pass";
        //                    IniStatus.szResult = "ok";

        //                    string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6041" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "snresult" + "\u0022" + ":{" + "\u0022" + "BtMac" + "\u0022" + ":" + "\u0022" + "BtMac" + "\u0022" + "," + "\u0022" + "ChipId" + "\u0022" + ":" + "\u0022" + "ChipId" + "\u0022" + "," + "\u0022" + "CustSN" + "\u0022" + ":" + "\u0022" + "CustSN" + "\u0022" + "," + "\u0022" + "FpSN" + "\u0022" + ":" + "\u0022" + "FpSN" + "\u0022" + "," + "\u0022" + "Imei_1" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_2" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_3" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Imei_4" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "LanMac" + "\u0022" + ":" + "\u0022" + "LanMac" + "\u0022" + "," + "\u0022" + "MEID" + "\u0022" + ":" + "\u0022" + "MEID" + "\u0022" + "," + "\u0022" + "NetCode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Wifi2Mac" + "\u0022" + ":" + "\u0022" + "Wifi2Mac" + "\u0022" + "," + "\u0022" + "WifiMac" + "\u0022" + ":" + "\u0022" + "WifiMac" + "\u0022" + "," + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + "ZW3224LP2J" + "\u0022" + "}," + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + theFPSN + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + thestationid + "\u0022" + "," + "\u0022" + "testStationName" + "\u0022" + ":" + "\u0022" + thestationname + "\u0022" + "," + "\u0022" + "linename"
        //                    + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + "Upgrade_V5.0.0.1" + "\u0022" + "}," + "\u0022" + "itemresult" + "\u0022" + ":[{" + "\u0022" + "testCondition" + "\u0022" + ":" + "\u0022" + "testCondition1" + "\u0022" + "," + "\u0022" + "testItem" + "\u0022" + ":" + "\u0022" + "testItem1" + "\u0022" + "," + "\u0022" + "testResult" + "\u0022" + ":" + "\u0022" + "testResult1" + "\u0022" + "," + "\u0022" + "testUpperLimit" + "\u0022" + ":" + "\u0022" + "testUpperLimit1" + "\u0022" + "," + "\u0022" + "testLowerLimit" + "\u0022" + ":" + "\u0022" + "testLowerLimit1" + "\u0022" + "," + "\u0022" + "testFlag" + "\u0022" + ":" + "\u0022" + "testFlag1" + "\u0022" + "}]," + "\u0022" + "specialList" + "\u0022" + ":[{" + "\u0022" + "GiftBoxWeight" + "\u0022" + ":" + "\u0022" + "0.1" + "\u0022" + "}]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult
        //                    + "\u0022" + "}}";
        //                    SetNotifyMessage("LOGO过站-str6 = " + str6);
        //                    Util.writelogsss("LOGO过站-str6 = " + str6);

        //                    //ListBox1.Items.Add("LOGO过站-str6 = " + str6);
        //                    string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                    //SetNotifyMessage("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
        //                    //Util.writelogsss("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

        //                    //ListBox1.Items.Add("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
        //                    string str8 = WebReferences.WMI01(str7);
        //                    SetNotifyMessage("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
        //                    Util.writelogsss("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);

        //                    //ListBox1.Items.Add("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
        //                    if (str8.IndexOf("true") + 1 > 0)
        //                    {

        //                        //lbl_Status.Text = "PASS";
        //                        //lbl_Status.ForeColor = Color.Green;
        //                        //lbl_show_guozhan.Text = "PASS";
        //                        //lbl_show_guozhan.ForeColor = Color.Green;

        //                        //Module1.writelog("LOGO过站-上传结果----PASS");
        //                        //ListBox1.Items.Add("LOGO过站-上传结果----PASS");
        //                        //过站状态.BackColor = Color.Green;
        //                        //lbl_show_guozhan.BackColor = Color.White;
        //                        label10.ForeColor = Color.Green;
        //                        label10.Text = str8;
        //                        //dgvResultShow.BackColor = Color.Green;
        //                        //dgvResultShow.ForeColor = Color.Black;
        //                        ////button5.BackColor = Color.Green;
        //                        //dgvResultShow.Text = "Mes已过站";

        //                        //SoundPlayer soundp = new SoundPlayer("pass.wav");
        //                        //soundp.Play();

        //                    }
        //                    else
        //                    {
        //                        //Module1.found_ng4 = true;
        //                        g_bFinalIsOk = false;
        //                        label10.ForeColor = Color.Red;
        //                        label10.Text = str8;

        //                        //lbl_Status.ForeColor = Color.Red;
        //                        SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
        //                        Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

        //                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                        str8 = str8.Substring(str8.IndexOf("content") + 11, str8.Length - (str8.IndexOf("content") + 1) - 13);
        //                        //lbl_Status.Text = str8;
        //                        //lbl_show_guozhan.Text = str8;
        //                        //lbl_show_guozhan.ForeColor = Color.Red;
        //                        //过站状态.BackColor = Color.Red;
        //                        //lbl_show_guozhan.BackColor = Color.White;



        //                        SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
        //                        Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

        //                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                        //dgvResultShow.BackColor = Color.Red;
        //                        //dgvResultShow.ForeColor = Color.Black;
        //                        //dgvResultShow.Text = "Mes未过站";

        //                        //g_bFinalIsOk = false;

        //                        //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //                        //soundp.Play();
        //                    }
        //                }
        //                else
        //                {
        //                    //Module1.found_ng_qian = true;
        //                    //Module1.found_ng4 = true;
        //                    g_bFinalIsOk = false;
        //                    label10.ForeColor = Color.Red;
        //                    label10.Text = str5;
        //                    //lbl_Status.ForeColor = Color.Red;
        //                    SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
        //                    Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

        //                    //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
        //                    str5 = str5.Substring(str5.IndexOf("content") + 11, str5.Length - (str5.IndexOf("content") + 1) - 13);
        //                    //lbl_Status.Text = str5;
        //                    //lbl_show_guozhan.Text = str5;
        //                    //lbl_show_guozhan.ForeColor = Color.Red;
        //                    //过站状态.BackColor = Color.Red;
        //                    //lbl_show_guozhan.BackColor = Color.White;

        //                    SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
        //                    Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

        //                    //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
        //                    //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                    //label10.BackColor = Color.Red;
        //                    //label10.Text = "Mes未过站";
        //                    //g_bFinalIsOk = false;

        //                    //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //                    //soundp.Play();
        //                }

        //            }
        //            else
        //            {
        //                //Module1.found_ng4 = true;
        //                g_bFinalIsOk = false;

        //                //lbl_Status.ForeColor = Color.Red;
        //                //lbl_Status.Text = str2;
        //                //lbl_show_guozhan.Text = str2;
        //                //lbl_show_guozhan.ForeColor = Color.Red;
        //                //过站状态.BackColor = Color.Red;
        //                //lbl_show_guozhan.BackColor = Color.White;
        //                label10.ForeColor = Color.Red;
        //                label10.Text = str2;
        //                SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
        //                Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

        //                //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
        //                str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
        //                SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
        //                Util.writelogsss("LOGO过站-FAIL---str2---" + str2);


        //                //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
        //                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                //label10.BackColor = Color.Red;
        //                //label10.Text = "Mes未过站";

        //                //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //                //soundp.Play();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            //Module1.found_ng4 = true;
        //            g_bFinalIsOk = false;

        //            SetNotifyMessage("LOGO过站-----" + ex.Message);
        //            Util.writelogsss("LOGO过站-----" + ex.Message);

        //            //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
        //            label10.ForeColor = Color.Red;
        //            label10.Text = ex.Message;
        //            //lbl_Status.ForeColor = Color.Red;
        //            //lbl_Status.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.ForeColor = Color.Red;
        //            //过站状态.BackColor = Color.Red;
        //            //lbl_show_guozhan.BackColor = Color.White;
        //            //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //            //label10.BackColor = Color.Red;
        //            //label10.Text = "Mes未过站";

        //            //SoundPlayer soundp = new SoundPlayer("NG.wav");
        //            //soundp.Play();
        //        }

        //    }
        //    else
        //    {

        //        //lbl_Status.ForeColor = Color.Red;
        //        //lbl_Status.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.ForeColor = Color.Red;
        //        //过站状态.BackColor = Color.Red;
        //        //lbl_show_guozhan.BackColor = Color.White;

        //        //Module1.found_ng4 = true;
        //    }
        //}

        //private void shangchuanMes2(int thetag)
        //{
        //    string strlogo = "";
        //    try
        //    {
        //        //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
        //        strlogo = IniStatus.codevalue;

        //        SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
        //        Util.writelogsss("LOGO过站-strlogo----" + strlogo);

        //        //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

        //    }
        //    catch (Exception)
        //    {
        //        SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
        //        Util.writelogsss("LOGO过站-strlogo----未选择第几个条码过站");

        //        //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
        //    }
        //    string thestationid = "";
        //    string thestationname = "";

        //    if (thetag == 1)
        //    {
        //        thestationid = IniStatus.currentstation;
        //        thestationname = IniStatus.currentstationName;

        //    }
        //    if (thetag == 3)
        //    {
        //        thestationid = IniStatus.currentstation3;
        //        thestationname = IniStatus.currentstationName3;

        //    }
        //    //TextBox2.Text = strlogo;
        //    if (strlogo != "" && IniStatus.lianji == true)
        //    {

        //        SetNotifyMessage("LOGO过站-开始上传");
        //        //ListBox1.Items.Add("LOGO过站-开始上传");
        //        try
        //        {
        //            string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //                + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI1014" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //                + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022"
        //                + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //            SetNotifyMessage("LOGO过站-str1 = " + str1);
        //            Util.writelogsss("LOGO过站-str1 = " + str1);

        //            //ListBox1.Items.Add("LOGO过站-str1 = " + str1);
        //            string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            SetNotifyMessage("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            Util.writelogsss("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

        //            //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            string str2 = WebReferences.WMI01(str11);
        //            SetNotifyMessage("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
        //            //ListBox1.Items.Add("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
        //            if (str2.IndexOf("true") + 1 > 0)
        //            {

        //                string str3 = str2.Substring(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8, str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);
        //                SetNotifyMessage("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
        //                //ListBox1.Items.Add("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
        //                //6)MES_BA_WI6011   // 查询站点是否可以过站
        //                Util.writelogsss("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

        //                string str4 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method"
        //                    + "\u0022" + ":" + "\u0022" + "MES_BA_WI6011" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter"
        //                    + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "Stationid\\" + "\u0022" + ":\\" + "\u0022" + thestationid + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + str3 + "\\" + "\u0022" + ",\\" + "\u0022" + "Mo\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //                SetNotifyMessage("LOGO过站-str4 = " + str4);
        //                Util.writelogsss("LOGO过站-str4 = " + str4);

        //                //ListBox1.Items.Add("LOGO过站-str4 = " + str4);
        //                str4 = AES256_Encrypt(str4, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                SetNotifyMessage("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
        //                Util.writelogsss("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);

        //                //ListBox1.Items.Add("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
        //                string str5 = WebReferences.WMI01(str4);
        //                SetNotifyMessage("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
        //                Util.writelogsss("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);

        //                //ListBox1.Items.Add("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
        //                if (str5.IndexOf("true") + 1 > 0)
        //                {
        //                    //lbl_Status.BackColor = Color.White
        //                    //lbl_Status.Text = "前站成功"
        //                    //7)MES_BA_WI6041   // 将数据提交到数据库中

        //                    IniStatus.szflag = "pass";
        //                    IniStatus.szResult = "ok";

        //                    string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6041" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "snresult" + "\u0022" + ":{" + "\u0022" + "BtMac" + "\u0022" + ":" + "\u0022" + "BtMac" + "\u0022" + "," + "\u0022" + "ChipId" + "\u0022" + ":" + "\u0022" + "ChipId" + "\u0022" + "," + "\u0022" + "CustSN" + "\u0022" + ":" + "\u0022" + "CustSN" + "\u0022" + "," + "\u0022" + "FpSN" + "\u0022" + ":" + "\u0022" + "FpSN" + "\u0022" + "," + "\u0022" + "Imei_1" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_2" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_3" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Imei_4" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "LanMac" + "\u0022" + ":" + "\u0022" + "LanMac" + "\u0022" + "," + "\u0022" + "MEID" + "\u0022" + ":" + "\u0022" + "MEID" + "\u0022" + "," + "\u0022" + "NetCode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Wifi2Mac" + "\u0022" + ":" + "\u0022" + "Wifi2Mac" + "\u0022" + "," + "\u0022" + "WifiMac" + "\u0022" + ":" + "\u0022" + "WifiMac" + "\u0022" + "," + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + "ZW3224LP2J" + "\u0022" + "}," + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + str3 + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + thestationid + "\u0022" + "," + "\u0022" + "testStationName" + "\u0022" + ":" + "\u0022" + thestationname + "\u0022" + "," + "\u0022" + "linename"
        //                    + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + "Upgrade_V5.0.0.1" + "\u0022" + "}," + "\u0022" + "itemresult" + "\u0022" + ":[{" + "\u0022" + "testCondition" + "\u0022" + ":" + "\u0022" + "testCondition1" + "\u0022" + "," + "\u0022" + "testItem" + "\u0022" + ":" + "\u0022" + "testItem1" + "\u0022" + "," + "\u0022" + "testResult" + "\u0022" + ":" + "\u0022" + "testResult1" + "\u0022" + "," + "\u0022" + "testUpperLimit" + "\u0022" + ":" + "\u0022" + "testUpperLimit1" + "\u0022" + "," + "\u0022" + "testLowerLimit" + "\u0022" + ":" + "\u0022" + "testLowerLimit1" + "\u0022" + "," + "\u0022" + "testFlag" + "\u0022" + ":" + "\u0022" + "testFlag1" + "\u0022" + "}]," + "\u0022" + "specialList" + "\u0022" + ":[{" + "\u0022" + "GiftBoxWeight" + "\u0022" + ":" + "\u0022" + "0.1" + "\u0022" + "}]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult
        //                    + "\u0022" + "}}";
        //                    SetNotifyMessage("LOGO过站-str6 = " + str6);
        //                    Util.writelogsss("LOGO过站-str6 = " + str6);

        //                    //ListBox1.Items.Add("LOGO过站-str6 = " + str6);
        //                    string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                    //SetNotifyMessage("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
        //                    //Util.writelogsss("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

        //                    //ListBox1.Items.Add("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
        //                    string str8 = WebReferences.WMI01(str7);
        //                    SetNotifyMessage("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
        //                    Util.writelogsss("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);

        //                    //ListBox1.Items.Add("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
        //                    if (str8.IndexOf("true") + 1 > 0)
        //                    {

        //                        //lbl_Status.Text = "PASS";
        //                        //lbl_Status.ForeColor = Color.Green;
        //                        //lbl_show_guozhan.Text = "PASS";
        //                        //lbl_show_guozhan.ForeColor = Color.Green;

        //                        //Module1.writelog("LOGO过站-上传结果----PASS");
        //                        //ListBox1.Items.Add("LOGO过站-上传结果----PASS");
        //                        //过站状态.BackColor = Color.Green;
        //                        //lbl_show_guozhan.BackColor = Color.White;


        //                        label10.ForeColor = Color.Green;
        //                        label10.Text = str8;

        //                        //dgvResultShow.ForeColor = Color.Green;

        //                        //dgvResultShow.Text = str8;

        //                        //dgvResultShow.BackColor = Color.Green;
        //                        //dgvResultShow.Text = "Mes已过站";

        //                    }
        //                    else
        //                    {
        //                        //Module1.found_ng4 = true;

        //                        //lbl_Status.ForeColor = Color.Red;
        //                        label10.ForeColor = Color.Red;
        //                        label10.Text = str8;


        //                        SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
        //                        //SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);

        //                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                        str8 = str8.Substring(str8.IndexOf("content") + 11, str8.Length - (str8.IndexOf("content") + 1) - 13);
        //                        //lbl_Status.Text = str8;
        //                        //lbl_show_guozhan.Text = str8;
        //                        //lbl_show_guozhan.ForeColor = Color.Red;
        //                        //过站状态.BackColor = Color.Red;
        //                        //lbl_show_guozhan.BackColor = Color.White;
        //                        g_bFinalIsOk = false;



        //                        SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
        //                        Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);
        //                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                        //dgvResultShow.BackColor = Color.Red;
        //                        //dgvResultShow.ForeColor = Color.Black;
        //                        //dgvResultShow.Text = "Mes未过站";
        //                    }
        //                }
        //                else
        //                {
        //                    //Module1.found_ng_qian = true;
        //                    //Module1.found_ng4 = true;
        //                    label10.ForeColor = Color.Red;
        //                    label10.Text = str5;
        //                    //lbl_Status.ForeColor = Color.Red;
        //                    SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
        //                    //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
        //                    str5 = str5.Substring(str5.IndexOf("content") + 11, str5.Length - (str5.IndexOf("content") + 1) - 13);
        //                    //lbl_Status.Text = str5;
        //                    //lbl_show_guozhan.Text = str5;
        //                    //lbl_show_guozhan.ForeColor = Color.Red;
        //                    //过站状态.BackColor = Color.Red;
        //                    //lbl_show_guozhan.BackColor = Color.White;

        //                    SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
        //                    Util.writelogsss("LOGO过站-FAIL---str5---" + str5);
        //                    g_bFinalIsOk = false;

        //                    //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
        //                    //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                    //dgvResultShow.BackColor = Color.Red;
        //                    //dgvResultShow.ForeColor = Color.Black;
        //                    //dgvResultShow.Text = "Mes未过站";
        //                }

        //            }
        //            else
        //            {
        //                //Module1.found_ng4 = true;

        //                //lbl_Status.ForeColor = Color.Red;
        //                //lbl_Status.Text = str2;
        //                //lbl_show_guozhan.Text = str2;
        //                //lbl_show_guozhan.ForeColor = Color.Red;
        //                //过站状态.BackColor = Color.Red;
        //                //lbl_show_guozhan.BackColor = Color.White;
        //                g_bFinalIsOk = false;

        //                label10.ForeColor = Color.Red;
        //                label10.Text = str2;

        //                SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
        //                //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
        //                str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
        //                SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
        //                Util.writelogsss("LOGO过站-FAIL---str2---" + str2);


        //                //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
        //                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                //dgvResultShow.BackColor = Color.Red;
        //                //dgvResultShow.ForeColor = Color.Black;
        //                //dgvResultShow.Text = "Mes未过站";
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            //Module1.found_ng4 = true;

        //            SetNotifyMessage("LOGO过站-----" + ex.Message);
        //            Util.writelogsss("LOGO过站-----" + ex.Message);
        //            g_bFinalIsOk = false;

        //            //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
        //            label10.ForeColor = Color.Red;
        //            label10.Text = ex.Message;
        //            //lbl_Status.ForeColor = Color.Red;
        //            //lbl_Status.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
        //            //lbl_show_guozhan.ForeColor = Color.Red;
        //            //过站状态.BackColor = Color.Red;
        //            //lbl_show_guozhan.BackColor = Color.White;
        //            //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //            dgvResultShow.BackColor = Color.Red;
        //            dgvResultShow.ForeColor = Color.Black;
        //            dgvResultShow.Text = "Mes未过站";
        //        }

        //    }
        //    else
        //    {

        //        //lbl_Status.ForeColor = Color.Red;
        //        //lbl_Status.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
        //        //lbl_show_guozhan.ForeColor = Color.Red;
        //        //过站状态.BackColor = Color.Red;
        //        //lbl_show_guozhan.BackColor = Color.White;

        //        //Module1.found_ng4 = true;
        //    }
        //}
        //    private void tiaomabangdingMes()
        //    {
        //        string strlogo = "";
        //        try
        //        {
        //            //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
        //            strlogo = IniStatus.codevalue;

        //            SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
        //            //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

        //        }
        //        catch (Exception)
        //        {
        //            SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
        //            //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
        //        }
        //        string UploadBarcode = "";
        //        for (int i = 0; i < listMesSN.Count; i++)
        //        {
        //            if (i == 0)
        //            {
        //                UploadBarcode = "{" + "\u0022" + "DTitle" + "\u0022" + ":" + "\u0022" + IniStatus.keypartlist[i + 1] + "\u0022" + "," + "\u0022" + "DContent" + "\u0022" + ":" + "\u0022" + listMesSN[i] + "\u0022" + "}";
        //            }
        //            else
        //            {
        //                UploadBarcode = UploadBarcode + "," + "{" + "\u0022" + "DTitle" + "\u0022" + ":" + "\u0022" + IniStatus.keypartlist[i + 1] + "\u0022" + "," + "\u0022" + "DContent" + "\u0022" + ":" + "\u0022" + listMesSN[i] + "\u0022" + "}";
        //            }
        //        }
        //        //TextBox2.Text = strlogo;
        //        if (strlogo != "" && IniStatus.lianji == true)
        //        {

        //            SetNotifyMessage("LOGO过站-开始上传");
        //            //ListBox1.Items.Add("LOGO过站-开始上传");
        //            try
        //            {
        //                string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //+ "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI1014" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //+ "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022"
        //+ ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //                Util.writelogsss("str1----" + str1);
        //                //ListBox1.Items.Add("str1----" + str1);
        //                //Util.writelogsss("LOGO过站-strlogo----" + strlogo);

        //                string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                Util.writelogsss("绑定-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9）----" + str11);
        //                //ListBox1.Items.Add("绑定-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9）----" + str11);

        //                string str2 = WebReferences.WMI01(str11);
        //                Util.writelogsss("绑定- WebReferences.WMI01(str11)----" + str2);
        //                //ListBox1.Items.Add("绑定- WebReferences.WMI01(str11)----" + str2);

        //                if (str2.IndexOf("true") + 1 > 0)
        //                {
        //                    IniStatus.szflag = "pass";
        //                    IniStatus.szResult = "ok";


        //                    string str3 = str2.Substring(System.Convert.ToInt32(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8), str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);
        //                    Util.writelogsss("绑定-str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
        //                    //ListBox1.Items.Add("绑定-str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

        //                    string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_AS_WI1018" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + str3 + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + IniStatus.currentstation + "\u0022" + "," + "\u0022" + "testStationName" +
        //                        "\u0022" + ":" + "\u0022" + IniStatus.currentstationName + "\u0022" + "," + "\u0022" + "linename" + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" +
        //                        "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + IniStatus.testVersion + "\u0022" + "}," + "\u0022" + "keypartlist" + "\u0022" + ":["
        //                    + UploadBarcode + "]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult + "\u0022" + "}}";
        //                    Util.writelogsss("str6----" + str6);
        //                    //ListBox1.Items.Add("str6----" + str6);

        //                    string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //                    Util.writelogsss("绑定-AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
        //                    //ListBox1.Items.Add("绑定-AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

        //                    string str8 = WebReferences.WMI01(str7);
        //                    Util.writelogsss("绑定-WebReferences.WMI01(str7)----" + str8);
        //                    //ListBox1.Items.Add("绑定-WebReferences.WMI01(str7)----" + str8);

        //                    if (str8.IndexOf("true") + 1 > 0)
        //                    {
        //                        //Label66.BackColor = Color.White
        //                        //Label66.Text = "上传成功"
        //                        //showLabel66("上传成功")
        //                        //lbl_status2.ForeColor = Color.Green;
        //                        //lbl_status2.Text = "PASS";
        //                        //lbl_show_bangding.ForeColor = Color.Green;
        //                        //lbl_show_bangding.Text = "PASS";

        //                        label10.ForeColor = Color.Green;
        //                        label10.Text = str8;

        //                        //dgvResultShow.BackColor = Color.Green;
        //                        //dgvResultShow.ForeColor = Color.Black;
        //                        //dgvResultShow.Text = "Mes已绑定过站";



        //                        Util.writelogsss("绑定-绑定成功----");
        //                        SetNotifyMessage("绑定-绑定成功----");
        //                        //绑定状态.BackColor = Color.Green;
        //                        //lbl_show_bangding.BackColor = Color.White;

        //                    }
        //                    else
        //                    {
        //                        //Module1.found_ng_qian = true;
        //                        //Module1.found_ng4 = true;
        //                        str8 = str8.Substring(System.Convert.ToInt32(str8.IndexOf("content") + 11), str8.Length - (str8.IndexOf("content") + 1) - 13);
        //                        Util.writelogsss("绑定-str8.Substring(InStr(str8, content) + 10, str8.Length - InStr(str8, content) - 13)----" + str8);
        //                        Util.writelogsss("绑定-绑定失败----");
        //                        //ListBox1.Items.Add("绑定-str8.Substring(InStr(str8, content) + 10, str8.Length - InStr(str8, content) - 13)----" + str8);
        //                        //ListBox1.Items.Add("绑定-绑定失败----");
        //                        label10.ForeColor = Color.Red;
        //                        label10.Text = str8;

        //                        //dgvResultShow.BackColor = Color.Red;
        //                        //dgvResultShow.ForeColor = Color.Black;
        //                        //dgvResultShow.Text = "Mes绑定失败";

        //                        g_bFinalIsOk = false;
        //                        //lbl_status2.ForeColor = Color.Red;
        //                        //lbl_status2.Text = str8;
        //                        //lbl_show_bangding.ForeColor = Color.Red;
        //                        //lbl_show_bangding.Text = str8;
        //                        //绑定状态.BackColor = Color.Red;
        //                        //lbl_show_bangding.BackColor = Color.White;

        //                    }

        //                }
        //                else
        //                {

        //                    //Module1.found_ng4 = true;
        //                    str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
        //                    Util.writelogsss("绑定-str2.Substring(InStr(str2, content) + 10, str2.Length - InStr(str2, content) - 13)----" + str2);
        //                    Util.writelogsss("绑定-绑定失败----");
        //                    //ListBox1.Items.Add("绑定-str2.Substring(InStr(str2, content) + 10, str2.Length - InStr(str2, content) - 13)----" + str2);
        //                    //ListBox1.Items.Add("绑定-绑定失败----");
        //                    //lbl_status2.ForeColor = Color.Red;
        //                    label10.ForeColor = Color.Red;
        //                    label10.Text = str2;

        //                    //dgvResultShow.BackColor = Color.Red;
        //                    //dgvResultShow.ForeColor = Color.Black;
        //                    //dgvResultShow.Text = "Mes绑定失败";
        //                    g_bFinalIsOk = false;

        //                    //lbl_status2.Text = str2;
        //                    //lbl_show_bangding.ForeColor = Color.Red;

        //                    //lbl_show_bangding.Text = str2;
        //                    //绑定状态.BackColor = Color.Red;
        //                    //lbl_show_bangding.BackColor = Color.White;

        //                }

        //            }
        //            catch (Exception ex)
        //            {
        //                //Module1.found_ng4 = true;

        //                SetNotifyMessage("绑定-绑定失败----" + ex.Message);
        //                g_bFinalIsOk = false;

        //                //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
        //                label10.ForeColor = Color.Red;
        //                label10.Text = ex.Message;
        //                //lbl_Status.ForeColor = Color.Red;
        //                //lbl_Status.Text = "LOGO过站-" + ex.Message;
        //                //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
        //                //lbl_show_guozhan.ForeColor = Color.Red;
        //                //过站状态.BackColor = Color.Red;
        //                //lbl_show_guozhan.BackColor = Color.White;
        //                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
        //                //dgvResultShow.BackColor = Color.Red;
        //                //dgvResultShow.ForeColor = Color.Black;
        //                //dgvResultShow.Text = "Mes绑定失败";
        //            }

        //        }
        //        else
        //        {

        //            //lbl_Status.ForeColor = Color.Red;
        //            //lbl_Status.Text = "未联机或者没有选第几个上传！";
        //            //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
        //            //lbl_show_guozhan.ForeColor = Color.Red;
        //            //过站状态.BackColor = Color.Red;
        //            //lbl_show_guozhan.BackColor = Color.White;

        //            //Module1.found_ng4 = true;
        //        }




        //    }



        private void ShowMessage(int cameraIndex, string str)
        {
            HWndCtrl hWndCtrl = CameraShowUnitDic[cameraIndex].HWndUnit.HWndCtrl;

            hWndCtrl.ClearList();
            HWndMessage message = new HWndMessage(str, hWndCtrl.ImageHeight / 2, hWndCtrl.ImageWidth / 2, 40, "green");
            hWndCtrl.AddIconicVar(message);
            hWndCtrl.Repaint();
        }
        private void btnCamera_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            switch (btn.Name)
            {
                case "btnCamera1":

                    ChangeSize(1);
                    break;
                case "btnCamera2":
                    ChangeSize(2);
                    break;
                case "btnCamera3":
                    ChangeSize(3);
                    break;
                case "btnCamera4":
                    ChangeSize(4);
                    break;
                case "btnCamera5":
                    ChangeSize(5);
                    break;
                case "btnCamera6":
                    ChangeSize(6);
                    break;
                case "btnCamera7":
                    ChangeSize(7);
                    break;
                case "btnCamera8":
                    ChangeSize(8);
                    break;
                case "btnCameraAll":
                    ChangeSize(-1);
                    break;
                default:
                    break;
            }
        }


        private void ReadInvocModbusData(int idx = 1)
        {
            //int val1 =0,val2=0 ;
            //if(1 == idx)
            //{
            //    StatusManger.Instance.InvocModbus[0].Read2(1116, ref val1);//Y
            //    StatusManger.Instance.InvocModbus[0].Read2(1124, ref val2);//X
            //    StatusManger.Instance.tgPnt[0].Y = Math.Round(val1/200.0,2);
            //    StatusManger.Instance.tgPnt[0].X = Math.Round(val2/200.0,2);

            //    SetNotifyMessage("取料位1:"+ StatusManger.Instance.tgPnt[0].X.ToString() +"/"+ StatusManger.Instance.tgPnt[0].Y.ToString());
            //    StatusManger.Instance.InvocModbus[0].Read2(1118, ref val1);//Y
            //    StatusManger.Instance.InvocModbus[0].Read2(1126, ref val2);//X
            //    StatusManger.Instance.tgPnt[1].Y = Math.Round(val1/200.0,2);
            //    StatusManger.Instance.tgPnt[1].X = Math.Round(val2/200.0, 2);
            //    SetNotifyMessage("取料位2:" + StatusManger.Instance.tgPnt[1].X.ToString() + "/" + StatusManger.Instance.tgPnt[1].Y.ToString());
            //}
            //else
            //{
            //    StatusManger.Instance.InvocModbus[1].Read2(1116, ref val1);//Y
            //    StatusManger.Instance.InvocModbus[1].Read2(1124, ref val2);//X
            //    StatusManger.Instance.tgPnt[2].Y =Math.Round(val1/200.0,2);
            //    StatusManger.Instance.tgPnt[2].X = Math.Round(val2/200.0, 2);
            //    SetNotifyMessage("取料位3:" + StatusManger.Instance.tgPnt[2].X.ToString() + "/" + StatusManger.Instance.tgPnt[2].Y.ToString());

            //    StatusManger.Instance.InvocModbus[1].Read2(1118, ref val1);//Y
            //    StatusManger.Instance.InvocModbus[1].Read2(1126, ref val2);//X
            //    StatusManger.Instance.tgPnt[3].Y = Math.Round(val1/200.0,2);
            //    StatusManger.Instance.tgPnt[3].X = Math.Round(val2 / 200.0, 2);
            //    SetNotifyMessage("取料位4:" + StatusManger.Instance.tgPnt[3].X.ToString() + "/" + StatusManger.Instance.tgPnt[3].Y.ToString());

            //}
        }
        /// <summary>
        /// ftp上传图片
        /// </summary>
        /// <param name="path_ECCInvoice">路径名称</param>
        /// <param name="imagename">图片名称</param>
        private void UploadECCInvoice_Intranet(string path_ECCInvoice, string imagename)
        {
            //string destinationFile = @"E:\test\DL180226H012.pdf";//要上传的文件
            string destinationFile = path_ECCInvoice;//要上传的文件
            DateTime dt1 = DateTime.Now;

            bool status = false;
            //连接  
            //string serverFolder = @"ftp://192.168.90.80/K8X/"+ dt1.ToString("yyyyMMdd")+"/";
            //string PWD = "123";//kingdee1!
            //string nm = "zl";//kingdee1!
            string serverFolder = @"ftp://" + IniStatus.MesUpLoadPath + dt1.ToString("yyyyMMdd") + "/";
            string PWD = IniStatus.UpLoadPWD;//kingdee1!
            string nm = IniStatus.UpLoadName;//kingdee1!


            Util.writelogsss("开始上传图片----" + nm + "------" + PWD);

            try
            {
                if (serverFolder != thePicPath)
                {
                    thePicPath = serverFolder;
                    FtpWebRequest frq = (FtpWebRequest)(FtpWebRequest.Create(serverFolder));
                    NetworkCredential fcr = new NetworkCredential(nm, PWD);
                    FtpWebResponse frp = default(FtpWebResponse);
                    frq.Credentials = fcr; //认证信息
                    frq.Method = WebRequestMethods.Ftp.MakeDirectory;
                    frp = (FtpWebResponse)(frq.GetResponse()); //发送、操作、并返回
                    frp.Close();

                }

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(ex.Message);

            }

            Util.writelogsss("开始上传图片----" + serverFolder + imagename);

            try
            {
                (new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile(path_ECCInvoice, serverFolder + imagename, nm, PWD, true, 100);
                //(new Microsoft.VisualBasic.Devices.Computer()).Network.DownloadFile(path_ECCInvoice, serverFolder + imagename, nm, PWD, true, 100, true);


            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(ex.Message);

            }




            //status = connectState(serverFolder, "zl", PWD);
            //if (status)
            //{
            //    //Common.Util.Notify("连接图片服务器成功");
            //    SetNotifyMessage("连接图片服务器成功");


            //    byte[] b = ReadFile(destinationFile);
            //    if (writeFile(b, serverFolder + imagename))
            //    {
            //        //MessageBox.Show("成功");
            //        //Common.Util.Notify("上传图片成功");
            //        SetNotifyMessage("上传图片成功");

            //    }
            //    else
            //    {
            //        //MessageBox.Show("失败");
            //        //Common.Util.Notify("上传图片失败");
            //        SetNotifyMessage("上传图片失败");

            //    }



            //    ////共享文件夹的目录  
            //    //DirectoryInfo theFolder = new DirectoryInfo(serverFolder);
            //    //string filename = theFolder.ToString();
            //    ////执行方法   

            //    //TransportRemoteToServer(serverFolder + @"\", destinationFile, "test.pdf");    //实现将远程服务器文件写入到本地  

            //}
            //else
            //{
            //    //Common.Util.Notify("连接图片服务器失败！");
            //    SetNotifyMessage("连接图片服务器失败");

            //    //MessageBox.Show("连接图片服务器失败！");
            //}

        }
        /// <summary>
        /// 连接远程共享文件夹
        /// </summary>
        /// <param name="path">远程共享文件夹的路径</param>
        /// <param name="userName">用户名</param>
        /// <param name="passWord">密码</param>
        /// <returns></returns>
        public static bool connectState(string path, string userName, string passWord)
        {
            bool Flag = false;
            Process proc = new Process();
            try
            {
                proc.StartInfo.FileName = "cmd.exe";
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.RedirectStandardInput = true;
                proc.StartInfo.RedirectStandardOutput = true;
                proc.StartInfo.RedirectStandardError = true;
                proc.StartInfo.CreateNoWindow = true;
                proc.Start();
                string dosLine = "net use " + path + " " + passWord + " /user:" + userName;
                proc.StandardInput.WriteLine(dosLine);
                proc.StandardInput.WriteLine("exit");
                while (!proc.HasExited)
                {
                    proc.WaitForExit(1000);
                }
                string errormsg = proc.StandardError.ReadToEnd();
                proc.StandardError.Close();
                if (string.IsNullOrEmpty(errormsg))
                {
                    Flag = true;
                }
                else
                {
                    throw new Exception(errormsg);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                proc.Close();
                proc.Dispose();
            }
            return Flag;
        }
        /// <summary>
        /// 向远程文件夹保存本地内容，或者从远程文件夹下载文件到本地
        /// </summary>
        /// <param name="src">要保存的文件的路径，如果保存文件到共享文件夹，这个路径就是本地文件路径如：@"D:\1.avi"</param>
        /// <param name="dst">保存文件的路径，不含名称及扩展名</param>
        /// <param name="fileName">保存文件的名称以及扩展名</param>
        public static void Transport(string src, string dst, string fileName)
        {

            FileStream inFileStream = new FileStream(src, FileMode.Open);//打开文件
            if (!Directory.Exists(dst))//没有这个文件路径就创建这个文件路径
            {
                Directory.CreateDirectory(dst);
            }
            dst = dst + fileName;
            FileStream outFileStream = new FileStream(dst, FileMode.OpenOrCreate);//打开或创建这个文件路径及扩展名

            byte[] buf = new byte[inFileStream.Length];

            int byteCount;

            while ((byteCount = inFileStream.Read(buf, 0, buf.Length)) > 0)
            {

                outFileStream.Write(buf, 0, byteCount);//写入字节流

            }
            //输入端
            inFileStream.Flush();//清除字节流

            inFileStream.Close();//释放
            //输出端
            outFileStream.Flush();

            outFileStream.Close();

        }
        /// <summary>
        /// 共享上传图片
        /// </summary>
        /// <param name="path_ECCInvoice">要上传的文件</param>
        /// <param name="imagename">图像名</param>
        private void UploadECCInvoice_IntranetShared(string path_ECCInvoice, string imagename)
        {
        
            DateTime dt1 = DateTime.Now;
            string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
        

            //bool status = false;
            //连接共享文件夹
            //status = connectState(@"\\10.200.8.73\share", "administrator", "11111111");

            //status = connectState(IniStatus.MesUpLoadPath, IniStatus.UpLoadName, IniStatus.UpLoadPWD);
            //if (status)
            //{
            //共享文件夹的目录
            //DirectoryInfo theFolder = new DirectoryInfo(@"\\10.200.8.73\share");
            try
            {
                DirectoryInfo theFolder = new DirectoryInfo(IniStatus.MesUpLoadPath);

                //相对共享文件夹的路径
                //string fielpath = @"\123\456\";
                string fielpath = "\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\";

                //获取保存文件的路径
                string filename = theFolder.ToString() + fielpath;
                //string serverFolder = @"ftp://" + IniStatus.MesUpLoadPath + dt1.ToString("yyyyMMdd") + "/";

                //执行方法
                //Transport(path_ECCInvoice, filename, "1.jpg");
                Transport(path_ECCInvoice, filename, imagename);
            }
            catch (Exception ex)
            {

                SetNotifyMessage("图片保存共享服务器失败" + ex.ToString());
                outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":图片保存共享服务器失败,请检查路径", Color.Black);
                Util.writelogsss("图片保存共享服务器失败,请检查路径");
            }
              


        }
        private void UploadECCInvoice_Intranetmd(string path_ECCInvoice, string imagename)
        {
            //string destinationFile = @"E:\test\DL180226H012.pdf";//要上传的文件
            string destinationFile = path_ECCInvoice;//要上传的文件
            DateTime dt1 = DateTime.Now;

            bool status = false;
            //连接  
            //string serverFolder = @"ftp://192.168.90.80/K8X/"+ dt1.ToString("yyyyMMdd")+"/";
            //string PWD = "123";//kingdee1!
            //string nm = "zl";//kingdee1!

            //int ttt = IniStatus.MesUpLoadPath.IndexOf("/");
            //string ttts = IniStatus.MesUpLoadPath.Substring(0, ttt);
            //string serverFolder = @"ftp://" + ttts + "/" + "模板" + "/" + "AOI3D" + "/";
            string serverFolder = @"ftp://" + IniStatus.UpLoadModel;

            string PWD = IniStatus.UpLoadPWD;//kingdee1!
            string nm = IniStatus.UpLoadName;//kingdee1!


            Util.writelogsss("开始上传模板----" + nm + "------" + PWD);

            try
            {
                if (serverFolder != thePicPath)
                {
                    thePicPath = serverFolder;
                    FtpWebRequest frq = (FtpWebRequest)(FtpWebRequest.Create(serverFolder));
                    NetworkCredential fcr = new NetworkCredential(nm, PWD);
                    FtpWebResponse frp = default(FtpWebResponse);
                    frq.Credentials = fcr; //认证信息
                    frq.Method = WebRequestMethods.Ftp.MakeDirectory;
                    frp = (FtpWebResponse)(frq.GetResponse()); //发送、操作、并返回
                    frp.Close();

                }

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(ex.Message);

            }

            Util.writelogsss("开始上传模板----" + serverFolder + imagename);

            try
            {
                (new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile(path_ECCInvoice, serverFolder + imagename, nm, PWD, true, 100);
                //(new Microsoft.VisualBasic.Devices.Computer()).Network.DownloadFile(path_ECCInvoice, serverFolder + imagename, nm, PWD, true, 100, true);


            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(ex.Message);

            }




            //status = connectState(serverFolder, "zl", PWD);
            //if (status)
            //{
            //    //Common.Util.Notify("连接图片服务器成功");
            //    SetNotifyMessage("连接图片服务器成功");


            //    byte[] b = ReadFile(destinationFile);
            //    if (writeFile(b, serverFolder + imagename))
            //    {
            //        //MessageBox.Show("成功");
            //        //Common.Util.Notify("上传图片成功");
            //        SetNotifyMessage("上传图片成功");

            //    }
            //    else
            //    {
            //        //MessageBox.Show("失败");
            //        //Common.Util.Notify("上传图片失败");
            //        SetNotifyMessage("上传图片失败");

            //    }



            //    ////共享文件夹的目录  
            //    //DirectoryInfo theFolder = new DirectoryInfo(serverFolder);
            //    //string filename = theFolder.ToString();
            //    ////执行方法   

            //    //TransportRemoteToServer(serverFolder + @"\", destinationFile, "test.pdf");    //实现将远程服务器文件写入到本地  

            //}
            //else
            //{
            //    //Common.Util.Notify("连接图片服务器失败！");
            //    SetNotifyMessage("连接图片服务器失败");

            //    //MessageBox.Show("连接图片服务器失败！");
            //}

        }


        private void DownloadECCInvoice_Intranetmd(string path_ECCInvoice, string imagename)
        {
            //string destinationFile = @"E:\test\DL180226H012.pdf";//要上传的文件
            string destinationFile = path_ECCInvoice;//要上传的文件
            DateTime dt1 = DateTime.Now;

            bool status = false;
            //连接  
            //string serverFolder = @"ftp://192.168.90.80/K8X/"+ dt1.ToString("yyyyMMdd")+"/";
            //string PWD = "123";//kingdee1!
            //string nm = "zl";//kingdee1!

            //int ttt = IniStatus.MesUpLoadPath.IndexOf("/");
            //string ttts = IniStatus.MesUpLoadPath.Substring(0, ttt);
            //string serverFolder = @"ftp://" + ttts + "/" + "模板" + "/" + "AOI3D" + "/";
            string serverFolder = @"ftp://" + IniStatus.UpLoadModel;

            string PWD = IniStatus.UpLoadPWD;//kingdee1!
            string nm = IniStatus.UpLoadName;//kingdee1!


            Util.writelogsss("开始上传模板----" + nm + "------" + PWD);

            try
            {
                if (serverFolder != thePicPath)
                {
                    thePicPath = serverFolder;
                    FtpWebRequest frq = (FtpWebRequest)(FtpWebRequest.Create(serverFolder));
                    NetworkCredential fcr = new NetworkCredential(nm, PWD);
                    FtpWebResponse frp = default(FtpWebResponse);
                    frq.Credentials = fcr; //认证信息
                    frq.Method = WebRequestMethods.Ftp.MakeDirectory;
                    frp = (FtpWebResponse)(frq.GetResponse()); //发送、操作、并返回
                    frp.Close();

                }

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(ex.Message);

            }

            Util.writelogsss("开始上传模板----" + serverFolder + imagename);

            try
            {
                //(new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile(path_ECCInvoice, serverFolder + imagename, nm, PWD, true, 100);
                (new Microsoft.VisualBasic.Devices.Computer()).Network.DownloadFile(serverFolder + imagename, path_ECCInvoice, nm, PWD, true, 100, true);


            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(ex.Message);

            }


        }


        //private void ZipCompression()
        //{
        //    const string zipFilePath = @"..\..\Sample.zip";
        //    //先看ZipArchive的使用。
        //    //////创建一个空的压缩文件，使用 ZipArchiveMode.Create 创建参数。
        //    // 创建 Zip 文件
        //    using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Create))
        //    using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Create))
        //    {

        //    }
        //    //使用 WinRaR 打开压缩文件，可以看到里面没有文件。

        //    //通常，在创建的同时，我们就会加入一些文件，下面的例子中，我们将当前的执行程序文件本身加到压缩文件中。
        //    // 创建并添加被压缩文件
        //    using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Create))
        //    using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Create))
        //    {
        //        System.Reflection.Assembly assemble = System.Reflection.Assembly.GetExecutingAssembly();
        //        string path = assemble.Location;
        //        string filename = System.IO.Path.GetFileName(path);

        //        ZipArchiveEntry readMeEntry = archive.CreateEntry(filename);
        //        using (System.IO.Stream stream = readMeEntry.Open())
        //        {
        //            byte[] bytes = System.IO.File.ReadAllBytes(path);
        //            stream.Write(bytes, 0, bytes.Length);
        //        }
        //    }
        //    //现在，打开压缩文件，可以看到文件已经被压缩进来了。
        //    //当然，也可以通过程序检查压缩文件的内容了。使用 Read 方式就可以了。
        //    // 列出压缩压缩文件
        //    using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Open))
        //    using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Read))
        //    {

        //        foreach (var zipArchiveEntry in archive.Entries)
        //            Console.WriteLine(
        //                "FullName of the Zip Archive Entry: {0}", zipArchiveEntry.FullName
        //            );
        //    }

        //    //当然可以从压缩文件中提取被压缩的内容了。
        //    // 读取其中一个文件的内容
        //    using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Open))
        //    using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Read))
        //    {
        //        // 解压某个文件
        //        ZipArchiveEntry entry = archive.GetEntry("ZipArchiveSample.exe");
        //        Console.WriteLine(entry.Name);
        //        using (System.IO.Stream stream = entry.Open())
        //        {
        //            System.IO.Stream output = new FileStream("http://www.cnblogs.com/ZipArchiveSample.exe", FileMode.Create);
        //            int b = -1;
        //            while ((b = stream.ReadByte()) != -1)
        //            {
        //                output.WriteByte((byte)b);
        //            }
        //            output.Close();
        //        }

        //    }

        //    //在压缩文件已经创建之后，还可以打开它，继续添加文件，这就称为更新了，使用 Update 模式。
        //    // 向现有的压缩文件中添加文件
        //    using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Open))
        //    using (System.IO.Compression.ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Update))
        //    {
        //        // 这里添加当前正在执行的程序文件本身
        //        System.Reflection.Assembly assemble = System.Reflection.Assembly.GetExecutingAssembly();
        //        string path = assemble.Location;
        //        string filename = System.IO.Path.GetFileName(path);

        //        ZipArchiveEntry readMeEntry = archive.CreateEntry(filename);
        //        using (System.IO.Stream stream = readMeEntry.Open())
        //        {
        //            byte[] bytes = System.IO.File.ReadAllBytes(path);
        //            stream.Write(bytes, 0, bytes.Length);
        //        }

        //        foreach (var zipArchiveEntry in archive.Entries)
        //            Console.WriteLine(
        //                "FullName of the Zip Archive Entry: {0}", zipArchiveEntry.FullName
        //            );
        //    }
        //    //现在压缩文件中又增加了一个，这可以一个怪异的文件，同一个文件被在压缩文件中添加了两次！


        //    //除了上边的基本方法之外，还有一些简单的使用方法。这涉及到另外一个类：ZipFile。
        //    //////创建空压缩文件
        //    // 删除压缩文件
        //    System.IO.File.Delete(zipFilePath);

        //    // 使用 ZipFile 的静态方法创建压缩文件，要保证文件没有存在
        //    using (ZipArchive zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
        //    {
        //    }


        //    //直接添加一个文件的方法。直接使用 CreateEntryFromFile 就可以了

        //    System.IO.File.Delete(zipFilePath);

        //    // 使用 CreateEntryFromFile 方法添加文件
        //    // 使用 ZipFile 的静态方法创建压缩文件
        //    using (ZipArchive zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
        //    {
        //        System.Reflection.Assembly assemble = System.Reflection.Assembly.GetExecutingAssembly();
        //        string path = assemble.Location;
        //        string filename = System.IO.Path.GetFileName(path);

        //        zipArchive.CreateEntryFromFile(path, filename);
        //    }

        //    //将压缩文件解压到指定的目录中。
        //    // 解压文件
        //    ZipFile.ExtractToDirectory(zipFilePath, "../..");
        //    //还可以直接将一个目录中所有的文件都压缩到一个压缩文件中。
        //    // 压缩指定目录中所有文件
        //    System.IO.File.Delete(zipFilePath);
        //    ZipFile.CreateFromDirectory(".", zipFilePath);



        //}
        private void timerInit_Tick(object sender, EventArgs e)
        {
            timerInit.Enabled = false;
            if (cameraCount != 1)
            {
                ChangeSize(-1);
            }

            //btnInterlocking_Click(null, null);
            ////////////////////////////////////////////////////////////
            //#if !DEBUG
            if (null == plcFrm)
            {
                plcFrm = new FormPLC();
                //plcFrm.Dowload2PLC();
                plcFrm.ModbusTcpEvent += OnReceveModBusDataProc;    //拍照事件
                plcFrm.ModbusTcpEvent2 += OnReceveModBusDataProc2;  //读码事件


            }
            Task.Run(() =>
            {
                Common.FileAct.FileManger.DeleteFile("D:\\生产图片\\Image", IniStatus.Instance.SavaImageDay);//删除过期文件

            });
            //#endif

            //pictureUnit1.ShowScreenshots();
        }

        private void chkSetFramSystle_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSetFramSystle.Checked == true)
            {
                mainframe.SetFormBorderStyle(FormBorderStyle.Sizable);
                // mainframe.FormBorderStyle = FormBorderStyle.None;     //设置窗体为无边框样式
            }
            else
            {
                // mainframe.SetFormBorderStyle(FormBorderStyle.None);
                // mainframe.TopMost = true;
                mainframe.Bounds = Screen.GetBounds(mainframe);
                mainframe.FormBorderStyle = FormBorderStyle.None;
                mainframe.WindowState = FormWindowState.Maximized;    //最大化窗体 
            }
        }


        private void brnTestNgSigin_Click(object sender, EventArgs e)
        {

            Common.Util.Notify("brnTestNgSigin_Click");
            if (CameraManger.CameraDic.ContainsKey(currentSettingIndex))
            {
                CameraManger.CameraDic[currentSettingIndex].Output();
            }
            else
            {
                MessageBox.Show("相机未连接", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCurrentProjectPath_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxUserSetting_Enter(object sender, EventArgs e)
        {

        }

        private void chkInChecking_CheckedChanged(object sender, EventArgs e)
        {
            if (chkInChecking.Checked == false)
            {
                return;
            }
            if (StatusManger.Instance.IsChecker == false)
            {
                chkInChecking.Checked = false;
                MessageBox.Show("点检模式下才能勾选", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SetNotifyMessage("开始点检");
            }
        }

        private void btnSetTrainingImage_Click(object sender, EventArgs e)
        {

            if (CurrentImgArrary[currentSettingIndex - 1] == null ||
                CurrentImgArrary[currentSettingIndex - 1].IsInitialized() == false)
            {
                MessageBox.Show("当前相机无图像数据", "提示",
           MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<string> listSelect = CameraShowUnitDic[currentSettingIndex].dgvToos_GetSelect();
            if (listSelect.Count < 1)
            {
                MessageBox.Show("当前未选中任何工具", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            HImage imgTrain = CurrentImgArrary[currentSettingIndex - 1].CopyImage();

            foreach (var item in ToolsFactory.ToolsDic[currentSettingIndex])
            {
                for (int i = 0; i < listSelect.Count; i++)
                {
                    if (item.Name == listSelect[i])
                    {
                        if (DialogResult.OK == MessageBox.Show("是否注册图像到" + item.Name, "提示", MessageBoxButtons.OKCancel))
                        {
                            item.SetTrainingImage(imgTrain);
                        }
                    }
                }
            }
        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        #region  Add  CtrlCard code by willion 2018 0707
        public void button_reset_Click(object sender, EventArgs e)
        {
            if (null != cardItem)
            {
                cardItem.Go_Home();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }


        private void button_One_Click(Command cmd)
        {
            if (null == cameraSelect)
            {
                MessageBox.Show("相机未连接");
                return;
            }
            if (cameraSelect.IsLink == true)
            {
                if (cameraSelect.IsContinuousShot)
                {
                    btnContinuousShot.Text = "连续采集";
                    cameraSelect.ContinuousShotStop();
                }

                //List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(cameraSelect.CameraIndex);
                //if ((tgUseToolsMode.左右分开 == ToolsFactory.UseToolsMode) && mainframe.使用工位2ToolStripMenuItem.Checked)
                //{
                //    listCameraPram = ToolsFactory.GetCameraPramsList2(cameraSelect.CameraIndex);
                //}
                //if (listCameraPram.Count >= 8)
                //{
                //    cameraSelect.ShuterCur = listCameraPram[cmd - Command.膜上料位1].Shutter;
                //    cameraSelect.GainCur = listCameraPram[cmd - Command.膜上料位1].Gain;
                //    bIsTestMode = true;
                //    //checkbox_mapimage.Checked = true;

                //    cameraSelect.OneShot(cmd);
                //}
            }
        }

        private void chkTestContinuousShot_CheckedChanged(object sender, EventArgs e)
        {

        }



        private void button_glass1_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    qx.WriteTuple("D:\\qx.tup");
            //    qy.WriteTuple("D:\\qy.tup");
            //    int len = qx.TupleLength();
            //    int len2 = qx.Length;
            //    do
            //    {
            //        qx=qx.TupleRemove(0);
            //       qy= qy.TupleRemove(0);


            //    } while (0 <qx.Length);
            //}

            //catch(HalconException  e1)
            //{
            //    string ss = e1.GetErrorMessage();
            //}
            // return;

            button_One_Click(Command.玻璃1);
        }



        private void button_glass2_Click(object sender, EventArgs e)
        {
            button_One_Click(Command.玻璃2);

        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            //button_One_Click(Command.膜上料位1);

        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            //button_One_Click(Command.膜上料位2);

        }

        private void button_glass3_Click(object sender, EventArgs e)
        {
            button_One_Click(Command.玻璃3);

        }

        private void button_glass4_Click(object sender, EventArgs e)
        {
            button_One_Click(Command.玻璃4);

        }


        private void button_mo1_Click(object sender, EventArgs e)
        {
            button_One_Click(Command.膜1);
        }

        private void button_mo2_Click(object sender, EventArgs e)
        {
            button_One_Click(Command.膜2);
        }

        private void button_mo3_Click(object sender, EventArgs e)
        {
            //modbusTcp.Write(-187, 188, -189,JobStation.右工位);
            //return;
            button_One_Click(Command.膜3);

        }
        private void button_mo4_Click(object sender, EventArgs e)
        {
            //modbusTcp.Write(-187, 928,4);
            //modbusTcp.Write(-187, 938, 4);
            //HTuple tup = 1.28;
            //tup.WriteTuple("D:\\aa.tup");
            //return;
            button_One_Click(Command.膜4);
        }

        public void button_run_Click(object sender, EventArgs e)
        {
            //cardItem.Run();
            btnRun_Click(sender, e);
        }




        private void brnTestNgSigin_Click_1(object sender, EventArgs e)
        {

        }

        public void button2_Click(object sender, EventArgs e)
        {
            StatusManger status = StatusManger.Instance;

            status.RuningStatus = RuningStatus.等待产品;

            cardItem.StopRun();
        }

        #endregion

        private void 清除日志ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridViewMessage.Rows.Clear();
        }

        Stopwatch watch = new Stopwatch();
        public void button_stop_Click(object sender, EventArgs e)
        {
            //bFitIsOk = false;
            //if(FitMode.FitSides== ToolsFactory.DevParam[(int)jobSta].fitmode )
            //{
            //    bMo1 = bMo2 = bGlass1 = bGlass2 = false;
            //    bThetaIsOk2 = false;
            //}
            //if(ToolsFactory.GtPos)
            //modbusTcp.EnableReceiveDataEvent(false);
            //watch.Start();

            //CameraManger.CameraDic[1].OneShot(Command.Test);
            //cardItem.StopRun();
        }


        //int lspd = 100000;
        //int hspd = 2000000;

        private void button1_Click_2(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        public void ShowCalibForm()
        {
            if (null == CurrentImgArrary[currentSettingIndex - 1])
            {
                MessageBox.Show("请先得到一张标定图像");
                return;
            }
            if (!CurrentImgArrary[currentSettingIndex - 1].IsInitialized())
            {
                MessageBox.Show("请先得到一张标定图像");
                return;
            }
            HImage imgTrain = CurrentImgArrary[currentSettingIndex - 1].CopyImage();

            frmCalib = FormCalibration.Instrance(imgTrain);
            frmCalib.Show();
        }

        public void StopCameraContinuousShot()
        {
            foreach (var item in CameraManger.CameraDic.Values)
            {
                if (item.IsLink == false)
                {
                    MessageBox.Show(string.Format("相机{0}未连接", item.CameraIndex));
                    return;
                }
                if (item.IsContinuousShot)
                {
                    item.ContinuousShotStop();
                    btnContinuousShot.Text = "连续采集";

                }
            }
        }

        [DllImport("user32.dll", EntryPoint = "SendMessageA")]
        private static extern int SendMessage(IntPtr hwnd, int wMsg, int wParam, StringBuilder lParam);
        [DllImport("user32 ")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        private void TEST(object sender, EventArgs e)
        {
            //int EM_LINEINDEX = 0xBB;
            //int EM_LINEFROMCHAR = 0xC9;
            //int EM_GETSEL = 0xB0;
            //int EM_GETLINE = 0xC4;
            ////通过API完成很简单的
            ////通过向文本框传递EM_LINEFROMCHAR消息可以得到光标所在的行数
            //int Row = (int)SendMessage(textBox1.Handle, EM_LINEFROMCHAR, -1, 0);
            //////通过向文本框传递EM_GETSEL消息可以得到编辑控件中一段选定内容的起点与终点字符的个数
            ////int s = (int)SendMessage(textBox1.Handle, EM_GETSEL, 0, 0);
            //////通过向文本框传递EM_GETSEL消息可以得到每一行的第一个字符在全文中的字符序号
            ////int li = (int)SendMessage(textBox1.Handle, EM_LINEINDEX, -1, 0);
            ////int Col = (s & 0xffff) - li + 1;
            //StringBuilder currentLine = new StringBuilder(256);
            //SendMessage(textBox1.Handle, EM_GETLINE, Row, currentLine);

            //MessageBox.Show(currentLine.ToString());

            //Process p = Process.Start(@"notepad.exe");
            //p.WaitForInputIdle(1000);
        }
        private void button_reset_data_Click(object sender, EventArgs e)
        {

            //try
            //{
            //    IniStatus.hqmes = new hq_mes();
            //    IniStatus.hqmes.init();
            //    Thread.Sleep(500);
            //    IniStatus.hqmes.guozhan1();

            //}
            //catch (Exception ex)
            //{
            //    SetNotifyMessage("SendKeys" + ex.Message);
            //}



            //if (CameraManger.CameraDic.Count > 0)
            //{
            //    SetNotifyMessage("CameraManger.CameraDic.Count:" + CameraManger.CameraDic.Count.ToString());

            //    for (int i = 0; i < CameraManger.CameraDic.Count; i++)
            //    {
            //        Util.writelogsss("bCCDIsUSE[i]-" + i.ToString() + ":" + bCCDIsUSE[i].ToString());
            //        SetNotifyMessage("bCCDIsUSE[i]-" + i.ToString() + ":" + bCCDIsUSE[i].ToString());

            //        if (bCCDIsUSE[i])
            //        {
            //            // bCCDIsUsed[i] = false;
            //            //SetNotifyMessage("bCCDIsUsed:" + i.ToString());

            //            //if (0 == cmd)
            //            {
            //                //  g_bFinalIsOk = g_bIsOk[i] = true;
            //                // g_bIsOk[i] = true;
            //                bShowResult = false;
            //                SetNotifyMessage("ToolsDic:" + i.ToString());

            //                //foreach (var item in ToolsFactory.ToolsDic[i + 1])
            //                //{
            //                //    item.IsRuned = false;
            //                //}
            //            }
            //            //SetNotifyMessage("cmd:" + cmd.ToString() + "Shutter:" + CameraManger.CameraDic[i + 1].ShuterCur.ToString());
            //            //if (item.ShotNo == 1)
            //            {
            //                g_bIsOk[i] = true;
            //                //  bCCDIsUsed[i] = true;
            //                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

            //                //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[(int)(cmd)].Shutter;
            //                //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[(int)(cmd - 1)].Gain;
            //                SetNotifyMessage("CameraManger.CameraDic.Count:" + CameraManger.CameraDic.Count.ToString());

            //                //SetNotifyMessage("cmd:" + cmd.ToString() + "Shutter:" + i.ToString());
            //                //触发拍照
            //                CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1);


            //                //break;
            //            }


            //            Thread.Sleep(200);
            //        }


            //    }
            //}


            //int aaa = 12;
            //string ddd = aaa.ToString("f4");
            ////string eee = aaa.ToString("f4");

            //string bbb = "0000";
            ////string ccc = aaa ^ bbb;
            //SetNotifyMessage("ddd:" + ddd);
            //string ccc = aaa.ToString("d4");

            //SetNotifyMessage("ccc:" + ccc);
            ////SetNotifyMessage("ccc:" + ccc);
            //SetNotifyMessage("ccc:" + ccc);

            //string eee = aaa.ToString("X2");

            //SetNotifyMessage("eee:" + eee);


            //SoundPlayer soundp = new SoundPlayer("pass.wav");
            //soundp.Play();
            //if (CameraManger.CameraDic.Count > 0)
            //{
            //    SetNotifyMessage("CameraManger.CameraDic.Count:" + CameraManger.CameraDic.Count.ToString());

            //    for (int i = 0; i < CameraManger.CameraDic.Count; i++)
            //    {
            //        bCCDIsUsed[i] = false;
            //        //SetNotifyMessage("bCCDIsUsed:" + i.ToString());

            //        //if (0 == cmd)
            //        {
            //            g_bFinalIsOk = g_bIsOk[i] = true;
            //            bShowResult = false;
            //            SetNotifyMessage("ToolsDic:" + i.ToString());

            //            //foreach (var item in ToolsFactory.ToolsDic[i + 1])
            //            //{
            //            //    item.IsRuned = false;
            //            //}
            //        }
            //        //SetNotifyMessage("cmd:" + cmd.ToString() + "Shutter:" + CameraManger.CameraDic[i + 1].ShuterCur.ToString());
            //        //if (item.ShotNo == 1)
            //        {
            //            g_bIsOk[i] = true;
            //            bCCDIsUsed[i] = true;
            //            List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

            //            //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[(int)(cmd )].Shutter;
            //            //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[(int)(cmd - 1)].Gain;
            //            SetNotifyMessage("CameraManger.CameraDic.Count:" + CameraManger.CameraDic.Count.ToString());

            //            SetNotifyMessage("cmd:" + 1.ToString() + "Shutter:" + i.ToString());
            //            CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1);


            //            //break;
            //        }
            //        //foreach (var item in ToolsFactory.ToolsDic[i + 1])
            //        //{

            //        //}

            //        Thread.Sleep(100);
            //    }
            //}
            //else SetNotifyMessage("无可用的相机", true);


            //mes_SN = "000aaadd";
            //timer1.Enabled = true;
            //return;
            //plcFrm.sendSingle(2);


            if (DialogResult.Yes == MessageBox.Show("是否确定清零?", "提示", MessageBoxButtons.YesNo))
            {
                ng_count = ok_count = 0;
                DgvResultShow();
            }
        }

        private void timer_Send_Keys_Click(object sender, EventArgs e)
        {

            try
            {
                timer_Send_Keys.Enabled = false;
                for (int i = 1; i <= dicMesSN.Count; i++)
                {
                    string s = dicMesSN[i];
                    SendKeys.SendWait("(" + s + ")");
                    Thread.Sleep(10);
                    SendKeys.SendWait("{ENTER}");
                    Thread.Sleep(80);
                }

                dicMesSN.Clear();
            }
            catch (Exception ex)
            {
                SetNotifyMessage("SendKeys" + ex.Message);
            }

            //Thread.SetApartmentState(ApartmentState.STA);
            //Thread dd = new Thread(Show9PCalibForm);
            //dd.SetApartmentState()
        }

        public void Show9PCalibForm()
        {
            StopCameraContinuousShot();

            frm9PCalib = Form9pCalib.Instrance(null);
            if (null != frm9PCalib)
            {
                frm9PCalib.Show();
            }
        }

        //MES6042
        private void MES6043()
        {
            testresult _testresult = new testresult();
            _testresult.psn = "29316G4341001106";//PcbSN，到手机内部读取  获取根据接口转换得到PCBSN
            _testresult.workordernumber = "100000236815";//工单
            _testresult.testStationId = "120";//站点ID号码   
            _testresult.testStationName = "LASERPRINT1";//站点名称
            _testresult.linename = "P0110";//线体，由MES_BA_WI6027返回的结果
            _testresult.hostname = "admin-PC-0930";//电脑主机名
            _testresult.testTime = "2019-02-20 22:56:21.080";//当前时间
            _testresult.testModel = "S87567GB002_BLK1";//机型，由MES_BA_WI6028返回，返回字段为baj_c03
            _testresult.testWorkID = "";//员工工号,自动化设备如没有此工号，可以为空（界面中需要增加文本框，员工手动输入）
            _testresult.Fixture = "";//预留字段，后续填充设备名字，暂时为空
            _testresult.FixtureSN = "";//预留字段，后续填充设备名字，暂时为空
            _testresult.Powersupply = "";//预留字段，后续填充设备名字，暂时为空
            _testresult.PowersupplySN = "";//预留字段，后续填充设备名字，暂时为空
            _testresult.Instrument = "";//预留字段，后续填充设备名字，暂时为空
            _testresult.InstrumentSN = "";//预留字段，后续填充设备名字，暂时为空
            _testresult.Operator = "";//预留字段，后续填充设备名字，暂时为空
            _testresult.testVersion = "LASERPRINT1_V5.0.0.1";//版本名称 要填

            List<itemresult> _itemresult = new List<itemresult>();
            List<specialitem> _specialitem = new List<specialitem>();

            snresult _snresult = new snresult();
            _snresult.BtMac = "";
            _snresult.ChipId = "";
            _snresult.CustSN = "";
            _snresult.FpSN = "";
            _snresult.Imei_1 = "";
            _snresult.Imei_2 = "";
            _snresult.Imei_3 = "";
            _snresult.Imei_4 = "";
            _snresult.LanMac = "";
            _snresult.MEID = "";
            _snresult.NetCode = "";
            _snresult.psn = "";
            _snresult.WifiMac = "";
            _snresult.Wifi2Mac = "";

            content _content = new content();
            _content.snresult = _snresult;
            _content.itemresult = _itemresult;
            _content.testresult = _testresult;
            _content.specialitem = _specialitem;


            WI6041 _WI6041 = new WI6041();
            _WI6041.content = _content;
            _WI6041.state = "pass";//最终这次测试总的结果
            _WI6041.errcode = "";
            _WI6041.errmessage = "";

            Model_6041 rm = new Model_6041();
            rm.user = "sys";
            rm.password = "sysuser";
            rm.method = "MES_BA_WI6041";
            rm.servername = "HUAWEI";
            rm.methodparameter = _WI6041;


            string strJson = JsonTool.ObjectToJson(rm);
            string decryptStr = EncryptionTool.AES256_Encrypt(strJson, "a7x3qsz12edc45tgfrbi67yhnmju89i9");


        }

        //判断一号相机结果

        private void CCD1Rgelust()
        {
            if (g_bIsOk[0] == false)            //如果这个采集图像为false
            {
                DateTime dt1 = DateTime.Now;    //当前时间
                string timeNow = dt1.ToString("HH_mm_ss_fff");  
                string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);        //项目名称
                try
                {
                    Util.writelogsss("开始保存扫描一ng图"); 

                    string NGsubImagePath = ""; 

                    string NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
 "/NgImage" + "/相机1" + "/";

                    NGImagePath += NGsubImagePath + IniStatus.codevalue + ".tif";     //路径加图片后缀
                    //SaveImage(NGImagePath + timeNow + ".tiff", the3DImageEvent.CameraIndex, 0);
                    //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
                    FileInfo fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    theimage1.WriteImage("tiff", 0, NGImagePath);



                    NGImagePath = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机1" + "\\";

                    NGImagePath += NGsubImagePath;
                    string imagename = IniStatus.codevalue + "-1" + ".jpg";
                    NGImagePath += imagename;

                    fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    Util.writelogsss("上传图片路径：" + NGImagePath);

                    theimageS1.WriteImage("jpeg", 0, NGImagePath);
                    Thread.Sleep(30);
                    Util.writelogsss("上传图片名称：" + imagename);

                    //UploadECCInvoice_Intranet(NGImagePath, imagename);
                    //(new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile();
                    //SaveImage(NGImagePath + timeNow + ".jpg", 1, 1);

                    //imgSave.WriteImage("jpeg", 0, files);

                }
                catch (Exception ex)
                {
                    Util.WriteLog(this.GetType(), ex);
                    SetNotifyMessage(string.Format("相机{0}异常图像保存异常", 1));
                }
            }
        }

        //判断二号相机结果
        private void CCD2Rgelust()
        {
            if (g_bIsOk[1] == false)
            {
                DateTime dt1 = DateTime.Now;
                string timeNow = dt1.ToString("HH_mm_ss_fff");
                string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                try
                {
                    Util.writelogsss("开始保存扫描二ng图");

                    string NGsubImagePath = "";

                    string NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
 "/NgImage" + "/相机2" + "/";

                    NGImagePath += NGsubImagePath + IniStatus.codevalue + ".tif";
                    //SaveImage(NGImagePath + timeNow + ".tiff", the3DImageEvent.CameraIndex, 0);
                    //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
                    FileInfo fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    theimage1.WriteImage("tiff", 0, NGImagePath);



                    NGImagePath = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机1" + "\\";

                    NGImagePath += NGsubImagePath;
                    string imagename = IniStatus.codevalue + "-1" + ".jpg";
                    NGImagePath += imagename;

                    fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    Util.writelogsss("上传图片路径：" + NGImagePath);

                    // theimageS1.WriteImage("jpeg", 0, NGImagePath);
                    Thread.Sleep(30);
                    //Util.writelogsss("上传图片名称：" + imagename);

                    //UploadECCInvoice_Intranet(NGImagePath, imagename);
                    //(new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile()
                    //SaveImage(NGImagePath + timeNow + ".jpg", 1, 1);

                    //imgSave.WriteImage("jpeg", 0, files);

                }
                catch (Exception ex)
                {
                    Util.WriteLog(this.GetType(), ex);
                    SetNotifyMessage(string.Format("相机{1}异常图像保存异常", 1));
                }
            }
        }

        //判断三号相机结果
        private void CCD3Rgelust()
        {
            if (g_bIsOk[2] == false)
            {
                DateTime dt1 = DateTime.Now;
                string timeNow = dt1.ToString("HH_mm_ss_fff");
                string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                try
                {
                    Util.writelogsss("开始保存扫描三ng图");

                    string NGsubImagePath = "";

                    string NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
 "/NgImage" + "/相机3" + "/";

                    NGImagePath += NGsubImagePath + IniStatus.codevalue + ".tif";
                    //SaveImage(NGImagePath + timeNow + ".tiff", the3DImageEvent.CameraIndex, 0);
                    //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
                    FileInfo fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    theimage1.WriteImage("tiff", 0, NGImagePath);



                    NGImagePath = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机3" + "\\";

                    NGImagePath += NGsubImagePath;
                    string imagename = IniStatus.codevalue + "-1" + ".jpg";
                    NGImagePath += imagename;

                    fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    Util.writelogsss("上传图片路径：" + NGImagePath);

                    //theimageS1.WriteImage("jpeg", 0, NGImagePath);
                    Thread.Sleep(30);
                    //Util.writelogsss("上传图片名称：" + imagename);

                    //UploadECCInvoice_Intranet(NGImagePath, imagename);
                    //(new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile()
                    //SaveImage(NGImagePath + timeNow + ".jpg", 1, 1);

                    //imgSave.WriteImage("jpeg", 0, files);

                }
                catch (Exception ex)
                {
                    Util.WriteLog(this.GetType(), ex);
                    SetNotifyMessage(string.Format("相机{2}异常图像保存异常", 1));
                }
            }
        }

        //private void btn_chaxun_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string bar = "";

        //        Util.writelogsss("查询工单 = ");
        //        //ListBox1.Items.Add("查询工单----");
        //        bar = IniStatus.codevalue;
        //        try
        //        {
        //            string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //                + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6025" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //                + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "type\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + ",\\" + "\u0022" + "value\\" + "\u0022"
        //                + ":\\" + "\u0022" + bar + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //            Util.writelogsss("str1 = " + str1);
        //            //ListBox1.Items.Add("str1 = " + str1);

        //            string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //            Util.writelogsss("str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
        //            //ListBox1.Items.Add("str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

        //            string str2 = WebReferences.WMI01(str11);
        //            Util.writelogsss("str2 = WebReferences.WMI01(str11)----" + str2);
        //            //ListBox1.Items.Add("str2 = WebReferences.WMI01(str11)----" + str2);



        //            JObject json = JObject.Parse(str2);
        //            JArray contentArray = (JArray)json["content"];
        //            ComboBox1.Items.Clear();
        //            ComboBox1.BeginUpdate();
        //            foreach (JObject item in contentArray)
        //            {
        //                string baj_c02Value = (string)item["baj_c02"];
        //                ComboBox1.Items.Add(baj_c02Value);
        //            }

        //            ComboBox1.EndUpdate();
        //        }
        //        catch (Exception ex)
        //        {

        //            Util.writelogsss("查询异常----" + ex.Message);
        //            //ListBox1.Items.Add("查询异常----" + ex.Message);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Util.writelogsss("查询异常----" + ex.Message);
        //        //ListBox1.Items.Add("查询异常----" + ex.Message);
        //    }
        //}
        /// <summary>
        /// 确认工单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click_3(object sender, EventArgs e)
        {
            if (ComboBox1.Text.Trim().Length > 6)
            {
                IniStatus.szFpWOName = ComboBox1.Text.Trim();
                GongdanNow.Text = ComboBox1.Text.Trim();

                string theppp = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                UserSetting.Instance.ProjectPath = UserSetting.Instance.ProjectPath.Replace(theppp, IniStatus.testModel.Trim());
                SetNotifyMessage("theppp：" + theppp);
                Util.writelogsss("ProjectPath：" + UserSetting.Instance.ProjectPath);
                LoadProject();
            }
            else
            {
                if (GongdanNow.Text.Trim().Length > 6)
                {
                    IniStatus.szFpWOName = GongdanNow.Text.Trim();


                    Util.writelogsss("ProjectPath：" + UserSetting.Instance.ProjectPath);
                    SetNotifyMessage("ProjectPath：" + UserSetting.Instance.ProjectPath);

                    string theppp = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                    SetNotifyMessage("theppp：" + theppp);
                    UserSetting.Instance.ProjectPath = UserSetting.Instance.ProjectPath.Replace(theppp, IniStatus.testModel.Trim());
                    Util.writelogsss("ProjectPath2：" + UserSetting.Instance.ProjectPath);

                    LoadProject();
                }
            }

        }
        #region 核对项勾选
        private void cbx_hedui_bendi_CheckedChanged(object sender, EventArgs e)
        {


            if (cbx_hedui_bendi.CheckState == CheckState.Checked)
            {
                IniStatus.bendiheiduichoose = "true";
                //Module1.writelog("选中本地核对");
                //Module1.WritePrivateProfileString("xy", "hedui_bendi", "true", Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "choose", "true");
                SetNotifyMessage("选中本地核对");
                Util.writelogsss("选中本地核对");

            }
            else
            {
                IniStatus.bendiheiduichoose = "false";

                //Module1.writelog("取消本地核对");
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "choose", "false");
                SetNotifyMessage("取消本地核对");
                Util.writelogsss("取消本地核对");
                //Module1.WritePrivateProfileString("xy", "hedui_bendi", "false", Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            //string iniPath = Environment.CurrentDirectory + "\\user.ini";

            //INIOperation.INIWriteValue(iniPath, "database", "FpWOName", IniStatus.szFpWOName);
        }

        private void Txt_Check_Compare_1_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.Int_Txt_Check_Compare_1 = (int)Txt_Check_Compare_1.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "Txt_Check_Compare_1", IniStatus.Int_Txt_Check_Compare_1.ToString());


                //Module1.WritePrivateProfileString("xy", "Txt_Check_Compare_1", System.Convert.ToString(Txt_Check_Compare_1.Value), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }

        private void Txt_Check_Compare_2_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.Int_Txt_Check_Compare_2 = (int)Txt_Check_Compare_2.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "Txt_Check_Compare_2", IniStatus.Int_Txt_Check_Compare_2.ToString());


                //Module1.WritePrivateProfileString("xy", "Txt_Check_Compare_1", System.Convert.ToString(Txt_Check_Compare_1.Value), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }

        private void Txt_Check_Compare_3_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.Int_Txt_Check_Compare_3 = (int)Txt_Check_Compare_3.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "Txt_Check_Compare_3", IniStatus.Int_Txt_Check_Compare_3.ToString());


                //Module1.WritePrivateProfileString("xy", "Txt_Check_Compare_1", System.Convert.ToString(Txt_Check_Compare_1.Value), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }

        private void Txt_Check_Compare_4_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.Int_Txt_Check_Compare_4 = (int)Txt_Check_Compare_4.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "Txt_Check_Compare_4", IniStatus.Int_Txt_Check_Compare_4.ToString());


                //Module1.WritePrivateProfileString("xy", "Txt_Check_Compare_1", System.Convert.ToString(Txt_Check_Compare_1.Value), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }

        private void Txt_Check_Compare_5_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.Int_Txt_Check_Compare_5 = (int)Txt_Check_Compare_5.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "Txt_Check_Compare_5", IniStatus.Int_Txt_Check_Compare_5.ToString());


                //Module1.WritePrivateProfileString("xy", "Txt_Check_Compare_1", System.Convert.ToString(Txt_Check_Compare_1.Value), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }

        private void Txt_Check_Compare_6_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.Int_Txt_Check_Compare_6 = (int)Txt_Check_Compare_6.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "Txt_Check_Compare_6", IniStatus.Int_Txt_Check_Compare_6.ToString());


                //Module1.WritePrivateProfileString("xy", "Txt_Check_Compare_1", System.Convert.ToString(Txt_Check_Compare_1.Value), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }

        private void Txt_Check_Base_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.Int_Txt_Check_Base = (int)Txt_Check_Base.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "Int_Txt_Check_Base", IniStatus.Int_Txt_Check_Base.ToString());

                //Module1.WritePrivateProfileString("xy", "Txt_Check_Base", System.Convert.ToString(Txt_Check_Base.Value), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }

        private void nud_len_hou_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                IniStatus.num_len_hou = (int)nud_len_hou.Value;
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "hedui_bendi", "nud_len_hou", IniStatus.num_len_hou.ToString());

                //Module1.WritePrivateProfileString("xy", "num_len_hou", System.Convert.ToString(Module1.num_len_hou), Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }
        }
        #endregion


        /// <summary>
        /// 上传模版
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            string files;
            if (openProjectFileDialog.ShowDialog() == DialogResult.OK)
            {
                files = openProjectFileDialog.FileName;
                Util.writelogsss(files);
                Util.writelogsss(Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".prj");

                UploadECCInvoice_Intranetmd(files, Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".prj");
                //UserSetting.Instance.ProjectPath = files;
                ////LoadProject();
                //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                //LoginSetting(true);

            }
        }
        /// <summary>
        /// 下载模版
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button7_Click(object sender, EventArgs e)
        {
            string files;

            openProjectFileDialog.FileName = IniStatus.testModel;

            if (openProjectFileDialog.ShowDialog() == DialogResult.OK)
            {
                files = openProjectFileDialog.FileName;
                Util.writelogsss(files);
                Util.writelogsss(IniStatus.testModel + ".prj");

                //DownloadECCInvoice_Intranetmd(files, IniStatus.prjName + "-" + IniStatus.themac + ".prj");
                DownloadECCInvoice_Intranetmd(files, IniStatus.testModel + ".prj");

                //UserSetting.Instance.ProjectPath = files;
                ////LoadProject();
                //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                //LoginSetting(true);

            }
        }
        /// <summary>
        /// 条码绑定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.CheckState == CheckState.Checked)
            {
                IniStatus.bangdingchoose = "true";

                //Module1.writelog("选中本地核对");
                //Module1.WritePrivateProfileString("xy", "hedui_bendi", "true", Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "bangding", "bangdingchoose", "true");
                SetNotifyMessage("选中条码绑定");
                Util.writelogsss("选中条码绑定");

            }
            else
            {
                IniStatus.bangdingchoose = "false";

                //Module1.writelog("取消本地核对");
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "bangding", "bangdingchoose", "false");
                SetNotifyMessage("取消条码绑定");
                Util.writelogsss("取消条码绑定");
                //Module1.WritePrivateProfileString("xy", "hedui_bendi", "false", Module1.strFilePath + "JobFiles\\" + curjobname.Text + "\\" + curjobname.Text + ".ini");
            }
        }
        /// <summary>
        /// 上传ftp
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbx_pic_ftp_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_pic_ftp.CheckState == CheckState.Checked)
            {
                IniStatus.ftpchoose = "true";
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "ftp", "ftpchoose", "true");
                SetNotifyMessage("选中图片上传ftp");
                Util.writelogsss("选中图片上传ftp");

            }
            else
            {
                IniStatus.ftpchoose = "false";

                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "ftp", "ftpchoose", "false");
                SetNotifyMessage("取消图片上传ftp");
                Util.writelogsss("取消图片上传ftp");
            }
        }
        /// <summary>
        /// 上传共享文件夹
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbx_pic_shared_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_pic_shared.CheckState == CheckState.Checked)
            {
                IniStatus.sharedchoose = "true";
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "shared", "sharedchoose", "true");
                SetNotifyMessage("选中图片上传共享");
                Util.writelogsss("选中图片上传共享");
            }
            else
            {
                IniStatus.sharedchoose = "false";
                INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\JobFiles" + "\\" + IniStatus.curjobname + ".ini", "shared", "sharedchoose", "false");
                SetNotifyMessage("取消图片上传共享");
                Util.writelogsss("取消图片上传共享");
            }
        }
        /// <summary>
        /// 过站勾选
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckBoxGuoZhan_CheckedChanged(object sender, EventArgs e)
        {
            INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\user.ini", "CheckBox", "GuoZhan", CheckBoxGuoZhan.Checked.ToNString());
        }
        #region 相机勾选中
        private void checkB_ccd1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd1.Checked)
            {
                bCCDIsUSE[0] = true;
            }
            else
            {
                bCCDIsUSE[0] = false;
            }

        }

        private void checkB_ccd2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd2.Checked)
            {
                bCCDIsUSE[1] = true;
            }
            else
            {
                bCCDIsUSE[1] = false;
            }
        }

        private void checkB_ccd3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd3.Checked)
            {
                bCCDIsUSE[2] = true;
            }
            else
            {
                bCCDIsUSE[2] = false;
            }
        }

        private void checkB_ccd4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd4.Checked)
            {
                bCCDIsUSE[3] = true;
            }
            else
            {
                bCCDIsUSE[3] = false;
            }
        }

        private void checkB_ccd5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd5.Checked)
            {
                bCCDIsUSE[4] = true;
            }
            else
            {
                bCCDIsUSE[4] = false;
            }
        }

        private void checkB_ccd6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd6.Checked)
            {
                bCCDIsUSE[5] = true;
            }
            else
            {
                bCCDIsUSE[5] = false;
            }
        }

        private void checkB_ccd7_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd7.Checked)
            {
                bCCDIsUSE[6] = true;
            }
            else
            {
                bCCDIsUSE[6] = false;
            }
        }

        private void checkB_ccd8_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB_ccd8.Checked)
            {
                bCCDIsUSE[7] = true;
            }
            else
            {
                bCCDIsUSE[7] = false;
            }
        }
        #endregion


        //判断四号相机结果
        private void CCD4Rgelust()
        {
            if (g_bIsOk[3] == false)
            {
                DateTime dt1 = DateTime.Now;
                string timeNow = dt1.ToString("HH_mm_ss_fff");
                string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                try
                {
                    Util.writelogsss("开始保存扫描三ng图");

                    string NGsubImagePath = "";

                    string NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
 "/NgImage" + "/相机4" + "/";

                    NGImagePath += NGsubImagePath + IniStatus.codevalue + ".tif";
                    //SaveImage(NGImagePath + timeNow + ".tiff", the3DImageEvent.CameraIndex, 0);
                    //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
                    FileInfo fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    theimage1.WriteImage("tiff", 0, NGImagePath);



                    NGImagePath = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机4" + "\\";

                    NGImagePath += NGsubImagePath;
                    string imagename = IniStatus.codevalue + "-1" + ".jpg";
                    NGImagePath += imagename;

                    fi = new FileInfo(NGImagePath);
                    if (!fi.Directory.Exists)
                    {
                        fi.Directory.Create();
                    }
                    Util.writelogsss("上传图片路径：" + NGImagePath);

                    theimageS1.WriteImage("jpeg", 0, NGImagePath);
                    Thread.Sleep(30);
                    //Util.writelogsss("上传图片名称：" + imagename);

                    //UploadECCInvoice_Intranet(NGImagePath, imagename);
                    //(new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile()
                    //SaveImage(NGImagePath + timeNow + ".jpg", 1, 1);

                    //imgSave.WriteImage("jpeg", 0, files);

                }
                catch (Exception ex)
                {
                    Util.WriteLog(this.GetType(), ex);
                    SetNotifyMessage(string.Format("相机{3}异常图像保存异常", 1));
                }
            }
        }
        #endregion
        #region 初始化MES
        /// <summary>
        /// 初始化mes
        /// </summary>
        //public void INI_MES()
        //{
        //    if (IniStatus.hqmes == null)
        //    {
        //        IniStatus.hqmes = new hq_mes();
        //    }
        //    string re = "";
        //    if (hq_mes.hMes == 0)
        //    {
        //        hq_mes.hMes = 0;
        //        try
        //        {
        //            IniStatus.hqmes.mes_num = 0;

        //            re = IniStatus.hqmes.init();
        //        }
        //        catch (Exception ex)
        //        {

        //            SetNotifyMessage(ex.ToString(), true);
        //        }
        //        try
        //        {
        //            if (re.Contains("ngngng_"))
        //            {
        //                SetNotifyMessage(re, true);
        //                Util.writelogsss("MES链接结果：" + re);

        //                //lbl_mes_state.Text = re;
        //                //lbl_mes_state.ForeColor = Color.Red;
        //            }
        //            else
        //            {
        //                if (re.Contains("ok_"))
        //                {
        //                    //lbl_mes_state.Text = "MES链接成功hMES=" + hq_mes.hMes;
        //                    //lbl_mes_state.ForeColor = Color.Green;
        //                }
        //                SetNotifyMessage(re, false);
        //                Util.writelogsss("MES链接结果：" + re);
        //            }
        //        }
        //        catch
        //        {
        //        }
        //    }
        //}
        ///// <summary>
        ///// 关闭mes
        ///// </summary>
        ///// <returns></returns>
        //public void UNINI_MES()
        //{
        //    if (IniStatus.hqmes == null)
        //    {
        //        IniStatus.hqmes = new hq_mes();
        //    }
        //    if (hq_mes.hMes != 0)
        //    {
        //        string re;
        //        try
        //        {
        //            IniStatus.hqmes.mes_num = 0;

        //            re = IniStatus.hqmes.uninit();

        //        }
        //        catch (Exception ex)
        //        {
        //            SetNotifyMessage(ex.ToString(), true);

        //        }
        //        try
        //        {
        //            string[] mes = new string[IniStatus.hqmes.mes_num - 1];
        //            for (int mm = 0; mm <= IniStatus.hqmes.mes_num - 1; mm++)
        //            {
        //                mes[mm] = IniStatus.hqmes.mes_run[mm];
        //            }

        //            for (int mm = 0; mm <= IniStatus.hqmes.mes_num - 1; mm++)
        //            {
        //                mes[mm] = IniStatus.hqmes.mes_run[mm];

        //                if (mes[mm].Contains("ngngng_"))
        //                {
        //                    SetNotifyMessage(mes[mm].ToString(), true);


        //                }
        //                else
        //                {
        //                    if (mes[mm].Contains("ok_"))
        //                    {
        //                        //lbl_mes_state.Text = "MES链接成功";
        //                        //lbl_mes_state.ForeColor = Color.Green;
        //                    }
        //                    SetNotifyMessage(mes[mm].ToString(), false);

        //                }

        //            }


        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //    }
        //}
        #endregion
        #region mes过站
        #region LOGO过站第一版被注释
        /// <summary>
        /// LOGO过站
        /// </summary>
        /// <param name="barcode"></param>
        //public int[] hd_count = new  int [10];
        //public void SendLogo(string barcode)
        //{



        //    try
        //    {
        //        string fields = "";
        //        //barcode = DataGridView_ma.Rows[IniStatus.SC_count - 1].Cells[2].Value.ToString();

        //        var SN = barcode;

        //        var re = "";
        //        IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);
        //        var keypartlistnum = 0;
        //        if (IniStatus.Int_Txt_Check_Compare_1 > 0)
        //        {
        //            hd_count[1] = IniStatus.Int_Txt_Check_Compare_1;
        //            keypartlistnum += 1;
        //        }
        //        if (IniStatus.Int_Txt_Check_Compare_2 > 0)
        //        {
        //            hd_count[2] = IniStatus.Int_Txt_Check_Compare_2;
        //            keypartlistnum += 1;
        //        }
        //        if (IniStatus.Int_Txt_Check_Compare_3 > 0)
        //        {
        //            hd_count[3] = IniStatus.Int_Txt_Check_Compare_3;
        //            keypartlistnum += 1;
        //        }
        //        if (IniStatus.Int_Txt_Check_Compare_4 > 0)
        //        {
        //            hd_count[4] = IniStatus.Int_Txt_Check_Compare_4;
        //            keypartlistnum += 1;
        //        }
        //        if (IniStatus.Int_Txt_Check_Compare_5 > 0)
        //        {
        //            hd_count[5] = IniStatus.Int_Txt_Check_Compare_5;
        //            keypartlistnum += 1;
        //        }
        //        if (IniStatus.Int_Txt_Check_Compare_6 > 0)
        //        {
        //            hd_count[6] = IniStatus.Int_Txt_Check_Compare_6;
        //            keypartlistnum += 1;
        //        }

        //        List<string> a_hd = new List<string>();

        //        for (int i = 1; i <= keypartlistnum; i++)
        //        {
        //            try
        //            {
        //                //IniStatus.Instance.send_barcode[i] = DataGridView_ma.Rows[hd_count[i] - 1].Cells[2].Value.ToString();
        //                //SetNotifyMessage("= 比对-" + i + ":" + IniStatus.Instance.send_barcode[i]);
        //                //Util.writelogsss("= 比对-" + i + ":" + IniStatus.Instance.send_barcode[i]);
        //                //a_hd.Add(IniStatus.Instance.send_barcode[i]);
        //            }
        //            catch (Exception ex)
        //            {
        //                SetNotifyMessage("过站失败=比对-" + i + "-" + ex.Message);
        //                Util.writelogsss("过站失败=比对-" + i + "-" + ex.Message);
        //                //FOUND_NG_ALL = true;
        //            }

        //        }



        //        try
        //        {
        //            IniStatus.hqmes.mes_num = 0;
        //            re = IniStatus.hqmes.guozhan_CheckIMEI(SN, IniStatus.ActionName_logo, IniStatus.toolName, a_hd, "", FOUND_NG_ALL, IniStatus.pc_name);
        //        }
        //        catch (Exception ex)
        //        {
        //            SetNotifyMessage("guozhan_CheckIMEI=异常-" + ex.Message);
        //            Util.writelogsss("guozhan_CheckIMEI=异常-" + ex.Message);

        //        }

        //        try
        //        {
        //            string[] mes = new string[IniStatus.hqmes.mes_num - 1];
        //            for (int i = 0; i <= IniStatus.hqmes.mes_num - 1; i++)
        //            {
        //                mes[i] = IniStatus.hqmes.mes_run[i];



        //                if (mes[i].Contains("ngngng_"))
        //                {
        //                    SetNotifyMessage("=" + mes[i], true);
        //                    Util.writelogsss("=" + mes[i]);
        //                }
        //                else
        //                {
        //                    SetNotifyMessage("=" + mes[i], false);
        //                    Util.writelogsss("=" + mes[i]);
        //                }

        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //        SetNotifyMessage(re, false);



        //        if (re.Contains("过站成功"))
        //        {
        //            if (re.Contains("NG写入成功"))
        //            {
        //                INIOperation.INIWriteValue(Environment.CurrentDirectory + "D:\\NG上传记录" + DateTime.Now.ToString("yyyyMMdd") + ".ini", SN, SN, "NG");
        //                INIOperation.INIWriteValue(Environment.CurrentDirectory + "D:\\NG上传记录" + DateTime.Now.ToString("yyyyMMdd") + ".ini", SN, "time", DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss:fff"));

        //                Util.writelogsss("NG上传成功-记录状态和时间：" + "D:\\NG上传记录" + DateTime.Now.ToString("yyyyMMdd") + ".ini");



        //                SetNotifyMessage("FAIL = NG写入成功 -", true);

        //                // FOUND_NG_mes = true;
        //                //FOUND_NG_ALL = true;
        //            }
        //            else
        //            {
        //                SetNotifyMessage("过站成功", false);
        //                Util.writelogsss("过站成功");
        //            }


        //        }
        //        else//重复过站
        //        {
        //            if (re.Contains("重复"))
        //            {
        //                //if (xy_chongfu_ok == "true")
        //                //{
        //                //    writelog("重复过站");
        //                //    outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = PASS-" + re, Color.Green);
        //                //    outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = PASS = " + re, Color.Green);
        //                //    FOUND_NG_chongfu = true;
        //                //}
        //                //else
        //                //{
        //                //    writelog("过站失败");
        //                //    outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL-" + re, Color.Red);
        //                //    outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + re, Color.Red);
        //                //    FOUND_NG_mes = true;
        //                //    FOUND_NG_ALL = true;
        //                //    if (re.Contains("NG写入成功"))
        //                //    {
        //                //        WritePrivateProfileString(SN, SN, "NG", way + ":\\NG上传记录\\" + DateTime.Now.ToString("yyyyMMdd") + ".ini");
        //                //        string time = Format(Now, "yyyy-MM-dd HH:mm:ss.fff").ToString;
        //                //        WritePrivateProfileString(SN, "time", time, way + ":\\NG上传记录\\" + DateTime.Now.ToString("yyyyMMdd") + ".ini");
        //                //        writelog("NG上传成功-记录状态和时间：" + way + ":\\上传记录\\" + DateTime.Now.ToString("yyyyMMdd") + ".ini");

        //                //    }
        //                //}

        //            }
        //            else
        //            {
        //                //writelog("过站失败");
        //                //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL-" + re, Color.Red);
        //                //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + re, Color.Red);
        //                //FOUND_NG_mes = true;
        //                //FOUND_NG_ALL = true;
        //                //if (re.Contains("NG写入成功"))
        //                //{
        //                //    WritePrivateProfileString(SN, SN, "NG", way + ":\\NG上传记录\\" + DateTime.Now.ToString("yyyyMMdd") + ".ini");
        //                //    string time = Format(Now, "yyyy-MM-dd HH:mm:ss.fff").ToString;
        //                //    WritePrivateProfileString(SN, "time", time, way + ":\\NG上传记录\\" + DateTime.Now.ToString("yyyyMMdd") + ".ini");
        //                //    writelog("NG上传成功-记录状态和时间：" + way + ":\\上传记录\\" + DateTime.Now.ToString("yyyyMMdd") + ".ini");

        //                //}
        //            }


        //        }

        //        //End If


        //    }
        //    catch (Exception ex)
        //    {

        //        SetNotifyMessage("FAIL" + ex.Message, true);
        //        //FOUND_NG_mes = true;
        //        FOUND_NG_ALL = true;
        //    }

        //}
        #endregion
        public bool MESEnable = true;
        /// <summary>
        /// MES过站状态显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_mesState_Click(object sender, EventArgs e)
        {
            if (this.btn_mesState.Text == "MES在线")
            {
                //if (IniStatus.hqmes == null)
                //{
                //    IniStatus.hqmes = new hq_mes();
                //}
                MESEnable = false;
                //IniStatus.hqmes.uninit();
                this.btn_mesState.Text = "MES离线";
                this.btn_mesState.BackColor = Color.Red;
            }
            else if (this.btn_mesState.Text == "MES离线")
            {
                //if (IniStatus.hqmes == null)
                //{
                //    IniStatus.hqmes = new hq_mes();
                //}
                MESEnable = true;
                //IniStatus.hqmes.init();
                this.btn_mesState.Text = "MES在线";
                this.btn_mesState.BackColor = Color.Green;
            }
        }

        public void send_logo111(string SN)
        {

            try
            {
                if (!MESEnable)
                {
                    FOUND_NG_ALL = false;
                    Util.writelogsss("MES离线,不上传MES过站");
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":MES离线,不上传MES过站", Color.Black);
                    return;
                }
                string re;
                //if (IniStatus.hqmes == null)
                //{
                //    IniStatus.hqmes = new hq_mes();
                //}
                IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);

                Util.writelogsss("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);

                //re = IniStatus.hqmes.init();//(SN, IniStatus.ActionName_logo, IniStatus.toolName)
                //Util.writelogsss("IniStatus.hqmes.init:" + re);


                re = IniStatus.hqmes.guozhan1(SN, IniStatus.ActionName_logo, IniStatus.toolName, true);//(SN, IniStatus.ActionName_logo, IniStatus.toolName)

                Util.writelogsss("IniStatus.hqmes.guozhan1:" + re);


                if (re.Contains("过站成功"))
                {
                    FOUND_NG_ALL = false;
                    string res = "";
                    if (re.Contains("G_NEXTWS"))
                    {
                        res = SearchMidString(re, "G_NEXTWS", "}");
                        res = "G_NEXTWS" + res.Trim();
                        res = Strings.Left(res, res.Length - 1);
                    }
                    else if (re.Contains("H_MSG"))
                    {
                        res = SearchMidString(re, "H_MSG", "}");
                        res = "H_MSG" + res.Trim();
                        res = Strings.Left(res, res.Length - 1);
                    }
                    else
                    {
                        res = re;
                    }
                    //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
                    //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
                    //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
                    Util.writelogsss("过站成功" + res);
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":过站成功" + res, Color.Green);
                    SetNotifyMessage("过站成功:" + res);


                    //writelog("过站成功");
                    if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
                    {
                        string rrr = IniStatus.hqmes.err_code_out;
                        //writelog(IniStatus.hqmes.err_code_out);
                        //outmsg(RichTextBox_xj, IniStatus.hqmes.err_code_out, Color.Red);

                    }

                }
                else
                {
                    FOUND_NG_ALL = true;
                    string res = "";
                    if (re.Contains("G_NEXTWS"))
                    {
                        res = SearchMidString(re, "G_NEXTWS", "}");
                        res = "G_NEXTWS" + res.Trim();
                        res = Strings.Left(res, res.Length - 1);
                    }
                    else if (re.Contains("H_MSG"))
                    {
                        res = SearchMidString(re, "H_MSG", "}");
                        res = "H_MSG" + res.Trim();
                        res = Strings.Left(res, res.Length - 1);
                    }
                    else
                    {
                        res = re;
                    }
                    Util.writelogsss("过站失败" + res);
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":过站失败" + res, Color.Red);

                    SetNotifyMessage("过站失败:" + res);
                    if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
                    {
                        string rrr = IniStatus.hqmes.err_code_out;
                    }

                    if (res == "")
                    {
                        res = re;
                    }


                }

            }
            catch (Exception ex)
            {

                FOUND_NG_ALL = true;

            }


        }

        public void send_logoNG(string SN)
        {

            try
            {
                if (!MESEnable)
                {
                    FOUND_NG_ALL = false;
                    Util.writelogsss("MES离线,不上传MES过站");
                    outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":MES离线,不上传MES过站", Color.Black);
                    return;
                }
                string re;
                //if (IniStatus.hqmes == null)
                //{
                //    IniStatus.hqmes = new hq_mes();
                //}
                IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);

                Util.writelogsss("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);

                //re = IniStatus.hqmes.init();//(SN, IniStatus.ActionName_logo, IniStatus.toolName)
                //Util.writelogsss("IniStatus.hqmes.init:" + re);


                re = IniStatus.hqmes.guozhan1(SN, IniStatus.ActionName_logo, IniStatus.toolName, false);//(SN, IniStatus.ActionName_logo, IniStatus.toolName)

                Util.writelogsss("IniStatus.hqmes.guozhan1:" + re);


                if (re.Contains("Rotuing检查失败"))
                {

                    FOUND_NG_mes = true;
                    //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
                    //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
                    //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
                    Util.writelogsss("前站NG");
                    //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":前站NG" + res, Color.Green);
                    SetNotifyMessage("前站NG:" + re);


                    //writelog("过站成功");


                }
                else
                {
                    FOUND_NG_mes = false;
                    Util.writelogsss("NG-前站正常");
                    SetNotifyMessage("NG-前站正常");

                }


            }
            catch (Exception ex)
            {

                //FOUND_NG_ALL = true;

            }


        }
        //public List<string> a_hd = new List<string>();
        //public List<string> a_hd_type = new List<string>();

        //public void send_logo111(string SN)
        //{
        //    string re;
        //    if (IniStatus.hqmes==null)
        //    {
        //        IniStatus.hqmes = new hq_mes();
        //    }
        //    IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);

        //    Util.writelogsss("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);

        //    //re = IniStatus.hqmes.init();//(SN, IniStatus.ActionName_logo, IniStatus.toolName)
        //    //Util.writelogsss("IniStatus.hqmes.init:" + re);


        //    re = IniStatus.hqmes.guozhan1();//(SN, IniStatus.ActionName_logo, IniStatus.toolName)

        //    Util.writelogsss("IniStatus.hqmes.guozhan1:" + re);


        //    if (re.Contains("过站成功"))
        //    {
        //        string res = "";
        //        if (re.Contains("G_NEXTWS"))
        //        {
        //            res = SearchMidString(re, "G_NEXTWS", "}");
        //            res = "G_NEXTWS" + res.Trim();
        //            res = Strings.Left(res, res.Length - 1);
        //        }
        //        else if (re.Contains("H_MSG"))
        //        {
        //            res = SearchMidString(re, "H_MSG", "}");
        //            res = "H_MSG" + res.Trim();
        //            res = Strings.Left(res, res.Length - 1);
        //        }
        //        else
        //        {
        //            res = re;
        //        }
        //        //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
        //        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
        //        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
        //        //writelog("过站成功");
        //        if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
        //        {
        //            string rrr = IniStatus.hqmes.err_code_out;
        //            //writelog(IniStatus.hqmes.err_code_out);
        //            //outmsg(RichTextBox_xj, IniStatus.hqmes.err_code_out, Color.Red);

        //        }
        //        FOUND_NG_ALL = false;
        //    }
        //    else
        //    {
        //        string res = "";
        //        if (re.Contains("G_NEXTWS"))
        //        {
        //            res = SearchMidString(re, "G_NEXTWS", "}");
        //            res = "G_NEXTWS" + res.Trim();
        //            res = Strings.Left(res, res.Length - 1);
        //        }
        //        else if (re.Contains("H_MSG"))
        //        {
        //            res = SearchMidString(re, "H_MSG", "}");
        //            res = "H_MSG" + res.Trim();
        //            res = Strings.Left(res, res.Length - 1);
        //        }
        //        else
        //        {
        //            res = re;
        //        }

        //        if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
        //        {
        //            string rrr = IniStatus.hqmes.err_code_out;
        //            //writelog(IniStatus.hqmes.err_code_out);
        //            //outmsg(RichTextBox_xj, IniStatus.hqmes.err_code_out, Color.Red);

        //        }

        //        if (res == "")
        //        {
        //            res = re;
        //        }
        //        //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
        //        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL-" + res, Color.Red);
        //        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + res, Color.Red);
        //        FOUND_NG_ALL = true;
        //    }
        //}
        //public void send_logo(string SN)
        //{

        //    try
        //    {
        //        string fields = "";

        //        var re = "";
        //        //IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);

        //        IniStatus.hqmes.writelog("SN:" + SN.Trim() + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);


        //        //比对数与
        //        if (IniStatus.Instance.num_bidui_set != a_hd.Count)
        //        {

        //            //writelog("当前手动设置比对码个数：" + num_bidui_set);

        //            //writelog("实际读码比对个数：" + a_hd.Count);


        //            FOUND_NG_ALL = true;


        //        }
        //        else
        //        {


        //            try
        //            {
        //                #region 屏幕码功能 被注释
        //                //if (xy_screen == "true")
        //                //{
        //                //    if (arrs.Count == arrs_type.Count & arrs.Count > 0)
        //                //    {
        //                //        for (int q = 0; q <= arrs.Count - 1; q++)
        //                //        {
        //                //            //Dim sss = arrs(q)

        //                //            a_hd.Add(arrs(q));

        //                //            a_hd_type.Add(arrs_type(q));
        //                //        }
        //                //        IniStatus.hqmes.mes_num = 0;
        //                //        re = IniStatus.hqmes.guozhan_CheckIMEI(SN, ActionName_logo, toolName, a_hd, a_hd_type, DLL.err_string, FOUND_NG_ALL);


        //                //    }
        //                //    else
        //                //    {
        //                //        outmsg(RichTextBox_guocheng, "屏幕码与mes比对数量类型不符", Color.Red);
        //                //        writelog("屏幕码与mes比对数量类型不符");
        //                //    }

        //                //}
        //                //else
        //                //{
        //                //    IniStatus.hqmes.mes_num = 0;
        //                //    re = IniStatus.hqmes.guozhan_CheckIMEI(SN, ActionName_logo, toolName, a_hd, a_hd_type, DLL.err_string, FOUND_NG_ALL);

        //                //}
        //                #endregion

        //                IniStatus.hqmes.mes_num = 0;
        //                re = IniStatus.hqmes.guozhan_CheckIMEI(SN, IniStatus.ActionName_logo, IniStatus.toolName, a_hd, a_hd_type, "", FOUND_NG_ALL);


        //            }
        //            catch (Exception ex)
        //            {
        //                //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + ex.Message, Color.Red);
        //                //writelog(ex.Message);

        //            }
        //            try
        //            {
        //                string[] mes = new string[IniStatus.hqmes.mes_num - 1];
        //                for (int mm = 0; mm <= IniStatus.hqmes.mes_num - 1; mm++)
        //                {
        //                    mes[mm] = IniStatus.hqmes.mes_run[mm];
        //                }

        //                for (int mm = 0; mm <= IniStatus.hqmes.mes_num - 1; mm++)//DLL.mes_num
        //                {
        //                    mes[mm] = IniStatus.hqmes.mes_run[mm];
        //                    if (mes[mm].Contains("ngngng_"))
        //                    {
        //                        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + mes(mm), Color.Red);
        //                        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + mes(mm), Color.Red);

        //                    }
        //                    else
        //                    {
        //                        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + mes(mm), Color.Black);
        //                        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + mes(mm), Color.Black);

        //                    }

        //                }


        //            }
        //            catch (Exception ex)
        //            {
        //            }

        //            if (re.Contains("过站成功"))
        //            {
        //                if (re.Contains("NG写入成功"))
        //                {
        //                    //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + re, Color.Red);
        //                    //writelog("过站失败");

        //                    string res = "";
        //                    if (re.Contains("G_NEXTWS"))
        //                    {
        //                        res = SearchMidString(re, "G_NEXTWS", "}");
        //                        res = "G_NEXTWS" + res.Trim();
        //                        res = Strings.Left(res, res.Length - 1);
        //                    }
        //                    else if (re.Contains("H_MSG"))
        //                    {
        //                        res = SearchMidString(re, "H_MSG", "}");
        //                        res = "H_MSG" + res.Trim();
        //                        res = Strings.Left(res, res.Length - 1);
        //                    }
        //                    else
        //                    {
        //                        res = re;
        //                    }

        //                    if (res == "")
        //                    {
        //                        res = re;
        //                    }
        //                    //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
        //                    //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL-" + res, Color.Red);
        //                    //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + res, Color.Red);
        //                    FOUND_NG_ALL = true;

        //                    if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
        //                    {
        //                        string rrr = IniStatus.hqmes.err_code_out;
        //                        //writelog(IniStatus.hqmes.err_code_out);
        //                        //outmsg(RichTextBox_xj, IniStatus.hqmes.err_code_out, Color.Red);

        //                    }

        //                }
        //                else
        //                {
        //                    //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + re, Color.Green);

        //                    string res = "";
        //                    if (re.Contains("G_NEXTWS"))
        //                    {
        //                        res = SearchMidString(re, "G_NEXTWS", "}");
        //                        res = "G_NEXTWS" + res.Trim();
        //                        res = Strings.Left(res, res.Length - 1);
        //                    }
        //                    else if (re.Contains("H_MSG"))
        //                    {
        //                        res = SearchMidString(re, "H_MSG", "}");
        //                        res = "H_MSG" + res.Trim();
        //                        res = Strings.Left(res, res.Length - 1);
        //                    }
        //                    else
        //                    {
        //                        res = re;
        //                    }
        //                    //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
        //                    //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
        //                    //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
        //                    //writelog("过站成功");
        //                    if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
        //                    {
        //                        string rrr = IniStatus.hqmes.err_code_out;
        //                        //writelog(IniStatus.hqmes.err_code_out);
        //                        //outmsg(RichTextBox_xj, IniStatus.hqmes.err_code_out, Color.Red);

        //                    }

        //                }


        //            }
        //            else
        //            {

        //                //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + re, Color.Red);
        //                //writelog("过站失败");

        //                string res = "";
        //                if (re.Contains("G_NEXTWS"))
        //                {
        //                    res = SearchMidString(re, "G_NEXTWS", "}");
        //                    res = "G_NEXTWS" + res.Trim();
        //                    res = Strings.Left(res, res.Length - 1);
        //                }
        //                else if (re.Contains("H_MSG"))
        //                {
        //                    res = SearchMidString(re, "H_MSG", "}");
        //                    res = "H_MSG" + res.Trim();
        //                    res = Strings.Left(res, res.Length - 1);
        //                }
        //                else
        //                {
        //                    res = re;
        //                }

        //                if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
        //                {
        //                    string rrr = IniStatus.hqmes.err_code_out;
        //                    //writelog(IniStatus.hqmes.err_code_out);
        //                    //outmsg(RichTextBox_xj, IniStatus.hqmes.err_code_out, Color.Red);

        //                }

        //                if (res == "")
        //                {
        //                    res = re;
        //                }
        //                //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
        //                //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL-" + res, Color.Red);
        //                //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + res, Color.Red);
        //                FOUND_NG_ALL = true;




        //            }
        //        }





        //    }
        //    catch (Exception ex)
        //    {

        //        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL-" + ex.Message, Color.Red);
        //        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + ex.Message, Color.Red);
        //        FOUND_NG_ALL = true;
        //    }
        //}

        /// <summary>
        /// 普通过站
        /// </summary>
        /// <param name="barcode"></param>
        //public void SendLogo2(string barcode)
        //{
        //    try
        //    {
        //        //string fields = "";
        //        //barcode = DataGridView_ma.Rows[IniStatus.SC_count - 1].Cells[2].Value.ToString();
        //        string SN = barcode.Trim();
        //        string re = "";
        //        IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_logo + "  toolName:" + IniStatus.toolName);
        //        var keypartlistnum = 0;
        //        try
        //        {
        //            IniStatus.hqmes.mes_num = 0;

        //            re = IniStatus.hqmes.guozhan(SN, IniStatus.ActionName_logo, IniStatus.toolName);
        //        }
        //        catch (Exception ex)
        //        {
        //            SetNotifyMessage("guozhan=异常-" + ex.Message);
        //            Util.writelogsss("guozhan=异常-" + ex.Message);

        //        }

        //        try
        //        {
        //            string[] mes = new string[IniStatus.hqmes.mes_num - 1];
        //            for (int i = 0; i <= IniStatus.hqmes.mes_num - 1; i++)
        //            {
        //                mes[i] = IniStatus.hqmes.mes_run[i];



        //                if (mes[i].Contains("ngngng_"))
        //                {
        //                    SetNotifyMessage("=" + mes[i], true);
        //                    Util.writelogsss("=" + mes[i]);
        //                }
        //                else
        //                {
        //                    SetNotifyMessage("=" + mes[i], false);
        //                    Util.writelogsss("=" + mes[i]);
        //                }

        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //        SetNotifyMessage(re, false);



        //        if (re.Contains("过站成功"))
        //        {
        //            if (re.Contains("NG写入成功"))
        //            {
        //                INIOperation.INIWriteValue(Environment.CurrentDirectory + "D:\\NG上传记录" + DateTime.Now.ToString("yyyyMMdd") + ".ini", SN, SN, "NG");
        //                INIOperation.INIWriteValue(Environment.CurrentDirectory + "D:\\NG上传记录" + DateTime.Now.ToString("yyyyMMdd") + ".ini", SN, "time", DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss:fff"));
        //                Util.writelogsss("NG上传成功-记录状态和时间：" + "D:\\NG上传记录" + DateTime.Now.ToString("yyyyMMdd") + ".ini");
        //                SetNotifyMessage("FAIL = NG写入成功 -", true);
        //                // FOUND_NG_mes = true;
        //                //FOUND_NG_ALL = true;
        //            }
        //            else
        //            {
        //                SetNotifyMessage("过站成功", false);
        //                Util.writelogsss("过站成功");
        //            }
        //        }
        //        else
        //        {
        //            //writelog("过站失败");

        //            string res = "";
        //            if (re.Contains("G_NEXTWS"))
        //            {
        //                res = SearchMidString(re, "G_NEXTWS", "}");
        //                res = "G_NEXTWS" + res.Trim();
        //                res = Strings.Left(res, res.Length - 1);
        //            }
        //            else if (re.Contains("H_MSG"))
        //            {
        //                res = SearchMidString(re, "H_MSG", "}");
        //                res = "H_MSG" + res.Trim();
        //                res = Strings.Left(res, res.Length - 1);
        //            }
        //            else
        //            {
        //                res = re;
        //            }

        //            if (IniStatus.hqmes.err_code_out != null & IniStatus.hqmes.err_code_out != "")
        //            {
        //                string rrr = IniStatus.hqmes.err_code_out;
        //                //writelog(IniStatus.hqmes.err_code_out);
        //                //outmsg(RichTextBox_xj, IniStatus.hqmes.err_code_out, Color.Red);

        //            }

        //            if (res == "")
        //            {
        //                res = re;
        //            }
        //            //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL-" + res, Color.Red);
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + res, Color.Red);
        //            FOUND_NG_ALL = true;

        //        }

        //        //End If
        //    }
        //    catch (Exception ex)
        //    {

        //        SetNotifyMessage("FAIL" + ex.Message, true);
        //        //FOUND_NG_mes = true;
        //        //FOUND_NG_ALL = true;
        //    }

        //}
        #region hq_link
        //public List<string> bar; //  = new List<string>()  还没有new，在add之前new
        //public void hq_link()
        //{
        //    try
        //    {
        //        var sss = "";
        //        //DataGridView2.Rows.Clear()
        //        string re = "";
        //        IniStatus.SN = "";

        //        try
        //        {
        //            //send_barcode(1) = DataGridView_ma.Rows.Item(SC_count - 1).Cells.Item(2).Value;
        //            //SN = send_barcode(1);
        //            IniStatus.hqmes.writelog("SN:" + IniStatus.SN);
        //            //IniStatus.hqmes.writelog("send_barcode(1):" + send_barcode(1));
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " =send_barcode(1):" + send_barcode(1), Color.Black);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = send_barcode(1):" + send_barcode(1), Color.Black);

        //            IniStatus.hqmes.writelog("ActionName:" + IniStatus.ActionName_link);
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = ActionName:" + ActionName_link, Color.Black);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = ActionName:" + ActionName_link, Color.Black);

        //            IniStatus.hqmes.writelog("toolName:" + IniStatus.toolName);
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = toolName:" + toolName, Color.Black);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = toolName:" + toolName, Color.Black);

        //        }
        //        catch (Exception ex)
        //        {
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = hq上传autoLink-" + ex.Message, Color.Black);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = hq上传autoLink-" + ex.Message, Color.Black);
        //            FOUND_NG_ALL = true;
        //            Util.writelogsss("hq上传autoLink-" + ex.Message);
        //            //writelog("hq上传autoLink-" + ex.Message);
        //            return;
        //        }

        //        if (IniStatus.SN == "")
        //        {
        //            FOUND_NG_ALL = true;

        //            Util.writelogsss("请选择第几个上传");
        //            return;
        //            //writelog("请选择第几个上传");
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 请选择第几个上传-", Color.Red);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 请选择第几个上传-", Color.Red);

        //        }


        //        //autoLink工位
        //        Util.writelogsss("开始autoLink工位----");
        //        //writelog("开始autoLink工位----");
        //        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 开始autoLink工位-", Color.Black);
        //        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 开始autoLink工位-", Color.Black);

        //        #region hd_count(1)>0   keypartlistnum += 1;

        //        //for (int i = 1; i <= 16; i++)
        //        //{
        //        //    send_barcode(i) = "";
        //        //}
        //        //count = 0;
        //        //var keypartlistnum = 0;
        //        //if (hd_count(1) > 0)
        //        //{
        //        //    keypartlistnum += 1;
        //        //}
        //        //if (hd_count(2) > 0)
        //        //{
        //        //    keypartlistnum += 1;
        //        //}
        //        //if (hd_count(3) > 0)
        //        //{
        //        //    keypartlistnum += 1;
        //        //}
        //        //if (hd_count(4) > 0)
        //        //{
        //        //    keypartlistnum += 1;
        //        //}
        //        //if (hd_count(5) > 0)
        //        //{
        //        //    keypartlistnum += 1;
        //        //}
        //        //if (hd_count(6) > 0)
        //        //{
        //        //    keypartlistnum += 1;
        //        //}

        //        //List<string> a_hd = new List<string>();

        //        //for (int i = 1; i <= keypartlistnum; i++)
        //        //{
        //        //    try
        //        //    {
        //        //        send_barcode(i) = DataGridView_ma.Rows.Item(hd_count(i) - 1).Cells.Item(2).Value;
        //        //        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 比对-" + i + "-" + send_barcode(i), Color.Black);
        //        //        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 比对-" + i + "-" + send_barcode(i), Color.Black);

        //        //        //writelog("比对-" + i + "-" + send_barcode(i));
        //        //        a_hd.Add(send_barcode(i));


        //        //    }
        //        //    catch (Exception ex)
        //        //    {
        //        //        //writelog("过站失败=比对-" + i + "-" + ex.Message);
        //        //        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站失败=比对-" + i + "-" + ex.Message, Color.Black);
        //        //        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站失败=比对-" + i + "-" + ex.Message, Color.Black);
        //        //        FOUND_NG_ALL = true;
        //        //    }

        //        //}
        //        #endregion


        //        IniStatus.hqmes.mes_num = 0;
        //        try
        //        {
        //            re = IniStatus.hqmes.guozhan_AutoLink(IniStatus.SN, IniStatus.ActionName_link, IniStatus.toolName, bar);

        //        }
        //        catch (Exception ex)
        //        {
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") & " = " & ex.Message, Color.Red)
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink- re = IniStatus.hqmes.guozhan_AutoLink(SN, ActionName_link, toolName, a, a_hd)" + ex.Message, Color.Black);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink- re = IniStatus.hqmes.guozhan_AutoLink(SN, ActionName_link, toolName, a, a_hd)" + ex.Message, Color.Black);
        //            //writelog("autoLink- re = IniStatus.hqmes.guozhan_AutoLink(SN, ActionName_link, toolName, a, a_hd)" + ex.Message);
        //            Util.writelogsss("autoLink- re = IniStatus.hqmes.guozhan_AutoLink(SN, ActionName_link, toolName, a, a_hd)" + ex.Message);

        //        }

        //        //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = re = " + re, Color.Black);
        //        //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = re = " + re, Color.Black);

        //        //txt_re.Text = ""
        //        //txt_re.Text = re

        //        if (re.Contains("过站成功"))
        //        {
        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = PASS = " + re, Color.Green);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = PASS = " + re, Color.Green);


        //            //RichTextBox_mes.Text = "PASS = " & re
        //            //RichTextBox_mes.ForeColor = Color.Green

        //        }
        //        else
        //        {
        //            //FOUND_NG_mes = true;


        //            //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + re, Color.Red);
        //            //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + re, Color.Red);

        //            if (re.Contains("重复"))
        //            {
        //                //writelog("重复过站");
        //                //FOUND_NG_chongfu = true;
        //            }
        //        }



        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //}
        #endregion
        #endregion

        //打印内容到界面控件richtext上
        public void outmsg(RichTextBox richtext, string msg, Color color)
        {
            try
            {
                richtext.Invoke(new Action(() =>
                {
                    try
                    {
                        richtext.SelectionStart = richtext.Text.Length;
                        richtext.SelectionColor = color;
                        richtext.AppendText(msg + "\r\n");
                        richtext.ScrollToCaret();
                    }
                    catch
                    {


                    }
                    //return richtext;
                }));
            }
            catch
            {


            }

        }




    }
}



