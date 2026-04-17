using DeviceSource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.Common;
using System.Diagnostics;
using MvCamCtrl.NET;
using System.Threading;
using HalconDotNet;
using MvStereoAppSDKNet;
using STC_Object = System.IntPtr;
using STC_DataSet = System.IntPtr;
using System.Runtime.InteropServices;

namespace Yoga.Camera
{
    public class Hik3DCamera : CameraBase
    {
        #region 字段

        //public struct STC_RANGE
        //{
        //    public int nHeight;
        //    public int nWidth;
        //    public float x_scale;
        //    public float y_scale;
        //    public float z_scale;
        //    public int x_offset;
        //    public int y_offset;
        //    public int z_offset;
        //    public IntPtr intensity;
        //    public IntPtr range;

        //}

        [DllImport("MvStereoAppCtrl.dll")]
        public static extern int MV_STA_RangeMosaic(ref STC_RANGE stImg1, ref STC_RANGE stImg2, ref STC_RANGE stImgOut);



        //public STC_RANGE stImginput2;
        public STC_RANGE stImgOUT = new STC_RANGE();
        private STC_RANGE stImginput;
        private static readonly object Lock = new object();

        private Stopwatch stopWatch = new Stopwatch();
        private bool ignoreImage = false;
        private MvStereoApp m_MyCamera = new MvStereoApp();
        private Thread m_hReceiveThread = null;
        private bool m_bGrabbing = false;
        private static UInt32 m_MaxImageSize = 1024 * 1024 * 30 * 4;
        //private static UInt32 m_MaxImageSize = 1024 * 1024 * 30 * 4;

        //static byte[] m_pcDataBuf = new byte[m_MaxImageSize];
        private Int16[] m_pcDataBuf = new Int16[m_MaxImageSize];
        //private static Int16[] m_pcDataBuf = new Int16[m_MaxImageSize];

        private MvStereoApp.STC_IMAGE_FILE_TYPE m_SaveType = 0;
        private HImage theoutimage;

        public delegate void CompleteDel();

        public event CompleteDel CamComplete;                       //取像完成事件

        private short thebl = 1;
        private bool b_Connect;                       //控制器是否连接

        //private static MvStereoApp.STC_DATA_IMAGE m_stImageInfo = new MvStereoApp.STC_DATA_IMAGE(); //图片参数信息
        private MvStereoApp.STC_DATA_IMAGE m_stImageInfo = new MvStereoApp.STC_DATA_IMAGE(); //图片参数信息

        private MvStereoApp.MV_STEREOCAM_NET_INFO_LIST m_stDeviceList = new MvStereoApp.MV_STEREOCAM_NET_INFO_LIST();
        private MvStereoApp.MV_STEREOCAM_NET_INFO thedevice = new MvStereoApp.MV_STEREOCAM_NET_INFO();
        CameraOperator m_pOperator;
        MyCamera.cbOutputdelegate ImageCallback;

        private Command thecommand;


        private object lockobj1 = new object();
        private object lockobj2 = new object();
        #endregion
        #region 属性设置
        public override double GainCur
        {
            get
            {
                return gainCur;
            }

            set
            {
                try
                {
                    double gainValue = value;

                    //判断输入值是否在增益值的范围内
                    //若输入的值大于最大值则将增益值设置成最大值
                    if (gainValue > GainMax)
                    {
                        gainValue = GainMax;
                    }

                    //若输入的值小于最小值则将增益的值设置成最小值
                    if (gainValue < GainMin)
                    {
                        gainValue = GainMin;
                    }

                    m_pOperator.SetEnumValue("GainAuto", 0);
                    int nRet;
                    nRet = m_pOperator.SetFloatValue("Gain", (float)gainValue);

                    if (nRet != CameraOperator.CO_OK)
                    {
                        throw new Exception("设置曝光时间失败！");
                    }
                    gainCur = gainValue;
                }
                catch (Exception ex)
                {
                    Util.writelogsss(ex.Message);
                    Util.Notify("相机增益设置异常");
                }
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
                try
                {
                    long shutterValue = value;

                    //获取当前相机的曝光值、最小值、最大值和单位

                    //判断输入值是否在曝光时间的范围内
                    //若大于最大值则将曝光值设为最大值

                    if (shutterValue > ShuterMax)
                    {
                        shutterValue = ShuterMax;
                    }
                    //若小于最小值将曝光值设为最小值
                    else if (shutterValue < ShuterMin)
                    {
                        shutterValue = ShuterMin;
                    }

                    m_pOperator.SetEnumValue("ExposureAuto", 0);
                    int nRet;
                    nRet = m_pOperator.SetFloatValue("ExposureTime", shutterValue);
                    if (nRet != CameraOperator.CO_OK)
                    {
                        throw new Exception("设置曝光时间失败！");
                    }
                    shuterCur = shutterValue;
                }
                catch (Exception ex)
                {
                    Util.writelogsss(ex.Message);
                    Util.Notify("相机曝光设置异常");
                }
            }
        }

        public bool Connected
        {
            get { return b_Connect; }
        }
        #endregion
        public Hik3DCamera(MvStereoApp m_Camera,int index)
        {
            this.m_MyCamera = m_Camera;

            b_Connect = false;

            this.cameraIndex = index;
        }
        public override void Close()
        {
            try
            {
                IsLink = false;


                // Reset the stopwatch.
                stopWatch.Reset();
                //if (m_pOperator != null)
                //{
                //    //停止采集
                //    m_pOperator.StopGrabbing();
                //    //关闭设备
                //    m_pOperator.Close();



                //    m_pOperator = null;
                //}
                int nRet = m_MyCamera.MV_STA_Stop_NET();
                if (nRet != MvStereoApp.MV_STA_OK)
                {
                    //ShowErrorMsg("Stop Grabbing Fail!", nRet);
                    Util.Notify("3D Stop Grabbing Fail!");

                }
                m_MyCamera.MV_STA_Stop_NET();
                m_MyCamera.MV_STA_DestroyHandle_NET();



            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("3d相机关闭异常");
            }
        }

        public override void ContinuousShot()
        {
            if (m_pOperator == null || IsLink == false)
            {
                return;
            }
            try
            {
                Command = Command.Video;
                m_pOperator.SetEnumValue("TriggerMode", 0);
                IsContinuousShot = true;




            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("相机连续采集开始异常");
            }
        }

