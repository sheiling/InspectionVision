using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;
using Yoga.Tools.Matching;

namespace Yoga.Tools.DynThreshold
{
    [Serializable]
    public class DynThresholdTool : ToolBase, IToolEnable, IToolRun
    {
        private static string toolType = "脏污检测";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;


        private int maskWidth = 20;
        private int maskHeight = 20;
        private int offset = 5;
        private string lightDark = "not_equal";

        private double openingRadius = 0;
        private double closingRadius = 0;
        private double leastArea = 0;
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }
        private ROIController roiController = new ROIController();
        public int MaskWidth
        {
            get
            {
                return maskWidth;
            }

            set
            {
                int dat = value;
                if (dat > 501)
                {
                    dat = 501;
                }
                if (dat<1)
                {
                    dat = 1;
                }
                maskWidth = dat;
            }
        }

        /// <summary>
        /// 模板图像上的要检查的区域region
        /// </summary>
        private HRegion modelRegion = new HRegion();
        [NonSerialized]
        private HRegion modelRegionShow = new HRegion();
        [NonSerialized]
        private HRegion errRegion;
        [NonSerialized]
        /// <summary>
        /// 模板匹配助手
        /// </summary>
        private IMatching matchingTool;
        public int MaskHeight
        {
            get
            {
                return maskHeight;
            }

            set
            {
                int dat = value;
                if (dat > 501)
                {
                    dat = 501;
                }
                if (dat < 1)
                {
                    dat = 1;
                }
                maskHeight = dat;
            }
        }

        public int Offset
        {
            get
            {
                return offset;
            }

            set
            {
                offset = value;
            }
        }

        public string LightDark
        {
            get
            {
                return lightDark;
            }

            set
            {
                lightDark = value;
            }
        }

        public double OpeningRadius
        {
            get
            {
                if (openingRadius==0)
                {
                    openingRadius = 0.5;
                }
                return openingRadius;
            }

            set
            {
                double dat = value;
                if (dat<0.5)
                {
                    dat = 0.5;
                }
                openingRadius = dat;
            }
        }
        public ROIController ROIController
        {
            get
            {
                if (roiController==null)
                {
                    roiController = new ROIController();
                }
                return roiController;
            }

            set
            {
                roiController = value;
            }
        }
        public double ClosingRadius
        {
            get
            {
                if (closingRadius==0)
                {
                    closingRadius = 0.5;
                }
                return closingRadius;
            }

            set
            {
                double dat = value;
                if (dat < 0.5)
                {
                    dat = 0.5;
                }
                closingRadius = dat;
            }
        }
        /// <summary>
        /// 模板图像上的要检查的区域region
        /// </summary>
        public HRegion ModelRegion
        {
            get
            {
                return modelRegion;
            }

            set
            {
                modelRegion = value;
            }
        }

        public IMatching MatchingTool
        {
            get
            {
                return matchingTool;
            }

            set
            {
                matchingTool = value;
            }
        }

        public double LeastArea
        {
            get
            {
                return leastArea;
            }

            set
            {
                leastArea = value;
            }
        }

