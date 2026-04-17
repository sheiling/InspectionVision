using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;

using System.Threading.Tasks;
using Yoga.ImageControl;

namespace Yoga.Tools.HeightCheck
{
    [Serializable]
    public class matchingsParam
    {
        public int id;
        private double highTail = 0.04;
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

        public double HighTail
        {
            get { return highTail; }
             set { highTail = value; }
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
    public class skewsheightParam
    {
        public int id;
        private double minscore = -0.25;
        private double score = 0.5;
        private double devMax = 0.25;
        private double meanMax = 100;
        private string thename = "";

        [NonSerialized]
        public double mean = 0.01;//均值
        [NonSerialized]
        public double hightail = -0.25;//标准差
        [NonSerialized]
        public bool isOk = false;
        [NonSerialized]
        public double value = 0.0;
        [NonSerialized]
        public double row = 0.0;
        [NonSerialized]
        public double col = 0.0;
        [NonSerialized]
        public double phi = 0.0;

        public skewsheightParam(int id)
        {
            this.id = id;
        }
        public int Num
        {
            get { return id; }
            protected set { id = value; }
        }

        public double Min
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
        public double High
        {
            get { return hightail; }
            protected set { this.hightail = value; }
        }

        [Browsable(false)]
        public double Mean
        {
            get { return mean; }
            protected set { mean = value; }
        }

        public double Max
        {
            get { return devMax; }
            set { devMax = value; }
        }

        public string Name
        {
            get { return thename; }
            set { thename = value; }
        }

        //[Browsable(false)]

        [Browsable(false)]
        public double MeanMax
        {
            get { return meanMax; }
            protected set { meanMax = value; }
        }
        public bool IsOK
        {
            get { return isOk; }
            protected set { isOk = value; }
        }
    }

    [Serializable]
    public  class HeightCheckTool : ToolBase, IToolRun, IToolEnable
    {

        #region 字段
        private static string toolType = "段差检测";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        public HImage theshowImage;

        private double circRad = 20;
        private double highTail = 0.25;

        public HRegion modelRegion;
        public BindingList<matchingsParam> listToolParam = new BindingList<matchingsParam>();
        public BindingList<skewsheightParam> listToolParamST = new BindingList<skewsheightParam>();

        public string modelfrom;
        public string nccfrom;
        public HShapeModel shapemodel;
        [NonSerialized]
        public HNCCModel nccModel = new HNCCModel();
        public bool beUseCon3D = false;
        private bool thematchre = false;
        public bool betest = false;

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
        public HeightCheckTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }


        public double CircRad
        {
            get
            {
                return circRad;
            }
            set
            {
                circRad = value;
            }
        }
        public double HighTail
        {
            get
            {
                return highTail;
            }
            set
            {
                highTail = value;
            }
        }



        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new HeightCheckUnit(this);
            }
            return settingUnit;
        }

        public override string GetToolType()
        {
            return toolType;
        }