        public override void ContinuousShotStop()
        {
            try
            {
                // Set an enum parameter.
                if (m_pOperator == null)
                {
                    return;
                }
                // m_pOperator.SetEnumValue("AcquisitionMode", 2);
                m_pOperator.SetEnumValue("TriggerMode", 1);
                //触发源选择:0 - Line0;
                //           1 - Line1;
                //           2 - Line2;
                //           3 - Line3;
                //           4 - Counter;
                //           7 - Software;
                m_pOperator.SetEnumValue("TriggerSource", 7);
                IsContinuousShot = false;
                IsExtTrigger = false;
                ignoreImage = true;
                Task.Run(() =>
                {
                    Thread.Sleep(1000);
                    ignoreImage = false;
                });
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("相机连续采集停止异常");
            }
        }
        public override void OneShot(Command command)
        {
            try
            {
                m_bGrabbing = true;

                int nRet = m_MyCamera.MV_STA_SetCommandValue_NET("TriggerSoftware");
                if (MvStereoApp.MV_STA_OK != nRet)
                {
                    m_bGrabbing = false;

                    Util.writelogsss("Trigger Software Fail!");
                    //Util.Notify("Trigger Software Fail!");
                    //ShowErrorMsg("Trigger Software Fail!", nRet);
                }
                else
                {
                    thecommand = command;

                    Util.writelogsss("Trigger Software OK!");
                    m_bGrabbing = true;

                    m_hReceiveThread = new Thread(ReceiveThreadProcess);
                    m_hReceiveThread.Start();
                }



                //m_bGrabbing = true;

                //m_hReceiveThread = new Thread(ReceiveThreadProcess);
                //m_hReceiveThread.Start();

                //// ch:开始采集 | en:Start Grabbing
                //int nRet = m_MyCamera.MV_STA_Start_NET();
                //if (MvStereoApp.MV_STA_OK != nRet)
                //{
                //    m_bGrabbing = false;
                //    m_hReceiveThread.Join();
                //    Util.writelogsss("Start Grabbing Fail!");
                //    Util.Notify("Start Grabbing Fail!");
                //    //ShowErrorMsg("Start Grabbing Fail!", nRet);
                //    return;
                //}

                //// ch:控件操作 | en:Control Operation
                ////SetCtrlWhenStartGrab();

                //nRet = m_MyCamera.MV_STA_SetCommandValue_NET("TriggerSoftware");
                //if (MvStereoApp.MV_STA_OK != nRet)
                //{
                //    Util.writelogsss("Trigger Software Fail!");
                //    Util.Notify("Trigger Software Fail!");
                //    //ShowErrorMsg("Trigger Software Fail!", nRet);
                //}
            }
            catch
            {
                IsLink = false;
                Util.Notify("相机软触发异常");
            }
        }
        public override bool Open()
        {
            try
            {
                //MvStereoApp.MV_STEREOCAM_NET_INFO_LIST m_stDeviceList = new MvStereoApp.MV_STEREOCAM_NET_INFO_LIST();
                //int nRet = MvStereoApp.MV_STA_EnumStereoCam_NET(ref m_stDeviceList);
                //IntPtr pUser = new IntPtr(0);
                //MvStereoApp.cbPointCloudMosaic cbPointCloudMosaicCallback = cbPointCloudMosaicCallback_fun;
                //cbPointCloudMosaicCallback = cbPointCloudMosaicCallback_fun;
                //nRet = m_MyCamera.MV_STA_RegisterPointCloudMosaicImageCallBack_NET(cbPointCloudMosaicCallback_fun, pUser);
                //if (MvStereoApp.MV_STA_OK == nRet)
                {
                    int nRet = m_MyCamera.MV_STA_OpenDevice_NET();
                    if (MvStereoApp.MV_STA_OK == nRet)
                    {
                        Util.writelogsss("3D相机打开成功");
                        //there = 0;

                        nRet = m_MyCamera.MV_STA_Start_NET();
                        if (MvStereoApp.MV_STA_OK != nRet)
                        {
                            m_bGrabbing = false;
                            //m_hReceiveThread.Join();
                            Util.writelogsss("Start Grabbing Fail!");
                            //Util.Notify("Start Grabbing Fail!");
                            //ShowErrorMsg("Start Grabbing Fail!", nRet);
                            return false;
                        }
                        else
                        {
                            Util.writelogsss("Start Grabbing OK!");

                            //return MvStereoApp.MV_STA_OK;
                            return true;


                        }

                    }
                    else
                    {
                        Util.writelogsss("3D相机打开失败Open");
                        return false;

                    }
                }
                //else
                //{
                //    Util.writelogsss("MV_STA_RegisterPointCloudMosaicImageCallBack_NET Failed ");
                //    return false;
                //}

                ////Util.Notify("相机开始打开");

                //uint pixelFormat = 0;
                //nRet = m_pOperator.GetEnumValue("PixelFormat", ref pixelFormat);
                //if (MyCamera.MV_OK != nRet)
                //{
                //    throw new Exception("图像格式获取错误");
                //}
                //MyCamera.MvGvspPixelType imgType = (MyCamera.MvGvspPixelType)pixelFormat;
                //if (imgType == MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV411_Packed ||
                //   imgType == MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV422_Packed ||
                //   imgType == MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV422_YUYV_Packed ||
                //   imgType == MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV444_Packed)
                //{
                //    int result = m_pOperator.SetEnumValue("PixelFormat", (uint)MyCamera.MvGvspPixelType.PixelType_Gvsp_RGB8_Packed);
                //    if (MyCamera.MV_OK != result)
                //    {
                //        throw new Exception("图像格式设置错误");
                //    }
                //}

                //////设置采集连续模式
                ////nRet = m_pOperator.SetEnumValue("AcquisitionMode", 2);
                ////if (MyCamera.MV_OK != nRet)
                ////{
                ////    throw new Exception("采集模式设置失败");

                ////}

                ////nRet = m_pOperator.SetEnumValue("TriggerMode", 0);
                ////if (MyCamera.MV_OK != nRet)
                ////{
                ////    throw new Exception("触发模式设置失败");

                ////}
                //ImageCallback = new MyCamera.cbOutputdelegate(SaveImage);
                //nRet = m_pOperator.RegisterImageCallBack(ImageCallback, IntPtr.Zero);
                //if (MyCamera.MV_OK != nRet)
                //{
                //    throw new Exception("回调函数注册失败");

                //}


                //ContinuousShotStop();
                ////开始采集
                //nRet = m_pOperator.StartGrabbing();
                //if (MyCamera.MV_OK != nRet)
                //{
                //    throw new Exception("开始采集失败");

                //}



                //// Reset the stopwatch used to reduce the amount of displayed images. The camera may acquire images faster than the images can be displayed
                //stopWatch.Reset();

                //GetCameraSettingData();

                //IsLink = true;

                ////Thread.Sleep(500);
                ////nRet = m_pOperator.SetEnumValue("TriggerMode", 1);
                ////if (MyCamera.MV_OK != nRet)
                ////{
                ////    throw new Exception("触发模式设置失败");

                ////}
                ////Thread.Sleep(500);
                ////nRet = m_pOperator.SetEnumValue("TriggerSource", 0);

                ////if (MyCamera.MV_OK != nRet)
                ////{
                ////    throw new Exception("触发源设置失败");

                ////}

                ////}
                ////else
                ////{
                ////    Util.Notify("无相机连接");
                ////    return false;
                ////}
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("3d相机打开出现异常OPEN:" + ex.Message);
                return false;
            }
            //return true;
        }