        public DynThresholdTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new DynThresholdToolUnit(this);
            }

            return settingUnit;
        }
        public override string GetToolType()
        {
            return toolType;
        }

        public override void Run(HImage image)
        {
            base.Run(image);
           // GC.Collect();
            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);
            if (Enable == false)
            {
                IsOk = true;
                return;
            }
            base.TestImage = image;
            HImage imgReduce;
            //HImage testImageCrop;
            if (mat2dManger.UseMat2D)
            {
                if (matchingTool == null)
                {
                    matchingTool = mat2dManger.MatchingTool;
                }
                HHomMat2D mat2d;
                mat2d = matchingTool.TestimageToRefImage();
                if (mat2d==null)
                {
                    ExceptionText = "映射矩阵建立失败"; 
                    return;
                }
                HImage testImageAffine = testImage.AffineTransImage(mat2d, "constant", "false");
                if (modelRegion == null)
                {
                    ExceptionText = "模板区域未建立";
                    return;
                }
                imgReduce = testImageAffine.ReduceDomain(modelRegion);
                testImageAffine.Dispose();
            }
            else
            {
                if (modelRegion == null)
                {
                    ExceptionText = "模板区域未建立";
                    return;
                }
                imgReduce = image.ReduceDomain(modelRegion);
                //testImageAffine.Dispose();
            }
            //testImageCrop = imgReduce.CropDomain();
            //testImageCrop = imgReduce.CopyImage();

            int max = Math.Max(MaskWidth, maskHeight);
            if (max<1)
            {
                max = 1;
            }
            HImage expandImg = imgReduce.ExpandDomainGray(max);
            HImage meanImgMax= expandImg.MeanImage(MaskWidth, maskHeight);
            expandImg.Dispose();
            HImage meanImg = meanImgMax.ReduceDomain(modelRegion);
            meanImgMax.Dispose();
            if (errRegion!=null&&errRegion.IsInitialized())
            {
                errRegion.Dispose();
            }

            errRegion = imgReduce.DynThreshold(meanImg, (double)Offset, LightDark);

            if (errRegion != null && errRegion.IsInitialized())
            {
                HRegion regionTmp ;
                if (mat2dManger.UseMat2D)
                {
                    HHomMat2D mat = matchingTool.RefImageToTestImage();
                    regionTmp = errRegion.AffineTransRegion(mat, "nearest_neighbor");
                    errRegion.Dispose();
                    errRegion = regionTmp;
                }
                //闭运算来膨胀边缘
                regionTmp = errRegion.ClosingCircle(ClosingRadius);
                errRegion.Dispose();
                errRegion = regionTmp;

                //开运算  腐蚀求区域
                regionTmp = errRegion.OpeningCircle(openingRadius);
                errRegion.Dispose();
                errRegion = regionTmp;


                //面积
                regionTmp = errRegion.Connection();
                errRegion.Dispose();
                errRegion = regionTmp;

                
                regionTmp = errRegion.SelectShape("area", "and", LeastArea, 999999.0);
                errRegion.Dispose();
                errRegion = regionTmp;       
            }

            if (errRegion != null && errRegion.IsInitialized() && errRegion.Area > 0)
            {
                HRegion errRegionList = errRegion.Connection();
                int errNumber = errRegionList.CountObj();
                errRegionList.Dispose();
                this.Result = errNumber.ToString();
                this.IsOk = false;
                this.isRealOk = false;

            }
            else
            {
                this.Result = "OK";
                this.IsOk = true;
                this.isRealOk = true;
            }

            meanImg.Dispose();
            imgReduce.Dispose();
            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;
            RuningFinish = true;
            executionTime = tt;
        }

        public override bool SerializeCheck()
        {

            if (TrainImage == null || TrainImage.IsInitialized() == false)
            {
                ExceptionText = "训练图形未设置";
                return false;
            }
            if (mat2dManger.UseMat2D&&mat2dManger.Mat2DToolName == "")
            {
                ExceptionText = "未选择匹配工具";
                return false;
            }
            if (modelRegion == null || modelRegion.IsInitialized() == false)
            {
                ExceptionText = "检查区域未设置";
                return false;
            }
            return true;
        }

        public override void ShowResult(HWndCtrl viewCtrl)
        {
            if (Enable == false)
            {
                return;
            }
            if (RuningFinish == false)
            {
                return;
            }

            if (ModelRegion != null )
            {

                if (mat2dManger.UseMat2D)
                {
                    if (modelRegionShow!=null&&modelRegionShow.IsInitialized())
                    {
                        modelRegionShow.Dispose();
                    }
                    HHomMat2D mat = matchingTool.RefImageToTestImage();
                    if (mat!=null)
                    {
                        modelRegionShow = ModelRegion.AffineTransRegion(mat, "nearest_neighbor");
                    }
                                      
                }
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                viewCtrl.AddIconicVar(modelRegionShow);
            }
            if (errRegion != null)
            {
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "fill");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "red");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                viewCtrl.AddIconicVar(errRegion);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            }
        }

        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }
    }
}