        public void SetUseCon3DImage()
        {
            SetTrainingImage(the3Dto2DImage);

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
                    for (int i = 0; i < listToolParam.Count; i++)
                    {
                        HRegion regionSelect = RegionAffine.SelectObj(i + 1);
                        findImage = img.ReduceDomain(regionSelect);
                        
                        HTuple row, col, angle, scale, score, score2=0.0;
                        //findImage.FindScaledShapeModel(shapemodel, 0, 3.14, 0.9, 1.1, listToolParam[i].MinScore, 1, 0.6,
                        //    "none", 4, 0.8, out row, out col, out angle, out scale, out score);
                        findImage.FindScaledShapeModel(shapemodel, 0, 3.14, 0.9, 1.1, 0.35, 1, 0.6,
                            "none", 4, 0.8, out row, out col, out angle, out scale, out score);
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
                            findImage.FindScaledShapeModel(shapemodel, 0, 3.14, 0.9, 1.0, 0.35, 1, 0.6,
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
                else
                {
                    for (int i = 0; i < listToolParam.Count; i++)
                    {
                        HRegion regionSelect = RegionAffine.SelectObj(i + 1);
                        HTuple row, col;
                        regionSelect.AreaCenter(out row, out col);
                        listToolParam[i].isOk = true;
                        listToolParam[i].value = 1.0;
                        listToolParam[i].row = row.D;
                        listToolParam[i].col = col.D;
                        listToolParam[i].phi = 0.0;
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
            Thread.Sleep(50);
            if (beUseCon3D)
            {
                image = the3Dto2DImage;
            }
            betest = false;
            //image.WriteImage("jpeg", 0, "D:\\生产图片\\1122.jpg");
            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);
            this.Count = listToolParam.Count;
            this.AllName = "";
            this.Target = "";
            this.Names = "";
            for (int i = 0; i < listToolParamST.Count; i++)
            {
                //string s = Name;
                //this.AllName += "," + this.Name + "-" + (i + 1).ToString();
                if (listToolParamST[i].Name.ToString().Trim() == "")
                {
                    this.AllName += "," + this.Name + "-" + (i + 1).ToString();

                }
                else
                {
                    this.AllName += "," + listToolParamST[i].Name.ToString();

                }
                this.Names += "," + listToolParamST[i].Name.ToString();


            }


            FindModels(image);
            int find = listToolParam.ToList().FindIndex(x => (false == x.isOk));
            thematchre = find >= 0 ? false : true;
            HObject ho_ImageReduced = null, ho_ImageSub = null, ho_TMP_Region = null;
            HObject ho_ROI_1 = null, ho_ROI_0 = null, ho_ImageReduced1 = null, ho_ROI_01 = null;

            HTuple hv_Rows = new HTuple(), hv_Columns = new HTuple();
            HTuple hv_gray = new HTuple(), hv_graySorted = new HTuple();
            HTuple hv_Inverted = new HTuple(), hv_mmm = new HTuple();
            HTuple hv_Selected = new HTuple(), hv_hightail = new HTuple();
            HTuple hv_themedian = new HTuple(), hv_thehigh = new HTuple();
            HTuple hv_Rows2 = new HTuple(), hv_Columns2 = new HTuple();

            HOperatorSet.GenEmptyObj(out ho_ROI_0);
            HOperatorSet.GenEmptyObj(out ho_ROI_01);

            HOperatorSet.GenEmptyObj(out ho_TMP_Region);
            HOperatorSet.GenEmptyObj(out ho_ROI_1);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);

            for (int i = 0; i < listToolParam.Count; i++)
            {
                ho_ROI_0.Dispose();
                //HOperatorSet.GenCircle(out ho_ROI_0, listToolParam[i].row, listToolParam[i].col, 35);
                if (null != shapemodel && shapemodel.IsInitialized())
                {
                    HOperatorSet.GenCircle(out ho_ROI_0, listToolParam[i].row, listToolParam[i].col, CircRad);

                    ho_TMP_Region.Dispose();
                    HOperatorSet.GenCircle(out ho_TMP_Region, listToolParam[i].row, listToolParam[i].col, CircRad * 0.83);


                    ho_ROI_1.Dispose();
                    HOperatorSet.Difference(ho_ROI_0, ho_TMP_Region, out ho_ROI_1);
                }
                else
                {
                    ho_ROI_1 = RegionAffine.SelectObj(i + 1);

                }

                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(the3DuseImage, ho_ROI_1, out ho_ImageReduced1);
                ho_ROI_01.Dispose();

                HOperatorSet.Threshold(ho_ImageReduced1, out ho_ROI_01, -4.9, 999);
                //HOperatorSet.GetRegionPoints(ho_ROI_01, out hv_Rows2, out hv_Columns2);

                HOperatorSet.GetRegionPoints(ho_ROI_01, out hv_Rows, out hv_Columns);
                if(hv_Rows.TupleLength()>0)
                {
                    HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
                    HOperatorSet.TupleSort(hv_gray, out hv_graySorted);
                    HOperatorSet.TupleInverse(hv_graySorted, out hv_Inverted);
                    //hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * 0.25)).TupleInt();
                    //hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * HighTail)).TupleInt();
                    hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * listToolParam[i].HighTail)).TupleInt();

                    HOperatorSet.TupleSelect(hv_Inverted, hv_mmm, out hv_Selected);
                    hv_hightail = hv_Selected.Clone();
                }
                else
                {
                    hv_hightail = -5;

                }

                //hv_themedian = hv_Inverted.TupleMedian();
                //hv_themean = hv_Inverted.TupleMean();

                //ho_ROI_0.Dispose();
                //HOperatorSet.GenCircle(out ho_ROI_0, listToolParamST[i].row, listToolParamST[i].col, 40);
                HRegion regionSelect = RegionAffine.SelectObj(listToolParamST.Count+ i + 1);
                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(the3DuseImage, regionSelect, out ho_ImageReduced1);
                ho_ROI_01.Dispose();

                HOperatorSet.Threshold(ho_ImageReduced1, out ho_ROI_01, -4.9, 999);
                HOperatorSet.GetRegionPoints(ho_ROI_01, out hv_Rows, out hv_Columns);
                if(hv_Rows.TupleLength() > 0)
                {
                    HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
                    if (hv_gray.Length > 0)
                    {
                        hv_themedian = hv_gray.TupleMedian();
                        hv_thehigh = hv_hightail - hv_themedian;

                    }
                    else
                    {
                        hv_themedian = 99;
                        hv_thehigh = 99;
                    }
                }
                else
                {
                    hv_themedian = -5;
                    hv_thehigh = hv_hightail - hv_themedian;

                }
                //hv_themedian = hv_gray.TupleMedian();
                listToolParamST[i].value = Math.Round(hv_thehigh.D, 3);
                listToolParamST[i].hightail = Math.Round(hv_hightail.D, 3);
                listToolParamST[i].mean = Math.Round(hv_themedian.D, 3);

                double THESUB = listToolParamST[i].value - listToolParamST[i].Score;
                if (THESUB < listToolParamST[i].Min|| THESUB > listToolParamST[i].Max)
                {
                    listToolParamST[i].isOk = false;
                }
                else
                {
                    listToolParamST[i].isOk = true;

                }

            }

            Result = "";
            //BlobParam [] blolarry =  listBlobParam.ToArray();
            find = listToolParamST.ToList().FindIndex(x => (false == x.isOk));
            bool theree = find >= 0 ? false : true;

            this.IsOk = this.isRealOk = theree & thematchre;

            Target = "";
            MaxLimit = "";
            MinLimit = "";
            this.Standar = "";
            for (int i = 0; i < listToolParamST.Count; i++)
            {
                this.Result += ","+listToolParamST[i].value.ToString();
                int beokif = 1;
                if (listToolParamST[i].IsOK)
                    beokif = 0;
                this.Target += "," + beokif.ToString();
                this.MaxLimit += "," + listToolParamST[i].Max.ToString();
                this.MinLimit += "," + listToolParamST[i].Min.ToString();
                this.Standar += "," + listToolParamST[i].Score.ToString();
                //this.Names += "," + listToolParamST[i].Name.ToString();






                if (i < listToolParam.Count - 1)
                {
                    //this.Result += ",";
                }
            }
            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;







            RuningFinish = true;
            executionTime = tt;

        }
        public  void MatchRun(HImage image)
        {
            if (beUseCon3D)
            {
                image = the3Dto2DImage;
            }
            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);