        private bool IsMonoPixelFormat(MvStereoApp.MvStereoAppGvspPixelType enType)
        {
            switch (enType)
            {
                case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16:
                case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C16:
                case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C32:
                    return true;
                default:
                    return false;
            }
        }
        private void cbPointCloudMosaicCallback_fun(IntPtr pData, int nDataSize, int nStep)
        {
            System.GC.Collect();
            //cbDeviceList.Items.Clear();
            m_stDeviceList.nDeviceNum = 0;
            int nRet = MvStereoApp.MV_STA_EnumStereoCam_NET(ref m_stDeviceList);
            return;
        }

        public int ConnectCamera()
        {
            try
            {
                //int nRet;
                int there = 0;
                System.GC.Collect();
                //cbDeviceList.Items.Clear();
                m_stDeviceList.nDeviceNum = 0;
                int nRet = MvStereoApp.MV_STA_EnumStereoCam_NET(ref m_stDeviceList);
                Util.writelogsss("3D相机数量：" + m_stDeviceList.nDeviceNum.ToString());

                if (0 == nRet)
                {
                    b_Connect = true;

                    // ch:在窗体列表中显示设备名 | en:Display device name in the form list
                    for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
                    {

                        MvStereoApp.MV_STEREOCAM_NET_INFO device1 = (MvStereoApp.MV_STEREOCAM_NET_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MvStereoApp.MV_STEREOCAM_NET_INFO));
                        // ch:打开设备 | en:Open device
                        string stModelName = System.Text.Encoding.UTF8.GetString(device1.chModelName);
                        Util.writelogsss("3D相机型号：" + stModelName);

                        if (null == m_MyCamera)
                        {
                            m_MyCamera = new MvStereoApp();
                            if (null == m_MyCamera)
                            {
                                return 111;
                            }
                        }

                        nRet = m_MyCamera.MV_STA_CreateHandleByCameraInfo_NET(ref device1);
                        if (MvStereoApp.MV_STA_OK == nRet)
                        {
                            IntPtr pUser = new IntPtr(0);
                            //MvStereoApp.cbPointCloudMosaic cbPointCloudMosaicCallback = cbPointCloudMosaicCallback_fun;
                            //cbPointCloudMosaicCallback = cbPointCloudMosaicCallback_fun;
                            nRet = m_MyCamera.MV_STA_RegisterPointCloudMosaicImageCallBack_NET(cbPointCloudMosaicCallback_fun, pUser);
                            if (MvStereoApp.MV_STA_OK == nRet)
                            {

                                nRet = m_MyCamera.MV_STA_OpenDevice_NET();
                                if (MvStereoApp.MV_STA_OK == nRet)
                                {
                                    Util.writelogsss("3D相机打开成功：" + stModelName);
                                    there = 0;

                                    nRet = m_MyCamera.MV_STA_Start_NET();
                                    if (MvStereoApp.MV_STA_OK != nRet)
                                    {
                                        m_bGrabbing = false;
                                        //m_hReceiveThread.Join();
                                        Util.writelogsss("Start Grabbing Fail!");
                                        //Util.Notify("Start Grabbing Fail!");
                                        //ShowErrorMsg("Start Grabbing Fail!", nRet);
                                        return 22;
                                    }
                                    else
                                    {
                                        Util.writelogsss("Start Grabbing OK!");

                                        return MvStereoApp.MV_STA_OK;


                                    }



                                    //ShowErrorMsg("Open Device Failed ", nRet);
                                    //return;
                                }
                                else
                                {
                                    Util.writelogsss("3D相机打开失败");
                                    return 22;

                                }
                            }
                            else
                            {
                                Util.writelogsss("MV_STA_RegisterPointCloudMosaicImageCallBack_NET Failed ");
                                return 22;
                            }

                        }
                        else
                        {
                            Util.writelogsss("3D相机打开失败");
                            return 22;

                        }

                        //开启设备
                        //return 22;


                    }
                    return 22;

                }
                else
                {
                    Util.writelogsss("3D相机打开失败");
                    b_Connect = false;

                    return 22;

                }
                
            }
            catch (Exception ex)
            {
                //Global.Log.Write("3D相机打开出现异常");
                b_Connect = false;

                //Util.writelogsss(ex.Message);
                Util.writelogsss("3d相机打开出现异常Connect:" + ex.Message);
                return 88;
            }
        }

