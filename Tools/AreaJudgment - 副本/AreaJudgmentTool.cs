using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;
using Yoga.Tools.Matching;


namespace Yoga.Tools.AreaJudgment
{
    [Serializable]
    public class AreaJudgmentTool : ToolBase,  IToolRun,IToolEnable
    {
        #region 字段

        private static string toolType = "斑点分析";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        double minGray = 100;
        double maxGray = 255;
        double minArea = 10;
        double blobArea = 2000;
        int channels = 0;
        bool bReverseJudgement = false;
        [NonSerialized]
        public HRegion judgmentRegion = new HRegion();
        private HRegion modelRegion;
        [NonSerialized]
        public HTuple hArea;
        [NonSerialized]
        bool []everyIsOk = new bool[100];
        [NonSerialized]
        public HImage SingleImg;//单通道图像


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
        public int Channels
        {
            get
            {
                return channels;
            }
            set
            {
                channels = value;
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


       public void  SetSingalImg(HImage img,int channels)
        {
            int ch = img.CountChannels();
            if (1==ch)
            {
                SingleImg = img;
            }
            else if (3 == ch)
            {
                HImage r, g, b, h, s, v;
                r = img.Decompose3(out g, out b);
                h = r.TransFromRgb(g,b,out s,out v,"hsv");
                //HOperatorSet.Decompose3(TrainImage, out r, out g, out b);
                if (null!= SingleImg) 
                {
                    SingleImg.Dispose();
                }
                switch (channels)
                {
                    case 0:
                        SingleImg = img.Rgb1ToGray();
                        break;
                    case 1:
                        SingleImg = r.Clone();
                        break;
                    case 2:
                        SingleImg = g.Clone();
                        break;
                    case 3:
                        SingleImg = b.Clone();
                        break;
                    case 4:
                        SingleImg = h.Clone();
                        break;
                    case 5:
                        SingleImg = s.Clone();
                        break;
                    case 6:
                        SingleImg = v.Clone();
                        break;
                }
                r.Dispose();
                g.Dispose();
                b.Dispose();
                h.Dispose();
                s.Dispose();
                v.Dispose();
            }
        }

       public void thresholdImage(HImage img)
        {
            HImage findImage;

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
                findImage = img.CopyImage();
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
                    RegionAffine = ModelRegion.Clone();
                }

                //findImage = testImage.ReduceDomain(RegionAffine);
                //SearchRegion.Dispose();
            }

           int  regionCount = RegionAffine.CountObj();
            for (int i = 0; i < regionCount; i++)
            {
                HRegion regionSelect = RegionAffine.SelectObj(i + 1);
                findImage = img.ReduceDomain(regionSelect);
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
        public AreaJudgmentTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
            this.Max = 9999999;
            this.Min = 100;
        }

        public override string GetToolType()
        {
            return toolType;
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new AreaJudgmentToolUnit(this);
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
            SetSingalImg(base.TestImage,Channels);

            thresholdImage(SingleImg);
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
            SetSingalImg(TrainImage,0);
        }
    }
}
