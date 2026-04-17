//using Basler.Pylon;
using DeviceSource;
using MvCamCtrl.NET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Yoga.Common;
using MVSDK;
using CameraHandle = System.Int32;
using HalconDotNet;
using MvStereoAppSDKNet;



namespace Yoga.Camera
{
    public static class CameraManger
    {
        static Dictionary<int, CameraBase> cameraDic;

        public static event EventHandler<EventArgs> CameraInitFinishEvent;
        /// <summary>
        /// 相机类型标记,0 巴士乐  1 海康 2 avt 3 迈徳威视
        /// </summary>
        public static int CameraFlag = 1;

        public static STC_RANGE stImginput1;
        public static STC_RANGE stImginput2;

        /// <summary>
        /// 相机类型标记,0 基恩士  1 深视智能 2 avt 3 迈徳威视
        /// </summary>
        public static int Camera3DFlag = 1;

        public static Dictionary<int, CameraBase> CameraDic
        {
            get
            {
                if (cameraDic == null)
                {
                    cameraDic = new Dictionary<int, CameraBase>();
                }
                return cameraDic;
            }

            set
            {
                cameraDic = value;
            }
        }

        public static bool Open()
        {
          
            try
            {
                int cameraCount = 0;

                if (Camera3DFlag == 1)
                {
                    #region 深视智能相机遍历枚举

                    //======================检测3D线扫相机是否连接成功，如果连接失败，重连3次============
                    string LaserModel = "";
                    //连接3D相机

                    
                    string  id3d = "1";
                    int key;

                    if (int.TryParse(id3d, out key))
                    {
                        CameraController laser = new CameraController(1);                      //3D相机

                        if (CameraDic.Keys.Contains(key) == false)
                        {
                            //CameraOperator m_pOperator = new CameraOperator();
                            //打开设备
                            if (laser.ConnectCamera(ref LaserModel))
                            {
                                Util.Notify("3D相机连接成功，相机型号为：" + LaserModel);
                                CameraDic.Add(key, laser);
                                cameraCount++;
                                //Global.Log.Write("3D相机连接成功，相机型号为：" + LaserModel);
                            }
                            else
                            {
                                for (int i = 0; i < 2; i++)
                                {
                                    Thread.Sleep(200);
                                    if (laser.ConnectCamera(ref LaserModel))
                                    {
                                        Util.Notify("3D相机连接" + (i + 1).ToString() + "次成功，相机型号为：" + LaserModel);

                                        break;
                                    }
                                }
                                if (!laser.Connected)
                                {
                                    Util.Notify("3D相机连接失败，请检查3D相机通讯状态......");

                                    //Global.Log.Write("3D相机连接失败，请检查3D相机通讯状态......");
                                    //Interaction.MsgBox("3D相机连接失败,请检查相机电源及以太网连接，然后重启程序........");
                                }
                            }
                            //Util.Notify("打开相机");

                        }
                    }
                    else
                    {
                        Util.Notify("3D相机ID未设置");
                    }



                    //id3d = "2";
                    ////int key;

                    //if (int.TryParse(id3d, out key))
                    //{
                    //    CameraController laser = new CameraController(2);                      //3D相机

                    //    if (CameraDic.Keys.Contains(key) == false)
                    //    {
                    //        //CameraOperator m_pOperator = new CameraOperator();
                    //        //打开设备
                    //        if (laser.ConnectCamera(ref LaserModel))
                    //        {
                    //            Util.Notify("3D相机连接成功，相机型号为：" + LaserModel);
                    //            CameraDic.Add(key, laser);
                    //            cameraCount++;
                    //            //Global.Log.Write("3D相机连接成功，相机型号为：" + LaserModel);
                    //        }
                    //        else
                    //        {
                    //            for (int i = 0; i < 2; i++)
                    //            {
                    //                Thread.Sleep(200);
                    //                if (laser.ConnectCamera(ref LaserModel))
                    //                {
                    //                    Util.Notify("3D相机连接" + (i + 1).ToString() + "次成功，相机型号为：" + LaserModel);

                    //                    break;
                    //                }
                    //            }
                    //            if (!laser.Connected)
                    //            {
                    //                Util.Notify("3D相机连接失败，请检查3D相机通讯状态......");

                    //                //Global.Log.Write("3D相机连接失败，请检查3D相机通讯状态......");
                    //                //Interaction.MsgBox("3D相机连接失败,请检查相机电源及以太网连接，然后重启程序........");
                    //            }
                    //        }
                    //        //Util.Notify("打开相机");

                    //    }
                    //}
                    //else
                    //{
                    //    Util.Notify("3D相机ID未设置");
                    //}

                    #endregion
                }//深视
                




                if (CameraFlag == -1)
                {
                    HTuple info, deviceList;
                    HOperatorSet.InfoFramegrabber("GigEVision", "device", out info, out deviceList);
                    if (deviceList.Length>0)
                    {
                        for (int i = 0; i < deviceList.Length; i++)
                        {
                            HTuple acqHandle;
                            HOperatorSet.OpenFramegrabber("GigEVision", 0, 0, 0, 0, 0, 0,
                                "default", -1, "default", -1, "false", "default", deviceList[i], 0, -1, out acqHandle);
                            HTuple name;
                            HOperatorSet.GetFramegrabberParam(acqHandle, "DeviceUserID", out name);
                            int id;
                            if (int.TryParse(name.S, out id)&& CameraDic.Keys.Contains(id) == false)
                            {
 
                                    CameraDic.Add(id, new GigeCamera(acqHandle, id));
                                    cameraCount++;
                            }
                            else
                            {
                                HOperatorSet.CloseFramegrabber(acqHandle);
                                Util.Notify("相机ID未设置");
                            }

                        }
                    }
                }
                else if(CameraFlag == 0)
                {
                    //#region basler相机遍历查询

                    //List<ICameraInfo> g_allCameras = CameraFinder.Enumerate();

                    //if (g_allCameras.Count > 0)
                    //{
                    //    for (int i = 0; i < g_allCameras.Count; i++)
                    //    {
                    //        Basler.Pylon.Camera g_camera = new Basler.Pylon.Camera(g_allCameras[i]);
                    //        if (true == g_camera.IsOpen)
                    //            g_camera.Close();

                    //        g_camera.Open();
                    //        string id = g_camera.Parameters[PLCamera.DeviceUserID].GetValue();
                    //        int id1;
                    //        if (int.TryParse(id, out id1))
                    //        {
                    //            if (CameraDic.Keys.Contains(id1) == false)
                    //            {
                    //                CameraDic.Add(id1, new BaslerCamera(g_camera, id1));
                    //                cameraCount++;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            Util.Notify("相机ID未设置");
                    //        }
                    //    }
                    //}

                    //#endregion
                }//巴斯勒
                else if (CameraFlag == 1)
                {
                    #region 海康相机遍历枚举
                    MyCamera.MV_CC_DEVICE_INFO_LIST m_pDeviceList = new MyCamera.MV_CC_DEVICE_INFO_LIST();
                    int nRet;


                    nRet = CameraOperator.EnumDevices(MyCamera.MV_GIGE_DEVICE | MyCamera.MV_USB_DEVICE, ref m_pDeviceList);
                    if (0 == nRet && m_pDeviceList.nDeviceNum > 0)
                    {

                        Util.writelogsss("2d相机数量：" + m_pDeviceList.nDeviceNum);

                        for (int i = 0; i < m_pDeviceList.nDeviceNum; i++)
                        {

                            //Util.writelogsss("绑定-str11-AES256_Encrypt(str1, a7x3qsz12edc45tgfrbi67yhnmju89i9)--");
                            //m_pDeviceList.pDeviceInfo[i].
                            MyCamera.MV_CC_DEVICE_INFO device =
                        (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_pDeviceList.pDeviceInfo[i],
                                                                  typeof(MyCamera.MV_CC_DEVICE_INFO));

                            if (device.nTLayerType == MyCamera.MV_GIGE_DEVICE)
                            {
                                IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stGigEInfo, 0);
                                MyCamera.MV_GIGE_DEVICE_INFO gigeInfo = (MyCamera.MV_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_GIGE_DEVICE_INFO));

                                int key;
                                Util.writelogsss("2d相机："+gigeInfo.chUserDefinedName);

                                if (int.TryParse(gigeInfo.chUserDefinedName, out key))
                                {
                                    if (CameraDic.Keys.Contains(key) == false && key < 3)
                                    {
                                        CameraOperator m_pOperator = new CameraOperator();
                                        //打开设备
                                        Util.writelogsss("2d相机：" + gigeInfo.chSerialNumber);

                                        nRet = m_pOperator.Open(ref device);
                                        //Util.Notify("打开相机");
                                        if (MyCamera.MV_OK == nRet)
                                        {
                                            CameraDic.Add(key, new HikvisionCamera(m_pOperator, key));
                                            cameraCount++;
                                            Util.writelogsss("2d相机打开成功");

                                        }
                                    }
                                }
                                else
                                {
                                    Util.Notify("相机ID未设置");
                                }
                            }
                            else if (device.nTLayerType == MyCamera.MV_USB_DEVICE)
                            {
                                IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stUsb3VInfo, 0);
                                MyCamera.MV_USB3_DEVICE_INFO usbInfo = (MyCamera.MV_USB3_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_USB3_DEVICE_INFO));

                                int key;

                                if (int.TryParse(usbInfo.chUserDefinedName, out key))
                                {
                                    if (CameraDic.Keys.Contains(key) == false)
                                    {
                                        CameraOperator m_pOperator = new CameraOperator();
                                        //打开设备
                                        nRet = m_pOperator.Open(ref device);
                                        if (MyCamera.MV_OK == nRet)
                                        {
                                            CameraDic.Add(key, new HikvisionCamera(m_pOperator, key));
                                            cameraCount++;
                                        }
                                    }
                                    else
                                    {
                                        Util.Notify("相机ID未设置");
                                    }
                                }
                            }
                        }
                    }

