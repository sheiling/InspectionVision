using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;
using Yoga.Tools.Matching;


namespace Yoga.Tools.SkewCheck
{
    [Serializable]
    public class SkewCheckTool : ToolBase,  IToolRun/*,IToolEnable*/
    {
        #region 字段

        private static string toolType = "偏位检测";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        double minGray = 100;
        double maxGray = 255;
        double minArea = 10;
        double blobArea = 2000;
        bool bReverseJudgement = false;
        [NonSerialized]
        public HRegion judgmentRegion = new HRegion();
        private HRegion modelRegion;
        [NonSerialized]
        public HTuple hArea;
        [NonSerialized]
        bool []everyIsOk = new bool[100];
        #endregion

        #region 属性

        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }

        public double MinGray 
        { get
            {
                return minGray;
            }

            set
            {
                minGray = value;
                if (maxGray<minGray)
                {
                    maxGray = minGray;
                }
            }

        }

        public double MaxGray { 
            get
            { 
                return maxGray;
            }
            set
            {
                maxGray = value;
                if (minGray>maxGray)
                {
                    minGray = maxGray;
                }
            }
        }


        public double MinArea
        {
            get
            {
                return minArea;
            }
            set
            {
                minArea = value;
            }
        }
        public double BlobArea
        {
            get
            {
                return blobArea;
            }
            set
            {
                blobArea = value;
            }
        }
        public bool IsReverseJudgement
        {
            get
            {
                return bReverseJudgement;
            }
            set
            {
                bReverseJudgement = value;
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

        void thresholdImage(HImage img)
        {
            HImage findImage;
            //Result = "0";
            //GenSearchRegion();
            //bool bret = true;
            if (null != hArea) hArea = null;
            hArea = new HTuple();
            if (judgmentRegion != null)
            {
                judgmentRegion.Dispose();
                judgmentRegion.GenEmptyRegion();
            }
            else
            {
                judgmentRegion = new HRegion();
                judgmentRegion.GenEmptyRegion();
            }
            if (modelRegion == null || ModelRegion.IsInitialized() == false)
            {
                findImage = testImage.CopyImage();
                RegionAffine = null;
                Common.Util.Notify(Name+ "Region is null", true);
                return ;
            }
            else
            {
                //Common.Util.Notify("modelRegion area is "+ modelRegion.Area.D.ToString("f2"));

                if (mat2dManger.UseMat2D && testImage != TrainImage)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    HHomMat2D mat2d = matchingTool.RefImageToTestImage();
                    if (matchingTool != null && mat2d!=null && ModelRegion != null)
                    {                   
                        RegionAffine = ModelRegion.AffineTransRegion(mat2d, "nearest_neighbor");
                        if (RegionAffine.Area <= 0) Common.Util.Notify(Name + "Region:0");
                    }
                    else
                    {
                        return ;
                    }
                }
                else if(null == RegionAffine ||(0 == RegionAffine.Area))
                {
                    //RegionAffine= ModelRegion.CopyObj(1,1);
                    RegionAffine = ModelRegion.Clone();
                }


                //findImage = testImage.ReduceDomain(RegionAffine);
                //SearchRegion.Dispose();
            }




           int  regionCount = RegionAffine.CountObj();
            for (int i = 0; i < regionCount; i++)
            {
                HRegion regionSelect = RegionAffine.SelectObj(i + 1);
                findImage = testImage.ReduceDomain(regionSelect);
                HRegion thresRegion = findImage.Threshold(MinGray, MaxGray);
                HRegion connectRegion = thresRegion.Connection();
                if (MinArea >= thresRegion.Area) MinArea = thresRegion.Area;
                HRegion hconnectRegion = connectRegion.SelectShape("area", "and", MinArea, Max);
                hconnectRegion = hconnectRegion.Union1();
                if (0 == judgmentRegion.Area)
                {
                    judgmentRegion = hconnectRegion.Clone();
                    if (hconnectRegion.Area > 0)
                        hArea.Append(hconnectRegion.Area);
                    else hArea.Append(0);
                }
                else
                {
                    judgmentRegion = judgmentRegion.ConcatObj(hconnectRegion);
                    if (hconnectRegion.Area > 0)
                        hArea.Append(hconnectRegion.Area);
                    else hArea.Append(0);
                }


                //if (hArea.TupleLength() > 0) Result = hArea.I.ToString("");
                //else Result = "0";

                hconnectRegion.Dispose();
                thresRegion.Dispose();
                connectRegion.Dispose();
                findImage.Dispose();
            }
            //if (judgmentRegion.Area>0)
            //{
            //    hArea.Append(judgmentRegion.Area);

            //}
            //else
            //{
            //    hArea = 0;
            //}
        }
        public SkewCheckTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
            this.Max = 9999999;
            this.Min = 10;
        }

        public override string GetToolType()
        {
            return toolType;
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new SkewCheckToolUnit(this);
            }

            return settingUnit;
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

            thresholdImage(image);
            if (null == everyIsOk) everyIsOk = new bool[100];

            int count = 0;
            int regionCount = ModelRegion.CountObj();
            for (int i = 0; i < regionCount; i++) everyIsOk[i] = false;
            if (null!=hArea && hArea.TupleLength()>0)
            {
                count = hArea.TupleLength();
            }

            this.IsOk =(count>0) ? true:false;

            for (int i = 0; i < count; i++)
            {
                //double dat = double.Parse(Result);
                double dat = hArea[i].I;
                if (dat > base.Min && dat < base.Max)
                {
                   everyIsOk[i]= bReverseJudgement ? false : true;
                   this.IsOk &= everyIsOk[i];
                }
                else
                {
                   everyIsOk[i] =  bReverseJudgement ? true : false;
                   this.IsOk &= everyIsOk[i];
                }

                this.Result += dat.ToString() + "/";
            }
            

            this.isRealOk = this.IsOk;


            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;
            RuningFinish = true;
            executionTime = tt;
        }
        public override void ShowResult(HWndCtrl viewCtrl)
        {
            if (RuningFinish == false)
            {
                return;
            }

            if (RegionAffine != null )
            {
                int count = RegionAffine.CountObj();
                for(int i = 0; i < count; i++)
                {
                    string color = everyIsOk[i] ? "blue" : "red";
                    HRegion obj =  RegionAffine.SelectObj(i + 1);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                    viewCtrl.AddIconicVar(obj);
                }
            }

            //if (judgmentRegion != null && judgmentRegion.IsInitialized())
            //{
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "fill");
            //    viewCtrl.AddIconicVar(judgmentRegion);
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            //}
        }

        public override bool SerializeCheck()
        {
            if (TrainImage == null || TrainImage.IsInitialized() == false)
            {
                ExceptionText = "训练图形未设置";
                return false;
            }
            return true;
        }

        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }
    }
}
