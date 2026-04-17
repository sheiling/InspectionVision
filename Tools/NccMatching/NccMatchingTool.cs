

using System;
using HalconDotNet;

using Yoga.Tools.Matching;
using Yoga.ImageControl;
using System.Collections.Generic;

/// <summary>
/// ncc
/// </summary>
namespace Yoga.Tools.NccMatching
{
  public  enum Level
    {
        Lowest = 0,
        Lower,
        Low,
        Normal,
        High,
        Higher,
        Highest
    }
    [Serializable]
    public class NccMatchingTool : ToolBase, IToolRun, IToolEnable, IMatching
    {
      
        #region 字段

        private static string toolType = "图形匹配";


        private Level accuracy = Level.Normal;
        private double angleExtent = 60;
        // private double angleStep = 0.0175;
        private int numLevels = 4;
        private bool isAutoNumLevels = true;

        private double minScore = 0.5;
        private int numMatches = 1;
        /// <summary>
        /// 创建的模板的参考坐标系
        /// </summary>
        private HTuple refCoordinates;
        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        /// <summary>
        /// 模板图像上的要查找的的区域region
        /// </summary>
        private HRegion modelRegion = new HRegion();
        [NonSerialized]
        public HNCCModel nccModel = new HNCCModel();
        [NonSerialized]
        HTuple resultPos = new HTuple();
        private HRegion regionShow;
        public HRegion ModelRegion
        {
            get { return modelRegion; }
            set { modelRegion = value; }
        }
        #endregion

        #region 属性
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }



        public double AngleExtent
        {
            get
            {
                return angleExtent;
            }

            set
            {
                angleExtent = value;
            }
        }

        public int NumLevels
        {
            get
            {
                return numLevels;
            }

            set
            {
                numLevels = value;
            }
        }

        public bool IsAutoNumLevels
        {
            get
            {
                return isAutoNumLevels;
            }

            set
            {
                isAutoNumLevels = value;
                //CreateNccMatchingTool(isAutoNumLevels);
            }
        }

        public double MinScore
        {
            get
            {
                return minScore;
            }

            set
            {
                minScore = value;
            }
        }

        public int NumMatches
        {
            get
            {
                return numMatches;
            }

            set
            {
                numMatches = value;
            }
        }

        public Level Accuracy
        {
            get
            {
                return accuracy;
            }

            set
            {
                accuracy = value;
            }
        }