        private void ReceiveThreadProcess()
        {
            try
            {
                int nRet = MvStereoApp.MV_STA_OK;

                m_pcDataBuf = new Int16[m_MaxImageSize]; //初始化
                m_stImageInfo = new MvStereoApp.STC_DATA_IMAGE();

                STC_DataSet pDataSet = IntPtr.Zero;
                Int32 nResultCount = 0;
                UInt32 nMsgType = 0;

                STC_Object DataObj = IntPtr.Zero;

                IntPtr pTemp = IntPtr.Zero;


                Util.writelogsss("HK开始采图:");

                double xcale = 1;
                double ycale = 1;
                double zcale = 1;

                MvStereoApp.MV_STA_FLOATVALUE stParam = new MvStereoApp.MV_STA_FLOATVALUE();
                nRet = m_MyCamera.MV_STA_GetFloatValue_NET("LSLRIXScale", ref stParam);
                if (MvStereoApp.MV_STA_OK == nRet)
                {
                    xcale = stParam.fCurValue;
                }

                nRet = m_MyCamera.MV_STA_GetFloatValue_NET("LSLRIYScale", ref stParam);
                if (MvStereoApp.MV_STA_OK == nRet)
                {
                    ycale = stParam.fCurValue;
                }

                nRet = m_MyCamera.MV_STA_GetFloatValue_NET("LSLRIZScale", ref stParam);
                if (MvStereoApp.MV_STA_OK == nRet)
                {
                    zcale = stParam.fCurValue;
                }



                while ((m_bGrabbing))
                {
                    nRet = m_MyCamera.MV_STA_ReceiveDataTimeout_NET(ref pDataSet, 1);
                    //Util.writelogsss("MV_STA_ReceiveDataTimeout_NET:" + nRet.ToString());

                    if (nRet == MvStereoApp.MV_STA_OK)
                    {
                        nResultCount = m_MyCamera.MV_STA_DataSetCount_NET(pDataSet);
                        Util.writelogsss("MV_STA_DataSetCount_NET-nResultCount:"+ nResultCount.ToString());

                        Int32 index = 0;
                        for (index = 0; index < nResultCount; index++)
                        {

                            DataObj = m_MyCamera.MV_STA_DataSetAt_NET(pDataSet, index);
                            //Global.Log.Write("MV_STA_DataSetAt_NET:");

                            if (0 != nRet)
                            {
                                m_MyCamera.MV_STA_DestroyData_NET(pDataSet);
                                continue;
                            }


                            nMsgType = m_MyCamera.MV_STA_DataMsgType_NET(DataObj);
                            if (0 != nRet)
                            {
                                m_MyCamera.MV_STA_DestroyData_NET(pDataSet);
                                continue;
                            }
                            Util.writelogsss("nMsgType:" + nMsgType.ToString());

                            if (MvStereoApp.STC_DATA_MSG_TYPE_IMG_RAW == nMsgType)
                            {
                                //GC.Collect();   //强制释放下资源；  释放的时候存图 会崩溃

                                MvStereoApp.STC_DATA_IMAGE stImg = new MvStereoApp.STC_DATA_IMAGE();
                                nRet = m_MyCamera.MV_STA_GetImage_NET(DataObj, ref stImg);
                                //Global.Log.Write("MV_STA_GetImage_NET:"+ nRet.ToString());

                                if (0 != nRet)
                                {
                                    m_MyCamera.MV_STA_DestroyData_NET(pDataSet);
                                    if (CamComplete != null)
                                    {
                                        CamComplete();
                                    }
                                    continue;
                                }

                                //当前部分双目相机显示是Mono12 实际是 Mono16
                                //双目相机有MV-DB和MV-DS两种
                                //MvStereoApp.MV_STEREOCAM_NET_INFO device = (MvStereoApp.MV_STEREOCAM_NET_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[cbDeviceList.SelectedIndex], typeof(MvStereoApp.MV_STEREOCAM_NET_INFO));
                                //MvStereoApp.MV_STEREOCAM_NET_INFO device = (MvStereoApp.MV_STEREOCAM_NET_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MvStereoApp.MV_STEREOCAM_NET_INFO));

                                //String sShuangMu1 = "MV-DB";
                                //String sShuangMu2 = "MV-DS";
                                //String sModeNameTmp = System.Text.Encoding.Default.GetString(thedevice.chModelName);
                                //if (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono12 == stImg.enPixelType &&
                                //    ((sShuangMu1.Substring(0, 5) == sModeNameTmp.Substring(0, 5)) || (sShuangMu2.Substring(0, 5) == sModeNameTmp.Substring(0, 5))))
                                //{
                                //    stImg.enPixelType = MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16;
                                //}
                                //Global.Log.Write("m_stImageInfo.nWidth = stImg.nWidth;");
                                {
                                    stImginput.nHeight = stImg.nHeight;
                                    stImginput.nWidth = stImg.nWidth;
                                    //Marshal.Copy(stImg.pData, stImginput.range, 0, (int)stImg.nFrameLen / 2);
                                    stImginput.range = stImg.pData;
                                }



                                //{
                                //    Monitor.Enter(Lock);
                                //    m_stImageInfo.nWidth = stImg.nWidth;
                                //    m_stImageInfo.nHeight = stImg.nHeight;
                                //    m_stImageInfo.enPixelType = stImg.enPixelType;
                                //    m_stImageInfo.nFrameLen = stImg.nFrameLen;
                                //    m_stImageInfo.nFrameNum = stImg.nFrameNum;
                                //    if (m_MaxImageSize < stImg.nFrameLen)
                                //    {
                                //        m_pcDataBuf = new Int16[stImg.nFrameLen];
                                //        m_MaxImageSize = stImg.nFrameLen;
                                //    }
                                //    Marshal.Copy(stImg.pData, m_pcDataBuf, 0, (int)stImg.nFrameLen / 2);
                                //    Monitor.Exit(Lock);
                                //}

                                Util.writelogsss("GCHandle.Alloc(m_pcDataBuf, GCHandleType.Pinned)");

                                ////GCHandle hBuf = GCHandle.Alloc(m_pcDataBuf, GCHandleType.Pinned);
                                ////IntPtr ptr = hBuf.AddrOfPinnedObject();

                                //UInt32 nCount = stImg.nFrameLen / (sizeof(Int16));
                                ////short themax = m_pcDataBuf.Max();
                                //thebl = (short)(65536 / (10000 - 2000));
                                ////thebl = 7;
                                //Util.writelogsss("m_pcDataBuf.Max");

                                //for (UInt32 i = 0; i < nCount; i++)
                                //{
                                //    if (-5000 > m_pcDataBuf[i] || 12000 < m_pcDataBuf[i])
                                //    {
                                //        m_pcDataBuf[i] = -5000;
                                //    }
                                //    else
                                //    {
                                //        //m_pcDataBuf[i] = (short)((m_pcDataBuf[i] - 2000) * thebl);

                                //    }


                                //}
                                //Global.Log.Write("Marshal.Copy(stImg.pData, m_pcDataBuf, 0, (int)stImg.nFrameLen)");




                                //MvStereoApp.MvStereoAppGvspPixelType pixelType = MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono8;
                                //if (IsMonoPixelFormat(stImg.enPixelType))    // Mono图像处理
                                //{
                                //    if (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16 == stImg.enPixelType || MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C16 == stImg.enPixelType)
                                //    {
                                //        pTemp = stImg.pData;
                                //    }
                                //    else
                                //    {
                                //        // 深度图，转换为标准图，渲染
                                //        MvStereoApp.STC_NORMALIZE_IMAGE stImage = new MvStereoApp.STC_NORMALIZE_IMAGE();
                                //        Util.writelogsss("深度图，转换为标准图，渲染");


                                //        stImage.nWidth = stImg.nWidth;
                                //        stImage.nHeight = stImg.nHeight;
                                //        stImage.pData = stImg.pData;
                                //        stImage.nLen = stImg.nFrameLen;
                                //        stImage.enPixelType = stImg.enPixelType;

                                //        stImage.enDstPixelType = MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16;

                                //        nRet = m_MyCamera.MV_STA_NormalizedDepthImage_NET(ref stImage);
                                //        if (0 != nRet)
                                //        {
                                //            return;
                                //        }

                                //        pTemp = stImage.pNormalizedData;
                                //    }
                                //    pixelType = MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16;
                                //}
                                //else if (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_ABC16 == stImg.enPixelType)
                                //{
                                //    pTemp = stImg.pData;
                                //    pixelType = MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_ABC16;
                                //}







                                //else if (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_ABC32 == stImg.enPixelType)
                                //{
                                //    Util.writelogsss("点云图，转换为标准图，渲染");

                                //    // 点云图，转换为标准图，渲染
                                //    MvStereoApp.STC_NORMALIZE_IMAGE stImage = new MvStereoApp.STC_NORMALIZE_IMAGE();
                                //    stImage.nWidth = stImg.nWidth;
                                //    stImage.nHeight = stImg.nHeight;
                                //    stImage.pData = stImg.pData;
                                //    stImage.nLen = stImg.nFrameLen;
                                //    stImage.enPixelType = stImg.enPixelType;

                                //    stImage.enDstPixelType = MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_ABC16;

                                //    nRet = m_MyCamera.MV_STA_NormalizedPointCloudImage_NET(ref stImage);
                                //    if (0 != nRet)
                                //    {
                                //        if (CamComplete != null)
                                //        {
                                //            CamComplete();
                                //        }
                                //        return;
                                //    }

                                //    pixelType = MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_ABC16;

                                //    pTemp = stImage.pNormalizedData;






                                //}
                                //else
                                //{
                                //    continue;
                                //}
                                //m_bGrabbing = false;

                                //pTemp = Marshal.UnsafeAddrOfPinnedArrayElement(m_pcDataBuf, 0);

                                //VisionProDisplay(xcale, ycale, zcale, stImg.nHeight, stImg.nWidth, pTemp, pixelType);


                                //nRet = MvStereoApp.MV_STA_OK;

                                //m_SaveType = MvStereoApp.STC_IMAGE_FILE_TYPE.ImageFile_TIFF;
                                //nRet = SaveImage();
                                //if (MvStereoApp.MV_STA_OK != nRet)
                                //{
                                //    //ShowErrorMsg("SaveImage failed!", 0);
                                //    Util.writelogsss("SaveImage failed!");

                                //    //return;
                                //}


                                //if (CamComplete != null)
                                //{
                                //    CamComplete();
                                //}
                                //m_bGrabbing = false;

                                //break;

                            }
                            else if (MvStereoApp.STC_3D_Profile_Intensity == nMsgType)  //亮度图
                            {
                                MvStereoApp.STC_PROFILE_INTENSITY stProfileIntensity = new MvStereoApp.STC_PROFILE_INTENSITY();
                                nRet = m_MyCamera.MV_STA_GetProfileIntensity_NET(DataObj, ref stProfileIntensity);
                                if (0 != nRet)
                                {
                                    Util.writelogsss("MV_STA_GetProfileIntensity failed:"+ nRet.ToString());

                                    //printf("MV_STA_GetProfileIntensity failed, errcode (%#x)!\r\n", nRet);
                                    //throw nRet;
                                }
                                else
                                {
                                    Util.writelogsss("MV_STA_GetProfileIntensity Success:" + nRet.ToString());

                                    //printf("MV_STA_GetProfileIntensity Success. len  value(%d) !\r\n", stProfileIntensity.nDataLen);
                                }
                                stImginput.intensity = stProfileIntensity.pData;

                            }
                            else if (MvStereoApp.STC_3D_Profile_CoordScale == nMsgType)  //采样间隔
                            {
                                MvStereoApp.STC_PROFILE_COORDSCALE stProfileCoordScale = new MvStereoApp.STC_PROFILE_COORDSCALE();
                                nRet = m_MyCamera.MV_STA_GetProfileCoordScale_NET(DataObj, ref stProfileCoordScale);
                                if (0 != nRet)
                                {
                                    Util.writelogsss("MV_STA_GetProfileCoordScale failed:" + nRet.ToString());

                                    //printf("MV_STA_GetProfileCoordScale failed, errcode (%#x)!\r\n", nRet);
                                    //throw nRet;
                                }
                                else
                                {
                                    Util.writelogsss("MV_STA_GetProfileCoordScale Success:" + nRet.ToString());

                                    //printf("MV_STA_GetProfileCoordScale Success. len  x (%.02f) y (%.02f) z (%.02f) !\r\n", stProfileCoordScale.x, stProfileCoordScale.y, stProfileCoordScale.z);
                                }

                                stImginput.x_scale = stProfileCoordScale.x;
                                stImginput.y_scale = stProfileCoordScale.y;
                                stImginput.z_scale = stProfileCoordScale.z;
                            }
                            else if (MvStereoApp.STC_3D_Profile_CoordOffset == nMsgType)  //采样起始点的偏移
                            {
                                MvStereoApp.STC_PROFILE_COORDOFFSET stProfileCoordOffset = new MvStereoApp.STC_PROFILE_COORDOFFSET();
                                nRet = m_MyCamera.MV_STA_GetProfileCoordOffset_NET(ref DataObj, ref stProfileCoordOffset);
                                if (0 != nRet)
                                {
                                    Util.writelogsss("MV_STA_GetProfileCoordScale failed:" + nRet.ToString());

                                    //printf("MV_STA_GetProfileCoordOffset failed, errcode (%#x)!\r\n", nRet);
                                    //throw nRet;
                                }
                                else
                                {
                                    Util.writelogsss("MV_STA_GetProfileCoordScale Success:" + nRet.ToString());

                                    //printf("MV_STA_GetProfileCoordOffset Success. len  x (%d) y (%d) z (%d) !\r\n", stProfileCoordOffset.x, stProfileCoordOffset.y, stProfileCoordOffset.z);
                                }
                                stImginput.x_offset = stProfileCoordOffset.x;
                                stImginput.y_offset = stProfileCoordOffset.y;
                                stImginput.z_offset = stProfileCoordOffset.z;
                            }

                            else
                            {
                                // need support
                            }




                        }

                        m_SaveType = MvStereoApp.STC_IMAGE_FILE_TYPE.ImageFile_TIFF;
                        nRet = SaveImage();
                        if (MvStereoApp.MV_STA_OK != nRet)
                        {
                            //ShowErrorMsg("SaveImage failed!", 0);
                            Util.writelogsss("SaveImage failed!");

                            //return;
                        }


                        if (CamComplete != null)
                        {
                            CamComplete();
                        }
                        m_bGrabbing = false;




                        m_MyCamera.MV_STA_DestroyData_NET(pDataSet);
                        break;

                    }
                    else
                    {
                        Thread.Sleep(1);
                        // get no data
                    }
                }

            }
            catch
            {


            }
            
        }
        private Int32 SaveImage()
        {



            //Int32 nRet = MvStereoApp.MV_STA_OK;

            //m_SaveType = MvStereoApp.STC_IMAGE_FILE_TYPE.ImageFile_TIFF;
            //nRet = SaveImage();
            //if (MvStereoApp.MV_STA_OK != nRet)
            //{
            //    ShowErrorMsg("SaveImage failed!", 0);
            //    return;
            //}
            try
            {
                Int32 nRet = MvStereoApp.MV_STA_OK;





                if (!m_bGrabbing)
                {
                    //ShowErrorMsg("no start work!", 0);
                    return MvStereoApp.MV_STA_E_CALLORDER;
                }
                //Util.writelogsss("SaveImage m_bGrabbing!");

                //if (0 == m_stImageInfo.nFrameLen)
                //{
                //    //ShowErrorMsg("no data!", 0);
                //    return MvStereoApp.MV_STA_E_CALLORDER;
                //}


                Util.writelogsss("SaveImage nFrameLen!");

                if(cameraIndex==1)
                {
                    ////Camera.CameraManger.CameraFlag
                    //Camera.CameraManger.stImginput1 = stImginput;
                    ////HObject ho_Image;
                    //////HOperatorSet.GenEmptyObj(out ho_Image);
                    //////ho_Image.Dispose();

                    //////HOperatorSet.GenImage1(out ho_Image, "int2", stImginput1.nWidth, stImginput1.nHeight, stImginput1.range.ToInt64());
                    //////HOperatorSet.WriteImage(ho_Image, "tiff", 0, "E:/Image_0729-" + cameraIndex.ToString() + ".tif");

                    //Util.writelogsss("stImginput1.nWidth:" + Camera.CameraManger.stImginput1.nWidth.ToString());

                    //return 0;
                }
                else
                {
                    //Camera.CameraManger.stImginput2 = stImginput;
                    Thread.Sleep(130);

                    //HObject ho_Image;
                    //HOperatorSet.GenEmptyObj(out ho_Image);
                    //ho_Image.Dispose();
                    //Util.writelogsss("stImginput1--2.nWidth:" + Camera.CameraManger.stImginput1.nWidth.ToString());

                    ////HOperatorSet.GenImage1(out ho_Image, "int2", Camera.CameraManger.stImginput1.nWidth, Camera.CameraManger.stImginput1.nHeight, Camera.CameraManger.stImginput1.range.ToInt64());
                    ////HOperatorSet.WriteImage(ho_Image, "tiff", 0, "E:/Image_0729-1"+ ".tif");

                    ////ho_Image.Dispose();


                    ////HOperatorSet.GenImage1(out ho_Image, "int2", Camera.CameraManger.stImginput2.nWidth, Camera.CameraManger.stImginput2.nHeight, Camera.CameraManger.stImginput2.range.ToInt64());
                    ////HOperatorSet.WriteImage(ho_Image, "tiff", 0, "E:/Image_0729-" + cameraIndex.ToString() + ".tif");


                    //Util.writelogsss("stImginput2.nWidth:" + Camera.CameraManger.stImginput2.nWidth.ToString());


                    //int therm = MV_STA_RangeMosaic(ref Camera.CameraManger.stImginput2, ref Camera.CameraManger.stImginput1, ref stImgOUT);
                    //Util.writelogsss("MV_STA_RangeMosaic:"+ therm.ToString());
                    //Util.writelogsss("MV_STA_RangeMosaic-stImgOUT.nWidth:" + stImgOUT.nWidth.ToString());
                    //Util.writelogsss("MV_STA_RangeMosaic-stImgOUT.nHeight:" + stImgOUT.nHeight.ToString());


                }


                //MvStereoApp.STC_IMG_SAVE_TO_FILE_PARAM stSaveImage = new MvStereoApp.STC_IMG_SAVE_TO_FILE_PARAM();


                //if ((MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono8 == m_stImageInfo.enPixelType) ||
                //    (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16 == m_stImageInfo.enPixelType) ||
                //    (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C32 == m_stImageInfo.enPixelType) ||
                //    (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C16 == m_stImageInfo.enPixelType) ||
                //    (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_ABC16 == m_stImageInfo.enPixelType) ||
                //    (MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_ABC32 == m_stImageInfo.enPixelType))
                {
                    // 直接save
                    {

                        HObject ho_Image;
                        HObject ho_ImageConverted, ho_ImageScaled;
                        HObject ho_Region, ho_ImageScaled22;

                        // Initialize local and output iconic variables 
                        HOperatorSet.GenEmptyObj(out ho_ImageConverted);
                        HOperatorSet.GenEmptyObj(out ho_ImageScaled);
                        HOperatorSet.GenEmptyObj(out ho_Image);
                        HOperatorSet.GenEmptyObj(out ho_Region);
                        HOperatorSet.GenEmptyObj(out ho_ImageScaled22);


                        Util.writelogsss("3D扫描数据开始转换1");

                        //GCHandle hBuf = GCHandle.Alloc(m_pcDataBuf, GCHandleType.Pinned);
                        //IntPtr ptr = hBuf.AddrOfPinnedObject();
                        ho_Image.Dispose();

                        HOperatorSet.GenImage1(out ho_Image, "int2", stImginput.nWidth, stImginput.nHeight, stImginput.range.ToInt64());
                        //HOperatorSet.GenImage1(out ho_Image, "int2", m_stImageInfo.nWidth, m_stImageInfo.nHeight, ptr);


                        ho_ImageConverted.Dispose();
                        HOperatorSet.ConvertImageType(ho_Image, out ho_ImageConverted, "real");

                        //if (hBuf.IsAllocated)
                        //{
                        //    hBuf.Free();
                        //}

                        ho_ImageScaled22.Dispose();
                        HOperatorSet.ScaleImage(ho_ImageConverted, out ho_ImageScaled22, 0.001, 0);
                        ho_Region.Dispose();
                        HOperatorSet.Threshold(ho_ImageScaled22, out ho_Region, -10010, -2);
                        ho_ImageScaled.Dispose();
                        HOperatorSet.PaintRegion(ho_Region, ho_ImageScaled22, out ho_ImageScaled, -2, "fill");
                        ho_ImageScaled22.Dispose();
                        ho_ImageConverted.Dispose();

                        ////ho_ImageScaled = null;
                        //switch (m_stImageInfo.enPixelType)
                        //{
                        //    case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16:
                        //    case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C16:
                        //        {
                        //            Util.writelogsss("3D扫描数据开始转换1");

                        //            GCHandle hBuf = GCHandle.Alloc(m_pcDataBuf, GCHandleType.Pinned);
                        //            IntPtr ptr = hBuf.AddrOfPinnedObject();
                        //            ho_Image.Dispose();

                        //            HOperatorSet.GenImage1(out ho_Image, "int2", m_stImageInfo.nWidth, m_stImageInfo.nHeight, ptr.ToInt64());
                        //            //HOperatorSet.GenImage1(out ho_Image, "int2", m_stImageInfo.nWidth, m_stImageInfo.nHeight, ptr);


                        //            ho_ImageConverted.Dispose();
                        //            HOperatorSet.ConvertImageType(ho_Image, out ho_ImageConverted, "real");

                        //            if (hBuf.IsAllocated)
                        //            {
                        //                hBuf.Free();
                        //            }

                        //            ho_ImageScaled.Dispose();
                        //            HOperatorSet.ScaleImage(ho_ImageConverted, out ho_ImageScaled, 0.001, 0);
                        //            ho_ImageConverted.Dispose();

                        //            //DateTime dt2 = DateTime.Now;
                        //            //TimeSpan ts = dt2.Subtract(dt1);
                        //            //Console.WriteLine("haoshi{0}ms", ts.TotalMilliseconds);


                        //            //if (hBuf.IsAllocated)
                        //            //{
                        //            //    hBuf.Free();
                        //            //}
                        //        }
                        //        break;
                        //    case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C32:
                        //        {
                        //            Util.writelogsss("3D扫描数据开始转换2");

                        //            GCHandle hBuf = GCHandle.Alloc(m_pcDataBuf, GCHandleType.Pinned);
                        //            IntPtr ptr = hBuf.AddrOfPinnedObject();
                        //            HOperatorSet.GenImage1(out ho_Image, "int4", m_stImageInfo.nWidth, m_stImageInfo.nHeight, ptr);
                        //            ho_ImageConverted.Dispose();
                        //            HOperatorSet.ConvertImageType(ho_Image, out ho_ImageConverted, "real");
                        //            ho_ImageScaled.Dispose();
                        //            HOperatorSet.ScaleImage(ho_ImageConverted, out ho_ImageScaled, 0.001, 0);
                        //            ho_ImageConverted.Dispose();
                        //            if (hBuf.IsAllocated)
                        //            {
                        //                hBuf.Free();
                        //            }
                        //        }
                        //        break;
                        //    default:
                        //        break;
                        //}

                        if (null != ho_Image)
                        {
                            ho_Image.Dispose();
                            int count3D = thecommand - Command.拍照位置1;

                            Util.writelogsss("3D扫描数据发送:"+ cameraIndex.ToString());
                            HImage thehoimage = HObjectToHImage(ho_ImageScaled);
                            Util.writelogsss("HObjectToHImage");

                            //HImage theoutimage;
                            theoutimage = thehoimage;

                            //theoutimage = thehoimage.MirrorImage("column").CopyImage();

                            //if (count3D == 0)
                            //{
                            //    theoutimage = thehoimage;
                            //}
                            //else
                            //{
                            //    theoutimage = thehoimage.MirrorImage("row").CopyImage();
                            //}
                            HOperatorSet.WriteImage(theoutimage, "tiff", 0, "E:/Image_1029-" + cameraIndex.ToString() + ".tif");

                            TrigerImageEvent(this, new ImageEventArgs(thecommand, theoutimage, cameraIndex));
                            Util.writelogsss("3D相机图片事件已触发");

                            //theoutimage = new HImage("byte", 3300, 9000);




                            ////保存深度图
                            //string strtiffName = "./Halcon_Image_";
                            //strtiffName += m_stImageInfo.nFrameNum;
                            //strtiffName += ".tiff";

                            //HOperatorSet.WriteImage(ho_ImageScaled, "tiff", 0, strtiffName);

                            //HOperatorSet.WriteImage(ho_ImageScaled, "tiff", 0, strtiffName);
                            ho_ImageScaled.Dispose();
                            //ShowErrorMsg("Success save Halcon file!", 0);
                        }
                        else
                        {
                            //ShowErrorMsg("Not support save to Halcon file!", 0);
                            //g_bFinalIsOk = false;
                            theoutimage = new HImage("real", 3300, 9000);

                            TrigerImageEvent(this, new ImageEventArgs(thecommand, theoutimage, cameraIndex));

                            //MessageBox.Show("上传失败：" + ex.ToString());
                            Util.writelogsss("3d转换ho_Image为空");
                            return -99;

                        }




                        //Monitor.Exit(Lock);
                        return nRet;
                    }
                }

            }
            catch (Exception ex)
            {
                //g_bFinalIsOk = false;
                theoutimage = new HImage("real", 3300, 9000);

                TrigerImageEvent(this, new ImageEventArgs(thecommand, theoutimage, 1));

                //MessageBox.Show("上传失败：" + ex.ToString());
                Util.writelogsss("3d转换失败：" + ex.ToString());
                return -99;

                //SetNotifyMessage(ex.ToString());
            }



        }
        private HImage HObjectToHImage(HObject obj)
        {
            HImage img = new HImage();
            HTuple pointer, type, width, height;
            HOperatorSet.GetImagePointer1(obj, out pointer, out type, out width, out height);
            img.GenImage1(type, width, height, pointer);
            return img;
        }