            FindModels(image);
            int find = listToolParam.ToList().FindIndex(x => (false == x.isOk));
            thematchre = find >= 0 ? false : true;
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
                for (int i = 0; i < listToolParam.Count; i++)
                {
                    string color = "blue";
                    HRegion obj = null;
                    double row, col;


                    color = (listToolParam[i].IsOK) ? "blue" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                    if (listToolParam[i].IsOK)
                    {
                        HObject cross;
                        HOperatorSet.GenCrossContourXld(out cross, listToolParam[i].row, listToolParam[i].col, 80, listToolParam[i].phi);
                        viewCtrl.AddIconicVar(cross);
                    }

                    row = listToolParam[i].row;
                    col = listToolParam[i].col;
                    obj = RegionAffine.SelectObj(i + 1);
                    double width = obj.RegionFeatures("width");


                    if (!betest)
                    {
                        color = listToolParamST[i].IsOK ? "blue" : "red";

                        obj = RegionAffine.SelectObj(i + 1);
                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");

                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                        viewCtrl.AddIconicVar(obj);

                        obj.AreaCenter(out row, out col);
                        //double width = obj.RegionFeatures("width");

                    }


                    string s = Name;
                    if (count > 1) s = Name + "-" + (i + 1).ToString();

                    color = (listToolParam[i].IsOK) ? "#FFAA00" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    if (!betest)
                    {

                        if (count > 1)
                        {
                            if (listToolParamST[i].Name != "")
                            {
                                s = listToolParamST[i].Name + ":" + listToolParamST[i].Value.ToString("f3");
                            }
                            else
                            {
                                s = Name + "-" + (i + 1).ToString() + ":" + listToolParamST[i].Value.ToString("f3");
                            }
                        }
                            //s = Name + "-" + (i + 1).ToString() + ":" + listToolParamST[i].Value.ToString("f3");

                        color = (listToolParam[i].IsOK && listToolParamST[i].IsOK) ? "#FFAA00" : "red";
                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                        color = listToolParamST[i].IsOK ? "blue" : "red";

                        HRegion objst = RegionAffine.SelectObj(listToolParam.Count + i + 1);
                        //HRegion objst = RegionAffine.SelectObj(i + 1);

                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");

                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                        viewCtrl.AddIconicVar(objst);
                        if (listToolParamST[i].IsOK)
                        {
                            HObject cross;
                            HOperatorSet.GenCrossContourXld(out cross, listToolParamST[i].row, listToolParamST[i].col, 80, listToolParamST[i].phi);
                            viewCtrl.AddIconicVar(cross);
                        }
                        color = (listToolParam[i].IsOK && listToolParamST[i].IsOK) ? "#FFAA00" : "red";
                    }
   
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    int sizeee = 10;
                    sizeee = listToolParamST[i].IsOK ? 10 : 20;
                    HWndMessage message = new HWndMessage(s, (int)(row), (int)(col - width / 2), sizeee, color);
                    //HWndMessage message = new HWndMessage(s, (int)(row), (int)(col - width / 2), 10, color);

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