        #endregion
        public NccMatchingTool(int settingIndex)
        {
            base.settingIndex = settingIndex;

            Min = 0.5;
        }
        public void CreateNccMatchingTool(bool isDetermineParams)
        {
            if (TrainImage == null || TrainImage.IsInitialized() == false)
            {
                throw new Exception("模板图形未确定");
            }
            if (modelRegion == null || modelRegion.IsInitialized() == false)
            {
                throw new Exception("模板区域未确定");
            }
            HImage reduceImg;
            HTuple angel = new HTuple(angleExtent).TupleRad();
            int chanal = TrainImage.CountChannels().I;

            if (chanal == 3)
            {
                HImage imgTmp = TrainImage.Rgb1ToGray();
                reduceImg = imgTmp.ReduceDomain(modelRegion);
                imgTmp.Dispose();
            }
            else
            {
                reduceImg = TrainImage.ReduceDomain(modelRegion);
            }

            int pyrLevelTmp;
            double angelTmp;
            CalculateNccModelParams(out pyrLevelTmp, out angelTmp);
            if (isAutoNumLevels & isDetermineParams)
            {
                //    HTuple name, value;

                //    HOperatorSet.DetermineNccModelParams(reduceImg, "auto", -angel, 2 * angel,
                //"use_polarity", "num_levels", out name, out value);
                NumLevels = pyrLevelTmp;// value[0].I;
                //angleStep = value[1].D;
            }
            if (nccModel != null)
            {
                nccModel.Dispose();
            }
            nccModel = new HNCCModel();
            nccModel.CreateNccModel(reduceImg, "auto", -angel, 2 * angel, angelTmp, "use_polarity");
            HTuple row1, col1, angel1, score;

            nccModel.FindNccModel(reduceImg, -0.39, 0.78, 0.5, 1, 0.5, "true", 0, out row1, out col1, out angel1, out score);
            double row, col;
            modelRegion.AreaCenter(out row, out col);
            refCoordinates = new HTuple(row, col, 0);
            reduceImg.Dispose();
        }
        public override void LoadTool()
        {
            base.LoadTool();
            CreateNccMatchingTool(false);
        }
        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            return new NccMatchingToolUnit(this);
        }

        public override string GetToolType()
        {
            return toolType;
        }
        private void CalculateNccModelParams(out int pyrLevel, out double angleStep)
        {
            HTuple hvRow1, hvColumn1, hvRow2, hvColumn2;

            modelRegion.SmallestRectangle1(out hvRow1, out hvColumn1, out hvRow2, out hvColumn2);

            // calculate pyramid levels
            const int minPyrLevels = 4;
            const int minPixInTopPyramid = 8;
            const int minAreaInTopPyramid = 32;

            int minWH = 0, maxWH = 0;
            if (hvRow2.I - hvRow1.I > hvColumn2.I - hvColumn1.I)
            {
                minWH = hvColumn2.I - hvColumn1.I;
                maxWH = hvRow2.I - hvRow1.I;
            }
            else
            {
                minWH = hvRow2.I - hvRow1.I;
                maxWH = hvColumn2.I - hvColumn1.I;
            }

            pyrLevel = 1;
            while (true)
            {
                minWH /= 2;
                maxWH /= 2;
                if (minWH < minPixInTopPyramid)
                {
                    if (minWH * maxWH > minAreaInTopPyramid)
                    {
                        ++pyrLevel;
                    }
                    break;
                }
                ++pyrLevel;
            }
            pyrLevel = Math.Max(pyrLevel, minPyrLevels);

            // @FixMe: angleStep should be associated with template width.
            // calculate angleStep. degree: [0.5, 1.0, 1.5, 2.0, 2.5, 3.0, 3.5].
            const double maxAngleStep = 0.06125; // the range of angleStep is [0, pi / 16] in Halcon.
            const double minAngleStep = 0.00875;
            const int maxAngleLevel = 6;
            angleStep = (maxAngleStep - minAngleStep) * (maxAngleLevel - (int)Accuracy) / maxAngleLevel + minAngleStep;
        }
        public override void Run(HImage image)
        {

            resultPos = null;
            base.Run(image);
            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);
            if (Enable == false)
            {
                IsOk = true;
                return;
            }
            base.TestImage = image;
            HImage reduceImage;
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                GenSearchRegion();
            }
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                reduceImage = testImage.Clone();
            }
            else
            {
                reduceImage = testImage.ReduceDomain(SearchRegion);
            }

            int chanal = reduceImage.CountChannels().I;
            if (chanal == 3)
            {
                HImage imgTmp = reduceImage.Rgb1ToGray();
                reduceImage.Dispose();
                reduceImage = imgTmp;
            }

            HTuple row, col, angel, score;
            HTuple angelCreate = new HTuple(angleExtent).TupleRad();
            reduceImage.FindNccModel(nccModel, -angelCreate/2,  angelCreate, MinScore, NumMatches, 0.35, "true", 0, out row, out col, out angel, out score);

            //reduceImage.FindNccModel(nccModel, -0.39, 0.78, 0.35, 1, 0.5, "true",0, out row, out col, out angel, out score);
            if (score.TupleLength() > 0)
            {
                matchRow = row;
                matchCol = col;
                matchPhi = angel;
                HTuple angle = matchPhi.TupleDeg();
                //Util.Notify(Name+":" + matchRow.D.ToString("f2") + "/" + matchCol.D.ToString("f2") + "/" + angle.D.ToString("f2") + "/" + matchingResult.Score.D.ToString("f2"));
            }
            else
            {
                matchRow = matchCol = matchPhi = 0.00;
                //Util.Notify(Name+"查找模板失败",true);                                                                                                                                                                                                                                                         
            }

            reduceImage.Dispose();

            if (score.Length > 0)
            {
                base.Result = score.D.ToString("f2");

                resultPos = new HTuple(row, col, angel);
            }
            else
            {
                base.Result = "0";
            }
            if (double.Parse(base.Result) > base.Min)
            {
                base.IsOk = true;
                base.isRealOk = true;
            }
            else
            {
                base.IsOk = false;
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
            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                ExceptionText = "查找区域未设置";
                return false;
            }
            if (nccModel == null || nccModel.IsInitialized() == false)
            {
                ExceptionText = "灰度匹配未设置";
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
            viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            if (SearchRegion != null && SearchRegion.IsInitialized())
            {
                string color = IsOk ? "blue" : "red";
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                viewCtrl.AddIconicVar(SearchRegion);
            }
            if (modelRegion != null
                && modelRegion.IsInitialized()
                && resultPos != null)
            {
                if (regionShow != null && regionShow.IsInitialized())
                {
                    regionShow.Dispose();
                }
                HHomMat2D mat2d = RefImageToTestImage();
                regionShow = modelRegion.AffineTransRegion(mat2d, "nearest_neighbor");
                string color = IsOk ? "blue" : "red";
  
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                viewCtrl.AddIconicVar(regionShow);
            }
        }

        public HHomMat2D TestimageToRefImage()
        {
            if (refCoordinates == null || resultPos == null)
            {
                return null;
            }
            HHomMat2D mat2d = new HHomMat2D();
            mat2d.VectorAngleToRigid(resultPos[0], resultPos[1], resultPos[2],
                refCoordinates[0], refCoordinates[1], 0.0
                );

            return mat2d;
        }

        public HHomMat2D RefImageToTestImage()
        {

            if (refCoordinates == null || resultPos == null)
            {
                return null;
            }
            HHomMat2D mat2d = new HHomMat2D();
            mat2d.VectorAngleToRigid(refCoordinates[0], refCoordinates[1], 0.0,
                resultPos[0], resultPos[1], resultPos[2]);

            return mat2d;
        }

        public HTuple GetRefPoint()
        {
            return refCoordinates;
        }

        public HTuple GetMatchingPoint()
        {
            return resultPos;
        }

        public HImage GetTrainingImage()
        {
            return TrainImage;
        }

        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }
    }
}
