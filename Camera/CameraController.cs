using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
//using SSZNCognexParser;
using System.Diagnostics;
using HalconDotNet;
using Yoga.Common;
using System.Windows.Forms;

using Microsoft.VisualBasic;
using System.Reflection;

namespace Yoga.Camera
{
    public class CameraController : CameraBase
    {

        public delegate void CompleteDel();
        public event CompleteDel CamComplete;                       //取像完成事件

        public bool Camer_3D_bComplete;
        public bool Camer_3D_bStart;

        private Command thecommand;
        public enum TrigeMode
        {
            IOTrige = 0,        //IO触发
            ManualTrige = 1     //手动触发
        }

        public enum GrabMode
        {
            BlockGrab = 0,      //阻塞模式取像
            UnBlockGrab = 1     //非阻塞模式取像
        }

        /*******接口函数返回值**********/
        private int SR7IF_ERROR_NOT_FOUND = (-999);                         // Item is not found.
        private int SR7IF_ERROR_COMMAND = (-998);                           // Command not recognized.
        private int SR7IF_ERROR_PARAMETER = (-997);                         // Parameter is invalid.
        private int SR7IF_ERROR_UNIMPLEMENTED = (-996);                     // Feature not implemented.
        private int SR7IF_ERROR_HANDLE = (-995);                            // Handle is invalid.
        private int SR7IF_ERROR_MEMORY = (-994);                            // Out of memory.
        private int SR7IF_ERROR_TIMEOUT = (-993);                           // Action timed out.
        private int SR7IF_ERROR_DATABUFFER = (-992);                        // Buffer not large enough for data.
        private int SR7IF_ERROR_STREAM = (-991);                            // Error in stream.
        private int SR7IF_ERROR_CLOSED = (-990);                            // Resource is no longer avaiable.
        private int SR7IF_ERROR_VERSION = (-989);                           // Invalid version number.
        private int SR7IF_ERROR_ABORT = (-988);                             // Operation aborted.
        private int SR7IF_ERROR_ALREADY_EXISTS = (-987);                    // Conflicts with existing item.
        private int SR7IF_ERROR_FRAME_LOSS = (-986);                        // Loss of frame.
        private int SR7IF_ERROR_ROLL_DATA_OVERFLOW = (-985);                // Continue mode Data overflow.
        private int SR7IF_ERROR_ROLL_BUSY = (-984);                         // Read Busy.
        private int SR7IF_ERROR_MODE = (-983);                              // Err mode.
        private int SR7IF_ERROR_CAMERA_NOT_ONLINE = (-982);                 // Camera not online.
        private int SR7IF_ERROR = (-1);                                     // General error.
        private int SR7IF_OK = (0);                                         // Operation successful.
        private int SR7IF_NORMAL_STOP = (-100);                             //A normal stop caused by external IO or other causes




        #region //字段
        public string strIP;            //控制器IP
        public TrigeMode enTrigeMode;    //相机触发模式
        public GrabMode enGrabMode;      //相机取像模式
        //=======================================================
        int m_DataWidth = 3200;         //轮廓宽度
        static int[] HeightData = null;        //高度数据缓存
        byte[] GrayData = null;         //灰度数据缓存
        static bool b_EncoderDataFail = false;				//编码器数据获取失败标志
        static bool b_ProfileDataFail = false;				//高度数据获取失败标志
        static bool b_MemoryErr = false;                    //内存不足
        static bool b_camBOnline = false;                   //相机B在线标志
        bool b_IOTrigger = true;                            //触发方式标志位
        static bool b_IntensityDataFail = false;            //灰度数据获取失败标志
        bool b_curmode = false;         //无限循环标志  


        int[] dest = new int[11000 * 3200];
        private byte[] destgray = new byte[11000 * 3200];
        int imagewidth = 3000;
        int imageheight = 11000;
        double imageXpix = 0.03;
        double imageYpix = 0.03;


        //=========================================================
        public Bitmap RangeImage;
        public Bitmap GrayImage;

        public HObject ho_Image = null;


        //public Cognex.VisionPro.CogImage16Range mCogImage16Range;
        #endregion

        #region //私有字段
        private SR7IF_ETHERNET_CONFIG _ethernetConfig;  //3D相机IP设置
        private int m_CurDeviecID;                    //3D相机ID
        private bool b_Connect;                       //控制器是否连接
        private static int BatchPoint = 0;                     //批处理总行数
        private static int ProfileWidth = 0;                   //轮廓宽度
        private static String str_RunningStateInfo = "";        //信息显示
        private static bool b_Continous = false;
        private int m_flage = 0;                    //3D相机ID

        private double m_HeightRange = 0;             //Z方向范围

        /*******数据缓存*******/
        private static int[] BatchProfileData = null;          //设备0批处理轮廓数据缓存
        private static uint[] EncoderData = null;              //设备0编码器数据缓存 
        private byte[] IntensityData = null;                  //设备0灰度数据缓存  
        #endregion
        Thread Thread_BatchBlock;
        #region //属性
        public bool Connected
        {
            get { return b_Connect; }
        }
        #endregion

        public override double GainCur
        {
            get
            {
                return gainCur;
            }

            set
            {

            }
        }

        public override long ShuterCur
        {
            get
            {
                return shuterCur;
            }

            set
            {



            }
        }

        public override void Close()
        {
            StopGrab();
            DisConnectCamera();
        }

        public override void ContinuousShot()
        {

        }

        public override void ContinuousShotStop()
        {

        }

        public override bool Open()
        {

            return true;
        }
        protected override void GetCameraSettingData()
        {
            
        }

        public override void SetExtTrigger()
        {

        }
        /// <summary>
        /// 信号输出,已经在task中运行
        /// </summary>
        public override void Output()
        {
           
        }

        //更新前函数
        // public static byte[] intToBytes(int[] src, int offset = 0)
        //{
        //    byte[] values = new byte[src.Length * 4];
        //    for (int i = 0; i < src.Length; i++)
        //    {
        //        values[offset + 3] = (byte)((src[i] >> 24) & 0xFF);
        //        values[offset + 2] = (byte)((src[i] >> 16) & 0xFF);
        //        values[offset + 1] = (byte)((src[i] >> 8) & 0xFF);
        //        values[offset] = (byte)(src[i] & 0xFF);
        //        offset += 4;
        //    }
        //    return values;
        //}

