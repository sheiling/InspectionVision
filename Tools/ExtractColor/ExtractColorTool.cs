using System;
using HalconDotNet;
using Yoga.ImageControl;
using Yoga.Tools.Matching;
using System.Collections.Generic;

namespace Yoga.Tools.ExtractColor
{
    [Serializable]
    public class ExtractColorTool : ToolBase, IToolEnable, IToolRun
    {
        #region 字段

        private static string toolType = "颜色识别";

        private ColorRange colorRange = new ColorRange();

        private HRegion showRegion;
        /// <summary>
        /// 鼠标画出的要创建的roi模板对象
        /// </summary>
        private HRegion modelRegion;


        private List<PointD> colorPointList;
        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        [NonSerialized]
        private HObject selectRegion;
        #endregion
        #region 属性

        /// <summary>
        /// 工具名称-反射时候使用
        /// </summary>
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }

        public ColorRange ColorRange
        {
            get
            {
                return colorRange;
            }

            set
            {
                colorRange = value;
            }
        }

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


        #endregion

        public ExtractColorTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }

        public void AddColorPoint(double x,double y)
        {
            PointD point = new PointD(x, y);
            if (colorPointList==null)
            {
                colorPointList=new List<PointD>();
            }
            colorPointList.Add(point);
        }

        public void DelLeastPoint()
        {
            if (colorPointList==null||colorPointList.Count<1)
            {
                return;
            }
            colorPointList.RemoveAt(colorPointList.Count-1);
        }

        public void ResetColorPoint()
        {
            if (colorPointList == null)
            {
                colorPointList = new List<PointD>();
            }
            colorPointList.Clear();
        }
        /// <summary>
        /// 依据模板点来创建点集region
        /// </summary>
        public void GenModelRegion()
        {
            
            if (modelRegion!=null&&modelRegion.IsInitialized())
            {
                modelRegion.Dispose();
               
            }
            modelRegion = new HRegion();
            modelRegion.GenEmptyObj();

            if (colorPointList == null || colorPointList.Count < 1)
            {
                return;
            }

            foreach (var item in colorPointList)
            {
                HRegion regionTmp = new HRegion();
                //regionTmp.GenRegionPoints(item.Y,item.X);
                regionTmp.GenCircle(item.Y, item.X,2);
                HRegion regionAdd= modelRegion.Union2(regionTmp);
                modelRegion.Dispose();

                regionTmp.Dispose();
                modelRegion = regionAdd;
            }
        }
        protected HObject GetExtractColorRegion(bool useMatching)
        {
            HObject regionSelect = null;
            HImage findImage;

            if (selectRegion == null)
            {
                GenSearchRegion();
            }
            if (testImage == null)
            {
                return null;
            }
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                findImage = testImage.CopyImage();
            }
            else
            {
                HRegion regionAffine = null;
                if (useMatching && testImage != TrainImage)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    HHomMat2D mat2d = matchingTool.RefImageToTestImage();
                    if (matchingTool != null && mat2d !=null&& SearchRegion != null)
                    {                        
                        regionAffine = SearchRegion.AffineTransRegion(mat2d, "nearest_neighbor");
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    regionAffine = SearchRegion.Clone();
                }
                findImage = testImage.ReduceDomain(regionAffine);
                regionAffine.Dispose();
            }
            int ch = testImage.CountChannels();
            if (ch != 3)
            {
                return null;
            }

            HObject imageR = new HObject(), imageG = new HObject(), imageB = new HObject(),
                imageH = new HObject(), imageS = new HObject(), imageV = new HObject();
            //表示训练模式,会依据当前图像来训练到合适的参数
            if (testImage == TrainImage)
            {              
                GenModelRegion();
                if (modelRegion == null || modelRegion.IsInitialized() == false)
                {
                    return null;
                }
                if (modelRegion.Area<1)
                {
                    return null;
                }
                HImage imageRedu = testImage.ReduceDomain(ModelRegion);

                HOperatorSet.Decompose3(imageRedu, out imageR, out imageG, out imageB);
                HOperatorSet.TransFromRgb(imageR, imageG, imageB,
                    out imageH, out imageS, out imageV, "hsv");

                imageR.Dispose();
                imageB.Dispose();
                imageG.Dispose();
                HTuple range;
                HOperatorSet.MinMaxGray(modelRegion, imageH, 0, out colorRange.Ch1.Min, out colorRange.Ch1.Max, out range);
                HOperatorSet.MinMaxGray(modelRegion, imageS, 0, out colorRange.Ch2.Min, out colorRange.Ch2.Max, out range);
                HOperatorSet.MinMaxGray(modelRegion, imageV, 0, out colorRange.Ch3.Min, out colorRange.Ch3.Max, out range);
                imageRedu.Dispose();

                imageH.Dispose();
                imageS.Dispose();
                imageV.Dispose();
            }
           // else
            {
                HOperatorSet.Decompose3(findImage, out imageR, out imageG, out imageB);
                HOperatorSet.TransFromRgb(imageR, imageG, imageB,
                   out imageH, out imageS, out imageV, "hsv");

                imageR.Dispose();
                imageB.Dispose();
                imageG.Dispose();

                HObject regionH, regionS, regionV, regionTmp;
                HOperatorSet.Threshold(imageH, out regionH, colorRange.Ch1.Min, colorRange.Ch1.Max);
                HOperatorSet.Threshold(imageS, out regionS, colorRange.Ch2.Min, colorRange.Ch2.Max);
                HOperatorSet.Threshold(imageV, out regionV, colorRange.Ch3.Min, colorRange.Ch3.Max);
                HOperatorSet.Intersection(regionH, regionS, out regionTmp);

                HOperatorSet.Intersection(regionTmp, regionV, out regionSelect);
                regionH.Dispose();
                regionS.Dispose();
                regionV.Dispose();

                regionTmp.Dispose();

                

                imageH.Dispose();
                imageS.Dispose();
                imageV.Dispose();
            }
            findImage.Dispose();
            return regionSelect;
        }
        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new ExtractColorToolUnit(this);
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
            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);
           
            if (Enable == false)
            {
                IsOk = true;
                return;
            }
            base.TestImage = image;
            if (selectRegion != null && selectRegion.IsInitialized())
            {
                selectRegion.Dispose();
            }
            selectRegion = GetExtractColorRegion(Mat2DManger.UseMat2D);

            if (selectRegion != null && selectRegion.IsInitialized())
            {
                HTuple area, row, col;
                HOperatorSet.AreaCenter(selectRegion, out area, out row, out col);
                this.Result = area.D.ToString("F2");
            }
            else
            {
                this.Result = "0";
            }
            double areaD = double.Parse(this.Result);
            if (areaD > this.Min && areaD < this.Max)
            {
                this.IsOk = true;
                this.isRealOk = true;
            }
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
            if (modelRegion == null || modelRegion.IsInitialized() == false)
            {
                ExceptionText = "颜色识别区域未设置";
                return false;
            }
            if (mat2dManger.UseMat2D && (mat2dManger.Mat2DToolName == "" || mat2dManger.Mat2DToolName == null))
            {
                ExceptionText = "定位工具未选择";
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
            if (SearchRegion != null && SearchRegion.IsInitialized())
            {
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                if (mat2dManger.UseMat2D&&testImage!=TrainImage)
                {
                    if (showRegion != null && showRegion.IsInitialized())
                    {
                        showRegion.Dispose();
                    }
                    HHomMat2D mat = mat2dManger.MatchingTool.RefImageToTestImage();
                    if (mat!=null)
                    {
                        showRegion = SearchRegion.AffineTransRegion(mat, "nearest_neighbor");
                        viewCtrl.AddIconicVar(showRegion);
                    }
                   
                }
                else
                {
                    viewCtrl.AddIconicVar(SearchRegion);
                }
            }
            if (selectRegion != null)
            {
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "fill");
                viewCtrl.AddIconicVar(selectRegion);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            }
        }

        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }
    }
    [Serializable]
    public struct ColorRange
    {
        public GrayRange Ch1;
        public GrayRange Ch2;
        public GrayRange Ch3;
    }
    [Serializable]
    public struct GrayRange
    {
        public HTuple Max;
        public HTuple Min;
    }
}
