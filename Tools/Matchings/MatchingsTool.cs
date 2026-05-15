using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;

namespace Yoga.Tools.Matchings
{
    [Serializable]
    public class matchingsParam
    {
        public int id;
        private double minscore=0.35;
        private double score=0.5;
        private double devMax = 200;
        private double meanMax=100;
        [NonSerialized]
        public double mean;//均值
        [NonSerialized]
        public double deviation;//标准差
        [NonSerialized]
        public bool isOk=false;
        [NonSerialized]
        public double value=0.0;
        [NonSerialized]
        public double row = 0.0;
        [NonSerialized]
        public double col = 0.0;
        [NonSerialized]
        public double phi = 0.0;

        public matchingsParam(int id)
        {
            this.id = id;
        }
        public int Num
        {
            get { return id; }
            protected set { id = value; }
        }

        public double MinScore
        {
            get { return minscore; }
             set { minscore = value; }
        }

        public double Score
        {
            get { return score; }
             set { score = value; }
        }

        public double Value
        {
            get { return value; }
            protected set { this.value = value; }
        }
        public double Dev
        {
            get { return deviation; }
            protected set { this.deviation = value; }
        }
        public double DevMax
        {
            get { return devMax; }
            set { devMax = value; }
        }

        [Browsable(false)]
        public double Mean
        {
            get { return mean; }
            protected set { mean = value; }
        }
        [Browsable(false)]
        public double MeanMax
        {
            get { return meanMax; }
            protected set { meanMax = value; }
        }
        public bool IsOK
        {
            get{return isOk;}
            protected set {isOk = value;}
        }
    }

    [Serializable]
    public  class MatchingsTool : ToolBase, IToolRun, IToolEnable
    {

        #region 字段
        private static string toolType = "多模板匹配";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        public HRegion modelRegion;
        public BindingList<matchingsParam> listToolParam = new BindingList<matchingsParam>();
        public string modelfrom;
        public string nccfrom;
        public HShapeModel shapemodel;
        [NonSerialized]
        public HNCCModel nccModel = new HNCCModel();

        #endregion
        #region 属性