        //private void GenCogRangeImage(int _DeviceID, int[] _BatchData, int img_w, int img_h,double xInternal,double yInternal)
        //{
        //    BATCH_INFO head = new BATCH_INFO();
        //    head.width = img_w;
        //    head.height = img_h;
        //    head.xInterval = xInternal;   //如何获取X，Y间隔?
        //    head.yInterval = yInternal;
        //    //将数据转为字节数
        //    List<byte> bytes = new List<byte>();
        //    bytes.AddRange(BitConverter.GetBytes(head.version));
        //    bytes.AddRange(BitConverter.GetBytes(head.width));
        //    bytes.AddRange(BitConverter.GetBytes(head.height));
        //    bytes.AddRange(BitConverter.GetBytes((int)0));
        //    bytes.AddRange(BitConverter.GetBytes(head.xInterval));
        //    bytes.AddRange(BitConverter.GetBytes(head.yInterval));
        //    byte[] buff1 = new byte[10208];
        //    bytes.AddRange(buff1);
        //    bytes.AddRange(intToBytes(_BatchData));
        //    //for (int i = 0; i < _BatchData.Length; i++)
        //    //{
        //    //    bytes.AddRange(BitConverter.GetBytes(_BatchData[i]));
        //    //}
        //    byte[] buffer = bytes.ToArray();
        //    mCogImage16Range = SSZNCognexParser.SSZNParser.LoadSSZN3DImage(buffer);
        //    GC_Release();
        //}

        private void GC_Release()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        //☆☆☆☆☆☆☆☆☆☆☆☆

        private void GenCogRangeImage(int _DeviceID, int[] _BatchData, int img_w, int img_h, double xInterval = 0.03, double yInterval = 0.03)
        {

            BATCH_INFO head = new BATCH_INFO();
            head.width = img_w;
            head.height = img_h;
            head.xInterval = xInterval;
            head.yInterval = yInterval;
            //将数据转为字节数
            List<byte> bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes((int)0));

            //bytes.AddRange(BitConverter.GetBytes(head.version));
            bytes.AddRange(BitConverter.GetBytes(head.width));
            bytes.AddRange(BitConverter.GetBytes(head.height));
            bytes.AddRange(BitConverter.GetBytes((int)0));
            bytes.AddRange(BitConverter.GetBytes(head.xInterval));
            bytes.AddRange(BitConverter.GetBytes(head.yInterval));
            //byte[] buff1 = new byte[10208];
            //bytes.AddRange(buff1);
            //Stopwatch sw = new Stopwatch();
            //sw.Start();
            //bytes.AddRange(IntToBytes(_BatchData));

            //byte[] buffer = bytes.ToArray();
            //sw.Stop();

            //Global.Log.Write("3D图像数据IntToBytes转换耗时 :" + sw.ElapsedMilliseconds.ToString());
            Stopwatch sw1 = new Stopwatch();
            sw1.Start();
            //mCogImage16Range = SSZNCognexParser.SSZNParser.LoadSSZN3DImage(buffer);
            //mCogImage16Range = SSZNCognexParser.SSZNParser.LoadSSZN3DImage(_BatchData, head.width, head.height, head.xInterval, head.yInterval);
            //sw1.Stop();

            //Global.Log.Write("3D图像数据Cognex转换耗时 :" + sw1.ElapsedMilliseconds.ToString());
            //GC_Release();
        }

        public static byte[] IntToBytes(int[] src, int offset = 0)
        {
            byte[] values = new byte[src.Length * 4];
            for (int i = 0; i < src.Length; i++)
            {
                values[offset + 3] = (byte)((src[i] >> 24) & 0xFF);
                values[offset + 2] = (byte)((src[i] >> 16) & 0xFF);
                values[offset + 1] = (byte)((src[i] >> 8) & 0xFF);
                values[offset] = (byte)(src[i] & 0xFF);
                offset += 4;
            }
            return values;
        }

        public static byte[] IntToBytes(int src)
        {
            byte[] values = new byte[4];
            values[3] = (byte)((src >> 24) & 0xFF);
            values[2] = (byte)((src >> 16) & 0xFF);
            values[1] = (byte)((src >> 8) & 0xFF);
            values[0] = (byte)(src & 0xFF);
            return values;
        }
        public struct BATCH_INFO
        {
            public uint version;
            public int width;
            public int height;
            public double xInterval;
            public double yInterval;
            public int[] reserve;
        };






        //☆☆☆☆☆☆☆☆☆☆☆☆☆☆



        #region //构造函数
        public CameraController(int indexx)
        {
            m_CurDeviecID = 0;
            strIP = "192.168.0.10";
            if (indexx==1)
            {
                m_CurDeviecID = 0;
                strIP = "192.168.0.10";
            }
            if (indexx == 2)
            {
                m_CurDeviecID = 1;
                strIP = "192.168.10.10";
            }
            m_flage = indexx;
            string[] strTmpIP = strIP.Split('.');
            _ethernetConfig = new SR7IF_ETHERNET_CONFIG();
            _ethernetConfig.abyIpAddress = new byte[4];
            _ethernetConfig.abyIpAddress[0] = Convert.ToByte(strTmpIP[0]);
            _ethernetConfig.abyIpAddress[1] = Convert.ToByte(strTmpIP[1]);
            _ethernetConfig.abyIpAddress[2] = Convert.ToByte(strTmpIP[2]);
            _ethernetConfig.abyIpAddress[3] = Convert.ToByte(strTmpIP[3]);

            enTrigeMode = TrigeMode.IOTrige;
            enGrabMode = GrabMode.BlockGrab;
            b_Connect = false;

            /******设备缓存初始化*******/
            BatchProfileData = new int[15000 * 6400];
            IntensityData = new byte[15000 * 6400];

            HeightData = new int[15000 * 6400];
            GrayData = new byte[15000 * 6400];
            EncoderData = new uint[15000 * 2];
            //TmpBuffer = new int[Max_col_Rool * 6400];       //中间缓存
            //TmpGrayBuffer = new byte[Max_col_Rool * 6400];
            //TmpEncoderBuffer = new uint[Max_col_Rool * 2];

            for (int i = 0; i < HeightData.Length; i++)
            {
                HeightData[i] = -10000;
            }
        }
        #endregion