                    #endregion
                }//海康
                
                else if (CameraFlag == 2)
                {
                    #region 迈徳威视相机遍历枚举

                    CameraSdkStatus status;
                    tSdkCameraDevInfo[] tCameraDevInfoList;

                    status = MvApi.CameraEnumerateDevice(out tCameraDevInfoList);
                    if (status == CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                    {
                        if (tCameraDevInfoList != null&& tCameraDevInfoList.Count()>0)//此时iCameraCounts返回了实际连接的相机个数。如果大于1，则初始化第一个相机
                        {
                            for (int i = 0; i < tCameraDevInfoList.Count(); i++)
                            {
                                IntPtr m_Grabber;
                                if (MvApi.CameraGrabber_Create(out m_Grabber, ref tCameraDevInfoList[i]) == CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                                {
                                    CameraHandle m_hCamera = 0;             // 句柄
                                    MvApi.CameraGrabber_GetCameraHandle(m_Grabber, out m_hCamera);
                                    byte[] pName = new byte[255];
                                    MvApi.CameraGetFriendlyName(m_hCamera, pName);
                                    string str = System.Text.Encoding.ASCII.GetString(pName).Substring(0,1);
                                   
                                    int key = -1;

                                    if (int.TryParse(str,out key) && CameraDic.Keys.Contains(key) == false)
                                    {
                                        CameraDic.Add(key, new MindCamera(m_hCamera,m_Grabber, key));
                                        cameraCount++;
                                    }
                                    else
                                    {
                                        Util.Notify("相机ID未设置");
                                    }
                                }
                            }                          
                        }
                    }

                    #endregion
                }//迈徳威视-测试连续采集可以

                if (Camera3DFlag == 2)
                {
                    #region 海康3D相机遍历枚举
                    MvStereoApp.MV_STEREOCAM_NET_INFO_LIST m_stDeviceList = new MvStereoApp.MV_STEREOCAM_NET_INFO_LIST();
                    int nRet = MvStereoApp.MV_STA_EnumStereoCam_NET(ref m_stDeviceList);
                    Util.writelogsss("3D相机数量：" + m_stDeviceList.nDeviceNum.ToString());

                    //if (null == m_Camera)
                    //{
                    //    m_MyCamera = new MvStereoApp();
                    //    if (null == m_MyCamera)
                    //    {
                    //        return 111;
                    //    }
                    //}

                    if (0 == nRet)
                    {
                        //b_Connect = true;
                        for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
                        {
                            //int iii = 0;
                            //if (i == 0)
                            //{
                            //    iii = 1;
                            //}
                            //else
                            //{
                            //    iii = 0;
                            //}
                            MvStereoApp.MV_STEREOCAM_NET_INFO device1 = (MvStereoApp.MV_STEREOCAM_NET_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MvStereoApp.MV_STEREOCAM_NET_INFO));
                            // ch:打开设备 | en:Open device
                            string stModelName = System.Text.Encoding.UTF8.GetString(device1.chModelName);
                            string stSerialName = System.Text.Encoding.UTF8.GetString(device1.chSerialNumber);
                            
                            Util.writelogsss("3D相机型号：" + stModelName + "  " + stSerialName);
                            
                            MvStereoApp m_Camera = new MvStereoApp();
                            nRet = m_Camera.MV_STA_CreateHandleByCameraInfo_NET(ref device1);
                            //nRet = m_Camera.MV_STA_CreateHandleByMacAddr_NET(ref device1);

                            int key;
                            string thechUserDefinedName = System.Text.Encoding.UTF8.GetString(device1.chUserDefinedName);
                            Util.writelogsss("3d相机：" + thechUserDefinedName);

                            if (int.TryParse(thechUserDefinedName, out key))
                            {
                                Hik3DCamera hklaser = new Hik3DCamera(m_Camera, key);                      //3D相机
                                if (MvStereoApp.MV_STA_OK == nRet)
                                {
                                    if (hklaser.Open())
                                    {
                                        Util.Notify("3D相机连接成功");
                                        Util.writelogsss("3D相机连接成功 hklaser.Open");

                                        CameraDic.Add(key, hklaser);
                                        cameraCount++;
                                    }
                                    else
                                    {
                                        Util.Notify("3D相机连接失败，请检查3D相机通讯状态......");
                                        Util.writelogsss("3D相机连接失败，请检查3D相机通讯状态......");

                                    }

                                }
                                Thread.Sleep(1000);
                            }
                            else
                            {
                                Util.Notify("相机ID未设置");
                                Util.writelogsss("相机ID未设置");
                            }
                            


                        }

                    }




                    //Hik3DCamera hklaser = new Hik3DCamera(1);                      //3D相机

                    ////======================检测3D线扫相机是否连接成功，如果连接失败，重连3次============
                    //string LaserModel = "";
                    ////连接3D相机


                    //string id3d = "1";
                    //int key;

                    //if (int.TryParse(id3d, out key))
                    //{
                    //    if (CameraDic.Keys.Contains(key) == false)
                    //    {
                    //        //CameraOperator m_pOperator = new CameraOperator();
                    //        //打开设备
                    //        if (hklaser.ConnectCamera() == 0)
                    //        {
                    //            Util.Notify("3D相机连接成功");
                    //            Util.writelogsss("3D相机连接成功：");

                    //            CameraDic.Add(key, hklaser);
                    //            cameraCount++;
                    //            //Global.Log.Write("3D相机连接成功，相机型号为：" + LaserModel);
                    //        }
                    //        else
                    //        {
                    //            for (int i = 0; i < 2; i++)
                    //            {
                    //                Thread.Sleep(200);
                    //                if (hklaser.ConnectCamera() == 0)
                    //                {
                    //                    Util.Notify("3D相机连接" + (i + 1).ToString() + "次成功");

                    //                    break;
                    //                }
                    //            }
                    //            if (!hklaser.Connected)
                    //            {
                    //                Util.Notify("3D相机连接失败，请检查3D相机通讯状态......");

                    //                //Global.Log.Write("3D相机连接失败，请检查3D相机通讯状态......");
                    //                //Interaction.MsgBox("3D相机连接失败,请检查相机电源及以太网连接，然后重启程序........");
                    //            }
                    //        }
                    //        //Util.Notify("打开相机");

                    //    }
                    //}
                    //else
                    //{
                    //    Util.Notify("3D相机ID未设置");
                    //}

                    #endregion
                }
                if (cameraCount == 0)
                {
                    Util.Notify("无相机连接");
                }
                //打开相机
                foreach (var item in CameraDic.Values)
                {
                    item.Open();
                    Thread.Sleep(30);
                }

                if (CameraInitFinishEvent != null)
                {
                    CameraInitFinishEvent(null, null);
                }
                //else
                //{
                //    Util.Notify("无相机连接");
                //    return false;
                //}
            }
            catch (Exception ex)
            {
                Util.WriteLog(typeof(CameraManger), ex);
                Util.Notify("相机打开出现异常");
                Close();
                return false;
            }
            return true;
        }

        public static void Close()
        {
            foreach (var item in CameraDic.Values)
            {
                try
                {
                    item.Close();
                }
                catch (Exception ex)
                {
                    Util.WriteLog(typeof(CameraManger), ex);
                    Util.Notify("相机关闭出现异常");
                }
            }
            CameraDic = new Dictionary<int, CameraBase>();
        }
    }
}