        public static string ToolType
        {
            get
            {
                //toolType = (0 == switchlan) ? "斑点工具" : "Blob Tool";
                return toolType;
            }
        }
        public HRegion ModelRegion
        {
            get {return  modelRegion; }
            set { modelRegion = value; }
        }
            #endregion
        public MatchingsTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new MatchingsUnit(this);
            }
            return settingUnit;
        }

        public override string GetToolType()
        {
            return toolType;
        }

        public  void FindModels(HImage img)
        {
            HImage findImage;
            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                //findImage = img.CopyImage();
                RegionAffine = null;
                Common.Util.Notify(Name + "Region is null", true);
                return;
            }
            else
            {
                if (mat2dManger.UseMat2D && img != TrainImage)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    HHomMat2D mat2d = matchingTool.RefImageToTestImage();
                    if (matchingTool != null && mat2d != null && ModelRegion != null)
                    {
                        RegionAffine = ModelRegion.AffineTransRegion(mat2d, "nearest_neighbor");
                        if (RegionAffine.Area <= 0) Common.Util.Notify(Name + "Region:0");
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    RegionAffine = ModelRegion.Clone();
                }
            }


            int regionCount = RegionAffine.CountObj();
            try
            {
                if(null!=shapemodel && shapemodel.IsInitialized())
                {
                    for (int i = 0; i < regionCount; i++)
                    {
                        HRegion regionSelect = RegionAffine.SelectObj(i + 1);
                        findImage = img.ReduceDomain(regionSelect);

                        HTuple row, col, angle, scale, score, score2=0.0;
                        findImage.FindScaledShapeModel(shapemodel, 0, 3.14, 0.9, 1.1, listToolParam[i].MinScore, 1, 0.6,
                            "none", 4, 0.75, out row, out col, out angle, out scale, out score);

                        if (score.TupleLength() > 0)
                        {
                            listToolParam[i].value = Math.Round(score.D, 2);
                            listToolParam[i].isOk = score >= listToolParam[i].Score ? true : false;
                            listToolParam[i].row = row.D;
                            listToolParam[i].col = col.D;
                            listToolParam[i].phi = angle.D;

                            HRegion reion = new HRegion();
                            reion.GenCircle(listToolParam[i].row, listToolParam[i].col, 20);
                            HTuple rows, cols, grayval;
                            reion.GetRegionPoints(out rows,out cols);
                            HOperatorSet.GetGrayval(findImage, rows, cols, out grayval);
                            listToolParam[i].mean = Math.Round(grayval.TupleMean().D,2);
                            grayval = grayval.TupleSort();
                            grayval = grayval.TupleInverse();
                            int len = grayval.Length;
                            len = len > 200 ? 200 : len;//最多200个点参与判定
                            grayval = grayval.TupleSelectRange(0, len);
                            grayval = grayval.TupleMean();
                            listToolParam[i].deviation = Math.Round(grayval.D, 2); 
                            if (!listToolParam[i].isOk && listToolParam[i].value >= listToolParam[i].Score*0.6)
                            {
                                if (listToolParam[i].deviation >listToolParam[i].DevMax /*|| listToolParam[i].Mean >= listToolParam[i].MeanMax*/)
                                {
                                    listToolParam[i].isOk = true;
                                }
                            }
                            reion.Dispose();
                        }
                        else////////////////////////
                        {
                            listToolParam[i].isOk = false;
                            listToolParam[i].value = 0.0;
                            listToolParam[i].row = 0.0;
                            listToolParam[i].col = 0.0;
                            listToolParam[i].phi = 0.0;
                        }

                        if (!listToolParam[i].isOk)
                        {
                            findImage = findImage.Emphasize(17, 17, 1);
                            findImage.FindScaledShapeModel(shapemodel, 0, 3.14, 0.9, 1.1, listToolParam[i].MinScore, 1, 0.6,
"none", 4, 0.75, out row, out col, out angle, out scale, out score);
                            if (score.TupleLength() > 0)
                            {
                                listToolParam[i].value = Math.Round(score.D, 2);
                                listToolParam[i].isOk = score >= listToolParam[i].Score ? true : false;
                                //listToolParam[i].row = row.D;
                                //listToolParam[i].col = col.D;
                                //listToolParam[i].phi = angle.D;
                            }
                            else
                            {
                                listToolParam[i].isOk = false;
                                listToolParam[i].value = 0.0;
                                listToolParam[i].row = 0.0;
                                listToolParam[i].col = 0.0;
                                listToolParam[i].phi = 0.0;
                            }
                        }

                        findImage.Dispose();
                    }
                }
            }
            catch(HalconException ex)
            {
                return;
            }
        }
        public override void Run(HImage image)
        {
            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);

            FindModels(image);
            int find = listToolParam.ToList().FindIndex(x => (false == x.isOk));
            this.IsOk = this.isRealOk = find >= 0 ? false : true;
            Result = "";
            //BlobParam [] blolarry =  listBlobParam.ToArray();
            for (int i = 0; i < listToolParam.Count; i++)
            {
                this.Result += listToolParam[i].value.ToString();
                if (i < listToolParam.Count - 1)
                {
                    this.Result += "/";
                }
            }
            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;
            RuningFinish = true;
            executionTime = tt;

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
            if (RegionAffine != null)
            {
                int count = RegionAffine.CountObj();
                for (int i = 0; i < count; i++)
                {
                    string color = listToolParam[i].IsOK ? "blue" : "red";

                    HRegion obj = RegionAffine.SelectObj(i + 1);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");

                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                    viewCtrl.AddIconicVar(obj);
                    if(listToolParam[i].IsOK)
                    {
                        HObject cross;
                        HOperatorSet.GenCrossContourXld(out cross, listToolParam[i].row, listToolParam[i].col, 80, listToolParam[i].phi);
                        viewCtrl.AddIconicVar(cross);
                    }

                    double row, col;
                    obj.AreaCenter(out row, out col);
                    double width = obj.RegionFeatures("width");
                    string s = Name;
                    if (count > 1) s = Name + "-" + (i + 1).ToString();
                    color = listToolParam[i].IsOK ? "#FFAA00" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                    HWndMessage message = new HWndMessage(s, (int)(row), (int)(col - width / 2), 10, color);
                    viewCtrl.AddIconicVar(message);


                }
            }


        }

        public override bool SerializeCheck()
        {
            return true;
        }
        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }
    }
}
