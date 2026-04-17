using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.Common;

namespace Yoga.Camera
{
   public class GigeCamera : CameraBase
    {
        private Stopwatch stopWatch = new Stopwatch();
        private HTuple acqHandle;
        public override double GainCur
        {
            get
            {
                throw new NotImplementedException();
            }

            set
            {
                ; ;
            }
        }

        public override long ShuterCur
        {
            get
            {
                throw new NotImplementedException();
            }

            set
            {
                ;
            }
        }
        public GigeCamera(HTuple acqHandle, int index)
        {
            this.acqHandle = acqHandle;
            this.cameraIndex = index;
        }
        public override void Close()
        {
            try
            {
                IsLink = false;


                // Reset the stopwatch.
                stopWatch.Reset();
                HOperatorSet.CloseFramegrabber(acqHandle);

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("相机关闭异常");
            }
        }

        public override void ContinuousShot()
        {
            if (acqHandle == null )
            {
                return;
            }
            try
            {
                Command = Command.Video;
                IsContinuousShot = true;
                Task.Run(()=>
                {
                    while (IsContinuousShot == true)
                    {
                        GenImage();
                    }
                });
                
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("相机连续采集开始异常");
            }
        }

        private void GenImage()
        {
            try
            {
                HObject img = new HImage();
                HOperatorSet.GrabImage(out img, acqHandle);

                hPylonImage = img as HImage;

                //帧率统计增加
                fps.IncreaseFrameNum();
                if (hPylonImage != null && hPylonImage.IsInitialized())
                {

                    HImage imgTmp = RotateImage(hPylonImage);
                    hPylonImage.Dispose();
                    hPylonImage = imgTmp;
                    imageResetEvent.Set();
                    TrigerImageEvent(this, new ImageEventArgs(Command, hPylonImage, cameraIndex));
                }
                else
                {
                    Util.Notify(string.Format("相机{0}图像数据为空", cameraIndex));
                }
            }
            catch(Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify(string.Format("相机{0}图像采集异常", cameraIndex));

            }
        }

        public override void ContinuousShotStop()
        {
            try
            {
                // Set an enum parameter.
                if (acqHandle == null)
                {
                    return;
                }

                IsContinuousShot = false;
                IsExtTrigger = false;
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
                if (IsContinuousShot || IsExtTrigger)
                {
                    ContinuousShotStop();
                }
                Command = command;
                GenImage();
            }
            catch
            {
                IsLink = false;
                Util.Notify("相机软触发异常");
            }
        }

        public override bool Open()
        {
            GetCameraSettingData();
            IsLink = true;
            return true;
        }

        public override void Output()
        {
            throw new NotImplementedException();
        }

        public override void SetExtTrigger()
        {
            throw new NotImplementedException();
        }

        protected override void GetCameraSettingData()
        {
            try
            {
                //long max, min, cur;

                HTuple fGainRange = 0;
                HOperatorSet.GetFramegrabberParam(acqHandle, "GainRaw_range",out fGainRange);
                gainMin = fGainRange[0];
                gainMax = fGainRange[1];
                gainCur = fGainRange[3];
                gainUnit = "db";

                shuterUnit = "us";

                HTuple exposureRange = 0;
                HOperatorSet.GetFramegrabberParam(acqHandle, "ExposureTimeAbs_range", out exposureRange);

                shuterMin =(long) exposureRange[0].D;
                shuterMax = (long)exposureRange[1].D;
                shuterCur = (long)exposureRange[3].D;


                HTuple fTriggerDelayRange ;
                HOperatorSet.GetFramegrabberParam(acqHandle, "TriggerDelayAbs_range", out fTriggerDelayRange);
                triggerDelayAbsMin = fTriggerDelayRange[0];
                triggerDelayAbsMax = fTriggerDelayRange[1];
                triggerDelayAbs = fTriggerDelayRange[3];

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
    }
}