        private void DepthImageProc()
        {
            //DateTime dt1 = DateTime.Now;
            HObject ho_Image = null;
            HObject ho_ImageConverted, ho_ImageScaled;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageConverted);
            HOperatorSet.GenEmptyObj(out ho_ImageScaled);

            switch (m_stImageInfo.enPixelType)
            {
                case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Mono16:
                case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C16:
                    {
                        GCHandle hBuf = GCHandle.Alloc(m_pcDataBuf, GCHandleType.Pinned);
                        IntPtr ptr = hBuf.AddrOfPinnedObject();
                        HOperatorSet.GenImage1(out ho_Image, "int2", m_stImageInfo.nWidth, m_stImageInfo.nHeight, ptr.ToInt64());

                        ho_ImageConverted.Dispose();
                        HOperatorSet.ConvertImageType(ho_Image, out ho_ImageConverted, "real");
                        ho_ImageScaled.Dispose();
                        HOperatorSet.ScaleImage(ho_ImageConverted, out ho_ImageScaled, 0.001, 0);
                        ho_ImageConverted.Dispose();

                        //DateTime dt2 = DateTime.Now;
                        //TimeSpan ts = dt2.Subtract(dt1);
                        //Console.WriteLine("haoshi{0}ms", ts.TotalMilliseconds);
                        if (hBuf.IsAllocated)
                        {
                            hBuf.Free();
                        }
                    }
                    break;
                case MvStereoApp.MvStereoAppGvspPixelType.STC_PixelType_Gvsp_Coord3D_C32:
                    {
                        GCHandle hBuf = GCHandle.Alloc(m_pcDataBuf, GCHandleType.Pinned);
                        IntPtr ptr = hBuf.AddrOfPinnedObject();
                        HOperatorSet.GenImage1(out ho_Image, "int4", m_stImageInfo.nWidth, m_stImageInfo.nHeight, ptr.ToInt64());

                        if (hBuf.IsAllocated)
                        {
                            hBuf.Free();
                        }
                    }
                    break;
                default:
                    break;
            }