        #region //方法
        /// <summary>
        /// 连接相机
        /// </summary>
        /// <returns></returns>
        public bool ConnectCamera(ref string ModelNo)
        {
            string s_model = "";
            try
            {
                string[] strTmpIP = strIP.Split('.');
                _ethernetConfig = new SR7IF_ETHERNET_CONFIG();
                _ethernetConfig.abyIpAddress = new byte[4];
                _ethernetConfig.abyIpAddress[0] = Convert.ToByte(strTmpIP[0]);
                _ethernetConfig.abyIpAddress[1] = Convert.ToByte(strTmpIP[1]);
                _ethernetConfig.abyIpAddress[2] = Convert.ToByte(strTmpIP[2]);
                _ethernetConfig.abyIpAddress[3] = Convert.ToByte(strTmpIP[3]);

                int reT = SR7LinkFunc.SR7IF_EthernetOpen(m_CurDeviecID, ref _ethernetConfig);
                if (reT < 0)
                {
                    b_Connect = false;
                }
                else
                {
                    b_Connect = true;
                }
                //获取型号判断高度范围
                IntPtr str_Model = SR7LinkFunc.SR7IF_GetModels(m_CurDeviecID);
                s_model = Marshal.PtrToStringAnsi(str_Model);
                m_HeightRange = 8.4;
                if (s_model == "SR7050")
                    m_HeightRange = 2.5;
                else if (s_model == "SR7080")
                    m_HeightRange = 6;
                else if (s_model == "SR7140")
                    m_HeightRange = 12;
                else if (s_model == "SR7240")
                    m_HeightRange = 20;
                else if (s_model == "SR7400")
                    m_HeightRange = 50;
            }
            catch (Exception ex)
            {
                b_Connect = false;
                //Global.Log.Write("3D Camera连接失败！");
            }
            ModelNo = s_model;
            return b_Connect;
        }

