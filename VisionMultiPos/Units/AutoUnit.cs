using System;
using System.Drawing;
using System.Windows.Forms;
using HalconDotNet;

using System.Media;

using System.Threading.Tasks;
using Yoga.Frame;
using Yoga.Tools;
using Yoga.Common;
using System.Linq;
using System.Data;
using System.IO;
using System.Collections.Generic;

using System.Threading;
using System.Diagnostics;
using Yoga.Camera;
using Yoga.ImageControl;
using System.ComponentModel;
using GlassDemo;
using Yoga.TCP;
using Yoga.PLC;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Net;

using System.Text;
using GH_MH2;
using Microsoft.VisualBasic;
using Yoga.Common.FileAct;
//using LC.MES.DLLService;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using RestSharp;
using Yoga.WebReference;
using System.Web;
using System.Web.Caching;
using System.Web.Services.Description;
using System.CodeDom.Compiler;
using System.CodeDom;
using System.Net.Sockets;
//using System.Net;
using System.Management;
using System.Text.RegularExpressions;
using System.IO.Ports;
using Yoga.Tools.ImgSave;


namespace Yoga.Units
{
    public partial class AutoUnit : UserControl
    {
        #region 字段
        FrmMain mainframe;
        public FormCalibration frmCalib;
        public Form9pCalib frm9PCalib;
        private Dictionary<int, CameraShow> CameraShowUnitDic = new Dictionary<int, CameraShow>();
        public delegate void showImageHandler(ImageEventArgs e);
        public delegate void showImageHandler2(ImageEventArgs e);

        public delegate void run3dImageHandler(ImageEventArgs e);
        private ManualResetEvent hReceiveResult = new ManualResetEvent(true);
        private ManualResetEvent hReceiveResult2D2 = new ManualResetEvent(true);
        private bool beTest = false;
        private bool the2d2result = false;
        private bool KeyenceResult1 = true;
        private bool KeyenceResult2 = true;

        private bool KeyenceResult11 = true;
        private bool KeyenceResult22 = true;

        // 创建四个SerialPort实例
        SerialPort[] serialPorts = new SerialPort[4];

        private bool mesng = false;

        private readonly object savecodelock = new object();
        private readonly object lockCamera2D = new object();

        public bool FOUND_NG_ALL = true;

        public bool FOUND_NG_mes = false;

        private ImageEventArgs the3de1;
        private ImageEventArgs the3de2;
        private Thread hReadDataThread2D = null;
        private Thread KeyenceThread1 = null;
        private Thread KeyenceThread2 = null;

        private List<string> listNGmsg = new List<string>();
        private List<string> listNGmsg3D = new List<string>();

        private List<string> listNGmsg3Dto = new List<string>();
        private List<string> listNGmsg2D1 = new List<string>();
        private List<string> listNGmsg2D2 = new List<string>();

        private Socket[] clientSockets = new Socket[4];

        //private List<string> listNGmsg = new List<string>();


        private Thread hThreadPoint = null;
        private bool pppcommand = false;
        private object pppLock = new object();

        private bool[] the3dsend = new bool[4];


        public GH_MH2.hw_mes hw = new GH_MH2.hw_mes();

        private int iiddxx, ssdd;
        private bool resultnow = false;//窗口是否全屏显示

        private int ngImageCount;
        private bool bShowFullWnd = false;//窗口是否全屏显示
        private CameraBase cameraSelect;
        private object lockobj1 = new object();
        private object lockobj2 = new object();

        private bool dianjian = false;
        private bool proisrun = false;

        private bool bangding = false;
        private int runkeyence = 1;

        private int thekong = 0;

        private Thread runThread = null;

        public static ServiceDll.CKServicesClient mServiceLib = new ServiceDll.CKServicesClient();

        //Socket clientSocket_1;
        private static byte[] resultid = new byte[1024];

        private int[] thepoints1 = new int[40];
        private int[] thepoints2 = new int[40];
        private int[] thepoints3 = new int[40];
        string thePicPath = " ";

        //LCMESHelper GH = new LCMESHelper();
        //MESHelper GP = new MESHelper();

        ImageEventArgs the3DImageEvent;
        private bool MesEnable = true;

        private List<string> codesave;
        private List<string> codemes;

        private string thecodesave;

        private string theFirstvalue = "";
        private string theFirstname = "";
        private string theFirstmax = "";
        private string theFirstmin = "";
        private string theFirststad = "";
        private string theFirstre = "";

        private string theTwovalue = "";
        private string theTwoname = "";
        private string theTwomax = "";
        private string theTwomin = "";
        private string theTwostad = "";
        private string theTwore = "";

        private string theThirdvalue = "";
        private string theThirdname = "";
        private string theThirdmax = "";
        private string theThirdmin = "";
        private string theThirdstad = "";
        private string theThirdre = "";

        private string theFourvalue = "";
        private string theFourname = "";
        private string theFourmax = "";
        private string theFourmin = "";
        private string theFourstad = "";
        private string theFourre = "";


        private string theppp1 = "";
        private string theppp2 = "";

        private string theppp11 = "";
        private string theppp21 = "";

        private string the2d1name = "";
        private string the2d2name = "";
        private string the2d3name = "";
        private string the2d4name = "";
        private string the2d5name = "";

        private string the2d1mx = "";
        private string the2d2mx = "";
        private string the2d3mx = "";
        private string the2d4mx = "";
        private string the2d5mx = "";


        private string the2d1mn = "";
        private string the2d2mn = "";
        private string the2d3mn = "";
        private string the2d4mn = "";
        private string the2d5mn = "";


        private string the2d1sd = "";
        private string the2d2sd = "";
        private string the2d3sd = "";
        private string the2d4sd = "";
        private string the2d5sd = "";

        private string the2d1re = "";
        private string the2d2re = "";
        private string the2d3re = "";
        private string the2d4re = "";
        private string the2d5re = "";

        private string the2dname = "";
        private string the2dmx = "";
        private string the2dmn = "";
        private string the2dsd = "";
        private string the2dre = "";

        private string theoldName = "";
        private string theoldUp = "";
        private string theoldDown = "";
        private string theoldStandar = "";
        private string theoldPath = "";

        private string theoldName3D = "";
        private string theoldUp3D = "";
        private string theoldDown3D = "";
        private string theoldStandar3D = "";
        private string theoldPath3D = "";
        private string thedatain3D = "";
        private string thenamein3D = "";

        private static string[] theCode = new string[4] { "0000", "0000", "0000", "0000" };//读码
        private static int[] theCodere = new int[4] { 0, 0, 0, 0};//读码
        private static string[] the3DCode = new string[4] { "0000", "0000", "0000", "0000" };//读码
        private string theusecode = "";

        #region  XKmes
        //[DllImport("test.dll", EntyPoint = "test03", CallingConvention = CallingConvention.StdCall)]
        //public static extern IntPtr test03C(byte[] inStr);

        //public string test03(string str)
        //{
        //    //将string 转成byte[]数组
        //    byte[] inStr = System.Text.Encoding.Default.GetBytes(str);

        //    //添加字符串结束符'\0'
        //    Array.Resize(ref inStr, inStr.Length + 1);
        //    inStr[inStr.Length - 1] = 0;

        //    //将InPtr转为string并返回
        //    return Marshal.PtrToStringAnsi(test03C(inStr));
        //}
        //public static ServiceDll.CKServicesClient mServiceLib = new ServiceDll.CKServicesClient();





        [DllImport("DbHelper.dll", EntryPoint = "AssyRouteCheck", CharSet = CharSet.Auto)]
        public static extern IntPtr AssyRouteCheck(byte[] SerialCode, byte[] Step, byte[] Station);

        [DllImport("DbHelper.dll", EntryPoint = "AssyRouteCheck2", CharSet = CharSet.Auto)]
        public static extern IntPtr AssyRouteCheck2(byte[] SerialCode, byte[] Step, byte[] Station, byte[] woCode);

        [DllImport("DbHelper.dll", EntryPoint = "StationPass", CharSet = CharSet.Auto)]
        public static extern IntPtr StationPass(byte[] SerialCode, byte[] Step, byte[] Station, byte[] UserName);





        #endregion

        string theheightvalue = "";

        private string strPath = Environment.CurrentDirectory + "\\CodeSave.ini";
        private static string strFilePath122 = "D:\\生产图片" +"\\Data\\" + DateTime.Now.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmmss") + ".xlsx";
        private static string strCSVFolder = "D:\\生产图片" + "\\Data\\" ;
        private static string strCSVFolderNG = "D:\\生产图片" + "\\DataNG\\";
        private string strPath33 = Environment.CurrentDirectory + "\\JobFiles\\" + "\\MESCodeName.ini";

        private string strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

        private List<string> thsn;

        ExcelExport exportExcel = new ExcelExport(strFilePath122);

        private int TESTOKNG = 102;

        private int TotalCount = 12;
        private bool found_ng1 = false;
        private bool found_ng_tc = false;

        string oTSN = "";


        private CtrlCardBase cardItem = null;
        public int currentSettingIndex = 1;
        //创建一个空表
        DataTable dtResult = new DataTable();
        DataTable dtResultShow = new DataTable();
        DataTable dtCCDResult = new DataTable();
        int cameraCount;
        HImage[] CurrentImgArrary;
        AutoResetEvent[] dealMREventArray;
        private bool bIsTestMode = true;
        bool[] runningResultArray;
        bool[] bVideoTest = new bool[4];

        int ok_count = 0, ng_count = 0, totalnum = 0;

        int count_2d = 0, ng_2d = 0, count_3d = 0, ng_3d = 0;

        bool[]g_bIsOk = new bool[12] {true,true, true, true, true, true, true, true, true, true, true, true };//单个相机是否OK
        bool[] g_bSIIsOk = new bool[12] { true, true, true, true, true, true, true, true, true, true, true, true };//单个相机是否OK
        HImage[] theimage3d = new HImage[8];
        HImage[] theimage3dS = new HImage[8];


        HImage theimage1;
        HImage theimage2;
        HImage theimage3;
        HImage theimage4;

        HImage theimageS1;
        HImage theimageS2;
        HImage theimageS3;
        HImage theimageS4;

        HImage theimage2d;
        HImage theimage2dS;


        bool g_bFinalIsOk = true;//总体是否OK
        bool g_bFinalIsOk1 = false;//总体是否OK

        bool g_bFinalIsOk2 = true;//总体是否OK

        bool g_bFinal3DIsOk = true;//总体是否OK
        bool g_bFinal3DIsOk2 = true;//总体是否OK

        bool the3DIsOk = true;//总体是否OK
        bool the2DIsOk = true;//总体是否OK

        public class pcrlt
        {
            public string TypeName { get; set; }

            public string SN { get; set; }

        }
        internal class ResultCheckModel
        {
            /// <summary>
            /// 接口调用接口
            /// </summary>
            public string Fresult { get; set; }
            /// <summary>
            /// 内容
            /// </summary>
            public string FIMEI1 { get; set; }
            /// <summary>
            /// 过站码
            /// </summary>
            public string FIMEI2 { get; set; }

            public string FprintLable { get; set; }

            public string FLotID { get; set; }

            public string Fdescribe { get; set; }


        }

        internal class ResultBindModel
        {
            /// <summary>
            /// 接口调用接口
            /// </summary>
            public string Fresult { get; set; }


            public string Fdescribe { get; set; }


        }
        internal class CheckModel
        {
            public string Fsn { get; set; }
            public string FprocCode { get; set; }
            public string Fline { get; set; }
            public string FworkOrder { get; set; }
            public string Fuser { get; set; }
            public string FpcName { get; set; }
            public string tpSN { get; set; }      //  LCD
            public string usbSN { get; set; }      // USB副板
            public string SpeakerLeftUP { get; set; }      // usbSN（不为空）
            public string SpeakerLeftDOWN { get; set; }      // usbSN（不为空）
            public string SpeakerRightUP { get; set; }      // usbSN（不为空）
            public string SpeakerRightDOWN { get; set; }      // usbSN（不为空）
            public string FrontCameraBracket { get; set; }      // 前摄支架
            public string F5GCavityAntenna { get; set; }      // 5G腔体天线
            public string F24GCavityAntenna { get; set; }      // 2.4G腔体天线
            public string CameraSubBoard { get; set; }      // 摄像头小板
            public string BackCameraBracket { get; set; }      // 后摄支架
            public string pogoPinFPC { get; set; }      // FPC排线
            public string snType { get; set; }      // usbSN（不为空）
        }

        public class BindModel
        {
            public string FboardID { get; set; }       //  基板ID（可为空）
            public string Fsn { get; set; }             //  单板SN/过程码    （不为空）
            public string FprocCode { get; set; }      // 工序名称  （不为空）
            public string Fline { get; set; }          //  线体（不为空）
            public string FworkOrder { get; set; }     // 工单（不为空）
            public string FsoftVer { get; set; }        // 软件版本（可为空）
            public string Fuser { get; set; }          // 测试用户名（不为空）
            public string FpcName { get; set; }      // 测试装备名（不为空）
            public string tpSN { get; set; }      // tpSN（不为空）
            public string usbSN { get; set; }      // usbSN（不为空）
            public string CameraSubBoard { get; set; }      // CameraSubBoard（不为空）
            public string SpeakerLeftUP { get; set; }      // usbSN（不为空）
            public string SpeakerLeftDOWN { get; set; }      // usbSN（不为空）
            public string SpeakerRightUP { get; set; }      // usbSN（不为空）
            public string SpeakerRightDOWN { get; set; }      // usbSN（不为空）
            public string FrontCameraBracket { get; set; }      // 前摄支架
            public string F5GCavityAntenna { get; set; }      // 5G腔体天线
            public string F24GCavityAntenna { get; set; }      // 2.4G腔体天线
            public string BackCameraBracket { get; set; }      // 后摄支架
            public string pogoPinFPC { get; set; }      // usbSN（不为空）
            public string Ffixture { get; set; }        //  夹具编码（可为空）
            public string Fresult { get; set; }          // 测试结果（不为空,值：OK或者NG）
            public string FbugCode { get; set; }           // 不良代码（如果NG需要，OK则为空）
            public string snType { get; set; }      // usbSN（不为空）
        }

        internal class ConvertToSNModel
        {
            public string SourceTpye { set; get; }          //	源类型
            public string Source { set; get; }              // 	源值
            public string Signature { set; get; }           // 
        }
        public class GCConfig
        {
            public static string baseUrl = "http://172.168.1.47:1080";  // 测试环境的网址，生产环境ip地址为 http://172.168.1.2:1080


            public static string Signature = "+UZ+cz2mw542lBWqMU+zDLN0FFTHSQfhrl+2Gpye+6//1XYF2Sr6i3urR7gNeO4M6z5mQcr2rVLqnQPANIv+hRuiagnwm4RlvBFY4bveoDTd2RjBAZgG+kgnlK/BW9I9";


            public static string GetTimeStamp()
            {
                TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                return Convert.ToInt64(ts.TotalSeconds).ToString();
            }
        }
        public class WriteInfoModel 
        {
            /// <summary>
            /// 工单
            /// </summary>
            public string WorkOrder { set; get; }
            /// <summary>
            /// 过站码
            /// </summary>
            public string StationNo { set; get; }
            /// <summary>
            /// 当前工序名
            /// </summary>
            public string FprocCode { set; get; }
            /// <summary>
            /// 信息
            /// </summary>
            public string Info { set; get; }
            /// <summary>
            /// 信息类型
            /// </summary>
            public string InfoType { set; get; }
            /// <summary>
            /// 客户公司签名
            /// </summary>
            public string Signature { set; get; }

            /// <summary>
            /// 时间戳
            /// </summary>
            public string TimeStamp { set; get; }
        }
        public struct Result2DbeUsed
        {
            public bool result2d1 { get; set; }
            public bool result2duse { get; set; }
            public List<string> thesn1 { get; set; }
            public string the2Dallname1 { get; set; }
            public string the2Dallre1 { get; set; }
            public string the2Dallmx1 { get; set; }
            public string the2Dallmn1 { get; set; }
            public string the2Dallsd1 { get; set; }





            public bool result2d2 { get; set; }
            public bool result2dget { get; set; }
            public List<string> thesn2 { get; set; }
            public string the2Dallname2 { get; set; }
            public string the2Dallre2 { get; set; }
            public string the2Dallmx2 { get; set; }
            public string the2Dallmn2 { get; set; }
            public string the2Dallsd2 { get; set; }



        }

        Result2DbeUsed re2DbeUsed = new Result2DbeUsed();
        //TableLayoutPanel tabPanel;

        //InovanceModbusTcp modbusTcp = new InovanceModbusTcp();
        //InovanceModbusTcp modbusTcp2 = new InovanceModbusTcp();
        public FormPLC plcFrm = null;

        public static wingtech.WMI WebReferences;

        //public MEStest.hq_mes hqmes = new MEStest.hq_mes();

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        public string[] bangding_cailiao = new string[20];

        #endregion


        #region  winform通讯
        public struct CopyDataStruct
        {
            public IntPtr dwData;
            public int cbData;

            [MarshalAs(UnmanagedType.LPStr)]

            public string lpData;
        }

        public const int WM_COPYDATA = 0x004A;
        //当一个应用程序传递数据给另一个应用程序时发送此消息指令

        //通过窗口的标题来查找窗口的句柄 
        [DllImport("User32.dll", EntryPoint = "FindWindow")]
        private static extern int FindWindow(string lpClassName, string lpWindowName);

        //在DLL库中的发送消息函数
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        private static extern int SendMessage
            (
            int hWnd,                         // 目标窗口的句柄  
            int Msg,                          // 在这里是WM_COPYDATA
            int wParam,                       // 第一个消息参数
            ref CopyDataStruct lParam        // 第二个消息参数
           );

        private string SendSNTo3D = "0000000000";
        #endregion
        
        public bool CheckDisk()
        {
           long totalSize = 0;
           string str_HardDiskName ="D:\\";
            System.IO.DriveInfo[] drives = System.IO.DriveInfo.GetDrives();
            foreach (System.IO.DriveInfo drive in drives)
            {
                if (drive.Name == str_HardDiskName)
                {
                    totalSize = drive.TotalFreeSpace / (1024 * 1024*1024);
                    if (totalSize <= 10)//小于10GB
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }
        public AutoUnit(FrmMain mainframe)
        {
            if(CheckDisk())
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

            Util.MessageEvent += (s, e1) => { SetNotifyMessage(e1.Message,e1.bColor); };
            CameraManger.CameraInitFinishEvent += BaslerCameraManger_CameraInitFinishEvent;
            cameraCount = IniStatus.Instance.CamearCount;

            CurrentImgArrary = new HImage[TotalCount];

            dealMREventArray = new AutoResetEvent[TotalCount];   

            runningResultArray = new bool[TotalCount];

            SetNotifyMessage("程序启动中..." + DateTime.Now.ToString());


            if (cameraCount > 4)
            {
                //tabPanel = tableLayoutPanelMax8;
            }
            else
            {
                //tabPanel = tableLayoutPanelHWnd;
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
            //StatusManger.Instance.InvocModbus[0] = new InovanceModbusTcp("192.168.1.13", 502, 0, 1);
            //StatusManger.Instance.InvocModbus[1] = new InovanceModbusTcp("192.168.1.12", 502, 1, 2);
        }
        /// <summary> /// 动态调用WebService的帮助类 /// </summary> 
        public class WebServiceHelper
        {
            #region InvokeWebService 
            /// < summary> 
            /// /// 动态调用web服务
            /// 
            public object InvokeWebService(string url, string methodname, object[] args)
            {
                return this.InvokeWebService(url, null,methodname, args);
            }
            /// < summary> /// 动态调用web服务 /// < /summary> /// < param name="url">WSDL服务地址< /param> /// < param name="classname">类名< /param> /// < param name="methodname">方法名< /param> /// < param name="args">参数< /param> /// < returns>< /returns>
            private static string GetWsClassName(string wsUrl)
            {
                string[] parts = wsUrl.Split('/');
                string[] pps = parts[parts.Length - 1].Split('.');
                if (pps[0].Contains("?"))
                {
                    return pps[0].Split('?')[0];
                }
                return pps[0];
            }
            public object InvokeWebService(string url, string classname, string methodname, object[] args)
            {
                string @namespace = "EnterpriseServerBase.WebService.DynamicWebCalling";
                if ((classname == null) || (classname == ""))
                {
                    classname = WebServiceHelper.GetWsClassName(url);
                }
                Util.writelogsss("classname:"+ classname);
                try
                {
                    //获取WSDL
                    WebClient wc = new WebClient();
                    if (!url.ToUpper().Contains("WSDL"))
                    {
                        url = string.Format("{0}?{1}", url, "WSDL");
                    }
                    Stream stream = wc.OpenRead(url);
                    ServiceDescription sd = ServiceDescription.Read(stream);
                    ServiceDescriptionImporter sdi = new ServiceDescriptionImporter();
                    sdi.AddServiceDescription(sd, "", "");
                    CodeNamespace cn = new CodeNamespace(@namespace);
                    //生成客户端代理类代码
                    CodeCompileUnit ccu = new CodeCompileUnit();
                    ccu.Namespaces.Add(cn); sdi.Import(cn, ccu);
                    //CSharpCodeProvider icc = new CSharpCodeProvider();
                    CodeDomProvider icc = CodeDomProvider.CreateProvider("CSharp");
                    //设定编译参数
                    CompilerParameters cplist = new CompilerParameters();
                    cplist.GenerateExecutable = false;
                    cplist.GenerateInMemory = true;
                    cplist.ReferencedAssemblies.Add("System.dll");
                    cplist.ReferencedAssemblies.Add("System.XML.dll");
                    cplist.ReferencedAssemblies.Add("System.Web.Services.dll");
                    cplist.ReferencedAssemblies.Add("System.Data.dll");
                    //编译代理类
                    CompilerResults cr = icc.CompileAssemblyFromDom(cplist, ccu);
                    if (true == cr.Errors.HasErrors)
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (CompilerError ce in cr.Errors)
                        {
                            sb.Append(ce.ToString());
                            sb.Append(Environment.NewLine);
                        }
                        throw new Exception(sb.ToString());
                    }
                    //生成代理实例，并调用方法
                    System.Reflection.Assembly assembly = cr.CompiledAssembly;
                    Type t = assembly.GetType(@namespace + "." + classname, true, true);
                    object obj = Activator.CreateInstance(t);
                    System.Reflection.MethodInfo mi = t.GetMethod(methodname);
                    return mi.Invoke(obj, args);

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.InnerException.Message, new Exception(ex.InnerException.StackTrace));
                }

            }
            #endregion
        }

        WebServiceHelper webService = new WebServiceHelper();


        public void InitDgvShow(JobStation sta = JobStation.左工位)
        {
            //             SetNotifyMessage("0000000000");

            //tabPanel.BringToFront();
            //tabPanel.Dock = DockStyle.Fill;
            CameraShowUnitDic.Clear();
            //this.tabPanel.Controls.Clear();
            panelDgvTools.Controls.Clear();
            //splitContainer3.SplitterDistance = splitContainer3.Width / 2;
            //splitContainer4.SplitterDistance = splitContainer4.Width / 2;
            //splitContainer5.SplitterDistance = splitContainer5.Height/ 2-10;
            //splitContainer5.
            for (int i = 0; i < 6; i++)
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
                if (i  == 0)
                {
                    this.panel1.Controls.Add(showUnit.HWndUnit);
                }
                if (i  == 1)
                {
                    this.panel2.Controls.Add(showUnit.HWndUnit);
                }
                if (i == 2)
                {
                    this.panel3.Controls.Add(showUnit.HWndUnit);
                }
                if (i == 3)
                {
                    this.panel4.Controls.Add(showUnit.HWndUnit);
                }
                if (i == 4)
                {
                    this.panel5.Controls.Add(showUnit.HWndUnit);
                }
                if (i == 5)
                {
                    this.panel6.Controls.Add(showUnit.HWndUnit);
                }
                //if (i == 6)
                //{
                //    this.panel7.Controls.Add(showUnit.HWndUnit);
                //}
                //if (i == 7)
                //{
                //    this.panel8.Controls.Add(showUnit.HWndUnit);
                //}
                //if (i == 8)
                //{
                //    this.panel9.Controls.Add(showUnit.HWndUnit);
                //}
                //if (i == 9)
                //{
                //    this.panel11.Controls.Add(showUnit.HWndUnit);
                //}
                //if (i == 10)
                //{
                //    this.panel12.Controls.Add(showUnit.HWndUnit);
                //}
                //if (i == 11)
                //{
                //    this.panel13.Controls.Add(showUnit.HWndUnit);
                //}
                //if (i == 2)
                //{
                //    this.tableLayoutPanel1.Controls.Add(showUnit.HWndUnit, 2, 0);
                //}
                //if (i == 3)
                //{
                //    this.tableLayoutPanel1.Controls.Add(showUnit.HWndUnit, 3, 0);
                //}
                //if (i == 4)
                //{
                //    this.tableLayoutPanel1.Controls.Add(showUnit.HWndUnit, 2, 1);
                //}
                //if (i == 5)
                //{
                //    this.tableLayoutPanel1.Controls.Add(showUnit.HWndUnit, 3, 1);
                //}
                //CurrentImgArrary[i] = new HImage();
                //runningResultArray[i] = false;
                //dealMREventArray[i] = new AutoResetEvent(true);
                //CameraShow showUnit = new CameraShow();
                //showUnit.Init(i + 1);
                //showUnit.ImageDoubleClickEvent += HwndDbClickEvent;
                //showUnit.DgvTool.DataSource = ToolsFactory.GetToolBindingList(i + 1);
                //CameraShowUnitDic.Add(i + 1, showUnit);
                //showUnit.DgvTool.Refresh();

                //if (cameraCount < 7)
                //{
                //    tabPanel.RowCount = 2;
                //}
                //if (cameraCount < 5)//小于4个相机的处理
                //{
                //    switch (i + 1) 
                //    {
                //        case 1:
                //            btnCamera1.Visible = true;

                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 0);
                //            if (cameraCount == 2)
                //            {
                //                tabPanel.SetRowSpan(showUnit.HWndUnit, 2);
                //            }
                //            break;
                //        case 2:
                //            btnCamera2.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 0);
                //            if (cameraCount == 2)
                //            {
                //                tabPanel.SetRowSpan(showUnit.HWndUnit, 2);
                //            }
                //            break;
                //        case 3:
                //            btnCamera3.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 1);
                //            break;
                //        case 4:
                //            btnCamera4.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 1);
                //            break;
                //        default:
                //            break;
                //    }
                //}
                //else//大于4个相机的处理
                //{
                //    switch (i + 1)
                //    {
                //        case 1:
                //            btnCamera1.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 0);
                //            break;
                //        case 2:
                //            btnCamera2.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 0);
                //            break;
                //        case 3:
                //            btnCamera3.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 2, 0);
                //            break;
                //        case 4:
                //            btnCamera4.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 1);
                //            break;
                //        case 5:
                //            btnCamera5.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 1);
                //            break;
                //        case 6:
                //            btnCamera6.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 2, 1);
                //            break;
                //        case 7:
                //            btnCamera7.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 0, 2);
                //            break;
                //        case 8:
                //            btnCamera8.Visible = true;
                //            this.tabPanel.Controls.Add(showUnit.HWndUnit, 1, 2);
                //            break;
                //        default:
                //            break;
                //    }
                //}
            }

            //panelDgvTools.Controls.Add(CameraShowUnitDic[1].DgvTool);

            //CameraShowUnitDic[1].InitDgvShow();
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
                if(item.Key < 2)
                {
                    Common.Util.Notify("3D图像事件");

                    item.Value.ImageEvent += Camera_Image3DEvent;

                }
                else if(item.Key >= 2)
                {
                    Util.writelogsss(string.Format(" item.Value.ImageEvent---{0}", item.Key));

                    item.Value.ImageEvent += Camera_ImageEvent;

                }
                else
                {

                    Util.writelogsss(string.Format(" item.Value.ImageEvent---{0}", item.Key));

                    item.Value.ImageEvent += Camera_ImageEvent2;

                }

            }
            if (CameraManger.CameraDic.ContainsKey(1))
            {
                cameraSelect = CameraManger.CameraDic[1];
                txtCurrentCamera.Text = string.Format("相机{0}", 1);
            }
            //tabPanel.Dock = DockStyle.Fill;
        }

        private void Camera_ImageEvent(object sender, ImageEventArgs e)
        {

            //Util.writelogsss(string.Format("Camera_ImageEvent---{0}收到图像", e.CameraIndex));

            //视频模式下不大量显示收到数据
            if (e.Command != Command.Video)
            {
                //watchCCDOneShotTm.Stop();
                //TimeSpan tm = watchCCDOneShotTm.Elapsed;
                //watchCCDOneShotTm.Reset();

                SetNotifyMessage(string.Format("相机{0}收到图像", e.CameraIndex));
                Util.writelogsss(string.Format("相机{0}收到图像", e.CameraIndex));

            }
            //等待10s则图像处理超时
            //if (dealMREventArray[e.Command - Command.拍照位置1 + e.CameraIndex].WaitOne(10000) == false)
            //{
            //    string message = string.Format("相机{0}图像处理超时,新图像被丢弃", e.CameraIndex);
            //    SetNotifyMessage(message);
            //    Util.writelogsss(message);

            //    Util.WriteLog(this.GetType(), message);
            //    //图像被抛弃,直接释放返回
            //    e.CameraImage.Dispose();
            //    return;
            //}
            Util.writelogsss(string.Format("dealMREventArray{0}收到图像", e.CameraIndex));

            if (e.CameraIndex > cameraCount)
            {
                SetNotifyMessage(string.Format("相机{0}收到图像,与相机总数不符!!", e.CameraIndex));

                return;
            }


            showImageHandler showImage = new showImageHandler(ShowImage);
            this.BeginInvoke(showImage, new object[] { e });


        }
        private void Camera_ImageEvent2(object sender, ImageEventArgs e)
        {

            //Util.writelogsss(string.Format("Camera_ImageEvent---{0}收到图像", e.CameraIndex));

            //视频模式下不大量显示收到数据
            if (e.Command != Command.Video)
            {
                //watchCCDOneShotTm.Stop();
                //TimeSpan tm = watchCCDOneShotTm.Elapsed;
                //watchCCDOneShotTm.Reset();

                SetNotifyMessage(string.Format("相机{0}收到图像", e.CameraIndex));
                Util.writelogsss(string.Format("相机{0}收到图像", e.CameraIndex));

            }
            //等待10s则图像处理超时
            //if (dealMREventArray[e.Command - Command.拍照位置1 + e.CameraIndex].WaitOne(10000) == false)
            //{
            //    string message = string.Format("相机{0}图像处理超时,新图像被丢弃", e.CameraIndex);
            //    SetNotifyMessage(message);
            //    Util.writelogsss(message);

            //    Util.WriteLog(this.GetType(), message);
            //    //图像被抛弃,直接释放返回
            //    e.CameraImage.Dispose();
            //    return;
            //}
            Util.writelogsss(string.Format("dealMREventArray{0}收到图像", e.CameraIndex));

            if (e.CameraIndex > cameraCount)
            {
                SetNotifyMessage(string.Format("相机{0}收到图像,与相机总数不符!!", e.CameraIndex));

                return;
            }
            Util.writelogsss("e.CameraIndex:"+ e.CameraIndex.ToString());


            showImageHandler2 showImage = new showImageHandler2(ShowImage2);
            this.BeginInvoke(showImage, new object[] { e });


        }

        private void Camera_Image3DEvent(object sender, ImageEventArgs e)
        {

            //laser.GenConnexRangeImage();
            //IniStatusVision.ThreeImg = new CogImage16Range(laser.mCogImage16Range);
            the3DImageEvent = e;
            Common.Util.Notify("3D图像开始处理");

            Stopwatch sw = new Stopwatch();
            sw.Start();
            //bkg_ThrreD.RunWorkerAsync();                 //3D检测后台运行线程
            //plcFrm.hReceiveDataEvent.Set();
            //AutoLoop.WriteBusyBit(1);                    //通知PLC图像处理软件处于忙碌状态
            //do
            //{
            //    Application.DoEvents();
            //} while (bkg_ThrreD.IsBusy);
            //❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈❈
            run3dImageHandler show3dImage = new run3dImageHandler(Run3DImage);
            this.BeginInvoke(show3dImage, new object[] { e });

            //if (e.CameraIndex==1)
            //{

            //}
            //else
            //{
            //    run3dImageHandler show3dImage = new run3dImageHandler(Run3DImage2);
            //    this.BeginInvoke(show3dImage, new object[] { e });
            //}
            //if (e.CameraIndex == 1)
            //{
            //    the3de1 = e;

            //}
            //else
            //{
            //    the3de2 = e;

            //    run3dImageHandler show3dImage = new run3dImageHandler(Run3DImage2);
            //    this.BeginInvoke(show3dImage, new object[] { the3de2 });
            //}




            sw.Stop();
            //SetNotifyMessage(string.Format("3D运行时间：{0} ms", sw.ElapsedMilliseconds.ToString("f3")));
            Common.Util.Notify(string.Format("3D运行时间：{0} ms", sw.ElapsedMilliseconds.ToString("f3")));
            Util.writelogsss(string.Format("3D运行时间：{0} ms", sw.ElapsedMilliseconds.ToString("f3")));

        }

        //public static string PostMethod(string interfaceName, object info)
        //{
        //    var client = new RestClient(IniStatus.baseUrl);
        //    Util.writelogsss("baseUrl:" + IniStatus.baseUrl);

        //    //var client = new RestClient(GCConfig.baseUrl);
        //    var requestPost = new RestRequest(interfaceName, Method.POST);
        //    var json = JsonConvert.SerializeObject(info);                                   //转换info对象为json格式
        //    Util.writelogsss(json);

        //    requestPost.AddParameter("application/json", json, ParameterType.RequestBody);
        //    IRestResponse responsePost = client.Execute(requestPost);                      //发送请求
        //    var contentPost = responsePost.Content;
        //    Util.writelogsss("contentPost:"+contentPost);

        //    return contentPost;
        //}
        public static string PostMethod(string interfaceName, object info)
        {
            var client = new RestClient(IniStatus.baseUrl);
            Util.writelogsss(IniStatus.baseUrl);

            //var client = new RestClient(GCConfig.baseUrl);
            var requestPost = new RestRequest(interfaceName, Method.POST);
            var json = JsonConvert.SerializeObject(info);                                   //转换info对象为json格式
            Util.writelogsss(json);

            requestPost.AddParameter("application/json", json, ParameterType.RequestBody);
            IRestResponse responsePost = client.Execute(requestPost);                      //发送请求
            var contentPost = responsePost.Content;
            Util.writelogsss("contentPost:" + contentPost);

            return contentPost;
        }


        /// <summary>
        /// 向mes系统写入信息
        /// </summary>
        /// <param name="workorder">工单</param>
        /// <param name="stationNo">过站码</param>
        /// <param name="procCode">工序名称</param>
        /// <param name="infoType">写入信息的类型</param>
        /// <param name="info">要写入的信息内容，请注意，它是json字符串类型</param>
        /// <returns></returns>
        /// 

        private string ConvertToSN(string SourceTpye, string Source)
        {
            ConvertToSNModel info = new ConvertToSNModel()
            {
                Signature = GCConfig.Signature,
                SourceTpye = SourceTpye,
                Source = Source
            };
            return PostMethod("api/convertToSN", info);
        }

        private string WriteInfo(string workorder, string stationNo, string procCode, string infoType, string info)
        {
            WriteInfoModel writeInfo = new WriteInfoModel()
            {
                Signature = GCConfig.Signature,
                TimeStamp = GCConfig.GetTimeStamp(),
                WorkOrder = workorder,
                StationNo = stationNo,
                FprocCode = procCode,
                InfoType = infoType,
                Info = info
            };
            return PostMethod("/api/WriteInfo", writeInfo);
        }
        /// <summary>
        /// 显示来自相机的图像
        /// </summary>
        /// <param name="imageData"></param>
        /// <param name="command"></param>
        private void ShowImage(ImageEventArgs e)
        {
            //Common.Util.Notify("ShowImage..."+ e.CameraIndex.ToString());
            Util.writelogsss("2d相机ShowImage运行:" + e.CameraIndex.ToString());
            //int idxx = imageData.Command - Command.拍照位置1 + imageData.CameraIndex - 1;

            int idxx = e.Command - Command.拍照位置1 + e.CameraIndex -1;
            {
                if (e.CameraImage != null && e.CameraImage.IsInitialized())
                {
                    string cameraInfo = CameraManger.CameraDic[e.CameraIndex].GetCameraAcqInfo();
                    CameraShowUnitDic[idxx].HWndUnit.CameraMessage = string.Format(
                       "相机{0} {1}", idxx, cameraInfo);

                    if (CurrentImgArrary[idxx - 1] != null && CurrentImgArrary[idxx - 1].IsInitialized())
                    {
                        CurrentImgArrary[idxx - 1].Dispose();
                    }

                    //if(EasyMath.hMap.IsInitialized())
                    //{
                    //    CurrentImgArrary[e.CameraIndex - 1] = e.CameraImage.MapImage(EasyMath.hMap);

                    //}
                    //else
                    //e.CameraImage = e.CameraImage.MedianImage("circle", 4, "mirrored");
                    {
                        CurrentImgArrary[idxx - 1] = e.CameraImage;
                    }

                    //显示图像
                    HWndCtrl hWndCtrl = CameraShowUnitDic[idxx].HWndUnit.HWndCtrl;

                    hWndCtrl.ClearList();
                    hWndCtrl.AddIconicVar(e.CameraImage);
                    hWndCtrl.Repaint();
                }

                if (e.Command >=Command.拍照位置1)
                {
                    ////运行模式b
                    //if(e.CameraIndex>3)
                    //{
                    //    RunningImage2(e, bIsTestMode);

                    //}
                    //else
                    {
                        RunningImage(e, bIsTestMode);
                    }
                    //RunningImage(e, bIsTestMode);
                }

                if (e.Command == Command.Test && StatusManger.Instance.RuningStatus != RuningStatus.系统异常)
                {
                    //运行模式
                    //if (e.CameraIndex > 3)
                    //{
                    //    RunningImage2(e, false);

                    //}
                    //else
                    {
                        RunningImage(e, false);
                    }

                    //RunningImage(e, false);
                }
                else if (e.Command == Command.Video && ( bVideoTest[e.CameraIndex-1]|| (btnTestContinus.Text == "连续测试中") ) )
                {
                    //视频模式
                    RunningImage(e, bVideoTest[e.CameraIndex - 1] ? false:true);
                }

                else if (((e.Command == Command.OnShot) || (e.Command == Command.Calib)) && StatusManger.Instance.RuningStatus != RuningStatus.系统异常)
                {
                    //标定模式
                    RunningImage(e, true);      
                }
                else
                {
                    //显示完成后如果没有其他处理就直接知识可以再次接受图像
                    dealMREventArray[idxx - 1].Set();
                }
            }
            Util.writelogsss("2d相机ShowImage运行over:" + e.CameraIndex.ToString());

        }

        private void ShowImage2(ImageEventArgs e)
        {
            //Common.Util.Notify("ShowImage..."+ e.CameraIndex.ToString());
            Util.writelogsss("2d相机ShowImage2运行:" + e.CameraIndex.ToString());

            int idxx = e.Command - Command.拍照位置1 + e.CameraIndex;
            {
                if (e.CameraImage != null && e.CameraImage.IsInitialized())
                {
                    string cameraInfo = CameraManger.CameraDic[e.CameraIndex].GetCameraAcqInfo();
                    CameraShowUnitDic[idxx].HWndUnit.CameraMessage = string.Format(
                       "相机{0} {1}", idxx, cameraInfo);

                    if (CurrentImgArrary[idxx - 1] != null && CurrentImgArrary[idxx - 1].IsInitialized())
                    {
                        CurrentImgArrary[idxx - 1].Dispose();
                    }

                    //if(EasyMath.hMap.IsInitialized())
                    //{
                    //    CurrentImgArrary[e.CameraIndex - 1] = e.CameraImage.MapImage(EasyMath.hMap);

                    //}
                    //else
                    //e.CameraImage = e.CameraImage.MedianImage("circle", 4, "mirrored");
                    {
                        CurrentImgArrary[idxx - 1] = e.CameraImage;
                    }

                    //显示图像
                    HWndCtrl hWndCtrl = CameraShowUnitDic[idxx].HWndUnit.HWndCtrl;

                    hWndCtrl.ClearList();
                    hWndCtrl.AddIconicVar(e.CameraImage);
                    hWndCtrl.Repaint();
                }

                if (e.Command >= Command.拍照位置1)
                {
                    ////运行模式b

                    //if (e.CameraIndex > 3)
                    //{
                    //    RunningImage2(e, bIsTestMode);

                    //}
                    //else
                    {
                        RunningImage(e, bIsTestMode);
                    }
                    //RunningImage(e, bIsTestMode);
                }

                if (e.Command == Command.Test && StatusManger.Instance.RuningStatus != RuningStatus.系统异常)
                {
                    ////运行模式
                    //if (e.CameraIndex > 3)
                    //{
                    //    RunningImage2(e, false);

                    //}
                    //else
                    {
                        RunningImage(e, false);
                    }

                    //RunningImage(e, false);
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
                    dealMREventArray[idxx - 1].Set();
                }
            }
            Util.writelogsss("2d相机ShowImage运行over:" + e.CameraIndex.ToString());

        }
        #region 通知消息显示

        private delegate void SetNotifyMessageDelegate(string message,bool bRed);
        /// <summary>显示来自通信处理的消息</summary>
        /// <param name="message">要显示的消息</param>
        private void SetNotifyMessage(string message,bool bRed = false)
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

            if(bRed)
            {
                int nn = dataGridViewMessage.CurrentCell.RowIndex;
                if (nn + 1 < rows.Count)
                {
                    dataGridViewMessage.Rows[nn + 1].DefaultCellStyle.ForeColor = Color.OrangeRed;
                }
            }
            if(rows.Count>0)
                dataGridViewMessage.CurrentCell = this.dataGridViewMessage.Rows[rows.Count - 1].Cells[0];
        }

        private delegate void SetNotifyNGMessageDelegate(string message, bool bRed);

        private void SetNotifyMessageNG(string message, bool bRed = true)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new SetNotifyNGMessageDelegate(SetNotifyMessageNG), new object[] { message, bRed });
                return;
            }
            DataGridViewRowCollection rows = dataGridViewMessage2.Rows;

            // 1行追加+
            rows.Add();

            // 最終行
            DataGridViewCellCollection cells = rows[rows.Count - 1].Cells;

            cells["columnDateTime1"].Value = DateTime.Now.ToString("HH:mm:ss:fff");
            cells["columnMessage1"].Value = message;

            // 指定件数を超過したら先頭行を削除
            if (rows.Count > 1000)
            {
                rows.RemoveAt(0);
            }

            if (bRed)
            {
                int nn = dataGridViewMessage2.CurrentCell.RowIndex;
                if (nn + 1 < rows.Count)
                {
                    dataGridViewMessage2.Rows[nn + 1].DefaultCellStyle.ForeColor = Color.OrangeRed;
                }
            }
            if (rows.Count > 0)
                dataGridViewMessage2.CurrentCell = this.dataGridViewMessage2.Rows[rows.Count - 1].Cells[0];
        }

        #endregion

        private void button5_Click_1(object sender, EventArgs e)
        {
            dataGridViewMessage.Rows.Clear();
        }

        public void LoginSetting(bool isLogin)
        {
            this.groupBoxUserSetting.Enabled = isLogin;
            this.button1.Enabled = isLogin;
            this.button9.Enabled = isLogin;
            this.btnDeleteResult.Enabled = isLogin;
            //this.btnRun.Enabled = isLogin;
            this.btn_quit.Enabled = isLogin;
            this.panelDgvTools.Enabled = isLogin;
            mainframe.设置ToolStripMenuItem.Enabled = isLogin;
            mainframe.文件ToolStripMenuItem.Enabled = isLogin;
            mainframe.button_save_file.Enabled = isLogin;
            mainframe.button_camera_set.Enabled = isLogin;
            mainframe.button_open_file.Enabled = isLogin;

            //this.panel1.Enabled = isLogin;
            //this.panel2.Enabled = isLogin;
            //this.tableLayoutPanel1.Enabled = isLogin;
            this.tabControl1.Enabled = true;
            //this.tabControl1.Enabled = isLogin;
            StatusManger.Instance.IsLogin = isLogin;

            if (StatusManger.Instance.IsChecker)
            {
                button5.Enabled = true;
            }
            else
            {
                button5.Enabled = false;
                //MesEnable = false;
                //button5.Text = "离线模式";
                //button5.BackColor = Color.Gold;
            }
            if (!isLogin)
            {
                button5.Enabled = false;
            }

        }
        private void LoadProject()
        {
            try
            {
                //txtCurrentProjectPath.Text = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                Util.writelogsss("ProjectPath:" + UserSetting.Instance.ProjectPath);
                string therap= "project";
                int ctt = UserSetting.Instance.ProjectPath.IndexOf(therap);
                string thepathee = UserSetting.Instance.ProjectPath.Remove(ctt + 8);
                Util.writelogsss("thepathee:" + thepathee);

                //ToolBase.LoadParameter();
                InitResultTablte();
                foreach (var item in CameraManger.CameraDic)
                {
                    Tools.CameraPram cameraPram = Tools.ToolsFactory.GetCameraPram(item.Key);

                    //List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(cameraSelect.CameraIndex);

                    //item.Value.ShuterCur = cameraPram.Shutter;
                    //item.Value.GainCur = cameraPram.Gain;
                    item.Value.TriggerDelayAbs = cameraPram.TriggerDelayAbs;
                    item.Value.LineDebouncerTimeAbs = cameraPram.LineDebouncerTimeAbs;
                    item.Value.OutLineTime = cameraPram.OutLineTime;
                    item.Value.ImageAngle = cameraPram.ImageAngle;
                    item.Value.UseFlag = cameraPram.UseFlag;
                    Thread.Sleep(10);
                }

                //ToolsFactory.GtPos.Glass2MoWidth = -13.5;
                //ToolsFactory.GtPos.Glass2MoHeight = 77.5;
                //IniStatus.Keyenceprj2 = "0001";

                //try
                //{


                //    string iniPath = Environment.CurrentDirectory + "\\JobFiles" + "\\" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".ini";



                //    IniStatus.Keyenceprj1 = INIOperation.INIGetStringValue(iniPath, "pppp", "pointprj1", null);
                //    IniStatus.Keyenceprj2 = INIOperation.INIGetStringValue(iniPath, "pppp", "pointprj2", null);
                //    if(IniStatus.Keyenceprj1.Length<2)
                //    {
                //        IniStatus.Keyenceprj1 = "0000";

                //    }
                //    if (IniStatus.Keyenceprj2.Length < 2)
                //    {
                //        IniStatus.Keyenceprj2 = "0001";

                //    }
                //}
                //catch (Exception ex)
                //{

                //    Util.writelogsss(ex.Message);

                //}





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
                //ng_count3d = IniStatus.thengnum3d;
                //ng_count2d = IniStatus.thengnum2d;
                //ok_count = IniStatus.theoknum;
                ng_2d = IniStatus.thengnum2d;
                ng_3d = IniStatus.thengnum3d;
                //if(IniStatus.thengnum2d> IniStatus.thetpcount)
                //{
                //    count_2d = IniStatus.thengnum2d;

                //}
                //else
                //{
                //    count_2d = IniStatus.thetpcount;

                //}
                //if (IniStatus.thengnum3d > IniStatus.thezkcount)
                //{
                //    count_3d = IniStatus.thengnum3d;

                //}
                //else
                //{
                //    count_3d = IniStatus.thezkcount;

                //}


                count_3d = IniStatus.thetpcount;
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
                //Common.Util.writelogsss(ex.Message);
                StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                Common.Util.Notify("项目加载异常--"+ex.Message);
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
                Common.Util.writelogsss(ex.Message);
                StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                Common.Util.Notify("plc通信异常");
            }

            UserSetting.Instance.SaveSetting();
        }

        public string GetMACAddress()
        {
            string MoAddress = "";
            ManagementObjectSearcher query = new ManagementObjectSearcher("select * from Win32_NetworkAdapterConfiguration");
            ManagementObjectCollection querylist = query.Get();
            foreach (ManagementObject mo in querylist)
            {
                if (mo["IPEnabled"].ToString() == "True")
                {
                    MoAddress = mo["MacAddress"].ToString();
                }
            }
            return MoAddress;
        }
        private void InitResultTablte()
        {
            dtResult.Columns.Clear();
            //dtResult.Columns.Add("相机", typeof(string));

            dtResult.Columns.Add("总数", typeof(string));
            dtResult.Columns.Add("3D不良", typeof(string));
            dtResult.Columns.Add("3D良率", typeof(string));
            dtResult.Columns.Add("OK", typeof(string));
            dtResult.Columns.Add("2D不良", typeof(string));
            dtResult.Columns.Add("2D良率", typeof(string));

            dtResultShow = dtResult.Clone();
            dtResultShow.Rows.Clear();
            //for (int i = 0; i < IniStatus.Instance.CamearCount; i++)
            {
                DataRow dr = dtResultShow.NewRow();
                dr["总数"] = 0;
                dr["3D不良"] = 0;
                dr["3D良率"] = 0;
                dr["OK"] = 0;
                dr["2D不良"] = 0;
                dr["2D良率"] = 0;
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
            dgvResultShow.Columns[2].Frozen = true;

            dgvResultShow.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResultShow.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
            dgvResultShow.Columns[3].Frozen = true;

            dgvResultShow.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResultShow.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
            dgvResultShow.Columns[4].Frozen = true;

            dgvResultShow.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResultShow.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
            dgvResultShow.Columns[5].Frozen = true;

            dgvResultShow.Columns[0].Width = 70;
            dgvResultShow.Columns[1].Width = 70;
            dgvResultShow.Columns[2].Width = 70;
            dgvResultShow.Columns[3].Width = 70;
            dgvResultShow.Columns[4].Width = 70;
            dgvResultShow.Columns[5].Width = 70;

        }
        private void InitPointTablte()
        {
            try
            {
                //根据Header和所有单元格的内容自动调整行的高度
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                //添加三列
                for (int i = 0; i < 3; i++)
                {
                    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn());
                    dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;  //设置所有列自适应宽度
                }
                //三列的标题
                dataGridView1.Columns[0].HeaderText = "序号";
                dataGridView1.Columns[1].HeaderText = "不良项";
                dataGridView1.Columns[2].HeaderText = "数量";
                //设置对齐方式和字体
                dataGridView1.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Font = new Font("宋体", 11);

                //string[] thepp1 = IniStatus.pointini1.Split(',');
                //string[] thepp2 = IniStatus.pointini2.Split(',');


                for (int i = 0; i < 10; i++)
                {
                    int index = this.dataGridView1.Rows.Add();
                    //this.dataGridView1.Rows[index].Cells[0].Value = index + 1;
                    //this.dataGridView1.Rows[index].Cells[1].Value = thepp1[i + 1];
                    //this.dataGridView1.Rows[index].Cells[2].Value = thepp2[i + 1];
                    //thepoints1[i] = int.Parse(thepp1[i + 1]);
                    //thepoints2[i] = int.Parse(thepp2[i + 1]);

                }
            }
            catch(Exception ex)
            {
                Util.writelogsss("初始化点位统计失败：" + ex.Message);
                SetNotifyMessage("初始化点位统计失败：" + ex.Message);
            }





        }
        private void UploadECCInvoice_Intranet222(string path_ECCInvoice, string codes,string imagename)
        {
            //string destinationFile = @"E:\test\DL180226H012.pdf";//要上传的文件
            string destinationFile = path_ECCInvoice;//要上传的文件
            DateTime dt1 = DateTime.Now;

            bool status = false;
            //连接  
            //string serverFolder = @"ftp://192.168.90.80/K8X/"+ dt1.ToString("yyyyMMdd")+"/";
            //string PWD = "123";//kingdee1!
            //string nm = "zl";//kingdee1!
            string serverFolder = @"ftp://" + IniStatus.MesUpLoadPath + dt1.ToString("yyyyMMdd") + "/"+ codes + "/";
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


        }

        private void UploadECCInvoice_Intranet(string path_ECCInvoice, string codes, string imagename)
        {
            //string destinationFile = @"E:\test\DL180226H012.pdf";//要上传的文件
            string destinationFile = path_ECCInvoice;//要上传的文件
            DateTime dt1 = DateTime.Now;

            bool status = false;
            //连接  
            //string serverFolder = @"ftp://192.168.90.80/K8X/"+ dt1.ToString("yyyyMMdd")+"/";
            //string PWD = "123";//kingdee1!
            //string nm = "zl";//kingdee1!
            string serverFolder = @"ftp://" + IniStatus.MesUpLoadPath + dt1.ToString("yyyyMMdd") + "/" + codes + "/";
            string PWD = IniStatus.UpLoadPWD;//kingdee1!
            string nm = IniStatus.UpLoadName;//kingdee1!


            Util.writelogsss("开始上传图片----" + nm + "------" + PWD);

            try
            {
                string datePath = @"ftp://" + IniStatus.MesUpLoadPath + dt1.ToString("yyyyMMdd") + "/";
                if (!FtpDirectoryExists(datePath, nm, PWD))
                {
                    CreateFtpDirectory(datePath, nm, PWD);
                }
                if (!FtpDirectoryExists(serverFolder, nm, PWD))
                {
                    CreateFtpDirectory(serverFolder, nm, PWD);
                }
                //if (serverFolder != thePicPath)
                //{
                //    thePicPath = serverFolder;
                //    FtpWebRequest frq = (FtpWebRequest)(FtpWebRequest.Create(serverFolder));
                //    NetworkCredential fcr = new NetworkCredential(nm, PWD);
                //    FtpWebResponse frp = default(FtpWebResponse);
                //    frq.Credentials = fcr; //认证信息
                //    frq.Method = WebRequestMethods.Ftp.MakeDirectory;
                //    frp = (FtpWebResponse)(frq.GetResponse()); //发送、操作、并返回
                //    frp.Close();

                //}

            }
            catch (Exception ex)
            {
                Util.writelogsss("创建FTP目录失败:" + ex.Message);
                SetNotifyMessage("创建FTP目录失败:" + ex.Message);

            }

            Util.writelogsss("开始上传图片----" + serverFolder + imagename);

            try
            {
                (new Microsoft.VisualBasic.Devices.Computer()).Network.UploadFile(path_ECCInvoice, serverFolder + imagename, nm, PWD, true, 100);
                //(new Microsoft.VisualBasic.Devices.Computer()).Network.DownloadFile(path_ECCInvoice, serverFolder + imagename, nm, PWD, true, 100, true);


            }
            catch (Exception ex)
            {
                Util.writelogsss("上传图片失败:" + ex.Message);
                SetNotifyMessage("上传图片失败:" + ex.Message);

            }


        }
        private bool FtpDirectoryExists(string directoryPath, string username, string password)
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(directoryPath);
                request.Credentials = new NetworkCredential(username, password);
                request.Method = WebRequestMethods.Ftp.ListDirectory; // 尝试列出目录内容

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    return true; // 如果成功，说明目录存在
                }
            }
            catch (WebException ex) when ((ex.Response as FtpWebResponse)?.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
            {
                return false; // 目录不存在
            }
            catch (Exception)
            {
                return false; // 其他错误也视为不存在（或可以抛出异常）
            }
        }

        /// <summary>
        /// 创建FTP目录
        /// </summary>
        private void CreateFtpDirectory(string directoryPath, string username, string password)
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(directoryPath);
                request.Credentials = new NetworkCredential(username, password);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    // 目录创建成功
                }
            }
            catch (WebException ex) when ((ex.Response as FtpWebResponse)?.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
            {
                // 可能是父目录不存在，可以递归创建（但FTP一般不直接支持递归创建）
                Util.writelogsss("无法创建目录"+directoryPath+"，可能需要手动创建父目录:"+ex);


            }
            catch (Exception ex)
            {
                Util.writelogsss($"创建FTP目录失败: {directoryPath}:"+ex);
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
        private void ZipCompression()
        {
            const string zipFilePath = @"..\..\Sample.zip";
            //先看ZipArchive的使用。
            //////创建一个空的压缩文件，使用 ZipArchiveMode.Create 创建参数。
            // 创建 Zip 文件
            using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Create))
            {

            }
            //使用 WinRaR 打开压缩文件，可以看到里面没有文件。

            //通常，在创建的同时，我们就会加入一些文件，下面的例子中，我们将当前的执行程序文件本身加到压缩文件中。
            // 创建并添加被压缩文件
            using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Create))
            {
                System.Reflection.Assembly assemble = System.Reflection.Assembly.GetExecutingAssembly();
                string path = assemble.Location;
                string filename = System.IO.Path.GetFileName(path);

                ZipArchiveEntry readMeEntry = archive.CreateEntry(filename);
                using (System.IO.Stream stream = readMeEntry.Open())
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(path);
                    stream.Write(bytes, 0, bytes.Length);
                }
            }
            //现在，打开压缩文件，可以看到文件已经被压缩进来了。
            //当然，也可以通过程序检查压缩文件的内容了。使用 Read 方式就可以了。
            // 列出压缩压缩文件
            using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Open))
            using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Read))
            {

                foreach (var zipArchiveEntry in archive.Entries)
                    Console.WriteLine(
                        "FullName of the Zip Archive Entry: {0}", zipArchiveEntry.FullName
                    );
            }

            //当然可以从压缩文件中提取被压缩的内容了。
            // 读取其中一个文件的内容
            using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Open))
            using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Read))
            {
                // 解压某个文件
                ZipArchiveEntry entry = archive.GetEntry("ZipArchiveSample.exe");
                Console.WriteLine(entry.Name);
                using (System.IO.Stream stream = entry.Open())
                {
                    System.IO.Stream output = new FileStream("http://www.cnblogs.com/ZipArchiveSample.exe", FileMode.Create);
                    int b = -1;
                    while ((b = stream.ReadByte()) != -1)
                    {
                        output.WriteByte((byte)b);
                    }
                    output.Close();
                }

            }

            //在压缩文件已经创建之后，还可以打开它，继续添加文件，这就称为更新了，使用 Update 模式。
            // 向现有的压缩文件中添加文件
            using (FileStream zipFileToOpen = new FileStream(zipFilePath, FileMode.Open))
            using (ZipArchive archive = new ZipArchive(zipFileToOpen, ZipArchiveMode.Update))
            {
                // 这里添加当前正在执行的程序文件本身
                System.Reflection.Assembly assemble = System.Reflection.Assembly.GetExecutingAssembly();
                string path = assemble.Location;
                string filename = System.IO.Path.GetFileName(path);

                ZipArchiveEntry readMeEntry = archive.CreateEntry(filename);
                using (System.IO.Stream stream = readMeEntry.Open())
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(path);
                    stream.Write(bytes, 0, bytes.Length);
                }

                foreach (var zipArchiveEntry in archive.Entries)
                    Console.WriteLine(
                        "FullName of the Zip Archive Entry: {0}", zipArchiveEntry.FullName
                    );
            }
            //现在压缩文件中又增加了一个，这可以一个怪异的文件，同一个文件被在压缩文件中添加了两次！


            //除了上边的基本方法之外，还有一些简单的使用方法。这涉及到另外一个类：ZipFile。
            //////创建空压缩文件
            // 删除压缩文件
            System.IO.File.Delete(zipFilePath);

            // 使用 ZipFile 的静态方法创建压缩文件，要保证文件没有存在
            using (ZipArchive zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
            {
            }


            //直接添加一个文件的方法。直接使用 CreateEntryFromFile 就可以了

            System.IO.File.Delete(zipFilePath);

            // 使用 CreateEntryFromFile 方法添加文件
            // 使用 ZipFile 的静态方法创建压缩文件
            using (ZipArchive zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
            {
                System.Reflection.Assembly assemble = System.Reflection.Assembly.GetExecutingAssembly();
                string path = assemble.Location;
                string filename = System.IO.Path.GetFileName(path);

                zipArchive.CreateEntryFromFile(path, filename);
            }

            //将压缩文件解压到指定的目录中。
            // 解压文件
            ZipFile.ExtractToDirectory(zipFilePath, "../..");
            //还可以直接将一个目录中所有的文件都压缩到一个压缩文件中。
            // 压缩指定目录中所有文件
            System.IO.File.Delete(zipFilePath);
            ZipFile.CreateFromDirectory(".", zipFilePath);



        }
        /// <summary>
        /// 
        /// </summary>
        private int DoSendCCDData2Inovance(int ccdIdx, int x, int  y, int r)
        {
            int nret = -1;
            int idx = 0;
            if (3 == ccdIdx || 4 == ccdIdx)//3,4号相机InvocModbus索引号为1
                idx = 1;

            if(1 == ccdIdx || 3==ccdIdx)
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


        bool[] bCCDIsUsed = new bool[12];
        Stopwatch watchCCDOneShotTm = new Stopwatch();
        public void OnReceveModBusDataProc(object sender, ModbusEventArgs e)
        {
            int cmd = e.modcmd;//拍照的序号eg:1,2,3
            int addr = e.nStartAddr;
            SetNotifyMessage("PLC 2Drecv :" + cmd.ToString());
            //plcFrm.sendstHCsj(1216, 2);
            Util.writelogsss("PLC 2Drecv :" + cmd.ToString());


            beTest = false;

            if (1 == cmd|| 2 == cmd)
            {
                SetNotifyMessage("开始2D相机通道拍照:"+ cmd.ToString());
                Util.writelogsss("开始2D相机通道拍照:" + cmd.ToString());
                getPLCcode();
                Thread.Sleep(50);
                plcFrm.sendstHCsj(4040, 0);
                try
                {
                    if (CameraManger.CameraDic.Count > 0)
                    {
                        //int i = 3;
                        for (int i = 1; i < 2; i++)
                        {
                            //bCCDIsUsed[i] = false;
                            if (0 == i)
                            {
                                //g_bFinalIsOk = g_bIsOk[i] = true;
                                //bShowResult = false;
                                //foreach (var item in ToolsFactory.ToolsDic[i + 1])
                                //{
                                //    item.IsRuned = false;
                                //}
                            }


                            //g_bFinalIsOk = g_bIsOk[2] = true;
                            bShowResult = false;
                            foreach (var item in ToolsFactory.ToolsDic[i + 1])
                            {
                                item.IsRuned = false;
                            }
                            lock(lockCamera2D)
                            {
                                //g_bIsOk[i] = true;
                                //bCCDIsUsed[i] = true;
                                SetNotifyMessage("开始获取2D相机拍照参数！");

                                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i+1);
                                //Util.writelogsss("2d取相----:"+i.ToString());
                                double exps00 = 5000;
                                exps00 = double.Parse(IniStatus.Expos[cmd - 1]);
                                CameraManger.CameraDic[i + 1].ShuterCur = (long)exps00;
                                //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[i].Shutter;

                                //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[i].Gain;
                                //CameraManger.CameraDic[i + 1].ImageAngle = listCameraPram[i].ImageAngle;

                                //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                                CameraManger.CameraDic[i+1].OneShot(Command.拍照位置1+ cmd -1);
                                ////break;
                                Thread.Sleep(300);
                                Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set00");
                            }



                        }
                    }
                    else SetNotifyMessage("无可用的相机", true);
                }
                catch (Exception ex)
                {
                    //Common.Util.writelogsss(ex.Message);
                    Util.writelogsss(ex.Message);

                    //StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                    Util.writelogsss("2d取相异常");
                }
                int num = 21;
                Thread.Sleep(200);
                Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set01");

                plcFrm.sendstHCsj(4041, cmd);



                Thread.Sleep(150);


                //plcFrm.sendstHCsj(1228, num);




                plcFrm.hReceiveDataEvent2D.Set();
                Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set");
                //plcFrm.sendstHCsj("D0100201002", num);
                //plcFrm.sendstHCsj("D0100201002", num);

                Thread.Sleep(50);


            }
            if (3 == cmd || 4 == cmd)
            {
                SetNotifyMessage("开始2D相机通道拍照:" + cmd.ToString());
                Util.writelogsss("开始2D相机通道拍照:" + cmd.ToString());
                getPLCcode();
                Thread.Sleep(50);
                plcFrm.sendstHCsj(4040, 0);
                try
                {
                    if (CameraManger.CameraDic.Count > 0)
                    {
                        //int i = 3;
                        for (int i = 1; i < 2; i++)
                        {
                            //bCCDIsUsed[i] = false;
                            if (0 == i)
                            {
                                //g_bFinalIsOk = g_bIsOk[i] = true;
                                //bShowResult = false;
                                //foreach (var item in ToolsFactory.ToolsDic[i + 1])
                                //{
                                //    item.IsRuned = false;
                                //}
                            }


                            //g_bFinalIsOk = g_bIsOk[2] = true;
                            bShowResult = false;
                            foreach (var item in ToolsFactory.ToolsDic[i + 1])
                            {
                                item.IsRuned = false;
                            }
                            lock (lockCamera2D)
                            {
                                //g_bIsOk[i] = true;
                                //bCCDIsUsed[i] = true;
                                SetNotifyMessage("开始获取2D相机拍照参数！");

                                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);
                                //Util.writelogsss("2d取相----:"+i.ToString());
                                double exps00 = 5000;
                                exps00 = double.Parse(IniStatus.Expos[cmd - 1]);
                                CameraManger.CameraDic[i + 1].ShuterCur = (long)exps00;
                                //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[i].Shutter;
                                //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[i].Gain;
                                //CameraManger.CameraDic[i + 1].ImageAngle = listCameraPram[i].ImageAngle;

                                //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                                CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + cmd + 1);
                                ////break;
                                Thread.Sleep(300);
                                Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set00");
                            }



                        }
                    }
                    else SetNotifyMessage("无可用的相机", true);
                }
                catch (Exception ex)
                {
                    //Common.Util.writelogsss(ex.Message);
                    Util.writelogsss(ex.Message);

                    //StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                    Util.writelogsss("2d取相异常");
                }
                int num = 21;
                Thread.Sleep(200);
                Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set01");

                plcFrm.sendstHCsj(4041, cmd);



                Thread.Sleep(150);


                //plcFrm.sendstHCsj(1228, num);




                plcFrm.hReceiveDataEvent2D.Set();
                Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set");
                //plcFrm.sendstHCsj("D0100201002", num);
                //plcFrm.sendstHCsj("D0100201002", num);

                Thread.Sleep(50);


            }

        }
        public void OnReceveModBusDataProc2(object sender, ModbusEventArgs e)
        {
            int cmd = e.modcmd;//拍照的序号eg:1,2,3
            int addr = e.nStartAddr;
            SetNotifyMessage("PLC Code recv :" + cmd.ToString());
            //plcFrm.sendstHCsj(1216, 2);
            Util.writelogsss("PLC Code recv :" + cmd.ToString());
            //if(!g_bFinalIsOk1)
            //{
            //    Util.writelogsss("-------------------------------------hReceiveResult2D2.WaitOne(-1)----------------------------------");

            //    hReceiveResult2D2.WaitOne(-1);
            //    Util.writelogsss("-------------------------------------hReceiveResult2D2.WaitOne(0)----------------------------------");

            //}
            beTest = false;

            if (1 == cmd)
            {
                plcFrm.sendstHCsj(4046, 0);

                SetNotifyMessage("开始扫码拍照！");
                Util.writelogsss("开始扫码拍照！");

                try
                {
                    if(IniStatus.CodeModel == "MSK")
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            SendData(serialPorts[i], "T");

                        }
                    }
                    if (IniStatus.CodeModel == "HK")
                    {
                        for (int i = 0; i < 1; i++)
                        {
                            SendSocket(clientSockets[i], i+1);
                            SetNotifyMessage("读码器" + (i+1).ToString() + "获取条码：" + theCode[i]);

                        }
                    }
                    //plcFrm.sendstHCsj(1216, 1);
                    if(theCodere[0] == 1)
                    {
                        plcFrm.sendstHCsj(4048, 11);

                    }
                    else
                    {
                        plcFrm.sendstHCsj(4048, 10);

                    }

                    //Thread.Sleep(200);
                    //string theree = theCodere[0].ToString()+ theCodere[1].ToString() + theCodere[2].ToString() + theCodere[3].ToString();
                    //int sendre=int.Parse(theree);
                    //plcFrm.sendstHCsj(1227, sendre);
                }
                catch (Exception ex)
                {
                    //Common.Util.writelogsss(ex.Message);
                    Util.writelogsss(ex.Message);

                    //StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                    Util.writelogsss("2d取相异常");
                }
                int num = 11;
                Thread.Sleep(50);


                //plcFrm.sendstHCsj(1227, 2222);

                //plcFrm.sendstHCsj(1218, num);




                plcFrm.hReceiveDataEvent2D2.Set();
                Util.writelogsss("plcFrm.hReceiveDataEvent2D2.Set");
                //plcFrm.sendstHCsj("D0100201002", num);
                //plcFrm.sendstHCsj("D0100201002", num);

                Thread.Sleep(50);


            }


        }


        public void OnReceveModBusDataProc2d2(object sender, ModbusEventArgs e)
        {
            int cmd = e.modcmd;//拍照的序号eg:1,2,3
            int addr = e.nStartAddr;
            //SetNotifyMessage("PLC recv2430 :" + cmd.ToString());
            //Util.writelogsss("PLC recv2430 :" + cmd.ToString());

            //plcFrm.sendstHCsj(1216, 2);
            beTest = false;

            if (1 == cmd)
            {

                SetNotifyMessage("收到d1204的信号1！");
                Util.writelogsss("收到d1204的信号1！");

                try
                {
                    Util.writelogsss("设备刚复位！");

                    dicMesSN2.Clear();
                    dicMesSN.Clear();
                    listMesSN.Clear();

                    MessageBox.Show("设备已复位，请重启软件！若已重启请继续。");

                    Thread.Sleep(1000);
                    //plcFrm.sendstHCsj(1204, 2);


                    //SoundPlayer soundp = new SoundPlayer("pass.wav");
                    //soundp.Play();
                }
                catch (Exception ex)
                {
                    Common.Util.writelogsss(ex.Message);
                    //StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                    //Common.Util.Notify("播报异常");
                }
                //int num = 1;
                Thread.Sleep(30);



            }


            plcFrm.hReceiveDataEventPLC.Set();
            Util.writelogsss("plcFrm.hReceiveDataEventPLC.Set");

        }

        public void OnReceveModBusDataProc3d2(object sender, ModbusEventArgs e)
        {
            int cmd = e.modcmd;//拍照的序号eg:1,2,3
            int addr = e.nStartAddr;
            SetNotifyMessage("PLC 3Drecv :" + cmd.ToString());
            //plcFrm.sendstHCsj(1216, 2);
            Util.writelogsss("PLC 3Drecv :" + cmd.ToString());
            beTest = false;

            try
            {
                if (101 == cmd)
                {
                    int num = 11;
                    //plcFrm.sendstHCsj("D0100001000", num);

                    //plcFrm.sendstHCsj(1206, 1);

                    plcFrm.sendstHCsj(1212, num);
                    Thread.Sleep(50);

                    Util.writelogsss("收到3D拍照信号1");
                    SetNotifyMessage("收到3D拍照信号1");

                    Thread.Sleep(20);
                    IniStatus.the3dnow = 0;
                    if (CameraManger.CameraDic.Count > 0)
                    {
                        for (int i = 1; i < 2; i++)
                        {
                            bCCDIsUsed[i] = false;



                            //g_bFinal3DIsOk = g_bIsOk[i] = true;
                            bShowResult = false;
                            foreach (var item in ToolsFactory.ToolsDic[i + 1])
                            {
                                item.IsRuned = false;
                            }

                            {
                                //g_bIsOk[i] = true;
                                bCCDIsUsed[i] = true;
                                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                                //CameraManger.CameraDic[i].ShuterCur = listCameraPram[0].Shutter;
                                //CameraManger.CameraDic[i].GainCur = listCameraPram[0].Gain;
                                //CameraManger.CameraDic[i].ImageAngle = listCameraPram[0].ImageAngle;

                                //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                                CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + i);
                                ////break;
                            }

                            Thread.Sleep(100);
                        }
                    }
                    else SetNotifyMessage("无可用的相机", true);
                    //plcFrm.sendstHCsj(1206, 1);
                    //Util.writelogsss("收到3D拍照信号1");
                    //SetNotifyMessage("收到3D拍照信号1");
                }
                if (102 == cmd)
                {
                    int num = 12;
                    Thread.Sleep(400);

                    //plcFrm.sendstHCsj("D0100001000", num);
                    //plcFrm.sendstHCsj(1206, 2);
                    Util.writelogsss("PLC recv 3D:" + cmd.ToString());

                    plcFrm.sendstHCsj(1212, num);

                    Util.writelogsss("收到3D拍照信号2");
                    SetNotifyMessage("收到3D拍照信号2");
                    Thread.Sleep(20);
                    IniStatus.the3dnow = 2;

                    if (CameraManger.CameraDic.Count > 0)
                    {
                        for (int i = 1; i < 2; i++)
                        {
                            bCCDIsUsed[1] = false;



                            //g_bFinal3DIsOk = g_bIsOk[i] = true;
                            bShowResult = false;
                            foreach (var item in ToolsFactory.ToolsDic[i + 1])
                            {
                                item.IsRuned = false;
                            }

                            {
                                //g_bIsOk[i] = true;
                                bCCDIsUsed[1] = true;
                                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                                //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[0].Shutter;
                                //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[0].Gain;
                                //CameraManger.CameraDic[i + 1].ImageAngle = listCameraPram[0].ImageAngle;

                                //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                                CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + i+ IniStatus.the3dnow);

                                ////break;
                            }

                            Thread.Sleep(100);
                        }
                    }
                    else SetNotifyMessage("无可用的相机", true);

                }
                if (103 == cmd)
                {
                    int num = 13;
                    Thread.Sleep(300);

                    //plcFrm.sendstHCsj("D0100001000", num);
                    //plcFrm.sendstHCsj(1212, 13);
                    Util.writelogsss("收到3D拍照信号3");
                    plcFrm.sendstHCsj(1212, num);

                    Thread.Sleep(50);
                    if (CameraManger.CameraDic.Count > 0)
                    {
                        for (int i = 1; i < 2; i++)
                        {
                            bCCDIsUsed[1] = false;



                            //g_bFinal3DIsOk = g_bIsOk[i] = true;
                            bShowResult = false;
                            foreach (var item in ToolsFactory.ToolsDic[i + 1])
                            {
                                item.IsRuned = false;
                            }

                            {
                                //g_bIsOk[i] = true;
                                bCCDIsUsed[1] = true;
                                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                                //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[0].Shutter;
                                //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[0].Gain;
                                //CameraManger.CameraDic[i + 1].ImageAngle = listCameraPram[0].ImageAngle;

                                //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                                CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置3 + i);
                                ////break;
                            }

                            //Thread.Sleep(1000);
                        }
                    }
                    else SetNotifyMessage("无可用的相机", true);

                }
            }
            catch (Exception ex)
            {
                //Util.Notify(text2 + e.Message, true);
                Util.writelogsss("3D-plcFrm:" + ex.Message);
                plcFrm.hReceiveDataEvent.Set();
                Util.writelogsss("plcFrm.hReceiveDataEvent.Set");
                //Global.Log.Write(text2 + e.Message);
            }
            

        }
        public void OnReceveModBusDataProc3d(object sender, ModbusEventArgs e)
        {
            int cmd = e.modcmd;//拍照的序号eg:1,2,3
            int addr = e.nStartAddr;
            SetNotifyMessage("PLC 3Drecv :" + cmd.ToString());
            //plcFrm.sendstHCsj(1216, 2);
            Util.writelogsss("PLC 3Drecv :" + cmd.ToString());
            beTest = false;

            try
            {
                if (1 == cmd)
                {

                    getPLCcode();

                    int num = 21;
                    //plcFrm.sendstHCsj("D0100001000", num);

                    //plcFrm.sendstHCsj(1206, 1);
                    //if (IniStatus.GrabPPNum > 0)
                    //{
                    //    runkeyence = 1;
                    //    bkg_ThrreD.RunWorkerAsync();                 //3D检测后台运行线程
                    //}

                    //pppcommand = true;

                    Thread.Sleep(200);
                    plcFrm.sendstHCsj(4044, 1);

                    //Read3DPara(Application.StartupPath + "\\Configs\\Short.ssp");

                    Thread.Sleep(50);
                    plcFrm.sendstHCsj(4043, 0);

                    Util.writelogsss("收到3D拍照信号1");
                    SetNotifyMessage("收到3D拍照信号1");

                    //KeyenceThread1 = new Thread(new ParameterizedThreadStart(SendKeyence1));
                    //KeyenceThread1.IsBackground = true;
                    //KeyenceThread1.Start();

                    IniStatus.the3dnow = 0;
                    if (CameraManger.CameraDic.Count > 0)
                    {


                        for (int i = 0; i < 1; i++)
                        {
                            bCCDIsUsed[i] = false;



                            //g_bFinal3DIsOk = g_bIsOk[i] = true;
                            bShowResult = false;
                            foreach (var item in ToolsFactory.ToolsDic[i + 3])
                            {
                                item.IsRuned = false;
                            }

                            {
                                //g_bIsOk[i] = true;
                                bCCDIsUsed[i] = true;
                                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                                //CameraManger.CameraDic[i].ShuterCur = listCameraPram[0].Shutter;
                                //CameraManger.CameraDic[i].GainCur = listCameraPram[0].Gain;
                                //CameraManger.CameraDic[i].ImageAngle = listCameraPram[0].ImageAngle;

                                //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                                CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + i + 2);
                                ////break;
                            }
                            
                            Thread.Sleep(100);
                        }
                    }
                    else SetNotifyMessage("无可用的相机", true);
                    //plcFrm.sendstHCsj(1206, 1);
                    //Util.writelogsss("收到3D拍照信号1");
                    //SetNotifyMessage("收到3D拍照信号1");
                }
                if (2 == cmd)
                {
                    int num = 22;
                    Thread.Sleep(300);

                    //plcFrm.sendstHCsj("D0100001000", num);
                    //plcFrm.sendstHCsj(1206, 2);
                    IniStatus.the3dnow = 2;
                    //if (IniStatus.GrabPPNum == 2)
                    //{
                    //    //KeyenceThread2 = new Thread(new ParameterizedThreadStart(SendKeyence2));
                    //    //KeyenceThread2.IsBackground = true;
                    //    //KeyenceThread2.Start();


                    //    runkeyence = 2;
                    //    bkg_ThrreD.RunWorkerAsync();                 //3D检测后台运行线程
                    //    //pppcommand = true;

                    //}
                    Thread.Sleep(200);

                    Util.writelogsss("PLC recv 3D:" + cmd.ToString());

                    plcFrm.sendstHCsj(4044, 2);
                    //plcFrm.sendstHCsj(4043, 0);

                    Util.writelogsss("收到3D拍照信号2");
                    SetNotifyMessage("收到3D拍照信号2");
                    Thread.Sleep(50);
                    plcFrm.sendstHCsj(4043, 0);




                    if (CameraManger.CameraDic.Count > 0)
                    {
                        for (int i = 0; i < 1; i++)
                        {
                            bCCDIsUsed[i+1] = false;



                            //g_bFinal3DIsOk = g_bIsOk[i] = true;
                            bShowResult = false;
                            foreach (var item in ToolsFactory.ToolsDic[i + 4])
                            {
                                item.IsRuned = false;
                            }

                            {
                                //g_bIsOk[i] = true;
                                bCCDIsUsed[i+1] = true;
                                List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                                //CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[0].Shutter;
                                //CameraManger.CameraDic[i + 1].GainCur = listCameraPram[0].Gain;
                                //CameraManger.CameraDic[i + 1].ImageAngle = listCameraPram[0].ImageAngle;

                                //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                                //CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + i + IniStatus.the3dnow);
                                CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + 3+ i);

                                ////break;
                            }

                            Thread.Sleep(100);
                        }
                    }
                    else SetNotifyMessage("无可用的相机", true);

                }

            }
            catch (Exception ex)
            {
                //Util.Notify(text2 + e.Message, true);
                Util.writelogsss("3D-plcFrm:" + ex.Message);
                plcFrm.hReceiveDataEvent.Set();
                Util.writelogsss("plcFrm.hReceiveDataEvent.Set");
                //Global.Log.Write(text2 + e.Message);
            }


        }
        private string Post(string methodName, string jsonParas)
        {
            try
            {
                //string _ErpUrl = "http://192.168.1.105:8080/api/warehouseManagement/stereo";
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
                Util.writelogsss("POST异常：" + ex.Message);
                return "post异常";

            }

        }

        private bool DoSendCCDResult2Inovance(int ccdIdx, bool isOk, int ccdflag = 0)
        {
            //if (3 == ccdIdx)
            //{
            //    bCCDIsRuned[2] = true;
            //    //Util.writelogsss("bCCDIsRuned[2]......true");

            //}
            //if (4 == ccdIdx)
            //{
            //    bCCDIsRuned[3] = true;
            //    //Util.writelogsss("bCCDIsRuned[3]......true");

            //}
            if (1 == ccdIdx)
            {
                bCCDIsRuned[0] = true;
                //Util.writelogsss("bCCDIsRuned[4]......true");

            }
            if (2 == ccdIdx)
            {
                bCCDIsRuned[1] = true;
                //Util.writelogsss("bCCDIsRuned[5]......true");

            }
            if (5 == ccdIdx)
            {
                bCCDIsRuned[4] = true;
                //Util.writelogsss("bCCDIsRuned[4]......true");

            }
            if (6 == ccdIdx)
            {
                bCCDIsRuned[5] = true;
                //Util.writelogsss("bCCDIsRuned[5]......true");

            }
            //if (3 == ccdIdx)
            //{
            //    bCCDIsRuned[2] = true;
            //    //Util.writelogsss("bCCDIsRuned[4]......true");

            //}
            //if (4 == ccdIdx)
            //{
            //    bCCDIsRuned[3] = true;
            //    Util.writelogsss("bCCDIsRuned[3].4 == ccdIdx.....true");

            //}
            //if (8 == ccdIdx)
            //{
            //    bCCDIsRuned[7] = true;
            //    //Util.writelogsss("bCCDIsRuned[5]......true");

            //}








            //if (bCCDIsRuned[2] && bCCDIsRuned[3] && bCCDIsRuned[4] && bCCDIsRuned[5])
            if (bCCDIsRuned[0] && bCCDIsRuned[1] && bCCDIsRuned[4] && bCCDIsRuned[5])
            {
                Util.writelogsss("结果开始综合处理......");
                bCCDIsRuned[0] = bCCDIsRuned[1] = bCCDIsRuned[4] = bCCDIsRuned[5] = false;

                //g_bFinalIsOk = true;

                //the2DIsOk = g_bIsOk[2] && g_bIsOk[3] && g_bIsOk[4] && g_bIsOk[5];
                the2DIsOk = g_bIsOk[0] && g_bIsOk[1] && g_bIsOk[4] && g_bIsOk[5];

                Util.writelogsss("the2DIsOk:"+ the2DIsOk.ToString());

                //if (!the2DIsOk) ng_count2d++;
                //else ng_count++;
                //if (bCCDIsRuned[0] && bCCDIsRuned[1] && bCCDIsRuned[1] && bCCDIsRuned[0])

                //count_3d++;

                //g_bFinalIsOk &= the3DIsOk;
                Util.writelogsss("the3DIsOk:" + the3DIsOk.ToString());

                g_bFinalIsOk1 = the2DIsOk && the3DIsOk;

                isOk = g_bFinalIsOk1;


                //if(!g_bFinalIsOk1)
                //{
                //    ng_3d++;
                //}
                //DgvResultShow();

                SetNotifyMessage(theFirstvalue);
                SetNotifyMessage(theTwovalue);

                Thread.Sleep(50);
                string timesn = DateTime.Now.ToString("HH_mm_ss_fff");
                bool[] the2dsend = new bool[4];
                //string[] sendcode2d = new string[4];
                string sendcodes = theusecode;

                //timesn = the3DCode[0];
                try
                {


                    ////bool re2d = true;


                    //Util.writelogsss("扫描一结果：" + g_bSIIsOk[0].ToString());

                    ////if (the2DIsOk)
                    ////{
                    ////}
                    //if (dicMesSN.ContainsKey(1))
                    //{
                    //    timesn = dicMesSN[1];

                    //    Util.writelogsss("timesn = dicMesSN[1]：" + dicMesSN[1]);

                    //}

                    ////if (dianjian)
                    ////{
                    ////    timesn = DateTime.Now.ToString("HH_mm_ss_fff");
                    ////}


                    //Util.writelogsss("2D二结果：" + g_bIsOk[4].ToString());

                    ////if (g_bIsOk[3] == false)
                    ////{
                    ////    Save2DImage(4);
                    ////}
                    //if (g_bIsOk[4] == false)
                    //{
                    //    //Save2DImage(5);
                    //}

                    for (int i=1;i<3;i++)
                    {
                        theCode[0] = theusecode;
                        if (sendcodes.Length < 7) sendcodes = timesn;
                        Save2DImage(i, sendcodes, g_bIsOk[i-1]);

                    }
                    for (int i = 5; i < 7; i++)
                    {
                        //string sendcodes = theusecode;
                        theCode[0] = theusecode;
                        if (sendcodes.Length < 7) sendcodes = timesn;
                        Save2DImage(i, sendcodes, g_bIsOk[i - 1]);

                    }
                    //Save2DImage(1, timesn, g_bIsOk[0]);

                    ////if (g_bIsOk[5] == false)
                    ////{
                    ////    Save2DImage(6);
                    ////}
                    //Save2DImage(2, timesn, g_bIsOk[1]);
                    //Save2DImage(3, timesn, g_bIsOk[2]);
                    //Save2DImage(4, timesn, g_bIsOk[3]);

                    //count_2d = count_2d + 1;
                    //if ((!the2DIsOk)&&(!beTest)) ng_2d++;

                    //for (int i=0;i<1;i++)
                    //{
                    //    if (the2DIsOk) ng_2d++;
                    //    the2dsend[i] = g_bIsOk[i] && the3dsend[i];
                    //    if(the2dsend[i]) ok_count++;


                    //}

                    //DgvResultShow();
                    //int send1 = the2dsend[0] ? 1 : 2;
                    //int send2 = the2dsend[1] ? 1 : 2;
                    //int send3 = the2dsend[2] ? 1 : 2;
                    //int send4 = the2dsend[3] ? 1 : 2;

                    //string sendvalue = send1.ToString() + send2.ToString() + send3.ToString() + send4.ToString();
                    //int sendvalueint = int.Parse(sendvalue);

                    int sendvalueint = 0;
                    if(the2DIsOk)
                    {
                        sendvalueint = 11;
                    }
                    else
                    {
                        sendvalueint = 10;

                    }
                    plcFrm.sendstHCsj(1217, sendvalueint);
                    //plcFrm.sendstHCsj(1228, num);
                    Thread.Sleep(20);

                    Util.writelogsss("2D---D04042：" + sendvalueint.ToString());
                    plcFrm.sendstHCsj(4042, sendvalueint);

                    //plcFrm.sendstHCsj(1229, num);
                    SetNotifyMessage("2D---D04042：" + sendvalueint.ToString());


                    //if (!g_bFinalIsOk1)
                    //{
                    //    if (listNGmsg3Dto.Count > 0)
                    //    {
                    //        for (int i = 0; i < listNGmsg3Dto.Count; i++)
                    //        {
                    //            string ngmsg = timesn + "," + listNGmsg3Dto[i];
                    //            SetNotifyMessageNG(ngmsg);
                    //            string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //            SaveCSVNG(strCSVPathNG, ngmsg, "");

                    //        }

                    //    }
                    //    listNGmsg3Dto.Clear();
                    //}
                    //if (!the2DIsOk)
                    //{
                    //    if (listNGmsg2D1.Count > 0)
                    //    {
                    //        for (int i = 0; i < listNGmsg2D1.Count; i++)
                    //        {
                    //            string ngmsg = timesn + "," + listNGmsg2D1[i];
                    //            SetNotifyMessageNG(ngmsg);
                    //            string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //            SaveCSVNG(strCSVPathNG, ngmsg, "");

                    //        }

                    //    }
                    //    listNGmsg2D1.Clear();
                    //}

                    //if (!KeyenceResult1)
                    //{
                    //    string ngmsg = timesn + "," + "point1" + "," + "点激光1" + "," + "不良9.99";
                    //    SetNotifyMessageNG(ngmsg);
                    //    string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //    SaveCSVNG(strCSVPathNG, ngmsg, "");
                    //}
                    //if (!KeyenceResult2)
                    //{
                    //    string ngmsg = timesn + "," + "point2" + "," + "点激光2" + "," + "不良9.99";
                    //    SetNotifyMessageNG(ngmsg);
                    //    string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //    SaveCSVNG(strCSVPathNG, ngmsg, "");
                    //}




                }
                catch (Exception ex)
                {
                    g_bFinalIsOk = false;

                    //MessageBox.Show("上传失败：" + ex.ToString());
                    Util.writelogsss(ex.ToString());
                    SetNotifyMessage(ex.ToString());
                }

                if (isOk)
                {
                    //hReceiveResult2D2.Set();
                }
                try
                {
                    if (sendcodes.Length > 3)
                    {


                        if (!codesave.Contains(sendcodes))
                        {
                            //count_3d++;

                            if ((!the2DIsOk) && (!beTest))
                            {
                                //ng_3d++;
                                Util.writelogsss("sendcodes：" + sendcodes + "---sendcodes.Length：" + sendcodes.Length.ToString());

                                ng_2d++;

                                //lock (savecodelock)
                                //{
                                //    if (codesave.Count > 300)
                                //    {
                                //        codesave.RemoveAt(0);
                                //    }
                                //    codesave.Add(sendcodes);
                                //    ng_2d++;

                                //    StreamWriter fs = default(StreamWriter);
                                //    fs = new StreamWriter(strPath, true);
                                //    fs.WriteLine(sendcodes);
                                //    //fs.WriteLine(s);


                                //    fs.Flush();
                                //    fs.Close();
                                //}
                            }

                        }
                    }
                    else
                    {
                        //count_3d++;
                        //ng_3d++;

                    }

                }
                catch (Exception ex)
                {
                    Util.writelogsss(ex.Message);
                    SetNotifyMessage(ex.Message);

                }







                //if (g_bFinalIsOk1 && !the2d2result)
                //{
                //    Util.writelogsss("-------------------------------------通道1NG----------------------------------");

                //    hReceiveResult.WaitOne(-1);
                //    Util.writelogsss("-------------------------------------通道1OK----------------------------------");
                //    hReceiveResult.Reset();
                //}

                //if (g_bFinalIsOk1 && the2d2result)
                //{
                //    try
                //    {

                //        foreach (var d in dicMesSN2)
                //        {
                //            dicMesSN.Add(d.Key, d.Value);

                //            //listMesSN.Add(d.Value);
                //            Util.writelogsss("dicMesSN2----" + d.Value);

                //        }

                //        dicMesSN2.Clear();
                //        Util.writelogsss("dicMesSN2.Clear()");

                //        dicMesSN = dicMesSN.OrderBy(d => d.Key).ToDictionary(k => k.Key, v => v.Value);
                //        foreach (var d in dicMesSN)
                //        {
                //            listMesSN.Add(d.Value);
                //            Util.writelogsss("listMesSN----" + d.Value);

                //        }
                //        the2d2result = false;
                //        hReceiveResult.Reset();

                //    }
                //    catch (Exception ex)
                //    {
                //        Util.writelogsss(ex.Message);
                //        SetNotifyMessage(ex.Message);

                //    }

                //    hReceiveResult2D2.Set();



                //}
                DateTime dt1 = DateTime.Now;
                string timeNow = dt1.ToString("HH_mm_ss_fff");
                string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);


                string SN = timeNow;
                try
                {
                    if (listMesSN.Count > 0)
                    {
                        SN = listMesSN[0];
                    }
                }
                catch (Exception ex)
                {
                    Util.writelogsss(ex.Message);
                    SetNotifyMessage(ex.Message);

                }

                SetNotifyMessage(SN);
                IniStatus.codevalue = SN;
                Util.writelogsss("codevalue：" + SN);
                IniStatus.codevalue = SN;
                //if (isOk)
                //{
                //    if (!re2DbeUsed.result2duse)
                //    {
                //        re2DbeUsed.result2d1 = the2DIsOk;
                //        re2DbeUsed.result2duse = true;

                //        //re2DbeUsed.result2dget = true;
                //        re2DbeUsed.thesn1 = new List<string>(listMesSN);
                //        Util.writelogsss("re2DbeUsed.thesn1：" + re2DbeUsed.thesn1.Count.ToString());
                //        re2DbeUsed.the2Dallname1 = the2d1name;
                //        re2DbeUsed.the2Dallre1 = the2d1re;
                //        re2DbeUsed.the2Dallmx1 = the2d1mx;
                //        re2DbeUsed.the2Dallmn1 = the2d1mn;
                //        re2DbeUsed.the2Dallsd1 = the2d1sd;

                //        //re2DbeUsed.thesn1 = listMesSN;
                //    }
                //    else
                //    {
                //        re2DbeUsed.result2d2 = the2DIsOk;
                //        re2DbeUsed.result2duse = false;
                //        re2DbeUsed.thesn2 = new List<string>(listMesSN);
                //        re2DbeUsed.the2Dallname2 = the2d1name;
                //        re2DbeUsed.the2Dallre2 = the2d1re;
                //        //re2DbeUsed.thesn2 = listMesSN;
                //        re2DbeUsed.the2Dallmx2 = the2d1mx;
                //        re2DbeUsed.the2Dallmn2 = the2d1mn;
                //        re2DbeUsed.the2Dallsd2 = the2d1sd;

                //    }
                //}



                thsn = new List<string>(listMesSN);




                //isOk &= the3DIsOk;



                g_bFinalIsOk = isOk;
                bool thefff = isOk;
                mesng = false;
               










                //DgvResultShow();

                listMesSN.Clear();
                dicMesSN.Clear();
                g_bFinalIsOk1 = false;
                //plcFrm.sendSingle(nval);
                //bCCDIsUsed[0] = bCCDIsUsed[1] = bCCDIsUsed[2] = bCCDIsUsed[3] = false;
                //bCCDIsRuned[0] = bCCDIsRuned[1] = bCCDIsRuned[2] = bCCDIsRuned[3] = false;
                //bCCDIsUsed[2] = bCCDIsUsed[3] = bCCDIsUsed[4] = bCCDIsUsed[5] = false;
                //bCCDIsRuned[2] = bCCDIsRuned[3] = bCCDIsRuned[4] = bCCDIsRuned[5] = false;
                bCCDIsUsed[0] = bCCDIsUsed[1] = bCCDIsUsed[4] = bCCDIsUsed[5] = false;
                bCCDIsRuned[0] = bCCDIsRuned[1] = bCCDIsRuned[4] = bCCDIsRuned[5] =  false;
                //g_bFinalIsOk = true;

            }

            return true;
        }
        private void ShowMes(string msg,bool ngok,int flag)
        {
            flag = flag + 1;
            if(flag==1)
            {
                label10.Text = "MES" + flag.ToString() + ":" + msg;
                if(ngok)
                {
                    //button16.BackColor = Color.Green;
                    label10.ForeColor = Color.Green;
                    //label10.Text = str8;
                }
                else
                {
                    //button16.BackColor = Color.Red;
                    label10.ForeColor = Color.Red;

                }
                //label10.ForeColor = Color.Green;
                //label10.Text = str8;
            }
            //if (flag == 2)
            //{
            //    button17.Text = "位置" + flag.ToString() + ":" + msg;
            //    if (ngok)
            //    {
            //        button17.BackColor = Color.Green;
            //    }
            //    else
            //    {
            //        button17.BackColor = Color.Red;
            //    }
            //}
            //if (flag == 3)
            //{
            //    button18.Text = "位置" + flag.ToString() + ":" + msg;
            //    if (ngok)
            //    {
            //        button18.BackColor = Color.Green;
            //    }
            //    else
            //    {
            //        button18.BackColor = Color.Red;
            //    }
            //}
            //if (flag == 4)
            //{
            //    button19.Text = "位置" + flag.ToString() + ":" + msg;
            //    if (ngok)
            //    {
            //        button19.BackColor = Color.Green;
            //    }
            //    else
            //    {
            //        button19.BackColor = Color.Red;
            //    }
            //}

        }

        private bool DoSend3DResult2Inovance(int ccdIdx, bool isOk, int ccdflag = 0)
        {
            //if (6 == ccdIdx)
            //{
            //    bCCDIsRuned[5] = true;
            //}
            //if (7 == ccdIdx)
            //{
            //    bCCDIsRuned[6] = true;
            //}
            //if (8 == ccdIdx)
            //{
            //    bCCDIsRuned[7] = true;
            //}
            //if (4 == ccdIdx)
            //{
            //    bCCDIsRuned[3] = true;

            //}
            //Util.writelogsss("ccdIdx:" + ccdIdx.ToString());

            //Util.writelogsss("bCCDIsRuned[5]:"+ bCCDIsRuned[5].ToString());
            //Util.writelogsss("bCCDIsRuned[6]:" + bCCDIsRuned[6].ToString());
            //Util.writelogsss("bCCDIsRuned[7]:" + bCCDIsRuned[7].ToString());

            if (g_bIsOk[ccdIdx - 1] == false)
            {
                theimage3d[ccdIdx - 3] = CameraShowUnitDic[ccdIdx].HWndUnit.HWndCtrl.getWndImage();
                //theimageS1 = CameraShowUnitDic[1].HWndUnit.HWndCtrl.DumpWindows();

                Util.writelogsss("3D扫描一NG");


            }
            theimage3dS[ccdIdx-3] = CameraShowUnitDic[ccdIdx].HWndUnit.HWndCtrl.DumpWindows();


            bool thebool = false;
            thebool = bCCDIsRuned[2] && bCCDIsRuned[3];

            //if(IniStatus.Grab3DNum == 3)
            //{
            //    thebool = bCCDIsRuned[4] && bCCDIsRuned[5] && bCCDIsRuned[6];
            //}
            //if (IniStatus.Grab3DNum == 2)
            //{
            //    thebool = bCCDIsRuned[4] && bCCDIsRuned[5];
            //}
            //if (IniStatus.Grab3DNum == 1)
            //{
            //    thebool = bCCDIsRuned[4];
            //}
            Util.writelogsss("thebool:"+ thebool.ToString());

            if (thebool)
            {
                bool re3dok = true;
                Thread.Sleep(200);
                try
                {
                    bCCDIsRuned[2] = bCCDIsRuned[3] = false;

                    g_bFinalIsOk = true;

                    bool re2d = true;
                    string theuse2dname = "";
                    string theuse2dre = "";
                    string theuse2dmx = "";
                    string theuse2dmn = "";
                    string theuse2dsd = "";

                    string timesn = DateTime.Now.ToString("HH_mm_ss_fff");
                    string[] sendcode = new string[4];

                    try
                    {
                        for(int i=0;i<1;i++)
                        {
                            the3DCode[i] = theusecode;
                            sendcode[i] = theusecode;
                            if (theusecode.Length < 7)
                            {
                                //timesn = theCode[i];

                                //theCode[i] = timesn;
                                sendcode[i] = timesn;

                            }

                        }


                        for (int i=3;i<5;i++)
                        {
                            Save3DImage(i, 1, sendcode[0], g_bIsOk[i - 1]);
                        }
                        //for (int i = 9; i < 13; i++)
                        //{
                        //    Save3DImage(i, 1, sendcode[i - 9], g_bIsOk[ccdIdx - 1]);
                        //}


                        g_bSIIsOk[0] = g_bIsOk[5];
                        g_bSIIsOk[1] = g_bIsOk[6];
                        g_bSIIsOk[2] = g_bIsOk[7];

                        //if (!dianjian)
                        //{
                        //    if (!re2DbeUsed.result2dget)
                        //    {
                        //        re2d = re2DbeUsed.result2d1;
                        //        thsn = new List<string>(re2DbeUsed.thesn1);
                        //        Util.writelogsss("thsn：" + thsn.Count.ToString());
                        //        theuse2dname = re2DbeUsed.the2Dallname1;
                        //        theuse2dre = re2DbeUsed.the2Dallre1;
                        //        //thsn = re2DbeUsed.thesn1;
                        //        re2DbeUsed.result2dget = true;
                        //        theuse2dmx = re2DbeUsed.the2Dallmx1;
                        //        theuse2dmn = re2DbeUsed.the2Dallmn1;
                        //        theuse2dsd = re2DbeUsed.the2Dallsd1;

                        //    }
                        //    else
                        //    {
                        //        re2d = re2DbeUsed.result2d2;

                        //        thsn = new List<string>(re2DbeUsed.thesn2);
                        //        theuse2dname = re2DbeUsed.the2Dallname2;
                        //        theuse2dre = re2DbeUsed.the2Dallre2;
                        //        theuse2dmx = re2DbeUsed.the2Dallmx2;
                        //        theuse2dmn = re2DbeUsed.the2Dallmn2;
                        //        theuse2dsd = re2DbeUsed.the2Dallsd2;

                        //        //thsn = re2DbeUsed.thesn2;
                        //        re2DbeUsed.result2dget = false;
                        //    }
                        //}





                        IniStatus.codevalue = sendcode[0];

                        Util.writelogsss("扫描一结果：" + g_bSIIsOk[5].ToString());

                    }
                    catch (Exception ex)
                    {
                        g_bFinalIsOk = false;

                        //MessageBox.Show("上传失败：" + ex.ToString());
                        Util.writelogsss(ex.ToString());
                        SetNotifyMessage(ex.ToString());
                    }






                    g_bFinal3DIsOk = true;
                    //Util.writelogsss("KeyenceResult1：" + KeyenceResult1.ToString());

                    //Util.writelogsss("KeyenceResult2：" + KeyenceResult2.ToString());
                    //theppp11 = theppp1;
                    //theppp21 = theppp2;
                    //KeyenceResult11 = KeyenceResult1;
                    //KeyenceResult22 = KeyenceResult2;

                    //if (!KeyenceResult1)
                    //{
                    //    string ngmsg = timesn+ "," + "point1" + "," + "点激光1" + "," + "不良9.99";
                    //    SetNotifyMessageNG(ngmsg);
                    //    string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //    SaveCSVNG(strCSVPathNG, ngmsg, "");
                    //}
                    //if (!KeyenceResult2)
                    //{
                    //    string ngmsg = timesn + "," + "point2" + "," + "点激光2" + "," + "不良9.99";
                    //    SetNotifyMessageNG(ngmsg);
                    //    string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //    SaveCSVNG(strCSVPathNG, ngmsg, "");
                    //}
                    bool the3ddd = false;
                    //if(IniStatus.Grab3DNum == 3)
                    //{
                    //    the3ddd = g_bIsOk[4] && g_bIsOk[5] && g_bIsOk[6];
                    //}
                    //else if(IniStatus.Grab3DNum == 2)
                    //{
                    //    the3ddd = g_bIsOk[4] && g_bIsOk[5];

                    //}
                    //else
                    //{
                    //    the3ddd = g_bIsOk[4];

                    //}
                    the3ddd = g_bIsOk[2] && g_bIsOk[3];
                    //the3dsend[0] = g_bIsOk[4] && g_bIsOk[8];
                    //the3dsend[1] = g_bIsOk[5] && g_bIsOk[9];
                    //the3dsend[2] = g_bIsOk[6] && g_bIsOk[10];
                    //the3dsend[3] = g_bIsOk[7] && g_bIsOk[11];

                    count_3d = count_3d + 1;

                    //if ((!the3ddd) && (!beTest)) ng_3d++;

                    try
                    {
                        if (sendcode[0].Length > 3)
                        {


                            if (!codesave.Contains(sendcode[0]))
                            {
                                //count_3d++;

                                if ((!the3ddd) && (!beTest))
                                {
                                    //ng_3d++;
                                    Util.writelogsss("sendcode[0]：" + sendcode[0] + "---sendcode[0].Length：" + sendcode[0].Length.ToString());
                                    lock (savecodelock)
                                    {
                                        if (codesave.Count > 300)
                                        {
                                            codesave.RemoveAt(0);
                                        }
                                        codesave.Add(sendcode[0]);
                                        ng_3d++;

                                        StreamWriter fs = default(StreamWriter);
                                        fs = new StreamWriter(strPath, true);
                                        fs.WriteLine(sendcode[0]);
                                        //fs.WriteLine(s);


                                        fs.Flush();
                                        fs.Close();
                                    }
                                }

                            }
                        }
                        else
                        {
                            //count_3d++;
                            //ng_3d++;

                        }

                    }
                    catch (Exception ex)
                    {
                        Util.writelogsss(ex.Message);
                        SetNotifyMessage(ex.Message);

                    }


                    DgvResultShow();


                    //int send1 = the3dsend[0] ? 1 : 2;
                    //int send2 = the3dsend[1] ? 1 : 2;
                    //int send3 = the3dsend[2] ? 1 : 2;
                    //int send4 = the3dsend[3] ? 1 : 2;

                    //for (int i = 0; i < 4; i++)
                    //{
                    //    if (theCodere[i] != 1)    the3dsend[i] = false;
                    //}

                    int send1 = the3dsend[0] ? 1 : 2;
                    int send2 = the3dsend[1] ? 1 : 2;
                    int send3 = the3dsend[2] ? 1 : 2;
                    int send4 = the3dsend[3] ? 1 : 2;

                    string sendvalue = send1.ToString() + send2.ToString() + send3.ToString() + send4.ToString();
                    int sendvalueint = int.Parse(sendvalue);

                    bool theppp = true;
                    //if(IniStatus.GrabPPNum == 2)
                    //{
                    //    theppp = KeyenceResult1 && KeyenceResult2;
                    //}
                    //else
                    //{
                    //    theppp = KeyenceResult1;
                    //}

                    g_bFinal3DIsOk = the3ddd && theppp && the2DIsOk;

                    //g_bFinal3DIsOk = g_bIsOk[5] && g_bIsOk[6] && g_bIsOk[7] && KeyenceResult1 && KeyenceResult2;
                    if(!the3ddd)
                    {
                        listNGmsg3Dto = new List<string>(listNGmsg3D);

                    }
                    listNGmsg3D.Clear();
                    //g_bFinal3DIsOk = g_bIsOk[5] && g_bIsOk[6] && g_bIsOk[7];

                    the3DIsOk = g_bFinal3DIsOk;
                    if(g_bFinal3DIsOk)
                    {
                        ok_count++;
                    }
                    //g_bFinalIsOk &= g_bFinal3DIsOk;
                    ////the3DIsOk &= KeyenceResult1;
                    //re3dok = g_bFinal3DIsOk && re2d;

                    isOk = the3DIsOk;
                    try
                    {
                        if (MesEnable)
                        {

                            //checkModel();

                            if (IniStatus.theMES == "HUAQIN")
                            {
                                //IniStatus.codevalue = theCode[0];
                                for (int i = 0; i < 1; i++)
                                {
                                    if (g_bFinal3DIsOk)
                                    {
                                        if (theusecode.Length > 6)
                                        {
                                            send_logo111(theusecode, i);

                                        }
                                    }
                                    else
                                    {
                                        ShowMes("产品不良", false, i);

                                    }
                                }


                            }

                            if (isOk)
                            {
                                //tiaomagongdan();
                                //shangchuanMes2();
                                //shangchuanMes2();
                                //shangchuanMesShell();

                                //Util.writelogsss("Fsn----" + timesn);
                                //Util.writelogsss("tpSN----" + thsn[1]);
                                Util.writelogsss("thsn----" + thsn.Count.ToString());
                                if (IniStatus.theMES == "WENTAI")
                                {
                                    //IniStatus.codevalue = timesn;
                                    //tiaomagongdan();
                                    //shangchuanMes2(1);
                                    tiaomabangdingMes();
                                    //shangchuanMes2();
                                    //shangchuanMesShell();
                                }

                                if (IniStatus.theMES == "GUANGHONG")
                                {

                                }





                            }
                            else
                            {
                                //SoundPlayer soundp = new SoundPlayer("NG.wav");
                                //soundp.Play();
                                //label10.ForeColor = Color.Red;
                                //label10.Text = "产品NG";

                                //button5.BackColor = Color.Red;
                                //button5.Text = "产品NG";
                                label10.ForeColor = Color.Red;
                                label10.Text = "无绑定-产品不良----";

                                button5.BackColor = Color.Red;
                                button5.Text = "产品不良";

                                g_bFinalIsOk = false;
                                //mesng = true;


                                Util.writelogsss("绑定-产品不良----");
                                SetNotifyMessage("绑定-产品不良----");


                            }

                        }
                        else
                        {
                            for (int i = 0; i < 1; i++)
                            {
                                if (g_bFinal3DIsOk)
                                {
                                    ShowMes("产品OK,离线模式", true, i);

                                }
                                else
                                {
                                    ShowMes("产品不良,离线模式", false, i);
                                }
                            }


                            //if (isOk)
                            //{
                            //    SoundPlayer soundp = new SoundPlayer("pass.wav");
                            //    soundp.Play();
                            //}
                            //else
                            //{
                            //    SoundPlayer soundp = new SoundPlayer("NG.wav");
                            //    soundp.Play();
                            //}
                        }
                    }
                    catch (Exception ex)
                    {
                        isOk = false;
                        mesng = true;

                        //string ngmsg = timesn + "," + "Mes" + "," + "Mes上传失败" + "," + ex.ToString();
                        //SetNotifyMessageNG(ngmsg);
                        //string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                        //SaveCSVNG(strCSVPathNG, ngmsg, "");
                        //MessageBox.Show("上传失败：" + ex.ToString());
                        Util.writelogsss("上传失败：" + ex.ToString());
                        SetNotifyMessage("上传失败：" + ex.ToString());
                        label10.ForeColor = Color.Red;
                        label10.Text = "上传失败：" + ex.ToString();
                    }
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


                    if (isOk || dianjian)
                    {
                        int num = 11;
                        //plcFrm.sendstHCsj(1207, 101);
                        ////plcFrm.sendstHCsj("D0100601006", num);
                        //SetNotifyMessage("D1207结果已发送101,OK");
                        //Util.writelogsss("D1207结果已发送101,OK");

                        Util.writelogsss("3D---D04045：" + num);

                        plcFrm.sendstHCsj(4045, num);
                        SetNotifyMessage("3D---D04045：" + num);

                        //plcFrm.sendstHCsj(1207, TESTOKNG);
                        plcFrm.sendstHCsj(4045, num);




                        lab_RESULT.Text = "OK";
                        lab_RESULT.BackColor = Color.Green;

                        //SoundPlayer soundp = new SoundPlayer("pass.wav");
                        //soundp.Play();

                        //plcFrm.sendstHCsj(1207, TESTOKNG);
                        //plcFrm.sendstHCsj("D0100601006", num);
                        //Thread.Sleep(50);
                        //plcFrm.sendstHCsj(1208, 101);

                        //SetNotifyMessage("D0100601006结果已发送3");

                    }
                    else
                    {
                        //ng_count3d++;

                        int num = 10;


                        Util.writelogsss("3D---D04045：" + num);

                        plcFrm.sendstHCsj(4045, num);
                        SetNotifyMessage("3D---D04045：" + num);
                        //plcFrm.sendstHCsj(1207, TESTOKNG);
                        plcFrm.sendstHCsj(4045, num);
                        Thread.Sleep(50);
                        
                        lab_RESULT.Text = "NG";
                        lab_RESULT.BackColor = Color.Red;

                        //SoundPlayer soundp = new SoundPlayer("NG.wav");
                        //soundp.Play();

                    }

                    SetNotifyMessage("检测结果：" + g_bFinalIsOk.ToString());

                    Util.writelogsss("检测结果：" + g_bFinalIsOk.ToString());

                    //thedatain3D = theFirstre + theTwore + theThirdre + theFourre;
                    //thenamein3D = theFirstname + theTwoname + theThirdname + theFourname;
                    //theoldUp3D = theFirstmax + theTwomax + theThirdmax + theFourmax;
                    //theoldDown3D = theFirstmin + theTwomin + theThirdmin + theFourmin;
                    //theoldStandar3D = theFirststad + theTwostad + theThirdstad + theFourstad;
                    //IniStatus.codevalue = timesn;

                    if (IniStatus.Grab3DNum == 3)
                    {
                        thedatain3D = theFirstre + theTwore + theThirdre;
                        thenamein3D = theFirstname + theTwoname + theThirdname;
                        theoldUp3D = theFirstmax + theTwomax + theThirdmax;
                        theoldDown3D = theFirstmin + theTwomin + theThirdmin;
                        theoldStandar3D = theFirststad + theTwostad + theThirdstad;
                    }
                    else if (IniStatus.Grab3DNum == 2)
                    {
                        thedatain3D = theFirstre + theTwore;
                        thenamein3D = theFirstname + theTwoname;
                        theoldUp3D = theFirstmax + theTwomax;
                        theoldDown3D = theFirstmin + theTwomin;
                        theoldStandar3D = theFirststad + theTwostad;

                    }
                    else
                    {
                        thedatain3D = theFirstre;
                        thenamein3D = theFirstname;
                        theoldUp3D = theFirstmax;
                        theoldDown3D = theFirstmin;
                        theoldStandar3D = theFirststad;

                    }


                    //try
                    //{


                    //    //bool re2d = true;
                    //    //thsn = DateTime.Now.ToString("HH_mm_ss_fff");


                    //    Util.writelogsss("扫描一结果：" + g_bSIIsOk[0].ToString());
                    //    timesn = IniStatus.codevalue;
                    //    if (dianjian)
                    //    {
                    //        timesn = DateTime.Now.ToString("HH_mm_ss_fff");
                    //    }
                    //    bool the3dre = g_bSIIsOk[0];
                    //    if (g_bSIIsOk[0] == false)
                    //    {
                    //        //Save3DImage(1,1, timesn);

                    //    }
                    //    Save3DImage(1, 1, timesn, the3dre);

                    //    Util.writelogsss("扫描二结果：" + g_bSIIsOk[1].ToString());
                    //    the3dre = g_bSIIsOk[1];
                    //    if (g_bSIIsOk[1] == false)
                    //    {
                    //        //Save3DImage(2,1 ,timesn);


                    //    }
                    //    Save3DImage(2, 1, timesn, the3dre);


                    //    Util.writelogsss("扫描三结果：" + g_bSIIsOk[2].ToString());
                    //    the3dre = g_bSIIsOk[2];
                    //    if (g_bSIIsOk[2] == false)
                    //    {
                    //        //Save3DImage(2,1 ,timesn);


                    //    }
                    //    Save3DImage(3, 1, timesn, the3dre);

                    //}
                    //catch (Exception ex)
                    //{
                    //    g_bFinalIsOk = false;

                    //    //MessageBox.Show("上传失败：" + ex.ToString());
                    //    Util.writelogsss(ex.ToString());
                    //    SetNotifyMessage(ex.ToString());
                    //}
                    try
                    {

                        string strCSVPath00 = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd");
                        //Util.writelogsss("data2d:" + theuse2dre);
                        //Util.writelogsss("data3d1:" + theFirstre);
                        //Util.writelogsss("data3d2:" + theTwore);

                        string thedatain = thedatain3D + the2d1re + the2d2re + the2d3re + the2d4re + the2d5re + "," + g_bFinalIsOk.ToString();
                        string thenamein = thenamein3D + the2d1name + the2d2name + the2d3name + the2d4name + the2d5name;
                        string themxin = theoldUp3D + the2d1mx + the2d2mx + the2d3mx + the2d4mx + the2d5mx;
                        string themnin = theoldDown3D + the2d1mn + the2d2mn + the2d3mn + the2d4mn + the2d5mn;
                        string thesdin = theoldStandar3D + the2d1sd + the2d2sd + the2d3sd + the2d4sd + the2d5sd;
                        //Util.writelogsss("allname:" + thenamein);
                        //string strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                        //theoldPath = strCSVPath00;
                        strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";


                        //if (!IniStatus.CSVpath.Contains(strCSVPath00))
                        //{
                        //    strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";
                        //    //INIOperation.INIWriteValue(Environment.CurrentDirectory + "\\user.ini", "setting", "CSVpath", strCSVPath.ToString());

                        //}
                        //else
                        //{
                        //    //strCSVPath = IniStatus.CSVpath;
                        //}

                        if (theoldPath != strCSVPath00)
                        {
                            //strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmmss") + ".csv";
                            strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";


                        }
                        //theoldPath = strCSVPath00;



                        if (theoldName == "")
                        {
                            theoldName = thenamein;
                            //theoldUp = theoldUp3D + the2d1mx;
                            //theoldDown = theoldDown3D + the2d1mn;
                            //theoldStandar = theoldStandar3D + the2d1sd;
                            theoldUp = themxin;
                            theoldDown = themnin;
                            theoldStandar = thesdin;
                            //strCSVPath = strCSVPath00 + "-" + DateTime.Now.ToString("HHmmss") + ".csv";
                            //strCSVPath = strCSVPath00 + ".csv";


                        }
                        else if ((theoldName != thenamein))
                        //else if ((theoldName != thenamein) || (theoldUp != themxin) || (theoldDown != themnin) || (theoldStandar != thesdin))
                        {
                            if (g_bFinalIsOk)
                            {
                                theoldName = thenamein;
                                //theoldUp = theoldUp3D + the2d1mx;
                                //theoldDown = theoldDown3D + the2d1mn;
                                //theoldStandar = theoldStandar3D + the2d1sd;
                                theoldUp = themxin;
                                theoldDown = themnin;
                                theoldStandar = thesdin;
                                //string iniPath = Environment.CurrentDirectory + "\\user.ini";

                                strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";
                                IniStatus.CSVpath = strCSVPath;

                                //INIOperation.INIWriteValue(iniPath, "setting", "CSVpath", strCSVPath.ToString());

                            }

                        }




                        //SaveCSV(strCSVPath, thedatain, thenamein, thsn[0]);
                        //SaveCSVs(strCSVPath, thedatain, thenamein, theoldUp3D + the2d1mx, theoldDown3D + the2d1mn, theoldStandar3D + the2d1sd, IniStatus.codevalue);

                        SaveCSVs(strCSVPath, thedatain, thenamein, themxin, themnin, thesdin, IniStatus.codevalue);


                        //Global.TotalNum++;
                        SetNotifyMessage("结果" + g_bFinalIsOk.ToString());




                        Util.writelogsss(thsn);
                        Util.writelogsss(theFirstvalue);
                        //Util.writelogsss(theTwovalue);
                        Util.writelogsss(g_bFinalIsOk.ToString() + "-" + IniStatus.ctrlCardFlag.ToString());

                        //exportExcel.AddData(thsn[0], theFirstvalue, theTwovalue, g_bFinalIsOk);


                        ////exportExcel.AddData(strTime2, Global.codevalue, str3, str4);
                        ////string strFilePath = "D:\\WorkLog\\Data\\" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
                        //string strFilePath = "D:\\生产图片" + "\\Data\\" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
                        ////string strFilePath = "D:\\room\\exportExcel1\\test4.xlsx";
                        //exportExcel.ExportDataToExcel(strFilePath);
                        SetNotifyMessage("结果数据已保存");

                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show("输出excel失败：" + ex.ToString());
                        Util.writelogsss("导出数据失败：" + ex.ToString());
                    }

                    GC.Collect();
                    //plcFrm.sendSingle(nval);
                    bCCDIsUsed[2] = bCCDIsUsed[3] = false;
                    bCCDIsRuned[2] = bCCDIsRuned[3] = false;
                    //bCCDIsUsed[0] = bCCDIsUsed[1] = false;
                    //bCCDIsRuned[0] = bCCDIsRuned[1] = false;
                    g_bFinal3DIsOk = true;
                    //g_bFinalIsOk = true;
                }
                catch (Exception ex)
                {
                    //bCCDIsUsed[0] = bCCDIsUsed[1] = bCCDIsUsed[2] = bCCDIsUsed[3] = false;
                    //bCCDIsRuned[0] = bCCDIsRuned[1] = bCCDIsRuned[2] = bCCDIsRuned[3] = false;
                    listNGmsg3D.Clear();

                    bCCDIsUsed[2] = bCCDIsUsed[3]  = false;
                    bCCDIsRuned[2] = bCCDIsRuned[3] = false;
                    //bCCDIsUsed[0] = bCCDIsUsed[1] = false;
                    //bCCDIsRuned[0] = bCCDIsRuned[1] = false;
                    g_bFinal3DIsOk = true;
                    g_bFinalIsOk = true;

                    //MessageBox.Show("结果开始综合处理异常：" + ex.ToString());
                    SetNotifyMessage("结果开始综合处理异常：" + ex.ToString());
                    Util.writelogsss("结果开始综合处理异常：" + ex.ToString());

                }


            }





            return true;
        }
        private bool DoSend3DResult2Inovance2(int ccdIdx, bool isOk, int ccdflag = 0)
        {
            if (1 == ccdIdx)
            {
                bCCDIsRuned[0] = true;
            }
            //if (2 == ccdIdx)
            //{
            //    bCCDIsRuned[1] = true;
            //}
            //if (3 == ccdIdx)
            //{
            //    bCCDIsRuned[2] = true;
            //}
            //if (4 == ccdIdx)
            //{
            //    bCCDIsRuned[3] = true;
            //}
            if (bCCDIsRuned[3] /*&& bCCDIsRuned[1] && bCCDIsRuned[2]*/)
            {
                bool re3dok = true;
                Thread.Sleep(200);
                try
                {
                    bCCDIsRuned[3] /*= bCCDIsRuned[1] = bCCDIsRuned[2]*/ = false;

                    g_bFinalIsOk = true;

                    bool re2d = true;
                    string timesn = DateTime.Now.ToString("HH_mm_ss_fff");
                    string theuse2dname = "";
                    string theuse2dre = "";
                    string theuse2dmx = "";
                    string theuse2dmn = "";
                    string theuse2dsd = "";


                    try
                    {
                        if (g_bIsOk[3] == false)
                        {
                            theimage4 = CameraShowUnitDic[4].HWndUnit.HWndCtrl.getWndImage();
                            //theimageS1 = CameraShowUnitDic[1].HWndUnit.HWndCtrl.DumpWindows();

                            Util.writelogsss("3D扫描四NG");


                        }
                        theimageS4 = CameraShowUnitDic[4].HWndUnit.HWndCtrl.DumpWindows();

                        //if (g_bIsOk[1] == false)
                        //{
                        //    theimage2 = CameraShowUnitDic[2].HWndUnit.HWndCtrl.getWndImage();
                        //    //theimageS2 = CameraShowUnitDic[2].HWndUnit.HWndCtrl.DumpWindows();
                        //    Util.writelogsss("3D扫描二NG");

                        //}
                        //theimageS2 = CameraShowUnitDic[2].HWndUnit.HWndCtrl.DumpWindows();

                        //if (g_bIsOk[2] == false)
                        //{
                        //    theimage3 = CameraShowUnitDic[3].HWndUnit.HWndCtrl.getWndImage();
                        //    //theimageS2 = CameraShowUnitDic[2].HWndUnit.HWndCtrl.DumpWindows();
                        //    Util.writelogsss("3D扫描二NG");

                        //}
                        //theimageS3 = CameraShowUnitDic[3].HWndUnit.HWndCtrl.DumpWindows();

                        //g_bSIIsOk[0] = g_bIsOk[0];
                        //g_bSIIsOk[1] = g_bIsOk[1];
                        //g_bSIIsOk[2] = g_bIsOk[2];
                        g_bSIIsOk[3] = g_bIsOk[3];

                        if (!dianjian)
                        {
                            if (!re2DbeUsed.result2dget)
                            {
                                re2d = re2DbeUsed.result2d1;
                                thsn = new List<string>(re2DbeUsed.thesn1);
                                Util.writelogsss("thsn：" + thsn.Count.ToString());
                                theuse2dname = re2DbeUsed.the2Dallname1;
                                theuse2dre = re2DbeUsed.the2Dallre1;
                                //thsn = re2DbeUsed.thesn1;
                                re2DbeUsed.result2dget = true;
                                theuse2dmx = re2DbeUsed.the2Dallmx1;
                                theuse2dmn = re2DbeUsed.the2Dallmn1;
                                theuse2dsd = re2DbeUsed.the2Dallsd1;

                            }
                            else
                            {
                                re2d = re2DbeUsed.result2d2;

                                thsn = new List<string>(re2DbeUsed.thesn2);
                                theuse2dname = re2DbeUsed.the2Dallname2;
                                theuse2dre = re2DbeUsed.the2Dallre2;
                                theuse2dmx = re2DbeUsed.the2Dallmx2;
                                theuse2dmn = re2DbeUsed.the2Dallmn2;
                                theuse2dsd = re2DbeUsed.the2Dallsd2;

                                //thsn = re2DbeUsed.thesn2;
                                re2DbeUsed.result2dget = false;
                            }
                        }






                        Util.writelogsss("扫描一结果：" + g_bSIIsOk[0].ToString());

                    }
                    catch (Exception ex)
                    {
                        g_bFinalIsOk = false;

                        //MessageBox.Show("上传失败：" + ex.ToString());
                        Util.writelogsss(ex.ToString());
                        SetNotifyMessage(ex.ToString());
                    }
                    
                    g_bFinal3DIsOk2 = true;
                    g_bFinal3DIsOk2 = g_bIsOk[3]/* && g_bIsOk[1] && g_bIsOk[2]*/;
                    the3DIsOk = g_bFinal3DIsOk2;

                    g_bFinalIsOk &= g_bFinal3DIsOk2;

                    re3dok = g_bFinal3DIsOk2 && re2d;

                    isOk = g_bFinalIsOk;
                    
                    if (isOk || dianjian)
                    {
                        int num = 101;


                        Util.writelogsss("3D2D---D0121301213：" + num);

                        plcFrm.sendstHCsj(1213, num);
                        SetNotifyMessage("D0121301213结果已发送3");

                        //plcFrm.sendstHCsj(1207, TESTOKNG);
                        plcFrm.sendstHCsj(1213, num);




                        lab_RESULT.Text = "OK";
                        lab_RESULT.BackColor = Color.Green;

                        SoundPlayer soundp = new SoundPlayer("pass.wav");
                        soundp.Play();


                    }
                    else
                    {
                        //ng_count3d++;

                        int num = 102;


                        Util.writelogsss("3D2D---D0121301213：" + num);

                        plcFrm.sendstHCsj(1213, num);
                        SetNotifyMessage("D0121301213结果已发送102");
                        //plcFrm.sendstHCsj(1207, TESTOKNG);
                        plcFrm.sendstHCsj(1213, num);
                        Thread.Sleep(50);

                        lab_RESULT.Text = "NG";
                        lab_RESULT.BackColor = Color.Red;

                        SoundPlayer soundp = new SoundPlayer("NG.wav");
                        soundp.Play();

                    }



                    SetNotifyMessage("检测结果：" + g_bFinalIsOk.ToString());

                    Util.writelogsss("检测结果：" + g_bFinalIsOk.ToString());

                    thedatain3D = theFirstre + theTwore + theThirdre + theFourre;
                    thenamein3D = theFirstname + theTwoname + theThirdname + theFourname;
                    theoldUp3D = theFirstmax + theTwomax + theThirdmax + theFourmax;
                    theoldDown3D = theFirstmin + theTwomin + theThirdmin + theFourmin;
                    theoldStandar3D = theFirststad + theTwostad + theThirdstad + theFourstad;

                    try
                    {


                        //bool re2d = true;
                        //thsn = DateTime.Now.ToString("HH_mm_ss_fff");


                        Util.writelogsss("扫描四结果：" + g_bSIIsOk[0].ToString());
                        timesn = IniStatus.codevalue;
                        if (dianjian)
                        {
                            timesn = DateTime.Now.ToString("HH_mm_ss_fff");
                        }
                        bool the3dre = g_bSIIsOk[0];
                        if (g_bSIIsOk[0] == false)
                        {
                            //Save3DImage(1,1, timesn);

                        }
                        Save3DImage(1, 1, timesn, the3dre);

                        //Util.writelogsss("扫描二结果：" + g_bSIIsOk[1].ToString());
                        //the3dre = g_bSIIsOk[1];
                        //if (g_bSIIsOk[1] == false)
                        //{
                        //    //Save3DImage(2,1 ,timesn);


                        //}
                        //Save3DImage(2, 1, timesn, the3dre);


                        //Util.writelogsss("扫描三结果：" + g_bSIIsOk[2].ToString());
                        //the3dre = g_bSIIsOk[2];
                        //if (g_bSIIsOk[2] == false)
                        //{
                        //    //Save3DImage(2,1 ,timesn);


                        //}
                        //Save3DImage(3, 1, timesn, the3dre);

                    }
                    catch (Exception ex)
                    {
                        g_bFinalIsOk = false;

                        //MessageBox.Show("上传失败：" + ex.ToString());
                        Util.writelogsss(ex.ToString());
                        SetNotifyMessage(ex.ToString());
                    }


                    GC.Collect();
                    //plcFrm.sendSingle(nval);
                    bCCDIsUsed[0] = bCCDIsUsed[1] = bCCDIsUsed[2] = false;
                    bCCDIsRuned[0] = bCCDIsRuned[1] = bCCDIsRuned[2] = false;
                    //bCCDIsUsed[0] = bCCDIsUsed[1] = false;
                    //bCCDIsRuned[0] = bCCDIsRuned[1] = false;
                    g_bFinal3DIsOk = true;
                    g_bFinalIsOk = true;
                }
                catch (Exception ex)
                {
                    bCCDIsUsed[0] = bCCDIsUsed[1] = bCCDIsUsed[2] = false;
                    bCCDIsRuned[0] = bCCDIsRuned[1] = bCCDIsRuned[2] = false;
                    //bCCDIsUsed[0] = bCCDIsUsed[1] = false;
                    //bCCDIsRuned[0] = bCCDIsRuned[1] = false;
                    g_bFinal3DIsOk = true;
                    g_bFinalIsOk = true;

                    //MessageBox.Show("结果开始综合处理异常：" + ex.ToString());
                    SetNotifyMessage("结果开始综合处理异常：" + ex.ToString());
                    Util.writelogsss("结果开始综合处理异常：" + ex.ToString());

                }


            }
            
            return true;
        }

        //private void SendKeyence1(object o)
        //{
        //    try
        //    {
        //        Util.writelogsss("开始点激光处理1");

        //        KeyenceResult1 = true;

        //        //string sendMessage = "M0CRLF";
        //        //string sendMessage = "SW,01,163,+000000000\r\n";
        //        string sendMessage = "SW,01,163,+00000" + IniStatus.Keyenceprj1 + "\r\n";

        //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //        //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //        //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //        Thread.Sleep(100);

        //        //通过clientSocket接收数据  
        //        int receiveLength = clientSocket_1.Receive(resultid);
        //        string recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //        //Util.writelogsss("接收点激光数据：" + recid);
        //        //SetNotifyMessage("接收点激光数据：" + recid);
        //        if (recid.Contains("SW,01,163"))
        //        {
        //            Thread.Sleep(50);

        //            sendMessage = "SW,01,161,+000000000\r\n";

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            //SetNotifyMessage("向点激光发送消息：" + sendMessage);

        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            Util.writelogsss("接收点激光数据：" + recid);
        //            //SetNotifyMessage("接收点激光数据：" + recid);
        //            sendMessage = "SW,01,161,+000000001\r\n";

        //            Thread.Sleep(50);

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            //SetNotifyMessage("向点激光发送消息：" + sendMessage);

        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            Util.writelogsss("接收点激光数据：" + recid);
        //            //SetNotifyMessage("接收点激光数据：" + recid);

        //            if (recid.Contains("SW,01,161"))
        //            {
        //                sendMessage = "M0\r\n";
        //                //Thread.Sleep(50);

        //                clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //                //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //                //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //                //Thread.Sleep(50);

        //                //通过clientSocket接收数据  
        //                receiveLength = clientSocket_1.Receive(resultid);
        //                recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //                //Util.writelogsss("接收点激光数据：" + recid);
        //                //SetNotifyMessage("接收点激光数据：" + recid);

        //            }

        //        }
        //        //_____________________________________________________________________________________________________________________
        //        //string sendMessage = "M0CRLF";

        //        Thread.Sleep(900);

        //        //sendMessage = "SW,01,163,+000000000\r\n";
        //        sendMessage = "SW,01,163,+00000" + IniStatus.Keyenceprj1 + "\r\n";

        //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //        Util.writelogsss("向点激光发送消息：" + sendMessage);
        //        SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //        Thread.Sleep(100);

        //        //通过clientSocket接收数据  
        //        receiveLength = clientSocket_1.Receive(resultid);
        //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //        Util.writelogsss("接收点激光数据：" + recid);
        //        SetNotifyMessage("接收点激光数据：" + recid);
        //        if (recid.Contains("SW,01,163"))
        //        {
        //            Thread.Sleep(50);

        //            sendMessage = "SW,01,161,+000000000\r\n";

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            SetNotifyMessage("向点激光发送消息：" + sendMessage);

        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            //Util.writelogsss("接收点激光数据：" + recid);
        //            //SetNotifyMessage("接收点激光数据：" + recid);
        //            sendMessage = "SW,01,161,+000000001\r\n";

        //            Thread.Sleep(50);

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            SetNotifyMessage("向点激光发送消息：" + sendMessage);

        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            Util.writelogsss("接收点激光数据：" + recid);
        //            SetNotifyMessage("接收点激光数据：" + recid);

        //            if (recid.Contains("SW,01,161"))
        //            {
        //                sendMessage = "M0\r\n";
        //                Thread.Sleep(50);

        //                clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //                Util.writelogsss("向点激光发送消息：" + sendMessage);
        //                SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //                Thread.Sleep(50);

        //                //通过clientSocket接收数据  
        //                receiveLength = clientSocket_1.Receive(resultid);
        //                recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //                Util.writelogsss("接收点激光数据：" + recid);
        //                SetNotifyMessage("接收点激光数据：" + recid);
        //                //theppp1 = recid;
        //                string[] THEEEEE = recid.Split(',');

        //                theppp1 = "";
        //                for (int i = 1; i < 9; i++)
        //                {
        //                    string pddd = (double.Parse(THEEEEE[i]) * 0.01).ToString();
        //                    theppp1 += pddd + ",";
        //                    string jjj = THEEEEE[i].Substring(0, 1);
        //                    double nowre = double.Parse(THEEEEE[i].Substring(7, 3)) * 0.01;

        //                    if (nowre > IniStatus.pointvalue1 || (nowre < IniStatus.pointvalue10))
        //                    {
        //                        KeyenceResult1 = false;
        //                    }

        //                    if (jjj == "+")
        //                    {
        //                        //Util.writelogsss("nowre：" + nowre.ToString());
        //                        //SetNotifyMessage("nowre：" + nowre.ToString());

        //                    }
        //                    else
        //                    {
        //                        //double nowre = double.Parse(THEEEEE[i].Substring(7, 3)) * (-0.01);
        //                        //Util.writelogsss("nowre：" + nowre.ToString());
        //                        //SetNotifyMessage("nowre：" + nowre.ToString());
        //                        //if (nowre < -2.2)
        //                        //{
        //                        //    KeyenceResult1 = false;
        //                        //}

        //                        //KeyenceResult1 = false;

        //                    }
        //                }

        //            }

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        //Global.bRead_hk_code_1 = false;
        //        Util.writelogsss("接收点激光异常：" + ex.Message);
        //        SetNotifyMessage("接收点激光异常：" + ex.Message);


        //        //  throw;
        //    }

        //}
        //private void SendKeyence2(object o)
        //{
        //    try
        //    {
        //        Util.writelogsss("开始点激光处理2");

        //        KeyenceResult2 = true;
        //        //string sendMessage = "M0CRLF";
        //        //string sendMessage = "SW,01,163,+000000001\r\n";
        //        string sendMessage = "SW,01,163,+00000" + IniStatus.Keyenceprj2 + "\r\n";


        //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //        //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //        //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //        Thread.Sleep(100);
        //        //string sendMessage = "SW,01,163,+000000001\r\n";

        //        //通过clientSocket接收数据  
        //        int receiveLength = clientSocket_1.Receive(resultid);
        //        string recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //        Util.writelogsss("接收点激光数据：" + recid);
        //        //SetNotifyMessage("接收点激光数据：" + recid);
        //        if (recid.Contains("SW,01,163"))
        //        {
        //            sendMessage = "SW,01,161,+000000000\r\n";

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            //Util.writelogsss("接收点激光数据：" + recid);
        //            //SetNotifyMessage("接收点激光数据：" + recid);
        //            sendMessage = "SW,01,161,+000000001\r\n";
        //            Thread.Sleep(50);

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            Util.writelogsss("接收点激光数据：" + recid);
        //            //SetNotifyMessage("接收点激光数据：" + recid);

        //            if (recid.Contains("SW,01,161"))
        //            {
        //                sendMessage = "M0\r\n";
        //                //Thread.Sleep(50);

        //                clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //                //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //                //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //                //Thread.Sleep(50);

        //                //通过clientSocket接收数据  
        //                receiveLength = clientSocket_1.Receive(resultid);
        //                recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //                //Util.writelogsss("接收点激光数据：" + recid);
        //                //SetNotifyMessage("接收点激光数据：" + recid);

        //            }

        //        }

        //        //-------------------------------------------------------------------------------------------------------------------------------------
        //        Thread.Sleep(900);

        //        //sendMessage = "SW,01,163,+000000001\r\n";
        //        sendMessage = "SW,01,163,+00000" + IniStatus.Keyenceprj2 + "\r\n";


        //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //        //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //        //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //        Thread.Sleep(100);

        //        //通过clientSocket接收数据  
        //        receiveLength = clientSocket_1.Receive(resultid);
        //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //        Util.writelogsss("接收点激光数据：" + recid);
        //        SetNotifyMessage("接收点激光数据：" + recid);
        //        if (recid.Contains("SW,01,163"))
        //        {
        //            sendMessage = "SW,01,161,+000000000\r\n";

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            Util.writelogsss("接收点激光数据：" + recid);
        //            SetNotifyMessage("接收点激光数据：" + recid);
        //            sendMessage = "SW,01,161,+000000001\r\n";
        //            Thread.Sleep(50);

        //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //            //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //            //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //            Thread.Sleep(50);

        //            //通过clientSocket接收数据  
        //            receiveLength = clientSocket_1.Receive(resultid);
        //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //            Util.writelogsss("接收点激光数据：" + recid);
        //            SetNotifyMessage("接收点激光数据：" + recid);


        //            if (recid.Contains("SW,01,161"))
        //            {
        //                sendMessage = "M0\r\n";
        //                Thread.Sleep(50);

        //                clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
        //                //Util.writelogsss("向点激光发送消息：" + sendMessage);
        //                //SetNotifyMessage("向点激光发送消息：" + sendMessage);
        //                Thread.Sleep(50);

        //                //通过clientSocket接收数据  
        //                receiveLength = clientSocket_1.Receive(resultid);
        //                recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
        //                Util.writelogsss("接收点激光数据：" + recid);
        //                SetNotifyMessage("接收点激光数据：" + recid);

        //                string[] THEEEEE = recid.Split(',');

        //                //theppp2 = recid;
        //                theppp2 = "";
        //                for (int i = 1; i < 9; i++)
        //                {
        //                    string pddd = (double.Parse(THEEEEE[i]) * 0.01).ToString();
        //                    theppp2 += pddd + ",";

        //                    string jjj = THEEEEE[i].Substring(0, 1);
        //                    double nowre = double.Parse(THEEEEE[i].Substring(7, 3)) * 0.01;
        //                    if (nowre > IniStatus.pointvalue2 || (nowre < IniStatus.pointvalue20))
        //                    {
        //                        KeyenceResult2 = false;
        //                    }


        //                    if (jjj == "+")
        //                    {

        //                    }
        //                    else
        //                    {
        //                        //KeyenceResult2 = false;

        //                    }
        //                }

        //            }

        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        //Global.bRead_hk_code_1 = false;
        //        Util.writelogsss("接收点激光异常：" + ex.Message);
        //        SetNotifyMessage("接收点激光异常：" + ex.Message);


        //        //  throw;
        //    }

        //}
        //        private void Save2DImage(int theinx)
        //        {
        //            //theimage2d = CameraShowUnitDic[4].HWndUnit.HWndCtrl.getWndImage();
        //            //theimage2dS = CameraShowUnitDic[4].HWndUnit.HWndCtrl.DumpWindows();
        //            DateTime dt1 = DateTime.Now;
        //            string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);


        //            try
        //            {
        //                Util.writelogsss("开始保存2D二ng图");

        //                string NGsubImagePath = "";

        //                string NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
        //"\\NgImage" + "\\相机"+ theinx.ToString() + "\\";

        //                NGImagePath += NGsubImagePath;
        //                //imageData.CameraImage.WriteImage("tiff", 0, NGImagePath + timeNow + ".tiff");

        //                SaveImage(NGImagePath + IniStatus.codevalue + ".jpg", theinx, 0);

        //                NGImagePath = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机" + theinx.ToString() + "\\";

        //                NGImagePath += NGsubImagePath;
        //                string imagename = IniStatus.codevalue + "-" + theinx.ToString() + ".jpg";
        //                NGImagePath += imagename;
        //                Util.writelogsss("上传图片路径：" + NGImagePath);

        //                SaveImage(NGImagePath, theinx, 1);
        //                Thread.Sleep(30);
        //                //Util.writelogsss("上传图片名称：" + imagename);

        //                //UploadECCInvoice_Intranet(NGImagePath, imagename);
        //            }
        //            catch (Exception ex)
        //            {
        //                Util.writelogsss(ex.Message);
        //                SetNotifyMessage(string.Format("相机{0}异常图像保存异常", theinx));
        //            }
        //        }
        private void theGHmesModel(string workers)
        {
            try
            {
                string str6 = "{" + "\u0022" + "Ftype" + "\u0022" + ":" + "\u0022" + "FPROJECTID" + "\u0022" + "," + "\u0022" + "Flotno" + "\u0022" + ":" + "\u0022" + IniStatus.WorkOrder
+ "\u0022" + "}";

                //string json2 = JsonConvert.SerializeObject(thebind);                                   //转换info对象为json格式
                Util.writelogsss("getMESset----" + str6);

                //string thepost2 = Post(theurl2, json2);

                object[] args = new object[1];
                args[0] = str6;
                Object obj2 = webService.InvokeWebService(IniStatus.baseUrl, "getMESset", args);

                //string theCTS = PostMethod("/testCheck", thecheck);
                //string theCTS = ConvertToSN(IniStatus.SourceTpye, timesn);
                Util.writelogsss("结果_getMESset----" + obj2);




                //string theCBS = PostMethod("/testResult", thecheck);
                ////string theCTS = ConvertToSN(IniStatus.SourceTpye, timesn);
                //Util.writelogsss("结果_thecheck----" + theCBS);
                //ResultBindModel bindResult = JsonConvert.DeserializeObject<ResultBindModel>(theCBS);
                if (obj2.ToString().Contains("FPROJECTID"))
                {
                    JObject jo3 = (JObject)(JsonConvert.DeserializeObject((string)obj2));
                    string thej2 = System.Convert.ToString(jo3["FPROJECTID"].ToString());
                    
                    IniStatus.prjName = thej2;

                    Util.writelogsss("getMESset成功----");
                    SetNotifyMessage("getMESset成功----");
                }
                else
                {

                    Util.writelogsss("getMESset失败----"+ obj2);
                    SetNotifyMessage("getMESset失败----" + obj2);
                }
            }
            catch (Exception ex)
            {
                Util.writelogsss("getMESset失败----" + ex.Message);
                SetNotifyMessage("getMESset失败----" + ex.Message,true);
            }




            //return "";
        }
        private void Save2DImage(int theinx,string codes, bool there)
        {
            //theimage2d = CameraShowUnitDic[4].HWndUnit.HWndCtrl.getWndImage();
            //theimage2dS = CameraShowUnitDic[4].HWndUnit.HWndCtrl.DumpWindows();
            DateTime dt1 = DateTime.Now;
            string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);


            try
            {
                Util.writelogsss("开始保存2D二ng图");
                codes = Regex.Replace(codes, "[^0-9A-Za-z]", ""); 

                string NGsubImagePath = "";

//                string NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
//"\\NgImage" + "\\相机" + theinx.ToString() + "\\";
                string NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
"\\NgImage" + "\\" + codes + "\\";
                NGImagePath += NGsubImagePath;
                //imageData.CameraImage.WriteImage("tiff", 0, NGImagePath + timeNow + ".tiff");
                if (!there)
                {
                    SaveImage(NGImagePath + codes + "_" + dt1.ToString("HHmmssfff") + ".jpg", theinx, 0);

                }
                else
                {
//                    NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
//"\\OKImage" + "\\相机" + theinx.ToString() + "\\";
                    NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
"\\OKImage" + "\\" + codes + "\\";

                    SaveImage(NGImagePath + codes + "_" + dt1.ToString("HHmmssfff") + ".jpg", theinx, 0);

                }
                //string NGImagePath2 = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机" + theinx.ToString() + "\\";
                string NGImagePath2 = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\" + codes + "\\";
                NGImagePath2 += NGsubImagePath;
                string imagename = codes + "_" + dt1.ToString("HHmmssfff") + "_" + theinx.ToString() + ".jpg";
                NGImagePath2 += imagename;
                Util.writelogsss("上传图片路径：" + NGImagePath2);

                SaveImage(NGImagePath2, theinx, 1);
                Thread.Sleep(30);
                //Util.writelogsss("上传图片名称：" + imagename);
                if(IniStatus.PicUpLoad)
                {
                    NGImagePath = NGImagePath + codes + "_" + dt1.ToString("HHmmssfff") + ".jpg";
                    UploadECCInvoice_Intranet(NGImagePath, codes, imagename);

                }
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("相机{0}异常图像保存异常", theinx));
            }
        }

        //        private void Save3DImage(int theinx,string thesn)
        //        {
        //            //theimage2d = CameraShowUnitDic[4].HWndUnit.HWndCtrl.getWndImage();
        //            //theimage2dS = CameraShowUnitDic[4].HWndUnit.HWndCtrl.DumpWindows();
        //            DateTime dt1 = DateTime.Now;
        //            string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);

        //            try
        //            {
        //                Util.writelogsss("开始保存扫描ng图");

        //                string NGsubImagePath = "";

        //                string NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
        //"/NgImage" + "/相机"+ theinx.ToString() + "/";

        //                NGImagePath += NGsubImagePath + thesn + ".tif";
        //                //SaveImage(NGImagePath + timeNow + ".tiff", the3DImageEvent.CameraIndex, 0);
        //                //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
        //                FileInfo fi = new FileInfo(NGImagePath);
        //                if (!fi.Directory.Exists)
        //                {
        //                    fi.Directory.Create();
        //                }
        //                if (theinx == 1)
        //                {
        //                    theimage1.WriteImage("tiff", 0, NGImagePath);
        //                }
        //                else
        //                {
        //                    theimage2.WriteImage("tiff", 0, NGImagePath);
        //                }
        //                NGImagePath = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机" + theinx.ToString() + "\\";

        //                NGImagePath += NGsubImagePath;
        //                string imagename = thesn + "-" + theinx.ToString() + ".jpg";
        //                NGImagePath += imagename;

        //                fi = new FileInfo(NGImagePath);
        //                if (!fi.Directory.Exists)
        //                {
        //                    fi.Directory.Create();
        //                }

        //                Util.writelogsss("上传图片路径：" + NGImagePath);
        //                if(theinx==1)
        //                {
        //                    //theimageS1.WriteImage("jpeg", 0, NGImagePath);
        //                }
        //                else
        //                {
        //                    theimageS2.WriteImage("jpeg", 0, NGImagePath);
        //                }
        //                Thread.Sleep(30);
        //                //Util.writelogsss("上传图片名称：" + imagename);

        //                //UploadECCInvoice_Intranet(NGImagePath, imagename);

        //                //SaveImage(NGImagePath + timeNow + ".jpg", 1, 1);

        //                //imgSave.WriteImage("jpeg", 0, files);

        //            }
        //            catch (Exception ex)
        //            {
        //                Util.writelogsss(ex.Message);
        //                SetNotifyMessage(string.Format("相机{0}异常图像保存异常", theinx));
        //            }


        //        }

        private void Save3DImage(int theinx, int flaginx, string thesn, bool there)
        {
            //theimage2d = CameraShowUnitDic[4].HWndUnit.HWndCtrl.getWndImage();
            //theimage2dS = CameraShowUnitDic[4].HWndUnit.HWndCtrl.DumpWindows();
            DateTime dt1 = DateTime.Now;
            string project = Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);

            try
            {
                Util.writelogsss("开始保存扫描图");

                string NGsubImagePath = "";
                thesn = Regex.Replace(thesn, "[^0-9A-Za-z]", "");

                string NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
"/NgImage" + "/相机" + theinx.ToString() + "/";

                NGImagePath += NGsubImagePath + thesn + "_"+ dt1.ToString("HHmmssfff") + ".tif";
                //SaveImage(NGImagePath + timeNow + ".tiff", the3DImageEvent.CameraIndex, 0);
                //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
                FileInfo fi = new FileInfo(NGImagePath);
                if (!fi.Directory.Exists)
                {
                    fi.Directory.Create();
                }
                if (!there)
                {
                    if (flaginx == 1)
                    {
                        //theimage1.WriteImage("tiff", 0, NGImagePath);
                        Task.Run(() =>
                        {

                            theimage3d[theinx-3].WriteImage("tiff", 0, NGImagePath);

                        });
                    }
                    else
                    {
                        //theimage21.WriteImage("tiff", 0, NGImagePath);

                    }

                }

                string NGImagePath2 = "D:\\生产图片\\ShowImage\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\相机" + theinx.ToString() + "\\";

                NGImagePath2 += NGsubImagePath;
                string imagename = thesn + "_" + dt1.ToString("HHmmssfff") + "_" + theinx.ToString() + ".jpg";
                NGImagePath2 += imagename;

                fi = new FileInfo(NGImagePath2);
                if (!fi.Directory.Exists)
                {
                    fi.Directory.Create();
                }

                Util.writelogsss("上传图片路径：" + NGImagePath2);

                if (flaginx == 1)
                {
                    //theimageS1.WriteImage("jpeg", 0, NGImagePath);
                    Util.writelogsss("保存截图：" + theinx.ToString());

                    Task.Run(() =>
                    {
                        //string s = Path.GetDirectoryName(files);
                        //Common.FileAct.FileManger.DeleteOverflowFile(Path.GetDirectoryName(files), ngImageCount);
                        theimage3dS[theinx-3].WriteImage("jpeg", 0, NGImagePath2);


                        //theimageS1.Dispose();
                    });


                }
                else
                {
                    //theimageS21.WriteImage("jpeg", 0, NGImagePath);

                }

                Thread.Sleep(30);
                Util.writelogsss("上传图片名称：" + imagename);

                //UploadECCInvoice_Intranet(NGImagePath, imagename);

                //SaveImage(NGImagePath + timeNow + ".jpg", 1, 1);

                //imgSave.WriteImage("jpeg", 0, files);

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("相机{0}异常图像保存异常", theinx));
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
        HImage []hCamImage =new HImage[16];//缓存四次拍照的8张图像

        tagPos2[] curDetachPartPos = new tagPos2[12];
          
        bool bShowResult = false;
        bool[] bCCDIsRuned = new bool[12] { false, false, false, false, false, false, false, false, false, false, false, false };

        List<string>  listMesSN = new List<string>();
        Dictionary<int, string> dicMesSN = new Dictionary<int, string>();
        Dictionary<int, string> dicMesSN2 = new Dictionary<int, string>();

        /// <summary>
        /// 使用异步方式对比图像
        /// </summary>
        /// 
        private async void RunningImage(ImageEventArgs imageData, bool isTest)
        {
            try
            {
                Util.writelogsss("2d相机运行:" + imageData.CameraIndex.ToString());

                if (imageData.CameraImage != null && imageData.CameraImage.IsInitialized())
                {
                    HTuple start = null, end = null;
                    //plcFrm.hReceiveDataEvent2D.Set();
                    //Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set");

                    int idxx = imageData.Command - Command.拍照位置1 + imageData.CameraIndex -1;

                    Util.writelogsss("2d相机运算:" + idxx.ToString());

                    g_bIsOk[idxx - 1] = true;
                    HOperatorSet.CountSeconds(out start);

                    HTuple toolStart = new HTuple(), toolEnd = new HTuple();

                    listRunToolItem.Clear();

                    StatusManger statusManger = StatusManger.Instance;
                    statusManger.RuningStatus = RuningStatus.图像检测中;
                    runningResultArray[idxx - 1] = false;
                    string the2dnamev = "";
                    string the2drev = "";
                    string the2dhedmx = "";
                    string the2dhedmn = "";
                    string the2dhedsd = "";

                    DateTime dt = DateTime.Now;
                    string timeNow = dt.ToString("HH_mm_ss_fff");
                    string dayNow = dt.ToString("yyyy_MM_dd");
                    string project = Path.GetFileNameWithoutExtension
                        (UserSetting.Instance.ProjectPath);
                    //int nidx  = 0;
                    //Util.writelogsss("2d算法运行:" + (idxx - 1).ToString());

                    //await Task.Run(() =>
                    //{

                    //});

                    HOperatorSet.CountSeconds(out toolStart);
                    {
                        BindingList<ToolBase> toobase = ToolsFactory.ToolsDic[idxx];
                        foreach (var item in ToolsFactory.ToolsDic[idxx])
                        {
                            try
                            {
                                if (item is IToolRun && item.Enable)
                                {
                                    if ((btnTestContinus.Text == "连续测试中"))
                                    {
                                        item.Run(imageData.CameraImage);
                                    }
                                    else
                                    {
                                        //bSaveImage = false;
                                        if (item.ShotNo == 1)
                                        //if (item.ShotNo == imageData.Command - Command.拍照位置1 + 1)

                                        {
                                            item.Run(imageData.CameraImage);
                                            g_bIsOk[idxx - 1] &= item.IsOk;
                                            //g_bFinalIsOk &= g_bIsOk[idxx - 1];
                                            item.IsRuned = true;

                                            if (item is Tools.Code1D.Code1DTool)
                                            {
                                                Tools.Code1D.Code1DTool code1DTool = item as Tools.Code1D.Code1DTool;
                                                if (code1DTool.IsUseMes)
                                                {
                                                    if (!dicMesSN.ContainsKey(code1DTool.mes_no))
                                                    {

                                                        dicMesSN.Add(code1DTool.mes_no, item.Result);
                                                        if (item.Result.Length < 8)
                                                        {
                                                            g_bIsOk[idxx - 1] = false;
                                                            //item.IsOk = false;
                                                            g_bFinalIsOk = false;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                    }
                                                }
                                            }
                                            if (item is Tools.Code2D.Code2DTool)
                                            {
                                                Tools.Code2D.Code2DTool code2DTool = item as Tools.Code2D.Code2DTool;
                                                if (code2DTool.IsUseMes)
                                                {
                                                    if (!dicMesSN.ContainsKey(code2DTool.mes_no))
                                                    {

                                                        dicMesSN.Add(code2DTool.mes_no, item.Result);
                                                        if (item.Result.Length < 8)
                                                        {
                                                            g_bIsOk[idxx - 1] = false;
                                                            //item.IsOk = false;
                                                            g_bFinalIsOk = false;

                                                        }

                                                    }
                                                    else
                                                    {
                                                        SetNotifyMessage(item.Name + "请设置正确的条码上传的顺序号", true);
                                                    }
                                                }
                                            }


                                            the2dnamev += item.AllName;
                                            //the2drev += item.Target;
                                            the2dhedmx += item.MaxLimit;
                                            the2dhedmn += item.MinLimit;
                                            the2dhedsd += item.Standar;
                                            if (item.Note == "斑点分析" || item.Note == "PIN针位置")
                                            {
                                                //theFirstre += item.Result;
                                                the2drev += item.Result;
                                                //theheightok += item.Target;
                                                //the3DALLvalue += item.Result;

                                            }
                                            else
                                            {
                                                the2drev += item.Target;

                                                //theheightvalue += item.Target;
                                            }



                                            if (!item.IsOk)
                                            {
                                                //SetNotifyMessage("item.Names:" + item.Names);
                                                //SetNotifyMessage("item.Target:" + item.Target);
                                                //SetNotifyMessage("item.Result:" + item.Result);
                                                //SetNotifyMessage("item.Standar:" + item.Standar);

                                                if (item.Names != "")
                                                {
                                                    string[] therrrr = item.Target.Split(',');
                                                    string[] thenames = item.Names.Split(',');
                                                    string[] therests = item.Result.Split(',');
                                                    string[] thestd = item.Standar.Split(',');
                                                    //SetNotifyMessage("item.Names："+ item.Names);
                                                    //SetNotifyMessage("therrrr.Length:" + therrrr.Length.ToString());

                                                    if (therrrr.Length > 1)
                                                    {
                                                        for (int rr = 1; rr < therrrr.Length; rr++)
                                                        {
                                                            if (therrrr[rr] == "1")
                                                            {
                                                                listNGmsg2D1.Add(item.Name + "," + thenames[rr] + "," + "检测值：" + therests[rr] + "--标准值：" + thestd[rr]);
                                                            }
                                                        }
                                                    }

                                                }
                                            }

                                        }

                                        //else item.IsRuned = false;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Util.writelogsss(ex.Message);

                                //cardItem.OnSetPos(imageData.CameraIndex, new tagPos2(0.0, 0.0, 0.0, 0.0));//是否?要加锁

                                g_bIsOk[idxx - 1] = g_bFinalIsOk = false;
                                Util.Notify(item.Name + "运行异常" /*+ ex.Message*/);
                            }
                            if (item.IsRuned && (item.ShotNo == 1))
                                //if(item.IsRuned && (item.ShotNo == imageData.Command - Command.拍照位置1 + 1))

                                SetNotifyMessage(string.Format("{0}用时:{1:f2}ms,结果:{2}/{3}", item.Name, item.ExecutionTime, item.IsOk ? "OK" : "NG", item.Result), !item.IsOk);
                        }

                        Util.writelogsss("2d算法运行结束:" + (idxx - 1).ToString());


                    }
                    HOperatorSet.CountSeconds(out toolEnd);



                    ////////////////////////////////////////////////////////////////////
                    //FLG:
                    watch.Stop();
                    TimeSpan tm= watch.Elapsed;
                    //SetNotifyMessage("用时" + tm.TotalMilliseconds.ToString());
                    watch.Reset();
                    double toolTime = (toolEnd - toolStart) * 1000.0;
                    //SetNotifyMessage(string.Format("相机{0}图像处理完成用时{1:f2}ms", imageData.CameraIndex, toolTime));
                    //结果判断及显示

                    //SetNotifyMessage("开始显示ng列表");

                    //if (listNGmsg2D1.Count > 0)
                    //{
                    //    SetNotifyMessage("开始显示ng列表2");

                    //    for (int i = 0; i < listNGmsg2D1.Count; i++)
                    //    {
                    //        SetNotifyMessage("开始显示ng列表3");

                    //        string ngmsg = "dfhjsjdkjffjhdk" + "," + listNGmsg2D1[i];
                    //        SetNotifyMessageNG(ngmsg);
                    //        string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //        SaveCSVNG(strCSVPathNG, ngmsg, "");

                    //    }
                    //}


                    if (idxx == 1)
                    {
                        the2d1name = the2dnamev;
                        the2d1re = the2drev;
                        Util.writelogsss("2d1:"+ the2drev);
                        the2d1mx = the2dhedmx;
                        the2d1mn = the2dhedmn;
                        the2d1sd = the2dhedsd;

                    }
                    else if (idxx == 2)
                    {
                        the2d2name = the2dnamev;
                        the2d2re = the2drev;
                        Util.writelogsss("2d2:" + the2drev);
                        the2d2mx = the2dhedmx;
                        the2d2mn = the2dhedmn;
                        the2d2sd = the2dhedsd;

                    }
                    else if (idxx == 5)
                    {
                        the2d3name = the2dnamev;
                        the2d3re = the2drev;
                        Util.writelogsss("2d3:" + the2drev);
                        the2d3mx = the2dhedmx;
                        the2d3mn = the2dhedmn;
                        the2d3sd = the2dhedsd;

                    }
                    else if (idxx == 6)
                    {
                        the2d4name = the2dnamev;
                        the2d4re = the2drev;
                        Util.writelogsss("2d4:" + the2drev);
                        the2d4mx = the2dhedmx;
                        the2d4mn = the2dhedmn;
                        the2d4sd = the2dhedsd;

                    }

                    ShowResult(imageData, toolTime);


                    //if (listNGmsg2D1.Count > 0)
                    //{
                    //    for (int i = 0; i < listNGmsg2D1.Count; i++)
                    //    {
                    //        string timesn = "08-09-0706-05";
                    //        string ngmsg = timesn + "," + listNGmsg2D1[i];
                    //        SetNotifyMessageNG(ngmsg);
                    //        string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                    //        SaveCSVNG(strCSVPathNG, ngmsg, "");

                    //    }

                    //}
                    //listNGmsg2D1.Clear();



                    //showFinalsResult(imageData);
                    if (1 == idxx)
                    {
                        bCCDIsRuned[0] = true;
                        Util.writelogsss("bCCDIsRuned[0]......true");

                    }
                    if (2 == idxx)
                    {
                        bCCDIsRuned[1] = true;
                        Util.writelogsss("bCCDIsRuned[1]......true");

                    }
                    if (5 == idxx)
                    {
                        bCCDIsRuned[4] = true;
                        Util.writelogsss("bCCDIsRuned[4]......true");

                    }
                    if (6 == idxx)
                    {
                        bCCDIsRuned[5] = true;
                        Util.writelogsss("bCCDIsRuned[5]......true");

                    }
                    DoSendCCDResult2Inovance(idxx, g_bIsOk[idxx - 1], 0);


                    //if (bCCDIsRuned[0] && bCCDIsRuned[1] && bCCDIsRuned[2] && bCCDIsRuned[3])
                    //{
                    //    iiddxx = idxx;
                    //    resultnow = g_bIsOk[idxx - 1];

                    //    hReadDataThread2D = new Thread(new ParameterizedThreadStart(ResultDataProc2D));
                    //    hReadDataThread2D.IsBackground = true;
                    //    hReadDataThread2D.Start();

                    //    //DoSendCCDResult2Inovance(idxx, g_bIsOk[idxx - 1], 0);
                    //}

                    //cardItem.OnCCDFinish(imageData.CameraIndex);




                    DateTime dt1 = DateTime.Now;
                    //如果结果异常就保存图像
                    //if (runningResultArray[imageData.CameraIndex - 1] == false)

                    
         //           if (false == g_bIsOk[idxx - 1])
         //           //if(bSaveImage)
         //           {
         //               try
         //               {
         //                   string NGsubImagePath = "";

                    //                   string NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
                    //"\\NgImage" + "\\相机" + idxx.ToString() + "\\";

                    //                   NGImagePath += NGsubImagePath;
                    //                   //imageData.CameraImage.WriteImage("tiff", 0, NGImagePath + timeNow + ".tiff");

                    //                   SaveImage(NGImagePath + timeNow + ".jpg", idxx, 0);

                    //                   NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\ShowImage" + "\\相机" + idxx.ToString() + "\\";

                    //                   NGImagePath += NGsubImagePath;
                    //                   SaveImage(NGImagePath + timeNow + ".jpg", idxx, 1);

                    //               }
                    //               catch (Exception ex)
                    //               {
                    //                   Util.writelogsss(ex.Message);
                    //                   SetNotifyMessage(string.Format("相机{0}异常图像保存异常", imageData.CameraIndex));
                    //               }
                    //           }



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
                    Util.writelogsss(string.Format("相机{0}图像数据为空", imageData.CameraIndex));

                }
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("图像处理异常"));
                //plcFrm.hReceiveDataEvent2D.Set();
                //Util.writelogsss("plcFrm.hReceiveDataEvent2D.Set");

                //int sendnum = 7;
                //plcFrm.sendstHCsj(1217, 312);
                int sendnum = 7;
                //plcFrm.sendstHCsj(1217, 202);
                //plcFrm.sendstHCsj("D0100201002", sendnum);


                //plcFrm.sendstHCsj("D0100201002", sendnum);

            }
            finally
            {
                //指示可以来图像处理
                //dealMREventArray[imageData.Command - Command.拍照位置1 + imageData.CameraIndex].Set();
            }
        }
        private void ResultDataProc2D(object o)
        {
            DoSendCCDResult2Inovance(iiddxx, resultnow, 0);

        }

        private void SaveResult(int index,string sn,string resultng, string path)
        {
            dtResult.Rows.Clear();

            try
            {
                DataRow dr = dtResult.NewRow();
                DateTime dt = DateTime.Now;
                string timeNow = dt.ToString("HH_mm_ss_fff");
                dr["时间"] = timeNow;
                dr["SN号"] = sn;
                dr["结果"] = resultng;

                //dr["良品"] = dtResultShow.Rows[index]["良品"]; //通过名称赋值
                //dr["不良品"] = dtResultShow.Rows[index]["不良品"];
                //dr["总数"] = dtResultShow.Rows[index]["总数"];
                //dr["失败计数"] = dtResultShow.Rows[index]["失败计数"];
                //dr["异常率"] = dtResultShow.Rows[index]["异常率"];
                //dr["节拍时间"] = dtResultShow.Rows[index]["节拍时间"];

                dtResult.Rows.Add(dr);
                Common.FileAct.CsvFiles.AppendWriteCSV(dtResult, path);
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("运行结果保存出现异常"));
            }
        }

        private void SaveResult(int index, string path)
        {
            dtResult.Rows.Clear();

            try
            {
                DataRow dr = dtResult.NewRow();
                DateTime dt = DateTime.Now;
                string timeNow = dt.ToString("HH_mm_ss_fff");
                dr["时间"] = timeNow;
                dr["SN号"] = timeNow;

                dr["良品"] = dtResultShow.Rows[index]["良品"]; //通过名称赋值
                dr["3D不良"] = dtResultShow.Rows[index]["3D不良"];
                dr["不良"] = dtResultShow.Rows[index]["不良"];
                dr["总数"] = dtResultShow.Rows[index]["总数"];
                //dr["失败计数"] = dtResultShow.Rows[index]["失败计数"];
                //dr["异常率"] = dtResultShow.Rows[index]["异常率"];
                //dr["节拍时间"] = dtResultShow.Rows[index]["节拍时间"];

                dtResult.Rows.Add(dr);
                Common.FileAct.CsvFiles.AppendWriteCSV(dtResult, path);
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("运行结果保存出现异常"));
            }
        }

        private void showFinalsResult(ImageEventArgs imageData)
        {
            bool bRunFinish = true;

            int ncount = ToolsFactory.ToolsDic.Count;
            int ncount1= ToolsFactory.ToolsDic[imageData.CameraIndex].Count;

            if (bShowResult)
            {
                //SetNotifyMessage("1111");
                return;
            }
            //CameraManger.CameraDic.Count
            //for (int i = 0; i < ToolsFactory.ToolsDic.Count; i++)
            for (int i = 0; i < CameraManger.CameraDic.Count; i++)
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
                DateTime dt1 = DateTime.Now;
                //DateTime dt = DateTime.Now;
                //string timeNow = dt.ToString("HH_mm_ss_fff");
                //string dayNow = dt.ToString("yyyy_MM_dd");
                string project = Path.GetFileNameWithoutExtension
    (UserSetting.Instance.ProjectPath);
                //string path = "D:\\生产图片\\" + dt1.ToString("yyyyMMdd") + "\\" + project +
     //"\\运行数据" + "\\" + project + "_相机" + imageData.CameraIndex + ".csv";

                //string path = string.Format("D:\\data\\{0}\\{1}\\{2}\\{3}\\运行数据\\{3}_相机{4}_{5}.csv", dt1.Year,dt1.Month,dt1.Day,project, imageData.CameraIndex, dayNow);

                int index = imageData.CameraIndex - 1;
                //SaveResult(0, SN,"NG", path);


                //SendSNTo3D = SN;
                //SendWinformMessage(SendSNTo3D);


                //listMesSN.Clear();

                bShowResult = true;
                //if (g_bFinalIsOk) ok_count++;
                //else ng_count++;
                ////if (bCCDIsRuned[0] && bCCDIsRuned[1] && bCCDIsRuned[1] && bCCDIsRuned[0])
                //if (g_bFinalIsOk)//
                //{
                //    //Thread.Sleep(3000);
                //    //SendKeys.Send("(" + mes_SN + ")");
                //    //Thread.Sleep(500);
                //    //SendKeys.Send("{ENTER}");
                   
                //    //timer_Send_Keys.Enabled = true;

                //}
                ////listMesSN.Clear();
                ////dicMesSN.Clear();

                //DgvResultShow();
            }
        }

        private void DgvResultShow()
        {
            DataRow dr = dtResultShow.Rows[0];
            
            //int total = ok_count + ng_count3d + ng_count2d;
            //int total = ok_count + ng_count2d;
            int total = totalnum;

            if (count_2d > 0)
            {


                double Percenttp = 100 * (count_3d - ng_2d) / (double)count_3d;

                dr["OK"] = ok_count.ToString();
                dr["2D不良"] = ng_2d.ToString();
                dr["2D良率"] = Percenttp.ToString("f1") + "%";


                //dr["总数"] = total.ToString();

                //dr["良品"] = ok_count.ToString() + " (" + okPercent.ToString("f1") + "%)";
                //dr["3D不良"] = ng_count3d.ToString() + " (" + Percent3D.ToString("f1") + "%)";
                //dr["不良"] = ng_count2d.ToString() + " (" + Percent2D.ToString("f1") + "%)";
                //dr["总数"] = total.ToString();
            }
            else
            {
                dr["OK"] = "0";
                dr["2D不良"] = "0";
                dr["2D良率"] = "0";
            }

            if (count_3d > 0)
            {

                double Percentzk = 100 * (count_3d - ng_3d) / (double)count_3d;

                //{
                //    DataRow dr = dtResultShow.NewRow();
                //    dr["中框总数"] = 0;
                //    dr["中框不良"] = 0;
                //    dr["中框良率"] = 0;
                //    dr["屏幕总数"] = 0;
                //    dr["屏幕不良"] = 0;
                //    dr["屏幕良率"] = 0;
                //    //dr["相机"] = "相机" + (i + 1);

                //    dtResultShow.Rows.Add(dr);
                //}
                dr["总数"] = count_3d.ToString();
                dr["3D不良"] = ng_3d.ToString();
                dr["3D良率"] = Percentzk.ToString("f1") + "%";



                //dr["总数"] = total.ToString();

                //dr["良品"] = ok_count.ToString() + " (" + okPercent.ToString("f1") + "%)";
                //dr["3D不良"] = ng_count3d.ToString() + " (" + Percent3D.ToString("f1") + "%)";
                //dr["不良"] = ng_count2d.ToString() + " (" + Percent2D.ToString("f1") + "%)";
                //dr["总数"] = total.ToString();
            }
            else
            {
                dr["总数"] = "0";
                dr["3D不良"] = "0";
                dr["3D良率"] = "0";
            }


            //if (total >0)
            //{
            //    double okPercent = 100 * ok_count / (double)total;
            //    double Percent2D = 100 * ng_count2d / (double)total;
            //    double Percent3D = 100 * ng_count3d / (double)total;

            //    double Percenttp = 100 * (count_2d - ng_2d)/ (double)count_2d;
            //    double Percentzk = 100 * (count_3d - ng_3d) / (double)count_3d;

            //    //{
            //    //    DataRow dr = dtResultShow.NewRow();
            //    //    dr["中框总数"] = 0;
            //    //    dr["中框不良"] = 0;
            //    //    dr["中框良率"] = 0;
            //    //    dr["屏幕总数"] = 0;
            //    //    dr["屏幕不良"] = 0;
            //    //    dr["屏幕良率"] = 0;
            //    //    //dr["相机"] = "相机" + (i + 1);

            //    //    dtResultShow.Rows.Add(dr);
            //    //}
            //    dr["中框总数"] = count_3d.ToString();
            //    dr["中框不良"] = ng_3d.ToString();
            //    dr["中框良率"] = Percentzk.ToString("f1") + "%";
            //    dr["屏幕总数"] = count_2d.ToString();
            //    dr["屏幕不良"] = ng_2d.ToString();
            //    dr["屏幕良率"] = Percenttp.ToString("f1") + "%";


            //    //dr["总数"] = total.ToString();

            //    //dr["良品"] = ok_count.ToString() + " (" + okPercent.ToString("f1") + "%)";
            //    //dr["3D不良"] = ng_count3d.ToString() + " (" + Percent3D.ToString("f1") + "%)";
            //    //dr["不良"] = ng_count2d.ToString() + " (" + Percent2D.ToString("f1") + "%)";
            //    //dr["总数"] = total.ToString();
            //}
            //else
            //{
            //    dr["中框总数"] = "0";
            //    dr["中框不良"] = "0";
            //    dr["中框良率"] = "0";
            //    dr["屏幕总数"] = "0";
            //    dr["屏幕不良"] = "0";
            //    dr["屏幕良率"] = "0";



            //    //dr["良品"] = ok_count.ToString() ;
            //    //dr["3D不良"] = ng_count3d.ToString();
            //    //dr["不良"] = ng_count2d.ToString();
            //    //dr["总数"] = total.ToString();
            //    //dgvResultShow.Refresh();
            //}

            
        }
        private void ShowResult(ImageEventArgs imageData, double time)
        {
            try
            {
                int idx = imageData.Command - Command.拍照位置1 + imageData.CameraIndex - 1;

                HWndCtrl hWndCtrl = CameraShowUnitDic[idx].HWndUnit.HWndCtrl;

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");

                Util.writelogsss("ChangeGraphicSettings:" + idx.ToString());

                hWndCtrl.AddIconicVar(imageData.CameraImage);
                Util.writelogsss("AddIconicVar:" + idx.ToString());

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "red");
                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                foreach (var item in ToolsFactory.ToolsDic[idx])
                {
                    if (item.IsRuned )
                    {
                        if ((item.ShotNo == 1))
                        //if ((item.ShotNo == imageData.Command - Command.拍照位置1 + 1))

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

                Util.writelogsss("ToolsFactory.ToolsDic:" + idx.ToString());

                HWndMessage message = null;
                //if (bRunFinish)
                {
                    ToolBase toolErr = ToolsFactory.ToolsDic[idx].ToList().Find(
                        x => x.IsOk == false && x is IToolRun);

                    
                    if (g_bIsOk[idx - 1])
                    {
                        runningResultArray[idx - 1] = true;
                        message = new HWndMessage("OK", hWndCtrl.ImageHeight - 800, hWndCtrl.ImageWidth - 1000, 50, "green");
                        //message = new HWndMessage("OK", 40, 20, 140, "green");

                        //ok_count++;
                    }
                    else
                    {
                        runningResultArray[idx - 1] = false;
                        //ng_count++;
                        //dr["不良品"] = ng.ToString();

                        //if (StatusManger.Instance.IsInterlocking && CameraManger.CameraDic.ContainsKey(imageData.CameraIndex))
                        //{
                        //   CameraManger.CameraDic[imageData.CameraIndex].Output();
                        //}
                        //SetNotifyMessage(string.Format("工具{0}图像处理检测到异常", toolErr.Name),true);
                        message = new HWndMessage("NG", hWndCtrl.ImageHeight - 800, hWndCtrl.ImageWidth - 1000, 50, "red");
                        //message = new HWndMessage("NG", 40, 20, 140, "red");
                    }
                    hWndCtrl.AddIconicVar(message);

                   //plcFrm.hReceiveDataEvent.Set();
                    //Util.Notify("等待产品...");
                }
                hWndCtrl.ResetWindow();

                hWndCtrl.Repaint();
                Util.writelogsss("hWndCtrl.Repaint:" + idx.ToString());

                UpdateDgvColor(idx);
                CameraShowUnitDic[idx].DgvTool.Refresh();
            }

            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("相机{0}图像数据显示异常", imageData.CameraIndex));
            }
        }
        private void Show3DResult(ImageEventArgs imageData, double time)
        {
            try
            {
                int idx = imageData.Command - Command.拍照位置1 + 1;
                Util.writelogsss("Show3DResult:" + idx.ToString());

                HWndCtrl hWndCtrl = CameraShowUnitDic[idx].HWndUnit.HWndCtrl;

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
                hWndCtrl.AddIconicVar(imageData.CameraImage);

                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "red");
                hWndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                //int idx = imageData.CameraIndex - 1;
                foreach (var item in ToolsFactory.ToolsDic[idx])
                {
                    if (item.IsRuned)
                    {
                        if ((item.ShotNo == 1))
                        //if ((item.ShotNo == imageData.Command - Command.拍照位置1 + 1))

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

                Util.writelogsss("Show3DResult:"+ imageData.CameraIndex.ToString());

                HWndMessage message = null;
                //if (bRunFinish)
                {
                    ToolBase toolErr = ToolsFactory.ToolsDic[idx].ToList().Find(
                        x => x.IsOk == false && x is IToolRun);


                    if (g_bIsOk[idx - 1])
                    {
                        runningResultArray[idx - 1] = true;
                        message = new HWndMessage("OK", hWndCtrl.ImageHeight - 800, hWndCtrl.ImageWidth - 1000, 50, "green");
                        //message = new HWndMessage("OK", 40, 20, 140, "green");

                        //ok_count++;
                    }
                    else
                    {
                        runningResultArray[idx - 1] = false;
                        //ng_count++;
                        //dr["不良品"] = ng.ToString();

                        //if (StatusManger.Instance.IsInterlocking && CameraManger.CameraDic.ContainsKey(imageData.CameraIndex))
                        //{
                        //   CameraManger.CameraDic[imageData.CameraIndex].Output();
                        //}
                        //SetNotifyMessage(string.Format("工具{0}图像处理检测到异常", toolErr.Name),true);
                        message = new HWndMessage("NG", hWndCtrl.ImageHeight - 800, hWndCtrl.ImageWidth - 1000, 50, "red");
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

            }

            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("相机{0}图像数据显示异常", imageData.CameraIndex));
            }
        }

        private void SendWinformMessage(string messs)
        {
            string text = messs;
            CopyDataStruct cds;
            cds.dwData = (IntPtr)1; //这里可以传入一些自定义的数据，但只能是4字节整数      
            cds.lpData = text;    //消息字符串
            cds.cbData = System.Text.Encoding.Default.GetBytes(text).Length + 1;
            //注意，这里的长度是按字节来算的
            SendMessage(FindWindow(null, "平板螺丝浮高3D检测"), WM_COPYDATA, 0, ref cds);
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

        private void SaveImage( string files, int cameraIndex,int showng)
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

            if(showng>0)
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

        private void ChangeSize(int index)
        {
            //txtCurrentCamera.Text = "无";
            if (index == -1)
            {
                foreach (var item in CameraShowUnitDic.Values)
                {
                    //item.HWndUnit.Parent = tabPanel;
                }

                //tabPanel.BringToFront();
                //tabPanel.Dock = DockStyle.Fill;
                //panelHWndMax.Dock = DockStyle.None;


                //splitContainer3.BringToFront();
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
                //this.tabPanel.Controls.Remove(CameraShowUnitDic[index].HWndUnit);
                CameraShowUnitDic[index].HWndUnit.Parent = panelHWndMax;

                panelHWndMax.BringToFront();
                CameraShowUnitDic[index].HWndUnit.BringToFront();
                panelHWndMax.Dock = DockStyle.Fill;
                //tabPanel.Dock = DockStyle.None;
                if (CameraManger.CameraDic.ContainsKey(index))
                {
                    cameraSelect = CameraManger.CameraDic[index];
                }
                //工具设置
                panelDgvTools.Controls.Clear();
                if (ToolsFactory.ToolsDic.ContainsKey(index) == false)
                {
                    BindingList<ToolBase> tool = new BindingList<ToolBase>();
                    ToolsFactory.ToolsDic.Add(index, tool);
                }
                CameraShowUnitDic[index].DgvTool.DataSource = ToolsFactory.ToolsDic[index];
                //foreach (var item in ToolsFactory.ToolsDic[index])
                //{
                //    if (item.Note == "螺丝浮高检测")
                //    {
                //        item.Run(item.TestImage);
                //        //theheightok += item.Target;
                //    }
                //}

                    //ToolsFactory.ToolsDic[index].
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
            Util.writelogsss("软件开始启动---------------------------------------------------");

            dataGridViewMessage.AllowUserToResizeRows = false;

            for (int i = 0; i < 8; i++)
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
            LoginSetting(isLogin);
            int width = (int)(dataGridViewMessage.Width / 3.2);
            dataGridViewMessage.Columns[0].Width = width;

            int width2 = (int)(dataGridViewMessage2.Width / 3.2);
            dataGridViewMessage2.Columns[0].Width = width2;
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

            //打开相机
            await Task.Run(() =>
            {
                try
                {

                    if (CameraManger.Open())
                    {

                        int cameraCount = IniStatus.Instance.CamearCount;
                        Util.writelogsss("cameraCount:" + cameraCount.ToString());

                        List<int> cameraList = new List<int>();
                        for (int i = 0; i < cameraCount; i++)
                        {
                            //cameraList.Add(i + 1);
                            cameraList.Add(i + 1);


                        }
                        Dictionary<int, CameraBase> cameraDic = CameraManger.CameraDic;
                        foreach (var item in cameraList)
                        {
                            if (cameraDic.ContainsKey(item) == false)
                            {
                                StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                                Common.Util.writelogsss("相机序号设置异常:" + item.ToString());

                                Common.Util.Notify("相机序号设置异常", true);
                                //return;
                            }
                        }
                        if (cameraDic.Count == cameraCount)
                        {
                            Common.Util.Notify("相机初始化完成");
                            Common.Util.writelogsss("相机初始化完成");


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
                    Common.Util.writelogsss("相机打开出现异常"+ex.Message);
                    StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                    Common.Util.Notify("相机打开出现异常");
                }

                //try
                //{
                //    IOSerial.Instance.Rs232Param = UserSetting.Instance.IoRs232Param;
                //    if (UserSetting.Instance.IoRs232Param.Use)
                //    {
                //        IOSerial.Instance.InitSerial();
                //    }
                //}
                //catch (Exception ex)
                //{
                //    Common.Util.writelogsss(ex.Message);
                //    StatusManger.Instance.RuningStatus = RuningStatus.系统异常;
                //    Common.Util.Notify("io输出串口打开异常");
                //}

            });
            //hqmes.init();
            LoadProject();


            try
            {
                IPAddress ip = IPAddress.Parse("192.168.31.100");
                clientSockets[0] = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSockets[0].Connect(new IPEndPoint(ip, 2001)); //配置服务器IP与端口  
                                                                    //Console.WriteLine("连接服务器成功");
                SetNotifyMessage("连接读码器成功");

                Util.writelogsss("连接读码器成功");

            }
            catch
            {
                //Console.WriteLine("连接服务器失败，请按回车键退出！");
                Util.writelogsss("连接读码器失败");
                SetNotifyMessage("连接读码器失败");

                //return;
            }

            if (IniStatus.theMES == "WENTAI")
            {
                try
                {
                    //Module1.writelog("New wingtech.WMI----实例化");
                    WebReferences = new wingtech.WMI();
                    //ListBox1.Items.Add("服务器地址-" + Module1.WebReferences.Url.ToString());
                    //Module1.writelog("服务器地址-" + Module1.WebReferences.Url.ToString());
                    Common.Util.Notify("实例化服务器地址-" + WebReferences.Url.ToString());
                    Common.Util.writelogsss("实例化服务器地址-" + WebReferences.Url.ToString());

                }
                catch (Exception ex)
                {
                    MessageBox.Show("连接数据库失败：" + ex.ToString());
                }
                GongdanNow.Text = IniStatus.szFpWOName;
                bangdingMes();
            }
            if (IniStatus.theMES == "HUAQIN")
            {

            }
            try
            {
                checkBox3.Checked = true;

                checkBox2.Checked = false;
                checkBox1.Checked = false;

                SetNotifyMessage("开始初始化MES");
                Util.writelogsss("开始初始化MES");
                IniStatus.hqmes = new hq_mes();
                string text = IniStatus.hqmes.init();
                SetNotifyMessage(text);
                Util.writelogsss(text);
                if (text.Contains("ok_"))
                {
                    SetNotifyMessage("MES链接成功");
                    Util.writelogsss("MES链接成功");
                    //btn_mesState.BackColor = Color.Green;
                    //btn_mesState.Text = "MES在线";
                }
                else if (text.Contains("ngngng_"))
                {
                    SetNotifyMessage("MES链接失败");
                    Util.writelogsss("MES链接失败");
                    //btn_mesState.BackColor = Color.Red;
                    //btn_mesState.Text = "MES离线";
                }
            }
            catch (Exception ex)
            {
                SetNotifyMessage("IniStatus.hqmes：" + ex.ToString(), true);
                Util.writelogsss("IniStatus.hqmes：" + ex.ToString());
            }
            //InitDgvShow();
            //ChangeSize(1);
            timerInit.Enabled = true;
            string[] lines = File.ReadAllLines(strPath, System.Text.Encoding.Default);
            //Global.Log.Write(lines[0] + "," + lines[3]);

            //List<>
            codesave = new List<string>(lines);

            string[] lines2 = File.ReadAllLines(strPath33, System.Text.Encoding.Default);
            codemes = new List<string>(lines2);


            InitPointTablte();
            re2DbeUsed.result2duse = false;
            re2DbeUsed.result2dget = false;
            hReceiveResult2D2.Set();
            hReceiveResult.Reset();


            if (IniStatus.theMES == "WENTAI")
            {
                theGHmesModel(IniStatus.WorkOrder);
                IniStatus.themac = GetMACAddress().Replace(":", "-");
                Util.writelogsss("theGHmesModel:" + IniStatus.prjName);
                SetNotifyMessage("theGHmesModel:" + IniStatus.prjName);
                Util.writelogsss("GetMACAddress:" + IniStatus.themac);
                GongdanNow.Text = IniStatus.WorkOrder;

                checkBox3.Checked = false;

                checkBox2.Checked = false;
                checkBox1.Checked = true;

            }


            GongdanNow.Text = IniStatus.WorkOrder;



            //SetNotifyMessage("GetMACAddress:" + IniStatus.themac);
            textBox1.Text = IniStatus.pointvalue1.ToString();
            textBox2.Text = IniStatus.pointvalue2.ToString();
            textBox3.Text = IniStatus.pointvalue10.ToString();
            textBox4.Text = IniStatus.pointvalue20.ToString();

            numericUpDown1.Value = IniStatus.Grab3DNum;
            numericUpDown2.Value = IniStatus.GrabPPNum;
            if (IniStatus.theMES == "GUANGHONG")
            {
                checkBox2.Checked = true;
                checkBox1.Checked = false;
                checkBox3.Checked = false;

            }


            //////////////////////////////////////////////////////////////////////////////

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

            //    this.serialPort1.Write("SA0100SB0100SC0100SD0100#");
            //    Thread.Sleep(100);
            //    //this.serialPort2.Write("SA0190SB0190SC0190SD0190#");
            //    //Thread.Sleep(100);
            //}
            //catch (Exception ex)
            //{
            //    //Common.Util.writelogsss(ex.Message);
            //    Util.writelogsss(ex.Message);

            //}

        }
        // 数据接收事件处理
        private static void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort serialPort = (SerialPort)sender;
            string data = serialPort.ReadExisting(); // 读取数据
            Util.writelogsss($"从 {serialPort.PortName} 接收到数据: {data}");
        }

        // 发送数据到指定串口
        private void SendSocket(Socket clientSocket, int num)
        {
            string sendMessage = "start";

            clientSocket.Send(Encoding.ASCII.GetBytes(sendMessage));
            //Console.WriteLine("向服务器发送消息：{0}" + sendMessage);
            Util.writelogsss("向读码器"+ num.ToString()+"发送消息：" + sendMessage);

            byte[] result = new byte[1024];
            //通过clientSocket接收数据  
            int receiveLength = clientSocket.Receive(result);
            string THE1D = Encoding.ASCII.GetString(result, 0, receiveLength);
            //Util.writelogsss("接收服务器消息：" + THE1D);
            theCodere[num - 1] = 1;

            if (THE1D.Length < 7)
            {
                Thread.Sleep(300);

                clientSocket.Send(Encoding.ASCII.GetBytes(sendMessage));
                //Console.WriteLine("向服务器发送消息：{0}" + sendMessage);
                Util.writelogsss("向读码器" + num.ToString() + "发送消息2：" + sendMessage);

                //通过clientSocket接收数据  
                int receiveLength2 = clientSocket.Receive(result);
                THE1D = Encoding.ASCII.GetString(result, 0, receiveLength2);
                if (THE1D.Length < 7)
                {
                    Thread.Sleep(300);

                    clientSocket.Send(Encoding.ASCII.GetBytes(sendMessage));
                    //Console.WriteLine("向服务器发送消息：{0}" + sendMessage);
                    Util.writelogsss("向读码器" + num.ToString() + "发送消息3：" + sendMessage);

                    //通过clientSocket接收数据  
                    int receiveLength3 = clientSocket.Receive(result);
                    THE1D = Encoding.ASCII.GetString(result, 0, receiveLength3);

                    if (THE1D.Length < 7)
                    {
                        Util.writelogsss("读码器" + num.ToString() + "获取条码失败：" + THE1D);



                        theCodere[num - 1] = 2;

                    }
                }
            }
            Util.writelogsss("读码器" + num.ToString() + "获取条码：" + THE1D);
            //plcFrm.sendstHCsj(1226, 1);
            if(THE1D.Length > 17)
            {
                THE1D = THE1D.Substring(6, 12);
            }
            Util.writelogsss("读码器" + num.ToString() + "截取后条码：" + THE1D);

            theCode[num - 1] = THE1D;
            plcFrm.sendstStringsj(4300, THE1D);
            Thread.Sleep(100);
        }
        private void getPLCcode()
        {

            string theee = plcFrm.readstStringsj(4350, 24);

            string pattern = "[A-Za-z0-9]";
            MatchCollection listss = Regex.Matches(theee, pattern);
            string theee2 = "";
            foreach (var v in listss)
            {
                theee2 += v.ToString();
            }
            theusecode = theee2;

            Util.writelogsss("通道1PLC获取条码：" + theusecode);
        }
        private static void SendData(SerialPort serialPort, string data)
        {
            if (serialPort.IsOpen)
            {
                serialPort.WriteLine(data);
                Util.writelogsss($"数据已发送到 {serialPort.PortName}: {data}");

            }
            else
            {
                Util.writelogsss($"串口 {serialPort.PortName} 未打开，无法发送数据。");

            }
        }
        private void LightProc(object o)
        {



            while(true)
            {
                thekong++;

                //if (proisrun)
                //{
                //    thekong = 0;
                //    proisrun = false;
                //}
                if(thekong>= 12000 && proisrun)
                {
                    this.serialPort1.Write("SA0000SB0000SC0000SD0000#");
                    Thread.Sleep(100);
                    //this.serialPort2.Write("SA0000SB0000SC0000SD0000#");
                    //Thread.Sleep(100);
                    thekong = 12000;
                    proisrun = false;

                }
                Thread.Sleep(100);

            }
        }


        private void bangdingMes()
        {
            try
            {
                string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
                    + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6028" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
                    + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "baj_c02\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
                //ListBox1.Items.Add("绑定-str1-" + str1);
                SetNotifyMessage("服务器地址：" + "绑定-str1-" + str1);
                Util.writelogsss("服务器地址：" + "绑定-str1-" + str1);

                string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                //ListBox1.Items.Add("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);
                SetNotifyMessage("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);
                Util.writelogsss("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);


                string str2 = WebReferences.WMI01(str11);
                //ListBox1.Items.Add("绑定-str2-WebReferences.WMI01(str11)--" + str2);
                //SetNotifyMessage("绑定-str2-WebReferences.WMI01(str11)--" + str2);
                //Util.writelogsss("绑定-str2-WebReferences.WMI01(str11)--" + str2);

                //ListBox1.Items.Add("绑定-str2-前三十位数--" + Strings.Left(str2, 30));
                SetNotifyMessage("绑定-str2-前三十位数--" + Strings.Left(str2, 300));
                Util.writelogsss("绑定-str2-前三十位数--" + Strings.Left(str2, 300));

                string ss = "";
                //ss = "{" & Chr(34) & "state" & Chr(34) & ":" & Chr(34) & "true" & Chr(34) & "," & Chr(34) & "content" & Chr(34) & ":" & Chr(34) & "{" & Chr(34) & "BAJ_MO" & Chr(34) & ":" & Chr(34) & "[{" _
                //    & Chr(34) & "baj_n01" & Chr(34) & ":" & Chr(34) & "314" & Chr(34) & "," _
                //     & Chr(34) & "baj_c02" & Chr(34) & ":" & Chr(34) & "100000201316" & Chr(34) & "," _
                //      & Chr(34) & "baj_c03" & Chr(34) & ":" & Chr(34) & "K91813DA1_1_GOLD_CK" & Chr(34) & "," _
                //       & Chr(34) & "baj_c04" & Chr(34) & ":" & Chr(34) & "0" & Chr(34) & "," _
                //        & Chr(34) & "baj_c05" & Chr(34) & ":" & Chr(34) & "813QZ4??????????" & Chr(34) & "," _
                //         & Chr(34) & "baj_c06" & Chr(34) & ":" & Chr(34) & "0" & Chr(34) & "," _
                //          & Chr(34) & "baj_c07" & Chr(34) & ":" & Chr(34) & "" & Chr(34) & "," _
                //           & Chr(34) & "baj_c08" & Chr(34) & ":" & Chr(34) & "GOLD" & Chr(34) & "," _
                //            & Chr(34) & "baj_c9" & Chr(34) & ":" & "," _
                //             & Chr(34) & "baj_c10" & Chr(34) & ":" & Chr(34) & "SW_K91813DA1_20180913212948_prd_stable_fvcs_rebuilt_stable" & Chr(34) & "," _
                //              & Chr(34) & "baj_c11" & Chr(34) & ":" & Chr(34) & "2000" & Chr(34) & ","

                //If InStr(ss, "true") Then
                //    testModel = ss.Substring(InStrRev(ss, "baj_c03") + 10, 20)
                //    testModel = testModel.Replace(Chr(34), "")
                //    testModel = testModel.Replace(",", "")

                //    ' testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
                //    ListBox1.Items.Add("testModel-" & testModel)
                //    writelog("testModel-" & testModel)
                //End If

                ss = Strings.Left(str2, 400);
                if (ss.Contains("true"))
                {
                    //ListBox1.Items.Add("绑定-str2包含true");
                    SetNotifyMessage("绑定-str2包含true");
                    Util.writelogsss("绑定-str2包含true");

                    IniStatus.testModel = ss.Substring(System.Convert.ToInt32(Strings.InStrRev(ss, "baj_c03", -1, (Microsoft.VisualBasic.CompareMethod)0) + 10), 20);
                    //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
                    //ListBox1.Items.Add("绑定-testModel-提取第一步：baj_c03" + IniStatus.testModel);
                    SetNotifyMessage("绑定-testModel-提取第一步：baj_c03" + IniStatus.testModel);
                    Util.writelogsss("绑定-testModel-提取第一步：baj_c03" + IniStatus.testModel);

                    IniStatus.testModel = IniStatus.testModel.Replace('\u0022', '\0');
                    //ListBox1.Items.Add("绑定-testModel-提取第二步：去掉影号" + Module1.testModel);
                    SetNotifyMessage("绑定-testModel-提取第二步：去掉影号" + IniStatus.testModel);
                    Util.writelogsss("绑定-testModel-提取第二步：去掉影号" + IniStatus.testModel);

                    IniStatus.testModel = IniStatus.testModel.Replace(",", "");
                    IniStatus.testModel = IniStatus.testModel.Replace(" ", "");
                    IniStatus.testModel = IniStatus.testModel.Trim();
                    showTestmode.Text = IniStatus.testModel;
                    GongdanNow.Text = IniStatus.szFpWOName;
                    //ListBox1.Items.Add("绑定-testModel-提取第三步：去掉，" + Module1.testModel);
                    SetNotifyMessage("绑定-testModel-提取第三步：去掉，" + IniStatus.testModel);
                    Util.writelogsss("绑定-testModel-提取第三步：去掉，" + IniStatus.testModel);

                    //ListBox1.Items.Add("绑定-testModel-" + Module1.testModel);
                    SetNotifyMessage("绑定-testModel-" + IniStatus.testModel);
                    Util.writelogsss("绑定-testModel-" + IniStatus.testModel);

                }
                else
                {
                    //ListBox1.Items.Add("绑定-str2不包含true");
                    SetNotifyMessage("绑定-str2不包含true");
                    Util.writelogsss("绑定-str2不包含true");

                }
                string thecurr = "";
                if (IniStatus.currentstation2 != "0000")
                {
                    thecurr = IniStatus.currentstation2;
                }
                else if (IniStatus.currentstation != "0000")
                {
                    thecurr = IniStatus.currentstation;
                }
                else
                {
                    thecurr = IniStatus.currentstation3;
                }


                string str3 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
                + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6026" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
                + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "bag_c01\\" + "\u0022" + ":\\" + "\u0022" + thecurr + "\\" + "\u0022" + "," + "\\" + "\u0022" + "baj_c02\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
                //ListBox1.Items.Add("str3-" + str3);
                SetNotifyMessage("绑定-str3-" + str3);
                Util.writelogsss("绑定-str3-" + str3);

                string str4 = AES256_Encrypt(str3, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                //ListBox1.Items.Add("str4-AES256_Encrypt(str3, a7x3qsz12edc45tgfrbi67yhnmju89i9)-" + str4);
                SetNotifyMessage("绑定-str4-AES256_Encrypt(str3, a7x3qsz12edc45tgfrbi67yhnmju89i9)-" + str4);
                Util.writelogsss("绑定-str4-AES256_Encrypt(str3, a7x3qsz12edc45tgfrbi67yhnmju89i9)-" + str4);

                string str6 = WebReferences.WMI01(str4);
                //ListBox1.Items.Add("绑定-str6- WebReferences.WMI01(str4)-" + str6);
                SetNotifyMessage("绑定-str6- WebReferences.WMI01(str4)-" + str6);
                Util.writelogsss("绑定-str6- WebReferences.WMI01(str4)-" + str6);

                string strkeypartlist = "";

                //str6 = "{" & Chr(34) & "state" & Chr(34) & ":" & Chr(34) & "true" & Chr(34) & "," & Chr(34) & "content" & Chr(34) & ":" & Chr(34) & "{" & Chr(34) & "BAJ_MO" & Chr(34) & ":" & Chr(34) & "[{" _
                //    & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "sssss" & Chr(34) & "," _
                //    & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //    & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Imi_1" & Chr(34) & "," _
                //     & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "02" & Chr(34) & "," _
                //       & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "Imei_1" & Chr(34) & "," _
                //    & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //    & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Imi_1" & Chr(34) & "," _
                //     & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
                //      & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "GiftBoxMaterial1" & Chr(34) & "," _
                //          & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //          & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //       & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
                //        & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "OperationGuide" & Chr(34) & "," _
                //        & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //        & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //         & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
                //          & Chr(34) & "bai_c03" & Chr(34) & ":" & Chr(34) & "Guarantee" & Chr(34) & "," _
                //          & Chr(34) & "bai_c02" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //          & Chr(34) & "bai_c04" & Chr(34) & ":" & Chr(34) & "Im_1" & Chr(34) & "," _
                //           & Chr(34) & "bai_c05" & Chr(34) & ":" & Chr(34) & "01" & Chr(34) & "," _
                //            & Chr(34) & "ba6_c03" & Chr(34) & ":" & "," _
                //             & Chr(34) & "baj_c10" & Chr(34) & ":" & Chr(34) & "SW_K91813DA1_20180913212948_prd_stable_fvcs_rebuilt_stable" & Chr(34) & "," _
                //              & Chr(34) & "baj_c11" & Chr(34) & ":" & Chr(34) & "2000" & Chr(34) & ","



                string ss1 = "";
                if (str6.IndexOf("true") + 1 > 0)
                {
                    IniStatus.keypartlistnum = 0;
                    //ListBox1.Items.Add("绑定-keypartlistnum-" + System.Convert.ToString(Module1.keypartlistnum));
                    SetNotifyMessage("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));
                    Util.writelogsss("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));

                    while (true)
                    {
                        if (str6.IndexOf("bai_c03") + 1 > 0)
                        {
                            strkeypartlist = str6.Substring(str6.IndexOf("bai_c03") + 10, 20);
                            Util.writelogsss("绑定-strkeypartlist-" + strkeypartlist);

                            strkeypartlist = strkeypartlist.Substring(0, Strings.InStrRev(strkeypartlist, ",", -1, (Microsoft.VisualBasic.CompareMethod)0) - 2);
                            Util.writelogsss("绑定-strkeypartlist-" + strkeypartlist);

                            try
                            {
                                strkeypartlist = strkeypartlist.Replace('\u0022', '\0');
                                strkeypartlist = strkeypartlist.Trim();
                            }
                            catch (Exception)
                            {

                            }

                            string strkeypartlist11 = strkeypartlist.Remove(0, 1);
                            //ListBox1.Items.Add("绑定-strkeypartlist-" + strkeypartlist);
                            SetNotifyMessage("绑定-strkeypartlist11-" + strkeypartlist11);
                            Util.writelogsss("绑定-strkeypartlist-" + strkeypartlist);

                            Util.writelogsss("绑定-strkeypartlist11-" + strkeypartlist11);

                            ss1 = str6.Substring(str6.IndexOf("bai_c05") + 10, 3);
                            //ListBox1.Items.Add("绑定-是否-" + ss1);
                            SetNotifyMessage("绑定-是否-" + ss1);
                            Util.writelogsss("绑定-是否-" + ss1);

                            if (ss1.IndexOf("02") + 1 > 0)
                            {
                                str6 = str6.Substring(System.Convert.ToInt32(str6.IndexOf("bai_c05") + 11), str6.Length - (str6.IndexOf("bai_c05") + 1) - 10);
                                //ListBox1.Items.Add("绑定-str6-" + str6);
                                SetNotifyMessage("绑定-str6-" + str6);
                                Util.writelogsss("绑定-str6-" + str6);

                            }
                            else
                            {
                                IniStatus.keypartlistnum++;
                                //ListBox1.Items.Add("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));
                                SetNotifyMessage("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));
                                Util.writelogsss("绑定-keypartlistnum-" + System.Convert.ToString(IniStatus.keypartlistnum));

                                //strkeypartlist = str6.Substring(InStr(str6, "bai_c03") + 10, 20)
                                //strkeypartlist = strkeypartlist.Substring(0, InStrRev(strkeypartlist, ",") - 2)
                                IniStatus.keypartlist[IniStatus.keypartlistnum] = strkeypartlist11;
                                str6 = str6.Substring(str6.IndexOf("bai_c05") + 11, str6.Length - (str6.IndexOf("bai_c05") + 1) - 10);
                                //ListBox1.Items.Add("绑定-str6-" + str6);
                                SetNotifyMessage("绑定-str6-" + str6);
                                Util.writelogsss("绑定-str6-" + str6);

                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //ListBox1.Items.Add("绑定-异常-" + ex.Message);
                SetNotifyMessage("绑定-异常-" + ex.Message);
            }
        }
        //private void checkModel()
        //{
        //    try
        //    {
        //        string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
        //            + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6028" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
        //            + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "baj_c02\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
        //        //ListBox1.Items.Add("绑定-str1-" + str1);
        //        SetNotifyMessage("服务器地址：" + "绑定-str1-" + str1);
        //        Util.writelogsss("服务器地址：" + "绑定-str1-" + str1);

        //        string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
        //        //ListBox1.Items.Add("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);
        //        SetNotifyMessage("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);
        //        Util.writelogsss("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--" + str11);


        //        string str2 = WebReferences.WMI01(str11);
        //        //ListBox1.Items.Add("绑定-str2-WebReferences.WMI01(str11)--" + str2);
        //        //SetNotifyMessage("绑定-str2-WebReferences.WMI01(str11)--" + str2);
        //        //Util.writelogsss("绑定-str2-WebReferences.WMI01(str11)--" + str2);

        //        //ListBox1.Items.Add("绑定-str2-前三十位数--" + Strings.Left(str2, 30));
        //        SetNotifyMessage("绑定-str2-前三十位数--" + Strings.Left(str2, 30));
        //        Util.writelogsss("绑定-str2-前三十位数--" + Strings.Left(str2, 30));

        //        string ss = "";

        //        string theModel = "";
        //        ss = Strings.Left(str2, 400);
        //        if (ss.Contains("true"))
        //        {
        //            //ListBox1.Items.Add("绑定-str2包含true");
        //            SetNotifyMessage("绑定-str2包含true");
        //            Util.writelogsss("绑定-str2包含true");

        //            //theModel = ss.Substring(System.Convert.ToInt32(Strings.InStrRev(ss, "baj_c03", -1, (Microsoft.VisualBasic.CompareMethod)0) + 10), 20);
        //            //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
        //            //ListBox1.Items.Add("绑定-testModel-提取第一步：baj_c03" + theModel);
        //            //theModel=ss.
        //            int n1 = ss.IndexOf("baj_c03", 0) + 7;
        //            int n2 = ss.IndexOf("baj_c04");
        //            theModel = ss.Substring(n1, n2 - n1);
        //            SetNotifyMessage("绑定-testModel-提取第一步：baj_c03" + theModel);
        //            Util.writelogsss("绑定-testModel-提取第一步：baj_c03" + theModel);

        //            //theModel = theModel.Replace('\u0022', '\0');
        //            theModel = theModel.Replace("\"", "");

        //            //ListBox1.Items.Add("绑定-testModel-提取第二步：去掉影号" + Module1.testModel);
        //            SetNotifyMessage("绑定-testModel-提取第二步：去掉影号" + theModel);
        //            Util.writelogsss("绑定-testModel-提取第二步：去掉影号" + theModel);
        //            theModel = theModel.Replace(":", "");

        //            theModel = theModel.Replace(",", "");
        //            theModel = theModel.Replace(" ", "");
        //            theModel = theModel.Trim();
        //            showTestmode.Text = theModel;
        //            if(IniStatus.testModel != theModel)
        //            {
        //                IniStatus.testModel = theModel;
        //                //string therap = "project";
        //                //int ctt = UserSetting.Instance.ProjectPath.IndexOf(therap);
        //                //string thepathee = UserSetting.Instance.ProjectPath.Remove(ctt + 8);
        //                //Util.writelogsss("thepathee:" + thepathee);
        //                //string theloadpathnow = thepathee + ".prj";
        //                //UserSetting.Instance.ProjectPath = theloadpathnow;
        //                ////LoadProject();
        //                ////UserSetting.Instance.ProjectPath = files;
        //                ////LoadProject();
        //                //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
        //                //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
        //                //UserSetting.Instance.SaveSetting();




        //            }

        //            string therap = "project";
        //            int ctt = UserSetting.Instance.ProjectPath.IndexOf(therap);
        //            string thepathee = UserSetting.Instance.ProjectPath.Remove(ctt + 8);
        //            //Util.writelogsss("thepathee:" + thepathee);
        //            string theloadpathnow = thepathee + theModel+  ".prj";
        //            Util.writelogsss("theloadpathnow:" + theloadpathnow);
        //            Util.writelogsss("UserSetting.Instance.ProjectPath:" + UserSetting.Instance.ProjectPath);

        //            if (UserSetting.Instance.ProjectPath!= theloadpathnow)
        //            {

        //                Util.writelogsss("开始切换模板");

        //                if (File.Exists(theloadpathnow))
        //                {

        //                    ToolsFactory.ReadTools(theloadpathnow);
        //                    UserSetting.Instance.ProjectPath = theloadpathnow;
        //                    //LoadProject();
        //                    //UserSetting.Instance.ProjectPath = files;
        //                    //LoadProject();
        //                    mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
        //                    UserSetting.Instance.SaveSetting();
        //                }
        //                else
        //                {
        //                    Util.writelogsss("不存在模板：" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + "!");

        //                    MessageBox.Show("不存在模板：" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + "!");

        //                }


        //            }




        //            //string therap = "project";
        //            //int ctt = UserSetting.Instance.ProjectPath.IndexOf(therap);
        //            //string thepathee = UserSetting.Instance.ProjectPath.Remove(ctt + 8);
        //            //Util.writelogsss("thepathee:" + thepathee);
        //            //string theloadpathnow = thepathee + ".prj";
        //            //UserSetting.Instance.ProjectPath = theloadpathnow;
        //            ////UserSetting.Instance.ProjectPath = files;
        //            ////LoadProject();
        //            //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
        //            //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
        //            //UserSetting.Instance.SaveSetting();

        //            //LoginSetting(true);


        //            //string therap = "project";
        //            //int ctt = UserSetting.Instance.ProjectPath.IndexOf(therap);
        //            //string thepathee = UserSetting.Instance.ProjectPath.Remove(ctt + 8);
        //            //Util.writelogsss("thepathee:" + thepathee);
        //            //string theloadpathnow = thepathee + ".prj";
        //            //UserSetting.Instance.ProjectPath = theloadpathnow;
        //            ////LoadProject();
        //            ////UserSetting.Instance.ProjectPath = files;
        //            ////LoadProject();
        //            //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
        //            //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
        //            //UserSetting.Instance.SaveSetting();



        //            GongdanNow.Text = IniStatus.szFpWOName;
        //            //ListBox1.Items.Add("绑定-testModel-提取第三步：去掉，" + Module1.testModel);
        //            SetNotifyMessage("绑定-testModel-提取第三步：去掉，" + theModel);
        //            Util.writelogsss("绑定-testModel-提取第三步：去掉，" + theModel);

        //            //ListBox1.Items.Add("绑定-testModel-" + Module1.testModel);
        //            SetNotifyMessage("绑定-testModel-" + theModel);
        //            Util.writelogsss("绑定-testModel-" + theModel);

        //        }
        //        else
        //        {
        //            //ListBox1.Items.Add("绑定-str2不包含true");
        //            SetNotifyMessage("绑定-str2不包含true");
        //            Util.writelogsss("绑定-str2不包含true");

        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        Util.writelogsss("绑定-异常-" + ex.Message);

        //        //ListBox1.Items.Add("绑定-异常-" + ex.Message);
        //        SetNotifyMessage("绑定-异常-" + ex.Message);
        //    }
        //}
        private void tiaomagongdan()
        {
            //found_ng_raoma = false;

            try
            {
                //if (cbx_bangding.Checked || cbx_hedui.Checked || cbx_guozhan.Checked)
                if (true)
                {
                    SetNotifyMessage("根据条码获取工单----");
                    Util.writelogsss("根据条码获取工单----");

                    //ListBox1.Items.Add("根据条码获取工单----");

                    string strlogo = IniStatus.codevalue;
                    SetNotifyMessage("条码----" + strlogo);
                    string theFPSN = "";

                    string str00 = "{" + '\u0022' + "user" + '\u0022' + ":" + '\u0022' + IniStatus.szUser + '\u0022' + "," + '\u0022' + "password" + '\u0022' + ":" + '\u0022' + IniStatus.szPassword + '\u0022' + ","
                        + '\u0022' + "method" + '\u0022' + ":" + '\u0022' + "MES_AS_WI1032" + '\u0022' + "," + '\u0022' + "servername" + '\u0022' + ":" + '\u0022' + IniStatus.szDatabase + '\u0022' + ","
                        + '\u0022' + "methodparameter" + '\u0022' + ":" + '\u0022' + "{\\" + '\u0022' + "KP_NM\\" + '\u0022' + ":\\" + '\u0022' + "PcbSN" + "\\" + '\u0022' + ",\\" + '\u0022' + "KP_Value\\" + '\u0022'
                        + ":\\" + '\u0022' + "" + "\\" + '\u0022' + ",\\" + '\u0022' + "PSN\\" + '\u0022'
                        + ":\\" + '\u0022' + strlogo + "\\" + '\u0022' + ",\\" + '\u0022' + "S_NM\\" + '\u0022'
                        + ":\\" + '\u0022' + "LinkKeyPart1" + "\\" + '\u0022' + "}" + '\u0022' + "}";
                    SetNotifyMessage("根据条码获取Fpsn-str00----" + str00);
                    Util.writelogsss("根据条码获取Fpsn-str00----" + str00);

                    string str01 = AES256_Encrypt(str00, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                    SetNotifyMessage("根据条码获取Fpsn-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);
                    //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    string str02 = WebReferences.WMI01(str01);
                    SetNotifyMessage("根据条码获取Fpsn-  WebReferences.WMI01(str01)----" + str02);
                    Util.writelogsss("根据条码获取Fpsn-  WebReferences.WMI01(str01)----" + str02);

                    //提取工单信息
                    //gongdan = str2.Substring(System.Convert.ToInt32(InStrRev(str2, "BAJ_MO") + 10), 200);

                    theFPSN = str02.Substring(System.Convert.ToInt32(Strings.InStrRev(str02, "KP_Value", -1, (Microsoft.VisualBasic.CompareMethod)0) + 1), 60);
                    //Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0)
                    //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
                    SetNotifyMessage("根据条码获取Fpsn-  " + theFPSN);

                    theFPSN = SearchMidString(theFPSN, "_Value", "KP_PN");
                    SetNotifyMessage("根据条码获取Fpsn-  " + theFPSN);

                    theFPSN = theFPSN.Replace(System.Convert.ToString('\u0022'), "");

                    theFPSN = theFPSN.Replace(",", "");
                    theFPSN = theFPSN.Replace(" ", "");
                    theFPSN = theFPSN.Replace(":", "");

                    theFPSN = theFPSN.Trim();
                    theFPSN = IniStatus.codevalue;
                    SetNotifyMessage("根据条码获取最终Fpsn：  " + theFPSN);
                    //FpSN
                    Util.writelogsss("根据条码获取最终Fpsn：  " + theFPSN);

                    if (str02.IndexOf("true") + 1 > 0)
                    {

                        //ListBox1.Items.Add("条码----" + strlogo);
                        //{"user":"sys","password":"sysuser","method":"MES_PA_WI101T","servername":"SAM","methodparameter":"{\"BarCodeType\":\"Imei_1\",\"BarCode\":\"359234090000086\"}"}

                        string str1 = "{" + '\u0022' + "user" + '\u0022' + ":" + '\u0022' + IniStatus.szUser + '\u0022' + "," + '\u0022' + "password" + '\u0022' + ":" + '\u0022' + IniStatus.szPassword + '\u0022' + ","
                        + '\u0022' + "method" + '\u0022' + ":" + '\u0022' + "MES_PA_WI101T" + '\u0022' + "," + '\u0022' + "servername" + '\u0022' + ":" + '\u0022' + IniStatus.szDatabase + '\u0022' + ","
                        + '\u0022' + "methodparameter" + '\u0022' + ":" + '\u0022' + "{\\" + '\u0022' + "BarCodeType\\" + '\u0022' + ":\\" + '\u0022' + "PcbSN" + "\\" + '\u0022' + ",\\" + '\u0022' + "BarCode\\" + '\u0022'
                        + ":\\" + '\u0022' + theFPSN + "\\" + '\u0022' + "}" + '\u0022' + "}";
                        SetNotifyMessage("根据条码获取工单-str1----" + str1);
                        //ListBox1.Items.Add("根据条码获取工单-str1----" + str1);
                        Util.writelogsss("根据条码获取工单-str1----" + str1);

                        string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                        SetNotifyMessage("根据条码获取工单-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9）----" + str11);
                        //ListBox1.Items.Add("根据条码获取工单-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9）----" + str11);

                        string str2 = System.Convert.ToString(WebReferences.WMI01(str11));
                        SetNotifyMessage("根据条码获取工单- WebReferences.WMI01(str11)----" + str2.Substring(0, 100));
                        //ListBox1.Items.Add("根据条码获取工单- WebReferences.WMI01(str11)----" + str2);
                        Util.writelogsss("根据条码获取工单- WebReferences.WMI01(str11)----" + str2.Substring(0, 100));

                        //提取工单信息
                        string gongdan = "";
                        //gongdan = str2.Substring(System.Convert.ToInt32(InStrRev(str2, "BAJ_MO") + 10), 200);

                        gongdan = str2.Substring(System.Convert.ToInt32(Strings.InStrRev(str2, "BAJ_MO", -1, (Microsoft.VisualBasic.CompareMethod)0) + 10), 200);
                        //Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0)
                        //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
                        gongdan = SearchMidString(gongdan, "baj_c02", "baj_c03");
                        gongdan = gongdan.Replace(System.Convert.ToString('\u0022'), "");

                        gongdan = gongdan.Replace(",", "");
                        gongdan = gongdan.Replace(" ", "");
                        gongdan = gongdan.Replace(":", "");

                        gongdan = gongdan.Trim();
                        ///'''''''

                        SetNotifyMessage("当前工单-" + IniStatus.szFpWOName);
                        //ListBox1.Items.Add("当前工单-" + gongdan);
                        Util.writelogsss("当前工单-" + IniStatus.szFpWOName);

                        SetNotifyMessage("获取工单-" + gongdan);
                        //ListBox1.Items.Add("获取工单-" + gongdan);
                        Util.writelogsss("获取工单-" + gongdan);

                        if (gongdan == IniStatus.szFpWOName)
                        {

                            SetNotifyMessage("工单一致，继续作业-");
                            //ListBox1.Items.Add("工单一致，继续作业-");

                        }
                        else
                        {
                            //found_ng1 = true;
                            IniStatus.szFpWOName = gongdan;
                            //TextBox4.Text = IniStatus.szFpWOName;
                            //testModel = "";
                            GongdanNow.Text = IniStatus.szFpWOName;
                            //lbl_gd.Text = IniStatus.szFpWOName;

                            SetNotifyMessage("工单不同，切换工单-");
                            //ListBox1.Items.Add("工单不同，准备切换工单-");
                            //try
                            //{
                            //    SetNotifyMessage("根据工单" + gongdan + "重新获取信息-");
                            //    //ListBox1.Items.Add("根据工单" + gongdan + "重新获取信息-");
                            //    ini_gongdan(gongdan);
                            //    writelog("根据工单" + gongdan + "获得model-" + testModel);
                            //    ListBox1.Items.Add("根据工单" + gongdan + "获得model-" + testModel);

                            //    writelog("查询是否模板" + testModel + "已存在");
                            //    ListBox1.Items.Add("查询是否模板" + testModel + "已存在");

                            //    if ((new Microsoft.VisualBasic.Devices.ServerComputer()).FileSystem.FileExists(strFilePath + "JobFiles\\" + testModel + ".vpp"))
                            //    {
                            //        writelog("模板" + testModel + "存在，准备打开");
                            //        ListBox1.Items.Add("模板" + testModel + "存在，准备打开");

                            //        try
                            //        {
                            //            //testModel = "S87567AA1_WL"
                            //            mToolGroup.Dispose();
                            //            Form1.TextBox1.Text = "作业正在打开，请耐心等待。。。";
                            //            Form1.Show();
                            //            Form1.TopMost = true;

                            //            try
                            //            {
                            //                mToolGroup = (CogToolGroup)(CogSerializer.LoadObjectFromFile(strFilePath + "JobFiles\\" + testModel + ".vpp"));
                            //                lastJob = testModel;

                            //                initool();
                            //                loadtoolA();
                            //                loadtoolB();
                            //                loadtoolC();
                            //                loadtoolD();
                            //                loadtoolE();
                            //                loadtoolF();
                            //                loadtoolG();
                            //                WritePrivateProfileString("LastJobName", "JobName", lastJob, strFilePath + "JobFiles\\Job.ini");
                            //                //在界面上显示当前作业名称
                            //                curjobname.Text = lastJob;
                            //                Form1.Dispose();
                            //                writelog("模板" + testModel + "打开成功");
                            //                ListBox1.Items.Add("模板" + testModel + "打开成功");

                            //            }
                            //            catch (Exception ex)
                            //            {
                            //                ListBox1.Items.Add(ex.Message);
                            //                writelog(ex.Message);
                            //                writelog("模板" + testModel + "打开失败-" + ex.Message);
                            //                ListBox1.Items.Add("模板" + testModel + "打开失败-" + ex.Message);

                            //                MessageBox.Show(ex.Message);

                            //            }

                            //        }
                            //        catch (Exception ex)
                            //        {
                            //            lastJob = curjobname.Text;
                            //            SetNotifyMessage("模板" + testModel + "打开失败-" + ex.Message);
                            //            MessageBox.Show("下载失败");
                            //            Form1.Dispose();
                            //        }

                            //    }
                            //    else
                            //    {
                            //        found_ng1 = true;
                            //        SetNotifyMessage("模板" + testModel + "不存在，请创建模板");
                            //        //ListBox1.Items.Add("模板" + testModel + "不存在，请创建模板");
                            //        MessageBox.Show("模板" + testModel + "不存在，请创建模板");
                            //    }
                            //}
                            //catch (Exception)
                            //{

                            //}
                        }
                    }
                    else
                    {
                        SetNotifyMessage("根据条码获取Fpsn-失败  " + theFPSN);
                        Util.writelogsss("根据条码获取Fpsn-失败  " + theFPSN);


                    }
                }

            }
            catch (Exception ex)
            {
                SetNotifyMessage("根据条码获取工单-ex----" + ex.Message);
                Util.writelogsss("根据条码获取工单-ex----" + ex.Message);

                //ListBox1.Items.Add("根据条码获取工单-ex----" + ex.Message);
                //found_ng1 = true;
            }



        }

        private void shangchuanMes()
        {
            string strlogo = "";
            try
            {
                //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
                strlogo = IniStatus.codevalue;

                SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
                Util.writelogsss("LOGO过站-strlogo----" + strlogo);

                //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

            }
            catch (Exception)
            {
                SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
                Util.writelogsss("LOGO过站-strlogo----未选择第几个条码过站");

                //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
            }

            //TextBox2.Text = strlogo;
            if (strlogo != "" && IniStatus.lianji == true)
            {

                SetNotifyMessage("LOGO过站-开始上传");
                Util.writelogsss("LOGO过站-开始上传");

                //ListBox1.Items.Add("LOGO过站-开始上传");
                try
                {
                    string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
                        + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI1014" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
                        + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022"
                        + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + "}" + "\u0022" + "}";
                    SetNotifyMessage("LOGO过站-str1 = " + str1);
                    Util.writelogsss("LOGO过站-str1 = " + str1);

                    //ListBox1.Items.Add("LOGO过站-str1 = " + str1);
                    string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                    SetNotifyMessage("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    Util.writelogsss("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

                    //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    string str2 = WebReferences.WMI01(str11);
                    SetNotifyMessage("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
                    Util.writelogsss("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);

                    //ListBox1.Items.Add("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
                    if (str2.IndexOf("true") + 1 > 0)
                    {
                        string str3 = str2.Substring(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8, str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);
                        SetNotifyMessage("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
                        Util.writelogsss("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

                        //ListBox1.Items.Add("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
                        //6)MES_BA_WI6011   // 查询站点是否可以过站
                        string str4 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method"
                            + "\u0022" + ":" + "\u0022" + "MES_BA_WI6011" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter"
                            + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "Stationid\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.currentstation + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + str3 + "\\" + "\u0022" + ",\\" + "\u0022" + "Mo\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
                        SetNotifyMessage("LOGO过站-str4 = " + str4);
                        Util.writelogsss("LOGO过站-str4 = " + str4);

                        //ListBox1.Items.Add("LOGO过站-str4 = " + str4);
                        str4 = AES256_Encrypt(str4, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                        SetNotifyMessage("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
                        Util.writelogsss("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);

                        //ListBox1.Items.Add("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
                        string str5 = WebReferences.WMI01(str4);
                        SetNotifyMessage("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
                        Util.writelogsss("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);

                        //ListBox1.Items.Add("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
                        if (str5.IndexOf("true") + 1 > 0)
                        {
                            //lbl_Status.BackColor = Color.White
                            //lbl_Status.Text = "前站成功"
                            //7)MES_BA_WI6041   // 将数据提交到数据库中

                            IniStatus.szflag = "pass";
                            IniStatus.szResult = "ok";

                            string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6041" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "snresult" + "\u0022" + ":{" + "\u0022" + "BtMac" + "\u0022" + ":" + "\u0022" + "BtMac" + "\u0022" + "," + "\u0022" + "ChipId" + "\u0022" + ":" + "\u0022" + "ChipId" + "\u0022" + "," + "\u0022" + "CustSN" + "\u0022" + ":" + "\u0022" + "CustSN" + "\u0022" + "," + "\u0022" + "FpSN" + "\u0022" + ":" + "\u0022" + "FpSN" + "\u0022" + "," + "\u0022" + "Imei_1" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_2" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_3" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Imei_4" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "LanMac" + "\u0022" + ":" + "\u0022" + "LanMac" + "\u0022" + "," + "\u0022" + "MEID" + "\u0022" + ":" + "\u0022" + "MEID" + "\u0022" + "," + "\u0022" + "NetCode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Wifi2Mac" + "\u0022" + ":" + "\u0022" + "Wifi2Mac" + "\u0022" + "," + "\u0022" + "WifiMac" + "\u0022" + ":" + "\u0022" + "WifiMac" + "\u0022" + "," + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + "ZW3224LP2J" + "\u0022" + "}," + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + str3 + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + IniStatus.currentstation + "\u0022" + "," + "\u0022" + "testStationName" + "\u0022" + ":" + "\u0022" + IniStatus.currentstationName + "\u0022" + "," + "\u0022" + "linename"
                            + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + "Upgrade_V5.0.0.1" + "\u0022" + "}," + "\u0022" + "itemresult" + "\u0022" + ":[{" + "\u0022" + "testCondition" + "\u0022" + ":" + "\u0022" + "testCondition1" + "\u0022" + "," + "\u0022" + "testItem" + "\u0022" + ":" + "\u0022" + "testItem1" + "\u0022" + "," + "\u0022" + "testResult" + "\u0022" + ":" + "\u0022" + "testResult1" + "\u0022" + "," + "\u0022" + "testUpperLimit" + "\u0022" + ":" + "\u0022" + "testUpperLimit1" + "\u0022" + "," + "\u0022" + "testLowerLimit" + "\u0022" + ":" + "\u0022" + "testLowerLimit1" + "\u0022" + "," + "\u0022" + "testFlag" + "\u0022" + ":" + "\u0022" + "testFlag1" + "\u0022" + "}]," + "\u0022" + "specialList" + "\u0022" + ":[{" + "\u0022" + "GiftBoxWeight" + "\u0022" + ":" + "\u0022" + "0.1" + "\u0022" + "}]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult
                            + "\u0022" + "}}";
                            SetNotifyMessage("LOGO过站-str6 = " + str6);
                            Util.writelogsss("LOGO过站-str6 = " + str6);

                            //ListBox1.Items.Add("LOGO过站-str6 = " + str6);
                            string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                            SetNotifyMessage("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
                            Util.writelogsss("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

                            //ListBox1.Items.Add("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
                            string str8 = WebReferences.WMI01(str7);
                            SetNotifyMessage("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
                            Util.writelogsss("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);

                            //ListBox1.Items.Add("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
                            if (str8.IndexOf("true") + 1 > 0)
                            {

                                //lbl_Status.Text = "PASS";
                                //lbl_Status.ForeColor = Color.Green;
                                //lbl_show_guozhan.Text = "PASS";
                                //lbl_show_guozhan.ForeColor = Color.Green;

                                //Module1.writelog("LOGO过站-上传结果----PASS");
                                //ListBox1.Items.Add("LOGO过站-上传结果----PASS");
                                //过站状态.BackColor = Color.Green;
                                //lbl_show_guozhan.BackColor = Color.White;
                                label10.ForeColor = Color.Green;
                                label10.Text = str8;

                                button5.BackColor = Color.Green;
                                button5.Text = "Mes已过站";

                                SoundPlayer soundp = new SoundPlayer("pass.wav");
                                soundp.Play();

                            }
                            else
                            {
                                //Module1.found_ng4 = true;

                                //lbl_Status.ForeColor = Color.Red;
                                SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
                                Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

                                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                                str8 = str8.Substring(str8.IndexOf("content") + 11, str8.Length - (str8.IndexOf("content") + 1) - 13);
                                //lbl_Status.Text = str8;
                                //lbl_show_guozhan.Text = str8;
                                //lbl_show_guozhan.ForeColor = Color.Red;
                                //过站状态.BackColor = Color.Red;
                                //lbl_show_guozhan.BackColor = Color.White;

                                label10.ForeColor = Color.Red;
                                label10.Text = str8;

                                SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
                                Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

                                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                                button5.BackColor = Color.Red;
                                button5.Text = "Mes未过站";

                                SoundPlayer soundp = new SoundPlayer("NG.wav");
                                soundp.Play();
                            }
                        }
                        else
                        {
                            //Module1.found_ng_qian = true;
                            //Module1.found_ng4 = true;

                            //lbl_Status.ForeColor = Color.Red;
                            SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
                            Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

                            //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
                            str5 = str5.Substring(str5.IndexOf("content") + 11, str5.Length - (str5.IndexOf("content") + 1) - 13);
                            //lbl_Status.Text = str5;
                            //lbl_show_guozhan.Text = str5;
                            //lbl_show_guozhan.ForeColor = Color.Red;
                            //过站状态.BackColor = Color.Red;
                            //lbl_show_guozhan.BackColor = Color.White;
                            label10.ForeColor = Color.Red;
                            label10.Text = str5;
                            SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
                            Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

                            //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
                            //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                            button5.BackColor = Color.Red;
                            button5.Text = "Mes未过站";

                            SoundPlayer soundp = new SoundPlayer("NG.wav");
                            soundp.Play();
                        }

                    }
                    else
                    {
                        //Module1.found_ng4 = true;

                        //lbl_Status.ForeColor = Color.Red;
                        //lbl_Status.Text = str2;
                        //lbl_show_guozhan.Text = str2;
                        //lbl_show_guozhan.ForeColor = Color.Red;
                        //过站状态.BackColor = Color.Red;
                        //lbl_show_guozhan.BackColor = Color.White;

                        SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
                        Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

                        //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
                        str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
                        SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
                        Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

                        label10.ForeColor = Color.Red;
                        label10.Text = str2;
                        //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                        button5.BackColor = Color.Red;
                        button5.Text = "Mes未过站";

                        SoundPlayer soundp = new SoundPlayer("NG.wav");
                        soundp.Play();
                    }
                }
                catch (Exception ex)
                {
                    //Module1.found_ng4 = true;

                    SetNotifyMessage("LOGO过站-----" + ex.Message);
                    Util.writelogsss("LOGO过站-----" + ex.Message);

                    //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
                    label10.ForeColor = Color.Red;
                    label10.Text = ex.Message;
                    //lbl_Status.ForeColor = Color.Red;
                    //lbl_Status.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.ForeColor = Color.Red;
                    //过站状态.BackColor = Color.Red;
                    //lbl_show_guozhan.BackColor = Color.White;
                    //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                    button5.BackColor = Color.Red;
                    button5.Text = "Mes未过站";

                    SoundPlayer soundp = new SoundPlayer("NG.wav");
                    soundp.Play();
                }

            }
            else
            {

                //lbl_Status.ForeColor = Color.Red;
                //lbl_Status.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.ForeColor = Color.Red;
                //过站状态.BackColor = Color.Red;
                //lbl_show_guozhan.BackColor = Color.White;

                //Module1.found_ng4 = true;
            }




        }
        private void shangchuanMesShell(int thetag)
        {
            string strlogo = "";
            try
            {
                //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
                strlogo = IniStatus.codevalue;

                SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
                Util.writelogsss("LOGO过站-strlogo----" + strlogo);

                //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

            }
            catch (Exception)
            {
                SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
                Util.writelogsss("LOGO过站-strlogo----未选择第几个条码过站");

                //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
            }

            //TextBox2.Text = strlogo;
            if (strlogo != "" && IniStatus.lianji == true)
            {

                SetNotifyMessage("LOGO过站-开始上传");
                Util.writelogsss("LOGO过站-开始上传");

                //ListBox1.Items.Add("LOGO过站-开始上传");
                try
                {

                    //string strlogo = IniStatus.codevalue;
                    SetNotifyMessage("条码----" + strlogo);
                    Util.writelogsss("条码----" + strlogo);

                    string theFPSN = "";
                    string str00 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," 
                        + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_AS_WI1032" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," 
                        + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "PSN\\" + "\u0022" + ":\\" + "\u0022" + "" + "\\" + "\u0022" + ",\\" + "\u0022" + "S_NM\\" + "\u0022" + ":\\" + "\u0022" 
                        + "" + "\\" + "\u0022" + ",\\" + "\u0022" + "KP_NM\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + ",\\" + "\u0022" + "KP_Value\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + "}" + "\u0022" + "}";
                    //string str00 = "{" + '\u0022' + "user" + '\u0022' + ":" + '\u0022' + IniStatus.szUser + '\u0022' + "," + '\u0022' + "password" + '\u0022' + ":" + '\u0022' + IniStatus.szPassword + '\u0022' + ","
                    //    + '\u0022' + "method" + '\u0022' + ":" + '\u0022' + "MES_AS_WI1032" + '\u0022' + "," + '\u0022' + "servername" + '\u0022' + ":" + '\u0022' + IniStatus.szDatabase + '\u0022' + ","
                    //    + '\u0022' + "methodparameter" + '\u0022' + ":" + '\u0022' + "{\\" + '\u0022' + "KP_NM\\" + '\u0022' + ":\\" + '\u0022' + IniStatus.szPcbSN + "\\" + '\u0022' + ",\\" + '\u0022' + "KP_Value\\" + '\u0022'
                    //    + ":\\" + '\u0022' + strlogo + "\\" + '\u0022' + ",\\" + '\u0022' + "PSN\\" + '\u0022'
                    //    + ":\\" + '\u0022' + "" + "\\" + '\u0022' + ",\\" + '\u0022' + "S_NM\\" + '\u0022'
                    //    + ":\\" + '\u0022' + "LinkKeyPart1" + "\\" + '\u0022' + "}" + '\u0022' + "}";
                    SetNotifyMessage("根据条码获取PSN-str00----" + str00);
                    Util.writelogsss("根据条码获取PSN-str00----" + str00);

                    string str01 = AES256_Encrypt(str00, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                    SetNotifyMessage("根据条码获取PSN-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);
                    Util.writelogsss("根据条码获取PSN-str00- AES256_Encrypt(str00, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str01);

                    //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    string str02 = WebReferences.WMI01(str01);
                    SetNotifyMessage("根据条码获取PSN-  WebReferences.WMI01(str01)----" + str02);
                    Util.writelogsss("根据条码获取PSN-  WebReferences.WMI01(str01)----" + str02);

                    string str2 = str02;
                    //提取工单信息
                    //gongdan = str2.Substring(System.Convert.ToInt32(InStrRev(str2, "BAJ_MO") + 10), 200);

                    theFPSN = str02.Substring(System.Convert.ToInt32(Strings.InStrRev(str02, "PSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 1), 60);
                    //Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0)
                    //testModel = testModel.Substring(0, InStrRev(testModel, ",") - 3)
                    SetNotifyMessage("根据条码获取PSN-  " + theFPSN);
                    Util.writelogsss("根据条码获取PSN：  " + theFPSN);

                    theFPSN = SearchMidString(theFPSN, "N\":", "KP_NM");
                    SetNotifyMessage("根据条码获取PSN-  " + theFPSN);
                    Util.writelogsss("根据条码获取PSN：  " + theFPSN);

                    theFPSN = theFPSN.Replace(System.Convert.ToString('\u0022'), "");

                    theFPSN = theFPSN.Replace(",", "");
                    theFPSN = theFPSN.Replace(" ", "");
                    theFPSN = theFPSN.Replace(":", "");

                    theFPSN = theFPSN.Trim();
                    //theFPSN = IniStatus.codevalue;
                    SetNotifyMessage("根据条码获取PSN：  " + theFPSN);
                    Util.writelogsss("根据条码获取PSN：  " + theFPSN);











                    //string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
                    //    + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI1014" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
                    //    + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022"
                    //    + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + "}" + "\u0022" + "}";
                    //SetNotifyMessage("LOGO过站-str1 = " + str1);
                    //Util.writelogsss("LOGO过站-str1 = " + str1);

                    ////ListBox1.Items.Add("LOGO过站-str1 = " + str1);
                    //string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                    //SetNotifyMessage("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    //Util.writelogsss("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

                    ////ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    //string str2 = WebReferences.WMI01(str11);
                    //SetNotifyMessage("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
                    //Util.writelogsss("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);

                    //ListBox1.Items.Add("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
                    if (str2.IndexOf("true") + 1 > 0)
                    {
                        string thestationid = "";
                        string thestationname = "";

                        if (thetag == 1)
                        {
                            thestationid = IniStatus.currentstation;
                            thestationname = IniStatus.currentstationName;

                        }
                        if (thetag == 3)
                        {
                            thestationid = IniStatus.currentstation3;
                            thestationname = IniStatus.currentstationName3;

                        }
                        //string str3 = str2.Substring(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8, str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);
                        //SetNotifyMessage("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
                        //Util.writelogsss("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

                        //ListBox1.Items.Add("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
                        //6)MES_BA_WI6011   // 查询站点是否可以过站
                        string str4 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method"
                            + "\u0022" + ":" + "\u0022" + "MES_BA_WI6011" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter"
                            + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "Stationid\\" + "\u0022" + ":\\" + "\u0022" + thestationid + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + theFPSN + "\\" + "\u0022" + ",\\" + "\u0022" + "Mo\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
                        SetNotifyMessage("LOGO过站-str4 = " + str4);
                        Util.writelogsss("LOGO过站-str4 = " + str4);

                        //ListBox1.Items.Add("LOGO过站-str4 = " + str4);
                        str4 = AES256_Encrypt(str4, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                        SetNotifyMessage("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
                        Util.writelogsss("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);

                        //ListBox1.Items.Add("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
                        string str5 = WebReferences.WMI01(str4);
                        SetNotifyMessage("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
                        Util.writelogsss("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);

                        //ListBox1.Items.Add("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
                        if (str5.IndexOf("true") + 1 > 0)
                        {
                            //lbl_Status.BackColor = Color.White
                            //lbl_Status.Text = "前站成功"
                            //7)MES_BA_WI6041   // 将数据提交到数据库中

                            IniStatus.szflag = "pass";
                            IniStatus.szResult = "ok";

                            string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6041" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "snresult" + "\u0022" + ":{" + "\u0022" + "BtMac" + "\u0022" + ":" + "\u0022" + "BtMac" + "\u0022" + "," + "\u0022" + "ChipId" + "\u0022" + ":" + "\u0022" + "ChipId" + "\u0022" + "," + "\u0022" + "CustSN" + "\u0022" + ":" + "\u0022" + "CustSN" + "\u0022" + "," + "\u0022" + "FpSN" + "\u0022" + ":" + "\u0022" + "FpSN" + "\u0022" + "," + "\u0022" + "Imei_1" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_2" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_3" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Imei_4" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "LanMac" + "\u0022" + ":" + "\u0022" + "LanMac" + "\u0022" + "," + "\u0022" + "MEID" + "\u0022" + ":" + "\u0022" + "MEID" + "\u0022" + "," + "\u0022" + "NetCode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Wifi2Mac" + "\u0022" + ":" + "\u0022" + "Wifi2Mac" + "\u0022" + "," + "\u0022" + "WifiMac" + "\u0022" + ":" + "\u0022" + "WifiMac" + "\u0022" + "," + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + "ZW3224LP2J" + "\u0022" + "}," + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + theFPSN + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + thestationid + "\u0022" + "," + "\u0022" + "testStationName" + "\u0022" + ":" + "\u0022" + thestationname + "\u0022" + "," + "\u0022" + "linename"
                            + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + "Upgrade_V5.0.0.1" + "\u0022" + "}," + "\u0022" + "itemresult" + "\u0022" + ":[{" + "\u0022" + "testCondition" + "\u0022" + ":" + "\u0022" + "testCondition1" + "\u0022" + "," + "\u0022" + "testItem" + "\u0022" + ":" + "\u0022" + "testItem1" + "\u0022" + "," + "\u0022" + "testResult" + "\u0022" + ":" + "\u0022" + "testResult1" + "\u0022" + "," + "\u0022" + "testUpperLimit" + "\u0022" + ":" + "\u0022" + "testUpperLimit1" + "\u0022" + "," + "\u0022" + "testLowerLimit" + "\u0022" + ":" + "\u0022" + "testLowerLimit1" + "\u0022" + "," + "\u0022" + "testFlag" + "\u0022" + ":" + "\u0022" + "testFlag1" + "\u0022" + "}]," + "\u0022" + "specialList" + "\u0022" + ":[{" + "\u0022" + "GiftBoxWeight" + "\u0022" + ":" + "\u0022" + "0.1" + "\u0022" + "}]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult
                            + "\u0022" + "}}";
                            SetNotifyMessage("LOGO过站-str6 = " + str6);
                            Util.writelogsss("LOGO过站-str6 = " + str6);

                            //ListBox1.Items.Add("LOGO过站-str6 = " + str6);
                            string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                            //SetNotifyMessage("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
                            //Util.writelogsss("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

                            //ListBox1.Items.Add("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
                            string str8 = WebReferences.WMI01(str7);
                            SetNotifyMessage("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
                            Util.writelogsss("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);

                            //ListBox1.Items.Add("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
                            if (str8.IndexOf("true") + 1 > 0)
                            {

                                //lbl_Status.Text = "PASS";
                                //lbl_Status.ForeColor = Color.Green;
                                //lbl_show_guozhan.Text = "PASS";
                                //lbl_show_guozhan.ForeColor = Color.Green;

                                //Module1.writelog("LOGO过站-上传结果----PASS");
                                //ListBox1.Items.Add("LOGO过站-上传结果----PASS");
                                //过站状态.BackColor = Color.Green;
                                //lbl_show_guozhan.BackColor = Color.White;
                                label10.ForeColor = Color.Green;
                                label10.Text = str8;

                                button5.BackColor = Color.Green;
                                button5.Text = "Mes已过站";

                                //SoundPlayer soundp = new SoundPlayer("pass.wav");
                                //soundp.Play();

                            }
                            else
                            {
                                //Module1.found_ng4 = true;
                                g_bFinalIsOk = false;
                                //lbl_Status.ForeColor = Color.Red;
                                SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
                                Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

                                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                                str8 = str8.Substring(str8.IndexOf("content") + 11, str8.Length - (str8.IndexOf("content") + 1) - 13);
                                //lbl_Status.Text = str8;
                                //lbl_show_guozhan.Text = str8;
                                //lbl_show_guozhan.ForeColor = Color.Red;
                                //过站状态.BackColor = Color.Red;
                                //lbl_show_guozhan.BackColor = Color.White;

                                label10.ForeColor = Color.Red;
                                label10.Text = str8;

                                SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
                                Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);

                                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                                button5.BackColor = Color.Red;
                                button5.Text = "Mes未过站";
                                //g_bFinalIsOk = false;

                                //SoundPlayer soundp = new SoundPlayer("NG.wav");
                                //soundp.Play();
                            }
                        }
                        else
                        {
                            //Module1.found_ng_qian = true;
                            //Module1.found_ng4 = true;
                            g_bFinalIsOk = false;

                            //lbl_Status.ForeColor = Color.Red;
                            SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
                            Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

                            //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
                            str5 = str5.Substring(str5.IndexOf("content") + 11, str5.Length - (str5.IndexOf("content") + 1) - 13);
                            //lbl_Status.Text = str5;
                            //lbl_show_guozhan.Text = str5;
                            //lbl_show_guozhan.ForeColor = Color.Red;
                            //过站状态.BackColor = Color.Red;
                            //lbl_show_guozhan.BackColor = Color.White;
                            label10.ForeColor = Color.Red;
                            label10.Text = str5;
                            SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
                            Util.writelogsss("LOGO过站-FAIL---str5---" + str5);

                            //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
                            //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                            button5.BackColor = Color.Red;
                            button5.Text = "Mes未过站";
                            //g_bFinalIsOk = false;

                            //SoundPlayer soundp = new SoundPlayer("NG.wav");
                            //soundp.Play();
                        }

                    }
                    else
                    {
                        //Module1.found_ng4 = true;
                        g_bFinalIsOk = false;

                        //lbl_Status.ForeColor = Color.Red;
                        //lbl_Status.Text = str2;
                        //lbl_show_guozhan.Text = str2;
                        //lbl_show_guozhan.ForeColor = Color.Red;
                        //过站状态.BackColor = Color.Red;
                        //lbl_show_guozhan.BackColor = Color.White;

                        SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
                        Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

                        //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
                        str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
                        SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
                        Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

                        label10.ForeColor = Color.Red;
                        label10.Text = str2;
                        //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                        button5.BackColor = Color.Red;
                        button5.Text = "Mes未过站";

                        //SoundPlayer soundp = new SoundPlayer("NG.wav");
                        //soundp.Play();
                    }
                }
                catch (Exception ex)
                {
                    //Module1.found_ng4 = true;
                    g_bFinalIsOk = false;

                    SetNotifyMessage("LOGO过站-----" + ex.Message);
                    Util.writelogsss("LOGO过站-----" + ex.Message);

                    //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
                    label10.ForeColor = Color.Red;
                    label10.Text = ex.Message;
                    //lbl_Status.ForeColor = Color.Red;
                    //lbl_Status.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.ForeColor = Color.Red;
                    //过站状态.BackColor = Color.Red;
                    //lbl_show_guozhan.BackColor = Color.White;
                    //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                    button5.BackColor = Color.Red;
                    button5.Text = "Mes未过站";

                    //SoundPlayer soundp = new SoundPlayer("NG.wav");
                    //soundp.Play();
                }

            }
            else
            {

                //lbl_Status.ForeColor = Color.Red;
                //lbl_Status.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.ForeColor = Color.Red;
                //过站状态.BackColor = Color.Red;
                //lbl_show_guozhan.BackColor = Color.White;

                //Module1.found_ng4 = true;
            }




        }
        private void shangchuanMes2(int thetag)
        {
            string strlogo = "";
            try
            {
                //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
                strlogo = IniStatus.codevalue;

                SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
                Util.writelogsss("LOGO过站-strlogo----" + strlogo);

                //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

            }
            catch (Exception)
            {
                SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
                Util.writelogsss("LOGO过站-strlogo----未选择第几个条码过站");

                //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
            }
            string thestationid = "";
            string thestationname = "";

            if (thetag == 1)
            {
                thestationid = IniStatus.currentstation;
                thestationname = IniStatus.currentstationName;

            }
            if (thetag == 3)
            {
                thestationid = IniStatus.currentstation3;
                thestationname = IniStatus.currentstationName3;

            }
            //TextBox2.Text = strlogo;
            if (strlogo != "" && IniStatus.lianji == true)
            {

                SetNotifyMessage("LOGO过站-开始上传");
                //ListBox1.Items.Add("LOGO过站-开始上传");
                try
                {
                    string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
                        + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_PA_WI1014" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
                        + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + strlogo + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCodeType\\" + "\u0022"
                        + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + "}" + "\u0022" + "}";
                    SetNotifyMessage("LOGO过站-str1 = " + str1);
                    Util.writelogsss("LOGO过站-str1 = " + str1);

                    //ListBox1.Items.Add("LOGO过站-str1 = " + str1);
                    string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                    SetNotifyMessage("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    Util.writelogsss("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

                    //ListBox1.Items.Add("LOGO过站-str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    string str2 = WebReferences.WMI01(str11);
                    SetNotifyMessage("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
                    //ListBox1.Items.Add("LOGO过站-str2 = WebReferences.WMI01(str11)----" + str2);
                    if (str2.IndexOf("true") + 1 > 0)
                    {
                        string str3 = str2.Substring(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8, str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);
                        SetNotifyMessage("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
                        //ListBox1.Items.Add("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
                        //6)MES_BA_WI6011   // 查询站点是否可以过站
                        Util.writelogsss("LOGO过站-str3 = str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

                        string str4 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method"
                            + "\u0022" + ":" + "\u0022" + "MES_BA_WI6011" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter"
                            + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "Stationid\\" + "\u0022" + ":\\" + "\u0022" + thestationid + "\\" + "\u0022" + ",\\" + "\u0022" + "BarCode\\" + "\u0022" + ":\\" + "\u0022" + str3 + "\\" + "\u0022" + ",\\" + "\u0022" + "Mo\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szFpWOName + "\\" + "\u0022" + "}" + "\u0022" + "}";
                        SetNotifyMessage("LOGO过站-str4 = " + str4);
                        Util.writelogsss("LOGO过站-str4 = " + str4);

                        //ListBox1.Items.Add("LOGO过站-str4 = " + str4);
                        str4 = AES256_Encrypt(str4, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                        SetNotifyMessage("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
                        Util.writelogsss("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);

                        //ListBox1.Items.Add("LOGO过站-str4 = AES256_Encrypt(str4, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str4);
                        string str5 = WebReferences.WMI01(str4);
                        SetNotifyMessage("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
                        Util.writelogsss("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);

                        //ListBox1.Items.Add("LOGO过站-str5 = WebReferences.WMI01(str4)----" + str5);
                        if (str5.IndexOf("true") + 1 > 0)
                        {
                            //lbl_Status.BackColor = Color.White
                            //lbl_Status.Text = "前站成功"
                            //7)MES_BA_WI6041   // 将数据提交到数据库中

                            IniStatus.szflag = "pass";
                            IniStatus.szResult = "ok";

                            string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6041" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "snresult" + "\u0022" + ":{" + "\u0022" + "BtMac" + "\u0022" + ":" + "\u0022" + "BtMac" + "\u0022" + "," + "\u0022" + "ChipId" + "\u0022" + ":" + "\u0022" + "ChipId" + "\u0022" + "," + "\u0022" + "CustSN" + "\u0022" + ":" + "\u0022" + "CustSN" + "\u0022" + "," + "\u0022" + "FpSN" + "\u0022" + ":" + "\u0022" + "FpSN" + "\u0022" + "," + "\u0022" + "Imei_1" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_2" + "\u0022" + ":" + "\u0022" + "123456789012345" + "\u0022" + "," + "\u0022" + "Imei_3" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Imei_4" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "LanMac" + "\u0022" + ":" + "\u0022" + "LanMac" + "\u0022" + "," + "\u0022" + "MEID" + "\u0022" + ":" + "\u0022" + "MEID" + "\u0022" + "," + "\u0022" + "NetCode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Wifi2Mac" + "\u0022" + ":" + "\u0022" + "Wifi2Mac" + "\u0022" + "," + "\u0022" + "WifiMac" + "\u0022" + ":" + "\u0022" + "WifiMac" + "\u0022" + "," + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + "ZW3224LP2J" + "\u0022" + "}," + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + str3 + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + thestationid + "\u0022" + "," + "\u0022" + "testStationName" + "\u0022" + ":" + "\u0022" + thestationname + "\u0022" + "," + "\u0022" + "linename"
                            + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + "Upgrade_V5.0.0.1" + "\u0022" + "}," + "\u0022" + "itemresult" + "\u0022" + ":[{" + "\u0022" + "testCondition" + "\u0022" + ":" + "\u0022" + "testCondition1" + "\u0022" + "," + "\u0022" + "testItem" + "\u0022" + ":" + "\u0022" + "testItem1" + "\u0022" + "," + "\u0022" + "testResult" + "\u0022" + ":" + "\u0022" + "testResult1" + "\u0022" + "," + "\u0022" + "testUpperLimit" + "\u0022" + ":" + "\u0022" + "testUpperLimit1" + "\u0022" + "," + "\u0022" + "testLowerLimit" + "\u0022" + ":" + "\u0022" + "testLowerLimit1" + "\u0022" + "," + "\u0022" + "testFlag" + "\u0022" + ":" + "\u0022" + "testFlag1" + "\u0022" + "}]," + "\u0022" + "specialList" + "\u0022" + ":[{" + "\u0022" + "GiftBoxWeight" + "\u0022" + ":" + "\u0022" + "0.1" + "\u0022" + "}]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult
                            + "\u0022" + "}}";
                            SetNotifyMessage("LOGO过站-str6 = " + str6);
                            Util.writelogsss("LOGO过站-str6 = " + str6);

                            //ListBox1.Items.Add("LOGO过站-str6 = " + str6);
                            string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                            SetNotifyMessage("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
                            Util.writelogsss("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

                            //ListBox1.Items.Add("LOGO过站-str7 = AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
                            string str8 = WebReferences.WMI01(str7);
                            SetNotifyMessage("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
                            Util.writelogsss("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);

                            //ListBox1.Items.Add("LOGO过站-str8 = WebReferences.WMI01(str7)----" + str8);
                            if (str8.IndexOf("true") + 1 > 0)
                            {

                                //lbl_Status.Text = "PASS";
                                //lbl_Status.ForeColor = Color.Green;
                                //lbl_show_guozhan.Text = "PASS";
                                //lbl_show_guozhan.ForeColor = Color.Green;

                                //Module1.writelog("LOGO过站-上传结果----PASS");
                                //ListBox1.Items.Add("LOGO过站-上传结果----PASS");
                                //过站状态.BackColor = Color.Green;
                                //lbl_show_guozhan.BackColor = Color.White;
                                label10.ForeColor = Color.Green;
                                label10.Text = str8;

                                button5.BackColor = Color.Green;
                                button5.Text = "Mes已过站";

                            }
                            else
                            {
                                //Module1.found_ng4 = true;

                                //lbl_Status.ForeColor = Color.Red;
                                SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
                                //SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);

                                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                                str8 = str8.Substring(str8.IndexOf("content") + 11, str8.Length - (str8.IndexOf("content") + 1) - 13);
                                //lbl_Status.Text = str8;
                                //lbl_show_guozhan.Text = str8;
                                //lbl_show_guozhan.ForeColor = Color.Red;
                                //过站状态.BackColor = Color.Red;
                                //lbl_show_guozhan.BackColor = Color.White;
                                g_bFinalIsOk = false;

                                label10.ForeColor = Color.Red;
                                label10.Text = str8;

                                SetNotifyMessage("LOGO过站-上传结果----FAIL---" + str8);
                                Util.writelogsss("LOGO过站-上传结果----FAIL---" + str8);
                                //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                                button5.BackColor = Color.Red;
                                button5.Text = "Mes未过站";
                            }
                        }
                        else
                        {
                            //Module1.found_ng_qian = true;
                            //Module1.found_ng4 = true;

                            //lbl_Status.ForeColor = Color.Red;
                            SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
                            //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
                            str5 = str5.Substring(str5.IndexOf("content") + 11, str5.Length - (str5.IndexOf("content") + 1) - 13);
                            //lbl_Status.Text = str5;
                            //lbl_show_guozhan.Text = str5;
                            //lbl_show_guozhan.ForeColor = Color.Red;
                            //过站状态.BackColor = Color.Red;
                            //lbl_show_guozhan.BackColor = Color.White;
                            label10.ForeColor = Color.Red;
                            label10.Text = str5;
                            SetNotifyMessage("LOGO过站-FAIL---str5---" + str5);
                            Util.writelogsss("LOGO过站-FAIL---str5---" + str5);
                            g_bFinalIsOk = false;

                            //ListBox1.Items.Add("LOGO过站-FAIL---str5---" + str5);
                            //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                            button5.BackColor = Color.Red;
                            button5.Text = "Mes未过站";
                        }

                    }
                    else
                    {
                        //Module1.found_ng4 = true;

                        //lbl_Status.ForeColor = Color.Red;
                        //lbl_Status.Text = str2;
                        //lbl_show_guozhan.Text = str2;
                        //lbl_show_guozhan.ForeColor = Color.Red;
                        //过站状态.BackColor = Color.Red;
                        //lbl_show_guozhan.BackColor = Color.White;
                        g_bFinalIsOk = false;

                        SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
                        //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
                        str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
                        SetNotifyMessage("LOGO过站-FAIL---str2---" + str2);
                        Util.writelogsss("LOGO过站-FAIL---str2---" + str2);

                        label10.ForeColor = Color.Red;
                        label10.Text = str2;
                        //ListBox1.Items.Add("LOGO过站-FAIL---str2---" + str2);
                        //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                        button5.BackColor = Color.Red;
                        button5.Text = "Mes未过站";
                    }
                }
                catch (Exception ex)
                {
                    //Module1.found_ng4 = true;

                    SetNotifyMessage("LOGO过站-----" + ex.Message);
                    Util.writelogsss("LOGO过站-----" + ex.Message);
                    g_bFinalIsOk = false;

                    //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
                    label10.ForeColor = Color.Red;
                    label10.Text = ex.Message;
                    //lbl_Status.ForeColor = Color.Red;
                    //lbl_Status.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.ForeColor = Color.Red;
                    //过站状态.BackColor = Color.Red;
                    //lbl_show_guozhan.BackColor = Color.White;
                    //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                    button5.BackColor = Color.Red;
                    button5.Text = "Mes未过站";
                }

            }
            else
            {

                //lbl_Status.ForeColor = Color.Red;
                //lbl_Status.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.ForeColor = Color.Red;
                //过站状态.BackColor = Color.Red;
                //lbl_show_guozhan.BackColor = Color.White;

                //Module1.found_ng4 = true;
            }




        }
        private void tiaomabangdingMes()
        {
            string strlogo = "";
            try
            {
                //strlogo = System.Convert.ToString(DataGridView1.Rows[Module1.SC_count - 1].Cells[2].Value);
                strlogo = IniStatus.codevalue;

                SetNotifyMessage("LOGO过站-strlogo----" + strlogo);
                //ListBox1.Items.Add("LOGO过站-strlogo----" + strlogo);

            }
            catch (Exception)
            {
                SetNotifyMessage("LOGO过站-strlogo----未选择第几个条码过站");
                mesng = true;

                //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
            }
            string UploadBarcode = "";
            for (int i = 0; i < listMesSN.Count; i++)
            {
                if (i == 0)
                {
                    UploadBarcode = "{" + "\u0022" + "DTitle" + "\u0022" + ":" + "\u0022" + IniStatus.keypartlist[i+1] + "\u0022" + "," + "\u0022" + "DContent" + "\u0022" + ":" + "\u0022" + listMesSN[i] + "\u0022" + "}";
                }
                else
                {
                    UploadBarcode = UploadBarcode + "," + "{" + "\u0022" + "DTitle" + "\u0022" + ":" + "\u0022" + IniStatus.keypartlist[i+1] + "\u0022" + "," + "\u0022" + "DContent" + "\u0022" + ":" + "\u0022" + listMesSN[i] + "\u0022" + "}";
                }
            }
            //TextBox2.Text = strlogo;
            if (strlogo != "" && IniStatus.lianji == true)
            {

                SetNotifyMessage("LOGO过站-开始上传");
                //ListBox1.Items.Add("LOGO过站-开始上传");
                try
                {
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
                    {
                        IniStatus.szflag = "pass";
                        IniStatus.szResult = "ok";

                        //string str3 = str2.Substring(System.Convert.ToInt32(Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) + 8), str2.Length - Strings.InStrRev(str2, "PcbSN", -1, (Microsoft.VisualBasic.CompareMethod)0) - 21);

                        string str3 = strlogo;
                        Util.writelogsss("绑定-str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);
                        //ListBox1.Items.Add("绑定-str2.Substring(InStrRev(str2, PcbSN) + 8, str2.Length - InStrRev(str2, PcbSN) - 21)----" + str3);

                        string str6 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + "," + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_AS_WI1018" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + "," + "\u0022" + "methodparameter" + "\u0022" + ":{" + "\u0022" + "content" + "\u0022" + ":{" + "\u0022" + "testresult" + "\u0022" + ":{" + "\u0022" + "psn" + "\u0022" + ":" + "\u0022" + str3 + "\u0022" + "," + "\u0022" + "workordernumber" + "\u0022" + ":" + "\u0022" + IniStatus.szFpWOName + "\u0022" + "," + "\u0022" + "testStationId" + "\u0022" + ":" + "\u0022" + IniStatus.currentstation2 + "\u0022" + "," + "\u0022" + "testStationName" + "\u0022" + ":" + "\u0022" + IniStatus.currentstationName2 + "\u0022" + "," + "\u0022" + "linename" + "\u0022" + ":" + "\u0022" + IniStatus.LineName + "\u0022" + "," + "\u0022" + "hostname" + "\u0022" + ":" + "\u0022" + (new Microsoft.VisualBasic.Devices.Computer()).Name + "\u0022" + "," + "\u0022" + "testTime" + "\u0022" + ":" + "\u0022" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\u0022" + "," + "\u0022" + "testModel" + "\u0022" + ":" + "\u0022" + IniStatus.testModel + "\u0022" + "," + "\u0022" + "testWorkID" + "\u0022" + ":" + "\u0022" + IniStatus.WorkID + "\u0022" + "," + "\u0022" + "Fixture" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "FixtureSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Powersupply" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "PowersupplySN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Instrument" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "InstrumentSN" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "Operator" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "testVersion" + "\u0022" + ":" + "\u0022" + IniStatus.testVersion + "\u0022" + "}," + "\u0022" + "keypartlist" + "\u0022" + ":["
                        + UploadBarcode + "]}," + "\u0022" + "state" + "\u0022" + ":" + "\u0022" + IniStatus.szflag + "\u0022" + "," + "\u0022" + "errcode" + "\u0022" + ":" + "\u0022" + "\u0022" + "," + "\u0022" + "errmessage" + "\u0022" + ":" + "\u0022" + IniStatus.szResult + "\u0022" + "}}";
                        Util.writelogsss("str6----" + str6);
                        //ListBox1.Items.Add("str6----" + str6);

                        string str7 = AES256_Encrypt(str6, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                        //Util.writelogsss("绑定-AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);
                        //ListBox1.Items.Add("绑定-AES256_Encrypt(str6, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str7);

                        string str8 = WebReferences.WMI01(str7);
                        Util.writelogsss("绑定-WebReferences.WMI01(str7)----" + str8);
                        //ListBox1.Items.Add("绑定-WebReferences.WMI01(str7)----" + str8);

                        if (str8.IndexOf("true") + 1 > 0)
                        {
                            //Label66.BackColor = Color.White
                            //Label66.Text = "上传成功"
                            //showLabel66("上传成功")
                            //lbl_status2.ForeColor = Color.Green;
                            //lbl_status2.Text = "PASS";
                            //lbl_show_bangding.ForeColor = Color.Green;
                            //lbl_show_bangding.Text = "PASS";

                            label10.ForeColor = Color.Green;
                            label10.Text = str8;

                            button5.BackColor = Color.Green;
                            button5.Text = "Mes已绑定过站";



                            Util.writelogsss("绑定-绑定成功----");
                            SetNotifyMessage("绑定-绑定成功----");
                            //绑定状态.BackColor = Color.Green;
                            //lbl_show_bangding.BackColor = Color.White;

                        }
                        else
                        {
                            //Module1.found_ng_qian = true;
                            //Module1.found_ng4 = true;
                            str8 = str8.Substring(System.Convert.ToInt32(str8.IndexOf("content") + 11), str8.Length - (str8.IndexOf("content") + 1) - 13);
                            Util.writelogsss("绑定-str8.Substring(InStr(str8, content) + 10, str8.Length - InStr(str8, content) - 13)----" + str8);
                            Util.writelogsss("绑定-绑定失败----");
                            //ListBox1.Items.Add("绑定-str8.Substring(InStr(str8, content) + 10, str8.Length - InStr(str8, content) - 13)----" + str8);
                            //ListBox1.Items.Add("绑定-绑定失败----");
                            label10.ForeColor = Color.Red;
                            label10.Text = str8;

                            button5.BackColor = Color.Red;
                            button5.Text = "Mes绑定失败";

                            g_bFinalIsOk = false;
                            mesng = true;

                            //lbl_status2.ForeColor = Color.Red;
                            //lbl_status2.Text = str8;
                            //lbl_show_bangding.ForeColor = Color.Red;
                            //lbl_show_bangding.Text = str8;
                            //绑定状态.BackColor = Color.Red;
                            //lbl_show_bangding.BackColor = Color.White;

                        }

                    }
                    //else
                    //{

                    //    //Module1.found_ng4 = true;
                    //    str2 = str2.Substring(System.Convert.ToInt32(str2.IndexOf("content") + 11), str2.Length - (str2.IndexOf("content") + 1) - 13);
                    //    Util.writelogsss("绑定-str2.Substring(InStr(str2, content) + 10, str2.Length - InStr(str2, content) - 13)----" + str2);
                    //    Util.writelogsss("绑定-绑定失败----");
                    //    //ListBox1.Items.Add("绑定-str2.Substring(InStr(str2, content) + 10, str2.Length - InStr(str2, content) - 13)----" + str2);
                    //    //ListBox1.Items.Add("绑定-绑定失败----");
                    //    //lbl_status2.ForeColor = Color.Red;
                    //    label10.ForeColor = Color.Red;
                    //    label10.Text = str2;

                    //    button5.BackColor = Color.Red;
                    //    button5.Text = "Mes绑定失败";
                    //    g_bFinalIsOk = false;

                    //    //lbl_status2.Text = str2;
                    //    //lbl_show_bangding.ForeColor = Color.Red;

                    //    //lbl_show_bangding.Text = str2;
                    //    //绑定状态.BackColor = Color.Red;
                    //    //lbl_show_bangding.BackColor = Color.White;

                    //}

                }
                catch (Exception ex)
                {
                    //Module1.found_ng4 = true;

                    SetNotifyMessage("绑定-绑定失败----" + ex.Message);
                    g_bFinalIsOk = false;
                    mesng = true;

                    //ListBox1.Items.Add("LOGO过站-----" + ex.Message);
                    label10.ForeColor = Color.Red;
                    label10.Text = ex.Message;
                    //lbl_Status.ForeColor = Color.Red;
                    //lbl_Status.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.Text = "LOGO过站-" + ex.Message;
                    //lbl_show_guozhan.ForeColor = Color.Red;
                    //过站状态.BackColor = Color.Red;
                    //lbl_show_guozhan.BackColor = Color.White;
                    //ListBox1.Items.Add("LOGO过站-上传结果----FAIL---" + str8);
                    button5.BackColor = Color.Red;
                    button5.Text = "Mes绑定失败";
                }

            }
            else
            {

                //lbl_Status.ForeColor = Color.Red;
                //lbl_Status.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.Text = "未联机或者没有选第几个上传！";
                //lbl_show_guozhan.ForeColor = Color.Red;
                //过站状态.BackColor = Color.Red;
                //lbl_show_guozhan.BackColor = Color.White;

                //Module1.found_ng4 = true;
            }




        }

        private void XKguozhan()
        {
            try
            {
                Util.writelogsss("listMesSN[0]----" + thsn[0]);
                //public string test03(string str)
                //{
                //    //将string 转成byte[]数组
                //    byte[] inStr = System.Text.Encoding.Default.GetBytes(str);

                //    //添加字符串结束符'\0'
                //    Array.Resize(ref inStr, inStr.Length + 1);
                //    inStr[inStr.Length - 1] = 0;

                //    //将InPtr转为string并返回
                //    return Marshal.PtrToStringAnsi(test03C(inStr));
                //}
                byte[] inStr1 = System.Text.Encoding.Default.GetBytes(IniStatus.XKStep);
                //添加字符串结束符'\0'
                Array.Resize(ref inStr1, inStr1.Length + 1);
                inStr1[inStr1.Length - 1] = 0;

                byte[] inStr2 = System.Text.Encoding.Default.GetBytes(IniStatus.XKStation);
                //添加字符串结束符'\0'
                Array.Resize(ref inStr2, inStr2.Length + 1);
                inStr2[inStr2.Length - 1] = 0;

                byte[] inStr3 = System.Text.Encoding.Default.GetBytes(IniStatus.XKUserName);
                //添加字符串结束符'\0'
                Array.Resize(ref inStr3, inStr3.Length + 1);
                inStr3[inStr3.Length - 1] = 0;

                byte[] inStr4 = System.Text.Encoding.Default.GetBytes(thsn[0]);
                //添加字符串结束符'\0'
                Array.Resize(ref inStr4, inStr4.Length + 1);
                inStr4[inStr4.Length - 1] = 0;
                Util.writelogsss("theAssyRouteCheck");

                //    //将InPtr转为string并返回
                string theAssyRouteCheck = Marshal.PtrToStringAnsi(AssyRouteCheck(inStr4, inStr1, inStr2));
                Util.writelogsss("AssyRouteCheck");

                if (theAssyRouteCheck.Substring(0, 2) == "OK")
                {
                    string theStationPass = Marshal.PtrToStringAnsi(StationPass(inStr4, inStr1, inStr2, inStr3));
                    if (theStationPass.Substring(0, 2) == "OK")
                    {
                        label10.ForeColor = Color.Green;
                        label10.Text = theStationPass;

                        button5.BackColor = Color.Green;
                        button5.Text = "Mes已过站";



                        Util.writelogsss("过站StationPass成功----");
                        SetNotifyMessage("过站StationPass成功----");
                    }
                    else
                    {
                        Util.writelogsss("过站失败----" + theStationPass);
                        label10.ForeColor = Color.Red;
                        label10.Text = theStationPass;

                        button5.BackColor = Color.Red;
                        button5.Text = "Mes过站失败";
                    }

                }
                else
                {
                    Util.writelogsss("过站失败----" + theAssyRouteCheck);
                    label10.ForeColor = Color.Red;
                    label10.Text = theAssyRouteCheck;

                    button5.BackColor = Color.Red;
                    button5.Text = "Mes过站失败";
                }

            }
            catch (Exception ex)
            {
                //lbl_3.Text = ex.Message;
                //lbl_3.BackColor = Color.Red;
                found_ng1 = true;
                //lbl_pass.Text = "FAIL";
                //lbl_pass.BackColor = Color.Red;
                Util.writelogsss("过站失败----" + ex.Message);
                label10.ForeColor = Color.Red;
                label10.Text = ex.Message;

                button5.BackColor = Color.Red;
                button5.Text = "Mes过站失败";
                //Errcode += "," + oErrMessage;
            }




        }

        //public void send_guozhan_lq()
        //{
        //    try
        //    {
        //        string fields = "";
        //        found_ng1 = false;

        //        //LCMESHelper GH = new LCMESHelper();
        //        //MESHelper GP = new MESHelper();
        //        string oIMEI1 = "";
        //        string oIMEI2 = "";
        //        string oMEID = "";
        //        string oNetCode = "";
        //        string oPSN = "";
        //        string oSN = "";
        //        string oID1 = "";
        //        string oID2 = "";
        //        string oID3 = "";
        //        string oID4 = "";
        //        string oID5 = "";
        //        string oErrMessage = "";
        //        Util.writelogsss("listMesSN[0]----" + thsn[0]);
        //        bool aa = false;
        //        //bool aa = System.Convert.ToBoolean(GH.GetMEIRange(listMesSN[0], out oIMEI1, out oIMEI2, out oMEID, out oNetCode, out oPSN, out oTSN, out oSN, out oID1, out oID2, out oID3, out oID4, out oID5, out oErrMessage));
        //        //aa = GH.GetMEIRange(listMesSN[0], out oIMEI1, out oIMEI2, out oMEID, out oNetCode, out oPSN, out oTSN, out oSN, out oID1, out oID2, out oID3, out oID4, out oID5, out oErrMessage);
        //        aa = GH.GetTSN(thsn[0], out oTSN, out oErrMessage);

        //        Util.writelogsss("oTSN----" + oTSN);

        //        Util.writelogsss("GetMEIRange--oErrMessage----" + oErrMessage);

        //        if (aa == false)
        //        {

        //            //lbl_3.Text = oErrMessage;
        //            //lbl_3.BackColor = Color.Red;
        //            found_ng1 = true;

        //            Util.writelogsss("过站失败----" + oErrMessage);
        //            label10.ForeColor = Color.Red;
        //            label10.Text = oErrMessage;

        //            button5.BackColor = Color.Red;
        //            button5.Text = "Mes过站失败";

        //            //lbl_pass.Text = "FAIL";
        //            //lbl_pass.BackColor = Color.Red;
        //            //Errcode += "," + oErrMessage;
        //            return;
        //        }

        //        string ttt2 = "";
        //        aa = GP.GetItemCodeBySn(thsn[0], out ttt2, out oErrMessage);

        //        Util.writelogsss("GetItemCodeBySn----" + ttt2);




        //        //oTSN = listMesSN[0];
        //        aa = System.Convert.ToBoolean(GP.CheckRoutePassed(oTSN, IniStatus.iResCode, out oErrMessage));
        //        if (aa == false)
        //        {
        //            //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = GH.CheckRoutePassed--false-" + oErrMessage, Color.Black);

        //            Util.writelogsss("GP.CheckRoutePassed--false-" + oErrMessage);

        //            if (oErrMessage.Contains("重复"))
        //            {


        //                //lbl_3.Text = oErrMessage;
        //                //lbl_3.BackColor = Color.Green;
        //                //lbl_pass.Text = "PASS";
        //                //lbl_pass.BackColor = Color.Green;




        //                Util.writelogsss("过站CheckRoutePassed成功----");
        //                SetNotifyMessage("过站CheckRoutePassed成功----");
        //                return;
        //            }
        //            if (oErrMessage.Contains("途程"))
        //            {
        //                found_ng_tc = true;

        //            }
        //            found_ng1 = true;
        //            //lbl_3.Text = oErrMessage;
        //            //lbl_3.BackColor = Color.Red;

        //            //lbl_pass.Text = "FAIL";
        //            //lbl_pass.BackColor = Color.Red;

        //            //Errcode += "," + oErrMessage;
        //            Util.writelogsss("过站失败CheckRoutePassed----" + oErrMessage);
        //            label10.ForeColor = Color.Red;
        //            label10.Text = oErrMessage;

        //            button5.BackColor = Color.Red;
        //            button5.Text = "Mes过站失败";


        //            return;
        //        }



        //        if (found_ng1 == true)
        //        {
        //            Util.writelogsss("过站CheckRoutePassed成功----");

        //            aa = System.Convert.ToBoolean(GP.SetMobileData(oTSN, IniStatus.iResCode, "1", "NG", "", out oErrMessage));
        //        }
        //        else
        //        {
        //            Util.writelogsss("过站CheckRoutePassed成功----");

        //            aa = System.Convert.ToBoolean(GP.SetMobileData(oTSN, IniStatus.iResCode, "1", "OK", "", out oErrMessage));
        //        }

        //        if (aa == false)
        //        {
        //            Util.writelogsss("过站SetMobileData失败----" + oErrMessage);
        //            label10.ForeColor = Color.Red;
        //            label10.Text = oErrMessage;

        //            button5.BackColor = Color.Red;
        //            button5.Text = "Mes过站失败";
        //            //lbl_3.Text = oErrMessage;
        //            //lbl_3.BackColor = Color.Red;
        //            found_ng1 = true;
        //            //lbl_pass.Text = "FAIL";
        //            //lbl_pass.BackColor = Color.Red;

        //            //Errcode += "," + oErrMessage;
        //            return;
        //        }
        //        else
        //        {
        //            if (found_ng1 == true)
        //            {
        //                //lbl_pass.Text = "LOGO-NG上传成功";
        //                //lbl_pass.BackColor = Color.Red;
        //                Util.writelogsss("过站SetMobileData失败----" + oErrMessage);
        //                label10.ForeColor = Color.Red;
        //                label10.Text = oErrMessage;

        //                button5.BackColor = Color.Red;
        //                button5.Text = "Mes过站失败";

        //            }
        //            else
        //            {
        //                //lbl_pass.Text = "核对-PASS";
        //                //lbl_pass.BackColor = Color.Green;
        //                label10.ForeColor = Color.Green;
        //                label10.Text = oErrMessage;

        //                button5.BackColor = Color.Green;
        //                button5.Text = "Mes已过站";



        //                Util.writelogsss("过站SetMobileData成功----");
        //                SetNotifyMessage("过站SetMobileData成功----");
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        //lbl_3.Text = ex.Message;
        //        //lbl_3.BackColor = Color.Red;
        //        found_ng1 = true;
        //        //lbl_pass.Text = "FAIL";
        //        //lbl_pass.BackColor = Color.Red;
        //        Util.writelogsss("过站失败----" + ex.Message);
        //        label10.ForeColor = Color.Red;
        //        label10.Text = ex.Message;

        //        button5.BackColor = Color.Red;
        //        button5.Text = "Mes过站失败";
        //        //Errcode += "," + oErrMessage;
        //    }
        //}

        //public void UpdateMES_QiMa()
        //{
        //    try
        //    {

        //        found_ng_tc = false;
        //        string fields = "";
        //        string sn = DateTime.Now.ToString("HH_mm_ss_fff");
        //        if(thsn.Count>0)
        //        {
        //            sn = oTSN;

        //        }
        //        //btn_barcode.Text = sn;
        //        //DLL.barcode_code = sn;

        //        string MoCode = "";
        //        string oErrMessage = "";

        //        //string OpName = System.Convert.ToString(username);

        //        //string IResCode = System.Convert.ToString(name_gwzy);
        //        Util.writelogsss("listMesSN.Count----" + thsn.Count.ToString());

        //        string[] IDCode = new string[thsn.Count-1];

        //        for (int i = 0; i < thsn.Count-1; i++)
        //        {
        //            IDCode[i] = thsn[i+1].Trim();

        //        }

        //        //LCMESHelper GH = new LCMESHelper();
        //        //MESHelper GP = new MESHelper();

        //        string osn = "";
        //        string tt = "";
        //        //lbl_3.Text = "";
        //        //lbl_pass.Text = "";

        //        bool aa = false;

        //        aa = System.Convert.ToBoolean(GP.CollectMaterial("0", sn, MoCode, IDCode, "", IniStatus.iOperator, IniStatus.iResCode2, out oErrMessage));

        //        if (aa == false)
        //        {
        //            if (oErrMessage.Contains("重复采集") || oErrMessage.Contains("RePeat"))
        //            {
        //                label10.ForeColor = Color.Green;
        //                label10.Text = oErrMessage;

        //                button5.BackColor = Color.Green;
        //                button5.Text = "Mes已绑定过站";



        //                Util.writelogsss("绑定-绑定成功----");
        //                SetNotifyMessage("绑定-绑定成功----");

        //            }
        //            else
        //            {

        //                //lbl_3.Text = oErrMessage;
        //                //lbl_3.BackColor = Color.Red;
        //                //FOUND_NG_ALL = true;
        //                //lbl_pass.Text = "FAIL";
        //                //lbl_pass.BackColor = Color.Red;
        //                Util.writelogsss("绑定-绑定失败----"+ oErrMessage);
        //                //ListBox1.Items.Add("绑定-str8.Substring(InStr(str8, content) + 10, str8.Length - InStr(str8, content) - 13)----" + str8);
        //                //ListBox1.Items.Add("绑定-绑定失败----");
        //                label10.ForeColor = Color.Red;
        //                label10.Text = oErrMessage;

        //                button5.BackColor = Color.Red;
        //                button5.Text = "Mes绑定失败";
        //                g_bFinalIsOk = false;

        //                return;
        //            }

        //        }
        //        else
        //        {
        //            //lbl_pass.Text = "PASS";
        //            //lbl_pass.BackColor = Color.Green;
        //            label10.ForeColor = Color.Green;
        //            label10.Text = oErrMessage;

        //            button5.BackColor = Color.Green;
        //            button5.Text = "Mes已绑定过站";



        //            Util.writelogsss("绑定-绑定成功----");
        //            SetNotifyMessage("绑定-绑定成功----");

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        //lbl_3.Text = ex.Message;
        //        //lbl_3.BackColor = Color.Red;
        //        //FOUND_NG_ALL = true;
        //        //lbl_pass.Text = "FAIL";
        //        //lbl_pass.BackColor = Color.Red;
        //        label10.ForeColor = Color.Red;
        //        label10.Text = ex.Message;
        //        Util.writelogsss("绑定-Mes绑定失败----"+ ex.Message);

        //        button5.BackColor = Color.Red;
        //        button5.Text = "Mes绑定失败";
        //        g_bFinalIsOk = false;

        //    }
        //}



        public static string yanzheng(string szUser, string szPassword, string szDatabase, string zhanghao, string mima)
        {
            string re = "";

            try
            {

                string str1 = "{" + System.Convert.ToString(Strings.Chr(34)) + ("user" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szUser + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("password" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szPassword + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("method" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + ("MES_BA_WI6013" + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("servername" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szDatabase + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("methodparameter" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + "{" + ("\\" + Strings.Chr(34)) + "Account" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + zhanghao.ToString() + ("\\" + Strings.Chr(34)) + "," + ("\\" + Strings.Chr(34)) + "Password" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + mima.ToString() + ("\\" + Strings.Chr(34)) + ("}" + Strings.Chr(34)) + "}";
                Util.Notify(str1);
                Util.writelogsss(str1);

                string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                Util.Notify(str11);

                string str2 = WebReferences.WMI01(str11);
                Util.Notify(str2);
                Util.writelogsss(str2);

                if (str2.Contains("true"))
                {
                    string str12 = "{" + System.Convert.ToString(Strings.Chr(34)) + ("user" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szUser + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("password" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szPassword + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("method" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + ("MES_BA_WI6014" + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("servername" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + (szDatabase + Strings.Chr(34)) + ("," + Strings.Chr(34)) + ("methodparameter" + Strings.Chr(34)) + (":" + Strings.Chr(34)) + "{" + ("\\" + Strings.Chr(34)) + "Account" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + zhanghao.ToString() + ("\\" + Strings.Chr(34)) + "," + ("\\" + Strings.Chr(34)) + "FormName" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + "GCheckGiftBox" + ("\\" + Strings.Chr(34)) + "," + ("\\" + Strings.Chr(34)) + "Auth" + ("\\" + Strings.Chr(34)) + ":" + ("\\" + Strings.Chr(34)) + "query" + ("\\" + Strings.Chr(34)) + ("}" + Strings.Chr(34)) + "}";
                    Util.Notify(str12);
                    Util.writelogsss(str12);

                    string str13 = AES256_Encrypt(str12, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                    Util.Notify(str13);
                    Util.writelogsss(str13);

                    string str14 = WebReferences.WMI01(str13);
                    Util.Notify(str14);
                    Util.writelogsss(str14);

                    if (str14.Contains("true"))
                    {

                        re = str14;
                        return re;
                    }
                    else
                    {
                        MessageBox.Show("账号权限验证失败=" + str14);
                        re = str14;
                        return re;

                    }
                }
                else
                {
                    MessageBox.Show("账号密码验证失败=" + str2);
                    re = str2;
                    return re;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("账号密码验证失败=" + ex.Message);
                Util.Notify(ex.Message);
                re = ex.Message;
                return re;
            }

            return re;
        }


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

            frmCameraSetting settingForm = new frmCameraSetting(cameraSelect,listCameraPram);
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

                //try
                //{
                //    ToolsFactory.SaveTools(UserSetting.Instance.ProjectPath);
                //    UserSetting.Instance.SaveSetting();
                //    SetNotifyMessage(string.Format("相机设置已保存"));
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show("保存失败:" + ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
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
            SendWinformMessage("556677--88aa");
            int idx = comboBox_CamShotPos.SelectedIndex;
            int iddxx = currentSettingIndex + idx + (currentSettingIndex-1);
            beTest = true;
            HWndCtrl hWndctrl = CameraShowUnitDic[iddxx].HWndUnit.HWndCtrl;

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


            //ImageEventArgs imageData = new ImageEventArgs(Command.拍照位置1+idx+1, hWndctrl.getWndImage(), currentSettingIndex);
            ImageEventArgs imageData = new ImageEventArgs(Command.拍照位置1 + idx, hWndctrl.getWndImage(), currentSettingIndex);

            //StopCameraContinuousShot();
            //g_bFinalIsOk = g_bIsOk[iddxx - 1] = true;
            foreach (var item in ToolsFactory.ToolsDic[iddxx])
            {
                item.IsRuned = false;
            }
            bShowResult = false;
            if(iddxx>2)
            {
                RunningImage(imageData, true);

            }
            else
            {
                the3DImageEvent = new ImageEventArgs(Command.拍照位置1 + idx, hWndctrl.getWndImage(), currentSettingIndex); ;
                //bkg_ThrreD_DoWork(true, null);
                Run3DImage(imageData);

            }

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

            //if (cameraSelect == null)
            //{
            //    MessageBox.Show("相机未连接 ", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}
            //if (cameraSelect.IsLink == false)
            //{
            //    CameraPram cameraPram = ToolsFactory.GetCameraPram(cameraSelect.CameraIndex);

            //    if (cameraSelect.Open())
            //    {
            //        cameraSelect.ShuterCur = cameraPram.Shutter;
            //        cameraSelect.GainCur = cameraPram.Gain;
            //        cameraSelect.TriggerDelayAbs = cameraPram.TriggerDelayAbs;
            //        cameraSelect.LineDebouncerTimeAbs = cameraPram.LineDebouncerTimeAbs;
            //        cameraSelect.OutLineTime = cameraPram.OutLineTime;
            //        cameraSelect.ImageAngle = cameraPram.ImageAngle;
            //        cameraSelect.UseFlag = cameraPram.UseFlag;
            //    }
            //    if (cameraSelect.IsLink == false)
            //    {
            //        MessageBox.Show("相机未连接 ", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        return;
            //    }
            //}

            ////修改关联的运行按钮状态
            ////btnRun.Text = "运行";
            ////btnRun.BackColor = SystemColors.Control;

            //foreach (var item in CameraManger.CameraDic.Values)
            //{
            //    if (item.IsContinuousShot && item.CameraIndex != cameraSelect.CameraIndex)
            //    {
            //        item.ContinuousShotStop();
            //    }
            //}

            //List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(cameraSelect.CameraIndex);

            //int idx = comboBox_CamShotPos.SelectedIndex;

            //cameraSelect.ShuterCur = listCameraPram[idx].Shutter;
            //cameraSelect.GainCur = listCameraPram[idx].Gain;


            //if (cameraSelect.IsContinuousShot)
            //{
            //    btnContinuousShot.Text = "连续采集";
            //    cameraSelect.ContinuousShotStop();
            //}
            //else
            //{
            //    btnContinuousShot.Text = "停止采集";
            //    cameraSelect.ContinuousShot();
            //}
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
                    LoginSetting(false);

                    string iniPath = Environment.CurrentDirectory + "\\JobFiles" + "\\" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".ini";


                    INIOperation.INIWriteValue(iniPath, "pppp", "pointprj1", IniStatus.Keyenceprj1);
                    INIOperation.INIWriteValue(iniPath, "pppp", "pointprj2", IniStatus.Keyenceprj2);



                    ToolsFactory.SaveTools(UserSetting.Instance.ProjectPath);
                    ok = true;
                    MessageBox.Show("数据保存成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Util.writelogsss(ex.Message);
                    message = ex.Message;
                }
            });
            //if (ok)
            //{
            //    UserSetting.Instance.SaveSetting();
            //    //InitResultTablte();
            //    LoginSetting(true);
            //    Util.writelogsss(UserSetting.Instance.ProjectPath);
            //    Util.writelogsss(Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".prj");

            //    UploadECCInvoice_Intranetmd(UserSetting.Instance.ProjectPath, Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".prj");
            //    MessageBox.Show("数据保存成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    MessageBox.Show(message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

            mainframe.button_save_file.Enabled = true;
        }
        private async void btnSaveProjectAs_Click(object sender, EventArgs e)
        {
            string files;
            saveProjectFileDialog.FileName = IniStatus.prjName + "-" + IniStatus.themac;
            if (saveProjectFileDialog.ShowDialog() == DialogResult.OK)
            {
                files = saveProjectFileDialog.FileName;
                bool ok = false;
                string message = "";

                await Task.Run(() =>
                {
                    try
                    {
                        LoginSetting(false);

                        string iniPath = Environment.CurrentDirectory + "\\JobFiles" + "\\" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".ini";


                        INIOperation.INIWriteValue(iniPath, "pppp", "pointprj1", IniStatus.Keyenceprj1);
                        INIOperation.INIWriteValue(iniPath, "pppp", "pointprj2", IniStatus.Keyenceprj2);



                        ToolsFactory.SaveTools(files);
                        ok = true;
                        MessageBox.Show("数据保存成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("保存失败:" + ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Util.writelogsss(ex.Message);
                        message = ex.Message;
                    }
                });

                //if (ok)
                //{
                //    UserSetting.Instance.ProjectPath = files;

                //    UserSetting.Instance.SaveSetting();
                //    //InitResultTablte();
                //    LoadProject();

                //    LoginSetting(true);

                //    Util.writelogsss(files);
                //    Util.writelogsss(Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".prj");

                //    UploadECCInvoice_Intranetmd(files, Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".prj");


                //    MessageBox.Show("数据保存成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
                //else
                //{
                //    MessageBox.Show(message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}

            }/* if */
        }
        public void menuClick(object sender, EventArgs e)
        {
            ToolStripItem item = sender as ToolStripItem;

            switch(item.Text)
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

        public void  HwndDbClickEvent(object sender, MouseDbdownEventArgs e)
        {
            if (1==e.dbIdx)
            {
                for (int i =0; i < CameraShowUnitDic.Count;i++)
                {
                    currentSettingIndex = i + 1;
                    if (sender == CameraShowUnitDic[i+1].HWndUnit.HWndCtrl)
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
                    currentSettingIndex = 1;
                    //ChangeSize(1);
                    break;
                case "btnCamera2":
                    currentSettingIndex = 2;
                    //ChangeSize(2);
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
                //LoadProject();
                mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                UserSetting.Instance.SaveSetting();
                try
                {


                    string iniPath = Environment.CurrentDirectory + "\\JobFiles" + "\\" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".ini";



                    IniStatus.Keyenceprj1 = INIOperation.INIGetStringValue(iniPath, "pppp", "pointprj1", null);
                    IniStatus.Keyenceprj2 = INIOperation.INIGetStringValue(iniPath, "pppp", "pointprj2", null);

                    if (IniStatus.Keyenceprj1.Length < 2)
                    {
                        IniStatus.Keyenceprj1 = "0000";

                    }
                    if (IniStatus.Keyenceprj2.Length < 2)
                    {
                        IniStatus.Keyenceprj2 = "0001";

                    }
                }
                catch (Exception ex)
                {

                    Util.writelogsss(ex.Message);

                }
                LoginSetting(true);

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
                    //SaveResult(i, files);
                }

                InitResultTablte();
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("运行结果保存出现异常"));
            }

        }

        public void OnClose()
        {
            //StatusManger.Instance.InvocModbus[0].Close();
            //StatusManger.Instance.InvocModbus[1].Close();

            try
            {
                string iniPath = Environment.CurrentDirectory + "\\user.ini";


                INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount3d", ng_3d.ToString());
                INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount2d", ng_2d.ToString());
                INIOperation.INIWriteValue(iniPath, "setting", "okImageCount", ok_count.ToString());
                INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount", count_3d.ToString());
                INIOperation.INIWriteValue(iniPath, "database", "FpWOName", IniStatus.szFpWOName);
                INIOperation.INIWriteValue(iniPath, "setting", "MES", IniStatus.theMES);

                //INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount3d", ng_count3d.ToString());
                //INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount2d", ng_count2d.ToString());
                //INIOperation.INIWriteValue(iniPath, "setting", "okImageCount", ok_count.ToString());


                INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue1", IniStatus.pointvalue1.ToString());
                INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue2", IniStatus.pointvalue2.ToString());

            }
            catch (Exception ex)
            {
                MessageBox.Show("关闭异常：" + ex.ToString());
            }
            try
            {
                if (IniStatus.theMES == "HUAQIN")
                {
                    IniStatus.hqmes.uninit();

                    Util.writelogsss("MES成功释放");
                }

            }
            catch (Exception ex)
            {
                Util.writelogsss("MES释放失败hqmes.uninit()" + ex.ToString());
            }

            //int num = 21;
            Util.writelogsss("软件关闭");

            plcFrm.sendstHCsj(1205, 0);
            Thread.Sleep(500);
            CameraManger.Close();



            //string iniPath = Environment.CurrentDirectory + "\\user.ini";


            //INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount3d", ng_3d.ToString());
            //INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount2d", ng_2d.ToString());
            //INIOperation.INIWriteValue(iniPath, "setting", "okImageCount", count_3d.ToString());
            //INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount", count_2d.ToString());
            //INIOperation.INIWriteValue(iniPath, "database", "FpWOName", IniStatus.szFpWOName);

            ////INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount3d", ng_count3d.ToString());
            ////INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount2d", ng_count2d.ToString());
            ////INIOperation.INIWriteValue(iniPath, "setting", "okImageCount", ok_count.ToString());


            //INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue1", IniStatus.pointvalue1.ToString());
            //INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue2", IniStatus.pointvalue2.ToString());
            //CameraManger.Close();
            //foreach (var item in CameraManger.CameraDic.Values)
            //{
            //    if (item.IsLink)//
            //    {
            //        if (item.IsContinuousShot)
            //        {
            //            item.ContinuousShotStop();
            //        }
            //    }
            //}
            ////Global.SetValue("database", "FpWOName", Global.szFpWOName.ToString());

            //string thepp1 = "";
            //string thepp2 = "";

            //for (int i = 0; i < 30; i++)
            //{
            //    thepp1 += "," + thepoints1[i].ToString();
            //    thepp2 += "," + thepoints2[i].ToString();
            //}
            //string iniPath2 = Environment.CurrentDirectory + "\\JobFiles\\Job.ini";

            //INIOperation.INIWriteValue(iniPath2, "yanzheng", "pointini1", thepp1);
            //INIOperation.INIWriteValue(iniPath2, "yanzheng", "pointini2", thepp2);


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

        public void send_logo111(string SN,int flag)
        {

            try
            {
                if (!MesEnable)
                {
                    FOUND_NG_ALL = false;
                    Util.writelogsss("MES离线,不上传MES过站");
                    SetNotifyMessage("MES离线,不上传MES过站");

                    //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":MES离线,不上传MES过站", Color.Black);
                    return;
                }
                string re;
                //if (IniStatus.hqmes == null)
                //{
                //    IniStatus.hqmes = new hq_mes();
                //}
                IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_link + "  toolName:" + IniStatus.toolName);

                Util.writelogsss("SN:" + SN + "  ActionName:" + IniStatus.ActionName_link + "  toolName:" + IniStatus.toolName);

                //re = IniStatus.hqmes.init();//(SN, IniStatus.ActionName_logo, IniStatus.toolName)
                //Util.writelogsss("IniStatus.hqmes.init:" + re);
                if(bangding)
                {
                    re = IniStatus.hqmes.guozhan_AutoLink(SN, IniStatus.ActionName_link, IniStatus.toolName, thsn, thsn);

                }
                else
                {
                    //re = IniStatus.hqmes.guozhan1(SN, IniStatus.ActionName_link, IniStatus.toolName, true);//(SN, IniStatus.ActionName_logo, IniStatus.toolName)
                    re = IniStatus.hqmes.guozhan(SN, IniStatus.ActionName_link, IniStatus.toolName);//(SN, IniStatus.ActionName_logo, IniStatus.toolName)

                }

                Util.writelogsss("IniStatus.hqmes.guozhan_AutoLink:" + re);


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
                    button5.BackColor = Color.Green;
                    button5.Text = "过站成功";
                    //label11.Text = res;
                    //label10.ForeColor = Color.Green;

                    //outmsg(RichTextBox_mes, vbCrLf, Color.Red);
                    //outmsg(RichTextBox_guocheng, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
                    //outmsg(RichTextBox_mes, Format(Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 过站成功-" + res, Color.Green);
                    Util.writelogsss("过站成功" + res);
                    //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":过站成功" + res, Color.Green);

                    SetNotifyMessage("过站成功:" + res);
                    ShowMes(re, true, flag);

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
                    g_bFinalIsOk = false;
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
                    button5.BackColor = Color.Red;
                    button5.Text = "过站失败";
                    Util.writelogsss("过站失败" + res);
                    //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":过站失败" + res, Color.Red);
                    ShowMes(re, false, flag);
                    //label11.Text = "过站失败" + res;
                    //label10.ForeColor = Color.Green;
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
                g_bFinalIsOk = false;

                FOUND_NG_ALL = true;
                ShowMes("过站异常："+ex.Message, false, flag);
                button5.BackColor = Color.Red;
                button5.Text = "过站失败";
            }


        }

        public void send_logoNG(string SN)
        {

            try
            {
                if (!MesEnable)
                {
                    FOUND_NG_ALL = false;
                    Util.writelogsss("MES离线,不上传MES过站");
                    SetNotifyMessage("MES离线,不上传MES过站");

                    //outmsg(Richtextbox_gouchengShow, DateTime.Now.ToString("HH:mm:ss") + ":MES离线,不上传MES过站", Color.Black);
                    return;
                }
                string re;
                //if (IniStatus.hqmes == null)
                //{
                //    IniStatus.hqmes = new hq_mes();
                //}
                IniStatus.hqmes.writelog("SN:" + SN + "  ActionName:" + IniStatus.ActionName_link + "  toolName:" + IniStatus.toolName);

                Util.writelogsss("SN:" + SN + "  ActionName:" + IniStatus.ActionName_link + "  toolName:" + IniStatus.toolName);

                re = IniStatus.hqmes.init();//(SN, IniStatus.ActionName_logo, IniStatus.toolName)
                //Util.writelogsss("IniStatus.hqmes.init:" + re);


                re = IniStatus.hqmes.guozhan1(SN, IniStatus.ActionName_link, IniStatus.toolName, false);//(SN, IniStatus.ActionName_logo, IniStatus.toolName)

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
        private void btnRun_Click(object sender, EventArgs e)
        {
            StatusManger status = StatusManger.Instance;
            if (CameraManger.CameraDic == null )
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


        private void ShowMessage(int cameraIndex,string str)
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


        private void  ReadInvocModbusData(int idx =1 )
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
                plcFrm.ModbusTcpEvent += OnReceveModBusDataProc;
                plcFrm.ModbusTcpEvent3d += OnReceveModBusDataProc3d;
                plcFrm.ModbusTcpEvent3d2 += OnReceveModBusDataProc3d2;
                plcFrm.ModbusTcpEvent2d2 += OnReceveModBusDataProc2;

                plcFrm.ModbusTcpEventplc += OnReceveModBusDataProc2d2;

                //plcFrm.ModbusTcpEvent2d2 += OnReceveModBusDataProc2d2;

            }

            hThreadPoint = new Thread(new ParameterizedThreadStart(sendPointcommand));
            hThreadPoint.IsBackground = true;
            hThreadPoint.Start();

            Thread.Sleep(200);



            //Util.writelogsss("软件关闭");
            plcFrm.sendstHCsj(1205, 0);

            Thread.Sleep(300);
            plcFrm.sendstHCsj(1205, 1);


            Task.Run(() =>
            {
                //Common.FileAct.FileManger.DeleteFile("D:\\生产图片\\Data", IniStatus.Instance.SavaImageDay);

            });
            //#endif

            //pictureUnit1.ShowScreenshots();
        }

        #region 获取硬盘空间
        //☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆
        //           检查硬盘可用空间
        //☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆☆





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

#endregion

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
            if (listSelect.Count<1)
            {
                MessageBox.Show("当前未选中任何工具", "提示",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            HImage imgTrain = CurrentImgArrary[currentSettingIndex - 1].CopyImage();

            foreach (var item in ToolsFactory.ToolsDic[currentSettingIndex])
            {
                for (int i = 0; i < listSelect.Count;i++)
                {
                    if(item.Name == listSelect[i])
                    {
                        if (DialogResult.OK == MessageBox.Show("是否注册图像到"+ item.Name, "提示",MessageBoxButtons.OKCancel) )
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


        public void button_reset_Click(object sender, EventArgs e)
        {
            if(null != cardItem)
            {
                cardItem.Go_Home();
            }
        }


       private  void  button_One_Click(Command cmd)
        {
            if(null == cameraSelect)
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

        private void button5_Click_3(object sender, EventArgs e)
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

        private  void button5_Click_2(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        public void ShowCalibForm()
        {
            if(null== CurrentImgArrary[currentSettingIndex - 1])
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
        //private void Util.writelogsss(object s)
        //{
        //    try
        //    {
        //        //string iniPath = Environment.CurrentDirectory + "\\user.ini";

        //        StreamWriter fs = default(StreamWriter);
        //        fs = new StreamWriter(Environment.CurrentDirectory + "\\log\\" + " 运行数据"+DateTime.Now.ToString("yyyy-MM-dd") + ".log", true);
        //        fs.WriteLine("[" + string.Format(DateTime.Now.ToString("HH:mm:ss:fff") + "]----->>")+s);
        //        //fs.WriteLine(s);

        //        fs.Flush();
        //        fs.Close();
        //    }
        //    catch (Exception)
        //    {

        //    }

        //}
        //private void WriteLogss(Type t, string msg)
        //{
        //    log4net.ILog log = log4net.LogManager.GetLogger(t);
        //    log.Info(msg);

        //}
        private void button_reset_data_Click(object sender, EventArgs e)
        {
            //string timesn= "HQ24021611718";

            //send_logo111(timesn,1);
            //string UploadBarcode = "";

            //thsn = new List<string>();

            //thsn.Add("111");
            //thsn.Add("211");
            //thsn.Add("311");
            //thsn.Add("411");
            //thsn.Add("511");

            //thsn.Add("611");
            //thsn.Add("711");
            //thsn.Add("811");
            //thsn.Add("911");
            //thsn.Add("9911");

            //for (int i = 1; i < codemes.Count; i++)
            //{
            //    if (i == 1)
            //    {
            //        UploadBarcode = "\u0022" + codemes[i] + "\u0022" + ":" + "\u0022" + thsn[i] + "\u0022";
            //    }
            //    else
            //    {
            //        UploadBarcode = UploadBarcode + "," + "\u0022" + codemes[i] + "\u0022" + ":" + "\u0022" + thsn[i] + "\u0022";
            //    }
            //}
            //string timesn = "0002200";
            //string json = "{" + "\u0022" + "Fsn" + "\u0022" + ":" + "\u0022" + timesn + "\u0022" + ","
            //    + "\u0022" + "FprocCode" + "\u0022" + ":" + "\u0022" + IniStatus.FprocCode + "\u0022" + ","
            //    + "\u0022" + "Fline" + "\u0022" + ":" + "\u0022" + IniStatus.Fline + "\u0022" + ","
            //    + "\u0022" + "FworkOrder" + "\u0022" + ":" + "\u0022" + IniStatus.WorkOrder + "\u0022" + ","
            //    + "\u0022" + "Fuser" + "\u0022" + ":" + "\u0022" + IniStatus.Fuser + "\u0022" + ","
            //    + "\u0022" + "FpcName" + "\u0022" + ":" + "\u0022" + IniStatus.FpcName + "\u0022" + "," + UploadBarcode + ","
            //    + "\u0022" + "snType" + "\u0022" + ":" + "\u0022" + IniStatus.snType + "\u0022" + "}";




            //Util.writelogsss("testCheck----" + json);



            //string pattern = "[A-Za-z0-9]";
            //ComboBox1.Items.Add("df!dsf#*fds43-544565");

            //MatchCollection listss = Regex.Matches("df!dsf#*fds43-544565", pattern);
            //string theee = "";
            //foreach (var v in listss)
            //{
            //    theee += v.ToString();
            //}


            //ComboBox1.Items.Add(theee);
            //Thread.Sleep(20);
            //ComboBox1.Items.Add("dfjfjfdjhgfjfgjk2");
            ////Thread.Sleep(20);
            //ComboBox1.Items.Add("dfjfjfdjhgfjfgjk3");
            ////Thread.Sleep(20);
            //ComboBox1.Items.Add("dfjfjfdjhgfjfgjk4");
            ////Thread.Sleep(20);
            //ComboBox1.Items.Add("dfjfjfdjhgfjfgjk5");
            ////Thread.Sleep(20);
            //ComboBox1.Items.Add("dfjfjfdjhgfjfgjk6");
            ////Thread.Sleep(20);
            //ComboBox1.Items.Add("dfjfjfdjhgfjfgjk7");
            ////Thread.Sleep(20);
            //ComboBox1.Items.Add("dfjfjfdjhgfjfgjk8");
            //Thread.Sleep(20);
            //DateTime dt1 = DateTime.Now;
            //SetNotifyMessage("dt1:"+ dt1.ToString("HH_mm_ss_fff"));
            //SetNotifyMessage("dt1:" + dt1.ToString("HHmmssfff"));
            //string thetime = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
            //long timmm = long.Parse(thetime.Replace("_", ""));
            //SetNotifyMessage("timmm:" + timmm.ToString());

            //string theee = ",11,22,33,44,55,66";
            //string[] therrrr = theee.Split(',');
            //for(int i=0; i< therrrr.Length; i++)
            //{
            //    SetNotifyMessage(therrrr[i]);
            //}

            //object[] args = new object[1];
            //args[0] = "kdfjksfsjklfjkffjksjkfsjkjfk";
            //Object obj = webService.InvokeWebService(IniStatus.baseUrl, "testCheck", args);

            //string tttt = ",22,33,44";

            //SetNotifyMessage(tttt);
            //string[] theee = tttt.Split(',');
            //SetNotifyMessage("theee.count:" + theee.Length.ToString());

            //SetNotifyMessage("theee[0]:" + theee[0]);
            //SetNotifyMessage("theee[1]:" + theee[1]);
            //string ngmsg = "dsdkfjsdkfsjakd" + "," + "c105-1，螺丝1";
            //SetNotifyMessageNG(ngmsg);

            //try
            //{
            //    string theser = mServiceLib.TestConnection();
            //    //thsn = new List<string>();
            //    //thsn.Add("SDJHAJFJHFDJKFDSJLKFJK");

            //    //thsn[0] = "SDJHAJFJHFDJKFDSJLKFJK";
            //    //Util.writelogsss("thsn[0]----" + thsn[0]);
            //    Util.writelogsss("XKtheser:" + theser);

            //    theser = mServiceLib.I_RouteCheck("8S41AA004119XK1326H01T6", "ASSY-ATTACH-LINK1", "A06-ASSY-ATTACH-LINK1");
            //    Util.writelogsss("I_RouteCheck:" + theser);

            //    theser = mServiceLib.I_ScardForWoCode("8S41AA004119XK1326H01T6", "M01-22060864");
            //    Util.writelogsss("I_ScardForWoCode:" + theser);

            //    string[] theserSS = mServiceLib.GetWoAttach("M01-22060864", "ASSY-ATTACH-LINK1");
            //    Util.writelogsss("GetWoAttach.Length:" + theserSS.Length.ToString());

            //    for (int i = 0; i < theserSS.Length; i++)
            //    {
            //        Util.writelogsss("GetWoAttach:" + theserSS[i]);

            //    }
            //    //XKguozhan();
            //}
            //catch (Exception ex)
            //{                    //
            //    Util.writelogsss("GetWoAttach:" + ex.Message);

            //}

            //string VPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HH_mm_ss_fff") + ".csv";
            //Util.writelogsss("结果_Fresult----" + VPath);
            //string VPath1 = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmmss") + ".csv";
            //Util.writelogsss("结果_Fresult----" + VPath1);

            //string strCSVPath = strCSVFolder + "ALLDATA-" + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

            //SaveCSV(strCSVPath, theFirstre + theTwore, theFirstname+theTwoname,"000");
            //Yoga.WebReference.WebService SoapClient1 = new Yoga.WebReference.WebService();
            //CheckModel thecheck = new CheckModel()
            //{
            //    Fsn = "ACJLUN223M000213",
            //    FprocCode = IniStatus.FprocCode,
            //    Fline = IniStatus.Fline,
            //    FworkOrder = IniStatus.WorkOrder,
            //    Fuser = IniStatus.Fuser,
            //    FpcName = IniStatus.FpcName,
            //};
            ////string theurl = IniStatus.baseUrl + "/api/testCheck";
            //string json = JsonConvert.SerializeObject(thecheck);                                   //转换info对象为json格式
            //                                                                                       //Util.writelogsss("_thecheck----" + json);
            //string theCTS = SoapClient1.testCheck(json);

            //JObject jo2 = (JObject)(JsonConvert.DeserializeObject(theCTS));
            //string thej = System.Convert.ToString(jo2["Fresult"].ToString());
            //Util.writelogsss("结果_testCheck----" + theCTS);
            //Util.writelogsss("结果_Fresult----" + thej);

            //BindModel thebind = new BindModel()
            //{
            //    FboardID = "",
            //    Fsn = "ACJLUN223M000213",
            //    FprocCode = IniStatus.FprocCode,
            //    Fline = IniStatus.Fline,
            //    FworkOrder = IniStatus.WorkOrder,
            //    FsoftVer = "",
            //    Fuser = IniStatus.WorkOrder,
            //    FpcName = IniStatus.FpcName,
            //    tpSN = "22333",
            //    usbSN = "22333",
            //    Ffixture = "",
            //    Fresult = "OK",
            //    FbugCode = ""

            //};
            ////string theurl2 = IniStatus.baseUrl + "/api/testResult";
            //string json2 = JsonConvert.SerializeObject(thebind);                                   //转换info对象为json格式
            //Util.writelogsss("_thebind----" + json2);

            ////string thepost2 = Post(theurl2, json2);
            //string thepost2 = SoapClient1.testResult(json2);

            ////string theCTS = PostMethod("/testCheck", thecheck);
            ////string theCTS = ConvertToSN(IniStatus.SourceTpye, timesn);
            //Util.writelogsss("结果_thebind----" + thepost2);
            //JObject jo3 = (JObject)(JsonConvert.DeserializeObject(thepost2));
            //string thej2 = System.Convert.ToString(jo3["Fresult"].ToString());

            //object[] args = new object[1];
            //args[0] = json;
            //Object obj = webService.InvokeWebService(IniStatus.baseUrl, "testCheck", args);

            //Util.writelogsss("结果_InvokeWebService----" + obj);
            //JObject jo4 = (JObject)(JsonConvert.DeserializeObject((string)obj));
            //string thej3 = System.Convert.ToString(jo4["Fresult"].ToString());
            //Util.writelogsss("InvokeWebService_thebind----" + thej3);

            //List<pcrlt> thelistpcrlt = new List<pcrlt>();
            //pcrlt thepc = new pcrlt();
            //thepc.TypeName = "batt";
            //thepc.SN = "32332388";
            //thelistpcrlt.Add(thepc);

            //thepc = new pcrlt();
            //thepc.TypeName = "ccatt";
            //thepc.SN = "2232332388";
            //thelistpcrlt.Add(thepc);

            //thepc = new pcrlt();
            //thepc.TypeName = "ddatt";
            //thepc.SN = "5532332388";
            //thelistpcrlt.Add(thepc);

            //string json_preCheck = Newtonsoft.Json.JsonConvert.SerializeObject(thelistpcrlt);
            //Util.writelogsss("json_preCheck----" + json_preCheck);

            //MESHelper GP = new MESHelper();
            //LCMESHelper GH = new LCMESHelper();

            //string tttt = "YD3833223S600807";
            //string ttt2 = "";
            //string oErrMessage = "";
            //bool aa = false;
            ////bool aa = System.Convert.ToBoolean(GH.GetMEIRange(listMesSN[0], out oIMEI1, out oIMEI2, out oMEID, out oNetCode, out oPSN, out oTSN, out oSN, out oID1, out oID2, out oID3, out oID4, out oID5, out oErrMessage));
            ////aa = GH.GetMEIRange(listMesSN[0], out oIMEI1, out oIMEI2, out oMEID, out oNetCode, out oPSN, out oTSN, out oSN, out oID1, out oID2, out oID3, out oID4, out oID5, out oErrMessage);
            //aa = GH.GetTSN(tttt, out oTSN, out oErrMessage);
            //Util.writelogsss("GetTSN----" + oTSN);

            //aa = GP.GetItemCodeBySn(tttt, out ttt2, out oErrMessage);

            //Util.writelogsss("GetItemCodeBySn----" + ttt2);

            //Util.writelogsss("GetItemCodeBySn--oErrMessage----" + oErrMessage);

            //string thecc = " PcbSN";
            //Util.writelogsss("thecc:" + thecc);

            //string thec1 = thecc.Trim();
            //Util.writelogsss("thec1:"+ thec1);

            //string thec2 = thecc.Remove(0, 1);
            //Util.writelogsss("thec2:" + thec2);

            //IniStatus.codevalue = "BHR12121233212";
            //g_bFinalIsOk = false;
            //theFirstvalue = ",-0.472,-0.372,-1.059,-0.787,-0.881,1.6,-0.958,-0.978,-0.479,-0.504,-0.487,-0.552,-0.54,-0.4,-0.506,-0.489,-0.473,-0.404,-0.341,-0.456,-0.461,-0.389,-0.344,-0.369,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0";
            //theTwovalue = ",-0.713,-0.912,-0.914,-1.004,-0.493,1.496,-0.936,-0.437,-0.318,-0.325,-0.393,-0.32,-0.461,-0.526,-0.357,-0.196,-0.355,-0.438,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0";
            //theFirstvalue = "";
            //exportExcel.AddData(IniStatus.codevalue, theFirstvalue, theTwovalue, g_bFinalIsOk);
            //string strFilePath = "D:\\生产图片" + "\\Data\\" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";

            //exportExcel.ExportDataToExcel(strFilePath);

            //SetNotifyMessage("结果数据已保存");
            //Util.writelogsss("结果数据已保存");

            //Util.WriteLog(this.GetType(), "结果数据已保存");

            ////exportExcel.AddData(strTime2, Global.codevalue, str3, str4);
            ////string strFilePath = "D:\\WorkLog\\Data\\" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
            ////string strFilePath = "D:\\room\\exportExcel1\\test4.xlsx";

            if (DialogResult.Yes == MessageBox.Show("是否确定清零?", "提示", MessageBoxButtons.YesNo))
            {
                //ng_count2d = ng_count3d = ok_count = 0;
                ok_count = ng_2d = count_3d = ng_3d = 0;

                DgvResultShow();
            }
            string iniPath = Environment.CurrentDirectory + "\\user.ini";

            INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount3d", ng_3d.ToString());
            INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount2d", ng_2d.ToString());
            INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount", count_3d.ToString());
            INIOperation.INIWriteValue(iniPath, "setting", "okImageCount", ok_count.ToString());

        }
        private void SaveCSV(string filePath, string dataStr, string header, string code2d)
        {

            Task task = new Task(() =>
            {
                try
                {
                    string folderPath = Path.GetDirectoryName(filePath);
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    if (!File.Exists(filePath) && header != "")
                    {
                        using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                        {
                            byte[] buffer = Encoding.Default.GetBytes("二维码," + header + Environment.NewLine);
                            fs.Write(buffer, 0, buffer.Length);
                            fs.Flush();
                        }
                        FileInfo fInfo = new FileInfo(filePath);
                        fInfo.IsReadOnly = false;
                    }
                    if (dataStr != "")
                    {
                        using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                        {
                            //byte[] buffer = Encoding.Default.GetBytes(DateTime.Now.ToString("yyyyMMdd_HHmmss") + "," + dataStr + Environment.NewLine);

                            byte[] buffer = Encoding.Default.GetBytes(code2d + "," + dataStr + Environment.NewLine);
                            fs.Write(buffer, 0, buffer.Length);
                            fs.Flush();
                        }
                        // FileInfo fInfo = new FileInfo(filePath);
                        // fInfo.IsReadOnly = true;
                    }
                }
                catch (Exception ex)
                {                    //
                    Util.writelogsss("SaveCSV_error:" + ex.Message);

                }
            });
            task.Start();
        }
        private void SaveCSVs(string filePath, string dataStr, string header, string header2, string header3, string header4, string code2d)
        {

            Task task = new Task(() =>
            {
                try
                {
                    string folderPath = Path.GetDirectoryName(filePath);
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    if (!File.Exists(filePath) && header != "")
                    {
                        using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                        {
                            byte[] buffer = Encoding.Default.GetBytes("二维码," + header + Environment.NewLine);
                            fs.Write(buffer, 0, buffer.Length);
                            byte[] buffer2 = Encoding.Default.GetBytes("上限," + header2 + Environment.NewLine);
                            fs.Write(buffer2, 0, buffer2.Length);
                            byte[] buffer3 = Encoding.Default.GetBytes("下限," + header3 + Environment.NewLine);
                            fs.Write(buffer3, 0, buffer3.Length);
                            byte[] buffer4 = Encoding.Default.GetBytes("标准值," + header4 + Environment.NewLine);
                            fs.Write(buffer4, 0, buffer4.Length);
                            fs.Flush();
                        }
                        FileInfo fInfo = new FileInfo(filePath);
                        fInfo.IsReadOnly = false;
                    }
                    if (dataStr != "")
                    {
                        using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                        {
                            //byte[] buffer = Encoding.Default.GetBytes(DateTime.Now.ToString("yyyyMMdd_HHmmss") + "," + dataStr + Environment.NewLine);

                            byte[] buffer = Encoding.Default.GetBytes(code2d + "," + dataStr + Environment.NewLine);
                            fs.Write(buffer, 0, buffer.Length);
                            fs.Flush();
                        }
                        // FileInfo fInfo = new FileInfo(filePath);
                        // fInfo.IsReadOnly = true;
                    }
                }
                catch (Exception ex)
                {                    //
                    Util.writelogsss("SaveCSV_error:" + ex.Message);

                }
            });
            task.Start();
        }

        private void SaveCSVNG(string filePath, string dataStr, string header)
        {
            try
            {
                string folderPath = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                if (!File.Exists(filePath) && header != "")
                {

                    using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                    {
                        byte[] buffer = Encoding.Default.GetBytes("时间," + header + Environment.NewLine);
                        fs.Write(buffer, 0, buffer.Length);
                        fs.Flush();
                    }
                    FileInfo fInfo = new FileInfo(filePath);
                    fInfo.IsReadOnly = false;
                }

                if (dataStr != "")
                {

                    using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                    {
                        byte[] buffer = Encoding.Default.GetBytes(DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss") + "," + dataStr + Environment.NewLine);
                        fs.Write(buffer, 0, buffer.Length);
                        fs.Flush();
                    }
                    // FileInfo fInfo = new FileInfo(filePath);
                    // fInfo.IsReadOnly = true;
                }
            }
            catch (Exception ex)
            {

                //
            }

        }
        private void timer_Send_Keys_Click(object sender, EventArgs e)
        {

            try
            {
                timer_Send_Keys.Enabled = false;
                for(int i =0;i< listMesSN.Count; i++)
                {
                    string s = listMesSN[i];
                    SendKeys.SendWait("(" + s + ")");
                    Thread.Sleep(10);
                    SendKeys.SendWait("{ENTER}");
                    Thread.Sleep(800);
                }

                dicMesSN.Clear();
            }
            catch(Exception ex)
            {
                SetNotifyMessage("SendKeys"+ex.Message);
            }

            //Thread.SetApartmentState(ApartmentState.STA);
            //Thread dd = new Thread(Show9PCalibForm);
            //dd.SetApartmentState()
        }

        //private void button5_Click_4(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string sss = "";

        //        string re = "";
        //        string SN = "";
                 
            
        //        //try
        //        //{
        //        //    send_barcode(1) = DataGridView1.Rows.Item(SC_count - 1).Cells.Item(2).Value;
        //        //    SN = System.Convert.ToString(send_barcode(1));
        //        //    hqmes.writelog("send_barcode(1):" + send_barcode(1));
        //        //    outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " =send_barcode(1):" + send_barcode(1), Color.Black);
        //        //    outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = send_barcode(1):" + send_barcode(1), Color.Black);

        //                    //    hqmes.writelog("ActionName:" + ActionName_link);
        //                    //    outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = ActionName:" + ActionName_link, Color.Black);
        //                    //    outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = ActionName:" + ActionName_link, Color.Black);

        //                    //    hqmes.writelog("toolName:" + toolName);
        //                    //    outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = toolName:" + toolName, Color.Black);
        //                    //    outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = toolName:" + toolName, Color.Black);

        //                    //}
        //                    //catch (Exception ex)
        //                    //{
        //                    //    outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = hq上传autoLink-" + ex.Message, Color.Black);
        //                    //    outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = hq上传autoLink-" + ex.Message, Color.Black);

        //                    //    writelog("hq上传autoLink-" + ex.Message);
        //                    //    return;
        //                    //}

        //                    //int keypartlistnum_hd = 0;
        //                    //if (nud_hd1.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd2.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd3.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd4.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd5.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd6.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd7.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd8.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd9.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}
        //                    //if (nud_hd10.Value > 0)
        //                    //{
        //                    //    keypartlistnum_hd++;
        //                    //}

        //                    List < string> a_hd = new List<string>();

        //        bool found_mes = false;
        //        //for (int i = 1; i <= keypartlistnum_hd; i++)
        //        //{
        //        //    try
        //        //    {
        //        //        send_barcode(i) = DataGridView1.Rows.Item(hd_count(i) - 1).Cells.Item(2).Value;
        //        //        outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 核对-" + System.Convert.ToString(i) + "-" + send_barcode(i), Color.Black);
        //        //        outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 核对-" + System.Convert.ToString(i) + "-" + send_barcode(i), Color.Black);


        //        //        writelog("核对-" + System.Convert.ToString(i) + "-" + send_barcode(i));
        //        //        a_hd.Add(send_barcode(i));

        //        //    }
        //        //    catch (Exception ex)
        //        //    {

        //        //        writelog("核对-" + System.Convert.ToString(i) + "-" + ex.Message);
        //        //        outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 核对-" + System.Convert.ToString(i) + "-" + ex.Message, Color.Black);
        //        //        outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 核对-" + System.Convert.ToString(i) + "-" + ex.Message, Color.Black);

        //        //    }
        //        //}


        //        ////autoLink工位
        //        //writelog("开始autoLink工位----");
        //        //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 开始autoLink工位-", Color.Black);
        //        //outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 开始autoLink工位-", Color.Black);

        //        //for (int i = 1; i <= 15; i++)
        //        //{
        //        //    send_barcode(i) = "";
        //        //}

        //        //count = 0;
        //        //int keypartlistnum = 0;
        //        //if (nud_bd1.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd2.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd3.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd4.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd5.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd6.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd7.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd8.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd9.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}
        //        //if (nud_bd10.Value > 0)
        //        //{
        //        //    keypartlistnum++;
        //        //}

        //        List<string> a = new List<string>();

        //        //for (int i = 1; i <= keypartlistnum; i++)
        //        //{
        //        //    try
        //        //    {
        //        //        send_barcode(i) = DataGridView1.Rows.Item(bd_count(i) - 1).Cells.Item(2).Value;
        //        //        outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink-" + System.Convert.ToString(i) + "-" + send_barcode(i), Color.Black);
        //        //        outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink-" + System.Convert.ToString(i) + "-" + send_barcode(i), Color.Black);

        //        //        writelog("autoLink-" + System.Convert.ToString(i) + "-" + send_barcode(i));
        //        //        a.Add(send_barcode(i));

        //        //        DataGridView2.Rows.Insert(i - 1);
        //        //        DataGridView2.Rows.Item(i - 1).Cells.Item(0).Value = "材料类型" + System.Convert.ToString(i);
        //        //        DataGridView2.Rows.Item(i - 1).Cells.Item(1).Value = bangding_cailiao(i);
        //        //        DataGridView2.Rows.Item(i - 1).Cells.Item(2).Value = send_barcode(i);

        //        //    }
        //        //    catch (Exception ex)
        //        //    {

        //        //        writelog("autoLink-" + System.Convert.ToString(i) + "-" + ex.Message);
        //        //        outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink-" + System.Convert.ToString(i) + "-" + ex.Message, Color.Black);
        //        //        outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink-" + System.Convert.ToString(i) + "-" + ex.Message, Color.Black);

        //        //    }

        //        //}
        //        re = "";
        //        sss = "";
        //        //string ActionName_link = IniStatus.ActionName_link;
        //        //string toolName = "123";
        //        //a_hd.Add(dicMesSN[1]);
        //        SN = dicMesSN[1];
        //        a.Add(dicMesSN[1]);


        //        try
        //        {
        //            re = System.Convert.ToString(hqmes.guozhan_AutoLink(SN, IniStatus.ActionName_link, IniStatus.toolName, a));

        //        }
        //        catch (Exception ex)
        //        {

        //            //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink- re = hqmes.guozhan_AutoLink(SN, ActionName_link, toolName, a, a_hd)" + ex.Message, Color.Black);
        //            //outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = autoLink- re = hqmes.guozhan_AutoLink(SN, ActionName_link, toolName, a, a_hd)" + ex.Message, Color.Black);
        //            hqmes.writelog("autoLink- re = hqmes.guozhan_AutoLink(SN, ActionName_link, toolName, a, a_hd)" + ex.Message);

        //        }
        //        try
        //        {
                    

        //            if (re.Contains("CompList"))
        //            {
        //                int Category_num = 0;
        //                //DataGridView2.Rows.Clear();
        //                string sk = Search_rightString(re, "CompList", "");
        //                //sk = Strings.Right(sk, sk.Length - 8);
        //                sk = sk.Substring(sk.Length - 9, 8);
        //                if (sk.Contains("CompList"))
        //                {
        //                    hqmes.writelog(sk);
        //                    sk = Search_rightString(sk, "CompList", "");
        //                }

        //                hqmes.writelog(sk);
        //                //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = " + sk, Color.Black);

        //                bool fff = false;
        //                while (fff == false)
        //                {

        //                    if (sk.Contains("Category"))
        //                    {

        //                        sk = Search_rightString(System.Convert.ToString(sk), "Category", "");

        //                        string Category_ = SearchMidString(sk, "Category", ",");
        //                        Category_ = Category_.Replace(":", "");
        //                        Category_ = Category_.Replace(System.Convert.ToString('\u0022'), "");
        //                        Category_ = Category_.Replace(" ", "");
        //                        //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = Category材料类型" + (Category_num + 1).ToString() + "：" + Category_, Color.Black);
        //                        //outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = Category材料类型" + (Category_num + 1).ToString() + "：" + Category_, Color.Black);
        //                        hqmes.writelog("Category材料类型" + (Category_num + 1).ToString() + ("：" + Category_));
        //                        bangding_cailiao[Category_num + 1] = Category_;

        //                        Category_num++;
        //                        sk = sk.Substring(System.Convert.ToInt32("Category".Length), sk.Length - "Category".Length);

        //                    }
        //                    else
        //                    {

        //                        fff = true;
        //                    }
        //                }
        //                //MessageBox.Show("捡料数量：" + Category_num)
        //                int num = 0;
        //                List<string> cai = new List<string>();
        //                //cai.Add(bangding_cailiao(1))
        //                for (int i = 1; i <= Category_num; i++)
        //                {
        //                    bool found = false;
        //                    for (int j = 0; j <= cai.Count - 1; j++)
        //                    {
        //                        if (cai[j] == bangding_cailiao[i])
        //                        {
        //                            found = true;
        //                        }
        //                    }
        //                    if (found == false)
        //                    {
        //                        cai.Add(bangding_cailiao[i]);
        //                    }

        //                }

        //                int num_bangding = cai.Count;
        //                //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 捡料数量：" + System.Convert.ToString(Category_num), Color.Black);
        //                //outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = 捡料数量：" + System.Convert.ToString(Category_num), Color.Black);
        //                hqmes.writelog("捡料数量：" + num_bangding.ToString());
        //                for (int i = 1; i <= num_bangding; i++)
        //                {
        //                    bangding_cailiao[i] = cai[i - 1];
        //                    //DataGridView2.Rows.Insert(i - 1);
        //                    //DataGridView2.Rows.Item(i - 1).Cells.Item(0).Value = "材料类型" + System.Convert.ToString(i);
        //                    //DataGridView2.Rows.Item(i - 1).Cells.Item(1).Value = bangding_cailiao(i);

        //                    WritePrivateProfileString("bangding", "Category_num", num_bangding.ToString(), Application.StartupPath + "\\JobFiles\\" + "123" + ".ini");
        //                    WritePrivateProfileString("bangding", "Category" + System.Convert.ToString(i), bangding_cailiao[i], Application.StartupPath + "\\JobFiles\\" + "123" + ".ini");

        //                }
        //            }
        //        }
        //        catch (Exception)
        //        {

        //        }
        //        //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = re = " + re, Color.Black);
        //        //outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = re = " + re, Color.Black);


        //        if (re.Contains("过站成功"))
        //        {

        //            //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = PASS = " + re, Color.Green);
        //            //outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = PASS = " + re, Color.Green);
        //            SetNotifyMessage("过站成功 ");


        //        }
        //        else
        //        {

        //            //found_ng1 = true;

        //            //outmsg(RichTextBox2, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + re, Color.Red);
        //            //outmsg(RichTextBox1, Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + " = FAIL = " + re, Color.Red);
        //            SetNotifyMessage("过站失败 ");

        //        }


        //    }
        //    catch (Exception)
        //    {

        //    }
        //}

        public static string Search_rightString(string s, string s1, string s2)
        {
            try
            {
                //获取搜索到的数目
                int n1 = 0;
                int n2 = 0;
                n1 = s.IndexOf(s1, 0);
                //开始位置
                n2 = s.Length;
                //结束位置
                return s.Substring(n1, n2 - n1);
                //取搜索的条数，用结束的位置-开始的位置,并返回
            }
            catch (Exception)
            {
                return "";
            }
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
        public static string Search_leftString(string s, string s1, string s2)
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

        private void button2_Click_3(object sender, EventArgs e)
        {
            if (CameraManger.CameraDic.Count > 0)
            {
                for (int i = 0; i < CameraManger.CameraDic.Count; i++)
                {
                    bCCDIsUsed[i] = false;
                    if (0 == i)
                    {
                        //g_bFinalIsOk = g_bIsOk[i] = true;
                        //bShowResult = false;
                        //foreach (var item in ToolsFactory.ToolsDic[i + 1])
                        //{
                        //    item.IsRuned = false;
                        //}
                    }


                    //g_bFinalIsOk = g_bIsOk[i] = true;
                    bShowResult = false;
                    foreach (var item in ToolsFactory.ToolsDic[i + 1])
                    {
                        item.IsRuned = false;
                    }


                    //List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(cameraSelect.CameraIndex);

                    //int idx = comboBox_CamShotPos.SelectedIndex;

                    //cameraSelect.ShuterCur = listCameraPram[idx].Shutter;
                    //cameraSelect.GainCur = listCameraPram[idx].Gain;




                    //CameraPram cameraPram = ToolsFactory.GetCameraPram(i);

                    //g_bIsOk[i] = true;
                    //bCCDIsUsed[i] = true;


                    //CameraManger.CameraDic[i + 1].ShuterCur = cameraPram.Shutter;
                    //CameraManger.CameraDic[i + 1].GainCur = cameraPram.Gain;

                    //CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + i);



                    //foreach (var item in ToolsFactory.ToolsDic[i + 1])
                    {
                        //if (item.ShotNo == i + 1)
                        {
                            g_bIsOk[i] = true;
                            bCCDIsUsed[i] = true;
                            List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                            CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[0].Shutter;
                            CameraManger.CameraDic[i + 1].GainCur = listCameraPram[0].Gain;
                            CameraManger.CameraDic[i + 1].ImageAngle = listCameraPram[0].ImageAngle;

                            //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                            CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + i);
                            ////break;
                        }



                        //if (item.ShotNo == cmd)
                        //{
                        //    g_bIsOk[i] = true;
                        //    bCCDIsUsed[i] = true;
                        //    List<CameraPram> listCameraPram = ToolsFactory.GetCameraPramsList(i + 1);

                        //    CameraManger.CameraDic[i + 1].ShuterCur = listCameraPram[(int)(cmd - 1)].Shutter;
                        //    CameraManger.CameraDic[i + 1].GainCur = listCameraPram[(int)(cmd - 1)].Gain;

                        //    //SetNotifyMessage("cmd:" +cmd.ToString() + "Shutter:"+ CameraManger.CameraDic[i + 1].ShuterCur.ToString());
                        //    CameraManger.CameraDic[i + 1].OneShot(Command.拍照位置1 + cmd - 1);
                        //    break;
                        //}
                    }
                    //Thread.Sleep(1000);
                }
            }
            else SetNotifyMessage("无可用的相机", true);
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {


        }

        private void textBox1_MouseClick(object sender, MouseEventArgs e)
        {
            SendKeys.SendWait("023232378");
            Thread.Sleep(20);
            SendKeys.SendWait("\r");
            Thread.Sleep(20);

            SendKeys.SendWait("023232356");
            Thread.Sleep(20);
            SendKeys.SendWait("\r");

        }

        private void pointresult(int index,string theprt)
        {
            try
            {
                string[] theppp = theprt.Split(',');
                for (int i = 0; i < theppp.Length - 1; i++)
                {
                    if (index == 1)
                    {
                        thepoints1[i] += int.Parse(theppp[i + 1]);
                        //this.dataGridView1.Rows[i].Cells[1].Value = thepoints1[i].ToString();

                    }
                    else
                    {
                        thepoints2[i] += int.Parse(theppp[i + 1]);
                        //this.dataGridView1.Rows[i].Cells[2].Value = thepoints2[i].ToString();

                    }
                }
            }
            catch(Exception ex)
            {
                Util.writelogsss("点位统计异常：" + ex.Message);
                SetNotifyMessage(string.Format("点位统计异常"));
            }



        }
        private void button5_Click(object sender, EventArgs e)
        {
            button5.Enabled = false;
            frmLogin Frame_Login = new frmLogin();
            bool isLogin = false;
            if (Frame_Login.ShowDialog() != DialogResult.OK)
            {
                StatusManger.Instance.IsLogin = isLogin = false;
                //_pMainFrame.Frame_Show.FrameAuto.LoginSetting(false);
                //btnSetting.Enabled = false;
                //return;
            }
            else
            {
                StatusManger.Instance.IsLogin = isLogin = true;
                //timerLogin.Interval = 90000 * IniStatus.Instance.LogionDelay;
                //timerLogin.Enabled = true;
            }

            LoginSetting(isLogin);

            if(button5.Enabled == true)
            {
                if (button5.Text == "离线模式")
                {
                    MesEnable = true;
                    button5.Text = "在线模式";
                    button5.BackColor = Color.Green;
                    button5.Enabled = false;
                }
                else
                {
                    MesEnable = false;
                    button5.Text = "离线模式";
                    button5.BackColor = Color.Gold;
                    button5.Enabled = false;

                }
            }
            Thread.Sleep(200);
            LoginSetting(false);

        }

        private void btn_chaxun_Click(object sender, EventArgs e)
        {
            try
            {
                string bar = "";

                Util.writelogsss("查询工单 = ");
                //ListBox1.Items.Add("查询工单----");
                bar = IniStatus.codevalue;
                try
                {
                    string str1 = "{" + "\u0022" + "user" + "\u0022" + ":" + "\u0022" + IniStatus.szUser + "\u0022" + "," + "\u0022" + "password" + "\u0022" + ":" + "\u0022" + IniStatus.szPassword + "\u0022" + ","
                        + "\u0022" + "method" + "\u0022" + ":" + "\u0022" + "MES_BA_WI6025" + "\u0022" + "," + "\u0022" + "servername" + "\u0022" + ":" + "\u0022" + IniStatus.szDatabase + "\u0022" + ","
                        + "\u0022" + "methodparameter" + "\u0022" + ":" + "\u0022" + "{\\" + "\u0022" + "type\\" + "\u0022" + ":\\" + "\u0022" + IniStatus.szPcbSN + "\\" + "\u0022" + ",\\" + "\u0022" + "value\\" + "\u0022"
                        + ":\\" + "\u0022" + bar + "\\" + "\u0022" + "}" + "\u0022" + "}";
                    Util.writelogsss("str1 = " + str1);
                    //ListBox1.Items.Add("str1 = " + str1);

                    string str11 = AES256_Encrypt(str1, "a7x3qsz12edc45tgfrbi67yhnmju89i9");
                    Util.writelogsss("str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);
                    //ListBox1.Items.Add("str11 = AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)----" + str11);

                    string str2 = WebReferences.WMI01(str11);
                    Util.writelogsss("str2 = WebReferences.WMI01(str11)----" + str2);
                    //ListBox1.Items.Add("str2 = WebReferences.WMI01(str11)----" + str2);
                    ComboBox1.Items.Clear();
                    try
                    {
                        string sss = "";
                        sss = str2;
                        //sss = Strings.Left(sss, 1000)
                        sss = Strings.Right(sss, sss.Length - 49);
                        string list = "";
                        string[] gd = new string[1000001];
                        var k = 0;
                        var i = 0;
                        int mm = 0;
                        while (true)
                        {
                            if (sss.IndexOf("baj_c02") + 1 > 0)
                            {
                                list = sss.Substring(System.Convert.ToInt32(sss.IndexOf("baj_c02") + 10), 20);
                                //list = list.Substring(0, InStrRev(list, ",") - 2)


                                Util.writelogsss("list----" + list);

                                try
                                {
                                    list = list.Replace('\u0022', '\0');
                                    list = list.Replace(" ", "");
                                    list = list.Replace("}", "");
                                    list = list.Replace(",", "");
                                    list = list.Replace("\n", "");

                                    list = list.Replace("\r", "");
                                    list = list.Replace(" ", "");
                                    string pattern = "[A-Za-z0-9]";
                                    MatchCollection listss = Regex.Matches(list, pattern);
                                    string theee = "";
                                    foreach (var v in listss)
                                    {
                                        theee += v.ToString();
                                    }
                                    Util.writelogsss("list----" + theee);
                                    list = theee;
                                    k++;
                                    //If k = 1 Then
                                    //    gd(k) = list
                                    //    'j += 1
                                    //End If
                                    var dy = false;
                                    for (i = 1; i <= k; i++)
                                    {
                                        if (gd[i] == list)
                                        {

                                            dy = true;

                                        }
                                    }
                                    if (dy == false)
                                    {
                                        mm++;
                                        gd[mm] = list;
                                        ComboBox1.Items.Add(gd[mm].Trim());
                                        Util.writelogsss("ComboBox1.Items.Add----" + gd[mm].Trim());
                                        Thread.Sleep(20);
                                    }
                                    //ComboBox1.Items.Add(gd(i))
                                }
                                catch (Exception)
                                {

                                }
                                try
                                {
                                    if (sss.Length > 34)
                                    {
                                        sss = Strings.Right(sss, sss.Length - 35);
                                    }
                                    else
                                    {
                                        //goto endOfDoLoop;
                                    }

                                }
                                catch (Exception)
                                {

                                }

                                var j = 0;

                            }
                            else
                            {
                                break;
                            }
                        }



                        //endOfDoLoop:
                        //    for (i = 0; i <= mm; i++)
                        //    {
                        //        try
                        //        {
                        //            if (gd[i] == null)
                        //            {
                        //            }
                        //            else
                        //            {
                        //                //Util.writelogsss("list----" + list);

                        //                ComboBox1.Items.Add(gd[i]);
                        //                Util.writelogsss("endOfDoLoop----" + gd[i]);

                        //            }
                        //        }
                        //        catch (Exception)
                        //        {

                        //        }

                        //    }
                        //writelog("查询完成")
                        //ListBox1.Items.Add("查询完成")
                    }
                    catch (Exception)
                    {

                    }
                }
                catch (Exception ex)
                {

                    Util.writelogsss("查询异常----" + ex.Message);
                    //ListBox1.Items.Add("查询异常----" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                Util.writelogsss("查询异常----" + ex.Message);
                //ListBox1.Items.Add("查询异常----" + ex.Message);
            }
        }

        private void button2_Click_4(object sender, EventArgs e)
        {

            if (IniStatus.theMES == "GUANGHONG")
            {
                if (GongdanNow.Text.Trim().Length > 2)
                {
                    //IniStatus.szFpWOName = ComboBox1.Text.Trim();
                    IniStatus.WorkOrder = GongdanNow.Text.Trim();
                    //theGHmesModel(IniStatus.WorkOrder);

                    //bangdingMes();

                }

            }



            if(IniStatus.theMES=="WENTAI")
            {
                //IniStatus.szFpWOName = ComboBox1.Text.Trim();
                if (ComboBox1.Text.Trim().Length > 6)
                {
                    IniStatus.szFpWOName = ComboBox1.Text.Trim();
                    GongdanNow.Text = ComboBox1.Text.Trim();
                    bangdingMes();

                }
            }
            //lbl_gd.ForeColor = Color.Black;
            //lbl_gd.Text = "*********";
            //if (GongdanNow.Text.Length > 6)
            //{
            //    IniStatus.szFpWOName = ComboBox1.Text.Trim();

            //    bangdingMes();

            //}
        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl2.SelectedTab.Text == "点位统计")
            {
                //for (int i = 0; i < 30; i++)
                //{

                //    this.dataGridView1.Rows[i].Cells[1].Value = thepoints1[i].ToString();
                //    this.dataGridView1.Rows[i].Cells[2].Value = thepoints2[i].ToString();
                //}
                string filePath = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                showtheerror(filePath);


            }
        }


        private void theshowwww()
        {
            int[] num = { 9, 1, 1, 3, 3, 3, 5, 5, 5, 5 };
            //实例化一个集合对象
            List<int> list = new List<int>();
            //实例化一个字典
            Dictionary<int, int> dic = new Dictionary<int, int>();
            //集合存数
            foreach (var item in num)
            {
                list.Add(item);//添加到集合中
            }
            //验证打印是否存进了list集合（如不需要可删除此步骤）
            for (int i = 0; i < list.Count; i++)
            {
                /* WriteLine和Write的区别就是：一个换行一个不换行，例如为Console.Write()，结果是一行  9113... 
                 * 若为Console.WriteLine()则结果为多行，每行分别为9、1、1、3、...
                 */
                if (i + 1 == list.Count)      //如果是最后一次循环，则打印后换行
                {
                    Console.WriteLine(list[i]);
                }
                else                         //否则，在上次结果后继续打印，不换行  
                {
                    Console.Write(list[i]);
                }
            }
            //如果需要单独验证上方打印内容请解除下行注释，如不需要则忽略。Console.ReadKey()这里起到暂停控制台应用程序的作用
            //Console.ReadKey();
            #region 此处转自https://blog.csdn.net/u010452388/article/details/78472636转载请标明出处
            //这里用到了上方定义的字典类型，间接的去重，文章最后有直接去重方法，所以按出现次数排序 从多到少应为 5319
            for (int i = 0; i < list.Count; i++) //循环存数的list集合
            {
                if (dic.ContainsKey(list[i]))   //如果已经包含指定的字符
                {
                    dic[list[i]]++;             //将对应的dic键的value值+1
                }
                else                            //如果未包含指定的字符
                {
                    dic.Add(list[i], 1);        //将此字符添加到dic的键中，并初始化dic的value值为1
                }
            }
            //循环打印验证字典类型是否进行了数据填充（如不需要可删除此步骤）
            foreach (KeyValuePair<int, int> item in dic)
            {
                //占位符：{0},{1} 则逗号后边第一个值item.Key为{0}的值，以此类推。
                Console.WriteLine("元素{0}，出现了{1}次", item.Key, item.Value);
            }
            #endregion
            //下一行作用第36行已作说明
            //Console.ReadKey();
            #region 关于上方foreach遍历的疑问 转自https://blog.csdn.net/nodeman/article/details/80810376
            /* KeyValuePair 和 Dictionary 的关系
            ①、KeyValuePair
            a、KeyValuePair 是一个结构体（struct）；
            b、KeyValuePair 只包含一个Key、Value的键值对。
            ②、Dictionary
            a、Dictionary 可以简单的看作是KeyValuePair 的集合；
            b、Dictionary 可以包含多个Key、Value的键值对。
             */
            #endregion
            //此处排序，OrderByDescending(降序)需要添加using System.Linq;引用，OrderBy为升序
            //所使用的方法为lamda表达式排序方法，涉及的太多这里不作赘述，=>符号读作"goes to"，左边是参数右边是语句块
            //具体分析下行代码：新建一个list集合用来存保存的排序完的数据，这个集合的类型为KeyValuePair<int, int>型
            //后一段解析：需要排序的数据.降序函数（总的数据的代号item随便起的名字=>对item的Value进行操作）.得到的数据转化为list类型
            List<KeyValuePair<int, int>> daobidao = dic.OrderByDescending(item => item.Value).ToList();
            //①：循环打印查看是否如预期进行了排序（如不需要可删除此步骤）
            for (int i = 0; i < daobidao.Count; i++)
            {
                Console.WriteLine(daobidao[i]);
            }
            //下一行作用第36行已作说明
            //Console.ReadKey();
            //最后可把排完序的键或者值取出来另用，此处把字典集合里的键，存到最初设置的list集合中。
            //先清除原有集合中的元素，这是规矩
            list.Clear();
            foreach (KeyValuePair<int, int> QQ1425605086 in daobidao)
            {
                //相互交流
                list.Add(QQ1425605086.Key);
                //若取value值，也就是它的出现次数的话
                //list.Add(QQ1425605086.Value);   二者只能选一个存，如果都想存，请再实例化一个list对象分别存储
            }
            //下一行作用第36行已作说明
            //Console.ReadKey();
            //②：循环打印查看是否如预期进行了存数（如不需要可删除此步骤）
            foreach (var item in list)
            {
                Console.Write(item);
            }
            //结束，下边这行代码要保留，要不运行就会哗哗哗的没了，一闪而过
            Console.ReadKey();
        }

        private void showtheerror(string paths)
        {
            try
            {
                System.Text.Encoding encoding = Encoding.Default;//GetType(filePath); //
                                                                 // DataTable dt = new DataTable();
                //string filePath = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                System.IO.FileStream fs = new System.IO.FileStream(paths, System.IO.FileMode.Open,
                    System.IO.FileAccess.Read);

                System.IO.StreamReader sr = new System.IO.StreamReader(fs, encoding);
                this.dataGridView1.Rows.Clear();
                //记录每次读取的一行记录
                string strLine = "";
                //记录每行记录中的各字段内容
                string[] aryLine = null;
                string[] tableHead = null;
                //标示列数
                int columnCount = 0;
                //标示是否是读取的第一行
                bool IsFirst = true;
                List<string> listS = new List<string>();
                //逐行读取CSV中的数据
                while ((strLine = sr.ReadLine()) != null)
                {

                    aryLine = strLine.Split(',');
                    if (aryLine.Length > 4)
                    {
                        long thetime = long.Parse(aryLine[0].Replace("_", ""));
                        if(thetime>IniStatus.cleartime)
                        {
                            listS.Add(aryLine[3]);
                        }
                    }
                    //DataRow dr = dt.NewRow();
                    //for (int j = 0; j < columnCount; j++)
                    //{
                    //    string m = aryLine[j].Replace("\"", "");
                    //    dr[j] = m;
                    //}
                    //dt.Rows.Add(dr);

                }


                var strings = listS.ToArray();


                //var strings = new string[] { "a", "a", "b", "b", "b", "c" };
                var mostPopular = strings
                    .GroupBy(s => s) //removed unnecessary count
                    .OrderByDescending(g => g.Count());
                //mostPopular.ToList().ForEach(g => Console.WriteLine("{0}: {1}", g.Key, g.Count()));
                //mostPopular.ToList().ForEach(g => SetNotifyMessage("mostPopular.ToList().ToString()" + g.Key + g.Count().ToString()));

                
                List<IGrouping<string, string>> daobidaoss = mostPopular.ToList();
                int thenum = 1;
                //for (int i = 0; i < 30; i++)
                //{
                //    int index = this.dataGridView1.Rows.Add();
                //    this.dataGridView1.Rows[index].Cells[0].Value = index + 1;
                //    this.dataGridView1.Rows[index].Cells[1].Value = thepp1[i + 1];
                //    this.dataGridView1.Rows[index].Cells[2].Value = thepp2[i + 1];
                //    thepoints1[i] = int.Parse(thepp1[i + 1]);
                //    thepoints2[i] = int.Parse(thepp2[i + 1]);

                //}


                foreach (IGrouping<string, string> TKK in daobidaoss)
                {

                    SetNotifyMessage("TKK.Key:" + TKK.Key);
                    //SetNotifyMessage("TKK.Count:" + TKK.Count().ToString());


                    if (thenum < 11)
                    {
                        int index = this.dataGridView1.Rows.Add();
                        this.dataGridView1.Rows[thenum - 1].Cells[0].Value = thenum;

                        this.dataGridView1.Rows[thenum - 1].Cells[1].Value = TKK.Key;
                        this.dataGridView1.Rows[thenum - 1].Cells[2].Value = TKK.Count().ToString();
                    }

                    thenum++;
                    if (thenum >= 10)
                    {
                        //throw Exception.ReferenceEquals(1,1);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                SetNotifyMessage("点位统计:" + ex.Message);
                SetNotifyMessage("点位统计:" + ex.Message);

            }
        }
        private void chkUseCon3D_CheckedChanged(object sender, EventArgs e)
        {
            //dianjian = chkUseCon3D.Checked;
            //Util.writelogsss("点检：----" + dianjian.ToString());
            bangding = chkUseCon3D.Checked;
            Util.writelogsss("绑定：----" + bangding.ToString());


        }
        
        private void Run3DImage(ImageEventArgs  e)
        {
            try
            {
                lock (lockobj1)
                {
                    if (e.CameraImage != null && e.CameraImage.IsInitialized())
                    {

                        Util.Notify("3D图像开始处理");
                        Util.writelogsss("3D图像算法开始处理");

                        HTuple start = null, end = null;

                        HOperatorSet.CountSeconds(out start);

                        HTuple toolStart = new HTuple(), toolEnd = new HTuple();

                        listRunToolItem.Clear();
                        int idxx = e.Command - Command.拍照位置1 + 1;
                        //int idxx = e.CameraIndex;
                        Util.writelogsss("3D图像算法开始处理："+ idxx.ToString());

                        g_bIsOk[idxx - 1] = true;
                        StatusManger statusManger = StatusManger.Instance;
                        statusManger.RuningStatus = RuningStatus.图像检测中;
                        runningResultArray[e.Command - Command.拍照位置1] = false;

                        DateTime dt = DateTime.Now;
                        string timeNow = dt.ToString("HH_mm_ss_fff");
                        string dayNow = dt.ToString("yyyy_MM_dd");
                        string project = Path.GetFileNameWithoutExtension
                            (UserSetting.Instance.ProjectPath);
                        //int nidx  = 0;
                        Util.Notify("3D算法开始获取"+ idxx.ToString());

                        string theheightvalue = "";
                        string theheightok = "";
                        string thenamevalue = "";
                        string the3DALLvalue = "";
                        string themaxvalue = "";
                        string theminvalue = "";
                        string thestadvalue = "";


                        plcFrm.hReceiveDataEvent.Set();
                        Util.writelogsss("plcFrm.hReceiveDataEvent.Set");


                        HOperatorSet.CountSeconds(out toolStart);
                        {
                            BindingList<ToolBase> toobase = ToolsFactory.ToolsDic[e.Command - Command.拍照位置1 + 1];
                            Util.Notify("3D算法获取");
                            Util.writelogsss("3D算法获取" + idxx.ToString());
                            //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, "E:/Image_2029-" + idxx.ToString() + ".tif");

                            foreach (var item in ToolsFactory.ToolsDic[e.Command - Command.拍照位置1 + 1])
                            {
                                try
                                {
                                    if (item is IToolRun && item.Enable)
                                    {
                                        if ((btnTestContinus.Text == "连续测试中"))
                                        {
                                            item.Run(e.CameraImage);
                                        }
                                        else
                                        {
                                            //bSaveImage = false;
                                            //if (item.ShotNo == 1)
                                            //if (item.ShotNo == imageData.Command - Command.拍照位置1 + 1)

                                            {
                                                item.Run(e.CameraImage);
                                                g_bIsOk[idxx - 1] &= item.IsOk;
                                                item.IsRuned = true;
                                            }

                                            //else item.IsRuned = false;
                                        }
                                    }
                                    if (item.Note == "3D转换2D")
                                    {
                                        e.CameraImage = item.the3DImage;
                                        Util.writelogsss("3D转换2D已运行");

                                        //HOperatorSet.WriteImage(item.the3DImage, "tiff", 0, "E:/Image_2029-"+ idxx.ToString()+".tif");

                                    }

                                    if (item.Note == "螺丝浮高检测" || item.Note == "段差检测" || item.Note == "平面度检测")
                                    {
                                        //theFirstre += item.Result;
                                        theheightvalue += item.Result;
                                        theheightok += item.Target;
                                        the3DALLvalue += item.Result;

                                    }
                                    else
                                    {
                                        the3DALLvalue += item.Target;

                                        //theheightvalue += item.Target;
                                    }
                                    //the3DALLvalue += item.Target;
                                    thenamevalue += item.AllName;
                                    themaxvalue += item.MaxLimit;
                                    theminvalue += item.MinLimit;
                                    thestadvalue += item.Standar;
                                    if (!item.IsOk)
                                    {
                                        if(item.Names!="")
                                        {
                                            string[] therrrr = item.Target.Split(',');
                                            string[] thenames = item.Names.Split(',');
                                            string[] therests = item.Result.Split(',');
                                            string[] thestd = item.Standar.Split(',');

                                            if (therrrr.Length>1)
                                            {
                                                for(int rr=1;rr< therrrr.Length;rr++)
                                                {
                                                    if(therrrr[rr]=="1")
                                                    {
                                                        listNGmsg3D.Add(item.Name + "," + thenames[rr] + "," + "检测值：" + therests[rr] + "--标准值：" + thestd[rr]);
                                                        //Util.writelogsss(item.Name + "," + thenames[rr] + "," + "检测值：" + therests[rr] + "--标准值：" + thestd[rr]);

                                                        //SetNotifyMessageNG("fhsdjkhjfjjh" + "," + item.Name + "," + thenames[rr] + "," + "检测值：" + therests[rr] + "--标准值：" + thestd[rr]);

                                                    }
                                                }
                                            }

                                        }
                                    }

                                }
                                catch (Exception ex)
                                {
                                    Util.writelogsss(ex.Message);

                                    //cardItem.OnSetPos(imageData.CameraIndex, new tagPos2(0.0, 0.0, 0.0, 0.0));//是否?要加锁

                                    g_bIsOk[idxx - 1] = g_bFinal3DIsOk = false;
                                    Util.writelogsss(item.Name + "运行异常" /*+ ex.Message*/);
                                }
                                if (item.IsRuned && (item.ShotNo == 1))
                                    //if(item.IsRuned && (item.ShotNo == imageData.Command - Command.拍照位置1 + 1))

                                    SetNotifyMessage(string.Format("{0}用时:{1:f2}ms,结果:{2}/{3}", item.Name, item.ExecutionTime, item.IsOk ? "OK" : "NG", item.Result), !item.IsOk);
                            }
                        }
                        HOperatorSet.CountSeconds(out toolEnd);

                        //await Task.Run(() =>
                        //{
                        //SetNotifyMessage("开始显示ng列表");

                        //if (listNGmsg3D.Count > 0)
                        //{
                        //    SetNotifyMessage("开始显示ng列表2");

                        //    for (int i = 0; i < listNGmsg3D.Count; i++)
                        //    {
                        //        SetNotifyMessage("开始显示ng列表3");

                        //        string ngmsg = "dfhjsjdkjffjhdk" + "," + listNGmsg3D[i];
                        //        SetNotifyMessageNG(ngmsg);
                        //        string strCSVPathNG = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

                        //        SaveCSVNG(strCSVPathNG, ngmsg, "");

                        //    }
                        //}

                            //});
                            //FLG:

                        Util.writelogsss("3D算法结束1");

                        watch.Stop();
                        HImage theimage = e.CameraImage;
                        Util.writelogsss(theheightvalue + theheightok);

                        if (idxx == 3)
                        {
                            theFirstname = thenamevalue;
                            theFirstre = the3DALLvalue;
                            theFirstvalue = theheightvalue + theheightok;
                            theFirstmax = themaxvalue;
                            theFirstmin = theminvalue;
                            theFirststad = thestadvalue;
                            //pointresult(1, theheightok);
                        }
                        else if (idxx == 4)
                        {
                            theTwoname = thenamevalue;
                            theTwore = the3DALLvalue;
                            theTwovalue = theheightvalue + theheightok;
                            theTwomax = themaxvalue;
                            theTwomin = theminvalue;
                            theTwostad = thestadvalue;

                            //pointresult(2, theheightok);

                        }
                        //else if (idxx == 8)
                        //{
                        //    theThirdname = thenamevalue;
                        //    theThirdre = the3DALLvalue;
                        //    theThirdvalue = theheightvalue + theheightok;
                        //    theThirdmax = themaxvalue;
                        //    theThirdmin = theminvalue;
                        //    theThirdstad = thestadvalue;

                        //    //pointresult(2, theheightok);

                        //}





                        TimeSpan tm = watch.Elapsed;
                        //SetNotifyMessage("用时" + tm.TotalMilliseconds.ToString());
                        watch.Reset();
                        double toolTime = (toolEnd - toolStart) * 1000.0;
                        //SetNotifyMessage(string.Format("相机{0}图像处理完成用时{1:f2}ms", imageData.CameraIndex, toolTime));
                        //结果判断及显示
                        //ShowResult(the3DImageEvent, toolTime);
                        Util.writelogsss("3D算法结束2");


                        Show3DResult(e, toolTime);
                        Util.writelogsss("3D算法结束3");

                        showFinalsResult(e);
                        //if (6 == idxx)
                        //{
                        //    bCCDIsRuned[5] = true;
                        //}
                        //if (7 == idxx)
                        //{
                        //    bCCDIsRuned[6] = true;
                        //}
                        //if (8 == idxx)
                        //{
                        //    bCCDIsRuned[7] = true;
                        //}

                        bCCDIsRuned[idxx-1] = true;



                        if (12 == idxx)
                        {
                            bCCDIsRuned[8] = true;
                            bCCDIsRuned[9] = true;
                            bCCDIsRuned[10] = true;

                        }

                        //if (IniStatus.Grab3DNum == 2)
                        //{
                        //    Util.writelogsss("IniStatus.Grab3DNum == 2");


                        //    if (7 == idxx)
                        //    {
                        //        //bCCDIsRuned[6] = true;
                        //        bCCDIsRuned[5] = true;
                        //        bCCDIsRuned[6] = true;
                        //    }


                        //}
                        //if ((2 == idxx)&& bCCDIsRuned[0])
                        {
                            DoSend3DResult2Inovance(idxx, g_bIsOk[idxx - 1], 0);
                        }

                        //cardItem.OnCCDFinish(imageData.CameraIndex);

                        if("OK"== IniStatus.Fuser)
                        {
                            DateTime dt1 = DateTime.Now;

                            string NGsubImagePath = "";
                            string NGImagePath = "";
                            if (g_bIsOk[idxx - 1]==true)
                            {
                                NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
"/OKImage" + "/相机" + idxx.ToString() + "/";

                                NGImagePath += NGsubImagePath + dt1.ToString("HH_mm_ss_fff") + ".tif";
                                //SaveImage(NGImagePath + timeNow + ".tiff", the3DImageEvent.CameraIndex, 0);
                                //HOperatorSet.WriteImage(the3DImageEvent.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
                                FileInfo fi = new FileInfo(NGImagePath);
                                if (!fi.Directory.Exists)
                                {
                                    fi.Directory.Create();
                                }
                                HImage theimage11;

                                theimage11 = CameraShowUnitDic[idxx].HWndUnit.HWndCtrl.getWndImage();
                                //theimage11.WriteImage("tiff", 0, NGImagePath);
                                Task.Run(() =>
                                {
                                    //string s = Path.GetDirectoryName(files);
                                    //Common.FileAct.FileManger.DeleteOverflowFile(Path.GetDirectoryName(files), ngImageCount);
                                    theimage11.WriteImage("tiff", 0, NGImagePath);


                                    theimage11.Dispose();
                                });


                            }
//                            else
//                            {
//                                NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
//"/NgImage" + "/相机" + idxx.ToString() + "/";
//                            }


                        }



                        Util.writelogsss("3D算法结束");


                        //如果结果异常就保存图像
                        //if (runningResultArray[imageData.CameraIndex - 1] == false)



                        //           if (false == g_bIsOk[idxx - 1])
                        //           //if(bSaveImage)
                        //           {
                        //               try
                        //               {
                        //                   string NGsubImagePath = "";

                        //                   string NGImagePath = "D:/生产图片/Image/" + dt1.ToString("yyyyMMdd") + "/" + project +
                        //"/NgImage" + "/相机" + idxx.ToString() + "/";

                        //                   NGImagePath += NGsubImagePath + timeNow + ".tif";
                        //                   //SaveImage(NGImagePath + timeNow + ".tiff", e.CameraIndex, 0);
                        //                   //HOperatorSet.WriteImage(e.CameraImage, "tiff", 0, NGImagePath + timeNow + ".tiff");
                        //                   FileInfo fi = new FileInfo(NGImagePath);
                        //                   if (!fi.Directory.Exists)
                        //                   {
                        //                       fi.Directory.Create();
                        //                   }
                        //                   theimage.WriteImage("tiff", 0, NGImagePath);
                        //                   NGImagePath = "D:\\生产图片\\Image\\" + dt1.ToString("yyyyMMdd") + "\\" + project + "\\ShowImage" + "\\相机" + idxx + "\\";

                        //                   NGImagePath += NGsubImagePath;
                        //                   SaveImage(NGImagePath + timeNow + ".jpg", idxx, 1);

                        //               }
                        //               catch (Exception ex)
                        //               {
                        //                   Util.writelogsss(ex.Message);
                        //                   Util.writelogsss(ex.Message);
                        //                   SetNotifyMessage(string.Format("相机{0}异常图像保存异常", idxx));
                        //               }
                        //           }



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

                        //if (isTest)
                        //{
                        //    statusManger.RuningStatus = RuningStatus.等待运行;
                        //}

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
                        SetNotifyMessage(string.Format("相机{0}图像数据为空", e.CameraIndex));
                    }
                }
                
            }
            catch (Exception ex)
            {
                //Util.writelogsss(ex.Message);
                Util.writelogsss(ex.Message);
                SetNotifyMessage(string.Format("图像处理异常"));
                plcFrm.hReceiveDataEvent.Set();
                Util.writelogsss("plcFrm.hReceiveDataEvent.Set");

                int sendnum = 7;
                //plcFrm.sendstHCsj(1217, 202);
                //plcFrm.sendstHCsj("D0100201002", sendnum);

                ////int sendnum = 7;
                //plcFrm.sendstHCsj(1207, 201);
                //plcFrm.sendstHCsj("D0100201002", sendnum);

            }
            finally
            {
                //指示可以来图像处理
                //dealMREventArray[e.CameraIndex].Set();
            }
        }


        private void button8_Click(object sender, EventArgs e)
        {
            theGHmesModel(IniStatus.WorkOrder);
            prjnamenow.Text = IniStatus.prjName;
            try
            {
                string files;


                string therap = "project";
                int ctt = UserSetting.Instance.ProjectPath.IndexOf(therap);
                string thepathee = UserSetting.Instance.ProjectPath.Remove(ctt + 8);

                files = thepathee + IniStatus.prjName + "-" + IniStatus.themac + ".prj";
                Util.writelogsss(files);
                Util.writelogsss(IniStatus.prjName + "-" + IniStatus.themac + ".prj");

                DownloadECCInvoice_Intranetmd(files, IniStatus.prjName + "-" + IniStatus.themac + ".prj");
                UserSetting.Instance.ProjectPath = thepathee + IniStatus.prjName + "-" + IniStatus.themac + ".prj";
                LoadProject();
                //openProjectFileDialog.FileName = IniStatus.prjName + "-" + IniStatus.themac;

                //if (openProjectFileDialog.ShowDialog() == DialogResult.OK)
                //{
                //    files = openProjectFileDialog.FileName;


                //    //UserSetting.Instance.ProjectPath = files;
                //    ////LoadProject();
                //    //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                //    //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                //    //LoginSetting(true);

                //}
            }
            catch(Exception ex)
            {
                Util.writelogsss("获取编码:"+ex.Message);
                SetNotifyMessage("获取编码:" + ex.Message);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string thetime = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
            IniStatus.cleartime = long.Parse(thetime.Replace("_",""));
            string filePath = strCSVFolderNG + DateTime.Now.Date.ToString("yyyyMMdd") + ".csv";

            showtheerror(filePath);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            IniStatus.pointvalue1 = double.Parse(textBox1.Text);
            IniStatus.pointvalue2 = double.Parse(textBox2.Text);

            IniStatus.pointvalue10 = double.Parse(textBox3.Text);
            IniStatus.pointvalue20 = double.Parse(textBox4.Text);

            if(IniStatus.pointvalue1 < IniStatus.pointvalue10)
            {
                IniStatus.pointvalue10 = IniStatus.pointvalue1;
                textBox3.Text = IniStatus.pointvalue10.ToString();
            }
            if (IniStatus.pointvalue2 < IniStatus.pointvalue20)
            {
                IniStatus.pointvalue20 = IniStatus.pointvalue2;
                textBox4.Text = IniStatus.pointvalue20.ToString();
            }

            IniStatus.Grab3DNum = (int)numericUpDown1.Value;
            IniStatus.GrabPPNum = (int)numericUpDown2.Value;

            string iniPath = Environment.CurrentDirectory + "\\user.ini";


            INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue1", IniStatus.pointvalue1.ToString());
            INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue2", IniStatus.pointvalue2.ToString());

            INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue10", IniStatus.pointvalue10.ToString());
            INIOperation.INIWriteValue(iniPath, "setting", "keyencevalue20", IniStatus.pointvalue20.ToString());

            INIOperation.INIWriteValue(iniPath, "setting", "Grab3DNum", IniStatus.Grab3DNum.ToString());
            INIOperation.INIWriteValue(iniPath, "setting", "GrabPPNum", IniStatus.GrabPPNum.ToString());

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                IniStatus.theMES = "WENTAI";
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                string iniPath = Environment.CurrentDirectory + "\\user.ini";

                INIOperation.INIWriteValue(iniPath, "setting", "MES", IniStatus.theMES);

            }

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                IniStatus.theMES = "GUANGHONG";
                checkBox1.Checked = false;
                checkBox3.Checked = false;
                string iniPath = Environment.CurrentDirectory + "\\user.ini";

                INIOperation.INIWriteValue(iniPath, "setting", "MES", IniStatus.theMES);

            }
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void sendPointcommand(object o)
        {
            while (pppcommand)
            {
                pppcommand = false;

                //bkg_ThrreD.RunWorkerAsync();                 //3D检测后台运行线程

                //lock (pppLock)
                //{
                //    if (runkeyence == 1)
                //    {

                //        SendKeyence1(1);
                //    }
                //    if (runkeyence == 2)
                //    {
                //        SendKeyence2(1);

                //    }
                //}

            }

        }

        private void bkg_ThrreD_DoWork(object sender, DoWorkEventArgs e)
        {

            if (runkeyence == 1)
            {

                //SendKeyence1(1);
            }
            if (runkeyence == 2)
            {
                //SendKeyence2(1);

            }
            //lock (pppLock)
            //{

            //}

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            if (textBox5.Text.Trim().Length > 1)
            {
                IniStatus.Keyenceprj1 = textBox5.Text.Trim();

            }

            if (textBox6.Text.Trim().Length > 1)
            {
                IniStatus.Keyenceprj2 = textBox6.Text.Trim();

            }
            string iniPath = Environment.CurrentDirectory + "\\JobFiles" + "\\" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath) + ".ini";


            INIOperation.INIWriteValue(iniPath, "pppp", "pointprj1", IniStatus.Keyenceprj1);
            INIOperation.INIWriteValue(iniPath, "pppp", "pointprj2", IniStatus.Keyenceprj2);

            Util.writelogsss("IniStatus.Keyenceprj1:" + IniStatus.Keyenceprj1);
            Util.writelogsss("IniStatus.Keyenceprj2:" + IniStatus.Keyenceprj2);

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            //this.dataGridView2.c
            this.dataGridView2.Rows.Clear();
            for (int i=0;i<codemes.Count;i++)
            {
                int index = this.dataGridView2.Rows.Add();
                this.dataGridView2.Rows[index].Cells[0].Value = (i + 1).ToString();
                this.dataGridView2.Rows[index].Cells[1].Value = codemes[i];
            }

        }

        private void button13_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow r in this.dataGridView2.SelectedRows)
            {
                if (!r.IsNewRow)
                {
                    this.dataGridView2.Rows.Remove(r);
                }

            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            int index = this.dataGridView2.Rows.Add();

        }

        private void button15_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> codemes2=new List<string>();
                foreach (DataGridViewRow r in this.dataGridView2.Rows)
                {
                    if (!r.IsNewRow)
                    {
                        string thevv = (string)r.Cells[1].Value;
                        codemes2.Add(thevv.Trim());
                        SetNotifyMessage("Savethevv:" + thevv.Trim());
                        Util.writelogsss("Savethevv:" + thevv.Trim());

                    }

                }
                codemes = new List<string>(codemes2);
                System.IO.File.WriteAllText(strPath33, string.Empty);
                for (int i = 0; i < codemes.Count; i++)
                {
                    StreamWriter fs = default(StreamWriter);
                    fs = new StreamWriter(strPath33, true);
                    fs.WriteLine(codemes[i]);
                    //fs.WriteLine(s);


                    fs.Flush();
                    fs.Close();
                }

            }
            catch (Exception ex)
            {
                SetNotifyMessage("dataGridView2保存条码名称异常：" + ex.Message);
                Util.writelogsss("dataGridView2保存条码名称异常：" + ex.Message);

                //ListBox1.Items.Add("LOGO过站-strlogo----未选择第几个条码过站");
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                IniStatus.theMES = "HUAQIN";
                checkBox1.Checked = false;
                checkBox2.Checked = false;

                string iniPath = Environment.CurrentDirectory + "\\user.ini";

                INIOperation.INIWriteValue(iniPath, "setting", "MES", IniStatus.theMES);

            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            //try
            //{

            //    IniStatus.pointvalue1 = double.Parse(textBox1.Text);
            //    KeyenceResult1 = true;

            //    //string sendMessage = "M0CRLF";
            //    string sendMessage = "SW,01,163,+000000000\r\n";

            //    clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //    Util.writelogsss("向点激光发送消息：" + sendMessage);
            //    SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //    Thread.Sleep(100);

            //    //通过clientSocket接收数据  
            //    int receiveLength = clientSocket_1.Receive(resultid);
            //    string recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //    Util.writelogsss("接收点激光数据：" + recid);
            //    SetNotifyMessage("接收点激光数据：" + recid);
            //    if (recid.Contains("SW,01,163"))
            //    {
            //        Thread.Sleep(50);

            //        sendMessage = "SW,01,161,+000000000\r\n";

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);

            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);
            //        sendMessage = "SW,01,161,+000000001\r\n";

            //        Thread.Sleep(50);

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);

            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);

            //        if (recid.Contains("SW,01,161"))
            //        {
            //            sendMessage = "M0\r\n";
            //            //Thread.Sleep(50);

            //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //            Util.writelogsss("向点激光发送消息：" + sendMessage);
            //            SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //            //Thread.Sleep(50);

            //            //通过clientSocket接收数据  
            //            receiveLength = clientSocket_1.Receive(resultid);
            //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //            Util.writelogsss("接收点激光数据：" + recid);
            //            SetNotifyMessage("接收点激光数据：" + recid);

            //        }

            //    }
            //    //_____________________________________________________________________________________________________________________
            //    //string sendMessage = "M0CRLF";

            //    Thread.Sleep(1000);

            //    sendMessage = "SW,01,163,+000000000\r\n";

            //    clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //    Util.writelogsss("向点激光发送消息：" + sendMessage);
            //    SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //    Thread.Sleep(200);

            //    //通过clientSocket接收数据  
            //    receiveLength = clientSocket_1.Receive(resultid);
            //    recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //    Util.writelogsss("接收点激光数据：" + recid);
            //    SetNotifyMessage("接收点激光数据：" + recid);
            //    if (recid.Contains("SW,01,163"))
            //    {
            //        Thread.Sleep(50);

            //        sendMessage = "SW,01,161,+000000000\r\n";

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);

            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);
            //        sendMessage = "SW,01,161,+000000001\r\n";

            //        Thread.Sleep(50);

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);

            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);

            //        if (recid.Contains("SW,01,161"))
            //        {
            //            sendMessage = "M0\r\n";
            //            Thread.Sleep(50);

            //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //            Util.writelogsss("向点激光发送消息：" + sendMessage);
            //            SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //            Thread.Sleep(50);

            //            //通过clientSocket接收数据  
            //            receiveLength = clientSocket_1.Receive(resultid);
            //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //            Util.writelogsss("接收点激光数据：" + recid);
            //            SetNotifyMessage("接收点激光数据：" + recid);

            //            string[] THEEEEE = recid.Split(',');


            //            for (int i = 1; i < 9; i++)
            //            {
            //                string jjj = THEEEEE[i].Substring(0, 1);
            //                if (jjj == "+")
            //                {
            //                    double nowre = double.Parse(THEEEEE[i].Substring(7, 3)) * 0.01;
            //                    Util.writelogsss("nowre：" + nowre.ToString());
            //                    SetNotifyMessage("nowre：" + nowre.ToString());
            //                    if (nowre > 2.2)
            //                    {
            //                        KeyenceResult1 = false;
            //                    }
            //                }
            //                else
            //                {
            //                    //double nowre = double.Parse(THEEEEE[i].Substring(7, 3)) * (-0.01);
            //                    //Util.writelogsss("nowre：" + nowre.ToString());
            //                    //SetNotifyMessage("nowre：" + nowre.ToString());
            //                    //if (nowre < -2.2)
            //                    //{
            //                    //    KeyenceResult1 = false;
            //                    //}

            //                    KeyenceResult1 = false;

            //                }
            //            }

            //        }

            //    }

            //}
            //catch (Exception ex)
            //{
            //    //Global.bRead_hk_code_1 = false;
            //    Util.writelogsss("接收点激光异常：" + ex.Message);
            //    SetNotifyMessage("接收点激光异常：" + ex.Message);


            //    //  throw;
            //}
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    IniStatus.pointvalue2 = double.Parse(textBox2.Text);


            //    KeyenceResult2 = true;
            //    //string sendMessage = "M0CRLF";
            //    string sendMessage = "SW,01,163,+000000001\r\n";

            //    clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //    Util.writelogsss("向点激光发送消息：" + sendMessage);
            //    SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //    Thread.Sleep(100);
            //    //string sendMessage = "SW,01,163,+000000001\r\n";

            //    //通过clientSocket接收数据  
            //    int receiveLength = clientSocket_1.Receive(resultid);
            //    string recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //    Util.writelogsss("接收点激光数据：" + recid);
            //    SetNotifyMessage("接收点激光数据：" + recid);
            //    if (recid.Contains("SW,01,163"))
            //    {
            //        sendMessage = "SW,01,161,+000000000\r\n";

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);
            //        sendMessage = "SW,01,161,+000000001\r\n";
            //        Thread.Sleep(50);

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);

            //        if (recid.Contains("SW,01,161"))
            //        {
            //            sendMessage = "M0\r\n";
            //            //Thread.Sleep(50);

            //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //            Util.writelogsss("向点激光发送消息：" + sendMessage);
            //            SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //            //Thread.Sleep(50);

            //            //通过clientSocket接收数据  
            //            receiveLength = clientSocket_1.Receive(resultid);
            //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //            Util.writelogsss("接收点激光数据：" + recid);
            //            SetNotifyMessage("接收点激光数据：" + recid);

            //        }

            //    }

            //    //-------------------------------------------------------------------------------------------------------------------------------------
            //    Thread.Sleep(1000);

            //    sendMessage = "SW,01,163,+000000001\r\n";

            //    clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //    Util.writelogsss("向点激光发送消息：" + sendMessage);
            //    SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //    Thread.Sleep(100);

            //    //通过clientSocket接收数据  
            //    receiveLength = clientSocket_1.Receive(resultid);
            //    recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //    Util.writelogsss("接收点激光数据：" + recid);
            //    SetNotifyMessage("接收点激光数据：" + recid);
            //    if (recid.Contains("SW,01,163"))
            //    {
            //        sendMessage = "SW,01,161,+000000000\r\n";

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);
            //        sendMessage = "SW,01,161,+000000001\r\n";
            //        Thread.Sleep(50);

            //        clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //        Util.writelogsss("向点激光发送消息：" + sendMessage);
            //        SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //        Thread.Sleep(50);

            //        //通过clientSocket接收数据  
            //        receiveLength = clientSocket_1.Receive(resultid);
            //        recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //        Util.writelogsss("接收点激光数据：" + recid);
            //        SetNotifyMessage("接收点激光数据：" + recid);


            //        if (recid.Contains("SW,01,161"))
            //        {
            //            sendMessage = "M0\r\n";
            //            Thread.Sleep(50);

            //            clientSocket_1.Send(Encoding.ASCII.GetBytes(sendMessage));
            //            Util.writelogsss("向点激光发送消息：" + sendMessage);
            //            SetNotifyMessage("向点激光发送消息：" + sendMessage);
            //            Thread.Sleep(50);

            //            //通过clientSocket接收数据  
            //            receiveLength = clientSocket_1.Receive(resultid);
            //            recid = Encoding.ASCII.GetString(resultid, 0, receiveLength);
            //            Util.writelogsss("接收点激光数据：" + recid);
            //            SetNotifyMessage("接收点激光数据：" + recid);

            //            string[] THEEEEE = recid.Split(',');


            //            for (int i = 1; i < 9; i++)
            //            {
            //                string jjj = THEEEEE[i].Substring(0, 1);
            //                if (jjj == "+")
            //                {
            //                    double nowre = double.Parse(THEEEEE[i].Substring(7, 3)) * 0.01;
            //                    if (nowre > 2.2)
            //                    {
            //                        KeyenceResult2 = false;
            //                    }
            //                }
            //                else
            //                {
            //                    KeyenceResult2 = false;

            //                }
            //            }

            //        }

            //    }


            //}
            //catch (Exception ex)
            //{
            //    //Global.bRead_hk_code_1 = false;
            //    Util.writelogsss("接收点激光异常：" + ex.Message);
            //    SetNotifyMessage("接收点激光异常：" + ex.Message);


            //    //  throw;
            //}
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string files;

            openProjectFileDialog.FileName = IniStatus.prjName + "-" + IniStatus.themac;

            if (openProjectFileDialog.ShowDialog() == DialogResult.OK)
            {
                files = openProjectFileDialog.FileName;
                Util.writelogsss(files);
                Util.writelogsss(IniStatus.prjName + "-" + IniStatus.themac + ".prj");

                DownloadECCInvoice_Intranetmd(files, IniStatus.prjName + "-" + IniStatus.themac + ".prj");
                //UserSetting.Instance.ProjectPath = files;
                ////LoadProject();
                //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                //LoginSetting(true);

            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            //int ttt = IniStatus.MesUpLoadPath.IndexOf("/");
            //Util.writelogsss(IniStatus.MesUpLoadPath);

            //string ttts = IniStatus.MesUpLoadPath.Substring(0, ttt);
            //string serverFolder = @"ftp://" + ttts + "/" + "模板" + "/" + "AOI3D" + "/";
            //Util.writelogsss(serverFolder);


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

        private void button1_Click(object sender, EventArgs e)
        {
            //for (int i = 0; i < 30; i++)
            //{
            //    thepoints1[i] = 0;
            //    thepoints2[i] = 0;
            //    this.dataGridView1.Rows[i].Cells[1].Value = thepoints1[i].ToString();
            //    this.dataGridView1.Rows[i].Cells[2].Value = thepoints2[i].ToString();
            //}
            string files;
            if (openImageFileDialog.ShowDialog() == DialogResult.OK)
            {
                files = openImageFileDialog.FileName;

                showtheerror(files);
                //UserSetting.Instance.ProjectPath = files;
                ////LoadProject();
                //mainframe.toolStripStatusLabel_project_name.Text = "当前工程:" + Path.GetFileNameWithoutExtension(UserSetting.Instance.ProjectPath);
                //ToolsFactory.ReadTools(UserSetting.Instance.ProjectPath);
                //UserSetting.Instance.SaveSetting();

                //LoginSetting(true);

            }


        }

        public void Show9PCalibForm()
        {
            StopCameraContinuousShot();

            frm9PCalib = Form9pCalib.Instrance(null);
            if(null !=frm9PCalib)
            {
                frm9PCalib.Show();
            }
        }
    }
}