            if (null != ho_Image)
            {
                //保存深度图
                string strtiffName = "./Halcon_Image_";
                strtiffName += m_stImageInfo.nFrameNum;
                strtiffName += ".tiff";
                HOperatorSet.WriteImage(ho_ImageScaled, "tiff", 0, strtiffName);
                ho_ImageScaled.Dispose();
                //ShowErrorMsg("Success save Halcon file!", 0);
            }
            else
            {
                //ShowErrorMsg("Not support save to Halcon file!", 0);
            }

            return;
        }

        private void SaveImage(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO pFrameInfo, IntPtr pUser)
        {
            try
            {
                if (ignoreImage)
                {
                    return;
                }
                // Reduce the number of displayed images to a reasonable amount if the camera is acquiring images very fast.
                if (!stopWatch.IsRunning || stopWatch.ElapsedMilliseconds > 33)
                {
                    stopWatch.Restart();

                    //if (hPylonImage != null && hPylonImage.IsInitialized())
                    //{
                    //    hPylonImage.Dispose();
                    //}
                    hPylonImage = new HImage();
                    if (pFrameInfo.enPixelType == MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono8)
                    {
                        hPylonImage.GenImage1("byte", pFrameInfo.nWidth, pFrameInfo.nHeight, pData);
                    }
                    else if (pFrameInfo.enPixelType == MyCamera.MvGvspPixelType.PixelType_Gvsp_RGB8_Packed)
                    {
                        hPylonImage.GenImageInterleaved(pData,
                        "rgb",
                         pFrameInfo.nWidth, pFrameInfo.nHeight,
                        -1, "byte",
                        pFrameInfo.nWidth, pFrameInfo.nHeight,
                        0, 0, -1, 0);
                    }
                    else
                    {
                        Util.Notify(string.Format("相机{0}编码格式不正确,当前格式{1}", cameraIndex, pFrameInfo.enPixelType));
                    }
                    //帧率统计增加
                    fps.IncreaseFrameNum();
                    if (hPylonImage != null && hPylonImage.IsInitialized())
                    {
                        //imageResetEvent.Set();
                        HImage imgTmp = RotateImage(hPylonImage);
                        hPylonImage.Dispose();
                        hPylonImage = imgTmp;
                        imageResetEvent.Set();
                        TrigerImageEvent(this, new ImageEventArgs(Command, hPylonImage, cameraIndex));
                        //if (Command != Command.Video)
                        //{
                        //    Command = Command.None;
                        //}
                    }
                    else
                    {
                        Util.Notify(string.Format("相机{0}图像数据为空", cameraIndex));
                    }
                }

            }
            catch (System.ArgumentException ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify(string.Format("相机{0}图像数据包丢失", cameraIndex));
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify(string.Format("相机{0}图像数据返回出现异常", cameraIndex));
            }
        }

        protected override void GetCameraSettingData()
        {
            try
            {
                //long max, min, cur;

                float fGain = 0;
                m_pOperator.GetFloatValue("Gain", ref fGain);

                gainMin = 0;
                gainMax = 17;
                gainCur = fGain;
                gainUnit = "db";

                shuterUnit = "us";

                float fExposure = 0;
                m_pOperator.GetFloatValue("ExposureTime", ref fExposure);
                shuterMin = 20;
                shuterMax = 1000000;
                shuterCur = (long)fExposure;


                float fTriggerDelay = 0;
                m_pOperator.GetFloatValue("TriggerDelay", ref fTriggerDelay);
                triggerDelayAbsMin = 0;
                triggerDelayAbsMax = 1000;
                triggerDelayAbs = fTriggerDelay;

                lineDebouncerTimeAbsMin = 0;
                lineDebouncerTimeAbsMax = 5000;
                lineDebouncerTimeAbs = 0;

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("相机设置信息获取异常");
            }
        }

        public override void SetExtTrigger()
        {
            try
            {
                //int ret = 1;
                // ret= m_pOperator.SetEnumValue("TriggerSelector", 0);//0 ：AcquisitionStart
                //// if (ret==0)
                // {
                //     ret = m_pOperator.SetEnumValue("TriggerSelector", 3);//3：FrameStart
                //     if (ret==0)
                //     {
                //         m_pOperator.SetEnumValue("TriggerSelector", 0);//0 ：AcquisitionStart
                //         m_pOperator.SetEnumValue("TriggerMode", 0);//0：Off 

                //         m_pOperator.SetEnumValue("TriggerSelector", 3);//3：FrameStart
                //         m_pOperator.SetEnumValue("TriggerMode", 1);//1：On

                //         //触发源选择:0 - Line0;
                //         //           1 - Line1;
                //         //           2 - Line2;
                //         //           3 - Line3;
                //         //           4 - Counter;
                //         //           7 - Software;
                //         m_pOperator.SetEnumValue("TriggerSource", 1);

                //     }
                //     else
                //     {
                //       //  m_pOperator.SetEnumValue("TriggerSelector", 0);//0 ：AcquisitionStart

                //         m_pOperator.SetEnumValue("TriggerMode", 1);//1：On
                //         m_pOperator.SetEnumValue("TriggerSource", 1);
                //        // m_pOperator.StartGrabbing();


                //     }
                // }
                m_pOperator.SetEnumValue("TriggerMode", 1);
                //触发源选择:0 - Line0;
                //           1 - Line1;
                //           2 - Line2;
                //           3 - Line3;
                //           4 - Counter;
                //           7 - Software;
                m_pOperator.SetEnumValue("TriggerSource", 0);

                //m_pOperator.SetEnumValue("TriggerMode", 1);
                //m_pOperator.SetEnumValue("TriggerSource", 1);


                m_pOperator.SetEnumValue("ExposureAuto", 0);

                m_pOperator.SetFloatValue("TriggerDelay", (float)triggerDelayAbs);
                m_pOperator.SetIntValue("LineDebouncerTime", (uint)LineDebouncerTimeAbs);
                Command = Command.Test;
                IsExtTrigger = true;
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("相机外触发设置异常");
            }
        }
        /// <summary>
        /// 信号输出,已经在task中运行
        /// </summary>
        public override void Output()
        {
            if (IOSerial.Instance.Rs232Param.Use == false)
            {
                Task.Run(() =>
                {
                    lock (lockobj1)
                    {
                        int nRet;
                        nRet = m_pOperator.SetEnumValue("LineSelector", 1);
                        if (nRet != CameraOperator.CO_OK)
                        {
                            Util.Notify("LineSelector异常");
                        }
                        nRet = m_pOperator.SetEnumValue("LineMode", 8);
                        if (nRet != CameraOperator.CO_OK)
                        {
                            Util.Notify("LineMode异常");
                        }
                        nRet = m_pOperator.SetBoolValue("LineInverter", true);
                        if (nRet != CameraOperator.CO_OK)
                        {
                            Util.Notify("LineInverter异常");
                        }
                        Thread.Sleep((int)outLineTime);
                        nRet = m_pOperator.SetBoolValue("LineInverter", false);
                        if (nRet != CameraOperator.CO_OK)
                        {
                            Util.Notify("LineInverter异常");
                        }
                        // g_camera.Parameters[PLCamera.LineSelector].TrySetValue(PLCamera.LineSelector.Line1);
                        //m_pOperator.SetEnumValue("LineSelector", 1);
                        //g_camera.Parameters[PLCamera.LineSource].TrySetValue(PLCamera.LineSource.UserOutput);
                        //g_camera.Parameters[PLCamera.UserOutputValue].TrySetValue(true);
                        //Thread.Sleep((int)outLineTime);
                        //g_camera.Parameters[PLCamera.UserOutputValue].TrySetValue(false);
                        //g_camera.Parameters[PLCamera.timer].TrySetValue(PLCamera.LineSource.Timer1Active.);
                        Util.Notify("海康相机报警输出完成");
                    }
                });
            }

            else
            {
                Task.Run(() =>
                {
                    lock (lockobj2)
                    {
                        try
                        {
                            IOSerial.Instance.WriteDataToSerial("#sw1n");
                            IOSerial.Instance.WriteDataToSerial("#sw2n");
                            IOSerial.Instance.WriteDataToSerial("#sw3n");
                            Thread.Sleep((int)outLineTime);
                            IOSerial.Instance.WriteDataToSerial("#sw1f");
                            IOSerial.Instance.WriteDataToSerial("#sw2f");
                            IOSerial.Instance.WriteDataToSerial("#sw3f");

                            Util.Notify("串口io报警输出完成");
                        }
                        catch (Exception ex)
                        {
                            Util.writelogsss(ex.Message);
                            Util.Notify("串口io通信失败");
                        }
                    }
                });
            }
        }
    }
}