        /// <summary>
        /// 断开相机连接
        /// </summary>
        public void DisConnectCamera()
        {
            int Rc = SR7LinkFunc.SR7IF_CommClose(m_CurDeviecID);
        }
        public override void OneShot(Command command)
        {
            if (StartBathAcq())
            {
                thecommand = command;

                int count3D = thecommand - Command.拍照位置1;
                //if(count3D==2)
                //{
                //    string strr = Application.StartupPath + "\\Configs\\11.ssp";
                //    Read3DPara(strr);
                //}
                //if (count3D == 3)
                //{
                //    string strr = Application.StartupPath + "\\Configs\\12.ssp";
                //    Read3DPara(strr);
                //}
                Thread.Sleep(100);
                GrabOneImage();

                Util.Notify("3D相机批量采集中....");

                //Global.Log.Write("3D相机批量采集中....");

            }
            else
            {
                Camer_3D_bComplete = false;
            }
            Util.Notify("3D图像开始采集....");

            //Global.Log.Write("3D图像开始采集......");
        }
        private void Read3DPara(string theParaPath)
        {
            try
            {
                FileStream fs = new FileStream(theParaPath, FileMode.OpenOrCreate, FileAccess.Read);
                BinaryReader br = new BinaryReader(fs);

                //String strT = "文件大小:" + fs.Length.ToString() + "\n";
                //System.Console.Write(strT);

                byte[] thePara = br.ReadBytes((int)fs.Length);
                Util.writelogsss("读取3d配置1" + "  " + thePara.Length.ToString() + "  " + fs.Length.ToString());





                using (PinnedObject pin_set = new PinnedObject(thePara))       //内存自动释放接
                {
                    int RT = SR7LinkFunc.SR7IF_LoadParameters(0, pin_set.Pointer, (uint)thePara.Length);

                    if (RT < 0)
                    {
                        String tx1 = "参数导入失败！返回值：" + RT.ToString();
                        Util.writelogsss(tx1);
                        //MessageBox.Show(tx1, "提示", MessageBoxButtons.OK);
                    }
                    else
                        Util.writelogsss("参数导入成功！");

                    //MessageBox.Show("参数导入成功！", "提示", MessageBoxButtons.OK);
                }

                fs.Close();
                br.Close();

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);

            }

        }

        public void GrabOneImage()
        {
            if (!b_Connect)
            {
                return;
            }
            //DataBlockReceiveFun();
            Batch_BlockFunc();
        }


        public void ContinuousGrabImage()
        {
            if (!b_Connect)
            {
                return;
            }

            Continuous_Batch_BlockFunc();
        }


        public void StopGrab()
        {
            if (!b_Connect)
            {
                return;
            }

            //停止批处理
            SR7LinkFunc.SR7IF_StopMeasure(0);
            b_Continous = false;
        }

        public void Batch_BlockFuncOnce()
        {
            SR7LinkFunc.SR7IF_StopMeasure(0);

            //if (Thread_BatchBlock != null)
            //{
            //Thread_BatchBlock.Abort();
            //Thread_BatchBlock.Join();
            //}
            //Thread_BatchBlock = new Thread(BatchBlockFunc);    //新建线程
            if (b_Connect)
            {
                Thread Thread_BatchBlock1 = new Thread(DataBlockReceiveFunOnce);    //新建线程
                Thread_BatchBlock1.IsBackground = true;
                Thread_BatchBlock1.Start();   //启动线程   
            }
              
        }

        private void DataBlockReceiveFunOnce()
        {
            int _currentDeviceId = 0;

            try
            {
                if (!b_Connect)
                    return;

                //if (b_MemoryErr)
                //{
                //    return;
                //}

                b_curmode = false;
                int Rc = -1;
                IntPtr DataObject = new IntPtr();

                //开始批处理
                Rc = SR7LinkFunc.SR7IF_StartMeasure(_currentDeviceId, 50000);

                //if (b_IOTrigger)
                //    Rc = SR7LinkFunc.SR7IF_StartIOTriggerMeasure(_currentDeviceId, 50000, 0);
                //else
                //    Rc = SR7LinkFunc.SR7IF_StartMeasure(_currentDeviceId, 50000);

                if (Rc < 0)
                {

                    return;
                }


                Camer_3D_bComplete = false;
                // 接收数据
                Rc = SR7LinkFunc.SR7IF_ReceiveData(_currentDeviceId, DataObject);

                if (Rc == SR7IF_ERROR_MODE)
                {
                    SR7LinkFunc.SR7IF_StopMeasure(_currentDeviceId);
                    b_curmode = true;
                    if (CamComplete != null)
                    {
                        CamComplete();
                    }
                    return;
                }
                String tmt = "";
                if (Rc < 0)
                {
                    SR7LinkFunc.SR7IF_StopMeasure(_currentDeviceId);
                    if (CamComplete != null)
                    {
                        CamComplete();
                    }
                    return;
                }
                else
                {
                    // 获取批处理行数
                    int BatchPointTmp = SR7LinkFunc.SR7IF_ProfilePointCount(_currentDeviceId, DataObject);
                    String tx1 = "批处理行数：" + BatchPointTmp.ToString();

                    // 获取宽度
                    int m_DataWidthTmp = SR7LinkFunc.SR7IF_ProfileDataWidth(_currentDeviceId, DataObject);

                    // 获取x间距
                    double m_XPitch = SR7LinkFunc.SR7IF_ProfileData_XPitch(_currentDeviceId, DataObject);
                    double m_YPitch = 0.03;

                    BatchPoint = BatchPointTmp;
                    m_DataWidth = m_DataWidthTmp;

                    //BatchPoint = 6800;
                    //m_DataWidth = 3200;

                    // 获取高度数据
                    using (PinnedObject pin = new PinnedObject(HeightData))       //内存自动释放接口
                    {
                        Rc = SR7LinkFunc.SR7IF_GetProfileData(_currentDeviceId, DataObject, pin.Pointer);   // pin.Pointer 获取高度数据缓存地址

                        if (Rc < 0)
                        {
                            b_ProfileDataFail = true;

                            for (int i = 0; i < HeightData.Length; i++)
                            {
                                HeightData[i] = -1000000;
                            }
                        }
                        else
                            b_ProfileDataFail = false;
                        /****************批处理总行数、轮廓宽度获取*****************/
                        //BatchPoint = SR7LinkFunc.SR7IF_ProfilePointCount(0, DataObject);				//批处理总行数获取
                        //ProfileWidth = SR7LinkFunc.SR7IF_ProfileDataWidth(0, DataObject);			//轮廓宽度获取
                        GenCogRangeImage(0, HeightData, m_DataWidth, BatchPoint, m_XPitch, m_YPitch);
                        //Global.Log.Write("生成3D图结束！");

                    }


                    if (CamComplete != null)
                    {
                        CamComplete();
                    }
                }


            }
            catch (Exception ex)
            {

            }

            // 批处理停止
            SR7LinkFunc.SR7IF_StopMeasure(_currentDeviceId);
            Camer_3D_bStart = false;
        }


        private void Batch_BlockFunc()
        {
            //if (Thread_BatchBlock != null)
            //{
            //Thread_BatchBlock.Abort();
            //Thread_BatchBlock.Join();
            //}
            //Thread_BatchBlock = new Thread(BatchBlockFunc);    //新建线程
            Thread Thread_BatchBlock1 = new Thread(DataBlockReceiveFun);    //新建线程
            Thread_BatchBlock1.IsBackground = true;
            Thread_BatchBlock1.Start();   //启动线程                 
        }

        //===================================================================
        /// <summary>
        /// //阻塞方式获取数据
        /// </summary>
        private void DataBlockReceiveFun()
        {
            int _currentDeviceId = 0;

            try
            {
                if (!b_Connect)
                    return;

                //if (b_MemoryErr)
                //{
                //    return;
                //}

                b_curmode = false;
                int Rc = -1;
                IntPtr DataObject = new IntPtr();

                // 开始批处理
                //if (b_IOTrigger)
                //    Rc = SR7LinkFunc.SR7IF_StartIOTriggerMeasure(_currentDeviceId, 50000, 0);
                //else
                //    Rc = SR7LinkFunc.SR7IF_StartMeasure(_currentDeviceId, 50000);
                Camer_3D_bComplete = false;
                // 接收数据
                Util.writelogsss("3D扫描数据开始接受");

                //Global.Log.Write("3D扫描数据开始接受！");
                Rc = SR7LinkFunc.SR7IF_ReceiveData(_currentDeviceId, DataObject);
                //Global.Log.Write("3D扫描数据接受结束！");
                Util.writelogsss("3D扫描数据接受结束");

                //Stopwatch sw = new Stopwatch();
                //sw.Start();

                if (Rc == SR7IF_ERROR_MODE)
                {
                    SR7LinkFunc.SR7IF_StopMeasure(_currentDeviceId);
                    b_curmode = true;
                    if (CamComplete != null)
                    {
                        CamComplete();
                    }
                    return;
                }
                String tmt = "";
                if (Rc < 0)
                {
                    SR7LinkFunc.SR7IF_StopMeasure(_currentDeviceId);
                    if (CamComplete != null)
                    {
                        CamComplete();
                    }
                    return;
                }
                else
                {
                    // 获取批处理行数
                    int BatchPointTmp = SR7LinkFunc.SR7IF_ProfilePointCount(_currentDeviceId, DataObject);
                    String tx1 = "批处理行数：" + BatchPointTmp.ToString();

                    // 获取宽度
                    int m_DataWidthTmp = SR7LinkFunc.SR7IF_ProfileDataWidth(_currentDeviceId, DataObject);

                    // 获取x间距
                    double m_XPitch = SR7LinkFunc.SR7IF_ProfileData_XPitch(_currentDeviceId, DataObject);
                    double m_YPitch = 0.03;

                    BatchPoint = BatchPointTmp;
                    m_DataWidth = m_DataWidthTmp;
                    int count3D = thecommand - Command.拍照位置1;

                    ////BatchPoint = 6800;
                    ////m_DataWidth = 3200;
                    //Util.writelogsss("开始SR7IF_GetIntensityData！");

                    //destgray = new byte[m_DataWidth * BatchPoint];
                    //using (PinnedObject pin = new PinnedObject(destgray))       //内存自动释放接口
                    //{
                    //    int RcIn = 0;

                    //    RcIn = SR7LinkFunc.SR7IF_GetIntensityData(_currentDeviceId, DataObject, pin.Pointer);   // pin.Pointer 获取高度数据缓存地址
                        
                    //    if (RcIn == 0)
                    //    {
                    //        Util.writelogsss("SR7IF_GetIntensityData成功！");

                    //        imagewidth = m_DataWidth;
                    //        imageheight = BatchPoint;
                    //        imageXpix = m_XPitch;
                    //        imageYpix = m_YPitch;

                    //        HObject ho_Image204, ho_Region;
                    //        //ho_Image204.Dispose();
                    //        //HOperatorSet.GenImage1(out ho_Image, "real", imagewidth, imageheight, pinRealData.Pointer);
                    //        using (PinnedObject pinbyteData = new PinnedObject(destgray))
                    //        {
                    //            HOperatorSet.GenImage1(out ho_Image204, "byte", imagewidth, imageheight, pinbyteData.Pointer);

                    //            if (count3D == 3)
                    //            {
                    //                HObject ho_Imagemirror;

                    //                //theoutimage = thehoimage;
                    //                HOperatorSet.MirrorImage(ho_Image204, out ho_Imagemirror, "row");
                    //                ho_Image204 = ho_Imagemirror.Clone();

                    //            }

                    //            HOperatorSet.WriteImage(ho_Image204, "bmp", 0, "D:/Image_2039.bmp");
                    //        }
                    

                    //        //byte[] byteData = new byte[imagewidth * imageheight];
                    //        //PointToGrayData(destgray, imagewidth, imageheight, ref byteData);
                    //        //using (PinnedObject pinbyteData = new PinnedObject(byteData))
                    //        //{


                    //        //}
                    //    }
                    //    else
                    //    {
                    //        Util.writelogsss("SR7IF_GetIntensityData失败："+ RcIn.ToString());

                    //    }

                    //}


                    dest = new int[m_DataWidth * BatchPoint];
                    // 获取高度数据
                    using (PinnedObject pin = new PinnedObject(dest))       //内存自动释放接口
                    {
                        Rc = SR7LinkFunc.SR7IF_GetProfileData(_currentDeviceId, DataObject, pin.Pointer);   // pin.Pointer 获取高度数据缓存地址

                        if (Rc < 0)
                        {
                            b_ProfileDataFail = true;

                            for (int i = 0; i < HeightData.Length; i++)
                            {
                                HeightData[i] = -10000;
                            }
                        }
                        else
                            b_ProfileDataFail = false;

                        imagewidth = m_DataWidth;
                        imageheight = BatchPoint;
                        imageXpix = m_XPitch;
                        imageYpix = m_YPitch;

                        float[] realData = new float[imagewidth * imageheight];
                        PointToRealData(dest, imagewidth, imageheight, ref realData);

                        using (PinnedObject pinRealData = new PinnedObject(realData))
                        {
                            HObject ho_Image204, ho_Region;
                            //ho_Image204.Dispose();
                            //HOperatorSet.GenImage1(out ho_Image, "real", imagewidth, imageheight, pinRealData.Pointer);

                            HOperatorSet.GenImage1(out ho_Image204, "real", imagewidth, imageheight, pinRealData.Pointer);

                            HOperatorSet.Threshold(ho_Image204, out ho_Region, -10010, -5);
                            //ho_ImageResult.Dispose();
                            HOperatorSet.PaintRegion(ho_Region, ho_Image204, out ho_Image, -5, "fill");




                            //HOperatorSet.WriteImage(ho_Image, "tiff", 0, "E:/Image_2029.tif");

                            //HOperatorSet.WriteImage
                            //HOperatorSet.SetPart(WindowID, 0, 0, imageheight - 1, imagewidth - 1);
                            //HOperatorSet.DispObj(ho_Image, WindowID);
                        }

                        //HImage imgTmp = RotateImage(hPylonImage);
                        //hPylonImage.Dispose();
                        //hPylonImage = imgTmp;
                        //imageResetEvent.Set();

                       
                        Util.writelogsss("3D扫描数据发送");
                        //HImage thehoimage = HObjectToHImage(ho_Image);
                        //HImage theoutimage;
                        //theoutimage = thehoimage;



                        if (count3D == 3)
                        {
                            HObject ho_Imagemirror;

                            //theoutimage = thehoimage;
                            HOperatorSet.MirrorImage(ho_Image,out ho_Imagemirror, "row");            
                            ho_Image = ho_Imagemirror.Clone();

                        }
                        //else
                        //{
                        //    theoutimage = thehoimage;

                        //    //theoutimage = thehoimage.MirrorImage("row").CopyImage();
                        //}
                        HImage thehoimage = HObjectToHImage(ho_Image);

                        //HImage thehoimage1 = null;
                        //HImage thehoimage2 = null;
                        //HImage thehoimage3 = null;
                        //HImage thehoimage4 = null;

                        //CropImage4(ho_Image,ref thehoimage1, ref thehoimage2, ref thehoimage3, ref thehoimage4);
                        TrigerImageEvent(this, new ImageEventArgs(thecommand, thehoimage, 1));
                        //TrigerImageEvent(this, new ImageEventArgs(thecommand + 1, thehoimage2, 1));
                        //TrigerImageEvent(this, new ImageEventArgs(thecommand + 2, thehoimage3, 1));
                        //TrigerImageEvent(this, new ImageEventArgs(thecommand + 3, thehoimage4, 1));

                        //byte[] grayData = new byte[imagewidth * imageheight];
                        //PointToGrayData(dest, imagewidth, imageheight, ref grayData);
                        //using (PinnedObject pinGrayData = new PinnedObject(grayData))
                        //{
                        //    HOperatorSet.GenImage1(out ho_Image, "byte", imagewidth, imageheight, pinGrayData.Pointer);
                        //    HOperatorSet.WriteImage(ho_Image, "bmp", 0, "E:/Image_2039.bmp");

                        //    //HOperatorSet.SetPart(WindowID, 0, 0, head._height - 1, head._width - 1);
                        //    //HOperatorSet.DispObj(ho_Image, WindowID);
                        //}



                        /****************批处理总行数、轮廓宽度获取*****************/
                        //BatchPoint = SR7LinkFunc.SR7IF_ProfilePointCount(0, DataObject);				//批处理总行数获取
                        //ProfileWidth = SR7LinkFunc.SR7IF_ProfileDataWidth(0, DataObject);			//轮廓宽度获取


                        //int[] dest = new int[HeightData.Length];
                        //Array.Copy(HeightData, 0, dest, 0, m_DataWidth* BatchPoint);
                        //mCogImage16Range = SSZNCognexParser.SSZNParser.LoadSSZN3DImage(HeightData, m_DataWidth, BatchPoint, m_XPitch, m_YPitch);
                        //GenCogRangeImage(0, dest, m_DataWidth, BatchPoint, m_XPitch, m_YPitch);
                        //mCogImage16Range = SSZNCognexParser.SSZNParser.LoadSSZN3DImage(dest, m_DataWidth, BatchPoint, m_XPitch, m_YPitch);

                        //sw.Stop();

                        //Global.Log.Write("3D图像数据转换耗时 :" + sw.ElapsedMilliseconds.ToString());

                    }


                    if (CamComplete != null)
                    {
                        CamComplete();
                    }
                }


            }
            catch (Exception ex)
            {
                Util.writelogsss("3D扫描数据异常");

            }

            // 批处理停止
            SR7LinkFunc.SR7IF_StopMeasure(_currentDeviceId);
            Camer_3D_bStart = false;
        }
        private void CropImage4(HObject theImage, ref HImage himage1, ref HImage himage2, ref HImage himage3, ref HImage himage4)
        {
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();

            HOperatorSet.GetImageSize(theImage, out hv_Width, out hv_Height);
            HObject ho_ROI_1, ho_ROI_2, ho_ROI_3, ho_ROI_4;
            HOperatorSet.GenEmptyObj(out ho_ROI_1);
            HOperatorSet.GenEmptyObj(out ho_ROI_2);
            HOperatorSet.GenEmptyObj(out ho_ROI_3);
            HOperatorSet.GenEmptyObj(out ho_ROI_4);
            ho_ROI_1.Dispose();
            HOperatorSet.GenRectangle1(out ho_ROI_1, 0, 0, hv_Height / 4 - 1, hv_Width - 1);
            ho_ROI_2.Dispose();
            HOperatorSet.GenRectangle1(out ho_ROI_2, hv_Height / 4, 0, hv_Height / 2 - 1, hv_Width - 1);
            ho_ROI_3.Dispose();
            HOperatorSet.GenRectangle1(out ho_ROI_3, hv_Height / 2, 0, (hv_Height * 3) / 4 - 1, hv_Width - 1);

            ho_ROI_4.Dispose();

            HOperatorSet.GenRectangle1(out ho_ROI_4, (hv_Height * 3) / 4, 0, hv_Height - 1, hv_Width - 1);


            HObject ho_ImageReduced, ho_ImagePart1, ho_ImagePart2, ho_ImagePart3, ho_ImagePart4;
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImagePart1);
            HOperatorSet.GenEmptyObj(out ho_ImagePart2);
            HOperatorSet.GenEmptyObj(out ho_ImagePart3);
            HOperatorSet.GenEmptyObj(out ho_ImagePart4);


            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(theImage, ho_ROI_1, out ho_ImageReduced);
            ho_ImagePart1.Dispose();
            HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart1);
            himage1 = HObjectToHImage(ho_ImagePart1);

            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(theImage, ho_ROI_2, out ho_ImageReduced);
            ho_ImagePart2.Dispose();
            HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart2);
            himage2 = HObjectToHImage(ho_ImagePart2);

            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(theImage, ho_ROI_3, out ho_ImageReduced);
            ho_ImagePart3.Dispose();
            HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart3);
            himage3 = HObjectToHImage(ho_ImagePart3);

            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(theImage, ho_ROI_4, out ho_ImageReduced);
            ho_ImagePart4.Dispose();
            HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart4);
            himage4 = HObjectToHImage(ho_ImagePart4);

        }
        private HImage HObjectToHImage(HObject obj)
        {
            HImage img = new HImage();
            HTuple pointer, type, width, height;
            HOperatorSet.GetImagePointer1(obj, out pointer, out type, out width, out height);
            img.GenImage1(type, width, height, pointer);
            return img;
        }
        public void GenConnexRangeImage()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            //mCogImage16Range = SSZNCognexParser.SSZNParser.LoadSSZN3DImage(dest, imagewidth, imageheight, imageXpix, imageYpix);

            sw.Stop();

            //Global.Log.Write("3D图像数据转换耗时 :" + sw.ElapsedMilliseconds.ToString());


        }

        /// <summary>
        /// 自动计算数据最大值最小值
        /// </summary>
        /// <param name="data"></param>
        /// <param name="height"></param>
        /// <param name="width"></param>
        /// <param name="upper"></param>
        /// <param name="lower"></param>
        /// 


        private void calUpperAndLower(int[] data, int height, int width, ref int upper, ref int lower)
        {
            int radio = 100000;
            lower = 100 * radio;
            upper = -100 * radio;
            for (int i = 0; i < height * width; ++i)
            {
                if (data[i] > -99 * radio && data[i] < 99 * radio)
                {
                    if (data[i] < lower)
                    {
                        lower = data[i];
                    }
                    if (data[i] > upper)
                    {
                        upper = data[i];
                    }
                }
            }
        }

        private int PointToRealData(int[] data, int width, int height, ref float[] realData)
        {
            if (data.Length < 1)
            {
                return -1;
            }

            if (height < 1 || width < 1)
            {
                return -1;
            }

            int upper = 0;
            int lower = 0;
            calUpperAndLower(data, height, width, ref upper, ref lower);

            for (int i = 0; i < height; ++i)
            {
                for (int j = 0; j < width; ++j)
                {
                    if (data[i * width + j] >= lower && data[i * width + j] <= upper)
                    {
                        realData[i * width + j] = Convert.ToSingle(data[i * width + j]) / 100000;
                    }
                    else
                    {
                        realData[i * width + j] = -10000;
                    }
                }
            }
            return 0;
        }


        /// <summary>
        /// 点云数据转成灰度数据
        /// </summary>
        /// <param name="data"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="grayData"></param>
        /// <returns></returns>
        private int PointToGrayData(int[] data, int width, int height, ref byte[] grayData)
        {
            if (data.Length < 1)
            {
                return -1;
            }

            if (height < 1 || width < 1)
            {
                return -1;
            }

            int upper = 0;
            int lower = 0;
            calUpperAndLower(data, height, width, ref upper, ref lower);

            for (int i = 0; i < height; ++i)
            {
                for (int j = 0; j < width; ++j)
                {
                    if (data[i * width + j] >= lower && data[i * width + j] <= upper)
                    {
                        grayData[i * width + j] = Convert.ToByte(255 * (data[i * width + j] - lower) / (upper - lower));
                    }
                    else
                    {
                        grayData[i * width + j] = 0;
                    }
                }
            }
            return 0;
        }


        //线激光批处理触发信号
        public bool StartBathAcq()
        {
            int Rc;
            // 开始批处理
            Rc = SR7LinkFunc.SR7IF_StartMeasure(0, 20000);
            //Rc = SR7LinkFunc.SR7IF_StartMeasure(0, 8000);

            //if (b_IOTrigger)
            //    Rc = SR7LinkFunc.SR7IF_StartIOTriggerMeasure(0,100000, 0);
            //else
            //    Rc = SR7LinkFunc.SR7IF_StartMeasure(0, 100000);


            if (Rc != 0)
            {
                Interaction.MsgBox("批处理操作失败,返回值：" + Rc.ToString(), MsgBoxStyle.Exclamation);
                return false;
            }
            else
            {
                //Global.Log.Write("线激光批处理中......");
                return true;
            }
            Camer_3D_bStart = true;
        }

        //=====================================================================
        private void BatchBlockFunc()
        {
            /*******变量初始化*******/
            try
            {
                String strTmp;                      //信息显示
                strTmp = "";
                IntPtr DataObject = new IntPtr();

                //开始批处理
                int reT = 0;
                switch (enTrigeMode)
                {
                    case TrigeMode.IOTrige:
                        reT = SR7LinkFunc.SR7IF_StartIOTriggerMeasure(0, 20000, 0);    //硬件IO触发开始批处理
                        break;
                    case TrigeMode.ManualTrige:
                        reT = SR7LinkFunc.SR7IF_StartMeasure(0, 20000);         //开始批处理--开始扫描
                        break;
                }
                if (reT < 0)
                {
                    if (CamComplete != null)
                    {
                        CamComplete();
                    }
                    return;
                }

                //等待数据接收完成,接收完成进入下一步，20000毫秒内接收完成自动进入下一步，不需要等待20000毫秒；接收时间超过20000毫秒，超时
                reT = SR7LinkFunc.SR7IF_ReceiveData(0, DataObject);
                if (reT == SR7IF_ERROR_MODE)
                {
                    SR7LinkFunc.SR7IF_StopMeasure(0);

                    if (CamComplete != null)
                    {
                        CamComplete();
                    }

                    return;
                }
                if (reT < 0)
                {
                    strTmp = "设备0数据接失败";
                    str_RunningStateInfo += strTmp;
                    str_RunningStateInfo += "\r\n";

                    SR7LinkFunc.SR7IF_StopMeasure(0);

                    if (CamComplete != null)
                    {
                        CamComplete();
                    }

                    return;
                }
                strTmp = "设备0数据接收完成";
                str_RunningStateInfo += strTmp;
                str_RunningStateInfo += "\r\n";

                /****************批处理总行数、轮廓宽度获取*****************/
                BatchPoint = SR7LinkFunc.SR7IF_ProfilePointCount(0, DataObject);				//批处理总行数获取
                ProfileWidth = SR7LinkFunc.SR7IF_ProfileDataWidth(0, DataObject);			//轮廓宽度获取

                double m_Pitch_X = SR7LinkFunc.SR7IF_ProfileData_XPitch(0, DataObject);               //X方向间距获取

                //获取高度数据
                using (PinnedObject pin = new PinnedObject(BatchProfileData))       //内存自动释放接口
                {
                    reT = SR7LinkFunc.SR7IF_GetProfileData(0, DataObject, pin.Pointer);
                    if (reT < 0)
                    {
                        strTmp = "设备0高度数据获取失败, SR7IF_GetProfileData返回值:" + reT.ToString();
                        str_RunningStateInfo += strTmp;
                        str_RunningStateInfo += "\r\n";

                        for (int i = 0; i < BatchProfileData.Length; i++)
                        {
                            BatchProfileData[i] = -10000000;
                        }

                        //GenRangeImage(0, BatchProfileData, m_HeightRange, -1 * m_HeightRange, 255, ProfileWidth, BatchPoint);
                        GenCogRangeImage(0, BatchProfileData, ProfileWidth, BatchPoint);
                    }
                    else
                    {
                        //生成高度图
                        //GenRangeImage(0, BatchProfileData, m_HeightRange, -1 * m_HeightRange, 255, ProfileWidth, BatchPoint);
                        GenCogRangeImage(0, BatchProfileData, ProfileWidth, BatchPoint);
                    }
                }
                //停止批处理
                SR7LinkFunc.SR7IF_StopMeasure(0);

                if (CamComplete != null)
                {
                    CamComplete();
                }
            }
            catch (Exception ex)
            {
                //Global.Log.Write("Error: " + ex.Message);
            }
        }

        private void Continuous_Batch_BlockFunc()
        {
            Thread Thread_BatchBlock = new Thread(Continuous_BatchBlockFunc);    //新建线程
            Thread_BatchBlock.IsBackground = true;
            Thread_BatchBlock.Start();   //启动线程                 
        }

        private void Continuous_BatchBlockFunc()
        {
            /*******变量初始化*******/
            String strTmp;                      //信息显示
            strTmp = "";
            IntPtr DataObject = new IntPtr();

            b_Continous = true;

            while (b_Continous)
            {
                try
                {
                    //开始批处理
                    int reT = 0;
                    switch (enTrigeMode)
                    {
                        case TrigeMode.IOTrige:
                            reT = SR7LinkFunc.SR7IF_StartIOTriggerMeasure(0, 20000, 0);    //硬件IO触发开始批处理
                            break;
                        case TrigeMode.ManualTrige:
                            reT = SR7LinkFunc.SR7IF_StartMeasure(0, 20000);         //开始批处理--开始扫描
                            break;
                    }

                    //等待数据接收完成,接收完成进入下一步，20000毫秒内接收完成自动进入下一步，不需要等待20000毫秒；接收时间超过20000毫秒，超时
                    reT = SR7LinkFunc.SR7IF_ReceiveData(0, DataObject);
                    if (reT == SR7IF_ERROR_MODE)
                    {
                        b_Continous = false;
                        SR7LinkFunc.SR7IF_StopMeasure(0);
                    }
                    if (b_Continous == false)
                    {
                        return;
                    }

                    if (reT < 0)
                    {
                        strTmp = "设备0数据接失败";
                        str_RunningStateInfo += strTmp;
                        str_RunningStateInfo += "\r\n";
                    }
                    else
                    {
                        strTmp = "设备0数据接收完成";
                        str_RunningStateInfo += strTmp;
                        str_RunningStateInfo += "\r\n";

                        /****************批处理总行数、轮廓宽度获取*****************/
                        BatchPoint = SR7LinkFunc.SR7IF_ProfilePointCount(0, DataObject);				//批处理总行数获取
                        ProfileWidth = SR7LinkFunc.SR7IF_ProfileDataWidth(0, DataObject);			//轮廓宽度获取
                        double m_Pitch_X = SR7LinkFunc.SR7IF_ProfileData_XPitch(0, DataObject);               //X方向间距获取

                        //获取高度数据
                        using (PinnedObject pin = new PinnedObject(BatchProfileData))       //内存自动释放接口
                        {
                            reT = SR7LinkFunc.SR7IF_GetProfileData(0, DataObject, pin.Pointer);
                            if (reT < 0)
                            {
                                strTmp = "设备0高度数据获取失败, SR7IF_GetProfileData返回值:" + reT.ToString();
                                str_RunningStateInfo += strTmp;
                                str_RunningStateInfo += "\r\n";

                                for (int i = 0; i < BatchProfileData.Length; i++)
                                {
                                    BatchProfileData[i] = -10000000;
                                }

                                //GenRangeImage(0, BatchProfileData, m_HeightRange, -1 * m_HeightRange, 255, ProfileWidth, BatchPoint);
                                GenCogRangeImage(0, BatchProfileData, ProfileWidth, BatchPoint);
                            }
                            else
                            {
                                //生成高度图
                                //GenRangeImage(0, BatchProfileData, m_HeightRange, -1 * m_HeightRange, 255, ProfileWidth, BatchPoint);
                                GenCogRangeImage(0, BatchProfileData, ProfileWidth, BatchPoint);
                            }
                        }

                        if (CamComplete != null)
                        {
                            CamComplete();
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }


        private void GenRangeImage(int _DeviceID, int[] _BatchData, double max_height, double min_height, int _ColorMax, int img_w, int img_h)
        {
            // 颜色区间与高度区间比例
            //抽帧抽点显示
            int TmpX = 0;
            int Tmppx = 0;

            int TT = (img_w * 8 + 31) / 32;   //图像四字节对齐
            TT = TT * 4;

            int m_HeightDataNum = TT * img_h;
            double fscale = _ColorMax / (max_height - min_height);

            byte[] BatchImage = new byte[m_HeightDataNum];

            for (int i = 0; i < img_h; i++)
            {
                Tmppx = i * TT;
                for (int j = 0; j < img_w; j++)
                {
                    double Tmp = _BatchData[Tmppx + j] * 0.00001;
                    if (Tmp < min_height)
                        BatchImage[Tmppx + j] = 0;
                    else if (Tmp > max_height)
                        BatchImage[Tmppx + j] = 255;
                    else
                    {
                        byte tmpt = Convert.ToByte((Tmp - min_height) * fscale);
                        BatchImage[Tmppx + j] = tmpt;
                    }
                }
            }

            Bitmap TmpBitmap = new Bitmap(img_w, img_h, PixelFormat.Format8bppIndexed);

            // 256 调色板
            ColorPalette monoPalette = TmpBitmap.Palette;
            Color[] entries = monoPalette.Entries;
            for (int i = 0; i < 256; i++)
                entries[i] = Color.FromArgb(i, i, i);

            TmpBitmap.Palette = monoPalette;

            Rectangle rect = new Rectangle(0, 0, TmpBitmap.Width, TmpBitmap.Height);
            System.Drawing.Imaging.BitmapData bmpData = TmpBitmap.LockBits(rect, System.Drawing.Imaging.ImageLockMode.WriteOnly,
                System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
            int bytes = TT * TmpBitmap.Height;  //每行实际字节数
            IntPtr ptr = bmpData.Scan0;
            System.Runtime.InteropServices.Marshal.Copy(BatchImage, 0, ptr, bytes);
            TmpBitmap.UnlockBits(bmpData);

            RangeImage = new Bitmap(TmpBitmap);
        }

        private void GenGrayImage(int _DeviceID, byte[] _grayData, int img_w, int img_h)
        {
            Bitmap TmpBitmap = null;

            int Tmppx = 0;
            int TT = (img_w * 8 + 31) / 32;   //图像四字节对齐
            TT = TT * 4;

            int m_HeightDataNum = TT * img_h;
            byte[] BatchImage = null;
            try
            {
                BatchImage = new byte[m_HeightDataNum];
                TmpBitmap = new Bitmap(img_w, img_h, PixelFormat.Format8bppIndexed);
            }
            catch (Exception eee)
            {
                System.Console.Write(eee.ToString());
                String strTmp;
                strTmp = "设备" + _DeviceID.ToString() + "图像内存申请失败";
                return;
            }

            for (int i = 0; i < img_h; i++)
            {
                Tmppx = i * TT;
                for (int j = 0; j < img_w; j++)
                {
                    BatchImage[Tmppx + j] = _grayData[Tmppx + j];
                }
            }

            // 256 调色板
            ColorPalette monoPalette = TmpBitmap.Palette;
            Color[] entries = monoPalette.Entries;
            for (int i = 0; i < 256; i++)
                entries[i] = Color.FromArgb(i, i, i);

            TmpBitmap.Palette = monoPalette;

            Rectangle rect = new Rectangle(0, 0, TmpBitmap.Width, TmpBitmap.Height);
            System.Drawing.Imaging.BitmapData bmpData = TmpBitmap.LockBits(rect, System.Drawing.Imaging.ImageLockMode.WriteOnly,
                System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
            int bytes = TT * TmpBitmap.Height;
            IntPtr ptr = bmpData.Scan0;
            System.Runtime.InteropServices.Marshal.Copy(BatchImage, 0, ptr, bytes);
            TmpBitmap.UnlockBits(bmpData);

            GrayImage = new Bitmap(TmpBitmap);
        }


        //更新前
        //private void GenCogRangeImage(int _DeviceID, int[] _BatchData, int img_w, int img_h)
        //{
        //    BATCH_INFO head = new BATCH_INFO();
        //    head.width = img_w;
        //    head.height = img_h;
        //    head.xInterval = 0.028;   //如何获取X，Y间隔?
        //    head.yInterval = 0.028;
        //    //将数据转为字节数
        //    List<byte> bytes = new List<byte>();
        //    bytes.AddRange(BitConverter.GetBytes(head.version));
        //    bytes.AddRange(BitConverter.GetBytes(head.width));
        //    bytes.AddRange(BitConverter.GetBytes(head.height));
        //    bytes.AddRange(BitConverter.GetBytes((int)0));
        //    bytes.AddRange(BitConverter.GetBytes(head.xInterval));
        //    bytes.AddRange(BitConverter.GetBytes(head.yInterval));
        //    byte[] buff1 = new byte[10208];
        //    bytes.AddRange(buff1);
        //    for (int i = 0; i < _BatchData.Length; i++)
        //    {
        //        bytes.AddRange(BitConverter.GetBytes(_BatchData[i]));
        //    }
        //    byte[] buffer = bytes.ToArray();

        //    mCogImage16Range = SSZNCognexParser.SSZNParser.LoadSSZN3DImage(buffer);

        //}

        #endregion

    }


}
